using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 22 of the perfect cesspit: the drowned brewery, which was two halves of one box, 1,518 cask racks in
// one, cooling trays in the other, the hole on the wall between, and three of its sixteen casks. Not tested in the game.
// C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED BREWERY. "A country brewery sunk whole: the copper cold, the mash tun still full, the cooling trays,
        // a dray in the yard with no horse, and down in the cellar a row of casks on their stillages, laid down for an
        // occasion and never tapped." A brewery round its yard, the hole in the middle of the yard:
        //  - the yard: flags, the drays standing in it with no horse, a trough;
        //  - north, the brewhouse: the coppers along the back wall (fired at night: PitNightShift), the mash tuns before
        //    them, the cooling trays;
        //  - west, the maltings: the malt floor and the sacks (taken down: grain);
        //  - east, the cellar: long stillages of casks, and in its aisles the sixteen casks laid down for an occasion
        //    (PitBrewery: a diver taps one);
        //  - south, through the gate to the street: the brewery tap, its bar with the beer engine (drinks), tables and
        //    benches; and the stables, empty;
        //  - the street outside, and its lamps.
        static void BreweryLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int mx = p.mid.x, mz = p.mid.z;
            ThingDef copper = F("Copper"), tun = F("MashTun"), tray = F("CoolingTray"), rack = F("CaskRack"), dray = F("Dray"),
                cask = F(PitBrewery.CaskDef), malt = F("MaltSacks"), engine = F("BeerEngine"), cafe = F("CafeTable"), bench = F("Bench"),
                hay = F("HayBales"), trough = F("WaterTrough"), lamp = F("IronLamppost");
            int hw = Mathf.Min(p.W - 40, 164) / 2;
            int k = Mathf.CeilToInt(p.keep);
            int yw = Mathf.Min(k + 20, hw - 26), yh = k + 14;
            CellRect b = Span(mx - hw, mz - yh - 20, mx + hw, mz + yh + 24);          // the south range 18 deep, the north 22
            CellRect y = Span(mx - yw, mz - yh, mx + yw, mz + yh);
            Walls(p, b, p.main);
            HWall(p, b.minX, b.maxX, y.maxZ + 1); HWall(p, b.minX, b.maxX, y.minZ - 1);
            VWall(p, y.minX - 1, y.minZ - 1, y.maxZ + 1); VWall(p, y.maxX + 1, y.minZ - 1, y.maxZ + 1);

            // ---- the yard
            foreach (IntVec3 c in y) p.Floor(c, p.hi);
            p.Ring(p.MidV, p.keep + 1.5f, 0, 0f, delegate(IntVec3 q) { if (!p.Solid(q)) p.Floor(q, p.lo); });
            for (int i = 0; i < 3; i++)
            {
                float a = 50f + i * 110f + Rand.Range(-15f, 15f);
                IntVec3 c = At(p, a, p.keep + 7f);
                Put(p, dray, c.x, c.z);
            }
            Put(p, trough, y.minX + 3, y.maxZ - 2); Put(p, trough, y.minX + 4, y.maxZ - 2);

            // ---- the brewhouse, north
            CellRect bh = Span(b.minX + 1, y.maxZ + 2, b.maxX - 1, b.maxZ - 1);
            Fill(p, bh, p.main);
            Gap(p, new IntVec3(mx - 12, 0, y.maxZ + 1), true, 3); Gap(p, new IntVec3(mx + 12, 0, y.maxZ + 1), true, 3);
            for (int x = bh.minX + 4; x <= bh.maxX - 4; x += 7) Put(p, copper, x, bh.maxZ - 1);
            for (int x = bh.minX + 7; x <= bh.maxX - 7; x += 7) Most(p, tun, x, bh.maxZ - 6, 0.9f);
            for (int z = bh.maxZ - 11; z >= bh.minZ + 3; z -= 4)
                for (int x = bh.minX + 3; x <= bh.maxX - 3; x += 3)
                {
                    if (Mathf.Abs(x - (mx - 12)) <= 2 || Mathf.Abs(x - (mx + 12)) <= 2) continue;        // the ways in from the yard
                    Most(p, tray, x, z, 0.7f);
                }

            // ---- the maltings, west
            CellRect ml = Span(b.minX + 1, y.minZ, y.minX - 2, y.maxZ);
            Fill(p, ml, p.lo);
            Gap(p, new IntVec3(y.minX - 1, 0, mz), false, 3); Gap(p, new IntVec3(y.minX - 1, 0, mz + yh - 5), false, 3);
            for (int z = ml.minZ + 1; z <= ml.maxZ - 1; z += 2) { Most(p, malt, ml.minX, z, 0.9f); }
            for (int x = ml.minX + 3; x <= ml.maxX - 3; x += 5)
                for (int z = ml.minZ + 3; z <= ml.maxZ - 3; z += 6) if (Mathf.Abs(z - mz) > 2) Most(p, malt, x, z, 0.55f);

            // ---- the cellar, east: the stillages, and the sixteen casks in the aisles
            CellRect ce = Span(y.maxX + 2, y.minZ, b.maxX - 1, y.maxZ);
            Fill(p, ce, p.lo);
            Gap(p, new IntVec3(y.maxX + 1, 0, mz), false, 3); Gap(p, new IntVec3(y.maxX + 1, 0, mz - yh + 5), false, 3);
            List<IntVec3> aisle = new List<IntVec3>();
            for (int z = ce.minZ + 2; z <= ce.maxZ - 1; z += 4)
            {
                if (Mathf.Abs(z - mz) <= 1) continue;
                for (int x = ce.minX + 3; x <= ce.maxX - 1; x++)
                {
                    if ((x - ce.minX) % 12 == 0) continue;                       // the ways across
                    Most(p, rack, x, z, 0.8f);
                }
                for (int x = ce.minX + 4; x <= ce.maxX - 2; x += 3) aisle.Add(new IntVec3(x, 0, z + 2));
            }
            aisle.Shuffle();
            int casks = 0;
            foreach (IntVec3 c in aisle) { if (casks >= 16) break; if (Free(p, c)) { Put(p, cask, c.x, c.z); casks++; } }
            for (int i = 0; i < 6; i++) if (aisle.Count > 20 + i) PitLoot.Items(p, "@alcohol", 1, 3, aisle[20 + i]);   // bottles left out

            // ---- south: the gate, the brewery tap, the stables
            int gx0 = mx - 4, gx1 = mx + 4;
            VWall(p, gx0 - 1, b.minZ, y.minZ - 1); VWall(p, gx1 + 1, b.minZ, y.minZ - 1);
            Gap(p, new IntVec3(mx, 0, y.minZ - 1), true, 7); Gap(p, new IntVec3(mx, 0, b.minZ), true, 7);
            Fill(p, Span(gx0, b.minZ + 1, gx1, y.minZ - 2), p.hi);
            CellRect tap = Span(b.minX + 1, b.minZ + 1, gx0 - 2, y.minZ - 2), st = Span(gx1 + 2, b.minZ + 1, b.maxX - 1, y.minZ - 2);
            Fill(p, tap, p.main); Fill(p, st, p.lo);
            Gap(p, new IntVec3(gx0 - 1, 0, (tap.minZ + tap.maxZ) / 2), false, 3);                // the tap's door off the gateway
            Gap(p, new IntVec3(tap.CenterCell.x, 0, b.minZ), true, 3);                            // and on to the street
            Gap(p, new IntVec3(gx1 + 1, 0, (st.minZ + st.maxZ) / 2), false, 3);
            for (int x = tap.minX + 2; x <= tap.maxX - 6; x += 4) Put(p, engine, x, tap.maxZ - 2);
            for (int x = tap.minX + 3; x <= tap.maxX - 3; x += 6)
                for (int z = tap.minZ + 3; z <= tap.maxZ - 6; z += 5)
                {
                    if (Mathf.Abs(x - tap.CenterCell.x) <= 2) continue;
                    Most(p, cafe, x, z, 0.85f); Most(p, bench, x - 1, z, 0.7f); Most(p, bench, x + 1, z, 0.7f);
                }
            // the stalls, a partition between each, hay in the back of each
            for (int x = st.minX + 5; x <= st.maxX - 2; x += 6)
                for (int z = st.maxZ; z >= st.maxZ - 5; z--) p.Wall(new IntVec3(x, 0, z));
            for (int x = st.minX + 2; x <= st.maxX - 2; x += 6) { Most(p, hay, x, st.maxZ, 0.8f); Most(p, trough, x + 1, st.maxZ, 0.6f); }

            // ---- the street (round 71): the brewery stands in its town, the high street past the tap's door, the terraces
            // round about whose pubs it sent its drays to
            tWarehouses = true;                                                                    // (round 134) the brewery stands among warehouses
            T_Around(p, new List<CellRect> { b });

            ClearDoors(p);
            p.Rim(4f);
            Unshut(p);
        }
    }
}
