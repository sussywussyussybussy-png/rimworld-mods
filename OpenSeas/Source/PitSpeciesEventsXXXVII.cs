// SPECIES EVENTS, XXXVII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first thirty-six sets (PitSpeciesEvents.cs, II to XXXVI): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These
// five are for creatures of the sponge cathedral, which had only the sponge hermit's of its own.
//
//  - WRITTEN IN LIGHT (the pyrosome): a diver standing in the dark (ground glow under Dark) within five cells of a
//    pyrosome, one check in six: it lights up where they touch it, a ring of light running along the tube, and they
//    write their name on it with a finger and watch it fade (OS_PitThought_WroteInLight, +3, a day). A message.
//  - THE LATTICE CRAB'S OFFERING (the lattice crab): a lattice crab within three cells of a diver, one check in eight:
//    it has been carrying a broken piece of sponge lattice about on its back, and puts it down at the diver's feet and
//    goes off without it. Glass, 2-4.
//  - SEEN THROUGH (the glass octopus): a glass octopus within four cells of a diver, one check in six: it settles on a
//    sponge in front of them, and they can see through it the little heart going and the shrimp it ate this morning
//    (joy +0.12). A message.
//  - THE LIGHT THAT BIT (the deep angler): a diver in the dark within six cells of a deep angler, one check in eight:
//    they see a little light bobbing between the pillars, and go towards it, and reach for it, and the angler under it
//    bites (Bite 4 from the angler; OS_PitThought_AnglerBit, -2, a day). A message.
//  - THE OLD ONE (the rockfish): a rockfish within four cells of a diver, one check in eight: it stays still to be looked
//    at, the rings on its scales as close as the rings in an oak, more of them than anybody in the colony has years
//    (OS_PitThought_OldRockfish, +2, a day). A message.
//
// ErrorOnce 81241410 (81241411 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXXVII
    {
        public const string Pyro = "Fish_Pit_Pyrosome", Crab = "Fish_Pit_LatticeCrab", Octo = "Fish_Pit_GlassOctopus",
            Angler = "Fish_Pit_DeepAngler", Rock = "Fish_Pit_Rockfish";
        public const string LightThought = "OS_PitThought_WroteInLight", BitThought = "OS_PitThought_AnglerBit", OldThought = "OS_PitThought_OldRockfish";
        public const float Dark = 0.3f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1100; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn pyro = null, crab = null, octo = null, angler = null, rock = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Pyro) { if (pyro == null || Nearest(divers, f) < Nearest(divers, pyro)) pyro = f; }
                else if (d == Crab) { if (crab == null || Nearest(divers, f) < Nearest(divers, crab)) crab = f; }
                else if (d == Octo) { if (octo == null || Nearest(divers, f) < Nearest(divers, octo)) octo = f; }
                else if (d == Angler) { if (angler == null || Nearest(divers, f) < Nearest(divers, angler)) angler = f; }
                else if (d == Rock) { if (rock == null || Nearest(divers, f) < Nearest(divers, rock)) rock = f; }
            }
            try
            {
                if (pyro != null) Written(map, pyro, divers);
                if (crab != null) Offering(map, crab, divers);
                if (octo != null) SeenThrough(map, octo, divers);
                if (angler != null) Bit(map, angler, divers);
                if (rock != null) OldOne(map, rock, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXXVII): " + e, 81241410); }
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

        static Pawn NearInDark(Map map, List<Pawn> divers, IntVec3 c, float r)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || (p.Position - c).LengthHorizontal > r) continue;
                if (map.glowGrid.GroundGlowAt(p.Position, false, false) >= Dark) continue;
                return p;
            }
            return null;
        }

        static void Remember(Pawn p, string def)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        // ---- written in light
        static void Written(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("light")) return;
            Pawn who = NearInDark(map, divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("light");
            Remember(who, LightThought);
            FleckMaker.ThrowLightningGlow(f.DrawPos, map, 1.6f);
            MoteMaker.ThrowText(f.DrawPos, map, who.LabelShort, new Color(0.6f, 0.95f, 1f), 4f);
            Messages.Message(who.LabelShort + " touched a pyrosome drifting between the pillars in the dark, and it lit up where their hand was, a ring of blue light running all down it; so they wrote their name on it with one finger, and watched it go out a letter at a time.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the lattice crab's offering
        static void Offering(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("crab")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("crab");
            ThingDef glass = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitGlass");
            if (glass != null)
            {
                Thing t = ThingMaker.MakeThing(glass);
                t.stackCount = Rand.RangeInclusive(2, 4);
                GenPlace.TryPlaceThing(t, who.Position, map, ThingPlaceMode.Near);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*clink*", new Color(0.9f, 0.95f, 1f), 3.5f);
            Messages.Message("A lattice crab that had been carrying a broken piece of sponge lattice about on its back like a roof came up to " + who.LabelShort + ", put it down at their feet, and went off without it.",
                new LookTargets(new TargetInfo(who.Position, map)), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- seen through
        static void SeenThrough(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("octo")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("octo");
            if (who.needs != null && who.needs.joy != null) who.needs.joy.GainJoy(0.12f, JoyKindDefOf.Meditative);
            MoteMaker.ThrowText(f.DrawPos, map, "*thump thump*", new Color(1f, 0.8f, 0.85f), 3.5f);
            Messages.Message("A glass octopus settled on a sponge in front of " + who.LabelShort + " and let itself be looked at: right through it they could see its little heart going, and its eyes, and the shrimp it had eaten that morning.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the light that bit
        static void Bit(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("angler")) return;
            Pawn who = NearInDark(map, divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("angler");
            who.TakeDamage(new DamageInfo(DamageDefOf.Bite, 4f, 0f, -1f, f));
            Remember(who, BitThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*snap*", new Color(1f, 0.6f, 0.5f), 3.5f);
            Messages.Message(who.LabelShort + " saw a little light bobbing between the pillars in the dark, and went after it, and reached out for it; and the deep angler under it bit them.",
                new LookTargets(who), MessageTypeDefOf.NegativeEvent, false);
        }

        // ---- the old one
        static void OldOne(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("rock")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("rock");
            Remember(who, OldThought);
            MoteMaker.ThrowText(f.DrawPos, map, "...", new Color(0.9f, 0.8f, 0.65f), 3.5f);
            Messages.Message("A rockfish held still in the lee of a sponge for " + who.LabelShort + " to look at. The rings on its scales were as close as the rings in an oak, and there were more of them than anybody in the colony had years.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
