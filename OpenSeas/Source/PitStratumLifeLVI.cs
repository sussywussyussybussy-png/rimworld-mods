// THE STRATUM'S NEW LIFE, LVI (sea-life variety round, 14 Dec). A fifth creature by day for four more places that had
// only eight, the drowned cinema, the drowned toyshop, the drowned bakery and the drowned photographer's studio, each with
// a use of its own to a diver, the same way as LI to LV (PitStratumLifeLI.cs ... PitStratumLifeLV.cs). Every 250 ticks
// on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE MATINEE FLASHLIGHT FISH (the drowned cinema, by day): a deep little fish of velvet black with a great bean of
//    cold light under each eye and a black lid it blinks down over it, as flashlight fish do; when a diver comes within
//    five cells it turns to the screen and blinks its lights at it like a projector's shutter, and the stuck reel runs
//    again, and the diver sits down and watches it to the end (joy +FlashJoy), "*flicker*". Once a quarter of a day to
//    each diver. The first time, a message.
//  - THE CLOCKWORK SEAHORSE (the drowned toyshop, by day): a seahorse of painted tin, red and gold and riveted, a wind-up
//    key turning slowly in its back; when a diver comes within five cells it runs down in front of them, and they open
//    it up to wind it, and see how it is made, and learn something about making (Crafting, SeahorseXp), "*tick tick*".
//    Once a quarter of a day to each diver. The first time, a message.
//  - THE CRUMB BLENNY (the drowned bakery, by day): a blunt golden-brown blenny speckled like a crust and dusted with
//    flour, feathery tufts over its eyes; when a diver comes within five cells it leads them to an oven where a loaf is
//    done, for once, and has stopped rising ("MealSimple" x BlennyMeals), "*fresh*". Once a quarter of a day to each
//    diver. The first time, a message.
//  - THE DAGUERREOTYPE HATCHETFISH (the drowned photographer's studio, by day): a thin deep hatchet of a fish, its sides a
//    mirror toned sepia like an old silver plate; when a diver comes within five cells it holds quite still in front of
//    the velvet chair for its portrait, as long as it takes, and the diver, drawing it, learns to see (Artistic,
//    HatchetXp), "*hold still*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241564 (81241565 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLVI
    {
        public const string Flash = "Fish_Pit_MatineeFlashlightfish", Seahorse = "Fish_Pit_ClockworkSeahorse", Blenny = "Fish_Pit_CrumbBlenny", Hatchet = "Fish_Pit_DaguerreHatchetfish";
        public const float Reach = 5f, FlashJoy = 0.15f, SeahorseXp = 200f, HatchetXp = 220f;
        public const int BlennyMeals = 1, PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool flashTold, seahorseTold, blennyTold, hatchetTold;
        static Map last;

        static readonly Color Lamp = new Color(0.75f, 0.95f, 1f), Brass = new Color(0.95f, 0.75f, 0.3f), Crust = new Color(0.9f, 0.7f, 0.4f), Sepia = new Color(0.85f, 0.75f, 0.6f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); flashTold = seahorseTold = blennyTold = hatchetTold = false; last = map; }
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
                    if (d == Flash) Cheered(f, divers, now);
                    else if (d == Seahorse) Taught(f, divers, now, 2, SkillDefOf.Crafting, SeahorseXp, "*tick tick*", Brass, ref seahorseTold, "A seahorse of painted tin, red and gold and riveted down its rings, came bobbing along the shelves of the drowned toyshop with the key in its back turning slower and slower, and ran down in front of {0} and hung there. {0} opened the little hatch in its side to wind it and saw how it was all put together, every wheel and spring, and closed it up and wound it and let it go; they know a good deal more about making things than they did.");
                    else if (d == Blenny) Gave(f, divers, now, 3, "MealSimple", BlennyMeals, "*fresh*", Crust, ref blennyTold, "A blunt little golden-brown blenny, speckled like a crust and dusted all over with flour, nosed at {0} and led them through the drowned bakery to one of the brick ovens, and in it, for once, was a loaf that had stopped rising and was done, brown and hot under the water. {0} took it out on the long paddle.");
                    else if (d == Hatchet) Taught(f, divers, now, 4, SkillDefOf.Artistic, HatchetXp, "*hold still*", Sepia, ref hatchetTold, "In the drowned photographer's studio a thin silver hatchetfish, its sides toned sepia like an old plate, came and held itself quite still in front of the velvet chair and the potted palm, looking up with its tube eyes, for as long as it took; and {0}, who had nothing but a slate, drew its portrait instead, and learned in doing it how to look at a thing.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LVI (" + d + "): " + e, 81241564); }
            }
        }

        static bool Mine(string d) { return d == Flash || d == Seahorse || d == Blenny || d == Hatchet; }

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

        // ---- the seahorse and the hatchetfish: something learnt from it by a diver nearby
        static void Taught(FishPawn f, List<Pawn> divers, int now, int kind, SkillDef sk, float xp, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count && sk != null; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || p.skills == null || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                SkillRecord rec = p.skills.GetSkill(sk);
                if (rec == null || rec.TotallyDisabled) continue;
                p.skills.Learn(sk, xp, true);
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the flashlight fish: a diver nearby cheered by a reel
        static void Cheered(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || p.needs == null || p.needs.joy == null || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter)) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + FlashJoy);
                Acted(f, p, 1, now, "*flicker*", Lamp);
                Told(ref flashTold, string.Format("In the drowned cinema a little velvet-black fish with a great bean of cold light under each eye swam up between the seats to {0} and turned to the screen, and blinked its lights at it, shutter, open, shutter, open; and the old reel on the screen, that had stuck, began to run again in its light. {0} sat down in a soft wet seat and watched it to the end.", p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the blenny: something left at its feet for a diver nearby
        static void Gave(FishPawn f, List<Pawn> divers, int now, int kind, string what, int count, string mote, Color col, ref bool told, string text)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(what);
            for (int i = 0; i < divers.Count && def != null; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                Thing t = ThingMaker.MakeThing(def);
                t.stackCount = count;
                GenPlace.TryPlaceThing(t, f.Position, f.Map, ThingPlaceMode.Near);
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
