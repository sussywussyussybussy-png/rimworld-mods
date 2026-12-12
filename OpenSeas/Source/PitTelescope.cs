// THE TELESCOPES IN USE (the user, 11 Dec): "they are also functionless, I want all of them to be functional". Each of
// the drowned observatory's telescopes (OS_PitFeature_Telescope, CompPitTelescope) has an order, "Look through the
// telescope", that sends the nearest colonist to it to put their eye to it and stay there a while (JobDriver_PitGaze,
// Gaze ticks): long enough for PitStars' charting to run its looks (a constellation charted at night, the floor too
// faint by day, the lens copepod, the eclipse, the layer below), and the looking is itself a quiet recreation, like
// stargazing at home (JoyPerTick, the vanilla Telescope joy kind if there is one) with a little Intellectual (XpPerTick).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class CompProperties_PitTelescope : CompProperties
    {
        public CompProperties_PitTelescope() { compClass = typeof(CompPitTelescope); }
    }

    public class CompPitTelescope : ThingComp
    {
        public const string JobName = "OS_PitGaze";

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (parent.Map == null) yield break;
            Thing scope = parent;
            yield return new Command_Action
            {
                defaultLabel = "Look through the telescope",
                defaultDesc = "Send the nearest colonist to put their eye to this telescope and look down at the lights in the floor for a while. At night they are bright enough to chart a constellation from; by day they are faint, but it is a quiet thing to do all the same.",
                icon = parent.def.uiIcon ?? BaseContent.BadTex,
                action = delegate { Send(scope); }
            };
        }

        static void Send(Thing scope)
        {
            JobDef def = DefDatabase<JobDef>.GetNamedSilentFail(JobName);
            if (def == null || scope.Map == null) return;
            List<Pawn> cols = scope.Map.mapPawns.FreeColonistsSpawned;
            Pawn best = null; float bestDist = 99999f;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn c = cols[i];
                if (c == null || c.Dead || c.Downed || c.InMentalState || c.jobs == null) continue;
                if (c.CurJob != null && c.CurJob.def == def && c.CurJob.targetA.Thing == scope) return;   // already looking
                if (!c.CanReserveAndReach(scope, PathEndMode.Touch, Danger.Deadly)) continue;
                float d = c.Position.DistanceToSquared(scope.Position);
                if (d < bestDist) { bestDist = d; best = c; }
            }
            if (best == null) { Messages.Message("Nobody on this layer can reach that telescope.", new LookTargets(scope), MessageTypeDefOf.RejectInput, false); return; }
            best.jobs.TryTakeOrderedJob(JobMaker.MakeJob(def, scope), JobTag.Misc);
        }

        public override string CompInspectStringExtra()
        {
            return PitBiomes.NightNow() ? "The lights in the floor are bright: a good night for charting." : "By day the lights in the floor are faint.";
        }
    }

    public class JobDriver_PitGaze : JobDriver
    {
        public const int Gaze = 1500;
        public const float JoyPerTick = 0.00036f, XpPerTick = 0.12f;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            Toil look = ToilMaker.MakeToil("PitGaze");
            look.defaultCompleteMode = ToilCompleteMode.Delay;
            look.defaultDuration = Gaze;
            look.handlingFacing = true;
            look.WithProgressBarToilDelay(TargetIndex.A);
            look.tickAction = delegate
            {
                pawn.rotationTracker.FaceTarget(job.targetA);
                try
                {
                    if (pawn.needs != null && pawn.needs.joy != null)
                        pawn.needs.joy.GainJoy(JoyPerTick, DefDatabase<JoyKindDef>.GetNamedSilentFail("Telescope") ?? JoyKindDefOf.Meditative);
                    if (pawn.skills != null && !pawn.WorkTypeIsDisabled(WorkTypeDefOf.Research)) pawn.skills.Learn(SkillDefOf.Intellectual, XpPerTick);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] looking through a drowned telescope: " + e, 81240151); }
            };
            yield return look;
        }
    }
}
