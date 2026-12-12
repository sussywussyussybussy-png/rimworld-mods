using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Noise;

// THE LAYERS' SHAPES (the user, 9 Dec: "Each layer is still fundamentally the same.. it just has different plants. Make
// every layer super different and give them structures and layouts"). Every place in the cesspit had the same floor of
// noise, the same rough wall of rock round it and its own things scattered at random. Now each place has a shape of its
// own, from a library of layouts, each set to suit the place:
//
//   natural:  caves, canyons, archipelago, lake, rivers, pillar forest, crevasses, craters, shelf (stepped cliffs),
//             waves (curtains), mirror and kaleidoscope (symmetry), skeleton (a giant's spine and ribs), organic
//             (veins and chambers, or tentacles), spiral, wheel (rings and spokes), terraces (an amphitheatre)
//   built:    streets (a drowned town), nave (a cathedral or hall with colonnades, side chapels and an apse), complex
//             (corridors with rooms off them), rows, maze, garden (a formal parterre), tanks (pools or tanks in a
//             grid), lattice (small boxes in a grid: cages, stalls, bays), domes (round rooms joined by paths), oval (a
//             rink), hulls (wrecks), canal (with locks), courtyards
//
// A layout lays the floor, the walls and the rock, and lists SLOTS: the cells where the place's own feature belongs in
// that shape (a cradle in each nursery room, a ward bed along each ward, a statue between the columns), which the
// generator fills before scattering anything at random. The middle (the hole) is always left open, and afterwards
// every open part of the map is joined to the middle (Connect), so no diver can land somewhere shut in.
//
// Built walls are the game's own walls of the place's stone (its blocks), with gaps for doors. Not tested in the game.
// C# 5.

namespace OpenSeas
{
    public class PitPlan
    {
        public Map map;
        public IntVec3 mid;
        public int W, H;
        public TerrainDef main, hi, lo, pool;
        public ThingDef rock, stuff;
        public ThingDef spire;          // round 1553: the place's spire rock (the glass forest's glass), for a pillar forest's pillars; else rock
        public readonly List<IntVec3> slots = new List<IntVec3>();
        public readonly List<CellRect> rooms = new List<CellRect>();        // Complex's rooms, walls included (furnished after, by place)
        public readonly List<bool> roomDoorNorth = new List<bool>();
        public bool ownExtras;                                              // set by a place's own layout (<Key>Layout) that does its own touches, so Extras skips it
        public readonly List<IntVec3> doors = new List<IntVec3>();          // the doorways Gap cut, kept clear of furniture (PitPlaces.ClearDoors)
        public float keep = 8f;         // the middle left open for the hole

        public bool In(IntVec3 c) { return c.x >= 1 && c.z >= 1 && c.x < W - 1 && c.z < H - 1; }
        public bool Middle(IntVec3 c) { return c.InHorDistOf(mid, keep); }

        public void Floor(IntVec3 c, TerrainDef t) { if (t != null && c.InBounds(map)) map.terrainGrid.SetTerrain(c, t); }

        public void Rock(IntVec3 c)
        {
            if (rock == null || !In(c) || Middle(c) || c.GetEdifice(map) != null) return;
            GenSpawn.Spawn(rock, c, map);
        }

        // round 1553: a pillar of the place's spire rock (the glass forest's glass spires), or of its rock if it has none
        public void Spire(IntVec3 c)
        {
            if (spire == null) { Rock(c); return; }
            if (!In(c) || Middle(c) || c.GetEdifice(map) != null) return;
            GenSpawn.Spawn(spire, c, map);
        }

        public void Wall(IntVec3 c)
        {
            if (!In(c) || Middle(c) || c.GetEdifice(map) != null) return;
            if (stuff == null) { Rock(c); return; }
            Thing w = ThingMaker.MakeThing(ThingDefOf.Wall, stuff);
            GenSpawn.Spawn(w, c, map);
        }

        // a wall or a rock, as the layout asks
        public void Solid(IntVec3 c, bool built) { if (built) Wall(c); else Rock(c); }

        public void Clear(IntVec3 c)
        {
            if (!c.InBounds(map)) return;
            Building b = c.GetEdifice(map);
            if (b == null) return;
            if (b.def.destroyable) b.Destroy(DestroyMode.Vanish);
            else b.DeSpawn(DestroyMode.Vanish);       // a wreck and the like can't be destroyed: lift it out of the way instead
        }

        public bool Solid(IntVec3 c)
        {
            Building b = c.GetEdifice(map);
            return b != null && b.def.passability == Traversability.Impassable;
        }

        public void Slot(IntVec3 c) { if (In(c) && !Middle(c)) slots.Add(c); }

        // ---- shapes
        public void Disc(Vector3 c, float r, Action<IntVec3> act)
        {
            int x0 = Mathf.FloorToInt(c.x - r), x1 = Mathf.CeilToInt(c.x + r), z0 = Mathf.FloorToInt(c.z - r), z1 = Mathf.CeilToInt(c.z + r);
            for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x + 0.5f - c.x, dz = z + 0.5f - c.z;
                    if (dx * dx + dz * dz <= r * r) { IntVec3 cell = new IntVec3(x, 0, z); if (cell.InBounds(map)) act(cell); }
                }
        }

        public void Line(Vector3 a, Vector3 b, float width, Action<IntVec3> act)
        {
            float len = (b - a).magnitude;
            int n = Mathf.Max(1, Mathf.CeilToInt(len * 2f));
            HashSet<IntVec3> done = new HashSet<IntVec3>();
            for (int i = 0; i <= n; i++)
            {
                Vector3 p = Vector3.Lerp(a, b, i / (float)n);
                if (width <= 1.01f)
                {
                    IntVec3 c = new IntVec3(Mathf.FloorToInt(p.x), 0, Mathf.FloorToInt(p.z));
                    if (c.InBounds(map) && done.Add(c)) act(c);
                }
                else Disc(p, width / 2f, delegate(IntVec3 c) { if (done.Add(c)) act(c); });
            }
        }

        // a ring of radius r, `gaps` openings each about gapCells wide
        public void Ring(Vector3 c, float r, int gaps, float gapCells, Action<IntVec3> act)
        {
            float[] at = new float[gaps];
            float start = Rand.Range(0f, 360f);
            for (int i = 0; i < gaps; i++) at[i] = start + i * 360f / Mathf.Max(1, gaps) + Rand.Range(-15f, 15f);
            float gapDeg = gapCells / Mathf.Max(1f, r) * Mathf.Rad2Deg;
            int n = Mathf.CeilToInt(Mathf.PI * 2f * r * 1.6f);
            HashSet<IntVec3> done = new HashSet<IntVec3>();
            for (int i = 0; i < n; i++)
            {
                float a = i * 360f / n;
                bool gap = false;
                for (int g = 0; g < gaps; g++) if (Mathf.Abs(Mathf.DeltaAngle(a, at[g])) < gapDeg / 2f) gap = true;
                if (gap) continue;
                Vector3 p = c + Vector3Utility.FromAngleFlat(a) * r;
                IntVec3 cell = new IntVec3(Mathf.FloorToInt(p.x), 0, Mathf.FloorToInt(p.z));
                if (cell.InBounds(map) && done.Add(cell)) act(cell);
            }
        }

        // a room: walls round the rect (built or rock), floor inside, `doors` gaps of two cells on its sides, `broken`
        // the chance a wall cell is missing
        public void Box(CellRect r, bool built, TerrainDef floor, int doors, float broken)
        {
            if (floor != null) foreach (IntVec3 c in r) Floor(c, floor);
            List<IntVec3> edge = new List<IntVec3>(r.EdgeCells);
            HashSet<IntVec3> open = new HashSet<IntVec3>();
            for (int d = 0; d < doors && edge.Count > 0; d++)
            {
                for (int t = 0; t < 20; t++)
                {
                    IntVec3 c = edge[Rand.Range(0, edge.Count)];
                    bool corner = (c.x == r.minX || c.x == r.maxX) && (c.z == r.minZ || c.z == r.maxZ);
                    if (corner) continue;
                    open.Add(c);
                    IntVec3 next = c.x == r.minX || c.x == r.maxX ? c + IntVec3.North : c + IntVec3.East;
                    if (r.Contains(next) && edge.Contains(next)) open.Add(next);
                    break;
                }
            }
            foreach (IntVec3 c in edge) if (!open.Contains(c) && !Rand.Chance(broken)) Solid(c, built);
        }

        public void Rim(float thick)
        {
            Perlin rim = new Perlin(0.08, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            // round 63: the rock never fills a doorway, nor the cell either side of one (a terrace house at the edge had
            // both its doors filled and was shut)
            HashSet<IntVec3> guard = new HashSet<IntVec3>();
            foreach (IntVec3 d in doors) { guard.Add(d); for (int i = 0; i < 4; i++) guard.Add(d + GenAdj.CardinalDirections[i]); }
            foreach (IntVec3 c in map.AllCells)
            {
                int e = Mathf.Min(Mathf.Min(c.x, W - 1 - c.x), Mathf.Min(c.z, H - 1 - c.z));
                if (e < thick + (float)rim.GetValue(c.x, 0, c.z) * 3f && rock != null && c.GetEdifice(map) == null && (e < 2 || !guard.Contains(c))) GenSpawn.Spawn(rock, c, map);
            }
            // round 51: spurs of rock run in from the rim here and there, tapering, so the edge is a coast and not a wall
            int spurs = (W + H) / 25;
            for (int k = 0; k < spurs; k++)
            {
                int side = Rand.Range(0, 4);
                Vector3 at = side == 0 ? new Vector3(Rand.Range(8f, W - 8f), 0f, 1f) : side == 1 ? new Vector3(Rand.Range(8f, W - 8f), 0f, H - 2f)
                    : side == 2 ? new Vector3(1f, 0f, Rand.Range(8f, H - 8f)) : new Vector3(W - 2f, 0f, Rand.Range(8f, H - 8f));
                float ang = (side == 0 ? 0f : side == 1 ? 180f : side == 2 ? 90f : 270f) + Rand.Range(-30f, 30f);
                Vector3 dir = Vector3Utility.FromAngleFlat(ang);
                float len = Rand.Range(6f, 14f);
                // (round 83) a spur stops at the first built thing it comes to: it ran on through a terrace house's
                // front wall and split its parlour, and the room it cut off was shut
                for (float u = 0f; u < len; u += 0.7f)
                {
                    bool built = false;
                    Disc(at + dir * u, Mathf.Lerp(1.6f, 0.4f, u / len), delegate(IntVec3 c) { Building ed = c.GetEdifice(map); if (ed != null && ed.def != rock) built = true; });
                    if (built) break;
                    Disc(at + dir * u, Mathf.Lerp(1.6f, 0.4f, u / len), delegate(IntVec3 c) { if (!guard.Contains(c)) Rock(c); });
                }
            }
            CoastPockets(thick + 18f);
        }

        // Round 59: where a building stands close to the edge (a small map), the rim and its spurs can cut the strip of
        // ground outside its walls into pieces nobody can walk to. A piece that touches the rock, lies wholly within the
        // coast and has nothing in it is only a cut-off bit of silt: it becomes part of the coast. (A yard with something
        // in it is left for the joining-up, which cuts a way in. Furniture round its edge does not count: Unshut has
        // already opened every pocket that furniture shut, so what bounds one here is a wall, or a wall of glass panes.)
        void CoastPockets(float band)
        {
            if (rock == null) return;
            bool[] seen = new bool[W * H];
            Queue<IntVec3> q = new Queue<IntVec3>();
            q.Enqueue(mid); seen[mid.z * W + mid.x] = true;
            while (q.Count > 0)
            {
                IntVec3 c = q.Dequeue();
                for (int i = 0; i < 4; i++)
                {
                    IntVec3 n = c + GenAdj.CardinalDirections[i];
                    if (!n.InBounds(map) || seen[n.z * W + n.x] || !n.Standable(map)) continue;
                    seen[n.z * W + n.x] = true; q.Enqueue(n);
                }
            }
            List<IntVec3> piece = new List<IntVec3>();
            foreach (IntVec3 s in map.AllCells)
            {
                if (seen[s.z * W + s.x] || !s.Standable(map)) continue;
                piece.Clear();
                bool coast = true, touches = false, furnished = false;
                seen[s.z * W + s.x] = true; q.Enqueue(s);
                while (q.Count > 0)
                {
                    IntVec3 c = q.Dequeue();
                    piece.Add(c);
                    int e = Mathf.Min(Mathf.Min(c.x, W - 1 - c.x), Mathf.Min(c.z, H - 1 - c.z));
                    if (e > band) coast = false;
                    Building inside = c.GetEdifice(map);
                    if (inside != null && inside.def.defName.StartsWith("OS_PitFeature")) furnished = true;
                    for (int i = 0; i < 4; i++)
                    {
                        IntVec3 n = c + GenAdj.CardinalDirections[i];
                        if (!n.InBounds(map)) continue;
                        Building b = n.GetEdifice(map);
                        if (b != null && b.def == rock) touches = true;
                        if (seen[n.z * W + n.x] || !n.Standable(map)) continue;
                        seen[n.z * W + n.x] = true; q.Enqueue(n);
                    }
                }
                if (!coast || !touches) continue;
                // (round 72) a furnished piece is left for the joining-up, unless it is only a crumb of a few cells the rim's
                // rock closed round a piece of furniture: nobody could have got to that, and a cut through the rock for it
                // would only leave a notch in the coast
                bool crumb = piece.Count <= 8;
                if (furnished && !crumb) continue;
                for (int i = 0; i < piece.Count; i++)
                {
                    if (Middle(piece[i])) continue;
                    Building inside = piece[i].GetEdifice(map);
                    if (inside != null && crumb && inside.def.defName.StartsWith("OS_PitFeature")) { inside.Destroy(DestroyMode.Vanish); inside = null; }
                    if (inside == null) GenSpawn.Spawn(rock, piece[i], map);
                }
            }
        }

        public void NoiseFloor(float freq)
        {
            Perlin n = new Perlin(freq, 2.0, 0.5, 4, Rand.Int, QualityMode.Medium);
            foreach (IntVec3 c in map.AllCells)
            {
                float d = (float)n.GetValue(c.x, 0, c.z);
                Floor(c, d > 0.35f ? hi : d < -0.4f ? lo : main);
            }
        }

        public CellRect Inset(int m) { return new CellRect(m, m, W - 2 * m, H - 2 * m); }
        public Vector3 V(IntVec3 c) { return new Vector3(c.x + 0.5f, 0f, c.z + 0.5f); }
        public Vector3 MidV { get { return V(mid); } }
        public float Reach { get { return Mathf.Min(W, H) * 0.5f - 6f; } }
    }

    public static partial class PitLayouts
    {
        // ---------------------------------------------------------------- which shape each place has
        public static bool Lay(PitPlan p, string key)
        {
            if (!LayBase(p, key)) return false;
            if (!p.ownExtras) Extras(p, key);
            return true;
        }

        // rounds 94-96: a touch of the place itself on top of its layout
        static void Extras(PitPlan p, string key)
        {
            switch (key)
            {
                case "Station":
                    // the line the lit train runs along (PitStir): a cleared way the width of the layer, two rails of the
                    // high floor, a post for a signal every so often
                    int z = p.mid.z + p.H / 5;
                    for (int x = 2; x < p.W - 2; x++)
                        for (int k = -2; k <= 2; k++)
                        {
                            IntVec3 c = new IntVec3(x, 0, z + k);
                            if (!p.In(c)) continue;
                            p.Clear(c);
                            p.Floor(c, Mathf.Abs(k) == 1 ? p.hi : p.lo);
                        }
                    for (int x = 12; x < p.W - 12; x += 24) Post(p, new IntVec3(x, 0, z + 4));
                    break;
                case "Kelp":
                    // ripples in the sand between the rows of kelp: thin bands of the low floor
                    for (int zz = 6; zz < p.H - 6; zz += 3)
                        for (int x = 4; x < p.W - 4; x++)
                        {
                            IntVec3 c = new IntVec3(x, 0, zz + Mathf.RoundToInt(Mathf.Sin(x * 0.2f + zz) * 1.2f));
                            if (p.In(c) && !p.Solid(c) && Chance(0.5f)) p.Floor(c, p.lo);
                        }
                    break;
                case "City":
                // (TownHall: its own layout places the real things now)
                case "Lava":
                    // round 98: columns of black basalt stand along the lava rivers
                    foreach (IntVec3 c in p.map.AllCells)
                    {
                        if (!Chance(0.012f) || p.Solid(c) || c.GetTerrain(p.map) == (p.pool ?? p.lo)) continue;
                        bool bank = false;
                        for (int k = 0; k < 8 && !bank; k++) { IntVec3 o = c + GenAdj.AdjacentCells[k]; bank = o.InBounds(p.map) && o.GetTerrain(p.map) == (p.pool ?? p.lo); }
                        if (bank) p.Disc(p.V(c), Rand.Range(0.6f, 1.3f), delegate(IntVec3 d) { if (d.GetTerrain(p.map) != (p.pool ?? p.lo)) p.Rock(d); });
                    }
                    break;
                case "Brinicle":
                    // round 99: brinicles: thin spires of ice-rock hanging down in lines, each tapering off
                    for (int k = 0; k < (p.W * p.H) / 2500; k++)
                    {
                        Vector3 at = new Vector3(Rand.Range(10f, p.W - 10f), 0f, Rand.Range(10f, p.H - 10f));
                        Vector3 d = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f));
                        for (int s = 0; s < Rand.Range(3, 8); s++) if (Chance(0.8f)) p.Rock((at + d * s).ToIntVec3());
                    }
                    break;
                case "Vents":
                    // round 100: chimneys: little rings of rock round a hollow of the low floor, a gap on one side
                    for (int k = 0; k < (p.W * p.H) / 1800; k++)
                    {
                        Vector3 at = new Vector3(Rand.Range(10f, p.W - 10f), 0f, Rand.Range(10f, p.H - 10f));
                        if (p.Solid(at.ToIntVec3()) || p.Middle(at.ToIntVec3())) continue;
                        p.Floor(at.ToIntVec3(), p.lo);
                        p.Ring(at, 1.5f, 1, 1.5f, delegate(IntVec3 c) { p.Rock(c); });
                    }
                    break;
                case "WhaleFall":
                    // round 101: the bones are furred with mats of the low floor where the bone-eaters work
                    ThingDef bone = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_Rib");
                    if (bone != null)
                        foreach (Thing t in p.map.listerThings.ThingsOfDef(bone))
                            if (Chance(0.3f)) p.Disc(t.Position.ToVector3Shifted(), Rand.Range(1.2f, 2.2f), delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, p.lo); });
                    break;
                case "Ice":
                    // round 102: pressure ridges: rows of broken ice-rock heaved up across the layer, one way
                    float ridge = Rand.Range(0f, 180f);
                    for (int k = 0; k < (p.W + p.H) / 40; k++)
                    {
                        Vector3 a = new Vector3(Rand.Range(10f, p.W - 10f), 0f, Rand.Range(10f, p.H - 10f));
                        Vector3 d = Vector3Utility.FromAngleFlat(ridge + Rand.Range(-15f, 15f));
                        float len = Rand.Range(12f, 30f);
                        for (float u = 0f; u < len; u += 1f) if (Chance(0.55f)) p.Rock((a + d * u + Vector3Utility.FromAngleFlat(ridge + 90f) * Rand.Range(-0.6f, 0.6f)).ToIntVec3());
                    }
                    break;
                case "Library":
                    // round 103: shelves still stand against the stacks' walls: small bookcases of swollen wood, backs to
                    // the wall, here and there through the maze
                    ThingDef shelf = DefDatabase<ThingDef>.GetNamedSilentFail("BookcaseSmall");
                    ThingDef wood = DefDatabase<ThingDef>.GetNamedSilentFail("WoodLog");
                    if (shelf != null && wood != null && shelf.size.x == 1 && shelf.size.z == 1)
                        foreach (IntVec3 c in p.map.AllCells)
                        {
                            if (!Chance(0.03f) || !p.In(c) || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null || !c.Standable(p.map)) continue;
                            for (int d = 0; d < 4; d++)
                            {
                                IntVec3 back = c + GenAdj.CardinalDirections[d];
                                if (!p.Solid(back)) continue;
                                GenSpawn.Spawn(ThingMaker.MakeThing(shelf, wood), c, p.map, new Rot4(d).Opposite);
                                break;
                            }
                        }
                    break;
                case "Hospital":
                    // round 104: the wards and the operating rooms are tiled
                    TerrainDef tile = DefDatabase<TerrainDef>.GetNamedSilentFail("SterileTile");
                    if (tile != null) foreach (IntVec3 c in p.Inset(10)) if (c.GetTerrain(p.map) == p.main) p.Floor(c, tile);
                    break;
                case "Sulphur":
                    // round 105: crusts of the high floor round the sulphur pools
                    if (p.pool != null)
                        foreach (IntVec3 c in p.map.AllCells)
                        {
                            if (c.GetTerrain(p.map) == p.pool) continue;
                            for (int k = 0; k < 8; k++)
                            {
                                IntVec3 o = c + GenAdj.AdjacentCells[k];
                                if (o.InBounds(p.map) && o.GetTerrain(p.map) == p.pool) { p.Floor(c, p.hi); break; }
                            }
                        }
                    break;
                // (round 106's one long screen wall across the hall is gone: each screening room has its own screen, Auditoria)
                case "Bandstand":
                    // round 107: the bandstand round the hole: eight posts on a ring of the high floor
                    p.Ring(p.MidV, 10f, 0, 0f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, p.hi); });
                    for (int k = 0; k < 8; k++) Post(p, (p.MidV + Vector3Utility.FromAngleFlat(k * 45f + 22.5f) * 10f).ToIntVec3());
                    break;
                case "Eye":
                    // round 108: the eye's iris and pupil: a dark disc of the low floor round the hole, a ring of the high
                    // floor round that, flecked
                    p.Disc(p.MidV, 16f, delegate(IntVec3 c)
                    {
                        if (p.Solid(c)) return;
                        float d = (p.V(c) - p.MidV).magnitude;
                        if (d < 11f) p.Floor(c, p.lo);
                        else if (Chance(0.8f)) p.Floor(c, p.hi);
                    });
                    break;
                // (Boatyard: its own layout places the real things now)
                case "Graveyard":
                    // round 109: anchors lie about among the wrecks: a shank, a stock across its top, two flukes
                    for (int k = 0; k < (p.W * p.H) / 6000; k++)
                    {
                        IntVec3 a = new IntVec3(Rand.Range(12, p.W - 12), 0, Rand.Range(12, p.H - 12));
                        if (p.Middle(a) || p.Solid(a)) continue;
                        Rot4 r = Rot4.Random;
                        IntVec3 up = r.FacingCell, side = r.RighthandCell;
                        for (int s = 0; s < 5; s++) p.Wall(a + up * s);                                  // the shank
                        for (int s = -2; s <= 2; s++) p.Wall(a + up * 4 + side * s);                      // the stock
                        p.Wall(a + side); p.Wall(a - side); p.Wall(a + side * 2 + up); p.Wall(a - side * 2 + up);   // the flukes
                    }
                    break;
                case "Fossil":
                    // round 110: old bones weathered out of the canyon floor here and there
                    ThingDef fossil = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_Rib");
                    if (fossil != null)
                        foreach (IntVec3 c in p.map.AllCells)
                            if (Chance(0.004f) && p.In(c) && !p.Middle(c) && c.GetEdifice(p.map) == null && c.Standable(p.map)) GenSpawn.Spawn(fossil, c, p.map);
                    break;
                case "Clock":
                    // round 112: the hour marks: twelve columns round the face, the twelve, three, six and nine doubled
                    for (int h = 0; h < 12; h++)
                    {
                        Vector3 at = p.MidV + Vector3Utility.FromAngleFlat(h * 30f) * (p.Reach - 7f);
                        Post(p, at.ToIntVec3());
                        if (h % 3 == 0) Post(p, (at + Vector3Utility.FromAngleFlat(h * 30f) * 1.5f).ToIntVec3());
                    }
                    break;
                case "Mill":
                    // round 113: the millpond where the millrace ends, by the mill
                    if (p.pool != null) p.Disc(p.MidV + new Vector3(14f, 0f, 14f), 5f, delegate(IntVec3 c) { if (!p.Middle(c)) { p.Clear(c); p.Floor(c, p.pool); } });
                    break;
                // rounds 115-120
                case "Amber":
                    // drops of amber run down the canyon walls: blobs of the high floor against the rock
                    foreach (IntVec3 c in p.map.AllCells)
                        if (Chance(0.006f) && p.In(c) && !p.Solid(c) && Near(p, c, 1)) p.Disc(p.V(c), Rand.Range(1f, 1.8f), delegate(IntVec3 d) { if (!p.Solid(d)) p.Floor(d, p.hi); });
                    break;
                case "Apiary":
                    // the beekeeper's hut by the edge: a small broken room with one door
                    {
                        int hx = Chance(0.5f) ? 10 : p.W - 18, hz = Rand.Range(12, p.H - 20);
                        CellRect hut = new CellRect(hx, hz, 7, 6);
                        foreach (IntVec3 c in hut) p.Clear(c);
                        p.Box(hut, true, p.hi, 1, 0.1f);
                        p.Slot(hut.CenterCell);
                    }
                    break;
                case "Aquarium":
                    // the visitors' walk: a ring of the high floor round the middle, between the tanks
                    p.Ring(p.MidV, 13f, 0, 0f, delegate(IntVec3 c) { p.Disc(p.V(c), 1.2f, delegate(IntVec3 d) { if (!p.Solid(d)) p.Floor(d, p.hi); }); });
                    break;
                case "Aurora":
                    // a ring of standing stones off to one side, under the lights
                    {
                        Vector3 at = p.MidV + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * p.Reach * 0.55f;
                        for (int k = 0; k < 9; k++) p.Rock((at + Vector3Utility.FromAngleFlat(k * 40f) * 6f).ToIntVec3());
                        p.Slot(at.ToIntVec3());
                    }
                    break;
                // (Bakery: its own layout places the real ovens now)
                case "Ballroom":
                    // the dance floor: a chequer of the high and the main floor under the middle of the hall
                    p.Disc(p.MidV, 22f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, ((c.x / 2) + (c.z / 2)) % 2 == 0 ? p.hi : p.main); });
                    break;
                // ---- the rest of the places' own structures
                case "Barber":
                    // shop floors chequered black and white, a striped pole at each
                    for (int k = 0; k < 3; k++) { Vector3 at = PlaceSpot(p, 14, 10f); Chequer(p, at, 4.5f); Post(p, (at + new Vector3(4f, 0f, 0f)).ToIntVec3()); }
                    BarberRooms(p);
                    break;
                // (Bath: its own layout places the real things now)
                case "BellField":
                    // bell frames: two posts with the bell's hollow between
                    for (int k = 0; k < 6; k++)
                    {
                        Vector3 at = PlaceSpot(p, 12, 8f), side = Vector3Utility.FromAngleFlat(Rand.Range(0, 2) * 90f);
                        Post(p, (at + side * 2f).ToIntVec3()); Post(p, (at - side * 2f).ToIntVec3()); Pad(p, at, 1.2f, p.lo);
                    }
                    break;
                case "Bloom":
                    // flower beds: petals of the high floor round a dark heart
                    for (int k = 0; k < 6; k++)
                    {
                        Vector3 at = PlaceSpot(p, 12, 8f);
                        for (int q = 0; q < 5; q++) Pad(p, at + Vector3Utility.FromAngleFlat(q * 72f) * 2.2f, 1.3f, p.hi);
                        Pad(p, at, 1.1f, p.lo);
                    }
                    break;
                case "Bone":
                    // ribcages: two rows of curved ribs
                    for (int k = 0; k < 3; k++)
                    {
                        Vector3 at = PlaceSpot(p, 16, 12f), up = Vector3Utility.FromAngleFlat(Rand.Range(0, 4) * 90f), side = new Vector3(up.z, 0f, -up.x);
                        for (int s = -3; s <= 3; s++) { p.Rock((at + up * (s * 2f) + side * 3f).ToIntVec3()); p.Rock((at + up * (s * 2f) - side * 3f).ToIntVec3()); }
                    }
                    break;
                // (Brewery: its own layout has the copper, the tuns and the cellar now, BreweryLayout)
                case "BrineLake":
                    // a jetty out over the lake, posts down its sides
                    {
                        Vector3 dir = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)), side = new Vector3(dir.z, 0f, -dir.x);
                        Vector3 a = p.MidV + dir * (p.Reach * 0.9f), b = p.MidV + dir * (p.keep + p.Reach * 0.25f);
                        p.Line(a, b, 2.5f, delegate(IntVec3 c) { if (!p.Middle(c)) { p.Clear(c); p.Floor(c, p.hi); } });
                        for (float u = 0f; u < (a - b).magnitude; u += 4f) { Post(p, (b + dir * u + side * 2.2f).ToIntVec3()); Post(p, (b + dir * u - side * 2.2f).ToIntVec3()); }
                    }
                    break;
                case "Canal":
                    // mooring bollards along the water's edge
                    if (p.pool != null)
                        foreach (IntVec3 c in p.map.AllCells)
                        {
                            if (!Chance(0.015f) || c.GetTerrain(p.map) != p.pool) continue;
                            IntVec3 n = c + GenAdj.CardinalDirections[Rand.Range(0, 4)];
                            if (n.InBounds(p.map) && n.GetTerrain(p.map) != p.pool && !p.Solid(n)) Post(p, n);
                        }
                    break;
                case "Chemist":
                    // the green cross: a great plus of the high floor
                    {
                        Vector3 at = PlaceSpot(p, 16, 12f);
                        Strip(p, at + new Vector3(-6f, 0f, 0f), at + new Vector3(6f, 0f, 0f), 3f, p.hi);
                        Strip(p, at + new Vector3(0f, 0f, -6f), at + new Vector3(0f, 0f, 6f), 3f, p.hi);
                    }
                    break;
                case "Curtain":
                    // tassels: a row of posts hung across the far side
                    for (int x = 10; x < p.W - 10; x += 5) Post(p, new IntVec3(x, 0, p.mid.z + (int)(p.Reach * 0.7f)));
                    break;
                case "Dairy":
                    // milking stalls: short walls in a row, open at the front
                    for (int k = 0; k < 2; k++)
                    {
                        Vector3 at = PlaceSpot(p, 18, 12f);
                        for (int s = -3; s <= 3; s++) for (int d = 0; d < 3; d++) p.Wall((at + new Vector3(s * 3f, 0f, d)).ToIntVec3());
                        PadRect(p, RectAt(at + new Vector3(0f, 0f, 1f), 20, 4), p.hi);
                    }
                    break;
                case "Dark":
                    // sinkholes where even the dark is darker
                    for (int k = 0; k < 8; k++) Pad(p, PlaceSpot(p, 10, 8f), Rand.Range(2f, 3.2f), p.lo);
                    break;
                case "DrownedSky":
                    // fallen clouds: heaped banks of the high floor
                    for (int k = 0; k < 4; k++)
                    {
                        Vector3 at = PlaceSpot(p, 14, 10f);
                        for (int q = 0; q < 4; q++) Pad(p, at + new Vector3(Rand.Range(-4f, 4f), 0f, Rand.Range(-2f, 2f)), Rand.Range(2f, 3.2f), p.hi);
                    }
                    break;
                // (Exchange: its own layout places the real things now)
                case "Fair":
                    // the helter-skelter: a little tower, its slide winding round it
                    {
                        Vector3 at = PlaceSpot(p, 16, 14f);
                        for (float a = 0f; a < 720f; a += 6f) Pad(p, at + Vector3Utility.FromAngleFlat(a) * (3f + a / 240f), 0.7f, p.hi);
                        p.Ring(at, 1.8f, 1, 1.5f, delegate(IntVec3 c) { p.Wall(c); });
                    }
                    break;
                case "FireStation":
                    // the drill yard and the hose tower
                    {
                        Vector3 at = PlaceSpot(p, 20, 16f);
                        PadRect(p, RectAt(at, 14, 9), p.hi);
                        Hut(p, at + new Vector3(9f, 0f, 0f), 4, 4, 1, 0f);
                    }
                    break;
                case "Garage":
                    // inspection pits: long dark slots in the floor
                    for (int k = 0; k < 6; k++) { Vector3 at = PlaceSpot(p, 12, 8f); PadRect(p, Chance(0.5f) ? RectAt(at, 2, 6) : RectAt(at, 6, 2), p.lo); }
                    break;
                case "Glass":
                    // cracks running through the glass floor
                    for (int k = 0; k < 10; k++)
                    {
                        Vector3 at = PlaceSpot(p, 10, 8f), d = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f));
                        Strip(p, at, at + d * 5f, 1f, p.lo);
                        Strip(p, at + d * 5f, at + d * 5f + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * 3f, 1f, p.lo);
                    }
                    break;
                case "GlassGarden":
                    // the old glasshouse frames, mostly fallen
                    for (int k = 0; k < 3; k++) { Vector3 at = PlaceSpot(p, 16, 12f); p.Box(RectAt(at, 9, 6), true, p.hi, 2, 0.6f); }
                    break;
                case "Greenhouse":
                    // water tanks between the beds, a post at each corner
                    for (int k = 0; k < 4; k++)
                    {
                        Vector3 at = PlaceSpot(p, 12, 8f);
                        if (p.pool != null) Pad(p, at, 1.4f, p.pool);
                        Posts(p, at, 2.6f, 4, 45f);
                    }
                    break;
                // (Hall: its own layout places the real things now)
                case "Heart":
                    // arteries running out from the heart
                    for (int k = 0; k < 4; k++)
                    {
                        Vector3 dir = Vector3Utility.FromAngleFlat(k * 90f + Rand.Range(-25f, 25f));
                        Strip(p, p.MidV + dir * (p.keep + 1f), p.MidV + dir * (p.Reach * 0.9f), 2.5f, p.pool != null ? p.pool : p.lo);
                    }
                    break;
                case "Hollow":
                    // echo stones, each in a ring of the high floor
                    for (int k = 0; k < 8; k++) { Vector3 at = PlaceSpot(p, 12, 8f); Pad(p, at, 2f, p.hi); p.Rock(at.ToIntVec3()); }
                    break;
                // (Hotel: its own layout places the real things now)
                // (Kitchen: its own layout places the real things now)
                case "Kraken":
                    // sucker marks along the arms' paths
                    for (int k = 0; k < 3; k++)
                    {
                        Vector3 at = PlaceSpot(p, 14, 10f);
                        float a = Rand.Range(0f, 360f);
                        for (int s = 0; s < 7; s++) { at += Vector3Utility.FromAngleFlat(a) * 3f; a += Rand.Range(-25f, 25f); Pad(p, at, 1.4f - s * 0.12f, p.lo); }
                    }
                    break;
                // (Lanes: its own layout has the real pins now, Alley)
                case "Launderette":
                    // spilled suds: puddles with a pale rim
                    for (int k = 0; k < 6; k++) { Vector3 at = PlaceSpot(p, 12, 8f); Pad(p, at, 2.2f, p.hi); if (p.pool != null) Pad(p, at, 1.3f, p.pool); }
                    break;
                case "Leviathan":
                    // a trail of shed scales
                    {
                        Vector3 at = PlaceSpot(p, 14, 10f);
                        float a = Rand.Range(0f, 360f);
                        for (int s = 0; s < 14; s++) { at += Vector3Utility.FromAngleFlat(a) * 2.5f; a += Rand.Range(-15f, 15f); Pad(p, at, 1f, p.hi); }
                    }
                    break;
                // (Lido: its own layout places the real things now)
                case "Lighthouse":
                    // the keeper's cottage
                    Hut(p, PlaceSpot(p, 14, 14f), 8, 6, 1, 0.1f);
                    break;
                // (Loft: its own layout has the yards and the lofts now, Yards)
                case "Lost":
                    // signposts at the ways through, each on a patch of the high floor
                    for (int k = 0; k < 8; k++) { Vector3 at = PlaceSpot(p, 10, 8f); Pad(p, at, 1.5f, p.hi); Post(p, at.ToIntVec3()); }
                    break;
                case "Maw":
                    // teeth round the throat, gaps left to reach it
                    p.Ring(p.MidV, p.keep + 2.5f, 3, 4f, delegate(IntVec3 c) { if (Chance(0.6f)) p.Rock(c); });
                    break;
                case "Menagerie":
                    // cages, their bars half fallen
                    for (int k = 0; k < 4; k++) Hut(p, PlaceSpot(p, 14, 12f), 5, 5, 1, 0.3f);
                    break;
                case "Mirror":
                    // a long still reflecting pool, a post at each end
                    if (p.pool != null)
                    {
                        Vector3 at = PlaceSpot(p, 18, 14f);
                        PadRect(p, RectAt(at, 16, 4), p.pool);
                        Post(p, (at + new Vector3(-9.5f, 0f, 0f)).ToIntVec3()); Post(p, (at + new Vector3(9.5f, 0f, 0f)).ToIntVec3());
                    }
                    break;
                case "Nursery":
                    // the sandpit, posts round it
                    { Vector3 at = PlaceSpot(p, 14, 12f); Pad(p, at, 4f, p.hi); Posts(p, at, 5.5f, 6, 0f); }
                    break;
                case "Orchard":
                    // the orchard pond
                    Fountain(p, PlaceSpot(p, 14, 12f).ToIntVec3());
                    break;
                // (Parlour: its own layout places the real things now)
                case "Pawnshop":
                    // the counter, and three balls over the door
                    for (int k = 0; k < 2; k++)
                    {
                        Vector3 at = PlaceSpot(p, 14, 10f);
                        for (int s = -4; s <= 4; s++) p.Wall((at + new Vector3(s, 0f, 0f)).ToIntVec3());
                        Posts(p, at + new Vector3(0f, 0f, 4f), 1.6f, 3, 90f);
                    }
                    break;
                case "Pearl":
                    // oyster beds: clusters of little dark hollows
                    for (int k = 0; k < 5; k++)
                    {
                        Vector3 at = PlaceSpot(p, 12, 8f);
                        for (int q = 0; q < 5; q++) Pad(p, at + new Vector3(Rand.Range(-3f, 3f), 0f, Rand.Range(-3f, 3f)), 0.9f, p.lo);
                    }
                    break;
                case "Planetarium":
                    // stars set into the floor under the dome
                    for (int k = 0; k < 120; k++)
                    {
                        IntVec3 c = (p.MidV + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(p.keep + 3f, p.Reach * 0.7f)).ToIntVec3();
                        if (c.InBounds(p.map) && !p.Solid(c) && !p.Middle(c)) p.Floor(c, p.hi);
                    }
                    break;
                // (Post: its own layout places the real things now)
                case "Pottery":
                    // kilns: big domes of wall, two mouths, ash inside
                    for (int k = 0; k < 3; k++)
                    {
                        Vector3 at = PlaceSpot(p, 14, 12f);
                        Pad(p, at, 2.4f, p.lo);
                        p.Ring(at, 3.4f, 2, 2f, delegate(IntVec3 c) { p.Wall(c); });
                    }
                    break;
                case "Printworks":
                    // spilt ink
                    for (int k = 0; k < 8; k++)
                    {
                        Vector3 at = PlaceSpot(p, 12, 8f);
                        for (int q = 0; q < 3; q++) Pad(p, at + new Vector3(Rand.Range(-2f, 2f), 0f, Rand.Range(-2f, 2f)), Rand.Range(0.8f, 1.8f), p.lo);
                    }
                    break;
                case "Prism":
                    // seven columns in a ring round the hole, one for each colour
                    Posts(p, p.MidV, p.keep + 7f, 7, Rand.Range(0f, 360f));
                    break;
                case "Reef":
                    // coral heads: knots of rock in pale sand
                    for (int k = 0; k < 10; k++) { Vector3 at = PlaceSpot(p, 12, 8f); Pad(p, at, 2.4f, p.hi); p.Disc(at, 1.2f, delegate(IntVec3 c) { p.Rock(c); }); }
                    break;
                case "Rink":
                    // the skate-hire hut by the edge
                    Hut(p, PlaceSpot(p, 12, p.Reach * 0.6f), 6, 5, 1, 0f);
                    break;
                case "Ropewalk":
                    // the walk itself: one long straight strip, rope posts beside it
                    {
                        int zr = p.H / 4;
                        Strip(p, new Vector3(8f, 0f, zr), new Vector3(p.W - 8f, 0f, zr), 2f, p.hi);
                        for (int x = 10; x < p.W - 10; x += 6) Post(p, new IntVec3(x, 0, zr + 2));
                    }
                    break;
                case "Salt":
                    // salt pans: pale squares split by dark lines
                    for (int k = 0; k < 6; k++)
                    {
                        Vector3 at = PlaceSpot(p, 14, 10f);
                        PadRect(p, RectAt(at, 7, 5), p.hi);
                        Strip(p, at + new Vector3(0f, 0f, -2.5f), at + new Vector3(0f, 0f, 2.5f), 1f, p.lo);
                    }
                    break;
                case "School":
                    // the playground, a hopscotch drawn on it
                    {
                        Vector3 at = PlaceSpot(p, 20, 16f);
                        PadRect(p, RectAt(at, 16, 10), p.hi);
                        for (int s = 0; s < 8; s++) if (s % 3 != 2) p.Floor((at + new Vector3(-5f + s, 0f, 0f)).ToIntVec3(), p.lo);
                    }
                    break;
                // (Smithy: its own layout places the real things now)
                case "Sponges":
                    // sponge stalks in dark hollows
                    for (int k = 0; k < 12; k++) { Vector3 at = PlaceSpot(p, 10, 8f); Pad(p, at, 1.8f, p.lo); p.Rock(at.ToIntVec3()); }
                    break;
                // (the theatre's proscenium is part of its own layout now, Theatre)
                case "Starfall":
                    // meteorites, each in a scorch
                    for (int k = 0; k < 5; k++) { Vector3 at = PlaceSpot(p, 14, 10f); Pad(p, at, 4f, p.lo); p.Disc(at, 1.4f, delegate(IntVec3 c) { p.Rock(c); }); }
                    break;
                case "Stars":
                    // a constellation drawn on the floor
                    {
                        Vector3 at = PlaceSpot(p, 20, 14f), last = at;
                        for (int s = 0; s < 6; s++)
                        {
                            Vector3 next = last + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(4f, 7f);
                            Strip(p, last, next, 1f, p.hi); Pad(p, next, 1f, p.hi); last = next;
                        }
                    }
                    break;
                case "Store":
                    // display plinths
                    for (int k = 0; k < 8; k++) { Vector3 at = PlaceSpot(p, 12, 8f); PadRect(p, RectAt(at, 3, 3), p.hi); Post(p, at.ToIntVec3()); }
                    break;
                case "Studio":
                    // the sound stage: one great room, its walls half down
                    Hut(p, PlaceSpot(p, 22, 22f), 18, 12, 2, 0.25f);
                    break;
                case "Tailor":
                    // dressmaker's dummies, each on a little round of the high floor
                    for (int k = 0; k < 8; k++) { Vector3 at = PlaceSpot(p, 12, 8f); Pad(p, at, 1.3f, p.hi); Post(p, at.ToIntVec3()); }
                    break;
                case "Tar":
                    // tar pits, a broken ring of rock round each
                    for (int k = 0; k < 5; k++)
                    {
                        Vector3 at = PlaceSpot(p, 14, 10f);
                        Pad(p, at, Rand.Range(2f, 3f), p.lo);
                        p.Ring(at, 3.6f, 3, 2f, delegate(IntVec3 c) { if (Chance(0.6f)) p.Rock(c); });
                    }
                    break;
                // (Toyshop: its own layout places the real things now)
                case "Twilight":
                    // long shadows, all thrown the same way
                    {
                        Vector3 dir = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f));
                        for (int k = 0; k < 8; k++) { Vector3 at = PlaceSpot(p, 12, 8f); Post(p, at.ToIntVec3()); Strip(p, at + dir, at + dir * 7f, 1f, p.lo); }
                    }
                    break;
                case "Unbottom":
                    // crevasses: long jagged rifts
                    for (int k = 0; k < 3; k++)
                    {
                        Vector3 at = PlaceSpot(p, 16, 12f);
                        float a = Rand.Range(0f, 360f);
                        for (int s = 0; s < 4; s++) { Vector3 next = at + Vector3Utility.FromAngleFlat(a) * Rand.Range(4f, 7f); Strip(p, at, next, 2f, p.lo); at = next; a += Rand.Range(-50f, 50f); }
                    }
                    break;
                case "Underside":
                    // hull plates, riveted at the corners
                    for (int k = 0; k < 4; k++)
                    {
                        Vector3 at = PlaceSpot(p, 14, 10f);
                        PadRect(p, RectAt(at, 8, 5), p.hi);
                        Post(p, (at + new Vector3(-4f, 0f, -2.5f)).ToIntVec3()); Post(p, (at + new Vector3(3f, 0f, -2.5f)).ToIntVec3());
                        Post(p, (at + new Vector3(-4f, 0f, 2f)).ToIntVec3()); Post(p, (at + new Vector3(3f, 0f, 2f)).ToIntVec3());
                    }
                    break;
                case "Waxworks":
                    // rope barriers: rows of little posts
                    for (int k = 0; k < 3; k++)
                    {
                        Vector3 at = PlaceSpot(p, 14, 10f), d = Vector3Utility.FromAngleFlat(Rand.Range(0, 2) * 90f);
                        for (int s = -3; s <= 3; s++) Post(p, (at + d * (s * 2f)).ToIntVec3());
                    }
                    break;
                case "Weather":
                    // the weather station: a compass cross, a post at each point
                    {
                        Vector3 at = PlaceSpot(p, 16, 12f);
                        Strip(p, at + new Vector3(-5f, 0f, 0f), at + new Vector3(5f, 0f, 0f), 1f, p.hi);
                        Strip(p, at + new Vector3(0f, 0f, -5f), at + new Vector3(0f, 0f, 5f), 1f, p.hi);
                        Posts(p, at, 6f, 4, 0f); Post(p, at.ToIntVec3());
                    }
                    break;
                case "Wishes":
                    // the wishing well, coins glinting round it
                    {
                        Vector3 at = PlaceSpot(p, 14, 12f);
                        Fountain(p, at.ToIntVec3());
                        for (int q = 0; q < 20; q++)
                        {
                            IntVec3 c = (at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(3.5f, 6f)).ToIntVec3();
                            if (c.InBounds(p.map) && !p.Solid(c) && !p.Middle(c)) p.Floor(c, p.hi);
                        }
                    }
                    break;
                case "Garden":
                    // a gazebo off to one side: a round of six posts on a floor of the high floor, a feature inside
                    Vector3 g = p.MidV + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * p.Reach * 0.55f;
                    p.Disc(g, 4.5f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, p.hi); });
                    for (int k = 0; k < 6; k++) Post(p, (g + Vector3Utility.FromAngleFlat(k * 60f) * 4f).ToIntVec3());
                    p.Slot(g.ToIntVec3());
                    break;
            }
        }

        static bool LayBase(PitPlan p, string key)
        {
            // a place with a layout of its own: a method <Key>Layout(PitPlan) in any part of this class (PitPlaces*.cs)
            System.Reflection.MethodInfo own = key == null ? null : typeof(PitLayouts).GetMethod(key + "Layout",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static, null, new Type[] { typeof(PitPlan) }, null);
            if (own != null)
            {
                try { own.Invoke(null, new object[] { p }); }
                catch (System.Reflection.TargetInvocationException e) { throw e.InnerException ?? e; }
                return true;
            }
            switch (key)
            {
                // the first layer, by season
                case "Garden": Garden(p, false, 1); return true;
                case "Reef": Archipelago(p, 0.03f, -0.05f, true, 0.45f); return true;
                case "Kelp": Pillars(p, 7, true, 1.4f); return true;
                case "Ice": Crevasses(p, 26, 0.6f, 3); return true;
                // the second
                case "Glass": Pillars(p, 4, false, 0.9f); return true;
                case "City": Streets(p, 18, 5, 0.25f); return true;
                case "WhaleFall": Skeleton(p, false); return true;
                case "Brinicle": Craters(p, 40, 2.5f, 6f, 1, false, 0.45f); return true;
                // the third
                case "Twilight": Shelf(p, 7, false); return true;
                case "Bloom": Craters(p, 55, 1.6f, 4.2f, 3, true); return true;
                case "Amber": Canyons(p, 7, 5f, 3); return true;
                case "Aurora": Waves(p, 9, 14f, 0.05f); return true;
                // the fourth
                case "Vents": Craters(p, 30, 3f, 7.5f, 2, false); return true;
                case "Lava": Rivers(p, 5, 4.5f); return true;
                case "Tar": Archipelago(p, 0.025f, 0.12f, false, 0.6f); return true;
                case "Sulphur": Craters(p, 70, 1.5f, 3.5f, 1, true); return true;
                // the fifth
                case "Dark": Caves(p, 0.055f, 0.05f); return true;
                case "Curtain": Waves(p, 14, 6f, 0.12f); return true;
                case "BrineLake": Lake(p, 0.38f, 3); return true;
                case "Sponges": Nave(p, false, 9, 7); return true;
                // the sixth
                case "Bone": Terraces(p, 7, 4, false); return true;
                case "Graveyard": Hulls(p, 26, false); return true;
                case "Kraken": Organic(p, false); return true;
                case "Pearl": Archipelago(p, 0.06f, 0.15f, true, 0.3f); return true;
                // the seventh
                case "Mirror": Mirror(p, 2, 0.04f); return true;
                case "Prism": Mirror(p, 6, 0.05f); return true;
                case "Fossil": Canyons(p, 5, 8f, 5); return true;
                case "Starfall": Craters(p, 18, 5f, 13f, 2, false); return true;
                // the unbottom
                case "Unbottom": Caves(p, 0.035f, -0.1f); return true;
                case "Leviathan": Skeleton(p, true); return true;
                case "Hollow": Craters(p, 26, 4f, 11f, 1, true); return true;
                case "Maw": Spiral(p, 4.5f, false); return true;
                // below the unbottom: the drowned places
                case "DrownedSky": Archipelago(p, 0.02f, 0.2f, false, 0.25f); return true;
                case "Heart": Organic(p, true); return true;
                case "Hall": HallGrid(p); return true;
                case "Library": Maze(p, 7, true, 0.12f); return true;
                case "GlassGarden": Garden(p, true, 2); return true;
                case "BellField": Lattice(p, 13, 4, false, false); return true;
                case "Orchard": Rows(p, 9, false, false, true, false); return true;
                case "Underside": Hulls(p, 14, true); return true;
                case "Eye": Wheel(p, 24, 5, false); return true;
                case "Kitchen": KitchenLayout(p); return true;
                case "Salt": Nave(p, false, 11, 9); return true;
                case "Wishes": WishingFloor(p); return true;   // the old one; WishesLayout (PitPlaces14.cs) is found first
                case "Aquarium": Tanks(p, 9, 6, 5, false); return true;
                case "Lost": Maze(p, 5, true, 0.06f); return true;
                case "Bath": Bathhouse(p); return true;   // the old one; BathLayout (PitPlaces15.cs) is found first
                case "Stage": Theatre(p); return true;
                case "Clock": Wheel(p, 12, 7, true); return true;
                case "Stars": Observatory(p); return true;
                case "Nursery": Complex(p, 11, 10, 4); return true;
                case "Post": PostOffice(p); return true;
                case "Fair": Wheel(p, 8, 3, true); return true;
                case "Menagerie": Lattice(p, 10, 6, true, false); return true;
                case "Station": Rows(p, 11, false, true, true, true); return true;
                case "Lighthouse": Spiral(p, 3.2f, true); return true;
                case "Lido": LidoLayout(p); return true;
                case "Store": Lattice(p, 9, 4, true, true); return true;
                case "Planetarium": Domes(p, 1, 0.38f, 0.38f); return true;
                case "Ballroom": BallroomHall(p); return true;
                case "Launderette": Complex(p, 17, 13, 6); Furnish(p, key); return true;
                case "School": Complex(p, 13, 11, 5); Furnish(p, key); return true;
                case "Greenhouse": Rows(p, 6, true, false, true, false); return true;
                case "Cinema": Auditoria(p); return true;
                case "Toyshop": ToyshopLayout(p); return true;
                case "Bakery": BakeryLayout(p); return true;
                case "Studio": Complex(p, 18, 14, 6); return true;
                case "Hotel": HotelGrid(p); return true;
                case "Rink": Oval(p); return true;
                case "Parlour": ParlourLayout(p); return true;
                case "Barber": Complex(p, 9, 8, 5); return true;
                case "Chemist": Maze(p, 9, true, 0.2f); return true;
                case "Tailor": Courtyards(p, 5, 8); return true;
                case "Bandstand": Garden(p, false, 3); return true;
                case "Exchange": ExchangeLayout(p); return true;
                case "Printworks": PrintworksLayout(p); return true;
                case "Waxworks": Maze(p, 11, true, 0.18f); return true;
                case "FireStation": Complex(p, 16, 18, 7); Furnish(p, key); return true;
                case "Pawnshop": Maze(p, 4, true, 0.1f); return true;
                case "Lanes": Alley(p); return true;
                case "Hospital": HospitalGrid(p); return true;
                case "Weather": Shelf(p, 5, true); return true;
                case "TownHall": TownHallLayout(p); return true;
                case "Garage": Lattice(p, 14, 8, true, false); return true;
                case "Boatyard": BoatyardLayout(p); return true;
                case "Mill": Canal(p, 9, 4); return true;
                case "Pottery": Domes(p, 9, 5f, 8f); return true;
                case "Smithy": SmithyLayout(p); return true;
                case "Brewery": BreweryLayout(p); return true;
                case "Dairy": Complex(p, 13, 11, 5); Furnish(p, key); return true;
                case "Ropewalk": Rows(p, 13, true, true, true, false); return true;
                case "Apiary": Garden(p, false, 4); return true;
                case "Canal": Canal(p, 7, 6); return true;
                case "Loft": Yards(p); return true;
            }
            return false;
        }

        static bool Chance(float f) { return Rand.Chance(f); }

        // ---------------------------------------------------------------- natural shapes
        // caves: rock where the noise is high; tunnels and chambers between
        static void Caves(PitPlan p, float freq, float open)
        {
            p.NoiseFloor(0.05f);
            Perlin n = new Perlin(freq, 2.0, 0.5, 4, Rand.Int, QualityMode.Medium);
            foreach (IntVec3 c in p.map.AllCells)
            {
                float v = (float)n.GetValue(c.x, 0, c.z);
                if (v > open) p.Rock(c);
                else if (v > open - 0.12f && Chance(0.04f)) p.Rock(c);                  // round 73: stalagmites near the walls
                else if (v < open - 0.45f) p.Floor(c, p.pool ?? p.lo);                  // round 73: still pools in the widest halls
            }
            p.Rim(4f);
            foreach (IntVec3 c in p.map.AllCells)
                if (!p.Solid(c) && Chance(0.004f) && Near(p, c, 1)) p.Slot(c);
        }

        static bool Near(PitPlan p, IntVec3 c, int r)
        {
            for (int dz = -r; dz <= r; dz++)
                for (int dx = -r; dx <= r; dx++)
                {
                    IntVec3 o = c + new IntVec3(dx, 0, dz);
                    if (o.InBounds(p.map) && p.Solid(o)) return true;
                }
            return false;
        }

        // canyons: solid rock, cut by winding channels from the middle out, with branches
        static void Canyons(PitPlan p, int worms, float width, int branches)
        {
            p.NoiseFloor(0.06f);
            foreach (IntVec3 c in p.map.AllCells) p.Rock(c);
            var path = new List<Vector3>();
            for (int i = 0; i < worms; i++) Worm(p, p.MidV, Rand.Range(0f, 360f), width, Mathf.RoundToInt(p.Reach * 1.6f), path);
            int baseCount = path.Count;
            for (int b = 0; b < branches * worms && baseCount > 0; b++)
                Worm(p, path[Rand.Range(0, baseCount)], Rand.Range(0f, 360f), width * 0.6f, Mathf.RoundToInt(p.Reach * 0.7f), path);
            for (int i = 0; i < path.Count; i += 9) p.Slot(path[i].ToIntVec3());
            if (width >= 5f)      // round 76: boulders fallen into the canyon floor, off to one side so the way stays open
                for (int i = 5; i < path.Count; i += 13)
                    p.Disc(path[i] + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (width * 0.3f), 0.8f, delegate(IntVec3 c) { if (!p.Middle(c)) p.Rock(c); });
        }

        static void Worm(PitPlan p, Vector3 at, float heading, float width, int steps, List<Vector3> path)
        {
            for (int s = 0; s < steps; s++)
            {
                heading += Rand.Range(-14f, 14f);
                at += Vector3Utility.FromAngleFlat(heading) * 1.5f;
                if (at.x < 6 || at.z < 6 || at.x > p.W - 6 || at.z > p.H - 6) { heading += 180f; at += Vector3Utility.FromAngleFlat(heading) * 3f; }
                float w = width * Rand.Range(0.7f, 1.3f);
                p.Disc(at, w / 2f, delegate(IntVec3 c) { if (p.In(c)) p.Clear(c); });
                if (Chance(0.05f)) p.Disc(at, w, delegate(IntVec3 c) { if (p.In(c)) p.Clear(c); });     // a wider pool in it
                path.Add(at);
            }
        }

        // archipelago: deep water floor with islands of the place's floor, rocky at the heart; shores slotted
        static void Archipelago(PitPlan p, float freq, float landAt, bool rockyCores, float coreAt)
        {
            Perlin n = new Perlin(freq, 2.0, 0.5, 4, Rand.Int, QualityMode.Medium);
            List<Vector3> stacks = new List<Vector3>();
            foreach (IntVec3 c in p.map.AllCells)
            {
                float v = (float)n.GetValue(c.x, 0, c.z);
                if (v < landAt) p.Floor(c, p.pool ?? p.lo);
                else p.Floor(c, v > landAt + 0.25f ? p.hi : p.main);
                if (rockyCores && v > landAt + coreAt) p.Rock(c);
                else if (v > landAt && v < landAt + 0.04f && Chance(0.12f)) p.Slot(c);
                else if (v < landAt - 0.3f && Chance(0.003f)) stacks.Add(p.V(c));      // round 67
            }
            // round 67: sea stacks stand alone out in the deep water, a ledge of the high floor round their feet
            foreach (Vector3 v in stacks)
            {
                p.Disc(v, 2.4f, delegate(IntVec3 c) { p.Floor(c, p.hi); });
                p.Disc(v, Rand.Range(0.8f, 1.5f), delegate(IntVec3 c) { p.Rock(c); });
                if (Chance(0.4f)) p.Slot((v + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * 2.2f).ToIntVec3());
            }
            p.Rim(3f);
        }

        // a lake round the middle, the hole on an island in it, causeways out
        static void Lake(PitPlan p, float size, int causeways)
        {
            p.NoiseFloor(0.05f);
            Perlin n = new Perlin(0.06, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            float outer = p.Reach * size * 2f, inner = 15f;
            float[] ways = new float[causeways];
            for (int i = 0; i < causeways; i++) ways[i] = Rand.Range(0f, 360f);
            List<Vector3> islets = new List<Vector3>();
            foreach (IntVec3 c in p.map.AllCells)
            {
                Vector3 d = p.V(c) - p.MidV;
                float r = d.magnitude + (float)n.GetValue(c.x, 0, c.z) * 6f;
                if (r < inner || r > outer) { if (r > outer && r < outer + 2.5f && Chance(0.25f)) p.Rock(c); continue; }
                float ang = d.AngleFlat();
                bool way = false;
                for (int i = 0; i < causeways; i++) if (Mathf.Abs(Mathf.DeltaAngle(ang, ways[i])) * Mathf.Deg2Rad * d.magnitude < 2.2f) way = true;
                if (way) { p.Floor(c, p.hi); continue; }
                p.Floor(c, p.pool ?? p.lo);
                if (r > outer - 1.5f && Chance(0.06f)) p.Slot(c);
                if (r > inner + 6f && r < outer - 5f && Chance(0.004f)) islets.Add(p.V(c));      // round 53
            }
            // round 53: small islets out in the lake, a rock or two on each, one in three with something on it
            foreach (Vector3 v in islets)
            {
                float ir = Rand.Range(1.8f, 3.5f);
                p.Disc(v, ir, delegate(IntVec3 c) { p.Floor(c, p.hi); });
                if (Chance(0.7f)) p.Disc(v + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (ir * 0.5f), 0.8f, delegate(IntVec3 c) { p.Rock(c); });
                if (Chance(0.33f)) p.Slot(v.ToIntVec3());
            }
            p.Rim(4f);
        }

        // rivers of the low floor winding across, rock along their banks here and there
        static void Rivers(PitPlan p, int count, float width)
        {
            p.NoiseFloor(0.05f);
            for (int i = 0; i < count; i++)
            {
                bool acrossX = Chance(0.5f);
                Vector3 at = acrossX ? new Vector3(2f, 0f, Rand.Range(10f, p.H - 10f)) : new Vector3(Rand.Range(10f, p.W - 10f), 0f, 2f);
                float heading = acrossX ? 90f : 0f, h0 = heading;
                for (int s = 0; s < (acrossX ? p.W : p.H) * 2; s++)
                {
                    heading = Mathf.Clamp(heading + Rand.Range(-10f, 10f), h0 - 50f, h0 + 50f);
                    at += Vector3Utility.FromAngleFlat(heading) * 0.8f;
                    if (at.x > p.W || at.z > p.H || at.x < 0 || at.z < 0) break;
                    float w = width * Rand.Range(0.8f, 1.2f);
                    p.Disc(at, w / 2f, delegate(IntVec3 c) { p.Floor(c, p.pool ?? p.lo); });
                    if (s % 3 == 0) p.Disc(at, w / 2f + 1.5f, delegate(IntVec3 c) { if (c.GetTerrain(p.map) != (p.pool ?? p.lo) && Chance(0.3f)) p.Rock(c); });
                    if (s % 23 == 0) p.Slot((at + Vector3Utility.FromAngleFlat(heading + 90f) * (w / 2f + 2.5f)).ToIntVec3());
                }
            }
            p.Rim(4f);
        }

        // a forest of thin stacks; in rows (a kelp cathedral) or scattered (a glass forest)
        static void Pillars(PitPlan p, int spacing, bool rows, float thick)
        {
            p.NoiseFloor(0.05f);
            for (int z = 8; z < p.H - 8; z += spacing)
                for (int x = 8; x < p.W - 8; x += spacing)
                {
                    float jx = rows ? 0f : Rand.Range(-spacing * 0.4f, spacing * 0.4f), jz = rows ? Rand.Range(-0.5f, 0.5f) : Rand.Range(-spacing * 0.4f, spacing * 0.4f);
                    if (rows && (z / spacing) % 4 == 3) { p.Slot(new IntVec3(x, 0, z)); continue; }      // an aisle every fourth row
                    if (!rows && Chance(0.12f)) { p.Slot(new IntVec3(x, 0, z)); continue; }               // a clearing
                    Vector3 c = new Vector3(x + jx, 0f, z + jz);
                    if (Chance(0.08f))                    // round 54: a pillar fallen, lying in a line of broken rock
                    {
                        Vector3 fd = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f));
                        for (float u = 0f; u < spacing * 0.9f; u += 1f) if (Chance(0.75f)) p.Spire((c + fd * u).ToIntVec3());
                        continue;
                    }
                    // round 1553: the pillars are the place's spire rock where it has one (the glass forest's were marble since
                    // the layouts came in, so its glass spires of round 1171 never grew); the rim stays rock
                    p.Disc(c, thick * Rand.Range(0.6f, 1.2f), delegate(IntVec3 cell) { p.Spire(cell); });
                }
            p.Rim(3f);
        }

        // long cracks in the floor with rock lips, mostly one way
        static void Crevasses(PitPlan p, int count, float spread, int maxWidth)
        {
            p.NoiseFloor(0.05f);
            float dir = Rand.Range(0f, 180f);
            for (int i = 0; i < count; i++)
            {
                Vector3 a = new Vector3(Rand.Range(6f, p.W - 6f), 0f, Rand.Range(6f, p.H - 6f));
                float ang = dir + Rand.Range(-40f, 40f) * spread;
                float len = Rand.Range(20f, 60f);
                Vector3 b = a + Vector3Utility.FromAngleFlat(ang) * len;
                float w = Rand.Range(1f, maxWidth);
                p.Line(a, b, w, delegate(IntVec3 c) { p.Floor(c, p.pool ?? p.lo); });
                Vector3 side = Vector3Utility.FromAngleFlat(ang + 90f) * (w / 2f + 1f);
                p.Line(a + side, b + side, 1f, delegate(IntVec3 c) { if (Chance(0.7f)) p.Rock(c); });
                p.Line(a - side, b - side, 1f, delegate(IntVec3 c) { if (Chance(0.7f)) p.Rock(c); });
                p.Slot(((a + b) * 0.5f + side * 2.5f).ToIntVec3());
                if (len > 30f && Chance(0.6f))      // round 68: a span of the high floor bridges the crack, its lips broken there
                {
                    Vector3 mid = a + (b - a) * Rand.Range(0.3f, 0.7f);
                    p.Line(mid - side * 1.6f, mid + side * 1.6f, 2f, delegate(IntVec3 c) { p.Clear(c); p.Floor(c, p.hi); });
                }
            }
            p.Rim(4f);
        }


        // round craters: a rim of rock (with a gap or two), a hollow of the low floor (or pool)
        // roofed: the chance a crater small enough (all of it within reach of its rim, so the roof holds) is roofed over
        // with rock, a grotto (the brinicle field: brinicles hang from a roof, not from nothing - the user, 11 Dec)
        static void Craters(PitPlan p, int count, float rMin, float rMax, int gaps, bool pooled, float roofed = 0f)
        {
            p.NoiseFloor(0.05f);
            for (int i = 0; i < count; i++)
            {
                Vector3 c = new Vector3(Rand.Range(8f, p.W - 8f), 0f, Rand.Range(8f, p.H - 8f));
                if ((c - p.MidV).magnitude < rMax + 10f) continue;
                float r = Rand.Range(rMin, rMax);
                p.Disc(c, r, delegate(IntVec3 cell) { p.Floor(cell, pooled ? (p.pool ?? p.lo) : p.lo); });
                p.Ring(c, r + 0.6f, gaps, 2.5f, delegate(IntVec3 cell) { p.Rock(cell); });
                if (r > 2.5f) p.Ring(c, r + 1.6f, gaps, 3f, delegate(IntVec3 cell) { if (Chance(0.4f)) p.Rock(cell); });
                // round 52: rays of thrown-out stone run off from the rim, and a big crater has a peak in its middle
                for (int ray = Rand.Range(3, 7); ray > 0; ray--)
                {
                    Vector3 rd = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f));
                    for (float u = r + 2.5f; u < r * 2.2f + 4f; u += 1.3f) if (Chance(0.45f)) p.Rock((c + rd * u).ToIntVec3());
                }
                if (r > 7f) p.Disc(c + new Vector3(2.5f, 0f, 0f), 1.3f, delegate(IntVec3 cell) { p.Rock(cell); });
                if (roofed > 0f && r <= 5.2f && Chance(roofed))
                    p.Disc(c, r + 1.6f, delegate(IntVec3 cell) { if (p.In(cell) && !p.Middle(cell)) p.map.roofGrid.SetRoof(cell, RoofDefOf.RoofRockThin); });
                p.Slot(c.ToIntVec3());
            }
            p.Rim(4f);
        }

        // stepped cliffs across the layer, each with a few ramps through it; the floor changes at each step
        static void Shelf(PitPlan p, int steps, bool built)
        {
            float gapW = 5f;
            int band = p.H / (steps + 1);
            for (int z = 0; z < p.H; z++)
                for (int x = 0; x < p.W; x++)
                {
                    int s = z / Mathf.Max(1, band);
                    p.Floor(new IntVec3(x, 0, z), s % 3 == 0 ? p.main : s % 3 == 1 ? p.hi : p.lo);
                }
            Perlin wob = new Perlin(0.04, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            for (int s = 1; s <= steps; s++)
            {
                int z0 = s * band;
                int ramps = Rand.RangeInclusive(2, 4);
                float[] at = new float[ramps];
                for (int i = 0; i < ramps; i++) at[i] = Rand.Range(10f, p.W - 10f);
                for (int x = 0; x < p.W; x++)
                {
                    bool ramp = false;
                    for (int i = 0; i < ramps; i++) if (Mathf.Abs(x - at[i]) < gapW / 2f) ramp = true;
                    int z = z0 + Mathf.RoundToInt((float)wob.GetValue(x, 0, s * 50) * 5f);
                    if (ramp) { if (x % 3 == 0) p.Slot(new IntVec3(x, 0, z + 3)); continue; }
                    p.Solid(new IntVec3(x, 0, z), built);
                    if (!built) p.Solid(new IntVec3(x, 0, z + 1), built);
                    if (!built && Chance(0.05f)) p.Rock(new IntVec3(x + Rand.Range(-1, 2), 0, z - Rand.Range(2, 5)));      // round 68: a boulder fallen from the cliff
                }
            }
            p.Rim(3f);
        }

        // sinuous curtains of rock across the layer, with gaps
        static void Waves(PitPlan p, int count, float amp, float gapChance)
        {
            p.NoiseFloor(0.04f);
            int spacing = p.H / (count + 1);
            for (int i = 1; i <= count; i++)
            {
                float z0 = i * spacing, phase = Rand.Range(0f, 6f), freq = Rand.Range(0.04f, 0.09f);
                bool gap = false;
                for (int x = 2; x < p.W - 2; x++)
                {
                    if (x % 6 == 0) gap = Chance(gapChance);
                    float z = z0 + Mathf.Sin(x * freq + phase) * amp;
                    if (gap) { if (x % 6 == 3) p.Slot(new IntVec3(x, 0, Mathf.RoundToInt(z))); continue; }
                    p.Rock(new IntVec3(x, 0, Mathf.RoundToInt(z)));
                    float crest = Mathf.Sin(x * freq + phase);      // round 70: thicker at the crests, the floor scoured under them
                    if (crest > 0.85f) p.Rock(new IntVec3(x, 0, Mathf.RoundToInt(z) + 1));
                    if (crest < -0.6f && Chance(0.6f)) p.Floor(new IntVec3(x, 0, Mathf.RoundToInt(z) - Rand.Range(1, 3)), p.lo);
                }
            }
            p.Rim(3f);
        }

        // symmetry: the same rocks and floors repeated by mirror (2) or round the middle (folds)
        static void Mirror(PitPlan p, int folds, float freq)
        {
            Perlin n = new Perlin(freq, 2.0, 0.5, 4, Rand.Int, QualityMode.Medium);
            Perlin f = new Perlin(freq * 1.5f, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            float wedge = 360f / folds;
            foreach (IntVec3 c in p.map.AllCells)
            {
                Vector3 d = p.V(c) - p.MidV;
                float sx, sz;
                if (folds == 2) { sx = Mathf.Abs(d.x); sz = d.z; }
                else
                {
                    float ang = Mathf.Repeat(d.AngleFlat(), wedge);
                    if (ang > wedge / 2f) ang = wedge - ang;                // reflected within the wedge: a kaleidoscope
                    Vector3 q = Vector3Utility.FromAngleFlat(ang) * d.magnitude;
                    sx = q.x; sz = q.z;
                }
                float v = (float)n.GetValue(sx + 500f, 0, sz + 500f), u = (float)f.GetValue(sx + 500f, 0, sz + 500f);
                p.Floor(c, u > 0.3f ? p.hi : u < -0.35f ? p.lo : p.main);
                if (v > 0.3f) p.Rock(c);
                else if (v > 0.22f && v < 0.24f && Mathf.Abs(sx) < 1f) p.Slot(c);
                else if (Mathf.Abs(v - 0.1f) < 0.004f) p.Slot(c);
            }
            // round 79: the symmetry marked out: posts on every fold line at two distances from the middle, or for a
            // plain mirror, a strip of the high floor down the axis
            if (folds == 2) p.Line(new Vector3(p.mid.x + 0.5f, 0f, 4f), new Vector3(p.mid.x + 0.5f, 0f, p.H - 4f), 1f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, p.hi); });
            else
                for (int k = 0; k < folds; k++)
                    foreach (float r in new[] { 14f, 24f })
                        Post(p, (p.MidV + Vector3Utility.FromAngleFlat(k * wedge) * r).ToIntVec3());
            p.Rim(3f);
        }

        // a giant's skeleton: a spine of vertebrae with long ribs curving off both sides (and on the leviathan's road,
        // a road of bone sand the length of the layer)
        static void Skeleton(PitPlan p, bool road)
        {
            p.NoiseFloor(0.05f);
            float ang = Rand.Range(0f, 180f);
            Vector3 dir = Vector3Utility.FromAngleFlat(ang), side = Vector3Utility.FromAngleFlat(ang + 90f);
            Vector3 spineMid = p.MidV + side * 18f;
            float half = p.Reach * 0.9f;
            if (road) p.Line(p.MidV - dir * p.Reach * 1.5f, p.MidV + dir * p.Reach * 1.5f, 11f, delegate(IntVec3 c) { p.Floor(c, p.hi); });
            ThingDef rib = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_Rib");
            for (float t = -half; t <= half; t += 5f)
            {
                Vector3 v = spineMid + dir * t;
                p.Disc(v, 1.3f, delegate(IntVec3 c) { p.Rock(c); });                              // a vertebra
                float len = Mathf.Lerp(26f, 8f, Mathf.Abs(t) / half);                              // longest at the chest
                for (int s = -1; s <= 1; s += 2)
                    for (float k = 3f; k < len; k += 1f)
                    {
                        float bend = k * k * 0.025f;
                        IntVec3 c = (v + side * s * k - dir * bend).ToIntVec3();
                        if (!p.In(c) || p.Middle(c) || c.GetEdifice(p.map) != null) continue;
                        if (rib != null && Chance(0.5f)) { if (c.Standable(p.map)) GenSpawn.Spawn(rib, c, p.map); }
                        else p.Rock(c);
                    }
                p.Slot((v + side * 6f).ToIntVec3());
            }
            // round 62: the skull, past the last vertebra: a round of bone (rock) open at the jaw, two eye hollows of
            // the low floor in it, and loose bones scattered round the whole beast
            // (drawn back towards the spine until it sits clear of the rim; a way opened from it to the last vertebra)
            float sd = half + 9f;
            while (sd > half + 2f && !p.In((spineMid + dir * (sd + 12f)).ToIntVec3())) sd -= 1f;
            if (p.In((spineMid + dir * (sd + 8f)).ToIntVec3()))
            {
                Vector3 skull = spineMid + dir * sd;
                p.Ring(skull, 7f, 1, 4f, delegate(IntVec3 c) { p.Rock(c); });
                p.Line(skull, spineMid + dir * (half - 2f), 2.5f, delegate(IntVec3 c) { if (p.In(c) && !p.Middle(c)) p.Clear(c); });
                for (int s = -1; s <= 1; s += 2) p.Disc(skull + side * s * 2.6f + dir * 1.5f, 1.4f, delegate(IntVec3 c) { p.Floor(c, p.lo); });
                p.Slot(skull.ToIntVec3());
            }
            for (int k = 0; k < 12; k++)
            {
                IntVec3 c = (spineMid + dir * Rand.Range(-half, half) + side * Rand.Range(-30f, 30f)).ToIntVec3();
                if (rib != null && p.In(c) && !p.Middle(c) && c.GetEdifice(p.map) == null && c.Standable(p.map)) GenSpawn.Spawn(rib, c, p.map);
            }
            p.Rim(4f);
        }

        // flesh and its tubes: four chambers round the middle joined by veins, the rest solid (heart); or great arms
        // reaching out from the middle, coiling at their tips (kraken)
        static void Organic(PitPlan p, bool heart)
        {
            p.NoiseFloor(0.06f);
            if (heart)
            {
                foreach (IntVec3 c in p.map.AllCells) p.Rock(c);
                var path = new List<Vector3>();
                for (int i = 0; i < 4; i++)
                {
                    Vector3 ch = p.MidV + Vector3Utility.FromAngleFlat(45f + i * 90f) * p.Reach * 0.45f;
                    p.Disc(ch, p.Reach * 0.2f, delegate(IntVec3 c) { p.Clear(c); p.Floor(c, p.main); });
                    p.Line(p.MidV, ch, 4f, delegate(IntVec3 c) { p.Clear(c); });
                    p.Slot(ch.ToIntVec3());
                    p.Ring(ch, p.Reach * 0.12f, 2, 3f, delegate(IntVec3 c) { p.Rock(c); });      // round 64: a valve in each chamber
                    for (int v = 0; v < 4; v++) Worm(p, ch, Rand.Range(0f, 360f), 2.5f, Mathf.RoundToInt(p.Reach * 0.6f), path);
                }
                for (int i = 0; i < path.Count; i += 15) p.Slot(path[i].ToIntVec3());
            }
            else
            {
                int arms = 8;
                for (int a = 0; a < arms; a++)      // round 64: pools of ink between the arms
                    p.Disc(p.MidV + Vector3Utility.FromAngleFlat(a * 360f / arms + 22.5f) * p.Reach * Rand.Range(0.35f, 0.7f), Rand.Range(2f, 4f), delegate(IntVec3 c) { p.Floor(c, p.lo); });
                for (int a = 0; a < arms; a++)
                {
                    float heading = a * 360f / arms + Rand.Range(-10f, 10f), curl = Rand.Bool ? 1f : -1f;
                    Vector3 at = p.MidV + Vector3Utility.FromAngleFlat(heading) * 11f;
                    float w = 4.5f;
                    for (int s = 0; s < p.Reach * 1.3f; s++)
                    {
                        heading += curl * (s / (p.Reach * 1.3f)) * 6f;      // coils more towards its tip
                        at += Vector3Utility.FromAngleFlat(heading);
                        w = Mathf.Max(1f, w - 0.03f);
                        p.Disc(at, w / 2f, delegate(IntVec3 c) { p.Rock(c); });
                        if (s % 9 == 4) p.Disc(at + Vector3Utility.FromAngleFlat(heading + 90f * curl) * (w / 2f + 1.5f), 0.9f, delegate(IntVec3 c) { p.Floor(c, p.lo); });   // a sucker's print
                        if (s % 14 == 7) p.Slot((at + Vector3Utility.FromAngleFlat(heading - 90f * curl) * (w / 2f + 3f)).ToIntVec3());
                    }
                }
            }
            p.Rim(4f);
        }

        // one wall winding from the edge in to the middle
        static void Spiral(PitPlan p, float pitch, bool built)
        {
            p.NoiseFloor(0.05f);
            float turns = (p.Reach - 10f) / (pitch * 2f);
            float b = pitch * 2f / (Mathf.PI * 2f);
            int n = Mathf.CeilToInt(turns * 360f * 3f);
            float start = Rand.Range(0f, 360f);
            for (int i = 0; i < n; i++)
            {
                float th = i / 3f * Mathf.Deg2Rad;
                float r = 10f + b * th;
                if (r > p.Reach) break;
                Vector3 at = p.MidV + Vector3Utility.FromAngleFlat(start + th * Mathf.Rad2Deg) * r;
                if (i % 1200 < 18) continue;                                         // a break now and then
                IntVec3 c = at.ToIntVec3();
                p.Solid(c, built);
                if (!built) p.Solid(c + IntVec3.North, false);
                if (i % 140 == 70) p.Slot((p.MidV + Vector3Utility.FromAngleFlat(start + th * Mathf.Rad2Deg) * (r + pitch)).ToIntVec3());
                if (i % 140 == 0 && pitch >= 3f) Post(p, (p.MidV + Vector3Utility.FromAngleFlat(start + th * Mathf.Rad2Deg) * (r + pitch * 0.5f)).ToIntVec3());      // round 59: posts down the path
            }
            p.Rim(3f);
        }

        // rings round the middle and spokes out to the edge: gears, a carousel, an iris
        static void Wheel(PitPlan p, int spokes, int rings, bool built)
        {
            p.NoiseFloor(0.05f);
            float step = (p.Reach - 10f) / rings;
            for (int r = 1; r <= rings; r++)
            {
                float rad = 10f + r * step;
                p.Ring(p.MidV, rad, Mathf.Max(2, rings - r + 2), 3f, delegate(IntVec3 c) { p.Solid(c, built); });
                if (r % 2 == 0) p.Disc(p.MidV, rad, delegate(IntVec3 c) { if ((p.V(c) - p.MidV).magnitude > rad - step) p.Floor(c, p.hi); });
            }
            float off = Rand.Range(0f, 360f);
            for (int s = 0; s < spokes; s++)
            {
                float a = off + s * 360f / spokes;
                Vector3 dir = Vector3Utility.FromAngleFlat(a);
                bool odd = s % 2 == 1;
                p.Line(p.MidV + dir * (odd ? 10f + step : 12f), p.MidV + dir * p.Reach, 1f, delegate(IntVec3 c) { if (!Chance(0.08f)) p.Solid(c, built); });
                for (int r = 1; r <= rings; r++) p.Slot((p.MidV + Vector3Utility.FromAngleFlat(a + 180f / spokes) * (10f + (r - 0.5f) * step)).ToIntVec3());
                // round 61: posts stand here and there just inside each ring, between the spokes
                for (int r = 1; r <= rings; r++) if (Chance(0.35f)) Post(p, (p.MidV + Vector3Utility.FromAngleFlat(a + 90f / spokes) * (10f + r * step - 1.6f)).ToIntVec3());
            }
            p.Rim(3f);
        }

        // an amphitheatre: rings of seats stepping down to the middle, each with a few ways through
        static void Terraces(PitPlan p, int step, int gaps, bool built)
        {
            TerracesBody(p, step, gaps, built);
            // round 56: two aisles of steps run straight down through every ring to the middle, a column at each foot
            float a0 = Rand.Range(0f, 360f);
            for (int s = 0; s < 2; s++)
            {
                Vector3 dir = Vector3Utility.FromAngleFlat(a0 + s * 180f + Rand.Range(-30f, 30f));
                p.Line(p.MidV + dir * 11f, p.MidV + dir * p.Reach, 2f, delegate(IntVec3 c) { if (p.In(c) && !p.Middle(c) && c.DistanceToEdge(p.map) > 7) { p.Clear(c); p.Floor(c, p.lo); } });
                Vector3 side = Vector3Utility.FromAngleFlat(a0 + s * 180f + 90f) * 2.2f;
                Post(p, (p.MidV + dir * 10.5f + side).ToIntVec3()); Post(p, (p.MidV + dir * 10.5f - side).ToIntVec3());
            }
        }

        static void TerracesBody(PitPlan p, int step, int gaps, bool built)
        {
            p.NoiseFloor(0.05f);
            int ring = 0;
            for (float r = 12f; r < p.Reach; r += step, ring++)
            {
                float rr = r;
                p.Disc(p.MidV, r + step, delegate(IntVec3 c) { float d = (p.V(c) - p.MidV).magnitude; if (d >= rr) p.Floor(c, ring % 2 == 0 ? p.main : p.hi); });
                p.Ring(p.MidV, r, gaps, 3f, delegate(IntVec3 c) { p.Solid(c, built); });
                int seats = Mathf.Max(3, Mathf.RoundToInt(r / 5f));
                float off = Rand.Range(0f, 360f);
                for (int s = 0; s < seats; s++) p.Slot((p.MidV + Vector3Utility.FromAngleFlat(off + s * 360f / seats) * (r + step / 2f)).ToIntVec3());
            }
            p.Rim(3f);
        }

        // ---------------------------------------------------------------- built shapes
        // a drowned town: streets in a grid, blocks of broken houses and an open square here and there
        static void Streets(PitPlan p, int block, int street, float squares)
        {
            p.NoiseFloor(0.06f);
            int pitch = block + street;
            for (int bz = 6; bz + block < p.H - 6; bz += pitch)
                for (int bx = 6; bx + block < p.W - 6; bx += pitch)
                {
                    CellRect r = new CellRect(bx, bz, block, block);
                    foreach (IntVec3 c in r.ExpandedBy(street / 2)) if (c.InBounds(p.map) && !r.Contains(c)) p.Floor(c, p.hi);   // the street
                    if (r.Contains(p.mid) || Chance(squares))                                                                     // a square
                    {
                        p.Slot(r.CenterCell);
                        if (!r.Contains(p.mid) && block >= 8) Fountain(p, r.CenterCell);      // round 48: with a fountain
                        continue;
                    }
                    Post(p, new IntVec3(bx - street / 2 - 1, 0, bz - street / 2 - 1));          // round 48: a column at the crossing
                    // one house, or two side by side, roofless and broken
                    if (Chance(0.5f))
                    {
                        p.Box(new CellRect(bx + 1, bz + 1, block - 2, block - 2), true, p.main, 2, 0.15f);
                        p.Slot(r.CenterCell);
                    }
                    else
                    {
                        int half = block / 2;
                        p.Box(new CellRect(bx + 1, bz + 1, half - 1, block - 2), true, p.main, 1, 0.15f);
                        p.Box(new CellRect(bx + half, bz + 1, block - half - 1, block - 2), true, p.main, 1, 0.15f);
                        p.Slot(new IntVec3(bx + half / 2, 0, bz + block / 2));
                        p.Slot(new IntVec3(bx + half + half / 2, 0, bz + block / 2));
                    }
                }
            p.Rim(4f);
        }

        // round 48: a fountain: a basin of the pool floor in a low ring broken in two places (the feature, if one lands
        // on the square's slot, stands in the middle of it)
        // ---- small helpers for the places' own structures
        // a spot on open ground, at least away from the hole and margin in from the edge
        static Vector3 PlaceSpot(PitPlan p, int margin, float away)
        {
            for (int t = 0; t < 40; t++)
            {
                IntVec3 c = new IntVec3(Rand.Range(margin, Mathf.Max(margin + 1, p.W - margin)), 0, Rand.Range(margin, Mathf.Max(margin + 1, p.H - margin)));
                if (!c.InHorDistOf(p.mid, p.keep + away) && !p.Solid(c)) return p.V(c);
            }
            return p.MidV + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Mathf.Min(p.keep + away, p.Reach * 0.8f);
        }
        static void Pad(PitPlan p, Vector3 at, float r, TerrainDef t)
        {
            p.Disc(at, r, delegate(IntVec3 c) { if (!p.Solid(c) && !p.Middle(c)) p.Floor(c, t); });
        }
        static CellRect RectAt(Vector3 at, int w, int h) { return new CellRect(Mathf.FloorToInt(at.x) - w / 2, Mathf.FloorToInt(at.z) - h / 2, w, h); }
        static void PadRect(PitPlan p, CellRect r, TerrainDef t)
        {
            foreach (IntVec3 c in r) if (c.InBounds(p.map) && !p.Solid(c) && !p.Middle(c)) p.Floor(c, t);
        }
        static void Posts(PitPlan p, Vector3 at, float r, int n, float turn)
        {
            for (int k = 0; k < n; k++) Post(p, (at + Vector3Utility.FromAngleFlat(turn + k * 360f / n) * r).ToIntVec3());
        }
        static void Chequer(PitPlan p, Vector3 at, float r)
        {
            p.Disc(at, r, delegate(IntVec3 c) { if (!p.Solid(c) && !p.Middle(c)) p.Floor(c, ((c.x / 2) + (c.z / 2)) % 2 == 0 ? p.hi : p.main); });
        }
        // a small built room, cleared first, with doors
        static void Hut(PitPlan p, Vector3 at, int w, int h, int doors, float broken)
        {
            CellRect r = RectAt(at, w, h);
            foreach (IntVec3 c in r) if (c.InBounds(p.map) && !p.Middle(c)) p.Clear(c);
            p.Box(r, true, p.hi, doors, broken);
            p.Slot(r.CenterCell);
        }
        static void Strip(PitPlan p, Vector3 a, Vector3 b, float width, TerrainDef t)
        {
            p.Line(a, b, width, delegate(IntVec3 c) { if (!p.Solid(c) && !p.Middle(c)) p.Floor(c, t); });
        }

        static void Fountain(PitPlan p, IntVec3 at)
        {
            Vector3 v = p.V(at);
            if (p.pool != null) p.Disc(v, 2.2f, delegate(IntVec3 c) { if (c != at) p.Floor(c, p.pool); });
            p.Ring(v, 3f, 2, 2f, delegate(IntVec3 c) { p.Wall(c); });
        }

        // a single column of the layer's own stone, or a lump of rock if there is no column to be had
        static ThingDef column;
        static void Post(PitPlan p, IntVec3 c)
        {
            if (!p.In(c) || p.Middle(c) || c.GetEdifice(p.map) != null) return;
            if (column == null) column = DefDatabase<ThingDef>.GetNamedSilentFail("Column");
            if (column == null || p.stuff == null) { p.Rock(c); return; }
            GenSpawn.Spawn(ThingMaker.MakeThing(column, p.stuff), c, p.map);
        }

        // a cathedral or a hall: one great room, two colonnades down its length, chapels along the sides and an apse at
        // one end (built walls, or the rock itself for the natural cathedrals)
        static void Nave(PitPlan p, bool built, int colPitch, int chapel)
        {
            p.NoiseFloor(0.05f);
            int m = 10;
            CellRect hall = p.Inset(m);
            bool alongX = Chance(0.5f);
            p.Box(hall, built, p.main, 4, built ? 0.04f : 0.2f);
            int across = alongX ? hall.Height : hall.Width;
            int lo = across / 3, hi = across * 2 / 3;
            int length = alongX ? hall.Width : hall.Height;
            for (int t = 6; t < length - 6; t += colPitch)
            {
                for (int side = 0; side < 2; side++)
                {
                    int o = side == 0 ? lo : hi;
                    IntVec3 c = alongX ? new IntVec3(hall.minX + t, 0, hall.minZ + o) : new IntVec3(hall.minX + o, 0, hall.minZ + t);
                    p.Disc(p.V(c), 1.2f, delegate(IntVec3 cell) { p.Solid(cell, built); });
                    IntVec3 between = alongX ? new IntVec3(c.x + colPitch / 2, 0, c.z) : new IntVec3(c.x, 0, c.z + colPitch / 2);
                    p.Slot(between);
                }
                // the aisle floor is the high floor, the nave the main
                for (int k = 1; k < lo - 1; k++)
                    for (int u = 0; u < colPitch && t + u < length; u++)
                    {
                        p.Floor(alongX ? new IntVec3(hall.minX + t + u, 0, hall.minZ + k) : new IntVec3(hall.minX + k, 0, hall.minZ + t + u), p.hi);
                        p.Floor(alongX ? new IntVec3(hall.minX + t + u, 0, hall.maxZ - k) : new IntVec3(hall.maxX - k, 0, hall.minZ + t + u), p.hi);
                    }
            }
            if (chapel > 0)
                for (int t = 10; t + chapel < length - 10; t += chapel * 2 + 4)
                {
                    CellRect a = alongX ? new CellRect(hall.minX + t, hall.minZ + 1, chapel, chapel) : new CellRect(hall.minX + 1, hall.minZ + t, chapel, chapel);
                    CellRect b = alongX ? new CellRect(hall.minX + t, hall.maxZ - chapel, chapel, chapel) : new CellRect(hall.maxX - chapel, hall.minZ + t, chapel, chapel);
                    p.Box(a, built, p.lo, 1, 0.1f); p.Box(b, built, p.lo, 1, 0.1f);
                    p.Slot(a.CenterCell); p.Slot(b.CenterCell);
                }
            // the apse: a half round at one end
            IntVec3 end = alongX ? new IntVec3(hall.maxX - across / 2, 0, hall.minZ + across / 2) : new IntVec3(hall.minX + across / 2, 0, hall.maxZ - across / 2);
            p.Ring(p.V(end), across * 0.35f, 2, 4f, delegate(IntVec3 c) { if (alongX ? c.x > end.x : c.z > end.z) p.Solid(c, built); });
            p.Slot(end);
            p.Rim(3f);
        }

        // a building of corridors with rooms off both sides: wards, classrooms, bedrooms, engine bays
        static void Complex(PitPlan p, int roomW, int roomD, int corridor)
        {
            p.NoiseFloor(0.05f);
            CellRect b = p.Inset(10);
            p.Box(b, true, p.hi, 4, 0.03f);
            int band = roomD * 2 + corridor;
            int spineX = p.mid.x;
            for (int z0 = b.minZ + 1; z0 + band <= b.maxZ; z0 += band + 1)
            {
                int cz = z0 + roomD;                                 // the corridor's first row
                for (int x0 = b.minX + 1; x0 + roomW <= b.maxX; x0 += roomW)
                {
                    if (Mathf.Abs(x0 + roomW / 2 - spineX) < roomW / 2 + corridor / 2 + 1) continue;     // the spine corridor
                    CellRect below = new CellRect(x0, z0, roomW, roomD);
                    CellRect above = new CellRect(x0, cz + corridor, roomW, roomD);
                    Room(p, below, true);
                    Room(p, above, false);
                }
                // the wall between this band and the next
                for (int x = b.minX; x <= b.maxX; x++) if (Mathf.Abs(x - spineX) > corridor / 2) p.Wall(new IntVec3(x, 0, z0 + band));
                for (int z = z0 + 2; z < z0 + band - 1; z += 6) { Post(p, new IntVec3(spineX - corridor / 2, 0, z)); Post(p, new IntVec3(spineX + corridor / 2, 0, z)); }      // round 74: pillars down the spine corridor
            }
            p.Rim(4f);
        }

        // The barber's shop's rooms (the user, 11 Dec: "mirrors and barber seats in the rooms"): along each room's back
        // wall two or three stations, a mirror against the wall and a barber's chair in front of it; one room in eight is
        // left bare.
        static void BarberRooms(PitPlan p)
        {
            ThingDef mirror = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_BarberMirror");
            ThingDef chair = DefDatabase<ThingDef>.GetNamedSilentFail(PitBarber.ChairDef);
            if (mirror == null || chair == null) return;
            for (int i = 0; i < p.rooms.Count; i++)
            {
                if (Chance(0.125f)) continue;
                CellRect r = p.rooms[i];
                bool doorNorth = p.roomDoorNorth[i];
                int back = doorNorth ? r.minZ + 1 : r.maxZ - 1, front = doorNorth ? back + 1 : back - 1;
                int[] xs = r.Width >= 9 && Chance(0.6f) ? new[] { r.minX + 2, r.CenterCell.x, r.maxX - 2 } : new[] { r.minX + 2, r.maxX - 2 };
                for (int k = 0; k < xs.Length; k++)
                {
                    IntVec3 m = new IntVec3(xs[k], 0, back), c = new IntVec3(xs[k], 0, front);
                    if (!Free(p, m) || !Free(p, c)) continue;
                    GenSpawn.Spawn(mirror, m, p.map);
                    GenSpawn.Spawn(chair, c, p.map);
                }
            }
        }

        // THE DROWNED CINEMA (the user, 11 Dec: "the cinema itself should have a giant screen ... they shouldn't be
        // multiple rooms stacked next to each other but, instead, a few corridors leading to a few at the edge of the right
        // and left"). The great hall stands north of the hole, its doors at the back (south) facing the hole: the great
        // screen across its far (north) wall (OS_PitFeature_CinemaScreenGrand), rows of seats facing it with an aisle down
        // the middle and one along each wall, and the projection room at the back beside the doors. A doorway in each side
        // wall opens on a walled corridor that runs out towards that edge of the layer and along it, branching to a few
        // screening rooms at the edge (Auditorium: a screen of its own, four rows of seats); one in ten has had its ceiling
        // down. The great screen plays a film from the start; about one side screen in three shows only static.
        static void Auditoria(PitPlan p)
        {
            p.NoiseFloor(0.05f);
            CellRect b = p.Inset(10);
            ThingDef screen = DefDatabase<ThingDef>.GetNamedSilentFail(Building_PitCinemaScreen.Def);
            ThingDef grand = DefDatabase<ThingDef>.GetNamedSilentFail(Building_PitCinemaScreen.GrandDef);
            ThingDef seats = DefDatabase<ThingDef>.GetNamedSilentFail(PitCinema.SeatsDef);
            const int RW = 17, RD = 14;
            List<int> films = new List<int>();
            for (int i = 0; i < PitCinema.Films.Length; i++) films.Add(i);
            films.Shuffle();

            // the great hall
            int cx = p.mid.x;
            int hallW = Mathf.Clamp(p.W - 2 * (10 + RW + 8), 31, 61) | 1;
            int hallMinZ = Mathf.Min(p.mid.z + Mathf.CeilToInt(p.keep) + 5, b.maxZ - 22);
            int hallH = Mathf.Clamp(b.maxZ - 1 - hallMinZ, 21, 44);
            CellRect hall = new CellRect(cx - hallW / 2, hallMinZ, hallW, hallH);
            int dz = hall.minZ + hallH / 2;                   // the side doorways
            foreach (IntVec3 c in hall) p.Floor(c, p.main);
            foreach (IntVec3 c in hall.EdgeCells)
            {
                bool door = (c.z == hall.minZ && Mathf.Abs(c.x - cx) <= 2) || ((c.x == hall.minX || c.x == hall.maxX) && Mathf.Abs(c.z - dz) <= 1);
                if (!door) p.Wall(c);
            }
            if (grand != null)
            {
                IntVec3 at = new IntVec3(cx, 0, hall.maxZ - 1);
                bool clear = true;
                foreach (IntVec3 c in GenAdj.OccupiedRect(at, Rot4.North, grand.size)) if (!p.In(c) || p.Middle(c) || c.GetEdifice(p.map) != null) { clear = false; break; }
                if (clear)
                {
                    Building_PitCinemaScreen s = GenSpawn.Spawn(ThingMaker.MakeThing(grand), at, p.map, Rot4.North) as Building_PitCinemaScreen;
                    if (s != null && films.Count > 0) { s.Show(films[films.Count - 1]); films.RemoveAt(films.Count - 1); }
                }
            }
            // the projection room, at the back beside the doors
            CellRect booth = new CellRect(cx + 5, hall.minZ, 7, 5);
            foreach (IntVec3 c in booth.EdgeCells) if (!(c.z == booth.maxZ && c.x == booth.minX + 3)) p.Wall(c);
            if (seats != null)
            {
                for (int z = hall.maxZ - 6; z >= hall.minZ + 7; z -= 2)
                    for (int x = hall.minX + 3; x <= hall.maxX - 3; x++)
                    {
                        if (Mathf.Abs(x - cx) <= 1 || Chance(0.08f)) continue;      // the aisle; now and then a seat gone
                        IntVec3 c = new IntVec3(x, 0, z);
                        if (Free(p, c)) GenSpawn.Spawn(seats, c, p.map);
                    }
                // boxes of popcorn and sweets dropped between the rows
                for (int k = 0; k < 14; k++) PitLoot.Items(p, "@snack", 1, 3, new IntVec3(Rand.Range(hall.minX + 3, hall.maxX - 2), 0, hall.maxZ - 7 - 2 * Rand.Range(0, Mathf.Max(1, (hall.maxZ - hall.minZ - 14) / 2))));
                PitLoot.Items(p, "@snack", 4, 8, new IntVec3(cx - 4, 0, hall.minZ + 2)); PitLoot.Items(p, "@snack", 4, 8, new IntVec3(cx - 6, 0, hall.minZ + 2));   // the sweet stall by the doors
            }

            // the corridors, and the screening rooms at the edges
            HashSet<IntVec3> corr = new HashSet<IntVec3>();
            List<CellRect> keepOut = new List<CellRect> { hall, booth };
            Action<int, int, int, int> strip = delegate(int x0, int z0, int x1, int z1)
            {
                for (int x = Mathf.Min(x0, x1); x <= Mathf.Max(x0, x1); x++)
                    for (int z = Mathf.Min(z0, z1); z <= Mathf.Max(z0, z1); z++) corr.Add(new IntVec3(x, 0, z));
            };
            // from the back doors to the hole
            strip(cx - 2, Mathf.FloorToInt(p.mid.z + p.keep) - 1, cx + 2, hall.minZ - 1);
            int rooms = Mathf.Clamp((b.Height - 6) / (RD + 6), 1, 3);
            for (int side = 0; side < 2; side++)
            {
                bool west = side == 0;
                int rx0 = west ? b.minX + 1 : b.maxX - RW;
                int xa = west ? rx0 + RW + 3 : rx0 - 4;                  // the corridor along the edge, beside the rooms
                if (west ? xa + 2 >= hall.minX : xa - 2 <= hall.maxX) continue;
                int doorX = west ? hall.minX - 1 : hall.maxX + 1;
                strip(doorX, dz - 1, xa, dz + 1);
                float step = (b.Height - 6 - RD) / (float)Mathf.Max(1, rooms - 1);
                for (int i = 0; i < rooms; i++)
                {
                    int rz0 = rooms == 1 ? dz - RD / 2 : b.minZ + 4 + Mathf.RoundToInt(step * i);
                    CellRect r = new CellRect(rx0, rz0, RW, RD);
                    int rcx = r.CenterCell.x, zb = r.minZ - 2;
                    strip(xa - 1, dz, xa + 1, zb);
                    strip(west ? rcx - 1 : rcx + 1, zb - 1, xa, zb + 1);
                    keepOut.Add(r);
                    Auditorium(p, r, screen, seats, films);
                }
            }
            foreach (IntVec3 c in corr) { if (!p.In(c)) continue; p.Clear(c); p.Floor(c, p.hi); }
            foreach (IntVec3 c in corr)
                foreach (IntVec3 o in GenAdj.AdjacentCells)
                {
                    IntVec3 n = c + o;
                    if (corr.Contains(n) || !p.In(n)) continue;
                    bool inside = false;
                    for (int k = 0; k < keepOut.Count && !inside; k++) inside = keepOut[k].Contains(n);
                    if (!inside) p.Wall(n);
                }
            p.Rim(4f);
        }

        static void Auditorium(PitPlan p, CellRect r, ThingDef screen, ThingDef seats, List<int> films)
        {
            foreach (IntVec3 c in r) p.Floor(c, p.main);
            int cx = r.CenterCell.x;
            foreach (IntVec3 c in r.EdgeCells)
                if (!(c.z == r.minZ && Mathf.Abs(c.x - cx) <= 1)) p.Wall(c);          // the doorway, in the middle of the south wall
            if (Chance(0.1f))
            {
                for (int k = 0; k < 6; k++) p.Rock(new IntVec3(Rand.Range(r.minX + 1, r.maxX), 0, Rand.Range(r.minZ + 2, r.maxZ)));
                return;
            }
            IntVec3 at = new IntVec3(cx, 0, r.maxZ - 1);
            if (screen != null && !p.Middle(at))
            {
                bool clear = true;
                foreach (IntVec3 c in GenAdj.OccupiedRect(at, Rot4.North, screen.size)) if (!p.In(c) || p.Middle(c) || c.GetEdifice(p.map) != null) { clear = false; break; }
                if (clear)
                {
                    Building_PitCinemaScreen s = GenSpawn.Spawn(ThingMaker.MakeThing(screen), at, p.map, Rot4.North) as Building_PitCinemaScreen;
                    if (s != null)
                    {
                        if (!Chance(0.35f))         // else it stays static, as it was made
                        {
                            if (films.Count == 0) { for (int i = 0; i < PitCinema.Films.Length; i++) films.Add(i); films.Shuffle(); }
                            s.Show(films[films.Count - 1]); films.RemoveAt(films.Count - 1);
                        }
                    }
                }
            }
            if (seats == null) return;
            for (int row = 0; row < 4; row++)
            {
                int z = r.maxZ - 4 - row * 2;
                if (z <= r.minZ + 1) break;
                for (int x = r.minX + 2; x <= r.maxX - 2; x++)
                {
                    if (Mathf.Abs(x - cx) <= 1 || Chance(0.1f)) continue;            // the aisle; now and then a seat gone
                    IntVec3 c = new IntVec3(x, 0, z);
                    if (Free(p, c)) GenSpawn.Spawn(seats, c, p.map);
                }
            }
        }

        // THE DROWNED THEATRE (the user, 11 Dec: "it is just a giant looping circle with drowned stages thrown here and
        // there"). One grand theatre round the hole, from the back: dressing rooms off a backstage corridor; the stage, a
        // wide platform of the high floor between its wings, with the drowned stage's footlit boards (OS_PitFeature_Stage,
        // where a diver performs, PitStage) along its front; the proscenium, a wall either side of the opening; the
        // orchestra pit, a sunken strip of the low floor; the stalls, rows of seats (OS_PitFeature_TheatreSeats) with an
        // aisle down the middle and at each side and one across; boxes along both side walls, a seat in each; and the
        // foyer at the front, its ceiling held up by columns, with three ways into the stalls. Outside, the street it
        // stood on.
        static void Theatre(PitPlan p)
        {
            p.NoiseFloor(0.05f);
            int bw = Mathf.Min(p.W - 24, 120), bh = Mathf.Min(p.H - 24, 130);
            CellRect b = new CellRect(p.mid.x - bw / 2, p.mid.z - bh / 2, bw, bh);
            p.Box(b, true, p.main, 0, 0.02f);
            for (int dx = -1; dx <= 1; dx++) { IntVec3 d = new IntVec3(b.CenterCell.x + dx, 0, b.minZ); p.Clear(d); }     // the front doors
            ThingDef seats = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_TheatreSeats");
            ThingDef stage = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_Stage");
            int cx = b.CenterCell.x;
            // backstage: dressing rooms along the back wall, their doors onto a corridor
            int dz0 = b.maxZ - 7, corrZ = b.maxZ - 10, backWall = b.maxZ - 11;
            for (int x0 = b.minX; x0 + 8 <= b.maxX; x0 += 7)
            {
                CellRect r = new CellRect(x0, dz0, 8, 8);
                foreach (IntVec3 c in r) p.Floor(c, p.hi);
                foreach (IntVec3 c in r.EdgeCells) if (!(c.z == r.minZ && Mathf.Abs(c.x - r.CenterCell.x) <= 0)) p.Wall(c);
                ThingDef mirror = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_BarberMirror");      // the dressing-table glass
                IntVec3 m = new IntVec3(r.CenterCell.x - 2, 0, r.maxZ - 1);
                if (mirror != null && Chance(0.7f) && Free(p, m)) GenSpawn.Spawn(mirror, m, p.map);
            }
            for (int x = b.minX + 1; x < b.maxX; x++)
            {
                for (int z = corrZ; z < dz0; z++) p.Floor(new IntVec3(x, 0, z), p.lo);
                bool door = x <= b.minX + 3 || x >= b.maxX - 3 || Mathf.Abs(x - cx) <= 1;
                if (!door) p.Wall(new IntVec3(x, 0, backWall));
            }
            // the stage and its wings
            int stageFront = b.maxZ - 24, openL = b.minX + 18, openR = b.maxX - 18;
            for (int z = stageFront; z < backWall; z++) for (int x = b.minX + 1; x < b.maxX; x++) p.Floor(new IntVec3(x, 0, z), p.hi);
            for (int x = b.minX + 1; x < b.maxX; x++) if (x < openL || x > openR) p.Wall(new IntVec3(x, 0, stageFront - 1));   // the proscenium
            if (stage != null)
            {
                int n = Mathf.Max(3, (openR - openL) / 14);
                for (int k = 0; k < n; k++)
                {
                    IntVec3 s = new IntVec3(openL + 4 + (openR - openL - 8) * k / Mathf.Max(1, n - 1), 0, stageFront + 2);
                    if (Free(p, s)) GenSpawn.Spawn(stage, s, p.map);
                }
            }
            // the orchestra pit
            for (int z = stageFront - 5; z <= stageFront - 2; z++) for (int x = openL; x <= openR; x++) p.Floor(new IntVec3(x, 0, z), p.lo);
            // the foyer, and the wall between it and the stalls with three ways through
            int foyerWall = b.minZ + 13;
            for (int z = b.minZ + 1; z < foyerWall; z++) for (int x = b.minX + 1; x < b.maxX; x++) p.Floor(new IntVec3(x, 0, z), p.hi);
            for (int x = b.minX + 1; x < b.maxX; x++)
            {
                bool way = Mathf.Abs(x - cx) <= 2 || Mathf.Abs(x - (b.minX + bw / 5)) <= 1 || Mathf.Abs(x - (b.maxX - bw / 5)) <= 1;
                if (!way) p.Wall(new IntVec3(x, 0, foyerWall));
            }
            for (int x = b.minX + 6; x < b.maxX - 4; x += 8) { Post(p, new IntVec3(x, 0, b.minZ + 4)); Post(p, new IntVec3(x, 0, b.minZ + 9)); }
            // the stalls
            int crossZ = (foyerWall + stageFront) / 2;
            if (seats != null)
                for (int z = stageFront - 8; z > foyerWall + 2; z -= 2)
                {
                    if (Mathf.Abs(z - crossZ) <= 1) continue;                               // the cross aisle
                    for (int x = b.minX + 8; x <= b.maxX - 8; x++)
                    {
                        if (Mathf.Abs(x - cx) <= 1 || Chance(0.06f)) continue;              // the centre aisle; a seat gone now and then
                        IntVec3 c = new IntVec3(x, 0, z);
                        if (Free(p, c)) GenSpawn.Spawn(seats, c, p.map);
                    }
                }
            // the boxes, along both side walls, gilt-floored, a seat in each
            for (int z = foyerWall + 4; z + 4 < stageFront - 2; z += 6)
                for (int side = 0; side < 2; side++)
                {
                    int x0 = side == 0 ? b.minX + 1 : b.maxX - 5;
                    CellRect box = new CellRect(x0, z, 5, 5);
                    foreach (IntVec3 c in box) p.Floor(c, p.hi);
                    foreach (IntVec3 c in box.EdgeCells)
                    {
                        bool open = side == 0 ? c.x == box.maxX && c.z > box.minZ && c.z < box.maxZ : c.x == box.minX && c.z > box.minZ && c.z < box.maxZ;
                        if (!open) p.Wall(c);
                    }
                    IntVec3 s = box.CenterCell;
                    if (seats != null && Free(p, s)) GenSpawn.Spawn(seats, s, p.map);
                }
            p.Rim(4f);
        }

        // ---------------------------------------------------------------- furnished rooms (the user, 11 Dec)
        // The places built of Complex's rooms are furnished as what they are, room by room: the launderette's shops of
        // washing machines, the school's classrooms of desks with lockers down the corridors, the fire station's
        // appliance bays, dormitories and mess, the dairy's milk rooms, churning rooms, cheese rooms and scullery.
        static ThingDef F(string n) { return DefDatabase<ThingDef>.GetNamedSilentFail(n.StartsWith("OS_") ? n : "OS_PitFeature_" + n); }
        static void Put(PitPlan p, ThingDef d, int x, int z) { IntVec3 c = new IntVec3(x, 0, z); if (d != null && Free(p, c)) GenSpawn.Spawn(d, c, p.map); }

        static void Furnish(PitPlan p, string key)
        {
            for (int i = 0; i < p.rooms.Count; i++)
            {
                CellRect r = p.rooms[i];
                bool doorNorth = p.roomDoorNorth[i];
                int back = doorNorth ? r.minZ + 1 : r.maxZ - 1, dz = doorNorth ? 1 : -1, depth = r.Height - 2;     // rows k = 0 (back) .. depth - 1 (by the door)
                int cx = r.CenterCell.x;
                try
                {
                    switch (key)
                    {
                        case "Launderette": Launderette(p, r, back, dz, depth, cx); break;
                        case "School": Classroom(p, r, back, dz, depth, cx); break;
                        case "FireStation": FireRoom(p, r, back, dz, depth, cx); break;
                        case "Dairy": DairyRoom(p, r, back, dz, depth, cx); break;
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] furnishing the cesspit's " + key + ": " + e, 81240141); }
            }
            if (key == "School") AlongCorridors(p, F("Locker"), 0.75f);
            if (key == "FireStation") AlongCorridors(p, F("HoseReel"), 0.12f);
        }

        // a shop: washing machines all along the back and down both sides, a back-to-back island of them in the middle,
        // folding tables between, seats along the front either side of the door
        static void Launderette(PitPlan p, CellRect r, int back, int dz, int depth, int cx)
        {
            ThingDef m = F(PitLaunderette.MachineDef), bench = F("LaunderetteBench"), table = F("FoldingTable");
            for (int x = r.minX + 1; x <= r.maxX - 1; x++) Put(p, m, x, back);
            for (int k = 1; k <= depth - 4; k++) { Put(p, m, r.minX + 1, back + dz * k); Put(p, m, r.maxX - 1, back + dz * k); }
            if (r.Width >= 15)
                for (int x = r.minX + 5; x <= r.maxX - 5; x++) { Put(p, m, x, back + dz * 4); Put(p, m, x, back + dz * 5); }
            Put(p, table, r.minX + 3, back + dz * (depth - 3)); Put(p, table, r.maxX - 3, back + dz * (depth - 3));
            int front = back + dz * (depth - 1);
            for (int x = r.minX + 2; x <= r.maxX - 2; x++) if (Mathf.Abs(x - cx) > 2 && Chance(0.8f)) Put(p, bench, x, front);
        }

        // a classroom: the blackboard on the back wall, rows of desks facing it
        static void Classroom(PitPlan p, CellRect r, int back, int dz, int depth, int cx)
        {
            Put(p, F(PitSchool.BoardDef), cx, back);
            ThingDef desk = F("SchoolDesk");
            for (int k = 3; k <= depth - 2; k += 2)
                for (int x = r.minX + 2; x <= r.maxX - 2; x += 2)
                    if (Chance(0.92f)) Put(p, desk, x, back + dz * k);
        }

        // the fire station: an appliance bay (two engines, the crews' gear along the back, hose reels on the walls), a
        // dormitory (bunks down both sides, lockers at the back) or the mess (the stove, lockers)
        static void FireRoom(PitPlan p, CellRect r, int back, int dz, int depth, int cx)
        {
            float roll = Rand.Value;
            if (roll < 0.55f)
            {
                ThingDef gear = F("GearRack"), reel = F("HoseReel"), engine = F(PitFireStation.EngineDef);
                for (int x = r.minX + 2; x <= r.maxX - 2; x += 2) Put(p, gear, x, back);
                for (int k = 3; k < depth - 2; k += 4) { Put(p, reel, r.minX + 1, back + dz * k); Put(p, reel, r.maxX - 1, back + dz * k); }
                Put(p, engine, cx - 3, back + dz * (depth / 2)); Put(p, engine, cx + 3, back + dz * (depth / 2));
            }
            else if (roll < 0.85f)
            {
                ThingDef bunk = F("BunkBed"), locker = F("Locker");
                for (int x = r.minX + 2; x <= r.maxX - 2; x += 2) Put(p, locker, x, back);
                for (int k = 2; k < depth - 2; k += 2) { Put(p, bunk, r.minX + 1, back + dz * k); Put(p, bunk, r.maxX - 1, back + dz * k); }
            }
            else
            {
                Put(p, F(PitFireStation.StoveDef), cx, back);
                ThingDef locker = F("Locker");
                for (int x = r.minX + 1; x <= r.maxX - 1; x++) if (Mathf.Abs(x - cx) > 2 && Chance(0.6f)) Put(p, locker, x, back);
            }
        }

        // the dairy: a milk room (slate shelves of milk pans round the walls, the separator), a churning room (churns,
        // the butter-worker, milk churns), a cheese room (shelves of named cheeses, the press) or the scullery (pails)
        static void DairyRoom(PitPlan p, CellRect r, int back, int dz, int depth, int cx)
        {
            int kind = Rand.Range(0, 4);
            ThingDef wall = kind == 0 ? F("SlateShelf") : kind == 2 ? F("CheeseShelf") : kind == 3 ? F("PailRack") : F("MilkChurn");
            for (int x = r.minX + 1; x <= r.maxX - 1; x++) if (Mathf.Abs(x - cx) > 0 || kind != 2) Put(p, wall, x, back);
            for (int k = 2; k <= depth - 3; k += 2) { Put(p, wall, r.minX + 1, back + dz * k); Put(p, wall, r.maxX - 1, back + dz * k); }
            int mid = back + dz * (depth / 2);
            if (kind == 0) Put(p, F("Separator"), cx, mid);
            else if (kind == 1) { Put(p, F("ButterChurn"), cx - 3, back + dz * 2); Put(p, F("ButterChurn"), cx + 3, back + dz * 2); Put(p, F("ButterWorker"), cx, mid); }
            else if (kind == 2) Put(p, F(PitDairy.PressDef), cx, mid);
            else Put(p, F("MilkChurn"), cx, mid);
        }

        static CellRect Centred(PitPlan p, int w, int h) { return new CellRect(p.mid.x - w / 2, p.mid.z - h / 2, w, h); }

        // THE BALLROOM (the user, 11 Dec: "does not look like a ballroom"). One great hall of parquet round the hole:
        // pilasters down the walls, a gilt mirror between each pair, little gold chairs lining the walls between them, the
        // band's dais at the north end, and chandeliers hung over the floor on a grid (the dance floor itself is the
        // chequer round the middle, Extras). PitBallroom still hangs its own mirrors and sets its chairs each dive.
        static void BallroomHall(PitPlan p)
        {
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, Mathf.Min(p.W - 24, 140), Mathf.Min(p.H - 24, 110));
            p.Box(b, true, p.main, 4, 0f);
            ThingDef mirror = F(PitBallroom.MirrorDef), chair = F(PitBallroom.ChairDef), chand = F("Chandelier");
            for (int side = 0; side < 4; side++)
            {
                bool alongX = side < 2;
                int n = alongX ? b.Width : b.Height;
                for (int t = 2; t < n - 2; t++)
                {
                    IntVec3 wall = side == 0 ? new IntVec3(b.minX + t, 0, b.maxZ) : side == 1 ? new IntVec3(b.minX + t, 0, b.minZ)
                        : side == 2 ? new IntVec3(b.minX, 0, b.minZ + t) : new IntVec3(b.maxX, 0, b.minZ + t);
                    IntVec3 inward = side == 0 ? IntVec3.South : side == 1 ? IntVec3.North : side == 2 ? IntVec3.East : IntVec3.West;
                    if (!p.Solid(wall)) continue;                                   // a doorway
                    IntVec3 c = wall + inward;
                    if (t % 10 == 0) Post(p, c);
                    else if (t % 10 == 5) { if (mirror != null && Free(p, c)) GenSpawn.Spawn(mirror, c, p.map); }
                    else if (t % 2 == 1 && Chance(0.85f)) { if (chair != null && Free(p, c)) GenSpawn.Spawn(chair, c, p.map); }
                }
            }
            CellRect dais = new CellRect(b.CenterCell.x - 12, b.maxZ - 8, 25, 6);
            foreach (IntVec3 c in dais) p.Floor(c, p.hi);
            for (int x = b.minX + 12; x < b.maxX - 10; x += 16)
                for (int z = b.minZ + 10; z < b.maxZ - 12; z += 14)
                    if (chand != null) Put(p, chand, x, z);
            p.Rim(4f);
        }

        // THE PIGEON LOFT (the user, 11 Dec: "a bunch of open squares with nothing around"). Back yards on a grid, each
        // fenced, with a gate; at the back of each the loft shed, nest boxes along its back and sides, the racing clock on
        // its shelf in some, a race basket by the door; in the yard the corn bin and grit pan, race baskets, and the
        // loft's slot for the dovecote (PitLoft's) in the middle.
        static void Yards(PitPlan p)
        {
            p.NoiseFloor(0.05f);
            CellRect area = p.Inset(10);
            const int PW = 20, PH = 17;
            ThingDef nest = F("NestBoxes"), bin = F("CornBin"), basket = F("RaceBasket"), clock = F("RaceClock");
            for (int z0 = area.minZ; z0 + PH <= area.maxZ; z0 += PH)
                for (int x0 = area.minX; x0 + PW <= area.maxX; x0 += PW)
                {
                    CellRect plot = new CellRect(x0, z0, PW, PH);
                    if (plot.ExpandedBy(4).Contains(p.mid)) continue;               // the hole's own yard is left open
                    foreach (IntVec3 c in plot.EdgeCells)
                    {
                        bool gate = c.z == plot.minZ && Mathf.Abs(c.x - plot.CenterCell.x) <= 1;
                        if (!gate && !Chance(0.12f)) p.Wall(c);
                    }
                    CellRect shed = new CellRect(x0 + 3, plot.maxZ - 8, 12, 7);
                    foreach (IntVec3 c in shed) p.Floor(c, p.hi);
                    foreach (IntVec3 c in shed.EdgeCells) if (!(c.z == shed.minZ && Mathf.Abs(c.x - shed.CenterCell.x) <= 0)) p.Wall(c);
                    for (int x = shed.minX + 1; x <= shed.maxX - 1; x++) Put(p, nest, x, shed.maxZ - 1);
                    for (int z = shed.minZ + 2; z <= shed.maxZ - 2; z++) { Put(p, nest, shed.minX + 1, z); Put(p, nest, shed.maxX - 1, z); }
                    if (Chance(0.5f)) Put(p, clock, shed.CenterCell.x + 2, shed.maxZ - 2);
                    if (Chance(0.5f)) Put(p, basket, shed.minX + 2, shed.minZ + 1);
                    Put(p, bin, plot.minX + 2, shed.minZ - 2);
                    for (int k = Rand.Range(0, 3); k > 0; k--) Put(p, basket, Rand.Range(plot.minX + 2, plot.maxX - 1), Rand.Range(plot.minZ + 2, shed.minZ - 1));
                    p.Slot(new IntVec3(plot.CenterCell.x + 4, 0, plot.minZ + 4));
                }
            p.Rim(4f);
        }

        // THE BREWERY (the user, 11 Dec: "sad, repetitive"). A yard of flags at the front with the drays standing in it;
        // the brewery behind: the brewhouse on the west side (the coppers along the back wall, the mash tuns before them,
        // rows of cooling trays) and the cellar on the east, a door between, long stillages of casks in rows with aisles
        // across; the named casks (PitBrewery's) go in the cellar's aisles.
        static void BreweryOld(PitPlan p)          // the old one; BreweryLayout is in PitPlaces23.cs
        {
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, Mathf.Min(p.W - 24, 130), Mathf.Min(p.H - 24, 120));
            int yardH = b.Height / 4;
            CellRect bldg = new CellRect(b.minX, b.minZ + yardH, b.Width, b.Height - yardH);
            for (int z = b.minZ; z < bldg.minZ; z++) for (int x = b.minX; x <= b.maxX; x++) p.Floor(new IntVec3(x, 0, z), p.hi);
            p.Box(bldg, true, p.main, 0, 0.02f);
            int split = bldg.CenterCell.x;
            foreach (int dx in new[] { bldg.minX + bldg.Width / 4, bldg.minX + 3 * bldg.Width / 4 })
                for (int k = -1; k <= 1; k++) p.Clear(new IntVec3(dx + k, 0, bldg.minZ));
            for (int z = bldg.minZ + 1; z < bldg.maxZ; z++) if (Mathf.Abs(z - bldg.CenterCell.z) > 1) p.Wall(new IntVec3(split, 0, z));
            ThingDef copper = F("Copper"), tun = F("MashTun"), tray = F("CoolingTray"), rack = F("CaskRack"), dray = F("Dray");
            for (int x = bldg.minX + 4; x < split - 3; x += 8) Put(p, copper, x, bldg.maxZ - 2);
            for (int x = bldg.minX + 6; x < split - 3; x += 6) Put(p, tun, x, bldg.maxZ - 8);
            for (int z = bldg.maxZ - 14; z > bldg.minZ + 4; z -= 4)
                for (int x = bldg.minX + 3; x < split - 2; x += 3) if (Chance(0.8f)) Put(p, tray, x, z);
            for (int z = bldg.minZ + 3; z < bldg.maxZ - 2; z += 3)
                for (int x = split + 3; x < bldg.maxX - 2; x++)
                {
                    if ((x - split) % 13 == 0)                                                                  // the aisles across
                    {
                        if (Chance(0.3f)) p.Slot(new IntVec3(x, 0, z + 1));
                        else if (Chance(0.45f)) PitLoot.Items(p, "@alcohol", 1, 4, new IntVec3(x, 0, z + 1));      // bottles and jars left out
                        continue;
                    }
                    Put(p, rack, x, z);
                }
            for (int k = 0; k < 3; k++) Put(p, dray, Rand.Range(b.minX + 6, b.maxX - 6), Rand.Range(b.minZ + 3, bldg.minZ - 3));
            p.Rim(4f);
        }

        // THE BOWLING ALLEY (the user, 11 Dec: "just endless corridors"). A concourse across the middle round the hole,
        // with the ball racks, the shoe hire's pigeonholes and seats; out of it, north and south, two halls of lanes:
        // each a strip of maple between two gutters, the head of the lane with its scoreboard (PitLanes' lane, where a
        // diver bowls the last frame) at the approach, a ball return between each pair, the pins standing on the deck at
        // the far end, and the machinery's wall behind them.
        static void Alley(PitPlan p)
        {
            p.NoiseFloor(0.05f);
            CellRect b = new CellRect(p.mid.x - Mathf.Min(p.W - 24, 150) / 2, 10, Mathf.Min(p.W - 24, 150), p.H - 20);
            p.Box(b, true, p.hi, 2, 0f);
            ThingDef lane = F(PitLanes.LaneDef), pins = F("PinDeck"), ret = F("BallReturn"), balls = F("BallRack"), shoes = F("ShoeRack"), seats = F("LaunderetteBench");
            int half = 10;
            for (int z = p.mid.z - half; z <= p.mid.z + half; z++) for (int x = b.minX + 1; x < b.maxX; x++) p.Floor(new IntVec3(x, 0, z), p.hi);
            for (int dir = -1; dir <= 1; dir += 2)
            {
                int start = p.mid.z + dir * (half + 1);
                int room = dir > 0 ? b.maxZ - start - 1 : start - b.minZ - 1;
                int len = Mathf.Min(44, room - 4);
                if (len < 12) continue;
                int li = 0;
                for (int x0 = b.minX + 3; x0 + 4 < b.maxX - 2; x0 += 5, li++)
                {
                    for (int s = 0; s <= len; s++)
                    {
                        int z = start + dir * s;
                        p.Floor(new IntVec3(x0, 0, z), p.lo); p.Floor(new IntVec3(x0 + 3, 0, z), p.lo);
                        p.Floor(new IntVec3(x0 + 1, 0, z), p.main); p.Floor(new IntVec3(x0 + 2, 0, z), p.main);
                    }
                    Put(p, lane, x0 + 1, start + dir);
                    if (li % 2 == 1) Put(p, ret, x0 - 1, start + dir * 2);
                    Put(p, pins, x0 + 1, start + dir * len);
                    for (int x = x0 - 1; x <= x0 + 4; x++) p.Wall(new IntVec3(x, 0, start + dir * (len + 2)));
                }
                for (int x = b.minX + 4; x < b.maxX - 3; x++) if (Chance(0.35f) && Mathf.Abs(x - p.mid.x) > 10) Put(p, seats, x, p.mid.z + dir * (half - 1));
            }
            for (int x = b.minX + 6; x < b.maxX - 6; x += 7) { if (Mathf.Abs(x - p.mid.x) > 10) { Put(p, balls, x, p.mid.z + 4); Put(p, balls, x, p.mid.z - 4); } }
            for (int x = b.minX + 2; x < b.minX + 9; x++) Put(p, shoes, x, p.mid.z);
            p.Rim(4f);
        }

        // ---------------------------------------------------------------- the second round of places (the user, 11 Dec)
        static void Walls(PitPlan p, CellRect r, TerrainDef floor) { p.Box(r, true, floor, 0, 0f); }
        // an opening w wide in the wall at c, along x (a north or south wall) or along z (an east or west wall)
        static void Gap(PitPlan p, IntVec3 c, bool alongX, int w)
        {
            for (int k = -(w / 2); k <= w / 2; k++) { IntVec3 d = alongX ? new IntVec3(c.x + k, 0, c.z) : new IntVec3(c.x, 0, c.z + k); p.Clear(d); p.doors.Add(d); }
        }
        // a 3x3 (or bigger) thing at c, only where all its cells are free
        static void PutBig(PitPlan p, ThingDef d, IntVec3 c)
        {
            if (d == null) return;
            foreach (IntVec3 q in GenAdj.OccupiedRect(c, Rot4.North, d.size)) if (!Free(p, q)) return;
            GenSpawn.Spawn(d, c, p.map);
        }
        static void Along(PitPlan p, ThingDef d, CellRect r, int step, float chance)
        {
            // against the inside of the four walls of r, every step cells
            for (int x = r.minX + 1; x <= r.maxX - 1; x += step) { if (Chance(chance)) Put(p, d, x, r.maxZ - 1); if (Chance(chance)) Put(p, d, x, r.minZ + 1); }
            for (int z = r.minZ + 2; z <= r.maxZ - 2; z += step) { if (Chance(chance)) Put(p, d, r.minX + 1, z); if (Chance(chance)) Put(p, d, r.maxX - 1, z); }
        }

        // THE WISHING FLOOR ("the floor is labeled as coins but it doesnt look it. same looping circle structure"). A plain
        // of coins going on into the dark (the coin floor has its own texture now, CesspitDive), drifts of silt here and
        // there; and the bottoms of wells: a ring of fallen well-stone, and in it the place a bucket hangs down on its rope
        // out of nowhere (PitWishes' buckets go in these slots first).
        static void WishingFloor(PitPlan p)
        {
            foreach (IntVec3 c in p.map.AllCells) p.Floor(c, p.main);
            Perlin n = new Perlin(0.04, 2.0, 0.5, 3, Rand.Int, QualityMode.Medium);
            foreach (IntVec3 c in p.map.AllCells) if (n.GetValue(c.x, 0, c.z) < -0.55) p.Floor(c, p.lo);
            for (int k = 0; k < 40; k++)
            {
                Vector3 at = PlaceSpot(p, 14, 9f);
                p.Ring(at, 3.2f, 0, 0f, delegate(IntVec3 c) { p.Floor(c, p.hi); });
                p.Ring(at, 2.6f, 0, 0f, delegate(IntVec3 c) { p.Floor(c, p.hi); });
                p.Slot(at.ToIntVec3());
            }
            p.Rim(4f);
        }

        // THE TOWN HALL ("at least looks different but it is empty and has nothing"). One building round the hole: the
        // entrance hall in the middle; in front, the porch with the noticeboards on its wall (PitTownHall's); behind, the
        // council chamber, a horseshoe of benches facing the mayor's chair; to the west the mayor's parlour and the
        // register office with its counter and ledgers; to the east the clock tower's room and the balcony.
        static void TownHallRooms(PitPlan p)          // the old one; TownHallLayout is in PitPlaces27.cs
        {
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, Mathf.Min(p.W - 24, 120), Mathf.Min(p.H - 24, 96));
            Walls(p, b, p.main);
            int cx = b.CenterCell.x, third = b.Width / 3, x1 = b.minX + third, x2 = b.maxX - third;
            int porchTop = b.minZ + 9, chamberBot = b.CenterCell.z + 10, midZ = b.CenterCell.z;
            // the porch across the front: three ways in, the noticeboards on its back wall
            for (int x = b.minX; x <= b.maxX; x++) p.Wall(new IntVec3(x, 0, porchTop));
            for (int z = b.minZ + 1; z < porchTop; z++) for (int x = b.minX + 1; x < b.maxX; x++) p.Floor(new IntVec3(x, 0, z), p.hi);
            Gap(p, new IntVec3(cx, 0, b.minZ), true, 5); Gap(p, new IntVec3(b.minX + 12, 0, b.minZ), true, 3); Gap(p, new IntVec3(b.maxX - 12, 0, b.minZ), true, 3);
            Gap(p, new IntVec3(cx, 0, porchTop), true, 5);
            ThingDef board = F(PitTownHall.BoardDef);
            for (int x = b.minX + 6; x < b.maxX - 5; x += 14) if (Mathf.Abs(x - cx) > 4) Put(p, board, x, porchTop - 1);
            // the wings: west and east of the entrance hall, front and back
            for (int z = porchTop + 1; z < b.maxZ; z++) { p.Wall(new IntVec3(x1, 0, z)); p.Wall(new IntVec3(x2, 0, z)); }
            for (int x = b.minX; x <= x1; x++) p.Wall(new IntVec3(x, 0, midZ));
            for (int x = x2; x <= b.maxX; x++) p.Wall(new IntVec3(x, 0, midZ));
            for (int x = x1; x <= x2; x++) p.Wall(new IntVec3(x, 0, chamberBot));
            Gap(p, new IntVec3(x1, 0, (porchTop + midZ) / 2), false, 3); Gap(p, new IntVec3(x2, 0, (porchTop + midZ) / 2), false, 3);
            Gap(p, new IntVec3(x1, 0, (midZ + b.maxZ) / 2), false, 3); Gap(p, new IntVec3(x2, 0, (midZ + b.maxZ) / 2), false, 3);
            Gap(p, new IntVec3(cx, 0, chamberBot), true, 5);
            // the council chamber: the mayor's chair at the back, the benches in a horseshoe opening towards it
            ThingDef bench = F("CouncilBench"), mayor = F("MayorChair");
            int top = b.maxZ - 3;
            Put(p, mayor, cx, top);
            for (int ring = 0; ring < 3; ring++)
            {
                int hw = 6 + ring * 3, bot = top - 10 - ring * 3;
                for (int z = top - 3; z >= bot; z--) { Put(p, bench, cx - hw, z); Put(p, bench, cx + hw, z); }
                for (int x = cx - hw + 1; x <= cx + hw - 1; x++) if (Mathf.Abs(x - cx) > 1) Put(p, bench, x, bot);
            }
            // the mayor's parlour (west, back): armchairs, palms, his clock
            CellRect parlour = new CellRect(b.minX, midZ, x1 - b.minX + 1, b.maxZ - midZ + 1);
            Put(p, F("Armchair"), parlour.CenterCell.x - 2, parlour.maxZ - 3); Put(p, F("Armchair"), parlour.CenterCell.x + 2, parlour.maxZ - 3);
            Put(p, F("Nightstand"), parlour.CenterCell.x, parlour.maxZ - 3);
            Put(p, F("PottedPalm"), parlour.minX + 1, parlour.maxZ - 1); Put(p, F("PottedPalm"), parlour.maxX - 1, parlour.maxZ - 1);
            Put(p, F("DirectoryShelf"), parlour.minX + 1, parlour.CenterCell.z);
            // the register office (west, front): the counter across it, ledgers on the back wall
            CellRect reg = new CellRect(b.minX, porchTop, x1 - b.minX + 1, midZ - porchTop + 1);
            for (int x = reg.minX + 1; x <= reg.maxX - 4; x++) Put(p, F("Counter"), x, reg.CenterCell.z);
            for (int x = reg.minX + 1; x <= reg.maxX - 1; x += 2) Put(p, F("DirectoryShelf"), x, reg.maxZ - 1);
            // the clock tower's room (east, back): the town clock, stopped; the balcony (east, front) open on the dark
            CellRect tower = new CellRect(x2, midZ, b.maxX - x2 + 1, b.maxZ - midZ + 1);
            Put(p, F("TownClock"), tower.CenterCell.x, tower.maxZ - 2);
            for (int z = tower.minZ + 2; z < tower.maxZ - 3; z += 2) Post(p, new IntVec3(tower.maxX - 2, 0, z));       // the stairs up, newel posts
            CellRect balc = new CellRect(x2, porchTop, b.maxX - x2 + 1, midZ - porchTop + 1);
            foreach (IntVec3 c in balc) if (!p.Solid(c)) p.Floor(c, p.hi);
            for (int z = balc.minZ + 2; z < balc.maxZ - 1; z += 3) p.Clear(new IntVec3(b.maxX, 0, z));                  // the balustrade, open
            p.Rim(4f);
        }

        // THE POST OFFICE ("endless corridors"). One long dim hall: the public side at the front, three doors and the
        // parcel scales; the counter right across with its brass grille; behind it the sorting floor, racks of
        // pigeonholes in long rows to the ceiling (PitPost's) with the sorting tables between and the mail sacks.
        static void PostOffice(PitPlan p)
        {
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, Mathf.Min(p.W - 24, 140), Mathf.Min(p.H - 24, 110));
            Walls(p, b, p.main);
            int cx = b.CenterCell.x;
            Gap(p, new IntVec3(cx, 0, b.minZ), true, 5); Gap(p, new IntVec3(b.minX + 20, 0, b.minZ), true, 3); Gap(p, new IntVec3(b.maxX - 20, 0, b.minZ), true, 3);
            int counter = b.minZ + 12;
            for (int z = b.minZ + 1; z < counter; z++) for (int x = b.minX + 1; x < b.maxX; x++) p.Floor(new IntVec3(x, 0, z), p.hi);
            ThingDef ctr = F("Counter"), scales = F("ParcelScales"), holes = F("OS_PitFeature_Pigeonholes"), table = F("SortingTable"), sacks = F("MailSacks");
            for (int x = b.minX + 4; x <= b.maxX - 4; x++) if (Mathf.Abs(x - (b.minX + 10)) > 1) Put(p, ctr, x, counter);
            for (int x = b.minX + 8; x < b.maxX - 6; x += 18) Put(p, scales, x, counter - 2);
            for (int x = b.minX + 3; x < b.maxX - 2; x += 4) if (Chance(0.5f)) Put(p, F("LaunderetteBench"), x, b.minZ + 2);
            for (int z = counter + 4, row = 0; z < b.maxZ - 2; z += 5, row++)
            {
                for (int x = b.minX + 3; x <= b.maxX - 3; x++)
                {
                    if ((x - b.minX) % 20 < 2) continue;                       // the gangways across
                    Put(p, holes, x, z);
                    if (row % 2 == 0 && (x - b.minX) % 6 == 3) Put(p, table, x, z + 2);
                }
                if (Chance(0.7f)) Put(p, sacks, Rand.Range(b.minX + 3, b.maxX - 3), z + 2);
            }
            for (int z = counter + 2; z < b.maxZ - 1; z += 3) { Put(p, holes, b.minX + 1, z); Put(p, holes, b.maxX - 1, z); }
            p.Rim(4f);
        }

        // THE GRAND HOTEL ("has no reception and the rooms are all empty"). Corridors of guest rooms (Complex), and round the
        // hole the lobby: carpet, pillars, palms, armchairs, the reception desk along its back with the keys behind it
        // (PitHotel's front desks); every room a bed turned down, a nightstand, a wardrobe and a chair.
        static void HotelGrid(PitPlan p)          // the old one; HotelLayout is in PitPlaces6.cs
        {
            Complex(p, 10, 10, 4);
            CellRect lobby = Centred(p, 44, 30);
            foreach (IntVec3 c in lobby) { p.Clear(c); p.Floor(c, p.hi); }
            Walls(p, lobby, null);
            int cx = lobby.CenterCell.x, cz = lobby.CenterCell.z;
            Gap(p, new IntVec3(cx, 0, lobby.minZ), true, 5); Gap(p, new IntVec3(cx, 0, lobby.maxZ), true, 3);
            Gap(p, new IntVec3(lobby.minX, 0, cz), false, 3); Gap(p, new IntVec3(lobby.maxX, 0, cz), false, 3);
            ThingDef desk = F(PitHotel.DeskDef), palm = F("PottedPalm"), arm = F("Armchair");
            for (int x = cx - 6; x <= cx + 6; x++) if (Mathf.Abs(x - cx) != 7) Put(p, desk, x, lobby.maxZ - 3);
            for (int x = cx - 5; x <= cx + 5; x += 2) Put(p, F("DirectoryShelf"), x, lobby.maxZ - 1);
            for (int x = lobby.minX + 6; x < lobby.maxX - 4; x += 8) { Post(p, new IntVec3(x, 0, lobby.minZ + 6)); Post(p, new IntVec3(x, 0, lobby.maxZ - 7)); }
            Put(p, palm, lobby.minX + 1, lobby.minZ + 1); Put(p, palm, lobby.maxX - 1, lobby.minZ + 1); Put(p, palm, lobby.minX + 1, lobby.maxZ - 1); Put(p, palm, lobby.maxX - 1, lobby.maxZ - 1);
            for (int k = 0; k < 4; k++) { Put(p, arm, lobby.minX + 3 + k * 2, lobby.minZ + 3); Put(p, arm, lobby.maxX - 3 - k * 2, lobby.minZ + 3); }
            for (int i = p.rooms.Count - 1; i >= 0; i--) if (p.rooms[i].Overlaps(lobby.ExpandedBy(1))) { p.rooms.RemoveAt(i); p.roomDoorNorth.RemoveAt(i); }
            for (int i = 0; i < p.rooms.Count; i++)
            {
                CellRect r = p.rooms[i];
                bool doorNorth = p.roomDoorNorth[i];
                int back = doorNorth ? r.minZ + 1 : r.maxZ - 1, dz = doorNorth ? 1 : -1, rx = r.CenterCell.x;
                if (Chance(0.06f)) continue;                                   // a room stripped bare by the water
                Put(p, F("HotelBed"), rx, back);
                Put(p, F("Nightstand"), rx + 1, back); Put(p, F("Nightstand"), rx - 1, back);
                Put(p, F("Wardrobe"), r.minX + 1, back + dz * 3);
                Put(p, F("Armchair"), r.maxX - 1, back + dz * 4);
                if (Chance(0.3f)) Put(p, palm, r.maxX - 1, back);
            }
            p.Rim(4f);
        }

        // THE BATHHOUSE ("the pools are 1x1 structures and the bathhouse doesnt have a bathhouse structure"). One great
        // building: the changing rooms along the front, cubicles with a bench and lockers; the great hall behind, its
        // pools (PitBath's, basins three cells across now) in rows going off into the dark, each in a ring of tile, pillars
        // between; a steam room in each back corner.
        static void Bathhouse(PitPlan p)
        {
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, Mathf.Min(p.W - 20, 160), Mathf.Min(p.H - 20, 130));
            Walls(p, b, p.main);
            int cx = b.CenterCell.x;
            Gap(p, new IntVec3(cx, 0, b.minZ), true, 5);
            int front = b.minZ + 8;
            for (int x = b.minX; x <= b.maxX; x++) p.Wall(new IntVec3(x, 0, front));
            for (int g = b.minX + 10; g < b.maxX - 6; g += 22) Gap(p, new IntVec3(g, 0, front), true, 3);
            Gap(p, new IntVec3(cx, 0, front), true, 5);
            ThingDef locker = F("Locker"), bench = F("CouncilBench");
            for (int x0 = b.minX + 1; x0 + 5 < b.maxX; x0 += 6)
            {
                if (Mathf.Abs(x0 + 2 - cx) < 6) continue;
                for (int z = b.minZ + 1; z < front - 2; z++) p.Wall(new IntVec3(x0 + 5, 0, z));
                Put(p, bench, x0 + 2, b.minZ + 2); Put(p, locker, x0 + 1, b.minZ + 1); Put(p, locker, x0 + 3, b.minZ + 1);
            }
            ThingDef pool = F(PitBath.Pool);
            for (int z = front + 7; z < b.maxZ - 6; z += 10)
                for (int x = b.minX + 8; x < b.maxX - 6; x += 10)
                {
                    IntVec3 c = new IntVec3(x, 0, z);
                    if (c.InHorDistOf(p.mid, 12f)) continue;
                    p.Ring(p.V(c), 2.6f, 0, 0f, delegate(IntVec3 q) { if (!p.Solid(q)) p.Floor(q, p.hi); });
                    PutBig(p, pool, c);
                    Post(p, new IntVec3(x + 5, 0, z + 5));
                }
            for (int s = 0; s < 2; s++)
            {
                CellRect steam = s == 0 ? new CellRect(b.minX, b.maxZ - 12, 18, 13) : new CellRect(b.maxX - 17, b.maxZ - 12, 18, 13);
                foreach (IntVec3 c in steam) if (!p.Solid(c)) p.Floor(c, p.lo);
                for (int x = steam.minX; x <= steam.maxX; x++) p.Wall(new IntVec3(x, 0, steam.minZ));
                int wx = s == 0 ? steam.maxX : steam.minX;
                for (int z = steam.minZ; z <= steam.maxZ; z++) p.Wall(new IntVec3(wx, 0, z));
                Gap(p, new IntVec3(steam.CenterCell.x, 0, steam.minZ), true, 3);
                for (int x = steam.minX + 2; x < steam.maxX - 1; x += 2) Put(p, bench, x, steam.maxZ - 1);
            }
            p.Rim(4f);
        }

        // THE OBSERVATORY ("some telescopes are outside the observatory structures"). The great round hall under the dome,
        // walled, four ways in; inside, galleries of telescopes in rings, each on a little platform, all looking down at
        // the lights in the slate floor (PitStars; each telescope has an order now, PitTelescope). None outside.
        static void Observatory(PitPlan p)
        {
            p.NoiseFloor(0.05f);
            float big = p.Reach - 2f;
            p.Disc(p.MidV, big, delegate(IntVec3 c) { p.Floor(c, p.main); });
            p.Ring(p.MidV, big, 4, 3f, delegate(IntVec3 c) { p.Wall(c); });
            p.Ring(p.MidV, big - 1.5f, 0, 0f, delegate(IntVec3 c) { if (!p.Solid(c)) p.Floor(c, p.hi); });
            ThingDef scope = F(PitStars.ScopeDef);
            int placed = 0;
            for (float r = 12f; r < big - 5f; r += 9f)
            {
                int n = Mathf.Max(4, Mathf.RoundToInt(2f * Mathf.PI * r / 14f));
                float turn = Rand.Range(0f, 360f);
                for (int k = 0; k < n; k++)
                {
                    IntVec3 c = (p.MidV + Vector3Utility.FromAngleFlat(turn + k * 360f / n) * r).ToIntVec3();
                    if (!Free(p, c)) continue;
                    Pad(p, p.V(c), 1.2f, p.hi);
                    GenSpawn.Spawn(scope, c, p.map); placed++;
                }
            }
            p.Rim(3f);
        }

        // THE TELEPHONE EXCHANGE ("still no telephones on the wall"). The long room of switchboards: rows of boards with a
        // high stool before each, wall telephones all round the walls, a wall of directories at the west end, and the
        // supervisor's desk on its dais at the east end, where she could see every board.
        static void ExchangeRows(PitPlan p)          // the old one; ExchangeLayout is in PitPlaces22.cs
        {
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, Mathf.Min(p.W - 20, 150), Mathf.Min(p.H - 20, 100));
            Walls(p, b, p.main);
            Gap(p, new IntVec3(b.CenterCell.x, 0, b.minZ), true, 3); Gap(p, new IntVec3(b.CenterCell.x, 0, b.maxZ), true, 3);
            ThingDef board = F(PitExchange.BoardDef), stool = F("HighStool"), phone = F("WallPhone"), dirs = F("DirectoryShelf");
            for (int z = b.minZ + 1; z < b.maxZ; z++) Put(p, dirs, b.minX + 1, z);
            CellRect dais = new CellRect(b.maxX - 10, b.CenterCell.z - 5, 9, 11);
            foreach (IntVec3 c in dais) p.Floor(c, p.hi);
            Put(p, F("SupervisorDesk"), dais.CenterCell.x, dais.CenterCell.z);
            Put(p, stool, dais.CenterCell.x + 1, dais.CenterCell.z);
            for (int z = b.minZ + 5; z < b.maxZ - 3; z += 6)
                for (int x = b.minX + 5; x < dais.minX - 2; x++)
                {
                    if ((x - b.minX) % 16 < 2) continue;                       // the aisles
                    Put(p, board, x, z);
                    Put(p, stool, x, z - 1);
                }
            Along(p, phone, b, 3, 0.85f);
            p.Rim(4f);
        }

        // THE SMITHY ("anvils fallen all around, it should have smithery furniture inside the bounds of the structures").
        // Forges round a cobbled yard, each a walled shop open to the yard: the forge with its bellows on the back wall,
        // the anvil before the fire (PitSmithy's), the quenching trough by it, tongs and hammers on the side walls.
        static void SmithyShops(PitPlan p)          // the old one; SmithyLayout is in PitPlaces24.cs
        {
            p.NoiseFloor(0.05f);
            ThingDef anvil = F(PitSmithy.AnvilDef), forge = F("Forge"), bellows = F("Bellows"), trough = F("QuenchTrough"), rack = F("ToolRack");
            CellRect yard = Centred(p, Mathf.Min(p.W - 30, 120), Mathf.Min(p.H - 30, 100));
            foreach (IntVec3 c in yard) p.Floor(c, p.hi);
            const int SW = 15, SD = 12;
            for (int side = 0; side < 2; side++)
                for (int x0 = yard.minX + 2; x0 + SW < yard.maxX - 1; x0 += SW + 3)
                {
                    bool north = side == 1;
                    CellRect shop = north ? new CellRect(x0, yard.maxZ - SD - 1, SW, SD) : new CellRect(x0, yard.minZ + 2, SW, SD);
                    if (shop.ExpandedBy(3).Contains(p.mid)) continue;
                    Walls(p, shop, p.main);
                    int cxs = shop.CenterCell.x, back = north ? shop.maxZ - 1 : shop.minZ + 1, dz = north ? -1 : 1;
                    Gap(p, new IntVec3(cxs, 0, north ? shop.minZ : shop.maxZ), true, 5);
                    Put(p, forge, cxs, back); Put(p, bellows, cxs + 2, back); Put(p, rack, cxs - 3, back);
                    Put(p, anvil, cxs, back + dz * 3);
                    Put(p, trough, cxs + 3, back + dz * 4);
                    for (int k = 2; k < SD - 3; k += 3) { Put(p, rack, shop.minX + 1, back + dz * k); Put(p, rack, shop.maxX - 1, back + dz * k); }
                }
            p.Rim(4f);
        }

        // THE BAKERY ("two bread ovens thrown randomly. It lacks life or anything at all"). Bakeries along a floury lane
        // round the hole, each a shop at the front (the counter, the scales on it, shelves of loaves and tins behind) and
        // the bakehouse at the back through a door: the ovens along the back wall, fires still burning (PitBakery's),
        // kneading troughs before them, flour sacks against the walls.
        static void BakeryShops(PitPlan p)          // the old one; BakeryLayout is in PitPlaces25.cs
        {
            p.NoiseFloor(0.05f);
            ThingDef oven = F(PitBakery.OvenDef), ctr = F("Counter"), scales = F("BakeryScales"), shelf = F("BreadShelf"), trough = F("KneadingTrough"), sacks = F("FlourSacks");
            CellRect area = Centred(p, Mathf.Min(p.W - 30, 130), Mathf.Min(p.H - 30, 110));
            const int BW = 22, BD = 24;
            for (int side = 0; side < 2; side++)
                for (int x0 = area.minX; x0 + BW <= area.maxX; x0 += BW + 4)
                {
                    bool north = side == 1;                                     // the shops face the lane across the middle
                    CellRect r = north ? new CellRect(x0, area.maxZ - BD + 1, BW, BD) : new CellRect(x0, area.minZ, BW, BD);
                    if (r.ExpandedBy(2).Contains(p.mid)) continue;
                    Walls(p, r, p.main);
                    int cx = r.CenterCell.x, dz = north ? -1 : 1;
                    int front = north ? r.minZ : r.maxZ, back = north ? r.maxZ - 1 : r.minZ + 1;
                    Gap(p, new IntVec3(cx, 0, front), true, 3);
                    int split = front - dz * 9;                                 // the shop / the bakehouse
                    for (int x = r.minX; x <= r.maxX; x++) p.Wall(new IntVec3(x, 0, split));
                    Gap(p, new IntVec3(r.maxX - 3, 0, split), true, 1);
                    for (int x = r.minX + 1; x < r.maxX; x++) for (int z = Mathf.Min(front, split) + 1; z < Mathf.Max(front, split); z++) p.Floor(new IntVec3(x, 0, z), p.hi);
                    int counterZ = front - dz * 5;
                    for (int x = r.minX + 2; x <= r.maxX - 5; x++) Put(p, ctr, x, counterZ);
                    Put(p, scales, r.minX + 4, counterZ - dz);
                    for (int x = r.minX + 1; x <= r.maxX - 5; x++) Put(p, shelf, x, split + dz);
                    for (int x = r.minX + 2; x <= r.maxX - 2; x += 3) Put(p, oven, x, back);
                    for (int x = r.minX + 4; x <= r.maxX - 4; x += 5) Put(p, trough, x, back + dz * 5);
                    for (int k = 3; k < 12; k += 3) { Put(p, sacks, r.minX + 1, back + dz * k); if (Chance(0.5f)) Put(p, sacks, r.maxX - 1, back + dz * k); }
                }
            p.Rim(4f);
        }

        // THE DROWNED HALL ("also a copy of the cathedral"). "A hall of cut stone with no roof and no end, and statues
        // standing in it in rows": no walls round it, a floor of great cut flags, long colonnades running off into the
        // dark on every side, and between each pair of colonnades an avenue of statues in rows, all facing down.
        static void HallGrid(PitPlan p)          // the old one; HallLayout is in PitPlaces13.cs
        {
            foreach (IntVec3 c in p.map.AllCells)
                p.Floor(c, ((c.x / 5) + (c.z / 5)) % 2 == 0 ? p.main : (p.hi ?? p.main));
            ThingDef statue = F("Statue");
            const int Bay = 14;
            int ox = p.mid.x % Bay, oz = p.mid.z % Bay;
            foreach (IntVec3 c in p.map.AllCells)
            {
                if (c.InHorDistOf(p.mid, 10f)) continue;
                int lx = ((c.x - ox) % Bay + Bay) % Bay, lz = ((c.z - oz) % Bay + Bay) % Bay;
                if ((lx == 0 || lx == Bay / 2) && lz % 4 == 0) { if (!Chance(0.06f)) Post(p, c); continue; }   // the colonnades, a few fallen
                if ((lx == 3 || lx == Bay - 3 || lx == Bay / 2 + 3 || lx == Bay / 2 - 3) && lz % 3 == 1 && Chance(0.9f)) Put(p, statue, c.x, c.z);
            }
            p.Rim(4f);
        }

        // THE LIDO ("nothing but floor"). Open air inside a low wall with turnstiles at the gate: white terraces, the pools
        // of air laid in pale-blue tile (OS_PitLidoPool, PitLido) with their diving boards at the deep ends and a
        // lifeguard's high chair at each, sun loungers along the terraces, a row of striped changing huts, the café with
        // its tables under parasols, and the clock on its pole.
        static void LidoTerraces(PitPlan p)          // the old one; LidoLayout is in PitPlaces28.cs
        {
            TerrainDef air = DefDatabase<TerrainDef>.GetNamedSilentFail(PitLido.PoolFloor);
            CellRect b = Centred(p, Mathf.Min(p.W - 24, 150), Mathf.Min(p.H - 24, 120));
            p.NoiseFloor(0.05f);
            foreach (IntVec3 c in b) p.Floor(c, p.hi);
            foreach (IntVec3 c in b.EdgeCells) p.Wall(c);
            int cx = b.CenterCell.x;
            Gap(p, new IntVec3(cx, 0, b.minZ), true, 7);
            for (int x = cx - 3; x <= cx + 3; x += 2) Put(p, F("Turnstile"), x, b.minZ + 1);
            ThingDef board = F(PitLido.BoardDef), chair = F(PitLido.HighChairDef), hut = F(PitLido.HutDef), lounger = F("SunLounger");
            // two pools, west and east of the hole, the boards at their west (deep) ends
            for (int s = -1; s <= 1; s += 2)
            {
                int pw = Mathf.Min(40, b.Width / 2 - 20), ph = Mathf.Min(24, b.Height / 2 - 6);
                int px0 = s < 0 ? b.minX + 10 : b.maxX - 9 - pw, pz0 = b.CenterCell.z - ph / 2;
                CellRect pool = new CellRect(px0, pz0, pw, ph);
                foreach (IntVec3 c in pool.ExpandedBy(1)) if (!p.Middle(c)) p.Floor(c, p.main);              // the tiled edge
                foreach (IntVec3 c in pool) if (!p.Middle(c) && air != null) p.Floor(c, air);
                for (int z = pool.minZ + 3; z <= pool.maxZ - 3; z += 6) Put(p, board, pool.minX - 1, z);
                Put(p, chair, pool.CenterCell.x, pool.maxZ + 2); Put(p, chair, pool.CenterCell.x, pool.minZ - 2);
                for (int x = pool.minX + 2; x <= pool.maxX - 2; x += 3) { if (Chance(0.7f)) Put(p, lounger, x, pool.maxZ + 4); if (Chance(0.7f)) Put(p, lounger, x, pool.minZ - 4); }
            }
            // the changing huts along the back wall, the café in the north-east corner, the clock by the gate
            for (int x = b.minX + 3; x < b.maxX - 30; x += 3) Put(p, hut, x, b.maxZ - 2);
            CellRect cafe = new CellRect(b.maxX - 26, b.maxZ - 14, 25, 13);
            foreach (IntVec3 c in cafe) p.Floor(c, p.main);
            for (int x = cafe.minX + 2; x < cafe.maxX - 1; x++) Put(p, F("Counter"), x, cafe.maxZ - 1);
            for (int x = cafe.minX + 3; x < cafe.maxX - 2; x += 5) for (int z = cafe.minZ + 2; z < cafe.maxZ - 3; z += 4) Put(p, F("CafeTable"), x, z);
            Put(p, F("ClockPole"), cx + 6, b.minZ + 6);
            p.Rim(4f);
        }

        // THE TOYSHOP ("just as lame as the smithery and bakery"). One tall shop: the window along the front, the rocking
        // horse in it (PitToyshop's), the door, the counter by it; aisles of tall shelves of toys going back into the dark
        // (PitToyshop's toy shelves); at the back the dolls' house with its lights on and the train going round its table.
        static void ToyshopShelves(PitPlan p)          // the old one; ToyshopLayout is in PitPlaces21.cs
        {
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, Mathf.Min(p.W - 24, 120), Mathf.Min(p.H - 24, 110));
            Walls(p, b, p.main);
            int cx = b.CenterCell.x;
            Gap(p, new IntVec3(cx, 0, b.minZ), true, 3);
            ThingDef shelf = F(PitToyshop.ShelfDef), horse = F(PitToyshop.HorseDef);
            for (int x = b.minX + 1; x < b.maxX; x++) p.Floor(new IntVec3(x, 0, b.minZ + 1), p.hi);       // the window
            Put(p, horse, cx - 8, b.minZ + 1); Put(p, F("TrainTable"), cx + 8, b.minZ + 1);
            for (int x = b.maxX - 12; x < b.maxX - 2; x++) Put(p, F("Counter"), x, b.minZ + 6);
            for (int x = b.minX + 4; x < b.maxX - 3; x += 6)
                for (int z = b.minZ + 10; z < b.maxZ - 12; z++)
                {
                    if ((z - b.minZ) % 16 < 2) continue;                       // cross aisles
                    Put(p, shelf, x, z); Put(p, shelf, x + 1, z);
                }
            for (int z = b.minZ + 10; z < b.maxZ - 1; z += 2) { Put(p, shelf, b.minX + 1, z); Put(p, shelf, b.maxX - 1, z); }
            Put(p, F("DollsHouse"), cx, b.maxZ - 4);
            Put(p, F("TrainTable"), cx - 6, b.maxZ - 5); Put(p, F("TrainTable"), cx + 6, b.maxZ - 5);
            p.Rim(4f);
        }

        // THE COTTAGE HOSPITAL ("super empty besides lay out and there is also no reception"). Wards off corridors
        // (Complex), and round the hole the entrance hall: the reception counter, the matron's desk, benches to wait on.
        // Every ward: iron beds down both long walls with a chart at the foot (PitHospital's beds), a drip stand and a
        // screen between them, a trolley; one room in five the dispensary, shelves of brown bottles.
        static void HospitalGrid(PitPlan p)          // the old one; HospitalLayout is in PitPlaces7.cs
        {
            Complex(p, 21, 13, 5);
            CellRect hall = Centred(p, 36, 26);
            foreach (IntVec3 c in hall) { p.Clear(c); p.Floor(c, p.hi); }
            Walls(p, hall, null);
            int cx = hall.CenterCell.x;
            Gap(p, new IntVec3(cx, 0, hall.minZ), true, 5); Gap(p, new IntVec3(cx, 0, hall.maxZ), true, 3);
            Gap(p, new IntVec3(hall.minX, 0, hall.CenterCell.z), false, 3); Gap(p, new IntVec3(hall.maxX, 0, hall.CenterCell.z), false, 3);
            for (int x = cx - 7; x <= cx + 7; x++) if (Mathf.Abs(x - cx) > 1) Put(p, F("Counter"), x, hall.maxZ - 4);
            Put(p, F("MatronDesk"), hall.minX + 4, hall.maxZ - 2); Put(p, F("DispensaryShelf"), hall.maxX - 2, hall.maxZ - 1);
            for (int x = hall.minX + 3; x < hall.maxX - 2; x += 2) if (Mathf.Abs(x - cx) > 3) Put(p, F("CouncilBench"), x, hall.minZ + 3);
            Put(p, F("PottedPalm"), hall.minX + 1, hall.minZ + 1); Put(p, F("PottedPalm"), hall.maxX - 1, hall.minZ + 1);
            for (int i = p.rooms.Count - 1; i >= 0; i--) if (p.rooms[i].Overlaps(hall.ExpandedBy(1))) { p.rooms.RemoveAt(i); p.roomDoorNorth.RemoveAt(i); }
            ThingDef bed = F(PitHospital.BedDef), drip = F("DripStand"), screen = F("WardScreen"), trolley = F("Trolley"), disp = F("DispensaryShelf");
            for (int i = 0; i < p.rooms.Count; i++)
            {
                CellRect r = p.rooms[i];
                bool doorNorth = p.roomDoorNorth[i];
                int back = doorNorth ? r.minZ + 1 : r.maxZ - 1, front = doorNorth ? r.maxZ - 1 : r.minZ + 1, cxr = r.CenterCell.x;
                if (Chance(0.2f))
                {
                    for (int x = r.minX + 1; x <= r.maxX - 1; x++) Put(p, disp, x, back);
                    for (int x = r.minX + 3; x <= r.maxX - 3; x += 4) Put(p, F("SortingTable"), x, (back + front) / 2);
                    continue;
                }
                for (int x = r.minX + 2; x <= r.maxX - 2; x += 3)
                {
                    Put(p, bed, x, back);
                    if (Mathf.Abs(x - cxr) > 2) Put(p, bed, x, front);
                    Put(p, Chance(0.5f) ? drip : screen, x + 1, back);
                }
                Put(p, F("MatronDesk"), cxr, (back + front) / 2);
                if (Chance(0.6f)) Put(p, trolley, cxr + 3, (back + front) / 2);
            }
            p.Rim(4f);
        }

        // THE PRINTING WORKS ("super empty"). One works round the hole: the press hall, a long room of iron presses in two
        // lines (PitPrinter's presses) with ink slabs and rollers between; to the north the composing room, type cases in
        // rows and the imposing stone with the last edition half set on it; to the south the paper store, bales stacked
        // in rows, and the guillotine by its door. Spilt ink on the floor (Extras).
        static void PrintworksHall(PitPlan p)          // the old one; PrintworksLayout is in PitPlaces26.cs
        {
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, Mathf.Min(p.W - 24, 140), Mathf.Min(p.H - 24, 110));
            Walls(p, b, p.main);
            int cx = b.CenterCell.x, zN = b.maxZ - 26, zS = b.minZ + 22;
            for (int x = b.minX; x <= b.maxX; x++) { p.Wall(new IntVec3(x, 0, zN)); p.Wall(new IntVec3(x, 0, zS)); }
            Gap(p, new IntVec3(b.minX, 0, b.CenterCell.z), false, 3); Gap(p, new IntVec3(b.maxX, 0, b.CenterCell.z), false, 3);
            for (int g = b.minX + 14; g < b.maxX - 10; g += 30) { Gap(p, new IntVec3(g, 0, zN), true, 3); Gap(p, new IntVec3(g, 0, zS), true, 3); }
            ThingDef press = F(PitPrinter.PressDef), slab = F("InkSlab"), cases = F("TypeCase"), stone = F("ImposingStone"), bales = F("PaperBales");
            // the press hall
            foreach (int z in new[] { zS + 6, zN - 6 })
                for (int x = b.minX + 5; x < b.maxX - 4; x += 5)
                {
                    Put(p, press, x, z);
                    Put(p, slab, x + 2, z + (z < b.CenterCell.z ? 2 : -2));
                }
            // the composing room
            for (int z = zN + 3; z < b.maxZ - 2; z += 4)
                for (int x = b.minX + 3; x < b.maxX - 2; x++)
                    if ((x - b.minX) % 12 < 9 && Mathf.Abs(x - cx) > 6) Put(p, cases, x, z);
            for (int x = cx - 3; x <= cx + 3; x += 3) Put(p, stone, x, zN + 8);
            // the paper store
            for (int z = b.minZ + 3; z < zS - 3; z += 4)
                for (int x = b.minX + 3; x < b.maxX - 2; x++)
                    if ((x - b.minX) % 10 < 7 && Chance(0.9f)) Put(p, bales, x, z);
            for (int g = b.minX + 14; g < b.maxX - 10; g += 30) Put(p, F("Guillotine"), g + 3, zS - 2);
            p.Rim(4f);
        }

        // along the corridors outside the rooms, against their walls, clear of the doorways (lockers, hose reels)
        static void AlongCorridors(PitPlan p, ThingDef d, float chance)
        {
            if (d == null) return;
            for (int i = 0; i < p.rooms.Count; i++)
            {
                CellRect r = p.rooms[i];
                int z = p.roomDoorNorth[i] ? r.maxZ + 1 : r.minZ - 1, cx = r.CenterCell.x;
                for (int x = r.minX + 1; x <= r.maxX - 1; x++) if (Mathf.Abs(x - cx) > 2 && Chance(chance)) Put(p, d, x, z);
            }
        }

        static bool Free(PitPlan p, IntVec3 c)
        {
            return p.In(c) && !p.Middle(c) && c.GetEdifice(p.map) == null && c.Standable(p.map);
        }

        static void Room(PitPlan p, CellRect r, bool doorNorth)
        {
            // round 48: one room in six is flooded, one in six has had its ceiling come down in lumps
            bool flooded = p.pool != null && Chance(0.16f), fallen = !flooded && Chance(0.2f);
            foreach (IntVec3 c in r) p.Floor(c, flooded && r.ContractedBy(1).Contains(c) ? p.pool : p.main);
            if (fallen) for (int k = 0; k < 3; k++) p.Rock(new IntVec3(Rand.Range(r.minX + 1, r.maxX), 0, Rand.Range(r.minZ + 1, r.maxZ)));
            foreach (IntVec3 c in r.EdgeCells)
            {
                bool door = (doorNorth ? c.z == r.maxZ : c.z == r.minZ) && Mathf.Abs(c.x - r.CenterCell.x) <= 1;
                if (!door) p.Wall(c);
            }
            p.rooms.Add(r); p.roomDoorNorth.Add(doorNorth);
            p.Slot(new IntVec3(r.CenterCell.x, 0, doorNorth ? r.minZ + 2 : r.maxZ - 2));      // by the back wall
            if (r.Width >= 12) { p.Slot(new IntVec3(r.minX + 3, 0, r.CenterCell.z)); p.Slot(new IntVec3(r.maxX - 3, 0, r.CenterCell.z)); }
        }

        // rows the length of the layer: lanes, beds, counters, platforms; in a building or out in the open
        static void Rows(PitPlan p, int spacing, bool building, bool wallRows, bool alongX, bool built)
        {
            p.NoiseFloor(0.05f);
            CellRect area = p.Inset(building ? 10 : 8);
            if (building) p.Box(area, true, p.main, 4, 0.03f);
            int across = alongX ? area.Height : area.Width, length = alongX ? area.Width : area.Height;
            for (int k = spacing; k < across - 2; k += spacing)
            {
                int gapAt = Rand.Range(10, Mathf.Max(11, length - 10));
                for (int end = 0; end < 2; end++)      // round 71: a post at each end of the row
                    Post(p, alongX ? new IntVec3(area.minX + (end == 0 ? 2 : length - 3), 0, area.minZ + k) : new IntVec3(area.minX + k, 0, area.minZ + (end == 0 ? 2 : length - 3)));
                for (int t = 3; t < length - 3; t++)
                {
                    IntVec3 c = alongX ? new IntVec3(area.minX + t, 0, area.minZ + k) : new IntVec3(area.minX + k, 0, area.minZ + t);
                    bool gap = Mathf.Abs(t - gapAt) < 3 || Mathf.Abs(t - length / 2) < 3;
                    if (wallRows) { if (!gap) p.Solid(c, built); }
                    else p.Floor(c, p.hi);                           // a bed of the high floor
                    if (t % 12 == 6)
                    {
                        IntVec3 s = alongX ? new IntVec3(c.x, 0, c.z + spacing / 2) : new IntVec3(c.x + spacing / 2, 0, c.z);
                        p.Slot(s);
                    }
                }
            }
            p.Rim(3f);
        }

        // a maze of walls (stacks, shelves, galleries), with some walls missing so there is more than one way
        static void Maze(PitPlan p, int cell, bool built, float loops)
        {
            p.NoiseFloor(0.05f);
            CellRect area = p.Inset(8);
            int nx = area.Width / cell, nz = area.Height / cell;
            if (nx < 2 || nz < 2) return;
            bool[,] seen = new bool[nx, nz];
            bool[,] eastOpen = new bool[nx, nz], northOpen = new bool[nx, nz];
            var stack = new Stack<IntVec2>();
            stack.Push(new IntVec2(Rand.Range(0, nx), Rand.Range(0, nz)));
            seen[stack.Peek().x, stack.Peek().z] = true;
            var nb = new List<IntVec2>();
            while (stack.Count > 0)
            {
                IntVec2 c = stack.Peek();
                nb.Clear();
                if (c.x > 0 && !seen[c.x - 1, c.z]) nb.Add(new IntVec2(c.x - 1, c.z));
                if (c.x < nx - 1 && !seen[c.x + 1, c.z]) nb.Add(new IntVec2(c.x + 1, c.z));
                if (c.z > 0 && !seen[c.x, c.z - 1]) nb.Add(new IntVec2(c.x, c.z - 1));
                if (c.z < nz - 1 && !seen[c.x, c.z + 1]) nb.Add(new IntVec2(c.x, c.z + 1));
                if (nb.Count == 0) { stack.Pop(); continue; }
                IntVec2 n = nb[Rand.Range(0, nb.Count)];
                if (n.x > c.x) eastOpen[c.x, c.z] = true; else if (n.x < c.x) eastOpen[n.x, n.z] = true;
                else if (n.z > c.z) northOpen[c.x, c.z] = true; else northOpen[n.x, n.z] = true;
                seen[n.x, n.z] = true;
                stack.Push(n);
            }
            for (int i = 0; i < nx; i++)
                for (int j = 0; j < nz; j++)
                {
                    int x0 = area.minX + i * cell, z0 = area.minZ + j * cell;
                    for (int k = 0; k <= cell; k++)
                    {
                        if (i == nx - 1 || !eastOpen[i, j] && !Chance(loops)) p.Solid(new IntVec3(x0 + cell, 0, z0 + k), built);
                        if (j == nz - 1 || !northOpen[i, j] && !Chance(loops)) p.Solid(new IntVec3(x0 + k, 0, z0 + cell), built);
                        if (i == 0) p.Solid(new IntVec3(x0, 0, z0 + k), built);
                        if (j == 0) p.Solid(new IntVec3(x0 + k, 0, z0), built);
                    }
                    for (int a = 1; a < cell; a++) for (int b = 1; b < cell; b++) p.Floor(new IntVec3(x0 + a, 0, z0 + b), p.main);
                    if (Chance(0.6f)) p.Slot(new IntVec3(x0 + 1 + Rand.Range(0, Mathf.Max(1, cell - 2)), 0, z0 + 1));
                }
            // round 58: the dead ends (a cell with one way out) are little alcoves of the low floor, most with something
            // left in them
            for (int i = 0; i < nx; i++)
                for (int j = 0; j < nz; j++)
                {
                    int ways = (eastOpen[i, j] ? 1 : 0) + (i > 0 && eastOpen[i - 1, j] ? 1 : 0) + (northOpen[i, j] ? 1 : 0) + (j > 0 && northOpen[i, j - 1] ? 1 : 0);
                    if (ways != 1) continue;
                    int x0 = area.minX + i * cell, z0 = area.minZ + j * cell;
                    for (int a = 1; a < cell; a++) for (int b = 1; b < cell; b++) p.Floor(new IntVec3(x0 + a, 0, z0 + b), p.lo);
                    if (Chance(0.7f)) p.Slot(new IntVec3(x0 + cell / 2, 0, z0 + cell / 2));
                }
            // a way in on each side
            for (int s = 0; s < 4; s++)
            {
                IntVec3 e = s == 0 ? new IntVec3(area.minX, 0, p.mid.z) : s == 1 ? new IntVec3(area.minX + nx * cell, 0, p.mid.z) : s == 2 ? new IntVec3(p.mid.x, 0, area.minZ) : new IntVec3(p.mid.x, 0, area.minZ + nz * cell);
                p.Disc(p.V(e), 1.6f, delegate(IntVec3 c) { p.Clear(c); });
            }
            p.Rim(3f);
        }

        // a formal garden: a round walk about the middle, straight walks out to the edges, beds between them edged
        // with hedges of rock (or glass: the place's stone), a gap at each corner
        static void Garden(PitPlan p, bool built, int style)
        {
            p.NoiseFloor(0.05f);
            int walk = 3;
            p.Ring(p.MidV, 13f, 0, 0f, delegate(IntVec3 c) { p.Disc(p.V(c), 1.5f, delegate(IntVec3 d) { p.Floor(d, p.lo); }); });
            for (int s = 0; s < (style == 2 ? 8 : 4); s++)
                p.Line(p.MidV, p.MidV + Vector3Utility.FromAngleFlat(s * (style == 2 ? 45f : 90f)) * p.Reach * 1.5f, walk, delegate(IntVec3 c) { p.Floor(c, p.lo); });
            // round 49: a pair of columns flanks each walk where it leaves the round walk
            for (int s = 0; s < (style == 2 ? 8 : 4); s++)
            {
                float a = s * (style == 2 ? 45f : 90f);
                Vector3 at = p.MidV + Vector3Utility.FromAngleFlat(a) * 16.5f, side = Vector3Utility.FromAngleFlat(a + 90f) * (walk * 0.5f + 1.2f);
                Post(p, (at + side).ToIntVec3()); Post(p, (at - side).ToIntVec3());
            }
            int bed = style == 3 ? 16 : style == 4 ? 9 : 12;
            for (int z = 8; z + bed < p.H - 8; z += bed + walk)
                for (int x = 8; x + bed < p.W - 8; x += bed + walk)
                {
                    CellRect r = new CellRect(x, z, bed, bed);
                    if (r.CenterCell.InHorDistOf(p.mid, 16f)) continue;
                    bool onWalk = false;
                    foreach (IntVec3 c in r) if (c.GetTerrain(p.map) == p.lo) { onWalk = true; break; }
                    if (onWalk) continue;
                    foreach (IntVec3 c in r) p.Floor(c, p.hi);
                    foreach (IntVec3 c in r.EdgeCells)
                    {
                        bool corner = (c.x == r.minX || c.x == r.maxX) && (c.z == r.minZ || c.z == r.maxZ);
                        if (!corner && !Chance(0.1f)) p.Solid(c, built);
                    }
                    if (style == 4) { p.Slot(r.CenterCell); }                                  // one skep to a bed
                    else { p.Slot(r.CenterCell); if (bed >= 12 && Chance(0.5f)) p.Slot(r.CenterCell + new IntVec3(3, 0, 3)); }
                }
            p.Rim(4f);
        }

        // a building of pools or tanks in a grid, walks between them
        static void Tanks(PitPlan p, int tw, int th, int gap, bool pools)
        {
            p.NoiseFloor(0.05f);
            CellRect b = p.Inset(10);
            p.Box(b, true, p.main, 4, 0.03f);
            for (int z = b.minZ + gap; z + th < b.maxZ - 2; z += th + gap)
                for (int x = b.minX + gap; x + tw < b.maxX - 2; x += tw + gap)
                {
                    CellRect r = new CellRect(x, z, tw, th);
                    if (r.ExpandedBy(3).Contains(p.mid)) continue;
                    if (pools)
                    {
                        foreach (IntVec3 c in r) p.Floor(c, p.pool ?? p.lo);
                        foreach (IntVec3 c in r.ExpandedBy(1).EdgeCells) p.Floor(c, p.hi);
                        p.Slot(new IntVec3(r.CenterCell.x, 0, r.maxZ + 2));
                    }
                    else
                    {
                        // a tank: glass on three sides, open on the fourth
                        bool cracked = Chance(0.3f);      // round 49: some tanks have burst, their glass half gone
                        foreach (IntVec3 c in r.EdgeCells) if ((c.z != r.minZ || c.x == r.minX || c.x == r.maxX) && (!cracked || Chance(0.5f))) p.Wall(c);
                        foreach (IntVec3 c in r.ContractedBy(1)) p.Floor(c, p.lo);
                        p.Slot(new IntVec3(r.CenterCell.x, 0, r.minZ - 2));
                    }
                }
            p.Rim(4f);
        }

        // small boxes in a regular grid (cages, stalls, bays, display stands), each open on one side
        static void Lattice(PitPlan p, int pitch, int size, bool building, bool islands)
        {
            p.NoiseFloor(0.05f);
            CellRect area = p.Inset(building ? 10 : 8);
            if (building) p.Box(area, true, p.main, 4, 0.03f);
            for (int z = area.minZ + 4; z + size < area.maxZ - 3; z += pitch)
                for (int x = area.minX + 4; x + size < area.maxX - 3; x += pitch)
                {
                    CellRect r = new CellRect(x, z, size, size);
                    if (r.ExpandedBy(4).Contains(p.mid)) continue;
                    if (islands)
                    {
                        foreach (IntVec3 c in r) p.Floor(c, p.hi);               // a display island, no walls
                        if (size >= 5) { Post(p, new IntVec3(r.minX, 0, r.minZ)); Post(p, new IntVec3(r.maxX, 0, r.maxZ)); }      // round 77: stanchions at two corners
                        p.Slot(r.CenterCell);
                        continue;
                    }
                    int open = Rand.Range(0, 4);
                    foreach (IntVec3 c in r.EdgeCells)
                    {
                        bool side = open == 0 ? c.z == r.minZ : open == 1 ? c.z == r.maxZ : open == 2 ? c.x == r.minX : c.x == r.maxX;
                        bool corner = (c.x == r.minX || c.x == r.maxX) && (c.z == r.minZ || c.z == r.maxZ);
                        if (!side || corner) p.Wall(c);
                    }
                    foreach (IntVec3 c in r.ContractedBy(1)) p.Floor(c, p.lo);
                    IntVec3 front = open == 0 ? new IntVec3(r.CenterCell.x, 0, r.minZ - 1) : open == 1 ? new IntVec3(r.CenterCell.x, 0, r.maxZ + 1) : open == 2 ? new IntVec3(r.minX - 1, 0, r.CenterCell.z) : new IntVec3(r.maxX + 1, 0, r.CenterCell.z);
                    p.Slot(size >= 5 ? r.CenterCell : front);
                }
            p.Rim(3f);
        }

        // round rooms (domes, kilns) joined to the middle by paths; one dome given as a fraction is the whole layer
        static void Domes(PitPlan p, int count, float rMin, float rMax)
        {
            p.NoiseFloor(0.05f);
            if (count == 1 && rMax < 1f)
            {
                float big = p.Reach * 2f * rMax;
                p.Disc(p.MidV, big, delegate(IntVec3 c) { p.Floor(c, p.main); });
                p.Ring(p.MidV, big, 4, 3f, delegate(IntVec3 c) { p.Wall(c); });
                for (float r = 14f; r < big - 4f; r += 6f)
                {
                    p.Ring(p.MidV, r, 6, 3f, delegate(IntVec3 c) { if (Chance(0.5f)) p.Wall(c); });       // rows of seats
                    p.Slot((p.MidV + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (r + 3f)).ToIntVec3());
                }
                p.Rim(3f);
                return;
            }
            var placed = new List<Vector3>();
            for (int t = 0; t < 300 && placed.Count < count; t++)
            {
                float r = Rand.Range(rMin, rMax);
                Vector3 c = new Vector3(Rand.Range(r + 8f, p.W - r - 8f), 0f, Rand.Range(r + 8f, p.H - r - 8f));
                if ((c - p.MidV).magnitude < r + 12f) continue;
                bool clash = false;
                foreach (Vector3 o in placed) if ((o - c).magnitude < r + rMax + 5f) clash = true;
                if (clash) continue;
                placed.Add(c);
                p.Line(c, p.MidV, 3f, delegate(IntVec3 cell) { p.Floor(cell, p.hi); });
                p.Disc(c, r, delegate(IntVec3 cell) { p.Floor(cell, p.main); });
                p.Ring(c, r, 2, 2.5f, delegate(IntVec3 cell) { p.Wall(cell); });
                // round 55: a big dome keeps a ring of columns inside its wall; one in four has fallen in on one side
                if (r >= 7f) for (int k = 0; k < 6; k++) Post(p, (c + Vector3Utility.FromAngleFlat(k * 60f + 30f) * (r * 0.6f)).ToIntVec3());
                if (Chance(0.25f))
                {
                    Vector3 fall = c + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (r * 0.55f);
                    p.Disc(fall, r * 0.35f, delegate(IntVec3 cell) { if (Chance(0.4f)) p.Rock(cell); });
                }
                p.Slot(c.ToIntVec3());
            }
            p.Rim(3f);
        }

        // a rink: one great oval wall with a few ways in, rows of seats outside it
        static void Oval(PitPlan p)
        {
            p.NoiseFloor(0.05f);
            float a = p.Reach * 0.85f, b = p.Reach * 0.55f;
            foreach (IntVec3 c in p.map.AllCells)
            {
                Vector3 d = p.V(c) - p.MidV;
                float e = (d.x * d.x) / (a * a) + (d.z * d.z) / (b * b);
                if (e < 1f) p.Floor(c, p.main);
                float ang = d.AngleFlat();
                bool way = Mathf.Abs(Mathf.DeltaAngle(ang, 0f)) < 4f || Mathf.Abs(Mathf.DeltaAngle(ang, 180f)) < 4f || Mathf.Abs(Mathf.DeltaAngle(ang, 90f)) < 4f || Mathf.Abs(Mathf.DeltaAngle(ang, 270f)) < 4f;
                if (Mathf.Abs(e - 1f) < 0.02f && !way) p.Wall(c);
                foreach (float row in new[] { 1.25f, 1.45f, 1.65f })
                    if (Mathf.Abs(e - row) < 0.015f && !way && Chance(0.8f)) p.Wall(c);
                if (Mathf.Abs(e - 0.9f) < 0.01f && Chance(0.08f)) p.Slot(c);
                if (e < 0.9f && (Mathf.Abs(d.x) < 0.6f || Mathf.Abs(d.magnitude - b * 0.35f) < 0.6f)) p.Floor(c, p.hi);      // round 71: the centre line and circle
            }
            p.Rim(3f);
        }

        // wrecks: hulls lying in rows, broken open; upside down (keels up) on the upside-down sea
        static void Hulls(PitPlan p, int count, bool keelsUp)
        {
            p.NoiseFloor(0.05f);
            ThingDef wood = DefDatabase<ThingDef>.GetNamedSilentFail("WoodLog");
            ThingDef keep = p.stuff;
            if (wood != null) p.stuff = wood;
            float rowAng = Rand.Range(0f, 180f);
            for (int t = 0, made = 0; t < count * 6 && made < count; t++)
            {
                Vector3 c = new Vector3(Rand.Range(15f, p.W - 15f), 0f, Rand.Range(15f, p.H - 15f));
                if ((c - p.MidV).magnitude < 25f) continue;
                float len = Rand.Range(16f, 30f), beam = len * Rand.Range(0.28f, 0.36f);
                Vector3 dir = Vector3Utility.FromAngleFlat(rowAng + Rand.Range(-15f, 15f)), side = Vector3Utility.FromAngleFlat(rowAng + 90f);
                bool clash = false;
                p.Disc(c, len / 2f, delegate(IntVec3 cell) { if (cell.GetEdifice(p.map) != null) clash = true; });
                if (clash) continue;
                made++;
                // the hull's outline: pointed at the bow, square at the stern
                for (float u = -len / 2f; u <= len / 2f; u += 0.5f)
                {
                    float f = (u + len / 2f) / len;
                    float half = beam / 2f * (f > 0.65f ? Mathf.Sqrt(Mathf.Max(0f, (1f - f) / 0.35f)) : 1f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        IntVec3 cell = (c + dir * u + side * s * half).ToIntVec3();
                        if (!Chance(0.18f)) p.Wall(cell);
                    }
                    for (float w = -half + 1f; w < half; w += 0.7f) p.Floor((c + dir * u + side * w).ToIntVec3(), keelsUp ? p.lo : p.hi);
                    if (keelsUp) p.Wall((c + dir * u).ToIntVec3());                      // the keel along the middle
                }
                foreach (int s in new[] { -1, 1 }) p.Line(c - dir * len / 2f + side * s * beam / 2f, c - dir * len / 2f, 1f, delegate(IntVec3 cell) { p.Wall(cell); });
                p.Slot((c + side * (beam / 2f + 2.5f)).ToIntVec3());
                if (!keelsUp) p.Slot(c.ToIntVec3());
                // round 50: the mast, fallen across the seabed off one side, in broken lengths
                Vector3 mastDir = Vector3Utility.FromAngleFlat(rowAng + 90f + Rand.Range(-35f, 35f)) * (Chance(0.5f) ? 1f : -1f);
                for (float m = beam / 2f + 1f; m < beam / 2f + len * 0.6f; m += 1f) if (Chance(0.7f)) p.Wall((c + dir * (len * 0.1f) + mastDir * m).ToIntVec3());
            }
            p.stuff = keep;
            p.Rim(4f);
        }

        // a canal across the layer, banks of stone, towpaths, locks across it and a footbridge or two
        static void Canal(PitPlan p, int width, int locks)
        {
            p.NoiseFloor(0.05f);
            bool alongX = Chance(0.5f);
            int at = (alongX ? p.mid.z : p.mid.x) + (Chance(0.5f) ? 1 : -1) * Rand.Range(16, 28);
            int length = alongX ? p.W : p.H;
            for (int t = 0; t < length; t++)
                for (int k = -width / 2 - 3; k <= width / 2 + 3; k++)
                {
                    IntVec3 c = alongX ? new IntVec3(t, 0, at + k) : new IntVec3(at + k, 0, t);
                    int ak = Mathf.Abs(k);
                    if (ak <= width / 2) p.Floor(c, p.pool ?? p.lo);
                    else if (ak == width / 2 + 1) { if (t % 17 != 0) p.Rock(c); }                     // the bank, with steps down
                    else { p.Floor(c, p.hi); if (ak == width / 2 + 3 && t % 12 == 6) Post(p, c); }        // the towpath, with mooring posts (round 50)
                }
            int pitch = length / (locks + 1);
            for (int l = 1; l <= locks; l++)
            {
                int t0 = l * pitch;
                for (int k = -width / 2; k <= width / 2; k++)
                {
                    if (Mathf.Abs(k) <= 1) continue;                                                    // the gate's gap
                    p.Wall(alongX ? new IntVec3(t0, 0, at + k) : new IntVec3(at + k, 0, t0));
                    p.Wall(alongX ? new IntVec3(t0 + 9, 0, at + k) : new IntVec3(at + k, 0, t0 + 9));
                }
                p.Slot(alongX ? new IntVec3(t0 + 4, 0, at + width / 2 + 3) : new IntVec3(at + width / 2 + 3, 0, t0 + 4));
            }
            // a millrace off it towards the middle, for the mill
            p.Line(alongX ? new Vector3(p.mid.x + 18, 0, at) : new Vector3(at, 0, p.mid.z + 18), p.MidV + new Vector3(14f, 0f, 14f), 3f, delegate(IntVec3 c) { p.Floor(c, p.pool ?? p.lo); });
            p.Rim(4f);
        }

        // buildings round courtyards: a ring of rooms about an open yard (a workshop, a shop and its back yard)
        static void Courtyards(PitPlan p, int count, int yard)
        {
            p.NoiseFloor(0.05f);
            var placed = new List<CellRect>();
            int depth = 6;
            for (int t = 0; t < 200 && placed.Count < count; t++)
            {
                int size = yard + depth * 2 + 2;
                int x = Rand.Range(8, p.W - size - 8), z = Rand.Range(8, p.H - size - 8);
                CellRect outer = new CellRect(x, z, size, size);
                if (outer.ExpandedBy(6).Contains(p.mid)) continue;
                bool clash = false;
                foreach (CellRect o in placed) if (o.ExpandedBy(5).Overlaps(outer)) clash = true;
                if (clash) continue;
                placed.Add(outer);
                p.Box(outer, true, p.main, 2, 0.05f);
                CellRect inner = outer.ContractedBy(depth);
                foreach (IntVec3 c in inner) p.Floor(c, p.hi);
                foreach (IntVec3 c in inner.EdgeCells)
                {
                    bool door = (c.x == inner.CenterCell.x || c.z == inner.CenterCell.z);
                    if (!door) p.Wall(c);
                }
                // partitions between the rooms round the yard
                for (int k = 0; k < 4; k++)
                {
                    IntVec3 a = k == 0 ? new IntVec3(inner.minX, 0, outer.minZ) : k == 1 ? new IntVec3(inner.maxX, 0, outer.minZ) : k == 2 ? new IntVec3(outer.minX, 0, inner.minZ) : new IntVec3(outer.minX, 0, inner.maxZ);
                    for (int s = 0; s < depth; s++) p.Wall(k < 2 ? a + new IntVec3(0, 0, s) : a + new IntVec3(s, 0, 0));
                }
                p.Slot(inner.CenterCell);
                if (inner.Width >= 11 && inner.Height >= 11) Fountain(p, inner.CenterCell);      // round 65: a well in the yard
                p.Slot(new IntVec3(inner.CenterCell.x, 0, outer.minZ + depth / 2));
                p.Slot(new IntVec3(inner.CenterCell.x, 0, outer.maxZ - depth / 2));
            }
            // lanes between them
            foreach (CellRect o in placed) p.Line(p.V(o.CenterCell), p.MidV, 3f, delegate(IntVec3 c) { if (c.GetEdifice(p.map) == null) p.Floor(c, p.lo); });
            p.Rim(4f);
        }

        // ---------------------------------------------------------------- after: everything joined to the middle
        // Every open part of the layer is joined to the middle: from any shut-in pocket a way is cut straight towards
        // the middle until it meets ground already joined.
        public static void Connect(PitPlan p)
        {
            Map map = p.map;
            int w = p.W, h = p.H;
            bool[] reached = new bool[w * h];
            var q = new Queue<IntVec3>();
            Action<IntVec3> seed = delegate(IntVec3 s)
            {
                q.Enqueue(s); reached[s.z * w + s.x] = true;
                while (q.Count > 0)
                {
                    IntVec3 c = q.Dequeue();
                    for (int i = 0; i < 4; i++)
                    {
                        IntVec3 n = c + GenAdj.CardinalDirections[i];
                        if (!n.InBounds(map) || reached[n.z * w + n.x] || Blocked(map, n)) continue;
                        reached[n.z * w + n.x] = true;
                        q.Enqueue(n);
                    }
                }
            };
            seed(p.mid);
            int from = 0;      // cells before it are joined, walled or outside: a cut only ever joins more, so the scan never goes back
            for (int round = 0; round < 1500; round++)
            {
                IntVec3 lost = IntVec3.Invalid;
                for (int i = from; i < w * h && !lost.IsValid; i++)
                {
                    if (reached[i]) continue;
                    IntVec3 c = new IntVec3(i % w, 0, i / w);
                    if (!Blocked(map, c) && p.In(c)) { lost = c; from = i; }
                }
                if (!lost.IsValid) return;
                // (round 115) a crumb of a few cells (16 at most) with nothing in it, shut in by the rock or by walls: nobody could want to
                // get to it, and a cut for it only breaks what closes it in. It becomes part of what surrounds it, rock or wall
                // as most of its edge is; a crumb shut in only by furniture is still cut to as before.
                {
                    var crumb = new List<IntVec3>();
                    var cq = new Queue<IntVec3>();
                    var inCrumb = new HashSet<IntVec3>();
                    cq.Enqueue(lost); inCrumb.Add(lost);
                    bool small = true;
                    while (cq.Count > 0 && small)
                    {
                        IntVec3 c = cq.Dequeue();
                        crumb.Add(c);
                        if (crumb.Count > 16 || c.GetEdifice(map) != null || p.Middle(c) || !p.In(c)) { small = false; break; }
                        for (int i = 0; i < 4; i++)
                        {
                            IntVec3 n = c + GenAdj.CardinalDirections[i];
                            if (!n.InBounds(map) || inCrumb.Contains(n) || Blocked(map, n)) continue;
                            if (reached[n.z * w + n.x]) { small = false; break; }
                            inCrumb.Add(n); cq.Enqueue(n);
                        }
                    }
                    int rocks = 0, walls = 0;
                    if (small && cq.Count == 0)
                        foreach (IntVec3 c in crumb)
                            for (int i = 0; i < 4; i++)
                            {
                                IntVec3 n = c + GenAdj.CardinalDirections[i];
                                Building e = n.InBounds(map) ? n.GetEdifice(map) : null;
                                if (e == null) continue;
                                if (p.rock != null && e.def == p.rock) rocks++;
                                else if (e.def == ThingDefOf.Wall) walls++;
                            }
                    if (small && cq.Count == 0 && rocks + walls > 0)
                    {
                        foreach (IntVec3 c in crumb) { if (walls > rocks) p.Wall(c); else p.Rock(c); reached[c.z * w + c.x] = true; }
                        continue;
                    }
                }
                // cut towards the middle until it meets the joined ground
                Vector3 a = p.V(lost), b = p.MidV;
                float len = (b - a).magnitude;
                IntVec3 last = lost;
                for (float t = 0f; t <= len; t += 0.5f)
                {
                    IntVec3 c = Vector3.Lerp(a, b, t / len).ToIntVec3();
                    if (!c.InBounds(map)) continue;
                    if (reached[c.z * w + c.x] && !Blocked(map, c)) break;
                    if (Blocked(map, c)) p.Clear(c);
                    IntVec3 c2 = c + (Mathf.Abs(b.x - a.x) > Mathf.Abs(b.z - a.z) ? IntVec3.North : IntVec3.East);
                    if (c2.InBounds(map) && Blocked(map, c2)) p.Clear(c2);
                    last = c;
                }
                seed(lost);
            }
        }

        static bool Blocked(Map map, IntVec3 c)
        {
            Building b = c.GetEdifice(map);
            if (b != null && b.def.passability == Traversability.Impassable) return true;
            TerrainDef t = c.GetTerrain(map);
            return t != null && t.passability == Traversability.Impassable;
        }
    }
}
