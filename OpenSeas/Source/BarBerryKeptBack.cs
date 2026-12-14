// THE BERRY KEPT BACK (14 Dec, backlog 381). A child given the single berry on their ice one winter, when the red cup's
// jar had run dry (BarJarRunsDry.cs), is owed the first of the spring's syrup (berryOwed). If they have grown up by
// the time they come back in spring, they do not want it: they ask the host for the berry cup instead, for old times'
// sake, a cup of ice with a single berry on top. With ice and a berry in reach the host pours it, on the house; it is
// worth KeptStars, the debt is struck off, and a message says so. That day (berryDay) every child at the bar who has a
// cup of shaved ice is given a berry on top of it too, one berry each while they last, worth DayBerryStars.
// Kept per bar: berryDay (the day it was asked for, "osBerryDay") and keptBackCups ("osKeptBackCups"). Called from the
// bar's shaved ice and its pane (SushiBar.cs). Not tested in the game. C# 5.
using System;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public partial class Building_SushiBar
    {
        public const float KeptStars = 0.5f, DayBerryStars = 0.1f;
        public int berryDay = -1, keptBackCups;

        void BerryKeptBackExpose()
        {
            Scribe_Values.Look(ref berryDay, "osBerryDay", -1);
            Scribe_Values.Look(ref keptBackCups, "osKeptBackCups", 0);
        }

        // In spring: one who was owed the syrup as a child and has grown up since, with ice and a berry in reach.
        bool KeptBackFor(Pawn diner, int season)
        {
            if (!OwedSpring(diner, season) || diner.DevelopmentalStage == DevelopmentalStage.Child) return false;
            return InReach(IceName) != null && InReach(BerryName) != null;
        }

        string BerryKeptBack(Pawn diner, ref float stars)
        {
            Thing ice = InReach(IceName), berry = InReach(BerryName);
            if (ice == null || berry == null) return "";
            UseNote(ice);
            Thing oneIce = ice.stackCount > 1 ? ice.SplitOff(1) : ice;
            if (!oneIce.Destroyed) oneIce.Destroy(DestroyMode.Vanish);
            Thing oneBerry = berry.stackCount > 1 ? berry.SplitOff(1) : berry;
            if (!oneBerry.Destroyed) oneBerry.Destroy(DestroyMode.Vanish);
            berryOwed.Remove(diner.thingIDNumber);
            keptBackCups++;
            CuttingPromised(diner);      // THE BERRY BUSH BY THE DOOR (BarBerryBush.cs, backlog 384)
            berryDay = GenDate.DaysPassed;
            stars = Mathf.Min(5f, stars + KeptStars);
            MoteMaker.ThrowText(DrawPos, Map, "*one berry, for old times' sake*", new Color(0.9f, 0.3f, 0.45f), 3.5f);
            Messages.Message(diner.LabelShort + " was given a cup of ice with a single berry on top at " + Label + " one winter as a child, when the red cup's jar was empty, and was owed the first of the spring's syrup. They are grown now, and came back this spring and asked for the berry cup instead, for old times' sake. The host poured it on the house, and every child at the bar today gets a berry on their ice too.",
                new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
            return ", and asked for the berry cup instead of the syrup they were owed, for old times' sake: a cup of ice with a single berry on top, on the house, as they were given it one winter as a child";
        }

        // A child's cup of shaved ice on the day the berry cup was asked for: a berry on top.
        string DayBerry(Pawn diner, ref float stars)
        {
            if (berryDay != GenDate.DaysPassed || diner == null || diner.DevelopmentalStage != DevelopmentalStage.Child) return "";
            Thing berry = InReach(BerryName);
            if (berry == null) return "";
            Thing oneBerry = berry.stackCount > 1 ? berry.SplitOff(1) : berry;
            if (!oneBerry.Destroyed) oneBerry.Destroy(DestroyMode.Vanish);
            stars = Mathf.Min(5f, stars + DayBerryStars);
            return ", with a berry on top, because somebody grown asked for the berry cup today";
        }

        void BerryKeptBackPane(StringBuilder sb)
        {
            if (keptBackCups == 0) return;
            sb.AppendLine("Berry cups asked for again by those grown up since: " + keptBackCups + "." + (berryDay == GenDate.DaysPassed ? " Today every child's ice has a berry on top." : ""));
        }
    }
}
