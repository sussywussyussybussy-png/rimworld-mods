// THE STRATUM'S NEW LIFE, LI (sea-life variety round, 14 Dec). A fifth creature by day for four more places that had
// only eight, the wishing floor, the upturned aquarium, the lost property office and the drowned bathhouse, each with a
// use of its own to a diver, the same way as L (PitStratumLifeL.cs). Every 250 ticks on a cesspit layer, from PitHunt.
// Kept while the layer is (not saved).
//
//  - THE TRIBUTE DORY (the wishing floor, by day): a John Dory, tall, flat and gold-grey, with the round black thumb-
//    mark on its side the old story says was left by the fisherman who took a coin from its mouth; it noses up coins
//    off the floor and, when a diver comes within five cells, spits one up spinning. Heads, and the diver feels lucky
//    (OS_PitThought_CalledHeads, +3, half a day), "*heads!*"; tails, and the coin is theirs (DoryTails silver at its
//    feet), "*tails*". Once a quarter of a day to each diver. The first time of each, a message.
//  - THE NEST GOURAMI (the upturned aquarium, by day): a paradise fish banded blue and red, long fins trailing, that
//    builds a raft of bubbles against the underside of the glass, one at a time; a diver within five cells, watching it
//    set each bubble, learns how a roof is raised (Construction +GouramiXp), "*bubble, bubble*". Once a quarter of a
//    day to each diver. The first time, a message.
//  - THE FINDER GURNARD (the lost property office, by day): a sea robin, red with blue wings of fins, that walks the
//    bottom shelves on the three finger-rays under each pectoral fin, turning things over; near a diver within five
//    cells it turns up odd gloves and socks (Cloth, GurnardCloth, at its feet), "*found!*". Once a quarter of a day to
//    each diver. The first time, a message.
//  - THE STEAM BLENNY (the drowned bathhouse, by day): a fat little pink blenny with frilled brows that sits in the
//    mouth of a hot-water pipe with its eyes half shut; a diver within five cells who is not yet rested gets drowsy
//    too and rests a little standing up (rest +BlennyRest), "*drowsy*". Once a quarter of a day to each diver. The
//    first time, a message.
//
// ErrorOnce 81241518 (81241519 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLI
    {
        public const string Dory = "Fish_Pit_TributeDory", Gourami = "Fish_Pit_NestGourami", Gurnard = "Fish_Pit_FinderGurnard", Blenny = "Fish_Pit_SteamBlenny";
        public const string HeadsThought = "OS_PitThought_CalledHeads";
        public const float Reach = 5f, GouramiXp = 200f, BlennyRest = 0.15f;
        public const int DoryTails = 2, GurnardCloth = 5;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool headsTold, tailsTold, gouramiTold, gurnardTold, blennyTold;
        static Map last;

        static readonly Color Gold = new Color(1f, 0.85f, 0.45f), Bubble = new Color(0.7f, 0.9f, 1f), Robin = new Color(1f, 0.6f, 0.5f), Steam = new Color(1f, 0.85f, 0.88f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); headsTold = tailsTold = gouramiTold = gurnardTold = blennyTold = false; last = map; }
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
                    if (d == Dory) Tossed(f, divers, now);
                    else if (d == Gourami) Taught(f, divers, now, 2, SkillDefOf.Construction, GouramiXp, "*bubble, bubble*", Bubble, ref gouramiTold, "Against the underside of the glass in the upturned aquarium, a paradise fish banded blue and red was building a raft of bubbles, setting each one where it would hold the next; {0} watched it lay the whole roof of it, and has a better idea how a roof goes up.");
                    else if (d == Gurnard) Gave(f, divers, now, 3, "Cloth", GurnardCloth, "*found!*", Robin, ref gurnardTold, "A red sea robin came walking along the bottom shelf of the lost property office on the little fingers under its fins, turning things over as it went, and by {0}'s feet it turned up a heap of odd gloves and socks, none of them a pair, which nobody is ever coming back for.");
                    else if (d == Blenny) Eased(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LI (" + d + "): " + e, 81241511); }
            }
        }

        static bool Mine(string d) { return d == Dory || d == Gourami || d == Gurnard || d == Blenny; }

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

        // ---- the dory: a coin spun up for a diver nearby; heads a lucky feeling, tails the coin
        static void Tossed(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(HeadsThought);
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter)) continue;
                if (Rand.Chance(0.5f) && t != null && p.needs != null && p.needs.mood != null)
                {
                    p.needs.mood.thoughts.memories.TryGainMemory(t);
                    Acted(f, p, 1, now, "*heads!*", Gold);
                    Told(ref headsTold, string.Format("A tall flat gold-grey fish with a black thumbprint on its side nosed a coin up off the wishing floor and spat it up spinning in front of {0}. It came down heads. {0} feels, for no good reason, that their luck is in.", p.LabelShort), p);
                }
                else
                {
                    Thing c = ThingMaker.MakeThing(ThingDefOf.Silver);
                    c.stackCount = DoryTails;
                    GenPlace.TryPlaceThing(c, f.Position, f.Map, ThingPlaceMode.Near);
                    Acted(f, p, 1, now, "*tails*", Gold);
                    Told(ref tailsTold, string.Format("A tall flat gold-grey fish with a black thumbprint on its side nosed a coin up off the wishing floor and spat it up spinning in front of {0}. It came down tails, and the fish swam off and left it, as if that were the rule. {0} may keep it.", p.LabelShort), p);
                }
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the steam blenny: a tired diver nearby rests a little
        static void Eased(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.rest == null || p.needs.rest.CurLevel > 0.9f) continue;
                p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + BlennyRest);
                Acted(f, p, 4, now, "*drowsy*", Steam);
                Told(ref blennyTold, string.Format("In the mouth of a hot-water pipe in the drowned bathhouse sat a fat pink blenny with frilled brows and its eyes half shut, so sleepy in the warm that {0}, watching it, nodded off standing up for a minute or two, and came to the better for it.", p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the gourami: a diver nearby learns a little of something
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
        // ---- the gurnard: something left at its feet for a diver nearby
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
