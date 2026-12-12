using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 26 of the perfect cesspit: the drowned town hall, whose rooms were laid out and left nearly empty.
// Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED TOWN HALL. "A council chamber with a horseshoe of benches round the mayor's chair, the mayor's parlour, a
        // register office with its counter, a balcony hung with bunting for a celebration nobody had, and in the porch a
        // glass-fronted noticeboard with every notice still pinned up ... Up the stairs, the town clock, stopped." On its
        // square:
        //  - the hall in the middle, round the hole, under the dome: a ring of columns, the grand staircase going up to the
        //    town clock;
        //  - north, the council chamber: rows of benches in a horseshoe round the mayor's chair on its dais, the public
        //    benches at the back;
        //  - west, the mayor's parlour (armchairs, books, palms, the regalia in its case: gold) and the register office
        //    (its counter, the clerks' desks, the registers, benches to wait on, its own door on the square);
        //  - east, the assembly room (long tables laid for the celebration) and its balcony, hung with bunting, which is
        //    lit with lanterns at night (PitNightShift);
        //  - south, the porch: columns along its front, the noticeboards on its walls (PitTownHall's);
        //  - the square in front, paved, bunting across it, lamps, urns, benches.
        static void TownHallLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int mx = p.mid.x, mz = p.mid.z;
            ThingDef board = F(PitTownHall.BoardDef), bench = F("CouncilBench"), mayor = F("MayorChair"), clock = F("TownClock"), stair = F("BallroomStair"),
                arm = F("Armchair"), cafe = F("CafeTable"), books = F("Bookshelf"), palm = F("PottedPalm"), regalia = F("RegaliaCase"),
                counter = F("Counter"), clerk = F("LedgerDesk"), dirs = F("DirectoryShelf"), seat = F("Bench"), chair = F("BentwoodChair"),
                bunting = F("Bunting"), urn = F("FlowerUrn"), lamp = F("IronLamppost");
            int k = Mathf.CeilToInt(p.keep);
            int hs = k + 14;
            int ww = Mathf.Clamp((p.W - 2 * hs - 60) / 2, 18, 32);
            CellRect H = Span(mx - hs, mz - hs, mx + hs, mz + hs);
            CellRect b = Span(H.minX - ww, H.minZ - 7, H.maxX + ww, H.maxZ + 28);
            Walls(p, b, p.main);
            VWall(p, H.minX, b.minZ, b.maxZ); VWall(p, H.maxX, b.minZ, b.maxZ);
            HWall(p, H.minX, H.maxX, H.minZ); HWall(p, H.minX, H.maxX, H.maxZ);

            // ---- the hall under the dome
            CellRect hi = H.ContractedBy(1);
            Fill(p, hi, p.main);
            p.Ring(p.MidV, p.keep + 1.5f, 0, 0f, delegate(IntVec3 q) { if (!p.Solid(q)) p.Floor(q, p.hi); });
            for (float a = 15f; a < 360f; a += 30f) { IntVec3 c = At(p, a, p.keep + 7f); if (Mathf.Abs(c.x - mx) > 3) Post(p, c); }
            Put(p, stair, mx - 7, hi.maxZ - 3); Put(p, stair, mx + 7, hi.maxZ - 3);
            Put(p, clock, mx, hi.maxZ);
            Put(p, palm, hi.minX + 1, hi.minZ + 1); Put(p, palm, hi.maxX - 1, hi.minZ + 1); Put(p, palm, hi.minX + 1, hi.maxZ - 1); Put(p, palm, hi.maxX - 1, hi.maxZ - 1);
            for (int z = hi.minZ + 4; z <= hi.maxZ - 4; z += 5) { if (Mathf.Abs(z - mz) <= 3 || Mathf.Abs(z - (mz - 6)) <= 2 || Mathf.Abs(z - (mz + 8)) <= 2) continue; Put(p, seat, hi.minX + 1, z); Put(p, seat, hi.maxX - 1, z); }
            Gap(p, new IntVec3(mx, 0, H.minZ), true, 7); Gap(p, new IntVec3(mx, 0, H.maxZ), true, 5);
            Gap(p, new IntVec3(H.minX, 0, mz - 6), false, 3); Gap(p, new IntVec3(H.minX, 0, mz + 8), false, 3); Gap(p, new IntVec3(H.maxX, 0, mz), false, 5);

            // ---- the council chamber, north: the horseshoe round the mayor's chair
            CellRect cc = Span(H.minX + 1, H.maxZ + 1, H.maxX - 1, b.maxZ - 1);
            Fill(p, cc, p.main);
            IntVec3 chairAt = new IntVec3(mx, 0, cc.maxZ - 3);
            foreach (IntVec3 c in Span(mx - 4, cc.maxZ - 5, mx + 4, cc.maxZ - 1)) p.Floor(c, p.hi);     // the dais
            Put(p, mayor, chairAt.x, chairAt.z);
            Put(p, clerk, mx - 3, cc.maxZ - 4); Put(p, clerk, mx + 3, cc.maxZ - 4);
            for (int r = 7; r <= 16; r += 3)
                for (float a = 100f; a <= 260f; a += 180f / (r * 2.2f))
                {
                    float rad = a * Mathf.Deg2Rad;
                    IntVec3 c = new IntVec3(chairAt.x + Mathf.RoundToInt(Mathf.Sin(rad) * r), 0, chairAt.z + Mathf.RoundToInt(Mathf.Cos(rad) * r));
                    if (!cc.Contains(c) || Mathf.Abs(c.x - mx) <= 1) continue;          // the gangway up the middle
                    Put(p, bench, c.x, c.z);
                }
            for (int x = cc.minX + 2; x <= cc.maxX - 2; x++) if (Mathf.Abs(x - mx) > 3) { Most(p, seat, x, cc.minZ + 2, 0.8f); }   // the public benches

            // ---- west: the mayor's parlour (north) and the register office (south)
            int split = mz + 2;
            HWall(p, b.minX, H.minX, split);
            CellRect parlour = Span(b.minX + 1, split + 1, H.minX - 1, b.maxZ - 1), reg = Span(b.minX + 1, b.minZ + 1, H.minX - 1, split - 1);
            Fill(p, parlour, p.hi); Fill(p, reg, p.main);
            int pcx = parlour.CenterCell.x;
            Put(p, regalia, pcx, parlour.maxZ - 1);
            for (int x = parlour.minX + 1; x <= parlour.maxX - 1; x += 2) if (Mathf.Abs(x - pcx) > 2) Most(p, books, x, parlour.maxZ, 0.85f);
            Put(p, cafe, pcx, parlour.CenterCell.z); Put(p, arm, pcx - 2, parlour.CenterCell.z); Put(p, arm, pcx + 2, parlour.CenterCell.z); Put(p, arm, pcx, parlour.CenterCell.z - 2);
            Put(p, palm, parlour.minX + 1, parlour.minZ + 1); Put(p, palm, parlour.maxX - 1, parlour.minZ + 1);
            Put(p, clerk, parlour.minX + 3, parlour.maxZ - 4); Put(p, arm, parlour.minX + 3, parlour.maxZ - 3);
            int rcz = reg.CenterCell.z;
            for (int x = reg.minX + 2; x <= reg.maxX - 2; x++) if (Mathf.Abs(x - reg.CenterCell.x) > 1) Put(p, counter, x, rcz + 2);
            for (int x = reg.minX + 3; x <= reg.maxX - 3; x += 4) { Put(p, clerk, x, rcz + 5); }
            for (int x = reg.minX + 1; x <= reg.maxX - 1; x += 2) Most(p, dirs, x, reg.maxZ, 0.85f);
            for (int x = reg.minX + 2; x <= reg.maxX - 2; x += 3) Most(p, seat, x, reg.minZ + 2, 0.7f);
            Gap(p, new IntVec3(reg.CenterCell.x, 0, b.minZ), true, 3);

            // ---- east: the assembly room, the balcony
            CellRect asm = Span(H.maxX + 1, b.minZ + 1, b.maxX - 1, b.maxZ - 1);
            Fill(p, asm, p.hi);
            for (int x = asm.minX + 4; x <= asm.maxX - 4; x += 7)
                for (int z = asm.minZ + 3; z <= asm.maxZ - 3; z++)
                {
                    if (Mathf.Abs(z - mz) <= 2 || (z - asm.minZ) % 12 == 0) continue;
                    Put(p, cafe, x, z);
                    if (z % 2 == 0) { Put(p, chair, x - 1, z); Put(p, chair, x + 1, z); }
                }
            for (int z = asm.minZ + 2; z <= asm.maxZ - 2; z += 3) Most(p, bunting, asm.maxX, z, 0.7f);
            Gap(p, new IntVec3(b.maxX, 0, mz), false, 3); Gap(p, new IntVec3(b.maxX, 0, mz + 14), false, 3);
            for (int z = b.minZ; z <= b.maxZ; z++)
                for (int x = b.maxX + 1; x <= b.maxX + 4; x++) { IntVec3 c = new IntVec3(x, 0, z); if (p.In(c)) { p.Clear(c); p.Floor(c, p.hi); } }
            for (int z = b.minZ + 1; z <= b.maxZ - 1; z += 3) Put(p, bunting, b.maxX + 4, z);

            // ---- the porch: its front open between columns, the noticeboards on its walls
            CellRect porch = Span(H.minX + 1, b.minZ + 1, H.maxX - 1, H.minZ - 1);
            Fill(p, porch, p.hi);
            for (int x = H.minX + 1; x <= H.maxX - 1; x++) p.Clear(new IntVec3(x, 0, b.minZ));
            for (int x = H.minX + 2; x <= H.maxX - 2; x += 4) if (Mathf.Abs(x - mx) > 3) Post(p, new IntVec3(x, 0, b.minZ));
            for (int x = H.minX + 3; x <= H.maxX - 3; x += 6) if (Mathf.Abs(x - mx) > 5) Put(p, board, x, H.minZ - 1);
            Put(p, board, H.minX + 1, porch.CenterCell.z); Put(p, board, H.maxX - 1, porch.CenterCell.z);

            // ---- the square
            CellRect sq = Span(H.minX - 12, b.minZ - 32, H.maxX + 12, b.minZ - 1);
            foreach (IntVec3 c in sq) if (p.In(c)) { p.Clear(c); p.Floor(c, p.hi); }
            for (int x = sq.minX + 2; x <= sq.maxX - 2; x += 3) { Most(p, bunting, x, sq.minZ + 10, 0.8f); Most(p, bunting, x, sq.minZ + 20, 0.8f); }
            for (int x = sq.minX + 1; x <= sq.maxX - 1; x += 12) { Put(p, lamp, x, sq.minZ + 1); Put(p, lamp, x, sq.maxZ - 2); }
            for (int z = sq.minZ + 4; z <= sq.maxZ - 4; z += 8) { Put(p, urn, sq.minX + 1, z); Put(p, urn, sq.maxX - 1, z); Put(p, seat, sq.minX + 3, z + 2); Put(p, seat, sq.maxX - 3, z + 2); }

            // (round 71) the town round about: the high street past the square, the terraces, the back lanes
            tOffices = true;                                                                       // (round 140) the town hall stands among offices
            T_Around(p, new List<CellRect> { Span(b.minX, b.minZ, b.maxX + 4, b.maxZ), sq });
            ClearDoors(p);
            p.Rim(4f);
            Unshut(p);
        }
    }
}
