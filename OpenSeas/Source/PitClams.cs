// OPENING THE GIANT CLAMS (round 1167). "Giant clams lie open in rows on pale sand ... and some of
// them hold pearls the size of a fist." Each giant clam (OS_PitFeature_Clam, CompPitClam) has an "Open the clam" gizmo
// while it has not been opened: the nearest colonist on the layer who can reach it goes and works it open with a knife
// (OS_PitOpenClam, about five seconds). Three in ten hold a sea pearl (sometimes two); one in twelve snaps shut on the
// diver's hand first; the rest hold only the clam. Each clam is opened once. One in fifty of those that do not snap
// holds a pearled pearlfish instead (round 1244, OS_PitPearledPearlfish, a letter). ErrorOnce 81224419. Not tested in the
// game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas
{
    public class CompProperties_PitClam : CompProperties
    {
        public CompProperties_PitClam() { compClass = typeof(CompPitClam); }
    }

    public class CompPitClam : ThingComp
    {
        public const string JobName = "OS_PitOpenClam", Pearl = "OS_SeaPearl";
        public const string Pearled = "OS_PitPearledPearlfish";
        public const float PearledChance = 1f / 50f;
        public bool opened;

        public override void PostExposeData() { Scribe_Values.Look(ref opened, "opened", false); }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (opened || parent.Map == null) yield break;
            Thing clam = parent;
            yield return new Command_Action
            {
                defaultLabel = "Open the clam",
                defaultDesc = "Send the nearest colonist here to work this giant clam open with a knife and see whether it has a pearl.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/SeaPearl", false) ?? BaseContent.BadTex,
                action = delegate { Send(clam); }
            };
        }

        static void Send(Thing clam)
        {
            JobDef def = DefDatabase<JobDef>.GetNamedSilentFail(JobName);
            if (def == null || clam.Map == null) return;
            List<Pawn> cols = clam.Map.mapPawns.FreeColonistsSpawned;
            Pawn best = null; float bestDist = 99999f;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn c = cols[i];
                if (c == null || c.Dead || c.Downed || c.InMentalState || c.jobs == null) continue;
                if (c.CurJob != null && c.CurJob.def == def && c.CurJob.targetA.Thing == clam) return;     // already going
                if (!c.CanReserveAndReach(clam, PathEndMode.Touch, Danger.Deadly)) continue;
                float d = c.Position.DistanceToSquared(clam.Position);
                if (d < bestDist) { bestDist = d; best = c; }
            }
            if (best == null) { Messages.Message("Nobody on this layer can reach that clam.", new LookTargets(clam), MessageTypeDefOf.RejectInput, false); return; }
            best.jobs.TryTakeOrderedJob(JobMaker.MakeJob(def, clam), JobTag.Misc);
        }

        // the clam is open: what was in it
        public void Open(Pawn by)
        {
            if (opened || by == null || by.Map == null) return;
            opened = true;
            Map map = by.Map;
            float r = Rand.Value;
            SoundDef heard = DefDatabase<SoundDef>.GetNamedSilentFail(r < 1f / 12f ? "OS_Pit_ClamSnap" : "OS_Pit_ClamCreak");     // round 1198, PitWaterAudio.py
            if (heard != null) try { heard.PlayOneShot(new TargetInfo(parent.Position, map)); } catch { }
            if (r < 1f / 12f)
            {
                MoteMaker.ThrowText(parent.DrawPos, map, "*snap*", new Color(0.95f, 0.75f, 0.7f), 3f);
                by.TakeDamage(new DamageInfo(DamageDefOf.Blunt, 4f));
                Messages.Message("The giant clam snapped shut on " + by.LabelShort + "'s hand before it would give. When it opened again there was nothing in it.",
                    new LookTargets(by), MessageTypeDefOf.NegativeEvent, false);
                return;
            }
            if (Rand.Chance(PearledChance))
            {
                // THE PEARLED PEARLFISH (round 1244): a pearlfish that died in the clam, and the clam coated it over
                ThingDef pf = DefDatabase<ThingDef>.GetNamedSilentFail(Pearled);
                if (pf != null)
                {
                    Thing t = ThingMaker.MakeThing(pf);
                    GenPlace.TryPlaceThing(t, by.Position, map, ThingPlaceMode.Near);
                    MoteMaker.ThrowText(parent.DrawPos, map, "...!", new Color(0.97f, 0.95f, 0.9f), 3.5f);
                    Find.LetterStack.ReceiveLetter("A pearled pearlfish", by.LabelShort + " has worked a giant clam open and found, curled in the meat where a pearl should be, a whole pearlfish: one that went in and never came out, and that the clam coated over, layer on layer, until it was pearl from end to end.",
                        LetterDefOf.PositiveEvent, new LookTargets(t));
                    return;
                }
            }
            if (r < 0.38f)
            {
                ThingDef pearl = DefDatabase<ThingDef>.GetNamedSilentFail(Pearl);
                if (pearl == null) return;
                Thing t = ThingMaker.MakeThing(pearl);
                t.stackCount = Rand.Chance(0.15f) ? 2 : 1;
                GenPlace.TryPlaceThing(t, by.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(parent.DrawPos, map, "a pearl!", new Color(0.97f, 0.95f, 0.9f), 3f);
                Messages.Message(by.LabelShort + " has worked a giant clam open and found " + (t.stackCount > 1 ? "two pearls" : "a pearl") + " in it, lying in the meat like an eye.",
                    new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            MoteMaker.ThrowText(parent.DrawPos, map, "empty", new Color(0.85f, 0.85f, 0.85f), 2.5f);
        }
    }

    public class JobDriver_PitOpenClam : JobDriver
    {
        public const int Work = 300;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOn(delegate { CompPitClam c = job.targetA.Thing.TryGetComp<CompPitClam>(); return c == null || c.opened; });
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            Toil work = ToilMaker.MakeToil("OpenClam");
            work.defaultCompleteMode = ToilCompleteMode.Delay;
            work.defaultDuration = Work;
            work.tickAction = delegate { pawn.rotationTracker.FaceTarget(job.targetA); };
            work.handlingFacing = true;
            work.WithProgressBarToilDelay(TargetIndex.A);
            work.AddFinishAction(delegate
            {
                if (work.actor == null || ticksLeftThisToil > 0) return;
                try { CompPitClam c = job.targetA.Thing.TryGetComp<CompPitClam>(); if (c != null) c.Open(pawn); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] opening a giant clam: " + e, 81224419); }
            });
            yield return work;
        }
    }
}
