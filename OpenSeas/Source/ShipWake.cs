// Ships break the water as they sail. Every vessel afloat on the sea (the colony's, pirates', traders', anyone's, the
// Map Vehicles hulls and the Age of Sail ships alike) reports its hull to WaterBreak each frame: white water piles
// against its bow and pours back along its sides as fast as it goes, a churned wake is left on the sea behind it, the
// two arms of the V peel off its shoulders, and at speed its stem throws spray. At rest only a little water laps at
// it. A ship shoved, sliding or charging throws the same water. This also moves the whole of WaterBreak on once a
// frame (the Feeder and the Devil Whale report to it too). C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class ShipWake
    {
        class Track { public Vector3 last, vel, dir; public bool has; public float seen; }
        static readonly Dictionary<int, Track> tracks = new Dictionary<int, Track>();
        static Map lastMap;
        static int lastFrame = -1;
        static float lastReal;

        // Every frame, for the sea being looked at.
        public static void Draw(Map map)
        {
            if (map == null || Decks.IsDeck(map) || RimWorld.Planet.WorldRendererUtility.WorldRendered) return;
            if (Time.frameCount == lastFrame) return;
            lastFrame = Time.frameCount;
            float real = Time.realtimeSinceStartup;
            float dt = Mathf.Min(Mathf.Max(0f, real - lastReal), 0.1f);
            lastReal = real;
            float gdt = Find.TickManager.Paused ? 0f : dt * Find.TickManager.TickRateMultiplier;
            if (map != lastMap) { lastMap = map; tracks.Clear(); }
            float yWater = AltitudeLayer.TerrainScatter.AltitudeFor() + 0.0068f;

            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn ship = pawns[i];
                if (ship.Map != map || !Mover.IsVehicle(ship) || !ShipPhysics.Afloat(ship)) continue;      // (the list holds what stands on ships' decks too)
                Track t;
                if (!tracks.TryGetValue(ship.thingIDNumber, out t)) { t = new Track(); tracks[ship.thingIDNumber] = t; }
                Vector3 pos = ship.DrawPos; pos.y = 0f;
                if (!t.has) { t.has = true; t.last = pos; t.dir = Vector3.forward; }
                t.seen = real;
                if (gdt > 0.0001f)
                {
                    Vector3 d = pos - t.last;
                    t.vel = d.magnitude > 3f ? Vector3.zero : Vector3.Lerp(t.vel, d / gdt, Mathf.Clamp01(dt * 6f));
                    t.last = pos;
                }
                // which way the hull points: as drawn, or failing that the way it is going
                float ang, shown;
                if (OceanOverhaulShips.ShownHeading(ship, out shown)) ang = shown;      // smooth-turned: exactly as it is drawn
                else ang = ShipHeading.DrawnAngle(ship);
                if (!float.IsNaN(ang)) t.dir = new Vector3(Mathf.Sin(ang * Mathf.Deg2Rad), 0f, Mathf.Cos(ang * Mathf.Deg2Rad));
                else if (t.vel.sqrMagnitude > 0.04f) t.dir = t.vel.normalized;
                IntVec2 size = ship.def.size;
                float len = Mathf.Max(size.x, size.z), wid = Mathf.Min(size.x, size.z);
                // a hull: pointed at the stem, fuller at the stern
                WaterBreak.Cut(map, ship.thingIDNumber, pos, t.dir, len * 0.5f, len * 0.46f, wid * 0.5f, 1.45f, 2.6f, 1f, 1f, yWater);
            }
            WaterBreak.Frame(map);

            // forget ships that are gone
            if (Time.frameCount % 300 == 0 && tracks.Count > 0)
            {
                List<int> gone = null;
                foreach (KeyValuePair<int, Track> kv in tracks) if (real - kv.Value.seen > 5f) (gone ?? (gone = new List<int>())).Add(kv.Key);
                if (gone != null) foreach (int id in gone) tracks.Remove(id);
            }
        }
    }
}
