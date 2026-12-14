// THE STRATUM'S NEW LIFE, XXXIII (sea-life variety round, 14 Dec). One creature more by day for four places that had
// three by day (see PitStratumLife.cs, II to XXXII, for the first hundred and twenty-eight), each with a use of its own
// to a diver. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE SODA SHRIMP (the drowned ice-cream parlour, by day): a little curled shrimp striped red and white like a soda
//    straw, that sits in the soda fountain's taps and every so often fizzes up the spout. A diver within five cells
//    laughs (joy +SodaJoy), "*fizz*". Once a quarter of a day to each diver. The first time, a message.
//  - THE BLOBFISH (the drowned waxworks, by day): a soft pink fish whose face has run like the wax figures' faces, that
//    sits among them on their plinths. A diver within five cells, looking from it to the figures and back, sees how a
//    likeness is made and unmade (Artistic +BlobXp), "*a likeness*". Once a quarter of a day to each diver. The first
//    time, a message.
//  - THE MAGPIE WRASSE (the drowned pawnshop, by day): a pied wrasse with a blue-green sheen that carries bright things
//    off the shelves in its lips. A diver within five cells has one dropped at their feet: MagpieMin to MagpieMax silver,
//    "*redeemed*". Once a quarter of a day to each diver. The first time, a message.
//  - THE NURSE SHARK (the drowned cottage hospital, by day): a tawny, gentle shark that goes from bed to bed down the
//    wards. A hurt diver within five cells (a wound that is not a scar) has it lie close beside them, and the worst wound
//    eases by NurseHeal, "*there, there*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241325 (81241326 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXXIII
    {
        public const string Soda = "Fish_Pit_SodaShrimp", Blob = "Fish_Pit_Blobfish", Magpie = "Fish_Pit_MagpieWrasse", Nurse = "Fish_Pit_NurseShark";
        public const float Reach = 5f, SodaJoy = 0.12f, BlobXp = 150f, NurseHeal = 4f;
        public const int MagpieMin = 2, MagpieMax = 6;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool sodaTold, blobTold, magpieTold, nurseTold;
        static Map last;

        static readonly Color Fizz = new Color(0.9f, 0.95f, 1f), Wax = new Color(1f, 0.75f, 0.75f), Coin = new Color(1f, 0.85f, 0.35f), Ward = new Color(0.85f, 1f, 0.9f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); sodaTold = blobTold = magpieTold = nurseTold = false; last = map; }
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
                    if (d == Soda) Need(f, divers, now, 2, "*fizz*", Fizz, ref sodaTold, "In the drowned ice-cream parlour, a row of little shrimp striped red and white like soda straws were sitting in the soda fountain's brass taps, and as {0} watched, one of them fizzed: a thin stream of bubbles went up off it and it shot up the spout and down again, delighted with itself, and then the next one did. Soda shrimp. {0} laughed out loud into their mask.");
                    else if (d == Blob) Taught(f, divers, now, 3, SkillDefOf.Artistic, BlobXp, "*a likeness*", Wax, ref blobTold, "Among the wax figures of the drowned waxworks, on a plinth of its own, sat a soft pink fish with a hanging nose and a mouth turned down, whose face had run exactly as the figures' faces had run in the water; and {0}, looking from it to them and back, saw at last how a likeness is made, and how it comes apart. A blobfish. It sighed.");
                    else if (d == Magpie) Gift(f, divers, now, 4, ref magpieTold);
                    else if (d == Nurse) Tend(f, divers, now, 5, ref nurseTold);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXIII (" + d + "): " + e, 81241325); }
            }
        }

        static bool Mine(string d) { return d == Soda || d == Blob || d == Magpie || d == Nurse; }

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

        // ---- the soda shrimp: a need met (2 joy)
        static void Need(FishPawn f, List<Pawn> divers, int now, int kind, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.needs == null) continue;
                Need n = kind == 1 ? (Need)p.needs.rest : (Need)p.needs.joy;
                if (n == null) continue;
                float add = SodaJoy;
                n.CurLevel = Mathf.Min(n.MaxLevel, n.CurLevel + add);
                Served(p, kind, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the blobfish: something learnt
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

        // ---- the magpie wrasse: a bright thing dropped at their feet
        static void Gift(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                silver.stackCount = Rand.RangeInclusive(MagpieMin, MagpieMax);
                GenPlace.TryPlaceThing(silver, p.Position, p.Map, ThingPlaceMode.Near);
                Served(p, kind, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*redeemed*", Coin, 3f);
                Told(ref told, "Between the shelves of the drowned pawnshop came a wrasse pied black and white, a blue-green sheen on its back like a magpie's, with something bright in its lips; and it swam once round " + p.LabelShort + " and dropped it at their feet, as if redeeming a pledge, and went back for another. A magpie wrasse. It was money.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the nurse shark: the worst wound eased
        static void Tend(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                Hediff_Injury worst = null;
                List<Hediff> hs = p.health.hediffSet.hediffs;
                for (int k = 0; k < hs.Count; k++)
                {
                    Hediff_Injury inj = hs[k] as Hediff_Injury;
                    if (inj == null || inj.IsPermanent()) continue;
                    if (worst == null || inj.Severity > worst.Severity) worst = inj;
                }
                if (worst == null) continue;
                worst.Heal(NurseHeal);
                Served(p, kind, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*there, there*", Ward, 3f);
                Told(ref told, "Down the drowned wards of the cottage hospital, going from bed to bed and looking at each chart, came a tawny, slow, gentle shark; and when it came to " + p.LabelShort + " it stopped, and lay down close beside them on the floor the way a nurse sits on the edge of a bed, and stayed there a while, and the wound that hurt worst eased. A nurse shark. It went on to the next bed.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
