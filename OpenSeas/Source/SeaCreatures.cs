// Sea creatures keep off the shore - and nothing more. Their own behaviour is the game's, untouched:
//  - their paths go round land (land costs them what a no-go area costs anyone), so they swim around islands and
//    spits to get where they are going;
//  - for one in the water, a place on land is out of reach - nothing sends it there (food, rest, anything ashore is
//    simply not chosen);
//  - should a path still lead onto land (no way round by water), it stops at the water's edge and drops that task.
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Unity.Collections;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class SeaCreatures
    {
        static readonly Dictionary<ThingDef, bool> aquatic = new Dictionary<ThingDef, bool>();
        static FieldInfo patherPawnF;

        public static void Patch(Harmony h, List<string> notes)
        {
            patherPawnF = AccessTools.Field(typeof(Pawn_PathFollower), "pawn");
            var done = new List<string>();
            // paths round the land
            foreach (MethodInfo m in typeof(PathFinder).GetMethods(BindingFlags.Public | BindingFlags.Instance))
            {
                if (m.Name != "CreateRequest") continue;
                bool hasPawn = false, hasCust = false;
                foreach (ParameterInfo pi in m.GetParameters()) { if (pi.Name == "pawn" && pi.ParameterType == typeof(Pawn)) hasPawn = true; if (pi.Name == "customizer") hasCust = true; }
                if (!hasPawn || !hasCust) continue;
                try { h.Patch(m, new HarmonyMethod(typeof(SeaCreatures), "Request_Pre")); if (!done.Contains("paths round the land")) done.Add("paths round the land"); }
                catch (Exception e) { done.Add("paths FAILED: " + e.Message); }
            }
            // land out of reach
            MethodInfo reach = AccessTools.Method(typeof(Reachability), "CanReach", new[] { typeof(IntVec3), typeof(LocalTargetInfo), typeof(PathEndMode), typeof(TraverseParms) });
            if (reach != null)
            {
                try { h.Patch(reach, null, new HarmonyMethod(typeof(SeaCreatures), "Reach_Post")); done.Add("land out of reach"); }
                catch (Exception e) { done.Add("reach FAILED: " + e.Message); }
            }
            // a step onto land: stop, drop the task
            MethodInfo step = AccessTools.Method(typeof(Pawn_PathFollower), "SetupMoveIntoNextCell");
            if (step != null && patherPawnF != null)
            {
                try { h.Patch(step, new HarmonyMethod(typeof(SeaCreatures), "Step_Pre") { priority = Priority.First }); done.Add("no step ashore"); }
                catch (Exception e) { done.Add("step FAILED: " + e.Message); }
            }
            MethodInfo tick = AccessTools.Method(typeof(TickManager), "DoSingleTick");
            if (tick != null) { try { h.Patch(tick, null, new HarmonyMethod(typeof(SeaCreatures), "Tick_Post")); } catch { } }
            notes.Add("sea creatures keep off the shore (" + string.Join(", ", done.ToArray()) + ")");
        }

        public static bool IsAquatic(Pawn p)
        {
            if (p == null || p.def == null || p.RaceProps == null || !p.RaceProps.Animal) return false;
            bool v;
            if (aquatic.TryGetValue(p.def, out v)) return v;
            v = false;
            ThingDef d = p.def;
            if (d.modExtensions != null)
                foreach (DefModExtension e in d.modExtensions)
                {
                    string n = e.GetType().Name;
                    if (n.Contains("SeaLife") || n.Contains("AtHomeInWater") || n.Contains("Aquatic")) { v = true; break; }
                }
            if (!v && d.comps != null)
                foreach (CompProperties c in d.comps)
                    if (c != null && c.GetType().Name.Contains("SwimHeight")) { v = true; break; }
            if (!v && d.race != null && d.race.body != null && d.race.body.defName.IndexOf("Fish", StringComparison.OrdinalIgnoreCase) >= 0) v = true;
            if (!v) { try { v = SeaLife.IsAquaticKind(p.kindDef); } catch { } }
            aquatic[d] = v;
            return v;
        }

        static bool Water(IntVec3 c, Map map)
        {
            if (map == null || !c.InBounds(map)) return false;
            TerrainDef t = c.GetTerrain(map);
            return t != null && t.IsWater;
        }

        // ---- paths round the land: land costs as much as a no-go area (the game's own weight for that)
        class SeaGrid : PathRequest.IPathGridCustomizer
        {
            public NativeArray<ushort> grid;
            public bool[] nearShore;                      // water within two cells of land
            public int built = -999999;
            public NativeArray<ushort> GetOffsetGrid() { return grid; }
        }
        static readonly Dictionary<int, SeaGrid> seaGrids = new Dictionary<int, SeaGrid>();

        static SeaGrid GridFor(Map map)
        {
            SeaGrid g;
            if (!seaGrids.TryGetValue(map.uniqueID, out g)) { g = new SeaGrid(); seaGrids[map.uniqueID] = g; }
            int now = Find.TickManager.TicksGame;
            if (!g.grid.IsCreated) { g.grid = new NativeArray<ushort>(map.cellIndices.NumGridCells, Allocator.Persistent, NativeArrayOptions.ClearMemory); g.built = -999999; }
            if (g.built < 0 || now - g.built > 60000)
            {
                g.built = now;
                int n = map.cellIndices.NumGridCells;
                bool[] land = new bool[n];
                for (int i = 0; i < n; i++) { TerrainDef t = map.terrainGrid.TerrainAt(i); land[i] = t == null || !t.IsWater; }
                if (g.nearShore == null || g.nearShore.Length != n) g.nearShore = new bool[n];
                int w = map.Size.x, hgt = map.Size.z;
                for (int i = 0; i < n; i++)
                {
                    if (land[i]) { g.grid[i] = 10000; g.nearShore[i] = false; continue; }
                    // the water along the shore: passable, but kept off (costs as much as rough ground)
                    int x = i % w, z = i / w;
                    bool near = false;
                    for (int dz = -2; dz <= 2 && !near; dz++)
                        for (int dx = -2; dx <= 2 && !near; dx++)
                        {
                            int xx = x + dx, zz = z + dz;
                            if (xx < 0 || zz < 0 || xx >= w || zz >= hgt) continue;
                            if (land[zz * w + xx]) near = true;
                        }
                    g.nearShore[i] = near;
                    g.grid[i] = (ushort)(near ? 600 : 0);
                }
            }
            return g;
        }

        static void Request_Pre(Pawn pawn, ref PathRequest.IPathGridCustomizer customizer)
        {
            try
            {
                if (customizer != null || pawn == null || !pawn.Spawned || !IsAquatic(pawn)) return;
                if (!Water(pawn.Position, pawn.Map)) return;
                customizer = GridFor(pawn.Map);
            }
            catch { }
        }

        // ---- land out of reach, for one in the water
        static void Reach_Post(LocalTargetInfo __1, TraverseParms __3, ref bool __result)
        {
            if (!__result) return;
            try
            {
                Pawn p = __3.pawn;
                if (p == null || !p.Spawned || !IsAquatic(p)) return;
                Map map = p.Map;
                if (!Water(p.Position, map)) return;
                IntVec3 c = __1.Cell;
                if (!c.InBounds(map)) return;
                if (!Water(c, map)) { __result = false; return; }
                // nor the water hard against the shore - unless it is in that strip already (it is never shut in)
                SeaGrid g = GridFor(map);
                if (g.nearShore != null && g.nearShore[map.cellIndices.CellToIndex(c)] && !g.nearShore[map.cellIndices.CellToIndex(p.Position)]) __result = false;
            }
            catch { }
        }

        // ---- a step onto land: it stops at the edge and drops what it was doing
        static readonly HashSet<Pawn> drop = new HashSet<Pawn>();
        static bool Step_Pre(Pawn_PathFollower __instance)
        {
            try
            {
                Pawn p = patherPawnF.GetValue(__instance) as Pawn;
                if (p == null || !p.Spawned || !IsAquatic(p)) return true;
                Map map = p.Map;
                if (!Water(p.Position, map)) return true;
                PawnPath path = __instance.curPath;
                if (path == null || path.NodesLeftCount <= 1) return true;
                if (Water(path.Peek(1), map)) return true;
                __instance.StopDead();
                lock (drop) drop.Add(p);
                return false;
            }
            catch { return true; }
        }

        static void Tick_Post()
        {
            if (drop.Count == 0) return;
            List<Pawn> list;
            lock (drop) { list = new List<Pawn>(drop); drop.Clear(); }
            foreach (Pawn p in list)
            {
                try { if (p.Spawned && !p.Dead && p.jobs != null && p.CurJob != null) p.jobs.EndCurrentJob(JobCondition.Incompletable); } catch { }
            }
        }
    }
}
