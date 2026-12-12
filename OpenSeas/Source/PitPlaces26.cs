using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 25 of the perfect cesspit: the drowned printing works, which was a press hall with its presses in two
// lines along its walls and nothing in its middle but the hole, between 546 type cases and 342 paper bales. Not tested in
// the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED PRINTING WORKS. "A newspaper's printing works, sunk whole: a long room of iron hand presses gone to
        // rust, type cases of tiny lead letters in shallow drawers, rollers and ink slabs, a guillotine with its blade up,
        // bales of soaked paper, and on the imposing stone the last edition, half set." A newspaper, the whole building:
        //  - the press hall round the hole, long, east to west: four lines of presses (PitPrinter's), an ink slab between
        //    each pair, a walk down the middle past the hole;
        //  - north, the composing room: frames of type cases in rows, the imposing stones down the middle with the last
        //    edition on them;
        //  - south, the paper store (bales in stacks) and the guillotines by its door;
        //  - west, the newsroom (reporters' desks with typewriters, lamps lit at night and the late edition coming in:
        //    PitNightShift) and the editor's office;
        //  - east, the publishing room where the papers went out: counters, bales, a dray at the loading door;
        //  - the street, a news-stand on it, lamps.
        static void PrintworksLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int mx = p.mid.x, mz = p.mid.z;
            ThingDef press = F(PitPrinter.PressDef), slab = F("InkSlab"), cases = F("TypeCase"), stone = F("ImposingStone"), bales = F("PaperBales"),
                guill = F("Guillotine"), desk = F("NewsDesk"), clerk = F("LedgerDesk"), arm = F("Armchair"), books = F("Bookshelf"),
                notice = F("Noticeboard"), counter = F("Counter"), dray = F("Dray"), stand = F("NewsStand"), lamp = F("IronLamppost"), chair = F("BentwoodChair");
            int k = Mathf.CeilToInt(p.keep);
            int hw = Mathf.Min(p.W - 40, 170) / 2;
            int ph = k + 16;                                                    // half the press hall's depth
            int wing = Mathf.Clamp(hw / 4, 20, 32);
            CellRect b = Span(mx - hw, mz - ph - 20, mx + hw, mz + ph + 22);
            CellRect hall = Span(mx - hw + wing, mz - ph, mx + hw - wing, mz + ph);
            Walls(p, b, p.main);
            HWall(p, hall.minX, hall.maxX, hall.minZ); HWall(p, hall.minX, hall.maxX, hall.maxZ);
            VWall(p, hall.minX, b.minZ, b.maxZ); VWall(p, hall.maxX, b.minZ, b.maxZ);

            // ---- the press hall
            CellRect hi = hall.ContractedBy(1);
            Fill(p, hi, p.main);
            p.Ring(p.MidV, p.keep + 1.5f, 0, 0f, delegate(IntVec3 q) { if (!p.Solid(q)) p.Floor(q, p.lo); });
            int[] lines = { mz - k - 5, mz - k - 12, mz + k + 5, mz + k + 12 };
            foreach (int z in lines)
            {
                if (z <= hi.minZ + 1 || z >= hi.maxZ - 1) continue;
                int i = 0;
                for (int x = hi.minX + 4; x <= hi.maxX - 4; x += 4, i++)
                {
                    if (Mathf.Abs(x - mx) <= 2) continue;                       // the walk down the middle
                    Put(p, press, x, z);
                    if (i % 2 == 1) Put(p, slab, x + 2, z);
                }
            }
            for (int x = hi.minX + 2; x <= hi.maxX - 2; x += 6) { Most(p, bales, x, hi.minZ, 0.6f); }

            // ---- the composing room, north
            CellRect cr = Span(hall.minX + 1, hall.maxZ + 1, hall.maxX - 1, b.maxZ - 1);
            Fill(p, cr, p.main);
            Gap(p, new IntVec3(mx - 10, 0, hall.maxZ), true, 3); Gap(p, new IntVec3(mx + 10, 0, hall.maxZ), true, 3);
            for (int z = cr.minZ + 3; z <= cr.maxZ - 2; z += 4)
                for (int x = cr.minX + 2; x <= cr.maxX - 2; x++)
                {
                    if (Mathf.Abs(x - mx) <= 5 || (x - cr.minX) % 14 == 0) continue;
                    Most(p, cases, x, z, 0.8f);
                }
            for (int z = cr.minZ + 3; z <= cr.maxZ - 3; z += 5) { Put(p, stone, mx - 1, z); Put(p, stone, mx + 1, z); }

            // ---- the paper store, south
            CellRect ps = Span(hall.minX + 1, b.minZ + 1, hall.maxX - 1, hall.minZ - 1);
            Fill(p, ps, p.lo);
            Gap(p, new IntVec3(mx, 0, hall.minZ), true, 5);
            for (int x = ps.minX + 2; x <= ps.maxX - 2; x += 4)
                for (int z = ps.minZ + 2; z <= ps.maxZ - 5; z++) { if (Mathf.Abs(x - mx) <= 4 || z == ps.CenterCell.z) continue; Most(p, bales, x, z, 0.55f); }
            Put(p, guill, mx - 4, ps.maxZ - 2); Put(p, guill, mx + 4, ps.maxZ - 2);
            Gap(p, new IntVec3(mx, 0, b.minZ), true, 5);                                         // the paper came in here

            // ---- the newsroom and the editor's office, west
            CellRect nr = Span(b.minX + 1, b.minZ + 1, hall.minX - 1, mz + 6), ed = Span(b.minX + 1, mz + 8, hall.minX - 1, b.maxZ - 1);
            HWall(p, b.minX, hall.minX, mz + 7);
            Fill(p, nr, p.main); Fill(p, ed, p.hi);
            Gap(p, new IntVec3(hall.minX, 0, mz - 4), false, 3); Gap(p, new IntVec3((nr.minX + nr.maxX) / 2, 0, mz + 7), true, 3);
            Gap(p, new IntVec3((nr.minX + nr.maxX) / 2, 0, b.minZ), true, 3);                     // the front door
            for (int x = nr.minX + 3; x <= nr.maxX - 2; x += 5)
                for (int z = nr.minZ + 4; z <= nr.maxZ - 3; z += 5) { if (Mathf.Abs(z - (mz - 4)) <= 1) continue; Put(p, desk, x, z); Put(p, chair, x, z - 1); }
            for (int z = nr.minZ + 2; z <= nr.maxZ - 2; z += 4) Most(p, notice, nr.minX, z, 0.6f);
            Put(p, clerk, (ed.minX + ed.maxX) / 2, ed.maxZ - 4); Put(p, arm, (ed.minX + ed.maxX) / 2, ed.maxZ - 2);
            for (int x = ed.minX + 1; x <= ed.maxX - 1; x += 2) Most(p, books, x, ed.maxZ, 0.85f);
            Put(p, arm, ed.minX + 3, ed.minZ + 3); Put(p, arm, ed.maxX - 3, ed.minZ + 3); Put(p, desk, ed.minX + 3, ed.CenterCell.z);

            // ---- the publishing room, east
            CellRect pub = Span(hall.maxX + 1, b.minZ + 1, b.maxX - 1, b.maxZ - 1);
            Fill(p, pub, p.lo);
            Gap(p, new IntVec3(hall.maxX, 0, mz - 4), false, 3);
            Gap(p, new IntVec3(b.maxX, 0, mz), false, 5);                                         // the loading door
            for (int z = pub.minZ + 3; z <= pub.maxZ - 3; z++) if (Mathf.Abs(z - mz) > 4 && Mathf.Abs(z - (mz - 4)) > 2) Put(p, counter, pub.minX + 5, z);
            for (int x = pub.minX + 8; x <= pub.maxX - 2; x += 4)
                for (int z = pub.minZ + 2; z <= pub.maxZ - 2; z += 3) { if (Mathf.Abs(z - mz) <= 4) continue; Most(p, bales, x, z, 0.45f); }
            Put(p, dray, b.maxX + 5, mz + 2);

            // ---- the street (round 71): the works stands in its town, the high street past its doors, the terraces round
            // about that read its paper; the loading yard east kept clear
            CellRect yard = Span(b.maxX + 1, mz - 6, b.maxX + 10, mz + 6);
            tWarehouses = true;                                                                    // (round 134) the printworks stands among warehouses
            T_Around(p, new List<CellRect> { b, yard });
            Put(p, stand, (nr.minX + nr.maxX) / 2 + 5, b.minZ - 3); Put(p, stand, mx + 12, b.minZ - 3);
            foreach (IntVec3 c in yard) if (p.In(c)) { p.Clear(c); p.Floor(c, p.hi); }

            ClearDoors(p);
            p.Rim(4f);
            Unshut(p);
        }
    }
}
