// THE STRATUM'S NEW LIFE, XIII (sea-life variety round, 13 Dec). Four more places of the ninth layer get a fourth
// creature, each with a use of its own to a diver (see PitStratumLife.cs, II to XII, for the first forty-eight). Every
// 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE PINFISH (the drowned bowling alley, by day): pinfish, silver striped blue and yellow, that stand on their tails
//    in a triangle at the ends of the lanes where the pins should be, and scatter when anything rolls at them, and come
//    back and stand up again. A diver within five cells bowls at them and has the best game of their life (recreation
//    +PinJoy), "*STRIKE!*". Once a quarter of a day to each diver. The first time, a message.
//  - THE THIMBLE HERMIT (the lost property office, at night): a hermit crab living in a silver thimble off the shelves,
//    that goes through the lost property in the dark and now and then brings a diver something out of it (a few silver,
//    a gold ring or a jade button, at their feet), "*found!*". Once half a day to each diver; the crab rests an hour
//    after. The first time, a message.
//  - THE PERFORMING WALRUS (the drowned menagerie, by day): a walrus calf that does its whole act, the ball on the nose,
//    the clap, the bow, for anyone who stops. A diver within five cells who watches learns how a trained beast is
//    handled (Animals +WalrusXp), "*a trick*". Once a quarter of a day to each diver. The first time, a message.
//  - THE WINDOW LOBSTER (the drowned department store, at night): a blue lobster that poses in the store's display
//    windows among the mannequins, claws out, as if it were the thing for sale. A diver within five cells goes window
//    shopping a while and is the better for it (OS_PitThought_WindowShopping, +3, half a day), "*in the window*". Once
//    a day to each diver. The first time, a message.
//
// ErrorOnce 81241208 (81241209 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXIII
    {
        public const string Pin = "Fish_Pit_Pinfish", Hermit = "Fish_Pit_ThimbleHermit", Walrus = "Fish_Pit_PerformingWalrus", Lobster = "Fish_Pit_WindowLobster";
        public const string WindowThought = "OS_PitThought_WindowShopping";
        public const float Reach = 5f, PinJoy = 0.1f, WalrusXp = 200f;
        public const int PerQuarter = 15000, PerHalf = 30000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool pinTold, hermitTold, walrusTold, lobsterTold;
        static Map last;

        static readonly Color Strike = new Color(1f, 0.9f, 0.4f), Found = new Color(0.85f, 0.88f, 0.95f), Trick = new Color(1f, 0.75f, 0.6f), Window = new Color(0.5f, 0.7f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); pinTold = hermitTold = walrusTold = lobsterTold = false; last = map; }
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
                    if (d == Pin) Bowled(f, divers, now);
                    else if (d == Hermit) Bring(f, divers, now);
                    else if (d == Walrus) Trickery(f, divers, now);
                    else Shopping(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XIII (" + d + "): " + e, 81241208); }
            }
        }

        static bool Mine(string d) { return d == Pin || d == Hermit || d == Walrus || d == Lobster; }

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

        // ---- the pinfish: the best game of their life
        static void Bowled(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null || p.needs.joy.CurLevel > 0.95f) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + PinJoy);
                Served(p, 1, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*STRIKE!*", Strike, 3f);
                Told(ref pinTold, "At the end of a lane in the drowned bowling alley ten pinfish, silver and striped blue and yellow, were standing on their tails in a triangle where the pins should be. " + p.LabelShort + " rolled a ball from the rack down the lane at them, and they scattered every way, and came back, and stood up again in their places, waiting. " + p.LabelShort + " bowled for an hour, and never once missed.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the thimble hermit: something out of the lost property, at their feet
        static void Bring(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 2, now, PerHalf)) continue;
                if (!Rand.Chance(0.25f)) break;
                float r = Rand.Value;
                ThingDef def = r < 0.6f ? ThingDefOf.Silver : r < 0.8f ? ThingDefOf.Gold : DefDatabase<ThingDef>.GetNamedSilentFail("Jade");
                if (def == null) def = ThingDefOf.Silver;
                Thing t = ThingMaker.MakeThing(def);
                t.stackCount = def == ThingDefOf.Silver ? 6 : 1;
                GenPlace.TryPlaceThing(t, p.Position, p.Map, ThingPlaceMode.Near);
                Served(p, 2, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*found!*", Found, 3f);
                Told(ref hermitTold, "A hermit crab living in a silver thimble came down off the lost property shelves in the dark, red legs out of the open end, dragging something with its big claw, and left it at " + p.LabelShort + "'s feet with its brown paper tag still tied on. It looked up at them a moment, as if waiting for them to sign for it, and went back up the shelves.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the performing walrus: how a trained beast is handled, watched
        static void Trickery(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 3, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(SkillDefOf.Animals);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(WalrusXp, true);
                Served(p, 3, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*a trick*", Trick, 3f);
                Told(ref walrusTold, "Out of its open cage in the drowned menagerie a walrus calf came flopping, wrinkled and whiskered, with a striped ball, and did its whole act for " + p.LabelShort + ": the ball on its nose, the clap of its flippers, the roll over, the bow, and looked up for the fish. There was no fish. It did the act again anyway. " + p.LabelShort + " has been thinking since about how it was taught.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the window lobster: window shopping
        static void Shopping(FishPawn f, List<Pawn> divers, int now)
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
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*in the window*", Window, 3f);
                Told(ref lobsterTold, "In one of the department store's display windows, among the mannequins in their drowned coats, a lobster the blue of the store's best silk was posing on a plinth with its claws held out, quite still, as if it were the thing for sale. " + p.LabelShort + " stood a long while looking in at it, and at everything else in the window, the way people used to on a Saturday.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
