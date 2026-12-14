// THE STRATUM'S NEW LIFE, LXX (sea-life variety round, 14 Dec). After LXIX, 16 natural places still had only four
// creatures by night. The fifth layer's four natural places, the dark, the curtain, the brine lake and the sponges, each
// get a fifth, with a use of its own to a diver, the same way as LI to LXIX. They are in the night lists (PitBiomes.cs),
// so each is only about at night. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
// 12 natural places are left with four.
//
//  - THE SNIPE EEL (the dark, by night): a bronze eel as thin as a bootlace and as long as a rope, whose two jaws curve
//    apart at the tips like a snipe's bill, that threads itself through the tear in a diver's worn clothes (the most
//    worn piece under TornBelow of its hit points) and draws it shut (+Mend of its hit points), "*a stitch*". Once a day
//    to each diver. The first time, a message.
//  - THE RIBBONFISH (the curtain, by night): a long silver ribbon of a fish with a crimson fin the whole length of its
//    back and a crest of red rays streaming off its head, that comes to a bored diver (recreation under JoyBelow) and
//    dances for them, standing on its tail and rippling its fin in the violet light (recreation +Show), "*a dance*".
//    Once a quarter of a day to each diver. The first time, a message.
//  - THE METHANE ICE WORM (the brine lake, by night): a fat pink bristle worm in rings, with golden bristles on its paddle
//    feet, that lives in burrows in the methane ice on the lake's shore and pushes a lump of it out of its burrow at a
//    diver; the ice fizzes and leaves a fuel that keeps (Chemfuel FuelMin-FuelMax), "*methane ice*". Once a day to each
//    diver. The first time, a message.
//  - THE GLASS LIZARDFISH (the sponges, by night): a long pale glassy lizardfish with tan saddles and a lizard's head
//    full of needle teeth, propped up on its pelvic fins on top of a glass sponge, so still it seems not to breathe, that
//    strikes faster than can be seen; a diver who stands and watches it learns to hold as still and loose as quick
//    (Shooting +Steady xp), "*steady*". Once a day to each diver. The first time, a message. (It was a second tripodfish
//    until redraw 589; the hollow moon has its own.)
//
// ErrorOnce 81241707 (81241708 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXX
    {
        public const string Snipe = "Fish_Pit_SnipeEel", Ribbon = "Fish_Pit_Ribbonfish", Worm = "Fish_Pit_IceWorm", Lizard = "Fish_Pit_Lizardfish";
        public const float Reach = 5f, TornBelow = 0.8f, Mend = 0.25f, JoyBelow = 0.5f, Show = 0.15f, Steady = 250f;
        public const int FuelMin = 4, FuelMax = 8;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool snipeTold, ribbonTold, wormTold, lizardTold;
        static Map last;

        static readonly Color Bronze = new Color(0.85f, 0.65f, 0.4f), Crimson = new Color(1f, 0.35f, 0.4f), Pink = new Color(1f, 0.65f, 0.7f), Pale = new Color(0.9f, 0.9f, 0.85f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); snipeTold = ribbonTold = wormTold = lizardTold = false; last = map; }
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
                    if (d == Snipe) Stitch(f, divers, now, 1);
                    else if (d == Ribbon) Dance(f, divers, now, 2);
                    else if (d == Worm) Ice(f, divers, now, 3);
                    else if (d == Lizard) Still(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXX (" + d + "): " + e, 81241707); }
            }
        }

        static bool Mine(string d) { return d == Snipe || d == Ribbon || d == Worm || d == Lizard; }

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

        static Pawn Near(FishPawn f, List<Pawn> divers, int kind, int now, int within, Predicate<Pawn> wants)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (Diver(p) && p.Position.InHorDistOf(f.Position, Reach) && !Recently(p, kind, now, within) && (wants == null || wants(p))) return p;
            }
            return null;
        }

                // ---- the snipe eel: a stitch
        static Apparel Worn(Pawn p)
        {
            if (p.apparel == null) return null;
            Apparel worst = null; float least = TornBelow;
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++)
            {
                Apparel a = worn[i];
                if (a == null || !a.def.useHitPoints || a.MaxHitPoints <= 0) continue;
                float frac = (float)a.HitPoints / a.MaxHitPoints;
                if (frac < least) { least = frac; worst = a; }
            }
            return worst;
        }

        static void Stitch(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return Worn(q) != null; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Apparel a = Worn(p);
            a.HitPoints = Mathf.Min(a.MaxHitPoints, a.HitPoints + Mathf.CeilToInt(a.MaxHitPoints * Mend));
            Acted(f, p, kind, now, "*a stitch*", Bronze);
            Told(ref snipeTold, "A bronze eel as thin as a bootlace and as long as a rope came out of the dark, its two jaws curving apart at the tips like a snipe's bill, and threaded itself in and out of the tear in " + p.LabelShort + "'s " + a.def.label + ", and in and out, and drew it shut, and went on into the dark trailing its thread of a tail.", p);
        }

        // ---- the ribbonfish: a dance
        static void Dance(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { return q.needs != null && q.needs.joy != null && q.needs.joy.CurLevel < JoyBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + Show);
            Acted(f, p, kind, now, "*a dance*", Crimson);
            Told(ref ribbonTold, "A long silver ribbon of a fish came down through the violet light of the curtain to " + p.LabelShort + ", a crimson fin rippling the whole length of its back and a crest of red rays streaming off its head, and stood itself up on its tail in front of them and danced: a slow wave running down it, and back, and down, the crest swaying, for as long as they cared to watch.", p);
        }

        // ---- the methane ice worm: methane ice
        static void Ice(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, null);
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Thing t = ThingMaker.MakeThing(ThingDefOf.Chemfuel);
            t.stackCount = Rand.RangeInclusive(FuelMin, FuelMax);
            GenPlace.TryPlaceThing(t, p.Position, p.Map, ThingPlaceMode.Near);
            Acted(f, p, kind, now, "*methane ice*", Pink);
            Told(ref wormTold, "A fat pink bristle worm put its head out of a burrow in the white ice on the brine lake's shore, and pushed out of it, ring after ring, a lump of the ice at " + p.LabelShort + "'s feet, and went back in. The ice fizzed and smoked in the water and was gone, and what it left behind was a fuel, oily, that kept.", p);
        }

        // ---- the glass lizardfish: steady
        static void Still(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.skills != null && q.skills.GetSkill(SkillDefOf.Shooting) != null && !q.skills.GetSkill(SkillDefOf.Shooting).TotallyDisabled; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.skills.Learn(SkillDefOf.Shooting, Steady, true);
            Acted(f, p, kind, now, "*steady*", Pale);
            Told(ref lizardTold, "On top of a glass sponge a long pale lizardfish lay propped up on its fins, its lizard's head lifted, so still it did not seem to breathe. " + p.LabelShort + " stood and watched it a long while, and found they had gone as still as it, their breath slow, their hands quite steady; and then a shrimp went by and the lizardfish had it, quicker than they could see, and was lying still again as if it had never moved.", p);
        }
    }
}
