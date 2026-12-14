// THE STRATUM'S NEW LIFE, XXXIX (sea-life variety round, 14 Dec). One creature more by night for the last four places
// that had three by night (see PitStratumLife.cs, II to XXXVIII, for the first hundred and fifty-two), each with a use of
// its own to a diver. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved). With these,
// every place in the cesspit has four creatures by day and four by night.
//
//  - THE MILLSTONE RAY (the drowned watermill, by night): a round grey ray grooved in furrows from the middle out like a
//    millstone, that lies on the stones at night and turns. A diver within five cells is given a handful of warm meal
//    ground fresh, and eats it (food +MealFood), "*fresh meal*". Only when they are hungry at all. Once a quarter of a
//    day to each diver. The first time, a message.
//  - THE CREAM SKIMMER (the drowned dairy, by night): a flat pale fish with a lower jaw like a skimming ladle, that
//    skims the cream off the milk pans at night. A diver within five cells is left a pail: MilkMin to MilkMax milk at
//    their feet, "*skimmed*". Once a day to each diver. The first time, a message.
//  - THE SPLICING EEL (the drowned ropewalk, by night): a long eel laid up in three strands like a rope, that walks
//    backwards down the ropewalk at night paying out yarn. A diver within five cells walks it back with it the whole
//    quarter mile, and is the better for the walk (joy +SpliceJoy), "*laid up*". Once a quarter of a day to each diver.
//    The first time, a message.
//  - THE SMOKER FISH (the drowned apiary, by night): a little round fish like a beekeeper's smoker, bellows-sided, a
//    thread of cool white smoke from its spout. A diver within five cells, in its smoke among the skeps, learns how a
//    garden is kept and its bees with it (Plants +SmokerXp), "*smoked*". Once a quarter of a day to each diver. The first
//    time, a message.
//
// ErrorOnce 81241362 (81241363 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXXIX
    {
        public const string Millstone = "Fish_Pit_MillstoneRay", Skimmer = "Fish_Pit_CreamSkimmer", Splicing = "Fish_Pit_SplicingEel", Smoker = "Fish_Pit_SmokerFish";
        public const float Reach = 5f, MealFood = 0.3f, SpliceJoy = 0.15f, SmokerXp = 150f;
        public const int MilkMin = 4, MilkMax = 8;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool millTold, skimTold, spliceTold, smokerTold;
        static Map last;

        static readonly Color Meal = new Color(0.95f, 0.9f, 0.75f), Cream = new Color(1f, 0.97f, 0.85f), Hemp = new Color(0.85f, 0.75f, 0.5f), Smoke = new Color(0.9f, 0.9f, 0.92f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); millTold = skimTold = spliceTold = smokerTold = false; last = map; }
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
                    if (d == Millstone) Fed(f, divers, now, 2, ref millTold);
                    else if (d == Skimmer) Milk(f, divers, now, 3, ref skimTold);
                    else if (d == Splicing) Walk(f, divers, now, 4, ref spliceTold);
                    else if (d == Smoker) Taught(f, divers, now, 5, SkillDefOf.Plants, SmokerXp, "*smoked*", Smoke, ref smokerTold, "Among the straw skeps of the drowned apiary, at night, went a little round fish shaped like a beekeeper's smoker, its sides working like bellows and a thread of cool white smoke going up from its spout; and in its smoke {0}, among the lime trees and the hives, understood how a garden is kept, and the bees with it, and what each one needs. A smoker fish. Somewhere a hive hummed, and was quiet.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXIX (" + d + "): " + e, 81241362); }
            }
        }

        static bool Mine(string d) { return d == Millstone || d == Skimmer || d == Splicing || d == Smoker; }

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

        // ---- the millstone ray: a handful of warm meal
        static void Fed(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.needs == null || p.needs.food == null) continue;
                if (p.needs.food.CurLevelPercentage > 0.9f) continue;
                p.needs.food.CurLevel = Mathf.Min(p.needs.food.MaxLevel, p.needs.food.CurLevel + MealFood);
                Acted(f, p, kind, now, "*fresh meal*", Meal);
                Told(ref told, "On the stone floor of the drowned watermill, at night, a round grey ray grooved from the middle out like a millstone lay on the bedstone and turned, slowly, as the wheel outside turned on no water; and when it lifted there was a handful of meal under it, ground fresh and still warm, and " + p.LabelShort + " ate it, and was the better fed. A millstone ray.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the cream skimmer: a pail of milk
        static void Milk(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            ThingDef milk = DefDatabase<ThingDef>.GetNamedSilentFail("Milk");
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (milk == null || !Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerDay)) continue;
                Thing t = ThingMaker.MakeThing(milk);
                t.stackCount = Rand.RangeInclusive(MilkMin, MilkMax);
                GenPlace.TryPlaceThing(t, p.Position, p.Map, ThingPlaceMode.Near);
                Acted(f, p, kind, now, "*skimmed*", Cream);
                Told(ref told, "In the drowned dairy, at night, a flat pale fish with a lower jaw like a skimming ladle went along the cool slate shelves taking the cream off the milk pans, and when it came to " + p.LabelShort + " it left a pail at their feet, full, the cream on top. A cream skimmer. The milk is cold, and fresh, and nobody can say from what.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the splicing eel: the walk back
        static void Walk(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.needs == null || p.needs.joy == null) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + SpliceJoy);
                Acted(f, p, kind, now, "*laid up*", Hemp);
                Told(ref told, "At the top of the drowned ropewalk, at night, a long eel laid up in three strands like a rope took a turn of yarn on the hook of the jack and began to walk backwards down the long shed, paying it out; and " + p.LabelShort + " walked backwards with it the whole quarter mile, in the dark, step for step, and back again, and came back feeling the better for it. A splicing eel.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
