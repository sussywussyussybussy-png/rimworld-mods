// THE UPTURNED AQUARIUM (round 623), a stratum below the unbottom. Here the fish keep the tanks: long glass walls,
// and behind the glass dry rooms of air with chairs and lamps and a painted town on the back wall, all empty, labelled
// in no language. Crowds of fish drift along the glass looking in. Every 250 ticks on a cesspit layer, from PitHunt:
//  - VISITING HOURS. By day, the layer's fish that do not hunt come to look at the divers, a few at a time: they swim
//    up and hover close (a Goto). A diver with a crowd round them is on show, and does not much like it (-1).
//  - THE DRY TANKS. A diver standing against one of the tanks (within a step) breathes the air through a crack in the
//    glass: their breath comes back a little every few seconds (CesspitBody.Gulp), as if somebody meant them to.
//  - FEEDING TIME. Once a day at noon, something far above shakes a tin, and flakes come drifting down over one of the
//    divers (OS_PitFlakes, edible, plain). A message says so.
// What it remembers is kept with the layer (PitMapMemory.fedDay). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitAquarium
    {
        public const string Key = "Aquarium", Tank = "OS_PitFeature_DryTank", Flakes = "OS_PitFlakes";
        public const float Look = 12f, Air = 0.04f;
        public const int Crowd = 3;

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            bool night = PitBiomes.NightNow();
            if (!night) Visit(map, ours);
            ThingDef tankDef = DefDatabase<ThingDef>.GetNamedSilentFail(Tank);
            if (tankDef != null)
            {
                List<Thing> tanks = map.listerThings.ThingsOfDef(tankDef);
                for (int j = 0; j < ours.Count; j++)
                    for (int i = 0; i < tanks.Count; i++)
                        if (tanks[i].Position.InHorDistOf(ours[j].Position, 1.9f))
                        {
                            if (CesspitBody.Gulp(ours[j], Air) && !mem.toldTank)
                            {
                                mem.toldTank = true;
                                Messages.Message(ours[j].LabelShort + " has found a crack in one of the dry tanks' glass, and air coming through it, fresh. Standing against a tank, a diver can breathe.", new LookTargets(ours[j]), MessageTypeDefOf.PositiveEvent, false);
                            }
                            break;
                        }
            }
            int hour = GenLocalDate.HourOfDay(PitBiomes.Clock() ?? map);
            if (hour == 12 && mem.fedDay != GenDate.DaysPassed)
            {
                mem.fedDay = GenDate.DaysPassed;
                ThingDef fd = DefDatabase<ThingDef>.GetNamedSilentFail(Flakes);
                Pawn p = ours.RandomElement();
                if (fd != null)
                {
                    Thing t = ThingMaker.MakeThing(fd);
                    t.stackCount = Rand.RangeInclusive(8, 14);
                    if (GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near))
                        Messages.Message("Feeding time in the upturned aquarium. Somewhere far above, something shakes a tin, and flakes come drifting down through the water over " + p.LabelShort + ". Every fish in the place comes to look.", new LookTargets(t), MessageTypeDefOf.NeutralEvent, false);
                }
            }
        }

        static void Visit(Map map, IReadOnlyList<Pawn> ours)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn diver = ours[j];
                if (diver.Downed || !Rand.Chance(0.33f)) continue;
                int near = 0, sent = 0;
                for (int i = 0; i < all.Count && sent < 2; i++)
                {
                    FishPawn f = all[i] as FishPawn;
                    if (f == null || !f.Spawned || f.Dead || f.Downed || f.Faction != null || f.InMentalState || f.Fish == null) continue;
                    if (PitCreatures.Sight(f.Fish.defName, false) > 0f) continue;          // the hunters do not come to look
                    if (!f.Position.InHorDistOf(diver.Position, Look)) continue;
                    if (f.Position.InHorDistOf(diver.Position, 3f)) { near++; continue; }
                    if (f.CurJob != null && f.CurJob.def == JobDefOf.Goto) continue;
                    IntVec3 to;
                    if (!CellFinder.TryFindRandomReachableNearbyCell(diver.Position, map, 2, TraverseParms.For(f), c => c.Standable(map) && c != diver.Position, null, out to)) continue;
                    Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
                    job.locomotionUrgency = LocomotionUrgency.Walk;
                    f.jobs.StartJob(job, JobCondition.InterruptForced);
                    sent++;
                }
                if (near >= Crowd) PitThoughts.Give(diver, "OS_PitThought_OnShow");
            }
        }
    }
}
