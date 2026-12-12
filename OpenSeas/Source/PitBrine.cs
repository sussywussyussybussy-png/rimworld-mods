// THE BRINE POOLS PICKLE (round 1159). The brine pools of the brine lake (OS_PitBrine: "it pickles what it touches") lie
// on the floor like lakes of their own, so heavy and so salt that nothing lives in them. Every 250 ticks on a layer,
// from PitHunt:
//  - What lies in the brine keeps: a fish, a corpse or any other thing that would rot, lying on a brine cell, does not
//    rot at all while it is there (its rot is held where it was).
//  - On the brine lake: a small creature (body size up to 1, not flying, wild, not one of the brine's own: the brine fire
//    ants, sanderlings, basilisks and leeches, nor anything pickled already) that strays into the brine sickens in it (toxic buildup,
//    rising each few seconds it stays) and, if it does not get out, dies there and keeps. The first time each layer, a
//    message. Divers in their suits are not touched.
// Round 1650 fix: a thing that was carried out of the brine and rotted a while, then came back in, used to be set back to
// the rot it had the first time it lay there (the brine un-rotted it). Now it is held at the rot it has when it comes
// back: a thing not seen in the brine for over 400 ticks is taken afresh.
// ErrorOnce 81224411. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitBrine
    {
        public const string Brine = "OS_PitBrine";
        public const float Sicken = 0.07f, SmallMax = 1f;
        static readonly HashSet<int> told = new HashSet<int>();
        static readonly Dictionary<int, float> held = new Dictionary<int, float>();     // thing id -> its rot when it came into the brine
        static readonly Dictionary<int, int> seen = new Dictionary<int, int>();       // thing id -> the tick it was last seen in the brine (round 1650)
        public const int Away = 400;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            TerrainDef brine = DefDatabase<TerrainDef>.GetNamedSilentFail(Brine);
            if (brine == null) return;
            // what lies in it keeps
            List<Thing> items = map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver);
            for (int i = 0; i < items.Count; i++)
            {
                Thing t = items[i];
                if (t == null || !t.Spawned || t.Position.GetTerrain(map) != brine) continue;
                CompRottable r = t.TryGetComp<CompRottable>();
                if (r == null) continue;
                float was;
                int last, now = Find.TickManager.TicksGame;
                bool stayed = seen.TryGetValue(t.thingIDNumber, out last) && now - last <= Away;
                if (!stayed || !held.TryGetValue(t.thingIDNumber, out was))
                {
                    was = r.RotProgress;
                    if (held.Count > 4000) { held.Clear(); seen.Clear(); }
                    held[t.thingIDNumber] = was;
                }
                seen[t.thingIDNumber] = now;
                r.RotProgress = was;
            }
            // what strays into it dies there
            PitBiome b = PitBiomes.Of(CesspitLayers.DepthOf(map));
            if (b == null || b.key != "BrineLake") return;
            HediffDef tox = HediffDefOf.ToxicBuildup;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || !f.Spawned || f.Faction != null || f.Flying || f.BodySize > SmallMax) continue;
                if (f.Position.GetTerrain(map) != brine || tox == null || f.Fish == null) continue;
                if (f.Fish.defName.Contains("Brine") || f.Fish.defName.Contains("Pickled")) continue;     // the brine's own
                HealthUtility.AdjustSeverity(f, tox, Sicken);
                if (!told.Contains(map.uniqueID) && map.mapPawns.FreeColonistsSpawnedCount > 0)
                {
                    told.Add(map.uniqueID);
                    Messages.Message(Find.ActiveLanguageWorker.WithIndefiniteArticle(f.def.label).CapitalizeFirst() + " has strayed into the brine and is sickening in it. Nothing lives in the brine; but what dies there keeps.",
                        new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
                }
            }
        }
    }
}
