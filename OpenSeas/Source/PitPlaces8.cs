using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 7 of the perfect cesspit: the drowned barber's, which was a grid of rooms with three chequered floors.
// Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED BARBER'S. "Mirrors facing mirrors so that the shop goes on for ever." And it does:
        //  - the real shop round the hole, its long side to a street: the front door, the pole outside it, the counter
        //    and till and the cap pegs by the door; the chairs in a row down one long wall, each facing its mirror; the
        //    waiting bench down the other under more mirrors, the magazines on their tables; the towel steamer and the
        //    shaving stand at the back; behind it the back room and the yard with its dustbins, the back lane;
        //  - and through the glass, north and south, the shop again, the wrong way round, and again beyond that, and
        //    again: each reflection the last one flipped, each a little further gone, more silt on the floor and more
        //    of it missing, the chairs in it gone green and cold (somebody sits in them at night: PitNightShift), the
        //    glass broken through in a place or two so that you can walk into the mirror; until they fade to nothing;
        //  - the street goes on for ever too, past every reflection: the pavements with their lamps, the pillar box, and
        //    across the way the shops all shut, their blinds down, early closing.
        static void BarberLayout(PitPlan p)
        {
            p.ownExtras = true;
            int mx = p.mid.x, mz = p.mid.z;
            CellRect site = p.Inset(7);
            int L = Mathf.Clamp(site.Width - 113, 70, 110);                // the shop's length, to fit the map
            int F0 = mx - L / 2 - 8, B0 = F0 + L;                         // the front wall (west), the back wall (east)
            const int H = 20;                                             // the shop is 20 deep, mirror to mirror
            int nUp = (site.maxZ - (mz + 10)) / H, nDown = ((mz - 10) - site.minZ) / H;
            int top = mz + 10 + nUp * H, bot = mz - 10 - nDown * H;

            // the street, the full height, past every reflection
            Fill(p, Span(F0 - 19, bot, F0 - 1, top), p.hi);
            Fill(p, Span(F0 - 15, bot, F0 - 5, top), p.lo);
            for (int z = bot + 2; z <= top - 2; z += 10) { Put(p, F("IronLamppost"), F0 - 3, z); Put(p, F("IronLamppost"), F0 - 17, z + 5); }
            // across the way, the shops all shut
            for (int z = bot; z <= top; z++)
            {
                IntVec3 c = new IntVec3(F0 - 20, 0, z);
                if (!c.InBounds(p.map)) continue;
                p.Clear(c);
                if (((z - bot) % 5) == 2) GenSpawn.Spawn(F("ShopBlind"), c, p.map); else p.Wall(c);
                for (int x = F0 - 32; x < F0 - 20; x++) { IntVec3 q = new IntVec3(x, 0, z); if (q.InBounds(p.map)) p.Wall(q); }
            }
            // (round 156) but one in four of them is open after all, its door off the latch: a shallow shop (only its
            // front six cells, the rock never reaches them), the shelves along the back wall, the counter across it with
            // a way round its end, room in front of it to stand
            string[] shelves = { "PantryShelf", "BreadShelf", "IronStock", "PantryShelf" };
            HashSet<IntVec3> stock = new HashSet<IntVec3>();
            for (int zs = bot; zs + 4 <= top; zs += 5)
            {
                int u = (zs - bot) / 5;
                if (u % 2 != 1) continue;                                                       // (round 202) one in two, not four
                IntVec3 door = new IntVec3(F0 - 20, 0, zs + 1);
                if (!door.InBounds(p.map) || !new IntVec3(F0 - 27, 0, zs).InBounds(p.map)) continue;
                for (int x = F0 - 26; x <= F0 - 21; x++) for (int z = zs; z <= zs + 3; z++) { IntVec3 q = new IntVec3(x, 0, z); p.Clear(q); p.Floor(q, p.main); }
                p.Clear(door); p.Floor(door, p.hi);
                string sh = shelves[(u / 2) % shelves.Length];
                // (round 202) and behind it, through a door in the back wall, its stockroom: shelves down the far wall,
                // the stock that would not fit in the shop (only where the stockroom is clear of the pit's rock)
                bool back = true;
                for (int x = F0 - 31; x <= F0 - 27 && back; x++) for (int z = zs; z <= zs + 3 && back; z++) { IntVec3 q = new IntVec3(x, 0, z); if (!q.InBounds(p.map) || !p.In(q) || p.Middle(q)) back = false; }
                if (back)
                {
                    for (int x = F0 - 32; x <= F0 - 27; x++) for (int z = zs - 1; z <= zs + 4; z++) stock.Add(new IntVec3(x, 0, z));   // and its walls
                    for (int x = F0 - 31; x <= F0 - 28; x++) for (int z = zs; z <= zs + 3; z++) { IntVec3 q = new IntVec3(x, 0, z); p.Clear(q); p.Floor(q, p.main); }
                    IntVec3 bd = new IntVec3(F0 - 27, 0, zs + 2);
                    p.Clear(bd); p.Floor(bd, p.main);
                    for (int z = zs; z <= zs + 3; z++) Most(p, F(sh), F0 - 31, z, 0.8f);
                    Most(p, F(sh), F0 - 29, zs, 0.5f);
                }
                for (int z = zs; z <= zs + 3; z++) if (!(back && z == zs + 2)) Most(p, F(sh), F0 - 26, z, 0.85f);
                foreach (int z in new[] { zs, zs + 2, zs + 3 }) Put(p, F("ShopCounter"), F0 - 23, z);
            }
            // the back lane, and over it the back yards of the next street: a privy, the washing, the bins
            Fill(p, Span(B0 + 27, bot, B0 + 31, top), p.hi);
            int yardEnd = B0 + 50;
            for (int z = bot; z <= top; z++)
                for (int x = yardEnd; x < yardEnd + 3; x++) { IntVec3 c = new IntVec3(x, 0, z); if (c.InBounds(p.map)) p.Wall(c); }
            // beyond the terrace and the houses, the town gives out into the rock of the pit; beyond the last
            // reflections, north and south, silt with the glass in it
            foreach (IntVec3 c in p.map.AllCells)
            {
                if (p.Middle(c) || stock.Contains(c)) continue;
                bool westOf = c.x < F0 - 26 - (int)(VNoise(c.x * 0.13f, c.z * 0.13f) * 6f);
                bool eastOf = c.x > yardEnd + (int)(VNoise(c.x * 0.13f + 40f, c.z * 0.13f) * 3f);
                if (westOf || eastOf) { p.Rock(c); continue; }
                if (c.z > top || c.z < bot) p.Floor(c, p.lo);
            }
            for (int x = F0; x <= B0; x += 4)
                foreach (int z in new[] { top + 3, top + 7, bot - 3, bot - 7 })
                    if (Rand.Chance(0.18f)) Put(p, F(Rand.Chance(0.5f) ? "BarberMirror" : "ReflectedChair"), x, z);
            for (int z0 = bot; z0 + 10 <= top; z0 += 10)
            {
                CellRect y = Span(B0 + 32, z0, yardEnd, z0 + 10);
                foreach (IntVec3 c in y.EdgeCells) if (c.x != B0 + 32 || Mathf.Abs(c.z - y.CenterCell.z) > 1) p.Wall(c);
                Fill(p, y.ContractedBy(1), ((z0 - bot) / 10) % 3 == 0 ? p.hi : p.lo);
                p.doors.Add(new IntVec3(B0 + 32, 0, y.CenterCell.z));
                Most(p, F("Privy"), yardEnd - 2, z0 + 2, 0.9f);
                Most(p, F("WaterButt"), yardEnd - 1, z0 + 8, 0.6f);
                Most(p, F("Dustbin"), B0 + 33, z0 + 2, 0.8f);
                if (Rand.Chance(0.6f)) for (int x = B0 + 35; x <= yardEnd - 5; x += 2) Put(p, F("WashingLine"), x, z0 + 6);
            }

            // the real shop, and its reflections
            for (int k = -nDown; k < nUp + 1; k++)
            {
                int zc = mz + k * H;
                if (zc - 10 < bot || zc + 10 > top) continue;
                Shop(p, k, zc, (k & 1) != 0, F0, B0);
            }
            // the glass between: the real shop's mirrors are whole; further out the glass is broken through here and there
            for (int k = -nDown; k <= nUp; k++)
            {
                if (k == 0) continue;
                int zl = k > 0 ? mz + 10 + (k - 1) * H : mz - 10 - (-k - 1) * H;
                if (zl <= bot || zl >= top) continue;
                int breaks = 1 + Mathf.Abs(k) / 2;
                for (int b = 0; b < breaks; b++)
                {
                    int x = Rand.Range(F0 + 6, B0 - 4);
                    for (int dx = 0; dx < 3; dx++) { IntVec3 c = new IntVec3(x + dx, 0, zl); p.Clear(c); p.Floor(c, p.lo); p.doors.Add(c); }
                }
            }
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }

        // Smooth value noise in 0..1 (bilinear between hashed lattice points), the same everywhere for the same input.
        static float VNoise(float x, float z)
        {
            int x0 = Mathf.FloorToInt(x), z0 = Mathf.FloorToInt(z);
            float fx = x - x0, fz = z - z0;
            fx = fx * fx * (3f - 2f * fx); fz = fz * fz * (3f - 2f * fz);
            float a = Lattice(x0, z0), b = Lattice(x0 + 1, z0), c = Lattice(x0, z0 + 1), d = Lattice(x0 + 1, z0 + 1);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fz);
        }
        static float Lattice(int x, int z)
        {
            unchecked { uint h = (uint)(x * 374761393 + z * 668265263); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xFFFF) / 65535f; }
        }

        // One shop, the real one (k 0) or a reflection (k the number of mirrors away; flip: it is the wrong way round).
        static void Shop(PitPlan p, int k, int zc, bool flip, int F0, int B0)
        {
            int ak = Mathf.Abs(k);
            float q = Mathf.Pow(0.8f, ak);                                // how much of it is left
            Func<int, int> Z = delegate(int lz) { return zc + (flip ? -lz : lz); };
            bool real = k == 0;
            Action<string, int, int> Keep = delegate(string d, int x, int lz) { if (real || Rand.Value < q) Put(p, F(d), x, Z(lz)); };
            // the floor: the lino, a chequer under the chairs; silt gaining on it further in
            for (int x = F0; x <= B0 + 26; x++)
                for (int lz = -10; lz <= 10; lz++)
                {
                    IntVec3 c = new IntVec3(x, 0, Z(lz));
                    if (!c.InBounds(p.map) || p.Middle(c)) continue;
                    TerrainDef t = x <= B0 && lz >= 4 && lz <= 8 ? (((x + lz) & 1) == 0 ? p.hi : p.main) : (x <= B0 ? p.main : x <= B0 + 12 ? p.hi : p.lo);
                    if (!real && VNoise(x * 0.11f + k * 7.3f, Z(lz) * 0.11f) < 0.02f + 0.07f * ak) t = p.lo;
                    p.Floor(c, t);
                }
            // the walls; the further in, the more of them gone
            float wallKeep = real ? 1f : Mathf.Max(0.55f, 1f - 0.08f * ak);
            Action<IntVec3> W = delegate(IntVec3 c) { if (c.InBounds(p.map) && !p.Middle(c) && Rand.Value < wallKeep) p.Wall(c); };
            for (int x = F0; x <= B0 + 26; x++) { W(new IntVec3(x, 0, Z(10))); W(new IntVec3(x, 0, Z(-10))); }
            for (int lz = -10; lz <= 10; lz++) { W(new IntVec3(F0, 0, Z(lz))); W(new IntVec3(B0, 0, Z(lz))); W(new IntVec3(B0 + 12, 0, Z(lz))); if (Mathf.Abs(lz) > 1) W(new IntVec3(B0 + 26, 0, Z(lz))); }
            // the front door, the back door, the yard door, the yard gate
            foreach (int lz in new[] { -6, -5, -4 }) Gap(p, new IntVec3(F0, 0, Z(lz)), false, 1);
            Gap(p, new IntVec3(B0, 0, Z(0)), false, 1); Gap(p, new IntVec3(B0 + 12, 0, Z(-3)), false, 1); Gap(p, new IntVec3(B0 + 26, 0, Z(0)), false, 3);
            // the pole outside, the pillar box at the kerb (the real street only)
            Keep("BarberPole", F0 - 1, -8);
            if (real) Put(p, F("PillarBox"), F0 - 4, 2);
            // the counter and till by the door, the cap pegs
            for (int lz = 1; lz <= 5; lz++) Keep(lz == 5 ? "BarberTill" : "Counter", F0 + 4, lz);
            Keep("CapPegs", F0 + 1, -2); Keep("CapPegs", F0 + 1, -1);
            // the chairs down the north wall, each facing its mirror, a shaving stand between every other pair
            int n = 0;
            for (int x = F0 + 9; x <= B0 - 4; x += 4)
            {
                Keep("BarberMirror", x, 9);
                Keep(real ? PitBarber.ChairDef.Substring("OS_PitFeature_".Length) : "ReflectedChair", x, 7);
                if (++n % 2 == 0) Keep("ShavingStand", x + 2, 9);
            }
            // the waiting bench down the other, mirrors over it, the magazines on their tables
            for (int x = F0 + 8; x <= B0 - 4; x++)
            {
                int m = (x - F0) % 9;
                if (m == 0) Keep("BarberMirror", x, -9);
                else if (m == 4) Keep("WaitingTable", x, -8);
                else if (m != 5) Keep("Bench", x, -8);
            }
            // at the back of the shop, the towel steamer and the sinks
            Keep("TowelSteamer", B0 - 2, 4); Keep("Sink", B0 - 2, -3); Keep("Sink", B0 - 2, -6);
            // the back room: a sink, a bench, the second steamer, a dustbin by the door
            Keep("Sink", B0 + 2, 9); Keep("Sink", B0 + 4, 9); Keep("Bench", B0 + 7, -8); Keep("Bench", B0 + 8, -8);
            Keep("TowelSteamer", B0 + 10, 8); Keep("Dustbin", B0 + 11, -6);
            // the yard: dustbins along the wall, a heap of swept hair
            for (int x = B0 + 15; x <= B0 + 24; x += 3) Keep("Dustbin", x, 9);
            if (real) { Put(p, F("Dustbin"), B0 + 24, -8); Put(p, F("Dustbin"), B0 + 24, -6); }
        }
    }
}
