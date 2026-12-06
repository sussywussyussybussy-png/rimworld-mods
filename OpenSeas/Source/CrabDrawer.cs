// Draws the Beachcomber, every frame, from the pieces CrabPaint paints (on a background thread, at startup).
//
// He is never still, and none of this waits for the game's clock - it runs on real time, so he goes on fidgeting
// while the game is paused:
//   - eight legs, each with its own foot planted on the ground. A foot stays where it is while his body moves over
//     it, and steps (quickly, lifting) when it is left too far behind - never at the same moment as its neighbours.
//     Standing, he shifts his weight and taps a foot now and then;
//   - two claws that reach for whatever he is doing (CrabSea.ClawPose), with fingers that open and snap, and that
//     wander and click idly when he is doing nothing;
//   - eyes on stalks that follow your pointer (or whoever he is fighting, or the thing he is about to take), and
//     blink;
//   - breathing; and at the rave his whole body sways and bounces on the beat of the music, the lights along his
//     back pulse, and a ring of crablings dances round him.
// Under deep water he is a dark shape of the same pieces; wading in, the lit crab fades up through it. What he has
// taken in trade is drawn stuck to his shell. Every attack is marked on the ground before it lands.
using System;
using System.Collections.Generic;
using System.Threading;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    [StaticConstructorOnStartup]
    public static class CrabDrawer
    {
        static CrabDrawer()
        {
            artThread = new Thread(Paint);
            artThread.IsBackground = true;
            artThread.Priority = System.Threading.ThreadPriority.BelowNormal;
            artThread.Start();
        }

        // ---- painted on the background thread
        static Thread artThread;
        static volatile bool artDone;
        static string artError;
        static readonly CrabSkin[] skinTex = new CrabSkin[3];
        static readonly FeederTex[] stalkTex = new FeederTex[3], crablingTex = new FeederTex[3];
        static FeederTex bellyTex, eyeTex, crackTex, bubbleTex, blobTex, glowTex, ringTex, laneTex, groundTex;

        static void Paint()
        {
            try
            {
                for (int k = 0; k < 3; k++) { skinTex[k] = CrabPaint.Skin(k); stalkTex[k] = CrabPaint.Stalk(k); crablingTex[k] = CrabPaint.Crabling(k); }
                bellyTex = CrabPaint.Belly();
                eyeTex = CrabPaint.Eye();
                crackTex = CrabPaint.Crack();
                bubbleTex = CrabPaint.Bubble();
                blobTex = CrabPaint.Blob(false);
                glowTex = CrabPaint.Blob(true);
                ringTex = FeederArt.Ring(false);
                laneTex = FeederArt.Lane();
                groundTex = FeederArt.Cracks();
            }
            catch (Exception e) { artError = e.ToString(); }
            artDone = true;
        }

        // ---- materials
        class Kit { public Material shell, legU, legL, legUTop, legLTop, arm, clawB, clawS, finB, finS, stalk; }
        static readonly Kit[] lit = new Kit[3];
        static Kit dark;
        static Material bellyMat, eyeMat, bubbleMat, shadowMat, laneMat, floorGlowMat;
        static Material[] crackMats, ringMats, groundMats, crablingMats;
        static readonly Material[] lampMats = new Material[CrabArt.LampX.Length];
        static bool ready, failed;
        const int Steps = 10;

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

        static Kit MakeKit(Texture2D[] t, Texture2D stalk, Shader s, int q0)
        {
            var k = new Kit();
            k.legU = Mat(t[1], s, q0); k.legL = Mat(t[2], s, q0 + 1);
            k.arm = Mat(t[3], s, q0 + 2);
            k.shell = Mat(t[0], s, q0 + 3);
            k.legUTop = Mat(t[1], s, q0 + 5); k.legLTop = Mat(t[2], s, q0 + 6);
            k.stalk = Mat(stalk, s, q0 + 8);
            k.clawB = Mat(t[4], s, q0 + 10); k.clawS = Mat(t[5], s, q0 + 10);
            k.finB = Mat(t[6], s, q0 + 11); k.finS = Mat(t[7], s, q0 + 11);
            return k;
        }

        static void Tint(Kit k, Color c)
        {
            k.shell.color = c; k.legU.color = c; k.legL.color = c; k.legUTop.color = c; k.legLTop.color = c; k.arm.color = c;
            k.clawB.color = c; k.clawS.color = c; k.finB.color = c; k.finS.color = c; k.stalk.color = c;
        }

        // The skin of his back, for his carcass (Carcass.cs).
        public static Texture2D CarcassTex(int skin)
        {
            if (!Ensure()) return null;
            Kit k = lit[Mathf.Clamp(skin, 0, lit.Length - 1)];
            return k == null || k.shell == null ? null : k.shell.mainTexture as Texture2D;
        }

        // False while the paint is still drying (the first seconds after the game starts).
        static bool Ensure()
        {
            if (ready) return true;
            if (failed || !artDone) return false;
            if (artError != null) { failed = true; Log.Error("[Open Seas] the crab could not be painted: " + artError); return false; }
            Shader tr = ShaderDatabase.Transparent;
            Texture2D[] first = null;
            for (int k = 0; k < 3; k++)
            {
                CrabSkin s = skinTex[k];
                var t = new[] { Tex(s.shell), Tex(s.legUpper), Tex(s.legLower), Tex(s.arm), Tex(s.clawBig), Tex(s.clawSmall), Tex(s.fingerBig), Tex(s.fingerSmall) };
                Texture2D st = Tex(stalkTex[k]);
                lit[k] = MakeKit(t, st, tr, 3050);
                if (k == 0) { first = t; dark = MakeKit(t, st, tr, 2506); }
                skinTex[k] = null; stalkTex[k] = null;
            }
            bellyMat = Mat(Tex(bellyTex), tr, 3053);
            crackMats = Stepped(Tex(crackTex), tr, 3054, Color.white);
            eyeMat = Mat(Tex(eyeTex), tr, 3059);
            bubbleMat = Mat(Tex(bubbleTex), tr, 3066);
            shadowMat = Mat(Tex(blobTex), tr, 2505);
            Texture2D glow = Tex(glowTex);
            for (int i = 0; i < lampMats.Length; i++) lampMats[i] = Mat(glow, ShaderDatabase.MoteGlow, 3056);
            floorGlowMat = Mat(glow, ShaderDatabase.MoteGlow, 2504);
            ringMats = Stepped(Tex(ringTex), ShaderDatabase.TransparentPostLight, 2514, new Color(1f, 0.84f, 0.74f));
            laneMat = Mat(Tex(laneTex), ShaderDatabase.TransparentPostLight, 2513);
            groundMats = Stepped(Tex(groundTex), tr, 2512, Color.white);
            crablingMats = new[] { Mat(Tex(crablingTex[0]), tr, 3046), Mat(Tex(crablingTex[1]), tr, 3046), Mat(Tex(crablingTex[2]), tr, 3046) };
            bellyTex = eyeTex = crackTex = bubbleTex = blobTex = glowTex = ringTex = laneTex = groundTex = null;
            ready = true;
            return true;
        }

        // ---- what moves on its own, frame to frame
        static int seenVisit = -1, seenMap = -1;
        static float lastReal;
        static Vector3 lastPos;
        static readonly Vector3[] footW = new Vector3[8], stepFrom = new Vector3[8], stepTo = new Vector3[8];
        static readonly float[] stepT = { -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f };
        static readonly Vector2[] clawTip = new Vector2[2];
        static readonly float[] clawOpen = new float[2], clawLift = new float[2], airClick = { -99f, -99f };
        static float nextFidget, nextAirClick, nextBlink, blinkAt = -99f, lastBeat;
        static Vector2 look;
        static int hoardSeen = -1;
        static readonly List<Material> hoardMats = new List<Material>();
        static readonly List<float> hoardSize = new List<float>();

        // A new visit (or a load): his feet are put down afresh.
        public static void Forget() { seenVisit = -1; }

        // the frame's view of him: where his middle is drawn, and which way
        static Vector3 vPos, vF, vR;
        static float vScale;
        static Vector3 W(float x, float y) { return vPos + vR * (x * vScale) + vF * (y * vScale); }
        static Vector2 L(Vector3 w) { Vector3 d = w - vPos; return new Vector2(Vector3.Dot(d, vR), Vector3.Dot(d, vF)) / vScale; }

        static void Quad(Material m, Vector3 at, Vector3 dir, float across, float along, float y)
        {
            if (m == null) return;
            dir.y = 0f;
            if (dir.sqrMagnitude < 1e-8f) dir = Vector3.forward;
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y, at.z), Quaternion.LookRotation(dir), new Vector3(across, 1f, along)), m, 0);
        }

        // a piece from a to b (its picture's bottom row at a), padded at both ends
        static void Bone(Material m, Vector3 a, Vector3 b, float across, float pad, float y)
        {
            Vector3 d = b - a; d.y = 0f;
            float len = d.magnitude;
            if (len < 1e-4f) return;
            Quad(m, (a + b) * 0.5f, d, across, len + 2f * pad, y);
        }

        static Vector3 Turned(Vector3 d, float deg)
        {
            float r = deg * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
            return new Vector3(d.x * c + d.z * s, 0f, -d.x * s + d.z * c);
        }

        // ------------------------------------------------------------------ frame
        public static void Draw(CrabSea s)
        {
            if (!Ensure()) return;
            Map map = s.map;
            float real = Time.realtimeSinceStartup;
            float dt = Mathf.Min(Mathf.Max(0f, real - lastReal), 0.1f);
            lastReal = real;
            bool paused = Find.TickManager.Paused;
            float gs = paused ? 0f : Find.TickManager.TickRateMultiplier;
            int tick = Find.TickManager.TicksGame;
            float yDark = AltitudeLayer.TerrainScatter.AltitudeFor() + 0.0058f;
            float yBright = AltitudeLayer.Pawn.AltitudeFor() + 0.36f;
            CrabSea.Mode mode = s.mode;
            float mt = s.modeTick;

            Telegraphs(s, yDark, real, tick);
            Bubbles(s, yBright, yDark, real, tick);
            float raveK = s.RaveK;
            float beat = s.Beat;
            if (raveK > 0.01f) Crablings(s, yBright, yDark, real, beat, raveK);
            if (s.crablingsOnly) return;

            float pres = Mathf.Clamp01(s.presence);
            if (pres <= 0.01f) return;
            bool back = mode == CrabSea.Mode.Flipped;
            bool soft = s.skin == CrabPaint.Soft;
            float peek = mode == CrabSea.Mode.Peek ? CrabSea.Smooth(mt / 90f) * CrabSea.Smooth((s.modeLen - mt) / 90f) : 0f;
            float em = CrabSea.Smooth(s.emerge);
            // under the sea there is no waterline: he is drawn whole and lit, never as a dark shape under it, and
            // when he stops to wave it is all of him that is seen, not one claw put up out of the water
            bool under = s.Under;
            if (under) { em = 1f; peek = 0f; }
            float litA = em * pres, darkA = (1f - em) * 0.55f * pres;

            // ---- where his body is drawn this frame: his place, plus everything that makes him look alive
            float facing = s.facing;
            float ox = 0f, oy = 0.07f * Mathf.Sin(real * 1.7f);
            vScale = (soft ? 0.94f : 1f) * (1f + 0.008f * Mathf.Sin(real * 1.7f + 1f));
            bool standing = s.moving < 0.004f;
            if (standing && !back) { ox += 0.16f * Mathf.Sin(real * 0.7f) + 0.07f * Mathf.Sin(real * 1.9f); facing += 1.2f * Mathf.Sin(real * 0.53f); }
            if (raveK > 0.01f)
            {
                ox += 0.95f * raveK * Mathf.Sin(beat * Mathf.PI * 0.5f);
                oy += 0.3f * raveK * Mathf.Abs(Mathf.Sin(beat * Mathf.PI));
                facing += 5f * raveK * Mathf.Sin(beat * Mathf.PI * 0.5f + 0.6f);
                vScale *= 1f + 0.035f * raveK * Mathf.Abs(Mathf.Sin(beat * Mathf.PI));
            }
            switch (mode)
            {
                case CrabSea.Mode.MoltStrain: case CrabSea.Mode.Shed:
                    { float k = Mathf.Clamp01(mt / Mathf.Max(1f, s.modeLen)); ox += 0.14f * k * Mathf.Sin(real * 37f); facing += 2f * k * Mathf.Sin(real * 29f); }
                    break;
                case CrabSea.Mode.ChargeWind:
                    ox += 0.06f * Mathf.Sin(real * 44f); vScale *= 0.985f;
                    break;
                case CrabSea.Mode.DropWind:
                    oy -= 0.5f * CrabSea.Smooth(mt / 40f); vScale *= 1f + 0.03f * CrabSea.Smooth(mt / 40f);
                    break;
                case CrabSea.Mode.Drop:
                    oy += 0.6f * Mathf.Clamp01(1f - mt / 30f);
                    break;
                case CrabSea.Mode.Flipped:
                    facing += 6f * Mathf.Sin(real * 4.6f); ox += 0.25f * Mathf.Sin(real * 4.6f + 1f);
                    break;
                case CrabSea.Mode.Dying:
                    vScale *= Mathf.Lerp(1f, 0.95f, CrabSea.Smooth(mt / 160f));
                    break;
                case CrabSea.Mode.MoltRest:
                    vScale *= 1f + 0.012f * Mathf.Sin(real * 1.1f);
                    break;
                case CrabSea.Mode.BubbleWind: case CrabSea.Mode.Bubbles:
                    oy -= 0.25f;
                    break;
            }
            float fr = facing * Mathf.Deg2Rad;
            vF = new Vector3(Mathf.Sin(fr), 0f, Mathf.Cos(fr));
            vR = new Vector3(Mathf.Cos(fr), 0f, -Mathf.Sin(fr));
            vPos = s.pos + s.Right * ox + s.Fwd * oy;
            vPos.y = 0f;

            if (seenVisit != s.visitId || seenMap != map.uniqueID || (s.pos - lastPos).sqrMagnitude > 16f)
            {
                seenVisit = s.visitId; seenMap = map.uniqueID;
                for (int i = 0; i < 8; i++) { footW[i] = RestFoot(i, 0f); stepT[i] = -1f; }
                for (int c = 0; c < 2; c++) { float o, l; s.ClawPose(c, out clawTip[c], out o, out l); clawOpen[c] = o; clawLift[c] = l; }
                nextFidget = real + 1f; nextAirClick = real + 3f; nextBlink = real + 2f;
            }
            lastPos = s.pos;

            Kit kit = lit[Mathf.Clamp(s.skin, 0, 2)];
            Tint(kit, new Color(1f, 1f, 1f, litA));
            Tint(dark, new Color(0.03f, 0.07f, 0.1f, darkA));
            bool drawLit = litA > 0.02f, drawDark = darkA > 0.02f;

            // ---- his shadow on the sand
            if (drawLit)
            {
                shadowMat.color = new Color(1f, 1f, 1f, 0.42f * litA);
                Quad(shadowMat, W(0.3f, CrabArt.MeshMidY - 0.5f), vF, 17f * vScale, 12.5f * vScale, yDark + 0.0004f);
            }

            // ---- legs
            float tuck = 0f;
            if (mode == CrabSea.Mode.Dying) tuck = CrabSea.Smooth(mt / 170f);
            else if (mode == CrabSea.Mode.MoltRest) tuck = 0.5f;
            else if (mode == CrabSea.Mode.BurrowDown || mode == CrabSea.Mode.Sink) tuck = 0.4f * (1f - pres);
            float stepDur = 0.2f / Mathf.Max(1f, gs);
            bool fast = s.moving > 0.15f;
            int beatNow = Mathf.FloorToInt(beat);
            bool onBeat = raveK > 0.3f && beatNow != Mathf.FloorToInt(lastBeat);
            lastBeat = beat;
            for (int i = 0; i < 8; i++)
            {
                int q = i % 4;
                float side = i < 4 ? 1f : -1f;
                Vector2 hip = new Vector2(CrabArt.HipX[q] * side, CrabArt.HipY[q]);
                Vector2 footL;
                float lift = 0f;
                if (back)
                {
                    // in the air, kicking
                    Vector2 rest = new Vector2(CrabArt.FootX[q] * side, CrabArt.FootY[q]);
                    footL = hip + (rest - hip) * 0.6f + new Vector2(0.7f * Mathf.Sin(real * 6.3f + i * 1.9f), 0.6f * Mathf.Sin(real * 5.1f + i * 2.7f));
                    footW[i] = W(footL.x, footL.y); stepT[i] = -1f;
                }
                else
                {
                    Vector3 rest = RestFoot(i, tuck);
                    if (stepT[i] >= 0f)
                    {
                        stepT[i] += dt / stepDur;
                        if (stepT[i] >= 1f)
                        {
                            footW[i] = stepTo[i]; stepT[i] = -1f;
                            if (under)
                            {
                                // no splash where a foot comes down: a bubble or two out of the silt
                                if (!paused && UnityEngine.Random.value < 0.3f) Deep.Bubbles(footW[i], map, 0.3f, 1);
                            }
                            else if (!paused && s.emerge > 0.3f && UnityEngine.Random.value < 0.5f)
                            {
                                IntVec3 fc = CrabSea.CellOf(footW[i]);
                                if (fc.InBounds(map) && fc.ShouldSpawnMotesAt(map) && Powers.IsWater(fc, map)) FleckMaker.WaterSplash(footW[i], map, 1.5f, 1.4f);
                            }
                        }
                    }
                    else
                    {
                        float err = (rest - footW[i]).magnitude;
                        if (err > 5f || fast) { footW[i] = rest; }
                        else if ((err > (standing ? 0.55f : 1.45f) || tuck > 0.01f && err > 0.2f) && CanStep(i))
                        {
                            Vector3 lead = standing || err < 0.01f ? Vector3.zero : (rest - footW[i]) / err * Mathf.Min(1.3f, err * 0.7f);
                            stepFrom[i] = footW[i]; stepTo[i] = rest + lead; stepT[i] = 0f;
                        }
                        else if (onBeat && (i + beatNow) % 2 == 0 && CanStep(i))
                        {
                            // the dance: every other leg taps on every beat
                            stepFrom[i] = footW[i]; stepTo[i] = rest; stepT[i] = 0f;
                        }
                    }
                    Vector3 fw = footW[i];
                    if (stepT[i] >= 0f) { fw = Vector3.Lerp(stepFrom[i], stepTo[i], CrabSea.Smooth(stepT[i])); lift = Mathf.Sin(Mathf.PI * Mathf.Clamp01(stepT[i])); }
                    footL = L(fw);
                }
                Vector2 j, e;
                CrabSea.Reach(hip, footL, CrabArt.LegUpper, CrabArt.LegLower, (q < 2 ? 1f : -1f) * side, out j, out e);
                Vector3 wh = W(hip.x, hip.y), wj = W(j.x, j.y), we = W(e.x, e.y);
                if (lift > 0f) { wj.z += 0.25f * lift; we.z += 0.5f * lift; }
                float uw = CrabArt.LegUpperW * vScale, lw = CrabArt.LegLowerW * vScale * (1f + 0.12f * lift), pad = CrabArt.LegPad * vScale;
                if (drawDark)
                {
                    Bone(dark.legU, wh, wj, uw, pad, yDark); Bone(dark.legL, wj, we, lw, pad, yDark);
                }
                if (drawLit)
                {
                    Bone(back ? kit.legUTop : kit.legU, wh, wj, uw, pad, yBright); Bone(back ? kit.legLTop : kit.legL, wj, we, lw, pad, yBright + 0.0005f);
                }
            }
            // a foot tapped, now and then, just because
            if (real >= nextFidget && !back && standing)
            {
                nextFidget = real + UnityEngine.Random.Range(0.9f, 3.2f);
                int i = UnityEngine.Random.Range(0, 8);
                if (stepT[i] < 0f && CanStep(i))
                {
                    stepFrom[i] = footW[i];
                    stepTo[i] = RestFoot(i, tuck) + new Vector3(UnityEngine.Random.Range(-0.4f, 0.4f), 0f, UnityEngine.Random.Range(-0.4f, 0.4f));
                    stepT[i] = 0f;
                }
            }

            // ---- claws: where the sim says, smoothed, plus his own idle business
            bool idle = mode == CrabSea.Mode.Idle || mode == CrabSea.Mode.Walk || mode == CrabSea.Mode.Arrive || mode == CrabSea.Mode.Leave || mode == CrabSea.Mode.MoltRest
                || mode == CrabSea.Mode.Stalk || mode == CrabSea.Mode.ChargeRest || mode == CrabSea.Mode.Dig || mode == CrabSea.Mode.Eat || mode == CrabSea.Mode.Take;
            if (idle && real >= nextAirClick)
            {
                nextAirClick = real + UnityEngine.Random.Range(2.2f, 6.5f);
                airClick[UnityEngine.Random.Range(0, 2)] = real;
            }
            float follow = 1f - Mathf.Exp(-dt * 16f * Mathf.Max(1f, gs));
            var elbow = new Vector3[2]; var tipW = new Vector3[2]; var open = new float[2];
            for (int c = 0; c < 2; c++)
            {
                float side = c == 0 ? 1f : -1f;
                Vector2 want; float wo, wl;
                s.ClawPose(c, out want, out wo, out wl);
                if (idle)
                {
                    want += new Vector2(0.22f * Mathf.Sin(real * 1.3f + c * 2.1f), 0.26f * Mathf.Sin(real * 0.9f + c * 1.3f));
                    wo = Mathf.Max(0f, wo + 6f * Mathf.Sin(real * 2.1f + c * 1.7f));
                }
                clawTip[c] = Vector2.Lerp(clawTip[c], want, follow);
                clawLift[c] = Mathf.Lerp(clawLift[c], wl, follow);
                clawOpen[c] = Mathf.Lerp(clawOpen[c], wo, 1f - Mathf.Exp(-dt * 22f * Mathf.Max(1f, gs)));
                float o = clawOpen[c];
                // a click: shut hard, then spring back
                float since = real - airClick[c];
                if (since >= 0f && since < 0.36f) o *= since < 0.07f ? 0f : since < 0.18f ? 1.5f * (since - 0.07f) / 0.11f : (since < 0.25f ? 0f : (since - 0.25f) / 0.11f);
                if (s.clickClaw == c && tick - s.clickTick >= 0 && tick - s.clickTick < 7) o = 0f;
                open[c] = o;
                Vector2 j, e;
                CrabSea.Reach(new Vector2(CrabArt.ShoulderX * side, CrabArt.ShoulderY), clawTip[c], CrabArt.ArmLen, CrabArt.ClawLen[c], -side, out j, out e);
                Vector3 sh = W(CrabArt.ShoulderX * side, CrabArt.ShoulderY);
                elbow[c] = W(j.x, j.y); tipW[c] = W(e.x, e.y);
                bool show = peek <= 0f || c == 1;
                if (drawDark) Bone(dark.arm, sh, elbow[c], CrabArt.ArmW * vScale, CrabArt.LegPad * vScale, yDark + 0.0001f);
                if ((drawLit || peek > 0f) && show) Bone(kit.arm, sh, elbow[c], CrabArt.ArmW * vScale, CrabArt.LegPad * vScale, yBright + 0.001f);
            }

            // ---- the shell (or his underside)
            Vector3 mid = W(0f, CrabArt.MeshMidY);
            float sw = CrabArt.MeshHalf * 2f * vScale, sl = CrabArt.MeshLen * vScale;
            if (drawDark) Quad(dark.shell, mid, vF, sw, sl, yDark + 0.0002f);
            if (drawLit)
            {
                Quad(back ? bellyMat : kit.shell, mid, vF, sw, sl, yBright + 0.002f);
                if (back) bellyMat.color = new Color(1f, 1f, 1f, litA);
                else
                {
                    float crack = 0f;
                    if (mode == CrabSea.Mode.MoltStrain || mode == CrabSea.Mode.Shed) crack = Mathf.Clamp01(0.25f + mt / Mathf.Max(1f, s.modeLen));
                    else if (!soft && s.visit == CrabSea.Visit.Fight) crack = Mathf.Clamp01((1f - s.HealthFrac) * 1.3f - 0.15f);
                    Quad(Step(crackMats, crack * litA), mid, vF, sw, sl, yBright + 0.0025f);
                    if (!soft && litA > 0.7f) Hoard(yBright + 0.003f);
                    if (raveK > 0.01f) Lamps(yBright + 0.0035f, yDark, beat, raveK, real);
                }
            }

            // ---- eyes
            if (!back)
            {
                Vector3 at = LookAt(s, map);
                Vector2 want = L(at) - new Vector2(0f, CrabArt.EyeY + 1f);
                float wm = want.magnitude;
                want = wm > 0.001f ? want / wm * Mathf.Min(1f, wm / 6f) : Vector2.zero;
                look = Vector2.Lerp(look, want, 1f - Mathf.Exp(-dt * 7f));
                if (real >= nextBlink) { blinkAt = real; nextBlink = real + UnityEngine.Random.Range(2.5f, 6.5f); }
                float bl = real - blinkAt;
                float lid = bl >= 0f && bl < 0.16f ? Mathf.Abs(bl - 0.08f) / 0.08f : 1f;
                float len = CrabArt.StalkLen * (mode == CrabSea.Mode.MoltRest || mode == CrabSea.Mode.Dying ? 0.55f : s.visit == CrabSea.Visit.Fight ? 1.15f : 1f);
                if (mode == CrabSea.Mode.Dying) lid = Mathf.Min(lid, 1f - CrabSea.Smooth(mt / 200f) * 0.85f);
                for (int k = -1; k <= 1; k += 2)
                {
                    Vector2 b = new Vector2(CrabArt.EyeX * k, CrabArt.EyeY);
                    Vector2 e = b + new Vector2(0.35f * k + 0.42f * look.x, len + 0.25f * look.y) + new Vector2(0.05f * Mathf.Sin(real * 2.3f + k), 0f);
                    Vector3 wb = W(b.x, b.y), we = W(e.x, e.y);
                    if (drawLit || peek > 0f)
                    {
                        float a = Mathf.Max(litA, peek * pres);
                        if (peek > 0f && !drawLit) { Tint(kit, new Color(1f, 1f, 1f, a)); }
                        Bone(kit.stalk, wb, we, 0.6f * vScale, 0.1f * vScale, yBright + 0.004f);
                        eyeMat.color = new Color(1f, 1f, 1f, a);
                        Quad(eyeMat, we, vF, CrabArt.EyeSize * vScale, CrabArt.EyeSize * vScale * Mathf.Max(0.12f, lid), yBright + 0.005f);
                    }
                    if (drawDark) Quad(dark.stalk, (wb + we) * 0.5f, we - wb, 0.6f * vScale, len * vScale, yDark + 0.0003f);
                }
            }

            // ---- claws and their fingers, over everything
            for (int c = 0; c < 2; c++)
            {
                float side = c == 0 ? 1f : -1f;
                Vector3 d = tipW[c] - elbow[c]; d.y = 0f;
                float len = d.magnitude;
                if (len < 1e-4f) continue;
                d /= len;
                float up = 1f + 0.2f * clawLift[c];
                float CL = CrabArt.ClawLen[c] * vScale, CW = CrabArt.ClawW[c] * vScale;
                Vector3 cm = elbow[c] + d * (CL * 0.5f);
                Vector3 r = new Vector3(d.z, 0f, -d.x);
                Vector3 hinge = elbow[c] + d * (CL * CrabArt.HingeAlong) + r * (CW * CrabArt.HingeSide * side);
                Vector3 fd = Turned(d, open[c] * side);                 // the finger opens outward
                float FL = CrabArt.FingerLen[c] * vScale, FW = CrabArt.FingerW[c] * vScale;
                Vector3 fm = hinge + fd * (FL * 0.5f);
                float cAcross = (CW + 2f * CrabArt.ClawPad * vScale) * up, cAlong = (CL + 2f * CrabArt.ClawPad * vScale) * up;
                float fAcross = (FW + 2f * CrabArt.FingerPad * vScale) * up, fAlong = (FL + 2f * CrabArt.FingerPad * vScale) * up;
                if (drawDark)
                {
                    Quad(c == 0 ? dark.clawB : dark.clawS, cm, d, cAcross, cAlong, yDark + 0.0004f);
                    Quad(c == 0 ? dark.finB : dark.finS, fm, fd, fAcross, fAlong, yDark + 0.0005f);
                }
                bool show = drawLit || (peek > 0f && c == 1);
                if (!show) continue;
                if (clawLift[c] > 0.05f && drawLit)
                {
                    // a raised claw throws its shadow further off
                    Quad(shadowMat, cm + new Vector3(0.5f, 0f, -0.7f) * clawLift[c], d, cAcross * 1.1f, cAlong * 1.05f, yDark + 0.0005f);
                }
                Quad(c == 0 ? kit.clawB : kit.clawS, cm, d, cAcross, cAlong, yBright + 0.006f);
                Quad(c == 0 ? kit.finB : kit.finS, fm, fd, fAcross, fAlong, yBright + 0.007f);
            }
        }

        // Where foot i belongs right now (the map), with his legs tucked in by `tuck`.
        static Vector3 RestFoot(int i, float tuck)
        {
            int q = i % 4;
            float side = i < 4 ? 1f : -1f;
            float hx = CrabArt.HipX[q] * side, hy = CrabArt.HipY[q], fx = CrabArt.FootX[q] * side, fy = CrabArt.FootY[q];
            float k = 1f - 0.5f * tuck;
            return W(hx + (fx - hx) * k, hy + (fy - hy) * k);
        }

        // A leg steps only while the legs beside it and the one across from it are on the ground.
        static bool CanStep(int i)
        {
            int q = i % 4, b = i - q;
            if (q > 0 && stepT[b + q - 1] >= 0f) return false;
            if (q < 3 && stepT[b + q + 1] >= 0f) return false;
            return stepT[(i + 4) % 8] < 0f;
        }

        static Vector3 LookAt(CrabSea s, Map map)
        {
            if (s.visit == CrabSea.Visit.Fight)
            {
                if (s.mode != CrabSea.Mode.Stalk && s.mode != CrabSea.Mode.Flee && s.mode != CrabSea.Mode.Flipped) return s.lockAt;
                if (s.target != null && s.target.Spawned) return s.target.DrawPos;
            }
            if (s.mode == CrabSea.Mode.Dig || s.mode == CrabSea.Mode.Eat || s.mode == CrabSea.Mode.Take) return s.focusAt;
            Vector3 m = UI.MouseMapPosition();
            if ((m - s.pos).sqrMagnitude < 60f * 60f) return m;
            return s.pos + s.Fwd * 20f;
        }

        // ------------------------------------------------------------------ what he has taken, stuck to his back
        static void Hoard(float y)
        {
            CrabWorld w = CrabWorld.Get;
            if (w == null) return;
            if (hoardSeen != w.hoardVersion || hoardMats.Count != Mathf.Min(w.hoard.Count, CrabArt.SlotX.Length))
            {
                hoardSeen = w.hoardVersion;
                foreach (Material old in hoardMats) if (old != null) UnityEngine.Object.Destroy(old);
                hoardMats.Clear(); hoardSize.Clear();
                for (int i = 0; i < w.hoard.Count && i < CrabArt.SlotX.Length; i++)
                {
                    Material m = null;
                    float size = 1f;
                    try
                    {
                        Thing t = w.hoard[i];
                        Material src = t != null && t.Graphic != null ? t.Graphic.MatSingleFor(t) : null;
                        if (src != null && src.mainTexture != null)
                        {
                            m = new Material(ShaderDatabase.Transparent);
                            m.mainTexture = src.mainTexture;
                            m.color = src.color;
                            m.renderQueue = 3055;
                            size = Mathf.Clamp(Mathf.Max(t.Graphic.drawSize.x, t.Graphic.drawSize.y), 0.8f, 1.6f);
                        }
                    }
                    catch (Exception) { m = null; }
                    hoardMats.Add(m); hoardSize.Add(size);
                }
            }
            for (int i = 0; i < hoardMats.Count; i++)
            {
                if (hoardMats[i] == null) continue;
                float sz = hoardSize[i] * 1.35f * vScale;
                Quad(hoardMats[i], W(CrabArt.SlotX[i], CrabArt.SlotY[i]), Turned(vF, CrabArt.SlotTurn[i]), sz, sz, y);
            }
        }

        // ------------------------------------------------------------------ the rave
        static readonly Color[] hues = { new Color(1f, 0.25f, 0.55f), new Color(0.25f, 0.9f, 1f), new Color(1f, 0.85f, 0.2f), new Color(0.55f, 1f, 0.35f), new Color(0.75f, 0.4f, 1f) };

        static void Lamps(float y, float yDark, float beat, float k, float real)
        {
            int b = Mathf.FloorToInt(beat);
            float ph = beat - b;
            float kick = Mathf.Exp(-ph * 4.5f);
            for (int i = 0; i < lampMats.Length; i++)
            {
                Color c = hues[(i + b) % hues.Length];
                float on = (i + b) % 2 == 0 ? kick : 0.25f + 0.2f * Mathf.Sin(real * 5f + i);
                lampMats[i].color = new Color(c.r, c.g, c.b, k * (0.25f + 0.75f * on));
                float sz = (1.5f + 0.9f * on) * vScale;
                Quad(lampMats[i], W(CrabArt.LampX[i], CrabArt.LampY[i]), vF, sz, sz, y);
            }
            // and the sand under him takes the colour of the bar
            Color f = hues[(b / 4) % hues.Length];
            floorGlowMat.color = new Color(f.r, f.g, f.b, k * (0.1f + 0.16f * kick));
            Quad(floorGlowMat, vPos, vF, 34f, 34f, yDark + 0.0002f);
        }

        // A ring of crablings, drawn only: they pour in, dance round him on the beat, and pour out again.
        static void Crablings(CrabSea s, float y, float yDark, float real, float beat, float k)
        {
            const int N = 18;
            int b = Mathf.FloorToInt(beat);
            float hop = Mathf.Abs(Mathf.Sin(beat * Mathf.PI));
            float turn = beat * 5f;                                    // the whole ring creeps round
            for (int i = 0; i < 3; i++) crablingMats[i].color = new Color(1f, 1f, 1f, Mathf.Clamp01(k * 1.6f));
            if (s.crablingsOnly) shadowMat.color = new Color(1f, 1f, 1f, 0.42f * k);
            for (int i = 0; i < N; i++)
            {
                float a = (i * 360f / N + turn + 7f * Mathf.Sin(beat * Mathf.PI * 0.5f + i)) * Mathf.Deg2Rad;
                float r = (i % 2 == 0 ? 11.4f : 13.2f) + (1f - k) * 16f + 0.5f * Mathf.Sin(beat * Mathf.PI * 0.25f + i * 1.3f);
                Vector3 p = s.pos + new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r);
                IntVec3 c = CrabSea.CellOf(p);
                if (!c.InBounds(s.map)) continue;
                Vector3 inward = s.pos - p;
                // side to side on the beat, and a hop
                Vector3 side = new Vector3(inward.z, 0f, -inward.x).normalized;
                p += side * (0.35f * Mathf.Sin(beat * Mathf.PI + i * Mathf.PI));
                float up = (i + b) % 2 == 0 ? hop : 0f;
                Quad(shadowMat, p + new Vector3(0.1f, 0f, -0.15f), inward, 1.9f, 1.5f, yDark + 0.0003f);
                float sz = 1f + 0.12f * up;
                Quad(crablingMats[i % 3], p + new Vector3(0f, 0f, 0.3f * up), Turned(inward, 14f * Mathf.Sin(beat * Mathf.PI + i)), 2.3f * sz, 2.1f * sz, y - 0.02f);
            }
        }

        // ------------------------------------------------------------------ bubbles
        static void Bubbles(CrabSea s, float y, float yDark, float real, int tick)
        {
            if (s.bubbles.Count == 0) return;
            bubbleMat.color = new Color(1f, 1f, 1f, 0.95f);
            for (int i = 0; i < s.bubbles.Count; i++)
            {
                CrabBubble b = s.bubbles[i];
                float k = Mathf.Clamp01((tick - b.launchTick) / (float)Mathf.Max(1, b.fireTick - b.launchTick));
                Vector3 d = b.at - b.from; d.y = 0f;
                Vector3 side = new Vector3(d.z, 0f, -d.x).normalized;
                Vector3 p = Vector3.Lerp(b.from, b.at, k) + side * (0.7f * Mathf.Sin(k * 9f + i * 2.1f) * (1f - k));
                float sz = Mathf.Lerp(1.1f, 2.7f, k) * (1f + 0.05f * Mathf.Sin(real * 9f + i));
                Quad(bubbleMat, p + new Vector3(0f, 0f, 0.5f * Mathf.Sin(k * Mathf.PI)), Vector3.forward, sz, sz, y + 0.01f);
                Material ring = Step(ringMats, 0.25f + 0.45f * k);
                Quad(ring, b.at, Vector3.forward, CrabSea.BubbleRadius * 2.2f, CrabSea.BubbleRadius * 2.2f, yDark + 0.0012f);
            }
        }

        // ------------------------------------------------------------------ what is about to happen, on the ground
        static void Telegraphs(CrabSea s, float yDark, float real, int tick)
        {
            if (s.visit != CrabSea.Visit.Fight) return;
            float y = yDark + 0.0012f;
            float mt = s.modeTick, len = Mathf.Max(1f, s.modeLen);
            float k = Mathf.Clamp01(mt / len);
            float pulse = 0.12f * Mathf.Sin(real * (7f + 12f * k));
            switch (s.mode)
            {
                case CrabSea.Mode.PinchWind:
                    Quad(Step(ringMats, 0.4f + 0.45f * k + pulse), s.lockAt, Vector3.forward, CrabSea.PinchRadius * 2.3f, CrabSea.PinchRadius * 2.3f, y);
                    break;
                case CrabSea.Mode.SlamWind:
                    Quad(Step(ringMats, 0.35f + 0.5f * k + pulse), s.lockAt, Vector3.forward, CrabSea.SlamRadius * 2.25f, CrabSea.SlamRadius * 2.25f, y);
                    break;
                case CrabSea.Mode.ChargeWind:
                case CrabSea.Mode.Charge:
                    {
                        float L2 = s.mode == CrabSea.Mode.Charge ? s.chargeLeft : s.chargeLen;
                        if (L2 < 1f) break;
                        laneMat.color = new Color(1f, 0.9f, 0.82f, s.mode == CrabSea.Mode.Charge ? 0.5f : 0.3f + 0.35f * k + pulse);
                        Quad(laneMat, s.pos + s.chargeDir * (L2 * 0.5f + 2f), s.chargeDir, 12f, L2 + 6f, y);
                    }
                    break;
                case CrabSea.Mode.DropWind:
                    {
                        int clicks = Mathf.FloorToInt(mt / 28f);
                        for (int i = 0; i <= clicks && i < 4; i++)
                        {
                            float r = CrabSea.DropRadius * (i + 1) / 4f;
                            float flash = i == clicks ? Mathf.Exp(-(mt - clicks * 28f) * 0.12f) : 0f;
                            Quad(Step(ringMats, 0.3f + 0.6f * flash), s.pos, Vector3.forward, r * 2.1f, r * 2.1f, y + 0.0001f * i);
                        }
                    }
                    break;
                case CrabSea.Mode.Drop:
                    if (mt <= CrabSea.DropRingTicks + 12)
                    {
                        float r = CrabSea.DropRadius * Mathf.Min(1f, mt / CrabSea.DropRingTicks);
                        float a = mt <= CrabSea.DropRingTicks ? 1f : 1f - (mt - CrabSea.DropRingTicks) / 12f;
                        Quad(Step(ringMats, a), s.pos, Vector3.forward, r * 2.1f, r * 2.1f, y);
                    }
                    break;
                case CrabSea.Mode.Burrowed:
                    {
                        float left = s.modeLen - mt;
                        if (left > 95f) break;
                        float g = 1f - left / 95f;
                        Quad(Step(groundMats, 0.3f + 0.7f * g), s.lockAt, Turned(Vector3.forward, 40f), 11f, 11f, y - 0.0002f);
                        Quad(Step(ringMats, 0.3f + 0.5f * g + pulse), s.lockAt, Vector3.forward, CrabSea.BurstRadius * 2.2f, CrabSea.BurstRadius * 2.2f, y);
                    }
                    break;
            }
        }
    }
}
