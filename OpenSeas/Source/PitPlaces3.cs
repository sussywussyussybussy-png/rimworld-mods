using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, the rounds after the first layouts (the user, 11 Dec: "infinite round loops ... make all layers have a
// perfect layout ... bring life and detail to every layer"). One layer, or a few, a round. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED SCHOOL (round 1). It was a grid of a hundred and more identical classrooms. Now a board school, as
        // the description has it, "classrooms of little wooden desks in rows, each with its inkwell, coats still on the
        // pegs, a blackboard at the front of every room ... and a bell in the corridor":
        //  - the site inside iron railings, two gates on the street side (one for the boys, one for the girls), a back gate;
        //  - the playground in front: hopscotch chalked on it, a great painted ring, drinking fountains by the wall, the
        //    shelter shed with its bench along the back, the outside toilets;
        //  - the school, E-shaped: the corridor along the front with the bell; the hall in the middle round the hole, the
        //    stage at its north end with the piano and the honours board, benches in rows for assembly; the head's study
        //    and the staff room on one side of it, the dining hall and the kitchen on the other; a corridor behind; the
        //    library and the top classes across the back;
        //  - the two wings, infants and juniors, each a corridor with classrooms off both sides: in each, the blackboard
        //    on the end wall, the teacher's desk before it, the little desks in pairs in rows, coat pegs on the back wall,
        //    a nature table or a globe; the first room off each wing is the cloakroom, pegs and lockers;
        //  - behind, the school garden: beds in rows and the caretaker's shed.
        static void SchoolLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            CellRect site = p.Inset(9);
            int bw = Mathf.Min(p.W - 36, 204), bh = Mathf.Min(p.H - 80, 112);
            int x0 = p.mid.x - bw / 2, x1 = x0 + bw - 1, z0 = p.mid.z - 30, z1 = Mathf.Min(z0 + bh - 1, site.maxZ - 8);
            int wingW = Mathf.Clamp(bw / 5, 26, 40);
            int wl = x0 + wingW, wr = x1 - wingW;                     // the walls between the wings and the middle
            int sc = z0 + 6;                                          // the wall behind the front corridor
            ThingDef desk = F("SchoolDesk"), board = F(PitSchool.BoardDef), tdesk = F("TeachersDesk"), pegs = F("CoatPegs"), locker = F("Locker"), bench = F("Bench");

            // the railings and the gates
            foreach (IntVec3 c in site.EdgeCells)
            {
                bool gate = (c.z == site.minZ && (Mathf.Abs(c.x - (x0 + wingW / 2)) <= 2 || Mathf.Abs(c.x - (x1 - wingW / 2)) <= 2)) || (c.z == site.maxZ && Mathf.Abs(c.x - p.mid.x) <= 2);
                if (gate) { p.Clear(c); p.doors.Add(c); } else if ((c.x + c.z) % 2 == 0) Post(p, c);      // iron railings: you can see (and squeeze) between them
            }
            // the playground
            CellRect yard = Span(site.minX + 1, site.minZ + 1, site.maxX - 1, z0 - 1);
            Fill(p, yard, p.hi);
            C1_Hopscotch(p, x0 + wingW / 2 + 8, site.minZ + 10);
            C1_Hopscotch(p, x1 - wingW / 2 - 14, site.minZ + 10);
            C1_Hopscotch(p, p.mid.x - 22, z0 - 12);
            p.Ring(new Vector3(p.mid.x + 0.5f, 0f, (site.minZ + z0) / 2 + 0.5f), Mathf.Min(14f, (z0 - site.minZ) / 3f), 0, 0f, delegate(IntVec3 c) { p.Floor(c, p.lo); });
            Put(p, F("DrinkingFountain"), p.mid.x - 8, z0 - 2); Put(p, F("DrinkingFountain"), p.mid.x + 8, z0 - 2);
            foreach (int dx in new[] { -5, -4, 4, 5 }) Put(p, F("SchoolMilkCrate"), p.mid.x + dx, z0 - 1);    // (round 97) the milk, for break
            // the netball court painted on the yard, benches along the school wall, the old trees by the railings
            CellRect court = Span(p.mid.x + 26, site.minZ + 8, Mathf.Min(p.mid.x + 70, site.maxX - 18), Mathf.Min(site.minZ + 34, z0 - 8));
            if (court.Width > 20) { foreach (IntVec3 c in court.EdgeCells) p.Floor(c, p.lo); for (int z = court.minZ; z <= court.maxZ; z++) p.Floor(new IntVec3(court.CenterCell.x, 0, z), p.lo); }
            for (int x = x0 + 4; x <= x1 - 4; x += 3) if (Mathf.Abs(x - p.mid.x) > 12 && Mathf.Abs(x - (x0 + wingW / 2)) > 3 && Mathf.Abs(x - (x1 - wingW / 2)) > 3) Most(p, bench, x, z0 - 2, 0.35f);
            foreach (IntVec3 tc in new[] { new IntVec3(site.minX + 20, 0, site.minZ + 4), new IntVec3(site.maxX - 20, 0, site.minZ + 4), new IntVec3(site.minX + 4, 0, z0 - 10), new IntVec3(site.maxX - 4, 0, z0 - 10), new IntVec3(p.mid.x - 40, 0, site.minZ + 4) })
                Put(p, F("LimeTree"), tc.x, tc.z);
            // the shelter shed, open to the yard, its bench along the back
            CellRect shed = Span(site.minX + 4, site.minZ + 6, site.minX + 12, Mathf.Min(site.minZ + 34, z0 - 4));
            VWall(p, shed.minX, shed.minZ, shed.maxZ); HWall(p, shed.minX, shed.maxX, shed.minZ); HWall(p, shed.minX, shed.maxX, shed.maxZ);
            for (int z = shed.minZ + 2; z <= shed.maxZ - 2; z++) Put(p, bench, shed.minX + 1, z);
            // the outside toilets: a row of cubicles, their doors to the yard
            CellRect loos = Span(site.maxX - 12, site.minZ + 6, site.maxX - 4, Mathf.Min(site.minZ + 36, z0 - 4));
            Walls(p, loos, p.main);
            for (int z = loos.minZ + 4; z <= loos.maxZ - 4; z += 4) { HWall(p, loos.minX + 3, loos.maxX, z); Gap(p, new IntVec3(loos.minX + 3, 0, z - 2), false, 1); }   // (round 63) the top cubicle at least 3 deep, with its door
            VWall(p, loos.minX + 3, loos.minZ, loos.maxZ);
            for (int z = loos.minZ + 2; z < loos.maxZ; z += 4) { Gap(p, new IntVec3(loos.minX + 3, 0, z), false, 1); Put(p, F("Sink"), loos.maxX - 1, z); }
            Gap(p, new IntVec3(loos.minX, 0, loos.CenterCell.z), false, 3);

            // the school
            CellRect b = Span(x0, z0, x1, z1);
            Walls(p, b, p.main);
            HWall(p, x0, x1, sc);
            Gap(p, new IntVec3(p.mid.x, 0, z0), true, 5);                                    // the front door
            Gap(p, new IntVec3(x0 + wingW / 2, 0, z0), true, 3); Gap(p, new IntVec3(x1 - wingW / 2, 0, z0), true, 3);   // boys, girls
            Put(p, F(PitSchool.BellDef), p.mid.x + 7, sc - 1);                                // the bell in the corridor
            for (int x = x0 + 4; x <= x1 - 4; x += 9) if (Mathf.Abs(x - p.mid.x) > 4) Most(p, pegs, x, z0 + 1, 0.6f);
            // the middle: hall, side rooms, back corridor, back rooms
            int midW = wr - wl - 1;
            int hallW = Mathf.Min(61, midW - 48);
            bool sides = hallW >= 30;
            if (!sides) hallW = midW;
            int hl = p.mid.x - hallW / 2, hr = hl + hallW - 1;
            int hallTop = Mathf.Min(sc + 48, z1 - 24);
            int bc = hallTop + 6;                                                             // the wall behind the back corridor
            VWall(p, wl, sc, z1); VWall(p, wr, sc, z1);
            if (sides) { VWall(p, hl - 1, sc, hallTop); VWall(p, hr + 1, sc, hallTop); }
            HWall(p, wl, wr, hallTop); HWall(p, wl, wr, bc);
            // the hall
            Gap(p, new IntVec3(p.mid.x - 10, 0, sc), true, 3); Gap(p, new IntVec3(p.mid.x + 10, 0, sc), true, 3);
            Gap(p, new IntVec3(p.mid.x, 0, hallTop), true, 3);
            CellRect stage = Span(hl, hallTop - 7, hr, hallTop - 1);
            Fill(p, stage, p.hi);
            Put(p, F("SchoolPiano"), hl + 4, hallTop - 2); Put(p, F("HonoursBoard"), p.mid.x - 6, hallTop - 1); Put(p, F("HonoursBoard"), p.mid.x + 6, hallTop - 1);
            Put(p, tdesk, p.mid.x, hallTop - 6);
            for (int z = sc + 3; z < hallTop - 9; z += 2)
                for (int x = hl + 2; x <= hr - 2; x++)
                {
                    if (Mathf.Abs(x - p.mid.x) < 3 || new IntVec3(x, 0, z).InHorDistOf(p.mid, 9f)) continue;
                    Most(p, bench, x, z, 0.93f);
                }
            if (sides)
            {
                // the head's study and the staff room, west of the hall
                int split = sc + (hallTop - sc) / 2;
                HWall(p, wl, hl - 1, split);
                CellRect study = Span(wl, sc, hl - 1, split), staff = Span(wl, split, hl - 1, hallTop);
                Gap(p, new IntVec3(study.CenterCell.x, 0, sc), true, 1);
                Gap(p, new IntVec3(staff.CenterCell.x, 0, hallTop), true, 1);
                Gap(p, new IntVec3(hl - 1, 0, staff.CenterCell.z), false, 1);
                Put(p, tdesk, study.CenterCell.x, study.CenterCell.z + 2); Put(p, F("SchoolGlobe"), study.maxX - 2, study.minZ + 2);
                Put(p, F("HonoursBoard"), study.CenterCell.x, study.maxZ - 1);
                for (int z = study.minZ + 2; z < study.maxZ - 1; z++) Most(p, F("Bookshelf"), study.minX + 1, z, 0.8f);
                for (int x = staff.minX + 4; x <= staff.maxX - 4; x++) { Put(p, F("DinnerTable"), x, staff.CenterCell.z); }
                for (int x = staff.minX + 4; x <= staff.maxX - 4; x += 2) { Put(p, bench, x, staff.CenterCell.z - 1); Put(p, bench, x, staff.CenterCell.z + 1); }
                Put(p, F("Sink"), staff.minX + 1, staff.maxZ - 2); Along(p, pegs, Span(staff.minX, staff.maxZ - 3, staff.maxX, staff.maxZ), 3, 0.8f);
                // the dining hall and the kitchen, east of the hall
                int ksplit = hallTop - Mathf.Max(8, (hallTop - sc) / 4);
                HWall(p, hr + 1, wr, ksplit);
                CellRect dining = Span(hr + 1, sc, wr, ksplit), kitchen = Span(hr + 1, ksplit, wr, hallTop);
                Gap(p, new IntVec3(dining.CenterCell.x, 0, sc), true, 3); Gap(p, new IntVec3(hr + 1, 0, dining.CenterCell.z), false, 3);
                Gap(p, new IntVec3(kitchen.CenterCell.x, 0, ksplit), true, 1);
                for (int z = dining.minZ + 3; z <= dining.maxZ - 3; z += 4)
                    for (int x = dining.minX + 3; x <= dining.maxX - 3; x++)
                    {
                        if (Mathf.Abs(x - dining.CenterCell.x) < 2) continue;
                        Put(p, F("DinnerTable"), x, z);
                        if (x % 2 == 0) { Put(p, bench, x, z - 1); Put(p, bench, x, z + 1); }
                    }
                for (int x = kitchen.minX + 2; x <= kitchen.maxX - 2; x += 2) Most(p, F("Sink"), x, kitchen.maxZ - 1, 0.6f);
                for (int x = kitchen.minX + 3; x <= kitchen.maxX - 3; x++) Put(p, F("PrepTable"), x, kitchen.CenterCell.z);
            }
            // the back corridor joins the wings; the library and the top classes across the back
            Gap(p, new IntVec3(wl, 0, hallTop + 3), false, 3); Gap(p, new IntVec3(wr, 0, hallTop + 3), false, 3);
            int third = (wr - wl) / 3;
            int l1 = wl + third, l2 = wl + 2 * third;
            VWall(p, l1, bc, z1); VWall(p, l2, bc, z1);
            CellRect library = Span(wl, bc, l1, z1);
            Gap(p, new IntVec3(library.CenterCell.x, 0, bc), true, 3);
            for (int z = library.minZ + 3; z < library.maxZ - 2; z += 3)
                for (int x = library.minX + 2; x <= library.maxX - 2; x++) if (Mathf.Abs(x - library.CenterCell.x) > 2) Most(p, F("Bookshelf"), x, z, 0.9f);
            Put(p, F("SchoolGlobe"), library.CenterCell.x, library.maxZ - 2);
            // the top classes: each third split into two rooms off the back corridor, the doors on the corridor side
            int bmid = (bc + z1) / 2;
            foreach (int ax in new[] { l1, l2 })
            {
                int ex = ax == l1 ? l2 : wr;
                HWall(p, ax, ex, bmid);
                Gap(p, new IntVec3((ax + ex) / 2, 0, bc), true, 1);
                VWall(p, (ax + ex) / 2 + 3, bmid, z1);                          // the back room is two: an art room and a little classroom
                Gap(p, new IntVec3((ax + ex) / 2 - 3, 0, bmid), true, 1); Gap(p, new IntVec3((ax + ex) / 2 + 6, 0, bmid), true, 1);
                C1_Classroom(p, Span(ax, bc, ex, bmid), true, desk, board, tdesk, pegs);
                C1_Classroom(p, Span(ax, bmid, (ax + ex) / 2 + 3, z1), false, desk, board, tdesk, pegs);
                C1_Classroom(p, Span((ax + ex) / 2 + 3, bmid, ex, z1), false, desk, board, tdesk, pegs);
            }
            // the wings
            for (int side = 0; side < 2; side++)
            {
                int a = side == 0 ? x0 : wr, e = side == 0 ? wl : x1;
                int cx = (a + e) / 2;
                VWall(p, cx - 3, sc, z1); VWall(p, cx + 3, sc, z1);
                Gap(p, new IntVec3(cx, 0, sc), true, 5);
                int room = 13;
                bool first = true;
                for (int rz = sc; z1 - rz >= 8; rz += room)
                {
                    int top = Mathf.Min(rz + room, z1);
                    if (z1 - top < 8) top = z1;                          // (round 63) the last room takes what is left, so none is shut
                    HWall(p, a, cx - 3, top); HWall(p, cx + 3, e, top);
                    CellRect west = Span(a, rz, cx - 3, top), east = Span(cx + 3, rz, e, top);
                    Gap(p, new IntVec3(cx - 3, 0, rz + 3), false, 1); Gap(p, new IntVec3(cx + 3, 0, rz + 3), false, 1);
                    if (first) { C1_Cloakroom(p, west, pegs, locker, bench); C1_Cloakroom(p, east, pegs, locker, bench); first = false; continue; }
                    C1_Classroom(p, west, false, desk, board, tdesk, pegs);
                    C1_Classroom(p, east, false, desk, board, tdesk, pegs);
                }
            }
            // the school garden and the caretaker's shed behind
            if (site.maxZ - z1 > 10)
            {
                Fill(p, Span(x0 + 8, z1 + 2, x1 - 8, site.maxZ - 2), p.main);
                for (int z = z1 + 4; z < site.maxZ - 3; z += 3)
                    for (int x = x0 + 12; x <= x1 - 12; x++) if ((x - x0) % 18 < 13) p.Floor(new IntVec3(x, 0, z), p.lo);
                Put(p, F("GardenShed"), x1 - 6, site.maxZ - 4);
            }
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            // (round 420) the playground was the barest of it: conkers on their strings, dropped where the game stopped, and
            // paper darts folded out of exercise-book pages, flown once from the classroom windows and gone soft. Only on the
            // yard's own tarmac (not the painted lines, the hopscotch or the court), never by the hole, nor beside anything
            // standing
            ThingDef conkD = F("Conkers"), dartD = F("PaperDart");
            for (int sx = 7; conkD != null && dartD != null && sx < p.W - 7; sx += 6)
                for (int sz = 7; sz < p.H - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (!yard.Contains(c) || c.InHorDistOf(p.mid, 14f) || c.GetTerrain(p.map) != p.hi || !Chance(0.4f)) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    ThingDef what = Chance(0.45f) ? conkD : dartD;
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // a classroom: the blackboard on the north wall, the teacher's desk before it, little desks in pairs in rows
        // facing it, the coat pegs on the back wall, and under the window a nature table, or the globe
        static void C1_Classroom(PitPlan p, CellRect r, bool big, ThingDef desk, ThingDef board, ThingDef tdesk, ThingDef pegs)
        {
            int cx = r.CenterCell.x;
            Put(p, board, cx, r.maxZ - 1); if (r.Width > 14) { Put(p, board, cx - 2, r.maxZ - 1); Put(p, board, cx + 2, r.maxZ - 1); }
            Put(p, tdesk, cx + (r.Width > 12 ? 4 : 2), r.maxZ - 3);
            for (int z = r.maxZ - 5; z >= Mathf.Max(r.minZ + 3, r.maxZ - 15); z -= 2)
                for (int x = r.minX + 2; x <= r.maxX - 2; x++)
                    if ((x - r.minX - 2) % 3 != 2 && Chance(0.95f)) Put(p, desk, x, z);
            for (int x = r.minX + 2; x <= r.maxX - 2; x += 3) Most(p, pegs, x, r.minZ + 1, 0.85f);
            Put(p, Chance(0.6f) ? F("NatureTable") : F("SchoolGlobe"), r.minX + 1, r.maxZ - 2);
            if (big) Put(p, F("Bookshelf"), r.maxX - 1, r.CenterCell.z);
        }

        // a cloakroom: rows of coat pegs with the coats still on them, lockers, a bench down the middle
        static void C1_Cloakroom(PitPlan p, CellRect r, ThingDef pegs, ThingDef locker, ThingDef bench)
        {
            for (int x = r.minX + 2; x <= r.maxX - 2; x++) { Most(p, pegs, x, r.maxZ - 1, 0.9f); Most(p, locker, x, r.minZ + 1, 0.8f); }
            for (int x = r.minX + 3; x <= r.maxX - 3; x++) Put(p, bench, x, r.CenterCell.z);
        }

        // hopscotch chalked on the yard: 1, 2, 3, 4-5, 6, 7-8, home
        static void C1_Hopscotch(PitPlan p, int x, int z)
        {
            int[] widths = { 1, 1, 1, 2, 1, 2, 1 };
            for (int i = 0; i < widths.Length; i++)
                for (int k = 0; k < widths[i]; k++)
                {
                    int cx = x + i * 2, cz = z + (widths[i] == 2 ? (k == 0 ? -1 : 1) : 0);
                    p.Floor(new IntVec3(cx, 0, cz), p.lo); p.Floor(new IntVec3(cx + 1, 0, cz), p.lo);
                }
        }
    }
}
