// THE HOLE BREATHES (round 1134). Every few hours on a cesspit layer the hole down to the next one breathes out: a
// rush of colder water and bubbles comes up out of it, and everything swimming within six cells of it is pushed
// three cells back ("the hole breathes out"). A third of the time the breath brings something up with it from the
// layer below as it is this season: a little of that layer's plant, left by the hole, a look at what is down there.
// Every 250 ticks from PitHunt; when it next breathes is kept per map (not saved: a reload only moves it).
// ErrorOnce 81224390. Not tested in the game. C# 5.
// A MOUTHFUL OF THE BUBBLES (round 1652). The breath is bubbles as well as water: a colonist it catches (who does
// not breathe water) gets a little air back (CesspitBody.Gulp, AirBack, six hundredths of a full breath), one
// message naming them all. And it no longer pushes anyone through a wall (the cell they land on must be in sight of
// where they stood) or out of a bed they are lying in; and the per-map list is trimmed before the next time is set,
// not after, so it no longer forgets the one it just set.
using System;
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
        public const float AirBack = 0.06f;
        static readonly Dictionary<int, int> next = new Dictionary<int, int>();

        public static void Tick(Map map)
        {
            int depth = map == null ? 0 : CesspitLayers.DepthOf(map);
            if (depth < 1) return;
            int now = Find.TickManager.TicksGame, at;
            if (!next.TryGetValue(map.uniqueID, out at)) { next[map.uniqueID] = now + Rand.Range(MinEvery, MaxEvery); return; }
            if (now < at) return;
            if (next.Count > 50) next.Clear();
            next[map.uniqueID] = now + Rand.Range(MinEvery, MaxEvery);
            Thing hole = CesspitDiving.HoleOn(map);
            if (hole == null) return;
            Breathe(map, hole.Position, depth);
        }

        static void Breathe(Map map, IntVec3 c, int depth)
        {
            for (int i = 0; i < 6; i++) FleckMaker.WaterSplash((c + GenRadial.RadialPattern[Rand.Range(0, 9)]).ToVector3Shifted(), map, 2.5f, 6f);
            MoteMaker.ThrowText(c.ToVector3Shifted(), map, "the hole breathes out", new Color(0.7f, 0.85f, 1f), 3.5f);
            List<Pawn> all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            var gulped = new List<Pawn>();
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || !p.Spawned || p.Position == c || !p.Position.InHorDistOf(c, Reach)) continue;
                try
                {
                    if (p.Faction == Faction.OfPlayer && p.RaceProps != null && p.RaceProps.Humanlike && CesspitBody.Gulp(p, AirBack)) gulped.Add(p);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a mouthful of the hole's breath: " + e, 81238032); }
                if (p.BodySize > 3f || p.InBed()) continue;     // the great ones hold their place, and a bed holds its sleeper
                IntVec3 from = p.Position;
                Vector3 dir = (from - c).ToVector3().normalized;
                IntVec3 want = from + new IntVec3(Mathf.RoundToInt(dir.x * Push), 0, Mathf.RoundToInt(dir.z * Push));
                IntVec3 to;
                if (!CellFinder.TryFindRandomCellNear(want, map, 1, x => x.Standable(map) && !x.InHorDistOf(c, 1.5f) && GenSight.LineOfSight(from, x, map, true), out to)) continue;
                p.Position = to;
                p.Notify_Teleported(true, true);
            }
            if (gulped.Count > 0)
            {
                var names = new List<string>();
                for (int i = 0; i < gulped.Count; i++) names.Add(gulped[i].LabelShort);
                MoteMaker.ThrowText(gulped[0].DrawPos, map, "a mouthful of air", new Color(0.7f, 0.9f, 1f), 3f);
                Messages.Message("The hole breathed out over " + names.ToCommaList(true) + ", and " + (gulped.Count == 1 ? gulped[0].LabelShort + " got a mouthful" : "they each got a mouthful")
                    + " of air out of the bubbles before they were gone.",
                    new LookTargets(gulped), MessageTypeDefOf.PositiveEvent, false);
            }
            if (!Rand.Chance(0.33f)) return;
            PitBiome below = PitBiomes.For(depth + 1, PitBiomes.SeasonNow());
            Thing t = below == null ? null : PitStrand.Harvest(below, 1, 2);
            if (t != null && GenPlace.TryPlaceThing(t, c, map, ThingPlaceMode.Near))
                Messages.Message("The hole breathed out, and brought up a little " + t.def.label + " with it, from " + below.name + " below.", new LookTargets(t), MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
