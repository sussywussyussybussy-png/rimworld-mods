// THE HALL OF THE DEEP (13 Dec, backlog 349). Each cesspit leviathan leaves one thing for a bar's wall (the Lantern
// Thief's lure, the Grotto Bull's tusks, the Ironfoot's door, the living amber, the Wreck-Borer's blades, the Lash
// Viper's head, the Steeple Crab's bell, the Old Jaw's helmet, the Listener's ear), and each does something of its own.
// Three or more of them in one bar's reach make it a hall of the deep: every diner reviewed there thinks HallStars
// better of it, and HallEach more for every one past three, and the review counts them. The first time a bar shows
// each new number from three up, its name rises by HallFame ("Hall:<bar id>:<n>" in PitLeviathans.barServed, saved)
// and a message says so; all of them at once, the whole deep, raises it by WholeFame more, once. In the review before the
// Old Jaw's helmet, so the helmet's floor for critics still holds; not at a feast. ErrorOnce 81241271 (in SushiBar.cs)
// and 81241272 (the bar's text). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarHallOfTheDeep
    {
        public const float HallStars = 0.3f, HallEach = 0.1f, HallFame = 1f, WholeFame = 3f;
        public const int HallFrom = 3;
        static readonly string[] trophies =
        {
            PitLeviathanDishes.LureDef, PitLeviathanDishes.TusksDef, PitLeviathanDishes.OperculumDef, PitLeviathanDishes.LivingAmberDef,
            PitLeviathanDishes.BladesDef, PitLeviathanDishes.ViperHeadDef, PitLeviathanDishes.SteepleBellDef, PitLeviathanDishes.JawHelmDef,
            PitLeviathanDishes.ListenerEarDef, PitLeviathanDishes.ZodiacChartDef, PitLeviathanDishes.OtherFaceDef
        };

        public static int Count(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned) return 0;
            int n = 0;
            for (int i = 0; i < trophies.Length; i++) if (bar.InReach(trophies[i]) != null) n++;
            return n;
        }

        public static float Bonus(int n) { return n < HallFrom ? 0f : HallStars + HallEach * (n - HallFrom); }

        // in the review
        public static float Review(Building_SushiBar bar, float stars, ref string why)
        {
            int n = Count(bar);
            if (n < HallFrom) return stars;
            why += n >= trophies.Length ? ", in a bar hung with every one of the " + trophies.Length + ", the whole deep on its walls" : ", in a hall of the deep, with " + n + " trophies of the leviathans round the walls";
            Fame(bar, n);
            return stars + Bonus(n);
        }

        static void Fame(Building_SushiBar bar, int n)
        {
            PitLeviathans g = PitLeviathans.Get;
            if (g == null) return;
            if (g.barServed == null) g.barServed = new List<string>();
            int best = 0;
            string pre = "Hall:" + bar.thingIDNumber + ":";
            for (int i = 0; i < g.barServed.Count; i++)
            {
                string k = g.barServed[i];
                if (!k.StartsWith(pre, StringComparison.Ordinal)) continue;
                int v;
                if (int.TryParse(k.Substring(pre.Length), out v) && v > best) best = v;
            }
            if (n <= best) return;
            float rise = 0f;
            for (int m = Math.Max(best + 1, HallFrom); m <= n; m++)
            {
                g.barServed.Add(pre + m);
                rise += HallFame;
                if (m == trophies.Length) rise += WholeFame;
            }
            bar.reputation = Mathf.Min(100f, bar.reputation + rise);
            string text = n >= trophies.Length
                ? bar.LabelCap + " has all " + trophies.Length + " of them round its walls now, a thing of every leviathan of the cesspit, and people come from a long way off to stand in it and say the names over. It is the whole deep. The bar's name has risen a long way."
                : n == HallFrom
                    ? "With three things of the leviathans round its walls, " + bar.LabelCap + " has begun to be called a hall of the deep. Diners look from one to the next and ask which was worst, and the bar's name has risen."
                    : bar.LabelCap + " has " + n + " things of the leviathans round its walls now, and the hall of the deep is talked of further off. The bar's name has risen.";
            Messages.Message(text, new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // the bar's text
        public static string Line(Building_SushiBar bar)
        {
            int n = Count(bar);
            if (n < HallFrom) return null;
            return (n >= trophies.Length ? "All " + trophies.Length + " leviathans' trophies are in reach: the whole deep" : n + " leviathans' trophies are in reach: a hall of the deep") + " (+" + Bonus(n).ToString("0.0#") + " stars).";
        }
    }
}
