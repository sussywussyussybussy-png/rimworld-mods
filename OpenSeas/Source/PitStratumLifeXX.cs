// THE STRATUM'S NEW LIFE, XX (sea-life variety round, 13 Dec). One creature more by night for four places that had
// seven (see PitStratumLife.cs, II to XIX, for the first seventy-six), each with a use of its own to a diver. Every 250
// ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE SEA BUTTERFLY (the glass forest, by night): a snail no bigger than a lentil with a shell of clear glass, that
//    swims up through the cold at dark on two wings where its foot should be. A diver within five cells draws it after
//    (Artistic +ButterflyXp), "*wings of glass*". Once a quarter of a day to each diver. The first time, a message.
//  - THE SPINY LOBSTER (the sunken city, by night): no great claws, two thick spiny horns; they walk the streets by
//    night in a queue, each with a feeler on the one in front, and when the queue meets a diver it goes round them in
//    good order. A diver within five cells learns something of manners from it (Social +QueueXp), "*a queue down the
//    street*". Once a quarter of a day to each diver. The first time, a message.
//  - THE SALP CHAIN (the jellyfish bloom, by night): clear barrels joined end to end, each with a gut like an orange coal
//    in it, a chain of them longer than a man rising through the bloom at dark like a string of lanterns. A diver within
//    five cells is the better for it (OS_PitThought_SalpChain, +3, half a day), "*a string of lanterns*". Once a day to
//    each diver. The first time, a message.
//  - THE HORSESHOE CRAB (the amber trench, by night): older than the amber, a domed olive shield and a spike of a tail,
//    up out of the trench's sand at dark to spawn; its blood is blue and clots at the touch of anything foul. A diver
//    within five cells learns from it (Medicine +HorseshoeXp), "*blue blood*". Once a quarter of a day to each diver.
//    The first time, a message.
//
// ErrorOnce 81241238 (81241239 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXX
    {
        public const string Butterfly = "Fish_Pit_SeaButterfly", Queue = "Fish_Pit_QueueLobster", Salp = "Fish_Pit_SalpChain", Horseshoe = "Fish_Pit_HorseshoeCrab";
        public const string SalpThought = "OS_PitThought_SalpChain";
        public const float Reach = 5f, ButterflyXp = 200f, QueueXp = 150f, HorseshoeXp = 200f;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool butterflyTold, queueTold, salpTold, horseshoeTold;
        static Map last;

        static readonly Color Glass = new Color(0.8f, 0.92f, 1f), Tan = new Color(0.9f, 0.72f, 0.5f), Coal = new Color(1f, 0.65f, 0.35f), Blue = new Color(0.45f, 0.6f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); butterflyTold = queueTold = salpTold = horseshoeTold = false; last = map; }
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
                    if (d == Butterfly) Taught(f, divers, now, 1, SkillDefOf.Artistic, ButterflyXp, "*wings of glass*", Glass, ref butterflyTold, "A speck of glass came up past {0} through the cold between the spires of the glass forest, flapping: a snail no bigger than a lentil, its shell clear as a lamp chimney with the little orange body showing through it, and where its foot should have been two wings, beating, rowing it up into the dark. A sea butterfly. {0} has been trying to draw it ever since.");
                    else if (d == Queue) Taught(f, divers, now, 2, SkillDefOf.Social, QueueXp, "*a queue down the street*", Tan, ref queueTold, "Spiny lobsters came down the sunken city's street towards {0} in the dark, a queue of them, twenty or more, each with a feeler laid on the tail of the one in front, horns out, walking. The first one stopped at {0}'s feet, thought, and turned, and went round, and the whole queue went round after it, in good order, and joined up again on the other side, and went on. {0} has been thinking about it.");
                    else if (d == Salp) Lit(f, divers, now);
                    else Taught(f, divers, now, 4, SkillDefOf.Medicine, HorseshoeXp, "*blue blood*", Blue, ref horseshoeTold, "Up out of the amber trench's sand by {0} came a horseshoe crab, the shield of it domed and olive and the spike of its tail trailing, older than the amber and older than the stones the amber is in. It had been nicked on the shell, and what ran out of it was blue, and where the blue touched the silt it clotted, at once, like a skin. {0} has been thinking about blood that knows what is foul.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XX (" + d + "): " + e, 81241238); }
            }
        }

        static bool Mine(string d) { return d == Butterfly || d == Queue || d == Salp || d == Horseshoe; }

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

        // ---- the sea butterfly, the spiny lobsters, the horseshoe crab: something learnt
        static void Taught(FishPawn f, List<Pawn> divers, int now, int kind, SkillDef skill, float xp, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(skill);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(xp, true);
                Served(p, kind, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the salp chain: a string of lanterns
        static void Lit(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(SalpThought);
            if (t == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 3, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 3, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*a string of lanterns*", Coal, 3f);
                Told(ref salpTold, "Something came up through the jellyfish bloom past " + p.LabelShort + " that was not a jellyfish: a chain of clear barrels joined end to end, longer than a man, curving, each barrel with a little orange coal of a gut in it, and the whole chain pulsing up through the dark all together like a string of lanterns being drawn up on a rope. Salps. " + p.LabelShort + " watched it all the way up.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
