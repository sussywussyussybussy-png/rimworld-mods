// THE CERTIFICATE ON THE WALL (OS_BarCertificate). The first time the health inspector gives a sushi bar a clean
// bill, a framed certificate is left on the bar, boxed, to be installed where the diners can see it: it cannot be
// built, only earned (Building_SushiBar.Inspection, certGiven). Stood within six cells of its bar it shows the
// bar's count of clean bills and how many it has had in a row. While the bar's last inspection was clean it keeps
// its shine: a gold seal is drawn on it (BarMap.DrawCertificates) and it is worth six more beauty
// (StatPart_FameScroll). A failed inspection takes the shine off until the next clean one. Three clean bills in a
// row are worth something too: the next fine, when it comes, is halved (cleanRun, in Inspection). Four clean bills
// inside a year with no fine between are a spotless year (round 1662): the text counts towards it, and says so.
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
                    ThingDef usualD = bar.inspectorUsual.NullOrEmpty() ? null : DefDatabase<ThingDef>.GetNamedSilentFail(bar.inspectorUsual);      // THE INSPECTOR'S USUAL
                    if (Find.TickManager.TicksGame < bar.inspectorWordUntil) sb.AppendLine("Word from the inspector: people are coming because of it for " + ((bar.inspectorWordUntil - Find.TickManager.TicksGame) / 60000f).ToString("0.#") + " days more.");      // WORD FROM THE INSPECTOR
                    if (bar.inspectorSent > 0) sb.AppendLine("Diners the inspector has sent: " + bar.inspectorSent + ".");
                    if (usualD != null) sb.AppendLine("The inspector's usual: the " + usualD.label + ". In stock on the day, one fault is let go" + (bar.usualKept > 0 ? " (so far " + bar.usualKept + ")" : "") + ".");
                    if (bar.inspectorPlates > 0) sb.AppendLine("Written under the seal, " + bar.inspectorPlates + (bar.inspectorPlates == 1 ? " time" : " times") + ": \"Ate here. Would again.\"");
                    sb.AppendLine(bar.cleanNow ? "The seal shines: the last inspection was clean (beauty +6)." : "The seal is dull: the last inspection found fault.");
                    sb.AppendLine(bar.cleanBills >= GiltAt ? "The frame is gilt: ten clean bills. The inspector sends word a week ahead." : "At " + GiltAt + " clean bills the frame is gilded and the inspector sends word a week ahead.");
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
