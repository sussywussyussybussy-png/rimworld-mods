// LIGHTNING IN THE SHALLOWS (round 1637). The cesspit's own sea had its weather only as a reason to stay in (the
// ribbons do not dance in the rain, nobody paddles in it). Now, in a thunderstorm there (any weather that makes
// lightning strikes: Thundery), each 250 ticks from PitHunt, one time in about eight and never within Gap ticks of the
// last, lightning comes down into the crystal water: the game's own bolt and thunder (WeatherEvent_LightningStrike)
// on a cell of open, wadeable crystal water near the fish (never within Clear cells of anyone), and for a moment the
// whole of the shallows round it lights up green from underneath (pale glows over the crystal water within LitRadius).
// What is in the water feels it:
//  - every wild fish within KillRadius is killed three times in four (on top of whatever the bolt's own blast did),
//    and floats there belly up for anyone who wades out to fetch it: the storm's catch;
//  - every wild fish within StunRadius that lives lies stunned for FishStunMin to FishStunMax ticks, easy to take;
//  - anyone else standing in the crystal water within StunRadius is stunned a moment (WaderStun), and a colonist has
//    "lightning struck the water I was in" (OS_PitThought_LightningInTheWater, -4 for a day).
// Watched: every other colonist awake within Watch cells with a clear sight of it has "lightning in the shallows"
// (OS_PitThought_LightningShallows, +3 for a day), once a day each. A message says what came of it if anyone is on the
// map. Kept per map, not saved. ErrorOnce 81237960. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitShallowsStorm
    {
        public const string Seen = "OS_PitThought_LightningShallows", Struck = "OS_PitThought_LightningInTheWater";
        public const float Chance = 0.12f, KillRadius = 2.4f, KillChance = 0.75f, StunRadius = 6.5f, Clear = 5f, Watch = 32f, LitRadius = 9f;
        public const int Gap = 1500, FishStunMin = 600, FishStunMax = 1500, WaderStun = 150;

        static readonly Dictionary<int, int> last = new Dictionary<int, int>();        // surface map id -> tick of its last strike
        static readonly Dictionary<int, int> saw = new Dictionary<int, int>();         // colonist id -> day they last saw one

        // every 250 ticks from PitHunt
        public static void Tick(Map map)
        {
            if (map == null || !Cesspit.IsSurface(map) || !Thundery(map)) return;
            int now = Find.TickManager.TicksGame, had;
            if (last.TryGetValue(map.uniqueID, out had) && now >= had && now - had < Gap) return;
            if (!Rand.Chance(Chance)) return;
            IntVec3 c;
            if (!Spot(map, out c)) return;
            last[map.uniqueID] = now;
            Strike(map, c);
        }

        // a thunderstorm: weather that makes lightning strikes
        public static bool Thundery(Map map)
        {
            WeatherDef w = map == null || map.weatherManager == null ? null : map.weatherManager.curWeather;
            if (w == null) return false;
            if (w.eventMakers != null)
                for (int i = 0; i < w.eventMakers.Count; i++)
                {
                    WeatherEventMaker m = w.eventMakers[i];
                    if (m != null && m.eventClass != null && typeof(WeatherEvent_LightningStrike).IsAssignableFrom(m.eventClass)) return true;
                }
            return w.defName != null && w.defName.IndexOf("Thunder", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // open crystal water near the fish, with nobody close
        static bool Spot(Map map, out IntVec3 c)
        {
            var fish = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && f.Faction == null && CesspitFish.IsPitFish(f.Fish) && CesspitFish.IsCrystal(f.Position, map)) fish.Add(f);
            }
            for (int t = 0; t < 40; t++)
            {
                IntVec3 x = fish.Count > 0 && t < 30 ? fish.RandomElement().Position + GenRadial.RadialPattern[Rand.Range(0, 13)] : CellFinder.RandomCell(map);
                if (Ok(map, x, all)) { c = x; return true; }
            }
            c = IntVec3.Invalid;
            return false;
        }

        static bool Ok(Map map, IntVec3 x, IReadOnlyList<Pawn> all)
        {
            if (!x.InBounds(map) || !CesspitFish.IsCrystal(x, map) || !x.Standable(map) || x.Roofed(map) || x.Fogged(map) || x.GetEdifice(map) != null) return false;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || !p.Spawned || !p.Position.InHorDistOf(x, Clear)) continue;
                if (p.Faction != null || p.RaceProps.Humanlike) return false;        // nobody's own, nor any visitor
            }
            return true;
        }

        static void Strike(Map map, IntVec3 c)
        {
            // who is in the water round it, before the bolt
            var near = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p != null && !p.Dead && p.Spawned && p.Position.InHorDistOf(c, StunRadius) && CesspitFish.IsCrystal(p.Position, map)) near.Add(p);
            }
            map.weatherManager.eventHandler.AddEvent(new WeatherEvent_LightningStrike(map, c));
            Light(map, c);
            int dead = 0, stunned = 0;
            var struck = new HashSet<int>();
            for (int i = 0; i < near.Count; i++)
            {
                Pawn p = near[i];
                FishPawn f = p as FishPawn;
                bool wild = f != null && f.Faction == null;
                if (p.Dead || !p.Spawned) { if (wild) dead++; continue; }      // the bolt itself did for it
                if (wild)
                {
                    if (p.Position.InHorDistOf(c, KillRadius) && Rand.Chance(KillChance))
                    {
                        p.Kill(null);
                        if (p.Dead) { dead++; continue; }
                    }
                    if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(Rand.RangeInclusive(FishStunMin, FishStunMax), null, false, true, false);
                    if (stunned < 3 && p.Position.ShouldSpawnMotesAt(map)) MoteMaker.ThrowText(p.DrawPos, map, "belly up", new Color(0.8f, 1f, 0.95f), 2.5f);
                    stunned++;
                    continue;
                }
                if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(WaderStun, null, false, true, false);
                if (p.IsColonist)
                {
                    struck.Add(p.thingIDNumber);
                    PitThoughts.Give(p, Struck);
                }
            }
            Watched(map, c, struck);
            if (map.mapPawns.FreeColonistsSpawnedCount == 0) return;
            string what = "Lightning has come down into the crystal water off the beach, and for a moment the whole of the shallows lit up green from underneath, every fish in it showing like a bone held up to a lamp.";
            if (dead > 0) what += " " + (dead == 1 ? "One fish floats" : dead + " fish float") + " belly up where it struck, for anyone who wades out to fetch " + (dead == 1 ? "it" : "them") + ".";
            if (stunned > 0) what += " " + (stunned == 1 ? "Another lies" : stunned + " more lie") + " stunned in the water round it for a while.";
            Messages.Message(what, new LookTargets(new TargetInfo(c, map)), dead > 0 || stunned > 0 ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
        }

        // the shallows lit through from underneath, for a moment
        static void Light(Map map, IntVec3 c)
        {
            int n = GenRadial.NumCellsInRadius(LitRadius);
            for (int k = 0; k < 28; k++)
            {
                IntVec3 x = c + GenRadial.RadialPattern[Rand.Range(0, n)];
                if (!x.InBounds(map) || !CesspitFish.IsCrystal(x, map) || !x.ShouldSpawnMotesAt(map)) continue;
                FleckCreationData f = FleckMaker.GetDataStatic(x.ToVector3Shifted(), map, FleckDefOf.LightningGlow, Rand.Range(2.2f, 4.2f));
                f.instanceColor = new Color(0.62f, 1f, 0.88f, 0.55f);
                map.flecks.CreateFleck(f);
            }
        }

        static void Watched(Map map, IntVec3 c, HashSet<int> struck)
        {
            int day = GenDate.DaysPassed, had;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (struck.Contains(p.thingIDNumber) || p.Downed || !p.Awake() || !p.Position.InHorDistOf(c, Watch) || !GenSight.LineOfSight(p.Position, c, map, true)) continue;
                if (saw.TryGetValue(p.thingIDNumber, out had) && had == day) continue;
                saw[p.thingIDNumber] = day;
                PitThoughts.Give(p, Seen);
            }
        }
    }
}
