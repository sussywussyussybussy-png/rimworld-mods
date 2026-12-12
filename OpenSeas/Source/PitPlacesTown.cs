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
        }

        // One row of terraced houses, x0..x1, z0..z1 (15 deep), the fronts on the south side (frontSouth) or the north:
        // two-up-two-down, a front parlour (the grate, the aspidistra in the window), the back kitchen (the range, the
        // table laid for tea), the yard (the mangle, the butt, the washing), the gate onto the back lane. Every other house
        // the other way round, as terraces go; now and then one shut up, now and then a ginnel through to the lane.
        static void T_Terrace(PitPlan p, int x0, int x1, int z0, int z1, bool frontSouth, List<CellRect> keep)
        {
            int n = 0;
            for (int x = x0; x + 7 <= x1; x += 7, n++)
            {
                CellRect plot = Span(x, z0, x + 7, z1);
                bool skip = false;
                foreach (IntVec3 c in plot.EdgeCells) if (T_Kept(keep, c) || p.Middle(c)) { skip = true; break; }
                if (skip) continue;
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
                if (Rand.Chance(0.08f)) { foreach (IntVec3 c in plot) { p.Clear(c); p.Wall(c); } continue; }   // shut up
                foreach (IntVec3 c in plot) { p.Clear(c); p.Floor(c, p.hi); }
                foreach (IntVec3 c in plot.EdgeCells) p.Wall(c);
                for (int o = 1; o <= 6; o++) { p.Wall(new IntVec3(X(o), 0, Z(6))); p.Wall(new IntVec3(X(o), 0, Z(10))); }
                for (int o = 1; o <= 6; o++) for (int d = 11; d < d1; d++) p.Floor(new IntVec3(X(o), 0, Z(d)), p.lo);
                // the doors: the front door, through to the kitchen, out to the yard, the yard gate
                foreach (IntVec3 c in new[] { new IntVec3(X(2), 0, Z(0)), new IntVec3(X(5), 0, Z(6)), new IntVec3(X(5), 0, Z(10)), new IntVec3(X(2), 0, Z(d1)) })
                { p.Clear(c); p.Floor(c, p.hi); p.doors.Add(c); }
                // the parlour, the kitchen, the yard
                Put(p, F("ParlourGrate"), X(1), Z(3));
                Most(p, F("Aspidistra"), X(4), Z(1), 0.8f);
                Most(p, F("BentwoodChair"), X(3), Z(4), 0.5f);
                Put(p, F("KitchenRange"), X(1), Z(8));
                Put(p, F("KitchenTable"), X(3), Z(8));
                Most(p, F("Mangle"), X(1), Z(12), 0.45f);
                Most(p, F("WaterButt"), X(6), Z(d1 - 1), 0.5f);
                if (Rand.Chance(0.3f)) for (int o = 3; o <= 5; o++) Put(p, F("WashingLine"), X(o), Z(12));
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
                T_Ground(p, Band(z, 3), p.hi, keep); z += dir * 3;                                       // the back lane
                CellRect t2 = Band(z, 15); T_Terrace(p, x0, x1, t2.minZ, t2.maxZ, dir < 0, keep); z += dir * 15;
                if (!Room(9)) break;
                CellRect s = Band(z, 9); T_Street(p, x0, x1, s.minZ, s.maxZ, keep); z += dir * 9;
            }
            return z;
        }
    }
}
