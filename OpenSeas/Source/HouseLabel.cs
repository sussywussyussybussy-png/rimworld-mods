// HOUSE LABEL (CompHouseLabel on bottled soy, aged soy, two-year soy and sake; HouseLabel.Attach, Mark, Carry).
// A bottle made on a map where a sushi bar has a name carries that name on its label: "Salt Heron soy sauce".
// If more than one bar has a name, it is the one with the best reputation. The label also keeps how well the
// house was thought of when the bottle was filled, in steps of twenty points of reputation, and the bottle
// is worth a tenth more for every step (a bar at 60 sells its soy three tenths dearer). Bottles of different
// houses or steps do not stack. Soy that ages in the cask keeps the label it went in with (SoyCask.cs).
// The component is added to the four things in code when the game has loaded, not in the XML.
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

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref house, "osHouse");
            Scribe_Values.Look(ref steps, "osHouseSteps");
        }

        public override string TransformLabel(string label)
        {
            return house.NullOrEmpty() ? label : house + " " + label;
        }

        public override bool AllowStackWith(Thing other)
        {
            CompHouseLabel o = other == null ? null : other.TryGetComp<CompHouseLabel>();
            return o != null && o.house == house && o.steps == steps;
        }

        public override void PostSplitOff(Thing piece)
        {
            base.PostSplitOff(piece);
            CompHouseLabel o = piece == null ? null : piece.TryGetComp<CompHouseLabel>();
            if (o != null) { o.house = house; o.steps = steps; }
        }

        public override float GetStatFactor(StatDef stat)
        {
            if (stat == StatDefOf.MarketValue && !house.NullOrEmpty()) return 1f + 0.1f * steps;
            return 1f;
        }

        public override string CompInspectStringExtra()
        {
            if (house.NullOrEmpty()) return null;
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
            if (a != null && b != null) { b.house = a.house; b.steps = a.steps; }
        }
    }
}
