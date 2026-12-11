// THE SEA SPARKLES (round 1242). The firefly squid already carry their blue lights at night (PitLiveLight). Now, on the
// drowned garden at night, when the squid are out in a swarm (six or more on the layer) a message says so once a
// night ("the garden is sparkling"), "*sparkle*" rises now and then off a squid near a diver, and a diver with three or
// more of them within eight cells "saw the sea sparkle" (OS_PitSeaSparkle, +4, half a day). On the hollow moon, an
// earthshine within eight cells of a diver at night does the same. Every 250 ticks from PitHunt; per layer map, not
// saved. ErrorOnce 81224462. Not tested in the game. C# 5.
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
    }
}
