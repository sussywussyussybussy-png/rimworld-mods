// THE PITCH LAMPREY FASTENS ON (round 566). A pitch lamprey hunting a diver, once it is beside them, may fasten onto
// their suit instead of biting and letting go: the lamprey is gone from the water and the diver has OS_PitLamprey,
// which drains a little blood every so often (blood loss) until:
//  - someone cuts it off: it is tendable, and a doctor (or the diver themself) tending it pulls it free, and the
//    lamprey is dropped beside them, dead, as a fish; or
//  - the diver is out of the cesspit's water: in the air it lets go by itself; or
//  - a teammate beside them cuts it off (round 1252): a colonist next to a diver with a lamprey on has the button
//    "Cut the lamprey off <name>" (CutButton, from CesspitDive's colonist buttons), no medicine needed.
// A diver can carry only one.
// A PIE FIT FOR A KING (round 1629): a pitch lamprey that comes off a diver, cut off or let go in the air (it now
// drops at their feet there too, Hediff_PitLamprey), bakes at a stove into a lamprey pie (OS_PitLampreyPie,
// OS_PitCook_LampreyPie: one lamprey and ten vegetables), the dish once sent to kings. Whoever eats one feels like one
// (OS_PitThought_LampreyPie, +4, three days); whoever eats a second while the first is still on their mind has a
// surfeit of lampreys (IngestionOutcomeDoer_PitLampreyPie): food poisoning, as a king had once. ErrorOnce 81237920.
// THE LAMPREY'S RING (round 1665): however it comes off, it leaves a ring of tooth marks (PitScars.LampreyRing).
// Not tested in the game. C# 5.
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

        // the lamprey comes off: dropped beside them, dead, as a fish
        public static void Cut(Pawn p, Pawn by)
        {
            if (p == null || Def == null) return;
            Hediff h = p.health.hediffSet.GetFirstHediffOfDef(Def);
            try
            {
                ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(Lamprey);
                if (fish != null && p.MapHeld != null)
                    GenPlace.TryPlaceThing(ThingMaker.MakeThing(fish), p.PositionHeld, p.MapHeld, ThingPlaceMode.Near);
                string who = by != null && by != p ? by.LabelShort + " has cut" : "The pitch lamprey is cut";
                Messages.Message(by != null && by != p ? who + " the pitch lamprey off " + p.LabelShort + "'s suit." : who + " off " + p.LabelShort + "'s suit.",
                    new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                if (by != null && by != p && by.Map != null) MoteMaker.ThrowText(by.DrawPos, by.Map, "*snip*", 2.5f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] cutting off a lamprey: " + e, 81223975); }
            if (h != null) p.health.RemoveHediff(h);
        }

        // TEAMMATES CUT EACH OTHER FREE (round 1252): the colonist beside a diver with a lamprey on
        public static Command CutButton(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || Def == null || CesspitLayers.DepthOf(p.Map) < 1) return null;
            Pawn on = null;
            IReadOnlyList<Pawn> ours = p.Map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn d = ours[i];
                if (d != p && !d.Dead && d.Position.AdjacentTo8WayOrInside(p.Position) && d.health.hediffSet.HasHediff(Def)) { on = d; break; }
            }
            if (on == null) return null;
            Pawn victim = on;
            var c = new Command_Action
            {
                defaultLabel = "Cut the lamprey off " + victim.LabelShort,
                defaultDesc = "A pitch lamprey is fastened on " + victim.LabelShort + "'s suit, drinking. " + p.LabelShort + " is right beside them and can cut it off.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/Fish/" + Lamprey, false) ?? BaseContent.BadTex,
                action = delegate { Cut(victim, p); }
            };
            if (p.Downed) c.Disable(p.LabelShort + " is down.");
            return c;
        }
    }

    public class Hediff_PitLamprey : HediffWithComps
    {
        public const float Drain = 0.025f;      // blood loss every 600 ticks: about 0.1 an hour

        public override bool TendableNow(bool ignoreTimer = false) { return true; }

        public override void Tended(float quality, float maxQuality, int batchPosition = 0)
        {
            base.Tended(quality, maxQuality, batchPosition);
            PitLamprey.Cut(pawn, null);
        }

        // however it comes off, it leaves its ring (round 1665, PitScars.LampreyRing)
        public override void PostRemoved()
        {
            base.PostRemoved();
            PitScars.LampreyRing(pawn);
        }

        public override void PostTick()
        {
            base.PostTick();
            if (pawn == null || !pawn.IsHashIntervalTick(600)) return;
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer == null || pawn.MapHeld != d.layer)
            {
                bool dropped = false;
                try
                {
                    // it lets go and drops at their feet, dead: brought up, for the pie (round 1629)
                    ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(PitLamprey.Lamprey);
                    if (fish != null && pawn.Spawned && pawn.Map != null)
                        dropped = GenPlace.TryPlaceThing(ThingMaker.MakeThing(fish), pawn.Position, pawn.Map, ThingPlaceMode.Near);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a lamprey letting go in the air: " + e, 81237920); }
                Messages.Message(dropped ? "Out of the water, the pitch lamprey lets go of " + pawn.LabelShort + " and drops dead at their feet."
                    : "Out of the water, the pitch lamprey lets go of " + pawn.LabelShort + ".", new LookTargets(pawn), MessageTypeDefOf.NeutralEvent, false);
                pawn.health.RemoveHediff(this);
                return;
            }
            HealthUtility.AdjustSeverity(pawn, HediffDefOf.BloodLoss, Drain);
        }
    }

    // A SURFEIT OF LAMPREYS (round 1629): the lamprey pie's outcome. The first is a feast; a second while the first is
    // still on the eater's mind is food poisoning.
    public class IngestionOutcomeDoer_PitLampreyPie : IngestionOutcomeDoer
    {
        public const string Thought = "OS_PitThought_LampreyPie";

        protected override void DoIngestionOutcomeSpecial(Pawn pawn, Thing ingested, int ingestedCount)
        {
            if (pawn == null || pawn.Dead || pawn.needs == null || pawn.needs.mood == null) return;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            if (t == null) return;
            if (pawn.needs.mood.thoughts.memories.GetFirstMemoryOfDef(t) == null) { pawn.needs.mood.thoughts.memories.TryGainMemory(t); return; }
            try
            {
                if (pawn.health.hediffSet.HasHediff(HediffDefOf.FoodPoisoning)) return;
                pawn.health.AddHediff(HediffDefOf.FoodPoisoning);
                if (pawn.Faction == Faction.OfPlayer)
                    Messages.Message(pawn.LabelShort + " has had lamprey pie twice in three days, and has a surfeit of lampreys. A king died of exactly this once.",
                        new LookTargets(pawn), MessageTypeDefOf.NegativeHealthEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a surfeit of lampreys: " + e, 81237921); }
        }
    }
}
