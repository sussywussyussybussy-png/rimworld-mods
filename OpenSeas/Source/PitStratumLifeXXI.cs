// THE STRATUM'S NEW LIFE, XXI (sea-life variety round, 13 Dec). One creature more by day for four places that had
// seven (see PitStratumLife.cs, II to XX, for the first eighty), each with a use of its own to a diver. Every 250 ticks
// on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE SAND DOLLAR (the bone choir, by day): a flat round urchin furred purple-brown, standing on edge half buried in
//    the bone sand, a five-petalled flower printed on its back; the white ones are the dead, and inside a broken one
//    there are five little white teeth like doves. A diver within five cells breaks one open (joy +DollarJoy), "*five
//    doves*". Once a quarter of a day to each diver. The first time, a message.
//  - THE CUTLASSFISH (the mirror floor, by day): a ribbon of a fish the colour of a new knife, no tail fin, fangs, that
//    hangs head up in the water like a blade stood on its point and strikes from it. A diver within five cells learns
//    from the strike (Melee +CutlassXp), "*a blade on its tail*". Once a quarter of a day to each diver. The first time,
//    a message.
//  - THE BRISTLEMOUTH (the glowing curtain, by day): a fish as long as a finger with a mouth of fine bristles and a row
//    of little lights along its belly; there are more of them in the sea than of any other animal with a backbone, and
//    nobody has heard of them. A diver within five cells tries to count them (Intellectual +BristleXp), "*more of them
//    than anything*". Once a quarter of a day to each diver. The first time, a message.
//  - THE FRILLED SHARK (the fossil bed, by day): a shark like an eel, brown, with six frilled gill slits and three hundred
//    teeth in rows of little tridents, unchanged since the slabs it swims over were mud. A diver within five cells sees
//    it open its mouth (OS_PitThought_FrilledShark, +3, a day), "*three hundred teeth*". Once a day to each diver. The
//    first time, a message.
//
// ErrorOnce 81241243 (81241244 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXI
    {
        public const string Dollar = "Fish_Pit_SandDollar", Cutlass = "Fish_Pit_Cutlassfish", Bristle = "Fish_Pit_Bristlemouth", Frilled = "Fish_Pit_FrilledShark";
        public const string FrillThought = "OS_PitThought_FrilledShark";
        public const float Reach = 5f, DollarJoy = 0.1f, CutlassXp = 150f, BristleXp = 200f;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool dollarTold, cutlassTold, bristleTold, frilledTold;
        static Map last;

        static readonly Color Bone = new Color(0.95f, 0.92f, 0.85f), Steel = new Color(0.8f, 0.85f, 0.95f), Violet = new Color(0.75f, 0.6f, 1f), Brown = new Color(0.8f, 0.65f, 0.5f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); dollarTold = cutlassTold = bristleTold = frilledTold = false; last = map; }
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
                    if (d == Dollar) Doves(f, divers, now);
                    else if (d == Cutlass) Taught(f, divers, now, 2, SkillDefOf.Melee, CutlassXp, "*a blade on its tail*", Steel, ref cutlassTold, "Something stood up off the mirror floor in front of {0} like a knife stood on its point: a cutlassfish, a ribbon of a fish as long as a man and the colour of a new blade, no tail fin at all, hanging head up and perfectly still with {0}'s reflection running down its side. Then a fish came by over it and it struck, straight up, all of it at once, and was standing still again with the fish gone. {0} has been going over the strike in their head since.");
                    else if (d == Bristle) Taught(f, divers, now, 3, SkillDefOf.Intellectual, BristleXp, "*more of them than anything*", Violet, ref bristleTold, "Little dark fish no longer than a finger went past {0} between the glowing curtain's chains, a row of tiny lights down each belly and a mouth full of fine bristles, and then more of them, and more, until {0} gave up counting. Bristlemouths. There are more of them in the sea than of any other animal with a backbone, more than of anything, and nobody has heard of them. {0} has been trying to work out how many since.");
                    else Frill(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXI (" + d + "): " + e, 81241243); }
            }
        }

        static bool Mine(string d) { return d == Dollar || d == Cutlass || d == Bristle || d == Frilled; }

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

        // ---- the cutlassfish, the bristlemouths: something learnt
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

        // ---- the sand dollar: five doves
        static void Doves(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + DollarJoy);
                Served(p, 1, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*five doves*", Bone, 3f);
                Told(ref dollarTold, "In the bone choir's sand by " + p.LabelShort + " the sand dollars stood on edge in rows, half buried, furred a soft purple-brown, each with a flower of five petals printed on its back, all leaning the same way into the hum. The dead ones lie flat and white. " + p.LabelShort + " broke a white one open, as children are shown how to, and out of it fell five little white teeth shaped like doves.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the frilled shark: three hundred teeth
        static void Frill(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(FrillThought);
            if (t == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*three hundred teeth*", Brown, 3f);
                Told(ref frilledTold, "Over the fossil bed's slabs, where the stone is full of the shells of seas before the seas, something like an eel came past " + p.LabelShort + ", brown and slow, with six frilled gill slits like a ruff at its throat: a frilled shark. It opened its mouth at the lamp, and it was full of teeth, three hundred of them, each one a little white trident, row behind row. There are sharks just like it in the slabs it swims over. It has not changed since they were mud.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
