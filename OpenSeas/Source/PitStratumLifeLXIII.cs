// THE STRATUM'S NEW LIFE, LXIII (sea-life variety round, 14 Dec). The last two places that had only eight creatures, the
// drowned canal lock and the drowned pigeon loft, each get a fifth by day and a fifth by night, with a use of its own to a
// diver, the same way as LI to LXII (PitStratumLifeLI.cs ... PitStratumLifeLXII.cs). The day ones are in the day list and
// the night ones in the night list (PitBiomes.cs), so each is only about at its own time. Every 250 ticks on a cesspit
// layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE ROSES-AND-CASTLES TETRA (the drowned canal lock, by day): a little tetra painted all over in the narrowboat
//    style, a red rose on each flank and a white castle on a blue ground on its tail, gold-lined fins; when a diver comes
//    within five cells it nibbles at their helmet until there is a little rose painted on it, and it is a very good
//    rose (OS_PitThought_RosesAndCastles, +3, half a day), "*a painted rose*". Once a quarter of a day to each diver.
//    The first time, a message.
//  - THE TOWPATH TENCH (the drowned canal lock, by night): a fat olive-gold tench with a little red eye and a skin of
//    thick slime, the "doctor fish" the old boatmen said healed any fish that rubbed against it; when a diver with an
//    untended wound comes within five cells it rubs against it, and the slime dresses it (the worst untended injury is
//    tended at TenchQuality), "*slick*". Once a quarter of a day to each diver. The first time, a message.
//  - THE CLOCKING GOBY (the drowned pigeon loft, by day): a little round goby with a racing clock's brass face on its side
//    and a rubber race ring on its pelvic fin; when a diver comes within five cells it bumps the face against them, the
//    way a fancier punches a ring into the clock, and they feel timed, and hurry (OS_PitClockedIn: Moving +ClockMoving
//    for a quarter of a day), "*clocked in*". Once a quarter of a day to each diver. The first time, a message.
//  - THE FANCIER'S DRAGONET (the drowned pigeon loft, by night): a dragonet the colours of a racing pigeon's neck,
//    green and violet shot through slate grey, with a white wattle over its little mouth; when a hungry diver comes
//    within five cells it fetches them a mouthful out of the corn bin, the way a fancier feeds a bird home late (food
//    need +CornFood), "*the corn bin*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241629 (81241630 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXIII
    {
        public const string Tetra = "Fish_Pit_RosesTetra", Tench = "Fish_Pit_TowpathTench", Goby = "Fish_Pit_ClockingGoby", Dragonet = "Fish_Pit_FancierDragonet";
        public const string RoseThought = "OS_PitThought_RosesAndCastles", ClockedHediff = "OS_PitClockedIn";
        public const float Reach = 5f, TenchQuality = 0.45f, CornFood = 0.25f, ClockMoving = 0.12f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool roseTold, tenchTold, clockTold, cornTold;
        static Map last;

        static readonly Color Rose = new Color(0.95f, 0.35f, 0.35f), Slime = new Color(0.65f, 0.7f, 0.35f), Brass = new Color(0.9f, 0.75f, 0.35f), Corn = new Color(0.95f, 0.85f, 0.4f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); roseTold = tenchTold = clockTold = cornTold = false; last = map; }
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
                    if (d == Tetra) Roses(f, divers, now, 1);
                    else if (d == Tench) Dress(f, divers, now, 2);
                    else if (d == Goby) Clock(f, divers, now, 3);
                    else if (d == Dragonet) CornBin(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXIII (" + d + "): " + e, 81241629); }
            }
        }

        static bool Mine(string d) { return d == Tetra || d == Tench || d == Goby || d == Dragonet; }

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

        // ---- the tetra: a rose painted on the helmet
        static void Roses(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(RoseThought);
            Pawn p = t != null ? Near(f, divers, kind, now, delegate(Pawn q) { return q.needs != null && q.needs.mood != null; }) : null;
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.mood.thoughts.memories.TryGainMemory(t);
            Acted(f, p, kind, now, "*a painted rose*", Rose);
            Told(ref roseTold, "A little tetra painted all over like a narrowboat, a red rose on each side and a white castle on its tail, came off the cabin side of one of the boats in the drowned canal lock and nibbled and nibbled at " + p.LabelShort + "'s helmet, and when it went back there was a little red rose on it, with three green leaves, in the narrowboat way. It is a very good rose.", p);
        }

        // ---- the tench: the doctor fish's slime dresses a wound
        static Hediff_Injury Untended(Pawn p)
        {
            Hediff_Injury worst = null;
            List<Hediff> hs = p.health.hediffSet.hediffs;
            for (int i = 0; i < hs.Count; i++)
            {
                Hediff_Injury h = hs[i] as Hediff_Injury;
                if (h == null || !h.TendableNow()) continue;
                if (worst == null || h.Severity > worst.Severity) worst = h;
            }
            return worst;
        }

        static void Dress(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, delegate(Pawn q) { return Untended(q) != null; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Hediff_Injury h = Untended(p);
            h.Tended(TenchQuality, TenchQuality);
            Acted(f, p, kind, now, "*slick*", Slime);
            Told(ref tenchTold, "A fat olive-gold tench came up out of the dark of the drowned canal lock's bottom pound and rubbed itself, slowly, along " + p.LabelShort + "'s " + (h.Part != null ? h.Part.Label : "wound") + ", where they were hurt, and left the place thick with its slime. The boatmen called the tench the doctor fish, and said any fish that rubbed against it was healed. The wound is dressed, and it does not sting.", p);
        }

        // ---- the goby: clocked in, and hurrying
        static void Clock(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(ClockedHediff);
            Pawn p = hd != null ? Near(f, divers, kind, now, delegate(Pawn q) { return q.health.hediffSet.GetFirstHediffOfDef(hd) == null; }) : null;
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.health.AddHediff(hd);
            Acted(f, p, kind, now, "*clocked in*", Brass);
            Told(ref clockTold, "A little round goby with a racing clock's brass face on its side and a rubber race ring on its fin came off the shelf of the drowned pigeon loft and bumped its face against " + p.LabelShort + ", once, hard, the way a fancier punches a bird's ring into the clock when it comes home. There was a click. " + p.LabelShort + " has felt timed ever since, and is hurrying.", p);
        }

        // ---- the dragonet: a mouthful out of the corn bin
        static void CornBin(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, delegate(Pawn q) { return q.needs != null && q.needs.food != null && q.needs.food.CurLevelPercentage < 0.6f; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.food.CurLevel = Mathf.Min(p.needs.food.MaxLevel, p.needs.food.CurLevel + CornFood * p.needs.food.MaxLevel);
            Acted(f, p, kind, now, "*the corn bin*", Corn);
            Told(ref cornTold, "In the dark of the drowned pigeon loft a dragonet the colours of a racing pigeon's neck, green and violet shot through slate, went in under the lid of the corn bin and came out with its cheeks full and put it, a mouthful at a time, into " + p.LabelShort + "'s hand, the way a fancier feeds a bird come home late from a race. They ate it. It was very good corn.", p);
        }
    }
}
