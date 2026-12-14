using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 14 of the perfect cesspit: the drowned bathhouse, which was one walled hall of identical pools with a
// row of locker cubicles. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED BATHHOUSE. "A bathhouse bigger than a town, tiled green and white in a pattern of waves, with round
        // deep pools in rows going off into the dark. By day the water in the pools is hot, and steams ... At night the
        // pools go cold and the pipes knock." One great building round the hole:
        //  - the hole is the great plunge in the middle of the hall, ringed with pillars;
        //  - the floor everywhere tiled in waves, green and white;
        //  - the front: the entrance hall with the paybox, and either side of it the changing rooms, their lockers
        //    (taken apart: what bathers left in them) and benches and the bathhouse's towels (cloth);
        //  - the great hall: the pools (PitBath's HotPool basins, where the matron and the cold-pool knocking are) in rows
        //    going off into the dark, each in its ring of white tile, pillars between them, steam coming up through
        //    gratings in the floor (by night the gratings run cold: PitNightShift SteamVent / ColdVent);
        //  - the west wing: the hot room, marble massage slabs on a dark floor and the steam coming up between them, and
        //    behind it the cooling room with its cane couches and towels;
        //  - the east wing: the slipper baths, a corridor of cubicles each with its own deep enamel bath;
        //  - the back: two steam rooms in the corners, and between them the towel store.
        static void BathLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.03f);
            int mx = p.mid.x, mz = p.mid.z;
            float ks = Mathf.Clamp((Mathf.Min(p.W, p.H) / 2f - 12f) / 100f, 0.6f, 1.15f);
            Func<int, int> G = delegate(int v) { return Mathf.RoundToInt(v * ks); };
            TerrainDef white = p.hi, green = p.main, dark = p.lo;
            ThingDef pool = F(PitBath.Pool), lockers = F("BathLockers"), towels = F("TowelStack"), slipper = F("SlipperBath"),
                slab = F("MassageSlab"), couch = F("RestCouch"), steam = F("SteamVent"), bench = F("CouncilBench"),
                counter = F("Counter");
            if (lockers == null) lockers = F("Locker");

            CellRect b = Span(mx - G(100), mz - G(92), mx + G(100), mz + G(94));
            Walls(p, b, green);
            // tiled in waves: bands of white and green, rippling across the hall
            foreach (IntVec3 c in b.ContractedBy(1))
            {
                if (p.Middle(c)) continue;
                int band = c.z + Mathf.RoundToInt(2.4f * Mathf.Sin(c.x * 0.33f));
                p.Floor(c, ((band % 8) + 8) % 8 < 3 ? white : green);
            }

            // ---- the front: the entrance hall, and the changing rooms either side of it
            int front = b.minZ + G(18);
            HWall(p, b.minX, b.maxX, front);
            Gap(p, new IntVec3(mx, 0, b.minZ), true, 7);
            Gap(p, new IntVec3(mx, 0, front), true, 7);
            int hallW = 8;
            VWall(p, mx - hallW, b.minZ, front); VWall(p, mx + hallW, b.minZ, front);
            // the paybox: a counter either side of the way in, a bench for the queue
            for (int x = mx - hallW + 2; x <= mx - 4; x++) Put(p, counter, x, b.minZ + 4);
            for (int x = mx + 4; x <= mx + hallW - 2; x++) Put(p, counter, x, b.minZ + 4);
            Put(p, bench, mx - hallW + 1, front - 3); Put(p, bench, mx + hallW - 1, front - 3);
            for (int s = -1; s <= 1; s += 2)
            {
                // a changing room: in from the hall, out into the pools
                int xIn = mx + s * hallW, xOut = s < 0 ? b.minX : b.maxX;
                CellRect room = Span(xIn - s, b.minZ + 1, xOut + s, front - 1);
                Fill(p, room, white);
                Gap(p, new IntVec3(xIn, 0, (b.minZ + front) / 2), false, 3);
                for (int g = room.minX + 10; g < room.maxX - 6; g += 22) Gap(p, new IntVec3(g, 0, front), true, 3);
                // lockers along the front wall and the back, benches in rows down the middle, towels by the doors
                for (int x = room.minX + 1; x <= room.maxX - 1; x++)
                {
                    if (x % 7 == 3) continue;
                    Most(p, lockers, x, room.minZ, 0.9f);
                    if (x % 2 == 0) Most(p, lockers, x, room.maxZ, 0.75f);
                }
                for (int z = room.minZ + 4; z <= room.maxZ - 4; z += 5)
                    for (int x = room.minX + 3; x <= room.maxX - 3; x++)
                        if (x % 7 == 0 || x % 7 == 1) Most(p, bench, x, z, 0.8f);
                for (int x = room.minX + 2; x <= room.maxX - 2; x += 7) Most(p, towels, x, room.maxZ - 1, 0.7f);
            }

            // ---- the wings and the back
            int back = b.maxZ - G(24);
            int west = b.minX + G(30), east = b.maxX - G(30);
            VWall(p, west, front, back); VWall(p, east, front, back);
            HWall(p, b.minX, b.maxX, back);

            // the west wing: the hot room (to the front) and the cooling room (behind it)
            int mid = (front + back) / 2;
            HWall(p, b.minX, west, mid);
            Gap(p, new IntVec3(west, 0, (front + mid) / 2), false, 3);
            Gap(p, new IntVec3(west, 0, (mid + back) / 2), false, 3);
            Gap(p, new IntVec3((b.minX + west) / 2, 0, mid), true, 3);
            CellRect hot = Span(b.minX + 1, front + 1, west - 1, mid - 1);
            Fill(p, hot, dark);
            for (int z = hot.minZ + 3; z <= hot.maxZ - 3; z += 4)
                for (int x = hot.minX + 3; x <= hot.maxX - 3; x += 4)
                {
                    if (Chance(0.85f)) Put(p, slab, x, z);
                    if (Chance(0.3f)) Put(p, steam, x + 2, z + 2);
                }
            for (int x = hot.minX + 1; x <= hot.maxX - 1; x += 3) Most(p, bench, x, hot.maxZ, 0.6f);
            CellRect cool = Span(b.minX + 1, mid + 1, west - 1, back - 1);
            Fill(p, cool, white);
            for (int z = cool.minZ + 3; z <= cool.maxZ - 2; z += 3)
                for (int x = cool.minX + 2; x <= cool.maxX - 2; x += 3)
                    Most(p, couch, x, z, 0.75f);
            for (int z = cool.minZ + 1; z <= cool.maxZ - 1; z += 5) Most(p, towels, cool.minX, z, 0.7f);

            // the east wing: the slipper baths, a corridor of cubicles
            CellRect wing = Span(east + 1, front + 1, b.maxX - 1, back - 1);
            Fill(p, wing, white);
            int cor = (wing.minX + wing.maxX) / 2;
            for (int z = wing.minZ; z <= wing.maxZ; z++) { p.Floor(new IntVec3(cor - 1, 0, z), green); p.Floor(new IntVec3(cor, 0, z), green); p.Floor(new IntVec3(cor + 1, 0, z), green); }
            for (int g = front + 8; g < back - 4; g += 16) Gap(p, new IntVec3(east, 0, g), false, 3);
            for (int s = -1; s <= 1; s += 2)
            {
                int inner = cor + s * 2, outer = s < 0 ? wing.minX : wing.maxX;
                for (int z0 = wing.minZ; z0 + 4 <= wing.maxZ; z0 += 4)
                {
                    // a cubicle: walls each side, the bath at the back, the way in from the corridor
                    HWall(p, inner, outer, z0);
                    VWall(p, inner, z0, z0 + 4);
                    Gap(p, new IntVec3(inner, 0, z0 + 2), false, 1);
                    if (Chance(0.9f)) Put(p, slipper, outer, z0 + 2);
                    if (Chance(0.3f)) Put(p, towels, outer, z0 + 1);
                }
            }

            // the back: a steam room in each corner, the towel store between them
            Gap(p, new IntVec3(mx, 0, back), true, 5);
            for (int s = 0; s < 2; s++)
            {
                CellRect sr = s == 0 ? Span(b.minX + 1, back + 1, b.minX + G(30), b.maxZ - 1) : Span(b.maxX - G(30), back + 1, b.maxX - 1, b.maxZ - 1);
                int wx = s == 0 ? sr.maxX + 1 : sr.minX - 1;
                VWall(p, wx, back, b.maxZ);
                Fill(p, sr, dark);
                Gap(p, new IntVec3(sr.CenterCell.x, 0, back), true, 3);
                for (int x = sr.minX + 1; x <= sr.maxX - 1; x += 3) { Most(p, bench, x, sr.maxZ, 0.8f); Most(p, bench, x, sr.maxZ - 3, 0.6f); }
                for (int k = 0; k < 6; k++) Put(p, steam, Rand.RangeInclusive(sr.minX + 2, sr.maxX - 2), Rand.RangeInclusive(sr.minZ + 1, sr.maxZ - 5));
            }
            CellRect store = Span(b.minX + G(30) + 2, back + 1, b.maxX - G(30) - 2, b.maxZ - 1);
            for (int z = store.minZ + 3; z <= store.maxZ - 1; z += 3)
                for (int x = store.minX + 2; x <= store.maxX - 2; x += 3)
                    if (Mathf.Abs(x - mx) > 3) Most(p, towels, x, z, 0.25f);

            // ---- the great hall: the plunge round the hole, and the pools in rows going off into the dark
            CellRect hall = Span(west + 1, front + 1, east - 1, back - 1);
            p.Disc(p.MidV, p.keep + 3f, delegate(IntVec3 q) { if (!p.Middle(q)) p.Floor(q, dark); });
            p.Ring(p.MidV, p.keep + 3.5f, 0, 0f, delegate(IntVec3 q) { p.Floor(q, white); });
            for (float a = 0f; a < 360f; a += 30f) Post(p, At(p, a, p.keep + 6f));
            // two walks through the hall, crossing at the plunge: from the changing rooms to the back, and across from the hot
            // room to the slipper baths, each laid in white with a colonnade either side
            for (int z = hall.minZ; z <= hall.maxZ; z++)
                for (int x = mx - 2; x <= mx + 2; x++) { IntVec3 c = new IntVec3(x, 0, z); if (!p.Middle(c)) p.Floor(c, x == mx - 2 || x == mx + 2 ? green : white); }
            for (int x = hall.minX; x <= hall.maxX; x++)
                for (int z = mz - 2; z <= mz + 2; z++) { IntVec3 c = new IntVec3(x, 0, z); if (!p.Middle(c)) p.Floor(c, z == mz - 2 || z == mz + 2 ? green : white); }
            for (int z = hall.minZ + 3; z <= hall.maxZ - 3; z += 6)
            {
                if (Mathf.Abs(z - mz) < p.keep + 7f) continue;
                Post(p, new IntVec3(mx - 4, 0, z)); Post(p, new IntVec3(mx + 4, 0, z));
            }
            for (int x = hall.minX + 3; x <= hall.maxX - 3; x += 6)
            {
                if (Mathf.Abs(x - mx) < p.keep + 7f) continue;
                Post(p, new IntVec3(x, 0, mz - 4)); Post(p, new IntVec3(x, 0, mz + 4));
            }
            for (int z = hall.minZ + 6; z <= hall.maxZ - 4; z += 10)
                for (int x = hall.minX + 6; x <= hall.maxX - 4; x += 10)
                {
                    IntVec3 c = new IntVec3(x, 0, z);
                    if (c.InHorDistOf(p.mid, p.keep + 10f)) continue;
                    if (Mathf.Abs(x - mx) <= 6 || Mathf.Abs(z - mz) <= 6) continue;
                    p.Ring(p.V(c), 2.6f, 0, 0f, delegate(IntVec3 q) { if (!p.Solid(q)) p.Floor(q, white); });
                    PutBig(p, pool, c);
                    if (!new IntVec3(x + 5, 0, z + 5).InHorDistOf(p.mid, p.keep + 7f)) Post(p, new IntVec3(x + 5, 0, z + 5));
                    if (Chance(0.35f)) Put(p, steam, x + 5, z);
                    if (Chance(0.06f)) Put(p, towels, x, z + 3);
                }

            // side doors out of the hot room, the cooling room and the towel store, and the bathhouse's pavement all round it
            // (the cave's edge came in and touched the walls, and cut the ground outside into pockets nobody could reach)
            Gap(p, new IntVec3(b.minX, 0, hot.CenterCell.z), false, 3);
            Gap(p, new IntVec3(b.minX, 0, cool.CenterCell.z), false, 3);
            Gap(p, new IntVec3(mx, 0, b.maxZ), true, 3);
            Gap(p, new IntVec3(cor, 0, back), true, 3);
            ClearDoors(p);
            p.Rim(4f);
            foreach (IntVec3 c in b.ExpandedBy(3))
            {
                if (b.Contains(c) || !p.In(c)) continue;
                p.Clear(c);
                p.Floor(c, white);
            }
            Unshut(p);

            // (round 597) In each changing room, the bathhouse's brass weighing chair, where bathers sat in their towels
            // to be weighed before and after the hot room. Behind the paybox counters, the tray of what was handed in:
            // rings, spectacles, a wristwatch, a set of false teeth. Out in the great hall, by a pool here and there, a
            // shower rose on its column of pipe, where bathers rinsed before the pools. And in the towel store, the crates
            // of carbolic soap, red and wrapped in paper. Never near the middle, never crowding what is up, never
            // closing a way.
            {
                ThingDef scalesD = F("BathScales"), trayD = F("HandedInTray"), showerD = F("ShowerRose"), soapD = F("SoapCrate");
                Func<IntVec3, ThingDef, int, bool> fits597 = delegate(IntVec3 c, ThingDef d, int m)
                {
                    return d != null && c.InBounds(p.map) && !p.Solid(c) && !p.Middle(c) && c.DistanceToEdge(p.map) >= 7 && !c.InHorDistOf(p.mid, p.keep + 4f) && c.GetEdifice(p.map) == null && G_Room(p, d, c, m) && G_Joined(p, c, 40);
                };
                // the weighing chairs, one to a changing room, against the back of the room
                for (int s = -1; s <= 1; s += 2)
                {
                    if (scalesD == null || !Chance(0.85f)) continue;
                    int x0 = s < 0 ? b.minX + 3 : mx + hallW + 3, x1 = s < 0 ? mx - hallW - 3 : b.maxX - 3;
                    for (int t = 0; t < 40; t++)
                    {
                        IntVec3 c = new IntVec3(Rand.RangeInclusive(x0, x1), 0, Rand.RangeInclusive(front - 4, front - 2));
                        if (!fits597(c, scalesD, 0)) continue;
                        Put(p, scalesD, c.x, c.z);
                        if (c.GetEdifice(p.map) != null) break;
                    }
                }
                // the tray of things handed in, behind the counters on the paybox side
                bool tray = Chance(0.9f);
                for (int t = 0; t < 20 && trayD != null && tray; t++)
                {
                    IntVec3 c = new IntVec3(mx + (Rand.Bool ? 1 : -1) * Rand.RangeInclusive(4, hallW - 1), 0, b.minZ + Rand.RangeInclusive(1, 3));
                    if (!fits597(c, trayD, 0)) continue;
                    Put(p, trayD, c.x, c.z);
                    if (c.GetEdifice(p.map) != null) break;
                }
                // the shower roses, beside one pool in fourteen, on the corner away from the pillar
                if (showerD != null)
                    for (int z = hall.minZ + 6; z <= hall.maxZ - 4; z += 10)
                        for (int x = hall.minX + 6; x <= hall.maxX - 4; x += 10)
                        {
                            if (new IntVec3(x, 0, z).InHorDistOf(p.mid, p.keep + 10f)) continue;
                            if (Mathf.Abs(x - mx) <= 6 || Mathf.Abs(z - mz) <= 6) continue;
                            if (!Chance(0.07f)) continue;
                            foreach (IntVec3 o in new[] { new IntVec3(-4, 0, 4), new IntVec3(4, 0, -4), new IntVec3(-4, 0, -4) })
                            {
                                IntVec3 c = new IntVec3(x, 0, z) + o;
                                if (!fits597(c, showerD, 0)) continue;
                                Put(p, showerD, c.x, c.z);
                                if (c.GetEdifice(p.map) != null) break;
                            }
                        }
                // the soap crates, stacked here and there among the towels in the store
                int crates = Rand.RangeInclusive(3, 5);
                for (int t = 0; t < 60 && crates > 0 && soapD != null; t++)
                {
                    IntVec3 c = new IntVec3(Rand.RangeInclusive(store.minX + 2, store.maxX - 2), 0, Rand.RangeInclusive(store.minZ + 2, store.maxZ - 2));
                    if (Mathf.Abs(c.x - mx) <= 4 || !fits597(c, soapD, 0)) continue;
                    Put(p, soapD, c.x, c.z);
                    if (c.GetEdifice(p.map) != null) crates--;
                }
            }
        }
    }
}
