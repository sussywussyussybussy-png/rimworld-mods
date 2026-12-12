// PADDLING IN THE SHALLOWS (round 1551). The crystal shallows had plenty to watch from the sand (the minnows' boil,
// the perch's rainbows, the ribbons' dance) and nothing to go in for. Now, on the cesspit's own sea, on a warm dry day
// (from 9 to 18 o'clock, outdoors at Warm degrees or more, no rain, nothing hostile about), a colonist after recreation
// may go paddling (OS_PitPaddleJoy, a JoyGiver; the job OS_PitPaddle, quiet recreation): they wade out to a shallow
// cell of crystal water near the sand (never in the whirlpool) and stand there a while, ankle deep, looking about.
// Every 250 ticks of it (Look):
//  - THE MINNOWS COME. A wader who keeps still is not a wader: the glass minnows stop being shy of them (PitWays.Shy
//    asks Calm), and up to Drawn idle ones within MinnowReach swim over to their feet. With one at their feet,
//    "*nibble*" now and then, and the first time each paddle "the minnows nibbled my toes" (OS_PitThought_MinnowNibble,
//    +3, half a day).
//  - SOMETHING WARM UNDERFOOT. One time in three the paddler picks a cell beside a sunsucker basking on the sand by day
//    (PitLiveLight.Bask); within a step of one, it lifts off the bottom in a cloud of sand and flaps away, and they
//    "trod on something warm" (OS_PitThought_SunsuckerUnderfoot, +2, half a day). Once a paddle.
//  - TOES IN THE SAND. Each look, FindChance (once a paddle, about one paddle in three): their toes find something in
//    the crystal sand, put down on the nearest dry sand with a message: sea glass (2 to 5), a tide shell or two, or,
//    one time in ten, a sea pearl.
// Not saved but the job's own flags. ErrorOnce 81237530 to 81237531. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitPaddle
    {
        public const string JobName = "OS_PitPaddle", Nibble = "OS_PitThought_MinnowNibble", Underfoot = "OS_PitThought_SunsuckerUnderfoot";
        public const string Minnow = "Fish_Pit_GlassMinnow";
        public const int From = 9, Until = 18, Drawn = 2;
        public const float Warm = 16f, MinnowReach = 14f, FindChance = 0.045f, NearSunsucker = 1f / 3f;

        static readonly Dictionary<int, List<IntVec3>> spots = new Dictionary<int, List<IntVec3>>();     // surface map id -> shallow cells by the sand
        static readonly Dictionary<int, int> spotsDay = new Dictionary<int, int>();

        // a good day for it on this map
        public static bool Fine(Map map)
        {
            if (map == null || !Cesspit.IsSurface(map)) return false;
            int h = GenLocalDate.HourOfDay(map);
            if (h < From || h >= Until) return false;
            if (map.weatherManager.RainRate > 0.05f || map.mapTemperature.OutdoorTemp < Warm) return false;
            return !GenHostility.AnyHostileActiveThreatToPlayer(map, false, false);
        }

        // the glass minnows are not shy of someone standing still in the water, paddling (from PitWays.Tick)
        public static bool Calm(Pawn fish, Pawn colonist)
        {
            FishPawn f = fish as FishPawn;
            if (f == null || f.Fish == null || f.Fish.defName != Minnow || colonist == null) return false;
            Job j = colonist.CurJob;
            return j != null && j.def != null && j.def.defName == JobName && colonist.Position == j.targetA.Cell;
        }

        static bool Shallow(IntVec3 c, Map map)
        {
            TerrainDef t = c.GetTerrain(map);
            return t != null && t.defName == Cesspit.WaterDef;
        }

        // shallow crystal water within two cells of dry sand, out of the whirlpool; worked out once a day per map
        static List<IntVec3> Spots(Map map)
        {
            List<IntVec3> l;
            int day = GenDate.DaysPassed, had;
            if (spots.TryGetValue(map.uniqueID, out l) && spotsDay.TryGetValue(map.uniqueID, out had) && had == day) return l;
            l = new List<IntVec3>();
            IntVec3 mid = CesspitWhirl.Center(map);
            foreach (IntVec3 c in map.AllCells)
            {
                if (!Shallow(c, map) || !c.Standable(map) || c.InHorDistOf(mid, CesspitWhirl.Radius)) continue;
                bool sand = false;
                for (int k = 1; k < GenRadial.NumCellsInRadius(2f) && !sand; k++)
                {
                    IntVec3 n = c + GenRadial.RadialPattern[k];
                    if (n.InBounds(map) && !CesspitFish.IsCrystal(n, map) && n.Standable(map)) sand = true;
                }
                if (sand) l.Add(c);
            }
            spots[map.uniqueID] = l;
            spotsDay[map.uniqueID] = day;
            return l;
        }

        static bool Ok(Pawn p, IntVec3 c)
        {
            Map map = p.Map;
            return c.InBounds(map) && Shallow(c, map) && c.Standable(map) && !CesspitWhirl.In(c, map) && c.GetFirstPawn(map) == null
                && c.InAllowedArea(p) && p.CanReserveAndReach(c, PathEndMode.OnCell, Danger.None);
        }

        // where this colonist would paddle; Invalid if nowhere
        public static IntVec3 Spot(Pawn p)
        {
            Map map = p.Map;
            if (Rand.Chance(NearSunsucker))
            {
                IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++)
                {
                    FishPawn f = all[i] as FishPawn;
                    if (f == null || f.Dead || f.Fish == null || f.Fish.defName != PitLiveLight.Sunsucker || f.CurJobDef != JobDefOf.Wait) continue;
                    if (!f.Position.InHorDistOf(p.Position, 60f)) continue;
                    foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(f))
                        if (Ok(p, c)) return c;
                }
            }
            List<IntVec3> l = Spots(map);
            if (l.Count == 0) return IntVec3.Invalid;
            IntVec3 best = IntVec3.Invalid;
            float bestD = float.MaxValue;
            for (int k = 0; k < 30; k++)
            {
                IntVec3 c = l[Rand.Range(0, l.Count)];
                float d = c.DistanceToSquared(p.Position);
                if (d >= bestD || !Ok(p, c)) continue;
                best = c; bestD = d;
            }
            return best;
        }

        // every 250 ticks of paddling, from the job
        public static void Look(Pawn p, JobDriver_PitPaddle d)
        {
            Map map = p.Map;
            if (map == null) return;
            if (!Fine(map)) { d.EndJobWith(JobCondition.Succeeded); return; }
            if (p.Position != d.job.targetA.Cell) return;
            if (Rand.Chance(0.35f)) p.Rotation = Rot4.Random;                         // looking about
            if (Rand.Chance(0.5f) && p.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(p.DrawPos, map, 0.6f, 0.4f);
            Minnows(p, d, map);
            if (!d.trod) Sunsucker(p, d, map);
            if (!d.found && Rand.Chance(FindChance)) Toes(p, d, map);
        }

        static void Minnows(Pawn p, JobDriver_PitPaddle d, Map map)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int close = 0, sent = 0;
            Pawn atFeet = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != Minnow || f.Faction != null || f.InMentalState) continue;
                float dd = (f.Position - p.Position).LengthHorizontalSquared;
                if (dd <= 2.3f * 2.3f) { close++; atFeet = f; continue; }
                if (sent >= Drawn || dd > MinnowReach * MinnowReach || !PitLife.Idle(f)) continue;
                IntVec3 to;
                Pawn by = p;
                if (!CellFinder.TryFindRandomCellNear(p.Position, map, 2, delegate(IntVec3 c) { return c != by.Position && CesspitFish.Swims(c, map) && c.GetFirstPawn(map) == null; }, out to, 20)) continue;
                Job j = JobMaker.MakeJob(JobDefOf.Goto, to);
                j.locomotionUrgency = LocomotionUrgency.Walk;
                j.expiryInterval = 900;
                f.jobs.StartJob(j, JobCondition.InterruptForced);
                sent++;
            }
            if (close == 0 || !Rand.Chance(0.5f)) return;
            if (atFeet.Position.ShouldSpawnMotesAt(map)) MoteMaker.ThrowText(atFeet.DrawPos, map, "*nibble*", new Color(0.8f, 0.95f, 0.9f), 2f);
            if (d.nibbled) return;
            d.nibbled = true;
            PitThoughts.Give(p, Nibble);
        }

        static void Sunsucker(Pawn p, JobDriver_PitPaddle d, Map map)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != PitLiveLight.Sunsucker || f.Faction != null || f.jobs == null) continue;
                if ((f.Position - p.Position).LengthHorizontalSquared > 2.1f) continue;
                d.trod = true;
                for (int k = 0; k < 4; k++)
                    FleckMaker.ThrowDustPuffThick(f.DrawPos + new Vector3(Rand.Range(-0.6f, 0.6f), 0f, Rand.Range(-0.6f, 0.6f)), map, Rand.Range(0.6f, 1.1f), new Color(0.93f, 0.86f, 0.62f, 0.8f));
                MoteMaker.ThrowText(p.DrawPos, map, "*something warm*", new Color(1f, 0.8f, 0.4f), 2.5f);
                IntVec3 to;
                Pawn by = p;
                if (CellFinder.TryFindRandomCellNear(f.Position, map, 7, delegate(IntVec3 c) { return CesspitFish.Swims(c, map) && c.DistanceToSquared(by.Position) > 16; }, out to, 30))
                {
                    Job j = JobMaker.MakeJob(JobDefOf.Flee, to, p);
                    j.locomotionUrgency = LocomotionUrgency.Sprint;
                    f.jobs.StartJob(j, JobCondition.InterruptForced);
                }
                PitThoughts.Give(p, Underfoot);
                return;
            }
        }

        static void Toes(Pawn p, JobDriver_PitPaddle d, Map map)
        {
            d.found = true;
            float r = Rand.Value;
            string def = r < 0.1f ? "OS_SeaPearl" : r < 0.4f ? "OS_TideShell" : "OS_SeaGlass";
            int n = def == "OS_SeaPearl" ? 1 : def == "OS_TideShell" ? Rand.RangeInclusive(1, 2) : Rand.RangeInclusive(2, 5);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            if (td == null) return;
            Thing t = ThingMaker.MakeThing(td);
            t.stackCount = n;
            IntVec3 at = p.Position;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(p.Position, 6f, false))
                if (c.InBounds(map) && !CesspitFish.IsCrystal(c, map) && c.Standable(map)) { at = c; break; }
            if (!GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near)) return;
            if (p.Position.ShouldSpawnMotesAt(map)) MoteMaker.ThrowText(p.DrawPos, map, "*found something*", new Color(0.85f, 0.95f, 1f), 2.5f);
            Messages.Message(p.LabelShort + " was paddling in the crystal water and felt something with " + p.Possessive() + " toes: " + (n > 1 ? t.LabelNoCount + " (" + n + ")" : Find.ActiveLanguageWorker.WithIndefiniteArticle(t.LabelNoCount))
                + ". It has been put down on the sand.", new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
        }
    }

    // standing ankle deep in the crystal water a while (target A: the cell)
    public class JobDriver_PitPaddle : JobDriver
    {
        public bool nibbled, trod, found;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            yield return Toils_Goto.GotoCell(TargetIndex.A, PathEndMode.OnCell);
            Toil paddle = ToilMaker.MakeToil("OS_PitPaddle");
            paddle.tickAction = delegate
            {
                JoyUtility.JoyTickCheckEnd(pawn, 1, JoyTickFullJoyAction.EndJob, 1f, null);
                if (!pawn.IsHashIntervalTick(250)) return;
                try { PitPaddle.Look(pawn, this); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] paddling in the shallows: " + e, 81237530); }
            };
            paddle.handlingFacing = true;
            paddle.defaultCompleteMode = ToilCompleteMode.Delay;
            paddle.defaultDuration = job.def.joyDuration;
            yield return paddle;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref nibbled, "osNibbled", false);
            Scribe_Values.Look(ref trod, "osTrod", false);
            Scribe_Values.Look(ref found, "osFound", false);
        }
    }

    // RECREATION: on the cesspit's own sea, on a warm dry day, a colonist goes paddling
    public class JoyGiver_PitPaddle : JoyGiver
    {
        public override Job TryGiveJob(Pawn pawn)
        {
            if (pawn == null || pawn.Map == null || !PitPaddle.Fine(pawn.Map)) return null;
            if (!JoyUtility.EnjoyableOutsideNow(pawn, null)) return null;
            IntVec3 c = PitPaddle.Spot(pawn);
            if (!c.IsValid) return null;
            return JobMaker.MakeJob(def.jobDef, c);
        }
    }
}
