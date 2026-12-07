// ICE CUTTING (OS_IceSaw, OS_IceBlock, OS_CutIce). When it is freezing outdoors, a colonist can be sent from an ice
// saw (a rack with a long saw on it; the order is the "Cut ice" button on the rack) to the nearest water within
// forty cells of it, to saw blocks out of the ice at the edge: about three quarters of an hour's work for fifteen
// blocks, left where they stand. A block of ice melts away in four days in the warm and not at all in the cold
// (it is given the game's own rotting, set to destroy it). Stored in an ice box it melts at half that pace, as
// anything does there, and while there is a block anywhere in a box everything else in that box goes off at a
// quarter of the open pace instead of half (BarProgress.KeepIce, BarProgress.Iced). The ice box is told to take
// blocks when the game starts (BarSetup).
//
// THE ICE HOUSE (IceCutting.InIceHouse, KeepIceHouse, IceHouseLine). Nothing is built or marked: a block of ice
// lying under a roof, on stone (rock, smoothed or rough, flagstones or stone tiles), indoors and not in an ice
// box, is in an ice house, and melts at a fifth of the pace. Every 250 ticks four fifths of what the warmth put
// on it is taken off again, as the ice box does. Selected, such a block says so and how many days it has left
// at the room's temperature now. A cellar dug into rock and filled in winter lasts the summer.
//
// SAWDUST (Packed, PackedFactor, PackWood; in KeepIceHouse and IceHouseLine). Wood stacked in the same room as
// an ice house's blocks packs them: while at least 20 wood lies in that room the blocks melt at a tenth of the
// pace instead of a fifth. The wood is not used up. A selected block says whether it is packed, and if not,
// how much more wood the room wants.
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

        public const float HouseFactor = 0.2f;
        public const float PackedFactor = 0.1f;             // SAWDUST
        public const int PackWood = 20;

        // SAWDUST: the wood lying in this room.
        static int WoodIn(Room room)
        {
            if (room == null) return 0;
            int n = 0;
            foreach (Thing t in room.ContainedThings(ThingDefOf.WoodLog)) if (t != null) n += t.stackCount;
            return n;
        }

        public static bool Packed(Thing block)
        {
            try { return block != null && block.Spawned && WoodIn(block.Position.GetRoom(block.Map)) >= PackWood; }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] sawdust on the ice: " + e, 81223658); return false; }
        }

        static bool Stone(TerrainDef t)
        {
            if (t == null) return false;
            if (t.smoothedTerrain != null) return true;         // rough rock
            string n = t.defName ?? "";
            return n.EndsWith("_Smooth") || n.StartsWith("Flagstone") || (n.StartsWith("Tile") && n != "TileGold" && n != "TileSilver");
        }

        public static bool InIceHouse(Thing block)
        {
            if (block == null || !block.Spawned || block.def.defName != BlockName) return false;
            Map map = block.Map; IntVec3 c = block.Position;
            if (!c.Roofed(map) || !Stone(c.GetTerrain(map))) return false;
            Room room = c.GetRoom(map);
            if (room == null || room.PsychologicallyOutdoors) return false;
            Building under = c.GetFirstBuilding(map);
            return under == null || under.def.defName != "OS_IceBox";
        }

        public static void KeepIceHouse(Map map)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BlockName);
            if (def == null) return;
            List<Thing> blocks = map.listerThings.ThingsOfDef(def);
            Dictionary<Room, bool> packed = null;           // SAWDUST: looked up once for each room
            for (int i = 0; i < blocks.Count; i++)
            {
                Thing b = blocks[i];
                if (!InIceHouse(b)) continue;
                Room room = b.Position.GetRoom(map);
                bool pack = false;
                if (room != null)
                {
                    if (packed == null) packed = new Dictionary<Room, bool>();
                    if (!packed.TryGetValue(room, out pack)) { pack = Packed(b); packed[room] = pack; }
                }
                float rate = GenTemperature.RotRateAtTemperature(b.Position.GetTemperature(map));
                if (rate <= 0f) continue;
                CompRottable rot = b.TryGetComp<CompRottable>();
                if (rot != null && rot.RotProgress > 0f) rot.RotProgress = Mathf.Max(0f, rot.RotProgress - 250f * rate * (1f - (pack ? PackedFactor : HouseFactor)));
            }
        }

        // What a block in an ice house says when selected; null for any other thing.
        public static string IceHouseLine(Thing block)
        {
            if (!InIceHouse(block)) return null;
            CompRottable rot = block.TryGetComp<CompRottable>();
            if (rot == null || rot.PropsRot == null) return null;
            float rate = GenTemperature.RotRateAtTemperature(block.Position.GetTemperature(block.Map));
            if (rate <= 0f) return "In an ice house: it is cold enough here that it does not melt at all.";
            bool pack = Packed(block);
            float days = (rot.PropsRot.TicksToRotStart - rot.RotProgress) / (rate * (pack ? PackedFactor : HouseFactor)) / 60000f;
            int wood = pack ? 0 : WoodIn(block.Position.GetRoom(block.Map));
            return (pack ? "In an ice house (roofed, on stone), packed with the wood stacked in the room: melts at a tenth of the pace."
                : "In an ice house (roofed, on stone): melts at a fifth of the pace. " + (PackWood - wood) + " more wood stacked in this room would pack it, and halve that.")
                + " About " + days.ToString("0.#") + " days left as warm as it is now.";
        }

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

        // RIGHT-CLICK: the selected colonist is sent to cut ice, as the Cut ice button sends one.
        public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Pawn selPawn)
        {
            foreach (FloatMenuOption o in base.GetFloatMenuOptions(selPawn)) yield return o;
            if (selPawn == null || Faction != Faction.OfPlayer || selPawn.Faction != Faction.OfPlayer || !selPawn.IsColonistPlayerControlled) yield break;
            JobDef def = DefDatabase<JobDef>.GetNamedSilentFail("OS_CutIce");
            if (def == null) yield break;
            if (!IceCutting.Freezing(Map)) { yield return new FloatMenuOption("Cannot cut ice: it is not freezing outdoors", null); yield break; }
            if (selPawn.WorkTagIsDisabled(WorkTags.ManualDumb)) { yield return new FloatMenuOption("Cannot cut ice: " + selPawn.LabelShort + " will not do manual work", null); yield break; }
            IntVec3 shore = IceCutting.Shore(this, selPawn);
            if (!shore.IsValid) { yield return new FloatMenuOption("Cannot cut ice: no water within " + (int)IceCutting.Reach + " cells that " + selPawn.LabelShort + " can reach", null); yield break; }
            Pawn who = selPawn;
            yield return new FloatMenuOption("Cut ice", delegate
            {
                Job job = JobMaker.MakeJob(def, this, shore);
                who.jobs.TryTakeOrderedJob(job, JobTag.Misc);
            });
        }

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
