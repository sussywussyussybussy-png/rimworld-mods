// THE BLIND MAW FEELS FOR A DIVER (round 1564). The pressing dark's blind maw: "Pale, eyeless and wide-mouthed; it finds
// a diver by the push of their swimming." Until now it hunted on sight like any other hunter. Now:
//  - It feels, it does not see (Felt, from PitHunt.Watch): within its reach (PitCreatures.Sight, 5 cells) it turns only
//    on a diver who is stirring the water: walking, or attacking or having attacked in the last StirTicks. A diver who
//    stands still (drafted and standing, or at work in one place) is not felt. And a lamp is nothing to it: the lit
//    lamp's longer sight in the dark (PitDiverLamp.Seen) is undone for the maw.
//  - The first time a blind maw on a layer is hunting, a message says what it is and how it hunts.
//  - It loses them (Tick, from PitDarkCompany.Tick): a hunting blind maw not hurt in the last HurtTicks, with a diver
//    holding still within its reach and nobody stirring within LoseReach of it (nobody in its mouth, either), loses the
//    hunt ("*lost them*"), and drifts off away from them. Every diver holding still within its reach then has "held
//    still for the blind maw" (OS_PitThought_StillForBlindMaw, +3, a day); the first time on a layer, a message.
// So the way past a blind maw is to stop: draft, stand, and let it go by. Per layer map, not saved. ErrorOnce 81237591.
// Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitBlindMaw
    {
        public const string Maw = "Fish_Pit_BlindMaw", Thought = "OS_PitThought_StillForBlindMaw";
        public const float Reach = 5f, LoseReach = 10f, Mouth = 1.5f, DriftOff = 14f;
        public const int StirTicks = 300, HurtTicks = 600;
        static readonly HashSet<int> toldHunt = new HashSet<int>();     // layer maps where its hunting has been explained
        static readonly HashSet<int> toldLost = new HashSet<int>();     // layer maps where its losing a diver has been told

        // from PitHunt.Watch: how far the blind maw feels this diver, as a share of its reach
        public static float Felt(Pawn d, Pawn f, Map map)
        {
            FishPawn fp = f as FishPawn;
            if (fp == null || fp.Fish == null || fp.Fish.defName != Maw || d == null) return 1f;
            if (!Stirring(d)) return 0f;
            float lamp = PitDiverLamp.Seen(d, PitBiomes.NightNow());
            return lamp > 0f ? 1f / lamp : 1f;      // no eyes: a lamp is nothing to it
        }

        static bool Stirring(Pawn d)
        {
            if (d.pather != null && d.pather.Moving) return true;
            if (d.stances != null && d.stances.curStance is Stance_Busy) return true;
            return d.mindState != null && Find.TickManager.TicksGame - d.mindState.lastAttackTargetTick < StirTicks;
        }

        static bool Hunting(FishPawn f)
        {
            return f != null && !f.Dead && !f.Downed && f.Spawned && f.Fish != null && f.Fish.defName == Maw && f.Faction == null && f.InMentalState;
        }

        public static void Tick(Map map, IReadOnlyList<Pawn> ours)
        {
            int now = Find.TickManager.TicksGame;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            var lost = new List<KeyValuePair<FishPawn, Pawn>>();
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Hunting(f)) continue;
                if (!toldHunt.Contains(map.uniqueID))
                {
                    toldHunt.Add(map.uniqueID);
                    Messages.Message("A blind maw is hunting. It has no eyes and no use for light: it finds a diver by the push of their swimming, and a diver who holds quite still is not there for it.",
                        new LookTargets(f), MessageTypeDefOf.ThreatSmall, false);
                }
                if (f.mindState != null && now - f.mindState.lastHarmTick < HurtTicks) continue;    // it was hurt: it knows where they are
                Pawn still = null;
                float stillAt = 9999f;
                bool stir = false;
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn p = ours[j];
                    if (p == null || p.Dead || !p.Spawned) continue;
                    float dist = p.Position.DistanceTo(f.Position);
                    if (dist > LoseReach) continue;
                    if (dist <= Mouth || Stirring(p)) { stir = true; break; }
                    if (dist <= Reach && dist < stillAt) { still = p; stillAt = dist; }
                }
                if (!stir && still != null) lost.Add(new KeyValuePair<FishPawn, Pawn>(f, still));
            }
            for (int i = 0; i < lost.Count; i++) Lose(lost[i].Key, lost[i].Value, map, ours);
        }

        static void Lose(FishPawn f, Pawn still, Map map, IReadOnlyList<Pawn> ours)
        {
            if (f.MentalState != null) f.MentalState.RecoverFromState();
            if (f.InMentalState) return;
            MoteMaker.ThrowText(f.DrawPos, map, "*lost them*", new Color(0.85f, 0.82f, 0.78f), 3f);
            if (f.jobs != null)
            {
                IntVec3 to = CellFinderLoose.GetFleeDest(f, new List<Thing> { still }, DriftOff);
                if (to.IsValid && to != f.Position)
                {
                    Job go = JobMaker.MakeJob(JobDefOf.Goto, to);
                    go.locomotionUrgency = LocomotionUrgency.Walk;
                    f.jobs.StartJob(go, JobCondition.InterruptForced);
                }
            }
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p == null || p.Dead || p.Downed || !p.Spawned || !p.Position.InHorDistOf(f.Position, Reach) || Stirring(p)) continue;
                MoteMaker.ThrowText(p.DrawPos, map, "*holds still*", new Color(0.7f, 0.75f, 0.9f), 3f);
                PitThoughts.Give(p, Thought);
            }
            if (toldLost.Contains(map.uniqueID)) return;
            toldLost.Add(map.uniqueID);
            Messages.Message(still.LabelShort + " held still in the dark, and the blind maw lost them and drifted off, feeling for something else.",
                new LookTargets(still), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
