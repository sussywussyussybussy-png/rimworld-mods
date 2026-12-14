// THE STRATUM'S NEW LIFE, XXX (sea-life variety round, 14 Dec). One creature more by night for four places that had
// three by night (see PitStratumLife.cs, II to XXIX, for the first hundred and sixteen), each with a use of its own to a
// diver. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE BUBBLE-EYE (the drowned bathhouse, by night): a fancy goldfish with no back fin, its eyes turned up to the
//    ceiling and under each a soft sac of water that wobbles as it swims. It bumps along the tiles of a plunge pool
//    looking at the steam, and a diver within five cells laughs at it (joy +BubbleJoy), "*bubbles*". Once a quarter of
//    a day to each diver. The first time, a message.
//  - THE PYJAMA SHARK (the drowned nursery, by night): a slim little catshark in long dark stripes like a child's
//    pyjamas, that curls up in an empty cot with its tail over its eyes. A diver within five cells is caught by the
//    yawning (rest +PyjamaRest), "*bedtime*". Once a quarter of a day to each diver. The first time, a message.
//  - THE SEAMOTH (the drowned planetarium, by night): a small flat armoured fish in brown and gold with a long snout
//    and two great wing fins, that spreads them under the dome just where the winged horse is drawn in the stars. A
//    diver within five cells sees it (OS_PitThought_Pegasus, +3, a day), "*Pegasus*". Once a day to each diver. The
//    first time, a message.
//  - THE BISCUIT STAR (the drowned bakery, by night): a thick five-sided sea star the colour of a biscuit, that creeps
//    into the bread ovens at night where it is still warm. A diver within five cells follows it to the last tray of the
//    night's baking, still good, and eats (food +StarFood), "*warm from the oven*". Once a quarter of a day to each
//    diver. The first time, a message.
//
// ErrorOnce 81241291 (81241292 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXX
    {
        public const string Bubble = "Fish_Pit_BubbleEye", Pyjama = "Fish_Pit_PyjamaShark", Moth = "Fish_Pit_Seamoth", Biscuit = "Fish_Pit_BiscuitStar";
        public const string PegasusThought = "OS_PitThought_Pegasus";
        public const float Reach = 5f, BubbleJoy = 0.12f, PyjamaRest = 0.12f, StarFood = 0.15f;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool bubbleTold, pyjamaTold, mothTold, biscuitTold;
        static Map last;

        static readonly Color Peach = new Color(1f, 0.8f, 0.7f), Lilac = new Color(0.8f, 0.75f, 1f), Starry = new Color(0.8f, 0.85f, 1f), Crust = new Color(1f, 0.8f, 0.5f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); bubbleTold = pyjamaTold = mothTold = biscuitTold = false; last = map; }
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
                    if (d == Bubble) Need(f, divers, now, 1, "*bubbles*", Peach, ref bubbleTold, "Along the edge of a plunge pool in the drowned bathhouse, at night, came a fat little goldfish with no fin on its back, red-gold and white, its eyes turned up to the steam on the ceiling and under each eye a great soft bag of water that wobbled as it went; it bumped into the tiles, and turned, and bumped into {0}, and went on looking at the ceiling. A bubble-eye. {0} could not stop laughing.");
                    else if (d == Pyjama) Need(f, divers, now, 2, "*bedtime*", Lilac, ref pyjamaTold, "In one of the cots in the drowned nursery, at night, a little shark in long dark stripes had curled itself up on the mattress like a child in pyjamas, and as {0} looked in it put its tail over its eyes. A pyjama shark. {0} yawned, and found they could not stop yawning, and had to sit down on the floor beside the cot a while.");
                    else if (d == Biscuit) Need(f, divers, now, 3, "*warm from the oven*", Crust, ref biscuitTold, "A sea star the colour of a biscuit, thick and five-sided with a crust of pale plates round its edge, crept along the floor of the drowned bakery at night into the mouth of a bread oven where the brick was still warm; and {0}, putting a lamp in after it, found the last tray of the night's baking pushed to the back and forgotten, still good. A biscuit star. {0} ate the lot.");
                    else Pegasus(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXX (" + d + "): " + e, 81241291); }
            }
        }

        static bool Mine(string d) { return d == Bubble || d == Pyjama || d == Moth || d == Biscuit; }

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

        // ---- the bubble-eye, the pyjama shark, the biscuit star: a need met (1 joy, 2 rest, 3 food)
        static void Need(FishPawn f, List<Pawn> divers, int now, int kind, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.needs == null) continue;
                Need n = kind == 1 ? (Need)p.needs.joy : kind == 2 ? (Need)p.needs.rest : (Need)p.needs.food;
                if (n == null) continue;
                float add = kind == 1 ? BubbleJoy : kind == 2 ? PyjamaRest : StarFood;
                n.CurLevel = Mathf.Min(n.MaxLevel, n.CurLevel + add);
                Served(p, kind, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the seamoth: Pegasus
        static void Pegasus(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(PegasusThought);
            if (t == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*Pegasus*", Starry, 3f);
                Told(ref mothTold, "Under the dome of the drowned planetarium at night, where the old projector still throws a few faint stars, a little flat fish in brown and gold armour with a snout like a horn rose up into the dark and spread two great wing fins, and hung there, just where the winged horse is drawn among the stars, so that for a moment the constellation had a body. A seamoth. " + p.LabelShort + " stood with their head back until it folded its wings and came down.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
