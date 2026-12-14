// SPECIES EVENTS, XLIV (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first forty-three sets (PitSpeciesEvents.cs, II to XLIII): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. One is
// for the fallen stars, one for the jellyfish bloom, one for the amber trench and two for the brinicle field.
//
//  - THE ANGEL'S FLIGHT (the sea angel, by day): a sea angel within four cells of a diver, one check in six: it flaps
//    past their faceplate on its two little wings, so small and so like an angel in a church window that the diver
//    laughs out loud in their helmet (recreation +AngelJoy). A message.
//  - THE TURTLE'S SUPPER (the leatherback, by night): a leatherback within six cells of a diver with a stinging jelly
//    (a lion's mane, a box jelly, a man o' war or a lantern jelly) within JellyReach of the diver, one check in five:
//    it comes through the bloom with its mouth open and eats them, up to TurtleEats, as if the diver were not there,
//    and the water round the diver is clear. A message.
//  - THE HUDDLE (the emperor penguin, by night): an emperor penguin within five cells of a diver who has hypothermia,
//    one check in four: the penguins of the field shuffle in round them in a huddle, backs to the cold, and take them
//    into the middle until they have stopped shaking (hypothermia less by HuddleWarm). A message.
//  - THE LIVE BIRTH (the ichthyosaur, by night): an ichthyosaur within six cells of a diver, not hunting them, one check
//    in eight: she gives birth in front of them, tail first as ichthyosaurs always have, and the calf turns and swims
//    up to breathe on its own (OS_PitThought_LiveBirth, +4, two days). A message.
//  - THE SPIDER'S LEGS (the giant sea spider, by night): a giant sea spider within four cells of a diver, one check in
//    six: it walks over them on its long legs, and with a lamp behind it the diver sees that its gut runs down inside
//    every leg, and its heart pumps with them, and understands a body a little better (Medicine, SpiderXp). A message.
//
// ErrorOnce 81241480 (81241481 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXLIV
    {
        public const string Angel = "Fish_Pit_SeaAngel", Turtle = "Fish_Pit_Leatherback", Penguin = "Fish_Pit_EmperorPenguin",
            Ichthyo = "Fish_Pit_Ichthyosaur", Spider = "Fish_Pit_GiantSeaSpider";
        public static readonly string[] Jellies = { "Fish_Pit_LionsMane", "Fish_Pit_BoxJelly", "Fish_Pit_ManOWar", "Fish_Pit_LanternJelly" };
        public const string BirthThought = "OS_PitThought_LiveBirth";
        public const float AngelJoy = 0.25f, JellyReach = 7f, HuddleWarm = 0.25f, SpiderXp = 300f;
        public const int TurtleEats = 3;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 600; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn angel = null, turtle = null, penguin = null, ichthyo = null, spider = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Angel) { if (angel == null || Nearest(divers, f) < Nearest(divers, angel)) angel = f; }
                else if (d == Turtle) { if (turtle == null || Nearest(divers, f) < Nearest(divers, turtle)) turtle = f; }
                else if (d == Penguin) { if (penguin == null || Nearest(divers, f) < Nearest(divers, penguin)) penguin = f; }
                else if (d == Ichthyo) { if (ichthyo == null || Nearest(divers, f) < Nearest(divers, ichthyo)) ichthyo = f; }
                else if (d == Spider) { if (spider == null || Nearest(divers, f) < Nearest(divers, spider)) spider = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (angel != null && day) AngelsFlight(map, angel, divers);
                if (turtle != null && !day) TurtlesSupper(map, turtle, divers, all);
                if (penguin != null && !day) Huddle(map, penguin, divers);
                if (ichthyo != null && !day) LiveBirth(map, ichthyo, divers);
                if (spider != null && !day) SpidersLegs(map, spider, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XLIV): " + e, 81241480); }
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

                // ---- the angel's flight
        static void AngelsFlight(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("angel")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || who.needs == null || who.needs.joy == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("angel");
            who.needs.joy.GainJoy(AngelJoy, JoyKindDefOf.Meditative);
            MoteMaker.ThrowText(f.DrawPos, map, "*flap flap*", new Color(0.85f, 0.9f, 1f), 3.5f);
            Messages.Message("A sea angel flapped past " + who.LabelShort + "'s faceplate on its two little wings, no bigger than a fingernail, clear as glass with an orange heart, so exactly like an angel in a church window that " + who.LabelShort + " laughed out loud inside their helmet and could not stop for a while.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the turtle's supper
        static void TurtlesSupper(Map map, FishPawn f, List<Pawn> divers, IReadOnlyList<Pawn> all)
        {
            if (seen.Contains("turtle")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 5f)) return;
            List<FishPawn> eat = new List<FishPawn>();
            for (int i = 0; i < all.Count && eat.Count < TurtleEats; i++)
            {
                FishPawn j = all[i] as FishPawn;
                if (!Wild(j) || j.Downed || Array.IndexOf(Jellies, j.Fish.defName) < 0) continue;
                if ((j.Position - who.Position).LengthHorizontal <= JellyReach) eat.Add(j);
            }
            if (eat.Count == 0) return;
            seen.Add("turtle");
            for (int i = 0; i < eat.Count; i++)
            {
                MoteMaker.ThrowText(eat[i].DrawPos, map, "*gulp*", new Color(0.6f, 0.7f, 0.8f), 3f);
                eat[i].Destroy(DestroyMode.Vanish);
            }
            Messages.Message("A leatherback as big as a cart came through the bloom by " + who.LabelShort + " with its mouth open and ate the stinging jellies round them, " + eat.Count + " of them, threads and all, one after another, as if " + who.LabelShort + " were not there. Its throat is lined with spines that point inward, so nothing it swallows comes back. The water round " + who.LabelShort + " is clear now.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the huddle
        static void Huddle(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("penguin")) return;
            Pawn who = null;
            for (int i = 0; i < divers.Count && who == null; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || !p.Position.InHorDistOf(f.Position, 5f) || p.health == null) continue;
                Hediff h = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
                if (h != null && h.Severity > 0.05f) who = p;
            }
            if (who == null || !Rand.Chance(1f / 4f)) return;
            seen.Add("penguin");
            Hediff cold = who.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
            if (cold != null) cold.Severity = Mathf.Max(0f, cold.Severity - HuddleWarm);
            MoteMaker.ThrowText(who.DrawPos, map, "*the huddle*", new Color(0.95f, 0.95f, 0.85f), 3.5f);
            Messages.Message("The emperor penguins of the field came shuffling in round " + who.LabelShort + ", who was shaking with cold, and closed up in a huddle with their backs to the brinicles and " + who.LabelShort + " in the middle, and stayed like that, swaying, until " + who.LabelShort + " had stopped shaking. Then they shuffled off again, one at a time, as if nothing had happened.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the live birth
        static void LiveBirth(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("ichthyo")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || (f.mindState != null && f.mindState.enemyTarget == who) || !Rand.Chance(1f / 8f)) return;
            seen.Add("ichthyo");
            Remember(who, BirthThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*a calf*", new Color(1f, 0.85f, 0.6f), 3.5f);
            Messages.Message("An ichthyosaur gave birth in front of " + who.LabelShort + " in the amber trench at night: tail first, the way they always have, so that the calf would not drown before it was out; and the calf turned in the water, all eyes, and swam straight up to breathe on its own, and its mother went up after it. Nobody has seen that for a very long time.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the spider's legs
        static void SpidersLegs(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("spider")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("spider");
            if (who.skills != null) who.skills.Learn(SkillDefOf.Medicine, SpiderXp, false, false);
            MoteMaker.ThrowText(f.DrawPos, map, "*tick tick tick*", new Color(0.9f, 0.6f, 0.5f), 3.5f);
            Messages.Message("A giant sea spider walked over " + who.LabelShort + " on its long legs, slowly, a foot at a time, and with " + who.LabelShort + "'s lamp behind it they could see right into it: its gut runs down inside every leg to the tip, and the legs pump its blood as it walks, because it has almost no body to keep a heart in. " + who.LabelShort + " understands bodies a little better now, and their own.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
