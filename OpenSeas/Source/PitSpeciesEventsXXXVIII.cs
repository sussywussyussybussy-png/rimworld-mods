// SPECIES EVENTS, XXXVIII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first thirty-seven sets (PitSpeciesEvents.cs, II to XXXVII): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These
// six are for the blazing reef's own creatures, which had only the mimic octopus's of their own.
//
//  - THE CRAB'S GARDEN (the coral-backed crab): a coral-backed crab within three cells of a diver, one check in eight:
//    it settles and the coral on its back opens, every polyp out, and there are tiny fish living in it, a whole reef
//    walking about on a crab (OS_PitThought_CrabsGarden, +2, a day). A message.
//  - CHASED OFF (the clown triggerfish): by day, a diver within three cells of a clown triggerfish, one check in six: it
//    comes at them out of its patch, plate-sized and furious, and nips (Bite 3 from it), and follows them a good way
//    to be sure (OS_PitThought_TriggerChased, -1, a day). A message.
//  - THE GULP (the hairy frogfish): a hairy frogfish with a small creature (body size under FrogfishMax, not a
//    leviathan) within three cells of it and a diver within six, one check in six: it swallows it whole, faster than
//    anybody can see its mouth open, and the small creature is gone (destroyed, no body). Joy +0.06 for the diver. A
//    message.
//  - THE MORAY'S HOLE (the night moray): by day, a diver within four cells of a night moray, one check in eight: the
//    head in the hole opens and shuts its mouth at them, a cleaner shrimp walks out of it, and at the back of the hole
//    is a diver's old knife, which the moray lets them take (a knife, or failing one silver 10-20). A message.
//  - THE BOBBIT'S STRIKE (the bobbit worm): at night, a diver within three cells of a bobbit worm, one check in six:
//    they step near its feelers in the sand, and it comes up out of the sand and cuts (Cut 5 from it;
//    OS_PitThought_BobbitStruck, -2, a day). A message.
//  - THE GOLDEN PASS (the golden manta, the reef's rare visitor): a diver within six cells of a golden manta, one check
//    in four: it comes over them low and slow, wider than a boat, its shadow gold on the sand round them
//    (OS_PitThought_GoldenManta, +4, two days). A message.
//
// ErrorOnce 81241422 (81241423 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXXVIII
    {
        public const string Crab = "Fish_Pit_CoralbackCrab", Trigger = "Fish_Pit_ClownTrigger", Frog = "Fish_Pit_HairyFrogfish",
            Moray = "Fish_Pit_NightMoray", Bobbit = "Fish_Pit_BobbitWorm", Manta = "Fish_Pit_GoldenManta";
        public const string GardenThought = "OS_PitThought_CrabsGarden", ChasedThought = "OS_PitThought_TriggerChased", BobbitThought = "OS_PitThought_BobbitStruck", MantaThought = "OS_PitThought_GoldenManta";
        public const float FrogfishMax = 0.35f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1300; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn crab = null, trig = null, frog = null, moray = null, bobbit = null, manta = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Crab) { if (crab == null || Nearest(divers, f) < Nearest(divers, crab)) crab = f; }
                else if (d == Trigger) { if (trig == null || Nearest(divers, f) < Nearest(divers, trig)) trig = f; }
                else if (d == Frog) { if (frog == null || Nearest(divers, f) < Nearest(divers, frog)) frog = f; }
                else if (d == Moray) { if (moray == null || Nearest(divers, f) < Nearest(divers, moray)) moray = f; }
                else if (d == Bobbit) { if (bobbit == null || Nearest(divers, f) < Nearest(divers, bobbit)) bobbit = f; }
                else if (d == Manta) { if (manta == null || Nearest(divers, f) < Nearest(divers, manta)) manta = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (crab != null) Garden(map, crab, divers);
                if (trig != null && day) Chased(map, trig, divers);
                if (frog != null) Gulp(map, frog, divers, all);
                if (moray != null && day) Hole(map, moray, divers);
                if (bobbit != null && !day) Strike(map, bobbit, divers);
                if (manta != null) Pass(map, manta, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXXVIII): " + e, 81241422); }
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

        // ---- the crab's garden
        static void Garden(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("crab")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("crab");
            Remember(who, GardenThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*the polyps open*", new Color(1f, 0.6f, 0.55f), 3.5f);
            Messages.Message("A coral-backed crab settled on the sand in front of " + who.LabelShort + " and the coral on its back opened, every polyp out and feeding. There were fish living in it, tiny ones, in and out of the branches: a whole reef, walking about on a crab.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- chased off
        static void Chased(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("trigger")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("trigger");
            who.TakeDamage(new DamageInfo(DamageDefOf.Bite, 3f, 0f, -1f, f));
            Remember(who, ChasedThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*nip! nip!*", new Color(1f, 0.6f, 0.3f), 3.5f);
            Messages.Message(who.LabelShort + " came too near a clown triggerfish's patch of the reef, and it came at them out of it, a fish the size of a dinner plate and furious with it, and nipped them, and followed them a good way off to be sure.",
                new LookTargets(who), MessageTypeDefOf.NegativeEvent, false);
        }

        // ---- the gulp
        static void Gulp(Map map, FishPawn f, List<Pawn> divers, IReadOnlyList<Pawn> all)
        {
            if (seen.Contains("frog")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            FishPawn prey = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn q = all[i] as FishPawn;
                if (q == null || q == f || !Wild(q) || q.def.race == null || q.def.race.baseBodySize >= FrogfishMax || PitLeviathan.Is(q.Fish.defName)) continue;
                if (!q.Position.InHorDistOf(f.Position, 3f)) continue;
                prey = q; break;
            }
            if (prey == null) return;
            seen.Add("frog");
            string what = prey.Fish.label;
            prey.Destroy(DestroyMode.Vanish);
            if (who.needs != null && who.needs.joy != null) who.needs.joy.GainJoy(0.06f, JoyKindDefOf.Meditative);
            MoteMaker.ThrowText(f.DrawPos, map, "*gulp*", new Color(0.8f, 0.7f, 0.4f), 3.5f);
            Messages.Message(who.LabelShort + " was watching " + Find.ActiveLanguageWorker.WithIndefiniteArticle(what) + " nosing about by a lump of weed on the reef, and then it was not there. The weed was a hairy frogfish, and nobody saw its mouth open.",
                new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the moray's hole
        static void Hole(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("moray")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("moray");
            if (DefDatabase<ThingDef>.GetNamedSilentFail("MeleeWeapon_Knife") != null) Give(map, who.Position, "MeleeWeapon_Knife", 1);
            else Give(map, who.Position, "Silver", Rand.RangeInclusive(10, 20));
            MoteMaker.ThrowText(f.DrawPos, map, "*gape... gape...*", new Color(0.7f, 0.9f, 0.4f), 3.5f);
            Messages.Message("The night moray's head in its hole opened and shut its mouth at " + who.LabelShort + ", the way they do to breathe, and a little cleaner shrimp walked out of it. At the back of the hole, behind the moray, was a diver's old knife. It let them reach past it and take it.",
                new LookTargets(new TargetInfo(who.Position, map)), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the bobbit's strike
        static void Strike(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("bobbit")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("bobbit");
            who.TakeDamage(new DamageInfo(DamageDefOf.Cut, 5f, 0f, -1f, f));
            Remember(who, BobbitThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*snick*", new Color(0.9f, 0.5f, 0.6f), 3.5f);
            Messages.Message(who.LabelShort + " stepped near five little feelers standing up out of the reef's sand in the dark, and something came up out of the sand faster than they could see and cut them, and went back down. A bobbit worm, two people long, and only the jaws ever show.",
                new LookTargets(who), MessageTypeDefOf.NegativeEvent, false);
        }

        // ---- the golden pass
        static void Pass(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("manta")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 4f)) return;
            seen.Add("manta");
            Remember(who, MantaThought);
            MoteMaker.ThrowText(who.DrawPos + new Vector3(0f, 0f, 1f), map, "*a gold shadow*", new Color(1f, 0.85f, 0.4f), 4f);
            Messages.Message("The golden manta came over " + who.LabelShort + " low and slow, wider than a boat, close enough to touch, and its shadow on the sand round them was gold. It did not hurry. It went on over the coral and was gone.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
