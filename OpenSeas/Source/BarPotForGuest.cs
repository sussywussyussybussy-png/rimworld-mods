// THE POT FOR A GUEST (13 Dec, backlog 311). On a freezing evening (out of doors under Freezing, nought degrees) with
// the warming pot lit in a bar's reach (Building_SushiBar.WarmingPot), the first regular served that evening at that bar
// came in cold, and is sat nearest the pot and given the first flask out of it: PotStars better, the review says so,
// and they remember the bar on a cold night (OS_Bar_PotForAGuest, +3, two days). Once an evening a bar. At either bar,
// not at a feast. Kept while the game is (not saved: at worst a reload gives one more flask). ErrorOnce 81241254 (in
// SushiBar.cs). Not tested in the game.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarPotForGuest
    {
        public const string Thought = "OS_Bar_PotForAGuest";
        public const float Freezing = 0f, PotStars = 0.25f;
        static readonly Dictionary<int, int> given = new Dictionary<int, int>();       // bar id -> the day the first flask went

        public static float FirstFlask(Building_SushiBar bar, Pawn diner, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || diner == null || !Regulars.Is(diner)) return stars;
            if (bar.Map.mapTemperature.OutdoorTemp >= Freezing) return stars;
            Thing pot = bar.WarmingPot;
            if (pot == null) return stars;
            int day = GenDate.DaysPassed, had;
            if (given.TryGetValue(bar.thingIDNumber, out had) && had == day) return stars;
            given[bar.thingIDNumber] = day;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
            why += ", and " + diner.LabelShort + ", a regular come in out of the frost, was sat nearest the warming pot and given the first flask out of it";
            return stars + PotStars;
        }
    }
}
