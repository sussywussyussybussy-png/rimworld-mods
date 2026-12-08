// THE DROWNED PLANETARIUM (round 760), a stratum below the unbottom, the drowned observatory's twin. A great dark dome
// over rows of tip-up seats in a ring (OS_PitDomeCarpet), and in the middle the star projectors
// (OS_PitFeature_StarProjector), black iron, two globes on a stalk studded with lenses, still turning and throwing stars
// onto the dome: not our stars, the stars of a sky that never was. By day usher crabs show divers to their seats, dome
// jellies drift under the ceiling and orrery fish circle the projectors; at night projector octopuses sit on the
// lenses, meteor eels shoot across the dome, and the blackout shark, a hole in the sky going by, hunts. Very rarely the
// crater whale hangs under the dome and is the moon.
//  - THE SKY THAT NEVER WAS (round 760). A diver who stands by a projector (within Reach) LookLooks looks looks up,
//    once a dive each (skyRead), and sees one of Constellations on the dome (one they have not seen first, if there is
//    one; PitLog.skySeen keeps those seen, ever). A new one: "a sky that never was" (+2), and a message with how many
//    of the sky's constellations the colony has seen so far.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitPlanetarium
    {
        public const string Key = "Planetarium", ProjectorDef = "OS_PitFeature_StarProjector", Carpet = "OS_PitDomeCarpet", WhaleDef = "Fish_Pit_CraterWhale";
        public const float Reach = 1.5f;
        public const int LookLooks = 2;

        // The constellations of the sky that never was: a name, and what it is said to mean.
        public static readonly string[] Constellations =
        {
            "the Kettle|seven stars in a squat ring with a spout; when it rises, someone is coming home",
            "the Drowned Horse|a long neck of faint stars going down into nothing; it is never seen whole",
            "the Lesser Spoon|four stars and a handle; it stirs the other stars round, very slowly",
            "the Two Lamplighters|two bright stars that never quite meet, crossing the dome all night",
            "the Hat|three stars and a brim; it is said to belong to the Swimmer, who lost it",
            "the Lost Mitten|five stars in a lump, and one off on its own, which is the thumb",
            "the Ladder Going Down|nine stars in a line that go down past the edge of the dome and do not stop",
            "the Fish That Got Away|a curve of stars, and a gap where the biggest one should be",
            "the Long Table|twelve stars in two rows, one place always empty",
            "the Sleeping Aunt|a long shape of dim stars lying along the bottom of the dome; do not wake her",
            "the Wrong Turning|a bend of stars that goes one way and then, for no reason, another",
            "the Bell Jar|a round of stars with one bright star caught inside it",
            "the Great Ladle|the biggest of them, eleven stars; it pours the morning out",
            "the Unfinished Letter|stars in rows like handwriting, stopping halfway across",
            "the Swimmer|a figure of stars with its arms out, doing lengths across the dark",
            "the Cellar Door|four stars in a square and a fifth, dim, that is the keyhole",
            "the Second Moon|a ring of stars with nothing in the middle, where a moon was meant to go",
            "the Bucket|three stars and a handle; it goes down the well every night and comes up empty",
            "the Dog That Waits|a small shape of stars sitting by the Cellar Door, always",
            "the Open Umbrella|a spray of stars like spokes; it is meant to be lucky, which nobody believes",
            "the Lighthouse Keeper|one steady star, and a sweep of faint ones going round it",
            "the Small Crab|six stars, scuttling; it is a different shape every time anyone draws it",
            "the Pair of Scissors|two lines of stars crossing; it cuts the year in half",
            "the Empty Chair|four stars and a back, and nobody in it, and everybody knows whose it is",
        };

        public static string Name(string c) { int i = c.IndexOf('|'); return i < 0 ? c : c.Substring(0, i); }
        public static string Meaning(string c) { int i = c.IndexOf('|'); return i < 0 ? "" : c.Substring(i + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ProjectorDef);
            if (def == null) return;
            List<Thing> projectors = map.listerThings.ThingsOfDef(def);
            if (projectors.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.skyRead.Contains(p.thingIDNumber)) continue;
                Thing proj = Near(projectors, p.Position, Reach);
                if (proj == null) { mem.skyNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.skyNear.TryGetValue(p.thingIDNumber, out n);
                mem.skyNear[p.thingIDNumber] = ++n;
                if (n < LookLooks) { MoteMaker.ThrowText(proj.DrawPos, map, "*whirr*", 2f); continue; }
                mem.skyNear.Remove(p.thingIDNumber);
                mem.skyRead.Add(p.thingIDNumber);
                LookUp(p, map);
            }
        }

        static void LookUp(Pawn p, Map map)
        {
            PitLog log = PitLog.Get;
            var unseen = new List<string>();
            for (int i = 0; i < Constellations.Length; i++)
                if (log == null || !log.skySeen.Contains(Name(Constellations[i]))) unseen.Add(Constellations[i]);
            string c = unseen.Count > 0 ? unseen.RandomElement() : Constellations[Rand.Range(0, Constellations.Length)];
            bool fresh = log != null && !log.skySeen.Contains(Name(c));
            if (fresh) log.skySeen.Add(Name(c));
            if (fresh) PitThoughts.Give(p, "OS_PitThought_NeverSky");
            MoteMaker.ThrowText(p.DrawPos, map, "*" + Name(c) + "*", 4f);
            int seen = log != null ? log.skySeen.Count : 0;
            Messages.Message(p.LabelShort + " has stood by the star projector in the drowned planetarium and looked up, and on the dome, among stars nobody knows, there was a constellation: " + Name(c) + ", " + Meaning(c) + "." + (fresh ? " The colony has seen " + seen + " of the " + Constellations.Length + " constellations of the sky that never was." : " The colony has seen it before."), new LookTargets(p), fresh ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
