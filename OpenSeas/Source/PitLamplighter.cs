// THE LAMPLIGHTER'S ROUND (round 1169). The sunken city's lamplighter octopus carries its lamps along the streets at night
// (its moving light is PitLiveLight's); now it leaves them lit behind it. Each 250 ticks from PitHunt, on the sunken city
// at night: a lamplighter octopus beside a standing wall (not natural rock) may (one look in four) light a window there:
// a warm glow (OS_PitCityLamp) that stays where it is, "*lit*", unless there is a lamp within four cells already; at most
// fourteen on the layer. The first one lit on a visit gets a message. At dawn every window goes dark again.
// Per layer map, not saved (the lamps are things on the map, cleared by def). ErrorOnce 81224421. Not tested in the
// game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitLamplighter
    {
        public const string Place = "City", Octopus = "Fish_Pit_LamplighterOctopus", Lamp = "OS_PitCityLamp";
        public const float Chance = 0.25f, Apart = 4f;
        public const int Max = 14;
        static readonly HashSet<int> told = new HashSet<int>();     // layer maps

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            ThingDef lampDef = DefDatabase<ThingDef>.GetNamedSilentFail(Lamp);
            if (lampDef == null) return;
            List<Thing> lamps = map.listerThings.ThingsOfDef(lampDef);
            if (!PitBiomes.NightNow())
            {
                for (int i = lamps.Count - 1; i >= 0; i--) if (!lamps[i].Destroyed) lamps[i].Destroy();
                return;
            }
            if (lamps.Count >= Max) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != Octopus || !BesideWall(f.Position, map)) continue;
                if (!Rand.Chance(Chance) || Near(lamps, f.Position)) continue;
                GenSpawn.Spawn(lampDef, f.Position, map);
                MoteMaker.ThrowText(f.DrawPos, map, "*lit*", new Color(1f, 0.84f, 0.55f), 2.5f);
                if (!told.Contains(map.uniqueID) && map.mapPawns.FreeColonistsSpawnedCount > 0)
                {
                    told.Add(map.uniqueID);
                    Messages.Message("The lamplighter octopus is going along the sunken city's streets, and behind it, one by one, the windows are lit.",
                        new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
                }
                return;
            }
        }

        static bool BesideWall(IntVec3 at, Map map)
        {
            for (int k = 0; k < 4; k++)
            {
                IntVec3 c = at + GenAdj.CardinalDirections[k];
                if (!c.InBounds(map)) continue;
                Building e = c.GetEdifice(map);
                if (e != null && e.def.passability == Traversability.Impassable && e.def.building != null && !e.def.building.isNaturalRock) return true;
            }
            return false;
        }

        static bool Near(List<Thing> lamps, IntVec3 at)
        {
            for (int i = 0; i < lamps.Count; i++) if (lamps[i].Position.InHorDistOf(at, Apart)) return true;
            return false;
        }
    }
}
