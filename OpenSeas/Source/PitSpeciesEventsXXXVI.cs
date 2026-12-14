// SPECIES EVENTS, XXXVI (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first thirty-five sets (PitSpeciesEvents.cs, II to XXXV): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These
// four are for creatures of the glass forest, which had only the pistol shrimp's of its own.
//
//  - THE BELL CHORD (the bellfish): three bellfish or more within eight cells of a diver, one check in six: they ring
//    together, three notes that make a chord, and the glass spires ring back (OS_PitThought_BellChord, +3, a day).
//  - THE DOUBLE (the mirror gar): a mirror gar within three cells of a diver, one check in six: it holds still beside
//    them, side on, and the diver sees themselves in it and waves, and the gar's reflection waves back a moment late
//    (joy +0.15). A message.
//  - WHAT THE HOLLOW COD SWALLOWED (the hollow cod): a hollow cod within four cells of a diver, one check in eight: it
//    rattles as it swims, and coughs up what has been rattling in it: jade 1-3, or one time in three a little gold.
//  - THE LANTERN LENT (the flashlightfish): a diver standing in the dark (ground glow under Dark) with a flashlightfish
//    within five cells, one check in six: it turns its lamp on the diver's feet and keeps it there while they walk
//    (OS_PitThought_LanternLent, +3, a day). A message.
//
// ErrorOnce 81241400 (81241401 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXXVI
    {
        public const string Bell = "Fish_Pit_Bellfish", Gar = "Fish_Pit_MirrorGar", Cod = "Fish_Pit_HollowCod", Lamp = "Fish_Pit_Flashlightfish";
        public const string ChordThought = "OS_PitThought_BellfishChord", LampThought = "OS_PitThought_LanternLent";
        public const float Dark = 0.3f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 900; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn bell = null, gar = null, cod = null, lamp = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Bell) { if (bell == null || Nearest(divers, f) < Nearest(divers, bell)) bell = f; }
                else if (d == Gar) { if (gar == null || Nearest(divers, f) < Nearest(divers, gar)) gar = f; }
                else if (d == Cod) { if (cod == null || Nearest(divers, f) < Nearest(divers, cod)) cod = f; }
                else if (d == Lamp) { if (lamp == null || Nearest(divers, f) < Nearest(divers, lamp)) lamp = f; }
            }
            try
            {
                if (bell != null) Chord(map, bell, divers, all);
                if (gar != null) Double(map, gar, divers);
                if (cod != null) Swallowed(map, cod, divers);
                if (lamp != null) Lantern(map, lamp, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXXVI): " + e, 81241400); }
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

        // ---- the bell chord
        static void Chord(Map map, FishPawn f, List<Pawn> divers, IReadOnlyList<Pawn> all)
        {
            if (seen.Contains("chord")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null) return;
            int n = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn g = all[i] as FishPawn;
                if (Wild(g) && !g.Downed && g.Fish.defName == Bell && (g.Position - who.Position).LengthHorizontal <= 8f) n++;
            }
            if (n < 3 || !Rand.Chance(1f / 6f)) return;
            seen.Add("chord");
            Remember(who, ChordThought);
            for (int i = 0, k = 0; i < all.Count && k < 3; i++)
            {
                FishPawn g = all[i] as FishPawn;
                if (Wild(g) && !g.Downed && g.Fish.defName == Bell && (g.Position - who.Position).LengthHorizontal <= 8f)
                { MoteMaker.ThrowText(g.DrawPos, map, k == 0 ? "*dong*" : k == 1 ? "*ding*" : "*dang*", new Color(0.85f, 0.9f, 1f), 3.5f); k++; }
            }
            Messages.Message("Three bellfish round " + who.LabelShort + " rang together, three notes that made a chord, and every glass spire in the forest rang it back, softer and softer, for a long time after the fish had gone quiet.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the double
        static void Double(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("double")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("double");
            if (who.needs != null && who.needs.joy != null) who.needs.joy.GainJoy(0.15f, JoyKindDefOf.Meditative);
            MoteMaker.ThrowText(f.DrawPos, map, "*wave*", new Color(0.8f, 0.9f, 0.95f), 3.5f);
            Messages.Message("A mirror gar held still beside " + who.LabelShort + ", side on, and they saw themselves in it as clear as in a glass, and waved; and the one in the fish waved back, a moment late.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- what the hollow cod swallowed
        static void Swallowed(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("cod")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("cod");
            bool gold = Rand.Chance(1f / 3f);
            ThingDef what = gold ? ThingDefOf.Gold : ThingDefOf.Jade;
            Drop(map, what, Rand.RangeInclusive(1, 3), f.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*rattle* *hack*", new Color(0.9f, 0.85f, 0.7f), 3.5f);
            Messages.Message("A hollow cod went past " + who.LabelShort + " rattling like a money box, and stopped, and coughed, and up came what had been rattling in it all this time: " + (gold ? "a little gold" : "a few pieces of jade") + ".",
                new LookTargets(new TargetInfo(f.Position, map)), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the lantern lent
        static void Lantern(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("lamp")) return;
            Pawn who = null;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || (p.Position - f.Position).LengthHorizontal > 5f) continue;
                if (map.glowGrid.GroundGlowAt(p.Position, false, false) >= Dark) continue;
                who = p; break;
            }
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("lamp");
            Remember(who, LampThought);
            FleckMaker.ThrowLightningGlow(who.DrawPos, map, 1.2f);
            MoteMaker.ThrowText(f.DrawPos, map, "*click*", new Color(0.7f, 1f, 0.8f), 3.5f);
            Messages.Message(who.LabelShort + " was feeling their way in the dark between the glass spires when a flashlightfish turned its lamp on their feet, and kept it there, swimming alongside, all the way to where it was light again.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
