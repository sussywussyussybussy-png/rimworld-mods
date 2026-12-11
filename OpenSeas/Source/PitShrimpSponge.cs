// THE WEDDING SPONGE (round 1266). A pair of basket shrimp live their whole lives inside a glass sponge in the sponge
// cathedral; a butchered basket shrimp now and then leaves its sponge (PitKeepsakes: OS_PitShrimpSponge), with the
// pair dried inside it, as a gift item, as such sponges are given at weddings ("together until death"). A colonist
// with a lover, fiancé or spouse on the same map has "Give the shrimp sponge" while an ungiven one lies unforbidden
// there: they fetch it and give it (JobDriver_PitGiveSponge). Their partner is deeply moved (OS_PitSpongeGiven, +12,
// ten days) and thinks better of them (OS_PitSpongeFrom, +25 opinion); the giver is glad they did (OS_PitSpongeGave,
// +4). The sponge is set down by the partner, and says ever after whose it is (CompPitShrimpSponge). One gift a
// sponge. ErrorOnce 81224488. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class CompProperties_PitShrimpSponge : CompProperties
    {
        public CompProperties_PitShrimpSponge() { compClass = typeof(CompPitShrimpSponge); }
    }

    public class CompPitShrimpSponge : ThingComp
    {
        public string from, to;
        public bool Given { get { return !from.NullOrEmpty(); } }

        public override void PostExposeData()
        {
            Scribe_Values.Look(ref from, "osSpongeFrom");
            Scribe_Values.Look(ref to, "osSpongeTo");
        }

        public override string CompInspectStringExtra()
        {
            return Given ? "Given by " + from + " to " + to + "." : "Not yet given to anyone.";
        }

        public override string TransformLabel(string label)
        {
            return Given ? label + " (" + to + "'s)" : label;
        }
    }

    public static class PitShrimpSponge
    {
        public const string Def = "OS_PitShrimpSponge", JobName = "OS_PitGiveSponge";

        static Pawn Partner(Pawn p)
        {
            Pawn o = LovePartnerRelationUtility.ExistingMostLikedLovePartner(p, false);
            return o != null && o.Spawned && o.Map == p.Map && !o.Dead ? o : null;
        }

        static Thing Sponge(Pawn p)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(Def);
            if (d == null) return null;
            return GenClosest.ClosestThingReachable(p.Position, p.Map, ThingRequest.ForDef(d), PathEndMode.ClosestTouch, TraverseParms.For(p), 9999f,
                delegate(Thing t)
                {
                    CompPitShrimpSponge c = t.TryGetComp<CompPitShrimpSponge>();
                    return c != null && !c.Given && !t.IsForbidden(p) && p.CanReserve(t);
                });
        }

        public static Command Button(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || p.Downed) return null;
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(Def);
            if (d == null || p.Map.listerThings.ThingsOfDef(d).Count == 0) return null;
            Pawn o = Partner(p);
            if (o == null) return null;
            Thing s = Sponge(p);
            if (s == null) return null;
            var c = new Command_Action
            {
                defaultLabel = "Give the shrimp sponge",
                defaultDesc = "Have " + p.LabelShort + " give the basket shrimp's sponge to " + o.LabelShort + ": two shrimp who spent their whole lives together, inside it.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitShrimpSponge", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    try
                    {
                        JobDef jd = DefDatabase<JobDef>.GetNamedSilentFail(JobName);
                        Thing sp = Sponge(p);
                        if (jd == null || sp == null) return;
                        Job j = JobMaker.MakeJob(jd, sp, o);
                        j.count = 1;
                        p.jobs.TryTakeOrderedJob(j, JobTag.Misc);
                    }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] giving the shrimp sponge: " + e, 81224488); }
                }
            };
            if (!p.CanReach(o, PathEndMode.Touch, Danger.Deadly)) c.Disable(p.LabelShort + " cannot reach " + o.LabelShort + ".");
            return c;
        }

        public static void Give(Pawn giver, Pawn partner)
        {
            Thing s = giver.carryTracker == null ? null : giver.carryTracker.CarriedThing;
            CompPitShrimpSponge c = s == null ? null : s.TryGetComp<CompPitShrimpSponge>();
            if (c == null || c.Given || partner == null) return;
            c.from = giver.LabelShort; c.to = partner.LabelShort;
            Thing dropped;
            giver.carryTracker.TryDropCarriedThing(partner.Position, ThingPlaceMode.Near, out dropped);
            Memory(partner, "OS_PitSpongeGiven", null);
            Memory(partner, "OS_PitSpongeFrom", giver);
            Memory(giver, "OS_PitSpongeGave", partner);
            MoteMaker.MakeInteractionBubble(giver, partner, InteractionDefOf.Chitchat.interactionMote, InteractionDefOf.Chitchat.GetSymbol(giver.Faction, giver.Ideo));
            Messages.Message(giver.LabelShort + " has given " + partner.LabelShort + " a basket shrimp's sponge, with the pair still inside it. " + partner.LabelShort + " is very moved.",
                new LookTargets(partner), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Memory(Pawn p, string def, Pawn other)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t == null || p.needs == null || p.needs.mood == null) return;
            p.needs.mood.thoughts.memories.TryGainMemory(t, other);
        }
    }

    public class JobDriver_PitGiveSponge : JobDriver
    {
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
            Toil give = ToilMaker.MakeToil("GiveSponge");
            give.defaultCompleteMode = ToilCompleteMode.Delay;
            give.defaultDuration = 180;
            give.tickAction = delegate { pawn.rotationTracker.FaceTarget(job.targetB); };
            give.handlingFacing = true;
            give.WithProgressBarToilDelay(TargetIndex.B);
            give.AddFinishAction(delegate
            {
                if (give.actor == null || ticksLeftThisToil > 0) return;
                try { PitShrimpSponge.Give(pawn, job.targetB.Thing as Pawn); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] giving the shrimp sponge: " + e, 81224488); }
            });
            yield return give;
        }
    }
}
