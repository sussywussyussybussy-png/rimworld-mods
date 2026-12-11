// THE OTTER'S PEARL (round 1151). The sea otters of the pearl beds break clams on stones on their chests by day and
// keep the pearls, and they float over to see what a diver has (Curious, PitWays). Once a visit to a layer, each 250
// ticks from PitHunt, by day: a sea otter within three cells of a diver may (one chance in twelve) leave a sea pearl at
// the diver's feet and float off, with a message. Butchered, an otter has one on it one time in three (PitKeepsakes).
// Once per layer map, not saved. ErrorOnce 81224405. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitOtter
    {
        public const string Otter = "Fish_Pit_SeaOtter", Pearl = "OS_SeaPearl";
        public const float Near = 3f, Chance = 1f / 12f;
        static readonly HashSet<int> gave = new HashSet<int>();      // layer maps

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1 || gave.Contains(map.uniqueID) || PitBiomes.NightNow()) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.InMentalState || f.Fish == null || f.Fish.defName != Otter) continue;
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn p = ours[j];
                    if (p.Dead || !p.Position.InHorDistOf(f.Position, Near) || !Rand.Chance(Chance)) continue;
                    ThingDef pearl = DefDatabase<ThingDef>.GetNamedSilentFail(Pearl);
                    if (pearl == null) return;
                    gave.Add(map.uniqueID);
                    Thing t = ThingMaker.MakeThing(pearl);
                    GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
                    MoteMaker.ThrowText(f.DrawPos, map, "a gift", new Color(0.95f, 0.92f, 0.85f), 2.5f);
                    Messages.Message("A sea otter has floated up to " + p.LabelShort + ", looked at them for a long moment, and left a pearl at their feet. Then it was off.",
                        new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
            }
        }
    }
}
