// THE DEPTH GAUGE (round 1214). While a cesspit layer is on screen, a small panel at the bottom middle of the screen reads it:
// the layer and its place, pressure, the water's temperature, day or night, how far the tether line reaches; and for
// each colonist on the layer (up to eight), their air left and whether they can go up yet (their breath, or clipped on
// to the tether). Click the panel to fold it to its first line and back (kept for the session). Drawn by a MapComponent
// in MapComponentOnGUI, not in the world view or a screenshot. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class PitGauge : MapComponent
    {
        public const float Width = 380f, Line = 20f;
        public const int MaxRows = 8;
        static bool folded;

        public PitGauge(Map map) : base(map) { }

        public override void MapComponentOnGUI()
        {
            if (Find.CurrentMap != map || WorldRendererUtility.WorldRendered) return;
            if (Find.UIRoot != null && Find.UIRoot.screenshotMode != null && Find.UIRoot.screenshotMode.FiltersCurrentEvent) return;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return;
            try { Draw(depth); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the depth gauge: " + e, 81224444); }
        }

        void Draw(int depth)
        {
            CesspitDive d = CesspitDive.Get;
            var lines = new List<string>();
            var colours = new List<Color>();
            lines.Add(CesspitLayers.Label(depth).CapitalizeFirst() + (depth > CesspitLayers.Unbottom ? ", " + (depth - CesspitLayers.Unbottom) + " below the unbottom" : ""));
            colours.Add(new Color(0.75f, 0.92f, 1f));
            if (!folded)
            {
                int reach = PitTether.Reach();
                lines.Add("Pressure " + CesspitLayers.Pressure(depth).ToString("0.#") + "   water " + CesspitLayers.Temperature(depth).ToString("0") + "°C   "
                    + (PitBiomes.NightNow() ? "night" : "day") + (reach > 0 ? "   tether to layer " + reach : ""));
                colours.Add(new Color(0.8f, 0.85f, 0.88f));
                IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < MaxRows; i++)
                {
                    Pawn p = ours[i];
                    int air = CesspitBody.AirLeft(p, depth), wait = d == null ? 0 : d.WaitLeft(p);
                    string up = PitTether.Holds(depth) ? "clipped on" : wait > 0 ? "breath " + Mathf.CeilToInt(wait / 60f) + "s" : "can go up";
                    lines.Add(p.LabelShort + ":  air " + (air == int.MaxValue ? "breathes water" : CesspitBody.Time(air)) + "   " + up);
                    float frac = air == int.MaxValue ? 1f : air / Mathf.Max(1f, (float)CesspitBody.Air(p));
                    colours.Add(frac < 0.25f ? new Color(1f, 0.55f, 0.45f) : frac < 0.5f ? new Color(1f, 0.85f, 0.5f) : Color.white);
                }
                if (ours.Count > MaxRows) { lines.Add("and " + (ours.Count - MaxRows) + " more"); colours.Add(new Color(0.8f, 0.85f, 0.88f)); }
            }
            float h = lines.Count * Line + 10f;
            Rect r = new Rect((UI.screenWidth - Width) / 2f, UI.screenHeight - 35f - 8f - h, Width, h);     // bottom middle, just above the main tabs (user report, 11 Dec: at the top it sat over the colonist bar)
            Widgets.DrawBoxSolid(r, new Color(0.04f, 0.1f, 0.16f, 0.78f));
            Widgets.DrawBox(r);
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.MiddleLeft;
            for (int i = 0; i < lines.Count; i++)
            {
                GUI.color = colours[i];
                Widgets.Label(new Rect(r.x + 10f, r.y + 5f + i * Line, Width - 20f, Line), lines[i]);
            }
            GUI.color = Color.white;
            Text.Anchor = TextAnchor.UpperLeft;
            TooltipHandler.TipRegion(r, folded ? "The depth gauge. Click to open it." : "The depth gauge. Click to fold it.");
            if (Widgets.ButtonInvisible(r)) folded = !folded;
        }
    }
}
