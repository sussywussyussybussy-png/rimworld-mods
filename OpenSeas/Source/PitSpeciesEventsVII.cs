// SPECIES EVENTS, VII (13 Dec). More things that happen in the cesspit because of one kind of creature and no other, the
// same way as the first six sets (PitSpeciesEvents.cs, II to VI): rare, seen at most once a dive, and only while a diver
// is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved.
//
//  - THE SNAP (the pistol shrimp, the glass forest, by day): a pistol shrimp within four cells of a diver, one check in
//    twelve: it snaps its big claw shut, and the bubble it throws bursts with a crack like a gun going off and a spark
//    of light, and every glass tree in the forest rings with it. The nearest diver jumps out of their skin, and laughs
//    after (OS_PitThought_PistolSnap, +2, half a day). A message.
//  - THE SAND (the parrotfish, the prism caves, by day): a parrotfish within six cells of a diver, one check in fifteen:
//    it bites a lump off the crystal with its beak, crunch, grinds it in its throat, and a cloud of fine white sand
//    pours out behind it, and settles. Every diver within six cells remembers it (OS_PitThought_ParrotSand, +2, half a
//    day) and is the better for the oddness of it (recreation +SandJoy). A message.
//  - THE ESCORT (the pilotfish, the leviathan's road, by day): two pilotfish within eight cells of each other and a
//    diver within five, one check in twenty: they leave whatever they were following and take up station in front of
//    the diver's mask, striped black and silver, and lead them along the road a while as they would lead a shark, and
//    then go back. That diver remembers it (OS_PitThought_PilotEscort, +3, a day). A message.
//  - THE JOLT (the torpedo ray, the sulphur springs, at night): a torpedo ray within two cells of a diver, one check in
//    ten: the diver brushes it in the dark, and it gives them a jolt from its wings that stands their hair on end. They
//    are wide awake after it (rest +JoltRest) and laugh about it, mostly (OS_PitThought_TorpedoJolt, +1, half a day). A
//    message.
//
// ErrorOnce 81241204 (81241205 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsVII
    {
        public const string Pistol = "Fish_Pit_PistolShrimp", Parrot = "Fish_Pit_Parrotfish", Pilot = "Fish_Pit_Pilotfish", Torpedo = "Fish_Pit_TorpedoRay";
        public const string SnapThought = "OS_PitThought_PistolSnap", SandThought = "OS_PitThought_ParrotSand", EscortThought = "OS_PitThought_PilotEscort", JoltThought = "OS_PitThought_TorpedoJolt";
        public const float SandJoy = 0.06f, JoltRest = 0.15f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1800; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn pistol = null, parrot = null, torpedo = null; List<FishPawn> pilots = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Pistol) { if (pistol == null || Nearest(divers, f) < Nearest(divers, pistol)) pistol = f; }
                else if (d == Parrot) parrot = f;
                else if (d == Torpedo) { if (torpedo == null || Nearest(divers, f) < Nearest(divers, torpedo)) torpedo = f; }
                else if (d == Pilot) { if (pilots == null) pilots = new List<FishPawn>(); pilots.Add(f); }
            }
            try
            {
                if (pistol != null) Snap(map, pistol, divers);
                if (parrot != null) Sand(map, parrot, divers);
                if (pilots != null && pilots.Count >= 2) Escort(map, pilots, divers);
                if (torpedo != null) Jolt(map, torpedo, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (VII): " + e, 81241204); }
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

        static int RememberAll(List<Pawn> divers, IntVec3 c, float r, string def, float joy)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            int n = 0;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || !p.Position.InHorDistOf(c, r)) continue;
                if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
                if (joy > 0f && p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + joy);
                n++;
            }
            return n;
        }

        static void Remember(Pawn p, string def)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        // ---- the snap
        static void Snap(Map map, FishPawn s, List<Pawn> divers)
        {
            if (seen.Contains("snap")) return;
            Pawn who = Near(divers, s.Position, 4f);
            if (who == null || !Rand.Chance(1f / 12f)) return;
            seen.Add("snap");
            Remember(who, SnapThought);
            MoteMaker.ThrowText(s.DrawPos, map, "*CRACK!*", new Color(1f, 0.95f, 0.7f), 3.5f);
            Messages.Message("Somewhere at " + who.LabelShort + "'s feet in the glass forest a pistol shrimp snapped its big claw shut, and the bubble it threw burst with a crack like a gun going off and a spark of light, and every glass tree for a long way round rang with it, a high thin note that took a while to die. " + who.LabelShort + " jumped out of their skin, and then laughed, and could not find the shrimp anywhere.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the sand
        static void Sand(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("sand")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 15f)) return;
            seen.Add("sand");
            int n = RememberAll(divers, f.Position, 6f, SandThought, SandJoy);
            MoteMaker.ThrowText(f.DrawPos, map, "*crunch*", new Color(0.6f, 0.95f, 0.85f), 3.5f);
            Messages.Message("In the prism caves a parrotfish, green and blue and pink as a sweet wrapper, bit a lump off one of the crystals with its beak, crunch, and ground it in its throat with a noise like a mill, and a cloud of fine white sand poured out of the back of it and settled on the cave floor. " + (n > 1 ? "Nobody quite knew where to look." : who.LabelShort + " did not quite know where to look.") + " Half the white beaches of the world are made that way.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the escort
        static void Escort(Map map, List<FishPawn> pilots, List<Pawn> divers)
        {
            if (seen.Contains("escort")) return;
            FishPawn a = null, b = null;
            for (int i = 0; i < pilots.Count && a == null; i++)
                for (int j = i + 1; j < pilots.Count; j++)
                    if (pilots[i].Position.InHorDistOf(pilots[j].Position, 8f)) { a = pilots[i]; b = pilots[j]; break; }
            if (a == null) return;
            Pawn who = Near(divers, a.Position, 5f);
            if (who == null || !Rand.Chance(1f / 20f)) return;
            seen.Add("escort");
            Remember(who, EscortThought);
            MoteMaker.ThrowText(who.DrawPos, map, "*this way*", new Color(0.8f, 0.85f, 0.95f), 3.5f);
            Messages.Message("Two pilotfish, striped black and silver, left whatever they had been following along the leviathan's road and took up station a hand's breadth in front of " + who.LabelShort + "'s mask, side by side, and led them along the road a while the way they would lead a shark, turning when they turned, never touching, and then went back. " + who.LabelShort + " has never felt so important.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the jolt
        static void Jolt(Map map, FishPawn t, List<Pawn> divers)
        {
            if (seen.Contains("jolt")) return;
            Pawn who = Near(divers, t.Position, 2f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("jolt");
            Remember(who, JoltThought);
            if (who.needs != null && who.needs.rest != null) who.needs.rest.CurLevel = Mathf.Min(1f, who.needs.rest.CurLevel + JoltRest);
            MoteMaker.ThrowText(who.DrawPos, map, "*bzzt!*", new Color(0.7f, 0.9f, 1f), 3.5f);
            Messages.Message(who.LabelShort + " brushed a torpedo ray in the dark of the sulphur springs, a soft round thing lying half-buried in the warm silt, and it gave them a jolt from its wings that went up their arm and stood every hair on their head on end. They are wide awake now, and will be for a while.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
