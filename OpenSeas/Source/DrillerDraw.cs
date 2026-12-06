// How the Driller is drawn (DrillerArt paints it). The body is a ribbon along the way its head went, swinging harder
// toward the tail the faster it swims; the saw is a stiff blade out ahead of it that it works from side to side, with
// a strip of teeth down each edge that runs like the chain of a saw (out along one edge, back along the other), faster
// the harder the saw is run, and a blur of them when it is flat out. Its eyes and the pores down its hide glow.
// Before it comes, and before each charge, the line it will take is laid across the map.
//
// It is old, and it moves like it. The chain of teeth does not run smooth: it grinds, catches for an instant and
// jumps on, worse the slower the saw is turning. Its gills flutter, unevenly, harder when it has been working. One eye
// is cloudy and barely lit. And as it swims it sheds: flakes of crust and puffs of the silt dried into it come off
// its flanks and fall behind (drawn here, as specks, and nothing to the game).
using System;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    [StaticConstructorOnStartup]
    public static class DrillerDraw
    {
        const int N = 72, TN = 9;
        static System.Threading.Thread artThread;
        static DrillerSkin skin;
        static Exception artError;
        static Material bodyMat, glowMat, sawMat, teethMatA, teethMatB, blurMat, eyeMat, pathMat, gillMat, speckMat, puffMat;
        static Mesh bodyMesh, teethL, teethR;
        static readonly Vector3[] bv = new Vector3[N * 2];
        static readonly Vector2[] buv = new Vector2[N * 2];
        static readonly Color32[] bcol = new Color32[N * 2];
        static readonly int[] tris = new int[(N - 1) * 6];
        static float run;                 // where along the saw the teeth are
        static float lastReal;
        // what it sheds: a small pool of specks, used round and round
        const int Specks = 56;
        static readonly Vector3[] spPos = new Vector3[Specks], spVel = new Vector3[Specks];
        static readonly float[] spBorn = new float[Specks], spLife = new float[Specks], spSize = new float[Specks];
        static readonly bool[] spPuff = new bool[Specks];
        static int spNext;
        static float shedDue;

        static DrillerDraw()
        {
            artThread = new System.Threading.Thread(PaintArt);
            artThread.IsBackground = true;
            artThread.Priority = System.Threading.ThreadPriority.BelowNormal;
            artThread.Start();
        }

        static void PaintArt()
        {
            try { skin = DrillerArt.Skin(); }
            catch (Exception e) { artError = e; }
        }

        public static void Draw(DrillerSea d)
        {
            Ensure();
            float time = Time.realtimeSinceStartup;
            float dt = Mathf.Clamp(time - lastReal, 0f, 0.1f);
            lastReal = time;
            float rate = Find.TickManager.Paused ? 0f : Mathf.Min(3f, Find.TickManager.TickRateMultiplier);
            // the chain grinds: it runs in surges, and now and then catches dead for a moment and jumps on. Flat out it
            // is smoother, there being no time for it to stick.
            float rough = 1f - 0.75f * Mathf.Clamp01((d.saw - 0.5f) * 2f);
            float surge = 1f + rough * (0.9f * Mathf.Pow(0.5f + 0.5f * Mathf.Sin(time * 17f), 3f) - 0.45f);
            float beat = time * 2.3f, frac = beat - Mathf.Floor(beat);
            bool stuck = Hash(Mathf.Floor(beat)) < 0.3f * rough && frac < 0.22f;
            bool jump = Hash(Mathf.Floor(beat)) < 0.3f * rough && frac >= 0.22f && frac < 0.3f;
            run += dt * rate * (0.4f + 9f * d.saw) * (stuck ? 0.03f : jump ? 3.4f : surge);
            if (run > 1000f) run -= 1000f;
            float y = AltitudeLayer.Pawn.AltitudeFor() + 0.36f;

            // the line it will take
            if (d.mode == DrillerSea.Mode.Warn)
            {
                Vector3 dir = d.HeadDir;
                float len = (d.goal - d.head).magnitude;
                float k = Mathf.Clamp01(d.modeTick / 60f);
                pathMat.color = new Color(1f, 0.74f, 0.3f, (0.22f + 0.16f * Mathf.Sin(time * 6f)) * k);
                Quad(pathMat, d.head + dir * (len * 0.5f) + new Vector3(0f, AltitudeLayer.MetaOverlays.AltitudeFor(), 0f), dir, 8.4f, len);
                return;                                   // it is still in the rock
            }
            if (d.mode == DrillerSea.Mode.Aim)
            {
                Vector3 dir = d.chargeDir;
                float len = d.chargeLeft + DrillerSea.SawLen;
                pathMat.color = new Color(1f, 0.45f, 0.2f, (0.3f + 0.25f * Mathf.Sin(time * 11f)) * Mathf.Clamp01(d.modeTick / 20f));
                Quad(pathMat, d.head + dir * (len * 0.5f) + new Vector3(0f, AltitudeLayer.MetaOverlays.AltitudeFor(), 0f), dir, 6.6f, len);
            }

            // body
            float swim = Mathf.Clamp01(d.speed / 0.12f);
            for (int i = 0; i < N; i++)
            {
                float s = DrillerArt.Total * i / (N - 1);
                Vector3 p, t;
                d.Spine(s, out p, out t);
                Vector3 side = new Vector3(-t.z, 0f, t.x);
                p += side * Sway(s, time, swim, rate);
                float w = DrillerArt.MeshWidth * 0.5f;
                bv[i * 2] = new Vector3(p.x - side.x * w, y, p.z - side.z * w);
                bv[i * 2 + 1] = new Vector3(p.x + side.x * w, y, p.z + side.z * w);
                float vv = s / DrillerArt.Total;
                buv[i * 2] = new Vector2(0f, 1f - vv);
                buv[i * 2 + 1] = new Vector2(1f, 1f - vv);
                bcol[i * 2] = bcol[i * 2 + 1] = new Color32(255, 255, 255, 255);
            }
            bodyMesh.Clear();
            bodyMesh.vertices = bv;
            bodyMesh.uv = buv;
            bodyMesh.colors32 = bcol;
            bodyMesh.triangles = tris;
            bodyMesh.RecalculateBounds();
            Graphics.DrawMesh(bodyMesh, Matrix4x4.identity, bodyMat, 0);
            bool dying = d.mode == DrillerSea.Mode.Dying;
            float glow = dying ? Mathf.Clamp01(1f - d.modeTick / 200f) * 0.6f : 0.55f + 0.3f * d.saw + 0.15f * Mathf.Sin(time * 2.3f);
            glowMat.color = new Color(1f, 1f, 1f, Mathf.Clamp01(glow));
            Graphics.DrawMesh(bodyMesh, Matrix4x4.identity, glowMat, 0);

            // the gills: five dark slits to a side that open and shut, each a little behind the one before, the two sides
            // not quite together, with a hitch in it
            if (!dying)
            {
                float work = 0.35f + 0.65f * Mathf.Max(swim, d.saw);
                for (int sideI = -1; sideI <= 1; sideI += 2)
                    for (int g = 0; g < 5; g++)
                    {
                        float gs = 4.61f + g * 0.34f;
                        Vector3 gp, gt;
                        d.Spine(gs, out gp, out gt);
                        Vector3 gside = new Vector3(-gt.z, 0f, gt.x);
                        gp += gside * Sway(gs, time, swim, rate);
                        float phase = time * (3.2f + 5.5f * work) * (rate > 0f ? 1f : 0f) - g * 0.8f + (sideI > 0 ? 0.6f : 0f);
                        float open = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(phase), 2f) * (0.75f + 0.25f * Mathf.Sin(phase * 0.37f + g));
                        gillMat.color = new Color(1f, 1f, 1f, 0.35f + 0.6f * open);
                        float hx = DrillerArt.WidthAt(gs) * 0.5f - 0.63f;
                        Vector3 slit = (gside * sideI * 0.63f + gt * 0.22f).normalized;
                        Quad(gillMat, gp + gside * (sideI * hx) + new Vector3(0f, y + 0.003f, 0f), slit, 0.1f + 0.24f * open * work, 0.78f);
                    }
            }

            // what it sheds
            Shed(d, time, dt, rate, swim, y);

            // the saw: stiff, shaking with its own running, and rattling loose when it catches
            Vector3 sd = d.SawDir;
            float shake = (d.saw * 0.05f * Mathf.Sin(time * 61f) + (stuck ? 0.05f * Mathf.Sin(time * 140f) : 0f)) * (rate > 0f ? 1f : 0f);
            Vector3 ss = new Vector3(-sd.z, 0f, sd.x);
            Vector3 root = d.head + ss * shake + new Vector3(0f, y + 0.004f, 0f);
            float mid = -(DrillerArt.SawFrom + DrillerArt.SawTo) * 0.5f;
            Quad(sawMat, root + sd * mid, sd, DrillerArt.SawMesh, DrillerArt.SawTo - DrillerArt.SawFrom);
            Matrix4x4 m = Matrix4x4.TRS(root + new Vector3(0f, 0.002f, 0f), Quaternion.LookRotation(sd), Vector3.one);
            float along = (run / DrillerArt.TeethPeriod) % 1f;
            teethMatA.mainTextureOffset = new Vector2(0f, along);
            teethMatB.mainTextureOffset = new Vector2(0f, 1f - along);
            Graphics.DrawMesh(teethL, m, teethMatA, 0);
            Graphics.DrawMesh(teethR, m, teethMatB, 0);
            if (d.saw > 0.55f)
            {
                // flat out, the teeth are a blur as well
                blurMat.color = new Color(1f, 0.93f, 0.8f, Mathf.Clamp01((d.saw - 0.55f) * 1.5f) * 0.55f);
                blurMat.mainTextureOffset = new Vector2(0f, (run * 2.7f) % 1f);
                Graphics.DrawMesh(teethL, m, blurMat, 0);
                Graphics.DrawMesh(teethR, m, blurMat, 0);
            }

            // eyes
            if (!dying)
            {
                Vector3 ep, et;
                d.Spine(DrillerArt.EyeS, out ep, out et);
                Vector3 es = new Vector3(-et.z, 0f, et.x) * DrillerArt.EyeX;
                float pulse = 0.8f + 0.2f * Mathf.Sin(time * 3.3f);
                Color ec = d.angry ? new Color(1f, 0.3f, 0.12f, 0.85f * pulse) : new Color(1f, 0.72f, 0.25f, 0.6f * pulse);
                eyeMat.color = ec;
                float size = d.angry ? 1.5f : 1.1f;
                // one eye is cloudy: a dim, pale light where the other burns
                float good = -DrillerArt.CloudyEye;
                Quad(eyeMat, ep + es * good + new Vector3(0f, y + 0.008f, 0f), et, size, size);
                eyeMat.color = new Color(0.75f, 0.85f, 0.9f, 0.16f + 0.05f * Mathf.Sin(time * 1.1f));
                Quad(eyeMat, ep - es * good + new Vector3(0f, y + 0.008f, 0f), et, size * 0.8f, size * 0.8f);
            }
        }

        // How far the body is swung to the side at s cells back.
        static float Sway(float s, float time, float swim, float rate)
        {
            return Mathf.Sin(time * (1.6f + 3.4f * swim) * (rate > 0f ? 1f : 0f) - s * 0.4f) * (0.2f + 0.75f * swim) * Mathf.Pow(Mathf.Clamp01((s - 6f) / 20f), 1.4f) * 1.6f;
        }

        static float Hash(float n)
        {
            float v = Mathf.Sin(n * 127.1f + 3.7f) * 43758.547f;
            return v - Mathf.Floor(v);
        }

        // Flakes and silt coming off it: more the faster it swims and the harder the saw shakes it. They drift out from
        // its flanks, slow and fade. Unity's own random numbers, so the game's are left alone.
        static void Shed(DrillerSea d, float time, float dt, float rate, float swim, float y)
        {
            if (rate > 0f && d.mode != DrillerSea.Mode.Dying)
            {
                float per = (0.6f + 7f * swim + 5f * d.saw) * rate;            // specks a second
                shedDue += dt * per;
                int made = 0;
                while (shedDue >= 1f && made < 4)
                {
                    shedDue -= 1f; made++;
                    float s = UnityEngine.Random.Range(1.5f, DrillerArt.BodyLength - 1f);
                    Vector3 p, t;
                    d.Spine(s, out p, out t);
                    Vector3 side = new Vector3(-t.z, 0f, t.x);
                    float sgn = UnityEngine.Random.value < 0.5f ? -1f : 1f;
                    float out0 = DrillerArt.WidthAt(s) * 0.5f * UnityEngine.Random.Range(0.55f, 1f);
                    int k = spNext; spNext = (spNext + 1) % Specks;
                    spPuff[k] = UnityEngine.Random.value < 0.35f;
                    spPos[k] = p + side * (sgn * out0 + Sway(s, time, swim, rate));
                    spVel[k] = side * (sgn * UnityEngine.Random.Range(0.25f, 0.9f)) - t * UnityEngine.Random.Range(0.1f, 0.6f);
                    spBorn[k] = time;
                    spLife[k] = spPuff[k] ? UnityEngine.Random.Range(1.6f, 2.8f) : UnityEngine.Random.Range(0.9f, 1.8f);
                    spSize[k] = spPuff[k] ? UnityEngine.Random.Range(0.7f, 1.5f) : UnityEngine.Random.Range(0.12f, 0.3f);
                }
                if (shedDue > 4f) shedDue = 0f;
            }
            for (int k = 0; k < Specks; k++)
            {
                if (spLife[k] <= 0f) continue;
                float age = (time - spBorn[k]) / spLife[k];
                if (age >= 1f || age < 0f) { spLife[k] = 0f; continue; }
                if (rate > 0f) { spPos[k] += spVel[k] * dt * rate; spVel[k] *= 1f - Mathf.Clamp01(dt * 1.4f); }
                float a = Mathf.Clamp01(age * 8f) * (1f - age);
                Vector3 at = new Vector3(spPos[k].x, y - 0.004f, spPos[k].z);
                if (spPuff[k])
                {
                    puffMat.color = new Color(0.62f, 0.55f, 0.42f, 0.34f * a);
                    float size = spSize[k] * (0.6f + 1.2f * age);
                    Quad(puffMat, at, Vector3.forward, size, size);
                }
                else
                {
                    speckMat.color = new Color(0.72f, 0.69f, 0.6f, 0.9f * a);
                    Vector3 turn = new Vector3(Mathf.Cos(spBorn[k] * 9f + age * 5f), 0f, Mathf.Sin(spBorn[k] * 9f + age * 5f));
                    Quad(speckMat, at, turn, spSize[k], spSize[k] * 0.7f);
                }
            }
        }

        static void Quad(Material m, Vector3 pos, Vector3 forward, float across, float along)
        {
            forward.y = 0f;
            if (forward.sqrMagnitude < 1e-6f) forward = Vector3.forward;
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos, Quaternion.LookRotation(forward), new Vector3(across, 1f, along)), m, 0);
        }

        // Its skin, or its saw, for its carcass (Carcass.cs).
        public static Texture2D CarcassTex(bool saw)
        {
            Ensure();
            Material m = saw ? sawMat : bodyMat;
            return m == null ? null : m.mainTexture as Texture2D;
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
            if (artThread != null) { artThread.Join(); artThread = null; }
            if (skin == null)
            {
                if (artError != null) Log.Warning("[Open Seas] painting the Driller in the background failed (" + artError.Message + "): painting it now.");
                skin = DrillerArt.Skin();
            }
            bodyMat = Deep.MakeMat(Tex(skin.body, false), ShaderDatabase.Transparent, 3060);
            glowMat = Deep.MakeMat(Tex(skin.glow, false), ShaderDatabase.MoteGlow, 3061);
            sawMat = Deep.MakeMat(Tex(skin.saw, false), ShaderDatabase.Transparent, 3062);
            Texture2D teeth = Tex(skin.teeth, true);
            teethMatA = Deep.MakeMat(teeth, ShaderDatabase.Transparent, 3063);
            teethMatB = Deep.MakeMat(teeth, ShaderDatabase.Transparent, 3063);
            blurMat = Deep.MakeMat(BlurTex(), ShaderDatabase.MoteGlow, 3064);
            blurMat.mainTextureScale = new Vector2(1f, DrillerArt.TeethPeriod);       // the edges' v runs one to a period
            gillMat = Deep.MakeMat(GillTex(), ShaderDatabase.Transparent, 3066);
            speckMat = Deep.MakeMat(SpeckTex(), ShaderDatabase.Transparent, 3058);
            puffMat = Deep.MakeMat(GlowTex(), ShaderDatabase.Transparent, 3057);
            eyeMat = Deep.MakeMat(GlowTex(), ShaderDatabase.MoteGlow, 3070);
            pathMat = Deep.MakeMat(PathTex(), ShaderDatabase.Transparent, 3400);
            skin = null;
            teethL = TeethMesh(-1f);
            teethR = TeethMesh(1f);
        }

        // One edge of the saw, in the saw's own space (z out along it from the head, x across).
        static Mesh TeethMesh(float side)
        {
            var v = new Vector3[TN * 2];
            var uv = new Vector2[TN * 2];
            var tr = new int[(TN - 1) * 6];
            float from = 0.25f, to = DrillerArt.SawLen - 0.35f;
            for (int i = 0; i < TN; i++)
            {
                float z = Mathf.Lerp(from, to, i / (float)(TN - 1));
                float half = DrillerArt.BladeHalf(-z) - 0.06f;
                v[i * 2] = new Vector3(side * half, 0f, z);
                v[i * 2 + 1] = new Vector3(side * (half + DrillerArt.TeethOut), 0f, z);
                uv[i * 2] = new Vector2(0f, z / DrillerArt.TeethPeriod);
                uv[i * 2 + 1] = new Vector2(1f, z / DrillerArt.TeethPeriod);
            }
            for (int i = 0; i < TN - 1; i++)
            {
                int a = i * 2;
                if (side > 0f)
                {
                    tr[i * 6] = a; tr[i * 6 + 1] = a + 2; tr[i * 6 + 2] = a + 1;
                    tr[i * 6 + 3] = a + 1; tr[i * 6 + 4] = a + 2; tr[i * 6 + 5] = a + 3;
                }
                else
                {
                    tr[i * 6] = a; tr[i * 6 + 1] = a + 1; tr[i * 6 + 2] = a + 2;
                    tr[i * 6 + 3] = a + 1; tr[i * 6 + 4] = a + 3; tr[i * 6 + 5] = a + 2;
                }
            }
            var mesh = new Mesh();
            mesh.vertices = v;
            mesh.uv = uv;
            mesh.triangles = tr;
            mesh.RecalculateBounds();
            return mesh;
        }

        static Texture2D Tex(FeederTex f, bool repeat)
        {
            var px = new Color32[f.W * f.H];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(f.Px[i * 4], f.Px[i * 4 + 1], f.Px[i * 4 + 2], f.Px[i * 4 + 3]);
            Texture2D t = Deep.MakeTex(px, f.W, f.H);
            if (repeat) t.wrapMode = TextureWrapMode.Repeat;
            return t;
        }

        static Texture2D BlurTex()
        {
            const int W = 32, H = 32;
            var px = new Color32[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = (x + 0.5f) / W;
                    float a = Mathf.Clamp01(u * 5f) * Mathf.Clamp01((1f - u) * 1.6f) * (0.55f + 0.45f * Mathf.Sin((y + 0.5f) / H * Mathf.PI * 4f));
                    px[y * W + x] = new Color32(255, 240, 215, (byte)(Mathf.Clamp01(a) * 255f));
                }
            Texture2D t = Deep.MakeTex(px, W, H);
            t.wrapMode = TextureWrapMode.Repeat;
            return t;
        }

        // A gill slit: a dark spindle, soft at the sides, with a thread of red down the middle of it.
        static Texture2D GillTex()
        {
            const int W = 32, H = 64;
            var px = new Color32[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = Mathf.Abs((x + 0.5f) / W * 2f - 1f), v = Mathf.Abs((y + 0.5f) / H * 2f - 1f);
                    float half = Mathf.Sqrt(Mathf.Max(0f, 1f - v * v));
                    float a = Mathf.Clamp01((half - u) * 2.2f);
                    float red = Mathf.Clamp01(1f - u * 3.5f) * 0.55f;
                    px[y * W + x] = new Color32((byte)(18 + 150 * red), (byte)(14 + 20 * red), (byte)(16 + 20 * red), (byte)(a * 255f));
                }
            return Deep.MakeTex(px, W, H);
        }

        // A flake of crust: a small ragged chip.
        static Texture2D SpeckTex()
        {
            const int S0 = 16;
            var px = new Color32[S0 * S0];
            for (int y = 0; y < S0; y++)
                for (int x = 0; x < S0; x++)
                {
                    float dx = x / (float)(S0 - 1) * 2f - 1f, dy = y / (float)(S0 - 1) * 2f - 1f;
                    float r = Mathf.Abs(dx) * 0.9f + Mathf.Abs(dy) * 1.1f + 0.25f * Hash(x * 7f + y * 13f);
                    float a = Mathf.Clamp01((1f - r) * 4f);
                    px[y * S0 + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            return Deep.MakeTex(px, S0, S0);
        }

        static Texture2D GlowTex()
        {
            const int S0 = 64;
            var px = new Color32[S0 * S0];
            for (int y = 0; y < S0; y++)
                for (int x = 0; x < S0; x++)
                {
                    float dx = x / (float)(S0 - 1) * 2f - 1f, dy = y / (float)(S0 - 1) * 2f - 1f;
                    float a = Mathf.Clamp01(Mathf.Exp(-(dx * dx + dy * dy) * 6f) * 1.2f);
                    px[y * S0 + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            return Deep.MakeTex(px, S0, S0);
        }

        // A band with soft sides and chevrons running down it, the way it will go.
        static Texture2D PathTex()
        {
            const int W = 64, H = 256;
            var px = new Color32[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = Mathf.Abs((x + 0.5f) / W * 2f - 1f), v = (y + 0.5f) / H;
                    float edge = Mathf.Clamp01((1f - u) * 5f) * (0.35f + 0.65f * Mathf.Clamp01((u - 0.7f) * 4f));
                    float chev = 0.5f + 0.5f * Mathf.Sin((v * 24f - u * 2.2f) * Mathf.PI * 2f);
                    float a = Mathf.Clamp01((1f - u) * 5f) * (0.3f + 0.25f * chev) + edge * 0.5f;
                    a *= Mathf.Clamp01(v * 30f) * Mathf.Clamp01((1f - v) * 30f);
                    px[y * W + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255f));
                }
            return Deep.MakeTex(px, W, H);
        }
    }
}
