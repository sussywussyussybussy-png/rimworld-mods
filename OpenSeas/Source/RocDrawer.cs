// Draws a storm gull - Mother Carey, or the one you raised from her egg - from the pieces RocPaint paints (on a
// background thread, at startup).
//
// A gull is a kit on joints, so how she holds herself is a handful of numbers (RocPose): the angle of each wing bone,
// how far the tail is fanned, what the feet are doing, and whether the wings are folded away altogether. RocBody.Lay
// turns a pose into pieces - which one, where on her, pointing which way, how big - in the order they lie on one
// another, and both the drawer and the shadow baker go through it, so they cannot disagree.
//
// Her shadow is the one thing that is not drawn from the pieces each frame: black pieces would show their seams
// where they overlap, and a soft shadow needs a blur. So each of her standing poses is flattened into one soft
// silhouette at startup, and the nearest one is laid on the ground under her, farther off and fainter the higher
// she is.
using System;
using System.Collections.Generic;
using System.Threading;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    // ------------------------------------------------------------------ how she holds herself
    public struct RocPose
    {
        public float arm, fore, hand;      // each wing bone, degrees forward of straight out
        public float tail;                 // the fan: 1 = as painted
        public int feet;                   // 0 tucked, 1 trailing, 2 thrust out
        public bool folded;                // on the ground: the wings shut over her back

        public RocPose(float arm, float fore, float hand, float tail, int feet, bool folded)
        {
            this.arm = arm; this.fore = fore; this.hand = hand; this.tail = tail; this.feet = feet; this.folded = folded;
        }

        public static readonly RocPose Soar = new RocPose(20f, -3f, -22f, 0.72f, 1, false);
        public static readonly RocPose Up = new RocPose(31f, -24f, -46f, 0.66f, 1, false);          // the top of a wingbeat, seen from above
        public static readonly RocPose Glide = new RocPose(30f, -28f, -52f, 0.55f, 0, false);
        public static readonly RocPose Stoop = new RocPose(40f, -62f, -88f, 0.42f, 0, false);
        public static readonly RocPose Brake = new RocPose(30f, 14f, 6f, 1.3f, 2, false);
        public static readonly RocPose Folded = new RocPose(40f, -62f, -88f, 0.4f, 0, true);

        public static RocPose Lerp(RocPose a, RocPose b, float t)
        {
            t = t < 0f ? 0f : t > 1f ? 1f : t;
            RocPose near = t < 0.5f ? a : b;
            return new RocPose(a.arm + (b.arm - a.arm) * t, a.fore + (b.fore - a.fore) * t, a.hand + (b.hand - a.hand) * t, a.tail + (b.tail - a.tail) * t, near.feet, near.folded);
        }
    }

    public delegate void RocPiece(int piece, float lx, float ly, float dx, float dy, float across, float along);

    // ------------------------------------------------------------------ her pieces, laid out (no Unity here: the shadow baker runs off the main thread)
    public static class RocBody
    {
        public const int Foot = 0, FootBand = 1, Tail = 2, HandR = 3, HandL = 4, ForeR = 5, ForeL = 6, ArmR = 7, ArmL = 8, FootTop = 9, FootBandTop = 10,
            Body = 11, FoldR = 12, FoldL = 13, Deck = 14, Head = 15, Count = 16;

        // Her own space: +y is ahead of her, +x her right, in cells; her middle (between the shoulders, a little back) is 0,0.
        // Each piece: its middle, the way its length runs, and its size across and along.
        public static void Lay(RocPose p, float headTurn, bool deck, RocPiece piece)
        {
            if (p.feet == 1)
                for (int side = -1; side <= 1; side += 2)
                    piece(side > 0 ? FootBand : Foot, 0.75f * side, -3.6f - RocArt.FootSpan * 0.5f, 0.06f * side, -1f, RocArt.FootHalf * 2f, RocArt.FootSpan);
            piece(Tail, 0f, RocArt.TailY - (RocArt.TailRoot - RocArt.TailSpan * 0.5f), 0f, 1f, RocArt.TailHalf * 2f * p.tail, RocArt.TailSpan);
            if (!p.folded)
            {
                // the hands first, then the forearms, then the arms: each lies over the one farther out
                for (int part = 2; part >= 0; part--)
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float ax = RocArt.ShoulderX * side, ay = RocArt.ShoulderY, dx = 0f, dy = 0f;
                        for (int q = 0; q <= part; q++)
                        {
                            float deg = q == 0 ? p.arm : q == 1 ? p.fore : p.hand, len = q == 0 ? RocArt.ArmLen : q == 1 ? RocArt.ForeLen : RocArt.HandLen;
                            double a = deg * Math.PI / 180.0;
                            dx = (float)Math.Cos(a) * side; dy = (float)Math.Sin(a);
                            if (q < part) { ax += dx * len; ay += dy * len; }
                        }
                        float s0 = part == 0 ? RocArt.ArmS0 : part == 1 ? RocArt.ForeS0 : RocArt.HandS0;
                        float span = part == 0 ? RocArt.ArmSpan : part == 1 ? RocArt.ForeSpan : RocArt.HandSpan;
                        float half = part == 0 ? RocArt.ArmHalf : part == 1 ? RocArt.ForeHalf : RocArt.HandHalf;
                        float bone = (part == 0 ? RocArt.ArmBone : part == 1 ? RocArt.ForeBone : RocArt.HandBone) * side;     // mirrored for her left
                        int id = part == 0 ? (side > 0 ? ArmR : ArmL) : part == 1 ? (side > 0 ? ForeR : ForeL) : (side > 0 ? HandR : HandL);
                        float rx = dy, ry = -dx, mid = s0 + span * 0.5f;
                        piece(id, ax + dx * mid - rx * bone, ay + dy * mid - ry * bone, dx, dy, half * 2f, span);
                    }
            }
            if (p.feet == 2)
                for (int side = -1; side <= 1; side += 2)
                {
                    float dx = 0.24f * side, dy = 1f, m = (float)Math.Sqrt(dx * dx + dy * dy); dx /= m; dy /= m;
                    piece(side > 0 ? FootBandTop : FootTop, 1.5f * side + dx * RocArt.FootSpan * 0.7f, 2.9f + dy * RocArt.FootSpan * 0.7f, dx, dy, RocArt.FootHalf * 2f * 1.4f, RocArt.FootSpan * 1.4f);
                }
            piece(Body, 0f, RocArt.BodyS0 + RocArt.BodySpan * 0.5f, 0f, 1f, RocArt.BodyHalf * 2f, RocArt.BodySpan);
            if (p.folded)
                for (int side = -1; side <= 1; side += 2)
                {
                    float dx = 0.13f * side, dy = 1f, m = (float)Math.Sqrt(dx * dx + dy * dy); dx /= m; dy /= m;
                    float off = RocArt.FoldSpan * 0.5f - RocArt.FoldShoulder;
                    piece(side > 0 ? FoldR : FoldL, 1.3f * side + dx * off, 1.9f + dy * off, dx, dy, RocArt.FoldHalf * 2f, RocArt.FoldSpan);
                }
            if (deck) piece(Deck, 0f, RocArt.DeckY, 0f, 1f, RocPaint.DeckAcross, RocPaint.DeckAlong);
            {
                double t = headTurn * Math.PI / 180.0;
                float dx = (float)Math.Sin(t), dy = (float)Math.Cos(t);
                const float neckY = 2.5f;                                         // the neck turns here
                float sx = dx * (RocArt.HeadY - neckY), sy = neckY + dy * (RocArt.HeadY - neckY), mid = RocArt.HeadS0 + RocArt.HeadSpan * 0.5f;
                piece(Head, sx + dx * mid, sy + dy * mid, dx, dy, RocArt.HeadHalf * 2f, RocArt.HeadSpan);
            }
        }

        // The texture of a piece, out of a painted skin.
        public static FeederTex TexOf(RocSkin k, FeederTex deck, int piece)
        {
            switch (piece)
            {
                case Foot: case FootTop: return k.foot;
                case FootBand: case FootBandTop: return k.footBand;
                case Tail: return k.tail;
                case HandR: return k.hand; case HandL: return k.handL;
                case ForeR: return k.fore; case ForeL: return k.foreL;
                case ArmR: return k.arm; case ArmL: return k.armL;
                case Body: return k.body;
                case FoldR: return k.folded; case FoldL: return k.foldedL;
                case Deck: return deck;
                default: return k.head;
            }
        }
    }

    [StaticConstructorOnStartup]
    public static class RocDrawer
    {
        static RocDrawer()
        {
            artThread = new Thread(Paint);
            artThread.IsBackground = true;
            artThread.Priority = System.Threading.ThreadPriority.BelowNormal;
            artThread.Start();
        }

        // ------------------------------------------------------------------ painted on the background thread
        public const int Skins = 3;
        public const int Egg = 0, Nest = 1, Chick = 2, Petrel = 3, Blob = 4, Ring = 5, Sprites = 6;
        const float ShadowHalfX = 22f, ShadowHalfY = 13f;
        const int ShadowPpc = 6;

        static Thread artThread;
        static volatile bool artDone;
        static string artError;
        static readonly RocSkin[] skinTex = new RocSkin[Skins];
        static FeederTex deckTex;
        static readonly FeederTex[] spriteTex = new FeederTex[Sprites];
        static readonly RocPose[] shadowPose = { RocPose.Folded, RocPose.Stoop, RocPose.Glide, RocPose.Soar, RocPose.Brake };
        static readonly FeederTex[] shadowTex = new FeederTex[5];

        static void Paint()
        {
            try
            {
                for (int k = 0; k < Skins; k++) skinTex[k] = RocPaint.Skin(k);
                deckTex = RocPaint.Howdah();
                spriteTex[Egg] = RocPaint.Egg(); spriteTex[Nest] = RocPaint.Nest(); spriteTex[Chick] = RocPaint.Chick(); spriteTex[Petrel] = RocPaint.Petrel();
                spriteTex[Blob] = CrabPaint.Blob(false); spriteTex[Ring] = FeederArt.Ring(false);
                for (int i = 0; i < shadowPose.Length; i++) shadowTex[i] = BakeShadow(skinTex[0], shadowPose[i]);
            }
            catch (Exception e) { artError = e.ToString(); }
            artDone = true;
        }

        // One pose, flattened: every piece's shape laid into one picture, then blurred.
        static FeederTex BakeShadow(RocSkin skin, RocPose pose)
        {
            int W = (int)(ShadowHalfX * 2f * ShadowPpc), H = (int)(ShadowHalfY * 2f * ShadowPpc);
            float[] m = new float[W * H], tmp = new float[W * H];
            RocBody.Lay(pose, 0f, false, delegate(int piece, float lx, float ly, float dx, float dy, float across, float along)
            {
                FeederTex t = RocBody.TexOf(skin, null, piece);
                if (t == null) return;
                float len = (float)Math.Sqrt(dx * dx + dy * dy); dx /= len; dy /= len;
                float rx = dy, ry = -dx, reach = (across + along) * 0.5f;
                int x0 = Math.Max(0, (int)((lx - reach + ShadowHalfX) * ShadowPpc)), x1 = Math.Min(W - 1, (int)((lx + reach + ShadowHalfX) * ShadowPpc));
                int y0 = Math.Max(0, (int)((ly - reach + ShadowHalfY) * ShadowPpc)), y1 = Math.Min(H - 1, (int)((ly + reach + ShadowHalfY) * ShadowPpc));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float bx = (x + 0.5f) / ShadowPpc - ShadowHalfX - lx, by = (y + 0.5f) / ShadowPpc - ShadowHalfY - ly;
                        float u = (bx * rx + by * ry) / across + 0.5f, v = (bx * dx + by * dy) / along + 0.5f;
                        if (u < 0f || u >= 1f || v < 0f || v >= 1f) continue;
                        float a = t.Px[((int)(v * t.H) * t.W + (int)(u * t.W)) * 4 + 3] / 255f;
                        if (a > m[y * W + x]) m[y * W + x] = a;
                    }
            });
            const int R = 3;
            for (int pass = 0; pass < 2; pass++)
            {
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        float sum = 0f; int c = 0;
                        for (int d = -R; d <= R; d++) { int xx = x + d; if (xx < 0 || xx >= W) continue; sum += m[y * W + xx]; c++; }
                        tmp[y * W + x] = sum / c;
                    }
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        float sum = 0f; int c = 0;
                        for (int d = -R; d <= R; d++) { int yy = y + d; if (yy < 0 || yy >= H) continue; sum += tmp[yy * W + x]; c++; }
                        m[y * W + x] = sum / c;
                    }
            }
            var o = new FeederTex { W = W, H = H, Px = new byte[W * H * 4] };
            for (int i = 0; i < W * H; i++) o.Px[i * 4 + 3] = (byte)(Math.Min(1f, m[i]) * 255f);
            return o;
        }

        // ------------------------------------------------------------------ materials
        class Kit { public Material[] piece = new Material[RocBody.Count]; public Material handGlowR, handGlowL, headGlow; }
        static readonly Kit[] kits = new Kit[Skins];
        static readonly Material[][] shadowMats = new Material[5][];
        static readonly Material[] spriteMats = new Material[Sprites];
        static Material[] ringMats, blobMats, sprayMats;
        static bool ready, failed;
        const int Steps = 10;
        const int Q0 = 3082;                    // over the other leviathans: she is above them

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
            for (int i = 0; i < Steps; i++) { r[i] = Mat(t, s, queue); r[i].color = new Color(c.r, c.g, c.b, c.a * (i + 1) / (float)Steps); }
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

        // False while the paint is still drying (the first seconds after the game starts).
        public static bool Ensure()
        {
            if (ready) return true;
            if (failed || !artDone) return false;
            if (artError != null) { failed = true; Log.Error("[Open Seas] the storm gull could not be painted: " + artError); return false; }
            Shader tr = ShaderDatabase.Transparent, glow = ShaderDatabase.MoteGlow;
            Texture2D deck = Tex(deckTex);
            for (int k = 0; k < Skins; k++)
            {
                RocSkin s = skinTex[k];
                var kit = new Kit();
                var made = new Dictionary<FeederTex, Texture2D>();
                for (int p = 0; p < RocBody.Count; p++)
                {
                    if (p == RocBody.Deck) { kit.piece[p] = Mat(deck, tr, Q0 + p); continue; }
                    FeederTex f = RocBody.TexOf(s, null, p);
                    Texture2D t;
                    if (!made.TryGetValue(f, out t)) { t = Tex(f); made[f] = t; }
                    kit.piece[p] = Mat(t, tr, Q0 + p);
                }
                if (s.handGlow != null)
                {
                    var c = new Color(0.5f, 0.82f, 1f, 1f);
                    kit.handGlowR = Mat(Tex(s.handGlow), glow, Q0 + 20); kit.handGlowR.color = c;
                    kit.handGlowL = Mat(Tex(s.handGlowL), glow, Q0 + 20); kit.handGlowL.color = c;
                    kit.headGlow = Mat(Tex(s.headGlow), glow, Q0 + 21); kit.headGlow.color = c;
                }
                kits[k] = kit;
                skinTex[k] = null;
            }
            for (int i = 0; i < shadowTex.Length; i++) { shadowMats[i] = Stepped(Tex(shadowTex[i]), tr, 2516, new Color(1f, 1f, 1f, 1f)); shadowTex[i] = null; }
            for (int i = 0; i < Sprites; i++) spriteMats[i] = Mat(Tex(spriteTex[i]), tr, i == Petrel ? Q0 + 24 : 2900);
            ringMats = Stepped((Texture2D)spriteMats[Ring].mainTexture, tr, Q0 + 26, new Color(1f, 1f, 1f, 1f));
            blobMats = Stepped((Texture2D)spriteMats[Blob].mainTexture, tr, 2517, new Color(1f, 1f, 1f, 1f));
            sprayMats = Stepped((Texture2D)spriteMats[Blob].mainTexture, tr, Q0 + 25, new Color(0.9f, 0.96f, 1f, 1f));
            deckTex = null;
            ready = true;
            return true;
        }

        // ------------------------------------------------------------------ drawing
        public static void Quad(Material m, Vector3 at, Vector3 dir, float across, float along, float y)
        {
            if (m == null) return;
            dir.y = 0f;
            if (dir.sqrMagnitude < 1e-8f) dir = Vector3.forward;
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y, at.z), Quaternion.LookRotation(dir), new Vector3(across, 1f, along)), m, 0);
        }

        public static Vector3 Dir(float heading)
        {
            float h = heading * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(h), 0f, Mathf.Cos(h));
        }

        // Altitudes: over everything that stands on the map, under the weather and the night.
        public static float YBody { get { return AltitudeLayer.Skyfaller.AltitudeFor() + 0.02f; } }
        public static float YUnder { get { return AltitudeLayer.LayingPawn.AltitudeFor() - 0.03f; } }          // just under the vehicle that is her back
        public static float YShadow { get { return AltitudeLayer.Shadows.AltitudeFor() + 0.01f; } }
        public static float YRider { get { return AltitudeLayer.Skyfaller.AltitudeFor() + 0.06f; } }

        // The gull herself. at: her middle on the map; heading: degrees clockwise from north; lift: 0 on the ground, 1
        // low, 2 high (it sets how far off and how faint the shadow is, and how big she looks).
        // yLow is for her back (her riders are drawn over it), yHigh for the rest of her (over everything on the map).
        public static void Draw(Vector3 at, float heading, float scale, RocPose pose, float headTurn, int skin, bool deck, float lift, float yLow, float yHigh)
        {
            if (!Ensure()) return;
            Kit kit = kits[skin];
            Vector3 f = Dir(heading), r = new Vector3(f.z, 0f, -f.x);
            float look = scale * (1f + 0.07f * lift);

            // the shadow
            int best = 0;
            if (!pose.folded)
            {
                float bd = 1e9f;
                for (int i = 1; i < shadowPose.Length; i++) { float d = Mathf.Abs(shadowPose[i].hand - pose.hand); if (d < bd) { bd = d; best = i; } }
            }
            float off = 0.5f + 3.6f * lift;
            Quad(Step(shadowMats[best], 0.46f - 0.11f * lift), at + new Vector3(0.62f, 0f, -0.78f) * off * scale, f, ShadowHalfX * 2f * scale * (1f + 0.05f * lift), ShadowHalfY * 2f * scale * (1f + 0.05f * lift), YShadow);

            RocBody.Lay(pose, headTurn, deck, delegate(int piece, float lx, float ly, float dx, float dy, float across, float along)
            {
                Vector3 w = at + (r * lx + f * ly) * look, d = r * dx + f * dy;
                float y = piece == RocBody.Body || piece == RocBody.FoldR || piece == RocBody.FoldL || piece == RocBody.Deck ? yLow : yHigh;
                float py = y + 0.0004f * piece;
                Quad(kit.piece[piece], w, d, across * look, along * look, py);
                if (kit.handGlowR != null)
                {
                    if (piece == RocBody.HandR) Quad(kit.handGlowR, w, d, across * look, along * look, y + 0.009f);
                    else if (piece == RocBody.HandL) Quad(kit.handGlowL, w, d, across * look, along * look, y + 0.009f);
                    else if (piece == RocBody.Head) Quad(kit.headGlow, w, d, across * look, along * look, y + 0.0095f);
                }
            });
        }

        // Where a point of her own space (cells; +y ahead, +x her right) is on the map, as she is drawn.
        public static Vector3 Point(Vector3 at, float heading, float scale, float lift, float lx, float ly)
        {
            Vector3 f = Dir(heading), r = new Vector3(f.z, 0f, -f.x);
            return at + (r * lx + f * ly) * scale * (1f + 0.07f * lift);
        }

        // One of the things that go with her (an egg, a nest, a chick, a petrel).
        public static void Sprite(int which, Vector3 at, float heading, float across, float along, float y)
        {
            if (!Ensure()) return;
            Quad(spriteMats[which], at, Dir(heading), across, along, y);
        }

        // A ring opening on the ground (a shockwave), a dark blot (a small shadow), and a pale one (spray).
        public static void RingAt(Vector3 at, float size, float alpha, float y) { if (Ensure()) Quad(Step(ringMats, alpha), at, Vector3.forward, size, size, y); }
        public static void BlotAt(Vector3 at, float size, float alpha, float y) { if (Ensure()) Quad(Step(blobMats, alpha), at, Vector3.forward, size, size, y); }
        public static void SprayAt(Vector3 at, float size, float alpha, float y) { if (Ensure()) Quad(Step(sprayMats, alpha), at, Vector3.forward, size, size, y); }
    }
}
