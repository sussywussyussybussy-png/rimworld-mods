// THE COOKIECUTTER'S PLUG (round 586). A cookiecutter shark beside a diver may clamp on and twist out a little round
// plug (a small bite) and dart off. The first time, the diver keeps a neat round scar for good (OS_CookiecutterScar,
// on the torso, harmless) and is rather proud of it: a story to tell (OS_PitThought_Cookiecutter). Every 250 ticks on
// a cesspit layer, from PitHunt.
//
// THE CLOWN TRIGGERFISH'S PATCH (round 593): by day a clown triggerfish guards its patch of the reef and bites a diver
// who comes beside it (not a hunter: a nip, now and then, and a message the first time on a layer).
//
// THE LAMPREY'S RING (round 1665): a pitch lamprey that comes off a diver (cut off, tended off, or letting go in the
// air; Hediff_PitLamprey.PostRemoved) leaves a ring of small pale tooth marks on them for good, the first time
// (OS_PitLampreyRing, on the torso, harmless). At home, out in the rain (RainRate RingRain or more, not under a roof),
// the ring goes cold, as if something were fastened there again (OS_PitThought_LampreyRing, -2, half a day; looked at
// every RingEvery ticks by Hediff_PitLampreyRing). ErrorOnce 81238100.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitScars
    {
        public const string Cookiecutter = "Fish_Pit_Cookiecutter";
        public const float BiteChance = 0.12f;
        public const float Plug = 5f;

        public const string Trigger = "Fish_Pit_ClownTrigger";
        public const float NipChance = 0.2f, Nip = 3f;

        public const string Ring = "OS_PitLampreyRing", RingThought = "OS_PitThought_LampreyRing";
        public const int RingEvery = 2500;
        public const float RingRain = 0.25f;

        public static void Tick(Map map)
        {
            try { Patch(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the triggerfish's patch: " + e, 81223992); }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            List<Pawn> ours = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Fish.defName != Cookiecutter) continue;
                if (ours == null) ours = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn d = ours[j];
                    if (d.Dead || !f.Position.AdjacentTo8WayOrInside(d.Position) || !Rand.Chance(BiteChance)) continue;
                    Bite(f, d);
                    return;     // one plug at a time
                }
            }
        }

        static void Patch(Map map)
        {
            if (PitBiomes.NightNow()) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            IReadOnlyList<Pawn> ours = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Fish.defName != Trigger || f.Faction != null) continue;
                if (ours == null) ours = map.mapPawns.FreeColonistsSpawned;
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn d = ours[j];
                    if (d.Dead || !f.Position.AdjacentTo8WayOrInside(d.Position) || !Rand.Chance(NipChance)) continue;
                    d.TakeDamage(new DamageInfo(DamageDefOf.Bite, Nip, 0f, -1f, f));
                    PitMapMemory mem = PitMapMemory.Of(map);
                    if (mem != null && !mem.warnedTrigger)
                    {
                        mem.warnedTrigger = true;
                        Messages.Message("A clown triggerfish has bitten " + d.LabelShort + " for coming too near its patch of reef. They guard it all day.", new LookTargets(d), MessageTypeDefOf.NegativeEvent, false);
                    }
                    break;
                }
            }
        }

        // the lamprey has come off: the first time, it leaves its ring (round 1665)
        public static void LampreyRing(Pawn p)
        {
            try
            {
                if (p == null || p.Dead || p.health == null || p.RaceProps == null || !p.RaceProps.Humanlike) return;
                HediffDef ring = DefDatabase<HediffDef>.GetNamedSilentFail(Ring);
                if (ring == null || p.health.hediffSet.HasHediff(ring)) return;
                p.health.AddHediff(ring, p.RaceProps.body.corePart);
                if (p.Faction == Faction.OfPlayer)
                    Messages.Message("The pitch lamprey has left a ring of small pale tooth marks on " + p.LabelShort + "'s side. It will not fade.",
                        new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lamprey's ring: " + e, 81238100); }
        }

        static void Bite(FishPawn f, Pawn d)
        {
            d.TakeDamage(new DamageInfo(DamageDefOf.Bite, Plug, 0f, -1f, f));
            PitHardened.Mark(d, "bitten by a cookiecutter");
            HediffDef scar = DefDatabase<HediffDef>.GetNamedSilentFail("OS_CookiecutterScar");
            bool first = scar != null && !d.Dead && !d.health.hediffSet.HasHediff(scar);
            if (first)
            {
                d.health.AddHediff(scar, d.RaceProps.body.corePart);
                PitThoughts.Give(d, "OS_PitThought_Cookiecutter");
            }
            Messages.Message("A cookiecutter shark has twisted a little round plug out of " + d.LabelShort + " and darted off." + (first ? " It will leave a neat round scar, and a story." : ""),
                new LookTargets(d), MessageTypeDefOf.NegativeEvent, false);
            // it darts off: a few cells away, if there is water for it
            for (int k = 0; k < 10; k++)
            {
                IntVec3 c = f.Position + GenRadial.RadialPattern[Rand.Range(9, 37)];
                if (CesspitFish.Swims(c, f.Map)) { f.Position = c; f.Notify_Teleported(true, true); break; }
            }
        }
    }

    // THE LAMPREY'S RING (round 1665): it goes cold in the rain, at home
    public class Hediff_PitLampreyRing : HediffWithComps
    {
        public override void PostTick()
        {
            base.PostTick();
            if (pawn == null || !pawn.Spawned || pawn.Dead || !pawn.IsHashIntervalTick(PitScars.RingEvery)) return;
            Map m = pawn.Map;
            if (m == null || m.weatherManager == null || CesspitLayers.DepthOf(m) >= 1) return;
            if (m.weatherManager.RainRate < PitScars.RingRain || pawn.Position.Roofed(m)) return;
            PitThoughts.Give(pawn, PitScars.RingThought);
        }
    }
}
