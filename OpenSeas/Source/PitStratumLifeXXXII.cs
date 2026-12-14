// THE STRATUM'S NEW LIFE, XXXII (sea-life variety round, 14 Dec). One creature more by night for four places that had
// three by night (see PitStratumLife.cs, II to XXXI, for the first hundred and twenty-four), each with a use of its own
// to a diver. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE SLEEPER SKATE (the drowned railway station, by night): a long flat skate, brown as a creosoted sleeper, that
//    lies across the rails between the platforms and rocks very slightly, clack-clack, the rhythm of a train. A diver
//    within five cells sits down on a platform bench and dozes to it (rest +SleeperRest), "*the sleeper*". Once a
//    quarter of a day to each diver. The first time, a message.
//  - THE VIOLET SNAIL (the drowned launderette, by night): a thin purple snail that floats upside down under a raft of
//    its own bubbles, blown out of the machines' soap, and lets out a purple dye when it is touched, right under the
//    sign that says NO DYEING. A diver within five cells laughs (joy +SnailJoy), "*NO DYEING*". Once a quarter of a
//    day to each diver. The first time, a message.
//  - THE SCHOOLMASTER (the drowned school, by night): a grey-brown snapper with a yellow fin edge and a stern eye, that
//    patrols the rows of desks at night and stops at each. A diver within five cells is set lines and learns them
//    (Intellectual +MasterXp), "*lines*". Once a quarter of a day to each diver. The first time, a message.
//  - THE SEA GOOSEBERRY (the drowned greenhouse, by night): a little round comb jelly, clear as a gooseberry, its eight
//    rows of combs rippling rainbows, two long sticky threads trailed out behind it, that hangs among the tomato vines
//    and picks off the greenfly. A diver within five cells, watching it go down the vines, learns where the pests hide
//    (Plants +BerryXp), "*not a greenfly left*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241303 (81241304 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXXII
    {
        public const string Sleeper = "Fish_Pit_SleeperSkate", Violet = "Fish_Pit_VioletSnail", Master = "Fish_Pit_Schoolmaster", Berry = "Fish_Pit_SeaGooseberry";
        public const float Reach = 5f, SleeperRest = 0.15f, SnailJoy = 0.12f, MasterXp = 150f, BerryXp = 150f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool sleeperTold, violetTold, masterTold, berryTold;
        static Map last;

        static readonly Color Creosote = new Color(0.85f, 0.75f, 0.6f), Violet_ = new Color(0.8f, 0.55f, 1f), Chalk = new Color(0.95f, 0.95f, 0.85f), Rainbow = new Color(0.7f, 1f, 0.9f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); sleeperTold = violetTold = masterTold = berryTold = false; last = map; }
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
                    if (d == Sleeper) Need(f, divers, now, 1, "*the sleeper*", Creosote, ref sleeperTold, "Between the platforms of the drowned railway station, at night, a long flat skate the brown of a creosoted sleeper lay across the rails, and rocked, very slightly, from one wing to the other, clack-clack, clack-clack, exactly the rhythm of a train going over the joints. A sleeper skate. {0} sat down on a platform bench to watch it and woke an hour later with their head on their chest.");
                    else if (d == Violet) Need(f, divers, now, 2, "*NO DYEING*", Violet_, ref violetTold, "Under the sign in the drowned launderette that says NO DYEING, at night, a raft of soap bubbles came drifting off one of the machines with a thin purple snail hanging upside down beneath it; and when {0} touched it, it let go a great cloud of purple dye, right under the sign. A violet snail. {0} had to sit down on the bench, they were laughing so hard.");
                    else if (d == Master) Taught(f, divers, now, 3, SkillDefOf.Intellectual, MasterXp, "*lines*", Chalk, ref masterTold, "Down the rows of desks in a drowned classroom, at night, came a stern grey-brown fish with yellow edges to its fins, and it stopped at each desk in turn and looked at it, and at {0}'s it stopped and looked at {0} a long time, until {0} found the chalk and went to the blackboard and wrote out the sum on it a hundred times, and understood it by the end. A schoolmaster. It went on to the next desk.");
                    else if (d == Berry) Taught(f, divers, now, 4, SkillDefOf.Plants, BerryXp, "*not a greenfly left*", Rainbow, ref berryTold, "Among the tomato vines of the drowned greenhouse, at night, hung a little round jelly clear as a gooseberry with rainbows running down it in eight rows, two long sticky threads trailed out behind; and it went down the vines leaf by leaf picking off the greenfly, and {0}, following it with a lamp, saw for the first time all the places greenfly hide. A sea gooseberry. Not a greenfly left on that vine.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXII (" + d + "): " + e, 81241303); }
            }
        }

        static bool Mine(string d) { return d == Sleeper || d == Violet || d == Master || d == Berry; }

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

        // ---- the sleeper skate, the violet snail: a need met (1 rest, 2 joy)
        static void Need(FishPawn f, List<Pawn> divers, int now, int kind, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.needs == null) continue;
                Need n = kind == 1 ? (Need)p.needs.rest : (Need)p.needs.joy;
                if (n == null) continue;
                float add = kind == 1 ? SleeperRest : SnailJoy;
                n.CurLevel = Mathf.Min(n.MaxLevel, n.CurLevel + add);
                Served(p, kind, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the schoolmaster, the sea gooseberry: something learnt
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

    }
}
