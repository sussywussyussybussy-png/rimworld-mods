// SWALLOWED WHOLE (Swallowed.Belly, from FishPawn.ButcherProducts in FishSwim.cs; OS_SwallowedRing). A fish animal
// that is butchered may have something in its belly. The chance goes with its rarity: one in twenty-five for a
// common fish, then one in twelve, one in six, one in four, and one in three for a legendary one. What is in
// it is by chance: a few coins of silver (most often), a smaller fish of another kind whole (a tenth of its
// own number, at least one), a nugget or two of gold, or, rarest, a ring somebody lost at sea (OS_SwallowedRing).
// A message says what came out of it. A ring kept in a sushi bar's stock ring is given back to the next regular
// who sits down there (SushiBar.cs, RingReturned): it was theirs.
//
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class Swallowed
    {
        public const string RingName = "OS_SwallowedRing";
        static readonly float[] chance = { 0.04f, 0.08f, 0.16f, 0.25f, 0.33f };

        // what came out of this fish's belly, added to what it was butchered into
        public static void Belly(FishPawn fish, Pawn butcher, int rarity, List<Thing> made)
        {
            if (fish == null || made == null) return;
            rarity = Mathf.Clamp(rarity - FishGrade.Common, 0, chance.Length - 1);      // the grade runs 2 (common) to 6 (legendary)
            if (!Rand.Chance(chance[Mathf.Clamp(rarity, 0, chance.Length - 1)])) return;
            Thing found = null;
            string what = null;
            float roll = Rand.Value + rarity * 0.04f;
            if (roll < 0.5f)
            {
                found = ThingMaker.MakeThing(ThingDefOf.Silver);
                found.stackCount = Rand.RangeInclusive(4, 18) * (1 + rarity);
                what = found.stackCount + " silver coins, green with the sea";
            }
            else if (roll < 0.75f)
            {
                List<ThingDef> all = FishTiers.AllFish;
                var smaller = new List<ThingDef>();
                ThingDef own = fish.Fish;
                for (int i = 0; i < all.Count; i++)
                    if (all[i] != null && all[i] != own && own != null && !FishTiers.IsSashimi(all[i]) && all[i].BaseMarketValue <= own.BaseMarketValue) smaller.Add(all[i]);
                if (smaller.Count == 0) return;
                ThingDef d = smaller.RandomElement();
                found = ThingMaker.MakeThing(d);
                int n = 0;
                for (int i = 0; i < made.Count; i++) if (made[i] != null) n += made[i].stackCount;
                found.stackCount = Mathf.Clamp(n / 10, 1, d.stackLimit);
                what = found.stackCount == 1 ? "a " + d.label + ", swallowed whole" : found.stackCount + " " + d.label + ", swallowed whole";
            }
            else if (roll < 0.93f)
            {
                ThingDef gold = DefDatabase<ThingDef>.GetNamedSilentFail("Gold");
                if (gold == null) return;
                found = ThingMaker.MakeThing(gold);
                found.stackCount = Rand.RangeInclusive(1, 3 + rarity);
                what = found.stackCount + " gold, in a little lump";
            }
            else
            {
                ThingDef ring = DefDatabase<ThingDef>.GetNamedSilentFail(RingName);
                if (ring == null) return;
                found = ThingMaker.MakeThing(ring);
                what = "a ring, worn thin, that somebody lost at sea";
            }
            if (found == null) return;
            made.Add(found);
            string name = fish.def != null ? fish.def.label : "fish";
            Messages.Message("Inside the " + name + " was " + what + ".", butcher != null && butcher.Spawned ? new LookTargets(butcher) : LookTargets.Invalid, MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
