// THE DROWNED CINEMA (round 810), a stratum below the unbottom. A picture house sunk whole: red patterned carpet
// (OS_PitCinemaCarpet) down the aisles, rows of tip-up velvet seats (OS_PitFeature_CinemaSeats) gone soft and dark,
// a screen at the far end that is still lit, and on it, flickering, a film that nobody ever made. By day popcorn crabs
// scuttle under the seats, ices jellies drift up and down the aisles and reel snails unspool in the projection room; at
// night newsreel squid hang before the screen, usherette cuttles show nobody to their seats, and the late show shark,
// silver as the screen, hunts the aisles. Very rarely the silver screen whale hangs before the screen and the film plays
// on its side instead.
//  - THE FILM NOBODY MADE (round 810). Each dive the screen shows one of Films (film, chosen when the first diver sits,
//    one the colony has not seen if any; PitLog.filmsSeen). A diver who stands at a row of seats (within Reach)
//    SeatLooks looks sits and watches it, once a dive each (watched): the film's story in a message, "a film nobody
//    made" (OS_PitThought_FilmNobodyMade, +3), and FilmJoy recreation.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitCinema
    {
        public const string Key = "Cinema", SeatsDef = "OS_PitFeature_CinemaSeats", Carpet = "OS_PitCinemaCarpet", WhaleDef = "Fish_Pit_SilverScreenWhale";
        public const float Reach = 1.5f, FilmJoy = 0.3f;
        public const int SeatLooks = 2;

        // The films on the drowned cinema's screen: "title|what happens in it". Nobody made them.
        public static readonly string[] Films =
        {
            "The Long Way Down|a diver goes down a hole forever, and at the bottom is a kitchen, and someone is making tea, and says: there you are",
            "Lighthouse Keeper's Daughter|a girl waits at a lamp for a ship that never comes, and the film does not mind, and neither, in the end, does she",
            "Thirteen Fathoms|a submarine crew play cards for three hours, in real time, and nobody wins",
            "The Colony|people who look very like the people watching build a house, and fall out, and make up, and it is hard to watch and you cannot look away",
            "Whale Song|the whole film is the sea, from underneath, and a sound, and it is the best film anyone has ever seen",
            "A Matinee for One|an empty cinema shows a film to one fish, and the fish cries",
            "Here Be Dragons|a map comes to life and the dragons at its edges turn out to be shy",
            "The Last Train|a train goes through a dark country with its windows lit and nobody gets off; there is a seat on it with your name",
            "Upstairs|people walk about on a ceiling, and look down, and wave",
            "The Drowning of the Town|a town goes under the sea one street at a time, the band playing in the square to the last",
            "Cartoon: Popcorn Pete|a crab steals popcorn from under the seats, and is chased, and gets away, and the audience cheers",
            "Interval|it is just the word INTERVAL for ninety minutes, and somehow it is gripping",
            "The Mermaid Who Was Not|a woman with a fish's tail insists she is a fish with a woman's top half, and wins the argument",
            "Newsreel, Year Unknown|a parade in a city that does not exist, for a victory in a war nobody fought, and everyone is so happy",
            "Coming Soon|every trailer for every film that was never made, one after another, each better than the last",
            "The End|the end of a film; just the ending, the music swelling, the couple turning, the words THE END, again and again, gently, for ever",
        };

        public static string Title(int i) { string s = Films[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Plot(int i) { string s = Films[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(SeatsDef);
            if (def == null) return;
            List<Thing> seats = map.listerThings.ThingsOfDef(def);
            if (seats.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.watched.Contains(p.thingIDNumber)) continue;
                Thing s = Near(seats, p.Position, Reach);
                if (s == null) { mem.seatNear.Remove(p.thingIDNumber); continue; }
                if (mem.film < 0) mem.film = Pick();
                int n;
                mem.seatNear.TryGetValue(p.thingIDNumber, out n);
                mem.seatNear[p.thingIDNumber] = ++n;
                if (n < SeatLooks) { MoteMaker.ThrowText(s.DrawPos, map, "*" + Title(mem.film) + "*", 3f); continue; }
                mem.seatNear.Remove(p.thingIDNumber);
                mem.watched.Add(p.thingIDNumber);
                Watch(p, map, mem.film);
            }
        }

        // ---------------------------------------------------------------- the film nobody made (round 810)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Films.Length; i++) if (log == null || !log.filmsSeen.Contains(Title(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Films.Length);
        }

        static void Watch(Pawn p, Map map, int f)
        {
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.filmsSeen.Contains(Title(f));
            if (isNew) log.filmsSeen.Add(Title(f));
            if (p.needs != null && p.needs.joy != null)
            {
                JoyKindDef jk = DefDatabase<JoyKindDef>.GetNamedSilentFail("Television");
                p.needs.joy.GainJoy(FilmJoy, jk ?? JoyKindDefOf.Meditative);
            }
            PitThoughts.Give(p, "OS_PitThought_FilmNobodyMade");
            MoteMaker.ThrowText(p.DrawPos, map, "*watches*", 3f);
            Messages.Message(p.LabelShort + " sat down in a soft wet velvet seat in the drowned cinema, and the screen flickered, and the film began: \"" + Title(f) + "\". Nobody made it. In it, " + Plot(f) + "." + (isNew ? " (" + log.filmsSeen.Count + " of " + Films.Length + " films seen.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
