// THE STRATUM'S NEW LIFE, XVII (sea-life variety round, 13 Dec). One creature more by day for four places that had seven
// (see PitStratumLife.cs, II to XVI, for the first sixty-four), each with a use of its own to a diver. Every 250 ticks on
// a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE WEDDELL SEAL (the brinicle field, by day): a dappled grey seal from the breathing holes that sings under the ice,
//    long trills falling away into the dark. A diver within five cells hears it (OS_PitThought_WeddellTrill, +3, half a
//    day), "*a falling trill*". Once a day to each diver. The first time, a message.
//  - THE EAGLE RAY (the pearl beds, by day): a spotted eagle ray that digs clams out of the sand with its duck-bill snout,
//    blowing out the feeding pits. A diver within five cells watches how it hunts (Animals +RayXp), "*wingbeats in the
//    sand*". Once a quarter of a day to each diver. The first time, a message.
//  - THE ORANGE ROUGHY (the twilight shelf, by day): a deep red fish that may be a hundred and fifty years old, hanging
//    almost still in the cold, using no more of itself than it has to. A diver within five cells slows with it and rests
//    (rest +RoughyRest), "*slow, old, still*". Once a quarter of a day to each diver. The first time, a message.
//  - THE SPONGE CRAB (the sponge cathedral, by day): a hairy little crab that wears a lump of glass sponge over its back
//    like a hat, held on with its last legs. A diver within five cells laughs at it (recreation +HatJoy), "*wearing a
//    sponge*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241224 (81241225 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXVII
    {
        public const string Seal = "Fish_Pit_WeddellSeal", Ray = "Fish_Pit_EagleRay", Roughy = "Fish_Pit_OrangeRoughy", Crab = "Fish_Pit_SpongeCrab";
        public const string TrillThought = "OS_PitThought_WeddellTrill";
        public const float Reach = 5f, RayXp = 200f, RoughyRest = 0.1f, HatJoy = 0.1f;
        public const int PerQuarter = 15000, PerHalf = 30000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool sealTold, rayTold, roughyTold, crabTold;
        static Map last;

        static readonly Color Trill = new Color(0.75f, 0.85f, 1f), Wing = new Color(0.5f, 0.6f, 0.9f), Slow = new Color(1f, 0.55f, 0.35f), Hat = new Color(0.9f, 0.92f, 0.85f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); sealTold = rayTold = roughyTold = crabTold = false; last = map; }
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
                    if (d == Seal) Trilled(f, divers, now);
                    else if (d == Ray) Dug(f, divers, now);
                    else if (d == Roughy) Stilled(f, divers, now);
                    else Hatted(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XVII (" + d + "): " + e, 81241224); }
            }
        }

        static bool Mine(string d) { return d == Seal || d == Ray || d == Roughy || d == Crab; }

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

        // ---- the Weddell seal: a trill under the ice
        static void Trilled(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(TrillThought);
            if (t == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 1, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*a falling trill*", Trill, 3f);
                Told(ref sealTold, "A Weddell seal, dappled grey and silver, came down out of one of the breathing holes past " + p.LabelShort + " and hung under the ice and sang: long trills that started high and fell away and away into the dark like something dropped down a well, and then a chirp, and then the trill again. " + p.LabelShort + " felt it through their suit.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the eagle ray: how it digs
        static void Dug(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 2, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(SkillDefOf.Animals);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(RayXp, true);
                Served(p, 2, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*wingbeats in the sand*", Wing, 3f);
                Told(ref rayTold, "A spotted eagle ray, inky blue rung with white, came down on the open sand by the pearl beds near " + p.LabelShort + " and beat its wings on the bottom until the sand lifted off in a cloud, and put its duck-bill snout into the hole and came up crunching a clam. " + p.LabelShort + " watched it do it three times, and has worked out how it knows where to dig.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the orange roughy: slow, old, still
        static void Stilled(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 3, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.rest == null || p.needs.rest.CurLevel > 0.9f) continue;
                p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + RoughyRest);
                Served(p, 3, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*slow, old, still*", Slow, 3f);
                Told(ref roughyTold, "An orange roughy hung in the cold blue of the twilight shelf beside " + p.LabelShort + ", deep red, its great bony head all ridges, its eyes enormous, hardly moving a fin. Roughies grow so slowly that one this size may be a hundred and fifty years old, and they get there by doing nothing they do not have to. " + p.LabelShort + " hung there with it a while, doing the same, and came away rested.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the sponge crab: wearing a sponge
        static void Hatted(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null || p.needs.joy.CurLevel > 0.95f) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + HatJoy);
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*wearing a sponge*", Hat, 3f);
                Told(ref crabTold, "Between the pillars of the sponge cathedral a lump of glass sponge was walking: a sponge crab underneath it, small and hairy and brown, holding it on over its back with its last two legs like a man holding his hat on in the wind. When " + p.LabelShort + " came close it stopped and sat down and pulled the sponge down over itself and was a lump of sponge. " + p.LabelShort + " laughed so much their mask fogged.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
