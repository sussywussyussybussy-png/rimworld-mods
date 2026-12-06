// Ocean Floor + Ocean Overhaul, one sea: the code half (the XML half is Patches\Integration.xml).
//
//  * Ocean Floor's sea-floor maps get Ocean Overhaul's seabed map component (new maps and old saves alike), so its
//    water, air, dry rooms, farms, vents, ecology and every one of its (and its Events add-on's) underwater checks
//    see a seabed there.
//  * While colonists are on such a sea floor it is a target for the sea's events (the OB_SeaFloorHome tag), and an
//    event whose biomes say "the shelf" or "the abyss" is judged by the sea floor's own band instead of the land tile
//    above it (the game checks the world tile, which for a sea floor is the coast it lies under).
//  * Ocean Overhaul's tile features (coral reef, cold seep...) are not asked of Ocean Floor's sea floor.
//  * On Ocean Overhaul's seabeds (no vacuum there: its water is a property of the rooms), Ocean Floor's "is this cell
//    wet / is the map sealed / is there a dry place" tests ask Ocean Overhaul's medium instead.
// Everything is found by name; whatever is missing is skipped with a warning and the rest still works.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace OceanBridge
{
    [StaticConstructorOnStartup]
    public static class Integration
    {
        static Type seabedComp;
        static Func<Map, IntVec3, bool> submerged, dryRoom;
        static IncidentTargetTagDef seaFloorHome;
        static readonly HashSet<BiomeDef> ofBiomes = new HashSet<BiomeDef>(), ooBiomes = new HashSet<BiomeDef>();
        static readonly Dictionary<int, BiomeDef> bandBiome = new Dictionary<int, BiomeDef>();     // band -> Ocean Overhaul's core biome of that band
        static FieldInfo bandField;
        static Type bandExt;

        static Integration()
        {
            try { Setup(); }
            catch (Exception e) { Log.Error("[Ocean Bridge] one sea: " + e); }
        }

        static void Setup()
        {
            seabedComp = AccessTools.TypeByName("Mermaid.AC_SeabedMapComponent");
            bandExt = AccessTools.TypeByName("Mermaid.AC_BandExtension");
            bandField = bandExt == null ? null : AccessTools.Field(bandExt, "band");
            Type ofExt = AccessTools.TypeByName("Depths.SeaBiomeExtension");
            Type api = AccessTools.TypeByName("Mermaid.Api.ReefkinApi");
            submerged = Cell(api, "IsCellSubmerged");
            dryRoom = Cell(api, "IsCellInDryRoom");
            seaFloorHome = DefDatabase<IncidentTargetTagDef>.GetNamedSilentFail("OB_SeaFloorHome");

            // whose biome is whose (by their own makers' marks: Ocean Floor's sea floors are in vacuum)
            foreach (BiomeDef b in DefDatabase<BiomeDef>.AllDefsListForReading)
            {
                bool of = b.defName.StartsWith("DP_SeaFloor") || b.defName == "DP_Abyss";
                if (of) { ofBiomes.Add(b); continue; }
                if (bandExt != null && b.modExtensions != null)
                    foreach (DefModExtension x in b.modExtensions) if (bandExt.IsInstanceOfType(x)) { ooBiomes.Add(b); break; }
            }
            string[] core = { null, "AC_Shelf", "AC_Slope", "AC_AbyssalBiome", "AC_Hadal" };
            for (int i = 1; i < core.Length; i++) { BiomeDef d = DefDatabase<BiomeDef>.GetNamedSilentFail(core[i]); if (d != null) bandBiome[i] = d; }

            var h = new Harmony("local.oceanbridge.onesea");
            int ok = 0, all = 0;
            Hook(h, typeof(Map), "FinalizeInit", Type.EmptyTypes, null, "FinalizeInit_Post", ref ok, ref all);
            Hook(h, typeof(Map), "IncidentTargetTags", Type.EmptyTypes, null, "TargetTags_Post", ref ok, ref all);
            all++;
            MethodInfo canFire = AccessTools.Method(typeof(IncidentWorker), "CanFireNow", new[] { typeof(IncidentParms) });
            if (canFire != null)
            {
                h.Patch(canFire, new HarmonyMethod(typeof(Integration), "CanFireNow_Pre"), null, null, new HarmonyMethod(typeof(Integration), "CanFireNow_Fin"));
                ok++;
            }
            Hook(h, AccessTools.TypeByName("Mermaid.AC_SeaIncidentExtension"), "Allows", null, null, "TileFeatures_Post", ref ok, ref all);
            Type keep = AccessTools.TypeByName("Depths.KeepToWater");
            Hook(h, keep, "Wet", new[] { typeof(IntVec3), typeof(Map) }, null, "CellWet_Post", ref ok, ref all);
            Type mambo = AccessTools.TypeByName("Mambo.MamboSea");
            Hook(h, mambo, "Sealed", new[] { typeof(Map) }, null, "MapSealed_Post", ref ok, ref all);
            Hook(h, mambo, "InWater", new[] { typeof(IntVec3), typeof(Map) }, null, "CellWet_Post", ref ok, ref all);
            Hook(h, mambo, "Wet", new[] { typeof(IntVec3), typeof(Map) }, null, "CellWet_Post", ref ok, ref all);
            Hook(h, AccessTools.TypeByName("Depths.CompDivingAir"), "HasDryPlace", new[] { typeof(Map) }, null, "HasDryPlace_Post", ref ok, ref all);
            Log.Message("[Ocean Bridge] one sea: " + ofBiomes.Count + " Ocean Floor and " + ooBiomes.Count + " Ocean Overhaul underwater biomes, each counting for the other (" + ok + "/" + all + " hooks"
                + (seabedComp == null ? "; Ocean Overhaul's seabed component NOT found" : "") + (submerged == null ? "; its water test NOT found" : "") + ").");
        }

        static Func<Map, IntVec3, bool> Cell(Type api, string name)
        {
            MethodInfo m = api == null ? null : AccessTools.Method(api, name, new[] { typeof(Map), typeof(IntVec3) });
            if (m == null) { Log.Warning("[Ocean Bridge] Mermaid.Api.ReefkinApi." + name + " not found."); return null; }
            return (Func<Map, IntVec3, bool>)Delegate.CreateDelegate(typeof(Func<Map, IntVec3, bool>), m);
        }

        static void Hook(Harmony h, Type t, string name, Type[] args, string pre, string post, ref int ok, ref int all)
        {
            all++;
            MethodInfo m = t == null ? null : (args == null ? AccessTools.Method(t, name) : AccessTools.Method(t, name, args));
            if (m == null) { Log.Warning("[Ocean Bridge] one sea: could not hook " + (t == null ? "?" : t.FullName) + "." + name + "; skipped."); return; }
            h.Patch(m, pre == null ? null : new HarmonyMethod(typeof(Integration), pre), post == null ? null : new HarmonyMethod(typeof(Integration), post));
            ok++;
        }

        public static bool OceanFloorMap(Map map) { return map != null && map.Biome != null && ofBiomes.Contains(map.Biome); }
        public static bool OceanOverhaulMap(Map map) { return map != null && map.Biome != null && ooBiomes.Contains(map.Biome) && !map.Biome.inVacuum; }

        // ---- Ocean Overhaul's seabed component on Ocean Floor's sea floors (also on maps made before the bridge)
        static void FinalizeInit_Post(Map __instance)
        {
            if (seabedComp == null || !OceanFloorMap(__instance)) return;
            try
            {
                foreach (MapComponent c in __instance.components) if (seabedComp.IsInstanceOfType(c)) return;
                MapComponent comp = (MapComponent)Activator.CreateInstance(seabedComp, new object[] { __instance });
                __instance.components.Add(comp);
                comp.FinalizeInit();
            }
            catch (Exception e) { Log.ErrorOnce("[Ocean Bridge] giving the sea floor Ocean Overhaul's seabed: " + e, 0x0B51EA1); }
        }

        // ---- the sea floor, with colonists on it, is a home for the sea's events
        static void TargetTags_Post(Map __instance, ref IEnumerable<IncidentTargetTagDef> __result)
        {
            if (seaFloorHome == null || !OceanFloorMap(__instance) || __instance.mapPawns == null || __instance.mapPawns.FreeColonistsSpawnedCount == 0) return;
            var list = new List<IncidentTargetTagDef>();
            if (__result != null) list.AddRange(__result);
            if (!list.Contains(seaFloorHome)) list.Add(seaFloorHome);
            __result = list;
        }

        // ---- an event's biomes judged by the sea floor's band, not by the coast above it
        static void CanFireNow_Pre(IncidentWorker __instance, IncidentParms __0, ref bool __result, ref List<BiomeDef> __state)
        {
            __state = null;
            Map map = __0 == null ? null : __0.target as Map;
            IncidentDef def = __instance == null ? null : __instance.def;
            if (def == null || def.allowedBiomes == null || def.allowedBiomes.Count == 0 || !OceanFloorMap(map)) return;
            bool sea = false, fits = def.allowedBiomes.Contains(map.Biome);
            BiomeDef band = BandBiome(map.Biome);
            for (int i = 0; i < def.allowedBiomes.Count; i++) if (ooBiomes.Contains(def.allowedBiomes[i])) sea = true;
            if (!sea) return;                               // not one of the sea's events: as the game decides
            if (band != null && def.allowedBiomes.Contains(band)) fits = true;
            if (!fits) return;                              // another band's event: the tile check says no, as it should
            __state = def.allowedBiomes;
            def.allowedBiomes = null;                       // the band fits: let the rest of the checks decide
        }

        static Exception CanFireNow_Fin(IncidentWorker __instance, List<BiomeDef> __state, Exception __exception)
        {
            if (__state != null && __instance != null && __instance.def != null) __instance.def.allowedBiomes = __state;
            return __exception;
        }

        static BiomeDef BandBiome(BiomeDef b)
        {
            if (b == null || b.modExtensions == null || bandField == null) return null;
            foreach (DefModExtension x in b.modExtensions)
            {
                if (!bandExt.IsInstanceOfType(x)) continue;
                int band = Convert.ToInt32(bandField.GetValue(x));
                BiomeDef d;
                return bandBiome.TryGetValue(band, out d) ? d : null;
            }
            return null;
        }

        // ---- tile features (a coral reef here, a cold seep there) are a thing of Ocean Overhaul's world tiles
        static void TileFeatures_Post(IIncidentTarget __0, ref bool __result)
        {
            if (!__result && OceanFloorMap(__0 as Map)) __result = true;
        }

        // ---- on Ocean Overhaul's seabeds, Ocean Floor's water is Ocean Overhaul's water
        static void CellWet_Post(IntVec3 __0, Map __1, ref bool __result)
        {
            if (submerged == null || !OceanOverhaulMap(__1) || !__0.InBounds(__1)) return;
            __result = submerged(__1, __0);
        }

        static void MapSealed_Post(Map __0, ref bool __result)
        {
            if (!__result && OceanOverhaulMap(__0)) __result = true;
        }

        static readonly Dictionary<int, KeyValuePair<int, bool>> dryCache = new Dictionary<int, KeyValuePair<int, bool>>();
        static void HasDryPlace_Post(Map __0, ref bool __result)
        {
            if (dryRoom == null || !OceanOverhaulMap(__0)) return;
            int now = Find.TickManager == null ? 0 : Find.TickManager.TicksGame;
            KeyValuePair<int, bool> c;
            if (dryCache.TryGetValue(__0.uniqueID, out c) && now - c.Key < 250 && now >= c.Key) { __result = c.Value; return; }
            bool any = false;
            try
            {
                foreach (Room r in __0.regionGrid.AllRooms)
                {
                    if (r == null || r.IsDoorway || r.PsychologicallyOutdoors || r.CellCount == 0) continue;
                    foreach (IntVec3 cell in r.Cells) { any = dryRoom(__0, cell); break; }
                    if (any) break;
                }
            }
            catch (Exception) { }
            dryCache[__0.uniqueID] = new KeyValuePair<int, bool>(now, any);
            __result = any;
        }
    }
}
