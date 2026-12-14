using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Noise;

// THE PLACES, round E: the sunken city, the upturned aquarium, the egg orchard, the ship graveyard and the field of
// bells, each laid out as its description says (PitLayouts.LayBase finds <Key>Layout here by name). Helpers are E_ so
// they never clash with the other rounds'. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // ================================================================ THE SUNKEN CITY
        // "Streets. Walls and squares of cut stone, doorways, a well: a town under the water that nobody has a name for."
        //  - a walled town: a wall of cut stone two thick all round, a tower at each corner and between, a gate where each
        //    of the two high streets goes out, and a lane running round inside under the wall;
        //  - the high streets cross at the hole, and the market square is there, round the hole: paved, a colonnade of
        //    columns round its edge, the town well with its windlass, a fingerpost with its names worn off;
        //  - the side streets in a rough grid off them, paved, and here and there an unpaved lane where a street never was;
        //  - between the streets, blocks of houses, back to back, each with its doorway on the street and often a room
        //    behind, some fallen in, some only foundations; a cold hearth in many; a little square or two with a statue
        //    whose name has worn off its plinth, and one great pillared hall that nobody knows the use of.
        //  - (round 586) the market is still set out: stalls under rotted awnings round the square, a drinking trough
        //    for the carters' horses inside every gate, iron lamp posts down the two high streets (one in three still
        //    lit), and a table with its stools in many of the houses, set for a meal nobody came back to.
        static void CityLayout(PitPlan p)
        {
            p.ownExtras = true;      // the old City case fell through into the lava's basalt columns
            p.NoiseFloor(0.05f);
            int half = Mathf.Min(p.W, p.H) / 2 - 18;
            CellRect town = Centred(p, half * 2, half * 2);
            int cx = p.mid.x, cz = p.mid.z;
            ThingDef column = F("Column"), hearth = F("HouseHearth"), statue = F("NamelessStatue"), sign = F("BlankSignpost"), bench = F("Bench");
            // the town wall, the towers and the gates
            Walls(p, town, null); Walls(p, town.ContractedBy(1), null);
            foreach (IntVec3 corner in new[] { new IntVec3(town.minX, 0, town.minZ), new IntVec3(town.maxX, 0, town.minZ), new IntVec3(town.minX, 0, town.maxZ), new IntVec3(town.maxX, 0, town.maxZ) }) p.Disc(p.V(corner), 3.6f, delegate(IntVec3 c) { if (p.In(c)) p.Wall(c); });
            for (int s = -half + 40; s < half - 30; s += 50)
                foreach (IntVec3 t in new[] { new IntVec3(cx + s, 0, town.minZ), new IntVec3(cx + s, 0, town.maxZ), new IntVec3(town.minX, 0, cz + s), new IntVec3(town.maxX, 0, cz + s) })
                    if (Mathf.Abs(s) > 8) p.Disc(p.V(t), 2.6f, delegate(IntVec3 c) { if (p.In(c)) p.Wall(c); });
            foreach (IntVec3 g in new[] { new IntVec3(cx, 0, town.minZ), new IntVec3(cx, 0, town.minZ + 1), new IntVec3(cx, 0, town.maxZ), new IntVec3(cx, 0, town.maxZ - 1) }) Gap(p, g, true, 7);
            foreach (IntVec3 g in new[] { new IntVec3(town.minX, 0, cz), new IntVec3(town.minX + 1, 0, cz), new IntVec3(town.maxX, 0, cz), new IntVec3(town.maxX - 1, 0, cz) }) Gap(p, g, false, 7);
            // the lane under the wall
            CellRect inner = town.ContractedBy(2);
            foreach (IntVec3 c in inner) if (!inner.ContractedBy(4).Contains(c)) p.Floor(c, p.main);
            // the streets
            CellRect core = inner.ContractedBy(4);
            List<int> xs = E_Lines(cx, core.minX, core.maxX), zs = E_Lines(cz, core.minZ, core.maxZ);
            List<int> xb = E_Bounds(xs, core.minX, core.maxX), zb = E_Bounds(zs, core.minZ, core.maxZ);
            foreach (int x in xs)
                for (int j = 0; j + 1 < zb.Count; j++)
                {
                    bool paved = x == cx || Chance(0.8f);
                    int w = x == cx ? 3 : 2;
                    for (int z = zb[j]; z <= zb[j + 1]; z++) for (int k = -w; k <= w; k++) p.Floor(new IntVec3(x + k, 0, z), paved ? p.main : p.lo);
                }
            foreach (int z in zs)
                for (int i = 0; i + 1 < xb.Count; i++)
                {
                    bool paved = z == cz || Chance(0.8f);
                    int w = z == cz ? 3 : 2;
                    for (int x = xb[i]; x <= xb[i + 1]; x++) for (int k = -w; k <= w; k++) { IntVec3 c = new IntVec3(x, 0, z + k); if (paved || c.GetTerrain(p.map) != p.main) p.Floor(c, paved ? p.main : p.lo); }
                }
            // the blocks
            int ix = xs.IndexOf(cx), iz = zs.IndexOf(cz);
            List<CellRect> blocks = new List<CellRect>(); List<bool> square = new List<bool>();
            for (int i = 0; i <= xs.Count; i++)
                for (int j = 0; j <= zs.Count; j++)
                {
                    int x0 = i == 0 ? core.minX : xs[i - 1] + (xs[i - 1] == cx ? 3 : 2) + 1, x1 = i == xs.Count ? core.maxX : xs[i] - (xs[i] == cx ? 3 : 2) - 1;
                    int z0 = j == 0 ? core.minZ : zs[j - 1] + (zs[j - 1] == cz ? 3 : 2) + 1, z1 = j == zs.Count ? core.maxZ : zs[j] - (zs[j] == cz ? 3 : 2) - 1;
                    if (x1 - x0 < 6 || z1 - z0 < 6) continue;
                    blocks.Add(Span(x0, z0, x1, z1));
                    square.Add((i == ix || i == ix + 1) && (j == iz || j == iz + 1));
                }
            // the market square round the hole
            CellRect sq = Centred(p, 40, 40);
            bool any = false;
            for (int k = 0; k < blocks.Count; k++)
                if (square[k]) { sq = !any ? blocks[k] : CellRect.FromLimits(Mathf.Min(sq.minX, blocks[k].minX), Mathf.Min(sq.minZ, blocks[k].minZ), Mathf.Max(sq.maxX, blocks[k].maxX), Mathf.Max(sq.maxZ, blocks[k].maxZ)); any = true; }
            Fill(p, sq, p.main);
            foreach (IntVec3 c in sq.ContractedBy(1).EdgeCells)
                if ((c.x + c.z) % 3 == 0 && Mathf.Abs(c.x - cx) > 5 && Mathf.Abs(c.z - cz) > 5) Put(p, column, c.x, c.z);
            PutBig(p, F("TownWell"), new IntVec3(cx + 12, 0, cz + 12));
            Put(p, bench, cx + 8, cz + 17); Put(p, bench, cx + 16, cz + 8); Put(p, bench, cx + 16, cz + 17);
            Put(p, sign, cx - 4, cz + 4);
            // (round 586) the market stalls round the square, inside the colonnade, the high streets kept clear
            ThingDef stall = F("CityStall"), trough = F("HorseTrough"), lamp = F("StreetLamp"), lampOut = F("StreetLampOut");
            foreach (IntVec3 c in sq.ContractedBy(4).EdgeCells)
                if ((c.x * 3 + c.z) % 7 == 0 && Mathf.Abs(c.x - cx) > 4 && Mathf.Abs(c.z - cz) > 4 && Chance(0.7f)) Put(p, stall, c.x, c.z);
            // a horse trough inside every gate, beside the way in
            int side = Chance(0.5f) ? 1 : -1;
            Put(p, trough, cx + side * 6, town.minZ + 3); Put(p, trough, cx - side * 6, town.maxZ - 3);
            Put(p, trough, town.minX + 3, cz + side * 6); Put(p, trough, town.maxX - 3, cz - side * 6);
            // the rest: houses, a little square or two, the pillared hall
            List<int> others = new List<int>();
            for (int k = 0; k < blocks.Count; k++) if (!square[k]) others.Add(k);
            others.Shuffle();
            int hall = -1, best = 0;
            for (int n = 0; n < others.Count; n++) { CellRect r = blocks[others[n]]; if (r.Area > best && r.Width < 40 && r.Height < 40) { best = r.Area; hall = others[n]; } }
            int littleSquares = 0;
            foreach (int k in others)
            {
                CellRect r = blocks[k];
                if (k == hall) { E_PillaredHall(p, r, statue); continue; }
                if (littleSquares < 3 && r.Width < 24 && r.Height < 24 && Chance(0.25f))
                {
                    littleSquares++;
                    Fill(p, r, p.main);
                    IntVec3 m = r.CenterCell;
                    Put(p, statue, m.x, m.z);
                    foreach (IntVec3 d in new[] { new IntVec3(-3, 0, -3), new IntVec3(3, 0, -3), new IntVec3(-3, 0, 3), new IntVec3(3, 0, 3) }) Put(p, column, m.x + d.x, m.z + d.z);
                    Put(p, bench, m.x, m.z - 5); Put(p, bench, m.x, m.z + 5);
                    continue;
                }
                E_Block(p, r, hearth);
            }
            // fingerposts at the crossings, columns along the high streets
            foreach (int x in xs) foreach (int z in zs) if (!sq.Contains(new IntVec3(x, 0, z)) && Chance(0.3f)) Put(p, sign, x + 1, z + 1);
            for (int t = -half; t < half; t += 9)
            {
                if (Mathf.Abs(t) < sq.Width / 2 + 2) continue;
                if (Chance(0.55f)) { Put(p, column, cx - 3, cz + t); Put(p, column, cx + 3, cz + t); }
                if (Chance(0.55f)) { Put(p, column, cx + t, cz - 3); Put(p, column, cx + t, cz + 3); }
            }
            // (round 586) the lamp posts, between the columns, on alternate sides, one in three still lit
            int lit = 0;
            for (int t = -half + 4, n = 0; t < half; t += 18, n++)
            {
                if (Mathf.Abs(t) < sq.Width / 2 + 2) continue;
                int s = n % 2 == 0 ? 3 : -3;
                ThingDef a = Chance(0.34f) ? lamp : lampOut, b = Chance(0.34f) ? lamp : lampOut;
                if (a == lamp) lit++; if (b == lamp) lit++;
                Put(p, a, cx + s, cz + t); Put(p, b, cx + t, cz - s);
            }
            if (lit == 0) Put(p, lamp, cx + 3, cz + sq.Height / 2 + 6);
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }

        // street lines: the high street through the middle, side streets every 22-29 cells out to the edges
        static List<int> E_Lines(int mid, int lo, int hi)
        {
            List<int> l = new List<int> { mid };
            for (int x = mid + Rand.Range(22, 30); x < hi - 13; x += Rand.Range(22, 30)) l.Add(x);
            for (int x = mid - Rand.Range(22, 30); x > lo + 13; x -= Rand.Range(22, 30)) l.Add(x);
            l.Sort();
            return l;
        }
        static List<int> E_Bounds(List<int> lines, int lo, int hi)
        {
            List<int> b = new List<int> { lo - 4 };
            b.AddRange(lines); b.Add(hi + 4);
            return b;
        }

        // a block of houses: two rows back to back (one, if the block is narrow), split into houses, every house with its
        // door on a street
        static void E_Block(PitPlan p, CellRect blk, ThingDef hearth)
        {
            bool alongX = blk.Width >= blk.Height;
            int shortLen = alongX ? blk.Height : blk.Width;
            List<CellRect> rows = new List<CellRect>(); List<Rot4[]> rowFaces = new List<Rot4[]>();
            if (shortLen >= 15)
            {
                if (alongX) { int m = (blk.minZ + blk.maxZ) / 2; rows.Add(Span(blk.minX, blk.minZ, blk.maxX, m)); rowFaces.Add(new[] { Rot4.South }); rows.Add(Span(blk.minX, m, blk.maxX, blk.maxZ)); rowFaces.Add(new[] { Rot4.North }); }
                else { int m = (blk.minX + blk.maxX) / 2; rows.Add(Span(blk.minX, blk.minZ, m, blk.maxZ)); rowFaces.Add(new[] { Rot4.West }); rows.Add(Span(m, blk.minZ, blk.maxX, blk.maxZ)); rowFaces.Add(new[] { Rot4.East }); }
            }
            else { rows.Add(blk); rowFaces.Add(alongX ? new[] { Rot4.South, Rot4.North } : new[] { Rot4.West, Rot4.East }); }
            for (int r = 0; r < rows.Count; r++)
            {
                CellRect row = rows[r];
                int a = alongX ? row.minX : row.minZ, end = alongX ? row.maxX : row.maxZ;
                while (a < end)
                {
                    int b = a + Rand.Range(8, 14);
                    if (end - b < 7) b = end;
                    CellRect plot = alongX ? Span(a, row.minZ, b, row.maxZ) : Span(row.minX, a, row.maxX, b);
                    List<Rot4> faces = new List<Rot4>(rowFaces[r]);
                    if (a == (alongX ? blk.minX : blk.minZ)) faces.Add(alongX ? Rot4.West : Rot4.South);
                    if (b == end) faces.Add(alongX ? Rot4.East : Rot4.North);
                    E_House(p, plot, faces, hearth);
                    a = b;
                }
            }
        }

        static void E_House(PitPlan p, CellRect r, List<Rot4> faces, ThingDef hearth)
        {
            float roll = Rand.Value;
            if (roll < 0.09f)
            {
                // only the foundations left: a few courses of wall, silt over the floor
                foreach (IntVec3 c in r) if (!p.Middle(c)) p.Floor(c, p.lo);
                foreach (IntVec3 c in r.EdgeCells) if (Chance(0.3f)) p.Wall(c);
                return;
            }
            p.Box(r, true, p.hi, 0, roll < 0.26f ? 0.28f : 0.02f);
            CellRect inner = r.ContractedBy(1);
            int sx = -99, sz = -99;
            if (inner.Width >= 10 && Chance(0.6f)) { sx = inner.minX + inner.Width / 2 + Rand.Range(-1, 2); VWall(p, sx, r.minZ + 1, r.maxZ - 1); Gap(p, new IntVec3(sx, 0, Rand.Range(inner.minZ + 1, inner.maxZ)), false, 1); }
            else if (inner.Height >= 10 && Chance(0.6f)) { sz = inner.minZ + inner.Height / 2 + Rand.Range(-1, 2); HWall(p, r.minX + 1, r.maxX - 1, sz); Gap(p, new IntVec3(Rand.Range(inner.minX + 1, inner.maxX), 0, sz), true, 1); }
            Rot4 face = faces[Rand.Range(0, faces.Count)];
            E_Door(p, r, face, sx, sz);
            if (faces.Count > 1 && Chance(0.3f)) { Rot4 other = faces[Rand.Range(0, faces.Count)]; if (other.AsInt != face.AsInt) E_Door(p, r, other, sx, sz); }
            if (Chance(0.55f))
            {
                // the hearth on the back wall, away from the door
                Rot4 back = face.Opposite;
                IntVec3 h = back.AsInt == 0 ? new IntVec3(inner.minX + 2, 0, inner.maxZ) : back.AsInt == 2 ? new IntVec3(inner.minX + 2, 0, inner.minZ)
                    : back.AsInt == 1 ? new IntVec3(inner.maxX, 0, inner.minZ + 2) : new IntVec3(inner.minX, 0, inner.minZ + 2);
                Put(p, hearth, h.x, h.z);
            }
            if (Chance(0.45f) && inner.Width >= 5 && inner.Height >= 5)
            {
                // (round 586) the table with its stools, in the middle of the front room, off the partition wall
                IntVec3 m = inner.CenterCell;
                if (sx > 0 && Mathf.Abs(m.x - sx) <= 1) m.x = (face.AsInt == 1 ? sx + 2 : sx - 2);
                if (sz > 0 && Mathf.Abs(m.z - sz) <= 1) m.z = (face.AsInt == 0 ? sz + 2 : sz - 2);
                if (inner.Contains(m)) Put(p, F("HouseTable"), m.x, m.z);
            }
        }

        static void E_Door(PitPlan p, CellRect r, Rot4 f, int avoidX, int avoidZ)
        {
            for (int t = 0; t < 8; t++)
            {
                if (!f.IsHorizontal)
                {
                    int x = Rand.Range(r.minX + 2, r.maxX - 1);
                    if (Mathf.Abs(x - avoidX) <= 1) continue;
                    Gap(p, new IntVec3(x, 0, f.AsInt == 0 ? r.maxZ : r.minZ), true, 1); return;
                }
                int z = Rand.Range(r.minZ + 2, r.maxZ - 1);
                if (Mathf.Abs(z - avoidZ) <= 1) continue;
                Gap(p, new IntVec3(f.AsInt == 1 ? r.maxX : r.minX, 0, z), false, 1); return;
            }
        }

        // the great hall nobody knows the use of: a door in every side, two rows of pillars, a statue at the end
        static void E_PillaredHall(PitPlan p, CellRect r, ThingDef statue)
        {
            Walls(p, r, p.main);
            Gap(p, new IntVec3(r.CenterCell.x, 0, r.minZ), true, 3); Gap(p, new IntVec3(r.CenterCell.x, 0, r.maxZ), true, 3);
            Gap(p, new IntVec3(r.minX, 0, r.CenterCell.z), false, 3); Gap(p, new IntVec3(r.maxX, 0, r.CenterCell.z), false, 3);
            bool alongX = r.Width >= r.Height;
            int a0 = alongX ? r.minX + 3 : r.minZ + 3, a1 = alongX ? r.maxX - 3 : r.maxZ - 3;
            int s0 = alongX ? r.minZ + r.Height / 3 : r.minX + r.Width / 3, s1 = alongX ? r.maxZ - r.Height / 3 : r.maxX - r.Width / 3;
            for (int a = a0; a <= a1; a += 4)
                foreach (int s in new[] { s0, s1 }) Post(p, alongX ? new IntVec3(a, 0, s) : new IntVec3(s, 0, a));
            IntVec3 m = r.CenterCell;
            Put(p, statue, alongX ? r.maxX - 2 : m.x, alongX ? m.z : r.maxZ - 2);
        }

        // ================================================================ THE UPTURNED AQUARIUM
        // "Here the fish keep the tanks. Long walls of glass run off into the dark, and behind the glass are dry rooms full
        // of air, with chairs and lamps and a little painted town on the back wall, all empty, each with a label in no
        // language. Crowds of fish drift along the glass, looking in."
        //  - one great building: the foyer across the front (the entrance, the ticket booths, a row of turnstiles, palms);
        //  - behind it the galleries, long aisles one above another, each lined on both sides with tanks: a wall of glass
        //    along the aisle, the dry tank (PitAquarium's: a diver with their back to it is not food) in the middle of each
        //    one's glass and its brass label beside it; behind the glass the dry room, sealed, full of still dry air: a
        //    painted town on its back wall with its little door, and a parlour, a tea table laid for one or a made bed,
        //    with a lamp lit; benches down the aisles for whoever is looking;
        //  - cross corridors through the galleries, and in the middle, round the hole, the rotunda: the visitors' walk,
        //    benches round it, palms.
        //  - (round 588) the keepers and the visitors left their things: the keepers' feed carts down the aisles, wooden
        //    stepping stools under the glass for the children, a gift stand either side of the turnstiles, and glass cases
        //    of shells on velvet round the rotunda.
        static void AquariumLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int bw = Mathf.Min(p.W - 36, 204), H0 = Mathf.Min(p.H - 36, 192);
            int n = Mathf.Max(1, (H0 - 13) / 21);
            int minZ = p.mid.z - (13 + 21 * n) / 2, foyerTop = minZ + 12;
            CellRect b = Span(p.mid.x - bw / 2, minZ, p.mid.x + bw / 2, foyerTop + 21 * n);
            Walls(p, b, p.main);
            int cx = p.mid.x;
            HWall(p, b.minX, b.maxX, foyerTop);
            // the corridors through the galleries
            List<int> cor = new List<int> { b.minX + 1, (b.minX + cx) / 2 - 3, cx - 3, (cx + b.maxX) / 2 - 3, b.maxX - 6 };
            Func<IntVec3, bool> walk = delegate(IntVec3 c)
            {
                if (c.z <= foyerTop || c.z >= b.maxZ || c.x <= b.minX || c.x >= b.maxX) return false;
                int rel = (c.z - foyerTop) % 21;
                if (rel >= 7 && rel <= 14) return true;
                for (int i = 0; i < cor.Count; i++) if (c.x >= cor[i] && c.x <= cor[i] + 5) return true;
                return false;
            };
            const float R = 22f;
            ThingDef glass = F("TankGlass"), tank = F(PitAquarium.Tank), label = F("TankLabel"), bench = F("Bench"), palm = F("PottedPalm");
            ThingDef stool = F("SteppingStool"), cart = F("FeedCart");      // (round 588)
            for (int u = 0; u < n; u++)
            {
                int zb = foyerTop + 21 * u;
                for (int i = 0; i + 1 < cor.Count; i++)
                {
                    int s0 = cor[i] + 6, s1 = cor[i + 1] - 1, L = s1 - s0, k = L / 7, rem = L - 7 * k;
                    int x = s0;
                    for (int t = 0; t < k; t++)
                    {
                        int w = 7 + (t < rem ? 1 : 0);
                        foreach (bool north in new[] { true, false })
                        {
                            CellRect room = north ? Span(x, zb, x + w, zb + 6) : Span(x, zb + 15, x + w, zb + 21);
                            if (E_Near(p, room, R + 2f)) continue;
                            E_Tank(p, room, north, glass, tank, label);
                            if (Chance(0.12f)) Put(p, F("TapNotice"), x + w / 2 + 2, north ? zb + 7 : zb + 14);    // (round 60) for whoever is inside
                            if (Chance(0.1f)) Put(p, stool, x + w / 2 - 2, north ? zb + 7 : zb + 14);               // (round 588) for the children
                        }
                        x += w;
                    }
                }
                // benches down the aisle
                for (int x = b.minX + 10; x < b.maxX - 6; x += 12)
                {
                    IntVec3 c = new IntVec3(x, 0, zb + 10 + (u % 2));
                    if (walk(new IntVec3(x, 0, zb + 3)) || c.InHorDistOf(p.mid, R + 2f)) continue;
                    Most(p, bench, x, c.z, 0.75f);
                }
                // (round 588) a keeper's feed cart here and there down the aisle, across from the benches
                for (int x = b.minX + 16; x < b.maxX - 6; x += 24)
                {
                    IntVec3 c = new IntVec3(x, 0, zb + 12 - (u % 2));
                    if (c.InHorDistOf(p.mid, R + 2f)) continue;
                    Most(p, cart, x, c.z, 0.35f);
                }
            }
            // the corridors cut through the foyer wall
            foreach (int c0 in cor) for (int x = c0; x <= c0 + 5; x++) { IntVec3 d = new IntVec3(x, 0, foyerTop); p.Clear(d); p.doors.Add(d); }
            // the foyer: the way in, two ticket booths, a row of turnstiles, palms in the corners, side doors
            Gap(p, new IntVec3(cx, 0, b.minZ), true, 5);
            Gap(p, new IntVec3(b.minX, 0, b.minZ + 6), false, 3); Gap(p, new IntVec3(b.maxX, 0, b.minZ + 6), false, 3);
            Put(p, F("TicketBooth"), cx - 5, b.minZ + 2); Put(p, F("TicketBooth"), cx + 5, b.minZ + 2);
            for (int x = cx - 9; x <= cx + 9; x += 2) Put(p, F("Turnstile"), x, b.minZ + 6);
            for (int x = b.minX + 4; x < b.maxX - 3; x += 9) { if (Mathf.Abs(x - cx) < 14) continue; Most(p, palm, x, foyerTop - 1, 0.7f); Most(p, bench, x + 3, b.minZ + 3, 0.6f); }
            Put(p, F("GiftStand"), cx - 15, b.minZ + 9); Put(p, F("GiftStand"), cx + 15, b.minZ + 9);       // (round 588) either side of the turnstiles
            // the rotunda round the hole
            p.Disc(p.MidV, R, delegate(IntVec3 c) { p.Clear(c); p.Floor(c, p.main); });
            RoundRoom(p, p.MidV, R, FourWays, 4f);      // the tanks stop short of it, so a walk goes all round outside
            p.Ring(p.MidV, 13f, 0, 0f, delegate(IntVec3 c) { p.Disc(p.V(c), 1.2f, delegate(IntVec3 d) { if (!p.Solid(d)) p.Floor(d, p.hi); }); });
            for (int k = 0; k < 15; k++) { IntVec3 c = At(p, k * 24f + 6f, 17f); Most(p, bench, c.x, c.z, 0.85f); }
            for (int k = 0; k < 8; k++) { IntVec3 c = At(p, k * 45f + 22.5f, 20f); Put(p, palm, c.x, c.z); }
            for (int k = 0; k < 6; k++) { IntVec3 c = At(p, k * 60f + 30f, 10f); Put(p, F("ShellCase"), c.x, c.z); }     // (round 588) the shell cases
            // (round 99) the aquarium stands in its town: the street past its doors, the terraces round about
            tSeaside = true;                                                                       // (round 137) the aquarium stands on the front
            T_Around(p, new List<CellRect> { b });
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }

        static bool E_Near(PitPlan p, CellRect r, float d)
        {
            int nx = Mathf.Clamp(p.mid.x, r.minX, r.maxX), nz = Mathf.Clamp(p.mid.z, r.minZ, r.maxZ);
            return new IntVec3(nx, 0, nz).InHorDistOf(p.mid, d);
        }

        // one tank: room is its walls, glass row included (north or south); a dry room inside, sealed with its air
        static void E_Tank(PitPlan p, CellRect room, bool glassNorth, ThingDef glass, ThingDef tank, ThingDef label)
        {
            p.Box(room, true, p.hi, 0, 0f);
            int gz = glassNorth ? room.maxZ : room.minZ, dir = glassNorth ? 1 : -1, bz = glassNorth ? room.minZ + 1 : room.maxZ - 1;
            int x0 = room.minX + 1, x1 = room.maxX - 1, mx = (x0 + x1) / 2;
            for (int x = x0; x <= x1; x++) p.Clear(new IntVec3(x, 0, gz));
            for (int x = x0; x <= x1; x++) Put(p, x == mx ? tank : x == mx + 2 ? label : glass, x, gz);
            PutBig(p, F("PaintedTown"), new IntVec3(mx, 0, bz));
            ThingDef chair = F("ExhibitChair"), lamp = F("ExhibitLamp"), table = F("ExhibitTable");
            float kind = Rand.Value;
            if (kind < 0.45f)
            {
                Put(p, chair, mx - 1, bz + dir * 2); Put(p, lamp, x0, bz + dir); if (Chance(0.4f)) Put(p, table, mx + 1, bz + dir * 2);
            }
            else if (kind < 0.72f)
            {
                Put(p, table, mx, bz + dir * 2); Put(p, chair, mx - 1, bz + dir * 2); if (Chance(0.3f)) Put(p, chair, mx + 1, bz + dir * 2); Put(p, lamp, x1, bz + dir);
            }
            else if (kind < 0.94f)
            {
                Put(p, F("ExhibitBed"), x0 + 1, bz + dir * 2); Put(p, lamp, x0, bz + dir); Put(p, chair, x1 - 1, bz + dir * 3);
            }
            // (else: an empty room, only the painted town and the label)
            ThingDef air = F("TankAir");
            for (int x = x0; x <= x1; x++)
                for (int z = Mathf.Min(bz, gz - dir); z <= Mathf.Max(bz, gz - dir); z++) Put(p, air, x, z);
        }

        // ================================================================ THE EGG ORCHARD
        // "Pale trees with no leaves stand in rows on pink silt, and from every branch hangs an egg in a skin of jelly,
        // some as small as peas and some as big as a diver. Some of them are moving. It is warm, like a nest."
        //  - inside the old orchard wall (a gate in each side, breaches here and there), rides of dark silt cross at the
        //    hole and walks divide the orchard into plots;
        //  - most plots are the old orchard: egg trees (PitOrchard's: the clutches fall to a diver under them) in staggered
        //    rows on the pink silt, the bone-sand nest warm under some, spent shells, an orchard ladder left in a tree,
        //    crates of eggs packed at the end of the rows; two are the nursery rows, saplings with eggs like peas; one is
        //    the nest, a mound of warm sand with eggs as big as a diver in it; one has gone wild;
        //  - round the hole the clearing, the orchard pond, and the packing shed with its crates and sorting tables.
        static void OrchardLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int size = Mathf.Min(Mathf.Min(p.W, p.H) - 30, 212);
            CellRect o = Centred(p, size, size);
            int cx = p.mid.x, cz = p.mid.z;
            foreach (IntVec3 c in o.EdgeCells) if (!Chance(0.05f)) p.Wall(c);
            Gap(p, new IntVec3(cx, 0, o.minZ), true, 5); Gap(p, new IntVec3(cx, 0, o.maxZ), true, 5);
            Gap(p, new IntVec3(o.minX, 0, cz), false, 5); Gap(p, new IntVec3(o.maxX, 0, cz), false, 5);
            CellRect inside = o.ContractedBy(1);
            Fill(p, inside, p.main);
            // the rides and the walks
            List<int> xs = new List<int> { cx }, zs = new List<int> { cz };
            int step = Rand.Range(46, 54);
            for (int k = 1; k < 4; k++) { if (cx + k * step < o.maxX - 22) xs.Add(cx + k * step); if (cx - k * step > o.minX + 22) xs.Add(cx - k * step); }
            for (int k = 1; k < 4; k++) { if (cz + k * step < o.maxZ - 22) zs.Add(cz + k * step); if (cz - k * step > o.minZ + 22) zs.Add(cz - k * step); }
            xs.Sort(); zs.Sort();
            foreach (int x in xs) { int w = x == cx ? 2 : 1; for (int z = inside.minZ; z <= inside.maxZ; z++) for (int k = -w; k <= w; k++) p.Floor(new IntVec3(x + k, 0, z), p.lo); }
            foreach (int z in zs) { int w = z == cz ? 2 : 1; for (int x = inside.minX; x <= inside.maxX; x++) for (int k = -w; k <= w; k++) p.Floor(new IntVec3(x, 0, z + k), p.lo); }
            List<CellRect> plots = new List<CellRect>();
            for (int i = 0; i <= xs.Count; i++)
                for (int j = 0; j <= zs.Count; j++)
                {
                    int x0 = i == 0 ? inside.minX + 1 : xs[i - 1] + (xs[i - 1] == cx ? 3 : 2), x1 = i == xs.Count ? inside.maxX - 1 : xs[i] - (xs[i] == cx ? 3 : 2);
                    int z0 = j == 0 ? inside.minZ + 1 : zs[j - 1] + (zs[j - 1] == cz ? 3 : 2), z1 = j == zs.Count ? inside.maxZ - 1 : zs[j] - (zs[j] == cz ? 3 : 2);
                    if (x1 - x0 >= 8 && z1 - z0 >= 8) plots.Add(Span(x0, z0, x1, z1));
                }
            // the clearing, the pond, the packing shed
            const float clearing = 19f;
            p.Disc(p.MidV, clearing, delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, p.main); });
            p.Ring(p.MidV, clearing - 1f, 0, 0f, delegate(IntVec3 c) { p.Floor(c, p.lo); });
            Vector3 pond = p.MidV + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * 13f;
            p.Disc(pond, 2.3f, delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, p.pool ?? p.lo); });
            Fountain(p, pond.ToIntVec3());
            Vector3 shedAt = p.MidV + new Vector3(Chance(0.5f) ? 28f : -28f, 0f, Chance(0.5f) ? 26f : -26f);
            CellRect shed = RectAt(shedAt, 16, 10);
            foreach (IntVec3 c in shed.ExpandedBy(2)) if (c.InBounds(p.map)) p.Clear(c);
            Walls(p, shed, p.hi);
            Gap(p, new IntVec3(shed.CenterCell.x, 0, shedAt.z > p.mid.z ? shed.minZ : shed.maxZ), true, 3);
            Gap(p, new IntVec3(shedAt.x > p.mid.x ? shed.minX : shed.maxX, 0, shed.CenterCell.z), false, 1);
            ThingDef crate = F("EggCrate"), ladder = F("OrchardLadder"), shells = F("SpentShells"), tree = F(PitOrchard.Tree);
            Along(p, crate, shed, 2, 0.7f);
            Put(p, F("GradingTable"), shed.CenterCell.x - 2, shed.CenterCell.z); Put(p, F("GradingTable"), shed.CenterCell.x + 2, shed.CenterCell.z);
            // (round 58) outside the shed door a barrow and a water butt, and benches round the pond
            int door = shedAt.z > p.mid.z ? shed.minZ - 2 : shed.maxZ + 2;
            Put(p, F("Wheelbarrow"), shed.CenterCell.x - 4, door); Put(p, F("WaterButt"), shed.CenterCell.x + 4, door);
            for (int b = 0; b < 3; b++)
            {
                Vector3 bv = pond + Vector3Utility.FromAngleFlat(b * 120f + 60f) * 4.5f;
                IntVec3 bc = bv.ToIntVec3();
                if (!p.Middle(bc) && !bc.InHorDistOf(p.mid, 7f)) Put(p, F("Bench"), bc.x, bc.z);
            }
            List<CellRect> keepOff = new List<CellRect> { shed.ExpandedBy(3) };
            // (round 585) the candling booth by the packing shed, where the eggs were held up to a lamp to see what was
            // in them before they were graded: a little black canvas booth, its flap tied back, a stool outside
            ThingDef boothD = F("CandlingBooth");
            for (int t = 0; t < 40 && boothD != null; t++)
            {
                IntVec3 bc = new IntVec3(shed.CenterCell.x + Rand.RangeInclusive(-14, 14), 0, door + (shedAt.z > p.mid.z ? -Rand.RangeInclusive(2, 6) : Rand.RangeInclusive(1, 5)));
                if (Mathf.Abs(bc.x - shed.CenterCell.x) < 7 || !G_Room(p, boothD, bc, 1) || bc.InHorDistOf(p.mid, clearing + 2f)) continue;
                PutBig(p, boothD, bc);
                if (bc.GetEdifice(p.map) != null) { keepOff.Add(CellRect.CenteredOn(bc, 3)); break; }
            }
            // the plots
            plots.Shuffle();
            for (int k = 0; k < plots.Count; k++)
            {
                CellRect r = plots[k];
                if (k < 2) E_Saplings(p, r, keepOff);
                else if (k == 2) E_Nest(p, r, tree, shells, keepOff);
                else if (k == 3) E_Wild(p, r, tree, shells, keepOff);
                else E_Rows(p, r, tree, shells, ladder, crate, keepOff);
            }
            // (round 585) the brooding stoves: squat iron orchard heaters on the corners where the rides cross, lit through
            // the cold months with a ring of eggs warming on the rim; and in the rows, the scare-thieves, old diving suits
            // stuffed with weed on cross-poles, hung with tin lids and spent shells to rattle at the egg thieves
            ThingDef stoveD = F("BroodingStove"), scareD = F("ScareThief");
            foreach (int x in xs)
                foreach (int z in zs)
                {
                    if (new IntVec3(x, 0, z).InHorDistOf(p.mid, clearing + 3f)) continue;
                    int wx = x == cx ? 3 : 2, wz = z == cz ? 3 : 2;
                    int sx = Chance(0.5f) ? x + wx : x - wx, sz = Chance(0.5f) ? z + wz : z - wz;
                    IntVec3 sc = new IntVec3(sx, 0, sz);
                    if (!Chance(0.8f) || sc.GetEdifice(p.map) != null) continue;
                    bool off = false;
                    foreach (CellRect kr in keepOff) if (kr.Contains(sc)) off = true;
                    if (!off) Put(p, stoveD, sx, sz);
                }
            int scares = 0;
            for (int k = 4; k < plots.Count && scareD != null && scares < 5; k++)
            {
                CellRect r = plots[k];
                for (int t = 0; t < 12; t++)
                {
                    IntVec3 c = new IntVec3(r.CenterCell.x + Rand.RangeInclusive(-3, 3), 0, r.CenterCell.z + Rand.RangeInclusive(-3, 3));
                    if (!G_Room(p, scareD, c, 1)) continue;
                    Put(p, scareD, c.x, c.z);
                    if (c.GetEdifice(p.map) != null) { scares++; break; }
                }
            }
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }

        static bool E_Off(PitPlan p, int x, int z, List<CellRect> keepOff)
        {
            IntVec3 c = new IntVec3(x, 0, z);
            if (c.InHorDistOf(p.mid, 21f)) return true;
            for (int i = 0; i < keepOff.Count; i++) if (keepOff[i].Contains(c)) return true;
            return false;
        }

        static void E_Rows(PitPlan p, CellRect r, ThingDef tree, ThingDef shells, ThingDef ladder, ThingDef crate, List<CellRect> keepOff)
        {
            int row = 0;
            for (int z = r.minZ + 2; z <= r.maxZ - 2; z += 5, row++)
                for (int x = r.minX + 2 + (row % 2) * 3; x <= r.maxX - 2; x += 6)
                {
                    if (E_Off(p, x, z, keepOff) || !Chance(0.93f)) continue;
                    if (Chance(0.3f)) Pad(p, p.V(new IntVec3(x, 0, z)), 1.6f, p.hi);         // warm, like a nest
                    Put(p, tree, x, z);
                    if (Chance(0.1f)) Put(p, shells, x + 1, z - 1);
                    if (Chance(0.035f)) Put(p, ladder, x - 1, z);
                }
            for (int z = r.minZ + 2; z <= r.maxZ - 2; z += 10) if (Chance(0.35f) && !E_Off(p, r.minX, z, keepOff)) Put(p, crate, r.minX, z + 2);
        }

        static void E_Saplings(PitPlan p, CellRect r, List<CellRect> keepOff)
        {
            ThingDef sap = F("EggSapling");
            for (int z = r.minZ + 2; z <= r.maxZ - 2; z += 4)
                for (int x = r.minX + 2; x <= r.maxX - 2; x += 3)
                    if (!E_Off(p, x, z, keepOff) && Chance(0.92f)) Put(p, sap, x, z);
        }

        static void E_Nest(PitPlan p, CellRect r, ThingDef tree, ThingDef shells, List<CellRect> keepOff)
        {
            Vector3 c0 = p.V(r.CenterCell);
            float rad = Mathf.Min(r.Width, r.Height) / 2f - 4f;
            Pad(p, c0, rad, p.hi);
            ThingDef egg = F("GreatEgg");
            for (int k = 0; k < 14; k++)
            {
                IntVec3 c = (c0 + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, rad * 0.75f)).ToIntVec3();
                if (!E_Off(p, c.x, c.z, keepOff)) PutBig(p, egg, c);
            }
            for (int k = 0; k < 12; k++) { IntVec3 c = (c0 + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, rad)).ToIntVec3(); if (!E_Off(p, c.x, c.z, keepOff)) Put(p, shells, c.x, c.z); }
            for (int k = 0; k < 14; k++) { IntVec3 c = (c0 + Vector3Utility.FromAngleFlat(k * 360f / 14f) * (rad + 2f)).ToIntVec3(); if (!E_Off(p, c.x, c.z, keepOff)) Put(p, tree, c.x, c.z); }
        }

        static void E_Wild(PitPlan p, CellRect r, ThingDef tree, ThingDef shells, List<CellRect> keepOff)
        {
            foreach (IntVec3 c in r)
            {
                if (E_Off(p, c.x, c.z, keepOff)) continue;
                if (Chance(0.03f)) { Pad(p, p.V(c), 1.5f, p.hi); Put(p, tree, c.x, c.z); }
                else if (Chance(0.004f)) Put(p, shells, c.x, c.z);
                else if (Chance(0.006f)) p.Floor(c, p.lo);
            }
        }

        // ================================================================ THE SHIP GRAVEYARD
        // "Wrecks. Every boat that ever went down the cesspit seems to have ended here, in heaps and in rows, with the weed
        // growing through them."
        //  - north of the hole, the biggest of them: a ship on her side, broken in two, her holds walled off one from the
        //    next with a way through each bulkhead, wreck timbers (PitGraveyard's: there are things in them) along them, the
        //    chain heaped in her bow, her wheel at the stern; her figurehead lying off the bow, her rudder off the stern,
        //    her masts fallen out across the silt with their yards;
        //  - south-west, the rows: rowing boats and little boats laid out side by side in long rows as if somebody had come
        //    down and put them in order;
        //  - the heaps: mounds of silt piled up with broken hulls one across another, timbers, ribs, wheels;
        //  - between them wrecks of every size lying every way, anchors lying about with their chain, and the weed beds.
        static void GraveyardLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            ThingDef keepStuff = p.stuff, wood = DefDatabase<ThingDef>.GetNamedSilentFail("WoodLog");
            if (wood != null) p.stuff = wood;
            ThingDef wreck = F(PitGraveyard.Timber);
            // the weed beds first, so the wrecks lie over them
            for (int k = 0; k < 9; k++)
            {
                Vector3 a = new Vector3(Rand.Range(10f, p.W - 10f), 0f, Rand.Range(10f, p.H - 10f));
                Strip(p, a, a + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(30f, 70f), Rand.Range(3f, 7f), p.lo);
            }
            // the great ship
            Vector3 great = p.MidV + new Vector3(Rand.Range(-15f, 15f), 0f, 52f);
            E_GreatShip(p, great, Rand.Range(-12f, 12f), Mathf.Min(90f, p.W * 0.38f), 24f, wreck);
            // the rows
            E_BoatRows(p, Span(p.mid.x - (int)(p.W * 0.4f), p.mid.z - (int)(p.H * 0.4f), p.mid.x - 22, p.mid.z - 26), wreck);
            // the heaps
            float[] heapAng = { 0f, 155f, 275f, 322f };
            for (int k = 0; k < heapAng.Length; k++)
            {
                Vector3 c = p.MidV + E_Dir(heapAng[k] + Rand.Range(-12f, 12f)) * Rand.Range(52f, Mathf.Min(p.W, p.H) * 0.4f);
                E_Heap(p, c, Rand.Range(10f, 14f), wreck);
            }
            // the wrecks between
            for (int t = 0, made = 0; t < 90 && made < 16; t++)
            {
                Vector3 c = new Vector3(Rand.Range(16f, p.W - 16f), 0f, Rand.Range(16f, p.H - 16f));
                if ((c - p.MidV).magnitude < 26f) continue;
                float len = Rand.Range(12f, 32f);
                if (E_Hull(p, c, Rand.Range(0f, 360f), len, len * Rand.Range(0.28f, 0.36f), 0.16f, wreck, true)) made++;
            }
            // anchors lying about, their chain beside them
            ThingDef chain = F("ChainHeap");
            for (int k = 0; k < (p.W * p.H) / 6000; k++)
            {
                IntVec3 a = new IntVec3(Rand.Range(12, p.W - 12), 0, Rand.Range(12, p.H - 12));
                if (p.Middle(a) || p.Solid(a)) continue;
                bool clear = true;
                p.Disc(p.V(a), 6f, delegate(IntVec3 c) { if (c.GetEdifice(p.map) != null) clear = false; });
                if (!clear) continue;
                Rot4 r = Rot4.Random;
                Anchor(p, a, r);
                if (Chance(0.6f)) { IntVec3 ch = a - r.FacingCell * 2 + r.RighthandCell; Put(p, chain, ch.x, ch.z); }
            }
            p.stuff = keepStuff;
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            Unspeck(p, 12);                                                    // (round 212) and a wreck's hull sealed all round
            // (round 185) the salvagers' camp on the near side of the great ship: the winch they were lifting her bell with,
            // and what they had already pulled out of the wrecks, sorted
            ThingDef winch = F("SalvageWinch"), fittings = F("FittingsPile");
            bool w = false; int piles = 2;
            for (int t = 0; t < 60 && (!w || piles > 0); t++)
            {
                IntVec3 c = (great + new Vector3(Rand.Range(-26f, 26f), 0f, -Rand.Range(17f, 24f))).ToIntVec3();
                if (!w) { if (G_Room(p, winch, c, 1) && G_Joined(p, c, 60)) { Put(p, winch, c.x, c.z); w = true; } continue; }
                if (G_Room(p, fittings, c, 1) && G_Joined(p, c, 60)) { Put(p, fittings, c.x, c.z); piles--; }
            }
            // (round 397) close under the wrecks, out of their sides, the cargo they were carrying: burst crates and staved-in
            // barrels spilled over the silt; out in the open silt, far from any of them, the buoys that marked where they
            // went down, sunk after them and lying on their sides with the weed grown up their chains
            {
                ThingDef cargo = F("SpilledCargo"), buoy = F("SunkBuoys");
                for (int gx = 4; gx < p.map.Size.x - 4; gx += 6)
                    for (int gz = 4; gz < p.map.Size.z - 4; gz += 6)
                    {
                        IntVec3 c = new IntVec3(gx + Rand.RangeInclusive(-2, 2), 0, gz + Rand.RangeInclusive(-2, 2));
                        if (!p.In(c) || p.Solid(c) || c.GetEdifice(p.map) != null || p.Middle(c)) continue;
                        TerrainDef tt = c.GetTerrain(p.map);
                        if (tt != p.main && tt != p.lo) continue;                                      // not in a hull or a heap
                        float near = 99f;
                        foreach (IntVec3 o in GenRadial.RadialCellsAround(c, 9f, true))
                        {
                            if (!o.InBounds(p.map)) continue;
                            Building e = o.GetEdifice(p.map);
                            if (e != null && e.def == ThingDefOf.Wall) { float dd = Mathf.Sqrt((o.x - c.x) * (o.x - c.x) + (o.z - c.z) * (o.z - c.z)); if (dd < near) near = dd; }
                        }
                        ThingDef t = near >= 1.5f && near <= 5f ? cargo : near > 9f ? buoy : null;
                        if (t == null || !Chance(t == cargo ? 0.55f : 0.3f) || !G_Room(p, t, c, 1) || !G_Joined(p, c, 60)) continue;
                        Put(p, t, c.x, c.z);
                    }
            }
            // (round 461) the silt between the wrecks was bare: now the weed beds have what the weed has caught balled up in
            // them, wrack round a length of rope with a float or a feather in it; a little out from the hulls, the brass
            // portholes that fell out of them as they rotted, a bolt or two by; and out on the open silt, ballast stones
            // spilled from a hold as she broke up, worn round, half sunk
            {
                ThingDef tangle = F("WeedTangles"), port = F("Portholes"), stones = F("Ballast");
                for (int gx = 5; gx < p.map.Size.x - 5; gx += 6)
                    for (int gz = 5; gz < p.map.Size.z - 5; gz += 6)
                    {
                        IntVec3 c = new IntVec3(gx + Rand.RangeInclusive(-2, 2), 0, gz + Rand.RangeInclusive(-2, 2));
                        if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Solid(c) || c.GetEdifice(p.map) != null || p.Middle(c)) continue;
                        if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                        TerrainDef tt = c.GetTerrain(p.map);
                        if (tt != p.main && tt != p.lo) continue;
                        float near = 99f;
                        foreach (IntVec3 o in GenRadial.RadialCellsAround(c, 9f, true))
                        {
                            if (!o.InBounds(p.map)) continue;
                            Building e = o.GetEdifice(p.map);
                            if (e != null && e.def == ThingDefOf.Wall) { float dd = Mathf.Sqrt((o.x - c.x) * (o.x - c.x) + (o.z - c.z) * (o.z - c.z)); if (dd < near) near = dd; }
                        }
                        ThingDef t; float ch;
                        if (tt == p.lo) { t = tangle; ch = 0.5f; }
                        else if (near > 5f && near <= 9f) { t = port; ch = 0.4f; }
                        else if (near > 9f) { t = stones; ch = 0.35f; }
                        else continue;
                        if (!Chance(ch)) continue;
                        bool clear = true;
                        for (int dx = -1; dx <= 1 && clear; dx++)
                            for (int dz = -1; dz <= 1; dz++)
                            {
                                IntVec3 o = new IntVec3(c.x + dx, 0, c.z + dz);
                                if (!o.InBounds(p.map) || o.GetEdifice(p.map) != null) { clear = false; break; }
                            }
                        if (!clear || !G_Room(p, t, c, 0) || !G_Joined(p, c, 60)) continue;
                        Put(p, t, c.x, c.z);
                    }
            }
        }

        // a hull: pointed at the bow, square at the stern, open in places; timbers in her, and her bits about her
        static Vector3 E_Dir(float ang) { float r = ang * Mathf.Deg2Rad; return new Vector3(Mathf.Cos(r), 0f, Mathf.Sin(r)); }   // 0 east, 90 north

        static bool E_Hull(PitPlan p, Vector3 c, float ang, float len, float beam, float gaps, ThingDef wreck, bool check)
        {
            Vector3 dir = E_Dir(ang), side = E_Dir(ang + 90f);
            if (check)
            {
                bool clash = false;
                p.Disc(c, len / 2f + 2f, delegate(IntVec3 cell) { if (cell.GetEdifice(p.map) != null || p.Middle(cell) || !p.In(cell)) clash = true; });
                if (clash) return false;
            }
            for (float u = -len / 2f; u <= len / 2f; u += 0.5f)
            {
                float half = E_Half(u, len, beam);
                for (float w = -half + 1f; w < half; w += 0.7f) { IntVec3 f = (c + dir * u + side * w).ToIntVec3(); if (!p.Middle(f)) p.Floor(f, p.hi); }
                for (int s = -1; s <= 1; s += 2) if (!Chance(gaps)) p.Wall((c + dir * u + side * s * half).ToIntVec3());
            }
            foreach (int s in new[] { -1, 1 }) p.Line(c - dir * len / 2f + side * s * E_Half(-len / 2f, len, beam), c - dir * len / 2f, 1f, delegate(IntVec3 cell) { if (!Chance(gaps)) p.Wall(cell); });
            // stove in on one side, where she struck: a way into her
            float bu = Rand.Range(-len * 0.25f, len * 0.25f), bs = Chance(0.5f) ? 1f : -1f;
            for (float u = bu - 1.5f; u <= bu + 1.5f; u += 0.5f)
                for (float w = -0.6f; w <= 0.6f; w += 0.3f) { IntVec3 d = (c + dir * u + side * (bs * E_Half(u, len, beam) + w)).ToIntVec3(); if (d.InBounds(p.map)) p.Clear(d); }
            // timbers in her, her wheel aft, her rudder off the stern, her figurehead off the bow, now and then
            int timbers = Mathf.RoundToInt(len * beam / 30f) + 1;
            for (int k = 0; k < timbers; k++)
            {
                IntVec3 t = (c + dir * Rand.Range(-len * 0.4f, len * 0.4f) + side * Rand.Range(-beam * 0.3f, beam * 0.3f)).ToIntVec3();
                Put(p, wreck, t.x, t.z);
            }
            if (Chance(0.35f)) { IntVec3 w = (c - dir * len * 0.33f).ToIntVec3(); Put(p, F("ShipsWheel"), w.x, w.z); }
            if (Chance(0.4f)) { IntVec3 r = (c - dir * (len / 2f + 2f) + side * Rand.Range(-2f, 2f)).ToIntVec3(); Put(p, F("Rudder"), r.x, r.z); }
            if (Chance(0.3f)) { IntVec3 f = (c + dir * (len / 2f + 2.5f) + side * Rand.Range(-3f, 3f)).ToIntVec3(); Put(p, F("Figurehead"), f.x, f.z); }
            if (len > 18f && Chance(0.55f))
            {
                // her mast, fallen out over one side in broken lengths
                Vector3 m = E_Dir(ang + 90f + Rand.Range(-35f, 35f)) * (Chance(0.5f) ? 1f : -1f);
                for (float k = beam / 2f + 1f; k < beam / 2f + len * 0.6f; k += 1f) if (Chance(0.7f)) p.Wall((c + dir * (len * 0.1f) + m * k).ToIntVec3());
            }
            return true;
        }
        static float E_Half(float u, float len, float beam)
        {
            float f = (u + len / 2f) / len;
            return beam / 2f * (f > 0.65f ? Mathf.Sqrt(Mathf.Max(0f, (1f - f) / 0.35f)) : f < 0.06f ? 0.85f : 1f);
        }

        static void E_GreatShip(PitPlan p, Vector3 c, float ang, float len, float beam, ThingDef wreck)
        {
            Vector3 dir = E_Dir(ang), side = E_Dir(ang + 90f);
            p.Disc(c, len / 2f + 4f, delegate(IntVec3 cell) { if (!p.Middle(cell)) p.Clear(cell); });
            E_Hull(p, c, ang, len, beam, 0.03f, wreck, false);
            // her bulkheads, a way through each
            for (int k = 1; k <= 4; k++)
            {
                float u = -len / 2f + len * k / 5f, half = E_Half(u, len, beam);
                p.Line(c + dir * u - side * (half - 0.5f), c + dir * u + side * (half - 0.5f), 1f, delegate(IntVec3 cell) { p.Wall(cell); });
                for (float w = -1f; w <= 1f; w += 0.5f) { IntVec3 d = (c + dir * u + side * w).ToIntVec3(); p.Clear(d); p.doors.Add(d); }
            }
            // broken in two, just forward of midships: a rift of silt across her, timbers spilled in it
            float brk = len * 0.08f;
            for (float u = brk - 2.5f; u <= brk + 2.5f; u += 0.5f)
                for (float w = -beam / 2f - 2f; w <= beam / 2f + 2f; w += 0.5f)
                {
                    IntVec3 cell = (c + dir * u + side * w).ToIntVec3();
                    if (!cell.InBounds(p.map) || p.Middle(cell)) continue;
                    p.Clear(cell); p.Floor(cell, p.lo);
                }
            for (int k = 0; k < 6; k++) { IntVec3 t = (c + dir * (brk + Rand.Range(-2f, 2f)) + side * Rand.Range(-beam / 2f, beam / 2f)).ToIntVec3(); Put(p, wreck, t.x, t.z); }
            // her holds: timbers along them, the chain in the bow, the wheel aft
            for (int k = 0; k < 40; k++)
            {
                float u = Rand.Range(-len * 0.45f, len * 0.45f), half = E_Half(u, len, beam);
                IntVec3 t = (c + dir * u + side * (Chance(0.5f) ? 1f : -1f) * (half - 1.6f)).ToIntVec3();
                Put(p, wreck, t.x, t.z);
            }
            for (int k = 0; k < 3; k++) { IntVec3 ch = (c + dir * (len * 0.36f + k * 1.5f) + side * Rand.Range(-2f, 2f)).ToIntVec3(); Put(p, F("ChainHeap"), ch.x, ch.z); }
            IntVec3 wh = (c - dir * len * 0.42f).ToIntVec3(); Put(p, F("ShipsWheel"), wh.x, wh.z);
            IntVec3 fh = (c + dir * (len / 2f + 3f) + side * 2f).ToIntVec3(); Put(p, F("Figurehead"), fh.x, fh.z);
            IntVec3 rd = (c - dir * (len / 2f + 3f) - side * 2f).ToIntVec3(); Put(p, F("Rudder"), rd.x, rd.z);
            // her masts, fallen out across the silt, each with its yards across it
            Vector3 fall = side * (Chance(0.5f) ? 1f : -1f);
            foreach (float at in new[] { -0.25f, 0.05f, 0.3f })
            {
                float fallAng = ang + (fall.x * side.x + fall.z * side.z > 0f ? 90f : -90f) + Rand.Range(-18f, 18f);
                Vector3 m = E_Dir(fallAng);
                Vector3 foot = c + dir * (len * at) + fall * (beam / 2f + 1f);
                float mastLen = Rand.Range(26f, 40f);
                for (float k = 0f; k < mastLen; k += 1f) if (Chance(0.78f)) p.Wall((foot + m * k).ToIntVec3());
                Vector3 across = E_Dir(fallAng + 90f);
                foreach (float y in new[] { 0.45f, 0.75f })
                    for (float k = -5f; k <= 5f; k += 1f) if (Chance(0.7f)) p.Wall((foot + m * (mastLen * y) + across * k).ToIntVec3());
            }
        }

        static void E_BoatRows(PitPlan p, CellRect area, ThingDef wreck)
        {
            ThingDef dinghy = F("SunkDinghy");
            for (int z = area.minZ + 3; z <= area.maxZ - 3; z += 7)
            {
                for (int x = area.minX; x <= area.maxX; x++) for (int k = -1; k <= 2; k++) { IntVec3 c = new IntVec3(x, 0, z + k); if (p.In(c) && !p.Solid(c) && !p.Middle(c)) p.Floor(c, p.hi); }
                for (int x = area.minX + 1; x <= area.maxX - 1; x += 4)
                {
                    if (Chance(0.86f)) PutBig(p, dinghy, new IntVec3(x, 0, z));
                    else if (Chance(0.5f)) Put(p, wreck, x, z);
                }
            }
        }

        static void E_Heap(PitPlan p, Vector3 c, float r, ThingDef wreck)
        {
            Pad(p, c, r, p.hi);
            for (int k = 0; k < Rand.Range(6, 10); k++)
            {
                // a broken length of hull: an arc of planking at any angle
                Vector3 o = c + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, r * 0.6f);
                float ar = Rand.Range(4f, 9f), a0 = Rand.Range(0f, 360f), span = Rand.Range(60f, 120f);
                for (float a = a0; a < a0 + span; a += 360f / (Mathf.PI * 2f * ar * 1.6f))
                    if (!Chance(0.42f)) p.Wall((o + Vector3Utility.FromAngleFlat(a) * ar).ToIntVec3());
            }
            p.Disc(c, r, delegate(IntVec3 cell) { if (Chance(0.09f)) Put(p, wreck, cell.x, cell.z); });
            ThingDef ribs = F("HullRibs");
            for (int k = 0; k < 4; k++) { IntVec3 t = (c + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(2f, r)).ToIntVec3(); Put(p, ribs, t.x, t.z); }
            foreach (string piece in new[] { "ShipsWheel", "Rudder", "ChainHeap" })
                if (Chance(0.6f)) { IntVec3 t = (c + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(2f, r)).ToIntVec3(); Put(p, F(piece), t.x, t.z); }
        }

        // ================================================================ THE FIELD OF BELLS
        // "Old brass diving bells lie everywhere on the dark silt, hundreds of them, their chains going up into the black.
        // None of them came up again."
        //  - an open field of dark silt, no walls in it anywhere;
        //  - the tracks: long straight lines across it where the ships went over and let their bells down one after
        //    another, the bells lying along each line, each dragged a little way by its chain;
        //  - the drifts: where the bells lie thickest, hundreds of them, on their sides or standing on their rims with their
        //    chains taut, and chains hanging down out of the black with nothing on them;
        //  - the craters: where the great bells came down hard, a bathysphere sunk in a ring of thrown-up silt, its hoses
        //    and its ballast round it; the old bell frames (two posts and a bell between); one place where the chains
        //    hang as thick as a forest.
        static void BellFieldLayout(PitPlan p)
        {
            p.ownExtras = true;
            foreach (IntVec3 c in p.map.AllCells) p.Floor(c, p.main);       // dark silt, all over
            Perlin sink = new Perlin(0.03, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            foreach (IntVec3 c in p.map.AllCells) if ((float)sink.GetValue(c.x, 0, c.z) > 0.55f) p.Floor(c, p.lo);   // a few soft hollows
            ThingDef bell = F("DivingBell"), upright = F("UprightBell"), chainDown = F("ChainDown"), weights = F("BallastWeights"), hose = F("AirHose");
            // the craters, first: they want room
            for (int k = 0; k < 5; k++)
            {
                Vector3 at = PlaceSpot(p, 22, 26f);
                p.Disc(at, 7f, delegate(IntVec3 c) { if (!p.Middle(c) && !p.Solid(c)) p.Floor(c, p.hi); });
                p.Disc(at, 4.4f, delegate(IntVec3 c) { if (!p.Middle(c) && !p.Solid(c)) p.Floor(c, p.lo); });
                PutBig(p, F("Bathysphere"), at.ToIntVec3());
                for (int h = 0; h < 3; h++) { IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(3f, 6f)).ToIntVec3(); Put(p, h == 0 ? weights : hose, c.x, c.z); }
                IntVec3 cd = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * 5.5f).ToIntVec3(); Put(p, chainDown, cd.x, cd.z);
            }
            // the chain forest
            Vector3 forest = PlaceSpot(p, 30, 40f);
            for (int k = 0; k < 70; k++) { IntVec3 c = (forest + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Mathf.Sqrt(Rand.Value) * 15f).ToIntVec3(); Put(p, chainDown, c.x, c.z); }
            // the bell frames
            for (int k = 0; k < 6; k++)
            {
                Vector3 at = PlaceSpot(p, 14, 10f), s = Vector3Utility.FromAngleFlat(Rand.Range(0, 2) * 90f);
                Post(p, (at + s * 2f).ToIntVec3()); Post(p, (at - s * 2f).ToIntVec3());
                Pad(p, at, 1.2f, p.lo);
                Put(p, upright, at.ToIntVec3().x, at.ToIntVec3().z);
            }
            // the tracks
            for (int t = 0; t < 6; t++)
            {
                float ang = Rand.Range(0f, 180f);
                Vector3 dir = Vector3Utility.FromAngleFlat(ang), side = Vector3Utility.FromAngleFlat(ang + 90f);
                Vector3 through = p.MidV + side * Rand.Range(-p.W * 0.38f, p.W * 0.38f);
                float gapAt = Rand.Range(-60f, 60f);
                for (float u = -p.W * 0.7f; u < p.W * 0.7f; u += Rand.Range(5f, 9f))
                {
                    if (Mathf.Abs(u - gapAt) < 10f) continue;
                    Vector3 at = through + dir * u + side * Rand.Range(-1.5f, 1.5f);
                    IntVec3 c = at.ToIntVec3();
                    if (!p.In(c) || c.InHorDistOf(p.mid, 13f)) continue;
                    Strip(p, at, at - dir * Rand.Range(3f, 7f), 1.3f, p.lo);           // dragged a little way by its chain
                    Put(p, Chance(0.25f) ? upright : bell, c.x, c.z);
                    if (Chance(0.2f)) Put(p, chainDown, c.x + 1, c.z);
                }
            }
            // the drifts
            Perlin drift = new Perlin(0.025, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            foreach (IntVec3 c in p.map.AllCells)
            {
                if (!p.In(c) || c.InHorDistOf(p.mid, 13f)) continue;
                float v = (float)drift.GetValue(c.x, 0, c.z);
                if (v < 0.15f) { if (Chance(0.002f)) Put(p, bell, c.x, c.z); continue; }
                float dense = Mathf.Min(0.08f, (v - 0.15f) * 0.2f + 0.02f);
                if (Chance(0.3f)) p.Floor(c, p.hi);                                      // silt thrown up where they came down
                if (Chance(dense)) Put(p, Chance(0.2f) ? upright : bell, c.x, c.z);
                else if (Chance(0.004f)) Put(p, chainDown, c.x, c.z);
                else if (Chance(0.0015f)) Put(p, Chance(0.5f) ? weights : hose, c.x, c.z);
            }
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            // (round 414) the open silt between the drifts was bare: the prints the bells left where they sat and were hauled
            // up again, and the sounding leads let down ahead of them on their marked lines; and in the soft black hollows,
            // air still seeping up from bells gone down into them mouth first. Never beside anything standing
            ThingDef printD = F("BellPrint"), leadD = F("SoundingLead"), seepD = F("AirSeep");
            for (int sx = 7; printD != null && leadD != null && seepD != null && sx < p.W - 7; sx += 6)
                for (int sz = 7; sz < p.H - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, 14f)) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    ThingDef what;
                    if (tf == p.main) { if (!Chance(0.32f)) continue; what = Chance(0.6f) ? printD : leadD; }
                    else if (tf == p.lo) { if (!Chance(0.5f)) continue; what = seepD; }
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
            // (round 516) the open silt far from the drifts was still bare: what the divers who came out of the bells left
            // there, a helmet lying on its side or a lifeline in a loose coil; and lengths of the bells' chains, parted far up
            // and come down in a heavy S. Only on the plain dark silt, only where little else lies near, never beside
            // anything standing
            ThingDef helmD = F("DiverHelmets"), coilD = F("LifelineCoils"), fallD = F("FallenChain");
            for (int sx = 7; helmD != null && coilD != null && fallD != null && sx < p.W - 7; sx += 4)
                for (int sz = 7; sz < p.H - 7; sz += 4)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-1, 1), 0, sz + Rand.RangeInclusive(-1, 1));
                    if (!c.InBounds(p.map) || !p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 1.5f) || c.InHorDistOf(p.mid, 14f) || c.GetTerrain(p.map) != p.main) continue;
                    if (!Chance(0.35f)) continue;
                    int near = 0;
                    for (int dx = -4; dx <= 4 && near < 2; dx++)
                        for (int dz = -4; dz <= 4 && near < 2; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (q.InBounds(p.map) && q.GetEdifice(p.map) != null) near++;
                        }
                    if (near >= 2) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    float r = Rand.Value;
                    ThingDef what = r < 0.3f ? helmD : r < 0.65f ? coilD : fallD;
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }
    }
}
