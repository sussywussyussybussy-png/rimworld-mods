using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Noise;

// THE COUNTRY ROUND THE PLACES (round 3 of the perfect cesspit). The watermill, the canal lock, the ropewalk and the
// weather station were each a few buildings on bare ground. They are country places, and now the country is round them:
//  - farmland: the open ground cut into fields of different sizes by hawthorn hedgerows, a five-bar gate into each, a
//    hedgerow tree now and then; each field a hay meadow with its ricks, a ploughed field, a cornfield with its
//    scarecrow, or a pasture with a trough and a shade tree;
//  - willows along the river and the canal, reeds at the water's edge, milestones by the lanes, a hay cart in a yard;
//  - the ropemakers' back gardens, hedged, in rows of beans;
//  - on the weather station's headland, gorse in drifts, sheepfolds of dry stone, cairns on the tops, a flagstaff, and a
//    line of fence posts along the cliff top with a bench looking out to sea.
// The layouts (PitPlacesC/D.cs) call these at their ends, before ClearDoors. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // cells the country must leave alone (rivers, lanes, yards, the buildings and their gardens)
        static bool[] R3_Mask(PitPlan p) { return new bool[p.W * p.H]; }
        static void R3_Keep(PitPlan p, bool[] m, CellRect r) { foreach (IntVec3 c in r) if (c.InBounds(p.map)) m[c.z * p.W + c.x] = true; }
        static bool R3_Kept(PitPlan p, bool[] m, IntVec3 c) { return !c.InBounds(p.map) || m[c.z * p.W + c.x]; }
        static bool R3_Ok(PitPlan p, bool[] m, IntVec3 c) { return Free(p, c) && !R3_Kept(p, m, c); }

        static void R3_Split(CellRect r, int min, int max, List<CellRect> fields)
        {
            bool alongX = r.Width >= r.Height;
            int len = alongX ? r.Width : r.Height;
            if ((r.Width <= max && r.Height <= max) || len < 2 * min) { fields.Add(r); return; }
            int cut = Rand.Range(min, len - min);
            if (alongX)
            {
                R3_Split(CellRect.FromLimits(r.minX, r.minZ, r.minX + cut, r.maxZ), min, max, fields);
                R3_Split(CellRect.FromLimits(r.minX + cut, r.minZ, r.maxX, r.maxZ), min, max, fields);
            }
            else
            {
                R3_Split(CellRect.FromLimits(r.minX, r.minZ, r.maxX, r.minZ + cut), min, max, fields);
                R3_Split(CellRect.FromLimits(r.minX, r.minZ + cut, r.maxX, r.maxZ), min, max, fields);
            }
        }

        // the open ground in area cut into hedged fields; a field that would run into something kept is left as open ground
        static void R3_Farmland(PitPlan p, bool[] m, CellRect area, int min, int max)
        {
            ThingDef hedge = F("Hedgerow"), gate = F("FieldGate"), tree = F("LimeTree"), rick = F("Haystack"), crow = F("Scarecrow"), trough = F("WaterTrough");
            if (hedge == null || area.Width < min || area.Height < min) return;
            var fields = new List<CellRect>();
            R3_Split(area, min, max, fields);
            foreach (CellRect whole in fields)
            {
                // each field drawn in from its neighbours: a green lane three cells wide runs between the hedges, and
                // every gate opens on to a lane, never into the next field
                CellRect f = whole.ContractedBy(2);
                int bad = 0, n = 0;
                foreach (IntVec3 c in f)
                {
                    n++;
                    if (R3_Kept(p, m, c) || p.Middle(c) || c.GetEdifice(p.map) != null) bad++;
                }
                if (n == 0 || bad > n * 0.1f || f.Width < 10 || f.Height < 10) continue;
                // the gate, in the middle half of one side
                var sides = new List<int>();
                if (whole.minZ > area.minZ) sides.Add(0);
                if (whole.maxZ < area.maxZ) sides.Add(1);
                if (whole.minX > area.minX) sides.Add(2);
                if (whole.maxX < area.maxX) sides.Add(3);
                int side = sides.Count > 0 ? sides.RandomElement() : Rand.Range(0, 4);
                IntVec3 g = side == 0 ? new IntVec3(Rand.Range(f.minX + f.Width / 4, f.maxX - f.Width / 4), 0, f.minZ)
                          : side == 1 ? new IntVec3(Rand.Range(f.minX + f.Width / 4, f.maxX - f.Width / 4), 0, f.maxZ)
                          : side == 2 ? new IntVec3(f.minX, 0, Rand.Range(f.minZ + f.Height / 4, f.maxZ - f.Height / 4))
                          : new IntVec3(f.maxX, 0, Rand.Range(f.minZ + f.Height / 4, f.maxZ - f.Height / 4));
                foreach (IntVec3 c in f.EdgeCells)
                {
                    if (c == g)
                    {
                        Building e = c.GetEdifice(p.map);
                        if (e != null && e.def == hedge) e.Destroy(DestroyMode.Vanish);
                        if (gate != null && Free(p, c)) GenSpawn.Spawn(gate, c, p.map);
                        continue;
                    }
                    if (!R3_Ok(p, m, c)) continue;
                    if (Chance(0.025f)) { Put(p, tree, c.x, c.z); continue; }          // a hedgerow tree
                    if (Chance(0.03f)) continue;                                         // a gap where it died back
                    GenSpawn.Spawn(hedge, c, p.map);
                }
                CellRect inner = f.ContractedBy(3);
                if (inner.Width < 4 || inner.Height < 4) continue;
                int kind = Rand.Range(0, 7);
                if (kind == 0 && Chance(0.3f)) kind = 7;                                // (round 153) the churchyard, now and then
                if (kind == 3 && Chance(0.3f)) kind = 8;                                // (round 160) the country inn, now and then
                if (kind == 8)                                                           // (round 160) the inn in its yard
                {
                    CellRect inn = new CellRect(inner.CenterCell.x - 7, inner.CenterCell.z - 4, 15, 9);
                    CellRect roomI = inner.ContractedBy(1);
                    bool fitsI = inn.minX >= roomI.minX && inn.maxX <= roomI.maxX && inn.minZ >= roomI.minZ && inn.maxZ <= roomI.maxZ;
                    if (fitsI) foreach (IntVec3 c in inn.ExpandedBy(3)) if (!R3_Ok(p, m, c)) { fitsI = false; break; }
                    if (fitsI)
                    {
                        foreach (IntVec3 c in inn.ExpandedBy(3)) p.Floor(c, p.hi);                  // the trodden yard
                        Walls(p, inn, p.main);
                        int part = inn.minX + 9, cz = inn.CenterCell.z;
                        for (int z = inn.minZ + 1; z < inn.maxZ; z++) p.Wall(new IntVec3(part, 0, z));
                        IntVec3 through = new IntVec3(part, 0, cz);
                        Building tw = through.GetEdifice(p.map); if (tw != null) tw.Destroy(DestroyMode.Vanish);
                        p.doors.Add(through);
                        // the front door, on the side toward the field's gate: into the tap room, or on the east into the kitchen
                        IntVec3 fd = side == 0 ? new IntVec3(inn.minX + 5, 0, inn.minZ) : side == 1 ? new IntVec3(inn.minX + 5, 0, inn.maxZ)
                                   : side == 2 ? new IntVec3(inn.minX, 0, cz) : new IntVec3(inn.maxX, 0, cz);
                        Building fw = fd.GetEdifice(p.map); if (fw != null) fw.Destroy(DestroyMode.Vanish);
                        p.doors.Add(fd);
                        // the tap room (west): the casks on their stillage along the back, settles down the walls, the
                        // dartboard by the partition; the kitchen (east): the range, the table, a chair, the armchair by the fire
                        int backZ = side == 0 ? inn.maxZ - 1 : inn.minZ + 1;
                        for (int x = inn.minX + 2; x <= part - 2; x += 2) Most(p, F("TapCasks"), x, backZ, 0.9f);
                        int frontZ = side == 0 ? inn.minZ + 1 : inn.maxZ - 1;
                        if (side >= 2) frontZ = inn.maxZ - 1;
                        foreach (int z in new[] { cz - 1, cz + 1 }) for (int x = inn.minX + 3; x <= part - 3; x += 3) if (z != backZ) Most(p, F("Bench"), x, z, 0.8f);
                        if (side != 2) for (int z = inn.minZ + 2; z <= inn.maxZ - 2; z += 2) Most(p, F("Bench"), inn.minX + 1, z, 0.7f);
                        Put(p, F("Dartboard"), part - 1, frontZ);
                        Put(p, F("KitchenRange"), part + 2, inn.maxZ - 1);
                        Put(p, F("KitchenTable"), part + 3, cz - 1);
                        Put(p, F("BentwoodChair"), part + 4, cz - 1);
                        Put(p, F("Armchair"), part + 4, inn.maxZ - 1);
                        // outside: a bench either side of the door, the trough out in the yard, the sign at the lane gate
                        IntVec3 outD = side == 0 ? IntVec3.South : side == 1 ? IntVec3.North : side == 2 ? IntVec3.West : IntVec3.East;
                        IntVec3 along = side < 2 ? IntVec3.East : IntVec3.North;
                        Put(p, F("Bench"), (fd + outD + along * 2).x, (fd + outD + along * 2).z);
                        Put(p, F("Bench"), (fd + outD - along * 2).x, (fd + outD - along * 2).z);
                        IntVec3 tr = fd + outD * 3 + along * 4;
                        if (R3_Ok(p, m, tr)) Put(p, trough, tr.x, tr.z);
                        IntVec3 sg = g - outD * 2 + along * 2;
                        if (R3_Ok(p, m, sg) && Free(p, sg)) Put(p, F("InnSign"), sg.x, sg.z);
                        continue;
                    }
                    kind = 3;
                }
                if (kind == 4 && Chance(0.35f))                                          // (round 116) the farmhouse, its yard round it
                {
                    CellRect house = new CellRect(inner.CenterCell.x - 6, inner.CenterCell.z - 4, 13, 9);
                    CellRect roomH = inner.ContractedBy(1);
                    bool fitsH = house.minX >= roomH.minX && house.maxX <= roomH.maxX && house.minZ >= roomH.minZ && house.maxZ <= roomH.maxZ;
                    if (fitsH) foreach (IntVec3 c in house.ExpandedBy(2)) if (!R3_Ok(p, m, c)) { fitsH = false; break; }
                    if (fitsH)
                    {
                        foreach (IntVec3 c in house.ExpandedBy(2)) p.Floor(c, p.hi);                // the trodden yard
                        Walls(p, house, p.main);
                        int part = house.minX + 6;
                        for (int z = house.minZ + 1; z < house.maxZ; z++) p.Wall(new IntVec3(part, 0, z));
                        IntVec3 inner2 = new IntVec3(part, 0, house.CenterCell.z);
                        Building pw = inner2.GetEdifice(p.map); if (pw != null) pw.Destroy(DestroyMode.Vanish);
                        p.doors.Add(inner2);
                        // the front door into the kitchen, on the side toward the field's gate
                        IntVec3 fd = side == 0 ? new IntVec3(house.minX + 3, 0, house.minZ) : side == 1 ? new IntVec3(house.minX + 3, 0, house.maxZ)
                                   : side == 2 ? new IntVec3(house.minX, 0, house.CenterCell.z) : new IntVec3(house.minX + 3, 0, house.minZ);
                        Building fw = fd.GetEdifice(p.map); if (fw != null) fw.Destroy(DestroyMode.Vanish);
                        p.doors.Add(fd);
                        // the kitchen (west): the range against the wall, the table laid, a chair; the bedroom (east): two beds
                        Put(p, F("KitchenRange"), house.minX + 1, house.maxZ - 1);
                        Put(p, F("KitchenTable"), house.minX + 3, house.CenterCell.z + 1);
                        Put(p, F("BentwoodChair"), house.minX + 4, house.CenterCell.z + 1);
                        PutBig(p, F("IronBedstead"), new IntVec3(house.maxX - 1, 0, house.maxZ - 2));
                        PutBig(p, F("IronBedstead"), new IntVec3(house.maxX - 3, 0, house.maxZ - 2));
                        // the yard: the washing out, the water butt at the corner
                        IntVec3 wl = new IntVec3(house.maxX + 2, 0, house.minZ + 2);
                        for (int k = 0; k < 3; k++) Put(p, F("WashingLine"), wl.x, wl.z + k);
                        Put(p, F("WaterButt"), house.minX - 1, house.maxZ + 1);
                        continue;
                    }
                }
                if (kind == 4)                                                           // (round 113) a field barn, the hay in it, the wain at its door
                {
                    CellRect barn = new CellRect(inner.CenterCell.x - 4, inner.CenterCell.z - 3, 9, 7);
                    CellRect room = inner.ContractedBy(1);
                    bool fits = barn.minX >= room.minX && barn.maxX <= room.maxX && barn.minZ >= room.minZ && barn.maxZ <= room.maxZ;
                    if (fits) foreach (IntVec3 c in barn.ExpandedBy(1)) if (!R3_Ok(p, m, c)) { fits = false; break; }
                    if (fits)
                    {
                        Walls(p, barn, p.hi);
                        // its doors face the gate's side of the field
                        IntVec3 door = side == 0 ? new IntVec3(barn.CenterCell.x, 0, barn.minZ) : side == 1 ? new IntVec3(barn.CenterCell.x, 0, barn.maxZ)
                                     : side == 2 ? new IntVec3(barn.minX, 0, barn.CenterCell.z) : new IntVec3(barn.maxX, 0, barn.CenterCell.z);
                        Gap(p, door, side < 2, 3);
                        PutBig(p, rick, new IntVec3(barn.minX + 2, 0, barn.maxZ - 2));
                        PutBig(p, rick, new IntVec3(barn.maxX - 2, 0, barn.maxZ - 2));
                        IntVec3 outside = door + (side == 0 ? IntVec3.South : side == 1 ? IntVec3.North : side == 2 ? IntVec3.West : IntVec3.East) * 3 + (side < 2 ? IntVec3.East * 3 : IntVec3.North * 3);
                        if (R3_Ok(p, m, outside)) PutBig(p, F("HayCart"), outside);
                        continue;
                    }
                    kind = 3;
                }
                if (kind == 7)                                                           // (round 153) the churchyard and its chapel
                {
                    CellRect ch = new CellRect(inner.CenterCell.x - 5, inner.CenterCell.z - 3, 11, 7);
                    CellRect roomC = inner.ContractedBy(1);
                    bool fitsC = ch.minX >= roomC.minX && ch.maxX <= roomC.maxX && ch.minZ >= roomC.minZ && ch.maxZ <= roomC.maxZ;
                    if (fitsC) foreach (IntVec3 c in ch.ExpandedBy(2)) if (!R3_Ok(p, m, c)) { fitsC = false; break; }
                    if (fitsC)
                    {
                        foreach (IntVec3 c in ch.ExpandedBy(1)) p.Floor(c, p.hi);                   // the path round it
                        Walls(p, ch, p.main);
                        int cx = ch.CenterCell.x, cz = ch.CenterCell.z;
                        IntVec3 dr = side == 0 ? new IntVec3(cx, 0, ch.minZ) : side == 1 ? new IntVec3(cx, 0, ch.maxZ)
                                   : side == 2 ? new IntVec3(ch.minX, 0, cz) : new IntVec3(ch.maxX, 0, cz);
                        IntVec3 al = side == 0 ? new IntVec3(cx, 0, ch.maxZ - 1) : side == 1 ? new IntVec3(cx, 0, ch.minZ + 1)
                                   : side == 2 ? new IntVec3(ch.maxX - 1, 0, cz) : new IntVec3(ch.minX + 1, 0, cz);
                        Building dw = dr.GetEdifice(p.map); if (dw != null) dw.Destroy(DestroyMode.Vanish);
                        p.doors.Add(dr);
                        Put(p, F("ChapelAltar"), al.x, al.z);
                        // the pews either side of the aisle, between the door and the altar
                        if (side < 2)
                        {
                            int z0c = side == 0 ? ch.minZ + 2 : ch.maxZ - 2, step = side == 0 ? 1 : -1;
                            for (int r = 0; r < 3; r++)
                                for (int o = 2; o <= 4; o++) { Most(p, F("ChapelPew"), cx - o, z0c + r * step, 0.9f); Most(p, F("ChapelPew"), cx + o, z0c + r * step, 0.9f); }
                        }
                        else
                        {
                            int x0c = side == 2 ? ch.minX + 2 : ch.maxX - 2, step = side == 2 ? 1 : -1;
                            for (int r = 0; r < 6; r++)
                                for (int o = 1; o <= 2; o++) { Most(p, F("ChapelPew"), x0c + r * step, cz - o, 0.9f); Most(p, F("ChapelPew"), x0c + r * step, cz + o, 0.9f); }
                        }
                        // the headstones in rows round it, all facing the same way; a lime in a corner
                        CellRect around = ch.ExpandedBy(2);
                        for (int x = inner.minX + 1; x <= inner.maxX - 1; x += 3)
                            for (int z = inner.minZ + 1; z <= inner.maxZ - 1; z += 2)
                            {
                                IntVec3 c = new IntVec3(x, 0, z);
                                if (around.Contains(c) || !R3_Ok(p, m, c)) continue;
                                Most(p, F("Headstone"), x, z, 0.7f);
                            }
                        IntVec3 lt = new IntVec3(inner.maxX, 0, inner.maxZ);
                        if (R3_Ok(p, m, lt) && Free(p, lt)) Put(p, tree, lt.x, lt.z);
                        continue;
                    }
                    kind = 0;
                }
                bool across = Rand.Bool;
                if (kind == 5)                                                           // (round 142) the orchard: apple trees in rows
                {
                    int ox = inner.minX + 1 + Rand.Range(0, 2), oz = inner.minZ + 1 + Rand.Range(0, 2);
                    bool ladder = false;
                    for (int x = ox; x <= inner.maxX - 1; x += 4)
                        for (int z = oz; z <= inner.maxZ - 1; z += 4)
                        {
                            IntVec3 c = new IntVec3(x + ((z - oz) / 4 % 2) * 2, 0, z);        // set in quincunx
                            if (c.x > inner.maxX - 1 || !R3_Ok(p, m, c)) continue;
                            if (Chance(0.9f)) Put(p, F("AppleTree"), c.x, c.z);
                            if (!ladder && Chance(0.12f) && R3_Ok(p, m, c + IntVec3.East)) { Put(p, F("OrchardLadder"), c.x + 1, c.z); ladder = true; }
                        }
                    // the hives inside the gate, set back from it
                    IntVec3 h = g + (side == 0 ? IntVec3.North : side == 1 ? IntVec3.South : side == 2 ? IntVec3.East : IntVec3.West) * 2 + (side < 2 ? IntVec3.West * 2 : IntVec3.South * 2);
                    if (R3_Ok(p, m, h)) Most(p, F("BeeHive"), h.x, h.z, 0.7f);
                }
                else if (kind == 6)                                                      // (round 143) the market garden: beds and paths
                {
                    // beds three wide between paths, across the field or down it; cabbages in most beds, bean canes in one
                    int beanBed = Rand.Range(0, 4), bed = 0;
                    int lo2 = across ? inner.minZ : inner.minX, hi2 = across ? inner.maxZ : inner.maxX;
                    for (int r = lo2; r <= hi2; r += 4, bed++)
                    {
                        for (int s = across ? inner.minX : inner.minZ; s <= (across ? inner.maxX : inner.maxZ); s++)
                        {
                            IntVec3 path = across ? new IntVec3(s, 0, r) : new IntVec3(r, 0, s);
                            if (R3_Ok(p, m, path)) p.Floor(path, p.hi);                          // the path
                            if ((s & 1) == 1) continue;
                            IntVec3 c = across ? new IntVec3(s, 0, r + 2) : new IntVec3(r + 2, 0, s);
                            if (r + 2 > hi2 || !R3_Ok(p, m, c)) continue;
                            if (bed % 4 == beanBed) { if ((s & 3) == 0) Most(p, F("BeanCanes"), c.x, c.z, 0.8f); }
                            else if ((s & 3) == 2) Most(p, F("CabbageRow"), c.x, c.z, 0.7f);
                        }
                    }
                    IntVec3 wb = g + (side == 0 ? IntVec3.North : side == 1 ? IntVec3.South : side == 2 ? IntVec3.East : IntVec3.West) * 2 + (side < 2 ? IntVec3.East * 2 : IntVec3.North * 2);
                    if (R3_Ok(p, m, wb)) Put(p, F("WaterButt"), wb.x, wb.z);
                }
                else if (kind == 0)                                                      // a hay meadow, the ricks standing in it
                {
                    int ricks = Rand.Range(2, 5);
                    for (int k = 0; k < ricks * 6 && ricks > 0; k++)
                    {
                        IntVec3 c = inner.RandomCell;
                        if (!R3_Ok(p, m, c)) continue;
                        PutBig(p, rick, c);
                        if (c.GetEdifice(p.map) != null) ricks--;
                    }
                }
                else if (kind == 1 || kind == 2)                                         // ploughed, or standing corn with its scarecrow
                {
                    int every = kind == 1 ? 3 : 2;
                    TerrainDef furrow = kind == 1 ? p.lo : p.hi;
                    foreach (IntVec3 c in f.ContractedBy(1))
                    {
                        if (((across ? c.z : c.x) - (across ? f.minZ : f.minX)) % every != 0 || R3_Kept(p, m, c)) continue;
                        if (c.GetTerrain(p.map) == p.main) p.Floor(c, furrow);
                    }
                    if (kind == 2) Put(p, crow, f.CenterCell.x, f.CenterCell.z);
                }
                else                                                                     // a pasture: a trough by the gate, a tree for shade
                {
                    IntVec3 t = g + (side == 0 ? IntVec3.North : side == 1 ? IntVec3.South : side == 2 ? IntVec3.East : IntVec3.West) * 2 + (side < 2 ? IntVec3.East * 2 : IntVec3.North * 2);
                    Put(p, trough, t.x, t.z);
                    // (round 123) now and then the pasture's pond, long dry: a hollow of dark silt, reeds round its edge, a
                    // willow leaning out over it from the bank
                    float pr = Mathf.Min(inner.Width, inner.Height) / 4.5f;
                    if (pr >= 2.5f && Chance(0.45f))
                    {
                        pr = Mathf.Min(pr, 6f);
                        Vector3 pc = new Vector3(inner.CenterCell.x + Rand.Range(-inner.Width / 6, inner.Width / 6) + 0.5f, 0f,
                                                 inner.CenterCell.z + Rand.Range(-inner.Height / 6, inner.Height / 6) + 0.5f);
                        float sq = Rand.Range(0.7f, 1f);
                        foreach (IntVec3 c in GenRadial.RadialCellsAround(pc.ToIntVec3(), pr + 1.6f, true))
                        {
                            if (!c.InBounds(p.map) || !R3_Ok(p, m, c)) continue;
                            float dx = (c.x + 0.5f - pc.x), dz = (c.z + 0.5f - pc.z) / sq;
                            float e = Mathf.Sqrt(dx * dx + dz * dz);
                            if (e < pr) p.Floor(c, p.lo);
                            else if (e < pr + 1.5f && Chance(0.4f)) Put(p, F("Reeds"), c.x, c.z);
                        }
                        IntVec3 wl = (pc + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (pr + 2.5f)).ToIntVec3();
                        if (R3_Ok(p, m, wl)) Put(p, F("WillowTree"), wl.x, wl.z);
                    }
                    else
                    {
                        IntVec3 s = inner.RandomCell;
                        if (R3_Ok(p, m, s)) Put(p, tree, s.x, s.z);
                    }
                }
            }
        }

        // THE WATERMILL'S COUNTRY: fields either side of the dry river, willows along its banks and reeds in its bed, the
        // hay cart waiting in the yard, a milestone where the track comes in
        static void R3_MillCountry(PitPlan p, int[] river, int tx, CellRect mill, CellRect house, CellRect gran, int wx, int pondZ)
        {
            bool[] m = R3_Mask(p);
            int lo = int.MaxValue, hi = int.MinValue;
            for (int x = 0; x < p.W; x++)
            {
                lo = Mathf.Min(lo, river[x]); hi = Mathf.Max(hi, river[x]);
                for (int k = -11; k <= 11; k++) { IntVec3 c = new IntVec3(x, 0, river[x] + k); if (c.InBounds(p.map)) m[c.z * p.W + c.x] = true; }
            }
            R3_Keep(p, m, Span(tx - 5, 0, tx + 5, mill.minZ));                                         // the track
            R3_Keep(p, m, Span(wx - 24, mill.minZ - 12, gran.maxX + 4, Mathf.Max(gran.maxZ, pondZ + 32) + 3));   // the mill, the pond, the granary
            R3_Keep(p, m, Span(0, pondZ + 4, wx, pondZ + 24));                                       // the leat
            R3_Keep(p, m, Span(house.minX - 2, house.minZ - 23, house.maxX + 13, house.minZ));       // the miller's garden
            R3_Farmland(p, m, Span(6, 6, p.W - 7, lo - 13), 18, 34);
            R3_Farmland(p, m, Span(6, hi + 13, p.W - 7, p.H - 7), 20, 36);
            ThingDef willow = F("WillowTree"), reeds = F("Reeds");
            for (int x = Rand.Range(3, 9); x < p.W - 3; x += Rand.Range(7, 15))
            {
                Put(p, willow, x, river[x] + 11);
                int x2 = Mathf.Min(p.W - 4, x + Rand.Range(2, 6));
                Put(p, willow, x2, river[x2] - 11);
            }
            for (int x = 3; x < p.W - 3; x++)
            {
                if (Chance(0.18f)) Put(p, reeds, x, river[x] + 7);
                if (Chance(0.18f)) Put(p, reeds, x, river[x] - 7);
            }
            PutBig(p, F("HayCart"), new IntVec3(tx + 7, 0, mill.minZ - 6));
            Put(p, F("Milestone"), tx + 5, 12); Put(p, F("Milestone"), tx - 5, river[tx] - 14);
        }

        // THE CANAL'S COUNTRY: fields either side behind the hedges, willows leaning over the water, reeds at its edges in
        // the pounds, mileposts on the towpath, the hay cart by the stable
        static void R3_CanalCountry(PitPlan p, int cc, int[] locks, int len, CellRect cot, CellRect garden, CellRect stable)
        {
            bool[] m = R3_Mask(p);
            R3_Keep(p, m, Span(cc - 12, 0, cc + 15, p.H - 1));
            R3_Keep(p, m, Span(p.mid.x - 17, p.mid.z - 17, cc, p.mid.z + 16));                       // the side pond and its culvert
            R3_Keep(p, m, Span(garden.minX - 4, cot.minZ - 4, cc, cot.maxZ + 4));                     // the cottage, its garden, its path
            R3_Keep(p, m, stable.ExpandedBy(6));
            R3_Farmland(p, m, Span(6, 6, cc - 14, p.H - 7), 18, 32);
            R3_Farmland(p, m, Span(cc + 17, 6, p.W - 7, p.H - 7), 18, 32);
            ThingDef willow = F("WillowTree"), reeds = F("Reeds");
            int upper = locks[locks.Length - 1] + len;
            for (int z = 4; z < p.H - 4; z++)
            {
                bool inLock = false;
                foreach (int lz in locks) if (z > lz - 7 && z < lz + len + 4) inLock = true;
                if (inLock) continue;
                if (z % 13 == 0 && Chance(0.7f)) Put(p, willow, cc - 12, z);
                if (z % 17 == 5 && Chance(0.7f)) Put(p, willow, cc + (z > upper + 4 ? 13 : 13), z);
                if (Chance(0.16f)) Put(p, reeds, cc + (z > upper + 4 ? 9 : 3), z);
                if (Chance(0.08f)) Put(p, reeds, cc - 3, z);
            }
            Put(p, F("Milestone"), cc - 6, locks[0] - 30); Put(p, F("Milestone"), cc - 6, upper + 30);
            PutBig(p, F("HayCart"), new IntVec3(stable.minX - 5, 0, stable.CenterCell.z));
        }

        // THE ROPEWALK'S COUNTRY: the ropemakers' back gardens behind their cottages, hedged, in rows of beans with a water
        // butt; fields beyond, and south of the works
        static void R3_RopewalkCountry(PitPlan p, int x0, int x1, int cz, int lz)
        {
            bool[] m = R3_Mask(p);
            ThingDef hedge = F("Hedgerow"), gate = F("FieldGate"), beans = F("BeanCanes"), butt = F("WaterButt");
            for (int x = x0 + 20; x < x1 - 15; x += 26)
            {
                CellRect g = Span(x - 7, lz + 12, x + 7, lz + 30);
                foreach (IntVec3 c in g.EdgeCells)
                {
                    if (c.x == g.maxX && c.z == g.minZ + 3) { if (gate != null && Free(p, c)) GenSpawn.Spawn(gate, c, p.map); continue; }
                    if (Free(p, c) && hedge != null) GenSpawn.Spawn(hedge, c, p.map);
                }
                for (int z = g.minZ + 3; z < g.maxZ - 1; z += 3)
                    for (int q = g.minX + 2; q <= g.maxX - 2; q++)
                        if (z < g.minZ + 10) p.Floor(new IntVec3(q, 0, z), p.lo); else Most(p, beans, q, z, 0.7f);
                Put(p, butt, g.minX + 1, g.minZ + 1);
                Most(p, F("Privy"), g.maxX - 2, g.maxZ - 2, 0.6f);
            }
            R3_Keep(p, m, Span(0, cz - 68, p.W - 1, lz + 32));
            R3_Farmland(p, m, Span(6, 6, p.W - 7, cz - 70), 20, 36);
            R3_Farmland(p, m, Span(6, lz + 34, p.W - 7, p.H - 7), 18, 32);
        }

        // THE WEATHER STATION'S HEADLAND: gorse in drifts on the turf, sheepfolds of dry stone, cairns on the tops, the
        // flagstaff by the station house, fence posts along the cliff top and a bench looking out to sea
        static void R3_WeatherCountry(PitPlan p, int cx, int cz, int cliff, int down)
        {
            bool[] m = R3_Mask(p);
            R3_Keep(p, m, Span(cx - 30, cz - down - 4, cx + 38, cz + 54));
            R3_Keep(p, m, Span(cx + 6, cz + 44, cx + 52, p.H - 1));
            ThingDef gorse = F("GorseBush"), cairn = F("Cairn");
            Perlin n = new Perlin(0.06, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            foreach (IntVec3 c in p.map.AllCells)
            {
                if (c.z < cliff + 14 || !R3_Ok(p, m, c)) continue;
                float v = (float)n.GetValue(c.x, 0, c.z);
                if ((v > 0.35f && Chance(0.3f)) || Chance(0.004f)) Put(p, gorse, c.x, c.z);
            }
            // sheepfolds: a ring of dry stone, its gap to the south
            for (int k = 0, made = 0; k < 60 && made < 3; k++)
            {
                IntVec3 at = new IntVec3(Rand.Range(16, p.W - 16), 0, Rand.Range(cliff + 26, p.H - 16));
                bool clear = true;
                foreach (IntVec3 c in GenRadial.RadialCellsAround(at, 9f, true)) if (!c.InBounds(p.map) || R3_Kept(p, m, c) || c.GetEdifice(p.map) != null && c.GetEdifice(p.map).def != gorse) { clear = false; break; }
                if (!clear) continue;
                foreach (IntVec3 c in GenRadial.RadialCellsAround(at, 7.5f, true))
                {
                    Building e = c.GetEdifice(p.map);
                    if (e != null) e.Destroy(DestroyMode.Vanish);
                    if (c.DistanceTo(at) < 6.5f) continue;
                    if (c.z < at.z - 5 && Mathf.Abs(c.x - at.x) <= 1) continue;             // the way in
                    p.Wall(c);
                }
                Put(p, F("WaterTrough"), at.x, at.z + 4);
                R3_Keep(p, m, CellRect.CenteredOn(at, 9));
                made++;
            }
            // cairns on the tops, far from the station
            for (int k = 0, made = 0; k < 40 && made < 3; k++)
            {
                IntVec3 c = new IntVec3(Rand.Range(14, p.W - 14), 0, Rand.Range(p.H * 2 / 3, p.H - 12));
                if (!R3_Ok(p, m, c)) continue;
                Put(p, cairn, c.x, c.z); made++;
            }
            Put(p, F("Flagstaff"), cx - 24, cz + 40);
            // the cliff top: a post every few cells along it, a bench looking out
            bool benched = false;
            for (int x = 6; x < p.W - 6; x += 4)
            {
                int z = cliff - 12;
                while (z < cliff + 14 && (z < 0 || p.Solid(new IntVec3(x, 0, z)))) z++;
                IntVec3 c = new IntVec3(x, 0, z + 2);
                if (!c.InBounds(p.map) || Mathf.Abs(x - cx - 20) < 10) continue;
                Post(p, c);
                if (!benched && Mathf.Abs(x - cx + 40) < 4) { Put(p, F("Bench"), x + 2, z + 4); benched = true; }
            }
        }
    }
}
