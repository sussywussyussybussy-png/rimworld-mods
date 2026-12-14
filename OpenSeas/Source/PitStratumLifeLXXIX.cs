// THE STRATUM'S NEW LIFE, LXXIX (sea-life variety round, 14 Dec). After LXXVIII, 32 of the strata and the town under them
// still had four creatures by night. The next four in the list, the drowned planetarium, the drowned ballroom, the
// drowned launderette and the drowned school, each get a fifth, with a use of its own to a diver, the same way as LI to
// LXXVIII. They are in the night lists (PitBiomes.cs), so each is only about at night. Every 250 ticks on a cesspit
// layer, from PitHunt. Kept while the layer is (not saved). 28 strata are left with four.
//
//  - THE POINTER FLASHLIGHT FISH (the drowned planetarium, by night): a small black fish with a lamp under each eye, blue
//    white, that it can shutter and open, and that it holds up at the dome and traces the false constellations by,
//    one star to the next, like a lecturer with a pointer; a diver who follows it learns (intellectual +PointerXp),
//    "*and that one is...*". Once a day to each diver. The first time, a message.
//  - THE GLITTERBALL PUFFER (the drowned ballroom, by night): a porcupine puffer blown up round and covered all over in
//    little square scales like mirror glass, that hangs turning slowly under the chandeliers and throws spots of light
//    round the whole room; a diver who is low (recreation under Gloomy) dances under it: recreation +Dance, "*sparkle*".
//    Once a day to each diver. The first time, a message.
//  - THE DARNING SNAIL (the drowned launderette, by night): a moon snail with a shell shaped like a darning mushroom,
//    trailing wool, that climbs a diver and darns the worst hole in their clothes: the most worn thing they wear (under
//    Worn of its hit points) gets back Darn of its hit points, "*darned*". Once a day to each diver. The first time, a
//    message.
//  - THE GOLD STARFISH (the drowned school, by night): a little five-armed starfish, gold as foil, that climbs up a diver
//    and sticks itself to their shoulder like a gold star on good homework: a mood (OS_PitThought_GoldStarfish, +4 for a
//    day), "*a gold star*". Once a day to each diver. The first time, a message.
//
// ErrorOnce 81241787 (81241788 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXXIX
    {
        public const string Pointer = "Fish_Pit_PointerFlashlight", Glitter = "Fish_Pit_GlitterballPuffer", Darner = "Fish_Pit_DarningSnail", Star = "Fish_Pit_GoldStarfish";
        public const string StarThought = "OS_PitThought_GoldStarfish";
        public const float Reach = 5f, PointerXp = 300f, Gloomy = 0.6f, Dance = 0.3f, Worn = 0.9f, Darn = 0.25f;
        public const int PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool pointerTold, glitterTold, darnerTold, starTold;
        static Map last;

        static readonly Color Lamp = new Color(0.7f, 0.85f, 1f), Spark = new Color(1f, 0.95f, 0.8f), Wool = new Color(0.85f, 0.6f, 0.75f), Gold = new Color(1f, 0.85f, 0.3f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); pointerTold = glitterTold = darnerTold = starTold = false; last = map; }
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
                    if (d == Pointer) Pointed(f, divers, now, 1);
                    else if (d == Glitter) Danced(f, divers, now, 2);
                    else if (d == Darner) Darned(f, divers, now, 3);
                    else if (d == Star) Starred(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXIX (" + d + "): " + e, 81241787); }
            }
        }

        static bool Mine(string d) { return d == Pointer || d == Glitter || d == Darner || d == Star; }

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

        static Pawn Near(FishPawn f, List<Pawn> divers, int kind, int now, int within, Predicate<Pawn> wants)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (Diver(p) && p.Position.InHorDistOf(f.Position, Reach) && !Recently(p, kind, now, within) && (wants == null || wants(p))) return p;
            }
            return null;
        }

        // ---- the pointer flashlight fish: and that one is...
        static void Pointed(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.skills != null && q.skills.GetSkill(SkillDefOf.Intellectual) != null && !q.skills.GetSkill(SkillDefOf.Intellectual).TotallyDisabled; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.skills.Learn(SkillDefOf.Intellectual, PointerXp, true);
            Acted(f, p, kind, now, "*and that one is...*", Lamp);
            Told(ref pointerTold, "A small black fish with a lamp under each eye came and hung in front of " + p.LabelShort + " in the dark of the planetarium, and opened its lamps, and held the beam up at the dome, and went from one false star to the next with it, slowly, the way a lecturer goes over a constellation with a pointer. " + p.LabelShort + " followed it all round the sky that never was, and has learned something, though they could not say what.", p);
        }

        // ---- the glitterball puffer: sparkle
        static void Danced(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.needs != null && q.needs.joy != null && q.needs.joy.CurLevel < Gloomy; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + Dance);
            Acted(f, p, kind, now, "*sparkle*", Spark);
            Told(ref glitterTold, "A porcupine puffer blown up as round as a ball, covered all over in little square scales like mirror glass, hung turning slowly under the chandeliers of the drowned ballroom, and threw spots of light round the whole room, over the gilt and the mirrors and the parquet, and " + p.LabelShort + " found that they were dancing, by themselves, under it, and could not stop smiling.", p);
        }

        // ---- the darning snail: darned
        static void Darned(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Apparel worst = null; Pawn p = null;
            for (int i = 0; i < divers.Count && worst == null; i++)
            {
                Pawn q = divers[i];
                if (!Diver(q) || !q.Position.InHorDistOf(f.Position, Reach) || Recently(q, kind, now, PerDay) || q.apparel == null) continue;
                List<Apparel> worn = q.apparel.WornApparel;
                float lo = Worn;
                for (int k = 0; k < worn.Count; k++)
                {
                    Apparel a = worn[k];
                    if (!a.def.useHitPoints || a.MaxHitPoints <= 0) continue;
                    float frac = (float)a.HitPoints / a.MaxHitPoints;
                    if (frac < lo) { lo = frac; worst = a; p = q; }
                }
            }
            if (worst == null || p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            worst.HitPoints = Mathf.Min(worst.MaxHitPoints, worst.HitPoints + Mathf.CeilToInt(worst.MaxHitPoints * Darn));
            Acted(f, p, kind, now, "*darned*", Wool);
            Told(ref darnerTold, "A snail with a shell the shape of a darning mushroom, wool trailing off it in every colour, climbed " + p.LabelShort + " in the drowned launderette and found the worst hole in their " + worst.LabelNoCount + ", and sat over it a long while, and when it climbed down again the hole was darned, neat and close, in a wool that did not quite match.", p);
        }

        // ---- the gold starfish: a gold star
        static void Starred(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(StarThought);
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.needs != null && q.needs.mood != null; });
            if (p == null || th == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.mood.thoughts.memories.TryGainMemory(th);
            Acted(f, p, kind, now, "*a gold star*", Gold);
            Told(ref starTold, "A little starfish, gold as foil, came up out of a row of inkwells in the drowned school and climbed " + p.LabelShort + " and stuck itself to their shoulder, flat, five-pointed and shining, like a gold star on good homework. Nobody has given " + p.LabelShort + " a gold star since they were small. They are walking about with it on.", p);
        }
    }
}
