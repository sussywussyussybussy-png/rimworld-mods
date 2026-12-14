// SPECIES EVENTS, XXIV (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first twenty-three sets (PitSpeciesEvents.cs, II to XXIII): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These
// four (stratum life XXXII, all by night) had ways and uses of their own, but nothing that happened because of them.
//
//  - THE LAST TRAIN (the sleeper skate, the drowned railway station): two sleeper skates or more on the layer and one
//    within five cells of a diver, one check in eight: they line up on the rails nose to tail and go off down the line
//    together, rocking like carriages, into the dark of the tunnel; every diver within eight cells waved them off
//    (OS_PitThought_LastTrain, +4, a day). A message.
//  - THE DYE TUB (the violet snail, the drowned launderette): a violet snail within five cells of a diver wearing
//    something that can be dyed, one check in eight: it lets its dye go in the tub they are leaning on, and one thing
//    they have on comes out violet (CompColorable). A message.
//  - THE LESSON (the schoolmaster, the drowned school): a schoolmaster within five cells of a diver, one check in eight:
//    it raps the blackboard with its tail and goes over, very sternly, whatever each of them is worst at; every diver
//    within eight cells learns LessonXp in their weakest skill they can learn. A message.
//  - THE GLASSHOUSE RAINBOW (the sea gooseberry, the drowned greenhouse): a sea gooseberry within five cells of a diver,
//    one check in eight: the lamps of a whole swarm of them run down their combs at once, and the old glass of the
//    greenhouse throws rainbows over everything; every diver within eight cells saw it (OS_PitThought_GlassRainbow, +5,
//    a day). A message.
//
// ErrorOnce 81241321 (81241322 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXIV
    {
        public const string Skate = "Fish_Pit_SleeperSkate", Violet = "Fish_Pit_VioletSnail", Master = "Fish_Pit_Schoolmaster", Goose = "Fish_Pit_SeaGooseberry";
        public const string TrainThought = "OS_PitThought_LastTrain", RainbowThought = "OS_PitThought_GlassRainbow";
        public const float LessonXp = 600f, Wide = 8f;
        public static readonly Color Dye = new Color(0.52f, 0.3f, 0.72f);
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 500; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn skate = null, violet = null, master = null, goose = null;
            int skates = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Skate) { skates++; if (skate == null || Nearest(divers, f) < Nearest(divers, skate)) skate = f; }
                else if (d == Violet) { if (violet == null || Nearest(divers, f) < Nearest(divers, violet)) violet = f; }
                else if (d == Master) { if (master == null || Nearest(divers, f) < Nearest(divers, master)) master = f; }
                else if (d == Goose) { if (goose == null || Nearest(divers, f) < Nearest(divers, goose)) goose = f; }
            }
            try
            {
                if (skate != null && skates >= 2) Train(map, skate, divers);
                if (violet != null) DyeTub(map, violet, divers);
                if (master != null) Lesson(map, master, divers);
                if (goose != null) Rainbow(map, goose, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXIV): " + e, 81241321); }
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

        // ---- the last train
        static void Train(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("train")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("train");
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i]) && divers[i].Position.InHorDistOf(f.Position, Wide)) Remember(divers[i], TrainThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*clackety-clack*", new Color(0.75f, 0.6f, 0.45f), 3.5f);
            Messages.Message("The sleeper skates in the drowned station lined up on the rails nose to tail, and went off down the line together, rocking from side to side like carriages over the points, into the dark of the tunnel. " + who.LabelShort + " waved them off, and so did everyone near enough to see.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the dye tub
        static void DyeTub(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("dye")) return;
            Pawn who = null; Apparel what = null;
            for (int i = 0; i < divers.Count && who == null; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || p.apparel == null || !p.Position.InHorDistOf(f.Position, 5f)) continue;
                List<Apparel> worn = p.apparel.WornApparel;
                List<Apparel> can = new List<Apparel>();
                for (int k = 0; k < worn.Count; k++) if (worn[k].TryGetComp<CompColorable>() != null) can.Add(worn[k]);
                if (can.Count > 0) { who = p; what = can.RandomElement(); }
            }
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("dye");
            what.TryGetComp<CompColorable>().SetColor(Dye);
            MoteMaker.ThrowText(who.DrawPos, map, "*violet*", Dye, 3.5f);
            Messages.Message("A violet snail under its raft of bubbles let its dye go in the tub " + who.LabelShort + " was leaning on in the drowned launderette, right under the sign that says NO DYEING, and their " + what.LabelNoCount + " came out of the water a deep violet. It is not coming out.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the lesson
        static void Lesson(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("lesson")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("lesson");
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || p.skills == null || !p.Position.InHorDistOf(f.Position, Wide)) continue;
                SkillRecord worst = null;
                List<SkillRecord> sks = p.skills.skills;
                for (int k = 0; k < sks.Count; k++)
                    if (!sks[k].TotallyDisabled && (worst == null || sks[k].Level < worst.Level)) worst = sks[k];
                if (worst != null) worst.Learn(LessonXp, true);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*rap rap rap*", new Color(0.95f, 0.85f, 0.4f), 3.5f);
            Messages.Message("The schoolmaster in the drowned school rapped the blackboard with its tail until " + who.LabelShort + " and everyone near enough sat down, and went over, very sternly and for a long time, whatever each of them was worst at. They all know it a little better now.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the glasshouse rainbow
        static void Rainbow(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("rainbow")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("rainbow");
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i]) && divers[i].Position.InHorDistOf(f.Position, Wide)) Remember(divers[i], RainbowThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*rainbows*", new Color(0.7f, 1f, 0.95f), 3.5f);
            Messages.Message("A whole swarm of sea gooseberries in the drowned greenhouse ran their lamps down their combs at once, and the old glass panes broke the light up and threw rainbows over everything: the vines, the pots, the water, " + who.LabelShort + "'s hands. In the middle of the night, at the bottom of the sea.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
