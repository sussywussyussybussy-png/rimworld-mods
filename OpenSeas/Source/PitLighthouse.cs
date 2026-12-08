// THE DROWNED LIGHTHOUSE (round 730), a stratum below the unbottom. A lighthouse drowned whole on its rock, red and
// white bands gone pink and grey, and upside down: its door is at the top, and inside, the spiral stairs
// (OS_PitFeature_SpiralStair) go down, not up, round and round into the dark, and at the bottom the great lamp is
// still lit, still turning. By day lens jellies drift in the stairwells, foghorn cods low, and stair eels wind down
// the steps; at night wick octopuses go round lighting the lamps, beam rays glide over the rocks, and the wrecker
// angler swings its false light and hunts. Very rarely the lightkeeper comes up the stair at dusk, an enormous old
// grouper.
//  - DOWN TO THE LAMP (round 730). A diver who stands on a spiral stair (within Reach) DownLooks looks goes down to
//    the lamp, once a dive each (sawLamp): "went down to the lamp" (+4). The first time in a dive (lampDazzled), the
//    beam goes round the whole layer: every wild hunter on it is dazzled (stunned, Dazzle ticks) and turns off
//    whoever it was after, and the message says so.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitLighthouse
    {
        public const string Key = "Lighthouse", StairDef = "OS_PitFeature_SpiralStair", KeeperDef = "Fish_Pit_Lightkeeper";
        public const float Reach = 1.5f;
        public const int DownLooks = 2, Dazzle = 900;

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(StairDef);
            if (def == null) return;
            List<Thing> stairs = map.listerThings.ThingsOfDef(def);
            if (stairs.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.sawLamp.Contains(p.thingIDNumber)) continue;
                Thing stair = Near(stairs, p.Position, Reach);
                if (stair == null) { mem.stairDown.Remove(p.thingIDNumber); continue; }
                int n;
                mem.stairDown.TryGetValue(p.thingIDNumber, out n);
                mem.stairDown[p.thingIDNumber] = ++n;
                if (n < DownLooks) { MoteMaker.ThrowText(stair.DrawPos, map, "*down, and round*", 2f); continue; }
                mem.stairDown.Remove(p.thingIDNumber);
                mem.sawLamp.Add(p.thingIDNumber);
                PitThoughts.Give(p, "OS_PitThought_Lamp");
                MoteMaker.ThrowText(stair.DrawPos, map, "*the lamp*", 4f);
                int dazzled = 0;
                if (!mem.lampDazzled)
                {
                    mem.lampDazzled = true;
                    dazzled = Beam(map);
                }
                Messages.Message(p.LabelShort + " has gone down a spiral stair in the drowned lighthouse, round and round, down, not up, to the bottom, and there is the lamp: lit, behind its great ringed glass, turning, slowly." + (dazzled > 0 ? " Its beam went out over the whole layer and round, and everything that hunts out there stopped dead in it, dazzled (" + dazzled + ")." : mem.lampDazzled ? " Its beam goes over them and away." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }

        // The beam goes round: every wild hunter on the layer is dazzled, and drops whoever it was after.
        static int Beam(Map map)
        {
            bool night = PitBiomes.NightNow();
            int n = 0;
            var all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Faction != null || f.Fish == null) continue;
                if (PitCreatures.Sight(f.Fish.defName, night) <= 0f && !f.InMentalState) continue;
                if (f.mindState != null && f.mindState.mentalStateHandler != null && f.InMentalState) f.mindState.mentalStateHandler.CurState.RecoverFromState();
                f.stances.stunner.StunFor(Dazzle, null, false, false, false);
                MoteMaker.ThrowText(f.DrawPos, map, "*dazzled*", 3f);
                n++;
            }
            return n;
        }
    }
}
