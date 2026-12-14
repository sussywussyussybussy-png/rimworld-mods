// SPECIES EVENTS, LXXIII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXXII): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for the
// eight night creatures the natural places got last (stratum life LXXII and LXXIII), none of which had an event of its
// own, all in the dead of night (ten to three), when there is nothing about but them.
//
//  - THE PRINT (the tonguefish, the unbottom): one within six cells of a diver, one check in six: it lies flat on the
//    diver's glove a moment, and when it slides off it has left a perfect print of itself in the black silt on the
//    leather, every fin ray, like the fish prints the old fishermen made with ink and paper (Artistic, PrintXp).
//  - THE LEAD (the halosaur, the leviathan's road): one within six cells of a diver, one check in six: the thread of its
//    tail curls round the diver's finger and it follows them along the trench like a dog on a lead, and when they stop,
//    it stops (Animals, LeadXp).
//  - THE BLUSH (the flapjack, the hollow moon): one within six cells of a diver, one check in six: it goes from orange
//    to deep red when the diver looks at it, and pulls its skirt in, shy, and they find themselves coaxing it out
//    again, softly, the way you would a person (Social, BlushXp).
//  - THE STOMACH (the lancetfish, the black maw): one within six cells of a diver, one check in six: it coughs up
//    what it last swallowed whole, the way lancetfish will, and among the bones is a machine part from some ship, still
//    good (components, PartsMin to PartsMax).
//  - THE FACE (the mirrorbelly, the mirror floor): one within six cells of a diver, one check in six: it turns its
//    silver belly up under the diver's faceplate and they see their own face in it from below, lit, and clean, and
//    younger than they remembered (OS_PitThought_MirrorbellyFace, +3, a day).
//  - THE RACE (the rainbow runner, the prism caves): one within six cells of a diver, one check in six: it comes
//    alongside, and waits, and when the diver kicks off it races them the length of a cave and lets them almost win
//    (joy +Race).
//  - THE INK (the belemnite, the fossil bed): one within six cells of a diver, one check in six: it lets go a cloud of
//    ink as black as the day it was laid down, and the diver writes their name in it with a finger before it goes,
//    and the shapes of the letters stay with them (Intellectual, InkXp).
//  - THE SPLINT (the brittle star, the fallen stars): one within six cells of a diver, one check in six: it drops an arm
//    in front of them, on purpose, and they watch the stump close over and a bud start, and see how a thing that
//    breaks is mended (Medicine, SplintXp).
//
// ErrorOnce 81241745 (81241746 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXXIII
    {
        public const string Tongue = "Fish_Pit_Tonguefish", Halo = "Fish_Pit_Halosaur", Flap = "Fish_Pit_Flapjack", Lancet = "Fish_Pit_Lancetfish",
            Belly = "Fish_Pit_Mirrorbelly", Runner = "Fish_Pit_RainbowRunner", Belem = "Fish_Pit_Belemnite", Brittle = "Fish_Pit_Brittlestar";
        public const string FaceThought = "OS_PitThought_MirrorbellyFace";
        public const float PrintXp = 300f, LeadXp = 300f, BlushXp = 300f, InkXp = 300f, SplintXp = 300f, Race = 0.2f;
        public const int PartsMin = 1, PartsMax = 2;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1400; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour >= 3 && hour < 22) return;                                                     // all of these in the dead of night, ten to three
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Tongue, Halo, Flap, Lancet, Belly, Runner, Belem, Brittle };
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
                if (best[0] != null) Print(map, best[0], divers);
                if (best[1] != null) Lead(map, best[1], divers);
                if (best[2] != null) Blush(map, best[2], divers);
                if (best[3] != null) Stomach(map, best[3], divers);
                if (best[4] != null) Face(map, best[4], divers);
                if (best[5] != null) RaceRun(map, best[5], divers);
                if (best[6] != null) Ink(map, best[6], divers);
                if (best[7] != null) Splint(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXXIII): " + e, 81241745); }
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

        static void Print(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("tonguefish", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Artistic, PrintXp);
            Say(map, f, who, "*a print*", new Color(0.9f, 0.85f, 0.8f),
                "A tonguefish slid up onto " + who.LabelShort + "'s glove and lay flat on it a moment, and when it slid off again into the cracks of the unbottom it had left a perfect print of itself in the black silt on the leather, every ray of every fin, like the fish prints the old fishermen made with ink and paper. " + who.LabelShort.CapitalizeFirst() + " looked at it for a long time before they wiped it off.");
        }

        static void Lead(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("halosaur", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Animals, LeadXp);
            Say(map, f, who, "*on a lead*", new Color(0.8f, 0.85f, 0.9f),
                "A halosaur curled the thread of its tail round " + who.LabelShort + "'s finger and followed them along the trench of the leviathan's road like a dog on a lead, and when they stopped it stopped, and when they went on it went on, until they had learned to walk at its pace.");
        }

        static void Blush(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("flapjack", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Social, BlushXp);
            Say(map, f, who, "*a blush*", new Color(1f, 0.45f, 0.4f),
                "A flapjack went from orange to deep red all over when " + who.LabelShort + " looked at it, and pulled its little skirt in round itself, shy, and " + who.LabelShort + " found themselves coaxing it out again, softly, without moving, the way you would a person, until it settled back on the dust and went orange again.");
        }

        static void Stomach(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("lancetfish", divers, f, 6f, out who)) return;
            Give(map, who.Position, "ComponentIndustrial", Rand.RangeInclusive(PartsMin, PartsMax));
            Say(map, f, who, "*a cough*", new Color(0.85f, 0.88f, 0.95f),
                "A lancetfish stopped in front of " + who.LabelShort + " among the teeth of the black maw and coughed up what it had last swallowed whole, the way lancetfish will, a slick of little bones and scales and, among them, a machine part from some ship, greased and wrapped, still good.");
        }

        static void Face(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("mirrorbelly", divers, f, 6f, out who)) return;
            Remember(who, FaceThought);
            Say(map, f, who, "*a face*", new Color(0.85f, 0.95f, 1f),
                "A mirrorbelly turned its silver belly up under " + who.LabelShort + "'s faceplate and lit it from inside, and " + who.LabelShort + " saw their own face in it from below, lit and clean and younger than they remembered it. It held still for them as long as they wanted to look.");
        }

        static void RaceRun(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("rainbowrunner", divers, f, 6f, out who)) return;
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + Race);
            Say(map, f, who, "*a race*", new Color(0.5f, 0.8f, 1f),
                "A rainbow runner came alongside " + who.LabelShort + " in the prism caves and waited, its stripes blue and yellow in the crystal light, and when " + who.LabelShort + " kicked off it raced them the whole length of the cave and let them almost win.");
        }

        static void Ink(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("belemnite", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Intellectual, InkXp);
            Say(map, f, who, "*ink*", new Color(0.4f, 0.4f, 0.5f),
                "A belemnite let go a cloud of ink in front of " + who.LabelShort + ", as black as the day it was laid down a hundred million years ago, and hung there, waiting, and " + who.LabelShort + " wrote their name in it with one finger before it spread, and watched the letters go, and kept the shapes of them.");
        }

        static void Splint(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("brittlestar", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Medicine, SplintXp);
            Say(map, f, who, "*an arm let go*", new Color(0.6f, 0.6f, 0.7f),
                "A brittle star let one of its arms go in front of " + who.LabelShort + ", on purpose, on the black dust of the fallen stars, and " + who.LabelShort + " watched the stump close over and a little bud begin, and saw how a thing that breaks is mended.");
        }
    }
}
