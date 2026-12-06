// Mother Carey, painted: the fifth leviathan, a storm gull the size of a roc (Design\briefs\mother-carey.md).
// Not yet in the game: this is her kit, used so far only by the offline preview (Design\roc-preview\tool).
//
// She is seen from above, so she is all wing: thirty-six tiles from tip to tip when she soars. Each wing is three
// pieces that turn on their joints - the arm (shoulder to elbow, with the long inner feathers), the forearm (elbow to
// wrist, with the secondaries) and the hand (the ten primaries, fanned) - so the same kit soars, glides swept back,
// brakes with everything spread, and tucks into the stoop. Folded on the ground a wing is a different shape altogether
// (the feathers stack), so that is a piece of its own. Then: the body, the head on its neck (it turns, and looks at
// you), the tail (a fan that spreads), a webbed foot with talons a gull has no business having, and one foot that
// still wears somebody's survey band.
//
// Two plumages:
//   fair      - a great gull: white head, breast and tail, a slate back and wings with a white trailing edge, black
//               wingtips with white mirrors, a yellow bill with the red spot, a pale eye in a red ring;
//   mourning  - what she is after you have taken her egg: soot black all over like the storm petrels that follow her,
//               with their white rump, and corposant (St. Elmo's fire) burning on her wingtips, her bill and her eyes.
// And what goes with her: her egg, her nest of driftwood and stolen things, her chick, and one of her chickens (a
// storm petrel).
//
// Everything is painted in its own space, in cells, with a height at every pixel that is then lit (LeviathanArt.Layer).
// Row 0 of every texture is the BACK of the piece - the shoulder end of a wing bone, the tips of the tail - so a quad
// whose v runs along the piece shows it the right way. Wing pieces are painted for her RIGHT wing: along the bone is s
// (the joint nearer the body is s = 0), +x is the trailing side (where the feathers go), -x the leading edge.
using System;
using System.Collections.Generic;
using Layer = OpenSeas.LeviathanArt.Layer;
using V3 = OpenSeas.LeviathanArt.V3;

namespace OpenSeas
{
    // ------------------------------------------------------------------ her measurements (cells)
    public static class RocArt
    {
        public const float ShoulderX = 1.5f, ShoulderY = 1.3f;
        public const float ArmLen = 4.6f, ForeLen = 5.4f, HandLen = 4.2f;
        // each wing piece's canvas: from S0 for Span along its bone, Half to each side, with the bone lying at x = Bone
        public const float ArmS0 = -1.0f, ArmSpan = 6.8f, ArmHalf = 3.3f, ArmBone = -2.3f;
        public const float ForeS0 = -1.0f, ForeSpan = 7.4f, ForeHalf = 3.4f, ForeBone = -2.4f;
        public const float HandS0 = -1.0f, HandSpan = 13.4f, HandHalf = 4.7f, HandBone = -3.7f;
        public const float BodyS0 = -5.4f, BodySpan = 9.4f, BodyHalf = 2.7f;          // her middle (between the shoulders, a little back) is y = 0
        public const float HeadS0 = -2.2f, HeadSpan = 6.0f, HeadHalf = 1.8f;          // the skull's middle is s = 0
        public const float HeadY = 4.3f;                                               // where the skull sits when she looks straight ahead
        public const float TailSpan = 5.6f, TailHalf = 3.8f, TailRoot = 5.0f, TailY = -3.7f;   // the fan's pivot: s = TailRoot in the piece, y = TailY on her
        public const float FootSpan = 3.6f, FootHalf = 1.4f;
        public const float FoldSpan = 10.6f, FoldHalf = 2.0f, FoldShoulder = 9.6f;    // the folded wing: its shoulder is s = FoldShoulder
        public const float DeckY = -0.8f;                                              // where the middle of the riding deck sits on her
        public const int Px = 48;                                                      // pixels to a cell
    }

    public class RocSkin
    {
        public FeederTex body, head, tail, foot, footBand;
        public FeederTex arm, fore, hand, folded;             // her right wing
        public FeederTex armL, foreL, handL, foldedL;         // her left (mirrored)
        public FeederTex handGlow, handGlowL, headGlow;       // mourning only: where the corposant burns
    }

    public static class RocPaint
    {
        public const int Fair = 0, Mourning = 1, Juvenile = 2;

        static float S(float a, float b, float x) { return LeviathanArt.S(a, b, x); }
        static float Lerp(float a, float b, float t) { return LeviathanArt.Lerp(a, b, t); }
        static float Sin(float x) { return (float)Math.Sin(x); }
        static float Cos(float x) { return (float)Math.Cos(x); }
        static float Sq(float x) { return x * x; }
        static float Bell(float x, float w) { return LeviathanArt.Bell(x, w); }
        static float Fbm(float x, float y) { return LeviathanArt.Fbm(x, y); }
        static float Sqrt(float x) { return (float)Math.Sqrt(Math.Max(0f, x)); }
        static int P(float cells) { return (int)Math.Round(cells * RocArt.Px); }

        // ------------------------------------------------------------------ colours
        class Pal { public V3 white, slate, slateLight, black, edge, bill, billTip, spot, iris, ring, foot, web, talon; public bool storm; public float mottle; }

        static Pal Colours(int skin)
        {
            var p = new Pal();
            if (skin == Mourning)
            {
                p.storm = true;
                p.white = new V3(0.17f, 0.16f, 0.17f); p.slate = new V3(0.10f, 0.10f, 0.11f); p.slateLight = new V3(0.15f, 0.15f, 0.16f);
                p.black = new V3(0.04f, 0.04f, 0.05f); p.edge = new V3(0.30f, 0.30f, 0.33f);
                p.bill = new V3(0.09f, 0.09f, 0.10f); p.billTip = new V3(0.22f, 0.26f, 0.30f); p.spot = new V3(0.55f, 0.85f, 1f);
                p.iris = new V3(0.75f, 0.93f, 1f); p.ring = new V3(0.05f, 0.05f, 0.06f);
                p.foot = new V3(0.13f, 0.12f, 0.13f); p.web = new V3(0.09f, 0.08f, 0.09f); p.talon = new V3(0.02f, 0.02f, 0.02f);
            }
            else if (skin == Juvenile)
            {
                // a young gull: mottled brown and buff all over, a dark bill and a dark eye, for its first years
                p.mottle = 0.8f;
                p.white = new V3(0.80f, 0.74f, 0.64f); p.slate = new V3(0.40f, 0.33f, 0.27f); p.slateLight = new V3(0.54f, 0.46f, 0.38f);
                p.black = new V3(0.13f, 0.10f, 0.09f); p.edge = new V3(0.86f, 0.80f, 0.70f);
                p.bill = new V3(0.20f, 0.17f, 0.16f); p.billTip = new V3(0.10f, 0.09f, 0.09f); p.spot = new V3(0.62f, 0.44f, 0.40f);
                p.iris = new V3(0.22f, 0.15f, 0.10f); p.ring = new V3(0.10f, 0.08f, 0.07f);
                p.foot = new V3(0.80f, 0.62f, 0.58f); p.web = new V3(0.68f, 0.50f, 0.47f); p.talon = new V3(0.10f, 0.09f, 0.09f);
            }
            else
            {
                p.white = new V3(0.96f, 0.96f, 0.93f); p.slate = new V3(0.33f, 0.37f, 0.43f); p.slateLight = new V3(0.42f, 0.46f, 0.52f);
                p.black = new V3(0.06f, 0.06f, 0.07f); p.edge = new V3(0.97f, 0.97f, 0.95f);
                p.bill = new V3(0.96f, 0.78f, 0.18f); p.billTip = new V3(0.98f, 0.90f, 0.55f); p.spot = new V3(0.86f, 0.13f, 0.08f);
                p.iris = new V3(0.97f, 0.92f, 0.55f); p.ring = new V3(0.85f, 0.18f, 0.10f);
                p.foot = new V3(0.93f, 0.62f, 0.60f); p.web = new V3(0.82f, 0.46f, 0.46f); p.talon = new V3(0.10f, 0.09f, 0.09f);
            }
            return p;
        }

        // ------------------------------------------------------------------ feathers
        // Over what is already painted there (the next feather lies on the last).
        static void Over(Layer L, int i, V3 c, float hh, float k, float sp)
        {
            float a0 = L.A[i];
            if (a0 <= 0.003f) { L.Set(i, c); L.Hh[i] = hh; L.Sp[i] = sp; L.A[i] = k; return; }
            L.Mix(i, c, k); L.Hh[i] += (hh - L.Hh[i]) * k; L.Sp[i] += (sp - L.Sp[i]) * k;
            if (k > a0) L.A[i] = k;
        }

        // Small body feathers, laid like shingles with their tips toward -s. Says how far along its feather this point
        // is (0 where it comes out from under the one ahead, 1 at its tip), how near the feather's rim, and gives each
        // feather a number of its own (for its tone).
        static float Scallop(float x, float s, float w, out float rim, out float id)
        {
            float rowH = w * 0.5f, R = w * 0.62f;
            int top = (int)Math.Floor((s + R) / rowH), bottom = (int)Math.Ceiling((s - R) / rowH);
            // the feathers rooted farther ahead lie on top
            for (int r = top; r >= bottom; r--)
            {
                float cn = x / w - 0.5f * (r & 1);
                float c = (float)Math.Round(cn);
                float dx = (cn - c) * w, ds = s - r * rowH;
                float d2 = dx * dx + ds * ds;
                if (d2 > R * R) continue;
                rim = (float)Math.Sqrt(d2) / R;
                id = Fbm(c * 3.7f + r * 1.3f, r * 2.9f - c * 0.7f);
                return Math.Max(0f, Math.Min(1f, (0.5f - 0.5f * ds / R - 0.55f) / 0.45f));
            }
            rim = 1f; id = 0.5f; return 0f;
        }

        // How one kind of feather is coloured along its length: its own colour, then (from darkFrom) a dark end, a
        // white mirror in the dark (at mirror, if any), and a tip of another colour (from tipFrom). Glow from glowFrom.
        class Plume
        {
            public V3 col, dark, tip, fringe;
            public float darkFrom = 2f, tipFrom = 2f, mirror = -1f, fringeK = 0f, gloss = 0.22f, glowFrom = 2f;
        }

        // One feather from its root to its tip, w across at its widest, lying `lift` high.
        static void Feather(Layer L, float x0, float s0, float x1, float s1, float w, Plume p, float lift, float seed)
        {
            float mx = Lerp(x0, x1, 0.6f), ms = Lerp(s0, s1, 0.6f);
            L.Seg(x0, s0, w * 0.3f, mx, ms, w * 0.5f, 0f, 0.6f);
            L.Seg(mx, ms, w * 0.5f, x1, s1, w * 0.27f, 0.6f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.8f, dn);
                V3 c = V3.Mix(p.col, p.dark, S(p.darkFrom - 0.07f, p.darkFrom + 0.07f, t));
                if (p.mirror > 0f) c = V3.Mix(c, p.tip, Bell(t - p.mirror, 0.045f) * S(0.95f, 0.55f, dn));
                c = V3.Mix(c, p.tip, S(p.tipFrom - 0.03f, p.tipFrom + 0.03f, t));
                c = c * (0.9f + 0.2f * Fbm(t * 9f + seed, dn * 3f + seed * 0.7f)) * (0.965f + 0.07f * Sin(t * 140f + dn * 22f));     // the barbs
                c = V3.Mix(c, p.fringe, p.fringeK * S(0.7f, 1f, dn));
                float shaft = S(0.13f, 0.02f, dn);
                c = V3.Mix(c, c * 1.35f, shaft * 0.4f);
                Over(L, i, c, lift + 0.07f * w * (1f - dn * dn) + 0.018f * shaft, k, p.gloss);
                if (t > p.glowFrom) L.Em[i] = Math.Max(L.Em[i], k * S(p.glowFrom, 1f, t) * (0.55f + 0.45f * shaft));
            });
        }

        // The wing's own arm: the bone under its small feathers, and the pale leading edge.
        static void Ridge(Layer L, Pal p, float bx, float s0, float r0, float s1, float r1, float lift, float seed)
        {
            L.Seg(bx, s0, r0, bx, s1, r1, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float x = L.X(i % L.W, i / L.W), s = L.rowS[i / L.W];
                float rim, id, tt = Scallop(s + seed, -x, 0.36f, out rim, out id);        // small feathers, tips toward the trailing side
                V3 c = p.slate * (0.78f + 0.26f * tt) * (0.93f + 0.14f * id);
                c = V3.Mix(c, p.storm ? p.edge : new V3(0.62f, 0.66f, 0.72f), S(0.7f, 1f, rim) * S(0.45f, 0.9f, tt) * 0.4f);
                c = V3.Mix(c, p.edge, S(0.35f, 0.9f, (bx - x) / Lerp(r0, r1, t)) * 0.9f);
                Over(L, i, c, lift + 0.42f * Lerp(r0, r1, t) * Sqrt(1f - dn * dn) + 0.03f * tt, S(1f, 0.78f, dn), 0.18f);
            });
        }

        // A row of covert feathers over the roots of the long ones (painted far end first: the near ones lie on top).
        static void Coverts(Layer L, Plume p, float bx, float off, float sA, float sB, int n, float len, float w, float slant, float lift, float seed)
        {
            for (int k = n - 1; k >= 0; k--)
            {
                float s = Lerp(sA, sB, n == 1 ? 0f : k / (n - 1f));
                Feather(L, bx + off, s, bx + off + len, s - slant, w, p, lift + 0.012f * (n - k), seed + k * 3.1f);
            }
        }

        static Plume Flight(Pal p)
        {
            return new Plume { col = p.slate, dark = p.black, tip = p.edge, fringe = p.slateLight, fringeK = 0.35f, tipFrom = 0.86f };
        }
        static Plume Covert(Pal p)
        {
            return new Plume { col = p.slateLight, dark = p.black, tip = p.edge, fringe = p.storm ? p.edge : new V3(0.62f, 0.66f, 0.72f), fringeK = 0.55f };
        }

        // ------------------------------------------------------------------ the wing, spread: three pieces
        static Layer PaintArm(Pal p)
        {
            float bx = RocArt.ArmBone, len = RocArt.ArmLen;
            var L = new Layer(P(RocArt.ArmHalf * 2f), P(RocArt.ArmSpan), RocArt.ArmS0, RocArt.ArmSpan, delegate(float s) { return RocArt.ArmHalf; });
            Plume fl = Flight(p), cv = Covert(p);
            // the long inner feathers: shorter and more swept toward her the nearer the body
            for (int k = 9; k >= 0; k--)
            {
                float u = k / 9f, s = Lerp(0.2f, len + 0.1f, u);
                Feather(L, bx + 0.3f, s, bx + Lerp(3.9f, 5.0f, u), s - Lerp(1.2f, 0.45f, u), 0.74f, fl, 0.02f * (10 - k), 40f + k * 1.9f);
            }
            Coverts(L, cv, bx, 0.25f, -0.1f, len + 0.2f, 11, 2.5f, 0.6f, 0.45f, 0.26f, 60f);
            Coverts(L, cv, bx, 0.1f, -0.2f, len + 0.2f, 13, 1.45f, 0.5f, 0.3f, 0.42f, 80f);
            Ridge(L, p, bx, -0.5f, 0.78f, len + 0.05f, 0.66f, 0.5f, 3f);
            return L;
        }

        static Layer PaintFore(Pal p)
        {
            float bx = RocArt.ForeBone, len = RocArt.ForeLen;
            var L = new Layer(P(RocArt.ForeHalf * 2f), P(RocArt.ForeSpan), RocArt.ForeS0, RocArt.ForeSpan, delegate(float s) { return RocArt.ForeHalf; });
            Plume fl = Flight(p), cv = Covert(p);
            for (int k = 13; k >= 0; k--)
            {
                float u = k / 13f, s = Lerp(0f, len + 0.1f, u);
                Feather(L, bx + 0.3f, s, bx + Lerp(5.1f, 5.4f, u), s - 0.38f, 0.64f, fl, 0.02f * (14 - k), 10f + k * 1.7f);
            }
            Coverts(L, cv, bx, 0.25f, -0.1f, len + 0.2f, 14, 2.6f, 0.56f, 0.3f, 0.34f, 20f);
            Coverts(L, cv, bx, 0.1f, -0.2f, len + 0.2f, 16, 1.4f, 0.46f, 0.2f, 0.5f, 30f);
            Ridge(L, p, bx, -0.05f, 0.66f, len + 0.05f, 0.56f, 0.58f, 7f);
            return L;
        }

        static Layer PaintHand(Pal p)
        {
            float bx = RocArt.HandBone, len = RocArt.HandLen;
            var L = new Layer(P(RocArt.HandHalf * 2f), P(RocArt.HandSpan), RocArt.HandS0, RocArt.HandSpan, delegate(float s) { return RocArt.HandHalf; });
            // the ten primaries: the outermost first (each lies over the next one out), turning from straight back at
            // the wrist to nearly along the wing at its tip; the outer ones black-ended, the last two with mirrors
            for (int k = 9; k >= 0; k--)
            {
                float u = k / 9f;
                double a = (8f + 76f * Math.Pow(u, 0.85)) * Math.PI / 180.0;
                float flen = Lerp(5.0f, 7.9f, (float)Math.Pow(u, 0.8)) - (k == 9 ? 0.5f : 0f);
                float rs = Lerp(0.2f, len - 0.1f, u);
                var pl = new Plume { col = p.slate, dark = p.black, tip = p.edge, fringe = p.slateLight, fringeK = 0.3f, tipFrom = k >= 8 ? 0.955f : 0.925f };
                if (k >= 4) pl.darkFrom = Lerp(0.74f, 0.36f, (k - 4) / 5f);
                if (k >= 8) pl.mirror = 0.84f;
                if (p.storm) { pl.glowFrom = k >= 3 ? 0.8f : 2f; pl.tipFrom = 2f; pl.mirror = -1f; }
                Feather(L, bx + 0.25f, rs, bx + 0.25f + (float)Math.Cos(a) * flen, rs + (float)Math.Sin(a) * flen, Lerp(0.92f, 0.72f, u), pl, 0.02f * (10 - k), 100f + k * 2.3f);
            }
            // their coverts, fanned the same way, and the little thumb-wing on the leading edge
            Plume cv = Covert(p);
            for (int k = 8; k >= 0; k--)
            {
                float u = k / 8f;
                double a = (6f + 70f * u) * Math.PI / 180.0;
                float rs = Lerp(0f, len - 0.3f, u);
                Feather(L, bx + 0.15f, rs, bx + 0.15f + (float)Math.Cos(a) * 2.5f, rs + (float)Math.Sin(a) * 2.5f, 0.56f, cv, 0.3f + 0.012f * (9 - k), 130f + k * 1.3f);
            }
            for (int k = 0; k < 3; k++) Feather(L, bx - 0.3f, 0.2f + 0.25f * k, bx - 0.42f + 0.1f * k, 2.0f + 0.5f * k, 0.36f, Flight(p), 0.5f + 0.02f * k, 150f + k);
            Ridge(L, p, bx, -0.05f, 0.56f, len, 0.3f, 0.6f, 11f);
            return L;
        }

        // ------------------------------------------------------------------ the wing, folded (her right; the body is toward -x)
        static Layer PaintFolded(Pal p)
        {
            var L = new Layer(P(RocArt.FoldHalf * 2f), P(RocArt.FoldSpan), 0f, RocArt.FoldSpan, delegate(float s) { return RocArt.FoldHalf; });
            float top = RocArt.FoldShoulder;
            // the primaries: black blades out past the tail, crossing in toward the other wing
            for (int k = 0; k < 5; k++)
            {
                var pl = new Plume { col = p.black, dark = p.black, tip = p.edge, fringe = p.slate, fringeK = 0.2f, tipFrom = 0.93f };
                if (p.storm) { pl.tipFrom = 2f; pl.glowFrom = 0.8f; }
                Feather(L, 0.35f, 5.4f, -0.75f + 0.24f * k, 0.35f + 0.62f * k, 0.6f, pl, 0.03f * k, 200f + k);
            }
            // the tertials: broad, white-ended, lying over them
            Plume fl = Flight(p); fl.tipFrom = 0.84f;
            for (int k = 0; k < 4; k++) Feather(L, 0.3f - 0.05f * k, 7.4f, -0.35f - 0.12f * k, 3.5f + 0.6f * k, 1.15f, fl, 0.2f + 0.03f * k, 210f + k);
            // the shoulder, under rows of small feathers (the back rows first)
            L.Seg(0f, top - 0.2f, 1.35f, 0.05f, 5.2f, 1.2f, 0f, 1f);
            L.End(delegate(int i, float dn, float t) { Over(L, i, p.slate, 0.3f + 0.5f * Sqrt(1f - dn * dn), S(1f, 0.8f, dn), 0.18f); });
            Plume cv = Covert(p);
            for (int row = 5; row >= 0; row--)
            {
                float s = top - 0.3f - 0.72f * row;
                int n = row < 2 ? 3 : 4;
                for (int q = 0; q < n; q++)
                {
                    float x = Lerp(-0.85f, 0.95f, n == 1 ? 0.5f : q / (n - 1f)) * (row == 0 ? 0.7f : 1f) + ((row & 1) == 0 ? 0f : 0.12f);
                    Feather(L, x * 0.8f, s + 0.2f, x, s - 1.5f, 0.82f, cv, 0.7f + 0.03f * (6 - row), 230f + row * 7f + q);
                }
            }
            return L;
        }

        // ------------------------------------------------------------------ the body
        static Layer PaintBody(Pal p)
        {
            var L = new Layer(P(RocArt.BodyHalf * 2f), P(RocArt.BodySpan), RocArt.BodyS0, RocArt.BodySpan, delegate(float s) { return RocArt.BodyHalf; });
            L.Seg(0f, -4.4f, 1.0f, 0f, -2.0f, 1.9f, 0f, 0.35f);
            L.Seg(0f, -2.0f, 1.9f, 0f, 0.5f, 2.3f, 0.35f, 0.7f);
            L.Seg(0f, 0.5f, 2.3f, 0f, 2.9f, 1.5f, 0.7f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float x = L.X(i % L.W, i / L.W), s = L.rowS[i / L.W];
                float rim, id, tt = Scallop(x, s, 0.52f, out rim, out id);
                float fringe = S(0.7f, 1f, rim) * S(0.4f, 0.9f, tt);
                // the slate mantle between the wings; white before it and behind
                float saddle = S(2.25f, 1.7f, Math.Abs(x) + 0.2f * Fbm(x * 3f, s * 3f)) * S(-3.2f, -2.3f, s) * S(2.6f, 1.7f, s);
                V3 c = V3.Mix(p.white, p.slate, saddle);
                if (p.mottle > 0f) c = V3.Mix(c, p.slate, p.mottle * S(0.42f, 0.6f, id) * (1f - saddle));              // a young bird is mottled, feather by feather
                c = c * Lerp(0.9f + 0.1f * tt, 0.76f + 0.26f * tt, saddle) * (0.95f + 0.1f * id);
                c = V3.Mix(c, p.storm ? p.edge : new V3(0.62f, 0.66f, 0.72f), fringe * saddle * (p.storm ? 0.22f : 0.5f));
                if (p.storm) c = V3.Mix(c, new V3(0.95f, 0.95f, 0.93f) * (0.88f + 0.12f * tt), S(-2.9f, -3.3f, s) * S(-4.6f, -4.1f, s));       // the petrel's white rump
                c = c * (0.93f + 0.14f * Fbm(x * 1.2f + 9f, s * 1.2f));
                L.Set(i, c);
                L.Hh[i] = 1.3f * Sqrt(1f - dn * dn) + 0.05f * tt;
                L.Sp[i] = 0.12f;
                L.A[i] = S(1f, 0.86f, dn);
            });
            // the scapulars: long feathers from each shoulder, back over the roots of the wings, white-ended (the rear
            // ones first; the forward ones lie on them)
            Plume sc = Flight(p); sc.tipFrom = 2f; sc.fringeK = 0.5f;
            for (int k = 5; k >= 0; k--)
                for (int side = -1; side <= 1; side += 2)
                    Feather(L, side * (1.0f + 0.1f * k), 1.5f - 0.62f * k, side * (2.05f + 0.07f * k), -0.9f - 0.62f * k, 0.86f, sc, 0.95f - 0.03f * k, 500f + k * 2f + side);
            return L;
        }

        // ------------------------------------------------------------------ the head on its neck (the skull's middle is s = 0, the bill forward)
        static Layer PaintHead(Pal p)
        {
            var L = new Layer(P(RocArt.HeadHalf * 2f), P(RocArt.HeadSpan), RocArt.HeadS0, RocArt.HeadSpan, delegate(float s) { return RocArt.HeadHalf; });
            L.Seg(0f, -2.0f, 1.3f, 0f, -0.7f, 1.16f, 0f, 0.5f);
            L.Seg(0f, -0.7f, 1.16f, 0f, 0.1f, 1.36f, 0.5f, 0.8f);
            L.Seg(0f, 0.1f, 1.36f, 0f, 1.05f, 0.66f, 0.8f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float x = L.X(i % L.W, i / L.W), s = L.rowS[i / L.W];
                float rim, id, tt = Scallop(x, s, 0.3f, out rim, out id);
                V3 c = p.white * (0.9f + 0.09f * tt) * (0.96f + 0.08f * id) * (0.95f + 0.08f * Fbm(x * 2f, s * 2f));
                if (p.mottle > 0f) c = V3.Mix(c, p.slate, p.mottle * 0.7f * S(0.45f, 0.62f, id));
                L.Set(i, c);
                L.Hh[i] = Lerp(1.15f, 1.0f, t) * Sqrt(1f - dn * dn) * (0.8f + 0.2f * S(-2f, -0.5f, s)) + 0.025f * tt;
                L.Sp[i] = 0.08f;
                L.A[i] = S(1f, 0.86f, dn) * S(-2.2f, -1.2f, s);                                 // the neck goes into her shoulders
            });
            // the bill: a gull's, heavy, swelling at the gonys and hooked over at the end
            L.Seg(0f, 0.9f, 0.52f, 0f, 2.3f, 0.4f, 0f, 0.56f);
            L.Seg(0f, 2.3f, 0.4f, 0f, 2.72f, 0.45f, 0.56f, 0.74f);
            L.Seg(0f, 2.72f, 0.45f, 0f, 3.4f, 0.13f, 0.74f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float x = L.X(i % L.W, i / L.W), s = L.rowS[i / L.W];
                V3 c = V3.Mix(p.bill, p.billTip, S(0.78f, 1f, t)) * (0.92f + 0.12f * Fbm(x * 9f, s * 4f));
                float spot = Bell(s - 2.68f, 0.24f) * S(0.4f, 0.78f, dn);                     // the red spot, either side, where the bill swells
                c = V3.Mix(c, p.spot, spot);
                c = V3.Mix(c, c * 0.5f, Bell(Math.Abs(x) - 0.17f, 0.05f) * Bell(s - 1.6f, 0.24f));       // nostrils
                c = V3.Mix(c, c * 1.25f, Bell(x, 0.07f) * 0.5f);                                           // the ridge of the culmen
                Over(L, i, c, 0.62f * Sqrt(1f - dn * dn) * Lerp(1f, 0.55f, t) + 0.25f, S(1f, 0.8f, dn), 0.85f);
                if (p.storm) L.Em[i] = Math.Max(L.Em[i], spot * 0.9f + S(0.9f, 1f, t) * 0.6f);
            });
            // the eyes, out on the sides of the skull, under a brow that makes every gull look furious
            for (int side = -1; side <= 1; side += 2)
            {
                float ex = 0.98f * side, es = 0.34f;
                L.Seg(0.5f * side, 1.02f, 0.14f, 1.2f * side, 0.68f, 0.11f, 0f, 1f);
                L.End(delegate(int i, float dn, float t) { float k = S(1f, 0.2f, dn); L.Mul(i, 1f - 0.3f * k); L.Hh[i] -= 0.1f * k; });
                L.Disk(ex, es, 0.33f, delegate(int i, float dn, float t)
                {
                    float k = S(1f, 0.85f, dn);
                    V3 c = dn > 0.74f ? p.ring : dn > 0.36f ? p.iris : new V3(0.02f, 0.02f, 0.02f);
                    L.Mix(i, c, k);
                    L.Hh[i] += 0.12f * (1f - dn * dn) * k;
                    L.Sp[i] = 1f;
                    if (p.storm && dn <= 0.74f && dn > 0.3f) L.Em[i] = 1f;
                });
                L.Disk(ex - 0.07f, es + 0.09f, 0.07f, delegate(int i, float dn, float t) { L.Mix(i, new V3(1f, 1f, 1f), 0.9f * (1f - dn)); });
            }
            return L;
        }

        // ------------------------------------------------------------------ the tail: twelve feathers on one pivot (s = TailRoot), tips at row 0
        static Layer PaintTail(Pal p)
        {
            var L = new Layer(P(RocArt.TailHalf * 2f), P(RocArt.TailSpan), 0f, RocArt.TailSpan, delegate(float s) { return RocArt.TailHalf; });
            var pl = new Plume { col = p.storm ? p.black : p.white, dark = p.black, tip = p.edge, fringe = p.storm ? p.slateLight : new V3(0.8f, 0.82f, 0.84f), fringeK = 0.5f };
            if (p.mottle > 0f) { pl.darkFrom = 0.62f; pl.tipFrom = 0.95f; }                    // a young bird's dark tail band
            // outermost first: the middle pair lies on top
            for (int q = 5; q >= 0; q--)
                for (int side = -1; side <= 1; side += 2)
                {
                    double a = (3.2f + 6.2f * q) * side * Math.PI / 180.0;
                    float len = 4.6f - 0.06f * q;
                    Feather(L, 0.12f * side * q, RocArt.TailRoot, (float)Math.Sin(a) * len + 0.12f * side * q, RocArt.TailRoot - (float)Math.Cos(a) * len, 0.86f, pl, 0.03f * (6 - q), 300f + q * 2f + side);
                }
            // the coverts over their roots
            L.Seg(0f, RocArt.TailRoot + 0.2f, 0.75f, 0f, RocArt.TailRoot - 1.2f, 0.95f, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float x = L.X(i % L.W, i / L.W), s = L.rowS[i / L.W];
                float rim, id, tt = Scallop(x, s, 0.42f, out rim, out id);
                V3 c = (p.storm ? new V3(0.95f, 0.95f, 0.93f) : p.white) * (0.86f + 0.14f * tt) * (0.96f + 0.08f * id);
                Over(L, i, c, 0.3f + 0.3f * Sqrt(1f - dn * dn), S(1f, 0.7f, dn), 0.12f);
            });
            return L;
        }

        // ------------------------------------------------------------------ a foot: the ankle at row 0, three webbed toes forward, and the talons
        static Layer PaintFoot(Pal p, bool band)
        {
            var L = new Layer(P(RocArt.FootHalf * 2f), P(RocArt.FootSpan), 0f, RocArt.FootSpan, delegate(float s) { return RocArt.FootHalf; });
            float[][] toe = { new[] { -0.92f, 2.5f }, new[] { 0f, 2.8f }, new[] { 0.92f, 2.5f } };
            // the web
            L.Seg(0f, 1.25f, 0.22f, -0.46f, 2.3f, 0.44f, 0f, 1f);
            L.Seg(0f, 1.25f, 0.22f, 0.46f, 2.3f, 0.44f, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float x = L.X(i % L.W, i / L.W), s = L.rowS[i / L.W];
                L.Set(i, p.web * (0.9f + 0.2f * Fbm(x * 8f, s * 8f))); L.Hh[i] = 0.05f; L.Sp[i] = 0.5f; L.A[i] = S(1f, 0.82f, dn);
            });
            // the shank and the toes
            L.Seg(0f, 0.1f, 0.26f, 0f, 1.15f, 0.3f, 0f, 0.3f);
            for (int q = 0; q < 3; q++) L.Seg(0f, 1.15f, 0.27f, toe[q][0], toe[q][1], 0.17f, 0.3f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                V3 c = p.foot * (0.9f + 0.16f * Sin(t * 60f));                // the scutes
                Over(L, i, c, 0.12f + 0.2f * Sqrt(1f - dn * dn), S(1f, 0.8f, dn), 0.6f);
            });
            // talons: a gull has nails; she has these
            for (int q = 0; q < 3; q++)
            {
                float tx = toe[q][0], ts = toe[q][1], ox = tx * 0.32f, hook = -0.16f * (q - 1);
                L.Curve(new[] { tx, ts - 0.05f, tx + ox * 0.6f, ts + 0.36f, tx + ox + hook, ts + 0.66f }, delegate(float t) { return Lerp(0.15f, 0.03f, t); }, 6);
            }
            L.End(delegate(int i, float dn, float t) { Over(L, i, V3.Mix(p.talon * 2.4f, p.talon, t), 0.22f + 0.14f * (1f - dn * dn), S(1f, 0.7f, dn), 1f); });
            if (band)
            {
                // a survey band, stamped; whoever put it on her is not around to read it
                L.Seg(-0.36f, 0.6f, 0.17f, 0.36f, 0.6f, 0.17f, 0f, 1f);
                L.End(delegate(int i, float dn, float t)
                {
                    V3 c = new V3(0.72f, 0.74f, 0.78f) * (0.85f + 0.3f * Bell(dn - 0.35f, 0.3f));
                    c = V3.Mix(c, new V3(0.2f, 0.2f, 0.22f), S(0.5f, 0.8f, Sin(t * 34f)) * S(0.6f, 0.3f, dn) * 0.8f);
                    Over(L, i, c, 0.36f + 0.1f * (1f - dn * dn), S(1f, 0.85f, dn), 1f);
                });
            }
            return L;
        }

        // ------------------------------------------------------------------ the whole kit
        // Where a piece burns (mourning): white, as strong as the glow is.
        static FeederTex GlowOf(Layer L)
        {
            int W = L.W, H = L.H; const int R = 6;
            var o = new FeederTex { W = W, H = H, Px = new byte[W * H * 4] };
            float[] tmp = new float[W * H];
            for (int j = 0; j < H; j++)
                for (int x = 0; x < W; x++)
                {
                    float sum = 0f; int c = 0;
                    for (int d = -R; d <= R; d++) { int xx = x + d; if (xx < 0 || xx >= W) continue; sum += L.Em[j * W + xx]; c++; }
                    tmp[j * W + x] = sum / c;
                }
            for (int j = 0; j < H; j++)
                for (int x = 0; x < W; x++)
                {
                    float sum = 0f; int c = 0;
                    for (int d = -R; d <= R; d++) { int jj = j + d; if (jj < 0 || jj >= H) continue; sum += tmp[jj * W + x]; c++; }
                    int q = (j * W + x) * 4;
                    float e = Math.Min(1f, Math.Max(L.Em[j * W + x], sum / c * 1.6f));
                    o.Px[q] = 255; o.Px[q + 1] = 255; o.Px[q + 2] = 255; o.Px[q + 3] = (byte)(e * 255f);
                }
            return o;
        }

        static readonly RocSkin[] cache = new RocSkin[3];

        public static RocSkin Skin(int skin)
        {
            if (cache[skin] != null) return cache[skin];
            Pal p = Colours(skin);
            var k = new RocSkin();
            Layer arm = PaintArm(p), fore = PaintFore(p), hand = PaintHand(p), folded = PaintFolded(p), head = PaintHead(p);
            k.arm = arm.Done(false, 0, -1, null); k.fore = fore.Done(false, 0, -1, null); k.hand = hand.Done(false, 0, -1, null); k.folded = folded.Done(false, 0, -1, null);
            k.armL = LeviathanArt.Mirror(k.arm); k.foreL = LeviathanArt.Mirror(k.fore); k.handL = LeviathanArt.Mirror(k.hand); k.foldedL = LeviathanArt.Mirror(k.folded);
            k.body = PaintBody(p).Done(false, 0, -1, null);
            k.head = head.Done(false, 0, -1, null);
            k.tail = PaintTail(p).Done(false, 0, -1, null);
            k.foot = PaintFoot(p, false).Done(false, 0, -1, null);
            k.footBand = PaintFoot(p, true).Done(false, 0, -1, null);
            if (p.storm) { k.handGlow = GlowOf(hand); k.handGlowL = LeviathanArt.Mirror(k.handGlow); k.headGlow = GlowOf(head); }
            cache[skin] = k;
            return k;
        }

        // ------------------------------------------------------------------ what goes with her
        // Her egg: as long as a person, buff and olive, blotched like any gull's.
        public static FeederTex Egg()
        {
            var L = new Layer(P(3.2f), P(3.8f), -1.9f, 3.8f, delegate(float s) { return 1.6f; });
            L.Seg(0f, -0.55f, 1.2f, 0f, 0.62f, 0.86f, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float x = L.X(i % L.W, i / L.W), s = L.rowS[i / L.W];
                V3 c = new V3(0.74f, 0.70f, 0.52f) * (0.92f + 0.12f * Fbm(x * 3f, s * 3f));
                c = V3.Mix(c, new V3(0.27f, 0.19f, 0.12f), S(0.6f, 0.68f, Fbm(x * 2.6f + 31f, s * 2.6f)) * 0.9f);
                c = V3.Mix(c, new V3(0.45f, 0.40f, 0.36f), S(0.63f, 0.7f, Fbm(x * 5f + 7f, s * 5f + 3f)) * 0.6f);
                L.Set(i, c); L.Hh[i] = 1.1f * Sqrt(1f - dn * dn); L.Sp[i] = 0.55f; L.A[i] = S(1f, 0.9f, dn);
            });
            return L.Done(false, 0, -1, null);
        }

        // Her nest: a ring of driftwood, spars and whatever she carried off, lined with her own down. Eleven tiles across.
        public static FeederTex Nest()
        {
            var L = new Layer(P(11f), P(11f), -5.5f, 11f, delegate(float s) { return 5.5f; });
            var rnd = new Random(77);
            // the lining
            L.Disk(0f, 0f, 3.5f, delegate(int i, float dn, float t)
            {
                float x = L.X(i % L.W, i / L.W), s = L.rowS[i / L.W];
                float fl = Fbm(x * 4f, s * 4f);
                L.Set(i, V3.Mix(new V3(0.80f, 0.80f, 0.78f), new V3(0.55f, 0.56f, 0.58f), S(0.35f, 0.7f, fl)));
                L.Hh[i] = 0.1f + 0.25f * dn * dn + 0.06f * fl; L.Sp[i] = 0.05f; L.A[i] = S(1f, 0.8f, dn);
            });
            // the wall: sticks laid round and round, the later ones on top
            for (int q = 0; q < 190; q++)
            {
                double a = rnd.NextDouble() * Math.PI * 2.0;
                float r = 2.9f + 2.0f * (float)Math.Pow(rnd.NextDouble(), 0.8), len = 1.2f + 2.6f * (float)rnd.NextDouble();
                double ta = a + Math.PI / 2 + (rnd.NextDouble() - 0.5) * 0.9;
                float cx = (float)Math.Cos(a) * r, cs = (float)Math.Sin(a) * r, dx = (float)Math.Cos(ta) * len * 0.5f, ds = (float)Math.Sin(ta) * len * 0.5f;
                float w = 0.07f + 0.13f * (float)rnd.NextDouble(), lift = 0.2f + 0.004f * q, tone = 0.6f + 0.5f * (float)rnd.NextDouble();
                int kind = rnd.Next(12);
                V3 col = kind == 0 ? new V3(0.36f, 0.42f, 0.2f) : kind == 1 ? new V3(0.78f, 0.7f, 0.5f) : new V3(0.52f, 0.47f, 0.40f);       // kelp, rope, wood
                L.Seg(cx - dx, cs - ds, w, cx + dx, cs + ds, w * 0.8f, 0f, 1f);
                L.End(delegate(int i, float dn, float t)
                {
                    V3 c = col * tone * (0.85f + 0.3f * Fbm(t * 14f + lift * 50f, dn * 2f));
                    Over(L, i, c, lift + w * 1.2f * Sqrt(1f - dn * dn), S(1f, 0.6f, dn), 0.15f);
                });
            }
            // things she liked: a net float, a painted plank, a brass bell
            LeviathanArt.Bump(L, 3.2f, 2.3f, 0.42f, 0.5f, new V3(0.2f, 0.5f, 0.75f), 1f);
            LeviathanArt.Bump(L, -3.6f, -1.6f, 0.34f, 0.45f, new V3(0.9f, 0.45f, 0.1f), 1f);
            LeviathanArt.Bump(L, -1.2f, 3.9f, 0.3f, 0.4f, new V3(0.85f, 0.68f, 0.25f), 1f);
            L.Seg(1.6f, -4.2f, 0.22f, 3.6f, -3.0f, 0.22f, 0f, 1f);
            L.End(delegate(int i, float dn, float t) { Over(L, i, new V3(0.72f, 0.2f, 0.16f) * (0.8f + 0.3f * Fbm(t * 9f, dn * 3f)), 1.05f + 0.1f * (1f - dn), S(1f, 0.8f, dn), 0.2f); });
            return L.Done(false, 0, -1, null);
        }

        // Her chick: three tiles of grey down with spots, a dark bill and no neck. It begs.
        public static FeederTex Chick()
        {
            var L = new Layer(P(4.4f), P(5f), -2.5f, 5f, delegate(float s) { return 2.2f; });
            L.Seg(-1.1f, -0.2f, 0.5f, -1.65f, -1.0f, 0.3f, 0f, 1f);
            L.Seg(1.1f, -0.2f, 0.5f, 1.65f, -1.0f, 0.3f, 0f, 1f);
            L.Seg(0f, -0.8f, 1.4f, 0f, -0.3f, 1.3f, 0f, 1f);
            L.Seg(0f, 0.9f, 0.9f, 0f, 1.1f, 0.85f, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float x = L.X(i % L.W, i / L.W), s = L.rowS[i / L.W];
                float fluff = Fbm(x * 7f, s * 7f);
                V3 c = new V3(0.76f, 0.73f, 0.66f) * (0.84f + 0.3f * fluff);
                float f1, f2; LeviathanArt.Cell(x * 2.4f + 3f, s * 2.4f, out f1, out f2);
                c = V3.Mix(c, new V3(0.28f, 0.24f, 0.2f), S(0.24f, 0.14f, f1) * 0.85f);
                L.Set(i, c); L.Hh[i] = 0.9f * Sqrt(1f - dn * dn) + 0.08f * fluff; L.Sp[i] = 0f;
                L.A[i] = S(1f, 0.62f + 0.3f * Fbm(x * 11f + 5f, s * 11f), dn);
            });
            L.Seg(0f, 1.6f, 0.26f, 0f, 2.3f, 0.09f, 0f, 1f);
            L.End(delegate(int i, float dn, float t) { Over(L, i, V3.Mix(new V3(0.16f, 0.14f, 0.13f), new V3(0.75f, 0.6f, 0.5f), S(0.75f, 1f, t)), 0.5f + 0.2f * (1f - dn * dn), S(1f, 0.75f, dn), 0.8f); });
            for (int side = -1; side <= 1; side += 2)
                L.Disk(0.55f * side, 1.25f, 0.13f, delegate(int i, float dn, float t) { L.Mix(i, new V3(0.02f, 0.02f, 0.02f), S(1f, 0.6f, dn)); L.Sp[i] = 1f; L.Hh[i] += 0.05f * (1f - dn); });
            return L.Done(false, 0, -1, null);
        }

        // The deck a grown gull carries when she is yours: two cells by four of planking in a frame, girthed on with
        // two straps, a post and a lantern at each forward corner. The canvas is DeckAcross by DeckAlong cells and the
        // planking is its middle; row 0 is the after end.
        public const float DeckAcross = 4.4f, DeckAlong = 5.2f;

        public static FeederTex Howdah()
        {
            var L = new Layer(P(DeckAcross), P(DeckAlong), -DeckAlong * 0.5f, DeckAlong, delegate(float s) { return DeckAcross * 0.5f; });
            // the girths, going down round her either side
            for (int q = -1; q <= 1; q += 2)
            {
                L.Seg(-2.1f, 1.45f * q, 0.17f, 2.1f, 1.45f * q, 0.17f, 0f, 1f);
                L.End(delegate(int i, float dn, float t)
                {
                    float down = S(0.26f, 0f, Math.Min(t, 1f - t));                                   // it drops away toward each end
                    V3 c = new V3(0.36f, 0.22f, 0.13f) * (0.8f + 0.3f * Fbm(t * 30f, dn * 3f)) * (1f - 0.45f * down);
                    c = V3.Mix(c, new V3(0.75f, 0.62f, 0.3f), Bell(dn - 0.75f, 0.1f) * 0.6f);           // stitching
                    L.Set(i, c); L.Hh[i] = 0.3f * (1f - down) + 0.05f * (1f - dn * dn); L.Sp[i] = 0.3f; L.A[i] = S(1f, 0.8f, dn) * (1f - 0.75f * down);
                });
            }
            // the planking and its frame
            for (int j = 0; j < L.H; j++)
                for (int px = 0; px < L.W; px++)
                {
                    float x = L.X(px, j), s = L.rowS[j];
                    float ax = Math.Abs(x), asn = Math.Abs(s);
                    if (ax > 1.1f || asn > 2.1f) continue;
                    int i = j * L.W + px;
                    bool frame = ax > 0.96f || asn > 1.96f;
                    float plank = (x + 1f) / 0.4f, pf = plank - (float)Math.Floor(plank), pid = (float)Math.Floor(plank);
                    float grain = Fbm(x * 16f + pid * 7f, s * 1.3f + pid * 3f);
                    V3 c = new V3(0.60f, 0.45f, 0.28f) * (0.78f + 0.34f * grain) * (0.93f + 0.14f * Fbm(pid * 5f, 2f));
                    float gap = Math.Min(pf, 1f - pf) * 0.4f;                                           // cells from the plank's edge
                    c = c * (0.55f + 0.45f * S(0f, 0.035f, gap));
                    float butt = Bell(s - (((int)pid & 1) == 0 ? 0.7f : -0.9f), 0.02f);                  // where two planks meet end to end
                    c = c * (1f - 0.4f * butt);
                    float hh = 0.5f + 0.02f * S(0f, 0.035f, gap);
                    if (frame)
                    {
                        c = new V3(0.38f, 0.27f, 0.17f) * (0.8f + 0.3f * Fbm(x * 3f + 9f, s * 14f));
                        hh = 0.62f;
                    }
                    float edge = S(1.1f, 1.06f, ax) * S(2.1f, 2.06f, asn);
                    L.Set(i, c); L.Hh[i] = hh; L.Sp[i] = 0.18f; L.A[i] = edge;
                }
            // nails along the frame, a post at each corner, a lantern on the forward two
            for (int q = 0; q < 9; q++)
                for (int side = -1; side <= 1; side += 2)
                    LeviathanArt.Bump(L, 1.03f * side, -1.8f + 0.45f * q, 0.035f, 0.05f, new V3(0.2f, 0.2f, 0.22f), 1f);
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                {
                    LeviathanArt.Bump(L, 1.03f * a, 2.03f * b, 0.12f, 0.3f, new V3(0.33f, 0.23f, 0.14f), 0.3f);
                    if (b > 0) LeviathanArt.Bump(L, 1.03f * a, 2.03f * b, 0.07f, 0.2f, new V3(0.95f, 0.75f, 0.3f), 1f);
                }
            return L.Done(false, 0, -1, null);
        }

        // One of Mother Carey's chickens: a storm petrel, black with a white rump, no bigger than a hand (drawn larger).
        public static FeederTex Petrel()
        {
            var L = new Layer(P(2.6f) * 2, P(2f) * 2, -1f, 2f, delegate(float s) { return 1.3f; });
            L.Curve(new[] { -1.2f, -0.34f, -0.82f, 0.14f, -0.42f, 0.3f, 0f, 0.12f, 0.42f, 0.3f, 0.82f, 0.14f, 1.2f, -0.34f }, delegate(float t) { return 0.02f + 0.16f * (float)Math.Pow(Sin((float)Math.PI * t), 0.7); }, 8);
            L.Seg(0f, -0.4f, 0.1f, 0f, 0.36f, 0.15f, 0f, 1f);
            L.Seg(0f, 0.36f, 0.15f, 0f, 0.6f, 0.1f, 0f, 1f);
            L.Seg(0f, -0.4f, 0.11f, 0f, -0.78f, 0.15f, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float x = L.X(i % L.W, i / L.W), s = L.rowS[i / L.W];
                V3 c = new V3(0.11f, 0.10f, 0.10f) * (0.9f + 0.3f * Fbm(x * 9f, s * 9f));
                c = V3.Mix(c, new V3(0.96f, 0.96f, 0.94f), Bell(s + 0.36f, 0.1f) * S(0.3f, 0.18f, Math.Abs(x)));
                c = V3.Mix(c, new V3(0.3f, 0.27f, 0.25f), Bell(Math.Abs(x) - 0.55f, 0.2f) * 0.5f);           // the pale bar across each wing
                L.Set(i, c); L.Hh[i] = 0.12f * Sqrt(1f - dn * dn); L.Sp[i] = 0.2f; L.A[i] = S(1f, 0.75f, dn);
            });
            return L.Done(false, 0, -1, null);
        }
    }
}
