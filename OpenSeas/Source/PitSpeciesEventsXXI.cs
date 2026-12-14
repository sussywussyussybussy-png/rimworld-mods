// SPECIES EVENTS, XXI (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first twenty sets (PitSpeciesEvents.cs, II to XX): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four
// (stratum life XXIX) had ways and uses of their own, but nothing that happened because of them.
//
//  - THE ECLIPSE (the opah, the drowned observatory): an opah within five cells of a diver, one check in ten: it turns
//    slowly across the lens of the great telescope just as the diver looks, and the round of it covers the light like
//    the moon covering the sun (OS_PitThought_Eclipse, +4, a day). A message.
//  - THE PARCEL (the carrier shell, the sea's post office): a carrier shell within five cells of a diver, one check in
//    eight: among the shells and pebbles it has stuck to its back is something that was posted, and the diver prises
//    it off (one of: gold 1-2, jade 1, silver 10-20, a component). A message.
//  - THE HERDING (the lionfish, the drowned department store): a lionfish within five cells of a diver, one check in
//    ten: it spreads its great fins and herds a shoal of little fish into the corner of a window, slowly, like a
//    sheepdog; every diver within eight cells learns from it (Animals +HerdXp). A message.
//  - THE LAST WALTZ (the pipefish, the drowned ballroom): a pipefish within five cells of a diver, one check in eight:
//    every pair in the ballroom dances at once, the last waltz, and every diver within eight cells is lifted by it (joy
//    +WaltzJoy). A message.
//
// ErrorOnce 81241298 (81241299 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXI
    {
        public const string Opah = "Fish_Pit_Opah", Carrier = "Fish_Pit_CarrierShell", Lion = "Fish_Pit_Lionfish", Pipe = "Fish_Pit_Pipefish";
        public const string EclipseThought = "OS_PitThought_Eclipse";
        public const float HerdXp = 250f, WaltzJoy = 0.15f, Wide = 8f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1600; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn opah = null, carrier = null, lion = null, pipe = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Opah) { if (opah == null || Nearest(divers, f) < Nearest(divers, opah)) opah = f; }
                else if (d == Carrier) { if (carrier == null || Nearest(divers, f) < Nearest(divers, carrier)) carrier = f; }
                else if (d == Lion) { if (lion == null || Nearest(divers, f) < Nearest(divers, lion)) lion = f; }
                else if (d == Pipe) { if (pipe == null || Nearest(divers, f) < Nearest(divers, pipe)) pipe = f; }
            }
            try
            {
                if (opah != null) Eclipse(map, opah, divers);
                if (carrier != null) Parcel(map, carrier, divers);
                if (lion != null) Herding(map, lion, divers);
                if (pipe != null) Waltz(map, pipe, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXI): " + e, 81241298); }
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

        // ---- the eclipse
        static void Eclipse(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("eclipse")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("eclipse");
            Remember(who, EclipseThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*an eclipse*", new Color(0.9f, 0.6f, 0.6f), 3.5f);
            Messages.Message(who.LabelShort + " put an eye to the great telescope in the drowned observatory, where a little light still comes down the tube, and as they looked an opah turned slowly across the far end of it, round and dark, and covered the light exactly, a ring of it left burning all round the edge, like the moon going over the sun. Then it went on, and the light came back.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the parcel
        static void Parcel(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("parcel")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("parcel");
            string what;
            float r = Rand.Value;
            ThingDef def;
            int n;
            if (r < 0.25f) { def = DefDatabase<ThingDef>.GetNamedSilentFail("Gold"); n = Rand.RangeInclusive(1, 2); what = "a little packet with a gold coin in it, registered post"; }
            else if (r < 0.45f) { def = DefDatabase<ThingDef>.GetNamedSilentFail("Jade"); n = 1; what = "a small parcel with a piece of carved green stone in it, a present for somebody's birthday"; }
            else if (r < 0.8f) { def = ThingDefOf.Silver; n = Rand.RangeInclusive(10, 20); what = "a postal order, still good, for silver"; }
            else { def = ThingDefOf.ComponentIndustrial; n = 1; what = "a spare part for a wireless, sent away to be mended and never sent back"; }
            if (def == null) { def = ThingDefOf.Silver; n = Rand.RangeInclusive(10, 20); }
            Drop(map, def, n, who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*a parcel*", new Color(0.95f, 0.85f, 0.65f), 3.5f);
            Messages.Message("Among the shells and pebbles the carrier shell in the sea's post office had cemented to its back, " + who.LabelShort + " saw a corner of brown paper and string; and prising it off, very carefully, it was something posted that never arrived: " + what + ".",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the herding
        static void Herding(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("herd")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("herd");
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (p == null || p.Dead || !p.Spawned || p.skills == null || !p.Position.InHorDistOf(f.Position, Wide)) continue;
                SkillRecord sk = p.skills.GetSkill(SkillDefOf.Animals);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(HerdXp, true);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*like a sheepdog*", new Color(1f, 0.6f, 0.5f), 3.5f);
            Messages.Message("A lionfish in a window of the drowned department store spread its great feathered fins out wide and walked a shoal of little fish into the corner of the window, slowly, turning when they turned, never hurrying them, the way a good dog brings sheep in to the pen. Whoever was near enough to watch has learnt something about handling animals.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the last waltz
        static void Waltz(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("waltz")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("waltz");
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (p == null || p.Dead || !p.Spawned || p.needs == null || p.needs.joy == null || !p.Position.InHorDistOf(f.Position, Wide)) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + WaltzJoy);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*the last waltz*", new Color(1f, 0.85f, 0.5f), 3.5f);
            Messages.Message("All at once every pair of pipefish in the drowned ballroom rose up off the sprung floor and danced, tails entwined, turning together, the whole floor full of them going round, the last waltz; and whoever was near enough to see it could not help it, they found they were smiling.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
