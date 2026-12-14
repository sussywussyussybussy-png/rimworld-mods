// THE STRATUM'S NEW LIFE, XXVI (sea-life variety round, 13 Dec). One creature more by night for four places that had
// three by night (see PitStratumLife.cs, II to XXV, for the first hundred), each with a use of its own to a diver.
// Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE PELICAN EEL (the black maw, by night): a thin black eel that is mostly mouth, a loose jaw and a pouch as big as
//    a sack, which comes gaping out from between the teeth at a lamp. A diver within five cells fends it off with
//    whatever is in their hand, and is quicker for it (Melee +EelXp), "*fended off*". Once a quarter of a day to each
//    diver. The first time, a message.
//  - THE TELESCOPE OCTOPUS (the drowned library, by night): a little octopus of clear jelly with its eyes up on tubes like
//    opera glasses, that sits on the open books turning its eyes along the lines. A diver within five cells reads over
//    its shoulder (OS_PitThought_ReadAlong, +3, a day), "*reading along*". Once a day to each diver. The first time, a
//    message.
//  - THE COCKATOO SQUID (the glass garden, by night): a squid as clear as the garden's glass, dotted rust-red, that
//    raises its arms over its head in a crest and blushes its spots darker when it is looked at. A diver within five
//    cells sees the colours a glass thing can take (Artistic +SquidXp), "*a blush of spots*". Once a quarter of a day to
//    each diver. The first time, a message.
//  - THE BLOODBELLY (the egg orchard, by night): a comb jelly hung among the eggs and taken for one, its gut blood-red so
//    that what it has swallowed does not show through, rainbows running down its eight rows of combs. A diver within
//    five cells watches the rainbows run (joy +BloodJoy), "*rainbows down it*". Once a quarter of a day to each diver.
//    The first time, a message.
//
// ErrorOnce 81241267 (81241268 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXVI
    {
        public const string Pelican = "Fish_Pit_PelicanEel", Scope = "Fish_Pit_TelescopeOctopus", Cockatoo = "Fish_Pit_CockatooSquid", Blood = "Fish_Pit_Bloodbelly";
        public const string ReadThought = "OS_PitThought_ReadAlong";
        public const float Reach = 5f, EelXp = 150f, SquidXp = 150f, BloodJoy = 0.12f;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool eelTold, scopeTold, squidTold, bloodTold;
        static Map last;

        static readonly Color Pink = new Color(1f, 0.6f, 0.8f), Gold = new Color(1f, 0.85f, 0.45f), Rust = new Color(1f, 0.55f, 0.4f), Rainbow = new Color(0.7f, 1f, 0.9f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); eelTold = scopeTold = squidTold = bloodTold = false; last = map; }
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
                    if (d == Pelican) Taught(f, divers, now, 2, SkillDefOf.Melee, EelXp, "*fended off*", Pink, ref eelTold, "Something came out from between the teeth of the black maw at {0}'s lamp, gaping: a thin black eel that was nearly all mouth, its jaw thrown open and a pouch slung under it as big as a sack, and nothing behind that but a whip of a tail with a pink light at the end. A pelican eel. {0} fended it off with what was in their hand, and fended it off again, and it folded up its mouth and went back among the teeth. They have been quicker since.");
                    else if (d == Cockatoo) Taught(f, divers, now, 3, SkillDefOf.Artistic, SquidXp, "*a blush of spots*", Rust, ref squidTold, "Among the glass flowers {0} found a squid as clear as the garden, a little glass barrel with its arms raised over its head in a crest like a cockatoo's: a cockatoo squid. It was dotted rust-red all over, and when {0} looked at it the spots darkened and spread, a blush through glass, then paled again. {0} has been thinking since about the colours a clear thing can take.");
                    else if (d == Blood) Bloodbelly(f, divers, now);
                    else ReadAlong(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXVI (" + d + "): " + e, 81241267); }
            }
        }

        static bool Mine(string d) { return d == Pelican || d == Scope || d == Cockatoo || d == Blood; }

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

        // ---- the pelican eel, the cockatoo squid: something learnt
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

        // ---- the bloodbelly: rainbows down it
        static void Bloodbelly(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + BloodJoy);
                Served(p, 1, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*rainbows down it*", Rainbow, 3f);
                Told(ref bloodTold, "One of the eggs hanging in the orchard was not an egg. " + p.LabelShort + " saw it when the rainbows started running down it: a comb jelly, a lobed helmet of clear jelly with eight rows of little combs beating down its sides, each beat throwing a rainbow, and in the middle of it a gut as red as blood, so that whatever it had swallowed among the eggs could not be seen. A bloodbelly. " + p.LabelShort + " stood and watched the rainbows run for a long time.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the telescope octopus: reading along
        static void ReadAlong(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(ReadThought);
            if (t == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*reading along*", Gold, 3f);
                Told(ref scopeTold, "On an open book in the drowned library sat a little octopus of clear jelly, its gut a gold spindle inside it and its two eyes up on tubes like a pair of opera glasses, and it was turning the eyes along the lines of the page, one after another, and at the end of the page it lifted an arm and turned it. A telescope octopus. " + p.LabelShort + " read over its shoulder for a while. The writing was in nothing anyone can read, and it did not seem to matter.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
