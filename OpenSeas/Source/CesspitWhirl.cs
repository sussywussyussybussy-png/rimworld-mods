// THE WHIRLPOOL: the only way down from the cesspit's surface. A great slow whirlpool turns in the middle of the
// crystal water (the crystal cell nearest the map's middle); a diver has to be in it to dive, and comes back up out
// of it. Drawn here: three layers of a painted spiral turning at their own speeds over the water, and now and then a
// splash on its arms. C# 5.
// Its sound (on request, 11 Dec): a deep pulling drain (OS_Pit_WhirlPull, a seamless loop from
// Source/AudioGen/cloud/PitWhirlAudio.py) sustained at the whirlpool's centre while the surface is on screen; the game
// fades it with distance, so it is loudest right over the middle and dies away with the camera. ErrorOnce 81224481.
using System;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;
using System.Collections.Generic;

namespace OpenSeas
{
    public class CesspitWhirl : MapComponent
    {
        public const float Radius = 9f;
        public const string PullSound = "OS_Pit_WhirlPull";
        IntVec3 center = IntVec3.Invalid;
        Sustainer pull;

        // the pull, heard from the centre while this surface is on screen
        void Pull()
        {
            if (Find.CurrentMap != map || !Cesspit.IsSurface(map))
            {
                if (pull != null && !pull.Ended) pull.End();
                pull = null;
                return;
            }
            if (pull == null || pull.Ended)
            {
                SoundDef d = DefDatabase<SoundDef>.GetNamedSilentFail(PullSound);
                if (d == null) return;
                pull = d.TrySpawnSustainer(SoundInfo.InMap(new TargetInfo(Center(map), map), MaintenanceType.PerTick));
            }
            if (pull != null && !pull.Ended) pull.Maintain();
        }

        public CesspitWhirl(Map map) : base(map) { }

        public static IntVec3 Center(Map m)
        {
            if (m == null) return IntVec3.Invalid;
            CesspitWhirl w = m.GetComponent<CesspitWhirl>();
            if (w == null) return m.Center;
            if (!w.center.IsValid) w.center = FindMid(m);
            return w.center;
        }

        static IntVec3 FindMid(Map m)
        {
            foreach (IntVec3 c in GenRadial.RadialCellsAround(m.Center, 50f, true))
                if (c.InBounds(m) && CesspitFish.IsCrystal(c, m)) return c;
            return m.Center;
        }

        public static bool In(IntVec3 c, Map m)
        {
            return Cesspit.IsSurface(m) && c.InHorDistOf(Center(m), Radius);
        }

        // a cell of crystal water in the whirlpool to stand on, for those coming up or swimming to it
        public static IntVec3 SpotIn(Map m)
        {
            IntVec3 mid = Center(m);
            for (int t = 0; t < 30; t++)
            {
                IntVec3 c = (mid.ToVector3Shifted() + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1.5f, Radius - 1.5f)).ToIntVec3();
                if (c.InBounds(m) && c.Standable(m) && CesspitFish.IsCrystal(c, m)) return c;
            }
            foreach (IntVec3 c in GenRadial.RadialCellsAround(mid, Radius, true))
                if (c.InBounds(m) && c.Standable(m) && CesspitFish.IsCrystal(c, m)) return c;
            return IntVec3.Invalid;
        }

        // ---- the picture
        static Material[] mats;
        static readonly float[] sizes = { 2.25f, 2.1f, 1.25f };       // times the radius
        static readonly float[] speeds = { 0.05f, 0.35f, 0.8f };      // degrees a tick, against the clock

        static Material[] Mats()
        {
            if (mats != null) return mats;
            mats = new Material[3];
            for (int i = 0; i < 3; i++)
            {
                Texture2D tex = Paint(i);
                Material mat = new Material(ShaderDatabase.Transparent);
                mat.mainTexture = tex;
                mats[i] = mat;
            }
            return mats;
        }

        // 0: the dark funnel; 1: the wide arms of foam; 2: the tight arms near the throat
        static Texture2D Paint(int layer)
        {
            const int N = 256;
            var px = new Color32[N * N];
            Color water = new Color(0.17f, 0.24f, 0.14f), deep = new Color(0.02f, 0.05f, 0.03f), foam = new Color(0.62f, 0.76f, 0.55f);
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float dx = (x + 0.5f) / N * 2f - 1f, dy = (y + 0.5f) / N * 2f - 1f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx);
                    Color c = Color.clear;
                    if (r < 1f)
                    {
                        float edge = Mathf.Clamp01((1f - r) / 0.25f);
                        if (layer == 0)
                        {
                            c = Color.Lerp(deep, water, Mathf.Pow(r, 0.7f));
                            c.a = edge * 0.9f;
                        }
                        else
                        {
                            int arms = layer == 1 ? 5 : 3;
                            float twist = layer == 1 ? 7f : 10f;
                            float s = Mathf.Sin(arms * a + twist * Mathf.Log(r + 0.06f));
                            float line = Mathf.Clamp01((s - (layer == 1 ? 0.55f : 0.35f)) / 0.45f);
                            c = Color.Lerp(water, foam, 0.5f + 0.5f * r);
                            if (layer == 2) c = Color.Lerp(deep, foam, 0.35f + 0.5f * r);
                            c.a = line * edge * Mathf.Clamp01(r / 0.12f) * (layer == 1 ? 0.55f : 0.7f);
                        }
                    }
                    px[y * N + x] = c;
                }
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, true);
            tex.SetPixels32(px);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Trilinear;
            tex.name = "OS_CesspitWhirl_" + layer;
            tex.Apply(true, false);
            return tex;
        }

        public override void FinalizeInit()
        {
            base.FinalizeInit();
            if (Cesspit.IsSurface(map)) try { Cesspit.Beach(map, map.Tile * 6007 + 17); } catch (Exception e) { Log.Error("[Open Seas] the cesspit, laying its beach: " + e); }
            if (Cesspit.IsSurface(map)) try { Cesspit.Deepen(map); } catch (Exception e) { Log.Error("[Open Seas] the cesspit, deepening its water: " + e); }
            if (Cesspit.IsSurface(map)) try { Cesspit.Unlight(map); } catch (Exception e) { Log.Error("[Open Seas] the cesspit, taking its water's light away: " + e); }
        }

        public override void MapComponentUpdate()
        {
            if (!Cesspit.IsSurface(map) || Find.CurrentMap != map) return;
            try
            {
                Material[] m = Mats();
                Vector3 at = Center(map).ToVector3Shifted();
                float ticks = Find.TickManager.TicksGame;
                for (int i = 0; i < 3; i++)
                {
                    at.y = AltitudeLayer.Floor.AltitudeFor() + 0.01f * (i + 1);
                    float size = Radius * sizes[i];
                    Matrix4x4 mx = Matrix4x4.TRS(at, Quaternion.AngleAxis(-ticks * speeds[i] % 360f, Vector3.up), new Vector3(size, 1f, size));
                    Graphics.DrawMesh(MeshPool.plane10, mx, m[i], 0);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's whirlpool: " + e, 81237000); }
        }

        public override void MapComponentTick()
        {
            try { Pull(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the whirlpool's pull: " + e, 81224481); }
            if (!Cesspit.IsSurface(map)) return;
            // fish near the whirlpool are caught in it: now and then an idle one is carried on round, against the clock
            if (Find.TickManager.TicksGame % 300 == 17)
                try
                {
                    Vector3 mid = Center(map).ToVector3Shifted();
                    IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
                    for (int i = 0; i < all.Count; i++)
                    {
                        FishPawn f = all[i] as FishPawn;
                        if (f == null || f.Dead || f.Faction != null || !f.Position.InHorDistOf(Center(map), Radius + 8f) || !PitLife.Idle(f) || !Rand.Chance(0.6f)) continue;
                        FishInfo info = FishKinds.OfRace(f.def);
                        if (info != null && info.size >= 2f) continue;          // the big ones swim against it
                        Vector3 off = f.DrawPos - mid;
                        float dist = Mathf.Clamp(off.MagnitudeHorizontal(), Radius - 3f, Radius + 3f);
                        IntVec3 to = (mid + Vector3Utility.FromAngleFlat(off.AngleFlat() - Rand.Range(35f, 60f)) * dist).ToIntVec3();
                        if (!to.InBounds(map) || !to.Standable(map) || !CesspitFish.IsCrystal(to, map)) continue;
                        Job j = JobMaker.MakeJob(JobDefOf.GotoWander, to);
                        j.locomotionUrgency = LocomotionUrgency.Jog;
                        f.jobs.StartJob(j, JobCondition.InterruptForced);
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] fish in the whirlpool: " + e, 81224102); }
            if (Find.CurrentMap != map || Find.TickManager.TicksGame % 25 != 0) return;
            try
            {
                Vector3 v = Center(map).ToVector3Shifted() + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(2f, Radius);
                if (v.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(v, map, Rand.Range(0.8f, 1.6f), Rand.Range(1f, 3f));
            }
            catch { }
        }
    }
}
