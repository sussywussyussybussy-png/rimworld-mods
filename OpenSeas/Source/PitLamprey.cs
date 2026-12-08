// THE PITCH LAMPREY FASTENS ON (round 566). A pitch lamprey hunting a diver, once it is beside them, may fasten onto
// their suit instead of biting and letting go: the lamprey is gone from the water and the diver has OS_PitLamprey,
// which drains a little blood every so often (blood loss) until:
//  - someone cuts it off: it is tendable, and a doctor (or the diver themself) tending it pulls it free, and the
//    lamprey is dropped beside them, dead, as a fish; or
//  - the diver is out of the cesspit's water: in the air it lets go by itself.
// A diver can carry only one. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitLamprey
    {
        public const string Lamprey = "Fish_Pit_PitchLamprey";
        public const float FastenChance = 0.35f;

        static HediffDef def;
        public static HediffDef Def
        {
            get
            {
                if (def == null) def = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitLamprey");
                return def;
            }
        }

        // every 250 ticks on a cesspit layer, from PitHunt
        public static void Tick(Map map)
        {
            if (Def == null) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn fastened = null;
            Pawn on = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Fish.defName != Lamprey || !f.InMentalState) continue;
                Pawn d = f.CurJob != null ? f.CurJob.targetA.Thing as Pawn : null;
                if (d == null || d.Dead || d.Faction != Faction.OfPlayer || d.RaceProps == null || !d.RaceProps.Humanlike) continue;
                if (!f.Position.AdjacentTo8WayOrInside(d.Position) || d.health.hediffSet.HasHediff(Def)) continue;
                if (!Rand.Chance(FastenChance)) continue;
                fastened = f; on = d;
                break;
            }
            if (fastened == null) return;
            on.health.AddHediff(Def);
            PitThoughts.Give(on, "OS_PitThought_Lamprey");
            PitHardened.Mark(on, "drunk from by a lamprey");
            Messages.Message("A pitch lamprey has fastened onto " + on.LabelShort + "'s suit and is drinking. Someone has to cut it off (tend " + on.LabelShort + "), or get them out of the water.",
                new LookTargets(on), MessageTypeDefOf.ThreatSmall, false);
            fastened.Destroy(DestroyMode.Vanish);
        }
    }

    public class Hediff_PitLamprey : HediffWithComps
    {
        public const float Drain = 0.025f;      // blood loss every 600 ticks: about 0.1 an hour

        public override bool TendableNow(bool ignoreTimer = false) { return true; }

        public override void Tended(float quality, float maxQuality, int batchPosition = 0)
        {
            base.Tended(quality, maxQuality, batchPosition);
            Pawn p = pawn;
            try
            {
                ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(PitLamprey.Lamprey);
                if (fish != null && p != null && p.MapHeld != null)
                    GenPlace.TryPlaceThing(ThingMaker.MakeThing(fish), p.PositionHeld, p.MapHeld, ThingPlaceMode.Near);
                if (p != null) Messages.Message("The pitch lamprey is cut off " + p.LabelShort + "'s suit.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] cutting off a lamprey: " + e, 81223975); }
            if (p != null) p.health.RemoveHediff(this);
        }

        public override void PostTick()
        {
            base.PostTick();
            if (pawn == null || !pawn.IsHashIntervalTick(600)) return;
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer == null || pawn.MapHeld != d.layer)
            {
                Messages.Message("Out of the water, the pitch lamprey lets go of " + pawn.LabelShort + ".", new LookTargets(pawn), MessageTypeDefOf.NeutralEvent, false);
                pawn.health.RemoveHediff(this);
                return;
            }
            HealthUtility.AdjustSeverity(pawn, HediffDefOf.BloodLoss, Drain);
        }
    }
}
