// A ship's deck is never stacked into levels.
//
// As Above, So Below II stacks a colony's map into levels while it is made: before the map is made it notes the
// layout (and makes the map taller), and once the map's contents are made it lays the levels out on whatever map that
// was. A ship's deck (Vehicle Map Framework: a small map of its own) made in between was laid out too - a raft's deck
// came out 27 x 128 in two levels, both of them drawn over the ship, and the ship showed copies of itself (the user,
// 11 Dec). Its three steps are now passed over for a ship's deck, and what it noted for the colony's map is left for
// that map. Decks stacked before this stay as they are. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld.Planet;
using Verse;

namespace OpenSeas
{
    public static class DeckLevels
    {
        static Type vehParent;

        public static void Patch(Harmony h, List<string> notes)
        {
            vehParent = AccessTools.TypeByName("VehicleMapFramework.MapParent_Vehicle");
            Type gen = AccessTools.TypeByName("AsAboveSoBelow.ABBandedGeneration");
            if (vehParent == null || gen == null) return;
            int n = 0;
            Type genMap = AccessTools.Inner(gen, "Patch_MapGenerator_GenerateMap");
            Type carve = AccessTools.Inner(gen, "Patch_GenerateContents_ABCarveInWindow");
            MethodInfo m;
            if (genMap != null && (m = AccessTools.DeclaredMethod(genMap, "Prefix")) != null) { h.Patch(m, new HarmonyMethod(typeof(DeckLevels), "Before_Pre")); n++; }
            if (genMap != null && (m = AccessTools.DeclaredMethod(genMap, "Postfix")) != null) { h.Patch(m, new HarmonyMethod(typeof(DeckLevels), "After_Pre")); n++; }
            if (carve != null && (m = AccessTools.DeclaredMethod(carve, "Postfix")) != null) { h.Patch(m, new HarmonyMethod(typeof(DeckLevels), "Carve_Pre")); n++; }
            if (n > 0) notes.Add("ships' decks are not stacked into levels (" + n + " of 3 steps)");
            if (n < 3) Log.Warning("[Open Seas] As Above, So Below changed: only " + n + " of its 3 level-stacking steps are kept off ships' decks.");
        }

        static bool IsDeckParent(MapParent parent) { return parent != null && vehParent.IsInstanceOfType(parent); }
        static bool IsDeckMap(Map map) { return map != null && map.info != null && IsDeckParent(map.Parent); }

        // (each returns false to pass over As Above, So Below's step for a deck)
        static bool Before_Pre(MapParent parent) { return !IsDeckParent(parent); }
        static bool After_Pre(Map __0) { return !IsDeckMap(__0); }          // (its first argument, named __result there: a void method has no result to bind)
        static bool Carve_Pre(Map map) { return !IsDeckMap(map); }
    }
}
