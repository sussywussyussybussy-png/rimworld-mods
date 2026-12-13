// SEASON FILTER ON BILLS (SeasonBills; BarWorld.seasonBills; patches on Bill.IsFixedOrAllowedIngredient and
// Dialog_BillConfig.DoWindowContents, set from Cooking's patches). A dish bill's own window has one more tick
// box, top right: "Fish in season only". With it ticked, the cook is offered only fish that are at their best
// in the season the map is in: fish of any other season, and above all those that are poor now, are passed
// over where the game asks whether an ingredient is allowed. What is not a fish (rice, wasabi, anything else
// the recipe wants) is not touched, and neither are the legendary fish, which have no season and are always at
// their best. On a map with no season (BarProgress.SeasonIndex below 0) the box does nothing.
//
// BEST OF THE TANK (backlog 24, cloud bar round, 13 Dec). A second box under it: "Finest fish first". With it ticked,
// the cook is offered only fish of the highest grade in stock that the bill would take: if there is a rare fish on the
// map, unforbidden, that the bill's filter allows (and, with the season box ticked too, in season), the common and fine
// ones are passed over until it is used. The legendary fish count, so a bill ticked this way will cook a legendary fish
// before anything else; untick the legendary fish in the bill's own filter to keep them back. The best grade in stock
// is worked out again every few seconds of game time, per bill.
//
// THE FIRST IS SAVED (backlog 28, cloud bar round, 13 Dec; BarWorld.keptFirst). A stack of a fish whose first of the
// season is still to be served has a button, "Keep for the first plate". With it on, while that first is pending, no
// bill but one of this mod's dishes may take that fish (here, in Allowed_Post), so a colonist's meal does not use it up.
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
            try
            {
                MethodInfo giz = AccessTools.DeclaredMethod(typeof(ThingWithComps), "GetGizmos");
                if (giz != null) { h.Patch(giz, null, new HarmonyMethod(typeof(SeasonBills), "Gizmos_Post")); notes.Add("cooking: a fish whose first of the season is pending can be kept for the first plate"); }
            }
            catch (Exception e) { notes.Add("cooking: keep for the first plate NOT made: " + e.Message); }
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

        public static bool FinestOn(Bill bill)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || bill == null || w.finestBills == null || w.finestBills.Count == 0) return false;
            if (w.finestKnown == null) { w.finestKnown = new HashSet<Bill>(); w.finestOn = new HashSet<Bill>(); }
            if (!w.finestKnown.Contains(bill))
            {
                w.finestKnown.Add(bill);
                if (w.finestBills.Contains(bill.GetUniqueLoadID())) w.finestOn.Add(bill);
            }
            return w.finestOn.Contains(bill);
        }

        public static void SetFinest(Bill bill, bool on)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || bill == null) return;
            if (w.finestBills == null) w.finestBills = new List<string>();
            if (w.finestKnown == null) { w.finestKnown = new HashSet<Bill>(); w.finestOn = new HashSet<Bill>(); }
            string id = bill.GetUniqueLoadID();
            w.finestKnown.Add(bill);
            if (on) { if (!w.finestBills.Contains(id)) w.finestBills.Add(id); w.finestOn.Add(bill); }
            else { w.finestBills.Remove(id); w.finestOn.Remove(bill); }
        }

        // the best grade of fish in stock that this bill would take (-1: none); cached per bill for FinestEvery ticks
        const int FinestEvery = 250;
        static Dictionary<Bill, int> finestTier = new Dictionary<Bill, int>();
        static Dictionary<Bill, int> finestAt = new Dictionary<Bill, int>();
        static int BestInStock(Bill bill, Map map)
        {
            int now = Find.TickManager.TicksGame, at, tier;
            if (finestAt.TryGetValue(bill, out at) && now - at < FinestEvery && finestTier.TryGetValue(bill, out tier)) return tier;
            if (finestAt.Count > 400) { finestAt.Clear(); finestTier.Clear(); }
            tier = -1;
            int season = BarProgress.SeasonIndex(map);
            bool seasonOnly = On(bill) && season >= 0;
            List<ThingDef> kinds = FishTiers.AllFish;
            for (int i = 0; i < kinds.Count; i++)
            {
                ThingDef d = kinds[i];
                int t = FishTiers.Of(d);
                if (d == null || t <= tier) continue;
                if (bill.ingredientFilter != null && !bill.ingredientFilter.Allows(d)) continue;
                if (bill.recipe.fixedIngredientFilter != null && !bill.recipe.fixedIngredientFilter.Allows(d)) continue;
                if (seasonOnly && FishTiers.BestSeason(d) >= 0 && FishTiers.InSeason(d, season) <= 0) continue;
                foreach (Thing th in map.listerThings.ThingsOfDef(d))
                    if (th.Spawned && !th.IsForbidden(Faction.OfPlayer) && !Building_SushiBar.Spoken(th, bill)) { tier = t; break; }
            }
            finestAt[bill] = now; finestTier[bill] = tier;
            return tier;
        }

        static IEnumerable<Gizmo> Gizmos_Post(IEnumerable<Gizmo> __result, ThingWithComps __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            Command_Toggle keep = null;
            try
            {
                BarWorld w = BarWorld.Get;
                Thing t = __instance;
                Map map = t == null ? null : t.MapHeld;
                if (w != null && map != null && !(t is Pawn) && t.def.category == ThingCategory.Item && FishTiers.Of(t.def) >= 0 && w.FirstPending(map, t.def))
                {
                    ThingDef fish = t.def;
                    keep = new Command_Toggle
                    {
                        defaultLabel = "Keep for the first plate",
                        defaultDesc = "Nobody has served the first " + fish.label + " of the season yet, and that plate tips triple. With this on, no bill takes " + fish.label + " but the bars' own dishes until the first is served, so it does not go into somebody's lunch. It lapses by itself once the first plate has gone out.",
                        icon = fish.uiIcon,
                        isActive = () => w.KeptFirst(map, fish),
                        toggleAction = delegate { w.SetKeptFirst(map, fish, !w.KeptFirst(map, fish)); }
                    };
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the keep-for-the-first-plate button: " + e, 81241033); }
            if (keep != null) yield return keep;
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
                try                                                     // THE FIRST IS SAVED
                {
                    BarWorld kw = BarWorld.Get;
                    if (kw != null && kw.keptFirst != null && kw.keptFirst.Count > 0 && !DishBill(__instance) && FishTiers.Of(__0.def) >= 0 && __instance.Map != null && kw.KeptFirst(__instance.Map, __0.def)) { __result = false; return; }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] keeping the first plate's fish: " + e, 81241032); }
                try                                                     // BEST OF THE TANK
                {
                    int mine = FishTiers.Of(__0.def);
                    if (mine >= 0 && __instance.Map != null && FinestOn(__instance) && mine < BestInStock(__instance, __instance.Map)) { __result = false; return; }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] finest fish first: " + e, 81241028); }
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
                bool fwas = FinestOn(bill), fnow = fwas;                 // BEST OF THE TANK
                Rect f = new Rect(__0.xMax - 270f, __0.y + 26f, 230f, 22f);
                Widgets.CheckboxLabeled(f, "Finest fish first", ref fnow);
                TooltipHandler.TipRegion(f, "The cook takes the highest grade of fish in stock that this bill allows before any lower one: rare before fine, fine before common. Legendary fish count too, unless they are unticked in the bill's own filter. Other ingredients are not affected.");
                if (fnow != fwas) SetFinest(bill, fnow);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the season box on a bill: " + e, 81223607); }
        }
    }
}
