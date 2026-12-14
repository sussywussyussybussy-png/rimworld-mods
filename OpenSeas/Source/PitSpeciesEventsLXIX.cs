// SPECIES EVENTS, LXIX (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXVIII): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for
// eight more night creatures of the natural places with no event of their own, all in the dead hours of the night
// (midnight to four), when the night life has the cesspit to itself. (Night life replaces day life in the cesspit, so
// only creatures of a night roster can be here at this hour.)
//
//  - THE OPENING (the moonflower nudibranch, the drowned garden): one within six cells of a diver, one check in six: its
//    cerata open one after another, white trumpets with green light in their throats, and the diver draws them on their
//    slate until the last one shuts (Artistic, BloomXp).
//  - THE GRIND (the veil parrotfish, the blazing reef): one within six cells of a diver, one check in six: it bites a
//    coral head at the one place it gives, again and again, and the diver learns where stone gives (Mining, GrindXp).
//  - THE BROOD (the cradle wrasse, the kelp cathedral): one within six cells of a diver, one check in six: it brings
//    its eggs in a curl of kelp and lets the diver hold them while it chases off a crab (Animals, BroodXp).
//  - THE RED LAMP (the stoplight loosejaw, the glowing curtain): one within six cells of a diver, one check in six: by
//    its red light, which nothing else down there can see, they see what nothing else can: a glint of gold in the
//    silt (gold, GoldMin to GoldMax).
//  - THE PURSE (the wreck conger, the ship graveyard): one within six cells of a diver, one check in six: it pushes a
//    rotten purse out of a porthole with its head and goes back in (silver, SilverMin to SilverMax).
//  - THE DECORATOR (the giant spider crab, the leviathan's road): one within six cells of a diver, one check in six:
//    it plants bits of sponge and weed on the diver as it plants them on itself (OS_PitThought_DecoratedByCrab, +4,
//    a day).
//  - THE LID (the glowing sucker octopus, the kraken's garden): one within six cells of a diver, one check in six: it
//    unscrews the lid of a jar out of a wreck to get at what is in it and leaves the jar, still full of something
//    else (herbal medicine, HerbMin to HerbMax).
//  - THE LEAP (the xiphactinus, the fossil bed): one within twelve cells of a diver, one check in six: it takes a fish
//    from below by aiming where the fish will be, not where it is, and the diver sees how (Shooting, LeapXp).
//
// ErrorOnce 81241709 (81241710 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXIX
    {
        public const string Moonflower = "Fish_Pit_MoonflowerNudibranch", Parrot = "Fish_Pit_VeilParrotfish", Wrasse = "Fish_Pit_CradleWrasse", Loosejaw = "Fish_Pit_Loosejaw",
            Conger = "Fish_Pit_WreckConger", Spider = "Fish_Pit_SpiderCrab", Sucker = "Fish_Pit_SuckerOctopus", Xiph = "Fish_Pit_Xiphactinus";
        public const string DecoratedThought = "OS_PitThought_DecoratedByCrab";
        public const float BloomXp = 300f, GrindXp = 300f, BroodXp = 300f, LeapXp = 300f;
        public const int GoldMin = 3, GoldMax = 6, SilverMin = 15, SilverMax = 30, HerbMin = 2, HerbMax = 4;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 650; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour >= 4) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Moonflower, Parrot, Wrasse, Loosejaw, Conger, Spider, Sucker, Xiph };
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
                if (best[0] != null) Opening(map, best[0], divers);
                if (best[1] != null) Grind(map, best[1], divers);
                if (best[2] != null) Brood(map, best[2], divers);
                if (best[3] != null) RedLamp(map, best[3], divers);
                if (best[4] != null) Purse(map, best[4], divers);
                if (best[5] != null) Decorator(map, best[5], divers);
                if (best[6] != null) Lid(map, best[6], divers);
                if (best[7] != null) Leap(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXIX): " + e, 81241709); }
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

        static void Opening(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("moonflower", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Artistic, BloomXp);
            Say(map, f, who, "*bloom*", new Color(0.85f, 1f, 0.85f),
                "In the dead middle of the night a moonflower nudibranch on a stone in the drowned garden began to open, one of its pale cerata after another, each a little white trumpet with green light in its throat, and the garden smelt of a summer night. " + who.LabelShort + " had their slate out and drew it as it went, a trumpet at a time, and had the whole of it down when the last one shut. It is a good drawing. They are a little surprised by it.");
        }

        static void Grind(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("parrot", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Mining, GrindXp);
            Say(map, f, who, "*crunch*", new Color(0.5f, 0.9f, 0.85f),
                "A veil parrotfish woke in its bubble of slime in the small hours, pushed out of it, and went to a coral head beside " + who.LabelShort + " to bite it: not anywhere, but at the one place on it that gave, and then at the next, and the next, a crunch each time and a puff of white sand out of its gills. By the time it went back to its bubble " + who.LabelShort + " could see where the places were. It is the same in any stone.");
        }

        static void Brood(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("wrasse", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Animals, BroodXp);
            Say(map, f, who, "*here*", new Color(0.85f, 0.7f, 0.4f),
                "A cradle wrasse came to " + who.LabelShort + " in the dead of night with a curl of kelp in its mouth and its eggs rolled inside it, and pushed the curl into their hands, and went off fast after a crab that had been following it. It came back, took the eggs, looked at them, and gave them back to hold while it went after the crab again. " + who.LabelShort.CapitalizeFirst() + " understood after a while what it wanted, and kept the eggs still, and the crab away.");
        }

        static void RedLamp(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("loosejaw", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Gold", Rand.RangeInclusive(GoldMin, GoldMax));
            Say(map, f, who, "*red*", new Color(1f, 0.3f, 0.3f),
                "A loosejaw came past " + who.LabelShort + " in the small hours hunting, with its red lamp lit under its eye: a red no other fish down there can see, so that it hunts by a light only it has. Only " + who.LabelShort + " can see red too. In the red light, for a moment, there was a glint in the silt that their own lamp had gone over a dozen times. It was gold.");
        }

        static void Purse(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("conger", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Silver", Rand.RangeInclusive(SilverMin, SilverMax));
            Say(map, f, who, "*shove*", new Color(0.75f, 0.75f, 0.8f),
                "A grey head as thick as a leg came out of a porthole in the ship graveyard at " + who.LabelShort + "'s elbow in the dead of the night, and " + who.LabelShort + " did not move, and it did not bite. It pushed something out of the porthole with the top of its head instead: a rotten leather purse, that came apart and spilled silver on the sand. The conger went back in. Whoever's it was, it has been tidying.");
        }

        static void Decorator(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("spider", divers, f, 6f, out who)) return;
            Remember(who, DecoratedThought);
            Say(map, f, who, "*there*", new Color(1f, 0.6f, 0.3f),
                "A spider crab with legs longer than " + who.LabelShort + " is tall stalked up to them on the leviathan's road in the small hours, and stopped, and began to plant things on them: a bit of yellow sponge on their shoulder, a frond of red weed in the strap of their helmet, a little anemone on their boot, the way spider crabs plant things on themselves, carefully, standing back between each one to look. Then it stalked off. " + who.LabelShort.CapitalizeFirst() + " left them all on for the rest of the dive.");
        }

        static void Lid(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("sucker", divers, f, 6f, out who)) return;
            Give(map, who.Position, "MedicineHerbal", Rand.RangeInclusive(HerbMin, HerbMax));
            Say(map, f, who, "*twist*", new Color(0.4f, 1f, 0.85f),
                "A little glowing octopus, every sucker a blue-green light, came over the kraken's garden in the dead of the night with a stoppered jar out of some wreck in its arms, and sat down in front of " + who.LabelShort + " and unscrewed it, the lights going round and round the lid. There was a shrimp in it. It ate the shrimp. The jar it left, and the jar was still full of dried herbs under a wax seal, a ship's surgeon's, good still.");
        }

        static void Leap(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("xiph", divers, f, 12f, out who)) return;
            Learn(who, SkillDefOf.Shooting, LeapXp);
            Say(map, f, who, "*whump*", new Color(0.8f, 0.85f, 0.95f),
                "On the fossil bed in the dead of night a xiphactinus as long as a boat came up from below at a fish that was crossing, and took it, the whole fish, in one bite of its bulldog jaw. " + who.LabelShort + " saw where it had aimed: not at the fish, but at where the fish was going to be, a body's length ahead of it. It turned and went down. They will not miss a moving thing so often now.");
        }
    }
}
