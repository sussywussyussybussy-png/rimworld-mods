// THE DROWNED BATHHOUSE (round 640), a stratum below the unbottom. A bathhouse bigger than a town, its tiles green and
// white, its pools round and deep, and in them, by day, the water is hot: it steams, even down here. At night the pools
// go cold and the pipes knock. Every 250 ticks on a cesspit layer, from PitHunt:
//  - THE HOT POOLS. By day, a diver standing in or beside one of the pools (within a step) soaks: their wounds close a
//    little each look (every injury heals a little, scars aside), and they come out pink and easy (+5 for half a day).
//    The first time each dive, a message says so.
//  - COLD AT NIGHT. From dusk the pools are cold and do nothing; the scald shark, furious about it, hunts the place
//    (the night roster). A message the first night a diver stands at a cold pool.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitBath
    {
        public const string Key = "Bath", Pool = "OS_PitFeature_HotPool";
        public const float Heal = 0.12f, Reach = 1.9f;

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef poolDef = DefDatabase<ThingDef>.GetNamedSilentFail(Pool);
            if (poolDef == null) return;
            List<Thing> pools = map.listerThings.ThingsOfDef(poolDef);
            bool night = PitBiomes.NightNow();
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                Thing pool = null;
                for (int i = 0; i < pools.Count; i++) if (pools[i].Position.InHorDistOf(p.Position, Reach)) { pool = pools[i]; break; }
                if (pool == null) continue;
                if (night)
                {
                    if (!mem.toldColdBath)
                    {
                        mem.toldColdBath = true;
                        Messages.Message("The pool by " + p.LabelShort + " has gone cold with the dark, and the pipes are knocking. The hot water comes by day. Something in the bathhouse is very angry about it.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                Soak(p);
                PitThoughts.Give(p, "OS_PitThought_HotBath");
                if (!mem.toldBath)
                {
                    mem.toldBath = true;
                    Messages.Message(p.LabelShort + " has found the water in the bathhouse's pool hot, really hot, steaming even at this depth, and is soaking in it. Wounds close faster in it, and it is the best they have felt in a long time.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        // every open injury heals a little
        static void Soak(Pawn p)
        {
            if (p.health == null || p.health.hediffSet == null) return;
            var hurt = new List<Hediff_Injury>();
            p.health.hediffSet.GetHediffs<Hediff_Injury>(ref hurt);
            for (int i = 0; i < hurt.Count; i++)
                if (!hurt[i].IsPermanent() && hurt[i].Severity > 0f) hurt[i].Heal(Heal);
        }
    }
}
