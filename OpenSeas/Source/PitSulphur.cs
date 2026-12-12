// THE SULPHUR SPRINGS SMELL (round 1161). "A smell that comes through any helmet." Every 250 ticks on a layer that is
// the sulphur springs, from PitHunt:
//  - Every awake diver there has "the smell of the sulphur springs" (-2), renewed while they stay; it lasts a quarter
//    of a day after.
//  - Each sulphur chimney now and then (one in forty each 250 ticks) belches a sour yellow cloud: yellow puffs over it,
//    "hiss", and a diver within three cells breathes some of it (a little toxic buildup), "cough".
// ErrorOnce 81224413. Not tested in the game. C# 5.
//
// SULPHUR CRYSTALS FROM THE CHIMNEYS (round 1649). Each sulphur chimney (CompPitSulphurChimney) has a "Break off the
// crystals" gizmo until it has been tried: the nearest colonist on the layer who can reach it goes and works at its
// crust with a knife (OS_PitBreakSulphur, about four seconds). One time in five the chimney belches in their face
// (a sour cloud, toxic buildup 0.1, "cough", nothing to show for it); otherwise one time in two there is a fist of
// needle crystals to bring home (OS_PitSulphurCrystals: beauty 8, 90 silver, burns), and the rest of the time the
// crust only crumbles yellow in the glove. Each chimney is tried once; per layer map, so a new dive brings new chimneys.
// ErrorOnce 81238020. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitSulphur
    {
        public const string Place = "Sulphur", Chimney = "OS_PitFeature_SulphurChimney", Thought = "OS_PitThought_SulphurSmell";
        public const float Belch = 1f / 40f, Cloud = 3f, Breath = 0.05f;

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            ThoughtDef smell = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (smell == null || p.Dead || !p.Awake() || p.needs == null || p.needs.mood == null) continue;
                Thought_Memory had = p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(smell);
                if (had != null) had.Renew(); else PitThoughts.Give(p, Thought);
            }
            ThingDef cd = DefDatabase<ThingDef>.GetNamedSilentFail(Chimney);
            if (cd == null) return;
            List<Thing> chimneys = map.listerThings.ThingsOfDef(cd);
            for (int i = 0; i < chimneys.Count; i++)
            {
                Thing c = chimneys[i];
                if (!Rand.Chance(Belch)) continue;
                for (int k = 0; k < 5; k++)
                    FleckMaker.ThrowDustPuffThick(c.DrawPos + new Vector3(Rand.Range(-1f, 1f), 0f, Rand.Range(-1f, 1f)), map, Rand.Range(1.2f, 2.2f), new Color(0.9f, 0.85f, 0.3f, 0.7f));
                MoteMaker.ThrowText(c.DrawPos, map, "hiss", new Color(0.95f, 0.9f, 0.4f), 2f);
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn p = ours[j];
                    if (p.Dead || !p.Position.InHorDistOf(c.Position, Cloud)) continue;
                    HealthUtility.AdjustSeverity(p, HediffDefOf.ToxicBuildup, Breath);
                    MoteMaker.ThrowText(p.DrawPos, map, "cough", new Color(0.9f, 0.85f, 0.45f), 2f);
                }
            }
        }
    }

    public class CompProperties_PitSulphurChimney : CompProperties
    {
        public CompProperties_PitSulphurChimney() { compClass = typeof(CompPitSulphurChimney); }
    }

    public class CompPitSulphurChimney : ThingComp
    {
        public const string JobName = "OS_PitBreakSulphur", Crystals = "OS_PitSulphurCrystals";
        public const float Belches = 0.2f, Finds = 0.5f, Faceful = 0.1f;
        public bool tried;

        public override void PostExposeData() { Scribe_Values.Look(ref tried, "tried", false); }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (tried || parent.Map == null) yield break;
            Thing chimney = parent;
            yield return new Command_Action
            {
                defaultLabel = "Break off the crystals",
                defaultDesc = "Send the nearest colonist here to work at this chimney's crust with a knife, for the yellow needle crystals that grow inside it. Chimneys do not care to be worked at, and sometimes breathe out.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitSulphurCrystals", false) ?? BaseContent.BadTex,
                action = delegate { Send(chimney); }
            };
        }

        static void Send(Thing chimney)
        {
            JobDef def = DefDatabase<JobDef>.GetNamedSilentFail(JobName);
            if (def == null || chimney.Map == null) return;
            List<Pawn> cols = chimney.Map.mapPawns.FreeColonistsSpawned;
            Pawn best = null; float bestDist = 99999f;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn c = cols[i];
                if (c == null || c.Dead || c.Downed || c.InMentalState || c.jobs == null) continue;
                if (c.CurJob != null && c.CurJob.def == def && c.CurJob.targetA.Thing == chimney) return;     // already going
                if (!c.CanReserveAndReach(chimney, PathEndMode.Touch, Danger.Deadly)) continue;
                float d = c.Position.DistanceToSquared(chimney.Position);
                if (d < bestDist) { bestDist = d; best = c; }
            }
            if (best == null) { Messages.Message("Nobody on this layer can reach that chimney.", new LookTargets(chimney), MessageTypeDefOf.RejectInput, false); return; }
            best.jobs.TryTakeOrderedJob(JobMaker.MakeJob(def, chimney), JobTag.Misc);
        }

        // the crust has given: what came away
        public void Break(Pawn by)
        {
            if (tried || by == null || by.Map == null) return;
            tried = true;
            Map map = by.Map;
            if (Rand.Chance(Belches))
            {
                for (int k = 0; k < 6; k++)
                    FleckMaker.ThrowDustPuffThick(parent.DrawPos + new Vector3(Rand.Range(-1f, 1f), 0f, Rand.Range(-1f, 1f)), map, Rand.Range(1.4f, 2.4f), new Color(0.9f, 0.85f, 0.3f, 0.75f));
                MoteMaker.ThrowText(parent.DrawPos, map, "hiss", new Color(0.95f, 0.9f, 0.4f), 2f);
                MoteMaker.ThrowText(by.DrawPos, map, "cough", new Color(0.9f, 0.85f, 0.45f), 2.5f);
                HealthUtility.AdjustSeverity(by, HediffDefOf.ToxicBuildup, Faceful);
                Messages.Message("The sulphur chimney breathed out in " + by.LabelShort + "'s face just as the crust gave. The crystals went to yellow dust in the cloud.",
                    new LookTargets(by), MessageTypeDefOf.NegativeEvent, false);
                return;
            }
            ThingDef cd = DefDatabase<ThingDef>.GetNamedSilentFail(Crystals);
            if (cd != null && Rand.Chance(Finds))
            {
                Thing t = ThingMaker.MakeThing(cd);
                GenPlace.TryPlaceThing(t, by.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(parent.DrawPos, map, "crystals", new Color(0.98f, 0.94f, 0.5f), 3f);
                Messages.Message(by.LabelShort + " has broken a fist of sulphur crystals out of the chimney's crust, needle-fine and the yellow of a struck match's head.",
                    new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            FleckMaker.ThrowDustPuffThick(parent.DrawPos, map, 1.2f, new Color(0.9f, 0.85f, 0.35f, 0.6f));
            MoteMaker.ThrowText(parent.DrawPos, map, "only crust", new Color(0.85f, 0.82f, 0.6f), 2.5f);
        }
    }

    public class JobDriver_PitBreakSulphur : JobDriver
    {
        public const int Work = 240;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOn(delegate { CompPitSulphurChimney c = job.targetA.Thing.TryGetComp<CompPitSulphurChimney>(); return c == null || c.tried; });
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            Toil work = ToilMaker.MakeToil("BreakSulphur");
            work.defaultCompleteMode = ToilCompleteMode.Delay;
            work.defaultDuration = Work;
            work.tickAction = delegate { pawn.rotationTracker.FaceTarget(job.targetA); };
            work.handlingFacing = true;
            work.WithProgressBarToilDelay(TargetIndex.A);
            work.AddFinishAction(delegate
            {
                if (work.actor == null || ticksLeftThisToil > 0) return;
                try { CompPitSulphurChimney c = job.targetA.Thing.TryGetComp<CompPitSulphurChimney>(); if (c != null) c.Break(pawn); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] breaking sulphur crystals off a chimney: " + e, 81238020); }
            });
            yield return work;
        }
    }
}
