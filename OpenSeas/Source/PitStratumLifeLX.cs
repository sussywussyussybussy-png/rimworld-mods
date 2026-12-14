// THE STRATUM'S NEW LIFE, LX (sea-life variety round, 14 Dec). A fifth creature by day for four more places that had
// only eight, the drowned bowling alley, the drowned cottage hospital, the drowned weather station and the drowned town
// hall, each with a use of its own to a diver, the same way as LI to LIX (PitStratumLifeLI.cs ... PitStratumLifeLIX.cs).
// Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE BOWLING PUFFER (the drowned bowling alley, by day): a round glossy black puffer marbled maroon like a bowling
//    ball, with three finger-holes in its side; when a diver comes within five cells it blows itself up hard and round
//    and lets the diver bowl it down the lane at the pins, and the diver learns to aim (Shooting, BowlXp), "*strike!*".
//    Once a quarter of a day to each diver. The first time, a message.
//  - THE MATRON WRASSE (the drowned cottage hospital, by day): a slender cleaner wrasse, starched white with a navy stripe,
//    its dorsal a stiff white frill like a nurse's cap with a red cross on it; when a diver who is hurt comes within five
//    cells it cleans their worst wound, briskly, the way cleaner wrasse do, and it heals a little (HealAmount),
//    "*there now*". Once a quarter of a day to each diver. The first time, a message.
//  - THE FORECAST TETRA (the drowned weather station, by day): a little tetra banded in the colours of a weather map, with
//    a dorsal like a wind-vane's arrow; when a diver comes within five cells it swims round them reading the water and
//    then points, and the diver knows, somehow, that it will be fair (OS_PitThought_FairForecast, +2, half a day),
//    "*fair*". Once a quarter of a day to each diver. The first time, a message.
//  - THE ALDERMAN GROUPER (the drowned town hall, by day): a fat red grouper with an ermine band of fin behind its head
//    like an alderman's robe, and heavy jowls; when a diver comes within five cells it takes the floor and makes them a
//    speech, very long, and the diver learns how it is done (Social, SpeechXp), "*hear, hear*". Once a quarter of a
//    day to each diver. The first time, a message.
//
// ErrorOnce 81241601 (81241602 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLX
    {
        public const string Puffer = "Fish_Pit_BowlingPuffer", Wrasse = "Fish_Pit_MatronWrasse", Tetra = "Fish_Pit_ForecastTetra", Grouper = "Fish_Pit_AldermanGrouper";
        public const string ForecastThought = "OS_PitThought_FairForecast";
        public const float Reach = 5f, BowlXp = 160f, SpeechXp = 180f, HealAmount = 3f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool pufferTold, wrasseTold, tetraTold, grouperTold;
        static Map last;

        static readonly Color Ball = new Color(0.75f, 0.45f, 0.6f), Nurse = new Color(1f, 0.35f, 0.35f), Fair = new Color(1f, 0.9f, 0.4f), Robe = new Color(1f, 0.4f, 0.4f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); pufferTold = wrasseTold = tetraTold = grouperTold = false; last = map; }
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
                    if (d == Puffer) Bowl(f, divers, now, 1);
                    else if (d == Wrasse) Clean(f, divers, now, 2);
                    else if (d == Tetra) Forecast(f, divers, now, 3);
                    else if (d == Grouper) Speech(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LX (" + d + "): " + e, 81241601); }
            }
        }

        static bool Mine(string d) { return d == Puffer || d == Wrasse || d == Tetra || d == Grouper; }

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

        // ---- the puffer: a ball to bowl
        static void Bowl(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now);
            if (p == null || p.skills == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.skills.Learn(SkillDefOf.Shooting, BowlXp, true);
            Acted(f, p, kind, now, "*strike!*", Ball);
            Told(ref pufferTold, string.Format("A round black puffer, marbled maroon and polished like a bowling ball, with three finger-holes in its side, came up to {0} in the drowned bowling alley and blew itself up hard and round and waited. {0} picked it up, as it plainly wanted, and bowled it down the lane. It went straight down the middle and all ten pins went over, and it came back up the ball return by itself, very pleased, for another go.", p.LabelShort), p);
        }

        // ---- the wrasse: a wound seen to
        static void Clean(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = null; Hediff_Injury worst = null;
            for (int i = 0; i < divers.Count && worst == null; i++)
            {
                Pawn q = divers[i];
                if (!Diver(q) || !q.Position.InHorDistOf(f.Position, Reach) || Recently(q, kind, now, PerQuarter)) continue;
                List<Hediff> hs = q.health.hediffSet.hediffs;
                for (int j = 0; j < hs.Count; j++)
                {
                    Hediff_Injury inj = hs[j] as Hediff_Injury;
                    if (inj == null || inj.IsPermanent()) continue;
                    if (worst == null || inj.Severity > worst.Severity) { worst = inj; p = q; }
                }
            }
            if (p == null || worst == null) { rest[f.thingIDNumber] = now + Idle; return; }
            worst.Heal(HealAmount);
            Acted(f, p, kind, now, "*there now*", Nurse);
            Told(ref wrasseTold, string.Format("A slender white wrasse with a navy stripe down it and a stiff white frill of a fin on its head like a nurse's cap, a red cross on the front, came straight to {0} in the drowned cottage hospital's ward, found the worst of their hurts at once and cleaned it, briskly, not gently, the way a cleaner wrasse cleans a grouper. It feels better. It went back to its desk.", p.LabelShort), p);
        }

        // ---- the tetra: the forecast
        static void Forecast(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(ForecastThought);
            Pawn p = t != null ? Near(f, divers, kind, now) : null;
            if (p == null || p.needs == null || p.needs.mood == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.mood.thoughts.memories.TryGainMemory(t);
            Acted(f, p, kind, now, "*fair*", Fair);
            Told(ref tetraTold, string.Format("A little tetra banded in the colours of a weather map, with a dorsal fin like a wind-vane's arrow, swam three times round {0} in the drowned weather station's yard, tasting the water, and then stopped and pointed, the way the vane on the roof points. {0} does not know how, but they know what it said: fair, and set fair.", p.LabelShort), p);
        }

        // ---- the grouper: a speech
        static void Speech(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now);
            if (p == null || p.skills == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.skills.Learn(SkillDefOf.Social, SpeechXp, true);
            Acted(f, p, kind, now, "*hear, hear*", Robe);
            Told(ref grouperTold, string.Format("A fat red grouper with a band of ermine-white fin behind its head like an alderman's robe, and heavy jowls, rose up on the drowned town hall's council benches when {0} came in and took the floor, and made them a speech. It went on for a very long time, it was mostly mouth, and nothing at all was said in it, beautifully. {0} has learned a great deal about how that is done.", p.LabelShort), p);
        }
    }
}
