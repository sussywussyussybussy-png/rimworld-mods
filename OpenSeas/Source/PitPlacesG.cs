using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Noise;

// THE NATURAL PLACES, first round (the reef to the pressing dark): each gets a shape and set pieces of its own, so a
// diver who reads the layer's name knows it at a glance. The layer's own random features (coral heads, kelp trunks, ice
// pillars and so on) still come after, from the slots these leave for them. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // ---------------------------------------------------------------- helpers (G_)
        static TerrainDef G_T(string n, TerrainDef or) { TerrainDef t = DefDatabase<TerrainDef>.GetNamedSilentFail(n); return t ?? or; }
        static float G_Dot(Vector3 a, Vector3 b) { return a.x * b.x + a.z * b.z; }

        // a rough round blob: a disc whose edge wanders in and out
        static void G_Blob(PitPlan p, Vector3 at, float r, float rough, Action<IntVec3> act)
        {
            float ph1 = Rand.Range(0f, 6.3f), ph2 = Rand.Range(0f, 6.3f);
            int k1 = Rand.RangeInclusive(2, 4), k2 = Rand.RangeInclusive(5, 8);
            p.Disc(at, r * (1f + rough), delegate(IntVec3 c)
            {
                Vector3 d = p.V(c) - at;
                float a = d.AngleFlat() * Mathf.Deg2Rad;
                float rr = r * (1f + rough * (0.6f * Mathf.Sin(a * k1 + ph1) + 0.4f * Mathf.Sin(a * k2 + ph2)));
                if (d.magnitude <= rr) act(c);
            });
        }

        // the place's floor with only a little of its other two: main, hi above hiAt, lo below loAt
        static void G_Quiet(PitPlan p, float freq, float hiAt, float loAt)
        {
            Perlin n = new Perlin(freq, 2.0, 0.5, 4, Rand.Int, QualityMode.Medium);
            foreach (IntVec3 c in p.map.AllCells)
            {
                float d = (float)n.GetValue(c.x, 0, c.z);
                p.Floor(c, d > hiAt ? p.hi : d < loAt ? p.lo : p.main);
            }
        }

        static bool G_Open(PitPlan p, IntVec3 c) { return c.InBounds(p.map) && p.In(c) && !p.Solid(c); }

        // (round 180) a rock can lean out from the wall at c and leave the way past it open: it has the wall on one side and
        // at least two open cells on the other, and every open cell round it is still joined to the others round it
        static bool G_Leans(PitPlan p, IntVec3 c)
        {
            bool ok = false;
            foreach (IntVec3 d in GenAdj.CardinalDirections)
                if (!G_Open(p, c + d) && G_Open(p, c - d) && G_Open(p, c - d - d)) ok = true;
            if (!ok) return false;
            // the open cells of the ring round c must form one run, or the rock would split them
            int runs = 0;
            IntVec3[] ring = { new IntVec3(1, 0, 0), new IntVec3(1, 0, 1), new IntVec3(0, 0, 1), new IntVec3(-1, 0, 1), new IntVec3(-1, 0, 0), new IntVec3(-1, 0, -1), new IntVec3(0, 0, -1), new IntVec3(1, 0, -1) };
            for (int i = 0; i < 8; i++)
            {
                bool here = G_Open(p, c + ring[i]) && (i % 2 == 0 || (G_Open(p, c + ring[i - 1]) && G_Open(p, c + ring[(i + 1) % 8])));
                int j = (i + 7) % 8;
                bool before = G_Open(p, c + ring[j]) && (j % 2 == 0 || (G_Open(p, c + ring[j - 1]) && G_Open(p, c + ring[(j + 1) % 8])));
                if (here && !before) runs++;
            }
            return runs == 1;
        }

        // c is open and joined (cardinally, through open cells) to at least n open cells: not a pocket cut off in the rock
        static bool G_Joined(PitPlan p, IntVec3 c, int n)
        {
            if (!G_Open(p, c)) return false;
            HashSet<IntVec3> seen = new HashSet<IntVec3> { c };
            Queue<IntVec3> q = new Queue<IntVec3>();
            q.Enqueue(c);
            while (q.Count > 0 && seen.Count < n)
            {
                IntVec3 a = q.Dequeue();
                foreach (IntVec3 d in GenAdj.CardinalDirections)
                {
                    IntVec3 b = a + d;
                    if (!seen.Contains(b) && G_Open(p, b)) { seen.Add(b); q.Enqueue(b); }
                }
            }
            return seen.Count >= n;
        }

        // pockets of open floor that nothing reaches from the middle and are small: filled with rock, so the generator's
        // joining-up doesn't cut a straight road to a hollow of three cells
        static void G_Tidy(PitPlan p, int small)
        {
            int w = p.W, h = p.H;
            int[] seen = new int[w * h];
            int region = 0;
            foreach (IntVec3 s in p.map.AllCells)
            {
                if (seen[s.z * w + s.x] != 0 || p.Solid(s)) continue;
                region++;
                List<IntVec3> cells = new List<IntVec3>();
                Queue<IntVec3> q = new Queue<IntVec3>();
                q.Enqueue(s); seen[s.z * w + s.x] = region;
                bool middle = false;
                while (q.Count > 0)
                {
                    IntVec3 c = q.Dequeue();
                    cells.Add(c);
                    if (c == p.mid) middle = true;
                    for (int k = 0; k < 4; k++)
                    {
                        IntVec3 n = c + GenAdj.CardinalDirections[k];
                        if (!n.InBounds(p.map) || seen[n.z * w + n.x] != 0 || p.Solid(n)) continue;
                        seen[n.z * w + n.x] = region;
                        q.Enqueue(n);
                    }
                }
                if (!middle && cells.Count < small)
                    foreach (IntVec3 c in cells) if (c.GetEdifice(p.map) == null) p.Rock(c);
            }
        }

        // a narrow winding tunnel carved through solid rock (the pressing dark)
        static void G_Tunnel(PitPlan p, Vector3 at, float heading, int steps, float wMin, float wMax, TerrainDef worn, List<Vector3> path)
        {
            for (int s = 0; s < steps; s++)
            {
                heading += Rand.Range(-18f, 18f);
                at += Vector3Utility.FromAngleFlat(heading) * 1.2f;
                if (at.x < 7 || at.z < 7 || at.x > p.W - 7 || at.z > p.H - 7) { heading += 180f; at += Vector3Utility.FromAngleFlat(heading) * 3f; }
                float w = Rand.Range(wMin, wMax);
                p.Disc(at, w / 2f, delegate(IntVec3 c) { if (p.In(c)) { p.Clear(c); p.Floor(c, p.main); } });
                if (worn != null && Chance(0.5f)) { IntVec3 c = at.ToIntVec3(); if (p.In(c)) p.Floor(c, worn); }
                if (Chance(0.018f)) p.Disc(at, Rand.Range(3f, 4.5f), delegate(IntVec3 c) { if (p.In(c)) { p.Clear(c); p.Floor(c, p.main); } });     // somewhere to stand up
                if (path != null) path.Add(at);
            }
        }

        static void G_End(PitPlan p, float rim)
        {
            Unshut(p);
            p.Rim(rim);
            G_Tidy(p, 80);
        }

        // (round 285) G_Tidy leaves a small shut pocket alone where a piece stands in it, and the piece is then shut in
        // with it; this fills such pockets too, taking away the pieces in them that may go (only the given ones: never a
        // piece something else depends on)
        static void G_TidyWith(PitPlan p, int small, List<ThingDef> may)
        {
            int w = p.W;
            bool[] seen = new bool[w * p.H];
            foreach (IntVec3 s in p.map.AllCells)
            {
                if (seen[s.z * w + s.x] || !s.Standable(p.map)) continue;
                List<IntVec3> cells = new List<IntVec3>();
                Queue<IntVec3> q = new Queue<IntVec3>();
                q.Enqueue(s); seen[s.z * w + s.x] = true;
                bool middle = false;
                while (q.Count > 0)
                {
                    IntVec3 c = q.Dequeue();
                    cells.Add(c);
                    if (c == p.mid) middle = true;
                    for (int k = 0; k < 4; k++)
                    {
                        IntVec3 n = c + GenAdj.CardinalDirections[k];
                        if (!n.InBounds(p.map) || seen[n.z * w + n.x] || !n.Standable(p.map)) continue;
                        seen[n.z * w + n.x] = true;
                        q.Enqueue(n);
                    }
                }
                if (middle || cells.Count >= small) continue;
                bool ok = true;
                foreach (IntVec3 c in cells) { Building b = c.GetEdifice(p.map); if (b != null && !may.Contains(b.def)) ok = false; }
                if (!ok) continue;
                foreach (IntVec3 c in cells)
                {
                    Building b = c.GetEdifice(p.map);
                    if (b != null) b.Destroy(DestroyMode.Vanish);
                    p.Rock(c);
                }
            }
        }

        // (round 268) would a solid thing at s cut its open neighbours off from each other, looking no further than 5 cells?
        // (round 484) G_Pinch looks at one slot at a time, but two stones a little apart can seal a nook between them that
        // neither seals alone. This takes every slot as if a stone stood on it, floods the open floor from the middle,
        // and frees any slot beside open floor the flood did not reach; again until none is left
        static void G_FreeSlots(PitPlan p)
        {
            IntVec3 from = IntVec3.Invalid;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(p.mid, 8f, true)) if (c.InBounds(p.map) && c.Standable(p.map)) { from = c; break; }
            if (!from.IsValid) return;
            for (int round = 0; round < 6; round++)
            {
                HashSet<IntVec3> slot = new HashSet<IntVec3>(p.slots);
                HashSet<IntVec3> seen = new HashSet<IntVec3>();
                Queue<IntVec3> q = new Queue<IntVec3>();
                if (slot.Contains(from)) return;
                seen.Add(from); q.Enqueue(from);
                while (q.Count > 0)
                {
                    IntVec3 c = q.Dequeue();
                    for (int i = 0; i < 4; i++)
                    {
                        IntVec3 n = c + GenAdj.CardinalDirections[i];
                        if (seen.Contains(n) || slot.Contains(n) || !n.InBounds(p.map) || !n.Standable(p.map)) continue;
                        seen.Add(n); q.Enqueue(n);
                    }
                }
                int freed = 0;
                for (int k = p.slots.Count - 1; k >= 0; k--)
                {
                    IntVec3 s = p.slots[k];
                    for (int i = 0; i < 4; i++)
                    {
                        IntVec3 n = s + GenAdj.CardinalDirections[i];
                        if (!n.InBounds(p.map) || slot.Contains(n) || seen.Contains(n) || !n.Standable(p.map)) continue;
                        p.slots.RemoveAt(k); freed++; break;
                    }
                }
                if (freed == 0) return;
            }
        }

        static bool G_Pinch(PitPlan p, IntVec3 s)
        {
            List<IntVec3> open = new List<IntVec3>();
            for (int i = 0; i < 4; i++) { IntVec3 n = s + GenAdj.CardinalDirections[i]; if (n.InBounds(p.map) && n.Standable(p.map)) open.Add(n); }
            if (open.Count < 2) return false;
            HashSet<IntVec3> seen = new HashSet<IntVec3>();
            Queue<IntVec3> q = new Queue<IntVec3>();
            seen.Add(open[0]); q.Enqueue(open[0]);
            while (q.Count > 0)
            {
                IntVec3 c = q.Dequeue();
                for (int i = 0; i < 4; i++)
                {
                    IntVec3 n = c + GenAdj.CardinalDirections[i];
                    if (n == s || seen.Contains(n) || Mathf.Abs(n.x - s.x) > 5 || Mathf.Abs(n.z - s.z) > 5) continue;
                    if (!n.InBounds(p.map) || !n.Standable(p.map)) continue;
                    seen.Add(n); q.Enqueue(n);
                }
            }
            foreach (IntVec3 n in open) if (!seen.Contains(n)) return true;
            return false;
        }

        // ---------------------------------------------------------------- the blazing reef
        // "Coral in every colour there is, heaped into towers and arches over pink sand." A lagoon of pink sand round the
        // hole with coral towers standing in it (heaps of rock, a halo of pale sand, coral heads all round their feet) and
        // free-standing arches; then the reef crest, a long wall of coral across the layer with channels through it; and
        // past the crest the fore-reef, spurs of coral running out with sand grooves between them, down to the drop-off
        // into the blue.
        static void ReefLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            TerrainDef deep = G_T("OS_PitAbyss", p.lo);
            float sea = Rand.Range(0, 4) * 90f + Rand.Range(-15f, 15f);
            Vector3 outward = Vector3Utility.FromAngleFlat(sea), along = Vector3Utility.FromAngleFlat(sea + 90f);
            float crest = p.Reach * 0.42f;
            Perlin wob = new Perlin(0.03, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            List<float> channels = new List<float>();
            for (float s = -p.Reach * 1.6f + Rand.Range(0f, 25f); s < p.Reach * 1.6f; s += Rand.Range(30f, 46f)) channels.Add(s);
            foreach (IntVec3 c in p.map.AllCells)
            {
                Vector3 v = p.V(c) - p.MidV;
                float u = G_Dot(v, outward) + (float)wob.GetValue(c.x, 0, c.z) * 9f, s = G_Dot(v, along);
                if (u > crest + 4f)
                {
                    float groove = Mathf.Repeat(s + Mathf.Sin(u * 0.15f) * 1.5f, 9f);
                    if (u > crest + 46f) p.Floor(c, deep);
                    else if (groove < 3.2f && u > crest + 6.5f && u < crest + 40f) p.Rock(c);                 // a spur
                    else p.Floor(c, groove < 4.6f || groove > 8.1f ? p.hi : p.main);
                    if (groove > 3.2f && groove < 3.9f && u > crest + 8f && u < crest + 40f && Chance(0.12f)) p.Slot(c);
                }
                else if (u > crest - 3f)
                {
                    bool channel = false;
                    for (int i = 0; i < channels.Count; i++) if (Mathf.Abs(s - channels[i]) < 3.5f) channel = true;
                    if (channel) p.Floor(c, p.hi); else p.Rock(c);
                }
                else if (u > crest - 6f && Chance(0.12f)) p.Slot(c);                                        // coral along the lagoon side
            }
            // the towers in the lagoon
            int made = 0;
            for (int t = 0; t < 120 && made < 24; t++)
            {
                Vector3 at = PlaceSpot(p, 12, 12f);
                if (G_Dot(at - p.MidV, outward) > crest - 14f) continue;
                made++;
                p.Disc(at, 7.5f, delegate(IntVec3 c) { if (!p.Solid(c) && !p.Middle(c) && Chance(0.7f)) p.Floor(c, p.hi); });
                int n = Rand.RangeInclusive(4, 8);
                for (int i = 0; i < n; i++)
                    G_Blob(p, at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 3.6f), Rand.Range(1.4f, 3f), 0.3f, delegate(IntVec3 c) { p.Rock(c); });
                p.Ring(at, 6f, 0, 0f, delegate(IntVec3 c) { if (Chance(0.5f)) p.Slot(c); });
            }
            // arches: a curve of coral standing on its own, to swim under
            for (int k = 0; k < 7; k++)
            {
                Vector3 at = PlaceSpot(p, 14, 18f);
                if (G_Dot(at - p.MidV, outward) > crest - 10f) continue;
                float r = Rand.Range(4f, 6.5f), a0 = Rand.Range(0f, 360f);
                for (float a = a0; a < a0 + 200f; a += 8f) p.Disc(at + Vector3Utility.FromAngleFlat(a) * r, 0.9f, delegate(IntVec3 c) { p.Rock(c); });
                p.Slot((at + Vector3Utility.FromAngleFlat(a0 + 100f) * (r - 2f)).ToIntVec3());
            }
            // (round 164) brain corals: great round boulders of it standing alone on the lagoon sand, each on a halo of
            // pale sand, a ring of coral heads round some of them
            ThingDef brain = F("BrainCoral");
            List<IntVec3> brains = new List<IntVec3>();
            for (int t = 0; t < 120 && brains.Count < 10 && brain != null; t++)
            {
                Vector3 at = PlaceSpot(p, 10, 9f);
                IntVec3 c = at.ToIntVec3();
                if (G_Dot(at - p.MidV, outward) > crest - 10f || !G_Room(p, brain, c, 2)) continue;
                bool near = false;
                foreach (IntVec3 o in brains) if (o.InHorDistOf(c, 14f)) near = true;
                if (near) continue;
                p.Disc(p.V(c) + new Vector3(0.5f, 0f, 0.5f), 3.4f, delegate(IntVec3 q) { if (!p.Solid(q) && !p.Middle(q)) p.Floor(q, p.hi); });
                PutBig(p, brain, c);
                brains.Add(c);
                if (Chance(0.5f)) p.Ring(p.V(c) + new Vector3(0.5f, 0f, 0.5f), 3.6f, 0, 0f, delegate(IntVec3 q) { if (Chance(0.3f)) p.Slot(q); });
            }
            // (round 164) a schooner the storm drove over the crest, lying in the lagoon against the reef's back: on its
            // side of the crest where it fits with room to walk round it, broadside or bows-on to the crest as the
            // crest lies; a little of what she carried spilt on the sand by the hole in her bilge
            ThingDef ship = F("ReefSchooner");
            for (int t = 0; t < 200 && ship != null; t++)
            {
                float s = Rand.Range(-p.Reach * 0.9f, p.Reach * 0.9f), u = crest - Rand.Range(7f, 16f);
                IntVec3 c = (p.MidV + outward * u + along * s).ToIntVec3();
                if (!G_Room(p, ship, c, 2)) continue;
                PutBig(p, ship, c);
                for (int k = 0; k < 3; k++) PitLoot.Items(p, k == 0 ? "Silver" : "Cloth", k == 0 ? 15 : 3, k == 0 ? 40 : 8, new IntVec3(c.x - 1 + k, 0, c.z - 2));
                break;
            }
            // (round 250) red coral, the jewellers' kind, growing in bushes out on the lagoon's sand between the towers;
            // never on the crest nor past it
            ThingDef red = F("RedCoral");
            List<Vector3> bushesR = new List<Vector3>();
            int nred = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < nred * 8 && red != null && bushesR.Count < nred; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 12f).ToIntVec3();
                if (G_Dot(p.V(c) - p.MidV, outward) > crest - 7f) continue;
                bool ok = true;
                foreach (Vector3 o in bushesR) if ((o - p.V(c)).magnitude < 9f) ok = false;
                if (!ok || !G_Room(p, red, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, red, c.x, c.z);
                bushesR.Add(p.V(c));
            }
            G_End(p, 4f);
            // (round 386) the lagoon's wide pink sand between the towers was bare: garden eels, a colony of them standing up
            // out of their burrows like a field of grass and all leaning one way into the current; only on open sand (most
            // of the cells round about the lagoon's sand, nothing standing in them), never on the crest nor past it, and
            // never where a coral head is still to come. Laid after the rim and the tidying: a colony laid before them in a
            // cell the rim then shut off kept that pocket from being filled (G_Tidy leaves a pocket with a piece in it)
            ThingDef eels = F("GardenEels");
            for (int z = 8; eels != null && z < p.H - 8; z += 7)
                for (int x = 8; x < p.W - 8; x += 7)
                {
                    if (!Chance(0.45f)) continue;
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) != p.main) continue;
                    if (G_Dot(p.V(c) - p.MidV, outward) > crest - 8f) continue;
                    bool ok = !p.slots.Contains(c);
                    int sand = 0;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) { ok = false; continue; }
                            if (q.GetTerrain(p.map) == p.main) sand++;
                        }
                    if (!ok || sand < 18 || !G_Room(p, eels, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, eels, c.x, c.z);
                }
            // (round 428) the lagoon's grey shingle, its white silt drifts and the grooves out past the crest were still bare:
            // on the shingle, coral rubble the storms threw back over the crest; on the silt and the sand the eels left, queen
            // conchs dragging their furrows; in the grooves, sea fans standing across the current. Never on the crest itself, nor out over the
            // deep, nor by the hole, nor beside anything standing
            ThingDef rubbleD = F("CoralRubble"), fanD = F("SeaFans"), conchD = F("ConchTrails");
            for (int sx = 7; rubbleD != null && fanD != null && conchD != null && sx < p.W - 7; sx += 6)
                for (int sz = 7; sz < p.H - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f) || p.slots.Contains(c)) continue;
                    float u = G_Dot(p.V(c) - p.MidV, outward) + (float)wob.GetValue(c.x, 0, c.z) * 9f;
                    TerrainDef tf = c.GetTerrain(p.map);
                    ThingDef what;
                    if (u > crest + 5f && u < crest + 42f && (tf == p.hi || tf == p.main)) { if (!Chance(0.45f)) continue; what = fanD; }
                    else if (u < crest - 6f && tf == p.lo) { if (!Chance(0.42f)) continue; what = rubbleD; }
                    else if (u < crest - 6f && (tf == p.hi || tf == p.main)) { if (!Chance(tf == p.hi ? 0.4f : 0.3f)) continue; what = conchD; }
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
            // (round 493) still 0.07 bare: the deep past the grooves, the ring of lagoon round the hole, and the gaps the
            // conchs and the rubble left in the lagoon. Out over the drop-off, black coral whips growing up out of the wall
            // as tall as a diver, curling at the tips; round the hole, giant clams sat in the sand with their mantles open,
            // blue and green; and in the lagoon's gaps, cushion stars, fat and orange, lying about on the sand. On a step-5
            // grid set between the last one's points, beside nothing standing
            ThingDef whipD = F("BlackCoralWhips"), clamD = F("GiantClams"), starD = F("CushionStars");
            for (int sx = 9; whipD != null && clamD != null && starD != null && sx < p.W - 7; sx += 5)
                for (int sz = 9; sz < p.H - 7; sz += 5)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-1, 1), 0, sz + Rand.RangeInclusive(-1, 1));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || p.slots.Contains(c)) continue;
                    float u = G_Dot(p.V(c) - p.MidV, outward) + (float)wob.GetValue(c.x, 0, c.z) * 9f;
                    TerrainDef tf = c.GetTerrain(p.map);
                    float dm = (p.V(c) - p.MidV).magnitude;
                    ThingDef what;
                    if (tf == deep && u < crest + 72f) { if (!Chance(0.32f)) continue; what = whipD; }
                    else if (dm > p.keep + 1.5f && dm < p.keep + 9f && u < crest - 6f) { if (!Chance(0.4f)) continue; what = clamD; }
                    else if (u < crest - 6f && (tf == p.hi || tf == p.main) && dm >= p.keep + 9f) { if (!Chance(0.14f)) continue; what = starD; }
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
        }

        // room for d at c (as PutBig places it) and m cells of open floor all round it, off the middle
        static bool G_Room(PitPlan p, ThingDef d, IntVec3 c, int m)
        {
            CellRect r = GenAdj.OccupiedRect(c, Rot4.North, d.size).ExpandedBy(m);
            for (int x = r.minX; x <= r.maxX; x++)
                for (int z = r.minZ; z <= r.maxZ; z++)
                {
                    IntVec3 q = new IntVec3(x, 0, z);
                    if (!q.InBounds(p.map) || !p.In(q) || p.Middle(q) || p.Solid(q)) return false;
                }
            return true;
        }

        // ---------------------------------------------------------------- the kelp cathedral
        // "Kelp as tall as towers, gold and brown, in aisles; the light comes down through it in long bars, like through
        // high windows." Laid out as a cathedral: a nave the length of the layer through the hole between two arcades of
        // kelp trunks, side aisles outside them, a transept across, an apse of kelp at the far end with a pool of light in
        // it; bars of light slanting across everything; outside, the wild kelp forest.
        static void KelpLayout(PitPlan p)
        {
            p.ownExtras = true;
            G_Quiet(p, 0.05f, 0.45f, -0.45f);
            ThingDef trunk = F("KelpTrunk");
            int cx = p.mid.x, tz = p.mid.z + 34, inner = 8, outer = 20;
            Vector3 apse = new Vector3(cx + 0.5f, 0f, p.H - 34.5f);
            float apseR = 17f;
            Func<IntVec3, bool> inside = delegate(IntVec3 c)
            {
                return (Mathf.Abs(c.x - cx) <= outer + 1 && c.z < apse.z) || Mathf.Abs(c.z - tz) <= 9 || (p.V(c) - apse).magnitude <= apseR + 1.5f;
            };
            // the worn way up the nave
            for (int z = 4; z < (int)apse.z; z++) for (int x = cx - 2; x <= cx + 2; x++) if (Chance(0.75f)) p.Floor(new IntVec3(x, 0, z), p.lo);
            // bars of light
            Vector3 bd = Vector3Utility.FromAngleFlat(Rand.Range(25f, 65f));
            foreach (IntVec3 c in p.map.AllCells)
            {
                float q = Mathf.Repeat(G_Dot(p.V(c), bd), 23f);
                if (q < 2.6f && (inside(c) ? true : Chance(0.45f))) p.Floor(c, p.hi);
            }
            // the arcades of the nave and the side aisles
            for (int z = 6; z < (int)apse.z - 4; z += 3)
                for (int s = -1; s <= 1; s += 2)
                {
                    if (Mathf.Abs(z - tz) > 9) Put(p, trunk, cx + s * inner, z);
                    if (Mathf.Abs(z - tz) > 9) Put(p, trunk, cx + s * outer, z);
                }
            // the transept's arcades, wall to wall
            for (int x = 6; x < p.W - 6; x += 3)
            {
                if (Mathf.Abs(x - cx) <= inner + 1) continue;
                Put(p, trunk, x, tz - 9); Put(p, trunk, x, tz + 9);
            }
            // the apse: a half ring of kelp, light pooled in it
            for (float a = -100f; a <= 100f; a += 12f)
            {
                IntVec3 c = (apse + Vector3Utility.FromAngleFlat(a) * apseR).ToIntVec3();
                Put(p, trunk, c.x, c.z);
            }
            p.Disc(apse, 5f, delegate(IntVec3 c) { p.Floor(c, p.hi); });
            // (round 166) heaps of wrack the current has piled against the outer arcades, in the side aisles
            ThingDef wrack = F("WrackHeap");
            for (int s = -1; s <= 1; s += 2)
                for (int z = 7; z < (int)apse.z - 5; z++)
                {
                    if (Mathf.Abs(z - tz) <= 11 || !Chance(0.07f)) continue;
                    int run = Rand.RangeInclusive(2, 4);
                    for (int k = 0; k < run; k++) Put(p, wrack, cx + s * (outer - 1), z + k);
                    if (Chance(0.4f)) Put(p, wrack, cx + s * (outer - 2), z + run / 2);
                    z += run + 3;
                }
            // (round 166) anchors dragged down into the wild kelp and fouled in it, each in a little clearing of torn bed
            // (laid before the wild kelp grows round them)
            ThingDef anchor = F("SnaggedAnchor");
            List<IntVec3> anchors = new List<IntVec3>();
            for (int t = 0; t < 120 && anchors.Count < 7 && anchor != null; t++)
            {
                IntVec3 c = PlaceSpot(p, 10, 24f).ToIntVec3();
                if (inside(c) || !G_Room(p, anchor, c, 1)) continue;
                bool near = false;
                foreach (IntVec3 o in anchors) if (o.InHorDistOf(c, 25f)) near = true;
                if (near) continue;
                p.Disc(p.V(c), 2.2f, delegate(IntVec3 q) { if (!p.Solid(q) && !p.Middle(q) && Chance(0.7f)) p.Floor(q, p.lo); });
                Put(p, anchor, c.x, c.z);
                anchors.Add(c);
            }
            // the wild kelp outside
            Perlin wild = new Perlin(0.06, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            for (int z = 5; z < p.H - 5; z += 3)
                for (int x = 5; x < p.W - 5; x += 3)
                {
                    IntVec3 c = new IntVec3(x + Rand.Range(-1, 2), 0, z + Rand.Range(-1, 2));
                    if (inside(c) || !p.In(c)) continue;
                    if (Chance((float)wild.GetValue(x, 0, z) > -0.3f ? 0.62f : 0.15f)) Put(p, trunk, c.x, c.z);
                    else if (Chance(0.35f)) p.Slot(c);
                    if (Chance(0.3f)) p.Floor(c, p.lo);        // fallen fronds
                }
            for (int k = 0; k < 14; k++)
            {
                Vector3 at = PlaceSpot(p, 10, 20f);
                if (!inside(at.ToIntVec3())) G_Blob(p, at, Rand.Range(1.4f, 2.6f), 0.3f, delegate(IntVec3 c)
                {
                    // (round 136) the boulder takes the trunk it lands on: a trunk left inside the rock was a pocket the
                    // joining-up had to cut its way to
                    Building e = c.GetEdifice(p.map);
                    if (e != null && e.def == trunk) e.Destroy(DestroyMode.Vanish);
                    p.Rock(c);
                });
            }
            // (round 543) the cathedral's own floor was the barest of it: fallen fronds laid down the nave and the aisles
            // like a runner, the urchins gathered at the crossing in rings like a rose window, holdfasts the current tore
            // up rolled along the transept's arms, and abalone lying open in the apse's pool of light. Only inside the
            // church; the wild kelp has enough
            ThingDef runD = F("FrondRunner"), roseD = F("UrchinRosette"), abD = F("AbaloneNacre"), holdD = F("HoldfastRolls");
            for (int z = 6; runD != null && roseD != null && abD != null && holdD != null && z < p.H - 6; z += 4)
                for (int x = 6; x < p.W - 6; x += 4)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f) || !inside(c)) continue;
                    ThingDef what;
                    int room;
                    bool transept = Mathf.Abs(c.z - tz) <= 8;
                    if ((p.V(c) - apse).magnitude <= apseR - 1f) { what = abD; room = 3; }
                    else if (transept && Mathf.Abs(c.x - cx) <= inner) { what = roseD; room = 3; }
                    else if (transept) { what = holdD; room = 3; }
                    else if (Mathf.Abs(c.x - cx) < inner) { what = runD; room = 3; }
                    else { what = runD; room = 4; }
                    if (H_Near(p, c, room) > 0 || !Chance(0.7f) || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 579) the kelp cutter that went down mowing: out in the wild kelp, one or two sunk kelp-harvesting
            // barges, and behind each the swath it was mowing when it sank, a lane of stubble cut straight through the wild
            // kelp, with the bales it had cut and dropped lying along both sides of it
            ThingDef hullD = F("KelpCutterHull"), baleD = F("KelpBale"), bellsD = F("BullKelpBells");
            int wrecks = Rand.RangeInclusive(1, 2);
            List<IntVec3> hulls = new List<IntVec3>();
            for (int t = 0; t < 240 && hullD != null && baleD != null && hulls.Count < wrecks; t++)
            {
                IntVec3 c = PlaceSpot(p, 22, 30f).ToIntVec3();
                if (inside(c) || c.DistanceToEdge(p.map) < 20) continue;
                bool near = false;
                foreach (IntVec3 o in hulls) if (o.InHorDistOf(c, 50f)) near = true;
                foreach (IntVec3 o in anchors) if (o.InHorDistOf(c, 8f)) near = true;
                if (near) continue;
                Vector3 dir = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f));
                float len = Rand.Range(26f, 40f);
                Vector3 from = p.V(c);
                bool ok = true;
                for (float d = -3f; d <= len && ok; d += 1f)          // the swath and the hull's own cells: all wild kelp
                    for (int w = -3; w <= 3 && ok; w++)
                    {
                        IntVec3 q = (from - dir * d + new Vector3(-dir.z, 0f, dir.x) * w).ToIntVec3();
                        if (!q.InBounds(p.map) || q.DistanceToEdge(p.map) < 6 || inside(q) || q.InHorDistOf(p.mid, p.keep + 6f)) ok = false;
                    }
                if (!ok) continue;
                Vector3 side = new Vector3(-dir.z, 0f, dir.x);
                for (float d = 2f; d <= len; d += 0.5f)                // cut it: trunks and boulders gone, stubble left
                    for (float w = -2.5f; w <= 2.5f; w += 0.5f)
                    {
                        IntVec3 q = (from - dir * d + side * w).ToIntVec3();
                        p.Clear(q);
                        if (Mathf.Abs(w) < 2.2f || Chance(0.5f)) p.Floor(q, p.lo);
                    }
                foreach (IntVec3 q in GenAdj.OccupiedRect(c, Rot4.North, hullD.size).ExpandedBy(1)) { p.Clear(q); p.Floor(q, p.lo); }
                Put(p, hullD, c.x, c.z);
                hulls.Add(c);
                for (float d = 5f; d <= len - 2f; d += Rand.Range(4.5f, 7.5f))     // the bales, dropped to either side
                {
                    float w = Rand.Bool ? 2f : -2f;
                    IntVec3 q = (from - dir * d + side * w).ToIntVec3();
                    if (Free(p, q)) Put(p, baleD, q.x, q.z);
                }
            }
            // (round 579) and at the two ends of the transept, where the light comes in sideways, bull kelp grown in at the
            // doors with its floats hanging in bunches, like bells
            for (int s = -1; s <= 1 && bellsD != null; s += 2)
            {
                int n = Rand.RangeInclusive(3, 5);
                for (int t = 0; t < 40 && n > 0; t++)
                {
                    int x = s < 0 ? Rand.RangeInclusive(8, 14) : p.W - 1 - Rand.RangeInclusive(8, 14);
                    IntVec3 c = new IntVec3(x, 0, tz + Rand.RangeInclusive(-6, 6));
                    if (H_Near(p, c, 2) > 0 || !G_Room(p, bellsD, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, bellsD, c.x, c.z); n--;
                }
            }
            // (round 603) the wild kelp outside the church was nothing but trunks, three thousand of them and not a thing
            // between: now, in clearings the otters keep open, their anvil stones, each ringed with the shells they have
            // cracked on it; on the fallen fronds among the trunks, the tangled yellow egg strings of the sea hares; and
            // where the light bars come through the canopy into the wild kelp, the sunflecks, dappled pools of light
            // swaying on the bed. Never inside the church, never by the hole, never beside a trunk or anything standing
            ThingDef otterD = F("OtterAnvils"), hareD = F("SeaHareEggs"), fleckD = F("Sunflecks");
            if (otterD != null && hareD != null && fleckD != null)
            {
                List<IntVec3> otters = new List<IntVec3>();
                for (int t = 0; t < 300 && otters.Count < 9; t++)
                {
                    IntVec3 c = PlaceSpot(p, 12, 26f).ToIntVec3();
                    if (!c.InBounds(p.map) || inside(c) || c.DistanceToEdge(p.map) < 10) continue;
                    bool near = false;
                    foreach (IntVec3 o in otters) if (o.InHorDistOf(c, 18f)) near = true;
                    foreach (IntVec3 o in anchors) if (o.InHorDistOf(c, 8f)) near = true;
                    foreach (IntVec3 o in hulls) if (o.InHorDistOf(c, 10f)) near = true;
                    if (near) continue;
                    foreach (IntVec3 q in CellRect.CenteredOn(c, 2))           // the otters' clearing
                    {
                        if (!q.InBounds(p.map)) continue;
                        Building e = q.GetEdifice(p.map);
                        if (e != null && e.def == trunk) e.Destroy(DestroyMode.Vanish);
                    }
                    if (!G_Room(p, otterD, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, otterD, c.x, c.z);
                    otters.Add(c);
                }
                for (int z = 6; z < p.H - 6; z += 4)
                    for (int x = 6; x < p.W - 6; x += 4)
                    {
                        IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                        if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                        if (inside(c) || c.InHorDistOf(p.mid, p.keep + 4f) || H_Near(p, c, 1) > 0) continue;
                        TerrainDef tf = c.GetTerrain(p.map);
                        ThingDef what;
                        if (tf == p.hi) { if (!Chance(0.4f)) continue; what = fleckD; }
                        else if (tf == p.lo) { if (!Chance(0.3f)) continue; what = hareD; }
                        else continue;
                        bool otterNear = false;
                        foreach (IntVec3 o in otters) if (o.InHorDistOf(c, 4f)) otterNear = true;
                        if (otterNear || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                        Put(p, what, c.x, c.z);
                    }
            }
            G_End(p, 3f);
        }

        // ---------------------------------------------------------------- the ice grotto
        // "A roof of ice over everything, pillars of it down to the floor, and the light coming through blue." One great
        // grotto hollowed out of the ice round the hole, side grottoes opening off it through short passages, pillars of
        // ice standing all through them, icicles hanging to the floor along the walls, frozen pools and here and there a
        // frozen waterfall down a wall.
        static void IceLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            foreach (IntVec3 c in p.map.AllCells) p.Rock(c);
            Perlin n = new Perlin(0.06, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            float rx = p.Reach * Rand.Range(0.6f, 0.72f), rz = p.Reach * Rand.Range(0.52f, 0.64f);
            Action<IntVec3> hollow = delegate(IntVec3 c) { if (p.In(c)) p.Clear(c); };
            foreach (IntVec3 c in p.map.AllCells)
            {
                float dx = (c.x - p.mid.x) / rx, dz = (c.z - p.mid.z) / rz;
                if (Mathf.Sqrt(dx * dx + dz * dz) + (float)n.GetValue(c.x, 0, c.z) * 0.18f < 1f) hollow(c);
            }
            List<Vector3> rooms = new List<Vector3>();
            int sides = Rand.RangeInclusive(6, 8);
            for (int k = 0; k < sides; k++)
            {
                float a = k * 360f / sides + Rand.Range(-15f, 15f);
                Vector3 d = Vector3Utility.FromAngleFlat(a);
                float edge = 1f / Mathf.Sqrt((d.x / rx) * (d.x / rx) + (d.z / rz) * (d.z / rz));
                float r = Rand.Range(9f, 14f);
                float dist = Mathf.Min(edge + r + Rand.Range(4f, 10f), p.Reach - r + 2f);
                Vector3 at = p.MidV + d * dist;
                G_Blob(p, at, r, 0.3f, hollow);
                p.Line(p.MidV + d * (edge * 0.5f), at, Rand.Range(4f, 6f), hollow);     // (round 243) from well inside: the noise can pull the grotto's wall in past edge - 6
                rooms.Add(at);
                if (Chance(0.45f))     // a little grotto further in
                {
                    Vector3 d2 = Vector3Utility.FromAngleFlat(a + Rand.Range(-70f, 70f));
                    Vector3 at2 = at + d2 * (r + Rand.Range(6f, 10f));
                    if (p.In(at2.ToIntVec3()) && at2.ToIntVec3().DistanceToEdge(p.map) > 12)
                    {
                        G_Blob(p, at2, Rand.Range(5f, 8f), 0.3f, hollow);
                        p.Line(at, at2, 3.5f, hollow);
                        rooms.Add(at2);
                    }
                }
            }
            // pillars of ice from roof to floor
            for (int z = 8; z < p.H - 8; z += 9)
                for (int x = 8; x < p.W - 8; x += 9)
                {
                    IntVec3 c = new IntVec3(x + Rand.Range(-3, 4), 0, z + Rand.Range(-3, 4));
                    if (!G_Open(p, c) || c.InHorDistOf(p.mid, 13f) || Near(p, c, 4) || !Chance(0.7f)) continue;      // out on the open floor, never choking a passage
                    float r = Rand.Range(0.8f, 2f);
                    // (round 243) the icicles round it two cells off the pillar, and only where no stone stands within two
                    // cells (the ring is laid before the pillar is), so they cannot pen a cell against it or a wall, nor
                    // stand across a passage
                    p.Ring(p.V(c), r + 2.8f, 0, 0f, delegate(IntVec3 q) { if (Chance(0.25f) && !Near(p, q, 2)) p.Slot(q); });
                    p.Disc(p.V(c), r, delegate(IntVec3 q) { p.Rock(q); });
                }
            // frozen pools
            for (int k = 0; k < 10; k++)
            {
                Vector3 at = rooms.Count > 0 && Chance(0.6f) ? rooms[Rand.Range(0, rooms.Count)] : p.MidV + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(16f, rx);
                G_Blob(p, at, Rand.Range(2.5f, 5.5f), 0.3f, delegate(IntVec3 c) { if (!p.Solid(c) && !p.Middle(c)) p.Floor(c, p.hi); });
            }
            // icicles along the walls, and frozen waterfalls
            List<IntVec3> wallFoot = new List<IntVec3>();
            foreach (IntVec3 c in p.map.AllCells)
            {
                if (!G_Open(p, c) || p.Middle(c) || !Near(p, c, 1)) continue;
                wallFoot.Add(c);
                if (!Chance(0.05f)) continue;
                // (round 243) not in a neck: an icicle only where under half the cells round it are stone, so a chain of
                // them cannot close a narrow way into a side grotto
                int stone = 0;
                for (int dz = -3; dz <= 3; dz++) for (int dx = -3; dx <= 3; dx++) { IntVec3 o = c + new IntVec3(dx, 0, dz); if (!o.InBounds(p.map) || p.Solid(o)) stone++; }
                if (stone < 25) p.Rock(c);
            }
            for (int k = 0; k < 4 && wallFoot.Count > 0; k++)
            {
                IntVec3 c = wallFoot[Rand.Range(0, wallFoot.Count)];
                if (!G_Open(p, c)) continue;
                p.Disc(p.V(c), 4.5f, delegate(IntVec3 q) { if (!p.Solid(q) && !p.Middle(q)) p.Floor(q, Chance(0.3f) ? p.lo : p.hi); });
            }
            // (round 167) the last camp of an expedition that wintered here, in one of the side grottoes: the tent on a
            // patch of trodden snow, the sledge drawn up beside it, its traces towards the way out
            ThingDef tent = F("FrozenTent"), sledge = F("ManhaulSledge");
            List<Vector3> order = new List<Vector3>(rooms);
            for (int i = order.Count - 1; i > 0; i--) { int j = Rand.Range(0, i + 1); Vector3 tmp = order[i]; order[i] = order[j]; order[j] = tmp; }
            bool camped = false;
            Vector3 campRoom = new Vector3(-999f, 0f, -999f);
            foreach (Vector3 room in order)
            {
                if (camped || tent == null) break;
                for (int t = 0; t < 30 && !camped; t++)
                {
                    IntVec3 c = (room + new Vector3(Rand.Range(-4f, 4f), 0f, Rand.Range(-4f, 4f))).ToIntVec3();
                    if (!G_Room(p, tent, c, 2)) continue;
                    IntVec3 sc = IntVec3.Invalid;
                    for (int k = 0; k < 8 && !sc.IsValid; k++)
                    {
                        IntVec3 o = new IntVec3(c.x + (k % 2 == 0 ? 4 : -4), 0, c.z + (k / 2) - 2);
                        if (G_Room(p, sledge, o, 1)) sc = o;
                    }
                    if (!sc.IsValid) continue;
                    p.Disc(p.V(c) + new Vector3(0.5f, 0f, 0.5f), 5f, delegate(IntVec3 q) { if (!p.Solid(q) && !p.Middle(q)) p.Floor(q, p.hi); });
                    PutBig(p, tent, c);
                    PutBig(p, sledge, sc);
                    camped = true;
                    campRoom = room;
                }
            }
            G_End(p, 4f);

            // (round 462) the grotto's floor was bare between the pillars. On the salt flats the brinicles laid down, the
            // web where one touched: a lump of brine-ice with its frozen fingers run out over the floor, and a starfish or
            // an urchin caught in one; on the shingle, icicles come down off the roof and broken; out on the old blue ice,
            // a fish frozen in a clear lens of it. Never near the middle or crowding what is up
            ThingDef webD = F("BrinicleWebs"), fallD = F("FallenIcicles"), fishD = F("FrozenFish");
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    string tn = c.GetTerrain(p.map).defName;
                    ThingDef what = null;
                    if (tn == "OS_PitSaltFlat") { if (Chance(0.45f)) what = webD; }
                    else if (tn == "OS_PitShingle") { if (Chance(0.4f)) what = fallD; }
                    else
                    {
                        bool salt = false;                                                     // the web runs off the salt on to the ice
                        for (int dx = -2; dx <= 2 && !salt; dx++)
                            for (int dz = -2; dz <= 2 && !salt; dz++)
                            {
                                IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                                if (q.InBounds(p.map) && q.GetTerrain(p.map).defName == "OS_PitSaltFlat") salt = true;
                            }
                        if (salt) { if (Chance(0.45f)) what = webD; }
                        else if (Chance(0.22f)) what = fishD;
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

            // (round 570) what the expedition left on its way in, and the light. In two other side grottoes, a depot: a
            // cairn of cut ice blocks with a flag on a pole and the tins stacked in its lee, laid down for the way out
            // and never come back for. Along the walls, ice axes driven into the ice where they climbed, a coil of rope
            // still on one. Out on the floor of the great grotto, shafts of blue light come down through the thin places
            // in the roof and lie on the ice in pools (moonlight at night, PitNightShift.cs). And on the bare blue ice,
            // frost flowers. Never near the middle, never against each other, never closing a way
            ThingDef depotD = F("ExpeditionDepot"), axeD = F("IceAxe"), shaftD = F("IceLightShaft"), frostD = F("IceFrostFlowers");
            Func<IntVec3, int, bool> clear = delegate(IntVec3 c, int m)
            {
                for (int dx = -m; dx <= m; dx++)
                    for (int dz = -m; dz <= m; dz++)
                    {
                        IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                        if (!q.InBounds(p.map)) return false;
                        if (!p.Solid(q) && q.GetEdifice(p.map) != null) return false;      // a thing already up; the rock itself is no bar
                    }
                return true;
            };
            int depots = 0;
            foreach (Vector3 room in order)
            {
                if (depotD == null || depots >= 2) break;
                if ((room - campRoom).magnitude < 14f) continue;
                for (int t = 0; t < 30; t++)
                {
                    IntVec3 c = (room + new Vector3(Rand.Range(-3f, 3f), 0f, Rand.Range(-3f, 3f))).ToIntVec3();
                    if (c.DistanceToEdge(p.map) < 8 || !G_Room(p, depotD, c, 1) || !clear(c, 2) || !G_Joined(p, c, 80)) continue;
                    Put(p, depotD, c.x, c.z);
                    depots++;
                    break;
                }
            }
            int axes = 0, wantAxes = Rand.RangeInclusive(3, 5);
            List<IntVec3> axeAt = new List<IntVec3>();
            for (int t = 0; t < 400 && axeD != null && axes < wantAxes && wallFoot.Count > 0; t++)
            {
                IntVec3 c = wallFoot[Rand.Range(0, wallFoot.Count)];
                if (!G_Open(p, c) || p.Middle(c) || c.DistanceToEdge(p.map) < 7 || !Near(p, c, 1) || !clear(c, 1)) continue;
                bool far = true;
                foreach (IntVec3 o in axeAt) if (o.InHorDistOf(c, 16f)) { far = false; break; }
                if (!far || !G_Room(p, axeD, c, 0)) continue;
                Put(p, axeD, c.x, c.z);
                axeAt.Add(c);
                axes++;
            }
            int shafts = 0, wantShafts = Rand.RangeInclusive(4, 6);
            List<IntVec3> shaftAt = new List<IntVec3>();
            for (int t = 0; t < 300 && shaftD != null && shafts < wantShafts; t++)
            {
                IntVec3 c = (p.MidV + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(p.keep + 8f, rx * 0.9f)).ToIntVec3();
                if (!G_Open(p, c) || p.Middle(c) || Near(p, c, 2) || !clear(c, 1)) continue;
                bool far = true;
                foreach (IntVec3 o in shaftAt) if (o.InHorDistOf(c, 11f)) { far = false; break; }
                if (!far || !G_Room(p, shaftD, c, 0)) continue;
                Put(p, shaftD, c.x, c.z);
                shaftAt.Add(c);
                shafts++;
            }
            for (int z = 11; z < p.H - 8 && frostD != null; z += 6)
                for (int x = 11; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!G_Open(p, c) || p.Middle(c) || c.DistanceToEdge(p.map) < 7 || c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    if (c.GetTerrain(p.map).defName != "OS_PitIceFloor" || !Chance(0.1f) || !clear(c, 1) || !G_Room(p, frostD, c, 0)) continue;
                    Put(p, frostD, c.x, c.z);
                }
        }

        // ---------------------------------------------------------------- the glass forest
        // "Spires of pale stone stand up out of the floor like a wood of glass trees ... The light comes down in pieces."
        // A wood: glass spires thick in groves and thin in clearings, paths worn through it out from the hole, a cold
        // stream winding across, a ring of tall spires round a clearing of light, spires fallen and lying broken, and
        // flecks of light all over the floor.
        static void GlassLayout(PitPlan p)
        {
            p.ownExtras = true;
            G_Quiet(p, 0.05f, 0.5f, -0.5f);
            HashSet<IntVec3> open = new HashSet<IntVec3>();
            Action<IntVec3> keep = delegate(IntVec3 c) { open.Add(c); };
            p.Disc(p.MidV, 16f, keep);
            List<Vector3> trail = new List<Vector3>();      // (round 572) every few steps of the paths, for the cutters' cairns
            // paths
            for (int i = 0; i < 5; i++)
            {
                Vector3 at = p.MidV; float h = i * 72f + Rand.Range(-20f, 20f);
                for (int s = 0; s < p.Reach * 1.3f; s++)
                {
                    h += Rand.Range(-12f, 12f);
                    at += Vector3Utility.FromAngleFlat(h);
                    if (!p.In(at.ToIntVec3())) break;
                    if (s % 11 == 6) trail.Add(at);
                    p.Disc(at, 1.6f, delegate(IntVec3 c) { open.Add(c); if (Chance(0.5f)) p.Floor(c, p.lo); });
                }
            }
            // the stream
            {
                TerrainDef cold = G_T("OS_PitDarkSilt", p.lo);
                bool acrossX = Chance(0.5f);
                Vector3 at = acrossX ? new Vector3(2f, 0f, p.mid.z + Rand.Range(-60f, 60f)) : new Vector3(p.mid.x + Rand.Range(-60f, 60f), 0f, 2f);
                float h = acrossX ? 90f : 0f, h0 = h;
                for (int s = 0; s < 600; s++)
                {
                    h = Mathf.Clamp(h + Rand.Range(-9f, 9f), h0 - 55f, h0 + 55f);
                    at += Vector3Utility.FromAngleFlat(h) * 0.9f;
                    if (at.x < 0 || at.z < 0 || at.x > p.W || at.z > p.H) break;
                    p.Disc(at, Rand.Range(1.3f, 2.2f), delegate(IntVec3 c) { open.Add(c); if (!p.Middle(c)) p.Floor(c, cold); });
                }
            }
            // the ring of tall spires round a clearing
            Vector3 ring = PlaceSpot(p, 30, 38f);
            p.Disc(ring, 13f, keep);
            p.Disc(ring, 4.5f, delegate(IntVec3 c) { p.Floor(c, p.hi); });
            // the wood
            Perlin dens = new Perlin(0.025, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            for (int z = 5; z < p.H - 5; z += 5)
                for (int x = 5; x < p.W - 5; x += 5)
                {
                    Vector3 c = new Vector3(x + Rand.Range(-2f, 2f), 0f, z + Rand.Range(-2f, 2f));
                    float v = (float)dens.GetValue(x, 0, z);
                    if (!Chance(v > 0.15f ? 0.95f : v > -0.2f ? 0.5f : 0.08f)) continue;
                    float r = Chance(0.06f) ? Rand.Range(1.5f, 2.2f) : Rand.Range(0.5f, 1.3f);
                    bool clear = true;
                    p.Disc(c, r + 1f, delegate(IntVec3 q) { if (open.Contains(q)) clear = false; });
                    if (clear) p.Disc(c, r, delegate(IntVec3 q) { p.Spire(q); });
                }
            for (int k = 0; k < 20; k++) if (k % 10 != 0) p.Disc(ring + Vector3Utility.FromAngleFlat(k * 18f) * 10.5f, Rand.Range(0.9f, 1.4f), delegate(IntVec3 q) { p.Spire(q); });
            // fallen spires
            for (int k = 0; k < 12; k++)
            {
                Vector3 a = PlaceSpot(p, 10, 22f), d = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f));
                float len = Rand.Range(6f, 13f);
                for (float u = 0f; u < len; u += 1f) { IntVec3 c = (a + d * u).ToIntVec3(); if (!open.Contains(c) && Chance(0.8f)) p.Spire(c); }
            }
            // (round 169) the glass-cutters' clearing: a patch of the wood away from the spire ring where they sawed the spires
            // off a foot above the floor and left the stumps standing, glass dust over the floor, and the rack of panes they
            // cut in the middle of it, waiting to be carried out
            ThingDef stump = F("SpireStump"), rack = F("PaneRack");
            for (int t = 0; t < 60 && rack != null; t++)
            {
                Vector3 at = PlaceSpot(p, 18, 30f);
                if ((at - ring).magnitude < 24f) continue;
                List<IntVec3> cut = new List<IntVec3>();
                p.Disc(at, 7.5f, delegate(IntVec3 q)
                {
                    if (!p.In(q) || p.Middle(q)) return;
                    Building e = q.GetEdifice(p.map);
                    if (e != null && p.spire != null && e.def == p.spire) cut.Add(q);
                });
                if (cut.Count < 6) continue;
                foreach (IntVec3 q in cut) p.Clear(q);
                p.Disc(at, 7.5f, delegate(IntVec3 q) { if (!p.Solid(q) && !p.Middle(q) && Chance(0.45f)) p.Floor(q, p.hi); });
                IntVec3 c = at.ToIntVec3();
                if (G_Room(p, rack, c, 1)) PutBig(p, rack, c);
                foreach (IntVec3 q in cut) if (!q.InHorDistOf(c, 2.5f) && Chance(0.6f)) Put(p, stump, q.x, q.z);
                break;
            }
            // light in pieces
            for (int k = 0; k < 90; k++) Pad(p, PlaceSpot(p, 6, 10f), Rand.Range(0.8f, 1.9f), p.hi);
            G_End(p, 3f);

            // (round 460) the floor between. Along the cold stream, the glass the water has rolled smooth and frosted; under the
            // spires, what they shed like a wood sheds leaves; out in the clearings, new spires coming up out of the sand, finger
            // tall. Never near the middle or crowding what is up
            ThingDef litterD = F("GlassLitter"), peblD = F("StreamGlass"), shootD = F("SpireShoots");
            TerrainDef stream = G_T("OS_PitDarkSilt", p.lo);
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    bool wet = false; int spires = 0;
                    for (int dx = -3; dx <= 3; dx++)
                        for (int dz = -3; dz <= 3; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map)) continue;
                            if (Mathf.Abs(dx) <= 2 && Mathf.Abs(dz) <= 2 && q.GetTerrain(p.map) == stream) wet = true;
                            Building e = q.GetEdifice(p.map);
                            if (e != null && p.spire != null && e.def == p.spire) spires++;
                        }
                    ThingDef what = null;
                    if (wet) { if (Chance(0.45f)) what = peblD; }
                    else if (spires >= 3) { if (Chance(0.35f)) what = litterD; }
                    else if (spires == 0) { if (Chance(0.3f)) what = shootD; }
                    else if (Chance(0.15f)) what = litterD;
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

            // (round 572) in the middle of the ring of tall spires, the stump of the oldest spire in the wood, the one the
            // ring grew up round: as wide as a well, hollow, rings in its glass like a tree's. Along the paths out from the
            // hole, the glass-cutters' cairns of offcuts every so often, to find the way back by. And in the clearings,
            // where the light comes down in pieces, the pieces lying on the floor; at night, glow-worms let down their
            // beaded threads from the spires there instead (PitNightShift.cs)
            ThingDef oldD = F("OldestSpire"), cairnD = F("CuttersCairn"), splD = F("LightSplinters");
            Func<IntVec3, int, bool> free = delegate(IntVec3 c, int m)
            {
                for (int dx = -m; dx <= m; dx++)
                    for (int dz = -m; dz <= m; dz++)
                    {
                        IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                        if (!q.InBounds(p.map)) return false;
                        if (!p.Solid(q) && q.GetEdifice(p.map) != null) return false;      // a thing already up; spires and rock are no bar
                    }
                return true;
            };
            {
                IntVec3 rc = ring.ToIntVec3();
                if (oldD != null && p.In(rc) && !p.Middle(rc) && G_Room(p, oldD, rc, 1) && free(rc, 1) && G_Joined(p, rc, 60)) Put(p, oldD, rc.x, rc.z);
            }
            List<IntVec3> cairns = new List<IntVec3>();
            foreach (Vector3 t in trail)
            {
                if (cairnD == null || !Chance(0.4f)) continue;
                IntVec3 c0 = t.ToIntVec3();
                if (c0.InHorDistOf(p.mid, p.keep + 10f)) continue;
                for (int k = 0; k < 8; k++)
                {
                    IntVec3 c = c0 + GenAdj.AdjacentCells[k];
                    if (!G_Open(p, c) || p.Middle(c) || c.DistanceToEdge(p.map) < 7 || !free(c, 1) || !G_Room(p, cairnD, c, 0)) continue;
                    bool far = true;
                    foreach (IntVec3 o in cairns) if (o.InHorDistOf(c, 13f)) { far = false; break; }
                    if (!far) break;
                    Put(p, cairnD, c.x, c.z);
                    cairns.Add(c);
                    break;
                }
            }
            List<IntVec3> spl = new List<IntVec3>();
            int wantSpl = Rand.RangeInclusive(6, 9);
            for (int t = 0; t < 400 && splD != null && spl.Count < wantSpl; t++)
            {
                IntVec3 c = PlaceSpot(p, 12, 16f).ToIntVec3();
                if (!G_Open(p, c) || p.Middle(c) || c.InHorDistOf(p.mid, p.keep + 8f) || !free(c, 1) || !G_Room(p, splD, c, 0)) continue;
                int spires = 0;
                for (int dx = -3; dx <= 3; dx++)
                    for (int dz = -3; dz <= 3; dz++)
                    {
                        IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                        if (!q.InBounds(p.map)) continue;
                        Building e = q.GetEdifice(p.map);
                        if (e != null && p.spire != null && e.def == p.spire) spires++;
                    }
                if (spires > 3) continue;      // a clearing, or near enough
                bool far = true;
                foreach (IntVec3 o in spl) if (o.InHorDistOf(c, 12f)) { far = false; break; }
                if (!far) continue;
                Put(p, splD, c.x, c.z);
                spl.Add(c);
            }

            // (round 593) on the cold stream's banks, frost ferns: fronds of ice-glass grown over the stones where the water is
            // coldest. At the wood's edge along the paths, the cutters' chime spires: offcuts strung on threads from a spire's
            // branches, that ring when the water moves. Deep in the wood, where the glass stag rubs the velvet off its antlers,
            // spires scored white and the flakes at their foot. And on the paths back to the hole, the panes the cutters
            // dropped carrying them out, smashed in a fan
            ThingDef fernD = F("FrostFerns"), chimeD = F("ChimeSpire"), rubD = F("StagRubbing"), paneD = F("DroppedPane");
            List<IntVec3> laid593 = new List<IntVec3>();
            Func<IntVec3, float, bool> apart = delegate(IntVec3 c, float r)
            {
                foreach (IntVec3 o in laid593) if (o.InHorDistOf(c, r)) return false;
                return true;
            };
            Func<IntVec3, int, int> spiresBy = delegate(IntVec3 c, int r)
            {
                int n = 0;
                for (int dx = -r; dx <= r; dx++)
                    for (int dz = -r; dz <= r; dz++)
                    {
                        IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                        if (!q.InBounds(p.map)) continue;
                        Building e = q.GetEdifice(p.map);
                        if (e != null && p.spire != null && e.def == p.spire) n++;
                    }
                return n;
            };
            Func<IntVec3, ThingDef, bool> fits = delegate(IntVec3 c, ThingDef d)
            {
                return d != null && G_Open(p, c) && !p.Middle(c) && c.DistanceToEdge(p.map) >= 7 && !c.InHorDistOf(p.mid, p.keep + 6f) && free(c, 1) && G_Room(p, d, c, 0) && G_Joined(p, c, 60);
            };
            {
                List<IntVec3> banks = new List<IntVec3>();
                for (int z = 8; z < p.H - 8; z += 2)
                    for (int x = 8; x < p.W - 8; x += 2)
                    {
                        IntVec3 c = new IntVec3(x, 0, z);
                        if (p.In(c) && c.GetTerrain(p.map) == stream) banks.Add(c);
                    }
                banks.Shuffle();
                int ferns = Rand.RangeInclusive(5, 8);
                foreach (IntVec3 c in banks)
                {
                    if (ferns <= 0) break;
                    if (!fits(c, fernD) || !apart(c, 9f)) continue;
                    Put(p, fernD, c.x, c.z); laid593.Add(c); ferns--;
                }
            }
            {
                List<Vector3> ways = new List<Vector3>(trail);
                ways.Shuffle();
                int chimes = Rand.RangeInclusive(3, 5);
                foreach (Vector3 t in ways)
                {
                    if (chimes <= 0 || chimeD == null) break;
                    IntVec3 c0 = t.ToIntVec3();
                    foreach (IntVec3 c in GenRadial.RadialCellsAround(c0, 3.2f, false))
                    {
                        if (!fits(c, chimeD) || spiresBy(c, 1) < 1 || !apart(c, 14f)) continue;
                        Put(p, chimeD, c.x, c.z); laid593.Add(c); chimes--; break;
                    }
                }
            }
            {
                int rubs = Rand.RangeInclusive(2, 4);
                for (int t = 0; t < 500 && rubD != null && rubs > 0; t++)
                {
                    IntVec3 c = PlaceSpot(p, 10, 34f).ToIntVec3();
                    if (!fits(c, rubD) || spiresBy(c, 2) < 4 || !apart(c, 16f)) continue;
                    Put(p, rubD, c.x, c.z); laid593.Add(c); rubs--;
                }
            }
            {
                List<Vector3> ways = new List<Vector3>(trail);
                ways.Shuffle();
                int panes = Rand.RangeInclusive(2, 3);
                foreach (Vector3 t in ways)
                {
                    if (panes <= 0 || paneD == null) break;
                    IntVec3 c0 = t.ToIntVec3();
                    if (c0.InHorDistOf(p.mid, p.keep + 8f) || !c0.InHorDistOf(p.mid, p.keep + 44f)) continue;
                    foreach (IntVec3 c in GenRadial.RadialCellsAround(c0, 1.5f, true))
                    {
                        if (!fits(c, paneD) || !apart(c, 12f)) continue;
                        Put(p, paneD, c.x, c.z); laid593.Add(c); panes--; break;
                    }
                }
            }
        }

        // ---------------------------------------------------------------- the whale fall
        // "The bones of a whale bigger than any ship lie across the floor in an arch, and everything down here has come to
        // eat it." The skeleton (Skeleton: spine, ribs arching off both sides, the skull), lying in a hollow it has
        // pressed into the silt; round it a halo of bone sand with grey mats where the bone-eaters work; trails worn in
        // from every side by the things that come to feed, and their leavings, heaps of cracked shell, at the ends.
        static void WhaleFallLayout(PitPlan p)
        {
            p.ownExtras = true;
            Skeleton(p, false);
            G_Quiet(p, 0.05f, 0.55f, -0.5f);
            TerrainDef shingle = G_T("OS_PitShingle", p.lo);
            ThingDef rib = F("Rib");
            List<Thing> ribs = rib == null ? new List<Thing>() : new List<Thing>(p.map.listerThings.ThingsOfDef(rib));
            Vector3 centre = p.MidV;
            if (ribs.Count > 0)
            {
                Vector3 sum = new Vector3();
                foreach (Thing t in ribs) sum += p.V(t.Position);
                centre = sum / ribs.Count;
            }
            foreach (Thing t in ribs)
            {
                if (Chance(0.5f)) p.Disc(p.V(t.Position), Rand.Range(2f, 3.5f), delegate(IntVec3 c) { if (!p.Solid(c) && !p.Middle(c)) p.Floor(c, p.hi); });
                if (Chance(0.2f)) p.Disc(p.V(t.Position), Rand.Range(1f, 2f), delegate(IntVec3 c) { if (!p.Solid(c) && !p.Middle(c)) p.Floor(c, p.lo); });
            }
            // the trails in, and what was left at their ends
            ThingDef heap = F("ShellHeap");
            for (int k = 0; k < 9; k++)
            {
                float a = k * 40f + Rand.Range(-12f, 12f);
                Vector3 at = centre + Vector3Utility.FromAngleFlat(a) * Rand.Range(40f, 70f);
                Vector3 h = at;
                for (int s = 0; s < 60; s++)
                {
                    Vector3 to = centre - h;
                    if (to.magnitude < 26f) break;
                    h += (to.normalized + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * 0.6f).normalized;
                    Strip(p, h, h, 1.5f, shingle);
                }
                for (int i = 0; i < Rand.RangeInclusive(2, 5); i++)
                {
                    IntVec3 c = (h + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0.5f, 2.5f)).ToIntVec3();
                    Put(p, heap, c.x, c.z);
                }
            }
            // (round 170) what the whale left besides its bones: the harpoons that were in it, fallen out beside the ribs as
            // it rotted, and a lump or two of ambergris where its belly was, in the middle of the rib cage. Each only on a
            // cell with open floor all round it, so nothing narrows a way between the ribs.
            ThingDef harpoon = F("SpentHarpoon"), amber = F("Ambergris");
            int harpoons = 0, lumps = 0;
            List<IntVec3> lumpAt = new List<IntVec3>();
            for (int t = 0; t < 200 && ribs.Count > 0 && harpoons < 3; t++)
            {
                Thing r = ribs[Rand.Range(0, ribs.Count)];
                Vector3 off = p.V(r.Position) - centre;
                IntVec3 c = (p.V(r.Position) + off.normalized * Rand.Range(2f, 4f)).ToIntVec3();
                if (harpoon == null || !G_Room(p, harpoon, c, 1)) continue;
                Put(p, harpoon, c.x, c.z);
                harpoons++;
            }
            for (int t = 0; t < 200 && lumps < 2 && amber != null; t++)
            {
                IntVec3 c = (centre + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(2f, 12f)).ToIntVec3();
                if (!G_Room(p, amber, c, 1)) continue;
                p.Disc(p.V(c), 1.6f, delegate(IntVec3 q) { if (!p.Solid(q) && !p.Middle(q)) p.Floor(q, p.lo); });
                Put(p, amber, c.x, c.z);
                lumpAt.Add(c);
                lumps++;
            }
            // (round 209) the ambergris diggers' lamps: one of the whale's own vertebrae hollowed into a bowl of its oil, set
            // down a few steps from each lump they are digging round, and one more out under the ribs. Lit at night.
            ThingDef lamp = F("VertebraLamp");
            int lamps = 0;
            foreach (IntVec3 at in lumpAt)
                for (int t = 0; t < 40 && lamp != null; t++)
                {
                    IntVec3 c = (p.V(at) + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(2.5f, 4.5f)).ToIntVec3();
                    if (!G_Room(p, lamp, c, 1)) continue;
                    Put(p, lamp, c.x, c.z);
                    lamps++;
                    break;
                }
            for (int t = 0; t < 200 && ribs.Count > 0 && lamp != null && lamps < lumpAt.Count + 1; t++)
            {
                Thing r = ribs[Rand.Range(0, ribs.Count)];
                Vector3 off = centre - p.V(r.Position);
                if (off.magnitude < 6f) continue;
                IntVec3 c = (p.V(r.Position) + off.normalized * Rand.Range(2.5f, 4f)).ToIntVec3();
                if (!G_Room(p, lamp, c, 1)) continue;
                Put(p, lamp, c.x, c.z);
                lamps++;
            }
            // (round 238) bones the scavengers dragged off the skeleton and left out on the open floor, a jaw here, a flipper
            // there, the worms already furring them red; never among the ribs, sometimes two or three dropped together
            ThingDef strewn = F("StrewnBones");
            List<Vector3> bonesAt = new List<Vector3>();
            int nbones = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < nbones * 8 && strewn != null && bonesAt.Count < nbones; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 12f).ToIntVec3();
                bool ok = true;
                foreach (Vector3 o in bonesAt) if ((o - p.V(c)).magnitude < 9f) ok = false;
                if (ok) foreach (Thing r in ribs) if ((p.V(r.Position) - p.V(c)).magnitude < 7f) { ok = false; break; }
                if (!ok || !G_Room(p, strewn, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, strewn, c.x, c.z);
                bonesAt.Add(p.V(c));
                if (!Chance(0.4f)) continue;
                for (int k = 0, more = Rand.RangeInclusive(1, 2); k < 12 && more > 0; k++)
                {
                    IntVec3 d = (p.V(c) + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(2f, 3.5f)).ToIntVec3();
                    if (!G_Room(p, strewn, d, 1) || !G_Joined(p, d, 60)) continue;
                    Put(p, strewn, d.x, d.z);
                    more--;
                }
            }
            // (round 272) the oil still coming out of the bones, years on, soaking through the silt and welling up a little
            // way off them in a sheen with a ring of white mat round it, where the worms and the clams that live on it
            // crowd: a halo of seeps round the skeleton, not among the ribs and not far out
            ThingDef seep = F("BoneOilSeep");
            List<Vector3> seeps = new List<Vector3>();
            int nseep = Mathf.RoundToInt(p.Reach * 0.22f);
            for (int t = 0; t < nseep * 20 && seep != null && ribs.Count > 0 && seeps.Count < nseep; t++)
            {
                Thing r0 = ribs[Rand.Range(0, ribs.Count)];
                Vector3 v = p.V(r0.Position) + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(8f, 22f);
                IntVec3 c = v.ToIntVec3();
                if (!p.In(c) || p.Middle(c)) continue;
                float near = 1e9f;
                foreach (Thing r in ribs) { float m = (p.V(r.Position) - v).magnitude; if (m < near) near = m; }
                if (near < 7f) continue;
                bool ok = true;
                foreach (Vector3 o in seeps) if ((o - v).magnitude < 8f) ok = false;
                foreach (Vector3 o in bonesAt) if ((o - v).magnitude < 4f) ok = false;
                if (!ok || !G_Room(p, seep, c, 1) || !G_Joined(p, c, 60)) continue;
                p.Disc(v, 1.6f, delegate(IntVec3 q) { if (!p.Solid(q) && !p.Middle(q) && Chance(0.7f)) p.Floor(q, p.hi); });
                Put(p, seep, c.x, c.z);
                seeps.Add(v);
            }
            G_End(p, 4f);
            Unshut(p);                                                                          // a last look for a pocket the rim closed
            for (int i = p.slots.Count - 1; i >= 0; i--) if (G_Pinch(p, p.slots[i])) p.slots.RemoveAt(i);
            // (round 312) the baleen: when the jaw rotted the plates fell out, and the scavengers and the slow currents carried
            // them off across the silt, a rack or a few loose plates dropped together here and there; never among the ribs,
            // clear of the seeps and the strewn bones
            ThingDef baleen = F("Baleen");
            List<Vector3> drops = new List<Vector3>();
            int ndrop = Mathf.RoundToInt(p.Reach * 0.22f);
            for (int t = 0; t < ndrop * 12 && baleen != null && drops.Count < ndrop; t++)
            {
                Vector3 g = PlaceSpot(p, 10, 14f);
                IntVec3 gc = g.ToIntVec3();
                if (!p.In(gc)) continue;
                bool ok = true;
                foreach (Vector3 o in drops) if ((o - g).magnitude < 12f) ok = false;
                foreach (Vector3 o in seeps) if ((o - g).magnitude < 6f) ok = false;
                foreach (Vector3 o in bonesAt) if ((o - g).magnitude < 6f) ok = false;
                if (ok) foreach (Thing r in ribs) if ((p.V(r.Position) - g).magnitude < 9f) { ok = false; break; }
                if (!ok) continue;
                int wantB = Rand.RangeInclusive(2, 3), gotB = 0;
                for (int u = 0; u < 16 && gotB < wantB; u++)
                {
                    IntVec3 c = (g + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (gotB == 0 ? 0f : Rand.Range(1.5f, 3.2f))).ToIntVec3();
                    if (!p.In(c) || !G_Room(p, baleen, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, baleen, c.x, c.z); gotB++;
                }
                if (gotB > 0) drops.Add(g);
            }
            // (round 366) the silt round the skeleton was bare: where the rot has soured it black, the bacterial mats that
            // live on what comes up through it, white and yellow with an orange rim; thick in the halo round the bones,
            // thinning further out; never among the ribs, clear of the seeps, the bones and the baleen
            ThingDef mat = F("BacterialMat");
            List<Vector3> mats = new List<Vector3>();
            for (int z = 8; mat != null && z < p.H - 8; z += 10)
                for (int x = 8; x < p.W - 8; x += 10)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c)) continue;
                    Vector3 v = p.V(c);
                    float nearR = 1e9f;
                    foreach (Thing r in ribs) { float m = (p.V(r.Position) - v).magnitude; if (m < nearR) nearR = m; }
                    if (ribs.Count > 0 && nearR < 5f) continue;
                    if (!Chance(ribs.Count == 0 ? 0.4f : nearR < 30f ? 0.8f : nearR < 60f ? 0.5f : 0.3f)) continue;
                    bool ok = true;
                    foreach (Vector3 o in mats) if ((o - v).magnitude < 6f) { ok = false; break; }
                    foreach (Vector3 o in seeps) if ((o - v).magnitude < 4f) ok = false;
                    foreach (Vector3 o in bonesAt) if ((o - v).magnitude < 3f) ok = false;
                    foreach (Vector3 o in drops) if ((o - v).magnitude < 5f) ok = false;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, mat, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, mat, c.x, c.z);
                    mats.Add(v);
                }
            // (round 453) the silt between: round the skeleton, the teeth the sleeper sharks shed in the whale as they fed;
            // on and beside the trails the feeders wore in, the slime the hagfish leave; and out on the far silt, the drift of what
            // falls from above. Never among the ribs (5), near the middle, or crowding what is down
            ThingDef teethD = F("SharkTeeth"), slimeD = F("HagfishSlime"), snowD = F("MarineSnow");
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    Vector3 v = p.V(c);
                    float nearR = 1e9f;
                    foreach (Thing r in ribs) { float m = (p.V(r.Position) - v).magnitude; if (m < nearR) nearR = m; }
                    if (ribs.Count > 0 && nearR < 5f) continue;
                    ThingDef what = null;
                    bool trail = false;
                    for (int dx = -2; dx <= 2 && !trail; dx++)
                        for (int dz = -2; dz <= 2 && !trail; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (q.InBounds(p.map) && q.GetTerrain(p.map) == shingle) trail = true;
                        }
                    if (trail) { if (Chance(0.45f)) what = slimeD; }
                    else if (nearR < 26f) { if (Chance(0.3f)) what = teethD; }
                    else if (Chance(0.2f)) what = snowD;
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
            // (round 501) the far silt was the barest of it: out where the feeders carried what they tore off, rags of blubber
            // dropped and left, white and ragged and crawling with the little amphipods (30 to 50 out from the ribs); and
            // further, the shallow pits the scavengers dug where a scrap fell in and was buried (beyond 50). On a step-5 grid,
            // never beside a thing down, never near the middle
            ThingDef blubberD = F("BlubberScraps"), pitD = F("FeedingPits");
            for (int z = 9; ribs.Count > 0 && z < p.H - 9; z += 5)
                for (int x = 9; x < p.W - 9; x += 5)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 1.5f)) continue;
                    Vector3 v = p.V(c);
                    float nearR = 1e9f;
                    foreach (Thing r in ribs) { float m = (p.V(r.Position) - v).magnitude; if (m < nearR) nearR = m; }
                    ThingDef what = null;
                    if (nearR >= 30f && nearR < 50f) { if (Chance(0.3f)) what = blubberD; }
                    else if (nearR >= 50f && Chance(0.25f)) what = pitD;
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

        // ---------------------------------------------------------------- the brinicle field
        // "Icicles of brine hang down and freeze whatever they touch, standing in a white salt flat. It creaks." A white
        // salt flat, wide open, with shelves of ice lying over it here and there: long low grottoes, roofed, propped on
        // pillars, open at both ends, which the brinicles hang from (the generator hangs them only under a roof). Out on
        // the flat: stars of ice where a brinicle touched down, pools of brine ringed with ice, long pressure cracks.
        static void BrinicleLayout(PitPlan p)
        {
            p.ownExtras = true;
            G_Quiet(p, 0.05f, 0.4f, -0.6f);
            TerrainDef brine = G_T("OS_PitBrine", p.lo);
            // pressure cracks
            for (int k = 0; k < 16; k++)
            {
                Vector3 a = PlaceSpot(p, 6, 10f); float h = Rand.Range(0f, 360f);
                for (int s = 0; s < 5; s++) { Vector3 b = a + Vector3Utility.FromAngleFlat(h) * Rand.Range(5f, 10f); Strip(p, a, b, 1f, p.lo); a = b; h += Rand.Range(-40f, 40f); }
            }
            // the ice shelves
            int shelves = 0;
            List<Vector3> shelfEnds = new List<Vector3>(); List<int> shelfOf = new List<int>();
            for (int t = 0; t < 80 && shelves < 14; t++)
            {
                Vector3 c = new Vector3(Rand.Range(22f, p.W - 22f), 0f, Rand.Range(22f, p.H - 22f));
                if ((c - p.MidV).magnitude < 26f) continue;
                float ang = Rand.Range(0f, 180f), len = Rand.Range(16f, 26f), hw = Rand.Range(3.5f, 4.5f);
                Vector3 d = Vector3Utility.FromAngleFlat(ang), side = Vector3Utility.FromAngleFlat(ang + 90f);
                bool clash = false;
                p.Disc(c, len / 2f + 4f, delegate(IntVec3 q) { if (p.Solid(q) || q.GetTerrain(p.map) == brine) clash = true; });
                if (clash) continue;
                shelves++;
                shelfEnds.Add(c + d * (len / 2f + 3f)); shelfOf.Add(shelves);
                shelfEnds.Add(c - d * (len / 2f + 3f)); shelfOf.Add(shelves);
                p.Disc(c, len / 2f + 3f, delegate(IntVec3 q)
                {
                    Vector3 v = p.V(q) - c;
                    float u = Mathf.Abs(G_Dot(v, d)), w = Mathf.Abs(G_Dot(v, side));
                    if (u > len / 2f + 1.5f || w > hw + 1.5f || !p.In(q) || p.Middle(q)) return;
                    p.map.roofGrid.SetRoof(q, RoofDefOf.RoofRockThin);
                    if (w > hw) p.Rock(q);
                    else p.Floor(q, p.hi);
                });
                for (float u = -len / 2f + 3f; u < len / 2f - 2f; u += 5f) p.Disc(c + d * u, 0.7f, delegate(IntVec3 q) { p.Rock(q); });
                // the open ends
                foreach (float e in new[] { -1f, 1f })
                    p.Line(c + d * (len / 2f * e) - side * (hw - 0.5f), c + d * (len / 2f * e) + side * (hw - 0.5f), 3f, delegate(IntVec3 q) { if (Mathf.Abs(G_Dot(p.V(q) - c, side)) < hw - 0.5f) p.Clear(q); });
            }
            // where brinicles touched down: stars of ice
            // (round 171) and at the middle of each star, what the ice found as it spread, frozen in a round of it
            ThingDef caught = F("FrozenCatch"), crystals = F("BrineCrystals"), hole = F("IceFishingHole");
            for (int k = 0; k < 14; k++)
            {
                Vector3 at = PlaceSpot(p, 8, 14f);
                for (int i = 0; i < 6; i++) Strip(p, at, at + Vector3Utility.FromAngleFlat(i * 60f + Rand.Range(-15f, 15f)) * Rand.Range(2.5f, 5f), 1f, p.hi);
                IntVec3 mc = at.ToIntVec3();
                if (Chance(0.75f)) Put(p, caught, mc.x, mc.z);
            }
            // brine pools ringed with ice
            for (int k = 0; k < 6; k++)
            {
                Vector3 at = PlaceSpot(p, 14, 20f);
                float r = Rand.Range(3f, 6f);
                G_Blob(p, at, r + 1.5f, 0.2f, delegate(IntVec3 c) { if (!p.Solid(c) && !p.Middle(c)) p.Floor(c, p.hi); });
                G_Blob(p, at, r, 0.25f, delegate(IntVec3 c) { if (!p.Solid(c) && !p.Middle(c)) p.Floor(c, brine); });
                // (round 171) salt crystals grown on the rim where the brine creeps over
                int grown = Rand.RangeInclusive(3, 6);
                for (int i = 0; i < 20 && grown > 0; i++)
                {
                    IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (r + Rand.Range(0.6f, 1.8f))).ToIntVec3();
                    if (c.GetTerrain(p.map) == brine || !Free(p, c)) continue;
                    Put(p, crystals, c.x, c.z);
                    grown--;
                }
                // (round 210) at most pools, someone's ice fishing hole chopped in the rim, lantern-lit at night
                bool fished = hole != null && Chance(0.7f);
                for (int i = 0; i < 30 && fished; i++)
                {
                    IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (r + Rand.Range(0.8f, 1.6f))).ToIntVec3();
                    if (c.GetTerrain(p.map) == brine || !G_Room(p, hole, c, 1)) continue;
                    Put(p, hole, c.x, c.z);
                    fished = false;
                }
            }
            G_End(p, 4f);
            // (round 328) beds of frost flowers out on the open flat and the new ice, where the cold off the brinicles meets
            // it: a few tufts to a bed; never under the shelves' roofs, on the brine or close round the pools and stars
            ThingDef frost = F("FrostFlorets");
            List<Vector3> fbeds = new List<Vector3>();
            int nfb = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < nfb * 25 && frost != null && fbeds.Count < nfb; t++)
            {
                Vector3 at = PlaceSpot(p, 8, 12f);
                IntVec3 c0 = at.ToIntVec3();
                if (!p.In(c0) || c0.GetTerrain(p.map) == brine || c0.GetTerrain(p.map) == p.lo || p.map.roofGrid.Roofed(c0)) continue;
                bool ok = true;
                foreach (Vector3 o in fbeds) if ((o - at).magnitude < 10f) ok = false;
                if (!ok) continue;
                int wantFf = Rand.RangeInclusive(2, 5), gotFf = 0;
                for (int u = 0; u < 30 && gotFf < wantFf; u++)
                {
                    IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 3.5f)).ToIntVec3();
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || p.map.roofGrid.Roofed(c)) continue;
                    TerrainDef tc = c.GetTerrain(p.map);
                    if (tc == brine || tc == p.lo || !G_Room(p, frost, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, frost, c.x, c.z);
                    gotFf++;
                }
                if (gotFf > 0) fbeds.Add(at);
            }
            // (round 350) the way across: whoever worked the flat marked two safe roads over it, out from the hole on both
            // sides to the shelter of an ice shelf and on from shelf to shelf, a bamboo cane with a black rag flag every few
            // steps, as polar parties do; some leaning, some blown down. A cairn of salt blocks with a cane in its top
            // stands where each road leaves the hole and where it comes to a shelf; a road with no shelf left to go to runs
            // on out over the flat to a last cairn. Now and then a man-hauling sledge left standing in its traces.
            ThingDef caneD = F("TrailCanes"), cairnD = F("SaltCairn"), sled = F("ManhaulSledge");
            if (caneD != null && shelfEnds.Count >= 2)
            {
                List<int> done = new List<int>();
                Vector3 out0 = (shelfEnds[0] - p.MidV).normalized;
                for (int roadNo = 0; roadNo < 2; roadNo++)
                {
                    List<Vector3> road = new List<Vector3>();
                    Vector3 here = p.MidV + out0 * (roadNo == 0 ? 12f : -12f);
                    road.Add(here);
                    for (int leg = 0; leg < 14; leg++)
                    {
                        int best = -1; float bd = 9999f;
                        for (int i = 0; i < shelfEnds.Count; i++)
                        {
                            if (done.Contains(shelfOf[i])) continue;
                            float dd = (shelfEnds[i] - here).magnitude;
                            if (roadNo == 1 && leg == 0 && G_Dot(shelfEnds[i] - p.MidV, out0) > 0f) continue;   // the second road goes the other way
                            if (dd < bd) { bd = dd; best = i; }
                        }
                        if (best < 0 || bd > 140f) break;
                        done.Add(shelfOf[best]);
                        road.Add(shelfEnds[best]);
                        int other = best % 2 == 0 ? best + 1 : best - 1;           // through the shelf and out of its far end
                        road.Add(shelfEnds[other]);
                        here = shelfEnds[other];
                    }
                    if (road.Count == 1)                                           // nowhere to go: straight out over the flat
                    {
                        Vector3 far = here + out0 * (roadNo == 0 ? 1f : -1f) * Mathf.Min(60f, p.Reach - 20f);
                        road.Add(far); road.Add(far);
                    }
                    bool sledLeft = false;
                    for (int i = 0; i + 1 < road.Count; i += 2)
                    {
                        Vector3 a = road[i], b = road[i + 1];
                        float L = (b - a).magnitude;
                        if (L < 6f) continue;
                        Vector3 dir = (b - a) / L, side = new Vector3(dir.z, 0f, -dir.x);
                        float wob = Rand.Range(0f, 6.3f);
                        for (float u = 3f; u < L - 2f; u += 4f)
                        {
                            Vector3 v = a + dir * u + side * (1.2f * Mathf.Sin(u * 0.15f + wob));
                            IntVec3 c = v.ToIntVec3();
                            if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || p.map.roofGrid.Roofed(c)) continue;
                            if (c.GetTerrain(p.map) == brine || Chance(0.12f)) continue;
                            if (!G_Room(p, caneD, c, 0)) continue;
                            Put(p, caneD, c.x, c.z);
                        }
                        // the cairns: where the road sets out, and beside the shelf's mouth where it arrives
                        if (cairnD != null)
                            foreach (Vector3 at in new[] { a + dir * 2f + side * 2.5f, b - dir * 2f + side * 3.5f })
                            {
                                IntVec3 c = at.ToIntVec3();
                                if (!p.In(c) || p.Middle(c) || p.map.roofGrid.Roofed(c) || c.GetTerrain(p.map) == brine) continue;
                                if (!G_Room(p, cairnD, c, 1) || !G_Joined(p, c, 60)) continue;
                                Put(p, cairnD, c.x, c.z);
                            }
                        if (sled != null && !sledLeft && L > 20f && Chance(0.6f))
                        {
                            IntVec3 sc = (a + dir * (L * Rand.Range(0.35f, 0.65f)) + side * 2.5f).ToIntVec3();
                            if (p.In(sc) && !p.Middle(sc) && !p.map.roofGrid.Roofed(sc) && sc.GetTerrain(p.map) != brine && G_Room(p, sled, sc, 1) && G_Joined(p, sc, 60))
                            { PutBig(p, sled, sc); sledLeft = sc.GetEdifice(p.map) != null; }
                        }
                    }
                }
            }
            // (round 360) the open flat was still the barest floor in the pit: windows of black new ice out on it where the
            // brine froze clear, with the marsh gas rising out of the old mud under the flat caught in it as it froze, white
            // discs stacked in columns; never under a shelf, on the brine, or crowding what is already down
            ThingDef bubD = F("FrozenBubbles");
            TerrainDef clearIce = G_T("OS_PitIceFloor", p.hi);
            for (int z = 10; bubD != null && z < p.H - 10; z += 11)
                for (int x = 10; x < p.W - 10; x += 11)
                {
                    if (!Chance(0.5f)) continue;
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || p.map.roofGrid.Roofed(c) || c.GetTerrain(p.map) == brine) continue;
                    bool ok = true;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null || q.GetTerrain(p.map) == brine || p.map.roofGrid.Roofed(q)) ok = false;
                        }
                    if (!ok || !G_Room(p, bubD, c, 0) || !G_Joined(p, c, 60)) continue;
                    p.Disc(p.V(c), 1.6f, delegate(IntVec3 q) { if (p.In(q) && !p.Solid(q) && q.GetTerrain(p.map) != brine) p.Floor(q, clearIce); });
                    Put(p, bubD, c.x, c.z);
                }
            // (round 384) the shingle patches were still bare: anchor ice growing on their stones, rosettes of platelets that
            // build until they lift a stone off the floor; only well inside a patch of shingle (not on the thin pressure
            // cracks), never under a shelf, and clear of what is already down
            ThingDef anchorIce = F("AnchorIce");
            for (int z = 8; anchorIce != null && z < p.H - 8; z += 7)
                for (int x = 8; x < p.W - 8; x += 7)
                {
                    if (!Chance(0.6f)) continue;
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || p.map.roofGrid.Roofed(c) || c.GetTerrain(p.map) != p.lo) continue;
                    int shingle = 0;
                    bool ok = true;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null || q.GetTerrain(p.map) == brine) { ok = false; continue; }
                            if (q.GetTerrain(p.map) == p.lo) shingle++;
                        }
                    if (!ok || shingle < 14 || !G_Room(p, anchorIce, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, anchorIce, c.x, c.z);
                }
            // (round 444) the flat was still a sixth bare: out on the salt flat, rafts of pancake ice where slush froze in
            // the swell before the flat set, plate knocked against plate till each has a rim; on the white ice, the
            // breathing holes the seals keep open all winter by sawing at them with their teeth, chips of ice lying round
            // them, and now and then a whiskered nose up in one. Never under a shelf, on the brine, near the middle or
            // crowding what is down
            ThingDef pancakeD = F("PancakeIce"), sealD = F("SealHoles");
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f) || p.map.roofGrid.Roofed(c)) continue;
                    TerrainDef under = c.GetTerrain(p.map);
                    ThingDef what = null;
                    if (under == p.main) { if (Chance(0.22f)) what = pancakeD; }
                    else if (under == p.hi) { if (Chance(0.4f)) what = sealD; }
                    if (what == null) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null || q.GetTerrain(p.map) == brine || p.map.roofGrid.Roofed(q)) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 494) still 0.07 bare, most of it the open flat between the pancake rafts and the grey of the cracks and
            // the shingle. On the flat, sastrugi: the ice cut by the current into hard ridges like a ploughed field frozen,
            // all lying the one way, so that whoever crosses them goes up and down like a boat; on the grey, kelp torn off
            // somewhere warmer and locked in the ice as it set, brown fronds and bladders under a clear skin. On a step-5
            // grid set between the last one's points, under no shelf, on no brine, beside nothing standing
            ThingDef sastD = F("Sastrugi"), kelpD = F("FrozenKelp");
            for (int z = 10; sastD != null && kelpD != null && z < p.H - 8; z += 5)
                for (int x = 10; x < p.W - 8; x += 5)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f) || p.map.roofGrid.Roofed(c)) continue;
                    TerrainDef under = c.GetTerrain(p.map);
                    ThingDef what = null;
                    if (under == p.main) { if (Chance(0.2f)) what = sastD; }
                    else if (under == p.lo) { if (Chance(0.35f)) what = kelpD; }
                    if (what == null) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null || q.GetTerrain(p.map) == brine || p.map.roofGrid.Roofed(q)) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // ---------------------------------------------------------------- the twilight shelf
        // "A long shelf under water so cold it aches. What little light reaches here is blue, and the floor is dark
        // slate." The edge of the continental shelf: the upper shelf of dark silt with ledges of slate on it, three long
        // escarpments stepping down across the layer with ramps through them, glass sponges in gardens on the slope,
        // lone stones throwing long shadows all one way, and past the last step the drop-off into the abyss, a few
        // pinnacles standing in it.
        static void TwilightLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            TerrainDef abyss = G_T("OS_PitAbyss", p.lo);
            float a = Rand.Range(0f, 360f);
            Vector3 down = Vector3Utility.FromAngleFlat(a), side = Vector3Utility.FromAngleFlat(a + 90f);
            Perlin wob = new Perlin(0.035, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            float[] steps = { -50f, 32f, 74f };
            List<float>[] ramps = new List<float>[steps.Length];
            for (int i = 0; i < steps.Length; i++)
            {
                ramps[i] = new List<float>();
                for (int r = Rand.RangeInclusive(3, 4); r > 0; r--) ramps[i].Add(Rand.Range(-p.Reach * 1.2f, p.Reach * 1.2f));
                ramps[i].Add(0f);           // always a way straight down from the hole
            }
            foreach (IntVec3 c in p.map.AllCells)
            {
                Vector3 v = p.V(c) - p.MidV;
                float u = G_Dot(v, down) + (float)wob.GetValue(c.x, 0, c.z) * 7f, s = G_Dot(v, side);
                if (u > 90f) { p.Floor(c, abyss); continue; }
                if (u > steps[1] + 1.5f) p.Floor(c, Chance(0.7f) ? p.hi : p.main);
                else if (u > steps[0] + 1.5f) p.Floor(c, Chance(0.75f) ? p.lo : p.main);
                else if (Chance(0.9f)) p.Floor(c, p.main);
                for (int i = 0; i < steps.Length; i++)
                {
                    float d = u - steps[i];
                    if (d < -1.2f || d > 1.2f) continue;
                    bool ramp = false;
                    for (int r = 0; r < ramps[i].Count; r++) if (Mathf.Abs(s - ramps[i][r]) < 3.5f) ramp = true;
                    if (!ramp) p.Rock(c);
                    else p.Floor(c, p.hi);
                }
                for (int i = 0; i < steps.Length; i++) { float d = u - steps[i]; if (d > 2f && d < 6f && Chance(0.025f)) p.Rock(c); }    // fallen from the step
            }
            // ledges of slate on the upper shelf
            List<Vector3> ledgeAt = new List<Vector3>();
            List<float> ledgeLen = new List<float>();
            for (int k = 0; k < 12; k++)
            {
                Vector3 at = p.MidV + down * Rand.Range(-p.Reach * 1.1f, steps[0] - 8f) + side * Rand.Range(-p.Reach, p.Reach);
                float len = Rand.Range(7f, 16f);
                ledgeAt.Add(at); ledgeLen.Add(len);
                p.Line(at - side * len / 2f, at + side * len / 2f, Rand.Range(1.5f, 2.5f), delegate(IntVec3 c) { if (Chance(0.85f)) p.Rock(c); });
            }
            // standing stones and their long shadows
            Vector3 shadow = Vector3Utility.FromAngleFlat(a + Rand.Range(-40f, 40f));
            for (int k = 0; k < 12; k++)
            {
                Vector3 at = PlaceSpot(p, 12, 16f);
                if (G_Dot(at - p.MidV, down) > 85f) continue;
                p.Disc(at, Rand.Range(0.7f, 1.2f), delegate(IntVec3 c) { p.Rock(c); });
                Strip(p, at + shadow * 1.5f, at + shadow * Rand.Range(7f, 11f), 1.2f, abyss);
                // (round 172) a ghost net snagged on some of them, heaped on their up-current side
                if (Chance(0.5f))
                    for (int i = Rand.RangeInclusive(1, 3); i > 0; i--)
                    {
                        IntVec3 c = (at - shadow * Rand.Range(2f, 3f) + side * Rand.Range(-1.5f, 1.5f)).ToIntVec3();
                        Put(p, F("GhostNet"), c.x, c.z);
                    }
            }
            // (round 172) two trawls lost on the shelves: the pair of doors where they tore loose, eight to ten cells apart
            // across the slope, and the net heaped between them
            ThingDef door = F("TrawlDoor");
            int trawls = 0;
            for (int t = 0; t < 120 && trawls < 2 && door != null; t++)
            {
                float u = Chance(0.5f) ? Rand.Range(-p.Reach * 0.9f, steps[0] - 8f) : Rand.Range(steps[1] + 6f, steps[2] - 6f);
                Vector3 at = p.MidV + down * u + side * Rand.Range(-p.Reach * 0.8f, p.Reach * 0.8f);
                float gap = Rand.Range(8f, 10f);
                IntVec3 a1 = (at - side * gap / 2f).ToIntVec3(), a2 = (at + side * gap / 2f).ToIntVec3();
                if (!G_Room(p, door, a1, 1) || !G_Room(p, door, a2, 1)) continue;
                PutBig(p, door, a1);
                PutBig(p, door, a2);
                for (float f = -gap / 2f + 2.5f; f <= gap / 2f - 2.5f; f += 1.5f)
                {
                    IntVec3 c = (at + side * f + down * Rand.Range(-1.5f, 1.5f)).ToIntVec3();
                    Put(p, F("GhostNet"), c.x, c.z);
                }
                trawls++;
            }
            // sponge gardens on the slope
            ThingDef sponge = F("GlassSponge");
            for (int k = 0; k < 8; k++)
            {
                Vector3 at = p.MidV + down * Rand.Range(steps[0] + 8f, steps[2] - 4f) + side * Rand.Range(-p.Reach, p.Reach);
                for (int i = 0; i < Rand.RangeInclusive(5, 10); i++)
                {
                    IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 6f)).ToIntVec3();
                    Put(p, sponge, c.x, c.z);
                }
            }
            // pinnacles in the abyss
            for (int k = 0; k < 9; k++)
            {
                Vector3 at = p.MidV + down * Rand.Range(96f, p.Reach * 1.5f) + side * Rand.Range(-p.Reach, p.Reach);
                if (p.In(at.ToIntVec3())) G_Blob(p, at, Rand.Range(1.5f, 3f), 0.3f, delegate(IntVec3 c) { p.Rock(c); });
            }
            // (round 244) meadows of sea lilies on the upper shelves, stalked and feathered, leaning all one way into the
            // current coming up the slope; never on a step or its fall of stones
            ThingDef lily = F("SeaLilies");
            List<Vector3> meadows = new List<Vector3>();
            int nmead = Mathf.RoundToInt(p.Reach * 0.1f);
            for (int t = 0; t < nmead * 10 && lily != null && meadows.Count < nmead; t++)
            {
                Vector3 at = PlaceSpot(p, 10, 14f);
                float u = G_Dot(at - p.MidV, down);
                if (u > steps[1] - 6f) continue;
                bool ok = true;
                for (int i = 0; i < steps.Length; i++) if (Mathf.Abs(u - steps[i]) < 9f) ok = false;
                foreach (Vector3 o in meadows) if ((o - at).magnitude < 18f) ok = false;
                if (!ok || !G_Room(p, lily, at.ToIntVec3(), 1) || !G_Joined(p, at.ToIntVec3(), 60)) continue;
                meadows.Add(at);
                for (int i = 0, n = Rand.RangeInclusive(4, 7), tries = 0; i < n && tries < 40; tries++)
                {
                    IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 4.5f)).ToIntVec3();
                    if (!G_Room(p, lily, c, 0) || c.GetEdifice(p.map) != null) continue;
                    Put(p, lily, c.x, c.z);
                    i++;
                }
            }
            G_End(p, 3f);
            // (round 297) black coral: stands of it at the foot of each step and each slate ledge, just down from the edge
            // where the current comes up over it and brings the food, never in a ramp's mouth or among the lilies; laid
            // after the rim is drawn, so the rim cannot shut a stand in
            ThingDef coral = F("BlackCoral");
            List<Vector3> stands = new List<Vector3>();
            Func<IntVec3, int> Under = delegate(IntVec3 c)
            {
                Vector3 v = p.V(c) - p.MidV;
                float u = G_Dot(v, down) + (float)wob.GetValue(c.x, 0, c.z) * 7f, sv = G_Dot(v, side);
                for (int i = 0; i < steps.Length; i++)
                {
                    float d = u - steps[i];
                    if (d < 2.2f || d > 6.5f) continue;
                    for (int r = 0; r < ramps[i].Count; r++) if (Mathf.Abs(sv - ramps[i][r]) < 6.5f) return -1;
                    return i;
                }
                return -1;
            };
            int nstand = Mathf.RoundToInt(p.Reach * 0.2f) + ledgeAt.Count;
            for (int t = 0; t < nstand * 40 && coral != null && stands.Count < nstand; t++)
            {
                // the first tries go to the slate ledges on the upper shelf, a stand at the down-slope foot of each
                int li = t < ledgeAt.Count * 6 ? t % ledgeAt.Count : -1;
                IntVec3 c = li >= 0
                    ? (ledgeAt[li] + down * Rand.Range(2.6f, 3.6f) + side * Rand.Range(-ledgeLen[li] * 0.4f, ledgeLen[li] * 0.4f)).ToIntVec3()
                    : PlaceSpot(p, 6, 10f).ToIntVec3();
                if (!p.In(c) || p.Middle(c) || (li < 0 && Under(c) < 0)) continue;
                Vector3 v = p.V(c);
                bool ok = true;
                foreach (Vector3 o in stands) if ((o - v).magnitude < 10f) ok = false;
                foreach (Vector3 o in meadows) if ((o - v).magnitude < 8f) ok = false;
                if (!ok) continue;
                stands.Add(v);
                for (int k = 0, n = Rand.RangeInclusive(2, 4), tries = 0; k < n && tries < 24; tries++)
                {
                    IntVec3 q = (v + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 3f)).ToIntVec3();
                    if (!p.In(q) || p.Middle(q) || p.Solid(q) || (li < 0 && Under(q) < 0) || q.GetEdifice(p.map) != null) continue;
                    if (!G_Room(p, coral, q, 1) || !G_Joined(p, q, 60)) continue;
                    Put(p, coral, q.x, q.z);
                    k++;
                }
            }
            // (round 325) the squids' spawning beds out on the lower shelves, below the middle step and above the abyss's
            // edge: mops of egg capsules close together, each laid among the others'; never on a step or its fall of
            // stones, and clear of the coral stands and the sponge gardens
            ThingDef mops = F("SquidEggMops");
            List<Vector3> beds = new List<Vector3>();
            int nbed = Mathf.RoundToInt(p.Reach * 0.14f);
            for (int t = 0; t < nbed * 25 && mops != null && beds.Count < nbed; t++)
            {
                Vector3 at = PlaceSpot(p, 9, 12f);
                float u = G_Dot(at - p.MidV, down);
                if (u < steps[1] + 7f || u > 86f) continue;
                bool ok = true;
                for (int i = 0; i < steps.Length; i++) if (Mathf.Abs(u - steps[i]) < 8f) ok = false;
                foreach (Vector3 o in beds) if ((o - at).magnitude < 15f) ok = false;
                foreach (Vector3 o in stands) if ((o - at).magnitude < 7f) ok = false;
                if (!ok) continue;
                int wantMo = Rand.RangeInclusive(4, 7), gotMo = 0;
                for (int u2 = 0; u2 < 40 && gotMo < wantMo; u2++)
                {
                    IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 4f)).ToIntVec3();
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (!G_Room(p, mops, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, mops, c.x, c.z);
                    gotMo++;
                }
                if (gotMo > 0) beds.Add(at);
            }
            // (round 376) the acorn worms' spiral trails out on the lower shelves: cords of the floor passed through a worm
            // and laid out behind it, coiled tight where it fed in one place and wandering where it moved on; flat, and
            // never on a step or its fall of stones, nor in among the coral, the lilies or the squids' beds
            ThingDef trail = F("SpiralTrails");
            for (int z = 8; trail != null && z < p.H - 8; z += 9)
                for (int x = 8; x < p.W - 8; x += 9)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) == abyss || c.GetEdifice(p.map) != null) continue;
                    Vector3 v = p.V(c);
                    float u = G_Dot(v - p.MidV, down);
                    if ((v - p.MidV).magnitude < 14f || u < steps[0] + 6f || u > 86f) continue;
                    if (!Chance(u > steps[1] ? 0.8f : 0.55f)) continue;
                    bool ok = true;
                    for (int i = 0; i < steps.Length; i++) if (Mathf.Abs(u - steps[i]) < 6f) ok = false;
                    foreach (Vector3 o in stands) if ((o - v).magnitude < 6f) ok = false;
                    foreach (Vector3 o in meadows) if ((o - v).magnitude < 8f) ok = false;
                    foreach (Vector3 o in beds) if ((o - v).magnitude < 7f) ok = false;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 wq = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (p.In(wq) && wq.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, trail, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, trail, c.x, c.z);
                }
            // (round 400) two things for the shelves that were bare: the tilefish's burrows out on the middle slope,
            // between the top step and the middle one, and the larvaceans' cast-off houses sunk onto the upper shelf above
            // the top step, where the falling snow lands first; flat, never on a step or its fall of stones, nor in among
            // the coral, the lilies or the trails; laid last, so nothing before them moves
            ThingDef burrow = F("TilefishBurrows"), house = F("SunkHouses");
            for (int z = 7; z < p.H - 7; z += 6)
                for (int x = 7; x < p.W - 7; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) == abyss || c.GetEdifice(p.map) != null) continue;
                    Vector3 v = p.V(c);
                    float u = G_Dot(v - p.MidV, down);
                    ThingDef what = u < steps[0] ? house : u < steps[1] ? burrow : null;
                    if (what == null || (v - p.MidV).magnitude < 14f || !Chance(what == house ? 0.4f : 0.65f)) continue;
                    bool ok = true;
                    for (int i = 0; i < steps.Length; i++) if (Mathf.Abs(u - steps[i]) < 6f) ok = false;
                    foreach (Vector3 o in stands) if ((o - v).magnitude < 5f) ok = false;
                    foreach (Vector3 o in meadows) if ((o - v).magnitude < 7f) ok = false;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 wq = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (p.In(wq) && wq.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 504) still bare: the upper shelf above the top step, where the pale urchins graze the snow off the slate
            // in loose herds (0.35); and the lower shelves below the middle step, where the lanternfish come down by day and
            // their shed scales drift, silver with the little blue lamps still on some (0.35). On a step-5 grid, never on a
            // step or the abyss, never beside a thing down, clear of the coral and the lilies
            ThingDef urchinD = F("PaleUrchins"), scaleD = F("LanternScales");
            for (int z = 9; z < p.H - 9; z += 5)
                for (int x = 9; x < p.W - 9; x += 5)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) == abyss || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 1.5f)) continue;
                    Vector3 v = p.V(c);
                    float u = G_Dot(v - p.MidV, down);
                    ThingDef what = u < steps[0] - 6f ? urchinD : u > steps[1] + 6f ? scaleD : null;
                    if (what == null || !Chance(0.35f)) continue;
                    if (what == scaleD && Mathf.Abs(u - steps[2]) < 6f) continue;
                    bool ok = true;
                    foreach (Vector3 o in stands) if ((o - v).magnitude < 4f) ok = false;
                    foreach (Vector3 o in meadows) if ((o - v).magnitude < 6f) ok = false;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 wq = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!wq.InBounds(p.map) || wq.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 537) the abyss's own floor was the barest of all, and patches between the things down on the shelves: at
            // the lip of the abyss, the brisingid stars that hold their feathered arms up into the current coming over it;
            // further out on it, the chains of anchors lost off the shelf above, run out along the floor towards the deep;
            // and on the shelves, wherever nothing lay within six cells, the longlines lost there, hooks and floats and a
            // fish or two still on. Flat on the floor: the shelf stays open
            ThingDef starD = F("BrisingidStars"), chainD = F("AnchorChains"), lineD = F("DropLines");
            for (int z = 6; z < p.H - 6; z += 4)
                for (int x = 6; x < p.W - 6; x += 4)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f)) continue;
                    ThingDef what;
                    int room;
                    if (c.GetTerrain(p.map) == abyss)
                    {
                        bool lip = false;                                                      // within four cells of the shelf
                        for (int dx = -4; dx <= 4 && !lip; dx += 2)
                            for (int dz = -4; dz <= 4 && !lip; dz += 2)
                            {
                                IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                                if (q.InBounds(p.map) && !p.Solid(q) && q.GetTerrain(p.map) != abyss) lip = true;
                            }
                        what = lip ? starD : chainD; room = lip ? 3 : 5;
                    }
                    else { what = lineD; room = 6; }
                    if (what == null || H_Near(p, c, room) > 0 || !Chance(0.7f) || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // ---------------------------------------------------------------- the jellyfish bloom
        // "Open water over pink silt, and in it more jellyfish than there are stars." Open: almost nothing stands up from
        // the floor, only a few lone stones far apart. The silt is swept by the bloom's slow turning into great spiral
        // arms of pale silt round the hole, the brightest of them drifted white.
        static void BloomLayout(PitPlan p)
        {
            p.ownExtras = true;
            TerrainDef cloud = G_T("OS_PitCloudSilt", p.hi);
            Perlin n = new Perlin(0.04, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            float ph = Rand.Range(0f, 6.3f), wind = Rand.Range(3.5f, 4.8f) * (Chance(0.5f) ? 1f : -1f);
            foreach (IntVec3 c in p.map.AllCells)
            {
                Vector3 d = p.V(c) - p.MidV;
                float r = d.magnitude;
                p.Floor(c, p.main);
                if (r < 7f) continue;
                float a = d.AngleFlat() * Mathf.Deg2Rad;
                float v = Mathf.Sin(3f * a - (float)Math.Log(r) * wind + ph) + (float)n.GetValue(c.x, 0, c.z) * 0.6f;
                if (v > 1.05f && r > 20f) p.Floor(c, cloud);
                else if (v > 0.62f) p.Floor(c, p.hi);
            }
            for (int k = 0; k < 9; k++)
            {
                Vector3 at = PlaceSpot(p, 14, 28f);
                p.Disc(at, Rand.Range(3.5f, 5f), delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, p.hi); });
                G_Blob(p, at, Rand.Range(1.3f, 2.5f), 0.3f, delegate(IntVec3 c) { p.Rock(c); });
            }
            // (round 173) old glass fishing floats come to rest in the arms where the bloom is thickest, a few together
            ThingDef floats = F("GlassFloats");
            int drifts = 0;
            for (int t = 0; t < 400 && drifts < 14 && floats != null; t++)
            {
                IntVec3 c = new IntVec3(Rand.Range(10, p.W - 10), 0, Rand.Range(10, p.H - 10));
                if (c.GetTerrain(p.map) != cloud || !Free(p, c)) continue;
                for (int i = Rand.RangeInclusive(2, 4); i > 0; i--)
                {
                    IntVec3 q = c + new IntVec3(Rand.Range(-2, 3), 0, Rand.Range(-2, 3));
                    Put(p, floats, q.x, q.z);
                }
                drifts++;
            }
            // (round 213) the jelly-catchers' crocks: out on the pale silt of the arms, where the bloom drifts thickest
            // over it, a crock of jellyfish salted down in strips with the hoop net stuck up beside it. Few, and far apart:
            // the bloom stays open.
            ThingDef crock = F("JellyCrock");
            var crocks = new List<IntVec3>();
            int wantCrocks = Rand.RangeInclusive(3, 5);
            for (int t = 0; t < 400 && crock != null && crocks.Count < wantCrocks; t++)
            {
                IntVec3 c = new IntVec3(Rand.Range(12, p.W - 12), 0, Rand.Range(12, p.H - 12));
                if (c.GetTerrain(p.map) != p.hi || (p.V(c) - p.MidV).magnitude < 18f || !G_Room(p, crock, c, 1)) continue;
                bool near = false;
                foreach (IntVec3 o in crocks) if (o.InHorDistOf(c, 30f)) near = true;
                if (near) continue;
                Put(p, crock, c.x, c.z);
                crocks.Add(c);
            }
            G_End(p, 3f);
            // (round 329) out on the pink silt between the arms, the shells the silt is ground from: conchs lying in loose
            // drifts of two or three where the current leaves them, some with a hermit crab in; never on the arms' pale silt
            ThingDef conch = F("ConchShells");
            List<Vector3> cdrifts = new List<Vector3>();
            int ncd = Mathf.RoundToInt(p.Reach * 0.4f);
            for (int t = 0; t < ncd * 25 && conch != null && cdrifts.Count < ncd; t++)
            {
                Vector3 at = PlaceSpot(p, 9, 14f);
                IntVec3 c0 = at.ToIntVec3();
                if (!p.In(c0) || c0.GetTerrain(p.map) != p.main) continue;
                bool ok = true;
                foreach (Vector3 o in cdrifts) if ((o - at).magnitude < 10f) ok = false;
                foreach (IntVec3 o in crocks) if ((p.V(o) - at).magnitude < 6f) ok = false;
                if (!ok) continue;
                int wantCs = Rand.RangeInclusive(2, 3), gotCs = 0;
                for (int u = 0; u < 24 && gotCs < wantCs; u++)
                {
                    IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 3f)).ToIntVec3();
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || c.GetTerrain(p.map) != p.main) continue;
                    if (!G_Room(p, conch, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, conch, c.x, c.z);
                    gotCs++;
                }
                if (gotCs > 0) cdrifts.Add(at);
            }
            // (round 349) the bloom's dead: moon jellies that stopped pulsing and sank, dropped by the slow current where
            // it slackens at the edge of each pale arm, so they lie in long broken windrows that trace the spiral. Flat on
            // the silt: the bloom stays open.
            ThingDef mj = F("MoonJellies");
            if (mj != null)
            {
                List<IntVec3> fallen = new List<IntVec3>(), edges = new List<IntVec3>();
                int wantMj = Mathf.RoundToInt(p.Reach * 2.2f);
                for (int z = 8; z < p.H - 8; z++)
                    for (int x = 8; x < p.W - 8; x++)
                    {
                        IntVec3 c = new IntVec3(x, 0, z);
                        if (c.GetTerrain(p.map) != p.main || p.Solid(c) || p.Middle(c) || c.GetEdifice(p.map) != null) continue;
                        if ((p.V(c) - p.MidV).magnitude < 14f) continue;
                        for (int i = 0; i < 4; i++)
                        {
                            IntVec3 q = c + GenAdj.CardinalDirections[i] * 2;
                            if (q.InBounds(p.map) && q.GetTerrain(p.map) != p.main) { edges.Add(c); break; }     // the arm's pale silt is two cells off
                        }
                    }
                edges.Shuffle();
                foreach (IntVec3 c in edges)
                {
                    if (fallen.Count >= wantMj) break;
                    bool near = false;
                    foreach (IntVec3 o in fallen) if (Mathf.Abs(o.x - c.x) < 4 && Mathf.Abs(o.z - c.z) < 4) { near = true; break; }
                    if (near) continue;
                    if (Chance(0.25f)) { fallen.Add(c); continue; }                       // a gap in the windrow
                    if (c.GetEdifice(p.map) != null || !G_Room(p, mj, c, 0)) continue;
                    Put(p, mj, c.x, c.z);
                    fallen.Add(c);
                }
            }
            // (round 372) where the bloom comes from: out on the pink silt between the arms, old shells and flat stones
            // furred over with the jellies' polyps, some grown into stacks of saucers that peel off the top as baby jellies;
            // flat on the silt, so the bloom stays open, clear of the conchs, the crocks and anything standing
            ThingDef polyps = F("PolypBed");
            for (int z = 8; polyps != null && z < p.H - 8; z += 10)
                for (int x = 8; x < p.W - 8; x += 10)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) != p.main || c.GetEdifice(p.map) != null) continue;
                    Vector3 v = p.V(c);
                    if ((v - p.MidV).magnitude < 16f || !Chance(0.5f)) continue;
                    bool ok = true;
                    foreach (Vector3 o in cdrifts) if ((o - v).magnitude < 6f) ok = false;
                    foreach (IntVec3 o in crocks) if ((p.V(o) - v).magnitude < 7f) ok = false;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 pn = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (p.In(pn) && pn.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, polyps, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, polyps, c.x, c.z);
                }
            // (round 440) the open silt was still a fifth bare: on the arms' pale silt, skeins of the stinging threads the
            // bloom sheds as it turns; on the pink silt between, chains of salps come down out of it, lying in broken
            // loops. Flat on the silt, so the bloom stays open; clear of the middle, the conchs, the crocks and anything
            // standing
            ThingDef skeinsDef = F("StingerSkeins"), salpsDef = F("SalpChains");
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    foreach (Vector3 o in cdrifts) if ((o - v).magnitude < 5f) ok = false;
                    foreach (IntVec3 o in crocks) if ((p.V(o) - v).magnitude < 6f) ok = false;
                    if (!ok) continue;
                    TerrainDef under = c.GetTerrain(p.map);
                    ThingDef what = null;
                    if (under == p.hi) { if (Chance(0.4f)) what = skeinsDef; }
                    else if (under == cloud) { if (Chance(0.2f)) what = skeinsDef; }
                    else if (under == p.main) { if (Chance(0.32f)) what = salpsDef; }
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
            // (round 529) still bare in patches, wherever nothing lay within six cells: on the arms' pale silt, the
            // ooze of the sea butterflies' shells, glassy little spirals the bloom's fall leaves in drifts; and on the
            // pink silt between, a jelly fall: a great bell sunk whole and the brittle stars come to it from yards
            // around, heaped on it. Flat on the silt, so the bloom stays open
            {
                ThingDef oozeD = F("ButterflyOoze"), fallD = F("JellyFall");
                for (int z = 6; z < p.H - 6; z += 4)
                    for (int x = 6; x < p.W - 6; x += 4)
                    {
                        IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                        if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                        if (c.InHorDistOf(p.mid, p.keep + 4f)) continue;
                        TerrainDef under = c.GetTerrain(p.map);
                        ThingDef what = under == p.main ? fallD : (under == p.hi || under == cloud) ? oozeD : null;
                        if (what == null || H_Near(p, c, 6) > 0 || !Chance(0.7f) || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                        Put(p, what, c.x, c.z);
                    }
            }
            // (round 598) what the bloom feeds: the jelly-catchers' nets that filled so full they sank, each lying a few
            // cells off its crock with the jelly still in its mesh; the shells of the leatherbacks that came to graze the
            // bloom and stayed, out on the arms' pale silt, picked clean and far apart; and out past the arms on the pink
            // silt, one or two ocean sunfish that ate jellies all their lives and sank as round as cartwheels, their bones
            // lying in the silt like a dropped clock face. Flat on the silt, all of it, so the bloom stays open
            {
                ThingDef netD = F("SunkJellyNet"), shellD = F("LeatherbackShell"), molaD = F("SunfishBones");
                foreach (IntVec3 o in crocks)
                {
                    if (netD == null || !Chance(0.7f)) continue;
                    for (int t = 0; t < 30; t++)
                    {
                        IntVec3 c = o + (Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(3f, 6f)).ToIntVec3();
                        if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || H_Near(p, c, 1) > 0) continue;
                        if (!G_Room(p, netD, c, 0) || !G_Joined(p, c, 60)) continue;
                        Put(p, netD, c.x, c.z);
                        break;
                    }
                }
                List<IntVec3> shells = new List<IntVec3>();
                int wantShells = Rand.RangeInclusive(4, 7);
                for (int t = 0; t < 500 && shellD != null && shells.Count < wantShells; t++)
                {
                    IntVec3 c = new IntVec3(Rand.Range(10, p.W - 10), 0, Rand.Range(10, p.H - 10));
                    TerrainDef under = c.GetTerrain(p.map);
                    if ((under != p.hi && under != cloud) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if ((p.V(c) - p.MidV).magnitude < p.keep + 8f || H_Near(p, c, 2) > 0) continue;
                    bool near = false;
                    foreach (IntVec3 o in shells) if (o.InHorDistOf(c, 20f)) near = true;
                    if (near || !G_Room(p, shellD, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, shellD, c.x, c.z);
                    shells.Add(c);
                }
                int wantMola = Chance(0.5f) ? 2 : 1, molas = 0;
                IntVec3 firstMola = IntVec3.Invalid;
                for (int t = 0; t < 400 && molaD != null && molas < wantMola; t++)
                {
                    IntVec3 c = new IntVec3(Rand.Range(10, p.W - 10), 0, Rand.Range(10, p.H - 10));
                    if (c.GetTerrain(p.map) != p.main || (p.V(c) - p.MidV).magnitude < 30f || c.DistanceToEdge(p.map) < 9) continue;
                    if (firstMola.IsValid && firstMola.InHorDistOf(c, 40f)) continue;
                    if (H_Near(p, c, 3) > 0 || !G_Room(p, molaD, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, molaD, c.x, c.z);
                    if (!firstMola.IsValid) firstMola = c;
                    molas++;
                }
            }
        }

        // ---------------------------------------------------------------- the amber trench
        // "A trench cut through old amber-coloured stone, with shapes in it that were alive a very long time ago." One
        // great trench winding across the layer through the hole, cut in solid stone: ledges along both its walls, a dark
        // floor down its middle, blocks fallen from the walls; side gullies running off it, each ending in a little cave
        // where the amber stones sit; amber stones and drops of amber all along the walls.
        static void AmberLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            foreach (IntVec3 c in p.map.AllCells) p.Rock(c);
            TerrainDef dark = G_T("OS_PitDarkSilt", p.lo);
            float ang = Rand.Range(0f, 180f), ph = Rand.Range(0f, 6.3f), ph2 = Rand.Range(0f, 6.3f), ph3 = Rand.Range(0f, 6.3f);
            Vector3 dir = Vector3Utility.FromAngleFlat(ang), side = Vector3Utility.FromAngleFlat(ang + 90f);
            Func<float, float> off = delegate(float s) { return 12f * Mathf.Sin(s * 0.025f + ph) + 7f * Mathf.Sin(s * 0.061f + ph2); };
            float off0 = off(0f);
            List<Vector3> spine = new List<Vector3>();
            List<float> width = new List<float>();
            for (float s = -p.Reach * 1.7f; s <= p.Reach * 1.7f; s += 1f)
            {
                Vector3 at = p.MidV + dir * s + side * (off(s) - off0);
                if (at.x < -12 || at.z < -12 || at.x > p.W + 12 || at.z > p.H + 12) continue;
                spine.Add(at); width.Add(10f + 3f * Mathf.Sin(s * 0.045f + ph3));
            }
            Action<IntVec3> cut = delegate(IntVec3 c) { if (p.In(c)) p.Clear(c); };
            {
                // a side trench, narrower, branching off at the hole and running away to the edge
                float b = ang + Rand.Range(55f, 125f) * (Chance(0.5f) ? 1f : -1f), bp = Rand.Range(0f, 6.3f);
                Vector3 bd = Vector3Utility.FromAngleFlat(b), bs = Vector3Utility.FromAngleFlat(b + 90f);
                for (float s = 8f; s <= p.Reach * 1.7f; s += 1f)
                {
                    Vector3 at = p.MidV + bd * s + bs * (9f * Mathf.Sin(s * 0.035f + bp) - 9f * Mathf.Sin(bp));
                    if (at.x < -10 || at.z < -10 || at.x > p.W + 10 || at.z > p.H + 10) break;
                    spine.Add(at); width.Add(7f + 2f * Mathf.Sin(s * 0.05f + bp));
                }
            }
            for (int i = 0; i < spine.Count; i++) p.Disc(spine[i], width[i], delegate(IntVec3 c) { cut(c); p.Floor(c, p.hi); });
            for (int i = 0; i < spine.Count; i++) p.Disc(spine[i], width[i] - 3f, delegate(IntVec3 c) { p.Floor(c, p.main); });
            for (int i = 0; i < spine.Count; i++) p.Disc(spine[i], 2.6f, delegate(IntVec3 c) { if (Chance(0.85f)) p.Floor(c, dark); });
            // the gullies and their caves
            List<Vector3> caves = new List<Vector3>(), mouths = new List<Vector3>();     // (round 580) where each cave's gully leaves the trench
            HashSet<IntVec3> gully = new HashSet<IntVec3>();
            for (int k = 0; k < 8 && spine.Count > 0; k++)
            {
                int i = Rand.Range(0, spine.Count);
                if ((spine[i] - p.MidV).magnitude < 20f) continue;
                float sgn = Chance(0.5f) ? 1f : -1f, h = ang + 90f * sgn + Rand.Range(-30f, 30f);
                Vector3 at = spine[i] + side * sgn * (width[i] - 2f);
                Vector3 mouth = at;
                int len = Rand.RangeInclusive(16, 34);
                for (int s = 0; s < len; s++)
                {
                    h += Rand.Range(-12f, 12f);
                    at += Vector3Utility.FromAngleFlat(h);
                    p.Disc(at, Rand.Range(1.6f, 2.3f), delegate(IntVec3 c) { cut(c); p.Floor(c, p.main); gully.Add(c); });
                }
                if (!p.In(at.ToIntVec3())) continue;
                G_Blob(p, at, Rand.Range(4f, 6f), 0.3f, delegate(IntVec3 c) { cut(c); p.Floor(c, p.hi); });
                caves.Add(at); mouths.Add(mouth);
            }
            // blocks fallen from the walls onto the trench floor
            for (int k = 0; k < 30 && spine.Count > 0; k++)
            {
                int i = Rand.Range(0, spine.Count);
                Vector3 at = spine[i] + side * Rand.Range(4f, width[i] - 3f) * (Chance(0.5f) ? 1f : -1f);
                if ((at - p.MidV).magnitude > 14f) G_Blob(p, at, Rand.Range(0.8f, 1.5f), 0.3f, delegate(IntVec3 c) { p.Rock(c); });
            }
            // (round 174) the amber pickers' workings in some of the caves: the sieve cradle they washed the silt in and
            // the basket of what they found, each with floor all round it, away from the rim
            ThingDef basket = F("AmberBasket"), cradle = F("SieveCradle");
            int worked = 0;
            List<Vector3> workedAt = new List<Vector3>();     // (round 580) for the ladder
            foreach (Vector3 cave in caves)
            {
                if (basket == null || cradle == null || (worked > 0 && !Chance(0.6f))) continue;
                IntVec3 c = cave.ToIntVec3();
                if (c.x < 14 || c.z < 14 || c.x > p.W - 15 || c.z > p.H - 15 || !G_Room(p, cradle, c, 2)) continue;     // clear of the rim, room all round
                PutBig(p, cradle, c);
                for (int t = 0; t < 12; t++)
                {
                    IntVec3 b = c + new IntVec3(Rand.Range(-3, 4), 0, Rand.Range(-3, 4));
                    if (b.InHorDistOf(c, 2f) || !G_Room(p, basket, b, 1)) continue;
                    Put(p, basket, b.x, b.z);
                    break;
                }
                worked++;
                workedAt.Add(cave);
            }
            // amber in the walls; the caves' stones
            foreach (IntVec3 c in p.map.AllCells)
            {
                if (!G_Open(p, c) || p.Middle(c) || !Near(p, c, 1)) continue;
                if (gully.Contains(c)) continue;     // (round 174) never in a gully: two stones across one shut its cave off
                if (Chance(0.06f)) p.Slot(c);
                else if (Chance(0.008f)) p.Disc(p.V(c), Rand.Range(1f, 1.7f), delegate(IntVec3 d) { if (!p.Solid(d)) p.Floor(d, p.hi); });
            }
            foreach (Vector3 cave in caves) p.Disc(cave, 3f, delegate(IntVec3 c) { if (Chance(0.5f)) p.Slot(c); });
            G_End(p, 4f);
            for (int i = p.slots.Count - 1; i >= 0; i--) if (G_Pinch(p, p.slots[i])) p.slots.RemoveAt(i);   // (round 342) no stone sealing a nook
            // (round 342) the forest the amber came from: where the trench cut through a buried stand of the old pines, their
            // stumps still stand on its floor, three to six together; never on the ledges, the dark middle or in a gully,
            // and clear of the hole and the caves
            ThingDef stumpDef = F("AmberPineStump");
            List<Vector3> stands = new List<Vector3>(), stumps = new List<Vector3>();
            int wantSt = Mathf.RoundToInt(p.Reach * 0.4f);
            for (int t = 0; t < 200 && stumpDef != null && spine.Count > 0 && stumps.Count < wantSt; t++)
            {
                int i = Rand.Range(0, spine.Count);
                Vector3 g = spine[i] + side * Rand.Range(-(width[i] - 4f), width[i] - 4f);
                if ((g - p.MidV).magnitude < 18f) continue;
                bool far = true;
                foreach (Vector3 o in stands) if ((o - g).magnitude < 22f) far = false;
                foreach (Vector3 o in caves) if ((o - g).magnitude < 9f) far = false;
                if (!far) continue;
                int want = Rand.RangeInclusive(3, 6), got = 0;
                for (int k = 0; k < want * 6 && got < want && stumps.Count < wantSt; k++)
                {
                    IntVec3 c = (g + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 5.5f)).ToIntVec3();
                    if (!p.In(c) || p.Middle(c) || c.GetTerrain(p.map) != p.main || gully.Contains(c) || c.GetEdifice(p.map) != null) continue;
                    bool ok = true;
                    foreach (Vector3 o in stumps) if ((o - p.V(c)).magnitude < 2.3f) ok = false;
                    if (!ok || !G_Room(p, stumpDef, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, stumpDef, c.x, c.z);
                    stumps.Add(p.V(c)); got++;
                }
                if (got > 0) stands.Add(g);
            }
            // (round 484) the trench floor between the stands, and its dark middle line, were still bare (0.08). Down the
            // dark middle, where the trench is deepest, resin still wells up out of the old forest under the stone in
            // slow seeps, little pools of it skinned over gold; and on the pale floor either side, where the cut stone is
            // freshest, the prints of the ferns that grew under the pines, pressed flat in the stone. Both away from the
            // hole, the caves and the stumps, never in a gully, beside nothing standing
            ThingDef seeps = F("ResinSeeps"), ferns = F("FernPrints");
            for (int z = 6; z < p.H - 6; z += 5)
                for (int x = 6; x < p.W - 6; x += 5)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || gully.Contains(c) || c.GetEdifice(p.map) != null || c.InHorDistOf(p.mid, 20f)) continue;
                    TerrainDef t = c.GetTerrain(p.map);
                    ThingDef what = t == dark ? seeps : t == p.main ? ferns : null;
                    if (what == null || !Chance(what == seeps ? 0.55f : 0.4f)) continue;
                    bool ok = true;
                    foreach (Vector3 o in stumps) if ((o - p.V(c)).magnitude < 3.5f) ok = false;
                    foreach (Vector3 o in caves) if ((o - p.V(c)).magnitude < 7f) ok = false;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 n = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!p.In(n) || n.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 544) "shapes in it that were alive a very long time ago. Some of them still are": on the ledges, against
            // the trench wall, faces of the wall worn smooth to windows of amber with a creature caught in each (at night
            // some have moved, PitNightShift); spaced out along the trench, clear of the hole, the caves and the gullies.
            // And in one cave the pickers never worked, a boulder of clear amber with a whole fish-lizard curled up in it
            ThingDef window = F("AmberWindow"), great = F("GreatInclusion");
            List<Vector3> wins = new List<Vector3>();
            int wantW = Mathf.RoundToInt(p.Reach * 0.12f);
            for (int t = 0; t < 400 && window != null && spine.Count > 0 && wins.Count < wantW; t++)
            {
                int i = Rand.Range(0, spine.Count);
                Vector3 at = spine[i] + side * (width[i] - Rand.Range(1f, 2.6f)) * (Chance(0.5f) ? 1f : -1f);
                IntVec3 c = at.ToIntVec3();
                if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || gully.Contains(c) || c.GetEdifice(p.map) != null || c.InHorDistOf(p.mid, 18f)) continue;
                if (c.GetTerrain(p.map) != p.hi || !Near(p, c, 1)) continue;
                bool ok = true;
                foreach (Vector3 o in wins) if ((o - p.V(c)).magnitude < 10f) ok = false;
                foreach (Vector3 o in caves) if ((o - p.V(c)).magnitude < 7f) ok = false;
                foreach (Vector3 o in stumps) if ((o - p.V(c)).magnitude < 3f) ok = false;
                if (!ok || G_Pinch(p, c) || !G_Joined(p, c, 60)) continue;
                Put(p, window, c.x, c.z);
                wins.Add(p.V(c));
            }
            foreach (Vector3 cave in caves)
            {
                if (great == null) break;
                IntVec3 c = cave.ToIntVec3();
                if (c.x < 14 || c.z < 14 || c.x > p.W - 15 || c.z > p.H - 15 || !G_Room(p, great, c, 1)) continue;
                bool worked2 = false;
                foreach (IntVec3 o in GenRadial.RadialCellsAround(c, 5f, true))
                    if (o.InBounds(p.map) && o.GetEdifice(p.map) != null && !p.Solid(o)) { worked2 = true; break; }
                if (worked2 || !G_Joined(p, c, 60)) continue;
                PutBig(p, great, c);
                break;
            }
            // (round 580) the amber falls: here and there down the trench wall the old resin ran out of the stone once and
            // set as it ran, a frozen cascade of amber from the lip to the ledge, lit from inside, and below it, fanned out
            // across the floor the way a stream drops its gravel, the beads that broke off it, glowing in the silt. And at
            // the mouth of the gully up to the pickers' worked cave, the rope ladder they came down by, still hanging
            ThingDef fallD = F("AmberFall"), beadsD = F("AmberBeads"), ladderD = F("PickersLadder");
            List<Vector3> falls = new List<Vector3>();
            int wantF = Mathf.Max(2, Mathf.RoundToInt(p.Reach * 0.06f));
            for (int t = 0; t < 400 && fallD != null && beadsD != null && spine.Count > 0 && falls.Count < wantF; t++)
            {
                int i = Rand.Range(0, spine.Count);
                float sgn = Chance(0.5f) ? 1f : -1f;
                IntVec3 c = (spine[i] + side * (width[i] - Rand.Range(1f, 2.2f)) * sgn).ToIntVec3();
                if (!p.In(c) || c.DistanceToEdge(p.map) < 8 || p.Middle(c) || p.Solid(c) || gully.Contains(c) || c.GetEdifice(p.map) != null || c.InHorDistOf(p.mid, 20f)) continue;
                if (!Near(p, c, 1) || H_Near(p, c, 1) > 3) continue;
                bool ok = true;
                foreach (Vector3 o in falls) if ((o - p.V(c)).magnitude < 24f) ok = false;
                foreach (Vector3 o in wins) if ((o - p.V(c)).magnitude < 6f) ok = false;
                foreach (Vector3 o in caves) if ((o - p.V(c)).magnitude < 8f) ok = false;
                foreach (Vector3 o in mouths) if ((o - p.V(c)).magnitude < 5f) ok = false;
                if (!ok || G_Pinch(p, c) || !G_Joined(p, c, 60)) continue;
                Put(p, fallD, c.x, c.z);
                falls.Add(p.V(c));
                Vector3 inward = -side * sgn;
                int beads = Rand.RangeInclusive(3, 5);
                for (int k = 0; k < beads * 4 && beads > 0; k++)
                {
                    IntVec3 b = (p.V(c) + inward * Rand.Range(2.2f, 6.5f) + Vector3Utility.FromAngleFlat(Vector3Utility.AngleFlat(inward) + 90f) * Rand.Range(-3f, 3f)).ToIntVec3();
                    if (!p.In(b) || p.Middle(b) || p.Solid(b) || gully.Contains(b) || b.GetEdifice(p.map) != null || b.InHorDistOf(p.mid, 18f)) continue;
                    Put(p, beadsD, b.x, b.z); beads--;
                }
            }
            for (int k = 0; k < caves.Count && ladderD != null; k++)
            {
                if (!workedAt.Contains(caves[k])) continue;
                for (int t = 0; t < 12; t++)
                {
                    IntVec3 c = (mouths[k] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1.5f, 3.5f)).ToIntVec3();
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || gully.Contains(c) || c.GetEdifice(p.map) != null || !Near(p, c, 1) || G_Pinch(p, c) || !G_Joined(p, c, 60)) continue;
                    Put(p, ladderD, c.x, c.z);
                    break;
                }
            }
            G_FreeSlots(p);         // (round 484) two stones together sealed a nook on 2 of 24 maps
        }

        // ---------------------------------------------------------------- the aurora shelf
        // "The floor glows green in moving curtains, like the sky in the far north, and the water is colder than ice."
        // Long curtains of glowing silt across a dark floor, each a bright hem with rays hanging from it, fading; floes of
        // ice lying here and there; the aurora crystals along the hems; and off to one side a ring of standing stones.
        static void AuroraLayout(PitPlan p)
        {
            p.ownExtras = true;
            TerrainDef glow = p.hi, ice = G_T("OS_PitIceFloor", p.main);
            Perlin n = new Perlin(0.05, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            float rot = Rand.Range(-30f, 30f);
            Vector3 ax = Vector3Utility.FromAngleFlat(90f + rot), up = Vector3Utility.FromAngleFlat(rot);
            int count = 6;
            float[] w0 = new float[count], amp = new float[count], f1 = new float[count], f2 = new float[count], p1 = new float[count], p2 = new float[count], p3 = new float[count];
            for (int i = 0; i < count; i++)
            {
                w0[i] = -p.Reach * 0.95f + i * (p.Reach * 1.9f / (count - 1)) + Rand.Range(-6f, 6f);
                amp[i] = Rand.Range(6f, 13f); f1[i] = Rand.Range(0.02f, 0.04f); f2[i] = Rand.Range(0.06f, 0.1f);
                p1[i] = Rand.Range(0f, 6.3f); p2[i] = Rand.Range(0f, 6.3f); p3[i] = Rand.Range(0f, 6.3f);
            }
            foreach (IntVec3 c in p.map.AllCells)
            {
                Vector3 v = p.V(c) - p.MidV;
                float u = G_Dot(v, ax), w = G_Dot(v, up);
                p.Floor(c, (float)n.GetValue(c.x, 0, c.z) < -0.45f ? p.lo : p.main);
                for (int i = 0; i < count; i++)
                {
                    float wc = w0[i] + amp[i] * Mathf.Sin(u * f1[i] + p1[i]) + amp[i] * 0.35f * Mathf.Sin(u * f2[i] + p2[i]);
                    float dw = w - wc;
                    if (dw >= 0f && dw < 1.8f) { p.Floor(c, glow); if (dw < 0.6f && Chance(0.03f)) p.Slot(c); break; }
                    float len = 4f + 7f * (0.5f + 0.5f * Mathf.Sin(u * 0.21f + p3[i]));
                    if (dw < 0f && dw > -len && Mathf.Sin(u * 1.3f + Mathf.Sin(u * 0.11f + p3[i]) * 3f) > 0.05f && Chance((1f + dw / len) * 0.95f)) { p.Floor(c, glow); break; }
                }
            }
            List<IntVec3> ice_jars = new List<IntVec3>();
            List<Vector3> floes = new List<Vector3>(); List<float> floeR = new List<float>();
            for (int k = 0; k < 7; k++)
            {
                Vector3 at = PlaceSpot(p, 14, 20f);
                float fr = Rand.Range(3f, 6.5f);
                floes.Add(at); floeR.Add(fr);
                G_Blob(p, at, fr, 0.35f, delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, ice); });
                if (Chance(0.7f)) ice_jars.Add((at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 1.5f)).ToIntVec3());   // someone's jars of the glow, set out on the ice
            }
            Vector3 ring = p.MidV + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * p.Reach * 0.55f;
            p.Disc(ring, 3.5f, delegate(IntVec3 c) { p.Floor(c, glow); });
            // the watchers' ring: nine tally stones, scored with a notch for every night of lights
            for (int k = 0; k < 9; k++)
            {
                IntVec3 c = (ring + Vector3Utility.FromAngleFlat(k * 40f) * 6.5f).ToIntVec3();
                if (Free(p, c)) Put(p, F("TallyStone"), c.x, c.z);
                else p.Disc(p.V(c), 0.8f, delegate(IntVec3 q) { p.Rock(q); });
            }
            p.Slot(ring.ToIntVec3());
            foreach (IntVec3 c in ice_jars) Put(p, F("LightJars"), c.x, c.z);
            // (round 223) a seal keeping a breathing hole open in most of the floes; the watchers' sledges, one drawn up by
            // the ring and one or two left at the edges of floes
            ThingDef seal = F("SealHole"), sledge = F("WatchersSledge");
            for (int i = 0; i < floes.Count && seal != null; i++)
            {
                if (!Chance(0.7f)) continue;
                for (int t = 0; t < 8; t++)
                {
                    IntVec3 c = (floes[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0.5f, floeR[i] * 0.6f)).ToIntVec3();
                    if (!c.InBounds(p.map) || c.GetTerrain(p.map) != ice || !G_Room(p, seal, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, seal, c.x, c.z); break;
                }
            }
            int sledges = Rand.RangeInclusive(2, 3);
            for (int t = 0; t < 40 && sledge != null && sledges > 0; t++)
            {
                Vector3 at = t < 10 ? ring + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(9f, 12f)
                                    : floes[Rand.Range(0, floes.Count)] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(4f, 8f);
                IntVec3 c = at.ToIntVec3();
                if (!G_Room(p, sledge, c, 1) || !G_Joined(p, c, 60)) continue;
                PutBig(p, sledge, c); sledges--;
                if (t < 10) t = 9;   // one by the ring is enough; the rest go to the floes
            }
            // (round 257) the watchers' waymarks: stone figures with their arms out, stood up a long stride apart in lines that
            // come in from the edges of the shelf to the ring, so that anyone walking out under the lights can find it; the
            // lines keep off the hole
            ThingDef waymark = F("Waymark");
            List<Vector3> marks = new List<Vector3>();
            int lines = p.Reach > 85f ? 3 : 2;
            for (int t = 0; t < 30 && waymark != null && lines > 0; t++)
            {
                Vector3 dir = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)), side = new Vector3(-dir.z, 0f, dir.x);
                float far = 12f;
                bool clear = true;
                while (true)
                {
                    IntVec3 q = (ring + dir * (far + 1f)).ToIntVec3();
                    if (!q.InBounds(p.map) || q.DistanceToEdge(p.map) < 12) break;
                    if ((p.V(q) - p.MidV).magnitude < p.keep + 12f) clear = false;
                    far += 1f;
                }
                if (!clear || far < 40f) continue;
                bool apart = true;
                foreach (Vector3 o in marks) if ((o - (ring + dir * far)).magnitude < 30f) apart = false;
                if (!apart) continue;
                lines--;
                for (float u = far; u > 12f; u -= Rand.Range(13f, 16f))
                {
                    for (int k = 0; k < 4; k++)
                    {
                        IntVec3 c = (ring + dir * (u - k * 0.8f) + side * Rand.Range(-1.5f, 1.5f)).ToIntVec3();
                        if (!G_Room(p, waymark, c, 1) || !G_Joined(p, c, 60)) continue;
                        Put(p, waymark, c.x, c.z);
                        marks.Add(p.V(c));
                        break;
                    }
                }
            }
            // (round 228) ice hummocks out over the dark floor, come down off the floes and never melted
            ThingDef hummock = F("IceHummock");
            List<Vector3> hums = new List<Vector3>();
            int nhum = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < nhum * 8 && hummock != null && hums.Count < nhum; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 12f).ToIntVec3();
                Vector3 v = p.V(c);
                bool ok = (v - ring).magnitude > 10f;
                foreach (Vector3 o in hums) if ((o - v).magnitude < 9f) ok = false;
                if (!ok || !G_Room(p, hummock, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, hummock, c.x, c.z);
                hums.Add(v);
            }
            // (round 280) lichen grown thick on the dark floor between the curtains, where the lights fall on it all night
            // and nothing else grows: cushions of it in patches of two to four, and the bites out of them where something
            // comes to graze
            ThingDef lichen = F("LichenMat");
            List<Vector3> patches = new List<Vector3>();
            int npatch = Mathf.RoundToInt(p.Reach * 0.2f);
            for (int t = 0; t < npatch * 10 && lichen != null && patches.Count < npatch; t++)
            {
                Vector3 at = PlaceSpot(p, 8, 12f);
                IntVec3 c0 = at.ToIntVec3();
                if (!c0.InBounds(p.map) || c0.GetTerrain(p.map) == glow || (at - ring).magnitude < 12f) continue;
                bool ok = true;
                foreach (Vector3 o in patches) if ((o - at).magnitude < 12f) ok = false;
                if (!ok) continue;
                int want5 = Rand.RangeInclusive(2, 4), got = 0;
                List<Vector3> here = new List<Vector3>();
                for (int u = 0; u < 24 && got < want5; u++)
                {
                    IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 4f)).ToIntVec3();
                    bool ok2 = c.InBounds(p.map) && c.GetTerrain(p.map) != glow;
                    foreach (Vector3 o in here) if ((o - p.V(c)).magnitude < 1.9f) ok2 = false;
                    if (!ok2 || !G_Room(p, lichen, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, lichen, c.x, c.z);
                    here.Add(p.V(c)); got++;
                }
                if (got > 0) patches.Add(at);
            }
            G_End(p, 3f);
            // (round 302) eider colonies out on the dark floor: shallow hollows lined with the grey down the ducks pluck from
            // their own breasts, a few to a colony, some with the eggs in, some with the hen sitting tight, and some the
            // watchers have already been round and taken the down from; laid after the rim, so it cannot shut a nest in
            ThingDef eider = F("EiderNest");
            List<Vector3> colonies = new List<Vector3>();
            int ncol = Mathf.RoundToInt(p.Reach * 0.2f);
            for (int t = 0; t < ncol * 15 && eider != null && colonies.Count < ncol; t++)
            {
                Vector3 at = PlaceSpot(p, 10, 14f);
                IntVec3 c0 = at.ToIntVec3();
                if (!c0.InBounds(p.map) || c0.GetTerrain(p.map) == glow || c0.GetTerrain(p.map) == ice || (at - ring).magnitude < 14f) continue;
                bool ok = true;
                foreach (Vector3 o in colonies) if ((o - at).magnitude < 12f) ok = false;
                foreach (Vector3 o in patches) if ((o - at).magnitude < 6f) ok = false;
                if (!ok) continue;
                int want = Rand.RangeInclusive(3, 5), got = 0;
                List<Vector3> here = new List<Vector3>();
                for (int u = 0; u < 30 && got < want; u++)
                {
                    IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 5f)).ToIntVec3();
                    if (!c.InBounds(p.map) || c.GetTerrain(p.map) == glow || c.GetTerrain(p.map) == ice || p.Solid(c)) continue;
                    bool ok2 = true;
                    foreach (Vector3 o in here) if ((o - p.V(c)).magnitude < 2.4f) ok2 = false;
                    foreach (Vector3 o in hums) if ((o - p.V(c)).magnitude < 3f) ok2 = false;
                    if (!ok2 || !G_Room(p, eider, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, eider, c.x, c.z);
                    here.Add(p.V(c)); got++;
                }
                if (got > 0) colonies.Add(at);
            }
            // (round 322) cottongrass on the dark floor just under the hems of the curtains, where the light falls brightest:
            // tufts in loose drifts of three to six along the hem, the down on them holding the colours after the curtain
            // has moved on; off the ice, the ring and the nests
            ThingDef cotton = F("Cottongrass");
            List<Vector3> drifts = new List<Vector3>();
            int ndrift = Mathf.RoundToInt(p.Reach * 0.22f);
            for (int t = 0; t < ndrift * 20 && cotton != null && drifts.Count < ndrift; t++)
            {
                Vector3 at = PlaceSpot(p, 9, 13f);
                IntVec3 c0 = at.ToIntVec3();
                if (!c0.InBounds(p.map) || c0.GetTerrain(p.map) != p.main || (at - ring).magnitude < 12f) continue;
                bool hem = false;
                for (int dz = -4; dz <= 4 && !hem; dz++)
                    for (int dx = -4; dx <= 4 && !hem; dx++)
                    {
                        IntVec3 q = c0 + new IntVec3(dx, 0, dz);
                        if (q.InBounds(p.map) && q.GetTerrain(p.map) == glow) hem = true;
                    }
                if (!hem) continue;
                bool ok = true;
                foreach (Vector3 o in drifts) if ((o - at).magnitude < 11f) ok = false;
                foreach (Vector3 o in colonies) if ((o - at).magnitude < 7f) ok = false;
                foreach (Vector3 o in patches) if ((o - at).magnitude < 5f) ok = false;
                if (!ok) continue;
                int wantCg = Rand.RangeInclusive(3, 6), gotCg = 0;
                List<Vector3> tufts = new List<Vector3>();
                for (int u = 0; u < 36 && gotCg < wantCg; u++)
                {
                    IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 4.5f)).ToIntVec3();
                    if (!c.InBounds(p.map) || c.GetTerrain(p.map) != p.main || p.Solid(c)) continue;
                    bool ok2 = true;
                    foreach (Vector3 o in tufts) if ((o - p.V(c)).magnitude < 1.9f) ok2 = false;
                    if (!ok2 || !G_Room(p, cotton, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, cotton, c.x, c.z);
                    tufts.Add(p.V(c)); gotCg++;
                }
                if (gotCg > 0) drifts.Add(at);
            }
            // (round 373) the watchers' charts: out on the dark floor, the shape of a night's curtains scratched into the silt
            // with a stick, the folds hatched in, slate pebbles set along the lines and a row of notches for the nights;
            // thickest round the watchers' ring, flat, clear of everything that stands and of the other things on the floor
            ThingDef chart = F("WatchersChart");
            for (int z = 8; chart != null && z < p.H - 8; z += 11)
                for (int x = 8; x < p.W - 8; x += 11)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) != p.main || c.GetEdifice(p.map) != null) continue;
                    Vector3 v = p.V(c);
                    if ((v - p.MidV).magnitude < 14f || !Chance((v - ring).magnitude < 40f ? 0.7f : 0.45f)) continue;
                    bool ok = (v - ring).magnitude > 10f;
                    for (int i = 0; i < floes.Count && ok; i++) if ((floes[i] - v).magnitude < floeR[i] + 2f) ok = false;
                    foreach (Vector3 o in marks) if ((o - v).magnitude < 4f) ok = false;
                    foreach (Vector3 o in hums) if ((o - v).magnitude < 5f) ok = false;
                    foreach (Vector3 o in patches) if ((o - v).magnitude < 5f) ok = false;
                    foreach (Vector3 o in colonies) if ((o - v).magnitude < 6f) ok = false;
                    foreach (Vector3 o in drifts) if ((o - v).magnitude < 6f) ok = false;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 wq = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (p.In(wq) && wq.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, chart, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, chart, c.x, c.z);
                }
            // (round 402) the dark hollows of black grit were bare, and the wide dark silt between the curtains still thin:
            // frost flowers grown up out of the grit in the hollows, where the coldest water lies still; and out on the silt
            // the belugas' rubbing beds, gravel they drag themselves over to rub their old skin off; flat, off the floes and
            // the ring, clear of everything already down; laid last, so nothing before them moves
            ThingDef frostF = F("FrostFlowers"), rubbing = F("BelugaRubbings");
            for (int z = 7; z < p.H - 7; z += 6)
                for (int x = 7; x < p.W - 7; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    TerrainDef under = c.GetTerrain(p.map);
                    ThingDef what = under == p.lo ? frostF : under == p.main ? rubbing : null;
                    if (what == null || !Chance(what == frostF ? 0.5f : 0.3f)) continue;
                    Vector3 v = p.V(c);
                    if ((v - p.MidV).magnitude < 14f || (v - ring).magnitude < 10f) continue;
                    bool ok = true;
                    for (int i = 0; i < floes.Count && ok; i++) if ((floes[i] - v).magnitude < floeR[i] + 2f) ok = false;
                    foreach (Vector3 o in hums) if ((o - v).magnitude < 4f) ok = false;
                    foreach (Vector3 o in colonies) if ((o - v).magnitude < 5f) ok = false;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 wq = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (p.In(wq) && wq.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 489) still 0.07 bare: round the hole, where everything above keeps fourteen cells off, and round the
            // watchers' ring, and in strips across the open floor. The watchers' hides, laid flat where they lay on their
            // backs to watch, the hollow of a body pressed in each, a horn cup and a mitten left by them: round the hole
            // (it is the best place to watch from, with the whole sky open over it) and round the ring. And out on the
            // floor, off the ice, meltwater pools in the silt, shallow, holding the colours of the lights. Beside nothing
            // standing, on a step-4 grid
            ThingDef hideD = F("WatchersHides"), meltD = F("MeltPools");
            for (int sx = 6; sx < p.W - 6; sx += 4)
                for (int sz = 6; sz < p.H - 6; sz += 4)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-1, 1), 0, sz + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 6 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    TerrainDef under = c.GetTerrain(p.map);
                    if (under == ice) continue;
                    Vector3 v = p.V(c);
                    float dm = (v - p.MidV).magnitude, dr = (v - ring).magnitude;
                    ThingDef what = null;
                    if (dm > p.keep + 1.5f && dm < 16f) { if (Chance(0.5f)) what = hideD; }
                    else if (dr > 9f && dr < 15f) { if (Chance(0.4f)) what = hideD; }
                    else if (dr >= 15f && dm >= 16f) { if (Chance(under == glow ? 0.06f : 0.1f)) what = meltD; }
                    if (what == null) continue;
                    bool ok = true;
                    for (int i = 0; i < floes.Count && ok; i++) if ((floes[i] - v).magnitude < floeR[i] + 1f) ok = false;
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

        // ---------------------------------------------------------------- the brine vents
        // "The water is hot. Crusts of rust-red mineral ring vents in the floor that breathe out a shimmer, and the stone
        // is black." A rift runs across the layer beside the hole: a deep black floor between two broken scarps, and all
        // along it the chimneys of the vents, each in its apron of red crust, breathing; off the rift, fields of little
        // vents and geysers.
        static void VentsLayout(PitPlan p)
        {
            p.ownExtras = true;
            G_Quiet(p, 0.05f, 9f, -0.45f);
            TerrainDef crust = p.hi, deep = p.lo;
            float a = Rand.Range(0f, 180f);
            Vector3 dir = Vector3Utility.FromAngleFlat(a), side = Vector3Utility.FromAngleFlat(a + 90f);
            Vector3 o = p.MidV + side * Rand.Range(22f, 30f) * (Chance(0.5f) ? 1f : -1f);
            Perlin wob = new Perlin(0.04, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            float gapPh = Rand.Range(0f, 34f);
            foreach (IntVec3 c in p.map.AllCells)
            {
                Vector3 v = p.V(c) - o;
                float s = G_Dot(v, dir), x = Mathf.Abs(G_Dot(v, side) + (float)wob.GetValue(c.x, 0, c.z) * 4f);
                if (x < 4f) p.Floor(c, deep);
                else if (x < 8f) { if (Chance(0.35f)) p.Floor(c, crust); }
                else if (x < 10.5f && Mathf.Repeat(s + gapPh + (x > 9.5f ? 1f : 0f), 34f) > 6f) p.Rock(c);
            }
            ThingDef geyser = F("Geyser");
            // (round 150) the geysers' spots, filled in last, once every ring is down
            var spouts = new List<IntVec3>();
            // the chimneys along the rift
            for (float s = -p.Reach * 1.5f; s < p.Reach * 1.5f; s += Rand.Range(10f, 16f))
            {
                Vector3 at = o + dir * s + side * Rand.Range(-2f, 2f);
                if (!p.In(at.ToIntVec3()) || at.ToIntVec3().DistanceToEdge(p.map) < 8) continue;
                int n = Rand.RangeInclusive(1, 3);
                for (int i = 0; i < n; i++)
                {
                    Vector3 q = at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 2.5f);
                    Pad(p, q, 3.5f, crust);
                    p.Ring(q, 1.5f, 1, 1.5f, delegate(IntVec3 c) { p.Rock(c); });
                    p.Floor(q.ToIntVec3(), deep);
                }
                IntVec3 g = (at + side * Rand.Range(4f, 6f) * (Chance(0.5f) ? 1f : -1f)).ToIntVec3();
                if (Chance(0.5f)) spouts.Add(g);
            }
            // fields of little vents off the rift
            for (int k = 0; k < 5; k++)
            {
                Vector3 at = PlaceSpot(p, 14, 24f);
                if (Mathf.Abs(G_Dot(at - o, side)) < 18f) continue;
                for (int i = 0; i < Rand.RangeInclusive(5, 9); i++)
                {
                    Vector3 q = at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 9f);
                    Pad(p, q, Rand.Range(1.8f, 2.8f), crust);
                    if (Chance(0.55f)) spouts.Add(q.ToIntVec3());
                    else p.Ring(q, 1.2f, 1, 1.4f, delegate(IntVec3 c) { p.Rock(c); });
                }
            }
            foreach (IntVec3 g in spouts)
            {
                if (!p.In(g)) continue;
                int open = 0;
                foreach (IntVec3 d in GenAdj.CardinalDirections) if (p.In(g + d) && !p.Solid(g + d)) open++;
                if (open >= 2) Put(p, geyser, g.x, g.z);
            }
            // (round 211) where the cooks come: an egg basket let down on a rope into a hot crack on the rift's crust, the
            // pole leaned out over it, the eggs still to go in on a cloth beside. Lantern-lit at night.
            ThingDef eggs = F("EggBasket");
            int baskets = 0, want = Rand.RangeInclusive(2, 4);
            for (int t = 0; t < 300 && eggs != null && baskets < want; t++)
            {
                Vector3 at = o + dir * Rand.Range(-p.Reach * 1.2f, p.Reach * 1.2f) + side * Rand.Range(5f, 7.5f) * (Chance(0.5f) ? 1f : -1f);
                IntVec3 c = at.ToIntVec3();
                if (!p.In(c) || c.DistanceToEdge(p.map) < 8 || !G_Room(p, eggs, c, 1)) continue;
                Put(p, eggs, c.x, c.z);
                baskets++;
            }
            // (round 176) fields of dead chimneys out on the plains, where the vents were before the heat moved on
            ThingDef cold = F("ColdChimney"), fallen = F("FallenChimney");
            int fields = 0;
            for (int k = 0; k < 12 && fields < 4; k++)
            {
                Vector3 at = PlaceSpot(p, 16, 22f);
                if (Mathf.Abs(G_Dot(at - o, side)) < 24f) continue;
                fields++;
                int n = Rand.RangeInclusive(5, 9);
                for (int i = 0; i < n; i++)
                {
                    Vector3 q = at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 7f);
                    IntVec3 c = q.ToIntVec3();
                    if (!G_Room(p, cold, c, 1)) continue;
                    if (Chance(0.6f)) Pad(p, q, Rand.Range(1.2f, 2f), crust);
                    Put(p, cold, c.x, c.z);
                }
                for (int i = 0; i < 2; i++)
                {
                    IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(3f, 8f)).ToIntVec3();
                    if (Chance(0.75f) && G_Room(p, fallen, c, 1)) PutBig(p, fallen, c);
                }
            }
            // (round 234) tubeworm bushes rooted in the warm crust along both banks of the rift
            ThingDef worms = F("Tubeworms");
            List<Vector3> bushes = new List<Vector3>();
            int nbush = Mathf.RoundToInt(p.Reach * 0.25f);
            for (int t = 0; t < nbush * 10 && worms != null && bushes.Count < nbush; t++)
            {
                Vector3 at = o + dir * Rand.Range(-p.Reach * 1.4f, p.Reach * 1.4f) + side * Rand.Range(4.5f, 8.5f) * (Chance(0.5f) ? 1f : -1f);
                IntVec3 c = at.ToIntVec3();
                if (!p.In(c) || c.DistanceToEdge(p.map) < 8 || c.GetTerrain(p.map) == deep) continue;
                bool ok = true;
                foreach (Vector3 b2 in bushes) if ((b2 - at).magnitude < 7f) ok = false;
                if (!ok || !G_Room(p, worms, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, worms, c.x, c.z);
                bushes.Add(at);
            }
            // (round 248) lumps of sulphide ore out on the plains, broken off chimneys that grew and fell before the heat
            // moved on: brassy, sooty, the metal of the deep in them; never in the rift nor close by it
            ThingDef ore = F("SulphideLumps");
            List<Vector3> lumps = new List<Vector3>();
            int nlump = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < nlump * 8 && ore != null && lumps.Count < nlump; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 12f).ToIntVec3();
                if (Mathf.Abs(G_Dot(p.V(c) - o, side)) < 15f) continue;
                bool ok = true;
                foreach (Vector3 l in lumps) if ((l - p.V(c)).magnitude < 9f) ok = false;
                if (!ok || !G_Room(p, ore, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, ore, c.x, c.z);
                lumps.Add(p.V(c));
            }
            // (round 285) and furthest out on the plains, where no heat has come for longer than anything remembers, the
            // floor is strewn with nodules: black knobbly lumps that grew a ring of metal at a time round a grain of shell
            // or a shark's tooth, slower than anything else grows, half sunk in the silt
            ThingDef nod = F("NoduleField");
            List<Vector3> nods = new List<Vector3>();
            int nnod = Mathf.RoundToInt(p.Reach * 0.35f);
            for (int t = 0; t < nnod * 10 && nod != null && nods.Count < nnod; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 10f).ToIntVec3();
                Vector3 v = p.V(c);
                if (Mathf.Abs(G_Dot(v - o, side)) < 26f) continue;
                bool ok = true;
                foreach (Vector3 l in nods) if ((l - v).magnitude < 8f) ok = false;
                foreach (Vector3 l in lumps) if ((l - v).magnitude < 4f) ok = false;
                if (!ok || !G_Room(p, nod, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, nod, c.x, c.z);
                nods.Add(v);
            }
            G_End(p, 4f);
            G_TidyWith(p, 80, new List<ThingDef> { worms, ore, nod, cold });                              // the rim can close a corner off
            // (round 317) the cooks' other way: a supper buried in the hot crust to cook under wet sacking, on the crust by
            // the rift or out in the little fields of vents, clear of the geysers and the tubeworm bushes
            ThingDef supper = F("BuriedSupper");
            List<Vector3> suppers = new List<Vector3>();
            int nsup = Mathf.RoundToInt(p.Reach * 0.09f);
            for (int t = 0; t < nsup * 250 && supper != null && suppers.Count < nsup; t++)
            {
                IntVec3 c = new IntVec3(Rand.Range(10, p.W - 10), 0, Rand.Range(10, p.H - 10));
                if (!p.In(c) || p.Middle(c) || c.GetTerrain(p.map) != crust) continue;
                Vector3 v = p.V(c);
                bool ok = true;
                foreach (Vector3 q in suppers) if ((q - v).magnitude < 14f) ok = false;
                foreach (Vector3 q in bushes) if ((q - v).magnitude < 3.5f) ok = false;
                foreach (IntVec3 q in spouts) if (q.InHorDistOf(c, 3f)) ok = false;
                if (!ok || !G_Room(p, supper, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, supper, c.x, c.z);
                suppers.Add(v);
            }
            // (round 324) where the rift once overflowed: lobes of pillow lava run out sideways onto the plain, a heap at
            // the rift's shoulder and then a line of them going off across the silt the way the melt crawled; between the
            // banks and the fields of ore, clear of the chimney fields, the hole and everything already down
            ThingDef pillows = F("PillowLava");
            List<Vector3> flows = new List<Vector3>();
            int nflow = Mathf.RoundToInt(p.Reach * 0.12f);
            for (int t = 0; t < nflow * 30 && pillows != null && flows.Count < nflow; t++)
            {
                float sgn = Chance(0.5f) ? 1f : -1f;
                Vector3 start = o + dir * Rand.Range(-p.Reach * 1.3f, p.Reach * 1.3f) + side * sgn * Rand.Range(12f, 14f);
                if (!p.In(start.ToIntVec3()) || start.ToIntVec3().DistanceToEdge(p.map) < 10) continue;
                bool apart = true;
                foreach (Vector3 q in flows) if ((q - start).magnitude < 16f) apart = false;
                if (!apart) continue;
                Vector3 run = (side * sgn + dir * Rand.Range(-0.4f, 0.4f)).normalized;
                int wantPl = Rand.RangeInclusive(3, 6), gotPl = 0;
                Vector3 at = start;
                for (int u = 0; u < wantPl * 4 && gotPl < wantPl; u++)
                {
                    IntVec3 c = (at + new Vector3(Rand.Range(-1f, 1f), 0f, Rand.Range(-1f, 1f))).ToIntVec3();
                    at += run * Rand.Range(2.2f, 3.2f);
                    run = (run + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * 0.25f).normalized;
                    if (!p.In(c) || p.Middle(c) || c.DistanceToEdge(p.map) < 8 || c.GetTerrain(p.map) == crust || c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    foreach (Vector3 q in lumps) if ((q - v).magnitude < 3f) ok = false;
                    foreach (Vector3 q in nods) if ((q - v).magnitude < 3f) ok = false;
                    foreach (IntVec3 q in spouts) if (q.InHorDistOf(c, 4f)) ok = false;
                    if (!ok || !G_Room(p, pillows, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, pillows, c.x, c.z);
                    gotPl++;
                }
                if (gotPl > 0) flows.Add(start);
            }
            // (round 368) the silt plains either side of the rift were bare: pools of molten sulphur welled up through it,
            // black in the middle and skinned over yellow, out on the plain away from the rift's banks; clear of the hole,
            // the ore fields, the suppers, the geysers and the pillow lava's flows
            ThingDef sulph = F("SulphurPool");
            List<Vector3> pools = new List<Vector3>();
            for (int z = 8; sulph != null && z < p.H - 8; z += 11)
                for (int x = 8; x < p.W - 8; x += 11)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) == crust || c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    Vector3 v = p.V(c);
                    if (Mathf.Abs(G_Dot(v - o, side)) < 17f) continue;
                    if (!Chance(0.55f)) continue;
                    bool ok = true;
                    foreach (Vector3 q in pools) if ((q - v).magnitude < 7f) { ok = false; break; }
                    foreach (Vector3 q in lumps) if ((q - v).magnitude < 4f) ok = false;
                    foreach (Vector3 q in nods) if ((q - v).magnitude < 4f) ok = false;
                    foreach (Vector3 q in suppers) if ((q - v).magnitude < 5f) ok = false;
                    foreach (Vector3 q in flows) if ((q - v).magnitude < 8f) ok = false;
                    foreach (IntVec3 q in spouts) if (q.InHorDistOf(c, 5f)) ok = false;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, sulph, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, sulph, c.x, c.z);
                    pools.Add(v);
                }
            // (round 422) the black silt away from the chimneys was still bare: near the rift, swarms of the pale vent shrimp
            // grazing the warm silt, each with the bright patch on its back where its eyes should be; further out, and on
            // the deep patches, vent snow, the white flakes of the rift's bacteria blown out of the chimneys and settling
            // like snowfall. Never on the crust or in the rift, nor by the hole, nor beside anything standing
            ThingDef shrimpD = F("VentShrimp"), snowD = F("VentSnow");
            for (int sx = 7; shrimpD != null && snowD != null && sx < p.W - 7; sx += 6)
                for (int sz = 7; sz < p.H - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    float off = Mathf.Abs(G_Dot(p.V(c) - o, side));
                    if (off < 13f) continue;
                    ThingDef what;
                    if (tf == p.main) { bool nearRift = off < 32f; if (!Chance(nearRift ? 0.45f : 0.4f)) continue; what = nearRift ? shrimpD : snowD; }
                    else if (tf == deep) { if (!Chance(0.35f)) continue; what = snowD; }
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
            // (round 519) the plains still had bare stretches between the snow and the pools: near the rift, clumps of vent
            // mussels packed among the bacteria's white threads; further out, where only a little warm water seeps, soft
            // rust-orange mats of iron bacteria, on the black silt and the deep patches alike; and here and there out on
            // the plain, somebody's survey of the vents long ago, a banded steel probe stuck in the silt with its box and
            // cable. Never on the crust or in the rift, nor by the hole, nor beside anything standing, and only where
            // little else lies near
            ThingDef musselD = F("VentMussels"), rustD = F("RustMats"), probeD = F("SurveyProbes");
            int probes = 0;
            for (int sx = 7; musselD != null && rustD != null && probeD != null && sx < p.W - 7; sx += 4)
                for (int sz = 7; sz < p.H - 7; sz += 4)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-1, 1), 0, sz + Rand.RangeInclusive(-1, 1));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    if (tf != p.main && tf != deep) continue;
                    float off = Mathf.Abs(G_Dot(p.V(c) - o, side));
                    if (off < 13f) continue;
                    if (!Chance(0.35f)) continue;
                    ThingDef what;
                    if (tf == p.main && off < 36f) what = musselD;
                    else if (tf == p.main && probes < 7 && off > 40f && Chance(0.12f)) what = probeD;
                    else what = rustD;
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
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                    if (what == probeD) probes++;
                }
        }

        // ---------------------------------------------------------------- the lava gardens
        // "Black glass and glowing cracks; rock that is still deciding whether to be liquid." A floor of black glass
        // crazed all over into plates by glowing cooling cracks; a vent cone off to one side with a lake of fire in it
        // and crust floating; flows running out from it in glowing rivers, rafts of crust on them, columns of basalt
        // along their banks; heaps of pillow lava; and lava tubes, their roofs fallen in here and there.
        static void LavaLayout(PitPlan p)
        {
            p.ownExtras = true;
            TerrainDef glass = p.main, ember = p.hi, deep = p.lo;
            // the cooling cracks: the edges of plates round scattered seeds
            int sp = 13, gw = p.W / sp + 2, gh = p.H / sp + 2;
            Vector3[] seeds = new Vector3[gw * gh];
            for (int j = 0; j < gh; j++) for (int i = 0; i < gw; i++) seeds[j * gw + i] = new Vector3((i + Rand.Range(0.15f, 0.85f)) * sp, 0f, (j + Rand.Range(0.15f, 0.85f)) * sp);
            Perlin n = new Perlin(0.05, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            foreach (IntVec3 c in p.map.AllCells)
            {
                Vector3 v = p.V(c);
                int gi = Mathf.FloorToInt(v.x / sp), gj = Mathf.FloorToInt(v.z / sp);
                float d1 = 1e9f, d2 = 1e9f;
                for (int dj = -1; dj <= 1; dj++)
                    for (int di = -1; di <= 1; di++)
                    {
                        int i = gi + di, j = gj + dj;
                        if (i < 0 || j < 0 || i >= gw || j >= gh) continue;
                        float d = (seeds[j * gw + i] - v).magnitude;
                        if (d < d1) { d2 = d1; d1 = d; } else if (d < d2) d2 = d;
                    }
                float nv = (float)n.GetValue(c.x, 0, c.z);
                p.Floor(c, d2 - d1 < 0.7f + nv * 0.35f ? ember : nv < -0.5f ? deep : glass);
            }
            // the cone and its lake
            Vector3 cone = p.MidV + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * p.Reach * 0.5f;
            p.Disc(cone, 8.5f, delegate(IntVec3 c) { p.Floor(c, ember); });
            for (int k = 0; k < 4; k++) G_Blob(p, cone + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1f, 5f), Rand.Range(1f, 2f), 0.3f, delegate(IntVec3 c) { p.Floor(c, glass); });
            p.Ring(cone, 10f, 2, 4f, delegate(IntVec3 c) { p.Disc(p.V(c), 1.1f, delegate(IntVec3 q) { p.Rock(q); }); });
            // the flows
            for (int f = 0; f < 4; f++)
            {
                float h = (cone - p.MidV).AngleFlat() + Rand.Range(-110f, 110f);
                Vector3 at = cone + Vector3Utility.FromAngleFlat(h) * 11f;
                float w = Rand.Range(4.5f, 7.5f);
                for (int s = 0; s < 220; s++)
                {
                    h += Rand.Range(-9f, 9f);
                    at += Vector3Utility.FromAngleFlat(h) * 0.9f;
                    if (!p.In(at.ToIntVec3())) break;
                    if ((at - p.MidV).magnitude < 15f) { h += 25f; continue; }
                    float ww = w * Rand.Range(0.85f, 1.15f);
                    p.Disc(at, ww / 2f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, ember); });
                    if (s % 7 == 0 && Chance(0.45f)) p.Disc(at + Vector3Utility.FromAngleFlat(h + 90f) * Rand.Range(-1f, 1f), ww * 0.22f, delegate(IntVec3 c) { p.Floor(c, glass); });
                    if (s % 2 == 0)
                        foreach (float sg in new[] { -1f, 1f })
                        {
                            IntVec3 b = (at + Vector3Utility.FromAngleFlat(h + 90f) * sg * (ww / 2f + 1.2f)).ToIntVec3();
                            if (Chance(0.25f)) p.Rock(b);
                            else if (Chance(0.06f)) p.Slot(b);
                        }
                    if (Chance(0.004f)) { float nh = h + Rand.Range(30f, 60f) * (Chance(0.5f) ? 1f : -1f); h = nh; }
                }
            }
            // pillow lava
            for (int k = 0; k < 7; k++)
            {
                Vector3 at = PlaceSpot(p, 12, 20f);
                for (int i = 0; i < Rand.RangeInclusive(6, 12); i++) p.Disc(at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 5f), Rand.Range(0.7f, 1.3f), delegate(IntVec3 c) { p.Rock(c); });
            }
            // lava tubes, roofs fallen in here and there
            List<Vector3[]> tubes = new List<Vector3[]>();      // (round 601) kept for the lavacicles; no Rand of its own
            for (int k = 0; k < 3; k++)
            {
                Vector3 a = PlaceSpot(p, 20, 22f), d = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)), sd = new Vector3(d.z, 0f, -d.x);
                float len = Rand.Range(20f, 32f);
                tubes.Add(new Vector3[] { a, d, sd, new Vector3(len, 0f, 0f) });
                Strip(p, a, a + d * len, 3.5f, deep);
                for (float u = 0f; u < len; u += 1f)
                {
                    if (Mathf.Repeat(u, 9f) < 2f) continue;
                    p.Rock((a + d * u + sd * 2.6f).ToIntVec3()); p.Rock((a + d * u - sd * 2.6f).ToIntVec3());
                }
            }
            // (round 177) the cone's thrown rocks, lying in their ash craters round it, thicker near the cone
            ThingDef bomb = F("VolcanicBomb"), pot = F("CrackPot");
            int thrown = Rand.RangeInclusive(9, 14);
            for (int k = 0; k < thrown * 3 && thrown > 0; k++)
            {
                IntVec3 c = (cone + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (13f + Mathf.Pow(Rand.Value, 1.6f) * 26f)).ToIntVec3();
                if (!G_Room(p, bomb, c, 1)) continue;
                Put(p, bomb, c.x, c.z);
                thrown--;
            }
            // and two or three pots of eggs left boiling on the hot cracks, away from the cone
            int pots = Rand.RangeInclusive(2, 3);
            List<Vector3> potAt = new List<Vector3>();
            for (int k = 0; k < 40 && pots > 0; k++)
            {
                IntVec3 c = PlaceSpot(p, 12, 18f).ToIntVec3();
                if ((p.V(c) - cone).magnitude < 22f) continue;
                for (int t = 0; t < 30; t++)
                {
                    IntVec3 q = c + new IntVec3(Rand.RangeInclusive(-5, 5), 0, Rand.RangeInclusive(-5, 5));
                    if (!q.InBounds(p.map) || q.GetTerrain(p.map) != ember || !G_Room(p, pot, q, 1)) continue;
                    Put(p, pot, q.x, q.z);
                    potAt.Add(p.V(q));
                    pots--;
                    break;
                }
            }
            // (round 233) hornitos spat up over cracks out on the black glass, away from the cone and off the flows
            ThingDef hornito = F("Hornito");
            List<Vector3> horns = new List<Vector3>();
            int nhorn = Mathf.RoundToInt(p.Reach * 0.25f);
            for (int t = 0; t < nhorn * 8 && hornito != null && horns.Count < nhorn; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 14f).ToIntVec3();
                Vector3 v = p.V(c);
                if (!c.InBounds(p.map) || c.GetTerrain(p.map) == ember || (v - cone).magnitude < 16f) continue;
                bool ok = true;
                foreach (Vector3 o in horns) if ((o - v).magnitude < 9f) ok = false;
                if (!ok || !G_Room(p, hornito, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, hornito, c.x, c.z);
                horns.Add(v);
            }
            // (round 268) the cooks who boil their eggs on the cracks smoke their fish over them too: a rack or two of
            // split fish hung over the hot crack by each pot, and more racks out along the cracks on their own, at the
            // crack's edge where the heat is gentle, never on the cone's flows near the cone
            ThingDef rack = F("SmokeRack");
            List<Vector3> racks = new List<Vector3>();
            int nrack = Mathf.RoundToInt(p.Reach * 0.16f) + potAt.Count * 2;
            for (int t = 0; t < nrack * 30 && rack != null && racks.Count < nrack; t++)
            {
                bool byPot = racks.Count < potAt.Count * 2 && t < potAt.Count * 60;
                IntVec3 c = byPot
                    ? (potAt[racks.Count % potAt.Count] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(2.5f, 6f)).ToIntVec3()
                    : PlaceSpot(p, 8, 12f).ToIntVec3();
                if (!c.InBounds(p.map) || c.GetTerrain(p.map) != ember || p.Solid(c)) continue;
                Vector3 v = p.V(c);
                if ((v - cone).magnitude < 22f) continue;
                bool edge = false;
                for (int dx = -2; dx <= 2 && !edge; dx++)
                    for (int dz = -2; dz <= 2 && !edge; dz++) { IntVec3 q = c + new IntVec3(dx, 0, dz); if (q.InBounds(p.map) && q.GetTerrain(p.map) != ember) edge = true; }
                if (!edge) continue;
                bool ok = true;
                foreach (Vector3 o in racks) if ((o - v).magnitude < (byPot ? 2.5f : 10f)) ok = false;
                foreach (Vector3 o in horns) if ((o - v).magnitude < 4f) ok = false;
                if (!byPot) foreach (Vector3 o in potAt) if ((o - v).magnitude < 10f) ok = false;
                if (!ok || !G_Room(p, rack, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, rack, c.x, c.z);
                racks.Add(v);
            }
            // (round 294) and where the flows went through a wood: groves of lava-tree moulds, the hollow stumps of
            // rock the melt set round each trunk before the tree burned out of it, standing out on the black glass
            // in their old spacing, some fallen, away from the cone and off the hot cracks and the deeps
            ThingDef mould = F("LavaTree");
            List<Vector3> groves = new List<Vector3>();
            int ngrove = Mathf.Max(2, Mathf.RoundToInt(p.Reach * 0.1f));
            for (int t = 0; t < ngrove * 20 && mould != null && groves.Count < ngrove; t++)
            {
                IntVec3 c = PlaceSpot(p, 12, 18f).ToIntVec3();
                Vector3 v = p.V(c);
                if (!c.InBounds(p.map) || c.GetTerrain(p.map) != glass || (v - cone).magnitude < 24f) continue;
                bool ok = true;
                foreach (Vector3 o in groves) if ((o - v).magnitude < 16f) ok = false;
                foreach (Vector3 o in horns) if ((o - v).magnitude < 7f) ok = false;
                foreach (Vector3 o in potAt) if ((o - v).magnitude < 10f) ok = false;
                if (!ok) continue;
                groves.Add(v);
                List<Vector3> trunks = new List<Vector3>();
                int ntrunk = Rand.RangeInclusive(4, 8);
                for (int k = 0; k < ntrunk * 6 && trunks.Count < ntrunk; k++)
                {
                    Vector3 qv0 = v + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 7.5f);
                    IntVec3 q = qv0.ToIntVec3();
                    if (!q.InBounds(p.map) || q.GetTerrain(p.map) != glass || p.Solid(q)) continue;
                    Vector3 qv = p.V(q);
                    bool qok = true;
                    foreach (Vector3 o in trunks) if ((o - qv).magnitude < 2.6f) qok = false;
                    foreach (Vector3 o in racks) if ((o - qv).magnitude < 3f) qok = false;
                    foreach (Vector3 o in horns) if ((o - qv).magnitude < 3f) qok = false;
                    if (!qok || !G_Room(p, mould, q, 1) || !G_Joined(p, q, 60)) continue;
                    Put(p, mould, q.x, q.z);
                    trunks.Add(qv);
                }
            }
            G_End(p, 4f);
            // the glass shards go into the slots after all this: give up any slot where a shard would close off the cell beside it
            for (int i = p.slots.Count - 1; i >= 0; i--) if (G_Pinch(p, p.slots[i])) p.slots.RemoveAt(i);
            // (round 318) downwind of the cone, the glass hair the wind spins off the fire lake's spray: drifts of it across
            // the black glass in a widening fan, thickest near the cone, clear of the hornitos, the racks and the groves
            ThingDef hair = F("GlassHair");
            Vector3 wind = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)), wside = new Vector3(-wind.z, 0f, wind.x);
            List<Vector3> hairs = new List<Vector3>();
            int nhair = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < nhair * 20 && hair != null && hairs.Count < nhair; t++)
            {
                float far = 14f + Mathf.Pow(Rand.Value, 1.4f) * p.Reach * 1.1f;
                Vector3 gH = cone + wind * far + wside * Rand.Range(-1f, 1f) * (6f + far * 0.45f);
                IntVec3 cq = gH.ToIntVec3();
                if (!p.In(cq) || p.Middle(cq) || cq.GetTerrain(p.map) != glass) continue;
                bool ok = true;
                foreach (Vector3 q in hairs) if ((q - gH).magnitude < 7f) ok = false;
                foreach (Vector3 q in horns) if ((q - gH).magnitude < 3f) ok = false;
                foreach (Vector3 q in racks) if ((q - gH).magnitude < 3f) ok = false;
                foreach (Vector3 q in groves) if ((q - gH).magnitude < 5f) ok = false;
                if (!ok || !G_Room(p, hair, cq, 1) || !G_Joined(p, cq, 60)) continue;
                Put(p, hair, cq.x, cq.z);
                hairs.Add(gH);
            }
            // (round 378) lava ropes: out on the black glass, where a flow's skin cooled while the lava under it still
            // moved and was dragged into folds like coiled rope, every fold bowed the way it went; clear of the cone, the
            // hornitos, the racks, the groves, the glass hair and the thrown rocks' craters
            ThingDef ropes = F("LavaRopes");
            for (int z = 8; ropes != null && z < p.H - 8; z += 10)
                for (int x = 8; x < p.W - 8; x += 10)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) != glass || c.GetEdifice(p.map) != null) continue;
                    Vector3 v = p.V(c);
                    if ((v - p.MidV).magnitude < 14f || (v - cone).magnitude < 14f || !Chance(0.55f)) continue;
                    bool ok = true;
                    foreach (Vector3 q in horns) if ((q - v).magnitude < 4f) ok = false;
                    foreach (Vector3 q in racks) if ((q - v).magnitude < 4f) ok = false;
                    foreach (Vector3 q in groves) if ((q - v).magnitude < 6f) ok = false;
                    foreach (Vector3 q in hairs) if ((q - v).magnitude < 4f) ok = false;
                    foreach (Vector3 q in potAt) if ((q - v).magnitude < 3f) ok = false;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 wq = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (p.In(wq) && wq.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, ropes, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, ropes, c.x, c.z);
                }
            // (round 434) the plates between the ropes were still a fifth bare: Pele's tears on the black glass, drops of
            // the fountain that froze in the air and fell as glass, and grey ash drifted into the dark hollows; clear of
            // the middle, the cone and its lake, and everything already standing
            ThingDef tearsDef = F("PeleTears"), ashDef = F("AshDrifts");
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    Vector3 v = p.V(c);
                    if (c.InHorDistOf(p.mid, p.keep + 6f) || (v - cone).magnitude < 14f) continue;
                    TerrainDef ter = c.GetTerrain(p.map);
                    ThingDef what = null;
                    if (ter == glass) { if (Chance(0.4f)) what = tearsDef; }
                    else if (ter == deep) { if (Chance(0.5f)) what = ashDef; }
                    if (what == null) continue;
                    bool ok = true;
                    foreach (Vector3 q in potAt) if ((q - v).magnitude < 3f) ok = false;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 601) nothing stood on the fire itself, nor at the cone's lip, nor in the tubes. Now: crust rafts, slabs
            // of black skin riding the glowing rivers and the fire lake, only where the glow runs wide all round them, at
            // least 6 apart; fumaroles round the cone's flank, steaming cracks crusted lemon-yellow with sulphur, 11 to 16
            // out from the cone, at least 5 apart; and lavacicles down the floors of the lava tubes, the drips off the roof
            // set in little stacked mounds, every 4 or so along each tube. All flat, so nothing is shut.
            ThingDef raftD = F("CrustRafts"), fumD = F("Fumaroles"), cicleD = F("Lavacicles");
            List<Vector3> rafts = new List<Vector3>();
            int nraft = Mathf.RoundToInt(p.Reach * 0.12f) + 2;
            for (int t = 0; raftD != null && t < nraft * 60 && rafts.Count < nraft; t++)
            {
                IntVec3 c = t < 30 && rafts.Count < 3
                    ? (cone + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 6f)).ToIntVec3()
                    : new IntVec3(Rand.RangeInclusive(8, p.W - 9), 0, Rand.RangeInclusive(8, p.H - 9));
                if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || c.InHorDistOf(p.mid, p.keep + 6f) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                bool ok = true;
                for (int dx = -2; dx <= 2 && ok; dx++)
                    for (int dz = -2; dz <= 2 && ok; dz++)
                    {
                        IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                        if (!q.InBounds(p.map) || q.GetTerrain(p.map) != ember || q.GetEdifice(p.map) != null) ok = false;
                    }
                Vector3 v = p.V(c);
                foreach (Vector3 o in rafts) if ((o - v).magnitude < 6f) ok = false;
                if (!ok || !G_Room(p, raftD, c, 0) || !G_Joined(p, c, 60)) continue;
                Put(p, raftD, c.x, c.z);
                rafts.Add(v);
            }
            List<Vector3> fums = new List<Vector3>();
            int nfum = Rand.RangeInclusive(4, 7);
            for (int t = 0; fumD != null && t < nfum * 40 && fums.Count < nfum; t++)
            {
                IntVec3 c = (cone + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(11f, 16f)).ToIntVec3();
                if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                Vector3 v = p.V(c);
                bool ok = true;
                foreach (Vector3 o in fums) if ((o - v).magnitude < 5f) ok = false;
                for (int dx = -1; dx <= 1 && ok; dx++)
                    for (int dz = -1; dz <= 1 && ok; dz++)
                    {
                        IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                        if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                    }
                if (!ok || !G_Room(p, fumD, c, 0) || !G_Joined(p, c, 60)) continue;
                Put(p, fumD, c.x, c.z);
                fums.Add(v);
            }
            for (int k = 0; cicleD != null && k < tubes.Count; k++)
            {
                Vector3 ta = tubes[k][0], td = tubes[k][1], tsd = tubes[k][2];
                float tlen = tubes[k][3].x;
                for (float u = 2f + Rand.Range(0f, 2f); u < tlen - 2f; u += Rand.Range(3.5f, 5f))
                {
                    if (!Chance(0.6f)) continue;
                    IntVec3 c = (ta + td * u + tsd * Rand.Range(-0.8f, 0.8f)).ToIntVec3();
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || c.GetTerrain(p.map) != deep) continue;
                    if (!G_Room(p, cicleD, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, cicleD, c.x, c.z);
                }
            }
        }

        // ---------------------------------------------------------------- the tar pits
        // "Pools of black tar that seep up from below and hold on to whatever steps in, ringed with the bones of what
        // did." Pits of tar of every size, each in a crust of dry shingle, joined by thin seeps; little bubbles of tar
        // coming up all round them; the bones (tar bones, the features) round their rims; and in the great pit a whole
        // beast going down, its spine and ribs and skull still standing out of the tar.
        static void TarLayout(PitPlan p)
        {
            p.ownExtras = true;
            G_Quiet(p, 0.05f, 0.4f, -0.5f);
            TerrainDef tar = p.pool ?? G_T("OS_PitTar", p.lo);
            List<Vector3> pits = new List<Vector3>(); List<float> radii = new List<float>();
            Vector3 great = p.MidV + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * p.Reach * Rand.Range(0.38f, 0.5f);
            pits.Add(great); radii.Add(13f);
            for (int t = 0; t < 150 && pits.Count < 18; t++)
            {
                Vector3 at = PlaceSpot(p, 14, 18f);
                float r = Rand.Range(4f, 10f);
                bool clash = (at - p.MidV).magnitude < r + 15f;
                for (int i = 0; i < pits.Count; i++) if ((pits[i] - at).magnitude < radii[i] + r + 7f) clash = true;
                if (clash) continue;
                pits.Add(at); radii.Add(r);
            }
            for (int i = 0; i < pits.Count; i++) G_Blob(p, pits[i], radii[i] + 2.5f, 0.2f, delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, p.hi); });
            // seeps from each pit to its nearest neighbour
            for (int i = 0; i < pits.Count; i++)
            {
                int best = -1; float bd = 1e9f;
                for (int j = 0; j < pits.Count; j++) if (j != i && (pits[j] - pits[i]).magnitude < bd) { bd = (pits[j] - pits[i]).magnitude; best = j; }
                if (best < 0 || bd > 70f || !Chance(0.7f)) continue;
                Vector3 a = pits[i], b = pits[best], mid = (a + b) / 2f + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * bd * 0.15f;
                Strip(p, a, mid, 1.3f, tar); Strip(p, mid, b, 1.3f, tar);
            }
            for (int i = 0; i < pits.Count; i++)
            {
                G_Blob(p, pits[i], radii[i], 0.3f, delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, tar); });
                p.Ring(pits[i], radii[i] + 1.3f, 0, 0f, delegate(IntVec3 c) { if (Chance(0.3f)) p.Slot(c); });
                for (int k = 0; k < (int)(radii[i] * 1.5f); k++) Pad(p, pits[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (radii[i] + Rand.Range(2f, 6f)), 0.7f, tar);
            }
            // the beast going down in the great pit
            {
                float h = Rand.Range(0f, 360f);
                Vector3 d = Vector3Utility.FromAngleFlat(h), sd = Vector3Utility.FromAngleFlat(h + 90f);
                Vector3 tail = great - d * 8f;
                for (float u = 0f; u <= 13f; u += 1.6f)
                {
                    Vector3 v = tail + d * u;
                    p.Rock(v.ToIntVec3());
                    if (u > 2f && u < 11f) for (int s = -1; s <= 1; s += 2) for (float k = 1.5f; k < 4f; k += 1f) if (Chance(0.8f)) p.Rock((v + sd * s * k - d * k * 0.3f).ToIntVec3());
                }
                p.Ring(tail + d * 15.5f, 1.8f, 1, 1.5f, delegate(IntVec3 c) { p.Rock(c); });
            }
            // (round 178) the skimmers' pitch barrels on the rims of a few pits, and a beast's tusks standing out of the edge
            // of one or two of the others
            ThingDef barrels = F("PitchBarrels"), tusks = F("TarTusks");
            List<int> order = new List<int>();
            for (int i = 1; i < pits.Count; i++) order.Add(i);
            order.Shuffle();
            int nb = Rand.RangeInclusive(3, 5), nt = Rand.RangeInclusive(1, 2);
            foreach (int i in order)
            {
                bool tuskHere = nt > 0 && radii[i] > 5f && Chance(0.5f);
                for (int t = 0; t < 12; t++)
                {
                    float h = Rand.Range(0f, 360f);
                    if (tuskHere)
                    {
                        IntVec3 c = (pits[i] + Vector3Utility.FromAngleFlat(h) * (radii[i] - 0.5f)).ToIntVec3();
                        if (!G_Room(p, tusks, c, 1)) continue;
                        PutBig(p, tusks, c); nt--; break;
                    }
                    if (nb <= 0) break;
                    IntVec3 b2 = (pits[i] + Vector3Utility.FromAngleFlat(h) * (radii[i] + 2.6f)).ToIntVec3();
                    if (!G_Room(p, barrels, b2, 1)) continue;
                    Put(p, barrels, b2.x, b2.z); nb--; break;
                }
            }
            // (round 220) the skimmers' camp out on the bare flat between the pits, as far from any tar as can be found:
            // a floor of boards, the pitch kettle on its fire in the middle, the lean-to and a barrel or two to the sides,
            // and a boardwalk out to the rim of the nearest pit
            ThingDef kettle = F("PitchKettle"), shelter = F("SkimmersShelter");
            TerrainDef planks = G_T("WoodPlankFloor", p.main);
            List<Vector3> camps = new List<Vector3>();
            int ncamp = p.Reach > 85f ? 2 : 1;
            for (int t = 0; t < 120 && kettle != null && camps.Count < ncamp; t++)
            {
                Vector3 best = Vector3.zero; float bestFree = -1f;
                for (int k = 0; k < 40; k++)
                {
                    Vector3 at = PlaceSpot(p, 16, 20f);
                    float free = 1e9f;
                    for (int i = 0; i < pits.Count; i++) free = Mathf.Min(free, (pits[i] - at).magnitude - radii[i]);
                    bool near = false;
                    foreach (Vector3 o in camps) if ((o - at).magnitude < 45f) near = true;
                    if (!near && free > bestFree) { bestFree = free; best = at; }
                }
                if (bestFree < 9f) continue;
                IntVec3 kc = best.ToIntVec3();
                if (!G_Room(p, kettle, kc, 3) || !G_Joined(p, kc, 60)) continue;
                camps.Add(best);
                // the nearest pit, and the boardwalk out to its rim
                int np = 0; float nd = 1e9f;
                for (int i = 0; i < pits.Count; i++) { float dd = (pits[i] - best).magnitude - radii[i]; if (dd < nd) { nd = dd; np = i; } }
                Vector3 toPit = (pits[np] - best).normalized;
                Strip(p, best, pits[np] - toPit * (radii[np] + 0.5f), 1.2f, planks);
                Pad(p, best, 4.6f, planks);
                Put(p, kettle, kc.x, kc.z);
                Vector3 side = new Vector3(-toPit.z, 0f, toPit.x);
                if (Chance(0.5f)) side = -side;
                for (int k = 0; k < 6 && shelter != null; k++)
                {
                    IntVec3 sc = (best + side * Rand.Range(3.5f, 4.5f) - toPit * Rand.Range(0f, 2f)).ToIntVec3();
                    if (!G_Room(p, shelter, sc, 0)) continue;
                    PutBig(p, shelter, sc); break;
                }
                int nbar = Rand.RangeInclusive(1, 2);
                for (int k = 0; k < 10 && barrels != null && nbar > 0; k++)
                {
                    IntVec3 bc = (best - side * Rand.Range(2.8f, 3.8f) + toPit * Rand.Range(-1.5f, 1.5f)).ToIntVec3();
                    if (!G_Room(p, barrels, bc, 0)) continue;
                    Put(p, barrels, bc.x, bc.z); nbar--;
                }
            }
            // (round 224) low domes of set pitch welled up out of the flat between the pits, alone or two or three together
            ThingDef mound = F("AsphaltMound");
            List<Vector3> mounds = new List<Vector3>();
            int nmound = Mathf.RoundToInt(p.Reach * 0.28f);
            for (int t = 0; t < nmound * 8 && mound != null && mounds.Count < nmound; t++)
            {
                Vector3 at = PlaceSpot(p, 8, 14f);
                bool ok = true;
                for (int i = 0; i < pits.Count && ok; i++) if ((pits[i] - at).magnitude < radii[i] + 4f) ok = false;
                foreach (Vector3 o in camps) if ((o - at).magnitude < 9f) ok = false;
                foreach (Vector3 o in mounds) if ((o - at).magnitude < 8f) ok = false;
                if (!ok) continue;
                int group = Chance(0.3f) ? Rand.RangeInclusive(2, 3) : 1;
                for (int g = 0; g < group; g++)
                {
                    IntVec3 c = (at + (g == 0 ? Vector3.zero : Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(2f, 3f))).ToIntVec3();
                    if (!G_Room(p, mound, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, mound, c.x, c.z);
                    mounds.Add(p.V(c));
                }
            }
            // (round 252) a drowned wood: dead trees that stood here before the pitch came up, soaked through with it and
            // kept standing, in little groves out on the flat, and one or two alone; never at a pit's lip nor by a camp
            ThingDef snag = F("PitchedSnag");
            List<Vector3> groves = new List<Vector3>(), snags = new List<Vector3>();
            int ngrove = Mathf.RoundToInt(p.Reach * 0.1f), nlone = Mathf.RoundToInt(p.Reach * 0.1f);
            for (int t = 0; t < (ngrove + nlone) * 10 && snag != null && groves.Count < ngrove + nlone; t++)
            {
                Vector3 at = PlaceSpot(p, 10, 14f);
                bool ok = true;
                for (int i = 0; i < pits.Count && ok; i++) if ((pits[i] - at).magnitude < radii[i] + 6f) ok = false;
                foreach (Vector3 o in camps) if ((o - at).magnitude < 12f) ok = false;
                foreach (Vector3 o in groves) if ((o - at).magnitude < 16f) ok = false;
                if (!ok) continue;
                groves.Add(at);
                int trees = groves.Count <= ngrove ? Rand.RangeInclusive(3, 6) : 1;
                for (int k = 0; k < trees * 6 && trees > 0; k++)
                {
                    IntVec3 c = (at + (k == 0 ? Vector3.zero : Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(2.2f, 5f))).ToIntVec3();
                    bool clear = true;
                    foreach (Vector3 o in snags) if ((o - p.V(c)).magnitude < 2.2f) clear = false;
                    foreach (Vector3 o in mounds) if ((o - p.V(c)).magnitude < 3f) clear = false;
                    if (!clear || !G_Room(p, snag, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, snag, c.x, c.z);
                    snags.Add(p.V(c)); trees--;
                }
            }
            // (round 273) carts that were driven out onto the crust to fetch pitch and went through into the tar, sunk to
            // their axles out in the pits and left there - worth fetching, if whoever goes out for them can get back
            ThingDef cart = F("MiredCart");
            List<Vector3> carts = new List<Vector3>();
            for (int i = 1; i < pits.Count && cart != null; i++)
            {
                if (radii[i] < 5f || !Chance(0.8f)) continue;
                int want = radii[i] >= 9f ? 2 : 1;
                for (int t = 0; t < 16 * want && want > 0; t++)
                {
                    Vector3 v = pits[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, radii[i] * 0.6f);
                    IntVec3 c = v.ToIntVec3();
                    if (!p.In(c) || p.Middle(c) || c.GetTerrain(p.map) != tar) continue;
                    bool ok = true;
                    foreach (Vector3 o in carts) if ((o - v).magnitude < 7f) ok = false;
                    if (!ok || !G_Room(p, cart, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, cart, c.x, c.z);
                    carts.Add(v); want--;
                }
            }
            // (round 289) the skimmers' rafts, poled out over the pits to where the pitch is softest and lifted off with long
            // ladles into pails; one on most pits, two on the wide ones, never on the great pit where the beast is going down
            ThingDef raft = F("SkimmingRaft");
            List<Vector3> rafts = new List<Vector3>();
            for (int i = 1; i < pits.Count && raft != null; i++)
            {
                if (radii[i] < 5f || !Chance(0.75f)) continue;
                int want = radii[i] >= 8f ? 2 : 1;
                for (int t = 0; t < 16 * want && want > 0; t++)
                {
                    Vector3 v = pits[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(radii[i] * 0.2f, radii[i] * 0.7f);
                    IntVec3 c = v.ToIntVec3();
                    if (!p.In(c) || p.Middle(c) || c.GetTerrain(p.map) != tar) continue;
                    bool ok = true;
                    foreach (Vector3 o in carts) if ((o - v).magnitude < 5f) ok = false;
                    foreach (Vector3 o in rafts) if ((o - v).magnitude < 6f) ok = false;
                    if (!ok || !G_Room(p, raft, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, raft, c.x, c.z);
                    rafts.Add(v); want--;
                }
            }
            // (round 292) out on the plains, well off from the pits and the skimmers' fires, the dens of the scavengers that
            // come to the tar for what it has caught and drag it home: a hole under a mound, the leavings strewn round
            ThingDef den = F("ScavengerDen");
            List<Vector3> dens = new List<Vector3>();
            int nden = Mathf.RoundToInt(p.Reach * 0.06f);
            for (int t = 0; t < nden * 30 && den != null && dens.Count < nden; t++)
            {
                IntVec3 c = PlaceSpot(p, 10, 14f).ToIntVec3();
                Vector3 v = p.V(c);
                bool ok = c.GetTerrain(p.map) != tar;
                for (int i = 0; i < pits.Count && ok; i++) if ((pits[i] - v).magnitude < radii[i] + 8f) ok = false;
                foreach (Vector3 o in camps) if ((o - v).magnitude < 25f) ok = false;
                foreach (Vector3 o in dens) if ((o - v).magnitude < 22f) ok = false;
                if (!ok || !G_Room(p, den, c, 1) || !G_Joined(p, c, 60) || G_Pinch(p, c)) continue;
                Put(p, den, c.x, c.z);
                dens.Add(v);
            }
            G_End(p, 4f);
            // (round 304) where the rain stands in a skin of water over the pitch at a pit's lip, rushes have rooted in it,
            // their feet black: a clump or three round most of the lesser pits, on the crust; laid after the rim, so the
            // rim cannot shut a clump in
            ThingDef rushes = F("TarRushes");
            List<Vector3> beds = new List<Vector3>();
            for (int i = 1; i < pits.Count && rushes != null; i++)
            {
                if (!Chance(0.75f)) continue;
                int want = radii[i] >= 7f ? Rand.RangeInclusive(2, 4) : Rand.RangeInclusive(1, 3), got = 0;
                for (int t = 0; t < want * 10 && got < want; t++)
                {
                    Vector3 at = pits[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (radii[i] + Rand.Range(1.2f, 3f));
                    IntVec3 c = at.ToIntVec3();
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) == tar) continue;
                    bool ok = true;
                    foreach (Vector3 o in beds) if ((o - at).magnitude < 2.5f) ok = false;
                    foreach (Vector3 o in camps) if ((o - at).magnitude < 8f) ok = false;
                    if (!ok || !G_Room(p, rushes, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, rushes, c.x, c.z);
                    beds.Add(at); got++;
                }
            }
            // and beside the seeps that run between the pits, out on the flats, wherever the rain lies along them
            int nseep = Mathf.RoundToInt(p.Reach * 0.25f), seepBeds = 0;
            for (int t = 0; t < nseep * 40 && rushes != null && seepBeds < nseep; t++)
            {
                IntVec3 c = new IntVec3(Rand.Range(8, p.W - 8), 0, Rand.Range(8, p.H - 8));
                if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) == tar) continue;
                bool wet = false;
                for (int dx = -1; dx <= 1 && !wet; dx++)
                    for (int dz = -1; dz <= 1 && !wet; dz++) { IntVec3 q = c + new IntVec3(dx, 0, dz); if (q.InBounds(p.map) && q.GetTerrain(p.map) == tar) wet = true; }
                if (!wet) continue;
                Vector3 at = p.V(c);
                bool ok = true;
                for (int i = 0; i < pits.Count && ok; i++) if ((pits[i] - at).magnitude < radii[i] + 5f) ok = false;
                foreach (Vector3 o in beds) if ((o - at).magnitude < 9f) ok = false;
                foreach (Vector3 o in camps) if ((o - at).magnitude < 8f) ok = false;
                if (!ok || !G_Room(p, rushes, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, rushes, c.x, c.z);
                beds.Add(at); seepBeds++;
            }
            // (round 314) out on the pitch itself, the gas coming up through it pushes it into glossy domes that swell for a
            // week and burst: a few on every lesser pit, more on the wide ones, never on the great pit where the beast is
            // going down, clear of the rafts and the carts
            ThingDef blisters = F("TarBlisters");
            List<Vector3> domes = new List<Vector3>();
            for (int i = 1; i < pits.Count && blisters != null; i++)
            {
                int wantD = Mathf.Clamp(Mathf.RoundToInt(radii[i] * 0.75f), 2, 7), gotD = 0;
                for (int t = 0; t < wantD * 14 && gotD < wantD; t++)
                {
                    Vector3 v = pits[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, radii[i] * 0.8f);
                    IntVec3 c = v.ToIntVec3();
                    if (!p.In(c) || p.Middle(c) || c.GetTerrain(p.map) != tar) continue;
                    bool ok = true;
                    foreach (Vector3 o in domes) if ((o - v).magnitude < 3f) ok = false;
                    foreach (Vector3 o in rafts) if ((o - v).magnitude < 3f) ok = false;
                    foreach (Vector3 o in carts) if ((o - v).magnitude < 3f) ok = false;
                    if (!ok || !G_Room(p, blisters, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, blisters, c.x, c.z);
                    domes.Add(v); gotD++;
                }
            }
            // (round 333) the skimmers' safe ways across the flats: from pit to pit, a stake each side every few strides with a
            // rag of pitch on top, where the ground between has held so far; only out on the dry, never on the tar or a seep
            ThingDef stake = F("WarningStake");
            List<Vector3> stakes = new List<Vector3>();
            int wantSt = Mathf.RoundToInt(p.Reach * 0.6f);
            for (int i = 0; i < pits.Count && stake != null && stakes.Count < wantSt; i++)
            {
                int best = -1; float bd = 1e9f;
                for (int j = 0; j < pits.Count; j++)
                {
                    if (j == i) continue;
                    float dd = (pits[j] - pits[i]).magnitude - radii[i] - radii[j];
                    if (dd > 14f && dd < bd) { bd = dd; best = j; }
                }
                if (best < 0 || bd > 70f) continue;
                Vector3 dir = (pits[best] - pits[i]).normalized, side = new Vector3(-dir.z, 0f, dir.x);
                float side0 = Chance(0.5f) ? 1f : -1f;
                Vector3 from = pits[i] + dir * (radii[i] + 5f) + side * side0 * Rand.Range(6f, 10f);
                float len = (pits[best] - pits[i]).magnitude - radii[i] - radii[best] - 10f;
                int k = 0;
                for (float u = 0f; u <= len && stakes.Count < wantSt; u += Rand.Range(6f, 8f), k++)
                {
                    float sg = k % 2 == 0 ? 1f : -1f;
                    IntVec3 c = (from + dir * u + side * sg * 2f).ToIntVec3();
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) == tar || c.GetEdifice(p.map) != null) continue;
                    bool ok = true;
                    for (int q = 0; q < pits.Count && ok; q++) if ((pits[q] - p.V(c)).magnitude < radii[q] + 3f) ok = false;
                    foreach (Vector3 o in stakes) if ((o - p.V(c)).magnitude < 3.5f) ok = false;
                    if (!ok || !G_Room(p, stake, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, stake, c.x, c.z);
                    stakes.Add(p.V(c));
                }
            }
            // (round 369) whatever comes up out of a pit walks the pitch off on its feet: trails of black prints going away
            // across the dry ground from the pit edges, a beast's, a boot and a dog's, a wading bird's, thinning as they go;
            // out on the dry only, near a pit, clear of the stakes, the camps, the mounds, the carts and the dens
            ThingDef tracks = F("TarTracks");
            int gotTr = 0;
            for (int tz = 6; tracks != null && tz < p.H - 6; tz += 10)
                for (int tx = 6; tx < p.W - 6; tx += 10)
                {
                    IntVec3 c = new IntVec3(tx + Rand.RangeInclusive(-3, 3), 0, tz + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) == tar || c.GetEdifice(p.map) != null || c.InHorDistOf(p.mid, p.keep + 4f)) continue;
                    Vector3 v = p.V(c);
                    float edge = 1e9f;
                    for (int q = 0; q < pits.Count; q++) edge = Mathf.Min(edge, (pits[q] - v).magnitude - radii[q]);
                    if (edge < 3f || edge > 25f || !Chance(edge < 12f ? 0.75f : 0.45f)) continue;
                    bool ok = true;
                    foreach (Vector3 o in stakes) if ((o - v).magnitude < 4f) ok = false;
                    foreach (Vector3 o in camps) if ((o - v).magnitude < 8f) ok = false;
                    foreach (Vector3 o in mounds) if ((o - v).magnitude < 4f) ok = false;
                    foreach (Vector3 o in carts) if ((o - v).magnitude < 5f) ok = false;
                    foreach (Vector3 o in dens) if ((o - v).magnitude < 5f) ok = false;
                    if (!ok) continue;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 n = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (p.In(n) && n.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, tracks, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, tracks, c.x, c.z);
                    gotTr++;
                }
            // (round 437) the dry ground between the pits was still a fifth bare: tar balls rolled by the water on the
            // shingle, pebbles stuck in them, and on the silt and in the hollows the places the pitch still weeps up;
            // never in a pit or on its lip, clear of the middle, the camps and anything standing
            ThingDef ballsDef = F("TarBalls"), seepsDef = F("PitchSeeps");
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    TerrainDef under = c.GetTerrain(p.map);
                    if (under == tar) continue;
                    Vector3 v = p.V(c);
                    bool ok = true;
                    for (int q = 0; q < pits.Count && ok; q++) if ((pits[q] - v).magnitude < radii[q] + 2f) ok = false;
                    foreach (Vector3 o in camps) if ((o - v).magnitude < 6f) ok = false;
                    if (!ok) continue;
                    ThingDef what = null;
                    if (under == p.hi) { if (Chance(0.42f)) what = ballsDef; }
                    else if (under == p.main) { if (Chance(0.3f)) what = seepsDef; }
                    else if (under == p.lo) { if (Chance(0.45f)) what = seepsDef; }                // the low ground weeps most
                    if (what == null) continue;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null || q.GetTerrain(p.map) == tar) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 522) still a twentieth bare on the silt between the pits: by the lips on the low ground, a seabird's wing
            // stuck flat in a smear of pitch; out on the silt, beetles and dragonflies caught in a thin skin of it; and on the
            // shingle, mostly near the camps, pitch torches burned down to stubs. Clear of the pits, the middle and the camps
            ThingDef wingDef = F("MiredFeathers"), bugsDef = F("MiredInsects"), torchDef = F("SpentTorches");
            int gotTo = 0;
            for (int z = 8; z < p.H - 8; z += 4)
                for (int x = 8; x < p.W - 8; x += 4)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    TerrainDef under = c.GetTerrain(p.map);
                    if (under == tar) continue;
                    Vector3 v = p.V(c);
                    float edge = 1e9f;
                    for (int q = 0; q < pits.Count; q++) edge = Mathf.Min(edge, (pits[q] - v).magnitude - radii[q]);
                    if (edge < 2.5f) continue;
                    float camp = 1e9f;
                    foreach (Vector3 o in camps) camp = Mathf.Min(camp, (o - v).magnitude);
                    if (camp < 6f) continue;
                    ThingDef what = null;
                    if (edge < 14f && under != p.hi) { float r = Rand.Value; if (r < 0.14f) what = wingDef; else if (r < 0.34f) what = bugsDef; }
                    else if (under == p.hi) { if (gotTo < 9 && Chance(camp < 22f ? 0.5f : 0.12f)) what = torchDef; }
                    else if (under == p.main && edge > 10f) { if (Chance(0.32f)) what = bugsDef; }
                    else if (under == p.lo) { if (Chance(0.2f)) what = bugsDef; }
                    if (what == null) continue;
                    int near = 0;
                    for (int dx = -4; dx <= 4; dx++)
                        for (int dz = -4; dz <= 4; dz++)
                        {
                            IntVec3 n = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (n.InBounds(p.map) && n.GetEdifice(p.map) != null) near++;
                        }
                    if (near >= 2) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null || q.GetTerrain(p.map) == tar) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                    if (what == torchDef) gotTo++;
                }
        }

        // ---------------------------------------------------------------- the sulphur springs
        // "Yellow crusts and springs of hot, sour water." Springs welling up out of dark throats, each in a basin rimmed
        // with crust, spilling down a slope through a staircase of smaller scalloped pools, each rimmed again, and running
        // off in a channel; fumaroles here and there, little cones of rock in aprons of crust; the chimneys round the
        // springs.
        static void SulphurLayout(PitPlan p)
        {
            p.ownExtras = true;
            G_Quiet(p, 0.05f, 0.72f, -0.7f);
            TerrainDef crust = p.hi, basin = p.lo, throat = G_T("OS_PitAbyss", p.lo);
            int springs = 0;
            List<Vector3> bathAt = new List<Vector3>(); List<float> bathR = new List<float>();
            for (int t = 0; t < 60 && springs < 7; t++)
            {
                Vector3 src = PlaceSpot(p, 22, 24f);
                float h = (src - p.MidV).AngleFlat() + Rand.Range(-60f, 60f);       // downhill, away from the hole
                Vector3 d = Vector3Utility.FromAngleFlat(h), sd = Vector3Utility.FromAngleFlat(h + 90f);
                springs++;
                float r0 = Rand.Range(5f, 7f);
                List<Vector3> pools = new List<Vector3> { src }; List<float> rs = new List<float> { r0 };
                Vector3 at = src; float r = r0;
                int terraces = Rand.RangeInclusive(4, 7);
                for (int k = 0; k < terraces; k++)
                {
                    float nr = Rand.Range(3.5f, 6f);
                    at = at + d * (r + nr + 0.6f) + sd * Rand.Range(-2.5f, 2.5f);
                    if (!p.In(at.ToIntVec3()) || at.ToIntVec3().DistanceToEdge(p.map) < 8 || (at - p.MidV).magnitude < 14f) break;
                    pools.Add(at); rs.Add(nr); r = nr;
                    if (Chance(0.35f)) { Vector3 tw = at + sd * (nr + 2.5f) * (Chance(0.5f) ? 1f : -1f); pools.Add(tw); rs.Add(nr * 0.7f); }
                }
                for (int i = 0; i < pools.Count; i++) G_Blob(p, pools[i], rs[i] + 1.3f, 0.2f, delegate(IntVec3 c) { if (!p.Middle(c) && !p.Solid(c)) p.Floor(c, crust); });
                for (int i = 0; i < pools.Count; i++)
                {
                    G_Blob(p, pools[i], rs[i], 0.25f, delegate(IntVec3 c) { if (!p.Middle(c) && !p.Solid(c)) p.Floor(c, basin); });
                    p.Ring(pools[i], rs[i] + 2.6f, 0, 0f, delegate(IntVec3 c) { if (Chance(0.18f)) p.Slot(c); });
                }
                p.Disc(src, 1.5f, delegate(IntVec3 c) { p.Floor(c, throat); });
                Strip(p, at, at + d * Rand.Range(10f, 18f), 1.5f, basin);
                if (pools.Count > 1) { bathAt.Add(pools[1]); bathR.Add(rs[1]); }
            }
            // fumaroles; (round 179) the miners have capped a few with clay pipes to run the sulphur off, and left their
            // baskets by them
            ThingDef pipes = F("CondensingPipes"), baskets = F("SulphurBaskets");
            List<Vector3> capAt = new List<Vector3>();
            int capped = Rand.RangeInclusive(3, 4);
            for (int k = 0; k < 12; k++)
            {
                Vector3 at = PlaceSpot(p, 10, 16f);
                Pad(p, at, Rand.Range(2.2f, 3.2f), crust);
                IntVec3 c = at.ToIntVec3();
                if (capped > 0 && G_Room(p, pipes, c, 1))
                {
                    PutBig(p, pipes, c);
                    capAt.Add(at);
                    capped--;
                    for (int t = 0; t < 10; t++)
                    {
                        IntVec3 b2 = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(3f, 4.5f)).ToIntVec3();
                        if (G_Room(p, baskets, b2, 1)) { Put(p, baskets, b2.x, b2.z); break; }
                    }
                    continue;
                }
                p.Ring(at, 1.2f, 1, 1.4f, delegate(IntVec3 q) { p.Rock(q); });
            }
            // (round 222) in the first terrace pool below two or three of the springs, somebody bathes: steps let down over
            // the north rim into the water, and a bench for the robes up on the crust behind them
            ThingDef stepsDef = F("BathingSteps"), bench = F("RobeBench");
            List<int> baths = new List<int>();
            for (int i = 0; i < bathAt.Count; i++) baths.Add(i);
            baths.Shuffle();
            int bathers = Rand.RangeInclusive(2, 3);
            foreach (int i in baths)
            {
                if (stepsDef == null || bench == null || bathers <= 0) break;
                IntVec3 sc = (bathAt[i] + new Vector3(Rand.Range(-1f, 1f), 0f, bathR[i] - 0.6f)).ToIntVec3();
                IntVec3 bc = sc + new IntVec3(Rand.RangeInclusive(-1, 1), 0, 3);
                if (!sc.InBounds(p.map) || !bc.InBounds(p.map) || bc.GetTerrain(p.map) == basin || bc.GetTerrain(p.map) == throat) continue;
                if (!G_Room(p, stepsDef, sc, 1) || !G_Room(p, bench, bc, 1) || !G_Joined(p, bc, 60)) continue;
                Put(p, stepsDef, sc.x, sc.z);
                Put(p, bench, bc.x, bc.z);
                bathers--;
            }
            // (round 253) the miners' tracks: from each capped fumarole a trodden path of pale crust winds across the flats to
            // the one landing near the edge where the sulphur is hauled up, going round the hole, never through it; their
            // barrows stand along the tracks, laden or tipped, and more of them and a basket or two wait at the landing
            ThingDef barrow = F("SulphurBarrow");
            List<Vector3> trackAt = new List<Vector3>(), trackDir = new List<Vector3>();
            Vector3 landing = p.MidV + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * p.Reach * 0.82f;
            if (barrow != null && capAt.Count > 0)
            {
                int atLanding = 0;
                for (int t = 0; t < 40 && atLanding < 3; t++)
                {
                    IntVec3 lc = (landing + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1.5f, 4.5f)).ToIntVec3();
                    ThingDef what = atLanding == 2 && baskets != null ? baskets : barrow;
                    if (!G_Room(p, what, lc, 1) || !G_Joined(p, lc, 60)) continue;
                    Put(p, what, lc.x, lc.z);
                    atLanding++;
                }
            }
            foreach (Vector3 cap in capAt)
            {
                if (barrow == null) break;
                List<Vector3> legs = new List<Vector3> { cap };
                Vector3 run = landing - cap;
                Vector3 toMid = p.MidV - cap;
                float along = Mathf.Clamp01((toMid.x * run.x + toMid.z * run.z) / Mathf.Max(1f, run.x * run.x + run.z * run.z));
                Vector3 nearest = cap + run * along, off = nearest - p.MidV;
                if (off.magnitude < 24f)
                {
                    if (off.magnitude < 0.5f) off = new Vector3(-run.z, 0f, run.x);
                    legs.Add(p.MidV + off.normalized * 28f);
                }
                legs.Add(landing);
                float nextBarrow = Rand.Range(8f, 12f), walked = 0f;
                for (int l = 0; l + 1 < legs.Count; l++)
                {
                    Vector3 a0 = legs[l], a1 = legs[l + 1], dir = (a1 - a0).normalized, side = new Vector3(-dir.z, 0f, dir.x);
                    float len = (a1 - a0).magnitude, phase = Rand.Range(0f, 6.3f), amp = Rand.Range(1.5f, 3f);
                    for (float u = (l == 0 ? 3.5f : 0f); u < len - (l + 2 == legs.Count ? 5f : 0f); u += 1f)
                    {
                        float w = amp * Mathf.Sin(u / 8f + phase) * Mathf.Min(1f, u / 6f) * Mathf.Min(1f, (len - u) / 6f);
                        Vector3 v = a0 + dir * u + side * w;
                        walked += 1f;
                        if (Mathf.Repeat(walked, 9f) < 1f && u > 10f && u < len - 10f) { trackAt.Add(v); trackDir.Add(dir); }
                        p.Disc(v, 1.1f, delegate(IntVec3 q)
                        {
                            if (!p.In(q) || p.Middle(q) || p.Solid(q) || q.DistanceToEdge(p.map) < 6) return;
                            TerrainDef under = q.GetTerrain(p.map);
                            if (under == basin || under == throat || !Chance(0.8f)) return;
                            p.Floor(q, crust);
                        });
                        if (walked < nextBarrow) continue;
                        IntVec3 bc = (v + side * (Chance(0.5f) ? 2.2f : -2.2f)).ToIntVec3();
                        if (!G_Room(p, barrow, bc, 1) || !G_Joined(p, bc, 60)) continue;
                        Put(p, barrow, bc.x, bc.z);
                        nextBarrow = walked + Rand.Range(13f, 20f);
                    }
                }
            }
            // (round 226) brimstone grown up out of the flats wherever a breath of the springs comes through
            ThingDef brim = F("Brimstone");
            List<Vector3> brims = new List<Vector3>();
            int nbrim = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < nbrim * 8 && brim != null && brims.Count < nbrim; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 12f).ToIntVec3();
                if (!c.InBounds(p.map)) continue;
                TerrainDef under = c.GetTerrain(p.map);
                if (under == basin || under == throat) continue;
                bool ok = true;
                foreach (Vector3 o in brims) if ((o - p.V(c)).magnitude < 8f) ok = false;
                if (!ok || !G_Room(p, brim, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, brim, c.x, c.z);
                brims.Add(p.V(c));
            }
            // (round 274) where the miners dry what they melt down: beside a track, out on the flat, two or three rows of
            // boards laid square to the way with the poured cakes of sulphur set out on them to harden
            ThingDef cakes = F("SulphurCakes");
            List<Vector3> grounds = new List<Vector3>(), laid = new List<Vector3>();
            int ngrounds = p.Reach > 85f ? 3 : 2;
            for (int t = 0; t < 60 && cakes != null && trackAt.Count > 0 && grounds.Count < ngrounds; t++)
            {
                int k = Rand.Range(0, trackAt.Count);
                Vector3 dir = trackDir[k], side = new Vector3(-dir.z, 0f, dir.x) * (Chance(0.5f) ? 1f : -1f);
                Vector3 g = trackAt[k] + side * Rand.Range(7f, 9f);
                bool ok = (g - p.MidV).magnitude > p.keep + 14f;
                foreach (Vector3 o in grounds) if ((o - g).magnitude < 30f) ok = false;
                foreach (Vector3 o in capAt) if ((o - g).magnitude < 12f) ok = false;
                if ((g - landing).magnitude < 12f) ok = false;
                if (!ok) continue;
                grounds.Add(g);
                int rows = Rand.RangeInclusive(2, 3), cols = Rand.RangeInclusive(3, 4);
                for (int i = 0; i < rows; i++)
                    for (int j = 0; j < cols; j++)
                    {
                        if (Chance(0.12f)) continue;
                        Vector3 v = g + side * (i * 3f) + dir * ((j - (cols - 1) * 0.5f) * 3f);
                        IntVec3 c = v.ToIntVec3();
                        if (!p.In(c) || p.Middle(c) || p.Solid(c)) continue;
                        TerrainDef under = c.GetTerrain(p.map);
                        if (under == basin || under == throat) continue;
                        bool clear = true;
                        foreach (Vector3 o in brims) if ((o - v).magnitude < 2.5f) clear = false;
                        if (!clear || !G_Room(p, cakes, c, 1) || !G_Joined(p, c, 60)) continue;
                        Put(p, cakes, c.x, c.z);
                        laid.Add(v);
                    }
            }
            // (round 288) and out on the open flats, away from the springs and the miners, mud pots: pits of grey mud kept
            // boiling by the heat under them, one to three together, ringed in yellow crust, spitting
            ThingDef mud = F("MudPot");
            List<Vector3> pots = new List<Vector3>();
            int ngroup = Mathf.RoundToInt(p.Reach * 0.16f), groups = 0;
            for (int t = 0; t < ngroup * 12 && mud != null && groups < ngroup; t++)
            {
                Vector3 at = PlaceSpot(p, 10, 14f);
                IntVec3 c0 = at.ToIntVec3();
                if (!p.In(c0) || c0.GetTerrain(p.map) != p.main) continue;
                bool ok = true;
                foreach (Vector3 o in pots) if ((o - at).magnitude < 12f) ok = false;
                foreach (Vector3 o in laid) if ((o - at).magnitude < 8f) ok = false;
                foreach (Vector3 o in capAt) if ((o - at).magnitude < 8f) ok = false;
                if (!ok) continue;
                int want = Rand.RangeInclusive(1, 3), got = 0;
                for (int u = 0; u < 16 && got < want; u++)
                {
                    IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (got == 0 ? 0f : Rand.Range(2f, 3.5f))).ToIntVec3();
                    if (!p.In(c) || c.GetTerrain(p.map) != p.main || !G_Room(p, mud, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, mud, c.x, c.z); got++;
                }
                if (got > 0) { pots.Add(at); groups++; }
            }
            G_End(p, 4f);
            // (round 308) out on the open yellow, where the ground is warm and a thin steam comes up through it, cushions of
            // moss three to six together, the only green on the flats; clear of the mud pots, the drying grounds and the caps
            ThingDef moss = F("SteamMoss");
            List<Vector3> mats = new List<Vector3>();
            int nmat = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < nmat * 12 && moss != null && mats.Count < nmat; t++)
            {
                Vector3 at = PlaceSpot(p, 10, 14f);
                IntVec3 c0 = at.ToIntVec3();
                if (!p.In(c0) || c0.GetTerrain(p.map) != p.main) continue;
                bool ok = true;
                foreach (Vector3 o in mats) if ((o - at).magnitude < 12f) ok = false;
                foreach (Vector3 o in pots) if ((o - at).magnitude < 7f) ok = false;
                foreach (Vector3 o in laid) if ((o - at).magnitude < 7f) ok = false;
                foreach (Vector3 o in capAt) if ((o - at).magnitude < 8f) ok = false;
                if (!ok) continue;
                int want = Rand.RangeInclusive(3, 6), got = 0;
                for (int u = 0; u < 24 && got < want; u++)
                {
                    IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 3.5f)).ToIntVec3();
                    if (!p.In(c) || c.GetTerrain(p.map) != p.main || !G_Room(p, moss, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, moss, c.x, c.z); got++;
                }
                if (got > 0) mats.Add(at);
            }
            // (round 332) beside the runnels from the springs, where the water spills over the yellow and leaves its lime as it
            // cools: little stairs of travertine, on the sulphur a cell or two from the crust; clear of the springs' own basins
            // and of what is already down
            ThingDef trav = F("Travertine");
            List<Vector3> stairs = new List<Vector3>();
            int nstair = Mathf.RoundToInt(p.Reach * 0.28f);
            for (int t = 0; t < nstair * 30 && trav != null && stairs.Count < nstair; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 12f).ToIntVec3();
                if (!p.In(c) || c.GetTerrain(p.map) != p.main) continue;
                bool bank = false;
                for (int dx = -2; dx <= 2 && !bank; dx++) for (int dz = -2; dz <= 2 && !bank; dz++)
                {
                    IntVec3 w = new IntVec3(c.x + dx, 0, c.z + dz);
                    if (w.InBounds(p.map) && w.GetTerrain(p.map) == crust) bank = true;
                }
                if (!bank) continue;
                Vector3 v = p.V(c);
                bool ok = true;
                for (int b = 0; b < bathAt.Count && ok; b++) if ((bathAt[b] - v).magnitude < bathR[b] + 3f) ok = false;
                foreach (Vector3 o in stairs) if ((o - v).magnitude < 9f) ok = false;
                foreach (Vector3 o in pots) if ((o - v).magnitude < 5f) ok = false;
                foreach (Vector3 o in mats) if ((o - v).magnitude < 5f) ok = false;
                if (!ok || !G_Room(p, trav, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, trav, c.x, c.z);
                stairs.Add(v);
            }
            // (round 353) out on the open flats, where the ground dips a little and nothing grows: hollows where the bad air
            // off the springs lies still and heavy. Whatever walks or flies into one does not come out; the miners ring each
            // with painted boards on stakes, a skull and bones on yellow, and what died there lies in the middle.
            ThingDef boardD = F("BadAirBoard"), deadD = F("GasDead");
            List<Vector3> hollows = new List<Vector3>();
            int nhol = Mathf.Max(3, Mathf.RoundToInt(p.Reach * 0.06f));
            for (int t = 0; t < 400 && boardD != null && hollows.Count < nhol; t++)
            {
                Vector3 at = PlaceSpot(p, 14, 20f);
                IntVec3 c0 = at.ToIntVec3();
                if (!p.In(c0) || c0.GetTerrain(p.map) != p.main) continue;
                bool ok = true;
                foreach (Vector3 o in hollows) if ((o - at).magnitude < 24f) ok = false;
                for (int b = 0; b < bathAt.Count && ok; b++) if ((bathAt[b] - at).magnitude < bathR[b] + 10f) ok = false;
                for (int dx = -8; dx <= 8 && ok; dx++)
                    for (int dz = -8; dz <= 8 && ok; dz++)
                    {
                        IntVec3 q = new IntVec3(c0.x + dx, 0, c0.z + dz);
                        if (!q.InBounds(p.map) || p.Solid(q) || q.GetEdifice(p.map) != null || p.Middle(q)) ok = false;
                        else if (dx * dx + dz * dz <= 36 && q.GetTerrain(p.map) != p.main) ok = false;   // the hollow is all open yellow
                    }
                if (!ok) continue;
                hollows.Add(at);
                G_Blob(p, at, Rand.Range(3.6f, 4.4f), 0.25f, delegate(IntVec3 q) { if (!p.Solid(q) && !p.Middle(q)) p.Floor(q, basin); });   // bare and grey
                float ring = Rand.Range(5.2f, 6.4f), a0 = Rand.Range(0f, 360f);
                int nb = Rand.RangeInclusive(4, 6);
                for (int k = 0; k < nb; k++)
                {
                    IntVec3 c = (at + Vector3Utility.FromAngleFlat(a0 + k * 360f / nb + Rand.Range(-12f, 12f)) * ring).ToIntVec3();
                    if (!p.In(c) || !G_Room(p, boardD, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, boardD, c.x, c.z);
                }
                int nd = Rand.RangeInclusive(2, 4);
                for (int u = 0; u < 20 && deadD != null && nd > 0; u++)
                {
                    IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 3f)).ToIntVec3();
                    if (!p.In(c) || c.GetEdifice(p.map) != null || !G_Room(p, deadD, c, 0)) continue;
                    Put(p, deadD, c.x, c.z);
                    nd--;
                }
            }
            // (round 380) out on the open yellow, where a vent's breath has been seeping up through a crack for years:
            // the sulphur grown out of the crack as crystals, a pale crusted patch with lemon-yellow points along it;
            // clear of the springs' basins, the bad-air hollows, the travertine, the moss, the mud pots and the pipes
            ThingDef druse = F("SulphurDruses");
            for (int z = 8; druse != null && z < p.H - 8; z += 10)
                for (int x = 8; x < p.W - 8; x += 10)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) != p.main || c.GetEdifice(p.map) != null) continue;
                    Vector3 v = p.V(c);
                    if ((v - p.MidV).magnitude < 14f || !Chance(0.6f)) continue;
                    bool ok = true;
                    for (int b = 0; b < bathAt.Count && ok; b++) if ((bathAt[b] - v).magnitude < bathR[b] + 3f) ok = false;
                    foreach (Vector3 q in hollows) if ((q - v).magnitude < 9f) ok = false;
                    foreach (Vector3 q in stairs) if ((q - v).magnitude < 4f) ok = false;
                    foreach (Vector3 q in mats) if ((q - v).magnitude < 4f) ok = false;
                    foreach (Vector3 q in pots) if ((q - v).magnitude < 4f) ok = false;
                    foreach (Vector3 q in capAt) if ((q - v).magnitude < 5f) ok = false;
                    for (int dx = -2; dx <= 2 && ok; dx++)
                        for (int dz = -2; dz <= 2 && ok; dz++)
                        {
                            IntVec3 wq = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (p.In(wq) && wq.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, druse, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, druse, c.x, c.z);
                }
            // (round 425) the open yellow and the springs' basins were still bare: on the yellow, frost flowers of sulphur grown
            // out of little seeps; on the floor of the basins, trains of gas bubbles going up. Never in a spring's throat or
            // by the hole, nor beside anything standing
            ThingDef frostD = F("SulphurFrost"), bubbleD = F("SpringBubbles");
            for (int sx = 7; frostD != null && bubbleD != null && sx < p.W - 7; sx += 6)
                for (int sz = 7; sz < p.H - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    ThingDef what;
                    if (tf == p.main) { if (!Chance(0.4f)) continue; what = frostD; }
                    else if (tf == basin) { if (!Chance(0.45f)) continue; what = bubbleD; }
                    else continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null || (throat != basin && q.GetTerrain(p.map) == throat)) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // ---------------------------------------------------------------- the pressing dark
        // "Dark, and heavy: the water presses on the chest and the ears. The rock walls lean in close." Solid rock, and
        // through it only narrow passages, winding, branching, pinching in, with here and there a hollow just big enough
        // to stand up in; the floor worn darker down the middle where things have gone along them.
        static void DarkLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            foreach (IntVec3 c in p.map.AllCells) p.Rock(c);
            TerrainDef worn = G_T("OS_PitDarkSilt", p.hi);
            List<Vector3> path = new List<Vector3>();
            int ways = Rand.RangeInclusive(6, 8);
            List<int> starts = new List<int>(), ends = new List<int>();
            for (int i = 0; i < ways; i++) { starts.Add(path.Count); G_Tunnel(p, p.MidV, i * 360f / ways + Rand.Range(-20f, 20f), Mathf.RoundToInt(p.Reach * 1.5f), 2.4f, 3.8f, worn, path); ends.Add(path.Count - 1); }
            int trunk = path.Count;
            List<Vector3> forks = new List<Vector3>();
            for (int b = 0; b < 16 && trunk > 0; b++)
            {
                Vector3 from = path[Rand.Range(0, trunk)];
                forks.Add(from);
                G_Tunnel(p, from, Rand.Range(0f, 360f), Mathf.RoundToInt(p.Reach * 0.6f), 2.2f, 3.2f, worn, path);
                ends.Add(path.Count - 1);
            }
            // the walls leaning in
            foreach (IntVec3 c in p.map.AllCells)
                if (G_Open(p, c) && !c.InHorDistOf(p.mid, 10f) && Near(p, c, 1) && Chance(0.025f) && G_Leans(p, c)) p.Rock(c);
            G_End(p, 4f);
            // (round 180) the divers who came down here in pairs: guide lines staked along the walls of a few of the main
            // tunnels, so the way back can be found by touch, and caches left at the dead ends for whoever comes next; laid
            // after the rim, so that it never shuts one in
            ThingDef stake = F("GuideStake"), cache = F("DeadEndCache");
            int lined = Rand.RangeInclusive(3, 4);
            for (int i = 0; i < ways && lined > 0; i++)
            {
                if (!Chance(0.6f)) continue;
                lined--;
                for (int k = starts[i] + 10; k <= ends[i]; k += Rand.RangeInclusive(12, 16))
                {
                    Vector3 at = path[k];
                    if ((at - p.MidV).magnitude < 14f) continue;
                    Vector3 side = Vector3Utility.FromAngleFlat((path[Mathf.Min(k + 1, ends[i])] - path[Mathf.Max(k - 1, starts[i])]).AngleFlat() + (Chance(0.5f) ? 90f : -90f));
                    IntVec3 c = at.ToIntVec3();
                    for (float u = 0.5f; u < 3f; u += 0.5f)
                    {
                        IntVec3 q = (at + side * u).ToIntVec3();
                        if (!G_Open(p, q)) break;
                        c = q;
                    }
                    if (G_Joined(p, c, 60) && Free(p, c) && !p.Middle(c)) Put(p, stake, c.x, c.z);
                }
            }
            List<int> deadEnds = new List<int>(ends);
            deadEnds.Shuffle();
            int caches = Rand.RangeInclusive(3, 5);
            List<int> usedEnds = new List<int>();
            foreach (int e in deadEnds)
            {
                if (caches <= 0) break;
                for (int k = e; k > e - 6 && k >= 0; k--)
                {
                    IntVec3 c = path[k].ToIntVec3();
                    if ((path[k] - p.MidV).magnitude < 30f || !G_Joined(p, c, 60) || !Free(p, c) || p.Middle(c)) continue;
                    Put(p, cache, c.x, c.z); caches--; usedEnds.Add(e); break;
                }
            }
            // (round 564) the squeezes: in the branch tunnels, where the walls lean in, the tanks and weight belts divers shed
            // to get through; along the main tunnels, lanterns the pressure got; and at the farthest dead end, a slate
            // somebody scratched with their knife when the air ran out
            List<IntVec3> laid = new List<IntVec3>();
            ThingDef tank = F("DitchedTank"), lantern = F("CrushedLantern"), words = F("LastWords");
            int tanks = Rand.RangeInclusive(4, 7);
            for (int tries = 0; tries < 200 && tanks > 0 && path.Count > trunk; tries++)
            {
                IntVec3 c = path[Rand.Range(trunk, path.Count)].ToIntVec3();
                if (!G_DarkSpot(p, c, laid, 26f, 9f)) continue;
                Put(p, tank, c.x, c.z); laid.Add(c); tanks--;
            }
            int lanterns = Rand.RangeInclusive(6, 10);
            for (int tries = 0; tries < 200 && lanterns > 0 && trunk > 0; tries++)
            {
                IntVec3 c = path[Rand.Range(0, trunk)].ToIntVec3();
                if (!G_DarkSpot(p, c, laid, 18f, 8f)) continue;
                Put(p, lantern, c.x, c.z); laid.Add(c); lanterns--;
            }
            List<int> far = new List<int>(ends);
            far.Sort(delegate(int x, int y) { return (path[y] - p.MidV).sqrMagnitude.CompareTo((path[x] - p.MidV).sqrMagnitude); });
            int slates = Chance(0.35f) ? 2 : 1;
            foreach (int e in far)
            {
                if (slates <= 0) break;
                if (usedEnds.Contains(e)) continue;
                for (int k = e; k > e - 6 && k >= 0; k--)
                {
                    IntVec3 c = path[k].ToIntVec3();
                    if (!G_DarkSpot(p, c, laid, 40f, 6f)) continue;
                    Put(p, words, c.x, c.z); laid.Add(c); slates--; break;
                }
            }
            // (round 574) chalk arrows on the rock at the forks, pointing the way back to the hole; in the hollows, the air
            // trapped silver against the roof where divers put their heads up to breathe; and along the walls, the holes
            // of the blind white crayfish with their feelers out
            ThingDef chalk = F("ChalkArrows"), pocket = F("AirPocket"), feelers = F("FeelerHoles");
            List<IntVec3> marks = new List<IntVec3>();
            foreach (Vector3 fk in forks)
            {
                if (chalk == null || !Chance(0.75f) || (fk - p.MidV).magnitude < 12f) continue;
                IntVec3 c0 = fk.ToIntVec3();
                foreach (IntVec3 c in GenRadial.RadialCellsAround(c0, 2f, true))
                {
                    if (!G_DarkWall(p, c, marks, 8f)) continue;
                    Put(p, chalk, c.x, c.z); marks.Add(c); break;
                }
            }
            int pockets = Rand.RangeInclusive(3, 5);
            List<IntVec3> cells = new List<IntVec3>();
            for (int x = 6; x < p.W - 6; x += 2) for (int z = 6; z < p.H - 6; z += 2) cells.Add(new IntVec3(x, 0, z));
            cells.Shuffle();
            foreach (IntVec3 c in cells)
            {
                if (pocket == null || pockets <= 0) break;
                int open = 0;
                for (int dx = -2; dx <= 2; dx++) for (int dz = -2; dz <= 2; dz++) if (G_Open(p, new IntVec3(c.x + dx, 0, c.z + dz))) open++;
                if (open < 21 || !G_DarkSpot(p, c, laid, 24f, 22f)) continue;      // a hollow, big enough to stand up in
                Put(p, pocket, c.x, c.z); laid.Add(c); pockets--;
            }
            int holes = Rand.RangeInclusive(8, 12);
            for (int tries = 0; tries < 400 && feelers != null && holes > 0 && path.Count > 0; tries++)
            {
                IntVec3 c0 = path[Rand.Range(0, path.Count)].ToIntVec3();
                if ((c0.ToVector3() - p.MidV).magnitude < 16f) continue;
                foreach (IntVec3 c in GenRadial.RadialCellsAround(c0, 1.9f, false))
                {
                    if (!G_DarkWall(p, c, marks, 10f)) continue;
                    Put(p, feelers, c.x, c.z); marks.Add(c); holes--; break;
                }
            }
            // (round 592) spent flares stuck in the silt along the main tunnels, one still glowing; handprints along the
            // walls of the branches where divers felt their way; a depth gauge, its needle pinned past the last number,
            // far down a branch; and in the dead ends, the white shells the blind crayfish leave when they moult
            ThingDef flare = F("SpentFlares"), hands = F("Handprints"), gauge = F("PinnedGauge"), moult = F("CrayfishMoults");
            int flares = Rand.RangeInclusive(5, 8);
            for (int tries = 0; tries < 200 && flare != null && flares > 0 && trunk > 0; tries++)
            {
                IntVec3 c = path[Rand.Range(0, trunk)].ToIntVec3();
                if (!G_DarkSpot(p, c, laid, 16f, 10f)) continue;
                Put(p, flare, c.x, c.z); laid.Add(c); flares--;
            }
            int prints = Rand.RangeInclusive(6, 10);
            for (int tries = 0; tries < 400 && hands != null && prints > 0 && path.Count > trunk; tries++)
            {
                IntVec3 c0 = path[Rand.Range(trunk, path.Count)].ToIntVec3();
                if ((c0.ToVector3() - p.MidV).magnitude < 18f) continue;
                foreach (IntVec3 c in GenRadial.RadialCellsAround(c0, 1.9f, false))
                {
                    if (!G_DarkWall(p, c, marks, 9f)) continue;
                    Put(p, hands, c.x, c.z); marks.Add(c); prints--; break;
                }
            }
            int gauges = Rand.RangeInclusive(2, 3);
            for (int tries = 0; tries < 300 && gauge != null && gauges > 0 && path.Count > trunk; tries++)
            {
                IntVec3 c = path[Rand.Range(trunk, path.Count)].ToIntVec3();
                if (!G_DarkSpot(p, c, laid, 34f, 20f)) continue;
                Put(p, gauge, c.x, c.z); laid.Add(c); gauges--;
            }
            int moults = Rand.RangeInclusive(3, 4);
            foreach (int e in far)
            {
                if (moult == null || moults <= 0) break;
                if (usedEnds.Contains(e)) continue;
                for (int k = e; k > e - 8 && k >= 0; k--)
                {
                    IntVec3 c = path[k].ToIntVec3();
                    if (!G_DarkSpot(p, c, laid, 24f, 8f)) continue;
                    Put(p, moult, c.x, c.z); laid.Add(c); moults--; break;
                }
            }
        }

        // (round 574) a free, joined cell against the rock wall, for something flat on the floor or the wall
        static bool G_DarkWall(PitPlan p, IntVec3 c, List<IntVec3> laid, float apart)
        {
            if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 6 || !G_Open(p, c) || !Free(p, c) || p.Middle(c) || !G_Joined(p, c, 60)) return false;
            bool wall = false;
            for (int i = 0; i < 4; i++) { IntVec3 q = c + GenAdj.CardinalDirections[i]; if (q.InBounds(p.map) && p.Solid(q)) wall = true; }
            if (!wall) return false;
            for (int i = 0; i < laid.Count; i++) if (laid[i].InHorDistOf(c, apart)) return false;
            return true;
        }

        // (round 564) a free, joined cell in the pressing dark, far enough from the middle and from what is already laid
        static bool G_DarkSpot(PitPlan p, IntVec3 c, List<IntVec3> laid, float fromMid, float apart)
        {
            if (!c.InBounds(p.map) || !G_Open(p, c) || (c.ToVector3() - p.MidV).magnitude < fromMid || !G_Joined(p, c, 60) || !Free(p, c) || p.Middle(c)) return false;
            for (int i = 0; i < laid.Count; i++) if (laid[i].InHorDistOf(c, apart)) return false;
            for (int i = 0; i < 8; i++) if (!G_Open(p, c + GenAdj.AdjacentCells[i]) || !Free(p, c + GenAdj.AdjacentCells[i])) return false;      // never in a squeeze itself, so it never shuts one
            return true;
        }
    }
}
