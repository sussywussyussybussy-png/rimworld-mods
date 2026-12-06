// Sea weather: weathers carrying a SeaWeatherExtension happen only at sea, inside their latitude band, scaled by
// the "Sea weather and events" setting. The vanilla chooser weighs every WeatherDef by CurrentWeatherCommonality,
// which reads the biome's list; these aren't on any list, so they get their weight here.
using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class SeaWeatherExtension : DefModExtension
    {
        public float swellFactor = 1f;
        public float commonality = 1f;
        public float minLatitude = 0f;
        public float maxLatitude = 90f;
        public float waterspouts = 0f;     // chance multiplier for waterspouts while this weather lasts
    }

    public static class SeaWeather
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                h.Patch(AccessTools.Method(typeof(WeatherDecider), "CurrentWeatherCommonality"), null,
                    new HarmonyMethod(typeof(SeaWeather), "Commonality_Post"));
                notes.Add("sea weather: on");
            }
            catch (Exception e) { Log.Error("[Open Seas] could not add sea weather: " + e); notes.Add("sea weather: FAILED"); }
        }

        static void Commonality_Post(WeatherDef weather, Map ___map, ref float __result)
        {
            if (weather == null) return;
            SeaWeatherExtension ext = weather.GetModExtension<SeaWeatherExtension>();
            if (ext == null) return;
            __result = 0f;
            try
            {
                if (___map == null || OpenSeasMod.Settings.seaWeather <= 0f || !Sea.IsSeaMap(___map)) return;
                WeatherDef cur = ___map.weatherManager.curWeather;
                if (cur == weather && !weather.repeatable) return;
                if (!weather.temperatureRange.Includes(___map.mapTemperature.OutdoorTemp)) return;
                float lat = Sea.Latitude(___map);
                if (lat < ext.minLatitude || lat > ext.maxLatitude) return;
                // Warmer water near the equator breeds more storms; fades out toward the band's edge.
                float band = 1f;
                if (ext.maxLatitude < 90f) band = Math.Max(0.25f, 1f - lat / ext.maxLatitude);
                __result = ext.commonality * 2f * band * OpenSeasMod.Settings.seaWeather;
            }
            catch { __result = 0f; }
        }

        // The swell multiplier of the weather now, blended through the weather transition.
        public static float SwellFactor(Map map)
        {
            WeatherManager wm = map.weatherManager;
            float cur = FactorOf(wm.curWeather, map), last = FactorOf(wm.lastWeather, map);
            float t = wm.TransitionLerpFactor;
            return last + (cur - last) * t;
        }

        static float FactorOf(WeatherDef w, Map map)
        {
            if (w == null) return 1f;
            SeaWeatherExtension ext = w.GetModExtension<SeaWeatherExtension>();
            if (ext != null) return ext.swellFactor;
            // Vanilla weathers: wind and rain stir the sea a little.
            float f = 1f;
            if (w.rainRate > 0.5f) f += 0.3f;
            if (w.windSpeedFactor > 1.2f) f += (w.windSpeedFactor - 1f) * 0.6f;
            if (w.windSpeedFactor < 0.6f) f *= 0.7f;
            return f;
        }

        public static float Waterspouts(Map map)
        {
            WeatherDef w = map.weatherManager.curWeather;
            SeaWeatherExtension ext = w == null ? null : w.GetModExtension<SeaWeatherExtension>();
            return ext == null ? 0f : ext.waterspouts;
        }
    }
}
