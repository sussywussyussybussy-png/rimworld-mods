// SILT CLOUDS (round 1177). The cesspit's soft floors (pit silt, dark silt) are fine as flour. Each 250 ticks from PitHunt,
// on any layer: a pawn on silt who is fighting hand to hand, has just been hurt, or is fleeing kicks it up into a cloud
// that hangs and blocks sight a few seconds (the game's own blinding smoke, GasType.BlindSmoke, a little of it), with
// "*silt*" over the first of a look. At most a dozen clouds a look. Not saved. ErrorOnce 81224426. Not tested in the
// game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSiltCloud
    {
        public const int Amount = 60, Max = 12, Recent = 250;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1 || map.gasGrid == null) return;
            TerrainDef silt = DefDatabase<TerrainDef>.GetNamedSilentFail(CesspitLayers.Silt), dark = DefDatabase<TerrainDef>.GetNamedSilentFail(CesspitLayers.DarkSilt);
            if (silt == null && dark == null) return;
            int now = Find.TickManager.TicksGame, made = 0;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count && made < Max; i++)
            {
                Pawn p = all[i];
                if (p.Dead || !p.Spawned) continue;
                TerrainDef t = p.Position.GetTerrain(map);
                if (t == null || (t != silt && t != dark)) continue;
                bool stir = p.CurJob != null && (p.CurJob.def == JobDefOf.AttackMelee || p.CurJob.def == JobDefOf.Flee);
                if (!stir && p.mindState != null && now - p.mindState.lastHarmTick < Recent && p.mindState.lastHarmTick > 0) stir = true;
                if (!stir) continue;
                map.gasGrid.AddGas(p.Position, GasType.BlindSmoke, Amount);
                if (made == 0 && p.Position.ShouldSpawnMotesAt(map)) MoteMaker.ThrowText(p.DrawPos, map, "*silt*", new Color(0.78f, 0.74f, 0.64f), 2f);
                made++;
            }
        }
    }
}
