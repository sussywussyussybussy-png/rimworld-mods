// THE LEVIATHAN'S ROAD SHAKES (round 1145). Something enormous still passes along the trench, far below. Each 250 ticks
// on a layer that is the leviathan's road, from PitHunt, while a colonist is there: one chance in sixty by day and one
// in twenty-five by night (it goes about at night), the ground shakes. The screen shakes if it is looked at, a message
// says so, dust goes up round every diver, divers stagger a moment, and up to a dozen loose things lying on the floor
// slide a cell along. Nothing is hurt. ErrorOnce 81224400. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitRoad
    {
        public const string Place = "Leviathan";
        public const float DayChance = 1f / 60f, NightChance = 1f / 25f;
        public const int Loose = 12;
        static readonly string[] says =
        {
            "The ground shakes along the leviathan's road: something enormous is passing far below. Loose things slide.",
            "The road trembles under the divers, a long slow shudder from one end to the other, and the bones on either side rattle.",
            "Far below, something drags itself along the trench. The floor shakes, and settles."
        };

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0 || !Rand.Chance(PitBiomes.NightNow() ? NightChance : DayChance)) return;
            if (Find.CurrentMap == map) Find.CameraDriver.shaker.DoShake(1.2f);
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                FleckMaker.ThrowDustPuffThick(p.DrawPos, map, 1.6f, new Color(0.5f, 0.47f, 0.42f));
                if (p.stances != null && p.stances.stagger != null) p.stances.stagger.StaggerFor(90);
            }
            List<Thing> items = map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver);
            int moved = 0;
            for (int tries = 0; tries < 40 && moved < Loose && items.Count > 0; tries++)
            {
                Thing t = items[Rand.Range(0, items.Count)];
                if (t == null || !t.Spawned || t.def.category != ThingCategory.Item) continue;
                IntVec3 to = t.Position + GenAdj.AdjacentCells[Rand.Range(0, 8)];
                if (!to.InBounds(map) || !to.Standable(map) || to.GetFirstItem(map) != null) continue;
                t.DeSpawn();
                GenSpawn.Spawn(t, to, map);
                moved++;
            }
            Messages.Message(says[Rand.Range(0, says.Length)], MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
