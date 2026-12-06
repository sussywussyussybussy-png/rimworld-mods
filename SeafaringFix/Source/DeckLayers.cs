// Seafaring Fix - effects over a ship are drawn on its deck, and what is said on a deck is shown.
// 1. Layers. Vehicle Map Framework draws a deck, and everything on it, at the ship's own drawing height plus a thin
//    slice for each of the deck's layers (VehicleMapUtility.YOffset: height / 40 + 0.0009). An effect drawn on the sea
//    is drawn at the sea's own layer heights; anything meant for the ground (rune circles, ground marks, splashes,
//    the floor layers of a spell) was therefore drawn underneath the ship's hull and deck. Every effect drawn on the
//    sea where a ship lies - game flecks, motes, Mana Odyssey layers - is now drawn at the height the deck would
//    draw it: on the deck, in the same order among itself.
// 2. Floating text. The game runs a map's on-screen pass (map components' OnGUI: spoken spell names, other mods'
//    floating text) only for the map being viewed. For every deck whose ship lies on the viewed map, that pass is now
//    run too, with the deck as the current map and its whole area counted as in view (the text itself is placed by
//    the speaker's drawn position, which the framework already gives on the sea).
// C# 5; built into SeafaringFix.DeckWeapons.dll (see build.sh).
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SeafaringFix.DeckWeapons
{
    public static class DeckLayers
    {
        static FieldInfo vfxPosF, moteYF, gameIdxF, fleckParentF;

        public static void Patch(Harmony h, List<string> notes)
        {
            if (!Vmf.Ready) { notes.Add("deck layers: off"); return; }
            moteYF = AccessTools.Field(typeof(Mote), "yOffset");
            gameIdxF = AccessTools.Field(typeof(Game), "currentMapIndex");
            fleckParentF = AccessTools.Field(typeof(FleckManager), "parent");
            var done = new List<string>();

            // flecks
            MethodInfo fdraw = AccessTools.Method(typeof(FleckStatic), "Draw", new[] { typeof(float), typeof(DrawBatch) });
            MethodInfo fmd = AccessTools.Method(typeof(FleckManager), "FleckManagerDraw");
            if (fdraw != null && fmd != null && fleckParentF != null)
            {
                h.Patch(fmd, new HarmonyMethod(typeof(DeckLayers), "FleckManagerDraw_Pre"));
                h.Patch(fdraw, new HarmonyMethod(typeof(DeckLayers), "FleckDraw_Pre"));
                done.Add("effects");
            }
            // motes
            MethodInfo spawnSetup = AccessTools.Method(typeof(Mote), "SpawnSetup");
            if (spawnSetup != null && moteYF != null)
            {
                h.Patch(spawnSetup, new HarmonyMethod(typeof(DeckLayers), "MoteSpawn_Pre"));
                done.Add("motes");
            }
            // Mana Odyssey
            Type vfx = AccessTools.TypeByName("ManaOdyssey.Vfx.MapComponent_Vfx");
            Type inst = AccessTools.TypeByName("ManaOdyssey.Vfx.VfxInstance");
            if (vfx != null && inst != null)
            {
                vfxPosF = AccessTools.Field(inst, "pos");
                MethodInfo draw = null;
                foreach (MethodInfo m in AccessTools.GetDeclaredMethods(vfx))
                    if (m.Name == "Draw" && m.GetParameters().Length == 2 && m.GetParameters()[0].ParameterType == inst) draw = m;
                if (draw != null && vfxPosF != null)
                {
                    h.Patch(draw, new HarmonyMethod(typeof(DeckLayers), "VfxDraw_Pre"), new HarmonyMethod(typeof(DeckLayers), "VfxDraw_Post"), new HarmonyMethod(typeof(DeckLayers), "VfxDraw_Transpiler"));
                    done.Add("Mana Odyssey layers");
                }
            }
            // floating text
            MethodInfo gui = AccessTools.Method(typeof(MapComponentUtility), "MapComponentOnGUI", new[] { typeof(Map) });
            MethodInfo view = AccessTools.PropertyGetter(typeof(CameraDriver), "CurrentViewRect");
            if (gui != null && view != null && gameIdxF != null)
            {
                h.Patch(gui, null, new HarmonyMethod(typeof(DeckLayers), "Gui_Post"));
                h.Patch(view, null, new HarmonyMethod(typeof(DeckLayers), "View_Post") { priority = Priority.Last });
                done.Add("decks' floating text (spoken spell names) shown");
            }
            notes.Add("drawn on decks: " + string.Join(", ", done.ToArray()));
        }

        // ------------------------------------------------------------------ where ships lie, per map, per frame
        sealed class Hulls { public int frame; public CellRect[] rects; public float[] ys; }
        static readonly Dictionary<int, Hulls> hulls = new Dictionary<int, Hulls>();
        static readonly Hulls none = new Hulls { rects = new CellRect[0], ys = new float[0] };

        // Main thread only.
        static Hulls HullsOn(Map map)
        {
            if (map == null || Vmf.IsDeck(map)) return none;
            int f = Time.frameCount;
            Hulls hs;
            if (hulls.TryGetValue(map.uniqueID, out hs) && hs.frame == f) return hs;
            var rects = new List<CellRect>();
            var ys = new List<float>();
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                Map d = maps[i];
                if (!Vmf.IsDeck(d)) continue;
                Pawn ship = Vmf.VehicleOf(d);
                if (ship == null || !ship.Spawned || ship.Map != map) continue;
                try { rects.Add(ship.OccupiedRect()); ys.Add(ship.DrawPos.y); } catch { }
            }
            hs = new Hulls { frame = f, rects = rects.ToArray(), ys = ys.ToArray() };
            hulls[map.uniqueID] = hs;
            return hs;
        }

        static bool Over(Hulls hs, Vector3 p, out float shipY)
        {
            shipY = 0f;
            if (hs == null) return false;
            CellRect[] r = hs.rects;
            if (r.Length == 0) return false;
            IntVec3 c = p.ToIntVec3();
            for (int i = 0; i < r.Length; i++) if (r[i].Contains(c)) { shipY = hs.ys[i]; return true; }
            return false;
        }

        // The height a deck draws something at, for a thing at sea height y.
        public static float OnDeck(float y, float shipY) { return shipY + y / 39.9999962f + 0.000914634264f; }

        internal static bool ShipYOver(Map map, Vector3 p, out float shipY) { return Over(HullsOn(map), p, out shipY); }

        // ---- flecks (drawing may run on worker threads: they only read the snapshot taken on the main thread)
        static volatile Hulls drawing;
        static void FleckManagerDraw_Pre(FleckManager __instance)
        {
            try { drawing = HullsOn(fleckParentF.GetValue(__instance) as Map); } catch { drawing = null; }
        }
        static void FleckDraw_Pre(ref FleckStatic __instance, ref float altitude)
        {
            Hulls hs = drawing;
            if (hs == null || hs.rects.Length == 0) return;
            try
            {
                float y;
                if (Over(hs, __instance.position.ExactPosition, out y)) altitude = OnDeck(altitude, y);
            }
            catch { }
        }

        // ---- motes
        static void MoteSpawn_Pre(Mote __instance, Map map)
        {
            try
            {
                if (__instance == null || map == null || __instance.def == null) return;
                Vector3 at = __instance.exactPosition;
                if (at == Vector3.zero) return;
                float y;
                if (!ShipYOver(map, at, out y)) return;
                float alt = __instance.def.altitudeLayer.AltitudeFor();
                float off = (float)moteYF.GetValue(__instance);
                moteYF.SetValue(__instance, OnDeck(alt + off, y) - alt);
            }
            catch { }
        }

        // ---- Mana Odyssey: its draw picks layer heights itself (Altitudes.AltitudeFor); over a ship those become deck heights
        static bool vfxLift;
        static float vfxShipY;
        static Vector3 V3(object o)
        {
            if (o is Vector3) return (Vector3)o;
            Type t = o.GetType();
            return new Vector3(Convert.ToSingle(t.GetField("x").GetValue(o)), Convert.ToSingle(t.GetField("y").GetValue(o)), Convert.ToSingle(t.GetField("z").GetValue(o)));
        }
        static void VfxDraw_Pre(MapComponent __instance, object[] __args)
        {
            vfxLift = false;
            try
            {
                object inst = __args == null || __args.Length == 0 ? null : __args[0];
                if (inst == null || __instance == null) return;
                float y;
                if (ShipYOver(__instance.map, V3(vfxPosF.GetValue(inst)), out y)) { vfxLift = true; vfxShipY = y; }
            }
            catch { vfxLift = false; }
        }
        static void VfxDraw_Post() { vfxLift = false; }
        public static float VfxAlt(AltitudeLayer layer)
        {
            float a = Altitudes.AltitudeFor(layer);
            return vfxLift ? OnDeck(a, vfxShipY) : a;
        }
        static IEnumerable<CodeInstruction> VfxDraw_Transpiler(IEnumerable<CodeInstruction> code)
        {
            MethodInfo mine = AccessTools.Method(typeof(DeckLayers), "VfxAlt");
            foreach (CodeInstruction c in code)
            {
                MethodInfo m = c.operand as MethodInfo;
                if ((c.opcode == OpCodes.Call || c.opcode == OpCodes.Callvirt) && m != null && m.Name == "AltitudeFor"
                    && m.DeclaringType != null && m.DeclaringType.FullName == "Verse.Altitudes" && m.GetParameters().Length == 1)
                {
                    c.opcode = OpCodes.Call;
                    c.operand = mine;
                }
                yield return c;
            }
        }

        // ---- floating text from decks
        static bool inGui;
        static Map guiDeck;
        static readonly HashSet<string> guiFailed = new HashSet<string>();

        static void Gui_Post(Map map)
        {
            if (inGui || map == null) return;
            Game g = Current.Game;
            if (g == null) return;
            try { if (Vmf.IsDeck(map)) return; } catch { return; }
            List<Map> maps = Find.Maps;
            object oldIdx = gameIdxF.GetValue(g);
            for (int i = 0; i < maps.Count; i++)
            {
                Map d = maps[i];
                Pawn ship;
                try
                {
                    if (!Vmf.IsDeck(d)) continue;
                    ship = Vmf.VehicleOf(d);
                }
                catch { continue; }
                if (ship == null || !ship.Spawned || ship.Map != map) continue;
                inGui = true;
                guiDeck = d;
                try
                {
                    gameIdxF.SetValue(g, Convert.ChangeType(i, gameIdxF.FieldType));
                    RunDeckGui(d);
                }
                catch { }
                finally
                {
                    try { gameIdxF.SetValue(g, oldIdx); } catch { }
                    guiDeck = null;
                    inGui = false;
                }
            }
        }

        static void RunDeckGui(Map d)
        {
            List<MapComponent> comps = d.components;
            for (int i = 0; i < comps.Count; i++)
            {
                MapComponent c = comps[i];
                if (c == null) continue;
                Type t = c.GetType();
                string asm = t.Assembly.GetName().Name;
                // the game's own and the vehicle frameworks' components are drawn by them already
                if (asm == "Assembly-CSharp" || asm.StartsWith("Vehicle") || asm.StartsWith("SmashTools")) continue;
                try { c.MapComponentOnGUI(); }
                catch (Exception e)
                {
                    if (guiFailed.Add(t.FullName)) Log.Warning("[Seafaring Fix] deck on-screen pass: " + t.FullName + ": " + e.Message);
                }
            }
        }

        static void View_Post(ref CellRect __result)
        {
            Map d = guiDeck;
            if (d != null) __result = CellRect.WholeMap(d);
        }
    }
}
