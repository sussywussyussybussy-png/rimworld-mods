using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 8 of the perfect cesspit: the drowned fire station, which was a grid of identical rooms.
// Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED FIRE STATION. "Red quarry tiles, a brass pole coming down through a hole in the ceiling, fire
        // engines with their ladders up and their brass gone green, hoses in coils, buckets on hooks, helmets on pegs, a
        // great alarm bell on the wall, and the station's day book left open." An Edwardian station on a town street:
        //  - the engine house round the hole: four bays with their engines facing the four great doors, the brass poles
        //    coming down between them, the coats and helmets ready on the side walls, the hose reels, the alarm bell on
        //    the back wall over the row of fire buckets;
        //  - west, the watch room by the street door (the watch desk and its day book, the call board, the stove), the
        //    mess behind it, the kitchen; east, the dormitory of bunks and lockers, the washroom;
        //  - behind, the drill yard: the drill tower, the hoses hung to dry, the wheeled escapes, the practice hydrant,
        //    the hose store;
        //  - in front, the apron and the street, lamps, a hydrant at the kerb, and across the road the last house they
        //    went out to, burnt out, the escape still pitched at its window and the hose run out across the road to its
        //    door (and at night it catches again: PitNightShift). Terraced houses either side; then the rock of the pit.
        static void FireStationLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.03f);
            int mx = p.mid.x, mz = p.mid.z;
            CellRect site = p.Inset(7);
            TerrainDef tiles = p.main, pave = p.hi, road = p.lo;
            int streetN = mz - 22, roadN = mz - 25, roadS = mz - 31, streetS = mz - 34;
            int yardN = mz + 14 + 30;

            // the town round about: the main street in front of the station, and streets of terraced houses north and south
            int yardTop = mz + 14 + 30;
            var keepN = new List<CellRect> { Span(mx - 47, streetN + 1, mx + 47, yardTop + 1) };
            T_Street(p, site.minX, site.maxX, streetS, streetN, null);
            int northTo = T_Town(p, site.minX, site.maxX, streetN + 1, site.maxZ, 1, keepN);
            int southTo = T_Town(p, site.minX, site.maxX, streetS - 1, site.minZ, -1, null);
            // the pit's rock past the last of the houses
            foreach (IntVec3 c in p.map.AllCells)
            {
                if (p.Middle(c)) continue;
                int n = (int)(VNoise(c.x * 0.12f, c.z * 0.12f) * 4f);
                if (c.z > northTo + 1 + n || c.z < southTo - 1 - n) p.Rock(c);
            }
            // the station
            CellRect E = Span(mx - 22, mz - 16, mx + 22, mz + 14), W = Span(mx - 44, mz - 16, mx - 22, mz + 20), D = Span(mx + 22, mz - 16, mx + 44, mz + 20);
            T_Ground(p, Span(mx - 46, streetN + 1, mx + 46, mz - 17), pave, null);                    // the apron
            Walls(p, E, tiles); Walls(p, W, tiles); Walls(p, D, tiles);
            // the engine house: four bays, four doors, four engines
            int[] bays = { mx - 16, mx - 6, mx + 6, mx + 16 };
            foreach (int bx in bays)
            {
                Gap(p, new IntVec3(bx, 0, E.minZ), true, 5);
                for (int z = E.minZ + 1; z <= E.maxZ - 6; z++) if (((z - E.minZ) & 1) == 0) p.Floor(new IntVec3(bx, 0, z), pave);   // the wheel runs
                Put(p, F(PitFireStation.EngineDef), bx, mz - 9);
            }
            foreach (int bx in new[] { mx - 11, mx, mx + 11 }) for (int z = E.minZ + 2; z <= E.minZ + 3; z++) p.Wall(new IntVec3(bx, 0, z));   // the piers between the doors
            Put(p, F("FirePole"), mx - 11, mz + 4); Put(p, F("FirePole"), mx + 11, mz + 4); Put(p, F("FirePole"), mx, mz + 9);
            for (int z = E.minZ + 3; z <= E.maxZ - 3; z += 3) { Put(p, F("GearRack"), E.minX + 1, z); Put(p, F("GearRack"), E.maxX - 1, z); }
            Put(p, F("HoseReel"), E.minX + 1, E.maxZ - 2); Put(p, F("HoseReel"), E.maxX - 1, E.maxZ - 2);
            Put(p, F("AlarmBell"), mx, E.maxZ - 1);
            for (int x = E.minX + 3; x <= E.maxX - 3; x += 3) if (Mathf.Abs(x - mx) > 2 && Mathf.Abs(x - (mx + 16)) > 2) Put(p, F("FireBuckets"), x, E.maxZ - 1);
            Gap(p, new IntVec3(mx + 16, 0, E.maxZ), true, 3);                                         // out to the yard
            // west: the watch room, the mess, the kitchen
            HWall(p, W.minX, W.maxX, mz - 3); HWall(p, W.minX, W.maxX, mz + 9);
            Gap(p, new IntVec3(mx - 33, 0, W.minZ), true, 1); Gap(p, new IntVec3(W.maxX, 0, mz - 10), false, 1);
            Gap(p, new IntVec3(mx - 30, 0, mz - 3), true, 1); Gap(p, new IntVec3(mx - 36, 0, mz + 9), true, 1); Gap(p, new IntVec3(W.maxX, 0, mz + 3), false, 1);
            Put(p, F("WatchDesk"), mx - 28, mz - 9); Put(p, F("BentwoodChair"), mx - 28, mz - 11);
            Put(p, F("CallBoard"), mx - 28, mz - 4); Put(p, F("CallBoard"), mx - 27, mz - 4);
            Put(p, F(PitFireStation.StoveDef), W.minX + 2, mz - 7); Put(p, F("Bench"), W.minX + 2, mz - 11); Put(p, F("Bench"), W.minX + 2, mz - 12);
            for (int x = W.minX + 4; x <= W.maxX - 4; x += 6) { Put(p, F("MessTable"), x, mz + 3); Put(p, F("MessTable"), x + 1, mz + 3); Put(p, F("Bench"), x, mz + 1); Put(p, F("Bench"), x + 1, mz + 5); }
            for (int x = W.minX + 2; x <= W.maxX - 2; x += 4) Put(p, F("Stove"), x, W.maxZ - 1);
            for (int x = W.minX + 3; x <= W.maxX - 3; x++) if (x % 4 != 0) Put(p, F("PrepTable"), x, mz + 14);
            Put(p, F("Sink"), W.minX + 1, mz + 12);
            // east: the dormitory, the washroom
            HWall(p, D.minX, D.maxX, mz + 12);
            Gap(p, new IntVec3(D.minX, 0, mz - 4), false, 1); Gap(p, new IntVec3(mx + 33, 0, mz + 12), true, 1);
            for (int z = D.minZ + 2; z <= mz + 9; z += 3) { Put(p, F("BunkBed"), D.minX + 3, z); Put(p, F("BunkBed"), D.maxX - 1, z); Put(p, F("Locker"), D.minX + 5, z); Put(p, F("Locker"), D.maxX - 3, z); }
            for (int x = D.minX + 2; x <= D.maxX - 2; x += 3) Put(p, F("Sink"), x, D.maxZ - 1);

            // the drill yard behind
            CellRect Y = Span(mx - 44, E.maxZ, mx + 44, yardN);
            if (Y.Height > 16)
            {
                foreach (IntVec3 c in Y.EdgeCells) if (c.z > E.maxZ) p.Wall(c);
                Fill(p, Y.ContractedBy(1), pave);
                PutBig(p, F("DrillTower"), new IntVec3(mx - 30, 0, Y.maxZ - 10));
                for (int x = mx - 20; x <= mx + 10; x += 2) Put(p, F("HoseRack"), x, Y.maxZ - 1);
                Put(p, F("EscapeLadder"), mx - 8, Y.CenterCell.z + 4); Put(p, F("EscapeLadder"), mx - 4, Y.CenterCell.z + 4);
                Put(p, F("Hydrant"), mx - 24, Y.CenterCell.z);
                for (int z = Y.minZ + 2; z <= Y.maxZ - 2; z += 4) Most(p, F("FireBuckets"), Y.minX + 1, z, 0.5f);
                // the hose store along the east side, where the stables were
                CellRect st = Span(mx + 28, D.maxZ, Y.maxX, Y.maxZ);
                Walls(p, st, tiles);
                for (int z = st.minZ + 4; z <= st.maxZ - 2; z += 5) { HWall(p, st.minX + 6, st.maxX, z); Put(p, F("HoseRack"), st.maxX - 2, z - 2); Put(p, F("HoseReel"), st.maxX - 1, z - 3); }
                for (int z = st.minZ + 2; z <= st.maxZ - 2; z += 5) Gap(p, new IntVec3(st.minX, 0, z), false, 1);
            }

            // at the kerb, the hydrant; across the road, the last house they went out to
            int hx = mx + 14;
            Put(p, F("Hydrant"), hx, streetN);
            CellRect B = Span(mx + 7, streetS - 15, mx + 21, streetS - 1);
            foreach (IntVec3 c in B) { p.Clear(c); p.Floor(c, road); }
            foreach (IntVec3 c in B.EdgeCells) if (Rand.Chance(0.7f) && c.z != streetS - 1) p.Wall(c);
            HWall(p, B.minX, B.minX + 4, B.CenterCell.z); HWall(p, B.maxX - 3, B.maxX, B.CenterCell.z);
            for (int k = 0; k < 14; k++) Put(p, F("CharredBeam"), Rand.Range(B.minX + 1, B.maxX), Rand.Range(B.minZ + 1, B.maxZ));
            Put(p, F("EscapeLadder"), B.minX + 3, streetS + 1);
            for (int z = streetN - 1; z >= B.CenterCell.z; z--) Put(p, F("HoseRun"), hx, z);
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            Unspeck(p, 6);                                                     // (round 212) the cell left by the burnt house
        }
    }
}
