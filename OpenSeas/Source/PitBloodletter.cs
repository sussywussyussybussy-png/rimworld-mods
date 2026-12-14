// THE BLOODLETTER (Design/PitLeviathans.md, the thirty-fourth natural leviathan, and the first for the strata below the
// unbottom; the beating heart's, 14 Dec). A leech the length of a barge, fastened somewhere on the great heart and
// feeding on it: soft and ringed and heavy, olive-black striped down its back in orange like a medicinal leech, a sucker
// at its tail as wide as a cart wheel and at its head a smaller one with three white jaws in a Y inside it, each a saw of
// tiny teeth. The physicians came down to take it off the heart. Their bags and jars and listening trumpets are still
// down there, and the black stitches where they closed what it opened. Divers call it the Bloodletter.
//
//  WHY IT COMES: by itself while divers are on the beating heart (Drift every check), sooner when they take the
//    physicians' things (a physician's bag, a leech jar, a listening trumpet, the tin hearts, +TakeBuild; PitSalvage), and
//    soonest when they kill the bloodworms that feed with it on the heart (+KinBuild; FishSwim.cs). At OmenBuild (two
//    less once it has been driven off), the omen: the beat quickens, and the clots come up through the floor and do not
//    go back down.
//  THE BEAT (how it fights): everything it does lands on the heart's beat, every Beat ticks (BeatEnraged enraged): learn
//    the beat and step between.
//  THE LOOP (how it moves): a diver further than LoopFar and it reaches for them, sucker first, and pulls itself after: a
//    long lane from where it is through where they stand and on (bite 10-16, a stun of 40), and it is at the far end. Each
//    bite it lands, it feeds, and heals a little (FeedHeal).
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - LUB-DUB: a diver within PulseReach, three times in five: rings go out from it on the beat, two to each beat, a
//      lub and then a dub just outside it, four beats (five enraged), each ring with one gap, the gap turning a little
//      each beat (blunt 6-10, a stun of 30). Find the gap and follow it round.
//    - THE BLEED: a diver further off within BleedReach: the veins open in a cross through the diver, and on each beat the
//      cross turns (cut 5-8, a stun of 20), four beats (five enraged). Turn with it.
//    - THE CLOTS: further still: clots come up round the diver in a chequerboard on the beat, the black squares and then
//      the white (blunt 5-9, a stun of 30), three beats (four enraged). Step to the other colour every beat.
//  SIGNATURE (the framework's): THE HEART STOPS: no beat at all for a long moment, and then it all comes back at once,
//    ring on ring out from the Bloodletter to StopReach, but for one ring that stays quiet (blunt 10-15, a stun of 45):
//    find the quiet ring. Enraged, it stops again, with another ring quiet. At its last stand lub-dub goes out with it.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): bloodletter black pudding (its blood set with oats and fat in its own skin, sliced
//    and fried; cooked, a stove too) and for a day its eater's heart beats stronger (BloodPumping +0.15); bloodletter
//    carpaccio (its pale flesh sliced thin as paper, raw, with lemon; raw) and for a day its eater bleeds half as fast
//    (totalBleedFactor 0.5).
//  SLAIN: its jaws, three white saws in a Y on a brass stand (OS_PitBloodletterJaws), and what it took off the
//    physicians: medicine 3-6, herbal medicine 6-10, silver 20-35 (the silver hearts off the wall).
//
// ErrorOnce 81241612 (the kill, in FishSwim.cs), 81241613 (taken, in PitSalvage), 81241614 (the loop); 81241615 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Bloodletter : PitLeviathan
    {
        public override string Key { get { return "Bloodletter"; } }
        public override string Biome { get { return "Heart"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Bloodletter"; } }
        public override string BroodCall { get { return "beats, once, hard, and the leeches come off the heart's veins to it"; } }

        public const string FishDef = "Fish_Pit_Bloodletter", JawsDef = "OS_PitBloodletterJaws", KinFish = "Fish_Pit_Bloodworm";
        public const float OmenBuild = 6f, Drift = 0.01f, TakeBuild = 1f, KinBuild = 1.5f;
        public const float Reach = 36f, LoopFar = 16f, LoopHalf = 2.0f, LoopOver = 8f, FeedHeal = 6f;
        public const float PulseReach = 10f, PulseFrom = 3f, PulseStep = 2.6f, PulseR = 1.1f, PulseGap = 50f;
        public const float BleedReach = 24f, BleedLen = 26f, BleedHalf = 0.8f, BleedTurn = 22.5f;
        public const float ClotStep = 2.4f, ClotR = 1.15f;
        public const float StopReach = 17f, StopBand = 2.4f;
        public const int Beat = 60, BeatEnraged = 42;
        public const int MoveGap = 520, MoveGapEnraged = 350, LoopWarn = 110;
        public const int PulseWarn = 90, PulseBeats = 4, PulseDots = 18;
        public const int BleedWarn = 90, BleedBeats = 4;
        public const int ClotWarn = 100, ClotBeats = 3, ClotCells = 3;
        public const int StopWarn = 170, StopAgain = 100;
        const int MoveLoop = 1;
        static readonly Color Blood = new Color(0.75f, 0.1f, 0.12f), Dark = new Color(0.3f, 0.05f, 0.08f), Stripe = new Color(1f, 0.55f, 0.2f);

        static bool OnTheHeart(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Heart";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Bloodletter");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Blood, 3f);
        }

        // From CompPitSalvage: the physicians' things taken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!OnTheHeart(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "DoctorsBag" && defName != "LeechJar" && defName != "ListeningTrumpet" && defName != "TinHearts") return;
            Add(map, at, TakeBuild, "*the beat quickens*");
        }

        // From FishPawn.Kill: a bloodworm, killed on the heart.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!OnTheHeart(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*something feeds harder*");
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
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*ba-dum ba-dum ba-dum*", Blood, 2.5f);
                Messages.Message("The beat of the heart has quickened. The whole layer swells and settles faster than it did, faster, like a chest after running, and the clots are coming up through the floor where the veins run close and are not going back down. Something on the heart is feeding.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Bloodletter comes again" : "The Bloodletter",
                    (r.scarred
                        ? "It is the Bloodletter again, come off the heart fat and new, the wounds your divers gave it closed over. The beat has gone fast and hard.\n\n"
                        : "It comes looping across the red floor, sucker over sucker, a leech the length of a barge: soft and ringed and heavy, olive-black, striped down its back in orange, its tail a sucker as wide as a cart wheel and its head a smaller one that opens on three white jaws in a Y, each a saw of tiny teeth. The physicians came down to take it off the heart, and did not. Divers will call it the Bloodletter.\n\n")
                    + "Everything it does lands on the beat. Learn the beat, and step between.\n\n"
                    + "Keep away and it reaches for you, sucker first, and pulls itself after, straight through where you were: get off its line. Every bite it lands, it feeds, and heals.\n\n"
                    + "Near, rings go out from it, lub and dub, every beat, each with one gap that turns: follow the gap. Further, the veins open in a cross through you that turns on every beat: turn with it. Far off, clots come up round you in a chequerboard, black squares and then white: change colour every beat. And sometimes the heart stops, and then it all comes back at once, ring on ring, but for one: find the quiet ring.\n\n"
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

        int BeatOf(PitLeviathanRecord r) { return Enraged(r) ? BeatEnraged : Beat; }

        // a bite landed: it feeds, and its wounds close a little
        static void Feed(Pawn me)
        {
            if (me == null || me.Dead || me.health == null || me.health.hediffSet == null) return;
            float left = FeedHeal;
            List<Hediff> hs = me.health.hediffSet.hediffs;
            for (int i = hs.Count - 1; i >= 0 && left > 0f; i--)
            {
                Hediff_Injury inj = hs[i] as Hediff_Injury;
                if (inj == null) continue;
                float h = Mathf.Min(left, inj.Severity);
                inj.Heal(h);
                left -= h;
            }
            if (me.Spawned) MoteMaker.ThrowText(me.DrawPos + new Vector3(0f, 0f, 1.6f), me.Map, "*it feeds*", Blood, 2.5f);
        }

        // THE HEART STOPS: a long still moment, then ring on ring out from it, but for one; enraged, again
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            int last = Stop(m, p, StopWarn, -1);
            if (phase >= 2) last = Mathf.Max(last, Stop(m, p, last + StopAgain, quietLast));
            if (phase >= 3) last = Mathf.Max(last, LubDub(m, p, StopWarn + 30, PulseBeats, BeatOf(r)));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the heart stops*", Blood, 3.5f);
        }

        static int quietLast = -1;

        static int Stop(PitLeviathanMap m, Pawn p, int warn, int notThis)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            int bands = Mathf.FloorToInt((StopReach - 2f) / StopBand);
            int quiet = Rand.Range(1, bands);
            if (quiet == notThis) quiet = quiet + 1 < bands ? quiet + 1 : 1;
            quietLast = quiet;
            for (int k = 0; k < bands; k++)
            {
                if (k == quiet) continue;
                float inner = 2f + k * StopBand, outer = inner + StopBand;
                m.Blow(PitLeviathanMark.Ring, p, me, me, outer, inner, warn, DamageDefOf.Blunt, 10, 15, 45, 0f, k % 2 == 0 ? Blood : Dark, null);
            }
            return warn;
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
                    Messages.Message("The Bloodletter has looped away across the heart and fastened somewhere out of sight to feed. The beat is slowing again. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveLoop)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Bloodletter's loop: " + e, 81241614); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > LoopFar && Rand.Chance(0.5f)) StartLoop(map, r, target);
            else if (dist <= PulseReach && Rand.Chance(0.6f)) StartLubDub(map, r);
            else if (dist <= BleedReach) StartBleed(map, r, target);
            else StartClots(map, r, target);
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

        // the loop: sucker first through the diver and on, and it pulls itself after; a bite feeds it
        void StartLoop(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, LoopWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 u = Toward(p, target.DrawPos);
            Vector3 end = target.DrawPos + u * LoopOver; end.y = 0f;
            IntVec3 to = IntVec3.Invalid;
            for (float back = 0f; back < LoopOver && !to.IsValid; back += 1f)
            {
                IntVec3 q = (end - u * back).ToIntVec3();
                if (q.InBounds(map) && q.Standable(map)) to = q;
            }
            if (!to.IsValid) { StartBleed(map, r, target); return; }
            Vector3 stop = to.ToVector3Shifted(); stop.y = 0f;
            m.Blow(PitLeviathanMark.Lane, p, me + u * 1.5f, stop, LoopHalf, 0f, warn, DamageDefOf.Bite, 10, 16, 40, 0f, Blood, delegate(Pawn hit) { Feed(p); });
            r.move = MoveLoop; r.moveA = stop; r.moveFire = Find.TickManager.TicksGame + warn;
            Face(p, target.DrawPos);
            Hold(p, warn + 20);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it reaches*", Blood, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + 40;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*it fastens*", Stripe, 3f);
        }

        // lub-dub: rings out from it on the beat, a lub and then a dub, each with a gap that turns; returns the last tick
        static int LubDub(PitLeviathanMap m, Pawn p, int warn, int beats, int beat)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            float gap = Rand.Range(0f, 360f), turn = Rand.Chance(0.5f) ? 40f : -40f;
            int last = warn;
            for (int b = 0; b < beats; b++)
            {
                for (int half = 0; half < 2; half++)
                {
                    float rad = PulseFrom + b * PulseStep * 1.6f + half * PulseStep * 0.8f;
                    int when = warn + b * beat + half * (beat / 3);
                    for (int k = 0; k < PulseDots; k++)
                    {
                        float a = gap + k * 360f / PulseDots;
                        if (Mathf.Abs(Mathf.DeltaAngle(a, gap)) < PulseGap / 2f) continue;      // the gap
                        Vector3 at = me + Vector3Utility.FromAngleFlat(a) * rad;
                        m.Blow(PitLeviathanMark.Disc, p, at, at, PulseR, 0f, when, DamageDefOf.Blunt, 6, 10, 30, 0f, half == 0 ? Blood : Dark, null);
                    }
                    last = Mathf.Max(last, when);
                }
                gap += turn;
            }
            return last;
        }

        void StartLubDub(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, PulseWarn);
            int last = LubDub(map.GetComponent<PitLeviathanMap>(), p, warn, Enraged(r) ? PulseBeats + 1 : PulseBeats, BeatOf(r));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*lub-dub*", Blood, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the bleed: a cross of open veins through the diver, turning on every beat
        void StartBleed(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, BleedWarn), beat = BeatOf(r);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            float a0 = Toward(p, c).AngleFlat(), turn = Rand.Chance(0.5f) ? BleedTurn : -BleedTurn;
            int beats = Enraged(r) ? BleedBeats + 1 : BleedBeats, last = warn;
            for (int b = 0; b < beats; b++)
            {
                int when = warn + b * beat;
                for (int arm = 0; arm < 2; arm++)
                {
                    Vector3 u = Vector3Utility.FromAngleFlat(a0 + b * turn + arm * 90f);
                    m.Blow(PitLeviathanMark.Lane, p, c - u * BleedLen / 2f, c + u * BleedLen / 2f, BleedHalf, 0f, when, DamageDefOf.Cut, 5, 8, 20, 0f, b % 2 == 0 ? Blood : Dark, null);
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the veins open*", Blood, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the clots: a chequerboard round the diver, black squares and then white, on the beat
        void StartClots(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, ClotWarn), beat = BeatOf(r);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            int beats = Enraged(r) ? ClotBeats + 1 : ClotBeats, last = warn;
            for (int b = 0; b < beats; b++)
            {
                int when = warn + b * beat;
                for (int i = -ClotCells; i <= ClotCells; i++)
                    for (int j = -ClotCells; j <= ClotCells; j++)
                    {
                        if (((i + j) & 1) != (b & 1)) continue;
                        Vector3 at = c + new Vector3(i * ClotStep, 0f, j * ClotStep);
                        m.Blow(PitLeviathanMark.Disc, p, at, at, ClotR, 0f, when, DamageDefOf.Blunt, 5, 9, 30, 0f, (b & 1) == 0 ? Dark : Blood, null);
                    }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the clots come up*", Dark, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing jaws = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(JawsDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                jaws = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (jaws == null || !GenPlace.TryPlaceThing(jaws, at, map, ThingPlaceMode.Near)) jaws = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "MedicineIndustrial", Rand.RangeInclusive(3, 6));
                Drop(map, at, "MedicineHerbal", Rand.RangeInclusive(6, 10));
                Drop(map, at, "Silver", Rand.RangeInclusive(20, 35));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*ba-dum... ba-dum...*", Blood, 3f);
            Find.LetterStack.ReceiveLetter("The Bloodletter is dead",
                "It lies on the red floor, gone slack, its suckers let go, and the beat of the heart under it is slowing, slowing, back to what it was: a chest at rest. The clots are going back down into the floor.\n\n"
                + "In its gut, as it was opened, were the things it had taken off the physicians who came to take it off the heart: their medicines, still sealed, a bunch of dried herbs, and the silver hearts off the wall."
                + (jaws != null ? " Your divers have cut out its jaws, three white saws in a Y, and set them on a stand." : "")
                + "\n\nIts blood sets into a black pudding with oats and fat; its pale flesh is good raw, sliced thin as paper, with lemon.",
                LetterDefOf.PositiveEvent, jaws != null ? new LookTargets(jaws) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
