// HOUSE LABEL (CompHouseLabel on bottled soy, aged soy, two-year soy and sake; HouseLabel.Attach, Mark, Carry).
// A bottle made on a map where a sushi bar has a name carries that name on its label: "Salt Heron soy sauce".
// If more than one bar has a name, it is the one with the best reputation. The label also keeps how well the
// house was thought of when the bottle was filled, in steps of twenty points of reputation, and the bottle
// is worth a tenth more for every step (a bar at 60 sells its soy three tenths dearer). Bottles of different
// houses or steps do not stack. Soy that ages in the cask keeps the label it went in with (SoyCask.cs).
// The component is added to the four things in code when the game has loaded, not in the XML.
//
// CASK LABEL (CompHouseLabel.cask; Building_SoyCask.caskName, Stamp, the "Name the cask" button and
// Dialog_NameCask in SoyCask.cs; quoted in the bar's Finished). A soy cask can be given a name. Soy that
// turns to aged soy in a named cask has the cask's name and the year on its label after its own:
// "Salt Heron aged soy (Old Cedar, 5503)". Two-year soy keeps the label its aged soy had. Bottles from
// different casks or years do not stack. When the critic or a magnate is poured the two-year soy at a bar, the
// review quotes the label ("from the cask Old Cedar, 5503"). Naming changes nothing already bottled.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class CompProperties_HouseLabel : CompProperties
    {
        public CompProperties_HouseLabel() { compClass = typeof(CompHouseLabel); }
    }

    public class CompHouseLabel : ThingComp
    {
        public string house;        // the bar's name; null for an unlabelled bottle
        public int steps;           // twenties of reputation when it was filled
        public string cask;         // CASK LABEL: the cask's name and the year, or null

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref house, "osHouse");
            Scribe_Values.Look(ref steps, "osHouseSteps");
            Scribe_Values.Look(ref cask, "osCask");
        }

        public override string TransformLabel(string label)
        {
            string named = house.NullOrEmpty() ? label : house + " " + label;
            return cask.NullOrEmpty() ? named : named + " (" + cask + ")";
        }

        public override bool AllowStackWith(Thing other)
        {
            CompHouseLabel o = other == null ? null : other.TryGetComp<CompHouseLabel>();
            return o != null && o.house == house && o.steps == steps && (o.cask ?? "") == (cask ?? "");
        }

        public override void PostSplitOff(Thing piece)
        {
            base.PostSplitOff(piece);
            CompHouseLabel o = piece == null ? null : piece.TryGetComp<CompHouseLabel>();
            if (o != null) { o.house = house; o.steps = steps; o.cask = cask; }
        }

        public override float GetStatFactor(StatDef stat)
        {
            if (stat == StatDefOf.MarketValue && !house.NullOrEmpty()) return 1f + 0.1f * steps;
            return 1f;
        }

        public override string CompInspectStringExtra()
        {
            if (house.NullOrEmpty()) return cask.NullOrEmpty() ? null : "From the cask " + cask + ".";
            if (!cask.NullOrEmpty()) return "Bottled under the name of " + house + (steps > 0 ? ": worth " + (steps * 10) + "% more for the house's name." : ".") + "\nFrom the cask " + cask + ".";
            return "Bottled under the name of " + house + (steps > 0 ? ": worth " + (steps * 10) + "% more for the house's name." : ".");
        }
    }

    public static class HouseLabel
    {
        static readonly string[] bottled = { Building_SoyCask.SoyName, Building_SoyCask.AgedName, Building_SoyCask.VintageName, "OS_Sake" };

        public static int Attach()
        {
            int n = 0;
            for (int i = 0; i < bottled.Length; i++)
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(bottled[i]);
                if (d == null) continue;
                if (d.comps == null) d.comps = new List<CompProperties>();
                bool has = false;
                for (int k = 0; k < d.comps.Count; k++) if (d.comps[k] is CompProperties_HouseLabel) has = true;
                if (!has) { d.comps.Add(new CompProperties_HouseLabel()); n++; }
            }
            return n;
        }

        // A thing just made on this map takes the label of the map's best named bar.
        public static void Mark(Thing made, Map map)
        {
            CompHouseLabel c = made == null ? null : made.TryGetComp<CompHouseLabel>();
            if (c == null || map == null) return;
            Building_SushiBar best = null;
            foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                if (bar != null && bar.Spawned && !bar.barName.NullOrEmpty() && (best == null || bar.reputation > best.reputation)) best = bar;
            if (best == null) return;
            c.house = best.barName;
            c.steps = Mathf.Clamp(Mathf.FloorToInt(best.reputation / 20f), 0, 5);
        }

        // What a thing becomes keeps the label it had.
        public static void Carry(Thing from, Thing to)
        {
            CompHouseLabel a = from == null ? null : from.TryGetComp<CompHouseLabel>();
            CompHouseLabel b = to == null ? null : to.TryGetComp<CompHouseLabel>();
            if (a != null && b != null) { b.house = a.house; b.steps = a.steps; b.cask = a.cask; }
        }
    }
}
