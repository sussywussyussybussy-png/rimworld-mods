using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 21 of the perfect cesspit: the drowned telephone exchange, which was one box of 1,830 switchboards in
// short rows, with the hole among them. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED TELEPHONE EXCHANGE. "A long room of switchboards gone green, with brass jacks in rows and the cords
        // still plugged in, high stools in front of them with headsets hanging off the backs, little lamps over every jack, a
        // supervisor's desk on a dais, and a wall of directories swollen to twice their size." As a real manual exchange:
        //  - the switch room, long, east to west across the middle with the hole in it: the boards in one unbroken line
        //    down each long wall, the operators facing them, and a back-to-back suite of boards down the room either side of
        //    the hole (PitExchange: a diver sits at a board to put a call through); the wall of directories at the west end;
        //    the supervisor's desk on its dais at the east end, where she could see every board;
        //  - north of it: the operators' rest room, the apparatus room (racks of relays: quiet by day, clicking and lit at
        //    night, PitNightShift; taken apart, steel and parts), and the chief's office;
        //  - south of it: the cloakroom, the public call office with its telephone boxes and the doors to the street, and
        //    the directory store;
        //  - the street outside.
        static void ExchangeLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int mx = p.mid.x, mz = p.mid.z;
            ThingDef board = F(PitExchange.BoardDef), stool = F("HighStool"), phone = F("WallPhone"), dirs = F("DirectoryShelf"),
                desk = F("SupervisorDesk"), relay = F("RelayRack"), box = F("PhoneBox"), counter = F("Counter"), bench = F("Bench"),
                arm = F("Armchair"), cafe = F("CafeTable"), locker = F("Locker"), coats = F("CoatRail"), lamp = F("IronLamppost");
            int hw = Mathf.Min(p.W - 40, 160) / 2, hh = Mathf.Min(p.H - 50, 116) / 2;
            int ch = Mathf.CeilToInt(p.keep) + 13;
            CellRect b = Span(mx - hw, mz - hh, mx + hw, mz + hh);
            int top = mz + ch, bot = mz - ch;
            Walls(p, b, p.main);
            HWall(p, b.minX, b.maxX, top); HWall(p, b.minX, b.maxX, bot);

            // ---- the switch room
            CellRect sr = Span(b.minX + 1, bot + 1, b.maxX - 1, top - 1);
            int bx0 = sr.minX + 5, bx1 = sr.maxX - 12;                 // the boards run from the directories to the dais
            for (int x = sr.minX + 1; x <= sr.maxX - 1; x++) for (int z = sr.minZ; z <= sr.maxZ; z++) p.Floor(new IntVec3(x, 0, z), p.main);
            p.Ring(p.MidV, p.keep + 1.5f, 0, 0f, delegate(IntVec3 q) { if (!p.Solid(q)) p.Floor(q, p.lo); });
            // the doors from the switch room into the rooms north and south, worked out first so the boards leave them clear
            int nRooms = 4, sRooms = 3;
            List<int> nWalls = new List<int>(), sWalls = new List<int>();
            for (int i = 1; i < nRooms; i++) nWalls.Add(b.minX + (b.Width * i) / nRooms);
            for (int i = 1; i < sRooms; i++) sWalls.Add(b.minX + (b.Width * i) / sRooms);
            nWalls.RemoveAt(1);                                             // the apparatus room takes two
            List<int> nDoors = new List<int>(), sDoors = new List<int>();
            int prev = b.minX;
            foreach (int w in nWalls) { nDoors.Add((prev + w) / 2); prev = w; }
            nDoors.Add((prev + b.maxX) / 2);
            prev = b.minX;
            foreach (int w in sWalls) { sDoors.Add((prev + w) / 2); prev = w; }
            sDoors.Add((prev + b.maxX) / 2);
            Func<int, List<int>, bool> nearDoor = delegate(int x, List<int> doors) { foreach (int d in doors) if (Mathf.Abs(x - d) <= 2) return true; return false; };
            // the line of boards down each long wall, the stools before them
            for (int x = bx0; x <= bx1; x++)
            {
                if (!nearDoor(x, nDoors)) { Put(p, board, x, sr.maxZ); if (x % 2 == 0) Put(p, stool, x, sr.maxZ - 1); }
                if (!nearDoor(x, sDoors)) { Put(p, board, x, sr.minZ); if (x % 2 == 0) Put(p, stool, x, sr.minZ + 1); }
            }
            // the back-to-back suites down the room either side of the hole
            for (int s = -1; s <= 1; s += 2)
            {
                int z0 = s > 0 ? mz + Mathf.CeilToInt(p.keep) + 5 : mz - Mathf.CeilToInt(p.keep) - 6;
                for (int x = bx0 + 4; x <= bx1 - 4; x++)
                {
                    if ((x - bx0) % 26 < 3) continue;                       // the ways across
                    Put(p, board, x, z0); Put(p, board, x, z0 + 1);
                    if (x % 2 == 0) { Put(p, stool, x, z0 - 1); Put(p, stool, x, z0 + 2); }
                }
            }
            for (int z = sr.minZ + 1; z <= sr.maxZ - 1; z++) Put(p, dirs, sr.minX, z);          // the wall of directories
            CellRect dais = Span(sr.maxX - 8, mz - 4, sr.maxX - 1, mz + 4);
            foreach (IntVec3 c in dais) p.Floor(c, p.hi);
            Put(p, desk, dais.minX + 3, mz); Put(p, stool, dais.minX + 4, mz);
            Put(p, phone, dais.maxX, mz - 3); Put(p, phone, dais.maxX, mz + 3);

            // ---- the rooms north
            foreach (int w in nWalls) VWall(p, w, top, b.maxZ);
            foreach (int d in nDoors) Gap(p, new IntVec3(d, 0, top), true, 3);
            int[] nx = { b.minX, nWalls[0], nWalls[1], b.maxX };
            CellRect rest = Span(nx[0] + 1, top + 1, nx[1] - 1, b.maxZ - 1), app = Span(nx[1] + 1, top + 1, nx[2] - 1, b.maxZ - 1), chief = Span(nx[2] + 1, top + 1, nx[3] - 1, b.maxZ - 1);
            Fill(p, rest, p.hi); Fill(p, app, p.lo); Fill(p, chief, p.main);
            for (int x = rest.minX + 3; x <= rest.maxX - 3; x += 6)
                for (int z = rest.minZ + 4; z <= rest.maxZ - 4; z += 6) { Most(p, cafe, x, z, 0.8f); Most(p, arm, x + 1, z, 0.6f); Most(p, arm, x - 1, z, 0.6f); }
            for (int x = rest.minX + 1; x <= rest.maxX - 1; x += 2) Most(p, locker, x, rest.maxZ, 0.85f);
            for (int x = app.minX + 3; x <= app.maxX - 3; x += 7)
                for (int z = app.minZ + 3; z <= app.maxZ - 3; z++) { if ((z - app.minZ) % 7 < 2) continue; Most(p, relay, x, z, 0.6f); }
            Put(p, desk, chief.CenterCell.x, chief.maxZ - 4); Put(p, arm, chief.CenterCell.x, chief.maxZ - 2);
            for (int z = chief.minZ + 2; z <= chief.maxZ - 1; z += 2) { Most(p, dirs, chief.maxX, z, 0.85f); }
            Put(p, arm, chief.minX + 3, chief.minZ + 4); Put(p, cafe, chief.minX + 5, chief.minZ + 4);
            // the board table where the engineers met, chairs down both sides
            int tz = chief.CenterCell.z - 2;
            for (int x = chief.minX + 6; x <= chief.maxX - 8; x++)
            {
                Put(p, cafe, x, tz);
                if (x % 2 == 0) { Put(p, arm, x, tz + 1); Put(p, arm, x, tz - 1); }
            }
            for (int x = chief.minX + 1; x <= chief.maxX - 1; x += 3) Most(p, phone, x, chief.minZ, 0.4f);

            // ---- the rooms south
            foreach (int w in sWalls) VWall(p, w, b.minZ, bot);
            foreach (int d in sDoors) Gap(p, new IntVec3(d, 0, bot), true, 3);
            int[] sx = { b.minX, sWalls[0], sWalls[1], b.maxX };
            CellRect cloak = Span(sx[0] + 1, b.minZ + 1, sx[1] - 1, bot - 1), call = Span(sx[1] + 1, b.minZ + 1, sx[2] - 1, bot - 1), store = Span(sx[2] + 1, b.minZ + 1, sx[3] - 1, bot - 1);
            Fill(p, cloak, p.hi); Fill(p, call, p.hi); Fill(p, store, p.lo);
            for (int x = cloak.minX + 3; x <= cloak.maxX - 3; x += 5)
                for (int z = cloak.minZ + 3; z <= cloak.maxZ - 3; z += 4) Most(p, coats, x, z, 0.8f);
            for (int z = cloak.minZ + 1; z <= cloak.maxZ - 1; z += 2) Most(p, locker, cloak.minX, z, 0.85f);
            int ccx = call.CenterCell.x;
            Gap(p, new IntVec3(ccx, 0, b.minZ), true, 5);                                          // the street doors
            for (int x = call.minX + 1; x <= call.maxX - 1; x += 3) if (Mathf.Abs(x - ccx) > 4) Put(p, box, x, call.minZ + 1);
            for (int z = call.minZ + 4; z <= call.maxZ - 2; z += 3) { Put(p, box, call.minX, z); Put(p, box, call.maxX, z); }
            for (int x = ccx - 6; x <= ccx + 6; x++) if (Mathf.Abs(x - ccx) > 1) Put(p, counter, x, call.maxZ - 4);
            for (int x = call.minX + 5; x <= call.maxX - 5; x += 4) if (Mathf.Abs(x - ccx) > 3) Put(p, bench, x, call.CenterCell.z - 2);
            for (int x = store.minX + 3; x <= store.maxX - 3; x += 4)
                for (int z = store.minZ + 2; z <= store.maxZ - 2; z++) { if (z == store.CenterCell.z) continue; Most(p, dirs, x, z, 0.75f); }
            // wall telephones along the switch room's end walls, and by every door
            for (int z = sr.minZ + 3; z <= sr.maxZ - 3; z += 6) Put(p, phone, sr.maxX, z);
            foreach (int d in nDoors) Put(p, phone, d + 3, sr.maxZ - 1);

            // ---- the street (round 71): the exchange stands in its town, the high street past its doors, the terraces round
            // about whose telephones it put through
            tOffices = true;                                                                       // (round 140) the exchange stands among offices
            T_Around(p, new List<CellRect> { b });
            Put(p, box, ccx - 8, b.minZ - 3); Put(p, box, ccx + 8, b.minZ - 3);

            ClearDoors(p);
            p.Rim(4f);
            Unshut(p);
        }
    }
}
