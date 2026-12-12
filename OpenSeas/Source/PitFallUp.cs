// WHAT FALLS UP (round 1283). In the upside-down sea, whatever a diver sets down falls up: an item lying on the floor
// that was not there when the layer was made drifts up off it a little after it is set down (FallAfter ticks) and is
// gone into the dark overhead, with a message the first time each dive. Corpses, live fish and stone chunks stay. It
// is not lost: what fell up (PitLog.fellUp, kept whole, thirty at most) comes down again on the next layer deeper
// than the one it fell from, the first time divers are there, around one of them, with a message. Not tested in the
// game. ErrorOnce 81224500. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitFallUp
    {
        public const string Biome = "Underside";
        public const int FallAfter = 600, MostKept = 30;
        static readonly Dictionary<int, int> seen = new Dictionary<int, int>();     // item id -> tick first seen (-1: there when the layer was made)
        static int mapId = -1;
        static bool told;

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            PitLog log = PitLog.Get;
            if (d == null || log == null || d.layer != map) return;
            if (d.biome != Biome) { Land(map, d, log); return; }
            int now = Find.TickManager.TicksGame;
            List<Thing> items = map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableAlways);
            if (mapId != map.uniqueID)
            {
                mapId = map.uniqueID;
                seen.Clear();
                told = false;
                for (int i = 0; i < items.Count; i++) seen[items[i].thingIDNumber] = -1;
                return;
            }
            var up = new List<Thing>();
            for (int i = 0; i < items.Count; i++)
            {
                Thing t = items[i];
                if (t == null || !t.Spawned || t is Corpse || LiveFish.IsLive(t.def)) continue;
                if (t.def.thingCategories != null && t.def.thingCategories.Contains(ThingCategoryDefOf.StoneChunks)) continue;
                int at;
                if (!seen.TryGetValue(t.thingIDNumber, out at)) { seen[t.thingIDNumber] = now; continue; }
                if (at >= 0 && now - at >= FallAfter) up.Add(t);
            }
            for (int i = 0; i < up.Count; i++)
            {
                Thing t = up[i];
                Map m = t.Map;
                MoteMaker.ThrowText(t.DrawPos, m, "*falls up*", 2.5f);
                try { FleckMaker.ThrowDustPuff(t.DrawPos, m, 0.8f); } catch (System.Exception) { }
                if (!told && m.mapPawns.FreeColonistsSpawnedCount > 0)
                {
                    told = true;
                    Messages.Message("The " + t.LabelNoCount + " that was set down has lifted off the bright floor and is falling up, slowly, turning, into the dark overhead where the bottom should be. Nothing set down here stays down.",
                        new LookTargets(t.Position, m), MessageTypeDefOf.NeutralEvent, false);
                }
                seen.Remove(t.thingIDNumber);
                t.DeSpawn();
                if (log.fellUp.Count < MostKept) { log.fellUp.Add(t); log.fellFrom = d.depth; }
                else t.Destroy();
            }
        }

        // what fell up comes down on the next layer deeper than where it fell from
        static void Land(Map map, CesspitDive d, PitLog log)
        {
            if (log.fellUp.Count == 0 || d.depth <= log.fellFrom) return;
            List<Pawn> ours = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
            if (ours.Count == 0) return;
            Pawn by = ours.RandomElement();
            var names = new List<string>();
            Thing first = null;
            for (int i = 0; i < log.fellUp.Count; i++)
            {
                Thing t = log.fellUp[i];
                if (t == null || t.Destroyed) continue;
                if (GenPlace.TryPlaceThing(t, by.Position, map, ThingPlaceMode.Near))
                {
                    if (first == null) first = t;
                    if (names.Count < 4) names.Add(t.LabelShort);
                }
            }
            log.fellUp.Clear();
            if (first == null) return;
            Messages.Message("Things are coming down out of the dark overhead, slowly, turning, and landing around " + by.LabelShort + ": " + string.Join(", ", names.ToArray())
                + (names.Count >= 4 ? " and more" : "") + ". It is what fell up in the upside-down sea.", new LookTargets(first), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
