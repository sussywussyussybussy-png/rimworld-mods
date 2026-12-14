using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 20 of the perfect cesspit: the drowned toyshop, which was one box with 2,928 toy shelves in a grid
// and the hole among them. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED TOYSHOP. "Honey-coloured boards between tall wooden shelves going up into the dark, and on every shelf
        // the toys ... robots walking to the edges of the shelves, drummers drumming, tops spinning, a rocking horse in the
        // window rocking by itself. Somewhere at the back a dolls' house has its lights on." A great toy emporium, a grid of
        // three by three:
        //  - in the middle, round the hole, the hall under the dome: a model railway going round the hole on its tables,
        //    jack-in-the-boxes about the floor (shut by day, sprung at night: PitNightShift);
        //  - at the front, the entrance: the street doors, the windows either side with the rocking horses in them, the
        //    counter;
        //  - round the hall, the departments, each opening on to it: tin toys (aisles of shelves: PitToyshop, where a diver
        //    winds a toy), trains (tables of them), the games room, the stockroom, the toymaker's workshop
        //    (OS_PitFeature_ToymakerBench: wood, steel, clockwork, taken apart), and at the back, the room where the dolls'
        //    house stands with its lights on;
        //  - outside, the street and its lamps.
        static void ToyshopLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int mx = p.mid.x, mz = p.mid.z;
            ThingDef shelf = F(PitToyshop.ShelfDef), horse = F(PitToyshop.HorseDef), dolls = F(PitToyshop.DollsDef), train = F("TrainTable"),
                jack = F("JackInTheBox"), bench = F("ToymakerBench"), tools = F("ToolRack"), counter = F("Counter"), lamp = F("IronLamppost"),
                seat = F("Bench");
            ThingDef top = F("TinTop"), fort = F("SoldierFort"), teddies = F("TeddyPile"), puppets = F("PuppetTheatre");      // round 590
            if (top == null) top = jack;
            int hw = Mathf.Min(p.W - 40, 156) / 2, hh = Mathf.Min(p.H - 52, 130) / 2;
            int cw = Mathf.Max(Mathf.CeilToInt(p.keep) + 13, (2 * hw) / 6);              // half the middle column's width
            int ch = Mathf.Max(Mathf.CeilToInt(p.keep) + 11, (2 * hh) / 6);
            int[] xs = { mx - hw, mx - cw, mx + cw, mx + hw };
            int[] zs = { mz - hh, mz - ch, mz + ch, mz + hh };
            CellRect b = Span(xs[0], zs[0], xs[3], zs[3]);
            Walls(p, b, p.main);
            // the inner walls: every room but the entrance is walled off from the hall
            VWall(p, xs[1], zs[0], zs[3]); VWall(p, xs[2], zs[0], zs[3]);
            HWall(p, xs[0], xs[1], zs[1]); HWall(p, xs[2], xs[3], zs[1]);
            HWall(p, xs[0], xs[3], zs[2]);
            Func<int, int, CellRect> Room = delegate(int i, int j) { return Span(xs[i] + 1, zs[j] + 1, xs[i + 1] - 1, zs[j + 1] - 1); };
            int zm0 = (zs[0] + zs[1]) / 2, zm2 = (zs[2] + zs[3]) / 2, xm0 = (xs[0] + xs[1]) / 2, xm2 = (xs[2] + xs[3]) / 2;
            // the doors: each department on to the hall or the entrance, and the corner rooms through to their neighbours
            Gap(p, new IntVec3(xs[1], 0, mz), false, 5); Gap(p, new IntVec3(xs[2], 0, mz), false, 5);          // west, east
            Gap(p, new IntVec3(mx, 0, zs[2]), true, 7);                                                         // the back
            Gap(p, new IntVec3(xs[1], 0, zm0), false, 3); Gap(p, new IntVec3(xs[2], 0, zm0), false, 3);        // the front corners
            Gap(p, new IntVec3(xs[1], 0, zm2), false, 3); Gap(p, new IntVec3(xs[2], 0, zm2), false, 3);        // the back corners
            Gap(p, new IntVec3(xm0, 0, zs[1]), true, 3); Gap(p, new IntVec3(xm2, 0, zs[1]), true, 3);
            Gap(p, new IntVec3(xm0, 0, zs[2]), true, 3); Gap(p, new IntVec3(xm2, 0, zs[2]), true, 3);
            Gap(p, new IntVec3(mx, 0, zs[0]), true, 5);                                                         // the street doors

            // ---- the hall under the dome: the railway round the hole, the jack-in-the-boxes
            CellRect hall = Span(xs[1] + 1, zs[0] + 1, xs[2] - 1, zs[2] - 1);
            foreach (IntVec3 c in hall) p.Floor(c, p.hi);
            p.Ring(p.MidV, p.keep + 1.5f, 0, 0f, delegate(IntVec3 q) { if (!p.Solid(q)) p.Floor(q, p.lo); });
            for (float a = 0f; a < 360f; a += 20f) { IntVec3 c = At(p, a, p.keep + 5f); Put(p, train, c.x, c.z); }
            for (float a = 10f; a < 360f; a += 40f) { IntVec3 c = At(p, a, p.keep + 9f); Put(p, jack, c.x, c.z); }
            for (float a = 30f; a < 360f; a += 60f) { IntVec3 c = At(p, a, p.keep + 12f); if (Chance(0.6f)) Put(p, top, c.x, c.z); }     // (round 590) big tin tops spun out across the floor and fallen over
            // ---- the entrance: the windows either side of the doors, the counter
            for (int x = hall.minX; x <= hall.maxX; x++) for (int z = zs[0] + 1; z <= zs[0] + 3; z++) if (Mathf.Abs(x - mx) > 3) p.Floor(new IntVec3(x, 0, z), p.main);
            Put(p, horse, mx - 7, zs[0] + 2); Put(p, horse, mx + 7, zs[0] + 2);
            Put(p, jack, mx - 11, zs[0] + 2); Put(p, jack, mx + 11, zs[0] + 2);
            for (int x = hall.minX + 1; x <= hall.maxX - 1; x += 3) if (Mathf.Abs(x - mx) > 13) Put(p, shelf, x, zs[0] + 2);
            for (int z = zs[0] + 7; z <= zs[0] + 11; z++) { Put(p, counter, hall.maxX - 4, z); }
            Put(p, seat, hall.minX + 2, zs[0] + 8); Put(p, seat, hall.minX + 2, zs[0] + 10);
            // islands of low shelves on the shop floor between the doors and the railway, a jack-in-the-box on the end of each
            Action<CellRect> Islands = delegate(CellRect r)
            {
                for (int x = r.minX; x + 2 <= r.maxX; x += 7)
                    for (int z = r.minZ; z <= r.maxZ; z += 5)
                    {
                        IntVec3 c = new IntVec3(x + 1, 0, z);
                        if (c.InHorDistOf(p.mid, p.keep + 12f) || !Chance(0.8f)) continue;
                        Put(p, shelf, x, z); Put(p, shelf, x + 1, z); Put(p, shelf, x + 2, z);
                        if (Chance(0.3f)) Put(p, jack, x + 3, z);
                    }
            };
            Islands(Span(hall.minX + 5, zs[0] + 7, hall.maxX - 8, mz - 2));

            // ---- the tin toys (front west) and the stockroom (front east): aisles of tall shelves
            Action<CellRect, int, float> Aisles = delegate(CellRect r, int step, float fill)
            {
                int midZ = r.CenterCell.z;
                for (int x = r.minX + 3; x + 1 <= r.maxX - 3; x += step)
                    for (int z = r.minZ + 3; z <= r.maxZ - 3; z++)
                    {
                        if (Mathf.Abs(z - midZ) <= 1) continue;                      // the cross aisle
                        Most(p, shelf, x, z, fill); Most(p, shelf, x + 1, z, fill);
                    }
                for (int z = r.minZ + 2; z <= r.maxZ - 2; z += 2) { Most(p, shelf, r.minX, z, 0.8f); Most(p, shelf, r.maxX, z, 0.8f); }
            };
            CellRect tin = Room(0, 0), stock = Room(2, 0);
            Fill(p, tin, p.main); Fill(p, stock, p.lo);
            Aisles(tin, 6, 0.9f);
            Aisles(stock, 5, 0.55f);
            // ---- the trains (west): tables of them, and the games room (east): jack-in-the-boxes and shelves round the walls
            CellRect trains = Room(0, 1), games = Room(2, 1);
            Fill(p, trains, p.main); Fill(p, games, p.main);
            // (round 590) the toy soldiers' fort in the middle of the trains, the puppet theatre at the head of the games room
            Put(p, fort, trains.CenterCell.x, trains.CenterCell.z + 1);
            Put(p, puppets, games.CenterCell.x, games.maxZ - 3);
            for (int x = trains.minX + 3; x <= trains.maxX - 3; x += 5)
                for (int z = trains.minZ + 3; z <= trains.maxZ - 3; z += 5) if (Mathf.Abs(z - mz) > 2 || x < trains.maxX - 6) Most(p, train, x, z, 0.85f);
            for (int x = games.minX + 4; x <= games.maxX - 4; x += 6)
                for (int z = games.minZ + 3; z <= games.maxZ - 3; z += 5) if ((Mathf.Abs(z - mz) > 2 || x > games.minX + 6) && !(Mathf.Abs(x - games.CenterCell.x) <= 3 && z >= games.maxZ - 6)) Most(p, ((x - games.minX) / 6 + (z - games.minZ) / 5) % 3 == 0 ? top : jack, x, z, 0.7f);
            for (int x = games.minX + 1; x <= games.maxX - 1; x += 2) { Most(p, shelf, x, games.minZ, 0.8f); Most(p, shelf, x, games.maxZ, 0.8f); }
            // ---- the back: the toymaker's workshop (east), the dolls' house room (middle), the second stockroom (west)
            CellRect work = Room(2, 2), dollsRoom = Room(1, 2), back = Room(0, 2);
            Fill(p, work, p.lo); Fill(p, dollsRoom, p.main); Fill(p, back, p.main);
            // (round 590) the teddy bears, drowned in heaps in the corners of the dolls' house room and the back stockroom
            foreach (CellRect tr in new[] { dollsRoom, back })
            {
                Most(p, teddies, tr.minX + 2, tr.minZ + 2, 0.85f); Most(p, teddies, tr.maxX - 2, tr.minZ + 2, 0.85f);
                Most(p, teddies, tr.minX + 2, tr.maxZ - 2, 0.6f); Most(p, teddies, tr.maxX - 2, tr.maxZ - 2, 0.6f);
            }
            for (int x = work.minX + 3; x <= work.maxX - 3; x += 5)
                for (int z = work.minZ + 4; z <= work.maxZ - 3; z += 6) Most(p, bench, x, z, 0.85f);
            for (int x = work.minX + 1; x <= work.maxX - 1; x += 3) Most(p, tools, x, work.maxZ, 0.8f);
            Put(p, dolls, mx, dollsRoom.maxZ - 3);
            for (int x = dollsRoom.minX + 1; x <= dollsRoom.maxX - 1; x += 2) if (Mathf.Abs(x - mx) > 3) Most(p, shelf, x, dollsRoom.maxZ, 0.9f);
            Put(p, horse, dollsRoom.minX + 3, dollsRoom.CenterCell.z); Put(p, seat, mx - 3, dollsRoom.minZ + 4); Put(p, seat, mx + 3, dollsRoom.minZ + 4);
            Islands(Span(dollsRoom.minX + 4, dollsRoom.minZ + 7, mx - 8, dollsRoom.maxZ - 4));
            Islands(Span(mx + 6, dollsRoom.minZ + 7, dollsRoom.maxX - 4, dollsRoom.maxZ - 4));
            Aisles(back, 6, 0.85f);

            // ---- the street outside (round 71): the toyshop stands in its town, the high street past its windows, the
            // terraces round about
            tHighStreet = true;                                                                    // (round 135) the toyshop stands on a high street
            T_Around(p, new List<CellRect> { b });

            ClearDoors(p);
            p.Rim(4f);
            Unshut(p);
        }
    }
}
