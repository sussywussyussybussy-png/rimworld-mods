// SPECIES EVENTS, XIV (13 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first thirteen sets (PitSpeciesEvents.cs, II to XIII): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four
// had ways of their own, but nothing that happened because of them.
//
//  - THE RIGHTING (the horseshoe crab, the amber trench): a horseshoe crab within four cells of a diver, one check in
//    ten: it has been rolled on its back by the current and is levering at the floor with its tail, and cannot turn;
//    the diver turns it over, and it goes off as it has gone for four hundred million years
//    (OS_PitThought_RightedCrab, +3, a day). A message.
//  - THE QUEUE (the queue lobster, the sunken city): a queue lobster within five cells of a diver, one check in ten:
//    the queue goes by down a street, each with a feeler on the one in front, and the diver falls in at the end of it
//    and is led to a doorway the lobsters were going to, where the old shop's till lies spilled (QueueMin to QueueMax
//    silver at the diver's feet). A message.
//  - THE DOVES (the sand dollar, the bone choir): a sand dollar within four cells of a diver, one check in ten: an old
//    one lies dead and white in the bone sand, and when the diver picks it up it rattles; broken, five little white
//    doves fall out of it, its teeth (joy +DoveJoy). A message.
//  - THE TRIDENT TOOTH (the frilled shark, the fossil bed): a frilled shark within five cells of a diver, one check in
//    eight: it snaps at nothing as it turns, and a tooth comes out of its three hundred and lands at the diver's feet, a
//    little trident; the diver works out how to make a hook of it that nothing gets off (Crafting +ToothXp). A message.
//
// ErrorOnce 81241260 (81241261 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXIV
    {
        public const string Horseshoe = "Fish_Pit_HorseshoeCrab", Queue = "Fish_Pit_QueueLobster", Dollar = "Fish_Pit_SandDollar", Frilled = "Fish_Pit_FrilledShark";
        public const string RightedThought = "OS_PitThought_RightedCrab";
        public const float DoveJoy = 0.2f, ToothXp = 250f;
        public const int QueueMin = 10, QueueMax = 25;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 700; return; }       // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn crab = null, lob = null, dollar = null, shark = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Horseshoe) { if (crab == null || Nearest(divers, f) < Nearest(divers, crab)) crab = f; }
                else if (d == Queue) { if (lob == null || Nearest(divers, f) < Nearest(divers, lob)) lob = f; }
                else if (d == Dollar) { if (dollar == null || Nearest(divers, f) < Nearest(divers, dollar)) dollar = f; }
                else if (d == Frilled) { if (shark == null || Nearest(divers, f) < Nearest(divers, shark)) shark = f; }
            }
            try
            {
                if (crab != null) Righting(map, crab, divers);
                if (lob != null) Queued(map, lob, divers);
                if (dollar != null) Doves(map, dollar, divers);
                if (shark != null) Tooth(map, shark, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XIV): " + e, 81241260); }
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

        // ---- the righting
        static void Righting(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("righting")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("righting");
            Remember(who, RightedThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*righted*", new Color(0.6f, 0.75f, 1f), 3.5f);
            Messages.Message("The current in the amber trench had rolled a horseshoe crab on to its back, and it lay by " + who.LabelShort + " with its ten legs going and its spike of a tail levering at the floor, and could not turn. " + who.LabelShort + " turned it over. It set off at once along the trench the way it was going, the way they have gone for four hundred million years, as if nothing had happened; but something had, and " + who.LabelShort + " was there for it.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the queue
        static void Queued(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("queue")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("queue");
            Drop(map, ThingDefOf.Silver, Rand.RangeInclusive(QueueMin, QueueMax), who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*the queue*", new Color(0.9f, 0.75f, 0.55f), 3.5f);
            Messages.Message("A queue of spiny lobsters came down a street of the sunken city past " + who.LabelShort + ", single file, each with a feeler on the back of the one in front, and " + who.LabelShort + " fell in at the end of it, for want of anything better to do. It led round two corners and in at a doorway, where the lobsters went to ground under the counter of an old shop; and on the floor in front of the counter lay the till, spilled, and the coins in it.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the doves
        static void Doves(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("doves")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("doves");
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + DoveJoy);
            MoteMaker.ThrowText(who.DrawPos, map, "*five doves*", new Color(1f, 1f, 0.95f), 3.5f);
            Messages.Message("Among the living sand dollars standing on edge in the bone sand, " + who.LabelShort + " found an old dead one lying flat, bleached white, the flower on its back still pricked out; and when they picked it up it rattled. They broke it, as you are meant to, and out fell five little white doves, wings spread, the size of a fingernail: its teeth. " + who.LabelShort + " has them still.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the trident tooth
        static void Tooth(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("tooth")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("tooth");
            if (who.skills != null)
            {
                SkillRecord sk = who.skills.GetSkill(SkillDefOf.Crafting);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(ToothXp, true);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*a trident*", new Color(0.95f, 0.92f, 0.85f), 3.5f);
            Messages.Message("A frilled shark turned over the fossil bed by " + who.LabelShort + " and snapped at nothing as it went, and something small and white came out of its mouth and dropped at " + who.LabelShort + "'s feet: a tooth, one of its three hundred, and every one a little trident, three points curved back. Nothing those teeth close on comes off them. " + who.LabelShort + " has been working out how to make a hook of it ever since.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
