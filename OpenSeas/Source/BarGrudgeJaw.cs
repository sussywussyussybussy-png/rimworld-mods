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
// The jaw that bites back (backlog 360, Storm): ErrorOnce 81241345, in SushiBar.cs.
// A jaw for the fishmonger (backlog 363, Fishmonger): a jaw that has clacked on OfferClacks stormy nights is asked after
// by a fishmonger passing the bar in the afternoon, once (a check in OfferOdds from the bar's tick): "a jaw that bites
// back". Sell it for JawOffer silver and the bar loses the story with the jaw. Keep it and the bar's name rises by
// KeptFame, and from then on every review under it is KeptStars better, the regulars liking the bar the better for not
// selling it. Saved on the jaw (osClacks, osJawOffered, osJawKept). ErrorOnce 81241424, in SushiBar.cs.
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
        public string fishDef;          // THE JAW THAT BITES BACK: its kind, to count what the cook has cooked since (older jaws: none)
        public int clackDay = -1;       // the last night it clacked
        public int clacks;              // A JAW FOR THE FISHMONGER: the stormy nights it has clacked
        public bool offered, kept;      // the fishmonger has asked for it; it was not sold
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref fishDef, "osFishDef");
            Scribe_Values.Look(ref clackDay, "osClackDay", -1);
            Scribe_Values.Look(ref clacks, "osClacks", 0);
            Scribe_Values.Look(ref offered, "osJawOffered", false);
            Scribe_Values.Look(ref kept, "osJawKept", false);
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
            jaw.fishDef = f.Fish.defName;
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
            if (j.kept) { stars += KeptStars; why += ", the jaw the house would not sell to the fishmonger"; }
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

        // THE JAW THAT BITES BACK (14 Dec, backlog 360): on a stormy night (a thunderstorm) a jaw by a bar clacks shut on its
        // own, once a night, one check in ClackOdds: the nearest person within ClackReach jumps out of their skin (a
        // ClackStun stun, OS_JawClacked), and if the cook it hunted is on the map and has cooked more of its kind since it
        // died, they take OS_JawKnowsMe ("it still knows me"); a cook who has cooked none since only smiles. Backlog 360
        // asked "unless they have since released a live fish of that kind": nothing in the mod lets a fish go, so the
        // cook makes amends by leaving its kind alone. From the bar's tick, every 250 ticks.
        public const int ClackOdds = 12, ClackStun = 60;
        public const float ClackReach = 6f;
        public static void Storm(Building_SushiBar bar)
        {
            Building_GrudgeJaw j = Best(bar);
            if (j == null || bar.Map.weatherManager == null || bar.Map.weatherManager.curWeather == null) return;
            string w = bar.Map.weatherManager.curWeather.defName;
            if (w.IndexOf("Thunder", StringComparison.OrdinalIgnoreCase) < 0 && w.IndexOf("Storm", StringComparison.OrdinalIgnoreCase) < 0) return;
            int h = GenLocalDate.HourOfDay(bar.Map);
            if (h >= 5 && h < 20) return;
            int night = GenDate.DaysPassed + (h < 5 ? -1 : 0);
            if (j.clackDay == night || !Rand.Chance(1f / ClackOdds)) return;
            j.clackDay = night;
            j.clacks++;
            Pawn near = null; float nd = ClackReach + 1f;
            foreach (Pawn p in bar.Map.mapPawns.AllPawnsSpawned)
            {
                if (p == null || p.Dead || !p.RaceProps.Humanlike) continue;
                float d = p.Position.DistanceTo(j.Position);
                if (d <= ClackReach && d < nd) { near = p; nd = d; }
            }
            if (near != null)
            {
                if (near.stances != null && near.stances.stunner != null) near.stances.stunner.StunFor(ClackStun, null, false, true);
                Remember(near, "OS_JawClacked");
            }
            Pawn cook = null;
            if (!j.cook.NullOrEmpty())
                foreach (Pawn p in bar.Map.mapPawns.FreeColonistsSpawned) if (p.LabelShort == j.cook) { cook = p; break; }
            bool since = false;
            if (cook != null && !j.fishDef.NullOrEmpty() && GrudgeWorld.Get != null)
            {
                int at = GrudgeWorld.Get.keys.IndexOf(j.fishDef + "|" + j.cook);
                since = at >= 0 && GrudgeWorld.Get.counts[at] > j.cooked;
            }
            if (since) Remember(cook, "OS_JawKnowsMe");
            MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 0.8f), bar.Map, "*CLACK*", new Color(0.9f, 0.9f, 1f), 3.5f);
            Messages.Message("The storm was right over " + bar.LabelCap + " when the jaw of the legendary " + j.fish + " on the wall clacked shut on its own, loud as a dropped tray" + (near != null ? ", and " + near.LabelShort + ", nearest to it, nearly went over backwards" : "") + "." + (cook == null ? "" : since ? " " + cook.LabelShort + " has gone on cooking its kind, and says it still knows them." : " " + cook.LabelShort + " has not cooked one of its kind since it died, and only smiled."),
                new LookTargets(j), MessageTypeDefOf.NeutralEvent, false);
        }

        // A JAW FOR THE FISHMONGER (backlog 363)
        public const int OfferClacks = 3, OfferOdds = 40, JawOffer = 800;
        public const float KeptFame = 2f, KeptStars = 0.1f;
        public static void Fishmonger(Building_SushiBar bar)
        {
            Building_GrudgeJaw j = Best(bar);
            if (j == null || j.offered || j.clacks < OfferClacks) return;
            int h = GenLocalDate.HourOfDay(bar.Map);
            if (h < 13 || h > 17 || !Rand.Chance(1f / OfferOdds)) return;
            j.offered = true;
            Map map = j.Map;
            IntVec3 at = bar.Position;
            DiaNode root = new DiaNode("A fishmonger on the way back from market has stopped at " + bar.LabelCap + " with an empty barrow, to look at the jaw on the wall. He has heard about it in three towns, he says: the jaw of the legendary " + j.fish + " that clacks shut on its own in a storm. \"A jaw that bites back.\" He would hang it over his own slab, and people would come miles to see it.\n\nHe offers " + JawOffer + " silver for it, plaque and all, cash now.");
            DiaOption sell = new DiaOption("Sell him the jaw (" + JawOffer + " silver)");
            sell.action = delegate
            {
                try
                {
                    if (j.Destroyed) return;
                    j.Destroy(DestroyMode.Vanish);
                    Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                    silver.stackCount = JawOffer;
                    GenPlace.TryPlaceThing(silver, at, map, ThingPlaceMode.Near);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] selling the jaw: " + e, 81241425); }
            };
            sell.link = new DiaNode("He counts it out on the counter and takes the jaw down himself, wrapped in a sack, and wheels it off on the barrow. The wall looks bare. The diners will not have the story with their supper now; it has gone to be told over somebody else's slab.");
            sell.link.options.Add(DiaOption.DefaultOK);
            DiaOption keep = new DiaOption("Keep it");
            keep.action = delegate
            {
                j.kept = true;
                bar.reputation = Mathf.Min(100f, bar.reputation + KeptFame);
            };
            keep.link = new DiaNode("He shrugs and says they will be sorry, and goes off with his empty barrow. But the regulars heard all of it, and by the evening everyone knows that the house was offered " + JawOffer + " silver for the jaw and would not sell. They like the place the better for it. The bar's name has risen.");
            keep.link.options.Add(DiaOption.DefaultOK);
            root.options.Add(sell);
            root.options.Add(keep);
            Find.WindowStack.Add(new Dialog_NodeTree(root, true, false, "A jaw for the fishmonger"));
        }

        static void Remember(Pawn p, string def)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t != null && p != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        // the bar's text
        public static string Line(Building_SushiBar bar)
        {
            Building_GrudgeJaw j = Best(bar);
            if (j == null) return null;
            return "The jaw of the legendary " + j.fish + (j.cook.NullOrEmpty() ? "" : " that hunted " + j.cook) + " hangs in reach: diners love the story (+" + JawStars.ToString("0.0#") + " stars, +" + JawCookStars.ToString("0.0#") + " more for " + (j.cook ?? "its cook") + "'s dishes)."
                + (j.kept ? " Not for sale: the house turned down the fishmonger (+" + KeptStars.ToString("0.0#") + " stars)." : j.clacks > 0 ? " It has clacked on " + j.clacks + " stormy night" + (j.clacks == 1 ? "" : "s") + "." : "");
        }
    }
}
