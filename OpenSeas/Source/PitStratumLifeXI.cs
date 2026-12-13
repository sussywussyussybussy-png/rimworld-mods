// THE STRATUM'S NEW LIFE, XI (sea-life variety round, 13 Dec). Four more places of the ninth layer get a fourth
// creature, each with a use of its own to a diver (see PitStratumLife.cs, II to X, for the first forty). Every 250 ticks
// on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE ARCHERFISH (the upturned aquarium, by day): an archerfish, silver with black bars, that shoots down flies
//    with a jet of water spat from its mouth, and in the aquarium spits at the lamps behind the glass. A diver within
//    five cells who watches it learns something of aiming from it (Shooting +ArcherXp), "*pfft!*". Once a quarter of a
//    day to each diver. The first time, a message.
//  - THE HARLEQUIN SHRIMP (the drowned theatre, at night): a harlequin shrimp, white with pink-edged blue spots and
//    great flat claws like painted fans, that dances in the one light on the empty stage. A diver within five cells is
//    entertained (recreation +HarlequinJoy), "*a little dance*". Once a quarter of a day to each diver. The first time,
//    a message.
//  - THE BALLOON PUFFER (the drowned fairground, by day): a pufferfish that blows itself up round as a fairground
//    balloon and bobs among the stalls, and now and then knocks a prize off a shelf. One within five cells of a diver
//    now and then nudges one to them (two chocolate, at their feet), "*a prize!*". Once half a day to each diver; the
//    puffer rests an hour after. The first time, a message.
//  - THE CANDY CRAB (the drowned ice-cream parlour, at night): a candy crab, pink and white and dotted like a sugared
//    almond, that lives under the glass of the counters among the tubs. A hungry diver within five cells (food under
//    six tenths) is brought a scoop of the ice cream that never melts (food +CandyFood of the most they can hold),
//    "*a scoop*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241196 (81241197 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXI
    {
        public const string Archer = "Fish_Pit_Archerfish", Harlequin = "Fish_Pit_HarlequinShrimp", Puffer = "Fish_Pit_BalloonPuffer", Candy = "Fish_Pit_CandyCrab";
        public const float Reach = 5f, ArcherXp = 200f, HarlequinJoy = 0.12f, CandyFood = 0.12f;
        public const int ChocolateCount = 2;
        public const int PerQuarter = 15000, PerHalf = 30000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool archerTold, harlequinTold, pufferTold, candyTold;
        static Map last;

        static readonly Color Splash = new Color(0.6f, 0.85f, 1f), Pink = new Color(1f, 0.6f, 0.8f), Prize = new Color(1f, 0.8f, 0.3f), Cream = new Color(1f, 0.9f, 0.85f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); archerTold = harlequinTold = pufferTold = candyTold = false; last = map; }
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
                    if (d == Archer) Aimed(f, divers, now);
                    else if (d == Harlequin) Danced(f, divers, now);
                    else if (d == Puffer) Bring(f, divers, now, 3, "Chocolate", ChocolateCount, "*a prize!*", Prize, ref pufferTold,
                        "A pufferfish blown up round as a fairground balloon came bobbing along the stalls, bumped against a shelf of prizes, and knocked one off, and it rolled to {0}'s feet. The puffer looked at it, and at them, and let its breath out and went off small and pleased with itself.");
                    else Scoop(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XI (" + d + "): " + e, 81241196); }
            }
        }

        static bool Mine(string d) { return d == Archer || d == Harlequin || d == Puffer || d == Candy; }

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

        // ---- the archerfish: aiming, watched
        static void Aimed(FishPawn a, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(a.Position, Reach) || Recently(p, 1, now, PerQuarter)) continue;
                if (p.skills != null)
                {
                    SkillRecord sk = p.skills.GetSkill(SkillDefOf.Shooting);
                    if (sk != null && !sk.TotallyDisabled) sk.Learn(ArcherXp, true);
                }
                Served(p, 1, now);
                rest[a.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(a.DrawPos, a.Map, "*pfft!*", Splash, 3f);
                if (!archerTold)
                {
                    archerTold = true;
                    Messages.Message("Along the aquarium's glass an archerfish, silver with black bars, lined itself up under one of the lamps in the dry rooms, looked a long moment, and spat: a thin jet of water that struck the glass exactly level with the bulb. It did it again, and again, never missing. " + p.LabelShort + " watched how it judged the bend of the light through the water, and has been thinking about aim since.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[a.thingIDNumber] = now + Idle;
        }

        // ---- the harlequin shrimp: a little dance on the empty stage
        static void Danced(FishPawn h, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(h.Position, Reach) || Recently(p, 2, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null || p.needs.joy.CurLevel > 0.95f) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + HarlequinJoy);
                Served(p, 2, now);
                rest[h.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(h.DrawPos, h.Map, "*a little dance*", Pink, 3f);
                if (!harlequinTold)
                {
                    harlequinTold = true;
                    Messages.Message("In the one light on the drowned theatre's empty stage a harlequin shrimp was dancing: white, with blue spots edged in pink, waving its great flat claws like a pair of painted fans, stepping this way and that on its little legs. It danced for " + p.LabelShort + " a good while, and bowed, or something like it, and went into the wings.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[h.thingIDNumber] = now + Idle;
        }

        // ---- the candy crab: a scoop of the ice cream that never melts
        static void Scoop(FishPawn c, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(c.Position, Reach) || Recently(p, 4, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.food == null || p.needs.food.CurLevelPercentage > 0.6f) continue;
                p.needs.food.CurLevelPercentage = Mathf.Min(1f, p.needs.food.CurLevelPercentage + CandyFood);
                Served(p, 4, now);
                rest[c.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(c.DrawPos, c.Map, "*a scoop*", Cream, 3f);
                if (!candyTold)
                {
                    candyTold = true;
                    Messages.Message("A little crab, pink and white and dotted like a sugared almond, came out from under the glass of the parlour's counter carrying a scoop of the ice cream that never melts in its claws, a colour with no name, and held it up to " + p.LabelShort + ". It tasted of something from a long time ago.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[c.thingIDNumber] = now + Idle;
        }

        // ---- the balloon puffer: each now and then finds a diver something, at their feet
        static void Bring(FishPawn f, List<Pawn> divers, int now, int kind, string what, int count, string mote, Color col, ref bool told, string first)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(what);
            if (def == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerHalf)) continue;
                if (!Rand.Chance(0.25f)) break;
                Thing t = ThingMaker.MakeThing(def);
                t.stackCount = Mathf.Min(count, def.stackLimit);
                GenPlace.TryPlaceThing(t, p.Position, p.Map, ThingPlaceMode.Near);
                Served(p, kind, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
                if (!told)
                {
                    told = true;
                    Messages.Message(string.Format(first, p.LabelShort), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

    }
}
