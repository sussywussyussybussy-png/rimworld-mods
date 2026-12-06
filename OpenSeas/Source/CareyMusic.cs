// Mother Carey's music (Design/briefs/mother-carey.md, section 7), played straight from the WAV files in Music\,
// the same way the Beachcomber's is (CrabMusic.cs):
//
//   Carey_Fair.wav     - the fair-weather fight: YAR, looped (Source\AudioGen\CareyYar.ps1 makes it from YAR.mp3).
//   Carey_Mourning.wav - YAR remixed for the mourning fight: slowed and lowered like a tape running down, muffled
//                        as if through the storm, in a long reverb over a storm rumble (also from CareyYar.ps1).
//   Carey_Wind.wav     - wind, on a second loop of its own: it rises and falls with her height, so you can hear
//                        where she is without looking (Source\AudioGen\CareyAudio.ps1 -WindOnly).
//
// The themes are several minutes long, so they are handed to Unity a piece at a time rather than all at once.
//
// When she marks a stoop the tune drops away under the wind and comes back after the hit. It yields to the bigger
// leviathans' music (the Devil Whale's, the Feeder's, the god's) and to the Beachcomber's fight, and follows the
// fight-music volume in the mod settings.
using System;
using System.IO;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class CareyMusic
    {
        static AudioClip fair, mourning, wind;
        static bool fairTried, mourningTried, windTried;
        static GameObject obj;
        static AudioSource src, air;
        static AudioLowPassFilter lp;
        static bool playing, playingMourning;
        static float fade, cutoff = 22000f, duck = 1f, pauseK = 1f, windVol, nextSilence;
        static CareySea owner;

        public static void Patch(Harmony h)
        {
            h.Patch(AccessTools.Method(typeof(Root), "Update"), null, new HarmonyMethod(typeof(CareyMusic), "Root_Update_Post"));
        }

        static void Root_Update_Post()
        {
            try { Update(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Mother Carey's music: " + e, 81223326); }
        }

        // gain: the two themes were mastered well below the other fight music (fair about -12 dB RMS, mourning about -16 dB
        // and muffled on top, against the crab's -10 and the Feeder's -6), so they are raised as they load; a soft limiter
        // above 0.7 rounds off the peaks that would otherwise clip.
        static AudioClip LoadWav(string name, string clipName, float gain)
        {
            OpenSeasMod m = LoadedModManager.GetMod<OpenSeasMod>();
            if (m == null) return null;
            string file = Path.Combine(Path.Combine(m.Content.RootDir, "Music"), name);
            if (!File.Exists(file)) { Log.Warning("[Open Seas] Mother Carey's music missing: " + file); return null; }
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
            if (dataAt < 0 || bits != 16 || ch < 1) { Log.Warning("[Open Seas] Mother Carey's music is not 16-bit PCM: " + file); return null; }
            int frames = dataLen / 2 / ch;
            AudioClip c = AudioClip.Create(clipName, frames, ch, rate, false);
            if (c == null) return null;
            const int Piece = 65536;                                   // frames at a time
            float[] y = new float[Piece * ch];
            for (int f0 = 0; f0 < frames; f0 += Piece)
            {
                int nf = Math.Min(Piece, frames - f0);
                if (nf * ch != y.Length) y = new float[nf * ch];
                int b = dataAt + f0 * ch * 2;
                for (int i = 0; i < y.Length; i++) y[i] = Loud(BitConverter.ToInt16(d, b + i * 2) / 32768f, gain);
                if (!c.SetData(y, f0)) return null;
            }
            return c;
        }

        static float Loud(float x, float gain)
        {
            x *= gain;
            float a = x < 0f ? -x : x;
            if (a <= 0.7f) return x;
            float s = 0.7f + 0.29f * (float)Math.Tanh((a - 0.7f) / 0.29f);
            return x < 0f ? -s : s;
        }

        struct Want { public bool on, mourning; public float cutoff, endFade, duck, height; public CareySea sea; }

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
                CrabSea c = CrabSea.For(map);
                if (c != null && c.active && c.visit == CrabSea.Visit.Fight && c.foePlayer) return w;
            }
            foreach (Map map in Find.Maps)
            {
                CareySea s = CareySea.For(map);
                if (s == null) continue;
                bool fighting = s.stage == CareySea.Fighting;
                bool going = s.stage == CareySea.Leaving && s.fight != CareySea.NoFight;
                if (!fighting && !going) continue;
                w.on = true; w.sea = s; w.mourning = s.fight == CareySea.Mourning;
                w.endFade = 1f; w.cutoff = 22000f; w.duck = 1f;
                w.height = Mathf.Clamp01(s.alt / 2f);
                if (going) { w.endFade = 0f; w.cutoff = 900f; }
                else if (s.act == CareySea.ADying) { float k = Mathf.Clamp01(s.actTick / 160f); w.endFade = 1f - k; w.cutoff = Mathf.Lerp(22000f, 400f, k); }
                else if (s.act == CareySea.AStoopFall || (s.act == CareySea.AStoopMark && s.actTick > 50)) { w.duck = 0.18f; w.cutoff = 1400f; w.height = 1f; }
                else if (s.Grounded) w.cutoff = 6000f;
                if (!Heard(map)) { w.endFade *= 0.3f; w.cutoff = Mathf.Min(w.cutoff, 1200f); }
                break;
            }
            return w;
        }

        // The fight is heard in full from its own sea and from the deck of any ship on it (a deck is a map of its own;
        // looking at it is not being somewhere else). From any other map it is distant: quiet and muffled.
        public static bool Heard(Map sea)
        {
            Map cur = Find.CurrentMap;
            if (cur == sea) return true;
            try
            {
                Pawn ship = Decks.ShipOf(cur);
                return ship != null && ship.Spawned && ship.Map == sea;
            }
            catch { return false; }
        }

        static void Update()
        {
            Want w = Read();
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (w.on && (!playing || playingMourning != w.mourning || owner != w.sea)) Start(w);
            if (!playing) return;
            float targetFade = w.on ? w.endFade : 0f;
            fade = Mathf.MoveTowards(fade, targetFade, dt * (targetFade > fade ? 0.5f : 0.35f));
            if (!w.on && fade <= 0.001f) { Stop(); return; }
            cutoff = Mathf.Exp(Mathf.MoveTowards(Mathf.Log(cutoff), Mathf.Log(Mathf.Max(200f, w.on ? w.cutoff : 500f)), dt * 2.4f));
            float wantDuck = w.on ? w.duck : 1f;
            duck = Mathf.MoveTowards(duck, wantDuck, dt * (wantDuck < duck ? 2.5f : 0.5f));
            bool paused = Find.TickManager != null && Find.TickManager.Paused;
            pauseK = Mathf.MoveTowards(pauseK, paused ? 0.5f : 1f, dt * 1.5f);
            float master = Prefs.VolumeMusic * Prefs.VolumeMaster * OpenSeasMod.Settings.fightMusic * pauseK;
            src.volume = master * fade * duck;
            if (lp != null) { lp.cutoffFrequency = cutoff; lp.lowpassResonanceQ = cutoff < 2000f ? 1.4f : 1f; }
            windVol = Mathf.MoveTowards(windVol, w.on ? 0.12f + 0.55f * w.height : 0f, dt * 0.8f);
            if (air != null) air.volume = master * fade * windVol;
            if (Time.realtimeSinceStartup >= nextSilence && Find.MusicManagerPlay != null)
            {
                nextSilence = Time.realtimeSinceStartup + 5f;
                Find.MusicManagerPlay.ForceFadeoutAndSilenceFor(12f, 2f, true);
            }
        }

        static void Start(Want w)
        {
            if (w.mourning) { if (mourning == null && !mourningTried) { mourningTried = true; mourning = LoadWav("Carey_Mourning.wav", "OS_Carey_Mourning", 2.4f); } }
            else if (fair == null && !fairTried) { fairTried = true; fair = LoadWav("Carey_Fair.wav", "OS_Carey_Fair", 1.7f); }
            if (wind == null && !windTried) { windTried = true; wind = LoadWav("Carey_Wind.wav", "OS_Carey_Wind", 1f); }
            AudioClip use = w.mourning ? mourning : fair;
            if (use == null) return;
            if (obj == null)
            {
                obj = new GameObject("OS_CareyMusic");
                UnityEngine.Object.DontDestroyOnLoad(obj);
                src = obj.AddComponent<AudioSource>();
                src.loop = true; src.playOnAwake = false; src.spatialBlend = 0f;
                src.ignoreListenerVolume = true; src.ignoreListenerPause = true; src.priority = 0;
                lp = obj.AddComponent<AudioLowPassFilter>();
                // the wind is on its own object, so the tune's filter does not muffle it
                var wo = new GameObject("OS_CareyWind");
                UnityEngine.Object.DontDestroyOnLoad(wo);
                air = wo.AddComponent<AudioSource>();
                air.loop = true; air.playOnAwake = false; air.spatialBlend = 0f;
                air.ignoreListenerVolume = true; air.ignoreListenerPause = true; air.priority = 1;
            }
            src.clip = use; src.pitch = 1f; src.volume = 0f; src.time = 0f; src.Play();
            if (air != null && wind != null && (air.clip != wind || !air.isPlaying)) { air.clip = wind; air.volume = 0f; air.Play(); }
            fade = 0f; duck = 1f; cutoff = 600f;
            if (lp != null) lp.cutoffFrequency = cutoff;
            nextSilence = 0f;
            playing = true; playingMourning = w.mourning; owner = w.sea;
        }

        static void Stop()
        {
            if (src != null && src.isPlaying) src.Stop();
            if (air != null && air.isPlaying) air.Stop();
            playing = false;
            fade = 0f; windVol = 0f;
            owner = null;
        }
    }
}
