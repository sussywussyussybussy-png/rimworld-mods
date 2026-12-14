// THE SLOP PAIL (cloud bar round, 13 Dec; backlog 19). A dented tin pail by the bar's back door (OS_SlopPail, 1x1,
// Furniture, 15 steel). Within twelve cells of a sushi bar:
//  - CLEAR THE RING (ClearRing) tips the ring's food going off into the pail in place of carrying it to a stockpile:
//    the hauler carries each stack to the pail and tips it in (JobDriver_TipSlop), and the pail fills by the food's
//    nutrition, up to ten. What the pail has no room for goes to a stockpile as before.
//  - CLOSING UP (ClosedUp) does the same, unasked: whoever closed up carries the night's food going off out of the
//    ring to the pail after, so a bar with a pail does not need the button to keep its ring clean.
//  - The colony's tame animals within twelve cells that are hungry (food under three quarters) and eat meat come to
//    the pail and eat from it, as much as they want of it ("slurp"): the bar cat, the dogs, the pigs out of their pen
//    if the pen reaches. The first time an animal eats from a pail, a message.
//  - Slop sours away by half a meal's worth a day.
// The pail is drawn with the slop in it (SlopPail.png) or empty (SlopPailEmpty.png), by AudioGen/cloud/SlopPailArt.py.
// ErrorOnce 81241081 to 81241084 (83 and 84 in SushiBar.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Building_SlopPail : Building
    {
        public const string DefName = "OS_SlopPail", TipJob = "OS_TipSlop";
        public const float Cap = 10f, SourPerDay = 0.5f, Reach = 12f, Hungry = 0.75f, Mouthful = 0.6f, BarReach = 12f;
        public const int FeedEvery = 600;
        public float slop;
        int nextFeed;
        bool told;
        static Graphic full, empty;

        public float Room { get { return Mathf.Max(0f, Cap - slop); } }

        public override Graphic Graphic
        {
            get
            {
                if (def.graphicData == null) return base.Graphic;
                if (full == null) full = GraphicDatabase.Get<Graphic_Single>("OpenSeas/Cooking/SlopPail", ShaderDatabase.Cutout, def.graphicData.drawSize, Color.white);
                if (empty == null) empty = GraphicDatabase.Get<Graphic_Single>("OpenSeas/Cooking/SlopPailEmpty", ShaderDatabase.Cutout, def.graphicData.drawSize, Color.white);
                return slop > 0.05f ? full : empty;
            }
        }

        // the nearest pail within reach of a bar that has any room, or null
        public static Building_SlopPail Near(Building_SushiBar bar)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(DefName);
            if (d == null || bar == null || !bar.Spawned) return null;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(d);
            Building_SlopPail best = null; float bd = 1e9f;
            for (int i = 0; i < all.Count; i++)
            {
                Building_SlopPail p = all[i] as Building_SlopPail;
                if (p == null || !p.Spawned || p.Room < 0.1f || !p.Position.InHorDistOf(bar.Position, BarReach)) continue;
                float dd = p.Position.DistanceToSquared(bar.Position);
                if (dd < bd) { best = p; bd = dd; }
            }
            return best;
        }

        public static float NutritionOf(Thing t)
        {
            if (t == null || t.def.ingestible == null) return 0f;
            return t.stackCount * t.GetStatValue(StatDefOf.Nutrition, true);
        }

        // Make jobs for `who` to carry stacks of `stale` to the pail, as far as its room goes. Returns how many it made;
        // the stacks it took are removed from `stale`. Ordered (forced) jobs for the button, queued ones at closing up.
        public static int Send(Building_SushiBar bar, Pawn who, List<Thing> stale, bool ordered)
        {
            Building_SlopPail pail = Near(bar);
            JobDef jd = DefDatabase<JobDef>.GetNamedSilentFail(TipJob);
            if (pail == null || jd == null || who == null || who.jobs == null) return 0;
            if (!who.CanReach(pail, PathEndMode.Touch, Danger.Some)) return 0;
            float room = pail.Room;
            int sent = 0;
            for (int i = 0; i < stale.Count && room > 0.05f; )
            {
                Thing t = stale[i];
                if (t == null || t.Destroyed || t.IsForbidden(who) || !who.CanReserveAndReach(t, PathEndMode.ClosestTouch, Danger.Some)) { i++; continue; }
                Job j = JobMaker.MakeJob(jd, t, pail);
                j.count = t.stackCount;
                if (ordered)
                {
                    j.playerForced = true;
                    who.jobs.TryTakeOrderedJob(j, JobTag.Misc, sent > 0);
                }
                else who.jobs.jobQueue.EnqueueLast(j);
                room -= NutritionOf(t);
                stale.RemoveAt(i);
                sent++;
            }
            return sent;
        }

        public void Tip(Thing t, Pawn by)
        {
            float n = NutritionOf(t);
            float took = Mathf.Min(n, Room);
            slop += took;
            t.Destroy(DestroyMode.Vanish);
            if (Spawned)
            {
                MoteMaker.ThrowText(DrawPos, Map, n > took + 0.05f ? "tipped (full)" : "tipped", new Color(0.8f, 0.75f, 0.6f), 2.5f);
                FleckMaker.ThrowDustPuff(DrawPos, Map, 0.4f);
            }
        }

        public override void TickRare()
        {
            base.TickRare();
            if (!Spawned || slop <= 0f) return;
            slop = Mathf.Max(0f, slop - SourPerDay * 250f / 60000f);
            int now = Find.TickManager.TicksGame;
            if (now < nextFeed) return;
            nextFeed = now + FeedEvery;
            try { Feed(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the slop pail feeding: " + e, 81241081); }
        }

        bool Wants(Pawn a)
        {
            if (a == null || a.Dead || a.Downed || !a.Spawned || a.InMentalState || !a.Awake() || a.needs == null || a.needs.food == null) return false;
            if (!a.RaceProps.Animal || a.Faction != Faction.OfPlayer || !a.RaceProps.Eats(FoodTypeFlags.Meat)) return false;
            return a.needs.food.CurLevelPercentage < Hungry && a.Position.InHorDistOf(Position, Reach);
        }

        void Feed()
        {
            Map map = Map;
            List<Pawn> pets = map.mapPawns.SpawnedColonyAnimals;
            Pawn best = null; float bd = 1e9f;
            for (int i = 0; i < pets.Count; i++)
            {
                Pawn a = pets[i];
                if (!Wants(a)) continue;
                float dd = a.Position.DistanceToSquared(Position);
                if (dd < bd && a.CanReach(this, PathEndMode.Touch, Danger.Some)) { best = a; bd = dd; }
            }
            if (best == null) return;
            if (!best.Position.AdjacentTo8WayOrInside(this))
            {
                JobDef cur = best.CurJobDef;
                if (cur != null && cur != JobDefOf.Wait_Wander && cur != JobDefOf.GotoWander && cur != JobDefOf.Wait && cur != JobDefOf.LayDown) return;
                IntVec3 to = IntVec3.Invalid;
                foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(this))
                    if (c.InBounds(map) && c.Standable(map) && best.CanReach(c, PathEndMode.OnCell, Danger.Some)) { to = c; break; }
                if (!to.IsValid) return;
                Job j = JobMaker.MakeJob(JobDefOf.Goto, to);
                j.locomotionUrgency = LocomotionUrgency.Walk;
                j.expiryInterval = 1200;
                best.jobs.StartJob(j, JobCondition.InterruptForced);
                nextFeed = Find.TickManager.TicksGame + 250;       // look again soon, for when it gets there
                return;
            }
            Need_Food food = best.needs.food;
            float eat = Mathf.Min(slop, Mathf.Min(food.MaxLevel - food.CurLevel, Mouthful * Mathf.Max(0.5f, best.BodySize)));
            if (eat <= 0.01f) return;
            food.CurLevel += eat;
            slop -= eat;
            best.rotationTracker.FaceTarget(this);
            MoteMaker.ThrowText(best.DrawPos, map, "slurp", new Color(0.85f, 0.8f, 0.65f), 2f);
            if (!told)
            {
                told = true;
                Messages.Message(best.LabelShort + " has found the slop pail by the bar's back door and has its head in it. The food going off in the ring does somebody some good after all.",
                    new LookTargets(best), MessageTypeDefOf.PositiveEvent, false);
            }
            nextFeed = Find.TickManager.TicksGame + 250;
        }

        public override string GetInspectString()
        {
            StringBuilder sb = new StringBuilder(base.GetInspectString());
            if (sb.Length > 0) sb.AppendLine();
            sb.Append("Slop: " + slop.ToString("0.0") + " of " + Cap.ToString("0") + " (nutrition). Sours away by " + SourPerDay.ToString("0.0") + " a day.");
            sb.AppendLine();
            sb.Append("Within " + BarReach.ToString("0") + " cells of a sushi bar, food going off in its ring is tipped in here when the ring is cleared and at closing up. Tame animals within " + Reach.ToString("0") + " cells that eat meat come to it when hungry.");
            return sb.ToString();
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref slop, "slop", 0f);
            Scribe_Values.Look(ref nextFeed, "nextFeed", 0);
            Scribe_Values.Look(ref told, "told", false);
        }
    }

    // TIPPED IN: fetch a stack of food going off (A), carry it to the slop pail (B), tip it in.
    public class JobDriver_TipSlop : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDestroyedOrNull(TargetIndex.A);
            this.FailOnDespawnedOrNull(TargetIndex.B);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.ClosestTouch);
            yield return Toils_Haul.StartCarryThing(TargetIndex.A);
            yield return Toils_Goto.GotoThing(TargetIndex.B, PathEndMode.Touch);
            Toil tip = ToilMaker.MakeToil("OS_TipSlop");
            tip.tickAction = delegate { pawn.rotationTracker.FaceTarget(job.targetB); };
            tip.defaultCompleteMode = ToilCompleteMode.Delay;
            tip.defaultDuration = 90;
            tip.handlingFacing = true;
            yield return tip;
            Toil done = ToilMaker.MakeToil("OS_TippedSlop");
            done.initAction = delegate
            {
                try
                {
                    Building_SlopPail pail = job.targetB.Thing as Building_SlopPail;
                    Thing carried = pawn.carryTracker == null ? null : pawn.carryTracker.CarriedThing;
                    if (pail == null || carried == null) return;
                    pawn.carryTracker.innerContainer.Remove(carried);
                    pail.Tip(carried, pawn);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] tipping slop: " + e, 81241082); }
            };
            done.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return done;
        }
    }
}
