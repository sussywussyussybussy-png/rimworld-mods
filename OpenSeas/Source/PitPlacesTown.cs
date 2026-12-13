using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 8 of the perfect cesspit: the town round about. Streets of terraced houses for every layer that stands
// in a town (the fire station first), so that the place sits in its streets and does not float in the silt.
// Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        static bool T_Kept(List<CellRect> keep, IntVec3 c)
        {
            if (keep != null) foreach (CellRect r in keep) if (r.Contains(c)) return true;
            return false;
        }

        static void T_Ground(PitPlan p, CellRect r, TerrainDef t, List<CellRect> keep)
        {
            foreach (IntVec3 c in r) if (c.InBounds(p.map) && !p.Middle(c) && !T_Kept(keep, c)) { p.Clear(c); p.Floor(c, t); }
        }

        // A street running east-west from x0 to x1, zS..zN (9 deep is right): pavements, the road, lamps on both sides.
        static void T_Street(PitPlan p, int x0, int x1, int zS, int zN, List<CellRect> keep)
        {
            T_Ground(p, Span(x0, zS, x1, zN), p.hi, keep);
            T_Ground(p, Span(x0, zS + 2, x1, zN - 2), p.lo, keep);
            for (int x = x0 + 4; x <= x1 - 2; x += 12)
            {
                if (!T_Kept(keep, new IntVec3(x, 0, zN))) Put(p, F("IronLamppost"), x, zN);
                if (!T_Kept(keep, new IntVec3(x + 6, 0, zS))) Put(p, F("IronLamppost"), x + 6, zS);
            }
            // (round 111) the street's furniture along the kerbs: a pillar box now and then, a bus shelter, the hydrants, a bench,
            // each on the outer row of the pavement so the inner row stays clear to walk
            for (int x = x0 + 9; x <= x1 - 4; x += 12)
            {
                int k = (x - x0) / 12;
                string what = k % 5 == 1 ? "PillarBox" : k % 7 == 5 ? "BusShelter" : k % 3 == 0 ? "Hydrant" : k % 4 == 2 ? "Bench" : null;   // (round 126) the bus stop
                if (tSeaside && k % 4 == 3) what = "IceCreamKiosk";                                               // (round 137) the front
                if (tTheatre && (k % 3 == 1 || what == null))
                {
                    // (round 138) the playbills: a hoarding two cells long on the outer row of the pavement
                    int zh = k % 2 == 0 ? zN : zS;
                    IntVec3 ch = new IntVec3(x, 0, zh);
                    if (!T_Kept(keep, ch) && !T_Kept(keep, ch + IntVec3.East) && Chance(0.85f)) PutBig(p, F("PlaybillHoarding"), ch);
                    continue;
                }
                if (what == null) continue;
                int z = k % 2 == 0 ? zN : zS;
                if (!T_Kept(keep, new IntVec3(x, 0, z))) Most(p, F(what), x, z, 0.85f);
            }
        }

        // One row of terraced houses, x0..x1, z0..z1 (15 deep), the fronts on the south side (frontSouth) or the north:
        // two-up-two-down, a front parlour (the grate, the aspidistra in the window), the back kitchen (the range, the
        // table laid for tea), the yard (the mangle, the butt, the washing), the gate onto the back lane. Every other house
        // the other way round, as terraces go; now and then one shut up, now and then a ginnel through to the lane.
        // (round 133) set by a place in a better part of town (the grand hotel, the planetarium, the library) just before
        // its T_Around: its streets are villas, not terraces. T_Around clears it again.
        static bool tVillas;

        // One row of villas, x0..x1, z0..z1 (15 deep), the fronts on the south side (frontSouth) or the north: each one a
        // house of its own on a plot two terrace houses wide, a front garden behind railings, the drawing room (its grate,
        // the aspidistra in the bay) and the kitchen behind a hall, the back garden down to the lane with a lime or a
        // clipped peacock in it, a bench, an urn.
        static void T_VillaRow(PitPlan p, int x0, int x1, int z0, int z1, bool frontSouth, List<CellRect> keep)
        {
            int n = 0;
            TerrainDef lawn = C_Terrain("OS_PitParkLawn", p.lo);
            for (int x = x0; x + 14 <= x1; x += 14, n++)
            {
                CellRect plot = Span(x, z0, x + 14, z1);
                bool skip = false;
                foreach (IntVec3 c in plot) if (T_Kept(keep, c) || p.Middle(c)) { skip = true; break; }
                if (skip) continue;
                int d1 = z1 - z0, xa = x;
                Func<int, int> Z = delegate(int d) { return frontSouth ? z0 + d : z0 + d1 - d; };
                bool flip = (n & 1) == 1;
                Func<int, int> X = delegate(int o) { return flip ? xa + 14 - o : xa + o; };
                foreach (IntVec3 c in plot) { p.Clear(c); p.Floor(c, lawn); }
                // the garden walls down the sides, the railings along the front, the back wall on the lane, a gate in each
                for (int d = 0; d <= d1; d++) { p.Wall(new IntVec3(x, 0, Z(d))); p.Wall(new IntVec3(x + 14, 0, Z(d))); }
                for (int o = 1; o <= 13; o++)
                {
                    if (o != 6 && o != 7 && (o & 1) == 0) Post(p, new IntVec3(X(o), 0, Z(0)));
                    p.Wall(new IntVec3(X(o), 0, Z(d1)));
                }
                for (int d = 1; d <= 3; d++) p.Floor(new IntVec3(X(6), 0, Z(d)), p.hi);                 // the path to the door
                // the house: X2..11, Z4..10, the hall and the stair between the drawing room and the kitchen
                for (int o = 2; o <= 11; o++) { p.Wall(new IntVec3(X(o), 0, Z(4))); p.Wall(new IntVec3(X(o), 0, Z(10))); }
                for (int d = 4; d <= 10; d++) { p.Wall(new IntVec3(X(2), 0, Z(d))); p.Wall(new IntVec3(X(11), 0, Z(d))); p.Wall(new IntVec3(X(7), 0, Z(d))); }
                for (int o = 3; o <= 10; o++) for (int d = 5; d <= 9; d++) if (o != 7) p.Floor(new IntVec3(X(o), 0, Z(d)), p.main);
                foreach (IntVec3 c in new[] { new IntVec3(X(6), 0, Z(4)), new IntVec3(X(7), 0, Z(7)), new IntVec3(X(9), 0, Z(10)) })
                { p.Clear(c); p.Floor(c, p.hi); p.doors.Add(c); }
                Put(p, F("ParlourGrate"), X(3), Z(9));
                Most(p, F("Aspidistra"), X(3), Z(5), 0.85f);
                Most(p, F("BentwoodChair"), X(4), Z(8), 0.6f);
                Put(p, F("KitchenRange"), X(10), Z(5));
                Most(p, F("KitchenTable"), X(10), Z(8), 0.8f);
                // the back garden
                ThingDef tree = Rand.Chance(0.6f) ? F("LimeTree") : F("Topiary");
                Most(p, tree, X(4), Z(12), 0.85f);
                Most(p, F("Bench"), X(11), Z(12), 0.6f);
                Most(p, F("FlowerUrn"), X(2), Z(2), 0.5f);
                foreach (IntVec3 c in new[] { new IntVec3(X(9), 0, Z(d1)) }) { p.Clear(c); p.Floor(c, p.hi); p.doors.Add(c); }
            }
        }

        // (round 134) set by a place in the works quarter (the printworks, the brewery; round 139 the boatyard's docks and
        // the station's goods side) just before its T_Around: its
        // streets are warehouses, not terraces. T_Around clears it again.
        static bool tWarehouses;

        // One row of warehouses, x0..x1, z0..z1 (15 deep): each a long brick store three plots wide with its loading doors
        // on the street and on the lane, the packing cases stacked in bays either side of the gangway down the middle, an
        // oil drum in a corner, the sack hoist coming down through the floor above; between each and the next its yard,
        // cobbled, open front and back, now and then a drum left out.
        static void T_WarehouseRow(PitPlan p, int x0, int x1, int z0, int z1, bool frontSouth, List<CellRect> keep)
        {
            for (int x = x0; x + 21 <= x1; x += 28)
            {
                CellRect wh = Span(x, z0, x + 21, z1);
                bool skip = false;
                foreach (IntVec3 c in wh) if (T_Kept(keep, c) || p.Middle(c)) { skip = true; break; }
                if (skip) continue;
                int d1 = z1 - z0, mx = x + 10;
                Func<int, int> Z = delegate(int d) { return frontSouth ? z0 + d : z0 + d1 - d; };
                foreach (IntVec3 c in wh) { p.Clear(c); p.Floor(c, p.main); }
                foreach (IntVec3 c in wh.EdgeCells) p.Wall(c);
                foreach (int d in new[] { 0, d1 })                                                         // the loading doors
                    for (int o = -1; o <= 1; o++) { IntVec3 c = new IntVec3(mx + o, 0, Z(d)); p.Clear(c); p.Floor(c, p.hi); p.doors.Add(c); }
                for (int d = 1; d < d1; d++) for (int o = -1; o <= 1; o++) p.Floor(new IntVec3(mx + o, 0, Z(d)), p.hi);   // the gangway
                for (int d = 3; d <= d1 - 3; d += 3)
                    foreach (int o in new[] { 3, 6, 14, 17 })
                        Most(p, F("PackingCases"), x + o, Z(d), 0.6f);
                Most(p, F("OilDrum"), x + 1, Z(d1 - 1), 0.4f);
                Most(p, F("SackHoist"), mx - 3, Z(d1 / 2), 0.7f);
                // the yard to the east of it, x+21..x+28
                if (x + 28 <= x1)
                {
                    CellRect yd = Span(x + 22, z0, x + 27, z1);
                    bool clear = true;
                    foreach (IntVec3 c in yd) if (T_Kept(keep, c) || p.Middle(c)) { clear = false; break; }
                    if (clear)
                    {
                        foreach (IntVec3 c in yd) { p.Clear(c); p.Floor(c, p.hi); }
                        for (int d = 0; d <= d1; d++) p.Wall(new IntVec3(x + 28, 0, Z(d)));
                        Most(p, F("OilDrum"), x + 23, Z(d1 / 2), 0.3f);
                        Most(p, F("WatchmansHut"), x + 26, Z(d1 / 2 - 1), 0.35f);                       // (round 149) the night watchman
                    }
                }
            }
        }

        // (round 135) set by a shop's own layout (the toyshop, the chemist's, the tailor's, the pawnshop, the waxworks, the
        // department store) just before its T_Around: its terraces are a high street, every front room a shop of its kind
        // (the grocer's, the baker's, the ironmonger's, the chemist's, the newsagent's), a pub every so often. T_Around
        // clears it again.
        static bool tHighStreet;

        // (round 137) set by a place at the seaside (the lido, the aquarium) just before its T_Around: its terraces are
        // boarding houses, VACANCIES in the front window, the front room laid as the guests' dining room, and an ice-cream
        // kiosk on the front now and then. T_Around clears it again.
        static bool tSeaside;

        // (round 138) set by a place of an evening out (the stage, the picture studio, the rink, the bowling lanes) just
        // before its T_Around: its town is theatre-land, playbill hoardings along the street and a pub every few doors.
        // T_Around clears it again.
        static bool tTheatre;

        // (round 140) set by a place of business (the exchange, the town hall) just before its T_Around: two front rooms
        // in three round it are offices, the firm's name in gilt across the window and the clerks' high desks where the
        // parlour was. T_Around clears it again.
        static bool tOffices;

        static void T_Terrace(PitPlan p, int x0, int x1, int z0, int z1, bool frontSouth, List<CellRect> keep)
        {
            if (tVillas) { T_VillaRow(p, x0, x1, z0, z1, frontSouth, keep); return; }
            if (tWarehouses) { T_WarehouseRow(p, x0, x1, z0, z1, frontSouth, keep); return; }
            int n = 0, chapelLeft = 0;
            for (int x = x0; x + 7 <= x1; x += 7, n++)
            {
                if (chapelLeft > 0) { chapelLeft--; continue; }
                CellRect plot = Span(x, z0, x + 7, z1);
                bool skip = false;
                foreach (IntVec3 c in plot.EdgeCells) if (T_Kept(keep, c) || p.Middle(c)) { skip = true; break; }
                if (skip) continue;
                // (round 114) now and then three plots are a little chapel instead: its door on the street, the pews in two
                // blocks either side of the aisle, facing the altar at its head
                if ((n + z0 * 7) % 23 == 15 && x + 21 <= x1 && Rand.Chance(0.4f))         // (each row at its own place along)
                {
                    CellRect ch = Span(x, z0, x + 21, z1);
                    bool clear = true;
                    foreach (IntVec3 c in ch) if (T_Kept(keep, c) || p.Middle(c)) { clear = false; break; }
                    if (clear)
                    {
                        int d1c = z1 - z0, mx = x + 10;
                        Func<int, int> ZC = delegate(int d) { return frontSouth ? z0 + d : z0 + d1c - d; };
                        foreach (IntVec3 c in ch) { p.Clear(c); p.Floor(c, p.main); }
                        foreach (IntVec3 c in ch.EdgeCells) p.Wall(c);
                        foreach (IntVec3 c in new[] { new IntVec3(mx, 0, ZC(0)), new IntVec3(mx + 1, 0, ZC(0)) })
                        { p.Clear(c); p.Floor(c, p.hi); p.doors.Add(c); }
                        for (int d = 1; d < d1c; d++) { p.Floor(new IntVec3(mx, 0, ZC(d)), p.hi); p.Floor(new IntVec3(mx + 1, 0, ZC(d)), p.hi); }   // the aisle
                        for (int d = 3; d <= d1c - 5; d += 2)
                            for (int o = 2; o <= 8; o++) { Most(p, F("ChapelPew"), x + o, ZC(d), 0.92f); Most(p, F("ChapelPew"), x + 21 - o, ZC(d), 0.92f); }
                        Put(p, F("ChapelAltar"), mx, ZC(d1c - 2));
                        chapelLeft = 2;
                        continue;
                    }
                }
                // (round 121) now and then four plots are a little railed green, from the street through to the back lane:
                // lawn, a cross of gravel paths, the sundial where they meet, benches along them, urns at the corners, the
                // drinking fountain and a lamp post by the gate
                if ((n + z0 * 5) % 19 == 7 && x + 28 <= x1 && Rand.Chance(0.35f))
                {
                    CellRect gr = Span(x, z0, x + 28, z1);
                    bool clear = true;
                    foreach (IntVec3 c in gr) if (T_Kept(keep, c) || p.Middle(c)) { clear = false; break; }
                    if (clear)
                    {
                        TerrainDef lawn = C_Terrain("OS_PitParkLawn", p.lo);
                        int gx = x + 14, gz = (z0 + z1) / 2;
                        if (((n + z0) & 1) == 0)
                        {
                            // (round 132) or the market square: cobbles from the street through to the lane, the town well in
                            // the middle, the greengrocers' stalls in a row either side of it, a lamp post at the street end
                            foreach (IntVec3 c in gr) { p.Clear(c); p.Floor(c, p.hi); }
                            for (int zz = z0; zz <= z1; zz++) { p.Wall(new IntVec3(gr.minX, 0, zz)); p.Wall(new IntVec3(gr.maxX, 0, zz)); }
                            PutBig(p, F("TownWell"), new IntVec3(gx, 0, gz));
                            foreach (int sx in new[] { x + 3, x + 7, x + 19, x + 23 })
                                foreach (int sz in new[] { gz - 4, gz + 4 })
                                    if (Chance(0.85f)) PutBig(p, F("MarketStall"), new IntVec3(sx, 0, sz));
                            Put(p, F("IronLamppost"), gx - 3, frontSouth ? z0 + 1 : z1 - 1);
                            chapelLeft = 3;
                            continue;
                        }
                        foreach (IntVec3 c in gr) { p.Clear(c); p.Floor(c, lawn); }
                        foreach (IntVec3 c in gr.EdgeCells)                                   // the railings front and back, a gate in each
                        {
                            if (c.x == gr.minX || c.x == gr.maxX) { p.Wall(c); continue; }     // the side walls are the next houses' own
                            if (Mathf.Abs(c.x - gx) > 1 && ((c.x + c.z) & 1) == 0) Post(p, c);
                        }
                        for (int xx = gr.minX + 2; xx < gr.maxX - 1; xx++) for (int dz = -1; dz <= 1; dz++) p.Floor(new IntVec3(xx, 0, gz + dz), p.hi);
                        for (int zz = gr.minZ; zz <= gr.maxZ; zz++) for (int dx = -1; dx <= 1; dx++) p.Floor(new IntVec3(gx + dx, 0, zz), p.hi);
                        Put(p, F("Sundial"), gx, gz);
                        foreach (int bx in new[] { gx - 9, gx - 5, gx + 5, gx + 9 }) { Most(p, F("Bench"), bx, gz + 2, 0.8f); Most(p, F("Bench"), bx, gz - 2, 0.8f); }
                        foreach (int ux in new[] { gx - 3, gx + 3 }) foreach (int uz in new[] { gz - 3, gz + 3 }) Most(p, F("FlowerUrn"), ux, uz, 0.85f);
                        int front = frontSouth ? z0 + 2 : z1 - 2;
                        Put(p, F("DrinkingFountain"), gx + 3, front);
                        Put(p, F("IronLamppost"), gx - 3, front);
                        chapelLeft = 3;
                        continue;
                    }
                }
                int xa = x, za = z0, d1 = z1 - z0;
                Func<int, int> Z = delegate(int d) { return frontSouth ? za + d : za + d1 - d; };
                bool flip = (n & 1) == 1;
                Func<int, int> X = delegate(int o) { return flip ? xa + 7 - o : xa + o; };
                if (n % 9 == 4)
                {
                    // a ginnel: a passage between two houses from the street through to the back lane
                    foreach (IntVec3 c in plot) { p.Clear(c); p.Floor(c, p.hi); }
                    for (int d = 0; d <= d1; d++) { p.Wall(new IntVec3(x, 0, Z(d))); p.Wall(new IntVec3(x + 7, 0, Z(d))); }
                    continue;
                }
                bool shut = Rand.Chance(0.08f);                     // (round 155) shut up: built like the rest, opened below
                int backZ = Z(d1);
                if (Mathf.Min(backZ, p.H - 1 - backZ) < 18) shut = false;     // (round 243) its yard gate could open on the rim or a spur of it (they run up to 16 in), and the boarded front door is its only other way out
                foreach (IntVec3 c in plot) { p.Clear(c); p.Floor(c, p.hi); }
                foreach (IntVec3 c in plot.EdgeCells) p.Wall(c);
                for (int o = 1; o <= 6; o++) { p.Wall(new IntVec3(X(o), 0, Z(6))); p.Wall(new IntVec3(X(o), 0, Z(10))); }
                for (int o = 1; o <= 6; o++) for (int d = 11; d < d1; d++) p.Floor(new IntVec3(X(o), 0, Z(d)), p.lo);
                // the doors: the front door, through to the kitchen, out to the yard, the yard gate
                foreach (IntVec3 c in new[] { new IntVec3(X(2), 0, Z(0)), new IntVec3(X(5), 0, Z(6)), new IntVec3(X(5), 0, Z(10)), new IntVec3(X(2), 0, Z(d1)) })
                { p.Clear(c); p.Floor(c, p.hi); p.doors.Add(c); }
                if (shut)
                {
                    // (round 155) the house shut up: the front door boarded over with a bill pasted on it, but the yard gate
                    // and the back door are off the latch; inside, everything under dust sheets, the grate and the range cold
                    // and gone, the yard's ash bin still by the gate
                    IntVec3 fd = new IntVec3(X(2), 0, Z(0));
                    p.doors.Remove(fd);
                    Put(p, F("BoardedDoor"), fd.x, fd.z);
                    Most(p, F("DustSheets"), X(3), Z(3), 0.9f);
                    Most(p, F("DustSheets"), X(1), Z(4), 0.6f);
                    Most(p, F("DustSheets"), X(2), Z(8), 0.8f);
                    Most(p, F("AshBin"), X(4), Z(d1 - 1), 0.6f);
                    continue;
                }
                // the parlour, the kitchen, the yard; (round 109) now and then the front room is the corner shop or the pub,
                // its counter across the room with a way past it to the back
                int trade = n % 17 == 11 && Rand.Chance(0.7f) ? 2 : n % 9 == 8 && Rand.Chance(0.6f) ? 1 : 0;
                if (tHighStreet) trade = n % 7 == 3 ? 2 : 1;
                if (tTheatre && n % 5 == 2) trade = 2;                                                        // (round 138) the pubs of theatre-land
                if (trade == 0 && tSeaside && n % 4 != 2)
                {
                    // (round 137) a boarding house: the card in the window, the front room the guests' dining room
                    Put(p, F("ParlourGrate"), X(1), Z(3));
                    Most(p, F("VacancyCard"), X(4), Z(1), 0.85f);
                    Most(p, F("KitchenTable"), X(3), Z(3), 0.8f);
                    Most(p, F("BentwoodChair"), X(2), Z(2), 0.7f); Most(p, F("BentwoodChair"), X(4), Z(4), 0.7f);
                }
                else if (trade == 0 && tOffices && n % 3 != 0)
                {
                    // (round 140) an office: the gilt window, the clerks' desks, the grate kept for the winter
                    Put(p, F("ParlourGrate"), X(1), Z(3));
                    Most(p, F("GiltWindow"), X(4), Z(1), 0.85f);
                    Most(p, F("LedgerDesk"), X(3), Z(3), 0.85f);
                    Most(p, F("LedgerDesk"), X(4), Z(4), 0.6f);
                }
                else if (trade == 0)
                {
                    Put(p, F("ParlourGrate"), X(1), Z(3));
                    Most(p, F("Aspidistra"), X(4), Z(1), 0.8f);
                    Most(p, F("BentwoodChair"), X(3), Z(4), 0.5f);
                }
                else
                {
                    for (int o = 1; o <= 3; o++) Put(p, F(trade == 1 ? "ShopCounter" : "PubBar"), X(o), Z(4));
                    if (trade == 2)
                    {
                        Most(p, F("BentwoodChair"), X(4), Z(2), 0.8f); Most(p, F("BentwoodChair"), X(6), Z(3), 0.8f);
                        Most(p, F("Dartboard"), X(6), Z(1), 0.8f);                                            // (round 131) the darts
                    }
                    else
                    {
                        // which shop: the grocer's (round 128), or on a high street (round 135) the baker's, the
                        // ironmonger's, the chemist's, the newsagent's; the shelves behind the counter, something in the window
                        int kind = tHighStreet ? (n + z0) % 5 : 0;
                        string shelf = kind == 1 ? "BreadShelf" : kind == 2 ? "IronStock" : "PantryShelf";
                        string window = kind == 1 ? "CakeStand" : kind == 2 ? "CartWheels" : kind == 3 ? "CarboyGreen" : kind == 4 ? "NewsStand" : "Aspidistra";
                        Most(p, F(window), X(6), Z(1), kind == 0 ? 0.6f : 0.85f);
                        for (int o = 1; o <= 3; o++) Most(p, F(shelf), X(o), Z(5), 0.85f);
                    }
                }
                Put(p, F("KitchenRange"), X(1), Z(8));
                Put(p, F("KitchenTable"), X(3), Z(8));
                Most(p, F("Mangle"), X(1), Z(12), 0.45f);
                Most(p, F("WaterButt"), X(6), Z(d1 - 1), 0.5f);
                if (Rand.Chance(0.3f)) for (int o = 3; o <= 5; o++) Put(p, F("WashingLine"), X(o), Z(12));
                // (round 112) the privy at the end of the yard, the ash bin by the gate
                Most(p, F("YardPrivy"), X(6), Z(12), 0.7f);        // (not by the kitchen door: ClearDoors would take it)
                Most(p, F("AshBin"), X(4), Z(d1 - 1), 0.6f);
            }
        }

        // (round 71) A place that stands in its town, not in bare silt: keep is the place itself, its buildings and its own
        // forecourt or square. Every kept piece gets a lane round it (no terrace may back onto a door); the main street runs
        // the width of the map along the front, with the town beyond it; a back lane along the back, the town beyond that;
        // and the blocks either side of the place filled with terraces and their lanes, fronting the main street.
        static void T_Around(PitPlan p, List<CellRect> keep) { T_Around(p, keep, null); }

        // lanes (round 86) are its roads out to the edge: kept clear, with a lane of their own each side, but not part of
        // the place's own bounds
        static void T_Around(PitPlan p, List<CellRect> keep, List<CellRect> lanes)
        {
            if (keep == null || keep.Count == 0) { tVillas = false; tWarehouses = false; tHighStreet = false; tSeaside = false; tTheatre = false; tOffices = false; return; }
            int x0 = 6, x1 = p.W - 7, zLo = 5, zHi = p.H - 6;
            CellRect occ = keep[0];
            List<CellRect> pad = new List<CellRect>();
            foreach (CellRect r in keep)
            {
                occ = CellRect.FromLimits(Mathf.Min(occ.minX, r.minX), Mathf.Min(occ.minZ, r.minZ), Mathf.Max(occ.maxX, r.maxX), Mathf.Max(occ.maxZ, r.maxZ));
                CellRect e = r.ExpandedBy(3);
                pad.Add(e);
                foreach (IntVec3 c in e) if (c.InBounds(p.map) && !p.Middle(c) && !T_Kept(keep, c) && c.GetEdifice(p.map) == null) p.Floor(c, p.hi);
            }
            if (lanes != null) foreach (CellRect r in lanes) pad.Add(r.ExpandedBy(1));
            int sN = occ.minZ - 4, sS = sN - 8;
            if (sS - 1 - zLo >= 15) { T_Street(p, x0, x1, sS, sN, pad); T_Town(p, x0, x1, sS - 1, zLo, -1, pad); }
            else if (sN >= zLo) T_Ground(p, Span(x0, zLo, x1, sN), p.hi, pad);
            if (zHi - (occ.maxZ + 4) >= 18) { T_Ground(p, Span(x0, occ.maxZ + 4, x1, occ.maxZ + 6), p.hi, pad); T_Town(p, x0, x1, occ.maxZ + 7, zHi, 1, pad); }
            T_Town(p, x0, x1, Mathf.Max(zLo, sN + 1), Mathf.Min(zHi, occ.maxZ + 3), 1, pad);
            tVillas = false; tWarehouses = false; tHighStreet = false; tSeaside = false; tTheatre = false; tOffices = false;
        }

        // (round 84) A place that stands in the country, not in bare silt: keep is the place itself, its yards and lanes.
        // Every kept piece gets a strip of open ground round it; beyond that the land is cut into hedged fields (the
        // dairy's R3_Farmland: meadows with their ricks, ploughland, standing corn with its scarecrow, the lanes between
        // the hedges, every field with its gate), in four bands round the place.
        // lanes are its paths and tracks out to the edge: kept clear of fields, but not part of the place's own bounds.
        static void V_Around(PitPlan p, List<CellRect> keep, List<CellRect> lanes)
        {
            if (keep == null || keep.Count == 0) return;
            bool[] m = R3_Mask(p);
            CellRect occ = keep[0];
            foreach (CellRect r in keep)
            {
                occ = CellRect.FromLimits(Mathf.Min(occ.minX, r.minX), Mathf.Min(occ.minZ, r.minZ), Mathf.Max(occ.maxX, r.maxX), Mathf.Max(occ.maxZ, r.maxZ));
                foreach (IntVec3 c in r.ExpandedBy(4)) if (c.InBounds(p.map)) m[c.z * p.W + c.x] = true;
            }
            if (lanes != null) foreach (CellRect r in lanes) foreach (IntVec3 c in r.ExpandedBy(2)) if (c.InBounds(p.map)) m[c.z * p.W + c.x] = true;
            int x0 = 6, x1 = p.W - 7, z0 = 6, z1 = p.H - 7;
            int s = occ.minZ - 5, n = occ.maxZ + 5, w = occ.minX - 5, e = occ.maxX + 5;
            if (s - z0 >= 18) R3_Farmland(p, m, Span(x0, z0, x1, s), 18, 34);
            if (z1 - n >= 18) R3_Farmland(p, m, Span(x0, n, x1, z1), 18, 34);
            int sz = Mathf.Max(z0, s + 1), nz = Mathf.Min(z1, n - 1);
            if (nz - sz >= 18)
            {
                if (w - x0 >= 18) R3_Farmland(p, m, Span(x0, sz, w, nz), 18, 34);
                if (x1 - e >= 18) R3_Farmland(p, m, Span(e, sz, x1, nz), 18, 34);
            }
        }

        // Streets of terraces outward from a main street's edge at zFrom, north (dir 1) or south (dir -1), as far as zTo:
        // the terrace fronting the main street, the back lane, the terrace backing onto it, the next street, and again.
        // Anything in keep is left alone. Returns how far it got.
        static int T_Town(PitPlan p, int x0, int x1, int zFrom, int zTo, int dir, List<CellRect> keep)
        {
            int z = zFrom;
            Func<int, int, CellRect> Band = delegate(int a, int depth) { return dir > 0 ? Span(x0, a, x1, a + depth - 1) : Span(x0, a - depth + 1, x1, a); };
            Func<int, bool> Room = delegate(int depth) { return dir > 0 ? z + depth - 1 <= zTo : z - depth + 1 >= zTo; };
            while (true)
            {
                if (!Room(15)) break;
                CellRect t1 = Band(z, 15); T_Terrace(p, x0, x1, t1.minZ, t1.maxZ, dir > 0, keep); z += dir * 15;
                if (!Room(3 + 15)) break;
                CellRect lane = Band(z, 3);
                T_Ground(p, lane, p.hi, keep); z += dir * 3;                                             // the back lane
                // (round 124) the rag-and-bone man's cart, left at the side of the lane now and then
                for (int lx = x0 + Rand.Range(8, 30); lx < x1 - 4; lx += Rand.Range(26, 44))
                {
                    IntVec3 at = new IntVec3(lx, 0, Rand.Bool ? lane.minZ : lane.maxZ);
                    if (!T_Kept(keep, at) && Rand.Chance(0.45f)) Put(p, F("RagCart"), at.x, at.z);
                }
                CellRect t2 = Band(z, 15); T_Terrace(p, x0, x1, t2.minZ, t2.maxZ, dir < 0, keep); z += dir * 15;
                if (!Room(9)) break;
                CellRect s = Band(z, 9); T_Street(p, x0, x1, s.minZ, s.maxZ, keep); z += dir * 9;
            }
            return z;
        }
    }
}
