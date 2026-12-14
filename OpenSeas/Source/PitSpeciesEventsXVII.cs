// SPECIES EVENTS, XVII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first sixteen sets (PitSpeciesEvents.cs, II to XVI): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four
// (stratum life XXV) had ways and uses of their own, but nothing that happened because of them.
//
//  - THE CHORD (the midshipman, the field of bells): a midshipman within five cells of a diver, one check in ten: all
//    the midshipmen in the field start humming at once on different notes, and the bells take them up, and the whole
//    field rings one long chord. Every diver on the layer hears it (OS_PitThought_BellChord, +4, a day). A message.
//  - THE LINING (the sea mouse, the lost property office): a sea mouse within five cells of a diver, one check in ten:
//    it crawls into the lining of a lost coat and the diver goes in after it, and finds the coins that fell through the
//    torn pocket years ago (LiningMin to LiningMax silver at the diver's feet). A message.
//  - THE CURTAIN CALL (the flashlight fish, the drowned theatre): a flashlight fish within five cells of a diver, one
//    check in eight: every flashlight fish in the house turns its lamps on the diver at once, and shutters them on and
//    off like a house clapping, and the diver bows (OS_PitThought_CurtainCall, +4, a day; joy +CallJoy). A message.
//  - THE TRUE SPIRAL (the wentletrap, the drowned clockworks): a wentletrap within five cells of a diver, one check in
//    ten: the diver holds the shell against a broken mainspring and the ribs match it turn for turn, and the spring can
//    be wound round it true again (SpiralMin to SpiralMax components at the diver's feet). A message.
//
// ErrorOnce 81241279 (81241280 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXVII
    {
        public const string Mid = "Fish_Pit_Midshipman", Mouse = "Fish_Pit_SeaMouse", Flash = "Fish_Pit_FlashlightFish", Wentle = "Fish_Pit_Wentletrap";
        public const string ChordThought = "OS_PitThought_BellChord", CallThought = "OS_PitThought_CurtainCall";
        public const float CallJoy = 0.15f;
        public const int LiningMin = 6, LiningMax = 18, SpiralMin = 1, SpiralMax = 2;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 800; return; }       // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn mid = null, mouse = null, flash = null, wentle = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Mid) { if (mid == null || Nearest(divers, f) < Nearest(divers, mid)) mid = f; }
                else if (d == Mouse) { if (mouse == null || Nearest(divers, f) < Nearest(divers, mouse)) mouse = f; }
                else if (d == Flash) { if (flash == null || Nearest(divers, f) < Nearest(divers, flash)) flash = f; }
                else if (d == Wentle) { if (wentle == null || Nearest(divers, f) < Nearest(divers, wentle)) wentle = f; }
            }
            try
            {
                if (mid != null) Chord(map, mid, divers);
                if (mouse != null) Lining(map, mouse, divers);
                if (flash != null) CurtainCall(map, flash, divers);
                if (wentle != null) Spiral(map, wentle, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XVII): " + e, 81241279); }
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

        // ---- the chord
        static void Chord(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("chord")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("chord");
            for (int i = 0; i < divers.Count; i++) if (Able(divers[i])) Remember(divers[i], ChordThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*one long chord*", new Color(1f, 0.85f, 0.5f), 4f);
            Messages.Message("Beside " + who.LabelShort + " in the field of bells a midshipman started to hum, and then another on a note a little higher, and then all of them, every midshipman in the field on a note of its own, and the bells took them up one after another until the whole field was ringing one long chord. Everyone down there heard it. It went on longer than seemed possible, and stopped all at once.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the lining
        static void Lining(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("lining")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("lining");
            Drop(map, ThingDefOf.Silver, Rand.RangeInclusive(LiningMin, LiningMax), who.Position);
            MoteMaker.ThrowText(who.DrawPos, map, "*in the lining*", new Color(0.85f, 0.9f, 0.75f), 3.5f);
            Messages.Message("A sea mouse in the lost property office crawled into a torn pocket of a lost coat and on down into the lining, and " + who.LabelShort + " went in after it with two fingers, and came out with the sea mouse and a handful of coins that had fallen through that pocket years ago, one at a time, and lain there in the lining ever since.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the curtain call
        static void CurtainCall(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("call")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("call");
            Remember(who, CallThought);
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + CallJoy);
            MoteMaker.ThrowText(who.DrawPos, map, "*a curtain call*", new Color(1f, 0.95f, 0.7f), 4f);
            Messages.Message("Every flashlight fish in the drowned theatre turned its lamps on " + who.LabelShort + " at once, and then shuttered them on and off, on and off, all over the house, like an audience clapping. " + who.LabelShort + " did not know what else to do, so they bowed. The lamps went on a little longer, and then went out.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the true spiral
        static void Spiral(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("spiral")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("spiral");
            Drop(map, ThingDefOf.ComponentIndustrial, Rand.RangeInclusive(SpiralMin, SpiralMax), who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*turn for turn*", new Color(0.95f, 0.95f, 0.9f), 3.5f);
            Messages.Message(who.LabelShort + " held a wentletrap's empty shell up against a sprung mainspring in the drowned clockworks, and the ribs of it matched the spring turn for turn, as if one had been made to the other. They wound the spring back round the shell, true, and a mechanism that had stopped a long time ago came out of it whole enough to use.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
