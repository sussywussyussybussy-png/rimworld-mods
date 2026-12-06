// Long bodies. An anomaly whose def has a <longBody> is not a sprite on one tile: it is a body many tiles long that
// trails behind its head along the path the head took (the pawn itself is the head), bends where it turned, and lies
// where it stopped. In the water only its front shows above the surface; the rest is a dark shape under it. The whole
// length can be clicked, shot and struck: the pawn is entered in every cell its body covers.
// The body is one painted ribbon (OpenSeas.AnomalyPaint, in the base assembly), drawn here every frame; the pawn's
// own sprite is not drawn while it is loose (it still is on a holding platform, where the body does not fit).
// A behaviour may pose it (TideBehaviour.BodyPose): how much shows above water, a swollen belly, coiled with the
// neck raised. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas.Tides
{
    public class LongBodyProps
    {
        public string skin;                 // which painting (AnomalyPaint.Spec / Long)
        public float surfaced = 0.5f;       // in the water, the share of its length (from the snout) that shows above it
        public float wave = 0.2f;           // how far it sways as it lies or swims, cells
        public float lash;                  // blunt damage of the blow its body deals to enemies who come up against it (0 = none)
        public int lashEvery = 150;         // ticks between those blows
    }

    // What a behaviour may change about its body, asked every frame.
    public class BodyPose
    {
        public float surfaced;              // 0 .. 1 of its length above the water
        public float swell;                 // 0 .. 1: the belly this much fatter
        public float coil;                  // 1: lying coiled where it is (when still), not stretched out
        public float rise;                  // 1: the neck standing up out of the coil
    }

    // ------------------------------------------------------------------ the paintings, as materials
    [StaticConstructorOnStartup]
    public static class LongSkins
    {
        public class Mats
        {
            public LongSpec spec;
            public Material bright, dark;
            public Material[] fades;
        }
        public const int Fades = 5;
        static readonly float[] fadeA = { 0.8f, 0.6f, 0.42f, 0.26f, 0.12f };
        static readonly Dictionary<string, FeederTex> bright = new Dictionary<string, FeederTex>(), dark = new Dictionary<string, FeederTex>();
        static readonly Dictionary<string, Mats> mats = new Dictionary<string, Mats>();
        static Thread thread;
        static Exception error;

        // Painted in the background as soon as the game has loaded, long before one can arrive.
        static LongSkins()
        {
            thread = new Thread(Paint);
            thread.IsBackground = true;
            thread.Priority = System.Threading.ThreadPriority.BelowNormal;
            thread.Start();
        }

        static void Paint()
        {
            try
            {
                foreach (string k in new List<string>(AnomalyPaint.LongSkins))
                {
                    FeederTex b = AnomalyPaint.Long(k), d = LeviathanArt.Shadow(b, 2);
                    lock (bright) { bright[k] = b; dark[k] = d; }
                }
            }
            catch (Exception e) { error = e; }
        }

        public static Mats Get(string skin)
        {
            if (skin == null) return null;
            Mats m;
            if (mats.TryGetValue(skin, out m)) return m;
            if (thread != null) { thread.Join(); thread = null; if (error != null) Log.Error("[Open Seas] painting the anomalies' bodies failed: " + error); }
            mats[skin] = null;                                  // (asked once: a skin that is not there stays not there)
            FeederTex b, d;
            lock (bright) { if (!bright.TryGetValue(skin, out b) || !dark.TryGetValue(skin, out d)) return null; }
            m = new Mats { spec = AnomalyPaint.Spec(skin), fades = new Material[Fades] };
            m.bright = Mat(Tex(b), 3040);
            m.dark = Mat(Tex(d), 2512);
            for (int f = 0; f < Fades; f++) { m.fades[f] = new Material(m.bright); m.fades[f].renderQueue = 3039; m.fades[f].color = new Color(1f, 1f, 1f, fadeA[f]); }
            mats[skin] = m;
            return m;
        }

        static Material Mat(Texture2D t, int queue)
        {
            var m = new Material(ShaderDatabase.Transparent);
            m.mainTexture = t; m.renderQueue = queue;
            return m;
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
    }

    // ------------------------------------------------------------------ one body
    public class LongBody
    {
        const float Step = 0.25f;           // spacing of the trail's points, cells
        const int N = 44;                   // samples down the ribbon
        const float Neck = 2.2f;            // how much of it stands up when it rises

        readonly TideEntity comp;
        readonly LongBodyProps props;
        readonly LongSpec spec;
        readonly List<Vector3> trail = new List<Vector3>();     // where the head has been, newest first
        Vector3 lastHead;
        bool laid;
        float shown = -1f;                  // share of the length above water, eased
        float lastReal;
        readonly BodyPose pose = new BodyPose();

        // the cells the pawn has been entered in besides its own
        readonly List<IntVec3> registered = new List<IntVec3>();
        Map regMap;
        static MethodInfo regIn, deregIn;

        Pawn Body { get { return comp.Body; } }
        public LongSpec Spec { get { return spec; } }

        public LongBody(TideEntity comp, LongBodyProps props)
        {
            this.comp = comp; this.props = props;
            spec = AnomalyPaint.Spec(props.skin) ?? new LongSpec { length = 6f, meshWidth = 3f, hullWidth = 1.5f, headAt = 1f };
        }

        Vector3 Head()
        {
            Vector3 p = Body.DrawPos; p.y = 0f;
            return p;
        }

        // ---- the trail
        void Lay(Vector3 head)
        {
            trail.Clear();
            Vector3 f = Body.Rotation.FacingCell.ToVector3();
            if (f.sqrMagnitude < 0.1f) f = Vector3.forward;
            // (a little bent, so it never lies like a ruler)
            float bend = ((Body.thingIDNumber % 7) - 3) * 0.05f;
            Vector3 p = head, d = -f.normalized;
            int n = Mathf.CeilToInt((spec.length + 3f) / Step);
            for (int i = 0; i < n; i++)
            {
                d = Quaternion.AngleAxis(bend * 6f, Vector3.up) * d;
                p += d * Step;
                trail.Add(p);
            }
            lastHead = head;
            laid = true;
        }

        // where the coil puts the point `arc` cells down the body: a flat spiral round where it lies (a fat body
        // cannot wind as tightly as a thin one)
        Vector3 Coil(Vector3 centre, float arc)
        {
            float r = Mathf.Max(0.45f, spec.hullWidth * 0.45f), grow = Mathf.Max(0.12f, spec.hullWidth * 0.11f);
            float th = (Body.thingIDNumber % 12) * 0.5f, left = arc;
            while (left > 0f)
            {
                float ds = Mathf.Min(left, 0.2f);
                th += ds / r;
                r += grow * ds / r;
                left -= ds;
            }
            return centre + new Vector3(Mathf.Cos(th), 0f, Mathf.Sin(th)) * r;
        }

        // ---- what its body does to those who come up against it
        int nextLash, lastFoot = -9999, lastLashCheck = -9999;
        public bool Covers(IntVec3 c) { return c == Body.Position || registered.Contains(c); }

        // The nearest cell of its body to c, and how far (cells).
        public float DistanceTo(IntVec3 c)
        {
            float best = (c - Body.Position).LengthHorizontal;
            for (int i = 0; i < registered.Count; i++) { float d = (c - registered[i]).LengthHorizontal; if (d < best) best = d; }
            return best;
        }

        // Anyone it is at war with who stands against its flank or its tail (not at its head: that is what its jaws
        // are for) is struck by the body itself: thrown back, winded.
        void Lash()
        {
            int now = Find.TickManager.TicksGame;
            if (props.lash <= 0f || now < nextLash || comp.Quiet || Body.Downed || !TideKit.Hostile(Body) || registered.Count == 0) return;
            Map map = Body.Map;
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p == Body || p.Dead || p.Downed || p.TryGetComp<TideEntity>() != null || !p.HostileTo(Body)) continue;
                if (p.Position.InHorDistOf(Body.Position, 2.6f)) continue;
                IntVec3 hit = IntVec3.Invalid;
                for (int k = 0; k < registered.Count; k++) if (p.Position.InHorDistOf(registered[k], 1.6f)) { hit = registered[k]; break; }
                if (!hit.IsValid) continue;
                nextLash = now + props.lashEvery;
                TideKit.Hurt(p, props.lash * Rand.Range(0.8f, 1.2f), Body, DamageDefOf.Blunt);
                if (!p.Dead && p.Spawned)
                {
                    TideKit.Stun(p, 50, Body);
                    IntVec3 away = p.Position + (p.Position - hit) * 3;
                    if (away == p.Position) away = p.Position + (p.Position - Body.Position);
                    TideKit.Drag(p, away, 2, 50);
                    if (p.Position.ShouldSpawnMotesAt(map))
                    {
                        if (TideKit.IsWater(hit, map)) FleckMaker.WaterSplash(hit.ToVector3Shifted(), map, 2.2f, 4f);
                        else FleckMaker.ThrowDustPuffThick(hit.ToVector3Shifted(), map, 1.8f, new Color(0.6f, 0.57f, 0.5f, 0.7f));
                    }
                }
                TideKit.Play("Pawn_Melee_BigBash_HitPawn", Body);
                return;
            }
        }

        public void Tick()
        {
            if (!Body.Spawned) return;
            Vector3 h = Head();
            if (!laid) Lay(h);
            Vector3 d = h - lastHead;
            float moved = d.magnitude;
            if (moved > 2.5f) for (int i = 0; i < trail.Count; i++) trail[i] += d;        // carried at once (a lunge, a drag): the body goes with it
            lastHead = h;
            if (trail.Count == 0 || (h - trail[0]).sqrMagnitude >= Step * Step)
            {
                trail.Insert(0, h);
                int max = Mathf.CeilToInt((spec.length + 3f) / Step);
                if (trail.Count > max) trail.RemoveRange(max, trail.Count - max);
            }
            else if (moved < 0.002f)
            {
                // lying still and coiled: it draws itself in
                comp.Behaviour.BodyPose(Fill(pose));
                if (pose.coil > 0.5f)
                    for (int i = 0; i < trail.Count; i++) trail[i] = Vector3.Lerp(trail[i], Coil(h, (i + 1) * Step), 0.035f);
            }
            // by elapsed time, not exact multiples: when the map drives it every 15 ticks those would never come round
            int nowT = Find.TickManager.TicksGame;
            if (nowT - lastFoot >= 10 || nowT < lastFoot) { lastFoot = nowT; Footprint(); }
            if (nowT - lastLashCheck >= 20 || nowT < lastLashCheck) { lastLashCheck = nowT; Lash(); }
        }

        BodyPose Fill(BodyPose p)
        {
            p.surfaced = props.surfaced; p.swell = 0f; p.coil = 0f; p.rise = 0f;
            return p;
        }

        // ---- the spine: u cells behind the pawn's own position (negative: ahead of it, toward the snout)
        readonly List<Vector3> pts = new List<Vector3>();
        readonly List<float> cum = new List<float>();
        Vector3 fwd;

        void Rebuild()
        {
            pts.Clear(); cum.Clear();
            Vector3 h = Head();
            pts.Add(h); cum.Add(0f);
            float total = 0f;
            for (int i = 0; i < trail.Count; i++)
            {
                float seg = (trail[i] - pts[pts.Count - 1]).magnitude;
                if (seg < 0.03f) continue;
                total += seg;
                pts.Add(trail[i]); cum.Add(total);
            }
            Vector3 back = pts.Count > 1 ? RawBehind(Mathf.Min(1.2f, total)) : h - Body.Rotation.FacingCell.ToVector3();
            fwd = h - back; fwd.y = 0f;
            if (fwd.sqrMagnitude < 0.0004f) fwd = Body.Rotation.FacingCell.ToVector3();
            if (fwd.sqrMagnitude < 0.0004f) fwd = Vector3.forward;
            fwd.Normalize();
        }

        Vector3 RawBehind(float u)
        {
            int n = pts.Count;
            if (n == 1) return pts[0] - fwd * u;
            float total = cum[n - 1];
            if (u >= total)
            {
                Vector3 dir = pts[n - 1] - pts[n - 2];
                if (dir.sqrMagnitude < 1e-6f) return pts[n - 1];
                return pts[n - 1] + dir.normalized * (u - total);
            }
            int lo = 0, hi = n - 1;
            while (hi - lo > 1) { int mid = (lo + hi) / 2; if (cum[mid] <= u) lo = mid; else hi = mid; }
            float seg = cum[hi] - cum[lo];
            return Vector3.Lerp(pts[lo], pts[hi], seg < 1e-5f ? 0f : (u - cum[lo]) / seg);
        }

        Vector3 Raw(float u) { return u <= 0f ? pts[0] + fwd * -u : RawBehind(u); }

        // (corners of its path are rounded off: the body does not kink where the head turned)
        public void Spine(float u, out Vector3 pos, out Vector3 tan)
        {
            Vector3 a = Raw(u - 0.55f), b = Raw(u), c = Raw(u + 0.55f);
            pos = (a + b * 2f + c) * 0.25f;
            tan = a - c; tan.y = 0f;
            if (tan.sqrMagnitude < 1e-6f) tan = fwd;
            tan.Normalize();
        }

        // ---- the cells it covers: the pawn is entered in each, so the whole body can be clicked, shot and struck
        static void GridMethods()
        {
            if (regIn != null) return;
            regIn = AccessTools.Method(typeof(ThingGrid), "RegisterInCell");
            deregIn = AccessTools.Method(typeof(ThingGrid), "DeregisterInCell");
        }

        public void Clear()
        {
            if (registered.Count > 0 && regMap != null)
            {
                GridMethods();
                if (deregIn != null)
                    for (int i = 0; i < registered.Count; i++)
                        if (registered[i].InBounds(regMap)) { try { deregIn.Invoke(regMap.thingGrid, new object[] { Body, registered[i] }); } catch (Exception) { } }
            }
            registered.Clear();
            regMap = null;
        }

        void Footprint()
        {
            Clear();
            Map map = Body.Map;
            if (map == null || !Body.Spawned || Body.Dead) return;
            GridMethods();
            if (regIn == null) return;
            Rebuild();
            regMap = map;
            IntVec3 own = Body.Position;
            float h = spec.hullWidth > 1.3f ? spec.hullWidth * 0.33f : 0f;
            for (float s = 0.3f; s <= spec.length - 0.4f; s += 0.5f)
            {
                Vector3 p, t;
                Spine(s - spec.headAt, out p, out t);
                Vector3 side = new Vector3(-t.z, 0f, t.x);
                for (int k = -1; k <= 1; k++)
                {
                    if (k != 0 && h <= 0f) continue;
                    Vector3 q = p + side * (k * h);
                    IntVec3 c = new IntVec3(Mathf.FloorToInt(q.x), 0, Mathf.FloorToInt(q.z));
                    if (c == own || !c.InBounds(map) || registered.Contains(c)) continue;
                    try { regIn.Invoke(map.thingGrid, new object[] { Body, c }); registered.Add(c); } catch (Exception) { }
                }
            }
        }

        // ---- drawing
        static readonly int[] tris = MakeTris();
        static int[] MakeTris()
        {
            var t = new int[(N - 1) * 6];
            for (int i = 0; i < N - 1; i++)
            {
                int a = i * 2;
                t[i * 6] = a; t[i * 6 + 1] = a + 2; t[i * 6 + 2] = a + 1;
                t[i * 6 + 3] = a + 1; t[i * 6 + 4] = a + 2; t[i * 6 + 5] = a + 3;
            }
            return t;
        }
        static readonly Color32[] white = MakeWhite();
        static Color32[] MakeWhite() { var c = new Color32[N * 2]; for (int i = 0; i < c.Length; i++) c[i] = new Color32(255, 255, 255, 255); return c; }

        Mesh darkMesh, brightMesh;
        readonly Mesh[] fadeMesh = new Mesh[LongSkins.Fades];
        readonly Vector3[] v = new Vector3[N * 2];
        readonly Vector2[] uv = new Vector2[N * 2];

        static float S(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3f - 2f * t); }

        void Build(Mesh mesh, float s0, float s1, float y, float time)
        {
            float L = spec.length;
            for (int i = 0; i < N; i++)
            {
                float s = Mathf.Lerp(s0, s1, i / (float)(N - 1));
                Vector3 p, t;
                Spine(s - spec.headAt, out p, out t);
                Vector3 side = new Vector3(-t.z, 0f, t.x);
                float f = s / L;
                p += side * (props.wave * (1f - pose.coil) * Mathf.Sin(time * 1.3f - s * 0.8f) * S(1.2f, 4f, s));
                float w = spec.meshWidth * 0.5f * (1f + 0.45f * pose.swell * S(0.15f, 0.4f, f) * S(0.9f, 0.55f, f));
                if (pose.rise > 0.01f && s < Neck)
                {
                    float up = pose.rise * (Neck - s);
                    p.z += up * 0.85f;                      // standing up out of the coil: drawn up the screen, a little nearer
                    w *= 1f + 0.06f * up;
                }
                v[i * 2] = new Vector3(p.x - side.x * w, y, p.z - side.z * w);
                v[i * 2 + 1] = new Vector3(p.x + side.x * w, y, p.z + side.z * w);
                float vv = 1f - f;
                uv[i * 2] = new Vector2(0f, vv);
                uv[i * 2 + 1] = new Vector2(1f, vv);
            }
            mesh.Clear();
            mesh.vertices = v;
            mesh.uv = uv;
            mesh.colors32 = white;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
        }

        static Mesh NewMesh() { var m = new Mesh(); m.MarkDynamic(); return m; }

        void EnsureMeshes()
        {
            if (darkMesh != null) return;
            darkMesh = NewMesh(); brightMesh = NewMesh();
            for (int f = 0; f < fadeMesh.Length; f++) fadeMesh[f] = NewMesh();
        }

        // Held on a great holding vault: all of it showing, wound in a coil on the platform, the head in the middle.
        public void DrawHeld(Vector3 centre)
        {
            LongSkins.Mats m = LongSkins.Get(props.skin);
            if (m == null) return;
            EnsureMeshes();
            centre.y = 0f;
            pts.Clear(); cum.Clear();
            Vector3 prev = Coil(centre, 0f);
            pts.Add(prev); cum.Add(0f);
            float total = 0f;
            for (float a = Step; a <= spec.length + 1f; a += Step)
            {
                Vector3 q = Coil(centre, a);
                total += (q - prev).magnitude;
                pts.Add(q); cum.Add(total);
                prev = q;
            }
            fwd = pts[0] - pts[Mathf.Min(4, pts.Count - 1)]; fwd.y = 0f;
            if (fwd.sqrMagnitude < 1e-6f) fwd = Vector3.forward;
            fwd.Normalize();
            Fill(pose); pose.coil = 1f;
            Build(brightMesh, 0f, spec.length, AltitudeLayer.LayingPawn.AltitudeFor() + 0.02f, Find.TickManager.TicksGame / 60f);
            Graphics.DrawMesh(brightMesh, Matrix4x4.identity, m.bright, 0);
        }

        public void Draw()
        {
            if (!Body.Spawned || Body.Dead) return;
            LongSkins.Mats m = LongSkins.Get(props.skin);
            if (m == null) return;
            if (!laid) Lay(Head());
            if (darkMesh == null)
            {
                darkMesh = NewMesh(); brightMesh = NewMesh();
                for (int f = 0; f < fadeMesh.Length; f++) fadeMesh[f] = NewMesh();
            }
            Rebuild();
            comp.Behaviour.BodyPose(Fill(pose));
            float real = Time.realtimeSinceStartup, dt = Mathf.Min(Mathf.Max(0f, real - lastReal), 0.1f);
            lastReal = real;
            Map map = Body.Map;
            bool wet = TideKit.IsWater(Body.Position, map);
            float want = wet ? Mathf.Clamp01(pose.surfaced) : 1f;
            shown = shown < 0f ? want : Mathf.MoveTowards(shown, want, dt * 0.5f);
            float time = Find.TickManager.TicksGame / 60f;
            float L = spec.length;
            float yDark = AltitudeLayer.TerrainScatter.AltitudeFor() + 0.0061f;
            float yBright = AltitudeLayer.LayingPawn.AltitudeFor() + 0.02f;

            // the whole of it, dark, under the water (on land: its shadow)
            Build(darkMesh, 0f, L, yDark, time);
            Graphics.DrawMesh(darkMesh, Matrix4x4.identity, m.dark, 0);
            // what is above the water, fading out where it goes under
            float brightEnd = L * shown;
            if (brightEnd < 0.4f) return;
            bool all = shown > 0.985f;
            float fade = all ? 0f : Mathf.Min(1.8f, brightEnd * 0.5f);
            float solidEnd = brightEnd - fade;
            Build(brightMesh, 0f, solidEnd, yBright, time);
            Graphics.DrawMesh(brightMesh, Matrix4x4.identity, m.bright, 0);
            if (!all)
                for (int f = 0; f < fadeMesh.Length; f++)
                {
                    float f0 = Mathf.Lerp(solidEnd, brightEnd, f / (float)fadeMesh.Length), f1 = Mathf.Lerp(solidEnd, brightEnd, (f + 1) / (float)fadeMesh.Length);
                    Build(fadeMesh[f], f0 - 0.02f, f1, yBright - 0.0004f * (f + 1), time);
                    Graphics.DrawMesh(fadeMesh[f], Matrix4x4.identity, m.fades[f], 0);
                }
        }
    }

    // ------------------------------------------------------------------ the pawn's own sprite is not drawn while it is loose
    [StaticConstructorOnStartup]
    public static class LongBodyPatch
    {
        static LongBodyPatch()
        {
            try
            {
                MethodInfo render = AccessTools.Method(typeof(PawnRenderer), "RenderPawnAt");
                if (render == null) { Log.Warning("[Open Seas] long bodies: the pawn renderer was not found; the old sprites will show over them."); return; }
                Harmony h = new Harmony("local.openseas.aquatic.longbody");
                h.Patch(render, new HarmonyMethod(typeof(LongBodyPatch), "Render_Pre"));
                // melee: touching any part of the body counts as reaching it
                MethodInfo reach = AccessTools.Method(typeof(ReachabilityImmediate), "CanReachImmediate", new[] { typeof(IntVec3), typeof(LocalTargetInfo), typeof(Map), typeof(Verse.AI.PathEndMode), typeof(Pawn) });
                if (reach != null) h.Patch(reach, null, new HarmonyMethod(typeof(LongBodyPatch), "Reach_Post"));
            }
            catch (Exception e) { Log.Warning("[Open Seas] long bodies: could not hide the old sprites (" + e.Message + ")."); }
        }

        // which races have a long body (asked for every pawn drawn, so it is remembered)
        static readonly Dictionary<ThingDef, bool> longDefs = new Dictionary<ThingDef, bool>();
        public static bool HasLongBody(ThingDef def)
        {
            if (def == null) return false;
            bool has;
            if (longDefs.TryGetValue(def, out has)) return has;
            has = false;
            if (def.comps != null) foreach (CompProperties cp in def.comps) { TideProperties tp = cp as TideProperties; if (tp != null && (tp.longBody != null || tp.bigBody != null || tp.spreadBody != null)) has = true; }
            longDefs[def] = has;
            return has;
        }

        static void Reach_Post(IntVec3 start, LocalTargetInfo target, Map map, ref bool __result)
        {
            if (__result || !target.HasThing) return;
            try
            {
                Pawn p = target.Thing as Pawn;
                if (p == null || !p.Spawned || p.Map != map || !HasLongBody(p.def)) return;
                TideEntity c = p.TryGetComp<TideEntity>();
                if (c == null || !c.HasBody) return;
                for (int i = 0; i < 9; i++)
                    if (c.BodyCovers(start + GenAdj.AdjacentCellsAndInside[i])) { __result = true; return; }
            }
            catch (Exception) { }
        }

        // on a great holding vault it lies coiled (LongBody.DrawHeld): no sprite there either
        public static bool OnGreatVault(Pawn p)
        {
            Thing holder = p == null ? null : p.ParentHolder as Thing;
            return holder != null && holder.Spawned && holder.def.defName == "OS_Tide_GreatVault";
        }

        // Is its body drawn where it is held (so that its old sprite must not be)? All of them on a great vault; on an
        // ordinary platform only the ones that fit one: the spreads (a puddle, a tank of fish) and those marked
        // heldOnAny (the bell, the Witnessed).
        public static bool HeldBodyDrawn(Pawn p)
        {
            Thing holder = p == null ? null : p.ParentHolder as Thing;
            if (holder == null || !holder.Spawned) return false;
            if (holder.def.defName == "OS_Tide_GreatVault") return true;
            if (!(holder is Building_HoldingPlatform)) return false;
            TideEntity c = p.TryGetComp<TideEntity>();
            return c != null && (c.Spread != null || (c.Big != null && c.Big.HeldOnAny));
        }

        static bool Render_Pre(Pawn ___pawn)
        {
            try
            {
                if (___pawn == null || !HasLongBody(___pawn.def)) return true;
                if (!___pawn.Spawned) return !HeldBodyDrawn(___pawn);
                TideEntity c = ___pawn.TryGetComp<TideEntity>();
                return c == null || !c.HasBody;
            }
            catch (Exception) { return true; }
        }
    }
}
