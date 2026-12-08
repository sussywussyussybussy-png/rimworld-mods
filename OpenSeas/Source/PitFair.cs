// THE DROWNED FAIRGROUND (round 700), a stratum below the unbottom. A fairground sunk whole with the lights still on:
// a carousel of painted horses on twisted brass poles (OS_PitFeature_Galloper) that is the whole floor, turning so
// slowly it hardly moves, stalls with striped canopies, a big wheel turning in the current, and a steam organ playing
// three notes over and over. By day candyfloss jellies drift in pink clouds, hoopla crabs walk about with their claws
// up, and dodgem rays bump into everything; at night ghost-train eels come out of the dark into a diver's face, mirror
// carp hang everywhere showing the divers themselves, and the barker shark (it hunts divers) circles the stalls. Very
// rarely, the calliope whale, whose breath plays the organ.
//  - THE CAROUSEL (round 700). A diver who stays by a carousel horse (within Reach) Looks looks running, by day, rides
//    it: joy (Ride), "rode the drowned carousel" (+4, stacking to three at half), one ride per horse a dive (ridden).
//    At night the horses go round on their own, empty, and nobody can get on (toldFair, once a dive).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitFair
    {
        public const string Key = "Fair", HorseDef = "OS_PitFeature_Galloper", WhaleDef = "Fish_Pit_CalliopeWhale";
        public const float Reach = 1.9f, Ride = 0.25f;
        public const int Looks = 3;

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(HorseDef);
            if (def == null) return;
            List<Thing> horses = map.listerThings.ThingsOfDef(def);
            if (horses.Count == 0) return;
            bool night = PitBiomes.NightNow();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Thing horse = null;
                for (int i = 0; i < horses.Count; i++)
                    if (horses[i].Position.InHorDistOf(p.Position, Reach) && !mem.ridden.Contains(horses[i].thingIDNumber)) { horse = horses[i]; break; }
                if (horse == null) { mem.riding.Remove(p.thingIDNumber); continue; }
                if (night)
                {
                    if (!mem.toldFair)
                    {
                        mem.toldFair = true;
                        Messages.Message(p.LabelShort + " has reached for a carousel horse in the drowned fairground, and it has moved away: at night the horses go round on their own, up and down, empty, faster than by day, to the organ's three notes. Nobody can get on. By day they could be ridden.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                int n;
                mem.riding.TryGetValue(p.thingIDNumber, out n);
                mem.riding[p.thingIDNumber] = ++n;
                if (n < Looks) { MoteMaker.ThrowText(horse.DrawPos, map, "*climbing on*", 2f); continue; }
                mem.riding.Remove(p.thingIDNumber);
                mem.ridden.Add(horse.thingIDNumber);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Math.Min(1f, p.needs.joy.CurLevel + Ride);
                PitThoughts.Give(p, "OS_PitThought_Carousel");
                MoteMaker.ThrowText(horse.DrawPos, map, "*round and round*", 3f);
                Messages.Message(p.LabelShort + " has climbed onto a painted horse in the drowned fairground and ridden it, round and up and down, holding the brass pole, to the steam organ's three notes.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }
    }
}
