// Drawing of tsunami fronts, whirlpools and waterspouts (procedural textures, Graphics.DrawMesh each frame).
using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class EventDrawer
    {
        static Material waveMat, foamMat, poolMat, spoutMat;
        static float spin;
        static int lastFrame = -1;

        static void Ensure()
        {
            if (waveMat != null) return;
            waveMat = Mat(WaveTex(false), 3000);
            foamMat = Mat(WaveTex(true), 3001);
            poolMat = Mat(PoolTex(), 2509);
            spoutMat = Mat(SpoutTex(), 3002);
        }

        static Material Mat(Texture2D t, int queue)
        {
            var m = new Material(ShaderDatabase.Transparent);
            m.mainTexture = t;
            m.renderQueue = queue;
            return m;
        }

        public static void Draw(Events ev)
        {
            Map map = ev.map;
            try { Tsunami.Draw(ev); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing a tsunami: " + e, 81223060); }
            bool any = ev.whirlpools.Count > 0 || ev.spouts.Count > 0;
            if (!any) return;
            Ensure();
            if (lastFrame != Time.frameCount)
            {
                lastFrame = Time.frameCount;
                float gs = Find.TickManager.Paused ? 0f : Find.TickManager.TickRateMultiplier;
                spin += Mathf.Min(Time.unscaledDeltaTime, 0.1f) * gs * 60f;
            }
            foreach (Whirlpool w in ev.whirlpools) DrawPool(w, map);
            foreach (Waterspout s in ev.spouts) DrawSpout(s, map);
        }

        static void DrawTsunami(Events ev, Map map)
        {
            Vector2 d = ev.TsunamiDir();
            Vector3 dir = new Vector3(d.x, 0f, d.y);
            float len = ev.MapLengthAlong();
            CellRect sr = Bands.SeaRect(map);
            float across = ev.tsunamiFrom.IsHorizontal ? sr.Height : sr.Width;
            // Position: the front line at tsunamiFront cells from the start edge.
            Vector3 start;
            switch (ev.tsunamiFrom.AsInt)
            {
                case 0: start = new Vector3(sr.minX + sr.Width / 2f, 0f, sr.maxZ + 1); break;
                case 1: start = new Vector3(sr.maxX + 1, 0f, sr.minZ + sr.Height / 2f); break;
                case 2: start = new Vector3(sr.minX + sr.Width / 2f, 0f, sr.minZ); break;
                default: start = new Vector3(sr.minX, 0f, sr.minZ + sr.Height / 2f); break;
            }
            Quaternion rot = Quaternion.LookRotation(dir);
            float depth = 7f * ev.tsunamiHeight;
            Vector3 center = start + dir * (ev.tsunamiFront - depth / 2f);
            center.y = AltitudeLayer.MoteOverhead.AltitudeFor();
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(center, rot, new Vector3(across + 10f, 1f, depth)), waveMat, 0);
            Vector3 foam = start + dir * (ev.tsunamiFront - 0.8f);
            foam.y = center.y + 0.01f;
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(foam, rot, new Vector3(across + 10f, 1f, 2.2f)), foamMat, 0);
            // Spray along the crest.
            if (!Find.TickManager.Paused && Rand.Chance(0.6f))
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector3 side = Quaternion.AngleAxis(90f, Vector3.up) * dir;
                    Vector3 p = foam + side * Rand.Range(-across / 2f, across / 2f);
                    IntVec3 c = p.ToIntVec3();
                    if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(p, map, Rand.Range(1.5f, 3f), Rand.Range(2f, 5f));
                }
            }
        }

        static void DrawPool(Whirlpool w, Map map)
        {
            float s = w.Strength;
            if (s <= 0.01f) return;
            Vector3 pos = w.center.ToVector3Shifted();
            pos.y = AltitudeLayer.TerrainScatter.AltitudeFor() + 0.0045f;
            float size = w.Reach * 2f;
            float a = (w.clockwise ? -1f : 1f) * spin * 2.2f;
            Color c = new Color(1f, 1f, 1f, 0.85f * s);
            poolMat.color = c;
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos, Quaternion.AngleAxis(a, Vector3.up), new Vector3(size, 1f, size)), poolMat, 0);
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos + new Vector3(0f, 0.0003f, 0f), Quaternion.AngleAxis(a * 1.7f + 40f, Vector3.up), new Vector3(size * 0.55f, 1f, size * 0.55f)), poolMat, 0);
        }

        static void DrawSpout(Waterspout s, Map map)
        {
            Vector3 pos = s.pos;
            pos.y = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.2f;
            float life = s.totalTicks <= 0 ? 1f : Mathf.Clamp01(Mathf.Min(s.ticksLeft / 300f, (s.totalTicks - s.ticksLeft) / 300f));
            float size = 3.2f * (0.4f + 0.6f * life);
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos, Quaternion.AngleAxis(spin * 9f, Vector3.up), new Vector3(size, 1f, size)), spoutMat, 0);
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos + new Vector3(0f, 0.01f, 0f), Quaternion.AngleAxis(-spin * 14f, Vector3.up), new Vector3(size * 0.6f, 1f, size * 0.6f)), spoutMat, 0);
            IntVec3 c = s.Cell;
            if (!Find.TickManager.Paused && c.InBounds(map) && Rand.Chance(0.35f) && c.ShouldSpawnMotesAt(map))
                FleckMaker.WaterSplash(s.pos + new Vector3(Rand.Range(-1f, 1f), 0f, Rand.Range(-1f, 1f)), map, Rand.Range(1f, 2.2f), Rand.Range(3f, 6f));
        }

        // Tsunami: a tall dark-green body with a white crest at the leading edge (v = 1).
        static Texture2D WaveTex(bool foam)
        {
            const int W = 128, H = 64;
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, true);
            var px = new Color32[W * H];
            for (int y = 0; y < H; y++)
            {
                float v = y / (float)(H - 1);
                for (int x = 0; x < W; x++)
                {
                    float u = x / (float)W;
                    float n = 0.5f + 0.3f * Mathf.Sin(2f * Mathf.PI * (u * 9f + v * 2f)) + 0.2f * Mathf.Sin(2f * Mathf.PI * (u * 23f - v * 5f));
                    if (foam)
                    {
                        float k = Mathf.Sin(Mathf.PI * v);
                        float a = Mathf.Clamp01(k * k * (0.55f + 0.45f * n));
                        px[y * W + x] = new Color32(240, 248, 252, (byte)(a * 235f));
                    }
                    else
                    {
                        float body = Mathf.SmoothStep(0f, 1f, v) * Mathf.SmoothStep(1f, 0.85f, v);
                        float a = Mathf.Clamp01(body * (0.75f + 0.25f * n));
                        byte g = (byte)Mathf.Lerp(70f, 140f, v);
                        px[y * W + x] = new Color32(30, g, (byte)(g + 20), (byte)(a * 200f));
                    }
                }
            }
            tex.SetPixels32(px);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.Apply(true, false);
            return tex;
        }

        // Whirlpool: spiral arms of foam around a dark eye.
        static Texture2D PoolTex()
        {
            const int S = 256;
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, true);
            var px = new Color32[S * S];
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = (x + 0.5f) / S * 2f - 1f, dz = (y + 0.5f) / S * 2f - 1f;
                    float r = Mathf.Sqrt(dx * dx + dz * dz);
                    float th = Mathf.Atan2(dz, dx);
                    if (r > 1f) { px[y * S + x] = new Color32(0, 0, 0, 0); continue; }
                    float arms = 0.5f + 0.5f * Mathf.Cos(4f * th + 14f * r);
                    float edge = Mathf.SmoothStep(1f, 0.6f, r);
                    float eye = Mathf.SmoothStep(0f, 0.25f, r);
                    float foamA = Mathf.Pow(arms, 3f) * edge * eye;
                    float dark = (1f - eye) * 0.9f + (1f - arms) * 0.25f * edge;
                    // Blend: foam white over a darkening toward the eye.
                    float a = Mathf.Clamp01(foamA * 0.8f + dark * 0.6f);
                    float w = a <= 0.001f ? 0f : foamA * 0.8f / a;
                    byte cr = (byte)Mathf.Lerp(6f, 230f, w), cg = (byte)Mathf.Lerp(28f, 242f, w), cb = (byte)Mathf.Lerp(40f, 248f, w);
                    px[y * S + x] = new Color32(cr, cg, cb, (byte)(a * 255f));
                }
            tex.SetPixels32(px);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply(true, false);
            return tex;
        }

        // Waterspout seen from above: a churning ring of spray.
        static Texture2D SpoutTex()
        {
            const int S = 128;
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, true);
            var px = new Color32[S * S];
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = (x + 0.5f) / S * 2f - 1f, dz = (y + 0.5f) / S * 2f - 1f;
                    float r = Mathf.Sqrt(dx * dx + dz * dz);
                    float th = Mathf.Atan2(dz, dx);
                    float ring = Mathf.Exp(-Mathf.Pow((r - 0.45f) / 0.22f, 2f));
                    float streak = 0.6f + 0.4f * Mathf.Sin(7f * th + 9f * r);
                    float core = Mathf.Exp(-Mathf.Pow(r / 0.18f, 2f)) * 0.7f;
                    float a = Mathf.Clamp01(ring * streak * 0.85f + core);
                    if (r > 1f) a = 0f;
                    px[y * S + x] = new Color32(210, 222, 230, (byte)(a * 255f));
                }
            tex.SetPixels32(px);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply(true, false);
            return tex;
        }
    }
}
