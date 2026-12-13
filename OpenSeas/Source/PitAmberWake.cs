// WAKING IN THE AMBER (round 1168). The amber trench: "shapes in it that were alive a very long time ago. Some of them
// still are." Each 250 ticks from PitHunt, on the amber trench, once a visit to the layer: when a diver stands within two
// cells of an amber stone (OS_PitFeature_AmberStone), one look in thirty the stone cracks ("*crack*", an amber dust puff)
// and what was caught in it swims out beside it, alive: an amber ammonite, an orthocone or an anomalocaris, the trench's
// gentler old things, never its hunters. A message; the diver who saw it has "saw something wake in the amber" (+3).
// Per layer map, not saved. ErrorOnce 81224420. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitAmberWake
    {
        public const string Place = "Amber", Stone = "OS_PitFeature_AmberStone", Thought = "OS_PitThought_AmberWake";
        public const float Chance = 1f / 30f, Near = 2f;
        static readonly string[] Sleepers = { "Fish_Pit_AmberAmmonite", "Fish_Pit_Orthocone", "Fish_Pit_Anomalocaris" };
        static readonly HashSet<int> woke = new HashSet<int>();      // layer maps

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1 || woke.Contains(map.uniqueID)) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            ThingDef stoneDef = DefDatabase<ThingDef>.GetNamedSilentFail(Stone);
            if (stoneDef == null) return;
            List<Thing> stones = map.listerThings.ThingsOfDef(stoneDef);
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || p.Downed || !p.Awake()) continue;
                for (int j = 0; j < stones.Count; j++)
                {
                    Thing s = stones[j];
                    if (!p.Position.InHorDistOf(s.Position, Near)) continue;
                    if (!Rand.Chance(Chance)) return;
                    woke.Add(map.uniqueID);
                    Wake(p, s, map);
                    return;
                }
            }
        }

        static void Wake(Pawn saw, Thing stone, Map map)
        {
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(Sleepers[Rand.Range(0, Sleepers.Length)]);
            FishInfo info = fish == null ? null : FishKinds.OfFish(fish);
            if (info == null || info.kind == null) return;
            IntVec3 at = IntVec3.Invalid;
            foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(stone))
                if (c.InBounds(map) && CesspitFish.Swims(c, map) && c.GetFirstPawn(map) == null) { at = c; break; }
            if (!at.IsValid) return;
            Pawn p = PawnGenerator.GeneratePawn(info.kind, null);
            if (p == null) return;
            int grade = FishGrade.RollGrade();
            FishGrade.Give(p, grade, FishGrade.RollLook(grade));
            GenSpawn.Spawn(p, at, map, Rot4.Random);
            MoteMaker.ThrowText(stone.DrawPos, map, "*crack*", new Color(0.95f, 0.7f, 0.3f), 3f);
            FleckMaker.ThrowDustPuffThick(at.ToVector3Shifted(), map, 1.6f, new Color(0.9f, 0.62f, 0.25f, 0.7f));
            Messages.Message("The amber stone beside " + saw.LabelShort + " has cracked down the middle, and the " + fish.label + " that was caught in it, since long before there were people, has swum out, slowly, as if it had only closed its eyes.",
                new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            PitThoughts.Give(saw, Thought);
            try { AmberSleeper.Cracked(map, stone.Position); }       // every stone that cracks stirs the Amber Sleeper (PitLeviathans.cs)
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the Amber Sleeper stirring: " + e, 81241093); }
        }
    }
}
