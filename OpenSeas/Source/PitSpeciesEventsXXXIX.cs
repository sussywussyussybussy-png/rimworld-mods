// SPECIES EVENTS, XXXIX (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first thirty-eight sets (PitSpeciesEvents.cs, II to XXXVIII): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These
// five are for the kelp cathedral's creatures that had none of their own.
//
//  - THE WHORL (the helicoprion, by day): a helicoprion within four cells of a diver, with a small creature (body size
//    under SawMax, not a leviathan) within three of it, one check in eight: its jaw, the whorl of teeth rolled up in it
//    like a saw blade, snaps through the creature, which is killed (the body left, for whoever wants it). The diver
//    has seen the saw work (OS_PitThought_SawSeen, -1, a day). A message.
//  - THE DRAGON'S BROOD (the leafy sea dragon, by night): a diver within three cells of a kelp dragon, one check in six:
//    it is a male with his tail full of pink eggs, and while they watch they hatch, and tiny dragons drift off into the
//    kelp like scraps of leaf (OS_PitThought_DragonBrood, +3, a day). A message.
//  - THE SLOW STAMPEDE (the sunflower star, by night): a sunflower star within five cells of a diver, one check in six:
//    the floor round it gets up and runs, every snail and urchin and clam going as fast as it can, which is not fast,
//    away from twenty-four arms; the diver laughs out loud in their helmet (joy +0.08). A message.
//  - THE CLINGFISH RIDES (the clingfish, by day): a clingfish within three cells of a diver, one check in eight: it
//    sticks itself to their faceplate by the sucker on its belly and rides along a while, looking in at them
//    (OS_PitThought_ClingfishRide, +2, a day). A message.
//  - THE DRESSER'S RING (the dresser crab): a dresser crab within three cells of a diver, one check in eight: among the
//    kelp it has cut and stuck on its back there is something else, a diver's ring, and it lets them take it (gold
//    RingMin to RingMax). A message.
//
// ErrorOnce 81241432 (81241433 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXXIX
    {
        public const string Saw = "Fish_Pit_Helicoprion", Dragon = "Fish_Pit_KelpDragon", Star = "Fish_Pit_SunflowerStar",
            Cling = "Fish_Pit_Clingfish", Dresser = "Fish_Pit_DresserCrab";
        public const string SawThought = "OS_PitThought_SawSeen", BroodThought = "OS_PitThought_DragonBrood", ClingThought = "OS_PitThought_ClingfishRide";
        public const float SawMax = 0.5f, StampedeJoy = 0.08f;
        public const int Every = 2500, RingMin = 2, RingMax = 5;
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
            FishPawn saw = null, dragon = null, star = null, cling = null, dresser = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Saw) { if (saw == null || Nearest(divers, f) < Nearest(divers, saw)) saw = f; }
                else if (d == Dragon) { if (dragon == null || Nearest(divers, f) < Nearest(divers, dragon)) dragon = f; }
                else if (d == Star) { if (star == null || Nearest(divers, f) < Nearest(divers, star)) star = f; }
                else if (d == Cling) { if (cling == null || Nearest(divers, f) < Nearest(divers, cling)) cling = f; }
                else if (d == Dresser) { if (dresser == null || Nearest(divers, f) < Nearest(divers, dresser)) dresser = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (saw != null && day) Whorl(map, saw, divers, all);
                if (dragon != null && !day) Brood(map, dragon, divers);
                if (star != null && !day) Stampede(map, star, divers);
                if (cling != null && day) Ride(map, cling, divers);
                if (dresser != null) Ring(map, dresser, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXXIX): " + e, 81241432); }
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
            Thing t = ThingMaker.MakeThing(d, d.MadeFromStuff ? GenStuff.DefaultStuffFor(d) : null);
            t.stackCount = Mathf.Min(n, d.stackLimit);
            GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
        }

        // ---- the whorl
        static void Whorl(Map map, FishPawn f, List<Pawn> divers, IReadOnlyList<Pawn> all)
        {
            if (seen.Contains("saw")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            FishPawn prey = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn q = all[i] as FishPawn;
                if (q == null || q == f || !Wild(q) || q.Downed || q.def.race == null || q.def.race.baseBodySize >= SawMax || PitLeviathan.Is(q.Fish.defName)) continue;
                if (!q.Position.InHorDistOf(f.Position, 3f)) continue;
                prey = q; break;
            }
            if (prey == null) return;
            seen.Add("saw");
            string what = prey.Fish.label;
            prey.Kill(null);
            Remember(who, SawThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*snap*", new Color(0.85f, 0.85f, 0.75f), 3.5f);
            Messages.Message(who.LabelShort + " saw the helicoprion turn on " + Find.ActiveLanguageWorker.WithIndefiniteArticle(what) + " in the kelp aisle, and its jaw closed, and the whorl of teeth rolled up in it went through the creature like a saw through a plank. It left it lying there. It was not hungry; it was only seeing if it still worked.",
                new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the dragon's brood
        static void Brood(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("dragon")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("dragon");
            Remember(who, BroodThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*tiny dragons*", new Color(1f, 0.7f, 0.75f), 3.5f);
            Messages.Message("The kelp dragon hanging by " + who.LabelShort + " in the dark was a male, his tail full of pink eggs, and while they watched the eggs hatched, one and then another and then dozens, and tiny dragons no longer than a fingernail drifted off into the kelp like scraps of leaf.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the slow stampede
        static void Stampede(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("star")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("star");
            if (who.needs != null && who.needs.joy != null) who.needs.joy.GainJoy(StampedeJoy, JoyKindDefOf.Meditative);
            for (int k = 0; k < 6; k++) FleckMaker.ThrowDustPuff(f.DrawPos + Vector3Utility.FromAngleFlat(k * 60f) * 2.5f, map, 0.8f);
            MoteMaker.ThrowText(f.DrawPos, map, "*the floor runs*", new Color(1f, 0.6f, 0.75f), 3.5f);
            Messages.Message("A sunflower star came over the floor by " + who.LabelShort + " on its twenty-four arms, and the floor round it got up and ran: every snail and urchin and clam for yards going as fast as it could, which is not fast, all in the same direction, away. " + who.LabelShort + " laughed out loud in their helmet.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the clingfish rides
        static void Ride(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("cling")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("cling");
            Remember(who, ClingThought);
            MoteMaker.ThrowText(who.DrawPos + new Vector3(0f, 0f, 1f), map, "*thup*", new Color(0.9f, 0.75f, 0.5f), 3.5f);
            Messages.Message("A clingfish came off the kelp and stuck itself to " + who.LabelShort + "'s faceplate by the sucker on its belly, and rode along like that a good while, looking in at them, before it let go.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the dresser's ring
        static void Ring(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("dresser")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("dresser");
            Give(map, who.Position, "Gold", Rand.RangeInclusive(RingMin, RingMax));
            MoteMaker.ThrowText(f.DrawPos, map, "*a glint in the kelp*", new Color(1f, 0.85f, 0.35f), 3.5f);
            Messages.Message("Among the strips of kelp the dresser crab had cut and stuck on its back, " + who.LabelShort + " saw a glint: a diver's gold ring, worked in with the weed like any other scrap. The crab held still while they picked it off, and went on its way a little less well dressed.",
                new LookTargets(new TargetInfo(who.Position, map)), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
