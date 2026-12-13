// SPECIES EVENTS, VIII (13 Dec). More things that happen in the cesspit because of one kind of creature and no other, the
// same way as the first seven sets (PitSpeciesEvents.cs, II to VII): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved.
//
//  - THE RAFT (the sea otter, the pearl beds, by day): two sea otters within six cells of each other and a diver within
//    six, one check in fifteen: they roll on their backs and take each other's paws so as not to drift apart, and one
//    cracks an oyster on a stone on its chest. Every diver within six cells remembers it (OS_PitThought_OtterRaft, +3, a
//    day) and is the better for it (recreation +RaftJoy). A message.
//  - THE KNOT (the hagfish, the tar pits, at night): a hagfish within two cells of a diver, one check in ten: startled,
//    it pours out slime enough to fill a bucket, turning the water round the diver to jelly, and then ties itself in a
//    knot and slides the knot down its body to wipe itself clean. The diver is slimed (OS_PitThought_HagSlimed, -2,
//    half a day). A message.
//  - THE CLEANING (the cleaner wrasse, the prism caves, by day): a cleaner wrasse within three cells of a diver, one check
//    in twelve: the diver hangs still at its station and it cleans round their mask and their hands and picks at a
//    graze; their smallest wound heals CleanHeal (not a scar), and they remember it (OS_PitThought_WrasseCleaned, +2,
//    half a day). A message.
//  - THE FLASH (the lanternfish, the curtain, by day): a lanternfish within five cells of a diver, one check in twelve:
//    the whole school behind it answers the diver's lamp, flashing their lights back in waves down the curtain as far
//    as can be seen. Every diver within ten cells remembers it (OS_PitThought_LanternFlash, +3, half a day). A message.
//
// ErrorOnce 81241213 (81241214 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsVIII
    {
        public const string Otter = "Fish_Pit_SeaOtter", Hag = "Fish_Pit_Hagfish", Wrasse = "Fish_Pit_CleanerWrasse", Lantern = "Fish_Pit_Lanternfish";
        public const string RaftThought = "OS_PitThought_OtterRaft", SlimeThought = "OS_PitThought_HagSlimed", CleanThought = "OS_PitThought_WrasseCleaned", FlashThought = "OS_PitThought_LanternFlash";
        public const float RaftJoy = 0.08f, CleanHeal = 4f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 2100; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn hag = null, wrasse = null, lantern = null; List<FishPawn> otters = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Hag) { if (hag == null || Nearest(divers, f) < Nearest(divers, hag)) hag = f; }
                else if (d == Wrasse) { if (wrasse == null || Nearest(divers, f) < Nearest(divers, wrasse)) wrasse = f; }
                else if (d == Lantern) { if (lantern == null || Nearest(divers, f) < Nearest(divers, lantern)) lantern = f; }
                else if (d == Otter) { if (otters == null) otters = new List<FishPawn>(); otters.Add(f); }
            }
            try
            {
                if (otters != null && otters.Count >= 2) Raft(map, otters, divers);
                if (hag != null) Knot(map, hag, divers);
                if (wrasse != null) Cleaning(map, wrasse, divers);
                if (lantern != null) Flash(map, lantern, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (VIII): " + e, 81241213); }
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

        // ---- the raft
        static void Raft(Map map, List<FishPawn> otters, List<Pawn> divers)
        {
            if (seen.Contains("raft")) return;
            FishPawn a = null, b = null;
            for (int i = 0; i < otters.Count && a == null; i++)
                for (int j = i + 1; j < otters.Count; j++)
                    if (otters[i].Position.InHorDistOf(otters[j].Position, 6f)) { a = otters[i]; b = otters[j]; break; }
            if (a == null) return;
            Pawn who = Near(divers, a.Position, 6f);
            if (who == null || !Rand.Chance(1f / 15f)) return;
            seen.Add("raft");
            int n = RememberAll(divers, a.Position, 6f, RaftThought, RaftJoy);
            MoteMaker.ThrowText(a.DrawPos, map, "*holding paws*", new Color(0.85f, 0.7f, 0.5f), 3.5f);
            Messages.Message("Over the pearl beds two sea otters rolled onto their backs side by side and took each other's paws, so as not to drift apart, and lay there turning slowly, and one of them put a stone on its chest and cracked an oyster on it, tap, tap, and shared it. " + (n > 1 ? "The divers" : who.LabelShort) + " hung in the water and watched until they had finished.",
                new LookTargets(a), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the knot
        static void Knot(Map map, FishPawn h, List<Pawn> divers)
        {
            if (seen.Contains("knot")) return;
            Pawn who = Near(divers, h.Position, 2f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("knot");
            Remember(who, SlimeThought);
            MoteMaker.ThrowText(who.DrawPos, map, "*SLIME*", new Color(0.75f, 0.85f, 0.6f), 3.5f);
            Messages.Message(who.LabelShort + " startled a hagfish in the dark among the tar pits, a pink-grey eel of a thing with no jaws and no eyes worth speaking of, and it poured out slime enough to fill a bucket in a moment, so that the water all round " + who.LabelShort + " went to jelly and they hung in it like fruit in aspic. Then it tied itself in a knot, slid the knot down its own body to wipe itself clean, and went off. The slime has not come off " + who.LabelShort + " yet.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the cleaning
        static void Cleaning(Map map, FishPawn w, List<Pawn> divers)
        {
            if (seen.Contains("cleaning")) return;
            Pawn who = Near(divers, w.Position, 3f);
            if (who == null || !Rand.Chance(1f / 12f)) return;
            seen.Add("cleaning");
            Remember(who, CleanThought);
            string healed = "";
            if (who.health != null && who.health.hediffSet != null)
            {
                var hurt = new List<Hediff_Injury>();
                who.health.hediffSet.GetHediffs<Hediff_Injury>(ref hurt);
                Hediff_Injury least = null;
                for (int i = 0; i < hurt.Count; i++)
                    if (!hurt[i].IsPermanent() && hurt[i].Severity > 0f && (least == null || hurt[i].Severity < least.Severity)) least = hurt[i];
                if (least != null) { least.Heal(CleanHeal); healed = " It found the " + least.Label + " and picked it clean, and it is the better for it."; }
            }
            MoteMaker.ThrowText(who.DrawPos, map, "*nibble*", new Color(0.4f, 0.7f, 1f), 3.5f);
            Messages.Message("A cleaner wrasse, blue with a black stripe down its length, came out from its station on a crystal in the prism caves and danced in front of " + who.LabelShort + "'s mask until they held still, and then it cleaned them: round the edge of the mask, between their fingers, along the seams of their suit, quick little nibbles." + healed,
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the flash
        static void Flash(Map map, FishPawn l, List<Pawn> divers)
        {
            if (seen.Contains("flash")) return;
            Pawn who = Near(divers, l.Position, 5f);
            if (who == null || !Rand.Chance(1f / 12f)) return;
            seen.Add("flash");
            int n = RememberAll(divers, who.Position, 10f, FlashThought, 0f);
            MoteMaker.ThrowText(l.DrawPos, map, "*flash*", new Color(0.6f, 0.85f, 1f), 3.5f);
            Messages.Message("A lanternfish came close to " + who.LabelShort + "'s lamp and flashed the lights along its belly at it, and the one behind it flashed, and the one behind that, and then the whole school hanging in the curtain answered, wave after wave of little blue lights going away down the dark as far as " + (n > 1 ? "anyone" : who.LabelShort) + " could see, and coming back.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
