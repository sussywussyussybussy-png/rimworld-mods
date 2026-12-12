// RAINBOWS IN THE SHALLOWS (round 1157). The prism perch of the crystal shallows flashes its sides when it turns, and
// in the high sun it throws rainbows. On the cesspit's own sea, from 11 to 15 o'clock, with no rain and a bright sky,
// each 250 ticks from PitHunt: a prism perch within ten cells of a colonist (who is awake) may flash (one in four):
// a little spray of colour round it, every hue, and that colonist gets "rainbows in the shallows" (+2, half a day;
// once a day each). ErrorOnce 81224409. Not tested in the game. C# 5.
// Round 1611: HighSun, Flash and Saw are shared with the crystal-water case, where a prism perch kept on the beach
// throws its rainbows for whoever stands watching it (PitCrystalCase.cs).
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitPrism
    {
        public const string Perch = "Fish_Pit_PrismPerch", Thought = "OS_PitThought_ShallowsRainbow";
        public const float Sight = 10f, Chance = 0.25f;
        static readonly Dictionary<int, int> seen = new Dictionary<int, int>();       // colonist id -> day seen

        public static void Tick(Map map)
        {
            if (map == null || !Cesspit.IsSurface(map) || !HighSun(map)) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            int day = GenDate.DaysPassed;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || !f.Spawned || f.Fish == null || f.Fish.defName != Perch || !Rand.Chance(Chance)) continue;
                Pawn who = null;
                for (int j = 0; j < ours.Count && who == null; j++)
                    if (ours[j].Awake() && ours[j].Position.InHorDistOf(f.Position, Sight)) who = ours[j];
                if (who == null) continue;
                Flash(f.DrawPos, map);
                Saw(who, day);
            }
        }

        // the high sun: 11 to 15 o'clock, no rain, a bright sky
        public static bool HighSun(Map map)
        {
            if (map == null) return false;
            int h = GenLocalDate.HourOfDay(map);
            return h >= 11 && h <= 14 && map.weatherManager.RainRate <= 0.05f && map.skyManager.CurSkyGlow >= 0.7f;
        }

        // "rainbows in the shallows", once a day each
        public static void Saw(Pawn who, int day)
        {
            if (who == null) return;
            int d;
            if (seen.TryGetValue(who.thingIDNumber, out d) && d == day) return;
            seen[who.thingIDNumber] = day;
            if (who.needs != null && who.needs.mood != null) PitThoughts.Give(who, Thought);
        }

        // a little spray of every colour round a point
        public static void Flash(Vector3 centre, Map map)
        {
            if (map == null) return;
            float start = Rand.Value;
            for (int k = 0; k < 6; k++)
            {
                Color c = Color.HSVToRGB((start + k / 6f) % 1f, 0.75f, 1f);
                c.a = 0.7f;
                Vector3 at = centre + new Vector3(Rand.Range(-0.8f, 0.8f), 0f, Rand.Range(-0.8f, 0.8f));
                FleckMaker.ThrowDustPuffThick(at, map, Rand.Range(0.35f, 0.6f), c);
            }
        }
    }
}
