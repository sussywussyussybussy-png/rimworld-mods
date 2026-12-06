// Spread bodies. An anomaly whose def has a <spreadBody> has no fixed shape at all: it lies over many tiles of the
// water round the pawn (a slick of oil, a shoal of fish), in a ragged patch that follows the pawn and changes as it
// goes. How many tiles is the behaviour's to say (TideBehaviour.SpreadPose: the Slick spreads at night, the shoal
// grows). The whole patch can be clicked, shot and struck: the pawn is entered in every cell of it, as with the long
// and the big bodies, and touching any of those cells counts as reaching it.
// What it LOOKS like is all the behaviour's (TideBehaviour.DrawSpread): this file only says where its tiles are and
// how much of each is there yet (a tile comes and goes over a second or so, so the patch flows instead of jumping).
// It is drawn from TideDriver every frame; the pawn's old sprite is not drawn. Held on a holding platform it fills
// the platform: nine tiles of it on an ordinary one, all of it on a great vault.
// Also here: the small drawing helpers the newer bodies share (TideDraw: a faded picture; TideRibbon: a bending strip).
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas.Tides
{
    public class SpreadBodyProps
    {
        public int cells = 15;              // how many tiles it lies over, unless its behaviour says otherwise
        public bool waterOnly = true;       // it only spreads over water
        public float ragged = 1.5f;         // how uneven its outline is (0 = as round as tiles allow)
    }

    // What a behaviour may change about it, asked whenever its tiles are worked out.
    public class SpreadPose
    {
        public int cells;                   // how many tiles
        public bool sunk;                   // gone under for a moment: nothing of it but its own tile
    }

    // What the behaviour is handed to draw.
    public class SpreadDraw
    {
        public readonly List<Vector3> spots = new List<Vector3>();      // the middle of each tile (y = 0)
        public readonly List<float> presence = new List<float>();      // 0 .. 1: how much of that tile is there
        public Vector3 centre;              // the pawn (held: the middle of the platform)
        public bool held;
        public int side;                    // held: the platform's side, cells
        public float time;                  // game time, seconds
        public float dt;                    // real seconds since it was last drawn (never more than a tenth)
    }

    public class SpreadBody
    {
        readonly TideEntity comp;
        readonly SpreadBodyProps props;
        readonly SpreadPose pose = new SpreadPose();
        readonly List<IntVec3> cells = new List<IntVec3>();          // all it covers, its own cell first
        readonly List<IntVec3> registered = new List<IntVec3>();
        Map regMap;
        int lastFoot = -9999;
        // drawing: every tile it has, or had a moment ago, and how much of it shows
        readonly List<IntVec3> shownCells = new List<IntVec3>();
        readonly List<float> shownA = new List<float>();
        readonly SpreadDraw draw = new SpreadDraw();
        float lastReal;
        readonly List<IntVec3> heldCells = new List<IntVec3>();
        int heldSide = -1, heldN = -1;

        Pawn Body { get { return comp.Body; } }
        public List<IntVec3> Cells { get { return cells; } }

        public SpreadBody(TideEntity comp, SpreadBodyProps props) { this.comp = comp; this.props = props; }

        SpreadPose Pose()
        {
            pose.cells = props.cells; pose.sunk = false;
            try { comp.Behaviour.SpreadPose(pose); } catch (Exception) { }
            pose.cells = Mathf.Clamp(pose.cells, 1, 60);
            return pose;
        }

        // ---- the shape: the n cheapest cells that can be reached from the middle, where a cell costs its distance
        // plus a slow noise fixed to the map (so the outline has lobes, and they shift as it drifts)
        static readonly List<IntVec3> frontier = new List<IntVec3>();
        static readonly List<float> frontierCost = new List<float>();
        static readonly HashSet<IntVec3> seen = new HashSet<IntVec3>();

        static float Hash(int x, int z)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + z * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xffff) / 65535f;
            }
        }

        public static float Noise(float x, float z)
        {
            int x0 = Mathf.FloorToInt(x), z0 = Mathf.FloorToInt(z);
            float fx = x - x0, fz = z - z0;
            fx = fx * fx * (3f - 2f * fx); fz = fz * fz * (3f - 2f * fz);
            float a = Hash(x0, z0), b = Hash(x0 + 1, z0), c = Hash(x0, z0 + 1), d = Hash(x0 + 1, z0 + 1);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fz);
        }

        public static void Grow(IntVec3 centre, int n, float ragged, int seed, Predicate<IntVec3> ok, List<IntVec3> into)
        {
            into.Clear(); frontier.Clear(); frontierCost.Clear(); seen.Clear();
            into.Add(centre); seen.Add(centre);
            IntVec3 last = centre;
            float ox = (seed % 97) * 0.61f, oz = (seed % 89) * 0.47f;
            while (into.Count < n)
            {
                for (int k = 0; k < 4; k++)
                {
                    IntVec3 c = last + GenAdj.CardinalDirections[k];
                    if (seen.Contains(c)) continue;
                    seen.Add(c);
                    if (!ok(c)) continue;
                    frontier.Add(c);
                    frontierCost.Add((c - centre).LengthHorizontal + ragged * Noise(c.x * 0.37f + ox, c.z * 0.37f + oz));
                }
                if (frontier.Count == 0) break;
                int best = 0;
                for (int i = 1; i < frontier.Count; i++) if (frontierCost[i] < frontierCost[best]) best = i;
                last = frontier[best];
                into.Add(last);
                frontier.RemoveAt(best); frontierCost.RemoveAt(best);
            }
        }

        // ---- the cells it covers
        public void Clear()
        {
            if (registered.Count > 0) BigBody.Leave(Body, regMap, registered);
            registered.Clear();
            regMap = null;
        }

        void Footprint()
        {
            Clear();
            cells.Clear();
            Map map = Body.Map;
            if (map == null || !Body.Spawned || Body.Dead) return;
            Pose();
            IntVec3 own = Body.Position;
            bool wet = props.waterOnly;
            Grow(own, pose.sunk ? 1 : pose.cells, props.ragged, Body.thingIDNumber,
                delegate(IntVec3 c) { return c.InBounds(map) && Bands.InSea(map, c) && (!wet || TideKit.IsWater(c, map)); }, cells);
            regMap = map;
            BigBody.EnterList(Body, map, cells, own, registered);
        }

        public bool Covers(IntVec3 c) { return c == Body.Position || registered.Contains(c); }

        // The nearest cell of it to c, and how far (cells).
        public float DistanceTo(IntVec3 c)
        {
            float best = (c - Body.Position).LengthHorizontal;
            for (int i = 0; i < registered.Count; i++) { float d = (c - registered[i]).LengthHorizontal; if (d < best) best = d; }
            return best;
        }

        // The cell of it nearest to c (its own cell if it has no other).
        public IntVec3 NearestCell(IntVec3 c)
        {
            IntVec3 best = Body.Position; float bd = (c - best).LengthHorizontalSquared;
            for (int i = 0; i < registered.Count; i++) { float d = (c - registered[i]).LengthHorizontalSquared; if (d < bd) { bd = d; best = registered[i]; } }
            return best;
        }

        public void Tick()
        {
            if (!Body.Spawned) return;
            int now = Find.TickManager.TicksGame;
            if (now - lastFoot >= 20 || now < lastFoot || cells.Count == 0) { lastFoot = now; Footprint(); }      // elapsed, not exact multiples (see LongBody)
        }

        // Work its tiles out again now (it has just been moved, or changed size).
        public void Refresh() { if (Body.Spawned) { lastFoot = Find.TickManager.TicksGame; Footprint(); } }

        // ---- drawing
        float Dt()
        {
            float real = Time.realtimeSinceStartup, dt = Mathf.Min(Mathf.Max(0f, real - lastReal), 0.1f);
            lastReal = real;
            return dt;
        }

        public void Draw()
        {
            if (!Body.Spawned || Body.Dead) return;
            float dt = Dt();
            for (int i = 0; i < cells.Count; i++)
                if (shownCells.IndexOf(cells[i]) < 0) { shownCells.Add(cells[i]); shownA.Add(0f); }
            draw.spots.Clear(); draw.presence.Clear();
            for (int i = shownCells.Count - 1; i >= 0; i--)
            {
                bool want = cells.Contains(shownCells[i]);
                float a = Mathf.MoveTowards(shownA[i], want ? 1f : 0f, dt * (want ? 0.9f : 1.3f));
                if (a <= 0f && !want) { shownCells.RemoveAt(i); shownA.RemoveAt(i); continue; }
                shownA[i] = a;
                draw.spots.Add(shownCells[i].ToVector3Shifted());
                draw.presence.Add(a);
            }
            Vector3 c = Body.DrawPos; c.y = 0f;
            draw.centre = c; draw.held = false; draw.side = 0; draw.dt = dt; draw.time = Find.TickManager.TicksGame / 60f;
            comp.Behaviour.DrawSpread(draw);
        }

        // Held: as much of it as the platform has room for, lying still on it.
        public void DrawHeld(Vector3 centre, int side)
        {
            centre.y = 0f;
            Pose();
            int room = side <= 3 ? side * side : side * side - 12;         // (a great vault's corners are left clear)
            int n = Mathf.Min(pose.cells, room), half = side / 2;
            if (heldSide != side || heldN != n)
            {
                Grow(IntVec3.Zero, n, props.ragged, Body.thingIDNumber, delegate(IntVec3 c) { return Mathf.Abs(c.x) <= half && Mathf.Abs(c.z) <= half; }, heldCells);
                heldSide = side; heldN = n;
            }
            draw.spots.Clear(); draw.presence.Clear();
            for (int i = 0; i < heldCells.Count; i++) { draw.spots.Add(centre + new Vector3(heldCells[i].x, 0f, heldCells[i].z)); draw.presence.Add(1f); }
            draw.centre = centre; draw.held = true; draw.side = side; draw.dt = Dt(); draw.time = Find.TickManager.TicksGame / 60f;
            comp.Behaviour.DrawSpread(draw);
        }
    }

    // ------------------------------------------------------------------ a picture, at any strength
    public static class TideDraw
    {
        const int Steps = 10;
        static readonly Dictionary<string, Material[]> mats = new Dictionary<string, Material[]>();
        static readonly Dictionary<string, Material> glows = new Dictionary<string, Material>();

        // The picture at `alpha` (in tenths); null when that is nothing at all.
        public static Material Mat(string path, float alpha)
        {
            if (string.IsNullOrEmpty(path)) return null;
            int i = Mathf.Clamp(Mathf.RoundToInt(alpha * Steps) - 1, -1, Steps - 1);
            if (i < 0) return null;
            Material[] set;
            if (!mats.TryGetValue(path, out set)) { set = new Material[Steps]; mats[path] = set; }
            if (set[i] == null) set[i] = MaterialPool.MatFrom(path, ShaderDatabase.Transparent, new Color(1f, 1f, 1f, (i + 1) / (float)Steps));
            return set[i];
        }

        // The same picture in one colour (a shadow, a tint): `key` names the colour.
        public static Material Tinted(string path, string key, Color c)
        {
            Material m;
            string k = path + "|" + key;
            if (glows.TryGetValue(k, out m)) return m;
            m = MaterialPool.MatFrom(path, ShaderDatabase.Transparent, c);
            glows[k] = m;
            return m;
        }

        // Light, added to what is under it (a glint, a lamp).
        public static Material Glow(string path, float alpha)
        {
            int i = Mathf.Clamp(Mathf.RoundToInt(alpha * Steps), 0, Steps);
            if (i <= 0 || string.IsNullOrEmpty(path)) return null;
            Material m;
            string k = path + "|glow" + i;
            if (glows.TryGetValue(k, out m)) return m;
            m = MaterialPool.MatFrom(path, ShaderDatabase.MoteGlow, new Color(1f, 1f, 1f, i / (float)Steps));
            glows[k] = m;
            return m;
        }

        // The top of the picture points along `angle` (degrees, clockwise from north).
        public static void Quad(Material m, Vector3 centre, float angle, float w, float h, float y)
        {
            if (m == null) return;
            centre.y = y;
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(centre, Quaternion.AngleAxis(angle, Vector3.up), new Vector3(w, 1f, h)), m, 0);
        }

        public static void Quad(string path, float alpha, Vector3 centre, float angle, float w, float h, float y)
        {
            Quad(Mat(path, alpha), centre, angle, w, h, y);
        }
    }

    // ------------------------------------------------------------------ a strip that bends (a tentacle, a rope)
    // Laid along a row of points, its picture's top at the first of them; as wide at each point as it is told.
    public class TideRibbon
    {
        readonly int n;
        readonly Vector3[] v;
        readonly Vector2[] uv;
        readonly Color32[] white;
        readonly int[] tris;
        public readonly Vector3[] pts;      // fill these (y is ignored), then Draw
        public readonly float[] half;       // half its width at each point
        Mesh mesh;

        public TideRibbon(int samples)
        {
            n = Mathf.Max(2, samples);
            pts = new Vector3[n]; half = new float[n];
            v = new Vector3[n * 2]; uv = new Vector2[n * 2]; white = new Color32[n * 2];
            for (int i = 0; i < white.Length; i++) white[i] = new Color32(255, 255, 255, 255);
            tris = new int[(n - 1) * 6];
            for (int i = 0; i < n - 1; i++)
            {
                int a = i * 2;
                tris[i * 6] = a; tris[i * 6 + 1] = a + 2; tris[i * 6 + 2] = a + 1;
                tris[i * 6 + 3] = a + 1; tris[i * 6 + 4] = a + 2; tris[i * 6 + 5] = a + 3;
            }
        }

        public int Samples { get { return n; } }

        public void Draw(Material m, float y)
        {
            if (m == null) return;
            if (mesh == null) { mesh = new Mesh(); mesh.MarkDynamic(); }
            for (int i = 0; i < n; i++)
            {
                Vector3 a = pts[Mathf.Max(0, i - 1)], b = pts[Mathf.Min(n - 1, i + 1)];
                Vector3 t = b - a; t.y = 0f;
                if (t.sqrMagnitude < 1e-8f) t = Vector3.forward;
                t.Normalize();
                // (the same winding as the long bodies' ribbon: left of the way it runs first)
                Vector3 side = new Vector3(t.z, 0f, -t.x);
                Vector3 p = pts[i];
                v[i * 2] = new Vector3(p.x - side.x * half[i], y, p.z - side.z * half[i]);
                v[i * 2 + 1] = new Vector3(p.x + side.x * half[i], y, p.z + side.z * half[i]);
                float vv = 1f - i / (float)(n - 1);
                uv[i * 2] = new Vector2(0f, vv);
                uv[i * 2 + 1] = new Vector2(1f, vv);
            }
            mesh.Clear();
            mesh.vertices = v;
            mesh.uv = uv;
            mesh.colors32 = white;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            Graphics.DrawMesh(mesh, Matrix4x4.identity, m, 0);
        }
    }
}
