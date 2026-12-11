// THE STING WASH (round 1264). Vinegar for jelly stings: a corked bottle of berry vinegar, made at a stove
// (OS_PitStingWash, OS_MakePitStingWash: six berries to two bottles). A colonist with a jelly sting (OS_PitSting) has
// "Wash the sting" while a bottle lies unforbidden on their map: the best free doctor fetches one, goes to them and
// pours it over the sting (JobDriver_PitStingWash), which halves the sting. A doctor stung themselves washes their own.
// From CesspitDive's colonist buttons. ErrorOnce 81224487. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitStingWash
    {
        public const string Wash = "OS_PitStingWash", Sting = "OS_PitSting", JobName = "OS_PitWashSting";

        static Hediff StingOn(Pawn p)
        {
            HediffDef d = DefDatabase<HediffDef>.GetNamedSilentFail(Sting);
            return d == null || p.health == null ? null : p.health.hediffSet.GetFirstHediffOfDef(d);
        }

        static Thing Bottle(Pawn doctor)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(Wash);
            if (d == null) return null;
            return GenClosest.ClosestThingReachable(doctor.Position, doctor.Map, ThingRequest.ForDef(d), PathEndMode.ClosestTouch, TraverseParms.For(doctor), 9999f,
                delegate(Thing t) { return !t.IsForbidden(doctor) && doctor.CanReserve(t); });
        }

        static Pawn Doctor(Pawn patient)
        {
            Pawn best = null; float skill = -1f;
            foreach (Pawn p in patient.Map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.Drafted || p.InMentalState || p.WorkTypeIsDisabled(WorkTypeDefOf.Doctor)) continue;
                if (p != patient && !p.CanReach(patient, PathEndMode.Touch, Danger.Deadly)) continue;
                if (Bottle(p) == null) continue;
                float s = p.skills == null ? 0f : p.skills.GetSkill(SkillDefOf.Medicine).Level;
                if (s > skill) { skill = s; best = p; }
            }
            return best;
        }

        public static Command Button(Pawn p)
        {
            if (p == null || !p.Spawned || p.Faction != Faction.OfPlayer || p.RaceProps == null || !p.RaceProps.Humanlike) return null;
            Hediff h = StingOn(p);
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(Wash);
            if (h == null || d == null || p.Map.listerThings.ThingsOfDef(d).Count == 0) return null;
            var c = new Command_Action
            {
                defaultLabel = "Wash the sting",
                defaultDesc = "Have the best free doctor fetch a sting wash and pour it over " + p.LabelShort + "'s jelly sting. Vinegar takes half the burn out of it.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitStingWash", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    try
                    {
                        Pawn doc = Doctor(p);
                        if (doc == null) { Messages.Message("Nobody free can reach a sting wash and " + p.LabelShort + ".", p, MessageTypeDefOf.RejectInput, false); return; }
                        JobDef jd = DefDatabase<JobDef>.GetNamedSilentFail(JobName);
                        if (jd == null) return;
                        Job j = JobMaker.MakeJob(jd, Bottle(doc), p);
                        j.count = 1;
                        doc.jobs.TryTakeOrderedJob(j, JobTag.Misc);
                    }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] washing a sting: " + e, 81224487); }
                }
            };
            return c;
        }

        public static void Done(Pawn doctor, Pawn patient, Thing bottle)
        {
            Hediff h = StingOn(patient);
            if (h == null) return;
            h.Severity *= 0.5f;
            if (bottle != null && !bottle.Destroyed)
            {
                if (bottle.stackCount > 1) bottle.SplitOff(1).Destroy(DestroyMode.Vanish);
                else bottle.Destroy(DestroyMode.Vanish);
            }
            MoteMaker.ThrowText(patient.DrawPos, patient.Map, "*hiss*", new Color(0.95f, 0.85f, 0.6f), 2.5f);
            if (doctor.skills != null) doctor.skills.Learn(SkillDefOf.Medicine, 60f);
        }
    }

    public class JobDriver_PitStingWash : JobDriver
    {
        public const int Work = 240;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, 1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDestroyedNullOrForbidden(TargetIndex.A);
            this.FailOnDespawnedOrNull(TargetIndex.B);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.ClosestTouch);
            yield return Toils_Haul.StartCarryThing(TargetIndex.A, false, false, false);
            yield return Toils_Goto.GotoThing(TargetIndex.B, PathEndMode.Touch);
            Toil work = ToilMaker.MakeToil("WashSting");
            work.defaultCompleteMode = ToilCompleteMode.Delay;
            work.defaultDuration = Work;
            work.tickAction = delegate { if (job.targetB.Thing != pawn) pawn.rotationTracker.FaceTarget(job.targetB); };
            work.handlingFacing = true;
            work.WithProgressBarToilDelay(TargetIndex.B);
            work.AddFinishAction(delegate
            {
                if (work.actor == null || ticksLeftThisToil > 0) return;
                try { PitStingWash.Done(pawn, job.targetB.Thing as Pawn, pawn.carryTracker.CarriedThing); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] washing a sting: " + e, 81224487); }
            });
            yield return work;
        }
    }
}
