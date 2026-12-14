// THE PATIENT'S BOWL (14 Dec, backlog 356). A bowl of the deep (OS_PitDeepBowl) kept within Reach of a sickbed is
// carried to a colonist lying in it who needs medical rest, by a free colonist who does doctoring, the way the fish
// stock is (Broth.cs, CARRIED BY HAND): they walk to the bowl, carry it to the bedside, stand a moment and hand it over
// (JobDriver_CarryDeepBowl; OS_CarryDeepBowl). Eaten in bed, it heals: for a day the patient's wounds heal faster
// (OS_PitPatientsBowl, injury healing x1.25), and they remember who brought it (OS_PitThought_PatientsBowl, +5, a day).
// If the bowl remembers three leviathans or more (the master stock counts: PitDeepBowl.Remembers), it is the bowl of
// the deep, and the patient has its warmth for the day as well (OS_PitDeepBowlWarmth). Once a day to each patient (not
// while the healing lasts). Nobody to carry it, no bowl: unlike the broth, the bowl does not walk by itself. The first
// time, a message. Looked at every 2500 ticks. ErrorOnce 81241305 (81241306 in the job). Not tested in the game.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class PitPatientsBowl : MapComponent
    {
        public const string HealDef = "OS_PitPatientsBowl", JobName = "OS_CarryDeepBowl", Thought = "OS_PitThought_PatientsBowl";
        public const float Reach = 16f;
        static bool told;

        public PitPatientsBowl(Map map) : base(map) { }

        public override void MapComponentTick()
        {
            if (Find.TickManager.TicksGame % 2500 != 977) return;
            try { Round(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the patient's bowl: " + e, 81241305); }
        }

        void Round()
        {
            ThingDef bowlDef = DefDatabase<ThingDef>.GetNamedSilentFail(PitDeepBowl.BowlDef);
            HediffDef heal = DefDatabase<HediffDef>.GetNamedSilentFail(HealDef);
            JobDef carry = DefDatabase<JobDef>.GetNamedSilentFail(JobName);
            if (bowlDef == null || heal == null || carry == null) return;
            List<Thing> bowls = map.listerThings.ThingsOfDef(bowlDef);
            if (bowls.Count == 0) return;
            List<Pawn> cols = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn p = cols[i];
                if (p == null || p.Dead || p.health == null || !p.InBed() || !HealthAIUtility.ShouldSeekMedicalRest(p)) continue;
                if (p.health.hediffSet.HasHediff(heal)) continue;
                bool coming = false;
                for (int k = 0; k < cols.Count && !coming; k++)
                    if (cols[k] != null && cols[k].CurJob != null && cols[k].CurJob.def == carry && cols[k].CurJob.targetB.Thing == p) coming = true;
                if (coming) continue;
                Thing bowl = null;
                for (int k = 0; k < bowls.Count && bowl == null; k++)
                {
                    Thing t = bowls[k];
                    if (t != null && t.Spawned && !t.IsForbidden(Faction.OfPlayer) && t.Position.InHorDistOf(p.Position, Reach)) bowl = t;
                }
                if (bowl == null) continue;
                Pawn best = null; float bestDist = 99999f;
                for (int k = 0; k < cols.Count; k++)
                {
                    Pawn c = cols[k];
                    if (c == null || c == p || c.Dead || c.Downed || c.Drafted || !c.Awake() || c.InMentalState || c.jobs == null) continue;
                    if (c.workSettings == null || !c.workSettings.WorkIsActive(WorkTypeDefOf.Doctor) || c.WorkTypeIsDisabled(WorkTypeDefOf.Doctor)) continue;
                    if (c.CurJob != null && (c.CurJob.playerForced || c.CurJob.def == carry || !c.jobs.IsCurrentJobPlayerInterruptible())) continue;
                    if (c.CurJob != null && c.CurJob.def.defName.StartsWith("Tend")) continue;      // do not pull a doctor off a patient
                    if (!c.CanReserveAndReach(bowl, PathEndMode.ClosestTouch, Danger.Some) || !c.CanReach(p, PathEndMode.Touch, Danger.Some)) continue;
                    float d = c.Position.DistanceToSquared(bowl.Position);
                    if (d < bestDist) { bestDist = d; best = c; }
                }
                if (best == null) continue;
                Job job = JobMaker.MakeJob(carry, bowl, p);
                job.count = 1;
                if (best.jobs.TryTakeOrderedJob(job, JobTag.Misc)) return;      // one a round
            }
        }

        // eaten in bed: the healing, the memory, and the warmth if it is the bowl of the deep
        public static void Eaten(Pawn patient, Pawn by, Thing bowl)
        {
            if (patient == null || patient.health == null) return;
            List<PitLeviathan> on = PitDeepBowl.Remembers(bowl, patient);
            HediffDef heal = DefDatabase<HediffDef>.GetNamedSilentFail(HealDef);
            if (heal != null && !patient.health.hediffSet.HasHediff(heal)) patient.health.AddHediff(heal);
            bool deep = on.Count >= PitDeepBowl.Needs;
            if (deep)
            {
                HediffDef w = DefDatabase<HediffDef>.GetNamedSilentFail(PitDeepBowl.WarmthDef);
                if (w != null)
                {
                    Hediff had = patient.health.hediffSet.GetFirstHediffOfDef(w);
                    if (had != null) patient.health.RemoveHediff(had);
                    patient.health.AddHediff(w);
                }
            }
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            if (t != null && patient.needs != null && patient.needs.mood != null) patient.needs.mood.thoughts.memories.TryGainMemory(t, by);
            if (by != null && by.skills != null) by.skills.Learn(SkillDefOf.Medicine, 80f, false, false);
            MoteMaker.ThrowText(patient.DrawPos, patient.Map, deep ? "The bowl of the deep, in bed" : "Leviathan stock, in bed", new Color(0.95f, 0.75f, 0.4f), 3.5f);
            if (!told)
            {
                told = true;
                Messages.Message((by == null ? "Someone" : by.LabelShort) + " carried a bowl of the pit bar's leviathan stock to " + patient.LabelShort + " in the sickbed and held it while they drank, " + (on.Count == 0 ? "a stock of bones nobody could name" : "the bones of " + PitLeviathanDishes.Names(on) + " in it") + (deep ? ": the bowl of the deep. The warmth went into them, and the ache out, and their wounds will close faster for it today." : ". Their wounds will close faster for it today."),
                    new LookTargets(patient), MessageTypeDefOf.PositiveEvent, false);
            }
        }
    }

    // fetch one bowl (A), carry it to the patient (B), hold it while they drink
    public class JobDriver_CarryDeepBowl : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, 1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDestroyedOrNull(TargetIndex.A);
            this.FailOnDespawnedOrNull(TargetIndex.B);
            this.FailOn(delegate { Pawn pt = job.targetB.Thing as Pawn; return pt == null || pt.Dead || !pt.InBed(); });
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.ClosestTouch);
            yield return Toils_Haul.StartCarryThing(TargetIndex.A);
            yield return Toils_Goto.GotoThing(TargetIndex.B, PathEndMode.Touch);
            Toil hold = ToilMaker.MakeToil("OS_HoldDeepBowl");
            hold.tickAction = delegate { pawn.rotationTracker.FaceTarget(job.targetB); };
            hold.defaultCompleteMode = ToilCompleteMode.Delay;
            hold.defaultDuration = 300;
            hold.handlingFacing = true;
            yield return hold;
            Toil give = ToilMaker.MakeToil("OS_GiveDeepBowl");
            give.initAction = delegate
            {
                Pawn patient = job.targetB.Thing as Pawn;
                Thing carried = pawn.carryTracker == null ? null : pawn.carryTracker.CarriedThing;
                if (patient == null || carried == null) return;
                try { PitPatientsBowl.Eaten(patient, pawn, carried); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the patient's bowl, eaten: " + e, 81241306); }
                if (!carried.Destroyed) carried.Destroy(DestroyMode.Vanish);
            };
            give.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return give;
        }
    }
}
