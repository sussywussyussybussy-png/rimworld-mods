// REAL THINGS IN THE PLACES (the user, 12 Dec): what a layer gives besides fish, laid with the layer. The layouts call
// these to put real items down (milk in the dairy, drink in the brewery's cellar, popcorn in the cinema) and to park
// Vanilla Vehicles Expanded's wrecks in the motor garage (a wreck can be restored into a working vehicle, or taken apart).
// What counts as a drink, a cheese or a snack is read from whatever mods are loaded, once. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitLoot
    {
        static List<ThingDef> alcohol, cheese, snack, wrecks;

        static bool Item(ThingDef d) { return d != null && d.category == ThingCategory.Item && !d.IsCorpse && d.ingestible != null && d.BaseMarketValue > 0f && !d.defName.StartsWith("OS_Pit") || (d != null && d.defName == "OS_PitPopcorn"); }

        public static List<ThingDef> Alcohol()
        {
            if (alcohol != null) return alcohol;
            alcohol = new List<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (!Item(d) || !d.IsDrug) continue;
                CompProperties_Drug drug = d.GetCompProperties<CompProperties_Drug>();
                if (drug != null && drug.chemical == ChemicalDefOf.Alcohol) alcohol.Add(d);
            }
            if (alcohol.Count == 0 && ThingDefOf.Beer != null) alcohol.Add(ThingDefOf.Beer);
            return alcohol;
        }

        static List<ThingDef> ByLabel(params string[] words)
        {
            List<ThingDef> l = new List<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (!Item(d) || d.IsDrug || d.label == null) continue;
                string s = d.label.ToLowerInvariant();
                foreach (string w in words) if (s.Contains(w)) { l.Add(d); break; }
            }
            return l;
        }

        public static List<ThingDef> Cheese()
        {
            if (cheese != null) return cheese;
            cheese = ByLabel("cheese");
            cheese.RemoveAll(d => d.label.ToLowerInvariant().Contains("cake") || d.label.ToLowerInvariant().Contains("pie") || d.label.ToLowerInvariant().Contains("meal"));
            return cheese;
        }

        public static List<ThingDef> Snack()
        {
            if (snack != null) return snack;
            snack = ByLabel("popcorn", "candy", "chocolate", "toffee", "fudge", "sweets", "lemonade", "soda", "cola", "ice cream", "lollipop");
            ThingDef pop = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitPopcorn");
            if (pop != null && !snack.Contains(pop)) { snack.Add(pop); snack.Add(pop); }       // the cinema's own, most often
            return snack;
        }

        // Vanilla Vehicles Expanded's wrecks (made by it from its vehicles), the size of a car or a van.
        public static List<ThingDef> Wrecks()
        {
            if (wrecks != null) return wrecks;
            wrecks = new List<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (d.comps == null || d.size.x > 5 || d.size.z > 7) continue;
                foreach (CompProperties c in d.comps)
                    if (c != null && c.GetType().Name == "CompProperties_VehicleWreck") { wrecks.Add(d); break; }
            }
            return wrecks;
        }

        public static ThingDef Resolve(string what)
        {
            List<ThingDef> l = what == "@alcohol" ? Alcohol() : what == "@cheese" ? Cheese() : what == "@snack" ? Snack() : null;
            if (l != null) return l.Count == 0 ? null : l.RandomElement();
            return DefDatabase<ThingDef>.GetNamedSilentFail(what);
        }

        public static string Label(string what)
        {
            if (what == "@alcohol") return Alcohol().Count == 0 ? null : "drink";
            if (what == "@cheese") return Cheese().Count == 0 ? null : "cheese";
            if (what == "@snack") return Snack().Count == 0 ? null : "snacks";
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(what);
            return d == null ? null : d.label;
        }

        // A stack of a thing (or one of a kind, "@alcohol" and so on) put down at c on the layer, if there is room.
        public static bool Items(PitPlan p, string what, int min, int max, IntVec3 c)
        {
            try
            {
                ThingDef d = Resolve(what);
                if (d == null || !c.InBounds(p.map) || p.Middle(c) || c.GetEdifice(p.map) != null || c.GetFirstItem(p.map) != null) return false;
                Thing t = ThingMaker.MakeThing(d, d.MadeFromStuff ? GenStuff.DefaultStuffFor(d) : null);
                t.stackCount = Mathf.Clamp(Rand.RangeInclusive(min, max), 1, d.stackLimit);
                GenSpawn.Spawn(t, c, p.map);
                return true;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] laying things in a cesspit place: " + e.Message, 0x5A17A6F); return false; }
        }

        // One of Vanilla Vehicles Expanded's wrecks, its middle at c, if it fits on open ground; false if not (or none).
        public static bool Wreck(PitPlan p, IntVec3 c, Rot4 rot)
        {
            try
            {
                List<ThingDef> l = Wrecks();
                if (l.Count == 0) return false;
                ThingDef d = l.RandomElement();
                foreach (IntVec3 q in GenAdj.OccupiedRect(c, rot, d.size))
                    if (!q.InBounds(p.map) || p.Middle(q) || q.GetEdifice(p.map) != null || !q.Standable(p.map)) return false;
                Thing t = ThingMaker.MakeThing(d, d.MadeFromStuff ? GenStuff.DefaultStuffFor(d) : null);
                GenSpawn.Spawn(t, c, p.map, rot);
                return true;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a vehicle wreck in the motor garage: " + e.Message, 0x5A17A70); return false; }
        }
    }
}
