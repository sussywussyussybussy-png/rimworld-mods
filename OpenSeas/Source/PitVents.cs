// THE VENTS BREATHE (round 1173). The brine vents: "Crusts of rust-red mineral ring vents in the floor that breathe out a
// shimmer." Each 250 ticks from PitHunt, on the brine vents:
//  - Shimmer: a few vent-crust cells (OS_PitVentCrust) near each diver throw a heat glow, every look.
//  - Breath: about once an hour the vents breathe out together ("*hiss*" over each diver on the crust); a diver standing
//    on vent crust then is scalded a little (Burn 3) unless their gear cools them. A reason to step off the crust.
//  - Gold in the crust: a diver standing on vent crust may (one look in forty) scrape a few flecks of gold out of it, as
//    real vents lay down metal (2 to 5 gold, "*scrape*", a message), at most three a visit to the layer.
// Per layer map, not saved. ErrorOnce 81224423. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitVents
    {
        public const string Place = "Vents", Crust = "OS_PitVentCrust";
        public const float BreathChance = 1f / 10f, GoldChance = 1f / 40f;
        public const int MaxGold = 3;
        static readonly Dictionary<int, int> gold = new Dictionary<int, int>();     // layer map id -> finds this visit

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            try { PitVentCurrent.Tick(map, ours); }        // the vents' current (round 1236)
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the vents' current: " + e, 81224459); }
            TerrainDef crust = DefDatabase<TerrainDef>.GetNamedSilentFail(Crust);
            if (crust == null) return;
            bool breath = Rand.Chance(BreathChance);
            int found;
            gold.TryGetValue(map.uniqueID, out found);
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || !p.Spawned) continue;
                for (int k = 0; k < 3; k++)
                {
                    IntVec3 c = p.Position + new IntVec3(Rand.RangeInclusive(-6, 6), 0, Rand.RangeInclusive(-6, 6));
                    if (c.InBounds(map) && c.GetTerrain(map) == crust && c.ShouldSpawnMotesAt(map)) FleckMaker.ThrowHeatGlow(c, map, 1.2f);
                }
                if (p.Position.GetTerrain(map) != crust) continue;
                if (breath)
                {
                    MoteMaker.ThrowText(p.DrawPos, map, "*hiss*", new Color(1f, 0.6f, 0.4f), 2f);
                    if (!Cooled(p)) p.TakeDamage(new DamageInfo(DamageDefOf.Burn, 3f));
                }
                if (p.Downed || found >= MaxGold || !Rand.Chance(GoldChance)) continue;
                ThingDef g = DefDatabase<ThingDef>.GetNamedSilentFail("Gold");
                if (g == null) continue;
                found++;
                gold[map.uniqueID] = found;
                Thing t = ThingMaker.MakeThing(g);
                t.stackCount = Rand.RangeInclusive(2, 5);
                GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(p.DrawPos, map, "*scrape*", new Color(1f, 0.85f, 0.35f), 2.5f);
                Messages.Message(p.LabelShort + " has scraped a few flecks of gold out of the warm vent crust, laid down there by the water a grain at a time.",
                    new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        static bool Cooled(Pawn p)
        {
            foreach (PitGear g in CesspitBody.Gear(p)) if (g.cool > 0f) return true;
            return false;
        }
    }
}
