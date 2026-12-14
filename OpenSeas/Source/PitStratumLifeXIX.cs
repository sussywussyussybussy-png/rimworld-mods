// THE STRATUM'S NEW LIFE, XIX (sea-life variety round, 13 Dec). One creature more by day for four places that had
// seven (see PitStratumLife.cs, II to XVIII, for the first seventy-two), each with a use of its own to a diver. Every
// 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE POLAR COD (the ice grotto, by day): small brown-and-silver cod that live in the cracks of the ice, shoals of
//    them packed into every crevice. A diver within five cells sees a crack full of them turn all at once, silver
//    (OS_PitThought_PolarCodShoal, +2, half a day), "*silver in the cracks*". Once a day to each diver. The first time, a
//    message.
//  - THE BONE-EATING WORM (the whale fall, by day): red feathery plumes growing out of the whale's bones, worms with no
//    mouth and no gut that send roots into the bone and dissolve it with acid. A diver within five cells works out how
//    (Medicine +BoneXp), "*red plumes in the bone*". Once a quarter of a day to each diver. The first time, a message.
//  - THE PETROLEUM FLY (the tar pits, by day): the one insect in the world that lives in crude oil, its larvae swimming
//    in the tar and eating what gets stuck in it, the flies walking about on the surface. A diver within five cells
//    watches one walk on the tar without sticking and laughs (recreation +FlyJoy), "*walking on the tar*". Once a quarter
//    of a day to each diver. The first time, a message.
//  - THE GIANT TUBEWORM (the sulphur springs, by day): white tubes taller than a man round the vents with blood-red
//    plumes out of the top, fed by the bacteria they keep inside them on the springs' sulphur. A diver within five cells
//    rests in the warmth of the vent among them (rest +TubeRest), "*warm and red*". Once a quarter of a day to each
//    diver. The first time, a message.
//
// ErrorOnce 81241234 (81241235 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXIX
    {
        public const string Cod = "Fish_Pit_PolarCod", Bone = "Fish_Pit_BoneFlower", Fly = "Fish_Pit_PetroleumFly", Tube = "Fish_Pit_GiantTubeworm";
        public const string ShoalThought = "OS_PitThought_PolarCodShoal";
        public const float Reach = 5f, BoneXp = 200f, FlyJoy = 0.08f, TubeRest = 0.08f;
        public const int PerQuarter = 15000, PerHalf = 30000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool codTold, boneTold, flyTold, tubeTold;
        static Map last;

        static readonly Color Silver = new Color(0.8f, 0.85f, 0.9f), Plume = new Color(1f, 0.35f, 0.4f), Oil = new Color(0.7f, 0.6f, 0.9f), Warm = new Color(1f, 0.6f, 0.45f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); codTold = boneTold = flyTold = tubeTold = false; last = map; }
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
                    if (d == Cod) Shoaled(f, divers, now);
                    else if (d == Bone) Bored(f, divers, now);
                    else if (d == Fly) Walked(f, divers, now);
                    else Warmed(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XIX (" + d + "): " + e, 81241234); }
            }
        }

        static bool Mine(string d) { return d == Cod || d == Bone || d == Fly || d == Tube; }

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

        // ---- the polar cod: silver in the cracks
        static void Shoaled(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(ShoalThought);
            if (t == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 1, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*silver in the cracks*", Silver, 3f);
                Told(ref codTold, "In a crack in the ice grotto's wall by " + p.LabelShort + " what had looked like dark ice moved: polar cod, hundreds of them, packed into the crack head to tail out of the way of everything that eats them, and as " + p.LabelShort + " put their lamp to it they all turned at once and the whole crack flashed silver from end to end.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the bone-eating worm: red plumes in the bone
        static void Bored(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 2, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(SkillDefOf.Medicine);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(BoneXp, true);
                Served(p, 2, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*red plumes in the bone*", Plume, 3f);
                Told(ref boneTold, "On a rib of the whale fall by " + p.LabelShort + " the bone had grown a red fur: bone-eating worms, each a feathery plume on a pale stalk, with no mouth and no gut, rooted in the bone itself and dissolving it with acid from the inside. " + p.LabelShort + " broke a piece of rib off to look, and the bone was hollowed out like a sponge. They have been thinking about bone since.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the petroleum fly: walking on the tar
        static void Walked(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 3, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null || p.needs.joy.CurLevel > 0.95f) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + FlyJoy);
                Served(p, 3, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*walking on the tar*", Oil, 3f);
                Told(ref flyTold, "A little black fly was walking about on the tar by " + p.LabelShort + ", on the tar that had taken a beetle and a bird and a whole deer, picking its feet up and putting them down as if it were a kitchen floor: a petroleum fly, the one insect in the world that lives in crude oil. " + p.LabelShort + " put a finger down by it, and got stuck, and the fly walked over it.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the giant tubeworm: warm and red
        static void Warmed(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.rest == null || p.needs.rest.CurLevel > 0.9f) continue;
                p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + TubeRest);
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*warm and red*", Warm, 3f);
                Told(ref tubeTold, "Round a vent of the sulphur springs stood a clump of giant tubeworms, white tubes taller than " + p.LabelShort + " with a blood-red plume out of each, and the water among them was as warm as a bath. " + p.LabelShort + " settled in among the tubes a while, and the plumes drew back into them and then, slowly, one by one, came out again.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
