using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Noise;

// THE PLACES, batch A (PitPlaces.cs has the helpers): the railway station, the lighthouse, the department store and the
// planetarium, each laid out as its description says. LayBase finds each <Key>Layout by name. Not tested in the game.
// C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        static void A_Floor(PitPlan p, IntVec3 c, TerrainDef t) { if (c.InBounds(p.map) && !p.Solid(c) && !p.Middle(c)) p.Floor(c, t); }
        static IntVec3 A_At(Vector3 c, float angle, float r) { return (c + Vector3Utility.FromAngleFlat(angle) * r).ToIntVec3(); }
        static bool A_NearAngle(float a, float[] angles, float halfDeg)
        {
            for (int i = 0; i < angles.Length; i++) if (Mathf.Abs(Mathf.DeltaAngle(a, angles[i])) < halfDeg) return true;
            return false;
        }
        // a round wall at r round c with doorways at the given angles (RoundRoom's, about any centre)
        static void A_Ring(PitPlan p, Vector3 c, float r, float[] doorAngles, float doorCells)
        {
            float gapDeg = doorCells / Mathf.Max(1f, r) * Mathf.Rad2Deg;
            int n = Mathf.CeilToInt(Mathf.PI * 2f * r * 1.6f);
            HashSet<IntVec3> done = new HashSet<IntVec3>();
            for (int i = 0; i < n; i++)
            {
                float a = i * 360f / n;
                IntVec3 cell = A_At(c, a, r);
                if (!cell.InBounds(p.map) || !done.Add(cell)) continue;
                if (A_NearAngle(a, doorAngles, gapDeg / 2f)) { p.Clear(cell); p.doors.Add(cell); }
                else p.Wall(cell);
            }
        }

        // THE DROWNED RAILWAY STATION. "A railway station, sunk whole under an iron and glass roof gone green: platforms
        // going off into the dark, a big round clock stopped at a quarter to, benches, a tea room with its shutters down,
        // and over every platform a departures board whose letters still turn over."
        //  - the tracks run right across the layer, west to east, the main line on the line the lit train runs along
        //    (PitStir: a fifth of the way up from the middle); between them the platforms, going off into the dark both
        //    ways; under the train shed the columns of the roof in two rows down each, benches between, milk churns,
        //    porters' trolleys, mail sacks, and a departures board (PitStation's) over every platform;
        //  - the concourse on the south side, round the hole: the great clock on its pillar, the indicator boards over the
        //    ticket barriers, benches; the booking hall (the ticket windows, the clerks' desks behind) and the left luggage
        //    office down its west end; the waiting room and the tea room, its shutters down, down its east end; the doors
        //    out onto the cab rank at the front;
        //  - north of the tracks the goods yard: sidings ending at their buffers, and the parcels shed.
        static void StationLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int cx = p.mid.x, line = p.mid.z + p.H / 5;
            ThingDef board = F(PitStation.BoardDef), bench = F("Bench"), trolley = F("LuggageTrolley"), churn = F("MilkChurn"), sacks = F("MailSacks");
            int half = Mathf.Min(p.W / 2 - 20, 86);
            int sx0 = cx - half, sx1 = cx + half;                          // the train shed's roof
            List<int> tracks = new List<int>();
            for (int k = -2; k <= 2; k++) { int z = line + k * 13; if (z > p.mid.z + 20 && z + 12 < p.H - 8) tracks.Add(z); }
            if (!tracks.Contains(line)) tracks.Add(line);
            tracks.Sort();
            // the tracks: two rails of the high floor on a bed of the low, sleepers across
            foreach (int t in tracks)
                for (int x = 1; x < p.W - 1; x++)
                    for (int k = -2; k <= 2; k++)
                    {
                        IntVec3 c = new IntVec3(x, 0, t + k);
                        p.Clear(c);
                        p.Floor(c, Mathf.Abs(k) == 1 || (k == 0 && x % 3 == 0) ? p.hi : p.lo);
                    }
            // the platforms: one south of the first track, one between each pair, one north of the last
            List<int> plats = new List<int>();
            plats.Add(tracks[0] - 10);
            for (int i = 0; i < tracks.Count; i++) plats.Add(tracks[i] + 3);
            int pi = 0;
            foreach (int pz in plats)
            {
                pi++;
                for (int x = 2; x < p.W - 2; x++)
                {
                    bool under = x >= sx0 && x <= sx1;
                    float gone = under ? 0f : Mathf.Clamp01((Mathf.Min(Mathf.Abs(x - sx0), Mathf.Abs(x - sx1)) - 10f) / 60f) * 0.5f;
                    for (int z = pz; z <= pz + 7; z++)
                    {
                        IntVec3 c = new IntVec3(x, 0, z);
                        if (Chance(gone)) continue;                                                      // broken off, out in the dark
                        p.Floor(c, z == pz || z == pz + 7 ? p.hi : p.main);
                    }
                }
                int mz = pz + 3;
                // the roof's columns, in two rows
                for (int x = sx0 + 4; x <= sx1 - 4; x += 12) { Post(p, new IntVec3(x, 0, pz + 2)); Post(p, new IntVec3(x, 0, pz + 5)); }
                // the signals at the platform ends
                Post(p, new IntVec3(sx0 - 8, 0, pz + 1)); Post(p, new IntVec3(sx1 + 8, 0, pz + 6));
                // a departures board over every platform
                Put(p, board, cx - 22 + (pi % 2) * 6, mz); Put(p, board, cx + 26 - (pi % 2) * 6, mz + 1);
                for (int x = sx0 + 10; x <= sx1 - 10; x += 12)
                {
                    if (Mathf.Abs(x - cx) < 4) continue;
                    Most(p, bench, x, mz, 0.75f); Most(p, bench, x + 1, mz, 0.6f);
                    float roll = Rand.Value;
                    if (roll < 0.15f) { Put(p, churn, x + 4, mz + 1); Put(p, churn, x + 5, mz + 1); Most(p, churn, x + 4, mz + 2, 0.6f); }
                    else if (roll < 0.3f) Put(p, trolley, x + 5, pz + 1);
                    else if (roll < 0.38f) { Put(p, sacks, x + 4, mz + 2); Most(p, sacks, x + 5, mz + 2, 0.7f); }
                }
                // a trolley or two left out where the shed ends, going off into the dark
                for (int k = 0; k < 2; k++) { int x = Chance(0.5f) ? Rand.Range(sx0 - 40, sx0 - 6) : Rand.Range(sx1 + 6, sx1 + 40); Most(p, trolley, x, pz + 1 + Rand.Range(0, 6), 0.6f); }
            }
            // the concourse
            int conN = tracks[0] - 11;
            int chalf = Mathf.Min(p.W / 2 - 14, 72);
            CellRect con = Span(cx - chalf, Mathf.Max(10, p.mid.z - 30), cx + chalf, conN);
            Walls(p, con, p.main);
            foreach (IntVec3 c in con.ContractedBy(1)) if (!p.Middle(c)) p.Floor(c, ((c.x + c.z) % 2 == 0) ? p.main : p.hi);   // the concourse's chequered floor
            // the ticket barriers onto platform one: three ways through the north wall, turnstiles across them
            ThingDef stile = F("Turnstile");
            int rw = Mathf.Min(30, chalf / 2 - 4), bo = Mathf.Min(32, chalf - rw - 7);
            foreach (int bx in new[] { cx - bo, cx, cx + bo })
            {
                int w = bx == cx ? 7 : Mathf.Min(5, bo - 9);
                for (int k = -w; k <= w; k++)
                {
                    IntVec3 c = new IntVec3(bx + k, 0, conN);
                    p.Clear(c); p.Floor(c, p.hi);
                    if (k % 2 == 0 && Mathf.Abs(k) < w) Put(p, stile, c.x, c.z);
                }
            }
            // the doors out at the front, and the cab rank
            Gap(p, new IntVec3(cx, 0, con.minZ), true, 7); Gap(p, new IntVec3(cx - 22, 0, con.minZ), true, 3); Gap(p, new IntVec3(cx + 22, 0, con.minZ), true, 3);
            for (int x = cx - 30; x <= cx + 30; x++) for (int z = con.minZ - 12; z < con.minZ; z++) A_Floor(p, new IntVec3(x, 0, z), p.hi);
            for (int x = cx - 28; x <= cx + 28; x += 8) Post(p, new IntVec3(x, 0, con.minZ - 12));
            Most(p, trolley, cx - 12, con.minZ - 5, 0.7f); Most(p, trolley, cx + 15, con.minZ - 8, 0.7f);
            // the station approach going off south, lamps down both sides, and the cabmen's shelter
            for (int z = 3; z < con.minZ - 12; z++) for (int k = -4; k <= 4; k++) A_Floor(p, new IntVec3(cx + k, 0, z), Mathf.Abs(k) == 4 ? p.lo : p.hi);
            for (int z = con.minZ - 22; z > 6; z -= 12) { Put(p, F("IronLamppost"), cx - 6, z); Put(p, F("IronLamppost"), cx + 6, z); }   // (round 49) lamps that light at dusk
            for (int x = cx + 9; x + 3 <= cx + 29; x += 5) if (Chance(0.8f)) PutBig(p, F("Taxicab"), new IntVec3(x, 0, con.minZ - 6));    // the cabs on the rank, waiting for the last train
            CellRect cab = new CellRect(cx + 14, con.minZ - 24, 9, 6);
            Walls(p, cab, p.main); Gap(p, new IntVec3(cab.minX, 0, cab.CenterCell.z), false, 1);
            for (int x = cab.minX + 2; x < cab.maxX; x++) Put(p, bench, x, cab.maxZ - 1);
            // the turntable and the roundhouse in the yard to the south-west, the engines gone
            Vector3 tt = new Vector3(cx - 62.5f, 0f, p.mid.z - 57.5f);
            if (tt.x > 46f && tt.z > 46f)
            {
                for (float a = 205f; a <= 315f; a += 15f)
                    for (float r = 9f; r <= 38f; r += 0.5f)
                        for (int s = -2; s <= 2; s++)
                        {
                            Vector3 side = Vector3Utility.FromAngleFlat(a + 90f) * s;
                            IntVec3 c = (tt + Vector3Utility.FromAngleFlat(a) * r + side).ToIntVec3();
                            A_Floor(p, c, Mathf.Abs(s) == 1 ? p.hi : p.lo);
                        }
                p.Disc(tt, 8.5f, delegate(IntVec3 c) { A_Floor(p, c, p.lo); });
                p.Ring(tt, 8.5f, 0, 0f, delegate(IntVec3 c) { A_Floor(p, c, p.hi); });
                float ta = Rand.Range(205f, 315f);
                p.Line(tt - Vector3Utility.FromAngleFlat(ta) * 8f, tt + Vector3Utility.FromAngleFlat(ta) * 8f, 3f, delegate(IntVec3 c) { A_Floor(p, c, p.hi); });   // the bridge, left turned to one road
                for (float a = 198f; a <= 322f; a += 0.8f)
                {
                    bool road = false;
                    for (float g = 205f; g <= 315f; g += 15f) if (Mathf.Abs(a - g) < 2.6f) road = true;
                    if (!road) p.Wall(A_At(tt, a, 25f));
                    p.Wall(A_At(tt, a, 39f));
                }
                for (float r = 25f; r <= 39f; r += 0.5f) { p.Wall(A_At(tt, 198f, r)); p.Wall(A_At(tt, 322f, r)); }
                for (float a = 212.5f; a < 315f; a += 15f) for (float r = 27f; r <= 37f; r += 0.5f) if (r < 33f || r > 34f) p.Wall(A_At(tt, a, r));   // the walls between the engine bays, a door through each
                for (float a = 205f; a <= 315f; a += 30f) Post(p, A_At(tt, a, 18f) + IntVec3.North);
            }
            // the clock on its pillar, a ring of the high floor round its foot
            IntVec3 ck = new IntVec3(cx, 0, Mathf.Max(p.mid.z + 10, Mathf.Min(conN - 4, p.mid.z + 12)));
            p.Disc(p.V(ck), 2.2f, delegate(IntVec3 c) { A_Floor(p, c, p.hi); });
            Put(p, F("StationClock"), ck.x, ck.z);
            // the indicator boards over the barriers
            foreach (int bx in new[] { cx - 24, cx - 14, cx + 14, cx + 24 }) if (bx > con.minX + rw + 1 && bx < con.maxX - rw - 1) Put(p, board, bx, conN - 2);
            // benches across the concourse, back to back
            int wx0 = con.minX + rw + 2, wx1 = con.maxX - rw - 2;
            for (int z = con.minZ + 6; z <= con.minZ + 12; z += 6)
                for (int x = wx0 + 2; x <= wx1 - 2; x++)
                {
                    if (Mathf.Abs(x - cx) < 6 || Mathf.Abs(Mathf.Abs(x - cx) - 22) < 3 || (x - wx0) % 8 >= 5) continue;
                    Most(p, bench, x, z, 0.85f); Most(p, bench, x, z + 1, 0.85f);
                }
            for (int x = wx0 + 4; x <= wx1 - 4; x += 16) for (int z = con.minZ + 18; z < conN - 4; z += 14) if (!new IntVec3(x, 0, z).InHorDistOf(p.mid, 12f)) Post(p, new IntVec3(x, 0, z));
            // the west end: the booking hall and the left luggage office
            int split = Mathf.Min(con.minZ + 24, conN - 10);
            CellRect booking = Span(con.minX, con.minZ, con.minX + rw, split), luggage = Span(con.minX, split, con.minX + rw, conN);
            Walls(p, booking, p.main); Walls(p, luggage, p.lo);
            Gap(p, new IntVec3(booking.maxX, 0, booking.CenterCell.z), false, 5);
            Gap(p, new IntVec3(luggage.maxX, 0, luggage.CenterCell.z), false, 3);
            ThingDef counter = F("Counter");
            for (int z = booking.minZ + 2; z <= booking.maxZ - 2; z++) if (z != booking.minZ + 4) Put(p, counter, booking.minX + Mathf.Min(12, rw / 2), z);       // the ticket windows, a flap at the end
            for (int z = booking.minZ + 3; z <= booking.maxZ - 3; z += 4) Most(p, F("LedgerDesk"), booking.minX + 5, z, 0.9f);
            for (int z = booking.minZ + 3; z <= booking.maxZ - 3; z += 3) Most(p, bench, booking.maxX - 2, z, 0.7f);
            for (int x = luggage.minX + 2; x <= luggage.maxX - 6; x++) if (x != luggage.minX + 6) Put(p, counter, x, luggage.minZ + 4);
            for (int x = luggage.minX + 2; x <= luggage.maxX - 6; x += 2) for (int z = luggage.minZ + 7; z <= luggage.maxZ - 2; z += 3) Most(p, trolley, x, z, 0.7f);
            // the east end: the waiting room and the tea room, its shutters down along the concourse
            CellRect waiting = Span(con.maxX - rw, con.minZ, con.maxX, split), tea = Span(con.maxX - rw, split, con.maxX, conN);
            Walls(p, waiting, p.main); Walls(p, tea, p.hi);
            Gap(p, new IntVec3(waiting.minX, 0, waiting.CenterCell.z), false, 3);
            Gap(p, new IntVec3(tea.CenterCell.x + 6, 0, tea.maxZ), true, 3);                                   // the staff door, out onto platform one
            ThingDef shutter = F("TeaShutter");
            for (int z = tea.minZ + 1; z <= tea.maxZ - 1; z++)
                if ((z - tea.minZ) % 5 != 0) { IntVec3 c = new IntVec3(tea.minX, 0, z); p.Clear(c); Put(p, shutter, c.x, c.z); }
            for (int x = tea.minX + 4; x <= tea.maxX - 3; x += 4) for (int z = tea.minZ + 3; z <= tea.maxZ - 3; z += 4) Most(p, F("TeaTable"), x, z, 0.85f);
            Put(p, F("PottedPalm"), tea.maxX - 1, tea.minZ + 1); Put(p, F("PottedPalm"), tea.maxX - 1, tea.maxZ - 1);
            for (int z = waiting.minZ + 3; z <= waiting.maxZ - 3; z += 4)
                for (int x = waiting.minX + 4; x <= waiting.maxX - 3; x++) if ((x - waiting.minX) % 7 < 5) Most(p, bench, x, z, 0.85f);
            // the goods yard north of the tracks: sidings to their buffers, the parcels shed
            int gz = tracks[tracks.Count - 1] + 14;
            if (gz + 22 < p.H - 8)
            {
                foreach (int sz in new[] { gz + 2, gz + 9 })
                {
                    int x0 = cx - half + Rand.Range(0, 20), x1 = cx - 10 - Rand.Range(0, 20);
                    for (int x = x0; x <= x1; x++) for (int k = -2; k <= 2; k++) { IntVec3 c = new IntVec3(x, 0, sz + k); p.Clear(c); p.Floor(c, Mathf.Abs(k) == 1 ? p.hi : p.lo); }
                    for (int k = -1; k <= 1; k++) p.Wall(new IntVec3(x1 + 1, 0, sz + k));                       // the buffer stop
                }
                CellRect shed = Span(cx + 8, gz, cx + Mathf.Min(half, 60), Mathf.Min(p.H - 10, gz + 20));
                Walls(p, shed, p.lo);
                Gap(p, new IntVec3(shed.minX + 10, 0, shed.minZ), true, 5); Gap(p, new IntVec3(shed.maxX - 10, 0, shed.minZ), true, 5);
                for (int x = shed.minX + 3; x <= shed.maxX - 3; x += 3) for (int z = shed.minZ + 4; z <= shed.maxZ - 2; z += 4) { float r = Rand.Value; if (r < 0.45f) Put(p, sacks, x, z); else if (r < 0.65f) Put(p, trolley, x, z); }
                Put(p, counter, shed.maxX - 2, shed.minZ + 3); Put(p, counter, shed.maxX - 3, shed.minZ + 3);
            }
            // (round 86) the station stands in its town: the tracks, the concourse, its forecourt and cab rank and the
            // roundhouse kept; the approach road runs on south through the streets of terraces to the edge
            List<CellRect> stKeep = new List<CellRect> { Span(1, plats[0] - 1, p.W - 2, p.H - 2), con, Span(cx - 30, con.minZ - 24, cx + 30, con.minZ - 1) };
            if (tt.x > 46f && tt.z > 46f) stKeep.Add(Span(Mathf.RoundToInt(tt.x) - 40, Mathf.RoundToInt(tt.z) - 38, Mathf.RoundToInt(tt.x) + 10, Mathf.RoundToInt(tt.z) + 32));
            tWarehouses = true;                                                                    // (round 139) the station: the goods warehouses
            T_Around(p, stKeep, new List<CellRect> { Span(cx - 6, 3, cx + 6, con.minZ - 25) });
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            // (round 472) the concourse floor, the ground past the ends of the train shed and north of the last platform, and
            // the approach road were bare: on the concourse the tickets dropped on the way to the barriers; out at the ends
            // of the shed and along the goods yard the coal shaken off the tenders; down the approach between the lamps the
            // plane trees' leaves blown in off the streets. After the rim, never by the hole or beside anything standing
            ThingDef tickD = F("DroppedTickets"), coalD = F("CoalSpill"), leafD = F("PlaneLeaves");
            CellRect[] rooms = { booking.ExpandedBy(1), luggage.ExpandedBy(1), waiting.ExpandedBy(1), tea.ExpandedBy(1) };
            int lastTrack = tracks[tracks.Count - 1];
            for (int sx = 8; tickD != null && coalD != null && leafD != null && sx < p.map.Size.x - 7; sx += 6)
                for (int sz = 8; sz < p.map.Size.z - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    bool inRoom = false;
                    for (int k = 0; k < rooms.Length; k++) if (rooms[k].Contains(c)) { inRoom = true; break; }
                    ThingDef what;
                    if (con.ContractedBy(2).Contains(c) && !inRoom) { what = tickD; if (!Chance(0.5f)) continue; }
                    else if (c.z >= plats[0] - 1 && (c.x < sx0 - 6 || c.x > sx1 + 6 || c.z > lastTrack + 10)) { what = coalD; if (!Chance(0.35f)) continue; }
                    else if (Mathf.Abs(c.x - cx) <= 9 && c.z < con.minZ - 12) { what = leafD; if (!Chance(0.55f)) continue; }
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
            // (round 530) still bare: the platform ends from the last bench under the roof out to where the coal starts,
            // and the rough ground round the town. A water crane stands at each end of every platform, for the engines
            // that took water there; under and near the roof the green glass panes that have fallen out of it lie broken
            // on the platforms and the tracks; out on the rough ground and round the yard the gangers' stacks of old
            // sleepers. The sleepers go wherever nothing is within six cells, the panes wherever nothing is within four
            ThingDef craneD = F("WaterCrane"), glassD = F("RoofGlass"), sleepD = F("SleeperStack");
            if (craneD != null)
                foreach (int pz in plats)
                    foreach (IntVec3 c in new[] { new IntVec3(sx1 - 4, 0, pz + 6), new IntVec3(sx0 + 4, 0, pz + 1) })
                    {
                        if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                        if (c.InHorDistOf(p.mid, p.keep + 4f) || H_Near(p, c, 1) > 0) continue;
                        if (!G_Room(p, craneD, c, 0) || !G_Joined(p, c, 60)) continue;
                        Put(p, craneD, c.x, c.z);
                    }
            for (int sx = 6; glassD != null && sleepD != null && sx < p.map.Size.x - 6; sx += 4)
                for (int sz = 6; sz < p.map.Size.z - 6; sz += 4)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-1, 1), 0, sz + Rand.RangeInclusive(-1, 1));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f) || !Chance(0.7f)) continue;
                    bool inRoom = false;
                    for (int k = 0; k < rooms.Length; k++) if (rooms[k].Contains(c)) { inRoom = true; break; }
                    if (inRoom || con.Contains(c)) continue;
                    bool shed = c.z >= plats[0] - 1 && c.z <= lastTrack + 12 && c.x >= sx0 - 10 && c.x <= sx1 + 10;
                    if (H_Near(p, c, shed ? 4 : 6) > 0) continue;                                   // the platforms are busy: the glass goes in the gaps between
                    ThingDef what = shed ? glassD : sleepD;
                    if (!G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // THE DROWNED LIGHTHOUSE. "A lighthouse, drowned whole and standing on its rock ... and it is upside down: its door
        // is at the top, and inside, the spiral stairs go down, not up, round and round into the dark, and at the bottom of
        // every one of them the great lamp is still lit, and still turning, slowly, behind its glass."
        //  - the sea all round, and the rock the lighthouse stands on: an island with a rocky shore and stacks off it;
        //  - the tower round the hole, its door at the top (the north): inside, three rings of stair going round and down,
        //    each a whole turn before the way down to the next, a landing with its spiral stair (PitLighthouse's) at every
        //    quarter, the floor banded as the tower is; at the bottom the great lamp (the hole) behind its lantern panes;
        //  - on the rock: the keeper's cottage (his desk with the log, the scullery, the oil store) in its walled yard, the
        //    fog horn on the seaward side, a flagstaff, and a jetty out into the sea with a path up from it round to the door.
        // (round 103) the rocky shore sometimes closes round a little bay of sea floor nobody can walk to: a piece of open
        // ground, not joined to the hole, no bigger than max cells and with nothing standing in it, is filled with the rock
        static void A_ShorePockets(PitPlan p, int max)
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
            List<IntVec3> piece = new List<IntVec3>();
            foreach (IntVec3 s in map.AllCells)
            {
                if (seen[s.z * w + s.x] || !s.Standable(map) || !p.In(s)) continue;
                piece.Clear();
                bool empty = true;
                seen[s.z * w + s.x] = true; q.Enqueue(s);
                while (q.Count > 0)
                {
                    IntVec3 c = q.Dequeue();
                    piece.Add(c);
                    if (c.GetEdifice(map) != null) empty = false;
                    for (int i = 0; i < 4; i++)
                    {
                        IntVec3 n = c + GenAdj.CardinalDirections[i];
                        if (!n.InBounds(map) || seen[n.z * w + n.x] || !n.Standable(map)) continue;
                        seen[n.z * w + n.x] = true; q.Enqueue(n);
                    }
                }
                if (empty && piece.Count <= max) foreach (IntVec3 c in piece) p.Rock(c);
            }
        }

        static void LighthouseLayout(PitPlan p)
        {
            p.ownExtras = true;
            foreach (IntVec3 c in p.map.AllCells) p.Floor(c, p.lo);
            Perlin coast = new Perlin(0.035, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium), crag = new Perlin(0.09, 2.0, 0.5, 2, Rand.Int, QualityMode.Medium);
            float isle = Mathf.Min(p.Reach - 12f, 64f);
            List<Vector3> stacks = new List<Vector3>();
            foreach (IntVec3 c in p.map.AllCells)
            {
                float d = (p.V(c) - p.MidV).magnitude, edge = isle + (float)coast.GetValue(c.x, 0, c.z) * 14f;
                float g = (float)crag.GetValue(c.x, 0, c.z);
                if (d < edge) p.Floor(c, g > 0.3f ? p.hi : p.main);
                if (d < edge && d > edge - 6f && g > 0.05f) p.Rock(c);                              // the rocky shore
                else if (d >= edge && d < edge + 30f && Chance(0.0025f)) { stacks.Add(p.V(c)); p.Disc(p.V(c), Rand.Range(1f, 2.6f), delegate(IntVec3 o) { p.Rock(o); }); }   // stacks out in the sea
            }
            // the tower
            float R = 22f;
            p.Disc(p.MidV, R + 5f, delegate(IntVec3 c) { p.Clear(c); p.Floor(c, p.hi); });                    // the apron round its foot
            p.Disc(p.MidV, R + 1.5f, delegate(IntVec3 c) { p.Floor(c, p.main); });
            float[] rings = { 21.5f, 17.5f, 13.5f };
            for (int i = 0; i < rings.Length; i++)
            {
                float rin = i + 1 < rings.Length ? rings[i + 1] : 9.6f;
                TerrainDef band = i % 2 == 0 ? p.hi : p.main;                                              // red and white
                p.Disc(p.MidV, rings[i] - 0.6f, delegate(IntVec3 c) { if ((p.V(c) - p.MidV).magnitude > rin + 0.4f) A_Floor(p, c, band); });
            }
            p.Disc(p.MidV, 23.2f, delegate(IntVec3 c)                                                   // the tower's thick wall, the door at the top
            {
                float d = (p.V(c) - p.MidV).magnitude;
                if (d < 21.1f) return;
                Vector3 v = p.V(c) - p.MidV;
                float a = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;
                if (Mathf.Abs(Mathf.DeltaAngle(a, 0f)) < 5.5f) { p.Clear(c); p.doors.Add(c); p.Floor(c, p.hi); }
                else p.Wall(c);
            });
            A_Ring(p, p.MidV, 17.5f, new[] { 14f }, 3f);
            A_Ring(p, p.MidV, 13.5f, new[] { 28f }, 3f);
            // in each ring a wall across just past the way in, so the stair goes all the way round before it goes down
            float[] baffle = { 7f, 21f, 35f };
            float[] outer = { 21.5f, 17.5f, 13.5f }, inner = { 17.5f, 13.5f, 9.6f };
            for (int i = 0; i < 3; i++)
                for (float r = inner[i]; r <= outer[i]; r += 0.4f) { IntVec3 c = A_At(p.MidV, baffle[i], r); if (!p.Middle(c)) p.Wall(c); }
            // the lantern round the lamp, a way in through it at the bottom of the last turn
            ThingDef pane = F("LanternPane");
            for (float a = 0f; a < 360f; a += 1.5f)
            {
                if (Mathf.Abs(Mathf.DeltaAngle(a, 44f)) < 9f) continue;
                IntVec3 c = A_At(p.MidV, a, 9.1f); Put(p, pane, c.x, c.z);
            }
            // a landing with its stair at every quarter of every turn
            ThingDef stair = F(PitLighthouse.StairDef);
            float[] mids = { 20.2f, 16.2f, 12.2f };
            for (int i = 0; i < 3; i++)
                for (int q = 1; q <= (i == 2 ? 2 : 3); q++)
                {
                    IntVec3 c = A_At(p.MidV, baffle[i] - q * 90f, mids[i]); Put(p, stair, c.x, c.z);
                }
            // the path up from the jetty, round to the door at the top
            Vector3 door = A_At(p.MidV, 0f, 23f).ToVector3Shifted();
            Vector3 jetty = p.MidV + new Vector3(8f, 0f, -isle + 2f);
            Vector3[] way = { jetty, p.MidV + new Vector3(20f, 0f, -30f), p.MidV + new Vector3(32f, 0f, 0f), p.MidV + new Vector3(22f, 0f, 26f), door + new Vector3(0f, 0f, 3f), door };
            for (int i = 0; i + 1 < way.Length; i++) p.Line(way[i], way[i + 1], 3f, delegate(IntVec3 c) { if ((p.V(c) - p.MidV).magnitude > R + 1f) { p.Clear(c); A_Floor(p, c, p.hi); } });
            // the jetty, out into the sea, bollards down its sides
            for (int z = (int)jetty.z - 18; z <= (int)jetty.z + 6; z++)
                for (int x = (int)jetty.x - 2; x <= (int)jetty.x + 2; x++) { IntVec3 c = new IntVec3(x, 0, z); if (!p.In(c)) continue; p.Clear(c); p.Floor(c, Mathf.Abs(x - (int)jetty.x) == 2 ? p.hi : p.main); }
            for (int z = (int)jetty.z - 16; z <= (int)jetty.z + 2; z += 6) { Post(p, new IntVec3((int)jetty.x - 3, 0, z)); Post(p, new IntVec3((int)jetty.x + 3, 0, z)); }
            // the keeper's cottage in its yard, north-west of the tower
            CellRect yard = new CellRect(p.mid.x - 54, p.mid.z + 10, 30, 24);
            foreach (IntVec3 c in yard) if (p.In(c)) { p.Clear(c); A_Floor(p, c, p.main); }
            foreach (IntVec3 c in yard.EdgeCells) if (!Chance(0.15f)) p.Wall(c);
            Gap(p, new IntVec3(yard.maxX, 0, yard.CenterCell.z), false, 3);
            for (int x = yard.maxX + 1; x <= p.mid.x - 22; x++) for (int k = -1; k <= 1; k++) { IntVec3 c = new IntVec3(x, 0, yard.CenterCell.z + k); if ((p.V(c) - p.MidV).magnitude > R + 1f) { p.Clear(c); A_Floor(p, c, p.hi); } }
            CellRect cot = new CellRect(yard.minX + 3, yard.minZ + 9, 22, 12);
            Walls(p, cot, p.hi);
            int wall1 = cot.minX + 12, wall2 = cot.minX + 17;
            VWall(p, wall1, cot.minZ, cot.maxZ); VWall(p, wall2, cot.minZ, cot.maxZ);
            Gap(p, new IntVec3(cot.minX + 6, 0, cot.minZ), true, 1); Gap(p, new IntVec3(wall1, 0, cot.CenterCell.z), false, 1); Gap(p, new IntVec3(wall2, 0, cot.CenterCell.z), false, 1);
            Put(p, F("KeepersDesk"), cot.minX + 3, cot.maxZ - 1); Put(p, F("KeepersDesk"), cot.minX + 4, cot.maxZ - 1);
            Put(p, F("Sink"), wall1 + 2, cot.maxZ - 1); Put(p, F("Sink"), wall1 + 3, cot.maxZ - 1);
            for (int z = cot.minZ + 1; z <= cot.maxZ - 1; z++) { Most(p, F("OilCans"), cot.maxX - 1, z, 0.85f); }
            Post(p, new IntVec3(yard.minX + 4, 0, yard.minZ + 4));                                           // the flagstaff
            // (round 33 of the perfect cesspit) the cottage lived in, not just a desk and a sink: the keepers' bunks, the
            // range and the table with its chairs, the barometer by the door; in the yard the vegetable beds, the washing
            // line, the telescope on the wall looking out to sea; a boat at the jetty and another drawn up on the shore
            PutBig(p, F("IronBedstead"), new IntVec3(cot.minX + 2, 0, cot.minZ + 2)); PutBig(p, F("IronBedstead"), new IntVec3(cot.minX + 5, 0, cot.minZ + 2));   // the keepers' beds (round 56)
            Put(p, F("KitchenRange"), cot.minX + 9, cot.maxZ - 1);
            Put(p, F("KitchenTable"), cot.minX + 7, cot.CenterCell.z); Put(p, F("BentwoodChair"), cot.minX + 6, cot.CenterCell.z); Put(p, F("BentwoodChair"), cot.minX + 8, cot.CenterCell.z);
            Put(p, F("Barometer"), cot.minX + 1, cot.CenterCell.z);
            for (int x = yard.minX + 8; x <= yard.maxX - 4; x++)
                for (int z = yard.minZ + 2; z <= cot.minZ - 2; z++) { IntVec3 c = new IntVec3(x, 0, z); if (p.In(c) && !p.Solid(c)) p.Floor(c, (z - yard.minZ) % 3 == 0 ? p.hi : p.lo); }
            Put(p, F("WashingLine"), yard.minX + 3, cot.minZ - 2);
            Put(p, F("Telescope"), yard.maxX - 2, yard.maxZ - 1);
            PutBig(p, F("RowingBoat"), new IntVec3((int)jetty.x + 6, 0, (int)jetty.z - 10));
            PutBig(p, F("LaidUpBoat"), new IntVec3((int)jetty.x - 10, 0, (int)jetty.z + 8));
            // the fog horn on the seaward side, in its little house
            CellRect fog = new CellRect(p.mid.x + 34, p.mid.z + 30, 9, 7);
            foreach (IntVec3 c in fog.ExpandedBy(2)) if (p.In(c)) { p.Clear(c); p.Floor(c, p.main); }
            Walls(p, fog, p.hi);
            Gap(p, new IntVec3(fog.minX, 0, fog.CenterCell.z), false, 1);
            Put(p, F("Foghorn"), fog.maxX + 1, fog.CenterCell.z); Put(p, F("Foghorn"), fog.maxX + 1, fog.CenterCell.z + 2);
            Put(p, F("OilCans"), fog.minX + 2, fog.maxZ - 1);
            // (round 103) the oil store, south-east of the tower, kept apart from the house as oil stores were: the paraffin
            // for the lamp in cans along its walls, a way down the middle
            CellRect oil = new CellRect(p.mid.x + 30, p.mid.z - 38, 10, 7);
            foreach (IntVec3 c in oil.ExpandedBy(2)) if (p.In(c)) { p.Clear(c); p.Floor(c, p.main); }
            Walls(p, oil, p.hi);
            Gap(p, new IntVec3(oil.minX, 0, oil.CenterCell.z), false, 1);
            for (int x = oil.minX + 2; x <= oil.maxX - 1; x++) { Most(p, F("OilCans"), x, oil.maxZ - 1, 0.9f); Most(p, F("OilCans"), x, oil.minZ + 1, 0.9f); }
            // (round 265) the keepers' gleanings: what the sea brings up on the island they carry above the tide line and
            // stack against the rocks of the shore to dry - driftwood in ricks, a stove-in barrel with its rope, a nameboard
            ThingDef glean = F("ShoreGleanings");
            List<IntVec3> gl = new List<IntVec3>();
            int want = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < want * 40 && glean != null && gl.Count < want; t++)
            {
                IntVec3 c = A_At(p.MidV, Rand.Range(0f, 360f), Rand.Range(R + 10f, isle + 14f));
                if (!p.In(c) || p.Solid(c) || c.GetTerrain(p.map) == p.lo) continue;
                if (yard.ExpandedBy(3).Contains(c) || fog.ExpandedBy(4).Contains(c) || oil.ExpandedBy(4).Contains(c)) continue;
                bool rock = false;
                for (int dx = -2; dx <= 2 && !rock; dx++)
                    for (int dz = -2; dz <= 2 && !rock; dz++) { IntVec3 q = c + new IntVec3(dx, 0, dz); if (p.In(q) && p.Solid(q)) rock = true; }
                if (!rock) continue;
                bool ok = true;
                foreach (IntVec3 o in gl) if ((p.V(o) - p.V(c)).magnitude < 7f) { ok = false; break; }
                if (!ok || !G_Room(p, glean, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, glean, c.x, c.z);
                gl.Add(c);
            }
            // (round 265) the marks the keepers kept as well as the light: a buoyed channel from the jetty's end out to open
            // water, a pair every ten strides swinging with the way, and a danger mark moored on the seaward side of the stacks
            ThingDef buoy = F("ChannelBuoy");
            List<Vector3> buoys = new List<Vector3>();
            if (buoy != null)
            {
                float sway = Rand.Range(0f, 100f);
                for (float z = jetty.z - 24f; z > 5f; z -= Rand.Range(9f, 12f))
                {
                    float cx = jetty.x + Mathf.Sin((z + sway) * 0.06f) * 5f;
                    for (int sd = -1; sd <= 1; sd += 2)
                    {
                        IntVec3 c = new IntVec3(Mathf.RoundToInt(cx + sd * 5f), 0, Mathf.RoundToInt(z));
                        if (!p.In(c) || p.Solid(c) || c.GetTerrain(p.map) != p.lo || !G_Room(p, buoy, c, 1) || !G_Joined(p, c, 60)) continue;
                        Put(p, buoy, c.x, c.z);
                        buoys.Add(p.V(c));
                    }
                }
                foreach (Vector3 st in stacks)
                {
                    if (!Chance(0.6f)) continue;
                    Vector3 o = st - p.MidV; o.y = 0f;
                    IntVec3 c = (st + o.normalized * Rand.Range(4.5f, 6f) + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * 1f).ToIntVec3();
                    bool ok = p.In(c) && !p.Solid(c) && c.GetTerrain(p.map) == p.lo;
                    foreach (Vector3 q in buoys) if ((q - p.V(c)).magnitude < 8f) ok = false;
                    if (!ok || !G_Room(p, buoy, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, buoy, c.x, c.z);
                    buoys.Add(p.V(c));
                }
            }
            // (round 345) what the light did not save: on the seaward side of some of the stacks, the ribs of a boat that
            // struck there, now and then her figurehead lying by them; and the keepers' lobster pots, laid in strings on the
            // sea floor off the island's shore, a few strides apart, each string running out to sea
            ThingDef ribs = F("HullRibs"), head = F("Figurehead"), pots = F("LobsterPots");
            if (ribs != null)
                foreach (Vector3 st in stacks)
                {
                    if (!Chance(0.5f)) continue;
                    Vector3 o = st - p.MidV; o.y = 0f;
                    float a0 = Rand.Range(-50f, 50f);
                    for (int k = 0; k < 2; k++)
                    {
                        IntVec3 c = (st + Vector3Utility.FromAngleFlat(Mathf.Atan2(o.x, o.z) * Mathf.Rad2Deg + a0 + k * 24f) * Rand.Range(4f, 6f)).ToIntVec3();
                        if (!p.In(c) || p.Solid(c) || c.GetTerrain(p.map) != p.lo || !G_Room(p, ribs, c, 1) || !G_Joined(p, c, 60)) continue;
                        Put(p, k == 1 && head != null && Chance(0.4f) ? head : ribs, c.x, c.z);
                    }
                }
            if (pots != null)
            {
                int strings = Mathf.RoundToInt(p.Reach / 10f), made = 0;
                for (int t = 0; t < strings * 30 && made < strings; t++)
                {
                    float a = Rand.Range(0f, 360f);
                    if (Mathf.Abs(Mathf.DeltaAngle(a, Mathf.Atan2(jetty.x - p.MidV.x, jetty.z - p.MidV.z) * Mathf.Rad2Deg)) < 25f) continue;   // keep off the buoyed channel
                    Vector3 dir = Vector3Utility.FromAngleFlat(a);
                    Vector3 start = p.MidV + dir * (isle + 6f);
                    while ((start - p.MidV).magnitude < isle + 30f && p.In(start.ToIntVec3()) && (p.Solid(start.ToIntVec3()) || start.ToIntVec3().GetTerrain(p.map) != p.lo)) start += dir;
                    int laid = 0;
                    Vector3 at = start;
                    for (int k = 0; k < 6; k++, at += Vector3Utility.FromAngleFlat(a + Rand.Range(-15f, 15f)) * 4.5f)
                    {
                        IntVec3 c = at.ToIntVec3();
                        if (!p.In(c) || p.Solid(c) || c.GetTerrain(p.map) != p.lo || !G_Room(p, pots, c, 1) || !G_Joined(p, c, 60)) break;
                        bool clash = false;
                        foreach (Vector3 q in buoys) if ((q - p.V(c)).magnitude < 5f) clash = true;
                        if (clash) break;
                        Put(p, pots, c.x, c.z);
                        laid++;
                    }
                    if (laid >= 2) made++;
                }
            }
            // and further out, where nobody could see the light any more, the older wrecks, one here and one there
            if (ribs != null)
                for (int t = 0, n = 0; t < 400 && n < Mathf.RoundToInt(p.Reach / 14f); t++)
                {
                    IntVec3 c = A_At(p.MidV, Rand.Range(0f, 360f), Rand.Range(isle + 24f, p.Reach * 1.3f));
                    if (!p.In(c) || p.Solid(c) || c.GetTerrain(p.map) != p.lo || !G_Room(p, ribs, c, 2) || !G_Joined(p, c, 60)) continue;
                    bool clash = false;
                    foreach (Vector3 q in buoys) if ((q - p.V(c)).magnitude < 8f) clash = true;
                    if (clash) continue;
                    Put(p, ribs, c.x, c.z);
                    IntVec3 c2 = c + new IntVec3(Rand.RangeInclusive(-3, 3), 0, Rand.RangeInclusive(2, 3) * (Chance(0.5f) ? 1 : -1));
                    if (head != null && Chance(0.3f) && p.In(c2) && !p.Solid(c2) && c2.GetTerrain(p.map) == p.lo && G_Room(p, head, c2, 1)) Put(p, head, c2.x, c2.z);
                    else if (pots != null && Chance(0.3f) && p.In(c2) && !p.Solid(c2) && c2.GetTerrain(p.map) == p.lo && G_Room(p, pots, c2, 1)) Put(p, pots, c2.x, c2.z);     // a pot set by the wreck, where the lobsters live
                    n++;
                }
            ClearDoors(p);
            Unshut(p);
            A_ShorePockets(p, 160);
            p.Rim(4f);
            // (round 390) the island's own turf round the tower: thrift cushions, gulls' nests, lichened boulders; and out on
            // the sea floor off the shore the oarweed, thick near the island and thinning further out, off the buoyed channel
            ThingDef turf = F("IslandThrift"), weed = F("Oarweed");
            for (int gx = 5; gx < p.map.Size.x - 5; gx += 7)
                for (int gz = 5; gz < p.map.Size.z - 5; gz += 7)
                {
                    IntVec3 c = new IntVec3(gx + Rand.RangeInclusive(-2, 2), 0, gz + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || p.Solid(c) || c.GetEdifice(p.map) != null || p.Middle(c)) continue;
                    float dm = (p.V(c) - p.MidV).magnitude;
                    if (c.GetTerrain(p.map) == p.lo)
                    {
                        if (weed == null || !Chance(dm < isle + 40f ? 0.5f : 0.25f)) continue;
                        bool near = false;
                        foreach (Vector3 q in buoys) if ((q - p.V(c)).magnitude < 5f) { near = true; break; }
                        if (near || Mathf.Abs(c.x - (int)jetty.x) < 10 && c.z < jetty.z + 4f) continue;          // off the buoyed channel and the jetty
                        if (!G_Room(p, weed, c, 1) || !G_Joined(p, c, 60)) continue;
                        Put(p, weed, c.x, c.z);
                    }
                    else
                    {
                        if (turf == null || dm < R + 7f || !Chance(0.55f)) continue;
                        if (yard.ExpandedBy(3).Contains(c) || fog.ExpandedBy(3).Contains(c) || oil.ExpandedBy(3).Contains(c)) continue;
                        if (!G_Room(p, turf, c, 1) || !G_Joined(p, c, 60)) continue;
                        Put(p, turf, c.x, c.z);
                    }
                }
            // (round 490) still 0.07 bare: wide stretches of the sea floor between the oarweed, and the island's ground near
            // the tower and out in its middle. The keepers whitewashed the tower every summer, and round its foot the ground
            // is spattered white, a dropped brush, a pail; further out on the island, the middens of the limpets they ate,
            // white cone shells in heaps; and on the sea floor the beds of razor shells, long and narrow, lying all one way
            // in the current. On a step-4 grid, beside nothing standing, off the buoyed channel and the jetty
            ThingDef washD = F("WhitewashSplashes"), middenD = F("LimpetMiddens"), razorD = F("RazorShells");
            for (int gx = 6; gx < p.map.Size.x - 6; gx += 4)
                for (int gz = 6; gz < p.map.Size.z - 6; gz += 4)
                {
                    IntVec3 c = new IntVec3(gx + Rand.RangeInclusive(-1, 1), 0, gz + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 6 || p.Solid(c) || c.GetEdifice(p.map) != null || p.Middle(c)) continue;
                    float dm = (p.V(c) - p.MidV).magnitude;
                    TerrainDef under = c.GetTerrain(p.map);
                    ThingDef what = null;
                    if (under == p.lo)
                    {
                        if (!Chance(0.12f)) continue;
                        bool near = false;
                        foreach (Vector3 q in buoys) if ((q - p.V(c)).magnitude < 5f) { near = true; break; }
                        if (near || Mathf.Abs(c.x - (int)jetty.x) < 10 && c.z < jetty.z + 4f) continue;
                        what = razorD;
                    }
                    else
                    {
                        if (dm < R + 6f || yard.ExpandedBy(2).Contains(c) || fog.ExpandedBy(2).Contains(c) || oil.ExpandedBy(2).Contains(c)) continue;
                        if (dm < R + 22f) { if (Chance(0.35f)) what = washD; }
                        else if (Chance(0.22f)) what = middenD;
                    }
                    if (what == null) continue;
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
        }

        // THE DROWNED DEPARTMENT STORE. "A great department store, sunk whole: six floors of it standing in the dark with the
        // sea in all its windows, counters of glass and mahogany, rails of coats, hatstands, a grand staircase nobody uses,
        // and the escalators, which still run, clattering softly, always and only down."
        //  - along the front the display windows, each with its mannequins and its hats, a little door at the back of each,
        //    and the three ways in between them;
        //  - the atrium round the hole under a ring of columns: the escalators (PitStore's) in pairs going down into it,
        //    and at its back the grand staircase going up to nothing;
        //  - the sales floor in four departments either side of the two great aisles: the perfumery and gloves (islands
        //    of glass counters), the millinery (hat stands, mirrors, mannequins), coats and gowns (long rails of coats),
        //    and toys (shelves of toys, the train table, a dolls' house);
        //  - across the back the lifts, their gates drawn across, the stockroom and the counting house.
        static void StoreLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, Mathf.Min(p.W - 36, 196), Mathf.Min(p.H - 36, 164));
            Walls(p, b, p.main);
            int cx = p.mid.x, cz = p.mid.z;
            ThingDef counter = F("GlassCounter"), rail = F("CoatRail"), hats = F("HatStand"), dummy = F("Mannequin"), esc = F(PitStore.EscalatorDef);
            // the display windows along the front
            int back = b.minZ + 6;
            HWall(p, b.minX, b.maxX, back);
            int wo = Mathf.Min(54, b.Width / 3); int[] ways = { cx, cx - wo, cx + wo };
            foreach (int ex in ways) { Gap(p, new IntVec3(ex, 0, b.minZ), true, 5); Gap(p, new IntVec3(ex, 0, back), true, 5); for (int z = b.minZ + 1; z < back; z++) { p.Wall(new IntVec3(ex - 3, 0, z)); p.Wall(new IntVec3(ex + 3, 0, z)); } }
            List<int> cuts = new List<int> { b.minX, b.maxX };
            foreach (int ex in ways) { cuts.Add(ex - 3); cuts.Add(ex + 3); }
            cuts.Sort();
            for (int i = 0; i + 1 < cuts.Count; i++)
            {
                bool vestibule = false;
                foreach (int ex in ways) if (cuts[i] == ex - 3 && cuts[i + 1] == ex + 3) vestibule = true;
                if (vestibule) continue;
                int L = cuts[i] + 1, Rr = cuts[i + 1] - 1, x0 = L;
                while (x0 <= Rr)
                {
                    int x1 = Mathf.Min(x0 + 7, Rr);
                    if (Rr - x1 < 5) x1 = Rr;
                    if (x1 < Rr) VWall(p, x1 + 1, b.minZ + 1, back - 1);
                    Gap(p, new IntVec3((x0 + x1) / 2, 0, back), true, 1);
                    for (int x = x0; x <= x1; x++) for (int z = b.minZ + 1; z < back; z++) p.Floor(new IntVec3(x, 0, z), p.hi);
                    int kind = Rand.Range(0, 3);
                    Put(p, dummy, x0 + 1, b.minZ + 2); Put(p, dummy, x1 - 1, b.minZ + 2);
                    if (kind == 0) { Put(p, hats, x0, b.minZ + 4); Put(p, hats, x1, b.minZ + 4); }
                    else if (kind == 1) { Put(p, rail, x0, b.minZ + 4); Put(p, rail, x1, b.minZ + 4); Put(p, dummy, (x0 + x1) / 2, b.minZ + 1); }
                    else { Put(p, F("PottedPalm"), x0, b.minZ + 4); Put(p, dummy, x1, b.minZ + 3); }
                    x0 = x1 + 2;
                }
            }
            // the back: the lifts, the stockroom and the counting house
            int backZ = b.maxZ - 16;
            HWall(p, b.minX, b.maxX, backZ);
            CellRect lifts = Span(cx - 14, backZ, cx + 14, b.maxZ), stock = Span(b.minX, backZ, cx - 14, b.maxZ), count = Span(cx + 14, backZ, b.maxX, b.maxZ);
            VWall(p, lifts.minX, backZ, b.maxZ); VWall(p, lifts.maxX, backZ, b.maxZ);
            Gap(p, new IntVec3(cx, 0, backZ), true, 9);
            Fill(p, lifts.ContractedBy(1), p.hi);
            for (int x = lifts.minX + 3; x <= lifts.maxX - 3; x += 4) Put(p, F("LiftGate"), x, b.maxZ - 1);
            Gap(p, new IntVec3(stock.minX + stock.Width / 2, 0, backZ), true, 3); Gap(p, new IntVec3(count.minX + count.Width / 2, 0, backZ), true, 3);
            for (int z = stock.minZ + 3; z <= stock.maxZ - 2; z += 3)
                for (int x = stock.minX + 3; x <= stock.maxX - 3; x++) { if ((x - stock.minX) % 12 < 9) { float r = Rand.Value; if (r < 0.6f) Put(p, rail, x, z); else if (r < 0.75f) Put(p, dummy, x, z); } }
            for (int z = count.minZ + 3; z <= count.maxZ - 2; z += 4)
                for (int x = count.minX + 4; x <= count.maxX - 4; x += 5) Most(p, F("LedgerDesk"), x, z, 0.85f);
            // the two great aisles through the floor, and the atrium round the hole
            for (int x = b.minX + 1; x < b.maxX; x++) for (int k = -2; k <= 2; k++) A_Floor(p, new IntVec3(x, 0, cz + k), p.hi);
            for (int z = back + 1; z < backZ; z++) for (int k = -2; k <= 2; k++) A_Floor(p, new IntVec3(cx + k, 0, z), p.hi);
            float atr = 20f;
            p.Disc(p.MidV, atr, delegate(IntVec3 c) { A_Floor(p, c, p.hi); });
            for (float a = 9f; a < 360f; a += 18f) if (!A_NearAngle(a, new[] { 0f, 90f, 180f, 270f }, 12f)) Post(p, A_At(p.MidV, a, atr));
            // the escalators, in pairs, all going down into it
            foreach (float a in new[] { 45f, 165f, 285f })
            {
                IntVec3 c = A_At(p.MidV, a, 13f);
                Vector3 side = Vector3Utility.FromAngleFlat(a + 90f);
                IntVec3 o = Mathf.Abs(side.x) > Mathf.Abs(side.z) ? new IntVec3(side.x > 0 ? 1 : -1, 0, 0) : new IntVec3(0, 0, side.z > 0 ? 1 : -1);
                Put(p, esc, c.x, c.z); Put(p, esc, c.x + o.x, c.z + o.z);
            }
            // the grand staircase at the back of the atrium, nobody on it, a column either side
            IntVec3 gs = new IntVec3(cx, 0, cz + (int)atr + 5);
            for (int x = gs.x - 3; x <= gs.x + 3; x++) for (int z = gs.z - 4; z <= gs.z + 3; z++) { IntVec3 c = new IntVec3(x, 0, z); A_Floor(p, c, p.hi); }
            PutBig(p, F("GrandStair"), gs);
            Post(p, new IntVec3(gs.x - 4, 0, gs.z - 3)); Post(p, new IntVec3(gs.x + 4, 0, gs.z - 3));
            // the departments
            int sx0 = b.minX + 2, sx1 = b.maxX - 2, sz0 = back + 3, sz1 = backZ - 3;
            Func<int, int, bool> open = delegate(int x, int z) { return Mathf.Abs(x - cx) <= 4 || Mathf.Abs(z - cz) <= 4 || new IntVec3(x, 0, z).InHorDistOf(p.mid, atr + 3f) || (Mathf.Abs(x - cx) <= 7 && z > cz && z < gs.z + 8); };
            // south-west: the perfumery and gloves, islands of glass counters with the assistants' space inside
            for (int z = sz0 + 2; z + 6 < cz - 4; z += 12)
                for (int x = sx0 + 2; x + 10 < cx - 4; x += 17)
                {
                    CellRect isl = new CellRect(x, z, 10, 6);
                    bool ok = true;
                    foreach (IntVec3 c in isl.ExpandedBy(1)) if (open(c.x, c.z)) ok = false;
                    if (!ok) continue;
                    foreach (IntVec3 c in isl.EdgeCells) if (!(c.z == isl.minZ && c.x == isl.minX + 4) && !(c.z == isl.minZ && c.x == isl.minX + 5)) Most(p, counter, c.x, c.z, 0.96f);
                    Put(p, dummy, isl.CenterCell.x, isl.CenterCell.z + 1);
                }
            // south-east: the millinery, hat stands in little groups round a mirror, a counter along the wall
            for (int z = sz0 + 2; z < cz - 5; z += 6)
                for (int x = cx + 7; x < sx1 - 3; x += 7)
                {
                    if (open(x, z) || open(x + 2, z + 2)) continue;
                    Most(p, hats, x, z, 0.85f); Most(p, hats, x + 2, z, 0.85f); Most(p, hats, x + 1, z + 2, 0.7f);
                    if (Chance(0.3f)) Put(p, dummy, x + 4, z + 1);
                }
            for (int z = sz0; z < cz - 5; z++) Most(p, counter, sx1 - 1, z, 0.9f);
            // north-west: coats and gowns, long rails with mannequins at their ends
            for (int z = cz + 7; z < sz1; z += 4)
                for (int x = sx0 + 2; x < cx - 6; x++)
                {
                    if (open(x, z)) continue;
                    if ((z - cz) % 8 == 3) { if ((x - sx0) % 9 == 4) { Put(p, dummy, x, z); A_Floor(p, new IntVec3(x, 0, z), p.hi); } continue; }   // gowns on mannequins down the walkways
                    int along = (x - sx0) % 16;
                    if (along < 10) Most(p, rail, x, z, 0.9f);
                }
            // north-east: toys
            for (int z = cz + 7; z < sz1; z += 4)
                for (int x = cx + 9; x < sx1 - 1; x++)
                {
                    if (open(x, z)) continue;
                    int along = (x - cx - 9) % 20;
                    if (along < 8) Most(p, F("ToyShelf"), x, z, 0.9f);
                    else if (along == 12 && (z - cz) % 8 == 3) { Put(p, F("TrainTable"), x, z); Put(p, F("TrainTable"), x + 1, z); }
                    else if (along == 15 && (z - cz) % 8 == 7) Put(p, F("DollsHouse"), x, z);
                }
            // the gasoliers over the two great aisles (round 35 of the perfect cesspit, lit at night)
            for (int x = b.minX + 8; x <= b.maxX - 8; x += 14) if (Mathf.Abs(x - cx) > 14) Most(p, F("Gasolier"), x, cz, 0.95f);
            for (int z = back + 8; z < backZ - 2; z += 14) if (Mathf.Abs(z - cz) > 14) Most(p, F("Gasolier"), cx, z, 0.95f);
            // (round 83) the store stands in its town: the high street past its doors, the terraces round about, the back lanes
            tHighStreet = true;                                                                    // (round 135) the department store stands on a high street
            T_Around(p, new List<CellRect> { b });
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }

        // THE DROWNED PLANETARIUM. "A planetarium, sunk whole: a great dome, dark, over rows and rows of tip-up seats in a
        // ring, and in the middle the star projector, a black iron thing like two globes on a stalk, studded with lenses,
        // still turning, still throwing stars up onto the dome."
        //  - the great dome round the hole: rows and rows of tip-up seats in rings, four aisles with the little lights
        //    along their edges; in the middle, on its dais by the hole, the star projector (PitPlanetarium's) and the
        //    lecturer's console;
        //  - round the dome the ambulatory under the outer wall, with the exhibits: orreries and fallen stars on plinths;
        //  - the foyer at the front with the box offices, benches and the doors; and east and west down short galleries
        //    the two little domes for the children's shows, each with its own projector in the middle of its own seats.
        static void PlanetariumLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            float R2 = Mathf.Min(54f, p.Reach - 10f), R1 = R2 - (R2 > 44f ? 13f : 8f);
            ThingDef seat = F("DomeSeats"), proj = F(PitPlanetarium.ProjectorDef), console = F("ProjectorConsole");
            p.Disc(p.MidV, R2 + 1f, delegate(IntVec3 c) { p.Clear(c); p.Floor(c, p.hi); });
            p.Disc(p.MidV, R1, delegate(IntVec3 c) { p.Floor(c, p.main); });
            bool sides = p.mid.x + R2 + 46f < p.W - 8;
            A_Ring(p, p.MidV, R2, sides ? new[] { 180f, 90f, 270f } : new[] { 180f }, 5f);
            float[] aisles = { 45f, 135f, 225f, 315f };
            A_Ring(p, p.MidV, R1, aisles, 3f);
            // the rows of seats, and the lights along the aisles
            for (float r = 13f; r <= R1 - 3f; r += 2.5f)
            {
                int n = Mathf.CeilToInt(2f * Mathf.PI * r);
                float half = 2.4f / r * Mathf.Rad2Deg;
                for (int k = 0; k < n; k++)
                {
                    float a = k * 360f / n;
                    IntVec3 c = A_At(p.MidV, a, r);
                    if (A_NearAngle(a, aisles, half)) { if (!A_NearAngle(a, aisles, half - 1.1f / r * Mathf.Rad2Deg)) A_Floor(p, c, p.hi); continue; }
                    Most(p, seat, c.x, c.z, 0.95f);
                }
            }
            for (int k = 0; k < 40; k++) { IntVec3 c = A_At(p.MidV, Rand.Range(0f, 360f), Rand.Range(12f, R1 - 2f)); A_Floor(p, c, p.hi); }   // a light here and there still on
            // in the ambulatory's floor, set in dark stone, the constellations of the sky that never was, joined up
            for (int k = 0; k < 9; k++)
            {
                float a0 = k * 40f + Rand.Range(5f, 30f);
                Vector3 prev = Vector3.zero;
                int stars = Rand.Range(4, 7);
                for (int s = 0; s < stars; s++)
                {
                    Vector3 at = p.MidV + Vector3Utility.FromAngleFlat(a0 + Rand.Range(-7f, 7f)) * Rand.Range(R1 + 2.5f, R2 - 3f);
                    p.Disc(at, 0.9f, delegate(IntVec3 c) { A_Floor(p, c, p.lo); });
                    if (s > 0) p.Line(prev, at, 1f, delegate(IntVec3 c) { A_Floor(p, c, p.lo); });
                    prev = at;
                }
            }
            // the dais in the middle: the projector and the lecturer's console
            p.Ring(p.MidV, 10.5f, 0, 0f, delegate(IntVec3 c) { A_Floor(p, c, p.hi); });
            IntVec3 pc = A_At(p.MidV, 0f, 9.5f); Put(p, proj, pc.x, pc.z);
            IntVec3 lc = A_At(p.MidV, 180f, 10f); Put(p, console, lc.x, lc.z); Put(p, console, lc.x + 1, lc.z);
            // the ambulatory's exhibits
            float am = (R1 + R2) / 2f;
            foreach (float a in new[] { 70f, 290f }) { IntVec3 c = A_At(p.MidV, a, am); Put(p, F("Orrery"), c.x, c.z); }
            foreach (float a in new[] { 110f, 250f, 20f, 340f })
            {
                IntVec3 c = A_At(p.MidV, a, am);
                p.Disc(p.V(c), 1.6f, delegate(IntVec3 o) { A_Floor(p, o, p.lo); });
                Put(p, F("Starstone"), c.x, c.z);
            }
            for (float a = 0f; a < 360f; a += 10f)
                if (!A_NearAngle(a, new[] { 0f, 20f, 70f, 90f, 110f, 180f, 250f, 270f, 290f, 340f }, 7f)) { IntVec3 c = A_At(p.MidV, a, R2 - 1.6f); Most(p, F("Bench"), c.x, c.z, 0.6f); }
            // the foyer
            int cx = p.mid.x, fz1 = p.mid.z - (int)R2, fz0 = Mathf.Max(8, fz1 - 18);
            CellRect foyer = Span(cx - 18, fz0, cx + 18, fz1);
            foreach (IntVec3 c in foyer) if (p.In(c)) p.Clear(c);
            Walls(p, foyer, p.hi);
            Gap(p, new IntVec3(cx, 0, foyer.maxZ), true, 5); Gap(p, new IntVec3(cx, 0, foyer.minZ), true, 5);
            // (round 491) and a side door each way, out to the square: on a small map the walk south runs into the rim and was
            // the foyer's only way out
            Gap(p, new IntVec3(foyer.minX, 0, foyer.CenterCell.z), false, 3); Gap(p, new IntVec3(foyer.maxX, 0, foyer.CenterCell.z), false, 3);
            for (int z = fz1 + 1; z <= p.mid.z - (int)R2 + 3; z++) for (int k = -2; k <= 2; k++) { IntVec3 c = new IntVec3(cx + k, 0, z); p.Clear(c); p.Floor(c, p.hi); }
            Put(p, F("TicketBooth"), cx - 6, foyer.CenterCell.z); Put(p, F("TicketBooth"), cx + 6, foyer.CenterCell.z);
            for (int z = foyer.minZ + 2; z <= foyer.maxZ - 2; z += 2) { if (Mathf.Abs(z - foyer.CenterCell.z) <= 2) continue; Most(p, F("Bench"), foyer.minX + 1, z, 0.8f); Most(p, F("Bench"), foyer.maxX - 1, z, 0.8f); }
            Put(p, F("Orrery"), cx, foyer.CenterCell.z + 3);
            for (int z = foyer.minZ - 14; z < foyer.minZ; z++) for (int k = -3; k <= 3; k++) A_Floor(p, new IntVec3(cx + k, 0, z), p.hi);
            // the planet walk (round 50): the approach goes on south from the doors, lamps down it, the sun at its head and
            // the planets of a sky that never was on their plinths beside it, each further from the last
            {
                int z0 = foyer.minZ - 15, zEnd = 10;
                for (int z = zEnd; z <= z0; z++) for (int k = -2; k <= 2; k++) A_Floor(p, new IntVec3(cx + k, 0, z), Mathf.Abs(k) == 2 ? p.lo : p.hi);
                PutBig(p, F("PlanetSun"), new IntVec3(cx + 5, 0, z0 - 3));
                float at = z0 - 7, gap = 3f; int side = -1;
                while (at > zEnd + 2)
                {
                    Put(p, F("PlanetPlinth"), cx + side * 4, Mathf.RoundToInt(at));
                    if (gap >= 6f) Most(p, F("Bench"), cx - side * 4, Mathf.RoundToInt(at), 0.6f);
                    side = -side; at -= gap; gap = Mathf.Min(gap * 1.3f, 14f);
                }
                for (int z = z0 - 6; z > zEnd + 2; z -= 12) { Most(p, F("IronLamppost"), cx - 5, z, 0.9f); Most(p, F("IronLamppost"), cx + 5, z - 6, 0.9f); }
            }
            // the little domes east and west, down their galleries
            if (sides)
            {
                foreach (int s in new[] { -1, 1 })
                {
                    float rs = 14f, d = R2 + 28f;
                    Vector3 dc = p.MidV + new Vector3(s * d, 0f, 0f);
                    int g0 = p.mid.x + s * ((int)R2 - 1), g1 = p.mid.x + s * (int)(d - rs + 1f);
                    for (int x = Mathf.Min(g0, g1); x <= Mathf.Max(g0, g1); x++)
                    {
                        for (int k = -2; k <= 2; k++) { IntVec3 c = new IntVec3(x, 0, p.mid.z + k); p.Clear(c); p.Floor(c, p.hi); }
                        if ((x - p.mid.x) * s > R2 + 1) { p.Wall(new IntVec3(x, 0, p.mid.z - 3)); p.Wall(new IntVec3(x, 0, p.mid.z + 3)); }
                    }
                    p.Disc(dc, rs, delegate(IntVec3 c) { p.Clear(c); p.Floor(c, p.main); });
                    float doorA = s > 0 ? 270f : 90f;
                    A_Ring(p, dc, rs, new[] { doorA }, 5f);
                    for (float r = 5f; r <= rs - 3f; r += 2.5f)
                    {
                        int n = Mathf.CeilToInt(2f * Mathf.PI * r);
                        for (int k = 0; k < n; k++)
                        {
                            float a = k * 360f / n;
                            if (Mathf.Abs(Mathf.DeltaAngle(a, doorA)) < 2.6f / r * Mathf.Rad2Deg) continue;
                            IntVec3 c = A_At(dc, a, r); Most(p, seat, c.x, c.z, 0.92f);
                        }
                    }
                    IntVec3 m = dc.ToIntVec3();
                    Put(p, proj, m.x, m.z);
                    IntVec3 lk = A_At(dc, doorA + 180f, 2.6f); Put(p, console, lk.x, lk.z);
                }
            }
            // (round 86) the planetarium stands in its city: the dome, its little domes and the foyer kept, the planet walk
            // running on south between the streets of terraces
            int pr = Mathf.CeilToInt(R2) + 1;
            List<CellRect> plKeep = new List<CellRect> { Span(p.mid.x - pr, p.mid.z - pr, p.mid.x + pr, p.mid.z + pr), foyer, Span(cx - 18, foyer.minZ - 14, cx + 18, foyer.minZ) };
            if (sides) plKeep.Add(Span(p.mid.x - Mathf.CeilToInt(R2 + 43f), p.mid.z - 15, p.mid.x + Mathf.CeilToInt(R2 + 43f), p.mid.z + 15));
            tVillas = true;                                                                        // (round 133) the planetarium stands among villas
            T_Around(p, plKeep, new List<CellRect> { Span(cx - 7, 3, cx + 7, foyer.minZ - 15) });
            // (14 Dec) THE SUMMONED: the lecturer's notes, loose pages blown about the dome, that give away how the Zodiac
            // Ray is called down (PitLoreNotes, PitZodiacRay.cs): four down the aisles between the seats, one in the foyer
            ThingDef notes = F("LecturerNotes");
            float a1 = Rand.Range(0f, 90f);
            for (int k = 0; k < 4; k++)
            {
                IntVec3 c = A_At(p.MidV, aisles[(k + Mathf.FloorToInt(a1 / 90f)) % 4], Rand.Range(14f, R1 - 4f));
                for (int t = 0; t < 12 && !Free(p, c); t++) c = A_At(p.MidV, aisles[k % 4] + Rand.Range(-2f, 2f), Rand.Range(13f, R1 - 3f));
                Put(p, notes, c.x, c.z);
            }
            { IntVec3 c = new IntVec3(cx + Rand.RangeInclusive(-10, 10), 0, foyer.CenterCell.z - 3); for (int t = 0; t < 12 && !Free(p, c); t++) c = new IntVec3(cx + Rand.RangeInclusive(-12, 12), 0, foyer.CenterCell.z + Rand.RangeInclusive(-5, 5)); Put(p, notes, c.x, c.z); }
            // (round 491) still 0.07 bare: the four corners of the dome's square, between its wall and the streets, and the
            // open ground either side of the planet walk. In the corners the planetarium's own paving, slabs inlaid in brass
            // with the signs of the sky that never was; beside the walk, the fragments of meteorites the planetarium kept in
            // cases, scattered when the cases went, black and pitted and rusted at the edges. On a step-4 grid, beside nothing
            // standing
            ThingDef paveD = F("ZodiacPavers"), meteorD = F("MeteoriteFragments");
            for (int gx = 6; gx < p.W - 6; gx += 4)
                for (int gz = 6; gz < p.H - 6; gz += 4)
                {
                    IntVec3 c = new IntVec3(gx + Rand.RangeInclusive(-1, 1), 0, gz + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 6 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    float dm = (p.V(c) - p.MidV).magnitude;
                    ThingDef what = null;
                    if (Mathf.Abs(c.x - p.mid.x) <= pr && Mathf.Abs(c.z - p.mid.z) <= pr && dm > R2 + 2.5f && !foyer.ExpandedBy(2).Contains(c)) { if (Chance(0.45f)) what = paveD; }
                    else if (Mathf.Abs(c.x - cx) <= 16 && Mathf.Abs(c.x - cx) >= 4 && c.z < foyer.minZ - 1) { if (Chance(0.35f)) what = meteorD; }
                    if (what == null) continue;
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
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }
    }
}
