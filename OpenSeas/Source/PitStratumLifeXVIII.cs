// THE STRATUM'S NEW LIFE, XVIII (sea-life variety round, 13 Dec). One creature more by night for four places that had
// seven (see PitStratumLife.cs, II to XVII, for the first sixty-eight), each with a use of its own to a diver. Every 250
// ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE BOBTAIL SQUID (the drowned garden, by night): a thumb-sized squid that hides from what hunts below it by
//    shining a soft blue light out of its belly, made by bacteria it keeps there and lets go every dawn. A diver within
//    five cells works out how (Intellectual +BobtailXp), "*a light to hide by*". Once a quarter of a day to each diver.
//    The first time, a message.
//  - THE BASKET STAR (the blazing reef, by night): coiled up in a fist by day, at night it climbs a coral head and opens
//    five arms forked into hundreds of tendrils, a net a yard across. A diver within five cells sees it open
//    (OS_PitThought_BasketStarNet, +3, half a day), "*a net of arms*". Once a day to each diver. The first time, a message.
//  - THE SCALLOPED HAMMERHEAD (the lava gardens, by night): the sharks that live in the boiling water over the vents,
//    sweeping the hammer back and forth over the sand to feel for what is buried. A diver within five cells learns
//    from the way it fixes on its prey (Shooting +HammerXp), "*sweeping the sand*". Once a quarter of a day to each
//    diver. The first time, a message.
//  - THE EUROPEAN LOBSTER (the ship graveyard, by night): blue-black and speckled, out of its hole in a hull at dark to
//    pick over the wrecks; what it has been turning over is a heap of old bolts and fittings, and it leaves them to a
//    diver within five cells (BoltsMin to BoltsMax steel at its feet), "*a heap of bolts*". Once a day to each diver.
//    The first time, a message.
//
// ErrorOnce 81241228 (81241229 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXVIII
    {
        public const string Bobtail = "Fish_Pit_BobtailSquid", Basket = "Fish_Pit_BasketStar", Hammer = "Fish_Pit_Hammerhead", Lobster = "Fish_Pit_WreckLobster";
        public const string NetThought = "OS_PitThought_BasketStarNet";
        public const float Reach = 5f, BobtailXp = 200f, HammerXp = 150f;
        public const int BoltsMin = 2, BoltsMax = 4;
        public const int PerQuarter = 15000, PerHalf = 30000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool bobtailTold, basketTold, hammerTold, lobsterTold;
        static Map last;

        static readonly Color Blue = new Color(0.55f, 0.75f, 1f), Net = new Color(0.95f, 0.75f, 0.5f), Sweep = new Color(0.8f, 0.78f, 0.7f), Bolts = new Color(0.6f, 0.65f, 0.85f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); bobtailTold = basketTold = hammerTold = lobsterTold = false; last = map; }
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
                    if (d == Bobtail) Hid(f, divers, now);
                    else if (d == Basket) Opened(f, divers, now);
                    else if (d == Hammer) Swept(f, divers, now);
                    else Picked(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XVIII (" + d + "): " + e, 81241228); }
            }
        }

        static bool Mine(string d) { return d == Bobtail || d == Basket || d == Hammer || d == Lobster; }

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

        // ---- the bobtail squid: a light to hide by
        static void Hid(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(SkillDefOf.Intellectual);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(BobtailXp, true);
                Served(p, 1, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*a light to hide by*", Blue, 3f);
                Told(ref bobtailTold, "A bobtail squid no bigger than a thumb came up out of the drowned garden's sand past " + p.LabelShort + ", round and pink and freckled, with two fins like ears, and from underneath it shone a soft blue light, just as bright as the light coming down from above, so that from below there was no squid at all. " + p.LabelShort + " has worked out that the light is not the squid's own: it keeps it in a pocket, a garden of glowing bacteria, and lets most of them go every dawn and grows them again by dark.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the basket star: a net of arms
        static void Opened(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(NetThought);
            if (t == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 2, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 2, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*a net of arms*", Net, 3f);
                Told(ref basketTold, "On top of a coral head by " + p.LabelShort + " what had been a tight brown knot all day began to open: five arms, and each arm forked, and forked again, and again, until there were hundreds of fine curling tips spread out in a net a yard across, held up into the current. A basket star, at its night's fishing. " + p.LabelShort + " watched a shrimp blunder into it and the tips close over it one after another, slowly, like fingers.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the scalloped hammerhead: sweeping the sand
        static void Swept(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 3, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(SkillDefOf.Shooting);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(HammerXp, true);
                Served(p, 3, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*sweeping the sand*", Sweep, 3f);
                Told(ref hammerTold, "A scalloped hammerhead came down out of the shimmer over the vents past " + p.LabelShort + ", bronze-grey, swinging its wide flat head from side to side a hand above the sand like a man with a mine detector, an eye at each end of it. Then it stopped swinging, all at once, and fixed, and came down on one spot, and came up with a ray. " + p.LabelShort + " has been thinking about the stillness just before, and how sure it was.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the European lobster: a heap of bolts
        static void Picked(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerDay)) continue;
                Thing steel = ThingMaker.MakeThing(ThingDefOf.Steel);
                steel.stackCount = Rand.RangeInclusive(BoltsMin, BoltsMax);
                if (!GenPlace.TryPlaceThing(steel, f.Position, f.Map, ThingPlaceMode.Near)) continue;
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*a heap of bolts*", Bolts, 3f);
                Told(ref lobsterTold, "A lobster came out of a hole in a hull in the ship graveyard as it got dark, blue-black and speckled cream, one claw a great blunt crusher and the other a cutter, and set about turning over a heap of something at the foot of the wreck. When " + p.LabelShort + " came close it backed off with its claws up and its feelers going, and left the heap: old bolts and fittings out of the wreck, picked clean. " + p.LabelShort + " took them.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
