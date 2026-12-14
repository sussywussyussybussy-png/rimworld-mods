// THE ORCHARD FATHER (Design/PitLeviathans.md, the forty-sixth natural leviathan; the egg orchard's, 14 Dec). A sea spider
// as tall as the egg trees: a body hardly thicker than a diver's arm, in four pale segments, on eight legs so long and
// knobbly and grey that when he stands still among the orchard's rows you cannot tell which are legs and which are trees;
// a long proboscis out in front, a little tower of eyes on his head, and under him, on the two short egg-carrying legs
// that only the fathers of his kind have, great balls of pink eggs in jelly, the orchard's own. Among sea spiders it is the
// father who carries the eggs; the orchard was his, and the eggs on its trees are the ones he could not carry. Divers
// call him the Orchard Father.
//
//  WHY HE COMES: by himself while divers are in the orchard (Drift every check), more at dusk, five to eight, when the
//    eggs are warmest (DuskDrift); sooner when ripe eggs fall to a diver from his trees (+EggsBuild; PitOrchard.Fall) or
//    when they take apart the packing shed's crates and grading tables, the candling booth, the brooding stoves or the
//    scare-thieves (+TakeBuild; PitSalvage); soonest when they kill a hatchling, one of his (+KinBuild; FishSwim.cs).
//    At OmenBuild (two less once he has been driven off), the omen: every egg in the orchard stops moving at once, and
//    one row of the trees is one tree longer than it was.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE WALK: a diver within WalkReach, three times in five: he walks at them, his feet coming down in two tracks
//      either side of the line from him through the diver, one after another, left and right (WalkSteps a track,
//      StepBeat apart, stab 9-14, a stun of 20); enraged, a second walk across the first. Step out of the tracks sideways.
//    - THE CLUTCH: a diver within ClutchReach, three times in five: he lobs egg balls off his egg-legs, one on the
//      diver and the rest about them (ClutchEggs discs, blunt 9-13, a stun of 25), and a beat later each one hatches, a
//      ring of hatchlings bursting out of it (cut 7-11, a stun of 15); enraged, a second ring further out. Stand where
//      an egg landed, after it has hatched.
//    - THE PROBOSCIS: otherwise: he drives his proboscis at the diver, a lane from him through them (stab 11-17, a stun
//      of 30), and then sweeps it, a lane either side a beat later and wider again a beat after that (SweepDeg); enraged,
//      back to the middle. Get to the side, then come back in behind the sweep.
//  SIGNATURE (the framework's): THE ORCHARD WALKS: the trees about the diver come down on them, row on row: a grid of
//    trees round them (GridN by GridN, GridStep apart) where every other one comes down (a checkerboard, stab 10-15, a
//    stun of 30), and then the others; from the second phase his eggs hatch out of him in rings (Broods); at his last
//    stand, the walk as well. Stand on the squares that have just come down.
//    He fights to the end (provoked as he comes; the framework will not let him leave once provoked).
//  HIS DISHES (PitLeviathanDishes.cs): orchard father legs, steamed (his long legs steamed in their shell and cracked,
//    the meat pulled out in one white length and laid on ice with ponzu and grated daikon; cooked, a stove too), and for
//    a day its eater has the long reach of a thing that tends a whole orchard (OS_PitOrchardFatherReach: manipulation
//    +0.06); orchard father roe gunkan (the pink eggs off his egg-legs on rice in a band of nori, raw), and for a day
//    its eater shrugs off what would lay them low (OS_PitOrchardFatherBrood: immunity gain speed +0.15).
//  SLAIN: his head, proboscis and tower of eyes on a stand of his own leg joints, with one ball of his eggs set under it
//    in glass (OS_PitOrchardFatherHead), and what he had gathered: steel 40-70 (the brooding stoves' iron), wood 40-60
//    (crates and ladders he walked over), cloth 20-35 (the candling booth's canvas) and silver 30-50 (the packing shed's
//    till).
//
// ErrorOnce 81241712 (the kill, in FishSwim.cs), 81241713 (taken, in PitSalvage and PitOrchard), 81241714 (his moves);
// 81241715 his dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class OrchardFather : PitLeviathan
    {
        public override string Key { get { return "OrchardFather"; } }
        public override string Biome { get { return "Orchard"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Orchard Father"; } }
        public override string BroodCall { get { return "lifts his egg-legs, and every egg on every tree turns toward him"; } }

        public const string FishDef = "Fish_Pit_OrchardFather", HeadDef = "OS_PitOrchardFatherHead", KinFish = "Fish_Pit_Hatchling";
        public const float OmenBuild = 6f, Drift = 0.006f, DuskDrift = 0.012f, TakeBuild = 1f, EggsBuild = 0.6f, KinBuild = 0.4f;
        public const float Reach = 42f, WalkReach = 14f, StepOff = 2.2f, StepR = 1.6f, StepGap = 2.6f;
        public const float ClutchReach = 28f, EggR = 2.4f, EggScatter = 5f, HatchStep = 2.2f;
        public const float ProbeHalf = 1.2f, ProbeOver = 8f, SweepDeg = 22f;
        public const float GridStep = 3.4f, TreeR = 1.5f, BroodStep = 3.2f;
        public const int MoveGap = 500, MoveGapEnraged = 330;
        public const int WalkWarn = 90, WalkSteps = 6, StepBeat = 10;
        public const int ClutchWarn = 100, ClutchEggs = 3, HatchBeat = 30;
        public const int ProbeWarn = 110, SweepBeat = 26;
        public const int SigWarn = 150, GridN = 5, GridBeat = 40, Broods = 3, BroodBeat = 24;
        static readonly Color Bone = new Color(0.86f, 0.84f, 0.8f), Roe = new Color(1f, 0.55f, 0.6f), Jelly = new Color(0.95f, 0.8f, 0.85f), Bark = new Color(0.6f, 0.58f, 0.55f), Pink = new Color(0.95f, 0.45f, 0.55f);

        static bool InTheOrchard(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Orchard";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("OrchardFather");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Bone, 3f);
        }

        // From CompPitSalvage: the packing shed's crates and grading tables, the candling booth, a brooding stove or a scare-thief taken apart.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheOrchard(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName == "EggCrate" || defName == "GradingTable" || defName == "CandlingBooth" || defName == "BroodingStove" || defName == "ScareThief") Add(map, at, TakeBuild, "*a tree shifts its footing*");
        }

        // From PitOrchard.Fall: a clutch of ripe eggs fallen from one of his trees to a diver.
        public static void Picked(Map map, IntVec3 at)
        {
            if (!InTheOrchard(map)) return;
            Add(map, at, EggsBuild, "*the eggs all turn*");
        }

        // From FishPawn.Kill: a hatchling, one of his, killed in the orchard.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheOrchard(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*a long leg lifts*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 17 && h < 20 ? DuskDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*still*", Jelly, 2.5f);
                Messages.Message("Every egg in the egg orchard has stopped moving, all at once, every one, and they are all turned the same way. And one of the rows of trees is longer by one tree than it was this morning. Something is coming back to see to its eggs.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Orchard Father returns" : "The Orchard Father",
                    (r.scarred
                        ? "It is the Orchard Father again, come back among his trees, stepping carefully, the leg your divers cracked held a little higher than the others.\n\n"
                        : "The tree at the end of the row moves. Then it lifts, and it is a leg, and seven more lift with it, grey and knobbly and as long as the trees: a sea spider as tall as the orchard, his body hardly thicker than a diver's arm, a long proboscis out in front, a little tower of eyes on his head, and slung under him on two short legs of their own, great balls of pink eggs in jelly. Among sea spiders it is the father who carries the eggs. This orchard was his; the eggs on its trees are the ones he could not carry. Divers will call him the Orchard Father.\n\n")
                    + "Near, he walks at you, his feet coming down in two tracks either side of you, left, right, left: step out of the tracks sideways. Further off, he lobs his egg balls at you and about you, and a beat later they hatch, a ring of hatchlings bursting out of each: stand where an egg has landed, once it has hatched. Far off, he drives his proboscis at you, and then sweeps it wider and wider: get to the side, and come back in behind the sweep.\n\n"
                    + "When the orchard walks, the trees about you come down on you, every other one, and then the others: stand on the ones that have just come down.\n\n"
                    + "He has not come to be driven off. He has come for his eggs.",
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

        // THE ORCHARD WALKS: a checkerboard of trees about the diver, then the others; his broods; the walk
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target != null ? target.DrawPos : me; c.y = 0f;
            float turn = Rand.Range(0f, 90f);
            Vector3 ax = Vector3Utility.FromAngleFlat(turn), az = Vector3Utility.FromAngleFlat(turn + 90f);
            float half = (GridN - 1) * 0.5f;
            int last = SigWarn;
            for (int wave = 0; wave < 2; wave++)
            {
                int when = SigWarn + wave * GridBeat;
                for (int i = 0; i < GridN; i++)
                    for (int j = 0; j < GridN; j++)
                    {
                        if ((i + j) % 2 != wave) continue;
                        Vector3 at = c + ax * ((i - half) * GridStep) + az * ((j - half) * GridStep);
                        m.Blow(PitLeviathanMark.Disc, p, at, at, TreeR, 0f, when, DamageDefOf.Stab, 10, 15, 30, 0f, wave == 0 ? Bark : Bone, null);
                    }
                last = when;
            }
            if (phase >= 2)
            {
                for (int i = 0; i < Broods; i++)
                {
                    float inner = 2f + i * BroodStep * 2f;
                    int when = last + BroodBeat * (i + 1);
                    m.Blow(PitLeviathanMark.Ring, p, me, me, inner + BroodStep, inner, when, DamageDefOf.Cut, 7, 11, 20, 0f, i % 2 == 0 ? Roe : Jelly, null);
                }
                last += BroodBeat * Broods;
            }
            if (phase >= 3 && target != null) last = Mathf.Max(last, Walk(m, p, c, last + 30, 2));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the orchard walks*", Bone, 3.5f);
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
                    Messages.Message("The Orchard Father has stalked back off among the egg trees, and you cannot tell now which of them were legs. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                if (dist <= WalkReach && Rand.Chance(0.6f)) StartWalk(map, r, target);
                else if (dist <= ClutchReach && Rand.Chance(0.6f)) StartClutch(map, r, target);
                else StartProboscis(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Orchard Father's moves: " + e, 81241714); }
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

        // the walk: two tracks of footfalls either side of the line through the diver, left and right in turn
        static int Walk(PitLeviathanMap m, Pawn p, Vector3 c, int warn, int walks)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            int last = warn;
            for (int w = 0; w < walks; w++)
            {
                Vector3 along = c - me; along.y = 0f;
                if (along.sqrMagnitude < 0.01f) along = Vector3.forward;
                along = along.normalized;
                if (w == 1) along = new Vector3(along.z, 0f, -along.x);     // the second walk goes across the first
                Vector3 across = new Vector3(along.z, 0f, -along.x);
                Vector3 from = c - along * (WalkSteps * 0.5f * StepGap);
                for (int i = 0; i < WalkSteps; i++)
                {
                    float side = i % 2 == 0 ? 1f : -1f;
                    Vector3 at = from + along * (i * StepGap) + across * (side * StepOff);
                    int when = warn + (w * WalkSteps + i) * StepBeat;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, StepR, 0f, when, DamageDefOf.Stab, 9, 14, 20, 0f, i % 2 == 0 ? Bone : Bark, null);
                    Vector3 at2 = from + along * (i * StepGap + StepGap * 0.5f) - across * (side * StepOff);
                    m.Blow(PitLeviathanMark.Disc, p, at2, at2, StepR, 0f, when + StepBeat / 2, DamageDefOf.Stab, 9, 14, 20, 0f, i % 2 == 0 ? Bark : Bone, null);
                    last = when + StepBeat / 2;
                }
            }
            return last;
        }

        void StartWalk(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            int last = Walk(m, p, c, Warn(r, WalkWarn), Enraged(r) ? 2 : 1);
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*step, step*", Bone, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the clutch: egg balls on the diver and about them, each hatching a ring a beat later
        void StartClutch(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, ClutchWarn);
            Vector3 c = target.DrawPos; c.y = 0f;
            int last = warn;
            bool enraged = Enraged(r);
            for (int i = 0; i < ClutchEggs; i++)
            {
                Vector3 at = i == 0 ? c : c + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(EggR * 1.5f, EggScatter);
                m.Blow(PitLeviathanMark.Disc, p, at, at, EggR, 0f, warn, DamageDefOf.Blunt, 9, 13, 25, 0f, Roe, null);
                int hatch = warn + HatchBeat;
                m.Blow(PitLeviathanMark.Ring, p, at, at, EggR + HatchStep, EggR, hatch, DamageDefOf.Cut, 7, 11, 15, 0f, Jelly, null);
                last = hatch;
                if (enraged)
                {
                    m.Blow(PitLeviathanMark.Ring, p, at, at, EggR + HatchStep * 2.2f, EggR + HatchStep * 1.2f, hatch + HatchBeat, DamageDefOf.Cut, 7, 11, 15, 0f, Pink, null);
                    last = hatch + HatchBeat;
                }
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*his clutch*", Roe, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the proboscis: a lane through the diver, then swept wider either side; enraged, back to the middle
        void StartProboscis(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 along = Toward(p, c);
            float len = (c - me).magnitude + ProbeOver;
            float ang = along.AngleFlat();
            int warn = Warn(r, ProbeWarn);
            m.Blow(PitLeviathanMark.Lane, p, me, me + along * len, ProbeHalf, 0f, warn, DamageDefOf.Stab, 11, 17, 30, 0f, Bone, null);
            int last = warn;
            for (int k = 1; k <= 2; k++)
            {
                int when = warn + k * SweepBeat;
                for (int s = -1; s <= 1; s += 2)
                {
                    Vector3 dir = Vector3Utility.FromAngleFlat(ang + s * k * SweepDeg);
                    m.Blow(PitLeviathanMark.Lane, p, me, me + dir * len, ProbeHalf, 0f, when, DamageDefOf.Stab, 11, 17, 30, 0f, k == 1 ? Bark : Pink, null);
                }
                last = when;
            }
            if (Enraged(r))
            {
                last += SweepBeat;
                m.Blow(PitLeviathanMark.Lane, p, me, me + along * len, ProbeHalf, 0f, last, DamageDefOf.Stab, 11, 17, 30, 0f, Roe, null);
            }
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the proboscis*", Bone, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing head = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HeadDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                head = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (head == null || !GenPlace.TryPlaceThing(head, at, map, ThingPlaceMode.Near)) head = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Steel", Rand.RangeInclusive(40, 70));
                Drop(map, at, "WoodLog", Rand.RangeInclusive(40, 60));
                Drop(map, at, "Cloth", Rand.RangeInclusive(20, 35));
                Drop(map, at, "Silver", Rand.RangeInclusive(30, 50));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*...*", Bone, 3f);
            Find.LetterStack.ReceiveLetter("The Orchard Father comes down",
                "His legs fold, one by one, slowly, the way a tree comes down that has been dead a long time, and he settles among the egg trees with his egg-legs still curled round his clutch, holding it off the silt. Then the eggs on every tree in the orchard begin to move again, all at once, every one, the way they did before he came.\n\n"
                + "Where he had walked, along the rows, were the things he had stepped over and carried off: the brooding stoves' iron, crates and ladders, the candling booth's black canvas, and the packing shed's till."
                + (head != null ? " Your divers have set his head, proboscis and tower of eyes on a stand of his own leg joints, with one ball of his eggs set under it in glass." : "")
                + "\n\nHis legs are full of sweet white meat, best steamed in the shell and pulled out in one length; his eggs are good raw on rice.",
                LetterDefOf.PositiveEvent, head != null ? new LookTargets(head) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
