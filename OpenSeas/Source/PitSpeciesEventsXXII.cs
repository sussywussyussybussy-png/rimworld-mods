// SPECIES EVENTS, XXII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first twenty-one sets (PitSpeciesEvents.cs, II to XXI): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four
// (stratum life XXX, all by night) had ways and uses of their own, but nothing that happened because of them.
//
//  - THE HOT SPRING (the bubble-eye, the drowned bathhouse): a bubble-eye within five cells of a diver, one check in
//    eight: bumping along the tiles it finds the one crack where warm water still comes up from under the town, and
//    sits in it with its eyes turned up, and every diver within eight cells comes and puts their hands in the warm
//    (OS_PitThought_BathhouseWarmWater, +3, half a day). A message.
//  - THE BEDTIME STORY (the pyjama shark, the drowned nursery): a pyjama shark within five cells of a diver, one check
//    in eight: the nearest diver finds the nursery's story book, swollen but readable, and reads it out to the little
//    sharks curled up in the cots, doing the voices (Social +StoryXp), and everyone else within eight cells listens
//    (joy +StoryJoy). A message.
//  - THE STAR CHART (the seamoth, the drowned planetarium): a seamoth within five cells of a diver, one check in ten:
//    it flies the constellations one after another under the dome, as if it were giving the old lecture, and every
//    diver within eight cells learns the sky from it (Intellectual +ChartXp). A message.
//  - THE KNEADING (the biscuit star, the drowned bakery): a biscuit star within five cells of a diver, one check in
//    eight: it climbs into the old dough trough and presses and turns and folds, its five arms going exactly as a
//    baker's hands do, and every diver within eight cells learns from it (Cooking +KneadXp). A message.
//
// ErrorOnce 81241301 (81241302 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXII
    {
        public const string Bubble = "Fish_Pit_BubbleEye", Pyjama = "Fish_Pit_PyjamaShark", Moth = "Fish_Pit_Seamoth", Biscuit = "Fish_Pit_BiscuitStar";
        public const string SpringThought = "OS_PitThought_BathhouseWarmWater";
        public const float StoryXp = 250f, StoryJoy = 0.1f, ChartXp = 250f, KneadXp = 250f, Wide = 8f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 200; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn bubble = null, pyjama = null, moth = null, biscuit = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Bubble) { if (bubble == null || Nearest(divers, f) < Nearest(divers, bubble)) bubble = f; }
                else if (d == Pyjama) { if (pyjama == null || Nearest(divers, f) < Nearest(divers, pyjama)) pyjama = f; }
                else if (d == Moth) { if (moth == null || Nearest(divers, f) < Nearest(divers, moth)) moth = f; }
                else if (d == Biscuit) { if (biscuit == null || Nearest(divers, f) < Nearest(divers, biscuit)) biscuit = f; }
            }
            try
            {
                if (bubble != null) Spring(map, bubble, divers);
                if (pyjama != null) Story(map, pyjama, divers);
                if (moth != null) Chart(map, moth, divers);
                if (biscuit != null) Knead(map, biscuit, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXII): " + e, 81241301); }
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

        static void Drop(Map map, ThingDef def, int count, IntVec3 at)
        {
            if (def == null || count <= 0) return;
            Thing t = ThingMaker.MakeThing(def);
            t.stackCount = count;
            GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
        }

        static void Teach(List<Pawn> divers, IntVec3 at, SkillDef skill, float xp)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (p == null || p.Dead || !p.Spawned || p.skills == null || !p.Position.InHorDistOf(at, Wide)) continue;
                SkillRecord sk = p.skills.GetSkill(skill);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(xp, true);
            }
        }

        // ---- the hot spring
        static void Spring(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("spring")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("spring");
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i]) && divers[i].Position.InHorDistOf(f.Position, Wide)) Remember(divers[i], SpringThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*warm*", new Color(1f, 0.75f, 0.55f), 3.5f);
            Messages.Message("A bubble-eye bumping along the tiles of the drowned bathhouse stopped over one crack and would not be moved, its eyes turned up and its sacs wobbling; and when " + who.LabelShort + " put a hand down beside it the water there was warm, really warm, coming up from somewhere under the town the way it did when the baths were open. Everyone near enough came and knelt round the crack with their hands in it.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the bedtime story
        static void Story(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("story")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("story");
            if (who.skills != null)
            {
                SkillRecord sk = who.skills.GetSkill(SkillDefOf.Social);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(StoryXp, true);
            }
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (p == who || !Able(p) || p.needs == null || p.needs.joy == null || !p.Position.InHorDistOf(f.Position, Wide)) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + StoryJoy);
            }
            MoteMaker.ThrowText(who.DrawPos, map, "*once upon a time*", new Color(0.8f, 0.8f, 1f), 3.5f);
            Messages.Message(who.LabelShort + " found the drowned nursery's story book on the shelf, swollen to twice its size but still readable, and sat down on the end of a cot and read it out to the pyjama sharks curled up in them, all of it, doing the voices. The sharks did not wake. Whoever else was near enough sat on the floor and listened to the end.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the star chart
        static void Chart(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("chart")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("chart");
            Teach(divers, f.Position, SkillDefOf.Intellectual, ChartXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*the summer sky*", new Color(0.7f, 0.8f, 1f), 3.5f);
            Messages.Message("Under the dome of the drowned planetarium a seamoth went from star to star of the old projection, wings spread, stopping on each constellation in turn, the plough and the swan and the hunter, in the order the lecture used to take them, as if it had heard the lecture every night for a hundred years. Whoever watched it go round has learnt the sky.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the kneading
        static void Knead(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("knead")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("knead");
            Teach(divers, f.Position, SkillDefOf.Cooking, KneadXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*press, turn, fold*", new Color(1f, 0.85f, 0.6f), 3.5f);
            Messages.Message("A biscuit star climbed into the old dough trough in the drowned bakery, where there is a grey drift in the bottom that was flour once, and began to work it: press with two arms, turn, fold, press again, five arms going exactly the way a baker's hands go, never hurried. Whoever was near enough to watch has learnt something about bread.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
