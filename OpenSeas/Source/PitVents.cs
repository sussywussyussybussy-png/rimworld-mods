// THE VENTS BREATHE (round 1173). The brine vents: "Crusts of rust-red mineral ring vents in the floor that breathe out a
// shimmer." Each 250 ticks from PitHunt, on the brine vents:
//  - Shimmer: a few vent-crust cells (OS_PitVentCrust) near each diver throw a heat glow, every look.
//  - Breath: about once an hour the vents breathe out together ("*hiss*" over each diver on the crust); a diver standing
//    on vent crust then is scalded a little (Burn 3) unless their gear cools them. A reason to step off the crust.
//  - Gold in the crust: a diver standing on vent crust may (one look in forty) scrape a few flecks of gold out of it, as
//    real vents lay down metal (2 to 5 gold, "*scrape*", a message), at most three a visit to the layer.
//  - The vents' own life knows first (round 1563): the breath no longer comes out of nowhere. When it is coming, the
//    vents' own creatures feel it WarnTicks (750, about twelve seconds) before it does: by day every Pompeii worm on the
//    layer pulls into its tube ("*into its tube*") and keeps still there, by night every ember goby slips off the crust
//    it sits on ("*off the crust*"). If a diver is standing on the crust then, a message says what the worms or the
//    gobies did, time enough to step off. Kill them all and nothing warns the divers any more.
// Per layer map, not saved. ErrorOnce 81224423. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitVents
    {
        public const string Place = "Vents", Crust = "OS_PitVentCrust";
        public const float BreathChance = 1f / 10f, GoldChance = 1f / 40f;
        public const int MaxGold = 3;
        public const int WarnTicks = 750;                                           // round 1563: the worms' warning comes first
        public const string Worm = "Fish_Pit_PompeiiWorm", Goby = "Fish_Pit_EmberGoby";
        static readonly Dictionary<int, int> gold = new Dictionary<int, int>();     // layer map id -> finds this visit
        static readonly Dictionary<int, int> due = new Dictionary<int, int>();      // layer map id -> tick the breath comes (round 1563)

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
            bool breath = false;
            int now = Find.TickManager.TicksGame, at;
            if (due.TryGetValue(map.uniqueID, out at))
            {
                if (now >= at)
                {
                    due.Remove(map.uniqueID);
                    breath = now - at < WarnTicks;      // a warning left over from long ago (the game paused off the layer) is let go
                }
            }
            else if (Rand.Chance(BreathChance))
            {
                due[map.uniqueID] = now + WarnTicks;
                try { Warn(map, ours, crust); }
                catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the Pompeii worms' warning: " + e, 81237590); }
            }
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

        // round 1563: the vents' own life feels the breath coming before the divers do
        static void Warn(Map map, IReadOnlyList<Pawn> ours, TerrainDef crust)
        {
            int worms = 0, gobies = 0;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || !f.Spawned || f.Fish == null || f.jobs == null) continue;
                string kind = f.Fish.defName;
                if (kind == Worm)
                {
                    if (f.Downed || f.InMentalState) continue;
                    MoteMaker.ThrowText(f.DrawPos, map, "*into its tube*", new Color(1f, 0.55f, 0.5f), 2.5f);
                    Job wait = JobMaker.MakeJob(JobDefOf.Wait);
                    wait.expiryInterval = WarnTicks + 250;
                    f.jobs.StartJob(wait, JobCondition.InterruptForced);
                    worms++;
                }
                else if (kind == Goby)
                {
                    if (f.Downed || f.InMentalState || f.Position.GetTerrain(map) != crust) continue;
                    IntVec3 to;
                    if (!CellFinder.TryFindRandomCellNear(f.Position, map, 8, delegate(IntVec3 c) { return c.Standable(map) && c.GetTerrain(map) != crust; }, out to)) continue;
                    MoteMaker.ThrowText(f.DrawPos, map, "*off the crust*", new Color(1f, 0.6f, 0.3f), 2.5f);
                    Job go = JobMaker.MakeJob(JobDefOf.Goto, to);
                    go.locomotionUrgency = LocomotionUrgency.Jog;
                    f.jobs.StartJob(go, JobCondition.InterruptForced);
                    gobies++;
                }
            }
            if (worms + gobies == 0) return;
            Pawn on = null;
            for (int i = 0; i < ours.Count; i++)
                if (!ours[i].Dead && ours[i].Spawned && ours[i].Position.GetTerrain(map) == crust) { on = ours[i]; break; }
            if (on == null) return;
            string what = worms > 0
                ? "Every Pompeii worm on the vents has pulled into its tube at once."
                : "Every ember goby on the vents has slipped off the crust at once.";
            Messages.Message(what + " The vents are about to breathe, and " + on.LabelShort + " is standing on the crust.",
                new LookTargets(on), MessageTypeDefOf.ThreatSmall, false);
        }

        static bool Cooled(Pawn p)
        {
            foreach (PitGear g in CesspitBody.Gear(p)) if (g.cool > 0f) return true;
            return false;
        }
    }
}
