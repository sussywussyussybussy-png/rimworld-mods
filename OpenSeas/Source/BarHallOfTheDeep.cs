// THE HALL OF THE DEEP (13 Dec, backlog 349). Each cesspit leviathan leaves one thing for a bar's wall (the Lantern
// Thief's lure, the Grotto Bull's tusks, the Ironfoot's door, ... the Mourner on her plinth, the Bishop's mitre), and
// each does something of its own. Three or more of them in one bar's reach make it a hall of the deep: every diner
// reviewed there thinks HallStars better of it, and HallEach more for every one past three, up to HallCap, and the review
// counts them. The first time a bar reaches each of the Milestones, its name rises by HallFame ("Hall:<bar id>:<n>" in
// PitLeviathans.barServed, saved, the most it has shown) and a message says so; all of them at once, the whole deep,
// raises it by WholeFame more, once. In the review before the Old Jaw's helmet, so the helmet's floor for critics still
// holds; not at a feast. ErrorOnce 81241271 (in SushiBar.cs) and 81241272 (the bar's text). Not tested in the game. C# 5.
//
// BAR 427, THE WHOLE DEEP (14 Dec): the hall counted only the first eleven leviathans' trophies, so the Hoardmother's
// beak, the Cantor's pipe and the thirty-odd after them hung on a bar's wall for nothing. Every leviathan's trophy counts
// now (BarTrophyNight.AllTrophies, the same list the trophy's night keeps), and so that a wall of fifty is not fifty
// stars, the bonus stops at HallCap and the bar's name rises at the milestones (3, 5, 8, 12, 16, 20, 25, 30, 40, all)
// instead of at every one. The bar's text says how many of how many are in reach, and the next milestone.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarHallOfTheDeep
    {
        public const float HallStars = 0.3f, HallEach = 0.1f, HallCap = 1.5f, HallFame = 1f, WholeFame = 3f;
        public const int HallFrom = 3;
        static readonly int[] Milestones = { 3, 5, 8, 12, 16, 20, 25, 30, 40 };
        static string[] trophies;

        static string[] All
        {
            get
            {
                if (trophies == null)
                {
                    List<string> l = new List<string>();
                    foreach (string t in BarTrophyNight.AllTrophies) if (!t.NullOrEmpty() && !l.Contains(t)) l.Add(t);
                    trophies = l.ToArray();
                }
                return trophies;
            }
        }

        static bool Milestone(int m)
        {
            if (m == All.Length) return true;
            for (int i = 0; i < Milestones.Length; i++) if (Milestones[i] == m) return true;
            return false;
        }

        public static int Count(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned) return 0;
            int n = 0;
            string[] all = All;
            for (int i = 0; i < all.Length; i++) if (bar.InReach(all[i]) != null) n++;
            return n;
        }

        public static float Bonus(int n) { return n < HallFrom ? 0f : Mathf.Min(HallCap, HallStars + HallEach * (n - HallFrom)); }

        // in the review
        public static float Review(Building_SushiBar bar, float stars, ref string why)
        {
            int n = Count(bar);
            if (n < HallFrom) return stars;
            why += n >= All.Length ? ", in a bar hung with every one of the " + All.Length + ", the whole deep on its walls" : ", in a hall of the deep, with " + n + " trophies of the leviathans round the walls";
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
            int reached = 0;
            for (int m = Math.Max(best + 1, HallFrom); m <= n; m++)
            {
                if (!Milestone(m)) continue;
                rise += HallFame;
                reached = m;
                if (m == All.Length) rise += WholeFame;
            }
            g.barServed.RemoveAll(delegate(string k) { return k.StartsWith(pre, StringComparison.Ordinal); });
            g.barServed.Add(pre + n);
            if (reached == 0) return;
            bar.reputation = Mathf.Min(100f, bar.reputation + rise);
            int total = All.Length;
            string text = reached >= total
                ? bar.LabelCap + " has all " + total + " of them round its walls now, a thing of every leviathan of the cesspit, and people come from a long way off to stand in it and say the names over. It is the whole deep. The bar's name has risen a long way."
                : reached == HallFrom
                    ? "With three things of the leviathans round its walls, " + bar.LabelCap + " has begun to be called a hall of the deep. Diners look from one to the next and ask which was worst, and the bar's name has risen."
                    : bar.LabelCap + " has " + reached + " things of the leviathans round its walls now, of the " + total + " there are, and the hall of the deep is talked of further off. The bar's name has risen.";
            Messages.Message(text, new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // the bar's text
        public static string Line(Building_SushiBar bar)
        {
            int n = Count(bar);
            if (n < HallFrom) return null;
            int total = All.Length, next = total;
            for (int i = 0; i < Milestones.Length; i++) if (Milestones[i] > n) { next = Milestones[i]; break; }
            return (n >= total ? "All " + total + " leviathans' trophies are in reach: the whole deep" : n + " of the " + total + " leviathans' trophies are in reach: a hall of the deep, talked of further at " + next) + " (+" + Bonus(n).ToString("0.0#") + " stars).";
        }
    }
}
