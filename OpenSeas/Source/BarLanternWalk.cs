// THE LANTERN WALK HOME (14 Dec, backlog 366). On a settling up evening under the lanterns (SettlingLanterns, in
// BarSettlingLanterns.cs), every regular who settles their slate there that evening is remembered (lanternWalkers, by
// id, for the evening only). At closing (ClosedUp), if any did, they go home together, each taking one of the bar's
// paper lanterns down to light the way: a message, a mote over the bar, and those of them still on the map take a small
// good memory of it (OS_LanternWalkHome, +3, a day). The lanterns are out for the night (lanternsOut, saved "osLanternsOut",
// with the day, "osLanternsOutDay"). The next morning (from LanternsBackHour, any day after) they have come back, left
// on the step, and in one of them some silver: SilverEach for every lantern, and a little over (Rand 0 to SilverOver),
// dropped by the bar. A message. ErrorOnce 81241407 (the walk, at closing), 81241408 (the lanterns back, in the tick),
// 81241409 (a walker counted). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public partial class Building_SushiBar
    {
        public const int LanternsBackHour = 6, LanternSilverEach = 4, LanternSilverOver = 10, LanternWalkersMost = 8;
        readonly List<int> lanternWalkers = new List<int>();      // regulars who settled their slate under the lanterns this evening (not saved)
        int lanternWalkDay = -1;
        public int lanternsOut, lanternsOutDay = -1;

        void LanternWalkExpose()
        {
            Scribe_Values.Look(ref lanternsOut, "osLanternsOut", 0);
            Scribe_Values.Look(ref lanternsOutDay, "osLanternsOutDay", -1);
        }

        // From Finished: a regular settled their slate today.
        void LanternWalker(Pawn diner)
        {
            if (diner == null || !SettlingLanterns) return;
            int today = GenDate.DaysPassed;
            if (lanternWalkDay != today) { lanternWalkers.Clear(); lanternWalkDay = today; }
            if (!lanternWalkers.Contains(diner.thingIDNumber) && lanternWalkers.Count < LanternWalkersMost) lanternWalkers.Add(diner.thingIDNumber);
        }

        // At closing: they walk home together, a lantern each.
        void LanternWalkHome()
        {
            int today = GenDate.DaysPassed;
            if (lanternWalkDay != today || lanternWalkers.Count == 0 || lanternsOut > 0) return;
            int n = lanternWalkers.Count;
            HashSet<int> who = new HashSet<int>(lanternWalkers);
            lanternWalkers.Clear();
            lanternsOut = n; lanternsOutDay = today;
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_LanternWalkHome");
            List<string> names = new List<string>();
            foreach (Pawn p in Map.mapPawns.AllPawnsSpawned)
            {
                if (p == null || p.Dead || !who.Contains(p.thingIDNumber)) continue;
                names.Add(p.LabelShort);
                if (th != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(th);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 0.8f), Map, "*a lantern home*", new Color(1f, 0.75f, 0.45f), 3.5f);
            }
            MoteMaker.ThrowText(DrawPos, Map, "*the lanterns go home*", new Color(1f, 0.75f, 0.45f), 4f);
            Messages.Message("At closing, the " + (n == 1 ? "regular" : n + " regulars") + " who settled their slate at " + Label + " this evening went home together" + (names.Count > 0 ? " (" + string.Join(", ", names.ToArray()) + ")" : "") + ", " + (n == 1 ? "taking one of the paper lanterns down" : "each taking one of the paper lanterns down") + " to light the way. They will bring them back.",
                new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // The next morning: the lanterns back on the step, and silver in one of them.
        void LanternsBack()
        {
            if (lanternsOut <= 0 || GenDate.DaysPassed <= lanternsOutDay) return;
            if (GenLocalDate.HourOfDay(Map) < LanternsBackHour) return;
            int n = lanternsOut;
            lanternsOut = 0; lanternsOutDay = -1;
            int silver = n * LanternSilverEach + Rand.RangeInclusive(0, LanternSilverOver);
            Thing s = ThingMaker.MakeThing(ThingDefOf.Silver);
            s.stackCount = silver;
            GenPlace.TryPlaceThing(s, Position, Map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(DrawPos, Map, "*the lanterns are back*", new Color(1f, 0.75f, 0.45f), 4f);
            Messages.Message("The paper lanterns have come back to " + Label + ": " + (n == 1 ? "it was" : "all " + n + " of them were") + " left on the step in the night, and in one there were " + silver + " silver, and no note.",
                new LookTargets(s), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
