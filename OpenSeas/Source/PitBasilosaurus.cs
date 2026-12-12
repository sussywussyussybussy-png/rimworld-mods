// EASY PICKINGS (round 1597). The basilosaurus "hunts the cesspit's tar pits at night, where anything that is stuck is
// easy", but it was only a hunter on sight like the others. Now the tar pools (PitTarPools) feed it:
//  - Each 250 ticks from PitHunt, a basilosaurus that is not already hunting goes after the nearest wild creature stuck
//    in tar (OS_PitTarStuck) within Reach cells that it could eat (the game's predator hunt: it kills and eats it).
//    Divers within 20 see "taken from the tar"; the first time in a visit that divers are near, a message.
//  - While it hunts or eats what it took from the tar, it does not look up: it turns on no diver (PitHunt.Watch).
//  - A diver stuck in tar is seen by a basilosaurus from twice as far (it feels the struggling through the water).
// So the tar keeps it busy, and a diver who wades is in more danger than one who keeps to the bones.
// ErrorOnce 81237760. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitBasilosaurus
    {
        public const string Basilo = "Fish_Pit_Basilosaurus";
        public const float Reach = 24f, StuckSight = 2f, SeeRange = 20f;
        static readonly HashSet<int> feeding = new HashSet<int>();      // basilosauri busy with something from the tar (not saved)
        static readonly HashSet<int> told = new HashSet<int>();         // maps told of it this visit (not saved)

        static bool Is(Pawn f)
        {
            FishPawn fp = f as FishPawn;
            return fp != null && fp.Fish != null && fp.Fish.defName == Basilo;
        }

        static bool Stuck(Pawn p)
        {
            HediffDef stuck = DefDatabase<HediffDef>.GetNamedSilentFail(PitTarPools.Stuck);
            return stuck != null && p != null && p.health != null && p.health.hediffSet.HasHediff(stuck);
        }

        static bool Busy(Pawn f)
        {
            JobDef cur = f.CurJobDef;
            return cur != null && (cur == JobDefOf.PredatorHunt || cur == JobDefOf.Ingest);
        }

        // PitHunt.Watch: a basilosaurus busy with what it took from the tar does not look up
        public static bool Feeding(Pawn f)
        {
            if (f == null || !feeding.Contains(f.thingIDNumber)) return false;
            if (Busy(f)) return true;
            feeding.Remove(f.thingIDNumber);
            return false;
        }

        // PitHunt.Watch: a diver stuck in tar is seen from twice as far
        public static float Struggling(Pawn d, Pawn f, Map map)
        {
            return Is(f) && Stuck(d) ? StuckSight : 1f;
        }

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            HediffDef stuck = DefDatabase<HediffDef>.GetNamedSilentFail(PitTarPools.Stuck);
            if (stuck == null) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            List<Pawn> held = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn q = all[i] as FishPawn;
                if (q == null || q.Dead || q.Faction != null || q.Fish == null || q.Fish.defName == Basilo) continue;
                if (!q.health.hediffSet.HasHediff(stuck)) continue;
                if (held == null) held = new List<Pawn>();
                held.Add(q);
            }
            if (held == null) return;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || !Is(f) || f.Dead || f.Downed || f.Faction != null || f.InMentalState || Busy(f)) continue;
                Pawn best = null;
                float bestDist = Reach * Reach, most = f.RaceProps.maxPreyBodySize;
                for (int j = 0; j < held.Count; j++)
                {
                    Pawn q = held[j];
                    if (!q.Spawned || q.BodySize > most) continue;
                    float dist = (q.Position - f.Position).LengthHorizontalSquared;
                    if (dist >= bestDist || !f.CanReach(q, PathEndMode.Touch, Danger.Deadly)) continue;
                    best = q; bestDist = dist;
                }
                if (best == null) continue;
                held.Remove(best);
                Job j2 = JobMaker.MakeJob(JobDefOf.PredatorHunt, best);
                j2.killIncappedTarget = true;
                f.jobs.StartJob(j2, JobCondition.InterruptForced);
                feeding.Add(f.thingIDNumber);
                Seen(f, best, map);
            }
        }

        static void Seen(Pawn f, Pawn prey, Map map)
        {
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            bool near = false;
            for (int i = 0; i < ours.Count; i++)
                if (ours[i].Position.InHorDistOf(f.Position, SeeRange) || ours[i].Position.InHorDistOf(prey.Position, SeeRange)) { near = true; break; }
            if (!near) return;
            MoteMaker.ThrowText(f.DrawPos, map, "taken from the tar", new Color(0.75f, 0.6f, 0.45f), 3f);
            if (told.Contains(map.uniqueID)) return;
            told.Add(map.uniqueID);
            Messages.Message("A basilosaurus has come for the " + prey.LabelNoCount + " stuck in the tar. Anything that is stuck is easy, "
                + "and while it eats, it does not look up.", new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
