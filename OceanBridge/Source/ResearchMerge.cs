// One research tab for the sea: Ocean Floor's "Depths" projects move onto the "Ocean" tab (Map Vehicles - Ocean
// Expansion's ship research), laid out to the right of what is already there, and the Depths tab is no longer shown.
// Done once the defs are loaded, by name; if either tab is missing nothing changes.
using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace OceanBridge
{
    [StaticConstructorOnStartup]
    public static class ResearchMerge
    {
        public const string From = "DP_Depths", Into = "MVO_Ocean";
        static ResearchTabDef from;

        static ResearchMerge()
        {
            try { Merge(); }
            catch (Exception e) { Log.Error("[Ocean Bridge] merging the Depths research tab into Ocean: " + e); }
        }

        static void Merge()
        {
            from = DefDatabase<ResearchTabDef>.GetNamedSilentFail(From);
            ResearchTabDef into = DefDatabase<ResearchTabDef>.GetNamedSilentFail(Into);
            if (from == null || into == null) { Log.Message("[Ocean Bridge] research tabs left apart (" + (from == null ? From : Into) + " not found)."); return; }
            var moving = new List<ResearchProjectDef>();
            float maxX = float.MinValue, minMoving = float.MaxValue;
            foreach (ResearchProjectDef p in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
            {
                if (p.tab == into) maxX = Math.Max(maxX, p.ResearchViewX);
                else if (p.tab == from) { moving.Add(p); minMoving = Math.Min(minMoving, p.ResearchViewX); }
            }
            if (moving.Count == 0) return;
            float shift = maxX == float.MinValue ? 0f : maxX + 1.5f - minMoving;
            foreach (ResearchProjectDef p in moving)
            {
                p.tab = into;
                Traverse.Create(p).Field("researchViewX").SetValue(p.ResearchViewX + shift);
            }
            from.visibleByDefault = false;
            new Harmony("local.oceanbridge.research").Patch(AccessTools.Method(typeof(ResearchManager), "TabInfoVisible"), null,
                new HarmonyMethod(typeof(ResearchMerge), "TabInfoVisible_Post"));
            Log.Message("[Ocean Bridge] " + moving.Count + " Ocean Floor research projects moved onto the " + into.LabelCap + " tab (shifted " + shift.ToString("0.##") + " columns right); the " + from.LabelCap + " tab is hidden.");
        }

        static void TabInfoVisible_Post(ResearchTabDef tab, ref bool __result)
        {
            if (tab == from) __result = false;
        }
    }
}
