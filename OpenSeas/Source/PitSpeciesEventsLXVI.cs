// SPECIES EVENTS, LXVI (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXV): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for
// eight night creatures of the drowned town with no event of their own, and all eight are late at night (22 to 2),
// when the diver ought to be asleep and the places they live in are as they were after closing. (Night life replaces
// day life in the cesspit, so only creatures of a night roster can be here at this hour.)
//
//  - AFTER HOURS (the sea squirts, the drowned chemist's): one cluster within six cells of a hurt diver, one check in
//    six: squeezed against a wound, each squirts out what it kept from the chemist's jars, and it stings, and it
//    cleans, and the open wounds close a little (each open injury heals by Clean).
//  - ONE FOR THE ROAD (the cooper wrasse, the drowned brewery): one within six cells of a diver, one check in six: it
//    knocks the bung from a cask it has been tapping round all week, and what runs out is still beer (beer, BeerMin to
//    BeerMax).
//  - OVERDUE (the bookmark pipefish, the drowned library): one within six cells of a diver, one check in six: it slides
//    out of a book on the floor and the card in the pocket at the back has the diver's own name in the borrower's
//    column, a long way overdue; they sit and read it through (Intellectual, OverdueXp).
//  - MIDNIGHT (the escapement crab, the drowned clockworks): one within six cells of a diver, one check in six: at
//    midnight every clock in the place strikes, and in the crab's slow tick the diver hears which of them is wrong and
//    by how much (Crafting, TickXp).
//  - THE HATCHING (the hatchlings, the egg orchard): one within six cells of a diver, one check in six: every egg on
//    the tree over them hatches at once, and the diver stands in a blizzard of tiny blue fish with their yolks still on
//    (OS_PitThought_Hatching, +3, a day).
//  - CLAIMED (the night porter, the lost property office): one within six cells of a diver, one check in six: going
//    round filing what nobody claimed, it stops at them, and goes away, and comes back with a parcel with their name on
//    it (OS_PitThought_Claimed, +3, a day; silver, CoinMin to CoinMax).
//  - LULLABY (the lullaby pipefish, the drowned nursery): one within six cells of a tired diver, one check in six: they
//    sit down by a cradle to listen to its four notes, and wake an hour later, rested (rest +Doze).
//  - LAST WALTZ (the courting seahorses, the drowned ballroom): one pair within six cells of a diver, one check in six:
//    for once they notice someone watching, and dance round the diver instead of each other (recreation +DanceJoy).
//
// ErrorOnce 81241683 (81241684 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXVI
    {
        public const string Squirt = "Fish_Pit_SeaSquirt", Cooper = "Fish_Pit_CooperWrasse", Bookmark = "Fish_Pit_BookmarkPipefish", Escapement = "Fish_Pit_EscapementCrab",
            Hatchling = "Fish_Pit_Hatchling", Porter = "Fish_Pit_NightPorter", Lullaby = "Fish_Pit_LullabyEel", Seahorses = "Fish_Pit_CourtingSeahorse";
        public const string ClaimedThought = "OS_PitThought_Claimed", HatchingThought = "OS_PitThought_Hatching";
        public const float Clean = 3f, OverdueXp = 300f, TickXp = 300f, Doze = 0.3f, DanceJoy = 0.25f;
        public const int BeerMin = 2, BeerMax = 3, CoinMin = 20, CoinMax = 45;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 300; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour >= 2 && hour < 22) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Squirt, Cooper, Bookmark, Escapement, Hatchling, Porter, Lullaby, Seahorses };
            FishPawn[] best = new FishPawn[kinds.Length];
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                int k = Array.IndexOf(kinds, f.Fish.defName);
                if (k < 0) continue;
                if (best[k] == null || Nearest(divers, f) < Nearest(divers, best[k])) best[k] = f;
            }
            try
            {
                if (best[0] != null) AfterHours(map, best[0], divers);
                if (best[1] != null) OneForTheRoad(map, best[1], divers);
                if (best[2] != null) Overdue(map, best[2], divers);
                if (best[3] != null) Midnight(map, best[3], divers);
                if (best[4] != null) Hatching(map, best[4], divers);
                if (best[5] != null) Claimed(map, best[5], divers);
                if (best[6] != null) Lull(map, best[6], divers);
                if (best[7] != null) LastWaltz(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXVI): " + e, 81241683); }
        }

        static bool Wild(FishPawn f) { return f != null && !f.Dead && f.Spawned && f.Fish != null && f.Faction == null; }

        static bool Able(Pawn p) { return p != null && p.Spawned && !p.Dead && !p.Downed && p.RaceProps.Humanlike; }

        static float Nearest(List<Pawn> divers, Thing t)
        {
            float best = 9999f;
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i])) best = Mathf.Min(best, (divers[i].Position - t.Position).LengthHorizontal);
            return best;
        }

        static Pawn Near(List<Pawn> divers, IntVec3 c, float r)
        {
            Pawn best = null; float bd = r + 1f;
            for (int i = 0; i < divers.Count; i++)
            {
                if (!Able(divers[i])) continue;
                float dd = (divers[i].Position - c).LengthHorizontal;
                if (dd <= r && dd < bd) { best = divers[i]; bd = dd; }
            }
            return best;
        }

        static void Remember(Pawn p, string def)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        static void Give(Map map, IntVec3 at, string def, int n)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            if (d == null || n <= 0) return;
            while (n > 0)
            {
                Thing t = ThingMaker.MakeThing(d);
                t.stackCount = Mathf.Min(n, d.stackLimit);
                n -= t.stackCount;
                GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
            }
        }

        static void Learn(Pawn p, SkillDef sk, float xp)
        {
            if (p.skills != null) p.skills.Learn(sk, xp, true);
        }

        static bool Once(string key, List<Pawn> divers, FishPawn f, float r, out Pawn who)
        {
            who = null;
            if (seen.Contains(key)) return false;
            who = Near(divers, f.Position, r);
            if (who == null || !Rand.Chance(1f / 6f)) return false;
            seen.Add(key);
            return true;
        }

        static void Say(Map map, FishPawn f, Pawn who, string mote, Color c, string text)
        {
            MoteMaker.ThrowText(f.DrawPos, map, mote, c, 3.5f);
            Messages.Message(text, new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Joy(Pawn p, float add)
        {
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + add);
        }

        static List<Hediff_Injury> Open(Pawn p)
        {
            var hurt = new List<Hediff_Injury>();
            var open = new List<Hediff_Injury>();
            if (p.health == null || p.health.hediffSet == null) return open;
            p.health.hediffSet.GetHediffs<Hediff_Injury>(ref hurt);
            for (int i = 0; i < hurt.Count; i++)
                if (!hurt[i].IsPermanent() && hurt[i].Severity > 0f) open.Add(hurt[i]);
            return open;
        }

        static void AfterHours(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("squirt")) return;
            Pawn who = null; float bd = 7f;
            for (int i = 0; i < divers.Count; i++)
            {
                if (!Able(divers[i]) || Open(divers[i]).Count == 0) continue;
                float dd = (divers[i].Position - f.Position).LengthHorizontal;
                if (dd <= 6f && dd < bd) { who = divers[i]; bd = dd; }
            }
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("squirt");
            List<Hediff_Injury> open = Open(who);
            for (int i = 0; i < open.Count; i++) open[i].Heal(Clean);
            Say(map, f, who, "*squirt*", new Color(0.55f, 0.85f, 0.7f),
                "Long after the drowned chemist's shut, " + who.LabelShort + ", hurt and with nobody behind the counter to ask, did what the old chemist's customers must have done when he was out: pressed a sea squirt from the cluster on the stone against each cut, and squeezed. Each one squirted out what it had kept all these years from the jars on the shelves, green, and red, and blue. It stung like anything. It cleaned, too, and the wounds have begun to close.");
        }

        static void OneForTheRoad(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("cooper", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Beer", Rand.RangeInclusive(BeerMin, BeerMax));
            Say(map, f, who, "*tok*", new Color(0.6f, 0.42f, 0.25f),
                "A cooper wrasse of the drowned brewery had been going round one old cask all week, tap, tap, driving the hoops down. Late tonight, with " + who.LabelShort + " beside it, it gave the bung one good knock with its mallet of a mouth, and the bung came out, and what ran from the cask was not the sea. It was beer, dark and still good, sealed in since before the town went down. " + who.LabelShort.CapitalizeFirst() + " filled what they had.");
        }

        static void Overdue(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("bookmark", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Intellectual, OverdueXp);
            Say(map, f, who, "*overdue*", new Color(0.75f, 0.6f, 0.4f),
                "Late at night a bookmark pipefish slid out from between the pages of a swollen book on the drowned library's floor, by " + who.LabelShort + ", and left it lying open at the back. In the pocket there was a card, and in the borrower's column, in faded ink, was " + who.LabelShort + "'s own name, and the date it was due back was a very long time ago. They sat down in the dark and read it through, as they apparently promised to.");
        }

        static void Midnight(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("escapement", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Crafting, TickXp);
            Say(map, f, who, "*bong*", new Color(0.75f, 0.6f, 0.3f),
                "At midnight every clock in the drowned clockworks struck at once, or nearly at once, and under all of them an escapement crab beside " + who.LabelShort + " went on rocking its claws, tick, tock, perfectly even. Listening to the one against the others, " + who.LabelShort + " could hear which clocks were fast, and which slow, and by how much, and they think they see now what was wrong with every one.");
        }

        static void Hatching(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("hatchling", divers, f, 6f, out who)) return;
            Remember(who, HatchingThought);
            Say(map, f, who, "*hatch*", new Color(0.5f, 0.7f, 1f),
                "Late at night, standing under one of the egg trees, " + who.LabelShort + " heard a sound like rain beginning, and every jelly egg on the tree over them hatched at once. For a minute they stood in a blizzard of hatchlings, tiny see-through blue fish with big black eyes, hundreds and hundreds, their yolks still hanging under them, bumping against their visor and their gloves, and then the whole cloud of them went off into the dark together.");
        }

        static void Claimed(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("porter", divers, f, 6f, out who)) return;
            Remember(who, ClaimedThought);
            Give(map, who.Position, "Silver", Rand.RangeInclusive(CoinMin, CoinMax));
            Say(map, f, who, "*claimed*", new Color(0.7f, 0.72f, 0.8f),
                "The night porter, the big dark triggerfish that keeps the lost property office after closing, was going round filing away whatever nobody had claimed when it stopped by " + who.LabelShort + " and looked at them for a long while. Then it went off into the shelves, and came back with a small parcel and set it down in front of them. It had " + who.LabelShort + "'s name on the label. Inside was a purse with coins in, and they have no idea at all when they lost it.");
        }

        static void Lull(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("lullaby")) return;
            Pawn who = null; float bd = 7f;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || p.needs == null || p.needs.rest == null || p.needs.rest.CurLevelPercentage > 0.6f) continue;
                float dd = (p.Position - f.Position).LengthHorizontal;
                if (dd <= 6f && dd < bd) { who = p; bd = dd; }
            }
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("lullaby");
            who.needs.rest.CurLevel = Mathf.Min(1f, who.needs.rest.CurLevel + Doze);
            Say(map, f, who, "*hm hm hm hm*", new Color(0.8f, 0.7f, 0.95f),
                who.LabelShort.CapitalizeFirst() + ", tired, sat down by one of the drowned nursery's cradles to listen to a lullaby pipefish winding between them, humming its four notes over and over, the tune everybody knows and nobody remembers learning. They meant only to stop for a moment. They woke an hour later with their head against the cradle's rail, and the pipefish still humming, and felt better than they have in days.");
        }

        static void LastWaltz(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("seahorses", divers, f, 6f, out who)) return;
            Joy(who, DanceJoy);
            Say(map, f, who, "*one two three*", new Color(1f, 0.8f, 0.6f),
                "The courting seahorses under the drowned ballroom's chandeliers, who never seem to notice anyone, noticed " + who.LabelShort + " tonight. They untwined their tails and came over, the gold one and the rose one, and danced round " + who.LabelShort + " instead of each other, snout to visor, round and round, turning the same colour as they went. " + who.LabelShort.CapitalizeFirst() + " found themself turning too, one two three, until well past midnight.");
        }
    }
}
