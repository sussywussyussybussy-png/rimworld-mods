// THE STRATUM'S NEW LIFE, LVII (sea-life variety round, 14 Dec). A fifth creature by day for four more places that had
// only eight, the drowned grand hotel, the drowned roller rink, the drowned ice-cream parlour and the drowned barber's
// shop, each with a use of its own to a diver, the same way as LI to LVI (PitStratumLifeLI.cs ... PitStratumLifeLVI.cs).
// Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE PORTER LIONFISH (the drowned grand hotel, by day): a lionfish banded hotel red and cream, its spines and fans
//    banded too, with a little red pillbox cap on its head; when a diver comes within five cells it shows them up the
//    stairs to a room with the bed turned down, and they lie down on it for a while (rest +PorterRest), "*this way*".
//    Once a quarter of a day to each diver. The first time, a message.
//  - THE RINK HALFBEAK (the drowned roller rink, by day): a long slender silver fish with its lower jaw run out in a
//    needle, banded pink and teal at the tail like leg-warmers; when a diver comes within five cells it skims round the
//    rink beside them under the mirrorball, and they go round with it, couples' skate (joy +RinkJoy), "*round again*".
//    Once a quarter of a day to each diver. The first time, a message.
//  - THE SHERBET NUDIBRANCH (the drowned ice-cream parlour, by day): a sea slug striped pink, lemon and mint like a
//    scoop of sherbet, hundreds-and-thousands all over its back and a cherry on top; when a diver comes within five
//    cells it slides up the soda fountain to a tap that still works, and a cone comes out of it ("OS_PitIceCream" x
//    NudiCones), "*a scoop*". Once a quarter of a day to each diver. The first time, a message.
//  - THE BARBER'S POLE WRASSE (the drowned barber's shop, by day): a slim cleaner wrasse with red, white and blue bands
//    wound round it like the pole outside; when a diver comes within five cells and sits in one of the red chairs it
//    cleans them up the way wrasses clean fish, beard, eyebrows and all, and they come out feeling sharp
//    (OS_PitThought_WrasseTrim, +3, a day), "*snip snip*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241573 (81241574 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLVII
    {
        public const string Porter = "Fish_Pit_PorterLionfish", Halfbeak = "Fish_Pit_RinkHalfbeak", Nudi = "Fish_Pit_SherbetNudibranch", Wrasse = "Fish_Pit_BarberPoleWrasse";
        public const string TrimThought = "OS_PitThought_WrasseTrim";
        public const float Reach = 5f, PorterRest = 0.2f, RinkJoy = 0.12f;
        public const int NudiCones = 1, PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool porterTold, halfbeakTold, nudiTold, wrasseTold;
        static Map last;

        static readonly Color Livery = new Color(0.95f, 0.45f, 0.35f), Disco = new Color(0.95f, 0.6f, 0.85f), Sherbet = new Color(1f, 0.8f, 0.85f), Pole = new Color(0.9f, 0.9f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); porterTold = halfbeakTold = nudiTold = wrasseTold = false; last = map; }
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
                    if (d == Porter) Need(f, divers, now, 1, true, PorterRest, "*this way*", Livery, ref porterTold, "A lionfish banded hotel red and cream, with a little red pillbox cap set on its head at an angle, swam out from behind the front desk of the drowned grand hotel to {0} and led them, fans spread, up the wide stairs and along a corridor to a room where the bed had been turned down and a mint left on the pillow. {0} lay down on it, just for a moment, and got up rested.");
                    else if (d == Halfbeak) Need(f, divers, now, 2, false, RinkJoy, "*round again*", Disco, ref halfbeakTold, "A long silver halfbeak, pink and teal at the tail like leg-warmers, came skimming round the drowned roller rink and fell in beside {0}, and the mirrorball turned, and they went round together, and round again, couples' skate, until {0} was laughing into their mask.");
                    else if (d == Nudi) Gave(f, divers, now, 3, "OS_PitIceCream", NudiCones, "*a scoop*", Sherbet, ref nudiTold, "A sea slug striped pink and lemon and mint like a scoop of sherbet, with sprinkles all over its back and a cherry on its head, slid up the drowned ice-cream parlour's soda fountain in front of {0} and settled on one of the green brass taps; {0} pulled it, and out of it, into a wafer cone, came a scoop of something cold.");
                    else if (d == Wrasse) Trimmed(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LVII (" + d + "): " + e, 81241573); }
            }
        }

        static bool Mine(string d) { return d == Porter || d == Halfbeak || d == Nudi || d == Wrasse; }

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

        // ---- the lionfish and the halfbeak: a diver nearby rested (rest) or cheered (joy)
        static void Need(FishPawn f, List<Pawn> divers, int now, int kind, bool restNeed, float amount, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || p.needs == null || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                Need n = restNeed ? (Need)p.needs.rest : (Need)p.needs.joy;
                if (n == null) continue;
                n.CurLevel = Mathf.Min(n.MaxLevel, n.CurLevel + amount);
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the wrasse: a diver nearby trimmed
        static void Trimmed(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(TrimThought);
            for (int i = 0; i < divers.Count && t != null; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || p.needs == null || p.needs.mood == null || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Acted(f, p, kind, now, "*snip snip*", Pole);
                Told(ref wrasseTold, string.Format("{0} sat down in one of the cracked red chairs of the drowned barber's shop, and a slim little wrasse banded red, white and blue like the pole outside came and cleaned them up, the way wrasses clean the big fish on the reef: the beard, the eyebrows, the back of the neck, every loose hair and every bit of dead skin, nip by nip. {0} looked in the mirror afterwards and liked what they saw.", p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the nudibranch: something left at its feet for a diver nearby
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
