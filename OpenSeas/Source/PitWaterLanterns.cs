// LANTERNS ON THE WATER (cloud bar round, 13 Dec). Once the pit sushi bar is known (reputation ReputationNeeded or
// more), its host floats paper lanterns on the crystal water in front of it for the evening trade: from FromHour until
// the small hours (before ToHour), while the bar is open, in its hours, with crystal water within Reach of it. Up to
// Count little lanterns on wooden floats bob on the nearest water, each with its own warm glow (PitWaterLantern.png
// over the festival glow, drawn by this map component; nothing is spawned). Every diner served at the pit bar while
// they float thinks a quarter of a star better of it, and the review says so (Review, from Building_SushiBar.Finished
// beside LAST OF THE SEASON; not at banquets). Only the pit sushi bar, only on the cesspit's beach. Art from
// Source/AudioGen/cloud/PitArt_SushiBar.py (waterlantern). ErrorOnce 81241003, 81241004. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class PitWaterLanterns : MapComponent
    {
        public const float ReputationNeeded = 30f, Reach = 9f, Lift = 0.25f;
        public const int Count = 7, FromHour = 19, ToHour = 4, Every = 2500;
        static Material lampMat, glowMat;
        static bool looked;
        readonly Dictionary<int, List<Vector3>> spots = new Dictionary<int, List<Vector3>>();
        int spotsAt = -99999;

        public PitWaterLanterns(Map map) : base(map) { }

        static bool Evening(Map m)
        {
            int h = GenLocalDate.HourOfDay(m);
            return h >= FromHour || h < ToHour;
        }

        public static bool Lit(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned || bar.def.defName != PitBar.BarDef || !bar.open || !bar.Hours || bar.reputation < ReputationNeeded) return false;
            if (!Cesspit.IsSurface(bar.Map) || !Evening(bar.Map)) return false;
            PitWaterLanterns c = bar.Map.GetComponent<PitWaterLanterns>();
            return c != null && c.Spots(bar).Count > 0;
        }

        // the review: a quarter star for the lanterns
        public static float Review(Building_SushiBar bar, float stars, ref string why)
        {
            if (!Lit(bar)) return stars;
            why += ", eaten with the lanterns floating on the crystal water";
            return Mathf.Min(5f, stars + Lift);
        }

        // where this bar's lanterns float: the nearest crystal water, at least two cells apart
        List<Vector3> Spots(Building_SushiBar bar)
        {
            int now = Find.TickManager.TicksGame;
            if (now - spotsAt > Every) { spots.Clear(); spotsAt = now; }
            List<Vector3> l;
            if (spots.TryGetValue(bar.thingIDNumber, out l)) return l;
            l = new List<Vector3>();
            List<IntVec3> water = new List<IntVec3>();
            foreach (IntVec3 c in GenRadial.RadialCellsAround(bar.Position, Reach, false))
                if (c.InBounds(map) && CesspitFish.IsCrystal(c, map)) water.Add(c);
            water.Sort(delegate(IntVec3 a, IntVec3 b) { return (a - bar.Position).LengthHorizontalSquared.CompareTo((b - bar.Position).LengthHorizontalSquared); });
            for (int i = 0; i < water.Count && l.Count < Count; i++)
            {
                Vector3 v = water[i].ToVector3Shifted();
                bool close = false;
                for (int j = 0; j < l.Count && !close; j++) if ((l[j] - v).magnitude < 2f) close = true;
                if (!close) l.Add(v + new Vector3(Rand.Range(-0.3f, 0.3f), 0f, Rand.Range(-0.3f, 0.3f)));
            }
            spots[bar.thingIDNumber] = l;
            return l;
        }

        public override void MapComponentUpdate()
        {
            if (Find.CurrentMap != map || !PitBar.Unlocked) return;
            try
            {
                if (!Cesspit.IsSurface(map) || !Evening(map)) return;
                if (!looked)
                {
                    looked = true;
                    if (ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitWaterLantern", false) != null)
                        lampMat = MaterialPool.MatFrom("OpenSeas/Cesspit/PitWaterLantern", ShaderDatabase.Transparent);
                    glowMat = MaterialPool.MatFrom("OpenSeas/Cooking/FestivalGlow", ShaderDatabase.MoteGlow, new Color(1f, 0.72f, 0.38f));
                }
                if (lampMat == null) return;
                CellRect view = Find.CameraDriver.CurrentViewRect.ExpandedBy(4);
                float t = Time.realtimeSinceStartup;
                float y = AltitudeLayer.MoteLow.AltitudeFor();
                foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                {
                    if (bar == null || !view.Contains(bar.Position) || !Lit(bar)) continue;
                    List<Vector3> l = Spots(bar);
                    for (int i = 0; i < l.Count; i++)
                    {
                        float bob = Mathf.Sin(t * 0.9f + i * 1.7f);
                        Vector3 at = l[i] + new Vector3(0.08f * Mathf.Sin(t * 0.37f + i), 0f, 0.05f * bob);
                        float flick = 1.45f + 0.12f * Mathf.Sin(t * 5.3f + i * 2.1f) + 0.06f * Mathf.Sin(t * 11.7f + i);
                        Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y, at.z), Quaternion.identity, new Vector3(flick, 1f, flick)), glowMat, 0);
                        Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y + 0.01f, at.z), Quaternion.AngleAxis(6f * bob, Vector3.up), new Vector3(0.5f, 1f, 0.5f)), lampMat, 0);
                    }
                }
            }
            catch (Exception e) { looked = true; lampMat = null; Log.ErrorOnce("[Open Seas] drawing the lanterns on the pit bar's water: " + e, 81241003); }
        }
    }
}
