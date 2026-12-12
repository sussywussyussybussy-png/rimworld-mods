using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 17 of the perfect cesspit: the sea's post office, which was a box of two thousand pigeonholes in flat
// rows with the hole among them. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE SEA'S POST OFFICE. "A long dim hall with a counter down one side, brass grilles, scales for weighing parcels,
        // and everywhere racks of pigeonholes to the ceiling, stuffed with letters ... Some of them have been opened. Some
        // of them have been answered."
        //  - the long hall, the hole in the middle of its sorting floor: the chute the letters come down, the sorting
        //    tables in a ring round it, the sacks heaped by them;
        //  - down the hall's south side the counter, its brass grilles (OS_PitFeature_PostCounter), the parcel scales on it,
        //    the queue's rope posts; the public side in front, the writing desks where letters are answered (their lamps
        //    lit at night, PitNightShift), the doors onto the street;
        //  - the racks of pigeonholes (PitPost: a diver sorts the post at them) in long double rows running back from the
        //    counter, aisles between, gangways across, sorting tables in the aisles;
        //  - along the back the offices: the dead-letter office, the postmaster's office, the parcel office with its racks
        //    of undelivered parcels (taken apart: what people send to those they love);
        //  - the street outside, the pillar boxes full to the slot, the lamps.
        static void PostLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int mx = p.mid.x, mz = p.mid.z;
            float ks = Mathf.Clamp((Mathf.Min(p.W, p.H) / 2f - 12f) / 100f, 0.6f, 1.15f);
            Func<int, int> G = delegate(int v) { return Mathf.RoundToInt(v * ks); };
            TerrainDef lino = p.main, tile = p.hi, dark = p.lo;
            ThingDef holes = F("Pigeonholes"), counterF = F("PostCounter"), scales = F("ParcelScales"), table = F("SortingTable"),
                sacks = F("MailSacks"), writing = F("WritingDesk"), parcels = F("ParcelRack"), pillar = F("PillarBox"),
                ledger = F("LedgerDesk"), arm = F("Armchair"), shelf = F("Bookshelf"), rope = F("RopePost"), lamp = F("IronLamppost"),
                bench = F("Bench"), clock = F("StationClock");
            if (counterF == null) counterF = F("Counter");

            CellRect b = Span(mx - G(96), mz - G(44), mx + G(96), mz + G(48));
            Walls(p, b, lino);
            int cz = b.minZ + G(13), bo = b.maxZ - G(14);
            // ---- the public side and the counter down the hall
            Fill(p, Span(b.minX + 1, b.minZ + 1, b.maxX - 1, cz - 1), tile);
            for (int x = b.minX + 1; x < b.maxX; x++)
            {
                if (x <= b.minX + 3 || x >= b.maxX - 3) continue;                        // the gates through, at the ends
                Put(p, counterF, x, cz);
            }
            for (int x = b.minX + 12; x < b.maxX - 8; x += 16)
            {
                Put(p, scales, x, cz + 1);
                for (int z = cz - 3; z >= cz - 6; z--) { Put(p, rope, x - 2, z); Put(p, rope, x + 2, z); }   // the queue at each window
            }
            for (int x = b.minX + 4; x < b.maxX - 3; x += 6) { Most(p, writing, x, b.minZ + 3, 0.8f); if (Chance(0.4f)) Put(p, bench, x + 2, b.minZ + 2); }
            Put(p, clock, mx, cz - 2);
            Gap(p, new IntVec3(mx, 0, b.minZ), true, 5);
            Gap(p, new IntVec3(mx - G(50), 0, b.minZ), true, 3);
            Gap(p, new IntVec3(mx + G(50), 0, b.minZ), true, 3);

            // ---- the offices along the back
            HWall(p, b.minX, b.maxX, bo);
            int third = (b.maxX - b.minX) / 3;
            int w1 = b.minX + third, w2 = b.maxX - third;
            VWall(p, w1, bo, b.maxZ); VWall(p, w2, bo, b.maxZ);
            Gap(p, new IntVec3((b.minX + w1) / 2, 0, bo), true, 3);
            Gap(p, new IntVec3(mx, 0, bo), true, 3);
            Gap(p, new IntVec3((w2 + b.maxX) / 2, 0, bo), true, 3);
            // the dead-letter office: what could not be delivered, in pigeonholes round the walls, sacks of it, the clerks' desks
            CellRect dl = Span(b.minX + 1, bo + 1, w1 - 1, b.maxZ - 1);
            Fill(p, dl, dark);
            for (int x = dl.minX; x <= dl.maxX; x++) Most(p, holes, x, dl.maxZ, 0.9f);
            for (int z = dl.minZ + 1; z < dl.maxZ; z++) Most(p, holes, dl.minX, z, 0.9f);
            for (int x = dl.minX + 3; x < dl.maxX - 2; x += 5) { Most(p, ledger, x, dl.minZ + 4, 0.8f); Most(p, sacks, x + 2, dl.minZ + 8, 0.5f); }
            // the postmaster's office: his desk, his chair, his books, the clock
            CellRect pm = Span(w1 + 1, bo + 1, w2 - 1, b.maxZ - 1);
            Fill(p, pm, tile);
            Put(p, ledger, mx, pm.maxZ - 4); Put(p, arm, mx, pm.maxZ - 2);
            for (int x = pm.minX + 1; x <= pm.maxX - 1; x += 2) if (Mathf.Abs(x - mx) > 4) Most(p, shelf, x, pm.maxZ, 0.8f);
            Put(p, arm, pm.minX + 3, pm.minZ + 3); Put(p, arm, pm.maxX - 3, pm.minZ + 3);
            // the parcel office: racks of undelivered parcels in rows, the scales, the sacks
            CellRect po = Span(w2 + 1, bo + 1, b.maxX - 1, b.maxZ - 1);
            Fill(p, po, lino);
            for (int z = po.minZ + 3; z <= po.maxZ - 1; z += 4)
                for (int x = po.minX + 2; x <= po.maxX - 2; x++)
                    if ((x - po.minX) % 8 != 5) Most(p, parcels, x, z, 0.4f);
            Put(p, scales, po.minX + 2, po.minZ + 1); Put(p, scales, po.maxX - 2, po.minZ + 1);

            // ---- the sorting floor: the chute (the hole), the tables round it, the racks running back from the counter
            float chute = p.keep + 9f;
            p.Ring(p.MidV, p.keep + 1.5f, 0, 0f, delegate(IntVec3 q) { if (!p.Solid(q)) p.Floor(q, dark); });
            for (float a = 0f; a < 360f; a += 24f) { IntVec3 c = At(p, a, p.keep + 4f); Put(p, table, c.x, c.z); }
            for (int i = 0; i < 10; i++) { IntVec3 c = At(p, Rand.Range(0f, 360f), Rand.Range(p.keep + 2f, p.keep + 7f)); Put(p, sacks, c.x, c.z); }
            int r0 = cz + 4, r1 = bo - 3;
            int gang1 = r0 + (r1 - r0) / 3, gang2 = r0 + 2 * (r1 - r0) / 3;
            for (int x0 = b.minX + 5; x0 + 1 < b.maxX - 3; x0 += 10)
            {
                for (int z = r0; z <= r1; z++)
                {
                    if (Mathf.Abs(z - gang1) <= 1 || Mathf.Abs(z - gang2) <= 1) continue;   // the gangways across
                    for (int dx = 0; dx <= 1; dx++)
                    {
                        IntVec3 c = new IntVec3(x0 + dx, 0, z);
                        if (c.InHorDistOf(p.mid, chute)) continue;
                        Put(p, holes, c.x, c.z);
                    }
                }
                // sorting tables and sacks down the aisle beside the rack
                for (int z = r0 + 2; z <= r1 - 2; z += 9) { IntVec3 c = new IntVec3(x0 + 5, 0, z); if (!c.InHorDistOf(p.mid, chute)) { Most(p, table, c.x, c.z, 0.6f); } }
                if (Chance(0.4f)) Put(p, sacks, x0 + 4, Rand.Range(r0, r1));
            }
            for (int z = r0; z <= r1; z += 2) { Most(p, holes, b.minX + 1, z, 0.9f); Most(p, holes, b.maxX - 1, z, 0.9f); }

            // ---- the street outside, the pillar boxes, the lamps
            int st0 = b.minZ - G(12);
            int sx0 = Mathf.Min(6, b.minX - G(10)), sx1 = Mathf.Max(p.W - 7, b.maxX + G(10));            // (round 69) the street runs on
            Fill(p, Span(sx0, st0, sx1, b.minZ - 1), tile);
            for (int x = sx0 + 4; x <= sx1 - 4; x += 14) { Most(p, lamp, x, st0 + 1, 0.9f); Most(p, lamp, x + 7, b.minZ - 2, 0.8f); }
            for (int x = mx - G(70); x <= mx + G(70); x += G(35)) Put(p, pillar, x, b.minZ - G(5));
            // (round 69) the town round about: terraces across the street, and behind, over the back lane, more streets;
            // the parcel office's loading door onto the lane
            T_Town(p, sx0, sx1, st0 - 1, 5, -1, null);
            if (p.H - 6 - b.maxZ > 20)
            {
                T_Ground(p, Span(sx0, b.maxZ + 1, sx1, b.maxZ + 3), tile, null);
                Gap(p, new IntVec3((w2 + b.maxX) / 2, 0, b.maxZ), true, 3);
                T_Town(p, sx0, sx1, b.maxZ + 4, p.H - 6, 1, null);
            }

            ClearDoors(p);
            p.Rim(4f);
            Unshut(p);
        }
    }
}
