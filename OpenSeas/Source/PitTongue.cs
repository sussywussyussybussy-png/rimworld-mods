// THE TONGUE (Design/PitLeviathans.md, the twenty-ninth natural leviathan; the black maw's, 14 Dec). A tongue-biter
// isopod the size of a rowing boat, ivory-grey and plated, pink and wet underneath, with a fringe of legs all down its
// length and two small dull eyes. The little tongue-biters of the maw get into the mouths of fish, eat the tongue away and
// cling in its place for the rest of the fish's life, being its tongue. This one did it to the black maw itself, long
// ago: the maw has had no tongue of its own since, only this, lying in its throat and taking the first of everything
// that comes in. Divers call it the Tongue.
//
//  WHY IT COMES: by itself while divers are in the maw (Drift every check), sooner when they take what the maw has had out
//    of its mouth (the swallowed skiff, the bitten oars, the picked skeletons, +TakeBuild; PitSalvage), and soonest when
//    they kill a tongue-biter, its kind (+KinBuild; FishSwim.cs). At OmenBuild (two less once it has been driven off),
//    the omen: the maw's warm breathing stops, the water goes still and then begins to pull, gently, towards the throat,
//    and in the throat something long and pale lifts.
//  THE ROLL (how it moves): a diver further than RollFar and it curls up into a plated ball and rolls at them, down a
//    lane (blunt 9-14, a stun of 40), and glances off at an angle down a second lane, and it is where it stopped. It does
//    not keep its distance: it wants them in its reach.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE TEETH MEET: a diver within BiteReach, three times in five: rows of the maw's teeth come up on both sides of
//      them along its line to them and close in, a row a side at a time, BiteRows of them, and last the middle (bite
//      7-12, a stun of 25). Run out of the end of the rows. Enraged, a second bite across the first: out of that end too.
//    - THE LICK: a diver further off within LickReach: it lashes the water with itself in a sweep, LickSteps lanes round
//      an arc of LickArc from one side to the other (blunt 6-10, a stun of 30). Get behind it, or step over the lane the
//      sweep has passed. Enraged, it sweeps back.
//    - THE BREATH: further still: the maw breathes out where the diver is, hot, BreathPuffs puffs of it round them and one
//      on them, then as many more in between (burn 4-8, a stun of 15). Keep moving.
//  SIGNATURE (the framework's): THE MAW SWALLOWS: the teeth come up out of the floor in the curling rows of the maw
//    itself, SigArms arms of them, a tooth at a time from it outwards (bite 8-13, a stun of 30): stand between two arms
//    till they have passed. Enraged, the arms come up again turned half the way between: step into the spent rows. At its
//    last stand the teeth meet on the diver as well.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): tongue nigiri (its tail meat raw, sweet as lobster, over rice tied with a band of
//    nori; raw) and for a day the eater's tongue is silver (Talking +0.15); maw ramen (split and boiled in its own shell
//    to a rich white broth; cooked, a stove too) and for a day they eat like the maw (EatingSpeed +0.4).
//  SLAIN: its shell curled up into a ball (OS_PitTongueHusk, on a stand), and what the maw had swallowed and it had kept:
//    silver 20-40, steel 10-20 (fish-hooks and chain), and two or three of the maw's milk teeth.
//
// ErrorOnce 81241558 (the kill, in FishSwim.cs), 81241559 (taken, in PitSalvage), 81241560 (the roll); 81241561 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Tongue : PitLeviathan
    {
        public override string Key { get { return "Tongue"; } }
        public override string Biome { get { return "Maw"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Tongue"; } }
        public override string BroodCall { get { return "clicks all its legs at once against the floor of the throat, and the things of the black maw come out from between the teeth to it"; } }

        public const string FishDef = "Fish_Pit_Tongue", HuskDef = "OS_PitTongueHusk", KinFish = "Fish_Pit_TongueBiter";
        public const float OmenBuild = 6f, Drift = 0.01f, TakeBuild = 1f, KinBuild = 2f;
        public const float Reach = 34f, RollFar = 16f, RollLen = 18f, RollHalf = 1.4f, BounceLen = 7f, BounceTurn = 50f;
        public const float BiteReach = 12f, BiteGap = 1.6f, BiteLen = 6f, BiteHalf = 0.6f;
        public const float LickReach = 22f, LickLen = 15f, LickHalf = 0.8f, LickArc = 140f;
        public const float BreathSpread = 7f, BreathR = 2.1f;
        public const int MoveGap = 520, MoveGapEnraged = 350, RollWarn = 100;
        public const int BiteRows = 3, BiteWarn = 110, BiteEach = 40;
        public const int LickSteps = 9, LickWarn = 100, LickEach = 18;
        public const int BreathPuffs = 6, BreathWarn = 110, BreathEach = 60;
        public const int SigArms = 4, SigWarn = 130, SigEach = 22, SigTeeth = 9;
        public const float SigFirst = 3f, SigStep = 2.2f, SigTwist = 38f, SigR = 1.3f;
        const int MoveRoll = 1;
        static readonly Color Ivory = new Color(0.9f, 0.86f, 0.76f), Gum = new Color(0.95f, 0.5f, 0.55f), Breath = new Color(1f, 0.7f, 0.45f);

        static bool InTheMaw(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Maw";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Tongue");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Ivory, 3f);
        }

        // From CompPitSalvage: what the maw has had, taken out of its mouth.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheMaw(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "SwallowedSkiff" && defName != "BittenOars" && defName != "PickedSkeletons") return;
            Add(map, at, TakeBuild, "*the breathing catches*");
        }

        // From FishPawn.Kill: one of its kind, killed.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheMaw(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*something stirs in the throat*");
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
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the breathing stops*", Ivory, 2.5f);
                Messages.Message("In the black maw the warm breathing has stopped. The water hangs still between the rows of teeth for a long moment, and then it begins to pull, gently, towards the throat, the way water goes before a swallow. In the throat something long and pale has lifted itself, and all down its length a fringe of legs is moving.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Tongue comes out of the throat again" : "The Tongue",
                    (r.scarred
                        ? "It is the Tongue again, out of the throat of the maw and crawling between the teeth on its fringe of legs, the plates your divers cracked grown back paler. The maw has had nothing since but what it let through. It has come for its first taste.\n\n"
                        : "Out of the throat of the black maw comes a tongue-biter the size of a rowing boat: ivory-grey and plated like a woodlouse, pink and wet underneath, with a fringe of legs all down its length and two small dull eyes. The little tongue-biters here get into the mouths of fish, eat the tongue away, and cling in its place for the rest of the fish's life. This one did it to the maw. The maw has had no tongue of its own for longer than anyone has been diving, only this, lying in its throat and taking the first of everything that comes in. Divers will call it the Tongue.\n\n")
                    + "It wants you near. Go far and it curls into a plated ball and rolls at you, and glances off at an angle: get off both lines.\n\n"
                    + "Near, the maw's teeth come up in rows on both sides of you and close in: run out of the end of the rows. Further, it lashes the water with itself in a sweep: get behind it, or over the lane already swept. Far off, the maw breathes out hot where you stand: keep moving. And sometimes the teeth come up out of the floor in the maw's own curling rows, one tooth after another: stand between two rows till they have passed.\n\n"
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

        // THE MAW SWALLOWS: teeth up out of the floor in curling arms from it outwards; enraged, the arms again turned between
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            float a0 = Rand.Range(0f, 360f);
            int last = Arms(m, p, me, a0, SigWarn);
            if (phase >= 2) last = Mathf.Max(last, Arms(m, p, me, a0 + 180f / SigArms, last + 60));
            if (phase >= 3 && target != null)
            {
                Vector3 c = target.DrawPos; c.y = 0f;
                Vector3 u = c - me; u.y = 0f;
                u = u.sqrMagnitude < 0.01f ? new Vector3(0f, 0f, 1f) : u.normalized;
                last = Mathf.Max(last, TeethMeet(m, p, c, u, SigWarn + 40, false));
            }
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the maw swallows*", Gum, 3.5f);
        }

        // the curling arms of teeth, a tooth at a time from it outwards; returns the last tick
        static int Arms(PitLeviathanMap m, Pawn p, Vector3 me, float a0, int warn)
        {
            int last = warn;
            for (int arm = 0; arm < SigArms; arm++)
                for (int k = 0; k < SigTeeth; k++)
                {
                    float rad = SigFirst + k * SigStep;
                    float a = a0 + arm * 360f / SigArms + SigTwist * Mathf.Log(rad / SigFirst + 1f);
                    Vector3 at = me + Vector3Utility.FromAngleFlat(a) * rad;
                    int when = warn + k * SigEach;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, SigR, 0f, when, DamageDefOf.Bite, 8, 13, 30, 0f, k % 2 == 0 ? Ivory : Gum, null);
                    last = Mathf.Max(last, when);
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
                    Messages.Message("The Tongue has crawled back down into the throat of the maw, and after a while the warm breathing has begun again between the teeth. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveRoll)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Stop(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Tongue's roll: " + e, 81241560); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > RollFar && Rand.Chance(0.55f)) StartRoll(map, r, target);
            else if (dist <= BiteReach && Rand.Chance(0.6f)) StartBite(map, r, target);
            else if (dist <= LickReach) StartLick(map, r, target);
            else StartBreath(map, r, target);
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

        static IntVec3 FurthestStandable(Map map, Vector3 from, Vector3 u, ref float len)
        {
            for (float l = len; l > 2f; l -= 1f)
            {
                IntVec3 c = (from + u * l).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) { len = l; return c; }
            }
            return IntVec3.Invalid;
        }

        // the roll: curled into a ball, down a lane at the diver and off at an angle down a second, and it is where it stopped
        void StartRoll(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float dist = dir.magnitude;
            Vector3 u = dist < 0.1f ? Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) : dir / dist;
            float len = Mathf.Min(RollLen, dist + 2f);
            IntVec3 mid = FurthestStandable(map, me, u, ref len);
            if (!mid.IsValid) { StartBreath(map, r, target); return; }
            Vector3 hit = mid.ToVector3Shifted(); hit.y = 0f;
            Vector3 u2 = Vector3Utility.FromAngleFlat(u.AngleFlat() + (Rand.Bool ? BounceTurn : -BounceTurn));
            float len2 = BounceLen;
            IntVec3 end = FurthestStandable(map, hit, u2, ref len2);
            Vector3 stop = end.IsValid ? end.ToVector3Shifted() : hit; stop.y = 0f;
            int warn = Warn(r, RollWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Lane, p, me, hit, RollHalf, 0f, warn, DamageDefOf.Blunt, 9, 14, 40, 0f, Ivory, null);
            if (end.IsValid) m.Blow(PitLeviathanMark.Lane, p, hit, stop, RollHalf, 0f, warn + 30, DamageDefOf.Blunt, 9, 14, 40, 0f, Gum, null);
            r.move = MoveRoll; r.moveA = stop; r.moveFire = Find.TickManager.TicksGame + warn + 30;
            Face(p, hit);
            Hold(p, warn + 30);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it curls up*", Ivory, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + 30;
        }

        static void Stop(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 6; k++) MoteMaker.ThrowText(p.DrawPos + Vector3Utility.FromAngleFlat(k * 60f) * 1.6f, map, ".", Ivory, 1.5f);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*CRACK*", Gum, 3f);
        }

        // the teeth meet: rows along u on both sides of c closing in, a row a side at a time, last the middle; returns the last tick
        static int TeethMeet(PitLeviathanMap m, Pawn p, Vector3 c, Vector3 u, int warn, bool across)
        {
            int last = warn;
            for (int set = 0; set < (across ? 2 : 1); set++)
            {
                Vector3 along = set == 0 ? u : new Vector3(u.z, 0f, -u.x);
                Vector3 side = new Vector3(along.z, 0f, -along.x);
                int start = warn + set * (BiteRows + 2) * BiteEach;
                for (int k = 0; k <= BiteRows; k++)
                {
                    int when = start + k * BiteEach;
                    float off = (BiteRows - k) * BiteGap;
                    for (int s = (k == BiteRows ? 1 : 0); s < 2; s++)
                    {
                        Vector3 mid = c + side * (s == 0 ? -off : off);
                        m.Blow(PitLeviathanMark.Lane, p, mid - along * BiteLen, mid + along * BiteLen, BiteHalf, 0f, when, DamageDefOf.Bite, 7, 12, 25, 0f, k == BiteRows ? Gum : Ivory, null);
                    }
                    last = Mathf.Max(last, when);
                }
            }
            return last;
        }

        void StartBite(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, BiteWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 u = c - p.DrawPos; u.y = 0f;
            u = u.sqrMagnitude < 0.01f ? new Vector3(0f, 0f, 1f) : u.normalized;
            int last = TeethMeet(m, p, c, u, warn, Enraged(r));
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the teeth meet*", Ivory, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the lick: a sweep of lanes round an arc from one side of the diver to the other; enraged, back again
        void StartLick(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, LickWarn), each = Enraged(r) ? LickEach * 4 / 5 : LickEach;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float aim = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat();
            float sign = Rand.Bool ? 1f : -1f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int last = warn;
            int steps = Enraged(r) ? LickSteps * 2 - 1 : LickSteps;
            for (int k = 0; k < steps; k++)
            {
                int i = k < LickSteps ? k : 2 * (LickSteps - 1) - k;
                float a = aim + sign * (-LickArc / 2f + i * LickArc / (LickSteps - 1));
                Vector3 u = Vector3Utility.FromAngleFlat(a);
                int when = warn + k * each;
                m.Blow(PitLeviathanMark.Lane, p, me + u * 1.2f, me + u * LickLen, LickHalf, 0f, when, DamageDefOf.Blunt, 6, 10, 30, 0f, k < LickSteps ? Gum : Ivory, null);
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it lashes*", Gum, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the breath: hot puffs round the diver and one on them, then as many more between
        void StartBreath(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, BreathWarn), each = Enraged(r) ? BreathEach * 4 / 5 : BreathEach;
            Vector3 c = target.DrawPos; c.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            float a0 = Rand.Range(0f, 360f);
            int last = warn;
            int waves = Enraged(r) ? 3 : 2;
            for (int w = 0; w < waves; w++)
            {
                int when = warn + w * each;
                if (w == 0) m.Blow(PitLeviathanMark.Disc, p, c, c, BreathR, 0f, when, DamageDefOf.Burn, 4, 8, 15, 0f, Breath, null);
                for (int k = 0; k < BreathPuffs; k++)
                {
                    float a = a0 + (k + (w % 2 == 1 ? 0.5f : 0f)) * 360f / BreathPuffs;
                    float rad = w == 2 ? BreathSpread * 0.45f : (w == 0 ? BreathSpread * 0.6f : BreathSpread);
                    Vector3 at = c + Vector3Utility.FromAngleFlat(a) * rad;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, BreathR, 0f, when, DamageDefOf.Burn, 4, 8, 15, 0f, Breath, null);
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the maw breathes out*", Breath, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing hk = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HuskDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                hk = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (hk == null || !GenPlace.TryPlaceThing(hk, at, map, ThingPlaceMode.Near)) hk = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Silver", Rand.RangeInclusive(20, 40));
                Drop(map, at, "Steel", Rand.RangeInclusive(10, 20));
                Drop(map, at, PitMaw.MilkTooth, Rand.RangeInclusive(2, 3));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the maw breathes*", Ivory, 3f);
            Find.LetterStack.ReceiveLetter("The Tongue is dead",
                "It has curled up on itself between the teeth, the way its kind do when they die, into a plated ball, and its legs have gone still. After a long moment the warm breathing has begun again through the maw, slower and deeper than before, as if the mouth had only now found it could close.\n\n"
                + "In the folds under it, where it lay in the throat and took the first of everything, there was silver, coins off swallowed boats, and steel, fish-hooks and links of chain gone smooth, and a few of the maw's own milk teeth."
                + (hk != null ? " Your divers have cleaned out its shell and kept it whole, still curled, as big as a barrel." : "")
                + "\n\nIts tail meat is sweet as lobster. Eat it raw on rice; or split it and boil it in its own shell to a white broth.",
                LetterDefOf.PositiveEvent, hk != null ? new LookTargets(hk) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
