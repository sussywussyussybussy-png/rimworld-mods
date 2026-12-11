// TANK CAPACITY (CompTankCount on OS_FishTank and OS_ShowTank; TankCount.Of, TankCount.By; a line on the bar's
// menu). A tank says how much is in it: how many of its places are taken (a place is one stack; a tank has
// three to a cell) and how many fish that is. The bar's menu has a line for the tanks within reach of the bar,
// all counted together, and it turns to a warning when they are empty (nothing to point at, and nothing
// alive for the cook) or full (the next catch has nowhere to go and will lie out).
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class TankCount
    {
        // The places taken in this tank, the places it has, and the fish in it.
        public static void Of(Thing tank, out int taken, out int places, out int fish)
        {
            taken = 0; places = 0; fish = 0;
            if (tank == null || !tank.Spawned) return;
            int perCell = tank.def.building != null ? Mathf.Max(1, tank.def.building.maxItemsInCell) : 1;
            foreach (IntVec3 c in tank.OccupiedRect())
            {
                places += perCell;
                List<Thing> here = c.GetThingList(tank.Map);
                for (int k = 0; k < here.Count; k++)
                {
                    Thing t = here[k];
                    if (t == null || t.def.category != ThingCategory.Item) continue;
                    taken++;
                    if (FishTiers.Of(BarProgress.AsFish(t.def)) >= 0) fish += t.stackCount;
                }
            }
        }

        // The same for every tank within reach of this bar. False if there is none.
        public static bool By(Building_SushiBar bar, out int taken, out int places, out int fish)
        {
            taken = 0; places = 0; fish = 0;
            if (bar == null || !bar.Spawned) return false;
            bool any = false;
            List<ThingDef> tds = BarProgress.TankDefs();
            for (int d = 0; d < tds.Count; d++)
            {
                List<Thing> tanks = bar.Map.listerThings.ThingsOfDef(tds[d]);
                for (int i = 0; i < tanks.Count; i++)
                {
                    Thing tank = tanks[i];
                    if (tank == null || !tank.Spawned || !tank.Position.InHorDistOf(bar.Position, BarProgress.DecorRadius)) continue;
                    int a, b, c;
                    Of(tank, out a, out b, out c);
                    taken += a; places += b; fish += c;
                    any = true;
                }
            }
            return any;
        }
    }

    public class CompTankCount : ThingComp
    {
        public override string CompInspectStringExtra()
        {
            try
            {
                int taken, places, fish;
                TankCount.Of(parent, out taken, out places, out fish);
                if (places <= 0) return null;
                return "Holds " + fish + " fish in " + taken + " of " + places + " places" + (taken >= places ? " (full)." : taken == 0 ? " (empty)." : ".");
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] tank capacity: " + e, 81223656); return null; }
        }
    }
}

namespace OpenSeas
{
    // CHALKED SPECIALS (CompMenuStand on OS_MenuStand; the pick is in Building_SushiBar.Serve). The menu stand
    // has the day's specials chalked on it: selected, it gives the fish of the day and, for each bar it stands
    // by, that bar's dish of the house, each with whether there is a plate of it in the bar's stock.
    public class CompMenuStand : ThingComp
    {
        public override string CompInspectStringExtra()
        {
            try
            {
                if (parent == null || !parent.Spawned) return null;
                var lines = new List<string>();
                ThingDef day = BarProgress.FishOfDay;
                foreach (Building_SushiBar bar in parent.Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                {
                    if (bar == null || !bar.Spawned || !bar.Position.InHorDistOf(parent.Position, BarProgress.DecorRadius)) continue;
                    if (day != null) lines.Add("Chalked for " + bar.Label + ": the " + day.label + ", fish of the day (" + (bar.DishOf(day) != null ? "a plate is ready" : "none ready") + ")");
                    if (bar.house != null)
                    {
                        bool have = false;
                        List<Thing> stock = bar.Stock();
                        for (int i = 0; i < stock.Count && !have; i++) have = stock[i].def == bar.house;
                        lines.Add((day != null ? "and " : "Chalked for " + bar.Label + ": ") + bar.house.label + ", the dish of the house (" + (have ? "a plate is ready" : "none ready") + ")");
                    }
                }
                if (lines.Count == 0) return day != null ? "Chalked: the " + day.label + ", fish of the day. No bar is near enough to read it from." : null;
                return string.Join("\n", lines.ToArray());
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] chalked specials: " + e, 81223672); return null; }
        }
    }
}
