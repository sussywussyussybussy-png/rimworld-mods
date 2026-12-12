// The sea breaking round whatever stands through it (WaterBreakCore.cs works it out; this draws it). Ships, the
// Feeder and the Devil Whale each report themselves every frame with Cut(); Frame() (called once a frame, from the
// ship drawing in ShipFleet's game component) moves it all on and draws it. Splash() is a burst of white water and
// spray where something surfaces or slams down. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class WaterBreak
    {
        static readonly WaterBreakCore core = new WaterBreakCore();
        static readonly List<WbStrip> strips = new List<WbStrip>();
        static readonly List<Mesh> meshes = new List<Mesh>();
        static Material[][] mats;
        static bool failed;
        static Map map;
        static int lastFrame = -1;
        static float lastReal;
        static readonly WbShape tmp = new WbShape();

        static void Ensure()
        {
            if (mats != null || failed) return;
            try
            {
                mats = new Material[WaterBreakCore.TexCount][];
                for (int k = 0; k < WaterBreakCore.TexCount; k++)
                {
                    Texture2D t = Tex(WaterBreakCore.Texture(k), k == WaterBreakCore.TexWake || k == WaterBreakCore.TexBand);
                    int queue = k == WaterBreakCore.TexSpray ? 3150 : k == WaterBreakCore.TexBand ? 2516 : 2514;
                    mats[k] = new Material[WaterBreakCore.Steps];
                    for (int i = 0; i < WaterBreakCore.Steps; i++)
                    {
                        Material m = new Material(ShaderDatabase.Transparent);
                        m.mainTexture = t; m.renderQueue = queue;
                        m.color = new Color(1f, 1f, 1f, (i + 1) / (float)WaterBreakCore.Steps);
                        mats[k][i] = m;
                    }
                }
            }
            catch (Exception e) { failed = true; mats = null; Log.Error("[Open Seas] breaking water: " + e); }
        }

        static Texture2D Tex(FeederTex f, bool repeat)
        {
            var px = new Color32[f.W * f.H];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(f.Px[i * 4], f.Px[i * 4 + 1], f.Px[i * 4 + 2], f.Px[i * 4 + 3]);
            var t = new Texture2D(f.W, f.H, TextureFormat.RGBA32, true);
            t.SetPixels32(px);
            t.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Trilinear;
            t.Apply(true, false);
            return t;
        }

        static bool Use(Map m)
        {
            if (m == null) return false;
            if (m != map)
            {
                map = m;
                core.Clear();
                core.isWater = delegate(float x, float z)
                {
                    IntVec3 c = new IntVec3(Mathf.FloorToInt(x), 0, Mathf.FloorToInt(z));
                    return map != null && c.InBounds(map) && Powers.IsWater(c, map);
                };
            }
            return true;
        }

        // Something standing through the surface, this frame. fwd: which way it faces. k: how much of it is out of the
        // water (0 .. 1). y: the height to draw the water piled against it at (just under it).
        public static void Cut(Map m, int key, Vector3 centre, Vector3 fwd, float front, float back, float half, float frontPow, float backPow, float wake, float k, float y)
        {
            if (!Use(m)) return;
            tmp.front = front; tmp.back = back; tmp.half = half; tmp.frontPow = frontPow; tmp.backPow = backPow; tmp.wake = wake;
            tmp.mask = null;
            core.Cut(key, centre.x, centre.z, fwd.x, fwd.z, tmp, k, y);
        }

        // The same, with a waterline the shape of a set of cells (see WbShape.mask): centre is the middle of the mask,
        // ax and az the way its +x and +z run on the sea, fwd the way it is going.
        public static void CutCells(Map m, int key, Vector3 centre, Vector3 fwd, Vector3 ax, Vector3 az, bool[] mask, int w, int h, float wake, float k, float y)
        {
            if (!Use(m)) return;
            tmp.frontPow = 6f; tmp.backPow = 6f; tmp.wake = wake;
            tmp.mask = mask; tmp.maskW = w; tmp.maskH = h; tmp.maskCx = w * 0.5f; tmp.maskCz = h * 0.5f;
            tmp.axX = ax.x; tmp.axZ = ax.z; tmp.azX = az.x; tmp.azZ = az.z;
            core.Cut(key, centre.x, centre.z, fwd.x, fwd.z, tmp, k, y);
            tmp.mask = null;
        }

        public static void Splash(Map m, Vector3 at, float radius, float strength)
        {
            if (!Use(m)) return;
            core.Splash(at.x, at.z, radius, strength, 0f);
        }

        // Once a frame: move everything on and draw it.
        public static void Frame(Map m)
        {
            if (m == null || Time.frameCount == lastFrame) return;
            lastFrame = Time.frameCount;
            float real = Time.realtimeSinceStartup;
            float dt = Mathf.Min(Mathf.Max(0f, real - lastReal), 0.1f);
            lastReal = real;
            if (!Use(m)) return;
            Ensure();
            if (mats == null) return;
            float gdt = Find.TickManager.Paused ? 0f : dt * Find.TickManager.TickRateMultiplier;
            try
            {
                core.Step(gdt);
                core.Build(strips);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] breaking water: " + e, 0x0B4EA7E); return; }
            float yWater = AltitudeLayer.TerrainScatter.AltitudeFor() + 0.0066f, yAir = AltitudeLayer.MoteOverhead.AltitudeFor();
            for (int i = 0; i < strips.Count; i++)
            {
                WbStrip s = strips[i];
                if (s.n < 4 || s.level <= 0) continue;
                float y = s.layer == 2 ? yAir : s.layer == 1 ? s.y : yWater;
                Mesh mesh = MeshAt(i);
                Fill(mesh, s, y);
                Graphics.DrawMesh(mesh, Matrix4x4.identity, mats[s.tex][s.level - 1], 0);
            }
        }

        static Mesh MeshAt(int i)
        {
            while (meshes.Count <= i) { var m = new Mesh(); m.MarkDynamic(); meshes.Add(m); }
            return meshes[i];
        }

        static Vector3[] vbuf = new Vector3[0];
        static Vector2[] uvbuf = new Vector2[0];
        static readonly Dictionary<int, int[]> trisBySize = new Dictionary<int, int[]>();

        static void Fill(Mesh mesh, WbStrip s, float y)
        {
            int n = s.n - (s.n & 1);
            var v = new Vector3[n];
            var uv = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                v[i] = new Vector3(s.v[i * 4], y, s.v[i * 4 + 1]);
                uv[i] = new Vector2(s.v[i * 4 + 2], s.v[i * 4 + 3]);
            }
            int[] tris;
            if (!trisBySize.TryGetValue(n, out tris))
            {
                int quads = n / 2 - 1;
                tris = new int[quads * 12];
                for (int q = 0; q < quads; q++)
                {
                    int a = q * 2, o = q * 12;
                    // both windings: these strips may face either way
                    tris[o] = a; tris[o + 1] = a + 2; tris[o + 2] = a + 1; tris[o + 3] = a + 1; tris[o + 4] = a + 2; tris[o + 5] = a + 3;
                    tris[o + 6] = a; tris[o + 7] = a + 1; tris[o + 8] = a + 2; tris[o + 9] = a + 1; tris[o + 10] = a + 3; tris[o + 11] = a + 2;
                }
                trisBySize[n] = tris;
            }
            mesh.Clear();
            mesh.vertices = v;
            mesh.uv = uv;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
        }
    }
}
