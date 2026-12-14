// THE STRATUM'S NEW LIFE, XXIII (sea-life variety round, 13 Dec). One creature more by day for four places that had
// three by day (see PitStratumLife.cs, II to XXII, for the first eighty-eight), each with a use of its own to a diver.
// Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE WHALE LOUSE (the leviathan's road, by day): a flat pale amphipod as big as a hand, its legs ending in hooks,
//    that rides whatever made the road and drops off along it. A diver within five cells sees the old scars it lived in
//    and how they healed round it (Medicine +LouseXp), "*a whale's scars*". Once a quarter of a day to each diver. The
//    first time, a message.
//  - THE FLYING FISH (the drowned sky, by day): a slim blue-backed silver fish that spreads great clear wing-fins and
//    glides over the white floor like a swallow. A diver within five cells watches it fly (joy +FlyerJoy), "*it flew*".
//    Once a quarter of a day to each diver. The first time, a message.
//  - THE HEART URCHIN (the beating heart, by day): a sea potato, heart-shaped, furred rose-brown, that burrows in the
//    warm red floor and pulses when the layer does. A diver within five cells feels it beat in time
//    (OS_PitThought_HeartUrchin, +3, a day), "*it beats too*". Once a day to each diver. The first time, a message.
//  - THE STONEFISH (the drowned hall, by day): a lump of grey-green stone with warts and weed on it at the feet of the
//    statues, a frowning mouth, venom along its back; it is the best-made statue in the hall. A diver within five cells
//    sees it blink (Artistic +StoneXp), "*a statue blinked*". Once a quarter of a day to each diver. The first time, a
//    message.
//
// ErrorOnce 81241255 (81241256 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXIII
    {
        public const string Louse = "Fish_Pit_WhaleLouse", Flyer = "Fish_Pit_FlyingFish", Urchin = "Fish_Pit_HeartUrchin", Stone = "Fish_Pit_Stonefish";
        public const string UrchinThought = "OS_PitThought_HeartUrchin";
        public const float Reach = 5f, FlyerJoy = 0.12f, LouseXp = 150f, StoneXp = 150f;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool louseTold, flyerTold, urchinTold, stoneTold;
        static Map last;

        static readonly Color Bone = new Color(0.95f, 0.9f, 0.82f), Sky = new Color(0.7f, 0.85f, 1f), Rose = new Color(1f, 0.6f, 0.6f), Moss = new Color(0.7f, 0.8f, 0.6f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); louseTold = flyerTold = urchinTold = stoneTold = false; last = map; }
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
                    if (d == Louse) Taught(f, divers, now, 2, SkillDefOf.Medicine, LouseXp, "*a whale's scars*", Bone, ref louseTold, "A pale flat thing as big as a hand let go of nothing on the leviathan's road by {0} and dropped: a whale louse, all hooked legs, the kind that ride the great whales in the scars and creases of their skin, and this one had ridden whatever wore the road. On its hooks were flakes of an old hide, scarred, and {0} could see how the scars had healed round where it held on. {0} has been thinking about that hide since, and about wounds.");
                    else if (d == Stone) Taught(f, divers, now, 3, SkillDefOf.Artistic, StoneXp, "*a statue blinked*", Moss, ref stoneTold, "At the feet of one of the drowned hall's statues {0} took a lump of weedy grey-green stone for a piece of its plinth, warted and frowning, until it blinked. A stonefish. Its back is lined with spines that kill. It is the best-made statue in the hall, and {0} has been trying since to work out how it is done: where the stone ends and the fish begins.");
                    else if (d == Flyer) Fly(f, divers, now);
                    else Beat(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXIII (" + d + "): " + e, 81241255); }
            }
        }

        static bool Mine(string d) { return d == Louse || d == Flyer || d == Urchin || d == Stone; }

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

        // ---- the whale louse, the stonefish: something learnt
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

        // ---- the flying fish: it flew
        static void Fly(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + FlyerJoy);
                Served(p, 1, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*it flew*", Sky, 3f);
                Told(ref flyerTold, "A slim blue-backed fish came up off the drowned sky's white floor by " + p.LabelShort + " and spread two great clear fins like a swallow's wings, and flew: not swam, flew, a long glide low over the cloud of the floor with its tail flicking, the way they go over the waves up top, and dropped, and came up and flew again. A flying fish, in the one place under the sea there is a sky for it.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the heart urchin: it beats too
        static void Beat(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(UrchinThought);
            if (t == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*it beats too*", Rose, 3f);
                Told(ref urchinTold, p.LabelShort + " picked a heart urchin out of the beating heart's warm red floor: a sea potato, furred rose-brown, shaped like a heart on a card, with a flower of petals down its back. And as the whole layer swelled and settled round them it swelled and settled in " + p.LabelShort + "'s palm, in time. " + p.LabelShort + " held it until they could feel their own heart doing the same, and put it back.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
