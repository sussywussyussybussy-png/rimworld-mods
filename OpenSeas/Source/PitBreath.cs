// THE HOLE BREATHES (round 1134). Every few hours on a cesspit layer the hole down to the next one breathes out: a
// rush of colder water and bubbles comes up out of it, and everything swimming within six cells of it is pushed
// three cells back ("the hole breathes out"). A third of the time the breath brings something up with it from the
// layer below as it is this season: a little of that layer's plant, left by the hole, a look at what is down there.
// Every 250 ticks from PitHunt; when it next breathes is kept per map (not saved: a reload only moves it).
// ErrorOnce 81224390. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitBreath
    {
        public const float Reach = 6f;
        public const int Push = 3, MinEvery = 5000, MaxEvery = 10000;
        static readonly Dictionary<int, int> next = new Dictionary<int, int>();

        public static void Tick(Map map)
        {
            int depth = map == null ? 0 : CesspitLayers.DepthOf(map);
            if (depth < 1) return;
            int now = Find.TickManager.TicksGame, at;
            if (!next.TryGetValue(map.uniqueID, out at)) { next[map.uniqueID] = now + Rand.Range(MinEvery, MaxEvery); return; }
            if (now < at) return;
            next[map.uniqueID] = now + Rand.Range(MinEvery, MaxEvery);
            if (next.Count > 50) next.Clear();
            Thing hole = CesspitDiving.HoleOn(map);
            if (hole == null) return;
            Breathe(map, hole.Position, depth);
        }

        static void Breathe(Map map, IntVec3 c, int depth)
        {
            for (int i = 0; i < 6; i++) FleckMaker.WaterSplash((c + GenRadial.RadialPattern[Rand.Range(0, 9)]).ToVector3Shifted(), map, 2.5f, 6f);
            MoteMaker.ThrowText(c.ToVector3Shifted(), map, "the hole breathes out", new Color(0.7f, 0.85f, 1f), 3.5f);
            List<Pawn> all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || !p.Spawned || p.Position == c || !p.Position.InHorDistOf(c, Reach)) continue;
                if (p.BodySize > 3f) continue;                 // the great ones hold their place
                Vector3 dir = (p.Position - c).ToVector3().normalized;
                IntVec3 want = p.Position + new IntVec3(Mathf.RoundToInt(dir.x * Push), 0, Mathf.RoundToInt(dir.z * Push));
                IntVec3 to;
                if (!CellFinder.TryFindRandomCellNear(want, map, 1, x => x.Standable(map) && !x.InHorDistOf(c, 1.5f), out to)) continue;
                p.Position = to;
                p.Notify_Teleported(true, true);
            }
            if (!Rand.Chance(0.33f)) return;
            PitBiome below = PitBiomes.For(depth + 1, PitBiomes.SeasonNow());
            Thing t = below == null ? null : PitStrand.Harvest(below, 1, 2);
            if (t != null && GenPlace.TryPlaceThing(t, c, map, ThingPlaceMode.Near))
                Messages.Message("The hole breathed out, and brought up a little " + t.def.label + " with it, from " + below.name + " below.", new LookTargets(t), MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
