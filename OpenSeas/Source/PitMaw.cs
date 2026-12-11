// THE BLACK MAW CLOSES (round 1144). Once a visit to the black maw, a while after the party comes down (each 250 ticks
// from PitHunt, one in twenty once a colonist has been on the layer an hour), the teeth shift: the ground shakes, and
// three curved rows of new teeth (OS_PitFeature_Tooth, as tall as people, not passable) stand up out of the floor far
// from the hole, each closing in a little of the layer, so that it is safest near the hole. Never on a cell with a
// pawn, an item or a building on it, and never within twelve cells of the hole. Once a visit: remembered per layer
// map, not saved. ErrorOnce 81224399. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitMaw
    {
        public const string Place = "Maw", Tooth = "OS_PitFeature_Tooth";
        public const int After = 2500;
        public const float Chance = 0.05f, Clear = 12f;
        static readonly HashSet<int> closed = new HashSet<int>();

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1 || closed.Contains(map.uniqueID)) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            CesspitDive d = CesspitDive.Get;
            if (d == null) return;
            bool long_enough = false;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && !long_enough; i++) if (d.OnLayer(ours[i]) >= After) long_enough = true;
            if (!long_enough || !Rand.Chance(Chance)) return;
            closed.Add(map.uniqueID);
            Close(map);
        }

        static void Close(Map map)
        {
            ThingDef tooth = DefDatabase<ThingDef>.GetNamedSilentFail(Tooth);
            Thing hole = CesspitDiving.HoleOn(map);
            if (tooth == null || hole == null) return;
            IntVec3 h = hole.Position;
            int made = 0;
            IntVec3 first = IntVec3.Invalid;
            for (int row = 0; row < 3; row++)
            {
                // a row of teeth on an arc round the hole, some way out, curving in like a jaw
                float ang = Rand.Range(0f, 360f), r = Rand.Range(22f, Mathf.Max(24f, Mathf.Min(map.Size.x, map.Size.z) * 0.4f));
                int n = Rand.RangeInclusive(5, 8);
                for (int k = 0; k < n; k++)
                {
                    float a = ang + (k - n / 2f) * 6.5f;
                    IntVec3 c = (h.ToVector3Shifted() + Vector3Utility.FromAngleFlat(a) * (r - Mathf.Abs(k - n / 2f) * 0.8f)).ToIntVec3();
                    if (!Free(c, map, h)) continue;
                    GenSpawn.Spawn(tooth, c, map);
                    FleckMaker.ThrowDustPuffThick(c.ToVector3Shifted(), map, 2f, new Color(0.15f, 0.12f, 0.12f));
                    if (!first.IsValid) first = c;
                    made++;
                }
            }
            if (made == 0) return;
            if (Find.CurrentMap == map) Find.CameraDriver.shaker.DoShake(1.5f);
            Messages.Message("The black maw closes a little: the floor shakes, the teeth shift, and new ones stand up out of it far from the hole. It is safest near the hole.",
                new LookTargets(new TargetInfo(first, map)), MessageTypeDefOf.ThreatSmall, false);
        }

        static bool Free(IntVec3 c, Map map, IntVec3 hole)
        {
            if (!c.InBounds(map) || c.InHorDistOf(hole, Clear) || !c.Standable(map) || c.Fogged(map)) return false;
            List<Thing> here = c.GetThingList(map);
            for (int i = 0; i < here.Count; i++)
            {
                Thing t = here[i];
                if (t is Pawn || t.def.category == ThingCategory.Item || t.def.category == ThingCategory.Building) return false;
            }
            return true;
        }
    }
}
