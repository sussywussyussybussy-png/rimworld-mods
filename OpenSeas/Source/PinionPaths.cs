// Whoever holds a roc pinion goes over walls instead of around them: the wind under the feather lifts them up and
// over. Only under open sky - a roof over the wall, or over the cell they take off from or come down on, stops them.
//  - Routes. Each time the game asks for a new route for a holder, one is worked out here first, over a grid where
//    a cell blocked by a thing (a wall, a fence, rock, a building) can be crossed if nothing roofs it. Blocked
//    terrain (deep water and the like) can't. A blocked cell costs no more than an open one, straight or diagonal,
//    so the holder takes the shortest line, over the wall. If the best route crosses nothing, the game plans as
//    usual; if it does cross, it is handed to the holder in place of the game's. The route never stops on a wall:
//    it goes from the last open cell before it straight to the first one after, and the holder glides across,
//    taking as long as walking that far, with a puff of dust where they leave the ground.
//  - Reaching. Places the game thinks a holder can't get to at all (a walled yard with no gate) count as reachable
//    when such a crossing would get them there, so jobs and move orders there aren't refused. This uses a map of
//    which cells join up, rebuilt at most every few seconds while it's being asked.
//  - Ship decks (maps of their own) work the same way, over thwarts and cabin walls, but never past the hull's
//    edge into the sea.
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PinionPaths
    {
        const int Step = 13, Diag = 18;
        const int MaxExpand = 60000;
        const int SkyTicks = 250;

        static ThingDef pinion;
        static bool defTried;
        static FieldInfo pawnF, curPathF, nextCellF, destF, peModeF, lastPathedF, lastMovedF, staleF;
        static FieldInfo curNodeF, totalCostF, inUseF;
        static readonly object Gate = new object();
        static readonly object Marker = new object();
        static readonly ConditionalWeakTable<PawnPath, object> ours = new ConditionalWeakTable<PawnPath, object>();

        static readonly int[] DX = { 0, 1, 0, -1, 1, 1, -1, -1 };
        static readonly int[] DZ = { 1, 0, -1, 0, 1, -1, -1, 1 };

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                Type pf = typeof(Pawn_PathFollower);
                pawnF = AccessTools.Field(pf, "pawn");
                curPathF = AccessTools.Field(pf, "curPath");
                nextCellF = AccessTools.Field(pf, "nextCell");
                destF = AccessTools.Field(pf, "destination");
                peModeF = AccessTools.Field(pf, "peMode");
                lastPathedF = AccessTools.Field(pf, "lastPathedTargetPosition");
                lastMovedF = AccessTools.Field(pf, "lastMovedTick");
                staleF = AccessTools.Field(pf, "curPathJobIsStale");
                curNodeF = AccessTools.Field(typeof(PawnPath), "curNodeIndex");
                totalCostF = AccessTools.Field(typeof(PawnPath), "totalCostInt");
                inUseF = AccessTools.Field(typeof(PawnPath), "inUse");
                MethodInfo gen = AccessTools.Method(pf, "GenerateNewPathRequest");
                MethodInfo need = AccessTools.Method(pf, "NeedNewPath");
                MethodInfo setup = AccessTools.Method(pf, "SetupMoveIntoNextCell");
                MethodInfo cost = AccessTools.Method(pf, "CostToMoveIntoCell", new[] { typeof(Pawn), typeof(IntVec3) });
                MethodInfo reach = AccessTools.Method(typeof(Reachability), "CanReach",
                    new[] { typeof(IntVec3), typeof(LocalTargetInfo), typeof(PathEndMode), typeof(TraverseParms) });
                if (pawnF == null || curPathF == null || nextCellF == null || destF == null || peModeF == null || lastPathedF == null
                    || curNodeF == null || totalCostF == null || inUseF == null || gen == null || need == null || setup == null
                    || cost == null || reach == null)
                {
                    notes.Add("roc pinion over walls: the game's path code wasn't where it was expected; holders walk as usual");
                    return;
                }
                h.Patch(gen, new HarmonyMethod(typeof(PinionPaths), "Request_Pre"));
                h.Patch(need, null, new HarmonyMethod(typeof(PinionPaths), "Need_Post"));
                h.Patch(setup, null, new HarmonyMethod(typeof(PinionPaths), "Setup_Post"));
                h.Patch(cost, null, new HarmonyMethod(typeof(PinionPaths), "Cost_Post"));
                h.Patch(reach, null, new HarmonyMethod(typeof(PinionPaths), "CanReach_Post"));
                notes.Add("roc pinion over walls: ready");
            }
            catch (Exception e) { Log.Error("[Open Seas] roc pinion over walls: " + e); notes.Add("roc pinion over walls: FAILED"); }
        }

        static bool Holds(Pawn p)
        {
            if (!defTried) { defTried = true; pinion = DefDatabase<ThingDef>.GetNamedSilentFail("OS_RocPinion"); }
            if (pinion == null || p == null || p.equipment == null) return false;
            ThingWithComps w = p.equipment.Primary;
            return w != null && w.def == pinion;
        }

        static bool Usable(Pawn p)
        {
            return Holds(p) && p.Spawned && p.Map != null && !p.Downed;
        }

        // ------------------------------------------------------------------ the grid: open, crossable, or neither
        // 1: the pawn can walk here. 2: blocked by a thing, with open sky above and passable ground under it - or, on
        // a ship's deck, anything blocked inside the hull (a thwart, a cabin wall), whatever the deck's ground is
        // made of. Past the hull's edge is never crossed: that is the sea.
        static int Kind(Map map, PathGrid grid, IntVec3 c, Pawn ship)
        {
            if (grid.Walkable(c)) return 1;
            if (map.roofGrid.Roofed(c)) return 0;
            if (ship != null) return ShipSpawner.Outside(ship, map, c) ? 0 : 2;
            TerrainDef t = c.GetTerrain(map);
            if (t == null || t.passability == Traversability.Impassable) return 0;
            return 2;
        }

        static Pawn DeckShip(Map map)
        {
            try { return Decks.IsDeck(map) ? Decks.ShipOf(map) : null; }
            catch { return null; }
        }

        // What a step from u to v costs, or -1 if it can't be taken. Between open cells the game's own rule for
        // cutting corners holds; onto, along and off a wall any step, priced like walking, but only from and to open
        // sky.
        static int StepCost(Map map, PathingContext ctx, int ku, int kv, IntVec3 u, IntVec3 v, bool diag)
        {
            if (ku == 1 && kv == 1)
            {
                if (diag && (PathUtility.BlocksDiagonalMovement(u.x, v.z, ctx, false) || PathUtility.BlocksDiagonalMovement(v.x, u.z, ctx, false))) return -1;
                return diag ? Diag : Step;
            }
            if (ku == 1 && map.roofGrid.Roofed(u)) return -1;
            if (kv == 1 && map.roofGrid.Roofed(v)) return -1;
            return diag ? Diag : Step;
        }

        // ------------------------------------------------------------------ the route
        static int[] gScore, from, seen, shut, kindSeen;
        static byte[] kinds;
        static long[] heap;
        static int heapN, gen;

        static void Buffers(int n)
        {
            if (gScore != null && gScore.Length >= n) return;
            gScore = new int[n]; from = new int[n]; seen = new int[n]; shut = new int[n]; kindSeen = new int[n];
            kinds = new byte[n]; heap = new long[Math.Max(1024, n)]; gen = 0;
        }

        static void Push(long key)
        {
            if (heapN == heap.Length) Array.Resize(ref heap, heap.Length * 2);
            int i = heapN++;
            heap[i] = key;
            while (i > 0)
            {
                int up = (i - 1) >> 1;
                if (heap[up] <= heap[i]) break;
                long t = heap[up]; heap[up] = heap[i]; heap[i] = t; i = up;
            }
        }

        static long Pop()
        {
            long top = heap[0];
            heap[0] = heap[--heapN];
            int i = 0;
            while (true)
            {
                int l = 2 * i + 1, r = l + 1, m = i;
                if (l < heapN && heap[l] < heap[m]) m = l;
                if (r < heapN && heap[r] < heap[m]) m = r;
                if (m == i) break;
                long t = heap[m]; heap[m] = heap[i]; heap[i] = t; i = m;
            }
            return top;
        }

        static int Guess(IntVec3 c, IntVec3 goal)
        {
            int dx = Math.Abs(c.x - goal.x), dz = Math.Abs(c.z - goal.z);
            int lo = Math.Min(dx, dz), hi = Math.Max(dx, dz);
            return Diag * lo + Step * (hi - lo);
        }

        // The cheapest way from start to somewhere the destination can be touched from, as the game's pawn path
        // (destination first, start last), or null if there's none or it crosses no wall.
        static PawnPath Route(Pawn p, IntVec3 start, LocalTargetInfo dest, PathEndMode pe)
        {
            Map map = p.Map;
            int w = map.Size.x, n = map.Size.x * map.Size.z;
            PathingContext ctx = map.pathing.For(p);
            PathGrid grid = ctx.pathGrid;
            Pawn ship = DeckShip(map);
            if (!start.InBounds(map) || Kind(map, grid, start, ship) != 1) return null;
            if (ReachabilityImmediate.CanReachImmediate(start, dest, map, pe, p)) return null;
            IntVec3 goal = dest.Cell;
            lock (Gate)
            {
                Buffers(n);
                if (++gen == int.MaxValue)
                {
                    Array.Clear(seen, 0, seen.Length); Array.Clear(shut, 0, shut.Length); Array.Clear(kindSeen, 0, kindSeen.Length);
                    gen = 1;
                }
                int s = start.z * w + start.x;
                seen[s] = gen; gScore[s] = 0; from[s] = -1; kindSeen[s] = gen; kinds[s] = 1;
                heapN = 0;
                Push(((long)Guess(start, goal) << 21) | (long)s);
                int found = -1, expanded = 0;
                while (heapN > 0 && expanded < MaxExpand)
                {
                    int u = (int)(Pop() & 0x1FFFFF);
                    if (shut[u] == gen) continue;
                    shut[u] = gen;
                    expanded++;
                    IntVec3 uc = new IntVec3(u % w, 0, u / w);
                    int ku = kinds[u];
                    if (ku == 1 && u != s && ReachabilityImmediate.CanReachImmediate(uc, dest, map, pe, p)) { found = u; break; }
                    for (int d = 0; d < 8; d++)
                    {
                        IntVec3 vc = new IntVec3(uc.x + DX[d], 0, uc.z + DZ[d]);
                        if (!vc.InBounds(map)) continue;
                        int v = vc.z * w + vc.x;
                        if (shut[v] == gen) continue;
                        if (kindSeen[v] != gen) { kindSeen[v] = gen; kinds[v] = (byte)Kind(map, grid, vc, ship); }
                        int kv = kinds[v];
                        if (kv == 0) continue;
                        int step = StepCost(map, ctx, ku, kv, uc, vc, d >= 4);
                        if (step < 0) continue;
                        int ng = gScore[u] + step;
                        if (seen[v] == gen && gScore[v] <= ng) continue;
                        seen[v] = gen; gScore[v] = ng; from[v] = u;
                        Push(((long)(ng + Guess(vc, goal)) << 21) | (long)v);
                    }
                }
                if (found < 0) return null;
                var cells = new List<IntVec3>();
                bool crosses = false;
                for (int i = found; i >= 0; i = from[i])
                {
                    if (kinds[i] == 2) { crosses = true; continue; }
                    cells.Add(new IntVec3(i % w, 0, i / w));
                }
                if (!crosses || cells.Count < 2) return null;
                PawnPath path = new PawnPath();
                for (int i = 0; i < cells.Count; i++) path.AddNode(cells[i]);
                curNodeF.SetValue(path, cells.Count - 1);
                totalCostF.SetValue(path, (float)gScore[found]);
                inUseF.SetValue(path, true);
                ours.Add(path, Marker);
                return path;
            }
        }

        // ------------------------------------------------------------------ handing the route over
        // The game would put in a request to its path finder here; when our route crosses a wall, it becomes the
        // holder's path at once and no request is made. Like the game's own, it starts where the holder is headed
        // next (they finish the step they're on); with nothing left of that step, the next tick moves them on.
        static bool Request_Pre(Pawn_PathFollower __instance, ref PathRequest __result)
        {
            try
            {
                Pawn p = pawnF.GetValue(__instance) as Pawn;
                if (!Usable(p)) return true;
                LocalTargetInfo dest = (LocalTargetInfo)destF.GetValue(__instance);
                if (!dest.IsValid || (dest.HasThing && dest.Thing.MapHeld != p.Map)) return true;
                PathEndMode pe = (PathEndMode)peModeF.GetValue(__instance);
                IntVec3 next = (IntVec3)nextCellF.GetValue(__instance);
                IntVec3 start = next.IsValid && next.InBounds(p.Map) && next.WalkableBy(p.Map, p) ? next : p.Position;
                PawnPath path = Route(p, start, dest, pe);
                if (path == null) return true;
                PawnPath old = curPathF.GetValue(__instance) as PawnPath;
                if (old != null) old.Dispose();
                curPathF.SetValue(__instance, path);
                lastPathedF.SetValue(__instance, dest.Cell);
                if (lastMovedF != null) lastMovedF.SetValue(__instance, Find.TickManager.TicksGame);
                if (staleF != null) staleF.SetValue(__instance, false);
                if (!next.IsValid || next != start) nextCellF.SetValue(__instance, p.Position);
                __result = null;
                return false;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] roc pinion route: " + e, 81223333); return true; }
        }

        // The game re-checks a path as it goes and throws it away if the next cells aren't all walkable side by
        // side; a jump over a wall corner looks like that. While the destination hasn't moved and the cells the
        // route stops on are still open ground, a crossing route is kept.
        static void Need_Post(Pawn_PathFollower __instance, ref bool __result)
        {
            if (!__result) return;
            try
            {
                PawnPath path = curPathF.GetValue(__instance) as PawnPath;
                object o;
                if (path == null || !ours.TryGetValue(path, out o) || !path.Found || path.NodesLeftCount <= 0) return;
                Pawn p = pawnF.GetValue(__instance) as Pawn;
                if (!Usable(p)) return;
                LocalTargetInfo dest = (LocalTargetInfo)destF.GetValue(__instance);
                if (!dest.IsValid || (dest.HasThing && (!dest.Thing.Spawned || dest.Thing.Map != p.Map))) return;
                if ((IntVec3)lastPathedF.GetValue(__instance) != dest.Cell) return;
                int left = Math.Min(20, path.NodesLeftCount);
                for (int i = 0; i < left; i++) if (!path.Peek(i).WalkableBy(p.Map, p)) return;
                __result = false;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] roc pinion route check: " + e, 81223335); }
        }

        // Leaving the ground: dust where they jump.
        static void Setup_Post(Pawn_PathFollower __instance)
        {
            try
            {
                Pawn p = pawnF.GetValue(__instance) as Pawn;
                if (p == null || !p.Spawned || !Holds(p)) return;
                IntVec3 next = (IntVec3)nextCellF.GetValue(__instance);
                if (!next.IsValid || Gap(p.Position, next) <= 1) return;
                FleckMaker.ThrowDustPuff(p.Position.ToVector3Shifted(), p.Map, 1.3f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] roc pinion jump: " + e, 81223336); }
        }

        static int Gap(IntVec3 a, IntVec3 b) { return Math.Max(Math.Abs(a.x - b.x), Math.Abs(a.z - b.z)); }

        // A jump over a wall takes as long as walking the same distance (the game prices a move by one step).
        static void Cost_Post(Pawn pawn, IntVec3 c, ref float __result)
        {
            if (pawn == null || !pawn.Spawned) return;
            int gap = Gap(pawn.Position, c);
            if (gap > 1 && Holds(pawn)) __result *= gap;
        }

        // ------------------------------------------------------------------ reaching walled-off places
        class Sky { public int tick; public PathGrid grid; public int[] label; }
        static readonly ConditionalWeakTable<Map, Sky> skies = new ConditionalWeakTable<Map, Sky>();

        static int[] Labels(Map map, PathingContext ctx)
        {
            Sky sky = skies.GetOrCreateValue(map);
            int now = Find.TickManager.TicksGame;
            int n = map.Size.x * map.Size.z;
            if (sky.label != null && sky.grid == ctx.pathGrid && sky.label.Length == n && now - sky.tick < SkyTicks && now >= sky.tick) return sky.label;
            int w = map.Size.x;
            PathGrid grid = ctx.pathGrid;
            Pawn ship = DeckShip(map);
            var kind = new byte[n];
            for (int i = 0; i < n; i++) kind[i] = (byte)Kind(map, grid, new IntVec3(i % w, 0, i / w), ship);
            var label = new int[n];
            for (int i = 0; i < n; i++) label[i] = -1;
            var queue = new int[n];
            int next = 0;
            for (int s = 0; s < n; s++)
            {
                if (kind[s] == 0 || label[s] >= 0) continue;
                int head = 0, tail = 0;
                queue[tail++] = s; label[s] = next;
                while (head < tail)
                {
                    int u = queue[head++];
                    IntVec3 uc = new IntVec3(u % w, 0, u / w);
                    for (int d = 0; d < 8; d++)
                    {
                        IntVec3 vc = new IntVec3(uc.x + DX[d], 0, uc.z + DZ[d]);
                        if (!vc.InBounds(map)) continue;
                        int v = vc.z * w + vc.x;
                        if (kind[v] == 0 || label[v] >= 0) continue;
                        if (StepCost(map, ctx, kind[u], kind[v], uc, vc, d >= 4) < 0) continue;
                        label[v] = next;
                        queue[tail++] = v;
                    }
                }
                next++;
            }
            sky.label = label; sky.grid = grid; sky.tick = now;
            return label;
        }

        static void CanReach_Post(Reachability __instance, IntVec3 start, LocalTargetInfo dest, PathEndMode peMode, TraverseParms traverseParams, ref bool __result)
        {
            if (__result) return;
            Pawn p = traverseParams.pawn;
            if (p == null || !Holds(p)) return;
            try
            {
                if (!Usable(p) || p.Map.reachability != __instance || !dest.IsValid || !start.InBounds(p.Map)) return;
                Map map = p.Map;
                if (dest.HasThing && dest.Thing.MapHeld != map) return;
                lock (Gate)
                {
                    int[] label = Labels(map, map.pathing.For(p));
                    int w = map.Size.x;
                    int a = label[start.z * w + start.x];
                    if (a < 0) return;
                    CellRect r = dest.HasThing ? dest.Thing.OccupiedRect().ExpandedBy(1) : CellRect.SingleCell(dest.Cell).ExpandedBy(1);
                    foreach (IntVec3 c in r)
                    {
                        if (!c.InBounds(map) || label[c.z * w + c.x] != a || !c.WalkableBy(map, p)) continue;
                        if (ReachabilityImmediate.CanReachImmediate(c, dest, map, peMode, p)) { __result = true; return; }
                    }
                    if (dest.HasThing && dest.Thing.def.hasInteractionCell)
                    {
                        IntVec3 ic = dest.Thing.InteractionCell;
                        if (ic.InBounds(map) && label[ic.z * w + ic.x] == a && ic.WalkableBy(map, p)
                            && ReachabilityImmediate.CanReachImmediate(ic, dest, map, peMode, p)) __result = true;
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] roc pinion reach: " + e, 81223334); }
        }
    }
}
