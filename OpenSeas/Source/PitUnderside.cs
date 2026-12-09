// THE UPSIDE-DOWN SEA (round 597), a stratum below the unbottom, where the floor is the underside of the sea's own
// surface. Every 250 ticks on a cesspit layer, from PitHunt:
//  - THE BUBBLES FALL. Now and then (one chance in twelve each 250 ticks, for each of the colony's pawns on the
//    layer) a falling bubble is caught in a diver's helmet: a breath, some of the air they have used comes back
//    (CesspitBody.Gulp: three hundredths of it). The first time on a dive, a message says so. While the evening gourami
//    (the rare visitor; was the evening ray, redesign 86) is there, blowing its bubble nests, the bubbles come down twice as thick.
//  - THE MOON BELOW. At night a diver who keeps near a moon-gazer (within 3 cells) for long enough (about an hour all
//    told) looks down with it into the dark, and sees a moon there: "saw the moon below" (+5 for a day), once a dive.
// What they remember is kept with the layer (PitMapMemory). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitUnderside
    {
        public const string Key = "Underside", Gazer = "Fish_Pit_MoonGazer", Ray = "Fish_Pit_EveningRay";
        public const float Bubble = 0.03f, BubbleChance = 1f / 12f, GazeRange = 3f;
        public const int GazeSteps = 10;

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            bool ray = false;
            var gazers = new List<Pawn>();
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || !f.Spawned || f.Fish == null) continue;
                if (f.Fish.defName == Ray) ray = true;
                else if (f.Fish.defName == Gazer) gazers.Add(f);
            }
            Bubbles(map, all, ray ? BubbleChance * 2f : BubbleChance, mem);
            if (PitBiomes.NightNow() && gazers.Count > 0) Gaze(map, gazers, mem);
        }

        static void Bubbles(Map map, IReadOnlyList<Pawn> all, float chance, PitMapMemory mem)
        {
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || p.Faction != Faction.OfPlayer || p is FishPawn || !Rand.Chance(chance)) continue;
                if (!CesspitBody.Gulp(p, Bubble)) continue;
                FleckMaker.ThrowAirPuffUp(p.DrawPos, map);
                if (!mem.toldBubbles && p.IsColonist)
                {
                    mem.toldBubbles = true;
                    Messages.Message("The bubbles fall, in the upside-down sea, and " + p.LabelShort + " has caught one in their helmet: a breath of air. They will keep falling.", p, MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        static void Gaze(Map map, List<Pawn> gazers, PitMapMemory mem)
        {
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn d = ours[j];
                bool near = false;
                for (int i = 0; i < gazers.Count && !near; i++) if (gazers[i].Position.InHorDistOf(d.Position, GazeRange)) near = true;
                if (!near) continue;
                int n;
                mem.gazed.TryGetValue(d.thingIDNumber, out n);
                if (n < 0) continue;
                n++;
                if (n < GazeSteps) { mem.gazed[d.thingIDNumber] = n; continue; }
                mem.gazed[d.thingIDNumber] = -1;
                PitThoughts.Give(d, "OS_PitThought_MoonBelow");
                Messages.Message(d.LabelShort + " has been looking down into the dark with the moon-gazers, and has seen the moon down there.", d, MessageTypeDefOf.PositiveEvent, false);
            }
        }
    }
}
