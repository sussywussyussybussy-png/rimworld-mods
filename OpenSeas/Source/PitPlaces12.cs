using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 11 of the perfect cesspit: the drowned pigeon lofts, which were a grid of identical yards.
// Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED PIGEON LOFTS. "The painted shed on its legs with the felt roof, the nest boxes, the corn bin and the
        // grit pans, the basket for the train, the race book on its nail, the racing clock." Where the lofts stood: the
        // allotments behind the terraces.
        //  - the allotments round the hole, fenced, a cinder path across them each way and grass paths between the plots;
        //    plot by plot: a loft on its legs with its corn bin and race basket, or rows of cabbages and the bean canes and
        //    the shed and the butt, or cold frames and rhubarb under its pots, or gone back to weed;
        //  - by the gate, the Homing Society's hut: the basketing table, the race baskets stacked, the clocks on the shelf,
        //    the wall of nest boxes where the club's own birds were kept;
        //  - round about, the terraced streets whose back lanes run along the allotment fence (PitPlacesTown). At dusk a
        //    lantern comes on in a shed or two: somebody sitting up for the birds (PitNightShift).
        static void LoftLayout(PitPlan p)
        {
            p.ownExtras = true;
            int mx = p.mid.x, mz = p.mid.z;
            CellRect site = p.Inset(7);
            TerrainDef boards = p.main, cinder = p.hi, earth = p.lo, grass = C_Terrain("OS_PitParkLawn", p.lo);
            int hw = Mathf.Min(64, site.Width / 2 - 20), hh = Mathf.Min(44, site.Height / 2 - 30);
            CellRect A = Span(mx - hw, mz - hh, mx + hw, mz + hh);
            int sN = A.minZ - 2, sS = sN - 8;

            // the town round about
            T_Street(p, site.minX, site.maxX, sS, sN, null);
            int southTo = T_Town(p, site.minX, site.maxX, sS - 1, site.minZ, -1, null);
            int northTo = T_Town(p, site.minX, site.maxX, sN + 1, site.maxZ, 1, new List<CellRect> { A.ExpandedBy(1) });
            foreach (IntVec3 c in p.map.AllCells)
            {
                if (p.Middle(c)) continue;
                int n = (int)(VNoise(c.x * 0.12f, c.z * 0.12f) * 4f);
                if (c.z > northTo + 1 + n || c.z < southTo - 1 - n) p.Rock(c);
            }

            // the allotments
            foreach (IntVec3 c in A) { p.Clear(c); if (!p.Middle(c)) p.Floor(c, grass); }
            foreach (IntVec3 c in A.EdgeCells) if (!(c.z == A.minZ && Mathf.Abs(c.x - mx) <= 2) && ((c.x + c.z) & 1) == 0) Post(p, c);
            p.doors.Add(new IntVec3(mx, 0, A.minZ));
            Strip(p, new Vector3(mx + 0.5f, 0f, A.minZ), new Vector3(mx + 0.5f, 0f, A.maxZ), 3f, cinder);
            Strip(p, new Vector3(A.minX, 0f, mz + 0.5f), new Vector3(A.maxX, 0f, mz + 0.5f), 3f, cinder);
            const int PW = 13, PD = 10;
            int lofts = 0;
            for (int x0 = A.minX + 2; x0 + PW <= A.maxX - 1; x0 += PW + 1)
                for (int z0 = A.minZ + 2; z0 + PD <= A.maxZ - 1; z0 += PD + 1)
                {
                    CellRect plot = Span(x0, z0, x0 + PW - 1, z0 + PD - 1);
                    bool bad = false;
                    foreach (IntVec3 c in plot) if (p.Middle(c) || Mathf.Abs(c.x - mx) <= 2 || Mathf.Abs(c.z - mz) <= 2) { bad = true; break; }
                    if (bad) continue;
                    // the hut by the gate takes the first plots east of the path
                    if (x0 > mx && x0 < mx + PW + 4 && z0 < A.minZ + 2 * (PD + 1)) continue;
                    Fill(p, plot, earth);
                    bool pathEast = x0 + PW / 2 < mx;                                       // the plot's top end is on the cinder path
                    int ex = pathEast ? plot.maxX : plot.minX, far = pathEast ? plot.minX : plot.maxX, dir = pathEast ? -1 : 1;
                    float r = Rand.Value;
                    if (r < 0.42f && lofts < 18)
                    {
                        lofts++;
                        Put(p, F(PitLoft.LoftDef), plot.CenterCell.x, plot.CenterCell.z);
                        Put(p, F("CornBin"), plot.CenterCell.x + 2 * dir, plot.minZ + 1);
                        Most(p, F("RaceBasket"), plot.CenterCell.x - 2 * dir, plot.minZ + 1, 0.6f);
                        Most(p, F("Bench"), ex + dir, plot.maxZ - 1, 0.5f);
                        for (int z = plot.minZ; z <= plot.maxZ; z++) p.Floor(new IntVec3(far, 0, z), grass);
                        Most(p, F("BeanCanes"), far - dir, plot.maxZ - 1, 0.5f);
                    }
                    else if (r < 0.7f)
                    {
                        for (int x = plot.minX + 1; x <= plot.maxX - 3; x++) for (int z = plot.minZ + 1; z <= plot.maxZ - 1; z += 2) if ((x - ex) * dir > 2) Put(p, F("CabbageRow"), x, z);
                        Put(p, F("AllotmentShed"), ex + dir, plot.maxZ - 1);
                        Put(p, F("WaterButt"), ex + dir, plot.minZ + 1);
                        Put(p, F("BeanCanes"), far - dir, plot.CenterCell.z); Most(p, F("BeanCanes"), far - dir, plot.CenterCell.z + 3, 0.7f);
                    }
                    else if (r < 0.88f)
                    {
                        for (int x = plot.minX + 2; x <= plot.maxX - 2; x += 2) Put(p, F("ColdFrame"), x, plot.maxZ - 1);
                        for (int x = plot.minX + 2; x <= plot.maxX - 2; x += 3) Put(p, F("RhubarbPots"), x, plot.minZ + 2);
                        Most(p, F("AllotmentShed"), ex + dir, plot.CenterCell.z, 0.6f);
                    }
                    else
                    {
                        foreach (IntVec3 c in plot) if (Rand.Chance(0.5f)) p.Floor(c, grass);         // gone back to weed
                        Most(p, F("AllotmentShed"), plot.CenterCell.x, plot.CenterCell.z, 0.4f);
                    }
                }
            // the Homing Society's hut by the gate
            CellRect hut = Span(mx + 4, A.minZ + 2, mx + 4 + PW + 2, A.minZ + 2 * (PD + 1) - 1);
            Walls(p, hut, boards);
            Gap(p, new IntVec3(hut.minX, 0, hut.CenterCell.z), false, 1);
            Put(p, F("BasketingTable"), hut.CenterCell.x, hut.CenterCell.z); Put(p, F("BasketingTable"), hut.CenterCell.x + 1, hut.CenterCell.z);
            for (int x = hut.minX + 2; x <= hut.maxX - 2; x += 2) Put(p, F("NestBoxes"), x, hut.maxZ - 1);
            for (int x = hut.minX + 2; x <= hut.maxX - 3; x += 2) Most(p, F("RaceBasket"), x, hut.minZ + 1, 0.8f);
            Put(p, F("RaceClock"), hut.maxX - 1, hut.CenterCell.z); Put(p, F("RaceClock"), hut.maxX - 1, hut.CenterCell.z + 2);
            Put(p, F("Bench"), hut.minX + 2, hut.CenterCell.z + 2); Put(p, F("Bench"), hut.minX + 2, hut.CenterCell.z - 2);
            Put(p, F("CornBin"), hut.maxX - 1, hut.minZ + 1);
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }
    }
}
