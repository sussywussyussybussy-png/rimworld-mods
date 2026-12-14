// THE STRATUM'S NEW LIFE, XXXIV (sea-life variety round, 14 Dec). One creature more by day for four places that had
// three by day (see PitStratumLife.cs, II to XXXIII, for the first hundred and thirty-two), each with a use of its own
// to a diver. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE BANNERFISH (the drowned town hall, by day): a deep disc of a fish banded black and white, its first dorsal spine
//    drawn out into a long white banner, that leads processions round the council chamber. A diver within five cells
//    falls in behind it and learns how a crowd is led (Social +BannerXp), "*hear ye*". Once a quarter of a day to each
//    diver. The first time, a message.
//  - THE POTTER'S ANGELFISH (the drowned pottery, by day): a little rounded angelfish fired orange and crazed all over
//    with fine blue lines like a glaze, that noses along the shelves of pots. A diver within five cells, looking from
//    it to the glazes, sees how the colour runs in the kiln (Crafting +PotterXp), "*crazed*". Once a quarter of a day to
//    each diver. The first time, a message.
//  - THE BLACKSMITH (the drowned smithy, by day): a sooty slate-black damselfish spotted with black like scale off hot
//    iron, with an ember-orange eye, that taps along the anvil. A diver within five cells with a weapon or a worn thing
//    that is damaged has it tapped true: the most worn of them gets back SmithMend of its hit points, "*tink tink*".
//    Once a quarter of a day to each diver. The first time, a message.
//  - THE BARRELFISH (the drowned brewery, by day): a stout dark brown perch banded paler like a cask's staves, that
//    lives in the empty barrels. A diver within five cells sits down by it on a cask for a moment, as if it were the end
//    of a long day (rest +BarrelRest), "*glug*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241332 (81241333 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXXIV
    {
        public const string Banner = "Fish_Pit_Bannerfish", Potter = "Fish_Pit_PotterAngel", Smith = "Fish_Pit_Blacksmith", Barrel = "Fish_Pit_Barrelfish";
        public const float Reach = 5f, BannerXp = 150f, PotterXp = 150f, SmithMend = 0.15f, BarrelRest = 0.12f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool bannerTold, potterTold, smithTold, barrelTold;
        static Map last;

        static readonly Color Herald = new Color(1f, 0.95f, 0.6f), Glaze = new Color(0.5f, 0.7f, 1f), Ember = new Color(1f, 0.6f, 0.25f), Cask = new Color(0.85f, 0.7f, 0.5f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); bannerTold = potterTold = smithTold = barrelTold = false; last = map; }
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
                    if (d == Banner) Taught(f, divers, now, 2, SkillDefOf.Social, BannerXp, "*hear ye*", Herald, ref bannerTold, "Round the horseshoe of benches in the drowned council chamber, slowly, as if at the head of a procession, came a fish banded black and white with one long white banner streaming back off its fin; and {0} found they had fallen in behind it without meaning to, and understood, a little, how a crowd is led. A bannerfish. It went twice round and out on to the balcony.");
                    else if (d == Potter) Taught(f, divers, now, 3, SkillDefOf.Crafting, PotterXp, "*crazed*", Glaze, ref potterTold, "Along the shelves of the drowned pottery, nosing between the glazed pots, came a little round angelfish fired orange and crazed all over with fine blue lines exactly like the glaze on the jugs; and {0}, looking from it to them and back, saw how the colour runs and crackles in the kiln. A potter's angelfish. It went into a jug and did not come out.");
                    else if (d == Smith) Mend(f, divers, now, 4, ref smithTold);
                    else if (d == Barrel) Need(f, divers, now, 5, BarrelRest, "*glug*", Cask, ref barrelTold, "Out of an empty cask in the drowned brewery's cellar came a stout brown fish banded paler like the cask's own staves, and sat on the floor beside it; and {0} sat down on the next cask along, as if it were the end of a long day, and for a minute neither of them did anything at all. A barrelfish. They got up rested.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXIV (" + d + "): " + e, 81241332); }
            }
        }

        static bool Mine(string d) { return d == Banner || d == Potter || d == Smith || d == Barrel; }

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

        static void Acted(FishPawn f, Pawn p, int kind, int now, string mote, Color col)
        {
            Served(p, kind, now);
            rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
            MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
        }

        // ---- the barrelfish: rest
        static void Need(FishPawn f, List<Pawn> divers, int now, int kind, float add, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.needs == null || p.needs.rest == null) continue;
                Need n = p.needs.rest;
                n.CurLevel = Mathf.Min(n.MaxLevel, n.CurLevel + add);
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the bannerfish and the potter's angelfish: something learnt
        static void Taught(FishPawn f, List<Pawn> divers, int now, int kind, SkillDef skill, float xp, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(skill);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(xp, true);
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the blacksmith: the most worn weapon or worn thing tapped true
        static void Mend(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                Thing worst = null; float wf = 1f;
                List<Thing> gear = new List<Thing>();
                if (p.equipment != null && p.equipment.Primary != null) gear.Add(p.equipment.Primary);
                if (p.apparel != null) gear.AddRange(p.apparel.WornApparel.ConvertAll(delegate(Apparel a) { return (Thing)a; }));
                for (int k = 0; k < gear.Count; k++)
                {
                    Thing t = gear[k];
                    if (t == null || !t.def.useHitPoints || t.MaxHitPoints <= 0) continue;
                    float fr = (float)t.HitPoints / t.MaxHitPoints;
                    if (fr < wf) { wf = fr; worst = t; }
                }
                if (worst == null) continue;
                worst.HitPoints = Mathf.Min(worst.MaxHitPoints, worst.HitPoints + Mathf.Max(1, Mathf.RoundToInt(worst.MaxHitPoints * SmithMend)));
                Acted(f, p, kind, now, "*tink tink*", Ember);
                Told(ref told, "Along the anvil of the drowned smithy, tapping at it with its snout as if it had a hammer, came a sooty black fish spotted with black like scale off hot iron, with an ember of an eye; and it found the worn place on " + p.LabelShort + "'s " + worst.LabelNoCount + " and tapped at that instead, tink, tink, until it was true again. A blacksmith. It went back to the anvil.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
