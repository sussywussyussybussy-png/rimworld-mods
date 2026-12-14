// THE STRATUM'S NEW LIFE, XVI (sea-life variety round, 13 Dec). The last two places of the ninth layer that had only
// six creatures, and two of the upper layers, get one more each, with a use of its own to a diver (see PitStratumLife.cs,
// II to XV, for the first sixty). Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE BY-THE-WIND SAILOR (the upside-down sea, by day): velella, a blue float with a stiff clear sail set across it,
//    drifting on the underside of the surface wherever the wind sends it. A diver within five cells works out how it
//    sails (half of them are set to go left of the wind and half right), and learns something (Intellectual +SailXp),
//    "*by the wind*". Once a quarter of a day to each diver. The first time, a message.
//  - THE MURMUR SPRAT (the drowned sky, at night): a slim silver sprat that wheels with ten thousand others like starlings
//    at dusk. A diver within five cells stops and watches the murmuration (recreation +MurmurJoy), "*murmuration*".
//    Once a quarter of a day to each diver. The first time, a message.
//  - THE CLINGFISH (the kelp cathedral, by day): a little red clingfish that sticks itself by its sucking disc to the
//    back of a diver's hand and rides along a while (OS_PitThought_Clingfish, +3, half a day), "*holding on*". Once a
//    day to each diver. The first time, a message.
//  - THE EIDER (the aurora, at night): a drake eider from the nests on the shore, that settles against a cold diver and
//    warms them through its down: a diver within five cells with hypothermia has it eased (ChillEase), and one without
//    is the more comfortable for it (comfort +DownComfort), "*eiderdown*". Once a quarter of a day to each diver. The
//    first time, a message.
//
// ErrorOnce 81241218 (81241219 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXVI
    {
        public const string Sailor = "Fish_Pit_Velella", Sprat = "Fish_Pit_MurmurSprat", Cling = "Fish_Pit_Clingfish", Eider = "Fish_Pit_EiderDuck";
        public const string ClingThought = "OS_PitThought_Clingfish";
        public const float Reach = 5f, SailXp = 200f, MurmurJoy = 0.12f, ChillEase = 0.08f, DownComfort = 0.15f;
        public const int PerQuarter = 15000, PerHalf = 30000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool sailTold, spratTold, clingTold, eiderTold;
        static Map last;

        static readonly Color Sail = new Color(0.5f, 0.7f, 1f), Murmur = new Color(0.8f, 0.9f, 0.95f), Hold = new Color(0.95f, 0.6f, 0.5f), Down = new Color(0.95f, 0.95f, 0.9f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); sailTold = spratTold = clingTold = eiderTold = false; last = map; }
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
                    if (d == Sailor) Sailed(f, divers, now);
                    else if (d == Sprat) Wheeled(f, divers, now);
                    else if (d == Cling) Clung(f, divers, now);
                    else Warmed(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XVI (" + d + "): " + e, 81241218); }
            }
        }

        static bool Mine(string d) { return d == Sailor || d == Sprat || d == Cling || d == Eider; }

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

        static void Told(ref bool told, string text, Pawn p)
        {
            if (told) return;
            told = true;
            Messages.Message(text, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the by-the-wind sailor: how it sails, worked out
        static void Sailed(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(SkillDefOf.Intellectual);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(SailXp, true);
                Served(p, 1, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*by the wind*", Sail, 3f);
                Told(ref sailTold, "On the bright underside of the surface a little blue float went drifting by, ringed like a target, with a stiff clear sail standing up out of it at a slant: a by-the-wind sailor. " + p.LabelShort + " watched a dozen of them go past and saw that half had their sails set one way and half the other, so that whatever the wind does, half of them are blown home. They have been thinking about it since.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the murmur sprat: a murmuration watched
        static void Wheeled(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 2, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null || p.needs.joy.CurLevel > 0.95f) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + MurmurJoy);
                Served(p, 2, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*murmuration*", Murmur, 3f);
                Told(ref spratTold, "Across the pale blue of the drowned sky a sprat flashed past " + p.LabelShort + ", and then ten thousand more, wheeling all together the way starlings do over a reed bed at dusk, pouring into a ball and out into a ribbon and back, silver and then dark and then silver as they turned. " + p.LabelShort + " stood with their head back and watched until they were gone.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the clingfish: a passenger
        static void Clung(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(ClingThought);
            if (t == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 3, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 3, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*holding on*", Hold, 3f);
                Told(ref clingTold, "A little red fish no longer than a finger, flat-headed and spotted, came out of the kelp holdfasts and stuck itself by the sucker on its belly to the back of " + p.LabelShort + "'s hand, and stayed there, looking up at them with its green eyes, while they went on up the aisle. It got off at the end, where it wanted to.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the eider: warmed through the down
        static void Warmed(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerQuarter) || p.health == null || p.needs == null) continue;
                Hediff chill = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
                if (chill != null) chill.Severity = Mathf.Max(0f, chill.Severity - ChillEase);
                else if (p.needs.comfort != null && p.needs.comfort.CurLevel < 0.9f) p.needs.comfort.CurLevel = Mathf.Min(1f, p.needs.comfort.CurLevel + DownComfort);
                else continue;
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*eiderdown*", Down, 3f);
                Told(ref eiderTold, "Under the aurora a drake eider, white and black with a nape of soft green, came off the nests and settled against " + p.LabelShort + " as if they were one of its own clutch, and the warmth of the down came through their suit like a quilt. " + (chill != null ? "The cold went out of their hands." : "They were comfortable for the first time that dive."), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
