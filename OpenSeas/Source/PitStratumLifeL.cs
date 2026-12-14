// THE STRATUM'S NEW LIFE, L (sea-life variety round, 14 Dec). A fifth creature by day for four more places that had
// only eight, the egg orchard, the upside-down sea, the drowned kitchen and the salt cathedral, each with a use of its
// own to a diver, the same way as XLIX (PitStratumLifeXLIX.cs). Every 250 ticks on a cesspit layer, from PitHunt. Kept
// while the layer is (not saved).
//
//  - THE CANDLING GOBY (the egg orchard, by day): a pale pink sand goby spotted orange, with its eyes on top of its head,
//    that carries an egg from the trees about in its mouth and holds it up to the light the way a farmer candles eggs;
//    a diver within five cells sees what is curled inside and learns which are alive (Animals +GobyXp), "*candled*".
//    Once a quarter of a day to each diver. The first time, a message.
//  - THE HALFBEAK (the upside-down sea, by day): a long thin silver fish whose lower jaw runs out into a beak tipped red,
//    that lives just under the surface, and here the surface is the floor; it skips along it overhead, or underfoot,
//    like a thrown stone (OS_PitThought_SkippedStone, +2, half a day), "*skip skip skip*". Once a quarter of a day to
//    each diver. The first time, a message.
//  - THE LATTICE FLOUNDER (the drowned kitchen, by day): a flatfish crusted gold and brown in a criss-cross like the top
//    of a pie, that lies on the oven trays with both eyes up; a diver within five cells, looking at how it is laid,
//    learns how a lattice is woven (Cooking +FlounderXp), "*a lattice*". Once a quarter of a day to each diver. The first
//    time, a message.
//  - THE SALT PUFFER (the salt cathedral, by day): a round rose puffer whose skin is crusted with little cubes of salt;
//    startled by a diver within five cells it puffs up, and the crust cracks off it in a shower (OS_SeaSalt,
//    PufferSalt, at its feet), "*puff!*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241511 (81241512 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeL
    {
        public const string Goby = "Fish_Pit_CandlingGoby", Halfbeak = "Fish_Pit_Halfbeak", Flounder = "Fish_Pit_LatticeFlounder", Puffer = "Fish_Pit_SaltPuffer";
        public const string SkipThought = "OS_PitThought_SkippedStone";
        public const float Reach = 5f, GobyXp = 200f, FlounderXp = 200f;
        public const int PufferSalt = 3;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool gobyTold, halfbeakTold, flounderTold, pufferTold;
        static Map last;

        static readonly Color Pink = new Color(1f, 0.75f, 0.8f), Silver = new Color(0.75f, 0.88f, 1f), Crust = new Color(1f, 0.82f, 0.5f), Salt = new Color(1f, 0.95f, 0.96f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); gobyTold = halfbeakTold = flounderTold = pufferTold = false; last = map; }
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
                    if (d == Goby) Taught(f, divers, now, 1, SkillDefOf.Animals, GobyXp, "*candled*", Pink, ref gobyTold, "A little pink goby in the egg orchard swam up to {0} with one of the trees' eggs in its mouth, a ball of jelly the size of a grape, and held it up into the light, and turned it, the way a farmer candles an egg; {0} saw the thing curled up inside it move. They have learned to tell which of the eggs are alive.");
                    else if (d == Halfbeak) Moved(f, divers, now, 2, SkipThought, "*skip skip skip*", Silver, ref halfbeakTold, "A long thin silver fish with a beak tipped red went skipping along the surface past {0}, the way a stone skips on a pond, six, seven, eight times; and here the surface is the floor, so it skipped along it upside down. {0} watched it go all the way.");
                    else if (d == Flounder) Taught(f, divers, now, 3, SkillDefOf.Cooking, FlounderXp, "*a lattice*", Crust, ref flounderTold, "On an oven tray in the drowned kitchen lay a flatfish crusted gold and brown in a criss-cross, for all the world like the top of a pie, and {0} looked at it so long, working out how the strips went over and under, that they will make a better lattice for it.");
                    else if (d == Puffer) Gave(f, divers, now, 4, "OS_SeaSalt", PufferSalt, "*puff!*", Salt, ref pufferTold, "A round rose-coloured fish crusted all over with little cubes of salt took fright at {0} in the salt cathedral and blew itself up like a ball, and the crust cracked off it all at once in a shower of salt. When it had swum off, a good deal smaller, the salt was lying there for the taking.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, L (" + d + "): " + e, 81241511); }
            }
        }

        static bool Mine(string d) { return d == Goby || d == Halfbeak || d == Flounder || d == Puffer; }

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

        static void Told(ref bool told, string text, Thing at)
        {
            if (told) return;
            told = true;
            Messages.Message(text, new LookTargets(at), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Acted(FishPawn f, Pawn p, int kind, int now, string mote, Color col)
        {
            Served(p, kind, now);
            rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
            MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
        }

        // ---- the comb jelly and the drum: a memory for a diver nearby
        static void Moved(FishPawn f, List<Pawn> divers, int now, int kind, string thought, string mote, Color col, ref bool told, string text)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(thought);
            for (int i = 0; i < divers.Count && t != null; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the blenny: a diver nearby learns a little of something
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
        // ---- the puffer: something left at its feet for a diver nearby
        static void Gave(FishPawn f, List<Pawn> divers, int now, int kind, string what, int count, string mote, Color col, ref bool told, string text)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(what);
            for (int i = 0; i < divers.Count && def != null; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                Thing t = ThingMaker.MakeThing(def);
                t.stackCount = count;
                GenPlace.TryPlaceThing(t, f.Position, f.Map, ThingPlaceMode.Near);
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
