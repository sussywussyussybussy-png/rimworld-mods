// SPECIES EVENTS, XI (13 Dec). More things that happen in the cesspit because of one kind of creature and no other, the
// same way as the first ten sets (PitSpeciesEvents.cs, II to X): rare, seen at most once a dive, and only while a diver
// is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four had no ways
// of their own before.
//
//  - THE LOOK UP (the barreleye, the curtain, by night): a barreleye within five cells of a diver, one check in ten: it
//    turns its green tubular eyes up inside the clear dome of its head to follow the diver's lamp, and the diver sees
//    them turn. They remember it (OS_PitThought_BarreleyeLook, +3, a day). A message.
//  - THE BITE THAT HOLDS (the fangtooth, the pressing dark, by day): a fangtooth within three cells of a diver, one check
//    in eight: it bites whatever brushed it, which was the diver's suit, and will not let go until it is prised off. One
//    thing the diver wears takes SuitBite damage (never below 1), and they remember it (OS_PitThought_FangtoothBit, -2,
//    a day). A message.
//  - THE DANCE (the Spanish dancer, the sunken city, by night): a Spanish dancer within six cells of a diver, one check in
//    ten: it lets go of the stone and swims, its red mantle opening and closing like a flamenco skirt. Every diver within
//    eight cells is the gladder for it (DanceJoy) and remembers it (OS_PitThought_SpanishDance, +3, half a day). A message.
//  - THE SWALLOWING (the black swallower, the leviathan's road, by night): a black swallower within eight cells of a
//    diver, and another wild creature within SwallowReach of it no bigger than SwallowMax and not one of its own kind,
//    one check in ten: it swallows the creature whole, and its belly stretches round it like a glove round a fist. The
//    creature is gone; the diver remembers it (OS_PitThought_SwallowerSeen, +2, a day). A message.
//
// ErrorOnce 81241240 (81241241 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXI
    {
        public const string Barreleye = "Fish_Pit_Barreleye", Fangtooth = "Fish_Pit_Fangtooth", Dancer = "Fish_Pit_SpanishDancer", Swallower = "Fish_Pit_BlackSwallower";
        public const string LookThought = "OS_PitThought_BarreleyeLook", BitThought = "OS_PitThought_FangtoothBit", DanceThought = "OS_PitThought_SpanishDance", SwallowThought = "OS_PitThought_SwallowerSeen";
        public const int SuitBite = 12;
        public const float DanceJoy = 0.12f, SwallowReach = 6f, SwallowMax = 0.6f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 100; return; }       // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn eye = null, fang = null, dancer = null, swallower = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Barreleye) { if (eye == null || Nearest(divers, f) < Nearest(divers, eye)) eye = f; }
                else if (d == Fangtooth) { if (fang == null || Nearest(divers, f) < Nearest(divers, fang)) fang = f; }
                else if (d == Dancer) { if (dancer == null || Nearest(divers, f) < Nearest(divers, dancer)) dancer = f; }
                else if (d == Swallower) { if (swallower == null || Nearest(divers, f) < Nearest(divers, swallower)) swallower = f; }
            }
            try
            {
                if (eye != null) LookUp(map, eye, divers);
                if (fang != null) Bite(map, fang, divers);
                if (dancer != null) Dance(map, dancer, divers);
                if (swallower != null) Swallow(map, swallower, divers, all);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XI): " + e, 81241240); }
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

        // ---- the look up
        static void LookUp(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("look")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("look");
            Remember(who, LookThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*the eyes turn*", new Color(0.55f, 1f, 0.6f), 3.5f);
            Messages.Message("A barreleye hung in the dark by the curtain's chains with " + who.LabelShort + "'s lamp on it, and " + who.LabelShort + " saw what the dome on its head was: clear, like the glass of a diving helmet, and inside it two green eyes like the ends of tubes, looking straight up. Then the eyes turned, inside the head, slowly, and looked at " + who.LabelShort + " instead. The two little dents where its eyes should be are its nostrils.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the bite that holds
        static void Bite(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("fang")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            if (who.apparel == null || who.apparel.WornApparel == null || who.apparel.WornApparel.Count == 0) return;
            seen.Add("fang");
            Apparel worn = who.apparel.WornApparel[Rand.Range(0, who.apparel.WornApparel.Count)];
            if (worn.def.useHitPoints) worn.HitPoints = Mathf.Max(1, worn.HitPoints - SuitBite);
            Remember(who, BitThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*crunch*", new Color(0.9f, 0.85f, 0.8f), 3.5f);
            Messages.Message("Something small and black brushed " + who.LabelShort + " in the pressing dark and bit, and held on: a fangtooth, a fish no longer than a finger that is nearly all head, with teeth so long it has pockets in the roof of its mouth to put them away in when it shuts it. It had bitten " + who.LabelShort + "'s " + worn.LabelNoCount + " and would not let go, and had to be prised off. The holes are still in it.",
                new LookTargets(who), MessageTypeDefOf.NegativeEvent, false);
        }

        // ---- the dance
        static void Dance(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("dance")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("dance");
            int n = 0;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || !p.Position.InHorDistOf(f.Position, 8f)) continue;
                Remember(p, DanceThought);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + DanceJoy);
                n++;
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*a red skirt, turning*", new Color(1f, 0.3f, 0.3f), 3.5f);
            Messages.Message("A Spanish dancer let go of a doorstep in the sunken city in front of " + who.LabelShort + " and swam: a sea slug the size of a hand, crimson edged with white, and as it swam its mantle opened and closed and rippled round it like the skirt of a flamenco dancer turning, up the street and back. " + (n > 1 ? "Everyone near stopped to watch it." : who.LabelShort + " stopped to watch it all the way."),
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the swallowing
        static void Swallow(Map map, FishPawn f, List<Pawn> divers, IReadOnlyList<Pawn> all)
        {
            if (seen.Contains("swallow")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null) return;
            FishPawn prey = null;
            for (int i = 0; i < all.Count && prey == null; i++)
            {
                FishPawn o = all[i] as FishPawn;
                if (!Wild(o) || o == f || o.Fish.defName == Swallower) continue;
                if (o.RaceProps.baseBodySize > SwallowMax || !o.Position.InHorDistOf(f.Position, SwallowReach)) continue;
                prey = o;
            }
            if (prey == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("swallow");
            string what = prey.LabelShort;
            Remember(who, SwallowThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*gulp*", new Color(0.7f, 0.7f, 0.75f), 3.5f);
            prey.Destroy(DestroyMode.Vanish);
            Messages.Message("On the leviathan's road " + who.LabelShort + " watched a black swallower, a fish no longer than a hand, take a " + what + " that must have been ten times its size: it unhinged its jaws and walked them over it, a little at a time, and swallowed it whole, and its belly stretched round it like a glove round a fist until it was a clear bag with the " + what + " folded up inside. Then it swam off, slowly, very full.",
                new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
