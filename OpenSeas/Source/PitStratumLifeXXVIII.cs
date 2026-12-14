// THE STRATUM'S NEW LIFE, XXVIII (sea-life variety round, 14 Dec). One creature more by night for four places that had
// three by night (see PitStratumLife.cs, II to XXVII, for the first hundred and eight), each with a use of its own to a
// diver. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE BUTTERFISH (the drowned kitchen, by night): a round flat fish the colour of butter going to silver, that
//    slips along the cold stoves at night and settles where the butter was kept, in the dish, on the board. A diver
//    within five cells sees how things were done in that kitchen (Cooking +ButterXp), "*where the butter was*". Once a
//    quarter of a day to each diver. The first time, a message.
//  - THE CARDINALFISH (the salt cathedral, by night): little rose-red fish with great dark eyes that hang in the nave
//    in rows, like a congregation, the fathers with their mouths full of eggs. A diver within five cells stands among
//    them for evensong (OS_PitThought_Vespers, +3, a day), "*vespers*". Once a day to each diver. The first time, a
//    message.
//  - THE GOLDFISH (the wishing floor, by night): a fancy goldfish, red-gold with a white saddle and a double tail like a
//    dress, that comes up out of the coins as if somebody's wish had been for it. A diver within five cells is shown
//    the coin it came from (joy +GoldJoy), "*a wish come true*". Once a quarter of a day to each diver. The first time,
//    a message.
//  - THE AXOLOTL (the upturned aquarium, by night): a pale pink salamander that never grew up, with feathery red gills
//    and a smile, that has let itself into one of the dry rooms and grows back whatever it loses. A diver within five
//    cells watches a leg it lost grow back (Medicine +AxoXp), "*grown back*". Once a quarter of a day to each diver.
//    The first time, a message.
//
// ErrorOnce 81241281 (81241282 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXVIII
    {
        public const string Butter = "Fish_Pit_Butterfish", Cardinal = "Fish_Pit_Cardinalfish", Gold = "Fish_Pit_Goldfish", Axo = "Fish_Pit_Axolotl";
        public const string VespersThought = "OS_PitThought_Vespers";
        public const float Reach = 5f, ButterXp = 150f, GoldJoy = 0.12f, AxoXp = 150f;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool butterTold, cardinalTold, goldTold, axoTold;
        static Map last;

        static readonly Color Butter_ = new Color(1f, 0.92f, 0.6f), Rose = new Color(1f, 0.6f, 0.6f), GoldC = new Color(1f, 0.7f, 0.3f), Pink = new Color(1f, 0.75f, 0.8f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); butterTold = cardinalTold = goldTold = axoTold = false; last = map; }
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
                    if (d == Butter) Taught(f, divers, now, 2, SkillDefOf.Cooking, ButterXp, "*where the butter was*", Butter_, ref butterTold, "Along the cold black stoves of the drowned kitchen at night came a round flat fish the colour of butter, and it slid into the butter dish on the dresser and settled there, just so, the way the butter had sat; and when {0} followed it, it went to the board, and the crock, and the cool shelf, every place the butter had been kept and used, in order. A butterfish. {0} has a better idea now of how that kitchen was run.");
                    else if (d == Axo) Taught(f, divers, now, 3, SkillDefOf.Medicine, AxoXp, "*grown back*", Pink, ref axoTold, "In one of the dry rooms behind the glass of the upturned aquarium, sitting on the little painted chair, was a pale pink salamander with feathery red gills and a smile, and one of its four little hands was only a stump; and while {0} watched through the glass, over the hours, the stump grew a wrist, and a palm, and four fingers, whole. An axolotl. {0} has been thinking about wounds differently since.");
                    else if (d == Gold) Goldfish(f, divers, now);
                    else Vespers(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXVIII (" + d + "): " + e, 81241281); }
            }
        }

        static bool Mine(string d) { return d == Butter || d == Cardinal || d == Gold || d == Axo; }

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

        // ---- the lanternshark, the cowfish: something learnt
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

        // ---- the goldfish: a wish come true
        static void Goldfish(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + GoldJoy);
                Served(p, 1, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*a wish come true*", GoldC, 3f);
                Told(ref goldTold, "Up out of the coins of the wishing floor in the dark came a fat little goldfish, red-gold with a white saddle and a double tail trailing behind it like a party dress, and it nosed about at " + p.LabelShort + "'s boots and then turned over one penny, green with age, and sat over it. Somebody, a long time ago, had thrown that penny down a well and wished for a goldfish. " + p.LabelShort + " laughed out loud.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the cardinalfish: vespers
        static void Vespers(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(VespersThought);
            if (t == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*vespers*", Rose, 3f);
                Told(ref cardinalTold, "In the nave of the salt cathedral at night little rose-red fish with great dark eyes hung in rows facing the light under the floor, still, like a congregation, the fathers among them with their mouths full of eggs; and " + p.LabelShort + " stood at the end of a row with them a while, not moving either, until the light came round. Cardinalfish, at evensong. " + p.LabelShort + " came away quiet.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
