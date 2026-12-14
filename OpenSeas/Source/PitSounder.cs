// THE SOUNDER (Design/PitLeviathans.md, the thirty-second natural leviathan; the unbottom's, 14 Dec). A snailfish as long
// as a ship, the deepest of all fish grown to the size of the deepest water: soft and pink and half see-through, so
// that its spine shows through it like a string of beads, and its heart, slow, and the last things it swallowed; no
// scales, a tadpole's great soft head with two eyes like pinheads, a sucker disc under its chin, and a long tail fringed
// all the way round with fin. The surveyors who came down to find the bottom of the unbottom let their leads down on
// thousands of fathoms of line, and one day a lead came back up sucked clean and the line slimed pink. What their
// soundings found instead of a floor, divers call the Sounder.
//
//  WHY IT COMES: by itself while divers are in the unbottom (Drift every check), sooner when they take the surveyors'
//    things or break the floor (a sounding reel, a survey stake, a risen lead, a lifted slab, +TakeBuild; PitSalvage),
//    and soonest when they kill one of its snailfish (+KinBuild; FishSwim.cs). At OmenBuild (two less once it has been
//    driven off), the omen: every line left hanging into the holes goes taut at once and then slack, and the floor
//    underfoot gives, a finger's breadth, as if something had let go of it from beneath.
//  THE FALL (how it moves): a diver further than FallFar and the floor gives way round them in pieces, FallHoles holes
//    one after another (blunt 7-11, a stun of 30), and it comes up through the last of them. Watch where the holes go
//    and keep off the last.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE PRESSURE: a diver within PressReach, three times in five: the weight of the water closes on them in rings,
//      from far out to close in, one after another (blunt 5-9, a stun of 40). Step out across each ring after it has
//      passed. Enraged, a second closing after the first.
//    - THE LEADS: a diver further off within LeadReach: the surveyors' leads come down through the water on their
//      lines, a row of them across the diver from one end to the other, then a row across that (blunt 8-12, a stun of
//      30). Keep moving off the line. Enraged, both rows at once.
//    - THE DEPTHS: further still: holes open all round it, wave after wave, wherever (blunt 4-8, a long stun of 50).
//      Read each wave and stand where it is not. Enraged, a wave more.
//  SIGNATURE (the framework's): THE NEXT FLOOR: the floor round the diver gives way all at once, a grid of holes seven by
//    seven, but for three places (frostbite 6-10, a stun of 35, chilled by the deep water under): get onto one of the
//    three. Enraged, it gives way again with three new places. At its last stand the pressure closes on the diver too.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): sounder aspic (its flesh simmered down into its own clear jelly and set cold in a
//    mould, slices of it trembling on the plate; cooked, a stove too) and for a day its eater sleeps as deep as the
//    unbottom (RestRateMultiplier +0.25); sounder sashimi (its raw flesh, so soft and clear it melts, laid on chilled
//    slate; raw) and for a day whatever they dig out of the rock gives them more (MiningYield +0.15).
//  SLAIN: the last lead it swallowed, still on its line (OS_PitSounderLead, sucked clean and shining), and what was in
//    it: silver 15-30, steel 10-16 (the surveyors' leads and reels), uranium 1-2 (off the sunk slabs).
//
// ErrorOnce 81241586 (the kill, in FishSwim.cs), 81241587 (taken, in PitSalvage), 81241588 (the fall); 81241589 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Sounder : PitLeviathan
    {
        public override string Key { get { return "Sounder"; } }
        public override string Biome { get { return "Unbottom"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Sounder"; } }
        public override string BroodCall { get { return "lets the floor go under itself for a moment, and the things of the unbottom come up out of the holes to it"; } }

        public const string FishDef = "Fish_Pit_Sounder", LeadDef = "OS_PitSounderLead", KinFish = "Fish_Pit_Snailfish";
        public const float OmenBuild = 6f, Drift = 0.01f, TakeBuild = 1f, KinBuild = 2f;
        public const float Reach = 34f, FallFar = 17f, FallR = 2.0f, FallSpread = 6f;
        public const float PressReach = 9f, PressOut = 11f, PressBand = 1.4f;
        public const float LeadReach = 22f, LeadLen = 12f, LeadStep = 2.4f, LeadR = 1.3f;
        public const float DepthR = 1.6f, DepthSpread = 14f;
        public const float FloorStep = 2.5f, FloorR = 1.35f;
        public const int MoveGap = 520, MoveGapEnraged = 350, FallWarn = 100, FallEach = 26, FallHoles = 5;
        public const int PressRings = 5, PressWarn = 100, PressEach = 28;
        public const int LeadWarn = 100, LeadEach = 12;
        public const int DepthWaves = 3, DepthHoles = 10, DepthWarn = 110, DepthEach = 55;
        public const int FloorSide = 7, FloorSafe = 3, FloorWarn = 150, FloorAgain = 90;
        const int MoveFall = 1;
        static readonly Color Flesh = new Color(1f, 0.7f, 0.75f), Deep = new Color(0.35f, 0.4f, 0.6f), Lead = new Color(0.7f, 0.72f, 0.78f);

        static bool InTheUnbottom(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Unbottom";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Sounder");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Flesh, 3f);
        }

        // From CompPitSalvage: the surveyors' things taken, or the floor broken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheUnbottom(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "SoundingReel" && defName != "SurveyStake" && defName != "RisenLead" && defName != "LiftedSlab") return;
            Add(map, at, TakeBuild, "*a line goes taut*");
        }

        // From FishPawn.Kill: one of its snailfish, killed.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheUnbottom(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*the floor gives*");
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
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the floor gives*", Flesh, 2.5f);
                Messages.Message("Every line left hanging down the holes of the unbottom has gone taut at once, singing, and then slack, all together. A moment after, the floor under the divers' feet gave, a finger's breadth, and held, as if something underneath had let go of it and then thought better. Something has come up from below the floors.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Sounder comes up again" : "The Sounder",
                    (r.scarred
                        ? "It is the Sounder again, up through the floor of the unbottom, the wounds your divers made in it healed over pale, the way jelly heals. Its slow heart is beating faster than it did.\n\n"
                        : "Up through a hole in the floor of the unbottom, slowly, comes a snailfish as long as a ship. It is soft and pink and half see-through: its spine shows through it like a string of beads, and its heart, beating slow, and the last things it swallowed. It has no scales, a great soft tadpole's head with two eyes like pinheads, a sucker under its chin and a long tail fringed with fin all round. The surveyors who let their leads down here looking for the bottom found this instead. Divers will call it the Sounder.\n\n")
                    + "Keep off it and the floor gives way round you in pieces, and it comes up through the last hole: keep off the last.\n\n"
                    + "Near, the weight of the water closes on you in rings from far to close: step out across each one after it passes. Further, the surveyors' leads come down in a row across you, then a row across that: keep moving. Far off, holes open all round it, wave after wave: stand where the wave is not. And sometimes the whole floor round you goes at once but for three places: get onto one.\n\n"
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

        // THE NEXT FLOOR: a grid of holes round the diver but for three places; enraged, again with three new places
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            int last = NextFloor(m, p, c, FloorWarn);
            if (phase >= 2) last = Mathf.Max(last, NextFloor(m, p, c, last + FloorAgain));
            if (phase >= 3) last = Mathf.Max(last, Pressure(m, p, c, FloorWarn + 20, false));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the next floor*", Deep, 3.5f);
        }

        static int NextFloor(PitLeviathanMap m, Pawn p, Vector3 c, int warn)
        {
            HashSet<int> safe = new HashSet<int>();
            while (safe.Count < FloorSafe) safe.Add(Rand.Range(0, FloorSide * FloorSide));
            for (int i = 0; i < FloorSide; i++)
                for (int k = 0; k < FloorSide; k++)
                {
                    if (safe.Contains(i * FloorSide + k)) continue;
                    Vector3 at = c + new Vector3((i - (FloorSide - 1) / 2f) * FloorStep, 0f, (k - (FloorSide - 1) / 2f) * FloorStep);
                    m.Blow(PitLeviathanMark.Disc, p, at, at, FloorR, 0f, warn, DamageDefOf.Frostbite, 6, 10, 35, 0.05f, Deep, null);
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
                    Messages.Message("The Sounder has let the floor go under itself and sunk away through it, down to the next floor and the next. The lines in the holes hang still. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveFall)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Rise(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Sounder's fall: " + e, 81241588); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > FallFar && Rand.Chance(0.55f)) StartFall(map, r, target);
            else if (dist <= PressReach && Rand.Chance(0.6f)) StartPressure(map, r, target);
            else if (dist <= LeadReach) StartLeads(map, r, target);
            else StartDepths(map, r, target);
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

        // the fall: holes round the diver one after another, and it comes up through the last
        void StartFall(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, FallWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            IntVec3 to = IntVec3.Invalid;
            for (int k = 0; k < FallHoles; k++)
            {
                Vector3 at = c + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1.5f, FallSpread);
                if (k == FallHoles - 1)
                {
                    for (int t = 0; t < 10 && !to.IsValid; t++)
                    {
                        IntVec3 q = at.ToIntVec3();
                        if (q.InBounds(map) && q.Standable(map)) to = q;
                        else at = c + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1.5f, FallSpread);
                    }
                    if (!to.IsValid) { StartDepths(map, r, target); return; }
                    at = to.ToVector3Shifted(); at.y = 0f;
                }
                m.Blow(PitLeviathanMark.Disc, p, at, at, FallR, 0f, warn + k * FallEach, DamageDefOf.Blunt, 7, 11, 30, 0f, k == FallHoles - 1 ? Flesh : Deep, null);
            }
            r.move = MoveFall; r.moveA = to.ToVector3Shifted(); r.moveFire = Find.TickManager.TicksGame + warn + (FallHoles - 1) * FallEach;
            Hold(p, warn + FallHoles * FallEach);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the floor goes*", Deep, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + FallHoles * FallEach;
        }

        static void Rise(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 8; k++) MoteMaker.ThrowText(p.DrawPos + Vector3Utility.FromAngleFlat(k * 45f) * 1.8f, map, "o", Flesh, 1.5f);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*it comes up*", Flesh, 3f);
        }

        // the pressure: rings closing on c from far out to close in; returns the last tick
        static int Pressure(PitLeviathanMap m, Pawn p, Vector3 c, int warn, bool again)
        {
            int last = warn;
            for (int w = 0; w < (again ? 2 : 1); w++)
                for (int k = 0; k < PressRings; k++)
                {
                    float outer = PressOut - k * (PressOut - PressBand) / (PressRings - 1);
                    int when = warn + w * (PressRings * PressEach + 40) + k * PressEach;
                    m.Blow(PitLeviathanMark.Ring, p, c, c, outer, Mathf.Max(0f, outer - PressBand), when, DamageDefOf.Blunt, 5, 9, 40, 0f, k % 2 == 0 ? Deep : Flesh, null);
                    last = when;
                }
            return last;
        }

        void StartPressure(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, PressWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            int last = Pressure(m, p, c, warn, Enraged(r));
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the weight of it*", Deep, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the leads: a row of leads down across the diver, end to end, then a row across that; enraged, both at once
        void StartLeads(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, LeadWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 u = Vector3Utility.FromAngleFlat(Rand.Range(0f, 180f)), v = new Vector3(u.z, 0f, -u.x);
            int n = Mathf.RoundToInt(LeadLen * 2f / LeadStep) + 1;
            int last = warn;
            for (int row = 0; row < 2; row++)
            {
                Vector3 dir = row == 0 ? u : v;
                int start = Enraged(r) ? warn : warn + row * (n * LeadEach + 30);
                for (int k = 0; k < n; k++)
                {
                    Vector3 at = c + dir * (-LeadLen + k * LeadStep);
                    int when = start + k * LeadEach;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, LeadR, 0f, when, DamageDefOf.Blunt, 8, 12, 30, 0f, Lead, null);
                    last = Mathf.Max(last, when);
                }
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the leads come down*", Lead, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the depths: holes opening all round it, wave after wave; enraged, a wave more
        void StartDepths(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, DepthWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int waves = Enraged(r) ? DepthWaves + 1 : DepthWaves, last = warn;
            for (int w = 0; w < waves; w++)
            {
                int when = warn + w * DepthEach;
                for (int k = 0; k < DepthHoles; k++)
                {
                    Vector3 at = me + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(3f, DepthSpread);
                    m.Blow(PitLeviathanMark.Disc, p, at, at, DepthR, 0f, when, DamageDefOf.Blunt, 4, 8, 50, 0f, w % 2 == 0 ? Deep : Flesh, null);
                }
                Vector3 aim = target.DrawPos; aim.y = 0f;
                m.Blow(PitLeviathanMark.Disc, p, aim, aim, DepthR, 0f, when + 10, DamageDefOf.Blunt, 4, 8, 50, 0f, Deep, null);      // one always under the diver, late
                last = when + 10;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the floors open*", Deep, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing ld = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(LeadDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                ld = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (ld == null || !GenPlace.TryPlaceThing(ld, at, map, ThingPlaceMode.Near)) ld = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Silver", Rand.RangeInclusive(15, 30));
                Drop(map, at, "Steel", Rand.RangeInclusive(10, 16));
                Drop(map, at, "Uranium", Rand.RangeInclusive(1, 2));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*still*", Flesh, 3f);
            Find.LetterStack.ReceiveLetter("The Sounder is dead",
                "It has settled on the floor of the unbottom, soft, and its slow heart that showed through it has stopped. Already it is going cloudy, the way jelly does out of the deep. The lines in the holes hang straight down and still.\n\n"
                + "Inside it, where its spine showed through, were the things it had swallowed off the surveyors' lines over the years: their leads and the reels' iron, coins out of their pockets, and a little of the sunk slabs' heavy stone."
                + (ld != null ? " Your divers have drawn out the last lead it swallowed, still on its line, sucked clean and shining." : "")
                + "\n\nIts flesh is soft and clear. Simmer it down into its own jelly and set it cold; or cut it raw and lay it on chilled slate, quickly, before it melts.",
                LetterDefOf.PositiveEvent, ld != null ? new LookTargets(ld) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
