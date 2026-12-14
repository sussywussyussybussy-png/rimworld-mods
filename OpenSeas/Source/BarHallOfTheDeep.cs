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
//
// BAR 428, THE EMPTY HOOK (14 Dec): a hall of the deep keeps an empty hook on its wall, with a leviathan's name chalked
// under it: the one trophy still missing, once there is only one; before that, of the leviathans the divers have slain
// whose trophy is not in the bar's reach, the one slain last. Every diner reviewed there asks about it (HookStars, and
// the review says whose name is chalked). The first time that trophy is brought into the bar's reach, the hook is
// filled, the bar's name rises by HookFame, and if the one who slew it is on the map, the whole room stands them a
// drink (joy +BarTrophyNight.StoodJoy and OS_Bar_StoodADrink); then the hook goes to the next. Kept in
// PitLeviathans.barServed ("Hook:<bar id>:<key>" for the hook, "Hooked:<bar id>:<key>" for each filled). ErrorOnce as
// the hall's.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarHallOfTheDeep
    {
        public const float HallStars = 0.3f, HallEach = 0.1f, HallCap = 1.5f, HallFame = 1f, WholeFame = 3f, HookStars = 0.05f, HookFame = 1f;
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
            stars += Bonus(n);
            if (n < All.Length) Hook(bar, ref stars, ref why);
            return stars;
        }

        // THE EMPTY HOOK: the trophy still to come, and filling it
        static string HookKey(PitLeviathans g, Building_SushiBar bar)
        {
            if (g == null || g.barServed == null) return null;
            string pre = "Hook:" + bar.thingIDNumber + ":";
            for (int i = 0; i < g.barServed.Count; i++)
                if (g.barServed[i].StartsWith(pre, StringComparison.Ordinal)) return g.barServed[i].Substring(pre.Length);
            return null;
        }

        static PitLeviathan ByKey(string key)
        {
            for (int i = 0; i < PitLeviathan.All.Count; i++) if (PitLeviathan.All[i].Key == key) return PitLeviathan.All[i];
            return null;
        }

        static string Choose(Building_SushiBar bar, PitLeviathans g)
        {
            string only = null, latest = null;
            int missing = 0, latestTick = -1;
            for (int i = 0; i < PitLeviathan.All.Count; i++)
            {
                string key = PitLeviathan.All[i].Key, trophy = BarTrophyNight.TrophyOf(key);
                if (trophy == null || bar.InReach(trophy) != null) continue;
                if (g.barServed.Contains("Hooked:" + bar.thingIDNumber + ":" + key)) continue;
                missing++; only = key;
                PitLeviathanRecord r = PitLeviathans.Rec(key);
                if (r != null && r.slain > 0 && r.lastSlainTick > latestTick) { latestTick = r.lastSlainTick; latest = key; }
            }
            return missing == 1 ? only : latest;
        }

        static void Hook(Building_SushiBar bar, ref float stars, ref string why)
        {
            PitLeviathans g = PitLeviathans.Get;
            if (g == null) return;
            if (g.barServed == null) g.barServed = new List<string>();
            string pre = "Hook:" + bar.thingIDNumber + ":";
            string cur = HookKey(g, bar);
            if (cur != null)
            {
                string trophy = BarTrophyNight.TrophyOf(cur);
                if (trophy == null || bar.InReach(trophy) != null)
                {
                    g.barServed.Remove(pre + cur);
                    g.barServed.Add("Hooked:" + bar.thingIDNumber + ":" + cur);
                    if (trophy != null) Filled(bar, cur);
                    cur = null;
                }
            }
            if (cur == null)
            {
                cur = Choose(bar, g);
                if (cur == null) return;
                g.barServed.Add(pre + cur);
            }
            PitLeviathan l = ByKey(cur);
            if (l == null) return;
            stars += HookStars;
            why += ", and asked about the empty hook on the wall with " + l.Name + "'s name chalked under it";
        }

        static void Filled(Building_SushiBar bar, string key)
        {
            PitLeviathan l = ByKey(key);
            if (l == null) return;
            bar.reputation = Mathf.Min(100f, bar.reputation + HookFame);
            PitLeviathanRecord r = PitLeviathans.Rec(key);
            Pawn slayer = null;
            if (r != null && r.slayerId > 0 && bar.Map != null)
            {
                List<Pawn> ours = bar.Map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count; i++) if (ours[i].thingIDNumber == r.slayerId) { slayer = ours[i]; break; }
            }
            if (slayer != null)
            {
                if (slayer.needs != null && slayer.needs.joy != null) slayer.needs.joy.CurLevel = Mathf.Min(1f, slayer.needs.joy.CurLevel + BarTrophyNight.StoodJoy);
                ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(BarTrophyNight.StoodThought);
                if (t != null && slayer.needs != null && slayer.needs.mood != null) slayer.needs.mood.thoughts.memories.TryGainMemory(t);
            }
            Messages.Message("The empty hook on the wall of " + bar.LabelCap + " has been filled: " + l.Name + "'s trophy hangs on it now, over the chalked name, and the host has left the chalk where it is. "
                + (slayer != null ? "The whole room stood " + slayer.LabelShort + ", who slew it, a drink, and then another." : "The whole room drank to whoever slew it.") + " The bar's name has risen.",
                slayer != null ? new LookTargets(slayer) : new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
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
            string hook = n < total ? HookKey(PitLeviathans.Get, bar) : null;
            PitLeviathan l = hook != null ? ByKey(hook) : null;
            return (n >= total ? "All " + total + " leviathans' trophies are in reach: the whole deep" : n + " of the " + total + " leviathans' trophies are in reach: a hall of the deep, talked of further at " + next) + " (+" + Bonus(n).ToString("0.0#") + " stars)."
                + (l != null ? " An empty hook waits for " + l.Name + "'s." : "");
        }
    }
}
