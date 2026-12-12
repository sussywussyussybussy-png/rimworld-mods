// THE RIBBONS DANCE (Surface round 1). The crystal ribbon was the one fish of the crystal shallows with nothing of its
// own but shyness (PitWays: Shy). Now, on the cesspit's own sea, in the last of the light (from 18 to 20 o'clock), on
// one evening in two with no rain, the map's crystal ribbons come together in the clear water off the beach (rising
// from deeper water if there are fewer than three; at most Most) and go round and round one another in a slow ring:
// each 250 ticks from PitHunt every dancer is sent on to the next place on a ring of Radius cells, the light runs
// along their white lines (pale gold glints), and now and then a glassy shimmer is heard (OS_Pit_RibbonShimmer,
// Source/AudioGen/cloud/PitSurfaceAudio.py). A message says so if anyone is on the map.
// Watched: a colonist awake within Watch cells of the ring, with a clear sight of it, has "the ribbons danced"
// (OS_PitThought_RibbonDance, +3 for a day) and a little quiet recreation, once a day. They are shy: a colonist who
// comes within PitWays.ShyRange of a dancer breaks the dance up for the evening (they slide away, and a message says
// who). At nightfall it simply ends. Kept per map, not saved. ErrorOnce 81237210. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitRibbons
    {
        public const string Ribbon = "Fish_Pit_CrystalRibbon", Thought = "OS_PitThought_RibbonDance", Sound = "OS_Pit_RibbonShimmer";
        public const int From = 18, Until = 20, Most = 5, Least = 3;
        public const float Chance = 0.5f, Radius = 2.6f, Watch = 16f, StepDegrees = 55f;

        class Dance
        {
            public int day;
            public bool on;
            public IntVec3 centre;
            public float phase;
            public readonly List<Pawn> dancers = new List<Pawn>();
        }

        static readonly Dictionary<int, Dance> dances = new Dictionary<int, Dance>();      // surface map id -> this evening's
        static readonly Dictionary<int, int> seen = new Dictionary<int, int>();           // colonist id -> day they watched

        public static void Tick(Map map)
        {
            if (map == null || !Cesspit.IsSurface(map)) return;
            int h = GenLocalDate.HourOfDay(map), day = GenDate.DaysPassed;
            Dance d;
            dances.TryGetValue(map.uniqueID, out d);
            if (d != null && d.on && (h < From || h >= Until || d.day != day)) d.on = false;       // nightfall: it simply ends
            if (h < From || h >= Until) return;
            if (d == null || d.day != day)
            {
                d = new Dance { day = day };
                dances[map.uniqueID] = d;
                if (map.weatherManager.RainRate > 0.05f || !Rand.Chance(Chance)) return;
                Begin(map, d);
                return;
            }
            if (d.on) Go(map, d);
        }

        static void Begin(Map map, Dance d)
        {
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(Ribbon);
            FishInfo info = fish == null ? null : FishKinds.OfFish(fish);
            if (info == null || info.kind == null) return;
            var have = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
                if (IsRibbon(all[i]) && Free(all[i])) have.Add(all[i]);
            IntVec3 c;
            if (!Spot(map, have, out c)) return;
            have.Sort(delegate(Pawn a, Pawn b) { return a.Position.DistanceToSquared(c).CompareTo(b.Position.DistanceToSquared(c)); });
            for (int i = 0; i < have.Count && d.dancers.Count < Most; i++) d.dancers.Add(have[i]);
            int want = Mathf.Max(Least, d.dancers.Count) - d.dancers.Count;
            for (int i = 0; i < want; i++)                                   // up from the deeper water to join in
            {
                IntVec3 x = Ring(c, Rand.Range(0f, 360f));
                if (!CesspitFish.Swims(x, map) || x.GetFirstPawn(map) != null) x = c;
                if (!CesspitFish.Swims(x, map)) continue;
                Pawn p = PawnGenerator.GeneratePawn(info.kind, null);
                if (p == null) break;
                int grade = FishGrade.RollGrade();
                FishGrade.Give(p, grade, FishGrade.RollLook(grade));
                GenSpawn.Spawn(p, x, map, Rot4.Random);
                if (x.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(x.ToVector3Shifted(), map, 1.2f, 2f);
                d.dancers.Add(p);
            }
            if (d.dancers.Count < 2) { d.dancers.Clear(); return; }
            d.on = true;
            d.centre = c;
            d.phase = Rand.Range(0f, 360f);
            Shimmer(map, c);
            if (map.mapPawns.FreeColonistsSpawnedCount > 0)
                Messages.Message("The crystal ribbons have come together off the beach in the last of the light, and are going round and round one another, slowly. They are shy: watch from a little way off.",
                    new LookTargets(new TargetInfo(c, map)), MessageTypeDefOf.PositiveEvent, false);
            Go(map, d);
        }

        static void Go(Map map, Dance d)
        {
            d.dancers.RemoveAll(delegate(Pawn p) { return p == null || p.Dead || !p.Spawned || p.Map != map || p.Downed; });
            if (d.dancers.Count < 2) { d.on = false; return; }
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)                             // too close, and they are gone
                for (int j = 0; j < d.dancers.Count; j++)
                    if (ours[i].Position.InHorDistOf(d.dancers[j].Position, PitWays.ShyRange) && !ours[i].Downed)
                    {
                        Scatter(map, d, ours[i]);
                        return;
                    }
            d.phase = (d.phase + StepDegrees) % 360f;
            for (int i = 0; i < d.dancers.Count; i++)
            {
                Pawn f = d.dancers[i];
                if (!Free(f)) continue;
                IntVec3 to = Ring(d.centre, d.phase + i * 360f / d.dancers.Count);
                if (to != f.Position && CesspitFish.Swims(to, map))
                {
                    Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
                    job.locomotionUrgency = LocomotionUrgency.Walk;
                    job.expiryInterval = 240;
                    f.jobs.StartJob(job, JobCondition.InterruptForced);
                }
                if (f.Position.ShouldSpawnMotesAt(map) && Rand.Chance(0.6f)) Glint(map, f.DrawPos);
            }
            if (Rand.Chance(0.3f)) Shimmer(map, d.centre);
            int day = GenDate.DaysPassed;
            for (int i = 0; i < ours.Count; i++)                             // watched
            {
                Pawn p = ours[i];
                if (p.Downed || !p.Awake() || !p.Position.InHorDistOf(d.centre, Watch) || !GenSight.LineOfSight(p.Position, d.centre, map, true)) continue;
                int had;
                if (seen.TryGetValue(p.thingIDNumber, out had) && had == day) continue;
                seen[p.thingIDNumber] = day;
                PitThoughts.Give(p, Thought);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(0.08f, JoyKindDefOf.Meditative);
            }
        }

        static void Scatter(Map map, Dance d, Pawn who)
        {
            d.on = false;
            for (int i = 0; i < d.dancers.Count; i++)
            {
                Pawn f = d.dancers[i];
                if (!Free(f)) continue;
                IntVec3 to = CellFinderLoose.GetFleeDest(f, new List<Thing> { who }, 14f);
                if (to.IsValid && to != f.Position) f.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Flee, to, who), JobCondition.InterruptForced);
            }
            d.dancers.Clear();
            Messages.Message("The crystal ribbons broke off their dance and slid away into the clear water: " + who.LabelShort + " came too close.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // crystal water with room for the ring, near the ribbons there are, and well away from every colonist
        static bool Spot(Map map, List<Pawn> have, out IntVec3 c)
        {
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int tries = 0; tries < 200; tries++)
            {
                IntVec3 x;
                if (have.Count > 0 && tries < 120) x = CellFinder.RandomClosewalkCellNear(have[tries % have.Count].Position, map, 8);
                else x = CellFinder.RandomCell(map);
                if (!CesspitFish.Swims(x, map)) continue;
                bool ok = true;
                for (int a = 0; a < 360 && ok; a += 45) if (!CesspitFish.Swims(Ring(x, a), map)) ok = false;
                for (int i = 0; i < ours.Count && ok; i++) if (ours[i].Position.InHorDistOf(x, PitWays.ShyRange + Radius + 3f)) ok = false;
                if (!ok) continue;
                c = x;
                return true;
            }
            c = IntVec3.Invalid;
            return false;
        }

        static IntVec3 Ring(IntVec3 c, float degrees)
        {
            Vector3 v = c.ToVector3Shifted() + Vector3Utility.FromAngleFlat(degrees) * Radius;
            return v.ToIntVec3();
        }

        static bool IsRibbon(Pawn p)
        {
            FishPawn f = p as FishPawn;
            return f != null && !f.Dead && f.Fish != null && f.Fish.defName == Ribbon;
        }

        static bool Free(Pawn p)
        {
            return p != null && p.Spawned && !p.Dead && !p.Downed && p.jobs != null && !p.InMentalState && !PitCatch.Lassoed(p as FishPawn);
        }

        // the last of the light running along a ribbon's white line
        static void Glint(Map map, Vector3 at)
        {
            FleckCreationData f = FleckMaker.GetDataStatic(at + new Vector3(Rand.Range(-0.3f, 0.3f), 0f, Rand.Range(-0.3f, 0.3f)), map, FleckDefOf.LightningGlow, Rand.Range(0.9f, 1.4f));
            f.instanceColor = new Color(1f, 0.9f, 0.65f, 0.55f);
            f.rotationRate = Rand.Range(-3f, 3f);
            map.flecks.CreateFleck(f);
        }

        static void Shimmer(Map map, IntVec3 c)
        {
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(Sound);
            if (s != null) try { s.PlayOneShot(new TargetInfo(c, map)); } catch { }
        }
    }
}
