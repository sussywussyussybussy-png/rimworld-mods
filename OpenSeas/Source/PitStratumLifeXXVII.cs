// THE STRATUM'S NEW LIFE, XXVII (sea-life variety round, 14 Dec). One creature more by day for four places that had
// three by day (see PitStratumLife.cs, II to XXVI, for the first hundred and four), each with a use of its own to a
// diver. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE LANTERNSHARK (the drowned lighthouse, by day): a little dark shark with a belly lit in rows of blue lights,
//    that goes round and round the upside-down stairs as the beam once went round. A diver within five cells follows
//    its light across the dark and their eye is keener for it (Shooting +SharkXp), "*a light on the stairs*". Once a
//    quarter of a day to each diver. The first time, a message.
//  - THE NEEDLEFISH (the drowned lido, by day): a long thin silver fish with a beak of needle teeth that leaps off the
//    top board and into the pool without a splash, over and over. A diver within five cells watches it go in (joy
//    +NeedleJoy), "*a perfect dive*". Once a quarter of a day to each diver. The first time, a message.
//  - THE WATCHMAN GOBY (the drowned cinema, by day): a stout yellow goby that sits up at the end of a row of seats
//    with a blind shrimp under its fin, and shows a diver to the seat beside it as an usherette would. A diver within
//    five cells is shown to a seat (OS_PitThought_ShownToASeat, +3, a day), "*shown to a seat*". Once a day to each
//    diver. The first time, a message.
//  - THE COWFISH (the drowned toyshop, by day): a yellow box of a fish with horns fore and aft that paddles along the
//    shelves among the wound-up toys and is taken for one. A diver within five cells picks it up to wind it, and it
//    lets them, and they learn how a creature likes to be held (Animals +CowXp), "*wound up*". Once a quarter of a
//    day to each diver. The first time, a message.
//
// ErrorOnce 81241274 (81241275 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXVII
    {
        public const string Shark = "Fish_Pit_Lanternshark", Needle = "Fish_Pit_Needlefish", Goby = "Fish_Pit_WatchmanGoby", Cow = "Fish_Pit_Cowfish";
        public const string SeatThought = "OS_PitThought_ShownToASeat";
        public const float Reach = 5f, SharkXp = 150f, NeedleJoy = 0.12f, CowXp = 150f;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool sharkTold, needleTold, gobyTold, cowTold;
        static Map last;

        static readonly Color Blue = new Color(0.55f, 0.75f, 1f), Silver = new Color(0.85f, 0.95f, 1f), Yellow = new Color(1f, 0.9f, 0.4f), Toy = new Color(1f, 0.85f, 0.5f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); sharkTold = needleTold = gobyTold = cowTold = false; last = map; }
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
                    if (d == Shark) Taught(f, divers, now, 2, SkillDefOf.Shooting, SharkXp, "*a light on the stairs*", Blue, ref sharkTold, "Down the upside-down stairs of the drowned lighthouse, round and round, went a little dark shark with its belly lit in rows of blue lights, the way the beam once went round over the sea; and {0} followed the light across the dark with their eyes, round and round, until they could have put a shot through any turn of it. A lanternshark. {0}'s eye has been keener since.");
                    else if (d == Cow) Taught(f, divers, now, 3, SkillDefOf.Animals, CowXp, "*wound up*", Toy, ref cowTold, "Among the wound-up toys on the shelves of the drowned toyshop one little yellow box with horns at both ends was paddling along by itself, and {0} picked it up to find the key and wind it; and it was a fish, a cowfish, plated in hexagons, pouting, and it let itself be held, fins going like clockwork. {0} turned it this way and that, learning how it liked to be held, and put it back on the shelf among the tin soldiers.");
                    else if (d == Needle) Needlefish(f, divers, now);
                    else Usher(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXVII (" + d + "): " + e, 81241274); }
            }
        }

        static bool Mine(string d) { return d == Shark || d == Needle || d == Goby || d == Cow; }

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

        // ---- the needlefish: a perfect dive
        static void Needlefish(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + NeedleJoy);
                Served(p, 1, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*a perfect dive*", Silver, 3f);
                Told(ref needleTold, "Something long and silver went off the top board of the drowned lido as " + p.LabelShort + " passed under it, straight as a dropped pin, and into the pool without a splash; and came out at the side, and went up the ladder of the board, or seemed to, and went off it again. A needlefish, all beak and silver, diving. " + p.LabelShort + " stood and counted the dives and gave every one of them a ten.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the watchman goby: shown to a seat
        static void Usher(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(SeatThought);
            if (t == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*shown to a seat*", Yellow, 3f);
                Told(ref gobyTold, "At the end of a row of red velvet seats in the drowned cinema a stout little yellow fish sat up on its fins, watching, with a pale blind shrimp tucked under it and a feeler of the shrimp's laid on its side; and when " + p.LabelShort + " came down the aisle it went along the row ahead of them to an empty seat, and stopped, and waited, as an usherette would. A watchman goby. " + p.LabelShort + " sat down. The picture was very good.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
