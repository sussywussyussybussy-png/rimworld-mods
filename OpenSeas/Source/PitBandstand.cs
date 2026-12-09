// THE DROWNED BANDSTAND (round 910), a stratum below the unbottom, out of the shops at last and into a drowned park:
// long dark municipal grass with the mower's stripes still in it (OS_PitParkLawn), flower beds gone to weed, a park
// keeper's hut, a little lake with a boathouse, rows of folding chairs, and here and there a round cast-iron bandstand
// with a striped roof and music stands on it (OS_PitFeature_Bandstand). By day cornet crabs hoot among the chairs,
// sheet-music jellies settle on the music stands and park-bench snails creep along the flower beds; at night baton
// squid beat time on the water, cymbal cuttles crash, and the tuba shark hunts the park to an oom-pah it makes itself.
// Very rarely the euphonium whale sings round the bandstand.
//  - A TUNE (round 910). A diver who waits at the steps of a bandstand (within Reach) RequestLooks looks, as if making
//    a request, once a dive each (requestedBy), has the band strike up, though there is nobody on the bandstand: one
//    of Tunes, one the colony has not heard yet if any (PitLog.tunesHeard). Everyone on the layer hears it: TuneJoy
//    recreation each and OS_PitThought_ATune (+3).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitBandstand
    {
        public const string Key = "Bandstand", StandDef = "OS_PitFeature_Bandstand", Floor = "OS_PitParkLawn", WhaleDef = "Fish_Pit_EuphoniumWhale";
        public const float Reach = 2f, TuneJoy = 0.15f;
        public const int RequestLooks = 2;

        // "the tune|what it is": sixteen tunes the band on the drowned bandstand plays.
        public static readonly string[] Tunes =
        {
            "The Esplanade March|which everyone walks in step to without meaning to",
            "Under the Lime Trees|a waltz for a hot afternoon",
            "The Boating Lake Polka|played a little faster every time round",
            "Sunday in the Gardens|slow, with a solo for the cornet",
            "The Park Keeper's Lament|about a key that was lost",
            "Deckchairs, Twopence|a comic song with a part for the audience",
            "The Floral Clock|which keeps time to the minute",
            "Selections from an Operetta Nobody Remembers|in four parts, with cuts",
            "The Last Tram Home|which always ends too soon",
            "Brass on the Breeze|a quickstep",
            "Rain Stopped Play|played under the bandstand roof while it pours",
            "The Bandmaster's Daughter|a gavotte, very correct",
            "Ices at the Interval|a novelty number with a whistle in it",
            "Over the Weir|a galop",
            "Evening Hymn|played while the lamps come on",
            "The Last Tune|which the band never got to play, because the water came",
        };
        public static string Tune(int i) { string s = Tunes[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string What(int i) { string s = Tunes[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(StandDef);
            if (def == null) return;
            List<Thing> stands = map.listerThings.ThingsOfDef(def);
            if (stands.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.requestedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(stands, p.Position, Reach);
                if (t == null) { mem.requestNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.requestNear.TryGetValue(p.thingIDNumber, out n);
                mem.requestNear[p.thingIDNumber] = ++n;
                if (n < RequestLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a cough*", 3f); continue; }
                mem.requestNear.Remove(p.thingIDNumber);
                mem.requestedBy.Add(p.thingIDNumber);
                Play(p, t, map);
                return;
            }
        }

        // ---------------------------------------------------------------- a tune (round 910)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Tunes.Length; i++) if (log == null || !log.tunesHeard.Contains(Tune(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Tunes.Length);
        }

        static void Play(Pawn p, Thing stand, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.tunesHeard.Contains(Tune(i));
            if (isNew) log.tunesHeard.Add(Tune(i));
            int heard = 0;
            foreach (Pawn c in map.mapPawns.FreeColonistsSpawned)
            {
                if (c.Dead) continue;
                if (c.needs != null && c.needs.joy != null) c.needs.joy.CurLevel += TuneJoy;
                PitThoughts.Give(c, "OS_PitThought_ATune");
                heard++;
            }
            MoteMaker.ThrowText(stand.DrawPos, map, "*" + Tune(i) + "*", 5f);
            Messages.Message(p.LabelShort + " stood at the steps of the drowned bandstand and waited, as if they had asked for something, and after a while the sheet music on the stands turned over by itself, and somebody, nobody, tapped a baton twice on a music stand, and the band struck up " + Tune(i) + ", " + What(i) + ". There was nobody on the bandstand, and " + (heard == 1 ? "only " + p.LabelShort + " to hear it" : "everyone in the park heard it") + "." + (isNew ? " (" + log.tunesHeard.Count + " of " + Tunes.Length + " tunes.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
