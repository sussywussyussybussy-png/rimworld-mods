// THE GROUNDSKEEPER (Design/PitLeviathans.md, the thirtieth natural leviathan; the drowned garden's, 14 Dec). A
// decorator crab the size of the gardener's shed. Decorator crabs dress themselves in whatever grows round them; this one
// has dressed itself in the drowned garden: clipped topiary grows all over its back, a peacock and two balls and a
// little arch, with an urn lodged among them and the old sundial's bronze face stuck on its carapace like a shield. Its
// two great claws open and shut like shears. It goes up and down the walks at night clipping the garden back into shape,
// every hedge and every bed, as it has since the gardeners drowned. Divers call it the Groundskeeper.
//
//  WHY IT COMES: by itself while divers are in the garden (Drift every check), sooner when they take its garden apart
//    (a topiary, an urn, the sundial, +TakeBuild; PitSalvage), and soonest when they kill a topiary puffer, which it
//    clips (+KinBuild; FishSwim.cs). At OmenBuild (two less once it has been driven off), the omen: from somewhere in the
//    garden comes the snip, snip of shears, and the topiary birds on the lawn have all been clipped fresh in the night.
//  THE SCUTTLE (how it moves): a diver further than ScuttleFar and it scuttles at them down a lane (blunt 9-14, a stun
//    of 35), and it is where it stopped, and the urns and clippings shaken off its back on the way burst along the lane
//    behind it a moment later (blunt 5-8, a stun of 20). Get off the lane and stay off it.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE SHEARS: a diver within ShearReach, three times in five: its claws snip across them, two long blades crossing
//      on them in an X, then another X turned between (cut 7-12, a stun of 25). Stand between the blades, then step into
//      a spent one. Enraged, the first X again after.
//    - THE PARTERRE: a diver further off within BedReach: square beds laid round them in a checker of five by five, the
//      dark squares first, then the light ones (blunt 5-9, a stun of 20). Stand on a light square, then step onto a
//      dark one. Enraged, the dark ones again.
//    - THE SUNDIAL: further still: the shadow of its sundial goes round, one long blade sweeping right round it a step
//      at a time (blunt 6-10, a stun of 30). Keep ahead of it, or step over it once it has passed. Enraged, two shadows,
//      one either side.
//  SIGNATURE (the framework's): THE MAZE: hedges come up across the diver one row after another, sweeping over them from
//    one side to the other, each row with a gap in it somewhere different (cut 6-10, a stun of 25): be in the gap of
//    each row as it comes. Enraged, a second sweep across the first. At its last stand the shears snip on the diver too.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): dressed groundskeeper (its white and brown meat picked and dressed back in the
//    shell with garden herbs; cooked, a stove too) and for a day its eater has green fingers (PlantWorkSpeed +0.25);
//    claw sashimi (the meat of its great claw raw, sweet and cold, in long strands over shaved ice; raw) and for a day
//    the garden gives them more (PlantHarvestYield +0.1).
//  SLAIN: the topiary off its back (OS_PitGroundskeeperTopiary, the clipped peacock in its urn), and what it had
//    gathered into its garden: silver 20-40, steel 8-14 (old shears and trowels), gold 2-5.
//
// ErrorOnce 81241567 (the kill, in FishSwim.cs), 81241568 (taken, in PitSalvage), 81241569 (the scuttle); 81241570
// its dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Groundskeeper : PitLeviathan
    {
        public override string Key { get { return "Groundskeeper"; } }
        public override string Biome { get { return "Garden"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Groundskeeper"; } }
        public override string BroodCall { get { return "snaps its shears three times, and the things of the drowned garden come out from the beds to it"; } }

        public const string FishDef = "Fish_Pit_Groundskeeper", TopiaryDef = "OS_PitGroundskeeperTopiary", KinFish = "Fish_Pit_TopiaryPuffer";
        public const float OmenBuild = 6f, Drift = 0.01f, TakeBuild = 1f, KinBuild = 2f;
        public const float Reach = 34f, ScuttleFar = 17f, ScuttleLen = 16f, ScuttleHalf = 1.7f, UrnR = 1.5f;
        public const float ShearReach = 9f, ShearLen = 11f, ShearHalf = 0.7f;
        public const float BedReach = 20f, BedStep = 2.6f, BedR = 1.25f;
        public const float DialLen = 16f, DialHalf = 0.8f;
        public const float MazeLen = 12f, MazeHalf = 0.6f, MazeGap = 1.8f, MazeStep = 2.2f;
        public const int MoveGap = 520, MoveGapEnraged = 350, ScuttleWarn = 100, UrnAfter = 50, Urns = 4;
        public const int ShearWarn = 100, ShearEach = 45;
        public const int BedWarn = 110, BedEach = 60, BedSide = 5;
        public const int DialSteps = 16, DialWarn = 100, DialEach = 14;
        public const int MazeRows = 7, MazeWarn = 140, MazeEach = 34;
        const int MoveScuttle = 1;
        static readonly Color Hedge = new Color(0.4f, 0.75f, 0.35f), Shell = new Color(0.85f, 0.5f, 0.35f), Bronze = new Color(0.85f, 0.7f, 0.35f);

        static bool InTheGarden(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Garden";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Groundskeeper");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Hedge, 3f);
        }

        // From CompPitSalvage: its garden taken apart.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheGarden(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "Topiary" && defName != "GardenUrn" && defName != "Sundial") return;
            Add(map, at, TakeBuild, "*snip... snip...*");
        }

        // From FishPawn.Kill: one of the topiary puffers it clips, killed.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheGarden(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*the shears stop*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0) r.build += Drift;
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*snip, snip*", Hedge, 2.5f);
                Messages.Message("From somewhere in the drowned garden, behind the hedges, comes a sound like shears: snip, snip, and then nothing, and then snip. The topiary birds on the lawn have all been clipped fresh, every one, and the clippings lie on the silt round them in neat green rings. Something big is going down the walks.",
                    ours.Count > 0 ? new LookTargets(ours[0]) : LookTargets.Invalid, MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            if (r.state == PitLeviathanRecord.Omen)
            {
                if (now - r.omenTick < OmenTicks) return;
                Pawn p = Spawn(map, r);
                if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                r.build = 0f; r.bareUntil = -1;
                Provoke(r);
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Groundskeeper comes down the walk again" : "The Groundskeeper",
                    (r.scarred
                        ? "It is the Groundskeeper again, coming down the gravel walk with its garden on its back, the topiary your divers hacked grown back and clipped neat. The garden has been put to rights since. It has come to put you out of it.\n\n"
                        : "Down the gravel walk of the drowned garden comes a decorator crab the size of the gardener's shed. Decorator crabs dress themselves in whatever grows round them, and this one has dressed itself in the garden: clipped topiary all over its back, a peacock and two balls and a little arch, an urn lodged among them, and the bronze face of the old sundial stuck on its shell like a shield. Its two great claws open and shut like shears. It has kept the garden since the gardeners drowned, every hedge and every bed. Divers will call it the Groundskeeper.\n\n")
                    + "It scuttles at you if you keep off, and the urns shaken off its back burst along its track behind it: get off the lane and stay off it.\n\n"
                    + "Near, its shears snip across you in an X, and then another: stand between the blades. Further, it lays the beds out round you in a checker, dark then light: stand on the light, then the dark. Far off, its sundial's shadow goes round: keep ahead of it. And sometimes the hedges come up across you row after row, each with a gap in it somewhere else: be in the gap.\n\n"
                    + "It has not come to be driven off. It fights to the end.",
                    LetterDefOf.ThreatBig, new LookTargets(p));
            }
        }

        static void Provoke(PitLeviathanRecord r)
        {
            if (r.provoked || r.pawn == null) return;
            r.provoked = true;
            Pawn p = r.pawn;
            if (p.mindState != null && p.mindState.mentalStateHandler != null)
                p.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, transitionSilently: true);
        }

        // THE MAZE: rows of hedge sweeping over the diver, each with a gap somewhere else; enraged, a second sweep across
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            Vector3 u = c - p.DrawPos; u.y = 0f;
            u = u.sqrMagnitude < 0.01f ? new Vector3(0f, 0f, 1f) : u.normalized;
            int last = Maze(m, p, c, u, MazeWarn);
            if (phase >= 2) last = Mathf.Max(last, Maze(m, p, c, new Vector3(u.z, 0f, -u.x), last + 60));
            if (phase >= 3) last = Mathf.Max(last, Shears(m, p, c, MazeWarn + 40, false));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the maze*", Hedge, 3.5f);
        }

        // the maze: MazeRows rows across u, from behind the diver to past them, each two lanes with a gap between; returns the last tick
        static int Maze(PitLeviathanMap m, Pawn p, Vector3 c, Vector3 u, int warn)
        {
            Vector3 v = new Vector3(u.z, 0f, -u.x);
            int last = warn;
            float prev = 0f;
            for (int k = 0; k < MazeRows; k++)
            {
                float along = (k - (MazeRows - 1) / 2f) * MazeStep;
                float gap = Mathf.Clamp(prev + Rand.Range(-4f, 4f), -MazeLen + 3f, MazeLen - 3f);      // near the last gap, so it can be reached
                prev = gap;
                Vector3 row = c - u * along;
                int when = warn + k * MazeEach;
                m.Blow(PitLeviathanMark.Lane, p, row - v * MazeLen, row + v * (gap - MazeGap), MazeHalf, 0f, when, DamageDefOf.Cut, 6, 10, 25, 0f, Hedge, null);
                m.Blow(PitLeviathanMark.Lane, p, row + v * (gap + MazeGap), row + v * MazeLen, MazeHalf, 0f, when, DamageDefOf.Cut, 6, 10, 25, 0f, Hedge, null);
                last = when;
            }
            return last;
        }

        public override void Present(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            r.lastHp = Hp(p);
            if (r.state == PitLeviathanRecord.Fleeing || r.state == PitLeviathanRecord.Leaving)
            {
                if (p.Position.InHorDistOf(r.moveA.ToIntVec3(), 3f) || now > r.moveEnd)
                {
                    p.Destroy();
                    r.pawn = null; r.lastLeft = now;
                    r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                    Messages.Message("The Groundskeeper has gone back down the walks into the dark of the garden, and after a while, far off, the shears have begun again: snip, snip. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveScuttle)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Stop(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Groundskeeper's scuttle: " + e, 81241569); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > ScuttleFar && Rand.Chance(0.55f)) StartScuttle(map, r, target);
            else if (dist <= ShearReach && Rand.Chance(0.6f)) StartShears(map, r, target);
            else if (dist <= BedReach) StartParterre(map, r, target);
            else StartSundial(map, r, target);
            r.nextMove = Mathf.Max(r.nextMove, now + (Enraged(r) ? MoveGapEnraged : MoveGap) + Rand.Range(0, 120));
        }

        int Warn(PitLeviathanRecord r, int ticks) { return Enraged(r) ? ticks * 3 / 5 : ticks; }

        static void Hold(Pawn p, int warn)
        {
            if (p.jobs != null) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
        }

        static void Face(Pawn p, Vector3 to)
        {
            Vector3 dir = to - p.DrawPos; dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f) p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
        }

        // the scuttle: down a lane at the diver, and the urns off its back burst along the lane behind it
        void StartScuttle(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float dist = dir.magnitude;
            Vector3 u = dist < 0.1f ? Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) : dir / dist;
            float len = Mathf.Min(ScuttleLen, dist + 2f);
            IntVec3 to = IntVec3.Invalid;
            for (float l = len; l > 2f && !to.IsValid; l -= 1f)
            {
                IntVec3 c = (me + u * l).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) { to = c; len = l; }
            }
            if (!to.IsValid) { StartSundial(map, r, target); return; }
            Vector3 end = to.ToVector3Shifted(); end.y = 0f;
            int warn = Warn(r, ScuttleWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Lane, p, me, end, ScuttleHalf, 0f, warn, DamageDefOf.Blunt, 9, 14, 35, 0f, Shell, null);
            for (int k = 1; k <= Urns; k++)
            {
                Vector3 at = me + (end - me) * (k / (float)(Urns + 1)) + new Vector3(u.z, 0f, -u.x) * Rand.Range(-1f, 1f);
                m.Blow(PitLeviathanMark.Disc, p, at, at, UrnR, 0f, warn + UrnAfter + k * 8, DamageDefOf.Blunt, 5, 8, 20, 0f, Bronze, null);
            }
            r.move = MoveScuttle; r.moveA = end; r.moveFire = Find.TickManager.TicksGame + warn + 10;
            Face(p, end);
            Hold(p, warn + 10);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it scuttles*", Shell, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + UrnAfter + Urns * 8;
        }

        static void Stop(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 6; k++) MoteMaker.ThrowText(p.DrawPos + Vector3Utility.FromAngleFlat(k * 60f) * 1.6f, map, "~", Hedge, 1.5f);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*CLACK*", Shell, 3f);
        }

        // the shears: an X of blades crossing on c, then another turned between; returns the last tick
        static int Shears(PitLeviathanMap m, Pawn p, Vector3 c, int warn, bool again)
        {
            float a0 = Rand.Range(0f, 90f);
            int last = warn;
            for (int s = 0; s < (again ? 3 : 2); s++)
            {
                float a = a0 + (s == 1 ? 45f : 0f);
                int when = warn + s * ShearEach;
                for (int k = 0; k < 2; k++)
                {
                    Vector3 u = Vector3Utility.FromAngleFlat(a + k * 90f);
                    m.Blow(PitLeviathanMark.Lane, p, c - u * ShearLen, c + u * ShearLen, ShearHalf, 0f, when, DamageDefOf.Cut, 7, 12, 25, 0f, s == 1 ? Bronze : Shell, null);
                }
                last = when;
            }
            return last;
        }

        void StartShears(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, ShearWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            int last = Shears(m, p, c, warn, Enraged(r));
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*snip*", Shell, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the parterre: a checker of square beds round the diver, the dark squares first, then the light; enraged, the dark again
        void StartParterre(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, BedWarn), each = Enraged(r) ? BedEach * 4 / 5 : BedEach;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 u = Vector3Utility.FromAngleFlat(Rand.Range(0f, 90f)), v = new Vector3(u.z, 0f, -u.x);
            int last = warn;
            int waves = Enraged(r) ? 3 : 2;
            for (int w = 0; w < waves; w++)
            {
                int when = warn + w * each;
                for (int i = 0; i < BedSide; i++)
                    for (int k = 0; k < BedSide; k++)
                    {
                        if ((i + k) % 2 != w % 2) continue;
                        Vector3 at = c + u * ((i - (BedSide - 1) / 2f) * BedStep) + v * ((k - (BedSide - 1) / 2f) * BedStep);
                        m.Blow(PitLeviathanMark.Disc, p, at, at, BedR, 0f, when, DamageDefOf.Blunt, 5, 9, 20, 0f, w % 2 == 0 ? Hedge : Bronze, null);
                    }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the beds*", Hedge, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the sundial: one long shadow going right round it a step at a time; enraged, two, one either side
        void StartSundial(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, DialWarn), each = Enraged(r) ? DialEach * 4 / 5 : DialEach;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float aim = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat();
            float sign = Rand.Bool ? 1f : -1f;
            float start = aim - sign * 90f;      // it starts a quarter round behind the diver, so there is time to see it come
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int last = warn;
            for (int k = 0; k < DialSteps; k++)
            {
                int when = warn + k * each;
                for (int s = 0; s < (Enraged(r) ? 2 : 1); s++)
                {
                    Vector3 u = Vector3Utility.FromAngleFlat(start + sign * k * 360f / DialSteps + s * 180f);
                    m.Blow(PitLeviathanMark.Lane, p, me + u * 1.5f, me + u * DialLen, DialHalf, 0f, when, DamageDefOf.Blunt, 6, 10, 30, 0f, Bronze, null);
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the shadow goes round*", Bronze, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing tp = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(TopiaryDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                tp = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (tp == null || !GenPlace.TryPlaceThing(tp, at, map, ThingPlaceMode.Near)) tp = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Silver", Rand.RangeInclusive(20, 40));
                Drop(map, at, "Steel", Rand.RangeInclusive(8, 14));
                Drop(map, at, "Gold", Rand.RangeInclusive(2, 5));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*quiet*", Hedge, 3f);
            Find.LetterStack.ReceiveLetter("The Groundskeeper is dead",
                "It has gone down on the gravel walk with its claws open and its garden still on its back, and the shears are quiet. The drowned garden will grow shaggy now, the hedges and the beds and the birds on the lawn, the way gardens do when nobody keeps them.\n\n"
                + "Under it, where it had raked them together into a bed of its own, were coins, old silver from the gardeners' pockets and a little gold, and the gardeners' tools: shears, trowels, a rake head, rusted but good steel."
                + (tp != null ? " Your divers have cut the topiary peacock off its back with the urn it grew in, and it is still clipped neat." : "")
                + "\n\nIts meat is sweet. Dress it back in its shell with herbs; or cut the great claw raw over ice.",
                LetterDefOf.PositiveEvent, tp != null ? new LookTargets(tp) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
        }

        static void Drop(Map map, IntVec3 at, string def, int n)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            while (d != null && n > 0)
            {
                Thing t = ThingMaker.MakeThing(d);
                t.stackCount = Mathf.Min(n, d.stackLimit);
                n -= t.stackCount;
                GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
            }
        }
    }
}
