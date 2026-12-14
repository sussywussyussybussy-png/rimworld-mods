// SPECIES EVENTS, LXXVIII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXXVII): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for the
// four night creatures of stratum life LXXIX and four older night creatures of the same strata that never had an event
// of their own (the projector stargazer, the tango lionfish, the ironing lobster, the truant clownfish), all late at
// night (ten to two), when the planetarium, the ballroom, the launderette and the school are at their emptiest.
//
//  - THE LIGHT SHOW (the pointer flashlight fish, the drowned planetarium): one within six cells of a diver, one check in
//    six: a hundred of them come down off the dome round the diver and open and shutter their lamps all together, in
//    waves, like a starfield come down to the floor (OS_PitThought_LightShow, +4, a day). (A diver naming a star in the
//    dome is the lecturer lanternfish's already, stratum life LIV.)
//  - THE SLOW DANCE (the glitterball puffer, the drowned ballroom): one within six cells of a diver, one check in six:
//    the chandeliers dim and it turns slower, and the diver is asked to dance by nobody they can see, and dances a slow
//    dance through to the end and learns how to hold a room (social, WaltzXp). (The Last Waltz is the ballroom's own
//    ending, PitBallroom.cs; this is not that.)
//  - THE FILTERS (the darning snail, the drowned launderette): one within six cells of a diver, one check in six: it
//    leads the diver round the back of the machines to their lint filters, full of the change out of every pocket ever
//    washed there (silver, ChangeMin to ChangeMax).
//  - TOP OF THE CLASS (the gold starfish, the drowned school): one within six cells of a diver, one check in six: five of
//    them climb the diver's arm in a row, and the diver finds they suddenly understand the thing they are worst at (their
//    lowest skill that is not disabled, TopXp).
//  - THE JOLT (the projector stargazer, the drowned planetarium): one within six cells of a diver, one check in six: it
//    gives the diver the little shock out of the organ behind its eyes, the way stargazers do, and they are wide awake
//    (rest +Jolt).
//  - THE TANGO (the tango lionfish, the drowned ballroom): one within six cells of a diver, one check in six: it takes
//    the diver for a tango down the whole length of the floor and back, all frills and spines and never once touching
//    (recreation +Tango).
//  - THE FOLDING (the ironing lobster, the drowned launderette): one within six cells of a diver, one check in six: it
//    climbs onto a folding table and presses and folds a whole basket of washing, sheet after sheet, square to the
//    corners, and the diver watching learns how cloth is laid flat and cut (crafting, FoldXp). (Pressing a diver's
//    clothes on them is its own already.)
//  - THE CONFISCATED SWEETS (the truant clownfish, the drowned school): one within six cells of a diver, one check in six:
//    it gets the headmaster's desk drawer open for the diver, full of everything ever confiscated in the school, and the
//    sweets are still good (chocolate, SweetsMin to SweetsMax).
//
// ErrorOnce 81241789 (81241790 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXXVIII
    {
        public const string Pointer = "Fish_Pit_PointerFlashlight", Glitter = "Fish_Pit_GlitterballPuffer", Darner = "Fish_Pit_DarningSnail", Star = "Fish_Pit_GoldStarfish",
            Gazer = "Fish_Pit_ProjectorOctopus", Tango = "Fish_Pit_TangoSquid", Iron = "Fish_Pit_IroningRay", Clown = "Fish_Pit_TruantSquid";
        public const string ShowThought = "OS_PitThought_LightShow";
        public const float WaltzXp = 300f, TopXp = 400f, Jolt = 0.25f, TangoJoy = 0.35f, FoldXp = 300f;
        public const int ChangeMin = 10, ChangeMax = 25, SweetsMin = 2, SweetsMax = 4;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1860; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 22 && hour >= 2) return;                                                     // all of these late at night, ten to two
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Pointer, Glitter, Darner, Star, Gazer, Tango, Iron, Clown };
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
                if (best[0] != null) LightShow(map, best[0], divers);
                if (best[1] != null) Waltz(map, best[1], divers);
                if (best[2] != null) Filters(map, best[2], divers);
                if (best[3] != null) TopOfClass(map, best[3], divers);
                if (best[4] != null) Jolted(map, best[4], divers);
                if (best[5] != null) Tangoed(map, best[5], divers);
                if (best[6] != null) Folding(map, best[6], divers);
                if (best[7] != null) Sweets(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXXVIII): " + e, 81241789); }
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

        static void LightShow(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("pointerflashlight", divers, f, 6f, out who)) return;
            Remember(who, ShowThought);
            Say(map, f, who, "*the light show*", new Color(0.7f, 0.85f, 1f),
                "Down off the dark of the planetarium's dome they came, a hundred pointer flashlight fish, and hung all round " + who.LabelShort + " in the dark, and opened their lamps all together, and shuttered them, and opened them again, in waves, rolling out from " + who.LabelShort + " and back, as if the whole starfield had come down to the floor to stand round them for a while.");
        }

        static void Waltz(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("glitterballpuffer", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Social, WaltzXp);
            Say(map, f, who, "*a slow dance*", new Color(1f, 0.95f, 0.8f),
                "The chandeliers of the drowned ballroom went down low, and a glitterball puffer turned slower and slower under them, throwing its spots of light round the walls, and " + who.LabelShort + " felt a hand that was not there take theirs, and danced a slow dance, the whole of it, with nobody, and came off the floor knowing how to hold a room.");
        }

        static void Filters(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("darningsnail", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Silver", Rand.RangeInclusive(ChangeMin, ChangeMax));
            Say(map, f, who, "*the filters*", new Color(0.85f, 0.6f, 0.75f),
                "A darning snail led " + who.LabelShort + " round behind the machines of the drowned launderette, slowly, wool trailing, to their lint filters, and every filter was full: lint, and buttons, and the change out of every pocket that was ever washed there, years of it.");
        }

        static void TopOfClass(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("goldstarfish", divers, f, 6f, out who)) return;
            if (who.skills == null) return;
            SkillRecord lo = null;
            foreach (SkillRecord r in who.skills.skills)
                if (!r.TotallyDisabled && (lo == null || r.Level < lo.Level)) lo = r;
            if (lo == null) return;
            lo.Learn(TopXp, true);
            Say(map, f, who, "*top of the class*", new Color(1f, 0.85f, 0.3f),
                "Five gold starfish climbed up " + who.LabelShort + "'s arm one after another in the drowned school and stuck themselves there in a row, shining, and all at once " + who.LabelShort + " understood something about " + lo.def.label + ", the thing they were always worst at, that nobody had ever managed to explain.");
        }

        static void Jolted(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("projectorstargazer", divers, f, 6f, out who)) return;
            if (who.needs != null && who.needs.rest != null) who.needs.rest.CurLevel = Mathf.Min(1f, who.needs.rest.CurLevel + Jolt);
            Say(map, f, who, "*zzt*", new Color(0.7f, 0.8f, 1f),
                "A projector stargazer looked up at " + who.LabelShort + " from the lenses with its eyes on the top of its head, and gave them, quite gently, the little shock out of the organ behind its eyes, the way stargazers do. " + who.LabelShort + " is wide awake now. Very wide awake.");
        }

        static void Tangoed(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("tangolionfish", divers, f, 6f, out who)) return;
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + TangoJoy);
            Say(map, f, who, "*the tango*", new Color(1f, 0.4f, 0.4f),
                "A tango lionfish, all frills and spines like a flamenco dress, came to " + who.LabelShort + " across the drowned ballroom and took them for a tango, the whole length of the floor and back, a turn at every mirror, its spines a hair's breadth off them the whole way and never once touching.");
        }

        static void Folding(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("ironinglobster", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Crafting, FoldXp);
            Say(map, f, who, "*the folding*", new Color(1f, 0.75f, 0.5f),
                "An ironing lobster climbed up onto one of the drowned launderette's folding tables beside a basket of washing that has been waiting there for years, and pressed and folded the whole of it, sheet after sheet, warm and flat and square to the corners, while " + who.LabelShort + " watched, and " + who.LabelShort + " has learned more about how cloth lies than in a year at a bench.");
        }

        static void Sweets(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("truantclownfish", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Chocolate", Rand.RangeInclusive(SweetsMin, SweetsMax));
            Say(map, f, who, "*the confiscated sweets*", new Color(1f, 0.6f, 0.3f),
                "A truant clownfish wriggled into the lock of the headmaster's desk in the drowned school and got the drawer open for " + who.LabelShort + ": everything ever confiscated in the school, catapults, comics, a frog in a jar, notes passed in class, and at the back the sweets, in their wrappers, and the chocolate is still good.");
        }
    }
}
