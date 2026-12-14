// SPECIES EVENTS, XIX (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first eighteen sets (PitSpeciesEvents.cs, II to XVIII): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four
// (stratum life XXVII) had ways and uses of their own, but nothing that happened because of them.
//
//  - THE LENS (the lanternshark, the drowned lighthouse): a lanternshark within five cells of a diver, one check in ten:
//    it goes round the great lamp so close that its lights shine through the lens, and the diver sees the flaws in the
//    old glass and knocks the cracked prisms loose (LensMin to LensMax pit glass at the diver's feet). A message.
//  - THE GUARD OF HONOUR (the needlefish, the drowned lido): a needlefish within five cells of a diver, one check in
//    ten: the whole lido's needlefish go off the boards one after another in an arch over the diver's head as they walk
//    along the pool, like a guard of honour (OS_PitThought_GuardOfHonour, +3, a day). A message.
//  - THE LATE SHOW (the watchman goby, the drowned cinema): a watchman goby within five cells of a diver, one check in
//    eight: its blind shrimp, digging out its burrow under the seats, turns up what fell there during the pictures
//    (ShowMin to ShowMax chocolate at the diver's feet). A message.
//  - THE WIND-DOWN (the cowfish, the drowned toyshop): a cowfish within five cells of a diver, one check in ten: it
//    paddles slower and slower and settles beside a broken clockwork toy, just as a toy winds down, and the diver,
//    looking at the two of them, sees what is wrong with the toy (Crafting +WindXp). A message.
//
// ErrorOnce 81241288 (81241289 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXIX
    {
        public const string Shark = "Fish_Pit_Lanternshark", Needle = "Fish_Pit_Needlefish", Goby = "Fish_Pit_WatchmanGoby", Cow = "Fish_Pit_Cowfish";
        public const string GuardThought = "OS_PitThought_GuardOfHonour";
        public const float WindXp = 250f;
        public const int LensMin = 2, LensMax = 5, ShowMin = 1, ShowMax = 3;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1100; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn shark = null, needle = null, goby = null, cow = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Shark) { if (shark == null || Nearest(divers, f) < Nearest(divers, shark)) shark = f; }
                else if (d == Needle) { if (needle == null || Nearest(divers, f) < Nearest(divers, needle)) needle = f; }
                else if (d == Goby) { if (goby == null || Nearest(divers, f) < Nearest(divers, goby)) goby = f; }
                else if (d == Cow) { if (cow == null || Nearest(divers, f) < Nearest(divers, cow)) cow = f; }
            }
            try
            {
                if (shark != null) Lens(map, shark, divers);
                if (needle != null) Guard(map, needle, divers);
                if (goby != null) LateShow(map, goby, divers);
                if (cow != null) WindDown(map, cow, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XIX): " + e, 81241288); }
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

        // ---- the lens
        static void Lens(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("lens")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            ThingDef glass = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitGlass");
            if (glass == null) return;
            seen.Add("lens");
            Drop(map, glass, Rand.RangeInclusive(LensMin, LensMax), who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*through the lens*", new Color(0.6f, 0.8f, 1f), 3.5f);
            Messages.Message("A lanternshark went round the great lamp at the bottom of the drowned lighthouse so close that its blue lights shone through the lens from behind, and in that light " + who.LabelShort + " could see every flaw in the old glass, the cracks, the bubbles, the prisms that had come loose in their frames. They knocked the cracked ones out. The lamp turned on without them.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the guard of honour
        static void Guard(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("guard")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("guard");
            Remember(who, GuardThought);
            MoteMaker.ThrowText(who.DrawPos, map, "*a guard of honour*", new Color(0.85f, 0.95f, 1f), 3.5f);
            Messages.Message("As " + who.LabelShort + " walked along the edge of the pool in the drowned lido, the needlefish went off the diving boards one after another, every one of them, and each came down on the far side of " + who.LabelShort + " without a splash, so that for the whole length of the pool there was an arch of silver going over their head, like the crossed swords at a wedding. At the end it stopped.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the late show
        static void LateShow(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("show")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            ThingDef choc = DefDatabase<ThingDef>.GetNamedSilentFail("Chocolate");
            if (choc == null) return;
            seen.Add("show");
            Drop(map, choc, Rand.RangeInclusive(ShowMin, ShowMax), who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*under the seats*", new Color(1f, 0.85f, 0.5f), 3.5f);
            Messages.Message("The watchman goby at the end of the row sat watching while its blind shrimp dug out their burrow under the seats of the drowned cinema, bulldozing out sand and popcorn and ticket stubs, and then a bar of chocolate, still in its paper, dropped by somebody during the big picture and never found in the dark. " + who.LabelShort + " picked it up. The goby watched them do it.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the wind-down
        static void WindDown(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("wind")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("wind");
            if (who.skills != null)
            {
                SkillRecord sk = who.skills.GetSkill(SkillDefOf.Crafting);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(WindXp, true);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*wound down*", new Color(1f, 0.9f, 0.5f), 3.5f);
            Messages.Message("A cowfish on a shelf of the drowned toyshop paddled slower, and slower, just as a toy does when the spring is nearly out, and settled at last beside a clockwork tin bird that had stopped long ago with one wing up. " + who.LabelShort + " looked from the one to the other and saw, all at once, what was wrong with the bird: the spring had slipped its catch. They have been seeing how things go together more clearly since.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
