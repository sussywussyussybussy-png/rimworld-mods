// COLD CHAIN ALERT (Alert_ColdChain). An alert on the right of the screen when fish the colony is keeping is
// about to be lost, for one of three reasons:
//   - a fish tank, a show tank or an ice box with fish in it is marked to be deconstructed or uninstalled;
//   - an ice box with fish in it stands under open sky while it is warm out (over 15 degrees);
//   - a live fish is lying out of its tank and half its hour is gone (FishTiers.LiveRot): it should go back
//     in, or be cooked now.
// Clicking the alert jumps to each. The maps are looked over once every 250 ticks, not every frame.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Alert_ColdChain : Alert
    {
        static readonly List<Thing> culprits = new List<Thing>();
        static int marked, open, gasping, lastLook = -9999;

        public Alert_ColdChain()
        {
            defaultLabel = "Fish about to be lost";
            defaultPriority = AlertPriority.High;
        }

        static bool HoldsFish(Thing b)
        {
            foreach (IntVec3 c in b.OccupiedRect())
            {
                List<Thing> here = c.GetThingList(b.Map);
                for (int k = 0; k < here.Count; k++)
                    if (here[k] != null && here[k].def.category == ThingCategory.Item && FishTiers.Of(here[k].def) >= 0) return true;
            }
            return false;
        }

        static void Look()
        {
            culprits.Clear(); marked = 0; open = 0; gasping = 0;
            string[] names = { "OS_FishTank", BarProgress.ShowTankName, "OS_IceBox" };
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                Map map = maps[m];
                if (map == null || !map.IsPlayerHome) continue;
                for (int n = 0; n < names.Length; n++)
                {
                    ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(names[n]);
                    if (def == null) continue;
                    List<Thing> all = map.listerThings.ThingsOfDef(def);
                    for (int i = 0; i < all.Count; i++)
                    {
                        Thing b = all[i];
                        if (b == null || !b.Spawned || !HoldsFish(b)) continue;
                        if (map.designationManager.DesignationOn(b, DesignationDefOf.Deconstruct) != null || map.designationManager.DesignationOn(b, DesignationDefOf.Uninstall) != null)
                        { culprits.Add(b); marked++; }
                        else if (n == 2 && !b.Position.Roofed(map) && map.mapTemperature.OutdoorTemp > 15f)
                        { culprits.Add(b); open++; }
                    }
                }
                List<ThingDef> fish = FishTiers.AllFish;
                for (int f = 0; f < fish.Count; f++)
                {
                    List<Thing> all = map.listerThings.ThingsOfDef(fish[f]);
                    for (int i = 0; i < all.Count; i++)
                    {
                        Thing t = all[i];
                        if (t == null || !t.Spawned || !FishTiers.Live(t)) continue;
                        CompRottable rot = t.TryGetComp<CompRottable>();
                        if (rot == null || rot.RotProgress < -FishTiers.LiveRot * 0.5f) continue;
                        Building under = t.Position.GetFirstBuilding(map);
                        string where = under == null ? null : under.def.defName;
                        if (where == "OS_FishTank" || where == BarProgress.ShowTankName || where == "OS_IceBox") continue;
                        if (GenTemperature.RotRateAtTemperature(t.Position.GetTemperature(map)) <= 0f) continue;
                        culprits.Add(t); gasping++;
                    }
                }
            }
        }

        public override AlertReport GetReport()
        {
            try
            {
                int now = Find.TickManager.TicksGame;
                if (now - lastLook >= 250 || now < lastLook) { lastLook = now; Look(); }
                for (int i = culprits.Count - 1; i >= 0; i--) if (culprits[i] == null || !culprits[i].Spawned) culprits.RemoveAt(i);
                if (culprits.Count == 0) return false;
                return AlertReport.CulpritsAre(culprits);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cold chain alert: " + e, 81223514); return false; }
        }

        public override TaggedString GetExplanation()
        {
            string s = "Fish the colony is keeping is about to be lost.";
            if (marked > 0) s += "\n\n" + marked + " tank" + (marked == 1 ? "" : "s") + " or ice box" + (marked == 1 ? "" : "es") + " with fish inside " + (marked == 1 ? "is" : "are") + " marked to be taken down. The fish will be left on the floor: live fish stop being live within the hour, and iced fish go off at the pace of the room.";
            if (open > 0) s += "\n\n" + open + " ice box" + (open == 1 ? "" : "es") + " with fish inside " + (open == 1 ? "stands" : "stand") + " under open sky in warm weather. The box only slows what the warmth does; put a roof over it.";
            if (gasping > 0) s += "\n\n" + gasping + " live fish " + (gasping == 1 ? "is" : "are") + " out of the tank with less than half an hour left. Put " + (gasping == 1 ? "it" : "them") + " back in a tank, or cook " + (gasping == 1 ? "it" : "them") + " now: a dish of nothing but live fish is a step better.";
            return s;
        }
    }
}
