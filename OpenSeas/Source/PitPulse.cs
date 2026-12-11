// THE PULSE FLEAS LEAP ON THE BEAT (round 1139). On the beating heart the floor swells every 150 ticks (PitStir draws
// it, the first pulse at now % 150 == 13). On that same tick, from PitHunt.MapComponentTick: every pulse flea on the
// layer that is not fleeing leaps at once, one or two cells to a free spot (a puff of dust where it lands), and then
// sits quite still until the next beat (a wait as long as the gap). Fleeing ones (Alarm, PitWays) are left to run,
// beat or no beat. ErrorOnce 81224395. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitPulse
    {
        public const string Place = "Heart", Flea = "Fish_Pit_PulseCrab";
        public const int Beat = 150, Phase = 13;

        public static void OnBeat(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            var fleas = new List<FishPawn>();
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Spawned && f.Fish != null && f.Fish.defName == Flea) fleas.Add(f);
            }
            for (int i = 0; i < fleas.Count; i++)
            {
                FishPawn f = fleas[i];
                if (f.jobs == null || f.CurJobDef == JobDefOf.Flee || f.InMentalState) continue;
                IntVec3 to = Landing(f);
                if (to.IsValid)
                {
                    f.Position = to;
                    f.Notify_Teleported(true, true);
                    FleckMaker.ThrowDustPuff(to, map, 0.6f);
                }
                Job hold = JobMaker.MakeJob(JobDefOf.Wait);
                hold.expiryInterval = Beat - 5;
                f.jobs.StartJob(hold, JobCondition.InterruptForced);
            }
        }

        static IntVec3 Landing(Pawn f)
        {
            Map map = f.Map;
            for (int k = 0; k < 8; k++)
            {
                IntVec3 c = f.Position + GenRadial.RadialPattern[Rand.Range(1, GenRadial.NumCellsInRadius(2.2f))];
                if (c.InBounds(map) && c.Standable(map) && c.GetFirstPawn(map) == null) return c;
            }
            return IntVec3.Invalid;
        }
    }
}
