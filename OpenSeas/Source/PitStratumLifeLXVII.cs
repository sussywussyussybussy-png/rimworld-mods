// THE STRATUM'S NEW LIFE, LXVII (sea-life variety round, 14 Dec). Before this, 28 places still had only four creatures
// by night (LXVI's commit said 32; it was 28). The second layer's four natural places, the glass forest, the sunken
// city, the whale fall and the brinicle field, each get a fifth, with a use of its own to a diver, the same way as LI to
// LXVI. They are in the night lists (PitBiomes.cs), so each is only about at night. Every 250 ticks on a cesspit layer,
// from PitHunt. Kept while the layer is (not saved). 24 places are left with four.
//
//  - THE WEDDING SHRIMP (the glass forest, by night): a pair of little pale shrimps that went into a glass sponge on
//    one of the spires when they were small, grew too big to get out again, and will live in it together until they
//    die, as the real ones do; a diver within five cells who looks in at them is moved (OS_PitThought_WeddingShrimp,
//    +3, a day), "*together*". Once a day to each diver. The first time, a message.
//  - THE WATCHMAN GROUPER (the sunken city, by night): a big dark grouper that goes up and down the streets at night
//    booming, the way groupers boom, once at each corner, like a watchman calling the hour; a diver within five cells
//    who hears it feels the streets are watched over, and is steadier (OS_PitWatchmanCalm: mental break threshold
//    -0.06, a quarter of a day), "*all's well*". Once a quarter of a day to each diver. The first time, a message.
//  - THE BLUBBER SQUAT LOBSTER (the whale fall, by night): a pale squat lobster with long white claws that strips the
//    last blubber off the bones; to a hungry diver (food under HungryBelow) within five cells it offers a strip
//    (food +BlubberFood), "*blubber*". Once a quarter of a day to each diver. The first time, a message.
//  - THE HOARFROST ANEMONE (the brinicle field, by night): a white anemone that grows on the brinicles' tips, its
//    tentacles furred with frost, whose sting is so cold it numbs instead of hurts; it touches a diver in pain (pain
//    over PainAbove) within five cells and the pain goes distant for a while (OS_PitFrostNumb: pain x0.6, a quarter
//    of a day), "*numb*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241676 (81241677 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXVII
    {
        public const string Shrimp = "Fish_Pit_WeddingShrimp", Grouper = "Fish_Pit_WatchmanGrouper", Lobster = "Fish_Pit_BlubberSquatLobster", Anemone = "Fish_Pit_HoarfrostAnemone";
        public const string WeddingThought = "OS_PitThought_WeddingShrimp", CalmHediff = "OS_PitWatchmanCalm", NumbHediff = "OS_PitFrostNumb";
        public const float Reach = 5f, HungryBelow = 0.5f, BlubberFood = 0.15f, PainAbove = 0.1f;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool shrimpTold, grouperTold, lobsterTold, anemoneTold;
        static Map last;

        static readonly Color Pale = new Color(1f, 0.92f, 0.9f), Watch = new Color(0.8f, 0.8f, 0.65f), Blubber = new Color(1f, 0.95f, 0.8f), Frost = new Color(0.92f, 0.97f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); shrimpTold = grouperTold = lobsterTold = anemoneTold = false; last = map; }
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
                    if (d == Shrimp) Together(f, divers, now, 1);
                    else if (d == Grouper) AllsWell(f, divers, now, 2);
                    else if (d == Lobster) BlubberOf(f, divers, now, 3);
                    else if (d == Anemone) Numb(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXVII (" + d + "): " + e, 81241676); }
            }
        }

        static bool Mine(string d) { return d == Shrimp || d == Grouper || d == Lobster || d == Anemone; }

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

        static Pawn Unmarked(FishPawn f, List<Pawn> divers, int kind, int now, HediffDef hd)
        {
            if (hd == null) return null;
            return Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { return q.health.hediffSet.GetFirstHediffOfDef(hd) == null; });
        }

        // ---- the shrimp: together
        static void Together(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(WeddingThought);
            Pawn p = t != null ? Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.needs != null && q.needs.mood != null; }) : null;
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.mood.thoughts.memories.TryGainMemory(t);
            Acted(f, p, kind, now, "*together*", Pale);
            Told(ref shrimpTold, "On one of the glass forest's spires there grows a glass sponge like a lace vase, and inside it, in the dark, " + p.LabelShort + " found two little pale shrimps. They went in through the lattice when they were small, and grew, and now they cannot get out, and never will: they will live in it together until they die. They did not seem to mind. " + p.LabelShort.CapitalizeFirst() + " stayed looking in at them longer than they meant to.", p);
        }

        // ---- the grouper: all's well
        static void AllsWell(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(CalmHediff);
            Pawn p = Unmarked(f, divers, kind, now, hd);
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.health.AddHediff(hd);
            Acted(f, p, kind, now, "*all's well*", Watch);
            Told(ref grouperTold, "A big dark grouper came along the sunken city's street past " + p.LabelShort + " in the night, and at the corner it stopped and boomed, once, a deep sound that went down every street at once, and went on to the next corner and boomed again: like a watchman, calling the hour and that all is well. Hearing it, " + p.LabelShort + " felt the streets were watched over, and steadier for it.", p);
        }

        // ---- the squat lobster: blubber
        static void BlubberOf(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { return q.needs != null && q.needs.food != null && q.needs.food.CurLevelPercentage < HungryBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.food.CurLevel = Mathf.Min(p.needs.food.MaxLevel, p.needs.food.CurLevel + BlubberFood * p.needs.food.MaxLevel);
            Acted(f, p, kind, now, "*blubber*", Blubber);
            Told(ref lobsterTold, "A pale squat lobster stripping the last of the blubber off the whale fall's ribs in the night held a strip of it out to hungry " + p.LabelShort + " in its long white claws, quite politely, and went on with its work when they took it. It was rich, and salty, and a good deal better than nothing.", p);
        }

        // ---- the anemone: numb
        static void Numb(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(NumbHediff);
            if (hd == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Pawn p = Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { return q.health.hediffSet.GetFirstHediffOfDef(hd) == null && q.health.hediffSet.PainTotal > PainAbove; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.health.AddHediff(hd);
            Acted(f, p, kind, now, "*numb*", Frost);
            Told(ref anemoneTold, "A white anemone growing on the tip of a brinicle, its tentacles furred with frost, leant down and stung " + p.LabelShort + " as they passed under it in the dark, and the sting was so cold it did not hurt at all: it numbed. Everything that was hurting them went a long way off, and stayed there.", p);
        }
    }
}
