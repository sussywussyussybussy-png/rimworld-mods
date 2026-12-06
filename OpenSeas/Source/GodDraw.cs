// God, drawn. Everything GodPaint painted (in nominal cells, for a map 200 wide) is laid out here scaled by the
// arena's width, so he is exactly as wide as the map: the shell behind, the suit across the whole top border, the
// head, and an arm down each side border, half on the map and half off it. The arms are ribbons from shoulder to
// wrist through an elbow; a lifted hand is drawn larger and further up the screen, over a shadow where it will land.
// The third phase's body (shell, neck, head, limbs, tail) is put together from the same paintings.
// Also here: what marks the ground before a blow, the shocks after it, the wind, and the great dial of his watch.
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class GodDraw
    {
        const int Steps = 10, ArmN = 28;
        static volatile int state;              // 0 nothing, 1 painting, 2 painted, 3 ready, -1 failed
        static string failure;
        static FeederTex tShell, tTorso, tSleeve, tOpen, tFist, tWatch, tFlesh, tTail, tDisc, tMark, tRing, tStreak, tLane, tScrap, tDial;
        static readonly FeederTex[] tHead = new FeederTex[5];
        static Material[] mShell, mTorso, mSleeve, mOpen, mFist, mWatch, mFlesh, mTail, mShadow, mMark, mRing, mGold, mStreak, mLane, mScrap, mDial, mCone;
        static readonly Material[][] mHead = new Material[5][];
        static Material needle, strap;
        static readonly Mesh[] armMesh = new Mesh[8];
        static readonly Vector3[] av = new Vector3[(ArmN + 1) * 2];
        static readonly Vector2[] auv = new Vector2[(ArmN + 1) * 2];
        static int[] atris;
        static Mesh coneMesh;
        static int shownFace, prevFace;
        static float faceAt;

        public static void Prepare()
        {
            if (state != 0) return;
            state = 1;
            var t = new Thread(Paint);
            t.IsBackground = true;
            t.Start();
        }

        static void Paint()
        {
            try
            {
                tShell = GodPaint.Shell(); tTorso = GodPaint.Torso(); tSleeve = GodPaint.Sleeve();
                tOpen = GodPaint.Hand(false); tFist = GodPaint.Hand(true); tWatch = GodPaint.Watch();
                GodFace[] faces = { GodPaint.Calm, GodPaint.Stern, GodPaint.Speaking, GodPaint.Wrath, GodPaint.Mad };
                for (int i = 0; i < 5; i++) tHead[i] = GodPaint.Head(faces[i]);
                tFlesh = GodPaint.Flesh(); tTail = GodPaint.TailFin();
                tDisc = GodPaint.Disc(); tMark = GodPaint.Mark(); tRing = GodPaint.Ring(); tStreak = GodPaint.Streak();
                tLane = GodPaint.Lane(); tScrap = GodPaint.Scrap(); tDial = GodPaint.Dial();
                state = 2;
            }
            catch (Exception e) { failure = e.ToString(); state = -1; }
        }

        static Texture2D Tex(FeederTex f)
        {
            var px = new Color32[f.W * f.H];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(f.Px[i * 4], f.Px[i * 4 + 1], f.Px[i * 4 + 2], f.Px[i * 4 + 3]);
            var t = new Texture2D(f.W, f.H, TextureFormat.RGBA32, true);
            t.SetPixels32(px);
            t.wrapMode = TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Trilinear;
            t.Apply(true, false);
            return t;
        }

        static Material[] Set(FeederTex f, Color c, int queue, Shader s)
        {
            Texture2D t = Tex(f);
            var r = new Material[Steps];
            for (int i = 0; i < Steps; i++)
            {
                r[i] = new Material(s);
                r[i].mainTexture = t;
                r[i].renderQueue = queue;
                r[i].color = new Color(c.r, c.g, c.b, c.a * (i + 1) / (float)Steps);
            }
            return r;
        }

        static Material Step(Material[] set, float a)
        {
            if (set == null) return null;
            int i = Mathf.Clamp(Mathf.RoundToInt(a * Steps) - 1, -1, Steps - 1);
            return i < 0 ? null : set[i];
        }

        static void Build()
        {
            Shader lit = ShaderDatabase.Transparent, glow = ShaderDatabase.TransparentPostLight;
            mShadow = Set(tDisc, new Color(0f, 0f, 0f, 0.6f), 3040, lit);
            mMark = Set(tMark, new Color(1f, 0.16f, 0.1f, 1f), 3041, glow);
            mLane = Set(tLane, new Color(1f, 0.2f, 0.1f, 1f), 3041, glow);
            mCone = Set(tLane, new Color(0.75f, 0.9f, 1f, 1f), 3041, glow);
            mRing = Set(tRing, new Color(1f, 1f, 1f, 1f), 3042, glow);
            mGold = Set(tRing, new Color(1f, 0.82f, 0.3f, 1f), 3043, glow);
            mTail = Set(tTail, Color.white, 3058, lit);
            mFlesh = Set(tFlesh, Color.white, 3059, lit);
            mShell = Set(tShell, Color.white, 3060, lit);
            mTorso = Set(tTorso, Color.white, 3062, lit);
            mSleeve = Set(tSleeve, Color.white, 3064, lit);
            for (int i = 0; i < 5; i++) mHead[i] = Set(tHead[i], Color.white, 3066, lit);
            mOpen = Set(tOpen, Color.white, 3068, lit);
            mFist = Set(tFist, Color.white, 3068, lit);
            mWatch = Set(tWatch, Color.white, 3069, lit);
            mScrap = Set(tScrap, Color.white, 3070, lit);
            mStreak = Set(tStreak, new Color(0.9f, 0.97f, 1f, 0.8f), 3071, glow);
            mDial = Set(tDial, Color.white, 3072, glow);
            needle = new Material(glow);
            needle.mainTexture = BaseContent.WhiteTex;
            needle.color = new Color(0.07f, 0.05f, 0.05f, 1f);
            needle.renderQueue = 3073;
            strap = new Material(ShaderDatabase.Transparent);
            strap.mainTexture = BaseContent.WhiteTex;
            strap.color = new Color(0.24f, 0.13f, 0.08f, 1f);
            strap.renderQueue = 3071;
            atris = new int[ArmN * 12];
            for (int i = 0; i < ArmN; i++)
            {
                int a = i * 2, o = i * 12;
                atris[o] = a; atris[o + 1] = a + 2; atris[o + 2] = a + 1; atris[o + 3] = a + 1; atris[o + 4] = a + 2; atris[o + 5] = a + 3;
                atris[o + 6] = a; atris[o + 7] = a + 1; atris[o + 8] = a + 2; atris[o + 9] = a + 1; atris[o + 10] = a + 3; atris[o + 11] = a + 2;
            }
            for (int i = 0; i < armMesh.Length; i++) { armMesh[i] = new Mesh(); armMesh[i].MarkDynamic(); }
            coneMesh = new Mesh(); coneMesh.MarkDynamic();
            // free the raw paintings
            tShell = tTorso = tSleeve = tOpen = tFist = tWatch = tFlesh = tTail = tDisc = tMark = tRing = tStreak = tLane = tScrap = tDial = null;
            for (int i = 0; i < 5; i++) tHead[i] = null;
            state = 3;
        }

        // ------------------------------------------------------------------ pieces
        static float baseY;

        // A painting laid flat: `dir` is where the bottom of the picture points.
        static void Quad(Material[] set, float alpha, Vector3 centre, Vector3 dir, float w, float h, bool mirror, float y)
        {
            Material m = Step(set, alpha);
            if (m == null || w <= 0.01f || h <= 0.01f) return;
            dir.y = 0f;
            Quaternion q = dir.sqrMagnitude < 0.0001f ? Quaternion.identity : Quaternion.LookRotation(-dir.normalized, Vector3.up);
            centre.y = baseY + y;
            Graphics.DrawMesh(mirror ? MeshPool.plane10Flip : MeshPool.plane10, Matrix4x4.TRS(centre, q, new Vector3(w, 1f, h)), m, 0);
        }

        static readonly Vector3 South = new Vector3(0f, 0f, -1f);

        // A part painted for the bust, in nominal cells from the top border.
        static void Part(GodSea g, Material[] set, float alpha, float[] rect, float lean, float y)
        {
            float k = g.K;
            Quad(set, alpha, g.D(rect[0] + rect[2] * 0.5f, lean + rect[1] + rect[3] * 0.5f), South, rect[2] * k, rect[3] * k, false, y);
        }

        // A ribbon from a to c through the bend b; the top of the picture is at a. Gives back where it ends and which way.
        static void Ribbon(int slot, Material[] set, float alpha, Vector3 a, Vector3 b, Vector3 c, float w0, float w1, float y, out Vector3 end, out Vector3 endDir)
        {
            end = c; endDir = (c - b); endDir.y = 0f;
            if (endDir.sqrMagnitude < 0.0001f) endDir = South; else endDir.Normalize();
            Material m = Step(set, alpha);
            if (m == null) return;
            for (int i = 0; i <= ArmN; i++)
            {
                float f = i / (float)ArmN, u = 1f - f;
                Vector3 p = a * (u * u) + b * (2f * u * f) + c * (f * f);
                Vector3 d = (b - a) * (2f * u) + (c - b) * (2f * f);
                d.y = 0f;
                if (d.sqrMagnitude < 0.0001f) d = South; else d.Normalize();
                Vector3 r = new Vector3(d.z, 0f, -d.x) * (Mathf.Lerp(w0, w1, f) * 0.5f);
                p.y = baseY + y;
                av[i * 2] = p - r; av[i * 2 + 1] = p + r;
                auv[i * 2] = new Vector2(0f, 1f - f); auv[i * 2 + 1] = new Vector2(1f, 1f - f);
            }
            Mesh mesh = armMesh[slot];
            mesh.Clear();
            mesh.vertices = av;
            mesh.uv = auv;
            mesh.triangles = atris;
            mesh.RecalculateBounds();
            Graphics.DrawMesh(mesh, Matrix4x4.identity, m, 0);
        }

        static float Hash(int i, int salt)
        {
            uint x = (uint)(i * 374761393 + salt * 668265263);
            x = (x ^ (x >> 13)) * 1274126177u;
            return ((x ^ (x >> 16)) & 0xFFFFFF) / 16777216f;
        }

        // ------------------------------------------------------------------ the frame
        // His shell, for what he leaves (Carcass.cs).
        public static Texture2D CarcassTex()
        {
            if (state == 0) Prepare();
            if (state == 2) Build();
            if (state != 3 || mShell == null || mShell.Length == 0) return null;
            Material m = mShell[mShell.Length - 1];
            return m == null ? null : m.mainTexture as Texture2D;
        }

        public static void Draw(GodSea g)
        {
            if (state == 0) Prepare();
            if (state == -1) { Log.ErrorOnce("[Open Seas] God could not be painted: " + failure, 0x60D0020); return; }
            if (state == 2) Build();
            if (state != 3) return;
            baseY = AltitudeLayer.MetaOverlays.AltitudeFor();
            float real = Time.realtimeSinceStartup;
            Marks(g, real);
            if (g.stage == GodSea.Stage.Beast || (g.stage == GodSea.Stage.Dying && g.shed >= 1f)) Beast(g, real);
            else Bust(g, real);
            if (g.shed > 0.01f && g.shed < 0.999f) Scraps(g);
            Wind(g, real);
            Dial(g, real);
        }

        static int FaceOf(GodSea g, float real)
        {
            int want = g.FaceNow;
            if (want != shownFace) { prevFace = shownFace; shownFace = want; faceAt = real; }
            return want;
        }

        static void Bust(GodSea g, float real)
        {
            float k = g.K, a = g.fade;
            float lean = g.lean + Mathf.Sin(real * 0.55f) * 0.5f;                      // he breathes
            bool gone = lean <= GodSea.HiddenLean + 1f;
            if (gone) return;
            float suit = a * (1f - g.shed);
            Part(g, mShell, a, GodPaint.ShellRect, lean, 0.000f);
            Part(g, mTorso, suit, GodPaint.TorsoRect, lean, 0.002f);

            // arms
            for (int arm = 0; arm < 2; arm++)
            {
                int side = GodSea.Side(arm);
                float lift = g.lift[arm];
                Vector3 sh = g.D(side * 97f, lean + 11f);
                Vector3 w = g.armExt >= 0.999f && g.HandsLive ? g.hand[arm] : Vector3.Lerp(sh, g.Rest(arm), g.armExt);
                Vector3 ground = w;
                w.z += lift * 6f * k;
                if (g.act == GodSea.Act.Watch && arm == 0 && g.actTick > 60) w += new Vector3(Mathf.Sin(real * 17f), 0f, Mathf.Cos(real * 13f)) * 0.5f * k;   // fiddling with the crown
                Vector3 mid = (sh + w) * 0.5f;
                float bend = Mathf.Min(9f * k, (w - sh).magnitude * 0.25f);
                Vector3 el = mid + new Vector3(side * bend, 0f, 0f);
                Vector3 end, dir;
                float wd = GodPaint.SleeveWidth * k;
                Ribbon(arm, mSleeve, suit, sh, el, w, wd, wd, 0.004f, out end, out dir);
                if (g.shed > 0.01f) Ribbon(4 + arm, mFlesh, a * g.shed, sh, el, w, wd * 0.9f, wd * 0.9f, 0.0035f, out end, out dir);
                float hs = GodPaint.HandSize * k * (1f + 0.3f * lift);
                if (lift > 0.03f) Quad(mShadow, Mathf.Clamp01(lift * 1.2f) * a, ground, South, g.SlamR * 2.1f, g.SlamR * 2.1f, false, -0.02f);
                if (arm == 1) Quad(mWatch, suit, w - dir * 6.5f * k, dir, GodPaint.WatchSize[0] * k, GodPaint.WatchSize[1] * k, false, 0.009f);
                Quad(g.fist[arm] ? mFist : mOpen, a, w + dir * 9f * k * (1f + 0.3f * lift), dir, hs, hs, side > 0, 0.008f);
                // an open hand lying where it struck: where to hit him
                if (g.stage == GodSea.Stage.Fight && Find.TickManager.TicksGame < g.exposedUntil[arm])
                {
                    float pulse = 0.55f + 0.45f * Mathf.Sin(real * 7f);
                    Quad(mGold, pulse * a, ground + dir * 9f * k, South, hs * 1.15f, hs * 1.15f, false, 0.012f);
                }
            }

            // the head: one face fading into the next; the jaw works while he speaks
            int f = FaceOf(g, real);
            float nod = 0f;
            bool speaking = g.line != null && real < g.lineUntil && f < 3;
            float t = Mathf.Clamp01((real - faceAt) / 0.35f);
            if (speaking) nod = Mathf.Sin(real * 3.1f) * 0.4f;
            float[] hr = GodPaint.HeadRect;
            Vector3 hc = g.D(0f, lean + nod + hr[1] + hr[3] * 0.5f);
            if (t < 1f) Quad(mHead[prevFace], a, hc, South, hr[2] * k, hr[3] * k, false, 0.006f);
            Quad(mHead[f], a * t, hc, South, hr[2] * k, hr[3] * k, false, 0.0062f);
            if (speaking)
            {
                float talk = Mathf.Clamp01(0.5f + 0.5f * Mathf.Sin(real * 11f) + 0.25f * Mathf.Sin(real * 27f));
                Quad(mHead[2], a * talk, hc, South, hr[2] * k, hr[3] * k, false, 0.0064f);
            }
        }

        // ------------------------------------------------------------------ the third phase
        static void Beast(GodSea g, float real)
        {
            float k = g.K, a = g.fade * (1f - 0.92f * g.under), R = g.BeastR, tuck = g.tuck;
            Vector3 up = new Vector3(0f, 0f, g.air * 14f * k);           // in the air: drawn up the screen, over his shadow
            Vector3 p = g.pos + up, d = g.bdir, s = new Vector3(d.z, 0f, -d.x);
            bool sea = g.aquatic;
            float sw = Mathf.Sin(real * (sea ? 4.2f : 2.2f));
            Vector3 end, dir;
            Quad(mShadow, 0.55f * g.fade * (1f - 0.4f * g.air), g.pos, South, R * 2.9f * (1f - 0.3f * g.air), R * 2.9f * (1f - 0.3f * g.air), false, -0.02f);
            if (g.under > 0.05f) Quad(mRing, 0.5f * g.under, g.pos, South, R * 2.4f, R * 2.4f, false, -0.019f);     // the swirl where he went down
            // tail
            float tl = (sea ? 36f : 15f) * k * (1f - 0.7f * tuck);
            Vector3 t0 = p - d * R * 0.75f, t2 = t0 - d * tl + s * sw * (sea ? 7f : 2f) * k, t1 = t0 - d * tl * 0.5f - s * sw * (sea ? 4f : 1f) * k;
            Ribbon(0, mFlesh, a, t0, t1, t2, 12f * k, 5f * k, 0.000f, out end, out dir);
            if (sea) Quad(mTail, a, end + dir * 13f * k, dir, GodPaint.TailFinSize[0] * 0.8f * k, GodPaint.TailFinSize[1] * 0.8f * k, false, 0.0005f);
            // four limbs
            for (int i = 0; i < 4; i++)
            {
                bool front = i < 2; int side = i % 2 == 0 ? -1 : 1;
                float ang = (front ? 52f : 128f) * side;
                Vector3 outw = Quaternion.AngleAxis(ang, Vector3.up) * d;
                float len = (front ? (sea ? 27f : 21f) : 15f) * k * (1f - 0.85f * tuck);
                float paddle = Mathf.Sin(real * (sea ? 4.2f : 3f) + (front ? 0f : 3.14f) + (side > 0 ? 1.6f : 0f));
                Vector3 l0 = p + outw * R * 0.8f;
                Vector3 reach = sea ? (outw * 0.45f - d * 0.9f).normalized : (outw + d * 0.35f * paddle).normalized;
                Vector3 l2 = l0 + reach * len, l1 = l0 + outw * len * 0.55f;
                Ribbon(1 + i, mFlesh, a, l0, l1, l2, 11f * k, 7f * k, 0.001f, out end, out dir);
                float hs = (front ? 17f : 12f) * k * (1f - 0.8f * tuck);
                Quad(mOpen, a, end + dir * hs * 0.32f, dir, hs, hs, side > 0, 0.0015f);
            }
            // neck, shell, head
            Vector3 hc = g.BeastHead + up - d * (10f * k * tuck);
            Ribbon(5, mFlesh, a, p + d * R * 0.6f, p + d * R, hc - d * 4f * k, 15f * k, 12f * k, 0.002f, out end, out dir);
            float sc = R / 32f;
            Vector3 shellDir = Quaternion.AngleAxis(g.spin, Vector3.up) * (-d);
            Quad(mShell, a, p, shellDir, GodPaint.ShellRect[2] * sc, GodPaint.ShellRect[3] * sc, false, 0.004f);
            int f = FaceOf(g, real);
            float hsz = GodPaint.HeadRect[2] * 0.62f * k * (1f - 0.5f * tuck);
            Quad(mHead[f], a, hc + d * hsz * 0.12f, d, hsz, hsz, false, 0.006f);
        }

        // ------------------------------------------------------------------ what he is about to do
        static void LaneQuad(Material[] set, float alpha, Vector3 from, Vector3 dir, float len, float half)
        {
            Quad(set, alpha, from + dir * len * 0.5f, -dir, half * 2f, len, false, -0.015f);
        }

        static void Marks(GodSea g, float real)
        {
            float k = g.K;
            int now = Find.TickManager.TicksGame;
            float pulse = 0.75f + 0.25f * Mathf.Sin(real * 10f);
            int T = g.actTick;
            if (g.stage == GodSea.Stage.Fight)
            {
                switch (g.act)
                {
                    case GodSea.Act.Slam:
                        if (T <= g.SlamLandTick)
                        {
                            float u = Mathf.Clamp01(T / (float)g.SlamLandTick);
                            Quad(mMark, (0.35f + 0.6f * u) * pulse, g.actAt, South, g.SlamR * 2f, g.SlamR * 2f, false, -0.015f);
                        }
                        break;
                    case GodSea.Act.Punch:
                        if (T <= 134) LaneQuad(mLane, (0.35f + 0.55f * Mathf.Clamp01(T / 110f)) * pulse, g.actAt, g.actDir, g.actLen, g.LaneR);
                        break;
                    case GodSea.Act.Clap:
                        if (T <= 142)
                        {
                            float al = (0.35f + 0.55f * Mathf.Clamp01(T / 120f)) * pulse;
                            LaneQuad(mLane, al, g.actAt - new Vector3(g.actLen, 0f, 0f), new Vector3(1f, 0f, 0f), g.actLen, g.LaneR);
                            LaneQuad(mLane, al, g.actAt + new Vector3(g.actLen, 0f, 0f), new Vector3(-1f, 0f, 0f), g.actLen, g.LaneR);
                            Quad(mMark, al, g.actAt, South, 26f * k, 26f * k, false, -0.014f);
                        }
                        break;
                    case GodSea.Act.Blow:
                    case GodSea.Act.Inhale:
                        if (T < 280) Cone(g, g.actAt, g.actDir, g.actLen, (T < 100 ? 0.3f + 0.4f * T / 100f : 0.35f) * pulse, g.act == GodSea.Act.Inhale);
                        break;
                    case GodSea.Act.Sweep:
                        if (T <= 195) LaneQuad(mLane, (0.3f + 0.55f * Mathf.Clamp01(T / 120f)) * pulse, g.actAt, g.actDir, g.actLen, g.LaneR * 1.25f);
                        break;
                    case GodSea.Act.Drum:
                        for (int i = g.actStep; i < 5; i++)
                            Quad(mMark, (0.35f + 0.5f * Mathf.Clamp01(T / 75f)) * pulse * (i == g.actStep ? 1f : 0.65f), g.DrumPoint(i), South, g.DrumR * 2f, g.DrumR * 2f, false, -0.015f);
                        break;
                    case GodSea.Act.Flick:
                        if (T <= 60) Quad(mMark, (0.4f + 0.6f * Mathf.Clamp01(T / 55f)) * pulse, g.actAt, South, g.FlickR * 2f, g.FlickR * 2f, false, -0.015f);
                        break;
                    case GodSea.Act.Grab:
                        if (T <= 116) Quad(mMark, (0.35f + 0.6f * Mathf.Clamp01(T / 108f)) * pulse, g.actAt, South, g.GrabR * 2f, g.GrabR * 2f, false, -0.015f);
                        else if (T <= 232) Quad(mMark, (0.4f + 0.5f * Mathf.Clamp01((T - 116) / 110f)) * pulse, g.actFrom, South, g.GrabR * 2f, g.GrabR * 2f, false, -0.015f);
                        break;
                    case GodSea.Act.Pendulum:
                        if (T < 90 + GodSea.SwingTicks * GodSea.Swings)
                            for (int i = -8; i <= 8; i++)
                            {
                                float th = i * 8f * Mathf.Deg2Rad;
                                Vector3 c = g.PendulumPivot + new Vector3(Mathf.Sin(th), 0f, -Mathf.Cos(th)) * g.PendulumLength;
                                Quad(mMark, 0.4f * pulse, c, South, g.PendulumR * 1.6f, g.PendulumR * 1.6f, false, -0.015f);
                            }
                        break;
                }
            }
            else if (g.stage == GodSea.Stage.Beast)
            {
                switch (g.act)
                {
                    case GodSea.Act.Dash:
                        if (T < (g.aquatic ? 55 : 80)) LaneQuad(mLane, (0.4f + 0.5f * T / 80f) * pulse, g.pos, g.actDir, g.actLen + g.BeastR, g.BeastR);
                        break;
                    case GodSea.Act.Spin:
                        if (T < 190) Quad(mMark, (0.4f + 0.5f * Mathf.Clamp01(T / 80f)) * pulse, g.pos, South, g.actLen * 2f, g.actLen * 2f, false, -0.015f);
                        break;
                    case GodSea.Act.Bite:
                        if (T < 35) Quad(mMark, 0.8f * pulse, g.BeastHead, South, 16f * k, 16f * k, false, -0.015f);
                        break;
                    case GodSea.Act.Blow:
                        if (T < 200) Cone(g, g.actAt, g.actDir, g.actLen, 0.4f * pulse, false);
                        break;
                    case GodSea.Act.Wail:
                        if (T < 30) Quad(mMark, 0.5f * pulse, g.BeastHead, South, 120f * k * Mathf.Clamp01(T / 30f), 120f * k * Mathf.Clamp01(T / 30f), false, -0.016f);
                        break;
                    case GodSea.Act.Leap:
                        if (T > 1 && T <= 115) Quad(mMark, (0.4f + 0.55f * Mathf.Clamp01(T / 115f)) * pulse, g.actAt, South, g.BeastR * 2.8f, g.BeastR * 2.8f, false, -0.015f);
                        break;
                    case GodSea.Act.Roll:
                        if (T < 70) LaneQuad(mLane, (0.4f + 0.5f * T / 70f) * pulse, g.pos, g.actDir, 60f * k, g.BeastR);
                        break;
                    case GodSea.Act.Dive:
                        if (T > 51 && T <= 125) Quad(mMark, (0.4f + 0.55f * Mathf.Clamp01((T - 51) / 74f)) * pulse, g.actAt, South, g.BeastR * 2.6f, g.BeastR * 2.6f, false, -0.015f);
                        break;
                    case GodSea.Act.Whirl:
                        Quad(mMark, 0.3f * pulse, g.actAt, South, g.actLen * 3f, g.actLen * 3f, false, -0.016f);
                        break;
                }
            }
            for (int i = 0; i < g.rings.Count; i++)
            {
                GodRing r = g.rings[i];
                float age = Mathf.Clamp01((now - r.tick) / 90f);
                float size = r.r * 2f * (0.25f + 0.75f * (1f - (1f - age) * (1f - age)));
                Quad(mRing, (1f - age) * 0.9f, r.at, South, size, size, false, -0.01f);
            }
        }

        static readonly Vector3[] cv = new Vector3[4];
        static readonly Vector2[] cuv = { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f) };
        static readonly int[] ctris = { 0, 2, 1, 1, 2, 3, 0, 1, 2, 1, 3, 2 };

        static void Cone(GodSea g, Vector3 from, Vector3 d, float len, float alpha, bool inhale)
        {
            Material m = Step(inhale ? mLane : mCone, alpha);
            if (m == null) return;
            Vector3 s = new Vector3(d.z, 0f, -d.x);
            float y = baseY - 0.015f;
            Vector3 far = from + d * len;
            float h0 = g.ConeHalf(0f), h1 = g.ConeHalf(len);
            cv[0] = from - s * h0; cv[1] = from + s * h0; cv[2] = far - s * h1; cv[3] = far + s * h1;
            for (int i = 0; i < 4; i++) cv[i].y = y;
            coneMesh.Clear();
            coneMesh.vertices = cv;
            coneMesh.uv = cuv;
            coneMesh.triangles = ctris;
            coneMesh.RecalculateBounds();
            Graphics.DrawMesh(coneMesh, Matrix4x4.identity, m, 0);
        }

        static void Wind(GodSea g, float real)
        {
            bool bust = g.stage == GodSea.Stage.Fight && (g.act == GodSea.Act.Blow || g.act == GodSea.Act.Inhale) && g.actTick > 100 && g.actTick < 285;
            bool beast = g.stage == GodSea.Stage.Beast && g.act == GodSea.Act.Blow && g.actTick > 60 && g.actTick < 205;
            if (!bust && !beast) return;
            bool inhale = g.act == GodSea.Act.Inhale;
            float k = g.K;
            Vector3 d = g.actDir, s = new Vector3(d.z, 0f, -d.x);
            for (int i = 0; i < 34; i++)
            {
                float f = (real * (0.9f + 0.5f * Hash(i, 1)) + Hash(i, 2)) % 1f;
                if (inhale) f = 1f - f;
                float along = f * g.actLen;
                float lat = (Hash(i, 3) * 2f - 1f) * g.ConeHalf(along) * 0.9f;
                float al = Mathf.Sin(f * 3.1416f) * 0.8f;
                Quad(mStreak, al, g.actAt + d * along + s * lat, inhale ? d : -d, 3f * k, (12f + 10f * Hash(i, 4)) * k, false, 0.02f);
            }
        }

        // The suit, coming off him in pieces.
        static void Scraps(GodSea g)
        {
            float k = g.K, u = g.shed;
            for (int i = 0; i < 46; i++)
            {
                float x = (Hash(i, 11) * 2f - 1f) * 96f, y = g.lean + 6f + Hash(i, 12) * 34f * (1f - Mathf.Abs(x) / 130f);
                float vx = (Hash(i, 13) * 2f - 1f) * 60f + x * 0.4f, vy = 30f + Hash(i, 14) * 110f;
                float start = Hash(i, 15) * 0.5f, t = Mathf.Clamp01((u - start) / (1f - start));
                if (t <= 0f) continue;
                Vector3 p = g.D(x + vx * t, y + vy * t * t + 8f * t);
                float ang = (Hash(i, 16) * 720f - 360f) * t;
                float size = (5f + 9f * Hash(i, 17)) * k;
                Quad(mScrap, (1f - t * t) * g.fade, p, Quaternion.AngleAxis(ang, Vector3.up) * South, size, size, false, 0.03f);
            }
        }

        // His watch, held up: the hands show what he is doing to the hour.
        // The watch off his wrist, swinging on its strap from his fingers: the strap, then the watch itself, huge.
        static void Pendulum(GodSea g, float real)
        {
            float k = g.K;
            Vector3 pivot = g.PendulumPivot, bob = g.PendulumBob;
            Vector3 d = bob - pivot; d.y = 0f;
            float len = d.magnitude;
            if (len > 0.5f)
            {
                Vector3 mid = (pivot + bob) * 0.5f;
                mid.y = baseY + 0.035f;
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(mid, Quaternion.LookRotation(d / len, Vector3.up), new Vector3(2.2f * k, 1f, len)), strap, 0);
            }
            float size = 24f * k;
            Quad(mDial, 0.97f, bob, South, size, size, false, 0.04f);
            Needle(bob, real * 300f, size * 0.36f, size * 0.03f);
            Needle(bob, real * 25f, size * 0.24f, size * 0.045f);
        }

        static void Dial(GodSea g, float real)
        {
            if (g.stage == GodSea.Stage.Fight && g.act == GodSea.Act.Pendulum && g.actTick >= 1) Pendulum(g, real);
            if (g.watchUp <= 0.02f || g.stage != GodSea.Stage.Fight) return;
            float k = g.K, a = g.watchUp * 0.94f;
            Vector3 c = g.D(0f, GodSea.RestLean + 118f);
            float size = 46f * k;
            Quad(mDial, a, c, South, size, size, false, 0.04f);
            if (a < 0.5f) return;
            float u = Mathf.Clamp01(g.actTick / (float)g.WindTicks);
            float turn;
            switch (g.trick)
            {
                case GodSea.Trick.Haste: turn = real * 200f * (1f + 4f * u); break;
                case GodSea.Trick.Slow: turn = real * 200f * (1f - 0.9f * u); break;
                case GodSea.Trick.Freeze: turn = 360f * 3f * (u * (2f - u)); break;
                case GodSea.Trick.Age: turn = real * 900f * (1f + 3f * u); break;
                default: turn = -real * 200f * (1f + 3f * u); break;
            }
            Needle(c, turn, size * 0.36f, size * 0.03f);
            Needle(c, turn / 12f, size * 0.24f, size * 0.045f);
        }

        static void Needle(Vector3 c, float deg, float len, float wid)
        {
            Vector3 d = Quaternion.AngleAxis(deg, Vector3.up) * new Vector3(0f, 0f, 1f);
            Vector3 p = c + d * len * 0.42f;
            p.y = baseY + 0.045f;
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(p, Quaternion.LookRotation(d, Vector3.up), new Vector3(wid, 1f, len)), needle, 0);
        }
    }
}
