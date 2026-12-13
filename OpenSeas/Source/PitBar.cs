// THE PIT SUSHI BAR (Part 8, the cesspit, round 531).
//
// When the colony's ordinary sushi bar is far enough along (fifty plates served between its bars, or any bar with a
// reputation of 60), a letter says so, and two new buildings appear in the build menu, hidden until then:
//  - the PIT SUSHI BAR (OS_PitSushiBar): the same bar as the ordinary one in every way (Building_SushiBar: a host,
//    diners, reviews), carved of the cesspit's pale stone;
//  - the PIT SUSHI COUNTER (OS_PitSushiCounter): a work table that offers everything the ordinary sushi counter
//    does (its recipes are taken over at the counter's AllRecipes), and will offer the cesspit's own dishes as they
//    are imagined (Bank, next rounds). At first it looks like nothing more than a port of the old counter.
// Both can be built only on the cesspit's beach: on its map, and on dry ground there, never in the crystal water
// (PlaceWorker_CesspitBeach).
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
    public class PitBar : GameComponent
    {
        public const string BarDef = "OS_PitSushiBar", CounterDef = "OS_PitSushiCounter";
        public const int PlatesToOpen = 50;
        public const float ReputationToOpen = 60f;

        public bool unlocked;
        public bool firstPlate;          // the pit bar's first plate has been served (round 1222)
        public PitBar(Game g) { }
        public static PitBar Get { get { return Current.Game == null ? null : Current.Game.GetComponent<PitBar>(); } }
        public static bool Unlocked { get { PitBar p = Get; return p != null && p.unlocked; } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref unlocked, "osPitBarUnlocked", false);
            Scribe_Values.Look(ref firstPlate, "osPitBarFirstPlate", false);
        }

        public override void GameComponentTick()
        {
            if (unlocked || Find.TickManager.TicksGame % 2500 != 1201) return;
            try { if (Ready()) Unlock(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pit sushi bar's unlocking: " + e, 81223951); }
        }

        // THE FIRST PLATE (round 1222): the first plate ever served at a pit sushi bar sends a letter, and word of it gives
        // that bar a burst of fame (reputation +8, as far as 100). From BarProgress.Served.
        public const float FirstPlateFame = 8f;
        public static void Served(Building_SushiBar bar)
        {
            PitBar p = Get;
            if (p == null || p.firstPlate || bar == null || bar.def.defName != BarDef) return;
            p.firstPlate = true;
            bar.reputation = Mathf.Min(100f, bar.reputation + FirstPlateFame);
            string sign = PitBarSign.Name();
            Find.LetterStack.ReceiveLetter("The first plate at the edge of the sea",
                "The first plate has gone out at the pit sushi bar" + (sign == null ? "" : ", " + sign + ",") + " on the cesspit's beach, with the crystal water at the diner's back and the whirlpool turning slowly behind them.\n\n"
                + "They came to the edge of the sea to eat, and they will say so to everyone they meet. Word of it has done the bar's name a great deal of good.",
                LetterDefOf.PositiveEvent, new LookTargets(bar));
        }

        // THE PRICE OF THE DEEP (cloud bar round, 13 Dec). People pay for the story as much as the plate: every plate at
        // a pit sushi bar (not at a banquet or wedding) costs DepthStep more for each layer the colony has reached past
        // the second, up to DepthMost more (layer 17 and deeper). The bar's inspect pane says so beside its sign
        // (PitBarSign), and the price shows in the ledger like any other. Ordinary bars are not touched.
        public const float DepthStep = 0.03f, DepthMost = 0.45f;
        public static float DepthFactor(Building_SushiBar bar)
        {
            if (bar == null || bar.def.defName != BarDef) return 1f;
            CesspitDive d = CesspitDive.Get;
            int deepest = d == null ? 0 : d.deepest;
            return 1f + Mathf.Clamp(DepthStep * (deepest - 2), 0f, DepthMost);
        }

        // How far along the ordinary bar is: a line for the catch board or a tooltip.
        public static string Progress()
        {
            BarWorld w = BarWorld.Get;
            int plates = w == null ? 0 : w.plates;
            return "Pit sushi bar: " + Mathf.Min(plates, PlatesToOpen) + " of " + PlatesToOpen + " plates served (or a bar with a reputation of " + ReputationToOpen.ToString("0") + "; best now " + BestReputation().ToString("0") + ").";
        }

        static float BestReputation()
        {
            float best = 0f;
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
                foreach (Building b in maps[i].listerBuildings.allBuildingsColonist)
                {
                    Building_SushiBar bar = b as Building_SushiBar;
                    if (bar != null && bar.reputation > best) best = bar.reputation;
                }
            return best;
        }

        static bool Ready()
        {
            BarWorld w = BarWorld.Get;
            if (w != null && w.plates >= PlatesToOpen) return true;
            return BestReputation() >= ReputationToOpen;
        }

        public void Unlock()
        {
            if (unlocked) return;
            unlocked = true;
            bool found = CesspitWorld.Get != null && CesspitWorld.Get.Site() != null;
            Find.LetterStack.ReceiveLetter("A bar for the cesspit",
                "The colony's sushi bar has made a name. Word has come back with it, from divers and from people who eat a great deal of fish: there is a place in the sea where the fish are like no others, and a bar on its beach could serve what nobody else can.\n\n"
                + "The PIT SUSHI BAR and the PIT SUSHI COUNTER can now be built, but only on the cesspit's beach: the little patches of sand at the edges of its crystal water"
                + (found ? "." : ", once the colony has found it.")
                + "\n\nAt first the pit counter makes nothing the old counter does not. The cesspit's fish are strange, and it will take someone with imagination to see what they could become.",
                LetterDefOf.PositiveEvent);
        }
    }

    // Only on the cesspit's map, and only on its dry ground.
    public class PlaceWorker_CesspitBeach : PlaceWorker
    {
        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            if (!Cesspit.IsSurface(map)) return new AcceptanceReport("Only on the cesspit's beach.");
            IntVec2 size = checkingDef is ThingDef ? ((ThingDef)checkingDef).size : IntVec2.One;
            foreach (IntVec3 c in GenAdj.OccupiedRect(loc, rot, size))
            {
                if (!c.InBounds(map)) return false;
                TerrainDef t = c.GetTerrain(map);
                if (t == null || t.IsWater || CesspitFish.IsCrystal(c, map)) return new AcceptanceReport("Only on the beach's sand, not in the crystal water.");
            }
            return true;
        }
    }

    public static class PitBarPatches
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            MethodInfo vis = AccessTools.PropertyGetter(typeof(Designator_Build), "Visible");
            if (vis != null) h.Patch(vis, null, new HarmonyMethod(typeof(PitBarPatches), "Visible_Post"));
            MethodInfo rec = AccessTools.PropertyGetter(typeof(ThingDef), "AllRecipes");
            if (rec != null) h.Patch(rec, null, new HarmonyMethod(typeof(PitBarPatches), "AllRecipes_Post"));
            else notes.Add("the pit sushi counter: the recipe list was not found, so it makes nothing");
        }

        static void Visible_Post(Designator_Build __instance, ref bool __result)
        {
            if (!__result) return;
            try
            {
                BuildableDef d = __instance.PlacingDef;
                if (d != null && (d.defName == PitBar.BarDef || d.defName == PitBar.CounterDef || d.defName == "OS_PitHotSpring" || d.defName == PitStage.FootlightDef || d.defName == PitClock.HourglassDef || d.defName == PitClock.MusicBoxDef || d.defName == PitStars.LampDef || d.defName == PitPost.BoxDef || d.defName == PitFair.OrganDef || d.defName == PitFair.FlossMachineDef || d.defName == PitLighthouse.HomeLampDef || d.defName == PitCatchBoard.Def) && !PitBar.Unlocked) __result = false;
            }
            catch { }
        }

        // The pit counter offers all the old counter's recipes, and its own.
        static List<RecipeDef> merged;
        static int mergedFrom = -1;
        static void AllRecipes_Post(ThingDef __instance, ref List<RecipeDef> __result)
        {
            if (__instance == null || __instance.defName != PitBar.CounterDef) return;
            try
            {
                ThingDef old = DefDatabase<ThingDef>.GetNamedSilentFail(VEIntegration.Counter);
                if (old == null) return;
                List<RecipeDef> theirs = old.AllRecipes;
                int key = theirs.Count * 1000 + (__result == null ? 0 : __result.Count);
                if (merged == null || mergedFrom != key)
                {
                    merged = new List<RecipeDef>(theirs);
                    if (__result != null) foreach (RecipeDef r in __result) if (!merged.Contains(r)) merged.Add(r);
                    mergedFrom = key;
                }
                __result = merged;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pit sushi counter's recipes: " + e, 81223952); }
        }
    }
}
