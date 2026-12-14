// THE STRATUM'S NEW LIFE, XLIV (sea-life variety round, 14 Dec). A fifth creature by day for four more places that had
// only eight, the seventh layer's fallen stars, the sixth's ship graveyard, and the eighth's hollow moon and black maw,
// each with a use of its own to a diver, the same way as XLIII (PitStratumLifeXLIII.cs). Every 250 ticks on a cesspit
// layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE RATFISH (the fallen stars, by day): a chimaera, a ghost shark, silver and brown with green eyes like a cat's
//    that shine back the starstones' light, a venom spine on its back, and tooth plates like a rabbit's that grind. It
//    grinds the crust off the fallen stones, and what is left in its wake glitters: a diver within five cells finds a
//    few flecks of star iron (RatSteelMin to RatSteelMax steel), and one time in RatGold a bead of something brighter
//    (a gold), "*star iron*". Once a quarter of a day to each diver. The first time, a message.
//  - THE TRIPOD FISH (the hollow moon, by day): a pale fish that stands on the dust on three long fin rays like a
//    camera's legs, facing the current, perfectly still, waiting for food to come to it. A diver within five cells who
//    watches it learns to hold still the same way (Shooting +TripodXp), "*perfectly still*". Once a quarter of a day to
//    each diver. The first time, a message.
//  - THE SABRETOOTH FISH (the black maw, by day): a little fish with fangs too long for its face, that swallows what it
//    can and some things it can't. Now and then it spits out at a diver's feet a whole fish it could not get down (one
//    of the maw's own, SpitFish), "*spat out*". Once a quarter of a day to each diver. The first time, a message.
//  - THE WOLFFISH (the ship graveyard, by day): a long grey fish with a face like an old dog's and crushing teeth, that
//    eats crabs and urchins shell and all, and bites the barnacle crust off the wrecks to get at them: what falls out of
//    the crust is the wreck's, a little steel (WolfSteelMin to WolfSteelMax), and one time in WolfPart a component,
//    "*crunch*". Once a quarter of a day to each diver within five cells. The first time, a message.
//
// ErrorOnce 81241442 (81241443 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXLIV
    {
        public const string Rat = "Fish_Pit_Ratfish", Tripod = "Fish_Pit_TripodFish", Sabre = "Fish_Pit_SabretoothFish", Wolf = "Fish_Pit_Wolffish";
        public const string SpitFish = "Fish_Pit_Viperfish";
        public const float Reach = 5f, TripodXp = 150f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250, RatSteelMin = 2, RatSteelMax = 4, RatGold = 6, WolfSteelMin = 3, WolfSteelMax = 6, WolfPart = 4;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool ratTold, tripodTold, sabreTold, wolfTold;
        static Map last;

        static readonly Color Star = new Color(0.85f, 0.9f, 1f), Pale = new Color(0.9f, 0.9f, 0.85f), Fang = new Color(1f, 0.8f, 0.7f), Rust = new Color(0.8f, 0.6f, 0.45f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); ratTold = tripodTold = sabreTold = wolfTold = false; last = map; }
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
                    if (d == Rat) Ground(f, divers, now, 1);
                    else if (d == Tripod) Stood(f, divers, now, 2);
                    else if (d == Sabre) Spat(f, divers, now, 3);
                    else if (d == Wolf) Crunched(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLIV (" + d + "): " + e, 81241442); }
            }
        }

        static bool Mine(string d) { return d == Rat || d == Tripod || d == Sabre || d == Wolf; }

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

        static void Give(Map map, IntVec3 at, ThingDef def, int n)
        {
            if (def == null || n <= 0) return;
            Thing t = ThingMaker.MakeThing(def);
            t.stackCount = Mathf.Min(n, def.stackLimit);
            GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
        }

        // ---- the ratfish: the starstones' crust ground off, and star iron in its wake
        static void Ground(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                bool gold = Rand.RangeInclusive(1, RatGold) == 1;
                Give(f.Map, p.Position, ThingDefOf.Steel, Rand.RangeInclusive(RatSteelMin, RatSteelMax));
                if (gold) Give(f.Map, p.Position, ThingDefOf.Gold, 1);
                Acted(f, p, kind, now, "*star iron*", Star);
                Told(ref ratTold, "Among the fallen stars a ratfish came past " + p.LabelShort + ", silver and brown, a ghost shark with green eyes like a cat's that shone back the starstones' light, grinding the crust off a stone with tooth plates like a rabbit's; and in its wake the dust glittered. Flecks of star iron, from inside the stone" + (gold ? ", and one bead of something brighter." : "."), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the tripod fish: stillness, learnt
        static void Stood(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(SkillDefOf.Shooting);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(TripodXp, true);
                Acted(f, p, kind, now, "*perfectly still*", Pale);
                Told(ref tripodTold, "On the hollow moon's dust a pale fish stood up on three long fin rays like a camera's legs, facing into the current, and did not move. Not at all. " + p.LabelShort + " watched it a long time, and it never moved, until something small drifted into its mouth. " + p.LabelShort + " holds a gun a little steadier since.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the sabretooth fish: a whole fish it could not get down
        static void Spat(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThingDef spit = DefDatabase<ThingDef>.GetNamedSilentFail(SpitFish);
            if (spit == null) { rest[f.thingIDNumber] = now + PerQuarter; return; }
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                Give(f.Map, p.Position, spit, 1);
                Acted(f, p, kind, now, "*spat out*", Fang);
                Told(ref sabreTold, "Among the maw's teeth a little fish with fangs too long for its face came up to " + p.LabelShort + " with something sticking out of its mouth that was bigger than it was, and worked at it, and gave up, and spat it out at their feet: a whole " + spit.label + ", hardly marked. A sabretooth fish, that swallows what it can and some things it can't.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the wolffish: the wrecks' crust bitten off, and what falls out
        static void Crunched(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                bool part = Rand.RangeInclusive(1, WolfPart) == 1;
                Give(f.Map, p.Position, ThingDefOf.Steel, Rand.RangeInclusive(WolfSteelMin, WolfSteelMax));
                if (part) Give(f.Map, p.Position, ThingDefOf.ComponentIndustrial, 1);
                Acted(f, p, kind, now, "*crunch*", Rust);
                Told(ref wolfTold, "In the ship graveyard a long grey fish with a face like an old dog's bit the barnacle crust off a wreck beside " + p.LabelShort + ", crunching, for the crabs in it, and out of the crust fell what the wreck had been: a few rusty bolts and plates" + (part ? ", and a whole fitting, still good." : ".") + " A wolffish. It looked at them as if they ought to say thank you.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
