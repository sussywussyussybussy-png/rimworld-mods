// Big bodies. An anomaly whose def has a <bigBody> is not a sprite on one tile: it is a painted body several tiles
// across (Aquatic\Textures\OpenSeas\Tides\Big, painted by Source\ArtGen\BigAnomalies.cs), centred on the pawn. The
// whole of it can be clicked, shot and struck: the pawn is entered in every cell the body covers (an ellipse, or a
// ring), and touching any of those cells counts as reaching it. It is drawn here every frame (from TideDriver, so it
// does not vanish when its own cell leaves the screen); the pawn's old sprite is not drawn while it is loose.
// A behaviour may pose it (TideBehaviour.BigPose): a second picture faded over the first (a shell opening), another
// picture altogether (the Table's seats), a size (the Choir growing), or a line run out from it (the Sounding). C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas.Tides
{
    public class BigBodyProps
    {
        public string tex;                  // the picture
        public string texOpen;              // a second one, faded over it by BigPose.open
        public List<string> variants;       // or: pictures chosen by BigPose.variant
        public float width = 4f, height = 4f;           // the picture, cells
        public float hullWidth = 3f, hullHeight = 3f;   // what can be touched: an ellipse this wide and tall
        public float ringInner;             // a ring: nothing nearer its middle than this is part of it
        public bool turns;                  // it faces the way it goes (the top of the picture is its front)
        public float lash;                  // blunt damage of the blow its body deals to enemies standing against it (0 = none)
        public int lashEvery = 160;
        public string lineTex, leadTex;     // a line run out from it, and what hangs at its end
        public bool heldOnAny;              // it is drawn whole on an ordinary 3x3 holding platform too (it fits one), not as its old sprite
        public BigSwimProps swim;           // it is alive in its picture: the body swings, the legs paddle (null = a still picture)
    }


    // A painted body that is alive in its picture (the top of the picture is its head): it is drawn on a mesh that
    // bends, not on a plain square. The body swings from side to side down its length, the legs along its sides paddle
    // one after another, the feelers at its head twitch; all of it faster while it swims, slow while it lies still.
    public class BigSwimProps
    {
        public float legs = 0.22f;          // how much of the width of the picture, at each side, is legs
        public float legsFrom = 0.18f;      // where down the picture the legs begin (0 = the head end) ...
        public float legsTo = 0.82f;        // ... and end
        public float paddle = 0.26f;        // how far a leg tip sweeps, cells
        public float sway = 0.3f;           // how far the tail end swings, cells
        public float swayFrom = 0.3f;       // where down the body the swing begins
        public float feelers = 0.08f;       // how far the feelers at the head end twitch, cells
        public float wake = 1.5f;           // rings on the water round it, as a share of the width of the hull (0 = none)
    }

    public class BigPose
    {
        public float open;                  // 0 .. 1: how much of the second picture shows
        public float scale = 1f;
        public int variant;
        public bool line;
        public bool noLash;                 // its body does not strike just now (the Witnessed, until it is three tiles across)
        public Vector3 lineTo;
        public int square;                  // > 0: it covers a square this many cells on a side, not the ellipse (1 = its own cell
                                            // only; an even square has the pawn's cell at its south-west middle and is drawn half a
                                            // cell north-east of it, so the picture sits on the cells it covers)
    }

    public class BigBody
    {
        const int Steps = 8;
        readonly TideEntity comp;
        readonly BigBodyProps props;
        readonly BigPose pose = new BigPose();
        readonly List<IntVec3> registered = new List<IntVec3>();
        Map regMap;
        float angle, shownOpen = -1f, lastReal;
        Vector3 lastPos;
        bool placed;
        int nextLash, lastFoot = -9999, lastLashCheck = -9999;
        static MethodInfo regIn, deregIn;
        static readonly Dictionary<string, Material[]> mats = new Dictionary<string, Material[]>();

        Pawn Body { get { return comp.Body; } }
        public float Angle { get { return angle; } }
        public Quaternion Rotation { get { return Quaternion.AngleAxis(angle, Vector3.up); } }

        public BigBody(TideEntity comp, BigBodyProps props) { this.comp = comp; this.props = props; }

        BigPose Pose()
        {
            pose.open = 0f; pose.scale = 1f; pose.variant = 0; pose.line = false; pose.square = 0; pose.noLash = false;
            try { comp.Behaviour.BigPose(pose); } catch (Exception) { }
            return pose;
        }

        // Where the middle of the picture is, from the pawn's own cell: an even square is not centred on a cell.
        static Vector3 SquareShift(int square) { return square > 0 && square % 2 == 0 ? new Vector3(0.5f, 0f, 0.5f) : Vector3.zero; }
        public Vector3 Middle { get { Vector3 c = Body.DrawPos; c.y = 0f; return c + SquareShift(Pose().square); } }

        // ---- the cells it covers
        static void GridMethods()
        {
            if (regIn != null) return;
            regIn = AccessTools.Method(typeof(ThingGrid), "RegisterInCell");
            deregIn = AccessTools.Method(typeof(ThingGrid), "DeregisterInCell");
        }

        // Enters `t` in every cell of an ellipse (or ring) round `centre`; `into` remembers them for Leave.
        public static void Enter(Thing t, Map map, IntVec3 centre, float halfW, float halfH, float inner, float angleDeg, List<IntVec3> into)
        {
            GridMethods();
            if (regIn == null || map == null) return;
            int r = Mathf.CeilToInt(Mathf.Max(halfW, halfH));
            float rad = -angleDeg * Mathf.Deg2Rad, ca = Mathf.Cos(rad), sa = Mathf.Sin(rad);
            for (int dz = -r; dz <= r; dz++)
                for (int dx = -r; dx <= r; dx++)
                {
                    if (dx == 0 && dz == 0) continue;
                    float lx = dx * ca + dz * sa, lz = -dx * sa + dz * ca;
                    if (lx * lx / (halfW * halfW) + lz * lz / (halfH * halfH) > 1f) continue;
                    if (inner > 0f && dx * dx + dz * dz < inner * inner) continue;
                    IntVec3 c = centre + new IntVec3(dx, 0, dz);
                    if (!c.InBounds(map)) continue;
                    try { regIn.Invoke(map.thingGrid, new object[] { t, c }); into.Add(c); } catch (Exception) { }
                }
        }

        // Enters `t` in each of `cells` but its own (a square, or any shape a spread body has taken).
        public static void EnterList(Thing t, Map map, List<IntVec3> cells, IntVec3 own, List<IntVec3> into)
        {
            GridMethods();
            if (regIn == null || map == null) return;
            for (int i = 0; i < cells.Count; i++)
            {
                IntVec3 c = cells[i];
                if (c == own || !c.InBounds(map) || into.Contains(c)) continue;
                try { regIn.Invoke(map.thingGrid, new object[] { t, c }); into.Add(c); } catch (Exception) { }
            }
        }

        static readonly List<IntVec3> squareCells = new List<IntVec3>();
        static void EnterSquare(Thing t, Map map, IntVec3 own, int n, List<IntVec3> into)
        {
            squareCells.Clear();
            int lo = -((n - 1) / 2), hi = n / 2;
            for (int dz = lo; dz <= hi; dz++)
                for (int dx = lo; dx <= hi; dx++) squareCells.Add(own + new IntVec3(dx, 0, dz));
            EnterList(t, map, squareCells, own, into);
        }

        public static void Leave(Thing t, Map map, List<IntVec3> cells)
        {
            GridMethods();
            if (deregIn != null && map != null)
                for (int i = 0; i < cells.Count; i++)
                    if (cells[i].InBounds(map)) { try { deregIn.Invoke(map.thingGrid, new object[] { t, cells[i] }); } catch (Exception) { } }
            cells.Clear();
        }

        public void Clear()
        {
            if (registered.Count > 0) Leave(Body, regMap, registered);
            registered.Clear();
            regMap = null;
        }

        void Footprint()
        {
            Clear();
            Map map = Body.Map;
            if (map == null || !Body.Spawned || Body.Dead) return;
            Pose();
            regMap = map;
            if (pose.square > 0) EnterSquare(Body, map, Body.Position, pose.square, registered);
            else Enter(Body, map, Body.Position, props.hullWidth * 0.5f * pose.scale, props.hullHeight * 0.5f * pose.scale, props.ringInner * pose.scale, angle, registered);
        }

        public List<IntVec3> Registered { get { return registered; } }

        // Work its cells out again now (it has just changed size).
        public void Refresh() { if (Body.Spawned) { lastFoot = Find.TickManager.TicksGame; Footprint(); } }

        public bool Covers(IntVec3 c) { return c == Body.Position || registered.Contains(c); }

        // The nearest cell of its body to c, and how far (cells).
        public float DistanceTo(IntVec3 c)
        {
            float best = props.ringInner > 0f && registered.Count > 0 ? 999f : (c - Body.Position).LengthHorizontal;
            for (int i = 0; i < registered.Count; i++) { float d = (c - registered[i]).LengthHorizontal; if (d < best) best = d; }
            return best;
        }

        // Anyone it is at war with who stands against it is struck by the body itself: thrown back, winded.
        void Lash()
        {
            int now = Find.TickManager.TicksGame;
            if (props.lash <= 0f || pose.noLash || now < nextLash || comp.Quiet || Body.Downed || !TideKit.Hostile(Body) || registered.Count == 0) return;
            Map map = Body.Map;
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p == Body || p.Dead || p.Downed || p.TryGetComp<TideEntity>() != null || !p.HostileTo(Body)) continue;
                if (!p.Position.InHorDistOf(Body.Position, Mathf.Max(props.hullWidth, props.hullHeight) * 0.5f + 2f)) continue;
                if (DistanceTo(p.Position) > 1.6f) continue;
                nextLash = now + props.lashEvery;
                TideKit.Hurt(p, props.lash * Rand.Range(0.8f, 1.2f), Body, DamageDefOf.Blunt);
                if (!p.Dead && p.Spawned)
                {
                    TideKit.Stun(p, 50, Body);
                    IntVec3 away = p.Position + (p.Position - Body.Position);
                    TideKit.Drag(p, away, 2, 50);
                    if (p.Position.ShouldSpawnMotesAt(map))
                    {
                        if (TideKit.IsWater(p.Position, map)) FleckMaker.WaterSplash(p.DrawPos, map, 2.2f, 4f);
                        else FleckMaker.ThrowDustPuffThick(p.DrawPos, map, 1.8f, new Color(0.6f, 0.57f, 0.5f, 0.7f));
                    }
                }
                TideKit.Play("Pawn_Melee_BigBash_HitPawn", Body);
                return;
            }
        }

        public void Tick()
        {
            if (!Body.Spawned) return;
            Vector3 p = Body.DrawPos; p.y = 0f;
            if (!placed) { placed = true; lastPos = p; angle = props.turns ? Body.Rotation.AsAngle : 0f; }
            if (props.turns)
            {
                Vector3 d = p - lastPos;
                if (d.sqrMagnitude > 0.0004f) angle = Mathf.MoveTowardsAngle(angle, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 2.5f);
                else if (Body.pather == null || !Body.pather.Moving) angle = Mathf.MoveTowardsAngle(angle, Body.Rotation.AsAngle, 1.5f);
            }
            lastPos = p;
            int now = Find.TickManager.TicksGame, id = Body.thingIDNumber;
            if (now - lastFoot >= 20 || now < lastFoot || (registered.Count == 0 && pose.square != 1)) { lastFoot = now; Footprint(); }     // elapsed, not exact multiples (see LongBody)
            if (now - lastLashCheck >= 20 || now < lastLashCheck) { lastLashCheck = now; Lash(); }
        }

        // ---- drawing
        static Material[] Mats(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            Material[] m;
            if (mats.TryGetValue(path, out m)) return m;
            m = new Material[Steps];
            for (int i = 0; i < Steps; i++) m[i] = MaterialPool.MatFrom(path, ShaderDatabase.Transparent, new Color(1f, 1f, 1f, (i + 1) / (float)Steps));
            mats[path] = m;
            return m;
        }

        static void Quad(string path, float alpha, Vector3 centre, Quaternion q, float w, float h, float y)
        {
            Material[] set = Mats(path);
            if (set == null) return;
            int i = Mathf.Clamp(Mathf.RoundToInt(alpha * Steps) - 1, -1, Steps - 1);
            if (i < 0) return;
            centre.y = y;
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(centre, q, new Vector3(w, 1f, h)), set[i], 0);
        }

        void DrawAt(Vector3 centre, float scale, Quaternion q, float y, bool withLine)
        {
            Pose();
            float real = Time.realtimeSinceStartup, dt = Mathf.Min(Mathf.Max(0f, real - lastReal), 0.1f);
            lastReal = real;
            shownOpen = shownOpen < 0f ? pose.open : Mathf.MoveTowards(shownOpen, pose.open, dt * 0.9f);
            float s = scale * pose.scale;
            string basePic = props.tex;
            if (props.variants != null && props.variants.Count > 0) basePic = props.variants[Mathf.Clamp(pose.variant, 0, props.variants.Count - 1)];
            if (withLine && pose.line && props.lineTex != null)
            {
                Vector3 to = pose.lineTo - centre; to.y = 0f;
                float len = to.magnitude;
                if (len > 1.5f)
                {
                    Vector3 d = to / len;
                    Quaternion lq = Quaternion.LookRotation(-d, Vector3.up);          // the top of the line's picture is at the coil
                    Quad(props.lineTex, 1f, centre + d * len * 0.5f, lq, 0.6f, len, y - 0.004f);
                    if (props.leadTex != null) Quad(props.leadTex, 1f, centre + d * (len + 0.55f), lq, 1f, 1.8f, y - 0.003f);
                }
            }
            // what its behaviour draws with it (tentacles under the bell): first, so the body lies over their roots
            try { comp.Behaviour.DrawBigExtra(centre, s, y, !withLine, heldFit); } catch (Exception) { }
            if (props.texOpen == null || shownOpen < 0.995f)
            {
                if (props.swim != null) DrawSwim(basePic, centre, q, props.width * s, props.height * s, y);
                else Quad(basePic, 1f, centre, q, props.width * s, props.height * s, y);
            }
            if (props.texOpen != null && shownOpen > 0.01f) Quad(props.texOpen, shownOpen, centre, q, props.width * s, props.height * s, y + 0.0006f);
        }


        // ---- a body that moves in its picture (BigSwimProps)
        const int SwimRows = 40, SwimCols = 7;
        static int[] swimTris;
        static Color32[] swimWhite;
        Mesh swimMesh;
        Vector3[] swimV;
        Vector2[] swimUv;
        float swimPhase, swimGo = 0.3f, swimReal;

        static float Ease(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3f - 2f * t); }

        static void SwimShared()
        {
            if (swimTris != null) return;
            swimTris = new int[(SwimRows - 1) * (SwimCols - 1) * 6];
            int k = 0;
            for (int r = 0; r < SwimRows - 1; r++)
                for (int c = 0; c < SwimCols - 1; c++)
                {
                    int a = r * SwimCols + c, b = a + SwimCols;
                    swimTris[k++] = a; swimTris[k++] = b; swimTris[k++] = a + 1;
                    swimTris[k++] = a + 1; swimTris[k++] = b; swimTris[k++] = b + 1;
                }
            swimWhite = new Color32[SwimRows * SwimCols];
            for (int i = 0; i < swimWhite.Length; i++) swimWhite[i] = new Color32(255, 255, 255, 255);
        }

        void DrawSwim(string path, Vector3 centre, Quaternion q, float w, float h, float y)
        {
            Material[] set = Mats(path);
            if (set == null) return;
            BigSwimProps sp = props.swim;
            SwimShared();
            if (swimMesh == null)
            {
                swimMesh = new Mesh();
                swimMesh.MarkDynamic();
                swimV = new Vector3[SwimRows * SwimCols];
                swimUv = new Vector2[SwimRows * SwimCols];
            }
            // Its own time: it stops with the game, and it works harder while it swims.
            float real = Time.realtimeSinceStartup, dt = Mathf.Clamp(real - swimReal, 0f, 0.1f);
            swimReal = real;
            float rate = Find.TickManager.Paused ? 0f : Mathf.Min(3f, Find.TickManager.TickRateMultiplier);
            bool moving = Body.Spawned && !Body.Downed && Body.pather != null && Body.pather.Moving;
            float want = Body.Downed ? 0.06f : moving ? 1f : 0.3f;
            swimGo = Mathf.MoveTowards(swimGo, want, dt * rate * 1.4f);
            swimPhase += dt * rate * (2.2f + 4.6f * swimGo);
            if (swimPhase > 6283.2f) swimPhase -= 6283.2f;
            float go = 0.35f + 0.65f * swimGo;

            float l = Mathf.Clamp(sp.legs, 0.02f, 0.45f);
            for (int r = 0; r < SwimRows; r++)
            {
                float s = r / (float)(SwimRows - 1);                 // 0 at the head, 1 at the tail
                float z = (0.5f - s) * h;
                // the body: a wave running down it, wider toward the tail; the head answers it a little
                float swing = sp.sway * go * (Ease(sp.swayFrom, 1f, s) * Mathf.Sin(swimPhase - s * 3.2f) - 0.12f * (1f - Ease(0f, sp.swayFrom, s)) * Mathf.Sin(swimPhase));
                // the legs: each beats a little after the one in front of it
                float inLegs = Ease(sp.legsFrom - 0.04f, sp.legsFrom + 0.04f, s) * (1f - Ease(sp.legsTo - 0.04f, sp.legsTo + 0.04f, s));
                float beat = Mathf.Sin(swimPhase * 1.6f - s * 9f), tuck = 0.5f + 0.5f * Mathf.Cos(swimPhase * 1.6f - s * 9f);
                float fan = Ease(0.86f, 0.96f, s) * (0.5f + 0.5f * Mathf.Sin(swimPhase * 0.9f));     // the tail fan opens and shuts
                float feel = 1f - Ease(0f, 0.1f, s);
                float breath = 1f + 0.012f * Mathf.Sin(swimPhase * 0.5f);
                for (int c = 0; c < SwimCols; c++)
                {
                    float u, tip;
                    switch (c)
                    {
                        case 0: u = 0f; tip = 1f; break;
                        case 1: u = l * 0.5f; tip = 0.5f; break;
                        case 2: u = l; tip = 0f; break;
                        case 3: u = 0.5f; tip = 0f; break;
                        case 4: u = 1f - l; tip = 0f; break;
                        case 5: u = 1f - l * 0.5f; tip = 0.5f; break;
                        default: u = 1f; tip = 1f; break;
                    }
                    float side = u < 0.5f ? -1f : 1f;
                    float x = (u - 0.5f) * w * (tip > 0f ? 1f : breath);
                    float dx = swing, dz = 0f;
                    if (tip > 0f)
                    {
                        dz += sp.paddle * go * tip * inLegs * beat;
                        dx -= side * 0.35f * sp.paddle * go * tip * inLegs * tuck;       // drawn in on the back stroke
                        dx += side * 0.14f * tip * fan;
                    }
                    if (feel > 0f) dx += sp.feelers * feel * Mathf.Sin(swimPhase * 2.3f + u * 6f) * (c == 3 ? 0.3f : 1f);
                    Vector3 p = centre + q * new Vector3(x + dx, 0f, z + dz);
                    p.y = y;
                    int i = r * SwimCols + c;
                    swimV[i] = p;
                    swimUv[i] = new Vector2(u, 1f - s);
                }
            }
            swimMesh.Clear();
            swimMesh.vertices = swimV;
            swimMesh.uv = swimUv;
            swimMesh.colors32 = swimWhite;
            swimMesh.triangles = swimTris;
            swimMesh.RecalculateBounds();
            Graphics.DrawMesh(swimMesh, Matrix4x4.identity, set[Steps - 1], 0);

            // the water it disturbs: rings round its middle, and behind its tail while it swims
            if (sp.wake > 0f && heldFit <= 0f && Body.Spawned && TideKit.IsWater(Body.Position, Body.Map))
            {
                float t = Find.TickManager.TicksGame / 60f + (Body.thingIDNumber % 7);
                float size = Mathf.Max(props.hullWidth, 1f) * sp.wake * (w / Mathf.Max(0.1f, props.width));
                TideLife.Rings(centre, size * 1.25f, t, 0.5f);
                if (swimGo > 0.45f) TideLife.Rings(centre + q * new Vector3(0f, 0f, -h * 0.46f), size, t * 1.7f, 0.7f * swimGo);
            }
        }

        float heldFit;                      // while drawing it held: the side of the platform, cells (0 = loose)

        public void Draw()
        {
            if (!Body.Spawned || Body.Dead) return;
            Vector3 c = Body.DrawPos; c.y = 0f;
            if (!placed) { placed = true; lastPos = c; angle = props.turns ? Body.Rotation.AsAngle : 0f; }
            heldFit = 0f;
            DrawAt(c + SquareShift(Pose().square), 1f, Rotation, AltitudeLayer.LayingPawn.AltitudeFor() + 0.02f, true);
        }

        public bool HeldOnAny { get { return props.heldOnAny; } }

        // Held on an ordinary holding platform (only those that fit one: heldOnAny): what it covers is made to fit
        // the platform; whatever its picture has beyond that (a fringe, claws) hangs over the edge.
        public void DrawHeldSmall(Vector3 centre, float side)
        {
            centre.y = 0f;
            Pose();
            float hull = pose.square > 0 ? pose.square : Mathf.Max(props.hullWidth, props.hullHeight) * pose.scale;
            heldFit = side;
            DrawAt(centre, hull > side ? side / hull : 1f, Quaternion.identity, AltitudeLayer.LayingPawn.AltitudeFor() + 0.02f, false);
            heldFit = 0f;
        }

        // Held on a great holding vault: all of it, made to fit the platform.
        public void DrawHeld(Vector3 centre, float fit)
        {
            centre.y = 0f;
            float big = Mathf.Max(props.width, props.height);
            heldFit = 7f;
            DrawAt(centre, big > fit ? fit / big : 1f, Quaternion.identity, AltitudeLayer.LayingPawn.AltitudeFor() + 0.02f, false);
            heldFit = 0f;
        }
    }
}
