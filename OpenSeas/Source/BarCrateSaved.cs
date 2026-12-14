// THE CRATE THAT DID NOT GO UP (14 Dec, backlog 362). The other side of a crate gone up (BarCrateWentUp.cs): a colonist
// seen carrying a crate of fireworks (Thing_FireworksCrate) with a fire within FireNear cells of them has pulled it out
// of the fire's way before it could catch. They take a good memory for it at once (OS_GotTheCrateOut, +5, six days:
// "I got the crate out") and a message says so. That evening (hours 18 to 23, the same day or the next if it was late),
// the first bar they stand within SeeReach cells of with at least one regular there cheers them: each regular there
// stands them a drink (OS_StoodADrinkForTheCrate, +2 each, stacking to six, two days; a little joy each, JoyEach, up to
// JoyMost), and thinks the better of them for it (OS_CrateSaverRespected, social +6, twenty days). A mote and a
// message. Once a rescue. Kept in BarWorld.crateSaver / crateSaverName / crateSavedDay (saved: "osCrateSaver",
// "osCrateSaverName", "osCrateSavedDay"); crateSaver 0 is none.
// ErrorOnce 81241399 (in the bar's tick). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarCrateSaved
    {
        public const float FireNear = 6f, SeeReach = 14f, JoyEach = 0.05f, JoyMost = 0.3f;
        public const int RegularsMost = 6;

        public static void Tick(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || bar == null || !bar.Spawned) return;
            Map map = bar.Map;
            Spot(w, map);
            if (w.crateSaver == 0) return;
            int today = GenDate.DaysPassed;
            if (today - w.crateSavedDay > 1) { w.crateSaver = 0; w.crateSaverName = null; return; }
            int h = GenLocalDate.HourOfDay(map);
            if (h < 18) return;
            Pawn saver = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                if (p.thingIDNumber == w.crateSaver) { saver = p; break; }
            if (saver == null || saver.Downed || !saver.Position.InHorDistOf(bar.Position, SeeReach)) return;
            List<Pawn> regs = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (p == null || p == saver || p.Dead || p.Downed || !p.RaceProps.Humanlike || !Regulars.Is(p)) continue;
                if (!p.Position.InHorDistOf(bar.Position, SeeReach)) continue;
                regs.Add(p);
                if (regs.Count >= RegularsMost) break;
            }
            if (regs.Count == 0) return;
            w.crateSaver = 0;
            string name = saver.LabelShort;
            w.crateSaverName = null;
            ThoughtDef drink = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_StoodADrinkForTheCrate");
            ThoughtDef respect = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CrateSaverRespected");
            for (int i = 0; i < regs.Count; i++)
            {
                if (drink != null && saver.needs != null && saver.needs.mood != null) saver.needs.mood.thoughts.memories.TryGainMemory(drink);
                if (respect != null && regs[i].needs != null && regs[i].needs.mood != null) regs[i].needs.mood.thoughts.memories.TryGainMemory(respect, saver);
            }
            if (saver.needs != null && saver.needs.joy != null) saver.needs.joy.CurLevel += Mathf.Min(JoyMost, JoyEach * regs.Count);
            MoteMaker.ThrowText(saver.DrawPos + new Vector3(0f, 0f, 0.8f), map, "*a drink for the crate*", new Color(1f, 0.8f, 0.45f), 4f);
            Messages.Message(name + " is cheered at " + bar.Label + " for getting the crate of fireworks out of the fire's way: " + (regs.Count == 1 ? regs[0].LabelShort + " stands them a drink" : "the " + regs.Count + " regulars there each stand them a drink") + ".", new LookTargets(saver), MessageTypeDefOf.PositiveEvent, false);
        }

        // A colonist carrying a crate with a fire near them: they are getting it out.
        static void Spot(BarWorld w, Map map)
        {
            List<Thing> fires = map.listerThings.ThingsOfDef(ThingDefOf.Fire);
            if (fires == null || fires.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.carryTracker == null || !(p.carryTracker.CarriedThing is Thing_FireworksCrate)) continue;
                if (w.crateSaver == p.thingIDNumber) continue;
                bool near = false;
                for (int i = 0; i < fires.Count && !near; i++)
                    if (fires[i] != null && fires[i].Spawned && fires[i].Position.InHorDistOf(p.Position, FireNear)) near = true;
                if (!near) continue;
                w.crateSaver = p.thingIDNumber;
                w.crateSaverName = p.LabelShort;
                w.crateSavedDay = GenDate.DaysPassed;
                ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_GotTheCrateOut");
                if (th != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(th);
                Messages.Message(p.LabelShort + " has got a crate of fireworks out of the fire's way before it could catch. The bar will hear of it this evening.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }
    }
}
