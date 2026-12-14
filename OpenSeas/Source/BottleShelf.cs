// THE BOTTLE SHELF (OS_BottleShelf). A small shelf to stand behind the bar. It shows the bottles of sake the bar's
// regulars have had kept for them (BarWorld.bottleKeepers, with the kept bottle in SushiBar.cs): one bottle is
// drawn on it for each keeper, up to six, three to a shelf (BarMap.DrawShelves draws them over the building). Each
// bottle on it is worth two points of beauty to the shelf (StatPart_FameScroll counts them with the scroll's
// names). And a bar with a shelf of three bottles or more within six cells looks like a place with a following:
// its seats fill a tenth faster (BarProgress.ShelfBottlesNear, in the bar's draw of diners). The shelf itself holds
// nothing: the bottles are the regulars', and go when a regular finishes theirs or stops being one.
//
// NAME TAGS ON THE BOTTLES (BarWorld.bottleLeft; Regulars.PourFromBottle, BottleLeft). A kept bottle holds eight
// pours, counted down as its keeper drinks (it used to be one chance in eight of being the last). The shelf's
// inspect pane names each bottle's keeper and the pours left in it, and a bottle with two pours or fewer left
// is drawn leaning. A bottle kept before the pours were counted is taken to be half full.
//
// THE HOUSE BOTTLE ON THE SHELF (HouseBar; BarMap.DrawHouseBottle). While a bar within six cells has a bottle set
// aside as the house's own (SushiBar.cs, houseCups), that bottle stands at the front of the shelf: bigger than the
// regulars', clear glass, a paper seal over the stopper tied with red cord, and the sake in it drawn to the level of
// the cups left, falling a tenth with each cup poured. When the last cup goes it is gone from the shelf.
// C# 5.
using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Building_BottleShelf : Building
    {
        public const int Most = 6;          // bottles shown
        public const int Following = 3;     // bottles that make a following
        public const string DefName = "OS_BottleShelf";

        public static int Shown() { return Mathf.Min(Most, Regulars.Bottles()); }

        // The bar in reach of this shelf whose own bottle stands on it, if any (the first found).
        public static Building_SushiBar HouseBar(Thing shelf)
        {
            if (shelf == null || shelf.Map == null) return null;
            foreach (Building_SushiBar bar in shelf.Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                if (bar != null && bar.Spawned && bar.houseCups > 0 && bar.Position.InHorDistOf(shelf.Position, BarProgress.DecorRadius))
                    return bar;
            return null;
        }

        public override string GetInspectString()
        {
            var sb = new StringBuilder();
            string b = base.GetInspectString();
            if (!b.NullOrEmpty()) sb.AppendLine(b);
            try
            {
                BarWorld w = BarWorld.Get;
                int n = Regulars.Bottles();
                if (n == 0) sb.AppendLine("No bottles kept yet. A regular who drinks sake at the bar may have one kept.");
                else
                {
                    var names = new StringBuilder();
                    for (int i = 0; i < w.bottleKeepers.Count && i < Most; i++)
                    {
                        if (w.bottleKeepers[i] == null) continue;
                        if (names.Length > 0) names.Append(", ");
                        int left = Regulars.BottleLeft(i);
                        names.Append(w.bottleKeepers[i].LabelShort + " (" + left + (left == 1 ? " pour" : " pours") + " left" + (Regulars.Dusty(i) ? ", dusty" : "") + ")");      // DUSTY BOTTLE
                    }
                    sb.AppendLine("Bottles kept: " + n + (n > Most ? " (" + Most + " shown)" : "") + " (beauty +" + (2 * Mathf.Min(Most, n)) + ")");
                    if (names.Length > 0) sb.AppendLine("For: " + names);
                }
                sb.AppendLine(n >= Following ? "A bar within " + BarProgress.DecorRadius.ToString("0") + " cells fills its seats a tenth faster." : "With " + Following + " bottles, a bar within " + BarProgress.DecorRadius.ToString("0") + " cells fills its seats a tenth faster.");
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading the bottle shelf: " + e, 81223473); }
            try
            {
                // THE HOUSE BOTTLE (SushiBar.cs): the bars in reach that keep one
                foreach (Building_SushiBar bar in Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                    if (bar != null && bar.Spawned && bar.houseCups > 0 && bar.Position.InHorDistOf(Position, BarProgress.DecorRadius))
                        sb.AppendLine("The house's own " + (bar.houseAged ? "aged " : "") + "bottle of " + bar.Label + ": " + bar.houseCups + (bar.houseCups == 1 ? " cup" : " cups") + " left.");
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the house bottle on the shelf: " + e, 81223597); }
            return sb.ToString().TrimEndNewlines();
        }
    }
}
