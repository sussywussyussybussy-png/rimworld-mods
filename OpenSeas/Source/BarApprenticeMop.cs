// THE APPRENTICE'S BUCKET (cloud bar round, 13 Dec; backlog 22). With the mop and bucket (OS_MopBucket) by an open
// bar, an apprentice with nothing better to do picks up the mop by themselves: when they are the colony's, awake,
// fit, not drafted, not standing in for the host, within twenty cells of the bar and only wandering or waiting
// about, they walk to a spot in the ring and mop round it for about fifteen seconds (OS_ApprenticeMop,
// JobDriver_ApprenticeMop).
//  - Each quarter of that, every diner sat at the bar who is awake talks to them over their shoulder: the apprentice
//    learns a little Social (40 experience for each diner, at most three diners). Now and then a diner says something
//    ("Missed a bit."), floating over the diner.
//  - When they finish, the filth within two cells of the spot is gone (up to three pieces).
//  - Not more than once every two hours for each bar; never when the apprentice is hungry or tired (under a quarter).
// The bar's inspect line for the mop and bucket says so. Called from the bar's Mop (SushiBar.cs, ErrorOnce 81241089).
// ErrorOnce 81241088 to 81241089. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class ApprenticeMop
    {
        public const string JobName = "OS_ApprenticeMop";
        public const int Every = 5000, Duration = 900, Talk = 225;
        public const float Near = 20f, SocialPerDiner = 40f;
        public const int MostDiners = 3, MostFilth = 3;
        static readonly Dictionary<int, int> nextTry = new Dictionary<int, int>();
        static readonly string[] lines = { "Missed a bit.", "You're new, aren't you?", "Mind my feet!", "Put your back into it.",
            "My mother mopped like that.", "Is the fish any good tonight?", "Don't let the host see you idle.", "Cheers." };

        static bool Idle(Pawn p)
        {
            if (p.CurJobDef == null) return true;
            return p.CurJobDef == JobDefOf.Wait_Wander || p.CurJobDef == JobDefOf.GotoWander || p.CurJobDef == JobDefOf.Wait
                || p.CurJobDef == JobDefOf.Wait_MaintainPosture;
        }

        static bool Fit(Pawn p)
        {
            if (p == null || !p.Spawned || p.Dead || p.Downed || p.Drafted || p.InMentalState || p.Faction != Faction.OfPlayer) return false;
            if (!RestUtility.Awake(p) || p.needs == null) return false;
            if (p.needs.food != null && p.needs.food.CurLevelPercentage < 0.25f) return false;
            if (p.needs.rest != null && p.needs.rest.CurLevelPercentage < 0.25f) return false;
            return !p.WorkTagIsDisabled(WorkTags.Cleaning);
        }

        // called from the bar's Mop, every time the bar ticks it
        public static void Try(Building_SushiBar bar, int now)
        {
            if (bar == null || !bar.Spawned || !bar.open || bar.covering) return;
            Pawn a = bar.apprentice;
            if (a == null || a.Map != bar.Map || !Fit(a) || !Idle(a) || !a.Position.InHorDistOf(bar.Position, Near)) return;
            int at;
            if (nextTry.TryGetValue(bar.thingIDNumber, out at) && now < at) return;
            if (!BarProgress.MopBucketNear(bar)) return;
            JobDef def = DefDatabase<JobDef>.GetNamedSilentFail(JobName);
            if (def == null) return;
            IntVec3 spot = IntVec3.Invalid;
            for (int i = 0; i < 20 && !spot.IsValid; i++)
            {
                IntVec3 c = bar.Position + GenRadial.RadialPattern[Rand.Range(9, GenRadial.NumCellsInRadius(Building_SushiBar.StockRadius))];
                if (c.InBounds(bar.Map) && c.Standable(bar.Map) && c.GetFirstPawn(bar.Map) == null && a.CanReach(c, PathEndMode.OnCell, Danger.None)
                    && a.CanReserve(c)) spot = c;
            }
            nextTry[bar.thingIDNumber] = now + (spot.IsValid ? Every : 600);
            if (!spot.IsValid) return;
            Job job = JobMaker.MakeJob(def, spot, bar);
            a.jobs.StartJob(job, JobCondition.InterruptForced, null, true);
        }

        // a quarter of the mopping: the diners talk to the apprentice
        public static void Chat(Pawn a, Building_SushiBar bar)
        {
            if (a == null || bar == null || a.skills == null) return;
            int diners = 0;
            Pawn talker = null;
            for (int i = 0; i < bar.seats.Count && diners < MostDiners; i++)
            {
                Pawn d = bar.seats[i];
                if (d == null || d == a || !d.Spawned || d.Map != a.Map || !RestUtility.Awake(d) || !d.RaceProps.Humanlike) continue;
                diners++;
                if (talker == null || Rand.Chance(0.5f)) talker = d;
            }
            if (diners == 0) return;
            a.skills.Learn(SkillDefOf.Social, SocialPerDiner * diners);
            if (talker != null && Rand.Chance(0.35f)) MoteMaker.ThrowText(talker.DrawPos, talker.Map, lines.RandomElement(), new Color(0.85f, 0.9f, 1f), 3.5f);
        }

        // the end of it: the filth round the spot is gone
        public static void Done(Pawn a, IntVec3 spot)
        {
            if (a == null || a.Map == null) return;
            int gone = 0;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(spot, 2.1f, true))
            {
                if (!c.InBounds(a.Map)) continue;
                List<Thing> here = c.GetThingList(a.Map);
                for (int i = here.Count - 1; i >= 0 && gone < MostFilth; i--)
                {
                    Thing t = here[i];
                    if (t == null || t.def.category != ThingCategory.Filth) continue;
                    t.Destroy(DestroyMode.Vanish);
                    gone++;
                }
                if (gone >= MostFilth) break;
            }
        }
    }

    public class JobDriver_ApprenticeMop : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.B);
            this.FailOn(delegate
            {
                Building_SushiBar b = job.targetB.Thing as Building_SushiBar;
                return b == null || !b.open || b.covering;
            });
            yield return Toils_Goto.GotoCell(TargetIndex.A, PathEndMode.OnCell);
            Toil mop = ToilMaker.MakeToil("OS_ApprenticeMop");
            mop.tickAction = delegate
            {
                try
                {
                    if (pawn.IsHashIntervalTick(40)) pawn.rotationTracker.FaceCell(job.targetA.Cell + GenAdj.CardinalDirections[Rand.Range(0, 4)]);
                    if (pawn.IsHashIntervalTick(ApprenticeMop.Talk)) ApprenticeMop.Chat(pawn, job.targetB.Thing as Building_SushiBar);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the apprentice mopping: " + e, 81241088); }
            };
            mop.defaultCompleteMode = ToilCompleteMode.Delay;
            mop.defaultDuration = ApprenticeMop.Duration;
            mop.handlingFacing = true;
            mop.WithProgressBarToilDelay(TargetIndex.A);
            yield return mop;
            Toil done = ToilMaker.MakeToil("OS_ApprenticeMopped");
            done.initAction = delegate
            {
                try { ApprenticeMop.Done(pawn, job.targetA.Cell); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the apprentice mopping: " + e, 81241088); }
            };
            done.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return done;
        }
    }
}
