// SEASON FILTER ON BILLS (SeasonBills; BarWorld.seasonBills; patches on Bill.IsFixedOrAllowedIngredient and
// Dialog_BillConfig.DoWindowContents, set from Cooking's patches). A dish bill's own window has one more tick
// box, top right: "Fish in season only". With it ticked, the cook is offered only fish that are at their best
// in the season the map is in: fish of any other season, and above all those that are poor now, are passed
// over where the game asks whether an ingredient is allowed. What is not a fish (rice, wasabi, anything else
// the recipe wants) is not touched, and neither are the legendary fish, which have no season and are always at
// their best. On a map with no season (BarProgress.SeasonIndex below 0) the box does nothing.
//
// Which bills are ticked is kept in the world's save by the bill's own load id. The lookups are cached per bill
// because the game asks the question for every candidate stack.
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class SeasonBills
    {
        static FieldInfo billField;

        public static void Patch(Harmony h, List<string> notes)
        {
            MethodInfo allowed = AccessTools.Method(typeof(Bill), "IsFixedOrAllowedIngredient", new[] { typeof(Thing) });
            if (allowed != null) h.Patch(allowed, null, new HarmonyMethod(typeof(SeasonBills), "Allowed_Post"));
            billField = AccessTools.Field(typeof(Dialog_BillConfig), "bill");
            MethodInfo window = AccessTools.Method(typeof(Dialog_BillConfig), "DoWindowContents", new[] { typeof(Rect) });
            if (allowed != null && billField != null && window != null)
            {
                h.Patch(window, null, new HarmonyMethod(typeof(SeasonBills), "Window_Post"));
                notes.Add("cooking: dish bills have a 'fish in season only' box");
            }
            else notes.Add("cooking: the bill window or its ingredient check was not found, so there is no 'fish in season only' box");
        }

        public static bool On(Bill bill)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || bill == null || w.seasonBills == null || w.seasonBills.Count == 0) return false;
            if (w.seasonKnown == null) { w.seasonKnown = new HashSet<Bill>(); w.seasonOn = new HashSet<Bill>(); }
            if (!w.seasonKnown.Contains(bill))
            {
                w.seasonKnown.Add(bill);
                if (w.seasonBills.Contains(bill.GetUniqueLoadID())) w.seasonOn.Add(bill);
            }
            return w.seasonOn.Contains(bill);
        }

        public static void Set(Bill bill, bool on)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || bill == null) return;
            if (w.seasonBills == null) w.seasonBills = new List<string>();
            if (w.seasonKnown == null) { w.seasonKnown = new HashSet<Bill>(); w.seasonOn = new HashSet<Bill>(); }
            string id = bill.GetUniqueLoadID();
            w.seasonKnown.Add(bill);
            if (on) { if (!w.seasonBills.Contains(id)) w.seasonBills.Add(id); w.seasonOn.Add(bill); }
            else { w.seasonBills.Remove(id); w.seasonOn.Remove(bill); }
        }

        // A dish bill: one of this mod's recipes with a fish somewhere in what it may take.
        static bool DishBill(Bill bill)
        {
            return bill != null && bill.recipe != null && bill.recipe.defName != null && bill.recipe.defName.StartsWith("OS_");
        }

        static void Allowed_Post(Bill __instance, Thing __0, ref bool __result)
        {
            if (!__result || __0 == null) return;
            try
            {
                // RESERVED IN THE TANK: a fish a waiting diner pointed at goes into no bill but the one ordered for it
                if (Building_SushiBar.Spoken(__0, __instance)) { __result = false; return; }
                if (!On(__instance)) return;
                if (FishTiers.BestSeason(__0.def) < 0) return;         // not a fish, or a legendary one
                Map map = __instance.Map;
                int season = map == null ? -1 : BarProgress.SeasonIndex(map);
                if (season < 0) return;
                if (FishTiers.InSeason(__0.def, season) <= 0) __result = false;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] fish in season only: " + e, 81223606); }
        }

        static void Window_Post(Dialog_BillConfig __instance, Rect __0)
        {
            try
            {
                Bill bill = billField == null ? null : billField.GetValue(__instance) as Bill;
                if (!DishBill(bill)) return;
                bool was = On(bill), now = was;
                Rect r = new Rect(__0.xMax - 270f, __0.y + 4f, 230f, 24f);
                Text.Font = GameFont.Small;
                Widgets.CheckboxLabeled(r, "Fish in season only", ref now);
                TooltipHandler.TipRegion(r, "The cook takes only fish that are at their best in the season this map is in, and never ones out of season. Other ingredients, and the legendary fish, are not affected.");
                if (now != was) Set(bill, now);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the season box on a bill: " + e, 81223607); }
        }
    }
}
