// THE SEXTONS TIDY THE HALL (round 589). At night on the drowned hall, the sexton crabs carry off the carcasses lying
// near them (not people's bodies), while nobody is looking, to one heap somewhere on the layer: the hall is always clean
// in the morning, and a diver who goes looking finds where it all went. Every 2000 ticks or so on a cesspit layer, from
// PitHunt. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitTidy
    {
        public const string Sexton = "Fish_Pit_Sexton";
        public const float Reach = 8f, Unseen = 16f;

        static readonly Dictionary<int, IntVec3> heap = new Dictionary<int, IntVec3>();
        static readonly HashSet<int> told = new HashSet<int>();

        public static void Tick(Map map)
        {
            if (Find.TickManager.TicksGame % 2000 >= 250) return;
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != "Hall" || !PitBiomes.NightNow()) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            List<Thing> corpses = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            if (corpses.Count == 0) return;
            IntVec3 pile;
            if (!heap.TryGetValue(map.uniqueID, out pile))
            {
                if (!CellFinder.TryFindRandomCell(map, delegate(IntVec3 c) { return CesspitFish.Swims(c, map) && c.Standable(map); }, out pile)) return;
                heap[map.uniqueID] = pile;
            }
            int moved = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn s = all[i] as FishPawn;
                if (s == null || s.Dead || s.Downed || !s.Spawned || s.Fish == null || s.Fish.defName != Sexton) continue;
                for (int k = corpses.Count - 1; k >= 0; k--)
                {
                    Corpse c = corpses[k] as Corpse;
                    if (c == null || !c.Spawned || c.InnerPawn == null || c.InnerPawn.RaceProps == null || c.InnerPawn.RaceProps.Humanlike) continue;
                    if (!c.Position.InHorDistOf(s.Position, Reach) || c.Position.InHorDistOf(pile, 3f)) continue;
                    bool seen = false;
                    for (int j = 0; j < ours.Count && !seen; j++)
                        if (ours[j].Position.InHorDistOf(c.Position, Unseen) || ours[j].Position.InHorDistOf(s.Position, Unseen)) seen = true;
                    if (seen) continue;
                    c.DeSpawn();
                    if (!GenPlace.TryPlaceThing(c, pile, map, ThingPlaceMode.Near)) { c.Destroy(); continue; }
                    moved++;
                    break;      // one carcass per sexton at a time
                }
            }
            if (moved > 0 && ours.Count > 0 && !told.Contains(map.uniqueID))
            {
                told.Add(map.uniqueID);
                Messages.Message("Something is tidying the drowned hall in the dark: carcasses are gone from where they fell. A diver who went looking might find where they went.", MessageTypeDefOf.NeutralEvent, false);
            }
        }
    }
}
