// THE DROWNED OBSERVATORY (round 670), a stratum below the unbottom. A great round hall under a dome that opens on
// nothing, brass telescopes everywhere (OS_PitFeature_Telescope), all pointing down at the floor: dark slate set with
// points of light in patterns, a night sky seen from above. By day lensfish look through the lenses, orrery crabs walk
// with planets in their shells and a chart ray lies spotted like a star map; at night comet eels cross, moon snails
// wax and wane, and the eclipse shark hunts (the night roster). Every 250 ticks on a cesspit layer, from PitHunt:
//  - CHARTING. At night (the lights in the floor are brighter then), a diver with their eye to a telescope (within a
//    step and a half of one) four looks running (PitMapMemory.gazing) charts a constellation in the floor: one the
//    colony has not charted before, from twelve (PitLog.charted), named in a message ("the Kettle, 3 of 12"); a good
//    deal of Intellectual learned, and "charted a constellation in the floor" (+3 for two days). Once a dive for each
//    diver (charting). With all twelve charted, they find only old friends: the learning, and no new name. Stepping away
//    loses the count. By day the floor is too faint: the first time, a message says to come back at night.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitStars
    {
        public const string Key = "Stars", ScopeDef = "OS_PitFeature_Telescope";
        public const float Reach = 1.9f;
        public const int Looks = 4;
        public static readonly string[] Constellations = { "the Kettle", "the Little Diver", "the Eel and Ladder", "the Drowned Cook", "the Lantern", "the Two Anchors",
            "the Sleeping Whale", "the Open Hand", "the Crab's Crown", "the Lost Glove", "the Bell", "the Ladle" };

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ScopeDef);
            if (def == null) return;
            List<Thing> scopes = map.listerThings.ThingsOfDef(def);
            if (scopes.Count == 0) return;
            bool night = PitBiomes.NightNow();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.charting.Contains(p.thingIDNumber)) continue;
                Thing scope = null;
                for (int i = 0; i < scopes.Count; i++) if (scopes[i].Position.InHorDistOf(p.Position, Reach)) { scope = scopes[i]; break; }
                if (scope == null) { mem.gazing.Remove(p.thingIDNumber); continue; }
                if (!night)
                {
                    if (!mem.toldStars)
                    {
                        mem.toldStars = true;
                        Messages.Message(p.LabelShort + " has put their eye to one of the drowned observatory's telescopes, all of which point down at the floor. There are lights down there, in patterns, but by day they are too faint to make anything of. At night they would be brighter.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                int n;
                mem.gazing.TryGetValue(p.thingIDNumber, out n);
                mem.gazing[p.thingIDNumber] = ++n;
                if (n < Looks) { MoteMaker.ThrowText(p.DrawPos, map, "*looks down*", 2f); continue; }
                mem.gazing.Remove(p.thingIDNumber);
                mem.charting.Add(p.thingIDNumber);
                Chart(p, scope, map);
            }
        }

        static void Chart(Pawn p, Thing scope, Map map)
        {
            if (p.skills != null) p.skills.Learn(SkillDefOf.Intellectual, 2000f, true);
            PitLog log = PitLog.Get;
            var left = new List<string>();
            for (int i = 0; i < Constellations.Length; i++) if (log == null || !log.charted.Contains(Constellations[i])) left.Add(Constellations[i]);
            if (left.Count == 0)
            {
                MoteMaker.ThrowText(p.DrawPos, map, "*old friends*", 3f);
                Messages.Message(p.LabelShort + " has spent a while at a telescope in the drowned observatory, looking down at the lights in the floor, and found only old friends there: every one of the twelve is charted.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            string name = left[Rand.Range(0, left.Count)];
            if (log != null) log.charted.Add(name);
            PitThoughts.Give(p, "OS_PitThought_Charted");
            MoteMaker.ThrowText(p.DrawPos, map, "*" + name + "*", 4f);
            Messages.Message(p.LabelShort + " has kept their eye to a telescope in the drowned observatory long enough to see a shape in the lights of the floor, and has charted it: " + name + " (" + (log != null ? log.charted.Count : 1) + " of " + Constellations.Length + ").", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
