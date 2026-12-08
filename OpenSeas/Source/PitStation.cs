// THE DROWNED RAILWAY STATION (round 720), a stratum below the unbottom. A railway station sunk whole under an iron
// and glass roof gone green: platforms off into the dark, a round clock stopped at a quarter to, benches, a tea room,
// and over every platform a departures board (OS_PitFeature_Departures) whose letters still turn over, clack-clack.
// By day porter crabs carry lost things up and down, signal rays lie on the tracks, and whistle fish dart round the
// clock; at night coal eels slide out of the bunkers, tail-lamp snails creep along the rails, and the guard shark
// walks the platforms and hunts any diver without a ticket. Very rarely the night mail comes in, a whale lit like a
// train.
//  - THE TRAIN (round 720). Each dive has an hour the train comes in (trainHour, from TrainFrom to TrainTo). A diver
//    who stands under a departures board (within Reach) ReadLooks looks reads it, once a dive each: it tells the hour.
//    At that hour the train comes in, once a dive (trainCame): a letter; and every diver standing on a platform, within
//    Platform of a board, sees it ("saw the drowned train come in", +4).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitStation
    {
        public const string Key = "Station", BoardDef = "OS_PitFeature_Departures", MailDef = "Fish_Pit_NightMail";
        public const float Reach = 2f, Platform = 5f;
        public const int ReadLooks = 2, TrainFrom = 6, TrainTo = 22;
        static readonly string[] Places = { "Lowmarsh", "Saltings Halt", "Fathom Junction", "Undertown", "Bellwether", "Kelp Street", "the Sunken Quay", "Grey Haven Sidings" };

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            if (mem.trainHour < 0) mem.trainHour = Rand.Range(TrainFrom, TrainTo);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BoardDef);
            if (def == null) return;
            List<Thing> boards = map.listerThings.ThingsOfDef(def);
            if (boards.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.boardRead.Contains(p.thingIDNumber)) continue;
                Thing board = Near(boards, p.Position, Reach);
                if (board == null) { mem.boardReading.Remove(p.thingIDNumber); continue; }
                int n;
                mem.boardReading.TryGetValue(p.thingIDNumber, out n);
                mem.boardReading[p.thingIDNumber] = ++n;
                if (n < ReadLooks) { MoteMaker.ThrowText(board.DrawPos, map, "*clack-clack*", 2f); continue; }
                mem.boardReading.Remove(p.thingIDNumber);
                mem.boardRead.Add(p.thingIDNumber);
                int now = GenLocalDate.HourOfDay(map);
                Messages.Message(p.LabelShort + " has stood under a departures board in the drowned railway station while its letters turned over, clack-clack, and settled: " + Places[Rand.Range(0, Places.Length)].ToUpper() + ", " + Hour(mem.trainHour) + ", ON TIME." + (mem.trainCame ? " It has been and gone." : mem.trainHour == now ? " That's now." : ""), new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
            if (!mem.trainCame && GenLocalDate.HourOfDay(map) == mem.trainHour)
            {
                mem.trainCame = true;
                Train(map, boards);
            }
        }

        static string Hour(int h) { return (h < 10 ? "0" : "") + h + ":00"; }

        static Thing Near(List<Thing> boards, IntVec3 at, float r)
        {
            for (int i = 0; i < boards.Count; i++) if (boards[i].Position.InHorDistOf(at, r)) return boards[i];
            return null;
        }

        static void Train(Map map, List<Thing> boards)
        {
            var saw = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || Near(boards, p.Position, Platform) == null) continue;
                saw.Add(p);
                PitThoughts.Give(p, "OS_PitThought_Train");
            }
            for (int i = 0; i < boards.Count; i++) if (Rand.Chance(0.3f)) MoteMaker.ThrowText(boards[i].DrawPos, map, "*toot toot*", 4f);
            string names = "";
            for (int i = 0; i < saw.Count; i++) names += (i == 0 ? "" : i == saw.Count - 1 ? " and " : ", ") + saw[i].LabelShort;
            Find.LetterStack.ReceiveLetter("The train comes in", "Right on time, at " + Hour(GenLocalDate.HourOfDay(map)) + ", out of the dark at the end of the platforms of the drowned railway station came a light, and a sound like a long breath, and then the train: an engine black and green and brass, and carriages behind it lit warm yellow, every window, gliding in through the water as if it were air, and stopping.\n\nThe doors opened all along it. Nobody got off. Nobody got on. A whistle went, somewhere, and the doors shut, and it pulled out again, slowly, into the dark at the other end, and the lights went with it.\n\n" + (saw.Count > 0 ? names + (saw.Count == 1 ? " was" : " were") + " on the platform to see it." : "None of the divers was on a platform to see it close, only the light of it, going."), LetterDefOf.PositiveEvent, saw.Count > 0 ? new LookTargets(saw[0]) : new LookTargets(boards[0]));
        }
    }
}
