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
//
// BAR 429, THE CHALK LEFT (14 Dec): when the whole deep is on a bar's walls, the host never wipes the chalked names off
// under the hooks. A new cook's first job is to go over them again in fresh chalk, one name a night, reading each out,
// until they can tell the story of every one. Each evening (from ChalkFrom o'clock), the first review at the bar has
// the night's cook go over the next name (the leviathans in the order they were met in the cesspit's book): the cook is
// whoever at the colony can cook and has started and not finished, or else the newest who can cook and has not done it.
// Every diner reviewed that evening hears the name read out (ChalkStars). The first night, and the night the last name
// is done, a message; the night it is done the cook remembers it (OS_Bar_TellsTheDeep, +5, three days) and the bar's
// name rises by ChalkFame. Ever after, while one who can tell the story of every one is on the map, every diner reviewed
// there is told one of them (ToldStars). Kept in PitLeviathans.barServed ("Chalk:<bar>:<cook id>:<names done>" for
// each cook, "ChalkNight:<bar>:<day>:<leviathan>:<cook>" for the night's). ErrorOnce as the hall's.
//
// THE STORY ASKED FOR (backlog 430, 14 Dec): a teller tells each diner the stories in the book's order, never one twice
// till they have heard them all ("Heard:<bar>:<diner id>:<count>:<first day>:<first leviathan>"). A diner who has heard
// every one, reviewed at the bar on the anniversary of the day they heard the first (every year after, to the day),
// asks for that one again, by name; the teller tells it slower, and the diner puts them right on one detail, and is
// right (AskedStars instead of a story; the diner remembers it, OS_Bar_TheStoryAskedFor; a message). Once a year each
// ("Asked:<bar>:<diner id>:<year>").
//
// THE STORY TOLD BACK (backlog 431, 14 Dec): from the year after a diner first put a teller right, while that diner is on
// the map, a new diner (one who has heard none of the stories yet) at the bar is told the first story not by the teller
// but by them, at the counter; the teller sits on their stool and listens, and corrects nothing (ToldBackStars instead of
// ToldStars; the story counts as heard). The first time at each bar, a message, and the one telling remembers it
// (OS_Bar_TheStoryToldBack). Kept as "ToldBack:<bar>:<id>", and the night and name as "ToldBackOn:<bar>:<id>:<day>:<name>".
//
// THE STOOL KEPT (backlog 432, 14 Dec): once the one who first told a story back at a bar is gone from the colony (dead,
// or gone off, no longer among its free colonists anywhere), their stool at the counter is kept empty on the anniversary
// of the night they first told it. That night the first newcomer at the bar is told the first story by the teller, as
// before, but facing the empty stool, and is sat beside it (StoolStars instead of ToldStars; the story counts as heard).
// The first such night each year, a message and the teller remembers it (OS_Bar_TheStoolKept). Kept as
// "StoolKept:<bar>:<year>".
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarHallOfTheDeep
    {
        public const float HallStars = 0.3f, HallEach = 0.1f, HallCap = 1.5f, HallFame = 1f, WholeFame = 3f, HookStars = 0.05f, HookFame = 1f, ChalkStars = 0.05f, ChalkFame = 1f, ToldStars = 0.05f, AskedStars = 0.15f, ToldBackStars = 0.1f, StoolStars = 0.15f;
        public const int ChalkFrom = 17;
        public const string ToldThought = "OS_Bar_TellsTheDeep", AskedThought = "OS_Bar_TheStoryAskedFor", ToldBackThought = "OS_Bar_TheStoryToldBack", StoolThought = "OS_Bar_TheStoolKept";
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
        public static float Review(Building_SushiBar bar, Pawn diner, float stars, ref string why)
        {
            int n = Count(bar);
            if (n < HallFrom) return stars;
            why += n >= All.Length ? ", in a bar hung with every one of the " + All.Length + ", the whole deep on its walls" : ", in a hall of the deep, with " + n + " trophies of the leviathans round the walls";
            Fame(bar, n);
            stars += Bonus(n);
            if (n < All.Length) Hook(bar, ref stars, ref why);
            else Chalk(bar, diner, ref stars, ref why);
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

        // THE CHALK LEFT: the names gone over in fresh chalk, one a night, and the stories told after
        static List<PitLeviathan> Names()
        {
            List<PitLeviathan> l = new List<PitLeviathan>();
            for (int i = 0; i < PitLeviathan.All.Count; i++) if (BarTrophyNight.TrophyOf(PitLeviathan.All[i].Key) != null) l.Add(PitLeviathan.All[i]);
            return l;
        }

        static bool CanCook(Pawn p)
        {
            return p != null && !p.Dead && p.RaceProps.Humanlike && p.skills != null && p.skills.GetSkill(SkillDefOf.Cooking) != null && !p.skills.GetSkill(SkillDefOf.Cooking).TotallyDisabled;
        }

        static int Done(PitLeviathans g, Building_SushiBar bar, Pawn p)
        {
            string pre = "Chalk:" + bar.thingIDNumber + ":" + p.thingIDNumber + ":";
            for (int i = 0; i < g.barServed.Count; i++)
            {
                if (!g.barServed[i].StartsWith(pre, StringComparison.Ordinal)) continue;
                int v;
                if (int.TryParse(g.barServed[i].Substring(pre.Length), out v)) return v;
            }
            return 0;
        }

        static void SetDone(PitLeviathans g, Building_SushiBar bar, Pawn p, int n)
        {
            string pre = "Chalk:" + bar.thingIDNumber + ":" + p.thingIDNumber + ":";
            g.barServed.RemoveAll(delegate(string k) { return k.StartsWith(pre, StringComparison.Ordinal); });
            g.barServed.Add(pre + n);
        }

        static string Night(PitLeviathans g, Building_SushiBar bar)
        {
            string pre = "ChalkNight:" + bar.thingIDNumber + ":";
            for (int i = 0; i < g.barServed.Count; i++) if (g.barServed[i].StartsWith(pre, StringComparison.Ordinal)) return g.barServed[i].Substring(pre.Length);
            return null;
        }

        static void Chalk(Building_SushiBar bar, Pawn diner, ref float stars, ref string why)
        {
            PitLeviathans g = PitLeviathans.Get;
            if (g == null || bar.Map == null) return;
            if (g.barServed == null) g.barServed = new List<string>();
            List<PitLeviathan> names = Names();
            if (names.Count == 0) return;
            List<Pawn> ours = bar.Map.mapPawns.FreeColonistsSpawned;
            // one who can tell the story of every one, on the map
            Pawn teller = null;
            for (int i = 0; i < ours.Count; i++) if (CanCook(ours[i]) && Done(g, bar, ours[i]) >= names.Count) { teller = ours[i]; break; }
            int day = GenDate.DaysPassed, hour = GenLocalDate.HourOfDay(bar.Map);
            string night = Night(g, bar);
            string[] parts = night == null ? null : night.Split(new[] { ':' }, 3);
            bool tonight = parts != null && parts.Length == 3 && parts[0] == day.ToString();
            if (!tonight && hour >= ChalkFrom)
            {
                // the night's cook: one who has started and not finished, else the newest who has not done it
                Pawn cook = null; int best = -1;
                for (int i = 0; i < ours.Count; i++)
                {
                    Pawn p = ours[i];
                    if (!CanCook(p)) continue;
                    int d = Done(g, bar, p);
                    if (d >= names.Count) continue;
                    if (cook == null || d > best || (d == best && p.thingIDNumber > cook.thingIDNumber)) { cook = p; best = d; }
                }
                if (cook != null)
                {
                    int n = best + 1;
                    PitLeviathan l = names[n - 1];
                    SetDone(g, bar, cook, n);
                    string pre = "ChalkNight:" + bar.thingIDNumber + ":";
                    g.barServed.RemoveAll(delegate(string k) { return k.StartsWith(pre, StringComparison.Ordinal); });
                    night = day + ":" + l.Key + ":" + cook.LabelShort;
                    g.barServed.Add(pre + night);
                    parts = night.Split(new[] { ':' }, 3);
                    tonight = true;
                    if (n == 1)
                        Messages.Message("Under the hooks of " + bar.LabelCap + " the chalked names have never been wiped off. Tonight " + cook.LabelShort + ", new behind the counter, has been given the chalk and told to go over them, one a night, reading each one out, starting with " + l.Name + ", until they can tell the story of every one.", new LookTargets(cook), MessageTypeDefOf.PositiveEvent, false);
                    else if (n == names.Count)
                    {
                        bar.reputation = Mathf.Min(100f, bar.reputation + ChalkFame);
                        ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(ToldThought);
                        if (t != null && cook.needs != null && cook.needs.mood != null) cook.needs.mood.thoughts.memories.TryGainMemory(t);
                        Messages.Message(cook.LabelShort + " has gone over the last chalked name under the hooks of " + bar.LabelCap + ", " + l.Name + "'s, and read it out, and the room clapped. They have been over all " + names.Count + " of them now, and can tell the story of every one, and do, to anyone who asks. The bar's name has risen.", new LookTargets(cook), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
            }
            if (tonight)
            {
                PitLeviathan l = ByKey(parts[1]);
                if (l != null)
                {
                    stars += ChalkStars;
                    why += ", and heard " + parts[2] + " read out " + l.Name + "'s name going over it under its hook in fresh chalk";
                }
            }
            if (teller != null && (!tonight || parts[2] != teller.LabelShort))
            {
                if (diner == null || diner == teller) { stars += ToldStars; why += ", and was told by " + teller.LabelShort + " the whole story of " + names[Rand.Range(0, names.Count)].Name; return; }
                int first; string firstKey;
                int heard = Heard(g, bar, diner, out first, out firstKey);
                int year = GenDate.DaysPassed / GenDate.DaysPerYear;
                PitLeviathan asked = firstKey != null ? ByKey(firstKey) : null;
                if (heard >= names.Count && asked != null && day > first && (day - first) % GenDate.DaysPerYear == 0 && !Asked(g, bar, diner, year))
                {
                    // THE STORY ASKED FOR: the first one again, by name, slower; and put right on one detail
                    g.barServed.Add("Asked:" + bar.thingIDNumber + ":" + diner.thingIDNumber + ":" + year);
                    string[] details = { "which way it turned first", "how many beats there were between", "what hour it was when it came", "who saw it first", "what colour the light was", "how long the last of it took" };
                    string detail = details[Rand.Range(0, details.Length)];
                    stars += AskedStars;
                    why += ", and asked " + teller.LabelShort + " for " + asked.Name + "'s story again, the first they ever heard here, a year ago to the day, and had them tell it slower, and put them right on " + detail;
                    ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(AskedThought);
                    if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
                    Messages.Message(diner.LabelShort + " came into " + bar.LabelCap + " a year to the day after " + teller.LabelShort + " first told them a leviathan's story, and asked, by name, for that one again: " + asked.Name + "'s. " + teller.LabelShort + " told it slower this time, and " + diner.LabelShort + " stopped them halfway and put them right on " + detail + ", and they were right. The room has heard every story there is from the two of them now.", new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
                PitLeviathan l = names[heard % names.Count];
                string gone;
                if (heard == 0 && StoolNight(g, bar, day, out gone))
                {
                    // THE STOOL KEPT: the anniversary of the night one now gone first told it back; told facing their empty stool
                    SetHeard(g, bar, diner, 1, day, l.Key);
                    stars += StoolStars;
                    why += ", and was told " + l.Name + "'s story, the first of them, by " + teller.LabelShort + ", who told it facing the empty stool at the end of the counter, " + gone + "'s, kept empty tonight, a year to the night since " + gone + " first told it there; and was sat beside it";
                    string key = "StoolKept:" + bar.thingIDNumber + ":" + year;
                    if (!g.barServed.Contains(key))
                    {
                        g.barServed.Add(key);
                        ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(StoolThought);
                        if (t != null && teller.needs != null && teller.needs.mood != null) teller.needs.mood.thoughts.memories.TryGainMemory(t);
                        Messages.Message("Nobody has sat on " + gone + "'s stool at " + bar.LabelCap + " tonight. It is a year to the night since " + gone + " first stood at the counter and told a newcomer the first of the leviathans' stories, and " + gone + " is gone now. A newcomer came in, and " + teller.LabelShort + " told them " + l.Name + "'s story, the first, the way " + gone + " told it, facing the empty stool, and sat the newcomer down beside it.", new LookTargets(teller), MessageTypeDefOf.PositiveEvent, false);
                    }
                    return;
                }
                if (heard == 0)
                {
                    // THE STORY TOLD BACK: one who put a teller right a year ago or more tells the new diner the first story
                    Pawn back = TellerBack(g, bar, ours, year, diner, teller);
                    if (back != null)
                    {
                        SetHeard(g, bar, diner, 1, day, l.Key);
                        stars += ToldBackStars;
                        why += ", and was told " + l.Name + "'s story, the first of them, not by " + teller.LabelShort + " but by " + back.LabelShort + ", at the counter, while " + teller.LabelShort + " sat on " + back.LabelShort + "'s stool and listened and corrected nothing";
                        string key = "ToldBack:" + bar.thingIDNumber + ":" + back.thingIDNumber;
                        if (!g.barServed.Contains(key))
                        {
                            g.barServed.Add(key);
                            g.barServed.Add("ToldBackOn:" + bar.thingIDNumber + ":" + back.thingIDNumber + ":" + day + ":" + back.LabelShort);
                            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(ToldBackThought);
                            if (t != null && back.needs != null && back.needs.mood != null) back.needs.mood.thoughts.memories.TryGainMemory(t);
                            Messages.Message("A newcomer sat down at " + bar.LabelCap + " tonight, and it was not " + teller.LabelShort + " who told them the first of the leviathans' stories, " + l.Name + "'s, but " + back.LabelShort + ", standing at the counter, the way it was told to them. " + teller.LabelShort + " sat on " + back.LabelShort + "'s stool with a cup and listened to the whole of it, and did not correct a thing.", new LookTargets(back), MessageTypeDefOf.PositiveEvent, false);
                        }
                        return;
                    }
                }
                SetHeard(g, bar, diner, heard + 1, heard == 0 ? day : first, heard == 0 ? l.Key : firstKey);
                stars += ToldStars;
                why += ", and was told by " + teller.LabelShort + " the whole story of " + l.Name + (heard + 1 == names.Count ? ", the last of them all they had not heard" : "");
            }
        }

        static int Heard(PitLeviathans g, Building_SushiBar bar, Pawn diner, out int first, out string firstKey)
        {
            first = 0; firstKey = null;
            string pre = "Heard:" + bar.thingIDNumber + ":" + diner.thingIDNumber + ":";
            for (int i = 0; i < g.barServed.Count; i++)
            {
                if (!g.barServed[i].StartsWith(pre, StringComparison.Ordinal)) continue;
                string[] p = g.barServed[i].Substring(pre.Length).Split(':');
                int n;
                if (p.Length < 3 || !int.TryParse(p[0], out n) || !int.TryParse(p[1], out first)) return 0;
                firstKey = p[2];
                return n;
            }
            return 0;
        }

        static void SetHeard(PitLeviathans g, Building_SushiBar bar, Pawn diner, int n, int first, string firstKey)
        {
            string pre = "Heard:" + bar.thingIDNumber + ":" + diner.thingIDNumber + ":";
            g.barServed.RemoveAll(delegate(string k) { return k.StartsWith(pre, StringComparison.Ordinal); });
            g.barServed.Add(pre + n + ":" + first + ":" + firstKey);
        }

        // one on the map who first put a teller right at this bar in an earlier year (not the diner, not the teller)
        static Pawn TellerBack(PitLeviathans g, Building_SushiBar bar, List<Pawn> ours, int year, Pawn diner, Pawn teller)
        {
            string pre = "Asked:" + bar.thingIDNumber + ":";
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p == diner || p == teller || p.Downed || p.Dead) continue;
                string mine = pre + p.thingIDNumber + ":";
                for (int j = 0; j < g.barServed.Count; j++)
                {
                    string k = g.barServed[j];
                    int y;
                    if (k.StartsWith(mine, StringComparison.Ordinal) && int.TryParse(k.Substring(mine.Length), out y) && y < year) return p;
                }
            }
            return null;
        }

        // the anniversary of the night one who first told a story back here, now gone from the colony, first told it
        static bool StoolNight(PitLeviathans g, Building_SushiBar bar, int day, out string gone)
        {
            gone = null;
            string pre = "ToldBackOn:" + bar.thingIDNumber + ":";
            for (int i = 0; i < g.barServed.Count; i++)
            {
                string k = g.barServed[i];
                if (!k.StartsWith(pre, StringComparison.Ordinal)) continue;
                string[] p = k.Substring(pre.Length).Split(new[] { ':' }, 3);
                int id, first;
                if (p.Length < 3 || !int.TryParse(p[0], out id) || !int.TryParse(p[1], out first)) continue;
                if (day <= first || (day - first) % GenDate.DaysPerYear != 0) continue;
                bool here = false;
                foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                    if (c.thingIDNumber == id) { here = true; break; }
                if (here) continue;
                gone = p[2];
                return true;
            }
            return false;
        }

        static bool Asked(PitLeviathans g, Building_SushiBar bar, Pawn diner, int year)
        {
            return g.barServed.Contains("Asked:" + bar.thingIDNumber + ":" + diner.thingIDNumber + ":" + year);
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
                + (l != null ? " An empty hook waits for " + l.Name + "'s." : "") + (n >= total ? ChalkLine(bar) : "");
        }

        static string ChalkLine(Building_SushiBar bar)
        {
            PitLeviathans g = PitLeviathans.Get;
            if (g == null || g.barServed == null || bar.Map == null) return "";
            int names = Names().Count, most = 0; string who = null, tellers = null;
            List<Pawn> ours = bar.Map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                if (!CanCook(ours[i])) continue;
                int d = Done(g, bar, ours[i]);
                if (d >= names) tellers = tellers == null ? ours[i].LabelShort : tellers + ", " + ours[i].LabelShort;
                else if (d > most) { most = d; who = ours[i].LabelShort; }
            }
            int heardAll = 0;
            string hp = "Heard:" + bar.thingIDNumber + ":";
            for (int i = 0; i < g.barServed.Count; i++)
            {
                if (!g.barServed[i].StartsWith(hp, StringComparison.Ordinal)) continue;
                string[] p = g.barServed[i].Substring(hp.Length).Split(':');
                int n;
                if (p.Length >= 2 && int.TryParse(p[1], out n) && n >= names) heardAll++;
            }
            return (tellers != null ? " " + tellers + " can tell the story of every leviathan on the walls." : "")
                + (who != null ? " " + who + " has gone over " + most + " of the " + names + " chalked names." : "")
                + (heardAll > 0 ? " " + heardAll + (heardAll == 1 ? " diner has" : " diners have") + " heard every one." : "");
        }
    }
}
