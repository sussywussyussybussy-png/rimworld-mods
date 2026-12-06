// One drowning under the sea.
//
// Ocean Floor's sea floors are maps in vacuum: its "drowning" is the game's vacuum exposure under another name, and
// with it come vacuum burns. Ocean Overhaul's seabeds have a drowning of their own (AC_Drowning: holding breath,
// struggling, drowning; better within seconds in a dry room). Since the bridge gives Ocean Floor's sea floors Ocean
// Overhaul's seabed, a pawn there got BOTH, each counting up on its own.
//
// Now there is one: Ocean Overhaul's, on every seabed of either mod. On an Ocean Floor sea floor where Ocean
// Overhaul's drowning is at work, the game's vacuum exposure and vacuum burns are not given to pawns at all (and a
// vacuum exposure already there is taken off). Nothing else of the vacuum is touched: rooms still flood and dry,
// plants, doors, fires and Ocean Floor's air tanks work as before.
//
// What protects is unchanged and already shared: Ocean Overhaul's water breathing counts the pawn's final vacuum
// resistance (which is what Ocean Floor's helmets and their air tanks give, and lose when the tank is empty), and the
// rate is the same arithmetic in both (0.02 a second, times what is not protected).
//
// Found by name; if Ocean Overhaul's drowning is missing, or switched off, or not at work on the map, or the pawn's
// kind is not given it, the game's vacuum exposure is left alone, so nobody ever ends up with no drowning at all.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace OceanBridge
{
    [StaticConstructorOnStartup]
    public static class OneDrowning
    {
        static Type giverT;
        static MethodInfo mediumOf;
        static PropertyInfo activeOnMap;
        static FieldInfo killSwitch;
        static readonly Dictionary<ThingDef, bool> raceDrowns = new Dictionary<ThingDef, bool>();
        static readonly Dictionary<int, KeyValuePair<int, bool>> mapActive = new Dictionary<int, KeyValuePair<int, bool>>();

        static OneDrowning()
        {
            try { Setup(); }
            catch (Exception e) { Log.Error("[Ocean Bridge] one drowning: " + e); }
        }

        static void Setup()
        {
            giverT = AccessTools.TypeByName("Mermaid.HediffGiver_AC_Drowning");
            Type medium = AccessTools.TypeByName("Mermaid.SpeciesMedium");
            mediumOf = medium == null ? null : AccessTools.Method(medium, "Of", new[] { typeof(Map) });
            Type comp = AccessTools.TypeByName("Mermaid.MapComponent_AC_Medium");
            activeOnMap = comp == null ? null : AccessTools.Property(comp, "ActiveOnMap");
            Type kill = AccessTools.TypeByName("Mermaid.KillSwitch");
            killSwitch = kill == null ? null : AccessTools.Field(kill, "Off");
            if (giverT == null || mediumOf == null || activeOnMap == null || DefDatabase<HediffDef>.GetNamedSilentFail("AC_Drowning") == null)
            {
                Log.Warning("[Ocean Bridge] one drowning: Ocean Overhaul's drowning was not found; Ocean Floor keeps its own.");
                return;
            }

            var h = new Harmony("local.oceanbridge.onedrowning");
            int ok = 0;
            Type vac = AccessTools.TypeByName("Verse.VacuumUtility");
            MethodInfo tick = vac == null ? null : AccessTools.Method(vac, "PawnVacuumTickInterval");
            if (tick != null) { h.Patch(tick, new HarmonyMethod(typeof(OneDrowning), "VacuumTick_Pre")); ok++; }
            else Log.Warning("[Ocean Bridge] one drowning: the game's vacuum exposure was not found; both drownings stay.");
            Type burnT = AccessTools.TypeByName("Verse.HediffGiver_VacuumBurn");
            MethodInfo burn = burnT == null ? null : AccessTools.Method(burnT, "OnIntervalPassed");
            if (burn != null) { h.Patch(burn, new HarmonyMethod(typeof(OneDrowning), "VacuumBurn_Pre")); ok++; }
            else Log.Warning("[Ocean Bridge] one drowning: the game's vacuum burns were not found; they stay on Ocean Floor's sea floors.");
            Log.Message("[Ocean Bridge] one drowning: Ocean Overhaul's, on Ocean Floor's sea floors too (" + ok + "/2 hooks).");
        }

        // Is this pawn's kind given Ocean Overhaul's drowning at all?
        static bool RaceDrowns(Pawn p)
        {
            bool yes;
            if (raceDrowns.TryGetValue(p.def, out yes)) return yes;
            yes = false;
            List<HediffGiverSetDef> sets = p.RaceProps == null ? null : p.RaceProps.hediffGiverSets;
            if (sets != null)
                for (int i = 0; i < sets.Count && !yes; i++)
                {
                    List<HediffGiver> givers = sets[i] == null ? null : sets[i].hediffGivers;
                    if (givers == null) continue;
                    for (int j = 0; j < givers.Count; j++) if (giverT.IsInstanceOfType(givers[j])) { yes = true; break; }
                }
            raceDrowns[p.def] = yes;
            return yes;
        }

        // Is Ocean Overhaul's water at work on this map? (asked again every few seconds)
        static bool MapActive(Map map)
        {
            int now = Find.TickManager == null ? 0 : Find.TickManager.TicksGame;
            KeyValuePair<int, bool> c;
            if (mapActive.TryGetValue(map.uniqueID, out c) && now >= c.Key && now - c.Key < 250) return c.Value;
            bool on = false;
            try
            {
                object m = mediumOf.Invoke(null, new object[] { map });
                on = m != null && (bool)activeOnMap.GetValue(m, null);
            }
            catch (Exception) { on = false; }
            mapActive[map.uniqueID] = new KeyValuePair<int, bool>(now, on);
            return on;
        }

        // Does Ocean Overhaul's drowning stand in for the vacuum's, for this pawn here?
        public static bool Rules(Pawn p, Map map)
        {
            if (giverT == null || p == null || map == null || !Bridge.OnOceanFloorMap(map)) return false;
            if (killSwitch != null && (bool)killSwitch.GetValue(null)) return false;
            return RaceDrowns(p) && MapActive(map);
        }

        // Verse.VacuumUtility.PawnVacuumTickInterval(Pawn, int): the one place vacuum exposure is added.
        static bool VacuumTick_Pre(Pawn __0, int __1)
        {
            try
            {
                if (__0 == null || !__0.Spawned) return true;
                Map map = __0.Map;
                if (map == null || map.Biome == null || !map.Biome.inVacuum) return true;      // (the game does nothing there either)
                if (!__0.IsHashIntervalTick(60, __1)) return true;                               // (nor between its own steps)
                if (!Rules(__0, map)) return true;
                Hediff old = __0.health == null ? null : __0.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.VacuumExposure, false);
                if (old != null) __0.health.RemoveHediff(old);
                return false;
            }
            catch (Exception e)
            {
                Log.ErrorOnce("[Ocean Bridge] one drowning: " + e, 0x0B1D0A1);
                return true;
            }
        }

        // Verse.HediffGiver_VacuumBurn.OnIntervalPassed(Pawn, Hediff): no vacuum burns from water.
        static bool VacuumBurn_Pre(Pawn __0)
        {
            try { return __0 == null || !__0.Spawned || !Rules(__0, __0.Map); }
            catch (Exception) { return true; }
        }
    }
}
