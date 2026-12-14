// SPECIES EVENTS, XLIX (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first forty-eight sets (PitSpeciesEvents.cs, II to XLVIII): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. All
// seven are for the natural layers: the open eye, the hollow moon, the sunken city, the upside-down sea, the prism
// caves, the tar pits and the brine lake.
//
//  - THE SONG (the blue whale, by night): a blue whale anywhere on the layer, one check in eight: it sings, so low it is
//    felt in the chest more than heard, and goes on for an hour, and every diver on the layer stops to listen
//    (OS_PitThought_WhaleSang, +3, a day). A message.
//  - THE SAND CIRCLE (the circle puffer, by day): a circle puffer within six cells of a diver, one check in six: the
//    diver finds it finishing a circle it has ploughed in the hollow moon's dust with its fins, ridges and valleys as
//    regular as a rose window, and learns something of pattern from it (Artistic, CircleXp). A message.
//  - THE CLEANING (the cleaner shrimp, by day): a cleaner shrimp within four cells of a diver who has a wound, one check
//    in six: it climbs onto them and picks the wound clean with its little claws, and it heals the better for it (the
//    worst injury, CleanHeal less severe). A message.
//  - THE STING (the blue dragon, by day): a blue dragon within three cells of a diver, one check in eight: the diver
//    picks up the pretty blue thing, and it stings with the man-o'-war stings it stole (a small burn, StingBurn;
//    OS_PitThought_DragonSting, -2, a day). A message.
//  - THE RAINBOW RUNS (the comb jelly, by night): a comb jelly within six cells of a diver, one check in six: its combs
//    beat in the dark and rainbows run down them from end to end, and the diver watches until it has gone (joy
//    +RainbowJoy). A message.
//  - THE LEGS (the basilosaurus, by night): a basilosaurus within eight cells of a diver, one check in six: it rolls
//    past near the tar, and the diver sees the little hind legs it still has, as long as a man's arm, with knees and
//    toes, and understands where whales came from (Animals, LegsXp). A message.
//  - THE CYSTS (the brine shrimp, by day): a brine shrimp within six cells of a diver, one check in six: the swarm has
//    left a drift of its dry brown eggs along the shore of the brine lake, which keep for years and hatch in water; the
//    diver scoops them up, and they make good feed (Kibble, CystFeed). A message.
//
// ErrorOnce 81241534 (81241535 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXLIX
    {
        public const string Whale = "Fish_Pit_BlueWhale", Puffer = "Fish_Pit_CirclePuffer", Cleaner = "Fish_Pit_CleanerShrimp",
            Dragon = "Fish_Pit_BlueDragon", Comb = "Fish_Pit_CombJelly", Basilo = "Fish_Pit_Basilosaurus", Brine = "Fish_Pit_BrineShrimp";
        public const string SongThought = "OS_PitThought_WhaleSang", StingThought = "OS_PitThought_DragonSting";
        public const float CircleXp = 220f, LegsXp = 220f, RainbowJoy = 0.2f, CleanHeal = 4f, StingBurn = 3f;
        public const int CystFeed = 12;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1700; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn whale = null, puffer = null, cleaner = null, dragon = null, comb = null, basilo = null, brine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Whale) { if (whale == null) whale = f; }
                else if (d == Puffer) { if (puffer == null || Nearest(divers, f) < Nearest(divers, puffer)) puffer = f; }
                else if (d == Cleaner) { if (cleaner == null || Nearest(divers, f) < Nearest(divers, cleaner)) cleaner = f; }
                else if (d == Dragon) { if (dragon == null || Nearest(divers, f) < Nearest(divers, dragon)) dragon = f; }
                else if (d == Comb) { if (comb == null || Nearest(divers, f) < Nearest(divers, comb)) comb = f; }
                else if (d == Basilo) { if (basilo == null || Nearest(divers, f) < Nearest(divers, basilo)) basilo = f; }
                else if (d == Brine) { if (brine == null || Nearest(divers, f) < Nearest(divers, brine)) brine = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (whale != null && !day) Song(map, whale, divers);
                if (puffer != null && day) SandCircle(map, puffer, divers);
                if (cleaner != null && day) Cleaning(map, cleaner, divers);
                if (dragon != null && day) Sting(map, dragon, divers);
                if (comb != null && !day) RainbowRuns(map, comb, divers);
                if (basilo != null && !day) Legs(map, basilo, divers);
                if (brine != null && day) Cysts(map, brine, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XLIX): " + e, 81241534); }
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

        static void Give(Map map, IntVec3 at, string def, int n)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            if (d == null || n <= 0) return;
            while (n > 0)
            {
                Thing t = ThingMaker.MakeThing(d);
                t.stackCount = Mathf.Min(n, d.stackLimit);
                n -= t.stackCount;
                GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
            }
        }

        static void Learn(Pawn p, SkillDef sk, float xp)
        {
            if (p.skills != null) p.skills.Learn(sk, xp, true);
        }

        // ---- the song
        static void Song(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("whale") || !Rand.Chance(1f / 8f)) return;
            Pawn first = null;
            for (int i = 0; i < divers.Count; i++)
            {
                if (!Able(divers[i])) continue;
                Remember(divers[i], SongThought);
                MoteMaker.ThrowText(divers[i].DrawPos, map, "*the song*", new Color(0.6f, 0.75f, 1f), 3.5f);
                if (first == null) first = divers[i];
            }
            if (first == null) return;
            seen.Add("whale");
            Messages.Message("Somewhere in the dark of the open eye a blue whale has begun to sing: a note so low it is felt in the chest more than heard, going on and on, then another, for an hour. Every diver on the layer has stopped what they were doing to listen. Nobody will talk about anything else today.",
                new LookTargets(first), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the sand circle
        static void SandCircle(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("puffer")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("puffer");
            Learn(who, SkillDefOf.Artistic, CircleXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*a perfect circle*", new Color(0.9f, 0.88f, 0.8f), 3.5f);
            Messages.Message("Near " + who.LabelShort + ", a little white-spotted puffer was finishing a circle it had ploughed in the dust of the hollow moon with its fins: two arm-spans across, ridges and valleys running out from the middle as regular as a rose window, and it had made the whole thing alone, with nothing but its belly and its fins. " + who.LabelShort + " looked at it for a long time, and has a better eye for pattern now.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the cleaning
        static void Cleaning(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("cleaner")) return;
            Pawn who = null; Hediff_Injury worst = null;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || (p.Position - f.Position).LengthHorizontal > 4f || p.health == null) continue;
                List<Hediff> hs = p.health.hediffSet.hediffs;
                for (int k = 0; k < hs.Count; k++)
                {
                    Hediff_Injury h = hs[k] as Hediff_Injury;
                    if (h == null || h.IsPermanent()) continue;
                    if (worst == null || h.Severity > worst.Severity) { worst = h; who = p; }
                }
            }
            if (who == null || worst == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("cleaner");
            worst.Heal(CleanHeal);
            MoteMaker.ThrowText(who.DrawPos, map, "*pick, pick*", new Color(1f, 0.85f, 0.4f), 3.5f);
            Messages.Message("A cleaner shrimp, red and yellow with long white feelers, came out of a doorway of the sunken city and climbed straight onto " + who.LabelShort + ", as it does onto the big fish that come to its door, and picked their " + worst.Label + " clean with its little claws while they held still. It will heal the better for it.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the sting
        static void Sting(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("dragon")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("dragon");
            who.TakeDamage(new DamageInfo(DamageDefOf.Burn, StingBurn));
            Remember(who, StingThought);
            MoteMaker.ThrowText(who.DrawPos, map, "*ow!*", new Color(0.45f, 0.65f, 1f), 3.5f);
            Messages.Message(who.LabelShort + " picked up a blue dragon off the underside of the upside-down sea's surface, a little sea slug no longer than a thumb, blue and silver with fingered wings, the prettiest thing down there; and it stung them with the stings it stole from the men-o'-war it eats, worse than any man-o'-war. They dropped it. Their hand is burning.",
                new LookTargets(who), MessageTypeDefOf.NegativeEvent, false);
        }

        // ---- the rainbow runs
        static void RainbowRuns(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("comb")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("comb");
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + RainbowJoy);
            MoteMaker.ThrowText(f.DrawPos, map, "*every colour*", new Color(0.8f, 0.6f, 1f), 3.5f);
            Messages.Message("In the dark of the prism caves a comb jelly drifted past " + who.LabelShort + " with its combs beating, and down each of its eight rows rainbows ran from end to end, over and over, the only colour in the cave at night. " + who.LabelShort + " watched it until it had gone into the crystal.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the legs
        static void Legs(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("basilo")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("basilo");
            Learn(who, SkillDefOf.Animals, LegsXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*legs*", new Color(0.85f, 0.8f, 0.7f), 3.5f);
            Messages.Message("A basilosaurus, the long eel-shaped whale of the old seas, rolled past " + who.LabelShort + " near the tar, and as it rolled they saw them: two little hind legs halfway down its body, each as long as a man's arm, with knees, and toes. A whale with legs. " + who.LabelShort + " understands now where whales came from, and something about every animal that ever lived.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the cysts
        static void Cysts(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("brine")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("brine");
            Give(map, who.Position, "Kibble", CystFeed);
            MoteMaker.ThrowText(who.DrawPos, map, "*eggs*", new Color(0.8f, 0.6f, 0.4f), 3.5f);
            Messages.Message("Along the shore of the brine lake the brine fire amphipods' rafts have left a drift of their eggs, dry brown grains like sand that will keep for years and hatch the moment they are wet again. " + who.LabelShort + " has scooped up a sack of them. The colony's animals will eat them gladly.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
