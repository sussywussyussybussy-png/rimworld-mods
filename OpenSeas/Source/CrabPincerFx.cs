// How the Beachcomber's pincer looks when it is used (the attacks themselves are in CrabPincer.cs).
//
// While one of its attacks plays, the game's own picture of the weapon is put away and the claw is drawn here instead,
// in two parts - the claw on its haft, and the finger on its hinge - so that it really opens, cocks and snaps shut:
//   clamp and hurl   - reared back over the shoulder and opened wide, trembling; a lunge, the jaws shut on the victim,
//                      a haul back, then the whip forward and up that lets them go, and the follow-through;
//   cavitation snap  - levelled and cocked open while the water is drawn in to a growing light between the jaws; then
//                      the snap, the recoil, a flash and a shock ring at the muzzle, and the jet itself: a lance that
//                      runs out along the line, pressure rings opening behind its head, and a wake of bubbles that
//                      swell and burst one after another as it collapses;
//   scissor sweep    - swung back, then right round once, with a bright crescent trailing behind the claw's edge and a
//                      ring thrown out as the jaws shut at the end.
// Fast movement leaves ghosts of the claw behind it, as Hammerfall's swings do. Everything drawn here is made in code
// (soft discs, rings, streaks); only the two claw pictures are files (Textures\OpenSeas\Crab\PincerBody, PincerFinger,
// painted by Design\crab-preview\tool\CrabIcons.cs, which also gives the hinge's place in the picture).
//
// The jet and the sweep also do their hitting from here, as they pass (Tick): the pictures and the blows stay together.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    // The jet and the rings are drawn on the map, not on a pawn.
    public class PincerFxMap : MapComponent
    {
        public PincerFxMap(Map map) : base(map) { }
        public override void MapComponentUpdate()
        {
            if (Find.CurrentMap != map) return;
            try { PincerFx.DrawWorld(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the pincer's jet: " + e, 81223217); }
        }
    }

    public static class PincerFx
    {
        public const int KHurlWind = 0, KHurlStrike = 1, KSnapWind = 2, KSnapFire = 3, KSweep = 4;

        const float DrawSize = PincerPose.DrawSize, HaftEnd = PincerPose.HaftEnd, HingeX = PincerPose.HingeX, HingeZ = PincerPose.HingeZ;
        const float FingerSize = PincerPose.FingerSize, MuzzleAlong = PincerPose.MuzzleAlong;
        const float JetSpeed = 1.7f, MuzzleDist = 0.95f;

        class Anim { public Pawn p; public int kind, start; public float aim, lastAng; public HashSet<int> hit; public bool done; }
        static readonly List<Anim> anims = new List<Anim>();

        static Anim AnimOf(Pawn p)
        {
            for (int i = 0; i < anims.Count; i++) if (anims[i].p == p) return anims[i];
            return null;
        }

        public static void Start(Pawn p, int kind, float aim)
        {
            if (p == null) return;
            anims.RemoveAll(x => x.p == p);
            var a = new Anim { p = p, kind = kind, start = Find.TickManager.TicksGame, aim = aim };
            if (kind == KSweep) { a.hit = new HashSet<int>(); a.lastAng = aim - 120f; }
            anims.Add(a);
        }

        // While winding up, the claw follows a target that moves.
        public static void Turn(Pawn p, float aim)
        {
            Anim a = AnimOf(p);
            if (a != null && (a.kind == KHurlWind || a.kind == KSnapWind)) a.aim = aim;
        }

        public static void Stop(Pawn p) { anims.RemoveAll(x => x.p == p); }

        public static bool Sweeping(Pawn p)
        {
            Anim a = AnimOf(p);
            return a != null && a.kind == KSweep;
        }

        // ------------------------------------------------------------------ small maths
        static Vector3 Dir(float deg) { float r = deg * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r)); }

        // Degrees clockwise from north.
        public static float AngleTo(Vector3 from, Vector3 to)
        {
            float dx = to.x - from.x, dz = to.z - from.z;
            if (dx * dx + dz * dz < 0.0001f) return 180f;
            return Mathf.Atan2(dx, dz) * Mathf.Rad2Deg;
        }

        static float Ease(float u) { u = Mathf.Clamp01(u); return u * u * (3f - 2f * u); }
        static float EaseOut(float u) { u = Mathf.Clamp01(u); return 1f - (1f - u) * (1f - u) * (1f - u); }
        static float Wrap(float deg) { deg %= 360f; return deg < 0f ? deg + 360f : deg; }

        // The same number every time for the same three: where each bubble of a jet is, how big, how late.
        static float H(int seed, int i, int k)
        {
            unchecked
            {
                uint x = (uint)seed * 374761393u + (uint)i * 668265263u + (uint)k * 2246822519u;
                x = (x ^ (x >> 13)) * 1274126177u;
                x ^= x >> 16;
                return (x & 0xFFFFFF) / 16777216f;
            }
        }

        static int drawTick = -1;
        static float drawTickReal;

        // Ticks since `start`, with the part of a tick that has gone by since the last one (smooth at any speed).
        static float FrameTicks(int start)
        {
            TickManager tm = Find.TickManager;
            if (tm.TicksGame != drawTick) { drawTick = tm.TicksGame; drawTickReal = Time.realtimeSinceStartup; }
            float frac = tm.Paused ? 0f : Mathf.Clamp01((Time.realtimeSinceStartup - drawTickReal) * 60f * tm.TickRateMultiplier);
            return tm.TicksGame - start + frac;
        }

        // ------------------------------------------------------------------ the poses (the arithmetic is in CrabPincerPose.cs)
        static bool PoseOf(Anim a, float t, out float ang, out float grip, out float lift, out float size, out float open)
        {
            return PincerPose.Of(a.kind, a.aim, t, out ang, out grip, out lift, out size, out open);
        }

        // ------------------------------------------------------------------ materials
        const int Levels = 10;
        static Material bodyMat, fingerMat;
        static readonly Material[] bodyGhost = new Material[3], fingerGhost = new Material[3];
        static readonly float[] ghostAlpha = { 0.42f, 0.24f, 0.11f };
        static Material[] glowMats, warmMats, ringMats, bubbleMats, streakMats, coreMats, crescentMats;
        static bool triedClaw;

        static void EnsureClaw()
        {
            if (triedClaw) return;
            triedClaw = true;
            Texture2D body = ContentFinder<Texture2D>.Get("OpenSeas/Crab/PincerBody", false);
            Texture2D finger = ContentFinder<Texture2D>.Get("OpenSeas/Crab/PincerFinger", false);
            if (body == null) { body = ContentFinder<Texture2D>.Get("OpenSeas/Crab/Pincer", false); finger = null; }      // the whole claw, unhinged
            if (body == null) return;
            bodyMat = new Material(ShaderDatabase.Transparent) { mainTexture = body, renderQueue = 3100 };
            if (finger != null) fingerMat = new Material(ShaderDatabase.Transparent) { mainTexture = finger, renderQueue = 3100 };
            for (int j = 0; j < 3; j++)
            {
                bodyGhost[j] = new Material(bodyMat) { color = new Color(1f, 1f, 1f, ghostAlpha[j]) };
                if (fingerMat != null) fingerGhost[j] = new Material(fingerMat) { color = new Color(1f, 1f, 1f, ghostAlpha[j]) };
            }
        }

        delegate float Shape(float x, float y, float r);      // x, y in -1..1 (y up), r from the middle; gives alpha

        static Texture2D Make(int size, Shape shape)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float fx = (x + 0.5f) / size * 2f - 1f, fy = (y + 0.5f) / size * 2f - 1f;
                    float a = shape(fx, fy, Mathf.Sqrt(fx * fx + fy * fy));
                    px[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(a) * 255f));
                }
            tex.SetPixels32(px);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply(false, true);
            return tex;
        }

        static Material[] Levelled(Texture2D tex, Shader shader, Color tint, int queue)
        {
            var m = new Material[Levels];
            for (int i = 0; i < Levels; i++) m[i] = new Material(shader) { mainTexture = tex, renderQueue = queue, color = new Color(tint.r, tint.g, tint.b, tint.a * (i + 1) / Levels) };
            return m;
        }

        static Material At(Material[] set, float alpha)
        {
            if (set == null || alpha <= 0.04f) return null;
            return set[Mathf.Clamp(Mathf.RoundToInt(alpha * Levels) - 1, 0, Levels - 1)];
        }

        static void EnsureFx()
        {
            if (glowMats != null) return;
            // a soft light
            Texture2D glow = Make(128, delegate(float x, float y, float r) { float k = Mathf.Clamp01(1f - r); return k * k * (0.6f + 0.4f * k); });
            // a thin ring, crisp outside, soft inside
            Texture2D ring = Make(256, delegate(float x, float y, float r)
            {
                float line = Mathf.Clamp01(1f - Mathf.Abs(r - 0.9f) / 0.055f);
                float inner = r < 0.9f ? 0.22f * Mathf.Clamp01((r - 0.55f) / 0.35f) : 0f;
                return Mathf.Max(line * line, inner) * Mathf.Clamp01((1f - r) * 64f);
            });
            // a bubble: a rim, a faint body, a highlight up and to the left, a smaller one opposite
            Texture2D bubble = Make(128, delegate(float x, float y, float r)
            {
                if (r > 1f) return 0f;
                float rim = Mathf.Clamp01(1f - Mathf.Abs(r - 0.86f) / 0.1f);
                float body = 0.1f + 0.12f * r * r;
                float hx = x + 0.36f, hy = y - 0.4f, h2x = x - 0.42f, h2y = y + 0.44f;
                float hi = Mathf.Clamp01(1f - Mathf.Sqrt(hx * hx + hy * hy) / 0.26f);
                float lo = Mathf.Clamp01(1f - Mathf.Sqrt(h2x * h2x + h2y * h2y) / 0.16f);
                return Mathf.Max(Mathf.Max(rim * 0.9f, body), Mathf.Max(hi * hi, lo * 0.5f)) * Mathf.Clamp01((1f - r) * 24f);
            });
            // the jet: thin behind, full and hard-edged at its head (the head is at x = 1)
            Texture2D streak = Make(256, delegate(float x, float y, float r)
            {
                float u = (x + 1f) * 0.5f;
                float half = 0.18f + 0.82f * u * u;                              // it widens toward the head
                float across = Mathf.Clamp01(1f - Mathf.Abs(y) / half);
                float along = (0.18f + 0.82f * u * u) * Mathf.Clamp01(u * 10f) * Mathf.Clamp01((1f - u) * 22f);
                return across * across * along;
            });
            // the sweep's trail: a band that brightens round to a hard leading edge at the top (north)
            Texture2D crescent = Make(256, delegate(float x, float y, float r)
            {
                if (r > 1f || r < 0.4f) return 0f;
                float phi = Mathf.Atan2(x, y) * Mathf.Rad2Deg;                   // 0 at the top, negative to the left
                if (phi > 0f || phi < -160f) return 0f;
                float along = Mathf.Pow((phi + 160f) / 160f, 1.7f);
                float edge = phi > -5f ? 1f : 0f;
                float band = 0.5f * Mathf.Clamp01((r - 0.4f) / 0.35f) + 0.6f * Mathf.Clamp01(1f - Mathf.Abs(r - 0.93f) / 0.06f);
                return Mathf.Max(along * band, edge * Mathf.Clamp01((r - 0.45f) / 0.2f) * 0.9f) * Mathf.Clamp01((1f - r) * 64f) * Mathf.Clamp01(-phi * 0.9f + 0.3f);
            });
            glowMats = Levelled(glow, ShaderDatabase.MoteGlow, new Color(0.72f, 0.92f, 1f, 1f), 3160);
            warmMats = Levelled(glow, ShaderDatabase.MoteGlow, new Color(1f, 0.8f, 0.55f, 1f), 3160);
            ringMats = Levelled(ring, ShaderDatabase.Transparent, new Color(0.88f, 0.97f, 1f, 1f), 3140);
            bubbleMats = Levelled(bubble, ShaderDatabase.Transparent, new Color(0.9f, 0.98f, 1f, 1f), 3150);
            streakMats = Levelled(streak, ShaderDatabase.Transparent, new Color(0.7f, 0.9f, 1f, 1f), 3130);
            coreMats = Levelled(streak, ShaderDatabase.MoteGlow, new Color(1f, 1f, 1f, 1f), 3135);
            crescentMats = Levelled(crescent, ShaderDatabase.Transparent, new Color(1f, 0.96f, 0.88f, 1f), 3120);
        }

        // A flat picture on the ground plane: its top turned to `deg` (clockwise from north), sx wide, sz tall.
        static void Quad(Vector3 pos, float deg, float sx, float sz, Material m)
        {
            if (m == null) return;
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos, Quaternion.AngleAxis(deg, Vector3.up), new Vector3(sx, 1f, sz)), m, 0);
        }

        // ------------------------------------------------------------------ the claw, drawn on its holder
        static FieldInfo rendererPawnF;

        public static void Patch(Harmony h)
        {
            rendererPawnF = AccessTools.Field(typeof(PawnRenderer), "pawn");
            MethodInfo phase = AccessTools.Method(typeof(PawnRenderer), "DynamicDrawPhaseAt");
            MethodInfo aim = AccessTools.Method(typeof(PawnRenderUtility), "DrawEquipmentAiming");
            if (phase != null && rendererPawnF != null) h.Patch(phase, null, new HarmonyMethod(typeof(PincerFx), "DrawPhase_Post"));
            if (aim != null) h.Patch(aim, new HarmonyMethod(typeof(PincerFx), "Aiming_Prefix"));
        }

        // While an attack animates the claw, the game does not also draw it in the hand.
        static bool Aiming_Prefix(Thing eq)
        {
            if (anims.Count == 0 || eq == null || eq.def.defName != "OS_CrabPincer") return true;
            Pawn_EquipmentTracker t = eq.ParentHolder as Pawn_EquipmentTracker;
            return t == null || AnimOf(t.pawn) == null;
        }

        static void DrawPhase_Post(PawnRenderer __instance, DrawPhase phase, Vector3 drawLoc)
        {
            if (anims.Count == 0 || phase != DrawPhase.Draw) return;
            try
            {
                Pawn p = rendererPawnF.GetValue(__instance) as Pawn;
                if (p == null) return;
                Anim a = AnimOf(p);
                if (a != null) Draw(a, drawLoc);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the pincer: " + e, 81223216); }
        }

        // Where the picture's middle is for a pose.
        static Vector3 Middle(Vector3 loc, float ang, float grip, float lift, float size)
        {
            Vector3 c = loc + Dir(ang) * (grip + HaftEnd * DrawSize * size);
            c.z += lift;
            return c;
        }

        static void ClawAt(Vector3 loc, float ang, float grip, float lift, float size, float open, Material body, Material finger, float yNudge)
        {
            Vector3 d = Dir(ang);
            float s = DrawSize * size;
            Vector3 c = Middle(loc, ang, grip, lift, size);
            c.y = loc.y + (d.z > 0.25f && lift < 0.25f ? -0.004f : 0.045f) - yNudge;
            float turn = ang - 45f;                                       // the picture's claw lies along its diagonal
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(c, Quaternion.AngleAxis(turn, Vector3.up), new Vector3(s, 1f, s)), body, 0);
            if (finger == null) return;
            float r = turn * Mathf.Deg2Rad, cs = Mathf.Cos(r), sn = Mathf.Sin(r);
            float hx = HingeX * s, hz = HingeZ * s;
            Vector3 hinge = new Vector3(c.x + hx * cs + hz * sn, c.y + 0.0006f, c.z - hx * sn + hz * cs);
            float fs = s * FingerSize;
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(hinge, Quaternion.AngleAxis(turn - open, Vector3.up), new Vector3(fs, 1f, fs)), finger, 0);
        }

        static Vector3 Muzzle(Vector3 loc, float ang, float grip, float lift, float size)
        {
            Vector3 m = Middle(loc, ang, grip, lift, size) + Dir(ang) * (MuzzleAlong * DrawSize * size);
            m.y = AltitudeLayer.MoteOverhead.AltitudeFor();
            return m;
        }

        static void Draw(Anim a, Vector3 loc)
        {
            EnsureClaw();
            if (bodyMat == null) return;
            EnsureFx();
            float t = FrameTicks(a.start);
            float ang, grip, lift, size, open;
            PoseOf(a, t, out ang, out grip, out lift, out size, out open);

            // Ghosts where it was a moment ago, as strong as it is fast.
            float pa, pg, pl, ps, po;
            PoseOf(a, t - 1.3f, out pa, out pg, out pl, out ps, out po);
            float moved = Mathf.Abs(Mathf.DeltaAngle(pa, ang)) + Mathf.Abs(pg - grip) * 40f + Mathf.Abs(pl - lift) * 30f;
            float blur = Mathf.Clamp01((moved - 7f) / 20f);
            for (int j = 3; j >= 1 && blur > 0.01f; j--)
            {
                PoseOf(a, t - 1.3f * j, out pa, out pg, out pl, out ps, out po);
                Color col = bodyGhost[j - 1].color; col.a = ghostAlpha[j - 1] * blur; bodyGhost[j - 1].color = col;
                if (fingerGhost[j - 1] != null) fingerGhost[j - 1].color = col;
                ClawAt(loc, pa, pg, pl, ps, po, bodyGhost[j - 1], fingerGhost[j - 1], 0.001f * j);
            }
            ClawAt(loc, ang, grip, lift, size, open, bodyMat, fingerMat, 0f);

            float top = AltitudeLayer.MoteOverhead.AltitudeFor();
            if (a.kind == KSnapWind)
            {
                // The water drawn in: a light growing between the jaws, and rings closing on it.
                float u = Mathf.Clamp01(t / 16f);
                Vector3 m = Muzzle(loc, ang, grip, lift, size);
                float pulse = 1f + 0.12f * Mathf.Sin(t * 1.9f);
                Quad(m, 0f, (0.35f + 1.1f * u) * pulse, (0.35f + 1.1f * u) * pulse, At(glowMats, 0.35f + 0.65f * u));
                for (int k = 0; k < 2; k++)
                {
                    float ph = ((t + k * 4f) % 8f) / 8f;
                    float rs = Mathf.Lerp(1.7f, 0.25f, ph * ph);
                    Quad(m, 0f, rs, rs, At(ringMats, 0.55f * ph * u + 0.1f * u));
                }
            }
            else if (a.kind == KHurlStrike && t >= 3.5f && t < 9f)
            {
                // the bite
                float u = (t - 3.5f) / 5.5f;
                Vector3 m = Muzzle(loc, ang, grip, lift, size);
                Quad(m, 0f, 0.6f + 1.2f * EaseOut(u), 0.6f + 1.2f * EaseOut(u), At(warmMats, 1f - u));
                Quad(m, 0f, 0.4f + 1.5f * EaseOut(u), 0.4f + 1.5f * EaseOut(u), At(ringMats, 0.7f * (1f - u)));
            }
            else if (a.kind == KSweep && t >= 5f)
            {
                Vector3 c = loc; c.y = top;
                float sc = CrabPincer.SweepRadius * 2.08f;
                float edge = t < 19f ? ang : a.aim + 300f;
                float alpha = t < 19f ? 0.9f * Mathf.Clamp01((t - 5f) / 3f) : 0.9f * (1f - (t - 19f) / 8f);
                Quad(c, edge, sc, sc, At(crescentMats, alpha));
                if (t >= 19f && t < 30f)
                {
                    float u = (t - 19f) / 11f;
                    float rs = Mathf.Lerp(1.2f, sc + 0.8f, EaseOut(u));
                    c.y = top - 0.01f;
                    Quad(c, 0f, rs, rs, At(ringMats, 0.75f * (1f - u)));
                    Quad(Muzzle(loc, ang, grip, lift, size), 0f, 0.5f + 1.1f * EaseOut(u), 0.5f + 1.1f * EaseOut(u), At(warmMats, 1f - u * 2f));
                }
            }
        }

        // ------------------------------------------------------------------ the jet, rings and trails, on the map
        class Jet
        {
            public Map map; public Pawn user; public Thing wall, target; public ThingDef weapon;
            public Vector3 start, dir; public float len, ang, f, flecked; public int startTick, seed; public bool ended;
            public HashSet<int> hit = new HashSet<int>();
        }
        class RingFx { public Map map; public Vector3 at; public float r0, r1; public int start, life; }

        static readonly List<Jet> jets = new List<Jet>();
        static readonly List<RingFx> rings = new List<RingFx>();
        static readonly List<Thing> trails = new List<Thing>();

        public static void Fire(Pawn user, Map map, Vector3 start, Vector3 dir, float len, Thing wall, Thing target)
        {
            start.y = 0f;
            jets.Add(new Jet
            {
                map = map, user = user, wall = wall, target = target, weapon = CrabPincer.Weapon(user), start = start, dir = dir, len = len,
                ang = AngleTo(Vector3.zero, dir), f = CrabPincer.DamageFactor(user), flecked = MuzzleDist,
                startTick = Find.TickManager.TicksGame, seed = Rand.Range(0, 100000)
            });
        }

        // A ring thrown out along the ground from r0 to r1 across, over `life` ticks.
        public static void Ring(Map map, Vector3 at, float r0, float r1, int life)
        {
            if (map == null) return;
            rings.Add(new RingFx { map = map, at = at, r0 = r0, r1 = r1, start = Find.TickManager.TicksGame, life = life });
        }

        // Someone thrown: puffs of air mark the way they went.
        public static void Trail(Thing flyer) { if (flyer != null) trails.Add(flyer); }

        public static void DrawWorld(Map map)
        {
            if (jets.Count == 0 && rings.Count == 0) return;
            EnsureFx();
            float y = AltitudeLayer.MoteOverhead.AltitudeFor();
            for (int i = 0; i < rings.Count; i++)
            {
                RingFx r = rings[i];
                if (r.map != map) continue;
                float u = FrameTicks(r.start) / r.life;
                if (u < 0f || u >= 1f) continue;
                float s = Mathf.Lerp(r.r0, r.r1, EaseOut(u));
                Vector3 p = r.at; p.y = y;
                Quad(p, 0f, s, s, At(ringMats, 0.8f * (1f - u)));
            }
            for (int i = 0; i < jets.Count; i++) if (jets[i].map == map) DrawJet(jets[i], y);
        }

        static void DrawJet(Jet j, float y)
        {
            float t = FrameTicks(j.startTick);
            if (t < 0f) return;
            Vector3 dir = j.dir, perp = new Vector3(dir.z, 0f, -dir.x);
            float front = Mathf.Min(j.len, (t + 1f) * JetSpeed);
            float tEnd = j.len / JetSpeed;
            Vector3 muzzle = j.start + dir * MuzzleDist; muzzle.y = y;

            // the lance: out to its head while it runs, then thinning to a thread and gone
            if (front > MuzzleDist + 0.3f)
            {
                float over = t - tEnd;
                float fade = over <= 0f ? 1f : 1f - over / 12f;
                float width = over <= 0f ? 0.62f : Mathf.Lerp(0.62f, 0.14f, Mathf.Clamp01(over / 12f));
                if (fade > 0f)
                {
                    Vector3 mid = j.start + dir * ((MuzzleDist + front) * 0.5f); mid.y = y - 0.02f;
                    Quad(mid, j.ang - 90f, front - MuzzleDist, width, At(streakMats, 0.85f * fade));
                    mid.y = y - 0.01f;
                    Quad(mid, j.ang - 90f, front - MuzzleDist, width * 0.4f, At(coreMats, fade));
                }
                if (over < 0f)
                {
                    Vector3 head = j.start + dir * front; head.y = y;
                    Quad(head, 0f, 1.25f, 1.25f, At(glowMats, 0.9f));
                }
            }

            // pressure rings, opening one after another behind the head
            for (float d = MuzzleDist + 1.2f; d < j.len; d += 1.7f)
            {
                float age = t - d / JetSpeed;
                if (age < 0f || age >= 14f) continue;
                float across = 0.5f + 1.5f * EaseOut(age / 14f);
                Vector3 p = j.start + dir * d; p.y = y - 0.03f;
                Quad(p, j.ang, across, across * 0.32f, At(ringMats, 0.7f * (1f - age / 14f)));
            }

            // the wake: bubbles that swell and burst
            int n = (int)(j.len * 2.4f);
            for (int i = 0; i < n; i++)
            {
                float d = Mathf.Lerp(MuzzleDist + 0.4f, j.len, H(j.seed, i, 0));
                float age = t - d / JetSpeed - H(j.seed, i, 3) * 5f;
                if (age < 0f) continue;
                float grow = 9f + H(j.seed, i, 4) * 10f;
                if (age >= grow + 6f) continue;
                float hs = H(j.seed, i, 2);
                float size = Mathf.Lerp(0.16f, 0.52f, hs * hs);
                float lat = (H(j.seed, i, 1) - 0.5f) * 0.9f * (1f + age * 0.012f);
                Vector3 p = j.start + dir * (d + age * 0.012f) + perp * lat;
                p.z += Mathf.Sin(age * 0.3f + i) * 0.025f;
                p.y = y + 0.001f * (i % 7);
                if (age < grow)
                {
                    float s = size * (0.35f + 0.65f * EaseOut(age / grow));
                    Quad(p, 0f, s, s, At(bubbleMats, 0.9f));
                }
                else
                {
                    float u = (age - grow) / 6f;
                    float s = size * (1f + 1.1f * u);
                    Quad(p, 0f, s, s, At(ringMats, 0.8f * (1f - u)));
                }
            }

            // at the jaws: the flash and the shock
            if (t < 9f) { float s = 0.9f + 2.3f * EaseOut(t / 5f); Quad(muzzle, 0f, s, s, At(glowMats, 1f - t / 9f)); }
            if (t < 14f) { float s = 0.5f + 2.4f * EaseOut(t / 14f); Quad(muzzle, j.ang, s, s * 0.7f, At(ringMats, 0.8f * (1f - t / 14f))); }
        }

        // ------------------------------------------------------------------ every tick (FeederWorld)
        public static void Tick()
        {
            if (anims.Count == 0 && jets.Count == 0 && rings.Count == 0 && trails.Count == 0) return;
            int now = Find.TickManager.TicksGame;

            for (int i = anims.Count - 1; i >= 0; i--)
            {
                Anim a = anims[i];
                Pawn p = a.p;
                int tt = now - a.start;
                if (p == null || p.Dead || !p.Spawned || p.Downed || tt < 0 || !CrabPincer.Holding(p)) { anims.RemoveAt(i); continue; }
                bool winding = a.kind == KHurlWind || a.kind == KSnapWind;
                if (winding && !CrabPincer.IsPincerJob(p.CurJobDef)) { anims.RemoveAt(i); continue; }
                float ang, x1, x2, x3, x4;
                if (!PoseOf(a, tt, out ang, out x1, out x2, out x3, out x4)) { anims.RemoveAt(i); continue; }
                if (a.kind == KSweep && !a.done && tt >= 5) SweepTick(a, ang, tt);
            }

            for (int i = jets.Count - 1; i >= 0; i--)
            {
                Jet j = jets[i];
                int tt = now - j.startTick;
                if (j.map == null || tt < 0 || tt > j.len / JetSpeed + 36f || Find.Maps == null || !Find.Maps.Contains(j.map)) { jets.RemoveAt(i); continue; }
                if (!j.ended) JetTick(j, tt);
            }

            for (int i = rings.Count - 1; i >= 0; i--)
                if (now - rings[i].start > rings[i].life || now < rings[i].start) rings.RemoveAt(i);

            for (int i = trails.Count - 1; i >= 0; i--)
            {
                Thing f = trails[i];
                if (f == null || f.Destroyed || !f.Spawned) { trails.RemoveAt(i); continue; }
                if (now % 2 != 0 || !CrabPincer.Viewing(f.Map)) continue;
                Vector3 at = f.DrawPos;
                if (!at.ToIntVec3().InBounds(f.Map)) continue;
                at.y = AltitudeLayer.MoteOverhead.AltitudeFor();
                FleckMaker.ThrowAirPuffUp(at, f.Map);
            }
        }

        // The claw goes round: whoever its edge has passed since the last tick is cut.
        static void SweepTick(Anim a, float ang, int tt)
        {
            Pawn user = a.p;
            Map map = user.Map;
            bool last = tt >= 19;
            if (last) ang = a.aim + 300f;
            float span = ang - a.lastAng;
            Vector3 at = user.DrawPos; at.y = 0f;
            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (p == null || p == user || p.Dead || !p.Spawned || a.hit.Contains(p.thingIDNumber)) continue;
                Vector3 rel = p.DrawPos - at; rel.y = 0f;
                float dist = rel.magnitude;
                if (dist > CrabPincer.SweepRadius || CrabPincer.Spared(p, user)) continue;
                if (!last && dist > 0.6f && Wrap(AngleTo(Vector3.zero, rel) - a.lastAng) > span + 6f) continue;
                a.hit.Add(p.thingIDNumber);
                CrabPincer.SweepHit(user, p);
            }
            a.lastAng = ang;
            if (!last) { user.Rotation = Rot4.FromAngleFlat(ang); return; }

            // the jaws shut
            a.done = true;
            CrabPincer.Play("OS_Crab_Snap", map, 0.45f);
            if (a.hit.Count > 0) CrabPincer.Shake(map, 0.9f);
            if (CrabPincer.Viewing(map))
                for (int i = 0; i < 10; i++)
                {
                    float r = i * Mathf.PI * 2f / 10f + 0.3f;
                    CrabPincer.Puff(map, at + new Vector3(Mathf.Cos(r), 0f, Mathf.Sin(r)) * 1.9f, 0.9f);
                }
        }

        // The jet's head runs out: whoever it has reached since the last tick is struck, and then the wall.
        static void JetTick(Jet j, int tt)
        {
            Map map = j.map;
            float front = Mathf.Min(j.len, (tt + 1) * JetSpeed);
            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (p == null || p == j.user || p.Dead || !p.Spawned || j.hit.Contains(p.thingIDNumber)) continue;
                Vector3 rel = p.DrawPos - j.start; rel.y = 0f;
                float along = Vector3.Dot(rel, j.dir);
                if (along < 0.3f || along > front + 0.4f || along > j.len + 0.5f) continue;
                if ((rel - j.dir * along).magnitude > CrabPincer.JetWidth) continue;
                if (p != j.target && j.user != null && CrabPincer.Spared(p, j.user)) continue;
                j.hit.Add(p.thingIDNumber);
                CrabPincer.JetHit(j.user, p, j.dir, j.f, j.weapon);
            }

            // spray where it runs over water, a little dust over land
            if (CrabPincer.Viewing(map))
                for (; j.flecked < front; j.flecked += 0.9f)
                {
                    Vector3 q = j.start + j.dir * j.flecked;
                    IntVec3 c = q.ToIntVec3();
                    if (!c.InBounds(map)) break;
                    if (Deep.Is(map)) { Deep.Bubbles(q, map, 0.45f, 2); continue; }       // under the sea the jet is a line of bubbles
                    q.y = AltitudeLayer.MoteOverhead.AltitudeFor();
                    if (Powers.IsWater(c, map)) FleckMaker.WaterSplash(q, map, Rand.Range(0.7f, 1.2f), Rand.Range(2f, 3.5f));
                    else if (Rand.Chance(0.4f)) FleckMaker.ThrowDustPuff(q, map, Rand.Range(0.5f, 0.8f));
                }

            if (front < j.len) return;
            j.ended = true;
            Vector3 end = j.start + j.dir * j.len;
            if (j.wall != null)
            {
                CrabPincer.JetWall(j.user, j.wall, j.wall == j.target, j.f, j.weapon);
                Ring(map, end, 0.3f, 2.6f, 12);
                for (int i = 0; i < 4; i++) CrabPincer.Puff(map, end - j.dir * 0.4f + new Vector3(Rand.Range(-0.5f, 0.5f), 0f, Rand.Range(-0.5f, 0.5f)), Rand.Range(1f, 1.5f));
                CrabPincer.Sparks(map, end - j.dir * 0.4f, 4);
                CrabPincer.Play("OS_Crab_Pop", map, 0.35f);
                CrabPincer.Shake(map, 0.8f);
            }
            else if (j.target is Building && j.target.Spawned)
            {
                // a low building that was aimed at, which the jet ran over without being stopped
                Vector3 rel = j.target.DrawPos - j.start; rel.y = 0f;
                if (Vector3.Dot(rel, j.dir) <= j.len + 0.5f) CrabPincer.JetWall(j.user, j.target, true, j.f, j.weapon);
            }
        }
    }
}
