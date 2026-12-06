// The Beachcomber's two tunes, mixed live the way FeederMusic mixes the Feeder's:
//   Music\Crab_Rave.wav   - what he dances to: 124 beats a minute, a marimba hook over a four-on-the-floor kick, and
//                           claw-clicks where a drummer would put the hi-hat;
//   Music\Crab_Fight.wav  - the same hook, angrier and faster (140), for when you have hurt him.
// Both are made by Source\AudioGen\CrabAudio.ps1 (16-bit PCM, loops without a seam) and read here directly.
//
// The rave tune starts when he starts to dance and the dance is tied to it: CrabSea.Beat asks this class how far
// into the tune the player is, so claws, sway, lights and crablings land on the beat - and since the tune goes on
// playing while the game is paused (quieter), so does the dance. The fight tune goes muffled while he is under the
// sand and sinks away when he flees or dies. God's theme, the Devil Whale's score and the Feeder's all take the
// floor from him. The volume follows the fight-music setting.
using System;
using System.IO;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class CrabMusic
    {
        public const float RaveBpm = 124f, FightBpm = 140f;

        static GameObject obj;
        static AudioSource src;
        static AudioLowPassFilter lp;
        static AudioClip rave, fight;
        static bool raveTried, fightTried, playing, playingFight;
        static float fade, cutoff = 22000f, duck = 1f, pauseK = 1f, nextSilence;
        static CrabSea owner;

        public static void Patch(Harmony h)
        {
            h.Patch(AccessTools.Method(typeof(Root), "Update"), null, new HarmonyMethod(typeof(CrabMusic), "Root_Update_Post"));
        }

        static void Root_Update_Post()
        {
            try { Update(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] crab music: " + e, 81223204); }
        }

        public static void Duck(float depth) { duck = Mathf.Min(duck, 1f - Mathf.Clamp01(depth)); }

        // Read ahead of time (as he wades in), so the first beat is not late.
        public static void Prepare(bool fightTrack)
        {
            try { if (fightTrack) LoadFight(); else LoadRave(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] crab music load: " + e, 81223205); }
        }

        static void LoadRave() { if (rave == null && !raveTried) { raveTried = true; rave = LoadWav("Crab_Rave.wav", "OS_Crab_Rave"); } }
        static void LoadFight() { if (fight == null && !fightTried) { fightTried = true; fight = LoadWav("Crab_Fight.wav", "OS_Crab_Fight"); } }

        static AudioClip LoadWav(string name, string clipName)
        {
            OpenSeasMod m = LoadedModManager.GetMod<OpenSeasMod>();
            if (m == null) return null;
            string file = Path.Combine(Path.Combine(m.Content.RootDir, "Music"), name);
            if (!File.Exists(file)) { Log.Warning("[Open Seas] crab music missing: " + file); return null; }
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
            if (dataAt < 0 || bits != 16 || ch < 1) { Log.Warning("[Open Seas] crab music is not 16-bit PCM: " + file); return null; }
            int n = dataLen / 2;
            var y = new float[n];
            for (int i = 0; i < n; i++) y[i] = BitConverter.ToInt16(d, dataAt + i * 2) / 32768f;
            AudioClip c = AudioClip.Create(clipName, n / ch, ch, rate, false);
            if (c == null || !c.SetData(y, 0)) return null;
            return c;
        }

        // How far into the rave tune the player is, in beats - if it is this crab's rave that is playing.
        public static bool BeatFor(CrabSea s, out float beat)
        {
            beat = 0f;
            if (!playing || playingFight || owner != s || src == null || src.clip == null || !src.isPlaying) return false;
            beat = src.time * RaveBpm / 60f;
            return true;
        }

        struct Want { public bool on, fight; public float cutoff, endFade; public CrabSea sea; }

        static Want Read()
        {
            var w = new Want();
            if (Current.ProgramState != ProgramState.Playing || Find.Maps == null || OpenSeasMod.Settings.fightMusic <= 0.001f || GodAudio.Wanted) return w;
            foreach (Map map in Find.Maps)
            {
                LeviathanSea l = LeviathanSea.For(map);
                if (l != null && l.active && l.roseOnce && l.mode != LeviathanSea.Mode.Passing) return w;
                FeederSea f = FeederSea.For(map);
                if (f != null && f.active && f.kind == FeederSea.Kind.Fight) return w;
            }
            foreach (Map map in Find.Maps)
            {
                CrabSea s = CrabSea.For(map);
                if (s == null || !s.active) continue;
                if (s.visit == CrabSea.Visit.Fight)
                {
                    if (!s.foePlayer) continue;                    // his quarrel with someone else is not your music
                    w.on = true; w.fight = true; w.sea = s; w.endFade = 1f; w.cutoff = 22000f;
                    if (s.mode == CrabSea.Mode.BurrowDown || s.mode == CrabSea.Mode.Burrowed) w.cutoff = 600f;
                    if (s.mode == CrabSea.Mode.Flee || s.mode == CrabSea.Mode.Sink) { w.endFade = 0f; w.cutoff = 900f; }
                    if (s.mode == CrabSea.Mode.Dying) { w.endFade = Mathf.Clamp01(1f - s.modeTick / 200f); w.cutoff = Mathf.Lerp(22000f, 400f, Mathf.Clamp01(s.modeTick / 200f)); }
                }
                else if (s.Raving)
                {
                    w.on = true; w.fight = false; w.sea = s; w.cutoff = 22000f;
                    w.endFade = Mathf.Clamp01((s.modeLen - s.modeTick) / 260f);
                }
                else continue;
                if (!CareyMusic.Heard(map)) { w.endFade *= 0.3f; w.cutoff = Mathf.Min(w.cutoff, 1200f); }
                break;
            }
            return w;
        }

        static void Update()
        {
            Want w = Read();
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (w.on && (!playing || playingFight != w.fight || owner != w.sea)) Start(w);
            if (!playing) return;
            float targetFade = w.on ? w.endFade : 0f;
            fade = Mathf.MoveTowards(fade, targetFade, dt * (targetFade > fade ? (playingFight ? 0.6f : 1.5f) : 0.4f));
            if (!w.on && fade <= 0.001f) { Stop(); return; }
            cutoff = Mathf.Exp(Mathf.MoveTowards(Mathf.Log(cutoff), Mathf.Log(Mathf.Max(200f, w.on ? w.cutoff : 500f)), dt * 2.4f));
            duck = Mathf.MoveTowards(duck, 1f, dt * 0.6f);
            bool paused = Find.TickManager != null && Find.TickManager.Paused;
            pauseK = Mathf.MoveTowards(pauseK, paused ? 0.5f : 1f, dt * 1.5f);
            src.volume = Prefs.VolumeMusic * Prefs.VolumeMaster * OpenSeasMod.Settings.fightMusic * fade * duck * pauseK * (playingFight ? 1f : 0.9f);
            if (lp != null) { lp.cutoffFrequency = cutoff; lp.lowpassResonanceQ = cutoff < 2000f ? 1.5f : 1f; }
            if (Time.realtimeSinceStartup >= nextSilence && Find.MusicManagerPlay != null)
            {
                nextSilence = Time.realtimeSinceStartup + 5f;
                Find.MusicManagerPlay.ForceFadeoutAndSilenceFor(12f, 2f, true);
            }
        }

        static void Start(Want w)
        {
            if (w.fight) LoadFight(); else LoadRave();
            AudioClip use = w.fight ? fight : rave;
            if (use == null) return;
            if (obj == null)
            {
                obj = new GameObject("OS_CrabMusic");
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
            // the rave comes in at once (the dance starts on its first beat); the fight swells up
            fade = w.fight ? 0f : 0.6f; duck = 1f; cutoff = w.fight ? 500f : 22000f;
            if (lp != null) lp.cutoffFrequency = cutoff;
            nextSilence = 0f;
            playing = true; playingFight = w.fight; owner = w.sea;
        }

        static void Stop()
        {
            if (src != null && src.isPlaying) src.Stop();
            playing = false;
            fade = 0f;
            owner = null;
        }
    }
}
