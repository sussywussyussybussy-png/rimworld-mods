// THE RUNNER GETS IT WRONG (14 Dec, backlog 316). One runner's note in GossipIn comes back with only gossip: the
// word of the town (THE RUNNER'S NEWS, backlog 57, BarProgress.cs) goes up on the catch board as ever, the day before
// and on the day, but on the day nobody is in fact asking for it, so the diners who would eat anything take what they
// like as on any other day (Regulars.NewsTaste gives -1). The morning after, the board says it was only gossip. And
// the first bar to tick that morning judges the cook: if any plate of that kind sold on the day all the same, the
// colonist who cooked the last of them takes a small good memory (OS_GossipSoldAnyway, +2, two days); if none sold and
// a plate of that kind is still in a bar's stock ring, the colonist who cooked it takes a small bad one
// (OS_GossipPotForNobody, -2, two days). A message either way. Once for each piece of news.
// Kept in BarWorld.newsGossip, newsSold, newsCook, newsJudged (saved, "osNewsGossip", "osNewsSold", "osNewsCook",
// "osNewsJudged"). ErrorOnce 81241368 (in the bar's tick). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarRunnerGossip
    {
        public const int GossipIn = 10;
        public const string SoldAnyway = "OS_GossipSoldAnyway", ForNobody = "OS_GossipPotForNobody";

        // When the runner comes back with news: is it only gossip?
        public static void Rolled(BarWorld w)
        {
            if (w == null) return;
            w.newsGossip = Rand.Chance(1f / GossipIn);
            w.newsSold = 0;
            w.newsCook = null;
            w.newsJudged = -1;
        }

        public static bool Gossip(BarWorld w) { return w != null && w.newsGossip; }

        // The board's line the morning after, or null.
        public static string Line(BarWorld w)
        {
            if (w == null || !w.newsGossip || w.newsTaste <= Diners.Any || w.newsDay != GenDate.DaysPassed - 1) return null;
            return "WORD OF THE TOWN: the runner's word yesterday, that everybody wanted " + Diners.TasteLabel(w.newsTaste) + ", was only gossip. Nobody was asking for it after all.";
        }

        // From the bar's Sold: a plate of the gossiped kind sold on the day all the same.
        public static void Sold(ThingDef def, string cook)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || !w.newsGossip || def == null || w.newsDay != GenDate.DaysPassed) return;
            if (Diners.StyleOf(def) != w.newsTaste) return;
            w.newsSold++;
            if (!cook.NullOrEmpty()) w.newsCook = cook;
        }

        public static void Tick(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || !w.newsGossip || bar == null || !bar.Spawned) return;
            if (w.newsDay != GenDate.DaysPassed - 1 || w.newsJudged == w.newsDay) return;
            w.newsJudged = w.newsDay;
            string what = Diners.TasteLabel(w.newsTaste);
            if (w.newsSold > 0)
            {
                Pawn cook = Colonist(w.newsCook);
                if (cook != null) Remember(cook, SoldAnyway);
                Messages.Message("The runner's word, that everybody wanted " + what + ", turned out to be only gossip; but " + w.newsSold + (w.newsSold == 1 ? " plate of it" : " plates of it") + " sold all the same" + (cook != null ? ", and " + cook.LabelShort + ", who cooked them, is pleased with themselves" : "") + ".",
                    cook != null ? new LookTargets(cook) : new LookTargets(bar), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            Thing left = null; Pawn by = null;
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count && by == null; m++)
                foreach (Building_SushiBar b in maps[m].listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                {
                    if (b == null || !b.Spawned) continue;
                    List<Thing> stock = b.Stock();
                    if (stock == null) continue;
                    for (int i = 0; i < stock.Count; i++)
                    {
                        Thing t = stock[i];
                        if (t == null || t.Destroyed || Diners.StyleOf(t.def) != w.newsTaste) continue;
                        CompDish cd = t.TryGetComp<CompDish>();
                        if (cd == null || cd.madeBy.NullOrEmpty()) continue;
                        Pawn p = Colonist(cd.madeBy);
                        if (p == null) continue;
                        left = t; by = p; break;
                    }
                    if (by != null) break;
                }
            if (by == null)
            {
                Messages.Message("The runner's word, that everybody wanted " + what + ", turned out to be only gossip. Nobody was asking for it after all, and luckily nobody had made any.", new LookTargets(bar), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            Remember(by, ForNobody);
            Messages.Message("The runner's word, that everybody wanted " + what + ", turned out to be only gossip. " + by.LabelShort + " made " + left.LabelNoCount + " for the crowd that never came, and it is still sitting in the stock ring.",
                new LookTargets(left), MessageTypeDefOf.NeutralEvent, false);
        }

        static Pawn Colonist(string name)
        {
            if (name.NullOrEmpty()) return null;
            foreach (Pawn p in PawnsFinder.AllMaps_FreeColonists)
                if (p != null && !p.Dead && p.LabelShort == name) return p;
            return null;
        }

        static void Remember(Pawn p, string def)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }
    }
}
