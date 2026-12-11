// LOOSE FOSSILS (round 1164). The fossil bed's slabs (OS_PitFeature_Fossil) are "old stone full of shells and bones from
// the seas before the seas". Each 250 ticks from PitHunt, on the fossil bed: a diver standing beside a slab may (one
// chance in fifteen a look) prise a loose fossil out of it (OS_PitFossil, an ammonite in a flake of stone), "*chip*",
// with a message. Each slab gives one; at most three a visit to the layer. Per layer map, not saved.
// ErrorOnce 81224416. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitFossils
    {
        public const string Place = "Fossil", Slab = "OS_PitFeature_Fossil", Fossil = "OS_PitFossil";
        public const float Chance = 1f / 15f, Near = 1.5f;
        public const int MaxPerVisit = 3;
        static readonly HashSet<int> chipped = new HashSet<int>();            // slab thing ids
        static readonly Dictionary<int, int> found = new Dictionary<int, int>(); // layer map id -> fossils this visit

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            int n;
            found.TryGetValue(map.uniqueID, out n);
            if (n >= MaxPerVisit) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            ThingDef slabDef = DefDatabase<ThingDef>.GetNamedSilentFail(Slab), fossilDef = DefDatabase<ThingDef>.GetNamedSilentFail(Fossil);
            if (slabDef == null || fossilDef == null) return;
            List<Thing> slabs = map.listerThings.ThingsOfDef(slabDef);
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || p.Downed || !p.Awake()) continue;
                for (int j = 0; j < slabs.Count; j++)
                {
                    Thing s = slabs[j];
                    if (chipped.Contains(s.thingIDNumber) || !p.Position.InHorDistOf(s.Position, Near)) continue;
                    if (!Rand.Chance(Chance)) break;
                    chipped.Add(s.thingIDNumber);
                    found[map.uniqueID] = n + 1;
                    Thing t = ThingMaker.MakeThing(fossilDef);
                    GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
                    MoteMaker.ThrowText(s.DrawPos, map, "*chip*", new Color(0.86f, 0.8f, 0.66f), 2.5f);
                    Messages.Message(p.LabelShort + " has worked a loose fossil out of a slab in the fossil bed: a coiled shell, older than any sea there is now.",
                        new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
            }
        }
    }
}
