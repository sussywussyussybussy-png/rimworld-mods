// THE STRATUM'S NEW LIFE, XII (sea-life variety round, 13 Dec). Four more places of the ninth layer get a fourth
// creature, each with a use of its own to a diver (see PitStratumLife.cs, II to XI, for the first forty-four). Every 250
// ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE STARGAZER SQUID (the drowned observatory, at night): a firefly squid a finger long, studded with rows of blue
//    lights, that hangs over the lit floor and turns its own lights on and off in the patterns of the stars under it.
//    A diver within five cells who watches learns something from it (Intellectual +StarXp), "*a new star*". Once a
//    quarter of a day to each diver. The first time, a message.
//  - THE BROOD SEAHORSE (the drowned nursery, by day): a seahorse father with his pouch full, that gives birth among
//    the cradles in a spill of fry. A diver within five cells who sees it takes a good memory
//    (OS_PitThought_SeahorseBrood), "*a brood*". Once a day to each diver; the seahorse rests a while after. The first
//    time, a message.
//  - THE RULER FISH (the drowned school, by day): a cornetfish as straight as a ruler, its back marked off in even
//    ticks, that lies along the desks. A diver within five cells who measures by it learns to cut true (Crafting
//    +RulerXp), "*measured twice*". Once a quarter of a day to each diver. The first time, a message.
//  - THE FLYING GURNARD (the drowned pigeon loft, at night): a flying gurnard that spreads its wing fins like a pigeon
//    and walks the loft floor on its feelers, turning over the grit. Now and then it turns up a lost race ring and
//    leaves it at a diver's feet (five silver), "*a ring!*". Once half a day to each diver; the gurnard rests an hour
//    after. The first time, a message.
//
// ErrorOnce 81241200 (81241201 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXII
    {
        public const string Stargazer = "Fish_Pit_StargazerSquid", Seahorse = "Fish_Pit_BroodSeahorse", Ruler = "Fish_Pit_RulerFish", Gurnard = "Fish_Pit_FlyingGurnard";
        public const string BroodThought = "OS_PitThought_SeahorseBrood";
        public const float Reach = 5f, StarXp = 200f, RulerXp = 200f;
        public const int RingSilver = 5;
        public const int PerQuarter = 15000, PerHalf = 30000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool starTold, broodTold, rulerTold, ringTold;
        static Map last;

        static readonly Color Blue = new Color(0.55f, 0.8f, 1f), Ochre = new Color(1f, 0.8f, 0.45f), Chalk = new Color(0.9f, 0.95f, 0.85f), Ring = new Color(0.85f, 0.88f, 0.95f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); starTold = broodTold = rulerTold = ringTold = false; last = map; }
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
                    if (d == Stargazer) Taught(f, divers, now, 1, SkillDefOf.Intellectual, StarXp, "*a new star*", Blue, ref starTold,
                        "Over the observatory's lit floor a squid no longer than a finger hung quite still, studded all over with little blue lights, and as {0} watched it turned them off, and on again in a new pattern, and {0} looked down and saw it was the pattern of the lights in the slate under it: it was copying the stars. It went through a whole sky before it drifted off, and {0} has been working out the order of it since.");
                    else if (d == Seahorse) Brood(f, divers, now);
                    else if (d == Ruler) Taught(f, divers, now, 3, SkillDefOf.Crafting, RulerXp, "*measured twice*", Chalk, ref rulerTold,
                        "A cornetfish lay along the front desk of a drowned classroom as straight as a ruler, its back marked off in little even ticks, and let {0} lay a plank beside it and mark it off by them. It did not move. Every mark came out true. {0} has been cutting straighter since.");
                    else Bring(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XII (" + d + "): " + e, 81241200); }
            }
        }

        static bool Mine(string d) { return d == Stargazer || d == Seahorse || d == Ruler || d == Gurnard; }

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

        // ---- the stargazer squid and the ruler fish: something learned, watching
        static void Taught(FishPawn f, List<Pawn> divers, int now, int kind, SkillDef skill, float xp, string mote, Color col, ref bool told, string first)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                if (p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(skill);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(xp, true);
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

        // ---- the brood seahorse: a spill of fry among the cradles
        static void Brood(FishPawn h, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(BroodThought);
            if (t == null) return;
            bool any = false;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(h.Position, Reach) || Recently(p, 2, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 2, now);
                if (!any)
                {
                    any = true;
                    MoteMaker.ThrowText(h.DrawPos, h.Map, "*a brood*", Ochre, 3f);
                    if (!broodTold)
                    {
                        broodTold = true;
                        Messages.Message("Among the empty cradles of the drowned nursery a seahorse father, ochre, his pouch round as a plum, hooked his tail over the rail of one and began to rock, and the pouch opened, and out came his children: a spill of fry, a hundred of them, each a thread with two dots for eyes, drifting up past the painted ducks on the ceiling. " + p.LabelShort + " watched them all the way out of sight.",
                            new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
            }
            rest[h.thingIDNumber] = now + (any ? FishRest * 4 : Idle);
        }

        // ---- the flying gurnard: a lost race ring, turned up out of the grit
        static void Bring(FishPawn f, List<Pawn> divers, int now)
        {
            ThingDef def = ThingDefOf.Silver;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerHalf)) continue;
                if (!Rand.Chance(0.25f)) break;
                Thing t = ThingMaker.MakeThing(def);
                t.stackCount = RingSilver;
                GenPlace.TryPlaceThing(t, p.Position, p.Map, ThingPlaceMode.Near);
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*a ring!*", Ring, 3f);
                if (!ringTold)
                {
                    ringTold = true;
                    Messages.Message("A flying gurnard came walking across the loft floor on the little feelers under its chin, its great wing fins spread brown and blue like a pigeon showing off, turning over the grit as it went, and turned up a race ring, a little silver band with a number on it, from one of the sixteen birds that never came home. It pushed it to " + p.LabelShort + "'s feet and folded its wings.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
