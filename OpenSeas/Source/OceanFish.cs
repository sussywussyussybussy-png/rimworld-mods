// THE OPEN OCEAN'S CATCH: the game's Ocean biome (a map out at sea, Map Vehicles - Ocean Expansion) lists no fish of its own;
// Patches/OceanFishing.xml gives it a few. At startup this fills it out with the whole sea's catch, from the game and
// every mod: every sea fish any biome lists, common or uncommon as its own biomes have it (common wins), at the highest
// chance any of them gives it; then every other fish item (FishKinds.IsFishItem) as an uncommon catch, the cheaper ones
// more often. Left out: fish the biomes list only for fresh water, the cesspit's fish, and the toxfish (the game brings
// that one in with pollution).
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    [StaticConstructorOnStartup]
    public static class OceanFish
    {
        static OceanFish()
        {
            try { Fill(); }
            catch (Exception e) { Log.Warning("[Open Seas] filling the ocean's fish: " + e.Message); }
        }

        static void Fill()
        {
            BiomeDef ocean = DefDatabase<BiomeDef>.GetNamedSilentFail("Ocean");
            if (ocean == null) return;
            if (ocean.fishTypes == null) ocean.fishTypes = new BiomeFishTypes();
            if (ocean.fishTypes.saltwater_Common == null) ocean.fishTypes.saltwater_Common = new List<FishChance>();
            if (ocean.fishTypes.saltwater_Uncommon == null) ocean.fishTypes.saltwater_Uncommon = new List<FishChance>();

            var common = new Dictionary<ThingDef, float>();
            var uncommon = new Dictionary<ThingDef, float>();
            var fresh = new Dictionary<ThingDef, float>();
            foreach (BiomeDef b in DefDatabase<BiomeDef>.AllDefsListForReading)
            {
                if (b == null || b.fishTypes == null) continue;
                Take(b.fishTypes.saltwater_Common, common);
                Take(b.fishTypes.saltwater_Uncommon, uncommon);
                Take(b.fishTypes.freshwater_Common, fresh);
                Take(b.fishTypes.freshwater_Uncommon, fresh);
            }
            foreach (ThingDef d in common.Keys) uncommon.Remove(d);

            // every other fish in the game: an uncommon catch, weighted from 1 (cheapest) down to 0.25 (dearest)
            var rest = new List<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (!FishKinds.IsFishItem(d) || d.defName == "Fish_Toxfish" || CesspitFish.IsPitFish(d)) continue;
                if (common.ContainsKey(d) || uncommon.ContainsKey(d) || fresh.ContainsKey(d)) continue;
                rest.Add(d);
            }
            rest.Sort(delegate(ThingDef a, ThingDef b) { return a.BaseMarketValue.CompareTo(b.BaseMarketValue); });
            for (int i = 0; i < rest.Count; i++)
                uncommon[rest[i]] = rest.Count <= 1 ? 1f : 1f - 0.75f * i / (rest.Count - 1);

            int added = Put(ocean.fishTypes.saltwater_Common, common) + Put(ocean.fishTypes.saltwater_Uncommon, uncommon);
            if (ocean.fishTypes.rareCatchesSetMaker == null)
                ocean.fishTypes.rareCatchesSetMaker = DefDatabase<ThingSetMakerDef>.GetNamedSilentFail("RareFishingCatches_Temperate");
            if (Prefs.DevMode)
                Log.Message("[Open Seas] the open ocean holds " + ocean.fishTypes.saltwater_Common.Count + " common and "
                    + ocean.fishTypes.saltwater_Uncommon.Count + " uncommon sea fish (" + added + " added at startup).");
        }

        static void Take(List<FishChance> from, Dictionary<ThingDef, float> into)
        {
            if (from == null) return;
            foreach (FishChance f in from)
            {
                if (f == null || f.fishDef == null || f.fishDef.defName == "Fish_Toxfish" || CesspitFish.IsPitFish(f.fishDef)) continue;
                float had;
                if (!into.TryGetValue(f.fishDef, out had) || f.chance > had) into[f.fishDef] = f.chance;
            }
        }

        static int Put(List<FishChance> list, Dictionary<ThingDef, float> fish)
        {
            int n = 0;
            foreach (KeyValuePair<ThingDef, float> kv in fish)
            {
                bool there = false;
                for (int i = 0; i < list.Count; i++) if (list[i] != null && list[i].fishDef == kv.Key) { there = true; break; }
                if (there) continue;
                list.Add(new FishChance { fishDef = kv.Key, chance = kv.Value > 0f ? kv.Value : 1f });
                n++;
            }
            return n;
        }
    }
}
