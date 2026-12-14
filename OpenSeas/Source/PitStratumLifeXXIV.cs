// THE STRATUM'S NEW LIFE, XXIV (sea-life variety round, 13 Dec). One creature more by night for four places that had
// three by night (see PitStratumLife.cs, II to XXIII, for the first ninety-two), each with a use of its own to a diver.
// Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE SEA TOAD (the brine lake, by night): a round pink-orange anglerfish that walks the lake's shore on fins like
//    little hands, and gulps the heavy brine to blow itself up when it is startled, and lets it out again in a cloud
//    of salt. A diver within five cells tastes it through the mask (Cooking +ToadXp), "*salt*". Once a quarter of a
//    day to each diver. The first time, a message.
//  - THE SEA SAPPHIRE (the prism, by night): a copepod as small as a grain of rice whose back is plates of crystal
//    laid so close they split the light: it flashes blue, gold, violet as it turns, and at one angle is not there at
//    all. A diver within five cells works out how (Intellectual +SapphireXp), "*it vanished*". Once a quarter of a day
//    to each diver. The first time, a message.
//  - THE SEA FIREFLY (starfall, by night): seed-shaped little shrimp in a shell like two halves of a bean, that squirt
//    clouds of blue light behind them in rows, a falling of their own. A diver within five cells is in among them (joy
//    +FireflyJoy), "*blue sparks*". Once a quarter of a day to each diver. The first time, a message.
//  - THE PEACOCK FLOUNDER (the hollow, by night): a flat fish lying on the moonlit sand with both eyes on top, dappled
//    with pale blue rings like the moonlight on the sand round it, and so still. A diver within five cells stops to
//    find it and is rested by it (rest +FlounderRest), "*still*". Once a quarter of a day to each diver. The first
//    time, a message.
//
// ErrorOnce 81241258 (81241259 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXIV
    {
        public const string Toad = "Fish_Pit_SeaToad", Sapphire = "Fish_Pit_SeaSapphire", Firefly = "Fish_Pit_SeaFirefly", Flounder = "Fish_Pit_Flounder";
        public const float Reach = 5f, FireflyJoy = 0.12f, FlounderRest = 0.1f, ToadXp = 150f, SapphireXp = 150f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool toadTold, sapphireTold, fireflyTold, flounderTold;
        static Map last;

        static readonly Color Salt = new Color(1f, 0.85f, 0.75f), Clear = new Color(0.8f, 0.95f, 1f), Blue = new Color(0.45f, 0.7f, 1f), Pale = new Color(0.9f, 0.9f, 0.85f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); toadTold = sapphireTold = fireflyTold = flounderTold = false; last = map; }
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
                    if (d == Toad) Taught(f, divers, now, 2, SkillDefOf.Cooking, ToadXp, "*salt*", Salt, ref toadTold, "A round pink thing walked up the brine lake's shore towards {0} on two fins like little hands, saw them, and blew itself up to twice its size with a gulp of the heavy brine: a sea toad, an anglerfish with a lure folded on its brow. When it let the brine go it came out in a cloud, and {0} tasted it through the mask, salt like no salt up top, bitter and mineral and somehow sweet after. {0} has been thinking about that taste in the kitchen since.");
                    else if (d == Sapphire) Taught(f, divers, now, 3, SkillDefOf.Intellectual, SapphireXp, "*it vanished*", Clear, ref sapphireTold, "A spark in the prism's water by {0} flashed blue, then gold, then violet, and then was not there: and turned, and was there again. A sea sapphire, a copepod no bigger than a grain of rice, its back laid with plates of crystal so fine they split the light the way the prism does, and at one angle send none of it back at all. {0} followed it for a long while working out the angle, and has been working on it since.");
                    else if (d == Firefly) Sparks(f, divers, now);
                    else Still(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXIV (" + d + "): " + e, 81241258); }
            }
        }

        static bool Mine(string d) { return d == Toad || d == Sapphire || d == Firefly || d == Flounder; }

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

        // ---- the sea toad, the sea sapphire: something learnt
        static void Taught(FishPawn f, List<Pawn> divers, int now, int kind, SkillDef skill, float xp, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(skill);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(xp, true);
                Served(p, kind, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the sea firefly: blue sparks
        static void Sparks(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + FireflyJoy);
                Served(p, 1, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*blue sparks*", Blue, 3f);
                Told(ref fireflyTold, "Something like seeds came up round " + p.LabelShort + " in starfall, a cloud of them, each in a shell like the two halves of a bean; and each squirted a puff of blue light behind it as it went, and another, and another, so that they drew falling lines of blue through the water. Sea fireflies. For a while " + p.LabelShort + " stood in the middle of a starfall of their own, and the stars falling outside it looked slow.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the peacock flounder: still
        static void Still(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.rest == null) continue;
                p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + FlounderRest);
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*still*", Pale, 3f);
                Told(ref flounderTold, p.LabelShort + " was most of the way past a patch of the hollow's moonlit sand before they saw that two eyes in it were looking up at them: a peacock flounder, flat on the bottom, dappled all over with pale blue rings exactly like the moonlight on the sand round it. It did not move. " + p.LabelShort + " stood and did not move either, for as long as it took to find the edge of it, and came away rested, as if they had slept.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
