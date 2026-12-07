// How the leviathan looks (top-down, all procedural). A colossal, whale-like body - slate blue-grey hide crusted
// with barnacles and crossed by pale scars, a knobbed dorsal ridge, pale flanks - with a broad wrinkled head,
// sunken eyes that glow pale cyan, a jaw seam lined with teeth that show even when closed, great scalloped
// pectoral fins and a notched fluke. When it attacks, its maw gapes: a black gullet ringed with rows of teeth.
// Below the waterline it is a black shape under the sea; only what has surfaced is drawn in full, with foam where it
// breaks the water. The body is a strip mesh along the path the head took, so it really swims.
//
// OLD IRON (DrawOldIron; Textures/OpenSeas/Leviathan/OldIron.png). The scarred whale carries the harpoons
// that drove it off: one for each time it has been driven off (OceanWorld.whaleDriven) and one more for every
// two times it has risen (whaleRisen), six at most, standing out of its back behind the head, leaning left and
// right by turns. Only those on the part of the body that is out of the water are drawn.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    [StaticConstructorOnStartup]
    public static partial class LeviathanDrawer      // (how it is drawn under the sea is in LeviathanDeep.cs)
    {
        static bool drawnOnce;
        const int N = 96;                   // spine samples
        const float Snout = LeviathanArt.Snout;
        const float EyeS = LeviathanArt.EyeS;
        const int Fades = 5;                // steps of the fade where the body goes under
        const float FadeLen = 2.4f;
        static readonly float[] fadeA = { 0.8f, 0.6f, 0.42f, 0.26f, 0.12f };
        static Material rippleMat;
        static Material[] fadeMats = new Material[Fades], fadeMatsS = new Material[Fades];
        static Mesh[] fadeMeshes = new Mesh[Fades];
        static Vector3[][] fadeV = new Vector3[Fades][];
        static Vector2[][] fadeUV = new Vector2[Fades][];
        static Color32[][] fadeCol = new Color32[Fades][];
        static Material bodyMatS, openMatS, finMatS, finMatSL, flukeMatS, glowMatS, ringMat, churnMat;
        static Material bodyMat, openMat, darkMat, finMat, finDarkMat, finMatL, finDarkMatL, flukeMat, flukeDarkMat, eyeMat, foamMatA, foamMatB, pathMat;
        static Mesh darkMesh, brightMesh;
        static Vector3[] dv = new Vector3[N * 2], bv = new Vector3[N * 2];
        static Vector2[] duv = new Vector2[N * 2], buv = new Vector2[N * 2];
        static Color32[] dcol = new Color32[N * 2], bcol = new Color32[N * 2];
        static int[] tris = new int[(N - 1) * 6];
        static float[] noiseTab;
        static System.Random rng;

        // The whale's textures are painted (LeviathanArt) on a background thread as soon as the game has loaded, long
        // before one can show up; if one is somehow drawn first, the first frame waits for the painting to finish.
        static System.Threading.Thread artThread;
        static LeviathanSkin skinN, skinS;
        static FeederTex darkTex, finDarkTex, finDarkTexL, flukeDarkTex, foamTexA, foamTexB;
        static Exception artError;
        static LeviathanDrawer()
        {
            artThread = new System.Threading.Thread(PaintArt);
            artThread.IsBackground = true;
            artThread.Priority = System.Threading.ThreadPriority.BelowNormal;
            artThread.Start();
        }
        static void PaintArt()
        {
            try
            {
                LeviathanSkin n = LeviathanArt.Skin(false), s = LeviathanArt.Skin(true);
                darkTex = LeviathanArt.Shadow(n.body, 4);
                finDarkTex = LeviathanArt.Shadow(n.fin, 2); finDarkTexL = LeviathanArt.Shadow(n.finL, 2); flukeDarkTex = LeviathanArt.Shadow(n.fluke, 2);
                foamTexA = LeviathanArt.Foam(1); foamTexB = LeviathanArt.Foam(2);
                skinS = s; skinN = n;
            }
            catch (Exception e) { artError = e; }
        }

        // The hull's width at s (hitboxes, ripples, where the eyes and fins sit). The body is drawn wider than this:
        // LeviathanArt.MeshWidth, the same all the way down, with the hull painted inside it.
        public static float WidthAt(float s) { return LeviathanArt.WidthAt(s); }

        // ------------------------------------------------------------------ frame
        public static void Draw(LeviathanSea l)
        {
            Ensure();
            if (!drawnOnce) { drawnOnce = true; Log.Message("[Open Seas] drawing the leviathan (head at " + Mathf.RoundToInt(l.head.x) + ", " + Mathf.RoundToInt(l.head.z) + ")."); }
            if (l.Under) { DrawDeep(l); return; }      // under the sea there is no waterline: the whole of it, in full
            Map map = l.map;
            // passing by, its head shows as far back as the roots of its horns
            float surfaceLen = l.surface >= 0f ? Mathf.Lerp(6.2f, 11f, l.surface) : 6.2f + l.surface * 12f;
            float time = Time.realtimeSinceStartup;
            float yDark = AltitudeLayer.TerrainScatter.AltitudeFor() + 0.0062f;
            float yBright = AltitudeLayer.Pawn.AltitudeFor() + 0.35f;
            bool angry = l.mode != LeviathanSea.Mode.Passing && l.mode != LeviathanSea.Mode.Diving;
            // Deep under, its shape fades into the dark water.
            darkMat.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0.28f, Mathf.Clamp01(-l.surface / 1.6f)));
            if (l.mode == LeviathanSea.Mode.Leap && l.leapStage == 2) { DrawAirborne(l, map, yDark, yBright, time); return; }

            // Pectoral fins and flukes beneath the body.
            float flap = Mathf.Sin(time * (angry ? 1.6f : 0.9f));
            DrawFins(l, yDark - 0.0004f, yBright - 0.002f, surfaceLen, flap);
            DrawFlukes(l, yDark - 0.0004f, yBright - 0.002f, time);
            if (l.mode == LeviathanSea.Mode.Passing && l.pilotLeft > 0 && l.pilotFish != null)
            {
                try { DrawPilots(l, time); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the pilot fish: " + e, 81223498); }
            }

            // Body: whole silhouette below; surfaced part in full.
            BuildMesh(l, darkMesh, dv, duv, dcol, Snout, LeviathanSea.BodyLength, yDark);
            Graphics.DrawMesh(darkMesh, Matrix4x4.identity, darkMat, 0);
            float brightEnd = Mathf.Min(LeviathanSea.BodyLength, surfaceLen);
            if (brightEnd > Snout + 0.3f)
            {
                // The surfaced part, fading into the water over its last cells instead of being cut off.
                float solidEnd = Mathf.Max(Snout + 0.2f, brightEnd - FadeLen);
                BuildMesh(l, brightMesh, bv, buv, bcol, Snout, solidEnd, yBright);
                // (the water breaking round the head: WaterBreak, from Cut() below)
                Graphics.DrawMesh(brightMesh, Matrix4x4.identity, l.scarredRun ? bodyMatS : bodyMat, 0);
                Material[] fades = l.scarredRun ? fadeMatsS : fadeMats;
                for (int f = 0; f < Fades; f++)
                {
                    float f0 = Mathf.Lerp(solidEnd, brightEnd, f / (float)Fades), f1 = Mathf.Lerp(solidEnd, brightEnd, (f + 1) / (float)Fades);
                    if (f1 - f0 < 0.05f) continue;
                    BuildMesh(l, fadeMeshes[f], fadeV[f], fadeUV[f], fadeCol[f], f0 - 0.02f, f1, yBright - 0.0005f * (f + 1));
                    Graphics.DrawMesh(fadeMeshes[f], Matrix4x4.identity, fades[f], 0);
                }
                // Its own head, mouth agape: the same body with the open-jaw head art faded in as it opens.
                if (l.jaw > 0.01f)
                {
                    Material om = l.scarredRun ? openMatS : openMat;
                    om.color = new Color(1f, 1f, 1f, Mathf.Clamp01(l.jaw * 1.4f));
                    Graphics.DrawMesh(brightMesh, Matrix4x4.identity, om, 0);
                }
                // The Scarred one's wounds burn: embers at first, blazing as it nears death.
                if (l.scarredRun)
                {
                    float rage = l.Rage;
                    glowMatS.color = new Color(1f, 1f, 1f, Mathf.Clamp01(0.18f + 0.82f * rage) * (0.8f + 0.2f * Mathf.Sin(time * (2.2f + 3f * rage))));
                    Graphics.DrawMesh(brightMesh, Matrix4x4.identity, glowMatS, 0);
                }
                if (l.scarredRun)
                {
                    try { DrawOldIron(l, solidEnd, yBright + 0.008f); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the old iron in the whale: " + e, 81223525); }
                }
                // Eyes.
                Vector3 ep, et;
                l.Spine(EyeS, out ep, out et);
                if (brightEnd > EyeS + 0.4f)
                {
                    Vector3 side = new Vector3(-et.z, 0f, et.x) * (WidthAt(EyeS) * 0.5f * (1f + 0.5f * l.jaw * S(4.6f, -0.4f, EyeS)) - 0.75f);
                    float glow = angry ? 1.25f : 0.8f;
                    float pulse = 0.85f + 0.15f * Mathf.Sin(time * 3.1f);
                    // Pale cyan; the scarred one's good eye burns redder the closer it is to death.
                    Color ec = Color.Lerp(new Color(0.65f, 0.95f, 1f), new Color(1f, 0.22f, 0.16f), l.Rage);
                    ec.a = 0.75f * pulse;
                    eyeMat.color = ec;
                    DrawQuad(eyeMat, ep + side + new Vector3(0f, yBright + 0.006f, 0f), et, glow * (1f + 0.5f * l.Rage), glow * (1f + 0.5f * l.Rage));
                    if (!l.scarredRun) DrawQuad(eyeMat, ep - side + new Vector3(0f, yBright + 0.006f, 0f), et, glow, glow);   // the scarred one's left eye is blind
                }
            }
            DrawStrikes(l, yDark, time);
            // The lunge's telegraph: churning water down the line it is about to charge.
            if (l.mode == LeviathanSea.Mode.LungeWindup)
            {
                Vector3 d = l.HeadDir;
                float a = 0.25f + 0.25f * Mathf.Sin(time * 9f);
                pathMat.color = new Color(1f, 0.92f, 0.9f, a * Mathf.Clamp01(l.modeTick / 40f));
                DrawQuad(pathMat, l.head + d * 16f + new Vector3(0f, yDark + 0.0012f, 0f), d, 6f, 32f);
            }
            Cut(l, map, brightEnd, yDark);
            Effects(l, map, brightEnd, angry);
        }

        // The head standing through the surface, reported to WaterBreak: the bow wave piled at its snout and pouring
        // back along its jaws, the wake, the V, the spray. Just under, moving, the water humps over it a little.
        static void Cut(LeviathanSea l, Map map, float brightEnd, float yDark)
        {
            float s0 = Snout, s1 = Mathf.Max(Snout + 3.5f, brightEnd), sm = (s0 + s1) * 0.5f;
            float k = brightEnd > Snout + 0.3f ? Mathf.Clamp01((brightEnd - Snout) / 3f) : Mathf.Clamp01((l.surface + 0.5f) / 0.5f) * 0.3f;
            float half = 0f;
            for (int i = 0; i <= 6; i++) half = Mathf.Max(half, WidthAt(Mathf.Lerp(s0, s1, i / 6f)) * 0.5f);
            Vector3 p, t;
            l.Spine(sm, out p, out t);
            WaterBreak.Cut(map, -3001, p, l.HeadDir, sm - s0, s1 - sm, half * (1f + 0.3f * l.jaw), 1.6f, 2.4f, 1.2f, k, yDark + 0.003f);
        }

        // ------------------------------------------------------------------ the leap
        // Mid-leap the whole body is out of the sea in an arc: each part of it is as high as it is along the arc
        // (it bursts out head first at the launch point and plunges back in head first at the landing point). Height
        // is drawn as lift up the screen and a little extra size (nearer the camera); its shadow stays on the water.
        public const float LeapApex = 9f;

        static Vector3 Lift(LeviathanSea l, float s, out float h)
        {
            h = l.LeapHeight(s);
            return new Vector3(0f, 0f, h * LeapApex);
        }

        static void DrawAirborne(LeviathanSea l, Map map, float yDark, float yBright, float time)
        {
            float yAir = yBright + 0.4f;
            // Its shadow on the water (and whatever of it is still under).
            darkMat.color = new Color(1f, 1f, 1f, 0.6f);
            BuildMesh(l, darkMesh, dv, duv, dcol, Snout, LeviathanSea.BodyLength, yDark);
            Graphics.DrawMesh(darkMesh, Matrix4x4.identity, darkMat, 0);
            // Fins and flukes, lifted with the body.
            float flap = Mathf.Sin(time * 3f);
            for (int k = -1; k <= 1; k += 2)
            {
                float fs = 6.4f, fh;
                Vector3 fp, ft;
                l.Spine(fs, out fp, out ft);
                Vector3 fl = Lift(l, fs, out fh);
                if (fh < 0.04f) continue;
                Vector3 side = new Vector3(-ft.z, 0f, ft.x);
                float sc = 1f + 0.3f * fh;
                float ang = (128f + flap * 14f) * k;
                Vector3 dir = Quaternion.AngleAxis(-ang, Vector3.up) * ft;
                Vector3 c = fp + fl + side * (WidthAt(fs) * 0.5f - 0.6f) * k * sc + dir * (LeviathanArt.FinLen * 0.5f * sc);
                Material fm = k > 0 ? (l.scarredRun ? finMatSL : finMatL) : (l.scarredRun ? finMatS : finMat);
                DrawQuad(fm, c + new Vector3(0f, yAir - 0.002f, 0f), dir, LeviathanArt.FinWid * sc, LeviathanArt.FinLen * sc);
            }
            {
                float ts = LeviathanSea.BodyLength - 0.3f, th;
                Vector3 tp, tt;
                l.Spine(ts, out tp, out tt);
                Vector3 tl = Lift(l, ts, out th);
                if (th > 0.04f)
                {
                    float sc = 1f + 0.3f * th;
                    Vector3 dir = Quaternion.AngleAxis(Mathf.Sin(time * 4f) * 10f, Vector3.up) * -tt;
                    DrawQuad(l.scarredRun ? flukeMatS : flukeMat, tp + tl + dir * ((LeviathanArt.FlukeDepth * 0.5f - 0.3f) * sc) + new Vector3(0f, yAir - 0.001f, 0f), dir, LeviathanArt.FlukeSpan * sc, LeviathanArt.FlukeDepth * sc);
                }
            }
            // The body in the air: the part out of the water in full, fading into the sea at both ends (where it is
            // still bursting out, and where it is already plunging back in).
            float lo = Mathf.Max(Snout, l.leapTravel - LeviathanSea.LeapLen), hi = Mathf.Min(LeviathanSea.BodyLength, l.leapTravel);
            if (hi - lo > 0.3f)
            {
                const float AirFadeLen = 1.8f;
                float a0 = lo > Snout + 0.01f ? Mathf.Min(lo + AirFadeLen, hi) : lo;
                float b0 = hi < LeviathanSea.BodyLength - 0.01f ? Mathf.Max(hi - AirFadeLen, a0) : hi;
                Material[] fades = l.scarredRun ? fadeMatsS : fadeMats;
                if (b0 - a0 > 0.05f)
                {
                    BuildAirMesh(l, brightMesh, bv, buv, bcol, a0, b0, yAir);
                    Graphics.DrawMesh(brightMesh, Matrix4x4.identity, l.scarredRun ? bodyMatS : bodyMat, 0);
                    if (l.jaw > 0.01f && a0 <= Snout + 0.01f)
                    {
                        Material om = l.scarredRun ? openMatS : openMat;
                        om.color = new Color(1f, 1f, 1f, Mathf.Clamp01(l.jaw * 1.4f));
                        Graphics.DrawMesh(brightMesh, Matrix4x4.identity, om, 0);
                    }
                }
                for (int f = 0; f < 3; f++)
                {
                    if (a0 > lo)
                    {
                        float f1 = Mathf.Lerp(a0, lo, f / 3f), f0 = Mathf.Lerp(a0, lo, (f + 1) / 3f);
                        BuildAirMesh(l, airFade[f], airFV[f], airFUV[f], airFC[f], f0, f1 + 0.02f, yAir - 0.0005f * (f + 1));
                        Graphics.DrawMesh(airFade[f], Matrix4x4.identity, fades[f * 2], 0);
                    }
                    if (hi > b0)
                    {
                        float f0 = Mathf.Lerp(b0, hi, f / 3f), f1 = Mathf.Lerp(b0, hi, (f + 1) / 3f);
                        BuildAirMesh(l, airFade[f + 3], airFV[f + 3], airFUV[f + 3], airFC[f + 3], f0 - 0.02f, f1, yAir - 0.0005f * (f + 1));
                        Graphics.DrawMesh(airFade[f + 3], Matrix4x4.identity, fades[f * 2], 0);
                    }
                }
            }
            // Its eye.
            float eh;
            Vector3 ep, et;
            l.Spine(EyeS, out ep, out et);
            Vector3 el = Lift(l, EyeS, out eh);
            if (eh > 0.08f)
            {
                float sc = 1f + 0.3f * eh;
                Vector3 side = new Vector3(-et.z, 0f, et.x) * ((WidthAt(EyeS) * 0.5f * (1f + 0.5f * l.jaw) - 0.75f) * sc);
                Color ec = Color.Lerp(new Color(0.65f, 0.95f, 1f), new Color(1f, 0.22f, 0.16f), l.Rage);
                ec.a = 0.85f;
                eyeMat.color = ec;
                float g = 1.25f * (1f + 0.5f * l.Rage) * sc;
                DrawQuad(eyeMat, ep + el + side + new Vector3(0f, yAir + 0.006f, 0f), et, g, g);
                if (!l.scarredRun) DrawQuad(eyeMat, ep + el - side + new Vector3(0f, yAir + 0.006f, 0f), et, g, g);
            }
            DrawStrikes(l, yDark, time);
            // Water streaming off it as it flies, and where it breaks the surface.
            if (!Find.TickManager.Paused && Time.frameCount - lastFx >= 3)
            {
                lastFx = Time.frameCount;
                for (int i = 0; i < 3; i++)
                {
                    float s = Rand.Range(Snout, LeviathanSea.BodyLength);
                    float h;
                    Vector3 p, t;
                    l.Spine(s, out p, out t);
                    Vector3 lift = Lift(l, s, out h);
                    if (h <= 0f || h > 0.35f) continue;                 // only near the water: launching and plunging
                    IntVec3 c = p.ToIntVec3();
                    if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(p + lift * 0.3f, map, Rand.Range(3f, 6f), Rand.Range(4f, 9f));
                }
            }
            // (it is in the air: the sea it left and the sea it lands in burst where it does)
        }

        static readonly Mesh[] airFade = { new Mesh(), new Mesh(), new Mesh(), new Mesh(), new Mesh(), new Mesh() };
        static readonly Vector3[][] airFV = { new Vector3[N * 2], new Vector3[N * 2], new Vector3[N * 2], new Vector3[N * 2], new Vector3[N * 2], new Vector3[N * 2] };
        static readonly Vector2[][] airFUV = { new Vector2[N * 2], new Vector2[N * 2], new Vector2[N * 2], new Vector2[N * 2], new Vector2[N * 2], new Vector2[N * 2] };
        static readonly Color32[][] airFC = { new Color32[N * 2], new Color32[N * 2], new Color32[N * 2], new Color32[N * 2], new Color32[N * 2], new Color32[N * 2] };

        static void BuildAirMesh(LeviathanSea l, Mesh mesh, Vector3[] v, Vector2[] uv, Color32[] col, float s0, float s1, float y)
        {
            float total = LeviathanSea.BodyLength - Snout;
            for (int i = 0; i < N; i++)
            {
                float ft = i / (float)(N - 1);
                float s = Mathf.Lerp(s0, s1, ft * ft * 0.35f + ft * 0.65f);
                Vector3 p, t;
                l.Spine(s, out p, out t);
                float h;
                p += Lift(l, s, out h);
                float sc = 1f + 0.3f * h;
                Vector3 side = new Vector3(-t.z, 0f, t.x);
                float gape = l.jaw * S(4.6f, -0.4f, s);
                p += t * (l.jaw * 1.3f * S(2.2f, -1.6f, s));
                // Arched: a ripple of effort down the body.
                p += side * (Mathf.Sin(Time.realtimeSinceStartup * 2.4f - s * 0.3f) * 0.35f * Mathf.Clamp01((s - 6f) / 10f));
                float w = LeviathanArt.MeshWidth * 0.5f * (1f + 0.5f * gape) * sc;
                v[i * 2] = new Vector3(p.x - side.x * w, y, p.z - side.z * w);
                v[i * 2 + 1] = new Vector3(p.x + side.x * w, y, p.z + side.z * w);
                float vv = (s - Snout) / total;
                uv[i * 2] = new Vector2(0f, 1f - vv);
                uv[i * 2 + 1] = new Vector2(1f, 1f - vv);
                byte a = (byte)(Mathf.Clamp01(h / 0.1f) * 255f);
                col[i * 2] = col[i * 2 + 1] = new Color32(255, 255, 255, a);
            }
            mesh.Clear();
            mesh.vertices = v;
            mesh.uv = uv;
            mesh.colors32 = col;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
        }

        // ------------------------------------------------------------------ ripples
        // Rings spreading through the water: from the snout as it pushes forward (left behind as it moves, they
        // overlap into a V-shaped wake), small ones where the body breaks the surface, and faint broad swells above
        // the submerged body. Bigger and more frequent when it is fighting or rising.
        class Ripple { public Vector3 at; public float born, life, maxR, strength; }
        static readonly List<Ripple> ripples = new List<Ripple>();
        static float rippleClock, nextBow, nextLine, nextBody;
        static Map rippleMap;

        static void Ripples(LeviathanSea l, float brightEnd, bool angry, float yDark)
        {
            if (rippleMap != l.map) { ripples.Clear(); rippleMap = l.map; }
            float gs = Find.TickManager.Paused ? 0f : Find.TickManager.TickRateMultiplier;
            rippleClock += Mathf.Min(Time.unscaledDeltaTime, 0.1f) * gs;
            float t = rippleClock;
            float boost = angry ? 1.6f : 1f;
            bool surfacedHead = brightEnd > Snout + 0.5f;
            Vector3 hp, ht;
            l.Spine(Snout + 0.3f, out hp, out ht);
            // Bow: at the snout while it moves (or a slow pulse while it holds still at the surface).
            if (t >= nextBow)
            {
                float sp = l.speed;
                if (surfacedHead || sp > 0.04f)
                    ripples.Add(new Ripple { at = hp + ht * 0.4f, born = t, life = 2.4f, maxR = (3.5f + 22f * sp) * boost, strength = surfacedHead ? 1f : 0.55f });
                nextBow = t + Mathf.Lerp(0.6f, 0.25f, Mathf.Clamp01(sp * 6f)) / boost;
            }
            // Where the body breaks the surface: both sides of the waterline.
            if (surfacedHead && t >= nextLine)
            {
                Vector3 wp, wt;
                l.Spine(brightEnd, out wp, out wt);
                Vector3 side = new Vector3(-wt.z, 0f, wt.x) * (WidthAt(brightEnd) * 0.48f);
                ripples.Add(new Ripple { at = wp + side, born = t, life = 1.8f, maxR = 2.6f * boost, strength = 0.8f });
                ripples.Add(new Ripple { at = wp - side, born = t, life = 1.8f, maxR = 2.6f * boost, strength = 0.8f });
                nextLine = t + 0.55f / boost;
            }
            // The submerged body heaving the water above it.
            if (t >= nextBody)
            {
                float s = Rand.Range(Mathf.Max(4f, brightEnd), LeviathanSea.BodyLength - 2f);
                Vector3 bp, bt;
                l.Spine(s, out bp, out bt);
                ripples.Add(new Ripple { at = bp, born = t, life = 3.2f, maxR = WidthAt(s) * 1.4f * boost, strength = 0.35f });
                nextBody = t + 0.9f / boost;
            }
            while (ripples.Count > 140) ripples.RemoveAt(0);
            for (int i = ripples.Count - 1; i >= 0; i--)
            {
                Ripple r = ripples[i];
                float age = (t - r.born) / r.life;
                if (age >= 1f) { ripples.RemoveAt(i); continue; }
                float grow = 1f - (1f - age) * (1f - age);                      // fast at first, then slowing
                float size = Mathf.Max(0.3f, r.maxR * 2f * grow);
                float a = r.strength * Mathf.Pow(1f - age, 1.6f) * 0.7f;
                rippleMat.color = new Color(1f, 1f, 1f, a);
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(r.at + new Vector3(0f, yDark + 0.0014f, 0f), Quaternion.identity, new Vector3(size, 1f, size)), rippleMat, 0);
            }
        }

        // A water ripple: a bright crest ring with a faint dark trough just inside it.
        static Texture2D RippleTex()
        {
            const int S0 = 256;
            var px = new Color32[S0 * S0];
            for (int y = 0; y < S0; y++)
                for (int x = 0; x < S0; x++)
                {
                    float dx = x / (float)(S0 - 1) * 2f - 1f, dy = y / (float)(S0 - 1) * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float crest = Mathf.Exp(-Mathf.Pow((d - 0.93f) / 0.035f, 2f));
                    float trough = Mathf.Exp(-Mathf.Pow((d - 0.84f) / 0.05f, 2f));
                    float n = 0.8f + 0.2f * Fbm(x * 0.08f, y * 0.08f);
                    float a = Mathf.Clamp01(crest * 0.9f * n + trough * 0.35f);
                    float w = crest / Mathf.Max(0.0001f, crest + trough * 0.4f);
                    Color c = Color.Lerp(new Color(0.03f, 0.08f, 0.11f), new Color(0.82f, 0.9f, 0.94f), w);
                    px[y * S0 + x] = new Color32((byte)(c.r * 255), (byte)(c.g * 255), (byte)(c.b * 255), (byte)(a * 255));
                }
            return Finish(px, S0, S0);
        }

        static int lastFx = -1;
        static void Effects(LeviathanSea l, Map map, float brightEnd, bool angry)
        {
            if (!angry) return;                       // passing by, it moves through the water quietly: only ripples
            if (Find.TickManager.Paused || Time.frameCount - lastFx < 4) return;
            lastFx = Time.frameCount;
            // Water streaming off the surfaced body, and the bow wave at the head.
            int n = 2;
            for (int i = 0; i < n; i++)
            {
                float s = Rand.Range(Snout, Mathf.Max(Snout + 0.5f, brightEnd));
                Vector3 p, t;
                l.Spine(s, out p, out t);
                float side = (Rand.Bool ? 1f : -1f) * WidthAt(s) * 0.5f;
                Vector3 at = p + new Vector3(-t.z, 0f, t.x) * side;
                IntVec3 c = at.ToIntVec3();
                if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(at, map, Rand.Range(1.2f, 2.4f), Rand.Range(1.5f, 3.5f));
            }
            if (l.speed > 0.05f)
            {
                Vector3 hp, ht;
                l.Spine(Snout, out hp, out ht);
                IntVec3 c = hp.ToIntVec3();
                if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(hp + ht * 0.6f, map, Mathf.Clamp(l.speed * 14f, 1.5f, 5f), Rand.Range(2f, 5f));
            }
        }

        static void BuildMesh(LeviathanSea l, Mesh mesh, Vector3[] v, Vector2[] uv, Color32[] col, float s0, float s1, float y)
        {
            float total = LeviathanSea.BodyLength - Snout;
            for (int i = 0; i < N; i++)
            {
                float ft = i / (float)(N - 1);
                float s = Mathf.Lerp(s0, s1, ft * ft * 0.35f + ft * 0.65f);     // denser near the snout
                Vector3 p, t;
                l.Spine(s, out p, out t);
                Vector3 side = new Vector3(-t.z, 0f, t.x);
                // Jaws open: the head stretches forward and flares wide at the gape.
                float gape = l.jaw * S(4.6f, -0.4f, s);
                p += t * (l.jaw * 1.3f * S(2.2f, -1.6f, s));
                // A slow undulation down the body.
                float sway = Mathf.Sin(Time.realtimeSinceStartup * 1.3f - s * 0.35f) * 0.25f * Mathf.Clamp01((s - 6f) / 10f);
                p += side * sway;
                float w = LeviathanArt.MeshWidth * 0.5f * (1f + 0.5f * gape);
                v[i * 2] = new Vector3(p.x - side.x * w, y, p.z - side.z * w);
                v[i * 2 + 1] = new Vector3(p.x + side.x * w, y, p.z + side.z * w);
                float vv = (s - Snout) / total;
                uv[i * 2] = new Vector2(0f, 1f - vv);
                uv[i * 2 + 1] = new Vector2(1f, 1f - vv);
                col[i * 2] = col[i * 2 + 1] = new Color32(255, 255, 255, 255);
            }
            mesh.Clear();
            mesh.vertices = v;
            mesh.uv = uv;
            mesh.colors32 = col;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
        }

        static void DrawFins(LeviathanSea l, float yDark, float yBright, float surfaceLen, float flap)
        {
            float s = 6.4f;
            Vector3 p, t;
            l.Spine(s, out p, out t);
            Vector3 side = new Vector3(-t.z, 0f, t.x);
            float half = WidthAt(s) * 0.5f - 0.6f;
            bool up = surfaceLen > s + 1f;
            for (int k = -1; k <= 1; k += 2)
            {
                float ang = (122f + flap * 9f) * k;
                Vector3 dir = Quaternion.AngleAxis(-ang, Vector3.up) * t;   // sweeping back and out
                Vector3 basePos = p + side * half * k;
                float len = LeviathanArt.FinLen, wid = LeviathanArt.FinWid;
                Vector3 c = basePos + dir * (len * 0.5f);
                Material fm = k > 0 ? (up ? (l.scarredRun ? finMatSL : finMatL) : finDarkMatL) : (up ? (l.scarredRun ? finMatS : finMat) : finDarkMat);
                DrawQuad(fm, c + new Vector3(0f, up ? yBright : yDark, 0f), dir, wid, len);
            }
        }

        static void DrawFlukes(LeviathanSea l, float yDark, float yBright, float time)
        {
            Vector3 p, t;
            l.Spine(LeviathanSea.BodyLength - 0.3f, out p, out t);
            Vector3 back = -t;
            float beat = Mathf.Sin(time * 1.4f) * 0.08f;
            Vector3 dir = Quaternion.AngleAxis(beat * Mathf.Rad2Deg, Vector3.up) * back;
            float lift = l.tail;
            float span = LeviathanArt.FlukeSpan * (1f + 0.25f * lift), depth = LeviathanArt.FlukeDepth * (1f + 0.3f * lift);
            Vector3 c = p + dir * (depth * 0.5f - 0.3f);
            bool up = lift > 0.25f;
            DrawQuad(up ? (l.scarredRun ? flukeMatS : flukeMat) : flukeDarkMat, c + new Vector3(0f, up ? yBright + 0.01f : yDark, 0f), dir, span, depth);
        }

        // Telegraphs and shockwaves: a churning dark patch where it will breach from below, foaming rings where
        // geysers are about to erupt, and the expanding ring of its roar.
        static void DrawStrikes(LeviathanSea l, float yDark, float time)
        {
            if (l.mode == LeviathanSea.Mode.StalkUnder)
            {
                float pulse = 0.55f + 0.25f * Mathf.Sin(time * 7f);
                churnMat.color = new Color(1f, 1f, 1f, pulse);
                DrawQuad(churnMat, l.breachAt + new Vector3(0f, yDark + 0.0016f, 0f), Quaternion.AngleAxis(time * 90f, Vector3.up) * Vector3.forward, 9f, 9f);
            }
            // The leap's telegraph: a dark churn where it will burst out, and a ring where it will come down.
            if (l.mode == LeviathanSea.Mode.Leap && l.leapStage <= 2)
            {
                float urgent = l.leapStage == 0 ? 0.45f : 1f;
                float R = 8f + 2f * l.Rage;
                ringMat.color = new Color(1f, 0.78f, 0.74f, (0.35f + 0.3f * Mathf.Sin(time * (l.leapStage == 0 ? 5f : 11f))) * urgent);
                DrawQuad(ringMat, l.leapLand + new Vector3(0f, yDark + 0.0021f, 0f), Vector3.forward, R * 2f, R * 2f);
                if (l.leapStage == 1)
                {
                    churnMat.color = new Color(1f, 1f, 1f, 0.55f + 0.3f * Mathf.Sin(time * 9f));
                    DrawQuad(churnMat, l.leapStart + new Vector3(0f, yDark + 0.0016f, 0f), Quaternion.AngleAxis(time * 140f, Vector3.up) * Vector3.forward, 10f, 10f);
                }
            }
            int now = Find.TickManager.TicksGame;
            foreach (Geyser g in l.geysers)
            {
                float left = g.fireTick - now;
                if (left > 90f) continue;
                float k = 1f - Mathf.Clamp01(left / 90f);
                ringMat.color = new Color(1f, 1f, 1f, 0.35f + 0.5f * k + 0.15f * Mathf.Sin(time * 14f));
                float sz = g.radius * 2f * (1.6f - 0.6f * k);
                DrawQuad(ringMat, g.at + new Vector3(0f, yDark + 0.0018f, 0f), Vector3.forward, sz, sz);
            }
            if (l.mode == LeviathanSea.Mode.Scythe && l.modeTick < 35)
            {
                ringMat.color = new Color(1f, 1f, 1f, 0.5f + 0.3f * Mathf.Sin(time * 16f));
                DrawQuad(ringMat, l.spinPivot + new Vector3(0f, yDark + 0.002f, 0f), Vector3.forward, 26f, 26f);
            }
            foreach (Shockwave r in l.rings)
            {
                float fade = 1f - Mathf.Clamp01(r.radius / Mathf.Max(1f, r.maxRadius));
                ringMat.color = new Color(1f, 1f, 1f, 0.85f * fade);
                DrawQuad(ringMat, r.center + new Vector3(0f, yDark + 0.002f, 0f), Vector3.forward, r.radius * 2f + 1f, r.radius * 2f + 1f);
            }
        }

        // A soft ring of foam (or, churn = true, a dark swirling patch with a foaming rim).
        static Texture2D RingTex(bool churn)
        {
            const int S0 = 256;
            var px = new Color32[S0 * S0];
            for (int y = 0; y < S0; y++)
                for (int x = 0; x < S0; x++)
                {
                    float dx = x / (float)(S0 - 1) * 2f - 1f, dy = y / (float)(S0 - 1) * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy), th = Mathf.Atan2(dy, dx);
                    float n = Fbm(x * 0.05f, y * 0.05f);
                    if (!churn)
                    {
                        float ring = Mathf.Exp(-Mathf.Pow((d - 0.9f) / 0.07f, 2f));
                        float a = Mathf.Clamp01(ring * (0.6f + 0.6f * n));
                        px[y * S0 + x] = new Color32(238, 246, 250, (byte)(a * 255));
                    }
                    else
                    {
                        float swirl = 0.5f + 0.5f * Mathf.Sin(th * 3f + d * 9f);
                        float body = S(1f, 0.55f, d);
                        float rim = Mathf.Exp(-Mathf.Pow((d - 0.85f) / 0.1f, 2f)) * (0.5f + 0.5f * n);
                        float a = Mathf.Clamp01(body * (0.55f + 0.25f * swirl) + rim);
                        float w = Mathf.Clamp01(rim * 1.4f + swirl * 0.15f * body);
                        Color c = Color.Lerp(new Color(0.02f, 0.05f, 0.08f), new Color(0.9f, 0.95f, 0.97f), w);
                        px[y * S0 + x] = new Color32((byte)(c.r * 255), (byte)(c.g * 255), (byte)(c.b * 255), (byte)(a * 230));
                    }
                }
            return Finish(px, S0, S0);
        }

        // A textured quad centred at pos, facing `forward` (texture v runs along it), `across` x `along` in size.
        // The pilot fish at its flank: the fish's own picture, gilded, weaving a little as they keep pace.
        static void DrawPilots(LeviathanSea l, float time)
        {
            Graphic g = l.pilotFish.graphic;
            if (g == null) return;
            Material m = FishGrade.VariantNow(g.MatSingle, FishGrade.Gilded);
            if (m == null) return;
            Vector3 dir = l.HeadDir;
            Vector3 side = new Vector3(-dir.z, 0f, dir.x);
            float y = AltitudeLayer.Pawn.AltitudeFor();
            for (int i = 0; i < l.pilotLeft; i++)
            {
                Vector3 pos = l.PilotPos(i) + side * (Mathf.Sin(time * 2.1f + i * 1.7f) * 0.35f);
                pos.y = y;
                DrawQuad(m, pos, dir + side * (Mathf.Cos(time * 2.1f + i * 1.7f) * 0.25f), 0.95f, 0.95f);
            }
        }

        static Material ironMat;
        static bool ironLooked;

        static void DrawOldIron(LeviathanSea l, float upTo, float y)
        {
            if (!ironLooked)
            {
                ironLooked = true;
                Texture2D tex = ContentFinder<Texture2D>.Get("OpenSeas/Leviathan/OldIron", false);
                if (tex != null) ironMat = MaterialPool.MatFrom(tex, ShaderDatabase.Cutout, Color.white);
            }
            if (ironMat == null) return;
            OceanWorld ow = OceanWorld.Get;
            int irons = ow == null ? 1 : Mathf.Clamp(ow.whaleDriven + ow.whaleRisen / 2, 1, 6);
            for (int k = 0; k < irons; k++)
            {
                float s = EyeS + 3.5f + k * 2.6f;
                if (s > upTo - 0.5f) break;
                Vector3 p, t;
                l.Spine(s, out p, out t);
                float lean = (k % 2 == 0 ? 1f : -1f);
                Vector3 side = new Vector3(-t.z, 0f, t.x);
                Vector3 at = p + side * (WidthAt(s) * 0.16f * lean) + new Vector3(0f, y, 0f);
                Vector3 points = Quaternion.AngleAxis(lean * (35f + 9f * (k % 3)), Vector3.up) * (-t);
                DrawQuad(ironMat, at + points * 0.9f, points, 0.7f, 2.4f);
            }
        }

        static void DrawQuad(Material m, Vector3 pos, Vector3 forward, float across, float along)
        {
            forward.y = 0f;
            if (forward.sqrMagnitude < 1e-6f) forward = Vector3.forward;
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos, Quaternion.LookRotation(forward), new Vector3(across, 1f, along)), m, 0);
        }

        // ------------------------------------------------------------------ textures
        // Its skin, for its carcass (Carcass.cs).
        public static Texture2D CarcassTex(bool scarred)
        {
            Ensure();
            Material m = scarred && bodyMatS != null ? bodyMatS : bodyMat;
            return m == null ? null : m.mainTexture as Texture2D;
        }

        static void Ensure()
        {
            if (bodyMat != null) return;
            rng = new System.Random(4207);
            noiseTab = new float[256 * 256];
            for (int i = 0; i < noiseTab.Length; i++) noiseTab[i] = (float)rng.NextDouble();
            for (int i = 0; i < (N - 1); i++)
            {
                int a = i * 2;
                tris[i * 6] = a; tris[i * 6 + 1] = a + 2; tris[i * 6 + 2] = a + 1;
                tris[i * 6 + 3] = a + 1; tris[i * 6 + 4] = a + 2; tris[i * 6 + 5] = a + 3;
            }
            darkMesh = new Mesh(); darkMesh.MarkDynamic();
            brightMesh = new Mesh(); brightMesh.MarkDynamic();
            // The painted textures, from the background thread (waited for if it has not finished; painted here if it failed).
            if (artThread != null) { artThread.Join(); artThread = null; }
            if (skinN == null || skinS == null)
            {
                if (artError != null) Log.Warning("[Open Seas] painting the Devil Whale in the background failed (" + artError.Message + "): painting it now.");
                LeviathanSkin n = LeviathanArt.Skin(false), s = LeviathanArt.Skin(true);
                darkTex = LeviathanArt.Shadow(n.body, 4);
                finDarkTex = LeviathanArt.Shadow(n.fin, 2); finDarkTexL = LeviathanArt.Shadow(n.finL, 2); flukeDarkTex = LeviathanArt.Shadow(n.fluke, 2);
                foamTexA = LeviathanArt.Foam(1); foamTexB = LeviathanArt.Foam(2);
                skinN = n; skinS = s;
            }
            bodyMat = Mat(Tex(skinN.body), ShaderDatabase.Transparent, 3060);
            darkMat = Mat(Tex(darkTex), ShaderDatabase.Transparent, 2512);
            finMat = Mat(Tex(skinN.fin), ShaderDatabase.Transparent, 3059);
            finDarkMat = Mat(Tex(finDarkTex), ShaderDatabase.Transparent, 2512);
            finMatL = Mat(Tex(skinN.finL), ShaderDatabase.Transparent, 3059);
            finDarkMatL = Mat(Tex(finDarkTexL), ShaderDatabase.Transparent, 2512);
            flukeMat = Mat(Tex(skinN.fluke), ShaderDatabase.Transparent, 3059);
            flukeDarkMat = Mat(Tex(flukeDarkTex), ShaderDatabase.Transparent, 2512);
            openMat = Mat(Tex(skinN.open), ShaderDatabase.Transparent, 3061);
            // The scarred one.
            bodyMatS = Mat(Tex(skinS.body), ShaderDatabase.Transparent, 3060);
            openMatS = Mat(Tex(skinS.open), ShaderDatabase.Transparent, 3061);
            finMatS = Mat(Tex(skinS.fin), ShaderDatabase.Transparent, 3059);
            finMatSL = Mat(Tex(skinS.finL), ShaderDatabase.Transparent, 3059);
            flukeMatS = Mat(Tex(skinS.fluke), ShaderDatabase.Transparent, 3059);
            glowMatS = Mat(Tex(skinS.glow), ShaderDatabase.MoteGlow, 3062);
            foamMatA = Mat(Tex(foamTexA), ShaderDatabase.Transparent, 3050);
            foamMatB = Mat(Tex(foamTexB), ShaderDatabase.Transparent, 3051);
            skinN = null; skinS = null; darkTex = finDarkTex = finDarkTexL = flukeDarkTex = foamTexA = foamTexB = null;      // the engine has them now
            ringMat = Mat(RingTex(false), ShaderDatabase.TransparentPostLight, 2514);
            churnMat = Mat(RingTex(true), ShaderDatabase.Transparent, 2513);
            rippleMat = Mat(RippleTex(), ShaderDatabase.TransparentPostLight, 2513);
            for (int f = 0; f < Fades; f++)
            {
                fadeMats[f] = new Material(bodyMat); fadeMats[f].renderQueue = 3059; fadeMats[f].color = new Color(1f, 1f, 1f, fadeA[f]);
                fadeMatsS[f] = new Material(bodyMatS); fadeMatsS[f].renderQueue = 3059; fadeMatsS[f].color = new Color(1f, 1f, 1f, fadeA[f]);
                fadeMeshes[f] = new Mesh(); fadeMeshes[f].MarkDynamic();
                fadeV[f] = new Vector3[N * 2]; fadeUV[f] = new Vector2[N * 2]; fadeCol[f] = new Color32[N * 2];
            }
            eyeMat = Mat(GlowTex(), ShaderDatabase.MoteGlow, 3070);
            pathMat = Mat(PathTex(), ShaderDatabase.TransparentPostLight, 2513);
        }

        static Texture2D Tex(FeederTex f)
        {
            var px = new Color32[f.W * f.H];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(f.Px[i * 4], f.Px[i * 4 + 1], f.Px[i * 4 + 2], f.Px[i * 4 + 3]);
            return Finish(px, f.W, f.H);
        }

        static Material Mat(Texture2D t, Shader s, int queue)
        {
            var m = new Material(s);
            m.mainTexture = t;
            m.renderQueue = queue;
            return m;
        }

        static float VNoise(float x, float y)
        {
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
            float a = noiseTab[(y0 & 255) * 256 + (x0 & 255)], b = noiseTab[(y0 & 255) * 256 + ((x0 + 1) & 255)];
            float c = noiseTab[((y0 + 1) & 255) * 256 + (x0 & 255)], d = noiseTab[((y0 + 1) & 255) * 256 + ((x0 + 1) & 255)];
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        static float Fbm(float x, float y)
        {
            return VNoise(x, y) * 0.5f + VNoise(x * 2.1f + 13f, y * 2.1f) * 0.27f + VNoise(x * 4.3f, y * 4.3f + 7f) * 0.15f + VNoise(x * 8.7f + 3f, y * 8.7f) * 0.08f;
        }

        static float S(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3 - 2 * t); }

        static Texture2D Finish(Color32[] px, int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, true);
            t.SetPixels32(px);
            t.wrapMode = TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Trilinear;
            t.Apply(true, false);
            return t;
        }

        static Texture2D GlowTex()
        {
            const int S0 = 64;
            var px = new Color32[S0 * S0];
            for (int y = 0; y < S0; y++)
                for (int x = 0; x < S0; x++)
                {
                    float dx = x / (float)(S0 - 1) * 2f - 1f, dy = y / (float)(S0 - 1) * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(Mathf.Exp(-d * d * 6f) * 1.2f);
                    px[y * S0 + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            return Finish(px, S0, S0);
        }

        static Texture2D PathTex()
        {
            const int W = 64, H = 256;
            var px = new Color32[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = Mathf.Abs(x / (float)(W - 1) * 2f - 1f), v = y / (float)(H - 1);
                    float a = S(1f, 0.4f, u) * S(0f, 0.08f, v) * S(1f, 0.6f, v) * (0.55f + 0.45f * Fbm(x * 0.2f, y * 0.06f));
                    px[y * W + x] = new Color32(240, 246, 250, (byte)(Mathf.Clamp01(a) * 255));
                }
            return Finish(px, W, H);
        }
    }
}
