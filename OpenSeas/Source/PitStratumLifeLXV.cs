// THE STRATUM'S NEW LIFE, LXV (sea-life variety round, 14 Dec). Four drowned places with only four creatures by night,
// the egg orchard, the drowned kitchen, the drowned library and the field of bells, each get a fifth by night, with a
// use of its own to a diver, the same way as LI to LXIV (PitStratumLifeLI.cs ... PitStratumLifeLXIV.cs). They are in
// the night lists (PitBiomes.cs), so each is only about at night. Every 250 ticks on a cesspit layer, from PitHunt.
// Kept while the layer is (not saved).
//
//  - THE EGG COWRIE (the egg orchard, by night): a cowrie snail, its glossy shell cream and speckled pink, its mantle
//    wrapped up over it holding one of the orchard's jelly eggs on its back; when a hungry diver (food under FoodBelow)
//    comes within five cells it offers them the egg, still warm from the brooding stoves, and they suck it down (food
//    need +EggFood), "*a warm egg*". Once a quarter of a day to each diver. The first time, a message.
//  - THE NIGHT-COOK GURNARD (the drowned kitchen, by night): a red gurnard with a white apron of a belly and a tall
//    white first dorsal like a chef's toque, that walks the night kitchen on three free finger-rays, tasting everything
//    with them; when a diver comes within five cells it walks them round the stoves tasting, and they learn what wants a
//    pinch more salt (Cooking, CookXp), "*a pinch more salt*". Once a quarter of a day to each diver. The first time, a
//    message.
//  - THE BOOKMARK PIPEFISH (the drowned library, by night): a long flat silk-red ribbon of a pipefish edged in gold, its
//    tail drawn out into a tassel; when a diver comes within five cells it lies along them like a bookmark in a book,
//    and for a while whatever they learn stays put (OS_PitKeptMyPlace: learning +0.2 for a quarter of a day), "*your
//    place, kept*". Once a quarter of a day to each diver. The first time, a message.
//  - THE BELL-AIR GOBY (the field of bells, by night): a little brass-gold goby that lives under the sunk diving bells
//    and carries a bubble of their trapped air in its mouth like a pearl; when a diver comes within five cells it gives
//    them the bubble at their faceplate, and they breathe easier for a while (OS_PitBellAir: Breathing +0.1 for a
//    quarter of a day), "*a breath*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241658 (81241659 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXV
    {
        public const string Cowrie = "Fish_Pit_EggCowrie", Gurnard = "Fish_Pit_NightCookGurnard", Pipefish = "Fish_Pit_BookmarkPipefish", Goby = "Fish_Pit_BellAirGoby";
        public const string PlaceHediff = "OS_PitKeptMyPlace", AirHediff = "OS_PitBellAir";
        public const float Reach = 5f, FoodBelow = 0.75f, EggFood = 0.15f, CookXp = 150f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool eggTold, cookTold, placeTold, airTold;
        static Map last;

        static readonly Color Egg = new Color(1f, 0.75f, 0.8f), Salt = new Color(0.95f, 0.95f, 0.9f), Silk = new Color(0.85f, 0.25f, 0.3f), Air = new Color(0.8f, 0.92f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); eggTold = cookTold = placeTold = airTold = false; last = map; }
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
                    if (d == Cowrie) WarmEgg(f, divers, now, 1);
                    else if (d == Gurnard) Tasting(f, divers, now, 2);
                    else if (d == Pipefish) Bookmark(f, divers, now, 3);
                    else if (d == Goby) Breath(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXV (" + d + "): " + e, 81241658); }
            }
        }

        static bool Mine(string d) { return d == Cowrie || d == Gurnard || d == Pipefish || d == Goby; }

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

        static Pawn Near(FishPawn f, List<Pawn> divers, int kind, int now, Predicate<Pawn> wants)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (Diver(p) && p.Position.InHorDistOf(f.Position, Reach) && !Recently(p, kind, now, PerQuarter) && (wants == null || wants(p))) return p;
            }
            return null;
        }

        // ---- the cowrie: a warm egg
        static void WarmEgg(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, delegate(Pawn q) { return q.needs != null && q.needs.food != null && q.needs.food.CurLevelPercentage < FoodBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.food.CurLevel = Mathf.Min(p.needs.food.MaxLevel, p.needs.food.CurLevel + EggFood * p.needs.food.MaxLevel);
            Acted(f, p, kind, now, "*a warm egg*", Egg);
            Told(ref eggTold, "In the dark of the egg orchard a cowrie snail, its shell as glossy as a china egg cup and speckled pink, came over the silt to " + p.LabelShort + " with one of the orchard's jelly eggs held up on its back in the folds of its mantle, and offered it. It was warm, from the brooding stoves. They sucked it down, the way the growers did on the night rounds, and are not so hungry.", p);
        }

        // ---- the gurnard: a pinch more salt
        static void Tasting(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, delegate(Pawn q) { return q.skills != null; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.skills.Learn(SkillDefOf.Cooking, CookXp, true);
            Acted(f, p, kind, now, "*a pinch more salt*", Salt);
            Told(ref cookTold, "A red gurnard in a white apron of a belly, a tall white fin standing up on its head like a chef's toque, came walking on its three finger-rays out of the dark of the drowned kitchen and took " + p.LabelShort + " round the night stoves with it, tasting every pot with its fingers as it went and stopping at the ones that wanted a pinch more salt. They know which ones now, and why.", p);
        }

        // ---- the pipefish: your place, kept
        static void Bookmark(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(PlaceHediff);
            Pawn p = hd != null ? Near(f, divers, kind, now, delegate(Pawn q) { return q.health.hediffSet.GetFirstHediffOfDef(hd) == null; }) : null;
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.health.AddHediff(hd);
            Acted(f, p, kind, now, "*your place, kept*", Silk);
            Told(ref placeTold, "Out from between two swollen books on a shelf of the drowned library slid a pipefish as flat and red as the silk ribbon sewn into a good book, with a little gold tassel for a tail, and it lay along " + p.LabelShort + "'s arm the way a bookmark lies in a book, keeping their place. For a while, whatever they learn will stay where they put it.", p);
        }

        // ---- the goby: a breath of the bells' air
        static void Breath(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(AirHediff);
            Pawn p = hd != null ? Near(f, divers, kind, now, delegate(Pawn q) { return q.health.hediffSet.GetFirstHediffOfDef(hd) == null; }) : null;
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.health.AddHediff(hd);
            Acted(f, p, kind, now, "*a breath*", Air);
            Told(ref airTold, "A little brass-gold goby came out from under one of the sunk diving bells in the field of bells with a silver bubble held in its mouth like a pearl, a bubble of the air that has been trapped in the bell since it went down, and gave it to " + p.LabelShort + " at their faceplate. They breathed it. It was old, and stale, and the best breath they have had in a long time.", p);
        }
    }
}
