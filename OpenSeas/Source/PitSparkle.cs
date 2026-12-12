// THE SEA SPARKLES (round 1242). The firefly squid already carry their blue lights at night (PitLiveLight). Now, on the
// drowned garden at night, when the squid are out in a swarm (six or more on the layer) a message says so once a
// night ("the garden is sparkling"), "*sparkle*" rises now and then off a squid near a diver, and a diver with three or
// more of them within eight cells "saw the sea sparkle" (OS_PitSeaSparkle, +4, half a day). On the hollow moon, an
// earthshine within eight cells of a diver at night does the same. Every 250 ticks from PitHunt; per layer map, not
// saved. ErrorOnce 81224462. Not tested in the game. C# 5.
//
// THE SEA SPARKLES AT HOME (round 1612). Live firefly squid, glimmer mayflies and earthshine brought up and kept in a
// glass tank (the fish tank, the show tank, the crystal-water case) keep their lights. At night (a sky glow under
// 0.35), a tank with two or more lights in it (a squid or a mayfly is one, an earthshine two) twinkles blue now and
// then, and a colonist awake within five cells and in sight "watched the tank sparkle" (OS_PitThought_TankSparkle,
// +3, half a day). CompTankSparkle, put on every tank but the lumenfish tank when the game starts (PitSparkleSetup),
// every rare tick. ErrorOnce 81237831, 81237832.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSparkle
    {
        public const string Squid = "Fish_Pit_FireflySquid", Earthshine = "Fish_Pit_Earthshine", Thought = "OS_PitSeaSparkle";
        public const int Swarm = 6, Near = 3;
        public const float Range = 8f;
        static readonly HashSet<int> toldMaps = new HashSet<int>();

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return;
            if (!PitBiomes.NightNow()) { toldMaps.Remove(map.uniqueID); return; }
            PitBiome b = PitBiomes.Of(depth);
            if (b == null) return;
            bool garden = b.key == "Garden", moon = b.key == "Hollow";
            if (!garden && !moon) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            if (garden && CesspitFish.Count(map, Squid) < Swarm) return;
            string kind = garden ? Squid : Earthshine;
            List<Pawn> lights = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == kind) lights.Add(f);
            }
            if (lights.Count == 0) return;
            if (garden && !toldMaps.Contains(map.uniqueID))
            {
                toldMaps.Add(map.uniqueID);
                Messages.Message("The firefly squid are out in a swarm tonight: the whole drowned garden is sparkling blue.", new LookTargets(lights[0]), MessageTypeDefOf.PositiveEvent, false);
            }
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || !p.Awake()) continue;
                int near = 0; Pawn one = null;
                for (int j = 0; j < lights.Count; j++)
                    if (lights[j].Position.InHorDistOf(p.Position, Range)) { near++; one = lights[j]; }
                if (near < (garden ? Near : 1)) continue;
                PitThoughts.Give(p, Thought);
                if (one != null && Rand.Chance(0.2f)) MoteMaker.ThrowText(one.DrawPos, map, "*sparkle*", new Color(0.55f, 0.8f, 1f), 2f);
            }
        }

        // ---- at home, in a tank (round 1612)

        public const string Glimmer = "Fish_Pit_GlimmerSquid", TankThought = "OS_PitThought_TankSparkle";
        public const int TankLights = 2;
        public const float TankRange = 5f, Dark = 0.35f;
        static readonly Color Blue = new Color(0.45f, 0.72f, 1f, 0.85f);

        // the lights swimming in this tank: a squid or a mayfly is one, an earthshine two
        public static int Lights(Building_Storage b)
        {
            if (b == null || !b.Spawned) return 0;
            int n = 0;
            List<Thing> fish = LivePens.Fish(b);
            for (int i = 0; i < fish.Count; i++)
            {
                ThingDef f = LiveFish.FishOf(fish[i].def);
                if (f == null) continue;
                if (f.defName == Squid || f.defName == Glimmer) n += fish[i].stackCount;
                else if (f.defName == Earthshine) n += 2 * fish[i].stackCount;
            }
            return n;
        }

        public static void Tank(Building_Storage b)
        {
            if (b == null || !b.Spawned) return;
            Map map = b.Map;
            if (map.skyManager.CurSkyGlow > Dark || Lights(b) < TankLights) return;
            CellRect r = b.OccupiedRect();
            for (int k = 0; k < r.Area + 1; k++)
            {
                if (!Rand.Chance(0.6f)) continue;
                IntVec3 c = r.RandomCell;
                if (!c.ShouldSpawnMotesAt(map)) continue;
                Vector3 at = c.ToVector3Shifted() + new Vector3(Rand.Range(-0.35f, 0.35f), 0f, Rand.Range(-0.3f, 0.3f));
                FleckCreationData f = FleckMaker.GetDataStatic(at, map, FleckDefOf.LightningGlow, Rand.Range(0.4f, 0.7f));
                f.instanceColor = Blue;
                f.velocityAngle = Rand.Range(0, 360);
                f.velocitySpeed = 0.15f;
                map.flecks.CreateFleck(f);
            }
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            bool said = false;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || p.Downed || p.Drafted || !p.Awake() || !p.Position.InHorDistOf(b.Position, TankRange)) continue;
                if (!GenSight.LineOfSight(p.Position, b.Position, map, true)) continue;
                PitThoughts.Give(p, TankThought);
                if (!said && Rand.Chance(0.15f)) { said = true; MoteMaker.ThrowText(b.DrawPos, map, "*sparkle*", new Color(0.55f, 0.8f, 1f), 2f); }
            }
        }
    }

    // on every glass tank but the lumenfish tank (PitSparkleSetup): the lights in it sparkle at night (round 1612)
    public class CompTankSparkle : ThingComp
    {
        public override void CompTickRare()
        {
            base.CompTickRare();
            try { PitSparkle.Tank(parent as Building_Storage); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a tank sparkling: " + e, 81237831); }
        }

        public override string CompInspectStringExtra()
        {
            return PitSparkle.Lights(parent as Building_Storage) >= PitSparkle.TankLights ? "The lights in it sparkle blue at night." : null;
        }
    }

    [StaticConstructorOnStartup]
    public static class PitSparkleSetup
    {
        static PitSparkleSetup()
        {
            try
            {
                foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
                {
                    if (d == null || d.building == null || !LivePens.IsTank(d) || d.defName == "OS_PitLumenTank") continue;
                    if (d.comps == null) d.comps = new List<CompProperties>();
                    d.comps.Add(new CompProperties { compClass = typeof(CompTankSparkle) });
                    if (d.tickerType == TickerType.Never) d.tickerType = TickerType.Rare;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the tanks' sparkle: " + e, 81237832); }
        }
    }
}
