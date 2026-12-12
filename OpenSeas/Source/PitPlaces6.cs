using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 5 of the perfect cesspit: the drowned grand hotel, which was a grid of a hundred identical rooms.
// Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED GRAND HOTEL. "Red and gold lobby carpet worn to the threads, marble pillars, potted palms gone soft
        // and swaying, a revolving door that still turns by itself, and mahogany front desks, each with a brass bell and a
        // board of room keys on hooks behind it. Corridors go off into the dark, lined with numbered doors, and every one
        // of them is locked, and behind some of them, somebody is moving about." (The rooms themselves are not on the
        // layer: PitHotel shows them through the keyholes.)
        //  - the street in front: the pavement with its lamps, the road, the cab rank; the canopy out over the pavement on
        //    its posts, the revolving door between two side doors;
        //  - the lobby round the hole: two rows of marble pillars, palms between them, armchairs in groups, luggage
        //    trolleys by the door; the front desks along the back with the lifts either side; the grand staircase going
        //    up the west wall to a floor that is not there;
        //  - west, the palm court and restaurant: round tables laid for two, the grand piano among palms; the kitchens
        //    behind; east, the bar and the lounge of wing chairs;
        //  - behind, the corridors: long carpeted passages off a spine, numbered doors all down both sides, all locked,
        //    a do-not-disturb card on some, breakfast trays outside others; a linen room and the service stairs at the ends.
        static void HotelLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.04f);
            int mx = p.mid.x, mz = p.mid.z;
            CellRect site = p.Inset(7);
            TerrainDef carpet = p.main, marble = p.hi, pave = p.hi, road = p.lo;
            ThingDef desk = F(PitHotel.DeskDef), palm = F("PottedPalm"), arm = F("Armchair"), lamp = F("IronLamppost");
            int halfW = Mathf.Min(92, (site.Width - 30) / 2);                         // alleys down the sides
            int front = Mathf.Max(site.minZ + 22, mz - 40);                     // the front wall
            int back = site.maxZ - 10;                                          // a service alley round the back
            CellRect hotel = Span(mx - halfW, front, mx + halfW, back);

            // the street: the pavement, the road, the far pavement; and across it the square, railed, with its limes
            int roadTop = front - 9, roadBot = Mathf.Max(site.minZ + 2, front - 21);
            Fill(p, Span(site.minX, roadBot - 3, site.maxX, front - 1), pave);
            Fill(p, Span(site.minX, roadBot, site.maxX, roadTop), road);
            for (int x = site.minX + 4; x < site.maxX - 2; x += 12) { Put(p, lamp, x, front - 7); Put(p, lamp, x + 6, roadBot - 2); }
            CellRect square = Span(site.minX + 6, site.minZ + 3, site.maxX - 6, roadBot - 5);
            if (square.Height > 12)
            {
                TerrainDef lawn = C_Terrain("OS_PitParkLawn", p.lo);
                Fill(p, square, lawn);
                foreach (IntVec3 c in square.EdgeCells)
                    if (((c.x + c.z) & 1) == 0 && !(c.z == square.maxZ && Mathf.Abs(c.x - mx) <= 2) && !(c.x == square.minX || c.x == square.maxX) || (c.x == square.minX || c.x == square.maxX) && Mathf.Abs(c.z - square.CenterCell.z) > 2 && ((c.x + c.z) & 1) == 0) Post(p, c);
                Strip(p, new Vector3(mx + 0.5f, 0f, square.minZ), new Vector3(mx + 0.5f, 0f, square.maxZ), 3f, pave);
                Strip(p, new Vector3(square.minX, 0f, square.CenterCell.z + 0.5f), new Vector3(square.maxX, 0f, square.CenterCell.z + 0.5f), 3f, pave);
                p.Disc(new Vector3(mx + 0.5f, 0f, square.CenterCell.z + 0.5f), 4.5f, delegate(IntVec3 c) { p.Floor(c, pave); });
                Put(p, F("Statue"), mx, square.CenterCell.z);
                // (round 63) urns round the statue, lamps down the walks, a drinking fountain, the news-stand at the gate
                int sqz = square.CenterCell.z;
                foreach (int dx in new[] { -5, 5 }) foreach (int dz in new[] { -5, 5 }) Put(p, F("FlowerUrn"), mx + dx, sqz + dz);
                for (int x = square.minX + 6; x <= square.maxX - 6; x += 12) if (Mathf.Abs(x - mx) > 7) Put(p, F("IronLamppost"), x, sqz + (((x - square.minX) / 12) % 2 == 0 ? 2 : -2));
                for (int z = square.minZ + 5; z <= square.maxZ - 5; z += 10) if (Mathf.Abs(z - sqz) > 7) Put(p, F("IronLamppost"), mx + 2, z);
                Put(p, F("DrinkingFountain"), mx - 3, sqz + 7);
                Put(p, F("NewsStand"), mx + 5, square.maxZ + 2);
                for (int x = square.minX + 4; x <= square.maxX - 4; x += 9) { Put(p, F("LimeTree"), x, square.minZ + 3); Put(p, F("LimeTree"), x, square.maxZ - 3); }
                for (int x = square.minX + 8; x <= square.maxX - 8; x += 18) if (Mathf.Abs(x - mx) > 6) { Put(p, F("Bench"), x, square.CenterCell.z + 2); Put(p, F("Bench"), x + 3, square.CenterCell.z - 2); }
            }
            ThingDef car = F("Taxicab");                                         // the cab rank
            for (int x = mx + 14; x + 4 < mx + 60; x += 6) if (Chance(0.75f)) PutBig(p, car, new IntVec3(x, 0, front - 12));
            // the canopy over the pavement, the revolving door, the side doors
            for (int z = front - 8; z < front; z += 3) { Post(p, new IntVec3(mx - 5, 0, z)); Post(p, new IntVec3(mx + 5, 0, z)); }
            Fill(p, Span(mx - 4, front - 8, mx + 4, front - 1), F("HotelStair") != null ? marble : marble);

            // the outer walls, and the lobby
            Walls(p, hotel, carpet);
            CellRect lobby = Span(mx - 30, front, mx + 30, Mathf.Min(mz + 22, back - 30));
            Walls(p, lobby, carpet);
            for (int x = mx - 1; x <= mx; x++) p.Clear(new IntVec3(x, 0, front));
            PutBig(p, F("RevolvingDoor"), new IntVec3(mx, 0, front));
            Gap(p, new IntVec3(mx - 4, 0, front), true, 1); Gap(p, new IntVec3(mx + 4, 0, front), true, 1);
            foreach (int px in new[] { mx - 20, mx - 10, mx + 10, mx + 20 })
                for (int z = front + 6; z <= lobby.maxZ - 8; z += 9)
                {
                    if (new IntVec3(px, 0, z).InHorDistOf(p.mid, 10f)) continue;
                    p.Wall(new IntVec3(px, 0, z));                                       // a marble pillar
                    Put(p, palm, px + (px < mx ? -2 : 2), z + 4);
                }
            for (int x = mx - 24; x <= mx + 24; x++) for (int z = front + 1; z <= front + 3; z++) p.Floor(new IntVec3(x, 0, z), marble);   // the marble by the door
            foreach (int dx in new[] { -14, 0, 14 }) Put(p, desk, mx + dx, lobby.maxZ - 3);
            Put(p, F("LiftGate"), mx - 24, lobby.maxZ - 1); Put(p, F("LiftGate"), mx + 24, lobby.maxZ - 1);
            Put(p, F("LiftGate"), mx - 21, lobby.maxZ - 1); Put(p, F("LiftGate"), mx + 21, lobby.maxZ - 1);
            for (int z = front + 8; z <= lobby.maxZ - 6; z++) for (int k = 1; k <= 3; k++) Put(p, F("HotelStair"), lobby.minX + k, z);
            for (int k = 0; k < 3; k++) { Put(p, F("LuggageTrolley"), mx - 8 - k * 3, front + 5); }
            foreach (IntVec3 g in new[] { new IntVec3(mx - 15, 0, mz - 2), new IntVec3(mx + 15, 0, mz - 2), new IntVec3(mx - 15, 0, mz + 10), new IntVec3(mx + 15, 0, mz + 10) })
            { Put(p, arm, g.x - 1, g.z); Put(p, arm, g.x + 1, g.z); Put(p, arm, g.x, g.z + 2); }

            // west: the palm court and restaurant, the kitchens behind; east: the bar, the lounge
            int top = lobby.maxZ;
            CellRect court = Span(hotel.minX, front, lobby.minX, top);
            Walls(p, court, carpet);
            Gap(p, new IntVec3(lobby.minX, 0, mz - 8), false, 3);
            if (court.Width > 24)
            {
                int split = court.minX + court.Width / 3;
                VWall(p, split, front, top); Gap(p, new IntVec3(split, 0, front + 10), false, 2);
                CellRect kit = Span(court.minX, front, split, top), din = Span(split, front, court.maxX, top);
                for (int x = din.minX + 4; x <= din.maxX - 3; x += 5)
                    for (int z = din.minZ + 4; z <= din.maxZ - 4; z += 5) { if (Chance(0.92f)) Put(p, F("DiningTable"), x, z); }
                PutBig(p, F("GrandPiano"), new IntVec3(din.maxX - 4, 0, din.maxZ - 4));
                Put(p, palm, din.maxX - 7, din.maxZ - 1); Put(p, palm, din.maxX - 1, din.maxZ - 7); Put(p, palm, din.minX + 1, din.maxZ - 1);
                for (int z = kit.minZ + 3; z <= kit.maxZ - 3; z += 3) { Put(p, F("PrepTable"), kit.CenterCell.x, z); Put(p, F("PrepTable"), kit.CenterCell.x + 1, z); }
                for (int z = kit.minZ + 3; z <= kit.maxZ - 3; z += 6) Put(p, F("Stove"), kit.minX + 2, z);
                for (int z = kit.minZ + 4; z <= kit.maxZ - 3; z += 5) Put(p, F("Sink"), kit.maxX - 1, z);
            }
            CellRect east = Span(lobby.maxX, front, hotel.maxX, top);
            Walls(p, east, carpet);
            Gap(p, new IntVec3(lobby.maxX, 0, mz - 8), false, 3);
            if (east.Width > 20)
            {
                int split = (front + top) / 2;
                HWall(p, east.minX, east.maxX, split); Gap(p, new IntVec3(east.CenterCell.x, 0, split), true, 3);
                for (int x = east.minX + 3; x <= east.maxX - 3; x++) Put(p, F("BarCounter"), x, split - 4);
                for (int x = east.minX + 4; x <= east.maxX - 4; x += 3) Put(p, F("Bench"), x, split - 6);
                // (round 63) the bar's floor: card tables, an armchair either side, a palm here and there
                for (int x = east.minX + 5; x <= east.maxX - 5; x += 8)
                    for (int z = front + 4; z <= split - 11; z += 6)
                    {
                        if (!Chance(0.85f)) continue;
                        Put(p, F("CardTable"), x, z); Put(p, arm, x - 1, z); Put(p, arm, x + 1, z);
                        if (Chance(0.25f)) Put(p, palm, x + 4, z + 2);
                    }
                for (int x = east.minX + 5; x <= east.maxX - 5; x += 7)
                    for (int z = split + 4; z <= top - 4; z += 6) { Put(p, arm, x, z); Put(p, arm, x + 2, z); Most(p, palm, x + 1, z + 2, 0.4f); }
            }

            // the corridors: a spine up from the lobby, passages across it, numbered doors down both sides of each
            ThingDef door = F("LockedDoor"), dnd = F("LockedDoorDND"), tray = F("BreakfastTray");
            CellRect rooms = Span(hotel.minX + 1, top + 1, hotel.maxX - 1, back - 1);
            if (rooms.Height > 16)
            {
                foreach (IntVec3 c in rooms) p.Wall(c);                                                  // the rooms, behind their doors
                Gap(p, new IntVec3(mx, 0, top), true, 3);
                var passages = new List<int>();
                for (int z = top + 9; z <= back - 7; z += 16) passages.Add(z);
                // (round 201) the top floor's corridor: where the rooms above the last passage ran on more than a room deep
                // either side, they were one dead block; another passage under the back wall gives them their doors
                if (passages.Count > 0 && back - 7 - passages[passages.Count - 1] >= 10) passages.Add(back - 7);
                foreach (int sx in new[] { mx, hotel.minX + 6, hotel.maxX - 6 })
                    for (int z = top + 1; z <= (passages.Count > 0 ? passages[passages.Count - 1] + 1 : back - 2); z++) for (int k = -1; k <= 1; k++) { p.Clear(new IntVec3(sx + k, 0, z)); p.Floor(new IntVec3(sx + k, 0, z), carpet); }
                foreach (int z in passages)
                    for (int x = hotel.minX + 5; x <= hotel.maxX - 5; x++) for (int k = -1; k <= 1; k++) { p.Clear(new IntVec3(x, 0, z + k)); p.Floor(new IntVec3(x, 0, z + k), carpet); }
                // the doors: in the wall either side of every passage and spine, every four cells, numbered, locked
                int n = 0;
                foreach (int z in passages)
                    for (int x = hotel.minX + 7; x <= hotel.maxX - 7; x += 4)
                    {
                        if (Mathf.Abs(x - mx) <= 3 || Mathf.Abs(x - hotel.minX - 6) <= 3 || Mathf.Abs(x - hotel.maxX + 6) <= 3) continue;
                        foreach (int side in new[] { -2, 2 })
                        {
                            IntVec3 c = new IntVec3(x, 0, z + side);
                            if (!c.InBounds(p.map) || c.z >= back || c.z <= top) continue;
                            p.Clear(c);
                            n++;
                            if (n % 7 == 3)
                            {
                                // (round 157) a room left open: three wide, five deep behind its doorway, the bed along one
                                // wall, the wardrobe at the far end; only if the whole room lies inside the block of rooms
                                int dz = side < 0 ? -1 : 1;
                                bool fits = true;
                                for (int k = 1; k <= 5 && fits; k++) { int rz = z + side + dz * k; if (rz >= back - 1 || rz <= top + 1) fits = false; }
                                if (fits)
                                {
                                    p.Floor(c, carpet);
                                    for (int k = 1; k <= 5; k++) for (int o = -1; o <= 1; o++) { IntVec3 q = new IntVec3(x + o, 0, z + side + dz * k); p.Clear(q); p.Floor(q, carpet); }
                                    int far = z + side + dz * 5, near = z + side + dz * 4;
                                    PutBig(p, F("IronBedstead"), new IntVec3(x - 1, 0, Mathf.Min(far, near)));
                                    Put(p, F("Wardrobe"), x + 1, far);
                                    continue;
                                }
                            }
                            GenSpawn.Spawn(n % 7 == 0 ? dnd : door, c, p.map);
                            if (n % 9 == 4) Put(p, tray, x, z + (side < 0 ? -1 : 1));
                        }
                    }
                // (round 201) the rooms down the outer side of the two side corridors get their numbered doors too
                if (passages.Count > 0)
                    foreach (int sx in new[] { hotel.minX + 6, hotel.maxX - 6 })
                    {
                        int ox = sx < mx ? sx - 2 : sx + 2;
                        for (int z = top + 4; z <= passages[passages.Count - 1] - 3; z += 4)
                        {
                            bool byPassage = false;
                            foreach (int pz in passages) if (Mathf.Abs(z - pz) <= 2) byPassage = true;
                            IntVec3 c = new IntVec3(ox, 0, z);
                            if (byPassage || !c.InBounds(p.map)) continue;
                            p.Clear(c);
                            n++;
                            GenSpawn.Spawn(n % 7 == 0 ? dnd : door, c, p.map);
                        }
                    }
                // a linen room at the end of the middle passage either side, with the service stairs
                if (passages.Count > 0)
                {
                    int lz = passages[passages.Count / 2];
                    foreach (int ex in new[] { hotel.minX + 2, hotel.maxX - 4 })
                    {
                        CellRect linen = Span(ex, lz - 1, ex + 2, lz + 1);
                        foreach (IntVec3 c in linen) { p.Clear(c); p.Floor(c, marble); }
                        Put(p, F("Wardrobe"), ex + (ex < mx ? 0 : 2), lz + 1);
                    }
                }
            }
            // (round 98) the hotel stands in its town: down the alleys either side, the backs of the houses of the next
            // streets; the street, the square and the hotel itself kept
            tVillas = true;                                                                        // (round 133) the grand hotel stands among villas
            T_Around(p, new List<CellRect> { hotel, Span(site.minX, site.minZ, site.maxX, front - 1) });
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }
    }
}
