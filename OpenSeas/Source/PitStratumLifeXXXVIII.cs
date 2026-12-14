// THE STRATUM'S NEW LIFE, XXXVIII (sea-life variety round, 14 Dec). One creature more by night for four places that
// had three by night (see PitStratumLife.cs, II to XXXVII, for the first hundred and forty-eight), each with a use of its
// own to a diver. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE PINSETTER CRAB (the drowned bowling alley, by night): a squat white crab striped red round the middle like a
//    pin, that goes up and down the lanes at night setting the pins up again, ten at a time, in its claws. A diver
//    within five cells bowls a ball down the lane it has set, and every pin goes down (OS_PitThought_BowledAStrike, +3,
//    half a day), "*strike*". Once a quarter of a day to each diver. The first time, a message.
//  - THE FORECAST FLOUNDER (the drowned weather station, by night): a big flat grey flounder with the sea areas of the
//    shipping forecast drawn on its back in fine dark lines, every one named. A diver within five cells reads it, and
//    learns how weather is made (Intellectual +ForecastXp), "*Dogger, Fisher*". Once a quarter of a day to each diver.
//    The first time, a message.
//  - THE OIL-CAN PUFFER (the drowned motor garage, by night): a round tin-grey puffer with a long thin spout of a snout,
//    that squirts a drop of oil into anything that squeaks. A diver within five cells watches it go round the car on
//    the ramp and learns how a machine is kept (Crafting +OilXp), "*squirt*". Once a quarter of a day to each diver.
//    The first time, a message.
//  - THE CAULKING EEL (the drowned boatyard, by night): a thin tarry eel that runs along the seams of the half-built
//    boat pressing oakum into them with its snout and sealing it with tar. A diver within five cells learns how a seam is
//    made tight (Construction +CaulkXp), "*caulked*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241359 (81241360 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXXVIII
    {
        public const string Pinsetter = "Fish_Pit_PinsetterCrab", Forecast = "Fish_Pit_ForecastFlounder", OilCan = "Fish_Pit_OilCanPuffer", Caulking = "Fish_Pit_CaulkingEel";
        public const string StrikeThought = "OS_PitThought_BowledAStrike";
        public const float Reach = 5f, ForecastXp = 150f, OilXp = 150f, CaulkXp = 150f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool pinTold, forecastTold, oilTold, caulkTold;
        static Map last;

        static readonly Color PinRed = new Color(1f, 0.45f, 0.4f), Chart = new Color(0.75f, 0.85f, 1f), Oil = new Color(0.85f, 0.8f, 0.5f), Tar = new Color(0.7f, 0.6f, 0.45f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); pinTold = forecastTold = oilTold = caulkTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                if (!Mine(f.Fish.defName)) continue;
                if (mine == null) mine = new List<FishPawn>();
                mine.Add(f);
            }
            if (mine == null) return;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < mine.Count; i++)
            {
                FishPawn f = mine[i];
                if (!f.Spawned || f.Dead || f.Downed || (f.stances != null && f.stances.stunner != null && f.stances.stunner.Stunned)) continue;
                string d = f.Fish.defName;
                try
                {
                    int at;
                    if (rest.TryGetValue(f.thingIDNumber, out at) && now < at) continue;
                    if (d == Pinsetter) Strike(f, divers, now, 2, ref pinTold);
                    else if (d == Forecast) Taught(f, divers, now, 3, SkillDefOf.Intellectual, ForecastXp, "*Dogger, Fisher*", Chart, ref forecastTold, "Over the yard of the drowned weather station, by the louvred screens, lay a big flat grey flounder with the sea areas of the shipping forecast drawn on its back in fine dark lines, every one named, Viking, Forties, Dogger, Fisher, German Bight; and {0} read it from end to end, and understood, for the first time, how the weather is made out at sea and comes in. A forecast flounder. Somewhere the pips went.");
                    else if (d == OilCan) Taught(f, divers, now, 4, SkillDefOf.Crafting, OilXp, "*squirt*", Oil, ref oilTold, "In the drowned motor garage a round tin-grey puffer with a long thin spout of a snout went round the car on the ramp, squirting a drop of oil into every hinge and joint that squeaked, the doors, the bonnet, the springs, and {0} followed it round and learnt how a machine is kept going. An oil-can puffer. It squirted {0} too, behind the knee, and the knee stopped squeaking.");
                    else if (d == Caulking) Taught(f, divers, now, 5, SkillDefOf.Construction, CaulkXp, "*caulked*", Tar, ref caulkTold, "Along the seams of the half-built boat in the drowned boatyard ran a thin tarry eel, pressing oakum into every gap between the planks with its snout and sealing it over with tar from its own skin; and {0}, watching it go from bow to stern, saw how a seam is made so tight that the sea cannot find it. A caulking eel. The boat will never be launched, but it would float.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXVIII (" + d + "): " + e, 81241359); }
            }
        }

        static bool Mine(string d) { return d == Pinsetter || d == Forecast || d == OilCan || d == Caulking; }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike && p.health != null;
        }

        static bool Recently(Pawn p, int kind, int now, int within)
        {
            int at;
            return helped.TryGetValue(p.thingIDNumber * 8 + kind, out at) && now - at < within;
        }
        static void Served(Pawn p, int kind, int now) { helped[p.thingIDNumber * 8 + kind] = now; }

        static void Told(ref bool told, string text, Pawn p)
        {
            if (told) return;
            told = true;
            Messages.Message(text, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Acted(FishPawn f, Pawn p, int kind, int now, string mote, Color col)
        {
            Served(p, kind, now);
            rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
            MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
        }

        // ---- the feejee mermaid and the safelight shrimp: something learnt
        static void Taught(FishPawn f, List<Pawn> divers, int now, int kind, SkillDef skill, float xp, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(skill);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(xp, true);
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the pinsetter crab: a strike
        static void Strike(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(StrikeThought);
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || th == null || p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(th);
                Acted(f, p, kind, now, "*strike*", PinRed);
                Told(ref told, "Down at the end of a lane in the drowned bowling alley a squat white crab striped red round the middle like a pin had just set all ten up again, in its claws, and scuttled off into the dark behind; so " + p.LabelShort + " took a ball off the rack and bowled it, slowly, down the dull pale lane under the water, and every pin went down. A pinsetter crab. Over the lane, on the scoreboard, somebody's last frame was finished at last.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
