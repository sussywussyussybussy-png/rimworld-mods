// STARTUP CHECK (StartupCheck, run once when the game has loaded its defs). One line in the log saying what the
// cooking side of the mod found: how many kinds of fish, how many dishes (things named OS_Dish_...), how many
// recipes that make a dish, how many kinds of sushi bar, and how many of the kept things the cellar book
// lists. If any of the first four is nothing, the line is a warning, not a message, and says which: a count
// of nothing means a def file did not load or a name changed, and is better seen at once than found out at
// the stove. It changes nothing in the game.
//
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    [StaticConstructorOnStartup]
    public static class StartupCheck
    {
        static StartupCheck()
        {
            try { Run(); }
            catch (Exception e) { Log.Error("[Open Seas] the startup check itself failed: " + e); }
        }

        static void Run()
        {
            int fish = 0, dishes = 0, recipes = 0, bars = 0;
            try { fish = FishTiers.AllFish == null ? 0 : FishTiers.AllFish.Count; }
            catch (Exception e) { Log.Error("[Open Seas] startup check: the fish could not be listed: " + e); }
            List<ThingDef> things = DefDatabase<ThingDef>.AllDefsListForReading;
            for (int i = 0; i < things.Count; i++)
            {
                ThingDef d = things[i];
                if (d == null || d.defName == null) continue;
                if (d.defName.StartsWith("OS_Dish_")) dishes++;
                if (d.thingClass != null && typeof(Building_SushiBar).IsAssignableFrom(d.thingClass)) bars++;
            }
            List<RecipeDef> all = DefDatabase<RecipeDef>.AllDefsListForReading;
            for (int i = 0; i < all.Count; i++)
            {
                RecipeDef r = all[i];
                if (r == null || r.products == null) continue;
                for (int k = 0; k < r.products.Count; k++)
                    if (r.products[k] != null && r.products[k].thingDef != null && r.products[k].thingDef.defName != null && r.products[k].thingDef.defName.StartsWith("OS_Dish_")) { recipes++; break; }
            }
            string line = "[Open Seas] cooking, startup check: " + fish + " kinds of fish, " + dishes + " dishes, " + recipes + " dish recipes, " + bars + " kinds of sushi bar.";
            string missing = "";
            if (fish == 0) missing += " fish";
            if (dishes == 0) missing += " dishes";
            if (recipes == 0) missing += " recipes";
            if (bars == 0) missing += " bars";
            if (missing.Length > 0) Log.Warning(line + " NOTHING FOUND for:" + missing + ". A def file did not load, or a name has changed.");
            else Log.Message(line);
        }
    }
}
