// THE STRATUM'S NEW LIFE, LIX (sea-life variety round, 14 Dec). A fifth creature by day for four more places that had
// only eight, the drowned printing works, the drowned waxworks, the drowned fire station and the drowned pawnshop, each
// with a use of its own to a diver, the same way as LI to LVIII (PitStratumLifeLI.cs ... PitStratumLifeLVIII.cs).
// Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE COMPOSITOR BLENNY (the drowned printing works, by day): a little blenny speckled lead-grey like a case of type,
//    with a composing stick for a jaw and its fins inked black at the edges; when a diver comes within five cells it
//    sets them a line of type out of the cases, backwards, the way compositors do, and the diver reads it (Intellectual,
//    SetXp), "*click click click*". Once a quarter of a day to each diver. The first time, a message.
//  - THE WAX ANGELFISH (the drowned waxworks, by day): an angelfish that looks moulded in cream wax, its stripes and its
//    face painted on in the waxworks' colours, a little sheen of melt on its fins; when a diver comes within five cells
//    it presses its side to the diver's face, and on the wall behind it the diver finds a little wax likeness of
//    themselves, a good one (OS_PitThought_WaxLikeness, +3, half a day), "*a likeness*". Once a quarter of a day to each
//    diver. The first time, a message.
//  - THE FIREHOUSE MOLLY (the drowned fire station, by day): a dalmatian molly, white with black spots like the station
//    dog, with a red collar of a fin round its neck and a brass tag; when a diver comes within five cells it comes
//    bounding round them in circles the way the station dog did when the bell went, and it is very hard not to be glad
//    to see it (joy +GreetJoy), "*the bell!*". Once a quarter of a day to each diver. The first time, a message.
//  - THE LOUPE GOBY (the drowned pawnshop, by day): a little brown goby with one great eye ringed in brass like a
//    jeweller's loupe and a pawn ticket stuck on its fin; when a diver comes within five cells it goes in under the
//    counter and brings out a pledge nobody ever came back for, and gives it to them (silver, PledgeSilver), "*unredeemed*".
//    Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241592 (81241593 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLIX
    {
        public const string Blenny = "Fish_Pit_CompositorBlenny", Angel = "Fish_Pit_WaxAngelfish", Molly = "Fish_Pit_FirehouseMolly", Loupe = "Fish_Pit_LoupeGoby";
        public const string LikenessThought = "OS_PitThought_WaxLikeness";
        public const float Reach = 5f, SetXp = 180f, GreetJoy = 0.1f;
        public const int PledgeSilver = 6, PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool blennyTold, angelTold, mollyTold, loupeTold;
        static Map last;

        static readonly Color Lead = new Color(0.7f, 0.72f, 0.76f), Wax = new Color(1f, 0.92f, 0.78f), Red = new Color(1f, 0.3f, 0.25f), Brass = new Color(1f, 0.8f, 0.3f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); blennyTold = angelTold = mollyTold = loupeTold = false; last = map; }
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
                    if (d == Blenny) Set(f, divers, now, 1);
                    else if (d == Angel) Likeness(f, divers, now, 2);
                    else if (d == Molly) Greet(f, divers, now, 3);
                    else if (d == Loupe) Pledge(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LIX (" + d + "): " + e, 81241592); }
            }
        }

        static bool Mine(string d) { return d == Blenny || d == Angel || d == Molly || d == Loupe; }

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

        static Pawn Near(FishPawn f, List<Pawn> divers, int kind, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (Diver(p) && p.Position.InHorDistOf(f.Position, Reach) && !Recently(p, kind, now, PerQuarter)) return p;
            }
            return null;
        }

        // ---- the blenny: a line of type set for a diver to read
        static void Set(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now);
            if (p == null || p.skills == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.skills.Learn(SkillDefOf.Intellectual, SetXp, true);
            Acted(f, p, kind, now, "*click click click*", Lead);
            Told(ref blennyTold, string.Format("A little lead-grey blenny, speckled like a case of type, darted to and fro over the drowned printing works' type cases beside {0}, picking out letters with its jaw, click, click, click, and set them in a row on the stone, backwards, the way compositors do. {0} read it in the mirror of their mask. It was a line out of a newspaper nobody has read for a hundred years, and it took them a long while to work out what it meant.", p.LabelShort), p);
        }

        // ---- the angelfish: a little wax likeness of a diver
        static void Likeness(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(LikenessThought);
            Pawn p = t != null ? Near(f, divers, kind, now) : null;
            if (p == null || p.needs == null || p.needs.mood == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.mood.thoughts.memories.TryGainMemory(t);
            Acted(f, p, kind, now, "*a likeness*", Wax);
            Told(ref angelTold, string.Format("An angelfish that looks moulded out of cream wax, its stripes and its little face painted on, came and pressed its side to {0}'s mask for a moment, warm, and went off along the gallery. On the wall where it had been, among the wax figures of people nobody remembers, there is now a little wax likeness of {0}, the size of a hand. It is a very good one.", p.LabelShort), p);
        }

        // ---- the molly: the station dog's welcome
        static void Greet(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now);
            if (p == null || p.needs == null || p.needs.joy == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + GreetJoy);
            Acted(f, p, kind, now, "*the bell!*", Red);
            Told(ref mollyTold, string.Format("A white molly with black spots all over it like a firehouse dog, a red collar of a fin round its neck and a little brass tag hanging off it, came bounding out from under a fire engine at {0} and went round and round them in circles, the way the station dog must have done when the bell went. It is very hard not to be glad to see it.", p.LabelShort), p);
        }

        // ---- the goby: a pledge nobody came back for
        static void Pledge(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now);
            ThingDef silver = ThingDefOf.Silver;
            if (p == null || silver == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Thing s = ThingMaker.MakeThing(silver);
            s.stackCount = PledgeSilver;
            GenPlace.TryPlaceThing(s, p.Position, p.Map, ThingPlaceMode.Near);
            Acted(f, p, kind, now, "*unredeemed*", Brass);
            Told(ref loupeTold, string.Format("A little brown goby with one great eye ringed in brass like a jeweller's loupe, and a pawn ticket stuck on its fin, looked {0} up and down through it for a long moment, then went in under the drowned pawnshop's counter and came back with a little packet in its mouth, tied up with a ticket: a pledge nobody ever came back for. It gave it to {0}. There was silver in it.", p.LabelShort), p);
        }
    }
}
