using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 27 of the perfect cesspit: the drowned lido, which was a walled yard of bare terrace, two pools either
// side of the hole and not much else. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED LIDO. "White terraces, striped changing huts, a café with its awning still up, a clock on a pole,
        // turnstiles, and diving boards on their high iron frames; and under each board the pool, tiled pale blue, full not
        // of water but of air." A great seaside lido inside its low white wall:
        //  - the main pool round the hole, its deep middle the hole itself: the diving boards on their frames along its west
        //    end (PitLido: the pool of air lies east of a board), lifeguards' high chairs at its corners, its tiled edge;
        //  - the learners' pool to the north-west and the paddling pool to the south-west, a board each;
        //  - the white terraces north of the main pool, tier on tier of loungers and benches;
        //  - the changing huts in long rows down both side walls (PitLido's huts);
        //  - the lamp standards round the pools, lit at night (PitNightShift);
        //  - the south terrace: the café with its counter and tables, the ice-cream kiosk (ices), the clock on its pole;
        //  - the gate in the south wall, its turnstiles and ticket booth.
        static void LidoLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int mx = p.mid.x, mz = p.mid.z;
            TerrainDef air = DefDatabase<TerrainDef>.GetNamedSilentFail(PitLido.PoolFloor);
            ThingDef board = F(PitLido.BoardDef), high = F(PitLido.HighChairDef), hut = F(PitLido.HutDef), lounger = F("SunLounger"),
                lamp = F("PoolLamp"), kiosk = F("IceCreamKiosk"), counter = F("Counter"), cafe = F("CafeTable"), chair = F("BentwoodChair"),
                clock = F("ClockPole"), turn = F("Turnstile"), seat = F("Bench");
            int k = Mathf.CeilToInt(p.keep);
            int pw = Mathf.Clamp(p.W / 4, k + 16, 44), ph = k + 9;
            CellRect P = Span(mx - pw, mz - ph, mx + pw, mz + ph);
            CellRect b = Span(P.minX - 26, P.minZ - 26, P.maxX + 18, P.maxZ + 22);
            foreach (IntVec3 c in b) if (p.In(c)) p.Floor(c, p.hi);
            foreach (IntVec3 c in b.EdgeCells) p.Wall(c);

            // ---- the pools
            Action<CellRect, int> Pool = delegate(CellRect r, int boards)
            {
                foreach (IntVec3 c in r.ExpandedBy(1)) if (!p.Middle(c)) p.Floor(c, p.main);            // the tiled edge
                if (air != null) foreach (IntVec3 c in r) if (!p.Middle(c)) p.Floor(c, air);
                int step = Mathf.Max(3, r.Height / (boards + 1));
                for (int i = 1; i <= boards; i++) Put(p, board, r.minX - 1, r.minZ + i * step);
                Put(p, high, r.maxX + 2, r.maxZ); Put(p, high, r.maxX + 2, r.minZ);
            };
            Pool(P, 5);
            Put(p, high, P.minX - 2, P.maxZ + 1); Put(p, high, P.minX - 2, P.minZ - 1);
            CellRect learn = Span(b.minX + 8, P.maxZ - 8, P.minX - 8, P.maxZ + 2), paddle = Span(b.minX + 8, P.minZ - 2, P.minX - 10, P.minZ + 6);
            if (learn.Width >= 8) Pool(learn, 2);
            if (paddle.Width >= 6) Pool(paddle, 1);
            // the lamps round the main pool
            CellRect ring = P.ExpandedBy(3);
            foreach (IntVec3 c in ring.EdgeCells) if (((c.x - ring.minX) + (c.z - ring.minZ)) % 10 == 0) Put(p, lamp, c.x, c.z);

            // ---- the white terraces north, tier on tier
            int t0 = P.maxZ + 5;
            for (int z = t0, tier = 0; z <= b.maxZ - 3; z += 3, tier++)
            {
                for (int x = P.minX - 2; x <= b.maxX - 3; x++) p.Floor(new IntVec3(x, 0, z + 1), tier % 2 == 0 ? p.hi : p.main);
                for (int x = P.minX; x <= b.maxX - 4; x += 3) { if (Mathf.Abs(x - mx) <= 2) continue; if (Chance(0.75f)) Put(p, tier < 2 ? lounger : seat, x, z); }
            }
            // the changing huts down both side walls
            for (int z = b.minZ + 3; z <= b.maxZ - 3; z += 2) { Put(p, hut, b.minX + 1, z); Put(p, hut, b.maxX - 1, z); }
            // loungers along the south edge of the main pool
            for (int x = P.minX + 2; x <= P.maxX - 2; x += 3) if (Chance(0.7f)) Put(p, lounger, x, P.minZ - 5);
            // the sun deck between the pool and the gate: loungers in rows, urns of flowers, benches by the wall
            ThingDef urn = F("FlowerUrn");
            for (int z = P.minZ - 12; z >= b.minZ + 7; z -= 4)
                for (int x = b.minX + 4; x <= P.maxX - 28; x += 3) { if (Mathf.Abs(x - mx) <= 5) continue; if (Chance(0.6f)) Put(p, lounger, x, z); }
            for (int x = b.minX + 6; x <= P.maxX - 28; x += 10) { Put(p, urn, x, P.minZ - 9); }
            for (int x = b.minX + 3; x <= b.maxX - 3; x += 4) if (Mathf.Abs(x - mx) > 9) Most(p, seat, x, b.minZ + 1, 0.5f);

            // ---- the south terrace: the café, the kiosk, the clock
            CellRect cf = Span(P.maxX - 24, b.minZ + 2, b.maxX - 3, P.minZ - 9);
            foreach (IntVec3 c in cf) p.Floor(c, p.main);
            for (int x = cf.minX + 2; x <= cf.maxX - 2; x++) Put(p, counter, x, cf.maxZ);
            for (int x = cf.minX + 3; x <= cf.maxX - 3; x += 5)
                for (int z = cf.minZ + 2; z <= cf.maxZ - 3; z += 4) { Put(p, cafe, x, z); Put(p, chair, x - 1, z); Put(p, chair, x + 1, z); }
            Put(p, kiosk, P.minX + 6, P.minZ - 9); Put(p, kiosk, mx - 8, b.maxZ - 2);
            Put(p, clock, mx, P.minZ - 7);
            // ---- the gate
            Gap(p, new IntVec3(mx, 0, b.minZ), true, 9);
            for (int x = mx - 4; x <= mx + 4; x += 2) Put(p, turn, x, b.minZ + 2);
            Put(p, counter, mx - 7, b.minZ + 3); Put(p, counter, mx - 6, b.minZ + 3); Put(p, counter, mx + 6, b.minZ + 3); Put(p, counter, mx + 7, b.minZ + 3);
            for (int z = b.minZ - 10; z < b.minZ; z++) for (int x = mx - 20; x <= mx + 20; x++) { IntVec3 c = new IntVec3(x, 0, z); if (p.In(c)) { p.Clear(c); p.Floor(c, p.hi); } }
            // (round 82) the lido stands in its seaside town: the front past the gate, the terraces of boarding houses round
            // about, the back lanes
            tSeaside = true;                                                                       // (round 137) the lido stands on the front
            T_Around(p, new List<CellRect> { b, Span(mx - 20, b.minZ - 10, mx + 20, b.minZ - 1) });

            ClearDoors(p);
            p.Rim(4f);
            Unshut(p);
        }
    }
}
