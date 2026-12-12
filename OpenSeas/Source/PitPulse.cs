// THE PULSE FLEAS LEAP ON THE BEAT (round 1139). On the beating heart the floor swells every 150 ticks (PitStir draws
// it, the first pulse at now % 150 == 13). On that same tick, from PitHunt.MapComponentTick: every pulse flea on the
// layer that is not fleeing leaps at once, one or two cells to a free spot (a puff of dust where it lands), and then
// sits quite still until the next beat (a wait as long as the gap). Fleeing ones (Alarm, PitWays) are left to run,
// beat or no beat. ErrorOnce 81224395. Not tested in the game. C# 5.
// THE BEAT CARRIES THE REST (round 1651). Their descriptions said so and nothing did it. On the same beat the water
// pennies (Fish_Pit_Corpuscle) go tumbling two or three cells on round the layer, all of them the same way round its
// middle, so by day the floor runs with red rivers (a Goto at a jog; not the fleeing, the frenzied or any clamped
// down flat after a blow, PitWays.ShellTicks). The bleeding-heart doves (Fish_Pit_HeartJelly) coo in time with it at
// night: now and then "coo" over one, and an awake diver within six cells of it, in sight, gets "doves cooing on the
// beat" (OS_PitThought_HeartDoves, +2 for a quarter day), a softer note against "the floor beats".
// ErrorOnce 81238030 (pennies), 81238031 (doves).
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitPulse
    {
        public const string Place = "Heart", Flea = "Fish_Pit_PulseCrab", Penny = "Fish_Pit_Corpuscle", Dove = "Fish_Pit_HeartJelly";
        public const int Beat = 150, Phase = 13;
        public const float CooChance = 0.25f, CooRange = 6f;

        public static void OnBeat(Map map)
        {
            if (map == null) return;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            var fleas = new List<FishPawn>();
            var pennies = new List<FishPawn>();
            var doves = new List<FishPawn>();
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null) continue;
                string n = f.Fish.defName;
                if (n == Flea) fleas.Add(f);
                else if (n == Penny) pennies.Add(f);
                else if (n == Dove) doves.Add(f);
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
            if (pennies.Count > 0)
            {
                try { Tumble(map, pennies); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the water pennies' river: " + e, 81238030); }
            }
            if (doves.Count > 0)
            {
                try { Coo(map, doves); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the doves on the beat: " + e, 81238031); }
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

        // all the same way round the middle of the layer (clockwise, seen from above), keeping their distance from it
        static void Tumble(Map map, List<FishPawn> pennies)
        {
            Vector3 mid = map.Center.ToVector3Shifted();
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < pennies.Count; i++)
            {
                FishPawn f = pennies[i];
                if (f.jobs == null || f.CurJobDef == JobDefOf.Flee || f.InMentalState) continue;
                if (f.mindState != null && now - f.mindState.lastHarmTick < PitWays.ShellTicks) continue;    // clamped flat
                Vector3 v = f.Position.ToVector3Shifted() - mid;
                v.y = 0f;
                float r = v.magnitude;
                if (r < 3f) continue;                                  // the very middle is still water
                float turn = -Rand.Range(2f, 3.2f) / r;               // radians: two or three cells along the circle
                float cos = Mathf.Cos(turn), sin = Mathf.Sin(turn);
                Vector3 w = new Vector3(v.x * cos - v.z * sin, 0f, v.x * sin + v.z * cos);
                IntVec3 to = (mid + w).ToIntVec3();
                if (to == f.Position || !to.InBounds(map) || !to.Standable(map)) continue;
                if (!f.CanReach(to, PathEndMode.OnCell, Danger.Deadly)) continue;
                Job roll = JobMaker.MakeJob(JobDefOf.Goto, to);
                roll.locomotionUrgency = LocomotionUrgency.Jog;
                roll.expiryInterval = Beat - 10;
                f.jobs.StartJob(roll, JobCondition.InterruptForced);
                if (Rand.Chance(0.15f)) FleckMaker.ThrowDustPuff(f.Position, map, 0.4f);
            }
        }

        static void Coo(Map map, List<FishPawn> doves)
        {
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < doves.Count; i++)
            {
                FishPawn f = doves[i];
                if (!f.Awake() || f.CurJobDef == JobDefOf.Flee || f.InMentalState || !Rand.Chance(CooChance)) continue;
                MoteMaker.ThrowText(f.DrawPos, map, "coo", new Color(0.82f, 0.82f, 0.95f), 2f);
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn p = ours[j];
                    if (p.Dead || !p.Awake() || !p.Position.InHorDistOf(f.Position, CooRange)) continue;
                    if (!GenSight.LineOfSight(f.Position, p.Position, map)) continue;
                    PitThoughts.Give(p, "OS_PitThought_HeartDoves");
                }
            }
        }
    }
}
