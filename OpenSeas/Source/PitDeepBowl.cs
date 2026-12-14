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
//
// THE SLAYER'S BOWL (14 Dec, backlog 355). A diner served any bowl of it (of three leviathans or fewer, at any bar) who
// struck the last blow on one of the leviathans whose bones went into it tastes which fat is theirs: SlayerStars more,
// whatever else, a line in the review naming it, and a good memory (OS_Bar_SlayersBowl, +4, a day). If they slew more
// than one that went in, the review names all of them, but the stars are the same. The first time, a message.
// ErrorOnce 81241290.
//
// THE STOCK POT THAT NEVER EMPTIES (14 Dec, backlog 358). The pit counter keeps a master stock going
// (PitLeviathans.masterStock, saved): the bones of every leviathan in a bowl that is served go into it, once each, in
// the order they went in, and every bowl after that remembers all of them, so a bowl made from one leviathan's bones
// counts every leviathan in the pot, for the bowl of the deep, the first tastes and the slayer's bowl alike. A
// leviathan going in for the first time: a message. Once Legend have gone in, every bowl is the legendary stock:
// LegendStars more (and, carried up, Up of that), and the review says how many it remembers. The first time, a message.
// ErrorOnce 81241300.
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
        public const float DeepChance = 0.4f, FullStars = 0.6f, ThinStars = 0.15f, Up = 0.5f, SlayerStars = 0.25f;
        public const int Needs = 3, Legend = 5;
        public const float LegendStars = 0.3f;
        public const string SlayerThought = "OS_Bar_SlayersBowl";
        static bool told, upTold, slayerTold, legendTold;

        public static float Serve(Building_SushiBar bar, Pawn diner, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || diner == null) return stars;
            bool up = bar.def.defName != PitBar.BarDef;                                    // carried up out of the pit to another bar
            Thing b = bar.InReach(BowlDef);
            if (b == null || !Rand.Chance(DeepChance)) return stars;
            List<PitLeviathan> on = PitLeviathanDishes.OnBoard(b);
            string pot = "";
            try { on = Pot(bar, on, ref pot); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stock pot that never empties: " + e, 81241300); }
            on = PitLeviathanDishes.InSlainOrder(on);
            Thing one = b.stackCount > 1 ? b.SplitOff(1) : b;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            string first = "";
            try { FirstTaste(bar, on, ref first); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the leviathan stock's first taste: " + e, 81241283); }
            float k = up ? Up : 1f;
            float mine = 0f;
            if (on.Count >= Legend)
            {
                mine += LegendStars * k;
                first += "; the legendary stock, the pit counter's pot that has never been emptied, " + on.Count + " leviathans deep: you can taste every one of them, one after another, like reading a list of the dead";
                if (!legendTold)
                {
                    legendTold = true;
                    Messages.Message("The pit counter's master stock now remembers " + on.Count + " leviathans: " + PitLeviathanDishes.Names(PitLeviathanDishes.InSlainOrder(on)) + ". " + diner.LabelShort + " was brought a bowl of it, and the counter went quiet. It is legendary now: every bowl from the pot is better, wherever it is served, and people will talk about it as long as the pot is kept going.",
                        new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            first += pot;
            try { mine = Slayer(diner, on, ref first); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the slayer's bowl: " + e, 81241290); }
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
                return stars + ThinStars * k + mine;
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
            return stars + FullStars * k + mine;
        }

        // ---- the stock pot that never empties: the bowl's bones go into the master stock, and the bowl remembers it all
        // what a bowl remembers, the master stock with it (THE PATIENT'S BOWL, PitPatientsBowl.cs, uses it at a sickbed)
        public static List<PitLeviathan> Remembers(Thing bowl, Thing at)
        {
            List<PitLeviathan> on = PitLeviathanDishes.OnBoard(bowl);
            string unused = "";
            try { on = Pot(at, on, ref unused); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stock pot that never empties: " + e, 81241300); }
            return PitLeviathanDishes.InSlainOrder(on);
        }

        static List<PitLeviathan> Pot(Thing bar, List<PitLeviathan> on, ref string why)
        {
            PitLeviathans g = PitLeviathans.Get;
            if (g == null) return on;
            if (g.masterStock == null) g.masterStock = new List<string>();
            List<PitLeviathan> added = new List<PitLeviathan>();
            for (int i = 0; i < on.Count; i++)
                if (!g.masterStock.Contains(on[i].Key)) { g.masterStock.Add(on[i].Key); added.Add(on[i]); }
            List<PitLeviathan> all = new List<PitLeviathan>();
            for (int i = 0; i < g.masterStock.Count; i++)
                for (int k = 0; k < PitLeviathan.All.Count; k++)
                    if (PitLeviathan.All[k].Key == g.masterStock[i] && !all.Contains(PitLeviathan.All[k])) all.Add(PitLeviathan.All[k]);
            int remembered = all.Count - on.Count;
            if (remembered > 0) why += "; and it remembered " + remembered + " more, from the pot at the pit counter that has never been emptied";
            if (added.Count > 0 && all.Count > 1)
                Messages.Message("The bones of " + PitLeviathanDishes.Names(added) + " have gone into the pit counter's master stock, which is never emptied: every bowl of it now remembers " + all.Count + " leviathans" + (all.Count >= Legend ? "." : ", and after " + Legend + " it will be legendary."),
                    new LookTargets(bar), MessageTypeDefOf.NeutralEvent, false);
            return all;
        }

        // ---- the slayer's bowl: the diner struck the last blow on one of the leviathans in it
        static float Slayer(Pawn diner, List<PitLeviathan> on, ref string why)
        {
            if (on == null || on.Count == 0) return 0f;
            List<PitLeviathan> theirs = new List<PitLeviathan>();
            for (int i = 0; i < on.Count; i++)
            {
                PitLeviathanRecord r = PitLeviathans.Rec(on[i].Key);
                if (r != null && r.slayerId > 0 && r.slayerId == diner.thingIDNumber) theirs.Add(on[i]);
            }
            if (theirs.Count == 0) return 0f;
            string names = PitLeviathanDishes.Names(theirs);
            why += "; and " + diner.LabelShort + " tasted which fat was " + names + "'s, " + (theirs.Count == 1 ? "the one" : "the ones") + " they slew, and said nothing, and finished the bowl";
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(SlayerThought);
            if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
            if (!slayerTold)
            {
                slayerTold = true;
                Messages.Message(diner.LabelShort + " was brought a bowl of the leviathan stock with the bones of " + names + " in it, which they slew themselves, and the people at the counter saw them stop with the spoon halfway, and taste again, and know it: that fat on the top, that one there, was " + (theirs.Count == 1 ? "its" : "theirs") + ". They finished the bowl and said nothing about it. Everyone else did.",
                    new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
            }
            return SlayerStars;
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
