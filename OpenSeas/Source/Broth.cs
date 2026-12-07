// BONE BROTH FOR THE SICK (BrothRounds; OS_WarmBroth, OS_WarmBrothThought; uses OS_FishStock). The kitchen's
// fish stock helps the hospital. A patient lying in a bed who needs medical rest (a colonist, a prisoner or a
// guest being looked after) and has not had broth lately is given a pot of fish stock, if one that is not
// forbidden lies within twelve cells of the bed: keep a few pots in the sickroom as medicine is kept. The pot
// is used up. For a day the patient has "warm broth": they gain immunity a little faster (eight parts in a
// hundred) and are in a better mood. It is looked at every two thousand ticks; nobody has to carry it, which
// is a simplification: the pot goes from the shelf to the patient by itself.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class BrothRounds : MapComponent
    {
        const float Reach = 12f;

        public BrothRounds(Map map) : base(map) { }

        public override void MapComponentTick()
        {
            if (Find.TickManager.TicksGame % 2000 != 311) return;
            try { Round(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] broth for the sick: " + e, 81223547); }
        }

        void Round()
        {
            ThingDef stock = DefDatabase<ThingDef>.GetNamedSilentFail("OS_FishStock");
            HediffDef warm = DefDatabase<HediffDef>.GetNamedSilentFail("OS_WarmBroth");
            if (stock == null || warm == null) return;
            List<Thing> pots = map.listerThings.ThingsOfDef(stock);
            if (pots.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || !p.RaceProps.Humanlike || p.health == null || !p.InBed()) continue;
                if (p.Faction != Faction.OfPlayer && p.HostFaction != Faction.OfPlayer) continue;
                if (!HealthAIUtility.ShouldSeekMedicalRest(p) || p.health.hediffSet.HasHediff(warm)) continue;
                Thing pot = null;
                for (int k = 0; k < pots.Count && pot == null; k++)
                {
                    Thing t = pots[k];
                    if (t != null && t.Spawned && !t.IsForbidden(Faction.OfPlayer) && t.Position.InHorDistOf(p.Position, Reach)) pot = t;
                }
                if (pot == null) continue;
                Thing one = pot.stackCount > 1 ? pot.SplitOff(1) : pot;
                if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
                p.health.AddHediff(warm);
                MoteMaker.ThrowText(p.DrawPos, map, "Warm broth", new Color(1f, 0.92f, 0.6f), 3.5f);
                return;                 // one patient a round; the list of pots has changed
            }
        }
    }
}
