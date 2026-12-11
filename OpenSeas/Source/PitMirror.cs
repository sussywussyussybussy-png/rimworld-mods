// THE MIRROR FLOOR'S REFLECTIONS (round 1163). "The floor shines like a mirror, and every diver walks on their own
// reflection." Each 250 ticks from PitHunt, on the mirror floor biome:
//  - A diver standing on the mirror floor (OS_PitMirror) may (one chance in forty a look) see their reflection a moment
//    late: it looks up after they have looked down. Once a visit each, with a message and "my reflection was late" (-1).
//  - The pale sole is the one thing there with no reflection: the first time a diver comes within two cells of one on
//    the mirror floor, "*no reflection*" over it and a message, once a visit to the layer.
// Per layer map, not saved. ErrorOnce 81224415. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitMirror
    {
        public const string Place = "Mirror", Floor = "OS_PitMirror", Sole = "Fish_Pit_PaleSole", Thought = "OS_PitThought_LateReflection";
        public const float Chance = 1f / 40f, SoleNear = 2f;
        static readonly HashSet<string> late = new HashSet<string>();   // map id / pawn id
        static readonly HashSet<int> soleSeen = new HashSet<int>();    // layer maps
        static readonly Color Silver = new Color(0.86f, 0.88f, 0.92f);

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            TerrainDef mirror = DefDatabase<TerrainDef>.GetNamedSilentFail(Floor);
            if (mirror == null) return;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || p.Downed || !p.Awake() || p.Position.GetTerrain(map) != mirror) continue;
                string key = map.uniqueID + "/" + p.thingIDNumber;
                if (late.Contains(key) || !Rand.Chance(Chance)) continue;
                late.Add(key);
                MoteMaker.ThrowText(p.DrawPos, map, "*late*", Silver, 3f);
                Messages.Message(p.LabelShort + " looked down at the mirror floor, and their reflection looked up a moment after they did.",
                    new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                PitThoughts.Give(p, Thought);
            }
            if (soleSeen.Contains(map.uniqueID)) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Fish == null || f.Fish.defName != Sole || f.Position.GetTerrain(map) != mirror) continue;
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn p = ours[j];
                    if (p.Dead || !p.Position.InHorDistOf(f.Position, SoleNear)) continue;
                    soleSeen.Add(map.uniqueID);
                    MoteMaker.ThrowText(f.DrawPos, map, "*no reflection*", Silver, 3f);
                    Messages.Message("A pale sole slides past " + p.LabelShort + " over the mirror floor, and the floor under it shows nothing at all.",
                        new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
                    return;
                }
            }
        }
    }
}
