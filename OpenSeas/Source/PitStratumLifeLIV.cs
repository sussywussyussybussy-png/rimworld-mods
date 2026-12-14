// THE STRATUM'S NEW LIFE, LIV (sea-life variety round, 14 Dec). A fifth creature by day for four more places that had
// only eight, the drowned lighthouse, the drowned lido, the drowned department store and the drowned planetarium, each
// with a use of its own to a diver, the same way as LI to LIII (PitStratumLifeLI.cs ... PitStratumLifeLIII.cs). Every
// 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE LAMP-OIL BLENNY (the drowned lighthouse, by day): a fat yellow blenny with frilled brows that lives in the great
//    lamp's oil tank and comes out shining with it, every colour; when a diver comes within five cells it wriggles out
//    of the tank's tap and the oil it brings with it pools at their feet, good lamp oil still ("Chemfuel" x BlennyOil),
//    "*a slick*". Once a quarter of a day to each diver. The first time, a message.
//  - THE DIVING FLYINGFISH (the drowned lido, by day): a blue-silver flyingfish with great wing fins striped white at the
//    edges like the changing huts; when a diver comes within five cells it climbs the high board's ladder, it seems, and
//    goes off the top in a swallow dive, wings out, into the air of the pool and out through the sea on top. The diver
//    cheers (joy +FlyerJoy), "*splash!*". Once a quarter of a day to each diver. The first time, a message.
//  - THE HABERDASHER SOLE (the drowned department store, by day): a flat sole patterned like herringbone tweed, a row of
//    stitch-holes down its middle, that lies on the haberdashery counter among the reels; when a diver comes within five
//    cells it lifts off the counter and leaves behind the reels it was lying on, good thread still on them ("Synthread" x
//    SoleThread), "*a remnant*". Once a quarter of a day to each diver. The first time, a message.
//  - THE LECTURER LANTERNFISH (the drowned planetarium, by day): a small dark lanternfish, its belly in rows of lights,
//    with a long stalk on its snout ending in a bright light; when a diver comes within five cells it points the light at
//    the dome, at one star after another, as a lecturer does, and stops at one, and waits; the diver names the star for
//    someone they love (OS_PitThought_NamedAStar, +3, half a day), "*that one*". Once a quarter of a day to each diver.
//    The first time, a message.
//
// ErrorOnce 81241546 (81241547 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLIV
    {
        public const string Blenny = "Fish_Pit_LampOilBlenny", Flyer = "Fish_Pit_DivingFlyingfish", Sole = "Fish_Pit_HaberdasherSole", Lecturer = "Fish_Pit_LecturerLanternfish";
        public const string StarThought = "OS_PitThought_NamedAStar";
        public const float Reach = 5f, FlyerJoy = 0.2f;
        public const int BlennyOil = 6, SoleThread = 4, PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool blennyTold, flyerTold, soleTold, lecturerTold;
        static Map last;

        static readonly Color Oil = new Color(1f, 0.85f, 0.35f), Pool = new Color(0.6f, 0.85f, 1f), Tweed = new Color(0.85f, 0.75f, 0.6f), Star = new Color(0.8f, 0.9f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); blennyTold = flyerTold = soleTold = lecturerTold = false; last = map; }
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
                    if (d == Blenny) Gave(f, divers, now, 1, "Chemfuel", BlennyOil, "*a slick*", Oil, ref blennyTold, "Out of the tap at the foot of the drowned lighthouse's oil tank a fat yellow blenny with frilled brows came wriggling, shining with the oil it lives in, every colour at once, and the oil it brought out with it pooled at {0}'s feet: good lamp oil still, enough to fill a can. The great lamp has burned on it for a hundred years.");
                    else if (d == Flyer) Cheered(f, divers, now);
                    else if (d == Sole) Gave(f, divers, now, 3, "Synthread", SoleThread, "*a remnant*", Tweed, ref soleTold, "On the haberdashery counter of the drowned department store a flat sole patterned exactly like herringbone tweed, a row of stitch-holes down its middle, lifted itself off the counter as {0} came near and swam off, and left behind the reels it had been lying on: good thread still wound on them, the best the store sold. Nobody has come to the counter to pay for them in a long time.");
                    else if (d == Lecturer) Starred(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LIV (" + d + "): " + e, 81241546); }
            }
        }

        static bool Mine(string d) { return d == Blenny || d == Flyer || d == Sole || d == Lecturer; }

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

        // ---- the flyingfish: a dive off the high board for a diver nearby
        static void Cheered(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 2, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + FlyerJoy);
                Acted(f, p, 2, now, "*splash!*", Pool);
                Told(ref flyerTold, string.Format("At the drowned lido a blue-silver flyingfish swam to the foot of the high board as {0} watched, up past the rungs of its ladder to the very top, and went off the end in a swallow dive, its great striped wings out, down through the shining air of the pool and out through the sea lying on top of it like a lid. {0} cheered, and nobody heard.", p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the lanternfish: a star pointed out to a diver nearby, to name
        static void Starred(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(StarThought);
            if (t == null) { rest[f.thingIDNumber] = now + Idle; return; }
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Acted(f, p, 4, now, "*that one*", Star);
                Told(ref lecturerTold, string.Format("In the dark of the drowned planetarium a little lanternfish with a light on a long stalk at its snout came and hung by {0}, and began to point its light up at the dome, at one of the strange stars and then the next, as a lecturer does, and stopped at one, and waited. {0} has named it, for someone they love. It is the only star in that sky with a name.", p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the blenny and the sole: something left at its feet for a diver nearby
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
