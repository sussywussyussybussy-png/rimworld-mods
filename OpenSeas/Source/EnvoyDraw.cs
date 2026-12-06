// How the King of Herrings is drawn (EnvoyArt paints it). The body is a ribbon along the way its head went, with an
// oarfish's own slow wave running down it on top of that. Seven red rays stream back from its head and spread into a
// crown when it attends to someone, bows, or is roused; its two oars trail from behind the head and row. The lights
// down its flanks breathe. Before it lashes, the part of it that will is marked; before the toll, a ring grows out
// from its head to as far as the toll will reach.
// The fight's other warnings are drawn here too, each with a material of its own (a material has one colour a
// frame): the lines its crest rays will take and the flash when they are thrown; the ring it coils round what it
// means to crush; the runs the herring will make and the herring themselves; the wide ring of the long toll and
// the stopped water inside it afterwards; and the ring that goes out from its head when it roars.
using System;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    [StaticConstructorOnStartup]
    public static class EnvoyDraw
    {
        const int N = 150, RN = 10, Rays = 7;
        static System.Threading.Thread artThread;
        static EnvoySkin skin;
        static Exception artError;
        static Material bodyMat, glowMat, rayMat, oarMat, ringMat, markMat;
        static Material aimMat, beamMat, coilMat, stopMat, roarMat, laneMat, dartMat;
        static Mesh bodyMesh;
        static readonly Vector3[] bv = new Vector3[N * 2];
        static readonly Vector2[] buv = new Vector2[N * 2];
        static readonly int[] tris = new int[(N - 1) * 6];
        static readonly Mesh[] rayMesh = new Mesh[Rays + 2];
        static readonly Vector3[][] rv = new Vector3[Rays + 2][];
        static Vector2[] ruv;
        static int[] rtris;
        static float phase, lastReal;

        static EnvoyDraw()
        {
            artThread = new System.Threading.Thread(PaintArt);
            artThread.IsBackground = true;
            artThread.Priority = System.Threading.ThreadPriority.BelowNormal;
            artThread.Start();
        }

        static void PaintArt()
        {
            try { skin = EnvoyArt.Skin(); }
            catch (Exception e) { artError = e; }
        }

        // Where the body really is at s: the path its head took, and its own wave on top.
        static Vector3 At(EnvoySea d, float s, out Vector3 side)
        {
            Vector3 p, t;
            d.Spine(s, out p, out t);
            side = new Vector3(-t.z, 0f, t.x);
            float swim = 0.45f + 0.55f * Mathf.Clamp01(d.speed / 0.05f);
            float amp = (0.12f + 0.95f * Mathf.Clamp01(s / 22f)) * swim;
            float w = amp * Mathf.Sin(phase - s * 0.46f);
            if (d.mode == EnvoySea.Mode.LashWind)
            {
                float k = Mathf.Exp(-(s - d.lashAt) * (s - d.lashAt) / 30f);
                w += k * 2.4f * Mathf.Sin(d.modeTick * 0.3f) * Mathf.Clamp01(d.modeTick / 55f);
            }
            return p + side * w;
        }

        public static void Draw(EnvoySea d)
        {
            Ensure();
            float time = Time.realtimeSinceStartup;
            float dt = Mathf.Clamp(time - lastReal, 0f, 0.1f);
            lastReal = time;
            float rate = Find.TickManager.Paused ? 0f : Mathf.Min(3f, Find.TickManager.TickRateMultiplier);
            phase += dt * rate * (1.1f + 26f * Mathf.Clamp(d.speed, 0f, 0.14f));
            if (phase > 6283f) phase -= 6283f;
            float y = AltitudeLayer.Pawn.AltitudeFor() + 0.34f;
            bool under = Deep.Is(d.map);

            // body
            for (int i = 0; i < N; i++)
            {
                float s = EnvoyArt.Front + EnvoyArt.Total * i / (N - 1);
                Vector3 side;
                Vector3 p = At(d, s, out side);
                float w = EnvoyArt.MeshWidth * 0.5f;
                bv[i * 2] = new Vector3(p.x - side.x * w, y, p.z - side.z * w);
                bv[i * 2 + 1] = new Vector3(p.x + side.x * w, y, p.z + side.z * w);
                float vv = (s - EnvoyArt.Front) / EnvoyArt.Total;
                buv[i * 2] = new Vector2(0f, 1f - vv);
                buv[i * 2 + 1] = new Vector2(1f, 1f - vv);
            }
            bodyMesh.Clear();
            bodyMesh.vertices = bv;
            bodyMesh.uv = buv;
            bodyMesh.triangles = tris;
            bodyMesh.RecalculateBounds();
            bool dying = d.mode == EnvoySea.Mode.Dying;
            float life = dying ? Mathf.Clamp01(1f - d.modeTick / 200f) : 1f;
            // at the surface it is just under the water: a little blue, a little faint
            bodyMat.color = under ? new Color(1f, 1f, 1f, 1f) : new Color(0.86f, 0.94f, 1f, 0.9f);
            if (dying) bodyMat.color = Color.Lerp(new Color(0.55f, 0.58f, 0.62f, bodyMat.color.a), bodyMat.color, life);
            Graphics.DrawMesh(bodyMesh, Matrix4x4.identity, bodyMat, 0);
            // its lights breathe; roused, they quicken with each phase of the fight
            float pulse = d.angry ? 1.7f + 2.2f * (d.phase - 1) : 1.7f;
            glowMat.color = new Color(1f, 1f, 1f, life * Mathf.Clamp01(0.5f + 0.3f * Mathf.Sin(time * pulse) + 0.4f * d.flare + (d.angry ? 0.12f * (d.phase - 1) : 0f)));
            Graphics.DrawMesh(bodyMesh, Matrix4x4.identity, glowMat, 0);

            // the crest: rays lying back along the body, spreading into a crown as it flares
            float flare = d.flare * life;
            for (int r = 0; r < Rays; r++)
            {
                float fan = (r - (Rays - 1) * 0.5f) / ((Rays - 1) * 0.5f);            // -1 .. 1 across the crown
                float len = 7.5f - 2.2f * Mathf.Abs(fan) + 0.8f * Mathf.Sin(r * 2.4f);
                Ray(d, r, 0.25f, 0f, len * (1f - 0.3f * flare), fan * (0.45f + 3.4f * flare), 0.36f, y + 0.004f + r * 0.0002f, time, r * 1.31f);
                Graphics.DrawMesh(rayMesh[r], Matrix4x4.identity, rayMat, 0);
            }
            // the oars
            for (int o = 0; o < 2; o++)
            {
                float sg = o == 0 ? -1f : 1f;
                float row = 0.55f + 0.45f * Mathf.Sin(phase * 0.55f + o * Mathf.PI);
                Ray(d, Rays + o, 3.1f, sg * 0.85f, 9.5f, sg * (0.9f + 2.5f * row + 1.2f * flare), 0.95f, y - 0.002f, time, 4f + o);
                Graphics.DrawMesh(rayMesh[Rays + o], Matrix4x4.identity, oarMat, 0);
            }

            // what it is about to do
            if (d.mode == EnvoySea.Mode.TollWind)
            {
                float k = Mathf.Clamp01(d.modeTick / 100f), rad = d.TollRadius * k;
                ringMat.color = new Color(0.75f, 0.92f, 1f, 0.35f + 0.4f * k);
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(d.head.x, AltitudeLayer.MetaOverlays.AltitudeFor(), d.head.z), Quaternion.identity, new Vector3(rad * 2f, 1f, rad * 2f)), ringMat, 0);
            }
            if (d.angry) Warnings(d, time);
            if (d.mode == EnvoySea.Mode.LashWind)
            {
                Vector3 p, t;
                d.Spine(d.lashAt, out p, out t);
                markMat.color = new Color(1f, 0.5f, 0.35f, (0.25f + 0.2f * Mathf.Sin(time * 12f)) * Mathf.Clamp01(d.modeTick / 15f));
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(p.x, AltitudeLayer.MetaOverlays.AltitudeFor(), p.z), Quaternion.LookRotation(t), new Vector3(7.4f, 1f, 11f + 4f * (d.phase - 1))), markMat, 0);
            }
        }

        // A flat strip on the water from a point, along a bearing.
        static void Strip(Vector3 from, float ang, float length, float width, float y, Material mat)
        {
            Vector3 dir = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang));
            Vector3 mid = from + dir * (length * 0.5f);
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(mid.x, y, mid.z), Quaternion.LookRotation(dir), new Vector3(width, 1f, length)), mat, 0);
        }

        static void Ring(Vector3 at, float radius, float y, float turn, Material mat)
        {
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y, at.z), Quaternion.AngleAxis(turn, Vector3.up), new Vector3(radius * 2f, 1f, radius * 2f)), mat, 0);
        }

        // What the fight marks on the water.
        static void Warnings(EnvoySea d, float time)
        {
            float y = AltitudeLayer.MetaOverlays.AltitudeFor();
            int tick = Find.TickManager.TicksGame;

            // the crest rays: thin lines that thicken and redden until they are thrown
            if (d.mode == EnvoySea.Mode.RayWind)
            {
                float k = Mathf.Clamp01(d.modeTick / (float)d.RayWindTicks);
                aimMat.color = new Color(1f, 0.32f + 0.3f * (1f - k), 0.25f, 0.18f + 0.45f * k + 0.12f * Mathf.Sin(time * 16f) * k);
                for (int i = 0; i < d.rayCount; i++)
                    Strip(d.rayFrom, d.RayBearing(d.rayAng, d.rayCount, i), EnvoySea.RayLength, EnvoySea.RayHalfWidth * 2f * (0.35f + 0.65f * k), y, aimMat);
            }
            int since = tick - d.flashTick;
            if (since >= 0 && since < 16)
            {
                float k = 1f - since / 16f;
                beamMat.color = new Color(1f, 0.55f, 0.45f, k);
                for (int i = 0; i < d.flashCount; i++)
                    Strip(d.flashFrom, d.RayBearing(d.flashAng, d.flashCount, i), EnvoySea.RayLength, EnvoySea.RayHalfWidth * (2.2f + 1.5f * (1f - k)), y + 0.002f, beamMat);
            }

            // the coil: the ring it is closing, brighter as it tightens
            if (d.mode == EnvoySea.Mode.CoilWind)
            {
                float k = Mathf.Clamp01(d.coilTicks / 240f);
                coilMat.color = new Color(1f, 0.45f, 0.3f, 0.25f + 0.5f * k + 0.15f * Mathf.Sin(time * (6f + 14f * k)));
                Ring(d.coilAt, EnvoySea.CrushRadius * (1.12f - 0.12f * k), y, -time * 40f, coilMat);
            }

            // the long toll: the ring grows to where time will stop, and then the stopped water is marked until it starts
            if (d.mode == EnvoySea.Mode.LongTollWind)
            {
                float k = Mathf.Clamp01(d.modeTick / 175f);
                stopMat.color = new Color(0.7f, 0.9f, 1f, 0.3f + 0.45f * k);
                Ring(d.head, EnvoySea.StopRadius * k, y, time * 25f, stopMat);
            }
            else if (d.stopUntil > tick)
            {
                float left = Mathf.Clamp01((d.stopUntil - tick) / 90f);
                stopMat.color = new Color(0.7f, 0.9f, 1f, (0.5f + 0.12f * Mathf.Sin(time * 3f)) * left);
                // the clock face does not turn: time has stopped
                Ring(d.stopAt, EnvoySea.StopRadius, y, 0f, stopMat);
            }

            // the roar
            if (d.mode == EnvoySea.Mode.Roar)
            {
                float k = Mathf.Clamp01(d.modeTick / 85f);
                roarMat.color = new Color(1f, 0.85f, 0.8f, 0.8f * (1f - k));
                Ring(d.head, 4f + 34f * Mathf.Sqrt(k), y, 0f, roarMat);
            }

            // the herring: first the run each school will make, then the school itself, a shoal of silver darts
            bool lane = false, darts = false;
            for (int i = 0; i < d.schoolAge.Count && i < d.schoolPos.Count && i < d.schoolDir.Count; i++)
            {
                Vector3 dir = d.schoolDir[i];
                float ang = Mathf.Atan2(dir.z, dir.x);
                int age = d.schoolAge[i];
                if (age < 0)
                {
                    if (age < -EnvoySea.SchoolWarn) continue;
                    lane = true;
                    Strip(d.schoolPos[i], ang, EnvoySea.SchoolRun, 4.8f, y, laneMat);
                    continue;
                }
                darts = true;
                Vector3 at = d.schoolPos[i];
                Quaternion face = Quaternion.LookRotation(dir);
                Vector3 side = new Vector3(-dir.z, 0f, dir.x);
                for (int k = 0; k < 22; k++)
                {
                    // each fish keeps its own place in the shoal, and weaves a little
                    float a = k * 2.399f + i * 1.7f;
                    float along = Mathf.Sin(a * 1.3f) * 2.6f + Mathf.Sin(time * 5f + a) * 0.25f;
                    float across = Mathf.Cos(a) * 2.0f * (0.4f + 0.6f * Mathf.Abs(Mathf.Sin(a * 0.77f))) + Mathf.Sin(time * 7f + a * 2f) * 0.18f;
                    Vector3 q = at + dir * along + side * across;
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(q.x, y + 0.001f, q.z), face, new Vector3(0.34f, 1f, 1.05f)), dartMat, 0);
                }
            }
            if (lane) laneMat.color = new Color(0.8f, 0.92f, 1f, 0.2f + 0.1f * Mathf.Sin(time * 9f));
            if (darts) dartMat.color = new Color(0.9f, 0.96f, 1f, 0.9f);
        }

        // One ray as a strip: rooted at s0 on the body (off to one side by x0), lying back along it for len, drawn out
        // sideways by spread toward its tip, with a ripple of its own.
        static void Ray(EnvoySea d, int idx, float s0, float x0, float len, float spread, float width, float y, float time, float seed)
        {
            Vector3[] v = rv[idx];
            Vector3 prev = Vector3.zero;
            for (int k = 0; k < RN; k++)
            {
                float f = k / (float)(RN - 1);
                Vector3 side;
                Vector3 p = At(d, s0 + len * f, out side);
                float ripple = Mathf.Sin(phase * 1.3f + time * 0.9f + seed - f * 4.2f) * 0.28f * f;
                p += side * (x0 + spread * Mathf.Pow(f, 0.85f) + ripple);
                Vector3 along = k == 0 ? -side : (p - prev);
                Vector3 across;
                if (k == 0) across = new Vector3(-d.HeadDir.z, 0f, d.HeadDir.x);
                else { along.y = 0f; along.Normalize(); across = new Vector3(along.z, 0f, -along.x); }
                prev = p;
                float w = width * 0.5f;
                v[k * 2] = new Vector3(p.x - across.x * w, y, p.z - across.z * w);
                v[k * 2 + 1] = new Vector3(p.x + across.x * w, y, p.z + across.z * w);
            }
            Mesh m = rayMesh[idx];
            m.Clear();
            m.vertices = v;
            m.uv = ruv;
            m.triangles = rtris;
            m.RecalculateBounds();
        }

        // Its skin, for its carcass (Carcass.cs).
        public static Texture2D CarcassTex()
        {
            Ensure();
            return bodyMat == null ? null : bodyMat.mainTexture as Texture2D;
        }

        static void Ensure()
        {
            if (bodyMat != null) return;
            for (int i = 0; i < N - 1; i++)
            {
                int a = i * 2;
                tris[i * 6] = a; tris[i * 6 + 1] = a + 2; tris[i * 6 + 2] = a + 1;
                tris[i * 6 + 3] = a + 1; tris[i * 6 + 4] = a + 2; tris[i * 6 + 5] = a + 3;
            }
            bodyMesh = new Mesh(); bodyMesh.MarkDynamic();
            ruv = new Vector2[RN * 2];
            // both faces of a ray, so it shows whichever way it has been swept
            rtris = new int[(RN - 1) * 12];
            for (int k = 0; k < RN; k++) { float f = k / (float)(RN - 1); ruv[k * 2] = new Vector2(0f, f); ruv[k * 2 + 1] = new Vector2(1f, f); }
            for (int i = 0; i < RN - 1; i++)
            {
                int a = i * 2, o = i * 12;
                rtris[o] = a; rtris[o + 1] = a + 2; rtris[o + 2] = a + 1;
                rtris[o + 3] = a + 1; rtris[o + 4] = a + 2; rtris[o + 5] = a + 3;
                rtris[o + 6] = a; rtris[o + 7] = a + 1; rtris[o + 8] = a + 2;
                rtris[o + 9] = a + 1; rtris[o + 10] = a + 3; rtris[o + 11] = a + 2;
            }
            for (int r = 0; r < rayMesh.Length; r++) { rayMesh[r] = new Mesh(); rayMesh[r].MarkDynamic(); rv[r] = new Vector3[RN * 2]; }
            if (artThread != null) { artThread.Join(); artThread = null; }
            if (skin == null)
            {
                if (artError != null) Log.Warning("[Open Seas] painting the King of Herrings in the background failed (" + artError.Message + "): painting it now.");
                skin = EnvoyArt.Skin();
            }
            bodyMat = Deep.MakeMat(Tex(skin.body), ShaderDatabase.Transparent, 3060);
            glowMat = Deep.MakeMat(Tex(skin.glow), ShaderDatabase.MoteGlow, 3061);
            rayMat = Deep.MakeMat(Tex(skin.ray), ShaderDatabase.Transparent, 3062);
            oarMat = Deep.MakeMat(Tex(skin.oar), ShaderDatabase.Transparent, 3059);
            skin = null;
            ringMat = Deep.MakeMat(RingTex(), ShaderDatabase.MoteGlow, 3400);
            markMat = Deep.MakeMat(MarkTex(), ShaderDatabase.Transparent, 3400);
            aimMat = Deep.MakeMat(BeamTex(), ShaderDatabase.Transparent, 3401);
            beamMat = Deep.MakeMat(BeamTex(), ShaderDatabase.MoteGlow, 3402);
            coilMat = Deep.MakeMat(RingTex(), ShaderDatabase.MoteGlow, 3403);
            stopMat = Deep.MakeMat(RingTex(), ShaderDatabase.MoteGlow, 3404);
            roarMat = Deep.MakeMat(RingTex(), ShaderDatabase.MoteGlow, 3405);
            laneMat = Deep.MakeMat(MarkTex(), ShaderDatabase.Transparent, 3406);
            dartMat = Deep.MakeMat(DartTex(), ShaderDatabase.Transparent, 3407);
        }

        // A ray: bright down the middle, soft at the sides, thinning to nothing at the far end.
        static Texture2D BeamTex()
        {
            const int W0 = 32, H0 = 128;
            var px = new Color32[W0 * H0];
            for (int yy = 0; yy < H0; yy++)
                for (int xx = 0; xx < W0; xx++)
                {
                    float u = Mathf.Abs((xx + 0.5f) / W0 * 2f - 1f), v = (yy + 0.5f) / H0;
                    float a = Mathf.Clamp01((1f - u) * 1.6f) * Mathf.Clamp01((1f - v) * 5f) * Mathf.Clamp01(v * 30f);
                    a = a * (0.55f + 0.45f * Mathf.Clamp01(1f - u * 3f));
                    px[yy * W0 + xx] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255f));
                }
            return Deep.MakeTex(px, W0, H0);
        }

        // One herring from above: a sliver, pointed at both ends, with a darker back.
        static Texture2D DartTex()
        {
            const int W0 = 16, H0 = 48;
            var px = new Color32[W0 * H0];
            for (int yy = 0; yy < H0; yy++)
                for (int xx = 0; xx < W0; xx++)
                {
                    float u = Mathf.Abs((xx + 0.5f) / W0 * 2f - 1f), v = (yy + 0.5f) / H0;
                    float wide = Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI) * (0.55f + 0.45f * v);
                    float a = Mathf.Clamp01((wide - u) * 5f);
                    float shade = 0.62f + 0.38f * u / Mathf.Max(0.05f, wide);
                    byte g = (byte)(Mathf.Clamp01(shade) * 255f);
                    px[yy * W0 + xx] = new Color32((byte)(g * 0.86f), (byte)(g * 0.93f), g, (byte)(a * 255f));
                }
            return Deep.MakeTex(px, W0, H0);
        }

        static Texture2D Tex(FeederTex f)
        {
            var px = new Color32[f.W * f.H];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(f.Px[i * 4], f.Px[i * 4 + 1], f.Px[i * 4 + 2], f.Px[i * 4 + 3]);
            return Deep.MakeTex(px, f.W, f.H);
        }

        static Texture2D RingTex()
        {
            const int S0 = 256;
            var px = new Color32[S0 * S0];
            for (int yy = 0; yy < S0; yy++)
                for (int xx = 0; xx < S0; xx++)
                {
                    float dx = (xx + 0.5f) / S0 * 2f - 1f, dy = (yy + 0.5f) / S0 * 2f - 1f, dd = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Exp(-(dd - 0.94f) * (dd - 0.94f) / 0.0012f) + (dd < 0.94f ? 0.1f * dd : 0f);
                    // the hours of a clock face, faintly
                    float ang = Mathf.Atan2(dy, dx);
                    float tick = Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 6f)), 60f) * (dd > 0.78f && dd < 0.92f ? 0.7f : 0f);
                    px[yy * S0 + xx] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a + tick) * 255f));
                }
            return Deep.MakeTex(px, S0, S0);
        }

        static Texture2D MarkTex()
        {
            const int S0 = 64;
            var px = new Color32[S0 * S0];
            for (int yy = 0; yy < S0; yy++)
                for (int xx = 0; xx < S0; xx++)
                {
                    float dx = Mathf.Abs((xx + 0.5f) / S0 * 2f - 1f), dy = Mathf.Abs((yy + 0.5f) / S0 * 2f - 1f);
                    float a = Mathf.Clamp01((1f - dx) * 4f) * Mathf.Clamp01((1f - dy) * 4f) * (0.5f + 0.5f * Mathf.Max(dx, dy));
                    px[yy * S0 + xx] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            return Deep.MakeTex(px, S0, S0);
        }
    }
}
