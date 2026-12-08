// THE SNOW CRAB MARCH (round 588). At night in the ice grotto, the snow crabs all set off the same way across the
// layer, toward one edge chosen for the night, and walk off it; by dawn they are gone (and the day's life comes in).
// A message the first time each night that a colonist is there to see it. Every 250 ticks on a cesspit layer, from
// PitHunt. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitMarch
    {
        public const string Crab = "Fish_Pit_SnowCrab";
        public const float Gone = 3f;

        // the edge each map's crabs are walking to tonight, and which night it was chosen for
        static readonly Dictionary<int, IntVec3> toward = new Dictionary<int, IntVec3>();
        static readonly Dictionary<int, int> night = new Dictionary<int, int>();

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != "Ice" || !PitBiomes.NightNow()) return;
            int tonight = (Find.TickManager.TicksGame + 60000 / 6) / 60000;     // nights, counted so one does not split at midnight
            IntVec3 to;
            int was;
            bool fresh = !night.TryGetValue(map.uniqueID, out was) || was != tonight || !toward.TryGetValue(map.uniqueID, out to);
            if (fresh)
            {
                if (!CellFinder.TryFindRandomEdgeCellWith(delegate(IntVec3 c) { return CesspitFish.Swims(c, map); }, map, 0f, out to)) return;
                toward[map.uniqueID] = to;
                night[map.uniqueID] = tonight;
            }
            to = toward[map.uniqueID];
            bool any = false;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Fish.defName != Crab || f.Faction != null || f.InMentalState) continue;
                any = true;
                if (f.Position.InHorDistOf(to, Gone)) { f.Destroy(DestroyMode.Vanish); continue; }
                if (f.CurJob != null && f.CurJob.def == JobDefOf.Goto && f.CurJob.targetA.Cell == to) continue;
                Job j = JobMaker.MakeJob(JobDefOf.Goto, to);
                j.locomotionUrgency = LocomotionUrgency.Walk;
                f.jobs.StartJob(j, JobCondition.InterruptForced);
            }
            if (fresh && any && map.mapPawns.FreeColonistsSpawnedCount > 0)
                Messages.Message("The snow crabs are marching: every one of them, all the same way across the ice grotto, in the dark.", new TargetInfo(to, map), MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
