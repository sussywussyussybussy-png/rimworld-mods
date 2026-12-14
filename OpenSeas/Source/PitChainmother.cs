// THE CHAINMOTHER (Design/PitLeviathans.md, the twenty-fifth leviathan; the glowing curtain's, 14 Dec). A siphonophore as
// long as a street: not one animal but a colony of hundreds strung on one stem, a glass float full of gas at its head,
// lit from within, then a run of swimming bells that pulse it along, then stomach after stomach, each trailing its own
// curtain of stinging threads, and all of it running with light. The glowing curtain's chains are its kin, and it is
// what they would be if they never stopped growing.
//
//  WHY IT COMES: it rises at night. It stirs while divers are on the glowing curtain (Drift every check, twice that from
//    the 19th hour to the 5th), faster when the chains of the curtain are broken (a siphon or a drift of shed zooids
//    taken apart, +ChainBuild), and fastest when its little kin are killed (a chain siphon, +KinBuild; FishSwim.cs). At
//    OmenBuild (two less once it has been driven off), the omen: every light on the curtain goes out at once, and then
//    one long line of light lights from the layer's edge, link by link, coming closer.
//  THE STREAM (how it moves): when the nearest diver is more than StreamFar off, or one move in four, it streams along
//    its own length to them: a line of stings down the middle and the curtain hanging both sides of it (discs StreamR,
//    StreamStep apart, staggered: burns 3-6, a stun of 15), and its bells spread round it where it stops, StreamShort
//    from them (a ring BellsIn to BellsOut: blunt 6-10, a stun of 25). Stand off the line, and do not stand where it
//    stops.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE COIL: a diver within CoilReach: it coils round itself in two turns. First the inner turn (a ring CoilIn to
//      CoilMid), then CoilStep later the outer turn and the middle together (a ring CoilMid to CoilOut, and a disc of
//      CoilIn): burns 8-12, a stun of 30. Out past the coil, then back into it.
//    - THE CURTAIN: a diver within CurtainReach: it lays a curtain of threads across the water and sweeps it through
//      them, CurtainRows rows of discs (CurtainRows + 2 enraged), each CurtainHalf to either side, a gap of CurtainGap
//      threads that wanders a thread to one side or the other row by row, CurtainEach apart (burns 4-8, a stun of 20).
//      Walk with the gap.
//    - THE BELLS: a diver further off: it sheds swimming bells, and they jet at them one after another, BellCount lanes
//      (BellEnraged more enraged) from round it to past them, BellEach apart (blunt 6-10, a stun of 25). Sidestep each.
//  SIGNATURE (the framework's): THE LIGHT RUNS DOWN THE CHAIN: a curtain of light falls across the water round the
//    diver, SigLanes lanes one after another from one side to the other, SigEach apart (burns 6-10, a stun of 25); cross
//    behind it. Enraged, a second curtain falls from the other side at the same time, and they cross in the middle;
//    at its last stand it coils as the curtains meet.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): chainmother jellyfish salad (its bells cut into ribbons, crisp, dressed cold)
//    gives its eater the curtain's light for a day (Sight +0.15); chainmother shabu-shabu (slices of it swished in a
//    bell kelp broth, cooked, a stove too) gives them its many hands (WorkSpeedGlobal +0.1).
//  SLAIN: its float (OS_PitChainmotherFloat, the glass bell full of gas, still lit from within: it lights a room without
//    fuel), and what was in it: pit glass 10-20 (its bells), chemfuel 10-20 (the gas of its float), silver 20-40.
//
// ErrorOnce 81241503 (the kill, in FishSwim.cs), 81241504 (taken, in PitSalvage), 81241505 (the stream); 81241506 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Chainmother : PitLeviathan
    {
        public override string Key { get { return "Chainmother"; } }
        public override string Biome { get { return "Curtain"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Chainmother"; } }
        public override string BroodCall { get { return "flashes down its whole length, and the curtain's chains and veil jellies drift in to it out of the dark"; } }

        public const string FishDef = "Fish_Pit_Chainmother", FloatDef = "OS_PitChainmotherFloat", KinFish = "Fish_Pit_ChainSiphon";
        public const float OmenBuild = 6f, Drift = 0.012f, ChainBuild = 1f, KinBuild = 2f;
        public const float Reach = 34f, StreamFar = 14f, StreamR = 0.85f, StreamStep = 1.4f, StreamShort = 4f, StreamSide = 1.7f, BellsIn = 1.2f, BellsOut = 3.4f;
        public const float CoilReach = 5.5f, CoilIn = 2.4f, CoilMid = 5.6f, CoilOut = 8.6f;
        public const float CurtainReach = 14f, CurtainHalf = 9f, CurtainThread = 1.3f, CurtainR = 0.72f, CurtainRowStep = 1.5f;
        public const float BellHalf = 0.6f, BellPast = 5f;
        public const int MoveGap = 520, MoveGapEnraged = 340, StreamWarn = 110, StreamEach = 6;
        public const int CoilWarn = 90, CoilStep = 70;
        public const int CurtainWarn = 100, CurtainRows = 7, CurtainGap = 3, CurtainEach = 20;
        public const int BellWarn = 90, BellCount = 4, BellEnraged = 2, BellEach = 28;
        public const int SigLanes = 13, SigWarn = 140, SigEach = 20;
        public const float SigSpace = 2.2f, SigLen = 28f, SigHalf = 0.85f;
        const int MoveStream = 1;
        static readonly Color Glow = new Color(0.45f, 0.75f, 1f), Pink = new Color(1f, 0.5f, 0.75f), Pale = new Color(0.85f, 0.95f, 1f);

        static bool OnCurtain(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Curtain";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Chainmother");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Glow, 3f);
        }

        // From CompPitSalvage: the chains of the curtain, broken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!OnCurtain(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (!defName.StartsWith("Siphon", StringComparison.Ordinal) && !defName.StartsWith("ShedZooids", StringComparison.Ordinal)) return;
            Add(map, at, ChainBuild, "*the curtain shivers, a long way off*");
        }

        // From FishPawn.Kill: its little kin, killed.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!OnCurtain(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*a light flickers, down in the dark*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                int hour = GenLocalDate.HourOfDay(map);
                bool night = hour >= 19 || hour < 5;
                if (map.mapPawns.FreeColonistsSpawned.Count > 0) r.build += night ? Drift * 2f : Drift;
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the lights go out*", Glow, 2.5f);
                Messages.Message("Every light on the glowing curtain has gone out at once, every chain, every bell, every lantern-fish, and in the dark a single long line of light has lit at the layer's edge, a link at a time, and it is coming closer." + (r.drivenOff > 0 ? " It has been driven off before. It has not forgotten." : " Something very long is rising."),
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Chainmother comes again" : "The Chainmother",
                    (r.scarred
                        ? "The line of light has come in out of the dark again, link by link, and it is the Chainmother your divers hurt, the broken places in its chain grown over with new bells.\n\n"
                        : "The line of light has come in out of the dark, link by link, and it is one animal, or a hundred: a chain as long as a street, a glass float full of gas at its head lit blue from within, then a run of swimming bells pulsing it along, then stomach after stomach, each trailing its own curtain of stinging threads, and all of it running with light, pink and blue, from end to end. It is what the curtain's little chains would be if they never stopped growing.\n\n")
                    + "It streams to you along its own length, stinging down the line and both sides of it: stand off the line, and not where it stops.\n\n"
                    + "Close in, it coils round itself twice: get out past the first turn, then back inside the second. Further off, it sweeps a curtain of threads through you: walk with the gap. Far off, it sheds its bells and they jet at you: sidestep each.\n\n"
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

        // THE LIGHT RUNS DOWN THE CHAIN: a curtain of light falls across the water, lane after lane; enraged, two, crossing
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target != null ? target.DrawPos : me; c.y = 0f;
            Vector3 dir = c - me; dir.y = 0f;
            Vector3 u = dir.sqrMagnitude < 0.01f ? new Vector3(0f, 0f, 1f) : dir.normalized, side = new Vector3(-u.z, 0f, u.x);
            float from = Rand.Chance(0.5f) ? 1f : -1f, half = (SigLanes - 1) * SigSpace / 2f;
            int last = SigWarn + SigLanes * SigEach;
            for (int k = 0; k < SigLanes; k++)
            {
                Vector3 off = side * from * (half - k * SigSpace);
                Lane(map, m, p, c + off - u * SigLen / 2f, c + off + u * SigLen / 2f, SigWarn + k * SigEach);
                if (phase >= 2) Lane(map, m, p, c - off - u * SigLen / 2f, c - off + u * SigLen / 2f, SigWarn + k * SigEach);
            }
            if (phase >= 3) Coil(map, m, p, SigWarn + (SigLanes / 2) * SigEach, CoilStep);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the light runs down the chain*", Glow, 3.5f);
        }

        static void Lane(Map map, PitLeviathanMap m, Pawn p, Vector3 a, Vector3 b, int warn)
        {
            if (!a.ToIntVec3().InBounds(map) && !b.ToIntVec3().InBounds(map)) return;
            m.Blow(PitLeviathanMark.Lane, p, a, b, SigHalf, 0f, warn, DamageDefOf.Burn, 6, 10, 25, 0f, Glow, null);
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
                    Messages.Message("The Chainmother's line of light has drawn away into the dark, link by link, and the curtain's own lights are coming back on. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveStream)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Chainmother's stream: " + e, 81241505); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > StreamFar || (dist > CoilReach && Rand.Chance(0.25f))) StartStream(map, r, target);
            else if (dist <= CoilReach) StartCoil(map, r, target);
            else if (dist <= CurtainReach) StartCurtain(map, r, target);
            else StartBells(map, r, target);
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

        // the stream: along its own length to them, stinging down the line and both sides of it
        void StartStream(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float dist = dir.magnitude;
            if (dist < 5f) { StartCoil(map, r, target); return; }
            Vector3 u = dir / dist, side = new Vector3(-u.z, 0f, u.x);
            IntVec3 to = IntVec3.Invalid;
            for (float back = StreamShort; back < StreamShort + 6f && !to.IsValid; back += 1f)
            {
                IntVec3 c = (target.DrawPos - u * back).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) to = c;
            }
            if (!to.IsValid) { StartBells(map, r, target); return; }
            Vector3 end = to.ToVector3Shifted(); end.y = 0f;
            int warn = Warn(r, StreamWarn), steps = Mathf.Max(2, Mathf.RoundToInt((end - me).magnitude / StreamStep)), last = warn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int k = 1; k <= steps; k++)
            {
                Vector3 at = Vector3.Lerp(me, end, k / (float)steps);
                int when = warn + k * StreamEach;
                for (int s = -1; s <= 1; s++)
                {
                    Vector3 q = at + side * s * StreamSide;          // the line, and the curtain hanging either side, a beat behind
                    if (!q.ToIntVec3().InBounds(map)) continue;
                    m.Blow(PitLeviathanMark.Disc, p, q, q, s == 0 ? StreamR : StreamR * 0.8f, 0f, when + (s == 0 ? 0 : 8), DamageDefOf.Burn, 3, 6, 15, 0f, s == 0 ? Glow : Pink, null);
                }
                last = when + 8;
            }
            m.Blow(PitLeviathanMark.Ring, p, end, end, BellsOut, BellsIn, last + 20, DamageDefOf.Blunt, 6, 10, 25, 0f, Pale, null);
            r.move = MoveStream; r.moveA = end; r.moveFire = Find.TickManager.TicksGame + last + 20;
            Hold(p, last + 20);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it streams along its length*", Glow, 3f);
            r.nextMove = Find.TickManager.TicksGame + last + 20;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 6; k++) FleckMaker.ThrowLightningGlow(p.DrawPos + Vector3Utility.FromAngleFlat(k * 60f) * 1.4f, map, 1.2f);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*its bells spread*", Pale, 3f);
        }

        // the coil: two turns round itself, the inner, then the outer and the middle together
        static void Coil(Map map, PitLeviathanMap m, Pawn p, int warn, int step)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            m.Blow(PitLeviathanMark.Ring, p, me, me, CoilMid, CoilIn, warn, DamageDefOf.Burn, 8, 12, 30, 0f, Pink, null);
            m.Blow(PitLeviathanMark.Ring, p, me, me, CoilOut, CoilMid, warn + step, DamageDefOf.Burn, 8, 12, 30, 0f, Glow, null);
            m.Blow(PitLeviathanMark.Disc, p, me, me, CoilIn, 0f, warn + step, DamageDefOf.Burn, 8, 12, 30, 0f, Glow, null);
        }

        void StartCoil(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, CoilWarn), step = Warn(r, CoilStep);
            Coil(map, map.GetComponent<PitLeviathanMap>(), p, warn, step);
            Face(p, target.DrawPos);
            Hold(p, warn + step);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it coils*", Pink, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + step;
        }

        // the curtain: rows of threads swept through them, a gap wandering through it
        void StartCurtain(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, CurtainWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 dir = c - me; dir.y = 0f;
            Vector3 u = dir.sqrMagnitude < 0.01f ? new Vector3(0f, 0f, 1f) : dir.normalized, side = new Vector3(-u.z, 0f, u.x);
            int rows = Enraged(r) ? CurtainRows + 2 : CurtainRows, threads = Mathf.RoundToInt(CurtainHalf * 2f / CurtainThread) + 1;
            int gapAt = Rand.RangeInclusive(CurtainGap, threads - CurtainGap - 1);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int row = 0; row < rows; row++)
            {
                Vector3 mid = c + u * ((row - rows / 2) * CurtainRowStep);
                for (int t = 0; t < threads; t++)
                {
                    if (Mathf.Abs(t - gapAt) <= CurtainGap / 2) continue;
                    Vector3 at = mid + side * (t * CurtainThread - CurtainHalf);
                    if (!at.ToIntVec3().InBounds(map)) continue;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, CurtainR, 0f, warn + row * CurtainEach, DamageDefOf.Burn, 4, 8, 20, 0f, row % 2 == 0 ? Glow : Pink, null);
                }
                gapAt = Mathf.Clamp(gapAt + (Rand.Chance(0.5f) ? 1 : -1), CurtainGap, threads - CurtainGap - 1);
            }
            Face(p, target.DrawPos);
            Hold(p, warn + rows * CurtainEach);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it lets down its curtain*", Glow, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + rows * CurtainEach;
        }

        // the bells: shed, and jetting at them one after another
        void StartBells(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, BellWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int n = Enraged(r) ? BellCount + BellEnraged : BellCount, last = warn;
            for (int k = 0; k < n; k++)
            {
                Vector3 from = me + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1.5f, 3.5f);
                Vector3 aim = target.DrawPos + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 1.5f); aim.y = 0f;
                Vector3 d = aim - from; d.y = 0f;
                if (d.sqrMagnitude < 0.01f) continue;
                Vector3 end = aim + d.normalized * BellPast;
                int when = warn + k * BellEach;
                m.Blow(PitLeviathanMark.Lane, p, from, end, BellHalf, 0f, when, DamageDefOf.Blunt, 6, 10, 25, 0f, Pale, null);
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it sheds its bells*", Pale, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing fl = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(FloatDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                fl = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (fl == null || !GenPlace.TryPlaceThing(fl, at, map, ThingPlaceMode.Near)) fl = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "OS_PitGlass", Rand.RangeInclusive(10, 20));
                Drop(map, at, "Chemfuel", Rand.RangeInclusive(10, 20));
                Drop(map, at, "Silver", Rand.RangeInclusive(20, 40));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the lights come back on*", Glow, 3f);
            Find.LetterStack.ReceiveLetter("The Chainmother is dead",
                "Its light has gone out down its whole length, from the float to the last stomach, link by link, the way it came, and the long chain has settled across the floor of the curtain. Some of its bells are still pulsing, each on its own, and they will for a while: each one was an animal. All round, the curtain's own lights are coming back on.\n\n"
                + "Its swimming bells are glass, near enough, and there are heaps of them. Its float's gas can be drawn off, and there was silver in its stomachs."
                + (fl != null ? " And its float has come away whole, a glass bell as big as a barrel, and it is still lit blue from within; it will light a room, and never need fuel." : "")
                + "\n\nIts bells are cut into ribbons and dressed cold; or sliced thin and swished through a bell kelp broth.",
                LetterDefOf.PositiveEvent, fl != null ? new LookTargets(fl) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
