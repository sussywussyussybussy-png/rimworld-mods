// THE WEED SPRITES GO UP (round 1174). At dusk on the drowned garden the day's life gives way to the night's (the two
// hours after 20:00, PitBiomes.ChangingNow). The weed sprites do not slip away out of sight like the rest: the whole
// flock swims up to the hole together and goes up it, a little green flicker over each as it goes. Each 250 ticks from
// PitHunt: every weed sprite on the layer is sent at a swim to the hole; one beside it (within three cells of its middle) is gone, with a
// bubble puff. A message the first evening a colonist is there to see it. Per layer map, not saved.
// ErrorOnce 81224424. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitSpriteRise
    {
        public const string Place = "Garden", Sprite = "Fish_Pit_WeedSprite";
        public const float Gone = 3f;      // the hole is 3x3 and solid: they go to a cell beside it
        static readonly HashSet<int> told = new HashSet<int>();     // layer maps

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1 || !PitBiomes.ChangingNow() || !PitBiomes.NightNow()) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            Thing hole = CesspitDiving.HoleOn(map);
            if (hole == null) return;
            IntVec3 to = hole.Position;
            bool any = false;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Fish.defName != Sprite || f.Faction != null || f.InMentalState) continue;
                any = true;
                if (f.Position.InHorDistOf(to, Gone))
                {
                    if (f.Position.ShouldSpawnMotesAt(map)) FleckMaker.ThrowAirPuffUp(f.DrawPos, map);
                    f.Destroy(DestroyMode.Vanish);
                    continue;
                }
                if (Rand.Chance(0.3f)) MoteMaker.ThrowText(f.DrawPos, map, "*", new Color(0.6f, 1f, 0.55f), 1.5f);
                if (f.CurJob != null && f.CurJob.def == JobDefOf.Goto && f.CurJob.targetA.Cell.InHorDistOf(to, Gone)) continue;
                IntVec3 beside = Beside(hole, f, map);
                if (!beside.IsValid) continue;
                Job j = JobMaker.MakeJob(JobDefOf.Goto, beside);
                j.locomotionUrgency = LocomotionUrgency.Jog;
                f.jobs.StartJob(j, JobCondition.InterruptForced);
            }
            if (any && !told.Contains(map.uniqueID) && map.mapPawns.FreeColonistsSpawnedCount > 0)
            {
                told.Add(map.uniqueID);
                Messages.Message("Dusk on the drowned garden: the weed sprites are going home, the whole flock of them at once, up to the hole and up it, flickering green.",
                    new LookTargets(hole), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // the open cell beside the hole nearest the sprite
        static IntVec3 Beside(Thing hole, Pawn f, Map map)
        {
            IntVec3 best = IntVec3.Invalid; float bestD = 99999f;
            foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(hole))
            {
                if (!c.InBounds(map) || !c.Standable(map)) continue;
                float d = c.DistanceToSquared(f.Position);
                if (d < bestD) { bestD = d; best = c; }
            }
            return best;
        }
    }
}
