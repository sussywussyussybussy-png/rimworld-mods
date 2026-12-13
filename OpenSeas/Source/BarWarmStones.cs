// WARM STONES (13 Dec, backlog 312). On a cold evening (from five in the afternoon to the small hours) with the warming
// pot lit in a bar's reach (Building_SushiBar.WarmingPot, which is only lit on a cold day), the first diner seated out
// of doors who would feel the cold has the host set stones in the pot's fire and wrap them in cloth for the outdoor
// seats. It takes two logs' worth of the pot's own fuel (StoneFuel), once an evening a bar. For the rest of that
// evening no diner seated out of doors minds the cold, however cold it is, as with the winter brazier ("warm on hot
// stones wrapped in cloth"), and a message says so when the stones go in. A pot with less than two logs in it cannot
// spare them. At either bar. Kept while the game is (not saved: at worst a reload heats the stones again). ErrorOnce
// 81241257 (in SushiBar.cs). Not tested in the game.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarWarmStones
    {
        public const float StoneFuel = 2f;
        public const int EveningFrom = 17, NightTo = 5;
        static readonly Dictionary<int, int> heated = new Dictionary<int, int>();      // bar id -> the evening the stones went in

        // the evening a time belongs to: the small hours count with the evening before
        static int Evening(Map map)
        {
            int h = GenLocalDate.HourOfDay(map);
            return h < NightTo ? GenDate.DaysPassed - 1 : GenDate.DaysPassed;
        }

        static bool IsEvening(Map map)
        {
            int h = GenLocalDate.HourOfDay(map);
            return h >= EveningFrom || h < NightTo;
        }

        // asked only for a diner seated out of doors who would be cold: true if the stones are warm for them
        public static bool Warm(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned || !IsEvening(bar.Map)) return false;
            int eve = Evening(bar.Map), had;
            if (heated.TryGetValue(bar.thingIDNumber, out had) && had == eve) return true;
            Thing pot = bar.WarmingPot;
            if (pot == null) return false;
            CompRefuelable fuel = pot.TryGetComp<CompRefuelable>();
            if (fuel != null)
            {
                if (fuel.Fuel < StoneFuel) return false;
                fuel.ConsumeFuel(StoneFuel);
            }
            heated[bar.thingIDNumber] = eve;
            Messages.Message("A cold evening at " + bar.Label + ": the host has set stones in the warming pot's fire and wrapped them in cloth for the outdoor seats. Diners sat out of doors will not mind the cold tonight.", new LookTargets(pot), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }
    }
}
