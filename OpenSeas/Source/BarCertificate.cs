// THE CERTIFICATE ON THE WALL (OS_BarCertificate). The first time the health inspector gives a sushi bar a clean
// bill, a framed certificate is left on the bar, boxed, to be installed where the diners can see it: it cannot be
// built, only earned (Building_SushiBar.Inspection, certGiven). Stood within six cells of its bar it shows the
// bar's count of clean bills and how many it has had in a row. While the bar's last inspection was clean it keeps
// its shine: a gold seal is drawn on it (BarMap.DrawCertificates) and it is worth six more beauty
// (StatPart_FameScroll). A failed inspection takes the shine off until the next clean one. Three clean bills in a
// row are worth something too: the next fine, when it comes, is halved (cleanRun, in Inspection). Four clean bills
// inside a year with no fine between are a spotless year (round 1662): the text counts towards it, and says so.
// THE CERTIFICATE TRAVELS (backlog 17, 13 Dec). A certificate remembers the bar it was first hung by (homeBar). A gilt
// one (its home bar has ten clean bills) installed by a second bar counts half its home's clean bills there for a
// season (TravelDays): the inspector knows the frame. CleanBillsCounted (SushiBar.cs) is that bar's own bills and
// the borrowed half, and it is what the gilt frame and the week's word go by, so a new bar can open already gilt.
// Taken home again it is only home's. ErrorOnce 81241074 to 81241075. Not tested in the game.
// C# 5.
using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Building_BarCertificate : Building
    {
        public const string DefName = "OS_BarCertificate";
        public const int RunForHalf = 3;
        public const int GiltAt = 10;           // TEN CLEAN BILLS (SushiBar.cs): the frame is gilded, word comes a week ahead
        public const int TravelDays = 15;       // THE CERTIFICATE TRAVELS: a season

        public int homeBar, homeBills;          // the bar it was first hung by (thingIDNumber), and its bills when last read
        public int carriedTo, carriedUntil;     // the second bar it hangs by, and until when it counts there

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref homeBar, "homeBar");
            Scribe_Values.Look(ref homeBills, "homeBills");
            Scribe_Values.Look(ref carriedTo, "carriedTo");
            Scribe_Values.Look(ref carriedUntil, "carriedUntil");
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            try { Hung(respawningAfterLoad); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the certificate travelling: " + e, 81241074); }
        }

        static Building_SushiBar FindBar(int id)
        {
            if (id == 0) return null;
            foreach (Map m in Find.Maps)
                foreach (Building_SushiBar b in m.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                    if (b != null && b.thingIDNumber == id) return b;
            return null;
        }

        // Installed (or loaded): whose wall is it on now?
        void Hung(bool loading)
        {
            Building_SushiBar bar = BarOf(this);
            if (bar == null) return;
            if (homeBar == 0) { homeBar = bar.thingIDNumber; homeBills = bar.cleanBills; return; }
            if (bar.thingIDNumber == homeBar) { homeBills = Math.Max(homeBills, bar.cleanBills); carriedTo = 0; carriedUntil = 0; return; }
            if (loading || carriedTo == bar.thingIDNumber) return;
            Building_SushiBar home = FindBar(homeBar);
            if (home != null) homeBills = Math.Max(homeBills, home.cleanBills);
            if (homeBills < GiltAt) return;
            carriedTo = bar.thingIDNumber;
            carriedUntil = Find.TickManager.TicksGame + TravelDays * GenDate.TicksPerDay;
            Messages.Message("The gilt certificate from " + (home != null ? home.Label : "the old bar") + " now hangs at " + bar.Label + ". The inspector knows the frame: for a season, half its " + homeBills + " clean bills count here too (" + Borrowed(bar) + ").",
                new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // The clean bills a bar borrows from a travelled gilt certificate hung by it, while the season lasts.
        public static int Borrowed(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned) return 0;
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(DefName);
            if (d == null) return 0;
            int now = Find.TickManager.TicksGame, best = 0;
            List<Thing> certs = bar.Map.listerThings.ThingsOfDef(d);
            for (int i = 0; i < certs.Count; i++)
            {
                Building_BarCertificate c = certs[i] as Building_BarCertificate;
                if (c == null || c.carriedTo != bar.thingIDNumber || now >= c.carriedUntil || BarOf(c) != bar) continue;
                best = Math.Max(best, c.homeBills / 2);
            }
            return best;
        }

        // The bar this certificate hangs by: the nearest within the six cells.
        public static Building_SushiBar BarOf(Thing cert)
        {
            if (cert == null || !cert.Spawned) return null;
            Building_SushiBar best = null;
            float bestDist = BarProgress.DecorRadius * BarProgress.DecorRadius + 0.01f;
            foreach (Building_SushiBar bar in cert.Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                if (bar == null || !bar.Spawned) continue;
                float d = bar.Position.DistanceToSquared(cert.Position);
                if (d <= bestDist) { best = bar; bestDist = d; }
            }
            return best;
        }

        public static bool Shining(Thing cert)
        {
            Building_SushiBar bar = BarOf(cert);
            return bar != null && bar.cleanNow;
        }

        public override string GetInspectString()
        {
            var sb = new StringBuilder();
            string b = base.GetInspectString();
            if (!b.NullOrEmpty()) sb.AppendLine(b);
            try
            {
                Building_SushiBar bar = BarOf(this);
                if (bar == null) sb.AppendLine("No sushi bar within " + BarProgress.DecorRadius.ToString("0") + " cells: it is only a frame here.");
                else
                {
                    sb.AppendLine(bar.LabelCap + ": " + bar.cleanBills + (bar.cleanBills == 1 ? " clean bill" : " clean bills") + ", " + bar.cleanRun + " in a row.");
                    if (carriedTo == bar.thingIDNumber && Find.TickManager.TicksGame < carriedUntil)       // THE CERTIFICATE TRAVELS
                        sb.AppendLine("Brought from another bar, gilt: half its " + homeBills + " clean bills count here for " + ((carriedUntil - Find.TickManager.TicksGame) / 60000f).ToString("0.#") + " days more (" + bar.CleanBillsCounted + " in all).");
                    else if (homeBar != 0 && homeBar != bar.thingIDNumber) sb.AppendLine(homeBills >= GiltAt ? "Brought from another bar; its season here is over." : "Brought from another bar, but not gilt: the inspector does not know it here.");
                    ThingDef usualD = bar.inspectorUsual.NullOrEmpty() ? null : DefDatabase<ThingDef>.GetNamedSilentFail(bar.inspectorUsual);      // THE INSPECTOR'S USUAL
                    if (Find.TickManager.TicksGame < bar.inspectorWordUntil) sb.AppendLine("Word from the inspector: people are coming because of it for " + ((bar.inspectorWordUntil - Find.TickManager.TicksGame) / 60000f).ToString("0.#") + " days more.");      // WORD FROM THE INSPECTOR
                    if (bar.inspectorSent > 0) sb.AppendLine("Diners the inspector has sent: " + bar.inspectorSent + ".");
                    if (usualD != null) sb.AppendLine("The inspector's usual: the " + usualD.label + ". In stock on the day, one fault is let go" + (bar.usualKept > 0 ? " (so far " + bar.usualKept + ")" : "") + ".");
                    if (bar.inspectorPlates > 0) sb.AppendLine("Written under the seal, " + bar.inspectorPlates + (bar.inspectorPlates == 1 ? " time" : " times") + ": \"Ate here. Would again.\"");
                    sb.AppendLine(bar.cleanNow ? "The seal shines: the last inspection was clean (beauty +6)." : "The seal is dull: the last inspection found fault.");
                    sb.AppendLine(bar.CleanBillsCounted >= GiltAt ? "The frame is gilt: ten clean bills. The inspector sends word a week ahead." : "At " + GiltAt + " clean bills the frame is gilded and the inspector sends word a week ahead.");
                    sb.AppendLine(bar.cleanRun >= RunForHalf ? "Three in a row: the next fine, if there is one, is halved." : "At " + RunForHalf + " in a row the next fine is halved.");
                    // THE SPOTLESS YEAR (round 1662, SushiBar.cs)
                    if (bar.spotless) sb.AppendLine("A blue ribbon across the corner: a spotless year. Until the next fine, diners are more patient with the house.");
                    else
                    {
                        int inYear = 0, now = Find.TickManager.TicksGame;
                        if (bar.cleanTicks != null) for (int i = 0; i < bar.cleanTicks.Count; i++) if (bar.cleanTicks[i] >= now - GenDate.TicksPerYear) inYear++;
                        sb.AppendLine("Clean bills inside the last year, with no fine since: " + inYear + " of " + Building_SushiBar.SpotlessBills + " for a spotless year.");
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading the certificate: " + e, 81223479); }
            return sb.ToString().TrimEndNewlines();
        }
    }
}
