// ICE CUTTING (OS_IceSaw, OS_IceBlock, OS_CutIce). When it is freezing outdoors, a colonist can be sent from an ice
// saw (a rack with a long saw on it; the order is the "Cut ice" button on the rack) to the nearest water within
// forty cells of it, to saw blocks out of the ice at the edge: about three quarters of an hour's work for fifteen
// blocks, left where they stand. A block of ice melts away in four days in the warm and not at all in the cold
// (it is given the game's own rotting, set to destroy it). Stored in an ice box it melts at half that pace, as
// anything does there, and while there is a block anywhere in a box everything else in that box goes off at a
// quarter of the open pace instead of half (BarProgress.KeepIce, BarProgress.Iced). The ice box is told to take
// blocks when the game starts (BarSetup).
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class IceCutting
    {
        public const string BlockName = "OS_IceBlock";
        public const int Blocks = 15;
        public const int Work = 1900;
        public const float Reach = 40f;

        public static bool Freezing(Map map) { return map != null && map.mapTemperature.OutdoorTemp < 0f; }

        // The nearest cell of water to the saw that this pawn can walk up to.
        public static IntVec3 Shore(Thing saw, Pawn who)
        {
            Map map = saw.Map;
            IntVec3 best = IntVec3.Invalid;
            float bestDist = 99999f;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(saw.Position, Reach, true))
            {
                if (!c.InBounds(map) || c.Fogged(map)) continue;
                TerrainDef t = c.GetTerrain(map);
                if (t == null || !t.IsWater) continue;
                float d = c.DistanceToSquared(saw.Position);
                if (d >= bestDist) continue;
                if (who != null && !who.CanReach(c, PathEndMode.Touch, Danger.Some)) continue;
                best = c; bestDist = d;
            }
            return best;
        }
    }

    public class Building_IceSaw : Building
    {
        static Texture2D cutIcon;

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string line = IceCutting.Freezing(Map) ? "It is freezing outdoors: ice can be cut." : "Ice can be cut when it is freezing outdoors.";
            return b.NullOrEmpty() ? line : b + "\n" + line;
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (Faction != Faction.OfPlayer) yield break;
            if (cutIcon == null) cutIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/IceBlock", false) ?? BaseContent.BadTex;
            var cut = new Command_Action
            {
                defaultLabel = "Cut ice",
                defaultDesc = "Send a colonist to the nearest water within " + (int)IceCutting.Reach + " cells to saw " + IceCutting.Blocks + " blocks of ice from its edge. Only when it is freezing outdoors. A block melts in four days in the warm; in an ice box it lasts twice that, and while it lasts everything in the box keeps four times as long as in the open.",
                icon = cutIcon,
                action = delegate
                {
                    var opts = new List<FloatMenuOption>();
                    JobDef def = DefDatabase<JobDef>.GetNamedSilentFail("OS_CutIce");
                    if (def != null)
                        foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                        {
                            Pawn who = p;
                            if (who.Downed || who.Drafted || who.WorkTagIsDisabled(WorkTags.ManualDumb)) continue;
                            IntVec3 shore = IceCutting.Shore(this, who);
                            if (!shore.IsValid) continue;
                            opts.Add(new FloatMenuOption(who.LabelShort, delegate
                            {
                                Job job = JobMaker.MakeJob(def, this, shore);
                                who.jobs.TryTakeOrderedJob(job, JobTag.Misc);
                            }));
                        }
                    if (opts.Count == 0) opts.Add(new FloatMenuOption("Nobody can reach water within " + (int)IceCutting.Reach + " cells of the saw", null));
                    Find.WindowStack.Add(new FloatMenu(opts));
                }
            };
            if (!IceCutting.Freezing(Map)) cut.Disable("It is not freezing outdoors: there is no ice to cut.");
            yield return cut;
        }
    }

    // Walk to the water's edge, saw for a while, and leave the blocks there.
    public class JobDriver_CutIce : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOn(delegate { return !IceCutting.Freezing(pawn.Map); });
            yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.Touch);
            Toil saw = ToilMaker.MakeToil("CutIce");
            saw.defaultCompleteMode = ToilCompleteMode.Delay;
            saw.defaultDuration = IceCutting.Work;
            saw.tickAction = delegate { pawn.rotationTracker.FaceCell(job.targetB.Cell); };
            saw.handlingFacing = true;
            saw.WithProgressBarToilDelay(TargetIndex.B);
            saw.AddFinishAction(delegate
            {
                if (saw.actor == null || ticksLeftThisToil > 0) return;
                try
                {
                    ThingDef block = DefDatabase<ThingDef>.GetNamedSilentFail(IceCutting.BlockName);
                    if (block == null) return;
                    Thing ice = ThingMaker.MakeThing(block);
                    ice.stackCount = Mathf.Min(IceCutting.Blocks, block.stackLimit);
                    GenPlace.TryPlaceThing(ice, pawn.Position, pawn.Map, ThingPlaceMode.Near);
                    MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, IceCutting.Blocks + " blocks of ice", new Color(0.8f, 0.95f, 1f), 3.5f);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] cutting ice: " + e, 81223430); }
            });
            yield return saw;
        }
    }
}
