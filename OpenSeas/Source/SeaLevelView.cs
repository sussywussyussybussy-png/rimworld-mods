// The sea is viewed at its surface while ships are on it.
//
// As Above, So Below stacks the sea map into levels and shows one of them; every click is read on the level shown. When
// the view slipped off the surface (a ghost ship, the user, 11 Dec: "makes everything invisible and shows a different
// layer"), the sea and the ships on it vanished, every aim and click landed on the level shown instead of the sea
// (shots far off the ship, decks not found, Gap step refused, pawns and decks unable to shoot each other).
// Now, on a sea map with a ship's deck on it, a level other than the surface is shown only while a colonist is on it
// (a diver below, say); otherwise the surface is. Decks themselves are Seafaring Fix's (viewed at their floor). C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace OpenSeas
{
    public static class SeaLevelView
    {
        static MethodInfo compOf, surfaceM;
        static FieldInfo viewF;
        static readonly Dictionary<int, int> shipsAt = new Dictionary<int, int>();      // map id -> tick last checked
        static readonly Dictionary<int, bool> hasShips = new Dictionary<int, bool>();
        static bool told;

        public static void Patch(Harmony h, List<string> notes)
        {
            Type view = AccessTools.TypeByName("AsAboveSoBelow.ABBandView");
            Type bands = AccessTools.TypeByName("AsAboveSoBelow.ABBands");
            if (view == null || bands == null) return;
            MethodInfo cur = AccessTools.Method(view, "CurrentBand", new[] { typeof(Map) });
            surfaceM = AccessTools.Method(bands, "SurfaceBand", new[] { typeof(Map) });
            compOf = AccessTools.Method(bands, "CompOf", new[] { typeof(Map) });
            Type bm = AccessTools.TypeByName("AsAboveSoBelow.ABBandMap");
            viewF = bm == null ? null : AccessTools.Field(bm, "viewBand");
            if (cur == null || surfaceM == null) { notes.Add("the sea's surface view: As Above, So Below changed, left as it is"); return; }
            h.Patch(cur, null, new HarmonyMethod(typeof(SeaLevelView), "CurrentBand_Post") { priority = Priority.Last });
            notes.Add("the sea is viewed at its surface while ships are on it");
        }

        static bool ShipsOn(Map map)
        {
            int now = Find.TickManager == null ? 0 : Find.TickManager.TicksGame;
            int at; bool b;
            if (shipsAt.TryGetValue(map.uniqueID, out at) && now - at < 60 && hasShips.TryGetValue(map.uniqueID, out b)) return b;
            b = Decks.MapsOver(map).Count > 1;
            shipsAt[map.uniqueID] = now; hasShips[map.uniqueID] = b;
            return b;
        }

        static void CurrentBand_Post(Map map, ref int __result)
        {
            try
            {
                if (map == null || Decks.IsDeck(map) || !Bands.IsBanded(map) || !ShipsOn(map)) return;
                int surface = (int)surfaceM.Invoke(null, new object[] { map });
                if (__result == surface) return;
                // a colonist on the level shown (a diver below): leave it
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (Bands.BandOf(map, p.Position) == __result) return;
                int was = __result;
                __result = surface;
                if (viewF != null && compOf != null)
                {
                    object comp = compOf.Invoke(null, new object[] { map });
                    if (comp != null) viewF.SetValue(comp, surface);
                }
                if (!told)
                {
                    told = true;
                    Log.Message("[Open Seas] the sea (map " + map.uniqueID + ") was being viewed at level " + was + " with nobody of ours on it while ships are afloat; shown at its surface, level " + surface + ".");
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the sea's surface view: " + e.Message, 0x5EA1E7E1); }
        }
    }
}
