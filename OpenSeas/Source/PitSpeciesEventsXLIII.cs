// SPECIES EVENTS, XLIII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first forty-two sets (PitSpeciesEvents.cs, II to XLII): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. Two are for
// the fallen stars by day and one by night, one for the amber trench, one for the jellyfish bloom and one for the
// brinicle field, whose creatures had none of their own.
//
//  - THE COMET'S POINTING (the comet crab, by day): a comet crab within four cells of a diver, one check in six: every
//    spine on it is swept the same way, and the diver, wondering why, follows them to the fallen star they all point
//    at and finds a bright sliver broken off it (CometSteelMin to CometSteelMax Plasteel). A message.
//  - THE SNAIL'S FILE (the meteor snail, by day): a meteor snail within three cells of a diver, one check in six: the
//    diver watches it rasp the star dust with its iron teeth, the teeth wearing down and growing back in a row like a
//    file being made as it is used, and learns something about filing (Crafting, SnailXp). A message.
//  - THE OLD EYE (the amber ammonite, by day): an amber ammonite within four cells of a diver, not hunting them, one
//    check in six: it comes out of its shell to look at the diver with an eye like a pinhole camera, the oldest kind
//    of eye there is, and the diver is looked at by something from before anything (OS_PitThought_OldEye, +4, two
//    days). A message.
//  - THE LAMP TO DRAW BY (the lantern jelly, by day): a lantern jelly within four cells of a diver, one check in six:
//    it hangs by the diver's faceplate with its lamp lit while they draw it in the silt with a finger, and the drawing
//    is good (Artistic, JellyXp). A message.
//  - THE GLASS HEART (the icefish, by day): an icefish within three cells of a diver, one check in six: lying still on
//    the salt it lets the diver look straight through it, and they watch its big heart pumping blood as clear as
//    water, with no red in it at all, and learn how a heart works by seeing one (Medicine, IceXp). A message.
//  - THE SKY'S ARM (the constellation, by night): a constellation within five cells of a diver, one check in five: it
//    lets go of one arm, as it does to get away from things, though nothing was after it, and the arm walks over to
//    the diver on its own and wraps round their wrist, dotted with little lights (OS_PitThought_SkyArm, +5, two days).
//    A message.
//
// ErrorOnce 81241471 (81241472 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXLIII
    {
        public const string Comet = "Fish_Pit_CometCrab", Snail = "Fish_Pit_MeteorSnail", Ammonite = "Fish_Pit_AmberAmmonite",
            Lantern = "Fish_Pit_LanternJelly", Ice = "Fish_Pit_Icefish", Sky = "Fish_Pit_Constellation";
        public const string EyeThought = "OS_PitThought_OldEye", ArmThought = "OS_PitThought_SkyArm";
        public const float SnailXp = 300f, JellyXp = 400f, IceXp = 400f;
        public const int CometSteelMin = 2, CometSteelMax = 4;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 2400; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn comet = null, snail = null, ammonite = null, lantern = null, ice = null, sky = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Comet) { if (comet == null || Nearest(divers, f) < Nearest(divers, comet)) comet = f; }
                else if (d == Snail) { if (snail == null || Nearest(divers, f) < Nearest(divers, snail)) snail = f; }
                else if (d == Ammonite) { if (ammonite == null || Nearest(divers, f) < Nearest(divers, ammonite)) ammonite = f; }
                else if (d == Lantern) { if (lantern == null || Nearest(divers, f) < Nearest(divers, lantern)) lantern = f; }
                else if (d == Ice) { if (ice == null || Nearest(divers, f) < Nearest(divers, ice)) ice = f; }
                else if (d == Sky) { if (sky == null || Nearest(divers, f) < Nearest(divers, sky)) sky = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (comet != null && day) CometPointing(map, comet, divers);
                if (snail != null && day) SnailFile(map, snail, divers);
                if (ammonite != null && day) OldEye(map, ammonite, divers);
                if (lantern != null && day) LampToDrawBy(map, lantern, divers);
                if (ice != null && day) GlassHeart(map, ice, divers);
                if (sky != null && !day) SkyArm(map, sky, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XLIII): " + e, 81241471); }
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

                static bool Teach(Map map, FishPawn f, List<Pawn> divers, string key, float r, SkillDef skill, float xp, string mote, Color col, string text)
        {
            if (seen.Contains(key)) return false;
            Pawn who = Near(divers, f.Position, r);
            if (who == null || !Rand.Chance(1f / 6f)) return false;
            seen.Add(key);
            if (who.skills != null && skill != null) who.skills.Learn(skill, xp, false, false);
            MoteMaker.ThrowText(f.DrawPos, map, mote, col, 3.5f);
            Messages.Message(text.Replace("{0}", who.LabelShort), new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        // ---- the comet's pointing
        static void CometPointing(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("comet")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("comet");
            Thing t = ThingMaker.MakeThing(ThingDefOf.Plasteel);
            t.stackCount = Rand.RangeInclusive(CometSteelMin, CometSteelMax);
            GenPlace.TryPlaceThing(t, who.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(f.DrawPos, map, "*that way*", new Color(1f, 0.85f, 0.4f), 3.5f);
            Messages.Message("Every spine on the comet crab by " + who.LabelShort + " was swept the same way, gold tips and all, though there was no current to sweep them. " + who.LabelShort + " followed where they pointed, thirty paces over the silver dust, to a fallen star, and broken off the foot of it a sliver of something much brighter than iron. It eats the little lights. It knows where they come from.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the snail's file
        static void SnailFile(Map map, FishPawn f, List<Pawn> divers)
        {
            Teach(map, f, divers, "snail", 3f, SkillDefOf.Crafting, SnailXp, "*rasp rasp*", new Color(0.6f, 0.6f, 0.65f),
                "{0} lay on the star dust and watched a meteor snail feed. Its tongue is a ribbon of iron teeth, row behind row, and as the front row wears blunt on the star-iron it falls away and the next comes forward already sharp: a file that makes itself as it is used. {0} has been filing things wrong all their life, they think now, and knows how to do it better.");
        }

        // ---- the old eye
        static void OldEye(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("ammonite")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || (f.mindState != null && f.mindState.enemyTarget == who) || !Rand.Chance(1f / 6f)) return;
            seen.Add("ammonite");
            Remember(who, EyeThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*it looks*", new Color(1f, 0.7f, 0.3f), 3.5f);
            Messages.Message("An amber ammonite came half out of its shell and looked at " + who.LabelShort + " for a long time. Its eye has no lens; it is a hole with the sea let into it, a pinhole camera, the oldest kind of eye there is, older than the bones in " + who.LabelShort + "'s hand. Something from before anything had a look at them and seemed to think they would do.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the lamp to draw by
        static void LampToDrawBy(Map map, FishPawn f, List<Pawn> divers)
        {
            Teach(map, f, divers, "lantern", 4f, SkillDefOf.Artistic, JellyXp, "*a soft light*", new Color(1f, 0.6f, 0.8f),
                "A lantern jelly came and hung by {0}'s faceplate with its lamp lit and stayed there, pulsing slowly, as if it were waiting. {0} drew it in the pink silt with one finger by its own light: the bell, the lamp, the long threads. It is the best thing they have ever drawn, and the current will have it gone in an hour.");
        }

        // ---- the glass heart
        static void GlassHeart(Map map, FishPawn f, List<Pawn> divers)
        {
            Teach(map, f, divers, "ice", 3f, SkillDefOf.Medicine, IceXp, "*thump*", new Color(0.85f, 0.95f, 1f), 
                "An icefish lay still on the salt by {0} and let them look straight through it. Its blood has no red in it; it is as clear as the water. {0} watched its big heart squeeze and fill and squeeze, the valves opening and shutting, the clear blood going round, and now knows how a heart works the way you know a thing you have seen.");
        }

        // ---- the sky's arm
        static void SkyArm(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("sky")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 5f)) return;
            seen.Add("sky");
            Remember(who, ArmThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*a piece of sky*", new Color(0.85f, 0.9f, 1f), 3.5f);
            Messages.Message("The constellation spread on the floor by " + who.LabelShort + " let go of one of its arms, the way it does to get away from things, though nothing was after it. The arm got up on its own and walked over the dust to " + who.LabelShort + ", and climbed up and wrapped itself round their wrist, dotted with little white lights in a pattern they almost knew. It stayed there a while. Then it went home.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
