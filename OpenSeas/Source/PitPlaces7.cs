using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 6 of the perfect cesspit: the drowned cottage hospital, which was a grid of identical rooms.
// Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED COTTAGE HOSPITAL. "Long wards of iron beds made up with drowned sheets, screens on wheels, drip
        // stands, a matron's desk with a lamp on it, a dispensary of brown bottles, and at the foot of every bed a chart."
        // A pavilion hospital in its grounds:
        //  - the entrance hall round the hole: benches for the waiting, the porter's counter, palms; behind it the
        //    matron's office and the dispensary;
        //  - covered corridors east and west to the two long wards, men's and women's: iron beds down both walls, drip
        //    stands and screens between, the ward tables down the middle with their flowers and visitors' chairs, the
        //    sister's desk by the door, the sluice at the far end, and out through it the verandah with its bath chairs;
        //  - north, the operating theatre (the table, the lamp, the trolleys, the scrub-up sinks), the children's ward of
        //    cots, the kitchen;
        //  - the grounds: the drive and its turning circle, the ambulance shed, lawns with limes and benches, bath chairs
        //    left on the paths; railings and gates round all.
        static void HospitalLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.04f);
            int mx = p.mid.x, mz = p.mid.z;
            CellRect site = p.Inset(8);
            TerrainDef lino = p.main, tile = p.hi, lawn = C_Terrain("OS_PitParkLawn", p.lo);
            Fill(p, site, lawn);
            ThingDef bed = F(PitHospital.BedDef), drip = F("DripStand"), screen = F("WardScreen"), trolley = F("Trolley"), bench = F("Bench");
            ThingDef chairV = F("BentwoodChair"), table = F("WardTable"), sink = F("Sink"), wheel = F("Wheelchair"), lime = F("LimeTree");

            // railings, the gate, the drive and its turning circle
            foreach (IntVec3 c in site.EdgeCells)
            {
                if (c.z == site.minZ && Mathf.Abs(c.x - mx) <= 3) { p.Clear(c); p.doors.Add(c); continue; }
                if (((c.x + c.z) & 1) == 0) Post(p, c);
            }
            int frontZ = mz - 14;
            int circleZ = Mathf.Max(site.minZ + 16, frontZ - 22);
            Strip(p, new Vector3(mx + 0.5f, 0f, site.minZ), new Vector3(mx + 0.5f, 0f, frontZ), 4f, tile);
            p.Ring(new Vector3(mx + 0.5f, 0f, circleZ + 0.5f), 9f, 0, 0f, delegate(IntVec3 c) { p.Floor(c, tile); });
            p.Ring(new Vector3(mx + 0.5f, 0f, circleZ + 0.5f), 10f, 0, 0f, delegate(IntVec3 c) { p.Floor(c, tile); });
            Put(p, F("FlowerUrn"), mx, circleZ);

            // the admin block: the entrance hall round the hole, the matron's office and the dispensary behind
            CellRect A = Span(mx - 16, frontZ, mx + 16, mz + 20);
            Walls(p, A, tile);
            Gap(p, new IntVec3(mx, 0, A.minZ), true, 3);
            int hallTop = mz + 9;
            HWall(p, A.minX, A.maxX, hallTop);
            Gap(p, new IntVec3(mx, 0, hallTop), true, 3);
            for (int x = mx - 6; x <= mx + 6; x++) if (Mathf.Abs(x - mx) > 2) Put(p, F("Counter"), x, hallTop - 2);
            for (int z = A.minZ + 3; z <= hallTop - 5; z += 3) { Put(p, bench, A.minX + 2, z); Put(p, bench, A.maxX - 2, z); }
            Put(p, F("PottedPalm"), A.minX + 1, A.minZ + 1); Put(p, F("PottedPalm"), A.maxX - 1, A.minZ + 1);
            VWall(p, mx - 2, hallTop, A.maxZ); VWall(p, mx + 2, hallTop, A.maxZ);
            Gap(p, new IntVec3(mx, 0, A.maxZ), true, 3);
            CellRect office = Span(A.minX, hallTop, mx - 2, A.maxZ), disp = Span(mx + 2, hallTop, A.maxX, A.maxZ);
            Gap(p, new IntVec3(mx - 2, 0, office.CenterCell.z), false, 1); Gap(p, new IntVec3(mx + 2, 0, disp.CenterCell.z), false, 1);
            Put(p, F("MatronDesk"), office.CenterCell.x, office.CenterCell.z); Put(p, chairV, office.CenterCell.x, office.CenterCell.z - 2);
            for (int x = disp.minX + 1; x <= disp.maxX - 1; x++) Put(p, F("DispensaryShelf"), x, disp.maxZ - 1);
            for (int z = disp.minZ + 2; z <= disp.maxZ - 3; z++) Put(p, F("DispensaryShelf"), disp.maxX - 1, z);

            // the wards, east and west, along their covered corridors
            int L = Mathf.Min(70, site.maxX - mx - 44);
            foreach (int dir in new[] { 1, -1 })
            {
                int a = dir > 0 ? A.maxX : A.minX;
                int w0 = a + dir * 10, w1 = w0 + dir * L;
                CellRect cor = Span(a, mz - 2, w0, mz + 2);
                Walls(p, cor, tile);
                Gap(p, new IntVec3(a, 0, mz), false, 3); Gap(p, new IntVec3(w0, 0, mz), false, 3);
                CellRect ward = Span(w0, mz - 9, w1, mz + 9);
                Walls(p, ward, lino);
                int x0 = Mathf.Min(w0, w1), x1 = Mathf.Max(w0, w1);
                int sluice = dir > 0 ? x1 - 8 : x0 + 8;
                VWall(p, sluice, ward.minZ, ward.maxZ); Gap(p, new IntVec3(sluice, 0, mz), false, 1);
                // the beds down both walls, drip stands and screens between, the chart at the foot of every one
                int n = 0;
                for (int x = Mathf.Min(w0, sluice) + 6; x <= Mathf.Max(w0, sluice) - 3; x += 3)
                {
                    Put(p, bed, x, ward.maxZ - 1); Put(p, bed, x, ward.minZ + 2);
                    n++;
                    if (n % 3 == 1) { Put(p, screen, x + 1, ward.maxZ - 1); Put(p, drip, x + 1, ward.minZ + 2); }
                    else if (n % 3 == 2) { Put(p, drip, x + 1, ward.maxZ - 1); }
                }
                for (int x = Mathf.Min(w0, sluice) + 10; x <= Mathf.Max(w0, sluice) - 8; x += 12)
                {
                    Put(p, table, x, mz); Put(p, table, x + 1, mz);
                    Most(p, chairV, x - 1, mz + 2, 0.7f); Most(p, chairV, x + 2, mz - 2, 0.7f);
                }
                Put(p, F("MatronDesk"), w0 + dir * 3, mz + 5);
                Put(p, trolley, w0 + dir * 3, mz - 5);
                // the sluice, and the verandah beyond with its bath chairs in the sun that isn't there
                int sx = (sluice + (dir > 0 ? x1 : x0)) / 2;
                Put(p, sink, sx, ward.maxZ - 1); Put(p, sink, sx, ward.minZ + 1); Put(p, trolley, sx, mz + 3);
                int end = dir > 0 ? x1 : x0;
                Gap(p, new IntVec3(end, 0, mz), false, 3);
                CellRect ver = Span(end, mz - 7, end + dir * 6, mz + 7);
                Fill(p, ver, tile);
                foreach (int z in new[] { ver.minZ, ver.maxZ }) for (int x = ver.minX; x <= ver.maxX; x += 3) Post(p, new IntVec3(x, 0, z));
                for (int z = ver.minZ + 2; z <= ver.maxZ - 2; z += 3) Most(p, wheel, end + dir * 3, z, 0.8f);
            }

            // north: the theatre, the children's ward, the kitchen
            int nz0 = A.maxZ, nz1 = Mathf.Min(A.maxZ + 18, site.maxZ - 12);
            CellRect th = Span(mx - 12, nz0, mx + 12, nz1);
            Walls(p, th, tile);
            VWall(p, mx - 4, nz0, nz1); Gap(p, new IntVec3(mx - 4, 0, (nz0 + nz1) / 2), false, 1);
            Gap(p, new IntVec3(mx - 8, 0, nz0), true, 1); Gap(p, new IntVec3(mx, 0, nz0), true, 3);
            int tz = (nz0 + nz1) / 2 + 1;
            Put(p, F("OperatingTable"), mx + 4, tz); Put(p, F("TheatreLamp"), mx + 6, tz + 2);
            Put(p, trolley, mx + 2, tz - 2); Put(p, trolley, mx + 8, tz - 2);
            for (int z = nz0 + 2; z <= nz1 - 2; z += 3) Put(p, sink, mx - 11, z);                       // scrubbing up
            Put(p, F("DispensaryShelf"), mx - 6, nz1 - 1);
            if (site.maxX - th.maxX > 34)
            {
                CellRect kids = Span(th.maxX, nz0, th.maxX + 26, nz1);
                Walls(p, kids, lino);
                Gap(p, new IntVec3(kids.CenterCell.x, 0, nz0), true, 1);
                for (int x = kids.minX + 3; x <= kids.maxX - 3; x += 3) { Put(p, F("HospitalCot"), x, kids.maxZ - 1); Most(p, F("HospitalCot"), x, kids.minZ + 2, 0.8f); }
                Put(p, table, kids.CenterCell.x, kids.CenterCell.z); Put(p, F("RockingChair"), kids.maxX - 2, kids.CenterCell.z);
            }
            if (th.minX - site.minX > 34)
            {
                CellRect kit = Span(th.minX - 26, nz0, th.minX, nz1);
                Walls(p, kit, tile);
                Gap(p, new IntVec3(kit.CenterCell.x, 0, nz0), true, 1);
                for (int x = kit.minX + 3; x <= kit.maxX - 3; x += 6) Put(p, F("Stove"), x, kit.maxZ - 2);
                for (int x = kit.minX + 4; x <= kit.maxX - 4; x++) Put(p, F("PrepTable"), x, kit.CenterCell.z - 1);
                Put(p, sink, kit.minX + 1, kit.minZ + 2); Put(p, sink, kit.minX + 1, kit.minZ + 5);
            }

            // the ambulance shed by the drive, open at the front
            CellRect shed = Span(mx + 12, circleZ - 6, mx + 24, circleZ + 6);
            Walls(p, shed, tile);
            for (int z = shed.minZ + 1; z < shed.maxZ; z++) p.Clear(new IntVec3(shed.minX, 0, z));
            PutBig(p, F("Ambulance"), new IntVec3(shed.CenterCell.x + 1, 0, shed.CenterCell.z));
            // the walled kitchen garden behind, beds in rows, bean canes, water butts
            CellRect kg = Span(mx - 46, nz1 + 8, mx + 46, Mathf.Min(nz1 + 32, site.maxZ - 8));
            if (kg.Height > 12)
            {
                foreach (IntVec3 c in kg.EdgeCells) if (!(c.z == kg.minZ && Mathf.Abs(c.x - mx) <= 1)) p.Wall(c);
                p.doors.Add(new IntVec3(mx, 0, kg.minZ));
                for (int z = kg.minZ + 3; z <= kg.maxZ - 3; z += 3)
                    for (int x = kg.minX + 3; x <= kg.maxX - 3; x++) if (Mathf.Abs(x - mx) > 2) p.Floor(new IntVec3(x, 0, z), p.lo);
                for (int z = kg.minZ + 3; z <= kg.maxZ - 3; z += 6) { Put(p, F("BeanCanes"), kg.minX + 2, z); Put(p, F("BeanCanes"), kg.maxX - 2, z); }
                Put(p, F("WaterButt"), kg.minX + 1, kg.maxZ - 1); Put(p, F("WaterButt"), kg.maxX - 1, kg.maxZ - 1);
                // (round 87) what grew in the beds for the wards' dinners: cabbages and rhubarb down the rows, cold frames
                // along the south wall either side of the gate
                for (int z = kg.minZ + 3; z <= kg.maxZ - 3; z += 3)
                    for (int x = kg.minX + 5; x <= kg.maxX - 5; x += 2)
                    {
                        if (Mathf.Abs(x - mx) <= 3) continue;
                        if (((z - kg.minZ) / 3) % 3 == 2) { if ((x & 3) == 1) Most(p, F("RhubarbPots"), x, z, 0.8f); }
                        else Most(p, F("CabbageRow"), x, z, 0.7f);
                    }
                for (int x = kg.minX + 4; x <= kg.maxX - 4; x += 3) if (Mathf.Abs(x - mx) > 4) Most(p, F("ColdFrame"), x, kg.minZ + 1, 0.85f);
                Strip(p, new Vector3(mx + 0.5f, 0f, th.maxZ), new Vector3(mx + 0.5f, 0f, kg.minZ), 2f, tile);
                Gap(p, new IntVec3(mx, 0, th.maxZ), true, 1);
            }
            // the chapel, west, where the families waited
            CellRect ch = Span(site.minX + 12, nz1 + 6, site.minX + 30, nz1 + 32);
            if (ch.maxX < kg.minX - 4 && ch.maxZ < site.maxZ - 4)
            {
                Walls(p, ch, tile);
                Gap(p, new IntVec3(ch.CenterCell.x, 0, ch.minZ), true, 1);
                Put(p, F("ChapelAltar"), ch.CenterCell.x, ch.maxZ - 2);
                for (int z = ch.minZ + 3; z <= ch.maxZ - 6; z += 2)
                    for (int x = ch.minX + 2; x <= ch.maxX - 2; x++) if (Mathf.Abs(x - ch.CenterCell.x) > 1) Put(p, F("ChapelPew"), x, z);
            }
            // the isolation pavilion, out in the far corner behind its fence
            CellRect iso = Span(site.maxX - 36, site.maxZ - 30, site.maxX - 10, site.maxZ - 14);
            if (iso.minX > kg.maxX + 4)
            {
                foreach (IntVec3 c in iso.ExpandedBy(4).EdgeCells) if (((c.x + c.z) & 1) == 0 && !(c.z == iso.minZ - 4 && Mathf.Abs(c.x - iso.CenterCell.x) <= 1)) Post(p, c);
                Walls(p, iso, lino);
                Gap(p, new IntVec3(iso.CenterCell.x, 0, iso.minZ), true, 1);
                for (int x = iso.minX + 3; x <= iso.maxX - 3; x += 4) { Put(p, bed, x, iso.maxZ - 1); Put(p, screen, x + 1, iso.maxZ - 1); Most(p, drip, x - 1, iso.maxZ - 1, 0.6f); }
                Put(p, sink, iso.minX + 1, iso.minZ + 2); Put(p, trolley, iso.maxX - 2, iso.minZ + 2);
            }
            // the laundry and its drying green, by the drive
            CellRect lau = Span(mx - 64, circleZ - 8, mx - 44, circleZ + 6);
            if (lau.minX > site.minX + 4)
            {
                Walls(p, lau, tile);
                Gap(p, new IntVec3(lau.maxX, 0, lau.CenterCell.z), false, 1);
                for (int x = lau.minX + 2; x <= lau.maxX - 2; x += 3) Put(p, sink, x, lau.maxZ - 1);
                for (int x = lau.minX + 3; x <= lau.maxX - 3; x++) Put(p, F("PrepTable"), x, lau.CenterCell.z - 1);
                for (int z = lau.minZ - 12; z <= lau.minZ - 4; z += 4)
                    for (int x = lau.minX; x <= lau.maxX; x += 2) if (z > site.minZ + 2) Put(p, F("WashingLine"), x, z);
            }
            // the lodge at the gate
            CellRect lodge = Span(mx + 6, site.minZ + 2, mx + 14, site.minZ + 9);
            Walls(p, lodge, tile); Gap(p, new IntVec3(lodge.minX, 0, lodge.CenterCell.z), false, 1);
            Put(p, bench, lodge.CenterCell.x + 1, lodge.maxZ - 1); Put(p, F("Counter"), lodge.CenterCell.x, lodge.minZ + 2);
            // (round 87) the nurses' home on the lawn south-east, off the drive: a row of bedsits along the south, each with its
            // iron bedstead and a chair, the corridor behind them, and the sitting room across the north end
            {
                CellRect nh = Span(mx + 30, site.minZ + 16, Mathf.Min(mx + 82, site.maxX - 16), site.minZ + 40);
                bool ok = nh.Width >= 34;
                if (ok) foreach (IntVec3 c in nh.ExpandedBy(2)) if (!c.InBounds(p.map) || !Free(p, c) || c.GetTerrain(p.map) != lawn) { ok = false; break; }
                if (ok)
                {
                    Walls(p, nh, lino);
                    int rz = nh.minZ + 9;
                    HWall(p, nh.minX, nh.maxX, rz);
                    HWall(p, nh.minX, nh.maxX, rz + 4);
                    int lastWall = nh.minX;
                    for (int x = nh.minX + 7; x < nh.maxX - 3; x += 7)
                    {
                        lastWall = x;
                        VWall(p, x, nh.minZ, rz);
                        Gap(p, new IntVec3(x - 3, 0, rz), true, 1);
                        PutBig(p, F("IronBedstead"), new IntVec3(x - 5, 0, nh.minZ + 2));
                        Put(p, F("BentwoodChair"), x - 2, nh.minZ + 1);
                    }
                    Gap(p, new IntVec3((lastWall + nh.maxX) / 2, 0, rz), true, 1);                           // the end room: the matron's own
                    PutBig(p, F("IronBedstead"), new IntVec3(nh.maxX - 2, 0, nh.minZ + 2)); Put(p, F("Armchair"), lastWall + 2, nh.minZ + 1);
                    Gap(p, new IntVec3(nh.minX, 0, rz + 2), false, 1);                                          // in from the lawn
                    Gap(p, new IntVec3(nh.CenterCell.x, 0, rz + 4), true, 3);                                // into the sitting room
                    for (int x = nh.minX + 4; x <= nh.maxX - 4; x += 5)
                    {
                        Most(p, F("Armchair"), x, nh.maxZ - 2, 0.8f);
                        Most(p, F("Armchair"), x + 1, rz + 7, 0.6f);
                    }
                    Strip(p, new Vector3(nh.minX - 1f, 0f, rz + 2.5f), new Vector3(mx + 3f, 0f, rz + 2.5f), 2f, tile);   // the path to the drive
                }
            }
            // the walk round the lawns, benches along it, a bath chair here and there
            CellRect walk = site.ContractedBy(10);
            int step = 0;
            foreach (IntVec3 c in walk.EdgeCells)
            {
                if (!Free(p, c) || c.GetTerrain(p.map) != lawn) continue;
                p.Floor(c, tile);
                if (++step % 17 == 0) { IntVec3 inside = c + (c.z == walk.minZ ? IntVec3.North : c.z == walk.maxZ ? IntVec3.South : c.x == walk.minX ? IntVec3.East : IntVec3.West) * 2; Put(p, bench, inside.x, inside.z); if (step % 51 == 0) Put(p, wheel, inside.x + 1, inside.z); }
            }
            // the grounds: limes, benches, bath chairs left out
            for (int k = 0; k < 40; k++)
            {
                IntVec3 c = new IntVec3(Rand.Range(site.minX + 4, site.maxX - 4), 0, Rand.Range(site.minZ + 4, site.maxZ - 4));
                if (!Free(p, c) || c.GetTerrain(p.map) != lawn) continue;
                bool far = true;
                foreach (IntVec3 q in GenRadial.RadialCellsAround(c, 3f, true)) if (q.InBounds(p.map) && q.GetEdifice(p.map) != null) { far = false; break; }
                if (!far) continue;
                float r = Rand.Value;
                if (r < 0.55f) Put(p, lime, c.x, c.z);
                else if (r < 0.8f) { Put(p, bench, c.x, c.z); Most(p, wheel, c.x + 2, c.z, 0.4f); }
                else Put(p, F("FlowerUrn"), c.x, c.z);
            }
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            // (round 448) the lawns were still a sixth bare: round the laundry, sheets and pillowcases blown off the lines
            // and lying crumpled on the grass; round the isolation pavilion, the bottles thrown out of its window; and on
            // all the lawns what came down off the limes, and daisies. After the rim, so the rim is as it was. Never in
            // the kitchen garden, near the middle, or crowding what is down
            ThingDef sheetsD = F("BlownSheets"), bottlesD = F("MedicineBottles"), litterD = F("LimeLitter"), daisyD = F("LawnDaisies");
            bool haveLau = lau.minX > site.minX + 4, haveIso = iso.minX > kg.maxX + 4;
            Vector3 lauAt = p.V(lau.CenterCell), isoAt = p.V(iso.CenterCell);
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f) || c.GetTerrain(p.map) != lawn || kg.ExpandedBy(1).Contains(c)) continue;
                    ThingDef what = null;
                    if (haveLau && (p.V(c) - lauAt).magnitude < 30f && Chance(0.45f)) what = sheetsD;
                    else if (haveIso && (p.V(c) - isoAt).magnitude < 24f && Chance(0.45f)) what = bottlesD;
                    else { float r = Rand.Value; if (r < 0.17f) what = litterD; else if (r < 0.26f) what = daisyD; }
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
            // (round 533) still a twentieth bare, the open lawns between the walk and the buildings: round the kitchen
            // garden, lavender grown for the wards (for the linen and the sickrooms); on the lawns south of the main
            // block, the hoops and pegs of the convalescents' croquet; and everywhere else, deckchairs put out in the
            // sun for the patients and never taken in. Wherever nothing stands within six cells
            ThingDef croquetD = F("CroquetHoops"), deckD = F("DeckChairs"), lavenderD = F("LavenderBed");
            for (int z = 6; croquetD != null && deckD != null && lavenderD != null && z < p.H - 6; z += 4)
                for (int x = 6; x < p.W - 6; x += 4)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f) || c.GetTerrain(p.map) != lawn || kg.ExpandedBy(1).Contains(c)) continue;
                    bool byKg = kg.ExpandedBy(9).Contains(c);
                    if (H_Near(p, c, byKg ? 3 : 6) > 0 || !Chance(0.7f)) continue;      // the kitchen garden's wall is near all of its margin
                    ThingDef what = byKg ? lavenderD : c.z < p.mid.z - 10 && Chance(0.5f) ? croquetD : deckD;
                    if (!G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }
    }
}
