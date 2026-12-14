// TAR POOLS HOLD ON (round 1143). The tar pools of the tar pits and the tar bone beds (OS_PitTar, a mud made
// over) were only slow ground. Every 250 ticks on a cesspit layer, from PitHunt: anything standing in tar that does
// not fly gets "stuck in tar" (OS_PitTarStuck: moving halved, wearing off about twenty seconds after it gets out), and
// a diver newly stuck has "stuck!" over them. A creature that wanders into a pool is stuck there the same way, slow
// enough to be caught or speared. ErrorOnce 81224398. Not tested in the game. C# 5.
// 14 Dec: not the Pitch Wyrm, which lives in it, nor anybody with its pitch skin on them (PitPitchWyrm.cs).
// Round 1597: whatever is stuck draws the basilosaurus, which takes it and eats it without looking up (PitBasilosaurus.cs).
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitTarPools
    {
        public const string Tar = "OS_PitTar", Stuck = "OS_PitTarStuck";

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            TerrainDef tar = DefDatabase<TerrainDef>.GetNamedSilentFail(Tar);
            HediffDef stuck = DefDatabase<HediffDef>.GetNamedSilentFail(Stuck);
            if (tar == null || stuck == null) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || !p.Spawned || p.health == null || p.Flying) continue;
                if (p.Position.GetTerrain(map) != tar) continue;
                if (PitchWyrm.IsWyrm(p) || PitchWyrm.PitchSkin(p)) continue;      // the Pitch Wyrm lives in it; a pitch skin sheds it (PitPitchWyrm.cs)
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(stuck);
                if (had != null)
                {
                    HediffComp_Disappears d = had.TryGetComp<HediffComp_Disappears>();
                    if (d != null) d.ticksToDisappear = Mathf.Max(d.ticksToDisappear, 1250);
                    continue;
                }
                p.health.AddHediff(stuck);
                if (p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike)
                    MoteMaker.ThrowText(p.DrawPos, map, "stuck!", new Color(0.55f, 0.45f, 0.35f), 2.5f);
            }
        }
    }
}
