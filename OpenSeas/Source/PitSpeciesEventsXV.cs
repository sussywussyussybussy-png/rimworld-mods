// SPECIES EVENTS, XV (13 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first fourteen sets (PitSpeciesEvents.cs, II to XIV): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four
// (stratum life XXIII) had ways and uses of their own, but nothing that happened because of them.
//
//  - THE PASSING (the whale louse, the leviathan's road): a whale louse within five cells of a diver, one check in ten:
//    lice come down out of the dark like snow, shaken off something going over, and the diver looks up and sees a belly
//    going by overhead that takes a long time to go by (OS_PitThought_UnderTheBelly, +2, a day). A message.
//  - THE LANDING (the flying fish, the drowned sky): a flying fish within five cells of a diver, one check in eight: the
//    shoal goes up gliding, and some come down short and land at the diver's feet, the way they land on decks and fed
//    the sailors (LandMin to LandMax flying fish at the diver's feet). A message.
//  - THE HEARTBEAT (the heart urchin, the beating heart): a heart urchin within four cells of a diver, one check in ten:
//    the urchins all pulse in time with the heart, and the diver lies down among them a moment and their own heart
//    falls into step (rest +BeatRest). A message.
//  - THE STONE THAT BREATHED (the stonefish, the drowned hall): a stonefish within four cells of a diver, one check in
//    eight: the diver's foot is coming down on a stone at a statue's feet when the stone breathes, and the foot stops in
//    the air; and they go over and over after what you do for a stonefish's sting, hot water and the rest (Medicine
//    +StoneXp). A message.
//
// ErrorOnce 81241269 (81241270 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXV
    {
        public const string Louse = "Fish_Pit_WhaleLouse", Flying = "Fish_Pit_FlyingFish", Urchin = "Fish_Pit_HeartUrchin", Stone = "Fish_Pit_Stonefish";
        public const string BellyThought = "OS_PitThought_UnderTheBelly";
        public const float BeatRest = 0.15f, StoneXp = 250f;
        public const int LandMin = 1, LandMax = 3;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1500; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn louse = null, flyer = null, urchin = null, stone = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Louse) { if (louse == null || Nearest(divers, f) < Nearest(divers, louse)) louse = f; }
                else if (d == Flying) { if (flyer == null || Nearest(divers, f) < Nearest(divers, flyer)) flyer = f; }
                else if (d == Urchin) { if (urchin == null || Nearest(divers, f) < Nearest(divers, urchin)) urchin = f; }
                else if (d == Stone) { if (stone == null || Nearest(divers, f) < Nearest(divers, stone)) stone = f; }
            }
            try
            {
                if (louse != null) Passing(map, louse, divers);
                if (flyer != null) Landing(map, flyer, divers);
                if (urchin != null) Heartbeat(map, urchin, divers);
                if (stone != null) Breathed(map, stone, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XV): " + e, 81241269); }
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

        // ---- the passing
        static void Passing(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("passing")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("passing");
            Remember(who, BellyThought);
            MoteMaker.ThrowText(who.DrawPos, map, "*something went over*", new Color(0.75f, 0.8f, 0.9f), 3.5f);
            Messages.Message("Whale lice began to come down round " + who.LabelShort + " on the leviathan's road, out of the dark overhead, slowly, like snow: dozens, then hundreds, pale flat things with hooks for feet, landing on their shoulders and in the floor's grooves. Something going over had shaken them off. " + who.LabelShort + " looked up, and there was a belly going by above them, grey and scarred and ridged, lit faintly by the lice still clinging to it, and it took a long time to go by.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the landing
        static void Landing(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("landing")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(Flying);
            if (fish == null) return;
            seen.Add("landing");
            Drop(map, fish, Rand.RangeInclusive(LandMin, LandMax), who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*landed*", new Color(0.6f, 0.8f, 1f), 3.5f);
            Messages.Message("A shoal of flying fish went up off the white floor of the drowned sky by " + who.LabelShort + ", wing-fins spread, gliding; and some of them came down short, the way they come down on the decks of ships at night and fed the sailors, and landed flapping at " + who.LabelShort + "'s feet. It seemed a shame not to.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the heartbeat
        static void Heartbeat(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("heartbeat")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("heartbeat");
            if (who.needs != null && who.needs.rest != null) who.needs.rest.CurLevel = Mathf.Min(1f, who.needs.rest.CurLevel + BeatRest);
            MoteMaker.ThrowText(who.DrawPos, map, "*in step*", new Color(1f, 0.6f, 0.65f), 3.5f);
            Messages.Message("The heart urchins in the red floor round " + who.LabelShort + " were pulsing, every one of them, in time with the beat of the great heart, a field of little rose-brown hearts going up and down together. " + who.LabelShort + " lay down among them for a moment, and after a while their own heart was beating in step with it, slow, and they got up rested.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the stone that breathed
        static void Breathed(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("breathed")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("breathed");
            if (who.skills != null)
            {
                SkillRecord sk = who.skills.GetSkill(SkillDefOf.Medicine);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(StoneXp, true);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*the stone breathed*", new Color(0.7f, 0.8f, 0.6f), 3.5f);
            Messages.Message(who.LabelShort + "'s foot was coming down on a grey-green stone at a statue's feet in the drowned hall when the stone breathed, and the foot stopped in the air. A stonefish, warted and frowning, its spines up. " + who.LabelShort + " put the foot down somewhere else and stood a while, going over and over what you do for a stonefish's sting: water as hot as can be borne, and the rest of it. They will not forget it now.",
                new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
