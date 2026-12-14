// OLD MIDNIGHT (Design/PitLeviathans.md, the thirty-sixth natural leviathan; the drowned clockworks', 14 Dec). A
// chambered nautilus as big as a bandstand whose shell has grown into the face of a clock: the coil of it ivory and
// numbered round its rim in black, the chambers inside it ticking, and two of its tentacles, longer than the rest and
// stiff and black, sweeping round in front of the shell like an hour hand and a minute hand. It keeps the clockworks'
// time, and nobody knows what time that is. Divers call it Old Midnight.
//
//  WHY IT COMES: by itself while divers are in the drowned clockworks (Drift every check, MidnightDrift more between
//    23:00 and 1:00), sooner when they take the clock's own parts (a winding key, a pendulum bob, an hour bell, a
//    driving weight: they stop the clock, +TakeBuild; PitSalvage), and soonest when they kill the tick crabs that keep
//    the seconds (+KinBuild; FishSwim.cs). At OmenBuild (two less once it has been driven off), the omen: every hour
//    bell in the clockworks strikes thirteen.
//  THE ESCAPEMENT (how it moves): a diver further than StepFar and it comes on the way an escapement lets a clock go,
//    in jerks: StepCount ticks along the line to them, each landing hard (blunt 8-12, a stun of 30), and it is at the
//    last. Step off its line between the ticks.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE HANDS: a diver within HandsReach, three times in five: its hour hand and its minute hand sweep round it,
//      the minute hand long and fast, the hour hand short and slow (cut 6-10, a stun of 20). Stay ahead of the minute
//      hand, or get inside it. Enraged, the minute hand goes round the other way.
//    - THE PENDULUM: one time in two: a long bob swings across the diver, back and forth, PendulumSwings times (blunt
//      9-13, a stun of 40). Time it, and step through behind it.
//    - THE CHIME: otherwise: rings of sound go out from it one after another, every other one (blunt 5-9, a stun of 60:
//      deafened). Stand between them.
//  SIGNATURE (the framework's): MIDNIGHT STRIKES: twelve hours struck round it, one by one, clockwise, each a lane out
//    from it (blunt 10-15, a stun of 45), so that the gap goes round like a hand: follow it. Enraged, thirteen, and a
//    second count the other way. At its last stand, the chime too. It fights to the end (provoked as it comes; the
//    framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): old midnight braised in its own chamber (the hood and arms braised slow in one
//    of the shell's own chambers; cooked, a stove too) and for a day its eater keeps good time at any work
//    (WorkSpeedGlobal +0.15); midnight sashimi (the hood, raw, sliced and laid round the plate like the hours of a
//    dial; raw) and for a day its eater can stay up past midnight (rest falls 30% slower).
//  SLAIN: the face of its shell, cut out whole and set in a frame as a dial (OS_PitMidnightDial), and what it had
//    swallowed of the clockworks: steel 30-50, gold 6-10, components 2-3.
//
// ErrorOnce 81241631 (the kill, in FishSwim.cs), 81241632 (taken, in PitSalvage), 81241633 (the escapement); 81241634
// its dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Midnight : PitLeviathan
    {
        public override string Key { get { return "Midnight"; } }
        public override string Biome { get { return "Clock"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "Old Midnight"; } }
        public override string BroodCall { get { return "strikes, once, and everything in the clockworks that ticks comes to it"; } }

        public const string FishDef = "Fish_Pit_Midnight", DialDef = "OS_PitMidnightDial", KinFish = "Fish_Pit_TickCrab";
        public const float OmenBuild = 6f, Drift = 0.01f, MidnightDrift = 0.02f, TakeBuild = 1f, KinBuild = 1.2f;
        public const float Reach = 36f, StepFar = 14f, StepR = 2.2f, StepOver = 4f;
        public const float HandsReach = 12f, MinuteLen = 16f, MinuteHalf = 0.85f, HourLen = 9f, HourHalf = 1.4f, MinuteTurn = 15f, HourTurn = 5f;
        public const float PendulumLen = 20f, PendulumHalf = 1.5f, PendulumSweep = 7f;
        public const float ChimeStep = 2.6f, ChimeBand = 1.1f;
        public const float StrikeLen = 20f, StrikeHalf = 1.1f;
        public const int MoveGap = 520, MoveGapEnraged = 350, StepWarn = 90, StepCount = 4, StepBeat = 26;
        public const int HandsWarn = 90, HandsSteps = 24, HandsBeat = 9;
        public const int PendulumWarn = 100, PendulumSwings = 6, PendulumBeat = 28;
        public const int ChimeWarn = 90, ChimeRings = 8, ChimeBeat = 22;
        public const int StrikeWarn = 160, StrikeBeat = 22, StrikeAgain = 60;
        const int MoveStep = 1;
        static readonly Color Brass = new Color(0.9f, 0.75f, 0.35f), Ivory = new Color(0.95f, 0.92f, 0.82f), Night = new Color(0.25f, 0.25f, 0.45f), Chime = new Color(0.75f, 0.85f, 1f);

        static bool InTheClockworks(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Clock";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Midnight");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Brass, 3f);
        }

        // From CompPitSalvage: the clock's own parts taken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheClockworks(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "WindingKey" && defName != "WindingKeyLit" && defName != "PendulumBob" && defName != "HourBell" && defName != "DrivingWeight") return;
            Add(map, at, TakeBuild, "*the clock misses a beat*");
        }

        // From FishPawn.Kill: a tick crab, killed in the clockworks.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheClockworks(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*a second is lost*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 23 || h < 1 ? MidnightDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*BONG*", Brass, 2.5f);
                Messages.Message("Every hour bell in the drowned clockworks has begun to strike, all of them together, slow, and the divers are counting without meaning to: ten, eleven, twelve. Thirteen. The great wheels overhead have stopped. Somewhere in the dark something else is ticking.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "Old Midnight comes again" : "Old Midnight",
                    (r.scarred
                        ? "It is Old Midnight again, its face mended where your divers cracked it, the numbers painted back on. Somebody stopped the clock.\n\n"
                        : "It comes out of the dark of the case behind the great wheels: a chambered nautilus as big as a bandstand, and its shell has grown into the face of a clock, ivory, numbered round the rim in black. Two of its arms, longer than the rest, stiff and black, go round in front of it like hands. You can hear it ticking. It keeps the clockworks' time. Divers will call it Old Midnight.\n\n")
                    + "Keep away and it comes on the way a clock goes, in jerks: tick, tick, tick, tick, along the line to you. Get off its line between the ticks.\n\n"
                    + "Near, its hands sweep round it, the minute hand long and fast, the hour hand short and slow: stay ahead of the minute hand, or get inside it. A pendulum swings across you, back and forth: time it and step through behind it. Its chime goes out in rings: stand between them. And when it has had enough it strikes midnight, twelve hours round it one by one, and the gap goes round like a hand: follow it.\n\n"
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

        // MIDNIGHT STRIKES: twelve lanes round it one by one, clockwise; enraged, thirteen, and a count the other way
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            float a0 = target != null ? Toward(p, target.DrawPos).AngleFlat() : Rand.Range(0f, 360f);
            int hours = phase >= 2 ? 13 : 12;
            int last = Strike(m, p, a0 + 180f, hours, 1f, StrikeWarn);
            if (phase >= 2) last = Mathf.Max(last, Strike(m, p, a0 + 15f, hours, -1f, StrikeWarn + StrikeAgain));
            if (phase >= 3) last = Mathf.Max(last, Chimes(m, p, last + 20, ChimeRings));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*midnight*", Night, 3.5f);
        }

        static int Strike(PitLeviathanMap m, Pawn p, float a0, int hours, float dir, int warn)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            int last = warn;
            for (int k = 0; k < hours; k++)
            {
                Vector3 u = Vector3Utility.FromAngleFlat(a0 + dir * k * 30f);
                int when = warn + k * StrikeBeat;
                m.Blow(PitLeviathanMark.Lane, p, me + u * 1.8f, me + u * StrikeLen, StrikeHalf, 0f, when, DamageDefOf.Blunt, 10, 15, 45, 0f, (k & 1) == 0 ? Night : Brass, null);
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
                    Messages.Message("Old Midnight has gone back into the dark of the case. The great wheels have begun to turn again. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveStep)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Midnight's escapement: " + e, 81241633); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > StepFar && Rand.Chance(0.5f)) StartSteps(map, r, target);
            else if (dist <= HandsReach && Rand.Chance(0.6f)) StartHands(map, r, target);
            else if (Rand.Chance(0.5f)) StartPendulum(map, r, target);
            else StartChime(map, r);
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

        static Vector3 Toward(Pawn p, Vector3 to)
        {
            Vector3 d = to - p.DrawPos; d.y = 0f;
            if (d.sqrMagnitude < 0.01f) d = p.Rotation.FacingCell.ToVector3();
            return d.normalized;
        }

        static IntVec3 Stand(Map map, Vector3 end, Vector3 u, float over)
        {
            for (float back = 0f; back < over; back += 1f)
            {
                IntVec3 q = (end - u * back).ToIntVec3();
                if (q.InBounds(map) && q.Standable(map)) return q;
            }
            return IntVec3.Invalid;
        }

        // the escapement: tick, tick, tick, tick along the line to the diver, each landing hard; it is at the last
        void StartSteps(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, StepWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 u = Toward(p, target.DrawPos);
            Vector3 end = target.DrawPos + u * StepOver; end.y = 0f;
            IntVec3 c = Stand(map, end, u, StepOver + 2f);
            if (!c.IsValid) { StartPendulum(map, r, target); return; }
            Vector3 e = c.ToVector3Shifted(); e.y = 0f;
            int last = warn;
            for (int k = 1; k <= StepCount; k++)
            {
                Vector3 at = Vector3.Lerp(me, e, k / (float)StepCount);
                last = warn + (k - 1) * StepBeat;
                m.Blow(PitLeviathanMark.Disc, p, at, at, StepR, 0f, last, DamageDefOf.Blunt, 8, 12, 30, 0f, (k & 1) == 0 ? Brass : Ivory, null);
            }
            r.move = MoveStep; r.moveA = e; r.moveFire = Find.TickManager.TicksGame + last;
            Face(p, target.DrawPos);
            Hold(p, last + 20);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*tick tock*", Brass, 3f);
            r.nextMove = Find.TickManager.TicksGame + last + 40;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*tock*", Brass, 3f);
        }

        // the hands: the minute hand long and fast, the hour hand short and slow, sweeping round it
        void StartHands(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, HandsWarn), last = warn;
            Vector3 me = p.DrawPos; me.y = 0f;
            float a0 = Toward(p, target.DrawPos).AngleFlat();
            float minute = a0 - 90f, hour = a0 + 120f, dir = Enraged(r) ? -1f : 1f;
            for (int k = 0; k < HandsSteps; k++)
            {
                int when = warn + k * HandsBeat;
                Vector3 mu = Vector3Utility.FromAngleFlat(minute + dir * k * MinuteTurn), hu = Vector3Utility.FromAngleFlat(hour + k * HourTurn);
                m.Blow(PitLeviathanMark.Lane, p, me + mu * 1.6f, me + mu * MinuteLen, MinuteHalf, 0f, when, DamageDefOf.Cut, 6, 10, 20, 0f, Night, null);
                if ((k & 1) == 0) m.Blow(PitLeviathanMark.Lane, p, me + hu * 1.6f, me + hu * HourLen, HourHalf, 0f, when, DamageDefOf.Cut, 6, 10, 20, 0f, Brass, null);
                last = when;
            }
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the hands go round*", Night, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the pendulum: a long bob across the diver, swinging back and forth
        void StartPendulum(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, PendulumWarn), last = warn;
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 along = Toward(p, c), across = Vector3Utility.FromAngleFlat(along.AngleFlat() + 90f);
            for (int k = 0; k < PendulumSwings; k++)
            {
                float off = ((k & 1) == 0 ? -1f : 1f) * PendulumSweep * (k < 2 ? 0.5f : 1f);
                Vector3 mid = c + along * off;
                int when = warn + k * PendulumBeat;
                m.Blow(PitLeviathanMark.Lane, p, mid - across * PendulumLen / 2f, mid + across * PendulumLen / 2f, PendulumHalf, 0f, when, DamageDefOf.Blunt, 9, 13, 40, 0f, (k & 1) == 0 ? Brass : Ivory, null);
                last = when;
            }
            m.Blow(PitLeviathanMark.Lane, p, c - across * PendulumLen / 2f, c + across * PendulumLen / 2f, PendulumHalf, 0f, last + PendulumBeat, DamageDefOf.Blunt, 9, 13, 40, 0f, Brass, null);
            last += PendulumBeat;
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the pendulum*", Brass, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the chime: rings of sound out from it, every other one
        static int Chimes(PitLeviathanMap m, Pawn p, int warn, int rings)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            int last = warn;
            for (int k = 0; k < rings; k++)
            {
                float rad = 2.5f + k * ChimeStep * 2f;
                int when = warn + k * ChimeBeat;
                m.Blow(PitLeviathanMark.Ring, p, me, me, rad + ChimeBand, Mathf.Max(0.5f, rad - ChimeBand), when, DamageDefOf.Blunt, 5, 9, 60, 0f, Chime, null);
                last = when;
            }
            return last;
        }

        void StartChime(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            int last = Chimes(map.GetComponent<PitLeviathanMap>(), p, Warn(r, ChimeWarn), Enraged(r) ? ChimeRings + 2 : ChimeRings);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the chime*", Chime, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing dial = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(DialDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                dial = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (dial == null || !GenPlace.TryPlaceThing(dial, at, map, ThingPlaceMode.Near)) dial = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Steel", Rand.RangeInclusive(30, 50));
                Drop(map, at, "Gold", Rand.RangeInclusive(6, 10));
                Drop(map, at, "ComponentIndustrial", Rand.RangeInclusive(2, 3));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*...*", Brass, 3f);
            Find.LetterStack.ReceiveLetter("Old Midnight is dead",
                "It lies on its side at the foot of the great wheels with its hands stopped, and the ticking in its shell has stopped, and for a moment every sound in the drowned clockworks stops with it. Then, overhead, slowly, the wheels begin to turn again, and somewhere the pendulum takes up its swing. The clock has gone on without it.\n\n"
                + "In its gut, as it was opened, was what it had swallowed of the clockworks: wheels and springs and screws by the handful, and the gilt off a dial or two."
                + (dial != null ? " Your divers have cut the face out of its shell whole, numbers and all, and set it in a frame as a dial." : "")
                + "\n\nIts arms braise well slow, in one of its own chambers; its hood is good raw, sliced thin.",
                LetterDefOf.PositiveEvent, dial != null ? new LookTargets(dial) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
