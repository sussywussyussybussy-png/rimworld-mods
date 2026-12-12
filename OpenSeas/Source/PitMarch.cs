// THE SNOW CRAB MARCH (round 588). At night in the ice grotto, the snow crabs all set off the same way across the
// layer, toward one edge chosen for the night, and walk off it; by dawn they are gone (and the day's life comes in).
// A message the first time each night that a colonist is there to see it. Every 250 ticks on a cesspit layer, from
// PitHunt.
// HEARD AND WATCHED (round 1656). The message now comes the first time each night a colonist is on the layer while
// the crabs are marching (it only came if one was there the moment the night's edge was chosen). A diver within Hear
// cells of a marching crab hears the hundreds of legs on the ice (OS_Pit_CrabMarch, from
// Source/AudioGen/cloud/PitStirTricksAudio.py); one within Watch cells, awake and not drafted, stops to watch them go
// by: "watched the snow crabs march" (OS_PitThought_CrabMarch, +3 for half a day; not again while it lasts).
// The crabs leave a little rime behind them as they walk (PitStir). ErrorOnce 81238051.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitMarch
    {
        public const string Crab = "Fish_Pit_SnowCrab";
        public const float Gone = 3f;
        public const float Hear = 12f, Watch = 6f;          // round 1656
        public const string Sound = "OS_Pit_CrabMarch", Thought = "OS_PitThought_CrabMarch";

        // the edge the crabs are walking to tonight, and which night it was chosen for, are kept on the layer (PitMapMemory)

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != "Ice" || !PitBiomes.NightNow()) return;
            int tonight = (Find.TickManager.TicksGame + 60000 / 6) / 60000;     // nights, counted so one does not split at midnight
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            IntVec3 to = mem.marchTo;
            bool fresh = mem.marchNight != tonight || !to.IsValid;
            if (fresh)
            {
                if (!CellFinder.TryFindRandomEdgeCellWith(delegate(IntVec3 c) { return CesspitFish.Swims(c, map); }, map, 0f, out to)) return;
                mem.marchTo = to;
                mem.marchNight = tonight;
            }
            bool any = false;
            var marching = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Fish.defName != Crab || f.Faction != null || f.InMentalState) continue;
                any = true;
                if (f.Position.InHorDistOf(to, Gone)) { f.Destroy(DestroyMode.Vanish); continue; }
                marching.Add(f);
                if (f.CurJob != null && f.CurJob.def == JobDefOf.Goto && f.CurJob.targetA.Cell == to) continue;
                Job j = JobMaker.MakeJob(JobDefOf.Goto, to);
                j.locomotionUrgency = LocomotionUrgency.Walk;
                f.jobs.StartJob(j, JobCondition.InterruptForced);
            }
            if (any && mem.marchTold != tonight && map.mapPawns.FreeColonistsSpawnedCount > 0)
            {
                mem.marchTold = tonight;
                Messages.Message("The snow crabs are marching: every one of them, all the same way across the ice grotto, in the dark.", new TargetInfo(to, map), MessageTypeDefOf.NeutralEvent, false);
            }
            try { Watched(map, marching); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the snow crab march, heard: " + e, 81238051); }
        }

        // round 1656: heard close by, and watched
        static void Watched(Map map, List<Pawn> marching)
        {
            if (marching.Count == 0) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            Pawn loudest = null; float best = Hear * Hear;
            ThoughtDef watched = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn d = ours[j];
                if (d.Dead || d.Downed) continue;
                Pawn nearest = null; float nd = best;
                for (int i = 0; i < marching.Count; i++)
                {
                    float dd = (marching[i].Position - d.Position).LengthHorizontalSquared;
                    if (dd < nd) { nd = dd; nearest = marching[i]; }
                }
                if (nearest == null) continue;
                if (nd < best) { best = nd; loudest = nearest; }
                if (watched == null || nd > Watch * Watch || d.Drafted || !d.Awake() || d.needs == null || d.needs.mood == null) continue;
                if (d.needs.mood.thoughts.memories.GetFirstMemoryOfDef(watched) != null) continue;
                if (!GenSight.LineOfSight(d.Position, nearest.Position, map)) continue;
                PitThoughts.Give(d, Thought);
            }
            if (loudest == null || !Rand.Chance(0.5f)) return;
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(Sound);
            if (s != null) s.PlayOneShot(new TargetInfo(loudest.Position, map));
        }
    }
}
