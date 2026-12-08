// THE EGG ORCHARD (round 595), a stratum below the unbottom. Every 250 ticks on a cesspit layer, from PitHunt:
//  - HATCHLINGS GROW UP. Nobody knows what the orchard's hatchlings grow into, because they grow into anything: a
//    hatchling that has been on the layer for a quarter of a day turns, all at once, into some other creature of the
//    cesspit, from any layer of it (never a rare visitor). A few of them a dive, at most. What it becomes keeps
//    nobody's hours: it is not on this layer's list, so it slips away like any stray once nobody is watching.
//  - THE EGG MOTHER LAYS. While the orchard's rare visitor is on the layer, every hour or so a few new hatchlings come
//    out beside her, while there are not too many already.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitOrchard
    {
        public const string Key = "Orchard", Hatchling = "Fish_Pit_Hatchling", Mother = "Fish_Pit_EggMother";
        public const int GrowAfter = 15000, MostGrown = 4, LayEvery = 2500, MostHatchlings = 20;
        public const float Told = 20f;

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            int now = Find.TickManager.TicksGame;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            var hatchlings = new List<FishPawn>();
            FishPawn mother = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                if (f.Fish.defName == Hatchling && !f.Downed) hatchlings.Add(f);
                else if (f.Fish.defName == Mother) mother = f;
            }
            for (int i = 0; i < hatchlings.Count; i++) Grow(hatchlings[i], now, mem);
            if (mother != null && now % LayEvery < 250 && hatchlings.Count < MostHatchlings) Lay(mother);
        }

        static void Grow(FishPawn f, int now, PitMapMemory mem)
        {
            int since;
            if (!mem.hatched.TryGetValue(f.thingIDNumber, out since)) { mem.hatched[f.thingIDNumber] = now; return; }
            if (mem.grown >= MostGrown || now - since < GrowAfter) return;
            string into = Into();
            Pawn adult = into == null ? null : PitTricks.Make(into);
            if (adult == null) return;
            Map map = f.Map;
            IntVec3 at = f.Position;
            mem.hatched.Remove(f.thingIDNumber);
            mem.grown++;
            f.Destroy(DestroyMode.Vanish);
            GenSpawn.Spawn(adult, at, map, Rot4.Random);
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int j = 0; j < ours.Count; j++)
                if (ours[j].Position.InHorDistOf(at, Told))
                {
                    Messages.Message("A hatchling in the egg orchard has grown up, all at once, into " + Find.ActiveLanguageWorker.WithIndefiniteArticle(adult.def.label) + ". So that is what they become; or one of the things.",
                        new LookTargets(adult), MessageTypeDefOf.NeutralEvent, false);
                    break;
                }
        }

        // anything from any layer's day or night list, but not a hatchling again and never a rare visitor
        static string Into()
        {
            var kinds = new List<string>();
            List<PitBiome> bs = PitBiomes.All;
            for (int i = 0; i < bs.Count; i++)
            {
                Add(kinds, bs[i].day);
                Add(kinds, bs[i].night);
            }
            return kinds.Count == 0 ? null : kinds.RandomElement();
        }

        static void Add(List<string> kinds, string[] list)
        {
            if (list == null) return;
            for (int i = 0; i < list.Length; i++)
            {
                string k = list[i];
                if (k == Hatchling || PitBiomes.IsRare(k) || kinds.Contains(k)) continue;
                kinds.Add(k);
            }
        }

        static void Lay(FishPawn mother)
        {
            Map map = mother.Map;
            int n = Rand.RangeInclusive(1, 3);
            for (int i = 0; i < n; i++)
            {
                IntVec3 at;
                if (!CellFinder.TryFindRandomReachableNearbyCell(mother.Position, map, 4, TraverseParms.For(TraverseMode.PassDoors), c => c.Standable(map), null, out at)) continue;
                Pawn h = PitTricks.Make(Hatchling);
                if (h != null) GenSpawn.Spawn(h, at, map, Rot4.Random);
            }
        }
    }
}
