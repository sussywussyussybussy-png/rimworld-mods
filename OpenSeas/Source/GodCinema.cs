// God's cutscenes, his sound, and what is put on the screen while he is here.
//
// A cutscene holds the game paused and takes the camera; he moves by the clock on the wall, not the game's (GodSea
// only draws what its fields say, and the script here writes them). Space skips. There are five: he arrives (the
// camera goes to the top of the map; the shell comes up over the border, then the shoulders, then the arms come down
// the sides; then he speaks his warning); he is called (the short version); the two interludes between the phases
// (in the second he goes mad and tears the suit off); and his end.
// The theme (Music\God.wav) fades in while he arrives. It is muffled while he only talks, opens up when the fight
// starts, runs slow or fast with whatever he has done to time, and faster in the third phase.
using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class GodCinema
    {
        public enum Kind { Arrive, Call, Second, Third, Death }

        static GodSea g;
        static Kind kind;
        static bool on;
        static float t, dur, bars;
        static int cue;
        static Vector3 camFrom;
        static float sizeFrom;
        static string sub;
        static float subUntil;
        public static float MusicFade;

        public static bool Busy { get { return on; } }
        public static bool Running(GodSea s) { return on && g == s; }
        public static float Progress { get { return on && dur > 0f ? Mathf.Clamp01(t / dur) : 0f; } }

        public static void Start(GodSea s, Kind k, Pawn by)
        {
            g = s; kind = k; on = true; t = 0f; cue = 0; sub = null;
            dur = k == Kind.Arrive ? 47f : k == Kind.Call ? 15f : k == Kind.Second ? 15f : k == Kind.Third ? 21f : 18.5f;
            if (k == Kind.Arrive || k == Kind.Call) MusicFade = 0f;
            try
            {
                if (Find.CurrentMap != s.map) Current.Game.CurrentMap = s.map;
                Camera cam = Find.Camera;
                camFrom = cam.transform.position; camFrom.y = 0f;
                sizeFrom = cam.orthographicSize;
                if (by != null && by.Spawned && by.Map == s.map) { camFrom = by.DrawPos; camFrom.y = 0f; }
            }
            catch (Exception) { camFrom = s.D(0f, 60f); sizeFrom = 40f; }
            if (k == Kind.Arrive) GodAudio.Play("Horn", 1f);
        }

        public static void Skip() { if (on) t = dur; }

        static float E(float a, float b, float x) { float u = Mathf.Clamp01((x - a) / (b - a)); return u * u * (3f - 2f * u); }

        static void Cam(Vector3 p, float size)
        {
            p.y = 0f;
            Find.CameraDriver.SetRootPosAndSize(p, size);
        }

        static void Line(string text, float seconds, string voice)
        {
            sub = text; subUntil = t + seconds;
            if (g != null) g.Say(text, seconds);
            if (voice != null) GodAudio.Play(voice, 1f);
        }

        // Runs `what` once when the clock passes `at` (cues are numbered in order).
        static bool Cue(int n, float at) { if (cue == n && t >= at) { cue++; return true; } return false; }

        public static void Update()
        {
            if (!on) return;
            if (g == null || !g.active || Current.ProgramState != ProgramState.Playing || Find.CurrentMap == null) { on = false; return; }
            t += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (Find.TickManager.CurTimeSpeed != TimeSpeed.Paused) Find.TickManager.CurTimeSpeed = TimeSpeed.Paused;
            if (Find.CurrentMap != g.map) { try { Current.Game.CurrentMap = g.map; } catch (Exception) { } }
            bars = Mathf.MoveTowards(bars, 1f, Time.unscaledDeltaTime * 0.8f);
            Vector3 whole = g.D(0f, 36f), down = g.D(0f, 78f), faceAt = g.D(0f, 30f);
            switch (kind)
            {
                case Kind.Arrive:
                {
                    float a = E(0f, 5f, t), b = E(17f, 22f, t), c = E(23.5f, 27.5f, t);
                    Vector3 p = Vector3.Lerp(Vector3.Lerp(Vector3.Lerp(camFrom, whole, a), down, b), faceAt, c);
                    Cam(p, Mathf.Lerp(Mathf.Lerp(sizeFrom, 62f, a), 36f, c));
                    g.lean = Mathf.Lerp(Mathf.Lerp(GodSea.HiddenLean, -66f, E(5f, 9.5f, t)), GodSea.RestLean, E(9.5f, 17f, t));
                    g.armExt = E(16f, 23f, t);
                    MusicFade = Mathf.Clamp01((t - 3.5f) / 16f);
                    if (Cue(0, 3.5f)) { GodAudio.Play("Appear", 1f); Find.CameraDriver.shaker.DoShake(0.6f); }
                    if (Cue(1, 9.5f)) Find.CameraDriver.shaker.DoShake(1.2f);
                    if (Cue(2, 27.5f)) Line("You blew the shell. Nobody blows the shell. Well. Here I am.", 4.5f, "Voice1");
                    if (Cue(3, 32.5f)) { g.FlashFace(1, 100000); Line("I will be honest with you, because I am always honest: I may destroy this entire map. Every tile of it. Everyone on it.", 7f, "Voice2"); }
                    if (Cue(4, 40f)) { g.FlashFace(0, 1); Line("I have not decided. You have a little of my time. Say what you came to say.", 6f, "Voice3"); }
                    break;
                }
                case Kind.Call:
                {
                    float a = E(0f, 3f, t);
                    Cam(Vector3.Lerp(camFrom, whole, a), Mathf.Lerp(sizeFrom, 62f, a));
                    g.lean = Mathf.Lerp(GodSea.HiddenLean, GodSea.RestLean, E(2f, 8f, t));
                    g.armExt = E(6.5f, 10.5f, t);
                    MusicFade = Mathf.Clamp01((t - 1.5f) / 8f);
                    if (Cue(0, 2f)) GodAudio.Play("Appear", 0.8f);
                    if (Cue(1, 10.5f)) Line("You called. I had the time. What is it you want?", 4.5f, "Voice1");
                    break;
                }
                case Kind.Second:
                {
                    float a = E(0f, 2.5f, t);
                    Cam(Vector3.Lerp(camFrom, faceAt, a), Mathf.Lerp(sizeFrom, 36f, a));
                    g.lean = GodSea.RestLean; g.armExt = 1f;
                    if (Cue(0, 0.1f)) g.FlashFace(1, 100000);
                    if (Cue(1, 2.5f)) Line("Stop. A moment.", 3f, "Voice1");
                    if (Cue(2, 5.5f)) Line("You have actually hurt me. I had forgotten what that costs.", 4.5f, "Voice3");
                    if (Cue(3, 10f))
                    {
                        g.FlashFace(3, 100000);
                        Line("Very well. No more courtesy. I am going to take my time with you. All of it.", 5f, "Voice2");
                        Find.CameraDriver.shaker.DoShake(2f);
                    }
                    break;
                }
                case Kind.Third:
                {
                    float a = E(0f, 2f, t), b = E(8f, 11f, t);
                    Cam(Vector3.Lerp(Vector3.Lerp(camFrom, faceAt, a), whole, b), Mathf.Lerp(Mathf.Lerp(sizeFrom, 36f, a), 62f, b));
                    g.armExt = 1f - E(13f, 17f, t);
                    g.lean = Mathf.Lerp(GodSea.RestLean, GodSea.HiddenLean, E(13f, 19.5f, t)) + (t > 6.5f && t < 13f ? Mathf.Sin(t * 31f) * 1.2f : 0f);
                    g.shed = E(6.8f, 12.5f, t);
                    if (Cue(0, 0.1f)) g.FlashFace(3, 100000);
                    if (Cue(1, 2f)) Line("No.", 2f, "Voice1");
                    if (Cue(2, 4f)) Line("No. No, no, no. This is not on the schedule.", 3f, "Voice2");
                    if (Cue(3, 6.5f))
                    {
                        g.FlashFace(4, 100000);
                        GodAudio.Play("Wail", 1f);
                        Line("THIS IS NOT ON THE SCHEDULE!", 5.5f, null);
                        Find.CameraDriver.shaker.DoShake(4f);
                    }
                    if (Cue(4, 9f)) Find.CameraDriver.shaker.DoShake(3f);
                    if (Cue(5, 13f)) Line(g.aquatic ? "I WAS IN THE WATER BEFORE THERE WAS WATER!" : "I WILL CRAWL OVER EVERY TILE OF IT!", 5f, null);
                    break;
                }
                case Kind.Death:
                {
                    float a = E(0f, 2.5f, t);
                    Cam(Vector3.Lerp(camFrom, g.pos, a), Mathf.Lerp(sizeFrom, 40f, a));
                    g.fade = 1f - E(11f, 17.5f, t);
                    MusicFade = 1f - E(1f, 12f, t);
                    if (Cue(0, 1.5f)) { GodAudio.Play("Death", 1f); Find.CameraDriver.shaker.DoShake(2f); }
                    if (Cue(1, 3f)) Line("...Oh.", 2.5f, "Voice1");
                    if (Cue(2, 6f)) Line("What time is it?", 3f, "Voice3");
                    if (Cue(3, 9.5f)) Line("It was a good suit.", 4f, "Voice1");
                    break;
                }
            }
            if (t >= dur) Finish();
        }

        static void Finish()
        {
            on = false; sub = null;
            GodSea s = g;
            if (s == null) return;
            try
            {
                s.FlashFace(0, 0);
                switch (kind)
                {
                    case Kind.Arrive: case Kind.Call: MusicFade = 1f; if (s.stage == GodSea.Stage.Arrive) s.EndArrive(); break;
                    case Kind.Second: s.EndInterlude(1); break;
                    case Kind.Third: s.EndInterlude(2); break;
                    case Kind.Death: s.EndDeath(); break;
                }
            }
            finally
            {
                if (Find.TickManager.CurTimeSpeed == TimeSpeed.Paused) Find.TickManager.CurTimeSpeed = TimeSpeed.Normal;
            }
        }

        // ------------------------------------------------------------------ the screen
        static GUIStyle big, name;

        static void Styles()
        {
            if (big != null) return;
            big = new GUIStyle(Text.fontStyles[(int)GameFont.Medium]) { alignment = TextAnchor.MiddleCenter, wordWrap = true, fontSize = 24 };
            name = new GUIStyle(Text.fontStyles[(int)GameFont.Small]) { alignment = TextAnchor.MiddleCenter, fontSize = 15, fontStyle = FontStyle.Bold };
        }

        static void Box(Rect r, Color c)
        {
            Color old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, BaseContent.WhiteTex);
            GUI.color = old;
        }

        static void Shadowed(Rect r, string s, GUIStyle st, Color c)
        {
            Color old = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, c.a * 0.85f);
            GUI.Label(new Rect(r.x + 2f, r.y + 2f, r.width, r.height), s, st);
            GUI.color = c;
            GUI.Label(r, s, st);
            GUI.color = old;
        }

        public static void OnGUI()
        {
            if (Current.ProgramState != ProgramState.Playing || Find.CurrentMap == null) return;
            if (on && Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Space) { Skip(); Event.current.Use(); return; }
            if (Event.current.type != EventType.Repaint) return;
            if (RimWorld.Planet.WorldRendererUtility.WorldRendered) return;
            Styles();
            float W = UI.screenWidth, H = UI.screenHeight, real = Time.realtimeSinceStartup;
            if (!on) bars = Mathf.MoveTowards(bars, 0f, Time.unscaledDeltaTime * 1.5f);

            // what he (or his watch in someone's hands) has done to time
            string banner = null;
            if (GodTime.stopped) { Box(new Rect(0f, 0f, W, H), new Color(0.55f, 0.65f, 0.9f, 0.10f)); banner = "TIME IS STOPPED"; }
            else if (GodTime.Frozen) { Box(new Rect(0f, 0f, W, H), new Color(0.55f, 0.65f, 0.9f, 0.16f)); banner = "TIME HAS STOPPED. HE HAS NOT."; }
            else if (GodTime.Slowed) { Box(new Rect(0f, 0f, W, H), new Color(0.4f, 0.5f, 0.9f, 0.08f)); banner = "TIME DRAGS"; }
            else if (GodTime.Hasted) { Box(new Rect(0f, 0f, W, H), new Color(0.95f, 0.75f, 0.3f, 0.06f)); banner = "TIME RUNS AWAY"; }

            GodSea s = null;
            try { s = GodSea.For(Decks.Root(Find.CurrentMap)); } catch (Exception) { }
            if (s != null && !s.active) s = null;
            if (s != null && real < s.flashUntil) Box(new Rect(0f, 0f, W, H), new Color(1f, 1f, 1f, Mathf.Clamp01((s.flashUntil - real) / 0.5f) * 0.6f));

            if (bars > 0.01f)
            {
                float bh = H * 0.11f * bars;
                Box(new Rect(0f, 0f, W, bh), Color.black);
                Box(new Rect(0f, H - bh, W, bh), Color.black);
            }
            if (on)
            {
                if (sub != null && t < subUntil)
                {
                    float al = Mathf.Clamp01((subUntil - t) / 0.4f) * Mathf.Clamp01((t - (subUntil - 99f)) / 0.3f);
                    Shadowed(new Rect(W * 0.14f, H * 0.80f - 26f, W * 0.72f, 26f), "GOD", name, new Color(0.92f, 0.74f, 0.3f, al));
                    Shadowed(new Rect(W * 0.14f, H * 0.80f, W * 0.72f, H * 0.09f), sub, big, new Color(1f, 1f, 1f, al));
                }
                Shadowed(new Rect(W - 190f, H - 30f, 180f, 24f), "Space: skip", name, new Color(1f, 1f, 1f, 0.45f));
                return;
            }
            if (s == null) { if (banner != null) Shadowed(new Rect(0f, 96f, W, 28f), banner, name, new Color(0.8f, 0.9f, 1f, 0.9f)); return; }

            float y = 12f;
            if (s.stage == GodSea.Stage.Fight || s.stage == GodSea.Stage.Beast)
            {
                float bw = Mathf.Min(620f, W * 0.5f), bx = (W - bw) * 0.5f;
                Shadowed(new Rect(bx, y, bw, 22f), s.stage == GodSea.Stage.Beast ? "GOD, UNDRESSED" : s.phase == 1 ? "GOD" : "GOD, OUT OF PATIENCE", name, new Color(0.95f, 0.8f, 0.35f, 1f));
                y += 24f;
                Box(new Rect(bx - 2f, y - 2f, bw + 4f, 18f), new Color(0f, 0f, 0f, 0.75f));
                Box(new Rect(bx, y, bw * s.HealthFrac, 14f), s.stage == GodSea.Stage.Beast ? new Color(0.85f, 0.2f, 0.25f) : new Color(0.75f, 0.6f, 0.25f));
                Box(new Rect(bx + bw * 0.55f, y - 2f, 2f, 18f), new Color(0f, 0f, 0f, 0.8f));
                Box(new Rect(bx + bw * 0.10f, y - 2f, 2f, 18f), new Color(0f, 0f, 0f, 0.8f));
                y += 24f;
                if (s.stage == GodSea.Stage.Fight && s.act == GodSea.Act.Watch && s.actTick < s.WindTicks)
                {
                    string what = s.trick == GodSea.Trick.Slow ? "He is winding time down" : s.trick == GodSea.Trick.Haste ? "He is winding time on" : s.trick == GodSea.Trick.Freeze ? "He is stopping the clock" : "He is winding time back";
                    Shadowed(new Rect(bx, y, bw, 20f), what + ". Hurt the hand that wears the watch!", name, new Color(1f, 0.9f, 0.6f, 1f));
                    y += 22f;
                    Box(new Rect(bx + bw * 0.2f - 2f, y - 2f, bw * 0.6f + 4f, 12f), new Color(0f, 0f, 0f, 0.75f));
                    Box(new Rect(bx + bw * 0.2f, y, bw * 0.6f * Mathf.Clamp01(s.interrupt / s.InterruptNeed), 8f), new Color(0.95f, 0.85f, 0.4f));
                    y += 16f;
                }
            }
            if (banner != null) { Shadowed(new Rect(0f, y, W, 24f), banner, name, new Color(0.8f, 0.9f, 1f, 0.95f)); y += 26f; }
            if (s.line != null && real < s.lineUntil)
            {
                float al = Mathf.Clamp01((s.lineUntil - real) / 0.5f);
                Shadowed(new Rect(W * 0.2f, y + 4f, W * 0.6f, 70f), s.line, big, new Color(1f, 1f, 1f, al));
            }
            // where to click to speak to him
            if (s.stage == GodSea.Stage.Docile && s.Head != null && s.Head.Spawned && s.Head.Map == Find.CurrentMap)
            {
                Vector3 sp = Find.Camera.WorldToScreenPoint(s.Head.DrawPos) / Prefs.UIScale;
                Shadowed(new Rect(sp.x - 220f, H - sp.y + 14f, 440f, 22f), "God. Right-click here with a colonist to speak to him.", name, new Color(1f, 0.92f, 0.6f, 0.9f));
            }
        }
    }

    // ------------------------------------------------------------------ his theme and his noises
    public static class GodAudio
    {
        static GameObject obj;
        static AudioSource music, fx;
        static AudioLowPassFilter lp;
        static AudioClip theme;
        static bool themeTried, playing;
        static float fade, cutoff = 22000f, pitch = 1f, nextSilence;
        static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        public static bool Wanted;

        public static void Patch(Harmony h)
        {
            h.Patch(AccessTools.Method(typeof(Root), "Update"), null, new HarmonyMethod(typeof(GodAudio), "Root_Update_Post"));
        }

        static void Root_Update_Post()
        {
            try { Update(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] God's theme: " + e, 0x60D0030); }
        }

        static string Dir(string sub)
        {
            OpenSeasMod m = LoadedModManager.GetMod<OpenSeasMod>();
            return m == null ? null : Path.Combine(m.Content.RootDir, sub);
        }

        // 16-bit PCM, read directly.
        static AudioClip LoadWav(string file, string clipName)
        {
            if (file == null || !File.Exists(file)) return null;
            byte[] d = File.ReadAllBytes(file);
            int ch = 1, rate = 44100, bits = 16, dataAt = -1, dataLen = 0, p = 12;
            while (p + 8 <= d.Length)
            {
                string id = System.Text.Encoding.ASCII.GetString(d, p, 4);
                int len = BitConverter.ToInt32(d, p + 4);
                if (id == "fmt ") { ch = BitConverter.ToInt16(d, p + 10); rate = BitConverter.ToInt32(d, p + 12); bits = BitConverter.ToInt16(d, p + 22); }
                else if (id == "data") { dataAt = p + 8; dataLen = Math.Min(len, d.Length - dataAt); break; }
                p += 8 + len + (len & 1);
            }
            if (dataAt < 0 || bits != 16 || ch < 1) return null;
            int n = dataLen / 2;
            var y = new float[n];
            for (int i = 0; i < n; i++) y[i] = BitConverter.ToInt16(d, dataAt + i * 2) / 32768f;
            AudioClip c = AudioClip.Create(clipName, n / ch, ch, rate, false);
            return c != null && c.SetData(y, 0) ? c : null;
        }

        public static void Prepare()
        {
            try
            {
                if (!themeTried)
                {
                    themeTried = true;
                    theme = LoadWav(Path.Combine(Dir("Music") ?? "", "God.wav"), "OS_God_Theme");
                    if (theme == null) Log.Warning("[Open Seas] God's theme is missing or unreadable (Music\\God.wav).");
                }
                string sd = Dir(Path.Combine(Path.Combine("Sounds", "OpenSeas"), "God"));
                if (sd != null && Directory.Exists(sd) && clips.Count == 0)
                    foreach (string f in Directory.GetFiles(sd, "*.wav"))
                    {
                        string n = Path.GetFileNameWithoutExtension(f);
                        AudioClip c = LoadWav(f, "OS_God_" + n);
                        if (c != null) clips[n] = c;
                    }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] God's sounds: " + e, 0x60D0031); }
        }

        static void Ensure()
        {
            if (obj != null) return;
            obj = new GameObject("OS_GodAudio");
            UnityEngine.Object.DontDestroyOnLoad(obj);
            music = obj.AddComponent<AudioSource>();
            music.loop = true; music.playOnAwake = false; music.spatialBlend = 0f;
            music.ignoreListenerVolume = true; music.ignoreListenerPause = true; music.priority = 0;
            lp = obj.AddComponent<AudioLowPassFilter>();
            var o2 = new GameObject("OS_GodNoises");
            UnityEngine.Object.DontDestroyOnLoad(o2);
            fx = o2.AddComponent<AudioSource>();
            fx.loop = false; fx.playOnAwake = false; fx.spatialBlend = 0f;
            fx.ignoreListenerVolume = true; fx.ignoreListenerPause = true; fx.priority = 1;
        }

        public static void Play(string name, float volume)
        {
            try
            {
                if (clips.Count == 0) Prepare();
                AudioClip c;
                if (!clips.TryGetValue(name, out c) || c == null) return;
                Ensure();
                fx.PlayOneShot(c, Mathf.Clamp01(volume) * Prefs.VolumeGame * Prefs.VolumeMaster);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] God's noise " + name + ": " + e.Message, 0x60D0032); }
        }

        static void Update()
        {
            float want = 0f, wantCut = 22000f, wantPitch = 1f;
            Wanted = false;
            if (Current.ProgramState == ProgramState.Playing && Find.Maps != null && OpenSeasMod.Settings.fightMusic > 0.001f)
            {
                foreach (Map map in Find.Maps)
                {
                    GodSea s = GodSea.For(map);
                    if (s == null || !s.active) continue;
                    Wanted = true;
                    switch (s.stage)
                    {
                        case GodSea.Stage.Arrive: want = 0.85f * GodCinema.MusicFade; wantCut = Mathf.Lerp(500f, 22000f, GodCinema.MusicFade); break;
                        case GodSea.Stage.Docile: want = s.called ? 0.4f : 0.6f; wantCut = 2600f; break;
                        case GodSea.Stage.Fight: want = s.phase >= 2 ? 1f : 0.9f; break;
                        case GodSea.Stage.Interlude: want = 0.6f; wantCut = 1200f; break;
                        case GodSea.Stage.Beast: want = 1f; wantPitch = 1.16f; break;
                        case GodSea.Stage.Dying: want = GodCinema.MusicFade; wantCut = Mathf.Lerp(300f, 22000f, GodCinema.MusicFade); wantPitch = Mathf.Lerp(0.6f, 1f, GodCinema.MusicFade); break;
                        default: want = 0f; break;
                    }
                    if (GodTime.Frozen) wantPitch = 0.45f;
                    else if (GodTime.Slowed) wantPitch = 0.7f;
                    else if (GodTime.Hasted) wantPitch *= 1.3f;
                    if (Find.CurrentMap != map && Decks.Root(Find.CurrentMap) != map) { want *= 0.35f; wantCut = Mathf.Min(wantCut, 1200f); }
                    break;
                }
            }
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (Wanted && !playing)
            {
                Prepare();
                if (theme == null) return;
                Ensure();
                music.clip = theme; music.pitch = 1f; music.volume = 0f; music.time = 0f; music.Play();
                fade = 0f; cutoff = 500f; pitch = 1f; nextSilence = 0f; playing = true;
            }
            if (!playing) return;
            fade = Mathf.MoveTowards(fade, want, dt * (want > fade ? 0.45f : 0.3f));
            if (!Wanted && fade <= 0.001f) { if (music != null && music.isPlaying) music.Stop(); playing = false; return; }
            cutoff = Mathf.Exp(Mathf.MoveTowards(Mathf.Log(cutoff), Mathf.Log(Mathf.Max(200f, wantCut)), dt * 1.6f));
            pitch = Mathf.MoveTowards(pitch, wantPitch, dt * 0.5f);
            music.pitch = pitch;
            music.volume = Prefs.VolumeMusic * Prefs.VolumeMaster * OpenSeasMod.Settings.fightMusic * fade;
            if (lp != null) lp.cutoffFrequency = cutoff;
            if (Wanted && Time.realtimeSinceStartup >= nextSilence && Find.MusicManagerPlay != null)
            {
                nextSilence = Time.realtimeSinceStartup + 5f;
                Find.MusicManagerPlay.ForceFadeoutAndSilenceFor(12f, 2f, true);
            }
        }
    }
}
