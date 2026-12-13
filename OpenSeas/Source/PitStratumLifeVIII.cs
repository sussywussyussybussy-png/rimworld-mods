// THE STRATUM'S NEW LIFE, VIII (sea-life variety round, 13 Dec). Four more places of the ninth layer get a fourth
// creature, each with a use of its own to a diver (see PitStratumLife.cs, II to VII, for the first twenty-eight). Every
// 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE CANAL CRAYFISH (the drowned canal lock, at night): a big signal crayfish, blue-grey with red underneath its
//    claws, that lives in the chinks of the lock walls and picks over what falls in off the boats. One within five cells
//    of a diver now and then brings out something a boatman dropped (five to twelve silver, at their feet), "*click,
//    click*". Once half a day to each diver; the crayfish rests an hour after. The first time, a message.
//  - THE MILKFISH (the drowned dairy, by day): a milkfish, long and silver as a herring but bigger, with a little mouth
//    and a deep forked tail, that has learned which milk pans on the slate shelves are still sweet. One within five cells
//    of a diver now and then leads them to one (three milk, at their feet), "*a sweet pan*". Once half a day to each
//    diver; the milkfish rests an hour after. The first time, a message.
//  - THE OPERATOR OCTOPUS (the drowned telephone exchange, at night): a small octopus that sits at a switchboard with a
//    cord in every arm, plugging and unplugging, the little lamps going on and off under it. A diver within five cells
//    who sits by it a while picks up the knack of the board's talk (Social +200 experience, recreation +0.05), "*number,
//    please*". Once a quarter of a day to each diver. The first time, a message.
//  - THE DIVING BEETLE (the drowned motor garage, by day): a great diving beetle, black-green with a yellow rim, that
//    carries its own bubble of air under its wing-cases and noses about the inspection pit. One within five cells of a
//    diver now and then turns up an oil can that is still sealed (four chemfuel, at their feet), "*tink*". Once half a
//    day to each diver; the beetle rests an hour after. The first time, a message.
//
// ErrorOnce 81241178 (81241179 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeVIII
    {
        public const string Crayfish = "Fish_Pit_CanalCrayfish", Milkfish = "Fish_Pit_Milkfish", Operator = "Fish_Pit_OperatorOctopus", Beetle = "Fish_Pit_DivingBeetle";
        public const float Reach = 5f, OperatorXp = 200f, OperatorJoy = 0.05f;
        public const int SilverMin = 5, SilverMax = 12, MilkCount = 3, FuelCount = 4;
        public const int PerQuarter = 15000, PerHalf = 30000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool crayTold, milkTold, opTold, beetleTold;
        static Map last;

        static readonly Color Click = new Color(0.7f, 0.8f, 0.95f), Cream = new Color(1f, 0.98f, 0.88f), Lamp = new Color(1f, 0.85f, 0.5f), Tink = new Color(0.75f, 0.9f, 0.6f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); crayTold = milkTold = opTold = beetleTold = false; last = map; }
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
                    if (d == Crayfish) Bring(f, divers, now, 1, "Silver", Rand.RangeInclusive(SilverMin, SilverMax), "*click, click*", Click, ref crayTold,
                        "A crayfish as big as a hand, blue-grey with its claws red underneath, came out of a chink in the lock wall and dropped something at {0}'s feet and went back in: a few coins, out of some boatman's pocket, a hundred years ago.");
                    else if (d == Milkfish) Bring(f, divers, now, 2, "Milk", MilkCount, "*a sweet pan*", Cream, ref milkTold,
                        "A long silver fish in the drowned dairy, a milkfish, went along the slate shelves past all the soured pans and stopped at one, and stayed there, nosing it, until {0} came to look. It was still sweet. The milkfish had a little of the cream.");
                    else if (d == Operator) Board(f, divers, now);
                    else Bring(f, divers, now, 4, "Chemfuel", FuelCount, "*tink*", Tink, ref beetleTold,
                        "A diving beetle as big as a fist, black-green with a yellow rim to its wing-cases and a bubble of air carried under them, nosed about the bottom of the inspection pit and pushed an oil can out from under the car, tink, against {0}'s boot. It is still sealed.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, VIII (" + d + "): " + e, 81241178); }
            }
        }

        static bool Mine(string d) { return d == Crayfish || d == Milkfish || d == Operator || d == Beetle; }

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

        // ---- the crayfish, the milkfish and the beetle: each now and then finds a diver something, at their feet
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

        // ---- the operator octopus: the knack of the board
        static void Board(FishPawn o, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(o.Position, Reach) || Recently(p, 3, now, PerQuarter)) continue;
                if (p.skills != null)
                {
                    SkillRecord s = p.skills.GetSkill(SkillDefOf.Social);
                    if (s != null && !s.TotallyDisabled) s.Learn(OperatorXp, true);
                }
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + OperatorJoy);
                Served(p, 3, now);
                rest[o.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(o.DrawPos, o.Map, "*number, please*", Lamp, 3f);
                if (!opTold)
                {
                    opTold = true;
                    Messages.Message("At a switchboard in the drowned exchange a little octopus sits on the stool with a cord in every arm, plugging and unplugging, the lamps going on and off under it, connecting nobody to nobody all night. " + p.LabelShort + " sat by it a while and came away with the knack of the talk.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[o.thingIDNumber] = now + Idle;
        }
    }
}
