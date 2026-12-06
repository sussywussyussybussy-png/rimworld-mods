// How the Feeder looks, drawn every frame (top-down, all procedural, in the spirit of the giant shadows Waves draws
// under its sea, but far bigger and alive). Under the water it is a soft, blurred silhouette of a four-finned
// hammerhead eel: the crossbar of the hammer, the long eel body bending with a wave that runs down it to a whipping
// tail, two pairs of swept-back fins flexing with the stroke - darker and sharper the nearer it is to the surface,
// faint and wide when it is deep. Where the shadow would lie over land it is pulled in to the water's edge. What breaks
// the surface (the hammer and the neck behind it; one fin in the sweep and the pin) is drawn in full from the textures
// FeederArt paints on a background thread. Telegraphs on the water for every attack, props (the carcass it swings and
// throws, the stones it spits), ripples, and blood clouding the water where it ate.
//
// Engine note: a queued DrawMesh keeps a reference to its Material and Mesh, so anything drawn several times a frame
// with different alphas uses one material per alpha step, and every mesh drawn in a frame is its own Mesh. Strips are
// wound the same way as the Devil Whale's (which are known to show).
using System;
using System.Collections.Generic;
using System.Threading;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    [StaticConstructorOnStartup]
    public static class FeederDrawer
    {
        // The surfaced art and the breach's water are painted (FeederPaint) on a background thread as soon as the game
        // has loaded; if the Feeder somehow shows itself first, that frame waits for the painting to finish.
        static FeederDrawer()
        {
            artThread = new Thread(PaintBright);
            artThread.IsBackground = true;
            artThread.Priority = System.Threading.ThreadPriority.BelowNormal;
            artThread.Start();
        }

        const int N = 72;                 // body samples
        const int NB = 36;                // hammer samples (tip to tip)
        const int M = 20;                 // fin samples
        const int Limbs = FeederArt.LimbPairs * 2;
        const int Steps = 10;             // alpha steps for materials drawn many times a frame

        // ---- materials and textures
        static bool small;
        static Material shadowMat, haloMat, hamShadowMat, hamHaloMat, limbShadowMat, limbHaloMat, laneMat, eyeMat, stoneMat, carcassMat;
        static Material[] ringMats, rippleMats, bloodMats, darkMats, crackMats, finBrightMats;
        static Material bodyMat, hammerMat, hammerOpenMat, bodyMatS, hammerMatS, hammerOpenMatS;
        static Material foamHamA, foamHamB, foamBodyA, foamBodyB, foamHamAS, foamHamBS;
        static Material[] washMats, washBodyMats, sprayMatsA, sprayMatsB, swellMats, burstMats, swellMatsS, burstMatsS, boilMatsA, boilMatsB;
        const int Fades = 5;
        static readonly float[] fadeA = { 0.8f, 0.6f, 0.42f, 0.26f, 0.12f };
        static readonly Material[] fadeMatsS = new Material[Fades];
        static readonly Material[] fadeMats = new Material[Fades];
        static Thread artThread;
        static volatile bool artDone;
        static string artError;
        static FeederSkin skinN, skinS;
        static FeederTex foamHamTexAS, foamHamTexBS, swellTexS, burstTexS;
        static FeederTex finTex, foamHamTexA, foamHamTexB, foamBodyTexA, foamBodyTexB, swellTex, burstTex, washTex, washBodyTex, sprayTexA, sprayTexB, boilTexA, boilTexB, rippleTex;
        static bool brightFailed;

        // ---- meshes and their buffers (one Mesh per draw)
        static Mesh coreMesh, haloMesh, hamCore, hamHalo, hamBright, bodyBright, foamHamMesh, foamBodyMesh, swellMesh, burstMesh, sinkMesh;
        static readonly Vector3[] xhv = new Vector3[NB * 2], xbv = new Vector3[N * 2];
        static readonly Vector2[] xhuv = new Vector2[NB * 2], xbuv = new Vector2[N * 2];
        static readonly Mesh[] fadeMesh = new Mesh[Fades];
        static readonly Mesh[] limbCore = new Mesh[Limbs], limbHalo = new Mesh[Limbs], limbBright = new Mesh[Limbs];
        static readonly Vector3[] cv = new Vector3[N * 2], hv = new Vector3[N * 2], bv = new Vector3[N * 2];
        static readonly Vector2[] cuv = new Vector2[N * 2], huv = new Vector2[N * 2], buv = new Vector2[N * 2];
        static readonly Vector3[] hcv = new Vector3[NB * 2], hhv = new Vector3[NB * 2], hbv = new Vector3[NB * 2];
        static readonly Vector2[] hcuv = new Vector2[NB * 2], hhuv = new Vector2[NB * 2], hbuv = new Vector2[NB * 2];
        static readonly Vector3[][] fv = { new Vector3[N * 2], new Vector3[N * 2], new Vector3[N * 2], new Vector3[N * 2], new Vector3[N * 2] };
        static readonly Vector2[][] fuv = { new Vector2[N * 2], new Vector2[N * 2], new Vector2[N * 2], new Vector2[N * 2], new Vector2[N * 2] };
        static readonly Vector3[][] lcv = new Vector3[Limbs][], lhv = new Vector3[Limbs][], lbv = new Vector3[Limbs][];
        static readonly Vector2[][] lcuv = new Vector2[Limbs][], lhuv = new Vector2[Limbs][], lbuv = new Vector2[Limbs][];
        static readonly int[] bodyTris = new int[(N - 1) * 6], hamTris = new int[(NB - 1) * 6], limbTris = new int[M * 6];
        static readonly Color32[] bodyWhite = White(N * 2), hamWhite = White(NB * 2), limbWhite = White((M + 1) * 2);
        static Color32[] White(int n) { var c = new Color32[n]; for (int i = 0; i < n; i++) c[i] = new Color32(255, 255, 255, 255); return c; }
        static readonly Vector3[] pts = new Vector3[M + 1];
        static readonly float[] wid = new float[M + 1];
        // Smoothed "over water" factors (1 = all water) for the shadow's edges, the hammer and each fin sample.
        static readonly float[] clipL = new float[N], clipR = new float[N], clipH = new float[NB];
        static readonly float[][] clipLimb = new float[Limbs][];

        static float clock, lastReal;      // game-speed clock (stops when paused) for ripples and blood

        static void Tris(int[] tris, int n)
        {
            for (int i = 0; i < n - 1; i++)
            {
                int a = i * 2;
                tris[i * 6] = a; tris[i * 6 + 1] = a + 2; tris[i * 6 + 2] = a + 1;
                tris[i * 6 + 3] = a + 1; tris[i * 6 + 4] = a + 2; tris[i * 6 + 5] = a + 3;
            }
        }

        static void Ensure()
        {
            if (small) return;
            small = true;
            Tris(bodyTris, N); Tris(hamTris, NB); Tris(limbTris, M + 1);
            coreMesh = NewMesh(); haloMesh = NewMesh(); hamCore = NewMesh(); hamHalo = NewMesh(); hamBright = NewMesh(); bodyBright = NewMesh();
            foamHamMesh = NewMesh(); foamBodyMesh = NewMesh(); swellMesh = NewMesh(); burstMesh = NewMesh(); sinkMesh = NewMesh();
            for (int f = 0; f < Fades; f++) fadeMesh[f] = NewMesh();
            for (int l = 0; l < Limbs; l++)
            {
                limbCore[l] = NewMesh(); limbHalo[l] = NewMesh(); limbBright[l] = NewMesh();
                lcv[l] = new Vector3[(M + 1) * 2]; lhv[l] = new Vector3[(M + 1) * 2]; lbv[l] = new Vector3[(M + 1) * 2];
                lcuv[l] = new Vector2[(M + 1) * 2]; lhuv[l] = new Vector2[(M + 1) * 2]; lbuv[l] = new Vector2[(M + 1) * 2];
                clipLimb[l] = new float[M + 1];
            }
            Texture2D body = Tex(FeederArt.ShadowBody()), ham = Tex(FeederArt.ShadowHammer()), limb = Tex(FeederArt.ShadowLimb());
            shadowMat = Mat(body, ShaderDatabase.Transparent, 2512);
            airMat = Mat(body, ShaderDatabase.Transparent, 3057);
            airMesh = NewMesh();
            haloMat = Mat(body, ShaderDatabase.Transparent, 2512);
            hamShadowMat = Mat(ham, ShaderDatabase.Transparent, 2512);
            hamHaloMat = Mat(ham, ShaderDatabase.Transparent, 2512);
            limbShadowMat = Mat(limb, ShaderDatabase.Transparent, 2512);
            limbHaloMat = Mat(limb, ShaderDatabase.Transparent, 2512);
            ringMats = Stepped(Tex(FeederArt.Ring(false)), ShaderDatabase.TransparentPostLight, 2514, new Color(1f, 0.86f, 0.82f));
            rippleMats = Stepped(Tex(FeederPaint.Ripple()), ShaderDatabase.TransparentPostLight, 2513, Color.white);
            bloodMats = Stepped(Tex(FeederArt.Blood()), ShaderDatabase.Transparent, 2513, Color.white);
            darkMats = Stepped(Tex(FeederArt.Dark()), ShaderDatabase.Transparent, 2513, Color.white);
            crackMats = Stepped(Tex(FeederArt.Cracks()), ShaderDatabase.Transparent, 2513, Color.white);
            laneMat = Mat(Tex(FeederArt.Lane()), ShaderDatabase.TransparentPostLight, 2513);
            eyeMat = Mat(Tex(FeederArt.Glow()), ShaderDatabase.MoteGlow, 3070);
            stoneMat = Mat(Tex(FeederArt.Stone()), ShaderDatabase.Transparent, 3066);
            carcassMat = Mat(Tex(FeederArt.Carcass()), ShaderDatabase.Transparent, 3066);
            ResetClips();
        }

        static void PaintBright()
        {
            try
            {
                skinN = FeederPaint.Skin(false); skinS = FeederPaint.Skin(true); finTex = FeederPaint.Fin();
                foamHamTexA = FeederPaint.HammerWater(0, 1, false); foamHamTexB = FeederPaint.HammerWater(0, 2, false);
                foamHamTexAS = FeederPaint.HammerWater(0, 1, true); foamHamTexBS = FeederPaint.HammerWater(0, 2, true);
                swellTexS = FeederPaint.HammerWater(1, 1, true); burstTexS = FeederPaint.HammerWater(2, 1, true);
                swellTex = FeederPaint.HammerWater(1, 1, false); burstTex = FeederPaint.HammerWater(2, 1, false);
                foamBodyTexA = FeederPaint.BodyFoam(1); foamBodyTexB = FeederPaint.BodyFoam(2);
                washTex = FeederPaint.HammerWash(); washBodyTex = FeederPaint.BodyWash();
                sprayTexA = FeederPaint.Spray(1); sprayTexB = FeederPaint.Spray(2);
                boilTexA = FeederPaint.Boil(1); boilTexB = FeederPaint.Boil(2);
            }
            catch (Exception e) { artError = e.ToString(); }
            finally { artDone = true; }
        }

        // Its surfaced skin, or its hammer, for its carcass (Carcass.cs).
        public static Texture2D CarcassTex(bool scarred, bool hammer)
        {
            Ensure();
            if (!Bright(true)) return null;
            Material m = hammer ? (scarred && hammerMatS != null ? hammerMatS : hammerMat) : (scarred && bodyMatS != null ? bodyMatS : bodyMat);
            return m == null ? null : m.mainTexture as Texture2D;
        }

        // The surfaced materials, once the art is painted (waits for it only if something must be shown now).
        static bool Bright(bool needNow)
        {
            if (bodyMat != null) return true;
            if (brightFailed) return false;
            if (!artDone)
            {
                if (!needNow) return false;
                if (artThread != null) artThread.Join();
            }
            if (artError != null || skinN == null || skinS == null || boilTexB == null) { brightFailed = true; Log.Error("[Open Seas] painting the Feeder failed: " + artError); return false; }
            hammerMat = Mat(Tex(skinN.hammer), ShaderDatabase.Transparent, 3062);
            hammerOpenMat = Mat(Tex(skinN.hammerOpen), ShaderDatabase.Transparent, 3063);
            Material body = Mat(Tex(skinN.body), ShaderDatabase.Transparent, 3060);
            hammerMatS = Mat(Tex(skinS.hammer), ShaderDatabase.Transparent, 3062);
            hammerOpenMatS = Mat(Tex(skinS.hammerOpen), ShaderDatabase.Transparent, 3063);
            bodyMatS = Mat(Tex(skinS.body), ShaderDatabase.Transparent, 3060);
            for (int f = 0; f < Fades; f++)
            {
                fadeMats[f] = new Material(body); fadeMats[f].renderQueue = 3059; fadeMats[f].color = new Color(1f, 1f, 1f, fadeA[f]);
                fadeMatsS[f] = new Material(bodyMatS); fadeMatsS[f].renderQueue = 3059; fadeMatsS[f].color = new Color(1f, 1f, 1f, fadeA[f]);
            }
            finBrightMats = Stepped(Tex(finTex), ShaderDatabase.Transparent, 3058, Color.white);
            // the water it breaks
            foamHamA = Mat(Tex(foamHamTexA), ShaderDatabase.Transparent, 3052);
            foamHamB = Mat(Tex(foamHamTexB), ShaderDatabase.Transparent, 3053);
            foamHamAS = Mat(Tex(foamHamTexAS), ShaderDatabase.Transparent, 3052);
            foamHamBS = Mat(Tex(foamHamTexBS), ShaderDatabase.Transparent, 3053);
            swellMatsS = Stepped(Tex(swellTexS), ShaderDatabase.TransparentPostLight, 2515, Color.white);
            burstMatsS = Stepped(Tex(burstTexS), ShaderDatabase.TransparentPostLight, 2516, Color.white);
            foamHamTexAS = foamHamTexBS = swellTexS = burstTexS = null;
            foamBodyA = Mat(Tex(foamBodyTexA), ShaderDatabase.Transparent, 3050);
            foamBodyB = Mat(Tex(foamBodyTexB), ShaderDatabase.Transparent, 3051);
            swellMats = Stepped(Tex(swellTex), ShaderDatabase.TransparentPostLight, 2515, Color.white);
            burstMats = Stepped(Tex(burstTex), ShaderDatabase.TransparentPostLight, 2516, Color.white);
            washMats = Stepped(Tex(washTex), ShaderDatabase.Transparent, 3065, Color.white);
            washBodyMats = Stepped(Tex(washBodyTex), ShaderDatabase.Transparent, 3061, Color.white);
            sprayMatsA = Stepped(Tex(sprayTexA), ShaderDatabase.Transparent, 3068, Color.white);
            sprayMatsB = Stepped(Tex(sprayTexB), ShaderDatabase.Transparent, 3068, Color.white);
            boilMatsA = Stepped(Tex(boilTexA), ShaderDatabase.Transparent, 2513, Color.white);
            boilMatsB = Stepped(Tex(boilTexB), ShaderDatabase.Transparent, 2514, Color.white);
            skinN = skinS = null;
            finTex = foamHamTexA = foamHamTexB = foamBodyTexA = foamBodyTexB = swellTex = burstTex = washTex = washBodyTex = sprayTexA = sprayTexB = boilTexA = boilTexB = null;
            bodyMat = body;                 // last: this is what says the surfaced materials are ready
            return true;
        }

        // ---- breaking the surface
        static float lastSurface = -1f, breachClock = -99f, sinkClock = -99f;
        static readonly float[] sprayRot = new float[9], spraySize = new float[9];

        // Called every frame: notices the moment it breaks the surface (and the moment it goes under again).
        static void TrackBreach(FeederSea f, Map map, CellRect sea)
        {
            if (lastSurface <= 0f && f.surface > 0f)
            {
                breachClock = clock;
                for (int q = 0; q < 9; q++) { sprayRot[q] = Rand.Range(0f, 360f); spraySize[q] = Rand.Range(0.75f, 1.3f); }
                if (!Find.TickManager.Paused && map == Find.CurrentMap)
                {
                    Vector3 c, t, sd;
                    f.HammerFrame(out c, out t, out sd);
                    // it bursts through: white water racing out from along the whole crossbar, spray flung high
                    for (int q = 0; q < 7; q++)
                    {
                        float b = -0.9f + 0.3f * q;
                        if (f.Scarred && b < FeederSea.StumpB) continue;
                        Vector3 p = f.HammerPoint(b);
                        if (Water(map, sea, p)) WaterBreak.Splash(map, p, 4.5f, 1f);
                    }
                    for (int q = 0; q < 8; q++)
                    {
                        float b = Rand.Range(f.Scarred ? FeederSea.StumpB : -0.95f, 0.95f);
                        Vector3 p = f.HammerPoint(b) + t * Rand.Range(-0.55f, 0.55f) * FeederArt.HammerThickAt(b);
                        if (Water(map, sea, p) && p.ToIntVec3().ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(p, map, Rand.Range(3f, 6.5f), Rand.Range(5f, 10f));
                    }
                }
            }
            else if (lastSurface > 0f && f.surface <= 0f)
            {
                sinkClock = clock;
                // and the sea closes over it as it goes under
                if (!Find.TickManager.Paused && map == Find.CurrentMap)
                    for (int q = 0; q < 4; q++)
                    {
                        Vector3 p = f.HammerPoint(-0.75f + 0.5f * q);
                        if (Water(map, sea, p)) WaterBreak.Splash(map, p, 3.5f, 0.55f);
                    }
            }
            lastSurface = f.surface;
        }

        // The water over the hammer: humping up pale just before it breaks through, and the ring of foam thrown out
        // when it does (and a fainter one closing over it as it goes under).
        static void BreachWater(FeederSea f, float yDark)
        {
            if (f.surface <= 0f && f.surface > -0.45f && f.surfaceTarget > f.surface + 0.01f)
            {
                Material sw = Step(f.Scarred ? swellMatsS : swellMats, FeederArt.S(-0.45f, 0f, f.surface) * 0.85f);
                if (sw != null)
                {
                    BuildHammer(f, swellMesh, xhv, xhuv, yDark + 0.0019f, FeederPaint.FoamThickMul, FeederPaint.FoamSpanMul, false, false, true, false);
                    Graphics.DrawMesh(swellMesh, Matrix4x4.identity, sw, 0);
                }
            }
            // (the burst as it breaks through, and the water closing over it as it goes under: WaterBreak.Splash, from TrackBreach)
        }

        // The hammer and the neck standing through the surface, reported to WaterBreak: the bow wave piled against the
        // hammer's front and pouring round its tips, the wake, the V, the spray. Near the surface but still under, the
        // water humps over it a little (a weaker cut).
        static void Cuts(FeederSea f, Map map, bool up, float neckEnd, float yDark)
        {
            Vector3 c, t, sd;
            f.HammerFrame(out c, out t, out sd);
            float k = up ? Mathf.Clamp01(f.surface * 4f + 0.25f) : Mathf.Clamp01((f.surface + 0.3f) / 0.3f) * 0.3f;
            if (f.air > 0.01f) k *= 1f - Mathf.Clamp01(f.air * 4f);           // leaping clear of it
            float half = FeederArt.HammerSpan * 0.5f * (f.Scarred ? 0.85f : 1f);
            WaterBreak.Cut(map, -2001, c, t, FeederArt.HammerThick * 0.5f, FeederArt.HammerThick * 0.5f + 0.8f, half, 7f, 3f, 1.4f, k, yDark + 0.003f);
            if (up && neckEnd > FeederArt.BodyStart + 2f)
            {
                float s0 = FeederArt.BodyStart + FeederArt.HammerThick * 0.4f, s1 = neckEnd, sm = (s0 + s1) * 0.5f;
                Vector3 np, nt;
                f.Spine(sm, out np, out nt);
                WaterBreak.Cut(map, -2002, np, nt, (s1 - s0) * 0.5f, (s1 - s0) * 0.5f, FeederArt.WidthAt(sm) * 0.5f, 2f, 2f, 0.5f, Mathf.Clamp01(f.surface * 5f), yDark + 0.0028f);
            }
        }
        static readonly Vector3[] hbv2 = new Vector3[NB * 2], hsv2 = new Vector3[NB * 2];
        static readonly Vector2[] hbuv2 = new Vector2[NB * 2], hsuv2 = new Vector2[NB * 2];

        // Plumes of spray thrown up along the hammer as it bursts through.
        static void Spray(FeederSea f, float y)
        {
            float age = (clock - breachClock) / 0.85f;
            if (age < 0f || age >= 1f) return;
            float ez = 1f - (1f - age) * (1f - age);
            Vector3 c, t, sd;
            f.HammerFrame(out c, out t, out sd);
            float lift = f.Lift(0f);
            for (int q = 0; q < 9; q++)
            {
                float b = -0.9f + 0.225f * q;
                if (f.Scarred && b < FeederSea.StumpB) continue;
                Material m = Step(q % 2 == 0 ? sprayMatsA : sprayMatsB, (1f - age) * 0.95f);
                if (m == null) continue;
                Vector3 p = f.HammerPoint(b) + t * ((q % 2 == 0 ? 1f : -1f) * FeederArt.HammerThickAt(b) * 0.42f * (1f + 0.5f * ez));
                p.z += lift;
                float sz = (3.5f + 6.5f * ez) * spraySize[q];
                DrawQuad(m, new Vector3(p.x, y, p.z), Quaternion.AngleAxis(sprayRot[q], Vector3.up) * Vector3.forward, sz, sz);
            }
        }

        static Mesh airMesh;
        static Material airMat;
        static readonly Vector3[] av = new Vector3[N * 2];
        static readonly Vector2[] auv = new Vector2[N * 2];
        static bool forceLift;

        static Mesh NewMesh() { var m = new Mesh(); m.MarkDynamic(); return m; }

        // Its tail as it really looks, for under the sea, where nothing hides it: slate-dark eel skin, lit along the
        // round of its back, with a rust seam down the spine, faint rings where it bends, and mottling. The texture
        // runs the length of the body the way the shadow's does (top row = BodyStart), but only the tail is drawn with it.
        static Material tailMat;
        static Material TailMat()
        {
            if (tailMat != null) return tailMat;
            const int W = 64, H = 1024;
            var px = new Color32[W * H];
            float span = FeederArt.BodyLength - FeederArt.BodyStart;
            Color sl1 = new Color(0.41f, 0.44f, 0.5f), sl2 = new Color(0.27f, 0.29f, 0.35f), sl3 = new Color(0.16f, 0.18f, 0.22f);
            Color seam = new Color(0.55f, 0.23f, 0.18f), seamD = new Color(0.2f, 0.08f, 0.09f);
            for (int y = 0; y < H; y++)
            {
                float v = (y + 0.5f) / H, s = FeederArt.BodyStart + (1f - v) * span;
                float tip = Mathf.Clamp01((FeederArt.BodyLength - s) / 6f);
                for (int x = 0; x < W; x++)
                {
                    float u = (x + 0.5f) / W * 2f - 1f, au = Mathf.Abs(u);
                    float round = Mathf.Sqrt(Mathf.Max(0f, 1f - au * au));
                    float n = LeviathanArt.Fbm(u * 2.2f + 3f, s * 0.45f), fine = LeviathanArt.Fbm(u * 7f, s * 2.4f + 11f);
                    Color c = Color.Lerp(sl3, sl2, round);
                    c = Color.Lerp(c, sl1, Mathf.Pow(round, 3f) * (0.45f + 0.35f * n));
                    c *= 0.86f + 0.24f * fine;
                    // rings where it bends, fading toward the tip
                    float ring = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(s * 5.2f + u * 0.6f), 10f) * 0.35f * tip;
                    c = Color.Lerp(c, sl3 * 0.7f, ring);
                    // the seam down its spine
                    float sk = Mathf.Clamp01(1f - au / 0.09f);
                    c = Color.Lerp(c, Color.Lerp(seamD, seam, 0.4f + 0.6f * n), sk * 0.9f);
                    // a sheen along the back, and a darker rim at the edge
                    c += new Color(0.55f, 0.62f, 0.7f) * (Mathf.Exp(-(u + 0.32f) * (u + 0.32f) / 0.02f) * 0.22f * (0.6f + 0.4f * fine));
                    c = Color.Lerp(c, sl3 * 0.55f, Mathf.Clamp01((au - 0.82f) / 0.18f) * 0.8f);
                    c.a = Mathf.Clamp01((1f - au) * 14f);
                    px[y * W + x] = c;
                }
            }
            tailMat = Mat(Deep.MakeTex(px, W, H), ShaderDatabase.Transparent, 3057);
            return tailMat;
        }

        static Material Mat(Texture2D t, Shader s, int queue)
        {
            var m = new Material(s);
            m.mainTexture = t;
            m.renderQueue = queue;
            return m;
        }

        static Material[] Stepped(Texture2D t, Shader s, int queue, Color c)
        {
            var r = new Material[Steps];
            for (int i = 0; i < Steps; i++) { r[i] = Mat(t, s, queue); r[i].color = new Color(c.r, c.g, c.b, (i + 1) / (float)Steps); }
            return r;
        }

        static Material Step(Material[] mats, float a)
        {
            if (mats == null) return null;
            int i = Mathf.Clamp(Mathf.RoundToInt(a * Steps) - 1, -1, Steps - 1);
            return i < 0 ? null : mats[i];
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

        static void ResetClips()
        {
            for (int i = 0; i < N; i++) clipL[i] = clipR[i] = 0f;
            for (int i = 0; i < NB; i++) clipH[i] = 0f;
            for (int l = 0; l < Limbs; l++) if (clipLimb[l] != null) for (int j = 0; j <= M; j++) clipLimb[l][j] = 0f;
        }

        // A new visit: forget the last one's ripples, blood and edge state.
        public static void Forget()
        {
            ripples.Clear(); bloods.Clear();
            lastSurface = -1f; breachClock = sinkClock = -99f;
            if (small) ResetClips();
        }

        // ------------------------------------------------------------------ frame
        public static void Draw(FeederSea f)
        {
            Ensure();
            Map map = f.map;
            float real = Time.realtimeSinceStartup;
            float dt = Mathf.Min(Mathf.Max(0f, real - lastReal), 0.1f);
            lastReal = real;
            float gs = Find.TickManager.Paused ? 0f : Find.TickManager.TickRateMultiplier;
            clock += dt * gs;
            float time = Find.TickManager.TicksGame / 60f;            // the same clock the hit tests use
            float yDark = AltitudeLayer.TerrainScatter.AltitudeFor() + 0.0058f;
            float yBright = AltitudeLayer.Pawn.AltitudeFor() + 0.36f;
            float depth = Mathf.Clamp01(-f.surface);
            float air = f.air;
            float coreA = Mathf.Lerp(0.9f, 0.42f, Mathf.Pow(depth, 0.8f)) * (1f - 0.45f * air);
            float haloW = 1.3f + 0.3f * depth;
            // Under the sea there is no surface for it to be above or below: all of it is drawn in full, always (as
            // in the leap, when all of it shows), and the dark shape is only its soft shadow on the floor under it.
            bool deep = f.Under;
            deepNow = deep;
            if (deep) { coreA = 0.3f * f.DeepShown; haloW = 1.45f; }
            float edgeRate = Mathf.Max(dt * 3f, 0.02f);
            CellRect sea = Bands.SeaRect(map);

            // ---- the shadow: fins, then the body, then the hammer; a soft wider halo under each (the blur)
            shadowMat.color = new Color(1f, 1f, 1f, coreA);
            haloMat.color = new Color(1f, 1f, 1f, coreA * 0.34f);
            hamShadowMat.color = new Color(1f, 1f, 1f, coreA);
            hamHaloMat.color = new Color(1f, 1f, 1f, coreA * 0.34f);
            limbShadowMat.color = new Color(1f, 1f, 1f, coreA * 0.95f);
            limbHaloMat.color = new Color(1f, 1f, 1f, coreA * 0.3f);
            for (int pair = 0; pair < FeederArt.LimbPairs; pair++)
                for (int k = 0; k < 2; k++)
                {
                    int side = k == 0 ? -1 : 1, l = pair * 2 + k;
                    f.LimbPose(pair, side, time, pts, wid, M);
                    float[] clip = clipLimb[l];
                    for (int j = 0; j <= M; j++) clip[j] = Mathf.MoveTowards(clip[j], Water(map, sea, pts[j]) ? 1f : 0f, edgeRate);
                    BuildLimb(limbHalo[l], lhv[l], lhuv[l], yDark - 0.0006f, haloW, clip);
                    Graphics.DrawMesh(limbHalo[l], Matrix4x4.identity, limbHaloMat, 0);
                    BuildLimb(limbCore[l], lcv[l], lcuv[l], yDark - 0.0003f, 1f, clip);
                    Graphics.DrawMesh(limbCore[l], Matrix4x4.identity, limbShadowMat, 0);
                }
            UpdateBodyClip(f, map, sea, time, edgeRate);
            BuildBody(f, haloMesh, hv, huv, FeederArt.BodyStart, FeederArt.BodyLength + 1.5f, yDark - 0.0001f, haloW, false, time, true);
            Graphics.DrawMesh(haloMesh, Matrix4x4.identity, haloMat, 0);
            BuildBody(f, coreMesh, cv, cuv, FeederArt.BodyStart, FeederArt.BodyLength, yDark, 1f, false, time, true);
            Graphics.DrawMesh(coreMesh, Matrix4x4.identity, shadowMat, 0);
            UpdateHammerClip(f, map, sea, edgeRate);
            BuildHammer(f, hamHalo, hhv, hhuv, yDark + 0.0001f, haloW, 1.06f, false, true);
            Graphics.DrawMesh(hamHalo, Matrix4x4.identity, hamHaloMat, 0);
            BuildHammer(f, hamCore, hcv, hcuv, yDark + 0.0002f, 1f, 1f, false, true);
            Graphics.DrawMesh(hamCore, Matrix4x4.identity, hamShadowMat, 0);

            // ---- what has broken the surface
            bool up = deep || f.surface > 0f;
            float neckEnd = up ? Mathf.Lerp(3f, 15f, f.surface) : FeederArt.BodyStart;
            if (up && air > 0.01f) neckEnd = Mathf.Lerp(neckEnd, FeederArt.BrightEnd, Mathf.Clamp01(air * 4f));      // the leap: all of it shows
            if (deep) neckEnd = FeederArt.BrightEnd;
            bool finSweep = !deep && f.sweepAngle > 4f;          // (under the sea all four fins are drawn in full, below)
            bool finPin = f.Pinning && f.PinReach() > 0.02f;
            bool holding = f.Holding;
            if (!deep) TrackBreach(f, map, sea);
            if (Bright(up || finSweep || finPin))
            {
                if (!deep) BreachWater(f, yDark);
                if (finSweep)
                {
                    Material lm = Step(finBrightMats, Mathf.Clamp01(f.sweepAngle / 35f));
                    if (lm != null)
                    {
                        int l = f.sweepSide > 0 ? 1 : 0;
                        f.LimbPose(0, f.sweepSide, time, pts, wid, M);
                        BuildLimb(limbBright[l], lbv[l], lbuv[l], yBright - 0.004f, 1.05f, null);
                        Graphics.DrawMesh(limbBright[l], Matrix4x4.identity, lm, 0);
                    }
                }
                if (finPin && !deep)
                {
                    Material lm = Step(finBrightMats, Mathf.Clamp01(f.PinReach() * 1.4f));
                    if (lm != null)
                    {
                        int l = 2 + (f.pinSide > 0 ? 1 : 0);
                        f.LimbPose(1, f.pinSide, time, pts, wid, M);
                        for (int j = 0; j <= M; j++) pts[j].z += f.PinLift(j / (float)M);
                        BuildLimb(limbBright[l], lbv[l], lbuv[l], yBright - 0.003f, 1.05f, null);
                        Graphics.DrawMesh(limbBright[l], Matrix4x4.identity, lm, 0);
                    }
                }
                if (up && (deep || air > 0.01f))
                {
                    // In the air: the long dark tail behind the plated front, and all four fins, streaming.
                    // (And under the sea, where all of it is always there to see.)
                    float ak = deep ? f.DeepShown : Mathf.Clamp01(air * 4f);
                    Material tm = deep ? TailMat() : airMat;          // under the sea: the tail as it looks, not its shadow
                    tm.color = new Color(1f, 1f, 1f, ak);
                    forceLift = true;
                    BuildBody(f, airMesh, av, auv, 18f, FeederArt.BodyLength, yBright - 0.003f, 1f, false, time, false);
                    forceLift = false;
                    Graphics.DrawMesh(airMesh, Matrix4x4.identity, tm, 0);
                    Material am = Step(finBrightMats, ak);
                    if (am != null)
                        for (int pair = 0; pair < FeederArt.LimbPairs; pair++)
                            for (int k = 0; k < 2; k++)
                            {
                                int side = k == 0 ? -1 : 1, l = pair * 2 + k;
                                f.LimbPose(pair, side, time, pts, wid, M);
                                float lz = f.Lift(FeederArt.LimbRoot[pair]);
                                for (int j = 0; j <= M; j++) pts[j].z += lz;
                                if (deep && finPin && pair == 1 && side == f.pinSide)
                                    for (int j = 0; j <= M; j++) pts[j].z += f.PinLift(j / (float)M);       // the fin raised over its prey
                                BuildLimb(limbBright[l], lbv[l], lbuv[l], yBright - 0.004f, 1.05f, null);
                                Graphics.DrawMesh(limbBright[l], Matrix4x4.identity, am, 0);
                            }
                }
                if (up)
                {
                    // The neck behind the hammer, fading into the water over its last five tiles.
                    bool scar = f.Scarred;
                    float shown = deep ? f.DeepShown : Mathf.Clamp01(f.surface * 6f);
                    float solidEnd = Mathf.Max(FeederArt.BodyStart + 0.2f, neckEnd - 5f);
                    // (the water breaking round the hammer and the neck: WaterBreak, from Cuts() below)
                    BuildBody(f, bodyBright, bv, buv, FeederArt.BodyStart, solidEnd, yBright, 1f, true, time, false);
                    // The neck comes up out of the water with the hammer (shown), not all at once: at the moment of
                    // breaking through it used to appear whole, a pale sheet in steps down the back, and vanish as
                    // suddenly whenever the hammer dipped under again.
                    Material bm = scar ? bodyMatS : bodyMat;
                    bm.color = new Color(1f, 1f, 1f, shown);
                    Graphics.DrawMesh(bodyBright, Matrix4x4.identity, bm, 0);
                    Material[] fades = scar ? fadeMatsS : fadeMats;
                    for (int k = 0; k < Fades; k++)
                    {
                        float f0 = Mathf.Lerp(solidEnd, neckEnd, k / (float)Fades), f1 = Mathf.Lerp(solidEnd, neckEnd, (k + 1) / (float)Fades);
                        if (f1 - f0 < 0.05f) continue;
                        BuildBody(f, fadeMesh[k], fv[k], fuv[k], f0 - 0.02f, f1, yBright - 0.0005f * (k + 1), 1f, true, time, false);
                        fades[k].color = new Color(1f, 1f, 1f, fadeA[k] * shown);
                        Graphics.DrawMesh(fadeMesh[k], Matrix4x4.identity, fades[k], 0);
                    }
                    // The hammer itself, its maw opening along the front.
                    Material hm = scar ? hammerMatS : hammerMat, hom = scar ? hammerOpenMatS : hammerOpenMat;
                    BuildHammer(f, hamBright, hbv, hbuv, yBright + 0.004f, 1f, 1f, true, false, true, false);
                    hm.color = new Color(1f, 1f, 1f, shown);
                    Graphics.DrawMesh(hamBright, Matrix4x4.identity, hm, 0);
                    if (f.jaw > 0.01f)
                    {
                        hom.color = new Color(1f, 1f, 1f, Mathf.Clamp01(f.jaw * 1.5f) * shown);
                        Graphics.DrawMesh(hamBright, Matrix4x4.identity, hom, 0);
                    }
                    // Just through: the sea still sheeting off its back, and spray flung up along the hammer.
                    float wet = deep ? 0f : 1f - (clock - breachClock) / 2.2f;
                    if (wet > 0f)
                    {
                        Material wm = Step(washMats, wet * 0.9f * shown), wb = Step(washBodyMats, wet * 0.9f * shown);
                        if (wm != null) Graphics.DrawMesh(hamBright, Matrix4x4.identity, wm, 0);
                        if (wb != null) Graphics.DrawMesh(bodyBright, Matrix4x4.identity, wb, 0);
                    }
                    Eyes(f, yBright + 0.01f, real);
                }
            }
            if (deep)
            {
                // No waterline to break: no bow wave, wake or ripples (WaterBreak is never told of it down here). The
                // warnings and the stones' shadows are laid over the floor's weed and coral, where they can be seen.
                float yMark = AltitudeLayer.MoteLow.AltitudeFor();
                if (holding) Carcass(f, yBright + 0.02f, yMark);
                Telegraphs(f, yMark, real);
                Stones(f, yMark, yBright);
                Bloods(map, yDark);
                return;
            }
            Cuts(f, map, up, neckEnd, yDark);
            if (holding) Carcass(f, yBright + 0.02f, yDark);
            Telegraphs(f, yDark, real);
            Stones(f, yDark, yBright);
            Ripples(f, map, sea, neckEnd, yDark);
            Bloods(map, yDark);
        }

        // Set by Draw each frame: the Feeder being drawn is under the sea, where every cell of the map is "water" for
        // its shadow (it lies over whatever is under it).
        static bool deepNow;

        static bool Water(Map map, CellRect sea, Vector3 p)
        {
            IntVec3 c = new IntVec3(Mathf.FloorToInt(p.x), 0, Mathf.FloorToInt(p.z));
            if (deepNow) return c.InBounds(map);
            return c.InBounds(map) && sea.Contains(c) && Powers.IsWater(c, map);
        }

        static float SampleS(int i, float s0, float s1)
        {
            float ft = i / (float)(N - 1);
            return Mathf.Lerp(s0, s1, ft * ft * 0.3f + ft * 0.7f);          // denser near the head
        }

        // Where the shadow would lie over land, its edge is pulled in to the water.
        static void UpdateBodyClip(FeederSea f, Map map, CellRect sea, float time, float rate)
        {
            for (int i = 0; i < N; i++)
            {
                float s = SampleS(i, FeederArt.BodyStart, FeederArt.BodyLength);
                Vector3 p, t;
                f.Spine(s, out p, out t);
                Vector3 lat = new Vector3(-t.z, 0f, t.x);
                p += lat * (f.BodySway(s, time) + f.HeadSwing(s));
                float w = FeederArt.WidthAt(s) * 0.5f;
                float wantL = 0f, wantR = 0f;
                if (Water(map, sea, p)) { wantL = Reach(map, sea, p, -lat, w); wantR = Reach(map, sea, p, lat, w); }
                clipL[i] = Mathf.MoveTowards(clipL[i], wantL, rate);
                clipR[i] = Mathf.MoveTowards(clipR[i], wantR, rate);
            }
        }

        static void UpdateHammerClip(FeederSea f, Map map, CellRect sea, float rate)
        {
            for (int k = 0; k < NB; k++)
            {
                float b = Mathf.Lerp(-0.995f, 0.995f, k / (float)(NB - 1));
                clipH[k] = Mathf.MoveTowards(clipH[k], Water(map, sea, f.HammerPoint(b)) ? 1f : 0f, rate);
            }
        }

        static float Reach(Map map, CellRect sea, Vector3 p, Vector3 dir, float w)
        {
            if (!Water(map, sea, p + dir * (w * 0.35f))) return 0.3f;
            if (!Water(map, sea, p + dir * (w * 0.7f))) return 0.62f;
            if (!Water(map, sea, p + dir * w)) return 0.85f;
            return 1f;
        }

        // The eel body from s0 to s1, bent by the swimming wave. bright: the surfaced art (lifted when it rears);
        // otherwise the shadow (clipped to the water).
        static void BuildBody(FeederSea f, Mesh mesh, Vector3[] v, Vector2[] uv, float s0, float s1, float y, float widthMul, bool bright, float time, bool clip)
        {
            float span = bright ? FeederArt.BrightEnd - FeederArt.BodyStart : FeederArt.BodyLength - FeederArt.BodyStart;
            for (int i = 0; i < N; i++)
            {
                float s = SampleS(i, s0, s1);
                Vector3 p, t;
                f.Spine(s, out p, out t);
                Vector3 lat0 = new Vector3(-t.z, 0f, t.x);
                p += lat0 * (f.BodySway(s, time) + f.HeadSwing(s));
                Vector3 tb = f.BentTangent(s, t, time);
                Vector3 side = new Vector3(-tb.z, 0f, tb.x);
                float lift = bright || forceLift ? f.Lift(s) : 0f;
                p.z += lift;
                float w = FeederArt.WidthAt(s) * 0.5f * widthMul * (1f + 0.03f * lift);
                float wl = clip ? w * clipL[i] : w, wr = clip ? w * clipR[i] : w;
                v[i * 2] = new Vector3(p.x - side.x * wl, y, p.z - side.z * wl);
                v[i * 2 + 1] = new Vector3(p.x + side.x * wr, y, p.z + side.z * wr);
                float vv = Mathf.Clamp01((s - FeederArt.BodyStart) / span);
                uv[i * 2] = new Vector2(0f, 1f - vv);
                uv[i * 2 + 1] = new Vector2(1f, 1f - vv);
            }
            Finish(mesh, v, uv, bodyTris, bodyWhite);
        }

        // The hammer: a strip along the crossbar from tip to tip (u along it), back edge to front edge (v). The jaw
        // pushes the front out where the maw is.
        // konst: a strip of one thickness (FeederPaint.HamMeshThick) with the bar's shape in the texture - the surfaced
        // art and the foam round it; otherwise the strip is the bar's own outline (the shadow). cutStump: the Scarred
        // one's missing arm is pinched out of the strip (when it is not already missing from the texture).
        static void BuildHammer(FeederSea f, Mesh mesh, Vector3[] v, Vector2[] uv, float y, float widthMul, float spanMul, bool bright, bool clip, bool konst = false, bool cutStump = true)
        {
            Vector3 c, t, sd;
            f.HammerFrame(out c, out t, out sd);
            float lift = bright ? f.Lift(0f) : 0f;
            float half = FeederArt.HammerSpan * 0.5f * spanMul;
            bool scar = f.Scarred && cutStump;
            for (int k = 0; k < NB; k++)
            {
                float b = Mathf.Lerp(-0.995f, 0.995f, k / (float)(NB - 1));
                float th = (konst ? FeederPaint.HamMeshThick : FeederArt.HammerThickAt(b)) * widthMul * (clip ? clipH[k] : 1f) * (1f + 0.02f * lift);
                float gape = f.jaw * 2f * FeederArt.S(FeederArt.MawB + 0.25f, 0f, Mathf.Abs(b));
                if (scar)
                {
                    // One arm is gone: the bar ends in a torn, uneven stump.
                    float cut = FeederArt.S(FeederSea.StumpB - 0.07f, FeederSea.StumpB + 0.01f, b);
                    if (!konst && b < FeederSea.StumpB + 0.22f) cut *= 0.5f + 0.5f * Mathf.Abs(Mathf.Sin(k * 2.7f + 0.6f));      // (the foam round it closes smoothly)
                    th *= cut; gape *= cut;
                }
                Vector3 C = c + sd * (b * half) - t * FeederArt.HammerBack(b);
                C.z += lift;
                Vector3 back = C - t * (th * 0.5f), front = C + t * (th * 0.5f + gape * (clip ? clipH[k] : 1f));
                v[k * 2] = new Vector3(back.x, y, back.z);
                v[k * 2 + 1] = new Vector3(front.x, y, front.z);
                float u = (b + 1f) * 0.5f;
                uv[k * 2] = new Vector2(u, 0f);
                uv[k * 2 + 1] = new Vector2(u, 1f);
            }
            Finish(mesh, v, uv, hamTris, hamWhite);
        }

        // A fin strip along pts/wid (root at uv v = 0). clip: per-sample water factor, or null.
        static void BuildLimb(Mesh mesh, Vector3[] v, Vector2[] uv, float y, float widthMul, float[] clip)
        {
            for (int j = 0; j <= M; j++)
            {
                Vector3 a = pts[Mathf.Max(0, j - 1)], b = pts[Mathf.Min(M, j + 1)];
                Vector3 d = b - a; d.y = 0f;
                if (d.sqrMagnitude < 1e-6f) d = Vector3.forward;
                d.Normalize();
                Vector3 perp = new Vector3(-d.z, 0f, d.x);
                float w = wid[j] * 0.5f * widthMul * (clip != null ? clip[j] : 1f);
                Vector3 p = pts[j];
                v[j * 2] = new Vector3(p.x + perp.x * w, y, p.z + perp.z * w);
                v[j * 2 + 1] = new Vector3(p.x - perp.x * w, y, p.z - perp.z * w);
                float f = j / (float)M;
                uv[j * 2] = new Vector2(1f, f);
                uv[j * 2 + 1] = new Vector2(0f, f);
            }
            Finish(mesh, v, uv, limbTris, limbWhite);
        }

        static void Finish(Mesh mesh, Vector3[] v, Vector2[] uv, int[] tris, Color32[] col)
        {
            mesh.Clear();
            mesh.vertices = v;
            mesh.uv = uv;
            mesh.colors32 = col;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
        }

        // Its eyes catch the light: a cluster of small dull-amber glints at each tip of the hammer.
        static readonly float[] EyeOff = { 0f, 0f, 0.8f, 0.5f, -0.7f, 0.7f, 0.4f, -0.8f, -0.9f, -0.3f, 1.1f, -0.4f, -0.2f, 1.1f, 1.2f, 0.9f };
        static void Eyes(FeederSea f, float y, float real)
        {
            Vector3 c, t, sd;
            f.HammerFrame(out c, out t, out sd);
            float lift = f.Lift(0f);
            float angry = f.kind == FeederSea.Kind.Fight ? 1f : 0.6f;
            eyeMat.color = new Color(1f, 0.72f, 0.3f, (0.24f + 0.1f * Mathf.Sin(real * 2.3f)) * angry * (f.Under ? f.DeepShown : Mathf.Clamp01(f.surface * 5f)));
            for (int k = f.Scarred ? 1 : -1; k <= 1; k += 2)
            {
                float b = FeederArt.EyeB * k;
                Vector3 p = f.HammerPoint(b) + t * (FeederArt.HammerThickAt(b) * 0.08f);
                p.z += lift;
                for (int e = 0; e < EyeOff.Length; e += 2)
                {
                    Vector3 q = p + sd * (EyeOff[e] * 0.6f) + t * (EyeOff[e + 1] * 0.6f);
                    float sz = 0.5f + 0.14f * ((e / 2) % 3);
                    DrawQuad(eyeMat, new Vector3(q.x, y, q.z), t, sz, sz);
                }
            }
        }

        // ------------------------------------------------------------------ props: the carcass, the stones
        static void Carcass(FeederSea f, float y, float yDark)
        {
            float size = 2.2f + Mathf.Sqrt(Mathf.Max(0.2f, f.heldSize)) * 1.4f;
            if (f.mode == FeederSea.Mode.FlailSwing)
            {
                Vector3 m = f.Mouth();
                Vector3 c, t, sd;
                f.HammerFrame(out c, out t, out sd);
                m += t * (size * 0.3f);
                m.z += f.Lift(0f);
                DrawQuad(carcassMat, new Vector3(m.x, y, m.z), sd, size, size * 0.8f);
            }
            else if (f.mode == FeederSea.Mode.FlailThrow)
            {
                float k = Mathf.Clamp01(f.modeTick / (float)FeederSea.FlightTicks);
                Vector3 g = Vector3.Lerp(f.flyFrom, f.throwAt, k);
                float h = Mathf.Sin(Mathf.PI * k) * 10f;
                Material sh = Step(darkMats, 0.2f + 0.5f * k);
                if (sh != null) DrawQuad(sh, new Vector3(g.x, yDark + 0.0016f, g.z), Vector3.forward, size * (0.8f + 0.4f * k), size * (0.8f + 0.4f * k));
                float sc = size * (1f + 0.25f * Mathf.Sin(Mathf.PI * k));
                DrawQuad(carcassMat, new Vector3(g.x, y, g.z + h), Quaternion.AngleAxis(k * 540f, Vector3.up) * Vector3.forward, sc, sc * 0.8f);
            }
        }

        static void Stones(FeederSea f, float yDark, float yBright)
        {
            int now = Find.TickManager.TicksGame;
            foreach (FeederStone s in f.stones)
            {
                // Where it will land: a shadow on the water that darkens as the stone comes down.
                float k = Mathf.Clamp01(1f - (s.fireTick - now) / 90f);
                Material sh = Step(darkMats, 0.25f + 0.55f * k);
                float sz = Mathf.Lerp(4.4f, 3.4f, k);
                if (sh != null) DrawQuad(sh, new Vector3(s.at.x, yDark + 0.0017f, s.at.z), Vector3.forward, sz, sz);
                if (!s.launched || now >= s.fireTick || now < s.launchTick) continue;
                float t = Mathf.Clamp01((now - s.launchTick) / (float)Mathf.Max(1, s.fireTick - s.launchTick));
                Vector3 g = Vector3.Lerp(s.from, s.at, t);
                float h = Mathf.Sin(Mathf.PI * t) * 9f;
                if (s.from.y > 0.5f && f.Under) { g = s.at; h = 9f * (1f - t * t); }       // rock shaken loose overhead: straight down
                float ssz = 1.7f * (1f + 0.3f * Mathf.Sin(Mathf.PI * t));
                DrawQuad(stoneMat, new Vector3(g.x, yBright + 0.03f, g.z + h), Quaternion.AngleAxis(t * 400f + s.fireTick * 37f, Vector3.up) * Vector3.forward, ssz, ssz);
            }
        }

        // ------------------------------------------------------------------ telegraphs
        static void Telegraphs(FeederSea f, float yDark, float real)
        {
            switch (f.mode)
            {
                case FeederSea.Mode.ThrashWindup:
                {
                    // The lane it is about to charge down, as wide as the hammer, churning white.
                    Vector3 d = f.HeadDir;
                    Vector3 m = f.Mouth();
                    float a = (0.3f + 0.3f * Mathf.Sin(real * 10f)) * Mathf.Clamp01(f.modeTick / 35f);
                    laneMat.color = new Color(1f, 0.93f, 0.9f, a);
                    DrawQuad(laneMat, m + d * 34f + new Vector3(0f, yDark + 0.0012f, 0f), d, FeederArt.HammerSpan, 68f);
                    break;
                }
                case FeederSea.Mode.SweepWindup:
                {
                    Vector3 rp, rt;
                    f.Spine(FeederArt.LimbRoot[0], out rp, out rt);
                    Vector3 root = rp + new Vector3(-rt.z, 0f, rt.x) * f.sweepSide * FeederArt.WidthAt(FeederArt.LimbRoot[0]) * 0.4f;
                    Material m = Step(ringMats, 0.35f + 0.25f * Mathf.Sin(real * 9f));
                    float R = FeederArt.LimbLen[0] * 2f + 6f;
                    if (m != null) DrawQuad(m, root + new Vector3(0f, yDark + 0.0021f, 0f), Vector3.forward, R, R);
                    break;
                }
                case FeederSea.Mode.RamDive:
                {
                    if (f.Under)
                    {
                        // The low rush: no water boils over it. The place it is coming to is marked on the floor, and
                        // the mark darkens and quickens as it gathers itself.
                        float k = Mathf.Clamp01(f.modeTick / 75f);
                        Material dk = Step(darkMats, 0.2f + 0.4f * k);
                        if (dk != null) DrawQuad(dk, f.ramAt + new Vector3(0f, yDark + 0.0017f, 0f), Vector3.forward, 13f, 13f);
                        Material rg = Step(ringMats, 0.4f + 0.25f * k + 0.2f * Mathf.Sin(real * (7f + 7f * k)));
                        if (rg != null) DrawQuad(rg, f.ramAt + new Vector3(0f, yDark + 0.0021f, 0f), Vector3.forward, 15f, 15f);
                        break;
                    }
                    Boil(f.ramAt, yDark, real, 13f, 0.8f);
                    break;
                }
                case FeederSea.Mode.DeepPin:
                {
                    // (Only under the sea.) The arm of the hammer lifting over the body it has come for: its shadow
                    // there, and the ring of what it will come down on.
                    if (f.modeTick > 46) break;
                    float k = FeederArt.S(0f, 46f, f.modeTick);
                    Material dk = Step(darkMats, 0.2f + 0.5f * k);
                    if (dk != null) DrawQuad(dk, f.feedAt + new Vector3(0f, yDark + 0.0017f, 0f), Vector3.forward, 6f + 3f * k, 6f + 3f * k);
                    Material rg = Step(ringMats, 0.3f + 0.4f * k);
                    if (rg != null) DrawQuad(rg, f.feedAt + new Vector3(0f, yDark + 0.0021f, 0f), Vector3.forward, 8f, 8f);
                    break;
                }
                case FeederSea.Mode.Bulge:
                {
                    float k = Mathf.Clamp01(f.modeTick / 240f);
                    Boil(f.feedAt, yDark, real, Mathf.Lerp(6f, 18f, k), 0.35f + 0.5f * k);
                    break;
                }
                case FeederSea.Mode.HammerDive:
                case FeederSea.Mode.HammerBlows:
                {
                    // The bank it is breaking: churn at its foot, cracks spreading wider with every blow, and the ring of
                    // ground that will go.
                    float k = f.mode == FeederSea.Mode.HammerBlows ? Mathf.Clamp01(f.modeTick / 240f) : 0f;
                    float R = f.HammerRadius;
                    if (f.Under)
                    {
                        // Under the sea: no churn at a bank's foot. The ring of where stone will come down (or the
                        // floor will jump) shows from the moment it turns for the place; the cracks spread over the
                        // rock itself with every blow.
                        float top = AltitudeLayer.BuildingOnTop.AltitudeFor();
                        if (f.mode == FeederSea.Mode.HammerBlows)
                        {
                            Material dcr = Step(crackMats, 0.5f + 0.45f * k);
                            float dsz = Mathf.Lerp(3f, R * 2.2f, Mathf.Sqrt(k));
                            if (dcr != null) DrawQuad(dcr, f.hammerAt + new Vector3(0f, top + 0.05f, 0f), Vector3.forward, dsz, dsz);
                        }
                        Material drg = Step(ringMats, 0.35f + 0.45f * k + 0.15f * Mathf.Sin(real * (6f + 10f * k)));
                        if (drg != null) DrawQuad(drg, f.hammerAt + new Vector3(0f, top + 0.06f, 0f), Vector3.forward, R * 2f, R * 2f);
                        break;
                    }
                    Boil(f.hammerAt, yDark, real, 8f, 0.6f);
                    if (f.mode == FeederSea.Mode.HammerBlows)
                    {
                        Material cr = Step(crackMats, 0.5f + 0.45f * k);
                        float sz = Mathf.Lerp(3f, R * 2.2f, Mathf.Sqrt(k));
                        if (cr != null) DrawQuad(cr, f.hammerAt + new Vector3(0f, AltitudeLayer.Floor.AltitudeFor() + 0.05f, 0f), Vector3.forward, sz, sz);
                        Material rg = Step(ringMats, 0.35f + 0.45f * k + 0.15f * Mathf.Sin(real * (6f + 10f * k)));
                        if (rg != null) DrawQuad(rg, f.hammerAt + new Vector3(0f, AltitudeLayer.Floor.AltitudeFor() + 0.06f, 0f), Vector3.forward, R * 2f, R * 2f);
                    }
                    break;
                }
                case FeederSea.Mode.PinRaise:
                {
                    // The fin's shadow growing over its prey.
                    float k = FeederArt.S(0f, 120f, f.modeTick);
                    Material dk = Step(darkMats, 0.25f + 0.55f * k);
                    float sz = Mathf.Lerp(3f, FeederSea.PinRadius * 2f + 1.5f, k);
                    if (dk != null) DrawQuad(dk, f.pinAt + new Vector3(0f, yDark + 0.0017f, 0f), Vector3.forward, sz, sz);
                    Material rg = Step(ringMats, 0.3f + 0.4f * k);
                    if (rg != null) DrawQuad(rg, f.pinAt + new Vector3(0f, yDark + 0.0021f, 0f), Vector3.forward, FeederSea.PinRadius * 2f, FeederSea.PinRadius * 2f);
                    break;
                }
                case FeederSea.Mode.FlailSwing:
                case FeederSea.Mode.FlailThrow:
                {
                    // Where it will land.
                    float R = f.FlailRadius;
                    Material rg = Step(ringMats, 0.4f + 0.3f * Mathf.Sin(real * (f.mode == FeederSea.Mode.FlailThrow ? 14f : 7f)));
                    if (rg != null) DrawQuad(rg, f.throwAt + new Vector3(0f, yDark + 0.0021f, 0f), Vector3.forward, R * 2f, R * 2f);
                    break;
                }
            }
        }

        // Water boiling up from something rising under it: two ragged patches of dark upwelling and foam turning slowly
        // against each other, one fading into the other (it seethes; it does not pulse).
        static void Boil(Vector3 at, float yDark, float real, float size, float strength)
        {
            if (boilMatsA == null && !Bright(true)) return;
            float seethe = 0.5f + 0.5f * Mathf.Sin(real * 1.1f);
            Material a = Step(boilMatsA, strength * (0.5f + 0.5f * seethe)), b = Step(boilMatsB, strength * (0.5f + 0.5f * (1f - seethe)));
            if (a != null) DrawQuad(a, at + new Vector3(0f, yDark + 0.0016f, 0f), Quaternion.AngleAxis(real * 13f, Vector3.up) * Vector3.forward, size, size);
            if (b != null) DrawQuad(b, at + new Vector3(0f, yDark + 0.0017f, 0f), Quaternion.AngleAxis(70f - real * 9f, Vector3.up) * Vector3.forward, size * 1.1f, size * 1.1f);
        }

        static void DrawQuad(Material m, Vector3 pos, Vector3 forward, float across, float along)
        {
            forward.y = 0f;
            if (forward.sqrMagnitude < 1e-6f) forward = Vector3.forward;
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos, Quaternion.LookRotation(forward), new Vector3(across, 1f, along)), m, 0);
        }

        // ------------------------------------------------------------------ ripples
        // Over the body when it is near the surface the water heaves in broad slow rings; at the hammer when it moves a
        // bow wave; along the waterline where the neck has broken the surface; over the body it is about to rise under.
        class Ripple { public Vector3 at, vel; public float born, life, maxR, strength, rot = Rand.Range(0f, 360f); }
        static readonly List<Ripple> ripples = new List<Ripple>();
        static float nextBow, nextBody, nextLine, nextBulge;

        static void Ripples(FeederSea f, Map map, CellRect sea, float neckEnd, float yDark)
        {
            float t = clock;
            bool angry = f.kind == FeederSea.Kind.Fight;
            float near = Mathf.Clamp01(f.surface + 1f);
            // The bow wake: water peels off both ends of the hammer and runs back and outward in a V as it pushes
            // through, with spray at the leading edge. Nothing spawns in place: every ring drifts away.
            // (the bow wave and the wake: WaterBreak; no rings pulsing off the hammer's tips any more)
            if (f.mode == FeederSea.Mode.Bulge && t >= nextBulge)
            {
                // broken arcs of swell rolling off the boil, from here and there over it - not rings pulsing from one point
                float bk = Mathf.Clamp01(f.modeTick / 240f);
                Vector2 off = Rand.InsideUnitCircle * (1.5f + 4f * bk);
                ripples.Add(new Ripple { at = f.feedAt + new Vector3(off.x, 0f, off.y), born = t, life = Rand.Range(2f, 3f), maxR = Rand.Range(3f, 5f) + 7f * bk, strength = Rand.Range(0.45f, 0.75f) });
                nextBulge = t + Rand.Range(0.5f, 1f);
            }
            while (ripples.Count > 120) ripples.RemoveAt(0);
            for (int i = ripples.Count - 1; i >= 0; i--)
            {
                Ripple r = ripples[i];
                float age = (t - r.born) / r.life;
                if (age >= 1f || age < 0f) { ripples.RemoveAt(i); continue; }
                float grow = 1f - (1f - age) * (1f - age);
                float size = Mathf.Max(0.3f, r.maxR * 2f * grow);
                Material m = Step(rippleMats, r.strength * Mathf.Pow(1f - age, 1.6f) * 0.75f);
                if (m == null) continue;
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(r.at + r.vel * (age * r.life) + new Vector3(0f, yDark + 0.0014f, 0f), Quaternion.AngleAxis(r.rot, Vector3.up), new Vector3(size, 1f, size)), m, 0);
            }
        }

        // ------------------------------------------------------------------ blood in the water
        class Bloom { public Vector3 at; public float born, size, spin; public Map map; }
        static readonly List<Bloom> bloods = new List<Bloom>();
        const float BloodLife = 16f;

        public static void AddBlood(Map map, Vector3 at, float size)
        {
            bloods.Add(new Bloom { at = at, born = clock, size = size, spin = Rand.Range(0f, 360f), map = map });
            if (bloods.Count > 12) bloods.RemoveAt(0);
        }

        static void Bloods(Map map, float yDark)
        {
            for (int i = bloods.Count - 1; i >= 0; i--)
            {
                Bloom b = bloods[i];
                float age = (clock - b.born) / BloodLife;
                if (age >= 1f || age < 0f) { bloods.RemoveAt(i); continue; }
                if (b.map != map) continue;
                float a = 0.8f * FeederArt.S(0f, 0.05f, age) * (1f - age) * (1f - age);
                Material m = Step(bloodMats, a);
                if (m == null) continue;
                float sz = b.size * (0.6f + 1.1f * Mathf.Sqrt(age));
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(b.at + new Vector3(0f, yDark + 0.0013f, 0f), Quaternion.AngleAxis(b.spin + age * 30f, Vector3.up), new Vector3(sz, 1f, sz)), m, 0);
            }
        }
    }
}
