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
//  - BATH SALTS (round 642, CompUseEffect_PitBathSalts, Washroom). The soapfish's lather, scraped off and dried, is bath
//    salts (OS_PitBathSalts: three from every soapfish butchered, PitKeepsakes; two from a loofah crab's sponge). A
//    colonist can take a long soak with a handful, anywhere at home (an hour): a good deal of recreation, a little rest,
//    and the bathhouse comes back to them (+4 for a day). And a jar of them in reach of a sushi bar and the washroom
//    smells of the drowned bathhouse: a little better review ("the washroom smelled of hot water and soap").
//  - THE TOWEL RAY (round 643, Towel). While a diver soaks by day, a towel ray nearby (within twelve steps) comes over
//    and waits by the pool. When the diver climbs out (within an hour of soaking, and within three steps of a towel
//    ray), it wraps itself round them: any cold they had (hypothermia) is mostly gone, and they are wrapped in a warm
//    towel at the bottom of the sea (+3), once a soak.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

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
                if (pool == null)
                {
                    try { Towel(p, map); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the towel ray: " + e, 81224035); }
                    continue;
                }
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
                soaked[p.thingIDNumber] = Find.TickManager.TicksGame;
                try { Fetch(p, map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the towel ray: " + e, 81224035); }
                if (matron != null && matron.Position.InHorDistOf(p.Position, 8f) && GenSight.LineOfSight(matron.Position, p.Position, map)) PitThoughts.Give(p, "OS_PitThought_Scrubbed");
                else PitThoughts.Give(p, "OS_PitThought_HotBath");
                if (!mem.toldBath)
                {
                    mem.toldBath = true;
                    Messages.Message(p.LabelShort + " has found the water in the bathhouse's pool hot, really hot, steaming even at this depth, and is soaking in it. Wounds close faster in it, and it is the best they have felt in a long time.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        public const string SaltsDef = "OS_PitBathSalts";

        // bath salts in reach of a sushi bar: the washroom (round 642)
        public static float Washroom(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(SaltsDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
                if (all[i].Spawned && all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius))
                {
                    why += ", and the washroom smelled of hot water and soap";
                    return 0.15f;
                }
            return 0f;
        }

        public const string TowelDef = "Fish_Pit_TowelRay";
        static readonly Dictionary<int, int> soaked = new Dictionary<int, int>();       // diver -> tick last soaked (not saved)

        static FishPawn TowelNear(Pawn p, Map map, float within)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn best = null;
            float bd = within * within;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.InMentalState || f.Fish == null || f.Fish.defName != TowelDef) continue;
                float dist = (f.Position - p.Position).LengthHorizontalSquared;
                if (dist <= bd) { bd = dist; best = f; }
            }
            return best;
        }

        // a soaking diver: a towel ray comes over and waits
        static void Fetch(Pawn p, Map map)
        {
            FishPawn ray = TowelNear(p, map, 12f);
            if (ray == null || ray.Position.InHorDistOf(p.Position, 3f) || (ray.CurJob != null && ray.CurJob.def == JobDefOf.Goto)) return;
            IntVec3 to;
            if (!CellFinder.TryFindRandomReachableNearbyCell(p.Position, map, 2, TraverseParms.For(ray), c => c.Standable(map) && c != p.Position, null, out to)) return;
            Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
            job.locomotionUrgency = LocomotionUrgency.Walk;
            ray.jobs.StartJob(job, JobCondition.InterruptForced);
        }

        // out of the pool: the towel ray wraps itself round them
        static void Towel(Pawn p, Map map)
        {
            int at;
            if (!soaked.TryGetValue(p.thingIDNumber, out at)) return;
            if (Find.TickManager.TicksGame - at > 2500) { soaked.Remove(p.thingIDNumber); return; }
            FishPawn ray = TowelNear(p, map, 3f);
            if (ray == null) return;
            soaked.Remove(p.thingIDNumber);
            Hediff cold = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
            if (cold != null) { cold.Severity -= 0.3f; if (cold.Severity <= 0.001f) p.health.RemoveHediff(cold); }
            PitThoughts.Give(p, "OS_PitThought_Towelled");
            MoteMaker.ThrowText(p.DrawPos, map, "wrapped up", 3f);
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

    // a handful of bath salts in a long soak (round 642)
    public class CompUseEffect_PitBathSalts : CompUseEffect
    {
        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            if (p.MapHeld == null || !p.MapHeld.IsPlayerHome) return "Only at home, where there is a bath to be had.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            if (usedBy == null || usedBy.needs == null) return;
            if (usedBy.needs.joy != null) usedBy.needs.joy.GainJoy(0.4f, JoyKindDefOf.Meditative);
            if (usedBy.needs.rest != null) usedBy.needs.rest.CurLevel = Math.Min(1f, usedBy.needs.rest.CurLevel + 0.1f);
            PitThoughts.Give(usedBy, "OS_PitThought_SaltBath");
            MoteMaker.ThrowText(usedBy.DrawPos, usedBy.Map, "a long soak", 3f);
        }
    }
}
