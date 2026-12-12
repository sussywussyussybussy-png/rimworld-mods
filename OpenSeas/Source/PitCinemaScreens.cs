// THE SCREENING ROOMS (the user, 11 Dec): the drowned cinema is no longer rows of seats down endless corridors but
// screening rooms off them (PitLayouts.Auditoria), each with its rows of seats and a giant screen at the far end
// (OS_PitFeature_CinemaScreen, Building_PitCinemaScreen). Each lit screen plays one of the sixteen films nobody made
// (film, PitCinema.Films), a different one in each room as far as they go round; the rest show only static: they glow
// a cold blue, the snow on them crawls and jumps (drawn over the screen every frame), and they hiss (OS_Pit_ScreenStatic,
// a sustainer kept while the screen is drawn). A diver sits and watches the film on their own room's screen
// (PitCinema.ScreenFor); at a screen of static there is nothing to watch. Changing the reel, and the late show, thread
// their film onto a screen of static if there is one (PitCinema.Thread), and its room lights up. Saved (film).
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
        public const string Def = "OS_PitFeature_CinemaScreen", HissDef = "OS_Pit_ScreenStatic";
        public int film = -1;           // which of PitCinema.Films is on it; -1, static
        Sustainer hiss;

        public bool Static { get { return film < 0 || film >= PitCinema.Films.Length; } }

        // the screen's own rectangle in the art (CinemaScreen*.png is 640 x 224 for a drawSize of 10 x 3.5), inside the curtains
        const float ScreenW = 7f, ScreenH = 2.05f, ScreenDz = 0.17f;
        static Material[] snow;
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
                Vector3 at = drawLoc + new Vector3(0f, 0.02f, ScreenDz);
                float t = Time.realtimeSinceStartup + thingIDNumber * 0.37f;
                if (Static)
                {
                    Material m = snow[((int)(t * 16f)) % snow.Length];
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, Quaternion.identity, new Vector3(ScreenW, 1f, ScreenH)), m, 0);
                    // a brighter band rolling slowly down the picture, as on a set that has lost its hold
                    float roll = (t * 0.35f) % 1f;
                    Vector3 b = at + new Vector3(0f, 0.005f, ScreenH * (0.5f - roll));
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(b, Quaternion.identity, new Vector3(ScreenW, 1f, 0.22f)), bar, 0);
                    KeepHissing();
                }
                else
                {
                    // the film: a pale beam on the screen, flickering
                    float a = 0.42f + 0.08f * Mathf.Sin(t * 23f) + 0.05f * Mathf.Sin(t * 7.1f);
                    silver.color = new Color(0.93f, 0.92f, 0.86f, a);
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, Quaternion.identity, new Vector3(ScreenW, 1f, ScreenH)), silver, 0);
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
