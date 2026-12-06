// The King of Herrings' fight score, and its roar. Neither is a file: both are worked out here, sample by sample, on
// a background thread when the King is first roused (Prepare), and handed to Unity on the main thread once they are
// ready. The score is forty seconds that loop: a low drone, a tolling bell, a bell ostinato in D minor, drums, and
// a glass arpeggio over the second half. It is mixed live the way FeederMusic mixes the Feeder's: it opens up as the
// fight goes on (a low-pass that lifts and a pitch that rises a little with each phase), ducks under the roar and the
// tolls, and sinks away when the King goes or dies. God's theme, the Devil Whale's score and the Feeder's have the
// floor before this one. The volume follows the "Devil Whale fight music" setting; the roar follows the game volume.
// C# 5.
using System;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class EnvoyMusic
    {
        const int Rate = 32000;
        const double Tau = Math.PI * 2.0;
        static GameObject obj;
        static AudioSource src, fx;
        static AudioLowPassFilter lp;
        static AudioClip clip, roarClip;
        static volatile float[] score, roar;
        static System.Threading.Thread thread;
        static bool started, playing, roarWanted;
        static float fade, cutoff = 22000f, duck = 1f, pauseK = 1f, pitch = 1f, nextSilence, roarAsked;

        public static void Patch(Harmony h)
        {
            h.Patch(AccessTools.Method(typeof(Root), "Update"), null, new HarmonyMethod(typeof(EnvoyMusic), "Root_Update_Post"));
        }

        static void Root_Update_Post()
        {
            try { Update(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the King of Herrings' score: " + e, 81223340); }
        }

        public static void Duck(float depth) { duck = Mathf.Min(duck, 1f - Mathf.Clamp01(depth)); }

        // Worked out ahead of need (when the King is roused). Safe to call again and again.
        public static void Prepare()
        {
            if (started) return;
            started = true;
            try
            {
                thread = new System.Threading.Thread(Compose);
                thread.IsBackground = true;
                thread.Priority = System.Threading.ThreadPriority.BelowNormal;
                thread.Start();
            }
            catch (Exception e) { Log.Warning("[Open Seas] the King of Herrings' score could not be started: " + e.Message); }
        }

        // The roar at the turn of the fight. If it is not worked out yet it sounds as soon as it is, unless that takes
        // more than a few seconds.
        public static void Roar()
        {
            Prepare();
            roarWanted = true;
            roarAsked = Time.realtimeSinceStartup;
            Duck(0.75f);
        }

        // ------------------------------------------------------------------ the notes (background thread: no Unity here)
        static void Compose()
        {
            try { roar = MakeRoar(); }
            catch (Exception) { }
            try { score = MakeScore(); }
            catch (Exception) { }
        }

        static double Hz(int midi) { return 440.0 * Math.Pow(2.0, (midi - 69) / 12.0); }

        // A struck bell: a carrier bent by a faster partial that dies away sooner. Written round the end of the loop,
        // so the tail of the last bar rings into the first.
        static void Bell(float[] y, int at, double hz, double amp, double decay, double ratio, double index)
        {
            int len = (int)(Rate * Math.Min(6.0, 7.0 / decay));
            int n = y.Length;
            for (int i = 0; i < len; i++)
            {
                double t = i / (double)Rate;
                double env = Math.Exp(-t * decay) * Math.Min(1.0, t * 400.0);
                double m = Math.Sin(Tau * hz * ratio * t) * index * Math.Exp(-t * decay * 1.8);
                y[(at + i) % n] += (float)(amp * env * Math.Sin(Tau * hz * t + m));
            }
        }

        // A drum: a tone that falls, with a slap of noise on the front.
        static void Drum(float[] y, int at, double amp, double hi, double lo, System.Random rnd)
        {
            int len = (int)(Rate * 0.55);
            int n = y.Length;
            double ph = 0.0;
            for (int i = 0; i < len; i++)
            {
                double t = i / (double)Rate;
                double f = lo + (hi - lo) * Math.Exp(-t * 22.0);
                ph += Tau * f / Rate;
                double env = Math.Exp(-t * 7.5);
                double slap = (rnd.NextDouble() * 2.0 - 1.0) * Math.Exp(-t * 60.0) * 0.5;
                y[(at + i) % n] += (float)(amp * (env * Math.Sin(ph) + slap));
            }
        }

        static float[] MakeScore()
        {
            const double bpm = 96.0;
            const int bars = 16;
            double beat = 60.0 / bpm;
            int n = (int)Math.Round(bars * 4 * beat * Rate);
            var y = new float[n];
            var rnd = new System.Random(4601);
            // four bars each of D minor, B flat, G minor, A: the roots, and the notes the ostinato walks
            int[] root = { 38, 34, 31, 33 };
            int[][] chord =
            {
                new[] { 62, 65, 69, 74, 72, 69, 65, 64 },
                new[] { 58, 62, 65, 70, 69, 65, 62, 60 },
                new[] { 55, 58, 62, 67, 65, 62, 58, 57 },
                new[] { 57, 61, 64, 69, 67, 64, 61, 59 }
            };
            double eighth = beat * 0.5, sixteenth = beat * 0.25;
            for (int bar = 0; bar < bars; bar++)
            {
                int c = (bar / 2) % 4;
                double t0 = bar * 4 * beat;
                // the toll, on the first of every other bar
                if (bar % 2 == 0)
                {
                    Bell(y, (int)(t0 * Rate), Hz(root[c] + 12), 0.34, 0.9, 2.76, 3.2);
                    Bell(y, (int)(t0 * Rate), Hz(root[c]), 0.26, 0.7, 1.41, 2.0);
                }
                // the ostinato, in eighths; the second time through each chord it is an octave up and quieter
                for (int k = 0; k < 8; k++)
                {
                    int note = chord[c][k] + (bar % 2 == 1 && k >= 4 ? 12 : 0);
                    double amp = (k % 2 == 0 ? 0.17 : 0.11) * (bar >= 8 ? 1.0 : 0.8);
                    Bell(y, (int)((t0 + k * eighth) * Rate), Hz(note), amp, 4.5, 3.5, 1.6);
                }
                // drums: the long-short-long of something very large swimming
                Drum(y, (int)(t0 * Rate), 0.5, 110, 46, rnd);
                Drum(y, (int)((t0 + beat * 1.5) * Rate), 0.34, 100, 50, rnd);
                Drum(y, (int)((t0 + beat * 3.0) * Rate), 0.42, 105, 48, rnd);
                if (bar >= 4) Drum(y, (int)((t0 + beat * 3.5) * Rate), 0.26, 150, 70, rnd);
                if (bar % 4 == 3) for (int k = 0; k < 4; k++) Drum(y, (int)((t0 + beat * 3.0 + k * sixteenth) * Rate), 0.2 + 0.06 * k, 170, 80, rnd);
                // the glass, over the second half
                if (bar >= 8)
                    for (int k = 0; k < 16; k++)
                    {
                        if ((k * 5 + bar) % 3 == 1) continue;
                        int note = chord[c][(k * 3 + bar) % 8] + 24;
                        Bell(y, (int)((t0 + k * sixteenth) * Rate), Hz(note), 0.045, 9.0, 2.0, 0.8);
                    }
            }
            // the drone under it all: the root and its fifth, a little rough, breathing with the bars
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)Rate;
                int bar = (int)(t / (4 * beat));
                if (bar >= bars) bar = bars - 1;
                double into = t / (4 * beat) - bar;
                int c = (bar / 2) % 4;
                // a quick cross-over at the bar line where the chord changes, so it does not click
                double edge = Math.Min(1.0, Math.Min(into, 1.0 - into) * 40.0);
                double f = Hz(root[c] - 12);
                double v = Math.Sin(Tau * f * t) + 0.5 * Math.Sin(Tau * f * 2.0 * t + 0.6 * Math.Sin(Tau * 0.21 * t)) + 0.3 * Math.Sin(Tau * f * 3.0 * t) + 0.45 * Math.Sin(Tau * f * 1.5 * t);
                double breath = 0.75 + 0.25 * Math.Sin(Tau * t / (8 * beat));
                y[i] += (float)(0.085 * v * breath * (0.35 + 0.65 * edge));
            }
            Normalise(y, 0.82f);
            return y;
        }

        static float[] MakeRoar()
        {
            int n = (int)(Rate * 2.6);
            var y = new float[n];
            var rnd = new System.Random(977);
            double ph1 = 0, ph2 = 0, ph3 = 0, lpn = 0;
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)Rate;
                double env = Math.Min(1.0, t * 9.0) * Math.Exp(-Math.Max(0.0, t - 0.5) * 1.7);
                // a great voice falling, with a rattle in it; and a bell cluster struck at the front
                double f = 150.0 * Math.Exp(-t * 0.5) + 30.0 * Math.Sin(Tau * 5.5 * t) * Math.Min(1.0, t * 2.0);
                ph1 += Tau * f / Rate; ph2 += Tau * f * 1.498 / Rate; ph3 += Tau * f * 0.5 / Rate;
                double growl = Math.Sin(ph1 + 2.2 * Math.Sin(ph3)) + 0.6 * Math.Sin(ph2 + 1.4 * Math.Sin(ph1)) + 0.7 * Math.Sin(ph3);
                double rattle = 0.6 + 0.4 * Math.Sign(Math.Sin(Tau * 31.0 * t));
                lpn += ((rnd.NextDouble() * 2.0 - 1.0) - lpn) * 0.18;
                double hiss = lpn * 1.3 * Math.Exp(-t * 1.2);
                double bells = (Math.Sin(Tau * 587.3 * t) + 0.7 * Math.Sin(Tau * 880.0 * 1.19 * t) + 0.5 * Math.Sin(Tau * 1396.9 * t)) * Math.Exp(-t * 2.4) * 0.35;
                y[i] = (float)(env * (growl * rattle * 0.5 + hiss) + bells * Math.Min(1.0, t * 200.0));
            }
            // an echo, as if off the sea bed
            int delay = (int)(Rate * 0.23);
            for (int i = delay; i < n; i++) y[i] += y[i - delay] * 0.33f;
            // nothing left hanging at the end
            int tail = Rate / 5;
            for (int i = 0; i < tail && i < n; i++) y[n - 1 - i] *= i / (float)tail;
            Normalise(y, 0.9f);
            return y;
        }

        static void Normalise(float[] y, float peak)
        {
            float m = 0.0001f;
            for (int i = 0; i < y.Length; i++) { float a = Math.Abs(y[i]); if (a > m) m = a; }
            float k = peak / m;
            for (int i = 0; i < y.Length; i++) y[i] *= k;
        }

        // ------------------------------------------------------------------ the mix (main thread)
        struct Want { public bool on; public int phase; public float endFade; }

        static Want Read()
        {
            var w = new Want();
            if (Current.ProgramState != ProgramState.Playing || Find.Maps == null || OpenSeasMod.Settings.fightMusic <= 0.001f || GodAudio.Wanted) return w;
            foreach (Map map in Find.Maps)
            {
                LeviathanSea l = LeviathanSea.For(map);
                if (l != null && l.active && l.roseOnce && l.mode != LeviathanSea.Mode.Passing) return w;      // the whale's score wins
                FeederSea f = FeederSea.For(map);
                if (f != null && f.active && f.kind == FeederSea.Kind.Fight) return w;                         // and the Feeder's
            }
            foreach (Map map in Find.Maps)
            {
                EnvoySea s = EnvoySea.For(map);
                if (s == null || !s.active || !s.angry) continue;
                w.on = true;
                w.phase = s.phase;
                w.endFade = 1f;
                if (s.mode == EnvoySea.Mode.Flee) w.endFade = Mathf.Clamp01(1f - s.modeTick / 500f);
                if (s.mode == EnvoySea.Mode.Dying) w.endFade = Mathf.Clamp01(1f - s.modeTick / 190f);
                if (Find.CurrentMap != map) w.endFade *= 0.4f;
                break;
            }
            return w;
        }

        static void EnsureObject()
        {
            if (obj != null) return;
            obj = new GameObject("OS_EnvoyMusic");
            UnityEngine.Object.DontDestroyOnLoad(obj);
            src = obj.AddComponent<AudioSource>();
            src.loop = true;
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            src.ignoreListenerVolume = true;
            src.ignoreListenerPause = true;
            src.priority = 0;
            lp = obj.AddComponent<AudioLowPassFilter>();
            GameObject o2 = new GameObject("OS_EnvoyRoar");
            UnityEngine.Object.DontDestroyOnLoad(o2);
            fx = o2.AddComponent<AudioSource>();
            fx.loop = false;
            fx.playOnAwake = false;
            fx.spatialBlend = 0f;
            fx.ignoreListenerPause = true;
            fx.priority = 0;
        }

        static void Update()
        {
            // what the background thread has finished becomes clips here
            if (roarClip == null && roar != null)
            {
                float[] r = roar;
                AudioClip c = AudioClip.Create("OS_Envoy_Roar", r.Length, 1, Rate, false);
                if (c != null && c.SetData(r, 0)) roarClip = c;
                roar = null;
            }
            if (clip == null && score != null)
            {
                float[] sc = score;
                AudioClip c = AudioClip.Create("OS_Envoy_Fight", sc.Length, 1, Rate, false);
                if (c != null && c.SetData(sc, 0)) clip = c;
                score = null;
            }
            if (roarWanted)
            {
                if (Time.realtimeSinceStartup - roarAsked > 4f) roarWanted = false;
                else if (roarClip != null)
                {
                    roarWanted = false;
                    EnsureObject();
                    fx.clip = roarClip;
                    fx.volume = Mathf.Clamp01(Prefs.VolumeGame * Prefs.VolumeMaster);
                    fx.pitch = UnityEngine.Random.Range(0.94f, 1.04f);
                    fx.time = 0f;
                    fx.Play();
                }
            }

            Want w = Read();
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (w.on && !playing) Start();
            if (!playing) return;
            float targetFade = w.on ? w.endFade : 0f;
            fade = Mathf.MoveTowards(fade, targetFade, dt * (targetFade > fade ? 0.5f : 0.3f));
            if (!w.on && fade <= 0.001f) { Stop(); return; }
            // it opens up as the fight goes on
            float wantCut = !w.on ? 300f : w.phase <= 1 ? 2600f : w.phase == 2 ? 7000f : 22000f;
            float wantPitch = !w.on || w.phase <= 1 ? 1f : w.phase == 2 ? 1.03f : 1.07f;
            cutoff = Mathf.Exp(Mathf.MoveTowards(Mathf.Log(cutoff), Mathf.Log(Mathf.Max(200f, wantCut)), dt * 1.6f));
            pitch = Mathf.MoveTowards(pitch, wantPitch, dt * 0.02f);
            duck = Mathf.MoveTowards(duck, 1f, dt * 0.5f);
            bool paused = Find.TickManager != null && Find.TickManager.Paused;
            pauseK = Mathf.MoveTowards(pauseK, paused ? 0.45f : 1f, dt * 1.5f);
            src.volume = Prefs.VolumeMusic * Prefs.VolumeMaster * OpenSeasMod.Settings.fightMusic * fade * duck * pauseK;
            src.pitch = pitch;
            if (lp != null) { lp.cutoffFrequency = cutoff; lp.lowpassResonanceQ = cutoff < 3000f ? 1.4f : 1f; }
            if (Time.realtimeSinceStartup >= nextSilence && Find.MusicManagerPlay != null)
            {
                nextSilence = Time.realtimeSinceStartup + 5f;
                Find.MusicManagerPlay.ForceFadeoutAndSilenceFor(12f, 2f, true);
            }
        }

        static void Start()
        {
            Prepare();
            if (clip == null) return;       // not worked out yet: it comes in when it is
            EnsureObject();
            src.clip = clip;
            src.pitch = 1f;
            src.volume = 0f;
            src.time = 0f;
            src.Play();
            fade = 0f; duck = 1f; cutoff = 500f; pitch = 1f;
            if (lp != null) lp.cutoffFrequency = cutoff;
            nextSilence = 0f;
            playing = true;
        }

        static void Stop()
        {
            if (src != null && src.isPlaying) src.Stop();
            playing = false;
            fade = 0f;
        }
    }
}
