using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, second round (PitPlaces.cs has the first and the helpers): the library, the lost property office, the
// clockworks, the nursery, the fairground and the menagerie, each laid out as its description says. Not tested in the
// game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // a round room: a ring of wall at r round c, doorways (kept clear, p.doors) at the given compass angles
        static void RoundRoom(PitPlan p, Vector3 c, float r, float[] doorAngles, float doorCells)
        {
            float gapDeg = doorCells / Mathf.Max(1f, r) * Mathf.Rad2Deg;
            int n = Mathf.CeilToInt(Mathf.PI * 2f * r * 1.6f);
            HashSet<IntVec3> done = new HashSet<IntVec3>();
            for (int i = 0; i < n; i++)
            {
                float a = i * 360f / n;
                IntVec3 cell = (c + Vector3Utility.FromAngleFlat(a) * r).ToIntVec3();
                if (!cell.InBounds(p.map) || !done.Add(cell)) continue;
                bool gap = false;
                for (int g = 0; g < doorAngles.Length; g++) if (Mathf.Abs(Mathf.DeltaAngle(a, doorAngles[g])) < gapDeg / 2f) gap = true;
                if (gap) { p.Clear(cell); p.doors.Add(cell); }
                else p.Wall(cell);
            }
        }
        static readonly float[] FourWays = { 0f, 90f, 180f, 270f };
        static IntVec3 At(PitPlan p, float angle, float r) { return (p.MidV + Vector3Utility.FromAngleFlat(angle) * r).ToIntVec3(); }

        // THE DROWNED LIBRARY. "Shelves of books, toppled and standing, in aisles that go further than the light does."
        //  - the entrance hall across the front: the issue desks and the clerks' desks behind them, card catalogues all
        //    along its back wall, benches by the doors;
        //  - the round reading room under the dome, round the hole: its wall lined with shelves inside, a ring of card
        //    catalogues at the middle, reading desks running out from it in spokes, each with its green lamp lit;
        //  - the stacks everywhere else: long shelves of books (PitLibrary's) end to end in rows with narrow aisles
        //    between and a few cross gangways, off into the dark; here and there a shelf toppled with its books fanned
        //    over the floor, or a gap, and the ladders left in the aisles.
        static void LibraryLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, Mathf.Min(p.W - 20, 190), Mathf.Min(p.H - 20, 170));
            Walls(p, b, p.main);
            int cx = b.CenterCell.x, hallTop = b.minZ + 12;
            HWall(p, b.minX, b.maxX, hallTop);
            Gap(p, new IntVec3(cx, 0, b.minZ), true, 5);
            Gap(p, new IntVec3(cx, 0, hallTop), true, 5); Gap(p, new IntVec3(b.minX + 30, 0, hallTop), true, 3); Gap(p, new IntVec3(b.maxX - 30, 0, hallTop), true, 3);
            // (round 59) fire exits out of the stacks, on to a gangway at the back and an aisle each side (on a small map the
            // rim comes up to the walls and the yard outside is cut into pieces the front door alone cannot reach)
            int exitX = b.minX + 1 + 24 * Mathf.Max(1, Mathf.RoundToInt((cx - b.minX - 1) / 24f)), exitZ = hallTop + 4 + 3 * Mathf.RoundToInt((b.CenterCell.z - hallTop - 4) / 3f);
            if (exitX >= b.maxX - 2) exitX -= 24;
            Gap(p, new IntVec3(exitX, 0, b.maxZ), true, 3);
            Gap(p, new IntVec3(b.minX, 0, exitZ), false, 2); Gap(p, new IntVec3(b.maxX, 0, exitZ), false, 2);
            Fill(p, Span(b.minX + 1, b.minZ + 1, b.maxX - 1, hallTop - 1), p.hi);
            ThingDef shelf = F(PitLibrary.Shelf), cat = F("CardCatalogue"), desk = F("ReadingDesk"), fallen = F("FallenBooks"), ladder = F("LibraryLadder");
            for (int x = cx - 16; x <= cx + 16; x++) if (Mathf.Abs(x - cx) > 3) Put(p, F("Counter"), x, hallTop - 5);
            for (int x = cx - 12; x <= cx + 12; x += 6) if (x != cx) Put(p, F("LedgerDesk"), x, hallTop - 3);
            for (int x = b.minX + 2; x <= b.maxX - 2; x++) if (Mathf.Abs(x - cx) > 20) Most(p, cat, x, hallTop - 1, 0.9f);
            for (int x = b.minX + 4; x <= b.maxX - 4; x += 3) if (Mathf.Abs(x - cx) > 6 && Mathf.Abs(x - cx) < 60) Most(p, F("Bench"), x, b.minZ + 2, 0.6f);
            ThingDef trolley = F("BookTrolley");                                                        // (round 59) returns
            Put(p, trolley, cx - 18, hallTop - 5); Put(p, trolley, cx + 18, hallTop - 5); Put(p, trolley, cx - 18, hallTop - 7);
            Put(p, F("SchoolGlobe"), cx - 24, b.minZ + 6); Put(p, F("SchoolGlobe"), cx + 24, b.minZ + 6);
            // the reading room
            float R = 27f;
            p.Disc(p.MidV, R, delegate(IntVec3 c) { p.Clear(c); p.Floor(c, p.main); });
            RoundRoom(p, p.MidV, R, FourWays, 4f);
            p.Ring(p.MidV, R - 1.3f, 0, 0f, delegate(IntVec3 c) { if (Chance(0.9f)) Put(p, shelf, c.x, c.z); });
            for (int k = 0; k < 40; k++)
            {
                float a = k * 9f;
                if (Mathf.Abs(Mathf.DeltaAngle(a, Mathf.Round(a / 90f) * 90f)) < 10f) continue;        // the ways in
                IntVec3 c = At(p, a, 11.5f); Put(p, cat, c.x, c.z);
            }
            for (int k = 0; k < 16; k++)
            {
                float a = k * 22.5f + 11.25f;
                for (float r = 15f; r < R - 3f; r += 2.2f) { IntVec3 c = At(p, a, r); Most(p, desk, c.x, c.z, 0.92f); }
            }
            // the stacks
            for (int z = hallTop + 3; z < b.maxZ - 1; z += 3)
                for (int x = b.minX + 2; x <= b.maxX - 2; x++)
                {
                    if ((x - b.minX) % 24 < 3)                                            // the gangways across
                    {
                        if ((x - b.minX) % 24 == 1 && Chance(0.025f) && !new IntVec3(x, 0, z).InHorDistOf(p.mid, R + 3f)) Put(p, F("BookTrolley"), x, z);
                        continue;
                    }
                    IntVec3 c = new IntVec3(x, 0, z);
                    if (c.InHorDistOf(p.mid, R + 3f)) continue;                          // the gallery round the reading room
                    float roll = Rand.Value;
                    if (roll < 0.04f) Put(p, fallen, x, z + (Chance(0.5f) ? 1 : 0));
                    else if (roll < 0.07f) continue;
                    else Put(p, shelf, x, z);
                    if (Chance(0.008f)) Put(p, ladder, x, z + 1);
                }
            tVillas = true;                                                                        // (round 133) the library stands among villas
            // (round 85) the library stands in its town: the street past its steps, the terraces whose readers it lent to
            T_Around(p, new List<CellRect> { b });
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }

        // THE LOST PROPERTY OFFICE. "Shelves go up out of sight, and on them is everything the sea ever took ... each with a
        // brown paper tag tied on with string. A long counter with a brass bell on it runs off into the dark. Nobody is
        // behind it."
        //  - the public side along the front: three doors, umbrella stands by them, benches in rows to wait on;
        //  - the counter right across the building, wall to wall, a flap here and there, its brass bells along it; the
        //    clerks' desks behind it with their ledgers;
        //  - the stores behind: shelves of lost things (PitLost's) in long rows with cross gangways, umbrella stands and
        //    heaps of tagged things at the aisle ends; round the hole the sorting floor: tables, heaps waiting to be
        //    shelved, an anchor with a tag on it and a rocking horse.
        static void LostLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, Mathf.Min(p.W - 20, 180), Mathf.Min(p.H - 20, 160));
            Walls(p, b, p.main);
            int cx = b.CenterCell.x, counter = b.minZ + 16;
            int[] doorsX = { cx, b.minX + 30, b.maxX - 30 };
            foreach (int dx in doorsX) { Gap(p, new IntVec3(dx, 0, b.minZ), true, 3); Put(p, F("UmbrellaStand"), dx + 3, b.minZ + 1); }
            Fill(p, Span(b.minX + 1, b.minZ + 1, b.maxX - 1, counter - 1), p.hi);
            ThingDef shelf = F(PitLost.Shelf), heap = F("LostHeap"), stand = F("UmbrellaStand"), bench = F("Bench");
            foreach (int z in new[] { b.minZ + 6, b.minZ + 10 })
                for (int x = b.minX + 4; x <= b.maxX - 4; x++)
                {
                    bool byDoor = false;
                    foreach (int dx in doorsX) if (Mathf.Abs(x - dx) < 5) byDoor = true;
                    if (!byDoor && (x - b.minX) % 9 < 6) Most(p, bench, x, z, 0.85f);
                }
            for (int x = b.minX + 1; x <= b.maxX - 1; x++)
            {
                int along = x - b.minX;
                if (along % 40 == 20 || along % 40 == 21) continue;                     // the flaps
                Put(p, along % 14 == 7 ? F("CounterBell") : F("Counter"), x, counter);
            }
            for (int x = b.minX + 8; x <= b.maxX - 8; x += 12) Most(p, F("LedgerDesk"), x, counter + 3, 0.85f);
            for (int x = b.minX + 10; x <= b.maxX - 10; x += 20) Most(p, F("Gasolier"), x, b.minZ + 8, 0.9f);   // over the public side (round 40, lit at night)
            // the stores: a wall behind the clerks with doors through, then three long halls walled apart, their shelves
            // running back from the counter in bays (not across, like a library's), a gangway down the middle of each
            int back = counter + 6, s1 = b.minX + b.Width / 3, s2 = b.maxX - b.Width / 3;
            HWall(p, b.minX, b.maxX, back);
            VWall(p, s1, back, b.maxZ); VWall(p, s2, back, b.maxZ);
            for (int x = b.minX + 14; x < b.maxX - 6; x += 28) Gap(p, new IntVec3(x, 0, back), true, 3);
            for (int z = back + 20; z < b.maxZ - 6; z += 36) { Gap(p, new IntVec3(s1, 0, z), false, 3); Gap(p, new IntVec3(s2, 0, z), false, 3); }
            CellRect sorting = Span(p.mid.x - 22, p.mid.z - 17, p.mid.x + 22, p.mid.z + 17);
            int[] hallMid = { (b.minX + s1) / 2, (s1 + s2) / 2, (s2 + b.maxX) / 2 };
            for (int x = b.minX + 2; x <= b.maxX - 2; x++)
            {
                if (x == s1 || x == s2) continue;
                bool aisle = false;
                foreach (int hm in hallMid) if (Mathf.Abs(x - hm) < 3) aisle = true;
                if (aisle || Mathf.Abs(x - s1) < 2 || Mathf.Abs(x - s2) < 2 || (x - b.minX) % 3 != 0) continue;
                for (int z = back + 3; z < b.maxZ - 1; z++)
                {
                    if ((z - back) % 24 < 3) { if ((z - back) % 24 == 1 && Chance(0.1f)) Put(p, Chance(0.3f) ? stand : heap, x, z); continue; }     // the gangways across
                    if (sorting.ExpandedBy(3).Contains(new IntVec3(x, 0, z))) continue;
                    if (Chance(0.97f)) Put(p, shelf, x, z);
                }
            }
            // the sorting floor round the hole: rows of tables with the day's things heaped on and round them
            Fill(p, sorting, p.hi);
            for (int z = sorting.minZ + 4; z <= sorting.maxZ - 4; z += 8)
                for (int x = sorting.minX + 4; x <= sorting.maxX - 4; x += 7)
                {
                    if (new IntVec3(x, 0, z).InHorDistOf(p.mid, 9f)) continue;
                    Put(p, F("SortingTable"), x, z); Put(p, F("SortingTable"), x + 1, z);
                    if (Chance(0.6f)) Put(p, heap, x + Rand.Range(-1, 3), z + (Chance(0.5f) ? 2 : -2));
                }
            foreach (IntVec3 c in sorting.EdgeCells) if (Chance(0.12f)) Put(p, Chance(0.3f) ? stand : heap, c.x, c.z);
            Anchor(p, new IntVec3(sorting.minX + 3, 0, sorting.maxZ - 4), Rot4.East);
            Put(p, F(PitToyshop.HorseDef), sorting.maxX - 3, sorting.minZ + 3);
            // (round 83) the lost property office stands in its town: the street past its doors, the terraces whose umbrellas it keeps
            T_Around(p, new List<CellRect> { b });
            ClearDoors(p);
            Unshut(p);

            // (round 599) What else comes in and is never claimed. Against the front wall on the public side, between the
            // doors, the bicycles: leant two or three together, a label on a string on each handlebar. Out in the gangways
            // across the store halls, a porter's trolley stacked with suitcases, half unloaded. On the sorting floor, by a
            // table, a basket of odd gloves, never two of one pair. And on one bench on the public side, waiting with its
            // ticket round its neck, a ventriloquist's dummy that somebody left on a train. Never near the middle, never
            // crowding what is up, never closing a way.
            {
                ThingDef bikeD = F("LostBicycles"), trolleyD = F("LuggageTrolley"), glovesD = F("OddGloves"), dummyD = F("LostDummy"), tableD = F("SortingTable");
                Func<IntVec3, ThingDef, bool> fits599 = delegate(IntVec3 c, ThingDef d)
                {
                    return d != null && c.InBounds(p.map) && !p.Solid(c) && !p.Middle(c) && c.DistanceToEdge(p.map) >= 7 && !c.InHorDistOf(p.mid, p.keep + 4f) && c.GetEdifice(p.map) == null && G_Room(p, d, c, 0) && G_Joined(p, c, 40);
                };
                // the bicycles, in twos and threes along the front wall, clear of the doors and their umbrella stands
                int groups = Rand.RangeInclusive(3, 5);
                for (int t = 0; t < 60 && groups > 0 && bikeD != null; t++)
                {
                    int x = Rand.RangeInclusive(b.minX + 4, b.maxX - 6);
                    bool byDoor = false;
                    foreach (int dx in doorsX) if (Mathf.Abs(x - dx) < 8) byDoor = true;
                    if (byDoor) continue;
                    int put = 0;
                    for (int i = 0, n = Rand.RangeInclusive(2, 3); i < n; i++)
                    {
                        IntVec3 c = new IntVec3(x + i * 2, 0, b.minZ + 2);
                        if (!fits599(c, bikeD)) break;
                        Put(p, bikeD, c.x, c.z);
                        if (c.GetEdifice(p.map) != null) put++;
                    }
                    if (put > 0) groups--;
                }
                // the porters' trolleys, in the gangways across the halls, never in the aisle down the middle of a hall
                int trolleys = Rand.RangeInclusive(3, 6);
                for (int t = 0; t < 120 && trolleys > 0 && trolleyD != null; t++)
                {
                    int z = back + 24 * Rand.RangeInclusive(1, Mathf.Max(1, (b.maxZ - back) / 24 - 1)) + 1;
                    int x = Rand.RangeInclusive(b.minX + 3, b.maxX - 3);
                    bool bad = Mathf.Abs(x - s1) < 3 || Mathf.Abs(x - s2) < 3;
                    foreach (int hm in hallMid) if (Mathf.Abs(x - hm) < 4) bad = true;
                    IntVec3 c = new IntVec3(x, 0, z);
                    if (bad || sorting.ExpandedBy(4).Contains(c) || !fits599(c, trolleyD)) continue;
                    Put(p, trolleyD, c.x, c.z);
                    if (c.GetEdifice(p.map) != null) trolleys--;
                }
                // the baskets of odd gloves, beside a sorting table here and there
                int baskets = Rand.RangeInclusive(2, 3);
                for (int t = 0; t < 60 && baskets > 0 && glovesD != null; t++)
                {
                    IntVec3 c = new IntVec3(Rand.RangeInclusive(sorting.minX + 2, sorting.maxX - 2), 0, Rand.RangeInclusive(sorting.minZ + 2, sorting.maxZ - 2));
                    bool byTable = false;
                    for (int ox = -1; ox <= 1; ox++)
                        for (int oz = -1; oz <= 1; oz++)
                        {
                            IntVec3 q = new IntVec3(c.x + ox, 0, c.z + oz);
                            if (q.InBounds(p.map) && q.GetEdifice(p.map) != null && q.GetEdifice(p.map).def == tableD) byTable = true;
                        }
                    if (!byTable || !fits599(c, glovesD)) continue;
                    Put(p, glovesD, c.x, c.z);
                    if (c.GetEdifice(p.map) != null) baskets--;
                }
                // the dummy, in the front row of the benches, once
                if (dummyD != null && Chance(0.8f))
                    for (int t = 0; t < 60; t++)
                    {
                        IntVec3 c = new IntVec3(Rand.RangeInclusive(b.minX + 6, b.maxX - 6), 0, b.minZ + 7);
                        bool byDoor = false;
                        foreach (int dx in doorsX) if (Mathf.Abs(c.x - dx) < 6) byDoor = true;
                        if (byDoor || !fits599(c, dummyD)) continue;
                        Put(p, dummyD, c.x, c.z);
                        if (c.GetEdifice(p.map) != null) break;
                    }
            }
            p.Rim(4f);
        }

        // THE DROWNED CLOCKWORKS. "The inside of a clock the size of a cathedral: brass wheels taller than a house turning
        // slowly overhead, escapements rocking, mainsprings coiled in rows, and somewhere in the dark a pendulum as long as
        // a street, swinging." Inside the round case (the hour marks round its rim, Extras), on a floor of brass plate:
        //  - two trains of great wheels running out from the hole, each drawn on the floor in brighter brass where it
        //    turns overhead (its rim and teeth, its spokes, the arbor at its hub), meshing one into the next, with loose
        //    cogs fallen round them and a few great wheels lying on the floor;
        //  - the spring room: the mainsprings (PitClock's) coiled in rows on the west side;
        //  - the pendulum: a rod as long as a street hanging from its pivot near the top of the case, its bob at the
        //    bottom on the arc it swings, the escapement rocking beside the pivot.
        static void ClockLayout(PitPlan p)
        {
            p.NoiseFloor(0.05f);
            float big = p.Reach - 2f;
            foreach (IntVec3 c in p.map.AllCells) { if (c.InHorDistOf(p.mid, big - 0.6f)) p.Floor(c, p.main); else p.Rock(c); }     // the case, set in the rock
            RoundRoom(p, p.MidV, big, new float[0], 0f);
            ThingDef spring = F(PitClock.SpringDef), cog = F("Cog");
            // the spring room, west
            CellRect springs = Span(p.mid.x - (int)(big * 0.75f), p.mid.z - 24, p.mid.x - 26, p.mid.z + 24);
            foreach (IntVec3 c in springs) if (!p.Solid(c) && !p.Middle(c)) p.Floor(c, p.lo);
            for (int z = springs.minZ + 2; z <= springs.maxZ - 2; z += 4)
                for (int x = springs.minX + 2; x <= springs.maxX - 2; x += 3) Most(p, spring, x, z, 0.93f);
            // the pendulum, east of the hole
            int px = p.mid.x + 34, top = p.mid.z + (int)(big * 0.8f), len = (int)(big * 1.45f);
            Vector3 pivot = new Vector3(px + 0.5f, 0f, top + 0.5f);
            float swing = Rand.Range(-10f, 10f);
            p.Ring(pivot, len, 0, 0f, delegate(IntVec3 c) { if (c.z < top - len * 0.9f) p.Disc(p.V(c), 1.6f, delegate(IntVec3 d) { if (!p.Solid(d) && !p.Middle(d)) p.Floor(d, p.lo); }); });   // the arc it swings
            Vector3 bob = pivot + Vector3Utility.FromAngleFlat(180f + swing) * len;
            p.Line(pivot, bob, 2f, delegate(IntVec3 c) { if (!p.Solid(c) && !p.Middle(c)) p.Floor(c, p.hi); });
            Post(p, pivot.ToIntVec3());
            PutBig(p, F("PendulumBob"), bob.ToIntVec3());
            PutBig(p, F("Escapement"), new IntVec3(px - 5, 0, top - 3));
            PutBig(p, F("Escapement"), new IntVec3(px + 5, 0, top - 6));
            // the trains of wheels
            List<Vector3> centres = new List<Vector3>(); List<float> radii = new List<float>();
            centres.Add(p.MidV); radii.Add(13f);
            for (int train = 0; train < 2; train++)
            {
                Vector3 at = p.MidV; float r = 13f, head = train == 0 ? Rand.Range(-40f, 40f) : Rand.Range(140f, 220f);
                for (int step = 0; step < 8; step++)
                {
                    bool placed = false;
                    for (int tries = 0; tries < 12 && !placed; tries++)
                    {
                        float nr = Rand.Range(6f, 15f), dir = head + Rand.Range(-70f, 70f);
                        Vector3 nc = at + Vector3Utility.FromAngleFlat(dir) * (r + nr + 1f);
                        if ((nc - p.MidV).magnitude + nr > big - 4f || springs.ExpandedBy(Mathf.CeilToInt(nr)).Contains(nc.ToIntVec3()) || Mathf.Abs(nc.x - px) < nr + 3f) continue;
                        bool clash = false;
                        for (int i = 0; i < centres.Count; i++) if ((centres[i] - nc).magnitude < radii[i] + nr - 0.5f) clash = true;
                        if (clash) continue;
                        centres.Add(nc); radii.Add(nr); at = nc; r = nr; head = dir; placed = true;
                    }
                    if (!placed) break;
                }
            }
            // (round 51) the striking train, east of the pendulum where the going trains cannot reach: its own wheels from
            // a great wheel by the case wall, running north and south
            {
                float r0 = 12f;
                Vector3 anchor = new Vector3(px + 0.5f + r0 + 6f, 0f, p.mid.z - 6.5f);
                bool ok = (anchor - p.MidV).magnitude + r0 < big - 4f;
                for (int i = 0; i < centres.Count && ok; i++) if ((centres[i] - anchor).magnitude < radii[i] + r0 - 0.5f) ok = false;
                if (ok)
                {
                    centres.Add(anchor); radii.Add(r0);
                    foreach (float head0 in new[] { 0f, 180f })        // north and south (FromAngleFlat: 0 is north)
                    {
                        Vector3 at = anchor; float r = r0, head = head0;
                        for (int step = 0; step < 5; step++)
                        {
                            bool placed = false;
                            for (int tries = 0; tries < 12 && !placed; tries++)
                            {
                                float nr = Rand.Range(5f, 11f), dir = head + Rand.Range(-50f, 50f);
                                Vector3 nc = at + Vector3Utility.FromAngleFlat(dir) * (r + nr + 1f);
                                if ((nc - p.MidV).magnitude + nr > big - 4f || nc.x - nr < px + 3f) continue;
                                bool clash = false;
                                for (int i = 0; i < centres.Count; i++) if ((centres[i] - nc).magnitude < radii[i] + nr - 0.5f) clash = true;
                                if (clash) continue;
                                centres.Add(nc); radii.Add(nr); at = nc; r = nr; head = dir; placed = true;
                            }
                            if (!placed) break;
                        }
                    }
                }
            }
            for (int i = 0; i < centres.Count; i++)
            {
                Vector3 c0 = centres[i]; float r = radii[i];
                p.Ring(c0, r, 0, 0f, delegate(IntVec3 c) { if (!p.Solid(c) && !p.Middle(c)) p.Floor(c, p.hi); });
                p.Ring(c0, r - 0.8f, 0, 0f, delegate(IntVec3 c) { if (!p.Solid(c) && !p.Middle(c)) p.Floor(c, p.hi); });
                int teeth = Mathf.RoundToInt(r * 2f);
                for (int k = 0; k < teeth; k++) { IntVec3 t = (c0 + Vector3Utility.FromAngleFlat(k * 360f / teeth) * (r + 1f)).ToIntVec3(); if (t.InBounds(p.map) && !p.Solid(t) && !p.Middle(t)) p.Floor(t, p.hi); }
                for (int k = 0; k < 5; k++) { float a = k * 72f + i * 17f; p.Line(c0 + Vector3Utility.FromAngleFlat(a) * 2.5f, c0 + Vector3Utility.FromAngleFlat(a) * (r - 1f), 1f, delegate(IntVec3 c) { if (!p.Solid(c) && !p.Middle(c)) p.Floor(c, p.hi); }); }
                if (i > 0) { p.Disc(c0, 2f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, p.lo); }); Post(p, c0.ToIntVec3()); }
                for (int k = 0; k < 3; k++) if (Chance(0.6f)) { IntVec3 c = (c0 + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (r + Rand.Range(2.5f, 5f))).ToIntVec3(); Put(p, cog, c.x, c.z); }
            }
            for (int k = 0; k < 6; k++) PutBig(p, F("GearWheel"), (p.MidV + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(30f, big - 10f)).ToIntVec3());
            // (round 107) the ring of hour bells the striking train strikes, round the case wall to the south-east, each clear
            // of the wheels turning overhead; and the driving weights hanging on their chains west of the pendulum's pivot
            Func<Vector3, float, bool> underWheel = delegate(Vector3 v, float pad)
            {
                for (int i = 0; i < centres.Count; i++) if ((centres[i] - v).magnitude < radii[i] + pad) return true;
                return false;
            };
            ThingDef hourBell = F("HourBell"), weight = F("DrivingWeight");
            if (hourBell != null)
            {
                float br = big - 7f, stepA = 5f / br * Mathf.Rad2Deg;
                int bells = 0;
                for (float a = 112f; a <= 168f && bells < 8; a += stepA)
                {
                    IntVec3 c = At(p, a, br);
                    if (underWheel(p.V(c), 2f)) continue;
                    PutBig(p, hourBell, c);
                    if (c.GetEdifice(p.map) != null && c.GetEdifice(p.map).def == hourBell) bells++;
                }
            }
            if (weight != null)
                foreach (int dx in new[] { -12, -15, -18 })
                {
                    IntVec3 c = new IntVec3(px + dx, 0, top - 10 - (dx % 2 == 0 ? 0 : 4));
                    if (!p.Middle(c) && !underWheel(p.V(c), 1f)) Put(p, weight, c.x, c.z);
                }
            // (round 344) what falls out of a clock this size: teeth sheared off the wheels overhead, lying about the open
            // floor between the trains, now and then a jewel bearing come out of a plate; and the winding key, laid down
            // by the spring room
            ThingDef teethD = F("ShearedTeeth"), jewelD = F("FallenJewel"), keyD = F("WindingKey");
            if (teethD != null)
                for (int z = p.mid.z - (int)big; z <= p.mid.z + (int)big; z += 7)
                    for (int x = p.mid.x - (int)big; x <= p.mid.x + (int)big; x += 7)
                    {
                        IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                        if (!c.InBounds(p.map) || p.Solid(c) || p.Middle(c) || !c.InHorDistOf(p.mid, big - 5f) || springs.Contains(c)) continue;
                        bool near = false;
                        for (int dx = -3; dx <= 3 && !near; dx++)
                            for (int dz = -3; dz <= 3 && !near; dz++)
                            {
                                IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                                if (q.InBounds(p.map) && q.GetEdifice(p.map) != null) near = true;
                            }
                        if (near || !Chance(underWheel(p.V(c), 3f) ? 0.85f : 0.25f)) continue;       // they come down under the wheels
                        Put(p, jewelD != null && Chance(0.08f) ? jewelD : teethD, c.x, c.z);
                    }
            if (keyD != null)
                for (int k = 0; k < 8; k++)
                {
                    IntVec3 c = new IntVec3(springs.maxX + 3, 0, springs.CenterCell.z + (k % 2 == 0 ? k : -k) * 2);
                    if (!c.InBounds(p.map) || !G_Room(p, keyD, c, 1)) continue;
                    PutBig(p, keyD, c);
                    if (c.GetEdifice(p.map) != null) break;
                }
            ClearDoors(p);
            Unshut(p);
            p.Rim(3f);

            // (round 456) the brass plate between was still bare: under the wheels, the black oil dripped off the pivots
            // overhead, a puddle and its splashes with a sheen on it; out on the open plate, the filings and curled
            // shavings of brass where something was trued and never swept, a lost screw in them; and now and then a
            // hairspring sprung out of a balance, a tangle of fine blue steel. Never in the spring room, near the middle or
            // crowding what is down
            ThingDef oilD = F("PivotOil"), filingsD = F("BrassFilings"), hairD = F("Hairsprings");
            for (int z = p.mid.z - (int)big; z <= p.mid.z + (int)big; z += 6)
                for (int x = p.mid.x - (int)big; x <= p.mid.x + (int)big; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Solid(c) || p.Middle(c) || c.GetEdifice(p.map) != null) continue;
                    if (!c.InHorDistOf(p.mid, big - 5f) || springs.Contains(c) || c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    ThingDef what = null;
                    if (underWheel(p.V(c), 1f)) { if (Chance(0.4f)) what = oilD; }
                    else { float roll = Rand.Value; if (roll < 0.2f) what = filingsD; else if (roll < 0.3f) what = hairD; }
                    if (what == null) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // THE DROWNED NURSERY. "A long low room with a painted ceiling of ducks and boats, and everywhere cradles, dozens of
        // them, wooden, on rockers, each with a faded blanket and a little mobile of wooden fish over it, and every one of
        // them empty."
        //  - the night nursery, one long low room the width of the building round the hole: cradles (PitNursery's) in
        //    long rows with aisles between, a nursing chair at the end of every row, the fires on the long walls with
        //    their guards, toy chests and clothes horses by them;
        //  - north, the day nursery (toy chests, the dolls' house, the train, a rocking chair by its fire) and the nursery
        //    kitchen (sinks, a clothes horse, the tin bath);
        //  - south, the bathroom (tin baths in a row, sinks), the linen room (wardrobes, clothes horses) and the hall
        //    between them with the door out.
        static void NurseryLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int w = Mathf.Min(p.W - 24, 190);
            CellRect night = Centred(p, w, 62);
            CellRect north = Span(night.minX, night.maxZ, night.maxX, night.maxZ + 30);
            CellRect south = Span(night.minX, night.minZ - 24, night.maxX, night.minZ);
            Walls(p, north, p.hi); Walls(p, south, p.hi); Walls(p, night, p.main);
            ThingDef cradle = F(PitNursery.CradleDef), chair = F("RockingChair"), chest = F("ToyChest"), fire = F("NurseryFire"), horse = F("ClothesHorse"), bath = F("TinBath"), sink = F("Sink");
            int cx = night.CenterCell.x;
            // the night nursery
            for (int z = night.minZ + 5; z <= night.maxZ - 5; z += 7)
            {
                for (int x = night.minX + 6; x <= night.maxX - 6; x += 3)
                {
                    if (new IntVec3(x, 0, z).InHorDistOf(p.mid, 12f) || Mathf.Abs(x - cx) % 40 < 2) continue;
                    Most(p, cradle, x, z, 0.94f);
                }
                Put(p, chair, night.minX + 3, z); Put(p, chair, night.maxX - 3, z);
            }
            for (int x = night.minX + 20; x <= night.maxX - 20; x += 50)
            {
                Put(p, fire, x, night.maxZ - 1); Put(p, horse, x + 3, night.maxZ - 2); Put(p, chest, x - 4, night.maxZ - 1);
                Put(p, fire, x + 25, night.minZ + 1); Put(p, chest, x + 29, night.minZ + 1);
            }
            Gap(p, new IntVec3(night.minX + 30, 0, night.maxZ), true, 3); Gap(p, new IntVec3(night.maxX - 30, 0, night.maxZ), true, 3);
            Gap(p, new IntVec3(cx, 0, night.minZ), true, 5);
            // north: the day nursery and the nursery kitchen
            int split = north.minX + north.Width * 3 / 5;
            VWall(p, split, north.minZ, north.maxZ); Gap(p, new IntVec3(split, 0, north.CenterCell.z), false, 3);
            CellRect day = Span(north.minX, north.minZ, split, north.maxZ), kit = Span(split, north.minZ, north.maxX, north.maxZ);
            // (round 532) the back doors: the garden door of the day nursery and the kitchen's tradesmen's door. Without
            // them, where the rock came in against both ends of the nursery, the lane behind it and the terraces along it
            // were shut off from the street
            Gap(p, new IntVec3(day.CenterCell.x + 18, 0, north.maxZ), true, 3); Gap(p, new IntVec3(kit.CenterCell.x - 6, 0, north.maxZ), true, 3);
            Fill(p, day.ContractedBy(6), p.main);                                                // the rug
            Along(p, chest, day, 4, 0.8f);
            Put(p, F("DollsHouse"), day.CenterCell.x, day.maxZ - 3); Put(p, F("TrainTable"), day.CenterCell.x - 8, day.CenterCell.z); Put(p, F("TrainTable"), day.CenterCell.x + 8, day.CenterCell.z);
            Put(p, fire, day.minX + 1, day.CenterCell.z + 4); Put(p, chair, day.minX + 3, day.CenterCell.z + 2);
            for (int x = kit.minX + 3; x <= kit.maxX - 3; x += 3) Most(p, sink, x, kit.maxZ - 1, 0.9f);
            Put(p, horse, kit.CenterCell.x - 4, kit.CenterCell.z); Put(p, horse, kit.CenterCell.x + 4, kit.CenterCell.z); Put(p, bath, kit.CenterCell.x, kit.minZ + 5);
            // south: the bathroom, the hall and the linen room
            int s1 = south.minX + south.Width / 3, s2 = south.maxX - south.Width / 3;
            VWall(p, s1, south.minZ, south.maxZ); VWall(p, s2, south.minZ, south.maxZ);
            Gap(p, new IntVec3(s1, 0, south.CenterCell.z), false, 3); Gap(p, new IntVec3(s2, 0, south.CenterCell.z), false, 3);
            Gap(p, new IntVec3(cx, 0, south.minZ), true, 3);
            CellRect bathroom = Span(south.minX, south.minZ, s1, south.maxZ), linen = Span(s2, south.minZ, south.maxX, south.maxZ);
            for (int x = bathroom.minX + 4; x <= bathroom.maxX - 4; x += 5) { Most(p, bath, x, bathroom.CenterCell.z + 2, 0.9f); Most(p, sink, x, bathroom.maxZ - 1, 0.9f); }
            Along(p, F("Wardrobe"), linen, 2, 0.8f);
            Put(p, horse, linen.CenterCell.x - 3, linen.CenterCell.z); Put(p, horse, linen.CenterCell.x + 3, linen.CenterCell.z);
            for (int x = s1 + 4; x <= s2 - 4; x += 4) Most(p, F("Bench"), x, south.maxZ - 2, 0.5f);
            // (round 41 of the perfect cesspit: the rooms round the night nursery were nearly bare)
            // the day nursery: rocking horses on the rug, the nursery books, a nurse's chair by the window
            Put(p, F("RockingHorse"), day.CenterCell.x - 14, day.CenterCell.z - 4); Put(p, F("RockingHorse"), day.CenterCell.x + 14, day.CenterCell.z - 4);
            for (int x = day.minX + 6; x <= day.minX + 14; x += 2) Most(p, F("Bookshelf"), x, day.maxZ - 1, 0.9f);
            Put(p, chair, day.maxX - 4, day.maxZ - 3);
            for (int x = day.minX + 10; x <= day.maxX - 10; x += 8) Most(p, chest, x, day.minZ + 3, 0.6f);
            // the nursery kitchen: the range, the table where the bottles were made up, the pantry
            Put(p, F("KitchenRange"), kit.minX + 3, kit.maxZ - 1);
            Put(p, F("KitchenTable"), kit.CenterCell.x, kit.CenterCell.z + 5); Put(p, F("BentwoodChair"), kit.CenterCell.x - 1, kit.CenterCell.z + 5); Put(p, F("BentwoodChair"), kit.CenterCell.x + 1, kit.CenterCell.z + 5);
            for (int z = kit.minZ + 2; z <= kit.maxZ - 3; z += 2) Most(p, F("PantryShelf"), kit.maxX - 1, z, 0.85f);
            // the linen room: the washing lines for the napkins; the hall: the umbrella stand and the palms by the door
            for (int x = linen.minX + 4; x <= linen.maxX - 4; x += 5) Most(p, F("WashingLine"), x, linen.minZ + 4, 0.85f);
            Put(p, F("UmbrellaStand"), cx + 3, south.minZ + 2); Put(p, F("PottedPalm"), cx - 4, south.minZ + 2); Put(p, F("PottedPalm"), cx + 5, south.minZ + 2);
            Put(p, F("Gasolier"), cx, south.CenterCell.z);
            // (round 532) a twentieth of the nursery was still bare: the middle of the day nursery's rug round the train
            // tables, the nursery kitchen's floor, the hall and the linen room. On the rug, the alphabet blocks the children
            // left where they built with them; in the hall, the prams lined up as they were wheeled in; in the kitchen and
            // the linen room, wicker baskets of folded napkins. Wherever nothing stands within four cells
            ThingDef blocksDef = F("ToyBlocks"), pramDef = F("Pram"), basketDef = F("NappyBasket");
            CellRect hall = Span(s1, south.minZ, s2, south.maxZ), rug = day.ContractedBy(6);
            for (int z = south.minZ + 2; blocksDef != null && pramDef != null && basketDef != null && z <= north.maxZ - 2; z += 4)
                for (int x = night.minX + 2; x <= night.maxX - 2; x += 4)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f)) continue;
                    ThingDef what = null;
                    if (rug.Contains(c)) what = blocksDef;
                    else if (kit.ContractedBy(1).Contains(c) || linen.ContractedBy(1).Contains(c)) what = basketDef;
                    else if (hall.ContractedBy(1).Contains(c)) what = pramDef;
                    if (what == null || H_Near(p, c, 4) > 0 || !Chance(0.7f)) continue;
                    if (!G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 83) the nursery stands in its town: the street past its door, the terraces round about, every house with its own cradle
            tVillas = true;                                                                        // (round 147) the nursery stands among villas
            T_Around(p, new List<CellRect> { Span(night.minX, south.minZ, night.maxX, north.maxZ) });
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }

        // THE DROWNED FAIRGROUND. "A carousel of painted horses on twisted brass poles, stalls with striped canopies and
        // prizes still on the shelves, a big wheel turning very slowly in the current with nobody in its seats, and a steam
        // organ somewhere playing three notes over and over." Inside a fence with the gate at the south, the ticket booths
        // either side of it, the showmen's living vans parked along the north fence and lamp posts down the midways:
        //  - the midways, a cross of trodden boards through the hole, prize stalls along both sides of all four arms;
        //  - north-west the carousel: its great round platform, three rings of galloping horses (PitFair's) round the organ
        //    at its middle, the posts of its canopy round the edge, benches round it for the mothers;
        //  - north-east the big wheel over its trodden ground, its queue rail and ticket booth, a horseshoe of stalls;
        //  - south-west the dodgems in their low-walled track, the cars left where they stopped, benches along the rail;
        //  - south-east the helter-skelter (its tower and the slide spiralling down round it to the mat), the shy alley with
        //    the coconut shies (PitFair's) and the strongman's bell, and the arcade tent of claw machines and the fortune
        //    machine.
        static void FairLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            CellRect area = Centred(p, Mathf.Min(p.W - 16, 210), Mathf.Min(p.H - 16, 200));
            foreach (IntVec3 c in area.EdgeCells) if (!Chance(0.12f)) p.Wall(c);
            int cx = area.CenterCell.x, cz = area.CenterCell.z;
            Gap(p, new IntVec3(cx, 0, area.minZ), true, 7);
            ThingDef stall = F("PrizeStall"), booth = F("TicketBooth"), bench = F("Bench");
            Put(p, booth, cx - 6, area.minZ + 2); Put(p, booth, cx + 6, area.minZ + 2);
            Post(p, new IntVec3(cx - 4, 0, area.minZ)); Post(p, new IntVec3(cx + 4, 0, area.minZ));          // the arch over the gate
            Put(p, F("IceCreamKiosk"), cx - 10, area.minZ + 6); Put(p, F("CinemaKiosk"), cx + 10, area.minZ + 6);  // ices and sweets inside the gate
            // the midways
            for (int x = area.minX + 1; x < area.maxX; x++) for (int k = -3; k <= 3; k++) p.Floor(new IntVec3(x, 0, cz + k), p.hi);
            for (int z = area.minZ + 1; z < area.maxZ; z++) for (int k = -3; k <= 3; k++) p.Floor(new IntVec3(cx + k, 0, z), p.hi);
            for (int t = 15; t < 100; t += 4)
                foreach (int s in new[] { -1, 1 })
                {
                    if (Chance(0.85f)) PutBig(p, stall, new IntVec3(cx + s * t, 0, cz + 6));
                    if (Chance(0.85f)) PutBig(p, stall, new IntVec3(cx + s * t, 0, cz - 5));
                    if (Chance(0.85f)) PutBig(p, stall, new IntVec3(cx + 6, 0, cz + s * t));
                    if (Chance(0.85f)) PutBig(p, stall, new IntVec3(cx - 6, 0, cz + s * t));
                    if (t % 12 == 3) { Put(p, F("NaphthaFlare"), cx + s * t, cz + 3); Put(p, F("NaphthaFlare"), cx + 3, cz + s * t); }     // the flares down the midways (round 45), lit at night
                }
            ThingDef wagon = F("ShowmansWagon");
            for (int x = area.minX + 6; x < area.maxX - 6; x += 7) if (Mathf.Abs(x - cx) > 12 && Chance(0.75f)) PutBig(p, wagon, new IntVec3(x, 0, area.maxZ - 3));
            // the carousel
            Vector3 car = new Vector3(cx - 50.5f, 0f, cz + 44.5f);
            p.Disc(car, 16f, delegate(IntVec3 c) { p.Floor(c, p.main); });
            p.Ring(car, 16f, 0, 0f, delegate(IntVec3 c) { p.Floor(c, p.lo); });
            for (int k = 0; k < 18; k++) Post(p, (car + Vector3Utility.FromAngleFlat(k * 20f) * 16.4f).ToIntVec3());
            ThingDef horse = F(PitFair.HorseDef);
            foreach (float r in new[] { 13f, 10f, 7f })
            {
                int n = Mathf.RoundToInt(2f * Mathf.PI * r / 2.5f);
                for (int k = 0; k < n; k++) { IntVec3 c = (car + Vector3Utility.FromAngleFlat(k * 360f / n + r * 7f) * r).ToIntVec3(); Put(p, horse, c.x, c.z); }
            }
            p.Disc(car, 3.2f, delegate(IntVec3 c) { p.Floor(c, p.hi); });
            Put(p, F("FairOrgan"), car.ToIntVec3().x, car.ToIntVec3().z);
            for (float a = 0f; a < 360f; a += 9f) { if (Mathf.Abs(Mathf.DeltaAngle(a, 315f)) < 25f) continue; IntVec3 c = (car + Vector3Utility.FromAngleFlat(a) * 20f).ToIntVec3(); Most(p, bench, c.x, c.z, 0.55f); }
            // the big wheel
            IntVec3 wheel = new IntVec3(cx + 50, 0, cz + 50);
            p.Disc(p.V(wheel), 11f, delegate(IntVec3 c) { p.Floor(c, p.lo); });
            PutBig(p, F("BigWheel"), wheel);
            Put(p, booth, wheel.x - 8, wheel.z - 9);
            for (int z = wheel.z - 22; z <= wheel.z - 6; z += 2) { Post(p, new IntVec3(wheel.x - 2, 0, z)); Post(p, new IntVec3(wheel.x + 2, 0, z)); }     // the queue rails
            for (float a = 200f; a <= 340f; a += 12f) PutBig(p, stall, (p.V(wheel) + Vector3Utility.FromAngleFlat(a + 180f) * 24f).ToIntVec3());
            for (int x = wheel.x - 14; x <= wheel.x + 14; x += 3) if (Mathf.Abs(x - wheel.x) > 4) Most(p, bench, x, wheel.z - 16, 0.7f);
            // the dodgems
            CellRect track = new CellRect(Mathf.Max(cx - 78, area.minX + 4), Mathf.Max(cz - 68, area.minZ + 4), 56, 36);     // (round 417) kept inside the fence on a small map, where it used to shut a strip in against it
            Fill(p, track, p.lo);
            foreach (IntVec3 c in track.EdgeCells) p.Wall(c);
            Gap(p, new IntVec3(track.maxX, 0, track.CenterCell.z), false, 3); Gap(p, new IntVec3(track.CenterCell.x, 0, track.maxZ), true, 3);
            for (int k = 0; k < 22; k++) Put(p, F("Dodgem"), Rand.Range(track.minX + 2, track.maxX - 1), Rand.Range(track.minZ + 2, track.maxZ - 1));
            Put(p, booth, track.maxX + 3, track.maxZ - 3);
            for (int x = track.minX + 3; x <= track.maxX - 3; x += 3) Most(p, bench, x, track.maxZ + 3, 0.5f);
            // the helter-skelter: the tower, the slide going twice round it down to the mat
            Vector3 hs = new Vector3(cx + 40.5f, 0f, cz - 32.5f);
            p.Disc(hs, 3.4f, delegate(IntVec3 c) { p.Wall(c); });
            for (float a = 0f; a < 720f; a += 4f) p.Disc(hs + Vector3Utility.FromAngleFlat(a) * (4.6f + a / 120f), 1.1f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, p.hi); });
            p.Disc(hs + Vector3Utility.FromAngleFlat(0f) * 12f, 2.2f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, p.lo); });
            // the shy alley and the strongman's bell
            CellRect shy = new CellRect(cx + 14, cz - 62, 30, 7);
            Fill(p, shy, p.lo);
            Put(p, F(PitFair.ShyDef), shy.minX + 6, shy.maxZ); Put(p, F(PitFair.ShyDef), shy.minX + 14, shy.maxZ); Put(p, F(PitFair.ShyDef), shy.minX + 22, shy.maxZ);
            for (int x = shy.minX + 2; x <= shy.maxX - 2; x += 4) Post(p, new IntVec3(x, 0, shy.minZ - 1));
            Put(p, F(PitFair.StrikerDef), cx + 72, cz - 24); Put(p, booth, cx + 69, cz - 27);
            // the arcade tent
            CellRect tent = new CellRect(cx + 52, cz - 82, 32, 18);
            Walls(p, tent, p.main);
            Gap(p, new IntVec3(tent.minX, 0, tent.CenterCell.z), false, 3); Gap(p, new IntVec3(tent.CenterCell.x, 0, tent.maxZ), true, 3);
            for (int x = tent.minX + 3; x <= tent.maxX - 2; x += 2) { Most(p, F("ClawMachine"), x, tent.maxZ - 1, 0.85f); Most(p, F("ClawMachine"), x, tent.minZ + 1, 0.85f); }
            for (int x = tent.minX + 6; x <= tent.maxX - 6; x += 2) Most(p, F("ClawMachine"), x, tent.CenterCell.z, 0.7f);
            Put(p, F("FortuneTeller"), tent.maxX - 1, tent.CenterCell.z);
            // (round 104) the swing boats in a row north of the carousel, and a showman's engine beside each of the big rides
            // to drive it and make its light; each only where it fits inside the fence
            Func<IntVec3, IntVec2, bool> inside = delegate(IntVec3 c, IntVec2 sz)
            {
                CellRect r = GenAdj.OccupiedRect(c, Rot4.North, sz).ExpandedBy(2), a = area.ContractedBy(4);
                return r.minX >= a.minX && r.maxX <= a.maxX && r.minZ >= a.minZ && r.maxZ <= a.maxZ;
            };
            ThingDef swing = F("SwingBoats"), engine = F("ShowmansEngine");
            if (swing != null)
                for (int x = (int)car.x - 18; x <= (int)car.x + 18; x += 9)
                {
                    IntVec3 c = new IntVec3(x, 0, (int)car.z + 25);
                    if (inside(c, swing.size)) PutBig(p, swing, c);
                }
            if (engine != null)
                foreach (IntVec3 c in new[] { new IntVec3((int)car.x - 26, 0, (int)car.z), new IntVec3(wheel.x + 30, 0, wheel.z + 4), new IntVec3(track.minX + 8, 0, track.maxZ + 8) })
                    if (inside(c, engine.size)) PutBig(p, engine, c);
            // (round 162) the open ground between the rides and the midways: a row of shooting galleries south of the west
            // midway, over the dodgems, and the candy-floss stalls north of it under the carousel, a bench by each; on
            // the east, more galleries and floss stalls between the midway and the big wheel's queue
            ThingDef gallery = F("ShootingGallery"), floss = F("CandyFlossStall");
            if (gallery != null && floss != null)
            {
                for (int x = cx - 72; x <= cx - 18; x += 9)
                {
                    IntVec3 g1 = new IntVec3(x, 0, cz - 16);
                    if (inside(g1, gallery.size) && Chance(0.8f)) PutBig(p, gallery, g1);
                }
                for (int x = cx - 80; x <= cx - 16; x += 8)
                {
                    IntVec3 f1 = new IntVec3(x, 0, cz + 14);
                    if (inside(f1, floss.size) && Chance(0.7f)) { Put(p, floss, f1.x, f1.z); Most(p, bench, f1.x + 2, f1.z, 0.6f); }
                }
                for (int x = cx + 18; x <= cx + 40; x += 9)
                {
                    IntVec3 g2 = new IntVec3(x, 0, cz + 17);
                    if (inside(g2, gallery.size) && Chance(0.8f)) PutBig(p, gallery, g2);
                }
                for (int x = cx + 14; x <= cx + 90; x += 9)                            // and south of the east midway, clear of the slide's mat
                {
                    if (Mathf.Abs(x - (cx + 40)) < 8) continue;
                    IntVec3 g3 = new IntVec3(x, 0, cz - 15);
                    if (inside(g3, gallery.size) && Chance(0.7f)) PutBig(p, gallery, g3);
                }
                for (int x = cx + 60; x <= cx + 88; x += 7)
                {
                    IntVec3 f2 = new IntVec3(x, 0, cz + 15);
                    if (inside(f2, floss.size) && Chance(0.7f)) { Put(p, floss, f2.x, f2.z); Most(p, bench, f2.x + 2, f2.z, 0.6f); }
                }
            }
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            // (round 417) still bare: the open fairground between the rides, where the crowd went, has its litter, torn
            // ticket stubs and spilled popcorn; and the grey silt patches have the balloons that got away, lying deflated on
            // their strings. Never inside the dodgem track or the arcade tent, nor round the carousel, the wheel, the slide,
            // or the hole, nor beside anything standing
            ThingDef stubD = F("TicketStubs"), cornD = F("PopcornSpill"), loonD = F("LostBalloon");
            for (int sx = 7; stubD != null && cornD != null && loonD != null && sx < p.W - 7; sx += 6)
                for (int sz = 7; sz < p.H - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, 14f) || track.ExpandedBy(1).Contains(c) || tent.ExpandedBy(1).Contains(c)) continue;
                    if (c.InHorDistOf(car.ToIntVec3(), 18f) || c.InHorDistOf(wheel, 12f) || c.InHorDistOf(hs.ToIntVec3(), 14f)) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    ThingDef what;
                    if (tf == p.main) { if (!Chance(0.36f)) continue; what = Chance(0.6f) ? stubD : cornD; }
                    else if (tf == p.lo) { if (!Chance(0.3f)) continue; what = loonD; }
                    else continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 487) still 0.07 bare, in the very places round 417 kept its litter out of: at the foot of the
            // helter-skelter, the coir mats the riders came down on, left where they slid off; under the big wheel, what
            // fell from the cars at the top (a hat, a scarf, a shoe, a bag of sweets); and on the dodgem track's floor, the
            // black scuffs of the tyres and the scorches where the poles sparked; and on the pale patches of the open ground,
            // where nothing had lain, the confetti and streamers of the fair's last night drifted into the hollows. Beside
            // nothing standing
            ThingDef matD = F("HelterMats"), dropD = F("WheelDrops"), scuffD = F("DodgemScuffs"), confD = F("ConfettiDrifts");
            for (int sx = 6; sx < p.W - 6; sx += 4)
                for (int sz = 6; sz < p.H - 6; sz += 4)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-1, 1), 0, sz + Rand.RangeInclusive(-1, 1));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 6 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || c.InHorDistOf(p.mid, 9f)) continue;
                    ThingDef what = null;
                    if (track.ContractedBy(1).Contains(c)) { if (Chance(0.45f)) what = scuffD; }
                    else if (track.ExpandedBy(1).Contains(c) || tent.ExpandedBy(1).Contains(c)) continue;
                    else if (c.InHorDistOf(hs.ToIntVec3(), 14f)) { if (Chance(0.4f)) what = matD; }
                    else if (c.InHorDistOf(wheel, 18f)) { if (Chance(0.45f)) what = dropD; }
                    else if (c.GetTerrain(p.map) == p.hi && !c.InHorDistOf(car.ToIntVec3(), 18f) && !c.InHorDistOf(p.mid, 14f)) { if (Chance(0.3f)) what = confD; }
                    if (what == null) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // THE DROWNED MENAGERIE. "A travelling menagerie, sunk with all its wagons: iron cages on great wooden wheels
        // drawn up in a ring, each with a painted board over it ... and straw on the floor of every one."
        //  - the show ring round the hole: sawdust inside a kerb, three tiers of benches round it for the crowd, four ways
        //    in between them;
        //  - the cages (PitMenagerie's) drawn up wheel to wheel in a great ring round that, straw spilled under each, bales
        //    and water troughs set in front of some;
        //  - outside the ring: the showmen's living vans parked in an arc on the north, the feed store (a shed of straw),
        //    the paddock with its rail and troughs on the west, the tethering line on the east, more wagons left standing
        //    further out where the sea put them down; the way in from the south under an arch between two ticket booths.
        static void MenagerieLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            p.Disc(p.MidV, 18f, delegate(IntVec3 c) { p.Floor(c, p.hi); });
            p.Ring(p.MidV, 18f, 0, 0f, delegate(IntVec3 c) { p.Floor(c, p.lo); });
            ThingDef cage = F(PitMenagerie.CageDef), bale = F("StrawBale"), trough = F("WaterTrough"), bench = F("Bench"), wagon = F("ShowmansWagon");
            foreach (float r in new[] { 21f, 23.5f, 26f })
                for (float a = 0f; a < 360f; a += 360f / (2f * Mathf.PI * r / 2.2f))
                {
                    if (Mathf.Abs(Mathf.DeltaAngle(a, Mathf.Round(a / 90f) * 90f)) < 8f) continue;
                    IntVec3 c = At(p, a, r); Most(p, bench, c.x, c.z, 0.9f);
                }
            float R = 38f;
            for (float a = 0f; a < 360f; a += 360f / (2f * Mathf.PI * R / 3.2f))
            {
                if (Mathf.Abs(Mathf.DeltaAngle(a, Mathf.Round(a / 90f) * 90f)) < 6f) continue;            // the four ways in
                IntVec3 c = At(p, a, R);
                p.Disc(p.V(c), 1.5f, delegate(IntVec3 d) { if (!p.Solid(d)) p.Floor(d, p.hi); });          // the straw spilled under it
                Put(p, cage, c.x, c.z);
                IntVec3 f = At(p, a, R - 3f);
                float roll = Rand.Value;
                if (roll < 0.2f) Put(p, bale, f.x, f.z); else if (roll < 0.32f) Put(p, trough, f.x, f.z);
            }
            // the naphtha flares on their poles just outside the cages (round 32 of the perfect cesspit), flaring at night
            for (float a = 15f; a < 360f; a += 30f) { IntVec3 c = At(p, a, R + 4f); Put(p, F("NaphthaFlare"), c.x, c.z); }
            // the living vans, north, and the showmen's camp among them: the cook fire, benches round it, the feed barrows
            for (float a = -55f; a <= 55f; a += 11f) PutBig(p, wagon, At(p, a + Rand.Range(-2f, 2f), 56f + Rand.Range(-2f, 2f)));
            IntVec3 camp = At(p, 0f, 48f);
            Put(p, F("CookFire"), camp.x, camp.z);
            for (float a = 0f; a < 360f; a += 60f) { IntVec3 c = (p.V(camp) + Vector3Utility.FromAngleFlat(a) * 3.5f).ToIntVec3(); Most(p, bench, c.x, c.z, 0.8f); }
            foreach (float a in new[] { 40f, 140f, 220f, 320f }) { IntVec3 c = At(p, a, R + 7f); Put(p, F("FeedBarrow"), c.x, c.z); }
            // the feed store, north-west
            CellRect store = new CellRect(p.mid.x - 74, p.mid.z + 46, 22, 14);
            Walls(p, store, p.lo);
            Gap(p, new IntVec3(store.maxX, 0, store.CenterCell.z), false, 3);
            for (int x = store.minX + 2; x <= store.maxX - 3; x += 2) for (int z = store.minZ + 2; z <= store.maxZ - 2; z += 3) Most(p, bale, x, z, 0.85f);
            // the paddock, west: a rail of posts round trodden ground, troughs along one side
            CellRect pad = new CellRect(p.mid.x - 92, p.mid.z - 24, 30, 40);
            Fill(p, pad, p.lo);
            foreach (IntVec3 c in pad.EdgeCells) if ((c.x + c.z) % 3 == 0 && !(c.x == pad.maxX && Mathf.Abs(c.z - pad.CenterCell.z) < 3)) Post(p, c);
            for (int z = pad.minZ + 4; z <= pad.maxZ - 4; z += 6) Put(p, trough, pad.minX + 2, z);
            for (int k = 0; k < 6; k++) Put(p, bale, Rand.Range(pad.minX + 4, pad.maxX - 3), Rand.Range(pad.minZ + 3, pad.maxZ - 2));
            // the tethering line, east: a long row of posts, a trough and a bale at every other one
            for (int z = p.mid.z - 36; z <= p.mid.z + 36; z += 4)
            {
                Post(p, new IntVec3(p.mid.x + 66, 0, z));
                if ((z / 4) % 2 == 0) { Put(p, trough, p.mid.x + 63, z); Put(p, bale, p.mid.x + 69, z); }
            }
            // wagons left further out where the sea put them down
            for (int k = 0; k < 12; k++) PutBig(p, Chance(0.6f) ? cage : wagon, At(p, Rand.Range(100f, 300f), Rand.Range(70f, 100f)));
            // the way in
            for (int z = 4; z < p.mid.z - R + 2; z++) for (int k = -2; k <= 2; k++) p.Floor(new IntVec3(p.mid.x + k, 0, z), p.hi);
            int gz = p.mid.z - (int)R - 10;
            Put(p, F("TicketBooth"), p.mid.x - 6, gz); Put(p, F("TicketBooth"), p.mid.x + 6, gz);
            Post(p, new IntVec3(p.mid.x - 4, 0, gz + 3)); Post(p, new IntVec3(p.mid.x + 4, 0, gz + 3));
            // (round 86) the show was pitched on a common among farms: the ring, the vans, the paddock and the tethering line
            // kept, the way in running on south, and the hedged fields round about (the wagons the sea put down left where
            // they lie, in the fields)
            V_Around(p, new List<CellRect> { Span(p.mid.x - 93, gz - 2, p.mid.x + 71, p.mid.z + 61) }, new List<CellRect> { Span(p.mid.x - 2, 4, p.mid.x + 2, gz) });
            ClearDoors(p);
            Unshut(p);
            // (round 406) the common was bare between the cages and the vans and out to the hedges: the crowd's litter
            // where it stood to look, between the benches and the cages and round the showmen's cook fire; and out on the
            // common beyond the cages, and thickest in the paddock's trodden ground, the elephant's tracks, walked to the ring
            // and back; on the common's own floor only, never in the feed store or on the paddock's rail, nor beside
            // anything standing; laid last, so nothing moves
            ThingDef shells = F("PeanutShells"), prints = F("ElephantTracks");
            CellRect common = Span(p.mid.x - 93, gz - 2, p.mid.x + 71, p.mid.z + 61);
            for (int z = common.minZ + 2; z < common.maxZ - 1; z += 5)
                for (int x = common.minX + 2; x < common.maxX - 1; x += 5)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || store.ExpandedBy(1).Contains(c)) continue;
                    bool inPad = pad.Contains(c);
                    if (!inPad && pad.ExpandedBy(1).Contains(c)) continue;                                // not on the rail
                    TerrainDef t = c.GetTerrain(p.map);
                    if (t != p.main && t != p.hi && t != p.lo) continue;
                    float r = (p.V(c) - p.MidV).magnitude;
                    if (r < 27f) continue;
                    bool crowd = !inPad && (r < R - 2f || c.InHorDistOf(camp, 7f));
                    if (!crowd && r < R + 6f) continue;                                                  // under the cages and their flares
                    if (crowd && t == p.lo) continue;
                    ThingDef what = crowd ? shells : prints;
                    if (what == null || !Chance(crowd ? 0.55f : inPad ? 0.5f : 0.38f)) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 n = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!p.In(n) || n.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 466) still bare: the ring itself, round the middle, where the riders went round and shook the spangles
            // off their costumes into the sawdust; the way in, south of the common, where the crowd coming in dropped the
            // show's handbills; and the lane east of the tethering line, where the muck was forked out from under the
            // beasts. Never beside anything standing
            ThingDef billD = F("Handbills"), muckD = F("MuckHeaps"), spangD = F("Spangles");
            for (int sx = 8; billD != null && muckD != null && spangD != null && sx < p.map.Size.x - 7; sx += 6)
                for (int sz = 8; sz < p.map.Size.z - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    float r = (p.V(c) - p.MidV).magnitude;
                    ThingDef what;
                    if (r < 17f) { what = spangD; if (!Chance(0.7f)) continue; }                                    // the ring
                    else if (c.z < gz - 3 && Mathf.Abs(c.x - p.mid.x) <= 24) { what = billD; if (!Chance(0.45f)) continue; }   // the way in
                    else if (c.x > p.mid.x + 71 && c.x < p.mid.x + 92 && c.z > gz && c.z < p.mid.z + 62) { what = muckD; if (!Chance(0.45f)) continue; }   // the east lane
                    else continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            p.Rim(4f);
        }
    }
}
