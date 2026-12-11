// THE SULPHUR SPRINGS SMELL (round 1161). "A smell that comes through any helmet." Every 250 ticks on a layer that is
// the sulphur springs, from PitHunt:
//  - Every awake diver there has "the smell of the sulphur springs" (-2), renewed while they stay; it lasts a quarter
//    of a day after.
//  - Each sulphur chimney now and then (one in forty each 250 ticks) belches a sour yellow cloud: yellow puffs over it,
//    "hiss", and a diver within three cells breathes some of it (a little toxic buildup), "cough".
// ErrorOnce 81224413. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSulphur
    {
        public const string Place = "Sulphur", Chimney = "OS_PitFeature_SulphurChimney", Thought = "OS_PitThought_SulphurSmell";
        public const float Belch = 1f / 40f, Cloud = 3f, Breath = 0.05f;

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            ThoughtDef smell = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (smell == null || p.Dead || !p.Awake() || p.needs == null || p.needs.mood == null) continue;
                Thought_Memory had = p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(smell);
                if (had != null) had.Renew(); else PitThoughts.Give(p, Thought);
            }
            ThingDef cd = DefDatabase<ThingDef>.GetNamedSilentFail(Chimney);
            if (cd == null) return;
            List<Thing> chimneys = map.listerThings.ThingsOfDef(cd);
            for (int i = 0; i < chimneys.Count; i++)
            {
                Thing c = chimneys[i];
                if (!Rand.Chance(Belch)) continue;
                for (int k = 0; k < 5; k++)
                    FleckMaker.ThrowDustPuffThick(c.DrawPos + new Vector3(Rand.Range(-1f, 1f), 0f, Rand.Range(-1f, 1f)), map, Rand.Range(1.2f, 2.2f), new Color(0.9f, 0.85f, 0.3f, 0.7f));
                MoteMaker.ThrowText(c.DrawPos, map, "hiss", new Color(0.95f, 0.9f, 0.4f), 2f);
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn p = ours[j];
                    if (p.Dead || !p.Position.InHorDistOf(c.Position, Cloud)) continue;
                    HealthUtility.AdjustSeverity(p, HediffDefOf.ToxicBuildup, Breath);
                    MoteMaker.ThrowText(p.DrawPos, map, "cough", new Color(0.9f, 0.85f, 0.45f), 2f);
                }
            }
        }
    }
}
