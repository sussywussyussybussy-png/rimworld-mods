using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 9 of the perfect cesspit: the drowned dairy, which was a grid of identical rooms.
// Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED DAIRY. "Cool slate shelves with the milk pans still on them, the churns and the butter-worker, the
        // separator with its handle, the pails on their hooks, and in the cheese room by the press sixteen cheeses." A farm,
        // and its dairy is the heart of it:
        //  - the cobbled farmyard round the hole, the trough by it, the hay cart waiting to be unloaded;
        //  - north, out of the sun, the dairy range: the pail room (pails on their hooks, the sinks), the dairy itself
        //    (slate shelves of milk pans all round, the separator, the churns, the butter-worker, the full churns by the
        //    door), the cheese room (the press, the shelves of named cheeses);
        //  - east, the byre: stalls down both sides of the feed walk, each with its cow's name over it (the herd comes in
        //    at night: PitNightShift), the muck channel, the calf pens at the end;
        //  - west, the farmhouse: the kitchen (the range, the long table, the dresser), the parlour, the front garden; and
        //    the orchard behind;
        //  - south, the cart shed (the milk float), the hay barn, the gate, the lane with the milk stand at the end of the
        //    track and a milestone; round it all, the fields behind their hedges, pasture and hay and plough.
        static void DairyLayout(PitPlan p)
        {
            p.ownExtras = true;
            int mx = p.mid.x, mz = p.mid.z;
            CellRect site = p.Inset(6);
            TerrainDef tiles = p.main, cobble = p.hi, muck = p.lo, grass = C_Terrain("OS_PitParkLawn", p.lo);
            foreach (IntVec3 c in site) if (!p.Middle(c) && c.GetEdifice(p.map) == null) p.Floor(c, grass);

            // the yard
            CellRect yard = Span(mx - 24, mz - 18, mx + 24, mz + 16);
            Fill(p, yard, cobble);
            Put(p, F("WaterTrough"), mx + 8, mz + 2); Put(p, F("WaterTrough"), mx + 8, mz + 3);
            PutBig(p, F("HayCart"), new IntVec3(mx - 12, 0, mz - 8));

            // north: the dairy range
            CellRect N = Span(mx - 24, mz + 16, mx + 24, mz + 32);
            Walls(p, N, tiles);
            VWall(p, mx - 10, N.minZ, N.maxZ); VWall(p, mx + 12, N.minZ, N.maxZ);
            Gap(p, new IntVec3(mx - 17, 0, N.minZ), true, 1); Gap(p, new IntVec3(mx, 0, N.minZ), true, 3); Gap(p, new IntVec3(mx + 18, 0, N.minZ), true, 1);
            Gap(p, new IntVec3(mx - 10, 0, mz + 24), false, 1); Gap(p, new IntVec3(mx + 12, 0, mz + 24), false, 1);
            // the pail room
            for (int x = N.minX + 2; x <= mx - 12; x += 2) Put(p, F("PailRack"), x, N.maxZ - 1);
            Put(p, F("Sink"), N.minX + 1, mz + 21); Put(p, F("Sink"), N.minX + 1, mz + 25);
            // the dairy: slate shelves all round, the separator, the churns, the butter-worker, full churns by the door
            for (int x = mx - 8; x <= mx + 10; x++) Put(p, F("SlateShelf"), x, N.maxZ - 1);
            for (int z = N.minZ + 3; z <= N.maxZ - 3; z += 2) { Put(p, F("SlateShelf"), mx - 9, z); Put(p, F("SlateShelf"), mx + 11, z); }
            Put(p, F("Separator"), mx, mz + 26); Put(p, F("ButterWorker"), mx + 4, mz + 22);
            Put(p, F("ButterChurn"), mx - 5, mz + 22); Put(p, F("ButterChurn"), mx - 5, mz + 26);
            Put(p, F("MilkChurn"), mx - 3, N.minZ + 1); Put(p, F("MilkChurn"), mx + 3, N.minZ + 1);
            // the cheese room
            for (int x = mx + 14; x <= N.maxX - 2; x += 2) Put(p, F("CheeseShelf"), x, N.maxZ - 1);
            for (int z = N.minZ + 3; z <= N.maxZ - 4; z += 2) Put(p, F("CheeseShelf"), N.maxX - 1, z);
            Put(p, F(PitDairy.PressDef), mx + 17, mz + 24);
            // what the dairy still holds: milk in the churns' pails on the dairy floor, cheeses on the cheese-room floor
            for (int k = 0; k < 7; k++) PitLoot.Items(p, "Milk", 6, 14, new IntVec3(Rand.Range(mx - 7, mx + 10), 0, Rand.Range(N.minZ + 2, N.maxZ - 2)));
            for (int k = 0; k < 5; k++) PitLoot.Items(p, "@cheese", 2, 6, new IntVec3(Rand.Range(mx + 14, N.maxX - 2), 0, Rand.Range(N.minZ + 2, N.maxZ - 3)));

            // east: the byre
            CellRect B = Span(mx + 24, mz - 18, mx + 42, mz + 32);
            Walls(p, B, cobble);
            int walk = B.CenterCell.x;
            for (int z = B.minZ + 1; z < B.maxZ; z++) { p.Floor(new IntVec3(walk, 0, z), tiles); p.Floor(new IntVec3(walk - 1, 0, z), tiles); p.Floor(new IntVec3(B.minX + 5, 0, z), muck); p.Floor(new IntVec3(B.maxX - 5, 0, z), muck); }
            Gap(p, new IntVec3(B.minX, 0, mz), false, 3); Gap(p, new IntVec3(B.maxX, 0, mz + 20), false, 3); Gap(p, new IntVec3(walk, 0, B.maxZ), true, 3);
            int calves = B.minZ + 9;
            for (int z = calves + 2; z <= B.maxZ - 2; z += 2) { Put(p, F("CowStall"), B.minX + 2, z); Put(p, F("CowStall"), B.maxX - 2, z); }
            HWall(p, B.minX, B.maxX, calves); Gap(p, new IntVec3(walk, 0, calves), true, 2);
            for (int x = B.minX + 2; x <= B.maxX - 2; x += 4) for (int z = B.minZ + 2; z < calves; z += 3) if (Mathf.Abs(x - walk) > 1) Post(p, new IntVec3(x, 0, z));   // the calf pens' hurdles
            Put(p, F("WaterTrough"), walk, B.minZ + 2);

            // west: the farmhouse, its front garden, the orchard behind
            CellRect H = Span(mx - 44, mz - 12, mx - 24, mz + 12);
            Walls(p, H, tiles);
            HWall(p, H.minX, H.maxX, mz);
            Gap(p, new IntVec3(H.maxX, 0, mz + 6), false, 1); Gap(p, new IntVec3(mx - 34, 0, mz), true, 1); Gap(p, new IntVec3(H.minX, 0, mz - 6), false, 1);
            Put(p, F("Stove"), H.minX + 2, H.maxZ - 1); Put(p, F("FarmDresser"), H.maxX - 3, H.maxZ - 1);
            Put(p, F("FarmTable"), mx - 34, mz + 6); Put(p, F("FarmTable"), mx - 33, mz + 6);
            foreach (int dx in new[] { -36, -34, -32, -30 }) { Put(p, F("BentwoodChair"), mx + dx, mz + 4); Put(p, F("BentwoodChair"), mx + dx, mz + 8); }
            Put(p, F("Sink"), H.minX + 1, mz + 3);
            Put(p, F("FarmDresser"), H.minX + 3, mz - 1); Put(p, F("BentwoodChair"), mx - 30, mz - 5); Put(p, F("BentwoodChair"), mx - 28, mz - 6); Put(p, F("FlowerUrn"), H.maxX - 1, H.minZ + 1);
            CellRect garden = Span(H.minX - 10, H.minZ, H.minX, H.maxZ);
            foreach (IntVec3 c in garden.EdgeCells) if (c.x == garden.minX && Mathf.Abs(c.z - (mz - 6)) > 1) Post(p, c);
            Strip(p, new Vector3(garden.minX, 0f, mz - 5.5f), new Vector3(H.minX, 0f, mz - 5.5f), 2f, cobble);
            for (int z = garden.minZ + 2; z <= garden.maxZ - 2; z += 3) Most(p, F("BeanCanes"), garden.minX + 3, z, 0.6f);
            CellRect orch = Span(mx - 60, mz + 14, mx - 26, mz + 44);
            for (int x = orch.minX + 3; x <= orch.maxX - 2; x += 6)
                for (int z = orch.minZ + 3; z <= orch.maxZ - 2; z += 6) Most(p, F("AppleTree"), x + ((z / 6) & 1) * 3, z, 0.85f);

            // south: the cart shed, the hay barn, the gate and the lane
            CellRect cart = Span(mx - 24, mz - 30, mx - 4, mz - 18), barn = Span(mx + 6, mz - 30, mx + 24, mz - 18);
            Walls(p, cart, cobble); Walls(p, barn, cobble);
            for (int x = cart.minX + 1; x < cart.maxX; x++) p.Clear(new IntVec3(x, 0, cart.maxZ));   // open to the yard
            for (int x = barn.minX + 1; x < barn.maxX; x++) p.Clear(new IntVec3(x, 0, barn.maxZ));
            PutBig(p, F("MilkFloat"), new IntVec3(mx - 18, 0, mz - 24)); PutBig(p, F("MilkFloat"), new IntVec3(mx - 10, 0, mz - 24));
            for (int x = barn.minX + 2; x <= barn.maxX - 2; x += 2) for (int z = barn.minZ + 2; z <= barn.minZ + 6; z += 2) Most(p, F("HayBales"), x, z, 0.85f);
            int laneZ = mz - 36;
            Strip(p, new Vector3(mx + 0.5f, 0f, mz - 18), new Vector3(mx + 0.5f, 0f, laneZ), 5f, cobble);   // the gateway and the track
            Fill(p, Span(site.minX, laneZ - 2, site.maxX, laneZ + 2), muck);
            Put(p, F("MilkStand"), mx + 5, laneZ + 4); Put(p, F("Milestone"), mx - 8, laneZ + 3);
            Put(p, F("FieldGate"), mx - 3, mz - 30); Put(p, F("FieldGate"), mx + 3, mz - 30);

            // the fields round about, behind their hedges
            bool[] m = R3_Mask(p);
            R3_Keep(p, m, Span(mx - 62, mz - 33, mx + 44, mz + 46));
            R3_Keep(p, m, Span(site.minX, laneZ - 3, site.maxX, laneZ + 3));
            TerrainDef keepMain = p.main;
            p.main = grass;
            R3_Farmland(p, m, Span(site.minX, site.minZ, site.maxX, laneZ - 4), 26, 48);
            R3_Farmland(p, m, Span(site.minX, laneZ + 4, site.maxX, site.maxZ), 26, 48);
            p.main = keepMain;
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            // (round 450) the farm was still a sixth bare: straw pulled off the hay cart and the barn's bales and trodden
            // about the farmyard; and out on the grass, the pastures', the cow pats, and patches of buttercups and white
            // clover. After the rim, so the rim is as it was. Never in the house, the dairy, the byre or the sheds, near
            // the middle, or crowding what is down
            ThingDef strawD = F("StrawWisps"), patsD = F("CowPats"), cupsD = F("Buttercups");
            CellRect[] keepOut = { N, B, H, cart, barn, garden };
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    bool kept = false;
                    for (int r = 0; r < keepOut.Length && !kept; r++) if (keepOut[r].ExpandedBy(1).Contains(c)) kept = true;
                    if (kept) continue;
                    TerrainDef under = c.GetTerrain(p.map);
                    ThingDef what = null;
                    if (under == cobble) { if (yard.Contains(c) && Chance(0.4f)) what = strawD; }
                    else if (under == grass) { float roll = Rand.Value; if (roll < 0.12f) what = patsD; else if (roll < 0.24f) what = cupsD; }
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
            // (round 514) the pasture round the farm was still bare in great patches between the cow pats and the buttercups:
            // thistles the cows will not eat, standing up purple out of the grass; the hoofprints where the herd came in to
            // be milked, trodden deep in lines towards the byre; and here and there a three-legged milking stool left out in
            // the grass, a pail tipped beside it. On the grass only, never in the house, the dairy, the byre or the sheds,
            // nor near the middle, nor crowding what is down
            ThingDef thistleD = F("Thistles"), hoofD = F("HoofPrints"), stoolD = F("MilkingStools");
            for (int z = 8; thistleD != null && hoofD != null && stoolD != null && z < p.H - 8; z += 4)
                for (int x = 8; x < p.W - 8; x += 4)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 1.5f) || c.GetTerrain(p.map) != grass) continue;
                    bool kept = false;
                    for (int r = 0; r < keepOut.Length && !kept; r++) if (keepOut[r].ExpandedBy(1).Contains(c)) kept = true;
                    if (kept) continue;
                    float roll = Rand.Value;
                    float toByre = (c.ToVector3() - B.CenterVector3).magnitude;
                    ThingDef what;
                    if (roll < (toByre < 40f ? 0.2f : 0.08f)) what = hoofD;
                    else if (roll < 0.30f) what = thistleD;
                    else if (roll < 0.32f) what = stoolD;
                    else continue;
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
    }
}
