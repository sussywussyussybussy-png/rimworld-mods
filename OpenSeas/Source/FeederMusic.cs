// The Feeder's fight score: its own track (Music\Feeder.mp3), mixed live the way
// FightMusic mixes the whale's (that class is wired to the whale alone, so this is a small mixer of its own on the
// same technique). It rises with the Feeder as a muffled rumble and opens up over a few seconds; it goes under water
// when the Feeder sinks to ram from below; it ducks under every roar and impact; it sinks away when the Feeder flees
// or dies. While a Devil Whale fight is on (any map) this one stays silent: the whale's score has the floor. The
// volume follows the "Devil Whale fight music" setting. If the whale's mixer has already decoded the track, its clip
// is borrowed instead of decoding a second copy.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class FeederMusic
    {
        static GameObject obj;
        static AudioSource src;
        static AudioLowPassFilter lp;
        static AudioClip clip;
        static bool loadTried, playing;
        static float fade, cutoff = 22000f, duck = 1f, pauseK = 1f, nextSilence;

        public static void Patch(Harmony h)
        {
            h.Patch(AccessTools.Method(typeof(Root), "Update"), null, new HarmonyMethod(typeof(FeederMusic), "Root_Update_Post"));
        }

        static void Root_Update_Post()
        {
            try { Update(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] feeder music: " + e, 81223104); }
        }

        public static void Duck(float depth) { duck = Mathf.Min(duck, 1f - Mathf.Clamp01(depth)); }

        // Decoded ahead of the fight (when it starts to hunt).
        public static void Prepare(bool scar = false)
        {
            try { Load(); if (scar) Load2(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] feeder music load: " + e, 81223105); }
        }

        static void Load()
        {
            if (clip != null || loadTried) return;
            loadTried = true;
            OpenSeasMod m = LoadedModManager.GetMod<OpenSeasMod>();
            if (m == null) return;
            string file = Path.Combine(Path.Combine(m.Content.RootDir, "Music"), "Feeder.mp3");
            if (!File.Exists(file)) { Log.Warning("[Open Seas] feeder music missing: " + file); return; }
            clip = AudioClip.LoadFromFile(file);
            if (clip == null || clip.samples <= 0) { clip = null; Log.Warning("[Open Seas] feeder music could not be decoded: " + file); return; }
            clip.name = "OS_Feeder_Fight";
        }

        // The second phase has a score of its own (Music\Feeder2.wav, made by Source\AudioGen\FeederMusic2.ps1):
        // 16-bit PCM, read here directly.
        static AudioClip clip2;
        static bool load2Tried, wantScar;

        static void Load2()
        {
            if (clip2 != null || load2Tried) return;
            load2Tried = true;
            OpenSeasMod m = LoadedModManager.GetMod<OpenSeasMod>();
            if (m == null) return;
            string file = Path.Combine(Path.Combine(m.Content.RootDir, "Music"), "Feeder2.wav");
            if (!File.Exists(file)) { Log.Warning("[Open Seas] second-phase feeder music missing: " + file); return; }
            byte[] d = File.ReadAllBytes(file);
            int ch = 1, rate = 44100, bits = 16, dataAt = -1, dataLen = 0;
            int p = 12;
            while (p + 8 <= d.Length)
            {
                string id = System.Text.Encoding.ASCII.GetString(d, p, 4);
                int len = BitConverter.ToInt32(d, p + 4);
                if (id == "fmt ") { ch = BitConverter.ToInt16(d, p + 10); rate = BitConverter.ToInt32(d, p + 12); bits = BitConverter.ToInt16(d, p + 22); }
                else if (id == "data") { dataAt = p + 8; dataLen = Math.Min(len, d.Length - dataAt); break; }
                p += 8 + len + (len & 1);
            }
            if (dataAt < 0 || bits != 16 || ch < 1) { Log.Warning("[Open Seas] second-phase feeder music is not 16-bit PCM: " + file); return; }
            int n = dataLen / 2;
            var y = new float[n];
            for (int i = 0; i < n; i++) y[i] = BitConverter.ToInt16(d, dataAt + i * 2) / 32768f;
            AudioClip c = AudioClip.Create("OS_Feeder_Fight2", n / ch, ch, rate, false);
            if (c != null && c.SetData(y, 0)) clip2 = c;
        }

        static AudioClip Pick() { return wantScar && clip2 != null ? clip2 : clip; }

        // FightMusic.tracks[2].baseClip, if the whale's mixer has it already.
        static AudioClip BorrowWhaleClip()
        {
            try
            {
                var dict = AccessTools.Field(typeof(FightMusic), "tracks").GetValue(null) as IDictionary;
                if (dict == null || !dict.Contains(2)) return null;
                object tr = dict[2];
                if (tr == null) return null;
                return Traverse.Create(tr).Field("baseClip").GetValue() as AudioClip;
            }
            catch { return null; }
        }

        struct Want { public bool on, scar; public float cutoff, endFade; }

        static Want Read()
        {
            var w = new Want();
            if (Current.ProgramState != ProgramState.Playing || Find.Maps == null || OpenSeasMod.Settings.fightMusic <= 0.001f || GodAudio.Wanted) return w;     // God's theme has the floor
            foreach (Map map in Find.Maps)
            {
                LeviathanSea l = LeviathanSea.For(map);
                if (l != null && l.active && l.roseOnce && l.mode != LeviathanSea.Mode.Passing) return new Want();     // the whale's score wins
            }
            foreach (Map map in Find.Maps)
            {
                FeederSea s = FeederSea.For(map);
                if (s == null || !s.active || s.kind != FeederSea.Kind.Fight) continue;
                w.on = true;
                w.scar = s.scarredRun;
                w.endFade = 1f;
                bool under = s.mode == FeederSea.Mode.RamDive || s.mode == FeederSea.Mode.HammerDive || s.surface < -0.2f;
                w.cutoff = under ? 700f : 22000f;
                if (s.mode == FeederSea.Mode.Rising) w.cutoff = Mathf.Lerp(360f, 22000f, Mathf.Clamp01(s.modeTick / 220f));
                if (s.mode == FeederSea.Mode.Escape) { w.endFade = Mathf.Clamp01(1f - s.modeTick / 600f); w.cutoff = Mathf.Lerp(700f, 250f, Mathf.Clamp01(s.modeTick / 600f)); }
                if (s.mode == FeederSea.Mode.Dying && s.modeTick > 200)
                {
                    float k = Mathf.Clamp01((s.modeTick - 200) / 560f);
                    w.endFade = 1f - k; w.cutoff = Mathf.Lerp(22000f, 280f, Mathf.Sqrt(k));
                }
                if (!CareyMusic.Heard(map)) { w.endFade *= 0.35f; w.cutoff = Mathf.Min(w.cutoff, 1200f); }
                break;
            }
            return w;
        }

        static void Update()
        {
            Want w = Read();
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (w.on) wantScar = w.scar;
            if (w.on && !playing) Start();
            else if (w.on && playing && src != null)
            {
                if (wantScar) Load2();
                AudioClip want = Pick();
                if (want != null && src.clip != want) { src.clip = want; src.time = 0f; src.Play(); }
            }
            if (!playing) return;
            float targetFade = w.on ? w.endFade : 0f;
            fade = Mathf.MoveTowards(fade, targetFade, dt * (targetFade > fade ? 0.5f : 0.25f));
            if (!w.on && fade <= 0.001f) { Stop(); return; }
            cutoff = Mathf.Exp(Mathf.MoveTowards(Mathf.Log(cutoff), Mathf.Log(Mathf.Max(200f, w.on ? w.cutoff : 300f)), dt * 2.2f));
            duck = Mathf.MoveTowards(duck, 1f, dt * 0.55f);
            bool paused = Find.TickManager != null && Find.TickManager.Paused;
            pauseK = Mathf.MoveTowards(pauseK, paused ? 0.45f : 1f, dt * 1.5f);
            src.volume = Prefs.VolumeMusic * Prefs.VolumeMaster * OpenSeasMod.Settings.fightMusic * fade * duck * pauseK;
            if (lp != null) { lp.cutoffFrequency = cutoff; lp.lowpassResonanceQ = cutoff < 2000f ? 1.6f : 1f; }
            if (Time.realtimeSinceStartup >= nextSilence && Find.MusicManagerPlay != null)
            {
                nextSilence = Time.realtimeSinceStartup + 5f;
                Find.MusicManagerPlay.ForceFadeoutAndSilenceFor(12f, 2f, true);
            }
        }

        static void Start()
        {
            Load();
            if (wantScar) Load2();
            AudioClip use = Pick();
            if (use == null) return;
            if (obj == null)
            {
                obj = new GameObject("OS_FeederMusic");
                UnityEngine.Object.DontDestroyOnLoad(obj);
                src = obj.AddComponent<AudioSource>();
                src.loop = true;
                src.playOnAwake = false;
                src.spatialBlend = 0f;
                src.ignoreListenerVolume = true;
                src.ignoreListenerPause = true;
                src.priority = 0;
                lp = obj.AddComponent<AudioLowPassFilter>();
            }
            src.clip = use;
            src.pitch = 1f;
            src.volume = 0f;
            src.time = 0f;
            src.Play();
            fade = 0f; duck = 1f; cutoff = 360f;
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
