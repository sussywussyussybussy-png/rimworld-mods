using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Noise;

// THE PLACES, batch C (PitPlaces.cs has the helpers): the bandstand's park, the waxworks, the pawnshop, the weather
// station and the motor garage, each laid out as its description says, their own mechanic buildings (Pit<Place>.cs
// ...Def) placed where they belong. Picked up by PitLayouts.LayBase as <Key>Layout. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // a compass bearing as a flat direction: 0 east, 90 north, 180 west, 270 south
        static Vector3 C_Dir(float deg) { return new Vector3(Mathf.Cos(deg * Mathf.Deg2Rad), 0f, Mathf.Sin(deg * Mathf.Deg2Rad)); }
        // another layer's floor by name (e.g. the park's lawn for the weather station's turf), or the fallback
        static TerrainDef C_Terrain(string name, TerrainDef fallback) { TerrainDef t = DefDatabase<TerrainDef>.GetNamedSilentFail(name); return t ?? fallback; }
        // the floor in a band between r0 and r1 round c
        static void C_Annulus(PitPlan p, Vector3 c, float r0, float r1, TerrainDef t)
        {
            p.Disc(c, r1, delegate(IntVec3 q) { if ((p.V(q) - c).magnitude >= r0 && !p.Solid(q)) p.Floor(q, t); });
        }
        // a path from a to b, a bench every so often on one side and a lamp post on the other
        static void C_Avenue(PitPlan p, Vector3 a, Vector3 b, float width, TerrainDef t, int benchEvery, int lampEvery)
        {
            Strip(p, a, b, width, t);
            Vector3 d = (b - a); float len = d.magnitude; if (len < 1f) return; d /= len;
            Vector3 side = new Vector3(d.z, 0f, -d.x);
            for (float u = 6f; u < len - 4f; u += 1f)
            {
                int i = Mathf.RoundToInt(u);
                if (benchEvery > 0 && i % benchEvery == 0) { IntVec3 c = (a + d * u + side * (width / 2f + 1.5f)).ToIntVec3(); Most(p, F("Bench"), c.x, c.z, 0.8f); }
                if (lampEvery > 0 && i % lampEvery == lampEvery / 2) { IntVec3 c = (a + d * u - side * (width / 2f + 1.5f)).ToIntVec3(); Most(p, F("IronLamppost"), c.x, c.z, 0.85f); }
            }
        }

        // THE DROWNED BANDSTAND. "A park, sunk whole: long dark municipal grass with the mower's stripes still in it, flower
        // beds gone to weed, a park keeper's hut, a little lake with a boathouse, and in the middle a round cast-iron
        // bandstand with a striped roof and a weathervane, rows of folding chairs facing it, and music stands on it."
        //  - the park inside its iron railings, a gate in the middle of each side, gravel avenues from the gates to the
        //    path that rings the middle lawn, benches and lamp posts along them;
        //  - on the middle lawn the bandstand (PitBandstand's) on its round stone base inside its eight iron columns,
        //    the music stands and the band's instruments on it, and in front of it rows of deckchairs in arcs, an aisle
        //    down the middle to the path round the hole;
        //  - the little lake south-west: its bed of silt in a stone kerb, an island, rowing boats drawn up on it, the
        //    boathouse on its north shore with two more boats in it, a jetty;
        //  - the park keeper's hut north-east with his tools and his mower, a gardener's shed and a noticeboard by it;
        //  - flower beds gone to weed along the avenues and round ones on the lawn, stone urns at their ends.
        static void BandstandLayout(PitPlan p)
        {
            p.ownExtras = true;
            Perlin n = new Perlin(0.05, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            foreach (IntVec3 c in p.map.AllCells) p.Floor(c, n.GetValue(c.x, 0, c.z) < -0.62 ? p.lo : p.main);
            CellRect park = Centred(p, Mathf.Min(p.W - 14, 216), Mathf.Min(p.H - 14, 216));
            int cx = p.mid.x, cz = p.mid.z;
            // the railings, the gates and their piers
            foreach (IntVec3 c in park.EdgeCells)
            {
                bool ns = c.z == park.minZ || c.z == park.maxZ, ew = c.x == park.minX || c.x == park.maxX;
                if ((ns && Mathf.Abs(c.x - cx) <= 3) || (ew && Mathf.Abs(c.z - cz) <= 3)) continue;
                if ((ns && Mathf.Abs(c.x - cx) == 4) || (ew && Mathf.Abs(c.z - cz) == 4)) { p.Wall(c); continue; }
                if (((c.x + c.z) & 1) == 0) Post(p, c);
            }
            TerrainDef gravel = p.hi;
            Vector3 O = new Vector3(cx + 0.5f, 0f, cz + 12.5f), B = new Vector3(cx + 0.5f, 0f, cz + 31.5f);
            C_Annulus(p, O, 37f, 39.6f, gravel);                                                      // the path round the middle lawn
            C_Annulus(p, p.MidV, 10.5f, 12.6f, gravel);                                               // and round the hole
            // the avenues from the gates
            C_Avenue(p, new Vector3(cx + 0.5f, 0f, park.minZ + 1), new Vector3(cx + 0.5f, 0f, O.z - 38f), 3f, gravel, 10, 14);
            C_Avenue(p, new Vector3(cx + 0.5f, 0f, park.maxZ - 1), new Vector3(cx + 0.5f, 0f, O.z + 38f), 3f, gravel, 10, 14);
            C_Avenue(p, new Vector3(park.minX + 1, 0f, cz + 0.5f), new Vector3(O.x - 36f, 0f, cz + 0.5f), 3f, gravel, 10, 14);
            C_Avenue(p, new Vector3(park.maxX - 1, 0f, cz + 0.5f), new Vector3(O.x + 36f, 0f, cz + 0.5f), 3f, gravel, 10, 14);
            Strip(p, new Vector3(cx + 0.5f, 0f, O.z - 38f), new Vector3(cx + 0.5f, 0f, cz - 11f), 3f, gravel);
            Strip(p, new Vector3(cx + 0.5f, 0f, cz + 11f), new Vector3(cx + 0.5f, 0f, B.z - 5f), 3f, gravel);
            for (float a = 8f; a < 360f; a += 15f)                                                    // benches round the ring, lamps between
            {
                IntVec3 c = (O + C_Dir(a) * 41f).ToIntVec3();
                if (((int)(a / 15f)) % 2 == 0) Most(p, F("Bench"), c.x, c.z, 0.8f); else Most(p, F("IronLamppost"), c.x, c.z, 0.85f);
            }
            // the bandstand
            p.Disc(B, 7.4f, delegate(IntVec3 c) { p.Floor(c, gravel); });
            p.Disc(B, 6.3f, delegate(IntVec3 c) { p.Floor(c, p.lo); });
            for (int k = 0; k < 8; k++) Post(p, (B + C_Dir(k * 45f + 22.5f) * 6.4f).ToIntVec3());
            Put(p, F(PitBandstand.StandDef), B.ToIntVec3().x, B.ToIntVec3().z);
            foreach (float a in new[] { 200f, 222f, 248f, 292f, 318f, 340f }) { IntVec3 c = (B + C_Dir(a) * 3.6f).ToIntVec3(); Put(p, F("MusicStand"), c.x, c.z); }
            foreach (float a in new[] { 60f, 120f }) { IntVec3 c = (B + C_Dir(a) * 3.8f).ToIntVec3(); Put(p, F("BandInstruments"), c.x, c.z); }
            // the deckchairs in arcs facing it, an aisle down the middle and two across
            HashSet<IntVec3> sat = new HashSet<IntVec3>();
            foreach (float r in new[] { 10f, 12f, 14f, 16f, 18f })
                for (float a = 196f; a <= 344f; a += 1.15f / r * Mathf.Rad2Deg)
                {
                    if (Mathf.Abs(a - 270f) < 7f || Mathf.Abs(a - 222f) < 3f || Mathf.Abs(a - 318f) < 3f) continue;
                    IntVec3 c = (B + C_Dir(a) * r).ToIntVec3();
                    if (sat.Add(c)) Most(p, F("Deckchair"), c.x, c.z, 0.9f);
                }
            for (int k = 0; k < 16; k++)                                                               // a few carried off across the lawn
            {
                IntVec3 c = (O + C_Dir(Rand.Range(0f, 360f)) * Rand.Range(18f, 34f)).ToIntVec3();
                if (!c.InHorDistOf(B.ToIntVec3(), 21f)) Put(p, F("Deckchair"), c.x, c.z);
            }
            { IntVec3 c = (O + C_Dir(Rand.Range(120f, 160f)) * 26f).ToIntVec3(); Put(p, F("LawnMower"), c.x, c.z); }
            // round beds on the lawn, an urn in each
            foreach (float a in new[] { 20f, 160f, 200f, 340f })
            {
                Vector3 at = O + C_Dir(a) * 28f;
                p.Disc(at, 4.2f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, gravel); });
                p.Disc(at, 3.2f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, p.lo); });
                Put(p, F("FlowerUrn"), at.ToIntVec3().x, at.ToIntVec3().z);
            }
            // long beds beside the avenues
            for (int k = 0; k < 4; k++)
                for (int u = 12; ; u += 16)
                {
                    int off = (k % 2 == 0 ? 6 : -9), z0 = k < 2 ? park.minZ + u : park.maxZ - u - 9;
                    if (k < 2 ? z0 + 9 > O.z - 42f : z0 < O.z + 42f) break;
                    CellRect bed = new CellRect(cx + off, z0, 4, 9);
                    foreach (IntVec3 c in bed.ExpandedBy(1)) if (!p.Solid(c) && !p.Middle(c)) p.Floor(c, gravel);
                    foreach (IntVec3 c in bed) if (!p.Solid(c) && !p.Middle(c)) p.Floor(c, p.lo);
                    Most(p, F("FlowerUrn"), bed.CenterCell.x, bed.maxZ + 2, 0.7f);
                }
            // the lake
            Vector3 L = new Vector3(park.minX + 50.5f, 0f, park.minZ + 48.5f);
            Vector3[] lc = { L, L + new Vector3(13f, 0f, -5f), L + new Vector3(-11f, 0f, -9f) };
            float[] lr = { 17f, 12f, 11f };
            Func<Vector3, bool> wet = delegate(Vector3 v) { for (int i = 0; i < lc.Length; i++) if ((v - lc[i]).magnitude <= lr[i]) return true; return false; };
            CellRect lb = new CellRect((int)L.x - 32, (int)L.z - 30, 64, 52);
            foreach (IntVec3 c in lb)
            {
                if (!c.InBounds(p.map) || p.Middle(c)) continue;
                Vector3 v = p.V(c);
                if (wet(v)) p.Floor(c, p.lo);
                else if (wet(v + new Vector3(1.5f, 0f, 0f)) || wet(v - new Vector3(1.5f, 0f, 0f)) || wet(v + new Vector3(0f, 0f, 1.5f)) || wet(v - new Vector3(0f, 0f, 1.5f))) p.Floor(c, gravel);
            }
            p.Disc(L + new Vector3(-4f, 0f, -2f), 3.2f, delegate(IntVec3 c) { p.Floor(c, p.main); });                  // the island
            Put(p, F("FlowerUrn"), (int)L.x - 4, (int)L.z - 2);
            for (int k = 0, tries = 0; k < 4 && tries < 60; tries++)
            {
                IntVec3 c = (L + new Vector3(Rand.Range(-16f, 20f), 0f, Rand.Range(-18f, 6f))).ToIntVec3();
                if (!wet(p.V(c)) || c.InHorDistOf((L + new Vector3(-4f, 0f, -2f)).ToIntVec3(), 6f)) continue;
                int before = p.map.listerThings.ThingsOfDef(F("RowingBoat")).Count;
                PutBig(p, F("RowingBoat"), c);
                if (p.map.listerThings.ThingsOfDef(F("RowingBoat")).Count > before) k++;
            }
            CellRect bh = new CellRect((int)L.x - 7, (int)L.z + 12, 15, 10);                                         // the boathouse
            foreach (IntVec3 c in bh) p.Clear(c);
            Walls(p, bh, gravel);
            Gap(p, new IntVec3(bh.CenterCell.x, 0, bh.minZ), true, 9);
            Gap(p, new IntVec3(bh.CenterCell.x, 0, bh.maxZ), true, 3);
            PutBig(p, F("RowingBoat"), new IntVec3(bh.minX + 3, 0, bh.minZ + 5));
            PutBig(p, F("RowingBoat"), new IntVec3(bh.maxX - 3, 0, bh.minZ + 5));
            Strip(p, L + new Vector3(30f, 0f, 1f), L + new Vector3(16f, 0f, 1f), 2f, gravel);                       // the jetty
            Strip(p, O + C_Dir(208f) * 38f, new Vector3(bh.CenterCell.x + 0.5f, 0f, bh.maxZ + 1.5f), 3f, gravel);
            // the park keeper's hut
            CellRect hut = new CellRect(park.maxX - 36, park.maxZ - 32, 13, 10);
            foreach (IntVec3 c in hut) p.Clear(c);
            Walls(p, hut, gravel);
            Gap(p, new IntVec3(hut.CenterCell.x, 0, hut.minZ), true, 3);
            for (int x = hut.minX + 2; x <= hut.maxX - 2; x += 3) Most(p, F("KeepersTools"), x, hut.maxZ - 1, 0.9f);
            Put(p, F("LawnMower"), hut.minX + 2, hut.minZ + 2); Put(p, F("LawnMower"), hut.minX + 4, hut.minZ + 2);
            Put(p, F("Bench"), hut.maxX - 2, hut.minZ + 2); Put(p, F("FlowerUrn"), hut.CenterCell.x + 3, hut.minZ - 2); Put(p, F("FlowerUrn"), hut.CenterCell.x - 3, hut.minZ - 2);
            Strip(p, O + C_Dir(40f) * 38f, new Vector3(hut.CenterCell.x + 0.5f, 0f, hut.minZ - 1.5f), 3f, gravel);
            // (round 39 of the perfect cesspit: the four quarters of lawn were empty)
            // north-west, the rose garden: rings of beds round an urn, gravel walks between, benches facing in
            Vector3 rg = new Vector3(cx - 62.5f, 0f, cz + 62.5f);
            if (park.Contains(rg.ToIntVec3()) && rg.x - 16f > park.minX && rg.z + 16f < park.maxZ)
            {
                C_Annulus(p, rg, 0f, 2.6f, gravel); C_Annulus(p, rg, 2.6f, 6f, p.lo); C_Annulus(p, rg, 6f, 8f, gravel);
                C_Annulus(p, rg, 8f, 11.5f, p.lo); C_Annulus(p, rg, 11.5f, 13.5f, gravel);
                for (int k = 0; k < 4; k++) Strip(p, rg + C_Dir(k * 90f + 45f) * 2f, rg + C_Dir(k * 90f + 45f) * 13f, 1.5f, gravel);
                Put(p, F("FlowerUrn"), rg.ToIntVec3().x, rg.ToIntVec3().z);
                for (int k = 0; k < 4; k++) { IntVec3 c = (rg + C_Dir(k * 90f) * 15f).ToIntVec3(); Put(p, F("Bench"), c.x, c.z); IntVec3 u = (rg + C_Dir(k * 90f + 45f) * 15f).ToIntVec3(); Put(p, F("FlowerUrn"), u.x, u.z); }
            }
            // north-east, the refreshment pavilion off the east avenue: open to the south, its counter at the back,
            // tables out on the gravel, the ice-cream kiosk by it
            CellRect pav = new CellRect(cx + 50, cz + 14, 26, 13);
            if (pav.maxX < park.maxX - 4 && !pav.Overlaps(hut.ExpandedBy(3)))
            {
                foreach (IntVec3 c in pav.ExpandedBy(5)) if (!p.Solid(c) && park.Contains(c)) p.Floor(c, gravel);
                foreach (IntVec3 c in pav) p.Clear(c);
                foreach (IntVec3 c in pav.EdgeCells) if (c.z != pav.minZ) p.Wall(c);
                for (int x = pav.minX; x <= pav.maxX; x += 5) Post(p, new IntVec3(x, 0, pav.minZ));
                for (int x = pav.minX + 2; x <= pav.maxX - 2; x++) Put(p, F("Counter"), x, pav.maxZ - 3);
                Put(p, F("Gasolier"), pav.CenterCell.x, pav.CenterCell.z - 1);
                for (int x = pav.minX + 3; x <= pav.maxX - 3; x += 6)
                    for (int z = pav.minZ + 2; z <= pav.maxZ - 6; z += 4) { Put(p, F("CafeTable"), x, z); Most(p, F("BentwoodChair"), x - 1, z, 0.8f); Most(p, F("BentwoodChair"), x + 1, z, 0.8f); }
                for (int x = pav.minX + 2; x <= pav.maxX - 2; x += 6) { Put(p, F("CafeTable"), x, pav.minZ - 3); Most(p, F("BentwoodChair"), x + 1, pav.minZ - 3, 0.7f); }
                Put(p, F("IceCreamKiosk"), pav.minX - 3, pav.minZ + 4);
            }
            // south-east, the bowling green: a square of fine lawn inside a low box hedge, benches along its north
            CellRect bg = new CellRect(cx + 44, park.minZ + 18, 38, 34);
            if (bg.maxX < park.maxX - 4 && bg.maxZ < cz - 20)
            {
                foreach (IntVec3 c in bg) if (!p.Solid(c)) p.Floor(c, p.main);
                foreach (IntVec3 c in bg.ExpandedBy(1).EdgeCells) if (!(c.z == bg.maxZ + 1 && Mathf.Abs(c.x - bg.CenterCell.x) <= 1)) Put(p, F("BoxHedge"), c.x, c.z);
                foreach (IntVec3 c in bg.ExpandedBy(3).EdgeCells) if (!p.Solid(c)) p.Floor(c, gravel);
                for (int x = bg.minX + 2; x <= bg.maxX - 2; x += 6) Most(p, F("Bench"), x, bg.maxZ + 4, 0.85f);
                // (round 348) the last game on the green, never finished: down each rink a head of woods round the jack,
                // a mat at the end with a wood still on it, the measure run out
                ThingDef bowlsD = F("LawnBowls");
                if (bowlsD != null)
                    for (int x = bg.minX + 3; x <= bg.maxX - 3; x += 6)
                    {
                        if (Chance(0.8f)) Put(p, bowlsD, x + Rand.RangeInclusive(-1, 1), bg.CenterCell.z + Rand.RangeInclusive(2, 12));
                        if (Chance(0.55f)) Put(p, bowlsD, x + Rand.RangeInclusive(-1, 1), bg.minZ + Rand.RangeInclusive(3, 8));
                    }
            }
            // (round 348 of the perfect cesspit: the open lawns between the avenues were bare) picnics left out on the
            // grass, well away from the paths and the beds, now and then two together
            ThingDef rugD = F("PicnicRug");
            if (rugD != null)
                for (int z = park.minZ + 8; z <= park.maxZ - 8; z += 10)
                    for (int x = park.minX + 8; x <= park.maxX - 8; x += 10)
                    {
                        IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                        if (!c.InBounds(p.map) || p.Solid(c) || p.Middle(c) || c.GetTerrain(p.map) != p.main || bg.ExpandedBy(4).Contains(c)) continue;
                        bool near = false;
                        for (int dx = -4; dx <= 4 && !near; dx++)
                            for (int dz = -4; dz <= 4 && !near; dz++)
                            {
                                IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                                if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null || q.GetTerrain(p.map) == p.hi) near = true;
                            }
                        if (near || !Chance(0.4f)) continue;
                        Put(p, rugD, c.x, c.z);
                        if (Chance(0.25f))
                        {
                            IntVec3 d = new IntVec3(c.x + (Rand.Bool ? 3 : -3), 0, c.z + Rand.RangeInclusive(-1, 1));
                            if (d.InBounds(p.map) && !p.Solid(d) && d.GetTerrain(p.map) == p.main) Put(p, rugD, d.x, d.z);
                        }
                    }
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            // (round 398) beside the avenues, on the grass's edge, what the audience dropped and never came back for: a
            // straw boater, a parasol, a child's ball, a glove, a purse; out on the open lawns, where nobody walks, the
            // lugworms' casts, coiled heaps of silt in rows across the mower's stripes
            {
                ThingDef lost = F("LostProperty"), casts = F("WormCasts");
                for (int gx = 4; gx < p.map.Size.x - 4; gx += 6)
                    for (int gz = 4; gz < p.map.Size.z - 4; gz += 6)
                    {
                        IntVec3 c = new IntVec3(gx + Rand.RangeInclusive(-2, 2), 0, gz + Rand.RangeInclusive(-2, 2));
                        if (!p.In(c) || p.Solid(c) || c.GetEdifice(p.map) != null || p.Middle(c)) continue;
                        TerrainDef tt = c.GetTerrain(p.map);
                        if (tt != p.main && tt != p.lo) continue;
                        float path = 99f; bool crowded = false;
                        foreach (IntVec3 o in GenRadial.RadialCellsAround(c, 5f, true))
                        {
                            if (!o.InBounds(p.map)) continue;
                            float dd = Mathf.Sqrt((o.x - c.x) * (o.x - c.x) + (o.z - c.z) * (o.z - c.z));
                            if (o.GetTerrain(p.map) == p.hi && dd < path) path = dd;
                            if (dd <= 2f && o.GetEdifice(p.map) != null) crowded = true;
                        }
                        if (crowded) continue;
                        ThingDef t = path >= 1.5f && path <= 3f && tt == p.main ? lost : path > 5f ? casts : null;
                        if (t == null || !Chance(t == lost ? 0.45f : 0.35f) || !G_Room(p, t, c, 1) || !G_Joined(p, c, 60)) continue;
                        Put(p, t, c.x, c.z);
                    }
            }
            // (round 478) still bare: the bed of the boating lake, the rose garden's beds and the slope by the keeper's
            // hut, and patches of the open lawns. On the lake bed, the model yachts the children sailed, keeled over where the water left them, and the
            // lilies dried flat on the mud; in the rose garden's beds, the roses run wild; and round the hut, the leaves
            // the keeper raked into heaps and never carted. Never near the middle or crowding what is down
            {
                ThingDef yachtD = F("ModelYachts"), lilyD = F("DryLilies"), roseD = F("RoseBeds"), leafD = F("RakedLeaves"), dandD = F("Dandelions");
                Vector3 isle = L + new Vector3(-4f, 0f, -2f), hutV = new Vector3(hut.CenterCell.x, 0f, hut.CenterCell.z);
                bool roses = park.Contains(rg.ToIntVec3()) && rg.x - 16f > park.minX && rg.z + 16f < park.maxZ;
                for (int z = 8; z < p.H - 8; z += 5)
                    for (int x = 8; x < p.W - 8; x += 5)
                    {
                        IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                        if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                        if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                        Vector3 v = p.V(c);
                        TerrainDef tt = c.GetTerrain(p.map);
                        ThingDef what = null;
                        if (wet(v) && tt == p.lo && (v - isle).magnitude > 5f) what = Chance(0.3f) ? yachtD : Chance(0.55f) ? lilyD : null;
                        else if (roses && tt == p.lo && (v - rg).magnitude < 12f) { if (Chance(0.7f)) what = roseD; }
                        else if ((v - hutV).magnitude < 26f && !hut.ExpandedBy(2).Contains(c) && (tt == p.main || tt == p.lo)) { if (Chance(0.5f)) what = leafD; }
                        else if (tt == p.main && Chance(0.09f)) what = dandD;                         // and on the open lawns, the dandelions the mowers missed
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
            // (round 528) the gravel walks themselves were the barest ground left: down them now the concert programmes
            // the wind took out of people's hands, near the bandstand and along the grass beside the walks, and further
            // out, where the nannies sat, the hopscotch grids the children chalked on the gravel. Never on a bed, the
            // lake or near the middle, never crowding anything down
            {
                ThingDef progD = F("Programmes"), hopD = F("Hopscotch");
                Vector3 band = B;
                for (int z = 6; z < p.H - 6; z += 5)
                    for (int x = 6; x < p.W - 6; x += 5)
                    {
                        IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                        if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                        if (c.InHorDistOf(p.mid, p.keep + 4f)) continue;
                        TerrainDef tt = c.GetTerrain(p.map);
                        float fromBand = (p.V(c) - band).magnitude;
                        ThingDef what = null;
                        if (tt == gravel)
                        {
                            if (fromBand > 48f && Chance(0.2f)) what = hopD;
                            else if (Chance(fromBand < 48f ? 0.45f : 0.2f)) what = progD;
                        }
                        else if (tt == p.main && fromBand < 60f && Chance(0.15f))
                        {
                            bool byWalk = false;
                            foreach (IntVec3 o in GenRadial.RadialCellsAround(c, 3f, true))
                                if (o.InBounds(p.map) && o.GetTerrain(p.map) == gravel) { byWalk = true; break; }
                            if (byWalk) what = progD;
                        }
                        if (what == null || H_Near(p, c, 1) > 0 || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                        Put(p, what, c.x, c.z);
                    }
                // and out on the open lawns where there was still nothing within six cells, the daisies the mowers left
                // round the edge of the low patches, a chain of them made and dropped
                ThingDef daisyD = F("DaisyChains");
                for (int z = 6; z < p.H - 6; z += 4)
                    for (int x = 6; x < p.W - 6; x += 4)
                    {
                        IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                        if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                        if (c.InHorDistOf(p.mid, p.keep + 4f) || wet(p.V(c))) continue;
                        TerrainDef tt = c.GetTerrain(p.map);
                        if (tt != p.main && tt != p.lo) continue;
                        if (H_Near(p, c, 6) > 0 || !Chance(0.7f) || !G_Room(p, daisyD, c, 0) || !G_Joined(p, c, 60)) continue;
                        Put(p, daisyD, c.x, c.z);
                    }
            }
        }

        // a line of wax figures on their plinths against a wall at z (dz: into the room), a velvet rope in front of them,
        // left open where a door is
        static void C_Figures(PitPlan p, int x0, int x1, int z, int dz, int step, List<int> doors)
        {
            ThingDef fig = F(PitWaxworks.FigureDef), rope = F("RopePost");
            for (int x = x0; x <= x1; x++)
            {
                bool door = false;
                if (doors != null) foreach (int d in doors) if (Mathf.Abs(x - d) < 5) door = true;
                if (door) continue;
                if ((x - x0) % step == 0) { if (!p.Solid(new IntVec3(x, 0, z))) p.Floor(new IntVec3(x, 0, z), p.hi); Most(p, fig, x, z, 0.92f); }
                if ((x - x0) % 2 == 0) Most(p, rope, x, z + 2 * dz, 0.85f);
            }
        }

        // THE DROWNED WAXWORKS. "Velvet ropes on brass posts, and a long gallery of wax figures of people nobody remembers
        // any more, kings and lifeboatmen and a famous swimmer ... with a faded card at the feet of each; a tray of glass
        // eyes, a chamber of horrors behind a curtain, and at the back the workshop where the heads were made."
        //  - the foyer across the front: the pay box, turnstiles, benches and palms;
        //  - the long gallery behind it the width of the building: figures (PitWaxworks') on plinths down both walls and
        //    back to back down the middle, velvet ropes before them all;
        //  - the rotunda round the hole, its famous figures in a ring behind a rope; the hall of kings west of it, the
        //    hall of heroes east (lifeboatmen, the swimmer), a throne at the end of the kings';
        //  - at the back: the chamber of horrors (dark, its door hung with a black curtain: tableaux behind bars), the
        //    gallery of the forgotten in ranks, and the workshop: shelves of heads, the modellers' benches, trays of glass
        //    eyes, the wax pots warm on their burners.
        static void WaxworksLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, Mathf.Min(p.W - 30, 184), Mathf.Min(p.H - 36, 146));
            Walls(p, b, p.main);
            int cx = p.mid.x, cz = p.mid.z, f = b.minZ + 12, g = cz - 21, h = cz + 21;
            ThingDef fig = F(PitWaxworks.FigureDef), rope = F("RopePost");
            // the foyer
            Fill(p, Span(b.minX + 1, b.minZ + 1, b.maxX - 1, f - 1), p.hi);
            HWall(p, b.minX, b.maxX, f);
            Gap(p, new IntVec3(cx, 0, b.minZ), true, 5); Gap(p, new IntVec3(cx, 0, f), true, 5);
            Put(p, F("TicketBooth"), cx - 7, b.minZ + 4);
            for (int z = b.minZ + 3; z <= f - 3; z += 2) { Most(p, F("RopePost"), cx - 4, z, 0.9f); Most(p, F("RopePost"), cx + 4, z, 0.9f); }   // the queue
            for (int x = b.minX + 4; x <= b.maxX - 4; x += 4) if (Mathf.Abs(x - cx) > 12) Most(p, (x / 4) % 3 == 0 ? F("PottedPalm") : F("Bench"), x, f - 1, 0.8f);
            for (int x = cx + 10; x <= cx + 22; x++) Put(p, F("Counter"), x, b.minZ + 6);                       // the cloakroom
            // the long gallery
            List<int> gDoors = new List<int> { cx, b.minX + 14, b.maxX - 14 };
            C_Figures(p, b.minX + 3, b.maxX - 3, f + 1, 1, 3, new List<int> { cx });
            C_Figures(p, b.minX + 3, b.maxX - 3, g - 1, -1, 3, gDoors);
            int zm = (f + g) / 2;
            for (int x0 = b.minX + 12; x0 < b.maxX - 12; x0 += 32)
            {
                int x1 = Mathf.Min(x0 + 24, b.maxX - 12);
                List<int> skip = new List<int> { cx };
                C_Figures(p, x0, x1, zm, -1, 3, skip); C_Figures(p, x0, x1, zm + 1, 1, 3, skip);
            }
            HWall(p, b.minX, b.maxX, g);
            foreach (int d in gDoors) Gap(p, new IntVec3(d, 0, g), true, d == cx ? 5 : 3);
            // the rotunda round the hole
            RoundRoom(p, p.MidV, 16f, FourWays, 4f);
            for (float a = 0f; a < 360f; a += 360f / 30f)
            {
                if (Mathf.Abs(Mathf.DeltaAngle(a, Mathf.Round(a / 90f) * 90f)) < 11f) continue;
                IntVec3 c = At(p, a, 14f); p.Floor(c, p.hi); Most(p, fig, c.x, c.z, 0.95f);
            }
            for (float a = 0f; a < 360f; a += 10.5f)
            {
                if (Mathf.Abs(Mathf.DeltaAngle(a, Mathf.Round(a / 90f) * 90f)) < 13f) continue;
                IntVec3 c = At(p, a, 11.5f); Most(p, rope, c.x, c.z, 0.9f);
            }
            // the hall of kings (west) and the hall of heroes (east)
            int wx = cx - 26, ex = cx + 26;
            VWall(p, wx, g, h); VWall(p, ex, g, h);
            Gap(p, new IntVec3(wx, 0, cz), false, 3); Gap(p, new IntVec3(ex, 0, cz), false, 3);
            C_Figures(p, b.minX + 6, wx - 3, g + 1, 1, 3, new List<int> { b.minX + 14 });
            C_Figures(p, b.minX + 6, wx - 3, h - 1, -1, 3, new List<int> { b.minX + 14 });
            C_Figures(p, ex + 3, b.maxX - 6, g + 1, 1, 3, new List<int> { b.maxX - 14 });
            C_Figures(p, ex + 3, b.maxX - 6, h - 1, -1, 3, new List<int> { b.maxX - 14 });
            for (int x0 = b.minX + 12; x0 < wx - 8; x0 += 26) { C_Figures(p, x0, Mathf.Min(x0 + 18, wx - 8), cz, -1, 3, null); C_Figures(p, x0, Mathf.Min(x0 + 18, wx - 8), cz + 1, 1, 3, null); }
            for (int x0 = ex + 8; x0 < b.maxX - 6; x0 += 26) { C_Figures(p, x0, Mathf.Min(x0 + 18, b.maxX - 6), cz, -1, 3, null); C_Figures(p, x0, Mathf.Min(x0 + 18, b.maxX - 6), cz + 1, 1, 3, null); }
            Fill(p, Span(b.minX + 1, cz - 4, b.minX + 5, cz + 4), p.hi);                                           // the kings' dais
            Put(p, F("WaxThrone"), b.minX + 2, cz); Put(p, fig, b.minX + 2, cz + 2); Put(p, fig, b.minX + 2, cz - 2);
            for (int z = cz - 5; z <= cz + 5; z += 2) Most(p, rope, b.minX + 7, z, 0.9f);
            foreach (int vx in new[] { wx + 3, ex - 3 })                                                              // the vestibules
                for (int z = g + 4; z <= h - 4; z += 6) if (Mathf.Abs(z - cz) >= 4) Most(p, (z / 6) % 2 == 0 ? F("PottedPalm") : F("Bench"), vx, z, 0.8f);
            // the back: the chamber of horrors, the gallery of the forgotten, the workshop
            HWall(p, b.minX, b.maxX, h);
            int hx = cx - 30, kx = cx + 30, hd = b.minX + 14;
            VWall(p, hx, h, b.maxZ); VWall(p, kx, h, b.maxZ);
            Gap(p, new IntVec3(cx, 0, h), true, 5); Gap(p, new IntVec3(hd, 0, h), true, 3); Gap(p, new IntVec3(b.maxX - 14, 0, h), true, 3);
            Gap(p, new IntVec3(kx, 0, h + 10), false, 3);
            CellRect horrors = Span(b.minX + 1, h + 1, hx - 1, b.maxZ - 1);
            Fill(p, horrors, p.lo);
            for (int x = horrors.minX + 2; x <= horrors.maxX - 2; x += 4) Most(p, F("CellTableau"), x, horrors.maxZ, 0.9f);
            for (int z = horrors.minZ + 8; z <= horrors.maxZ - 4; z += 4) Most(p, F("CellTableau"), horrors.minX, z, 0.9f);
            for (int z = horrors.minZ + 8; z <= horrors.maxZ - 8; z += 8)                                         // figures in their little scenes
            {
                for (int x = horrors.minX + 10; x <= horrors.maxX - 6; x += 9)
                {
                    VWall(p, x - 2, z - 1, z + 1); VWall(p, x + 2, z - 1, z + 1); HWall(p, x - 2, x + 2, z + 2);
                    Put(p, fig, x, z + 1); Most(p, fig, x - 1, z, 0.5f);
                    Most(p, rope, x - 1, z - 2, 0.9f); Most(p, rope, x + 1, z - 2, 0.9f);
                }
            }
            CellRect forgotten = Span(hx + 1, h + 1, kx - 1, b.maxZ - 1);
            for (int z = h + 5; z <= b.maxZ - 3; z += 5)
                for (int x = forgotten.minX + 2; x <= forgotten.maxX - 2; x += 3)
                {
                    if (Mathf.Abs(x - cx) < 3) continue;
                    p.Floor(new IntVec3(x, 0, z), p.hi);
                    Most(p, fig, x, z, 0.8f);
                }
            CellRect shop = Span(kx + 1, h + 1, b.maxX - 1, b.maxZ - 1);
            Fill(p, shop, p.lo);
            Along(p, F("HeadShelf"), shop, 2, 0.85f);
            for (int z = shop.minZ + 5; z <= shop.maxZ - 5; z += 6)
                for (int x = shop.minX + 5; x <= shop.maxX - 5; x += 5) { Most(p, F("WaxBench"), x, z, 0.85f); Most(p, F("EyeTray"), x + 1, z, 0.6f); }
            Put(p, F("WaxPot"), shop.CenterCell.x - 2, shop.maxZ - 4); Put(p, F("WaxPot"), shop.CenterCell.x + 6, shop.maxZ - 4);
            Put(p, F("EyeTray"), cx - 6, b.minZ + 6);                                                               // one left out in the foyer
            // (round 100) the waxworks stands in its town: the street past its doors, the terraces round about
            tHighStreet = true;                                                                    // (round 135) the waxworks stands on a high street
            T_Around(p, new List<CellRect> { b });
            ClearDoors(p);
            for (int k = -1; k <= 1; k++) Put(p, F("HorrorsCurtain"), hd + k, h);                                   // the curtain over the horrors' door
            Unshut(p);
            p.Rim(4f);
        }

        // THE DROWNED PAWNSHOP. "Three brass balls over the door gone green, a long counter with a brass grille and a
        // little window in it, the broker's ledger open on the counter, and shelves to the ceiling of things that were
        // pledged and never redeemed ... each with its ticket tied on with string. The sign on the door says back soon."
        //  - the street outside with its lamps, the terrace of other shops across it;
        //  - the shop: its window either side of the door full of forfeit rings and watches, the three balls over the
        //    door; inside, the pawn boxes, little cubicles so nobody pawning need see anybody else, each with its window
        //    in the grille of the counter (PitPawnshop's); behind the counter the safes and the clerks' desks, shelves of
        //    pledges, and the door to the broker's back room, his own shelf of parcels in it;
        //  - and behind the shop the stores, going on and on: room after room through doorways, each of its own kind of
        //    pledge (shelves of everything, rails of Sunday coats, fiddles on the walls, safes, furniture), round a light
        //    well with a railing where the hole goes down.
        static void PawnshopLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, Mathf.Min(p.W - 30, 176), Mathf.Min(p.H - 80, 150));
            b = new CellRect(b.minX, b.minZ + 8, b.Width, b.Height);
            int cx = p.mid.x, S = b.minZ + 19, K = b.minZ + 10;
            // the street and the terrace across it
            Fill(p, Span(b.minX - 14, b.minZ - 14, b.maxX + 14, b.minZ - 1), p.hi);
            for (int x = b.minX - 6; x <= b.maxX + 6; x += 16) Most(p, F("IronLamppost"), x, b.minZ - 2, 0.9f);
            for (int x0 = Mathf.Max(b.minX - 12, 10); x0 + 24 <= Mathf.Min(b.maxX + 14, p.W - 10); x0 += 26)
            {
                if (b.minZ - 29 < 9) break;                                                   // no room for the terrace on a small layer
                CellRect sh = new CellRect(x0, b.minZ - 29, 24, 15);
                p.Box(sh, true, p.lo, 0, 0.05f);
                Gap(p, new IntVec3(sh.CenterCell.x, 0, sh.maxZ), true, 3);
                for (int x = sh.minX + 3; x <= sh.maxX - 3; x++) Most(p, F("Counter"), x, sh.minZ + 5, 0.8f);
            }
            Walls(p, b, p.main);
            // the shop front
            Gap(p, new IntVec3(cx, 0, b.minZ), true, 3);
            Put(p, F("ThreeBalls"), cx + 3, b.minZ - 1);
            for (int x = cx - 22; x <= cx + 22; x += 2) if (Mathf.Abs(x - cx) > 4) Most(p, F("WindowDisplay"), x, b.minZ + 1, 0.9f);
            VWall(p, cx - 33, b.minZ, S); VWall(p, cx + 33, b.minZ, S); HWall(p, cx - 33, cx + 33, S);
            // the pawn boxes and the counter with its grille
            ThingDef pc = F(PitPawnshop.CounterDef);
            for (int k = 0; k < 10; k++)
            {
                int x0 = cx - 30 + 6 * k;
                VWall(p, x0, b.minZ + 5, K - 1);
                Put(p, pc, x0 + 3, K);
            }
            VWall(p, cx + 30, b.minZ + 5, K - 1);
            for (int x = cx - 32; x <= cx + 32; x++) if (x != cx + 31 && x != cx + 32) Put(p, F("Counter"), x, K);
            // the broker's side
            Put(p, F("PawnSafe"), cx - 31, S - 2); Put(p, F("PawnSafe"), cx - 28, S - 2);
            Put(p, F("LedgerDesk"), cx - 8, K + 3); Put(p, F("LedgerDesk"), cx + 8, K + 3);
            for (int x = cx - 24; x <= cx + 14; x++) Most(p, F("PledgeShelf"), x, S - 1, 0.9f);
            Gap(p, new IntVec3(cx - 14, 0, S), true, 3);
            // the stores behind: a grid of rooms
            int top = b.maxZ, cols = Mathf.Max(3, b.Width / 24), rows = Mathf.Max(3, (top - S) / 20);
            float cw = b.Width / (float)cols, rh = (top - S) / (float)rows;
            int[] xs = new int[cols + 1], zs = new int[rows + 1];
            for (int i = 0; i <= cols; i++) xs[i] = b.minX + Mathf.RoundToInt(i * cw + (i > 0 && i < cols ? Rand.Range(-5f, 5f) : 0f));
            for (int j = 0; j <= rows; j++) zs[j] = S + Mathf.RoundToInt(j * rh + (j > 0 && j < rows ? Rand.Range(-4f, 4f) : 0f));
            xs[cols] = b.maxX; zs[rows] = top;
            for (int i = 1; i < cols; i++) VWall(p, xs[i], S, top);
            for (int j = 1; j < rows; j++) HWall(p, b.minX, b.maxX, zs[j]);
            for (int i = 1; i < cols; i++) for (int j = 0; j < rows; j++) if (zs[j + 1] - zs[j] > 6) Gap(p, new IntVec3(xs[i], 0, Rand.Range(zs[j] + 3, zs[j + 1] - 2)), false, 3);
            for (int j = 1; j < rows; j++) for (int i = 0; i < cols; i++) if (Chance(0.7f)) Gap(p, new IntVec3(Rand.Range(xs[i] + 3, xs[i + 1] - 2), 0, zs[j]), true, 3);
            // the wings either side of the shop are stores too, reached from behind
            Gap(p, new IntVec3((b.minX + cx - 33) / 2, 0, S), true, 3); Gap(p, new IntVec3((b.maxX + cx + 33) / 2 - 4, 0, S), true, 3);
            // the light well
            p.Disc(p.MidV, 13.5f, delegate(IntVec3 c) { p.Clear(c); p.Floor(c, p.hi); });
            for (float a = 0f; a < 360f; a += 6f)
            {
                if (Mathf.Abs(Mathf.DeltaAngle(a, Mathf.Round((a - 45f) / 90f) * 90f + 45f)) < 9f) continue;
                IntVec3 c = At(p, a, 9.6f); if (((c.x + c.z) & 1) == 0) Post(p, c);
            }
            // the broker's back room
            CellRect br = Span(cx + 18, S, cx + 33, S + 12);
            foreach (IntVec3 c in br) p.Clear(c);
            foreach (IntVec3 c in br) p.Floor(c, p.main);
            foreach (IntVec3 c in br.EdgeCells) p.Wall(c);
            Gap(p, new IntVec3(cx + 25, 0, S), true, 3);
            // fill the stores, each room with its own kind of pledge
            List<CellRect> rooms = new List<CellRect>();
            for (int i = 0; i < cols; i++) for (int j = 0; j < rows; j++) rooms.Add(Span(xs[i], zs[j], xs[i + 1], zs[j + 1]));
            rooms.Add(Span(b.minX, b.minZ, cx - 33, S)); rooms.Add(Span(cx + 33, b.minZ, b.maxX, S));
            ThingDef shelf = F("PledgeShelf"), coats = F("PledgedCoats"), fiddles = F("FiddleRack"), safe = F("PawnSafe");
            ThingDef[] furniture = { F("Gramophone"), F("MantelClocks"), F("DollsHouse"), shelf, fiddles, F("Gramophone") };
            foreach (CellRect r in rooms)
            {
                if (r.ContractedBy(1).Overlaps(br) || r.ContractedBy(1).Width < 5 || r.ContractedBy(1).Height < 5) continue;
                int kind = Rand.Range(0, 6);
                if (kind == 2) Along(p, fiddles, r, 1, 0.85f);
                else if (kind == 3) Along(p, safe, r, 3, 0.8f);
                else Along(p, shelf, r, 1, 0.55f);
                // (round 30 of the perfect cesspit: the rows a stride apart and broken by a cross aisle down the middle of
                //  every room, not packed three to a stride wall to wall: there were 4600 shelves, nowhere to stand)
                int mid = (r.minX + r.maxX) / 2;
                for (int z = r.minZ + 4; z <= r.maxZ - 4; z += 5)
                    for (int x = r.minX + 4; x <= r.maxX - 4; x++)
                    {
                        if (new IntVec3(x, 0, z).InHorDistOf(p.mid, 14f) || Mathf.Abs(x - mid) <= 1) continue;
                        if (kind == 4) { if ((x - r.minX) % 4 == 0) Most(p, furniture[Rand.Range(0, furniture.Length)], x, z, 0.6f); }
                        else if (kind == 1) Most(p, coats, x, z, 0.8f);
                        else if (kind == 3) { if ((x - r.minX) % 4 == 0) Most(p, F("MantelClocks"), x, z, 0.75f); }
                        else if (kind == 5 && (x - r.minX) % 6 == 0) continue;
                        else Most(p, shelf, x, z, 0.8f);
                    }
                // a sorting table in the cross aisle of some rooms, a pledge or two set down on it to be shelved
                if (r.Width > 12 && r.Height > 12 && Chance(0.5f)) Most(p, F("PawnSortingTable"), mid, r.CenterCell.z, 1f);
            }
            // (round 101) the pawnshop stands in its town: its own street and the shops across it kept, and round the rest the
            // back lanes and terraces of the streets behind
            tHighStreet = true;                                                                    // (round 135) the pawnshop stands on a high street
            T_Around(p, new List<CellRect> { b, Span(Mathf.Max(1, b.minX - 14), Mathf.Max(1, b.minZ - 30), Mathf.Min(p.W - 2, b.maxX + 14), b.minZ - 1) });
            ClearDoors(p);
            for (int x = br.minX + 1; x <= br.maxX - 1; x += 2) Most(p, F("BrokersShelf"), x, br.maxZ - 1, 0.95f);
            for (int z = br.minZ + 3; z <= br.maxZ - 2; z += 2) Most(p, F("BrokersShelf"), br.maxX - 1, z, 0.9f);
            Unshut(p);
            p.Rim(4f);
        }

        // THE DROWNED WEATHER STATION. "A little coastal weather station, sunk whole: white louvred instrument screens on
        // their legs in the yard, rain gauges, a wind vane on the roof and an anemometer still turning in the current,
        // barometers on the wall inside, chart drawers, and on the desk the forecast book, open."
        //  - a headland of rough turf above a rocky coast, crossed by dry-stone field walls, a lane coming down to it;
        //  - round the hole the instrument enclosure inside its paling fence: the screens (PitWeather's) in a row on the
        //    north side, the rain gauges sunk in the turf on the south, the anemometer mast, the sunshine recorder on its
        //    pillar, gravel paths;
        //  - the station house north of it: the office (the forecaster's desk with the book open, barometers along the
        //    wall, the chart drawers, the wireless) and the observer's quarters; a store shed beside it;
        //  - down by the cliff the signal mast with the storm cone hoisted, and the lookout with its telescope.
        static void WeatherLayout(PitPlan p)
        {
            p.ownExtras = true;
            TerrainDef turf = C_Terrain("OS_PitParkLawn", p.lo), gravel = p.hi, boards = p.main;
            Perlin n = new Perlin(0.04, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            foreach (IntVec3 c in p.map.AllCells) p.Floor(c, n.GetValue(c.x, 0, c.z) > 0.5 ? p.lo : turf);
            int cx = p.mid.x, cz = p.mid.z;
            Vector3 heart = new Vector3(cx + 0.5f, 0f, cz + 10.5f);
            // the coast: rock along the south, ragged
            Perlin coast = new Perlin(0.05, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            int cliff = Mathf.RoundToInt(p.H * 0.1f), down = Mathf.Min(72, cz - cliff - 18);       // the cliff's line, and how far down to it the lookout is
            foreach (IntVec3 c in p.map.AllCells)
                if (c.z < cliff + (float)coast.GetValue(c.x, 0, 0) * 10f) p.Rock(c);

            // boulders on the headland
            for (int k = 0; k < 40; k++)
            {
                Vector3 at = new Vector3(Rand.Range(10f, p.W - 10f), 0f, Rand.Range(cliff + 12f, p.H - 10f));
                if ((at - heart).magnitude < 60f) continue;
                p.Disc(at, Rand.Range(0.8f, 2.4f), delegate(IntVec3 c) { p.Rock(c); });
            }
            // dry-stone field walls, a gateway in each now and then
            for (int k = 0; k < 6; k++)
            {
                bool across = k % 2 == 0;
                Vector3 at = across ? new Vector3(12f, 0f, Rand.Range(cliff + 30f, p.H - 25f)) : new Vector3(Rand.Range(25f, p.W - 25f), 0f, p.H - 12f);
                float head = across ? 0f : 270f;
                int sinceGate = Rand.Range(0, 20);
                for (int s = 0; s < 400; s++)
                {
                    head += Rand.Range(-6f, 6f);
                    head = across ? Mathf.Clamp(head, -25f, 25f) : Mathf.Clamp(head, 245f, 295f);
                    at += C_Dir(head) * 0.8f;
                    if (at.x < 12f || at.x > p.W - 12f || at.z < cliff + 20f || at.z > p.H - 12f) break;      // the ends left open, short of the rim and the cliff
                    if ((at - heart).magnitude < 62f) { sinceGate = 0; continue; }
                    if (++sinceGate % 30 < 4) continue;
                    p.Wall(at.ToIntVec3());
                }
            }
            // the lane down to the house
            CellRect house = Span(cx - 19, cz + 30, cx + 19, cz + 48);
            Strip(p, new Vector3(cx + 46f, 0f, p.H - 6f), new Vector3(cx + 28f, 0f, house.maxZ + 8f), 3f, p.lo);
            Strip(p, new Vector3(cx + 28f, 0f, house.maxZ + 8f), new Vector3(cx + 12.5f, 0f, house.maxZ + 1.5f), 3f, p.lo);
            // the enclosure
            CellRect yard = Span(cx - 24, cz - 20, cx + 24, cz + 20);
            Fill(p, yard, turf);
            foreach (IntVec3 c in yard.EdgeCells)
            {
                bool gate = (c.z == yard.maxZ && Mathf.Abs(c.x - cx) <= 2) || (c.z == yard.minZ && Mathf.Abs(c.x - cx) <= 1);
                if (!gate && ((c.x + c.z) & 1) == 0) Post(p, c);
            }
            C_Annulus(p, p.MidV, 10f, 11.6f, gravel);
            Strip(p, new Vector3(cx + 0.5f, 0f, yard.maxZ), new Vector3(cx + 0.5f, 0f, cz + 11f), 2f, gravel);
            Strip(p, new Vector3(cx + 0.5f, 0f, yard.minZ), new Vector3(cx + 0.5f, 0f, cz - 11f), 2f, gravel);
            Strip(p, new Vector3(yard.minX + 3f, 0f, cz + 14.5f), new Vector3(yard.maxX - 2f, 0f, cz + 14.5f), 1f, gravel);
            foreach (int dx in new[] { -18, -10, 10, 18 }) Put(p, F(PitWeather.ScreenDef), cx + dx, cz + 15);
            foreach (int[] g in new[] { new[] { -19, -15 }, new[] { -13, -15 }, new[] { 13, -15 }, new[] { 19, -15 }, new[] { -19, -9 }, new[] { 19, -9 } })
                Put(p, F("RainGauge"), cx + g[0], cz + g[1]);
            Pad(p, new Vector3(cx + 20.5f, 0f, cz + 2.5f), 1.6f, gravel); Put(p, F("SunshineRecorder"), cx + 20, cz + 2);
            Pad(p, new Vector3(cx - 19.5f, 0f, cz + 3.5f), 1.6f, gravel); Put(p, F("Anemometer"), cx - 20, cz + 3);
            // the station house
            Strip(p, new Vector3(cx + 0.5f, 0f, yard.maxZ + 1f), new Vector3(cx - 5.5f, 0f, house.minZ - 1f), 3f, gravel);
            foreach (IntVec3 c in house) p.Clear(c);
            Walls(p, house, boards);
            int part = cx + 6;
            VWall(p, part, house.minZ, house.maxZ); Gap(p, new IntVec3(part, 0, cz + 39), false, 3);
            Gap(p, new IntVec3(cx - 6, 0, house.minZ), true, 3); Gap(p, new IntVec3(cx + 12, 0, house.maxZ), true, 3);
            Put(p, F("ForecastDesk"), cx - 7, cz + 39);
            for (int x = house.minX + 3; x <= part - 6; x += 4) Put(p, F("Barometer"), x, house.maxZ - 1);
            for (int z = house.minZ + 3; z <= house.maxZ - 3; z += 2) Most(p, F("ChartChest"), house.minX + 1, z, 0.9f);
            Put(p, F("WirelessSet"), part - 2, house.maxZ - 1);
            Put(p, F("ChartChest"), part - 1, house.minZ + 4); Put(p, F("Barometer"), part - 1, house.minZ + 8);
            Put(p, F("BunkBed"), house.maxX - 2, house.maxZ - 3); Put(p, F("BunkBed"), house.maxX - 2, house.minZ + 3);
            Put(p, F("WirelessSet"), part + 2, house.minZ + 1);
            CellRect shed = Span(cx + 24, cz + 31, cx + 32, cz + 38);                                                 // the store shed
            foreach (IntVec3 c in shed) p.Clear(c);
            Walls(p, shed, gravel); Gap(p, new IntVec3(shed.minX, 0, shed.CenterCell.z), false, 3);
            Put(p, F("KeepersTools"), shed.maxX - 1, shed.maxZ - 1); Put(p, F("RainGauge"), shed.maxX - 1, shed.minZ + 1); Put(p, F("SawHorse"), shed.CenterCell.x + 1, shed.CenterCell.z);
            // down to the cliff: the storm cone and the lookout
            Strip(p, new Vector3(cx + 0.5f, 0f, yard.minZ - 1f), new Vector3(cx + 20.5f, 0f, cz - down + 11f), 2f, gravel);
            Pad(p, new Vector3(cx - 7.5f, 0f, cz - down * 0.65f), 2f, gravel); Put(p, F("StormCone"), cx - 8, cz - Mathf.RoundToInt(down * 0.65f));
            CellRect look = Span(cx + 14, cz - down, cx + 26, cz - down + 10);
            foreach (IntVec3 c in look.ExpandedBy(1)) p.Clear(c);
            Walls(p, look, boards); Gap(p, new IntVec3(cx + 20, 0, look.maxZ), true, 3);
            Put(p, F("LookoutGlass"), cx + 20, look.minZ + 1); Put(p, F("LedgerDesk"), look.minX + 2, look.CenterCell.z);
            R3_WeatherCountry(p, cx, cz, cliff, down);                                         // the headland round it (PitPlaces4.cs)
            // (round 441) the headland was still a sixth bare: fairy rings in the turf, the dark lush ring with its tan
            // toadstools; and on the rough ground the station's charts blown out of the office, held down by a stone, more
            // of them the nearer the house. Clear of the yard, the buildings, the paths and anything standing
            ThingDef ringsDef = F("FairyRings"), chartsDef = F("BlownCharts");
            CellRect yardK = yard.ExpandedBy(3), houseK = house.ExpandedBy(3), shedK = shed.ExpandedBy(3), lookK = look.ExpandedBy(3);
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f) || yardK.Contains(c) || houseK.Contains(c) || shedK.Contains(c) || lookK.Contains(c)) continue;
                    TerrainDef under = c.GetTerrain(p.map);
                    float fromHouse = (p.V(c) - p.V(house.CenterCell)).magnitude;
                    ThingDef what = null;
                    if (under == p.lo) { if (Chance(fromHouse < 60f ? 0.42f : 0.26f)) what = chartsDef; }
                    else if (under == turf) { if (Chance(0.3f)) what = ringsDef; else if (fromHouse < 45f && Chance(0.12f)) what = chartsDef; }
                    if (what == null) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null || q.GetTerrain(p.map) == gravel) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 503) the enclosure's turf was the barest of it: the grass minimum thermometers on their little pegs a
            // hand above the grass, in rows inside the paling (0.45); and out on the turf of the headland, well away from the
            // house, the weather balloons that came down: the burst rubber, the string, the radiosonde's white box (0.12).
            // On a step-5 grid, never beside a thing down, a path or the middle
            ThingDef thermoD = F("GrassThermometers"), balloonD = F("BurstBalloons");
            CellRect yardIn = yard.ContractedBy(2);
            for (int z = 9; z < p.H - 9; z += 5)
                for (int x = 9; x < p.W - 9; x += 5)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 1.5f) || houseK.Contains(c) || shedK.Contains(c) || lookK.Contains(c)) continue;
                    TerrainDef under = c.GetTerrain(p.map);
                    if (under != turf) continue;
                    ThingDef what = null;
                    if (yardIn.Contains(c)) { if (Chance(0.45f)) what = thermoD; }
                    else if (!yardK.Contains(c) && (p.V(c) - p.V(house.CenterCell)).magnitude > 30f && Chance(0.12f)) what = balloonD;
                    if (what == null) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null || q.GetTerrain(p.map) == gravel) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 540) the headland's turf was still the barest of it (806 of 1056 bare cells): round the house, the
            // slates the gales took off its roof, lying where they came down; along the top of the cliff, the wrack the
            // storms threw up over it; and everywhere else on the turf, cushions of sea thrift, pink, the way they grow on
            // every headland. Flat in the turf, clear of the yard, the buildings, the paths and anything standing
            ThingDef slateD = F("FallenSlates"), wrackD = F("StormWrack"), thriftD = F("SeaThrift");
            for (int z = 6; slateD != null && wrackD != null && thriftD != null && z < p.H - 6; z += 4)
                for (int x = 6; x < p.W - 6; x += 4)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f) || c.GetTerrain(p.map) != turf) continue;
                    if (yardK.Contains(c) || houseK.Contains(c) || shedK.Contains(c) || lookK.Contains(c)) continue;
                    ThingDef what;
                    int room;
                    if ((p.V(c) - p.V(house.CenterCell)).magnitude < 28f) { what = slateD; room = 4; }
                    else if (c.z < cliff + 36) { what = wrackD; room = 4; }
                    else { what = thriftD; room = 3; }
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null || q.GetTerrain(p.map) == gravel) ok = false;
                        }
                    if (!ok || H_Near(p, c, room) > 0 || !Chance(0.7f) || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            Unspeck(p, 6);                                                     // (round 212)
        }

        // THE DROWNED MOTOR GARAGE. "A motor garage on the corner of the square, sunk whole: two petrol pumps on the
        // forecourt with their glass globes still on top, a workshop with an inspection pit and a car still up on the ramp,
        // stacks of tyres, a bench with the tools laid out, and on the office wall a job board of cards for cars booked in
        // and never collected."
        //  - the town square round the hole, cobbled, its clock on a pillar, a statue, benches facing in, lamp posts;
        //    streets round it and the shops of the town in blocks on every side, shut up;
        //  - on its north-east corner the garage: the forecourt with the two pumps (PitGarage's) on their island under
        //    the canopy posts, a car waiting at them; the workshop behind through its two great doors, the inspection pit
        //    in one bay, the car on the ramp in the next, another car in the last, the mechanic's benches along the back,
        //    tyres and oil drums; the office in its corner with the job board and the clerk's desk; and out the side
        //    door the yard, fenced, with the cars that were never collected in rows and the tyres stacked along it.
        static void GarageLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int mx = p.mid.x, mz = p.mid.z;
            // laid out for a 250 layer; a smaller or larger one has the town drawn in or out to fit
            float ks = Mathf.Clamp((Mathf.Min(p.W, p.H) / 2f - 12f) / 100f, 0.6f, 1.15f);
            Func<int, int> G = delegate(int v) { return Mathf.RoundToInt(v * ks); };
            TerrainDef cobbles = p.hi, concrete = p.main;
            // the square and the streets
            Fill(p, Span(mx - G(44), mz - G(44), mx + G(44), mz + G(42)), cobbles);
            Fill(p, Span(mx + G(37), mz + G(27), mx + G(100), mz + G(34)), cobbles);                                         // the back lane to the garage yard
            Put(p, F("SquareClock"), mx - G(20), mz + G(20)); Pad(p, new Vector3(mx - G(19) - 0.5f, 0f, mz + G(20) + 0.5f), 2f, concrete);
            Put(p, F("Statue"), mx + G(20), mz - G(20)); Pad(p, new Vector3(mx + G(20) + 0.5f, 0f, mz - G(19) - 0.5f), 2f, concrete);
            for (float a = 0f; a < 360f; a += 30f) { IntVec3 c = At(p, a + 15f, 15f); Most(p, F("Bench"), c.x, c.z, 0.85f); }
            for (int t = -32; t <= 32; t += 16)
            {
                Most(p, F("IronLamppost"), mx + t, mz - G(35), 0.9f); Most(p, F("IronLamppost"), mx - G(35), mz + t, 0.9f);
                Most(p, F("IronLamppost"), mx + G(35), mz + t, 0.9f); if (t < 0) Most(p, F("IronLamppost"), mx + t, mz + G(33), 0.9f);
            }
            // the town's shops round it, shut up
            List<CellRect> lots = new List<CellRect>();
            for (int x = mx - G(96); x + G(18) <= mx + G(7); x += G(21)) lots.Add(new CellRect(x, mz + G(43), G(20), G(40)));           // north
            for (int z = mz - G(36); z + G(20) <= mz + G(42); z += G(26)) lots.Add(new CellRect(mx - G(96), z, G(51), G(24)));         // west
            for (int x = mx - G(96); x + G(20) <= mx + G(96); x += G(24)) lots.Add(new CellRect(x, mz - G(88), G(22), G(43)));         // south
            for (int z = mz - G(36); z + G(20) <= mz + G(26); z += G(22)) lots.Add(new CellRect(mx + G(45), z, G(52), G(20)));         // east
            foreach (CellRect r in lots)
            {
                p.Box(r, true, p.lo, 0, 0.04f);
                bool north = r.minZ > mz + G(40), south = r.maxZ < mz - G(40), west = r.maxX < mx - G(40);
                IntVec3 door = north ? new IntVec3(r.CenterCell.x, 0, r.minZ) : south ? new IntVec3(r.CenterCell.x, 0, r.maxZ) : west ? new IntVec3(r.maxX, 0, r.CenterCell.z) : new IntVec3(r.minX, 0, r.CenterCell.z);
                Gap(p, door, north || south, 3);
                bool alongX = north || south;
                // which shop it was (round 28 of the perfect cesspit: every shop fitted out as what it was, none left bare):
                // a counter across it, its stock along the back and the side walls behind the counter, something in the
                // window, and a stockroom walled off at the back
                int kind = Rand.Range(0, 8);
                ThingDef stock, show, counterDef = F("Counter");
                switch (kind)
                {
                    case 0: stock = F("BreadShelf"); show = F("CakeStand"); break;                          // the baker's
                    case 1: stock = F("ToyShelf"); show = F("JackInTheBox"); break;                         // the toyshop
                    case 2: stock = F("Pigeonholes"); show = F("ParcelRack"); counterDef = F("PostCounter"); break;   // the sub-post office
                    case 3: stock = F("BarberMirror"); show = F("BarberChair"); break;                      // the barber's
                    case 4: stock = F("CakeStand"); show = F("MarbleTable"); break;                         // the tea room
                    case 5: stock = F("IronStock"); show = F("CartWheels"); break;                          // the ironmonger's
                    case 6: stock = F("DispensaryShelf"); show = F("CarboyGreen"); break;                   // the chemist's
                    default: stock = F("Bookshelf"); show = F("NewsStand"); break;                          // the newsagent's
                }
                if (counterDef == null) counterDef = F("Counter");
                IntVec3 inward = north ? IntVec3.North : south ? IntVec3.South : west ? IntVec3.West : IntVec3.East;
                IntVec3 across = alongX ? IntVec3.East : IntVec3.North;
                int depth = alongX ? r.Height : r.Width, width = alongX ? r.Width : r.Height;
                int half = width / 2 - 1;
                // the stockroom at the back, a door in its wall
                int sr = depth - 7;
                for (int k = -half - 1; k <= half + 1; k++) { IntVec3 w = door + inward * sr + across * k; if (r.Contains(w)) p.Wall(w); }
                IntVec3 srDoor = door + inward * sr + across * (half - 1);
                p.Clear(srDoor); p.doors.Add(srDoor);
                for (int k = -half + 1; k <= half - 3; k += 2) { IntVec3 c = door + inward * (depth - 2) + across * k; Most(p, F("PaperBales"), c.x, c.z, 0.5f); }
                { IntVec3 g = door + inward * 3; Most(p, F("Gasolier"), g.x, g.z, 0.85f); }                 // the gasolier inside the door (round 35)
                if (kind == 3 || kind == 4)
                {
                    // the barber's chairs before their mirrors, or the tea room's tables, in rows down the shop
                    for (int d = 4; d < sr - 2; d += 4)
                        for (int k = -half + 1; k <= half - 1; k += 4)
                        {
                            IntVec3 c = door + inward * d + across * k;
                            if (kind == 3) continue;
                            else { Most(p, show, c.x, c.z, 0.85f); IntVec3 ch = c + across; Most(p, F("BentwoodChair"), ch.x, ch.z, 0.8f); IntVec3 ch2 = c - across; Most(p, F("BentwoodChair"), ch2.x, ch2.z, 0.8f); }
                        }
                    if (kind == 3)
                        for (int d = 4; d < sr - 1; d += 3)
                        {
                            // the mirrors down one side wall, a chair before each, the benches to wait on down the other
                            IntVec3 m = door + inward * d + across * half, c = m - across, w = door + inward * d - across * half;
                            Most(p, stock, m.x, m.z, 0.95f); Most(p, show, c.x, c.z, 0.9f); Most(p, F("Bench"), w.x, w.z, 0.6f);
                        }
                    if (kind == 4) for (int k = -half + 1; k <= half - 1; k++) { IntVec3 c = door + inward * (sr - 2) + across * k; Most(p, counterDef, c.x, c.z, 0.9f); if (k % 3 == 0) { IntVec3 s2 = c - inward; Most(p, stock, s2.x, s2.z, 0.8f); } }
                    continue;
                }
                int cd = Mathf.Min(6, sr - 4);
                for (int k = -half + 1; k <= half - 1; k++)
                {
                    if (Mathf.Abs(k) == half - 1) continue;                               // the flap in the counter
                    IntVec3 front = door + inward * cd + across * k, back = door + inward * (sr - 1) + across * k;
                    Most(p, counterDef, front.x, front.z, 0.9f);
                    Most(p, stock, back.x, back.z, 0.85f);
                }
                for (int d = cd + 1; d < sr - 1; d += 2)
                    foreach (int s in new[] { -half, half }) { IntVec3 c = door + inward * d + across * s; Most(p, stock, c.x, c.z, 0.7f); }
                foreach (int s in new[] { -half + 1, half - 1 }) { IntVec3 c = door + inward * 2 + across * s; Most(p, show, c.x, c.z, 0.8f); }
            }
            // the garage: the forecourt
            Fill(p, Span(mx + G(8), mz + G(35), mx + G(60), mz + G(52)), concrete);
            PadRect(p, Span(mx + G(24), mz + G(41), mx + G(40), mz + G(44)), cobbles);
            Put(p, F(PitGarage.PumpDef), mx + G(28), mz + G(42)); Put(p, F(PitGarage.PumpDef), mx + G(36), mz + G(42));
            foreach (int[] q in new[] { new[] { 22, 39 }, new[] { 42, 39 }, new[] { 22, 47 }, new[] { 42, 47 } }) Post(p, new IntVec3(mx + q[0], 0, mz + q[1]));
            Put(p, F("OilDrum"), mx + G(32), mz + G(42)); PutBig(p, F("MotorCar"), new IntVec3(mx + G(51), 0, mz + G(42)));
            // the workshop
            CellRect ws = Span(mx + G(8), mz + G(53), mx + G(62), mz + G(88));
            foreach (IntVec3 c in ws) p.Clear(c);
            Walls(p, ws, concrete);
            Gap(p, new IntVec3(mx + G(32), 0, ws.minZ), true, 9); Gap(p, new IntVec3(mx + G(48), 0, ws.minZ), true, 9);
            Gap(p, new IntVec3(ws.maxX, 0, mz + G(76)), false, 3);
            CellRect office = Span(ws.minX, ws.minZ, mx + G(22), mz + G(65));
            VWall(p, office.maxX, office.minZ, office.maxZ); HWall(p, office.minX, office.maxX, office.maxZ);
            Gap(p, new IntVec3(mx + G(15), 0, ws.minZ), true, 3); Gap(p, new IntVec3(office.maxX, 0, mz + G(59)), false, 3);
            Put(p, F("JobBoard"), mx + G(12), office.maxZ - 1); Put(p, F("JobBoard"), mx + G(15), office.maxZ - 1); Put(p, F("LedgerDesk"), mx + G(15), mz + G(60)); Put(p, F("Gasolier"), mx + G(13), mz + G(57));
            Put(p, F("TyreStack"), office.minX + 1, office.minZ + 2); Put(p, F("OilDrum"), office.minX + 1, office.minZ + 4);
            PadRect(p, Span(mx + G(31), mz + G(59), mx + G(32), mz + G(73)), p.lo);                                            // the inspection pit
            PutBig(p, F("CarOnRamp"), new IntVec3(mx + G(48), 0, mz + G(66)));
            if (!PitLoot.Wreck(p, new IntVec3(mx + G(57), 0, mz + G(66)), Rot4.North)) PutBig(p, F("MotorCar"), new IntVec3(mx + G(57), 0, mz + G(66)));
            // the stores: oil in cans, spare parts in boxes on the floor of the office
            PitLoot.Items(p, "Chemfuel", 15, 35, new IntVec3(office.minX + 2, 0, office.minZ + 6));
            PitLoot.Items(p, "ComponentIndustrial", 1, 3, new IntVec3(office.minX + 3, 0, office.minZ + 2));
            PitLoot.Items(p, "Steel", 20, 40, new IntVec3(ws.maxX - 3, 0, ws.maxZ - 3));
            for (int x = mx + G(26); x <= mx + G(46); x += 2) Most(p, F("MechanicsBench"), x, ws.maxZ - 1, 0.9f);
            for (int z = mz + G(79); z <= ws.maxZ - 3; z += 3) Most(p, F("MechanicsBench"), ws.maxX - 1, z, 0.9f);
            for (int z = mz + G(68); z <= ws.maxZ - 2; z += 3) Most(p, F("OilDrum"), office.maxX + 1, z, 0.8f);
            for (int x = ws.maxX - 8; x <= ws.maxX - 2; x += 2) Most(p, F("TyreStack"), x, ws.maxZ - 1, 0.9f);
            // the yard of cars never collected
            CellRect yard = Span(mx + G(64), mz + G(36), mx + G(100), mz + G(88));
            Fill(p, yard, concrete);
            foreach (IntVec3 c in yard.EdgeCells)
            {
                if (c.z == yard.minZ && Mathf.Abs(c.x - (mx + G(82))) <= 3) continue;
                if (c.x == yard.minX && Mathf.Abs(c.z - (mz + G(76))) <= 2) continue;
                if (((c.x + c.z) & 1) == 0) Post(p, c);
            }
            p.doors.Add(new IntVec3(mx + G(82), 0, yard.minZ)); p.doors.Add(new IntVec3(yard.minX, 0, mz + G(76)));
            for (int z = mz + G(45); z <= mz + G(75); z += 14)
                for (int x = mx + G(69); x <= mx + G(95); x += 5)
                    if (Chance(0.85f))
                    {
                        // half of them real wrecks (Vanilla Vehicles Expanded's: restored, a working vehicle; or taken apart)
                        IntVec3 c = new IntVec3(x, 0, z);
                        if (!(Chance(0.5f) && PitLoot.Wreck(p, c, Rot4.North))) PutBig(p, F("MotorCar"), c);
                    }
            for (int z = yard.minZ + 3; z <= yard.maxZ - 2; z += 2) Most(p, F("TyreStack"), yard.maxX - 1, z, 0.85f);
            for (int x = yard.minX + 3; x <= yard.minX + 9; x += 2) Most(p, F("OilDrum"), x, yard.maxZ - 1, 0.85f);
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            // (round 468) the square, the garage and the open ground past the shops were bare: the newsagent's papers blown
            // out across the square's cobbles; oil dropped from the sumps of cars that stood on the garage's concrete, its
            // forecourt, workshop, back lane and yard; and out past the shops, hubcaps come off and rolled away. Never on
            // the inspection pit, nor beside anything standing. After the rim, so the rim is drawn as it was before
            ThingDef paperD = F("Newspapers"), oilD = F("OilStains"), capD = F("Hubcaps");
            CellRect square = Span(mx - G(44), mz - G(44), mx + G(44), mz + G(42));
            CellRect fore = Span(mx + G(8), mz + G(35), mx + G(60), mz + G(52)), lane = Span(mx + G(37), mz + G(27), mx + G(100), mz + G(34));
            for (int sx = 8; paperD != null && oilD != null && capD != null && sx < p.map.Size.x - 7; sx += 6)
                for (int sz = 8; sz < p.map.Size.z - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    TerrainDef t = c.GetTerrain(p.map);
                    int dx = c.x - mx, dz = c.z - mz;
                    ThingDef what;
                    if (square.Contains(c) && t == cobbles) { what = paperD; if (!Chance(0.45f)) continue; }
                    else if ((fore.Contains(c) || ws.Contains(c) || yard.Contains(c) || lane.Contains(c)) && (t == concrete || t == cobbles)) { what = oilD; if (!Chance(0.4f)) continue; }
                    else if (Mathf.Abs(dx) > G(98) || dz > G(86) || dz < -G(90)) { what = capD; if (!Chance(0.22f)) continue; }
                    else continue;
                    bool ok = true;
                    for (int ox = -1; ox <= 1 && ok; ox++)
                        for (int oz = -1; oz <= 1 && ok; oz++)
                        {
                            IntVec3 q = c + new IntVec3(ox, 0, oz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }
    }
}
