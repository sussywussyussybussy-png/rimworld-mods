// SPECIES EVENTS, LVI (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LV): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. One each for the
// ship graveyard, the underside, the hollow moon, the black maw, the salt cathedral, the sulphur springs, the drowned
// sky and the bell field: natural layers again, from the creatures there that had nothing of their own yet.
//
//  - THE SCRAPING (the barnacle desmostylus, by day): one within eight cells of a diver, one check in six: it scrapes the
//    weed off a wreck's planking with its tusks while the diver watches, down to the brass fittings, and the fittings
//    come away in the diver's hands (steel, ScrapeSteel).
//  - THE NET (the keel ogre-faced spider, by night): one within six cells of a diver, one check in eight: it drops its
//    square of white silk over them from the sea above and hauls, finds a diving suit is not a fish, and lets go; the
//    diver is tangled a while (a stun of NetStun) and keeps the silk (cloth, NetCloth).
//  - THE CAST (the crater lugworm, by day): one within eight cells of a diver, one check in six: the diver sifts the
//    coil of moon dust at the tail end of its burrow and the worm has been eating the dust and keeping the gold
//    (gold, CastGold).
//  - THE CLEANING (the tooth cleaner, by day): one within six cells of a diver, one check in six: a whole line of them
//    comes off the black maw's teeth and over the diver, picking the suit clean (OS_PitThought_ToothCleaners, +2, a
//    day), and worries loose a milk tooth on the way back (a maw milk tooth).
//  - THE BROOD (the pillar seahorse, by night): one within six cells of a diver, one check in six: the father unwinds his
//    tail from the pillar and opens his pouch, and the young come out of it in a white cloud, hundreds, each the size
//    of a grain of salt (Animals, BroodXp).
//  - THE TASTING (the sulphur octopus, by day): one within six cells of a diver, one check in six: it climbs them and
//    tastes them all over with its arms, decides they are not a shrimp, and goes back to the crust it came from,
//    which is good crystal (sulphur crystals, TastingSulphur).
//  - THE GLIDE (the sky flying snake, by day): one within eight cells of a diver, one check in six: three of them come
//    off the top of a cloud bank together, flat as ribbons, and glide in a long slow curve right over the diver's
//    head (joy +GlideJoy).
//  - THE BLUE TONGUE (the rust okapi, by day): one within ten cells of a diver, one check in five: the shyest thing in
//    the bell field comes up to the diver and licks the rust off their helmet with a long blue tongue
//    (OS_PitThought_RustOkapi, +4, two days).
//
// ErrorOnce 81241599 (81241600 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLVI
    {
        public const string Desmo = "Fish_Pit_BarnacleTurtle", Ogre = "Fish_Pit_KeelShark", Lugworm = "Fish_Pit_CraterCrab",
            Cleaner = "Fish_Pit_ToothCleaner", Seahorse = "Fish_Pit_PillarEel", Octopus = "Fish_Pit_VentOctopus", Snake = "Fish_Pit_SkyRay",
            Okapi = "Fish_Pit_RustStar";
        public const string CleanThought = "OS_PitThought_ToothCleaners", OkapiThought = "OS_PitThought_RustOkapi";
        public const float BroodXp = 260f, GlideJoy = 0.2f;
        public const int ScrapeSteel = 9, NetStun = 90, NetCloth = 12, CastGold = 3, TastingSulphur = 6;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1700; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Desmo, Ogre, Lugworm, Cleaner, Seahorse, Octopus, Snake, Okapi };
            FishPawn[] best = new FishPawn[kinds.Length];
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                int k = Array.IndexOf(kinds, f.Fish.defName);
                if (k < 0) continue;
                if (best[k] == null || Nearest(divers, f) < Nearest(divers, best[k])) best[k] = f;
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (best[0] != null && day) Scraping(map, best[0], divers);
                if (best[1] != null && !day) Net(map, best[1], divers);
                if (best[2] != null && day) Cast(map, best[2], divers);
                if (best[3] != null && day) Cleaning(map, best[3], divers);
                if (best[4] != null && !day) Brood(map, best[4], divers);
                if (best[5] != null && day) Tasting(map, best[5], divers);
                if (best[6] != null && day) Glide(map, best[6], divers);
                if (best[7] != null && day) BlueTongue(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LVI): " + e, 81241599); }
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

        static void Stun(Pawn p, int ticks)
        {
            if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(ticks, null, false, true);
        }

        // ---- the scraping
        static void Scraping(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("desmo")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("desmo");
            Give(map, f.Position, "Steel", ScrapeSteel);
            MoteMaker.ThrowText(f.DrawPos, map, "*scrape, scrape*", new Color(0.75f, 0.7f, 0.6f), 3.5f);
            Messages.Message("A barnacle desmostylus waded up to the wreck beside " + who.LabelShort + " and scraped it with its tusks, slowly, patiently, the way it does every wreck in the ship graveyard, until the weed was off the planking and the brass fittings showed underneath, green but whole. They came away in " + who.LabelShort + "'s hands. It did not seem to mind; it had eaten the weed.",
                new LookTargets(f.Position, map), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the net
        static void Net(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("ogre")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("ogre");
            Stun(who, NetStun);
            Give(map, who.Position, "Cloth", NetCloth);
            MoteMaker.ThrowText(f.DrawPos, map, "*whump*", new Color(0.95f, 0.95f, 0.95f), 3.5f);
            Messages.Message("A keel ogre-faced spider, hanging head-down from the underside's upside-down sea with its two huge black eyes on " + who.LabelShort + ", dropped its square of white silk over them and hauled. It found out quickly that a diving suit is not a fish and let go, but it was some time before " + who.LabelShort + " was out of the net. They kept the silk.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the cast
        static void Cast(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("lugworm")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("lugworm");
            Give(map, f.Position, "Gold", CastGold);
            MoteMaker.ThrowText(f.DrawPos, map, "*glint*", new Color(1f, 0.85f, 0.3f), 3.5f);
            Messages.Message(who.LabelShort + " sifted the coil of dust at the tail end of a crater lugworm's burrow on the hollow moon, out of idleness, and found it glinting. The worm eats the moon dust for whatever lives in it and passes the rest, and what it cannot use, it turns out, includes gold. There were flakes of it all through the cast.",
                new LookTargets(f.Position, map), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the cleaning
        static void Cleaning(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("cleaner")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("cleaner");
            Remember(who, CleanThought);
            Give(map, f.Position, "OS_PitMawMilkTooth", 1);
            MoteMaker.ThrowText(f.DrawPos, map, "*pick, pick*", new Color(1f, 0.85f, 0.85f), 3.5f);
            Messages.Message("A whole line of tooth cleaners came down off the black maw's teeth and over " + who.LabelShort + ", white with a red stripe each, and picked their diving suit clean from the boots up, every seam, every hinge, very thoroughly and rather ticklishly. On the way back up they worried at a loose milk tooth until it came out of the floor.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the brood
        static void Brood(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("seahorse")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("seahorse");
            Learn(who, SkillDefOf.Animals, BroodXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*a white cloud*", new Color(1f, 1f, 0.98f), 3.5f);
            Messages.Message("A pillar seahorse in the salt cathedral, white as the pillar it was curled round, turned its head to watch " + who.LabelShort + " as they always do, and then opened its pouch. It is the father that carries them. The young came out in a white cloud, hundreds, each the size of a grain of salt and each already a perfect seahorse, and " + who.LabelShort + " watched until the last one had gone.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the tasting
        static void Tasting(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("octopus")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("octopus");
            Give(map, f.Position, "OS_PitSulphurCrystals", TastingSulphur);
            MoteMaker.ThrowText(f.DrawPos, map, "*taste, taste*", new Color(1f, 0.95f, 0.6f), 3.5f);
            Messages.Message("A sulphur octopus, almost blind and colourless, climbed " + who.LabelShort + " in the sulphur springs and tasted them all over with the tips of its arms, very carefully, and decided they were not a shrimp. It went back to the yellow crust it had come from, and when " + who.LabelShort + " looked, the crust was good crystal, needles of it.",
                new LookTargets(f.Position, map), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the glide
        static void Glide(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("snake")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            if (who.needs == null || who.needs.joy == null) return;
            seen.Add("snake");
            who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + GlideJoy);
            MoteMaker.ThrowText(f.DrawPos, map, "*whee*", new Color(0.6f, 0.85f, 1f), 3.5f);
            Messages.Message("Three sky flying snakes came off the top of a cloud bank in the drowned sky together, flattened into blue ribbons dotted white, and glided in one long slow curve right over " + who.LabelShort + "'s head and down into the next valley of cloud. " + who.LabelShort + " laughed out loud in their helmet.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the blue tongue
        static void BlueTongue(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("okapi")) return;
            Pawn who = Near(divers, f.Position, 10f);
            if (who == null || !Rand.Chance(1f / 5f)) return;
            seen.Add("okapi");
            Remember(who, OkapiThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*lick*", new Color(0.4f, 0.55f, 1f), 3.5f);
            Messages.Message("A rust okapi, the shyest thing in the bell field and the one hardly anybody has seen, came out from between the bells to " + who.LabelShort + ", slowly, ears forward, and licked the rust off their helmet with a long blue tongue, the way it does the bells. Then it went back. Their helmet shines.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
