// BOOKING ALERT (Alert_Booking; Building_SushiBar.BookingShort). An alert on the right of the screen on the
// day of a wedding, within a day of a banquet, or on a regular's booked birthday, when the stock of the bar
// concerned cannot answer the booking yet. It names what is missing, bar by bar, and clicking it jumps to
// the bars. It goes as soon as the stock is made up or the booking has begun. The bars are looked over once
// every 250 ticks, not every frame.
// ALERT THE DAY BEFORE (round 1610): a wedding is also warned of from noon the day before; while that is all
// there is to say (urgent false) the alert sits at Medium priority, and at High as before otherwise.
// DRINKS IN THE ALERT (round 1639): a banquet that asked for a drink with every plate is also counted in cups
// (Building_SushiBar.CupsInReach) against its plates, and named here when the ring is short. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Alert_Booking : Alert
    {
        static readonly List<Thing> culprits = new List<Thing>();
        static readonly List<string> lines = new List<string>();
        static int lastLook = -9999;
        static bool urgent = true;          // ALERT THE DAY BEFORE (round 1610): false while every line is for tomorrow's wedding

        public Alert_Booking()
        {
            defaultLabel = "Booking not provided for";
            defaultPriority = AlertPriority.High;
        }

        static void Look()
        {
            culprits.Clear(); lines.Clear();
            urgent = false;
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                Map map = maps[m];
                if (map == null || !map.IsPlayerHome) continue;
                foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                {
                    if (bar == null || !bar.Spawned) continue;
                    List<string> miss = bar.BookingShort();
                    if (miss == null || miss.Count == 0) continue;
                    culprits.Add(bar);
                    if (miss.Count > bar.bookingEarly) urgent = true;
                    for (int i = 0; i < miss.Count; i++) lines.Add(miss[i]);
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
                    if (culprits[i] == null || !culprits[i].Spawned) culprits.RemoveAt(i);
                if (culprits.Count == 0) return false;
                return AlertReport.CulpritsAre(culprits);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the booking alert: " + e, 81223706); return false; }
        }

        public override AlertPriority Priority { get { return urgent ? AlertPriority.High : AlertPriority.Medium; } }

        public override TaggedString GetExplanation()
        {
            string s = "A booking is coming that the bar's stock cannot answer as it stands. What is missing:";
            for (int i = 0; i < lines.Count && i < 10; i++) s += "\n\n- " + lines[i] + ".";
            if (lines.Count > 10) s += "\n\nAnd " + (lines.Count - 10) + " more.";
            s += "\n\nCook and stock what is wanted within the bar's ring before the party sits down.";
            if (!urgent) s += " There is a night yet to do it in, and a wedding can still be turned down from the booking book until its day.";      // ALERT THE DAY BEFORE (round 1610)
            return s;
        }
    }
}
