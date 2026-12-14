// SPECIES EVENTS, XXIX (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first twenty-eight sets (PitSpeciesEvents.cs, II to XXVIII): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These
// four are for the night creatures of stratum life XXXVII.
//
//  - THE STAR SHOWER (the upfall jelly, the upside-down sea): ShowerNeed upfall jellies or more on the layer and one
//    within five cells of a diver, one check in eight: every one of them lets go at once and falls upward together,
//    a shower of shooting stars going the wrong way, and every diver within eight cells of it sees it
//    (OS_PitThought_StarShower, +3, a day). A message.
//  - THE SHAVING MUG (the razorfish, the drowned barber's shop): a razorfish within five cells of a diver, one check in
//    eight: it leads them to the back of the shop, where a shaving mug on the shelf turns out to be full of the old
//    barber's tips, MugMin to MugMax silver. A message.
//  - THE SUIT IS FINISHED (the darning eel, the drowned tailor's shop): two darning eels or more on the layer and one
//    within five cells of a diver, one check in eight: they finish the half-made suit on a dummy between them, and it
//    is the diver's size: a collared shirt of good quality, of cloth, at their feet. A message.
//  - THE LULLABY (the nocturne carp, the drowned bandstand): a nocturne carp within five cells of a diver, one check in
//    eight, while some creature on the layer is hunting the divers: the band plays a lullaby, very softly, and every
//    creature within LullabyReach cells of the carp that was hunting stops, and forgets why. A message.
//
// ErrorOnce 81241357 (81241358 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXIX
    {
        public const string Upfall = "Fish_Pit_UpfallJelly", Razor = "Fish_Pit_Razorfish", Darning = "Fish_Pit_DarningEel", Nocturne = "Fish_Pit_NocturneCarp";
        public const string ShowerThought = "OS_PitThought_StarShower";
        public const int ShowerNeed = 3, MugMin = 10, MugMax = 25;
        public const float Wide = 8f, LullabyReach = 15f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1300; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn upfall = null, razor = null, darning = null, nocturne = null;
            int upfalls = 0, darnings = 0;
            bool hunted = false;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn a = all[i];
                if (a != null && !a.Dead && a.MentalStateDef != null && (a.MentalStateDef == MentalStateDefOf.Manhunter || a.MentalStateDef == MentalStateDefOf.ManhunterPermanent)) hunted = true;
                FishPawn f = a as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Upfall) { upfalls++; if (upfall == null || Nearest(divers, f) < Nearest(divers, upfall)) upfall = f; }
                else if (d == Razor) { if (razor == null || Nearest(divers, f) < Nearest(divers, razor)) razor = f; }
                else if (d == Darning) { darnings++; if (darning == null || Nearest(divers, f) < Nearest(divers, darning)) darning = f; }
                else if (d == Nocturne) { if (nocturne == null || Nearest(divers, f) < Nearest(divers, nocturne)) nocturne = f; }
            }
            try
            {
                if (upfall != null && upfalls >= ShowerNeed) Shower(map, upfall, divers);
                if (razor != null) Mug(map, razor, divers);
                if (darning != null && darnings >= 2) Suit(map, darning, divers);
                if (nocturne != null && hunted) Lullaby(map, nocturne, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXIX): " + e, 81241357); }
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

        // ---- the star shower
        static void Shower(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("shower")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("shower");
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i]) && divers[i].Position.InHorDistOf(f.Position, Wide)) Remember(divers[i], ShowerThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*a star shower*", new Color(0.85f, 0.9f, 1f), 4f);
            Messages.Message("In the upside-down sea every upfall jelly on the bright floor let go at once, and they all fell upward together into the dark, trailing their light: a shower of shooting stars going the wrong way, for a long minute, and " + who.LabelShort + " and everyone near enough stood and watched them go until the last was out of sight.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the shaving mug
        static void Mug(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("mug")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("mug");
            int n = Rand.RangeInclusive(MugMin, MugMax);
            Drop(map, ThingDefOf.Silver, n, who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*tips*", new Color(0.8f, 0.85f, 0.9f), 3.5f);
            Messages.Message("The razorfish swam ahead of " + who.LabelShort + " through the drowned barber's shop to the back, past the chairs and the jars of blue disinfectant, and tapped its edge on a shaving mug on the shelf; and the mug turned out to be full of the old barber's tips: " + n + " silver, and a button.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the suit is finished
        static void Suit(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("suit")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            ThingDef shirt = DefDatabase<ThingDef>.GetNamedSilentFail("Apparel_CollarShirt");
            if (shirt == null) return;
            seen.Add("suit");
            Thing t = ThingMaker.MakeThing(shirt, shirt.MadeFromStuff ? ThingDefOf.Cloth : null);
            CompQuality cq = t.TryGetComp<CompQuality>();
            if (cq != null) cq.SetQuality(QualityCategory.Good, ArtGenerationContext.Outsider);
            GenPlace.TryPlaceThing(t, who.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(f.DrawPos, map, "*finished*", new Color(0.9f, 0.8f, 0.6f), 3.5f);
            Messages.Message("The darning eels of the drowned tailor's shop went in and out of the half-made suit on one of the dummies, two of them, one from each side, quick as a pair of sewing machines, and took the tacking out, and pressed the seams flat with their bellies; and when they were done the shirt of it was finished, and it was exactly " + who.LabelShort + "'s size.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the lullaby
        static void Lullaby(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("lullaby")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            int calmed = 0;
            List<Pawn> all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < all.Count; i++)
            {
                Pawn a = all[i];
                if (a == null || a.Dead || a.RaceProps.Humanlike || a.mindState == null || a.mindState.mentalStateHandler == null) continue;
                if (PitLeviathan.Is(a.def.defName)) continue;                                   // not a leviathan: it does not hear lullabies
                if (!a.Position.InHorDistOf(f.Position, LullabyReach)) continue;
                MentalStateDef ms = a.MentalStateDef;
                if (ms != MentalStateDefOf.Manhunter && ms != MentalStateDefOf.ManhunterPermanent) continue;
                a.mindState.mentalStateHandler.CurState.RecoverFromState();
                calmed++;
            }
            if (calmed == 0) return;
            seen.Add("lullaby");
            MoteMaker.ThrowText(f.DrawPos, map, "*a lullaby*", new Color(1f, 0.85f, 0.45f), 4f);
            Messages.Message("Over the drowned bandstand the nocturne carp moved its fins, and from nowhere the band played a lullaby, very softly, the oldest one; and " + calmed + (calmed == 1 ? " creature that was hunting " + who.LabelShort + " and the others stopped, and drifted, and forgot why." : " creatures that were hunting " + who.LabelShort + " and the others stopped, and drifted, and forgot why."),
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
