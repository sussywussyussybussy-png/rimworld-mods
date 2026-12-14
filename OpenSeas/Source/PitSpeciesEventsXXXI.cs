// SPECIES EVENTS, XXXI (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first thirty sets (PitSpeciesEvents.cs, II to XXX): rare, seen at most once a dive, and only while
// a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four are for
// the night creatures of stratum life XXXIX.
//
//  - THE SACK COLLECTED (the millstone ray, the drowned watermill): a millstone ray within five cells of a diver, one
//    check in eight: it grinds the last sack against the wall, the one with the diver's own name on its tag, and the
//    meal comes out already baked into loaves: LoavesMin to LoavesMax simple meals. A message.
//  - THE BUTTER COMES (the cream skimmer, the drowned dairy): two cream skimmers or more on the layer and one within five
//    cells of a diver, one check in eight: the churn turns by itself until the butter comes, and every diver within
//    eight cells has some on a heel of bread (OS_PitThought_TheButterCame, +3, a day). A message.
//  - THE ROPE FINISHED (the splicing eel, the drowned ropewalk): two splicing eels or more on the layer and one within
//    five cells of a diver, one check in eight: they walk the last length between them and lay it up, and the rope made to
//    order is finished at last and coiled at the diver's feet: RopeMin to RopeMax cloth. A message.
//  - THE PROPOLIS (the smoker fish, the drowned apiary): a smoker fish within five cells of a diver, one check in eight:
//    in its smoke the bees let the diver into a skep, and they come out with the propolis the bees seal it with, good
//    against a wound going bad: SalveMin to SalveMax herbal medicine. A message.
//
// ErrorOnce 81241366 (81241367 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXXI
    {
        public const string Millstone = "Fish_Pit_MillstoneRay", Skimmer = "Fish_Pit_CreamSkimmer", Splicing = "Fish_Pit_SplicingEel", Smoker = "Fish_Pit_SmokerFish";
        public const string ButterThought = "OS_PitThought_TheButterCame";
        public const int LoavesMin = 2, LoavesMax = 4, RopeMin = 15, RopeMax = 30, SalveMin = 2, SalveMax = 4;
        public const float Wide = 8f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 900; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn mill = null, skim = null, splice = null, smoker = null;
            int skims = 0, splices = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Millstone) { if (mill == null || Nearest(divers, f) < Nearest(divers, mill)) mill = f; }
                else if (d == Skimmer) { skims++; if (skim == null || Nearest(divers, f) < Nearest(divers, skim)) skim = f; }
                else if (d == Splicing) { splices++; if (splice == null || Nearest(divers, f) < Nearest(divers, splice)) splice = f; }
                else if (d == Smoker) { if (smoker == null || Nearest(divers, f) < Nearest(divers, smoker)) smoker = f; }
            }
            try
            {
                if (mill != null) Sack(map, mill, divers);
                if (skim != null && skims >= 2) Butter(map, skim, divers);
                if (splice != null && splices >= 2) Rope(map, splice, divers);
                if (smoker != null) Propolis(map, smoker, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXXI): " + e, 81241366); }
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

        // ---- the sack collected
        static void Sack(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("sack")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            ThingDef meal = DefDatabase<ThingDef>.GetNamedSilentFail("MealSimple");
            if (meal == null) return;
            seen.Add("sack");
            Drop(map, meal, Rand.RangeInclusive(LoavesMin, LoavesMax), who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*collected*", new Color(0.95f, 0.9f, 0.75f), 3.5f);
            Messages.Message("Against the wall of the drowned watermill, in the stack of sacks brought in and never collected, " + who.LabelShort + " found one with their own name on its tag; and the millstone ray ground it, there and then, and the meal came out of the stones already baked into loaves, warm, as if it had only been waiting for them to come and fetch it.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the butter comes
        static void Butter(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("butter")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("butter");
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i]) && divers[i].Position.InHorDistOf(f.Position, Wide)) Remember(divers[i], ButterThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*the butter's come*", new Color(1f, 0.95f, 0.6f), 4f);
            Messages.Message("In the drowned dairy the cream skimmers tipped their cream into the churn, and the churn began to turn by itself, slosh, slosh, slower and heavier, until with a thump the butter came; and " + who.LabelShort + " and everyone near enough had some, yellow and cold and salted, on a heel of bread from somewhere.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the rope finished
        static void Rope(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("rope")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("rope");
            Drop(map, ThingDefOf.Cloth, Rand.RangeInclusive(RopeMin, RopeMax), who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*laid up*", new Color(0.85f, 0.75f, 0.5f), 3.5f);
            Messages.Message("Two splicing eels walked the last length of the drowned ropewalk between them, backwards, step for step, and laid it up, three strands into one; and the rope made to order and never collected was finished at last, and they coiled it at " + who.LabelShort + "'s feet. The brown paper tag on it has no name, only a length.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the propolis
        static void Propolis(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("propolis")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("propolis");
            Drop(map, ThingDefOf.MedicineHerbal, Rand.RangeInclusive(SalveMin, SalveMax), who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*propolis*", new Color(0.9f, 0.7f, 0.35f), 3.5f);
            Messages.Message("In the smoker fish's cool white smoke the bees of the drowned apiary went quiet, and let " + who.LabelShort + " lift the top off a straw skep; and inside, round the comb, was the dark sticky propolis the bees seal their hives with, that keeps a wound from going bad. " + who.LabelShort + " took some, and the bees let them.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
