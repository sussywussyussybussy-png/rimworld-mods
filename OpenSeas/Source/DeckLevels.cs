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
        // (by type, not by name: bound by name it never matched, and a second raft's deck came out stretched 27 x 128, unstacked,
        // its raft drawn far off - the user, 12 Dec: "all issues only begin when two rafts are built")
        static bool Before_Pre(object[] __args)
        {
            if (__args == null) return true;
            for (int i = 0; i < __args.Length; i++)
            {
                MapParent mp = __args[i] as MapParent;
                if (mp != null)
                {
                    if (!IsDeckParent(mp)) return true;
                    if (!toldBefore) { toldBefore = true; Log.Message("[Open Seas] a ship's deck is being made: As Above, So Below's level stacking is passed over for it (" + mp.GetType().Name + ")."); }
                    return false;
                }
            }
            return true;
        }
        static bool toldBefore;
        static bool After_Pre(Map __0) { return !IsDeckMap(__0); }          // (its first argument, named __result there: a void method has no result to bind)
        static bool Carve_Pre(Map map) { return !IsDeckMap(map); }
    }
}
