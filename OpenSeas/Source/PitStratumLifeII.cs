// THE STRATUM'S NEW LIFE, II (sea-life variety round, 13 Dec). Four more places of the ninth layer get a fourth
// creature, each with a use of its own to a diver (see PitStratumLife.cs for the first four). Every 250 ticks on a
// cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE BARBER SHRIMP (the drowned barber's shop, by day): a cleaner shrimp striped red and white like the pole outside
//    the door, with long white feelers it waves to say the chair is free. It sets up shop on a diver who stands near it:
//    the worst fresh wound on a diver within three cells (not a scar) is tidied and closes a little (1.5 off it),
//    "*the barber shrimp tidies the cut*". Once every twenty seconds or so each, not twice to the same diver within
//    forty. The first time, a message.
//  - THE SEA SQUIRTS (the drowned chemist's shop, at night): a cluster of sea squirts as clear as the shop's stoppered
//    jars, each with two siphons for stoppers, glowing faintly the colours of the carboys. They draw water through them
//    and filter it: a diver within three cells with toxic buildup has some of it drawn out (0.04 off),
//    "*the sea squirts draw the poison*". Once every fifteen seconds or so each. The first time, a message.
//  - THE PAPER NAUTILUS (the drowned library, by day): an argonaut, an octopus that makes itself a shell as thin as paper,
//    white and ribbed, and rides in it. The ribs of the shell are written on, in lines, in the library's script that
//    nobody can read; a diver within five cells who reads them (OS_PitArgonautRead, learning +0.1 for an hour) learns
//    something anyway, "*lines on the paper shell*". Once every twenty-five seconds or so each, not twice to the same
//    diver within forty.
//  - THE DRUMFISH (the drowned bandstand, by day): a silver-grey drum, a croaker, that drums with the muscles on its swim
//    bladder, a deep regular thump, in time with the band that is not there. Every diver within six cells hears it and
//    is cheered (OS_PitHeardDrum, +3, half a day; a little joy), "*drum, drum, drum*". Once every twenty-five seconds or
//    so each, not twice to the same diver within forty.
//
// ErrorOnce 81241131 (81241132 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeII
    {
        public const string Barber = "Fish_Pit_BarberShrimp", Squirt = "Fish_Pit_SeaSquirt", Argonaut = "Fish_Pit_PaperNautilus", Drum = "Fish_Pit_Drumfish";
        public const string ReadDef = "OS_PitArgonautRead", DrumMemory = "OS_PitHeardDrum";
        public const float ChairReach = 3f, Tidy = 1.5f, SquirtReach = 3f, Draw = 0.04f, ReadReach = 5f, DrumReach = 6f, DrumJoy = 0.04f;
        public const int ChairRest = 1200, SquirtRest = 900, ReadRest = 1500, DrumRest = 1500, PerDiver = 2400;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id -> tick last served (by kind, below)
        static bool chairTold, squirtTold;
        static Map last;

        static readonly Color Pole = new Color(1f, 0.75f, 0.75f), Carboy = new Color(0.6f, 1f, 0.75f), Paper = new Color(0.95f, 0.93f, 0.85f), Brass = new Color(1f, 0.85f, 0.55f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); chairTold = squirtTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                string d = f.Fish.defName;
                if (d != Barber && d != Squirt && d != Argonaut && d != Drum) continue;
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
                    if (d == Barber) Chair(f, divers, now);
                    else if (d == Squirt) Filter(f, divers, now);
                    else if (d == Argonaut) Read(f, divers, now);
                    else Drumming(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, II (" + d + "): " + e, 81241131); }
            }
        }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike && p.health != null;
        }

        // one memory a kind: the key mixes the diver and the kind
        static bool Recently(Pawn p, int kind, int now)
        {
            int at;
            return helped.TryGetValue(p.thingIDNumber * 8 + kind, out at) && now - at < PerDiver;
        }
        static void Served(Pawn p, int kind, int now) { helped[p.thingIDNumber * 8 + kind] = now; }

        // ---- the barber shrimp: it tidies the worst fresh wound of a diver who stands near it
        static void Chair(FishPawn b, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(b.Position, ChairReach) || Recently(p, 1, now)) continue;
                Hediff_Injury worst = null;
                List<Hediff> hs = p.health.hediffSet.hediffs;
                for (int k = 0; k < hs.Count; k++)
                {
                    Hediff_Injury inj = hs[k] as Hediff_Injury;
                    if (inj == null || inj.IsPermanent() || inj.Severity <= 0f) continue;
                    if (worst == null || inj.Severity > worst.Severity) worst = inj;
                }
                if (worst == null) continue;
                worst.Heal(Tidy);
                Served(p, 1, now);
                rest[b.thingIDNumber] = now + ChairRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*the barber shrimp tidies the cut*", Pole, 3f);
                if (!chairTold)
                {
                    chairTold = true;
                    Messages.Message("A barber shrimp in the drowned barber's shop waved its long white feelers at " + p.LabelShort + ", the way a barber nods at the empty chair, and when " + p.LabelShort + " stood still it came and went over their cuts, picking them clean, quick and neat, and the worst of them has begun to close.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
        }

        // ---- the sea squirts: they draw the poison out of a diver who stands near them
        static void Filter(FishPawn s, List<Pawn> divers, int now)
        {
            HediffDef tox = HediffDefOf.ToxicBuildup;
            if (tox == null) return;
            bool any = false;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(s.Position, SquirtReach)) continue;
                Hediff h = p.health.hediffSet.GetFirstHediffOfDef(tox);
                if (h == null || h.Severity <= 0f) continue;
                h.Severity = Mathf.Max(0f, h.Severity - Draw);
                any = true;
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*the sea squirts draw the poison*", Carboy, 3f);
                if (!squirtTold)
                {
                    squirtTold = true;
                    Messages.Message("In the drowned chemist's shop " + p.LabelShort + " stood by a cluster of sea squirts, clear as the shop's stoppered jars and glowing faintly green and red, and they drew the water in through themselves and out again, and something of the poison in " + p.LabelShort + "'s blood went with it.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            rest[s.thingIDNumber] = now + (any ? SquirtRest : SquirtRest / 3) + Rand.Range(-150, 150);
        }

        // ---- the paper nautilus: the lines on its shell, that nobody can read, and still a diver learns from them
        static void Read(FishPawn a, List<Pawn> divers, int now)
        {
            HediffDef read = DefDatabase<HediffDef>.GetNamedSilentFail(ReadDef);
            if (read == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(a.Position, ReadReach) || Recently(p, 3, now)) continue;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(read);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(read);
                Served(p, 3, now);
                rest[a.thingIDNumber] = now + ReadRest + Rand.Range(-250, 250);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*lines on the paper shell*", Paper, 3f);
                return;
            }
        }

        // ---- the drumfish: it drums in time with the band that is not there, and every diver near it is cheered
        static void Drumming(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef memory = DefDatabase<ThoughtDef>.GetNamedSilentFail(DrumMemory);
            bool any = false;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, DrumReach) || Recently(p, 4, now)) continue;
                Served(p, 4, now);
                any = true;
                if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(DrumJoy, JoyKindDefOf.Social);
                if (memory != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(memory);
            }
            if (!any) { rest[f.thingIDNumber] = now + 250; return; }
            rest[f.thingIDNumber] = now + DrumRest + Rand.Range(-250, 250);
            MoteMaker.ThrowText(f.DrawPos, f.Map, "*drum, drum, drum*", Brass, 3f);
        }
    }
}
