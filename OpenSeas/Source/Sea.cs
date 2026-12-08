// Which maps are "at sea", and which cells are open water.
using System;
using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace OpenSeas
{
    public static class Sea
    {
        static TerrainDef oceanDeep, oceanShallow;
        static readonly Dictionary<int, bool> seaMaps = new Dictionary<int, bool>();
        static readonly Dictionary<int, Map> seaOwners = new Dictionary<int, Map>();      // map ids restart in every game: the answer is only for this Map

        static void Resolve()
        {
            if (oceanDeep != null) return;
            oceanDeep = DefDatabase<TerrainDef>.GetNamedSilentFail("WaterOceanDeep");
            oceanShallow = DefDatabase<TerrainDef>.GetNamedSilentFail("WaterOceanShallow");
        }

        // Ocean / lake tiles, the raft mod's sea maps and islands, and coastal maps with real deep ocean.
        public static bool IsSeaMap(Map map)
        {
            if (map == null) return false;
            bool r;
            Map owner;
            if (seaMaps.TryGetValue(map.uniqueID, out r) && seaOwners.TryGetValue(map.uniqueID, out owner) && owner == map) return r;
            r = Compute(map);
            seaMaps[map.uniqueID] = r; seaOwners[map.uniqueID] = map;
            return r;
        }

        static bool Compute(Map map)
        {
            try
            {
                if (IsDeckMap(map)) return false;
                if (Cesspit.IsPit(map)) return false;      // THE CESSPIT: calm, not a sea of the mods' own
                if (map.generatorDef != null && (map.generatorDef.defName == "MVO_MapGeneratorSea" || map.generatorDef.defName == OceanOverhaulShips.SeaBattleMap)) return true;
                Tile t = map.TileInfo;
                if (t != null && t.WaterCovered) return true;
                if (t != null && t.Mutators != null)
                    foreach (TileMutatorDef m in t.Mutators)
                        if (m != null && m.Worker != null && m.Worker.GetType().Name == "TileMutatorWorker_Island") return true;
                // Coasts: enough open ocean on the map to have swells.
                Resolve();
                if (oceanDeep == null) return false;
                int deep = 0, n = 0;
                foreach (IntVec3 c in map.AllCells)
                {
                    if ((++n & 7) != 0) continue;           // sample every 8th cell
                    if (map.terrainGrid.TerrainAt(c) == oceanDeep) deep++;
                }
                return deep * 8 >= 1500;
            }
            catch { return false; }
        }

        // A ship's deck map. The quick test is the map's parent (Vehicle Map Framework's MapParent_Vehicle), but not every
        // deck has that parent: Ocean Overhaul rebuilds and resizes its decks, and a deck's upper floors belong to the
        // ground floor. So when the parent says no, Vehicle Map Framework's own list of decks is asked (the same one its
        // placement checks use).
        static bool vmfTried;
        static Func<Map, object> vmfDeckParent;

        public static bool IsDeckMap(Map map)
        {
            if (map == null) return false;
            if (map.Parent != null && map.Parent.GetType().FullName.StartsWith("VehicleMapFramework")) return true;
            if (!vmfTried)
            {
                vmfTried = true;
                try
                {
                    Type comp = HarmonyLib.AccessTools.TypeByName("VehicleMapFramework.VehicleMapParentsComponent");
                    System.Reflection.MethodInfo m = comp == null ? null : HarmonyLib.AccessTools.Method(comp, "GetCachedVehicle", new[] { typeof(Map) });
                    if (m != null) vmfDeckParent = (Func<Map, object>)Delegate.CreateDelegate(typeof(Func<Map, object>), m);
                }
                catch (Exception e) { Log.Warning("[Open Seas] Vehicle Map Framework's deck list not found: " + e.Message); }
            }
            if (vmfDeckParent == null) return false;
            try { return vmfDeckParent(map) != null; } catch { return false; }
        }

        public static bool IsOpenWater(IntVec3 c, Map map)
        {
            Resolve();
            if (!c.InBounds(map)) return false;
            TerrainDef t = map.terrainGrid.TerrainAt(c);
            return t != null && (t == oceanDeep || (t.IsWater && t.passability == Traversability.Impassable) || t.defName.StartsWith("MVO_Water"));
        }

        public static bool IsSeaWater(IntVec3 c, Map map)
        {
            Resolve();
            if (!c.InBounds(map)) return false;
            TerrainDef t = map.terrainGrid.TerrainAt(c);
            return t != null && (t == oceanDeep || t == oceanShallow || t.defName.StartsWith("MVO_Water"));
        }

        // Absolute latitude of the map's tile, 0 (equator) to 90 (pole).
        public static float Latitude(Map map)
        {
            try { return Math.Abs(Find.WorldGrid.LongLatOf(map.Tile).y); } catch { return 30f; }
        }

        public static void Forget(Map map) { if (map != null) seaMaps.Remove(map.uniqueID); }
    }
}
