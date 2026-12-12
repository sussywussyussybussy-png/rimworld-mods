// A ship's deck is one level, whatever As Above, So Below says (the user, 12 Dec: decks drawn off their hulls, "half of all
// ships are missing", pawns on a raft drawn far out over the water and teleporting, "No path" onto any deck).
//
// Vehicle Map Framework places a deck over its ship about the middle of "the level viewed" on that deck, which it asks
// As Above, So Below for through three stored functions (RectOfBand, CurrentBand, TryBandRectOf). The answers were wrong
// for decks: a deck never stacked got a level that is not the deck (every ship made since DeckLevels drawn shifted back
// along its hull), and the old stacked raft deck got its level from the sea's camera. Patching the framework's own small
// placing methods did nothing: this game's runtime inlines them into their callers, and a patch on an inlined method is
// passed over. So the framework's three stored functions are replaced with ones that answer for a deck - its floor
// (a stacked deck) or the whole deck - and ask As Above, So Below for everything else; As Above, So Below's own three
// are patched the same way too (a call through a stored function is never inlined). Which of these took is logged. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace OpenSeas
{
    public static class DeckView
    {
        static FieldInfo fRect, fCur, fTry;
        static Delegate origRect, origCur, origTry;
        static bool swapped, gaveUp;
        static int tries;

        public static void Patch(Harmony h, List<string> notes)
        {
            int n = 0;
            Type b = AccessTools.TypeByName("AsAboveSoBelow.ABBands"), v = AccessTools.TypeByName("AsAboveSoBelow.ABBandView");
            if (b != null)
                foreach (MethodInfo m in b.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
                {
                    ParameterInfo[] ps = m.GetParameters();
                    if (ps.Length < 1 || ps[0].ParameterType != typeof(Map) || m.IsGenericMethod) continue;
                    try
                    {
                        if (m.Name == "RectOfBand" && m.ReturnType == typeof(CellRect)) { h.Patch(m, null, new HarmonyMethod(typeof(DeckView), "Rect_Post") { priority = Priority.Last }); n++; }
                        else if (m.ReturnType == typeof(bool) && ps.Length == 3 && ps[1].ParameterType == typeof(IntVec3) && ps[2].ParameterType.IsByRef && ps[2].ParameterType.GetElementType() == typeof(CellRect))
                        { h.Patch(m, null, new HarmonyMethod(typeof(DeckView), "Try_Post") { priority = Priority.Last }); n++; }
                    }
                    catch (Exception e) { Log.Warning("[Open Seas] decks as one level: " + m.Name + ": " + e.Message); }
                }
            if (v != null)
            {
                MethodInfo cur = AccessTools.Method(v, "CurrentBand", new[] { typeof(Map) });
                if (cur != null) { h.Patch(cur, null, new HarmonyMethod(typeof(DeckView), "Cur_Post") { priority = Priority.Last }); n++; }
            }
            foreach (Type t in AccessTools.AllTypes())
            {
                if (t.Name != "AsAboveSoBelow" || t.FullName == null || t.FullName.IndexOf("VehicleMapFramework", StringComparison.Ordinal) < 0) continue;
                fRect = AccessTools.Field(t, "RectOfBand"); fCur = AccessTools.Field(t, "CurrentBand"); fTry = AccessTools.Field(t, "TryBandRectOf");
                break;
            }
            notes.Add("a ship's deck is one level to As Above, So Below (" + n + " of its answers; the framework's own: " + (fRect != null ? "found" : "not found") + ")");
            Log.Message("[Open Seas] decks as one level: " + n + " As Above, So Below methods patched; Vehicle Map Framework's stored functions " + (fRect != null && fCur != null && fTry != null ? "found (replaced once it has set them)" : "not all found: " + (fRect != null) + "/" + (fCur != null) + "/" + (fTry != null)) + ".");
        }

        // every frame until done: the framework sets its stored functions itself, some time after starting
        static volatile int frameNow;
        public static void Frame()
        {
            frameNow = UnityEngine.Time.frameCount;
            if (swapped || gaveUp || fRect == null) return;
            if (++tries > 20000) { gaveUp = true; Log.Warning("[Open Seas] decks as one level: Vehicle Map Framework never set its As Above, So Below functions."); return; }
            try
            {
                Delegate r = fRect.GetValue(null) as Delegate, c = fCur == null ? null : fCur.GetValue(null) as Delegate, t = fTry == null ? null : fTry.GetValue(null) as Delegate;
                if (r == null) return;
                int done = 0;
                if (Swap(fRect, r, "Rect", ref origRect)) done++;
                if (c != null && Swap(fCur, c, "Cur", ref origCur)) done++;
                if (t != null && Swap(fTry, t, "Try", ref origTry)) done++;
                swapped = true;
                Log.Message("[Open Seas] decks as one level: " + done + " of Vehicle Map Framework's 3 As Above, So Below functions now answer for decks.");
            }
            catch (Exception e) { gaveUp = true; Log.Warning("[Open Seas] decks as one level: " + e.Message); }
        }

        static bool Swap(FieldInfo f, Delegate now, string mine, ref Delegate orig)
        {
            if (now.Method != null && now.Method.DeclaringType == typeof(DeckView)) return true;
            try
            {
                Delegate d = Delegate.CreateDelegate(f.FieldType, typeof(DeckView).GetMethod(mine, BindingFlags.Static | BindingFlags.NonPublic));
                orig = now;
                f.SetValue(null, d);
                return true;
            }
            catch (Exception e) { Log.Warning("[Open Seas] decks as one level: could not replace " + f.Name + " (" + f.FieldType + "): " + e.Message); return false; }
        }

        // ---------------------------------------------------------------- what a deck's level is
        static readonly Dictionary<int, CellRect> rects = new Dictionary<int, CellRect>();
        static readonly Dictionary<int, Map> owners = new Dictionary<int, Map>();
        static readonly Dictionary<int, int> floors = new Dictionary<int, int>();
        static int clearedAt;
        [ThreadStatic] static bool inside;

        static bool DeckRect(Map m, out CellRect r, out int floor)
        {
            r = default(CellRect); floor = 0;
            if (m == null || inside) return false;
            lock (rects)
            {
                int f = frameNow;
                if (f - clearedAt > 600 || f < clearedAt) { clearedAt = f; rects.Clear(); owners.Clear(); floors.Clear(); }
                Map o;
                if (owners.TryGetValue(m.uniqueID, out o) && o == m)
                {
                    if (!rects.TryGetValue(m.uniqueID, out r)) return false;
                    floors.TryGetValue(m.uniqueID, out floor);
                    return true;
                }
                inside = true;
                try
                {
                    owners[m.uniqueID] = m;
                    if (!Decks.IsDeck(m)) return false;
                    bool stacked = Bands.IsBanded(m);
                    r = stacked ? Bands.SeaRect(m) : Used(m);
                    floor = stacked ? Math.Max(0, Bands.Surface(m)) : 0;
                    rects[m.uniqueID] = r; floors[m.uniqueID] = floor;
                    return true;
                }
                catch { return false; }
                finally { inside = false; }
            }
        }

        // An unstacked deck made since DeckLevels is still made tall (a raft's 27 x 27 deck came out 27 x 128) with the ship
        // in the bottom of it and the rest empty: the part in use is where the ship is - every cell whose ground is not the
        // empty ground the rest of the map is laid with, or that has anything on it.
        static readonly HashSet<int> toldUsed = new HashSet<int>();
        public static CellRect UsedRect(Map m) { lock (rects) { return Used(m); } }
        static CellRect Used(Map m)
        {
            CellRect whole = CellRect.WholeMap(m);
            if (m.Size.z <= m.Size.x * 3 / 2 && m.Size.x <= m.Size.z * 3 / 2) return whole;       // not stretched
            TerrainDef empty = m.terrainGrid.TerrainAt(new IntVec3(m.Size.x - 1, 0, m.Size.z - 1));
            int x0 = int.MaxValue, z0 = int.MaxValue, x1 = -1, z1 = -1;
            foreach (IntVec3 c in whole)
            {
                if (m.terrainGrid.TerrainAt(c) == empty && !Built(m, c)) continue;
                if (c.x < x0) x0 = c.x; if (c.z < z0) z0 = c.z; if (c.x > x1) x1 = c.x; if (c.z > z1) z1 = c.z;
            }
            if (x1 < 0) return whole;
            // the margin the framework leaves round a ship, kept the same on every side
            int mx = Math.Min(x0, m.Size.x - 1 - x1);
            CellRect r = CellRect.FromLimits(Math.Max(0, x0 - mx), Math.Max(0, z0 - mx), Math.Min(m.Size.x - 1, x1 + mx), Math.Min(m.Size.z - 1, z1 + mx));
            if (!toldUsed.Contains(m.uniqueID))
            {
                toldUsed.Add(m.uniqueID);
                Log.Message("[Open Seas] deck map " + m.uniqueID + " is " + m.Size.x + "x" + m.Size.z + " with its ship in " + r.minX + "," + r.minZ + " to " + r.maxX + "," + r.maxZ + "; it is placed over its ship about the middle of that.");
            }
            return r;
        }

        // part of the ship: anything at c but people and animals, filth and passing effects (a pawn who walked off the raft
        // does not make the raft bigger)
        static bool Built(Map m, IntVec3 c)
        {
            List<Thing> l = m.thingGrid.ThingsListAtFast(c);
            for (int i = 0; i < l.Count; i++)
            {
                ThingCategory k = l[i].def.category;
                if (k != ThingCategory.Pawn && k != ThingCategory.Mote && k != ThingCategory.Filth && k != ThingCategory.Ethereal && k != ThingCategory.Projectile) return true;
            }
            return false;
        }

        static CellRect Rect(Map m, int band)
        {
            CellRect r; int fl;
            if (DeckRect(m, out r, out fl)) return r;
            Func<Map, int, CellRect> o = origRect as Func<Map, int, CellRect>;
            return o != null ? o(m, band) : (CellRect)origRect.DynamicInvoke(m, band);
        }

        static int Cur(Map m)
        {
            CellRect r; int fl;
            if (DeckRect(m, out r, out fl)) return fl;
            Func<Map, int> o = origCur as Func<Map, int>;
            return o != null ? o(m) : (int)origCur.DynamicInvoke(m);
        }

        static bool Try(Map m, IntVec3 c, out CellRect r)
        {
            int fl;
            if (DeckRect(m, out r, out fl)) return true;
            object[] a = { m, c, null };
            bool ok = (bool)origTry.DynamicInvoke(a);
            r = a[2] is CellRect ? (CellRect)a[2] : default(CellRect);
            return ok;
        }

        // As Above, So Below's own
        static void Rect_Post(Map __0, ref CellRect __result) { CellRect r; int fl; if (DeckRect(__0, out r, out fl)) __result = r; }
        static void Cur_Post(Map __0, ref int __result) { CellRect r; int fl; if (DeckRect(__0, out r, out fl)) __result = fl; }
        static void Try_Post(Map __0, ref CellRect __2, ref bool __result) { CellRect r; int fl; if (DeckRect(__0, out r, out fl)) { __2 = r; __result = true; } }
    }
}
