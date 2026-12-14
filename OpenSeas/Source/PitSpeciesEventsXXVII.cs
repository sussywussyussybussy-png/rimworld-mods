// SPECIES EVENTS, XXVII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first twenty-six sets (PitSpeciesEvents.cs, II to XXVI): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These
// four (stratum life XXXV) had ways and uses of their own, but nothing that happened because of them.
//
//  - THE LOAD COMES THROUGH (the barge horse, the drowned canal lock): a barge horse within five cells of a diver, one
//    check in eight: it leans into its frayed tow line, and the line was never broken after all; a sunk narrowboat
//    comes grinding up through the open lock behind it, and the load under its sheet is timber, dry in the hold:
//    LoadMin to LoadMax wood by the diver. A message.
//  - THE RACE HOME (the tumbler, the drowned pigeon loft): RaceNeed tumblers or more on the layer and one within five
//    cells of a diver, one check in eight: they all go up off the roof at once and come down tumbling together, and
//    the racing clock on the shelf, still set, rings; every diver within eight cells is there for the finish
//    (OS_PitThought_RaceHome, +3, a day). A message.
//  - THE STARING CONTEST (the pupilfish, the open eye): a pupilfish within five cells of a diver, one check in eight:
//    it holds the diver's eye, and every other pupilfish on the layer turns to look too. The diver wins with a chance
//    of StareBase and StarePerLevel for each level of Shooting (OS_PitThought_StaredDown, +3, a day), or blinks first
//    (OS_PitThought_BlinkedFirst, -1, half a day). A message.
//  - THE FORTUNE TOLD TRUE (the fortune-teller, the drowned fairground, by night): a fortune-teller within five cells
//    of a diver, one check in eight: the ball clears all the way, and what the diver sees in it is something they are
//    about to do, and then they do it: an inspiration, if there is one they can have. A message.
//
// ErrorOnce 81241342 (81241343 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXVII
    {
        public const string Horse = "Fish_Pit_BargeHorse", Tumbler = "Fish_Pit_Tumbler", Pupil = "Fish_Pit_Pupilfish", Fortune = "Fish_Pit_FortuneJelly";
        public const string RaceThought = "OS_PitThought_RaceHome", WonThought = "OS_PitThought_StaredDown", LostThought = "OS_PitThought_BlinkedFirst";
        public const int LoadMin = 15, LoadMax = 35, RaceNeed = 3;
        public const float Wide = 8f, StareBase = 0.25f, StarePerLevel = 0.035f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1700; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn horse = null, tumbler = null, pupil = null, fortune = null;
            int tumblers = 0, pupils = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Horse) { if (horse == null || Nearest(divers, f) < Nearest(divers, horse)) horse = f; }
                else if (d == Tumbler) { tumblers++; if (tumbler == null || Nearest(divers, f) < Nearest(divers, tumbler)) tumbler = f; }
                else if (d == Pupil) { pupils++; if (pupil == null || Nearest(divers, f) < Nearest(divers, pupil)) pupil = f; }
                else if (d == Fortune) { if (fortune == null || Nearest(divers, f) < Nearest(divers, fortune)) fortune = f; }
            }
            try
            {
                if (horse != null) Load(map, horse, divers);
                if (tumbler != null && tumblers >= RaceNeed) Race(map, tumbler, tumblers, divers);
                if (pupil != null) Stare(map, pupil, pupils, divers);
                if (fortune != null) Told(map, fortune, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXVII): " + e, 81241342); }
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

        // ---- the load comes through
        static void Load(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("load")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("load");
            int n = Rand.RangeInclusive(LoadMin, LoadMax);
            Drop(map, ThingDefOf.WoodLog, n, who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*heave*", new Color(1f, 0.85f, 0.45f), 3.5f);
            Messages.Message("The barge horse in the drowned canal leaned into its frayed tow line, and the line was never broken after all: behind it, grinding, a sunk narrowboat came up through the open lock with its painted name still on the cabin side, and when " + who.LabelShort + " lifted the sheet over its hold the load under it was timber, dry. " + n + " wood. The horse let the line go slack and plodded off down the towpath, done.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the race home
        static void Race(Map map, FishPawn f, int n, List<Pawn> divers)
        {
            if (seen.Contains("race")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("race");
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i]) && divers[i].Position.InHorDistOf(f.Position, Wide)) Remember(divers[i], RaceThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*brrring*", new Color(0.6f, 1f, 0.75f), 3.5f);
            Messages.Message("All " + n + " tumblers went up off the roof of the drowned pigeon loft at once, as high as they could, and came down together tumbling over and over backwards like a handful of thrown leaves; and as the first of them touched the roof the racing clock on the shelf, still set for sixteen birds that never came home, rang. " + who.LabelShort + " and everyone near enough cheered the winner in. Nobody could say which one it was.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the staring contest
        static void Stare(Map map, FishPawn f, int n, List<Pawn> divers)
        {
            if (seen.Contains("stare")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("stare");
            int lvl = 0;
            if (who.skills != null) { SkillRecord sk = who.skills.GetSkill(SkillDefOf.Shooting); if (sk != null && !sk.TotallyDisabled) lvl = sk.Level; }
            bool won = Rand.Chance(Mathf.Clamp01(StareBase + StarePerLevel * lvl));
            Remember(who, won ? WonThought : LostThought);
            MoteMaker.ThrowText(f.DrawPos, map, won ? "*it blinked*" : "*blink*", new Color(1f, 0.8f, 0.35f), 3.5f);
            string others = n > 1 ? ", and one by one every other pupilfish on the eye turned round in the water to look at " + who.LabelShort + " too" : "";
            Messages.Message("A pupilfish hung in the water over the open eye and held " + who.LabelShort + "'s gaze" + others + ". " + (won ? who.LabelShort + " did not blink. In the end the pupilfish did, which a fish cannot do, and turned away, and the whole floor of the eye seemed to look somewhere else for a while." : "It did not blink. " + who.LabelShort + " did, in the end, and the pupilfish went on looking at them for a long time afterwards, as if it had learnt something."),
                new LookTargets(who), won ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the fortune told true
        static void Told(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("told")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            InspirationHandler ih = who.mindState != null ? who.mindState.inspirationHandler : null;
            if (ih == null || ih.Inspired) return;
            List<InspirationDef> can = new List<InspirationDef>();
            foreach (InspirationDef d in DefDatabase<InspirationDef>.AllDefsListForReading)
                if (d.Worker != null && d.Worker.InspirationCanOccur(who)) can.Add(d);
            if (can.Count == 0) return;
            InspirationDef pick = can.RandomElement();
            if (!ih.TryStartInspiration(pick, "the fortune-teller's ball", false)) return;
            seen.Add("told");
            MoteMaker.ThrowText(f.DrawPos, map, "*it is written*", new Color(0.85f, 0.7f, 1f), 3.5f);
            Messages.Message("The fortune-teller drifted up to " + who.LabelShort + " between the dark stalls of the drowned fairground, and this time the glass ball in its bell cleared all the way, and what " + who.LabelShort + " saw in it was themself, doing something, very soon; and they knew at once that they would. Inspired (" + pick.label + ").",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
