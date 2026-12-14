using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 19 of the perfect cesspit: the drowned bowling alley, which was a box far bigger than its lanes, with
// the back of every lane walled shut and the ground behind the walls sealed off. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED BOWLING ALLEY. "Long maple lanes gone dull and pale under the water, gutters either side, the pins
        // still standing at the far ends where nobody reset them, a ball return, racks of balls, hired shoes in pigeonholes,
        // and over every lane a scoreboard ... Somewhere, very faintly, the sound of pins going down." The user's own note
        // (11 Dec): "just endless corridors" - so it is still one concourse across the middle and the lanes running off it
        // north and south, but now:
        //  - the building fits its lanes, and the lanes run as long as the layer lets them;
        //  - behind the pins, the machinery: a pinsetter for every lane (OS_PitFeature_Pinsetter) in a long dark room, which
        //    the service passages down either side of the lanes reach from the concourse;
        //  - on the concourse, the hole in the middle; the shoe hire at the doors end (the pigeonholes, a counter); the ball
        //    racks; the benches at the heads of the lanes; the lane bar at the far end (OS_PitFeature_LaneBar);
        //  - outside the doors, the street, the lamps, and the neon sign, dark by day and lit at night (PitNightShift).
        static void LanesLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int mx = p.mid.x, mz = p.mid.z;
            ThingDef lane = F(PitLanes.LaneDef), pins = F("PinDeck"), ret = F("BallReturn"), balls = F("BallRack"), shoes = F("ShoeRack"),
                bench = F("Bench"), setter = F("Pinsetter"), bar = F("LaneBar"), sign = F("BowlingSign"), counter = F("Counter"),
                lamp = F("IronLamppost");
            int half = 10;
            int len = Mathf.Clamp(p.H / 2 - half - 26, 16, 64);
            int bw = Mathf.Min(p.W - 40, 150);
            CellRect b = Span(mx - bw / 2, mz - half - len - 8, mx + bw / 2, mz + half + len + 8);
            Walls(p, b, p.hi);
            int sw = b.minX + 4, se = b.maxX - 4;                     // the walls between the service passages and the lanes
            // the concourse
            for (int z = mz - half; z <= mz + half; z++) for (int x = b.minX + 1; x < b.maxX; x++) p.Floor(new IntVec3(x, 0, z), p.hi);
            p.Ring(p.MidV, p.keep + 1.5f, 0, 0f, delegate(IntVec3 q) { if (!p.Solid(q)) p.Floor(q, p.lo); });

            for (int dir = -1; dir <= 1; dir += 2)
            {
                int start = mz + dir * (half + 1);
                int back = start + dir * (len + 1);                     // the first row behind the pins
                int wallZ = start + dir * (len + 7);                    // the building's end wall
                // the service passages, walled off from the lanes, and the machinery room behind the pins
                for (int s = 0; s <= len; s++) { p.Wall(new IntVec3(sw, 0, start + dir * s)); p.Wall(new IntVec3(se, 0, start + dir * s)); }
                for (int s = 0; s < 6; s++)
                    for (int x = b.minX + 1; x < b.maxX; x++) p.Floor(new IntVec3(x, 0, back + dir * s), p.lo);
                for (int s = 0; s <= len; s++)
                    for (int k = 1; k <= 3; k++) { p.Floor(new IntVec3(b.minX + k, 0, start + dir * s), p.lo); p.Floor(new IntVec3(b.maxX - k, 0, start + dir * s), p.lo); }
                int li = 0;
                for (int x0 = sw + 2; x0 + 3 < se - 1; x0 += 5, li++)
                {
                    for (int s = 0; s <= len; s++)
                    {
                        int z = start + dir * s;
                        p.Floor(new IntVec3(x0, 0, z), p.lo); p.Floor(new IntVec3(x0 + 3, 0, z), p.lo);                  // the gutters
                        p.Floor(new IntVec3(x0 + 1, 0, z), p.main); p.Floor(new IntVec3(x0 + 2, 0, z), p.main);          // the maple
                    }
                    Put(p, lane, x0 + 1, start + dir);
                    if (li % 2 == 1) Put(p, ret, x0 - 1, start + dir * 2);
                    Put(p, pins, x0 + 1, start + dir * len);
                    Put(p, setter, x0 + 1, back + dir * 2);
                    // the divider between this pair of lanes and the next, down at the pin end
                    for (int s = len - 4; s <= len; s++) p.Wall(new IntVec3(x0 + 4, 0, start + dir * s));
                }
                // the benches at the heads of the lanes, the ball racks behind them
                for (int x = sw + 2; x < se - 1; x++)
                {
                    if (Mathf.Abs(x - mx) <= p.keep + 3) continue;
                    if ((x - sw) % 3 != 0 && Chance(0.7f)) Put(p, bench, x, mz + dir * (half - 2));
                }
                for (int x = sw + 4; x < se - 3; x += 7) if (Mathf.Abs(x - mx) > p.keep + 4) Put(p, balls, x, mz + dir * (half - 5));
            }
            // the shoe hire at the doors end, the bar at the far end
            for (int z = mz - 4; z <= mz + 4; z++) if (Mathf.Abs(z - mz) > 3) Put(p, shoes, b.minX + 1, z);
            for (int z = mz - 5; z <= mz + 5; z++) if (Mathf.Abs(z - mz) >= 3) Put(p, counter, b.minX + 6, z);
            for (int x = b.minX + 2; x <= b.minX + 5; x++) { Put(p, shoes, x, mz + 7); Put(p, shoes, x, mz - 7); }
            for (int z = mz - 6; z <= mz + 6; z += 2) Put(p, bar, b.maxX - 6, z);
            for (int z = mz - 6; z <= mz + 6; z += 4) Put(p, bench, b.maxX - 9, z);
            // the doors, and the street outside them
            Gap(p, new IntVec3(b.minX, 0, mz), false, 5);
            for (int z = mz - half; z <= mz + half; z++)
                for (int x = b.minX - 12; x < b.minX; x++)
                {
                    IntVec3 c = new IntVec3(x, 0, z);
                    if (!p.In(c)) continue;
                    p.Clear(c); p.Floor(c, p.hi);
                }
            Put(p, sign, b.minX - 1, mz + 4); Put(p, sign, b.minX - 1, mz - 4);
            for (int z = mz - half; z <= mz + half; z += 7) Most(p, lamp, b.minX - 10, z, 0.9f);
            // (round 71) the alley stands in its town: the terraces round about, the street past its doors running on into them
            tTheatre = true;                                                                       // (round 138) the bowling lanes stands in theatre-land
            T_Around(p, new List<CellRect> { b, Span(b.minX - 12, mz - half, b.minX - 1, mz + half) });
            // the service doors at the far end of the concourse, too
            Gap(p, new IntVec3(b.maxX, 0, mz + half - 2), false, 3);

            ClearDoors(p);
            p.Rim(4f);
            Unshut(p);
            // (round 388) the strays out on the long maple: a ball stopped halfway, pins rolled back up the lane, a ball sunk
            // into the swollen boards. Every seventh row or so of each lane, never at the lane's head or by the pins.
            ThingDef stray = F("LaneStrays");
            TerrainDef maple = DefDatabase<TerrainDef>.GetNamedSilentFail(PitLanes.Floor);
            if (stray != null && maple != null)
                foreach (IntVec3 c in p.map.AllCells)
                {
                    if (c.GetTerrain(p.map) != maple) continue;
                    IntVec3 w = c + IntVec3.West;
                    if (!w.InBounds(p.map) || w.GetTerrain(p.map) == maple) continue;                    // the left board of each lane
                    int along = Mathf.Abs(c.z - mz) - half;
                    if (along < 5 || along > len - 4 || (along + c.x) % 7 != 0) continue;
                    if (!Chance(0.4f)) continue;
                    IntVec3 at = Chance(0.5f) ? c : c + IntVec3.East;
                    if (p.Solid(at) || at.GetEdifice(p.map) != null || !G_Room(p, stray, at, 1) || !G_Joined(p, at, 60)) continue;
                    Put(p, stray, at.x, at.z);
                }
            // (round 507) the scoreboards that hung over every lane, come down: a screen face down across the boards and the
            // gutter, its cables trailing. A few to a lane, out in the long middle the strays leave bare; never by the head,
            // never by the pins.
            ThingDef board = F("FallenScoreboards");
            if (board != null)
                for (int dir = -1; dir <= 1; dir += 2)
                    for (int x0 = sw + 2; x0 + 3 < se - 1; x0 += 5)
                        for (int along = 8 + Rand.RangeInclusive(0, 4); along <= len - 8; along += 10 + Rand.RangeInclusive(0, 4))
                        {
                            if (!Chance(0.55f)) continue;
                            IntVec3 c = new IntVec3(x0 + Rand.RangeInclusive(0, 3), 0, mz + dir * (half + 1 + along));
                            if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                            if (c.InHorDistOf(p.mid, p.keep + 1.5f)) continue;
                            bool ok = true;
                            for (int dx = -1; dx <= 1 && ok; dx++)
                                for (int dz = -1; dz <= 1 && ok; dz++)
                                {
                                    IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                                    if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                                }
                            if (!ok || !G_Room(p, board, c, 0) || !G_Joined(p, c, 60)) continue;
                            Put(p, board, c.x, c.z);
                        }
        }
    }
}
