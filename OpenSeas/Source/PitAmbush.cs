// AMBUSHERS (round 560). Some of the cesspit's hunters are not seen until they strike: the reflection lies flat as the
// mirror floor, the plinth octopus stands still on a plinth as a statue, the shelf moray waits behind the drowned
// library's books, and the dragonfish watches by a red light nothing else can see.
//
//  - HIDDEN. While one of them is calm (wild, not hunting, not hurt), it carries OS_PitAmbush, a hediff with the game's
//    own invisibility comp (visibleToPlayer false): it is not drawn, it cannot be targeted, and the Pit Log does not
//    count it as seen. The reflection and the plinth octopus also keep still.
//  - THE STRIKE. When it sees a diver (PitHunt.Watch, its short Sight) it comes out of hiding. The reflection, the
//    plinth octopus and the shelf moray are on the diver before the diver knows it: a moment's stun, "Ambush!".
//  - REVEALED for good once it is hunting, hurt, downed or dead (FishPawn.PostApplyDamage and Kill call Reveal).
//
// Only in the cesspit. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitAmbush
    {
        public static readonly string[] Ambushers = { "Fish_Pit_Reflection", "Fish_Pit_PlinthOctopus", "Fish_Pit_ShelfMoray", "Fish_Pit_Dragonfish" };
        static readonly string[] Still = { "Fish_Pit_Reflection", "Fish_Pit_PlinthOctopus" };
        public const int StunTicks = 90;

        static HediffDef def;
        static HediffDef Def
        {
            get
            {
                if (def == null) def = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitAmbush");
                return def;
            }
        }

        public static bool Is(FishPawn f)
        {
            return f != null && f.Fish != null && Array.IndexOf(Ambushers, f.Fish.defName) >= 0;
        }

        public static bool Hidden(Pawn p)
        {
            return p != null && Def != null && p.health != null && p.health.hediffSet.HasHediff(Def);
        }

        // Every 250 ticks on a cesspit layer: hide the calm ones, show the rest.
        public static void Tick(Map map)
        {
            if (Def == null) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Is(f)) continue;
                bool calm = !f.Dead && !f.Downed && f.Faction == null && !f.InMentalState
                    && (f.mindState == null || now - f.mindState.lastHarmTick > 2500);
                if (!calm) { Reveal(f); continue; }
                if (!Hidden(f)) f.health.AddHediff(Def);
                if (Array.IndexOf(Still, f.Fish.defName) >= 0 && f.CurJobDef != JobDefOf.Wait)
                {
                    Job wait = JobMaker.MakeJob(JobDefOf.Wait);
                    wait.expiryInterval = 600;
                    f.jobs.StartJob(wait, JobCondition.InterruptForced);
                }
            }
        }

        public static void Reveal(Pawn p)
        {
            if (p == null || Def == null || p.health == null) return;
            Hediff h = p.health.hediffSet.GetFirstHediffOfDef(Def);
            if (h != null) p.health.RemoveHediff(h);
        }

        // It has seen a diver and turned. Returns the message to give, or null for the usual one.
        public static string Strike(FishPawn f, Pawn diver)
        {
            if (!Is(f)) return null;
            bool was = Hidden(f);
            Reveal(f);
            if (!was) return null;
            string name = f.Fish.defName;
            if (name != "Fish_Pit_Dragonfish" && diver.stances != null && diver.stances.stunner != null && diver.Position.InHorDistOf(f.Position, 6f))
            {
                diver.stances.stunner.StunFor(StunTicks, f);
                if (diver.Map != null) MoteMaker.ThrowText(diver.DrawPos, diver.Map, "Ambush!", new Color(1f, 0.55f, 0.45f), 3f);
            }
            string who = diver.LabelShort;
            switch (name)
            {
                case "Fish_Pit_Reflection": return "The floor under " + who + " rises: it was not the floor, it was a reflection.";
                case "Fish_Pit_PlinthOctopus": return "The statue beside " + who + " moves: it was a plinth octopus.";
                case "Fish_Pit_ShelfMoray": return "A shelf moray comes out of the books beside " + who + ".";
                case "Fish_Pit_Dragonfish": return "Two red lights in the dark: a dragonfish has been watching " + who + ", and it is coming.";
            }
            return null;
        }
    }
}
