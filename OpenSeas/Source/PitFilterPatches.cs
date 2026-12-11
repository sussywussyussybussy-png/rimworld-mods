// A PLACE'S PATTERN IN PATCHES (the user, 10 Dec: an overlay "doesn't mean every inch of a map is to be covered. The
// strength of the overlay and how sparse or spread out it is should be dependent on context and layer"). A place's own
// pattern (PitFilterGlyphs.cs) is no longer tiled over the whole map: it lies in soft-edged patches on the floor, each
// one a piece of the pattern faded out at a ragged edge. How much of the floor they cover, how big they are and how
// tightly they gather is the place's own (from its name); deeper layers have fewer and fainter ones. Patches lie only
// where there is floor to stand on, never on the rock. Light in the water (caustics, rays, glints) also fades with depth.
// C# 5.
using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static partial class PitFilters
    {
        static Color32[] lastPx;        // the pixels of the pattern last made (S and Field), for its patches
        static readonly Dictionary<string, Texture2D[]> patchTex = new Dictionary<string, Texture2D[]>();
        const int Masks = 3, Levels = 4;

        class Patch { public Vector3 at; public float size, ang, phase; public int mat; }
        class Layout { public string key; public List<Patch> patches = new List<Patch>(); }
        static readonly Dictionary<int, Layout> layouts = new Dictionary<int, Layout>();

        static int KeyHash(string key)
        {
            int h = 29;
            for (int i = 0; key != null && i < key.Length; i++) h = h * 31 + key[i];
            return h;
        }

        // Three patches of the pattern, each with its own ragged edge.
        static Texture2D[] Patches(string key, Color32[] px)
        {
            Texture2D[] ts;
            if (patchTex.TryGetValue(key, out ts)) return ts;
            ts = null;
            if (px != null && px.Length == N * N)
            {
                ts = new Texture2D[Masks];
                System.Random r = new System.Random(KeyHash(key));
                for (int m = 0; m < Masks; m++)
                {
                    float s1 = (float)r.NextDouble() * Tau, s2 = (float)r.NextDouble() * Tau, s3 = (float)r.NextDouble() * Tau;
                    int ox = r.Next(N), oy = r.Next(N);
                    Color32[] o = new Color32[N * N];
                    for (int y = 0; y < N; y++)
                        for (int x = 0; x < N; x++)
                        {
                            float dx = (x + 0.5f) / N - 0.5f, dy = (y + 0.5f) / N - 0.5f;
                            float d = Mathf.Sqrt(dx * dx + dy * dy) * 2f, th = Mathf.Atan2(dy, dx);
                            float edge = 0.72f + 0.13f * Mathf.Sin(3f * th + s1) + 0.07f * Mathf.Sin(5f * th + s2) + 0.04f * Mathf.Sin(9f * th + s3);
                            float k = Mathf.Clamp01((edge - d) / 0.38f);
                            k = k * k * (3f - 2f * k);
                            Color32 p = px[((y + oy) % N) * N + (x + ox) % N];
                            o[y * N + x] = new Color32(255, 255, 255, (byte)(p.a * k));
                        }
                    Texture2D t = new Texture2D(N, N, TextureFormat.RGBA32, false);
                    t.wrapMode = TextureWrapMode.Clamp;
                    t.filterMode = FilterMode.Bilinear;
                    t.SetPixels32(o);
                    t.Apply(false, true);
                    ts[m] = t;
                }
            }
            patchTex[key] = ts;
            return ts;
        }

        static float DepthFade(int depth) { return Mathf.Clamp(1.08f - depth * 0.06f, 0.4f, 1f); }

        static void MakePatchMats(PitFilter f, Texture2D[] ts, int depth)
        {
            f.patchMats = new Material[Masks * Levels];
            for (int m = 0; m < Masks; m++)
                for (int l = 0; l < Levels; l++)
                {
                    Color c = f.aCol;
                    c.a = Mathf.Clamp01(f.aCol.a * (0.45f + 0.2f * l) * DepthFade(depth) * 1.35f);
                    Material mat = MotifMat(f.a, c);
                    mat.mainTexture = ts[m];
                    f.patchMats[m * Levels + l] = mat;
                }
            f.patchDepth = depth;
        }

        // Where a map's patches lie: made once a map, from the place and the map.
        static Layout LayoutFor(Map map, PitFilter f, int depth)
        {
            Layout lay;
            if (layouts.TryGetValue(map.uniqueID, out lay) && lay.key == f.key) return lay;
            lay = new Layout { key = f.key };
            layouts[map.uniqueID] = lay;
            System.Random place = new System.Random(KeyHash(f.key));
            float cover = 0.05f + (float)place.NextDouble() * 0.17f;          // how much of the floor, the place's own
            float clump = (float)place.NextDouble();                            // how tightly they gather
            float big = 0.8f + (float)place.NextDouble() * 0.8f;               // how big they run
            cover *= Mathf.Clamp(1.15f - depth * 0.06f, 0.4f, 1.1f);            // deeper, sparser
            float baseSize = Mathf.Max(f.aScale, 10f) * big;
            int count = Mathf.Clamp(Mathf.RoundToInt(cover * map.Area / (baseSize * baseSize * 0.55f)), 3, 180);
            int groups = Mathf.Max(1, Mathf.RoundToInt(count * Mathf.Lerp(0.9f, 0.12f, clump)));
            float spread = baseSize * Mathf.Lerp(2.6f, 0.9f, clump);
            System.Random r = new System.Random(KeyHash(f.key) ^ (map.uniqueID * 7919 + 17));
            var centres = new List<Vector3>();
            for (int g = 0; g < groups; g++)
            {
                IntVec3 c = IntVec3.Invalid;
                for (int t = 0; t < 12; t++)
                {
                    IntVec3 x = new IntVec3(r.Next(map.Size.x), 0, r.Next(map.Size.z));
                    if (x.Standable(map)) { c = x; break; }
                }
                if (c.IsValid) centres.Add(c.ToVector3Shifted());
            }
            if (centres.Count == 0) return lay;
            for (int i = 0; i < count; i++)
            {
                Vector3 c = centres[i % centres.Count];
                for (int t = 0; t < 5; t++)
                {
                    float gx = ((float)r.NextDouble() + (float)r.NextDouble() + (float)r.NextDouble() - 1.5f) * spread;
                    float gz = ((float)r.NextDouble() + (float)r.NextDouble() + (float)r.NextDouble() - 1.5f) * spread;
                    IntVec3 cell = new IntVec3(Mathf.RoundToInt(c.x + gx), 0, Mathf.RoundToInt(c.z + gz));
                    if (!cell.InBounds(map) || !cell.Standable(map)) continue;
                    int level = Mathf.Min(Levels - 1, (int)((float)r.NextDouble() * (float)r.NextDouble() * Levels * 1.6f));
                    lay.patches.Add(new Patch
                    {
                        at = cell.ToVector3Shifted(),
                        size = baseSize * (0.7f + (float)r.NextDouble() * 0.9f),
                        ang = (float)r.NextDouble() * 360f,
                        phase = (float)r.NextDouble() * Tau,
                        mat = r.Next(Masks) * Levels + level,
                    });
                    break;
                }
            }
            return lay;
        }

        static void DrawPatches(Map map, PitFilter f, int depth, float L, float R, float B, float T, float y)
        {
            if (f.patchMats == null || f.patchDepth != depth)
            {
                Texture2D[] ts = Patches(f.key, null);
                if (ts == null) return;
                MakePatchMats(f, ts, depth);
            }
            Layout lay = LayoutFor(map, f, depth);
            for (int i = 0; i < lay.patches.Count; i++)
            {
                Patch p = lay.patches[i];
                float half = p.size * 0.75f;
                if (p.at.x + half < L || p.at.x - half > R || p.at.z + half < B || p.at.z - half > T) continue;
                Vector3 at = new Vector3(p.at.x + 0.3f * Mathf.Sin(clock * 0.3f + p.phase), y, p.at.z + 0.25f * Mathf.Cos(clock * 0.27f + p.phase));
                Quaternion q = Quaternion.AngleAxis(p.ang + 4f * Mathf.Sin(clock * 0.15f + p.phase), Vector3.up);
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, q, new Vector3(p.size, 1f, p.size)), f.patchMats[p.mat], 0);
            }
        }
    }
}
