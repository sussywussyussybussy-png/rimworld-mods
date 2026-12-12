// THE SCREENING ROOMS (the user, 11 Dec): the drowned cinema is no longer rows of seats down endless corridors but
// screening rooms off them (PitLayouts.Auditoria), each with its rows of seats and a giant screen at the far end
// (OS_PitFeature_CinemaScreen, Building_PitCinemaScreen). Each lit screen plays one of the sixteen films nobody made
// (film, PitCinema.Films), a different one in each room as far as they go round; the rest show only static: they glow
// a cold blue, the snow on them crawls and jumps (drawn over the screen every frame), and they hiss (OS_Pit_ScreenStatic,
// a sustainer kept while the screen is drawn). A diver sits and watches the film on their own room's screen
// (PitCinema.ScreenFor); at a screen of static there is nothing to watch. Changing the reel, and the late show, thread
// their film onto a screen of static if there is one (PitCinema.Thread), and its room lights up. Saved (film).
// THE GREAT SCREEN (the user, 11 Dec: "the cinema itself should have a giant screen and it should be capable of
// displaying reels"): OS_PitFeature_CinemaScreenGrand, right across the end of the great hall, the same screen made
// big. A lit screen now plays its film: grainy silver frames, made once per film from the film's number, of a
// horizon and figures going across it, jumping a little, with scratches and the flicker of the beam.
// Not tested in the game. C# 5.
using System;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public class Building_PitCinemaScreen : Building
    {
        public const string Def = "OS_PitFeature_CinemaScreen", GrandDef = "OS_PitFeature_CinemaScreenGrand", HissDef = "OS_Pit_ScreenStatic";
        public int film = -1;           // which of PitCinema.Films is on it; -1, static
        Sustainer hiss;

        public bool Static { get { return film < 0 || film >= PitCinema.Films.Length; } }

        // the screen's own rectangle in the art (CinemaScreen*.png is 640 x 224 for a drawSize of 10 x 3.5), inside the curtains
        const float ScreenW = 7f, ScreenH = 2.05f, ScreenDz = 0.17f;
        float Scale { get { return def.graphicData != null ? def.graphicData.drawSize.x / 10f : 1f; } }
        public bool Grand { get { return def.defName == GrandDef; } }
        static Material[] snow;
        static readonly System.Collections.Generic.Dictionary<int, Material[]> reels = new System.Collections.Generic.Dictionary<int, Material[]>();
        static Material bar, silver;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref film, "osScreenFilm", -1);
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            Relight();
        }

        public void Show(int f)
        {
            film = f;
            Relight();
            if (!Static && hiss != null) { hiss.End(); hiss = null; }
        }

        void Relight()
        {
            try
            {
                CompGlower g = GetComp<CompGlower>();
                if (g != null) g.GlowColor = Static ? new ColorInt(120, 170, 255, 0) : new ColorInt(235, 228, 205, 0);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a drowned cinema screen's light: " + e, 81240131); }
        }

        public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
        {
            if (hiss != null) { hiss.End(); hiss = null; }
            base.DeSpawn(mode);
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            string on = Static ? "On the screen: nothing but static, hissing." : "On the screen: \"" + PitCinema.Title(film) + "\"";
            return s.NullOrEmpty() ? on : s + "\n" + on;
        }

        // drawn every frame on top of the screen's art (MapMeshAndRealtime: the art itself is in the map mesh)
        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            try
            {
                Make();
                float k = Scale, sw = ScreenW * k, sh = ScreenH * k;
                Vector3 at = drawLoc + new Vector3(0f, 0.02f, ScreenDz * k);
                float t = Time.realtimeSinceStartup + thingIDNumber * 0.37f;
                if (Static)
                {
                    Material m = snow[((int)(t * 16f)) % snow.Length];
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, Quaternion.identity, new Vector3(sw, 1f, sh)), m, 0);
                    // a brighter band rolling slowly down the picture, as on a set that has lost its hold
                    float roll = (t * 0.35f) % 1f;
                    Vector3 b = at + new Vector3(0f, 0.005f, sh * (0.5f - roll));
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(b, Quaternion.identity, new Vector3(sw, 1f, 0.22f * k)), bar, 0);
                    KeepHissing();
                }
                else
                {
                    // the film: its frames, a few a second, a little unsteady in the gate, under the flicker of the beam
                    Material[] fr = Reel(film);
                    Material m = fr[((int)(t * 4f)) % fr.Length];
                    Vector3 jit = new Vector3(0f, 0f, (Mathf.PerlinNoise(t * 3f, 0.5f) - 0.5f) * 0.03f * sh);
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at + jit, Quaternion.identity, new Vector3(sw, 1f, sh)), m, 0);
                    float a = 0.10f + 0.06f * Mathf.Sin(t * 23f) + 0.04f * Mathf.Sin(t * 7.1f);
                    silver.color = new Color(0.93f, 0.92f, 0.86f, a);
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at + new Vector3(0f, 0.004f, 0f), Quaternion.identity, new Vector3(sw, 1f, sh)), silver, 0);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing a drowned cinema screen: " + e, 81240132); }
        }

        void KeepHissing()
        {
            if (!Spawned || Find.CurrentMap != Map) return;
            if (hiss == null || hiss.Ended)
            {
                SoundDef sd = DefDatabase<SoundDef>.GetNamedSilentFail(HissDef);
                if (sd == null) return;
                hiss = sd.TrySpawnSustainer(SoundInfo.InMap(this, MaintenanceType.PerFrame));
            }
            if (hiss != null) hiss.Maintain();
        }

        // A film's frames: made once, from the film's number, so a film always looks the same. A sky and the ground
        // in silver greys, a horizon, one to three figures crossing it frame by frame, grain, a scratch or two.
        static Material[] Reel(int f)
        {
            Material[] fr;
            if (reels.TryGetValue(f, out fr)) return fr;
            System.Random r = new System.Random(4071 + f * 131);
            const int W = 112, H = 34, N = 8;
            float horizon = 0.3f + 0.25f * (float)r.NextDouble();
            float sky = 0.55f + 0.3f * (float)r.NextDouble(), ground = 0.2f + 0.25f * (float)r.NextDouble();
            int figures = 1 + r.Next(3);
            float[] fx = new float[figures], fv = new float[figures], fs = new float[figures];
            for (int i = 0; i < figures; i++) { fx[i] = (float)r.NextDouble() * W; fv[i] = (r.Next(2) == 0 ? -1f : 1f) * (1f + 2.5f * (float)r.NextDouble()); fs[i] = 0.7f + 0.6f * (float)r.NextDouble(); }
            int hills = r.Next(4);
            fr = new Material[N];
            for (int n = 0; n < N; n++)
            {
                Texture2D tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
                int hz = (int)(horizon * H);
                int scratch = r.Next(3) == 0 ? r.Next(W) : -1;
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        float hillY = hz + (hills > 0 ? Mathf.Sin(x * 0.06f * hills + f) * 2.5f : 0f);
                        float v = y < hillY ? ground + 0.05f * (y / (float)H) : sky - 0.25f * ((y - hillY) / (float)H);
                        for (int i = 0; i < figures; i++)
                        {
                            float cx = ((fx[i] + fv[i] * n) % W + W) % W;
                            float bodyH = 9f * fs[i], dx = x - cx, dy = y - hz;
                            bool body = Mathf.Abs(dx) <= 1.6f * fs[i] && dy >= 0 && dy <= bodyH;
                            bool legs = dy >= -0.5f && dy < 3f * fs[i] && Mathf.Abs(Mathf.Abs(dx) - (n % 2 == 0 ? 1.2f : 0.4f)) < 0.6f;
                            bool head = (dx * dx + (dy - bodyH - 1.8f * fs[i]) * (dy - bodyH - 1.8f * fs[i])) <= 3.2f * fs[i] * fs[i];
                            if (body || head || legs) v = 0.08f;
                        }
                        v += ((float)r.NextDouble() - 0.5f) * 0.12f;                      // grain
                        float ex = x / (float)(W - 1) * 2f - 1f, ey = y / (float)(H - 1) * 2f - 1f;
                        v *= 1f - 0.35f * (ex * ex * 0.6f + ey * ey * 0.4f);              // the beam brighter in the middle
                        if (x == scratch) v = 0.95f;
                        v = Mathf.Clamp01(v);
                        tex.SetPixel(x, y, new Color(v * 0.97f, v * 0.96f, v * 0.9f, 0.9f));
                    }
                tex.Apply();
                fr[n] = MaterialPool.MatFrom(new MaterialRequest(tex, ShaderDatabase.Transparent));
            }
            reels[f] = fr;
            return fr;
        }

        static void Make()
        {
            if (snow != null) return;
            snow = new Material[5];
            System.Random r = new System.Random(1984);
            for (int f = 0; f < snow.Length; f++)
            {
                Texture2D tex = new Texture2D(112, 34, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Point;
                tex.wrapMode = TextureWrapMode.Clamp;
                for (int y = 0; y < tex.height; y++)
                {
                    float line = 0.85f + 0.15f * (float)r.NextDouble();         // each scan line a little brighter or darker
                    for (int x = 0; x < tex.width; x++)
                    {
                        float v = (float)r.NextDouble() * line;
                        v = v * v * 0.9f + 0.1f;
                        tex.SetPixel(x, y, new Color(v * 0.86f, v * 0.92f, v, 0.82f));
                    }
                }
                tex.Apply();
                snow[f] = MaterialPool.MatFrom(new MaterialRequest(tex, ShaderDatabase.Transparent));
            }
            Texture2D one = new Texture2D(1, 1); one.SetPixel(0, 0, Color.white); one.Apply();
            bar = MaterialPool.MatFrom(new MaterialRequest(one, ShaderDatabase.Transparent, new Color(0.85f, 0.92f, 1f, 0.22f)));
            silver = new Material(ShaderDatabase.Transparent);
            silver.mainTexture = one;
        }
    }
}
