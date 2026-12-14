// LAYER EIGHT'S NEW LIFE (sea-life variety round, 13 Dec: "some layers still have too little variety of sea life"). The
// eighth layer's seasons had three creatures a side each; four join it, one to each season, and each one does a thing
// of its own, a kindness the deep does a diver now and then. Every 250 ticks on a cesspit layer, from PitHunt. Kept
// while the layer is (not saved).
//
//  - THE SNAILFISH (the unbottom, by day). The deepest fish there is: pink and soft and half see-through, with a
//    tadpole's head and no scales, that lives where the weight of the water would crush anything with bones in it, and
//    moves through it slowly and unbothered. A tired diver within three cells who watches one a while rests: rest +12
//    hundredths ("a moment's calm"). Once every twenty seconds or so each, and once every forty seconds or so a diver.
//  - THE BASKING SHARK (the leviathan's road, at night). A shark as long as a boat that eats nothing bigger than shrimp
//    and swims the road the leviathan wore with its great mouth open. A diver within two cells catches hold of its fin
//    and is carried down the road a way (OS_PitSharkTow: moves faster for about forty seconds, "towed"). Once a minute
//    or so each. The first time, a message.
//  - THE CIRCLE PUFFER (the hollow moon, by day). A small white-spotted pufferfish that sculpts the hollow moon's dust
//    into great circles with ridges and furrows running out from the middle, for a mate, and they are the most perfect
//    things down there. A diver within three cells finds one and stops and looks: recreation +2 tenths, and a good memory
//    (OS_PitSandCircle, +4, a day), once a day a diver. The first time, a message.
//  - THE MOUTHBROODER (the black maw, by day). A small red cardinalfish that keeps its eggs in its mouth until they
//    hatch, as the maw keeps whatever is in it. A hungry diver within two cells (food under three tenths) who opens
//    their mouth at it is given a mouthful of its roe: food +3 tenths ("a mouthful of roe"). Once every forty seconds
//    or so each. The first time, a message.
//
// ErrorOnce 81241121 (81241122 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitLayerEightLife
    {
        public const string Snail = "Fish_Pit_Snailfish", Basker = "Fish_Pit_BaskingShark", Puffer = "Fish_Pit_CirclePuffer", Brooder = "Fish_Pit_Mouthbrooder";
        public const string TowDef = "OS_PitSharkTow", CircleMemory = "OS_PitSandCircle";
        public const float CalmReach = 3f, CalmRest = 0.12f, CalmBelow = 0.8f, TowReach = 2f, CircleReach = 3f, CircleJoy = 0.2f, FeedReach = 2f, FeedBelow = 0.3f, FeedFood = 0.3f;
        public const int CalmRestTicks = 1200, CalmPerDiver = 2500, TowRest = 3600, CircleRest = 900, CirclePerDiver = 60000, FeedRest = 2400;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> calmed = new Dictionary<int, int>();     // diver id -> tick a snailfish last calmed them
        static readonly Dictionary<int, int> circled = new Dictionary<int, int>();    // diver id -> tick they last found a sand circle
        static bool towTold, circleTold, feedTold;
        static Map last;

        static readonly Color Pink = new Color(1f, 0.8f, 0.85f), Grey = new Color(0.8f, 0.85f, 0.95f), Dust = new Color(0.95f, 0.92f, 0.85f), Roe = new Color(1f, 0.6f, 0.45f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); calmed.Clear(); circled.Clear(); towTold = circleTold = feedTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                string d = f.Fish.defName;
                if (d != Snail && d != Basker && d != Puffer && d != Brooder) continue;
                if (mine == null) mine = new List<FishPawn>();
                mine.Add(f);
            }
            if (mine == null) return;
            for (int i = 0; i < mine.Count; i++)
            {
                FishPawn f = mine[i];
                if (!f.Spawned || f.Dead || f.Downed || (f.stances != null && f.stances.stunner != null && f.stances.stunner.Stunned)) continue;
                string d = f.Fish.defName;
                try
                {
                    int at;
                    if (rest.TryGetValue(f.thingIDNumber, out at) && now < at) continue;
                    if (d == Snail) Calm(f, all, now);
                    else if (d == Basker) Tow(f, all, now);
                    else if (d == Puffer) Circle(f, all, now);
                    else Feed(f, all, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] layer eight's new life (" + d + "): " + e, 81241121); }
            }
        }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike;
        }

        static bool Fighting(Pawn p)
        {
            return p.CurJobDef == JobDefOf.AttackMelee || p.CurJobDef == JobDefOf.AttackStatic || p.CurJobDef == JobDefOf.Flee;
        }

        // ---- the snailfish: a tired diver watches it, and rests
        static void Calm(FishPawn s, IReadOnlyList<Pawn> all, int now)
        {
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (!Diver(p) || Fighting(p) || !p.Position.InHorDistOf(s.Position, CalmReach) || p.needs == null || p.needs.rest == null) continue;
                if (p.needs.rest.CurLevel >= CalmBelow) continue;
                int at;
                if (calmed.TryGetValue(p.thingIDNumber, out at) && now - at < CalmPerDiver) continue;
                calmed[p.thingIDNumber] = now;
                p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + CalmRest);
                rest[s.thingIDNumber] = now + CalmRestTicks + Rand.Range(-200, 200);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "a moment's calm", Pink, 2.5f);
                return;
            }
        }

        // ---- the basking shark: a diver catches its fin and is carried down the road
        static void Tow(FishPawn b, IReadOnlyList<Pawn> all, int now)
        {
            HediffDef tow = DefDatabase<HediffDef>.GetNamedSilentFail(TowDef);
            if (tow == null) return;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (!Diver(p) || Fighting(p) || !p.Position.InHorDistOf(b.Position, TowReach) || p.health == null) continue;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(tow);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(tow);
                rest[b.thingIDNumber] = now + TowRest + Rand.Range(-400, 400);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "towed", Grey, 2.5f);
                if (!towTold)
                {
                    towTold = true;
                    Messages.Message(p.LabelShort + " caught hold of a basking shark's fin on the leviathan's road and was carried along the trench a way, faster than anyone swims. It did not seem to notice. For a little while they move quickly.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
        }

        // ---- the circle puffer: a diver finds its sand circle, and stops, and looks
        static void Circle(FishPawn f, IReadOnlyList<Pawn> all, int now)
        {
            Pawn first = null;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (!Diver(p) || Fighting(p) || !p.Position.InHorDistOf(f.Position, CircleReach)) continue;
                int at;
                if (circled.TryGetValue(p.thingIDNumber, out at) && now - at < CirclePerDiver) continue;
                circled[p.thingIDNumber] = now;
                if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(CircleJoy, JoyKindDefOf.Meditative);
                ThoughtDef memory = DefDatabase<ThoughtDef>.GetNamedSilentFail(CircleMemory);
                if (memory != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(memory);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "a sand circle", Dust, 3f);
                if (first == null) first = p;
            }
            if (first == null) return;
            rest[f.thingIDNumber] = now + CircleRest;
            if (!circleTold)
            {
                circleTold = true;
                Messages.Message(first.LabelShort + " came over a rise in the hollow moon's dust and found a circle in it as wide as a room, ridged and furrowed out from the middle like a flower, perfect, and in the middle of it a small spotted pufferfish smoothing the sand with its fins. It makes them for a mate. They stopped and looked a long time.",
                    new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---- the mouthbrooder: a mouthful of its roe for a hungry diver
        static void Feed(FishPawn f, IReadOnlyList<Pawn> all, int now)
        {
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (!Diver(p) || Fighting(p) || !p.Position.InHorDistOf(f.Position, FeedReach) || p.needs == null || p.needs.food == null) continue;
                if (p.needs.food.CurLevelPercentage >= FeedBelow) continue;
                p.needs.food.CurLevel = Mathf.Min(p.needs.food.MaxLevel, p.needs.food.CurLevel + FeedFood * p.needs.food.MaxLevel);
                rest[f.thingIDNumber] = now + FeedRest + Rand.Range(-300, 300);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "a mouthful of roe", Roe, 2.5f);
                if (!feedTold)
                {
                    feedTold = true;
                    Messages.Message("A little red mouthbrooder in the black maw swam up to " + p.LabelShort + ", who had not eaten in too long, and spat a mouthful of its roe into their hand, as if it knew. It keeps its eggs in its mouth until they hatch. A hungry diver near one is fed.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
        }
    }
}
