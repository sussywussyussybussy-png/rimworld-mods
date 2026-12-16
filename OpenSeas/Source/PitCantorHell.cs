// THE CANTOR'S HYMN: A BULLET HELL (15 Dec; the user: "complete attack overhaul for the castor so it feels more like a
// bullet hell with the castor not attacking by itself and rather only flailing about").
// The Cantor strikes at nobody. It thrashes about the choir (Cantor.Flail), and the choir sings for it: the notes of
// its hymn fill the floor as shots, slow enough to be walked through the gaps of, and every one that touches a diver
// hurts a little and makes them flinch. Where they come from:
//  - THE ORGAN plays on by itself: spirals turning out from the bone organ, two arms, then three, then four.
//  - THE GHOSTS in the stalls sing at whoever is nearest: short aimed streams of pale notes (step aside of the line).
//  - ITS PIPES shriek as it thrashes: little rings out of the pipes down its back (CantorBody.segPos).
//  - THE CHORD: flowers of notes out of its skull, ring after ring, each turned half a step (the gaps move).
//  - THE HYMN (enraged): walls of notes sweeping across the choir, each with one gap in it.
//  - THE BONES (enraged): a ring of bone splinters round a diver, closing in, with two gaps in it.
//  - THE LAST HYMN (its last stand): everything at once, the organ in four arms.
// Shots are harmless while they fade in and while a wall waits to move (the telegraph), then hurt: blunt 3-6 (bone:
// stab 3-6, ghosts chill), a flinch of a fifth of a second; a diver hit is safe for HitGrace ticks. Hit it anywhere on
// its body: it never hits back, the hymn does.
// Shots are not saved (a load clears the floor). ErrorOnce 81241811 (the hymn), 81241812 (drawing it). C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class CantorHell : MapComponent
    {
        public const int Note = 0, Ghost = 1, Bone = 2, Big = 3;
        public const int HitGrace = 25, FadeIn = 8, MaxShots = 700;
        static readonly float[] Radius = { 0.3f, 0.26f, 0.22f, 0.46f };
        static readonly Color[] Tint = { new Color(0.72f, 0.45f, 1f), new Color(0.6f, 0.82f, 1f), new Color(0.95f, 0.88f, 0.72f), new Color(0.85f, 0.35f, 1f) };

        class Shot { public Vector3 p, v; public float spin, acc; public int born, go, end; public int kind; }
        class Emitter { public int next, every, left, k; public Action<int> fire; }

        readonly List<Shot> shots = new List<Shot>();
        readonly List<Emitter> emitters = new List<Emitter>();
        readonly Dictionary<int, int> safeUntil = new Dictionary<int, int>();
        int nextPattern = -1, lastPhase;
        static readonly Dictionary<int, CantorHell> byMap = new Dictionary<int, CantorHell>();

        public CantorHell(Map map) : base(map) { }

        public static CantorHell For(Map map)
        {
            if (map == null) return null;
            CantorHell h;
            if (byMap.TryGetValue(map.uniqueID, out h) && h.map == map) return h;
            h = map.GetComponent<CantorHell>();
            if (h != null) byMap[map.uniqueID] = h;
            return h;
        }

        public void Clear() { shots.Clear(); emitters.Clear(); nextPattern = -1; lastPhase = 0; }

        // a shot from at, toward the angle (degrees, flat), at speed cells a tick; wait = ticks it holds still (harmless)
        public void Fire(Vector3 at, float angle, float speed, int kind, int wait, float spin, float acc, int live)
        {
            if (shots.Count >= MaxShots) return;
            int now = Find.TickManager.TicksGame;
            Shot s = new Shot();
            s.p = at; s.p.y = 0f;
            s.v = Vector3Utility.FromAngleFlat(angle) * speed;
            s.spin = spin; s.acc = acc; s.kind = kind;
            s.born = now; s.go = now + wait; s.end = now + wait + live;
            shots.Add(s);
        }

        void Every(int every, int times, int delay, Action<int> fire)
        {
            Emitter e = new Emitter();
            e.next = Find.TickManager.TicksGame + delay; e.every = every; e.left = times; e.fire = fire;
            emitters.Add(e);
        }

        public override void MapComponentTick()
        {
            if (shots.Count == 0 && emitters.Count == 0 && nextPattern < 0 && Cantor.HeadOn(map) == null) return;
            try { Tick(Find.TickManager.TicksGame); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Cantor's hymn: " + e, 81241811); Clear(); }
        }

        void Tick(int now)
        {
            Pawn head = Cantor.HeadOn(map);
            PitLeviathanRecord r = PitLeviathans.Rec(Cantor.Key_);
            if (head == null || r == null || r.state != PitLeviathanRecord.Here)
            {
                // it is gone: the notes fade out where they are
                emitters.Clear(); nextPattern = -1; lastPhase = 0;
                for (int i = shots.Count - 1; i >= 0; i--) if (shots[i].end > now + 30) shots[i].end = now + 30;
                Move(now, null);
                return;
            }
            Direct(head, r, now);
            for (int i = emitters.Count - 1; i >= 0; i--)
            {
                Emitter e = emitters[i];
                if (now < e.next) continue;
                e.fire(e.k++);
                e.next = now + e.every;
                if (--e.left <= 0) emitters.RemoveAt(i);
            }
            Move(now, head);
        }

        // ---------------------------------------------------------------- the conductor: what it sings, and when
        void Direct(Pawn head, PitLeviathanRecord r, int now)
        {
            int phase = Mathf.Max(1, r.phase);
            if (nextPattern < 0) { nextPattern = now + 150; lastPhase = phase; return; }
            if (phase > lastPhase)
            {
                lastPhase = phase;
                if (phase >= 3) { LastHymn(head); nextPattern = now + 420; return; }
                Organ(4, 220, 13f); Flower(head, 30, 3); nextPattern = now + 300;
                return;
            }
            if (now < nextPattern || emitters.Count > (phase >= 3 ? 4 : phase >= 2 ? 3 : 2)) return;
            List<Pawn> ds = Divers();
            if (ds.Count == 0) { nextPattern = now + 60; return; }
            Pawn t = ds.RandomElement();
            int pick = Rand.Range(0, phase >= 2 ? 7 : 4);
            switch (pick)
            {
                case 0: Organ(phase + 1, 160 + 30 * phase, Rand.Bool ? 11f : -11f); break;
                case 1: Choir(ds, phase >= 2 ? 8 : 5); break;
                case 2: Pipes(phase >= 2 ? 10 : 6); break;
                case 3: Flower(head, phase >= 2 ? 28 : 20, phase >= 2 ? 4 : 3); break;
                case 4: Hymn(t); break;
                case 5: Bones(t, phase >= 3 ? 26 : 22); break;
                default: Organ(2, 140, 9f); Choir(ds, 5); break;
            }
            if (phase >= 3 && Rand.Chance(0.5f)) Pipes(8);
            nextPattern = now + (phase >= 3 ? 110 : phase >= 2 ? 170 : 250) + Rand.Range(0, 60);
        }

        List<Pawn> Divers()
        {
            List<Pawn> got = new List<Pawn>();
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++) if (!ours[i].Dead && !ours[i].Downed) got.Add(ours[i]);
            return got;
        }

        Vector3 OrganAt(Pawn head)
        {
            ThingDef od = DefDatabase<ThingDef>.GetNamedSilentFail(Cantor.OrganDef);
            if (od != null)
            {
                List<Thing> os = map.listerThings.ThingsOfDef(od);
                if (os.Count > 0) return os[0].DrawPos;
            }
            return head.DrawPos;
        }

        static void Say(Map map, Vector3 at, string what, int kind)
        {
            MoteMaker.ThrowText(at + new Vector3(0f, 0f, 1.4f), map, what, Tint[kind], 3f);
        }

        // THE ORGAN: arms of notes turning out of the bone organ
        void Organ(int arms, int ticks, float turn)
        {
            Pawn head = Cantor.HeadOn(map);
            if (head == null) return;
            Vector3 o = OrganAt(head);
            float a0 = Rand.Range(0f, 360f);
            Say(map, o, "*the organ plays on by itself*", Note);
            Every(5, ticks / 5, 20, delegate(int k)
            {
                for (int a = 0; a < arms; a++) Fire(o, a0 + k * turn + a * 360f / arms, 0.075f, Note, 0, 0f, 0f, 700);
            });
        }

        // THE GHOSTS: short streams of pale notes, each from a ghost at the diver nearest it
        void Choir(List<Pawn> ds, int most)
        {
            CantorBody b = CantorBody.For(map);
            if (b == null) return;
            List<Thing> gs = new List<Thing>(b.Ghosts());
            gs.Shuffle();
            int n = 0;
            for (int i = 0; i < gs.Count && n < most; i++)
            {
                Thing g = gs[i];
                if (!g.Spawned) continue;
                Pawn t = null; float best = 22f * 22f;
                for (int k = 0; k < ds.Count; k++) { float d = (ds[k].DrawPos - g.DrawPos).sqrMagnitude; if (d < best && d > 4f) { best = d; t = ds[k]; } }
                if (t == null) continue;
                Vector3 from = g.DrawPos, aim = t.DrawPos;
                float ang = (aim - from).AngleFlat();
                Say(map, from, "*it sings*", Ghost);
                Every(7, 5, 45 + n * 9, delegate(int k) { Fire(from, ang, 0.11f, Ghost, 0, 0f, 0f, 400); });
                n++;
            }
        }

        // ITS PIPES: little rings shaken out of the pipes down its back as it thrashes
        void Pipes(int rings)
        {
            CantorBody b = CantorBody.For(map);
            if (b == null || b.segPos.Count < 4) return;
            List<Vector3> at = new List<Vector3>();
            for (int k = 1; k < b.segPos.Count - 3; k += 2) at.Add(b.segPos[k]);
            at.Shuffle();
            Pawn head = Cantor.HeadOn(map);
            if (head != null) Say(map, head.DrawPos, "*its pipes shriek*", Big);
            for (int i = 0; i < rings && i < at.Count; i++)
            {
                Vector3 c = at[i];
                float a0 = Rand.Range(0f, 360f);
                Every(1, 1, 15 + i * 8, delegate(int k)
                {
                    for (int j = 0; j < 8; j++) Fire(c, a0 + j * 45f, 0.07f, Note, 0, 0f, 0f, 600);
                });
            }
        }

        // THE CHORD: rings of notes out of its skull, each turned half a step from the last
        void Flower(Pawn head, int n, int rings)
        {
            float a0 = Rand.Range(0f, 360f);
            Say(map, head.DrawPos, "*a chord*", Big);
            Every(26, rings, 20, delegate(int k)
            {
                Pawn h = Cantor.HeadOn(map);
                if (h == null) return;
                Vector3 c = h.DrawPos;
                for (int j = 0; j < n; j++) Fire(c, a0 + (j + (k % 2) * 0.5f) * 360f / n, 0.065f + 0.008f * k, k == 0 ? Big : Note, 0, 0f, 0f, 700);
            });
        }

        // THE HYMN: walls of notes sweeping across the choir, each with one gap, near the diver it was meant for
        void Hymn(Pawn t)
        {
            Vector3 c = t.DrawPos;
            float a = Rand.Range(0, 8) * 45f;
            Say(map, c, "*the hymn*", Note);
            for (int w = 0; w < 2; w++)
            {
                float dirA = a + w * 90f;
                Vector3 dir = Vector3Utility.FromAngleFlat(dirA), side = Vector3Utility.FromAngleFlat(dirA + 90f);
                Vector3 start = c - dir * 16f;
                float gap = Rand.Range(-5f, 5f);
                int wait = 60 + w * 110;
                for (float x = -18f; x <= 18f; x += 0.95f)
                {
                    if (Mathf.Abs(x - gap) < 1.7f) continue;
                    Vector3 p = start + side * x;
                    if (!p.ToIntVec3().InBounds(map)) continue;
                    Fire(p, dirA, 0.06f, x % 3f < 1f ? Big : Note, wait, 0f, 0f, 600);
                }
            }
        }

        // THE BONES: a ring of splinters round a diver, closing in, with two gaps
        void Bones(Pawn t, int n)
        {
            Vector3 c = t.DrawPos;
            int gapA = Rand.Range(0, n), gapB = (gapA + n / 2 + Rand.Range(-2, 3)) % n;
            Say(map, c, "*bones*", Bone);
            for (int j = 0; j < n; j++)
            {
                if (j == gapA || j == gapB || j == (gapA + 1) % n || j == (gapB + 1) % n) continue;
                float ang = j * 360f / n;
                Vector3 p = c + Vector3Utility.FromAngleFlat(ang) * 10f;
                Fire(p, ang + 180f, 0.045f, Bone, 45, 0f, 0f, 330);
            }
        }

        // THE LAST HYMN: the organ in four arms both ways, a chord, and the walls
        void LastHymn(Pawn head)
        {
            Organ(4, 300, 9f);
            Organ(3, 300, -13f);
            Flower(head, 32, 4);
            List<Pawn> ds = Divers();
            if (ds.Count > 0) Hymn(ds.RandomElement());
            Messages.Message("The Cantor is making its last stand, and the whole choir sings with it: the organ in every voice, the ghosts, the walls of the hymn. Look for the gaps.", new LookTargets(head), MessageTypeDefOf.ThreatBig, false);
        }

        // ---------------------------------------------------------------- the notes move, and hurt
        void Move(int now, Pawn by)
        {
            List<Pawn> ds = by == null ? null : Divers();
            for (int i = shots.Count - 1; i >= 0; i--)
            {
                Shot s = shots[i];
                if (now >= s.end) { shots.RemoveAt(i); continue; }
                if (now < s.go) continue;
                if (s.spin != 0f) s.v = Quaternion.AngleAxis(s.spin, Vector3.up) * s.v;
                if (s.acc != 0f) s.v *= 1f + s.acc;
                s.p += s.v;
                IntVec3 c = s.p.ToIntVec3();
                if (!c.InBounds(map)) { shots.RemoveAt(i); continue; }
                if (ds == null || now < s.born + FadeIn) continue;
                float rr = Radius[s.kind] + 0.32f;
                for (int k = 0; k < ds.Count; k++)
                {
                    Pawn v = ds[k];
                    Vector3 d = v.DrawPos - s.p; d.y = 0f;
                    if (d.sqrMagnitude > rr * rr) continue;
                    int safe;
                    if (safeUntil.TryGetValue(v.thingIDNumber, out safe) && now < safe) continue;
                    safeUntil[v.thingIDNumber] = now + HitGrace;
                    DamageDef how = s.kind == Bone ? DamageDefOf.Stab : DamageDefOf.Blunt;
                    bool tuned = Cantor.InTune(v);           // whoever drank its broth is in tune with the hymn: it hurts them half as much, and never stops them
                    int lo = s.kind == Big ? 5 : 3, hi = s.kind == Big ? 9 : 6;
                    if (tuned) { lo = Mathf.Max(1, lo / 2); hi = Mathf.Max(2, hi / 2); }
                    GrottoBull.Knock(v, by, how, lo, hi, tuned ? 0 : 12, s.kind == Ghost && !tuned ? 0.04f : 0f);
                    FleckMaker.ThrowDustPuffThick(s.p, map, 0.8f, Tint[s.kind]);
                    shots.RemoveAt(i);
                    break;
                }
            }
        }

        // ---------------------------------------------------------------- drawn every frame
        static Material[][] glow, core;
        const int Steps = 4;

        static void Ensure()
        {
            if (glow != null) return;
            glow = new Material[4][]; core = new Material[4][];
            string[] tex = { "CantorShotNote", "CantorShotGhost", "CantorShotBone", "CantorShotNote" };
            Texture2D g = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/Cantor/CantorGlow", false);
            for (int k = 0; k < 4; k++)
            {
                glow[k] = new Material[Steps]; core[k] = new Material[Steps];
                Texture2D t = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/Cantor/" + tex[k], false);
                for (int a = 0; a < Steps; a++)
                {
                    float al = (a + 1) / (float)Steps;
                    Color c = Tint[k]; c.a = al * 0.85f;
                    glow[k][a] = g == null ? null : MaterialPool.MatFrom(new MaterialRequest(g, ShaderDatabase.MoteGlow, c));
                    core[k][a] = t == null ? null : MaterialPool.MatFrom(new MaterialRequest(t, ShaderDatabase.Transparent, new Color(1f, 1f, 1f, al)));
                }
            }
        }

        public override void MapComponentUpdate()
        {
            if (shots.Count == 0 || map != Find.CurrentMap) return;
            try
            {
                Ensure();
                int now = Find.TickManager.TicksGame;
                float y = AltitudeLayer.MoteOverhead.AltitudeFor() - 0.1f;
                for (int i = 0; i < shots.Count; i++)
                {
                    Shot s = shots[i];
                    float al = Mathf.Clamp01((now - s.born + 1) / (float)FadeIn);
                    if (now < s.go) al = Mathf.Min(al, 0.4f + 0.2f * Mathf.Sin(now * 0.3f));     // waiting: a faint warning
                    if (now > s.end - 20) al = Mathf.Min(al, (s.end - now) / 20f);
                    int a = Mathf.Clamp(Mathf.CeilToInt(al * Steps) - 1, 0, Steps - 1);
                    float r = Radius[s.kind];
                    Vector3 p = s.p; p.y = y;
                    Material g = glow[s.kind][a], c = core[s.kind][a];
                    if (g != null) Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(p, Quaternion.identity, Vector3.one * r * 5f), g, 0);
                    p.y += 0.01f;
                    Quaternion q = s.kind == Bone && s.v.sqrMagnitude > 0.000001f ? Quaternion.AngleAxis(s.v.AngleFlat(), Vector3.up) : Quaternion.identity;
                    Vector3 size = s.kind == Bone ? new Vector3(r * 2.2f, 1f, r * 5f) : Vector3.one * r * 2.6f;
                    if (c != null) Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(p, q, size), c, 0);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the Cantor's hymn: " + e, 81241812); }
        }
    }
}
