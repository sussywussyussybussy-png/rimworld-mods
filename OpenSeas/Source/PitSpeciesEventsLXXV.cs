// SPECIES EVENTS, LXXV (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXXIV): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for the
// four night creatures of stratum life LXXVI and four older night creatures of the town strata that never had an event
// of their own (the ember binturong, the spookfish, the ghost-light jelly, the cuckoo eel), all in the dead of the night
// (ten to two), when the town strata are quietest.
//
//  - THE RING (the finder goatfish, the lost property office): one within six cells of a diver, one check in six: its
//    barbels turn up a ring out of the drift, gold, with an inscription inside to someone (gold, RingMin to RingMax).
//  - THE DOZE (the hot-water cowfish, the drowned bathhouse): one within six cells of a diver, one check in six: it
//    settles warm in the diver's lap on the bathhouse bench and they doze off in the warm water (rest +Doze).
//  - THE CURTAIN CALL (the prompt wrasse, the drowned theatre): one within six cells of a diver, one check in six: it
//    brings the diver out to the front of the stage and every fish in the house turns to face them at once, like an
//    audience on its feet (OS_PitThought_HouseOnItsFeet, +5, a day).
//  - THE COUNT (the pendulum jelly, the drowned clockworks): one within six cells of a diver, one check in six: the
//    diver counts its swings against the ticking of the wheels and finds the two do not quite agree, and works out by
//    how much (Intellectual, CountXp).
//  - THE POPCORN (the ember binturong, the drowned fire station): one within six cells of a diver, one check in six: it
//    curls round the diver's shoulders, warm as a stove, smelling of buttered popcorn, like a night at the pictures
//    (OS_PitThought_BinturongPopcorn, +3, a day).
//  - THE MIRRORS (the spookfish, the twilight shelf): one within six cells of a diver, one check in six: it turns its
//    mirror eyes down and the diver sees in them what moves below in the dark, and learns how to watch for it
//    (Animals, MirrorXp).
//  - THE GHOST LIGHT (the ghost-light jelly, the drowned theatre): one within six cells of a diver, one check in six: it
//    settles on the bare stage like the lamp left burning there and the diver hears, very faint, the last night's show
//    going on (OS_PitThought_GhostLight, +3, a day).
//  - THE WORKS (the cuckoo eel, the drowned clockworks): one within six cells of a diver, one check in six: on the hour
//    it comes out of its hole calling and drops a little gear train out of the works at the diver's feet (a component).
//
// ErrorOnce 81241761 (81241762 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXXV
    {
        public const string Goat = "Fish_Pit_FinderGoatfish", Cow = "Fish_Pit_HotWaterCowfish", Wrasse = "Fish_Pit_PromptWrasse", Pendulum = "Fish_Pit_PendulumJelly",
            Ember = "Fish_Pit_EmberCuttle", Spook = "Fish_Pit_Spookfish", Ghost = "Fish_Pit_GhostLightJelly", Cuckoo = "Fish_Pit_CuckooEel";
        public const string CurtainThought = "OS_PitThought_HouseOnItsFeet", PopcornThought = "OS_PitThought_BinturongPopcorn", GhostThought = "OS_PitThought_GhostLight";
        public const float CountXp = 300f, MirrorXp = 300f, Doze = 0.15f;
        public const int RingMin = 1, RingMax = 3;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1650; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour >= 2 && hour < 22) return;                                                     // all of these in the dead of the night, ten to two
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Goat, Cow, Wrasse, Pendulum, Ember, Spook, Ghost, Cuckoo };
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
                if (best[0] != null) Ring(map, best[0], divers);
                if (best[1] != null) Dozed(map, best[1], divers);
                if (best[2] != null) Curtain(map, best[2], divers);
                if (best[3] != null) Count(map, best[3], divers);
                if (best[4] != null) Popcorn(map, best[4], divers);
                if (best[5] != null) Mirrors(map, best[5], divers);
                if (best[6] != null) GhostLight(map, best[6], divers);
                if (best[7] != null) Works(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXXV): " + e, 81241761); }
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

        static void Ring(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("findergoatfish", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Gold", Rand.RangeInclusive(RingMin, RingMax));
            Say(map, f, who, "*a ring*", new Color(1f, 0.85f, 0.45f),
                "A finder goatfish ran its barbels through the drift at " + who.LabelShort + "'s feet and turned up a ring, gold, thin with wear, and left it lying there for them. Inside it, worn almost smooth, a name and a date and the words: to be returned. Nobody ever came for it.");
        }

        static void Dozed(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("hotwatercowfish", divers, f, 6f, out who)) return;
            if (who.needs != null && who.needs.rest != null) who.needs.rest.CurLevel = Mathf.Min(1f, who.needs.rest.CurLevel + Doze);
            Say(map, f, who, "*dozing*", new Color(1f, 0.7f, 0.5f),
                "A hot-water cowfish settled in " + who.LabelShort + "'s lap where they sat on the bathhouse bench, warm as a bottle, and the water round them warmed with it, and " + who.LabelShort + " dozed off without meaning to, the way bathers did in the hot room, and woke rested.");
        }

        static void Curtain(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("promptwrasse", divers, f, 6f, out who)) return;
            Remember(who, CurtainThought);
            Say(map, f, who, "*bravo*", new Color(0.8f, 0.85f, 1f),
                "A prompt wrasse led " + who.LabelShort + " out to the very front of the drowned stage, into the light of the footlights, and every fish in the house, in the stalls and the circle and the boxes, turned to face them at once, all together, like an audience come to its feet. " + who.LabelShort + " bowed. It seemed the thing to do.");
        }

        static void Count(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("pendulumjelly", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Intellectual, CountXp);
            Say(map, f, who, "*one... two...*", new Color(0.95f, 0.8f, 0.45f),
                "" + who.LabelShort + " counted a pendulum jelly's swings against the ticking of the great wheels, and found the two did not quite agree, and stood there working out by how much, and in which direction, and what that meant about the clock; and by the end of it they understood the whole of the escapement.");
        }

        static void Popcorn(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("embercuttle", divers, f, 6f, out who)) return;
            Remember(who, PopcornThought);
            Say(map, f, who, "*popcorn*", new Color(1f, 0.6f, 0.25f),
                "An ember binturong climbed up " + who.LabelShort + " and curled itself round their shoulders like a fur stole, warm as the station stove, the tips of its fur glowing, and it smelled exactly of buttered popcorn, so that for a while " + who.LabelShort + " was somewhere else, in the dark at the pictures, with the film about to start.");
        }

        static void Mirrors(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("spookfish", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Animals, MirrorXp);
            Say(map, f, who, "*below*", new Color(0.55f, 0.8f, 1f),
                "A spookfish hung in front of " + who.LabelShort + " and turned its second pair of eyes downwards, the mirror ones, and in their blue " + who.LabelShort + " saw what was moving in the dark below them, a long way down, every shape of it; and after that they knew how to watch for things down there without looking.");
        }

        static void GhostLight(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("ghostlightjelly", divers, f, 6f, out who)) return;
            Remember(who, GhostThought);
            Say(map, f, who, "*the show goes on*", new Color(1f, 0.95f, 0.8f),
                "A ghost-light jelly settled in the middle of the bare drowned stage, glowing, exactly where theatres leave a lamp burning all night so that no one falls into the pit in the dark, and " + who.LabelShort + ", near it, heard very faintly the last night's show still going on, the lines and the laughter and the music, and stayed to hear the end.");
        }

        static void Works(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("cuckooeel", divers, f, 6f, out who)) return;
            Give(map, who.Position, "ComponentIndustrial", 1);
            Say(map, f, who, "*cuckoo!*", new Color(0.9f, 0.8f, 0.6f),
                "On the hour a cuckoo eel shot out of its hole in the clockworks calling, cuckoo, cuckoo, and as it went back in it dropped something at " + who.LabelShort + "'s feet: a little gear train out of the works, wheels and pinions and a spring, still ticking. It was not going to be missed, apparently.");
        }
    }
}
