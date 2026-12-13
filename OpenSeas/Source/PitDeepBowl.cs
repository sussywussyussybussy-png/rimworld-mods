// THE BOWL OF THE DEEP (13 Dec, backlog 348). A stock from the bones of three different leviathans, simmered a day at
// the pit counter (OS_PitMake_DeepBowl: three helpings of leviathan, a tenth of a portion each, make six bowls of
// OS_PitDeepBowl, which remember what went in). At the pit bar only, a diner served while a bowl is in the bar's reach
// is brought one (DeepChance), not at a feast, the bowl used up: if the bones of Needs different leviathans went into
// it, it is the bowl of the deep, FullStars better, and the diner is warmed, numbed and steadied all at once for a day
// (OS_PitDeepBowlWarmth: pain x0.7, comfortable down to 10 degrees colder, a little further from breaking); the first
// time, a message. If fewer went in, it is only a good stock, ThinStars, and the review says it wants three. The review
// names the leviathans in the order they fell. ErrorOnce 81241253 (in SushiBar.cs). Not tested in the game.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitDeepBowl
    {
        public const string BowlDef = "OS_PitDeepBowl", WarmthDef = "OS_PitDeepBowlWarmth";
        public const float DeepChance = 0.4f, FullStars = 0.6f, ThinStars = 0.15f;
        public const int Needs = 3;
        static bool told;

        public static float Serve(Building_SushiBar bar, Pawn diner, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || diner == null || bar.def.defName != PitBar.BarDef) return stars;
            Thing b = bar.InReach(BowlDef);
            if (b == null || !Rand.Chance(DeepChance)) return stars;
            List<PitLeviathan> on = PitLeviathanDishes.InSlainOrder(PitLeviathanDishes.OnBoard(b));
            Thing one = b.stackCount > 1 ? b.SplitOff(1) : b;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            if (on.Count < Needs)
            {
                why += ", and a bowl of leviathan stock, of " + (on.Count == 0 ? "bones nobody could name" : "the bones of " + PitLeviathanDishes.Names(on) + " only") + ": good, but not the bowl of the deep, which wants three";
                return stars + ThinStars;
            }
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(WarmthDef);
            if (h != null && diner.health != null)
            {
                Hediff had = diner.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) diner.health.RemoveHediff(had);
                diner.health.AddHediff(h);
            }
            why += ", and the bowl of the deep, a stock of the bones of " + PitLeviathanDishes.Names(on) + " simmered a day at the pit counter, three fats on it that would not run together: it warmed, and numbed, and steadied, all at once";
            if (!told)
            {
                told = true;
                Messages.Message(diner.LabelShort + " was brought the bowl of the deep at " + bar.Label + ": a stock of the bones of " + PitLeviathanDishes.Names(on) + ", simmered a day at the pit counter, amber, with three colours of fat on it that would not run together. One bowl, and the cold went out of them, and the aches, and the shake in their hands, all at once. It will last them the day.", new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
            }
            return stars + FullStars;
        }
    }
}
