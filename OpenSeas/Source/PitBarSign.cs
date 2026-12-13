// THE PIT BAR'S SIGN (round 1221). The pit sushi bar is named after the deepest layer the colony has reached: its
// inspect pane reads "Over the door: The Twilight Shelf Counter" (the layer's own name, from CesspitLayers.BaseName;
// past the mirror floor, "The Unbottom Counter, layer N"), and each new depth record repaints it (a message, when there
// is a pit bar). And while the pit bar is still locked, every ordinary sushi bar's inspect pane shows how far along it
// is (PitBar.Progress). A postfix on Building_SushiBar.GetInspectString. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitBarSign
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            MethodInfo m = AccessTools.DeclaredMethod(typeof(Building_SushiBar), "GetInspectString");
            if (m == null) { notes.Add("the pit bar's sign: the bar's inspect pane was not found"); return; }
            h.Patch(m, null, new HarmonyMethod(typeof(PitBarSign), "Inspect_Post"));
        }

        public static string Name()
        {
            CesspitDive d = CesspitDive.Get;
            int deepest = d == null ? 0 : d.deepest;
            if (deepest < 1) return null;
            string n = CesspitLayers.BaseName(deepest);
            if (n.StartsWith("the ")) n = n.Substring(4);
            return "The " + GenText.ToTitleCaseSmart(n) + " Counter" + (deepest > CesspitLayers.Deepest ? ", layer " + deepest : "");
        }

        static void Inspect_Post(Building_SushiBar __instance, ref string __result)
        {
            try
            {
                string add = null;
                if (__instance.def.defName == PitBar.BarDef)
                {
                    string n = Name();
                    add = n == null ? "Over the door: nothing yet. It will be named for the deepest the colony has dived." : "Over the door: " + n + ".";
                    float deep = PitBar.DepthFactor(__instance);                // THE PRICE OF THE DEEP
                    string rec = PitBar.RecordLine();                           // RECORD NIGHT
                    if (rec != null) add += "\n" + rec;
                    add += "\n" + PitPilgrims.Line();                            // THE NAME DRAWS THEM
                    string menu = PitBar.MenuLine();                             // THE DEEP'S MENU
                    if (menu != null) add += "\n" + menu;
                    string wish = PitBar.WishLine();                             // A WISH ON THE BOARD
                    if (wish != null) add += "\n" + wish;
                    string cards = PitBar.PostcardLine();                        // POSTCARDS FROM BELOW
                    if (cards != null) add += "\n" + cards;
                    PitBar pb = PitBar.Get;                                      // DIVERS IN SIGHT
                    if (pb != null && pb.diverPlates > 0) add += "\nPlates eaten watching a diver in the crystal water: " + pb.diverPlates + ".";
                    CesspitDive cd = CesspitDive.Get;                            // THE RECORD HOLDER AT THE BAR
                    if (cd != null && !cd.deepestBy.NullOrEmpty() && cd.deepest >= 2) add += "\nKnown here: " + cd.deepestBy + ", deeper than anyone" + (pb != null && pb.holderPlates > 0 ? " (seen at the bar by " + pb.holderPlates + " diners)" : "") + ".";
                    if (pb != null && pb.surfacePlates > 0) add += "\nPlates eaten as a diver came up out of the whirlpool: " + pb.surfacePlates + ".";      // UP OUT OF THE WHIRLPOOL
                    if (pb != null && (pb.coinsIn > 0 || pb.coinsUp > 0)) add += "\nCoins thrown in for luck: " + pb.coinsIn + " waiting for the next diver up" + (pb.coinsUp > 0 ? ", " + pb.coinsUp + " brought up so far" : "") + ".";      // A COIN FOR THE WATER
                    if (pb != null && pb.diverHostPlates > 0) add += "\nPlates served by a pit diver behind the counter: " + pb.diverHostPlates + ".";      // A DIVER BEHIND THE COUNTER
                    if (pb != null && pb.glassPlates > 0) add += "\nRaw plates laid on pit glass, cold to the last bite: " + pb.glassPlates + " (a shard of the stock used every " + PitBar.GlassPerShard + ").";      // SERVED ON PIT GLASS
                    if (pb != null && pb.ringPlates > 0) add += "\nNapkins brought through a kraken's sucker ring for the wealthy: " + pb.ringPlates + ".";      // A RING FOR THE NAPKIN
                    if (pb != null && pb.talePlates > 0) add += "\nPlates eaten to a diver's tale of the deep: " + pb.talePlates + ".";      // THE DIVER'S TALE
                    if (pb != null && pb.weatherPlates > 0) add += "\nPlates eaten with weather on the water (fog, or rain or snow from under a roof): " + pb.weatherPlates + ".";      // WEATHER ON THE WATER
                    PitBiome openL = PitBar.OpenLayer();                         // TODAY'S DEPTH
                    if (openL != null) add += "\nToday's depth: " + openL.name + ". A plate of one of its creatures is eaten as news while the dive lasts" + (pb != null && pb.depthPlates > 0 ? " (" + pb.depthPlates + " so far)" : "") + ".";
                    else if (pb != null && pb.depthPlates > 0) add += "\nPlates eaten fresh from the layer being dived: " + pb.depthPlates + ".";
                    add += deep > 1.001f ? "\nThe price of the deep: plates cost " + UnityEngine.Mathf.RoundToInt((deep - 1f) * 100f) + "% more for how far down the colony has been." : "\nThe price of the deep: dive past the second layer and diners will pay more to eat at the top of the hole.";
                }
                else if (!PitBar.Unlocked) add = PitBar.Progress();
                if (add != null) __result = string.IsNullOrEmpty(__result) ? add : __result + "\n" + add;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pit bar's sign: " + e, 81237048); }
        }

        // a new depth record: the sign is repainted, if there is a pit bar
        public static void Repainted()
        {
            ThingDef bar = DefDatabase<ThingDef>.GetNamedSilentFail(PitBar.BarDef);
            if (bar == null) return;
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                List<Thing> l = maps[i].listerThings.ThingsOfDef(bar);
                if (l.Count == 0) continue;
                CesspitDive d = CesspitDive.Get;
                if (d != null) PitBar.NewRecord(d.deepest, d.deepestBy);                // RECORD NIGHT
                Messages.Message("The pit sushi bar's sign has been repainted: " + Name() + ". It is a record night at the bar until the end of tomorrow: everyone who eats there will drink to the divers.", new LookTargets(l[0]), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }
    }
}
