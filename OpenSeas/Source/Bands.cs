// As Above, So Below II stacks a map's levels as horizontal bands inside one tall map (e.g. 250 x 768 = three
// levels). The real sea lives in the SURFACE band; other bands are other levels (and from above you see the sea
// below through open cells). Everything at sea - swells, the leviathan, tsunamis, flotsam, surfacing - must happen
// inside the surface band, not across the whole stack. Read by name; without that mod the whole map is the sea.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class Bands
    {
        static bool resolved;
        static MethodInfo banded, rectOfBand, surfaceBand, bandOf, bandCount, compOf, visibleBelow, currentBand;
        static readonly Dictionary<int, CellRect> seaRects = new Dictionary<int, CellRect>();
        static readonly Dictionary<int, Map> rectOwners = new Dictionary<int, Map>();     // map ids restart in every game: the answer is only for this Map
        static readonly HashSet<int> told = new HashSet<int>();

        static void Resolve()
        {
            if (resolved) return;
            resolved = true;
            Type b = AccessTools.TypeByName("AsAboveSoBelow.ABBands");
            Type v = AccessTools.TypeByName("AsAboveSoBelow.ABBandView");
            Type bm = AccessTools.TypeByName("AsAboveSoBelow.ABBandMap");
            if (b == null) return;
            banded = AccessTools.Method(b, "Banded", new[] { typeof(Map) });
            rectOfBand = AccessTools.Method(b, "RectOfBand", new[] { typeof(Map), typeof(int) });
            surfaceBand = AccessTools.Method(b, "SurfaceBand", new[] { typeof(Map) });
            bandOf = AccessTools.Method(b, "BandOf", new[] { typeof(Map), typeof(IntVec3) });
            bandCount = AccessTools.Method(b, "BandCount", new[] { typeof(Map) });
            compOf = AccessTools.Method(b, "CompOf", new[] { typeof(Map) });
            if (bm != null) visibleBelow = AccessTools.Method(b, "TryResolveVisibleBelow", new[] { typeof(Map), bm, typeof(IntVec3), typeof(IntVec3).MakeByRefType(), typeof(int).MakeByRefType() });
            if (v != null) currentBand = AccessTools.Method(v, "CurrentBand", new[] { typeof(Map) });
        }

        public static bool IsBanded(Map map)
        {
            Resolve();
            if (banded == null || map == null) return false;
            try { return (bool)banded.Invoke(null, new object[] { map }); } catch { return false; }
        }

        // The surface band (a deck's floor) and how many bands there are; -1 when not known.
        public static int Surface(Map map)
        {
            if (!IsBanded(map) || surfaceBand == null) return -1;
            try { return (int)surfaceBand.Invoke(null, new object[] { map }); } catch { return -1; }
        }

        public static int Count(Map map)
        {
            if (!IsBanded(map) || bandCount == null) return -1;
            try { return (int)bandCount.Invoke(null, new object[] { map }); } catch { return -1; }
        }

        public static int BandOf(Map map, IntVec3 c)
        {
            if (!IsBanded(map) || bandOf == null) return 0;
            try { return (int)bandOf.Invoke(null, new object[] { map, c }); } catch { return 0; }
        }

        public static CellRect RectOf(Map map, int band)
        {
            if (!IsBanded(map) || rectOfBand == null) return CellRect.WholeMap(map);
            try { return ((CellRect)rectOfBand.Invoke(null, new object[] { map, band })).ClipInsideMap(map); } catch { return CellRect.WholeMap(map); }
        }

        // The surface band: where the sea is. The whole map when the map isn't banded.
        public static CellRect SeaRect(Map map)
        {
            if (map == null) return new CellRect(0, 0, 0, 0);
            CellRect r;
            Map owner;
            if (seaRects.TryGetValue(map.uniqueID, out r) && r.Width > 0 && rectOwners.TryGetValue(map.uniqueID, out owner) && owner == map) return r;
            r = CellRect.WholeMap(map);
            if (IsBanded(map) && surfaceBand != null)
            {
                try
                {
                    int sb = (int)surfaceBand.Invoke(null, new object[] { map });
                    r = RectOf(map, sb);
                    if (!told.Contains(map.uniqueID))
                    {
                        told.Add(map.uniqueID);
                        int n = bandCount == null ? -1 : (int)bandCount.Invoke(null, new object[] { map });
                        Log.Message("[Open Seas] map " + map.uniqueID + " (" + map.Size.x + "x" + map.Size.z + ") is stacked by As Above, So Below: " + n
                            + " levels; the sea is the surface band " + sb + " (" + r.minX + "," + r.minZ + " to " + r.maxX + "," + r.maxZ + ").");
                    }
                }
                catch (Exception e) { Log.WarningOnce("[Open Seas] could not read As Above, So Below's levels; treating the whole map as the sea: " + e.Message, 81223020); }
            }
            if (IsBanded(map)) { seaRects[map.uniqueID] = r; rectOwners[map.uniqueID] = map; }     // cache only once the levels are known
            return r;
        }

        public static Vector2 SeaCenter(Map map)
        {
            CellRect r = SeaRect(map);
            return new Vector2(r.minX + r.Width / 2f, r.minZ + r.Height / 2f);
        }

        public static bool InSea(Map map, IntVec3 c) { return SeaRect(map).Contains(c); }

        // Moves a cell into the surface band at the same place within its own band (e.g. the camera on another level).
        public static IntVec3 ToSurface(Map map, IntVec3 c)
        {
            if (!IsBanded(map)) return c;
            CellRect sea = SeaRect(map);
            if (sea.Contains(c)) return c;
            CellRect own = RectOf(map, BandOf(map, c));
            return new IntVec3(c.x, 0, Mathf.Clamp(sea.minZ + (c.z - own.minZ), sea.minZ, sea.maxZ));
        }

        // A cell clicked on an upper level that shows the level below through it: the cell actually seen.
        public static IntVec3 VisibleBelow(Map map, IntVec3 c)
        {
            if (!IsBanded(map) || visibleBelow == null || compOf == null) return c;
            try
            {
                object comp = compOf.Invoke(null, new object[] { map });
                object[] args = { map, comp, c, IntVec3.Invalid, 0 };
                if ((bool)visibleBelow.Invoke(null, args)) return (IntVec3)args[3];
            }
            catch { }
            return c;
        }

        public static IntVec3 SeaCenterCell(Map map) { Vector2 c = SeaCenter(map); return new IntVec3((int)c.x, 0, (int)c.y); }

        public static float SeaSize(Map map) { CellRect r = SeaRect(map); return Mathf.Max(r.Width, r.Height); }

        public static float SeaHalfDiagonal(Map map) { CellRect r = SeaRect(map); return 0.5f * Mathf.Sqrt(r.Width * r.Width + r.Height * r.Height); }

        public static void Forget(Map map) { if (map != null) { seaRects.Remove(map.uniqueID); } }
    }
}
