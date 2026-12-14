using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 13 of the perfect cesspit: the wishing floor, which was a plain of coins with forty identical rings.
// Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE WISHING FLOOR. "Every coin anybody ever threw down a well": so it lies under every well there is, and the
        // wells are where the towns above are. The plain of coins (OS_PitCoinFloor, which PitWishes needs underfoot), and
        // in it the bottoms of the wells in the shapes of the places above them:
        //  - the hole is the deepest well of all, its fallen coping round it, the coins heaped to its lip;
        //  - a town's street of pumps, a line of wells along a street that is not there;
        //  - a market square, wells round a square, the market cross's well in the middle;
        //  - a village green, one wishing well with its roof come down beside it, and a doll;
        //  - lonely farm wells out in the dark;
        // under each well its bucket on its rope (PitWishes' buckets: a diver who waits by one finds something let down
        // in it), the coins heaped round, its well-stones tumbled, and the coins rippled in rings round it the way water
        // rings round a coin thrown in. Empty ropes hang here and there, and at night lanterns come down on them
        // (PitNightShift). Where the coins thin out, dark silt.
        static void WishesLayout(PitPlan p)
        {
            p.ownExtras = true;
            CellRect site = p.Inset(8);
            TerrainDef coins = p.main, silt = p.lo, stone = p.hi;
            foreach (IntVec3 c in p.map.AllCells) p.Floor(c, coins);
            int seed = Rand.Int & 1023;
            foreach (IntVec3 c in p.map.AllCells)
                if (VNoise((c.x + seed) * 0.035f, (c.z - seed) * 0.035f) < 0.16f) p.Floor(c, silt);
            List<Vector3> wells = new List<Vector3>();
            Func<Vector3, float, bool> Room = delegate(Vector3 v, float r)
            {
                if (!site.Contains(v.ToIntVec3()) || (v - p.MidV).magnitude < p.keep + 16f + r) return false;
                for (int i = 0; i < wells.Count; i++) if ((wells[i] - v).magnitude < r) return false;
                return true;
            };

            // the deepest well: its coping fallen round the hole, the coins heaped to its lip
            float R0 = p.keep + 2.5f;
            p.Ring(p.MidV, R0, 0, 0f, delegate(IntVec3 c) { p.Floor(c, stone); });
            for (int k = 0; k < 18; k++)
            {
                IntVec3 c = (p.MidV + Vector3Utility.FromAngleFlat(k * 20f + Rand.Range(-4f, 4f)) * (R0 + 1.5f)).ToIntVec3();
                if (Chance(0.75f)) Put(p, F("WellStones"), c.x, c.z);
                IntVec3 h = (p.MidV + Vector3Utility.FromAngleFlat(k * 20f + 10f) * (R0 + Rand.Range(3.5f, 6f))).ToIntVec3();
                if (Chance(0.6f)) Put(p, F("CoinHeap"), h.x, h.z);
            }
            for (int k = 0; k < 4; k++)
            {
                IntVec3 c = (p.MidV + Vector3Utility.FromAngleFlat(45f + k * 90f) * (R0 + 8f)).ToIntVec3();
                Put(p, F("EmptyRope"), c.x, c.z);
            }

            // a town's street of pumps
            int streets = Mathf.Max(1, site.Width * site.Height / 22000);
            for (int s = 0; s < streets; s++)
                for (int t = 0; t < 30; t++)
                {
                    Vector3 a = PlaceSpot(p, 20, 30f);
                    float ang = Rand.Range(0, 4) * 45f + Rand.Range(-8f, 8f);
                    Vector3 d = Vector3Utility.FromAngleFlat(ang);
                    int n = Rand.RangeInclusive(4, 7); bool ok = true;
                    for (int i = 0; i < n && ok; i++) ok = Room(a + d * (i * 11f), 9f);
                    if (!ok) continue;
                    for (int i = 0; i < n; i++) { Vector3 v = a + d * (i * 11f); wells.Add(v); WishWell(p, v, 0.8f); }
                    break;
                }
            // a market square: eight wells round it, the cross's well in the middle
            int squares = Mathf.Max(1, site.Width * site.Height / 30000);
            for (int s = 0; s < squares; s++)
                for (int t = 0; t < 30; t++)
                {
                    Vector3 a = PlaceSpot(p, 30, 40f);
                    if (!Room(a, 26f)) continue;
                    wells.Add(a); WishWell(p, a, 1.3f);
                    p.Ring(a, 6.5f, 0, 0f, delegate(IntVec3 c) { if (Chance(0.6f)) p.Floor(c, stone); });
                    for (int k = 0; k < 8; k++)
                    {
                        Vector3 v = a + Vector3Utility.FromAngleFlat(k * 45f) * (k % 2 == 0 ? 16f : 19f);
                        wells.Add(v); WishWell(p, v, 0.7f);
                    }
                    break;
                }
            // village greens: one wishing well, its little roof down beside it, and sometimes a doll
            int greens = Mathf.Max(2, site.Width * site.Height / 12000);
            for (int s = 0; s < greens; s++)
                for (int t = 0; t < 30; t++)
                {
                    Vector3 a = PlaceSpot(p, 16, 24f);
                    if (!Room(a, 15f)) continue;
                    wells.Add(a); WishWell(p, a, 1f);
                    IntVec3 r = (a + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * 5.5f).ToIntVec3();
                    PutBig(p, F("FallenWellRoof"), r);
                    if (Chance(0.5f)) { IntVec3 d = (a + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * 4f).ToIntVec3(); Put(p, F("WellDoll"), d.x, d.z); }
                    break;
                }
            // lonely farm wells out in the dark
            int farms = Mathf.Max(4, site.Width * site.Height / 3500);
            for (int s = 0; s < farms; s++)
                for (int t = 0; t < 20; t++)
                {
                    Vector3 a = PlaceSpot(p, 12, 20f);
                    if (!Room(a, 14f)) continue;
                    wells.Add(a); WishWell(p, a, 0.6f);
                    break;
                }
            // empty ropes hanging between, lanterns at night
            for (int k = 0; k < farms; k++)
            {
                Vector3 a = PlaceSpot(p, 10, 14f);
                if (Room(a, 5f)) Put(p, F("EmptyRope"), (int)a.x, (int)a.z);
            }
            p.Rim(4f);
            // (round 240) what else went down the wells besides the coins: keepsakes dropped leaning over to look, lying
            // out on the plain between the wells' rings, where the current carried them
            ThingDef keepsakes = F("DroppedKeepsakes");
            List<Vector3> lost = new List<Vector3>();
            int nlost = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < nlost * 8 && keepsakes != null && lost.Count < nlost; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 12f).ToIntVec3();
                bool ok = true;
                foreach (Vector3 w in wells) if ((w - p.V(c)).magnitude < 9f) { ok = false; break; }
                foreach (Vector3 o in lost) if ((o - p.V(c)).magnitude < 9f) ok = false;
                if (!ok || !G_Room(p, keepsakes, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, keepsakes, c.x, c.z);
                lost.Add(p.V(c));
            }
            // (round 270) and sometimes the well's works came down after the coins: the windlass, drum and crank and the
            // rope still wound on it, rolled out past the well's rings onto the plain where it came to rest
            ThingDef windlass = F("FallenWindlass");
            List<Vector3> fallen = new List<Vector3>();
            int nwind = Mathf.RoundToInt(p.Reach * 0.25f);
            List<Vector3> order = new List<Vector3>(wells);
            order.Shuffle();
            foreach (Vector3 w in order)
            {
                if (windlass == null || fallen.Count >= nwind) break;
                if (!Chance(0.6f)) continue;
                for (int t = 0; t < 10; t++)
                {
                    Vector3 v = w + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(7f, 14f);
                    IntVec3 c = v.ToIntVec3();
                    if (!p.In(c) || c.GetTerrain(p.map) == silt) continue;
                    bool ok = true;
                    foreach (Vector3 o in fallen) if ((o - v).magnitude < 10f) ok = false;
                    foreach (Vector3 o in lost) if ((o - v).magnitude < 4f) ok = false;
                    foreach (Vector3 o in wells) if ((o - w).magnitude > 0.5f && (o - v).magnitude < 6f) ok = false;
                    if (!ok || !G_Room(p, windlass, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, windlass, c.x, c.z);
                    fallen.Add(v);
                    break;
                }
            }
            // (round 293) and something living: hart's-tongue ferns, the wells' own weed, come up in clumps out on the
            // plain between the wells, each on its own patch of damp silt
            ThingDef fern = F("WellFern");
            List<Vector3> ferns = new List<Vector3>();
            int nfern = Mathf.RoundToInt(p.Reach * 0.4f);
            for (int t = 0; t < nfern * 20 && fern != null && ferns.Count < nfern; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 14f).ToIntVec3();
                if (!p.In(c)) continue;
                Vector3 v = p.V(c);
                bool ok = true;
                foreach (Vector3 o in ferns) if ((o - v).magnitude < 11f) { ok = false; break; }
                foreach (Vector3 o in wells) if ((o - v).magnitude < 10f) ok = false;
                if (!ok) continue;
                ferns.Add(v);
                // out on the dry coins a clump keeps its own damp: a seep of silt the size of a hearthrug under it
                if (c.GetTerrain(p.map) != silt)
                    p.Disc(v, Rand.Range(2.2f, 3.2f), delegate(IntVec3 d) { if (d.GetTerrain(p.map) == coins && Chance(0.85f)) p.Floor(d, silt); });
                int n = Rand.RangeInclusive(2, 4);
                for (int k = 0; k < n * 4 && n > 0; k++)
                {
                    IntVec3 q = (v + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 3f)).ToIntVec3();
                    if (!p.In(q) || q.GetTerrain(p.map) != silt) continue;
                    Vector3 qv = p.V(q);
                    bool qok = true;
                    foreach (Vector3 o in wells) if ((o - qv).magnitude < 6f) qok = false;
                    foreach (Vector3 o in lost) if ((o - qv).magnitude < 3f) qok = false;
                    foreach (Vector3 o in fallen) if ((o - qv).magnitude < 3f) qok = false;
                    if (!qok || !G_Room(p, fern, q, 1) || !G_Joined(p, q, 60)) continue;
                    Put(p, fern, q.x, q.z);
                    n--;
                }
            }
            // (round 357) the open plain between the wells was bare: hawthorns that grew by the wells above, hung with the
            // clouties, the rags people tie on for a wish, came down with the well-sides and stand out on the coins where
            // they came to rest; never in a well's rings, clear of the keepsakes, the windlasses and the ferns
            ThingDef thorn = F("ClootieThorn");
            for (int z = 12; thorn != null && z < p.H - 12; z += 12)
                for (int x = 12; x < p.W - 12; x += 12)
                {
                    if (!Chance(0.5f)) continue;
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Solid(c) || p.Middle(c)) continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    foreach (Vector3 o in wells) if ((o - v).magnitude < 9f) { ok = false; break; }
                    foreach (Vector3 o in lost) if ((o - v).magnitude < 4f) ok = false;
                    foreach (Vector3 o in fallen) if ((o - v).magnitude < 4f) ok = false;
                    foreach (Vector3 o in ferns) if ((o - v).magnitude < 5f) ok = false;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, thorn, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, thorn, c.x, c.z);
                }
            // (round 421) the open coin floor between the wells was still bare: the coins drifted into ripples by the current,
            // the new brass catching the light on every crest; and here and there a wish that wasn't a coin, a note folded
            // small and weighted with a pebble. Only on the coins, never by a well or the hole, nor beside anything standing
            ThingDef ripD = F("CoinRipple"), noteD = F("WishNotes");
            for (int sx = 7; ripD != null && noteD != null && sx < p.W - 7; sx += 6)
                for (int sz = 7; sz < p.H - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, 14f) || c.GetTerrain(p.map) != p.main || !Chance(0.38f)) continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    foreach (Vector3 o in wells) if ((o - v).magnitude < 10f) { ok = false; break; }
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    ThingDef what = Chance(0.65f) ? ripD : noteD;
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 518) the floor was still bare in the gaps, and on the damp silt: the older wishes, from before coins,
            // pins bent double and dropped down the well, scattered on the silt and the coins alike; rings thrown down after
            // a love gone wrong, lying among the coins; and patches of coins grown together under a crust of verdigris. Only
            // where little else lies near, never by a well or the hole, nor beside anything standing
            ThingDef pinD = F("BentPins"), ringD = F("LostRings"), verdD = F("VerdigrisBloom");
            for (int sx = 7; pinD != null && ringD != null && verdD != null && sx < p.W - 7; sx += 4)
                for (int sz = 7; sz < p.H - 7; sz += 4)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-1, 1), 0, sz + Rand.RangeInclusive(-1, 1));
                    if (!c.InBounds(p.map) || !p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, 14f) || c.InHorDistOf(p.mid, p.keep + 1.5f)) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    if (tf != p.main && tf != p.lo) continue;
                    if (!Chance(tf == p.lo ? 0.4f : 0.3f)) continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    foreach (Vector3 o in wells) if ((o - v).magnitude < 10f) { ok = false; break; }
                    int near = 0;
                    for (int dx = -4; dx <= 4 && ok && near < 2; dx++)
                        for (int dz = -4; dz <= 4 && near < 2; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (q.InBounds(p.map) && q.GetEdifice(p.map) != null) near++;
                        }
                    if (near >= 2) continue;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    ThingDef what;
                    if (tf == p.lo) what = pinD;
                    else { float r = Rand.Value; what = r < 0.15f ? ringD : r < 0.55f ? verdD : pinD; }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // One well's bottom: the bucket on its rope in the middle (on the coins, never on silt), the coins heaped round,
        // well-stones tumbled at the rim, and the coins rippled in broken rings round it. size scales the whole.
        static void WishWell(PitPlan p, Vector3 at, float size)
        {
            IntVec3 c0 = at.ToIntVec3();
            for (int k = 0; k < 2; k++)
            {
                float r = (5.5f + k * 3.5f) * (0.7f + 0.3f * size);
                int phase = Rand.Range(0, 3);
                p.Ring(at, r, 0, 0f, delegate(IntVec3 c) { if (((c.x + c.z + phase) / 3) % 2 == 0 && !p.Middle(c)) p.Floor(c, p.lo); });
            }
            p.Disc(at, 3.2f * Mathf.Max(0.8f, size), delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, p.main); });
            Put(p, F(PitWishes.Bucket), c0.x, c0.z);
            int heaps = Mathf.RoundToInt(3 + 3 * size);
            for (int k = 0; k < heaps; k++)
            {
                IntVec3 c = (at + Vector3Utility.FromAngleFlat(k * 360f / heaps + Rand.Range(-15f, 15f)) * Rand.Range(1.6f, 2.6f) * Mathf.Max(0.8f, size)).ToIntVec3();
                if (Chance(0.8f)) Put(p, F("CoinHeap"), c.x, c.z);
            }
            int stones = Mathf.RoundToInt(2 + 3 * size);
            for (int k = 0; k < stones; k++)
            {
                IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(3.4f, 4.6f) * Mathf.Max(0.8f, size)).ToIntVec3();
                Put(p, F("WellStones"), c.x, c.z);
            }
        }
    }
}
