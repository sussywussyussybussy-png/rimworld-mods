// SPECIES EVENTS, XL (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first thirty-nine sets (PitSpeciesEvents.cs, II to XXXIX): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These
// five are for the brine vents' creatures, which had none of their own (the worms' and the gobies' warning of the
// vents' breath and the gold in the crust are PitVents.cs's, the fringehead's gape PitLayerFourLife.cs's).
//
//  - THE SNOWFALL (the yeti crab, by night): a yeti crab within four cells of a diver, one check in six: it combs the
//    hair of its arms, and the bacteria it farms there come off in a white cloud and go up through the hot water like
//    snow falling the wrong way (OS_PitThought_VentSnow, +2, a day). A message.
//  - THE BREAM'S KITCHEN (the boiling bream, by day): a boiling bream within four cells of a diver, one check in eight:
//    it holds a clam in a vent's jet in its lips until the shell gapes, cooked, and eats it. The diver has watched a
//    cook at work; they learn from it (Cooking, KitchenXp). A message.
//  - THE ASH SHOAL (the ash tetra, by day): an ash tetra within five cells of a diver, one check in six: the whole
//    shoal goes over them and down through a vent's shimmer and out the other side, dusted grey, turning all at once
//    like a thrown handful of ash (OS_PitThought_AshShoal, +2, a day). A message.
//  - THE WARM COIL (the vent eel, by night): a vent eel within three cells of a diver, one check in six: it is coiled
//    round a chimney, red as the stone, and the water round it is warm; the diver warms their hands at it. Any
//    hypothermia they have eases (by EelWarmth) and they relax (joy EelJoy). A message.
//  - THE WORM'S FLEECE (the Pompeii worm, by day): a diver within two cells of a Pompeii worm, one check in eight:
//    they touch the fleece of bacteria on its back, and its tail end down the tube is hot enough to cook in and its
//    head end in the water is cool, a hand apart (OS_PitThought_WormFleece, +1, a day). A message.
//
// ErrorOnce 81241435 (81241436 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXL
    {
        public const string Yeti = "Fish_Pit_YetiCrab", Bream = "Fish_Pit_BoilingBream", Tetra = "Fish_Pit_AshTetra",
            Eel = "Fish_Pit_VentEel", Worm = "Fish_Pit_PompeiiWorm";
        public const string SnowThought = "OS_PitThought_VentSnow", ShoalThought = "OS_PitThought_AshShoal", FleeceThought = "OS_PitThought_WormFleece";
        public const float KitchenXp = 600f, EelWarmth = 0.15f, EelJoy = 0.06f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1900; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn yeti = null, bream = null, tetra = null, eel = null, worm = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Yeti) { if (yeti == null || Nearest(divers, f) < Nearest(divers, yeti)) yeti = f; }
                else if (d == Bream) { if (bream == null || Nearest(divers, f) < Nearest(divers, bream)) bream = f; }
                else if (d == Tetra) { if (tetra == null || Nearest(divers, f) < Nearest(divers, tetra)) tetra = f; }
                else if (d == Eel) { if (eel == null || Nearest(divers, f) < Nearest(divers, eel)) eel = f; }
                else if (d == Worm) { if (worm == null || Nearest(divers, f) < Nearest(divers, worm)) worm = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (yeti != null && !day) Snowfall(map, yeti, divers);
                if (bream != null && day) Kitchen(map, bream, divers);
                if (tetra != null && day) Shoal(map, tetra, divers);
                if (eel != null && !day) Coil(map, eel, divers);
                if (worm != null && day) Fleece(map, worm, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XL): " + e, 81241435); }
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

        // ---- the snowfall
        static void Snowfall(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("yeti")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("yeti");
            Remember(who, SnowThought);
            for (int k = 0; k < 8; k++) FleckMaker.ThrowDustPuffThick(f.DrawPos + new Vector3(Rand.Range(-1f, 1f), 0f, Rand.Range(0f, 2.5f)), map, Rand.Range(0.6f, 1.2f), new Color(0.95f, 0.95f, 0.92f));
            MoteMaker.ThrowText(f.DrawPos, map, "*it snows upward*", new Color(0.95f, 0.95f, 1f), 3.5f);
            Messages.Message("The yeti crab by " + who.LabelShort + " combed the long white hair of its arms with its mouthparts, and the bacteria it farms there came off in a cloud and went up through the hot water past their lamp, slow and white, like snow falling the wrong way.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the bream's kitchen
        static void Kitchen(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("bream")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("bream");
            if (who.skills != null) who.skills.Learn(SkillDefOf.Cooking, KitchenXp, false, false);
            FleckMaker.ThrowHeatGlow(f.Position, map, 1.2f);
            MoteMaker.ThrowText(f.DrawPos, map, "*cooked*", new Color(1f, 0.6f, 0.35f), 3.5f);
            Messages.Message(who.LabelShort + " watched a boiling bream pick up a clam in its lips and hold it in a vent's jet, turning it, until the shell gaped open, done, and it ate it. Just long enough and no longer. " + who.LabelShort + " has cooked with less care than that, and will think about it the next time they are at the stove.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the ash shoal
        static void Shoal(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("tetra")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("tetra");
            Remember(who, ShoalThought);
            for (int k = 0; k < 10; k++) FleckMaker.ThrowDustPuff(who.DrawPos + Vector3Utility.FromAngleFlat(k * 36f) * Rand.Range(1f, 3f), map, 0.7f);
            MoteMaker.ThrowText(who.DrawPos + new Vector3(0f, 0f, 1f), map, "*a thrown handful of ash*", new Color(0.75f, 0.75f, 0.72f), 3.5f);
            Messages.Message("The ash tetras came over " + who.LabelShort + " in one shoal, hundreds, and down through a vent's shimmer and out the other side dusted grey, and turned all at once like a handful of ash thrown in the air, and were gone.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the warm coil
        static void Coil(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("eel")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("eel");
            bool cold = false;
            if (who.health != null)
            {
                Hediff chill = who.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
                if (chill != null) { cold = true; chill.Severity = Mathf.Max(0f, chill.Severity - EelWarmth); }
            }
            if (who.needs != null && who.needs.joy != null) who.needs.joy.GainJoy(EelJoy, JoyKindDefOf.Meditative);
            FleckMaker.ThrowHeatGlow(f.Position, map, 1.6f);
            MoteMaker.ThrowText(f.DrawPos, map, "*warm*", new Color(1f, 0.45f, 0.3f), 3.5f);
            Messages.Message("A vent eel lay coiled round a chimney by " + who.LabelShort + ", its body as red as the hot stone, and the water round it was warm as a bath. " + who.LabelShort + (cold ? " was cold to the bone and held their hands to it a long while." : " held their hands to it a while, for the pleasure of it."),
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the worm's fleece
        static void Fleece(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("worm")) return;
            Pawn who = Near(divers, f.Position, 2f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("worm");
            Remember(who, FleeceThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*hot and cold*", new Color(1f, 0.8f, 0.7f), 3.5f);
            Messages.Message(who.LabelShort + " touched the Pompeii worm's back, a fleece of white bacteria like a lamb's, before it pulled in, and through their glove the tube was hot enough to cook in at the bottom and cool at the top where its feathery head had been, a hand apart. It lives with its tail in the fire and its head in the cold, all its life.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
