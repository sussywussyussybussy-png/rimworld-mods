using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 4 of the perfect cesspit: the drowned ballroom, which was one great box (and too like the cathedral).
// Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED BALLROOM. "A great sprung floor of parquet gone dark and swollen, gilt mirrors down the walls, little
        // gold chairs along them, and from the ceiling, far up, the chandeliers, still lit somehow." Now the assembly rooms
        // it belongs to, in their grounds:
        //  - the ballroom round the hole: the parquet with a marble surround and a ring inlaid round the middle; pilasters
        //    down the long walls, between them on the garden side French doors out to the terrace, on the other the gilt
        //    mirrors (six only, so PitBallroom's last mirror can be found) and potted palms; gold chairs in pairs in every
        //    bay; the chandeliers in two rows; at the west end the band's dais, its music stands and chairs empty (the band
        //    is behind the last mirror); at the east end double doors to supper;
        //  - in front, the foyer with the grand staircase up either side; off it the cloakroom of evening cloaks, the
        //    ladies' retiring room of settees, the card room of whist tables;
        //  - the supper room, long tables laid under white cloths, the punch bowl; the pantry behind;
        //  - the terrace along the garden side behind its balustrade, steps down to the garden: a parterre of box-edged
        //    beds round a fountain, walks crossing at it, urns at the corners, a lime walk round;
        //  - the carriage sweep in front, lamps and limes along the drive, a turning circle; railings and gates round all.
        static void BallroomLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.04f);
            int mx = p.mid.x, mz = p.mid.z;
            CellRect site = p.Inset(8);
            TerrainDef parquet = p.main, marble = p.hi, soil = p.lo, lawn = C_Terrain("OS_PitParkLawn", p.lo);
            Fill(p, site, lawn);                                                                                            // the grounds, under grass
            ThingDef chair = F(PitBallroom.ChairDef), mirror = F(PitBallroom.MirrorDef), chand = F(PitBallroom.ChandelierDef), palm = F("PottedPalm");
            ThingDef lime = F("LimeTree"), urn = F("FlowerUrn"), box = F("BoxHedge"), topiary = F("Topiary"), lamp = F("IronLamppost"), bench = F("Bench");
            int half = Mathf.Min(44, (p.W - 70) / 2);
            CellRect B = Span(mx - half - 6, mz - 27, mx + half - 7, mz + 26);
            int S0 = B.maxX, S1 = Mathf.Min(B.maxX + 28, site.maxX - 14);
            int frontZ = Mathf.Max(B.minZ - 20, site.minZ + 30);

            // the railings round the grounds, the gates on the drive
            foreach (IntVec3 c in site.EdgeCells)
            {
                if (c.z == site.minZ && Mathf.Abs(c.x - mx) <= 3) { p.Clear(c); p.doors.Add(c); continue; }
                if (((c.x + c.z) & 1) == 0) Post(p, c);
            }
            // the carriage sweep: the drive up from the gates, the turning circle before the doors, limes and lamps along it
            int circleZ = (site.minZ + frontZ) / 2 + 4;
            Strip(p, new Vector3(mx + 0.5f, 0f, site.minZ), new Vector3(mx + 0.5f, 0f, frontZ), 5f, marble);
            p.Ring(new Vector3(mx + 0.5f, 0f, circleZ + 0.5f), 10f, 3, 0f, delegate(IntVec3 c) { p.Floor(c, marble); });
            Put(p, topiary, mx, circleZ);
            for (int a = 0; a < 360; a += 45) { IntVec3 c = new IntVec3(mx, 0, circleZ) + (Vector3Utility.FromAngleFlat(a) * 14f).ToIntVec3(); Most(p, lamp, c.x, c.z, 0.9f); }
            for (int z = site.minZ + 4; z < circleZ - 14; z += 7) { Put(p, lime, mx - 6, z); Put(p, lime, mx + 7, z); }

            // the ballroom
            Walls(p, B, parquet);
            foreach (IntVec3 c in B.ContractedBy(1)) if (!B.ContractedBy(3).Contains(c)) p.Floor(c, marble);       // the surround
            p.Ring(new Vector3(mx + 0.5f, 0f, mz + 0.5f), 16f, 0, 0f, delegate(IntVec3 c) { p.Floor(c, marble); });
            p.Ring(new Vector3(mx + 0.5f, 0f, mz + 0.5f), 18f, 0, 0f, delegate(IntVec3 c) { p.Floor(c, marble); });
            // the band's dais at the west end
            CellRect dais = Span(B.minX + 1, mz - 14, B.minX + 10, mz + 14);
            Fill(p, dais, marble);
            ThingDef stand = F("MusicStand");
            for (int z = mz - 9; z <= mz + 9; z += 3) { Put(p, stand, B.minX + 7, z); Put(p, chair, B.minX + 6, z); }
            for (int z = mz - 6; z <= mz + 6; z += 3) { Put(p, stand, B.minX + 4, z); Put(p, chair, B.minX + 3, z); }
            Put(p, palm, dais.maxX, dais.minZ); Put(p, palm, dais.maxX, dais.maxZ);
            // the bays down the long walls
            int bayW = 8, mirrors = 0;
            var bays = new List<int>();
            for (int x = dais.maxX + 6; x + bayW / 2 < B.maxX - 2; x += bayW) bays.Add(x);
            for (int i = 0; i < bays.Count; i++)
            {
                int x = bays[i];
                Post(p, new IntVec3(x - bayW / 2, 0, B.maxZ - 1)); Post(p, new IntVec3(x - bayW / 2, 0, B.minZ + 1));        // pilasters
                Gap(p, new IntVec3(x, 0, B.maxZ), true, 2);                                                                 // French doors to the terrace
                foreach (int d in new[] { -3, -2, 2, 3 }) { Most(p, chair, x + d, B.maxZ - 1, 0.9f); Most(p, chair, x + d, B.minZ + 1, 0.9f); }
                bool door = Mathf.Abs(x - mx) <= 4;
                if (door) continue;
                if (mirrors < 4 && i % 2 == 1) { Put(p, mirror, x, B.minZ + 1); mirrors++; }
                else Put(p, palm, x, B.minZ + 1);
            }
            Gap(p, new IntVec3(mx, 0, B.minZ), true, 5);                                                                    // from the foyer
            // the east end: the double doors to supper between two mirrors, chairs along it
            Gap(p, new IntVec3(B.maxX, 0, mz), false, 3);
            Put(p, mirror, B.maxX - 1, mz - 10); Put(p, mirror, B.maxX - 1, mz + 10);
            for (int z = B.minZ + 4; z <= B.maxZ - 4; z += 2) if (Mathf.Abs(z - mz) > 3 && Mathf.Abs(Mathf.Abs(z - mz) - 10) > 1) Most(p, chair, B.maxX - 1, z, 0.8f);
            // the chandeliers, in two rows
            for (int x = dais.maxX + 8; x < B.maxX - 5; x += 13) { Put(p, chand, x, mz - 12); Put(p, chand, x + 6, mz + 12); }

            // the foyer, with the grand staircase up either side; the cloakroom and the retiring room west, the card room east
            CellRect F0 = Span(mx - 14, frontZ, mx + 14, B.minZ);
            Walls(p, F0, marble);
            Gap(p, new IntVec3(mx, 0, F0.minZ), true, 5);
            ThingDef stair = F("BallroomStair");
            for (int z = F0.minZ + 4; z <= F0.maxZ - 3; z++) for (int k = 0; k < 3; k++) { Put(p, stair, F0.minX + 2 + k, z); Put(p, stair, F0.maxX - 2 - k, z); }
            Put(p, palm, mx - 4, F0.minZ + 2); Put(p, palm, mx + 4, F0.minZ + 2);
            CellRect cloak = Span(mx - 32, frontZ, mx - 14, B.minZ), retire = Span(B.minX, frontZ, mx - 32, B.minZ), cards = Span(mx + 14, frontZ, Mathf.Min(mx + 38, B.maxX), B.minZ);
            Walls(p, cloak, parquet); Walls(p, retire, parquet); Walls(p, cards, parquet);
            Gap(p, new IntVec3(cloak.maxX, 0, cloak.CenterCell.z), false, 1);
            Gap(p, new IntVec3(cloak.minX, 0, cloak.CenterCell.z + 4), false, 1);
            Gap(p, new IntVec3(retire.CenterCell.x, 0, B.minZ), true, 1);
            Gap(p, new IntVec3(cards.minX, 0, cards.CenterCell.z), false, 1);
            Gap(p, new IntVec3(cards.CenterCell.x, 0, B.minZ), true, 1);
            ThingDef cloaks = F("EveningCloaks");
            for (int z = cloak.minZ + 3; z <= cloak.maxZ - 3; z += 4) for (int x = cloak.minX + 2; x <= cloak.maxX - 5; x++) Put(p, cloaks, x, z);
            ThingDef settee = F("Settee");
            for (int z = retire.minZ + 4; z <= retire.maxZ - 4; z += 6)
                for (int x = retire.minX + 4; x <= retire.maxX - 4; x += 6) { Put(p, settee, x, z); Most(p, settee, x, z + 2, 0.7f); }
            Put(p, palm, retire.minX + 1, retire.minZ + 1); Put(p, palm, retire.maxX - 1, retire.minZ + 1);
            ThingDef table = F("CardTable");
            for (int z = cards.minZ + 5; z <= cards.maxZ - 4; z += 7)
                for (int x = cards.minX + 5; x <= cards.maxX - 4; x += 7)
                {
                    Put(p, table, x, z);
                    Put(p, chair, x + 1, z); Put(p, chair, x - 1, z); Put(p, chair, x, z + 1); Put(p, chair, x, z - 1);
                }

            // the supper room and the pantry
            if (S1 - S0 >= 16)
            {
                CellRect sup = Span(S0, mz - 20, S1, mz + 20);
                Walls(p, sup, parquet);
                Gap(p, new IntVec3(B.maxX, 0, mz), false, 3);                     // (round 63) the double doors again: its walls shut them
                ThingDef st = F("SupperTable");
                for (int x = sup.minX + 5; x <= sup.maxX - 4; x += 7)
                    for (int z = sup.minZ + 4; z <= sup.maxZ - 4; z++)
                    {
                        if (Mathf.Abs(z - mz) <= 2) continue;
                        Put(p, st, x, z);
                        if ((z & 1) == 0) { Most(p, chair, x - 1, z, 0.9f); Most(p, chair, x + 1, z, 0.9f); }
                    }
                Put(p, F("PunchBowl"), sup.maxX - 2, mz); Put(p, palm, sup.maxX - 1, sup.minZ + 1); Put(p, palm, sup.maxX - 1, sup.maxZ - 1);
                if (site.maxX - sup.maxX > 14)
                {
                    CellRect pan = Span(sup.maxX, mz - 9, sup.maxX + 11, mz + 9);
                    Walls(p, pan, marble);
                    Gap(p, new IntVec3(sup.maxX, 0, mz + 6), false, 1); Gap(p, new IntVec3(pan.maxX, 0, mz), false, 1);
                    for (int z = pan.minZ + 3; z <= pan.maxZ - 3; z++) Put(p, F("PrepTable"), pan.CenterCell.x, z);
                    Put(p, F("Sink"), pan.maxX - 1, pan.minZ + 2); Put(p, F("Sink"), pan.maxX - 1, pan.maxZ - 2);
                }
            }

            // the terrace and its balustrade, steps down the middle
            CellRect ter = Span(B.minX, B.maxZ + 1, B.maxX, B.maxZ + 7);
            Fill(p, ter, marble);
            ThingDef bal = F("StoneBalustrade");
            for (int x = ter.minX; x <= ter.maxX; x++) if (Mathf.Abs(x - mx) > 2) Put(p, bal, x, ter.maxZ);
            for (int x = ter.minX + 6; x < ter.maxX - 4; x += 12) if (Mathf.Abs(x - mx) > 6) Put(p, bench, x, ter.maxZ - 2);
            Put(p, urn, mx - 3, ter.maxZ + 1); Put(p, urn, mx + 3, ter.maxZ + 1);
            // the garden: walks crossing at the fountain, box-edged beds, a lime walk round
            CellRect G = Span(Mathf.Max(site.minX + 4, B.minX - 14), ter.maxZ + 2, Mathf.Min(site.maxX - 4, S1 + 4), site.maxZ - 4);
            if (G.Height > 30)
            {
                int gz = (G.minZ + G.maxZ) / 2;
                Strip(p, new Vector3(mx + 0.5f, 0f, G.minZ), new Vector3(mx + 0.5f, 0f, G.maxZ), 3f, marble);
                Strip(p, new Vector3(G.minX, 0f, gz + 0.5f), new Vector3(G.maxX, 0f, gz + 0.5f), 3f, marble);
                p.Disc(new Vector3(mx + 0.5f, 0f, gz + 0.5f), 6.5f, delegate(IntVec3 c) { p.Floor(c, marble); });
                PutBig(p, F("GardenFountain"), new IntVec3(mx, 0, gz));
                for (int a = 45; a < 360; a += 90) { IntVec3 c = new IntVec3(mx, 0, gz) + (Vector3Utility.FromAngleFlat(a) * 7f).ToIntVec3(); Put(p, bench, c.x, c.z); }
                // the beds, in each quarter
                foreach (CellRect q in new[] { Span(G.minX + 5, G.minZ + 3, mx - 4, gz - 4), Span(mx + 4, G.minZ + 3, G.maxX - 5, gz - 4), Span(G.minX + 5, gz + 4, mx - 4, G.maxZ - 5), Span(mx + 4, gz + 4, G.maxX - 5, G.maxZ - 5) })
                {
                    if (q.Width < 12 || q.Height < 10) continue;
                    for (int z = q.minZ; z + 8 <= q.maxZ; z += 11)
                        for (int x = q.minX; x + 11 <= q.maxX; x += 14)
                        {
                            CellRect bed = new CellRect(x, z, 11, 8);
                            foreach (IntVec3 c in bed) p.Floor(c, soil);
                            foreach (IntVec3 c in bed.EdgeCells) if (c.x != bed.CenterCell.x) Put(p, box, c.x, c.z);
                            Put(p, ((x / 14 + z / 11) & 1) == 0 ? topiary : urn, bed.CenterCell.x, bed.CenterCell.z);
                            for (int ax = x - 2; ax <= x + 12; ax++) for (int az = z - 2; az <= z + 9; az++)
                            {
                                IntVec3 c = new IntVec3(ax, 0, az);
                                if (!bed.Contains(c) && c.InBounds(p.map) && !p.Middle(c)) p.Floor(c, marble);    // gravel round
                            }
                        }
                }
                for (int x = G.minX; x <= G.maxX; x += 8) { Put(p, lime, x, G.maxZ); if (x < ter.minX - 2 || x > ter.maxX + 2) Put(p, lime, x, G.minZ); }
                for (int z = G.minZ + 8; z < G.maxZ; z += 8) { Put(p, lime, G.minX, z); Put(p, lime, G.maxX, z); }
            }
            // west of the house, the summerhouse looking over the lawn; east, the lily pond in its stone kerb
            int wx = (site.minX + B.minX) / 2;
            if (B.minX - site.minX > 30)
            {
                CellRect sh = Span(wx - 5, mz - 4, wx + 5, mz + 4);
                Walls(p, sh, parquet);
                Gap(p, new IntVec3(sh.maxX, 0, mz), false, 3);
                Put(p, F("Settee"), sh.minX + 2, mz); Put(p, bench, sh.CenterCell.x, sh.maxZ - 1); Put(p, palm, sh.minX + 1, sh.maxZ - 1);
                Strip(p, new Vector3(sh.maxX + 1f, 0f, mz + 0.5f), new Vector3(B.minX, 0f, mz + 0.5f), 1f, marble);
            }
            Vector3 pondAt = new Vector3(Mathf.Min(site.maxX - 22, S1 + 4) + 0.5f, 0f, (site.minZ + frontZ) / 2 + 0.5f);
            if (pondAt.x - mx > 30)
            {
                p.Disc(pondAt, 9f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, soil); });
                p.Ring(pondAt, 10f, 0, 0f, delegate(IntVec3 c) { p.Floor(c, marble); });
                for (int a = 0; a < 360; a += 40) { IntVec3 c = (pondAt + Vector3Utility.FromAngleFlat(a + Rand.Range(-8f, 8f)) * 8.2f).ToIntVec3(); Most(p, F("Reeds"), c.x, c.z, 0.7f); }
                for (int a = 0; a < 360; a += 90) { IntVec3 c = (pondAt + Vector3Utility.FromAngleFlat(a + 45f) * 12f).ToIntVec3(); Put(p, bench, c.x, c.z); }
                Put(p, F("WillowTree"), Mathf.RoundToInt(pondAt.x) + 12, Mathf.RoundToInt(pondAt.z) + 6);
            }
            // (round 96) the maze on the south-west lawn: walls of clipped yew round a perfect maze (one way to every
            // place, no loops), corridors two wide; in the middle a sundial and a bench, the way in on the east, off the drive
            CellRect maze = new CellRect(0, 0, 0, 0);
            {
                int x0 = site.minX + 8, z0 = site.minZ + 8;
                int n = Mathf.Min(13, Mathf.Min((mx - 22 - x0) / 3, (frontZ - 10 - z0) / 3));
                if (n % 2 == 0) n--;
                if (n >= 7)
                {
                    maze = new CellRect(x0, z0, 3 * n + 1, 3 * n + 1);
                    bool clear = true;
                    foreach (IntVec3 c in maze.ExpandedBy(1)) if (!c.InBounds(p.map) || !Free(p, c) || p.Middle(c)) { clear = false; break; }
                    if (!clear) maze = new CellRect(0, 0, 0, 0);
                    else
                    {
                        // carve: walls everywhere, then a depth-first walk opening a wall between each cell and the next
                        bool[,] open = new bool[3 * n + 1, 3 * n + 1];
                        bool[,] seen = new bool[n, n];
                        int mid = n / 2;
                        List<IntVec2> stack = new List<IntVec2> { new IntVec2(mid, mid) };
                        seen[mid, mid] = true;
                        IntVec2[] dirs = { new IntVec2(1, 0), new IntVec2(-1, 0), new IntVec2(0, 1), new IntVec2(0, -1) };
                        while (stack.Count > 0)
                        {
                            IntVec2 cur = stack[stack.Count - 1];
                            for (int a = 0; a < 2; a++) for (int b = 0; b < 2; b++) open[3 * cur.x + 1 + a, 3 * cur.z + 1 + b] = true;
                            List<IntVec2> next = new List<IntVec2>();
                            foreach (IntVec2 dv in dirs)
                            {
                                int nx = cur.x + dv.x, nz = cur.z + dv.z;
                                if (nx >= 0 && nz >= 0 && nx < n && nz < n && !seen[nx, nz]) next.Add(dv);
                            }
                            if (next.Count == 0) { stack.RemoveAt(stack.Count - 1); continue; }
                            IntVec2 go = next.RandomElement();
                            IntVec2 to = new IntVec2(cur.x + go.x, cur.z + go.z);
                            // the wall between: two cells of it, on the shared edge
                            for (int k = 1; k <= 2; k++)
                            {
                                if (go.x != 0) open[3 * Mathf.Max(cur.x, to.x), 3 * cur.z + k] = true;
                                else open[3 * cur.x + k, 3 * Mathf.Max(cur.z, to.z)] = true;
                            }
                            seen[to.x, to.z] = true;
                            stack.Add(to);
                        }
                        // the middle: the four cells round the centre opened into a little court
                        for (int a = 3 * mid - 2; a <= 3 * mid + 5; a++) for (int b = 3 * mid - 2; b <= 3 * mid + 5; b++)
                            if (a > 0 && b > 0 && a < 3 * n && b < 3 * n) open[a, b] = true;
                        // the way in: on the east side, the cell row nearest the drive's turning circle
                        int ez = Mathf.Clamp(n - 2, 1, n - 1);
                        open[3 * n, 3 * ez + 1] = true; open[3 * n, 3 * ez + 2] = true;
                        for (int a = 0; a <= 3 * n; a++)
                            for (int b = 0; b <= 3 * n; b++)
                            {
                                IntVec3 c = new IntVec3(x0 + a, 0, z0 + b);
                                if (open[a, b]) p.Floor(c, marble); else Put(p, F("MazeHedge"), c.x, c.z);
                            }
                        IntVec3 sd = new IntVec3(x0 + 3 * mid + 1, 0, z0 + 3 * mid + 1);
                        Put(p, F("Sundial"), sd.x, sd.z);
                        Put(p, bench, sd.x - 2, sd.z + 2); Put(p, bench, sd.x + 3, sd.z - 1);
                        // a gravel path from the way in to the drive
                        Strip(p, new Vector3(x0 + 3 * n + 0.5f, 0f, z0 + 3 * ez + 2f), new Vector3(mx - 3f, 0f, z0 + 3 * ez + 2f), 2f, marble);
                    }
                }
            }
            // the lawns either side of the drive: a few old limes and clipped specimens, benches under them
            for (int k = 0; k < 14; k++)
            {
                IntVec3 c = new IntVec3(Rand.Range(site.minX + 6, site.maxX - 6), 0, Rand.Range(site.minZ + 6, frontZ - 6));
                if (Mathf.Abs(c.x - mx) < 18 || maze.ExpandedBy(2).Contains(c)) continue;
                if (Chance(0.6f)) Put(p, lime, c.x, c.z); else { Put(p, topiary, c.x, c.z); Most(p, bench, c.x, c.z - 2, 0.6f); }
            }
            // (round 436) the lawns and the floor were still a fifth bare: the lawn gone to daisies and clover since the
            // last garden party, and on the ballroom's parquet the things dropped on the last night, fans and gloves and
            // dance cards among the petals; clear of the maze, the middle, and anything standing
            ThingDef daisiesDef = F("LawnDaisies"), favoursDef = F("DroppedFavours");
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f) || maze.ExpandedBy(2).Contains(c)) continue;
                    TerrainDef under = c.GetTerrain(p.map);
                    ThingDef what = null;
                    if (under == lawn) { if (Chance(0.42f)) what = daisiesDef; }
                    else if (under == parquet) { if (Chance(0.3f)) what = favoursDef; }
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
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }
    }
}
