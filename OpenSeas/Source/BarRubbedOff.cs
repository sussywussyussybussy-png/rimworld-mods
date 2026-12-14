// RUBBED OFF THE SLATE (14 Dec, backlog 317). A regular who settles their whole tab at the bar (in the review, where a
// tab is paid down: nothing left running) asks the host to rub their name off the slate there and then, with everyone
// watching. They take a small good memory for it (OS_RubbedOffTheSlate, +2, a day). Every other regular on the map who
// still has a tab running looks a little longer at their own sum, and pays a tenth of it down on the spot (rounded up,
// at least one silver, at most SlateShameMost), into the bar's takings. A message when anyone does. Only for a tab of
// SlateMin silver or more, and once a day at each bar (rubbedDay, saved "osRubbedDay").
// ErrorOnce 81241356. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public partial class Building_SushiBar
    {
        public int rubbedDay = -1;
        public const int SlateMin = 20, SlateShameMost = 40;

        bool RubbedOff(Pawn diner, int owed)
        {
            if (diner == null || owed < SlateMin || rubbedDay == GenDate.DaysPassed) return false;
            rubbedDay = GenDate.DaysPassed;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_RubbedOffTheSlate");
            if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
            MoteMaker.ThrowText(DrawPos, Map, "*wiped off*", new Color(0.92f, 0.92f, 0.88f), 3.5f);
            BarWorld w = BarWorld.Get;
            if (w == null) return true;
            int total = 0; List<string> who = new List<string>();
            for (int i = 0; i < w.regulars.Count && i < w.regularTab.Count; i++)
            {
                Pawn r = w.regulars[i];
                if (r == null || r == diner || !r.Spawned || r.Map != Map || w.regularTab[i] <= 0) continue;
                int down = Mathf.Clamp((w.regularTab[i] + 9) / 10, 1, SlateShameMost);
                w.regularTab[i] -= down;
                total += down;
                who.Add(r.LabelShort);
            }
            if (total > 0)
            {
                Pay(total);
                Messages.Message(diner.LabelShort + " settled up at " + Label + " and asked for their name to be rubbed off the slate there and then; and " + string.Join(", ", who.ToArray()) + (who.Count == 1 ? ", whose name is still on it, looked" : ", whose names are still on it, looked") + " a little longer at the sum by it, and paid " + total + " silver down between them on the spot.",
                    new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            return true;
        }
    }
}
