// THE HOLLOW MOON'S QUIET (round 1162). "It looks like the moon, and it is quieter than anywhere." Every 250 ticks on a
// layer, from PitHunt:
//  - Moon dust (OS_PitMoondust, on any layer that has it) floats up at a step and hangs: a diver walking on it raises a
//    slow pale puff where they are.
//  - On the hollow moon itself, every awake diver has "the quiet of the hollow moon" (+2), renewed while they stay and
//    lasting a quarter of a day after: no sound at all but their own breathing.
// ErrorOnce 81224414. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitHollow
    {
        public const string Place = "Hollow", Dust = "OS_PitMoondust", Thought = "OS_PitThought_HollowQuiet";

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            TerrainDef dust = DefDatabase<TerrainDef>.GetNamedSilentFail(Dust);
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (dust == null || p.Dead || p.pather == null || !p.pather.Moving || p.Position.GetTerrain(map) != dust) continue;
                if (p.Position.ShouldSpawnMotesAt(map)) FleckMaker.ThrowDustPuffThick(p.DrawPos, map, 1.3f, new Color(0.78f, 0.78f, 0.82f, 0.55f));
            }
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            ThoughtDef quiet = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            if (quiet == null) return;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || !p.Awake() || p.needs == null || p.needs.mood == null) continue;
                Thought_Memory had = p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(quiet);
                if (had != null) had.Renew(); else PitThoughts.Give(p, Thought);
            }
        }
    }
}
