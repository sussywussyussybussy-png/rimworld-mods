// THE RED CUP'S OWN JAR (14 Dec, backlog 368). Once the red cup (BarRedCup.cs, backlog 310) has been asked for three
// times at a bar, the host keeps a jar of berry syrup back for it under the counter. Once a day, while there is berry
// syrup in reach and the jar holds fewer than RedJarFull cups, a jar from the stock goes into it. It is never sold
// over the counter. A child at the bar has their ice poured from it in any season, red. That needs ice in reach, but
// no syrup on the shelf, and does not touch the stock. It sells at double like any syrup cup. The pane says how many
// cups are left in it.
// Kept per bar: redCupAsked, redJar, redJarDay (saved "osRedCupAsked", "osRedJar", "osRedJarDay"). Called from the
// bar's shaved ice and its pane (SushiBar.cs) and from BarTick. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public partial class Building_SushiBar
    {
        public const int RedJarAsks = 3, RedJarFull = 3;
        public int redCupAsked, redJar, redJarDay = -1;

        void RedCupJarExpose()
        {
            Scribe_Values.Look(ref redCupAsked, "osRedCupAsked", 0);
            Scribe_Values.Look(ref redJar, "osRedJar", 0);
            Scribe_Values.Look(ref redJarDay, "osRedJarDay", -1);
        }

        bool RedJarKept { get { return redCupAsked >= RedJarAsks; } }

        // The red cup has been asked for here, whether it went out or not.
        void RedCupAskedHere()
        {
            redCupAsked++;
            if (redCupAsked != RedJarAsks) return;
            Messages.Message("The red cup has been asked for three times now at " + Label + ". From today the host keeps a jar of berry syrup back for it under the counter. It is never sold over the counter, and it is poured only for a child, whatever the season.",
                new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // Is the child's ice to be poured from the kept jar?
        bool RedJarFor(Pawn diner)
        {
            return RedJarKept && redJar > 0 && diner != null && diner.DevelopmentalStage == DevelopmentalStage.Child;
        }

        // Once a day: a jar from the stock into the kept jar, if it is not full.
        void RedJarTick()
        {
            if (!RedJarKept || redJar >= RedJarFull || !Spawned) return;
            int today = GenDate.DaysPassed;
            if (redJarDay == today) return;
            Thing s = InReach(SyrupName);
            if (s == null) return;
            redJarDay = today;
            Thing one = s.stackCount > 1 ? s.SplitOff(1) : s;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            redJar++;
            if (redJar == RedJarFull) MoteMaker.ThrowText(DrawPos, Map, "*the red cup's jar is full*", new Color(0.95f, 0.35f, 0.4f), 3.5f);
        }

        void RedJarPane(StringBuilder sb)
        {
            if (!RedJarKept) return;
            sb.AppendLine("The red cup's jar, under the counter, for children only: " + (redJar == 0 ? "empty" : redJar + " of " + RedJarFull + " cups left") + ".");
        }
    }
}
