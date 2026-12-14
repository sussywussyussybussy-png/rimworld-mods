using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, LAID OUT AS WHAT THEY ARE (the user, 11 Dec: "almost all layers suffer from the same lack of soul and
// design"; "emptiness, sadness"). Each layer that was still a generic shape (rows, lattice, maze, nave, wheel...) with
// its one feature scattered at random gets a floor plan of its own here: a building or a yard or a site of believable
// size round the hole, rooms that make sense for the place with doors where people walk, and the furniture its
// description promises placed inside them, against the walls and in rows with aisles between, a few pieces missing.
// The layer's own mechanic buildings (its Pit<Place>.cs ...Def) are placed by the plan, in the room they belong in, and
// its random <features> are 0 in Defs/Cesspit.xml so none land outside. A partial of PitLayouts (PitLayouts.cs: the
// helpers, LayBase, Extras). Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // ---------------------------------------------------------------- little helpers for floor plans
        static void HWall(PitPlan p, int x0, int x1, int z) { for (int x = Mathf.Min(x0, x1); x <= Mathf.Max(x0, x1); x++) p.Wall(new IntVec3(x, 0, z)); }
        static void VWall(PitPlan p, int x, int z0, int z1) { for (int z = Mathf.Min(z0, z1); z <= Mathf.Max(z0, z1); z++) p.Wall(new IntVec3(x, 0, z)); }
        static void Fill(PitPlan p, CellRect r, TerrainDef t) { if (t == null) return; foreach (IntVec3 c in r) if (c.InBounds(p.map) && !p.Middle(c)) p.Floor(c, t); }
        static CellRect Span(int x0, int z0, int x1, int z1) { return CellRect.FromLimits(Mathf.Min(x0, x1), Mathf.Min(z0, z1), Mathf.Max(x0, x1), Mathf.Max(z0, z1)); }
        // a thing, most of the time (the water has had the rest)
        static void Most(PitPlan p, ThingDef d, int x, int z, float keep) { if (Chance(keep)) Put(p, d, x, z); }

        // furniture is never left standing in a doorway (Gap's, p.doors): a door blocked by a dresser shuts the room off,
        // and the generator's joining-up (Connect) then cuts its own way in through a wall
        static void ClearDoors(PitPlan p)
        {
            foreach (IntVec3 d in p.doors)
                for (int dx = -1; dx <= 1; dx++)
                    for (int dz = -1; dz <= 1; dz++)
                    {
                        IntVec3 c = new IntVec3(d.x + dx, 0, d.z + dz);
                        if (!c.InBounds(p.map)) continue;
                        Building b = c.GetEdifice(p.map);
                        if (b != null && (b.def.defName.StartsWith("OS_") || b.def.defName == "Column")) b.Destroy(DestroyMode.Vanish);
                    }
        }

        static bool Furniture(Building b) { return b != null && (b.def.defName.StartsWith("OS_") || b.def.defName == "Column"); }

        // Nothing shut in by furniture: from the middle, every open cell that can be walked to; a pocket that a piece of
        // furniture closes off (a shelf in a corner, a chair against a table) has that piece taken away, until none is
        // left. Pockets shut by walls are left for the generator's joining-up (Connect), which cuts through walls.
        static void Unshut(PitPlan p)
        {
            Map map = p.map;
            int w = p.W, h = p.H;
            bool[] seen = new bool[w * h];
            Queue<IntVec3> q = new Queue<IntVec3>();
            Action<IntVec3> flood = delegate(IntVec3 s)
            {
                if (seen[s.z * w + s.x]) return;
                seen[s.z * w + s.x] = true; q.Enqueue(s);
                while (q.Count > 0)
                {
                    IntVec3 c = q.Dequeue();
                    for (int i = 0; i < 4; i++)
                    {
                        IntVec3 n = c + GenAdj.CardinalDirections[i];
                        if (!n.InBounds(map) || seen[n.z * w + n.x] || !n.Standable(map)) continue;
                        seen[n.z * w + n.x] = true; q.Enqueue(n);
                    }
                }
            };
            flood(p.mid);
            for (int pass = 0; pass < 6; pass++)
            {
                bool opened = false;
                foreach (IntVec3 c in map.AllCells)
                {
                    if (seen[c.z * w + c.x] || !p.In(c) || !c.Standable(map)) continue;
                    for (int i = 0; i < 4; i++)
                    {
                        IntVec3 n = c + GenAdj.CardinalDirections[i];
                        if (!n.InBounds(map)) continue;
                        Building b = n.GetEdifice(map);
                        if (!Furniture(b)) continue;
                        bool reaches = false;
                        foreach (IntVec3 o in b.OccupiedRect().ExpandedBy(1))
                            if (o.InBounds(map) && seen[o.z * w + o.x] && (o.x == n.x || o.z == n.z)) { reaches = true; break; }
                        if (!reaches) continue;
                        IntVec3 at = b.Position;
                        b.Destroy(DestroyMode.Vanish);
                        flood(at);
                        opened = true;
                        break;
                    }
                }
                if (!opened) break;
            }
        }

        // (round 212) specks: a cell or two of open floor that nothing reaches from the middle, left between two walls that
        // happen to stand a cell apart (a house built against its neighbour, a wall that ran past the end of another).
        // Each pocket of at most `most` cells is filled in: with wall where a wall stands next to it, else with rock.
        // Larger pockets are rooms, and are left for the generator's joining-up.
        static void Unspeck(PitPlan p, int most)
        {
            Map map = p.map;
            int w = p.W;
            bool[] seen = new bool[w * p.H];
            Queue<IntVec3> q = new Queue<IntVec3>();
            q.Enqueue(p.mid); seen[p.mid.z * w + p.mid.x] = true;
            while (q.Count > 0)
            {
                IntVec3 c = q.Dequeue();
                for (int i = 0; i < 4; i++)
                {
                    IntVec3 n = c + GenAdj.CardinalDirections[i];
                    if (!n.InBounds(map) || seen[n.z * w + n.x] || !n.Standable(map)) continue;
                    seen[n.z * w + n.x] = true; q.Enqueue(n);
                }
            }
            foreach (IntVec3 s in map.AllCells)
            {
                if (seen[s.z * w + s.x] || !p.In(s) || !s.Standable(map)) continue;
                List<IntVec3> cells = new List<IntVec3>();
                q.Enqueue(s); seen[s.z * w + s.x] = true;
                while (q.Count > 0)
                {
                    IntVec3 c = q.Dequeue();
                    cells.Add(c);
                    for (int i = 0; i < 4; i++)
                    {
                        IntVec3 n = c + GenAdj.CardinalDirections[i];
                        if (!n.InBounds(map) || seen[n.z * w + n.x] || !n.Standable(map)) continue;
                        seen[n.z * w + n.x] = true; q.Enqueue(n);
                    }
                }
                if (cells.Count > most) continue;
                foreach (IntVec3 c in cells)
                {
                    if (c.GetEdifice(map) != null || p.Middle(c)) continue;
                    bool walled = false;
                    for (int i = 0; i < 4; i++)
                    {
                        IntVec3 n = c + GenAdj.CardinalDirections[i];
                        Building b = n.InBounds(map) ? n.GetEdifice(map) : null;
                        if (b != null && b.def == ThingDefOf.Wall) walled = true;
                    }
                    if (walled) p.Wall(c); else p.Rock(c);
                }
            }
        }

        // an anchor lying on the ground: a shank, a stock across its top, two flukes
        static void Anchor(PitPlan p, IntVec3 a, Rot4 r)
        {
            IntVec3 up = r.FacingCell, side = r.RighthandCell;
            for (int s = 0; s < 5; s++) p.Wall(a + up * s);
            for (int s = -2; s <= 2; s++) p.Wall(a + up * 4 + side * s);
            p.Wall(a + side); p.Wall(a - side); p.Wall(a + side * 2 + up); p.Wall(a - side * 2 + up);
        }

        // THE DROWNED KITCHEN ("isn't even a kitchen! It's just corridors with ovens in between"). "A kitchen bigger than
        // a town: cream tiles going on into the dark, shelves of jars, copper pots as big as houses, and black iron
        // stoves in rows with their fires still lit." One vast kitchen round the hole:
        //  - the range: the great hall, laid out in stations, as a hotel's kitchen is: at each a line of black stoves
        //    (PitKitchen's: the lessons, the plates, the dressers and the pale cook are at these) with the cooks' long
        //    table before it and a sink or a rack of plates at the end; the great range along the chimney wall at the back;
        //    shelves of jars down the west wall; the drain in the middle of the floor (the hole) in a ring of brick; and
        //    across the front the pass, a long counter with gaps, where the plates went out;
        //  - the boiling house down the east side through wide arches: great copper stockpots on their brick hearths;
        //  - along the back, four rooms: the pantry (shelves of jars round the walls and down the middle), the scullery
        //    (stone sinks along the wall, plate racks), the pastry room (a cool chequered floor, tables, flour sacks)
        //    and the china room (racks of plates).
        //  (round 591) a chopping block before every station's table, the ticket rail over each run of the pass where
        //  the orders were clipped, the ice chests in the pantry, the bread ovens in the pastry room's back corners.
        static void KitchenLayout(PitPlan p)
        {
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, p.W - 16, p.H - 16);          // (round 82) bigger than a town: the tiles go on to the dark
            Walls(p, b, p.main);
            int cx = b.CenterCell.x, cz = b.CenterCell.z;
            int nz = b.maxZ - 20, bx = b.maxX - 32, pass = b.minZ + 5;
            HWall(p, b.minX, bx, nz);
            VWall(p, bx, b.minZ, b.maxZ);
            Gap(p, new IntVec3(cx - 16, 0, b.minZ), true, 5); Gap(p, new IntVec3(b.minX + 24, 0, b.minZ), true, 3);
            Gap(p, new IntVec3(b.minX, 0, cz - 20), false, 3); Gap(p, new IntVec3(b.maxX, 0, cz), false, 3);
            for (int z = b.minZ + 14; z < b.maxZ - 6; z += 28) Gap(p, new IntVec3(bx, 0, z), false, 5);     // the arches to the boiling house
            ThingDef block = F("ChoppingBlock"), rail = F("TicketRail"), chest = F("IceChest"), oven = F("BreadOven");
            ThingDef stove = F(PitKitchen.Stove), table = F("PrepTable"), jars = F("PantryShelf"), sink = F("Sink"), plates = F("PlateRack"), pot = F("StockPot"), flour = F("FlourSacks"), ctr = F("Counter");
            // the range, in stations
            CellRect hall = Span(b.minX + 1, pass + 3, bx - 1, nz - 1);
            const int SW = 24, SH = 13;
            int cols = Mathf.Max(1, (hall.Width - 6) / SW), rows = Mathf.Max(1, (hall.Height - 6) / SH);
            int ox = hall.minX + (hall.Width - cols * SW) / 2 + SW / 2, oz = hall.minZ + (hall.Height - rows * SH) / 2 + SH / 2;
            for (int i = 0; i < cols; i++)
                for (int j = 0; j < rows; j++)
                {
                    int sx = ox + i * SW, sz = oz + j * SH;
                    if (new IntVec3(sx, 0, sz).InHorDistOf(p.mid, 17f)) continue;
                    for (int x = sx - 7; x <= sx + 7; x += 2) Most(p, stove, x, sz + 2, 0.93f);
                    for (int x = sx - 5; x <= sx + 5; x++) Most(p, table, x, sz - 1, 0.9f);
                    Most(p, block, sx + (Rand.Value < 0.5f ? -3 : 3), sz - 3, 0.75f);      // (round 591) the station's chopping block
                    ThingDef end = Rand.Value < 0.4f ? sink : Rand.Value < 0.5f ? plates : flour;
                    Most(p, end, sx - 9, sz + 2, 0.7f); Most(p, end, sx + 9, sz + 2, 0.5f);
                }
            p.Ring(p.MidV, 9.5f, 0, 0f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, p.hi); });          // the drain's ring of brick
            for (int x = b.minX + 3; x < bx - 2; x += 2) Most(p, stove, x, nz - 1, 0.95f);                     // the great range
            for (int z = pass + 3; z < nz - 2; z += 2) Most(p, jars, b.minX + 1, z, 0.85f);
            // the pass across the front, the servery before it
            Fill(p, Span(b.minX + 1, b.minZ + 1, bx - 1, pass - 1), p.hi);
            for (int x = b.minX + 4; x < bx - 3; x++) if ((x - b.minX) % 18 > 2) Put(p, ctr, x, pass);
            for (int x = b.minX + 4; x < bx - 3; x++) if ((x - b.minX) % 18 == 10) Most(p, rail, x, pass + 1, 0.85f);     // (round 591) the ticket rails
            // the boiling house
            Fill(p, Span(bx + 1, b.minZ + 1, b.maxX - 1, b.maxZ - 1), p.hi);
            for (int z = b.minZ + 6; z < b.maxZ - 4; z += 9)
                foreach (int x in new[] { bx + 9, b.maxX - 9 })
                {
                    if (Chance(0.08f)) continue;
                    p.Disc(p.V(new IntVec3(x, 0, z)), 2.9f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, p.lo); });   // the hearth
                    PutBig(p, pot, new IntVec3(x, 0, z));
                }
            for (int z = b.minZ + 3; z < b.maxZ - 2; z += 9) Most(p, flour, b.maxX - 1, z, 0.5f);
            // the back rooms
            int rw = (bx - b.minX) / 4;
            for (int i = 0; i < 4; i++)
            {
                int x0 = b.minX + i * rw, x1 = i == 3 ? bx : x0 + rw;
                if (i > 0) VWall(p, x0, nz, b.maxZ);
                CellRect r = Span(x0, nz, x1, b.maxZ);
                int rcx = (x0 + x1) / 2;
                Gap(p, new IntVec3(rcx, 0, nz), true, 3);
                if (i == 0)
                {   // the pantry; (round 591) the ice chests either side of the door
                    Put(p, chest, rcx - 4, r.minZ + 2); Put(p, chest, rcx + 4, r.minZ + 2);
                    Along(p, jars, r, 1, 0.9f);
                    for (int x = r.minX + 4; x <= r.maxX - 4; x++) if (Mathf.Abs(x - rcx) > 2) { Most(p, jars, x, r.minZ + 9, 0.9f); Most(p, jars, x, r.minZ + 10, 0.9f); }
                }
                else if (i == 1)
                {   // the scullery
                    for (int x = r.minX + 2; x <= r.maxX - 2; x += 3) Most(p, sink, x, r.maxZ - 1, 0.92f);
                    for (int z = r.minZ + 3; z <= r.maxZ - 3; z += 2) { Most(p, plates, r.minX + 1, z, 0.8f); Most(p, plates, r.maxX - 1, z, 0.8f); }
                    for (int x = r.minX + 6; x <= r.maxX - 6; x++) if (Mathf.Abs(x - rcx) > 2) Most(p, table, x, r.minZ + 9, 0.85f);
                }
                else if (i == 2)
                {   // the pastry room: cool chequered stone; (round 591) the bread ovens in the back corners
                    foreach (IntVec3 c in r.ContractedBy(1)) if (!p.Solid(c)) p.Floor(c, ((c.x / 2) + (c.z / 2)) % 2 == 0 ? p.hi : p.main);
                    Put(p, oven, r.minX + 3, r.maxZ - 3); Put(p, oven, r.maxX - 3, r.maxZ - 3);
                    for (int z = r.minZ + 6; z <= r.maxZ - 4; z += 5)
                        for (int x = r.minX + 4; x <= r.maxX - 4; x++) if (Mathf.Abs(x - rcx) > 1) Most(p, table, x, z, 0.88f);
                    for (int z = r.minZ + 4; z <= r.maxZ - 2; z += 3) { Most(p, flour, r.minX + 1, z, 0.8f); Most(p, flour, r.maxX - 1, z, 0.6f); }
                }
                else
                {   // the china room
                    Along(p, plates, r, 1, 0.9f);
                    for (int x = r.minX + 4; x <= r.maxX - 4; x++) if (Mathf.Abs(x - rcx) > 2) Most(p, plates, x, r.minZ + 10, 0.85f);
                }
            }
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }

        // THE DROWNED BOATYARD ("looks like the upside-down sea with different lighting and that's it"). "A slipway
        // running down into the dark with an empty launching cradle on it, a shed with a half-built boat standing in her
        // frames, a steam box for bending planks, ropes and blocks and tar pots, and along the shed wall a board of boats'
        // names." A yard of tarred planking at the top of the harbour, fenced on three sides and open to the south, where
        // it runs down into the dark:
        //  - the building shed, north-west: the half-built boat standing in her frames down its length, staging either
        //    side, the board of names along its back wall, ropes and blocks on the west wall, seasoning timber on the
        //    east, the steam box (PitBoatyard's) by the east wall, saw horses, tar pots; its great doors open south onto
        //    the first slip;
        //  - three slipways (PitBoatyard's slipway heads, the cradle on each): long greased ways running south off the
        //    yard into the dark, bollards down both sides, a capstan and a tar pot at each head;
        //  - the rigging store north of the hole (ropes and blocks, tar pots), the timber yard (stacks of planks in rows)
        //    and the saw pit beside the shed; boats laid up on the hard between the slips; anchors by the fence.
        static void BoatyardLayout(PitPlan p)
        {
            p.NoiseFloor(0.05f);
            CellRect yard = Centred(p, Mathf.Min(p.W - 20, 180), Mathf.Min(p.H - 20, 160));
            Fill(p, yard, p.main);
            foreach (IntVec3 c in yard.EdgeCells) if (c.z > yard.minZ && !Chance(0.15f)) p.Wall(c);      // the yard fence, open to the harbour
            Gap(p, new IntVec3(yard.CenterCell.x, 0, yard.maxZ), true, 5);
            int cx = yard.CenterCell.x;
            ThingDef slip = F(PitBoatyard.SlipDef), frame = F("BoatFrame"), names = F("NameBoard"), tar = F("TarPot"), blocks = F("BlockRack"), timber = F("TimberStack"), horse = F("SawHorse");
            // the building shed
            CellRect shed = new CellRect(yard.minX + 6, yard.maxZ - 52, 56, 48);
            Walls(p, shed, p.hi);
            int sx = shed.CenterCell.x;
            Gap(p, new IntVec3(sx, 0, shed.minZ), true, 11);                                   // the great doors
            Gap(p, new IntVec3(shed.maxX, 0, shed.maxZ - 8), false, 3);
            for (int z = shed.minZ + 5; z <= shed.maxZ - 8; z += 2) Most(p, frame, sx, z, 0.95f);   // the boat in her frames
            for (int z = shed.minZ + 6; z <= shed.maxZ - 10; z += 6) { Post(p, new IntVec3(sx - 5, 0, z)); Post(p, new IntVec3(sx + 5, 0, z)); }   // the staging
            for (int x = sx - 10; x <= sx + 10; x++) Put(p, names, x, shed.maxZ - 1);
            for (int z = shed.minZ + 3; z <= shed.maxZ - 3; z += 3) Most(p, blocks, shed.minX + 1, z, 0.85f);
            for (int z = shed.minZ + 3; z <= shed.maxZ - 14; z += 2) Most(p, timber, shed.maxX - 1, z, 0.8f);
            Put(p, F(PitBoatyard.SteamBoxDef), shed.maxX - 4, shed.maxZ - 6);
            Put(p, horse, sx - 12, shed.CenterCell.z); Put(p, horse, sx + 12, shed.CenterCell.z - 6);
            Put(p, tar, sx + 8, shed.minZ + 4); Put(p, tar, sx - 9, shed.maxZ - 6);
            // the slipways: the first out of the shed's doors, two more east of the hole
            int[] slipX = { sx, cx + 34, cx + 62 };
            int[] headZ = { shed.minZ - 3, p.mid.z + 16, p.mid.z + 16 };
            for (int i = 0; i < slipX.Length; i++)
            {
                int x = slipX[i];
                if (x + 4 >= yard.maxX) continue;
                for (int z = headZ[i]; z >= 1; z--)
                {
                    for (int k = -3; k <= 3; k++)
                    {
                        IntVec3 c = new IntVec3(x + k, 0, z);
                        if (!c.InBounds(p.map) || p.Middle(c)) continue;
                        p.Clear(c);
                        p.Floor(c, Mathf.Abs(k) == 2 ? p.hi : Mathf.Abs(k) < 2 ? p.lo : p.main);
                    }
                    if ((headZ[i] - z) % 8 == 4) { Post(p, new IntVec3(x - 4, 0, z)); Post(p, new IntVec3(x + 4, 0, z)); }
                }
                Put(p, slip, x, headZ[i] - 1);
                Put(p, F("Capstan"), x - 6, headZ[i] + 1);
                Put(p, tar, x + 6, headZ[i] + 1);
            }
            // the rigging store, north of the hole
            CellRect store = new CellRect(cx - 10, yard.maxZ - 26, 22, 16);
            Walls(p, store, p.hi);
            Gap(p, new IntVec3(store.CenterCell.x, 0, store.minZ), true, 3);
            Along(p, blocks, store, 2, 0.85f);
            for (int x = store.minX + 4; x <= store.maxX - 4; x += 3) Most(p, tar, x, store.CenterCell.z, 0.8f);
            // the timber yard: stacks in rows, a way between each
            for (int row = 0; row < 3; row++)
                for (int pile = 0; pile < 4; pile++)
                {
                    int x0 = store.maxX + 8 + pile * 10, z = yard.maxZ - 8 - row * 7;
                    if (x0 + 5 >= yard.maxX - 2 || Chance(0.12f)) continue;
                    for (int x = x0; x < x0 + 5; x++) { Put(p, timber, x, z); if (Chance(0.6f)) Put(p, timber, x, z - 1); }
                }
            // the saw pit, between the shed and the store
            int px = shed.maxX + 5, pz = shed.minZ + 6;
            Fill(p, Span(px, pz, px + 9, pz + 1), p.lo);
            Put(p, horse, px - 2, pz); Put(p, horse, px + 11, pz + 1);
            Put(p, timber, px + 2, pz + 4); Put(p, timber, px + 3, pz + 4); Put(p, timber, px + 4, pz + 4);
            // boats laid up on the hard, between the slips and west of the hole
            ThingDef laid = F("LaidUpBoat");
            foreach (IntVec3 at in new[] { new IntVec3(cx - 26, 0, p.mid.z - 20), new IntVec3(cx - 30, 0, p.mid.z - 46), new IntVec3(cx + 48, 0, p.mid.z - 8), new IntVec3(cx + 48, 0, p.mid.z - 38), new IntVec3(cx - 32, 0, p.mid.z + 12) })
                if (Chance(0.85f)) { PutBig(p, laid, at); Most(p, tar, at.x + 3, at.z - 3, 0.5f); }
            // the joiners' shop in the south-west corner: benches down the middle, tools and timber round the walls
            CellRect shop = new CellRect(yard.minX + 3, yard.minZ + 34, 26, 20);
            Walls(p, shop, p.hi);
            Gap(p, new IntVec3(shop.maxX, 0, shop.CenterCell.z), false, 3); Gap(p, new IntVec3(shop.CenterCell.x, 0, shop.maxZ), true, 3);
            for (int z = shop.minZ + 4; z <= shop.maxZ - 4; z += 4)
                for (int x = shop.minX + 5; x <= shop.maxX - 5; x += 2) Most(p, F("JoinersBench"), x, z, 0.85f);
            for (int x = shop.minX + 2; x <= shop.maxX - 2; x += 3) Most(p, F("ToolRack"), x, shop.minZ + 1, 0.85f);
            for (int z = shop.minZ + 3; z <= shop.maxZ - 3; z += 2) Most(p, timber, shop.minX + 1, z, 0.7f);
            // spars seasoning on trestles south of the hole
            for (int z = p.mid.z - 28; z >= p.mid.z - 60; z -= 8)
                for (int x = cx - 14; x <= cx + 14; x++) if (Mathf.Abs(x - cx) > 1) Most(p, F("SparRack"), x, z, 0.92f);
            // anchors by the west fence, waiting for boats
            for (int k = 0; k < 3; k++) Anchor(p, new IntVec3(yard.minX + 6 + k * 8, 0, yard.minZ + 12 + (k % 2) * 6), Rot4.North);
            // (round 38 of the perfect cesspit) a second boat on the stocks on the middle slip, her frames up and staging
            // round her; the third slip left empty with its cradle, as the sea found it
            if (slipX[1] + 4 < yard.maxX)
            {
                int hx = slipX[1], h0 = headZ[1] - 6;
                for (int z = h0; z >= Mathf.Max(h0 - 26, 6); z -= 2) Most(p, frame, hx, z, 0.95f);
                for (int z = h0 - 2; z >= Mathf.Max(h0 - 24, 8); z -= 6) { Post(p, new IntVec3(hx - 5, 0, z)); Post(p, new IntVec3(hx + 5, 0, z)); }
                Put(p, horse, hx - 7, h0 - 10); Put(p, timber, hx + 7, h0 - 14); Put(p, timber, hx + 7, h0 - 15);
            }
            // the sail loft east of the last slip: sail cloth in bolts down the walls, the long tables the sails were cut
            // out on, coils of hawser and the chain heaps by its door
            CellRect loft = Span(Mathf.Max(slipX[2] + 7, cx + 66), p.mid.z - 44, yard.maxX - 2, p.mid.z - 14);
            if (loft.Width >= 12)
            {
                Walls(p, loft, p.hi);
                Gap(p, new IntVec3(loft.minX, 0, loft.CenterCell.z), false, 3);
                for (int z = loft.minZ + 2; z <= loft.maxZ - 2; z += 2) Most(p, F("ClothBolts"), loft.maxX - 1, z, 0.85f);
                for (int z = loft.minZ + 4; z <= loft.maxZ - 4; z += 6)
                    for (int x = loft.minX + 3; x <= loft.maxX - 5; x++) Most(p, F("CuttingTable"), x, z, 0.9f);
                for (int x = loft.minX + 2; x <= loft.maxX - 2; x += 3) Most(p, F("HawserCoil"), x, loft.maxZ - 1, 0.8f);
                Put(p, F("ChainHeap"), loft.minX - 2, loft.CenterCell.z + 4); Put(p, F("ChainHeap"), loft.minX - 2, loft.CenterCell.z - 4);
            }
            // the yard office at the gate: the clerk's desk, the order book, the board of names inside the door
            CellRect office = new CellRect(store.minX - 15, yard.maxZ - 12, 12, 9);
            if (!office.Overlaps(store.ExpandedBy(2)) && !office.Overlaps(shed.ExpandedBy(2)))
            {
                foreach (IntVec3 c in office) p.Clear(c);
                Walls(p, office, p.hi);
                Gap(p, new IntVec3(office.maxX, 0, office.CenterCell.z), false, 1);
                Put(p, F("LedgerDesk"), office.CenterCell.x, office.maxZ - 2); Put(p, F("Gasolier"), office.CenterCell.x, office.CenterCell.z);
                for (int x = office.minX + 2; x <= office.maxX - 2; x++) Most(p, names, x, office.minZ + 1, 0.8f);
            }
            // (round 102) the harbour the yard stands at the top of: a stone quay along the yard's open south side, posts for
            // bollards along it, and below it the harbour going down into the dark, the slips running on into it and the
            // yard's boats moored off the quay; round the other three sides the harbour town
            int qz = yard.minZ - 1;
            if (qz - 1 >= 12)
            {
                TerrainDef deep = G_T("OS_PitAbyss", p.lo);
                Func<int, bool> onSlip = delegate(int x) { foreach (int s in slipX) if (s + 4 < yard.maxX && Mathf.Abs(x - s) <= 4) return true; return false; };
                for (int x = 1; x < p.W - 1; x++)
                {
                    if (onSlip(x)) continue;
                    for (int z = 1; z <= qz; z++)
                    {
                        IntVec3 c = new IntVec3(x, 0, z);
                        if (!c.InBounds(p.map) || p.Middle(c)) continue;
                        if (z >= qz - 2) { if (Free(p, c)) p.Floor(c, p.hi); }                      // the quay's stones
                        else if (Free(p, c)) p.Floor(c, deep);                                     // the harbour
                    }
                    if (x % 9 == 4 && Free(p, new IntVec3(x, 0, qz - 1))) Post(p, new IntVec3(x, 0, qz - 1));   // a bollard
                }
                for (int x = yard.minX + 6; x + 2 < yard.maxX - 4; x += 7)
                {
                    if (onSlip(x) || onSlip(x + 1) || onSlip(x + 2)) continue;
                    if (Chance(0.6f)) PutBig(p, F("SunkDinghy"), new IntVec3(x, 0, qz - 7));        // moored off the quay
                }
            }
            tWarehouses = true;                                                                    // (round 139) the boatyard: the dock warehouses
            T_Around(p, new List<CellRect> { yard, Span(1, 1, p.W - 2, Mathf.Max(1, yard.minZ - 1)) });
            ClearDoors(p);
            Unshut(p);
            // (round 404) the yard's planking was bare between the buildings: shavings drifted out over it from the shed,
            // the slips and the saw pit, and tar spilled on the way down to the slips from the pots; only on the planking
            // itself, never on a slip's greased ways or the quay, nor beside anything standing; laid last, so nothing moves
            ThingDef shave = F("WoodShavings"), spill = F("TarSpills");
            for (int z = yard.minZ + 3; z < yard.maxZ - 2; z += 6)
                for (int x = yard.minX + 3; x < yard.maxX - 2; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetTerrain(p.map) != p.main || c.GetEdifice(p.map) != null) continue;
                    int slipD = 999;
                    foreach (int s in slipX) if (s + 4 < yard.maxX) slipD = Mathf.Min(slipD, Mathf.Abs(c.x - s));
                    bool nearShed = shed.ExpandedBy(8).Contains(c) || Span(px - 4, pz - 4, px + 14, pz + 8).Contains(c);
                    ThingDef what = slipD <= 10 && Chance(0.5f) ? spill : shave;
                    float chance = what == spill ? 1f : nearShed || slipD <= 10 ? 0.6f : 0.4f;
                    if (!Chance(chance)) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!p.In(q) || q.GetEdifice(p.map) != null || q.GetTerrain(p.map) != p.main) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            p.Rim(4f);
        }

        // THE DROWNED ICE-CREAM PARLOUR. "Black and white tiles, little wire chairs and round marble tables, a soda
        // fountain with its brass taps gone green, and long marble counters with tubs of ice cream under glass that has
        // never melted." A grand parlour on a sea front, sunk whole:
        //  - outside, the terrace along the front: café tables with two wire chairs each, lamp posts along the kerb;
        //  - inside, three doors with palms by them; the floor of little round marble tables, set a little askew, two,
        //    three or four wire chairs at each, some pulled out, some gone; a clear way up the middle to the counter;
        //    buttoned red booths down the side walls with a table between each pair;
        //  - the party room in the south-west corner: the tables pushed together into one long table, chairs down both
        //    sides, for a birthday nobody came back for;
        //  - across the back the long marble counters (PitParlour's, where the scoop is handed over), the soda fountains
        //    behind them against the wall, and through two doors the back room: freezer chests of tubs, the sinks.
        static void ParlourLayout(PitPlan p)
        {
            p.NoiseFloor(0.05f);
            int bw = Mathf.Min(p.W - 24, 124), bh = Mathf.Min(p.H - 50, 92);
            CellRect b = new CellRect(p.mid.x - bw / 2, p.mid.z - bh / 2 + 8, bw, bh);
            Walls(p, b, p.main);
            int cx = b.CenterCell.x;
            ThingDef counter = F(PitParlour.CounterDef), fountain = F("SodaFountain"), table = F("MarbleTable"), chair = F("WireChair"), booth = F("Booth"), tubs = F("IceTubs"), palm = F("PottedPalm");
            int[] doorsX = { cx, b.minX + 40, b.maxX - 22 };
            foreach (int gx in doorsX) { Gap(p, new IntVec3(gx, 0, b.minZ), true, 3); Put(p, palm, gx - 3, b.minZ + 1); Put(p, palm, gx + 3, b.minZ + 1); }
            // the terrace
            CellRect terrace = Span(b.minX, b.minZ - 14, b.maxX, b.minZ - 1);
            Fill(p, terrace, p.hi);
            for (int x = terrace.minX + 4; x <= terrace.maxX - 4; x += 8)
            {
                if (Mathf.Abs(x - cx) < 4 || Mathf.Abs(x - doorsX[1]) < 4 || Mathf.Abs(x - doorsX[2]) < 4) continue;
                int z = terrace.minZ + 6 + Rand.Range(-1, 2);
                if (Chance(0.1f)) continue;
                Put(p, F("CafeTable"), x, z); Most(p, chair, x - 1, z, 0.85f); Most(p, chair, x + 1, z, 0.85f);
            }
            for (int x = terrace.minX + 2; x <= terrace.maxX - 2; x += 12) Put(p, F("IronLamppost"), x, terrace.minZ + 1);   // lamp posts on the kerb, lit at dusk (round 52)
            Put(p, F("IceCreamKiosk"), terrace.maxX - 3, terrace.minZ + 9);                                                   // the kiosk for the beach trade
            // the back room and the servery
            int back = b.maxZ - 9, ctrZ = back - 4;
            HWall(p, b.minX, b.maxX, back);
            Gap(p, new IntVec3(b.minX + 8, 0, back), true, 1); Gap(p, new IntVec3(b.maxX - 8, 0, back), true, 1);
            Fill(p, Span(b.minX + 1, ctrZ + 1, b.maxX - 1, back - 1), p.hi);
            for (int x = b.minX + 4; x <= b.maxX - 4; x++) if ((x - b.minX) % 30 > 3) Put(p, counter, x, ctrZ);     // the long counters, a way round each end
            for (int x = b.minX + 12; x <= b.maxX - 12; x += 10) Put(p, fountain, x, back - 1);
            CellRect room = Span(b.minX, back, b.maxX, b.maxZ);
            for (int x = room.minX + 2; x <= room.maxX - 2; x += 2) Most(p, tubs, x, room.maxZ - 1, 0.9f);
            for (int x = room.minX + 14; x <= room.maxX - 14; x += 3) Most(p, tubs, x, room.minZ + 4, 0.7f);
            Put(p, F("Sink"), room.minX + 2, room.minZ + 4); Put(p, F("Sink"), room.maxX - 2, room.minZ + 4);
            // the party room, south-west
            CellRect party = Span(b.minX, b.minZ, b.minX + 28, b.minZ + 22);
            VWall(p, party.maxX, party.minZ, party.maxZ); HWall(p, party.minX, party.maxX, party.maxZ);
            Gap(p, new IntVec3(party.maxX, 0, party.minZ + 6), false, 3); Gap(p, new IntVec3(party.CenterCell.x, 0, party.maxZ), true, 3);
            int pz = party.CenterCell.z;
            for (int x = party.minX + 5; x <= party.maxX - 5; x++)
            {
                Put(p, table, x, pz);
                if (x % 2 == 0) { Most(p, chair, x, pz + 1, 0.85f); Most(p, chair, x, pz - 1, 0.85f); }
            }
            Put(p, chair, party.minX + 4, pz); Put(p, chair, party.maxX - 4, pz);
            Put(p, palm, party.minX + 1, party.maxZ - 1); Put(p, palm, party.maxX - 1, party.minZ + 1);
            for (int x = party.minX + 3; x <= party.maxX - 3; x += 4) Most(p, booth, x, party.maxZ - 1, 0.7f);
            // the booths down the side walls
            for (int z = b.minZ + 4; z < ctrZ - 4; z += 5)
            {
                if (z > party.maxZ + 1) { Put(p, booth, b.minX + 1, z); Put(p, table, b.minX + 1, z + 1); Put(p, booth, b.minX + 1, z + 2); }
                Put(p, booth, b.maxX - 1, z); Put(p, table, b.maxX - 1, z + 1); Put(p, booth, b.maxX - 1, z + 2);
            }
            // the floor of little round tables, a little askew, a clear way up the middle
            for (int z = b.minZ + 6; z < ctrZ - 4; z += 7)
                for (int x = b.minX + 7; x < b.maxX - 5; x += 7)
                {
                    int tx = x + Rand.Range(-1, 2), tz = z + Rand.Range(-1, 2);
                    if (party.ExpandedBy(2).Contains(new IntVec3(tx, 0, tz)) || Mathf.Abs(tx - cx) < 4 || new IntVec3(tx, 0, tz).InHorDistOf(p.mid, 12f) || Chance(0.08f)) continue;
                    Put(p, table, tx, tz);
                    int seats = Rand.Range(2, 5);
                    Most(p, chair, tx - 1, tz, 0.9f); Most(p, chair, tx + 1, tz, 0.9f);
                    if (seats >= 3) Most(p, chair, tx, tz + 1, 0.85f);
                    if (seats >= 4) Most(p, chair, tx, tz - 1, 0.85f);
                    if (Chance(0.15f)) Put(p, chair, tx + Rand.Range(2, 4), tz - 2);                      // one pushed back and left
                }
            // (round 85) the ice-cream parlour stands in its town: the street past its terrace, the terraces round about
            tSeaside = true;                                                                       // (round 147) the ice-cream parlour stands on the front
            T_Around(p, new List<CellRect> { b, terrace });
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }
    }
}
