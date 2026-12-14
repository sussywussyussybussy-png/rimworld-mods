// THE STRATUM'S NEW LIFE, LXIV (sea-life variety round, 14 Dec). Four drowned places with only four creatures by
// night, the drowned bakery, the drowned lighthouse, the drowned cottage hospital and the drowned brewery, each get a
// fifth by night, with a use of its own to a diver, the same way as LI to LXIII (PitStratumLifeLI.cs ...
// PitStratumLifeLXIII.cs). They are in the night lists (PitBiomes.cs), so each is only about at night. Every 250 ticks
// on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE PEEL FLOUNDER (the drowned bakery, by night): a flounder shaped and coloured like a baker's wooden peel, pale
//    wood with oven char and a dusting of flour, its tail drawn out long like the peel's handle; when a diver comes
//    within five cells it slides under them and lifts, the way a peel lifts the first batch out at three in the morning,
//    and they smell it, warm bread, out of nowhere (OS_PitThought_FirstBatch, +3, half a day), "*the first batch*".
//    Once a quarter of a day to each diver. The first time, a message.
//  - THE WICK-TRIMMER SHRIMP (the drowned lighthouse, by night): a glass-clear shrimp with a lit wick burning inside its
//    head and two claws shaped like wick scissors; when a diver comes within five cells it trims their lamp, the way the
//    keeper trimmed the wick every night so the light would burn clean, and they see the better for it
//    (OS_PitTrimmedWick: Sight +0.08 for a quarter of a day), "*snip*". Once a quarter of a day to each diver. The first
//    time, a message.
//  - THE NIGHT-ROUNDS CARDINALFISH (the drowned cottage hospital, by night): a red cardinalfish with the great eye of a
//    night fish, a white band over its head like a nurse's cap and a little lamp glowing under its chin; when a tired
//    diver (rest under RestBelow) comes within five cells it hovers by them with its lamp turned low, the way the night
//    sister did on her rounds, and they doze a little where they stand (rest need +RoundsRest), "*hush*". Once a
//    quarter of a day to each diver. The first time, a message.
//  - THE COOPER WRASSE (the drowned brewery, by night): a deep barrel of a wrasse, oak-brown in staves, two iron-grey
//    hoops riveted round it, a mallet of a mouth; when a diver whose kit is worn (a piece under WornBelow of its hit
//    points) comes within five cells it taps it over, the way a cooper drives the hoops down a cask, and the worst piece
//    is the tighter for it (+CooperMend of its hit points), "*tap, tap*". Once a quarter of a day to each diver. The
//    first time, a message.
//
// ErrorOnce 81241649 (81241650 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXIV
    {
        public const string Flounder = "Fish_Pit_PeelFlounder", Trimmer = "Fish_Pit_WickTrimmer", Cardinal = "Fish_Pit_RoundsCardinal", Cooper = "Fish_Pit_CooperWrasse";
        public const string BatchThought = "OS_PitThought_FirstBatch", WickHediff = "OS_PitTrimmedWick";
        public const float Reach = 5f, RestBelow = 0.4f, RoundsRest = 0.2f, WornBelow = 0.8f, CooperMend = 0.2f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool batchTold, wickTold, roundsTold, cooperTold;
        static Map last;

        static readonly Color Bread = new Color(0.95f, 0.8f, 0.5f), Flame = new Color(1f, 0.75f, 0.35f), Hush = new Color(0.95f, 0.9f, 0.85f), Oak = new Color(0.7f, 0.5f, 0.3f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); batchTold = wickTold = roundsTold = cooperTold = false; last = map; }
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
                    if (d == Flounder) Batch(f, divers, now, 1);
                    else if (d == Trimmer) Trim(f, divers, now, 2);
                    else if (d == Cardinal) Rounds(f, divers, now, 3);
                    else if (d == Cooper) Hoops(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXIV (" + d + "): " + e, 81241649); }
            }
        }

        static bool Mine(string d) { return d == Flounder || d == Trimmer || d == Cardinal || d == Cooper; }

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

        static Pawn Near(FishPawn f, List<Pawn> divers, int kind, int now, Predicate<Pawn> wants)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (Diver(p) && p.Position.InHorDistOf(f.Position, Reach) && !Recently(p, kind, now, PerQuarter) && (wants == null || wants(p))) return p;
            }
            return null;
        }

        // ---- the flounder: the first batch out of the oven
        static void Batch(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(BatchThought);
            Pawn p = t != null ? Near(f, divers, kind, now, delegate(Pawn q) { return q.needs != null && q.needs.mood != null; }) : null;
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.mood.thoughts.memories.TryGainMemory(t);
            Acted(f, p, kind, now, "*the first batch*", Bread);
            Told(ref batchTold, "A flounder as flat and pale as a baker's peel, charred at the edges and floury all over, with its tail drawn out long like the peel's handle, slid in under " + p.LabelShort + "'s feet in the dark of the drowned bakery and lifted, the way the baker lifted the first batch out of the oven at three in the morning. And for a moment, out of nowhere, under the sea, the whole place smelled of warm bread.", p);
        }

        // ---- the shrimp: the wick trimmed, the light the cleaner
        static void Trim(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(WickHediff);
            Pawn p = hd != null ? Near(f, divers, kind, now, delegate(Pawn q) { return q.health.hediffSet.GetFirstHediffOfDef(hd) == null; }) : null;
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.health.AddHediff(hd);
            Acted(f, p, kind, now, "*snip*", Flame);
            Told(ref wickTold, "A shrimp as clear as lamp glass, with a little wick burning inside its head, came down the stair of the drowned lighthouse to " + p.LabelShort + " and went over their lamp with its claws, which are shaped like wick scissors: snip, snip, the way the keeper trimmed the wick every night so the light would burn clean. Their lamp burns whiter now, and they see further by it.", p);
        }

        // ---- the cardinalfish: a doze on the night rounds
        static void Rounds(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, delegate(Pawn q) { return q.needs != null && q.needs.rest != null && q.needs.rest.CurLevelPercentage < RestBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.rest.CurLevel = Mathf.Min(p.needs.rest.MaxLevel, p.needs.rest.CurLevel + RoundsRest * p.needs.rest.MaxLevel);
            Acted(f, p, kind, now, "*hush*", Hush);
            Told(ref roundsTold, "On the ward of the drowned cottage hospital a little red cardinalfish with a nurse's white band over its head and a lamp glowing under its chin came to " + p.LabelShort + ", who was very tired, and hovered by them with its lamp turned low, the way the night sister did on her rounds. They dozed, standing up, for a while, and woke the better for it.", p);
        }

        // ---- the wrasse: the hoops driven down
        static Apparel Worn(Pawn p)
        {
            if (p.apparel == null) return null;
            Apparel worst = null; float wf = WornBelow;
            List<Apparel> ws = p.apparel.WornApparel;
            for (int i = 0; i < ws.Count; i++)
            {
                Apparel a = ws[i];
                if (a == null || !a.def.useHitPoints || a.MaxHitPoints <= 0) continue;
                float frac = (float)a.HitPoints / a.MaxHitPoints;
                if (frac < wf) { wf = frac; worst = a; }
            }
            return worst;
        }

        static void Hoops(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, delegate(Pawn q) { return Worn(q) != null; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Apparel a = Worn(p);
            a.HitPoints = Mathf.Min(a.MaxHitPoints, a.HitPoints + Mathf.CeilToInt(a.MaxHitPoints * CooperMend));
            Acted(f, p, kind, now, "*tap, tap*", Oak);
            Told(ref cooperTold, "In the cellar of the drowned brewery a wrasse built like a barrel, oak-brown in staves with two iron hoops riveted round it, came to " + p.LabelShort + " and went over their " + a.LabelNoCount + " with its mallet of a mouth, tap, tap, tap, all round, the way a cooper drives the hoops down a cask until it holds. It holds better now.", p);
        }
    }
}
