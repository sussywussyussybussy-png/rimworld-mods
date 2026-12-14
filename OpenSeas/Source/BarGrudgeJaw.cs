// THE GRUDGE TROPHY (14 Dec, backlog 296). A legendary fish that took up the grudge (Grudge.cs: the colony had cooked
// fifty of its kind, and it went for the cook who had cooked most of them) leaves its jaw when it is killed: a mounted
// jaw on a wooden plaque (OS_GrudgeJaw, Building_GrudgeJaw, minified where it died), with a brass plate naming the fish
// and the cook it hunted. Only for a fish whose grudge was announced (GrudgeWorld.told), on a home map, wild.
// By a sushi bar it is a story the diners love: every diner reviewed there thinks JawStars better of it, and the
// review says whose jaw it is and who it hunted; JawCookStars more when the cook it hunted made the dish, since
// everyone knows who to look at. The first review under each jaw raises the bar's name by JawFame
// ("GrudgeJaw:<jaw id>" in PitLeviathans.barServed, saved) and a message says so. Not at a feast. Only the best jaw
// in reach counts.
// ErrorOnce 81241329 (the kill, in FishSwim.cs), 81241330 (the review, in SushiBar.cs), 81241331 (the bar's text).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Building_GrudgeJaw : Building
    {
        public string fish, cook;
        public int cooked;
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref fish, "osFish");
            Scribe_Values.Look(ref cook, "osCook");
            Scribe_Values.Look(ref cooked, "osCooked");
        }
        public override string LabelNoCount { get { return fish.NullOrEmpty() ? base.LabelNoCount : "grudge jaw (" + fish + ")"; } }
        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            if (fish.NullOrEmpty()) return b;
            string mine = "The brass plate says: the legendary " + fish + " that hunted " + (cook ?? "the cook") + (cooked > 0 ? ", who had cooked " + cooked + " of its kind" : "") + ".";
            return b.NullOrEmpty() ? mine : b + "\n" + mine;
        }
    }

    public static class BarGrudgeJaw
    {
        public const string JawDef = "OS_GrudgeJaw";
        public const float JawStars = 0.25f, JawCookStars = 0.15f, JawFame = 1.5f;

        // from FishPawn.Kill, before the fish is gone
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Faction != null || f.Fish == null || !f.Spawned) return;
            Map map = f.Map;
            if (map == null || !map.IsPlayerHome) return;
            GrudgeWorld w = GrudgeWorld.Get;
            if (w == null || !w.told.Contains(f.thingIDNumber)) return;
            Hediff_FishGrade h = FishGrade.Of(f);
            if (h == null || h.Grade < FishGrade.Legendary) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(JawDef);
            if (def == null) return;
            // the cook it hunted: whoever has cooked most of its kind, here or not
            string who = null; int most = 0;
            string pre = f.Fish.defName + "|";
            for (int i = 0; i < w.keys.Count; i++)
                if (w.keys[i].StartsWith(pre, StringComparison.Ordinal) && w.counts[i] > most) { most = w.counts[i]; who = w.keys[i].Substring(pre.Length); }
            Building_GrudgeJaw jaw = ThingMaker.MakeThing(def) as Building_GrudgeJaw;
            if (jaw == null) return;
            jaw.fish = f.Fish.label;
            jaw.cook = who;
            jaw.cooked = most;
            jaw.SetFactionDirect(Faction.OfPlayer);
            Thing put = MinifyUtility.MakeMinified(jaw);
            if (put == null || !GenPlace.TryPlaceThing(put, f.Position, map, ThingPlaceMode.Near)) return;
            Messages.Message("The legendary " + f.Fish.label + " that held its grudge" + (who != null ? " against " + who : "") + " is dead, and its jaw is worth keeping: mounted on a plaque with a brass plate, it would hang well by a sushi bar, where people like a story with their supper.",
                new LookTargets(put), MessageTypeDefOf.PositiveEvent, false);
        }

        static Building_GrudgeJaw Best(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned) return null;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(JawDef);
            if (def == null) return null;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            Building_GrudgeJaw best = null;
            for (int i = 0; i < all.Count; i++)
            {
                Building_GrudgeJaw j = all[i] as Building_GrudgeJaw;
                if (j == null || !j.Spawned || j.IsForbidden(Faction.OfPlayer) || !j.Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                if (best == null || j.cooked > best.cooked) best = j;
            }
            return best;
        }

        // in the review; cook is who made the dish, or null
        public static float Review(Building_SushiBar bar, string cook, float stars, ref string why)
        {
            Building_GrudgeJaw j = Best(bar);
            if (j == null) return stars;
            stars += JawStars;
            bool his = !cook.NullOrEmpty() && cook == j.cook;
            if (his) stars += JawCookStars;
            why += his ? ", cooked by " + cook + " under the jaw of the " + j.fish + " that hunted them" : ", under the jaw of the legendary " + j.fish + (j.cook.NullOrEmpty() ? "" : " that hunted " + j.cook);
            Fame(bar, j);
            return stars;
        }

        static void Fame(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            PitLeviathans g = PitLeviathans.Get;
            if (g == null) return;
            if (g.barServed == null) g.barServed = new List<string>();
            string key = "GrudgeJaw:" + j.thingIDNumber;
            if (g.barServed.Contains(key)) return;
            g.barServed.Add(key);
            bar.reputation = Mathf.Min(100f, bar.reputation + JawFame);
            Messages.Message("The diners at " + bar.LabelCap + " would not stop asking about the jaw on the wall, and someone told them: the legendary " + j.fish + " that held a grudge" + (j.cook.NullOrEmpty() ? "" : " against " + j.cook + " for every one of its kind they had cooked") + ", and came for them. They went away and told it again. The bar's name has risen.",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // the bar's text
        public static string Line(Building_SushiBar bar)
        {
            Building_GrudgeJaw j = Best(bar);
            if (j == null) return null;
            return "The jaw of the legendary " + j.fish + (j.cook.NullOrEmpty() ? "" : " that hunted " + j.cook) + " hangs in reach: diners love the story (+" + JawStars.ToString("0.0#") + " stars, +" + JawCookStars.ToString("0.0#") + " more for " + (j.cook ?? "its cook") + "'s dishes).";
        }
    }
}
