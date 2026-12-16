// THE CESSPIT'S MUSIC: every layer has a soundtrack of its own, made in the game (no files), and it changes with the
// season and the time of day on the surface.
//
// Each piece is a loop of four chords, rendered on a thread of its own the first time it is wanted and kept:
//  - THE PLACE (PitBiomes key) gives the key it is in, its chord progression, its pattern of notes and the kind of
//    bell that plays them (a bell, a marimba or glass).
//  - THE SEASON gives the mode: spring lydian, summer major, fall dorian, winter minor.
//  - THE TIME OF DAY gives the pace and the colour: dawn slow and rising, day quicker with a bass pulse and running
//    notes, dusk slow and falling, night slowest, darkest, with long echoes and only a few bells.
//  - THE DEPTH: the deeper, the lower, slower and darker, with longer echoes; from layer 3 a sonar ping, from layer 4
//    the long glide of something big singing, from layer 5 the drone an octave down.
// Under all of it: a drone on the key, bubbles, and the hiss of the water.
// It plays while a cesspit layer is the one in view (the cesspit's surface keeps the game's own music, so the rain
// patter below never plays at present), quiets the game's own music meanwhile, follows the music volume, and fades
// from one piece to the next when the hour, the season or the layer changes.
// THE MUSIC HEARS THE HUNT (round 1634). While anything on the layer in view is hunting (a wild creature in a
// manhunting state, not downed), the piece turns: phrygian whatever the season, eighteen beats a minute quicker, a
// low heartbeat under it, the pad trembling, and the bells a hard running figure on the low notes. It stays for
// twenty seconds after the last hunter is dead, down or calm, so it does not flicker, and cuts in faster than the
// usual fade. The hunting version of what is playing is rendered ahead, in the quiet, so it is ready when wanted.
// The pawns are looked at once a second, not every frame.
// THE SONG OVER THE MUSIC (round 1634): when the mourning whale sings on the layer in view (PitWhaleSong.Sing), the
// soundtrack sinks to a fifth for the length of the song (Duck) and comes back up after, so the song is heard.
// ErrorOnce 81237038. C# 5.
using System;
using System.Collections.Generic;
using System.Threading;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitMusic
    {
        const int Rate = 22050;
        static GameObject obj;
        static AudioSource src;
        static string playing;
        static float fade, nextSilence;
        static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
        static readonly List<string> order = new List<string>();
        static readonly HashSet<string> failed = new HashSet<string>();
        static Piece job;
        static float huntLook, huntUntil = -1f, duckUntil = -1f, duck = 1f;     // round 1634
        public const float HuntHold = 20f, DuckLevel = 0.2f;

        class Piece
        {
            public string key;
            public int seed, root, mode, band, depth, timbre;
            public bool rain;          // rain on the surface: a patter of drops over the water
            public bool hunt;          // something on the layer is hunting (round 1634)
            public float[] data;
            public int frames;
            public volatile bool done;
        }

        // the soundtrack sinks under something that should be heard, for this many seconds (round 1634)
        public static void Duck(float seconds)
        {
            duckUntil = Mathf.Max(duckUntil, Time.realtimeSinceStartup + seconds);
        }

        // something on this layer is hunting: a wild creature in a manhunting state (round 1634)
        static bool Hunting(Map m)
        {
            float now = Time.realtimeSinceStartup;
            if (now >= huntLook)
            {
                huntLook = now + 1f;
                IReadOnlyList<Pawn> all = m.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++)
                {
                    Pawn a = all[i];
                    if (a == null || a.Dead || a.Downed || a.Faction != null || a.RaceProps == null || a.RaceProps.Humanlike) continue;
                    MentalStateDef ms = a.MentalStateDef;
                    if (ms != null && ms.IsAggro) { huntUntil = now + HuntHold; break; }
                }
            }
            return now < huntUntil;
        }

        static Piece Hunted(Piece p)
        {
            var h = new Piece { depth = p.depth, mode = 4, band = p.band, root = p.root, timbre = p.timbre, rain = p.rain, hunt = true };
            h.key = p.key + "/hunt";
            h.seed = p.seed ^ 15485863;
            return h;
        }

        public static void Patch(Harmony h, List<string> notes)
        {
            h.Patch(AccessTools.Method(typeof(Root), "Update"), null, new HarmonyMethod(typeof(PitMusic), "Root_Update_Post"));
            notes.Add("cesspit: a soundtrack for each layer, by season and time of day");
        }

        static void Root_Update_Post()
        {
            try { Update(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's music: " + e, 81237038); }
        }

        static int Hash(string s) { int h = 17; if (s != null) for (int i = 0; i < s.Length; i++) h = h * 31 + s[i]; return h & 0x7fffffff; }

        // What should be playing now, or null.
        static Piece Want()
        {
            if (Current.ProgramState != ProgramState.Playing || Current.Game == null || RimWorld.Planet.WorldRendererUtility.WorldRendered) return null;
            if (CantorMusic.Holding) return null;          // the Cantor's organ and anthem have the floor (15 Dec)
            Map m = Find.CurrentMap;
            int depth = m == null ? -1 : CesspitLayers.DepthOf(m);
            if (depth <= 0) return null;          // the cesspit's surface keeps the game's own music
            string place = "surface";
            if (depth > 0) try { PitBiome b = PitBiomes.Of(depth); if (b != null && b.key != null) place = b.key; } catch (Exception) { }
            Map dm = CesspitDiving.Surface() ?? m;
            int season = 1, hour = 12;
            try
            {
                Season s = GenLocalDate.Season(dm);
                season = s == Season.Spring ? 0 : s == Season.Fall ? 2 : s == Season.Winter || s == Season.PermanentWinter ? 3 : 1;
                hour = GenLocalDate.HourOfDay(dm);
            }
            catch (Exception) { }
            int band = hour >= 5 && hour < 8 ? 0 : hour >= 8 && hour < 18 ? 1 : hour >= 18 && hour < 21 ? 2 : 3;
            int ph = Hash(place);
            var p = new Piece { depth = Mathf.Min(depth, 12), mode = season, band = band, root = ph % 12, timbre = (ph / 12) % 3 };
            try { p.rain = depth == 0 && dm.weatherManager.curWeather.rainRate > 0.3f; } catch (Exception) { }
            p.key = place + "/" + season + "/" + band + "/" + p.depth + (p.rain ? "/rain" : "");
            p.seed = ph ^ (season * 7919) ^ (band * 104729) ^ (p.depth * 1299709);
            bool hunt = false;
            try { hunt = Hunting(m); } catch (Exception) { }
            return hunt ? Hunted(p) : p;
        }

        static void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (job != null && job.done)
            {
                Piece d = job;
                job = null;
                if (d.data == null) failed.Add(d.key);
                else
                {
                    AudioClip c = AudioClip.Create("OS_PitMusic_" + d.key, d.frames, 2, Rate, false);
                    c.SetData(d.data, 0);
                    cache[d.key] = c;
                    order.Add(d.key);
                    for (int i = 0; i < order.Count && order.Count > 10; i++)
                    {
                        if (order[i] == playing) continue;
                        AudioClip oc;
                        if (cache.TryGetValue(order[i], out oc)) { cache.Remove(order[i]); UnityEngine.Object.Destroy(oc); }
                        order.RemoveAt(i);
                        i--;
                    }
                }
            }
            Piece want = Want();
            string key = want == null ? null : want.key;
            if (key != null && !cache.ContainsKey(key) && job == null && !failed.Contains(key)) Begin(want);
            if (want != null && !want.hunt && job == null && cache.ContainsKey(key))
            {
                Piece ahead = Hunted(want);       // the hunting version, ready before it is wanted (round 1634)
                if (!cache.ContainsKey(ahead.key) && !failed.Contains(ahead.key)) Begin(ahead);
            }
            if (key == null || key != playing)
            {
                fade -= dt / (want != null && want.hunt || CantorMusic.Holding ? 0.8f : 2.5f);
                if (fade <= 0f)
                {
                    fade = 0f;
                    AudioClip c;
                    if (key != null && cache.TryGetValue(key, out c))
                    {
                        Ensure();
                        src.clip = c;
                        src.time = 0f;
                        src.Play();
                        playing = key;
                    }
                    else if (src != null && src.isPlaying) { src.Stop(); playing = null; }
                }
            }
            else fade = Mathf.Min(1f, fade + dt / 4f);
            if (src == null) return;
            duck = Mathf.MoveTowards(duck, Time.realtimeSinceStartup < duckUntil ? DuckLevel : 1f, dt / (Time.realtimeSinceStartup < duckUntil ? 1.2f : 3f));
            src.volume = Prefs.VolumeMusic * Prefs.VolumeMaster * 0.75f * fade * duck;
            if (playing != null && Time.realtimeSinceStartup >= nextSilence && Find.MusicManagerPlay != null)
            {
                nextSilence = Time.realtimeSinceStartup + 10f;
                Find.MusicManagerPlay.ForceFadeoutAndSilenceFor(12f, 2f, true);
            }
        }

        static void Ensure()
        {
            if (obj != null) return;
            obj = new GameObject("OS_PitMusic");
            UnityEngine.Object.DontDestroyOnLoad(obj);
            src = obj.AddComponent<AudioSource>();
            src.loop = true;
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            src.ignoreListenerVolume = true;
            src.ignoreListenerPause = true;
            src.priority = 10;
        }

        static void Begin(Piece p)
        {
            job = p;
            var t = new Thread(delegate()
            {
                try { Render(p); }
                catch (Exception) { p.data = null; }
                p.done = true;
            });
            t.IsBackground = true;
            t.Start();
        }

        // ---- the synthesis

        const int TableN = 4096;
        static readonly float[] table = MakeTable();
        static float[] MakeTable() { var t = new float[TableN]; for (int i = 0; i < TableN; i++) t[i] = (float)Math.Sin(2.0 * Math.PI * i / TableN); return t; }
        static float S(double cycles) { double f = cycles - Math.Floor(cycles); return table[(int)(f * TableN) & (TableN - 1)]; }
        static double Hz(double midi) { return 440.0 * Math.Pow(2.0, (midi - 69.0) / 12.0); }

        static readonly int[][] modes =
        {
            new[] { 0, 2, 4, 6, 7, 9, 11 },     // spring: lydian
            new[] { 0, 2, 4, 5, 7, 9, 11 },     // summer: major
            new[] { 0, 2, 3, 5, 7, 9, 10 },     // fall: dorian
            new[] { 0, 2, 3, 5, 7, 8, 10 },     // winter: minor
            new[] { 0, 1, 3, 5, 7, 8, 10 },     // the hunt: phrygian (round 1634)
        };
        static readonly int[][] progressions =
        {
            new[] { 0, 5, 3, 4 }, new[] { 0, 3, 5, 4 }, new[] { 0, 4, 5, 3 },
            new[] { 0, 2, 5, 4 }, new[] { 0, 5, 1, 4 }, new[] { 0, 3, 1, 4 }, new[] { 0, 6, 5, 4 },
        };
        static readonly double[][] bells =
        {
            new[] { 1.0, 2.76, 5.40 },      // a bell
            new[] { 1.0, 4.00, 9.20 },      // a marimba
            new[] { 1.0, 2.00, 3.00 },      // glass
        };

        static int Midi(int[] scale, int baseMidi, int degree)
        {
            int oct = degree >= 0 ? degree / 7 : -((6 - degree) / 7);
            int idx = degree - oct * 7;
            return baseMidi + scale[idx] + 12 * oct;
        }

        static void Render(Piece p)
        {
            var rnd = new System.Random(p.seed);
            int[] scale = modes[Mathf.Clamp(p.mode, 0, modes.Length - 1)];
            float bpm = Mathf.Max(40f, (p.band == 0 ? 70f : p.band == 1 ? 84f : p.band == 2 ? 64f : 52f) - p.depth * 2f) + (p.hunt ? 18f : 0f);
            double beat = 60.0 / bpm, chordLen = 8 * beat, L = 4 * chordLen;
            int n = (int)(L * Rate), T = 5 * Rate, N = n + T;
            var l = new float[N];
            var r = new float[N];
            int[] prog = (int[])progressions[rnd.Next(progressions.Length)].Clone();
            if (p.band == 2) { int a = prog[1]; prog[1] = prog[3]; prog[3] = a; }
            int baseMidi = 45 + p.root - (p.depth >= 5 ? 12 : 0);
            float bright = Mathf.Clamp((p.band == 1 ? 1f : p.band == 0 ? 0.75f : p.band == 2 ? 0.6f : 0.4f) - p.depth * 0.04f - (p.hunt ? 0.15f : 0f), 0.2f, 1f);
            int harm = 1 + Mathf.RoundToInt(bright * 4f);
            double[] bell = bells[Mathf.Clamp(p.timbre, 0, 2)];

            // the drone, a whole number of cycles in the loop
            double d1 = Math.Round(Hz(baseMidi - 12) * L) / L, d2 = Math.Round(Hz(baseMidi - 5) * L) / L;
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)Rate;
                float lfo = 0.8f + 0.2f * S(2.0 * i / n);
                float v = 0.10f * lfo * (S(d1 * t) + 0.55f * S(d2 * t) + 0.2f * S(d1 * 2.0 * t));
                l[i] += v; r[i] += v;
            }

            // the pad: three tones a chord, two voices each, a little apart
            double fadeIn = 1.5;
            for (int c = 0; c < 4; c++)
            {
                int s0 = (int)(c * chordLen * Rate), s1 = Math.Min(N, (int)(((c + 1) * chordLen + fadeIn) * Rate));
                for (int k = 0; k < 3; k++)
                {
                    double f = Hz(Midi(scale, baseMidi + 12, prog[c] + 2 * k));
                    float pan = (k - 1) * 0.35f;
                    for (int dtn = -1; dtn <= 1; dtn += 2)
                    {
                        double ff = f * Math.Pow(2.0, dtn * 0.1 / 12.0);
                        for (int i = s0; i < s1; i++)
                        {
                            double t = (i - s0) / (double)Rate, end = chordLen;
                            float env = t < fadeIn ? (float)(0.5 - 0.5 * Math.Cos(Math.PI * t / fadeIn)) : t > end ? (float)(0.5 + 0.5 * Math.Cos(Math.PI * Math.Min(1.0, (t - end) / fadeIn))) : 1f;
                            float v = 0f;
                            for (int h = 1; h <= harm; h++) v += S(ff * h * t) / Mathf.Pow(h, 1.3f);
                            v *= 0.035f * env;
                            if (p.hunt) v *= 0.7f + 0.3f * S(6.0 * i / Rate);       // the pad trembles
                            l[i] += v * (1f - pan); r[i] += v * (1f + pan);
                        }
                    }
                }
            }

            // the bells: running at day, walking at dawn and dusk, few at night
            double step = p.band == 1 || p.hunt ? beat / 2 : beat;
            double prob = p.hunt ? 0.95 : p.band == 1 ? 0.85 : p.band == 3 ? 0.3 : 0.7;
            var pat = new int[8];
            for (int i = 0; i < 8; i++) pat[i] = new[] { 0, 2, 4, 7, 2, 4, 9, 0 }[rnd.Next(8)];
            if (p.band == 0) Array.Sort(pat);
            if (p.band == 2) { Array.Sort(pat); Array.Reverse(pat); }
            if (p.hunt) pat = new[] { 0, 0, 1, 0, 0, 1, 0, 3 };     // a hard running figure on the low notes (round 1634)
            int si = 0;
            for (double t = 0; t < L - 0.01; t += step, si++)
            {
                if (rnd.NextDouble() > prob) continue;
                int c = Math.Min(3, (int)(t / chordLen));
                double f = Hz(Midi(scale, baseMidi + 24, prog[c] + pat[si % 8]));
                if (p.hunt) f *= 0.5;
                Bell(l, r, (int)(t * Rate), f, p.hunt ? 0.5 : p.band == 3 ? 2.4 : 1.2, 0.07f, (float)(rnd.NextDouble() - 0.5) * 0.8f, bell);
            }

            // the heartbeat under the hunt (round 1634): two low thumps every two beats
            if (p.hunt)
                for (double t = 0; t < L - 0.01; t += 2 * beat)
                    for (int k = 0; k < 2; k++)
                    {
                        int s0 = (int)((t + k * 0.22) * Rate), s1 = Math.Min(N, s0 + (int)(0.35 * Rate));
                        float amp = k == 0 ? 0.22f : 0.15f;
                        double ph = 0;
                        for (int i = s0; i < s1; i++)
                        {
                            double x = (i - s0) / (double)Rate;
                            ph += (48 + 30 * Math.Exp(-x / 0.03)) / Rate;
                            float v = amp * Mathf.Min(1f, (float)(x / 0.004)) * (float)Math.Exp(-x / 0.09) * S(ph);
                            l[i] += v; r[i] += v;
                        }
                    }

            // the bass pulse, by day and at dawn
            if (p.band <= 1 && !p.hunt)
                for (double t = 0; t < L - 0.01; t += 2 * beat)
                {
                    int c = Math.Min(3, (int)(t / chordLen));
                    double f = Hz(Midi(scale, baseMidi - 12, prog[c]));
                    int s0 = (int)(t * Rate), s1 = Math.Min(N, s0 + (int)(1.4 * Rate));
                    for (int i = s0; i < s1; i++)
                    {
                        double x = (i - s0) / (double)Rate;
                        float v = 0.12f * Mathf.Min(1f, (float)(x / 0.01)) * (float)Math.Exp(-x / 0.45) * S(f * x);
                        l[i] += v; r[i] += v;
                    }
                }

            // bubbles
            int bubbles = (int)(L * (1.2 + 0.15 * p.depth));
            for (int b = 0; b < bubbles; b++)
            {
                int s0 = (int)(rnd.NextDouble() * n);
                double dur = 0.04 + rnd.NextDouble() * 0.08, f0 = 300 + rnd.NextDouble() * 500, ph = 0;
                float pan = (float)(rnd.NextDouble() - 0.5), amp = 0.03f + (float)rnd.NextDouble() * 0.03f;
                int len = (int)(dur * Rate);
                for (int i = 0; i < len && s0 + i < N; i++)
                {
                    double x = i / (double)len;
                    ph += f0 * (1 + 1.4 * x) / Rate;
                    float v = amp * (float)Math.Sin(Math.PI * x) * S(ph);
                    l[s0 + i] += v * (1f - pan); r[s0 + i] += v * (1f + pan);
                }
            }

            // something big, singing far off (layer 4 and down)
            if (p.depth >= 4)
                for (double t = rnd.NextDouble() * 6; t < L - 1; t += 10 + rnd.NextDouble() * 8)
                {
                    double f0 = 80 + rnd.NextDouble() * 60, ph = 0, dur = 3.5;
                    int s0 = (int)(t * Rate), len = (int)(dur * Rate);
                    for (int i = 0; i < len && s0 + i < N; i++)
                    {
                        double x = i / (double)len;
                        double f = f0 * (1 + 0.6 * Math.Sin(Math.PI * x)) * (1 + 0.01 * Math.Sin(2 * Math.PI * 5 * i / Rate));
                        ph += f / Rate;
                        float v = 0.05f * (float)Math.Sin(Math.PI * x) * (S(ph) + 0.3f * S(ph * 2));
                        l[s0 + i] += v * 0.7f; r[s0 + i] += v * 1.3f;
                    }
                }

            // a sonar ping (layer 3 and down)
            if (p.depth >= 3)
                for (double t = 2 * beat; t < L; t += 8 * beat) Bell(l, r, (int)(t * Rate), 1250, 1.4, 0.045f, 0.3f, new[] { 1.0 });

            // the hiss of the water, faded in and out across the seam
            {
                float lp = 0f, rp = 0f, a = 0.02f;
                for (int i = 0; i < N; i++)
                {
                    lp += a * ((float)rnd.NextDouble() * 2f - 1f - lp);
                    rp += a * ((float)rnd.NextDouble() * 2f - 1f - rp);
                    float w = (i < T ? i / (float)T : 1f) * (i >= n ? 1f - (i - n) / (float)T : 1f);
                    l[i] += lp * 0.25f * w; r[i] += rp * 0.25f * w;
                }
            }

            // rain on the surface: a patter of single drops, each a tiny bright tick
            if (p.rain)
                for (int d = 0, drops = (int)(L * 22); d < drops; d++)
                {
                    int at = rnd.Next(0, Mathf.Max(1, n - 400));
                    float amp = 0.02f + (float)rnd.NextDouble() * 0.05f, pan = (float)rnd.NextDouble();
                    for (int k = 0; k < 300 && at + k < N; k++)
                    {
                        float v = amp * Mathf.Exp(-k / 40f) * ((float)rnd.NextDouble() * 2f - 1f);
                        l[at + k] += v * (1f - pan); r[at + k] += v * pan;
                    }
                }

            // echoes, longer at night and deeper
            float fb = Mathf.Min(0.72f, 0.42f + (p.band == 3 ? 0.15f : 0f) + p.depth * 0.02f), wet = 0.32f;
            Echo(l, (int)(0.31 * Rate), fb, wet);
            Echo(r, (int)(0.43 * Rate), fb, wet);

            // darker at night and deeper
            float fc = Mathf.Max(800f, (p.band == 1 ? 6000f : p.band == 0 ? 4200f : p.band == 2 ? 3200f : 2000f) - p.depth * 220f);
            float al = 1f - Mathf.Exp(-2f * Mathf.PI * fc / Rate), yl = 0f, yr = 0f;
            for (int i = 0; i < N; i++) { yl += al * (l[i] - yl); yr += al * (r[i] - yr); l[i] = yl; r[i] = yr; }

            // the tail laid over the start, so it loops
            for (int i = 0; i < T; i++) { l[i] += l[n + i]; r[i] += r[n + i]; }
            float peak = 0.001f;
            for (int i = 0; i < n; i++) peak = Mathf.Max(peak, Mathf.Max(Mathf.Abs(l[i]), Mathf.Abs(r[i])));
            float g = 0.85f / peak;
            var data = new float[n * 2];
            for (int i = 0; i < n; i++) { data[2 * i] = l[i] * g; data[2 * i + 1] = r[i] * g; }
            p.frames = n;
            p.data = data;
        }

        static void Bell(float[] l, float[] r, int s0, double f, double decay, float amp, float pan, double[] partials)
        {
            int len = Math.Min(l.Length - s0, (int)(decay * 5 * Rate));
            for (int i = 0; i < len; i++)
            {
                double x = i / (double)Rate;
                float v = 0f;
                for (int k = 0; k < partials.Length; k++)
                    v += S(f * partials[k] * x) * (float)Math.Exp(-x / (decay / (1 + k * 1.5))) / (1 + k * 2.2f);
                v *= amp * Mathf.Min(1f, (float)(x / 0.004));
                l[s0 + i] += v * (1f - pan); r[s0 + i] += v * (1f + pan);
            }
        }

        static void Echo(float[] x, int d, float fb, float wet)
        {
            var e = new float[x.Length];
            for (int i = 0; i < x.Length; i++)
            {
                float back = i >= d ? e[i - d] : 0f;
                e[i] = x[i] + fb * back;
                x[i] += wet * back;
            }
        }
    }
}
