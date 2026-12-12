// THE FISH RISE TO THE RAIN (round 1659). On the cesspit's own sea the rain was only ever a reason to stay in: the
// ribbons do not dance in it, nobody paddles, the perch throws no rainbows. Now, in an ordinary rain there (RainRate at
// least Wet, no lightning in it (PitShallowsStorm.Thundery), by day, PitBiomes.NightNow false), the shallows' fish come
// up to it, as fish do: each 250 ticks from PitHunt, each of the shallows' five (CesspitFish.Shallows) swimming wild
// in the crystal water rises one time in RiseOdds, and a ring spreads on the water where it is (the game's water
// ripple, with a small splash one time in three); now and then the rise is heard, a bright glassy plink
// (OS_Pit_RainRise, ShallowPlink1-2 from PitShallowsAudio.py). A glass minnow rises in a little burst of rings.
// Watched: a colonist awake, within Watch cells of at least Count of this look's rises and with a clear sight of
// them, has "the fish rose to the rain" (OS_PitThought_FishRoseToRain, +2 for half a day), once a day each: they are
// getting wet anyway, and this is what it buys them.
// Fishing: while the fish rise (Rising), the cesspit's fishing lands a full catch of the shallows' fish, as in the
// minnows' boil (PitShoreFishing.Swap).
// The first rise of a day with anyone on the map: a message. Kept per map, not saved. ErrorOnce 81238070.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitRainRise
    {
        public const string Thought = "OS_PitThought_FishRoseToRain", Sound = "OS_Pit_RainRise";
        public const float Wet = 0.3f, Watch = 14f;
        public const int RiseOdds = 3, Count = 3, MaxSounds = 2;

        static readonly Dictionary<int, int> told = new Dictionary<int, int>();       // surface map id -> day of its last message
        static readonly Dictionary<int, int> saw = new Dictionary<int, int>();        // colonist id -> day they last watched it

        // raining softly on the cesspit's own sea, by day: the shallows' fish are up to it
        public static bool Rising(Map map)
        {
            if (map == null || !Cesspit.IsSurface(map) || map.weatherManager == null || PitBiomes.NightNow()) return false;
            if (map.weatherManager.RainRate < Wet || map.weatherManager.SnowRate > 0.1f) return false;
            return !PitShallowsStorm.Thundery(map);
        }

        // every 250 ticks from PitHunt
        public static void Tick(Map map)
        {
            if (!Rising(map)) return;
            var rose = new List<IntVec3>();
            int sounds = 0;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Faction != null || f.Fish == null) continue;
                if (Array.IndexOf(CesspitFish.Shallows, f.Fish.defName) < 0 || !CesspitFish.IsCrystal(f.Position, map)) continue;
                if (Rand.Range(0, RiseOdds) != 0) continue;
                rose.Add(f.Position);
                Rise(map, f, ref sounds);
            }
            if (rose.Count == 0) return;
            Watched(map, rose);
            Tell(map, rose[0]);
        }

        static void Rise(Map map, FishPawn f, ref int sounds)
        {
            if (!f.Position.ShouldSpawnMotesAt(map)) return;
            Vector3 at = f.DrawPos;
            bool minnow = f.Fish.defName == PitBoil.Minnow;
            int rings = minnow ? Rand.RangeInclusive(2, 3) : 1;
            for (int k = 0; k < rings; k++)
            {
                Vector3 x = k == 0 ? at : at + new Vector3(Rand.Range(-0.5f, 0.5f), 0f, Rand.Range(-0.5f, 0.5f));
                FleckMaker.WaterRipple(x, map, minnow ? Rand.Range(0.6f, 0.9f) : Rand.Range(1.0f, 1.6f));
            }
            if (Rand.Chance(0.33f)) FleckMaker.WaterSplash(at, map, minnow ? 0.5f : 0.8f, Rand.Range(0.5f, 1.2f));
            if (sounds < MaxSounds && Rand.Chance(0.25f))
            {
                SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(Sound);
                if (s != null) try { s.PlayOneShot(new TargetInfo(f.Position, map)); sounds++; } catch { }
            }
        }

        // "the fish rose to the rain", once a day each, for whoever has Count rises in sight
        static void Watched(Map map, List<IntVec3> rose)
        {
            if (rose.Count < Count) return;
            int day = GenDate.DaysPassed, had;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Downed || !p.Awake() || p.needs == null || p.needs.mood == null) continue;
                if (saw.TryGetValue(p.thingIDNumber, out had) && had == day) continue;
                int n = 0;
                for (int k = 0; k < rose.Count && n < Count; k++)
                    if (p.Position.InHorDistOf(rose[k], Watch) && GenSight.LineOfSight(p.Position, rose[k], map, true)) n++;
                if (n < Count) continue;
                saw[p.thingIDNumber] = day;
                PitThoughts.Give(p, Thought);
            }
        }

        static void Tell(Map map, IntVec3 at)
        {
            int day = GenDate.DaysPassed, had;
            if (map.mapPawns.FreeColonistsSpawnedCount == 0) return;
            if (told.TryGetValue(map.uniqueID, out had) && had == day) return;
            told[map.uniqueID] = day;
            Messages.Message("It is raining on the cesspit's own sea, and the shallows' fish are coming up to it: rings spreading all over the crystal water, as if the rain were falling from underneath too. Fishing from the beach will be good while it lasts.",
                new LookTargets(new TargetInfo(at, map)), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
