using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 15 of the perfect cesspit: the drowned theatre, which was a box dropped on the middle of the layer with
// the hole in the stalls, every cell of the stalls a seat, and nothing round it. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED THEATRE. "Rows and rows of red velvet seats going back and up into the dark, gilt boxes, a painted
        // ceiling of clouds and cherubs, and, at the front, under a great hanging curtain, the stage ... At night the
        // stage is empty but for one light." An opera house, built round the hole:
        //  - the hole is the orchestra pit, the drowned band and its instruments round its rim;
        //  - the stage just beyond it, the great curtain gathered back either side of the proscenium, the footlit boards
        //    (OS_PitFeature_Stage, where a diver performs: PitStage) along its front, the ghost light in the middle (dark
        //    by day, lit at night: PitNightShift), the wings either side with the fly ropes and the costume rails;
        //  - the stalls curving round the pit in a horseshoe, the rows going back and down into the dark, aisles running
        //    out from the pit and one across; the gilt boxes all round the back of the horseshoe, a gold chair in each;
        //  - the foyer beyond, the grand staircase, chandeliers, the box office by the doors (the takings), the interval bar
        //    (ice cream, drink), the cloakroom; and the street it stood on, lamps, and the queue's rope posts;
        //  - behind the stage the dressing rooms along a corridor, and the stage door into the alley.
        static void StageLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int mx = p.mid.x, mz = p.mid.z;
            float ks = Mathf.Clamp((Mathf.Min(p.W, p.H) / 2f - 12f) / 100f, 0.6f, 1.15f);
            Func<int, int> G = delegate(int v) { return Mathf.RoundToInt(v * ks); };
            TerrainDef velvet = p.main, tile = p.hi, dark = p.lo;
            ThingDef seat = F("TheatreSeats"), stage = F("Stage"), curtain = F("StageCurtain"), boxF = F("TheatreBox"),
                ghost = F("GhostLightDark"), office = F("BoxOffice"), bar = F("IntervalBar"), chandelier = F("Chandelier"),
                stair = F("BallroomStair"), cloaks = F("EveningCloaks"), rail = F("CoatRail"), rope = F("RopePost"),
                lamp = F("IronLamppost"), band = F("DrownedBand"), instruments = F("BandInstruments"), chair = F("GoldChair"),
                mirror = F("BarberMirror"), gilt = F("GiltMirror"), settee = F("Settee"), counter = F("Counter");
            int K = Mathf.CeilToInt(p.keep);
            int sz = mz + K + 3;                         // the front of the stage
            Vector3 S = new Vector3(mx + 0.5f, 0f, sz);
            int R = G(58), rMin = 2 * K + 6, outer = R + 6, open = G(26), wing = open + G(14);
            int rMid = (rMin + R) / 2;
            float[] aisles = { -52f, -26f, 0f, 26f, 52f };
            // distance from the stage front's middle, and the angle round from straight down the house (0) to either side
            Func<IntVec3, float> D = delegate(IntVec3 c) { return (new Vector3(c.x + 0.5f, 0f, c.z + 0.5f) - S).magnitude; };
            Func<IntVec3, float> A = delegate(IntVec3 c) { return Mathf.Atan2(c.x + 0.5f - S.x, S.z - (c.z + 0.5f)) * Mathf.Rad2Deg; };
            Func<IntVec3, bool> Aisle = delegate(IntVec3 c)
            {
                float d = D(c), a = A(c);
                for (int i = 0; i < aisles.Length; i++) if (Mathf.Abs(Mathf.DeltaAngle(a, aisles[i])) * Mathf.Deg2Rad * d < 1.3f) return true;
                return false;
            };

            // ---- the house: the stalls in their horseshoe, the boxes round the back of it, its wall
            CellRect house = Span(mx - outer - 1, sz - outer - 1, mx + outer + 1, sz - 1);
            foreach (IntVec3 c in house)
            {
                if (!p.In(c) || p.Middle(c)) continue;
                float d = D(c);
                if (d > outer + 0.5f) continue;
                if (d > outer - 0.5f) { if (!(Aisle(c) && Mathf.Abs(A(c)) < 30f)) p.Wall(c); continue; }   // the house wall, three ways in from the foyer
                if (d > R) { p.Floor(c, velvet); continue; }
                p.Floor(c, Aisle(c) || (d >= rMid && d < rMid + 2) ? tile : d > rMid ? dark : velvet);
            }
            // the proscenium wall either side of the stage opening
            for (int x = mx - outer; x <= mx + outer; x++) if (Mathf.Abs(x - mx) > open) p.Wall(new IntVec3(x, 0, sz - 1));
            // the rows: one in three rings out from the pit, broken by the aisles
            foreach (IntVec3 c in house)
            {
                float d = D(c);
                if (d < rMin || d > R - 1 || (d >= rMid - 1 && d < rMid + 3) || c.z > sz - 3 || Aisle(c)) continue;
                if (Mathf.FloorToInt(d - rMin) % 3 != 0) continue;
                Most(p, seat, c.x, c.z, 0.9f);
            }
            // the boxes: round the back of the horseshoe, each a gilt front and a gold chair behind it, partitions between
            for (float a = -84f; a <= 84f; a += 7f)
            {
                if (Mathf.Abs(a) < 34f) continue;                                    // not over the ways in
                Vector3 dir = new Vector3(Mathf.Sin(a * Mathf.Deg2Rad), 0f, -Mathf.Cos(a * Mathf.Deg2Rad));
                IntVec3 front = (S + dir * (R + 2f)).ToIntVec3(), back = (S + dir * (R + 4f)).ToIntVec3();
                Put(p, boxF, front.x, front.z);
                Most(p, chair, back.x, back.z, 0.8f);
                Vector3 pd = new Vector3(Mathf.Sin((a + 3.5f) * Mathf.Deg2Rad), 0f, -Mathf.Cos((a + 3.5f) * Mathf.Deg2Rad));
                for (float r = R + 1.5f; r < outer - 0.5f; r += 0.7f) { IntVec3 w = (S + pd * r).ToIntVec3(); if (w.z < sz - 1) p.Wall(w); }
            }

            // ---- the orchestra pit: the hole, the drowned band round its near rim
            p.Ring(p.MidV, p.keep + 1.5f, 0, 0f, delegate(IntVec3 q) { if (!p.Solid(q)) p.Floor(q, dark); });
            for (float a = 120f; a <= 240f; a += 20f)
            {
                IntVec3 c = At(p, a, p.keep + 2.5f);
                Put(p, Mathf.RoundToInt(a) % 40 == 0 ? band : instruments, c.x, c.z);
            }

            // ---- the stage, its wings, and the dressing rooms behind
            int stageBack = sz + G(24), backRow = stageBack + G(14);
            CellRect st = Span(mx - wing, sz, mx + wing, stageBack);
            Fill(p, st, tile);
            VWall(p, mx - wing - 1, sz - 1, backRow); VWall(p, mx + wing + 1, sz - 1, backRow);
            HWall(p, mx - wing - 1, mx + wing + 1, stageBack + 1);
            for (int x = mx - open + 4; x <= mx + open - 4; x += 7) Put(p, stage, x, sz + 1);
            Put(p, ghost, mx, sz + 7);
            for (int s = -1; s <= 1; s += 2)
            {
                // the great curtain, gathered back either side of the opening
                for (int k = 0; k < 2; k++) for (int z = sz; z <= sz + 2; z++) Put(p, curtain, mx + s * (open - k), z);
                // the wings: the fly ropes along the side wall, the costume rails
                int wx = mx + s * wing;
                for (int z = sz + 2; z < stageBack; z += 3) Put(p, rope, wx, z);
                for (int z = sz + 4; z < stageBack - 2; z += 5) Most(p, rail, mx + s * (open + 5), z, 0.8f);
                // a wall between the wings and the stage, with ways through
                for (int z = sz + 4; z < stageBack; z++) if ((z - sz) % 8 > 2) p.Wall(new IntVec3(mx + s * (open + 2), 0, z));
            }
            Gap(p, new IntVec3(mx, 0, stageBack + 1), true, 3);
            Gap(p, new IntVec3(mx - wing + 4, 0, stageBack + 1), true, 1);
            Gap(p, new IntVec3(mx + wing - 4, 0, stageBack + 1), true, 1);
            // the corridor, and the dressing rooms along the back
            Fill(p, Span(mx - wing, stageBack + 2, mx + wing, stageBack + 4), dark);
            HWall(p, mx - wing - 1, mx + wing + 1, stageBack + 5);
            HWall(p, mx - wing - 1, mx + wing + 1, backRow);
            for (int x0 = mx - wing; x0 + 6 <= mx + wing + 1; x0 += 7)
            {
                CellRect r = Span(x0, stageBack + 6, mx + wing + 1 - (x0 + 6) >= 4 ? x0 + 5 : mx + wing, backRow - 1);
                Fill(p, r, velvet);
                if (mx + wing + 1 - (x0 + 6) >= 4) VWall(p, x0 + 6, stageBack + 5, backRow);   // (the last room runs to the side wall)
                Gap(p, new IntVec3(x0 + 2, 0, stageBack + 5), true, 1);
                Most(p, mirror, x0 + 1, backRow - 1, 0.85f); Most(p, gilt, x0 + 4, backRow - 1, 0.5f);
                Most(p, rail, x0 + 5, stageBack + 7, 0.6f); Most(p, settee, x0 + 1, stageBack + 7, 0.4f);
            }
            Gap(p, new IntVec3(mx + wing + 1, 0, stageBack + 3), false, 1);     // the stage door

            // ---- the foyer, outside the house wall
            int fTop = sz - outer + G(12), fBot = sz - outer - G(20), fw = G(46);
            CellRect foyer = Span(mx - fw, fBot, mx + fw, fTop);
            foreach (IntVec3 c in foyer)
            {
                if (D(c) <= outer + 0.5f) continue;
                bool edge = c.x == foyer.minX || c.x == foyer.maxX || c.z == foyer.minZ || c.z == foyer.maxZ;
                if (edge) p.Wall(c); else p.Floor(c, tile);
            }
            Gap(p, new IntVec3(mx, 0, fBot), true, 7);
            Gap(p, new IntVec3(mx - fw + G(14), 0, fBot), true, 3);
            Gap(p, new IntVec3(mx + fw - G(14), 0, fBot), true, 3);
            Gap(p, new IntVec3(mx - fw, 0, fBot + 5), false, 3);
            Gap(p, new IntVec3(mx + fw, 0, fBot + 5), false, 3);
            int sb = sz - outer - 2;                                              // just below the house wall
            for (int x = mx - 3; x <= mx + 3; x++) Put(p, stair, x, sb);          // the grand staircase up to the house
            for (int x = mx - fw + 6; x <= mx + fw - 6; x += 10)
                for (int z = fBot + 5; z <= sb - 2; z += 8)
                    if (D(new IntVec3(x, 0, z)) > outer + 2f && Mathf.Abs(x - mx) > 4) Put(p, chandelier, x, z);
            for (int x = mx - fw + 4; x <= mx + fw - 4; x += 8) { Post(p, new IntVec3(x, 0, fBot + 2)); }
            Put(p, office, mx - 6, fBot + 3); Put(p, office, mx + 6, fBot + 3);
            // the interval bar along the west side, the cloakroom along the east
            for (int z = fBot + 8; z <= Mathf.Min(sb, fBot + 8 + G(10)); z += 2) { Put(p, bar, mx - fw + 2, z); Put(p, counter, mx - fw + 4, z); }
            for (int z = fBot + 8; z <= Mathf.Min(sb, fBot + 8 + G(10)); z += 2) { Put(p, z % 4 == 0 ? cloaks : rail, mx + fw - 2, z); Put(p, counter, mx + fw - 4, z); }

            // ---- the street outside, the lamps, the queue's rope posts
            // and the alley behind, by the stage door
            CellRect alley = Span(mx + wing + 2, stageBack - 4, mx + wing + G(14), backRow + 4);
            Fill(p, alley, dark);
            // (round 71) the theatre stands in its town: the high street past the foyer doors, the terraces round about, the
            // back lanes; the queue's rope posts on the pavement
            tTheatre = true;                                                                       // (round 138) the stage stands in theatre-land
            T_Around(p, new List<CellRect> { house, Span(mx - wing - 1, sz - 1, mx + wing + 1, backRow), foyer, alley });
            for (int x = mx - 10; x <= mx - 5; x++) Put(p, rope, x, fBot - 2);
            for (int x = mx + 5; x <= mx + 10; x++) Put(p, rope, x, fBot - 2);

            ClearDoors(p);
            p.Rim(4f);
            Unshut(p);
        }
    }
}
