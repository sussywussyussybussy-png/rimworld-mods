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
        class Track
        {
            public Vector3 last, vel, dir; public bool has; public float seen;
            public bool[] mask; public int mw, mh, maskAt = -99999; public CellRect area; public bool boxy;
        }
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
                // The hull's size as it stands facing north (Vehicle Framework's way): x across, z along the heading.
                // It used to take the longer side as the length whatever the facing, so a wide raft heading north (11
                // across, 3 deep) broke the water as an 11-long pointed hull sticking out of it (the user, 11 Dec).
                IntVec2 size = ship.def.size;
                float len = size.z, wid = size.x;
                // A built raft or barge (a deck of Vehicle Map Framework): the water breaks along the deck's own edge.
                Map deck = Decks.DeckOf(ship);
                if (deck != null && Deck(t, deck, ship, len, wid))
                {
                    Vector3 mid = pos;
                    try
                    {
                        Vector3 c = new Vector3(t.area.minX + t.area.Width * 0.5f, 0f, t.area.minZ + t.area.Height * 0.5f);
                        mid = Decks.ToSea(deck, c); mid.y = 0f;
                        if ((mid - pos).sqrMagnitude > 25f * 25f) mid = pos;
                    }
                    catch (Exception) { mid = pos; }
                    WaterBreak.CutCells(map, ship.thingIDNumber, mid, t.dir, t.mask, t.mw, t.mh, 1f, 1f, yWater);
                }
                else if (Boxy(ship, len, wid))
                    // a raft or barge: a blunt, square-ended waterline the shape of the deck
                    WaterBreak.Cut(map, ship.thingIDNumber, pos, t.dir, len * 0.5f, len * 0.5f, wid * 0.5f, 6f, 6f, 1f, 1f, yWater);
                else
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

        // The deck's cells (rebuilt every few seconds, as it may be built on), and whether it is boxy enough to break
        // the water along them: a raft or barge, not a pointed hull (that keeps its smooth stem).
        static bool Deck(Track t, Map deck, Pawn ship, float len, float wid)
        {
            if (Time.frameCount - t.maskAt < 240) return t.boxy && t.mask != null;
            t.maskAt = Time.frameCount;
            try
            {
                CellRect a = Decks.Area(deck);
                int w = a.Width, h = a.Height, n = 0;
                if (w < 1 || h < 1 || w * h > 4096) { t.mask = null; return false; }
                bool[] m = new bool[w * h];
                int minX = w, maxX = -1, minZ = h, maxZ = -1;
                for (int z = 0; z < h; z++)
                    for (int x = 0; x < w; x++)
                    {
                        TerrainDef td = deck.terrainGrid.TerrainAt(new IntVec3(a.minX + x, 0, a.minZ + z));
                        if (td == null || td.defName == "VMF_ImpassableFloor") continue;
                        m[z * w + x] = true; n++;
                        if (x < minX) minX = x; if (x > maxX) maxX = x; if (z < minZ) minZ = z; if (z > maxZ) maxZ = z;
                    }
                if (n == 0) { t.mask = null; return false; }
                // just the hull's own bounds
                int cw = maxX - minX + 1, ch = maxZ - minZ + 1;
                bool[] cm = new bool[cw * ch];
                for (int z = 0; z < ch; z++) for (int x = 0; x < cw; x++) cm[z * cw + x] = m[(z + minZ) * w + x + minX];
                t.mask = cm; t.mw = cw; t.mh = ch; t.area = new CellRect(a.minX + minX, a.minZ + minZ, cw, ch);
                float fill = n / (float)(cw * ch);
                t.boxy = fill >= 0.85f || Boxy(ship, len, wid);
            }
            catch (Exception) { t.mask = null; t.boxy = false; }
            return t.boxy && t.mask != null;
        }

        // A raft, a barge, or anything no longer than it is wide: no stem to part the water.
        static bool Boxy(Pawn ship, float len, float wid)
        {
            if (len <= wid * 1.2f) return true;
            string n = ((ship.def.defName ?? "") + " " + (ship.def.label ?? "")).ToLowerInvariant();
            return n.Contains("raft") || n.Contains("barge") || n.Contains("pontoon");
        }
    }
}
