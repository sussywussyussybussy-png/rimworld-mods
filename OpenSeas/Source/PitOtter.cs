// THE OTTER'S PEARL (round 1151). The sea otters of the pearl beds break clams on stones on their chests by day and
// keep the pearls, and they float over to see what a diver has (Curious, PitWays). Once a visit to a layer, each 250
// ticks from PitHunt, by day: a sea otter within three cells of a diver may (one chance in twelve) leave a sea pearl at
// the diver's feet and float off, with a message. Butchered, an otter has one on it one time in three (PitKeepsakes).
// Once per layer map, not saved. ErrorOnce 81224405. Not tested in the game. C# 5.
// HOLDING PAWS (round 1624). Sea otters sleep holding paws so as not to drift apart. Once a visit, by day: when two
// divers stand side by side with a sea otter within three cells of both (one chance in six each 250 ticks), it takes
// one's hand and puts it in the other's ("holding paws", a message). Each thinks better of the other
// (OS_PitThought_OtterPawsWith, +6 opinion for ten days) and is glad of it (OS_PitThought_OtterPaws, +3 for a day).
// Also, the once-a-visit lists are now cleared when another game is loaded, since map ids start again in a new one.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitOtter
    {
        public const string Otter = "Fish_Pit_SeaOtter", Pearl = "OS_SeaPearl";
        public const float Near = 3f, Chance = 1f / 12f, PawsChance = 1f / 6f;
        static readonly HashSet<int> gave = new HashSet<int>();      // layer maps
        static readonly HashSet<int> paws = new HashSet<int>();      // layer maps where two have held paws (round 1624)
        static Game game;                                            // round 1624: the game these lists belong to

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1 || PitBiomes.NightNow()) return;
            if (Current.Game != game) { gave.Clear(); paws.Clear(); game = Current.Game; }
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            if (!paws.Contains(map.uniqueID)) Paws(map, ours, all);
            if (gave.Contains(map.uniqueID)) return;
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

        static bool Free(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && !p.Drafted && !p.InMentalState && p.Awake();
        }

        // round 1624: two divers side by side, an otter close to both: it puts one's hand in the other's
        static void Paws(Map map, IReadOnlyList<Pawn> ours, IReadOnlyList<Pawn> all)
        {
            if (ours.Count < 2) return;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.InMentalState || f.Fish == null || f.Fish.defName != Otter) continue;
                for (int a = 0; a < ours.Count; a++)
                {
                    Pawn p = ours[a];
                    if (!Free(p) || !p.Position.InHorDistOf(f.Position, Near)) continue;
                    for (int b = a + 1; b < ours.Count; b++)
                    {
                        Pawn q = ours[b];
                        if (!Free(q) || !q.Position.InHorDistOf(f.Position, Near) || !q.Position.InHorDistOf(p.Position, 1.5f)) continue;
                        if (!Rand.Chance(PawsChance)) return;
                        paws.Add(map.uniqueID);
                        Hold(p, q);
                        Hold(q, p);
                        MoteMaker.ThrowText(f.DrawPos, map, "holding paws", new Color(0.95f, 0.92f, 0.85f), 3f);
                        Messages.Message("A sea otter floated up between " + p.LabelShort + " and " + q.LabelShort + ", took " + p.LabelShort + "'s hand in its paws and put it in " + q.LabelShort
                            + "'s, the way otters hold paws asleep so as not to drift apart. They held on a while after it had gone.",
                            new LookTargets(new Thing[] { p, q }), MessageTypeDefOf.PositiveEvent, false);
                        return;
                    }
                }
            }
        }

        static void Hold(Pawn p, Pawn other)
        {
            if (p.needs == null || p.needs.mood == null) return;
            ThoughtDef with = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PitThought_OtterPawsWith");
            if (with != null) p.needs.mood.thoughts.memories.TryGainMemory(with, other);
            PitThoughts.Give(p, "OS_PitThought_OtterPaws");
        }
    }
}
