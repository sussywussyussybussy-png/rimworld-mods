// THE STRATUM'S NEW LIFE, XV (sea-life variety round, 13 Dec). Four more places of the ninth layer that still had only
// six creatures get a seventh, each with a use of its own to a diver (see PitStratumLife.cs, II to XIV, for the first
// fifty-six). Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE CLOCKWORK TURTLE (the drowned toyshop, at night): a tin wind-up turtle, its shell lithographed red and gold,
//    run down on the boards with the key standing out of its back. A diver within five cells winds it and watches it
//    go (recreation +WindJoy), "*whirr*". Once a quarter of a day to each diver. The first time, a message.
//  - THE PORTRAIT PUFFER (the drowned photographer's studio, by day): a pufferfish that puffs itself round and sits in
//    the velvet chair, quite still, as if for the camera. A diver within five cells sits for their portrait with it
//    (OS_PitThought_PufferPortrait, +4, a day), "*click*". Once a day to each diver. The first time, a message.
//  - THE BONNETHEAD (the drowned town hall, at night): the smallest hammerhead, its head a rounded shovel, that knocks
//    it on the mayor's desk like a gavel until the chamber is quiet. A diver within five cells learns how a room is
//    called to order (Social +OrderXp), "*order!*". Once a quarter of a day to each diver. The first time, a message.
//  - THE WISH KOI (the wishing floor, by day): a golden koi that noses among the coins for the ones with wishes on them.
//    A diver within five cells, once a day, makes a wish: one time in WishChance it comes true (a random inspiration,
//    if they are not already inspired), and otherwise it was still a nice thing to do (recreation +WishJoy), "*a
//    wish*". The first time, a message.
//
// ErrorOnce 81241215 (81241216 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXV
    {
        public const string Turtle = "Fish_Pit_ClockworkTurtle", Puffer = "Fish_Pit_PortraitPuffer", Bonnet = "Fish_Pit_Bonnethead", Koi = "Fish_Pit_WishKoi";
        public const string PortraitThought = "OS_PitThought_PufferPortrait";
        public const float Reach = 5f, WindJoy = 0.12f, OrderXp = 200f, WishChance = 0.2f, WishJoy = 0.08f;
        public const int PerQuarter = 15000, PerHalf = 30000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool turtleTold, pufferTold, bonnetTold, koiTold;
        static Map last;

        static readonly Color Whirr = new Color(0.85f, 0.8f, 0.6f), Click = new Color(0.95f, 0.95f, 0.85f), Order = new Color(0.75f, 0.8f, 0.85f), Wish = new Color(1f, 0.75f, 0.3f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); turtleTold = pufferTold = bonnetTold = koiTold = false; last = map; }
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
                    if (d == Turtle) Wound(f, divers, now);
                    else if (d == Puffer) Sat(f, divers, now);
                    else if (d == Bonnet) Gavel(f, divers, now);
                    else Wished(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XV (" + d + "): " + e, 81241215); }
            }
        }

        static bool Mine(string d) { return d == Turtle || d == Puffer || d == Bonnet || d == Koi; }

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

        // ---- the clockwork turtle: wound, and watched go
        static void Wound(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null || p.needs.joy.CurLevel > 0.95f) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + WindJoy);
                Served(p, 1, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*whirr*", Whirr, 3f);
                Told(ref turtleTold, "On the boards between the toyshop's shelves a tin turtle had run down, its shell printed red and gold and green, the brass key standing up out of its back. " + p.LabelShort + " picked it up and wound it, eight turns, and set it down, and it went off across the floor with its tin flippers paddling and its head going side to side, and bumped into a shelf, and turned, and went on. It is still going.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the portrait puffer: a portrait sat for
        static void Sat(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(PortraitThought);
            if (t == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 2, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 2, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*click*", Click, 3f);
                Told(ref pufferTold, "In the drowned studio a pufferfish swam up into the velvet chair in front of the cameras, puffed itself round as a ball with every spine out, and sat there quite still with its solemn eyes on the lens, as if waiting for the cap to come off. " + p.LabelShort + " stood beside the chair with a hand on its back, and held still too, for as long as an old portrait takes.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the bonnethead: how a room is called to order
        static void Gavel(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 3, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(SkillDefOf.Social);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(OrderXp, true);
                Served(p, 3, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*order!*", Order, 3f);
                Told(ref bonnetTold, "In the dark of the council chamber a little shark with a head like a rounded shovel swam to the mayor's desk and knocked its head on it, once, twice, three times, like a gavel, and everything in the chamber went quiet, the crabs on the benches and the eels in the gallery, and " + p.LabelShort + " too. They have been thinking since about how that was done.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the wish koi: a wish made, and sometimes granted
        static void Wished(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerDay)) continue;
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*a wish*", Wish, 3f);
                bool granted = false;
                InspirationHandler ih = p.mindState != null ? p.mindState.inspirationHandler : null;
                if (ih != null && !ih.Inspired && Rand.Chance(WishChance))
                {
                    InspirationDef insp = ih.GetRandomAvailableInspirationDef();
                    if (insp != null) granted = ih.TryStartInspiration(insp, p.LabelShort + " made a wish over the golden koi on the wishing floor, and it came true.");
                }
                if (!granted && p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + WishJoy);
                Told(ref koiTold, "A koi, red-gold and white with fins like trailing silk, came nosing over the coins of the wishing floor, turning them over with its whiskered mouth, and stopped at " + p.LabelShort + "'s feet with a coin balanced on its lip. " + p.LabelShort + " took it, and made a wish, and dropped it back." + (granted ? " It came true." : " Nothing happened, that they know of yet."), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
