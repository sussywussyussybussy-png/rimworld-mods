// THE STRATUM'S NEW LIFE, XLVIII (sea-life variety round, 14 Dec). A fifth creature by day for four more places that
// had only eight, the lava gardens, the tar pits, the leviathan's road and the beating heart, each with a use of its own
// to a diver, the same way as XLVII (PitStratumLifeXLVII.cs). Every 250 ticks on a cesspit layer, from PitHunt. Kept
// while the layer is (not saved).
//
//  - THE SCALY-FOOT SNAIL (the lava gardens, by day): a snail the size of a fist whose foot is armoured in overlapping
//    scales of iron, and its shell plated in iron too, black and shining, grown out of the water that boils up through
//    the cracks; a diver within five cells who looks at how the scales overlap learns something about making armour
//    (Crafting +SnailXp), "*clink*". Once a quarter of a day to each diver. The first time, a message.
//  - THE SEEP MUSSEL (the tar pits, by day): a bed of mussels on the black tar, each with something in its gills that
//    eats oil; they filter the water round a diver within five cells until the reek of the tar is gone and they can
//    see through it again (OS_PitThought_CleanWater, +2, half a day), "*the water clears*". Once a quarter of a day to
//    each diver. The first time, a message.
//  - THE OSEDAX (the leviathan's road, by day): a bone-eating worm, a little red plume like a flower that grows out of
//    the bones on either side of the road, its roots down inside them dissolving them; a diver within five cells who
//    breaks a bone open to see learns how bone is made (Medicine +OsedaxXp), "*a red flower*". Once a quarter of a day
//    to each diver. The first time, a message.
//  - THE SINUS RAY (the beating heart, by day): a little electric ray, flat and red, that lies in the wall of the
//    heart and gives off the spark that sets the beat; a diver within five cells finds their own heart falling into
//    step with the layer's, slow and sure (OS_PitThought_InStep, +3, half a day), "*thump... thump*". Once a quarter
//    of a day to each diver. The first time, a message.
//
// ErrorOnce 81241490 (81241491 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXLVIII
    {
        public const string Snail = "Fish_Pit_ScalyfootSnail", Mussel = "Fish_Pit_SeepMussel", Osedax = "Fish_Pit_Osedax", Ray = "Fish_Pit_SinusRay";
        public const string CleanThought = "OS_PitThought_CleanWater", StepThought = "OS_PitThought_InStep";
        public const float Reach = 5f, SnailXp = 200f, OsedaxXp = 200f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool snailTold, musselTold, osedaxTold, rayTold;
        static Map last;

        static readonly Color Iron = new Color(0.75f, 0.75f, 0.8f), Clear = new Color(0.75f, 0.95f, 1f), Plume = new Color(1f, 0.45f, 0.45f), Beat = new Color(1f, 0.55f, 0.6f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); snailTold = musselTold = osedaxTold = rayTold = false; last = map; }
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
                    if (d == Snail) Taught(f, divers, now, 1, SkillDefOf.Crafting, SnailXp, "*clink*", Iron, ref snailTold, "In the lava gardens {0} picked up a snail the size of a fist to look at, and it was heavy: its foot is armoured in little overlapping scales of iron, black and shining, and its shell is plated in iron too, grown out of the water that boils up through the cracks. {0} turned it over a long time, looking at how the scales lap one over the next, and put it back where it was. A scaly-foot snail.");
                    else if (d == Mussel) Moved(f, divers, now, 2, CleanThought, "*the water clears*", Clear, ref musselTold, "{0} stopped by a bed of mussels on the black tar, and the water round them, brown with oil a moment ago, cleared until they could see through it and the reek of the tar was gone. There is something in the mussels' gills that eats oil, and they had been eating it. Seep mussels.");
                    else if (d == Osedax) Taught(f, divers, now, 3, SkillDefOf.Medicine, OsedaxXp, "*a red flower*", Plume, ref osedaxTold, "On a rib beside the leviathan's road {0} found little red plumes growing like flowers, and broke the bone open to see, and the roots of them went right down into it, dissolving it from inside, and {0} saw how bone is made, layer by layer, the way it comes apart. Bone-eating worms, osedax.");
                    else if (d == Ray) Moved(f, divers, now, 4, StepThought, "*thump... thump*", Beat, ref rayTold, "A little ray as red as the floor lay in the wall of the beating heart by {0}, giving off a spark every few seconds, and every time it did the whole layer swelled and settled. It is what sets the beat. {0} found their own heart had fallen into step with it, slow and sure, and felt calmer than they have in a long time. A sinus ray.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLVIII (" + d + "): " + e, 81241490); }
            }
        }

        static bool Mine(string d) { return d == Snail || d == Mussel || d == Osedax || d == Ray; }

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

        // ---- the mussels and the ray: a memory for a diver nearby
        static void Moved(FishPawn f, List<Pawn> divers, int now, int kind, string thought, string mote, Color col, ref bool told, string text)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(thought);
            for (int i = 0; i < divers.Count && t != null; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the snail and the osedax: a diver nearby learns a little of something
        static void Taught(FishPawn f, List<Pawn> divers, int now, int kind, SkillDef skill, float xp, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(skill);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(xp, true);
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
