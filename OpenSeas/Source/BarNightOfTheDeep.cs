// THE NIGHT OF THE DEEP (13 Dec, backlog 347). On the night a cesspit leviathan is slain, the pit bar stays open late
// for the divers who were there. At the slaying, every colonist up and about on that layer is remembered as having been
// there ("Deep:<leviathan>:<tick>:<colonist id>" in PitLeviathans.barServed, saved; let go after KeepDays). Until three in
// the morning after (LateTo), the pit bar keeps its doors open past closing (Building_SushiBar.Hours; LateUntil is not
// saved, so a reload that night closes it on time). When one of those divers is reviewed at the pit bar within a day
// of the slaying, they were given the best seat and the first plate: DeepStars better, the review says so, they
// remember it (OS_Bar_NightOfTheDeep, +4, a day), and the bar's name rises by DeepFame for each of them, once each
// ("DeepSeat:<tick>:<id>"). The first diver seated so, a message. The rest of the slaying night (the toast and the bar's
// fame) is PitLeviathanDishes.Abroad. ErrorOnce 81241265 (in PitLeviathans.cs) and 81241266 (in SushiBar.cs). Not
// tested in the game.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarNightOfTheDeep
    {
        public const float DeepStars = 0.5f, DeepFame = 0.5f;
        public const int KeepDays = 3, LateTo = 3;
        public const string Thought = "OS_Bar_NightOfTheDeep";
        static int lateUntil = -1;                                                       // tick the late opening runs to (not saved)

        // at the slaying (PitLeviathans.cs)
        public static void Slain(Map map, PitLeviathan l, int now)
        {
            if (map == null || l == null) return;
            PitLeviathans g = PitLeviathans.Get;
            if (g == null) return;
            if (g.barServed == null) g.barServed = new List<string>();
            // let the old ones go
            for (int i = g.barServed.Count - 1; i >= 0; i--)
            {
                string k = g.barServed[i];
                if (!k.StartsWith("Deep", StringComparison.Ordinal)) continue;
                int t = TickOf(k);
                if (t >= 0 && now - t > KeepDays * GenDate.TicksPerDay) g.barServed.RemoveAt(i);
            }
            List<Pawn> cols = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn c = cols[i];
                if (c == null || c.Dead || c.Downed) continue;
                string k = "Deep:" + l.Key + ":" + now + ":" + c.thingIDNumber;
                if (!g.barServed.Contains(k)) g.barServed.Add(k);
            }
            // open late until three in the morning after
            int h = GenLocalDate.HourOfDay(map);
            int hoursLeft = (24 - h) + LateTo;
            lateUntil = now + hoursLeft * GenDate.TicksPerHour;
        }

        static int TickOf(string k)
        {
            string[] parts = k.Split(':');                                   // "Deep:<leviathan>:<tick>:<id>", "DeepSeat:<tick>:<id>"
            int t, at = parts[0] == "DeepSeat" ? 1 : 2;
            if (parts.Length > at && int.TryParse(parts[at], out t)) return t;
            return -1;
        }

        // the pit bar keeps its doors open past closing on the night of the deep
        public static bool Late(Building_SushiBar bar)
        {
            if (lateUntil < 0 || bar == null || !bar.Spawned || bar.def.defName != PitBar.BarDef) return false;
            return Find.TickManager.TicksGame < lateUntil;
        }

        // in the review at the pit bar: one of the divers who were there
        public static float Seated(Building_SushiBar bar, Pawn diner, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || diner == null || bar.def.defName != PitBar.BarDef) return stars;
            PitLeviathans g = PitLeviathans.Get;
            if (g == null || g.barServed == null) return stars;
            int now = Find.TickManager.TicksGame;
            string tail = ":" + diner.thingIDNumber, found = null;
            for (int i = 0; i < g.barServed.Count; i++)
            {
                string k = g.barServed[i];
                if (!k.StartsWith("Deep:", StringComparison.Ordinal) || !k.EndsWith(tail, StringComparison.Ordinal)) continue;
                int t = TickOf(k);
                if (t < 0 || now - t > GenDate.TicksPerDay) continue;
                found = k;
            }
            if (found == null) return stars;
            string[] parts = found.Split(':');
            PitLeviathan l = null;
            for (int i = 0; i < PitLeviathan.All.Count; i++) if (PitLeviathan.All[i].Key == parts[1]) l = PitLeviathan.All[i];
            string name = l != null ? l.Name : "the leviathan";
            why += ", given the best seat and the first plate on the night of the deep, one of the divers who went down after " + name;
            string seat = "DeepSeat:" + parts[2] + ":" + diner.thingIDNumber;
            if (!g.barServed.Contains(seat))
            {
                bool first = true;
                for (int i = 0; i < g.barServed.Count && first; i++) if (g.barServed[i].StartsWith("DeepSeat:" + parts[2] + ":", StringComparison.Ordinal)) first = false;
                g.barServed.Add(seat);
                bar.reputation = Mathf.Min(100f, bar.reputation + DeepFame);
                ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
                if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
                if (first)
                    Messages.Message(bar.LabelCap + " has kept its doors open late tonight for the divers who went down after " + name + ", and " + diner.LabelShort + " is the first of them in: the best seat at the counter, and the first plate off the board. Every one of them who comes in raises the bar's name.", new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
            }
            return stars + DeepStars;
        }
    }
}
