// THE DROWNED BATHHOUSE (round 640), a stratum below the unbottom. A bathhouse bigger than a town, its tiles green and
// white, its pools round and deep, and in them, by day, the water is hot: it steams, even down here. At night the pools
// go cold and the pipes knock. Every 250 ticks on a cesspit layer, from PitHunt:
//  - THE HOT POOLS. By day, a diver standing in or beside one of the pools (within a step) soaks: their wounds close a
//    little each look (every injury heals a little, scars aside), and they come out pink and easy (+5 for half a day).
//    The first time each dive, a message says so.
//  - COLD AT NIGHT. From dusk the pools are cold and do nothing; the scald shark, furious about it, hunts the place
//    (the night roster). A message the first night a diver stands at a cold pool.
//  - THE BATH MATRON (round 641, Order, Matron). While the bath matron (the rare visitor) is on the layer, alive and
//    up, she keeps order: nothing in the bathhouse turns on a diver (PitHunt.Watch stops, as for the pacemaker jelly),
//    and anything already hunting gives it up and behaves (a message the first time). And a diver who soaks in a hot
//    pool in her sight (within eight steps) is scrubbed, thoroughly, by a seal, which nobody forgets (+6 for three
//    days, in place of the plain hot bath).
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

        public const string MatronDef = "Fish_Pit_BathMatron";

        // the bath matron, alive and up on the bathhouse, or null
        public static FishPawn Matron(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (map == null || cd == null || cd.layer != map || cd.biome != Key) return null;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == MatronDef) return f;
            }
            return null;
        }

        // for PitHunt.Watch: nothing hunts while she is here
        public static bool Order(Map map) { return Matron(map) != null; }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            FishPawn matron = Matron(map);
            if (matron != null) Behave(map, matron, mem);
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
                if (matron != null && matron.Position.InHorDistOf(p.Position, 8f) && GenSight.LineOfSight(matron.Position, p.Position, map)) PitThoughts.Give(p, "OS_PitThought_Scrubbed");
                else PitThoughts.Give(p, "OS_PitThought_HotBath");
                if (!mem.toldBath)
                {
                    mem.toldBath = true;
                    Messages.Message(p.LabelShort + " has found the water in the bathhouse's pool hot, really hot, steaming even at this depth, and is soaking in it. Wounds close faster in it, and it is the best they have felt in a long time.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        // anything hunting gives it up while she is here
        static void Behave(Map map, FishPawn matron, PitMapMemory mem)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int n = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f == matron || f.Dead || !f.Spawned) continue;
                if (f.MentalStateDef != MentalStateDefOf.Manhunter && f.MentalStateDef != MentalStateDefOf.ManhunterPermanent) continue;
                f.mindState.mentalStateHandler.CurState.RecoverFromState();
                n++;
            }
            if (n > 0 && !mem.toldMatron)
            {
                mem.toldMatron = true;
                Messages.Message("The bath matron has heaved herself into the bathhouse, and looked round, slowly, with her whiskers forward, and everything that was hunting has stopped, and gone quiet, and is behaving. Nothing hunts in her bathhouse while she is in it.", new LookTargets(matron), MessageTypeDefOf.PositiveEvent, false);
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
