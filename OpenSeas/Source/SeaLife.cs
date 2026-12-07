// Which sea creatures can come up to the surface, how often, and where in the world.
// Read from each mod's own data, so new creatures fit in without a list:
//  - Ocean Overhaul (and add-ons): CompProperties_AC_SwimHeight's resting depth. Near the surface (High) = common,
//    mid-water = uncommon, deep or a bottom walker = never. Strange Seas creatures never come up (only its
//    colossal squid, as a legendary).
//  - Ocean Floor: Depths.SeaLifeExtension's shelf vs abyss weights and warm/cold flags. Mostly-abyss species never.
//  - Map Vehicles - Ocean Expansion: MapVehiclesOcean.AquaticCreature.
// On top of that, a hand-picked few: air-breathing whales and big sharks are uncommon visitors; krakens, the
// megalodon, the leviathan, the sea serpent, the old grey and the colossal squid are legendary (very rare, brief);
// seals, sea lions, walruses, penguins, otters and turtles only near land, in their own latitudes.
// Climate: each creature's comfortable temperatures decide its latitude band and the water temperature it accepts.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public enum SurfaceTier { Common = 0, Uncommon = 1, Legendary = 2 }

    public class SeaLifeEntry
    {
        public PawnKindDef kind;
        public SurfaceTier tier;
        public float weight = 1f;
        public float minLat = 0f, maxLat = 90f;
        public float comfyMin = -10f, comfyMax = 45f;
        public bool shore;          // needs land nearby; may haul out (not an aquatic pathing creature)
        public bool oceanOverhaul;  // breathes water; needs its air exposure held off while up here
        public int groupMin = 1, groupMax = 1;
        public ThingDef fish;       // a fish animal (FishKinds.cs): the fish it is, and it comes up only where that fish is caught

        public bool Fits(Map map, float lat, float temp, bool hasLand)
        {
            if (shore && !hasLand) return false;
            if (fish != null && FishKinds.AnyLocal(map) && !FishTiers.SwimsHere(fish, map)) return false;
            if (lat < minLat || lat > maxLat) return false;
            return temp >= comfyMin - 8f && temp <= comfyMax + 8f;
        }
    }

    public static class SeaLife
    {
        static List<SeaLifeEntry> entries;
        static readonly HashSet<ushort> aquaticKinds = new HashSet<ushort>();
        static readonly Dictionary<ushort, SeaLifeEntry> byKind = new Dictionary<ushort, SeaLifeEntry>();

        static readonly HashSet<string> Legendary = new HashSet<string>
        { "MVO_Kraken", "DP_Kraken", "DP_Megalodon", "DP_Leviathan", "DP_SeaSerpent", "AC_DeepHunter", "OE_ColossalSquid" };

        static readonly Dictionary<string, float> Uncommon = new Dictionary<string, float>
        {
            { "DP_BlueWhale", 1f }, { "DP_SpermWhale", 1f }, { "DP_Whale", 1.4f }, { "DP_WhaleShark", 0.8f }, { "DP_Orca", 1.2f },
            { "DP_Narwhal", 0.7f }, { "DP_Beluga", 0.8f }, { "DP_GreatWhite", 0.6f }, { "DP_Plesiosaur", 0.25f }, { "MVO_Shark", 1f },
            { "AC_MeadowCow", 1f }, { "AC_MantaRay", 0.8f }, { "AC_SeaTurtle", 0.8f },
        };

        // Shore animals: latitude band (abs degrees).
        static readonly Dictionary<string, float[]> Shore = new Dictionary<string, float[]>
        {
            { "Seal", new[] { 35f, 75f } }, { "SeaLion", new[] { 30f, 65f } }, { "Walrus", new[] { 55f, 90f } },
            { "Penguin", new[] { 50f, 90f } }, { "Otter", new[] { 30f, 65f } }, { "SeaTurtle", new[] { 0f, 38f } },
        };

        public static List<SeaLifeEntry> Entries { get { Build(); return entries; } }

        public static bool IsAquatic(ThingDef race)
        {
            Build();
            if (race == null) return false;
            foreach (SeaLifeEntry e in entries) if (e.kind.race == race && !e.shore) return true;
            return false;
        }

        public static bool IsAquaticKind(PawnKindDef k)
        {
            Build();
            return k != null && aquaticKinds.Contains(k.shortHash);
        }

        public static SeaLifeEntry EntryFor(PawnKindDef k)
        {
            Build();
            SeaLifeEntry e;
            return k != null && byKind.TryGetValue(k.shortHash, out e) ? e : null;
        }

        static void Build()
        {
            if (entries != null) return;
            entries = new List<SeaLifeEntry>();
            Type mvoAquatic = AccessTools.TypeByName("MapVehiclesOcean.AquaticCreature");
            Type ofSeaLife = AccessTools.TypeByName("Depths.SeaLifeExtension");
            int skipped = 0;
            foreach (PawnKindDef k in DefDatabase<PawnKindDef>.AllDefsListForReading)
            {
                try
                {
                    if (k.race == null || k.race.race == null || !k.race.race.Animal) continue;
                    string pkg = k.modContentPack == null ? "" : k.modContentPack.PackageId.ToLowerInvariant();
                    bool strange = pkg.Contains("strangeseas");
                    object swim = SwimHeightProps(k.race);
                    object ofExt = ofSeaLife == null ? null : ExtOf(k.modExtensions, ofSeaLife);
                    bool mvo = mvoAquatic != null && ExtOf(k.modExtensions, mvoAquatic) != null;
                    bool aquatic = swim != null || ofExt != null || mvo || (pkg.Contains("we1tall.depths") && k.defName.StartsWith("DP_"));
                    if (aquatic && !Shore.ContainsKey(k.defName)) aquaticKinds.Add(k.shortHash);

                    var e = new SeaLifeEntry { kind = k, oceanOverhaul = swim != null };
                    e.comfyMin = k.race.GetStatValueAbstract(StatDefOf.ComfyTemperatureMin);
                    e.comfyMax = k.race.GetStatValueAbstract(StatDefOf.ComfyTemperatureMax);
                    if (k.wildGroupSize != null) { e.groupMin = Math.Max(1, k.wildGroupSize.min); e.groupMax = Math.Max(e.groupMin, Math.Min(4, k.wildGroupSize.max)); }

                    float[] band;
                    if (Legendary.Contains(k.defName)) { e.tier = SurfaceTier.Legendary; e.groupMin = e.groupMax = 1; }
                    else if (Uncommon.ContainsKey(k.defName)) { e.tier = SurfaceTier.Uncommon; e.weight = Uncommon[k.defName]; e.groupMax = Math.Min(e.groupMax, 3); }
                    else if (Shore.TryGetValue(k.defName, out band)) { e.tier = SurfaceTier.Common; e.shore = true; e.minLat = band[0]; e.maxLat = band[1]; e.weight = 0.8f; }
                    else if (FishKinds.OfRace(k.race) != null)                     // this mod's own: a fish animal for every fish (FishKinds.cs)
                    {
                        FishInfo fi = FishKinds.OfRace(k.race);
                        int ft = FishTiers.Of(fi.fish);
                        e.tier = SurfaceTier.Common;
                        e.weight = ft <= FishTiers.Common ? 0.9f : ft == FishTiers.Fine ? 0.45f : ft == FishTiers.Rare ? 0.2f : 0.06f;
                        e.fish = fi.fish;
                        if (k.wildGroupSize != null) { e.groupMin = Math.Max(1, k.wildGroupSize.min); e.groupMax = Math.Max(e.groupMin, Math.Min(7, k.wildGroupSize.max)); }
                        aquaticKinds.Add(k.shortHash);
                    }
                    else if (k.defName == FishSwim.KindName) continue;              // the pattern the fish animals are made from: never spawns
                    else if (strange) { skipped++; continue; }                     // Strange Seas: never seen up here
                    else if (swim != null)
                    {
                        if (GetBool(swim, "walker")) { skipped++; continue; }      // crawls the bottom
                        int depth = Math.Min(Level(swim, "restDay"), Level(swim, "restNight"));
                        if (depth >= 2) { skipped++; continue; }                     // lives deep
                        e.tier = depth == 0 ? SurfaceTier.Common : SurfaceTier.Uncommon;
                        e.weight = depth == 0 ? 1f : 0.4f;
                    }
                    else if (ofExt != null)
                    {
                        float w = GetFloat(ofExt, "weight"), a = GetFloat(ofExt, "abyssWeight");
                        if (w <= 0f || a > w * 1.5f) { skipped++; continue; }          // abyss dweller or monster
                        e.tier = SurfaceTier.Common;
                        e.weight = Math.Min(2f, Math.Max(0.1f, w));
                        if (GetBool(ofExt, "warm")) e.maxLat = 40f;
                        if (GetBool(ofExt, "cold")) e.minLat = 35f;
                    }
                    else if (mvo) { e.tier = SurfaceTier.Common; e.weight = 0.6f; }
                    else continue;

                    // Climate from comfort, for everything not banded above.
                    if (!e.shore && e.minLat <= 0f && e.maxLat >= 90f)
                    {
                        if (e.comfyMin >= 8f) e.maxLat = 38f;             // tropical
                        else if (e.comfyMax <= 18f) e.minLat = 35f;       // cold water
                    }
                    entries.Add(e);
                    byKind[k.shortHash] = e;
                }
                catch (Exception ex) { Log.Warning("[Open Seas] skipped sea creature " + k.defName + ": " + ex.Message); }
            }
            int c = 0, u = 0, l = 0;
            foreach (SeaLifeEntry e in entries) { if (e.tier == SurfaceTier.Common) c++; else if (e.tier == SurfaceTier.Uncommon) u++; else l++; }
            Log.Message("[Open Seas] sea life that can surface: " + c + " common, " + u + " uncommon, " + l + " legendary (" + skipped + " stay deep).");
        }

        static object ExtOf(List<DefModExtension> exts, Type t)
        {
            if (exts == null) return null;
            foreach (DefModExtension e in exts) if (t.IsInstanceOfType(e)) return e;
            return null;
        }

        static object SwimHeightProps(ThingDef race)
        {
            if (race.comps == null) return null;
            foreach (CompProperties cp in race.comps) if (cp.GetType().Name.Contains("SwimHeight")) return cp;
            return null;
        }

        // Deep = 2, Mid = 1, High = 0. Unknown counts as Mid.
        static int Level(object o, string field)
        {
            FieldInfo f = AccessTools.Field(o.GetType(), field);
            if (f == null) return 1;
            object v = f.GetValue(o);
            string s = v == null ? "" : v.ToString();
            if (s.Contains("Deep")) return 2;
            if (s.Contains("High") || s.Contains("Surface")) return 0;
            return 1;
        }

        static bool GetBool(object o, string field)
        {
            FieldInfo f = AccessTools.Field(o.GetType(), field);
            return f != null && f.FieldType == typeof(bool) && (bool)f.GetValue(o);
        }

        static float GetFloat(object o, string field)
        {
            FieldInfo f = AccessTools.Field(o.GetType(), field);
            if (f == null) return 0f;
            object v = f.GetValue(o);
            if (v is float) return (float)v;
            if (v is int) return (int)v;
            return 0f;
        }
    }
}
