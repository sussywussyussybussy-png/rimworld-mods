using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 24 of the perfect cesspit: the drowned bakery, which was ten small bakeries all alike in two rows,
// and nothing at the hole. Round 583: its dough mixers, faggot stacks and bakers' barrows. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED BAKERY. "Pale floury flagstones between big brick bread ovens, domed, their iron doors half open and
        // their fires still burning orange under the water ... Wooden counters, shelves of tins, a set of brass scales, and
        // over it all, even down here, the smell of baking." A big town bakery, one building:
        //  - the bakehouse in the middle, round the hole: the bank of domed ovens along the back wall and down the sides
        //    (PitBakery's ovens, whose fires never go out), the cooling racks before them, two rows of kneading troughs
        //    either side of the hole (the dough rises over their lips at night: PitNightShift), sacks of flour, the scales;
        //  - west, the flour store (sacks: grain); east, the tea room (tables, bentwood chairs, cake stands: cake);
        //  - south, the shop: the counter, the bread shelves behind it (bread), the scales, cakes in the window, the doors
        //    on to the street;
        //  - north, the yard where the flour came in, a dray in it;
        //  - the street, and its lamps.
        static void BakeryLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int mx = p.mid.x, mz = p.mid.z;
            ThingDef oven = F(PitBakery.OvenDef), shelf = F("BreadShelf"), sacks = F("FlourSacks"), trough = F("KneadingTrough"), scales = F("BakeryScales"),
                counter = F("Counter"), cake = F("CakeStand"), cafe = F("CafeTable"), chair = F("BentwoodChair"), dray = F("Dray"), lamp = F("IronLamppost");
            int k = Mathf.CeilToInt(p.keep);
            int bw = Mathf.Min(k + 26, (p.W - 120) / 2), bh = k + 16;
            CellRect BH = Span(mx - bw, mz - bh, mx + bw, mz + bh);
            CellRect b = Span(BH.minX - 26, BH.minZ - 16, BH.maxX + 26, BH.maxZ + 13);
            Walls(p, b, p.main);
            VWall(p, BH.minX, b.minZ, BH.maxZ); VWall(p, BH.maxX, b.minZ, BH.maxZ);
            HWall(p, b.minX, b.maxX, BH.minZ); HWall(p, b.minX, b.maxX, BH.maxZ);

            // ---- the bakehouse
            CellRect bi = BH.ContractedBy(1);
            Fill(p, bi, p.main);
            p.Ring(p.MidV, p.keep + 1.5f, 0, 0f, delegate(IntVec3 q) { if (!p.Solid(q)) p.Floor(q, p.lo); });
            for (int x = bi.minX + 1; x <= bi.maxX - 1; x += 3) Put(p, oven, x, bi.maxZ);
            for (int z = mz + 2; z <= bi.maxZ - 3; z += 3) { Put(p, oven, bi.minX, z); Put(p, oven, bi.maxX, z); }
            for (int x = bi.minX + 3; x <= bi.maxX - 3; x += 4) if (Mathf.Abs(x - mx) > 2) Most(p, shelf, x, bi.maxZ - 4, 0.8f);     // the cooling racks
            for (int s = -1; s <= 1; s += 2)
            {
                int z = mz + s * (k + 5);
                for (int x = bi.minX + 4; x <= bi.maxX - 4; x += 3) if (Mathf.Abs(x - mx) > 3) Put(p, trough, x, z);
            }
            for (int z = bi.minZ + 2; z <= mz - 2; z += 3) { Most(p, sacks, bi.minX, z, 0.8f); Most(p, sacks, bi.maxX, z, 0.8f); }
            Put(p, scales, mx - 6, mz - k - 9); Put(p, scales, mx + 6, mz - k - 9);
            Gap(p, new IntVec3(BH.minX, 0, mz - 4), false, 3); Gap(p, new IntVec3(BH.maxX, 0, mz - 4), false, 3);
            Gap(p, new IntVec3(mx - bw / 2, 0, BH.minZ), true, 3); Gap(p, new IntVec3(mx + bw / 2, 0, BH.minZ), true, 3);
            Gap(p, new IntVec3(mx, 0, BH.maxZ), true, 5);
            // (round 583) the dough mixers, a big iron machine either side of the hole between the trough rows, and the
            // faggot stacks, the bundles of brushwood the side ovens were fired with, stacked against each side oven
            ThingDef mixer = F("DoughMixer"), fag = F("FaggotStack"), barrow = F("BakersBarrow");
            PutBig(p, mixer, new IntVec3(bi.minX + 4, 0, mz)); PutBig(p, mixer, new IntVec3(bi.maxX - 5, 0, mz));
            for (int z = mz + 2; z <= bi.maxZ - 3; z += 3) { Most(p, fag, bi.minX + 1, z, 0.7f); Most(p, fag, bi.maxX - 1, z, 0.7f); }
            Put(p, fag, bi.minX + 1, bi.maxZ - 1); Put(p, fag, bi.maxX - 1, bi.maxZ - 1);

            // ---- the flour store, west
            CellRect fs = Span(b.minX + 1, BH.minZ + 1, BH.minX - 1, BH.maxZ - 1);
            Fill(p, fs, p.lo);
            for (int x = fs.minX + 2; x <= fs.maxX - 2; x += 4)
                for (int z = fs.minZ + 2; z <= fs.maxZ - 2; z++) { if (Mathf.Abs(z - (mz - 4)) <= 1 || (z - fs.minZ) % 8 == 0) continue; Most(p, sacks, x, z, 0.55f); }

            // ---- the tea room, east
            CellRect tr = Span(BH.maxX + 1, BH.minZ + 1, b.maxX - 1, BH.maxZ - 1);
            Fill(p, tr, p.hi);
            for (int x = tr.minX + 4; x <= tr.maxX - 3; x += 5)
                for (int z = tr.minZ + 3; z <= tr.maxZ - 5; z += 5)
                {
                    if (Mathf.Abs(z - (mz - 4)) <= 1) continue;
                    Put(p, cafe, x, z); Put(p, chair, x - 1, z); Put(p, chair, x + 1, z);
                    if (Chance(0.35f)) Put(p, cake, x, z + 1);
                }
            for (int x = tr.minX + 2; x <= tr.maxX - 2; x++) Put(p, counter, x, tr.maxZ - 2);
            for (int x = tr.minX + 3; x <= tr.maxX - 3; x += 4) Put(p, cake, x, tr.maxZ - 1);

            // ---- the shop, south, and the doors to the street
            CellRect sh = Span(b.minX + 1, b.minZ + 1, b.maxX - 1, BH.minZ - 1);
            Fill(p, sh, p.hi);
            foreach (int w in new[] { BH.minX, BH.maxX }) Gap(p, new IntVec3(w, 0, (sh.minZ + sh.maxZ) / 2), false, 3);
            for (int x = BH.minX + 2; x <= BH.maxX - 2; x++) if (Mathf.Abs(x - (mx - bw / 2)) > 2 && Mathf.Abs(x - (mx + bw / 2)) > 2) Most(p, shelf, x, sh.maxZ, 0.9f);
            int cz = sh.maxZ - 4;
            for (int x = BH.minX + 3; x <= BH.maxX - 3; x++) if (Mathf.Abs(x - mx) > 1) Put(p, counter, x, cz);
            Put(p, scales, mx - 8, cz); Put(p, scales, mx + 8, cz);
            Gap(p, new IntVec3(mx, 0, b.minZ), true, 5); Gap(p, new IntVec3((b.minX + BH.minX) / 2, 0, b.minZ), true, 3); Gap(p, new IntVec3((b.maxX + BH.maxX) / 2, 0, b.minZ), true, 3);
            for (int x = sh.minX + 2; x <= sh.maxX - 2; x += 4) if (Mathf.Abs(x - mx) > 4) Most(p, cake, x, sh.minZ + 1, 0.6f);        // the window
            for (int x = sh.minX + 2; x <= BH.minX - 2; x += 3) Most(p, shelf, x, sh.maxZ, 0.8f);

            // ---- the yard north
            CellRect yd = Span(b.minX + 1, BH.maxZ + 1, b.maxX - 1, b.maxZ - 1);
            Fill(p, yd, p.hi);
            Put(p, dray, mx - 10, yd.CenterCell.z); Put(p, dray, mx + 12, yd.CenterCell.z);
            for (int x = mx - 6; x <= mx + 6; x += 3) Most(p, sacks, x, yd.maxZ - 1, 0.7f);
            // (round 583) the bakers' barrows, loaded for the morning round and never wheeled out, either side of the yard
            // door, and a stack of faggots come in on the dray
            Put(p, barrow, mx - 5, yd.minZ + 1); Put(p, barrow, mx + 5, yd.minZ + 1); Most(p, barrow, mx + 16, yd.CenterCell.z, 0.6f);
            Put(p, fag, mx - 13, yd.CenterCell.z); Most(p, fag, mx - 13, yd.CenterCell.z + 1, 0.7f);
            Gap(p, new IntVec3(b.minX, 0, yd.CenterCell.z), false, 5);

            // ---- the street (round 71): the bakery stands in its town, the high street past the shop door, the terraces
            // round about, the back lane past the yard
            tHighStreet = true;                                                                    // (round 147) the bakery stands on a high street
            T_Around(p, new List<CellRect> { b });

            ClearDoors(p);
            p.Rim(4f);
            Unshut(p);
        }
    }
}
