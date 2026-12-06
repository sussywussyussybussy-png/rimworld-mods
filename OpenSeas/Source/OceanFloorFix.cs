// Fixes for the "Ocean Floor" mod's (we1tall.depths) three sea anomalies, which it only runs on its sea-floor level:
//  - The call of the deep: on the surface it walked the pawn to a random dry spot 18+ tiles away (a daze). Now it
//    walks them INTO the sea, and when they reach the spot they keep wading out, further and deeper, until the call
//    passes or someone stops them.
//  - Black water: 8 times bigger (it was a 7.5-tile patch that never mattered), lights go out across all of it, and
//    whoever is inside cannot see (sight capped) - not just a mood debuff.
//  - The drowned: never rose on the surface (it looks for a wreck's walls that only exist on the sea floor). Now they
//    rise at the shoreline, away from the colonists.
// All three now also happen on surface sea maps (and coasts), at Ocean Floor's own base rates, if its "anomalies"
// setting is on. Nothing here runs without Ocean Floor.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class OceanFloorFix
    {
        public const float BlackWaterScale = 8f;
        public static bool Active;
        static MethodInfo isUnderwater, tryCall, tryBlackWater, tryDrowned, inBlackWater, isNight;
        static FieldInfo settingsField, anomaliesField, callTarget, blackWaterCount;
        static Type callState;

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                Type sa = AccessTools.TypeByName("Depths.SeaAnomalies");
                if (sa == null) return;                                       // Ocean Floor is not loaded
                isUnderwater = AccessTools.Method(AccessTools.TypeByName("Depths.DepthsUtility"), "IsUnderwater", new[] { typeof(Map) });
                tryCall = AccessTools.Method(sa, "TryCall", new[] { typeof(Map), typeof(Pawn) });
                tryBlackWater = AccessTools.Method(sa, "TryBlackWater", new[] { typeof(Map) });
                tryDrowned = AccessTools.Method(sa, "TryDrowned", new[] { typeof(Map), typeof(int), typeof(bool) });
                inBlackWater = AccessTools.Method(sa, "InBlackWater", new[] { typeof(Map), typeof(IntVec3) });
                isNight = AccessTools.Method(sa, "IsNight", new[] { typeof(Map) });
                blackWaterCount = AccessTools.Field(sa, "BlackWaters");
                Type mod = AccessTools.TypeByName("Depths.DepthsMod");
                settingsField = mod == null ? null : AccessTools.Field(mod, "Settings");
                anomaliesField = AccessTools.Field(AccessTools.TypeByName("Depths.DepthsSettings"), "anomalies");
                callState = AccessTools.TypeByName("Depths.MentalState_CallOfTheDeep");
                callTarget = callState == null ? null : AccessTools.Field(callState, "target");

                var done = new List<string>();
                MethodInfo spot = AccessTools.Method(sa, "CallSpot", new[] { typeof(Pawn) });
                if (spot != null) { h.Patch(spot, null, new HarmonyMethod(typeof(OceanFloorFix), "CallSpot_Post")); done.Add("the call"); }
                MethodInfo give = AccessTools.Method(AccessTools.TypeByName("Depths.JobGiver_CallOfTheDeep"), "TryGiveJob");
                if (give != null) h.Patch(give, null, new HarmonyMethod(typeof(OceanFloorFix), "CallJob_Post"));
                Type bw = AccessTools.TypeByName("Depths.BlackWater");
                MethodInfo radius = bw == null ? null : AccessTools.PropertyGetter(bw, "Radius");
                if (radius != null) { h.Patch(radius, null, new HarmonyMethod(typeof(OceanFloorFix), "Radius_Post")); done.Add("black water x" + BlackWaterScale); }
                MethodInfo relight = bw == null ? null : AccessTools.Method(bw, "Relight", new[] { typeof(Map), typeof(IntVec3) });
                if (relight != null) h.Patch(relight, new HarmonyMethod(typeof(OceanFloorFix), "Relight_Pre"));
                MethodInfo wreck = AccessTools.Method(sa, "WreckSpot", new[] { typeof(Map) });
                if (wreck != null) { h.Patch(wreck, null, new HarmonyMethod(typeof(OceanFloorFix), "WreckSpot_Post")); done.Add("the drowned"); }
                Active = true;
                notes.Add("Ocean Floor anomalies fixed: " + string.Join(", ", done.ToArray()));
            }
            catch (Exception e) { Log.Error("[Open Seas] Ocean Floor fixes: " + e); notes.Add("Ocean Floor fixes: FAILED"); }
        }

        public static bool Underwater(Map map)
        {
            if (map == null || isUnderwater == null) return false;
            try { return (bool)isUnderwater.Invoke(null, new object[] { map }); } catch (Exception) { return false; }
        }

        public static bool AnomaliesOn()
        {
            try
            {
                object s = settingsField == null ? null : settingsField.GetValue(null);
                return s == null || anomaliesField == null || (bool)anomaliesField.GetValue(s);
            }
            catch (Exception) { return true; }
        }

        static bool Water(IntVec3 c, Map map) { return c.InBounds(map) && map.terrainGrid.TerrainAt(c) != null && map.terrainGrid.TerrainAt(c).IsWater; }

        // ------------------------------------------------------------------ the call of the deep
        // Somewhere out in the water, further from land than `minDepth`, that the pawn can reach. Sampled, not scanned.
        static IntVec3 OutToSea(Pawn pawn, IntVec3 from, int minDepth)
        {
            Map map = pawn.Map;
            var picks = new List<KeyValuePair<int, IntVec3>>();
            for (int i = 0; i < 90; i++)
            {
                IntVec3 c = from + new IntVec3(Rand.RangeInclusive(-40, 40), 0, Rand.RangeInclusive(-40, 40));
                if (!c.InBounds(map) || !Bands.InSea(map, c) || !Water(c, map) || !c.Walkable(map)) continue;
                if ((c - from).LengthHorizontalSquared < 36) continue;
                int d = SwellField.DistanceToLand(map, c);
                if (d <= minDepth) continue;
                picks.Add(new KeyValuePair<int, IntVec3>(d * 100 - (int)(c - from).LengthHorizontal, c));   // deeper first, then nearer
            }
            picks.Sort((a, b) => b.Key.CompareTo(a.Key));
            for (int i = 0; i < picks.Count && i < 6; i++)
                if (pawn.CanReach(picks[i].Value, PathEndMode.OnCell, Danger.Deadly)) return picks[i].Value;
            return IntVec3.Invalid;
        }

        static void CallSpot_Post(Pawn pawn, ref IntVec3 __result)
        {
            if (pawn == null || pawn.Map == null || Underwater(pawn.Map)) return;
            try
            {
                IntVec3 sea = OutToSea(pawn, pawn.Position, 0);
                if (sea.IsValid) __result = sea;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the call of the deep: " + e.Message, 81223070); }
        }

        // When the called pawn reaches its spot in the water it does not stop: it wades further out, slowly.
        static void CallJob_Post(Pawn pawn, ref Job __result)
        {
            if (__result == null || pawn == null || pawn.Map == null || __result.def != JobDefOf.Wait) return;
            if (Underwater(pawn.Map) || !Water(pawn.Position, pawn.Map)) return;
            try
            {
                int depth = SwellField.DistanceToLand(pawn.Map, pawn.Position);
                IntVec3 next = OutToSea(pawn, pawn.Position, depth + 1);
                if (!next.IsValid) return;
                if (callTarget != null && pawn.MentalState != null && callState.IsInstanceOfType(pawn.MentalState)) callTarget.SetValue(pawn.MentalState, next);
                Job j = JobMaker.MakeJob(JobDefOf.Goto, next);
                j.locomotionUrgency = LocomotionUrgency.Walk;
                __result = j;
                if (pawn.Position.ShouldSpawnMotesAt(pawn.Map) && Rand.Chance(0.5f)) MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, "...", new Color(0.45f, 0.62f, 0.95f), 3f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the call of the deep (wading): " + e.Message, 81223071); }
        }

        // ------------------------------------------------------------------ black water
        static void Radius_Post(ref float __result) { __result *= BlackWaterScale; }

        // Its own relight only covered 10.5 tiles around it; at eight times the size every light across it must follow.
        static readonly Dictionary<int, List<CompGlower>> glowers = new Dictionary<int, List<CompGlower>>();
        static readonly Dictionary<int, int> glowersTick = new Dictionary<int, int>();

        static bool Relight_Pre(Map map, IntVec3 centre)
        {
            if (map == null) return false;
            try
            {
                int now = Find.TickManager.TicksGame, at;
                List<CompGlower> list;
                if (!glowers.TryGetValue(map.uniqueID, out list) || !glowersTick.TryGetValue(map.uniqueID, out at) || now - at > 900)
                {
                    list = new List<CompGlower>();
                    foreach (Thing t in map.listerThings.AllThings)
                    {
                        ThingWithComps tw = t as ThingWithComps;
                        if (tw == null) continue;
                        CompGlower g = tw.GetComp<CompGlower>();
                        if (g != null) list.Add(g);
                    }
                    glowers[map.uniqueID] = list;
                    glowersTick[map.uniqueID] = now;
                }
                float r = 7.5f * BlackWaterScale + 6f;
                float r2 = r * r;
                foreach (CompGlower g in list)
                {
                    if (g.parent == null || !g.parent.Spawned || g.parent.Map != map) continue;
                    if ((g.parent.Position - centre).LengthHorizontalSquared > r2) continue;
                    g.UpdateLit(map);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] black water relight: " + e.Message, 81223072); }
            return false;
        }

        public static bool InBlackWater(Map map, IntVec3 c)
        {
            if (inBlackWater == null || blackWaterCount == null) return false;
            try
            {
                if ((int)blackWaterCount.GetValue(null) <= 0) return false;
                return (bool)inBlackWater.Invoke(null, new object[] { map, c });
            }
            catch (Exception) { return false; }
        }

        // ------------------------------------------------------------------ the drowned
        static void WreckSpot_Post(Map map, ref IntVec3 __result)
        {
            if (__result.IsValid || map == null || Underwater(map)) return;
            try
            {
                var colonists = map.mapPawns.FreeColonistsSpawned;
                IntVec3 found = IntVec3.Invalid;
                CellFinder.TryFindRandomCell(map, c =>
                {
                    if (!Bands.InSea(map, c) || !c.Standable(map) || c.Fogged(map) || Water(c, map)) return false;
                    bool wet = false;
                    for (int i = 0; i < 4 && !wet; i++) if (Water(c + GenAdj.CardinalDirections[i], map)) wet = true;
                    if (!wet) return false;
                    foreach (Pawn p in colonists) if (p.Position.InHorDistOf(c, 18f)) return false;
                    return true;
                }, out found);
                if (found.IsValid) __result = found;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned: " + e.Message, 81223073); }
        }

        // ------------------------------------------------------------------ on the surface
        public static void TryRun(MethodInfo m, params object[] args)
        {
            if (m == null) return;
            try { m.Invoke(null, args); } catch (Exception e) { Log.ErrorOnce("[Open Seas] Ocean Floor anomaly " + m.Name + ": " + (e.InnerException ?? e).Message, m.Name.GetHashCode()); }
        }

        public static void SurfaceTick(Map map)
        {
            if (!AnomaliesOn() || Underwater(map) || map.mapPawns.FreeColonistsSpawnedCount == 0) return;
            if (Find.TickManager.TicksGame - map.generationTick < 5 * 60000) return;
            if (Rand.MTBEventOccurs(30f, 60000f, 2000f)) { TryRun(tryCall, map, null); return; }
            if (Rand.MTBEventOccurs(36f, 60000f, 2000f)) { TryRun(tryBlackWater, map); return; }
            bool night = false;
            try { night = isNight != null && (bool)isNight.Invoke(null, new object[] { map }); } catch (Exception) { }
            if (night && Rand.MTBEventOccurs(12f, 60000f, 2000f)) TryRun(tryDrowned, map, -1, true);
        }

        public static void DebugCall(Map map) { TryRun(tryCall, map, null); }
        public static void DebugBlackWater(Map map) { TryRun(tryBlackWater, map); }
        public static void DebugDrowned(Map map) { TryRun(tryDrowned, map, -1, true); }
    }

    // Runs Ocean Floor's anomalies on surface sea maps and blinds whoever stands in black water.
    public class OceanFloorSurface : MapComponent
    {
        HediffDef blind;
        int seaCells = -1;

        public OceanFloorSurface(Map map) : base(map) { }

        public override void MapComponentTick()
        {
            if (!OceanFloorFix.Active) return;
            int t = Find.TickManager.TicksGame + map.uniqueID * 37;
            if (t % 60 == 0) Blind();
            if (t % 2000 != 0) return;
            if (seaCells < 0)
            {
                seaCells = 0;
                foreach (IntVec3 c in Bands.SeaRect(map)) if (Sea.IsSeaWater(c, map)) seaCells++;
            }
            if (!Sea.IsSeaMap(map) && seaCells < 150) return;
            OceanFloorFix.SurfaceTick(map);
        }

        void Blind()
        {
            if (blind == null) blind = DefDatabase<HediffDef>.GetNamedSilentFail("OS_BlackWaterBlind");
            if (blind == null) return;
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p.Dead || p.health == null || (!p.RaceProps.Humanlike && !p.RaceProps.Animal)) continue;
                if (!OceanFloorFix.InBlackWater(map, p.Position)) continue;
                Hediff h = p.health.hediffSet.GetFirstHediffOfDef(blind);
                if (h == null) { h = HediffMaker.MakeHediff(blind, p); p.health.AddHediff(h); }
                HediffComp_Disappears d = h.TryGetComp<HediffComp_Disappears>();
                if (d != null) d.ticksToDisappear = 150;
            }
        }
    }

    public static class OceanFloorDebug
    {
        [LudeonTK.DebugAction("Open Seas", "Ocean Floor: the call of the deep", false, false, false, false, false, 0, false, allowedGameStates = LudeonTK.AllowedGameStates.PlayingOnMap)]
        static void Call() { OceanFloorFix.DebugCall(Find.CurrentMap); }

        [LudeonTK.DebugAction("Open Seas", "Ocean Floor: black water", false, false, false, false, false, 0, false, allowedGameStates = LudeonTK.AllowedGameStates.PlayingOnMap)]
        static void Black() { OceanFloorFix.DebugBlackWater(Find.CurrentMap); }

        [LudeonTK.DebugAction("Open Seas", "Ocean Floor: the drowned", false, false, false, false, false, 0, false, allowedGameStates = LudeonTK.AllowedGameStates.PlayingOnMap)]
        static void Drowned() { OceanFloorFix.DebugDrowned(Find.CurrentMap); }
    }
}
