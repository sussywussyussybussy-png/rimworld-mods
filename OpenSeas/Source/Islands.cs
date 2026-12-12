// STAY ON YOUR OWN ISLAND (the user, 11 Dec: "make them only pursue tasks within their own island ... treat the ocean
// as uncrossable even though it really isn't"). A map's dry land and shallow water, joined by bridges, falls into
// islands; deep water (what swimmers drown in, Exhaustion.IsDeep) parts them. For a colonist who is not drafted,
// anything on another island is forbidden, the way a place outside their allowed area is: work, hauling, food, beds.
// Things out in the water itself are not held back by this, and a pawn who is swimming has no island, so may go
// anywhere (back to land, most of all). Drafted pawns go where they are sent.
// The islands are worked out again when the ground changes (built bridges, tides), at most every few seconds.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class Islands
    {
        class Data { public int[] id; public int version = -1; public int madeAt = -999999; }

        static readonly Dictionary<int, Data> maps = new Dictionary<int, Data>();
        static int version;                          // bumped whenever any map's ground changes
        const int RecountEvery = 250;                // ticks: no more often than this while the ground keeps changing

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                MethodInfo thing = AccessTools.Method(typeof(ForbidUtility), "IsForbidden", new[] { typeof(Thing), typeof(Pawn) });
                MethodInfo cell = AccessTools.Method(typeof(ForbidUtility), "IsForbidden", new[] { typeof(IntVec3), typeof(Pawn) });
                if (thing == null || cell == null) { notes.Add("own island: ForbidUtility changed; not added"); return; }
                h.Patch(thing, null, new HarmonyMethod(typeof(Islands), "Thing_Post"));
                h.Patch(cell, null, new HarmonyMethod(typeof(Islands), "Cell_Post"));
                var bump = new HarmonyMethod(typeof(Islands), "Changed_Post");
                foreach (MethodInfo m in typeof(TerrainGrid).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    if (m.IsAbstract || m.IsGenericMethodDefinition) continue;
                    if (m.Name == "SetTerrain" || m.Name == "RemoveTopLayer" || m.Name == "SetUnderTerrain" || m.Name == "SetFoundation" || m.Name == "RemoveFoundation")
                        h.Patch(m, null, bump);
                }
                notes.Add("colonists keep to their own island (deep water parts them)");
            }
            catch (Exception e) { notes.Add("own island: not added (" + e.Message + ")"); }
        }

        static void Changed_Post() { version++; }

        static void Thing_Post(Thing t, Pawn pawn, ref bool __result)
        {
            if (__result || t == null || !t.Spawned) return;
            try { if (OffIsland(pawn, t.Map, t.Position)) __result = true; } catch { }
        }

        static void Cell_Post(IntVec3 c, Pawn pawn, ref bool __result)
        {
            if (__result || pawn == null) return;
            try { if (OffIsland(pawn, pawn.Map, c)) __result = true; } catch { }
        }

        // Is this place on a different island from the pawn, for a pawn this applies to?
        public static bool OffIsland(Pawn pawn, Map map, IntVec3 c)
        {
            if (pawn == null || map == null || !pawn.Spawned || pawn.Map != map || pawn.Faction == null || !pawn.Faction.IsPlayer) return false;
            if (pawn.Drafted || pawn.InMentalState || pawn.Dead) return false;
            if (!c.InBounds(map)) return false;
            int[] ids = Ids(map);
            if (ids == null) return false;
            int mine = ids[map.cellIndices.CellToIndex(pawn.Position)];
            if (mine <= 0) return false;                                    // swimming: no island to keep to
            int theirs = ids[map.cellIndices.CellToIndex(c)];
            return theirs > 0 && theirs != mine;
        }

        // Each cell's island (1 and up), or 0 for deep water.
        static int[] Ids(Map map)
        {
            Data d;
            if (!maps.TryGetValue(map.uniqueID, out d)) { d = new Data(); maps[map.uniqueID] = d; }
            int now = Find.TickManager != null ? Find.TickManager.TicksGame : 0;
            if (d.id == null || (d.version != version && now - d.madeAt >= RecountEvery))
            {
                d.id = Count(map);
                d.version = version;
                d.madeAt = now;
            }
            return d.id;
        }

        static int[] Count(Map map)
        {
            int n = map.cellIndices.NumGridCells;
            var land = new bool[n];
            TerrainGrid tg = map.terrainGrid;
            for (int i = 0; i < n; i++) land[i] = !Exhaustion.IsDeep(tg.TerrainAt(i));
            var id = new int[n];
            int next = 0;
            var queue = new Queue<int>();
            int w = map.Size.x, hgt = map.Size.z;
            for (int start = 0; start < n; start++)
            {
                if (!land[start] || id[start] != 0) continue;
                next++;
                id[start] = next;
                queue.Enqueue(start);
                while (queue.Count > 0)
                {
                    int i = queue.Dequeue();
                    int x = i % w, z = i / w;
                    for (int dz = -1; dz <= 1; dz++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            if (dx == 0 && dz == 0) continue;
                            int nx = x + dx, nz = z + dz;
                            if (nx < 0 || nz < 0 || nx >= w || nz >= hgt) continue;
                            int j = nz * w + nx;
                            if (!land[j] || id[j] != 0) continue;
                            id[j] = next;
                            queue.Enqueue(j);
                        }
                }
            }
            return id;
        }
    }
}

namespace OpenSeas
{
    // KT Chill Out's "Go Swimming" right-click option is hidden for drafted pawns (the user, 11 Dec), so a right-click
    // on water moves them instead of opening a menu.
    public static class NoDraftedSwimOption
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                Type t = AccessTools.TypeByName("FloatMenuOptionProvider_Swim");
                if (t == null) foreach (Type x in GenTypes.AllTypes) if (x.Name == "FloatMenuOptionProvider_Swim") { t = x; break; }
                if (t == null) return;
                int n = 0;
                foreach (MethodInfo m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                    if ((m.Name == "GetSingleOption" || m.Name == "GetSingleOptionFor") && m.ReturnType == typeof(FloatMenuOption))
                    { h.Patch(m, new HarmonyMethod(typeof(NoDraftedSwimOption), "Pre")); n++; }
                if (n > 0) notes.Add("Go Swimming: not offered to drafted pawns");
            }
            catch (Exception e) { notes.Add("Go Swimming for drafted pawns: not changed (" + e.Message + ")"); }
        }

        static bool Pre(object[] __args, ref FloatMenuOption __result)
        {
            for (int i = 0; i < __args.Length; i++)
            {
                FloatMenuContext c = __args[i] as FloatMenuContext;
                if (c == null) continue;
                Pawn p = c.FirstSelectedPawn;
                if (p != null && p.Drafted) { __result = null; return false; }
            }
            return true;
        }
    }

    // A drafted move into deep water right beside the shore or a boat (the user, 11 Dec). Achtung! takes drafted
    // right-clicks and swaps a clicked tile that is not "standable" for the nearest standable one within 2.9 tiles.
    // Deep water is only standable inside the game's own move order (Waves), so a click on water one or two tiles out
    // snapped back onto the shore or deck and the pawn stayed put; only clicks 3+ tiles out got through. Now a deep
    // water tile pawns can swim through is kept as the destination, both in Achtung's swap and in the game's own
    // "nearest good cell" search it calls next.
    public static class SwimMoveOrders
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            int n = 0;
            try
            {
                MethodInfo anchor = AccessTools.Method(AccessTools.TypeByName("AchtungMod.Tools"), "TryGetStandableMoveAnchor");
                if (anchor != null) { h.Patch(anchor, new HarmonyMethod(typeof(SwimMoveOrders), "Anchor_Prefix")); n++; }
            }
            catch (Exception e) { Log.Warning("[Open Seas] could not let Achtung moves end in deep water: " + e.Message); }
            try
            {
                MethodInfo best = AccessTools.Method(typeof(RCellFinder), "BestOrderedGotoDestNear");
                if (best != null) { h.Patch(best, null, new HarmonyMethod(typeof(SwimMoveOrders), "Best_Post")); n++; }
            }
            catch (Exception e) { Log.Warning("[Open Seas] could not let move orders end in deep water: " + e.Message); }
            notes.Add("moves into deep water beside shore and boats: " + n + " of 2 places");
        }

        // A deep water tile a pawn could swim into, that the standable test turns away.
        public static bool SwimTile(IntVec3 c, Map map)
        {
            if (map == null || !c.IsValid || !c.InBounds(map)) return false;
            if (!Exhaustion.IsDeep(map.terrainGrid.TerrainAt(c))) return false;
            if (c.Standable(map)) return false;                                   // already fine
            if (c.GetEdifice(map) != null) return false;
            return map.pathing.Normal.pathGrid.Walkable(c);                       // swimming is on: pawns can path through it
        }

        static bool Anchor_Prefix(IntVec3 cell, Map map, ref IntVec3 result, ref bool __result)
        {
            try
            {
                if (!SwimTile(cell, map)) return true;
                result = cell;
                __result = true;
                return false;
            }
            catch { return true; }
        }

        static void Best_Post(object[] __args, ref IntVec3 __result)
        {
            try
            {
                if (__args == null || __args.Length < 2) return;
                IntVec3 root = (IntVec3)__args[0];
                Pawn p = __args[1] as Pawn;
                if (p == null || __result == root || p.Faction != Faction.OfPlayer) return;
                Map map = p.Map;
                if (!SwimTile(root, map)) return;
                Predicate<IntVec3> ok = __args.Length > 2 ? __args[2] as Predicate<IntVec3> : null;
                if (ok != null && !ok(root)) return;
                if (!map.pawnDestinationReservationManager.CanReserve(root, p, true)) return;
                if (!p.CanReach(root, PathEndMode.OnCell, Danger.Deadly)) return;
                __result = root;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] deep water move order: " + e.Message, 81229151); }
        }
    }
}
