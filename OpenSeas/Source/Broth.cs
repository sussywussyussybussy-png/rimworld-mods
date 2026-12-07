// BONE BROTH FOR THE SICK (BrothRounds; OS_WarmBroth, OS_WarmBrothThought; uses OS_FishStock). The kitchen's
// fish stock helps the hospital. A patient lying in a bed who needs medical rest (a colonist, a prisoner or a
// guest being looked after) and has not had broth lately is given a pot of fish stock, if one that is not
// forbidden lies within twelve cells of the bed: keep a few pots in the sickroom as medicine is kept. The pot
// is used up. For a day the patient has "warm broth": they gain immunity a little faster (eight parts in a
// hundred) and are in a better mood. It is looked at every two thousand ticks; nobody has to carry it, which
// is a simplification: the pot goes from the shelf to the patient by itself.
//
// STOCK FOR THE COLD (Cold, in the same round; OS_HotStock). A colonist who has come in with hypothermia (any
// stage that shows) and is under a roof, on their feet and awake, drinks a pot of fish stock if one that is
// not forbidden lies within six cells: keep a few by the door. The pot is used up. The chill eases at once
// (hypothermia falls by eight parts in a hundred) and for six hours they have "hot stock inside": they bear
// cold eight degrees better, which is what lets the rest of the chill go faster. Not again while that
// lasts. One colonist a round; nobody carries it.
//
// CARRIED BY HAND (Carrier, JobDriver_CarryBroth; OS_CarryBroth, OS_BroughtBroth). That simplification now
// holds only when nobody can carry it. If a colonist who does doctoring is free (awake, not drafted, not
// already on an urgent or ordered job, able to reach both pot and bed) they are sent: they walk to the pot,
// pick one up, carry it to the bedside, stand a moment and hand it over. The patient then has the warm broth
// as before, and thinks the better of whoever brought it (a social memory, ten days, up to three); the
// carrier learns a little Social. A patient already being brought broth is not sent a second. If the
// carrier is interrupted on the way the pot is dropped where they stand, and the round tries again later.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class BrothRounds : MapComponent
    {
        const float Reach = 12f;

        public BrothRounds(Map map) : base(map) { }

        public override void MapComponentTick()
        {
            if (Find.TickManager.TicksGame % 2000 != 311) return;
            try { Cold(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] stock for the cold: " + e, 81223733); }
            try { Round(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] broth for the sick: " + e, 81223547); }
        }

        // STOCK FOR THE COLD
        void Cold()
        {
            ThingDef stock = DefDatabase<ThingDef>.GetNamedSilentFail("OS_FishStock");
            HediffDef hot = DefDatabase<HediffDef>.GetNamedSilentFail("OS_HotStock");
            if (stock == null || hot == null) return;
            List<Thing> pots = map.listerThings.ThingsOfDef(stock);
            if (pots.Count == 0) return;
            List<Pawn> cols = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn p = cols[i];
                if (p == null || p.Dead || p.Downed || !p.Awake() || p.InMentalState || p.health == null) continue;
                Hediff chill = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
                if (chill == null || chill.Severity < 0.04f || p.health.hediffSet.HasHediff(hot)) continue;
                if (!p.Position.Roofed(map)) continue;
                Thing pot = null;
                for (int k = 0; k < pots.Count && pot == null; k++)
                {
                    Thing t = pots[k];
                    if (t != null && t.Spawned && !t.IsForbidden(p) && t.Position.InHorDistOf(p.Position, 6f)) pot = t;
                }
                if (pot == null) continue;
                Thing one = pot.stackCount > 1 ? pot.SplitOff(1) : pot;
                if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
                p.health.AddHediff(hot);
                chill.Severity = Mathf.Max(0f, chill.Severity - 0.08f);
                MoteMaker.ThrowText(p.DrawPos, map, "Hot stock", new Color(1f, 0.92f, 0.6f), 3.5f);
                Messages.Message(p.LabelShort + " came in chilled and drank a pot of hot stock by the door. The cold is going out of them.", new LookTargets(p), MessageTypeDefOf.SilentInput, false);
                return;
            }
        }

        // CARRIED BY HAND: send a free doctor with the pot. coming: one is already bringing this patient broth.
        bool Carry(Thing pot, Pawn patient, out bool coming)
        {
            coming = false;
            JobDef carry = DefDatabase<JobDef>.GetNamedSilentFail("OS_CarryBroth");
            if (carry == null) return false;
            List<Pawn> cols = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < cols.Count; i++)
                if (cols[i] != null && cols[i].CurJob != null && cols[i].CurJob.def == carry && cols[i].CurJob.targetB.Thing == patient) { coming = true; return false; }
            Pawn best = null; float bestDist = 99999f;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn c = cols[i];
                if (c == null || c == patient || c.Dead || c.Downed || c.Drafted || !c.Awake() || c.InMentalState || c.jobs == null) continue;
                if (c.workSettings == null || !c.workSettings.WorkIsActive(WorkTypeDefOf.Doctor) || c.WorkTypeIsDisabled(WorkTypeDefOf.Doctor)) continue;
                if (c.CurJob != null && (c.CurJob.playerForced || c.CurJob.def == carry || !c.jobs.IsCurrentJobPlayerInterruptible())) continue;
                if (c.CurJob != null && c.CurJob.def.defName.StartsWith("Tend")) continue;      // do not pull a doctor off a patient
                if (!c.CanReserveAndReach(pot, PathEndMode.ClosestTouch, Danger.Some) || !c.CanReach(patient, PathEndMode.Touch, Danger.Some)) continue;
                float d = c.Position.DistanceToSquared(pot.Position);
                if (d < bestDist) { bestDist = d; best = c; }
            }
            if (best == null) return false;
            Job job = JobMaker.MakeJob(carry, pot, patient);
            job.count = 1;
            return best.jobs.TryTakeOrderedJob(job, JobTag.Misc);
        }

        void Round()
        {
            ThingDef stock = DefDatabase<ThingDef>.GetNamedSilentFail("OS_FishStock");
            HediffDef warm = DefDatabase<HediffDef>.GetNamedSilentFail("OS_WarmBroth");
            if (stock == null || warm == null) return;
            List<Thing> pots = map.listerThings.ThingsOfDef(stock);
            if (pots.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || !p.RaceProps.Humanlike || p.health == null || !p.InBed()) continue;
                if (p.Faction != Faction.OfPlayer && p.HostFaction != Faction.OfPlayer) continue;
                if (!HealthAIUtility.ShouldSeekMedicalRest(p) || p.health.hediffSet.HasHediff(warm)) continue;
                Thing pot = null;
                for (int k = 0; k < pots.Count && pot == null; k++)
                {
                    Thing t = pots[k];
                    if (t != null && t.Spawned && !t.IsForbidden(Faction.OfPlayer) && t.Position.InHorDistOf(p.Position, Reach)) pot = t;
                }
                if (pot == null) continue;
                // CARRIED BY HAND
                bool sent = false, coming = false;
                try { sent = Carry(pot, p, out coming); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] broth carried by hand: " + e, 81223732); }
                if (coming) continue;       // somebody is already on the way to this one
                if (sent) return;
                Thing one = pot.stackCount > 1 ? pot.SplitOff(1) : pot;
                if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
                p.health.AddHediff(warm);
                MoteMaker.ThrowText(p.DrawPos, map, "Warm broth", new Color(1f, 0.92f, 0.6f), 3.5f);
                return;                 // one patient a round; the list of pots has changed
            }
        }
    }

    // CARRIED BY HAND: fetch one pot of fish stock (A), carry it to the patient (B), hand it over.
    public class JobDriver_CarryBroth : JobDriver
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
            Toil hand = ToilMaker.MakeToil("OS_HandBroth");
            hand.tickAction = delegate { pawn.rotationTracker.FaceTarget(job.targetB); };
            hand.defaultCompleteMode = ToilCompleteMode.Delay;
            hand.defaultDuration = 120;
            hand.handlingFacing = true;
            yield return hand;
            Toil give = ToilMaker.MakeToil("OS_GiveBroth");
            give.initAction = delegate
            {
                Pawn patient = job.targetB.Thing as Pawn;
                Thing carried = pawn.carryTracker == null ? null : pawn.carryTracker.CarriedThing;
                if (patient == null || carried == null) return;
                carried.Destroy(DestroyMode.Vanish);
                HediffDef warm = DefDatabase<HediffDef>.GetNamedSilentFail("OS_WarmBroth");
                if (warm != null && patient.health != null && !patient.health.hediffSet.HasHediff(warm)) patient.health.AddHediff(warm);
                MoteMaker.ThrowText(patient.DrawPos, patient.Map, "Warm broth, from " + pawn.LabelShort, new Color(1f, 0.92f, 0.6f), 3.5f);
                ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_BroughtBroth");
                if (th != null && patient.needs != null && patient.needs.mood != null) patient.needs.mood.thoughts.memories.TryGainMemory(th, pawn);
                if (pawn.skills != null) pawn.skills.Learn(SkillDefOf.Social, 60f, false, false);
            };
            give.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return give;
        }
    }
}
