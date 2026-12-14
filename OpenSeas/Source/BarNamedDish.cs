// NAMED ON THE BOARD (14 Dec, backlog 352). The first time a cesspit leviathan's slayer is reviewed at a bar eating one
// of that leviathan's dishes, the bar chalks the dish up under their name ("<slayer>'s <dish>"; kept as
// "Named:<bar id>:<leviathan>:<name>" in PitLeviathans.barServed, saved): they remember it (OS_Bar_DishNamedForMe, +4,
// two days), the bar's name rises by NamedFame, and a message says so. Ever after, every diner served that
// leviathan's dishes there reads the name on the board and asks about it: NamedStars better, and the review calls the
// dish by it. The slayer need not be alive for that. Not at a feast. In the review after the trophy's night.
// ErrorOnce 81241278 (in SushiBar.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarNamedDish
    {
        public const float NamedStars = 0.2f, NamedFame = 1f;
        public const string Thought = "OS_Bar_DishNamedForMe";

        static string NameOnBoard(List<string> served, string pre)
        {
            for (int i = 0; i < served.Count; i++)
                if (served[i] != null && served[i].StartsWith(pre, StringComparison.Ordinal)) return served[i].Substring(pre.Length);
            return null;
        }

        public static float Review(Building_SushiBar bar, Pawn diner, ThingDef dish, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || dish == null) return stars;
            PitLeviathan l = PitLeviathanDishes.Of(dish);
            if (l == null) return stars;
            PitLeviathans g = PitLeviathans.Get;
            if (g == null) return stars;
            if (g.barServed == null) g.barServed = new List<string>();
            string pre = "Named:" + bar.thingIDNumber + ":" + l.Key + ":";
            string named = NameOnBoard(g.barServed, pre);
            if (named == null)
            {
                PitLeviathanRecord r = PitLeviathans.Rec(l.Key);
                if (diner == null || r == null || r.slayerId <= 0 || diner.thingIDNumber != r.slayerId) return stars;
                named = diner.LabelShort;
                g.barServed.Add(pre + named);
                bar.reputation = Mathf.Min(100f, bar.reputation + NamedFame);
                ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
                if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
                why += ", and the bar rubbed out the name on the board and chalked it up again as " + named + "'s " + dish.label;
                Messages.Message(named + ", who slew " + l.Name + ", sat down at " + bar.LabelCap + " to a plate of its " + dish.label + ", and the cook came out, rubbed the name off the board and chalked it up again: " + named + "'s " + dish.label + ". It is called that there now, and everyone who orders it asks why.", new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
                return stars;
            }
            why += ", " + named + "'s " + dish.label + " as the board calls it, and they asked why";
            return stars + NamedStars;
        }
    }
}
