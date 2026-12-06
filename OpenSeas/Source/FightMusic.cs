// The Devil Whale's fight music: Phase 1 for the first fight, Phase 2 for the Scarred one. Not a track laid over
// the game - it is mixed live from the fight itself:
//  - It rises out of the sea with the whale: it starts on the roar as a muffled rumble and opens up over a few
//    seconds as the body heaves out of the water.
//  - Whenever the whale is under the surface (stalking beneath its prey, diving, passing) the music is under water
//    too: low-passed and dulled; when it bursts back out, so does the music.
//  - It breathes with the hits: roars, slams and splashes duck it for a moment (like a sidechain), so the whale is
//    always heard over its own score.
//  - It quickens as the end nears: the track is time-stretched (pitch kept, WSOLA) into faster versions in the
//    background, and the mix crossfades onward, at the same point in the music, as the whale's health falls -
//    toward the 50% where it flees in the first fight, toward death in the Scarred one.
//  - Between attacks it sits back a little; in an attack it is at full strength. Paused, it drops back like the
//    game's own music. When the whale flees or dies, the music sinks with it.
// Vanilla music is held off for the length of the fight.
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class FightMusic
    {
        static readonly float[] Tempos = { 1f, 1.08f, 1.17f, 1.28f };

        class Track
        {
            public string file;
            public AudioClip baseClip;
            public float[] pcm;                          // interleaved, for stretching (freed when done)
            public int ch, freq, frames;
            public AudioClip[] clips = new AudioClip[Tempos.Length];
            public readonly object gate = new object();
            public float[][] ready = new float[Tempos.Length][];  // stretched, waiting for the main thread
            public bool building, failed;
        }

        static readonly Dictionary<int, Track> tracks = new Dictionary<int, Track>();
        static GameObject[] objs = new GameObject[2];
        static AudioSource[] src = new AudioSource[2];
        static AudioLowPassFilter[] lp = new AudioLowPassFilter[2];
        static int cur = 0;                      // which source leads
        static int curTempo = 0, curPhase = 0;
        static float fade = 0f;                  // 0..1 master fade of the whole score
        static float xfade = 1f;                 // 0..1 crossfade progress toward src[cur]
        static float cutoff = 22000f, duck = 1f, sit = 1f, pauseK = 1f;
        static float nextSilence;
        static bool playing;

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                h.Patch(AccessTools.Method(typeof(Root), "Update"), null, new HarmonyMethod(typeof(FightMusic), "Root_Update_Post"));
                notes.Add("fight music: ready");
            }
            catch (Exception e) { Log.Error("[Open Seas] fight music setup: " + e); notes.Add("fight music: FAILED"); }
        }

        static void Root_Update_Post()
        {
            try { Update(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] fight music: " + e, 81223040); }
        }

        // A roar or a blow: the music gives way for a moment.
        public static void Duck(float depth)
        {
            duck = Mathf.Min(duck, 1f - depth);
        }

        // Called on arrival so the track is decoded (and the faster versions are being made) before the fight.
        public static void Prepare(bool scarred)
        {
            try { Get(scarred ? 2 : 1); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] fight music load: " + e, 81223041); }
        }

        static string Dir()
        {
            OpenSeasMod m = LoadedModManager.GetMod<OpenSeasMod>();
            return m == null ? null : Path.Combine(m.Content.RootDir, "Music");
        }

        static Track Get(int phase)
        {
            Track t;
            if (tracks.TryGetValue(phase, out t)) return t;
            t = new Track();
            tracks[phase] = t;
            string dir = Dir();
            t.file = dir == null ? null : Path.Combine(dir, "DevilWhale_Phase" + phase + ".mp3");
            if (t.file == null || !File.Exists(t.file)) { t.failed = true; Log.Warning("[Open Seas] fight music missing: " + t.file); return t; }
            t.baseClip = AudioClip.LoadFromFile(t.file);
            if (t.baseClip == null || t.baseClip.samples <= 0) { t.failed = true; Log.Warning("[Open Seas] fight music could not be decoded: " + t.file); return t; }
            t.baseClip.name = "OS_DevilWhale_Phase" + phase;
            t.clips[0] = t.baseClip;
            t.ch = t.baseClip.channels; t.freq = t.baseClip.frequency; t.frames = t.baseClip.samples;
            // The faster versions: made off the main thread.
            float[] pcm = new float[t.frames * t.ch];
            if (t.baseClip.GetData(pcm, 0))
            {
                t.pcm = pcm;
                t.building = true;
                Track tt = t;
                var th = new Thread(() => Build(tt));
                th.IsBackground = true;
                th.Priority = System.Threading.ThreadPriority.BelowNormal;
                th.Start();
            }
            Log.Message("[Open Seas] fight music " + phase + ": " + (t.frames / (float)t.freq).ToString("0.0") + "s, " + t.ch + " ch, " + t.freq + " Hz"
                + (t.pcm == null ? " (no sample access: tempo via pitch)" : ""));
            return t;
        }

        static void Build(Track t)
        {
            try
            {
                for (int k = 1; k < Tempos.Length; k++)
                {
                    float[] y = Stretch(t.pcm, t.ch, Tempos[k]);
                    lock (t.gate) t.ready[k] = y;
                }
            }
            catch (Exception e) { Log.Warning("[Open Seas] fight music stretch failed: " + e.Message); }
            finally { t.pcm = null; t.building = false; }
        }

        // Pitch-preserving time stretch (WSOLA): overlapping Hann-windowed grains taken from the input at
        // `tempo` times the output rate, each one nudged (within a few ms) to where it best continues the last.
        static float[] Stretch(float[] x, int ch, float tempo)
        {
            int n = x.Length / ch;
            const int N = 2048, Hs = N / 2, Tol = 384;
            var win = new float[N];
            for (int i = 0; i < N; i++) win[i] = 0.5f - 0.5f * Mathf.Cos(2f * Mathf.PI * i / N);
            var m = new float[n];
            for (int i = 0; i < n; i++) { float s = 0f; for (int c = 0; c < ch; c++) s += x[i * ch + c]; m[i] = s; }
            int outN = (int)(n / tempo);
            var y = new float[(outN + N) * ch];
            int prev = 0;
            for (int k = 0; ; k++)
            {
                int o = k * Hs;
                if (o + N > outN) break;
                int pos;
                if (k == 0) pos = 0;
                else
                {
                    int natural = prev + Hs;
                    int target = (int)(o * tempo);
                    int lo = Math.Max(0, target - Tol), hi = Math.Min(n - N - 1, target + Tol);
                    if (natural + Hs >= n || lo > hi) break;
                    int best = Math.Min(Math.Max(target, lo), hi);
                    float bs = float.MinValue;
                    for (int p = lo; p <= hi; p += 4)
                    {
                        float s = 0f;
                        for (int j = 0; j < Hs; j += 4) s += m[p + j] * m[natural + j];
                        if (s > bs) { bs = s; best = p; }
                    }
                    int c0 = best;
                    bs = float.MinValue;
                    for (int p = Math.Max(lo, c0 - 3); p <= Math.Min(hi, c0 + 3); p++)
                    {
                        float s = 0f;
                        for (int j = 0; j < Hs; j += 2) s += m[p + j] * m[natural + j];
                        if (s > bs) { bs = s; best = p; }
                    }
                    pos = best;
                }
                for (int j = 0; j < N; j++)
                {
                    float w = win[j];
                    int yi = (o + j) * ch, xi = (pos + j) * ch;
                    for (int c = 0; c < ch; c++) y[yi + c] += w * x[xi + c];
                }
                prev = pos;
            }
            var r = new float[outN * ch];
            Array.Copy(y, r, r.Length);
            return r;
        }

        // Finished stretches become clips, one per frame (main thread only).
        static void Adopt(Track t)
        {
            for (int k = 1; k < Tempos.Length; k++)
            {
                if (t.clips[k] != null) continue;
                float[] y;
                lock (t.gate) { y = t.ready[k]; t.ready[k] = null; }
                if (y == null) continue;
                AudioClip c = AudioClip.Create(t.baseClip.name + "_x" + Tempos[k].ToString("0.00"), y.Length / t.ch, t.ch, t.freq, false);
                if (c != null && c.SetData(y, 0)) t.clips[k] = c;
                return;
            }
        }

        // ------------------------------------------------------------------ the live mix
        struct Want { public bool on; public int phase; public float progress, cutoff, sit, endFade; public bool last; }

        static Want Read()
        {
            var w = new Want();
            if (Current.ProgramState != ProgramState.Playing || Find.Maps == null || OpenSeasMod.Settings.fightMusic <= 0.001f || GodAudio.Wanted) return w;     // God's theme has the floor
            foreach (Map map in Find.Maps)
            {
                LeviathanSea s = LeviathanSea.For(map);
                if (s == null || !s.active || !s.roseOnce || s.mode == LeviathanSea.Mode.Passing) continue;
                w.on = true;
                w.phase = s.scarredRun ? 2 : 1;
                float hp = s.headPawn != null && s.headPawn.health != null ? s.headPawn.health.summaryHealth.SummaryHealthPercent : 1f;
                w.progress = s.scarredRun ? Mathf.Clamp01(1f - hp) : Mathf.Clamp01((1f - hp) / 0.5f);
                w.last = s.scarredRun && hp < 0.1f;
                bool under = s.mode == LeviathanSea.Mode.StalkUnder || s.mode == LeviathanSea.Mode.Diving || s.surface < 0.12f;
                w.cutoff = under ? 750f : 22000f;
                if (s.mode == LeviathanSea.Mode.Rising) w.cutoff = Mathf.Lerp(380f, 22000f, Mathf.Clamp01(s.modeTick / 200f));
                w.sit = s.mode == LeviathanSea.Mode.Circling ? 0.82f : 1f;
                w.endFade = 1f;
                if (s.mode == LeviathanSea.Mode.Diving) { w.endFade = Mathf.Clamp01(1f - s.modeTick / 480f); w.cutoff = Mathf.Lerp(750f, 260f, s.modeTick / 480f); }
                if (s.mode == LeviathanSea.Mode.Dying)
                {
                    w.progress = 1f;
                    if (s.modeTick > 200) { float k = Mathf.Clamp01((s.modeTick - 200) / 520f); w.endFade = 1f - k; w.cutoff = Mathf.Lerp(22000f, 300f, Mathf.Sqrt(k)); }
                }
                if (!CareyMusic.Heard(map)) { w.sit *= 0.35f; w.cutoff = Mathf.Min(w.cutoff, 1200f); }
                break;
            }
            return w;
        }

        static void Update()
        {
            Want w = Read();
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            foreach (Track t in tracks.Values) if (!t.failed) Adopt(t);

            if (w.on && !playing) Start(w.phase);
            if (!playing) return;
            if (w.on && w.phase != curPhase) { Stop(); Start(w.phase); }
            Track tr;
            tracks.TryGetValue(curPhase, out tr);
            if (tr == null || tr.failed) { Stop(); return; }

            // Master fade: in when the fight is on, out (and stop) when it is over.
            float targetFade = w.on ? w.endFade : 0f;
            fade = Mathf.MoveTowards(fade, targetFade, dt * (targetFade > fade ? 0.6f : 0.25f));
            if (!w.on && fade <= 0.001f) { Stop(); return; }

            // Tempo: steps up as the end nears.
            int want = 0;
            if (w.progress >= 0.3f) want = 1;
            if (w.progress >= 0.6f) want = 2;
            if (w.progress >= 0.85f || w.last) want = 3;
            if (want > curTempo && xfade >= 1f)
            {
                int k = want;
                while (k > curTempo && tr.clips[k] == null) k--;
                if (k > curTempo) SwitchTo(tr, k);
                else if (tr.clips[want] == null && tr.pcm == null && !tr.building && tr.clips[1] == null)
                {
                    // No sample access at all: fall back to a gentle pitch rise.
                    float pitch = Tempos[want];
                    src[cur].pitch = Mathf.MoveTowards(src[cur].pitch, pitch, dt * 0.02f);
                }
            }
            xfade = Mathf.MoveTowards(xfade, 1f, dt / 0.35f);

            // The mix.
            cutoff = Mathf.Exp(Mathf.MoveTowards(Mathf.Log(cutoff), Mathf.Log(Mathf.Max(200f, w.on ? w.cutoff : 300f)), dt * 2.2f));
            duck = Mathf.MoveTowards(duck, 1f, dt * 0.55f);
            sit = Mathf.MoveTowards(sit, w.on ? w.sit : sit, dt * 0.4f);
            bool paused = Find.TickManager != null && Find.TickManager.Paused;
            pauseK = Mathf.MoveTowards(pauseK, paused ? 0.45f : 1f, dt * 1.5f);
            float vol = Prefs.VolumeMusic * Prefs.VolumeMaster * OpenSeasMod.Settings.fightMusic * fade * duck * sit * pauseK;
            for (int i = 0; i < 2; i++)
            {
                if (src[i] == null) continue;
                float share = i == cur ? xfade : 1f - xfade;
                src[i].volume = vol * Mathf.Sqrt(Mathf.Clamp01(share));
                if (lp[i] != null) { lp[i].cutoffFrequency = cutoff; lp[i].lowpassResonanceQ = cutoff < 2000f ? 1.6f : 1f; }
                if (i != cur && xfade >= 1f && src[i].isPlaying) src[i].Stop();
            }

            // Hold off the game's own music.
            if (Time.realtimeSinceStartup >= nextSilence && Find.MusicManagerPlay != null)
            {
                nextSilence = Time.realtimeSinceStartup + 5f;
                Find.MusicManagerPlay.ForceFadeoutAndSilenceFor(12f, 2f, true);
            }
        }

        static void Ensure()
        {
            for (int i = 0; i < 2; i++)
            {
                if (objs[i] != null) continue;
                objs[i] = new GameObject("OS_FightMusic" + i);
                UnityEngine.Object.DontDestroyOnLoad(objs[i]);
                src[i] = objs[i].AddComponent<AudioSource>();
                src[i].loop = true;
                src[i].playOnAwake = false;
                src[i].spatialBlend = 0f;
                src[i].ignoreListenerVolume = true;
                src[i].ignoreListenerPause = true;
                src[i].priority = 0;
                lp[i] = objs[i].AddComponent<AudioLowPassFilter>();
                lp[i].cutoffFrequency = 22000f;
            }
        }

        static void Start(int phase)
        {
            Track t = Get(phase);
            if (t.failed || t.baseClip == null) return;
            Ensure();
            curPhase = phase; curTempo = 0; cur = 0; xfade = 1f;
            fade = 0f; duck = 1f; sit = 1f; cutoff = 380f;
            src[0].clip = t.baseClip; src[0].pitch = 1f; src[0].volume = 0f;
            src[0].time = 0f;
            src[0].Play();
            if (src[1].isPlaying) src[1].Stop();
            playing = true;
            nextSilence = 0f;
        }

        static void SwitchTo(Track t, int k)
        {
            AudioSource from = src[cur];
            int next = 1 - cur;
            AudioSource to = src[next];
            // The same moment in the music, in the faster version's time.
            float pos = from.time * Tempos[curTempo];
            AudioClip c = t.clips[k];
            to.clip = c;
            to.pitch = 1f;
            to.volume = 0f;
            float at = pos / Tempos[k];
            if (at >= c.length - 0.05f) at = 0f;
            to.time = at;
            to.Play();
            cur = next; curTempo = k; xfade = 0f;
        }

        static void Stop()
        {
            for (int i = 0; i < 2; i++) if (src[i] != null && src[i].isPlaying) src[i].Stop();
            playing = false; curPhase = 0; curTempo = 0; fade = 0f;
        }
    }
}
