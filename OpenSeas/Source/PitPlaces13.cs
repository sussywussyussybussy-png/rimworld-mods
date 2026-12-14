using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 12 of the perfect cesspit: the drowned hall, which was a field of statues in a grid.
// Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED HALL. "A hall of cut stone with no roof and no end, and statues standing in it in rows: of divers, in
        // old suits, all facing down." Facing down: into the hole. The hall is built round it like mourners round a grave:
        //  - the court of the hole, ringed by the stone divers, ring after ring of them, all turned to it, a colonnade
        //    behind each ring, the braziers between (cold by day, alight at night: PitNightShift);
        //  - four great avenues running out from the rings to no end, colonnaded, lined with stone divers in pairs and
        //    tablets of names, a brazier every so often;
        //  - in the quarters between the avenues, the cloister courts: a court of empty plinths waiting (a statue or two
        //    on them), a court of tablets in rows like a war cemetery, a court of a great brazier ring round one diver,
        //    and fallen courts, columns down, a stone helmet in the dust;
        //  - and the further out, the more of it has fallen, until the hall gives out into the dark.
        static void HallLayout(PitPlan p)
        {
            p.ownExtras = true;
            int mx = p.mid.x, mz = p.mid.z;
            CellRect site = p.Inset(5);
            Vector3 mid = p.MidV;
            float maxD = Mathf.Max(site.Width, site.Height) * 0.5f;
            ThingDef statue = F("Statue");
            // the floor: great cut flags, an inlaid band at every ring
            foreach (IntVec3 c in p.map.AllCells)
                p.Floor(c, ((c.x / 5) + (c.z / 5)) % 2 == 0 ? p.main : (p.hi ?? p.main));
            Func<IntVec3, float> D = delegate(IntVec3 c) { float dx = c.x + 0.5f - mid.x, dz = c.z + 0.5f - mid.z; return Mathf.Sqrt(dx * dx + dz * dz); };
            Func<IntVec3, bool> Fallen = delegate(IntVec3 c) { float f = D(c) / maxD; return Rand.Value < 0.05f + 0.45f * f * f; };
            Func<IntVec3, bool> InAvenue = delegate(IntVec3 c) { int dx = Mathf.Abs(c.x - mx), dz = Mathf.Abs(c.z - mz); return dx <= 4 || dz <= 4 || Mathf.Abs(dx - dz) <= 2; };

            // the rings round the hole
            int[] rings = { 13, 21, 29, 37 };
            foreach (int R in rings)
            {
                p.Ring(mid, R + 0.5f, 0, 0f, delegate(IntVec3 c) { if (!InAvenue(c)) p.Floor(c, p.lo); });
                int n = Mathf.RoundToInt(2f * Mathf.PI * R / 3f);
                for (int k = 0; k < n; k++)
                {
                    float a = k * 360f / n;
                    IntVec3 c = (mid + Vector3Utility.FromAngleFlat(a) * R).ToIntVec3();
                    if (!InAvenue(c)) Put(p, statue, c.x, c.z);
                }
                int m = Mathf.RoundToInt(2f * Mathf.PI * (R + 4) / 4f);
                for (int k = 0; k < m; k++)
                {
                    float a = (k + 0.5f) * 360f / m;
                    IntVec3 c = (mid + Vector3Utility.FromAngleFlat(a) * (R + 4)).ToIntVec3();
                    if (InAvenue(c)) continue;
                    if (Fallen(c)) { if (Rand.Chance(0.4f)) Put(p, F("FallenColumn"), c.x, c.z); continue; }
                    Post(p, c);
                }
            }
            for (int k = 0; k < 8; k++)
                foreach (int R in new[] { 17, 33 })
                {
                    IntVec3 c = (mid + Vector3Utility.FromAngleFlat(22.5f + k * 45f) * R).ToIntVec3();
                    Put(p, F("Brazier"), c.x, c.z);
                }

            // the four avenues, out to no end
            int a0 = rings[rings.Length - 1] + 7;
            foreach (IntVec3 dir in new[] { IntVec3.North, IntVec3.South, IntVec3.East, IntVec3.West })
            {
                IntVec3 side = new IntVec3(dir.z, 0, dir.x);
                for (int t = a0; t < maxD; t++)
                {
                    IntVec3 c0 = p.mid + dir * t;
                    if (!c0.InBounds(p.map)) break;
                    for (int s = -1; s <= 1; s++) p.Floor(c0 + side * s, p.lo);
                    if ((t - a0) % 4 == 0)
                        foreach (int s in new[] { -6, 6 }) { IntVec3 c = c0 + side * s; if (Fallen(c)) { if (Rand.Chance(0.4f)) Put(p, F("FallenColumn"), c.x, c.z); } else Post(p, c); }
                    if ((t - a0) % 4 == 2)
                        foreach (int s in new[] { -4, 4 })
                        {
                            IntVec3 c = c0 + side * s;
                            if ((t - a0) % 20 == 10) Put(p, F("NameTablet"), c.x, c.z);
                            else if (Fallen(c)) { if (Rand.Chance(0.3f)) Put(p, F("StatueHead"), c.x, c.z); }
                            else Put(p, statue, c.x, c.z);
                        }
                    if ((t - a0) % 16 == 8) foreach (int s in new[] { -2, 2 }) { IntVec3 c = c0 + side * s; Put(p, F("Brazier"), c.x, c.z); }
                }
            }

            // the cloister courts in the quarters
            const int CS = 26, Step = 32;
            for (int gx = -6; gx <= 6; gx++)
                for (int gz = -6; gz <= 6; gz++)
                {
                    int cx = mx + gx * Step + (gx > 0 ? -Step / 2 : Step / 2), cz = mz + gz * Step + (gz > 0 ? -Step / 2 : Step / 2);
                    if (gx == 0 || gz == 0) continue;
                    CellRect r = Span(cx - CS / 2, cz - CS / 2, cx + CS / 2, cz + CS / 2);
                    if (!site.Contains(new IntVec3(r.minX, 0, r.minZ)) || !site.Contains(new IntVec3(r.maxX, 0, r.maxZ))) continue;
                    bool clash = false;
                    foreach (IntVec3 c in r.EdgeCells) if (D(c) < a0 + 3 || Mathf.Abs(c.x - mx) <= 8 || Mathf.Abs(c.z - mz) <= 8) { clash = true; break; }
                    if (clash) continue;
                    HallCourt(p, r, (Mathf.Abs(gx * 7 + gz * 13) + Rand.Range(0, 2)) % 4, Fallen);
                }
            p.Rim(4f);

            // Round 452: the floor between. Round every brazier, what it drops: ash trodden about, charcoal, unburnt
            // ends. In the court of the hole and down the avenues, the wreaths laid for the drowned (most on the bands). And
            // everywhere else, the chips knocked off the stone divers and the columns, more of them the further out,
            // where more has fallen. After the rim, so the rim is as it was; never near the middle or crowding what is up
            ThingDef chipsD = F("MarbleChips"), wreathD = F("HallWreaths"), ashD = F("BrazierAsh"), brazier = F("Brazier");
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    bool byFire = false;
                    for (int dx = -4; dx <= 4 && !byFire; dx++)
                        for (int dz = -4; dz <= 4 && !byFire; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (q.InBounds(p.map) && q.GetEdifice(p.map) != null && q.GetEdifice(p.map).def == brazier) byFire = true;
                        }
                    float far = Mathf.Clamp01(D(c) / maxD);
                    ThingDef what = null;
                    if (byFire) { if (Chance(0.6f)) what = ashD; }
                    else if (D(c) < a0 + 4 || InAvenue(c)) { if (Chance(c.GetTerrain(p.map) == p.lo ? 0.5f : 0.22f)) what = wreathD; }
                    else if (Chance(0.1f + 0.35f * far * far)) what = chipsD;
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

            // (round 595) what the living leave. At the feet of the stone divers in the rings, on the side towards the
            // hole, votive lamps: a tin cup of oil with a wick, and coins round it. At the foot of the tablets of names, a
            // brass helmet set down on the flags by a family, a dried wreath through its window. At the mouth of each
            // avenue, a lectern with the book of names open on it, the last page not yet full. And out in a quarter, a
            // mason's bench where a stone diver is still being cut, roughed out to the knees, the chisels laid by.
            // Never near the middle, never crowding what is up, never closing a way
            {
                ThingDef lampD = F("VotiveLamps"), helmD = F("OfferedHelmet"), bookD = F("BookOfNames"), benchD = F("MasonsBench");
                ThingDef tablet = F("NameTablet");
                Func<IntVec3, ThingDef, int, bool> fits595 = delegate(IntVec3 c, ThingDef d, int m)
                {
                    return d != null && c.InBounds(p.map) && G_Open(p, c) && !p.Middle(c) && c.DistanceToEdge(p.map) >= 7 && !c.InHorDistOf(p.mid, p.keep + 4f) && c.GetEdifice(p.map) == null && G_Room(p, d, c, m) && G_Joined(p, c, 60);
                };
                // the votive lamps, a cell or two in from a stone diver of the rings
                foreach (int R in rings)
                {
                    int n = Mathf.RoundToInt(2f * Mathf.PI * R / 3f);
                    for (int k = 0; k < n; k++)
                    {
                        float a = k * 360f / n;
                        Vector3 dir = Vector3Utility.FromAngleFlat(a);
                        IntVec3 s = (mid + dir * R).ToIntVec3();
                        if (!s.InBounds(p.map) || s.GetEdifice(p.map) == null || s.GetEdifice(p.map).def != statue) continue;
                        if (!Chance(0.14f)) continue;
                        IntVec3 c = (mid + dir * (R - 1.6f)).ToIntVec3();
                        if (c == s || !fits595(c, lampD, 0)) continue;
                        Put(p, lampD, c.x, c.z);
                    }
                }
                // the helmets, in the cell before a tablet, a few tablets in every court of them and along the avenues
                if (tablet != null && helmD != null)
                {
                    List<IntVec3> tablets = new List<IntVec3>();
                    foreach (IntVec3 c in p.map.AllCells)
                    {
                        Building e = c.GetEdifice(p.map);
                        if (e != null && e.def == tablet) tablets.Add(c);
                    }
                    List<IntVec3> helms = new List<IntVec3>();
                    foreach (IntVec3 t in tablets)
                    {
                        if (!Chance(0.07f)) continue;
                        IntVec3 c = t + IntVec3.South;
                        bool alone = true;
                        foreach (IntVec3 o in helms) if (o.InHorDistOf(c, 9f)) { alone = false; break; }
                        if (!alone || !fits595(c, helmD, 0)) continue;
                        Put(p, helmD, c.x, c.z);
                        if (c.GetEdifice(p.map) != null) helms.Add(c);
                    }
                }
                // the books of names, at the mouth of each avenue, to one side of the way
                foreach (IntVec3 dir in new[] { IntVec3.North, IntVec3.South, IntVec3.East, IntVec3.West })
                {
                    if (bookD == null || !Chance(0.85f)) continue;
                    IntVec3 side = new IntVec3(dir.z, 0, dir.x);
                    for (int t = a0 + 1; t <= a0 + 3; t++)
                    {
                        IntVec3 c = p.mid + dir * t + side * (Rand.Bool ? 2 : -2);
                        if (!fits595(c, bookD, 1)) continue;
                        Put(p, bookD, c.x, c.z);
                        if (c.GetEdifice(p.map) != null) break;
                    }
                }
                // the mason's bench, out in a quarter between the rings and the courts, one or two
                int benches = Chance(0.4f) ? 2 : 1;
                IntVec3 firstBench = IntVec3.Invalid;
                for (int t = 0; t < 400 && benches > 0 && benchD != null; t++)
                {
                    IntVec3 c = new IntVec3(Rand.RangeInclusive(10, p.W - 10), 0, Rand.RangeInclusive(10, p.H - 10));
                    float dd = D(c);
                    if (dd < a0 + 2 || dd > a0 + 40 || InAvenue(c) || Mathf.Abs(c.x - mx) <= 8 || Mathf.Abs(c.z - mz) <= 8) continue;
                    if (firstBench.IsValid && firstBench.InHorDistOf(c, 40f)) continue;
                    if (!fits595(c, benchD, 2)) continue;
                    Put(p, benchD, c.x, c.z);
                    if (c.GetEdifice(p.map) != null) { firstBench = c; benches--; }
                }
            }
        }

        static void HallCourt(PitPlan p, CellRect r, int kind, Func<IntVec3, bool> Fallen)
        {
            ThingDef statue = F("Statue");
            IntVec3 cc = r.CenterCell;
            foreach (IntVec3 c in r.ContractedBy(1)) p.Floor(c, p.main);
            foreach (IntVec3 c in r.EdgeCells)
            {
                bool gate = Mathf.Abs(c.x - cc.x) <= 2 || Mathf.Abs(c.z - cc.z) <= 2;
                if (gate || ((c.x + c.z) % 3) != 0) continue;
                if (Fallen(c) || kind == 3 && Rand.Chance(0.5f)) { if (Rand.Chance(0.3f)) Put(p, F("FallenColumn"), c.x, c.z); continue; }
                Post(p, c);
            }
            CellRect inner = r.ContractedBy(4);
            if (kind == 0)                                    // empty plinths, waiting; a stone diver on one or two
            {
                for (int x = inner.minX; x <= inner.maxX; x += 4)
                    for (int z = inner.minZ; z <= inner.maxZ; z += 4) Put(p, Rand.Chance(0.25f) ? statue : F("EmptyPlinth"), x, z);
            }
            else if (kind == 1)                               // tablets of names in rows, like a war cemetery
            {
                for (int z = inner.minZ; z <= inner.maxZ; z += 3)
                    for (int x = inner.minX; x <= inner.maxX; x += 2) { if (Mathf.Abs(x - cc.x) > 1) Put(p, F("NameTablet"), x, z); }
            }
            else if (kind == 2)                               // a ring of braziers round one diver on four empty plinths
            {
                Put(p, statue, cc.x, cc.z);
                foreach (IntVec3 d in GenAdj.CardinalDirections) Put(p, F("EmptyPlinth"), cc.x + d.x * 3, cc.z + d.z * 3);
                for (int k = 0; k < 8; k++) { IntVec3 c = (cc.ToVector3Shifted() + Vector3Utility.FromAngleFlat(k * 45f) * 8f).ToIntVec3(); Put(p, F("Brazier"), c.x, c.z); }
                p.Ring(cc.ToVector3Shifted(), 5.5f, 0, 0f, delegate(IntVec3 c) { p.Floor(c, p.lo); });
            }
            else                                              // fallen: columns down, stone helmets in the dust, a statue still standing
            {
                for (int k = 0; k < 16; k++) { IntVec3 c = inner.RandomCell; Put(p, Rand.Chance(0.5f) ? F("FallenColumn") : F("StatueHead"), c.x, c.z); }
                for (int k = 0; k < 5; k++) { IntVec3 c = inner.RandomCell; Put(p, statue, c.x, c.z); }
                foreach (IntVec3 c in inner) if (Rand.Chance(0.2f)) p.Floor(c, p.lo);
            }
        }
    }
}
