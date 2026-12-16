using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Noise;

// THE GRAND INTERIORS (agent F's round): the sponge cathedral, the salt cathedral, the bone choir, the drowned garden and
// the glass garden, each laid out as its description says and none of them the old Nave (a box with two colonnades):
//  - the sponge cathedral has no walls at all: its church is drawn by the sponges themselves, standing in rows in the
//    plan of a cross on the dark silt, a ring at the crossing, chapels and an apse of sponges;
//  - the salt cathedral is cut out of the rock: a cross-shaped nave carved into a mountain of salt, saints in niches,
//    a window let into the floor with the light coming up through it, an altar of salt in the apse, old workings beyond;
//  - the bone choir is a choir: banks of stalls of bone stepping up either side of an aisle, a screen of white stone
//    behind them, great ribs vaulting over, the bone organ and the choirmaster's lectern at the head;
//  - the drowned garden is a walled formal garden gone under: walks, a pond round the hole, parterres and a sundial,
//    a topiary lawn, a wilderness with a gazebo, a kitchen garden with the gardener's shed, a pergola, urns, benches;
//  - the glass garden is laid out as one great glass flower: eight petal beds of glass flowers round a heart of bell
//    jars, a ring walk hung with glass chimes, the old glasshouses fallen at the corners.
// A partial of PitLayouts (LayBase finds <Key>Layout by name). Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // ---------------------------------------------------------------- helpers (F_)
        // a direction by compass angle, worked out here rather than by FromAngleFlat, so which half of a ring is meant is plain: 0 east, 90 north
        static Vector3 F_Dir(float deg) { float r = deg * Mathf.Deg2Rad; return new Vector3(Mathf.Cos(r), 0f, Mathf.Sin(r)); }
        static float F_Dot(Vector3 a, Vector3 b) { return a.x * b.x + a.y * b.y + a.z * b.z; }
        static IntVec3 F_C(PitPlan p, int dx, int dz) { return new IntVec3(p.mid.x + dx, 0, p.mid.z + dz); }
        static void F_Carve(PitPlan p, CellRect r, TerrainDef t)
        {
            foreach (IntVec3 c in r) if (c.InBounds(p.map) && p.In(c)) { p.Clear(c); if (t != null) p.Floor(c, t); }
        }
        static void F_CarveDisc(PitPlan p, Vector3 v, float r, TerrainDef t)
        {
            p.Disc(v, r, delegate(IntVec3 c) { if (p.In(c)) { p.Clear(c); if (t != null) p.Floor(c, t); } });
        }
        static void F_Floor(PitPlan p, IntVec3 c, TerrainDef t) { if (t != null && c.InBounds(p.map) && !p.Middle(c) && !p.Solid(c)) p.Floor(c, t); }

        // ---------------------------------------------------------------- THE SPONGE CATHEDRAL
        // "Glass sponges as tall as a person stand in rows like the pillars of a church, pale and see-through, and the
        // water moving through them hums." No wall anywhere: the church is the sponges. On the dark silt they stand in
        // rows in the plan of a cross: the long nave running west from the hole, the short chancel east of it ending in
        // a half round apse, the two transept arms north and south, each arm with its inner arcade and its outer aisle
        // wall of sponges and a path of pale glass sand down the middle. At the crossing, round the hole, a ring of them
        // open to the four arms; little chapels of sponges in half rounds off the aisles; at the west end the great door
        // between two spurs of rock. Here and there one has come down and lies on its side. Outside the cross the dark,
        // with wild sponges standing about in twos and threes, and boulders.
        static void SpongesLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            foreach (IntVec3 c in p.map.AllCells) if (c.GetTerrain(p.map) == p.hi) p.Floor(c, p.main);     // the pale sand only where the church is
            ThingDef sp = F("GlassSponge"), fallen = F("FallenSponge");
            int mx = p.mid.x, mz = p.mid.z;
            int west = (int)(p.Reach * 0.92f), east = (int)(p.Reach * 0.5f), arm = (int)(p.Reach * 0.5f);
            Action<int, int> pillar = delegate(int x, int z)
            {
                if (Chance(0.05f)) { Put(p, fallen, x, z + (Chance(0.5f) ? 1 : -1)); return; }
                Most(p, sp, x, z, 0.96f);
            };
            // the pale sand down the middle of each arm, the floor of the crossing
            Fill(p, Span(mx - west, mz - 5, mx + east, mz + 5), p.hi);
            Fill(p, Span(mx - 5, mz - arm, mx + 5, mz + arm), p.hi);
            p.Disc(p.MidV, 17f, delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, p.hi); });
            // the chapels off the nave: where they open, the aisle wall has a gap
            List<int> chapels = new List<int>();
            for (int u = -west + 14; u < -24; u += 22) chapels.Add(u);
            // the nave and the chancel
            for (int u = -west; u <= east; u += 3)
            {
                if (Mathf.Abs(u) < 20) continue;
                pillar(mx + u, mz + 8); pillar(mx + u, mz - 8);
                bool chapel = false;
                foreach (int ch in chapels) if (Mathf.Abs(u - ch) <= 4) chapel = true;
                if (!chapel) { pillar(mx + u, mz + 16); pillar(mx + u, mz - 16); }
            }
            // the transepts, closed at their ends
            for (int v = -arm; v <= arm; v += 3)
            {
                if (Mathf.Abs(v) < 20) continue;
                pillar(mx + 8, mz + v); pillar(mx - 8, mz + v); pillar(mx + 16, mz + v); pillar(mx - 16, mz + v);
            }
            for (int x = -16; x <= 16; x += 3) if (Mathf.Abs(x) > 3) { pillar(mx + x, mz + arm + 2); pillar(mx + x, mz - arm - 2); }
            // the crossing: a ring round the hole, open to the four arms
            for (float a = 0f; a < 360f; a += 9f)
            {
                if (Mathf.Abs(Mathf.DeltaAngle(a, Mathf.Round(a / 90f) * 90f)) < 26f) continue;
                IntVec3 c = At(p, a, 19f); pillar(c.x, c.z);
            }
            // the chapels: a half round of sponges standing out from each gap in the aisle wall, one sponge in the middle
            foreach (int ch in chapels)
                foreach (int s in new[] { -1, 1 })
                {
                    Vector3 o = new Vector3(mx + ch + 0.5f, 0f, mz + s * 17 + 0.5f);
                    for (float a = 0f; a < 360f; a += 24f)
                    {
                        Vector3 d = F_Dir(a);
                        if (d.z * s < 0.05f) continue;
                        IntVec3 c = (o + d * 6.5f).ToIntVec3(); pillar(c.x, c.z);
                    }
                    p.Disc(o + new Vector3(0f, 0f, s * 2.5f), 3.5f, delegate(IntVec3 c) { F_Floor(p, c, p.hi); });
                    Put(p, sp, mx + ch, mz + s * 21);
                }
            // the apse at the east end of the chancel: two half rounds of sponges, a knot of them where the altar would be
            Vector3 apse = new Vector3(mx + east + 0.5f, 0f, mz + 0.5f);
            p.Disc(apse, 15f, delegate(IntVec3 c) { if (c.x >= apse.x - 1f) F_Floor(p, c, p.hi); });
            for (float a = -90f; a <= 90f; a += 7f) { IntVec3 c = (apse + F_Dir(a) * 16f).ToIntVec3(); pillar(c.x, c.z); }
            for (float a = -70f; a <= 70f; a += 14f) { IntVec3 c = (apse + F_Dir(a) * 9.5f).ToIntVec3(); pillar(c.x, c.z); }
            IntVec3 heart = (apse + new Vector3(6f, 0f, 0f)).ToIntVec3();
            for (int k = 0; k < 6; k++) { IntVec3 c = (p.V(heart) + Vector3Utility.FromAngleFlat(k * 60f) * 2f).ToIntVec3(); Put(p, sp, c.x, c.z); }
            Put(p, sp, heart.x, heart.z);
            // the west door: two spurs of rock and the way in between
            foreach (int s in new[] { -1, 1 })
                for (int k = 0; k < 6; k++) p.Disc(new Vector3(mx - west - 2 - k * 1.2f, 0f, mz + s * (12 + k * 0.6f)), 2.6f - k * 0.3f, delegate(IntVec3 c) { p.Rock(c); });
            // outside the cross: wild sponges in twos and threes, a few fallen, and boulders
            for (int k = 0; k < 60; k++)
            {
                IntVec3 at = new IntVec3(Rand.Range(8, p.W - 8), 0, Rand.Range(8, p.H - 8));
                if (F_InCross(p, at, west, east, arm)) continue;
                int n = Rand.Range(1, 4);
                for (int i = 0; i < n; i++) Put(p, Chance(0.12f) ? fallen : sp, at.x + Rand.Range(-2, 3), at.z + Rand.Range(-2, 3));
            }
            for (int k = 0; k < 16; k++)
            {
                IntVec3 at = new IntVec3(Rand.Range(10, p.W - 10), 0, Rand.Range(10, p.H - 10));
                if (F_InCross(p, at, west + 4, east + 4, arm + 4)) continue;
                p.Disc(p.V(at), Rand.Range(1.5f, 3.5f), delegate(IntVec3 c) { p.Rock(c); });
            }
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            // (round 183) the divers who treat it as a church: an offering in front of the sponge in each chapel, and their
            // cairns either side of the way in at the west door
            ThingDef votive = F("VotiveOffering"), cairn = F("PilgrimCairn");
            foreach (int ch in chapels)
                foreach (int s in new[] { -1, 1 })
                {
                    IntVec3 c = new IntVec3(mx + ch, 0, mz + s * 19);
                    if (Chance(0.75f) && Free(p, c) && G_Joined(p, c, 60)) Put(p, votive, c.x, c.z);
                }
            foreach (int s in new[] { -1, 1 })
            {
                foreach (int back in new[] { 9, 6, 3 })
                {
                    IntVec3 c = new IntVec3(mx - west - back, 0, mz + s * 7);
                    if (c.InBounds(p.map) && G_Room(p, cairn, c, 1) && G_Joined(p, c, 60)) { Put(p, cairn, c.x, c.z); break; }
                }
            }
            // (round 361) the dark outside the cross was bare: beds of brittle stars on the silt, packed disc to disc with
            // their arms up in the current for what drifts down out of the church, one or two beds to a patch; never in
            // the cross, never crowding a sponge
            ThingDef brittle = F("BrittleStarBed");
            for (int z = 10; brittle != null && z < p.H - 10; z += 10)
                for (int x = 10; x < p.W - 10; x += 10)
                {
                    if (!Chance(0.55f)) continue;
                    IntVec3 at0 = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    int nb = Chance(0.35f) ? 2 : 1;
                    for (int b = 0; b < nb; b++)
                    {
                        IntVec3 c = b == 0 ? at0 : at0 + new IntVec3(Rand.RangeInclusive(-3, 3), 0, Rand.RangeInclusive(-3, 3));
                        if (!p.In(c) || p.Middle(c) || p.Solid(c) || F_InCross(p, c, west + 3, east + 3, arm + 3)) continue;
                        bool ok = true;
                        for (int dx = -2; dx <= 2 && ok; dx++)
                            for (int dz = -2; dz <= 2 && ok; dz++)
                            {
                                IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                                if (!q.InBounds(p.map)) { ok = false; continue; }
                                Building ed = q.GetEdifice(p.map);
                                if (ed != null && ed.def != brittle) ok = false;
                                if (ed != null && ed.def == brittle && Mathf.Abs(dx) <= 1 && Mathf.Abs(dz) <= 1) ok = false;
                            }
                        if (!ok || !G_Room(p, brittle, c, 0) || !G_Joined(p, c, 60)) continue;
                        Put(p, brittle, c.x, c.z);
                    }
                }
            // (round 438) the dark outside the church was still a fifth bare silt: drifts of the glass needles the dead
            // sponges fall apart into, and here and there one of the fallen flower baskets with its two shrimp shut in;
            // never in the cross or the crossing, clear of the middle and of anything standing
            ThingDef matsDef = F("SpiculeMats"), basketsDef = F("WeddingBaskets");
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f) || F_InCross(p, c, west + 3, east + 3, arm + 3)) continue;
                    TerrainDef under = c.GetTerrain(p.map);
                    if (under == p.hi) continue;
                    ThingDef what = null;
                    float roll = Rand.Value;
                    if (roll < 0.11f) what = basketsDef;
                    else if (roll < 0.47f) what = matsDef;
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
            // (round 506) the strip just outside the aisle walls, inside the band the round above kept clear, was bare: young
            // glass sponges sprouting there in the current that comes through the walls, knee-high, a clump of three or four
            // (0.45). Never on the pale sand, never within 3 of the walls' outer row, never beside a thing down
            ThingDef saplingD = F("SpongeSaplings");
            for (int z = 9; saplingD != null && z < p.H - 9; z += 5)
                for (int x = 9; x < p.W - 9; x += 5)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 1.5f) || !F_InCross(p, c, west + 3, east + 3, arm + 3)) continue;
                    int ox = Mathf.Abs(c.x - mx), oz = Mathf.Abs(c.z - mz);
                    bool nave = c.x - mx >= -west - 4 && c.x - mx <= east + 18 && oz <= 30, trans = ox <= 22 && oz <= arm + 6;
                    if (nave && oz <= 19 && !(ox > 19 && oz > 19)) continue;          // the aisles and the nave itself
                    if (trans && ox <= 19 && oz <= arm + 4) continue;                 // the transepts and their end walls
                    if (c.GetTerrain(p.map) == p.hi || !Chance(0.45f)) continue;
                    bool ok = true;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, saplingD, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, saplingD, c.x, c.z);
                }
            // (round 536) the church itself was the barest of it: down the nave, either side of the way up it, the pews the
            // divers who keep it have laid, low benches of flat stones stacked dry, in rows facing the apse; on the crossing
            // round the hole, rosettes of shells pressed into the pale sand like a rose window laid on the floor, with coins
            // in them for luck; and in the dark outside, where nothing lay within five cells, glass rope sponges standing up
            // on their twisted ropes of spicules. All flat or low: the church stays open
            ThingDef pewD = F("StonePews"), roseD = F("ShellRose"), ropeD = F("GlassRopeSponges");
            for (int u = -west + 4; pewD != null && u <= -23; u += 4)
                foreach (int s in new[] { -1, 1 })
                {
                    IntVec3 c = new IntVec3(mx + u, 0, mz + s * 3);
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || c.GetTerrain(p.map) != p.hi) continue;
                    if (!Chance(0.85f) || !G_Room(p, pewD, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, pewD, c.x, c.z);
                }
            for (int ring = 0; roseD != null && ring < 2; ring++)
            {
                float rad = ring == 0 ? 12.5f : 15.5f, step = ring == 0 ? 30f : 22.5f, off = ring == 0 ? 15f : 11.25f;
                for (float a = off; a < 360f; a += step)
                {
                    if (Mathf.Abs(Mathf.DeltaAngle(a, Mathf.Round(a / 90f) * 90f)) < 12f) continue;      // the ways up the four arms stay clear
                    IntVec3 c = At(p, a, rad);
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || c.InHorDistOf(p.mid, p.keep + 3f)) continue;
                    if (H_Near(p, c, 2) > 0 || !G_Room(p, roseD, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, roseD, c.x, c.z);
                }
            }
            for (int z = 6; ropeD != null && z < p.H - 6; z += 4)
                for (int x = 6; x < p.W - 6; x += 4)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f) || F_InCross(p, c, west + 3, east + 3, arm + 3) || c.GetTerrain(p.map) == p.hi) continue;
                    if (H_Near(p, c, 5) > 0 || !Chance(0.7f) || !G_Room(p, ropeD, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, ropeD, c.x, c.z);
                }
        }
        static bool F_InCross(PitPlan p, IntVec3 c, int west, int east, int arm)
        {
            int dx = c.x - p.mid.x, dz = c.z - p.mid.z;
            if (dx >= -west - 4 && dx <= east + 18 && Mathf.Abs(dz) <= 30) return true;
            if (Mathf.Abs(dx) <= 22 && Mathf.Abs(dz) <= arm + 6) return true;
            return false;
        }

        // ---------------------------------------------------------------- THE SALT CATHEDRAL
        // "A nave cut out of a mountain of rock salt, white and rose, so high the roof is lost; pillars of salt in rows
        // down it, some of them worn into the shapes of people, and a light coming up through the floor as if through a
        // window." Everything is the mountain (the rock) but what was cut out of it:
        //  - the nave, north and south through the hole, with its aisles; two rows of salt pillars (PitSalt's: they are
        //    chipped, and they speak) down the middle, and great columns left standing in the rock between nave and aisle;
        //  - the transepts east and west, ending in round chapels where the pillars stand together like people talking;
        //  - niches cut in the aisle walls, each with one pillar standing in it like a saint;
        //  - the window in the floor: a rose of salt-glass at the crossing round the hole, its tracery dark brine, and
        //    tall lancets of it down the middle of the nave, the light coming up through them;
        //  - the apse at the north end, steps up to the altar cut out of the salt, pillars round it in a half ring;
        //  - at the south end the narthex, and old workings: galleries wandering off into the salt from the transepts.
        static void SaltLayout(PitPlan p)
        {
            p.ownExtras = true;
            foreach (IntVec3 c in p.map.AllCells) { p.Floor(c, p.main); if (p.In(c)) p.Rock(c); }
            ThingDef pillar = F(PitSalt.Pillar);
            int mx = p.mid.x, mz = p.mid.z;
            int south = (int)(p.Reach * 0.85f), north = (int)(p.Reach * 0.62f), tr = (int)(p.Reach * 0.48f);
            // the cut
            F_Carve(p, Span(mx - 18, mz - south, mx + 18, mz + north), p.main);
            F_CarveDisc(p, new Vector3(mx + 0.5f, 0f, mz + north + 0.5f), 18.5f, p.main);
            F_Carve(p, Span(mx - tr, mz - 13, mx + tr, mz + 13), p.main);
            F_CarveDisc(p, p.MidV, 24f, p.main);
            F_Carve(p, Span(mx - 28, mz - south - 12, mx + 28, mz - south), p.main);          // the narthex
            foreach (int s in new[] { -1, 1 }) F_CarveDisc(p, new Vector3(mx + s * tr + 0.5f, 0f, mz + 0.5f), 12f, p.main);
            // the aisles: the outer strip of the nave in the salt flat, worn smoother by feet
            Fill(p, Span(mx - 18, mz - south, mx - 13, mz + north), p.hi);
            Fill(p, Span(mx + 13, mz - south, mx + 18, mz + north), p.hi);
            // the niches, each with its saint
            for (int z = mz - south + 8; z < mz + north - 4; z += 14)
            {
                if (Mathf.Abs(z - mz) < 22) continue;
                foreach (int s in new[] { -1, 1 })
                {
                    F_Carve(p, Span(mx + s * 19, z - 2, mx + s * 23, z + 2), p.hi);
                    Put(p, pillar, mx + s * 22, z);
                }
            }
            // the great columns left in the rock between nave and aisle
            for (int z = mz - south + 4; z < mz + north; z += 10)
            {
                if (Mathf.Abs(z - mz) < 27) continue;
                foreach (int s in new[] { -1, 1 }) p.Disc(new Vector3(mx + s * 12 + 0.5f, 0f, z + 0.5f), 1.6f, delegate(IntVec3 c) { p.Rock(c); });
            }
            for (int x = mx - tr + 6; x < mx + tr - 5; x += 10)
            {
                if (Mathf.Abs(x - mx) < 27) continue;
                foreach (int s in new[] { -1, 1 }) p.Disc(new Vector3(x + 0.5f, 0f, mz + s * 9 + 0.5f), 1.4f, delegate(IntVec3 c) { p.Rock(c); });
            }
            // the window in the floor: lancets down the nave, the rose at the crossing
            for (int z0 = mz - south + 6; z0 + 10 < mz + north - 4; z0 += 15)
            {
                if (z0 + 10 > mz - 24 && z0 < mz + 24) continue;
                for (int z = z0; z <= z0 + 10; z++)
                    for (int x = mx - 3; x <= mx + 3; x++)
                    {
                        bool lead = Mathf.Abs(x - mx) == 3 || z == z0 || z == z0 + 10 || z == z0 + 5 || (x == mx && z > z0 + 5);
                        F_Floor(p, new IntVec3(x, 0, z), lead ? p.lo : p.hi);
                    }
            }
            p.Disc(p.MidV, 22f, delegate(IntVec3 c)
            {
                if (p.Middle(c) && c.InHorDistOf(p.mid, 6f)) return;
                float dx = c.x + 0.5f - p.MidV.x, dz = c.z + 0.5f - p.MidV.z, r = Mathf.Sqrt(dx * dx + dz * dz);
                float a = Mathf.Atan2(dz, dx) * Mathf.Rad2Deg;
                bool ring = Mathf.Abs(r - 10f) < 0.6f || Mathf.Abs(r - 15.5f) < 0.6f || r > 21.2f;
                float spoke = Mathf.Abs(Mathf.DeltaAngle(a, Mathf.Round(a / 22.5f) * 22.5f)) * Mathf.Deg2Rad * r;
                bool lead = ring || (r > 10f && spoke < 0.55f) || (r <= 10f && r > 6f && Mathf.Abs(Mathf.DeltaAngle(a, Mathf.Round(a / 45f) * 45f)) * Mathf.Deg2Rad * r < 0.55f);
                // the petals of the rose between the outer rings
                if (!lead && r > 15.5f && r < 21.2f && spoke > 2.2f) { p.Floor(c, p.main); return; }
                p.Floor(c, lead ? p.lo : p.hi);
            });
            // the two rows of pillars down the nave and along the transepts
            for (int z = mz - south + 3; z < mz + north + 6; z += 5)
            {
                if (Mathf.Abs(z - mz) < 26) continue;
                Most(p, pillar, mx - 7, z, 0.94f); Most(p, pillar, mx + 7, z, 0.94f);
            }
            for (int x = mx - tr + 4; x < mx + tr - 3; x += 5)
            {
                if (Mathf.Abs(x - mx) < 26) continue;
                Most(p, pillar, x, mz - 5, 0.9f); Most(p, pillar, x, mz + 5, 0.9f);
            }
            // the transept chapels: pillars standing together in a ring, like people come to see
            foreach (int s in new[] { -1, 1 })
            {
                Vector3 o = new Vector3(mx + s * tr + 0.5f, 0f, mz + 0.5f);
                p.Disc(o, 4f, delegate(IntVec3 c) { p.Floor(c, p.hi); });
                for (int k = 0; k < 7; k++) { IntVec3 c = (o + Vector3Utility.FromAngleFlat(k * 360f / 7f + 20f) * 7.5f).ToIntVec3(); Put(p, pillar, c.x, c.z); }
            }
            // the apse: steps up, the altar, the half ring of pillars round it
            Vector3 ap = new Vector3(mx + 0.5f, 0f, mz + north + 0.5f);
            p.Disc(ap, 14f, delegate(IntVec3 c) { if (c.z >= mz + north - 6 && !p.Solid(c)) p.Floor(c, (c.z - (mz + north - 6)) % 3 == 0 ? p.main : p.hi); });
            p.Disc(ap + new Vector3(0f, 0f, 5f), 6f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, p.hi); });
            PutBig(p, F("SaltAltar"), new IntVec3(mx, 0, mz + north + 6));
            for (float a = 10f; a <= 170f; a += 20f) { IntVec3 c = (ap + F_Dir(a) * 15f).ToIntVec3(); Put(p, pillar, c.x, c.z); }
            // the narthex: a brine pool at either side of the doors
            foreach (int s in new[] { -1, 1 }) p.Disc(new Vector3(mx + s * 19 + 0.5f, 0f, mz - south - 6 + 0.5f), 4f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, p.lo); });
            // the old workings: galleries wandering off into the salt from the transept chapels and the narthex
            List<Vector3> path = new List<Vector3>();
            foreach (int s in new[] { -1, 1 })
            {
                Worm(p, new Vector3(mx + s * (tr + 10) + 0.5f, 0f, mz + 0.5f), s > 0 ? Rand.Range(20f, 70f) : Rand.Range(110f, 160f), 4f, 45, path);
                Worm(p, new Vector3(mx + s * 26 + 0.5f, 0f, mz - south - 6 + 0.5f), s > 0 ? Rand.Range(-60f, -10f) : Rand.Range(190f, 240f), 3.5f, 35, path);
            }
            for (int i = 20; i < path.Count; i += 25)
            {
                F_CarveDisc(p, path[i], Rand.Range(4f, 6f), p.main);
                p.Disc(path[i], 2.5f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, p.lo); });
                IntVec3 c0 = (path[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * 3.5f).ToIntVec3();
                Put(p, pillar, c0.x, c0.z);
            }
            ClearDoors(p);
            Unshut(p);
            p.Rim(3f);
            // the miners who cut it: in the chambers of the old workings a cart still loaded with squared blocks of white and
            // rose salt, and lamps hollowed out of the salt itself, a candle in each lighting it rose from within
            ThingDef cart = F("SaltCart"), lamp = F("SaltLamp");
            List<Vector3> rooms = new List<Vector3>();
            for (int i = 20; i < path.Count; i += 25) rooms.Add(path[i]);
            rooms.Shuffle();
            int carts = Rand.RangeInclusive(1, 2), lamps = Rand.RangeInclusive(2, 3);
            foreach (Vector3 r in rooms)
            {
                ThingDef d = carts > 0 ? cart : lamps > 0 ? lamp : null;
                if (d == null) break;
                for (int t = 0; t < 14; t++)
                {
                    IntVec3 c = (r + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1.5f, 3.5f)).ToIntVec3();
                    if (!G_Room(p, d, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, d, c.x, c.z);
                    if (d == cart) carts--; else lamps--;
                    break;
                }
            }
            // (round 341) out in the old workings, where nobody sweeps, salt stalagmites grow up against the gallery walls
            // under the drips, a cone or a cluster every few strides; never in the cathedral itself
            ThingDef cones = F("SaltStalagmites");
            List<Vector3> coneAt = new List<Vector3>();
            List<int> along = new List<int>();
            for (int i = 0; i < path.Count; i++) along.Add(i);
            along.Shuffle();
            int wantC = Mathf.RoundToInt(p.Reach * 0.35f);
            CellRect kirk = Span(mx - tr - 13, mz - south - 13, mx + tr + 13, mz + north + 19);
            foreach (int i in along)
            {
                if (cones == null || coneAt.Count >= wantC) break;
                Vector3 v = path[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1f, 2.5f);
                IntVec3 c = v.ToIntVec3();
                if (!p.In(c) || p.Solid(c) || p.Middle(c) || c.GetEdifice(p.map) != null) continue;
                if (kirk.Contains(c) && (Mathf.Abs(c.x - mx) <= 23 || Mathf.Abs(c.z - mz) <= 14 || c.z < mz - south)) continue;
                bool wall = false;
                foreach (IntVec3 q in GenAdj.AdjacentCells) { IntVec3 e = c + q; if (e.InBounds(p.map) && p.Solid(e)) { wall = true; break; } }
                if (!wall) continue;
                bool ok = true;
                foreach (Vector3 o in coneAt) if ((o - p.V(c)).magnitude < 5f) ok = false;
                foreach (Vector3 o in rooms) if ((o - p.V(c)).magnitude < 4f) ok = false;
                if (!ok || !G_Room(p, cones, c, 0) || !G_Joined(p, c, 60)) continue;
                Put(p, cones, c.x, c.z);
                coneAt.Add(p.V(c));
            }

            // Round 458: the floor between. At the feet of the pillars, what the pilgrims leave: little figures carved out of
            // the salt, candle ends, prayers folded small. On the window in the floor, the light coming up through the
            // salt-glass with the dark of the leading across it. Everywhere else, hopper crystals grown where the brine stood.
            // After the rim, so the rim is as it was; never near the middle or crowding what is up
            ThingDef votD = F("SaltVotives"), lightD = F("WindowLight"), hopD = F("SaltHoppers");
            for (int z = 8; z < p.H - 8; z += 6)
                for (int x = 8; x < p.W - 8; x += 6)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-2, 2), 0, z + Rand.RangeInclusive(-2, 2));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    bool byPillar = false;
                    for (int dx = -3; dx <= 3 && !byPillar; dx++)
                        for (int dz = -3; dz <= 3 && !byPillar; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (q.InBounds(p.map) && q.GetEdifice(p.map) != null && q.GetEdifice(p.map).def == pillar) byPillar = true;
                        }
                    TerrainDef t = c.GetTerrain(p.map);
                    bool glass = (t == p.hi || t == p.lo) && (c.InHorDistOf(p.mid, 22f) || (Mathf.Abs(c.x - mx) <= 3 && c.z > mz - south && c.z < mz + north - 4));
                    ThingDef what = null;
                    if (glass) { if (Chance(0.55f)) what = lightD; }
                    else if (byPillar) { if (Chance(0.45f)) what = votD; }
                    else if (Chance(0.3f)) what = hopD;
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
            // (round 496) still 0.07 bare, nearly all of it the rose at the crossing, which the floor between kept clear of
            // as near the middle. On the inner rose, the kneelers the pilgrims knelt on to look down through the glass at the
            // hole, embroidered hassocks set in rings facing in; on the outer rose, where the censers swung, spilt incense
            // and ash, now and then a censer itself on its chains. On a step-4 grid, off the middle, beside nothing standing
            ThingDef kneelD = F("Kneelers"), ashD = F("CenserAsh");
            for (int z = mz - 22; kneelD != null && ashD != null && z <= mz + 22; z += 4)
                for (int x = mx - 22; x <= mx + 22; x += 4)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    float r = (p.V(c) - p.MidV).magnitude;
                    if (r < p.keep + 1.5f || r > 21f) continue;
                    ThingDef what = null;
                    if (r < 15f) { if (Chance(0.4f)) what = kneelD; }
                    else if (Chance(0.25f)) what = ashD;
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

            // Round 567: the cathedral's furnishings. Inside the doors, on the line of the nave, the font: a basin cut out of one
            // block of rose salt, still full of brine, that the miners crossed themselves at on the way down to the face. In
            // the aisles, between the saints, a few confessionals cut out of the salt wall like sentry boxes, a grille between
            // the two halves. Out in the old workings, against the gallery walls, the tools the miners left at the end of their
            // last shift: a pick, a lamp, a lunch tin, hung or leaned as if they would be back for them in the morning.
            ThingDef fontD = F("SaltFont"), confD = F("SaltConfessional"), toolsD = F("MinersTools");
            for (int t = 0; fontD != null && t < 8; t++)
            {
                IntVec3 c = new IntVec3(mx + (t % 2 == 0 ? 0 : (t % 4 == 1 ? -1 : 1)), 0, mz - south - 4 - t / 2);
                if (!p.In(c) || p.Solid(c) || p.Middle(c) || c.GetEdifice(p.map) != null || !G_Room(p, fontD, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, fontD, c.x, c.z);
                break;
            }
            List<IntVec3> confAt = new List<IntVec3>();
            for (int z = mz - south + 15; z < mz + north - 4; z += 14)
            {
                if (Mathf.Abs(z - mz) < 24) continue;
                foreach (int sd in new[] { -1, 1 }) confAt.Add(new IntVec3(mx + sd * 17, 0, z));
            }
            confAt.Shuffle();
            int wantConf = Rand.RangeInclusive(2, 4);
            foreach (IntVec3 c in confAt)
            {
                if (confD == null || wantConf <= 0) break;
                if (!p.In(c) || p.Solid(c) || p.Middle(c) || c.GetEdifice(p.map) != null || !G_Room(p, confD, c, 0) || !G_Joined(p, c, 60)) continue;
                Put(p, confD, c.x, c.z);
                wantConf--;
            }
            int wantTools = Rand.RangeInclusive(3, 5);
            List<Vector3> toolsAt = new List<Vector3>();
            foreach (int i in along)
            {
                if (toolsD == null || toolsAt.Count >= wantTools) break;
                IntVec3 c = (path[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1f, 2.5f)).ToIntVec3();
                if (!p.In(c) || p.Solid(c) || p.Middle(c) || c.GetEdifice(p.map) != null || c.DistanceToEdge(p.map) < 7) continue;
                if (kirk.Contains(c) && (Mathf.Abs(c.x - mx) <= 23 || Mathf.Abs(c.z - mz) <= 14 || c.z < mz - south)) continue;
                bool wall = false;
                foreach (IntVec3 q in GenAdj.AdjacentCells) { IntVec3 e = c + q; if (e.InBounds(p.map) && p.Solid(e)) { wall = true; break; } }
                if (!wall) continue;
                bool ok = true;
                foreach (Vector3 o in toolsAt) if ((o - p.V(c)).magnitude < 12f) ok = false;
                foreach (Vector3 o in coneAt) if ((o - p.V(c)).magnitude < 3f) ok = false;
                foreach (Vector3 o in rooms) if ((o - p.V(c)).magnitude < 4f) ok = false;
                if (!ok || !G_Room(p, toolsD, c, 0) || !G_Joined(p, c, 60)) continue;
                Put(p, toolsD, c.x, c.z);
                toolsAt.Add(p.V(c));
            }
        }

        // ---------------------------------------------------------------- THE BONE CHOIR
        // "A floor of pale sand like ground bone, among white stone. Something down here hums, very low, all the time."
        // A choir as a cathedral has one, and nobody in it: the stalls, built of bone, in banks of four rows stepping up
        // either side of an aisle that runs north and south through the hole, cross aisles between the banks; behind the
        // top row of each side a screen of white stone, and outside that great ribs standing in a row, vaulting over the
        // choir like the ribs of something enormous it was built inside. At the north end on its dais the bone organ, the
        // hum coming out of its pipes, and the choirmaster's lectern before it with the soloists' stalls in a half ring;
        // at the south end two tusks for a door. Out on the bone sand, among outcrops of white stone, old ribcages.
        static void BoneLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            foreach (IntVec3 c in p.map.AllCells) if (c.GetTerrain(p.map) == p.lo) p.Floor(c, p.main);      // the bone sand everywhere, the shingle only round the stone
            ThingDef stall = F("ChoirStall"), rib = F("Rib");
            int mx = p.mid.x, mz = p.mid.z, half = (int)(p.Reach * 0.55f);
            // the choir's floor: the aisle of silt, the banks in steps of sand and silt
            Fill(p, Span(mx - 25, mz - half, mx + 25, mz + half), p.main);
            Fill(p, Span(mx - 6, mz - half, mx + 6, mz + half), p.hi);
            for (int k = 0; k < 4; k++)
                foreach (int s in new[] { -1, 1 })
                {
                    int x0 = mx + s * (9 + k * 4);
                    Fill(p, Span(x0 - s, mz - half + 4, x0 + s * 2, mz + half - 16), k % 2 == 0 ? p.main : p.hi);
                }
            // the stalls
            for (int z = mz - half + 5; z <= mz + half - 17; z++)
            {
                if (Mathf.Abs(z - mz) < 12) continue;                                     // round the hole the floor is open
                if ((z - (mz - half)) % 17 < 2) continue;                                // the cross aisles
                if (z % 2 != 0) continue;
                for (int k = 0; k < 4; k++) foreach (int s in new[] { -1, 1 }) Most(p, stall, mx + s * (9 + k * 4), z, 0.93f);
            }
            // the screens of white stone behind the top rows, with gaps at the cross aisles; the ribs outside them
            foreach (int s in new[] { -1, 1 })
            {
                for (int z = mz - half + 2; z <= mz + half - 2; z++)
                {
                    bool gap = (z - (mz - half)) % 17 < 2 || Mathf.Abs(z - mz) < 3;
                    if (!gap && Chance(0.92f)) p.Spire(new IntVec3(mx + s * 26, 0, z));
                }
                for (int z = mz - half; z <= mz + half; z += 5) Put(p, rib, mx + s * 29, z);
                for (int z = mz - half + 2; z <= mz + half; z += 10) p.Disc(new Vector3(mx + s * 32 + 0.5f, 0f, z + 0.5f), 1.3f, delegate(IntVec3 c) { p.Spire(c); });
            }
            // the head of the choir: the dais, the organ, the lectern, the soloists in a half ring
            Fill(p, Span(mx - 24, mz + half - 14, mx + 24, mz + half + 2), p.hi);
            for (int x = mx - 24; x <= mx + 24; x++) F_Floor(p, new IntVec3(x, 0, mz + half - 14), p.main);
            PutBig(p, F("BoneOrgan"), new IntVec3(mx, 0, mz + half - 1));
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) p.Spire(new IntVec3(mx + s * (5 + k), 0, mz + half + 1));
            Put(p, F("BoneLectern"), mx, mz + half - 10);
            // (16 Dec) THE SUMMONED: the choirmaster's pages, washed out of the lectern's book, that give away how the Cantor is
            // called up with the bone organ (PitLoreNotes, PitCantor.cs): three down the centre aisle, two by the dais
            {
                ThingDef pages = F("ChoirPages");
                for (int k = 0; k < 5; k++)
                {
                    IntVec3 c = k < 3 ? new IntVec3(mx + Rand.RangeInclusive(-3, 3), 0, mz - half + 8 + k * (half * 2 - 24) / 3 + Rand.RangeInclusive(-3, 3))
                                      : new IntVec3(mx + (k == 3 ? -1 : 1) * Rand.RangeInclusive(8, 14), 0, mz + half - 12 + Rand.RangeInclusive(-2, 2));
                    for (int t = 0; t < 12 && !Free(p, c); t++) c = new IntVec3(c.x + Rand.RangeInclusive(-2, 2), 0, c.z + Rand.RangeInclusive(-2, 2));
                    Put(p, pages, c.x, c.z);
                }
            }
            Vector3 head = new Vector3(mx + 0.5f, 0f, mz + half - 10 + 0.5f);
            for (float a = 15f; a <= 165f; a += 15f) { IntVec3 c = (head + F_Dir(a) * 6.5f).ToIntVec3(); if (Mathf.Abs(c.x - mx) > 1 && c.z < mz + half - 3) Put(p, stall, c.x, c.z); }
            // the south door: two tusks of bone, ribs leaning in
            foreach (int s in new[] { -1, 1 })
            {
                p.Disc(new Vector3(mx + s * 8 + 0.5f, 0f, mz - half - 2 + 0.5f), 1.5f, delegate(IntVec3 c) { p.Spire(c); });
                Put(p, rib, mx + s * 12, mz - half - 2); Put(p, rib, mx + s * 16, mz - half - 1);
            }
            // out on the bone sand: outcrops of white stone and old ribcages
            for (int k = 0; k < 18; k++)
            {
                IntVec3 at = new IntVec3(Rand.Range(10, p.W - 10), 0, Rand.Range(10, p.H - 10));
                if (Mathf.Abs(at.x - mx) < 40 && Mathf.Abs(at.z - mz) < half + 10) continue;
                float r = Rand.Range(1.5f, 4f);
                p.Disc(p.V(at), r, delegate(IntVec3 c) { p.Spire(c); });
                p.Disc(p.V(at), r + 2f, delegate(IntVec3 c) { if (!p.Solid(c) && Chance(0.5f)) p.Floor(c, p.lo); });
            }
            for (int k = 0; k < 5; k++)
            {
                IntVec3 at = new IntVec3(Rand.Range(16, p.W - 16), 0, Rand.Range(16, p.H - 16));
                if (Mathf.Abs(at.x - mx) < 44 && Mathf.Abs(at.z - mz) < half + 12) continue;
                bool alongX = Chance(0.5f);
                for (int s = -4; s <= 4; s++)
                    foreach (int side in new[] { -3, 3 })
                        Put(p, rib, at.x + (alongX ? s * 2 : side), at.z + (alongX ? side : s * 2));
            }
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            G_Tidy(p, 12);          // (round 184) a pocket or two the rim shuts in against the outcrops: filled
            // (round 184) the people who came down to catch the hum: a horn recorder on the dais turned to the stalls, and a
            // case of tuning forks on the other side of it
            int hand = Chance(0.5f) ? 1 : -1;
            foreach (int dx in new[] { 14, 12, 16, 10 })
            {
                IntVec3 c = new IntVec3(mx + hand * dx, 0, mz + half - 8);
                if (G_Room(p, F("HornRecorder"), c, 1) && G_Joined(p, c, 60)) { Put(p, F("HornRecorder"), c.x, c.z); break; }
            }
            foreach (int dx in new[] { 14, 12, 16, 10 })
            {
                IntVec3 c = new IntVec3(mx - hand * dx, 0, mz + half - 7);
                if (G_Room(p, F("TuningForks"), c, 1) && G_Joined(p, c, 60)) { Put(p, F("TuningForks"), c.x, c.z); break; }
            }
            // (round 246) great shells half sunk in the bone sand out round the choir, mouths up, each humming along with
            // the organ; never in the choir, nor among the old ribcages
            ThingDef shells = F("HummingShells");
            List<Thing> ribsOut = rib == null ? new List<Thing>() : new List<Thing>(p.map.listerThings.ThingsOfDef(rib));
            List<Vector3> shellAt = new List<Vector3>();
            int nshell = Mathf.RoundToInt(p.Reach * 0.3f);
            for (int t = 0; t < nshell * 8 && shells != null && shellAt.Count < nshell; t++)
            {
                IntVec3 c = PlaceSpot(p, 8, 12f).ToIntVec3();
                if (Mathf.Abs(c.x - mx) < 36 && Mathf.Abs(c.z - mz) < half + 8) continue;
                bool ok = true;
                foreach (Vector3 o in shellAt) if ((o - p.V(c)).magnitude < 9f) ok = false;
                if (ok) foreach (Thing r in ribsOut) if ((p.V(r.Position) - p.V(c)).magnitude < 6f) { ok = false; break; }
                if (!ok || !G_Room(p, shells, c, 1) || !G_Joined(p, c, 60)) continue;
                Put(p, shells, c.x, c.z);
                shellAt.Add(p.V(c));
            }
            // (round 334) knitbone out on the bone sand, which comes up thickest where old bones lie: clumps of two to four
            // round the old ribcages and at the feet of the white outcrops; never in the choir, clear of the shells
            ThingDef knit = F("Knitbone");
            List<IntVec3> kSeeds = new List<IntVec3>();
            foreach (Thing r in ribsOut) kSeeds.Add(r.Position);
            for (int x = 14; x < p.W - 14; x++)
                for (int z = 14; z < p.H - 14; z++)
                {
                    IntVec3 c = new IntVec3(x, 0, z);
                    if (!p.Solid(c) || (Mathf.Abs(x - mx) < 40 && Mathf.Abs(z - mz) < half + 10)) continue;
                    foreach (IntVec3 q in GenAdj.AdjacentCells) { IntVec3 e = c + q * 2; if (e.InBounds(p.map) && !p.Solid(e)) { kSeeds.Add(e); break; } }
                }
            kSeeds.Shuffle();
            List<Vector3> knitAt = new List<Vector3>();
            int wantK = Mathf.RoundToInt(p.Reach * 0.6f);
            foreach (IntVec3 s0 in kSeeds)
            {
                if (knit == null || knitAt.Count >= wantK) break;
                if (Mathf.Abs(s0.x - mx) < 36 && Mathf.Abs(s0.z - mz) < half + 8) continue;
                bool far = true;
                foreach (Vector3 o in knitAt) if ((o - p.V(s0)).magnitude < 8f) { far = false; break; }
                if (!far) continue;
                int nk = Rand.RangeInclusive(2, 4);
                for (int t = 0; t < 20 && nk > 0; t++)
                {
                    IntVec3 c = s0 + new IntVec3(Rand.RangeInclusive(-3, 3), 0, Rand.RangeInclusive(-3, 3));
                    if (!p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (Mathf.Abs(c.x - mx) < 36 && Mathf.Abs(c.z - mz) < half + 8) continue;
                    bool ok = true;
                    foreach (Vector3 o in shellAt) if ((o - p.V(c)).magnitude < 4f) ok = false;
                    foreach (Vector3 o in knitAt) if ((o - p.V(c)).magnitude < 1.5f) ok = false;
                    if (!ok || !G_Room(p, knit, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, knit, c.x, c.z);
                    knitAt.Add(p.V(c)); nk--;
                }
            }
            // (round 356) the open bone sand was bare between the outcrops: the listeners bolted brass plates flat on pegs out
            // there, two or three in a row tuned apart, and strewed sand on them for the hum to shake into its figures; never
            // in the choir, clear of the shells and the knitbone
            ThingDef plateD = F("SoundingPlate");
            for (int z = 12; plateD != null && z < p.H - 12; z += 13)
                for (int x = 12; x < p.W - 12; x += 13)
                {
                    if (!Chance(0.55f)) continue;
                    IntVec3 at0 = new IntVec3(x + Rand.RangeInclusive(-3, 3), 0, z + Rand.RangeInclusive(-3, 3));
                    bool rowX = Chance(0.5f);
                    int nPl = Rand.RangeInclusive(2, 3);
                    for (int i = 0; i < nPl; i++)
                    {
                        IntVec3 c = at0 + (rowX ? new IntVec3(i * 2, 0, 0) : new IntVec3(0, 0, i * 2));
                        if (!c.InBounds(p.map) || !p.In(c) || p.Solid(c) || p.Middle(c)) break;
                        if (Mathf.Abs(c.x - mx) < 36 && Mathf.Abs(c.z - mz) < half + 8) break;
                        bool crowd = false;
                        for (int dx = -2; dx <= 2 && !crowd; dx++)
                            for (int dz = -2; dz <= 2 && !crowd; dz++)
                            {
                                IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                                if (!q.InBounds(p.map)) { crowd = true; continue; }
                                Building ed = q.GetEdifice(p.map);
                                if (ed != null && ed.def != plateD) crowd = true;
                            }
                        foreach (Vector3 o in shellAt) if ((o - p.V(c)).magnitude < 4f) crowd = true;
                        foreach (Vector3 o in knitAt) if ((o - p.V(c)).magnitude < 2.5f) crowd = true;
                        if (crowd || !G_Room(p, plateD, c, 0) || !G_Joined(p, c, 60)) break;
                        Put(p, plateD, c.x, c.z);
                    }
                }
            // (round 424) the open bone sand was still bare between the plates and the outcrops: out on the sand, rings the hum
            // has combed round a chip of bone; on the silt, drifts of the ear bones of the great dead. Never in the choir,
            // nor by the hole, nor beside anything standing
            ThingDef ringsD = F("HumRings"), ossD = F("Ossicles");
            for (int sx = 7; ringsD != null && ossD != null && sx < p.W - 7; sx += 6)
                for (int sz = 7; sz < p.H - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 6f)) continue;
                    if (Mathf.Abs(c.x - mx) < 36 && Mathf.Abs(c.z - mz) < half + 8) continue;
                    TerrainDef tf = c.GetTerrain(p.map);
                    ThingDef what;
                    if (tf == p.main) { if (!Chance(0.4f)) continue; what = ringsD; }
                    else if (tf == p.hi) { if (!Chance(0.42f)) continue; what = ossD; }
                    else continue;
                    bool ok = true;
                    foreach (Vector3 o in shellAt) if ((o - p.V(c)).magnitude < 4f) ok = false;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
            // (round 515) the choir was bare down its aisles, and so was the sand behind the organ: sheets of the hymnal come
            // loose and settled in the aisles and between the stalls; pipes fallen out of the organ lying in the sand behind
            // it. Never by the hole, nor beside anything standing
            ThingDef hymnD = F("HymnSheets"), pipeD = F("FallenPipes"), vertD = F("Vertebrae");
            for (int sx = 7; hymnD != null && pipeD != null && sx < p.W - 7; sx += 4)
                for (int sz = 7; sz < p.H - 7; sz += 4)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-1, 1), 0, sz + Rand.RangeInclusive(-1, 1));
                    if (!c.InBounds(p.map) || !p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 1.5f)) continue;
                    ThingDef what;
                    if (Mathf.Abs(c.x - mx) <= 24 && c.z >= mz - half && c.z <= mz + half - 15) { if (!Chance(0.3f)) continue; what = hymnD; }
                    else if (Mathf.Abs(c.x - mx) <= 34 && c.z > mz + half + 3) { if (!Chance(0.45f)) continue; what = pipeD; }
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
            // (round 515) and out on the bone sand, the spines of the long dead: a vertebra every two cells along a slow
            // curve, seven to twelve of them, half sunk; never in the choir, nor by the hole, nor beside anything standing
            int nSpine = 0;
            for (int t = 0; vertD != null && t < 80 && nSpine < 7; t++)
            {
                IntVec3 s0 = PlaceSpot(p, 10, 12f).ToIntVec3();
                if (Mathf.Abs(s0.x - mx) < 40 && Mathf.Abs(s0.z - mz) < half + 10) continue;
                float ang = Rand.Range(0f, 360f);
                Vector3 at = p.V(s0);
                int len = Rand.RangeInclusive(7, 12), laid = 0;
                for (int k = 0; k < len; k++, at += F_Dir(ang) * 2.2f, ang += Rand.Range(-14f, 14f))
                {
                    IntVec3 c = at.ToIntVec3();
                    if (!c.InBounds(p.map) || !p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 1.5f) || (Mathf.Abs(c.x - mx) < 40 && Mathf.Abs(c.z - mz) < half + 10)) continue;
                    bool ok = true;
                    foreach (Vector3 o in shellAt) if ((o - p.V(c)).magnitude < 4f) ok = false;
                    for (int dx = -1; dx <= 1 && ok; dx++)
                        for (int dz = -1; dz <= 1 && ok; dz++)
                        {
                            IntVec3 q = c + new IntVec3(dx, 0, dz);
                            if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                        }
                    if (!ok || !G_Room(p, vertD, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, vertD, c.x, c.z);
                    laid++;
                }
                if (laid >= 4) nSpine++;
            }
            // (round 539) the open bone sand was still the barest thing on the layer (887 of its 1093 bare cells): near the
            // choir, rings of candle stubs where listeners sat in the sand to hear the hum, a coin or two pressed in among
            // them; at the feet of the white outcrops, the jawbones of the great dead, teeth up; and far out, their skulls,
            // half sunk, the hum going round inside them. Flat on the sand, never in the choir, nor by the hole, nor beside
            // anything standing
            ThingDef candleD = F("ListenersCandles"), jawD = F("Jawbones"), skullD = F("WhaleSkulls");
            for (int z = 6; candleD != null && jawD != null && skullD != null && z < p.H - 6; z += 4)
                for (int x = 6; x < p.W - 6; x += 4)
                {
                    IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                    if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 4f) || c.GetTerrain(p.map) != p.main) continue;
                    int ox = Mathf.Max(0, Mathf.Abs(c.x - mx) - 25), oz = Mathf.Max(0, Mathf.Abs(c.z - mz) - half);
                    if (ox == 0 && oz == 0) continue;                                       // the choir itself
                    float fromChoir = Mathf.Sqrt(ox * ox + oz * oz);
                    bool foot = false;                                                      // white stone within three cells
                    for (int dx = -3; dx <= 3 && !foot; dx++)
                        for (int dz = -3; dz <= 3 && !foot; dz++)
                        {
                            IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                            if (q.InBounds(p.map) && q.GetTerrain(p.map) == p.hi && !(Mathf.Abs(q.x - mx) <= 25 && Mathf.Abs(q.z - mz) <= half)) foot = true;
                        }
                    ThingDef what;
                    int room;
                    if (foot) { what = jawD; room = 4; }
                    else if (fromChoir < 22f) { what = candleD; room = 3; }
                    else { what = skullD; room = 5; }
                    if (H_Near(p, c, room) > 0 || !Chance(0.7f) || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                    Put(p, what, c.x, c.z);
                }
        }

        // ---------------------------------------------------------------- THE DROWNED GARDEN
        // "A wide floor of pale silt and weed, walled with rock, very quiet, lit from far above." A great walled garden
        // that went under with its gardens still laid out: inside a wall of rough rock with a gate at the end of each
        // walk, two gravel walks crossing at a round pond (the hole in it, the light coming down into it from far above),
        // urns at the corners of the pond and the ends of the walks, benches along them; and in the four quarters:
        //  - the parterre: square beds of weed in a grid of gravel paths, the sundial in a round at the middle;
        //  - the topiary lawn: clipped birds gone shaggy, standing on the silt in rows, benches to sit and look;
        //  - the wilderness: weed let grow wild, a winding path through it to the gazebo, a bench inside;
        //  - the kitchen garden: long beds in rows, sunflowers along the wall, the gardener's shed in the corner;
        // and along the north wall the pergola, a gravel walk between two lines of columns.
        static void GardenLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int mx = p.mid.x, mz = p.mid.z;
            CellRect g = Centred(p, Mathf.Min(p.W - 44, 190), Mathf.Min(p.H - 44, 176));
            ThingDef urn = F("GardenUrn"), bench = F("Bench"), topiary = F("Topiary");
            Fill(p, g.ContractedBy(2), p.main);
            // the wall of rough rock round it, a gate at the end of each walk
            Perlin n = new Perlin(0.1, 2.0, 0.5, 2, Rand.Int, QualityMode.Medium);
            foreach (IntVec3 c in g.ExpandedBy(3))
            {
                if (!c.InBounds(p.map)) continue;
                int e = Mathf.Min(Mathf.Min(c.x - (g.minX - 3), (g.maxX + 3) - c.x), Mathf.Min(c.z - (g.minZ - 3), (g.maxZ + 3) - c.z));
                if (e > 2 + Mathf.RoundToInt((float)n.GetValue(c.x, 0, c.z) * 2.5f)) continue;
                if (Mathf.Abs(c.x - mx) <= 3 || Mathf.Abs(c.z - mz) <= 3) { p.doors.Add(c); continue; }
                p.Rock(c);
            }
            // the walks and the pond
            for (int x = g.minX + 1; x <= g.maxX - 1; x++) for (int k = -2; k <= 2; k++) F_Floor(p, new IntVec3(x, 0, mz + k), p.lo);
            for (int z = g.minZ + 1; z <= g.maxZ - 1; z++) for (int k = -2; k <= 2; k++) F_Floor(p, new IntVec3(mx + k, 0, z), p.lo);
            p.Disc(p.MidV, 15f, delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, p.lo); });
            p.Disc(p.MidV, 11.4f, delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, p.hi); });                  // the weed in the pond
            RoundRoom(p, p.MidV, 12f, new float[] { 45f, 135f, 225f, 315f }, 4f);                                 // its kerb, steps down at the corners
            for (int k = 0; k < 4; k++) { IntVec3 c = At(p, k * 90f, 14f); Put(p, urn, c.x, c.z); }
            foreach (int s in new[] { -1, 1 })
            {
                Put(p, urn, mx - 4, s > 0 ? g.maxZ - 4 : g.minZ + 4); Put(p, urn, mx + 4, s > 0 ? g.maxZ - 4 : g.minZ + 4);
                Put(p, urn, s > 0 ? g.maxX - 4 : g.minX + 4, mz - 4); Put(p, urn, s > 0 ? g.maxX - 4 : g.minX + 4, mz + 4);
            }
            for (int t = 22; t < 90; t += 13)
                foreach (int s in new[] { -1, 1 })
                {
                    if (mx + s * t > g.minX + 6 && mx + s * t < g.maxX - 6) { Put(p, bench, mx + s * t, mz + 4); Put(p, bench, mx + s * t, mz - 4); }
                    if (mz + s * t > g.minZ + 6 && mz + s * t < g.maxZ - 12) { Put(p, bench, mx + 4, mz + s * t); Put(p, bench, mx - 4, mz + s * t); }
                }
            // the quarters
            CellRect nw = Span(g.minX + 3, mz + 5, mx - 5, g.maxZ - 11), ne = Span(mx + 5, mz + 5, g.maxX - 3, g.maxZ - 11);
            CellRect sw = Span(g.minX + 3, g.minZ + 3, mx - 5, mz - 5), se = Span(mx + 5, g.minZ + 3, g.maxX - 3, mz - 5);
            bool flip = Chance(0.5f);
            F_Parterre(p, flip ? nw : ne); F_Topiary(p, flip ? ne : nw);
            F_Wilderness(p, flip ? se : sw); F_Kitchen(p, flip ? sw : se);
            // the pergola along the north wall
            int pz = g.maxZ - 6;
            for (int x = g.minX + 4; x <= g.maxX - 4; x++) for (int k = -1; k <= 1; k++) F_Floor(p, new IntVec3(x, 0, pz + k), p.lo);
            for (int x = g.minX + 5; x <= g.maxX - 5; x += 4) { if (Mathf.Abs(x - mx) < 4) continue; Post(p, new IntVec3(x, 0, pz + 2)); Post(p, new IntVec3(x, 0, pz - 2)); }
            // outside the wall: the weed grows as it likes, and rocks lie where they fell
            for (int k = 0; k < 14; k++)
            {
                IntVec3 at = new IntVec3(Rand.Range(8, p.W - 8), 0, Rand.Range(8, p.H - 8));
                if (g.ExpandedBy(6).Contains(at)) continue;
                p.Disc(p.V(at), Rand.Range(1.5f, 3f), delegate(IntVec3 c) { p.Rock(c); });
            }
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            G_Tidy(p, 4);           // (round 247) a speck the rim leaves against the garden wall: filled
            // (round 416) still bare: the silt of the quarters, where the clippings lie under the clipped weed as if somebody had
            // been round with the shears; and the weedbeds in and out of the wall, silvered with snail trails. Never on the
            // walks or by the pond, nor beside anything standing
            ThingDef clipD = F("Clippings"), trailD = F("SnailTrail");
            for (int sx = 7; clipD != null && trailD != null && sx < p.W - 7; sx += 6)
                for (int sz = 7; sz < p.H - 7; sz += 6)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-2, 2), 0, sz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, 18f)) continue;
                    bool inside = g.ContractedBy(2).Contains(c);
                    TerrainDef tf = c.GetTerrain(p.map);
                    ThingDef what;
                    if (tf == p.main) { if (!Chance(inside ? 0.45f : 0.25f)) continue; what = inside ? clipD : trailD; }
                    else if (tf == p.hi) { if (!Chance(0.35f)) continue; what = trailD; }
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
            // (round 510) the quarters still had the most bare silt of the garden, each kind its own: the roses gone to sea in
            // the parterre's beds, the cabbages grown into great rosettes on the kitchen garden's ridges, and wild tussocks
            // in the wilderness. Only on the quarter's own weedbeds (p.hi), never by the pond, never beside anything standing
            CellRect parterre = flip ? nw : ne, kitchen = flip ? sw : se, wild = flip ? se : sw;
            ThingDef roseD = F("DrownedRoses"), cabbageD = F("SeaCabbages"), tussockD = F("WildTussocks");
            for (int sx = 9; roseD != null && cabbageD != null && tussockD != null && sx < p.W - 9; sx += 4)
                for (int sz = 9; sz < p.H - 9; sz += 4)
                {
                    IntVec3 c = new IntVec3(sx + Rand.RangeInclusive(-1, 1), 0, sz + Rand.RangeInclusive(-1, 1));
                    if (!c.InBounds(p.map) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (c.InHorDistOf(p.mid, p.keep + 1.5f) || c.GetTerrain(p.map) != p.hi) continue;
                    ThingDef what = null;
                    if (parterre.Contains(c)) { if (Chance(0.5f)) what = roseD; }
                    else if (kitchen.Contains(c)) { if (Chance(0.4f)) what = cabbageD; }
                    else if (wild.Contains(c)) { if (Chance(0.3f)) what = tussockD; }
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

        static void F_Parterre(PitPlan p, CellRect q)
        {
            const int Bed = 7, Path = 3;
            Vector3 mid = p.V(q.CenterCell);
            for (int z = q.minZ + 2; z + Bed <= q.maxZ - 1; z += Bed + Path)
                for (int x = q.minX + 2; x + Bed <= q.maxX - 1; x += Bed + Path)
                {
                    CellRect bed = new CellRect(x, z, Bed, Bed);
                    if ((p.V(bed.CenterCell) - mid).magnitude < 10f) continue;
                    foreach (IntVec3 c in bed) F_Floor(p, c, p.hi);
                    if (Chance(0.35f)) Put(p, F("GardenUrn"), bed.CenterCell.x, bed.CenterCell.z);
                }
            foreach (IntVec3 c in q) if (c.GetTerrain(p.map) != p.hi) F_Floor(p, c, p.lo);
            p.Disc(mid, 7f, delegate(IntVec3 c) { F_Floor(p, c, p.main); });
            Put(p, F("Sundial"), q.CenterCell.x, q.CenterCell.z);
            for (int k = 0; k < 4; k++) { IntVec3 c = (mid + Vector3Utility.FromAngleFlat(k * 90f + 45f) * 5f).ToIntVec3(); Put(p, F("Bench"), c.x, c.z); }
        }
        static void F_Topiary(PitPlan p, CellRect q)
        {
            ThingDef t = F("Topiary");
            for (int z = q.minZ + 6; z <= q.maxZ - 6; z += 9)
                for (int x = q.minX + 6; x <= q.maxX - 6; x += 9)
                {
                    p.Disc(new Vector3(x + 0.5f, 0f, z + 0.5f), 1.6f, delegate(IntVec3 c) { F_Floor(p, c, p.lo); });
                    Most(p, t, x, z, 0.9f);
                }
            for (int x = q.minX + 10; x <= q.maxX - 10; x += 18) Put(p, F("Bench"), x, q.minZ + 1);
        }
        static void F_Wilderness(PitPlan p, CellRect q)
        {
            foreach (IntVec3 c in q) if (Chance(0.85f)) F_Floor(p, c, p.hi);
            Vector3 gz = p.V(q.CenterCell) + new Vector3(Rand.Range(-8f, 8f), 0f, Rand.Range(-6f, 6f));
            // a winding path from the walk's corner to the gazebo
            Vector3 at = p.V(new IntVec3(q.maxX, 0, q.maxZ));
            for (int s = 0; s < 80 && (at - gz).magnitude > 4f; s++)
            {
                Vector3 to = (gz - at).normalized, across = new Vector3(to.z, 0f, -to.x);
                at += (to + across * Mathf.Sin(s * 0.35f) * 1.1f).normalized * 1.2f;
                p.Disc(at, 1.2f, delegate(IntVec3 c) { if (q.Contains(c)) F_Floor(p, c, p.lo); });
            }
            p.Disc(gz, 5f, delegate(IntVec3 c) { F_Floor(p, c, p.main); });
            for (int k = 0; k < 8; k++) { if (k == 1) continue; Post(p, (gz + Vector3Utility.FromAngleFlat(k * 45f) * 4.4f).ToIntVec3()); }
            Put(p, F("Bench"), gz.ToIntVec3().x, gz.ToIntVec3().z + 2);
            Put(p, F("GardenUrn"), gz.ToIntVec3().x, gz.ToIntVec3().z - 1);
            for (int k = 0; k < 10; k++)
            {
                IntVec3 c = new IntVec3(Rand.Range(q.minX + 2, q.maxX - 1), 0, Rand.Range(q.minZ + 2, q.maxZ - 1));
                if (Chance(0.5f)) Put(p, F("Topiary"), c.x, c.z); else p.Disc(p.V(c), 1.2f, delegate(IntVec3 d) { p.Rock(d); });
            }
            // (round 44) the bee boles along the garden wall: the old straw skeps and a white hive or two, gone wild
            bool westQ = q.CenterCell.x < p.mid.x;
            for (int k = 0; k < 6; k++)
            {
                int x = westQ ? q.minX + 3 + k * 5 : q.maxX - 3 - k * 5;
                if (x <= q.minX || x >= q.maxX) break;
                IntVec3 c = new IntVec3(x, 0, q.minZ + 1);
                F_Floor(p, c, p.main);
                Put(p, k % 3 == 1 ? F("BeeHive") : F("Skep"), c.x, c.z);
            }
        }
        static void F_Kitchen(PitPlan p, CellRect q)
        {
            // long beds in rows, the corner furthest from the pond kept for the gardener's shed; sunflowers along the wall
            bool west = q.CenterCell.x < p.mid.x;
            int x0 = west ? q.minX + 13 : q.minX + 3, x1 = west ? q.maxX - 3 : q.maxX - 13;
            for (int z = q.minZ + 3; z <= q.maxZ - 3; z += 4)
                for (int x = x0; x <= x1; x++)
                {
                    F_Floor(p, new IntVec3(x, 0, z), p.hi); F_Floor(p, new IntVec3(x, 0, z + 1), p.hi);
                    F_Floor(p, new IntVec3(x, 0, z + 2), p.lo);
                }
            for (int x = q.minX + 2; x <= q.maxX - 2; x += 2) Most(p, F("Sunflower"), x, q.minZ, 0.7f);
            int sx = west ? q.minX + 5 : q.maxX - 5;
            Put(p, F("GardenShed"), sx, q.minZ + 6);
            Put(p, F("WaterTrough"), sx, q.minZ + 10);
            Put(p, F("Bench"), sx + (west ? 3 : -3), q.minZ + 6);
            for (int z = q.minZ + 14; z <= q.maxZ - 4; z += 3) Most(p, F("GardenUrn"), sx, z, 0.4f);        // pots stood out in a row
            // (round 44) the potting bench by the shed, and the cold frames in a line beside the pots
            Put(p, F("PottingBench"), sx + (west ? 3 : -3), q.minZ + 10);
            for (int z = q.minZ + 14; z <= q.maxZ - 4; z += 3) Most(p, F("ColdFrame"), sx + (west ? 3 : -3), z, 0.8f);
        }

        // ---------------------------------------------------------------- THE GLASS GARDEN
        // "A garden of flowers made of glass on a floor of glass sand, each flower with a small light in its cup. It
        // tinkles when the water moves." Laid out as one great glass flower, seen from above: eight petal-shaped beds of
        // mirror round the hole, every one set thick with glass flowers (the light-eater's: their lights are drunk) and a
        // path of sand down its midrib; at the heart a ring of bell jars, each over a flower; round the flower a ring walk
        // with columns and glass chimes hung on crooks; and out at the corners the old glasshouses, their frames mostly
        // fallen, cloches set out in rows on the staging, and glass flowers self-seeded all about.
        // (round 589) Who kept it: a glass skep at the outer tip of each petal bed, its glass bees still inside; a glass
        // watering can stood by each bench on the ring walk; a glass birdbath where each glasshouse path leaves the walk;
        // and in every glasshouse, at its far end, the glassblower's bench, where the flowers were made.
        static void GlassGardenLayout(PitPlan p)
        {
            p.ownExtras = true;
            foreach (IntVec3 c in p.map.AllCells) p.Floor(c, p.main);
            ThingDef flower = F("GlassFlower"), cloche = F("GlassCloche"), chimes = F("GlassChimes");
            ThingDef skep = F("GlassSkep"), can = F("GlassWateringCan"), bath = F("GlassBirdbath"), blower = F("GlassblowerBench");
            float a0 = Rand.Range(0f, 45f), petalAt = 38f, len = 24f, wid = 10f;
            for (int k = 0; k < 8; k++)
            {
                Vector3 dir = Vector3Utility.FromAngleFlat(a0 + k * 45f), side = new Vector3(dir.z, 0f, -dir.x), o = p.MidV + dir * petalAt;
                p.Disc(o, len + 1f, delegate(IntVec3 c)
                {
                    Vector3 d = p.V(c) - o; float u = F_Dot(d, dir) / len, v = F_Dot(d, side) / wid, e = u * u + v * v;
                    if (e > 1f || p.Middle(c)) return;
                    p.Floor(c, p.hi);
                    if (Mathf.Abs(F_Dot(d, side)) < 0.8f) { p.Floor(c, p.main); return; }                   // the midrib path
                    if (e < 0.85f && c.z % 4 == 0 && (c.x + (c.z % 8 == 0 ? 0 : 2)) % 4 == 0) Most(p, flower, c.x, c.z, 0.9f);
                });
                if (skep != null && Chance(0.6f)) { IntVec3 t = (o + dir * (len + 3f)).ToIntVec3(); if (p.In(t) && !p.Middle(t)) Put(p, skep, t.x, t.z); }      // (round 589) the glass skep at the petal's tip
            }
            // the heart: a disc of mirror, bell jars in a ring
            p.Disc(p.MidV, 14f, delegate(IntVec3 c) { if (!p.Middle(c)) p.Floor(c, p.hi); });
            for (float a = 0f; a < 360f; a += 22.5f) { IntVec3 c = At(p, a + a0 + 11.25f, 11.5f); Put(p, cloche, c.x, c.z); }
            // the ring walk: columns, chimes between
            float ring = 66f;
            p.Ring(p.MidV, ring, 0, 0f, delegate(IntVec3 c) { p.Disc(p.V(c), 1.6f, delegate(IntVec3 d) { if (!p.Solid(d) && !p.Middle(d)) p.Floor(d, p.hi); }); });
            for (float a = 0f; a < 360f; a += 5f)
            {
                IntVec3 c = At(p, a, ring + 3f);
                if (Mathf.RoundToInt(a) % 30 == 0) Post(p, c); else if (Mathf.RoundToInt(a) % 10 == 5) Put(p, chimes, c.x, c.z);
            }
            for (int k = 0; k < 8; k++)
            {
                IntVec3 c = At(p, a0 + 22.5f + k * 45f, ring - 3f); Put(p, F("Bench"), c.x, c.z);
                if (can != null) { IntVec3 w = At(p, a0 + 22.5f + k * 45f + 2.5f, ring - 3f); Put(p, can, w.x, w.z); }       // (round 589) its watering can
            }
            // the old glasshouses at the corners, their frames mostly fallen
            foreach (int sx in new[] { -1, 1 })
                foreach (int sz in new[] { -1, 1 })
                {
                    if (Chance(0.15f)) continue;
                    bool alongX = Chance(0.5f);
                    int w = alongX ? 26 : 12, h = alongX ? 12 : 26;
                    IntVec3 cc = F_C(p, sx * 84, sz * 84);
                    Strip(p, p.MidV + new Vector3(sx, 0f, sz).normalized * ring, p.V(cc), 2f, p.hi);                  // the path out to it
                    if (bath != null) { IntVec3 b = (p.MidV + new Vector3(sx, 0f, sz).normalized * (ring + 9f) + new Vector3(sz, 0f, -sx).normalized * 3f).ToIntVec3(); if (p.In(b)) Put(p, bath, b.x, b.z); }     // (round 589) the birdbath beside it
                    CellRect gh = new CellRect(cc.x - w / 2, cc.z - h / 2, w, h);
                    foreach (IntVec3 c in gh) F_Floor(p, c, p.hi);
                    foreach (IntVec3 c in gh.EdgeCells) if ((c.x + c.z) % 3 == 0 && Chance(0.55f)) Post(p, c);
                    for (int t = 2; t < (alongX ? w : h) - 2; t += 2)
                        foreach (int o in new[] { -2, 2 })
                        {
                            IntVec3 c = alongX ? new IntVec3(gh.minX + t, 0, cc.z + o) : new IntVec3(cc.x + o, 0, gh.minZ + t);
                            if (Chance(0.7f)) Put(p, Chance(0.75f) ? cloche : flower, c.x, c.z);
                        }
                    if (blower != null) { IntVec3 bb = alongX ? new IntVec3(sx > 0 ? gh.maxX - 2 : gh.minX + 2, 0, cc.z) : new IntVec3(cc.x, 0, sz > 0 ? gh.maxZ - 2 : gh.minZ + 2); Put(p, blower, bb.x, bb.z); }     // (round 589) the glassblower's bench at its far end
                    // broken panes: a scatter of the mirror floor round it, a column or two lying where it fell
                    p.Disc(p.V(cc), 18f, delegate(IntVec3 c) { if (!gh.Contains(c) && Chance(0.12f)) F_Floor(p, c, p.hi); });
                }
            // flowers that seeded themselves outside the beds
            for (int k = 0; k < 22; k++)
            {
                Vector3 at = p.MidV + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(ring + 8f, p.Reach - 4f);
                int m = Rand.Range(2, 6);
                for (int i = 0; i < m; i++) { IntVec3 c = (at + new Vector3(Rand.Range(-3f, 3f), 0f, Rand.Range(-3f, 3f))).ToIntVec3(); Put(p, flower, c.x, c.z); }
            }
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            // (round 394) inside the ring walk between the petal beds, glass flowers gone to seed; out on the sand beyond
            // it, panes the glasshouses lost, carried off and dropped. Only on the plain glass sand, off every bed and path.
            {
                ThingDef seeds = F("GlassSeedheads"), panes = F("FallenPanes");
                for (int gx = 4; gx < p.map.Size.x - 4; gx += 6)
                    for (int gz = 4; gz < p.map.Size.z - 4; gz += 6)
                    {
                        IntVec3 c = new IntVec3(gx + Rand.RangeInclusive(-2, 2), 0, gz + Rand.RangeInclusive(-2, 2));
                        if (!p.In(c) || p.Solid(c) || c.GetEdifice(p.map) != null || p.Middle(c) || c.GetTerrain(p.map) != p.main) continue;
                        float r = (p.V(c) - p.MidV).magnitude;
                        if (r < 17f || (r > ring - 5f && r < ring + 6f)) continue;                       // the heart, the ring walk
                        bool inBed = false;
                        for (int k = 0; k < 8 && !inBed; k++)
                        {
                            Vector3 dir = Vector3Utility.FromAngleFlat(a0 + k * 45f), side = new Vector3(dir.z, 0f, -dir.x), d = p.V(c) - (p.MidV + dir * petalAt);
                            float u = F_Dot(d, dir) / (len + 2f), v = F_Dot(d, side) / (wid + 2f);
                            if (u * u + v * v <= 1f) inBed = true;                                       // a petal bed and its midrib
                        }
                        if (inBed) continue;
                        ThingDef t = r < ring ? seeds : panes;
                        if (t == null || !Chance(r < ring ? 0.7f : 0.5f) || !G_Room(p, t, c, 1) || !G_Joined(p, c, 60)) continue;
                        Put(p, t, c.x, c.z);
                    }
            }
            // (round 534) still a twentieth bare, the plain glass sand: between the petal beds inside the ring walk, glass
            // toadstools in a ring, each with a light under its cap; out on the sand beyond the walk, glass gourds lying in
            // patches where they were grown and left, and clumps of glass reeds with lit tips that ring when the water
            // moves. Wherever nothing stands within six cells
            {
                ThingDef toad = F("GlassToadstools"), gourd = F("GlassGourds"), reed = F("GlassReeds");
                for (int gz = 6; toad != null && gourd != null && reed != null && gz < p.map.Size.z - 6; gz += 4)
                    for (int gx = 6; gx < p.map.Size.x - 6; gx += 4)
                    {
                        IntVec3 c = new IntVec3(gx + Rand.RangeInclusive(-1, 1), 0, gz + Rand.RangeInclusive(-1, 1));
                        if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                        if (c.InHorDistOf(p.mid, p.keep + 4f) || c.GetTerrain(p.map) != p.main) continue;
                        float r = (p.V(c) - p.MidV).magnitude;
                        if (r < 17f || (r > ring - 4f && r < ring + 5f)) continue;
                        bool inBed = false;
                        for (int k = 0; k < 8 && !inBed; k++)
                        {
                            Vector3 dir = Vector3Utility.FromAngleFlat(a0 + k * 45f), side = new Vector3(dir.z, 0f, -dir.x), d = p.V(c) - (p.MidV + dir * petalAt);
                            float u = F_Dot(d, dir) / (len + 1f), v = F_Dot(d, side) / (wid + 1f);
                            if (u * u + v * v <= 1f) inBed = true;
                        }
                        if (inBed || H_Near(p, c, r < ring ? 4 : 6) > 0 || !Chance(0.7f)) continue;
                        ThingDef what = r < ring ? toad : Chance(0.5f) ? gourd : reed;
                        if (!G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                        Put(p, what, c.x, c.z);
                    }
            }
        }
    }
}
