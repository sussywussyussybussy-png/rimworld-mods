// What a bar earns beyond silver: recipes, furniture, and buyers.
//
// RECIPES BY SERVING. Some recipes are not offered at the counter until the colony's bars have served enough plates
// between them (BarWorld.plates): the chirashi bowl at 10, the omakase at 30. A postfix on RecipeDef.AvailableNow
// hides them until then. The signature dishes need no lock of their own: each needs the flesh of its leviathan.
//
// FURNITURE (Defs\Cooking.xml, behind the research "fine dining"). A seat on a bar's seat cell - the bar stool, or any
// chair - lets a diner wait half as long again and forgive a short wait. A paper lantern near the bar is worth half a
// star. A fish tank near the bar makes diners pay more, and fish stored in a tank do not age at all.
//
// FISH OF THE DAY. Each morning, if the colony keeps a bar, one kind of fish (never a leviathan's flesh; more often a
// common fish) is in fashion until the next. A dish remembers the fish most of it was made of (CompDish.fish), and a
// diner served one made of the day's fish tips double and thinks half a star better of the bar.
//
// SELLING. Every trader buys dishes (a postfix on TraderKindDef.WillTrade); their price already goes by quality.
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
    public class BarWorld : GameComponent
    {
        public int plates;
        public ThingDef fishOfDay;
        public int fishDay = -1;

        public BarWorld(Game game) { }

        // Each morning, if the colony keeps a bar, one kind of fish comes into fashion.
        public override void GameComponentTick()
        {
            int now = Find.TickManager.TicksGame;
            if (now % 1000 != 11) return;
            int day = now / 60000;
            if (day == fishDay) return;
            try
            {
                Building_SushiBar any = null;
                List<Map> maps = Find.Maps;
                for (int i = 0; i < maps.Count && any == null; i++)
                {
                    if (!maps[i].IsPlayerHome) continue;
                    foreach (Building_SushiBar b in maps[i].listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>()) { any = b; break; }
                }
                if (any == null) return;                       // no bar, no fashion; looked at again in a while
                fishDay = day;
                var fish = new List<ThingDef>();
                foreach (ThingDef d in FishTiers.AllFish) if (!FishTiers.IsSashimi(d) && d != fishOfDay) fish.Add(d);
                if (fish.Count == 0) { fishOfDay = null; return; }
                // more often a common fish than a rare one: it should be something a day's fishing can find
                fishOfDay = fish.RandomElementByWeight(delegate(ThingDef d) { int t = FishTiers.Of(d); return t <= FishTiers.Common ? 3f : t == FishTiers.Fine ? 2f : 1f; });
                Messages.Message("The fish of the day is " + fishOfDay.label + ". Diners tip double for a dish made of it and think half a star better of the bar.", new LookTargets(any), MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] picking the fish of the day: " + e, 81223380); }
        }

        public static BarWorld Get { get { return Current.Game == null ? null : Current.Game.GetComponent<BarWorld>(); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref plates, "plates");
            Scribe_Defs.Look(ref fishOfDay, "fishOfDay");
            Scribe_Values.Look(ref fishDay, "fishDay", -1);
        }
    }

    public static class BarProgress
    {
        public const float DecorRadius = 5.9f;
        public const float TankPrice = 1.15f;
        static readonly string[] lockedRecipes = { "OS_Dish_Make_Chirashi", "OS_Dish_Make_Omakase" };
        static readonly int[] lockedAt = { 10, 30 };
        static bool patched;

        public static void Patch(Harmony h, List<string> notes)
        {
            if (patched) return;
            patched = true;
            try
            {
                MethodInfo avail = AccessTools.PropertyGetter(typeof(RecipeDef), "AvailableNow");
                if (avail != null) { h.Patch(avail, null, new HarmonyMethod(typeof(BarProgress), "AvailableNow_Post")); notes.Add("sushi bar: recipes unlocked by plates served"); }
                else notes.Add("sushi bar: RecipeDef.AvailableNow was not found, so every recipe is open from the start");
                MethodInfo will = AccessTools.Method(typeof(TraderKindDef), "WillTrade", new Type[] { typeof(ThingDef) });
                if (will != null) { h.Patch(will, null, new HarmonyMethod(typeof(BarProgress), "WillTrade_Post")); notes.Add("sushi bar: every trader buys dishes"); }
                else notes.Add("sushi bar: TraderKindDef.WillTrade was not found, so only food traders buy dishes");
            }
            catch (Exception e) { Log.Error("[Open Seas] the sushi bar's setup: " + e); notes.Add("sushi bar: FAILED"); }
        }

        public static ThingDef FishOfDay { get { BarWorld w = BarWorld.Get; return w == null ? null : w.fishOfDay; } }
        public static bool IsFishOfDay(ThingDef fish) { return fish != null && fish == FishOfDay; }

        static int LockOf(string recipe)
        {
            if (recipe == null) return 0;
            for (int i = 0; i < lockedRecipes.Length; i++) if (lockedRecipes[i] == recipe) return lockedAt[i];
            return 0;
        }

        static void AvailableNow_Post(RecipeDef __instance, ref bool __result)
        {
            if (!__result || __instance == null) return;
            int need = LockOf(__instance.defName);
            if (need <= 0) return;
            BarWorld w = BarWorld.Get;
            if (w == null || w.plates < need) __result = false;
        }

        static void WillTrade_Post(ThingDef td, ref bool __result)
        {
            if (!__result && td != null && td.defName != null && td.defName.StartsWith("OS_Dish_")) __result = true;
        }

        // One plate has been served at some bar.
        public static void Served(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return;
            w.plates++;
            for (int i = 0; i < lockedRecipes.Length; i++)
            {
                if (w.plates != lockedAt[i]) continue;
                RecipeDef r = DefDatabase<RecipeDef>.GetNamedSilentFail(lockedRecipes[i]);
                if (r == null) continue;
                Find.LetterStack.ReceiveLetter("A new dish",
                    "The bars of this colony have served " + w.plates + " plates between them, and the cooks have learned from every one. They can now " + r.label + " at the sushi counter.",
                    LetterDefOf.PositiveEvent, new LookTargets(bar));
            }
        }

        // For the bar's inspect string: what comes next and when.
        public static string NextLine()
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return null;
            for (int i = 0; i < lockedRecipes.Length; i++)
            {
                if (w.plates >= lockedAt[i]) continue;
                RecipeDef r = DefDatabase<RecipeDef>.GetNamedSilentFail(lockedRecipes[i]);
                if (r == null || r.products == null || r.products.Count == 0) continue;
                return "Plates served by the colony: " + w.plates + ". At " + lockedAt[i] + " the cooks learn the " + r.products[0].thingDef.label + ".";
            }
            return "Plates served by the colony: " + w.plates + ".";
        }

        // ---- furniture
        public static bool SeatAt(Map map, IntVec3 c)
        {
            if (map == null || !c.InBounds(map)) return false;
            List<Thing> here = c.GetThingList(map);
            for (int i = 0; i < here.Count; i++)
            {
                ThingDef d = here[i].def;
                if (d != null && d.building != null && d.building.isSittable) return true;
            }
            return false;
        }

        static bool Near(Building_SushiBar bar, string defName)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (def == null || bar == null || !bar.Spawned) return false;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
                if (all[i].Position.InHorDistOf(bar.Position, DecorRadius)) return true;
            return false;
        }

        public static bool LanternNear(Building_SushiBar bar) { return Near(bar, "OS_BarLantern"); }
        public static bool TankNear(Building_SushiBar bar) { return Near(bar, "OS_FishTank"); }

        // Fish in a tank are alive: every 250 ticks whatever rot they gathered is taken off again (BarMap calls this).
        public static void KeepTanks(Map map)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_FishTank");
            if (def == null) return;
            List<Thing> tanks = map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < tanks.Count; i++)
            {
                Thing tank = tanks[i];
                if (tank == null || !tank.Spawned) continue;
                foreach (IntVec3 c in tank.OccupiedRect())
                {
                    List<Thing> here = c.GetThingList(map);
                    for (int k = 0; k < here.Count; k++)
                    {
                        Thing t = here[k];
                        if (t == null || t.def.category != ThingCategory.Item) continue;
                        CompRottable rot = t.TryGetComp<CompRottable>();
                        if (rot != null && rot.RotProgress > 0f) rot.RotProgress = Mathf.Max(0f, rot.RotProgress - 250f);
                    }
                }
            }
        }
    }

    // When the defs are in: the fish tank takes fish and nothing else.
    [StaticConstructorOnStartup]
    public static class BarSetup
    {
        static BarSetup()
        {
            try
            {
                ThingDef tank = DefDatabase<ThingDef>.GetNamedSilentFail("OS_FishTank");
                if (tank == null || tank.building == null) return;
                List<ThingDef> fish = FishTiers.AllFish;
                Narrow(tank.building.fixedStorageSettings, fish);
                Narrow(tank.building.defaultStorageSettings, fish);
            }
            catch (Exception e) { Log.Error("[Open Seas] setting up the fish tank: " + e); }
        }

        static void Narrow(StorageSettings s, List<ThingDef> fish)
        {
            if (s == null || s.filter == null) return;
            s.filter.SetDisallowAll(null, null);
            for (int i = 0; i < fish.Count; i++)
                if (!FishTiers.IsSashimi(fish[i])) s.filter.SetAllow(fish[i], true);
        }
    }
}
