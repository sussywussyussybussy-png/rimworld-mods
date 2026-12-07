// PAST ITS BEST (Alert_PastBest). An alert on the right of the screen when a named dish on a home map has
// under a quarter of its freshness left and is still going off (not frozen): it names each dish and says
// where it lies (in a bar's stock, in a room, or out of doors), so it can be served or eaten before it is
// lost and written on the scroll in grey. Clicking the alert jumps to each. The maps are looked over once
// every 250 ticks, not every frame. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Alert_PastBest : Alert
    {
        static readonly List<Thing> culprits = new List<Thing>();
        static readonly List<string> lines = new List<string>();
        static int lastLook = -9999;

        public Alert_PastBest()
        {
            defaultLabel = "Named dish past its best";
            defaultPriority = AlertPriority.Medium;
        }

        static string Where(Thing t, List<Thing> barStock, List<string> barOf)
        {
            int at = barStock.IndexOf(t);
            if (at >= 0) return "in the stock of " + barOf[at];
            Room room = t.GetRoom();
            if (room == null || room.PsychologicallyOutdoors) return "out of doors";
            return room.Role != null && room.Role != RoomRoleDefOf.None ? "in the " + room.Role.label : "indoors";
        }

        static void Look()
        {
            culprits.Clear(); lines.Clear();
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                Map map = maps[m];
                if (map == null || !map.IsPlayerHome) continue;
                var barStock = new List<Thing>(); var barOf = new List<string>();
                foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                {
                    if (bar == null || !bar.Spawned) continue;
                    List<Thing> stock = bar.Stock();
                    for (int i = 0; i < stock.Count; i++) { barStock.Add(stock[i]); barOf.Add(bar.Label); }
                }
                List<Thing> food = map.listerThings.ThingsInGroup(ThingRequestGroup.FoodSourceNotPlantOrTree);
                for (int i = 0; i < food.Count; i++)
                {
                    Thing t = food[i];
                    if (t == null || !t.Spawned || t.Position.Fogged(map)) continue;
                    CompDish d = t.TryGetComp<CompDish>();
                    if (d == null || d.name.NullOrEmpty()) continue;
                    float fresh = FishTiers.Freshness(t);
                    if (fresh >= 0.25f) continue;
                    if (GenTemperature.RotRateAtTemperature(t.Position.GetTemperature(map)) <= 0f) continue;
                    culprits.Add(t);
                    CompRottable rot = t.TryGetComp<CompRottable>();
                    int hours = rot == null ? 0 : Mathf.Max(0, rot.TicksUntilRotAtCurrentTemp / 2500);
                    lines.Add("\"" + d.name + "\" (" + t.def.label + (t.stackCount > 1 ? " x" + t.stackCount : "") + "), " + Where(t, barStock, barOf) + ": about " + hours + "h left");
                }
            }
        }

        public override AlertReport GetReport()
        {
            try
            {
                int now = Find.TickManager.TicksGame;
                if (now - lastLook >= 250 || now < lastLook) { lastLook = now; Look(); }
                for (int i = culprits.Count - 1; i >= 0; i--)
                    if (culprits[i] == null || !culprits[i].Spawned) { culprits.RemoveAt(i); if (i < lines.Count) lines.RemoveAt(i); }
                if (culprits.Count == 0) return false;
                return AlertReport.CulpritsAre(culprits);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the past-its-best alert: " + e, 81223591); return false; }
        }

        public override TaggedString GetExplanation()
        {
            string s = "A dish fine enough to have a name has under a quarter of its freshness left. Serve it at a bar, release it to the colony's table, or freeze it, before it rots and is written on the scroll as never served.";
            for (int i = 0; i < lines.Count && i < 8; i++) s += "\n\n- " + lines[i] + ".";
            if (lines.Count > 8) s += "\n\nAnd " + (lines.Count - 8) + " more.";
            return s;
        }
    }
}
