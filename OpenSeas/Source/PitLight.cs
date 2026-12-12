// NIGHT BELOW: how light it is on a cesspit layer.
//
// The light comes down through the crystal water from the sky over the cesspit, so it follows the cesspit's day
// (PitBiomes.Clock): full by day, fading from 19 to 21, dark at night, coming back from 5 to 7. Deeper is darker by
// day as well (a little less light at each layer), and the deep water tints it blue-green. Some biomes glow on their
// own (the aurora shelf, the lava gardens, the jellyfish bloom, the glowing curtain, the prism caves, the fallen
// stars), so their nights are never quite black. What glows
// on a layer (aurora crystals, black glass, sulphur chimneys, brinicles, deep lanterns, the hole) is in
// Defs/Cesspit.xml; at night it is most of what there is to see by.
//
// PAST THE UNBOTTOM (round 1215): below layer 8 every layer is a little darker than the one above (a hundredth and a bit
// less light, from the unbottom's 0.22 down to a floor of 0.1 by about layer 18, where it stays), and its light a
// little more abyss-indigo (up to 60% of the way, by layer 18). The depth gauge counts how far below the unbottom.
//
// A postfix on the sky's target for each map (SkyManager.CurrentSkyTarget), only on a cesspit layer. Not tested in
// the game. C# 5.
using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitLight
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                var m = AccessTools.Method(typeof(SkyManager), "CurrentSkyTarget");
                if (m == null) { notes.Add("the cesspit: night below NOT made (the sky's target was not found)"); return; }
                h.Patch(m, null, new HarmonyMethod(typeof(PitLight), "Target_Post"));
            }
            catch (Exception e) { notes.Add("the cesspit: night below NOT made: " + e.Message); }
        }

        // How much of the day's light there is now at the cesspit: 1 by day, 0 by night, in between at dusk and dawn.
        public static float Daylight()
        {
            Map m = PitBiomes.Clock();
            if (m == null) return 1f;
            float h = GenLocalDate.DayPercent(m) * 24f;
            if (h >= 7f && h < 19f) return 1f;
            if (h >= 5f && h < 7f) return (h - 5f) / 2f;
            if (h >= 19f && h < 21f) return 1f - (h - 19f) / 2f;
            return 0f;
        }

        public static float Glow(int depth)
        {
            float day = depth <= CesspitLayers.Unbottom ? Mathf.Max(0.14f, 0.92f - 0.1f * (depth - 1))
                : Mathf.Max(0.1f, 0.22f - 0.012f * (depth - CesspitLayers.Unbottom));          // past the unbottom (round 1215)
            float night = day * 0.16f;
            PitBiome b = PitBiomes.Of(depth);
            if (b != null && (b.key == "Aurora" || b.key == "Lava" || b.key == "Bloom" || b.key == "Curtain" || b.key == "Prism" || b.key == "Starfall")) night += 0.1f;     // they light themselves
            return Mathf.Lerp(night, day, Daylight());
        }

        static void Target_Post(ref SkyTarget __result, Map ___map)
        {
            try
            {
                if (___map == null) return;
                int depth = CesspitLayers.DepthOf(___map);
                if (depth < 1) return;
                __result.glow = Glow(depth);
                if (PitStars.Blazing(___map)) { __result.glow = 1f; __result.colors.sky = new Color(1f, 0.95f, 0.8f); return; }      // the floor blazes (PitStars.cs, round 1383)
                Color deep = new Color(0.22f, 0.42f, 0.55f);
                float k = Mathf.Clamp01(0.25f + 0.08f * depth);
                __result.colors.sky = Color.Lerp(__result.colors.sky, deep, k);
                if (depth > CesspitLayers.Unbottom)                                       // the abyss, deeper each layer (round 1215)
                    __result.colors.sky = Color.Lerp(__result.colors.sky, new Color(0.12f, 0.1f, 0.3f), Mathf.Clamp01(0.06f * (depth - CesspitLayers.Unbottom)));
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the light on a cesspit layer: " + e, 81223958); }
        }
    }
}
