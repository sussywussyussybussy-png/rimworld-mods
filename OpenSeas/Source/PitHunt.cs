// HOSTILE LIFE IN THE CESSPIT: what hunts divers, and what hunts everything else.
//
//  - HUNTERS ON SIGHT. Some of the cesspit's creatures (the rime serpent, the ironclaw sea scorpion, the lamp jaw,
//    the glassjaw, the blind maw, the vent eel) leave a diver alone only until they see one. Within their sight
//    (PitCreatures.Sight, longer at night for the night hunters), and with a clear line to them, they turn and
//    hunt that diver until one of them is dead (the game's permanent manhunter).
//  - CARNIVORES. Every little while, one of the layer's wild predators that is not busy goes after a smaller
//    creature near it (the game's own predator hunt: it kills and eats). Divers near it see "hunting".
//
// Both only on the cesspit's layers and its crystal shallows. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class PitHunt : MapComponent
    {
        int pit = -1;      // -1 not known yet, 0 not the cesspit, 1 the cesspit
        int wasNight = -1; // for the message at dusk and at dawn

        public PitHunt(Map map) : base(map) { }

        bool IsPit()
        {
            if (pit < 0)
            {
                bool yes = false;
                try { yes = CesspitLayers.DepthOf(map) >= 1 || Cesspit.IsSurface(map); }
                catch (Exception) { }
                pit = yes ? 1 : 0;
            }
            return pit == 1;
        }

        public override void MapComponentTick()
        {
            int now = Find.TickManager.TicksGame;
            if (now % 250 != 137) return;
            if (!IsPit()) return;
            try { Dusk(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] night on a cesspit layer: " + e, 81223959); }
            try { Watch(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's hunters: " + e, 81223953); }
            try { PitLog l = PitLog.Get; if (l != null) l.Look(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pit log: " + e, 81223968); }
            if (now % 2000 != 1137) return;
            try { Feed(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's carnivores: " + e, 81223954); }
        }

        static bool Wild(Pawn p)
        {
            return p != null && p.Spawned && !p.Dead && !p.Downed && p.Faction == null && !p.InMentalState;
        }

        // a word to the divers when night comes down on the layer, and when it lifts
        void Dusk()
        {
            if (CesspitLayers.DepthOf(map) < 1) return;
            int night = PitBiomes.NightNow() ? 1 : 0;
            if (wasNight >= 0 && night != wasNight && map.mapPawns.FreeColonistsSpawnedCount > 0)
                Messages.Message(night == 1
                    ? "Night on the layer: the water goes dark, the day's life slips away, and the night's is coming up. Some of it hunts."
                    : "Day again on the layer: the light comes back down, and the night's life goes wherever it goes.",
                    MessageTypeDefOf.NeutralEvent, false);
            wasNight = night;
        }

        // a hunter that sees a diver turns on them
        void Watch()
        {
            List<Pawn> ours = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p != null && !p.Dead && p.Faction == Faction.OfPlayer && p.RaceProps != null && p.RaceProps.Humanlike) ours.Add(p);
            }
            if (ours.Count == 0) return;
            bool night = PitBiomes.NightNow();
            var turned = new List<Pawn>();
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Fish == null) continue;
                float sight = PitCreatures.Sight(f.Fish.defName, night);
                if (sight <= 0f) continue;
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn d = ours[j];
                    if (!d.Position.InHorDistOf(f.Position, sight) || !GenSight.LineOfSight(f.Position, d.Position, map)) continue;
                    if (f.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, transitionSilently: true))
                    {
                        turned.Add(f);
                        Messages.Message("The " + f.LabelNoCount + " has seen " + d.LabelShort + ", and it is coming.", new LookTargets(f), MessageTypeDefOf.ThreatBig, false);
                    }
                    break;
                }
            }
        }

        // a predator goes after something smaller
        void Feed()
        {
            JobDef hunt = DefDatabase<JobDef>.GetNamedSilentFail("PredatorHunt");
            if (hunt == null) return;
            var hunters = new List<FishPawn>();
            var prey = new List<FishPawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f)) continue;
                prey.Add(f);
                if (f.RaceProps.predator && (f.CurJob == null || f.CurJob.def != hunt)) hunters.Add(f);
            }
            if (hunters.Count == 0) return;
            FishPawn h = hunters.RandomElement();
            float most = Mathf.Max(h.RaceProps.maxPreyBodySize, h.BodySize * 0.9f);
            FishPawn best = null;
            float bestDist = 196f;
            for (int i = 0; i < prey.Count; i++)
            {
                FishPawn q = prey[i];
                if (q == h || q.def == h.def || q.BodySize > most) continue;
                float dist = (q.Position - h.Position).LengthHorizontalSquared;
                if (dist >= bestDist || !h.CanReach(q, PathEndMode.Touch, Danger.Deadly)) continue;
                best = q; bestDist = dist;
            }
            if (best == null) return;
            Job j = JobMaker.MakeJob(hunt, best);
            j.killIncappedTarget = true;
            h.jobs.StartJob(j, JobCondition.InterruptForced);
            IReadOnlyList<Pawn> seen = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < seen.Count; i++)
                if (seen[i].Position.InHorDistOf(h.Position, 20f))
                {
                    MoteMaker.ThrowText(h.DrawPos, map, "hunting", new Color(1f, 0.55f, 0.45f), 3f);
                    break;
                }
        }
    }
}
