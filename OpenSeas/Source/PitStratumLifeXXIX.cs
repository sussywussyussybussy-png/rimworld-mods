// THE STRATUM'S NEW LIFE, XXIX (sea-life variety round, 14 Dec). One creature more by day for four places that had
// three by day (see PitStratumLife.cs, II to XXVIII, for the first hundred and twelve), each with a use of its own to a
// diver. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE OPAH (the drowned observatory, by day): a round flat moon of a fish, steel-blue going rose and spotted white,
//    that turns slowly under the dome, showing more of its face and then less, like the moon through its phases. A
//    diver within five cells works out the phases from it (Intellectual +OpahXp), "*a moon in phases*". Once a quarter
//    of a day to each diver. The first time, a message.
//  - THE CARRIER SHELL (the sea's post office, by day): a snail that cements shells and pebbles and squares of paper
//    onto its own shell until it looks like a parcel, and goes along the sorting racks. A diver within five cells reads
//    what it has stuck on itself (joy +CarrierJoy), "*a parcel walking*". Once a quarter of a day to each diver. The
//    first time, a message.
//  - THE LIONFISH (the drowned department store, by day): banded red and cream with spines fanned over its back like a
//    feather boa, that hangs in the shop windows among the mannequins and is the best-dressed thing there. A diver
//    within five cells stops at the window (OS_PitThought_ShopWindow, +3, a day), "*in the window*". Once a day to
//    each diver. The first time, a message.
//  - THE PIPEFISH (the drowned ballroom, by day): a long thin fish in rings of bone, banded gold and brown, that dances
//    in pairs upright across the sprung floor, entwined, every step matched. A diver within five cells learns the steps
//    (Social +PipeXp), "*one two three*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241286 (81241287 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXIX
    {
        public const string Opah = "Fish_Pit_Opah", Carrier = "Fish_Pit_CarrierShell", Lion = "Fish_Pit_Lionfish", Pipe = "Fish_Pit_Pipefish";
        public const string WindowThought = "OS_PitThought_ShopWindow";
        public const float Reach = 5f, OpahXp = 150f, CarrierJoy = 0.12f, PipeXp = 150f;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool opahTold, carrierTold, lionTold, pipeTold;
        static Map last;

        static readonly Color Moon = new Color(0.85f, 0.9f, 1f), Paper = new Color(0.95f, 0.9f, 0.75f), Red = new Color(1f, 0.6f, 0.5f), Gold = new Color(1f, 0.85f, 0.45f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); opahTold = carrierTold = lionTold = pipeTold = false; last = map; }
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
                    if (d == Opah) Taught(f, divers, now, 2, SkillDefOf.Intellectual, OpahXp, "*a moon in phases*", Moon, ref opahTold, "Under the dome of the drowned observatory a great round fish was turning, slowly, steel-blue going to rose and spotted white all over like a moon, showing more of its face and then less as it turned; and {0}, watching it from among the telescopes, found they could tell where in its turn it was by the shape of the light on it, new, crescent, half, gibbous, full. An opah. {0} has the phases by heart now.");
                    else if (d == Pipe) Taught(f, divers, now, 3, SkillDefOf.Social, PipeXp, "*one two three*", Gold, ref pipeTold, "Across the sprung floor of the drowned ballroom came two long thin fish standing upright, banded gold and brown in rings of bone, their tails entwined, turning together, every step matched; and when they came round to {0} they went on round them, one either side, as if asking. Pipefish, dancing. {0} followed them a while and found they had the steps of it, more or less, and the knack of letting the other lead.");
                    else if (d == Carrier) CarrierShell(f, divers, now);
                    else ShopWindow(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXIX (" + d + "): " + e, 81241286); }
            }
        }

        static bool Mine(string d) { return d == Opah || d == Carrier || d == Lion || d == Pipe; }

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

        // ---- the lanternshark, the cowfish: something learnt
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

        // ---- the carrier shell: a parcel walking
        static void CarrierShell(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + CarrierJoy);
                Served(p, 1, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*a parcel walking*", Paper, 3f);
                Told(ref carrierTold, "Along the sorting racks of the sea's post office went a parcel, by itself, slowly, and " + p.LabelShort + " stopped it to read the label; and it was a snail, a carrier shell, that had cemented onto its own back a dozen little shells, pebbles, a scallop, and three stamps off three different letters, so that it looked like something somebody had posted. None of the stamps were the right value. " + p.LabelShort + " let it go on its round.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the lionfish: in the window
        static void ShopWindow(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(WindowThought);
            if (t == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*in the window*", Red, 3f);
                Told(ref lionTold, "In one of the long windows of the drowned department store, among the mannequins in their drowned coats and hats, hung a fish banded red and cream with long feathered spines fanned out over its back and two great feathered fins like a boa thrown round its shoulders, quite still, as if it had been put there to show the season's things; and it was much the best-dressed thing in the window. A lionfish. " + p.LabelShort + " stood at the glass a long while.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
