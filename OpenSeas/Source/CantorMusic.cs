// THE CANTOR'S MUSIC (the user, 15 Dec: "Ghosts should appear AS the organ is being played ... it should actually play
// music that overrides whatever is currently playing. Then the boss itself is to have the same tone play throughout
// its fight in a more dramatized way"). Made in the game, no files, like the cesspit's own music (PitMusic), and it
// takes over from whatever is playing: the cesspit's soundtrack sinks out (PitMusic.Want) and the game's own music is
// held off.
//
// One tune, in D minor, eight bars, built on the old chant of the dead (the Dies Irae: F E F D E C D D) and on the one
// note the choir hums (D). 15 Dec, the user: "Make the music more dramatic and deeper. Make it scary": everything an
// octave or two down, a pedal on low D with a 32-foot rank under it, and the harmony gone wrong: the flat second
// (E flat) after the tonic, B flat minor, A with a flat ninth, and the tritone (G sharp diminished) in the middle.
//  - THE NOTE (while the bone organ is played): a slow organ chorale, 50 a minute, over the low pedal, in a great
//    echoing hall, a bell tolling low. Under it the choir's ghosts: a men's choir chanting the tune an octave down and
//    humming the chords, louder as more of them sit down in the stalls (CantorBody.GhostFrac).
//  - THE RUMBLING (the ten seconds between the organ stopping and the Cantor coming up, CantorBody.Rumble): the organ
//    sinks out and the floor comes in: a low rumble of the earth moving, a beating drone on D and G sharp, a heartbeat
//    on the drums, and the ghosts moaning on two notes a half step apart.
//  - THE ANTHEM (while the Cantor is up and fighting on the layer in view): the same tune, sixteen bars at 84 a
//    minute: the pedal hammering low D in eighths, a great drum on every bar and the kettle drums on one and three, a
//    bell tolling every bar (and the tritone with it in the diminished bar), brass swelling from below, and the men's
//    choir chanting the tune; the second time round the whole choir has it.
//    ANGRY (Enraged): a layer laid in time over it: a shrieking descant two octaves up with a half step rubbing on
//    it, the choir screaming a cluster up high, the drums in sixteenths, and the brass a half step apart.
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
        const int OrganBase = 0, OrganChoir = 1, FightBase = 2, FightRage = 3, Rumbling = 4, Count = 5;
        static readonly AudioClip[] clips = new AudioClip[Count];
        static readonly AudioSource[] src = new AudioSource[Count];
        static readonly float[] vol = new float[Count];
        static GameObject obj;
        static Job job;
        static bool failed;
        static int mode;                 // 0 none, 1 the note (organ), 2 the anthem (fight), 3 the rumbling (it is coming)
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
            if (r.state == PitLeviathanRecord.Omen && Cantor.InChoir(m))
            {
                int left = r.omenTick + PitLeviathan.OmenTicks - Find.TickManager.TicksGame;
                if (left <= Cantor.ComeTicks) mode = 3;
                else { mode = 1; choirWant = 1f; }
            }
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
            if (mode == 3) want[Rumbling] = 1f;
            // the organ's note goes out slowly as the anthem comes in; a layer coming in starts in step with its base
            for (int i = 0; i < Count; i++)
            {
                float rateUp = i == FightBase ? 1f / 1.5f : i == FightRage ? 1f / 2.5f : i == OrganChoir ? 1f / 1.5f : i == Rumbling ? 1f / 2f : 1f / 1.2f;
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
        // D minor, eight bars of four beats: the chords (any number of notes) and the tune (midi, beats)
        static readonly int[][] chords =
        {
            new[] { 50, 53, 57 },           // Dm
            new[] { 51, 55, 58 },           // Eb (the flat second: wrong, and heavy)
            new[] { 46, 49, 53 },           // Bbm
            new[] { 45, 49, 52, 55, 58 },   // A7 flat 9
            new[] { 50, 53, 57 },           // Dm
            new[] { 44, 47, 50, 53 },       // G#dim7 (the tritone under the D)
            new[] { 43, 46, 50, 51 },       // Gm with the flat sixth rubbing on the fifth
            new[] { 45, 49, 52, 55, 58 },   // A7 flat 9
        };
        static readonly int[][] tune =
        {
            new[] { 65, 1, 64, 1, 65, 1, 62, 1 },      // dies irae
            new[] { 63, 1, 60, 1, 62, 2 },             // dies illa (bent onto the flat second)
            new[] { 65, 1, 65, 1, 66, 1, 65, 1 },
            new[] { 64, 2, 61, 1, 58, 1 },
            new[] { 65, 1, 64, 1, 65, 1, 62, 1 },
            new[] { 62, 1, 59, 1, 56, 1, 53, 1 },      // down the diminished chord
            new[] { 55, 1, 58, 1, 63, 1, 62, 1 },
            new[] { 61, 2, 58, 1, 57, 1 },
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

        // a pure drone, held the whole loop: f and a partner a few tenths of a cycle off, so it beats; whole cycles to the
        // loop, so it joins without a click
        static void Drone(float[] l, float[] r, double L, double midi, float amp, double beat)
        {
            int n = (int)(L * Rate);
            double f = Math.Round(Hz(midi) * L) / L, g = Math.Round((Hz(midi) + beat) * L) / L, o = Math.Round(Hz(midi) * 2 * L) / L;
            for (int i = 0; i < n && i < l.Length; i++)
            {
                double x = i / (double)Rate;
                float v = (S(f * x) + S(g * x) + 0.25f * S(o * x)) * amp;
                l[i] += v; r[i] += v;
            }
        }

        // the earth moving: brown noise low-passed twice, a channel each, heaving in slow waves; the end crossfaded into
        // the start so it loops
        static void Earth(float[] l, float[] r, double L, float amp, int seed)
        {
            int n = (int)(L * Rate), X = Rate * 2;
            float a = 1f - Mathf.Exp(-2f * Mathf.PI * 55f / Rate);
            for (int ch = 0; ch < 2; ch++)
            {
                var rnd = new System.Random(seed + ch * 7919);
                var buf = new float[n + X];
                float b = 0f, y1 = 0f, y2 = 0f;
                for (int i = 0; i < buf.Length; i++)
                {
                    b = b * 0.998f + ((float)rnd.NextDouble() * 2f - 1f) * 0.08f;
                    y1 += a * (b - y1); y2 += a * (y1 - y2);
                    buf[i] = y2;
                }
                float[] o = ch == 0 ? l : r;
                for (int i = 0; i < n && i < o.Length; i++)
                {
                    float v = i < X ? buf[i] * (i / (float)X) + buf[n + i] * (1f - i / (float)X) : buf[i];
                    double x = i / (double)Rate;
                    float heave = (float)(0.65 + 0.35 * Math.Sin(2 * Math.PI * x * 3.0 / L + ch));
                    o[i] += v * heave * amp * 6f;
                }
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
            // ---- THE NOTE: the organ chorale, 50 a minute, eight bars
            {
                double beat = 60.0 / 50.0, bar = 4 * beat, L = 8 * bar;
                int n = (int)(L * Rate), T = 7 * Rate, N = n + T;
                var l = new float[N]; var r = new float[N];
                var cl = new float[N]; var cr = new float[N];
                Drone(l, r, L, 26, 0.05f, 0.6);
                for (int b = 0; b < 8; b++)
                {
                    double t0 = b * bar;
                    int[] c = chords[b];
                    // the pedal: low D (G sharp in the diminished bar), the 32-foot rank an octave below it
                    int ped = b == 5 ? 32 : 26;
                    Organ(l, r, t0, bar, ped, 0.15f, 0f, organStops, 0.02);
                    Organ(l, r, t0, bar, ped - 12, 0.12f, 0f, fluteStops, 0.0);
                    Organ(l, r, t0, bar, c[0] - 12, 0.08f, 0f, reedStops, 0.0);
                    // the chord low on the manual, and the ghosts humming it
                    for (int k = 0; k < c.Length; k++)
                    {
                        Organ(l, r, t0, bar, c[k], 0.055f, (k - 1.5f) * 0.25f, organStops, 0.05);
                        Choir(cl, cr, t0, bar, c[k], 0.22f, false, 4, b * 31 + k);
                    }
                    // the chant: a flute with the tremulant and a dark reed an octave down; the ghosts chant it lower still
                    double at = t0;
                    for (int q = 0; q < tune[b].Length; q += 2)
                    {
                        double d = tune[b][q + 1] * beat;
                        int m = tune[b][q];
                        Organ(l, r, at, d * 0.96, m, 0.09f, 0.15f, fluteStops, 0.07);
                        Organ(l, r, at, d * 0.96, m - 12, 0.08f, -0.15f, reedStops, 0.03);
                        Choir(cl, cr, at, d * 0.97, m - 12, 0.32f, false, 6, b * 71 + q);
                        at += d;
                    }
                    // a low bell, tolling at the top of every phrase
                    if (b % 4 == 0) Bell(l, r, t0, 50, 0.13f);
                }
                Finish(j, OrganBase, l, r, n, T, 1.5, 0.6f, 3600f);
                Finish(j, OrganChoir, cl, cr, n, T, 1.5, 0.7f, 2600f);
            }
            // ---- THE ANTHEM: the same chant, sixteen bars at 84, drums, bells, brass and the choir
            {
                double beat = 60.0 / 84.0, bar = 4 * beat, L = 16 * bar;
                int n = (int)(L * Rate), T = 5 * Rate, N = n + T;
                var l = new float[N]; var r = new float[N];
                var gl = new float[N]; var gr = new float[N];
                for (int bb = 0; bb < 16; bb++)
                {
                    int b = bb % 8;
                    bool second = bb >= 8;
                    double t0 = bb * bar;
                    int[] c = chords[b];
                    int root = c[0] - 24;
                    // the pedal hammers low D in eighths, falling to the chord's root on the off beats
                    for (int e = 0; e < 8; e++)
                    {
                        double et = t0 + e * beat / 2;
                        double m = e % 2 == 0 ? 26 : root;
                        Organ(l, r, et, beat / 2 * 0.8, m, e % 4 == 0 ? 0.2f : 0.14f, 0f, reedStops, 0.0);
                    }
                    Organ(l, r, t0, bar, b == 5 ? 20 : 14, 0.13f, 0f, fluteStops, 0.0);
                    // the chord, full organ, low
                    for (int k = 0; k < c.Length; k++)
                    {
                        Organ(l, r, t0, bar * 0.98, c[k], 0.06f, (k - 1.5f) * 0.3f, organStops, 0.0);
                        Organ(l, r, t0, bar * 0.98, c[k] - 12, 0.05f, (1.5f - k) * 0.3f, reedStops, 0.0);
                        Choir(l, r, t0, bar, c[k] + (second ? 12 : 0), 0.13f, second, 4, bb * 53 + k);
                    }
                    // the chant: reeds in octaves; the men's choir has it, and the second time round the whole choir
                    double at = t0;
                    for (int q = 0; q < tune[b].Length; q += 2)
                    {
                        double d = tune[b][q + 1] * beat;
                        int m = tune[b][q];
                        Organ(l, r, at, d * 0.92, m - 12, 0.11f, 0.1f, reedStops, 0.0);
                        Organ(l, r, at, d * 0.92, m, 0.07f, -0.1f, organStops, 0.0);
                        Choir(l, r, at, d * 0.95, m - 12, 0.34f, false, 6, bb * 97 + q);
                        if (second) Choir(l, r, at, d * 0.95, m, 0.26f, true, 6, bb * 89 + q);
                        // angry: a shrieking descant two octaves up, a half step rubbing on it
                        Organ(gl, gr, at, d * 0.92, m + 24, 0.05f, 0.3f, organStops, 0.0);
                        Organ(gl, gr, at, d * 0.92, m + 25, 0.02f, -0.3f, organStops, 0.0);
                        Choir(gl, gr, at, d * 0.95, m + 12, 0.18f, true, 4, bb * 41 + q);
                        at += d;
                    }
                    // a great drum on every bar; the kettle drums on one and three; a roll into every fourth bar
                    Timp(l, r, t0, 26, 0.7f, bb * 5);
                    Timp(l, r, t0, 38, 0.42f, bb * 3);
                    Timp(l, r, t0 + 2 * beat, 33, 0.36f, bb * 3 + 1);
                    if (b == 3 || b == 7)
                        for (int s = 0; s < 8; s++) Timp(l, r, t0 + 2 * beat + s * beat / 4, 33, 0.12f + 0.05f * s, bb * 7 + s);
                    // a bell tolling every bar, and the tritone tolling with it in the diminished bar
                    Bell(l, r, t0, 50, 0.14f);
                    if (b == 5) Bell(l, r, t0 + beat, 56, 0.12f);
                    // brass swelling up from below
                    Swell(l, r, t0, bar, c[0] - 12, 0.07f);
                    // angry: the drums in sixteenths, brass a half step apart, the choir screaming a cluster up high
                    for (int s = 0; s < 16; s++) Timp(gl, gr, t0 + s * beat / 4, s % 4 == 0 ? 33 : 38, s % 4 == 0 ? 0.32f : 0.15f, bb * 17 + s);
                    Swell(gl, gr, t0, bar, c[0] - 12, 0.12f);
                    Swell(gl, gr, t0, bar, c[0] - 11, 0.06f);
                    Choir(gl, gr, t0, bar, c[0] + 24, 0.07f, true, 3, bb * 13);
                    Choir(gl, gr, t0, bar, c[0] + 25, 0.06f, true, 3, bb * 13 + 1);
                }
                Finish(j, FightBase, l, r, n, T, 1.2, 0.42f, 5200f);
                Finish(j, FightRage, gl, gr, n, T, 1.2, 0.42f, 6500f);
            }
            // ---- THE RUMBLING: twelve seconds of the earth moving, the drone, the heartbeat, the ghosts moaning
            {
                double L = 12.0;
                int n = (int)(L * Rate), T = 6 * Rate, N = n + T;
                var l = new float[N]; var r = new float[N];
                Earth(l, r, L, 1f, 4242);
                Drone(l, r, L, 26, 0.09f, 0.75);
                Drone(l, r, L, 32, 0.05f, 0.5);
                for (int k = 0; k < 10; k++)
                {
                    double t = k * 1.2;
                    Timp(l, r, t, 26, 0.55f, k);
                    Timp(l, r, t + 0.28, 31, 0.35f, k + 50);
                }
                Choir(l, r, 0.0, L - 0.5, 38, 0.2f, false, 5, 77);
                Choir(l, r, 0.0, L - 0.5, 39, 0.16f, false, 5, 78);
                Finish(j, Rumbling, l, r, n, T, 1.6, 0.5f, 1800f);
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
