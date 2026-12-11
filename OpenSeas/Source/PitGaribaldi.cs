// THE GARIBALDI'S PATCH (round 1137). The garibaldi farms a patch of the kelp cathedral's floor and chases everything
// off it. Every 250 ticks on a cesspit layer, from PitHunt: each garibaldi keeps the cell where it was first seen as its
// patch (kept while the layer is, not saved). A small fish that is not a hunter (body size up to twice its own) within
// four cells of the patch is chased off it, fleeing the garibaldi ("off!" over it now and then). A diver who stands on
// the patch, within two cells, is thumped on the mask ("thump!", at most once an hour each), harmless and very rude.
// A garibaldi more than eight cells from its patch with nothing to do goes back. ErrorOnce 81224393. Not tested in the
// game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitGaribaldi
    {
        public const string Garibaldi = "Fish_Pit_Garibaldi";
        public const float Patch = 4f, Thumps = 2f, Wander = 8f;
        public const int ThumpRest = 2500;
        static readonly Dictionary<int, IntVec3> home = new Dictionary<int, IntVec3>();
        static readonly Dictionary<int, int> thumped = new Dictionary<int, int>();    // diver id -> tick
        static Map last;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { home.Clear(); thumped.Clear(); last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn g = all[i] as FishPawn;
                if (g == null || g.Dead || g.Downed || !g.Spawned || g.Fish == null || g.Fish.defName != Garibaldi) continue;
                IntVec3 at;
                if (!home.TryGetValue(g.thingIDNumber, out at)) { at = g.Position; home[g.thingIDNumber] = at; }
                Keep(g, at, all);
            }
        }

        static void Keep(FishPawn g, IntVec3 at, IReadOnlyList<Pawn> all)
        {
            Map map = g.Map;
            int now = Find.TickManager.TicksGame;
            bool busy = g.CurJobDef == JobDefOf.Flee || g.InMentalState;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn o = all[i];
                if (o == g || o.Dead || o.Downed || !o.Spawned || !o.Position.InHorDistOf(at, Patch)) continue;
                FishPawn f = o as FishPawn;
                if (f != null)
                {
                    if (f.Fish == null || f.Fish.defName == Garibaldi || f.RaceProps.predator) continue;
                    if (f.BodySize > g.BodySize * 2f || f.CurJobDef == JobDefOf.Flee || f.jobs == null) continue;
                    IntVec3 to = CellFinderLoose.GetFleeDest(f, new List<Thing> { g }, 8f);
                    if (!to.IsValid || to == f.Position) continue;
                    f.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Flee, to, g), JobCondition.InterruptForced);
                    if (Rand.Chance(0.3f)) MoteMaker.ThrowText(g.DrawPos, map, "off!", new Color(1f, 0.6f, 0.15f), 2f);
                    return;     // one at a time
                }
                if (o.Faction != Faction.OfPlayer || !o.RaceProps.Humanlike || !o.Position.InHorDistOf(at, Thumps)) continue;
                int t;
                if (thumped.TryGetValue(o.thingIDNumber, out t) && now - t < ThumpRest) continue;
                thumped[o.thingIDNumber] = now;
                MoteMaker.ThrowText(o.DrawPos, map, "thump!", new Color(1f, 0.6f, 0.15f), 2.5f);
                return;
            }
            if (!busy && !g.Position.InHorDistOf(at, Wander) && g.jobs != null && (g.CurJob == null || g.CurJobDef == JobDefOf.Wait_Wander || g.CurJobDef == JobDefOf.GotoWander))
                if (at.Walkable(map) && g.CanReach(at, PathEndMode.OnCell, Danger.Deadly))
                    g.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, at), JobCondition.InterruptForced);
        }
    }
}
