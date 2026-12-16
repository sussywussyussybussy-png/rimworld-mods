// THE CANTOR'S MUSIC (the user, 15 Dec: "Ghosts should appear AS the organ is being played ... it should actually play
// music that overrides whatever is currently playing. Then the boss itself is to have the same tone play throughout
// its fight in a more dramatized way"). Made in the game, no files, like the cesspit's own music (PitMusic), and it
// takes over from whatever is playing: the cesspit's soundtrack sinks out (PitMusic.Want) and the game's own music is
// held off.
//
// One tune, in D minor, eight bars, that keeps coming back to the one note the choir hums (D):
//  - THE NOTE (while the bone organ is played, and on until the Cantor rises): a slow organ chorale, 60 a minute,
//    over a pedal on the one note, in a great echoing hall. Under it the choir's ghosts sing with it, an "ooh" on
//    the chords, louder as more of them sit down in the stalls (CantorBody.GhostFrac), and full while the hum has
//    taken the note up and the Cantor is coming.
//  - THE ANTHEM (while the Cantor is up and fighting on the layer in view): the same tune, sixteen bars at 92 a
//    minute: the pedal hammering the note in eighths, kettle drums, a tolling bell every other bar, the organ full,
//    and the choir singing the tune an octave up the second time round on "aah".
//    ANGRY (Enraged): a layer laid in time over it (the same length, played in step): a descant an octave above, the
//    drums in sixteenths, and a brass-like swell on every chord.
// When it sinks back, flees or dies, the music sinks with it. Each piece is rendered once, on a thread of its own, as
// soon as the bone choir is the layer in view, so it is ready when the organ is played.
// ErrorOnce 81241801. C# 5.
using System;
using System.Collections.Generic;
using System.Threading;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class CantorMusic
    {
        const int Rate = 22050;
        const int OrganBase = 0, OrganChoir = 1, FightBase = 2, FightRage = 3, Count = 4;
        static readonly AudioClip[] clips = new AudioClip[Count];
        static readonly AudioSource[] src = new AudioSource[Count];
        static readonly float[] vol = new float[Count];
        static GameObject obj;
        static Job job;
        static bool failed;
        static int mode;                 // 0 none, 1 the note (organ), 2 the anthem (fight)
        static float choirWant, look, nextSilence;
        static bool rage;

        // true while the Cantor's music has the floor: the cesspit's soundtrack stays out of the way (PitMusic.Want)
        public static bool Holding { get { return mode != 0; } }

        class Job
        {
            public float[][] data = new float[Count][];
            public int[] frames = new int[Count];
            public volatile bool done;
        }

        public static void Patch(Harmony h, List<string> notes)
        {
            h.Patch(AccessTools.Method(typeof(Root), "Update"), null, new HarmonyMethod(typeof(CantorMusic), "Root_Update_Post"));
            notes.Add("the Cantor: the organ's note and its anthem");
        }

        static void Root_Update_Post()
        {
            try { Update(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Cantor's music: " + e, 81241801); }
        }

        // what should be playing on the layer in view, looked at twice a second
        static void Look()
        {
            mode = 0; choirWant = 0f; rage = false;
            if (Current.ProgramState != ProgramState.Playing || Current.Game == null || RimWorld.Planet.WorldRendererUtility.WorldRendered) return;
            Map m = Find.CurrentMap;
            if (m == null) return;
            PitLeviathanRecord r = PitLeviathans.Rec(Cantor.Key_);
            if (r == null || r.slain > 0) return;
            if (r.state == PitLeviathanRecord.Here && r.pawn != null && r.pawn.Spawned && !r.pawn.Dead && r.pawn.Map == m)
            {
                mode = 2;
                rage = PitLeviathan.Enraged(r);
                return;
            }
            CantorBody b = CantorBody.For(m);
            if (b == null) return;
            if (b.Playing) { mode = 1; choirWant = b.GhostFrac; return; }
            if (r.state == PitLeviathanRecord.Omen && Cantor.InChoir(m)) { mode = 1; choirWant = 1f; }
        }

        // the bone choir is in view: render ahead, so the music is there the moment the organ sounds
        static bool Wanted()
        {
            if (Current.ProgramState != ProgramState.Playing) return false;
            Map m = Find.CurrentMap;
            if (m == null || !Cantor.InChoir(m)) return false;
            PitLeviathanRecord r = PitLeviathans.Rec(Cantor.Key_);
            return r != null && r.slain == 0;
        }

        static void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            float now = Time.realtimeSinceStartup;
            if (now >= look)
            {
                look = now + 0.5f;
                Look();
                if (clips[0] == null && job == null && !failed && (mode != 0 || Wanted())) Begin();
            }
            if (job != null && job.done)
            {
                Job d = job; job = null;
                if (d.data[0] == null) failed = true;
                else
                    for (int i = 0; i < Count; i++)
                    {
                        clips[i] = AudioClip.Create("OS_CantorMusic_" + i, d.frames[i], 2, Rate, false);
                        clips[i].SetData(d.data[i], 0);
                        d.data[i] = null;
                    }
            }
            if (clips[0] == null) { if (obj != null) for (int i = 0; i < Count; i++) src[i].volume = 0f; return; }
            Ensure();
            float[] want = new float[Count];
            if (mode == 1) { want[OrganBase] = 1f; want[OrganChoir] = Mathf.Clamp01(0.15f + 0.85f * choirWant); }
            if (mode == 2) { want[FightBase] = 1f; want[FightRage] = rage ? 1f : 0f; }
            // the organ's note goes out slowly as the anthem comes in; a layer coming in starts in step with its base
            for (int i = 0; i < Count; i++)
            {
                float rateUp = i == FightBase ? 1f / 1.5f : i == FightRage ? 1f / 2.5f : i == OrganChoir ? 1f / 1.5f : 1f / 1.2f;
                float rateDown = mode == 0 ? 1f / 4f : i == OrganBase || i == OrganChoir ? 1f / 3f : 1f / 1.5f;
                vol[i] = Mathf.MoveTowards(vol[i], want[i], dt * (want[i] > vol[i] ? rateUp : rateDown));
                AudioSource s = src[i];
                if (vol[i] > 0f && !s.isPlaying)
                {
                    s.clip = clips[i];
                    int pair = i == OrganChoir ? OrganBase : i == FightRage ? FightBase : -1;
                    s.time = pair >= 0 && src[pair].isPlaying ? src[pair].time % clips[i].length : 0f;
                    s.Play();
                }
                else if (vol[i] <= 0f && s.isPlaying) s.Stop();
                s.volume = Prefs.VolumeMusic * Prefs.VolumeMaster * 0.85f * vol[i];
            }
            // keep the layers in step with their bases
            Sync(OrganChoir, OrganBase); Sync(FightRage, FightBase);
            if (mode != 0 && now >= nextSilence && Find.MusicManagerPlay != null)
            {
                nextSilence = now + 8f;
                Find.MusicManagerPlay.ForceFadeoutAndSilenceFor(10f, 1f, true);
            }
        }

        static void Sync(int layer, int on)
        {
            if (!src[layer].isPlaying || !src[on].isPlaying) return;
            float a = src[layer].time, b = src[on].time;
            if (Math.Abs(a - b) > 0.06f && Math.Abs(a - b) < clips[on].length - 0.06f) src[layer].time = b % clips[layer].length;
        }

        static void Ensure()
        {
            if (obj != null) return;
            obj = new GameObject("OS_CantorMusic");
            UnityEngine.Object.DontDestroyOnLoad(obj);
            for (int i = 0; i < Count; i++)
            {
                AudioSource s = obj.AddComponent<AudioSource>();
                s.loop = true; s.playOnAwake = false; s.spatialBlend = 0f;
                s.ignoreListenerVolume = true; s.ignoreListenerPause = true; s.priority = 8; s.volume = 0f;
                src[i] = s;
            }
        }

        static void Begin()
        {
            Job j = new Job();
            job = j;
            var t = new Thread(delegate()
            {
                try { Render(j); }
                catch (Exception) { j.data[0] = null; }
                j.done = true;
            });
            t.IsBackground = true;
            t.Start();
        }

        // ------------------------------------------------------------------ the tune
        // D minor, eight bars of four beats: the chords (root, third, fifth, and a seventh or -1) and the tune (midi, beats)
        static readonly int[][] chords =
        {
            new[] { 50, 53, 57, -1 },   // Dm
            new[] { 46, 50, 53, -1 },   // Bb
            new[] { 43, 46, 50, -1 },   // Gm
            new[] { 45, 49, 52, -1 },   // A
            new[] { 50, 53, 57, -1 },   // Dm
            new[] { 41, 45, 48, -1 },   // F
            new[] { 43, 46, 50, -1 },   // Gm
            new[] { 45, 49, 52, 55 },   // A7
        };
        static readonly int[][] tune =
        {
            new[] { 74, 2, 69, 1, 74, 1 },
            new[] { 77, 1, 76, 1, 74, 1, 70, 1 },
            new[] { 70, 2, 74, 1, 79, 1 },
            new[] { 76, 2, 73, 2 },
            new[] { 74, 1, 77, 1, 81, 2 },
            new[] { 77, 2, 72, 1, 77, 1 },
            new[] { 79, 1, 77, 1, 76, 1, 74, 1 },
            new[] { 73, 3, 76, 1 },
        };

        const int TableN = 4096;
        static readonly float[] table = MakeTable();
        static float[] MakeTable() { var t = new float[TableN]; for (int i = 0; i < TableN; i++) t[i] = (float)Math.Sin(2.0 * Math.PI * i / TableN); return t; }
        static float S(double cycles) { double f = cycles - Math.Floor(cycles); return table[(int)(f * TableN) & (TableN - 1)]; }
        static double Hz(double midi) { return 440.0 * Math.Pow(2.0, (midi - 69.0) / 12.0); }

        static readonly double[] organStops = { 1.0, 0.55, 0.3, 0.32, 0.12, 0.1, 0.14, 0.05 };     // 8', 4', 2 2/3', 2', ... a principal chorus
        static readonly double[] fluteStops = { 1.0, 0.25, 0.12, 0.04 };
        static readonly double[] reedStops = { 0.8, 0.9, 0.7, 0.55, 0.42, 0.33, 0.25, 0.2, 0.15, 0.1 };

        // one organ note: pipes speak in 40 ms with a breath of wind, sound steady with a slow tremulant, and stop
        static void Organ(float[] l, float[] r, double t0, double dur, double midi, float amp, float pan, double[] stops, double trem)
        {
            int s0 = (int)(t0 * Rate), len = (int)((dur + 0.18) * Rate);
            if (s0 >= l.Length) return;
            double f = Hz(midi);
            int top = stops.Length;
            while (top > 1 && f * top > 7000) top--;
            var rnd = new System.Random((int)(midi * 977 + t0 * 131));
            float nz = 0f;
            for (int i = 0; i < len && s0 + i < l.Length; i++)
            {
                double x = i / (double)Rate;
                float env = x < 0.04 ? (float)(x / 0.04) : x > dur ? (float)Math.Max(0.0, 1.0 - (x - dur) / 0.18) : 1f;
                double tr = 1.0 + trem * Math.Sin(2 * Math.PI * 5.2 * x);
                float v = 0f;
                for (int h = 0; h < top; h++)
                {
                    double fh = f * (h + 1);
                    v += (float)stops[h] * (S(fh * x) + S(fh * 1.0012 * x + 0.3)) * 0.5f;
                }
                nz += 0.15f * ((float)rnd.NextDouble() * 2f - 1f - nz);
                float chiff = x < 0.06 ? (float)(1 - x / 0.06) * nz * 0.6f : 0f;
                v = (v * (float)tr + chiff) * env * amp;
                l[s0 + i] += v * (1f - pan); r[s0 + i] += v * (1f + pan);
            }
        }

        // a few voices singing a vowel, each with its own vibrato: "ooh" (dark) or "aah" (open)
        static void Choir(float[] l, float[] r, double t0, double dur, double midi, float amp, bool aah, int voices, int seed)
        {
            int s0 = (int)(t0 * Rate), len = (int)((dur + 0.35) * Rate);
            if (s0 >= l.Length) return;
            double[] F = aah ? new[] { 730.0, 1090.0, 2440.0 } : new[] { 320.0, 800.0, 2300.0 };
            double[] W = aah ? new[] { 1.0, 0.5, 0.18 } : new[] { 1.0, 0.25, 0.06 };
            var rnd = new System.Random(seed);
            for (int vce = 0; vce < voices; vce++)
            {
                double f = Hz(midi) * Math.Pow(2.0, (rnd.NextDouble() - 0.5) * 0.12 / 12.0);
                double vibR = 4.6 + rnd.NextDouble() * 1.2, vibP = rnd.NextDouble() * 6.28, delay = rnd.NextDouble() * 0.06;
                float pan = (float)(rnd.NextDouble() - 0.5) * 1.2f;
                int H = Math.Max(1, (int)(3200 / f));
                var amps = new double[H];
                for (int h = 0; h < H; h++)
                {
                    double fh = f * (h + 1), a = 0;
                    for (int k = 0; k < 3; k++) a += W[k] * Math.Exp(-Math.Pow((fh - F[k]) / (90 + 40 * k), 2));
                    amps[h] = a + 0.02 / (h + 1);
                }
                double ph = 0;
                int sd = s0 + (int)(delay * Rate);
                for (int i = 0; i < len && sd + i < l.Length; i++)
                {
                    double x = i / (double)Rate;
                    float env = x < 0.25 ? (float)(x / 0.25) : x > dur ? (float)Math.Max(0.0, 1.0 - (x - dur) / 0.35) : 1f;
                    double vib = 1.0 + 0.006 * Math.Min(1.0, x / 0.6) * Math.Sin(2 * Math.PI * vibR * x + vibP);
                    ph += f * vib / Rate;
                    float v = 0f;
                    for (int h = 0; h < H; h++) v += (float)amps[h] * S(ph * (h + 1));
                    v *= env * amp / voices;
                    l[sd + i] += v * (1f - pan); r[sd + i] += v * (1f + pan);
                }
            }
        }

        // a kettle drum: a tuned thud with the skin's ring and a slap of noise
        static void Timp(float[] l, float[] r, double t0, double midi, float amp, int seed)
        {
            int s0 = (int)(t0 * Rate), len = (int)(1.4 * Rate);
            if (s0 >= l.Length) return;
            double f = Hz(midi), ph = 0, ph2 = 0;
            var rnd = new System.Random(seed);
            float nz = 0f;
            for (int i = 0; i < len && s0 + i < l.Length; i++)
            {
                double x = i / (double)Rate;
                ph += f * (1 + 0.25 * Math.Exp(-x / 0.03)) / Rate;
                ph2 += f * 1.5 / Rate;
                nz += 0.3f * ((float)rnd.NextDouble() * 2f - 1f - nz);
                float v = (float)(Math.Exp(-x / 0.45) * (S(ph) + 0.35 * S(ph2) * Math.Exp(-x / 0.2)) + nz * Math.Exp(-x / 0.02) * 0.8);
                v *= amp * Mathf.Min(1f, (float)(x / 0.002));
                l[s0 + i] += v * 0.9f; r[s0 + i] += v * 1.1f;
            }
        }

        // a great bell: the strike note and its hum, and the out-of-tune partials that make a bell a bell
        static void Bell(float[] l, float[] r, double t0, double midi, float amp)
        {
            int s0 = (int)(t0 * Rate), len = (int)(5.5 * Rate);
            if (s0 >= l.Length) return;
            double f = Hz(midi);
            double[] p = { 0.5, 1.0, 1.183, 1.506, 2.0, 2.514, 2.662, 3.011 };
            double[] a = { 0.7, 1.0, 0.6, 0.45, 0.4, 0.2, 0.18, 0.12 };
            for (int i = 0; i < len && s0 + i < l.Length; i++)
            {
                double x = i / (double)Rate;
                float v = 0f;
                for (int k = 0; k < p.Length; k++) v += (float)(a[k] * Math.Exp(-x / (3.2 / (1 + k * 0.6)))) * S(f * p[k] * x);
                v *= amp * Mathf.Min(1f, (float)(x / 0.003));
                l[s0 + i] += v * 1.1f; r[s0 + i] += v * 0.9f;
            }
        }

        // a brass-like swell: a bright saw that opens up and dies back
        static void Swell(float[] l, float[] r, double t0, double dur, double midi, float amp)
        {
            int s0 = (int)(t0 * Rate), len = (int)(dur * Rate);
            double f = Hz(midi);
            int H = Math.Max(1, (int)(5000 / f));
            for (int i = 0; i < len && s0 + i < l.Length; i++)
            {
                double x = i / (double)Rate, u = x / dur;
                float env = (float)(Math.Sin(Math.PI * Math.Min(1.0, u * 1.6)) * (u < 0.62 ? 1.0 : Math.Max(0.0, 1 - (u - 0.62) / 0.38)));
                int top = 1 + (int)((H - 1) * env);
                float v = 0f;
                for (int h = 1; h <= top; h++) v += S(f * h * x + h * 0.1) / h;
                v *= env * amp;
                l[s0 + i] += v; r[s0 + i] += v;
            }
        }

        // a great stone hall: parallel combs and two allpasses, a channel each with its own lengths
        static void Hall(float[] x, double size, float wet, int seed)
        {
            int[] combs = { 1557, 1617, 1491, 1422, 1277, 1356 };
            int[] alls = { 225, 556 };
            var outp = new float[x.Length];
            for (int c = 0; c < combs.Length; c++)
            {
                int d = (int)(combs[c] * size) + seed * 23;
                var buf = new float[d];
                int k = 0; float lp = 0f;
                for (int i = 0; i < x.Length; i++)
                {
                    float y = buf[k];
                    lp = y * 0.6f + lp * 0.4f;
                    buf[k] = x[i] + lp * 0.86f;
                    outp[i] += y;
                    if (++k >= d) k = 0;
                }
            }
            for (int a = 0; a < alls.Length; a++)
            {
                int d = alls[a] + seed * 7;
                var buf = new float[d];
                int k = 0;
                for (int i = 0; i < x.Length; i++)
                {
                    float b = buf[k];
                    float y = -outp[i] + b;
                    buf[k] = outp[i] + b * 0.5f;
                    outp[i] = y;
                    if (++k >= d) k = 0;
                }
            }
            for (int i = 0; i < x.Length; i++) x[i] = x[i] * (1f - wet * 0.4f) + outp[i] * wet / combs.Length;
        }

        static void Render(Job j)
        {
            // ---- THE NOTE: the organ chorale, 60 a minute, eight bars
            {
                double beat = 1.0, bar = 4 * beat, L = 8 * bar;
                int n = (int)(L * Rate), T = 6 * Rate, N = n + T;
                var l = new float[N]; var r = new float[N];
                var cl = new float[N]; var cr = new float[N];
                for (int b = 0; b < 8; b++)
                {
                    double t0 = b * bar;
                    // the pedal: the one note, held under everything, and an octave below it
                    Organ(l, r, t0, bar, 38, 0.16f, 0f, organStops, 0.03);
                    Organ(l, r, t0, bar, 26, 0.12f, 0f, fluteStops, 0.02);
                    // the chord on the manual, and the choir's ghosts on it
                    int[] c = chords[b];
                    for (int k = 0; k < 4; k++)
                    {
                        if (c[k] < 0) continue;
                        Organ(l, r, t0, bar, c[k] + 12, 0.07f, (k - 1) * 0.3f, organStops, 0.05);
                        Choir(cl, cr, t0, bar, c[k] + 12, 0.24f, false, 4, b * 31 + k);
                    }
                    // the tune, on a flute stop with the tremulant
                    double at = t0;
                    for (int q = 0; q < tune[b].Length; q += 2)
                    {
                        double d = tune[b][q + 1] * beat;
                        Organ(l, r, at, d * 0.96, tune[b][q], 0.11f, 0.15f, fluteStops, 0.07);
                        Organ(l, r, at, d * 0.96, tune[b][q] - 12, 0.05f, -0.15f, organStops, 0.05);
                        at += d;
                    }
                }
                Finish(j, OrganBase, l, r, n, T, 1.25, 0.55f, 4800f);
                Finish(j, OrganChoir, cl, cr, n, T, 1.25, 0.65f, 3600f);
            }
            // ---- THE ANTHEM: the same tune, sixteen bars at 92, with drums, bell and choir
            {
                double beat = 60.0 / 92.0, bar = 4 * beat, L = 16 * bar;
                int n = (int)(L * Rate), T = 5 * Rate, N = n + T;
                var l = new float[N]; var r = new float[N];
                var gl = new float[N]; var gr = new float[N];
                for (int bb = 0; bb < 16; bb++)
                {
                    int b = bb % 8;
                    bool second = bb >= 8;
                    double t0 = bb * bar;
                    int[] c = chords[b];
                    int root = c[0] - 12;
                    // the pedal hammers the note in eighths, falling to the chord's root on the off beats
                    for (int e = 0; e < 8; e++)
                    {
                        double et = t0 + e * beat / 2;
                        double m = e % 2 == 0 ? 38 : root;
                        Organ(l, r, et, beat / 2 * 0.8, m, e % 4 == 0 ? 0.2f : 0.14f, 0f, reedStops, 0.0);
                    }
                    Organ(l, r, t0, bar, 26, 0.12f, 0f, fluteStops, 0.0);
                    // the chord, full organ
                    for (int k = 0; k < 4; k++)
                    {
                        if (c[k] < 0) continue;
                        Organ(l, r, t0, bar * 0.98, c[k] + 12, 0.07f, (k - 1) * 0.35f, organStops, 0.0);
                        Organ(l, r, t0, bar * 0.98, c[k], 0.05f, (1 - k) * 0.35f, reedStops, 0.0);
                        Choir(l, r, t0, bar, c[k] + 12, second ? 0.1f : 0.2f, true, 4, bb * 53 + k);
                    }
                    // the tune: organ reeds in octaves; the second time round the choir takes it, an octave up
                    double at = t0;
                    for (int q = 0; q < tune[b].Length; q += 2)
                    {
                        double d = tune[b][q + 1] * beat;
                        int m = tune[b][q];
                        Organ(l, r, at, d * 0.92, m - 12, 0.12f, 0.1f, reedStops, 0.0);
                        Organ(l, r, at, d * 0.92, m, second ? 0.1f : 0.07f, -0.1f, organStops, 0.0);
                        if (second) Choir(l, r, at, d * 0.95, m, 0.3f, true, 6, bb * 97 + q);
                        // angry: a descant above it
                        Organ(gl, gr, at, d * 0.92, m + 12, 0.07f, 0.3f, organStops, 0.0);
                        if (second) Choir(gl, gr, at, d * 0.95, m + 12, 0.18f, true, 4, bb * 41 + q);
                        at += d;
                    }
                    // the kettle drums on one and three, D and A; a roll into every fourth bar
                    Timp(l, r, t0, 38, 0.5f, bb * 3);
                    Timp(l, r, t0 + 2 * beat, 33, 0.38f, bb * 3 + 1);
                    if (b == 3 || b == 7)
                        for (int s = 0; s < 8; s++) Timp(l, r, t0 + 2 * beat + s * beat / 4, 38, 0.12f + 0.04f * s, bb * 7 + s);
                    // a bell tolling the note, every other bar
                    if (bb % 2 == 0) Bell(l, r, t0, 62, 0.16f);
                    // angry: the drums in sixteenths, and a swell on the chord
                    for (int s = 0; s < 16; s++) Timp(gl, gr, t0 + s * beat / 4, s % 4 == 0 ? 38 : 45, s % 4 == 0 ? 0.3f : 0.14f, bb * 17 + s);
                    Swell(gl, gr, t0, bar, c[0], 0.12f);
                    Swell(gl, gr, t0, bar, c[2], 0.08f);
                }
                Finish(j, FightBase, l, r, n, T, 1.0, 0.38f, 6500f);
                Finish(j, FightRage, gl, gr, n, T, 1.0, 0.38f, 6500f);
            }
            // the layers keep their own peaks, but are scaled with their bases, so a layer is never louder than it was written
        }

        static float basePeak;

        static void Finish(Job j, int slot, float[] l, float[] r, int n, int T, double hall, float wet, float fc)
        {
            Hall(l, hall, wet, 0);
            Hall(r, hall, wet, 1);
            float al = 1f - Mathf.Exp(-2f * Mathf.PI * fc / Rate), yl = 0f, yr = 0f;
            for (int i = 0; i < l.Length; i++) { yl += al * (l[i] - yl); yr += al * (r[i] - yr); l[i] = yl; r[i] = yr; }
            for (int i = 0; i < T; i++) { l[i] += l[n + i]; r[i] += r[n + i]; }      // the hall's tail laid over the start, so it loops
            float peak = 0.001f;
            for (int i = 0; i < n; i++) peak = Mathf.Max(peak, Mathf.Max(Mathf.Abs(l[i]), Mathf.Abs(r[i])));
            bool layer = slot == OrganChoir || slot == FightRage;
            if (!layer) basePeak = peak;
            float g = layer ? 0.85f / Mathf.Max(peak, basePeak) * 0.9f : 0.85f / peak;
            var data = new float[n * 2];
            for (int i = 0; i < n; i++) { data[2 * i] = l[i] * g; data[2 * i + 1] = r[i] * g; }
            j.frames[slot] = n;
            j.data[slot] = data;
        }
    }
}
