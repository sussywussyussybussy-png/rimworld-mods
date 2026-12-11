// CARVED WHERE IT LIES (round 1190). A big creature killed on a cesspit layer (a FishPawn of body size 2.5 or more: the
// whales, the great sharks, the leviathans) is too much to drag to the whirlpool. Its corpse has a button, "Cut meat
// from it": the nearest colonist on the layer who can reach it goes and carves a quarter of it away (OS_PitCarve, about
// ten seconds), set down beside it. The fourth cut takes what is left, as a butcher would, with whatever it had
// swallowed or kept, and the carcass is gone. Cuts are kept per corpse, not saved (a layer does not outlast a visit).
// ErrorOnce 81224432 to 81224434. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitCarve
    {
        public const string JobName = "OS_PitCarve";
        public const float BigFrom = 2.5f;
        public const int Cuts = 4;
        static readonly Dictionary<int, int> cut = new Dictionary<int, int>();       // corpse id -> cuts taken
        static readonly Dictionary<int, int> given = new Dictionary<int, int>();     // corpse id -> fish given so far

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                MethodInfo giz = AccessTools.DeclaredMethod(typeof(Corpse), "GetGizmos") ?? AccessTools.Method(typeof(ThingWithComps), "GetGizmos");
                if (giz != null) h.Patch(giz, null, new HarmonyMethod(typeof(PitCarve), "Gizmos_Post"));
                else notes.Add("carving where it lies: a corpse's buttons were not found");
            }
            catch (Exception e) { notes.Add("carving where it lies: NOT made: " + e.Message); }
        }

        static IEnumerable<Gizmo> Gizmos_Post(IEnumerable<Gizmo> __result, Thing __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            Corpse c = __instance as Corpse;
            if (c == null) yield break;
            Command b = null;
            try { b = Button(c); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the carve button: " + e, 81224432); }
            if (b != null) yield return b;
        }

        static FishPawn Big(Corpse c)
        {
            if (c == null || !c.Spawned || c.Map == null || CesspitLayers.DepthOf(c.Map) < 1) return null;
            FishPawn f = c.InnerPawn as FishPawn;
            return f != null && f.Fish != null && f.BodySize >= BigFrom ? f : null;
        }

        static Command Button(Corpse c)
        {
            FishPawn f = Big(c);
            if (f == null) return null;
            int done;
            cut.TryGetValue(c.thingIDNumber, out done);
            var b = new Command_Action
            {
                defaultLabel = "Cut meat from it",
                defaultDesc = "It is far too big to drag to the whirlpool. Send the nearest colonist to carve a quarter of it away where it lies (" + done + " of " + Cuts + " cut). The last cut takes the rest.",
                icon = f.Fish.uiIcon != null ? (Texture)f.Fish.uiIcon : BaseContent.BadTex,
                action = delegate { Send(c); }
            };
            if (c.GetRotStage() == RotStage.Dessicated) b.Disable("There is nothing left on it worth cutting.");
            return b;
        }

        static void Send(Corpse c)
        {
            JobDef def = DefDatabase<JobDef>.GetNamedSilentFail(JobName);
            if (def == null || c.Map == null) return;
            List<Pawn> cols = c.Map.mapPawns.FreeColonistsSpawned;
            Pawn best = null; float bestDist = 99999f;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn p = cols[i];
                if (p == null || p.Dead || p.Downed || p.InMentalState || p.jobs == null) continue;
                if (p.CurJob != null && p.CurJob.def == def && p.CurJob.targetA.Thing == c) return;      // already at it
                if (!p.CanReserveAndReach(c, PathEndMode.Touch, Danger.Deadly)) continue;
                float d = p.Position.DistanceToSquared(c.Position);
                if (d < bestDist) { bestDist = d; best = p; }
            }
            if (best == null) { Messages.Message("Nobody on this layer can reach it.", new LookTargets(c), MessageTypeDefOf.RejectInput, false); return; }
            best.jobs.TryTakeOrderedJob(JobMaker.MakeJob(def, c), JobTag.Misc);
        }

        // one cut: a quarter of its fish, or on the last, everything a butcher would have had, less what was taken
        public static void Carve(Corpse c, Pawn by)
        {
            FishPawn f = Big(c);
            if (f == null || by == null) return;
            Map map = c.Map;
            IntVec3 at = c.Position;
            int done, before;
            cut.TryGetValue(c.thingIDNumber, out done);
            given.TryGetValue(c.thingIDNumber, out before);
            int fish = Mathf.Max(1, Mathf.RoundToInt(f.GetStatValue(StatDefOf.MeatAmount) * 0.5f));      // as FishPawn.ButcherProducts counts it
            done++;
            if (done < Cuts)
            {
                int n = Mathf.Max(1, fish / Cuts);
                Hediff_FishGrade g = FishGrade.Of(f);
                int rarity = g == null ? FishGrade.Common : g.Grade;
                int quality = g == null ? FishGrade.Common : FishGrade.FleshGrade(f);
                int look = g != null && quality == rarity ? g.look : FishGrade.Plain;
                int left = n;
                while (left > 0)
                {
                    Thing t;
                    CompFishGrade.nextGrade = quality;
                    CompFishGrade.nextLook = look;
                    try { t = ThingMaker.MakeThing(f.Fish); }
                    finally { CompFishGrade.nextGrade = -1; CompFishGrade.nextLook = -1; }
                    t.stackCount = Mathf.Min(left, Mathf.Max(1, f.Fish.stackLimit));
                    left -= t.stackCount;
                    GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
                }
                cut[c.thingIDNumber] = done;
                given[c.thingIDNumber] = before + n;
                MoteMaker.ThrowText(c.DrawPos, map, "*cut " + done + " of " + Cuts + "*", 3f);
                return;
            }
            List<Thing> all = new List<Thing>(f.ButcherProducts(by, 1f));       // the last cut: everything, less what was taken
            int skip = before;                                                    // the last cut: the rest of it
            for (int i = 0; i < all.Count; i++)
            {
                Thing t = all[i];
                if (t.def == f.Fish && skip > 0)
                {
                    int s = Mathf.Min(skip, t.stackCount);
                    skip -= s;
                    if (s >= t.stackCount) continue;
                    t.stackCount -= s;
                }
                GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
            }
            cut.Remove(c.thingIDNumber);
            given.Remove(c.thingIDNumber);
            if (by.RaceProps.Humanlike && by.needs != null && by.needs.mood != null) PitThoughts.Give(by, "OS_PitThought_Carved");
            Messages.Message(by.LabelShort + " has cut the last of the " + f.LabelNoCount + " away. There is nothing left but the bones, and the sea will have those.", new LookTargets(at, map), MessageTypeDefOf.PositiveEvent, false);
            c.Destroy(DestroyMode.Vanish);
        }
    }

    public class JobDriver_PitCarve : JobDriver
    {
        public const int Work = 600;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            Toil work = ToilMaker.MakeToil("PitCarve");
            work.defaultCompleteMode = ToilCompleteMode.Delay;
            work.defaultDuration = Work;
            work.tickAction = delegate { pawn.rotationTracker.FaceTarget(job.targetA); };
            work.handlingFacing = true;
            work.WithProgressBarToilDelay(TargetIndex.A);
            EffecterDef fx = DefDatabase<EffecterDef>.GetNamedSilentFail("ButcherFlesh");
            if (fx != null) work.WithEffect(fx, TargetIndex.A);
            work.AddFinishAction(delegate
            {
                if (work.actor == null || ticksLeftThisToil > 0) return;
                try { PitCarve.Carve(job.targetA.Thing as Corpse, pawn); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] carving where it lies: " + e, 81224433); }
            });
            yield return work;
        }
    }
}
