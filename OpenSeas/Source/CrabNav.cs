// Where the Beachcomber can put his body, and how he gets from one place to another.
//
// He walks on the seabed and on the shore. He is far too big for the game's own pathfinding (and he is not really a
// pawn at all), so he has a map of his own, made fresh each time he needs a route (a few times a visit):
//   - a cell is "blocked" if a wall, a rock, a building or anything else impassable stands on it;
//   - his middle may be on a cell only if nothing blocked is within three cells of it (his legs step over the rest),
//     and, on land, only within ten cells of the sea: he never goes far from the water;
//   - "deep" cells are sea water six or more cells from land. That is where he comes from and where he goes: he
//     rises out of deep water as a shadow and sinks back into it.
// Routes are breadth-first over those cells. Everything is confined to the sea level of the map (Bands.SeaRect).
//
// Under the sea (Deep.Is) there is no water and no shore, only floor: every open cell counts as beach, nothing is
// "deep", and what he comes from and goes back to is the rim of the level (RimCell). Blocked there is rock, walls,
// anything impassable and anything the colony has built; the loose things that lie about on a sea floor he steps over.
using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class CrabNav
    {
        public const int Clearance = 3;
        public const int MaxInland = 10;
        public const int DeepAt = 6;
        public const int RimDepth = 9;       // under the sea: this near the edge of the level is its rim

        public bool under;         // this map is a level under the sea
        public byte[] room;        // cells to the nearest blocked cell (255 = far)

        public readonly Map map;
        public CellRect rect;
        public int w, h;
        public bool[] ok;          // his middle may be here
        public bool[] water;       // sea water
        public byte[] inland;      // land: cells to the nearest water (255 = far); water: 0
        public byte[] offshore;    // water: cells to the nearest land (255 = far); land: 0
        public int[] dist;         // filled by Flood: steps to its origin (-1 = not reached)
        public int builtTick = -99999;
        readonly Queue<int> queue = new Queue<int>();

        public CrabNav(Map map) { this.map = map; }

        public int Index(IntVec3 c) { return (c.z - rect.minZ) * w + (c.x - rect.minX); }
        public IntVec3 Cell(int i) { return new IntVec3(rect.minX + i % w, 0, rect.minZ + i / w); }
        public bool In(IntVec3 c) { return c.x >= rect.minX && c.x <= rect.maxX && c.z >= rect.minZ && c.z <= rect.maxZ; }
        public bool Ok(IntVec3 c) { return In(c) && ok[Index(c)]; }
        public bool Ok(Vector3 v) { return Ok(new IntVec3(Mathf.FloorToInt(v.x), 0, Mathf.FloorToInt(v.z))); }
        public bool IsWater(IntVec3 c) { return In(c) && water[Index(c)]; }
        public int Inland(IntVec3 c) { return In(c) ? inland[Index(c)] : 255; }
        public int Offshore(IntVec3 c) { return In(c) ? offshore[Index(c)] : 0; }
        public bool Deep(IntVec3 c) { return In(c) && water[Index(c)] && offshore[Index(c)] >= DeepAt; }

        // ------------------------------------------------------------------ building it
        public void Build()
        {
            rect = Bands.SeaRect(map);
            rect.ClipInsideMap(map);
            under = OpenSeas.Deep.Is(map);
            w = rect.Width; h = rect.Height;
            int n = w * h;
            if (ok == null || ok.Length != n) { ok = new bool[n]; water = new bool[n]; inland = new byte[n]; offshore = new byte[n]; dist = new int[n]; }
            var blocked = new bool[n];
            var near = new byte[n];
            for (int i = 0; i < n; i++)
            {
                IntVec3 c = Cell(i);
                if (under) { water[i] = false; blocked[i] = DeepBlocked(c); continue; }
                bool wet = Sea.IsSeaWater(c, map) || Powers.IsWater(c, map);
                water[i] = wet;
                bool b = false;
                if (!wet)
                {
                    TerrainDef t = map.terrainGrid.TerrainAt(c);
                    if (t == null || t.passability == Traversability.Impassable) b = true;
                }
                if (!b)
                {
                    Building e = c.GetEdifice(map);
                    if (e != null) b = true;
                    else if (c.Impassable(map)) b = true;
                }
                blocked[i] = b;
            }
            Spread(n, delegate(int i) { return water[i]; }, inland);
            Spread(n, delegate(int i) { return !water[i]; }, offshore);
            Spread(n, delegate(int i) { return blocked[i]; }, near);
            for (int i = 0; i < n; i++)
            {
                int x = i % w, z = i / w;
                bool edge = x < 2 || z < 2 || x >= w - 2 || z >= h - 2;
                if (under) inland[i] = 3;                    // all of the floor is his beach
                ok[i] = !blocked[i] && near[i] > Clearance && (water[i] || inland[i] <= MaxInland) && !edge;
            }
            room = near;
            builtTick = Find.TickManager.TicksGame;
        }

        // Under the sea: rock, a wall, anything that fills its cell, and whatever the colony has built (he keeps out
        // of your rooms). The corals, wrecks and rubble of the sea floor that can be walked over do not stop him.
        bool DeepBlocked(IntVec3 c)
        {
            if (OpenSeas.Deep.Solid(c, map)) return true;
            Building e = c.GetEdifice(map);
            if (e != null && (e.Faction != null || e.def.passability == Traversability.Impassable)) return true;
            return c.Impassable(map);
        }

        // ------------------------------------------------------------------ under the sea
        // How far a cell is from the edge of the level (0 = on it).
        public int ToEdge(IntVec3 c) { return Mathf.Min(Mathf.Min(c.x - rect.minX, rect.maxX - c.x), Mathf.Min(c.z - rect.minZ, rect.maxZ - c.z)); }

        bool Rim(int i)
        {
            int x = i % w, z = i / w;
            return x < RimDepth || z < RimDepth || x >= w - RimDepth || z >= h - RimDepth;
        }

        // The way out of the level from a cell at its rim (a unit step). Zero where the nearest edge of his ground is
        // not the edge of the map itself: then there is nothing beyond it to walk out into.
        public Vector3 Outward(IntVec3 c)
        {
            int l = c.x - rect.minX, r = rect.maxX - c.x, d = c.z - rect.minZ, u = rect.maxZ - c.z;
            int m = Mathf.Min(Mathf.Min(l, r), Mathf.Min(d, u));
            if (m == l) return rect.minX <= 0 ? new Vector3(-1f, 0f, 0f) : Vector3.zero;
            if (m == r) return rect.maxX >= map.Size.x - 1 ? new Vector3(1f, 0f, 0f) : Vector3.zero;
            if (m == d) return rect.minZ <= 0 ? new Vector3(0f, 0f, -1f) : Vector3.zero;
            return rect.maxZ >= map.Size.z - 1 ? new Vector3(0f, 0f, 1f) : Vector3.zero;
        }

        // From a cell at the rim: is the floor open (five cells wide) all the way out to the edge of the map? There
        // he walks in and out without brushing through the rock that often lines the edge of a level.
        bool OpenToEdge(int i)
        {
            IntVec3 c = Cell(i);
            Vector3 o = Outward(c);
            if (o.sqrMagnitude < 0.5f) return false;
            int dx = Mathf.RoundToInt(o.x), dz = Mathf.RoundToInt(o.z);
            for (int k = 0; k <= RimDepth; k++)
            {
                c = new IntVec3(c.x + dx, 0, c.z + dz);
                if (!In(c)) return true;
                if (room[Index(c)] < 3) return false;
            }
            return true;
        }

        // After Flood: a cell at the rim of the level that he can reach, one with open floor out to the edge if
        // there is any. Any within forty steps is as good as any other (so that he does not always use the same one);
        // further ones are worse the further they are - or, for a crossing (far), better. IntVec3.Invalid if he
        // cannot reach the rim at all.
        public IntVec3 RimCell(bool far)
        {
            IntVec3 best = IntVec3.Invalid;
            float bs = float.MinValue;
            for (int i = 0; i < dist.Length; i++)
            {
                if (dist[i] < 0 || !Rim(i)) continue;
                float s = far ? Mathf.Min(dist[i], 220) + Rand.Value * 25f : Rand.Value * 40f - Mathf.Max(0, dist[i] - 40) * 0.6f;
                if (OpenToEdge(i)) s += 60f;                 // worth a longer walk, not any walk
                if (s > bs) { bs = s; best = Cell(i); }
            }
            return best;
        }

        // Any cell at the rim that he can stand on (one with open floor out to the edge, if there is any).
        public IntVec3 AnyRim()
        {
            IntVec3 pick = IntVec3.Invalid, open = IntVec3.Invalid;
            int n = 0, no = 0;
            for (int i = 0; i < ok.Length; i++)
            {
                if (!ok[i] || !Rim(i)) continue;
                n++;
                if (Rand.Range(0, n) == 0) pick = Cell(i);
                if (!OpenToEdge(i)) continue;
                no++;
                if (Rand.Range(0, no) == 0) open = Cell(i);
            }
            return open.IsValid ? open : pick;
        }

        // Open floor to stand on, as near to `like` as it can be found (about wantDist cells from it), with a little
        // chance in it: somewhere that has been seen, and with room for his whole shell if there is such a place.
        public IntVec3 FloorNear(IntVec3 like, float wantDist)
        {
            IntVec3 best = IntVec3.Invalid;
            float bs = float.MaxValue;
            for (int i = 0; i < ok.Length; i++)
            {
                if (!ok[i]) continue;
                IntVec3 c = Cell(i);
                float d = like.IsValid ? Mathf.Abs((c - like).LengthHorizontal - wantDist) : 0f;
                float s = d + Rand.Value * 10f + (room[i] < 6 ? 14f : 0f);
                if (s >= bs || c.Fogged(map)) continue;
                bs = s; best = c;
            }
            return best;
        }

        // Cells to the nearest cell for which `source` holds (8-way steps), capped at 255.
        void Spread(int n, Func<int, bool> source, byte[] into)
        {
            queue.Clear();
            for (int i = 0; i < n; i++)
            {
                if (source(i)) { into[i] = 0; queue.Enqueue(i); }
                else into[i] = 255;
            }
            while (queue.Count > 0)
            {
                int i = queue.Dequeue();
                int d = into[i];
                if (d >= 254) continue;
                int x = i % w, z = i / w;
                for (int dz = -1; dz <= 1; dz++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dz == 0) continue;
                        int nx = x + dx, nz = z + dz;
                        if (nx < 0 || nz < 0 || nx >= w || nz >= h) continue;
                        int j = nz * w + nx;
                        if (into[j] > d + 1) { into[j] = (byte)(d + 1); queue.Enqueue(j); }
                    }
            }
        }

        // ------------------------------------------------------------------ routes
        // Steps from `from` to every cell he can reach (dist).
        public void Flood(IntVec3 from)
        {
            for (int i = 0; i < dist.Length; i++) dist[i] = -1;
            if (!Ok(from)) return;
            queue.Clear();
            int s = Index(from);
            dist[s] = 0; queue.Enqueue(s);
            while (queue.Count > 0)
            {
                int i = queue.Dequeue();
                int x = i % w, z = i / w, d = dist[i];
                for (int dz = -1; dz <= 1; dz++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dz == 0) continue;
                        int nx = x + dx, nz = z + dz;
                        if (nx < 0 || nz < 0 || nx >= w || nz >= h) continue;
                        int j = nz * w + nx;
                        if (!ok[j] || dist[j] >= 0) continue;
                        dist[j] = d + 1; queue.Enqueue(j);
                    }
            }
        }

        public int Dist(IntVec3 c) { return In(c) ? dist[Index(c)] : -1; }

        // After Flood(a): the way from a to b, as cells (a first). Null if b cannot be reached.
        public List<Vector3> PathTo(IntVec3 b)
        {
            if (!In(b) || dist[Index(b)] < 0) return null;
            var back = new List<Vector3>();
            int i = Index(b);
            int guard = w * h;
            while (guard-- > 0)
            {
                IntVec3 c = Cell(i);
                back.Add(new Vector3(c.x + 0.5f, 0f, c.z + 0.5f));
                int d = dist[i];
                if (d == 0) break;
                int x = i % w, z = i / w, best = -1;
                // straight steps first: the route comes out less jagged
                for (int pass = 0; pass < 2 && best < 0; pass++)
                    for (int dz = -1; dz <= 1 && best < 0; dz++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            if (dx == 0 && dz == 0) continue;
                            if ((pass == 0) != (dx == 0 || dz == 0)) continue;
                            int nx = x + dx, nz = z + dz;
                            if (nx < 0 || nz < 0 || nx >= w || nz >= h) continue;
                            int j = nz * w + nx;
                            if (dist[j] == d - 1) { best = j; break; }
                        }
                if (best < 0) break;
                i = best;
            }
            back.Reverse();
            return back;
        }

        // The nearest cell he can stand on to c, within r cells (IntVec3.Invalid if none).
        public IntVec3 NearestOk(IntVec3 c, int r)
        {
            // under the sea he walks in from beyond the edge of the level, and out over it: from out there, the
            // nearest cell is looked for from the edge
            if (under && !In(c)) c = new IntVec3(Mathf.Clamp(c.x, rect.minX + 2, rect.maxX - 2), 0, Mathf.Clamp(c.z, rect.minZ + 2, rect.maxZ - 2));
            if (Ok(c)) return c;
            IntVec3 best = IntVec3.Invalid;
            int bd = int.MaxValue;
            for (int dz = -r; dz <= r; dz++)
                for (int dx = -r; dx <= r; dx++)
                {
                    IntVec3 x = new IntVec3(c.x + dx, 0, c.z + dz);
                    if (!Ok(x)) continue;
                    int d = dx * dx + dz * dz;
                    if (d < bd) { bd = d; best = x; }
                }
            return best;
        }

        // After Flood: the nearest reachable cell to c within r cells.
        public IntVec3 NearestReached(IntVec3 c, int r)
        {
            IntVec3 best = IntVec3.Invalid;
            int bd = int.MaxValue;
            for (int dz = -r; dz <= r; dz++)
                for (int dx = -r; dx <= r; dx++)
                {
                    IntVec3 x = new IntVec3(c.x + dx, 0, c.z + dz);
                    if (!In(x) || dist[Index(x)] < 0) continue;
                    int d = dx * dx + dz * dz;
                    if (d < bd) { bd = d; best = x; }
                }
            return best;
        }

        // After Flood: a reachable deep cell (preferring far ones: he comes from the open sea, not from the nearest
        // puddle). IntVec3.Invalid if he cannot reach deep water at all.
        public IntVec3 DeepCell()
        {
            IntVec3 best = IntVec3.Invalid;
            float bs = -1f;
            for (int k = 0; k < 400; k++)
            {
                int i = Rand.Range(0, dist.Length);
                if (dist[i] < 0 || !water[i] || offshore[i] < DeepAt) continue;
                float s = Mathf.Min(dist[i], 70) + offshore[i] * 0.5f + Rand.Value * 14f;
                if (s > bs) { bs = s; best = Cell(i); }
            }
            if (best.IsValid) return best;
            for (int i = 0; i < dist.Length; i++)
                if (dist[i] >= 0 && water[i] && offshore[i] >= DeepAt) return Cell(i);
            return IntVec3.Invalid;
        }

        // A stretch of beach he can stand on: land a little way up from the water, as near to `like` as it can be
        // found (and not on top of it), with a little chance in it so that he does not always come up at the same
        // spot. IntVec3.Invalid if this map has no such beach. (`tries` is no longer used: every cell is looked at.)
        public IntVec3 BeachNear(IntVec3 like, float wantDist, int tries)
        {
            IntVec3 best = IntVec3.Invalid;
            float bs = float.MaxValue;
            for (int i = 0; i < ok.Length; i++)
            {
                if (!ok[i] || water[i] || inland[i] < 2 || inland[i] > 7) continue;
                IntVec3 c = Cell(i);
                float d = like.IsValid ? Mathf.Abs((c - like).LengthHorizontal - wantDist) : 0f;
                float s = d + Rand.Value * 10f;
                if (s < bs) { bs = s; best = c; }
            }
            return best;
        }

        public bool AnyBeach()
        {
            int found = 0;
            for (int i = 0; i < ok.Length; i += 3)
                if (ok[i] && !water[i] && inland[i] >= 2 && inland[i] <= 7 && ++found >= 6) return true;
            return false;
        }

        public bool AnyWater()
        {
            for (int i = 0; i < ok.Length; i += 5) if (ok[i] && water[i] && offshore[i] >= DeepAt) return true;
            return false;
        }
    }
}
