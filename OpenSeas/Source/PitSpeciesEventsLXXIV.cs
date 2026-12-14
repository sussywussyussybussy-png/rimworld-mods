// SPECIES EVENTS, LXXIV (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXXIII): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for the
// eight night creatures the strata got last (stratum life LXXIV and LXXV), none of which had an event of its own, all in
// the first hours of the night (seven to ten), when they have just come out.
//
//  - THE KNOT (the kitefin, the drowned sky): one within six cells of a diver, one check in six: the thread of its tail
//    has tangled, and it holds still while the diver works the knot out of it, bow by bow (Crafting, KnotXp).
//  - THE PULSE (the velvet whalefish, the beating heart): one within six cells of a diver, one check in six: it lays the
//    heart-shaped blush on its side against the diver's chest and holds there until their heart is beating in time with
//    the layer's (OS_PitThought_HeartInTime, +3, a day).
//  - THE RIM (the armorhead, the drowned hall): one within six cells of a diver, one check in six: it noses something out
//    of the silt at a stone diver's feet and pushes it at the diver: the brass rim of a faceplate, riveted, like its own
//    (steel, RimMin to RimMax).
//  - THE BEADS (the glassfish, the glass garden): one within six cells of a diver, one check in six: it lays its glass
//    beads out in a row on the sand in front of the diver, one at a time, each a different colour, as if setting out a
//    pattern for them to finish (Artistic, BeadXp).
//  - THE BASK (the sunbather, the upside-down sea): one within six cells of a diver, one check in six: it rolls over on
//    the bright floor so the diver can lie in the light beside it, and they lie there a while, warm, doing nothing at
//    all (joy +Bask).
//  - THE SCRUB (the salt doctor, the salt cathedral): one within six cells of a diver, one check in six: it goes over the
//    diver's gloves, finger by finger, the way a surgeon scrubs before cutting, and they find themselves watching how it
//    is done (Medicine, ScrubXp).
//  - THE VISION (the dreamfish, the wishing floor): one within six cells of a diver, one check in six: it turns and
//    catches the light and the diver sees, not what they wished for, but how they might make it, and comes up full of
//    it (an inspiration of creativity, if they can have one; otherwise a thought of the wish, as its stratum use gives).
//  - THE LABEL (the glass pleco, the upturned aquarium): one within six cells of a diver, one check in six: it cleans a
//    patch of the long glass wall to show them the label on one of the dry rooms, and holds there while they puzzle out
//    the language it is in (Intellectual, LabelXp).
//
// ErrorOnce 81241753 (81241754 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXXIV
    {
        public const string Kite = "Fish_Pit_Kitefin", Velvet = "Fish_Pit_VelvetWhalefish", Armor = "Fish_Pit_Armorhead", Glass = "Fish_Pit_Glassfish",
            Sun = "Fish_Pit_Sunbather", Doctor = "Fish_Pit_SaltDoctor", Dream = "Fish_Pit_Dreamfish", Pleco = "Fish_Pit_GlassPleco";
        public const string HeartThought = "OS_PitThought_HeartInTime";
        public const float KnotXp = 300f, BeadXp = 300f, ScrubXp = 300f, LabelXp = 300f, Bask = 0.25f;
        public const int RimMin = 5, RimMax = 10;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1450; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 19 || hour >= 22) return;                                                    // all of these in the first hours of the night, seven to ten
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Kite, Velvet, Armor, Glass, Sun, Doctor, Dream, Pleco };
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
                if (best[0] != null) Knot(map, best[0], divers);
                if (best[1] != null) Pulse(map, best[1], divers);
                if (best[2] != null) Rim(map, best[2], divers);
                if (best[3] != null) Beads(map, best[3], divers);
                if (best[4] != null) Basked(map, best[4], divers);
                if (best[5] != null) Scrub(map, best[5], divers);
                if (best[6] != null) Vision(map, best[6], divers);
                if (best[7] != null) Label(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXXIV): " + e, 81241753); }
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

        static void Knot(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("kitefin", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Crafting, KnotXp);
            Say(map, f, who, "*a knot*", new Color(0.7f, 0.85f, 1f),
                "A kitefin came down to " + who.LabelShort + " with the thread of its tail tangled round itself in a bird's nest of a knot, bows and all, and held quite still in the pale water while " + who.LabelShort + " worked it out, loop by loop, bow by bow; and then it went up again, flying.");
        }

        static void Pulse(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("velvetwhalefish", divers, f, 6f, out who)) return;
            Remember(who, HeartThought);
            Say(map, f, who, "*in time*", new Color(1f, 0.35f, 0.4f),
                "A velvet whalefish laid the heart-shaped blush on its side against " + who.LabelShort + "'s chest and held it there, and " + who.LabelShort + " felt their heart slow, or quicken, until it was beating exactly in time with the floor of the beating heart; and for a while everything there beat together.");
        }

        static void Rim(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("armorhead", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Steel", Rand.RangeInclusive(RimMin, RimMax));
            Say(map, f, who, "*a rim*", new Color(0.85f, 0.7f, 0.4f),
                "An armorhead nosed something out of the silt at a stone diver's feet in the drowned hall and pushed it along the floor at " + who.LabelShort + ": the brass rim of an old diving helmet's faceplate, riveted, exactly like the one round its own eye. It watched them pick it up.");
        }

        static void Beads(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("glassfish", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Artistic, BeadXp);
            Say(map, f, who, "*a pattern*", new Color(0.6f, 0.95f, 0.85f),
                "A glassfish laid its glass beads out in a row on the sand in front of " + who.LabelShort + ", one at a time, each a different colour, and then hung there looking at them; and " + who.LabelShort + " found that they knew what came next in the pattern, and set the next bead down themselves.");
        }

        static void Basked(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("sunbather", divers, f, 6f, out who)) return;
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + Bask);
            Say(map, f, who, "*basking*", new Color(1f, 0.95f, 0.75f),
                "A sunbather rolled over on the bright floor of the upside-down sea to make room, and " + who.LabelShort + " lay down beside it in the light from below, and the two of them basked there a while, warm, rocking a little, doing nothing at all.");
        }

        static void Scrub(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("saltdoctor", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Medicine, ScrubXp);
            Say(map, f, who, "*scrubbed*", new Color(1f, 0.8f, 0.82f),
                "A salt doctor went over " + who.LabelShort + "'s gloves finger by finger, between every finger and under the nails of them, the way a surgeon scrubs before cutting, and " + who.LabelShort + " found themselves watching how it was done, and doing it with it.");
        }

        static void Vision(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("dreamfish", divers, f, 6f, out who)) return;
            bool lit = false;
            if (who.mindState != null && who.mindState.inspirationHandler != null && !who.mindState.inspirationHandler.Inspired)
                lit = who.mindState.inspirationHandler.TryStartInspiration(InspirationDefOf.Inspired_Creativity, null);
            if (!lit) Remember(who, PitStratumLifeLXXV.WishThought);
            Say(map, f, who, "*a vision*", new Color(1f, 0.85f, 0.4f),
                "A dreamfish turned on its side over the coins in front of " + who.LabelShort + " and caught the light, and this time " + who.LabelShort + " saw not what they had wished for but how they might make it, the whole of it, step by step; and came away full of it.");
        }

        static void Label(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("glasspleco", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Intellectual, LabelXp);
            Say(map, f, who, "*a label*", new Color(0.75f, 0.9f, 0.95f),
                "A glass pleco cleaned a patch of the long glass wall in front of " + who.LabelShort + ", round and round, until they could read the label on the dry room behind it, and held there on its sucker while " + who.LabelShort + " puzzled out the letters of a language nobody speaks. They think they have three words of it now.");
        }
    }
}
