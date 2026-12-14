// THE UNDERTAKER (Design/PitLeviathans.md, the twenty-sixth natural leviathan; the whale fall's, 14 Dec). A sleeper
// shark as long as the whale it has come to eat, so old that the oldest harpoons in its hide are of a make nobody has
// forged for four hundred years: thick and slow and grey-brown, its skin a map of white scars, blind, with a pale worm
// hanging from each eye that glows faintly in the dark, and a lower jaw of slanting teeth it saws with, rolling its whole
// body. The whale fall's sleeper sharks are its kind, and they make way for it. Divers call it the Undertaker: whatever
// falls down here, it is the one that comes for it in the end.
//
//  WHY IT COMES: it comes by itself while divers are at the whale fall (Drift every check), sooner when they strip the
//    whale (the ambergris, the baleen, the blubber scraps, the strewn bones, the shark teeth, a vertebra lamp, the bone
//    oil seep or the feeding pits taken, +StripBuild), and soonest when they kill its kind (a sleeper shark, +KinBuild;
//    FishSwim.cs). At OmenBuild (two less once it has been driven off), the omen: everything at the whale fall stops
//    eating at once and goes, the hagfish knot themselves up in their slime, and the whale's ribs creak.
//  THE SLOW RUSH (how it moves): a diver within RushReach, or one more than RushFar off: it comes at them slow, and
//    then not slow, a lane from it toward them, RushHalf to either side (bite 9-14, a stun of 30), and where the lane
//    ends it is. Get out of its way, sideways.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE ROLLING SAW: a diver within SawReach: it bites and rolls its whole body to saw, and the jaw sweeps a fan in
//      front of it, SawSteps lanes SawEach apart from one side to the other and back (cut 6-10, a stun of 20). Enraged,
//      a third sweep. Stand behind the sweep, where it has just been.
//    - THE BONE FALL: a diver further off: it shoulders a rib of the whale, and bones come down round the diver: a ring
//      of FallRing discs FallInner out, then one on the diver, then a ring of FallOuter turned half a step (blunt 7-11,
//      a stun of 45). Enraged, a third ring further out. Step between them, then out.
//  SIGNATURE (the framework's): THE UNDERTAKING: it circles the diver, and the circle closes, a ring at a time from
//    SigRings rings out to the middle, SigStep apart (cut 6-10, a stun of 25): step outward over each ring just after
//    it has passed you. Enraged, it closes twice; at its last stand the bones fall as it closes.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): undertaker hakarl (its flesh buried and cured for months and hung to dry, cut in
//    cubes, with a glass of clear spirit; raw) gives its eater a stomach nothing can poison for a day (ToxicResistance
//    +0.4); thrice-boiled undertaker (its flesh boiled three times in three changes of water, as the old hunters did;
//    cooked, a stove too) gives them something of its four hundred years (ImmunityGainSpeed +0.25).
//  SLAIN: the harpoons out of its hide (OS_PitUndertakerHarpoons, a sheaf of them from four centuries, every one a
//    different make, bound on a rack), and what it had swallowed in all that time: silver 30-60, gold 3-8.
//
// ErrorOnce 81241530 (the kill, in FishSwim.cs), 81241531 (taken, in PitSalvage), 81241532 (the rush); 81241533 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Undertaker : PitLeviathan
    {
        public override string Key { get { return "Undertaker"; } }
        public override string Biome { get { return "WhaleFall"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Undertaker"; } }
        public override string BroodCall { get { return "rolls slowly over in the dark, and the sleeper sharks of the whale fall leave the bones and come to it"; } }

        public const string FishDef = "Fish_Pit_Undertaker", HarpoonsDef = "OS_PitUndertakerHarpoons", KinFish = "Fish_Pit_SleeperShark";
        public const float OmenBuild = 6f, Drift = 0.01f, StripBuild = 1f, KinBuild = 2f;
        public const float Reach = 34f, RushReach = 4.5f, RushFar = 18f, RushLen = 13f, RushHalf = 1.8f;
        public const float SawReach = 14f, SawLen = 12f, SawHalf = 0.8f, SawSpread = 110f;
        public const float FallInner = 3f, FallOuter = 5.5f, FallR = 1.4f;
        public const int MoveGap = 540, MoveGapEnraged = 360, RushWarn = 110;
        public const int SawWarn = 100, SawSteps = 7, SawEach = 13;
        public const int FallWarn = 110, FallRing = 6, FallEach = 45;
        public const int SigRings = 6, SigWarn = 140, SigStep = 40;
        public const float SigW = 1.5f;
        const int MoveRush = 1;
        static readonly Color Scar = new Color(0.92f, 0.9f, 0.84f), Worm = new Color(0.75f, 0.95f, 0.85f), Bone = new Color(0.95f, 0.9f, 0.78f), Cold = new Color(0.6f, 0.75f, 0.85f);

        static bool AtTheFall(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "WhaleFall";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Undertaker");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Cold, 3f);
        }

        // From CompPitSalvage: the whale, stripped.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!AtTheFall(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "Ambergris" && defName != "Baleen" && defName != "BaleenLit" && defName != "BlubberScraps" && defName != "StrewnBones"
                && defName != "SharkTeeth" && defName != "VertebraLamp" && defName != "VertebraLampLit" && defName != "BoneOilSeep" && defName != "FeedingPits") return;
            Add(map, at, StripBuild, "*the ribs creak*");
        }

        // From FishPawn.Kill: its kind, killed.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!AtTheFall(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*something old turns over*");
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
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*everything stops eating*", Cold, 2.5f);
                Messages.Message("Everything at the whale fall has stopped eating at once. The crabs have let go of the bones, the rattails have gone, the hagfish have knotted themselves up in their own slime, and the sleeper sharks have backed off the carcass and are lying still on the floor, facing the dark, waiting. Over it all the whale's ribs are creaking. Something is coming to the funeral that everything else makes room for.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Undertaker comes again" : "The Undertaker",
                    (r.scarred
                        ? "It is the Undertaker again, slow out of the dark, and among the white scars of four hundred years there are new ones, still pink: the ones your divers gave it. It has come to finish what it came for.\n\n"
                        : "Out of the dark, slow, comes a sleeper shark as long as the whale: thick and grey-brown, its hide a map of white scars and stuck with harpoons so old nobody knows who forged them, blind, a pale worm hanging from each eye and glowing faintly. It has come for the whale, and for whatever else has fallen down here. Divers will call it the Undertaker.\n\n")
                    + "It comes at you slow, and then not slow: get out of its way, sideways.\n\n"
                    + "Near, it bites and rolls its whole body to saw, and its jaw sweeps a fan in front of it and back: stand where it has just been. Far off, it shoulders a rib of the whale and bones come down round you in rings: step between them, then out. And sometimes it circles you, and the circle closes a ring at a time: step outward over each ring just after it passes.\n\n"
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

        // THE UNDERTAKING: the circle closes on the diver a ring at a time, from the outside in
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target != null ? target.DrawPos : me; c.y = 0f;
            int last = SigWarn;
            int closes = phase >= 2 ? 2 : 1;
            for (int round = 0; round < closes; round++)
            {
                int start = SigWarn + round * (SigRings * SigStep + 80);
                for (int k = 0; k < SigRings; k++)
                {
                    int band = SigRings - 1 - k;
                    float inner = band * SigW, outer = inner + SigW;
                    int when = start + k * SigStep;
                    if (band == 0) m.Blow(PitLeviathanMark.Disc, p, c, c, outer, 0f, when, DamageDefOf.Cut, 6, 10, 25, 0f, Scar, null);
                    else m.Blow(PitLeviathanMark.Ring, p, c, c, outer, inner, when, DamageDefOf.Cut, 6, 10, 25, 0f, k % 2 == 0 ? Scar : Cold, null);
                    last = when;
                }
            }
            if (phase >= 3) last = Mathf.Max(last, BoneFall(map, m, p, c, SigWarn, true));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*it circles*", Scar, 3.5f);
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
                    Messages.Message("The Undertaker has gone back into the dark as slowly as it came, and one by one the things of the whale fall are coming back to the bones to eat. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveRush)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Undertaker's rush: " + e, 81241532); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist <= RushReach || dist > RushFar) StartRush(map, r, target);
            else if (dist <= SawReach && Rand.Chance(0.6f)) StartSaw(map, r, target);
            else StartFall(map, r, target);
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

        // the slow rush: along a wide lane, and it is where the lane ends
        void StartRush(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float dist = dir.magnitude;
            Vector3 u = dist < 0.1f ? new Vector3(0f, 0f, 1f) : dir / dist;
            float len = Mathf.Min(RushLen, dist + 2.5f);
            IntVec3 to = IntVec3.Invalid;
            for (float l = len; l > 1.5f && !to.IsValid; l -= 1f)
            {
                IntVec3 c = (me + u * l).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) to = c;
            }
            if (!to.IsValid) { StartSaw(map, r, target); return; }
            Vector3 end = to.ToVector3Shifted(); end.y = 0f;
            int warn = Warn(r, RushWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Lane, p, me, end, RushHalf, 0f, warn, DamageDefOf.Bite, 9, 14, 30, 0f, Scar, null);
            r.move = MoveRush; r.moveA = end; r.moveFire = Find.TickManager.TicksGame + warn;
            Face(p, end);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*slow...*", Cold, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 6; k++) MoteMaker.ThrowText(p.DrawPos + Vector3Utility.FromAngleFlat(k * 60f) * 1.4f, map, "*", Bone, 1.5f);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*...then not*", Scar, 3f);
        }

        // the rolling saw: a fan of lanes swept from one side to the other in front of it, and back
        void StartSaw(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, SawWarn), each = Enraged(r) ? SawEach * 4 / 5 : SawEach;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float aim = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat();
            int sweeps = Enraged(r) ? 3 : 2, last = warn, t = warn;
            int side = Rand.Chance(0.5f) ? 1 : -1;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int s = 0; s < sweeps; s++)
            {
                for (int k = 0; k < SawSteps; k++)
                {
                    float a = aim + side * (SawSpread / 2f - k * SawSpread / (SawSteps - 1));
                    Vector3 u = Vector3Utility.FromAngleFlat(a);
                    m.Blow(PitLeviathanMark.Lane, p, me + u * 1.6f, me + u * SawLen, SawHalf, 0f, t, DamageDefOf.Cut, 6, 10, 20, 0f, k % 2 == 0 ? Scar : Bone, null);
                    last = t;
                    t += each;
                }
                side = -side;
                t += 25;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it rolls and saws*", Scar, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the bone fall: rings of falling bones round a place; returns the last tick
        static int BoneFall(Map map, PitLeviathanMap m, Pawn p, Vector3 c, int warn, bool mad)
        {
            float turn = Rand.Range(0f, 60f);
            int last = warn;
            for (int k = 0; k < FallRing; k++)
            {
                Vector3 at = c + Vector3Utility.FromAngleFlat(turn + k * 360f / FallRing) * FallInner;
                m.Blow(PitLeviathanMark.Disc, p, at, at, FallR, 0f, warn, DamageDefOf.Blunt, 7, 11, 45, 0f, Bone, null);
            }
            last = warn + FallEach;
            m.Blow(PitLeviathanMark.Disc, p, c, c, FallR + 0.4f, 0f, last, DamageDefOf.Blunt, 7, 11, 45, 0f, Bone, null);
            int n = FallRing + 2;
            last = warn + FallEach * 2;
            for (int k = 0; k < n; k++)
            {
                Vector3 at = c + Vector3Utility.FromAngleFlat(turn + (k + 0.5f) * 360f / n) * FallOuter;
                m.Blow(PitLeviathanMark.Disc, p, at, at, FallR, 0f, last, DamageDefOf.Blunt, 7, 11, 45, 0f, Bone, null);
            }
            if (mad)
            {
                n = FallRing + 4;
                last = warn + FallEach * 3;
                for (int k = 0; k < n; k++)
                {
                    Vector3 at = c + Vector3Utility.FromAngleFlat(turn + k * 360f / n) * (FallOuter + 2.5f);
                    m.Blow(PitLeviathanMark.Disc, p, at, at, FallR, 0f, last, DamageDefOf.Blunt, 7, 11, 45, 0f, Bone, null);
                }
            }
            return last;
        }

        void StartFall(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, FallWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            int last = BoneFall(map, m, p, c, warn, Enraged(r));
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it shoulders a rib*", Bone, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing hp = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HarpoonsDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                hp = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (hp == null || !GenPlace.TryPlaceThing(hp, at, map, ThingPlaceMode.Near)) hp = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Silver", Rand.RangeInclusive(30, 60));
                Drop(map, at, "Gold", Rand.RangeInclusive(3, 8));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the whale fall eats again*", Bone, 3f);
            Find.LetterStack.ReceiveLetter("The Undertaker is dead",
                "It has rolled over for the last time and lies across the floor beside the whale, nearly as long, and the worms on its eyes have gone dark. Already the crabs are coming back to the bones, and the hagfish are coming out of their slime, and some of them are coming to it: it will be a whale fall of its own in time.\n\n"
                + "There was silver in it, old coins of a dozen mints, and a little gold: four hundred years of things it swallowed."
                + (hp != null ? " And your divers have pulled the harpoons out of its hide, every one a different make, the oldest of a kind nobody has forged in centuries, and bound them on a rack." : "")
                + "\n\nIts flesh is poison fresh. Bury it and cure it for months, as the old hunters did, and eat it in cubes with a glass of something strong; or boil it three times in three changes of water.",
                LetterDefOf.PositiveEvent, hp != null ? new LookTargets(hp) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
