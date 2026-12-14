// A CUP LEFT OUT (14 Dec, backlog 308). A regular with their own cup in the jade set (Regulars.TeaHonoured: given
// the tea ceremony) who dies, or whose people turn on the colony, or who is otherwise struck off the regulars' list
// for good other than by joining the colony (Regulars.Tidy calls Gone), is not forgotten at the bar. From the next
// evening (hours 17 to 23, a day after they were gone or later) the first bar with the jade set in reach and at least
// one other regular within SeeReach cells of it sets their cup out on the counter, full, by an empty stool. Every
// regular there who sees it takes a small sad memory together (OS_CupLeftOut, -2, three days), and each of them
// thinks a little better of each other one there (OS_CupLeftOutTogether, social +6, fifteen days): the bar's regulars
// are a little closer. A message, a mote over the bar. One cup an evening; a cup nobody has come to see in
// ForgetDays days is put away quietly. Kept in BarWorld.cupsOut / cupsOutDay (saved, "osCupsOut", "osCupsOutDay").
// ErrorOnce 81241350 (in Regulars.Tidy), 81241351 (in the bar's tick). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarCupLeftOut
    {
        public const float SeeReach = 14f;
        public const int ForgetDays = 15;

        public static void Gone(BarWorld w, Pawn p)
        {
            if (w == null || p == null || !Regulars.TeaHonoured(p)) return;
            if (p.Faction == Faction.OfPlayer && !p.Dead) return;          // joined the colony: their cup is still in use
            if (w.cupsOut == null) w.cupsOut = new List<string>();
            if (w.cupsOutDay == null) w.cupsOutDay = new List<int>();
            string n = p.LabelShort;
            if (n.NullOrEmpty() || w.cupsOut.Contains(n)) return;
            w.cupsOut.Add(n);
            w.cupsOutDay.Add(GenDate.DaysPassed);
            ThingDef usual = Regulars.Usual(p);      // THE EMPTY STOOL'S PLATE (BarStoolKept.cs, backlog 372): what they always had
            if (usual != null)
            {
                if (w.goneUsual == null) w.goneUsual = new List<string>();
                w.goneUsual.Add(n + "\t" + usual.defName);
                while (w.goneUsual.Count > 20) w.goneUsual.RemoveAt(0);
            }
            w.teaHonoured.Remove(p.thingIDNumber);
        }

        public static void Tick(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.cupsOut == null || w.cupsOut.Count == 0 || bar == null || !bar.Spawned) return;
            int today = GenDate.DaysPassed;
            for (int i = w.cupsOut.Count - 1; i >= 0; i--)
                if (i < w.cupsOutDay.Count && today - w.cupsOutDay[i] > ForgetDays) { w.cupsOut.RemoveAt(i); w.cupsOutDay.RemoveAt(i); }
            if (w.cupsOut.Count == 0) return;
            int h = GenLocalDate.HourOfDay(bar.Map);
            if (h < 17) return;
            int at = -1;
            for (int i = 0; i < w.cupsOut.Count; i++) if (i < w.cupsOutDay.Count && w.cupsOutDay[i] < today) { at = i; break; }
            if (at < 0) return;
            if (bar.InReach(Building_SushiBar.TeaSetName) == null) return;
            List<Pawn> saw = new List<Pawn>();
            foreach (Pawn p in bar.Map.mapPawns.AllPawnsSpawned)
            {
                if (p == null || p.Dead || p.Downed || !p.RaceProps.Humanlike || !Regulars.Is(p)) continue;
                if (!p.Position.InHorDistOf(bar.Position, SeeReach)) continue;
                saw.Add(p);
            }
            if (saw.Count == 0) return;
            string who = w.cupsOut[at];
            w.cupsOut.RemoveAt(at); w.cupsOutDay.RemoveAt(at);
            ThoughtDef sad = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CupLeftOut");
            ThoughtDef close = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CupLeftOutTogether");
            for (int i = 0; i < saw.Count; i++)
            {
                Pawn p = saw[i];
                if (p.needs == null || p.needs.mood == null) continue;
                if (sad != null) p.needs.mood.thoughts.memories.TryGainMemory(sad);
                if (close != null)
                    for (int k = 0; k < saw.Count; k++) if (k != i) p.needs.mood.thoughts.memories.TryGainMemory(close, saw[k]);
            }
            MoteMaker.ThrowText(bar.DrawPos, bar.Map, "*a cup left out*", new Color(0.6f, 0.85f, 0.7f), 4f);
            int kept = bar.StoolKeptStart(who);      // THE STOOL KEPT (BarStoolKept.cs, backlog 364)
            string names = "";
            for (int i = 0; i < saw.Count; i++) names += (i == 0 ? "" : i == saw.Count - 1 ? " and " : ", ") + saw[i].LabelShort;
            Messages.Message("The host took " + who + "'s cup down from the rack by the jade set this evening, filled it, and set it out on the counter by an empty stool, where " + who + " used to sit. Nobody sat there. " + names + ((saw.Count == 1 ? " saw it, and drank to them." : " saw it, and drank to them together.") + (kept >= 0 ? " The stool stays " + who + "'s for the season." : "")),
                new LookTargets(bar), MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
