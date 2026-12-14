using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Noise;

// THE PLACES, batch D: the watermill, the pottery, the ropewalk, the apiary and the canal lock, each laid out as its
// description says (PitPlaces.cs has the helpers). Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // a floor over every cell with c.x in [x0, x1] and c.z in [z0, z1], skipping the middle
        static void D_Floor(PitPlan p, int x0, int z0, int x1, int z1, TerrainDef t) { Fill(p, Span(x0, z0, x1, z1), t); }
        // open ground outside: the place's own floor, drifts of the high floor, only the odd hollow of the low one (the
        // ordinary noise floor's big low patches read as water, and these places have real water courses of their own)
        static void D_Ground(PitPlan p)
        {
            Perlin n = new Perlin(0.045, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            foreach (IntVec3 c in p.map.AllCells)
            {
                float v = (float)n.GetValue(c.x, 0, c.z);
                p.Floor(c, v > 0.4f ? p.hi : v < -0.72f ? p.lo : p.main);
            }
        }
        // the ring of cells between r0 and r1 round c
        static void D_Band(PitPlan p, Vector3 c, float r0, float r1, TerrainDef t)
        {
            p.Disc(c, r1, delegate(IntVec3 q) { if ((p.V(q) - c).magnitude > r0 && !p.Solid(q) && !p.Middle(q)) p.Floor(q, t); });
        }

        // THE DROWNED WATERMILL. "A watermill on a river that is not there any more, sunk whole: its wheel still turning
        // slowly in the dark on no water at all, a dry millrace, a pair of millstones on the stone floor with the hopper
        // over them, a sack hoist, flagstones white with old meal, and against the wall a stack of sacks, each with a name
        // on its tag, brought in and never collected."
        //  - the river, a dry bed of silt and boulders across the layer below the mill, the cart track crossing it by a
        //    stone bridge to the mill's loading door;
        //  - the mill house round the hole, on its flagstones: on the west the hurst, the raised timber floor round the
        //    great spur wheel, with four pairs of millstones (PitMill's) round it and a meal ark by each; the sack hoist by
        //    the loading door; sacks stacked deep along the east and north walls; the miller's office in the corner;
        //  - outside the west wall the wheel in its stone pit, the headrace coming down to it from the dry millpond, the
        //    tailrace going on down to the river;
        //  - on the east the miller's house: the kitchen with its kneading trough and dresser, the parlour.
        static void MillLayout(PitPlan p)
        {
            p.ownExtras = true;
            D_Ground(p);
            int cx = p.mid.x, cz = p.mid.z;
            CellRect mill = Span(cx - 24, cz - 16, cx + 24, cz + 18);
            // the river
            int below = Mathf.Min(46, p.H / 2 - 20);
            int[] river = new int[p.W];
            for (int x = 0; x < p.W; x++)
            {
                int rz = cz - below + Mathf.RoundToInt(Mathf.Sin(x * 0.03f) * 5f);
                river[x] = rz;
                for (int k = -9; k <= 9; k++)
                {
                    IntVec3 c = new IntVec3(x, 0, rz + k);
                    if (!c.InBounds(p.map)) continue;
                    p.Floor(c, Mathf.Abs(k) >= 8 ? p.hi : p.lo);
                    if (Mathf.Abs(k) < 7 && Chance(0.006f)) p.Rock(c);                  // a boulder left in the bed
                }
            }
            // the wheel pit and the races, outside the west wall
            int wx = mill.minX - 2, pondZ = mill.maxZ + 36;
            for (int z = river[wx] + 7; z <= pondZ; z++) for (int k = -1; k <= 1; k++) p.Floor(new IntVec3(wx + k, 0, z), p.lo);
            VWall(p, wx - 2, mill.minZ - 6, mill.maxZ + 14);
            VWall(p, wx + 2, mill.maxZ, mill.maxZ + 14);
            VWall(p, wx + 2, mill.minZ - 6, mill.minZ);
            Vector3 pond = new Vector3(wx - 4.5f, 0f, pondZ + 13.5f);
            p.Disc(pond, 15f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, p.lo); });
            D_Band(p, pond, 15f, 17.5f, p.hi);
            Strip(p, pond, new Vector3(2f, 0f, pond.z + 6f), 4f, p.lo);                     // the leat it was fed by
            for (int k = 0; k < 6; k++) Post(p, (pond + Vector3Utility.FromAngleFlat(k * 60f + 30f) * 16.2f).ToIntVec3());   // old stakes round the bank
            // the track and the bridge
            int tx = cx + 8;
            Strip(p, new Vector3(tx + 0.5f, 0f, mill.minZ), new Vector3(tx + 0.5f, 0f, 1f), 5f, p.hi);
            for (int z = river[tx] - 9; z <= river[tx] + 9; z++) { p.Wall(new IntVec3(tx - 3, 0, z)); p.Wall(new IntVec3(tx + 3, 0, z)); }
            D_Floor(p, cx - 2, mill.minZ - 10, cx + 20, mill.minZ - 1, p.hi);                // the yard before the loading door
            // the mill house
            Walls(p, mill, p.main);
            CellRect house = Span(mill.maxX, cz - 14, mill.maxX + 22, cz + 4);
            Walls(p, house, p.hi);
            Gap(p, new IntVec3(tx, 0, mill.minZ), true, 5);                                    // the loading door
            Gap(p, new IntVec3(mill.maxX, 0, cz - 6), false, 3);                              // through to the house
            Gap(p, new IntVec3(mill.minX, 0, cz + 12), false, 1);                             // the little door to the wheel pit
            ThingDef stones = F(PitMill.StonesDef), ark = F("MealArk"), sacks = F("GrainSacks");
            IntVec3 spur = new IntVec3(mill.minX + 9, 0, cz + 2);
            D_Floor(p, spur.x - 8, spur.z - 9, spur.x + 8, spur.z + 9, p.hi);                // the hurst
            PutBig(p, F("SpurWheel"), spur);
            int[,] at = { { 0, 5 }, { 0, -5 }, { -5, 0 }, { 5, 0 } };
            for (int i = 0; i < 4; i++)
            {
                Put(p, stones, spur.x + at[i, 0], spur.z + at[i, 1]);
                if (i != 3) Put(p, ark, spur.x + at[i, 0] + (at[i, 1] == 0 ? 0 : 2), spur.z + at[i, 1] + (at[i, 1] == 0 ? -2 : 0));
            }
            PutBig(p, F("MillWheel"), new IntVec3(wx, 0, cz + 2));
            Put(p, F("SackHoist"), tx + 3, mill.minZ + 4);
            for (int x = cx - 18; x <= tx - 5; x += 3) Most(p, ark, x, mill.minZ + 1, 0.6f);
            // the sacks
            CellRect office = Span(cx + 12, cz + 8, mill.maxX, mill.maxZ);
            for (int z = mill.minZ + 2; z < office.minZ - 1; z++) { Most(p, sacks, mill.maxX - 1, z, 0.9f); Most(p, sacks, mill.maxX - 2, z, 0.55f); }
            for (int x = spur.x + 9; x < office.minX - 1; x++) { Most(p, sacks, x, mill.maxZ - 1, 0.9f); Most(p, sacks, x, mill.maxZ - 2, 0.5f); }
            Walls(p, office, null);
            Gap(p, new IntVec3(office.minX + 4, 0, office.minZ), true, 1);
            Put(p, F("LedgerDesk"), office.CenterCell.x + 1, office.maxZ - 2);
            Most(p, sacks, office.maxX - 1, office.minZ + 2, 0.8f); Most(p, sacks, office.maxX - 1, office.minZ + 3, 0.8f);
            // the miller's house: the kitchen through the door from the mill, the parlour beyond
            int split = house.minX + 11;
            VWall(p, split, house.minZ, house.maxZ);
            Gap(p, new IntVec3(split, 0, house.CenterCell.z + 3), false, 1);
            Gap(p, new IntVec3(house.maxX - 5, 0, house.minZ), true, 3);
            Put(p, F("KneadingTrough"), house.minX + 5, house.maxZ - 2);
            Put(p, F("RecipeShelf"), house.minX + 2, house.maxZ - 1); Put(p, F("RecipeShelf"), house.minX + 8, house.maxZ - 1);
            Put(p, F("Bench"), house.minX + 5, house.minZ + 4);
            Put(p, F("Bench"), house.maxX - 4, house.maxZ - 3); Put(p, F("Nightstand"), house.maxX - 1, house.maxZ - 1);
            // the granary across the yard, where the farms' sacks waited their turn
            CellRect gran = Span(mill.maxX + 30, cz + 12, mill.maxX + 58, cz + 40);
            Walls(p, gran, p.main);
            Gap(p, new IntVec3(gran.minX, 0, gran.minZ + 6), false, 3);
            for (int x = gran.minX + 3; x <= gran.maxX - 2; x += 3)
                for (int z = gran.minZ + 2; z <= gran.maxZ - 2; z++) if (Mathf.Abs(z - gran.minZ - 6) > 2) Most(p, sacks, x, z, 0.8f);
            // the stable and the cart shed, open along its front, north of the mill
            CellRect stable = Span(mill.minX + 16, mill.maxZ + 6, mill.maxX + 4, mill.maxZ + 20);
            Walls(p, stable, p.hi);
            for (int x = stable.minX + 3; x < stable.maxX - 14; x += 5) Gap(p, new IntVec3(x, 0, stable.minZ), true, 3);
            VWall(p, stable.maxX - 14, stable.minZ, stable.maxZ);
            for (int x = stable.maxX - 13; x < stable.maxX; x++) p.Clear(new IntVec3(x, 0, stable.minZ));   // the cart shed's open front
            for (int x = stable.minX + 3; x < stable.maxX - 15; x += 5) Put(p, F("WaterTrough"), x, stable.maxZ - 1);
            for (int x = stable.minX + 5; x < stable.maxX - 15; x += 5) Post(p, new IntVec3(x, 0, stable.maxZ - 4));
            Put(p, sacks, stable.maxX - 2, stable.maxZ - 1); Put(p, sacks, stable.maxX - 3, stable.maxZ - 1);
            // the miller's garden behind the house
            CellRect veg = Span(house.minX + 2, house.minZ - 20, house.maxX + 10, house.minZ - 4);
            Fill(p, veg, p.lo);
            for (int z = veg.minZ + 2; z < veg.maxZ; z += 4) for (int x = veg.minX; x <= veg.maxX; x++) p.Floor(new IntVec3(x, 0, z), p.main);
            R3_MillCountry(p, river, tx, mill, house, gran, wx, pondZ);                      // the country round it (PitPlaces4.cs)
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            // (round 392) the mill yard round the buildings, kept clear by the country: the millstones that wore out, thrown
            // down in the grass, and the weeds of the corn come up where the sacks were shaken out
            ThingDef spent = F("SpentMillstones"), weeds = F("MillMeadow");
            CellRect yardAll = Span(wx - 24, mill.minZ - 12, gran.maxX + 4, Mathf.Max(gran.maxZ, pondZ + 32) + 3);
            CellRect[] built = { mill.ExpandedBy(2), house.ExpandedBy(2), gran.ExpandedBy(2), stable.ExpandedBy(2), veg.ExpandedBy(1), office };
            for (int gx = 4; gx < p.map.Size.x - 4; gx += 6)
                for (int gz = 4; gz < p.map.Size.z - 4; gz += 6)
                {
                    IntVec3 c = new IntVec3(gx + Rand.RangeInclusive(-2, 2), 0, gz + Rand.RangeInclusive(-2, 2));
                    if (!yardAll.Contains(c) || !p.In(c) || p.Solid(c) || c.GetEdifice(p.map) != null || p.Middle(c)) continue;
                    bool inside = false;
                    for (int k = 0; k < built.Length; k++) if (built[k].Contains(c)) { inside = true; break; }
                    if (inside || (p.V(c) - pond).magnitude < 19f || Mathf.Abs(c.x - tx) <= 4 && c.z < mill.minZ || Mathf.Abs(c.x - wx) <= 3 || c.z <= river[c.x] + 10) continue;
                    ThingDef d = Chance(0.22f) ? spent : weeds;
                    if (d == null || !Chance(d == spent ? 0.9f : 0.6f)) continue;
                    if (!G_Room(p, d, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, d, c.x, c.z);
                }
            // (round 469) the dry millpond, its leat and the miller's garden were bare, kept clear of the yard's scatter:
            // on the bed of the pond the swan mussels left when it went; in the leat and down the headrace the miller's
            // wicker eel traps, left where they were set; in the garden's rows the cabbages and leeks gone to seed. Never
            // by the hole or beside anything standing
            ThingDef musD = F("PondMussels"), trapD = F("EelTraps"), seedD = F("GoneToSeed");
            CellRect leat = Span(0, pondZ + 4, wx, pondZ + 24);
            for (int sx = 8; musD != null && trapD != null && seedD != null && sx < p.map.Size.x - 7; sx += 6)
                for (int sz = 8; sz < p.map.Size.z - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    float pd = (p.V(c) - pond).magnitude;
                    ThingDef what;
                    if (pd < 13.5f) { what = musD; if (!Chance(0.6f)) continue; }
                    else if (pd > 18f && (leat.Contains(c) || Mathf.Abs(c.x - wx) <= 1 && c.z > mill.maxZ + 14 && c.z < pondZ)) { what = trapD; if (!Chance(0.5f)) continue; }
                    else if (veg.Contains(c)) { what = seedD; if (!Chance(0.6f)) continue; }
                    else continue;
                    bool ok = true;
                    for (int ox = -1; ox <= 1 && ok; ox++)
                        for (int oz = -1; oz <= 1 && ok; oz++)
                        {
                            IntVec3 q = c + new IntVec3(ox, 0, oz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 525) still bare: the leat west of the pond between the eel traps, the track south over the bridge, and
            // the open ground between the yard and the country's fields. In the leat the watercress that took it over when
            // the water stopped; along the track the grain shaken off the carts on the way to the mill; out on the bare
            // ground the cowslips. Not on the river's bed, by the hole, or beside anything standing
            ThingDef cressD = F("Watercress"), grainD = F("SpiltGrain"), slipD = F("Cowslips");
            for (int sx = 7; cressD != null && grainD != null && slipD != null && sx < p.map.Size.x - 6; sx += 4)
                for (int sz = 7; sz < p.map.Size.z - 6; sz += 4)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-1, 1), 0, sz + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f) || Mathf.Abs(c.z - river[c.x]) <= 9) continue;
                    bool inBuilt = false;
                    for (int k = 0; k < built.Length; k++) if (built[k].Contains(c)) { inBuilt = true; break; }
                    if (inBuilt || (p.V(c) - pond).magnitude < 17f) continue;
                    int near = 0;
                    for (int dx = -4; dx <= 4; dx++)
                        for (int dz = -4; dz <= 4; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (q.InBounds(p.map) && q.GetEdifice(p.map) != null) near++;
                        }
                    ThingDef what;
                    if (leat.Contains(c)) { if (near >= 3 || !Chance(0.55f)) continue; what = cressD; }
                    else if (Mathf.Abs(c.x - tx) <= 3 && c.z < mill.minZ - 10) { if (near >= 3 || !Chance(0.5f)) continue; what = grainD; }
                    else if (near == 0) { if (!Chance(0.6f)) continue; what = slipD; }
                    else continue;
                    bool ok = true;
                    for (int ox = -1; ox <= 1 && ok; ox++)
                        for (int oz = -1; oz <= 1 && ok; oz++)
                        {
                            IntVec3 q = c + new IntVec3(ox, 0, oz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // THE DROWNED POTTERY. "A country pottery sunk whole: a great bottle kiln, cold, its door bricked up for a firing
        // that never came, kick wheels with a pot still standing on each, drying racks of greenware, a slip tank, a clay
        // store, and along the shelves rows of pots made to order and never fired, each with a name scratched into its
        // foot." A walled works round a cobbled yard, the hole in the middle of it, the gate on the south:
        //  - north of the yard the great bottle kiln: the round brick hovel, and inside it the oven, its door bricked up
        //    but for a gap where bricks have fallen, cold ash and stacked saggars inside, the fire mouths round it
        //    (PitPottery's kiln at the oven door and the hovel door);
        //  - west the throwing house: kick wheels under the windows, wedging benches, the clay for the day;
        //  - east the drying house: rack after rack of greenware set out to stiffen;
        //  - north-west the slip house with its sunk tanks; north-east the clay store, an open shed of heaps;
        //  - along the south the ware room (shelves of pots made to order, never fired, in long rows) and the saggar
        //    house, and the gate office by the gate.
        static void PotteryLayout(PitPlan p)
        {
            p.ownExtras = true;
            D_Ground(p);
            int cx = p.mid.x, cz = p.mid.z;
            CellRect works = Span(cx - 70, cz - 58, cx + 70, cz + 64);
            foreach (IntVec3 c in works.EdgeCells) p.Wall(c);
            Fill(p, works.ContractedBy(1), p.hi);
            Gap(p, new IntVec3(cx, 0, works.minZ), true, 7);
            Gap(p, new IntVec3(cx + 40, 0, works.maxZ), true, 3);
            Gap(p, new IntVec3(works.minX, 0, cz - 18), false, 3); Gap(p, new IntVec3(works.maxX, 0, cz - 18), false, 3);   // the side gates to the lanes
            Strip(p, new Vector3(cx + 0.5f, 0f, works.minZ), new Vector3(cx + 0.5f, 0f, 1f), 5f, p.hi);
            ThingDef kiln = F(PitPottery.KilnDef), saggar = F("SaggarStack"), wheel = F("KickWheel"), wedge = F("WedgingBench"), heap = F("ClayHeap"),
                rack = F("GreenwareRack"), pots = F("UnfiredPots");
            // the bottle kiln
            Vector3 k = new Vector3(cx + 0.5f, 0f, cz + 36.5f);
            p.Disc(k, 16f, delegate(IntVec3 c) { p.Floor(c, p.main); });
            RoundRoom(p, k, 16f, new float[] { 180f }, 3f);
            p.Disc(k, 8.5f, delegate(IntVec3 c) { p.Floor(c, p.lo); });
            RoundRoom(p, k, 9f, new float[] { 180f }, 1.6f);
            for (int a = 0; a < 360; a += 40) if (Mathf.Abs(Mathf.DeltaAngle(a, 180f)) > 25f) Pad(p, k + Vector3Utility.FromAngleFlat(a) * 10.6f, 1.2f, p.lo);   // the fire mouths
            for (int a = 0; a < 360; a += 40)
                if (Mathf.Abs(Mathf.DeltaAngle(a, 180f)) > 25f) { IntVec3 c = (k + Vector3Utility.FromAngleFlat(a) * 10.6f).ToIntVec3(); Put(p, F("Firemouth"), c.x, c.z); }   // (round 46) glowing at night
            foreach (float r in new[] { 2.2f, 4.4f, 6.6f })
                for (float a = 0f; a < 360f; a += 360f / Mathf.Max(4f, r * 2.2f))
                    if (Mathf.Abs(Mathf.DeltaAngle(a, 180f)) > 22f) { IntVec3 c = (k + Vector3Utility.FromAngleFlat(a) * r).ToIntVec3(); Put(p, saggar, c.x, c.z); }
            Put(p, kiln, cx + 3, cz + 25);
            Put(p, kiln, cx + 4, cz + 18);
            for (int a = 200; a < 340; a += 18) { IntVec3 c = (k + Vector3Utility.FromAngleFlat(a) * 18.5f).ToIntVec3(); Most(p, saggar, c.x, c.z, 0.7f); }
            // the clay pit beyond the back gate, dug out of the hill, the spoil heaped round it
            Vector3 pit = new Vector3(cx + 40.5f, 0f, works.maxZ + 30.5f);
            Strip(p, new Vector3(cx + 40.5f, 0f, works.maxZ), pit, 3f, p.hi);
            for (int i = 0; i < 5; i++) p.Disc(pit + new Vector3(Rand.Range(-16f, 16f), 0f, Rand.Range(-6f, 8f)), Rand.Range(6f, 10f), delegate(IntVec3 c) { if (c.z > works.maxZ + 6 && !p.Solid(c)) p.Floor(c, p.lo); });
            for (int i = 0; i < 7; i++) { Vector3 h = pit + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(20f, 26f); if (h.z > works.maxZ + 3) Pad(p, h, Rand.Range(2f, 3.5f), p.hi); }
            for (int i = 0; i < 6; i++) { IntVec3 c = (pit + new Vector3(Rand.Range(-14f, 14f), 0f, Rand.Range(-4f, 8f))).ToIntVec3(); Put(p, heap, c.x, c.z); }
            // the throwing house
            CellRect thr = Span(cx - 68, cz - 12, cx - 30, cz + 26);
            Walls(p, thr, p.main);
            Gap(p, new IntVec3(thr.maxX, 0, cz + 10), false, 3); Gap(p, new IntVec3(thr.maxX, 0, cz - 4), false, 3);
            for (int z = thr.minZ + 3; z <= thr.maxZ - 3; z += 4) { Put(p, wheel, thr.minX + 2, z); Most(p, wheel, thr.minX + 8, z, 0.8f); }
            for (int x = thr.minX + 13; x <= thr.maxX - 4; x += 4) Most(p, wedge, x, thr.maxZ - 1, 0.85f);
            Put(p, heap, thr.maxX - 5, thr.minZ + 2); Put(p, heap, thr.maxX - 9, thr.minZ + 2);
            for (int x = thr.minX + 13; x <= thr.maxX - 13; x += 2) Most(p, pots, x, thr.minZ + 1, 0.8f);
            // the drying house
            CellRect dry = Span(cx + 30, cz - 12, cx + 68, cz + 26);
            Walls(p, dry, p.main);
            Gap(p, new IntVec3(dry.minX, 0, cz + 10), false, 3); Gap(p, new IntVec3(dry.minX, 0, cz - 4), false, 3);
            for (int x = dry.minX + 4; x <= dry.maxX - 2; x += 3)
                for (int z = dry.minZ + 2; z <= dry.maxZ - 2; z++)
                    if (Mathf.Abs(z - dry.CenterCell.z) > 1) Most(p, rack, x, z, 0.92f);
            for (int z = cz - 8; z <= cz + 20; z += 7) Most(p, rack, dry.minX - 3, z, 0.6f);              // ware boards carried out into the yard
            // the slip house
            CellRect slip = Span(cx - 68, cz + 30, cx - 30, cz + 60);
            Walls(p, slip, p.main);
            Gap(p, new IntVec3(slip.maxX, 0, cz + 42), false, 3);
            for (int x = slip.minX + 4; x <= slip.maxX - 6; x += 6) { PutBig(p, F("SlipTank"), new IntVec3(x, 0, cz + 41)); PutBig(p, F("SlipTank"), new IntVec3(x, 0, cz + 50)); }
            for (int x = slip.minX + 3; x <= slip.maxX - 3; x += 5) Most(p, heap, x, slip.maxZ - 1, 0.7f);
            // the clay store: an open shed, its back and end walls, posts along the open sides
            CellRect store = Span(cx + 30, cz + 30, cx + 68, cz + 60);
            Fill(p, store, p.lo);
            HWall(p, store.minX, store.maxX, store.maxZ); VWall(p, store.maxX, store.minZ, store.maxZ);
            for (int x = store.minX; x < store.maxX; x += 6) Post(p, new IntVec3(x, 0, store.minZ));
            for (int z = store.minZ + 6; z < store.maxZ; z += 6) Post(p, new IntVec3(store.minX, 0, z));
            for (int x = store.minX + 3; x <= store.maxX - 3; x += 4) for (int z = store.minZ + 3; z <= store.maxZ - 2; z += 5) Most(p, heap, x, z, 0.8f);
            // the ware room
            CellRect ware = Span(cx - 60, cz - 54, cx - 14, cz - 22);
            Walls(p, ware, p.main);
            Gap(p, new IntVec3(ware.CenterCell.x, 0, ware.maxZ), true, 3);
            for (int z = ware.minZ + 2; z <= ware.maxZ - 4; z += 3)
                for (int x = ware.minX + 2; x <= ware.maxX - 2; x++)
                    if (Mathf.Abs(x - ware.CenterCell.x) > 1) Most(p, pots, x, z, 0.95f);
            // the saggar house
            CellRect sag = Span(cx + 14, cz - 54, cx + 60, cz - 22);
            Walls(p, sag, p.main);
            Gap(p, new IntVec3(sag.CenterCell.x, 0, sag.maxZ), true, 3);
            for (int x = sag.minX + 3; x <= sag.maxX - 3; x += 3)
                for (int z = sag.minZ + 2; z <= sag.CenterCell.z; z += 3) Most(p, saggar, x, z, 0.85f);
            for (int x = sag.minX + 4; x <= sag.maxX - 4; x += 5) Most(p, wedge, x, sag.maxZ - 3, 0.8f);
            Put(p, heap, sag.maxX - 2, sag.maxZ - 2);
            // (round 31 of the perfect cesspit) the yard, which was bare cobbles: the water troughs by the throwing
            // house, the dray loaded with crates by the gate, ware boards of pots set out in the sun along the ware room,
            // benches against the drying house where the throwers ate their dinners
            Put(p, F("WaterTrough"), cx - 22, cz - 1); Put(p, F("WaterTrough"), cx - 22, cz + 9);
            PutBig(p, F("Dray"), new IntVec3(cx + 12, 0, works.minZ + 8));
            for (int x = ware.minX + 2; x <= ware.maxX - 2; x += 3) Most(p, rack, x, ware.maxZ + 3, 0.7f);
            for (int z = cz - 16; z <= cz + 22; z += 6) Most(p, F("Bench"), dry.minX - 1, z, 0.6f);
            // the gate office
            CellRect gate = Span(cx + 5, works.minZ, cx + 13, works.minZ + 8);
            Walls(p, gate, p.main);
            Gap(p, new IntVec3(gate.minX, 0, gate.CenterCell.z), false, 1);
            Put(p, F("LedgerDesk"), gate.CenterCell.x + 1, gate.maxZ - 1);
            // (round 84) the pottery stands in its country: the lanes from the side gates, and hedged fields round about
            Strip(p, new Vector3(works.minX, 0f, cz - 17.5f), new Vector3(1f, 0f, cz - 17.5f), 3f, p.hi);
            Strip(p, new Vector3(works.maxX, 0f, cz - 17.5f), new Vector3(p.W - 2f, 0f, cz - 17.5f), 3f, p.hi);
            V_Around(p, new List<CellRect> { works, Span(cx + 10, works.maxZ, cx + 70, works.maxZ + 60) },
                new List<CellRect> { Span(cx - 3, 1, cx + 3, works.minZ), Span(1, cz - 20, works.minX, cz - 15), Span(works.maxX, cz - 20, p.W - 2, cz - 15) });
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            // (round 449) the cobbled yard was still a sixth bare: round the bottle kiln the waster heaps, pots that came out
            // wrong and were thrown down outside it; by the slip house and the clay store, slip slopped from the buckets
            // carried across and dried crazed, a barrow's track through it; and all over the yard, sherds broken underfoot.
            // After the rim, so the rim is as it was. Only in the yard, never in the houses or the kiln, near the middle,
            // or crowding what is down
            ThingDef wastersD = F("Wasters"), sherdsD = F("PotSherds"), slipD = F("SlipSplashes");
            CellRect yard = works.ContractedBy(1);
            CellRect[] houses = { thr, dry, slip, store, ware, sag, gate };
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    if (!works.Contains(c))
                    {
                        // out in the lanes and fields, where the yard's sweepings were carted and spread: a sherd here and there
                        if (c.GetTerrain(p.map) != p.main || !Chance(0.14f)) continue;
                        bool clear = true;
                        for (int dx = -1; dx <= 1 && clear; dx++)
                            for (int dz = -1; dz <= 1 && clear; dz++)
                            {
                                IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                                if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) clear = false;
                            }
                        if (clear && G_Room(p, sherdsD, c, 0) && G_Joined(p, c, 60)) Put(p, sherdsD, c.x, c.z);
                        continue;
                    }
                    if (!yard.Contains(c) || c.GetTerrain(p.map) != p.hi) continue;
                    float dk = (p.V(c) - k).magnitude;
                    if (dk < 18.5f) continue;                                                     // the hovel and its saggars
                    bool inside = false;
                    for (int h = 0; h < houses.Length && !inside; h++) if (houses[h].ExpandedBy(1).Contains(c)) inside = true;
                    if (inside) continue;
                    bool bySlip = slip.ExpandedBy(14).Contains(c) || store.ExpandedBy(14).Contains(c);
                    ThingDef what = null;
                    if (dk < 30f && Chance(0.5f)) what = wastersD;
                    else if (bySlip && Chance(0.45f)) what = slipD;
                    else if (Chance(0.24f)) what = sherdsD;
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
            // (round 480) still a tenth bare: the clay pit's floor, the throwing house between the wheels, the fields
            // round about and the yard round the hole. In the clay pit the face cut back in steps by the spade, water
            // lying in the cuts; under the wheels the curls of clay turned off the pots; molehills in the fields; and
            // across the yard round the hole, boot prints in red clay walked from the pit to the kiln
            ThingDef digD = F("ClayDiggings"), curlsD = F("TrimmingCurls"), moleD = F("Molehills"), printsD = F("ClayFootprints");
            CellRect wheels = thr.ContractedBy(2);
            for (int z = 9; z < p.H - 8; z += 5)
                for (int x = 9; x < p.W - 8; x += 5)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    TerrainDef t = c.GetTerrain(p.map);
                    ThingDef what = null;
                    if (!works.Contains(c))
                    {
                        if (c.z > works.maxZ + 6 && t == p.lo) { if (Chance(0.5f)) what = digD; }
                        else if (t == p.main && Chance(0.16f)) what = moleD;
                    }
                    else if (wheels.Contains(c)) { if (t == p.main && Chance(0.55f)) what = curlsD; }
                    else if (yard.Contains(c) && t == p.hi)
                    {
                        bool inside = false;
                        for (int h = 0; h < houses.Length && !inside; h++) if (houses[h].ExpandedBy(1).Contains(c)) inside = true;
                        if (!inside && c.InHorDistOf(p.mid, p.keep + 20f) && Chance(0.55f)) what = printsD;
                    }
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

        // THE DROWNED ROPEWALK. "The long low shed running away into the dark a quarter of a mile, the big spinning wheel
        // at the top, the hooks of the jack, hemp in hanks, the tar kettle gone cold, and along the wall on wooden pegs a
        // row of coils of new rope made to order and never collected, each with a brown paper tag."
        //  - the shed, the whole width of the layer, its great door onto the yard where the hole is: three walks down its
        //    length, each with its wheel and its jack at the top, its yarns lying along it over the stake heads as far as
        //    they got, and the top and sledge stopped where it stopped; roof posts between the walks; the rope pegs
        //    (PitRopewalk's) all along the north wall; hemp at the top end, finished hawsers at the bottom;
        //  - south of the yard the open walk, stakes in a line the width of the layer, and beyond it the tar house (the
        //    coppers), the hackling house (hemp in hanks), the rope store (hawsers coiled down) and the counting house;
        //  - north, behind the shed, the lane and the ropemakers' cottages.
        static void RopewalkLayout(PitPlan p)
        {
            p.ownExtras = true;
            D_Ground(p);
            int cx = p.mid.x, cz = p.mid.z;
            int x0 = 10, x1 = p.W - 11;
            ThingDef stake = F("RopeStake"), hemp = F("HempHanks"), coil = F("HawserCoil"), pegs = F(PitRopewalk.CoilDef);
            D_Floor(p, cx - 34, cz - 13, cx + 34, cz + 11, p.hi);                               // the yard
            // the open walk
            int oz = cz - 24;
            Strip(p, new Vector3(x0, 0f, oz + 0.5f), new Vector3(x1, 0f, oz + 0.5f), 3f, p.hi);
            for (int x = x0 + 10; x < x1 - 4; x += 14) Put(p, stake, x, oz);
            Put(p, F("RopeJack"), x0 + 4, oz);
            // the shed
            CellRect shed = Span(x0, cz + 12, x1, cz + 32);
            Walls(p, shed, p.main);
            Gap(p, new IntVec3(cx, 0, shed.minZ), true, 7);
            for (int x = x0 + 30; x < x1 - 20; x += 40) if (Mathf.Abs(x - cx) > 12) Gap(p, new IntVec3(x, 0, shed.minZ), true, 3);
            Gap(p, new IntVec3(x0, 0, cz + 22), false, 3); Gap(p, new IntVec3(x1, 0, cz + 22), false, 3);
            for (int x = x0 + 8; x < x1 - 8; x += 9) if (Chance(0.15f)) p.Clear(new IntVec3(x, 0, shed.maxZ));   // a window out
            int[] walks = { cz + 16, cz + 22, cz + 28 };
            for (int w = 0; w < walks.Length; w++)
            {
                int z = walks[w], end = x1 - 6 - Rand.Range(0, 70);
                for (int x = x0 + 6; x <= end; x++) p.Floor(new IntVec3(x, 0, z), p.hi);           // the yarns lying down the walk
                PutBig(p, F("RopeWheel"), new IntVec3(x0 + 3, 0, z));
                Put(p, F("RopeJack"), x0 + 8, z);
                for (int x = x0 + 18; x <= end - 4; x += 12) Put(p, stake, x, z);
                Put(p, F("LayingSledge"), end, z);
            }
            for (int x = x0 + 14; x < x1 - 4; x += 16) { Post(p, new IntVec3(x, 0, cz + 19)); Post(p, new IntVec3(x, 0, cz + 25)); }
            for (int x = x0 + 10; x < x1 - 6; x += 7) Most(p, pegs, x, shed.maxZ - 1, 0.9f);
            for (int x = x0 + 2; x <= x0 + 16; x += 2) Most(p, hemp, x, shed.minZ + 1, 0.85f);
            for (int x = x1 - 12; x <= x1 - 2; x += 3) for (int z = cz + 14; z <= cz + 30; z += 4) Most(p, coil, x, z, 0.6f);
            // the tar house, the hackling house, the rope store and the counting house
            CellRect tar = Span(cx - 74, cz - 64, cx - 46, cz - 38);
            Walls(p, tar, p.main);
            Gap(p, new IntVec3(tar.CenterCell.x, 0, tar.maxZ), true, 3);
            Put(p, F("TarCopper"), tar.CenterCell.x - 5, tar.CenterCell.z); Put(p, F("TarCopper"), tar.CenterCell.x + 5, tar.CenterCell.z);
            Put(p, hemp, tar.minX + 2, tar.minZ + 2); Put(p, hemp, tar.minX + 4, tar.minZ + 2); Put(p, coil, tar.maxX - 3, tar.minZ + 3);
            CellRect hack = Span(cx - 40, cz - 64, cx - 6, cz - 38);
            Walls(p, hack, p.main);
            Gap(p, new IntVec3(hack.CenterCell.x, 0, hack.maxZ), true, 3);
            Along(p, hemp, hack, 2, 0.8f);
            for (int x = hack.minX + 5; x <= hack.maxX - 5; x += 2) { Most(p, hemp, x, hack.CenterCell.z - 2, 0.8f); Most(p, hemp, x, hack.CenterCell.z + 3, 0.8f); }
            CellRect ropes = Span(cx + 6, cz - 64, cx + 52, cz - 38);
            Walls(p, ropes, p.main);
            Gap(p, new IntVec3(ropes.CenterCell.x, 0, ropes.maxZ), true, 3);
            for (int x = ropes.minX + 3; x <= ropes.maxX - 3; x += 3) for (int z = ropes.minZ + 3; z <= ropes.maxZ - 5; z += 3) Most(p, coil, x, z, 0.75f);
            for (int x = ropes.minX + 3; x <= ropes.maxX - 3; x += 6) Most(p, pegs, x, ropes.minZ + 1, 0.7f);
            CellRect count = Span(cx + 58, cz - 60, cx + 74, cz - 46);
            Walls(p, count, p.main);
            Gap(p, new IntVec3(count.CenterCell.x, 0, count.maxZ), true, 1);
            Put(p, F("LedgerDesk"), count.CenterCell.x, count.minZ + 3); Put(p, F("Bench"), count.minX + 3, count.maxZ - 2);
            // the lane and the cottages behind the shed
            int lz = shed.maxZ + 10;
            Strip(p, new Vector3(x0, 0f, lz + 0.5f), new Vector3(x1, 0f, lz + 0.5f), 3f, p.hi);
            for (int x = x0 + 20; x < x1 - 15; x += 26)
            {
                CellRect h = Span(x - 5, lz + 3, x + 5, lz + 11);
                Walls(p, h, p.main);
                Gap(p, new IntVec3(x, 0, h.minZ), true, 1);
                Put(p, F("RecipeShelf"), x - 3, h.maxZ - 1); Most(p, F("Bench"), x + 2, h.CenterCell.z, 0.8f); Most(p, F("Nightstand"), x + 4, h.maxZ - 1, 0.7f);
            }
            R3_RopewalkCountry(p, x0, x1, cz, lz);                                            // the gardens and the fields (PitPlaces4.cs)
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            // (round 446) the open ground was still a sixth bare: the cut ends of new rope thrown down wherever a rope was
            // trimmed, out on the ground and on the shed floor between the walks; drifts of combed-out tow blown round the
            // hackling house; and tar spilt round the tar house where the yarns were carried out dripping. Not on the
            // walks, inside the houses and cottages, in the middle or crowding anything. Laid after the rim, so that the rim
            // falls as it did (drawn before it, it shifted the rim and once closed both ends of the shed)
            ThingDef cutsD = F("RopeOffcuts"), towD = F("TowDrifts"), tarD = F("TarSpills");
            Vector3 tarAt = p.V(tar.CenterCell), hackAt = p.V(hack.CenterCell);
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f) || c.GetTerrain(p.map) != p.main) continue;
                    if (tar.ExpandedBy(1).Contains(c) || hack.ExpandedBy(1).Contains(c) || ropes.ExpandedBy(1).Contains(c) || count.ExpandedBy(1).Contains(c)) continue;
                    if (c.z > lz + 1) continue;                                                    // the cottages and fields behind the lane keep their own
                    float dTar = (p.V(c) - tarAt).magnitude, dHack = (p.V(c) - hackAt).magnitude;
                    ThingDef what = null;
                    if (dTar < 22f && Chance(0.5f)) what = tarD;
                    else if (dHack < 24f && Chance(0.5f)) what = towD;
                    else if (Chance(0.26f)) what = cutsD;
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
            // (round 473) the yard round the hole and the ground at either end of it are paved with the high floor, which the
            // scatter above leaves alone, and were bare (with worn patches of the main floor the scatter above only thinly
            // covers); and so was the ground past the last of the cottage gardens. On the
            // yard, the apprentices' practice knots dropped where they were shown; out at its ends, the old laying tops
            // thrown aside; past the gardens, hemp gone wild from the seed the carts dropped. After the rim, never by the
            // hole or beside anything standing
            ThingDef knotD = F("PracticeKnots"), topD = F("LayingTops"), hempD = F("WildHemp");
            int lastG = x0 + 20;
            while (lastG + 26 < x1 - 15) lastG += 26;
            for (int sx = 8; knotD != null && topD != null && hempD != null && sx < p.map.Size.x - 7; sx += 6)
                for (int sz = 8; sz < p.map.Size.z - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    bool yardBand = c.z >= oz + 3 && c.z <= shed.minZ - 3;
                    if (c.InHorDistOf(p.mid, p.keep + 6f) || (c.GetTerrain(p.map) == p.main && !yardBand)) continue;   // on the yard, its worn patches too
                    ThingDef what;
                    if (yardBand && Mathf.Abs(c.x - cx) <= 34) { what = knotD; if (!Chance(0.5f)) continue; }
                    else if (yardBand) { what = topD; if (!Chance(0.4f)) continue; }
                    else if (c.z > lz + 2 && (c.x > lastG + 9 || c.x < x0 + 12)) { what = hempD; if (!Chance(0.4f)) continue; }
                    else continue;
                    bool ok = true;
                    for (int ox = -1; ox <= 1 && ok; ox++)
                        for (int oz2 = -1; oz2 <= 1 && ok; oz2++)
                        {
                            IntVec3 q = c + new IntVec3(ox, 0, oz2);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // THE DROWNED APIARY. "A cottage apiary sunk whole: a walled garden with lime trees, a row of straw skeps and white
        // wooden hives on their benches, the smoker and the veil on a nail by the door, the honey extractor in the shed,
        // and on the bench by the skeps a row of jars of honey put by for somebody and never fetched."
        //  - the walled garden round the hole: gravel walks crossing at the hole and round inside the walls, beds of earth
        //    between, lime trees along the walls and down the long walk;
        //  - the north wall built thick and facing the sun, with bee boles let into it, a skep (PitApiary's) in each;
        //  - the white hives in rows in the north-west quarter; the skeps on their benches in rows in the north-east;
        //  - in the south-west corner the beekeeper's cottage, the veil and the smoker hung by its garden door; in the
        //    south-east corner the honey shed, the extractor and the racks of frames;
        //  - outside the gate the lane, and a meadow with a few more limes.
        static void ApiaryLayout(PitPlan p)
        {
            p.ownExtras = true;
            D_Ground(p);
            int cx = p.mid.x, cz = p.mid.z;
            CellRect g = Centred(p, Mathf.Min(p.W - 40, 140), Mathf.Min(p.H - 40, 120));
            Walls(p, g, p.lo);
            ThingDef lime = F("LimeTree"), skep = F(PitApiary.SkepDef), hive = F("BeeHive"), bench = F("Bench");
            // the walks
            for (int z = g.minZ + 1; z < g.maxZ; z++) for (int q = -1; q <= 1; q++) p.Floor(new IntVec3(cx + q, 0, z), p.main);
            for (int x = g.minX + 1; x < g.maxX; x++) for (int q = -1; q <= 1; q++) p.Floor(new IntVec3(x, 0, cz + q), p.main);
            foreach (IntVec3 c in g.ContractedBy(4).EdgeCells) p.Floor(c, p.main);
            foreach (IntVec3 c in g.ContractedBy(5).EdgeCells) p.Floor(c, p.main);
            D_Band(p, p.MidV, 10.5f, 12.5f, p.main);
            // the thick north wall and its bee boles
            for (int x = g.minX + 1; x < g.maxX; x++) { p.Wall(new IntVec3(x, 0, g.maxZ - 1)); p.Wall(new IntVec3(x, 0, g.maxZ - 2)); }
            for (int x = g.minX + 6; x < g.maxX - 5; x += 5)
            {
                if (Mathf.Abs(x - cx) < 4) continue;
                p.Clear(new IntVec3(x, 0, g.maxZ - 2)); p.Clear(new IntVec3(x, 0, g.maxZ - 1));
                Put(p, skep, x, g.maxZ - 1);
            }
            Gap(p, new IntVec3(cx, 0, g.minZ), true, 3);
            Gap(p, new IntVec3(g.maxX, 0, cz - 20), false, 3);
            // the cottage, south-west
            CellRect cot = Span(g.minX, g.minZ, g.minX + 30, g.minZ + 18);
            Walls(p, cot, p.hi);
            int split = cot.minX + 14;
            VWall(p, split, cot.minZ, cot.maxZ);
            Gap(p, new IntVec3(split, 0, cot.CenterCell.z), false, 1);
            Gap(p, new IntVec3(cot.minX + 20, 0, cot.maxZ), true, 1);                         // the garden door
            Gap(p, new IntVec3(cot.minX + 7, 0, cot.minZ), true, 1);                          // the front door
            Put(p, F("VeilAndSmoker"), cot.minX + 22, cot.maxZ - 1);
            Put(p, F("RecipeShelf"), cot.maxX - 1, cot.minZ + 3); Put(p, F("RecipeShelf"), cot.maxX - 1, cot.minZ + 6);
            Put(p, F("KneadingTrough"), cot.minX + 24, cot.minZ + 4); Put(p, bench, cot.minX + 18, cot.minZ + 6);
            Put(p, F("Nightstand"), cot.minX + 2, cot.maxZ - 2); Put(p, bench, cot.minX + 4, cot.minZ + 4);
            Put(p, F("Wardrobe"), cot.minX + 11, cot.maxZ - 2);                                                              // (round 55) the beekeeper's wardrobe
            PutBig(p, F("IronBedstead"), new IntVec3(cot.minX + 6, 0, cot.maxZ - 3));                                        // and bed (round 56)
            Put(p, F("KitchenTable"), cot.minX + 21, cot.minZ + 9); Put(p, F("BentwoodChair"), cot.minX + 20, cot.minZ + 9); Put(p, F("BentwoodChair"), cot.minX + 22, cot.minZ + 9);
            // the honey shed, south-east
            CellRect shed = Span(g.maxX - 24, g.minZ, g.maxX, g.minZ + 16);
            Walls(p, shed, p.hi);
            Gap(p, new IntVec3(shed.minX + 12, 0, shed.maxZ), true, 3);
            Put(p, F("HoneyExtractor"), shed.CenterCell.x - 3, shed.CenterCell.z); Put(p, F("HoneyExtractor"), shed.CenterCell.x + 3, shed.CenterCell.z);
            Along(p, F("HoneyFrames"), shed, 3, 0.8f);
            // the limes
            foreach (IntVec3 c in g.ContractedBy(2).EdgeCells) if ((c.x + c.z) % 8 == 0 && c.z < g.maxZ - 3 && !cot.ExpandedBy(1).Contains(c) && !shed.ExpandedBy(1).Contains(c)) Put(p, lime, c.x, c.z);
            for (int z = g.minZ + 6; z < g.maxZ - 6; z += 7) if (Mathf.Abs(z - cz) > 15) { Put(p, lime, cx - 3, z); Put(p, lime, cx + 3, z); }
            // the hives, north-west
            for (int x = g.minX + 9; x <= cx - 7; x += 5) for (int z = cz + 7; z <= g.maxZ - 9; z += 5) Most(p, hive, x, z, 0.9f);
            // the skeps on their benches, north-east
            for (int z = cz + 8; z <= g.maxZ - 10; z += 6)
                for (int x = cx + 8; x <= g.maxX - 8; x += 3) if ((x - cx) % 15 < 12) Most(p, skep, x, z, 0.9f);
            // the south-west quarter: flower beds for the bees, edged with little paths; the south-east: a grove of limes
            for (int x = g.minX + 7; x < cx - 3; x++)
                for (int z = cot.maxZ + 3; z < cz - 3; z++)
                    if ((x - g.minX) % 7 == 0 || (z - cot.maxZ) % 6 == 0) p.Floor(new IntVec3(x, 0, z), p.main);
                    else if (((x - g.minX) / 7 + (z - cot.maxZ) / 6) % 2 == 0) p.Floor(new IntVec3(x, 0, z), p.hi);
            for (int x = cx + 9; x <= g.maxX - 9; x += 7) for (int z = shed.maxZ + 5; z <= cz - 7; z += 7) Most(p, lime, x + Rand.Range(-1, 2), z + Rand.Range(-1, 2), 0.9f);
            // benches along the cross walk, facing the bees
            for (int x = g.minX + 10; x <= g.maxX - 10; x += 12) if (Mathf.Abs(x - cx) > 14) Most(p, bench, x, cz + 2, 0.7f);
            // outside: the lane, the meadow
            Strip(p, new Vector3(cx + 0.5f, 0f, g.minZ), new Vector3(cx + 0.5f, 0f, 1f), 3f, p.main);
            Strip(p, new Vector3(g.maxX, 0f, cz - 19.5f), new Vector3(p.W - 1f, 0f, cz - 19.5f), 3f, p.main);
            for (int i = 0; i < 14; i++)
            {
                IntVec3 c = new IntVec3(Rand.Range(6, p.W - 6), 0, Rand.Range(6, p.H - 6));
                if (!g.ExpandedBy(3).Contains(c)) Put(p, lime, c.x, c.z);
            }
            // (round 84) the apiary stands in its country: hedged fields round the walled garden, the paths running on
            // between them, so that the bees have something to fly to
            V_Around(p, new List<CellRect> { g }, new List<CellRect> { Span(cx - 2, 1, cx + 2, g.minZ), Span(g.maxX, cz - 21, p.W - 1, cz - 18) });
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            // (round 470) the flower beds, the floor of the lime grove and the field by the south lane were bare: in the beds
            // what was sown for the bees, lavender, borage, clover, still in flower; under the limes the fallen bracts and
            // the bumblebees that fell drunk on the nectar; out by the lane the straw skeps blown off their stands. After
            // the rim, never by the hole or beside anything standing
            ThingDef flowD = F("BeeFlowers"), bractD = F("LimeBracts"), blownD = F("BlownSkeps");
            CellRect beds = Span(g.minX + 7, cot.maxZ + 3, cx - 4, cz - 4), grove = Span(cx + 5, shed.maxZ + 2, g.maxX - 4, cz - 4);
            for (int sx = 8; flowD != null && bractD != null && blownD != null && sx < p.map.Size.x - 7; sx += 6)
                for (int sz = 8; sz < p.map.Size.z - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    ThingDef what;
                    if (beds.Contains(c)) { what = flowD; if (!Chance(0.6f)) continue; }
                    else if (grove.Contains(c)) { what = bractD; if (!Chance(0.5f)) continue; }
                    else if (!g.ExpandedBy(3).Contains(c) && c.z < g.minZ && Mathf.Abs(c.x - cx) <= 30) { what = blownD; if (!Chance(0.45f)) continue; }
                    else continue;
                    bool ok = true;
                    for (int ox = -1; ox <= 1 && ok; ox++)
                        for (int oz = -1; oz <= 1 && ok; oz++)
                        {
                            IntVec3 q = c + new IntVec3(ox, 0, oz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // THE DROWNED CANAL LOCK. "A lock-keeper's cottage and a flight of locks sunk whole: the stone chambers with their
        // heavy oak gates, the balance beams worn smooth by a hundred years of backs, the paddle gear and the windlass on
        // its hook, the ledger on the sill, and in the pound above the top gate a row of painted narrowboats that were
        // never let through, each with its name on the cabin side and its load under a sheet."
        //  - the canal, a dry bed of silt the length of the layer just east of the hole, the towpath along its west bank;
        //  - a flight of three locks: stone chambers with their gates (PitCanal's) at head and tail, steps down into each,
        //    paddle gear at every gate, a little bridge over each tail, the bywash running round each lock on the east;
        //  - the hole in the side pond beside the middle lock, its paddle on the edge;
        //  - the lock-keeper's cottage above it (the sill with the ledger and the windlass looking out on the lock), its
        //    garden; the stable for the boat horses by the bottom lock;
        //  - above the top gate the pound widens, and the narrowboats wait in it in a row, and a few more abreast of them.
        static void CanalLayout(PitPlan p)
        {
            p.ownExtras = true;
            D_Ground(p);
            int cz = p.mid.z, cc = p.mid.x + 20, top = p.H - 6;
            const int len = 24;
            int[] locks = { cz - 70, cz - 20, cz + 30 };
            int upper = locks[2] + len;
            for (int z = 1; z < p.H - 1; z++)
            {
                int east = z > upper + 4 ? 9 : 3;                                                 // the top pound is wider
                for (int q = -3; q <= east; q++) p.Floor(new IntVec3(cc + q, 0, z), p.lo);
                p.Floor(new IntVec3(cc - 4, 0, z), p.hi); p.Floor(new IntVec3(cc + east + 1, 0, z), p.hi);
                for (int q = 5; q <= 10; q++) p.Floor(new IntVec3(cc - q, 0, z), p.main);
            }
            ThingDef gate = F(PitCanal.GateDef), gear = F("PaddleGear");
            foreach (int lz in locks)
            {
                int hz = lz + len;
                // the bywash round it on the east
                for (int z = lz - 2; z <= hz + 3; z++) { p.Floor(new IntVec3(cc + 8, 0, z), p.lo); p.Floor(new IntVec3(cc + 9, 0, z), p.lo); p.Floor(new IntVec3(cc + 7, 0, z), p.hi); p.Floor(new IntVec3(cc + 10, 0, z), p.hi); }
                // the tail bridge
                for (int z = lz - 4; z <= lz - 2; z++) for (int x = cc - 10; x <= cc + 11; x++) p.Floor(new IntVec3(x, 0, z), p.hi);
                Post(p, new IntVec3(cc - 5, 0, lz - 5)); Post(p, new IntVec3(cc + 5, 0, lz - 5)); Post(p, new IntVec3(cc - 5, 0, lz - 1)); Post(p, new IntVec3(cc + 5, 0, lz - 1));
                // the chamber, its gates, the steps down into it, the paddle gear
                VWall(p, cc - 4, lz, hz); VWall(p, cc + 4, lz, hz);
                for (int q = -3; q <= 3; q++) { Put(p, gate, cc + q, lz); Put(p, gate, cc + q, hz); }
                Gap(p, new IntVec3(cc - 4, 0, lz + len / 2), false, 1);
                Gap(p, new IntVec3(cc + 4, 0, lz + len / 2 + 4), false, 1);
                Put(p, gear, cc - 5, lz + 2); Put(p, gear, cc + 5, lz + 2); Put(p, gear, cc - 5, hz - 2); Put(p, gear, cc + 5, hz - 2);
            }
            // mooring bollards along the towpath in the pounds
            for (int z = 6; z < top; z += 9)
            {
                bool inLock = false;
                foreach (int lz in locks) if (z > lz - 7 && z < lz + len + 4) inLock = true;
                if (!inLock) Post(p, new IntVec3(cc - 5, 0, z));
            }
            // the side pond, with the hole in it
            Vector3 pond = new Vector3(p.mid.x - 1.5f, 0f, cz + 0.5f);
            p.Disc(pond, 11f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, p.lo); });
            D_Band(p, pond, 11f, 12.5f, p.hi);
            Strip(p, new Vector3(pond.x + 11f, 0f, cz - 4.5f), new Vector3(cc - 4f, 0f, cz - 4.5f), 1f, p.lo);   // the culvert to the chamber
            Put(p, gear, p.mid.x + 11, cz + 3);
            // the lock-keeper's cottage and its garden
            CellRect cot = Span(cc - 44, cz + 14, cc - 22, cz + 30);
            Walls(p, cot, p.hi);
            VWall(p, cc - 33, cot.minZ, cot.maxZ);
            Gap(p, new IntVec3(cc - 33, 0, cot.CenterCell.z), false, 1);
            Gap(p, new IntVec3(cot.maxX, 0, cot.minZ + 5), false, 1);
            Strip(p, new Vector3(cot.maxX + 1f, 0f, cot.minZ + 5.5f), new Vector3(cc - 9f, 0f, cot.minZ + 5.5f), 1f, p.hi);
            Put(p, F("LockSill"), cot.maxX - 1, cot.maxZ - 3);
            Put(p, F("Bench"), cot.maxX - 5, cot.maxZ - 3); Put(p, F("Nightstand"), cot.maxX - 1, cot.minZ + 1);
            Put(p, F("RecipeShelf"), cot.minX + 1, cot.maxZ - 2); Put(p, F("RecipeShelf"), cot.minX + 1, cot.maxZ - 5); Put(p, F("KneadingTrough"), cot.minX + 5, cot.minZ + 3);
            CellRect garden = Span(cot.minX - 18, cot.minZ, cot.minX - 2, cot.maxZ);
            Fill(p, garden, p.lo);
            for (int x = garden.minX + 2; x < garden.maxX; x += 4) for (int z = garden.minZ; z <= garden.maxZ; z++) p.Floor(new IntVec3(x, 0, z), p.main);
            for (int x = garden.minX; x <= garden.maxX; x += 4) { Post(p, new IntVec3(x, 0, garden.minZ)); Post(p, new IntVec3(x, 0, garden.maxZ)); }
            // the stable by the bottom lock
            CellRect stable = Span(cc - 36, locks[0] + 2, cc - 18, locks[0] + 14);
            Walls(p, stable, p.hi);
            Gap(p, new IntVec3(stable.maxX, 0, stable.CenterCell.z), false, 3);
            for (int z = stable.minZ + 2; z <= stable.maxZ - 2; z += 4) Put(p, F("WaterTrough"), stable.minX + 1, z);
            for (int x = stable.minX + 4; x <= stable.maxX - 4; x += 4) { Post(p, new IntVec3(x, 0, stable.minZ + 4)); Post(p, new IntVec3(x, 0, stable.maxZ - 4)); }   // the stall posts
            // the narrowboats, waiting above the top gate
            ThingDef boat = F("Narrowboat");
            for (int z = upper + 9; z + 6 < top; z += 11) PutBig(p, boat, new IntVec3(cc - 3, 0, z));
            for (int z = upper + 15; z + 6 < top; z += 11) if (Chance(0.75f)) PutBig(p, boat, new IntVec3(cc + 5, 0, z));
            R3_CanalCountry(p, cc, locks, len, cot, garden, stable);                          // the country round it (PitPlaces4.cs)
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }
    }
}
