// THE BOWL OF THE DEEP (13 Dec, backlog 348). A stock from the bones of three different leviathans, simmered a day at
// the pit counter (OS_PitMake_DeepBowl: three helpings of leviathan, a tenth of a portion each, make six bowls of
// OS_PitDeepBowl, which remember what went in). At the pit bar (and, carried up, at any other: below), a diner served while a bowl is in the bar's reach
// is brought one (DeepChance), not at a feast, the bowl used up: if the bones of Needs different leviathans went into
// it, it is the bowl of the deep, FullStars better, and the diner is warmed, numbed and steadied all at once for a day
// (OS_PitDeepBowlWarmth: pain x0.7, comfortable down to 10 degrees colder, a little further from breaking); the first
// time, a message. If fewer went in, it is only a good stock, ThinStars, and the review says it wants three. The review
// names the leviathans in the order they fell. ErrorOnce 81241253 (in SushiBar.cs). Not tested in the game.
//
// THE LEVIATHAN STOCK (14 Dec, backlog 351). Any bowl of it, of three leviathans or of one, counts as a dish of each
// leviathan whose bones went into it for that bar's first-serving fame: for each one the bar has never served a dish
// of, the bar's name rises by PitLeviathanDishes.FirstFame, once, the same "<bar id>:<leviathan>" key in
// PitLeviathans.barServed that the leviathan's own dishes use (so a dish of it served later gives no first fame again,
// and a stock served after the dish gives none either). One message naming all of them. ErrorOnce 81241283.
//
// THE STOCK CARRIED UP (14 Dec, backlog 353). A bowl of it carried up out of the pit to any other sushi bar, in that
// bar's reach, is served there too, the same chance: Up of the stars it has at the pit bar (the warmth the same), the
// review says it was carried up out of the pit, and the first taste of each leviathan in it counts at that bar as well.
// The first time, a message: the diners there ask where it came from.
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
        public const float DeepChance = 0.4f, FullStars = 0.6f, ThinStars = 0.15f, Up = 0.5f;
        public const int Needs = 3;
        static bool told, upTold;

        public static float Serve(Building_SushiBar bar, Pawn diner, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || diner == null) return stars;
            bool up = bar.def.defName != PitBar.BarDef;                                    // carried up out of the pit to another bar
            Thing b = bar.InReach(BowlDef);
            if (b == null || !Rand.Chance(DeepChance)) return stars;
            List<PitLeviathan> on = PitLeviathanDishes.InSlainOrder(PitLeviathanDishes.OnBoard(b));
            Thing one = b.stackCount > 1 ? b.SplitOff(1) : b;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            string first = "";
            try { FirstTaste(bar, on, ref first); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the leviathan stock's first taste: " + e, 81241283); }
            float k = up ? Up : 1f;
            if (up)
            {
                first = ", carried up out of the pit to be served here" + first;
                if (!upTold)
                {
                    upTold = true;
                    Messages.Message("A bowl of the pit bar's leviathan stock, carried up out of the cesspit, was served at " + bar.Label + " to " + diner.LabelShort + ", and everyone at the counter wanted to know where it had come from. Not as good as at the bottom of the pit, they say, where it was made; but nobody up here has tasted anything like it.", new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            if (on.Count < Needs)
            {
                why += ", and a bowl of leviathan stock, of " + (on.Count == 0 ? "bones nobody could name" : "the bones of " + PitLeviathanDishes.Names(on) + " only") + ": good, but not the bowl of the deep, which wants three" + first;
                return stars + ThinStars * k;
            }
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(WarmthDef);
            if (h != null && diner.health != null)
            {
                Hediff had = diner.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) diner.health.RemoveHediff(had);
                diner.health.AddHediff(h);
            }
            why += ", and the bowl of the deep, a stock of the bones of " + PitLeviathanDishes.Names(on) + " simmered a day at the pit counter, three fats on it that would not run together: it warmed, and numbed, and steadied, all at once" + first;
            if (!told && !up)
            {
                told = true;
                Messages.Message(diner.LabelShort + " was brought the bowl of the deep at " + bar.Label + ": a stock of the bones of " + PitLeviathanDishes.Names(on) + ", simmered a day at the pit counter, amber, with three colours of fat on it that would not run together. One bowl, and the cold went out of them, and the aches, and the shake in their hands, all at once. It will last them the day.", new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
            }
            return stars + FullStars * k;
        }

        // ---- the leviathan stock: the first taste of each leviathan this bar has given anyone
        static void FirstTaste(Building_SushiBar bar, List<PitLeviathan> on, ref string why)
        {
            PitLeviathans g = PitLeviathans.Get;
            if (g == null || on == null || on.Count == 0) return;
            if (g.barServed == null) g.barServed = new List<string>();
            List<PitLeviathan> fresh = new List<PitLeviathan>();
            for (int i = 0; i < on.Count; i++)
            {
                string k = bar.thingIDNumber + ":" + on[i].Key;
                if (g.barServed.Contains(k)) continue;
                g.barServed.Add(k);
                fresh.Add(on[i]);
            }
            if (fresh.Count == 0) return;
            float fame = PitLeviathanDishes.FirstFame * fresh.Count;
            bar.reputation = Mathf.Min(100f, bar.reputation + fame);
            string names = PitLeviathanDishes.Names(fresh);
            why += "; and it was the first taste of " + names + " this bar has given anyone, if only in a stock";
            Messages.Message(bar.LabelCap + " has given its first taste of " + names + ", if only in a bowl of stock from the bones: nobody at another bar in the world could say the same. Word goes round: its name rises by " + fame.ToString("0") + ".",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
