// THE DROWNED FIRE STATION (round 950), a stratum below the unbottom. A fire station sunk whole: red quarry tiles
// (OS_PitFireStationTiles), a brass pole coming down through a hole in the ceiling from the dormitory above, fire
// engines with their ladders up and their brass gone green (OS_PitFeature_FireEngine), hoses in coils, buckets on hooks,
// helmets on pegs, a great alarm bell on the wall, and the station's day book left open on an engine's running board.
// By day hydrant crabs, helmet jellies like brass firemen's helmets and bucket snails; at night hose squid, ember
// cuttles that glow like coals, and the alarm shark, which hunts. Very rarely the engine whale, red and brass.
//  - A RESCUE THANKED (round 950). A diver who stands at a fire engine (within Reach) EngineLooks looks, once a dive each
//    (thankedBy), finds the day book on the running board and reads an entry in it: a rescue the station made that
//    nobody was ever thanked for, one of Rescues, one the colony has not read yet if any (PitLog.rescuesThanked). They
//    say thank you, out loud, to the empty station. ThankJoy recreation and OS_PitThought_Thanked (+3).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitFireStation
    {
        public const string Key = "FireStation", EngineDef = "OS_PitFeature_FireEngine", Floor = "OS_PitFireStationTiles", WhaleDef = "Fish_Pit_EngineWhale";
        public const float Reach = 2f, ThankJoy = 0.15f;
        public const int EngineLooks = 2;

        // "who was rescued|by whom, and how": sixteen rescues in the day book that nobody was ever thanked for.
        public static readonly string[] Rescues =
        {
            "the harbourmaster's cat|brought down from the top of the gasworks chimney by Fireman Price, who was not fond of cats",
            "the whole of the infants' class|carried out of the school one by one by the night watch, the night the boiler went",
            "Mr and Mrs Oddie and their piano|got out of the flood in the low town, the piano last, by six men and a rope",
            "a boy stuck in the park railings|freed with soap, patience and a song by Station Officer Grey",
            "the bakery|saved from its own ovens on Christmas Eve, and the bread with it",
            "a dog that had fallen down the old well|fetched up in a bucket by the youngest on the watch",
            "the lighthouse keeper|taken off the rock in a gale in the station's boat, which nobody knew it could sail",
            "three sisters and a parrot|got down the ladder from the burning hat shop, the parrot complaining all the way",
            "the church bells|stopped from ringing themselves off their frame in the great wind, by a man on a rope in the dark",
            "a horse in the river|swum out to and brought in by Fireman Hale, who could not swim",
            "the town's records|carried out of the burning town hall in armfuls, so that everybody's name was kept",
            "a man on the cinema roof|talked down, gently, over the course of a whole film",
            "a baby in a pram on the pier in a storm|run back for by somebody who never gave her name",
            "the fair's carousel horses|saved from the fire in the winter store, every one, and painted again",
            "the whole of Fen Lane|woken up and got out, door by door, before the gas went",
            "the last call-out|which came in on the night the water came: the station went out to it, all of them, and the book does not say whether they came back"
        };

        public static string Who(int i) { string s = Rescues[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string How(int i) { string s = Rescues[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(EngineDef);
            if (def == null) return;
            List<Thing> engines = map.listerThings.ThingsOfDef(def);
            if (engines.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.thankedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(engines, p.Position, Reach);
                if (t == null) { mem.engineNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.engineNear.TryGetValue(p.thingIDNumber, out n);
                mem.engineNear[p.thingIDNumber] = ++n;
                if (n < EngineLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a page turns*", 3f); continue; }
                mem.engineNear.Remove(p.thingIDNumber);
                mem.thankedBy.Add(p.thingIDNumber);
                Thank(p, t, map);
            }
        }

        // ---------------------------------------------------------------- a rescue thanked (round 950)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Rescues.Length; i++) if (log == null || !log.rescuesThanked.Contains(Who(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Rescues.Length);
        }

        static void Thank(Pawn p, Thing engine, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.rescuesThanked.Contains(Who(i));
            if (isNew) log.rescuesThanked.Add(Who(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += ThankJoy;
            PitThoughts.Give(p, "OS_PitThought_Thanked");
            MoteMaker.ThrowText(engine.DrawPos, map, "*thank you*", 5f);
            Messages.Message(p.LabelShort + " found the day book of the drowned fire station open on the running board of an engine, and read an entry in it, in a hurried hand: " + Who(i) + ", " + How(i) + ". Nobody ever thanked them for it. " + p.LabelShort + " said thank you, out loud, to the empty station." + (isNew ? " (" + log.rescuesThanked.Count + " of " + Rescues.Length + " rescues.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
