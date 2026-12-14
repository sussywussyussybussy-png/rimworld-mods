using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 23 of the perfect cesspit: the drowned smithy, which was twelve little walled shops in two rows round
// an empty yard. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED SMITHY. "A village smithy sunk whole: a forge with its fire out and the bellows hanging slack, an anvil
        // on its elm block, a quenching trough, tongs and hammers on the wall, a horseshoe nailed over the door, and on a
        // nail by the forge a bunch of slates with jobs chalked on them." The smithy and the bit of village round it:
        //  - the smithy itself, a big forge hall over the hole: a ring of hearths round it, each a forge with its bellows
        //    and its slates of jobs, an anvil before it (PitSmithy: a diver does a job at the anvil) and a quenching
        //    trough; tool racks round the walls, bar iron along the back; by night every forge is lit (PitNightShift);
        //  - west, the wheelwright's: wheels against the walls, drays in for mending;
        //  - east, the farrier's shoeing shed: stalls, hay, a trough, the shoeing anvil;
        //  - across the lane to the south, the ironmonger's (racks of bar iron, taken down: steel) and the smith's cottage;
        //  - north, the green, its apple trees, the milestone.
        static void SmithyLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int mx = p.mid.x, mz = p.mid.z;
            ThingDef anvil = F(PitSmithy.AnvilDef), forge = F("Forge"), bellows = F("Bellows"), trough = F("QuenchTrough"), rack = F("ToolRack"),
                stock = F("IronStock"), wheels = F("CartWheels"), slates = F("JobSlates"), dray = F("Dray"), hay = F("HayBales"),
                water = F("WaterTrough"), counter = F("Counter"), table = F("FarmTable"), chair = F("BentwoodChair"), dresser = F("FarmDresser"),
                stove = F("Stove"), tree = F("AppleTree"), gate = F("FieldGate"), mile = F("Milestone"), lamp = F("IronLamppost");
            int k = Mathf.CeilToInt(p.keep), sh = k + 14;
            CellRect S = Span(mx - sh, mz - sh, mx + sh, mz + sh);
            // the paved yard round the smithy, the lane south of it
            foreach (IntVec3 c in S.ExpandedBy(5)) if (p.In(c)) p.Floor(c, p.hi);
            int l0 = S.minZ - 11, l1 = S.minZ - 6;
            for (int z = l0; z <= l1; z++) for (int x = mx - sh - 48; x <= mx + sh + 48; x++) { IntVec3 c = new IntVec3(x, 0, z); if (p.In(c)) p.Floor(c, p.hi); }

            // ---- the forge hall
            Walls(p, S, p.main);
            Gap(p, new IntVec3(mx, 0, S.minZ), true, 7);
            Gap(p, new IntVec3(S.minX, 0, mz), false, 3); Gap(p, new IntVec3(S.maxX, 0, mz), false, 3);
            p.Ring(p.MidV, p.keep + 1.5f, 0, 0f, delegate(IntVec3 q) { if (!p.Solid(q)) p.Floor(q, p.lo); });
            for (float a = 22.5f; a < 360f; a += 45f)
            {
                IntVec3 f = At(p, a, p.keep + 4f);
                if (Mathf.Abs(f.x - mx) <= 3 && f.z < mz) continue;                      // not across the doors
                Put(p, forge, f.x, f.z);
                IntVec3 bl = At(p, a + 11f, p.keep + 4f); Put(p, bellows, bl.x, bl.z);
                IntVec3 sl = At(p, a - 11f, p.keep + 4f); Put(p, slates, sl.x, sl.z);
                IntVec3 an = At(p, a, p.keep + 8f); Put(p, anvil, an.x, an.z);
                IntVec3 tr = At(p, a + 9f, p.keep + 9f); Put(p, trough, tr.x, tr.z);
            }
            for (int x = S.minX + 2; x <= S.maxX - 2; x += 3) { Most(p, stock, x, S.maxZ - 1, 0.6f); }
            for (int z = S.minZ + 3; z <= S.maxZ - 3; z += 3) { if (Mathf.Abs(z - mz) > 2) { Put(p, rack, S.minX + 1, z); Put(p, rack, S.maxX - 1, z); } }

            // ---- the wheelwright's, west
            CellRect W = Span(S.minX - 36, mz - 13, S.minX - 7, mz + 13);
            Walls(p, W, p.main);
            Gap(p, new IntVec3(W.maxX, 0, mz), false, 3); Gap(p, new IntVec3(W.CenterCell.x, 0, W.minZ), true, 5);
            for (int x = W.minX + 2; x <= W.maxX - 2; x += 3) { Most(p, wheels, x, W.maxZ - 1, 0.85f); Most(p, wheels, x, W.minZ + 1, 0.5f); }
            for (int z = W.minZ + 3; z <= W.maxZ - 3; z += 3) Most(p, wheels, W.minX + 1, z, 0.85f);
            Put(p, dray, W.CenterCell.x - 5, mz + 2); Put(p, dray, W.CenterCell.x + 6, mz - 3);
            Put(p, rack, W.maxX - 1, mz + 5); Put(p, rack, W.maxX - 1, mz - 5);
            for (int x = W.minX + 6; x <= W.maxX - 6; x += 8) Most(p, stock, x, mz + 8, 0.5f);
            for (int z = W.minZ - 4; z < l1; z++) for (int x = W.CenterCell.x - 2; x <= W.CenterCell.x + 2; x++) { IntVec3 c = new IntVec3(x, 0, z); if (p.In(c) && !W.Contains(c)) p.Floor(c, p.hi); }
            for (int x = W.maxX + 1; x < S.minX; x++) for (int dz = -1; dz <= 1; dz++) p.Floor(new IntVec3(x, 0, mz + dz), p.hi);

            // ---- the farrier's shoeing shed, east
            CellRect E = Span(S.maxX + 7, mz - 13, S.maxX + 36, mz + 13);
            Walls(p, E, p.lo);
            Gap(p, new IntVec3(E.minX, 0, mz), false, 3); Gap(p, new IntVec3(E.CenterCell.x, 0, E.minZ), true, 5);
            for (int x = E.minX + 6; x <= E.maxX - 1; x += 6)
                for (int z = E.maxZ - 1; z >= E.maxZ - 6; z--) p.Wall(new IntVec3(x, 0, z));            // the stalls along the back
            for (int x = E.minX + 3; x <= E.maxX - 2; x += 6) { Most(p, hay, x, E.maxZ - 1, 0.85f); Most(p, water, x + 1, E.maxZ - 1, 0.6f); }
            Put(p, anvil, E.CenterCell.x, mz - 2); Put(p, trough, E.CenterCell.x + 2, mz - 2); Put(p, forge, E.maxX - 2, mz - 5);
            Put(p, rack, E.maxX - 1, mz); Put(p, slates, E.maxX - 1, mz - 2);
            for (int z = E.minZ - 4; z < l1; z++) for (int x = E.CenterCell.x - 2; x <= E.CenterCell.x + 2; x++) { IntVec3 c = new IntVec3(x, 0, z); if (p.In(c) && !E.Contains(c)) p.Floor(c, p.hi); }
            for (int x = S.maxX + 1; x < E.minX; x++) for (int dz = -1; dz <= 1; dz++) p.Floor(new IntVec3(x, 0, mz + dz), p.hi);

            // ---- across the lane: the ironmonger's and the smith's cottage
            CellRect I = Span(mx - 46, l0 - 24, mx - 5, l0 - 2), C = Span(mx + 5, l0 - 20, mx + 34, l0 - 2);
            Walls(p, I, p.main); Walls(p, C, p.main);
            Gap(p, new IntVec3(I.CenterCell.x, 0, I.maxZ), true, 3); Gap(p, new IntVec3(C.CenterCell.x, 0, C.maxZ), true, 3);
            for (int x = I.minX + 3; x <= I.maxX - 3; x++) if (Mathf.Abs(x - I.CenterCell.x) > 2) Put(p, counter, x, I.maxZ - 4);
            for (int x = I.minX + 3; x <= I.maxX - 3; x += 4)
                for (int z = I.minZ + 2; z <= I.maxZ - 8; z++) { if (z == I.minZ + 9) continue; Most(p, stock, x, z, 0.45f); }
            for (int x = I.minX + 1; x <= I.maxX - 1; x += 3) Most(p, rack, x, I.minZ + 1, 0.7f);
            Put(p, table, C.CenterCell.x, C.CenterCell.z); Put(p, chair, C.CenterCell.x - 1, C.CenterCell.z); Put(p, chair, C.CenterCell.x + 1, C.CenterCell.z);
            Put(p, dresser, C.minX + 2, C.minZ + 1); Put(p, stove, C.maxX - 2, C.minZ + 1);
            VWall(p, C.CenterCell.x + 6, C.minZ, C.maxZ); Gap(p, new IntVec3(C.CenterCell.x + 6, 0, C.CenterCell.z + 3), false, 1);
            Put(p, dresser, C.maxX - 2, C.maxZ - 2);

            // more cottages down the lane, where the layer has room for them
            foreach (int cx0 in new[] { mx - 80, mx + 58 })
            {
                CellRect h = Span(cx0, l0 - 18, cx0 + 22, l0 - 3);
                bool fits = true;
                foreach (IntVec3 c in h.ExpandedBy(4)) if (!p.In(c)) { fits = false; break; }
                if (!fits || h.Overlaps(I) || h.Overlaps(C)) continue;
                Walls(p, h, p.main);
                VWall(p, h.CenterCell.x, h.minZ, h.maxZ); Gap(p, new IntVec3(h.CenterCell.x, 0, h.CenterCell.z), false, 1);
                Gap(p, new IntVec3(h.minX + 5, 0, h.maxZ), true, 1);
                Put(p, table, h.minX + 5, h.CenterCell.z); Put(p, chair, h.minX + 4, h.CenterCell.z); Put(p, chair, h.minX + 6, h.CenterCell.z);
                Put(p, stove, h.minX + 2, h.minZ + 1); Put(p, dresser, h.maxX - 2, h.minZ + 1); Put(p, dresser, h.maxX - 4, h.maxZ - 1);
                for (int x = h.minX; x <= h.maxX; x++) p.Floor(new IntVec3(x, 0, h.maxZ + 1), p.hi);
            }

            // ---- the green north, the lane's lamps and milestone
            for (int i = 0; i < 26; i++)
            {
                IntVec3 c = new IntVec3(Rand.Range(mx - sh - 30, mx + sh + 30), 0, Rand.Range(S.maxZ + 8, S.maxZ + 34));
                Put(p, tree, c.x, c.z);
            }
            for (int x = mx - sh - 22; x <= mx + sh + 22; x += 4) if (Mathf.Abs(x - mx) > 6) Most(p, gate, x, S.maxZ + 6, 0.5f);
            for (int x = mx - sh - 44; x <= mx + sh + 44; x += 14) Most(p, lamp, x, l1 + 1, 0.85f);
            Put(p, mile, mx - sh - 46, l0 + 2); Put(p, mile, mx + sh + 46, l0 + 2);

            // (round 84) the village stands in its country: the lane runs on out of the village both ways, and round about
            // are the hedged fields the smith's horses came in from
            for (int z = l0; z <= l1; z++) for (int x = 1; x < p.W - 1; x++) { IntVec3 c = new IntVec3(x, 0, z); if (p.In(c) && c.GetEdifice(p.map) == null) p.Floor(c, p.hi); }
            V_Around(p, new List<CellRect> { S.ExpandedBy(5), W, E, I, C, Span(mx - 80, l0 - 18, mx + 80, l0 - 3), Span(mx - sh - 30, S.maxZ + 6, mx + sh + 30, S.maxZ + 34) },
                new List<CellRect> { Span(1, l0, p.W - 2, l1) });
            // (round 442) the village and its fields were still a sixth bare: on the paving of the yard and the lane near
            // the smithy, heaps of clinker and hammer scale swept out of the hearths; out in the fields, shoes cast by the
            // smith's horses on the way in, in the poached mud by the hoofprints. Not inside a building, clear of the middle
            // and anything standing
            ThingDef clinkerDef = F("ClinkerHeaps"), shoesDef = F("CastShoes");
            CellRect nearS = S.ExpandedBy(22), inS = S.ExpandedBy(2);
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f) || inS.Contains(c) || W.Contains(c) || E.Contains(c) || I.Contains(c) || C.Contains(c)) continue;
                    if (Span(mx - 81, l0 - 19, mx - 57, l0 - 2).Contains(c) || Span(mx + 57, l0 - 19, mx + 81, l0 - 2).Contains(c)) continue;     // the lane cottages
                    TerrainDef under = c.GetTerrain(p.map);
                    ThingDef what = null;
                    if (under == p.hi) { if (nearS.Contains(c) && Chance(0.45f)) what = clinkerDef; }
                    else if (Chance(0.26f)) what = shoesDef;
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
            p.Rim(4f);
            Unshut(p);
            // (round 481) still a twelfth bare, mostly the open ground either side of the wheelwright's and the shoeing
            // shed and the paving by them: there, iron cart tyres lying where they were dropped and the round tyring plate
            // they were shrunk on; in the fields and the rough ground, nettles and docks where the horses were tied; and on
            // the green north of the smithy a quoits pitch or two, the pin and the thrown shoes. After the rim and the
            // unshutting, so neither moves; not in a building, clear of the middle and anything standing
            ThingDef tyresDef = F("TyreHoops"), nettleDef = F("NettleBeds"), quoitsDef = F("QuoitsPitch");
            CellRect green = Span(mx - sh - 30, S.maxZ + 8, mx + sh + 30, S.maxZ + 34);
            CellRect byW = W.ExpandedBy(14), byE = E.ExpandedBy(14);
            for (int z = 9; z < p.H - 8; z += 5)
                for (int x = 9; x < p.W - 8; x += 5)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f) || inS.Contains(c) || W.ExpandedBy(1).Contains(c) || E.ExpandedBy(1).Contains(c) || I.ExpandedBy(1).Contains(c) || C.ExpandedBy(1).Contains(c)) continue;
                    if (Span(mx - 81, l0 - 19, mx - 57, l0 - 2).Contains(c) || Span(mx + 57, l0 - 19, mx + 81, l0 - 2).Contains(c)) continue;     // the lane cottages
                    TerrainDef under = c.GetTerrain(p.map);
                    ThingDef what = null;
                    if (under == p.hi) { if ((byW.Contains(c) || byE.Contains(c)) && Chance(0.5f)) what = tyresDef; }
                    else if (green.Contains(c)) { if (Chance(0.14f)) what = quoitsDef; }
                    else if (Chance(0.12f)) what = nettleDef;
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
            // (round 531) still a twentieth bare: the commons either side of the village, between the fields and the
            // buildings, too far out for the clinker, the shoes, the tyres or the nettles. On the trodden ground there,
            // the charcoal burners' clamps that made the smith's fuel, turf mounds with smoke holes; on the grass, cow
            // parsley along the field edges and the lane. Wherever nothing stands within six cells
            ThingDef clampDef = F("CharcoalClamp"), parsleyDef = F("CowParsley");
            for (int z = 6; clampDef != null && parsleyDef != null && z < p.H - 6; z += 4)
                for (int x = 6; x < p.W - 6; x += 4)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f) || inS.Contains(c) || W.ExpandedBy(1).Contains(c) || E.ExpandedBy(1).Contains(c) || I.ExpandedBy(1).Contains(c) || C.ExpandedBy(1).Contains(c)) continue;
                    if (Span(mx - 81, l0 - 19, mx - 57, l0 - 2).Contains(c) || Span(mx + 57, l0 - 19, mx + 81, l0 - 2).Contains(c)) continue;     // the lane cottages
                    if (H_Near(p, c, 6) > 0 || !Chance(0.7f)) continue;
                    ThingDef what = c.GetTerrain(p.map) == p.hi ? clampDef : parsleyDef;
                    if (!G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }
    }
}
