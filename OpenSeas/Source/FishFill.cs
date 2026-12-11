using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

// FISH AT THEIR TRUE SIZE (the user, 9 Dec: "Guinea fowls are as tiny as insects and even supposedly big fish are
// only 1x1 hitboxed").
//
//  - SCALE. Each creature's picture is drawn with a lot of empty canvas round it, and how much varies from 16% of the
//    canvas to all of it, so a drawSize meant as the creature's size drew it a third as big, or less. FishFillData
//    holds each picture's measured share (the largest over its views), and the drawSize is now the trait's draw
//    (the creature's intended size in cells) over that share, so the creature itself spans Fill of its draw.
//  - BODY. A creature that comes out more than BigFrom cells long or wide is entered in every cell its picture
//    covers (ThingGrid.RegisterInCell, the way the anomalies' big bodies are): clicking any part of it selects it,
//    shots that cross it can hit it, and other pawns treat it as in their way. The footprint is an ellipse of its
//    drawn extent for the way it faces (east and west: the east view; north and south: the north view), a little
//    inside the outline, kept up every 15 ticks and taken out of the grid when it leaves the map or dies.
//
// Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class FishFill
    {
        public const float Fill = 0.9f;         // the creature spans this much of its draw
        public const float BigFrom = 1.6f;      // cells: past this it gets a body of more than one cell
        public const float MinShown = 0.55f;    // cells: nothing comes out smaller than a rat
        const float Inset = 0.8f;               // the footprint sits a little inside the outline

        static float[] Of(string defName)
        {
            float[] e;
            return defName != null && table.TryGetValue(defName, out e) && e[0] > 0.05f ? e : null;
        }

        // How much of its picture's width a creature takes up, side on (the stuffed fish display, PitFishMount.cs).
        public static float Share(string defName)
        {
            float[] e = Of(defName);
            return e == null ? Fill : e[0];
        }

        // The drawSize for a creature whose intended size is `draw` cells.
        public static float DrawSize(string defName, float draw)
        {
            float[] e = Of(defName);
            return e == null ? draw : Mathf.Max(draw * Fill, MinShown) / e[0];
        }

        // Half the drawn extent (x along the map's x, z along its z) for the way it faces; zero if it is small.
        static readonly Dictionary<ThingDef, Vector4> halves = new Dictionary<ThingDef, Vector4>();
        public static Vector2 Half(Pawn p)
        {
            Vector4 h;
            if (!halves.TryGetValue(p.def, out h))
            {
                h = Vector4.zero;
                FishInfo info = FishKinds.OfRace(p.def);
                float[] e = info == null || info.fish == null ? null : Of(info.fish.defName);
                if (e != null && info.known)
                {
                    float d = DrawSize(info.fish.defName, info.draw);
                    h = new Vector4(d * e[1], d * e[2], d * e[3], d * e[4]) * 0.5f * Inset;
                    if (Mathf.Max(h.x, h.y, Mathf.Max(h.z, h.w)) * 2f / Inset < BigFrom) h = Vector4.zero;
                }
                halves[p.def] = h;
            }
            if (h == Vector4.zero) return Vector2.zero;
            return p.Rotation.IsHorizontal ? new Vector2(h.x, h.y) : new Vector2(h.z, h.w);
        }
    }

    public class MapComponent_FishBodies : MapComponent
    {
        static Action<ThingGrid, Thing, IntVec3> regIn, deregIn;
        readonly Dictionary<Pawn, List<IntVec3>> held = new Dictionary<Pawn, List<IntVec3>>();
        readonly Dictionary<Pawn, int> heldKey = new Dictionary<Pawn, int>();
        static readonly List<Pawn> gone = new List<Pawn>();

        public MapComponent_FishBodies(Map map) : base(map) { }

        static bool Methods()
        {
            if (regIn != null) return true;
            try
            {
                regIn = AccessTools.MethodDelegate<Action<ThingGrid, Thing, IntVec3>>(AccessTools.Method(typeof(ThingGrid), "RegisterInCell"));
                deregIn = AccessTools.MethodDelegate<Action<ThingGrid, Thing, IntVec3>>(AccessTools.Method(typeof(ThingGrid), "DeregisterInCell"));
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] big fish bodies: " + e, 81229111); }
            return regIn != null && deregIn != null;
        }

        public static MapComponent_FishBodies Of(Map m) { return m == null ? null : m.GetComponent<MapComponent_FishBodies>(); }

        public override void MapComponentTick()
        {
            if (Find.TickManager.TicksGame % 15 != 4 || !Methods()) return;
            try
            {
                IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++)
                {
                    FishPawn f = all[i] as FishPawn;
                    if (f == null || f.Dead) continue;
                    Vector2 half = FishFill.Half(f);
                    if (half == Vector2.zero) continue;
                    int key = f.Position.GetHashCode() * 31 + f.Rotation.AsInt;
                    int was;
                    if (heldKey.TryGetValue(f, out was) && was == key) continue;
                    Leave(f);
                    Enter(f, half);
                    heldKey[f] = key;
                }
                gone.Clear();
                foreach (Pawn p in held.Keys) if (!p.Spawned || p.Dead || p.Map != map) gone.Add(p);
                for (int i = 0; i < gone.Count; i++) Leave(gone[i]);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] big fish bodies: " + e, 81229112); }
        }

        void Enter(Pawn f, Vector2 half)
        {
            List<IntVec3> cells = new List<IntVec3>();
            int rx = Mathf.CeilToInt(half.x), rz = Mathf.CeilToInt(half.y);
            IntVec3 o = f.Position;
            for (int dz = -rz; dz <= rz; dz++)
                for (int dx = -rx; dx <= rx; dx++)
                {
                    if (dx == 0 && dz == 0) continue;
                    float ex = half.x < 0.5f ? (dx == 0 ? 0f : 2f) : dx / half.x, ez = half.y < 0.5f ? (dz == 0 ? 0f : 2f) : dz / half.y;
                    if (ex * ex + ez * ez > 1f) continue;
                    IntVec3 c = o + new IntVec3(dx, 0, dz);
                    if (!c.InBounds(map)) continue;
                    regIn(map.thingGrid, f, c);
                    cells.Add(c);
                }
            held[f] = cells;
        }

        public void Leave(Pawn f)
        {
            List<IntVec3> cells;
            if (held.TryGetValue(f, out cells))
            {
                if (Methods())
                    for (int i = 0; i < cells.Count; i++)
                        if (cells[i].InBounds(map)) { try { deregIn(map.thingGrid, f, cells[i]); } catch (Exception) { } }
                held.Remove(f);
            }
            heldKey.Remove(f);
        }
    }

    // Out of the grid before it leaves the map (dying, despawning, going down a hole).

    public static class Patch_FishBodyDeSpawn
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            h.Patch(AccessTools.Method(typeof(Pawn), "DeSpawn"), new HarmonyMethod(typeof(Patch_FishBodyDeSpawn), "Prefix"));
        }

        public static void Prefix(Pawn __instance)
        {
            if (!(__instance is FishPawn) || !__instance.Spawned) return;
            try
            {
                MapComponent_FishBodies b = MapComponent_FishBodies.Of(__instance.Map);
                if (b != null) b.Leave(__instance);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] big fish bodies, leaving: " + e, 81229113); }
        }
    }
}
