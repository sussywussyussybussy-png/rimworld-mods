// THE SLAYER AT THE COUNTER (13 Dec, backlog 341). When a cesspit leviathan is slain, the colonist whose blow was the
// last struck at it (the latest LastAttackTargetTick at it within SlayWindow ticks, among the colonists on that layer)
// is remembered as its slayer, by thing id and name (PitLeviathanRecord.slayerId and slayerName, saved). When a dish
// of that leviathan is served at a sushi bar and its slayer is up and about within SlayerNear of the bar, the diner
// asks to hear how it was done and the slayer tells them: the dish is SlayerStars better, the review says so, the
// slayer remembers telling it (OS_Bar_ToldTheSlaying, +3, a day) and learns a little Social (SlayerXp). The first
// time each slayer tells it, a message (slayerTold, saved). ErrorOnce 81241232 (in SushiBar.cs) and 81241233 (in
// PitLeviathans.cs). Not tested in the game.
//
// THE SLAYER'S TOAST (13 Dec, backlog 342). On the day a year (or two, or more) from a leviathan's first slaying, the pit
// bar drinks to whoever slew it: every diner served there that day thinks ToastStars better of the evening, and the
// review says so; the first time on each such day the bar's name rises by ToastFame, the slayer (if they are on the
// bar's map) remembers it (OS_Bar_SlayersToast, +5, two days), and a message (the day is kept in PitLeviathans.barServed,
// saved). The slayer is named if known (PitLeviathanRecord.slayerName); a leviathan slain before slayers were kept is
// drunk to as "the divers who slew it". ErrorOnce 81241236 (in SushiBar.cs). C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSlayer
    {
        public const int SlayWindow = 2500;
        public const float SlayerNear = 8f, SlayerStars = 0.5f, SlayerXp = 120f;
        public const string ToldThought = "OS_Bar_ToldTheSlaying", ToastThought = "OS_Bar_SlayersToast";
        public const float ToastStars = 0.3f, ToastFame = 1f;

        // at the slaying, before the record lets go of the dead leviathan
        public static void Record(PitLeviathanRecord r, Map map, Pawn dead, int now)
        {
            if (r == null || map == null || dead == null) return;
            Pawn best = null; int bestTick = -1;
            List<Pawn> cols = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn c = cols[i];
                if (c == null || c.Dead) continue;
                if (c.LastAttackedTarget.Thing != dead) continue;
                int t = c.LastAttackTargetTick;
                if (t < now - SlayWindow || t <= bestTick) continue;
                best = c; bestTick = t;
            }
            if (best == null) return;
            r.slayerId = best.thingIDNumber;
            r.slayerName = best.LabelShort;
            r.slayerTold = 0;
        }

        static Pawn Slayer(Map map, int id)
        {
            if (map == null || id <= 0) return null;
            List<Pawn> cols = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < cols.Count; i++) if (cols[i] != null && cols[i].thingIDNumber == id) return cols[i];
            return null;
        }

        // in the review: the slayer at the counter
        public static float Review(Building_SushiBar bar, ThingDef dish, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned) return stars;
            PitLeviathan l = PitLeviathanDishes.Of(dish);
            if (l == null) return stars;
            PitLeviathanRecord r = PitLeviathans.Rec(l.Key);
            if (r == null || r.slayerId <= 0) return stars;
            Pawn s = Slayer(bar.Map, r.slayerId);
            if (s == null || s.Downed || s.InMentalState || !s.Awake() || !s.Position.InHorDistOf(bar.Position, SlayerNear)) return stars;
            why += ", and " + s.LabelShort + ", who slew " + l.Name + ", was at the counter and told how it was done";
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(ToldThought);
            if (t != null && s.needs != null && s.needs.mood != null) s.needs.mood.thoughts.memories.TryGainMemory(t);
            if (s.skills != null)
            {
                SkillRecord sk = s.skills.GetSkill(SkillDefOf.Social);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(SlayerXp, true);
            }
            if (r.slayerTold == 0)
                Messages.Message("A diner at " + bar.Label + " was served " + l.Name + " and asked who had killed it, and " + s.LabelShort + " was at the counter, and told them: the dark, the waiting, the blow. The whole bar listened, and the plate went cold while they did. " + s.LabelShort + " will be asked again.", new LookTargets(s), MessageTypeDefOf.PositiveEvent, false);
            r.slayerTold++;
            return stars + SlayerStars;
        }

        // in the review at the pit bar: on a slaying's anniversary, a toast to the slayer
        public static float Toast(Building_SushiBar bar, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || bar.def.defName != PitBar.BarDef) return stars;
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < PitLeviathan.All.Count; i++)
            {
                PitLeviathan l = PitLeviathan.All[i];
                PitLeviathanRecord r = PitLeviathans.Rec(l.Key);
                if (r == null || r.firstSlainTick < 0) continue;
                int since = now - r.firstSlainTick;
                int years = since / GenDate.TicksPerYear;
                if (years < 1 || since - years * GenDate.TicksPerYear >= GenDate.TicksPerDay) continue;
                string who = string.IsNullOrEmpty(r.slayerName) ? "the divers who slew it" : r.slayerName;
                why += ", on the day " + (years == 1 ? "a year" : years + " years") + " from the slaying of " + l.Name + ", every glass raised to " + who;
                PitLeviathans g = PitLeviathans.Get;
                if (g != null)
                {
                    if (g.barServed == null) g.barServed = new List<string>();
                    string k = bar.thingIDNumber + ":Toast:" + l.Key + ":" + years;
                    if (!g.barServed.Contains(k))
                    {
                        g.barServed.Add(k);
                        bar.reputation = Mathf.Min(100f, bar.reputation + ToastFame);
                        Pawn s = Slayer(bar.Map, r.slayerId);
                        ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(ToastThought);
                        if (s != null && t != null && s.needs != null && s.needs.mood != null) s.needs.mood.thoughts.memories.TryGainMemory(t);
                        Messages.Message("It is " + (years == 1 ? "a year" : years + " years") + " to the day since " + l.Name + " was slain, and at " + bar.LabelCap + " on the cesspit's beach the whole bar stands and drinks to " + who + (s != null ? ", who is there to hear it" : "") + ". Its name rises.", new LookTargets(s != null ? (Thing)s : bar), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
                return stars + ToastStars;
            }
            return stars;
        }
    }
}
