// Seafaring Fix - Ocean Floor's lighthouse: beams by day, and a round tower in a square footprint.
// Beams: they were drawn only as dusk came on (their strength is the darkness, 0 at noon). While it has power they now
// always turn: at least at 40% strength by day, fully by night. (Their look and size: Patches/Lighthouse.xml.)
// Footprint: the tower is round but a building takes its whole square (30x30), so its four corners were invisible walls.
// A cell of that square outside the round tower no longer counts the lighthouse: it can be walked (stepped into, not
// just pathed through), stood on and seen across. Inside the circle the tower stays solid.
// C# 5; built into SeafaringFix.DeckWeapons.dll (see build.sh).
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SeafaringFix.DeckWeapons
{
    public static class LighthouseBeams
    {
        const float DayStrength = 0.4f;
        const string DefName = "DP_Lighthouse";
        static FieldInfo pathMapF;

        public static void Patch(Harmony h, List<string> notes)
        {
            Type comp = AccessTools.TypeByName("Depths.CompLighthouse");
            MethodInfo dark = comp == null ? null : AccessTools.PropertyGetter(comp, "Darkness");
            if (dark == null) return;
            h.Patch(dark, null, new HarmonyMethod(typeof(LighthouseBeams), "Darkness_Post"));
            notes.Add("lighthouse beams turn by day too");

            var done = new List<string>();
            pathMapF = AccessTools.Field(typeof(PathGrid), "map");
            MethodInfo cost = AccessTools.Method(typeof(PathGrid), "CalculatedCostAt");
            if (cost != null && pathMapF != null && cost.GetParameters().Length >= 1 && cost.GetParameters()[0].ParameterType == typeof(IntVec3))
            { h.Patch(cost, null, new HarmonyMethod(typeof(LighthouseBeams), "Cost_Post")); done.Add("walked"); }
            MethodInfo stand = AccessTools.Method(typeof(GenGrid), "Standable", new[] { typeof(IntVec3), typeof(Map) });
            if (stand != null) { h.Patch(stand, null, new HarmonyMethod(typeof(LighthouseBeams), "Open_Post")); done.Add("stood on"); }
            int seen = 0;
            foreach (string n in new[] { "CanBeSeenOver", "CanBeSeenOverFast" })
            {
                MethodInfo m = AccessTools.Method(typeof(GenGrid), n, new[] { typeof(IntVec3), typeof(Map) });
                if (m != null) { h.Patch(m, null, new HarmonyMethod(typeof(LighthouseBeams), "Open_Post")); seen++; }
            }
            if (seen > 0) done.Add("seen across");
            // Stepped into: before each step the walker asks the building on the next cell whether it blocks it, and the
            // lighthouse said yes for its corners too - paths went through them, the step was refused, the walker was
            // put back and the same path found again, over and over (stuck in place, lagging). It no longer blocks a
            // step into a corner cell outside the tower. (Patched on the lighthouse's own class's method: it is virtual.)
            ThingDef lh = DefDatabase<ThingDef>.GetNamedSilentFail(DefName);
            Type lhClass = lh == null || lh.thingClass == null ? typeof(Building) : lh.thingClass;
            // (Harmony takes only the method as its declaring class has it: Thing's, unless the class overrides it.)
            try
            {
                MethodInfo blocks = AccessTools.Method(lhClass, "BlocksPawn", new[] { typeof(Pawn) });
                if (blocks != null && blocks.DeclaringType != null && blocks.DeclaringType != lhClass)
                    blocks = AccessTools.DeclaredMethod(blocks.DeclaringType, "BlocksPawn", new[] { typeof(Pawn) });
                if (blocks != null) { h.Patch(blocks, null, new HarmonyMethod(typeof(LighthouseBeams), "Blocks_Post")); done.Add("stepped into (" + blocks.DeclaringType.Name + ".BlocksPawn)"); }
                else done.Add("NOT stepped into (no BlocksPawn)");
            }
            catch (Exception e) { done.Add("NOT stepped into (" + e.Message + ")"); }
            notes.Add("lighthouse corners outside the tower " + string.Join(", ", done.ToArray()));
        }

        static void Darkness_Post(ref float __result)
        {
            if (__result < DayStrength) __result = DayStrength;
        }

        // The lighthouse standing on this cell, if the cell is in its square but outside the round tower.
        static bool OutsideTower(IntVec3 c, Map map)
        {
            if (map == null || !c.InBounds(map)) return false;
            Building e = map.edificeGrid[c];
            if (e == null || e.def == null || e.def.defName != DefName) return false;
            CellRect rr = e.OccupiedRect();
            Vector3 center = new Vector3(rr.minX + rr.Width / 2f, 0f, rr.minZ + rr.Height / 2f);
            float r = Math.Min(e.def.size.x, e.def.size.z) / 2f - 0.35f;
            float dx = c.x + 0.5f - center.x, dz = c.z + 0.5f - center.z;
            return dx * dx + dz * dz > r * r;
        }

        static void Cost_Post(PathGrid __instance, IntVec3 __0, ref int __result)
        {
            if (__result < 10000) return;
            try
            {
                Map map = pathMapF.GetValue(__instance) as Map;
                if (!OutsideTower(__0, map)) return;
                List<Thing> things = map.thingGrid.ThingsListAt(__0);
                for (int i = 0; i < things.Count; i++)
                {
                    Thing t = things[i];
                    if (t.def.defName == DefName) continue;
                    if (t.def.passability == Traversability.Impassable) return;   // something else blocks it
                }
                TerrainDef ter = __0.GetTerrain(map);
                if (ter == null || ter.passability == Traversability.Impassable) return;
                __result = ter.pathCost;
            }
            catch { }
        }

        // The cell asked about is the walker's next step (Pawn_PathFollower.BuildingBlockingNextPathCell).
        static void Blocks_Post(Thing __instance, Pawn __0, ref bool __result)
        {
            if (!__result || __0 == null || __instance == null || __instance.def == null || __instance.def.defName != DefName) return;
            try
            {
                Pawn_PathFollower pather = __0.pather;
                if (pather == null || !pather.Moving) return;
                IntVec3 next = pather.nextCell;
                Map map = __instance.Map;
                if (map == null || __0.Map != map || !OutsideTower(next, map)) return;
                if (!map.pathing.For(__0).pathGrid.Walkable(next)) return;          // something else there blocks it
                __result = false;
            }
            catch { }
        }

        static void Open_Post(IntVec3 __0, Map __1, ref bool __result)
        {
            if (__result) return;
            try
            {
                if (!OutsideTower(__0, __1)) return;
                List<Thing> things = __1.thingGrid.ThingsListAt(__0);
                for (int i = 0; i < things.Count; i++)
                {
                    Thing t = things[i];
                    if (t.def.defName == DefName) continue;
                    if (t.def.passability != Traversability.Standable) return;
                }
                TerrainDef ter = __0.GetTerrain(__1);
                if (ter == null || ter.passability == Traversability.Impassable) return;
                __result = true;
            }
            catch { }
        }
    }
}
