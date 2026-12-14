// THE BARRENMAKER (Design/PitLeviathans.md, the twenty-third leviathan; the kelp cathedral's, 14 Dec). A purple sea
// urchin as big as a chapel, the thing that eats kelp forests down to bare rock and leaves the urchin barrens behind
// it: a dome of a test, violet-black, crowded with spines as long as lances, tube feet by the thousand between them,
// and underneath, its mouth, Aristotle's lantern, five white teeth in a ring that can chew through a kelp holdfast as
// thick as a tower. Everything about it is in fives.
//
//  WHY IT COMES: the kelp, and what keeps urchins down. It stirs while divers are in the cathedral (Drift every check,
//    twice that in winter, when the storms tear the kelp loose and the barrens spread), faster when the cast kelp it
//    would eat is taken (a wrack heap taken apart, +WrackBuild), and fastest when the only thing in the cathedral that
//    eats urchins is killed (a sunflower star, +StarBuild; FishSwim.cs). At OmenBuild (two less once it has been
//    driven off), the omen: every kelp trunk in the place shivers at once, the floats rattle, and the sunflower stars
//    all start to crawl the same way, away.
//  THE ROLL (how it moves): when the nearest diver is more than RollFar off, or one move in four, it rolls on its
//    spines straight at them and past (a lane RollHalf wide, warned RollWarn: stabs 10-16, a stun of 40), and where it
//    rolled it leaves its broken spines, five of them, that go off a beat later (discs SpineR: stabs 4-8, a stun of
//    15). Step out of its line, and not back into it.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE LANTERN: a diver within LanternReach: its five teeth open in a star round it (five lanes, LanternLen long,
//      LanternHalf wide: bites 10-16, a stun of 30), and a beat later (LanternSecond) a second star between the first's
//      points. Stand between the points, then move.
//    - THE SPINE BURST: a diver within BurstReach: it flings spines out all round it in waves (BurstWaves waves, one
//      more enraged, BurstLanes lanes each, BurstLen long, each wave turned BurstTurn degrees, BurstEach apart: stabs
//      5-9, a stun of 20). Stand in a gap, and step with it as it turns.
//    - THE BARRENS: a diver further off: the floor round them breaks out in urchins, five clusters of five (and a sixth
//      cluster on them enraged), each cluster a ring of small discs warned BarrensWarn and staggered (stabs 4-8, a stun
//      of 20). Walk between the clusters.
//  SIGNATURE (the framework's): THE TEST: it draws its spines in, and then fires the lot: rings of spines going out
//    from its target, SigRings rings of SigDots, each turned against the last, SigStep apart; at its last stand a
//    five-pointed star through the middle as the last ring goes. Get out through a gap in the first ring.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): barrenmaker uni (its golden roe, raw, as gunkan maki in a band of nori) gives
//    its eater its grip for a day (Manipulation +0.10); barrenmaker roe steamed in its own test (cooked, with two bell
//    kelp, in a cup cut from a piece of its shell) gives them its prickles (ArmorRating_Sharp +0.10).
//  SLAIN: its lantern (OS_PitBarrenmakerLantern, the five white teeth in their frame of ossicles, as big as a barrel),
//    and what was in its gut: bell kelp 12-24, jade 2-4, silver 20-50, gold 2-5.
//
// ErrorOnce 81241482 (the kill, in FishSwim.cs), 81241483 (taken, in PitSalvage), 81241484 (the roll); 81241485 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Barrenmaker : PitLeviathan
    {
        public override string Key { get { return "Barrenmaker"; } }
        public override string Biome { get { return "Kelp"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Barrenmaker"; } }
        public override string BroodCall { get { return "rattles its spines, and small urchins come rolling out of the kelp to it"; } }

        public const string FishDef = "Fish_Pit_Barrenmaker", LanternDef = "OS_PitBarrenmakerLantern", StarFish = "Fish_Pit_SunflowerStar";
        public const float OmenBuild = 6f, Drift = 0.012f, WrackBuild = 1f, StarBuild = 2f;
        public const float Reach = 34f, RollFar = 12f, RollHalf = 1.6f, RollOver = 4f, SpineR = 1.0f;
        public const float LanternReach = 5f, LanternLen = 7f, LanternHalf = 0.75f;
        public const float BurstReach = 12f, BurstLen = 14f, BurstHalf = 0.45f, BurstTurn = 12f;
        public const float BarrensSpread = 7f, BarrensR = 0.8f, BarrensRing = 1.6f;
        public const int MoveGap = 520, MoveGapEnraged = 340, RollWarn = 110, SpineLate = 60;
        public const int LanternWarn = 90, LanternSecond = 40;
        public const int BurstWaves = 3, BurstLanes = 10, BurstEach = 34, BurstWarn = 90;
        public const int BarrensWarn = 110, BarrensStagger = 22;
        public const int SigRings = 5, SigDots = 15, SigWarn = 150, SigStep = 28;
        const int MoveRoll = 1;
        static readonly Color Violet = new Color(0.62f, 0.4f, 0.85f), Spine = new Color(0.85f, 0.75f, 1f), Tooth = new Color(1f, 0.97f, 0.9f);

        static bool InKelp(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Kelp";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Barrenmaker");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Violet, 3f);
        }

        // From CompPitSalvage: the cast kelp it would eat, taken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InKelp(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (!defName.StartsWith("WrackHeap", StringComparison.Ordinal)) return;
            Add(map, at, WrackBuild, "*the kelp shivers*");
        }

        // From FishPawn.Kill: the only thing in the cathedral that eats urchins, killed.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != StarFish) return;
            Map map = f.MapHeld;
            if (!InKelp(map)) return;
            Add(map, f.PositionHeld, StarBuild, "*something rolls over in the dark*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                int season = BarProgress.SeasonIndex(map);
                if (map.mapPawns.FreeColonistsSpawned.Count > 0) r.build += season == 3 ? Drift * 2f : Drift;
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the kelp shivers*", Violet, 2.5f);
                Messages.Message("Every kelp trunk in the cathedral has shivered at once, all the way up out of sight, and the golden floats are rattling, and the sunflower stars have all started to crawl the same way, away from something." + (r.drivenOff > 0 ? " It has been driven off before. It has not forgotten." : " Something is eating its way in."),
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Barrenmaker comes again" : "The Barrenmaker",
                    (r.scarred
                        ? "A kelp trunk in the cathedral has come down, chewed through at the foot, and the Barrenmaker your divers hurt has come rolling in over it again, its broken spines grown back.\n\n"
                        : "A kelp trunk in the cathedral has come down, chewed through at the foot, and over it has come rolling a sea urchin as big as a chapel: a dome of violet-black crowded with spines as long as lances, tube feet by the thousand reaching between them, and underneath, its mouth, five white teeth in a ring. Where it has been there is no kelp. Everything about it is in fives.\n\n")
                    + "It rolls on its spines straight at you and past, and leaves broken spines where it rolled: step out of its line, and not back into it.\n\n"
                    + "Close in, its five teeth open in a star round it, and again between: stand between the points. Further off, it flings its spines out all round in turning waves: stand in a gap and turn with it. Far off, the floor round you breaks out in urchins: walk between them.\n\n"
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

        // THE TEST: it draws its spines in, then fires the lot, rings going out from its target, each turned against the last
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            for (int k = 0; k < SigRings; k++)
            {
                float rad = 2.2f + k * 1.9f, turn = k * (180f / SigDots);
                for (int j = 0; j < SigDots; j++)
                {
                    Vector3 at = c + Vector3Utility.FromAngleFlat(turn + j * 360f / SigDots) * rad;
                    if (!at.ToIntVec3().InBounds(map)) continue;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, 0.8f, 0f, SigWarn + k * SigStep, DamageDefOf.Stab, 6, 10, 25, 0f, Spine, null);
                }
            }
            if (phase >= 3)
            {
                float a0 = Rand.Range(0f, 72f);
                for (int k = 0; k < 5; k++)          // a five-pointed star: each point to the point two along
                {
                    Vector3 a = c + Vector3Utility.FromAngleFlat(a0 + k * 72f) * 9f, b = c + Vector3Utility.FromAngleFlat(a0 + (k + 2) * 72f) * 9f;
                    m.Blow(PitLeviathanMark.Lane, p, a, b, 0.7f, 0f, SigWarn + SigRings * SigStep, DamageDefOf.Stab, 6, 10, 30, 0f, Violet, null);
                }
            }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*it draws its spines in*", Violet, 3.5f);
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
                    Messages.Message("The Barrenmaker has rolled off into the dark between the kelp, and the kelp is still standing, most of it. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveRoll)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Barrenmaker's roll: " + e, 81241484); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > RollFar || (dist > LanternReach && Rand.Chance(0.25f))) StartRoll(map, r, target);
            else if (dist <= LanternReach) StartLantern(map, r, target);
            else if (dist <= BurstReach) StartBurst(map, r, target);
            else StartBarrens(map, r, target);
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

        // the roll: on its spines straight at them and past, broken spines left behind
        void StartRoll(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) { StartBarrens(map, r, target); return; }
            float len = dir.magnitude + RollOver;
            Vector3 u = dir.normalized;
            IntVec3 to = IntVec3.Invalid;
            for (float d = len; d > 2f && !to.IsValid; d -= 1f)
            {
                IntVec3 c = (me + u * d).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) to = c;
            }
            if (!to.IsValid) { StartBarrens(map, r, target); return; }
            int warn = Warn(r, RollWarn);
            Vector3 end = to.ToVector3Shifted(); end.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Lane, p, me, end, RollHalf, 0f, warn, DamageDefOf.Stab, 10, 16, 40, 0f, Violet, null);
            for (int k = 1; k <= 5; k++)
            {
                Vector3 at = Vector3.Lerp(me, end, k / 6f) + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0.5f, 2.2f);
                if (at.ToIntVec3().InBounds(map)) m.Blow(PitLeviathanMark.Disc, p, at, at, SpineR, 0f, warn + SpineLate + k * 8, DamageDefOf.Stab, 4, 8, 15, 0f, Spine, null);
            }
            r.move = MoveRoll; r.moveA = end; r.moveFire = Find.TickManager.TicksGame + warn;
            Face(p, end);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it rolls*", Violet, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 5; k++) FleckMaker.ThrowDustPuffThick(p.DrawPos + Vector3Utility.FromAngleFlat(k * 72f) * 1.4f, map, 1.2f, new Color(0.55f, 0.45f, 0.6f));
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*crunch*", Violet, 3f);
        }

        // the lantern: its five teeth open in a star, and again between the points
        void StartLantern(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, LanternWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float a0 = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat();
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int k = 0; k < 5; k++)
            {
                m.Blow(PitLeviathanMark.Lane, p, me, me + Vector3Utility.FromAngleFlat(a0 + k * 72f) * LanternLen, LanternHalf, 0f, warn, DamageDefOf.Bite, 10, 16, 30, 0f, Tooth, null);
                m.Blow(PitLeviathanMark.Lane, p, me, me + Vector3Utility.FromAngleFlat(a0 + 36f + k * 72f) * LanternLen, LanternHalf, 0f, warn + LanternSecond, DamageDefOf.Bite, 10, 16, 30, 0f, Tooth, null);
            }
            Face(p, target.DrawPos);
            Hold(p, warn + LanternSecond);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*five teeth open*", Tooth, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + LanternSecond;
        }

        // the spine burst: waves of spines out all round it, each wave turned
        void StartBurst(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, BurstWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int waves = Enraged(r) ? BurstWaves + 1 : BurstWaves;
            float a0 = Rand.Range(0f, 36f), spin = Rand.Chance(0.5f) ? BurstTurn : -BurstTurn;
            for (int w = 0; w < waves; w++)
                for (int k = 0; k < BurstLanes; k++)
                    m.Blow(PitLeviathanMark.Lane, p, me + Vector3Utility.FromAngleFlat(a0 + w * spin + k * 360f / BurstLanes) * 1.8f, me + Vector3Utility.FromAngleFlat(a0 + w * spin + k * 360f / BurstLanes) * BurstLen, BurstHalf, 0f, warn + w * BurstEach, DamageDefOf.Stab, 5, 9, 20, 0f, Spine, null);
            Face(p, target.DrawPos);
            Hold(p, warn + waves * BurstEach);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its spines fly*", Spine, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + waves * BurstEach;
        }

        // the barrens: five clusters of five urchins round them, and one on them enraged
        void StartBarrens(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, BarrensWarn);
            Vector3 c = target.DrawPos; c.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            float a0 = Rand.Range(0f, 72f);
            int clusters = Enraged(r) ? 6 : 5, last = 0;
            for (int k = 0; k < clusters; k++)
            {
                Vector3 at = k < 5 ? c + Vector3Utility.FromAngleFlat(a0 + k * 72f) * Rand.Range(3.5f, BarrensSpread) : c;
                float b0 = Rand.Range(0f, 72f);
                for (int j = 0; j < 5; j++)
                {
                    Vector3 q = at + Vector3Utility.FromAngleFlat(b0 + j * 72f) * BarrensRing;
                    if (!q.ToIntVec3().InBounds(map)) continue;
                    int t = warn + k * BarrensStagger;
                    m.Blow(PitLeviathanMark.Disc, p, q, q, BarrensR, 0f, t, DamageDefOf.Stab, 4, 8, 20, 0f, Violet, null);
                    last = Mathf.Max(last, t);
                }
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the floor breaks out in urchins*", Violet, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing lantern = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(LanternDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                lantern = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (lantern == null || !GenPlace.TryPlaceThing(lantern, at, map, ThingPlaceMode.Near)) lantern = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "OS_PitHarvest_BellKelp", Rand.RangeInclusive(12, 24));
                Drop(map, at, "Jade", Rand.RangeInclusive(2, 4));
                Drop(map, at, "Silver", Rand.RangeInclusive(20, 50));
                Drop(map, at, "Gold", Rand.RangeInclusive(2, 5));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the kelp is still*", Violet, 3f);
            Find.LetterStack.ReceiveLetter("The Barrenmaker is dead",
                "It has rolled over at last, the great violet dome of it, and lies on its back in the aisle with its spines splayed and its tube feet going slack one by one, and its mouth open to the light coming down through the kelp: five white teeth in a ring. Behind it is the path it ate, bare to the rock. The kelp will grow back over it.\n\n"
                + "In its gut was kelp it had not finished, and green stone it had ground off the floor with its teeth, and some silver and a little gold."
                + (lantern != null ? " And its lantern has come out whole: the five teeth in their frame, as big as a barrel." : "")
                + "\n\nIts roe is eaten raw, golden, on rice in a band of nori; or steamed in a cup cut from its own shell, with kelp.",
                LetterDefOf.PositiveEvent, lantern != null ? new LookTargets(lantern) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
