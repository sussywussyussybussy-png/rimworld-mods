using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Noise;

// THE NATURAL PLACES, round H: each of sixteen strange places below the shelf has a shape of its own and the set pieces
// its description promises, so that a diver who has read it knows the place at a glance:
//   Curtain     the glowing curtain: open black water hung with long swaying curtains of living chains
//   BrineLake   the brine lake: a lake on the floor with its own shore, salt crust and shingle, a jetty, the pickled
//   Kraken      the kraken's garden: tentacles thick as trees curling up out of dark holes in the floor
//   Pearl       the pearl beds: open giant clams in rows in beds on pale sand, lanes between
//   Mirror      the mirror floor: one great still mirror, everything on it exactly mirrored, ripples round the hole
//   Prism       the prism caves: faceted crystal chambers and straight tunnels in solid stone, striped like a rainbow
//   Fossil      the fossil bed: strata in bands, scarps with fossil slabs in their faces, a great skeleton in the stone
//   Starfall    the fallen stars: a few great impacts with silver rays, grazing gouges, a strewn field
//   Unbottom    the unbottom: black stone plates split by cracks of dark water, false holes going down
//   Leviathan   the leviathan's road: a worn trench across the whole layer, banks of stone, carcasses either side
//   Hollow      the hollow moon: craters of every size, dark seas, shadows all on one side
//   Maw         the black maw: rows of great teeth in rings round the throat, gums between
//   DrownedSky  the drowned sky: cloud banks with their shadows, rain falling from them, a rainbow, kites come down
//   Heart       the beating heart: four chambers with their valves round the hole, vessels branching out to the edges
//   Eye         the open eye: the almond of the eye, its iris and pupil round the hole, lids and fans of lashes
//   Underside   the upside-down sea: the bright rippling surface seen from below, boats' bottoms floating on it
// Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // ---------------------------------------------------------------- small helpers (round H)
        static float H_Dot(Vector3 a, Vector3 b) { return a.x * b.x + a.z * b.z; }
        static void H_Floor(PitPlan p, IntVec3 c, TerrainDef t) { if (c.InBounds(p.map) && !p.Solid(c) && !p.Middle(c)) p.Floor(c, t); }
        static void H_Put(PitPlan p, ThingDef d, Vector3 v) { IntVec3 c = v.ToIntVec3(); Put(p, d, c.x, c.z); }
        static void H_AllFloor(PitPlan p, TerrainDef t) { foreach (IntVec3 c in p.map.AllCells) p.Floor(c, t); }
        static Vector3 H_Spot(PitPlan p, float fromMid, float margin, List<Vector3> apart, float gap)
        {
            for (int t = 0; t < 60; t++)
            {
                Vector3 v = new Vector3(Rand.Range(margin, p.W - margin), 0f, Rand.Range(margin, p.H - margin));
                if ((v - p.MidV).magnitude < fromMid) continue;
                bool near = false;
                if (apart != null) for (int i = 0; i < apart.Count; i++) if ((apart[i] - v).magnitude < gap) { near = true; break; }
                if (near) continue;
                return v;
            }
            return new Vector3(-1f, 0f, -1f);
        }
        static bool H_Ok(PitPlan p, Vector3 v) { return v.x >= 0f; }

        // ---------------------------------------------------------------- the glowing curtain
        static void CurtainLayout(PitPlan p)
        {
            p.ownExtras = true;
            H_AllFloor(p, p.main);
            ThingDef chain = F("Siphon");
            List<IntVec3> under = new List<IntVec3>();
            List<IntVec3> partings = new List<IntVec3>(), floats = new List<IntVec3>();      // round 577: parting ends in pairs
            IntVec3 gapFrom = IntVec3.Invalid;
            int lines = 8;
            int floatA = Rand.Range(0, lines), floatB = Chance(0.5f) ? Rand.Range(0, lines) : -1;
            for (int i = 0; i < lines; i++)
            {
                float z0 = 18f + i * (p.H - 36f) / (lines - 1) + Rand.Range(-5f, 5f);
                float amp = Rand.Range(5f, 13f), wave = Rand.Range(45f, 95f), ph = Rand.Range(0f, 6.3f);
                float nextGap = Rand.Range(8f, 30f);
                bool inGap = false;
                int fx = i == floatA || i == floatB ? Rand.RangeInclusive(22, Mathf.Max(23, p.W - 22)) : -99;
                for (int x = 5; x < p.W - 5; x++)
                {
                    float z = z0 + amp * Mathf.Sin(x / wave * 6.283f + ph);
                    IntVec3 c = new IntVec3(x, 0, Mathf.FloorToInt(z));
                    // the light that falls from it: a soft band of the paler silt under each curtain
                    for (int k = 1; k <= 4; k++) if (Chance(0.75f - k * 0.15f)) H_Floor(p, c + new IntVec3(0, 0, -k), p.hi);
                    if (Mathf.Abs(x - fx) <= 2 && !c.InHorDistOf(p.mid, p.keep + 8f)) { if (x == fx) floats.Add(c); continue; }      // (round 577) where the float hangs in the line
                    if (x > nextGap)      // a parting; (round 577) its two ends are marked
                    {
                        if (!inGap) { inGap = true; gapFrom = c; }
                        if (x > nextGap + Rand.Range(4, 7)) { nextGap = x + Rand.Range(18f, 40f); inGap = false; partings.Add(gapFrom); partings.Add(c); }
                        continue;
                    }
                    if (c.InHorDistOf(p.mid, p.keep + 5f)) continue;
                    if (x % 2 == 0 && Chance(0.88f)) { Put(p, chain, c.x, c.z); if (x % 10 == 0) under.Add(c + new IntVec3(0, 0, -2)); }
                    // a fainter fold behind it
                    IntVec3 b = new IntVec3(x, 0, Mathf.FloorToInt(z + 3f + amp * 0.2f * Mathf.Sin(x / wave * 12.566f)));
                    if (x % 3 == 0 && Chance(0.3f) && !b.InHorDistOf(p.mid, p.keep + 5f)) Put(p, chain, b.x, b.z);
                }
            }
            // where a chain has come down: coiled on the floor in a heap, its light going out
            for (int k = 0; k < 3; k++)
            {
                Vector3 at = PlaceSpot(p, 20, 20f);
                Pad(p, at, 4f, p.lo);
                for (float a = 0f; a < 900f; a += 40f) H_Put(p, chain, at + Vector3Utility.FromAngleFlat(a) * (0.6f + a / 300f));
            }
            for (int k = 0; k < 10; k++) { Vector3 at = PlaceSpot(p, 14, 12f); p.Disc(at, Rand.Range(0.8f, 2f), delegate(IntVec3 c) { p.Rock(c); }); }
            Unshut(p);
            p.Rim(3f);
            // (round 577) the floats the curtains hang from: one or two come down so low they rest in the line itself,
            // great bladders of gas, glowing; and at both ends of every parting, a pair of cork floats tied to the last
            // links by divers, so the way through can be found again
            ThingDef floatD = F("GreatFloat"), partD = F("PartingFloats");
            foreach (IntVec3 c in floats)
            {
                if (floatD == null || !G_Room(p, floatD, c, 0)) continue;
                bool clear = true;
                foreach (IntVec3 q in GenAdj.OccupiedRect(c, Rot4.North, floatD.size)) if (q.GetEdifice(p.map) != null) clear = false;
                if (clear) Put(p, floatD, c.x, c.z);
            }
            for (int k = 0; k + 1 < partings.Count; k += 2)      // a quarter of the partings, both ends
            {
                if (partD == null || !Chance(0.25f)) continue;
                for (int e = 0; e < 2; e++)
                {
                    IntVec3 c = partings[k + e];
                    if (c.InHorDistOf(p.mid, p.keep + 6f) || !Free(p, c) || p.Middle(c) || !G_Joined(p, c, 40)) continue;
                    Put(p, partD, c.x, c.z);
                }
            }
            // (round 181) what sank from the ships far above and came down through the curtain: a crate with a length of the
            // chain still wound round it, lying under the curtain it came through, and its bottles spilled round it
            ThingDef crate = F("CaughtCrate"), bottles = F("CrustedBottles");
            under.Shuffle();
            int crates = Rand.RangeInclusive(3, 5);
            // (round 577) and one or two who came through a parting as it closed: a diving suit wound in the chain,
            // hanging just under the curtain
            ThingDef caught = F("CaughtDiver");
            int divers = Chance(0.6f) ? 2 : 1;
            foreach (IntVec3 c0 in under)
            {
                if (divers <= 0 || caught == null) break;
                IntVec3 c = c0 + new IntVec3(0, 0, 1);
                if (c.InHorDistOf(p.mid, p.keep + 10f) || !G_Room(p, caught, c, 0) || c.GetEdifice(p.map) != null || !G_Joined(p, c, 60)) continue;
                Put(p, caught, c.x, c.z); divers--;
            }
            foreach (IntVec3 c in under)
            {
                if (crates <= 0) break;
                if (c.InHorDistOf(p.mid, p.keep + 8f) || !G_Room(p, crate, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, crate, c.x, c.z);
                crates--;
                int n = Rand.RangeInclusive(1, 2);
                for (int t = 0; t < 12 && n > 0; t++)
                {
                    IntVec3 b2 = c + new IntVec3(Rand.RangeInclusive(-3, 3), 0, Rand.RangeInclusive(-3, 1));
                    if (b2.InHorDistOf(c, 1.5f) || !G_Room(p, bottles, b2, 0) || !G_Joined(p, b2, 60)) continue;
                    Put(p, bottles, b2.x, b2.z); n--;
                }
            }
            // (round 396) the open water between the curtains: close under a chain, lengths of it that broke off and sank,
            // still faintly lit; further out, the marine snow that falls through the light, drifted into soft heaps
            {
                ThingDef zooids = F("ShedZooids"), snow = F("SnowMounds");
                for (int gx = 4; gx < p.map.Size.x - 4; gx += 6)
                    for (int gz = 4; gz < p.map.Size.z - 4; gz += 6)
                    {
                        IntVec3 c = new IntVec3(gx + Rand.RangeInclusive(-2, 2), 0, gz + Rand.RangeInclusive(-2, 2));
                        if (!p.In(c) || p.Solid(c) || c.GetEdifice(p.map) != null || p.Middle(c) || c.GetTerrain(p.map) != p.main) continue;
                        float near = 99f;
                        foreach (IntVec3 o in GenRadial.RadialCellsAround(c, 6f, true))
                        {
                            if (!o.InBounds(p.map)) continue;
                            Building e = o.GetEdifice(p.map);
                            if (e != null && e.def == chain) { float dd = Mathf.Sqrt((o.x - c.x) * (o.x - c.x) + (o.z - c.z) * (o.z - c.z)); if (dd < near) near = dd; }
                        }
                        if (near < 2.5f) continue;                                                     // not in the curtain itself
                        ThingDef t = near <= 6f ? zooids : snow;
                        if (t == null || !Chance(near <= 6f ? 0.5f : 0.6f) || !G_Room(p, t, c, 1) || !G_Joined(p, c, 60)) continue;
                        Put(p, t, c.x, c.z);
                    }
            }
            // (round 594) the floor under the open water: one whale fall, far out from any chain, the ribs standing out of
            // the silt and lit by the mats that eat them; between the curtains, the jelly sausages of squid egg masses,
            // drifted down and lying lit from inside; beside a parting's end, the diving bell that came down through it
            // as it closed, on its side, its window still lit; and under the curtains where the caught divers hang, the
            // hand lamps they dropped, still burning
            {
                ThingDef fallD = F("FallenWhale"), eggD = F("SquidEggMass"), bellD = F("SunkDiveBell"), lampD = F("LostLamp");
                List<IntVec3> laid594 = new List<IntVec3>();
                Func<IntVec3, float, bool> apart594 = delegate(IntVec3 c, float r)
                {
                    foreach (IntVec3 o in laid594) if (o.InHorDistOf(c, r)) return false;
                    return true;
                };
                Func<IntVec3, int, float> chainNear = delegate(IntVec3 c, int r)
                {
                    float best = 99f;
                    for (int dx = -r; dx <= r; dx++)
                        for (int dz = -r; dz <= r; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map)) continue;
                            Building e = q.GetEdifice(p.map);
                            if (e != null && e.def == chain) best = Mathf.Min(best, Mathf.Sqrt(dx * dx + dz * dz));
                        }
                    return best;
                };
                Func<IntVec3, ThingDef, int, bool> fits594 = delegate(IntVec3 c, ThingDef d, int m)
                {
                    return d != null && G_Open(p, c) && !p.Middle(c) && c.DistanceToEdge(p.map) >= 8 && !c.InHorDistOf(p.mid, p.keep + 8f) && c.GetEdifice(p.map) == null && G_Room(p, d, c, m) && G_Joined(p, c, 60);
                };
                for (int t = 0; t < 300 && fallD != null; t++)
                {
                    IntVec3 c = new IntVec3(Rand.RangeInclusive(12, p.W - 12), 0, Rand.RangeInclusive(12, p.H - 12));
                    if (!fits594(c, fallD, 2) || chainNear(c, 7) < 7f) continue;
                    Put(p, fallD, c.x, c.z);
                    if (c.GetEdifice(p.map) != null) { laid594.Add(c); break; }
                }
                int eggs = Rand.RangeInclusive(3, 5);
                for (int t = 0; t < 600 && eggs > 0 && eggD != null; t++)
                {
                    IntVec3 c = new IntVec3(Rand.RangeInclusive(10, p.W - 10), 0, Rand.RangeInclusive(10, p.H - 10));
                    if (!fits594(c, eggD, 1) || !apart594(c, 14f)) continue;
                    float near = chainNear(c, 6);
                    if (near < 3f || near > 6f) continue;
                    Put(p, eggD, c.x, c.z);
                    if (c.GetEdifice(p.map) != null) { laid594.Add(c); eggs--; }
                }
                partings.Shuffle();
                int bells = Chance(0.5f) ? 2 : 1;
                foreach (IntVec3 c0 in partings)
                {
                    if (bells <= 0 || bellD == null) break;
                    for (int t = 0; t < 10; t++)
                    {
                        IntVec3 c = c0 + new IntVec3(Rand.RangeInclusive(-3, 3), 0, -Rand.RangeInclusive(2, 4));
                        if (!fits594(c, bellD, 1) || !apart594(c, 20f)) continue;
                        Put(p, bellD, c.x, c.z);
                        if (c.GetEdifice(p.map) != null) { laid594.Add(c); bells--; break; }
                    }
                }
                int lamps = Rand.RangeInclusive(2, 4);
                foreach (IntVec3 c0 in under)
                {
                    if (lamps <= 0 || lampD == null) break;
                    IntVec3 c = c0 + new IntVec3(Rand.RangeInclusive(-1, 1), 0, -Rand.RangeInclusive(0, 1));
                    if (!fits594(c, lampD, 0) || !apart594(c, 10f)) continue;
                    Put(p, lampD, c.x, c.z);
                    if (c.GetEdifice(p.map) != null) { laid594.Add(c); lamps--; }
                }
            }
        }

        // ---------------------------------------------------------------- the brine lake
        static void BrineLakeLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            TerrainDef brine = p.pool ?? p.lo;
            Perlin n = new Perlin(0.035, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            float ang = Rand.Range(0f, 360f), R = p.Reach * 0.62f;
            Vector3 lake = p.MidV + Vector3Utility.FromAngleFlat(ang) * (R + 30f);
            List<Vector3> isles = new List<Vector3>();
            foreach (IntVec3 c in p.map.AllCells)
            {
                Vector3 d = p.V(c) - lake;
                float r = d.magnitude / (R * (1f + 0.22f * (float)n.GetValue(c.x, 0, c.z)));
                if (c.InHorDistOf(p.mid, p.keep + 14f)) r = Mathf.Max(r, 1f + 10f / R);          // the hole stays on dry land
                if (r < 1f) { p.Floor(c, brine); if (r < 0.75f && Chance(0.0005f)) isles.Add(p.V(c)); }
                else if (r < 1f + 2.5f / R) p.Floor(c, p.hi);                                   // the salt crust at its edge
                else if (r < 1f + 9f / R) p.Floor(c, Chance(0.9f) ? p.lo : p.hi);               // the shingle beach
                else if (Mathf.Abs(r - (1f + 15f / R)) < 0.8f / R || Mathf.Abs(r - (1f + 24f / R)) < 0.7f / R) { if (Chance(0.7f)) p.Floor(c, p.hi); }   // old tide-lines of salt
            }
            ThingDef seal = F("PickledSeal"), pillar = F("SaltPillar"), wreck = F("Wreck"), rib = F("Rib");
            foreach (Vector3 v in isles)
            {
                float ir = Rand.Range(2f, 4f);
                p.Disc(v, ir, delegate(IntVec3 c) { p.Floor(c, p.hi); });
                p.Disc(v + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * ir, ir * 0.7f, delegate(IntVec3 c) { p.Floor(c, p.hi); });
                if (Chance(0.6f)) H_Put(p, pillar, v);
            }
            // the jetty, from the near shore out over the brine, posts down both sides
            Vector3 dir = (lake - p.MidV).normalized, side = new Vector3(dir.z, 0f, -dir.x);
            Vector3 j0 = p.MidV + dir * (p.keep + 6f), j1 = lake - dir * (R * 0.45f);
            p.Line(j0, j1, 3f, delegate(IntVec3 c) { if (!p.Middle(c)) { p.Clear(c); p.Floor(c, p.hi); } });
            for (float u = 18f; u < (j1 - j0).magnitude; u += 4f) { Post(p, (j0 + dir * u + side * 2.4f).ToIntVec3()); Post(p, (j0 + dir * u - side * 2.4f).ToIntVec3()); }
            // along the edge: the pickled, lying where they lay down; wreck timbers; a whale's ribs half in the brine
            bool ribs = false;
            for (int k = 0; k < 200; k++)
            {
                float a = Rand.Range(0f, 360f);
                Vector3 at = lake + Vector3Utility.FromAngleFlat(a) * R;
                for (int s = 0; s < 30; s++)
                {
                    IntVec3 c = at.ToIntVec3();
                    if (!c.InBounds(p.map)) break;
                    if (c.GetTerrain(p.map) != brine) break;
                    at += Vector3Utility.FromAngleFlat(a) * 1f;
                }
                if (!p.In(at.ToIntVec3())) continue;
                if (k < 16) H_Put(p, seal, at); else if (k < 21) H_Put(p, wreck, at + Vector3Utility.FromAngleFlat(a) * 2f); else if (k < 28) H_Put(p, pillar, at + Vector3Utility.FromAngleFlat(a) * Rand.Range(4f, 9f));
                else if (!ribs)
                {
                    // a whale that came to the edge to die, its ribcage standing half in the brine
                    Vector3 sd = Vector3Utility.FromAngleFlat(a + 90f), fw = Vector3Utility.FromAngleFlat(a);
                    for (int r = -4; r <= 4; r++) for (int s = -1; s <= 1; s += 2) H_Put(p, rib, at + sd * (r * 2f) + fw * (s * 3f - 3f));
                    ribs = true;
                }
            }
            Unshut(p);
            p.Rim(4f);
            // (round 182) the people who use the lake: heaps of salt raked up off the crust at its edge, away from the jetty,
            // and the picklers' crocks at the jetty's end, ready to let down into the brine
            ThingDef rakings = F("SaltRakings"), crocks = F("PickleCrocks");
            float toJetty = (p.MidV - lake).AngleFlat();
            int groups = Rand.RangeInclusive(2, 3);
            for (int k = 0; k < 40 && groups > 0; k++)
            {
                float a = Rand.Range(0f, 360f);
                if (Mathf.Abs(Mathf.DeltaAngle(a, toJetty)) < 25f) continue;
                int put = 0;
                for (int h = 0; h < 5; h++)
                {
                    float ah = a + Rand.Range(-7f, 7f);
                    Vector3 at = lake + Vector3Utility.FromAngleFlat(ah) * R * 0.8f;
                    for (int s = 0; s < 40 && at.ToIntVec3().InBounds(p.map) && at.ToIntVec3().GetTerrain(p.map) == brine; s++) at += Vector3Utility.FromAngleFlat(ah);
                    IntVec3 c = (at + Vector3Utility.FromAngleFlat(ah) * Rand.Range(1.5f, 4f)).ToIntVec3();
                    if (!c.InBounds(p.map) || c.GetTerrain(p.map) == brine || !G_Room(p, rakings, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, rakings, c.x, c.z); put++;
                }
                if (put > 0) groups--;
            }
            foreach (float sg in new[] { -1f, 1f })
            {
                IntVec3 c = (j1 - dir * 0.5f + side * sg * 1f).ToIntVec3();
                if (Free(p, c) && G_Joined(p, c, 60)) Put(p, crocks, c.x, c.z);
            }
            // (round 219) the cold seeps out on the shore, which was bare: where gas comes up through the silt it freezes into
            // a low mound of burning ice with mats of slime on it, and the seep mussels pack round it in clumps on ground
            // gone dark with them, white mats round its edge. Away from the lake's edge, the jetty and the hole; no brine is laid.
            ThingDef mound = F("HydrateMound"), mussels = F("MusselClump");
            var seeps = new List<IntVec3>();
            int wantSeeps = Rand.RangeInclusive(6, 9);
            for (int t = 0; t < 400 && mound != null && seeps.Count < wantSeeps; t++)
            {
                IntVec3 c = new IntVec3(Rand.Range(14, p.W - 14), 0, Rand.Range(14, p.H - 14));
                Vector3 v = p.V(c), off = v - p.MidV;
                if ((v - lake).magnitude < R * 1.25f + 10f || c.InHorDistOf(p.mid, p.keep + 14f)) continue;
                if (G_Dot(off, dir) > 0f && Mathf.Abs(G_Dot(off, side)) < 8f) continue;                       // off the jetty's line
                bool near = false;
                foreach (IntVec3 o in seeps) if (o.InHorDistOf(c, 22f)) near = true;
                if (near || !G_Room(p, mound, c, 2) || !G_Joined(p, c, 60)) continue;
                float rs = Rand.Range(3f, 4.2f);
                p.Disc(v, rs + 1.4f, delegate(IntVec3 q) { if (!p.Solid(q) && !p.Middle(q) && q.GetTerrain(p.map) != brine && Chance(0.85f)) p.Floor(q, p.hi); });   // white mats round the edge
                p.Disc(v, rs, delegate(IntVec3 q) { if (!p.Solid(q) && !p.Middle(q) && q.GetTerrain(p.map) != brine) p.Floor(q, p.lo); });
                Put(p, mound, c.x, c.z);
                seeps.Add(c);
                int clumps = Rand.RangeInclusive(3, 5);
                for (int u = 0; u < 30 && clumps > 0 && mussels != null; u++)
                {
                    IntVec3 m = (v + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(2.2f, 3.8f)).ToIntVec3();
                    if (!G_Room(p, mussels, m, 1) || !G_Joined(p, m, 60)) continue;
                    Put(p, mussels, m.x, m.z); clumps--;
                }
            }
            // (round 229) tufa towers in groves along the old tide-lines and back up the shore from them, where fresh springs
            // came up through the brine when the lake was higher; off the jetty's line, clear of the seeps
            ThingDef tufa = F("TufaTower");
            var groves = new List<Vector3>();
            int wantGroves = Mathf.RoundToInt(p.Reach * 0.06f);
            for (int t = 0; t < 300 && tufa != null && groves.Count < wantGroves; t++)
            {
                Vector3 g = lake + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (R + Rand.Range(14f, 40f));
                IntVec3 gc = g.ToIntVec3();
                if (!p.In(gc) || gc.DistanceToEdge(p.map) < 10 || gc.InHorDistOf(p.mid, p.keep + 16f)) continue;
                Vector3 off = g - p.MidV;
                if (G_Dot(off, dir) > 0f && Mathf.Abs(G_Dot(off, side)) < 10f) continue;
                bool near = false;
                foreach (Vector3 o in groves) if ((o - g).magnitude < 24f) near = true;
                foreach (IntVec3 o in seeps) if (o.InHorDistOf(gc, 10f)) near = true;
                if (near) continue;
                groves.Add(g);
                int towers = Rand.RangeInclusive(3, 6);
                for (int u = 0; u < 30 && towers > 0; u++)
                {
                    IntVec3 c = (g + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 5f)).ToIntVec3();
                    if (!c.InBounds(p.map) || c.GetTerrain(p.map) == brine || !G_Room(p, tufa, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, tufa, c.x, c.z); towers--;
                }
            }
            // (round 256) out on the dry flats back from the shore, the flamingos' colonies: a patch of mud trodden flat and
            // salted white, and on it their nests, little cones of mud a stride apart, each with its bird or its egg; off the
            // jetty's line, clear of the seeps and the tufa groves
            ThingDef nestDef = F("FlamingoNest");
            var colonies = new List<Vector3>();
            int wantColonies = p.Reach > 85f ? 3 : 2;
            for (int t = 0; t < 300 && nestDef != null && colonies.Count < wantColonies; t++)
            {
                Vector3 g = lake + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (R + Rand.Range(24f, 70f));
                IntVec3 gc = g.ToIntVec3();
                if (!p.In(gc) || gc.DistanceToEdge(p.map) < 18 || gc.InHorDistOf(p.mid, p.keep + 22f)) continue;
                Vector3 off = g - p.MidV;
                if (G_Dot(off, dir) > 0f && Mathf.Abs(G_Dot(off, side)) < 14f) continue;
                bool near = false;
                foreach (Vector3 o in colonies) if ((o - g).magnitude < 34f) near = true;
                foreach (Vector3 o in groves) if ((o - g).magnitude < 18f) near = true;
                foreach (IntVec3 o in seeps) if (o.InHorDistOf(gc, 18f)) near = true;
                if (near) continue;
                colonies.Add(g);
                float cr = Rand.Range(8f, 11f);
                p.Disc(g, cr + 1.5f, delegate(IntVec3 q) { if (!p.Solid(q) && !p.Middle(q) && q.GetTerrain(p.map) != brine && Chance(0.8f)) p.Floor(q, p.hi); });
                List<Vector3> nests = new List<Vector3>();
                int want = Rand.RangeInclusive(12, 18);
                for (int u = 0; u < want * 8 && nests.Count < want; u++)
                {
                    Vector3 v = g + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * cr * Mathf.Sqrt(Rand.Value);
                    bool ok = true;
                    foreach (Vector3 o in nests) if ((o - v).magnitude < 3f) ok = false;
                    IntVec3 c = v.ToIntVec3();
                    if (!ok || !c.InBounds(p.map) || c.GetTerrain(p.map) == brine || !G_Room(p, nestDef, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, nestDef, c.x, c.z);
                    nests.Add(p.V(c));
                }
            }
            // (round 276) the picklers' lines: from the jetty's end the crocks are let down into the brine on lines, and since
            // nothing sinks in it far, each line's float rides on the brine's skin above its crock - three or four lines fanned
            // out over the lake, a float every few strides, and here and there one that came loose and drifted
            ThingDef floatDef = F("CrockFloat");
            List<Vector3> floats = new List<Vector3>();
            int lines = Rand.RangeInclusive(3, 4);
            for (int l = 0; l < lines && floatDef != null; l++)
            {
                float a = dir.AngleFlat() + Mathf.Lerp(-60f, 60f, (l + Rand.Range(0.2f, 0.8f)) / lines);
                Vector3 at = j1;
                int laid = 0;
                for (int s = 0; s < 60 && laid < 6; s++)
                {
                    at += Vector3Utility.FromAngleFlat(a + Rand.Range(-8f, 8f)) * Rand.Range(5f, 7f);
                    IntVec3 c = at.ToIntVec3();
                    if (!c.InBounds(p.map) || c.GetTerrain(p.map) != brine) break;
                    bool ok = true;
                    foreach (Vector3 o in floats) if ((o - at).magnitude < 4f) ok = false;
                    if (!ok || !G_Room(p, floatDef, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, floatDef, c.x, c.z);
                    floats.Add(at); laid++;
                }
            }
            for (int t = 0, loose = Mathf.RoundToInt(p.Reach * 0.06f); t < 80 && floatDef != null && loose > 0; t++)
            {
                Vector3 at = lake + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * R * Mathf.Sqrt(Rand.Value) * 0.9f;
                IntVec3 c = at.ToIntVec3();
                if (!c.InBounds(p.map) || c.GetTerrain(p.map) != brine) continue;
                bool ok = true;
                foreach (Vector3 o in floats) if ((o - at).magnitude < 9f) ok = false;
                if (!ok || !G_Room(p, floatDef, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, floatDef, c.x, c.z);
                floats.Add(at); loose--;
            }
            // (round 290) out on the salt flats away from the lake, where the crust is clean and dry, the tanners peg their
            // hides out flesh side up and rub the salt in, two or three in a row, and leave them to cure
            ThingDef hide = F("PeggedHide");
            List<Vector3> rows = new List<Vector3>();
            int nrow = Mathf.RoundToInt(p.Reach * 0.13f);
            for (int t = 0; t < nrow * 30 && hide != null && rows.Count < nrow; t++)
            {
                IntVec3 c0 = new IntVec3(Rand.Range(10, p.W - 10), 0, Rand.Range(10, p.H - 10));
                Vector3 at = p.V(c0);
                if (c0.GetTerrain(p.map) != p.hi || (at - lake).magnitude < R * 1.15f + 6f || c0.InHorDistOf(p.mid, p.keep + 10f)) continue;
                bool ok = true;
                foreach (Vector3 o in rows) if ((o - at).magnitude < 14f) ok = false;
                if (!ok) continue;
                Vector3 along = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f));
                int want = Rand.RangeInclusive(2, 3), got = 0;
                for (int k = 0; k < want + 2 && got < want; k++)
                {
                    IntVec3 c = (at + along * (k * 2.6f)).ToIntVec3();
                    if (!c.InBounds(p.map) || c.GetTerrain(p.map) != p.hi || !G_Room(p, hide, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, hide, c.x, c.z); got++;
                }
                if (got > 0) rows.Add(at);
            }
            // (round 306) on the mud back from the lake, the salt marsh: beds of glasswort where no fresh water reaches, never
            // on the white crust and never in the brine; off the jetty's line, clear of the seeps, groves, colonies and hides
            ThingDef wort = F("Glasswort");
            List<Vector3> beds = new List<Vector3>();
            int nbed = Mathf.RoundToInt(p.Reach * 0.22f);
            for (int t = 0; t < nbed * 30 && wort != null && beds.Count < nbed; t++)
            {
                Vector3 g = lake + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (R + Rand.Range(6f, 90f));
                IntVec3 gc = g.ToIntVec3();
                if (!p.In(gc) || gc.DistanceToEdge(p.map) < 8 || gc.InHorDistOf(p.mid, p.keep + 10f)) continue;
                Vector3 off = g - p.MidV;
                if (G_Dot(off, dir) > 0f && Mathf.Abs(G_Dot(off, side)) < 9f) continue;
                bool near = false;
                foreach (Vector3 o in beds) if ((o - g).magnitude < 13f) near = true;
                foreach (Vector3 o in groves) if ((o - g).magnitude < 9f) near = true;
                foreach (Vector3 o in colonies) if ((o - g).magnitude < 16f) near = true;
                foreach (Vector3 o in rows) if ((o - g).magnitude < 8f) near = true;
                foreach (IntVec3 o in seeps) if (o.InHorDistOf(gc, 9f)) near = true;
                if (near) continue;
                int want = Rand.RangeInclusive(3, 6), got = 0;
                for (int k = 0; k < 30 && got < want; k++)
                {
                    IntVec3 c = (g + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 4.5f)).ToIntVec3();
                    if (!c.InBounds(p.map)) continue;
                    TerrainDef tc = c.GetTerrain(p.map);
                    if (tc == brine || tc == p.hi || !G_Room(p, wort, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, wort, c.x, c.z); got++;
                }
                if (got > 0) beds.Add(g);
            }
            // (round 336) hopper salt: the little hollow crystals grow on the brine's skin, and the wind drifts them together
            // into rafts that gather on the lee side of the lake, in the shallows towards the shore; off the jetty's line,
            // clear of the floats and the islands' pillars
            ThingDef hopper = F("HopperSalt");
            float lee = Rand.Range(0f, 360f);
            List<Vector3> drifts = new List<Vector3>();
            List<Vector3> hoppers = new List<Vector3>();
            int wantH = Mathf.RoundToInt(p.Reach * 0.5f);
            for (int t = 0; t < 400 && hopper != null && hoppers.Count < wantH; t++)
            {
                Vector3 g = lake + Vector3Utility.FromAngleFlat(lee + Rand.Range(-75f, 75f)) * R * Rand.Range(0.5f, 0.95f);
                IntVec3 gc = g.ToIntVec3();
                if (!p.In(gc) || gc.GetTerrain(p.map) != brine) continue;
                Vector3 off = g - p.MidV;
                if (G_Dot(off, dir) > 0f && Mathf.Abs(G_Dot(off, side)) < 9f) continue;
                bool near = false;
                foreach (Vector3 o in drifts) if ((o - g).magnitude < 12f) near = true;
                if (near) continue;
                int want = Rand.RangeInclusive(3, 6), got = 0;
                for (int k = 0; k < 30 && got < want; k++)
                {
                    IntVec3 c = (g + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 5f)).ToIntVec3();
                    if (!c.InBounds(p.map) || c.GetTerrain(p.map) != brine || c.GetEdifice(p.map) != null) continue;
                    bool ok = true;
                    foreach (Vector3 o in floats) if ((o - p.V(c)).magnitude < 3f) ok = false;
                    foreach (Vector3 o in isles) if ((o - p.V(c)).magnitude < 7f) ok = false;
                    foreach (Vector3 o in hoppers) if ((o - p.V(c)).magnitude < 1.5f) ok = false;
                    if (!ok || !G_Room(p, hopper, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, hopper, c.x, c.z);
                    hoppers.Add(p.V(c)); got++;
                }
                if (got > 0) drifts.Add(g);
            }
            // (round 365) the dry ground back from the lake, past the beach and the tide-lines, was bare: salt polygons where
            // the old lake floor dried, the crust drawn up into plates with raised white ridges; thicker on the salt flats,
            // thinner on the silt and shingle; clear of the jetty's line and every other thing
            ThingDef poly = F("SaltPolygon");
            List<Vector3> polys = new List<Vector3>();
            for (int z = 8; poly != null && z < p.H - 8; z += 10)
                for (int x = 8; x < p.W - 8; x += 10)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c)) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    if (tf == brine || (p.V(c) - lake).magnitude < R + 12f) continue;
                    if (!Chance(tf == p.hi ? 0.7f : 0.4f)) continue;
                    Vector3 v = p.V(c), off = v - p.MidV;
                    if (G_Dot(off, dir) > 0f && Mathf.Abs(G_Dot(off, side)) < 6f) continue;
                    bool ok = true;
                    foreach (Vector3 o in polys) if ((o - v).magnitude < 6f) { ok = false; break; }
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, poly, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, poly, c.x, c.z);
                    polys.Add(v);
                }
            // (round 413) still bare: the shingle, the beach round the lake and the dark patches back from it, where the alkali
            // flies lie in mats; and the open brine, where the brine shrimp bloom pink in swirls. Off the jetty's line, never
            // beside anything standing or floating
            ThingDef fliesD = F("AlkaliFlies"), bloomD = F("ShrimpBloom"), birdsD = F("SaltedBirds"), crustD = F("RedCrust"), featherD = F("FlamingoFeathers");
            for (int sx = 7; fliesD != null && bloomD != null && sx < p.W - 7; sx += 6)
                for (int sz = 7; sz < p.H - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    Vector3 v = p.V(c), off = v - p.MidV;
                    if (G_Dot(off, dir) > 0f && Mathf.Abs(G_Dot(off, side)) < 6f) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    float fromLake = (v - lake).magnitude;
                    ThingDef what;
                    if (tf == brine)
                    {
                        if (fromLake > R * 0.92f || !Chance(0.4f)) continue;
                        bool clear = true;
                        foreach (Vector3 o in floats) if ((o - v).magnitude < 4f) { clear = false; break; }
                        foreach (Vector3 o in isles) if ((o - v).magnitude < 7f) { clear = false; break; }
                        if (!clear) continue;
                        what = bloomD;
                    }
                    else if (tf == p.lo)
                    {
                        if (!Chance(fromLake < R + 30f ? 0.6f : 0.45f)) continue;
                        what = fliesD;
                    }
                    // (round 454) the salt flats and the silt were still bare: on the white crust near the lake, the birds
                    // that came down on it and were pickled where they lay, white as plaster; on the silt by the shore, the
                    // red crust of the salt-loving things that live in the brine's edge; and the flamingos' moulted
                    // feathers everywhere they walk, thicker near the water
                    else if (tf == p.hi)
                    {
                        if (fromLake > R + 60f || !Chance(0.3f)) continue;
                        what = birdsD;
                    }
                    else
                    {
                        float roll = Rand.Value;
                        if (fromLake < R + 40f) { if (roll < 0.35f) what = crustD; else if (roll < 0.52f) what = featherD; else continue; }
                        else if (roll < 0.26f) what = featherD;
                        else continue;
                    }
                    if (what == null) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 499) still 6% bare: the jetty itself, the open pan far back from the lake, and the sand just above the
            // shore. On the jetty's boards, the creels the brine-shrimpers left, stacked, their netting gone stiff and
            // white (JettyCreels); on the sand by the shore, the windrows of brine shrimp eggs the wind piles up, brown
            // as rust, in long wavering lines (CystWindrows); far out on the pan, where the dust devils go round in the
            // heat that is not there, the spiral scars they scuff in the salt (DustDevilScars). Never beside anything
            // standing
            ThingDef creelD = F("JettyCreels"), cystD = F("CystWindrows"), devilD = F("DustDevilScars");
            if (creelD != null)
            {
                float len = (j1 - j0).magnitude;
                int sideOf = 1;
                for (float u = 12f; u < len - 4f; u += 5f)
                {
                    if (!Chance(0.55f)) continue;
                    IntVec3 c = (j0 + dir * u + side * (1.1f * sideOf)).ToIntVec3();
                    sideOf = -sideOf;
                    if (!c.InBounds(p.map) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || c.GetTerrain(p.map) != p.hi) continue;
                    if (!G_Room(p, creelD, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, creelD, c.x, c.z);
                }
            }
            for (int sx = 9; cystD != null && devilD != null && sx < p.W - 7; sx += 5)
                for (int sz = 9; sz < p.H - 7; sz += 5)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 1.5f)) continue;
                    Vector3 v = p.V(c), off = v - p.MidV;
                    if (G_Dot(off, dir) > 0f && Mathf.Abs(G_Dot(off, side)) < 6f) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    if (tf == brine || tf == p.lo || tf == p.hi) continue;
                    float fromLake = (v - lake).magnitude;
                    ThingDef what;
                    if (fromLake < R + 40f) { if (!Chance(0.25f)) continue; what = cystD; }
                    else { if (!Chance(0.2f)) continue; what = devilD; }
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // ---------------------------------------------------------------- the kraken's garden
        static void KrakenLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.025f);
            ThingDef tent = F("Tentacle");
            List<Vector3> holes = new List<Vector3>();
            List<float> holeR = new List<float>();
            for (int i = 0; i < 16; i++)
            {
                Vector3 h = H_Spot(p, p.keep + 18f, 18f, holes, 38f);
                if (!H_Ok(p, h)) continue;
                holes.Add(h);
                float rh = Rand.Range(2.2f, 4.2f);
                holeR.Add(rh);
                p.Ring(h, rh + 1.6f, 0, 0f, delegate(IntVec3 c) { if (Chance(0.75f)) H_Floor(p, c, p.hi); });       // the silt churned up round it
                p.Disc(h, rh, delegate(IntVec3 c) { H_Floor(p, c, p.lo); });                                          // the dark it comes up out of
                int arms = Rand.RangeInclusive(2, 4);
                float a0 = Rand.Range(0f, 360f);
                for (int a = 0; a < arms; a++)
                {
                    float heading = a0 + a * 360f / arms + Rand.Range(-25f, 25f), curl = Rand.Bool ? 1f : -1f;
                    float len = Rand.Range(16f, 28f), w0 = Rand.Range(4.5f, 6.5f);
                    Vector3 at = h + Vector3Utility.FromAngleFlat(heading) * rh;
                    for (int s = 0; s < len; s++)
                    {
                        float t = s / len;
                        heading += curl * t * t * t * 34f;
                        at += Vector3Utility.FromAngleFlat(heading);
                        float w = Mathf.Lerp(w0, 1f, t);
                        if ((at - p.MidV).magnitude < p.keep + 4f) break;
                        if (t < 0.88f && (at - h).magnitude > rh + w / 2f + 1.5f) p.Disc(at, w / 2f, delegate(IntVec3 c) { if ((p.V(c) - h).magnitude > rh + 1.5f) p.Rock(c); });      // the hole itself stays open between them
                        if (s % 4 == 2) Pad(p, at + Vector3Utility.FromAngleFlat(heading + 90f * curl) * (w / 2f + 1.2f), 0.8f, p.lo);   // a sucker's print
                    }
                    H_Put(p, tent, at);                                                                  // the tip, curled up off the floor
                }
                for (int k = 0; k < 3; k++) H_Put(p, tent, h + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (rh + Rand.Range(1.5f, 3f)));
            }
            // a few young ones on their own, just come up
            for (int k = 0; k < 24; k++) { Vector3 at = PlaceSpot(p, 10, 12f); Pad(p, at, 1.2f, p.lo); H_Put(p, tent, at); }
            Unshut(p);
            p.Rim(4f);
            A_ShorePockets(p, 40);      // (round 374) a curled arm can close round a little hollow nobody can walk to: filled
            // (round 186) what the kraken collects, laid out at the lip of a hole the way an octopus lays out its garden; and
            // the pots of someone who comes down to catch the ink the arms let go
            ThingDef hoard = F("KrakenHoard"), pots = F("InkPots");
            int inks = Rand.RangeInclusive(2, 3);
            for (int i = 0; i < holes.Count; i++)
            {
                if (Chance(0.6f))
                    for (int t = 0; t < 8; t++)
                    {
                        IntVec3 c = (holes[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (holeR[i] + 0.8f)).ToIntVec3();
                        if (Free(p, c) && G_Joined(p, c, 60)) { Put(p, hoard, c.x, c.z); break; }
                    }
                if (inks > 0 && Chance(0.35f))
                    for (int t = 0; t < 8; t++)
                    {
                        IntVec3 c = (holes[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (holeR[i] + Rand.Range(3f, 5f))).ToIntVec3();
                        if (G_Room(p, pots, c, 1) && G_Joined(p, c, 60)) { Put(p, pots, c.x, c.z); inks--; break; }
                    }
            }
            // (round 374) the horny rings that line the suckers, shed as the arms rub along the floor and lying where they
            // fell: on the silt beside the arms, never down a hole, flat, clear of anything standing
            ThingDef shed = F("ShedSuckerRings");
            for (int z = 8; shed != null && z < p.H - 8; z += 10)
                for (int x = 8; x < p.W - 8; x += 10)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) == p.lo || c.GetEdifice(p.map) != null) continue;
                    Vector3 v = p.V(c);
                    if (c.InHorDistOf(p.mid, p.keep + 4f)) continue;
                    bool ok = true;
                    for (int i = 0; i < holes.Count && ok; i++) if ((holes[i] - v).magnitude < holeR[i] + 3f) ok = false;
                    if (!ok) continue;
                    bool arm = false;
                    for (int dx = -5; dx <= 5 && !arm; dx++)
                        for (int dz = -5; dz <= 5 && !arm; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (p.In(q) && p.Solid(q)) arm = true;
                        }
                    if (!Chance(arm ? 0.75f : 0.32f)) continue;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (p.In(q) && q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, shed, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, shed, c.x, c.z);
                }
            // (round 409) out on the open floor, well away from the standing arms, the grooves an arm tip ploughed as it
            // dragged by in the night; and down on the dark abyss floor, the heaps of beaks the kraken coughs up after a meal
            ThingDef drags = F("ArmDrags"), beaks = F("SquidBeaks");
            for (int z = 7; drags != null && beaks != null && z < p.H - 7; z += 6)
                for (int x = 7; x < p.W - 7; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f)) continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    for (int i = 0; i < holes.Count && ok; i++) if ((holes[i] - v).magnitude < holeR[i] + 2.5f) ok = false;
                    if (!ok) continue;
                    bool low = c.GetTerrain(p.map) == p.lo;
                    ThingDef what = low ? beaks : drags;
                    if (!low)
                    {
                        for (int dx = -4; dx <= 4 && ok; dx++)
                            for (int dz = -4; dz <= 4 && ok; dz++)
                            {
                                IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                                if (p.In(q) && p.Solid(q)) ok = false;
                            }
                        if (!ok) continue;
                    }
                    if (!Chance(low ? 0.3f : 0.36f)) continue;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (p.In(q) && q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 508) what was left bare between: on the pale churned silt, the ink the kraken let go settled into it
            // in dark blots; on the plain floor, the strings of eggs a she-kraken hangs from a stone and leaves
            ThingDef inkD = F("SettledInk"), eggD = F("EggFestoons");
            for (int z = 9; inkD != null && eggD != null && z < p.H - 9; z += 5)
                for (int x = 9; x < p.W - 9; x += 5)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 1.5f)) continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    for (int i = 0; i < holes.Count && ok; i++) if ((holes[i] - v).magnitude < holeR[i] + 2.5f) ok = false;
                    if (!ok) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    ThingDef what = null;
                    if (tf == p.hi) { if (Chance(0.4f)) what = inkD; }
                    else if (tf != p.lo && Chance(0.22f)) what = eggD;
                    if (what == null) continue;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 542) the dark silt was still the barest part of the garden, and the plain floor next: near a hole, the
            // shells the kraken threw out after it ate, cracked and heaped the way an octopus heaps them at its door; out on
            // the dark silt, the spars and oars of the boats it pulled down; and on the plain floor, buoys dragged down by
            // their chains, still on them. Never by a hole's mouth, nor near anything else
            ThingDef midD = F("ShellMiddens"), sparD = F("DraggedSpars"), buoyD = F("PulledBuoys");
            for (int z = 6; midD != null && sparD != null && buoyD != null && z < p.H - 6; z += 4)
                for (int x = 6; x < p.W - 6; x += 4)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f)) continue;
                    Vector3 v = p.V(c);
                    float near = 999f;
                    bool mouth = false;
                    for (int i = 0; i < holes.Count; i++)
                    {
                        float dh = (holes[i] - v).magnitude;
                        if (dh < holeR[i] + 2.5f) mouth = true;
                        near = Mathf.Min(near, dh - holeR[i]);
                    }
                    if (mouth) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    ThingDef what;
                    int room;
                    if (tf == p.lo) { what = near < 14f ? midD : sparD; room = near < 14f ? 3 : 4; }
                    else if (tf == p.hi) continue;
                    else { what = buoyD; room = 5; }
                    if (H_Near(p, c, room) > 0 || !Chance(0.7f) || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // ---------------------------------------------------------------- the pearl beds
        static void PearlLayout(PitPlan p)
        {
            p.ownExtras = true;
            // pale sand, rippled by the current in long low lines
            float rip = Rand.Range(0f, 180f);
            Vector3 rd = Vector3Utility.FromAngleFlat(rip);
            foreach (IntVec3 c in p.map.AllCells)
            {
                float u = H_Dot(p.V(c), rd);
                p.Floor(c, Mathf.Sin(u * 0.55f + Mathf.Sin(H_Dot(p.V(c), new Vector3(rd.z, 0f, -rd.x)) * 0.06f) * 2f) > 0.82f ? p.hi : p.main);
            }
            ThingDef clam = F("Clam"), heap = F("ShellHeap");
            p.Disc(p.MidV, 14f, delegate(IntVec3 c) { p.Floor(c, p.main); });
            List<CellRect> beds = new List<CellRect>();
            List<bool> workedBeds = new List<bool>();
            for (int t = 0; t < 300 && beds.Count < 10; t++)
            {
                bool along = Rand.Bool;
                int bw = along ? Rand.Range(30, 44) : Rand.Range(14, 20), bh = along ? Rand.Range(14, 20) : Rand.Range(30, 44);
                CellRect r = new CellRect(Rand.Range(10, p.W - 10 - bw), Rand.Range(10, p.H - 10 - bh), bw, bh);
                if (new IntVec3(Mathf.Clamp(p.mid.x, r.minX, r.maxX), 0, Mathf.Clamp(p.mid.z, r.minZ, r.maxZ)).InHorDistOf(p.mid, 18f)) continue;
                bool clash = false;
                foreach (CellRect o in beds) if (o.ExpandedBy(7).Overlaps(r)) clash = true;
                if (clash) continue;
                beds.Add(r);
                foreach (IntVec3 c in r.ExpandedBy(2)) if (p.In(c)) p.Floor(c, p.lo);         // the lane round it, of glassy sand
                foreach (IntVec3 c in r) p.Floor(c, p.main);                                     // the bed, raked pale
                bool worked = beds.Count % 4 == 0;                                               // one bed in four opened already
                workedBeds.Add(worked);
                if (along)
                    for (int z = r.minZ + 2; z <= r.maxZ - 2; z += 4)
                    {
                        for (int x = r.minX + 2; x <= r.maxX - 2; x += 3) { if (worked) { if (Chance(0.25f)) Put(p, heap, x, z); } else Most(p, clam, x, z, 0.33f); }
                        if (!worked) for (int x = r.minX + 2; x <= r.maxX - 2; x++) if (Chance(0.5f)) p.Floor(new IntVec3(x, 0, z - 1), p.hi);
                    }
                else
                    for (int x = r.minX + 2; x <= r.maxX - 2; x += 4)
                    {
                        for (int z = r.minZ + 2; z <= r.maxZ - 2; z += 3) { if (worked) { if (Chance(0.25f)) Put(p, heap, x, z); } else Most(p, clam, x, z, 0.33f); }
                        if (!worked) for (int z = r.minZ + 2; z <= r.maxZ - 2; z++) if (Chance(0.5f)) p.Floor(new IntVec3(x - 1, 0, z), p.hi);
                    }
                Put(p, heap, r.minX - 1, r.minZ - 1); Put(p, heap, r.maxX + 1, r.maxZ + 1);
            }
            // a few wild clams out on the open sand, and boulders
            for (int k = 0; k < 8; k++) { Vector3 at = PlaceSpot(p, 12, 16f); H_Put(p, clam, at); }      // (thinned at merge: about as many clams, so pearls, as the old scatter)
            for (int k = 0; k < 6; k++) { Vector3 at = PlaceSpot(p, 14, 20f); p.Disc(at, Rand.Range(1f, 2.2f), delegate(IntVec3 c) { p.Rock(c); }); }
            Unshut(p);
            p.Rim(4f);
            // (round 187) the farmers' gear: a shucking bench beside each bed that has been worked, and racks of seed trays
            // standing beside some of the others, just outside their lanes
            ThingDef bench = F("ShuckingBench"), trays = F("SeedTrays");
            for (int b = 0; b < beds.Count; b++)
            {
                CellRect r = beds[b];
                if (workedBeds[b])
                {
                    IntVec3[] at = { new IntVec3(r.CenterCell.x, 0, r.minZ - 5), new IntVec3(r.CenterCell.x, 0, r.maxZ + 5), new IntVec3(r.minX - 5, 0, r.CenterCell.z), new IntVec3(r.maxX + 5, 0, r.CenterCell.z) };
                    foreach (IntVec3 c in at) if (G_Room(p, bench, c, 1) && G_Joined(p, c, 60)) { PutBig(p, bench, c); break; }
                }
                else if (Chance(0.6f))
                {
                    int n = Rand.RangeInclusive(1, 2);
                    for (int t = 0; t < 10 && n > 0; t++)
                    {
                        IntVec3 c = Chance(0.5f) ? new IntVec3(Rand.Range(r.minX, r.maxX + 1), 0, Chance(0.5f) ? r.minZ - 5 : r.maxZ + 5)
                                                 : new IntVec3(Chance(0.5f) ? r.minX - 5 : r.maxX + 5, 0, Rand.Range(r.minZ, r.maxZ + 1));
                        if (G_Room(p, trays, c, 1) && G_Joined(p, c, 60)) { Put(p, trays, c.x, c.z); n--; }
                    }
                }
            }
            // (round 235) sand dollars out on the open sand between the beds, cleared off them and come back
            ThingDef dollars = F("SandDollars");
            List<Vector3> drifts = new List<Vector3>();
            int ndrift = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < ndrift * 8 && dollars != null && drifts.Count < ndrift; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 12f).ToIntVec3();
                bool ok = true;
                foreach (CellRect r in beds) if (r.ExpandedBy(4).Contains(c)) ok = false;
                foreach (Vector3 o in drifts) if ((o - p.V(c)).magnitude < 9f) ok = false;
                if (!ok || !G_Room(p, dollars, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, dollars, c.x, c.z);
                drifts.Add(p.V(c));
            }
            // (round 269) the divers' stones: the weighted stone each diver rides down on, left on the bottom at the end of its
            // rope with the net bag of clams beside it while the diver goes up for air - one or two on the lane round each
            // bed still being picked, a few more out on the sand where somebody tried for wild ones
            ThingDef stone = F("DiveStone");
            List<Vector3> dives = new List<Vector3>();
            for (int b = 0; b < beds.Count && stone != null; b++)
            {
                if (workedBeds[b]) continue;
                CellRect r = beds[b].ExpandedBy(1);
                int n = Rand.RangeInclusive(1, 2);
                for (int t = 0; t < 20 && n > 0; t++)
                {
                    List<IntVec3> rim = new List<IntVec3>(r.EdgeCells);
                    IntVec3 c = rim[Rand.Range(0, rim.Count)];
                    bool ok = p.In(c);
                    foreach (Vector3 o in dives) if ((o - p.V(c)).magnitude < 8f) ok = false;
                    if (!ok || !G_Room(p, stone, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, stone, c.x, c.z);
                    dives.Add(p.V(c)); n--;
                }
            }
            int wild = Mathf.RoundToInt(p.Reach * 0.08f);
            for (int t = 0; t < wild * 20 && stone != null && wild > 0; t++)
            {
                IntVec3 c = PlaceSpot(p, 10, 14f).ToIntVec3();
                bool ok = true;
                foreach (CellRect r in beds) if (r.ExpandedBy(4).Contains(c)) ok = false;
                foreach (Vector3 o in dives) if ((o - p.V(c)).magnitude < 10f) ok = false;
                foreach (Vector3 o in drifts) if ((o - p.V(c)).magnitude < 4f) ok = false;
                if (!ok || !G_Room(p, stone, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, stone, c.x, c.z);
                dives.Add(p.V(c)); wild--;
            }
            // (round 313) out on the open sand between the beds, in the troughs of the ripples, stands of pen shells upright
            // in the sand, two to four together, each held by its tuft of gold silk; the farmers leave them be
            ThingDef pens = F("PenShells");
            List<Vector3> stands = new List<Vector3>();
            int nstand = Mathf.RoundToInt(p.Reach * 0.25f);
            for (int t = 0; t < nstand * 12 && pens != null && stands.Count < nstand; t++)
            {
                Vector3 g = PlaceSpot(p, 10, 14f);
                IntVec3 gc = g.ToIntVec3();
                if (!p.In(gc)) continue;
                bool ok = true;
                foreach (CellRect r in beds) if (r.ExpandedBy(4).Contains(gc)) ok = false;
                foreach (Vector3 o in stands) if ((o - g).magnitude < 12f) ok = false;
                foreach (Vector3 o in drifts) if ((o - g).magnitude < 5f) ok = false;
                foreach (Vector3 o in dives) if ((o - g).magnitude < 5f) ok = false;
                if (!ok) continue;
                int wantP = Rand.RangeInclusive(2, 4), gotP = 0;
                for (int u = 0; u < 20 && gotP < wantP; u++)
                {
                    IntVec3 c = (g + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 3.5f)).ToIntVec3();
                    if (!p.In(c) || c.GetTerrain(p.map) != p.main) continue;
                    bool inBed = false;
                    foreach (CellRect r in beds) if (r.ExpandedBy(3).Contains(c)) inBed = true;
                    if (inBed || !G_Room(p, pens, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, pens, c.x, c.z); gotP++;
                }
                if (gotP > 0) stands.Add(g);
            }
            // (round 381) out on the open sand between the beds: the moon snails' sand collars, rings of sand glued with jelly
            // and full of eggs, standing on their edges; clear of the beds and their lanes, the sand dollars, the divers'
            // stones and the pen shells
            ThingDef collars = F("SandCollars");
            for (int z = 8; collars != null && z < p.H - 8; z += 10)
                for (int x = 8; x < p.W - 8; x += 10)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) == p.lo || c.GetEdifice(p.map) != null) continue;
                    Vector3 v = p.V(c);
                    if ((v - p.MidV).magnitude < 16f || !Chance(0.55f)) continue;
                    bool ok = true;
                    foreach (CellRect r in beds) if (r.ExpandedBy(4).Contains(c)) ok = false;
                    foreach (Vector3 q in drifts) if ((q - v).magnitude < 4f) ok = false;
                    foreach (Vector3 q in dives) if ((q - v).magnitude < 4f) ok = false;
                    foreach (Vector3 q in stands) if ((q - v).magnitude < 6f) ok = false;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 wq = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (p.In(wq) && wq.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, collars, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, collars, c.x, c.z);
                }
            // (round 445) the open sand between the beds was still a sixth bare: dishes blown out of the sand where a ray
            // fed, cracked shells in them; and along the pale ripple crests, where the current sorts the light things,
            // chips of the beds' broken oyster shells lying nacre up. Clear of the beds, the middle and what is down
            ThingDef rayD = F("RayPits"), nacreD = F("NacreChips");
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    bool clear = true;
                    foreach (CellRect r in beds) if (r.ExpandedBy(3).Contains(c)) clear = false;
                    if (!clear) continue;
                    TerrainDef under = c.GetTerrain(p.map);
                    ThingDef what = null;
                    if (under == p.main) { if (Chance(0.22f)) what = rayD; }
                    else if (under == p.hi) { if (Chance(0.4f)) what = nacreD; }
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
            // (round 486) still 0.07 bare: the ring of sand round the hole, and the gaps inside the beds between the clams.
            // Round the hole, the pearl divers' offerings: before each dive they laid a ring of seed pearls in the sand
            // for the dark to take, and it never did. In the beds' gaps, clumps of young oysters, the spat, set on old
            // shell the farmers spread for it. Beside nothing standing
            ThingDef offer = F("PearlOfferings"), spat = F("OysterSpat");
            for (int z = 8; z < p.H - 8; z += 4)
                for (int x = 8; x < p.W - 8; x += 4)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    ThingDef what = null;
                    float dm = (p.V(c) - p.MidV).magnitude;
                    bool inBed = false;
                    foreach (CellRect r in beds) if (r.ContractedBy(1).Contains(c)) inBed = true;
                    if (inBed) { if (Chance(0.45f)) what = spat; }
                    else if (dm > p.keep + 1.5f && dm < p.keep + 16f) { if (Chance(0.5f)) what = offer; }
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
        }

        // ---------------------------------------------------------------- the mirror floor
        static void MirrorLayout(PitPlan p)
        {
            p.ownExtras = true;
            Perlin n = new Perlin(0.05, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            float rx = p.Reach * 0.92f, rz = p.Reach * 0.78f;
            int cx = p.mid.x;
            // one great still oval of mirror, glass sand round it; everything on the west half is the same on the east
            foreach (IntVec3 c in p.map.AllCells)
            {
                int mx = c.x <= cx ? c.x : 2 * cx - c.x;
                float dx = (c.x - p.MidV.x + 0.5f) / rx, dz = (c.z - p.MidV.z + 0.5f) / rz;
                float e = Mathf.Sqrt(dx * dx + dz * dz) + (float)n.GetValue(mx, 0, c.z) * 0.06f;
                p.Floor(c, e < 1f ? p.main : p.lo);
            }
            p.Line(new Vector3(cx + 0.5f, 0f, p.MidV.z - rz), new Vector3(cx + 0.5f, 0f, p.MidV.z + rz), 1f, delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, p.lo); });   // the seam where the two halves meet
            // still ripples round the hole, as if something had just gone in
            foreach (float r in new[] { 13f, 19f, 27f, 37f }) p.Ring(p.MidV, r, 0, 0f, delegate(IntVec3 c) { if (Chance(0.85f)) p.Floor(c, p.lo); });
            // mirrored things: outcrops round the oval, pairs of stones, an avenue of columns down the seam
            for (int k = 0; k < 10; k++)
            {
                float a = Rand.Range(185f, 355f);
                Vector3 at = p.MidV + new Vector3(Mathf.Sin(a * Mathf.Deg2Rad) * rx, 0f, Mathf.Cos(a * Mathf.Deg2Rad) * rz) * Rand.Range(1.02f, 1.2f);
                float rr = Rand.Range(1.5f, 4f);
                p.Disc(at, rr, delegate(IntVec3 c) { p.Rock(c); p.Rock(new IntVec3(2 * cx - c.x, 0, c.z)); });
            }
            for (int k = 0; k < 9; k++)
            {
                Vector3 at = new Vector3(cx - Rand.Range(16f, rx * 0.85f), 0f, p.MidV.z + Rand.Range(-rz * 0.75f, rz * 0.75f));
                if ((at - p.MidV).magnitude < 20f) continue;
                IntVec3 c = at.ToIntVec3();
                p.Rock(c); p.Rock(new IntVec3(2 * cx - c.x, 0, c.z));
            }
            for (int z = p.mid.z + 22; z < p.MidV.z + rz - 6f; z += 10) { Post(p, new IntVec3(cx - 4, 0, z)); Post(p, new IntVec3(cx + 4, 0, z)); }
            for (int z = p.mid.z - 22; z > p.MidV.z - rz + 6f; z -= 10) { Post(p, new IntVec3(cx - 4, 0, z)); Post(p, new IntVec3(cx + 4, 0, z)); }
            Unshut(p);
            p.Rim(3f);
            // (round 188) in pairs, one each side of the seam like everything else here: the cutters' stacks of slabs at the
            // oval's edge, and the mats of those who came to kneel on the mirror and look themselves in the eye
            ThingDef slabs = F("MirrorSlabs"), mat = F("KneelingMat");
            int pairs = 2;
            for (int t = 0; t < 40 && pairs > 0; t++)
            {
                float a = Rand.Range(195f, 345f);
                IntVec3 c = (p.MidV + new Vector3(Mathf.Sin(a * Mathf.Deg2Rad) * rx, 0f, Mathf.Cos(a * Mathf.Deg2Rad) * rz) * Rand.Range(1.03f, 1.08f)).ToIntVec3();
                IntVec3 m = new IntVec3(2 * cx - c.x, 0, c.z);
                if (c.x >= cx - 3 || !G_Room(p, slabs, c, 1) || !G_Room(p, slabs, m, 1) || !G_Joined(p, c, 60) || !G_Joined(p, m, 60)) continue;
                Put(p, slabs, c.x, c.z); Put(p, slabs, m.x, m.z); pairs--;
            }
            pairs = 2;
            for (int t = 0; t < 40 && pairs > 0; t++)
            {
                IntVec3 c = new Vector3(cx - Rand.Range(14f, rx * 0.7f), 0f, p.MidV.z + Rand.Range(-rz * 0.6f, rz * 0.6f)).ToIntVec3();
                IntVec3 m = new IntVec3(2 * cx - c.x, 0, c.z);
                if (c.InHorDistOf(p.mid, 16f) || !G_Room(p, mat, c, 1) || !G_Room(p, mat, m, 1) || !G_Joined(p, c, 60) || !G_Joined(p, m, 60)) continue;
                Put(p, mat, c.x, c.z); Put(p, mat, m.x, m.z); pairs--;
            }
            // (round 261) out on the glass sand round the oval, where the cutters threw what cracked under the chisel: heaps of
            // mirror shards, in pairs across the seam like everything else; the oval itself is left clear
            ThingDef shards = F("MirrorShards");
            List<Vector3> heaps = new List<Vector3>();
            int wantHeaps = Mathf.RoundToInt(p.Reach * 0.14f);
            for (int t = 0; t < wantHeaps * 12 && shards != null && heaps.Count < wantHeaps * 2; t++)
            {
                IntVec3 c = new IntVec3(Rand.Range(10, cx - 4), 0, Rand.Range(10, p.H - 10));
                IntVec3 m = new IntVec3(2 * cx - c.x, 0, c.z);
                if (!c.InBounds(p.map) || !m.InBounds(p.map) || c.GetTerrain(p.map) != p.lo || m.GetTerrain(p.map) != p.lo) continue;
                if (c.DistanceToEdge(p.map) < 8 || m.DistanceToEdge(p.map) < 8) continue;
                float ex = (c.x - p.MidV.x + 0.5f) / rx, ez = (c.z - p.MidV.z + 0.5f) / rz;
                if (ex * ex + ez * ez < 1.15f) continue;                                                  // off the oval, out on the sand
                bool ok = true;
                foreach (Vector3 o in heaps) if ((o - p.V(c)).magnitude < 10f) ok = false;
                if (!ok || !G_Room(p, shards, c, 1) || !G_Room(p, shards, m, 1) || !G_Joined(p, c, 60) || !G_Joined(p, m, 60)) continue;
                Put(p, shards, c.x, c.z); Put(p, shards, m.x, m.z);
                heaps.Add(p.V(c)); heaps.Add(p.V(m));
            }
            // (round 281) out on the oval itself, where the silver under the glass has lifted: blisters in the mirror, a
            // star of cracks across each, some burst and the silver leaf curling up out of them; they come in pairs across
            // the seam too, as if the floor could not help it, and keep off the ripples round the hole and the columns
            ThingDef blister = F("SilverBlister");
            List<Vector3> blisters = new List<Vector3>();
            int wantBl = Mathf.RoundToInt(p.Reach * 0.13f);
            for (int t = 0; t < wantBl * 15 && blister != null && blisters.Count < wantBl * 2; t++)
            {
                IntVec3 c = new IntVec3(Rand.Range(10, cx - 8), 0, Rand.Range(10, p.H - 10));
                IntVec3 m = new IntVec3(2 * cx - c.x, 0, c.z);
                if (!c.InBounds(p.map) || !m.InBounds(p.map) || c.GetTerrain(p.map) != p.main || m.GetTerrain(p.map) != p.main) continue;
                if (c.InHorDistOf(p.mid, 40f)) continue;                                                // off the ripples
                bool ok = true;
                foreach (Vector3 o in blisters) if ((o - p.V(c)).magnitude < 9f) ok = false;
                if (!ok || !G_Room(p, blister, c, 1) || !G_Room(p, blister, m, 1) || !G_Joined(p, c, 60) || !G_Joined(p, m, 60)) continue;
                Put(p, blister, c.x, c.z); Put(p, blister, m.x, m.z);
                blisters.Add(p.V(c)); blisters.Add(p.V(m));
            }
            // (round 298) and growing out on the glass sand, the one living thing here: honesty, the plant whose seed pods dry
            // to discs of silver you can see through, in clumps of two or three; and every clump has its twin across the
            // seam, stem for stem, as if the floor could not help it
            ThingDef honesty = F("Honesty");
            List<Vector3> clumps = new List<Vector3>();
            int wantHo = Mathf.RoundToInt(p.Reach * 0.2f);
            for (int t = 0; t < wantHo * 25 && honesty != null && clumps.Count < wantHo * 2; t++)
            {
                IntVec3 c = new IntVec3(Rand.Range(8, cx - 6), 0, Rand.Range(8, p.H - 8));
                if (!c.InBounds(p.map) || c.GetTerrain(p.map) != p.lo || c.DistanceToEdge(p.map) < 8) continue;
                float ex = (c.x - p.MidV.x + 0.5f) / rx, ez = (c.z - p.MidV.z + 0.5f) / rz;
                if (ex * ex + ez * ez < 1.12f) continue;                                                  // off the oval
                bool ok = true;
                foreach (Vector3 o in clumps) if ((o - p.V(c)).magnitude < 9f) ok = false;
                foreach (Vector3 o in heaps) if ((o - p.V(c)).magnitude < 4f) ok = false;
                if (!ok) continue;
                int put = 0;
                for (int k = 0, want = Rand.RangeInclusive(2, 3); k < want * 5 && put < want; k++)
                {
                    IntVec3 q = c + new IntVec3(Rand.RangeInclusive(-2, 2), 0, Rand.RangeInclusive(-2, 2));
                    IntVec3 m = new IntVec3(2 * cx - q.x, 0, q.z);
                    if (q.x >= cx - 1 || !q.InBounds(p.map) || !m.InBounds(p.map) || q.GetTerrain(p.map) != p.lo || m.GetTerrain(p.map) != p.lo) continue;
                    if (q.GetEdifice(p.map) != null || m.GetEdifice(p.map) != null) continue;
                    if (!G_Room(p, honesty, q, 1) || !G_Room(p, honesty, m, 1) || !G_Joined(p, q, 60) || !G_Joined(p, m, 60)) continue;
                    Put(p, honesty, q.x, q.z); Put(p, honesty, m.x, m.z);
                    put++;
                }
                if (put > 0) { clumps.Add(p.V(c)); clumps.Add(p.V(new IntVec3(2 * cx - c.x, 0, c.z))); }
            }
            // (round 321) and out on the oval, where the sand shows through between the rings of glass round the hole and
            // along the seam: silverweed rooted in the joints, silver side up when the draught turns it; in pairs across
            // the seam, and the ones on the seam itself alone, since they have no other side
            ThingDef silverweed = F("Silverweed");
            List<Vector3> weeds = new List<Vector3>();
            int wantSw = Mathf.RoundToInt(p.Reach * 0.22f);
            List<IntVec3> joints = new List<IntVec3>();
            foreach (IntVec3 c in p.map.AllCells)
            {
                if (c.x > cx || c.GetTerrain(p.map) != p.lo || c.InHorDistOf(p.mid, 11f)) continue;
                float ex = (c.x - p.MidV.x + 0.5f) / rx, ez = (c.z - p.MidV.z + 0.5f) / rz;
                if (ex * ex + ez * ez <= 0.9f) joints.Add(c);                                           // in the oval's joints, not the sand round it
            }
            joints.Shuffle();
            foreach (IntVec3 c in joints)
            {
                if (silverweed == null || weeds.Count >= wantSw * 2) break;
                bool seam = c.x == cx;
                IntVec3 m = new IntVec3(2 * cx - c.x, 0, c.z);
                if (!seam && (!m.InBounds(p.map) || m.GetTerrain(p.map) != p.lo)) continue;
                bool ok = true;
                foreach (Vector3 o in weeds) if ((o - p.V(c)).magnitude < 7f) ok = false;
                foreach (Vector3 o in blisters) if ((o - p.V(c)).magnitude < 4f) ok = false;
                if (!ok || !G_Room(p, silverweed, c, 1) || !G_Joined(p, c, 60)) continue;
                if (!seam && (!G_Room(p, silverweed, m, 1) || !G_Joined(p, m, 60))) continue;
                Put(p, silverweed, c.x, c.z); weeds.Add(p.V(c));
                if (!seam) { Put(p, silverweed, m.x, m.z); weeds.Add(p.V(m)); }
            }
            // (round 382) out on the oval past the ripples, where the floor's backing of tin and quicksilver has sweated up
            // through the cracks: beads and pools of quicksilver on the glass, in pairs across the seam like everything else;
            // clear of the blisters and the silverweed, the columns and the seam itself
            ThingDef quick = F("Quicksilver");
            for (int z = 8; quick != null && z < p.H - 8; z += 10)
                for (int x = 8; x < cx - 4; x += 10)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (c.x >= cx - 3) continue;
                    IntVec3 m = new IntVec3(2 * cx - c.x, 0, c.z);
                    if (!p.In(c) || !p.In(m) || p.Middle(c) || p.Solid(c) || p.Solid(m)) continue;
                    if (c.GetTerrain(p.map) != p.main || m.GetTerrain(p.map) != p.main) continue;
                    Vector3 v = p.V(c);
                    if ((v - p.MidV).magnitude < 40f || !Chance(0.6f)) continue;                        // off the ripples
                    bool ok = true;
                    foreach (Vector3 q in blisters) if ((q - v).magnitude < 5f) ok = false;
                    foreach (Vector3 q in weeds) if ((q - v).magnitude < 3f) ok = false;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 wq = new IntVec3(c.x + dx, 0, c.z + dz), wm = new IntVec3(m.x - dx, 0, m.z + dz);
                            if (p.In(wq) && wq.GetEdifice(p.map) != null) ok = false;
                            if (p.In(wm) && wm.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, quick, c, 0) || !G_Room(p, quick, m, 0) || !G_Joined(p, c, 60) || !G_Joined(p, m, 60)) continue;
                    Put(p, quick, c.x, c.z); Put(p, quick, m.x, m.z);
                }
            // (round 432) the glass sand round the oval and the oval past the ripples were still bare: sea glass on the sand,
            // and hand prints pressed up against the mirror from the other side of it; in pairs across the seam like
            // everything else, clear of the blisters and the silverweed, nor by the hole, nor beside anything standing
            ThingDef glassD = F("SeaGlass"), handD = F("PalmPrints");
            for (int sz = 7; glassD != null && handD != null && sz < p.H - 7; sz += 6)
                for (int sx = 7; sx < cx - 4; sx += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (c.x >= cx - 3) continue;
                    IntVec3 m = new IntVec3(2 * cx - c.x, 0, c.z);
                    if (!c.InBounds(p.map) || !m.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || m.DistanceToEdge(p.map) < 7) continue;
                    if (p.Middle(c) || p.Middle(m) || p.Solid(c) || p.Solid(m) || c.GetEdifice(p.map) != null || m.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    if (m.GetTerrain(p.map) != tf) continue;
                    Vector3 v = p.V(c);
                    ThingDef what;
                    if (tf == p.lo && (v - p.MidV).magnitude > 40f) { if (!Chance(0.45f)) continue; what = glassD; }         // the sand round the oval, not the ripples
                    else if (tf == p.main && (v - p.MidV).magnitude > 40f) { if (!Chance(0.3f)) continue; what = handD; }
                    else continue;
                    bool ok = true;
                    foreach (Vector3 q in blisters) if ((q - v).magnitude < 4f) ok = false;
                    foreach (Vector3 q in weeds) if ((q - v).magnitude < 3f) ok = false;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 wq = new IntVec3(c.x + dx, 0, c.z + dz), wm = new IntVec3(m.x - dx, 0, m.z + dz);
                            if (!wq.InBounds(p.map) || wq.GetEdifice(p.map) != null) ok = false;
                            if (!wm.InBounds(p.map) || wm.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Room(p, what, m, 0) || !G_Joined(p, c, 60) || !G_Joined(p, m, 60)) continue;
                    Put(p, what, c.x, c.z); Put(p, what, m.x, m.z);
                }
            // (14 Dec) THE SUMMONED: pages of a mirror cutter's ledger, lying on the glass sand round the oval, that give away
            // how the Other is called up (PitLoreNotes, PitTheOther.cs): five of them, not in pairs (they blew there); clear
            // of the hole and of anything standing
            ThingDef ledger = F("CuttersLedger");
            int pages = 5;
            for (int t = 0; t < 400 && ledger != null && pages > 0; t++)
            {
                IntVec3 c = new IntVec3(Rand.RangeInclusive(8, p.W - 9), 0, Rand.RangeInclusive(8, p.H - 9));
                if (!p.In(c) || c.DistanceToEdge(p.map) < 8 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || c.InHorDistOf(p.mid, p.keep + 8f)) continue;
                if (c.GetTerrain(p.map) != p.lo || (p.V(c) - p.MidV).magnitude < 40f) continue;
                bool ok = true;
                for (int dx = -1; dx <= 1 && ok; dx++)
                    for (int dz = -1; dz <= 1 && ok; dz++)
                    {
                        IntVec3 n2 = new IntVec3(c.x + dx, 0, c.z + dz);
                        if (!n2.InBounds(p.map) || n2.GetEdifice(p.map) != null) ok = false;
                    }
                if (!ok || !G_Room(p, ledger, c, 0) || !G_Joined(p, c, 60)) continue;
                Put(p, ledger, c.x, c.z);
                pages--;
            }
            // (round 524) the ripples round the hole were kept clear and stayed bare: between the inner rings the stubs of
            // the candles a vigil set out round the hole and let burn down; out between the wider rings the hand mirrors
            // laid face down by those who came to the edge and could not look. In pairs across the seam like everything
            // else; not on the rings themselves, the seam, the hole, or beside anything standing
            ThingDef candD = F("VigilCandles"), faceD = F("FacedownMirrors");
            float[] ringsAt = { 13f, 19f, 27f, 37f };
            for (int sz = p.mid.z - 40; candD != null && faceD != null && sz <= p.mid.z + 40; sz += 4)
                for (int sx = cx - 40; sx < cx - 2; sx += 4)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-1, 1), 0, sz + Rand.RangeInclusive(-1, 1));
                    if (c.x >= cx - 2) continue;
                    IntVec3 m = new IntVec3(2 * cx - c.x, 0, c.z);
                    if (!p.In(c) || !p.In(m) || c.DistanceToEdge(p.map) < 7 || m.DistanceToEdge(p.map) < 7) continue;
                    if (p.Middle(c) || p.Middle(m) || p.Solid(c) || p.Solid(m) || c.GetEdifice(p.map) != null || m.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 3f) || c.GetTerrain(p.map) != p.main || m.GetTerrain(p.map) != p.main) continue;
                    float d = (p.V(c) - p.MidV).magnitude;
                    if (d > 39f) continue;
                    bool onRing = false;
                    foreach (float r in ringsAt) if (Mathf.Abs(d - r) < 1.6f) onRing = true;
                    if (onRing) continue;
                    ThingDef what;
                    if (d < 19f) { if (!Chance(0.7f)) continue; what = candD; }
                    else { if (!Chance(0.42f)) continue; what = faceD; }
                    int near = 0;
                    for (int dx = -4; dx <= 4; dx++)
                        for (int dz = -4; dz <= 4; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (q.InBounds(p.map) && q.GetEdifice(p.map) != null) near++;
                        }
                    if (near >= 3) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 wq = new IntVec3(c.x + dx, 0, c.z + dz), wm = new IntVec3(m.x - dx, 0, m.z + dz);
                            if (!wq.InBounds(p.map) || wq.GetEdifice(p.map) != null) ok = false;
                            if (!wm.InBounds(p.map) || wm.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Room(p, what, m, 0) || !G_Joined(p, c, 60) || !G_Joined(p, m, 60)) continue;
                    Put(p, what, c.x, c.z); Put(p, what, m.x, m.z);
                }
            // (round 535) still a twenty-fifth bare, out past the ripples: on the mirror, empty gilt frames laid flat on it,
            // framing nothing but the floor's own reflection, by someone who wanted to keep a piece of it; out on the glass
            // sand, the silvered plates the first mirror-makers used, gone black with tarnish. In pairs across the seam, or
            // one on the seam itself; wherever nothing stands within five cells of either
            ThingDef frameD = F("EmptyFrames"), plateD = F("TarnishedPlates");
            for (int sz = 6; frameD != null && plateD != null && sz < p.H - 6; sz += 4)
                for (int sx = 6; sx <= cx + 2; sx += 4)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-1, 1), 0, sz + Rand.RangeInclusive(-1, 1));
                    if (c.x >= cx - 3) c = new IntVec3(cx, 0, c.z);                 // on the seam: one, its own reflection
                    IntVec3 m = new IntVec3(2 * cx - c.x, 0, c.z);
                    if (!p.In(c) || !p.In(m) || c.DistanceToEdge(p.map) < 7 || m.DistanceToEdge(p.map) < 7) continue;
                    if (p.Middle(c) || p.Middle(m) || p.Solid(c) || p.Solid(m) || c.GetEdifice(p.map) != null || m.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f) || (p.V(c) - p.MidV).magnitude < 40f) continue;
                    TerrainDef t = c.GetTerrain(p.map);
                    if (t != m.GetTerrain(p.map) || (t != p.main && t != p.lo)) continue;
                    if (H_Near(p, c, 5) > 0 || H_Near(p, m, 5) > 0 || !Chance(0.7f)) continue;
                    ThingDef what = t == p.main ? frameD : plateD;
                    if (!G_Room(p, what, c, 0) || !G_Room(p, what, m, 0) || !G_Joined(p, c, 60) || !G_Joined(p, m, 60)) continue;
                    Put(p, what, c.x, c.z);
                    if (m != c) Put(p, what, m.x, m.z);
                }
        }

        // ---------------------------------------------------------------- the prism caves
        static void H_Facet(PitPlan p, Vector3 c, float r, Action<IntVec3> act)
        {
            int sides = Rand.RangeInclusive(5, 8);
            float[] rad = new float[sides]; float turn = Rand.Range(0f, 360f);
            for (int i = 0; i < sides; i++) rad[i] = r * Rand.Range(0.75f, 1.15f);
            p.Disc(c, r * 1.2f, delegate(IntVec3 cell)
            {
                Vector3 d = p.V(cell) - c;
                float a = Mathf.Repeat(d.AngleFlat() - turn, 360f) / 360f * sides;
                int i0 = Mathf.FloorToInt(a) % sides, i1 = (i0 + 1) % sides;
                float f = a - Mathf.Floor(a);
                // the straight edge between two corners: a chord, not an arc, so the room is cut like a crystal
                float half = Mathf.PI / sides;
                float edge = Mathf.Lerp(rad[i0], rad[i1], f) * Mathf.Cos(half) / Mathf.Cos((f - 0.5f) * 2f * half);
                if (d.magnitude <= edge + 0.3f) act(cell);
            });
        }
        static void PrismLayout(PitPlan p)
        {
            p.ownExtras = true;
            foreach (IntVec3 c in p.map.AllCells) { p.Floor(c, p.main); p.Rock(c); }
            List<Vector3> rooms = new List<Vector3>(); List<float> sizes = new List<float>();
            rooms.Add(p.MidV); sizes.Add(21f);
            for (int t = 0; t < 600 && rooms.Count < 30; t++)
            {
                float r = Rand.Range(11f, 25f);
                Vector3 v = H_Spot(p, 30f, r * 0.7f + 5f, rooms, r + 16f);
                if (!H_Ok(p, v)) continue;
                rooms.Add(v); sizes.Add(r);
            }
            // the light split into its colours: bands across every chamber, all lying the same way
            TerrainDef[] bands = { p.hi, p.main, p.lo, p.main };
            Vector3 beam = Vector3Utility.FromAngleFlat(Rand.Range(0f, 180f));
            for (int i = 0; i < rooms.Count; i++)
            {
                Vector3 c0 = rooms[i];
                H_Facet(p, c0, sizes[i], delegate(IntVec3 c) { p.Clear(c); p.Floor(c, bands[((Mathf.FloorToInt(H_Dot(p.V(c), beam) / 3f) % bands.Length) + bands.Length) % bands.Length]); });
                if (i == 0) continue;
                // a straight passage to the nearest chamber already joined up, and now and then a second one
                int best = 0; float bd = 1e9f;
                for (int j = 0; j < i; j++) { float d = (rooms[j] - c0).magnitude; if (d < bd) { bd = d; best = j; } }
                p.Line(c0, rooms[best], 4.2f, delegate(IntVec3 c) { if (p.In(c)) { p.Clear(c); p.Floor(c, p.lo); } });
                if (Chance(0.15f)) { int j = Rand.Range(0, i); p.Line(c0, rooms[j], 2.6f, delegate(IntVec3 c) { if (p.In(c)) { p.Clear(c); p.Floor(c, p.lo); } }); }
            }
            ThingDef prism = F("Prism");
            // crystals grow from the walls of every chamber, and stand in clusters in the middle of the big ones
            foreach (IntVec3 c in p.map.AllCells)
            {
                if (!p.In(c) || p.Solid(c) || p.Middle(c) || !Chance(0.1f)) continue;
                bool wall = false;
                // (round 189) the rock wall only: counting crystals already grown as wall let them chain right across a
                // passage and shut a chamber off
                for (int i = 0; i < 4; i++) { IntVec3 o = c + GenAdj.CardinalDirections[i]; if (o.InBounds(p.map) && p.Solid(o) && (o.GetEdifice(p.map) == null || o.GetEdifice(p.map).def != prism)) wall = true; }
                if (wall && (p.V(c) - p.MidV).magnitude > p.keep + 3f) Put(p, prism, c.x, c.z);
            }
            // (round 578) in one or two of the biggest chambers, far from the middle, a great prism stands where the cluster
            // of crystals would be
            List<int> greatIn = new List<int>();
            for (int i = 1; i < rooms.Count; i++) if (sizes[i] > 16f && (rooms[i] - p.MidV).magnitude > p.keep + 20f) greatIn.Add(i);
            greatIn.Shuffle();
            int wantGreat = Rand.RangeInclusive(1, 2);
            if (greatIn.Count > wantGreat) greatIn.RemoveRange(wantGreat, greatIn.Count - wantGreat);
            for (int i = 1; i < rooms.Count; i++)
                if (sizes[i] > 10f && !greatIn.Contains(i)) for (int k = 0; k < 5; k++) H_Put(p, prism, rooms[i] + Vector3Utility.FromAngleFlat(k * 72f + Rand.Range(-20f, 20f)) * Rand.Range(0.5f, 2.2f));
            ThingDef greatD = F("GreatPrism"), tripodD = F("SurveyTripod");
            ThingDef[] spectrum = { F("SpectrumRed"), F("SpectrumGold"), F("SpectrumGreen"), F("SpectrumBlue") };
            List<IntVec3> greatAt = new List<IntVec3>();
            foreach (int i in greatIn)
            {
                IntVec3 c = rooms[i].ToIntVec3();
                if (greatD == null || !c.InBounds(p.map) || p.Middle(c)) continue;
                bool clear = true;
                foreach (IntVec3 q in GenAdj.OccupiedRect(c, Rot4.North, greatD.size)) if (!q.InBounds(p.map) || p.Solid(q) || q.GetEdifice(p.map) != null) clear = false;
                if (!clear) continue;
                Put(p, greatD, c.x, c.z);
                greatAt.Add(c);
            }
            Unshut(p);
            p.Rim(3f);
            // (round 578) what it does with the light: the beam that bands every chamber goes into the great prism and comes
            // out of the far side split, a fan of coloured light lying across the floor, red at one edge and blue at the
            // other, and on the near side, a surveyor's tripod somebody set up to look at it through a lens and left
            for (int g = 0; g < greatAt.Count; g++)
            {
                IntVec3 c = greatAt[g];
                Vector3 cv = p.V(c);
                Vector3 side = Vector3Utility.FromAngleFlat(Vector3Utility.AngleFlat(beam) + 90f);
                float flip = Rand.Bool ? 1f : -1f;
                for (float d = 4f; d <= 15f; d += 2.6f)
                    for (int band = 0; band < spectrum.Length; band++)
                    {
                        if (spectrum[band] == null) continue;
                        float off = (band - (spectrum.Length - 1) * 0.5f) * (0.9f + d * 0.16f);      // the fan opens as it goes
                        IntVec3 q = (cv + beam * d * flip + side * off + new Vector3(Rand.Range(-0.4f, 0.4f), 0f, Rand.Range(-0.4f, 0.4f))).ToIntVec3();
                        if (!p.In(q) || p.Solid(q) || p.Middle(q) || q.GetEdifice(p.map) != null || q.InHorDistOf(p.mid, p.keep + 4f)) continue;
                        Put(p, spectrum[band], q.x, q.z);
                    }
                if (tripodD == null) continue;
                for (int t = 0; t < 10; t++)
                {
                    IntVec3 q = (cv - beam * flip * Rand.Range(5f, 7.5f) + side * Rand.Range(-2f, 2f)).ToIntVec3();
                    if (!p.In(q) || q.InHorDistOf(p.mid, p.keep + 6f) || !G_Room(p, tripodD, q, 1) || !G_Joined(p, q, 60)) continue;
                    Put(p, tripodD, q.x, q.z);
                    break;
                }
            }
            // (round 189) the lens grinders' workshops: in two or three of the bigger chambers, a treadle grinder off to one
            // side of the crystals in the middle, and a crate or two of lenses packed beside it
            ThingDef grinder = F("LensGrinder"), packed = F("PackedLenses");
            List<int> order = new List<int>();
            for (int i = 1; i < rooms.Count; i++) if (sizes[i] > 14f) order.Add(i);
            order.Shuffle();
            int shops = Rand.RangeInclusive(2, 3);
            List<IntVec3> shopAt = new List<IntVec3>();                                    // (round 476) where the grinders stand
            foreach (int i in order)
            {
                if (shops <= 0) break;
                for (int t = 0; t < 12; t++)
                {
                    Vector3 at = rooms[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(5f, 8f);
                    IntVec3 c = at.ToIntVec3();
                    if (!G_Room(p, grinder, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, grinder, c.x, c.z); shops--; shopAt.Add(c);
                    int n = Rand.RangeInclusive(1, 2);
                    for (int u = 0; u < 12 && n > 0; u++)
                    {
                        IntVec3 b2 = c + new IntVec3(Rand.RangeInclusive(-3, 3), 0, Rand.RangeInclusive(-3, 3));
                        if (b2.InHorDistOf(c, 1.5f) || !G_Room(p, packed, b2, 1) || !G_Joined(p, b2, 60)) continue;
                        Put(p, packed, b2.x, b2.z); n--;
                    }
                    break;
                }
            }
            // (round 476) the floors of the big chambers were bare round the crystals standing in the middle: near the
            // clusters, shards that fell off them, broken on the floor; further out in the chamber, geodes split open on
            // the striped floor, lined with crystal; and round the grinders, the lenses they spoilt and threw down. Only
            // in a chamber, never near the middle or crowding what is down
            ThingDef shardD = F("CrystalShards"), geodeD = F("SplitGeodes"), rejectD = F("RejectLenses");
            for (int z = 8; z < p.H - 8; z += 5)
                for (int x = 8; x < p.W - 8; x += 5)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    Vector3 v = p.V(c);
                    float inRoom = 999f, roomR = 0f;
                    for (int i = 1; i < rooms.Count; i++)
                    {
                        float dd = (v - rooms[i]).magnitude / sizes[i];
                        if (dd < inRoom) { inRoom = dd; roomR = sizes[i]; }
                    }
                    bool byShop = false;
                    for (int i = 0; i < shopAt.Count && !byShop; i++) if (c.InHorDistOf(shopAt[i], 10f)) byShop = true;
                    ThingDef what = null;
                    if (byShop && Chance(0.6f)) what = rejectD;
                    else if (inRoom < 0.75f && roomR > 10f)
                    {
                        if (inRoom * roomR < 7f) { if (Chance(0.45f)) what = shardD; }
                        else if (Chance(0.35f)) what = geodeD;
                    }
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
        }

        // ---------------------------------------------------------------- the fossil bed
        static void FossilLayout(PitPlan p)
        {
            p.ownExtras = true;
            Perlin n = new Perlin(0.04, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            float ang = Rand.Range(0f, 180f);
            Vector3 dir = Vector3Utility.FromAngleFlat(ang), side = Vector3Utility.FromAngleFlat(ang + 90f);
            ThingDef slab = F("Fossil");
            int[] gapAt = new int[64];
            for (int i = 0; i < gapAt.Length; i++) gapAt[i] = Rand.Range(0, 34);
            // the strata: bands of stone the width of a cart track, one after another across the layer; every third band
            // stands up as a scarp, broken through here and there, the slabs weathering out of its face
            List<IntVec3> faces = new List<IntVec3>();
            foreach (IntVec3 c in p.map.AllCells)
            {
                Vector3 v = p.V(c) - p.MidV;
                float along = H_Dot(v, dir), s = H_Dot(v, side) + Mathf.Sin(along * 0.025f) * 9f + (float)n.GetValue(c.x, 0, c.z) * 3f;
                int band = Mathf.FloorToInt(s / 7f);
                int m3 = ((band % 3) + 3) % 3;
                p.Floor(c, m3 == 0 ? p.hi : m3 == 1 ? p.main : p.lo);
                float inBand = s - band * 7f;
                if (m3 == 0 && inBand < 1.8f)
                {
                    int ridge = ((band / 3) % 64 + 64) % 64;
                    if (Mathf.Repeat(along + gapAt[ridge], 34f) < 5f) continue;                 // a way through
                    if (!p.Middle(c) && !c.InHorDistOf(p.mid, p.keep + 4f)) p.Rock(c);
                }
                else if (m3 == 0 && inBand < 2.8f && Chance(0.05f)) faces.Add(c);
            }
            foreach (IntVec3 c in faces) Put(p, slab, c.x, c.z);
            // a great skeleton lying in one bedding plane, picked out in the paler stone: skull, backbone, ribs, paddles
            Vector3 at = p.MidV + side * Rand.Range(30f, 50f) * (Rand.Bool ? 1f : -1f) + dir * Rand.Range(-20f, 20f);
            Vector3 head = at + dir * 30f, tail = at - dir * 36f;
            p.Line(tail, head, 1.6f, delegate(IntVec3 c) { if (!p.Middle(c)) { p.Clear(c); p.Floor(c, p.hi); } });
            for (float u = -18f; u <= 14f; u += 3f)
            {
                float len = Mathf.Lerp(4f, 11f, 1f - Mathf.Abs(u + 2f) / 18f);
                for (int sg = -1; sg <= 1; sg += 2)
                    p.Line(at + dir * u, at + dir * (u - 2.5f) + side * (sg * len), 1f, delegate(IntVec3 c) { if (!p.Middle(c)) { p.Clear(c); p.Floor(c, p.hi); } });
            }
            p.Ring(head + dir * 4f, 4.5f, 0, 0f, delegate(IntVec3 c) { if (!p.Middle(c)) { p.Clear(c); p.Floor(c, p.hi); } });
            p.Disc(head + dir * 5f + side * 1.6f, 1.1f, delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, p.lo); });
            p.Line(head + dir * 8f, head + dir * 15f, 2f, delegate(IntVec3 c) { if (!p.Middle(c)) { p.Clear(c); p.Floor(c, p.hi); } });   // the long jaw
            for (int sg = -1; sg <= 1; sg += 2)
                foreach (float u in new[] { 10f, -14f })
                    for (int k = 0; k < 3; k++)
                        p.Line(at + dir * u + side * (sg * 6f), at + dir * (u - 5f - k * 1.5f) + side * (sg * (10f + k)), 1f, delegate(IntVec3 c) { if (!p.Middle(c)) { p.Clear(c); p.Floor(c, p.hi); } });
            // and two great coiled shells
            List<Vector3> shells = new List<Vector3>();
            for (int k = 0; k < 2; k++)
            {
                Vector3 sc = PlaceSpot(p, 24, 30f);
                shells.Add(sc);
                for (float a = 0f; a < 1080f; a += 4f)
                {
                    float r = 1.2f * Mathf.Pow(1.00215f, a);
                    p.Disc(sc + Vector3Utility.FromAngleFlat(a) * r, 0.7f, delegate(IntVec3 c) { if (!p.Middle(c)) { p.Clear(c); p.Floor(c, p.hi); } });
                    if (a % 40f < 4f) p.Line(sc + Vector3Utility.FromAngleFlat(a) * r, sc + Vector3Utility.FromAngleFlat(a) * r * 0.72f, 1f, delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, p.hi); });
                }
            }
            Unshut(p);
            p.Rim(4f);
            G_Tidy(p, 12);          // (round 338) a pocket the rim sometimes shuts in against a scarp's end: filled
            // the dig someone left at the great skeleton: bones dug round and jacketed in plaster along its flanks, never
            // lifted, and the diggers' rack of picks and chisels by the skull; a jacket or two at each coiled shell too
            ThingDef jacket = F("PlasterJackets"), rack = F("ChiselRack");
            int jackets = Rand.RangeInclusive(3, 4);
            for (int t = 0; t < 40 && jackets > 0; t++)
            {
                IntVec3 c = (at + dir * Rand.Range(-18f, 14f) + side * (Rand.Bool ? 1f : -1f) * Rand.Range(12f, 16f)).ToIntVec3();
                if (!G_Room(p, jacket, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, jacket, c.x, c.z); jackets--;
            }
            for (int t = 0; t < 30; t++)
            {
                IntVec3 c = (head + side * (Rand.Bool ? 1f : -1f) * Rand.Range(7f, 11f) + dir * Rand.Range(-4f, 6f)).ToIntVec3();
                if (!G_Room(p, rack, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, rack, c.x, c.z); break;
            }
            foreach (Vector3 sc in shells)
                for (int t = 0; t < 20; t++)
                {
                    IntVec3 c = (sc + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(10f, 13f)).ToIntVec3();
                    if (!G_Room(p, jacket, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, jacket, c.x, c.z); break;
                }
            // (round 338) the scree at the foot of each scarp, in front of the face the slabs weather out of, and the
            // thunderbolts lying in it: a fan every few strides along the scarps, never on the great skeleton or the shells
            ThingDef bolts = F("Thunderbolts");
            List<IntVec3> foot = new List<IntVec3>();
            foreach (IntVec3 c in p.map.AllCells)
            {
                if (c.DistanceToEdge(p.map) < 8 || p.Solid(c) || p.Middle(c)) continue;
                Vector3 v = p.V(c) - p.MidV;
                float along = H_Dot(v, dir), s = H_Dot(v, side) + Mathf.Sin(along * 0.025f) * 9f + (float)n.GetValue(c.x, 0, c.z) * 3f;
                int band = Mathf.FloorToInt(s / 7f);
                float inBand = s - band * 7f;
                if (((band % 3) + 3) % 3 == 0 && inBand > 2.8f && inBand < 4.6f) foot.Add(c);
            }
            foot.Shuffle();
            List<Vector3> fans = new List<Vector3>();
            int wantF = Mathf.RoundToInt(p.Reach * 0.6f);
            Vector3 bone = head - tail;
            foreach (IntVec3 c in foot)
            {
                if (bolts == null || fans.Count >= wantF) break;
                Vector3 cv = p.V(c);
                float tb = Mathf.Clamp01(G_Dot(cv - tail, bone) / G_Dot(bone, bone));
                if ((tail + bone * tb - cv).magnitude < 16f) continue;
                bool ok = true;
                foreach (Vector3 o in shells) if ((o - cv).magnitude < 16f) ok = false;
                foreach (Vector3 o in fans) if ((o - cv).magnitude < 7f) ok = false;
                if (!ok || c.GetEdifice(p.map) != null || !G_Room(p, bolts, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, bolts, c.x, c.z);
                fans.Add(cv);
            }
            // (round 429) the open strata between the scarps were still bare: little ammonites weathering out of one band,
            // crinoid stems out of the other; never on the great skeleton or the coiled shells, nor by the hole, nor beside
            // anything standing
            ThingDef ammD = F("SmallAmmonites"), crinD = F("CrinoidBeads");
            for (int sx = 7; ammD != null && crinD != null && sx < p.W - 7; sx += 6)
                for (int sz = 7; sz < p.H - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    Vector3 cv = p.V(c);
                    float tb = Mathf.Clamp01(G_Dot(cv - tail, bone) / G_Dot(bone, bone));
                    if ((tail + bone * tb - cv).magnitude < 14f) continue;
                    bool ok = true;
                    foreach (Vector3 o in shells) if ((o - cv).magnitude < 14f) ok = false;
                    if (!ok) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    ThingDef what;
                    if (tf == p.main) { if (!Chance(0.42f)) continue; what = ammD; }
                    else if (tf == p.lo) { if (!Chance(0.42f)) continue; what = crinD; }
                    else continue;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 527) still bare: the stone round the great skeleton and the shells, which round 429 keeps clear of, and
            // stretches of the grey band. Round the bones and the shells, the diggers' grid: squares of string pegged out
            // on the stone, a trowel, a brush, a sieve, never on a bone; out on the grey, the trace fossils, the tracks of
            // things that walked the old sea floor and the burrows of worms in it. Never beside anything standing
            ThingDef gridD = F("DigGrid"), traceD = F("TraceFossils");
            for (int sx = 9; gridD != null && traceD != null && sx < p.W - 7; sx += 5)
                for (int sz = 9; sz < p.H - 7; sz += 5)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-1, 1), 0, sz + Rand.RangeInclusive(-1, 1));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f)) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    if (tf == p.hi) continue;                                                          // a bone, or the pale band
                    Vector3 cv = p.V(c);
                    float tb = Mathf.Clamp01(G_Dot(cv - tail, bone) / G_Dot(bone, bone));
                    float toBone = (tail + bone * tb - cv).magnitude, toShell = 999f;
                    foreach (Vector3 o in shells) toShell = Mathf.Min(toShell, (o - cv).magnitude);
                    ThingDef what = null;
                    if ((toBone >= 3f && toBone < 14f) || (toShell >= 7f && toShell < 14f)) { if (Chance(0.5f)) what = gridD; }
                    else if (toBone >= 14f && toShell >= 14f && tf == p.main && Chance(0.3f)) what = traceD;
                    if (what == null || H_Near(p, c, 1) > 0 || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 581) the diggers got the skull out of the ground and no further. From the skull a drag track runs out
            // across the bands, away from the hole, worn into the stone the darker grey, to where the sledge they were
            // hauling it on stuck against the first scarp, the jacketed skull still roped on; and off on the hole's side of
            // the skeleton, the camp they lived in while they dug, a tent and a ring of hearth stones
            ThingDef sledD = F("SkullSledge"), tentD = F("DiggersTent"), hearthD = F("DiggersHearth");
            float sgn = H_Dot(at - p.MidV, side) >= 0f ? 1f : -1f;
            Vector3 skull = head + dir * 4f, drag = skull + side * (sgn * 6f);
            List<IntVec3> track = new List<IntVec3>();
            for (int k = 0; k < 60; k++)
            {
                IntVec3 c = (drag + side * (sgn * k)).ToIntVec3();
                if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 9) break;
                if (p.Solid(c)) { if (track.Count < 4 && k < 16) { track.Clear(); continue; } break; }   // a scarp hard by the skull: the track starts past it
                track.Add(c);
            }
            if (sledD != null && track.Count >= 4)
            {
                for (int k = 0; k < track.Count - 3; k++)
                    p.Disc(p.V(track[k]), 0.9f, delegate(IntVec3 c) { if (!p.Middle(c) && !p.Solid(c) && c.GetTerrain(p.map) != p.hi) p.Floor(c, p.lo); });
                bool stuck = false;
                for (int k = track.Count - 2; !stuck && k >= track.Count - 14 && k >= 0; k--)
                    foreach (IntVec3 o in new[] { IntVec3.Zero, IntVec3.North, IntVec3.South, IntVec3.East, IntVec3.West })
                    {
                        IntVec3 c = track[k] + o;
                        if (H_Near(p, c, 1) > 0 || !G_Room(p, sledD, c, 0) || !G_Joined(p, c, 60)) continue;
                        PutBig(p, sledD, c);
                        if (c.GetEdifice(p.map) != null) { stuck = true; break; }
                    }
            }
            Vector3 camp = at - side * (sgn * Rand.Range(20f, 26f)) + dir * Rand.Range(-10f, 10f);
            for (int t = 0; tentD != null && t < 40; t++)
            {
                IntVec3 c = (camp + new Vector3(Rand.Range(-6f, 6f), 0f, Rand.Range(-6f, 6f))).ToIntVec3();
                if (c.InHorDistOf(p.mid, p.keep + 6f) || H_Near(p, c, 3) > 0 || !G_Room(p, tentD, c, 1) || !G_Joined(p, c, 80)) continue;
                PutBig(p, tentD, c);
                if (c.GetEdifice(p.map) == null) continue;
                for (int u = 0; hearthD != null && u < 20; u++)
                {
                    IntVec3 h = c + new IntVec3(Rand.RangeInclusive(-4, 4), 0, Rand.RangeInclusive(-4, 4));
                    if (h.InHorDistOf(c, 2.9f) || H_Near(p, h, 1) > 0 || !G_Room(p, hearthD, h, 0) || !G_Joined(p, h, 60)) continue;
                    Put(p, hearthD, h.x, h.z); break;
                }
                break;
            }
        }

        // ---------------------------------------------------------------- the fallen stars
        static void H_Rays(PitPlan p, Vector3 c, float r, int count, float reach)
        {
            for (int k = 0; k < count; k++)
            {
                float a = Rand.Range(0f, 360f), len = r * Rand.Range(reach * 0.5f, reach);
                Vector3 d = Vector3Utility.FromAngleFlat(a);
                for (float u = r + 1.5f; u < r + len; u += 0.8f)
                    if (Chance(1f - (u - r) / len * 0.7f)) Pad(p, c + d * u + Vector3Utility.FromAngleFlat(a + 90f) * Rand.Range(-1f, 1f), Mathf.Lerp(1.4f, 0.5f, (u - r) / len), p.hi);
            }
        }
        static void StarfallLayout(PitPlan p)
        {
            p.ownExtras = true;
            H_AllFloor(p, p.main);
            ThingDef star = F("Starstone");
            List<Vector3> hits = new List<Vector3>();
            List<Vector3> craters = new List<Vector3>(), gouges = new List<Vector3>(), gougeDir = new List<Vector3>();
            List<float> craterR = new List<float>();
            for (int i = 0; i < 6; i++)
            {
                float r = i == 0 ? 14f : Rand.Range(6f, 11f);
                Vector3 c = H_Spot(p, r + 26f, r + 14f, hits, r + 34f);
                if (!H_Ok(p, c)) continue;
                hits.Add(c); craters.Add(c); craterR.Add(r);
                H_Rays(p, c, r, Rand.Range(8, 14), 4.5f);
                p.Disc(c, r + 3f, delegate(IntVec3 cell) { if (Chance(0.8f)) H_Floor(p, cell, p.hi); });                 // the blanket of thrown dust
                p.Disc(c, r, delegate(IntVec3 cell) { H_Floor(p, cell, p.main); });
                p.Ring(c, r + 0.6f, 2, 3f, delegate(IntVec3 cell) { if (Chance(0.85f)) p.Rock(cell); });
                H_Put(p, star, c);
                for (int k = 0; k < 3; k++) H_Put(p, star, c + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(2f, r * 0.6f));
                if (i == 0)
                {
                    // its strewn field: a long ellipse of small stones thrown on beyond it, each in its own splash
                    Vector3 d = Vector3Utility.FromAngleFlat((p.MidV - c).AngleFlat() + (Rand.Bool ? 55f : -55f));
                    for (int k = 0; k < 22; k++)
                    {
                        Vector3 s = c + d * Rand.Range(r + 10f, r + 50f) + new Vector3(d.z, 0f, -d.x) * Rand.Range(-10f, 10f);
                        if (!p.In(s.ToIntVec3())) continue;
                        Pad(p, s, 1.6f, p.hi); H_Put(p, star, s);
                    }
                }
            }
            // stones that came in low: a long gouge torn across the floor, its lips of silver dust, the star at the end of it
            for (int i = 0; i < 3; i++)
            {
                Vector3 end = H_Spot(p, 30f, 20f, hits, 26f);
                if (!H_Ok(p, end)) continue;
                hits.Add(end);
                Vector3 d = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)), sd = new Vector3(d.z, 0f, -d.x);
                float len = Rand.Range(30f, 55f);
                gouges.Add(end); gougeDir.Add(d);
                for (float u = 0f; u < len; u += 0.7f)
                {
                    float w = Mathf.Lerp(4.2f, 1.2f, u / len);
                    Vector3 at = end - d * u;
                    p.Disc(at, w / 2f, delegate(IntVec3 c) { H_Floor(p, c, p.main); p.Clear(c); });
                    for (int sg = -1; sg <= 1; sg += 2) { Pad(p, at + sd * (sg * (w / 2f + 1f)), 0.9f, p.hi); if (Chance(0.12f)) p.Rock((at + sd * (sg * (w / 2f + 2.2f))).ToIntVec3()); }
                }
                p.Disc(end + d * 2f, 3.5f, delegate(IntVec3 c) { if (Chance(0.7f)) H_Floor(p, c, p.hi); });
                H_Put(p, star, end);
            }
            // fine silver dust drifted thin over the black
            Perlin n = new Perlin(0.06, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            foreach (IntVec3 c in p.map.AllCells) if (n.GetValue(c.x, 0, c.z) > 0.55f && Chance(0.5f)) H_Floor(p, c, p.hi);
            Unshut(p);
            p.Rim(4f);
            // the people who came for them: sledges of broken star-iron left in the gouges, too heavy to drag the last of
            // the way, and small cairns of wishes on the lips of the craters
            ThingDef sledge = F("HaulingSledge"), cairn = F("WishCairn");
            for (int i = 0; i < gouges.Count && i < 2; i++)
                for (int t = 0; t < 20; t++)
                {
                    Vector3 d = gougeDir[i];
                    IntVec3 c = (gouges[i] - d * Rand.Range(6f, 14f) + new Vector3(d.z, 0f, -d.x) * Rand.Range(-1f, 1f)).ToIntVec3();
                    if (!G_Room(p, sledge, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, sledge, c.x, c.z); break;
                }
            int cairns = Rand.RangeInclusive(3, 5);
            for (int t = 0; t < 60 && cairns > 0 && craters.Count > 0; t++)
            {
                int i = Rand.Range(0, craters.Count);
                IntVec3 c = (craters[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (craterR[i] + Rand.Range(2.5f, 4.5f))).ToIntVec3();
                if (!G_Room(p, cairn, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, cairn, c.x, c.z); cairns--;
            }
            // (round 232) tektites, the floor melted and flung out by the falls, lying in the dust out beyond the craters
            ThingDef tek = F("Tektites");
            List<Vector3> teks = new List<Vector3>();
            int ntek = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < ntek * 8 && tek != null && teks.Count < ntek; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 12f).ToIntVec3();
                Vector3 v = p.V(c);
                bool ok = true;
                for (int i = 0; i < craters.Count && ok; i++) if ((craters[i] - v).magnitude < craterR[i] + 3f) ok = false;
                foreach (Vector3 o in teks) if ((o - v).magnitude < 9f) ok = false;
                if (!ok || !G_Room(p, tek, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, tek, c.x, c.z);
                teks.Add(v);
            }
            // (round 264) prospectors after the small stars that made no crater: a grid of test holes dug through the dust,
            // rows six strides apart squared off to a line, some holes never dug; two or three grids out on the open black,
            // clear of the craters and the gouges
            ThingDef hole = F("ProspectHole");
            List<Vector3> grids = new List<Vector3>();
            int wantGrids = p.Reach > 85f ? 3 : 2;
            for (int t = 0; t < 60 && hole != null && grids.Count < wantGrids; t++)
            {
                Vector3 g = PlaceSpot(p, 24, 28f);
                bool ok = true;
                for (int i = 0; i < craters.Count && ok; i++) if ((craters[i] - g).magnitude < craterR[i] + 22f) ok = false;
                foreach (Vector3 o in gouges) if ((o - g).magnitude < 30f) ok = false;
                foreach (Vector3 o in grids) if ((o - g).magnitude < 40f) ok = false;
                if (!ok) continue;
                grids.Add(g);
                Vector3 ga = Vector3Utility.FromAngleFlat(Rand.Range(0f, 90f)), gb = new Vector3(-ga.z, 0f, ga.x);
                int cols = Rand.RangeInclusive(3, 5), rows = Rand.RangeInclusive(3, 4);
                for (int i = 0; i < cols; i++)
                    for (int j = 0; j < rows; j++)
                    {
                        if (Chance(0.2f)) continue;                                                             // never dug
                        Vector3 v = g + ga * ((i - (cols - 1) * 0.5f) * 6f) + gb * ((j - (rows - 1) * 0.5f) * 6f);
                        IntVec3 c = v.ToIntVec3();
                        bool clear = true;
                        foreach (Vector3 o in teks) if ((o - v).magnitude < 2.5f) clear = false;
                        if (!clear || !G_Room(p, hole, c, 1) || !G_Joined(p, c, 60)) continue;
                        Put(p, hole, c.x, c.z);
                    }
            }
            // (round 300) and where the small stars came down that left no stone at all: star jelly, the rot of the stars,
            // lying in lumps out on the black, mostly where the silver dust has drifted; clear of the craters
            ThingDef jelly = F("StarJelly");
            List<Vector3> jellies = new List<Vector3>();
            int njel = Mathf.RoundToInt(p.Reach * 0.55f);
            for (int t = 0; t < njel * 12 && jelly != null && jellies.Count < njel; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 12f).ToIntVec3();
                if (!p.In(c) || (c.GetTerrain(p.map) != p.hi && !Chance(0.35f))) continue;
                Vector3 v = p.V(c);
                bool ok = true;
                for (int i = 0; i < craters.Count && ok; i++) if ((craters[i] - v).magnitude < craterR[i] + 4f) ok = false;
                foreach (Vector3 o in jellies) if ((o - v).magnitude < 7f) ok = false;
                foreach (Vector3 o in teks) if ((o - v).magnitude < 3f) ok = false;
                if (!ok || !G_Room(p, jelly, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, jelly, c.x, c.z);
                jellies.Add(v);
            }
            // (round 377) shatter cones: just outside the craters, where the dust has blown off the rock the star broke,
            // nested cones striped from the point like horses' tails, all pointing back up the way it came; thickest in
            // the ring beyond each rim, a few out on the open black; clear of the craters, the tektites, the jelly and the
            // prospectors' grids
            ThingDef cones = F("ShatterCones");
            for (int z = 8; cones != null && z < p.H - 8; z += 10)
                for (int x = 8; x < p.W - 8; x += 10)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    Vector3 v = p.V(c);
                    if ((v - p.MidV).magnitude < 14f) continue;
                    bool ok = true, rim = false;
                    for (int i = 0; i < craters.Count && ok; i++)
                    {
                        float dc = (craters[i] - v).magnitude;
                        if (dc < craterR[i] + 4f) ok = false;
                        else if (dc < craterR[i] + 16f) rim = true;
                    }
                    if (!ok || !Chance(rim ? 0.8f : 0.3f)) continue;
                    foreach (Vector3 o in teks) if ((o - v).magnitude < 3f) ok = false;
                    foreach (Vector3 o in jellies) if ((o - v).magnitude < 4f) ok = false;
                    foreach (Vector3 o in grids) if ((o - v).magnitude < 16f) ok = false;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 wq = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (p.In(wq) && wq.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, cones, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, cones, c.x, c.z);
                }
            // (round 426) the open black and the thrown dust were still bare: on the black, beads of meteoric iron rained out of
            // the fireballs; on the pale dust of the rays and blankets, splinters of shocked rock thrown out of the craters.
            // Never in a crater, nor by the hole, nor beside anything standing
            ThingDef beadD = F("IronSpherules"), shardD = F("ShockedShards");
            for (int sx = 7; beadD != null && shardD != null && sx < p.W - 7; sx += 6)
                for (int sz = 7; sz < p.H - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    for (int i = 0; i < craters.Count && ok; i++) if ((craters[i] - v).magnitude < craterR[i] + 2f) ok = false;
                    if (!ok) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    ThingDef what;
                    if (tf == p.hi) { if (!Chance(0.42f)) continue; what = shardD; }
                    else if (tf == p.main) { if (!Chance(0.38f)) continue; what = beadD; }
                    else continue;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 596) In the floor of a crater, a puddle of black impact glass where the floor melted under the star
            // and set again, smooth and bubbled. At the end of a gouge, where the sledge-men gave up, an iron stone sawn
            // through on a trestle, its cut face etched to show the crossed lattice of star-iron. Beside the odd tektite, a
            // collector's little numbered flag. And on the far side of a crater rim, a deckchair tipped back to the sky
            // with a blanket and a notebook, where someone sat up to watch for the next one.
            // Never near the middle, never crowding what is up, never closing a way
            {
                ThingDef meltD = F("MeltGlass"), sawnD = F("SawnStarIron"), flagD = F("FindFlags"), chairD = F("StarWatchersChair");
                Func<IntVec3, ThingDef, int, bool> fits596 = delegate(IntVec3 c, ThingDef d, int m)
                {
                    return d != null && c.InBounds(p.map) && !p.Solid(c) && !p.Middle(c) && c.DistanceToEdge(p.map) >= 7 && !c.InHorDistOf(p.mid, p.keep + 4f) && c.GetEdifice(p.map) == null && G_Room(p, d, c, m) && G_Joined(p, c, 60);
                };
                // the melt glass, one or two puddles in most craters, between the stones in the bowl
                for (int i = 0; i < craters.Count; i++)
                {
                    int want = Chance(0.75f) ? (craterR[i] > 9f ? 2 : 1) : 0;
                    for (int t = 0; t < 30 && want > 0; t++)
                    {
                        IntVec3 c = (craters[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1.5f, craterR[i] * 0.7f)).ToIntVec3();
                        if (!fits596(c, meltD, 0)) continue;
                        Put(p, meltD, c.x, c.z);
                        if (c.GetEdifice(p.map) != null) want--;
                    }
                }
                // the sawn star-iron, a little short of the stone at the end of a gouge, beside the way
                for (int i = 0; i < gouges.Count && sawnD != null; i++)
                {
                    if (!Chance(0.7f)) continue;
                    Vector3 d = gougeDir[i], sd = new Vector3(d.z, 0f, -d.x);
                    for (int t = 0; t < 20; t++)
                    {
                        IntVec3 c = (gouges[i] - d * Rand.Range(3f, 7f) + sd * ((Rand.Bool ? 1f : -1f) * Rand.Range(3.5f, 5f))).ToIntVec3();
                        if (!fits596(c, sawnD, 1)) continue;
                        Put(p, sawnD, c.x, c.z);
                        if (c.GetEdifice(p.map) != null) break;
                    }
                }
                // the collectors' flags, a cell off one tektite in four
                foreach (Vector3 v in teks)
                {
                    if (flagD == null || !Chance(0.28f)) continue;
                    IntVec3 b = v.ToIntVec3();
                    foreach (IntVec3 o in new[] { IntVec3.East, IntVec3.North, IntVec3.West, IntVec3.South })
                    {
                        IntVec3 c = b + o;
                        if (!fits596(c, flagD, 0)) continue;
                        Put(p, flagD, c.x, c.z);
                        if (c.GetEdifice(p.map) != null) break;
                    }
                }
                // the star-watcher's chair, out past a rim, facing nothing but the dark above: one, or two
                int chairs = Chance(0.35f) ? 2 : 1;
                for (int t = 0; t < 80 && chairs > 0 && chairD != null && craters.Count > 0; t++)
                {
                    int i = Rand.Range(0, craters.Count);
                    IntVec3 c = (craters[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (craterR[i] + Rand.Range(6f, 9f))).ToIntVec3();
                    if (!fits596(c, chairD, 1)) continue;
                    Put(p, chairD, c.x, c.z);
                    if (c.GetEdifice(p.map) != null) chairs--;
                }
            }
        }

        // ---------------------------------------------------------------- the unbottom
        static void UnbottomLayout(PitPlan p)
        {
            p.ownExtras = true;
            int count = 70;
            Vector3[] seeds = new Vector3[count]; int[] kind = new int[count];
            for (int i = 0; i < count; i++)
            {
                seeds[i] = new Vector3(Rand.Range(0f, p.W), 0f, Rand.Range(0f, p.H));
                float roll = Rand.Value;
                kind[i] = (seeds[i] - p.MidV).magnitude < p.keep + 22f ? 1 : roll < 0.12f ? 0 : roll < 0.9f ? 1 : 2;     // 0 raised stone, 1 slab, 2 sunk under dark water
            }
            // the floor is broken into great slabs of black stone, cracks of dark water between, some slabs standing up
            foreach (IntVec3 c in p.map.AllCells)
            {
                Vector3 v = p.V(c);
                float d1 = 1e9f, d2 = 1e9f; int i1 = 0, i2 = 0;
                for (int i = 0; i < count; i++)
                {
                    float d = (seeds[i] - v).sqrMagnitude;
                    if (d < d1) { d2 = d1; i2 = i1; d1 = d; i1 = i; } else if (d < d2) { d2 = d; i2 = i; }
                }
                float edge = Mathf.Sqrt(d2) - Mathf.Sqrt(d1);
                bool wide = (i1 + i2) % 7 == 0;
                if (edge < (wide ? 3.2f : 1.3f)) { p.Floor(c, p.lo); continue; }
                p.Floor(c, kind[i1] == 2 ? p.lo : p.hi);
                if (kind[i1] == 0 && edge > 2.4f) p.Rock(c);
            }
            // holes that are not the hole: each opening on more of the same, further down
            List<Vector3> holes = new List<Vector3>(); List<float> holeR = new List<float>();
            for (int k = 0; k < 7; k++)
            {
                Vector3 at = PlaceSpot(p, 20, 26f);
                float r = Rand.Range(2.8f, 4.5f);
                holes.Add(at); holeR.Add(r);
                p.Disc(at, r + 4f, delegate(IntVec3 c) { p.Clear(c); });
                p.Ring(at, r + 3f, 0, 0f, delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, p.hi); });
                p.Ring(at, r + 1.5f, 0, 0f, delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, p.lo); });
                p.Disc(at, r, delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, p.lo); });
                p.Ring(at, r + 0.7f, 3, 2.5f, delegate(IntVec3 c) { p.Rock(c); });
            }
            // the floor steps down towards the real one
            foreach (float r in new[] { 10.5f, 14f, 18f }) p.Ring(p.MidV, r, 0, 0f, delegate(IntVec3 c) { p.Floor(c, p.lo); });
            Unshut(p);
            p.Rim(4f);
            // the people who tried to sound it: at some of the holes a reel on its frame with every fathom of its line paid
            // out over the lip and the end still knotted to the drum, and by others the climbers' rope dropped in coils
            ThingDef reel = F("SoundingReel"), coils = F("RopeCoils");
            List<int> order = new List<int>();
            for (int i = 0; i < holes.Count; i++) order.Add(i);
            order.Shuffle();
            int reels = Rand.RangeInclusive(2, 3), dropped = Rand.RangeInclusive(2, 3);
            foreach (int i in order)
            {
                ThingDef d = reels > 0 ? reel : dropped > 0 ? coils : null;
                if (d == null) break;
                for (int t = 0; t < 16; t++)
                {
                    IntVec3 c = (holes[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (holeR[i] + Rand.Range(3f, 4.5f))).ToIntVec3();
                    if (!G_Room(p, d, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, d, c.x, c.z);
                    if (d == reel) reels--; else dropped--;
                    break;
                }
            }
            // (round 230) the surveyors' lines: stakes every nine or so cells from one false hole to another a long way off,
            // one or two lines, each nudged aside where a slab stands up in the way
            ThingDef stake = F("SurveyStake");
            int lines = 0;
            for (int t = 0; t < 30 && stake != null && lines < 2 && holes.Count > 1; t++)
            {
                int i = Rand.Range(0, holes.Count), j = Rand.Range(0, holes.Count);
                if (i == j || (holes[i] - holes[j]).magnitude < 50f) continue;
                Vector3 dirL = (holes[j] - holes[i]).normalized, sideL = new Vector3(-dirL.z, 0f, dirL.x);
                float from = holeR[i] + 6f, to = (holes[j] - holes[i]).magnitude - holeR[j] - 6f;
                int put = 0;
                for (float u = from; u <= to; u += Rand.Range(8f, 10f))
                {
                    for (int k = 0; k < 5; k++)
                    {
                        float nudge = k == 0 ? 0f : (k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 1.5f;
                        IntVec3 c = (holes[i] + dirL * u + sideL * nudge).ToIntVec3();
                        bool inHole = false;
                        for (int h = 0; h < holes.Count; h++) if ((holes[h] - p.V(c)).magnitude < holeR[h] + 2.5f) inHole = true;
                        if (inHole || !G_Room(p, stake, c, 1) || !G_Joined(p, c, 60)) continue;
                        Put(p, stake, c.x, c.z); put++; break;
                    }
                }
                if (put > 2) lines++;
            }
            // (round 260) all over the broken floor, where a slab's edge meets a crack, its corner has lifted, and in the dark
            // under the lifted corners pale blind things live; never by a false hole
            ThingDef lifted = F("LiftedSlab");
            List<Vector3> lifts = new List<Vector3>();
            int nlift = Mathf.RoundToInt(p.Reach * 0.32f);
            for (int t = 0; t < nlift * 10 && lifted != null && lifts.Count < nlift; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 12f).ToIntVec3();
                if (!c.InBounds(p.map) || c.GetTerrain(p.map) != p.hi) continue;
                bool crack = false;
                for (int dx = -2; dx <= 2 && !crack; dx++) for (int dz = -2; dz <= 2 && !crack; dz++)
                {
                    IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                    if (q.InBounds(p.map) && q.GetTerrain(p.map) == p.lo) crack = true;
                }
                if (!crack) continue;
                Vector3 v = p.V(c);
                bool ok = true;
                for (int h = 0; h < holes.Count && ok; h++) if ((holes[h] - v).magnitude < holeR[h] + 7f) ok = false;
                foreach (Vector3 o in lifts) if ((o - v).magnitude < 9f) ok = false;
                if (!ok || !G_Room(p, lifted, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, lifted, c.x, c.z);
                lifts.Add(v);
            }
            // (round 284) and what the sounders let down: their leads come back up, not out of the hole they went into but
            // out of the dark water over the sunk slabs, far from any hole, the line cut and the tallow in the foot still
            // clean, having found no bottom
            ThingDef risen = F("RisenLead");
            List<Vector3> leads = new List<Vector3>();
            int nlead = Mathf.RoundToInt(p.Reach * 0.15f);
            for (int t = 0; t < nlead * 30 && risen != null && leads.Count < nlead; t++)
            {
                IntVec3 c = new IntVec3(Rand.Range(10, p.W - 10), 0, Rand.Range(10, p.H - 10));
                if (c.InHorDistOf(p.mid, p.keep + 14f)) continue;
                bool open = true;
                for (int dx = -2; dx <= 2 && open; dx++) for (int dz = -2; dz <= 2 && open; dz++)
                {
                    IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                    if (!q.InBounds(p.map) || q.GetTerrain(p.map) != p.lo) open = false;
                }
                if (!open) continue;                                                                      // out on a sunk slab, not in a crack
                Vector3 v = p.V(c);
                bool ok = true;
                for (int h = 0; h < holes.Count && ok; h++) if ((holes[h] - v).magnitude < holeR[h] + 8f) ok = false;
                foreach (Vector3 o in leads) if ((o - v).magnitude < 10f) ok = false;
                if (!ok || !G_Room(p, risen, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, risen, c.x, c.z);
                leads.Add(v);
            }
            // (round 305) and up out of the cracks, the drift seeds of the hot countries' rivers that cross whole oceans
            // without drowning: sea beans, fetched up in little strands along the slab edges, two to four together
            ThingDef beans = F("SeaBeans");
            List<Vector3> strands = new List<Vector3>();
            int nstrand = Mathf.RoundToInt(p.Reach * 0.2f);
            for (int t = 0; t < nstrand * 20 && beans != null && strands.Count < nstrand; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 12f).ToIntVec3();
                if (!c.InBounds(p.map) || c.GetTerrain(p.map) != p.hi) continue;
                Vector3 v = p.V(c);
                bool ok = true;
                for (int h = 0; h < holes.Count && ok; h++) if ((holes[h] - v).magnitude < holeR[h] + 5f) ok = false;
                foreach (Vector3 o in strands) if ((o - v).magnitude < 12f) ok = false;
                if (!ok) continue;
                int want = Rand.RangeInclusive(2, 4), got = 0;
                for (int k = 0; k < 24 && got < want; k++)
                {
                    IntVec3 q = new IntVec3(c.x + Rand.Range(-4, 5), 0, c.z + Rand.Range(-4, 5));
                    if (!q.InBounds(p.map) || q.GetTerrain(p.map) != p.hi) continue;
                    bool wet = false;                                                                       // on the slab, a cell from the water
                    for (int dx = -1; dx <= 1 && !wet; dx++) for (int dz = -1; dz <= 1 && !wet; dz++)
                    {
                        IntVec3 w = new IntVec3(q.x + dx, 0, q.z + dz);
                        if (w.InBounds(p.map) && w.GetTerrain(p.map) == p.lo) wet = true;
                    }
                    if (!wet || !G_Room(p, beans, q, 1) || !G_Joined(p, q, 60)) continue;
                    Put(p, beans, q.x, q.z); got++;
                }
                if (got > 0) strands.Add(v);
            }
            // (round 330) out in the middle of the slabs, away from the water, flakes come off the stone with the black
            // ferns of manganese grown through them; one or two together, never by the holes or the bean strands
            ThingDef dendr = F("Dendrites");
            List<Vector3> flakes = new List<Vector3>();
            int nflake = Mathf.RoundToInt(p.Reach * 0.4f);
            for (int t = 0; t < nflake * 20 && dendr != null && flakes.Count < nflake; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 12f).ToIntVec3();
                if (!c.InBounds(p.map) || c.GetTerrain(p.map) != p.hi) continue;
                bool dry = true;                                                                            // three cells from any water
                for (int dx = -3; dx <= 3 && dry; dx++) for (int dz = -3; dz <= 3 && dry; dz++)
                {
                    IntVec3 w = new IntVec3(c.x + dx, 0, c.z + dz);
                    if (w.InBounds(p.map) && w.GetTerrain(p.map) == p.lo) dry = false;
                }
                if (!dry) continue;
                Vector3 v = p.V(c);
                bool ok = true;
                for (int h = 0; h < holes.Count && ok; h++) if ((holes[h] - v).magnitude < holeR[h] + 6f) ok = false;
                foreach (Vector3 o in flakes) if ((o - v).magnitude < 9f) ok = false;
                foreach (Vector3 o in strands) if ((o - v).magnitude < 5f) ok = false;
                if (!ok || !G_Room(p, dendr, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, dendr, c.x, c.z);
                flakes.Add(v);
                if (Chance(0.4f))
                {
                    IntVec3 q = c + GenAdj.AdjacentCells[Rand.Range(0, 8)];
                    if (q.InBounds(p.map) && q.GetTerrain(p.map) == p.hi && q.GetEdifice(p.map) == null && G_Room(p, dendr, q, 1) && G_Joined(p, q, 60)) Put(p, dendr, q.x, q.z);
                }
            }
            // (round 385) the slabs sunk under the dark water were still bare: xenophyophores on them, single cells as big as a
            // fist in lumps of mud lace, creeping over the sunk stone; only well out on a sunk slab or a wide crack (most of
            // the cells round about dark water), never by a false hole, and clear of what is already down
            ThingDef xeno = F("Xenophyophores");
            for (int z = 8; xeno != null && z < p.H - 8; z += 7)
                for (int x = 8; x < p.W - 8; x += 7)
                {
                    if (!Chance(0.65f)) continue;
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) != p.lo) continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    for (int h = 0; h < holes.Count && ok; h++) if ((holes[h] - v).magnitude < holeR[h] + 5f) ok = false;
                    int wet = 0;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) { ok = false; continue; }
                            if (q.GetTerrain(p.map) == p.lo) wet++;
                        }
                    if (!ok || wet < 17 || !G_Room(p, xeno, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, xeno, c.x, c.z);
                }
            // (round 418) the tops of the great slabs were still the barest floor in the cesspit: the stone is crazed where
            // the weight of every floor below has come on it, the cracks filled white, and in little cones here and there
            // the grit that sifts down out of the dark from the floor above, which nobody has seen. Never by a false hole
            // or the hole, nor beside anything standing
            ThingDef crazeD = F("StressCracks"), gritD = F("SiftedGrit");
            for (int sx = 7; crazeD != null && gritD != null && sx < p.W - 7; sx += 6)
                for (int sz = 7; sz < p.H - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 8f) || c.GetTerrain(p.map) != p.hi || !Chance(0.4f)) continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    for (int h = 0; h < holes.Count && ok; h++) if ((holes[h] - v).magnitude < holeR[h] + 6f) ok = false;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    ThingDef what = Chance(0.6f) ? crazeD : gritD;
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 497) still 7% bare, most of it round the hole where the floor steps down, and out on the middles of
            // the widest slabs. Round the hole the silt is drawn into rings of ripples that all run downhill, towards it,
            // though no water moves there (SinkRipples); out on the slabs, a line of footprints walks in from the edge of
            // a slab to the middle of it, and stops, and does not go on, and does not come back (EndingTracks). Never by a
            // false hole, nor beside anything standing
            ThingDef ripD = F("SinkRipples"), trackD = F("EndingTracks");
            for (int sx = 9; ripD != null && trackD != null && sx < p.W - 7; sx += 5)
                for (int sz = 9; sz < p.H - 7; sz += 5)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    float r = (p.V(c) - p.MidV).magnitude;
                    if (r < p.keep + 1.5f) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    ThingDef what;
                    if (r < p.keep + 22f) { if (!Chance(0.4f)) continue; what = ripD; }
                    else if (tf == p.hi) { if (!Chance(0.08f)) continue; what = trackD; }
                    else continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    for (int h = 0; h < holes.Count && ok; h++) if ((holes[h] - v).magnitude < holeR[h] + 6f) ok = false;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // ---------------------------------------------------------------- the leviathan's road
        static void LeviathanLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            Perlin n = new Perlin(0.06, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            float ang = Rand.Range(0f, 180f), ph = Rand.Range(0f, 6.3f);
            Vector3 dir = Vector3Utility.FromAngleFlat(ang), side = Vector3Utility.FromAngleFlat(ang + 90f);
            float[] breaks = new float[24];
            for (int i = 0; i < breaks.Length; i++) breaks[i] = -200f + i * 18f + Rand.Range(0f, 10f);
            // the road: a trench worn the width of a street through the stone and the whole length of the layer, its
            // floor scored lengthwise by whatever drags along it, walls of stone either side, side gullies down into it
            foreach (IntVec3 c in p.map.AllCells)
            {
                Vector3 v = p.V(c) - p.MidV;
                float t = H_Dot(v, dir), off = H_Dot(v, side) - Mathf.Sin(t * 0.018f + ph) * 16f + Mathf.Sin(ph) * 16f;
                float a = Mathf.Abs(off);
                if (a < 11f)
                {
                    float groove = Mathf.Repeat(off + 100f, 4f);
                    p.Floor(c, groove < 0.9f ? p.lo : p.hi);
                }
                else if (a < 17f + (float)n.GetValue(c.x, 0, c.z) * 4f)
                {
                    bool gully = false;
                    for (int i = 0; i < breaks.Length; i++) if (Mathf.Abs(t - breaks[i]) < 3f && ((i % 2 == 0) == (off > 0f))) gully = true;
                    if (gully) p.Floor(c, p.lo); else if (!c.InHorDistOf(p.mid, p.keep + 3f)) p.Rock(c);
                }
            }
            ThingDef vert = F("Vertebra"), rib = F("Rib"), scale = F("ShedScale");
            List<Vector3> skulls = new List<Vector3>();
            // the bones of what it has eaten, either side of the road: backbones, ribs, skulls
            for (int k = 0; k < 10; k++)
            {
                float t = -100f + k * 21f + Rand.Range(-6f, 6f), sg = k % 2 == 0 ? 1f : -1f;
                float off = Mathf.Sin(t * 0.018f + ph) * 16f - Mathf.Sin(ph) * 16f;
                Vector3 c0 = p.MidV + dir * t + side * (off + sg * Rand.Range(24f, 40f));
                if (!p.In(c0.ToIntVec3()) || (c0 - p.MidV).magnitude < 20f) continue;
                Vector3 bd = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)), bs = new Vector3(bd.z, 0f, -bd.x);
                int len = Rand.Range(5, 9);
                Pad(p, c0, len * 1.5f, p.hi);
                for (int s = 0; s < len; s++)
                {
                    Vector3 at = c0 + bd * (s * 2.2f - len);
                    H_Put(p, vert, at);
                    if (s > 0 && s < len - 1 && s % 2 == 1)
                        for (int q = -1; q <= 1; q += 2) H_Put(p, rib, at + bs * (q * Rand.Range(3f, 5f)) - bd * 1f);
                }
                Vector3 skull = c0 + bd * (len + 3f);
                p.Ring(skull, 2.6f, 1, 2f, delegate(IntVec3 c) { p.Rock(c); });
                skulls.Add(skull);
            }
            for (int k = 0; k < 16; k++)
            {
                float t = Rand.Range(-110f, 110f);
                Vector3 at = p.MidV + dir * t + side * (Mathf.Sin(t * 0.018f + ph) * 16f - Mathf.Sin(ph) * 16f + Rand.Range(-8f, 8f));
                if (p.In(at.ToIntVec3())) H_Put(p, scale, at);
            }
            Unshut(p);
            p.Rim(4f);
            G_Tidy(p, 12);
            // a skull whose one way in a rib has fallen across is shut: filled, a skull of solid stone
            foreach (Vector3 sk in skulls)
            {
                IntVec3 sc = sk.ToIntVec3();
                if (p.In(sc) && !p.Solid(sc) && !G_Joined(p, sc, 40)) p.Disc(sk, 2.7f, delegate(IntVec3 c) { if (!p.Middle(c)) p.Rock(c); });
            }
            // the people who tried to catch it: great hooks on chains bolted to the stone at the foot of the trench walls,
            // the bait long gone, and the blinds of rib and hide they waited behind out in the fields either side
            ThingDef hook = F("ChainedHook"), blind = F("HuntersBlind");
            int hooks = Rand.RangeInclusive(2, 3), blinds = Rand.RangeInclusive(3, 4);
            for (int t = 0; t < 80 && (hooks > 0 || blinds > 0); t++)
            {
                bool isHook = hooks > 0 && (blinds == 0 || t % 2 == 0);
                float tt = Rand.Range(-110f, 110f), mid = Mathf.Sin(tt * 0.018f + ph) * 16f - Mathf.Sin(ph) * 16f, sg = Rand.Bool ? 1f : -1f;
                Vector3 at = p.MidV + dir * tt + side * (mid + sg * (isHook ? Rand.Range(8.5f, 9.5f) : Rand.Range(21f, 28f)));
                IntVec3 c = at.ToIntVec3();
                ThingDef d = isHook ? hook : blind;
                if (c.InHorDistOf(p.mid, p.keep + 8f) || !G_Room(p, d, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, d, c.x, c.z);
                if (isHook) hooks--; else blinds--;
            }
            // (round 242) what it coughs up: great pellets of what it could not digest, shells and bone and the iron of
            // whatever it swallowed, packed hard and thrown up out of the road onto the fields either side
            ThingDef pellet = F("CastPellet");
            List<Thing> spine = vert == null ? new List<Thing>() : new List<Thing>(p.map.listerThings.ThingsOfDef(vert));
            List<Vector3> pellets = new List<Vector3>();
            int npel = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < npel * 8 && pellet != null && pellets.Count < npel; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 12f).ToIntVec3();
                Vector3 v = p.V(c) - p.MidV;
                float tt = H_Dot(v, dir), off = H_Dot(v, side) - Mathf.Sin(tt * 0.018f + ph) * 16f + Mathf.Sin(ph) * 16f;
                if (Mathf.Abs(off) < 22f) continue;
                bool ok = true;
                foreach (Vector3 o in pellets) if ((o - p.V(c)).magnitude < 9f) ok = false;
                if (ok) foreach (Thing s in spine) if ((p.V(s.Position) - p.V(c)).magnitude < 6f) { ok = false; break; }
                if (!ok || !G_Room(p, pellet, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, pellet, c.x, c.z);
                pellets.Add(p.V(c));
            }
            // (round 301) and in the road itself, the stones it swallows to grind what it eats, worn smooth as glass in its
            // gizzard and dropped as it drags along: heaps and strings of them lying in the grooves, all down the road
            ThingDef gizzard = F("Gastroliths");
            List<Vector3> drops = new List<Vector3>();
            int ndrop = Mathf.RoundToInt(p.Reach * 0.35f);
            for (int t = 0; t < ndrop * 20 && gizzard != null && drops.Count < ndrop; t++)
            {
                float tt = Rand.Range(-p.Reach * 1.4f, p.Reach * 1.4f), mid = Mathf.Sin(tt * 0.018f + ph) * 16f - Mathf.Sin(ph) * 16f;
                Vector3 at = p.MidV + dir * tt + side * (mid + Rand.Range(-8.5f, 8.5f));
                IntVec3 c = at.ToIntVec3();
                if (!p.In(c) || p.Solid(c) || c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                bool ok = true;
                foreach (Vector3 o in drops) if ((o - at).magnitude < 8f) ok = false;
                foreach (Vector3 o in pellets) if ((o - at).magnitude < 4f) ok = false;
                if (!ok || !G_Room(p, gizzard, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, gizzard, c.x, c.z);
                drops.Add(at);
            }
            // (round 320) the ossifrage, the bone-breaker that eats what everything else leaves, drops the bones on its own
            // flat stones to split them: one near most of the skeletons by the road, more out on the fields, never in the road
            ThingDef ossi = F("OssifrageStone");
            List<Vector3> anvils = new List<Vector3>();
            for (int t = 0; t < skulls.Count * 12 && ossi != null; t++)
            {
                Vector3 sk = skulls[t % skulls.Count];
                bool done = false;
                foreach (Vector3 o in anvils) if ((o - sk).magnitude < 14f) done = true;
                if (done || !Chance(0.7f)) continue;
                Vector3 at = sk + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(6f, 10f);
                IntVec3 c = at.ToIntVec3();
                if (!p.In(c) || p.Solid(c) || c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                bool ok = true;
                foreach (Thing s2 in spine) if ((p.V(s2.Position) - at).magnitude < 3f) { ok = false; break; }
                foreach (Vector3 o in pellets) if ((o - at).magnitude < 4f) ok = false;
                if (!ok || !G_Room(p, ossi, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, ossi, c.x, c.z);
                anvils.Add(at);
            }
            int nossi = anvils.Count + Mathf.RoundToInt(p.Reach * 0.12f);
            for (int t = 0; t < nossi * 20 && ossi != null && anvils.Count < nossi; t++)
            {
                IntVec3 c = PlaceSpot(p, 10, 12f).ToIntVec3();
                Vector3 v = p.V(c) - p.MidV;
                float tt = H_Dot(v, dir), off = H_Dot(v, side) - Mathf.Sin(tt * 0.018f + ph) * 16f + Mathf.Sin(ph) * 16f;
                if (Mathf.Abs(off) < 22f) continue;
                bool ok = true;
                foreach (Vector3 o in anvils) if ((o - p.V(c)).magnitude < 16f) ok = false;
                foreach (Vector3 o in pellets) if ((o - p.V(c)).magnitude < 5f) ok = false;
                if (ok) foreach (Thing s2 in spine) if ((p.V(s2.Position) - p.V(c)).magnitude < 5f) { ok = false; break; }
                if (!ok || !G_Room(p, ossi, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, ossi, c.x, c.z);
                anvils.Add(p.V(c));
            }
            // (round 362) the abyss either side of the road was bare: herds of sea pigs out on it, grazing the ooze the
            // leviathan stirs up as it passes, all facing into the current; never in the road or its gullies, clear of the
            // skeletons' stones and pellets
            ThingDef pigs = F("SeaPigHerd");
            for (int z = 10; pigs != null && z < p.H - 10; z += 12)
                for (int x = 10; x < p.W - 10; x += 12)
                {
                    if (!Chance(0.6f)) continue;
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c)) continue;
                    Vector3 v = p.V(c) - p.MidV;
                    float tt = H_Dot(v, dir), off = H_Dot(v, side) - Mathf.Sin(tt * 0.018f + ph) * 16f + Mathf.Sin(ph) * 16f;
                    if (Mathf.Abs(off) < 18f) continue;
                    bool ok = true;
                    foreach (Vector3 o in anvils) if ((o - p.V(c)).magnitude < 4f) { ok = false; break; }
                    foreach (Vector3 o in pellets) if ((o - p.V(c)).magnitude < 4f) ok = false;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, pigs, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, pigs, c.x, c.z);
                }
            // (round 433) between the herds the abyss was still a fifth bare: whale barnacles the leviathan scrapes off
            // its hide as it passes, thickest near the road and thinning out away from it, and on the bone sand broken
            // bone with the red bone-eating worms rooted in it; never in the road, its walls or its gullies
            ThingDef shed = F("SloughedBarnacles"), snot = F("SnotFlowers");
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    Vector3 v = p.V(c) - p.MidV;
                    float tt = H_Dot(v, dir), off = Mathf.Abs(H_Dot(v, side) - Mathf.Sin(tt * 0.018f + ph) * 16f + Mathf.Sin(ph) * 16f);
                    if (off < 23f) continue;
                    TerrainDef ter = c.GetTerrain(p.map);
                    ThingDef what = null;
                    if (ter == p.hi) { if (Chance(0.42f)) what = snot; }
                    else if (Chance(off < 50f ? 0.55f : 0.32f)) what = shed;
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
        }

        // ---------------------------------------------------------------- the hollow moon
        static void HollowLayout(PitPlan p)
        {
            p.ownExtras = true;
            Perlin n = new Perlin(0.012, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            foreach (IntVec3 c in p.map.AllCells) p.Floor(c, n.GetValue(c.x, 0, c.z) > 0.3f ? p.lo : p.main);      // the dark seas
            Vector3 light = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f));          // the one direction all the shadows lie
            int[] counts = { 4, 14, 70 };
            float[] rmin = { 13f, 5.5f, 1.4f }, rmax = { 20f, 11f, 3.6f };
            List<Vector3> great = new List<Vector3>(), mid = new List<Vector3>();
            List<float> greatR = new List<float>(), midR = new List<float>();
            for (int s = 0; s < 3; s++)
                for (int k = 0; k < counts[s]; k++)
                {
                    float r = Rand.Range(rmin[s], rmax[s]);
                    Vector3 c = new Vector3(Rand.Range(6f, p.W - 6f), 0f, Rand.Range(6f, p.H - 6f));
                    if ((c - p.MidV).magnitude < r + 12f) continue;
                    if (s == 0) { great.Add(c); greatR.Add(r); } else if (s == 1) { mid.Add(c); midR.Add(r); }
                    p.Disc(c, r + 1.6f, delegate(IntVec3 cell) { if (!p.Middle(cell)) p.Floor(cell, p.hi); });          // the bright rim
                    p.Disc(c, r, delegate(IntVec3 cell)
                    {
                        if (p.Middle(cell)) return;
                        Vector3 d = p.V(cell) - c;
                        p.Floor(cell, H_Dot(d, light) > r * 0.25f && d.magnitude > r * 0.45f ? p.lo : p.main);          // its shadowed side
                    });
                    if (s < 2) p.Ring(c, r + 1f, 3, 3f, delegate(IntVec3 cell) { if (Chance(s == 0 ? 0.3f : 0.15f)) p.Rock(cell); });
                    if (s == 0) p.Disc(c, 1.6f, delegate(IntVec3 cell) { p.Rock(cell); });                                 // its central peak
                    if (s == 0 && k == 0) H_Rays(p, c, r, 12, 5f);                                                          // one young crater, rayed
                }
            // echo stones, each in a ring of the bright dust
            for (int k = 0; k < 8; k++) { Vector3 at = PlaceSpot(p, 12, 8f); Pad(p, at, 2f, p.hi); p.Rock(at.ToIntVec3()); }
            Unshut(p);
            p.Rim(4f);
            // the walkers who came to sample its dust: a pennant planted on the lip of a great crater, cases of corked
            // jars set down by the lesser ones, and between them the line of their prints, which nothing here fills in
            ThingDef pennant = F("PlantedPennant"), samples = F("SampleCase");
            List<IntVec3> flags = new List<IntVec3>(), cases = new List<IntVec3>();
            for (int i = 0; i < great.Count && flags.Count < 2; i++)
                for (int t = 0; t < 16; t++)
                {
                    IntVec3 c = (great[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (greatR[i] + Rand.Range(2.5f, 4f))).ToIntVec3();
                    if (!G_Room(p, pennant, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, pennant, c.x, c.z); flags.Add(c); break;
                }
            List<int> order = new List<int>();
            for (int i = 0; i < mid.Count; i++) order.Add(i);
            order.Shuffle();
            foreach (int i in order)
            {
                if (cases.Count >= 3) break;
                for (int t = 0; t < 12; t++)
                {
                    IntVec3 c = (mid[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (midR[i] + Rand.Range(2.5f, 3.5f))).ToIntVec3();
                    if (!G_Room(p, samples, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, samples, c.x, c.z); cases.Add(c); break;
                }
            }
            if (flags.Count > 0)
                foreach (IntVec3 c in cases)
                {
                    Vector3 fv = p.V(flags[0]), cv = p.V(c);
                    float len = (cv - fv).magnitude;
                    Vector3 d = (cv - fv) / Mathf.Max(1f, len), sd = new Vector3(d.z, 0f, -d.x);
                    for (float u = 2f; u < len - 2f; u += 1.6f)
                    {
                        IntVec3 q = (fv + d * u + sd * (Mathf.Repeat(u, 3.2f) < 1.6f ? 0.5f : -0.5f) + sd * Mathf.Sin(u * 0.08f) * 3f).ToIntVec3();
                        if (p.In(q) && !p.Middle(q) && !p.Solid(q)) p.Floor(q, p.lo);
                    }
                }
            // (round 239) boulders: some thrown out round the craters when they were struck, lying out on the dust, and some
            // come loose from a crater's wall and rolled down inside it, the track they ploughed running back up to the rim
            ThingDef boulder = F("RolledBoulder");
            List<Vector3> pits = new List<Vector3>(great), stones = new List<Vector3>();
            List<float> pitR = new List<float>(greatR);
            pits.AddRange(mid);
            pitR.AddRange(midR);
            int nstones = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < nstones * 10 && boulder != null && pits.Count > 0 && stones.Count < nstones; t++)
            {
                int i = Rand.Range(0, pits.Count);
                bool rolled = Chance(0.45f);
                Vector3 way = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f));
                Vector3 at = pits[i] + way * (rolled ? pitR[i] * Rand.Range(0.5f, 0.72f) : pitR[i] + Rand.Range(4f, pitR[i] * 1.2f + 5f));
                IntVec3 c = at.ToIntVec3();
                if (!p.In(c) || p.Middle(c)) continue;
                bool ok = true;
                foreach (Vector3 o in stones) if ((o - at).magnitude < 7f) ok = false;
                if (!ok || !G_Room(p, boulder, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, boulder, c.x, c.z);
                stones.Add(at);
                if (!rolled) continue;
                float back = pitR[i] - (at - pits[i]).magnitude;
                for (float u = 1.5f; u < back; u += 1f)
                {
                    IntVec3 q = (at + way * u).ToIntVec3();
                    if (Mathf.Repeat(u, 2f) < 1f && p.In(q) && !p.Middle(q) && !p.Solid(q)) p.Floor(q, p.lo);
                }
            }
            // (round 266) frost: on the side of each crater the light never reaches, the cold has gathered out of nothing and
            // grown in white crusts and feathers on the dust - three to five in a great crater, one or two in a lesser one
            ThingDef frost = F("ShadowFrost");
            List<Vector3> frosts = new List<Vector3>();
            for (int i = 0; i < pits.Count && frost != null; i++)
            {
                int want = i < great.Count ? Rand.RangeInclusive(3, 5) : Rand.RangeInclusive(1, 2), got = 0;
                for (int t = 0; t < want * 10 && got < want; t++)
                {
                    Vector3 at = pits[i] + Vector3Utility.FromAngleFlat(light.AngleFlat() + Rand.Range(-55f, 55f)) * (pitR[i] * Rand.Range(0.55f, 0.85f));
                    IntVec3 c = at.ToIntVec3();
                    if (!p.In(c) || p.Middle(c) || p.Solid(c)) continue;
                    bool ok = true;
                    foreach (Vector3 o in frosts) if ((o - at).magnitude < 3.5f) ok = false;
                    foreach (Vector3 o in stones) if ((o - at).magnitude < 3f) ok = false;
                    if (!ok || !G_Room(p, frost, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, frost, c.x, c.z);
                    frosts.Add(at); got++;
                }
            }
            // (round 266) out on the dark seas, away from every crater, the moon hare's mortars: stone bowls left in the dust
            // with the pestle lying in them and something pale pounded at the bottom, and the hare's prints going off from
            // each, two and two, the way it went when it had done
            ThingDef mortar = F("HareMortar");
            List<Vector3> mortars = new List<Vector3>();
            int nmor = Mathf.RoundToInt(p.Reach * 0.14f);
            for (int t = 0; t < nmor * 30 && mortar != null && mortars.Count < nmor; t++)
            {
                IntVec3 c = PlaceSpot(p, 10, 14f).ToIntVec3();
                Vector3 v = p.V(c);
                if (!p.In(c) || c.GetTerrain(p.map) != p.lo) continue;
                bool ok = true;
                for (int i = 0; i < pits.Count && ok; i++) if ((pits[i] - v).magnitude < pitR[i] + 4f) ok = false;
                foreach (Vector3 o in mortars) if ((o - v).magnitude < 16f) ok = false;
                foreach (Vector3 o in stones) if ((o - v).magnitude < 5f) ok = false;
                if (!ok || !G_Room(p, mortar, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, mortar, c.x, c.z);
                mortars.Add(v);
                float hop = Rand.Range(0f, 360f), len = Rand.Range(10f, 18f);
                Vector3 at = v;
                for (float u = 2f; u < len; u += 2.2f)
                {
                    hop += Rand.Range(-25f, 25f);
                    at += Vector3Utility.FromAngleFlat(hop) * 2.2f;
                    Vector3 sd = Vector3Utility.FromAngleFlat(hop + 90f) * 0.6f;
                    for (int k = -1; k <= 1; k += 2)
                    {
                        IntVec3 q = (at + sd * k).ToIntVec3();
                        if (p.In(q) && !p.Middle(q) && !p.Solid(q) && q.GetTerrain(p.map) == p.lo) p.Floor(q, p.hi);
                    }
                }
            }
            // (round 296) and up on the bright highlands, clear of the craters, the moon thorn: low thickets of the pale
            // blackthorn the man in the moon was sent up there for cutting, sloes on them, some in flower, some cut back
            // and his bundle of sticks left bound at the foot
            ThingDef thorn = F("MoonThorn");
            List<Vector3> thickets = new List<Vector3>(), bushes = new List<Vector3>();
            int nthick = Mathf.RoundToInt(p.Reach * 0.22f);
            for (int t = 0; t < nthick * 20 && thorn != null && thickets.Count < nthick; t++)
            {
                IntVec3 c = PlaceSpot(p, 10, 14f).ToIntVec3();
                Vector3 v = p.V(c);
                if (!p.In(c) || c.GetTerrain(p.map) != p.main) continue;
                bool ok = true;
                for (int i = 0; i < pits.Count && ok; i++) if ((pits[i] - v).magnitude < pitR[i] + 4f) ok = false;
                foreach (Vector3 o in thickets) if ((o - v).magnitude < 12f) ok = false;
                foreach (Vector3 o in mortars) if ((o - v).magnitude < 8f) ok = false;
                if (!ok) continue;
                thickets.Add(v);
                int want = Rand.RangeInclusive(2, 5), got = 0;
                for (int k = 0; k < want * 6 && got < want; k++)
                {
                    IntVec3 q = (v + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 4f)).ToIntVec3();
                    if (!p.In(q) || p.Middle(q) || p.Solid(q) || q.GetTerrain(p.map) != p.main) continue;
                    Vector3 qv = p.V(q);
                    bool qok = true;
                    foreach (Vector3 o in bushes) if ((o - qv).magnitude < 1.9f) qok = false;
                    foreach (Vector3 o in stones) if ((o - qv).magnitude < 3f) qok = false;
                    foreach (IntVec3 o in cases) if ((p.V(o) - qv).magnitude < 3f) qok = false;
                    foreach (IntVec3 o in flags) if ((p.V(o) - qv).magnitude < 3f) qok = false;
                    if (!qok || !G_Room(p, thorn, q, 1) || !G_Joined(p, q, 60)) continue;
                    Put(p, thorn, q.x, q.z);
                    bushes.Add(qv); got++;
                }
            }
            // (round 337) moonwort on the bright rims of the craters, on the side the light lands first: a few plants spread
            // along the rim of most craters, a few more on the great ones; clear of the frost, the boulders, the cases and
            // the pennants
            ThingDef wort = F("Moonwort");
            List<Vector3> worts = new List<Vector3>();
            int wantW = Mathf.RoundToInt(p.Reach * 0.6f);
            List<int> rims = new List<int>();
            for (int i = 0; i < pits.Count; i++) rims.Add(i);
            rims.Shuffle();
            foreach (int i in rims)
            {
                if (wort == null || worts.Count >= wantW) break;
                if (!Chance(0.9f)) continue;
                float sun = (-light).AngleFlat() + Rand.Range(-50f, 50f);
                int wantR = pitR[i] > 12f ? Rand.RangeInclusive(5, 8) : Rand.RangeInclusive(2, 4), gotR = 0;
                for (int k = 0; k < wantR * 8 && gotR < wantR; k++)
                {
                    Vector3 v = pits[i] + Vector3Utility.FromAngleFlat(sun + Rand.Range(-55f, 55f)) * (pitR[i] + Rand.Range(0.4f, 1.5f));
                    IntVec3 q = v.ToIntVec3();
                    if (!p.In(q) || p.Middle(q) || p.Solid(q) || q.GetTerrain(p.map) != p.hi || q.GetEdifice(p.map) != null) continue;
                    Vector3 qv = p.V(q);
                    bool qok = true;
                    foreach (Vector3 o in worts) if ((o - qv).magnitude < 1.9f) qok = false;
                    foreach (Vector3 o in frosts) if ((o - qv).magnitude < 3f) qok = false;
                    foreach (Vector3 o in stones) if ((o - qv).magnitude < 2.5f) qok = false;
                    foreach (IntVec3 o in cases) if ((p.V(o) - qv).magnitude < 3f) qok = false;
                    foreach (IntVec3 o in flags) if ((p.V(o) - qv).magnitude < 3f) qok = false;
                    if (!qok || !G_Room(p, wort, q, 1) || !G_Joined(p, q, 60)) continue;
                    Put(p, wort, q.x, q.z);
                    worts.Add(qv); gotR++;
                }
            }
            // (round 364) the open dust between the craters was bare: old fire-fountain vents, mostly out on the dark seas
            // where the lava came up, each a low cone with a black throat and its halo of orange and black glass beads;
            // clear of every crater, the thorn, the mortars and the walkers' things
            ThingDef beads = F("BeadHalo");
            List<Vector3> halos = new List<Vector3>();
            for (int z = 8; beads != null && z < p.H - 8; z += 11)
                for (int x = 8; x < p.W - 8; x += 11)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c)) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    if (!Chance(tf == p.lo ? 0.75f : tf == p.main ? 0.4f : 0f)) continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    for (int i = 0; i < pits.Count && ok; i++) if ((pits[i] - v).magnitude < pitR[i] + 3f) ok = false;
                    foreach (Vector3 o in halos) if ((o - v).magnitude < 7f) ok = false;
                    foreach (Vector3 o in mortars) if ((o - v).magnitude < 5f) ok = false;
                    foreach (Vector3 o in thickets) if ((o - v).magnitude < 6f) ok = false;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, beads, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, beads, c.x, c.z);
                    halos.Add(v);
                }
            // (round 410) the dust still lay bare between the craters: the walkers' bootprints out on the grey dust, crisp
            // as the day they were made; and on the dark seas, fresh little craterlets with their bright splash of rays.
            // Never on a crater's floor or rim, nor beside anything standing
            ThingDef boots = F("BootPrints"), lets = F("Craterlets");
            for (int z = 7; boots != null && lets != null && z < p.H - 7; z += 6)
                for (int x = 7; x < p.W - 7; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f)) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    if (tf != p.main && tf != p.lo) continue;
                    bool sea = tf == p.lo;
                    if (!Chance(sea ? 0.5f : 0.24f)) continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    for (int i = 0; i < pits.Count && ok; i++) if ((pits[i] - v).magnitude < pitR[i] + 1.5f) ok = false;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (p.In(q) && q.GetEdifice(p.map) != null) ok = false;
                        }
                    ThingDef what = sea ? lets : boots;
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 464) still bare in places, out on the grey plain and the dark seas: on the grey, the scuffs where a
            // boot or a sledge opened the dust and the orange soil showed under it, and now and then what the walkers left
            // behind, a golf ball, a photograph, a hammer and a feather; on the seas, lumps of their black basalt full of
            // gas holes. On a grid half a step off round 410's, never in a crater nor beside anything standing
            ThingDef soil = F("OrangeSoil"), basaltD = F("BasaltChunks"), keeps = F("Mementos");
            for (int z = 10; soil != null && basaltD != null && keeps != null && z < p.H - 7; z += 6)
                for (int x = 10; x < p.W - 7; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    if (tf != p.main && tf != p.lo) continue;
                    ThingDef what = null;
                    if (tf == p.lo) { if (Chance(0.4f)) what = basaltD; }
                    else if (Chance(0.03f)) what = keeps;
                    else if (Chance(0.18f)) what = soil;
                    if (what == null) continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    for (int i = 0; i < pits.Count && ok; i++) if ((pits[i] - v).magnitude < pitR[i] + 1.5f) ok = false;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 526) still bare: the sunlit floors of the craters, and stretches of the grey plain. On a crater's lit
            // floor, the green glass the strike melted out of the dust, splashed and pooled and set; out on the grey, the
            // twin ruts of the walkers' cart, going off between the craters. Never on a peak, the frost's side, a rim, nor
            // beside anything standing
            ThingDef glassD = F("ImpactGlass"), ruts = F("RoverTracks");
            for (int i = 0; glassD != null && i < pits.Count; i++)
            {
                int want = pitR[i] > 12f ? Rand.RangeInclusive(3, 5) : Rand.RangeInclusive(1, 2), got = 0;
                for (int t = 0; t < want * 12 && got < want; t++)
                {
                    Vector3 v = pits[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (pitR[i] * Rand.Range(0.25f, 0.75f));
                    IntVec3 c = v.ToIntVec3();
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f) || c.GetTerrain(p.map) != p.main) continue;
                    if (H_Dot(p.V(c) - pits[i], light) > 0f) continue;                       // the shadowed side has its frost
                    if (H_Near(p, c, 2) > 0 || !G_Room(p, glassD, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, glassD, c.x, c.z);
                    got++;
                }
            }
            for (int z = 9; ruts != null && z < p.H - 7; z += 7)
                for (int x = 9; x < p.W - 7; x += 7)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f) || c.GetTerrain(p.map) != p.main || !Chance(0.4f)) continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    for (int i = 0; i < pits.Count && ok; i++) if ((pits[i] - v).magnitude < pitR[i] + 2f) ok = false;
                    if (!ok || H_Near(p, c, 3) > 0 || !G_Room(p, ruts, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, ruts, c.x, c.z);
                }
        }

        // (round 526) how many things stand within r of c
        static int H_Near(PitPlan p, IntVec3 c, int r)
        {
            int n = 0;
            for (int dx = -r; dx <= r; dx++)
                for (int dz = -r; dz <= r; dz++)
                {
                    IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                    if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) n++;
                }
            return n;
        }

        // ---------------------------------------------------------------- the black maw
        static void MawLayout(PitPlan p)
        {
            p.ownExtras = true;
            H_AllFloor(p, p.main);
            ThingDef tooth = F("Tooth");
            // the lip of the throat
            p.Ring(p.MidV, 12.5f, 0, 0f, delegate(IntVec3 c) { p.Disc(p.V(c), 1.3f, delegate(IntVec3 d) { if (!p.Middle(d)) p.Floor(d, p.hi); }); });
            // the teeth stand in rows that sweep in from the dark and curve round into the throat, like the mouth of a
            // lamprey the size of the layer: each row on its own ridge of gum, open floor between the rows leading in
            int arms = 11;
            float spin = Rand.Range(0f, 360f), twist = Rand.Bool ? 62f : -62f;
            for (int i = 0; i < arms; i++)
            {
                float a0 = spin + i * 360f / arms;
                Vector3 last = new Vector3(-99f, 0f, -99f);
                for (float r = 15f; r < p.Reach * 1.45f; r += 0.35f)
                {
                    float a = a0 + twist * (float)Math.Log(r / 15f);
                    Vector3 at = p.MidV + Vector3Utility.FromAngleFlat(a) * r;
                    if (!p.In(at.ToIntVec3())) continue;
                    p.Disc(at, Mathf.Lerp(1.2f, 2.6f, r / p.Reach), delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, p.hi); });
                    if ((at - last).magnitude >= Mathf.Lerp(2.4f, 3.4f, r / p.Reach)) { IntVec3 c = at.ToIntVec3(); if (Chance(0.94f)) Put(p, tooth, c.x, c.z); last = at; }
                }
                // a short row of milk teeth between each pair of great rows, near the throat
                float am = a0 + 180f / arms;
                for (float r = 18f; r < 40f; r += 3f) { Vector3 at = p.MidV + Vector3Utility.FromAngleFlat(am + twist * (float)Math.Log(r / 15f)) * r; IntVec3 c = at.ToIntVec3(); Put(p, tooth, c.x, c.z); }
            }
            // the ridged roof of the mouth: low ridges across the floor between the rows, in rings
            for (float r = 26f; r < p.Reach * 1.4f; r += 13f)
                p.Ring(p.MidV, r, 0, 0f, delegate(IntVec3 c) { if (Chance(0.55f) && !p.Solid(c)) H_Floor(p, c, p.hi); });
            Unshut(p);
            p.Rim(4f);
            // what it has had: the front half of a skiff bitten off clean, lying out between the rows where it was let go;
            // and the tackle someone rigged over one of the great teeth to pull it for its ivory, the fang still on the chain
            ThingDef skiff = F("SwallowedSkiff"), tackle = F("ToothTackle");
            int skiffs = Rand.RangeInclusive(1, 2), tackles = Rand.RangeInclusive(1, 2);
            for (int t = 0; t < 60 && (skiffs > 0 || tackles > 0); t++)
            {
                bool isSkiff = skiffs > 0 && (tackles == 0 || t % 2 == 0);
                float r = isSkiff ? Rand.Range(28f, 70f) : Rand.Range(36f, 90f);
                float a0 = spin + Rand.RangeInclusive(0, arms - 1) * 360f / arms, a = a0 + twist * (float)Math.Log(r / 15f);
                // a skiff halfway between two rows, a tackle just beside one
                float off = isSkiff ? 180f / arms : (Rand.Bool ? 1f : -1f) * 2.6f / r * Mathf.Rad2Deg;
                Vector3 at = p.MidV + Vector3Utility.FromAngleFlat(a + off) * r;
                IntVec3 c = at.ToIntVec3();
                ThingDef d = isSkiff ? skiff : tackle;
                if (c.InHorDistOf(p.mid, 20f) || !G_Room(p, d, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, d, c.x, c.z);
                if (isSkiff) skiffs--; else tackles--;
            }
            // (round 340) more of what it has had: bitten oars lying in the open lanes between the rows, out past the milk
            // teeth, thicker the nearer the throat, the way everything in the maw goes; kept off the rows themselves
            ThingDef oars = F("BittenOars");
            List<Vector3> oarAt = new List<Vector3>();
            int wantO = Mathf.RoundToInt(p.Reach * 0.5f);
            for (int t = 0; t < wantO * 12 && oars != null && oarAt.Count < wantO; t++)
            {
                float r = Mathf.Lerp(44f, p.Reach * 1.3f, Rand.Value * Rand.Value);
                float a0 = spin + Rand.RangeInclusive(0, arms - 1) * 360f / arms + 180f / arms + Rand.Range(-0.22f, 0.22f) * 360f / arms;
                Vector3 at = p.MidV + Vector3Utility.FromAngleFlat(a0 + twist * (float)Math.Log(r / 15f)) * r;
                IntVec3 c = at.ToIntVec3();
                if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) == p.hi || c.GetEdifice(p.map) != null) continue;
                bool ok = true;
                foreach (Vector3 o in oarAt) if ((o - at).magnitude < 7f) ok = false;
                if (!ok || !G_Room(p, oars, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, oars, c.x, c.z);
                oarAt.Add(at);
            }
            // (round 408) the open lanes between the rows were bare black floor: the horn caps the teeth shed, lying in the
            // lanes close beside the rows; and out in the middle of the lanes, away from any tooth, the pores the maw
            // breathes its warm water through; on the lanes' own floor only, never on a ridge, nor beside anything standing;
            // laid last, so nothing before them moves
            ThingDef capsD = F("ShedToothCaps"), pore = F("BreathPores");
            for (int z = 6; z < p.H - 6; z += 5)
                for (int x = 6; x < p.W - 6; x += 5)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) != p.main || c.GetEdifice(p.map) != null || c.InHorDistOf(p.mid, 20f)) continue;
                    int toothNear = 99;
                    for (int dx = -4; dx <= 4; dx++)
                        for (int dz = -4; dz <= 4; dz++)
                        {
                            IntVec3 n = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!p.In(n)) continue;
                            Building e = n.GetEdifice(p.map);
                            if (e != null && e.def == tooth) toothNear = Mathf.Min(toothNear, Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dz)));
                        }
                    ThingDef what = toothNear <= 3 ? capsD : toothNear > 4 ? pore : null;
                    if (what == null || !Chance(what == capsD ? 0.45f : 0.22f)) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 n = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!p.In(n) || n.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 482) the wide outer lanes, far out between the great rows where the teeth stand furthest apart, were
            // still bare: there the floor of the maw is a tongue's, raised in clusters of taste buds, pale pink papillae
            // standing up like a field of little mushrooms; and nearer in, where the lanes narrow toward the throat, the
            // skeletons of the fish it had, picked clean and spat out, lying where they fell. Both only well away from any
            // tooth, on the lanes' own floor, beside nothing standing
            ThingDef buds = F("TasteBuds"), bones = F("PickedSkeletons");
            for (int z = 6; z < p.H - 6; z += 5)
                for (int x = 6; x < p.W - 6; x += 5)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) != p.main || c.GetEdifice(p.map) != null || c.InHorDistOf(p.mid, 22f)) continue;
                    bool far = true;
                    for (int dx = -5; dx <= 5 && far; dx++)
                        for (int dz = -5; dz <= 5 && far; dz++)
                        {
                            IntVec3 n = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!p.In(n)) continue;
                            Building e = n.GetEdifice(p.map);
                            if (e != null && e.def == tooth) far = false;
                        }
                    if (!far) continue;
                    bool outer = !c.InHorDistOf(p.mid, p.Reach * 0.7f);
                    ThingDef what = outer ? buds : bones;
                    if (!Chance(outer ? 0.3f : 0.6f)) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 n = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!p.In(n) || n.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 582) the maw was all teeth and leavings, nothing alive in it but what swims through. Now: at the foot
            // of some of the great teeth near the throat, a cleaning station, banded shrimp and a cleaner wrasse or two
            // picking the tooth over, the way they do a moray's; and round the lip of the throat, a ring of the maw's own
            // barbels, fleshy and pale, standing up out of the gum and leaning in toward the hole. Both lie flat and can be
            // walked over, so neither shuts a way
            ThingDef cleanD = F("CleaningStation"), barbD = F("LipBarbels");
            if (cleanD != null)
            {
                List<IntVec3> roots = new List<IntVec3>();
                for (int dx = -52; dx <= 52; dx++)
                    for (int dz = -52; dz <= 52; dz++)
                    {
                        IntVec3 q = new IntVec3(p.mid.x + dx, 0, p.mid.z + dz);
                        if (!q.InBounds(p.map) || !q.InHorDistOf(p.mid, 52f) || q.InHorDistOf(p.mid, 18f)) continue;
                        Building e = q.GetEdifice(p.map);
                        if (e != null && e.def == tooth) roots.Add(q);
                    }
                roots.Shuffle();
                List<IntVec3> stations = new List<IntVec3>();
                int wantC = Rand.RangeInclusive(6, 10);
                foreach (IntVec3 r in roots)
                {
                    if (stations.Count >= wantC) break;
                    bool apart = true;
                    foreach (IntVec3 o in stations) if (o.InHorDistOf(r, 9f)) apart = false;
                    if (!apart) continue;
                    foreach (IntVec3 dd in GenAdj.CardinalDirections)
                    {
                        IntVec3 c = r + dd;
                        if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || !G_Joined(p, c, 60)) continue;
                        GenSpawn.Spawn(cleanD, c, p.map);
                        stations.Add(r);
                        break;
                    }
                }
            }
            if (barbD != null)
            {
                int n = Rand.RangeInclusive(10, 14);
                float b0 = Rand.Range(0f, 360f);
                for (int k = 0; k < n; k++)
                {
                    IntVec3 c = (p.MidV + Vector3Utility.FromAngleFlat(b0 + k * 360f / n + Rand.Range(-6f, 6f)) * Rand.Range(13.6f, 15f)).ToIntVec3();
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || !G_Joined(p, c, 60)) continue;
                    GenSpawn.Spawn(barbD, c, p.map);
                }
            }
            // (round 605) still only ten kinds of thing in the whole mouth. Now: anchors it has swallowed, hooked fast in the
            // gum ridges beside the great teeth, their chains trailing off down the lanes, the way a pike keeps the lures it
            // has broken off; knots of hagfish tied up in their own slime beside the picked skeletons, the maw's cleaners;
            // and in the throat, between the milk teeth, bezoars, balls of hair and bone and swallowed gold it has coughed
            // up and could not keep down. Laid last, so nothing before them moves; none of them shuts a way
            ThingDef anchorD = F("SwallowedAnchor"), knotD = F("SlimeKnot"), bezD = F("Bezoar");
            if (anchorD != null)
            {
                List<IntVec3> anchors = new List<IntVec3>();
                int wantA = Rand.RangeInclusive(6, 9);
                for (int t = 0; t < 900 && anchors.Count < wantA; t++)
                {
                    IntVec3 c = (p.MidV + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(36f, p.Reach * 1.2f)).ToIntVec3();
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 6 || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) != p.hi || c.GetEdifice(p.map) != null) continue;
                    bool byTooth = false;
                    for (int dx = -2; dx <= 2 && !byTooth; dx++)
                        for (int dz = -2; dz <= 2 && !byTooth; dz++)
                        {
                            IntVec3 n = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!n.InBounds(p.map)) continue;
                            Building e = n.GetEdifice(p.map);
                            if (e != null && e.def == tooth) byTooth = true;
                        }
                    if (!byTooth) continue;
                    bool apart = true;
                    foreach (IntVec3 o in anchors) if (o.InHorDistOf(c, 16f)) apart = false;
                    if (!apart || !G_Room(p, anchorD, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, anchorD, c.x, c.z);
                    anchors.Add(c);
                }
            }
            if (knotD != null && bones != null)
            {
                List<Thing> skel = new List<Thing>(p.map.listerThings.ThingsOfDef(bones));
                foreach (Thing b in skel)
                {
                    if (!Chance(0.3f)) continue;
                    for (int t = 0; t < 8; t++)
                    {
                        IntVec3 c = b.Position + new IntVec3(Rand.RangeInclusive(-3, 3), 0, Rand.RangeInclusive(-3, 3));
                        if (c == b.Position || !p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) != p.main || c.GetEdifice(p.map) != null) continue;
                        if (!G_Room(p, knotD, c, 0) || !G_Joined(p, c, 60)) continue;
                        Put(p, knotD, c.x, c.z);
                        break;
                    }
                }
            }
            if (bezD != null)
            {
                List<IntVec3> bez = new List<IntVec3>();
                int wantB = Rand.RangeInclusive(3, 5);
                for (int t = 0; t < 400 && bez.Count < wantB; t++)
                {
                    IntVec3 c = (p.MidV + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(17f, 34f)).ToIntVec3();
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    bool apart = true;
                    foreach (IntVec3 o in bez) if (o.InHorDistOf(c, 10f)) apart = false;
                    if (!apart || !G_Room(p, bezD, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, bezD, c.x, c.z);
                    bez.Add(c);
                }
            }
        }

        // ---------------------------------------------------------------- the drowned sky
        static void DrownedSkyLayout(PitPlan p)
        {
            p.ownExtras = true;
            H_AllFloor(p, p.main);
            Vector3 rainDir = Vector3Utility.FromAngleFlat(180f + Rand.Range(-30f, 30f));
            List<Vector3> clouds = new List<Vector3>(), rainy = new List<Vector3>();
            List<float> rainW = new List<float>();
            // banks of cloud heaped up, each with its grey shadow under it on the south side, and rain falling from some
            for (int i = 0; i < 22; i++)
            {
                Vector3 c = H_Spot(p, p.keep + 14f, 10f, clouds, 26f);
                if (!H_Ok(p, c)) continue;
                clouds.Add(c);
                float w = Rand.Range(7f, 15f);
                List<Vector3> puffs = new List<Vector3>();
                for (int k = 0; k < 7; k++) puffs.Add(c + new Vector3(Rand.Range(-w, w), 0f, Rand.Range(-w * 0.35f, w * 0.45f)));
                foreach (Vector3 pf in puffs) p.Disc(pf + new Vector3(0.8f, 0f, -2.2f), Rand.Range(2.5f, 4.5f), delegate(IntVec3 cell) { H_Floor(p, cell, p.lo); });
                foreach (Vector3 pf in puffs) p.Disc(pf, Rand.Range(2.8f, 4.8f), delegate(IntVec3 cell) { H_Floor(p, cell, p.hi); });
                if (Chance(0.4f))
                {
                    rainy.Add(c); rainW.Add(w);
                    for (float x = -w * 0.7f; x < w * 0.7f; x += 2.2f)
                    {
                        Vector3 s = c + new Vector3(x, 0f, -5f);
                        p.Line(s, s + rainDir * Rand.Range(8f, 16f), 1f, delegate(IntVec3 cell) { if (Chance(0.75f)) H_Floor(p, cell, p.lo); });
                    }
                }
            }
            // a rainbow, laid on the floor in three bands
            Vector3 bow = PlaceSpot(p, 50, 40f);
            float bowTurn = Rand.Range(0f, 360f);
            for (float a = -80f; a <= 80f; a += 0.6f)
            {
                TerrainDef[] bands = { p.hi, p.main, p.lo };
                for (int b = 0; b < 3; b++) Pad(p, bow + Vector3Utility.FromAngleFlat(bowTurn + a) * (30f + b * 2.2f), 1.2f, bands[b]);
            }
            // kites come down out of the pale blue, their strings still going up
            ThingDef kite = F("LostKite");
            for (int k = 0; k < 7; k++) H_Put(p, kite, PlaceSpot(p, 14, 14f));
            Unshut(p);
            p.Rim(3f);
            // where the rainbow comes down there is a pot at each foot of it, as there always is; and on the cloudbanks the
            // basket of a balloon that flew too low, its cloth heaped slack beside it
            ThingDef pot = F("RainbowPot"), basket = F("BalloonBasket");
            for (int sg = -1; sg <= 1; sg += 2)
                for (int t = 0; t < 14; t++)
                {
                    IntVec3 c = (bow + Vector3Utility.FromAngleFlat(bowTurn + sg * Rand.Range(82f, 88f)) * Rand.Range(30f, 34.5f)).ToIntVec3();
                    if (!G_Room(p, pot, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, pot, c.x, c.z); break;
                }
            List<Vector3> banks = new List<Vector3>(clouds);
            banks.Shuffle();
            int baskets = Rand.RangeInclusive(1, 2);
            foreach (Vector3 cl in banks)
            {
                if (baskets <= 0) break;
                for (int t = 0; t < 10; t++)
                {
                    IntVec3 c = (cl + new Vector3(Rand.Range(-8f, 8f), 0f, Rand.Range(-3f, 4f))).ToIntVec3();
                    if (!G_Room(p, basket, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, basket, c.x, c.z); baskets--; break;
                }
            }
            // (round 221) on the tops of some of the other banks, the nest of a bird that collects what falls through the sky
            ThingDef nest = F("CloudNest");
            int nests = Rand.RangeInclusive(3, 6);
            banks.Shuffle();
            foreach (Vector3 cl in banks)
            {
                if (nest == null || nests <= 0) break;
                for (int t = 0; t < 10; t++)
                {
                    IntVec3 c = (cl + new Vector3(Rand.Range(-6f, 6f), 0f, Rand.Range(-2f, 3f))).ToIntVec3();
                    if (!c.InBounds(p.map) || c.GetTerrain(p.map) != p.hi) continue;
                    if (!G_Room(p, nest, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, nest, c.x, c.z); nests--; break;
                }
            }
            // (round 225) and all over the pale blue, the things the wind took from people, come down where they came down
            ThingDef lost = F("WindLost");
            List<Vector3> losts = new List<Vector3>();
            int nlost = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < nlost * 8 && lost != null && losts.Count < nlost; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 12f).ToIntVec3();
                bool ok = true;
                foreach (Vector3 o in losts) if ((o - p.V(c)).magnitude < 9f) ok = false;
                if (!ok || !G_Room(p, lost, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, lost, c.x, c.z);
                losts.Add(p.V(c));
            }
            // (round 254) two or three of the banks are thunderheads: forked scorches run out across the floor from under
            // them where the lightning came down, and where each struck it fused the floor into a branching tube of glass;
            // older ones stand alone out in the pale blue, their storms long gone
            ThingDef fulg = F("Fulgurite");
            List<Vector3> strikes = new List<Vector3>();
            List<Vector3> heads = new List<Vector3>(clouds);
            heads.Shuffle();
            int nheads = p.Reach > 85f ? 3 : 2;
            for (int hI = 0; hI < heads.Count && hI < nheads && fulg != null; hI++)
            {
                Vector3 cl = heads[hI];
                // the thunderhead itself goes dark inside, keeping a pale rim
                List<IntVec3> core = new List<IntVec3>();
                p.Disc(cl, 17f, delegate(IntVec3 cell)
                {
                    if (!cell.InBounds(p.map) || cell.GetTerrain(p.map) != p.hi) return;
                    for (int dx = -1; dx <= 1; dx++) for (int dz = -1; dz <= 1; dz++)
                    {
                        IntVec3 nb = new IntVec3(cell.x + dx, 0, cell.z + dz);
                        if (!nb.InBounds(p.map) || (nb.GetTerrain(p.map) != p.hi && nb.GetTerrain(p.map) != p.lo)) return;
                    }
                    core.Add(cell);
                });
                foreach (IntVec3 cell in core) H_Floor(p, cell, p.lo);
                int bolts = Rand.RangeInclusive(2, 4);
                for (int b = 0; b < bolts; b++)
                {
                    Vector3 at = cl + new Vector3(Rand.Range(-6f, 6f), 0f, -3f);
                    Vector3 dir = Vector3Utility.FromAngleFlat(rainDir.AngleFlat() + Rand.Range(-55f, 55f));
                    float len = Rand.Range(16f, 26f);
                    bool fell = true;
                    for (float u = 0f; u < len; u += 2.5f)
                    {
                        Vector3 nxt = at + dir * 2.5f + new Vector3(-dir.z, 0f, dir.x) * Rand.Range(-1.6f, 1.6f);
                        if (!p.In(nxt.ToIntVec3()) || nxt.ToIntVec3().DistanceToEdge(p.map) < 9) { fell = false; break; }
                        p.Line(at, nxt, 0.7f, delegate(IntVec3 cell) { if (cell.InBounds(p.map) && cell.GetTerrain(p.map) == p.main) H_Floor(p, cell, p.hi); });
                        if (u > 4f && Chance(0.3f))
                        {
                            Vector3 fork = nxt + Vector3Utility.FromAngleFlat(dir.AngleFlat() + (Chance(0.5f) ? 40f : -40f)) * Rand.Range(2.5f, 4f);
                            if (fork.ToIntVec3().DistanceToEdge(p.map) > 8) p.Line(nxt, fork, 0.5f, delegate(IntVec3 cell) { if (cell.InBounds(p.map) && cell.GetTerrain(p.map) == p.main) H_Floor(p, cell, p.hi); });
                        }
                        at = nxt;
                    }
                    if (!fell) continue;
                    p.Disc(at, 1.6f, delegate(IntVec3 cell) { if (Chance(0.6f)) H_Floor(p, cell, p.lo); });
                    IntVec3 c = at.ToIntVec3();
                    bool ok = true;
                    foreach (Vector3 o in strikes) if ((o - at).magnitude < 4f) ok = false;
                    foreach (Vector3 o in losts) if ((o - at).magnitude < 4f) ok = false;
                    if (!ok || !G_Room(p, fulg, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, fulg, c.x, c.z);
                    strikes.Add(at);
                }
            }
            int nold = Mathf.RoundToInt(p.Reach * 0.12f), old = 0;
            for (int t = 0; t < nold * 8 && fulg != null && old < nold; t++)
            {
                IntVec3 c = PlaceSpot(p, 10, 14f).ToIntVec3();
                bool ok = c.InBounds(p.map) && c.GetTerrain(p.map) == p.main;
                foreach (Vector3 o in strikes) if ((o - p.V(c)).magnitude < 10f) ok = false;
                foreach (Vector3 o in losts) if ((o - p.V(c)).magnitude < 5f) ok = false;
                if (!ok || !G_Room(p, fulg, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, fulg, c.x, c.z);
                strikes.Add(p.V(c)); old++;
            }
            // (round 277) hail: at the foot of each curtain of rain, where it comes down out of the cloud as ice before it
            // reaches the floor, drifts of hailstones lie heaped in the dust, two or three to a curtain
            ThingDef hail = F("HailDrift");
            List<Vector3> drifts = new List<Vector3>();
            for (int i = 0; i < rainy.Count && hail != null; i++)
            {
                int want = Rand.RangeInclusive(2, 3);
                for (int t = 0; t < want * 10 && want > 0; t++)
                {
                    Vector3 v = rainy[i] + new Vector3(Rand.Range(-rainW[i] * 0.7f, rainW[i] * 0.7f), 0f, -5f) + rainDir * Rand.Range(10f, 18f);
                    IntVec3 c = v.ToIntVec3();
                    if (!c.InBounds(p.map) || p.Middle(c) || c.GetTerrain(p.map) == p.hi) continue;
                    bool ok = true;
                    foreach (Vector3 o in drifts) if ((o - v).magnitude < 4.5f) ok = false;
                    foreach (Vector3 o in strikes) if ((o - v).magnitude < 4f) ok = false;
                    if (!ok || !G_Room(p, hail, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, hail, c.x, c.z);
                    drifts.Add(v); want--;
                }
            }
            // (round 286) and up on the cloudbanks, where nothing should grow, cloudberries: low clumps of round leaves with
            // the amber berries standing up out of them, two to four on most banks, some still in white bloom
            ThingDef berries = F("CloudberryPatch");
            List<Vector3> patches = new List<Vector3>();
            foreach (Vector3 cl in clouds)
            {
                if (berries == null || !Chance(0.85f)) continue;
                int want = Rand.RangeInclusive(2, 4);
                for (int t = 0; t < want * 10 && want > 0; t++)
                {
                    Vector3 v = cl + new Vector3(Rand.Range(-13f, 13f), 0f, Rand.Range(-4f, 6f));
                    IntVec3 c = v.ToIntVec3();
                    if (!c.InBounds(p.map) || c.GetTerrain(p.map) != p.hi) continue;
                    bool ok = true;
                    foreach (Vector3 o in patches) if ((o - v).magnitude < 3.5f) ok = false;
                    if (!ok || !G_Room(p, berries, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, berries, c.x, c.z);
                    patches.Add(v); want--;
                }
            }
            // (round 309) out on the pale blue, windrows of manna lichen: the wandering lichen the wind carries for days and
            // lets fall, lying in rows across the way it blew, three to five lumps to a row; off the cloudbanks, clear of
            // the strikes and the hail
            ThingDef manna = F("MannaLichen");
            Vector3 across = new Vector3(rainDir.z, 0f, -rainDir.x);
            List<Vector3> windrows = new List<Vector3>();
            int nrow = Mathf.RoundToInt(p.Reach * 0.25f);
            for (int t = 0; t < nrow * 12 && manna != null && windrows.Count < nrow; t++)
            {
                Vector3 g = PlaceSpot(p, 10, 14f);
                IntVec3 gc = g.ToIntVec3();
                if (!p.In(gc) || gc.GetTerrain(p.map) != p.main) continue;
                bool ok = true;
                foreach (Vector3 o in windrows) if ((o - g).magnitude < 13f) ok = false;
                foreach (Vector3 o in strikes) if ((o - g).magnitude < 6f) ok = false;
                foreach (Vector3 o in drifts) if ((o - g).magnitude < 6f) ok = false;
                foreach (Vector3 o in losts) if ((o - g).magnitude < 4f) ok = false;
                if (!ok) continue;
                int want = Rand.RangeInclusive(3, 5), got = 0;
                float bend = Rand.Range(-0.8f, 0.8f);
                for (int k = 0; k < want + 2 && got < want; k++)
                {
                    float u = (k - (want - 1) * 0.5f) * 2.2f;
                    IntVec3 c = (g + across * u + rainDir * (bend * u * u * 0.15f + Rand.Range(-0.5f, 0.5f))).ToIntVec3();
                    if (!p.In(c) || c.GetTerrain(p.map) != p.main || !G_Room(p, manna, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, manna, c.x, c.z); got++;
                }
                if (got > 0) windrows.Add(g);
            }
            // (round 358) the pale blue was still bare between the banks: thistledown the wind took up off the fields of the
            // world and let fall here, lying in soft drifts all over the open floor, banked deepest in the lee of the clouds;
            // off the cloudbanks, clear of the lichen rows, the strikes, the hail and the lost things
            ThingDef down = F("ThistledownDrift");
            for (int z = 10; down != null && z < p.H - 10; z += 11)
                for (int x = 10; x < p.W - 10; x += 11)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || c.GetTerrain(p.map) != p.main) continue;
                    Vector3 v = p.V(c);
                    bool lee = false;
                    foreach (Vector3 o in clouds) { Vector3 dv = v - o; float dm = dv.magnitude; if (dm > 0.1f && dm < 20f && (dv.x * rainDir.x + dv.z * rainDir.z) / dm > 0.5f) { lee = true; break; } }
                    if (!Chance(lee ? 0.75f : 0.45f)) continue;
                    bool ok = true;
                    foreach (Vector3 o in windrows) if ((o - v).magnitude < 7f) { ok = false; break; }
                    foreach (Vector3 o in strikes) if ((o - v).magnitude < 4f) ok = false;
                    foreach (Vector3 o in drifts) if ((o - v).magnitude < 4f) ok = false;
                    foreach (Vector3 o in losts) if ((o - v).magnitude < 3f) ok = false;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, down, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, down, c.x, c.z);
                }
            // (round 430) the pale blue was still bare between the banks and the drifts: gossamer where ballooning spiders
            // came down, and leaves the storms took up off far forests, in patches of each as the wind laid them; off the
            // cloudbanks, clear of the lichen rows, the strikes, the hail and the lost things, nor by the hole, nor beside
            // anything standing
            ThingDef gossD = F("Gossamer"), leafD = F("StormLeaves");
            Perlin patch = new Perlin(0.05, 2.0, 0.5, 2, Rand.Int, QualityMode.Medium);
            for (int sx = 7; gossD != null && leafD != null && sx < p.W - 7; sx += 6)
                for (int sz = 7; sz < p.H - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f) || c.GetTerrain(p.map) != p.main || !Chance(0.42f)) continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    foreach (Vector3 o in windrows) if ((o - v).magnitude < 4f) { ok = false; break; }
                    foreach (Vector3 o in strikes) if ((o - v).magnitude < 4f) ok = false;
                    foreach (Vector3 o in drifts) if ((o - v).magnitude < 4f) ok = false;
                    foreach (Vector3 o in losts) if ((o - v).magnitude < 3f) ok = false;
                    ThingDef what = patch.GetValue(c.x, 0, c.z) > 0.0 ? gossD : leafD;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 512) still bare: the tops of the cloudbanks, where weathervanes have come down out of the sky point first
            // and stuck there, still turning; the rainbow, where its colours have run off the edges of it in little spills; and
            // under the curtains of rain, where it has rained so long it stands in puddles that hold the sky; and in the dark
            // hearts of the thunderheads, ball lightning, lying there humming. Never by the hole, nor beside anything standing
            ThingDef vaneD = F("Weathervanes"), spillD = F("SpiltColours"), puddleD = F("RainPuddles"), ballD = F("BallLightning");
            for (int sx = 7; vaneD != null && spillD != null && puddleD != null && ballD != null && sx < p.W - 7; sx += 4)
                for (int sz = 7; sz < p.H - 7; sz += 4)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-1, 1), 0, sz + Rand.RangeInclusive(-1, 1));
                    if (!c.InBounds(p.map) || !p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 1.5f)) continue;
                    Vector3 v = p.V(c);
                    TerrainDef tf = c.GetTerrain(p.map);
                    float bowR = (v - bow).magnitude;
                    bool inRain = false;
                    for (int r = 0; r < rainy.Count && !inRain; r++)
                    {
                        Vector3 d = v - (rainy[r] + new Vector3(0f, 0f, -5f));
                        float alongR = d.x * rainDir.x + d.z * rainDir.z, acrossR = Mathf.Abs(d.x * rainDir.z - d.z * rainDir.x);
                        if (alongR > 1f && alongR < 15f && acrossR < rainW[r] * 0.7f + 1f) inRain = true;
                    }
                    bool onBank = false, inHead = false;
                    foreach (Vector3 o in clouds) if ((o - v).magnitude < 17f) { onBank = true; break; }
                    for (int hI = 0; hI < heads.Count && hI < nheads; hI++) if ((heads[hI] - v).magnitude < 15f) inHead = true;
                    ThingDef what;
                    if (bowR > 28.5f && bowR < 36.5f && Mathf.Abs(Mathf.DeltaAngle(bowTurn, (v - bow).AngleFlat())) < 80f) { what = spillD; if (!Chance(0.45f)) continue; }
                    else if (inRain && tf == p.lo) { what = puddleD; if (!Chance(0.55f)) continue; }
                    else if (onBank && tf == p.hi) { what = vaneD; if (!Chance(0.22f)) continue; }
                    else if (inHead && !inRain && tf == p.lo) { what = ballD; if (!Chance(0.4f)) continue; }
                    else continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 538) the open pale blue was still the barest thing on the layer (960 of its 1151 bare cells): out past
            // the foot of each curtain of rain, beyond its puddles, the little silver fish a waterspout took up somewhere
            // and let fall here, lying where they came down; in the lee of the cloudbanks, sky lanterns come down with
            // their candles burnt out; and everywhere else out in the open, small black stones with a fused skin that
            // fell from higher than the sky. Flat on the floor, never by the hole, nor beside anything standing
            ThingDef fishD = F("FishRain"), lanternD = F("SkyLanterns"), stoneD = F("Meteorites");
            for (int z = 6; fishD != null && lanternD != null && stoneD != null && z < p.H - 6; z += 4)
                for (int x = 6; x < p.W - 6; x += 4)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f) || c.GetTerrain(p.map) != p.main) continue;
                    Vector3 v = p.V(c);
                    bool past = false;
                    for (int r = 0; r < rainy.Count && !past; r++)
                    {
                        Vector3 d = v - (rainy[r] + new Vector3(0f, 0f, -5f));
                        float alongR = d.x * rainDir.x + d.z * rainDir.z, acrossR = Mathf.Abs(d.x * rainDir.z - d.z * rainDir.x);
                        if (alongR > 14f && alongR < 28f && acrossR < rainW[r] + 3f) past = true;
                    }
                    bool lee = false;                                                  // downwind of a bank, near it
                    foreach (Vector3 o in clouds) { Vector3 dv = v - o; float dm = dv.magnitude; if (dm > 0.1f && dm < 24f && (dv.x * rainDir.x + dv.z * rainDir.z) / dm > 0.55f) { lee = true; break; } }
                    ThingDef what;
                    int room;
                    if (past) { what = fishD; room = 3; }
                    else if (lee) { what = lanternD; room = 4; }
                    else { what = stoneD; room = 4; }
                    if (H_Near(p, c, room) > 0 || !Chance(0.7f) || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // ---------------------------------------------------------------- the beating heart
        static void H_Vessel(PitPlan p, Vector3 at, float heading, float width, int depth, TerrainDef t)
        {
            float len = Rand.Range(20f, 40f) * (1f + depth * 0.2f);
            for (float u = 0f; u < len; u += 1f)
            {
                heading += Rand.Range(-8f, 8f);
                at += Vector3Utility.FromAngleFlat(heading);
                if (!p.In(at.ToIntVec3())) return;
                Pad(p, at, width / 2f, t);
            }
            if (depth <= 0 || width < 1.3f) return;
            H_Vessel(p, at, heading - Rand.Range(20f, 40f), width * 0.72f, depth - 1, t);
            H_Vessel(p, at, heading + Rand.Range(20f, 40f), width * 0.72f, depth - 1, t);
        }
        static void HeartLayout(PitPlan p)
        {
            p.ownExtras = true;
            H_AllFloor(p, p.main);
            TerrainDef blood = p.pool ?? p.hi;
            float turn = Rand.Range(-25f, 25f);
            // the four chambers round the hole: two smaller ones above, two great ones below, thick walls of muscle round
            // them and between them, a valve through from each into the middle and from each upper one into the one
            // below, and a great vessel out of each to the rest of the layer
            Vector3[] cs = new Vector3[4]; float[] rs = { 22f, 22f, 29f, 29f };
            float[] angs = { -40f, 40f, -140f, 140f };
            for (int i = 0; i < 4; i++) cs[i] = p.MidV + Vector3Utility.FromAngleFlat(angs[i] + turn) * (rs[i] + 2f);
            p.Disc(p.MidV, 70f, delegate(IntVec3 c)
            {
                Vector3 v = p.V(c);
                float s1 = 9f, s2 = 9f; int i1 = -1;
                for (int i = 0; i < 4; i++)
                {
                    float s = (v - cs[i]).magnitude / rs[i];
                    if (s < s1) { s2 = s1; s1 = s; i1 = i; } else if (s < s2) s2 = s;
                }
                if (s1 > 1f + 3.4f / rs[i1]) return;
                if (p.Middle(c)) return;
                if (s1 > 1f || (s2 - s1) * rs[i1] < 2.6f) p.Rock(c);                            // the walls, and the walls between
            });
            for (int i = 0; i < 4; i++)
            {
                Vector3 toMid = (p.MidV - cs[i]).normalized, sd = new Vector3(toMid.z, 0f, -toMid.x);
                p.Line(cs[i], p.MidV, 5f, delegate(IntVec3 c) { p.Clear(c); });                                       // the valve into the middle
                for (int sg = -1; sg <= 1; sg += 2) Post(p, (cs[i] + toMid * (rs[i] * 0.55f) + sd * (sg * 3.8f)).ToIntVec3());   // its leaflets
                Vector3 outDir = (cs[i] - p.MidV).normalized;
                p.Line(cs[i] + outDir * (rs[i] - 4f), cs[i] + outDir * (rs[i] + 6f), 6f, delegate(IntVec3 c) { p.Clear(c); p.Floor(c, blood); });
                H_Vessel(p, cs[i] + outDir * (rs[i] + 5f), outDir.AngleFlat() + Rand.Range(-20f, 20f), 5.5f, 4, blood);
                for (int k = 0; k < 4; k++) H_Put(p, F("Tentacle"), cs[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(rs[i] * 0.45f, rs[i] * 0.8f));   // the cords
            }
            for (int s = 0; s < 2; s++)                                                                                // the valves from above to below
            {
                Vector3 m = (cs[s] + cs[s + 2]) * 0.5f, d = (cs[s + 2] - cs[s]).normalized;
                p.Line(m - d * 4f, m + d * 4f, 4.5f, delegate(IntVec3 c) { p.Clear(c); });
            }
            p.Disc(p.MidV, p.keep + 2.5f, delegate(IntVec3 c) { p.Clear(c); });
            for (int k = 0; k < 18; k++) { Vector3 at = PlaceSpot(p, 10, 60f); H_Vessel(p, at, Rand.Range(0f, 360f), 1.6f, 2, blood); }   // fine veins all over the rest
            Unshut(p);
            p.Rim(4f);
            // the physician who came down to listen to it: in a chamber or two a brass ear trumpet stood with its bell to the
            // wall of muscle, the stool behind it and the notebook dropped, and the open bag left by it
            ThingDef trumpet = F("ListeningTrumpet"), bag = F("DoctorsBag");
            List<int> chambers = new List<int> { 0, 1, 2, 3 };
            chambers.Shuffle();
            int listened = 0, want = Rand.RangeInclusive(1, 2);
            foreach (int i in chambers)
            {
                if (listened >= want) break;
                for (int t = 0; t < 16; t++)
                {
                    IntVec3 c = (cs[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (rs[i] - Rand.Range(3f, 4.5f))).ToIntVec3();
                    if (!G_Room(p, trumpet, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, trumpet, c.x, c.z); listened++;
                    for (int u = 0; u < 16; u++)
                    {
                        IntVec3 b2 = c + new IntVec3(Rand.RangeInclusive(-3, 3), 0, Rand.RangeInclusive(-3, 3));
                        if (b2.InHorDistOf(c, 1.5f) || !G_Room(p, bag, b2, 1) || !G_Joined(p, b2, 60)) continue;
                        Put(p, bag, b2.x, b2.z); break;
                    }
                    break;
                }
            }
            // (round 231) leeches fastened on the veins out over the rest of the layer, wherever one runs close under the
            // floor; by two or three of the knots an apothecary's jar, half filled
            ThingDef leeches = F("LeechCluster"), jar = F("LeechJar");
            List<Vector3> knots = new List<Vector3>();
            int nknot = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < nknot * 30 && leeches != null && knots.Count < nknot; t++)
            {
                IntVec3 c = new IntVec3(Rand.Range(8, p.W - 8), 0, Rand.Range(8, p.H - 8));
                if (c.GetTerrain(p.map) == blood || (p.V(c) - p.MidV).magnitude < 64f) continue;
                bool byVein = false;
                for (int dx = -1; dx <= 1; dx++)
                    for (int dz = -1; dz <= 1; dz++)
                    {
                        IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                        if (q.InBounds(p.map) && q.GetTerrain(p.map) == blood) byVein = true;
                    }
                if (!byVein) continue;
                bool ok = true;
                foreach (Vector3 o in knots) if ((o - p.V(c)).magnitude < 8f) ok = false;
                if (!ok || !G_Room(p, leeches, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, leeches, c.x, c.z);
                knots.Add(p.V(c));
            }
            knots.Shuffle();
            int jars = Rand.RangeInclusive(2, 3);
            foreach (Vector3 k in knots)
            {
                if (jar == null || jars <= 0) break;
                for (int t = 0; t < 10; t++)
                {
                    IntVec3 c = (k + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(2.5f, 3.5f)).ToIntVec3();
                    if (!c.InBounds(p.map) || c.GetTerrain(p.map) == blood || !G_Room(p, jar, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, jar, c.x, c.z); jars--; break;
                }
            }
            // (round 262) those who came down to it as to a shrine: little tin and silver hearts pinned into the warm walls of
            // the chambers with ribbons through them, a few to each chamber, none across a valve; and more of them along the
            // first stretch of each great vessel out, where the pilgrims walked in
            ThingDef tin = F("TinHearts");
            List<Vector3> pinned = new List<Vector3>();
            for (int i = 0; i < 4 && tin != null; i++)
            {
                Vector3 toMid = (p.MidV - cs[i]).normalized;
                int want4 = Rand.RangeInclusive(4, 6), put = 0;
                for (int t = 0; t < 60 && put < want4; t++)
                {
                    float ang = Rand.Range(0f, 360f);
                    Vector3 dirA = Vector3Utility.FromAngleFlat(ang);
                    float off = Mathf.Abs(Mathf.DeltaAngle(ang, toMid.AngleFlat()));
                    if (off < 28f || off > 158f) continue;                                                        // not across a valve or the vessel
                    Vector3 v = cs[i] + dirA * (rs[i] - Rand.Range(2.6f, 4f));
                    bool ok = true;
                    foreach (Vector3 o in pinned) if ((o - v).magnitude < 6f) ok = false;
                    IntVec3 c = v.ToIntVec3();
                    if (!ok || !G_Room(p, tin, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, tin, c.x, c.z);
                    pinned.Add(p.V(c)); put++;
                }
                Vector3 outDir = -toMid;
                for (float u = rs[i] + 9f; u < rs[i] + 40f; u += Rand.Range(7f, 10f))
                {
                    for (int k = 0; k < 6; k++)
                    {
                        Vector3 v = cs[i] + outDir * u + new Vector3(-outDir.z, 0f, outDir.x) * ((k % 2 == 0 ? 1f : -1f) * Rand.Range(5f, 8f));
                        IntVec3 c = v.ToIntVec3();
                        if (!c.InBounds(p.map) || c.GetTerrain(p.map) == blood || !G_Room(p, tin, c, 1) || !G_Joined(p, c, 60)) continue;
                        bool ok = true;
                        foreach (Vector3 o in pinned) if ((o - v).magnitude < 5f) ok = false;
                        if (!ok) continue;
                        Put(p, tin, c.x, c.z);
                        pinned.Add(p.V(c));
                        break;
                    }
                }
            }
            // (round 278) and the pilgrims who stayed the night: in most of the chambers a ring of sleeping rolls on the
            // warm floor, heads out to the beating wall, toes in to where their fire would have been if fire were let burn
            // in a heart; a straggler or two laid down apart from the ring
            ThingDef roll = F("SleepingRoll");
            for (int i = 0; i < 4 && roll != null; i++)
            {
                if (!Chance(0.8f)) continue;
                Vector3 outDir = (cs[i] - p.MidV).normalized, sd = new Vector3(outDir.z, 0f, -outDir.x);
                Vector3 camp = cs[i] + sd * (Rand.Value < 0.5f ? -1f : 1f) * rs[i] * Rand.Range(0.2f, 0.35f) + outDir * rs[i] * Rand.Range(0f, 0.2f);
                float ring = Rand.Range(4.5f, 6.5f), a0 = Rand.Range(0f, 360f);
                int n = Rand.RangeInclusive(4, 7);
                List<Vector3> laid = new List<Vector3>();
                for (int k = 0; k < n + 2; k++)
                {
                    Vector3 v = k < n ? camp + Vector3Utility.FromAngleFlat(a0 + k * 360f / n + Rand.Range(-10f, 10f)) * ring
                                      : cs[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(rs[i] * 0.3f, rs[i] * 0.7f);
                    bool ok = (v - cs[i]).magnitude < rs[i] - 3f;
                    foreach (Vector3 o in laid) if ((o - v).magnitude < 3.2f) ok = false;
                    foreach (Vector3 o in pinned) if ((o - v).magnitude < 3f) ok = false;
                    IntVec3 c = v.ToIntVec3();
                    if (!ok || !c.InBounds(p.map) || !G_Room(p, roll, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, roll, c.x, c.z);
                    laid.Add(p.V(c));
                }
            }
            // those who found no room in the chambers lay down out on the flesh in twos and threes, close beside a vein
            // for the warmth of it
            List<Vector3> camps = new List<Vector3>();
            int ncamp = Rand.RangeInclusive(4, 6);
            for (int t = 0; t < 400 && roll != null && camps.Count < ncamp; t++)
            {
                IntVec3 c = new IntVec3(Rand.Range(10, p.W - 10), 0, Rand.Range(10, p.H - 10));
                Vector3 v = p.V(c);
                if (c.GetTerrain(p.map) == blood || (v - p.MidV).magnitude < 66f) continue;
                bool byVein = false;
                for (int dx = -2; dx <= 2; dx++)
                    for (int dz = -2; dz <= 2; dz++)
                    {
                        IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                        if (q.InBounds(p.map) && q.GetTerrain(p.map) == blood) byVein = true;
                    }
                bool ok = byVein;
                foreach (Vector3 o in camps) if ((o - v).magnitude < 24f) ok = false;
                foreach (Vector3 o in knots) if ((o - v).magnitude < 5f) ok = false;
                if (!ok) continue;
                int got = 0, want3 = Rand.RangeInclusive(2, 3);
                List<Vector3> here = new List<Vector3>();
                for (int u = 0; u < 20 && got < want3; u++)
                {
                    IntVec3 b2 = (v + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 3.5f)).ToIntVec3();
                    bool ok2 = b2.InBounds(p.map) && b2.GetTerrain(p.map) != blood;
                    foreach (Vector3 o in here) if ((o - p.V(b2)).magnitude < 2.2f) ok2 = false;
                    if (!ok2 || !G_Room(p, roll, b2, 1) || !G_Joined(p, b2, 60)) continue;
                    Put(p, roll, b2.x, b2.z);
                    here.Add(p.V(b2)); got++;
                }
                if (got > 0) camps.Add(v);
            }
            // (round 310) out on the flesh, beside the veins and only where one runs close under, clumps of heartsease, as
            // though they drank from it; outside the chambers, clear of the leeches and the camps
            ThingDef ease = F("Heartsease");
            List<Vector3> beds = new List<Vector3>();
            int nbed = Mathf.RoundToInt(p.Reach * 0.25f);
            for (int t = 0; t < nbed * 30 && ease != null && beds.Count < nbed; t++)
            {
                IntVec3 c = new IntVec3(Rand.Range(8, p.W - 8), 0, Rand.Range(8, p.H - 8));
                Vector3 v = p.V(c);
                if (c.GetTerrain(p.map) == blood || (v - p.MidV).magnitude < 64f) continue;
                bool ok = true;
                foreach (Vector3 o in beds) if ((o - v).magnitude < 12f) ok = false;
                foreach (Vector3 o in camps) if ((o - v).magnitude < 7f) ok = false;
                foreach (Vector3 o in knots) if ((o - v).magnitude < 5f) ok = false;
                if (!ok) continue;
                int wantE = Rand.RangeInclusive(2, 4), gotE = 0;
                for (int u = 0; u < 20 && gotE < wantE; u++)
                {
                    IntVec3 q = (v + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 3f)).ToIntVec3();
                    if (!q.InBounds(p.map) || q.GetTerrain(p.map) == blood) continue;
                    bool byVein = false;
                    for (int dx = -1; dx <= 1 && !byVein; dx++)
                        for (int dz = -1; dz <= 1 && !byVein; dz++)
                        {
                            IntVec3 w = new IntVec3(q.x + dx, 0, q.z + dz);
                            if (w.InBounds(p.map) && w.GetTerrain(p.map) == blood) byVein = true;
                        }
                    if (!byVein || !G_Room(p, ease, q, 1) || !G_Joined(p, q, 60)) continue;
                    Put(p, ease, q.x, q.z); gotE++;
                }
                if (gotE > 0) beds.Add(v);
            }
            // (round 354) the open flesh was bare between the veins and the camps: wherever the pilgrims knelt they laid a heart
            // of candle stubs on the warm floor and strewed petals in it, in the chambers and out over the layer alike; never
            // on a vein, never crowding anything already down
            ThingDef candleD = F("CandleHeart");
            for (int z = 10; candleD != null && z < p.H - 10; z += 11)
                for (int x = 10; x < p.W - 10; x += 11)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!c.InBounds(p.map) || p.Solid(c) || p.Middle(c) || c.GetTerrain(p.map) != p.main || !Chance(0.45f)) continue;
                    bool near = false;
                    for (int dx = -4; dx <= 4 && !near; dx++)
                        for (int dz = -4; dz <= 4 && !near; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) near = true;
                            else if (Mathf.Abs(dx) <= 2 && Mathf.Abs(dz) <= 2 && q.GetTerrain(p.map) == blood) near = true;
                        }
                    if (near || !G_Room(p, candleD, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, candleD, c.x, c.z);
                }
            // (round 401) the flesh between was still bare: beside the veins, where one runs close under, the blood that
            // seeped up and set in clots; and out on the open flesh away from them, rings where the beat comes up through
            // the floor and the floor holds the shape of it; flat, never on a vein, never crowding anything already down;
            // laid last, so nothing before them moves
            ThingDef clot = F("Clots"), ripple = F("PulseRipples");
            for (int z = 7; z < p.H - 7; z += 6)
                for (int x = 7; x < p.W - 7; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || p.Solid(c) || p.Middle(c) || c.GetTerrain(p.map) != p.main) continue;
                    int veinAt = 99;
                    bool crowd = false;
                    for (int dx = -5; dx <= 5; dx++)
                        for (int dz = -5; dz <= 5; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map)) { crowd = true; continue; }
                            int dd = Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dz));
                            if (dd <= 2 && q.GetEdifice(p.map) != null) crowd = true;
                            if (q.GetTerrain(p.map) == blood && dd < veinAt) veinAt = dd;
                        }
                    if (crowd || veinAt < 1) continue;
                    ThingDef what = veinAt <= 3 ? clot : veinAt > 5 ? ripple : null;
                    if (what == null || !Chance(what == clot ? 0.5f : 0.35f)) continue;
                    if (!G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 500) still 6% bare, out on the open flesh. Four and five cells from a vein, where neither the clots nor
            // the ripples go, the pale puckered scar tissue of old hurts the heart has healed over (ScarTissue); and further
            // out, here and there, a long cut closed with black stitches, neat, the knots all on one side: the physician's
            // work, or somebody's (OldSutures). Flat, never on a vein, never crowding anything already down
            ThingDef scarD = F("ScarTissue"), sutD = F("OldSutures");
            for (int z = 9; scarD != null && sutD != null && z < p.H - 7; z += 5)
                for (int x = 9; x < p.W - 7; x += 5)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || p.Solid(c) || p.Middle(c) || c.GetTerrain(p.map) != p.main) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 1.5f)) continue;
                    int veinAt = 99;
                    bool crowd = false;
                    for (int dx = -6; dx <= 6; dx++)
                        for (int dz = -6; dz <= 6; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map)) { crowd = true; continue; }
                            int dd = Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dz));
                            if (dd <= 1 && q.GetEdifice(p.map) != null) crowd = true;
                            if (q.GetTerrain(p.map) == blood && dd < veinAt) veinAt = dd;
                        }
                    if (crowd || veinAt < 2) continue;
                    ThingDef what;
                    if (veinAt >= 4 && veinAt <= 5) { if (!Chance(0.45f)) continue; what = scarD; }
                    else if (veinAt > 5) { if (!Chance(0.08f)) continue; what = sutD; }
                    else continue;
                    if (!G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // ---------------------------------------------------------------- the open eye
        static void EyeLayout(PitPlan p)
        {
            p.ownExtras = true;
            float turn = Rand.Range(-12f, 12f) * Mathf.Deg2Rad, cs = Mathf.Cos(turn), sn = Mathf.Sin(turn);
            float hw = p.Reach * 0.98f, hh = p.Reach * 0.6f, iris = hh * 0.88f;
            TerrainDef lid = p.hi;
            Func<Vector3, Vector3> local = delegate(Vector3 v) { Vector3 d = v - p.MidV; return new Vector3(d.x * cs + d.z * sn, 0f, -d.x * sn + d.z * cs); };
            foreach (IntVec3 c in p.map.AllCells)
            {
                Vector3 l = local(p.V(c));
                float u = l.x / hw, edge = hh * (1f - u * u);
                float r = l.magnitude;
                if (Mathf.Abs(u) >= 1f || Mathf.Abs(l.z) > edge)
                {
                    // the lids: skin, creased along the line of the eye
                    float out_ = Mathf.Abs(l.z) - Mathf.Max(0f, edge);
                    p.Floor(c, Mathf.Repeat(out_, 9f) < 1.2f && out_ > 4f ? p.lo : lid);
                    continue;
                }
                if (r < 12f) { p.Floor(c, p.lo); continue; }                                                // the pupil
                if (r < iris)
                {
                    float a = l.AngleFlat();
                    bool fibre = Mathf.Repeat(a + Mathf.Sin(r * 0.25f) * 4f, 7f) < 1.1f;                    // the iris's spokes
                    bool ring = Mathf.Abs(r - iris * 0.45f) < 1f || Mathf.Abs(r - iris * 0.7f) < 0.8f;
                    p.Floor(c, ring ? lid : fibre ? lid : p.main);
                    if (Mathf.Abs(r - iris) < 1.8f) p.Floor(c, p.lo);                                       // its dark edge
                    continue;
                }
                p.Floor(c, p.main);                                                                         // the white of it
            }
            // a few red veins in the white, reaching in from the corners
            for (int k = 0; k < 10; k++)
            {
                float sg = k % 2 == 0 ? 1f : -1f;
                Vector3 at = p.MidV + new Vector3((hw - 4f) * sg * cs, 0f, (hw - 4f) * sg * sn) + new Vector3(0f, 0f, Rand.Range(-6f, 6f));
                float h = sg > 0 ? 270f : 90f;
                for (int s = 0; s < 40; s++)
                {
                    h += Rand.Range(-25f, 25f); at += Vector3Utility.FromAngleFlat(h);
                    if (local(at).magnitude < iris + 2f) break;
                    H_Floor(p, at.ToIntVec3(), lid);
                }
            }
            // the lashes: fans of them along both lids, longest in the middle of the upper lid
            ThingDef lash = F("Lash");
            for (float u = -0.9f; u <= 0.9f; u += 0.055f)
                for (int sg = -1; sg <= 1; sg += 2)
                {
                    float x = u * hw, e = hh * (1f - u * u);
                    Vector3 nrm = new Vector3(2f * hh * u / hw * -sg, 0f, sg).normalized;     // out of the lid
                    Vector3 root = new Vector3(x, 0f, sg * e);
                    int n = sg > 0 ? 4 : 2;
                    for (int k = 0; k < n; k++)
                    {
                        Vector3 l = root + nrm * (1.5f + k * 1.6f) + new Vector3(u * k * 1.2f * 2f, 0f, 0f);
                        Vector3 v = p.MidV + new Vector3(l.x * cs - l.z * sn, 0f, l.x * sn + l.z * cs);
                        if (Chance(0.85f)) H_Put(p, lash, v);
                    }
                }
            // the pink corner, and a tear standing in it
            Vector3 corner = p.MidV + new Vector3(-(hw - 6f) * cs, 0f, -(hw - 6f) * sn);
            Pad(p, corner, 4f, lid); Pad(p, corner + new Vector3(4f * cs, 0f, 4f * sn), 2f, p.lo);
            Unshut(p);
            p.Rim(4f);
            // (round 326) tear salt in the creases of the lids, where the tears have run out over the rim and down into the
            // folds and dried a tear at a time: crusts in short runs along each crease, thinner further out
            ThingDef salt = F("TearSalt");
            List<IntVec3> creases = new List<IntVec3>();
            foreach (IntVec3 c in p.map.AllCells)
            {
                if (c.GetTerrain(p.map) != p.lo || c.DistanceToEdge(p.map) < 6 || p.Solid(c)) continue;
                Vector3 lc = local(p.V(c));
                float uc = lc.x / hw;
                if (Mathf.Abs(uc) < 1f && Mathf.Abs(lc.z) <= hh * (1f - uc * uc)) continue;                // the eye itself
                creases.Add(c);
            }
            creases.Shuffle();
            List<Vector3> runs = new List<Vector3>();
            int wantRuns = Mathf.RoundToInt(p.Reach * 0.55f);
            foreach (IntVec3 c in creases)
            {
                if (salt == null || runs.Count >= wantRuns) break;
                Vector3 v = p.V(c);
                Vector3 lc = local(v);
                float uc = Mathf.Clamp(lc.x / hw, -1f, 1f), outC = Mathf.Abs(lc.z) - hh * (1f - uc * uc);
                if (outC > 40f && !Chance(0.4f)) continue;                                               // fewer further out
                bool ok = true;
                foreach (Vector3 o in runs) if ((o - v).magnitude < 7f) ok = false;
                if (!ok || !G_Room(p, salt, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, salt, c.x, c.z);
                runs.Add(v);
                // one or two more along the same crease
                int more = Rand.RangeInclusive(1, 3);
                for (int k = 0; k < 16 && more > 0; k++)
                {
                    IntVec3 q = c + new IntVec3(Rand.RangeInclusive(-3, 3), 0, Rand.RangeInclusive(-3, 3));
                    if (!q.InBounds(p.map) || q.GetTerrain(p.map) != p.lo || q.GetEdifice(p.map) != null || q.DistanceToEdge(p.map) < 6) continue;
                    if ((p.V(q) - v).magnitude < 1.9f || !G_Room(p, salt, q, 1) || !G_Joined(p, q, 60)) continue;
                    Put(p, salt, q.x, q.z);
                    more--;
                }
            }
            // (round 352) the eye itself was bare: on the white and over the iris, the floaters drift, faint threads knotted
            // with rings and beads, never on the pupil; and along the inside of the lower lid the tears stand in beads,
            // big and small, waiting to brim over
            ThingDef floatD = F("EyeFloaters"), tearD = F("TearBeads");
            List<Vector3> drifting = new List<Vector3>();
            for (float fz = -hh; floatD != null && fz <= hh; fz += 8f)
                for (float fx = -hw; fx <= hw; fx += 8f)
                {
                    Vector3 l = new Vector3(fx + Rand.Range(-3f, 3f), 0f, fz + Rand.Range(-3f, 3f));
                    float uf = l.x / hw;
                    if (Mathf.Abs(uf) >= 0.92f || Mathf.Abs(l.z) > hh * (1f - uf * uf) - 4f || l.magnitude < 16f) continue;
                    if (!Chance(0.42f)) continue;
                    Vector3 v = p.MidV + new Vector3(l.x * cs - l.z * sn, 0f, l.x * sn + l.z * cs);
                    IntVec3 c = v.ToIntVec3();
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    bool near = false;
                    foreach (Vector3 o in drifting) if ((o - v).magnitude < 5f) near = true;
                    if (near || !G_Room(p, floatD, c, 0)) continue;
                    Put(p, floatD, c.x, c.z);
                    drifting.Add(v);
                }
            Vector3 lastTear = new Vector3(-999f, 0f, 0f);
            for (float ut = -0.82f; tearD != null && ut <= 0.82f; ut += 0.02f)
            {
                float et = hh * (1f - ut * ut);
                Vector3 l = new Vector3(ut * hw, 0f, -(et - 2.6f));
                if (et < 6f || (l - lastTear).magnitude < 4.5f || !Chance(0.55f)) continue;
                Vector3 v = p.MidV + new Vector3(l.x * cs - l.z * sn, 0f, l.x * sn + l.z * cs);
                IntVec3 c = v.ToIntVec3();
                if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || !G_Room(p, tearD, c, 0)) continue;
                Put(p, tearD, c.x, c.z);
                lastTear = l;
            }
            // (round 387) the wide skin of the lids, away from the creases, was bare: styes come up on it, red and swollen,
            // in a scatter that thins further from the eye, never on a crease or right at the lid's rim
            ThingDef styeD = F("LidStyes");
            for (int sx = 6; styeD != null && sx < p.map.Size.x - 6; sx += 8)
                for (int sz = 6; sz < p.map.Size.z - 6; sz += 8)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || c.GetTerrain(p.map) != lid || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    Vector3 lc = local(p.V(c));
                    float uc = Mathf.Clamp(lc.x / hw, -1f, 1f), outC = Mathf.Abs(lc.z) - hh * (1f - uc * uc);
                    if (Mathf.Abs(lc.x / hw) < 1f && outC < 8f) continue;                                   // not on the lid's rim, among the lashes
                    if (!Chance(outC > 36f ? 0.22f : 0.4f)) continue;
                    int skin = 0;
                    for (int dx = -2; dx <= 2; dx++)
                        for (int dz = -2; dz <= 2; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (q.InBounds(p.map) && q.GetTerrain(p.map) == lid && q.GetEdifice(p.map) == null) skin++;
                        }
                    if (skin < 19 || !G_Room(p, styeD, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, styeD, c.x, c.z);
                }
            // (round 412) still bare: the white of the eye, where fine vessels wander in, finer at every branch; and the
            // lids' wide skin, come up in goosebumps where something walked on it. Never on the iris, the pupil, a crease or
            // the lid's rim, nor beside anything standing
            ThingDef capD = F("Capillaries"), gooseD = F("Goosebumps");
            for (int sx = 7; capD != null && gooseD != null && sx < p.map.Size.x - 7; sx += 6)
                for (int sz = 7; sz < p.map.Size.z - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    Vector3 lc = local(p.V(c));
                    float uc = Mathf.Clamp(lc.x / hw, -1f, 1f), outC = Mathf.Abs(lc.z) - hh * (1f - uc * uc);
                    bool inEye = Mathf.Abs(lc.x / hw) < 1f && outC < 0f;
                    TerrainDef tf = c.GetTerrain(p.map);
                    ThingDef what;
                    if (inEye)
                    {
                        if (tf != p.main || lc.magnitude < iris + 2.5f || outC > -3f) continue;        // the white only, off the lid's rim
                        what = capD;
                        if (!Chance(0.7f)) continue;
                    }
                    else
                    {
                        if (tf != lid || (Mathf.Abs(lc.x / hw) < 1f && outC < 8f)) continue;             // the skin, off the rim and its lashes
                        what = gooseD;
                        if (!Chance(0.5f)) continue;
                    }
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 465) the iris was the barest part of the eye: in its middle band the crypts, dark almond hollows
            // bridged by a thread or two; out toward its rim the freckles; and in close round the pupil, rarely, the light
            // caught in the wet of it, a window reflected where there is no window. Never on the rings or the dark edge
            ThingDef cryptD = F("IrisCrypts"), freckD = F("IrisFreckles"), glintD = F("CatchLights");
            int glints = 0;
            for (int sx = 10; cryptD != null && freckD != null && glintD != null && sx < p.map.Size.x - 7; sx += 6)
                for (int sz = 10; sz < p.map.Size.z - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    float rc = local(p.V(c)).magnitude;
                    if (rc > iris - 3f) continue;                                                           // the iris only
                    ThingDef what;
                    if (rc > iris * 0.45f + 2f && rc < iris * 0.7f - 1.5f) { what = cryptD; if (!Chance(0.55f)) continue; }
                    else if (rc > iris * 0.7f + 1.5f) { what = freckD; if (!Chance(0.5f)) continue; }
                    else if (rc < iris * 0.45f - 2f) { what = glintD; if (glints >= 2 || !Chance(0.3f)) continue; }
                    else continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                    if (what == glintD) glints++;
                }
            // (round 511) still bare: in close round the pupil, its ruff, a dark beaded frill on the pupil's rim, and outside
            // that the furrows that fold the iris when the pupil opens; out at both corners of the eye, the crow's feet, fans
            // of creases in the lids' skin; and far out on the skin, a lash or two that has come out and lies there curled,
            // as long as a man. Never on a ring, a crease, the lid's rim, nor beside anything standing
            ThingDef ruffD = F("PupilRuff"), furrowD = F("IrisFurrows"), crowD = F("CrowsFeet"), lashD = F("FallenLashes");
            for (int sx = 6; ruffD != null && furrowD != null && crowD != null && lashD != null && sx < p.map.Size.x - 6; sx += 4)
                for (int sz = 6; sz < p.map.Size.z - 6; sz += 4)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-1, 1), 0, sz + Rand.RangeInclusive(-1, 1));
                    if (!c.InBounds(p.map) || !p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 1.5f)) continue;
                    Vector3 lc = local(p.V(c));
                    float rc = lc.magnitude, uc = Mathf.Clamp(lc.x / hw, -1f, 1f), outC = Mathf.Abs(lc.z) - hh * (1f - uc * uc);
                    TerrainDef tf = c.GetTerrain(p.map);
                    ThingDef what;
                    if (rc >= 12f && rc < 15f) { what = ruffD; if (!Chance(0.7f)) continue; }
                    else if (rc >= 15f && rc < iris * 0.45f - 1.5f) { what = furrowD; if (!Chance(0.6f)) continue; }
                    else if (tf == lid && Mathf.Abs(lc.x) > hw * 0.86f && Mathf.Abs(lc.z) < hh * 0.55f) { what = crowD; if (!Chance(0.55f)) continue; }
                    else if (tf == lid && outC > 18f && (sx + sz) % 8 == 0) { what = lashD; if (!Chance(0.22f)) continue; }
                    else continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 541) the eye never closes, and still it was bare in every part of it: out on the lids' skin, acorn
            // barnacles have settled and grown, the way they will on anything that keeps still in the sea; on the white,
            // the oil of the tear film lies in sheens that run with colour; and in the iris, pale specks like grains of
            // chalk. Never on a ring, a crease, the lid's rim, nor near anything else
            ThingDef barnD = F("LidBarnacles"), filmD = F("TearFilm"), speckD = F("IrisSpecks");
            for (int z = 6; barnD != null && filmD != null && speckD != null && z < p.H - 6; z += 4)
                for (int x = 6; x < p.W - 6; x += 4)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f)) continue;
                    Vector3 lc = local(p.V(c));
                    float rc = lc.magnitude, uc = Mathf.Clamp(lc.x / hw, -1f, 1f), outC = Mathf.Abs(lc.z) - hh * (1f - uc * uc);
                    bool inEye = Mathf.Abs(lc.x / hw) < 1f && outC < 0f;
                    TerrainDef tf = c.GetTerrain(p.map);
                    ThingDef what;
                    int room;
                    if (!inEye) { if (tf != lid || outC < 6f) continue; what = barnD; room = 4; }
                    else if (rc > iris + 2.5f) { if (tf != p.main || outC > -3f) continue; what = filmD; room = 4; }
                    else if (rc > 15f && rc < iris - 2.5f) { if (tf != p.main) continue; what = speckD; room = 3; }
                    else continue;
                    if (H_Near(p, c, room) > 0 || !Chance(0.7f) || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // ---------------------------------------------------------------- the upside-down sea
        static void UndersideLayout(PitPlan p)
        {
            p.ownExtras = true;
            float a = Rand.Range(0.3f, 0.38f), b = Rand.Range(0.09f, 0.13f);
            // the underside of the surface: bright, the light running over it in a net of rippling lines
            foreach (IntVec3 c in p.map.AllCells)
            {
                float v = Mathf.Sin(c.x * a + Mathf.Sin(c.z * b) * 2.4f) + Mathf.Sin(c.z * a * 0.9f + Mathf.Sin(c.x * b * 1.1f) * 2.2f);
                p.Floor(c, Mathf.Abs(v) < 0.2f ? p.lo : v > 1.6f ? p.hi : p.main);
            }
            ThingDef keel = F("Keel"), oar = F("DippedOar");
            List<Vector3> boats = new List<Vector3>();
            List<Vector3> bows = new List<Vector3>(), sterns = new List<Vector3>();
            List<Vector3> hullAt = new List<Vector3>(); List<float> hullR = new List<float>();
            List<Vector3> shipAt = new List<Vector3>(), shipD = new List<Vector3>(); List<float> shipLen = new List<float>(), shipBeam = new List<float>();
            // the bottoms of boats floating on it, seen from beneath: each hull's planking, its keel, oars dipping through
            // beside the rowing boats, a ring of ripples round each; and the long shadow-hull of two ships
            for (int i = 0; i < 26; i++)
            {
                bool ship = i < 2;
                float len = ship ? Rand.Range(40f, 52f) : Rand.Range(7f, 11f), beam = ship ? len * 0.24f : len * Rand.Range(0.42f, 0.5f);
                Vector3 c = H_Spot(p, p.keep + len * 0.5f + 8f, len * 0.6f + 4f, boats, ship ? len : len + 14f);
                if (!H_Ok(p, c)) continue;
                boats.Add(c);
                hullAt.Add(c); hullR.Add(len * 0.5f + 3f);
                Vector3 d = Vector3Utility.FromAngleFlat(Rand.Range(0f, 180f)), s = new Vector3(d.z, 0f, -d.x);
                p.Disc(c, len * 0.5f + 5f, delegate(IntVec3 cell) { H_Floor(p, cell, p.main); });                       // the calm round it
                p.Ring(c, len * 0.5f + 2.5f, 0, 0f, delegate(IntVec3 cell) { if (Chance(0.8f)) H_Floor(p, cell, p.lo); });
                p.Ring(c, len * 0.5f + 5f, 0, 0f, delegate(IntVec3 cell) { if (Chance(0.5f)) H_Floor(p, cell, p.lo); });
                p.Disc(c, len * 0.55f, delegate(IntVec3 cell)
                {
                    Vector3 v = p.V(cell) - c;
                    float u = H_Dot(v, d) / (len * 0.5f), w = H_Dot(v, s);
                    if (Mathf.Abs(u) >= 1f) return;
                    float half = beam * 0.5f * Mathf.Sqrt(1f - u * u) * (u > 0f ? 1f - u * 0.3f : 1f);
                    if (Mathf.Abs(w) > half) return;
                    H_Floor(p, cell, Mathf.Abs(w) > half - 1f || Mathf.Abs(w) < 0.6f ? p.lo : p.hi);
                });
                if (ship) { shipAt.Add(c); shipD.Add(d); shipLen.Add(len); shipBeam.Add(beam); }
                if (ship) { for (int sg = -1; sg <= 1; sg += 2) bows.Add(c + d * (len * 0.3f) + s * (sg * (beam * 0.5f + 3f))); continue; }
                sterns.Add(c - d * (len * 0.5f + 3f));
                H_Put(p, keel, c);
                if (Chance(0.6f)) for (int sg = -1; sg <= 1; sg += 2) H_Put(p, oar, c + s * (sg * (beam * 0.5f + 2.5f)));
            }
            Unshut(p);
            p.Rim(3f);
            // what hangs down through it from the boats: an anchor beside the bow of each ship, its chain going up into the
            // hull, and nets trailed astern of some of the rowing boats, sagging down into the light with weed in them
            ThingDef anchor = F("HungAnchor"), net = F("TrailingNet");
            for (int i = 0; i < bows.Count; i += 2)
                for (int k = 0; k < 2; k++)
                {
                    IntVec3 c = bows[i + ((k + i / 2) % 2)].ToIntVec3();
                    if (!G_Room(p, anchor, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, anchor, c.x, c.z); break;
                }
            sterns.Shuffle();
            int nets = Rand.RangeInclusive(2, 3);
            foreach (Vector3 st in sterns)
            {
                if (nets <= 0) break;
                IntVec3 c = st.ToIntVec3();
                if (!G_Room(p, net, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, net, c.x, c.z); nets--;
            }
            // (round 227) and all over the open surface, away from the hulls, whatever else is floating on it
            ThingDef drift = F("SurfaceDrift");
            List<Vector3> drifts = new List<Vector3>();
            int ndrift = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < ndrift * 8 && drift != null && drifts.Count < ndrift; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 10f).ToIntVec3();
                Vector3 v = p.V(c);
                bool ok = true;
                for (int i = 0; i < hullAt.Count && ok; i++) if ((hullAt[i] - v).magnitude < hullR[i]) ok = false;
                foreach (Vector3 o in drifts) if ((o - v).magnitude < 9f) ok = false;
                if (!ok || !G_Room(p, drift, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, drift, c.x, c.z);
                drifts.Add(v);
            }
            // (round 258) the wind has combed the floating weed into long lines across the surface, parallel, a long way
            // apart: rafts of it strung out along each line with gaps between, going round the hulls
            ThingDef weed = F("WeedRaft");
            if (weed != null)
            {
                Vector3 wd = Vector3Utility.FromAngleFlat(Rand.Range(0f, 180f)), ws = new Vector3(-wd.z, 0f, wd.x);
                float gap = Rand.Range(24f, 32f);
                float off0 = Rand.Range(-gap * 0.5f, gap * 0.5f);
                List<Vector3> rafts = new List<Vector3>();
                for (float off = off0 - gap * 4f; off <= gap * 4f; off += gap)
                {
                    float ph = Rand.Range(0f, 6.3f), amp = Rand.Range(2f, 4f), gph = Rand.Range(0f, 6.3f);
                    float u = -p.Reach * 1.5f;
                    while (u < p.Reach * 1.5f)
                    {
                        u += Rand.Range(3.5f, 6.5f);
                        if (Mathf.Sin(u * 0.07f + gph) < -0.15f) continue;                                     // a gap in the line
                        Vector3 v = p.MidV + wd * u + ws * (off + amp * Mathf.Sin(u * 0.05f + ph) + Rand.Range(-1f, 1f));
                        IntVec3 c = v.ToIntVec3();
                        if (!p.In(c) || c.DistanceToEdge(p.map) < 8 || c.InHorDistOf(p.mid, p.keep + 4f)) continue;
                        bool ok = true;
                        for (int i = 0; i < hullAt.Count && ok; i++) if ((hullAt[i] - v).magnitude < hullR[i]) ok = false;
                        foreach (Vector3 o in drifts) if ((o - v).magnitude < 3f) ok = false;
                        if (!ok || !G_Room(p, weed, c, 1) || !G_Joined(p, c, 60)) continue;
                        Put(p, weed, c.x, c.z);
                        rafts.Add(v);
                    }
                }
            }
            // (round 282) goose barnacles grown thick on the ships' bottoms, worst at the waterline and astern where the
            // hull is slowest through the water; and a clump or two on the odd rowing boat that has lain too long
            ThingDef goose = F("GooseBarnacles");
            List<Vector3> geese = new List<Vector3>();
            for (int i = 0; i < shipAt.Count && goose != null; i++)
            {
                Vector3 d = shipD[i], s = new Vector3(d.z, 0f, -d.x);
                int want6 = Rand.RangeInclusive(9, 14), put = 0;
                for (int t = 0; t < want6 * 12 && put < want6; t++)
                {
                    float u = Rand.Range(-0.85f, 0.75f);
                    if (u > 0f && Chance(0.5f)) u = -u;                                                         // more astern
                    float half = shipBeam[i] * 0.5f * Mathf.Sqrt(1f - u * u) * (u > 0f ? 1f - u * 0.3f : 1f);
                    float w = (Rand.Value < 0.5f ? -1f : 1f) * half * Mathf.Sqrt(Rand.Range(0.05f, 1f)) * 0.85f;   // more toward the sides
                    Vector3 v = shipAt[i] + d * (u * shipLen[i] * 0.5f) + s * w;
                    bool ok = true;
                    foreach (Vector3 o in geese) if ((o - v).magnitude < 3.6f) ok = false;
                    IntVec3 c = v.ToIntVec3();
                    if (!ok || !p.In(c) || !G_Room(p, goose, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, goose, c.x, c.z);
                    geese.Add(p.V(c)); put++;
                }
            }
            for (int i = 0; i < hullAt.Count && goose != null; i++)
            {
                if (shipAt.Contains(hullAt[i]) || !Chance(0.3f)) continue;
                for (int t = 0; t < 8; t++)
                {
                    IntVec3 c = (hullAt[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1f, hullR[i] - 4f)).ToIntVec3();
                    if (!p.In(c) || !G_Room(p, goose, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, goose, c.x, c.z); break;
                }
            }
            // (round 316) out on the open surface, away from the hulls: rafts of pumice from some far eruption, a patch of
            // frothy stones riding together, three to six pieces to a raft
            ThingDef pumice = F("PumiceRaft");
            List<Vector3> patches = new List<Vector3>();
            int npatch = Mathf.RoundToInt(p.Reach * 0.18f);
            for (int t = 0; t < npatch * 14 && pumice != null && patches.Count < npatch; t++)
            {
                Vector3 g = PlaceSpot(p, 10, 14f);
                bool ok = p.In(g.ToIntVec3());
                for (int i = 0; i < hullAt.Count && ok; i++) if ((hullAt[i] - g).magnitude < hullR[i] + 4f) ok = false;
                foreach (Vector3 o in patches) if ((o - g).magnitude < 15f) ok = false;
                foreach (Vector3 o in drifts) if ((o - g).magnitude < 6f) ok = false;
                if (!ok) continue;
                int wantR = Rand.RangeInclusive(3, 6), gotR = 0;
                for (int u = 0; u < 24 && gotR < wantR; u++)
                {
                    IntVec3 c = (g + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 4f)).ToIntVec3();
                    if (!p.In(c) || !G_Room(p, pumice, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, pumice, c.x, c.z); gotR++;
                }
                if (gotR > 0) patches.Add(g);
            }
            // (round 370) it is raining up there, on the far side of the surface: a squall or two going over in a broad
            // band, every drop striking through as a set of spreading rings, thick under the squall and a stray few
            // outside it; out on the open surface, clear of the hulls, the drift and the pumice
            ThingDef rain = F("RainRings");
            if (rain != null)
            {
                Vector3 rd = Vector3Utility.FromAngleFlat(Rand.Range(0f, 180f)), rs = new Vector3(-rd.z, 0f, rd.x);
                int nsq = Rand.RangeInclusive(1, 2);
                float[] sqOff = new float[nsq], sqW = new float[nsq];
                for (int i = 0; i < nsq; i++) { sqOff[i] = Rand.Range(-p.Reach * 0.6f, p.Reach * 0.6f); sqW[i] = Rand.Range(16f, 24f); }
                for (int z = 7; z < p.H - 7; z += 9)
                    for (int x = 7; x < p.W - 7; x += 9)
                    {
                        IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                        if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || c.InHorDistOf(p.mid, p.keep + 4f)) continue;
                        Vector3 v = p.V(c);
                        float under = 0f;
                        for (int i = 0; i < nsq; i++)
                        {
                            float off = Mathf.Abs(H_Dot(v - p.MidV, rs) - sqOff[i]);
                            if (off < sqW[i]) under = Mathf.Max(under, 1f - off / sqW[i]);
                        }
                        if (!Chance(0.22f + 0.63f * Mathf.Sqrt(under))) continue;
                        bool ok = true;
                        for (int i = 0; i < hullAt.Count && ok; i++) if ((hullAt[i] - v).magnitude < hullR[i] + 2f) ok = false;
                        foreach (Vector3 o in drifts) if ((o - v).magnitude < 5f) ok = false;
                        foreach (Vector3 o in patches) if ((o - v).magnitude < 7f) ok = false;
                        for (int dx = -2; dx <= 2 && ok; dx++)
                            for (int dz = -2; dz <= 2 && ok; dz++)
                            {
                                IntVec3 n = new IntVec3(c.x + dx, 0, c.z + dz);
                                if (p.In(n) && n.GetEdifice(p.map) != null) ok = false;
                            }
                        if (!ok || !G_Room(p, rain, c, 0) || !G_Joined(p, c, 60)) continue;
                        Put(p, rain, c.x, c.z);
                    }
            }
            // (round 405) the calm beside the two ships was bare, and so was much of the open surface between the drift:
            // the ships' bilges pumped out on the calm round each, a sheen of every colour, never on the hull's own
            // shadow; and out on the open surface, clear of every hull, bubbles coming loose and falling away into the
            // dark; laid last, so nothing before them moves
            ThingDef slick = F("BilgeSlick"), fall = F("FallingBubbles");
            for (int z = 6; z < p.H - 6; z += 5)
                for (int x = 6; x < p.W - 6; x += 5)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || c.InHorDistOf(p.mid, p.keep + 4f)) continue;
                    Vector3 v = p.V(c);
                    bool byShip = false, onHull = false, nearHull = false;
                    for (int i = 0; i < shipAt.Count; i++)
                    {
                        Vector3 r = v - shipAt[i];
                        if (r.magnitude > shipLen[i] * 0.5f + 5f) continue;
                        byShip = true;
                        Vector3 sd = new Vector3(shipD[i].z, 0f, -shipD[i].x);
                        float u = H_Dot(r, shipD[i]) / (shipLen[i] * 0.5f), w = H_Dot(r, sd);
                        if (Mathf.Abs(u) < 1.1f && Mathf.Abs(w) < shipBeam[i] * 0.5f + 2.5f) onHull = true;
                    }
                    if (onHull) continue;
                    if (!byShip) for (int i = 0; i < hullAt.Count; i++) if ((hullAt[i] - v).magnitude < hullR[i] + 2f) nearHull = true;
                    if (nearHull) continue;
                    ThingDef what = byShip ? slick : fall;
                    if (what == null || !Chance(byShip ? 0.6f : 0.3f)) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 n = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!p.In(n) || n.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 521) the open surface was still bare in patches between the drift and the squalls, and so was the calm
            // round the ships: from beside the ships, somebody's fishing lines let down through the surface, a red float's
            // underside, the line, two hooks baited; out on the open surface, fleets of by-the-wind sailors, blue floats
            // with clear sails up, and here and there glass net floats come loose in their knotted nets. Never on a hull or
            // its shadow, nor by the hole, and only where little else lies near
            ThingDef sailD = F("WindSailors"), floatD = F("NetFloats"), lineD = F("HangingLines");
            for (int sx = 7; sailD != null && floatD != null && lineD != null && sx < p.W - 7; sx += 4)
                for (int sz = 7; sz < p.H - 7; sz += 4)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-1, 1), 0, sz + Rand.RangeInclusive(-1, 1));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || !p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f)) continue;
                    Vector3 v = p.V(c);
                    bool byShip = false, onHull = false, nearHull = false;
                    for (int i = 0; i < shipAt.Count; i++)
                    {
                        Vector3 r = v - shipAt[i];
                        if (r.magnitude > shipLen[i] * 0.5f + 5f) continue;
                        byShip = true;
                        Vector3 sd = new Vector3(shipD[i].z, 0f, -shipD[i].x);
                        float u = H_Dot(r, shipD[i]) / (shipLen[i] * 0.5f), w = H_Dot(r, sd);
                        if (Mathf.Abs(u) < 1.1f && Mathf.Abs(w) < shipBeam[i] * 0.5f + 2.5f) onHull = true;
                    }
                    if (onHull) continue;
                    if (!byShip) for (int i = 0; i < hullAt.Count; i++) if ((hullAt[i] - v).magnitude < hullR[i] + 2f) nearHull = true;
                    if (nearHull) continue;
                    if (!Chance(byShip ? 0.3f : 0.35f)) continue;
                    ThingDef what = byShip ? lineD : (Chance(0.25f) ? floatD : sailD);
                    int near = 0;
                    for (int dx = -4; dx <= 4 && near < 2; dx++)
                        for (int dz = -4; dz <= 4 && near < 2; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (q.InBounds(p.map) && q.GetEdifice(p.map) != null) near++;
                        }
                    if (near >= 2) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 n = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!p.In(n) || n.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }
    }
}
