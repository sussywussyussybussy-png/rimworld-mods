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
using RimWorld;
using UnityEngine;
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
            // (the patch above never ran in the game: a method that small is inlined where it is called, and a patch
            // on it is passed over. So the view is also put right every frame, here, by what As Above, So Below stores.)
            MethodInfo upd = AccessTools.Method(typeof(RimWorld.MapInterface), "MapInterfaceUpdate");
            if (upd != null) h.Patch(upd, null, new HarmonyMethod(typeof(SeaLevelView), "Frame_Post"));
            notes.Add("the sea is viewed at its surface while ships are on it, and a ship's deck at its floor");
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

        // Every frame: the map shown is never a ship's deck by itself (it is shown on the sea it sails); a deck is shown
        // at its floor; the sea at its surface, or at a level one of ours is on; the camera never on a level nobody of
        // ours is on, nor off the map.
        static int lastFix;
        static void Frame_Post()
        {
            try
            {
                Map map = Find.CurrentMap;
                if (map == null || Find.TickManager == null) return;
                if (Decks.IsDeck(map))
                {
                    Map root = Decks.Root(map);
                    Pawn ship = Decks.ShipOf(map);
                    if (root != null && root != map && Find.Maps.Contains(root))
                    {
                        Current.Game.CurrentMap = root;
                        if (ship != null && ship.Spawned && ship.Map == root) Find.CameraDriver.JumpToCurrentMapLoc(ship.Position);
                        Tell("the view was on a ship's deck map by itself (map " + map.uniqueID + "); it is shown on the sea it sails, map " + root.uniqueID + ".");
                        map = root;
                    }
                }
                if (!Bands.IsBanded(map) || compOf == null || viewF == null) return;
                object comp = compOf.Invoke(null, new object[] { map });
                if (comp == null) return;
                bool deck = Decks.IsDeck(map);
                if (!deck && !ShipsOn(map)) return;
                int surface = Bands.Surface(map), count = Bands.Count(map);
                if (surface < 0) return;
                int view = (int)viewF.GetValue(comp);
                bool ours = view >= 0 && (count < 0 || view < count) && !deck && Ours(map, view);
                int want = ours ? view : surface;
                if (view != want)
                {
                    viewF.SetValue(comp, want);
                    Tell("map " + map.uniqueID + " was shown at level " + view + (count > 0 ? " of " + count : "") + " with nobody of ours on it; shown at level " + want + ".");
                }
                // the camera: on the map, and not on a level nobody of ours is on (other than the surface)
                CameraDriver cd = Find.CameraDriver;
                IntVec3 cam = cd.MapPosition;
                bool off = !cam.InBounds(map);
                int camBand = off ? -1 : Bands.BandOf(map, cam);
                if (off || (camBand != surface && camBand != want && !(Ours(map, camBand) && !deck)))
                {
                    int now = Find.TickManager.TicksGame;
                    if (Time.frameCount - lastFix < 2 && !off) return;
                    lastFix = Time.frameCount;
                    CellRect to = Bands.RectOf(map, want);
                    IntVec3 at = off ? to.CenterCell : Bands.ToSurface(map, cam);
                    if (want != surface && !off)
                    {
                        CellRect own = Bands.RectOf(map, camBand);
                        at = new IntVec3(cam.x, 0, Mathf.Clamp(to.minZ + (cam.z - own.minZ), to.minZ, to.maxZ));
                    }
                    if (!to.Contains(at)) at = to.CenterCell;
                    cd.JumpToCurrentMapLoc(at);
                    Tell("the camera on map " + map.uniqueID + " was " + (off ? "off the map" : "on level " + camBand + ", which nobody of ours is on") + "; moved to level " + want + " at " + at + ".");
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] keeping the sea's view on its surface: " + e.Message, 0x5EA1E7E2); }
        }

        static bool Ours(Map map, int band)
        {
            if (band < 0) return false;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                if (Bands.BandOf(map, p.Position) == band) return true;
            return false;
        }

        static readonly HashSet<string> toldWhat = new HashSet<string>();
        static void Tell(string s)
        {
            string k = s.Length > 40 ? s.Substring(0, 40) : s;
            if (toldWhat.Contains(k) || toldWhat.Count > 40) return;
            toldWhat.Add(k);
            Log.Message("[Open Seas] " + s);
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
