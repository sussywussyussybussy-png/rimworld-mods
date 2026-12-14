// THE STRATUM'S NEW LIFE, LXXVII (sea-life variety round, 14 Dec). After LXXVI, 40 of the strata and the town under them
// still had four creatures by night. The next four in the list, the drowned observatory, the drowned nursery, the sea's
// post office and the drowned fairground, each get a fifth, with a use of its own to a diver, the same way as LI to
// LXXVI. They are in the night lists (PitBiomes.cs), so each is only about at night. Every 250 ticks on a cesspit layer,
// from PitHunt. Kept while the layer is (not saved). 36 strata are left with four.
//
//  - THE STARCHART CUTTLE (the drowned observatory, by night): a cuttlefish whose skin, dark as the slate, flashes the
//    night sky across itself in points of light, the constellations turning on it as they turn overhead, and holds still
//    under a diver's lamp to be read: the diver learns the stars (intellectual +ChartXp), "*the sky*". Once a day to each
//    diver. The first time, a message.
//  - THE SWADDLE RAY (the drowned nursery, by night): a little soft ray, pale blue and as thin as a blanket, with a
//    satin edge, that settles over a tired diver's shoulders (rest under SleepyBelow) and wraps them the way a nurse
//    swaddles a baby: rest +Swaddle, "*swaddled*". Once a quarter-day to each diver. The first time, a message.
//  - THE LETTER PILOT (the sea's post office, by night): a pilot fish, banded black and silver like the stripes of a
//    mail van, that escorts the dead letter shark the way pilot fish escort sharks, and now and then brings a diver a
//    letter out of the pigeonholes in its mouth, addressed to them, in a hand they know: a mood (OS_PitThought_
//    LetterPilot, +4 for a day), "*a letter for you*". Once a day to each diver. The first time, a message.
//  - THE TOFFEE URCHIN (the drowned fairground, by night): a round sea urchin as red and glossy as a toffee apple,
//    its spines gone short and blunt like the stick, that rolls up to a hungry diver (food under HungryBelow) and opens
//    to give up its sweet roe: food +Toffee, "*a toffee apple*". Once a quarter-day to each diver. The first time, a
//    message.
//
// ErrorOnce 81241767 (81241768 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXXVII
    {
        public const string Cuttle = "Fish_Pit_StarchartCuttle", Ray = "Fish_Pit_SwaddleRay", Pilot = "Fish_Pit_LetterPilot", Urchin = "Fish_Pit_ToffeeUrchin";
        public const string LetterThought = "OS_PitThought_LetterPilot";
        public const float Reach = 5f, ChartXp = 350f, SleepyBelow = 0.5f, Swaddle = 0.15f, HungryBelow = 0.45f, Toffee = 0.25f;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool cuttleTold, rayTold, pilotTold, urchinTold;
        static Map last;

        static readonly Color Sky = new Color(0.75f, 0.85f, 1f), Blanket = new Color(0.75f, 0.85f, 1f), Post = new Color(0.95f, 0.85f, 0.7f), Toffee_ = new Color(0.95f, 0.45f, 0.35f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); cuttleTold = rayTold = pilotTold = urchinTold = false; last = map; }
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
                    if (d == Cuttle) Charted(f, divers, now, 1);
                    else if (d == Ray) Swaddled(f, divers, now, 2);
                    else if (d == Pilot) Delivered(f, divers, now, 3);
                    else if (d == Urchin) Sweetened(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXVII (" + d + "): " + e, 81241767); }
            }
        }

        static bool Mine(string d) { return d == Cuttle || d == Ray || d == Pilot || d == Urchin; }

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

        // ---- the starchart cuttle: the sky
        static void Charted(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.skills != null && q.skills.GetSkill(SkillDefOf.Intellectual) != null && !q.skills.GetSkill(SkillDefOf.Intellectual).TotallyDisabled; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.skills.Learn(SkillDefOf.Intellectual, ChartXp, true);
            Acted(f, p, kind, now, "*the sky*", Sky);
            Told(ref cuttleTold, "A cuttlefish as dark as the observatory's slate came and hung still in " + p.LabelShort + "'s lamp, and across its skin, point by point, came the night sky, the Plough and the Hunter and the Swan, turning on it slowly the way they turn overhead, and it held still to be read; " + p.LabelShort + " knows the stars now, as the astronomers who built this place did.", p);
        }

        // ---- the swaddle ray: swaddled
        static void Swaddled(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { return q.needs != null && q.needs.rest != null && q.needs.rest.CurLevel < SleepyBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + Swaddle);
            Acted(f, p, kind, now, "*swaddled*", Blanket);
            Told(ref rayTold, "A little ray as soft and thin as a cot blanket, pale blue with a satin edge, came drifting down out of the painted ceiling and settled over " + p.LabelShort + "'s shoulders and wrapped them round, snug, the way the nurses here swaddled the babies, and for a moment " + p.LabelShort + " very nearly slept, and woke rested.", p);
        }

        // ---- the letter pilot: a letter for you
        static void Delivered(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(LetterThought);
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.needs != null && q.needs.mood != null; });
            if (p == null || th == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.mood.thoughts.memories.TryGainMemory(th);
            Acted(f, p, kind, now, "*a letter for you*", Post);
            Told(ref pilotTold, "A pilot fish banded black and silver like a mail van came out of the pigeonholes with a letter in its mouth and swam it over to " + p.LabelShort + " and let it go: addressed to them, in a hand they knew, and dry inside. What it says, " + p.LabelShort + " has kept to themselves. They have been smiling since.", p);
        }

        // ---- the toffee urchin: a toffee apple
        static void Sweetened(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { return q.needs != null && q.needs.food != null && q.needs.food.CurLevelPercentage < HungryBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.food.CurLevel = Mathf.Min(p.needs.food.MaxLevel, p.needs.food.CurLevel + Toffee * p.needs.food.MaxLevel);
            Acted(f, p, kind, now, "*a toffee apple*", Toffee_);
            Told(ref urchinTold, "A round urchin as red and glossy as a toffee apple, its spines gone short and blunt, rolled out from under a stall to " + p.LabelShort + "'s feet and opened, and inside was its roe, golden and sweet as the toffee on a fair apple, and " + p.LabelShort + " ate it and was not hungry.", p);
        }
    }
}
