// Sea life surfacing. Now and then creatures come up from below: fish and seabirds' prey often, whales, sharks
// and manatees now and then, and very rarely something legendary (a kraken, the megalodon, the leviathan, the old
// grey, the colossal squid...). What comes up depends on how deep it normally lives (SeaLife.cs) and on the map's
// latitude and water temperature. Everything goes back down after a while - unless it has been killed, downed or
// tamed. While up here they keep to the water (the raft mod's aquatic pathing; Waves leaves them in the sea) and
// water-breathers don't suffocate (Ocean Overhaul's air exposure, Ocean Floor's out-of-water are held off).
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using RimWorld.Planet;

namespace OpenSeas
{
    public static class Surfacing
    {
        static readonly HashSet<int> up = new HashSet<int>();
        static List<HediffDef> airHediffs;

        public static bool IsUp(Pawn p) { return p != null && up.Contains(p.thingIDNumber); }
        public static void MarkUp(Pawn p, bool on) { if (p == null) return; if (on) up.Add(p.thingIDNumber); else up.Remove(p.thingIDNumber); }

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                MethodInfo aq = AccessTools.Method(AccessTools.TypeByName("MapVehiclesOcean.AquaticCreature"), "IsAquatic", new[] { typeof(Pawn) });
                if (aq != null) h.Patch(aq, null, new HarmonyMethod(typeof(Surfacing), "IsAquatic_Post"));
                MethodInfo stays = AccessTools.Method(AccessTools.TypeByName("RimWorldWaves.WavesApi"), "AddStaysInWater");
                if (stays != null) { Func<Pawn, bool> f = StaysInWater; stays.Invoke(null, new object[] { f }); }
                notes.Add("sea life surfacing: on" + (aq == null ? " (no raft mod: creatures may wander ashore)" : ""));
            }
            catch (Exception e) { Log.Error("[Open Seas] could not set up sea life surfacing: " + e); notes.Add("sea life surfacing: FAILED"); }
        }

        static bool Swimmer(Pawn p)
        {
            if (!IsUp(p)) return false;
            SeaLifeEntry e = SeaLife.EntryFor(p.kindDef);
            return e == null || !e.shore;
        }

        static void IsAquatic_Post(Pawn pawn, ref bool __result)
        {
            if (!__result && Swimmer(pawn)) __result = true;
        }

        static bool StaysInWater(Pawn p) { return Swimmer(p); }

        public static void Rebuild(Events ev)
        {
            foreach (Pawn p in ev.surfaced) if (p != null) up.Add(p.thingIDNumber);
        }

        public static void Tick(Events ev)
        {
            Map map = ev.map;
            int now = Find.TickManager.TicksGame;
            Maintain(ev, now);
            float rate = OpenSeasMod.Settings.surfacing;
            if (rate <= 0f || ev.surfaced.Count >= 14) return;
            if (Rand.MTBEventOccurs(0.5f / rate, 60000f, 250f)) Spawn(ev, SurfaceTier.Common);
            else if (Rand.MTBEventOccurs(5f / rate, 60000f, 250f)) Spawn(ev, SurfaceTier.Uncommon);
            else if (Rand.MTBEventOccurs(55f / rate, 60000f, 250f)) Spawn(ev, SurfaceTier.Legendary);
        }

        static void Maintain(Events ev, int now)
        {
            if (airHediffs == null) FindAirHediffs();
            Map map = ev.map;
            for (int i = ev.surfaced.Count - 1; i >= 0; i--)
            {
                Pawn p = ev.surfaced[i];
                if (p == null || p.Destroyed || p.Dead || !p.Spawned || p.Map != map) { Drop(ev, i); continue; }
                if (p.Faction != null) { Drop(ev, i); continue; }                 // tamed: stays for good
                // Breathing water up here is fine.
                if (p.health != null && Sea.IsSeaWater(p.Position, map))
                    foreach (HediffDef hd in airHediffs)
                    {
                        Hediff h = p.health.hediffSet.GetFirstHediffOfDef(hd);
                        if (h != null) p.health.RemoveHediff(h);
                    }
                if (now >= ev.surfacedUntil[i] && !p.Downed && !p.InMentalState || now >= ev.surfacedUntil[i] + 15000 && !p.Downed)
                {
                    Dive(p, map);
                    Drop(ev, i);
                    continue;
                }
                if (!Hunt(p, map)) Wander(p, map);
            }
        }

        static void Drop(Events ev, int i)
        {
            Pawn p = ev.surfaced[i];
            if (p != null) up.Remove(p.thingIDNumber);
            ev.surfaced.RemoveAt(i);
            ev.surfacedUntil.RemoveAt(i);
        }

        static void FindAirHediffs()
        {
            airHediffs = new List<HediffDef>();
            foreach (HediffGiverSetDef set in DefDatabase<HediffGiverSetDef>.AllDefsListForReading)
            {
                if (set.hediffGivers == null) continue;
                foreach (HediffGiver g in set.hediffGivers)
                    if (g != null && g.hediff != null && g.GetType().Name.Contains("AirExposure") && !airHediffs.Contains(g.hediff)) airHediffs.Add(g.hediff);
            }
            HediffDef drown = DefDatabase<HediffDef>.GetNamedSilentFail("AC_Drowning");
            if (drown != null) airHediffs.Add(drown);
            HediffDef dry = DefDatabase<HediffDef>.GetNamedSilentFail("DP_OutOfWater");
            if (dry != null) airHediffs.Add(dry);
        }

        // Idle creatures roam the open water (the sea maps keep idle animals out of deep water otherwise).
        static void Wander(Pawn p, Map map)
        {
            if (p.Downed || p.InMentalState || p.jobs == null) return;
            JobDef cur = p.CurJobDef;
            if (cur != null && cur != JobDefOf.Wait_Wander && cur != JobDefOf.GotoWander && cur != JobDefOf.Wait && cur != JobDefOf.Wait_MaintainPosture) return;
            if (cur == JobDefOf.GotoWander && p.pather != null && p.pather.Moving) return;
            if (!Rand.Chance(0.6f)) return;
            SeaLifeEntry e = SeaLife.EntryFor(p.kindDef);
            bool shore = e != null && e.shore;
            for (int tries = 0; tries < 12; tries++)
            {
                IntVec3 c = p.Position + IntVec3.FromVector3(new Vector3(Rand.Range(-14f, 14f), 0f, Rand.Range(-14f, 14f)));
                if (!c.InBounds(map) || c == p.Position) continue;
                if (!shore && !Sea.IsSeaWater(c, map)) continue;
                if (!map.pathing.For(p).pathGrid.Walkable(c)) continue;
                if (!p.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) continue;
                p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.GotoWander, c), JobCondition.InterruptForced);
                return;
            }
        }

        // A surfaced predator goes for anyone swimming close by (not people on boats or on shore).
        static bool Hunt(Pawn p, Map map)
        {
            if (!p.RaceProps.predator || p.Downed || p.InMentalState || p.jobs == null) return false;
            JobDef cur = p.CurJobDef;
            if (cur == JobDefOf.AttackMelee || cur == JobDefOf.PredatorHunt || cur == JobDefOf.Ingest) return cur != null;
            float range = Mathf.Clamp(4f + p.BodySize * 1.2f, 5f, 10f);
            Pawn best = null;
            float bestD = range * range;
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn t = pawns[i];
                if (t == p || t.Dead || !t.Spawned || t.Map != map || LeviathanSea.IsPart(t) || Mover.IsVehicle(t) || t.Flying || IsUp(t) || Mover.IsFish(t)) continue;   // (not those on a deck: the list holds them too)
                if (!Sea.IsSeaWater(t.Position, map) || !map.terrainGrid.TerrainAt(t.Position).IsWater) continue;
                float d = (t.Position - p.Position).LengthHorizontalSquared;
                if (d >= bestD) continue;
                if (t.RaceProps.Animal && t.BodySize > p.BodySize * 1.5f) continue;     // not picking fights with whales
                best = t; bestD = d;
            }
            if (best == null || !Rand.Chance(0.7f)) return false;
            Job job = JobMaker.MakeJob(JobDefOf.AttackMelee, best);
            job.killIncappedTarget = false;
            job.expiryInterval = 1500;
            job.checkOverrideOnExpire = true;
            p.jobs.StartJob(job, JobCondition.InterruptForced);
            if (best.Faction == Faction.OfPlayer && Find.CurrentMap == map)
                Messages.Message("The " + p.LabelNoCount + " is going for " + best.LabelShort + "!", new LookTargets(p, best), MessageTypeDefOf.ThreatSmall, false);
            return true;
        }

        static void Dive(Pawn p, Map map)
        {
            SeaLifeEntry e = SeaLife.EntryFor(p.kindDef);
            if (p.Position.ShouldSpawnMotesAt(map))
                FleckMaker.WaterSplash(p.DrawPos, map, Mathf.Clamp(p.BodySize * 1.2f, 1.5f, 7f), 4f);
            if (e != null && e.tier != SurfaceTier.Common && Find.CurrentMap == map)
                Messages.Message("The " + p.LabelNoCount + " sinks back into the depths.", new LookTargets(p.Position, map), MessageTypeDefOf.NeutralEvent, false);
            p.DeSpawn(DestroyMode.Vanish);
            if (!p.Destroyed) Find.WorldPawns.PassToWorld(p, PawnDiscardDecideMode.Discard);
        }

        static void Spawn(Events ev, SurfaceTier tier)
        {
            Map map = ev.map;
            float lat = Sea.Latitude(map), temp = map.mapTemperature.OutdoorTemp;
            bool hasLand = HasLand(map);
            var options = new List<SeaLifeEntry>();
            foreach (SeaLifeEntry e in SeaLife.Entries) if (e.tier == tier && e.Fits(map, lat, temp, hasLand)) options.Add(e);
            SeaLifeEntry pick;
            if (!options.TryRandomElementByWeight(x => x.weight, out pick)) return;
            IntVec3 cell;
            int minDist = pick.shore ? 2 : tier == SurfaceTier.Legendary ? 12 : 7;
            int maxDist = pick.shore ? 12 : 40;
            if (!CellFinder.TryFindRandomCellNear(Bands.SeaCenterCell(map), map, (int)Bands.SeaSize(map) / 2, c => Bands.InSea(map, c) &&
                Sea.IsSeaWater(c, map) && map.pathing.Normal.pathGrid.Walkable(c) && !c.Fogged(map)
                && SwellField.DistanceToLand(map, c) >= minDist && SwellField.DistanceToLand(map, c) <= maxDist, out cell)) return;
            int n = Rand.RangeInclusive(pick.groupMin, pick.groupMax);
            int stay = tier == SurfaceTier.Common ? Rand.RangeInclusive(6000, 20000)
                     : tier == SurfaceTier.Uncommon ? Rand.RangeInclusive(4000, 12000) : Rand.RangeInclusive(3000, 8000);
            Pawn first = null;
            for (int i = 0; i < n; i++)
            {
                IntVec3 c = cell;
                if (i > 0)
                    for (int t = 0; t < 10; t++)
                    {
                        IntVec3 cand = cell + GenRadial.RadialPattern[Rand.RangeInclusive(1, 20)];
                        if (cand.InBounds(map) && Sea.IsSeaWater(cand, map) && map.pathing.Normal.pathGrid.Walkable(cand)) { c = cand; break; }
                    }
                Pawn p;
                try { p = PawnGenerator.GeneratePawn(pick.kind, null); }
                catch (Exception e) { Log.Warning("[Open Seas] could not make a surfacing " + pick.kind.defName + ": " + e.Message); return; }
                up.Add(p.thingIDNumber);
                GenSpawn.Spawn(p, c, map);
                ev.surfaced.Add(p);
                ev.surfacedUntil.Add(Find.TickManager.TicksGame + stay + Rand.RangeInclusive(0, 1500));
                if (c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(p.DrawPos, map, Mathf.Clamp(p.BodySize * 1.2f, 1.5f, 7f), 4f);
                if (first == null) first = p;
            }
            if (first == null) return;
            if (tier == SurfaceTier.Uncommon)
            {
                // Predators (sharks, orcas...) sometimes come up already agitated.
                bool angry = first.RaceProps.predator && Rand.Chance(0.3f);
                if (angry)
                    foreach (Pawn p in ev.surfaced)
                        if (p.kindDef == pick.kind && p.Spawned && p.mindState != null && !p.InMentalState)
                            p.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter, null, true);
                string what = n > 1 ? Find.ActiveLanguageWorker.Pluralize(first.LabelNoCount, n) : "A " + first.LabelNoCount;
                if (angry)
                    Messages.Message(what + " surfaced nearby, agitated. Keep swimmers out of the water.", first, MessageTypeDefOf.ThreatSmall, true);
                else
                    Messages.Message(what + " surfaced nearby.", first, first.RaceProps.predator ? MessageTypeDefOf.CautionInput : MessageTypeDefOf.PositiveEvent, true);
            }
            else if (tier == SurfaceTier.Legendary)
            {
                bool angry = first.RaceProps.predator && Rand.Chance(0.3f);
                if (angry && first.mindState != null) first.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter, null, true);
                Find.LetterStack.ReceiveLetter("Something rises: " + first.LabelNoCount,
                    "Something enormous has come up from the deep: a " + first.LabelNoCount + ". " +
                    (angry ? "It is agitated and will attack anything it finds on or in the water."
                           : "It seems more curious than hungry, but keep swimmers and small boats clear.") +
                    "\n\nIt won't stay long before it sinks back to the depths.",
                    angry ? LetterDefOf.ThreatBig : LetterDefOf.NeutralEvent, first);
            }
        }

        static readonly Dictionary<int, bool> land = new Dictionary<int, bool>();
        static bool HasLand(Map map)
        {
            bool r;
            if (land.TryGetValue(map.uniqueID, out r)) return r;
            int n = 0;
            foreach (IntVec3 c in map.AllCells) if (!map.terrainGrid.TerrainAt(c).IsWater && ++n > 40) break;
            r = n > 40;
            land[map.uniqueID] = r;
            return r;
        }
    }
}
