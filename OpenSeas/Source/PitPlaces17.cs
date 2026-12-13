using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 16 of the perfect cesspit: the drowned observatory, which was one great empty circle with three hundred
// telescopes scattered over it and nothing for them to look at. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // The twelve constellations in the floor (PitStars.Constellations, the same order), each as strokes of points in a
        // box about twelve across: what a diver at a telescope is charting.
        static readonly int[][][] FloorConstellations =
        {
            new[] { new[] { -4, -3, 3, -3, 3, 2, -4, 2, -4, -3 }, new[] { 3, 0, 6, 3 }, new[] { -2, 2, 0, 5, 2, 2 } },                    // the Kettle
            new[] { new[] { 0, 5, 0, 1, 0, -3 }, new[] { -4, 3, 0, 1, 4, 3 }, new[] { -3, -6, 0, -3, 3, -6 } },                           // the Little Diver
            new[] { new[] { -3, -6, -3, 6 }, new[] { 1, -6, 1, 6 }, new[] { -3, -2, 1, -2 }, new[] { -3, 2, 1, 2 }, new[] { 4, -5, 6, -1, 4, 3, 6, 6 } }, // the Eel and Ladder
            new[] { new[] { 0, 6, 0, 3 }, new[] { -3, 3, 3, 3, 2, -2, -2, -2, -3, 3 }, new[] { -2, -2, -3, -6 }, new[] { 2, -2, 3, -6 }, new[] { 3, 1, 6, 3 } }, // the Drowned Cook
            new[] { new[] { 0, 6, 0, 4 }, new[] { -2, 4, 2, 4, 3, 0, 2, -4, -2, -4, -3, 0, -2, 4 }, new[] { 0, 1, 0, -1 } },              // the Lantern
            new[] { new[] { -4, 5, -4, -4 }, new[] { -6, 3, -2, 3 }, new[] { -7, -2, -4, -5, -1, -2 }, new[] { 4, 5, 4, -4 }, new[] { 2, 3, 6, 3 }, new[] { 1, -2, 4, -5, 7, -2 } }, // the Two Anchors
            new[] { new[] { -7, 0, -4, 3, 1, 3, 5, 1, 7, -1, 5, -3, -4, -3, -7, 0 }, new[] { 5, 1, 7, 4 }, new[] { -2, 5, -1, 7 } },     // the Sleeping Whale
            new[] { new[] { -3, -5, 3, -5, 4, 0 }, new[] { -3, -5, -5, 1 }, new[] { -2, -1, -2, 6 }, new[] { 0, -1, 0, 7 }, new[] { 2, -1, 2, 6 }, new[] { 4, 0, 4, 4 } }, // the Open Hand
            new[] { new[] { -5, -2, 5, -2 }, new[] { -5, -2, -5, 3, -2, 0, 0, 5, 2, 0, 5, 3, 5, -2 } },                                  // the Crab's Crown
            new[] { new[] { -3, -6, 3, -6, 3, 0, 5, 4 }, new[] { 3, 0, 2, 6 }, new[] { 1, 0, 0, 7 }, new[] { -1, 0, -2, 6 }, new[] { -3, -6, -3, 0, -5, 3 } }, // the Lost Glove
            new[] { new[] { 0, 7, 0, 5 }, new[] { -2, 5, 2, 5, 3, 0, 5, -4, -5, -4, -3, 0, -2, 5 }, new[] { 0, -4, 0, -6 } },             // the Bell
            new[] { new[] { -6, 6, 1, -1 }, new[] { 1, -1, 1, -4, 4, -6, 7, -4, 7, -1, 4, 1, 1, -1 } },                                   // the Ladle
        };

        // THE DROWNED OBSERVATORY. "A great round hall under a dome that opens on nothing, and everywhere brass telescopes on
        // tripods, all of them pointing down, at the floor: dark slate set with points of light, in patterns, like a night
        // sky seen from above ... The lights are brighter at night."
        //  - the hole is under the eye of the dome, a ring of pillars round it;
        //  - the slate floor (PitStars needs it underfoot) set with points of light (OS_PitFeature_FloorStar: faint by day,
        //    bright at night, PitNightShift), scattered, and drawn into the twelve constellations PitStars has a diver
        //    chart, in a ring round the eye, each with its telescopes gathered round it on their platforms, pointing in;
        //  - round the hall, under the rim of the dome, the ring of rooms: the library, the chart rooms, the orrery rooms,
        //    their doors onto the hall, and four vestibules through to the outside.
        static void StarsLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.04f);
            int mx = p.mid.x, mz = p.mid.z;
            TerrainDef slate = p.main, tile = p.hi, dark = p.lo;
            ThingDef scope = F(PitStars.ScopeDef), star = F("FloorStar"), shelf = F("Bookshelf"), desk = F("ReadingDesk"),
                books = F("FallenBooks"), charts = F("StarChartDrawers") ?? F("ChartChest"), orrery = F("Orrery");
            float big = Mathf.Min(p.Reach - 2f, Mathf.Min(p.W, p.H) / 2f - 13f), rIn = big - Mathf.Clamp(big * 0.15f, 10f, 17f);
            float K = p.keep;
            Func<IntVec3, float> D = delegate(IntVec3 c) { return (p.V(c) - p.MidV).magnitude; };
            Func<float, Vector3> Dir = delegate(float deg) { float r = deg * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r)); };
            Func<IntVec3, float> Ang = delegate(IntVec3 c) { Vector3 v = p.V(c) - p.MidV; return (Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg + 360f) % 360f; };
            CellRect all = Span(mx - (int)big - 2, mz - (int)big - 2, mx + (int)big + 2, mz + (int)big + 2);
            // the hall's slate, the ring of rooms' tiles, their walls
            foreach (IntVec3 c in all)
            {
                if (!p.In(c) || p.Middle(c)) continue;
                float d = D(c), a = Ang(c);
                if (d > big + 0.5f) continue;
                bool entrance = false, door = false;
                for (int k = 0; k < 12; k++)
                {
                    float off = Mathf.Abs(Mathf.DeltaAngle(a, k * 30f)) * Mathf.Deg2Rad * d;
                    if (off < 1.6f) { door = true; if (k % 3 == 0) entrance = true; }
                }
                if (d > big - 0.5f) { if (!entrance) p.Wall(c); continue; }
                if (d > rIn - 0.5f && d < rIn + 0.5f) { if (!door) p.Wall(c); continue; }
                p.Floor(c, d > rIn ? tile : slate);
            }
            // the partitions between the rooms
            for (int k = 0; k < 12; k++)
            {
                Vector3 dir = Dir(k * 30f + 15f);
                for (float r = rIn; r < big; r += 0.6f) p.Wall((p.MidV + dir * r).ToIntVec3());
            }
            // the rooms: four vestibules through to the outside, and between them the library, chart rooms and orrery rooms
            for (int k = 0; k < 12; k++)
            {
                float a0 = k * 30f;
                if (k % 3 == 0)
                {
                    foreach (float side in new[] { -7f, 7f }) Post(p, (p.MidV + Dir(a0 + side * 60f / (rIn + big)) * ((rIn + big) / 2f)).ToIntVec3());
                    continue;
                }
                int kind = k % 3 == 1 ? 0 : (k / 3) % 2 == 0 ? 1 : 2;    // 0 library, 1 chart room, 2 orrery room
                float rb = big - 1.6f;                                     // against the outer wall
                for (float a = a0 - 13f; a <= a0 + 13f; a += 120f / big)
                {
                    IntVec3 c = (p.MidV + Dir(a) * rb).ToIntVec3();
                    if (kind == 0) Most(p, shelf, c.x, c.z, 0.9f);
                    else if (kind == 1) Most(p, charts, c.x, c.z, 0.7f);
                    else Most(p, shelf, c.x, c.z, 0.35f);
                }
                IntVec3 mid = (p.MidV + Dir(a0) * ((rIn + big) / 2f)).ToIntVec3();
                if (kind == 2) { Put(p, orrery, mid.x, mid.z); Most(p, desk, mid.x + 3, mid.z, 0.6f); }
                // (round 108) the chart rooms' chart table, toward the hall from the desks; the orrery rooms' chairs round the
                // orrery, for the lectures
                if (kind == 1) PutBig(p, F("StarChartTable"), (p.MidV + Dir(a0) * ((rIn + big) / 2f - 5f)).ToIntVec3());
                if (kind == 2) for (int sc = 0; sc < 6; sc++) { IntVec3 ch = (p.V(mid) + Dir(a0 + 30f + sc * 60f) * 4f).ToIntVec3(); Most(p, F("BentwoodChair"), ch.x, ch.z, 0.8f); }
                else
                {
                    for (int dx = -4; dx <= 4; dx += 4) Most(p, desk, mid.x + dx, mid.z, 0.8f);
                    if (kind == 0 && Chance(0.5f)) Put(p, books, mid.x, mid.z + 3);
                }
            }

            // ---- the hall: the eye of the dome over the hole
            p.Ring(p.MidV, K + 2.5f, 0, 0f, delegate(IntVec3 q) { if (!p.Solid(q)) p.Floor(q, tile); });
            p.Ring(p.MidV, K + 3.5f, 0, 0f, delegate(IntVec3 q) { if (!p.Solid(q)) p.Floor(q, dark); });
            for (float a = 0f; a < 360f; a += 30f) Post(p, At(p, a + 15f, K + 5f));

            // the twelve constellations in a ring round the eye, each with its telescopes
            float rc = (K + 8f + rIn - 6f) / 2f;
            float s = Mathf.Clamp(rc * 0.52f / 15f, 0.7f, 1.5f);
            HashSet<IntVec3> lit = new HashSet<IntVec3>();
            for (int k = 0; k < 12; k++)
            {
                float a = k * 30f + 15f;
                Vector3 at = p.MidV + Dir(a) * rc;
                // turned to face the eye, the way a sky chart is laid round its pole
                float th = (a + 180f) * Mathf.Deg2Rad, cs = Mathf.Cos(th), sn = Mathf.Sin(th);
                foreach (int[] stroke in FloorConstellations[k])
                {
                    Vector3 last = Vector3.zero; bool first = true;
                    for (int i = 0; i + 1 < stroke.Length; i += 2)
                    {
                        float lx = stroke[i] * s, lz = stroke[i + 1] * s;
                        Vector3 v = at + new Vector3(lx * cs + lz * sn, 0f, -lx * sn + lz * cs);
                        if (!first) Strip(p, last, v, 0.6f, tile);
                        lit.Add(v.ToIntVec3());
                        last = v; first = false;
                    }
                }
                // its telescopes round it on their platforms
                int n = 5;
                for (int t = 0; t < n; t++)
                {
                    IntVec3 c = (at + Dir(t * 360f / n + a) * (9.5f * s)).ToIntVec3();
                    if (!Free(p, c) || D(c) < K + 7f || D(c) > rIn - 3f) continue;
                    Pad(p, p.V(c), 1.2f, tile);
                    Put(p, scope, c.x, c.z);
                }
            }
            // and the sky's other stars, faint, everywhere
            for (int i = 0; i < 260; i++)
            {
                IntVec3 c = (p.MidV + Dir(Rand.Range(0f, 360f)) * Rand.Range(K + 7f, rIn - 2f)).ToIntVec3();
                if (p.map.terrainGrid.TerrainAt(c) == slate) lit.Add(c);
            }
            foreach (IntVec3 c in lit) if (p.In(c) && !p.Middle(c) && c.GetEdifice(p.map) == null && star != null) GenSpawn.Spawn(star, c, p.map);
            // a few telescopes out on their own across the floor
            for (int i = 0; i < 24; i++)
            {
                IntVec3 c = (p.MidV + Dir(Rand.Range(0f, 360f)) * Rand.Range(K + 10f, rIn - 4f)).ToIntVec3();
                if (!Free(p, c) || lit.Contains(c)) continue;
                Pad(p, p.V(c), 1.2f, tile);
                Put(p, scope, c.x, c.z);
            }

            ClearDoors(p);
            p.Rim(3f);
            // a paved walk round the outside, so the cave's edge cannot close the ways in
            foreach (IntVec3 c in all)
            {
                float d = D(c);
                if (d <= big + 0.5f || d > big + 3.5f || !p.In(c)) continue;
                p.Clear(c); p.Floor(c, tile);
            }

            // Round 457: the floor between. Round the telescopes, what came off them when they were turned down:
            // eyepieces, caps, curved shards of lens. In the ring of rooms, the glass plates the sky was taken on, fanned
            // out of their sleeves. Out on the hall's slate, the astronomers' reckonings in chalk, half trodden out. And
            // outside, round the walls, the copper sheathing come off the dome. Never on a star's cell (they are lit), near the middle, or crowding what is up
            ThingDef shardsD = F("LensShards"), platesD = F("StarPlates"), chalkD = F("ChalkSums"), sheetsD = F("DomeSheets");
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f) || lit.Contains(c) || (D(c) > big - 1f && D(c) < big + 4f)) continue;
                    bool byScope = false;
                    for (int dx = -3; dx <= 3 && !byScope; dx++)
                        for (int dz = -3; dz <= 3 && !byScope; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (q.InBounds(p.map) && q.GetEdifice(p.map) != null && q.GetEdifice(p.map).def == scope) byScope = true;
                        }
                    TerrainDef t = c.GetTerrain(p.map);
                    ThingDef what = null;
                    if (D(c) >= big + 4f) { if (Chance(0.28f + 0.3f * Mathf.Clamp01((D(c) - big - 4f) / 30f))) what = sheetsD; }
                    else if (byScope) { if (Chance(0.5f)) what = shardsD; }
                    else if (D(c) > rIn + 0.5f) { if (Chance(0.4f)) what = platesD; }
                    else if (t == slate) { if (Chance(0.3f)) what = chalkD; }
                    else if (Chance(0.15f)) what = shardsD;
                    if (what == null) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            Unshut(p);
        }
    }
}
