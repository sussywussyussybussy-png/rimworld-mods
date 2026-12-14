// THE ROAD-MOTHER (Design/PitLeviathans.md, the thirty-third natural leviathan; the leviathan's road's, 14 Dec). The oldest
// of the black-and-gold serpents that pass along the road at night, and the one that wore it: so long that nobody has
// seen both ends of her at once, her scales the size of doors and worn smooth as paving on the underside, black ridged
// with gold, a mane of gold fins down her back like a banner, and a head like a ship's prow with eyes the colour of
// lamps. The hunters who came down to the road with blinds and chained hooks found
// her scales, shed, along the road, and wanted the one they came off. Divers call her the Road-Mother.
//
//  WHY IT COMES: by itself while divers are on the road (Drift every check), sooner when they take the hunters' things or
//    her shed scales (a shed scale, a chained hook, a hunters' blind, lit or not, or the stones out of a leviathan's gizzard, +TakeBuild;
//    PitSalvage), and
//    soonest when they kill one of her serpents (+KinBuild; FishSwim.cs). At OmenBuild (two less once she has been driven
//    off), the omen: the grooves in the road's floor begin to hum, all of them, and the bones beside it rattle, and far
//    off down the road, both ways at once, two lamps.
//  THE PASS (how it moves): a diver further than PassFar and she comes along the road at them: a long lane from where she
//    is through where they stand and on beyond (blunt 12-18, a stun of 40), and she is at the far end of it. Get off the
//    road's line.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE COILS: a diver within CoilReach, three times in five: she coils, and the coils go out from her in a spiral, two
//      arms of it (three enraged), one place after another (blunt 6-10, a stun of 30). Turn with the spiral, not across it.
//    - THE SCALES: a diver further off within ScaleReach: she shakes, and her loose scales fly at them in fans, three
//      waves of seven, each wave turned half a gap from the last (cut 6-10, a stun of 20). Step into the gap, then step
//      again. Enraged, a fourth wave.
//    - THE WAKE: further still: her wake closes on the diver from both sides, wall after wall of churned water coming in
//      (blunt 5-9, a stun of 35); the middle is safe. Enraged, the middle goes last of all: step out into a spent wall.
//  SIGNATURE (the framework's): THE WHOLE ROAD: the road comes alive under the diver, every groove at once along its
//    length, for thirty strides across, but for one (blunt 10-15, a stun of 45): find the quiet groove. Enraged, a
//    second time with another groove quiet. At her last stand the coils go out from her too.
//    She fights to the end (provoked as she comes; the framework will not let her leave once provoked).
//  HER DISHES (PitLeviathanDishes.cs): road-mother roast (a round of her tail roasted on the bone, her gold scales left on
//    to crackle; cooked, a stove too) and for a day its eater enjoys whatever they do more (JoyGainFactor +0.3);
//    road-mother tartare (her dark flesh chopped raw with a yolk, served in one of her own scales; raw) and for a day
//    animals take to its eater (TameAnimalChance +0.15).
//  SLAIN: one of her scales, the size of a door (OS_PitRoadMotherScale), and what the hunters lost to her: silver 20-40,
//    gold 4-8 (off her scales), steel 8-14 (their hooks and chains).
//
// ErrorOnce 81241595 (the kill, in FishSwim.cs), 81241596 (taken, in PitSalvage), 81241597 (the pass); 81241598 her
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class RoadMother : PitLeviathan
    {
        public override string Key { get { return "RoadMother"; } }
        public override string Biome { get { return "Leviathan"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Road-Mother"; } }
        public override string BroodCall { get { return "hums down the length of her road, and the things that follow the leviathans come along it to her"; } }

        public const string FishDef = "Fish_Pit_RoadMother", ScaleDef = "OS_PitRoadMotherScale", KinFish = "Fish_Pit_Leviathan";
        public const float OmenBuild = 6f, Drift = 0.01f, TakeBuild = 1f, KinBuild = 2f;
        public const float Reach = 36f, PassFar = 18f, PassHalf = 2.4f, PassOver = 12f;
        public const float CoilReach = 10f, CoilFrom = 2.5f, CoilTo = 15f, CoilR = 1.5f;
        public const float ScaleReach = 24f, ScaleIn = 1.5f, ScaleLen = 20f, ScaleHalf = 0.7f, ScaleSpread = 36f;
        public const float WakeOut = 13f, WakeStep = 3.2f, WakeLen = 26f, WakeHalf = 1.4f;
        public const float RoadSpan = 15f, RoadStep = 2.5f, RoadLen = 30f, RoadHalf = 1.1f;
        public const int MoveGap = 500, MoveGapEnraged = 340, PassWarn = 110;
        public const int CoilWarn = 90, CoilEach = 9, CoilSteps = 13;
        public const int ScaleWarn = 90, ScaleWaves = 3, ScaleEach = 40, ScaleRays = 7;
        public const int WakeWarn = 100, WakeEach = 30;
        public const int RoadWarn = 150, RoadAgain = 90;
        const int MovePass = 1;
        static readonly Color Gold = new Color(1f, 0.8f, 0.25f), Black = new Color(0.25f, 0.22f, 0.2f), Lamp = new Color(1f, 0.92f, 0.55f);

        static bool OnTheRoad(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Leviathan";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("RoadMother");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Gold, 3f);
        }

        // From CompPitSalvage: the hunters' things taken, or her shed scales.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!OnTheRoad(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName.EndsWith("Lit", StringComparison.Ordinal)) defName = defName.Substring(0, defName.Length - 3);
            if (defName != "ShedScale" && defName != "ChainedHook" && defName != "HuntersBlind" && defName != "Gastroliths") return;
            Add(map, at, TakeBuild, "*the road hums*");
        }

        // From FishPawn.Kill: one of her serpents, killed.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!OnTheRoad(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*two lamps, far off*");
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
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the road hums*", Gold, 2.5f);
                Messages.Message("The grooves worn in the floor of the leviathan's road have begun to hum, all of them at once, a note too low to hear so much as feel, and the bones beside the road are rattling in their heaps. Far off down the road, both ways at once, there are two lamps. Something is coming along it that is longer than the road is.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Road-Mother comes again" : "The Road-Mother",
                    (r.scarred
                        ? "It is the Road-Mother again, come along her road, the scales your divers broke grown back gold. Her lamps are on you before the rest of her has come round the bend.\n\n"
                        : "Along the road, out of the dark, come two lamps, and behind them a head like a ship's prow, and behind that more of her, and more, black ridged with gold, scales the size of doors worn smooth as paving underneath, a mane of gold fins down her back like a banner, and the end of her is not in sight. She is the oldest of the serpents that pass along the road, and the one that wore it. The hunters came down here for her. Divers will call her the Road-Mother.\n\n")
                    + "Keep away from her and she comes along the road at you, straight, and is at the far end: get off the road's line.\n\n"
                    + "Near, she coils, and the coils go out from her in a spiral: turn with it, not across it. Further, her loose scales fly in fans, wave after wave, each turned from the last: step into the gap, and again. Far off, her wake closes on you from both sides, wall after wall: the middle is safe, until it is not. And sometimes the whole road comes alive under you, every groove at once, but for one: find it.\n\n"
                    + "She has not come to be driven off. She fights to the end.",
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

        // her road's line on this map: the way she faces, or towards the diver
        static Vector3 Line(Pawn p, Vector3 to)
        {
            Vector3 d = to - p.DrawPos; d.y = 0f;
            if (d.sqrMagnitude < 0.01f) d = p.Rotation.FacingCell.ToVector3();
            return d.normalized;
        }

        // THE WHOLE ROAD: every groove along the road's line for thirty strides across, but for one; enraged, again
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            Vector3 u = Line(p, c);
            int last = WholeRoad(m, p, c, u, RoadWarn);
            if (phase >= 2) last = Mathf.Max(last, WholeRoad(m, p, c, u, last + RoadAgain));
            if (phase >= 3) last = Mathf.Max(last, Coils(m, p, RoadWarn + 20, 3));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the whole road*", Gold, 3.5f);
        }

        static int WholeRoad(PitLeviathanMap m, Pawn p, Vector3 c, Vector3 u, int warn)
        {
            Vector3 v = new Vector3(u.z, 0f, -u.x);
            int n = Mathf.RoundToInt(RoadSpan * 2f / RoadStep) + 1;
            int quiet = Rand.Range(2, n - 2);
            for (int k = 0; k < n; k++)
            {
                if (k == quiet) continue;
                Vector3 mid = c + v * (-RoadSpan + k * RoadStep);
                m.Blow(PitLeviathanMark.Lane, p, mid - u * RoadLen / 2f, mid + u * RoadLen / 2f, RoadHalf, 0f, warn, DamageDefOf.Blunt, 10, 15, 45, 0f, k % 2 == 0 ? Gold : Black, null);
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
                    Messages.Message("The Road-Mother has gone on along her road, out of sight round the bend, and the rest of her went past for a long time after. The grooves have stopped humming. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MovePass)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Road-Mother's pass: " + e, 81241597); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > PassFar && Rand.Chance(0.5f)) StartPass(map, r, target);
            else if (dist <= CoilReach && Rand.Chance(0.6f)) StartCoils(map, r);
            else if (dist <= ScaleReach) StartScales(map, r, target);
            else StartWake(map, r, target);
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

        // the pass: a long lane from her through the diver and on, and she is at the far end
        void StartPass(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, PassWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 u = Line(p, target.DrawPos);
            Vector3 end = target.DrawPos + u * PassOver; end.y = 0f;
            IntVec3 to = IntVec3.Invalid;
            for (float back = 0f; back < PassOver && !to.IsValid; back += 1f)
            {
                IntVec3 q = (end - u * back).ToIntVec3();
                if (q.InBounds(map) && q.Standable(map)) to = q;
            }
            if (!to.IsValid) { StartScales(map, r, target); return; }
            Vector3 stop = to.ToVector3Shifted(); stop.y = 0f;
            m.Blow(PitLeviathanMark.Lane, p, me + u * 1.5f, stop, PassHalf, 0f, warn, DamageDefOf.Blunt, 12, 18, 40, 0f, Gold, null);
            r.move = MovePass; r.moveA = stop; r.moveFire = Find.TickManager.TicksGame + warn;
            Face(p, target.DrawPos);
            Hold(p, warn + 20);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*along the road*", Gold, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + 40;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*two lamps*", Lamp, 3f);
        }

        // the coils: arms of a spiral going out from her, one place after another; returns the last tick
        static int Coils(PitLeviathanMap m, Pawn p, int warn, int arms)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            float a0 = Rand.Range(0f, 360f);
            int last = warn;
            for (int arm = 0; arm < arms; arm++)
                for (int k = 0; k < CoilSteps; k++)
                {
                    float t = k / (float)(CoilSteps - 1);
                    float rad = CoilFrom + (CoilTo - CoilFrom) * t;
                    Vector3 at = me + Vector3Utility.FromAngleFlat(a0 + arm * 360f / arms + k * 32f) * rad;
                    int when = warn + k * CoilEach;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, CoilR, 0f, when, DamageDefOf.Blunt, 6, 10, 30, 0f, k % 2 == 0 ? Gold : Black, null);
                    last = Mathf.Max(last, when);
                }
            return last;
        }

        void StartCoils(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, CoilWarn);
            int last = Coils(map.GetComponent<PitLeviathanMap>(), p, warn, Enraged(r) ? 3 : 2);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*she coils*", Gold, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the scales: fans of loose scales at the diver, each wave turned half a gap
        void StartScales(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, ScaleWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            float aim = Line(p, target.DrawPos).AngleFlat();
            float gap = ScaleSpread * 2f / (ScaleRays - 1);
            int waves = Enraged(r) ? ScaleWaves + 1 : ScaleWaves, last = warn;
            for (int w = 0; w < waves; w++)
            {
                int when = warn + w * ScaleEach;
                for (int k = 0; k < ScaleRays; k++)
                {
                    float a = aim - ScaleSpread + k * gap + (w % 2 == 1 ? gap / 2f : 0f);
                    Vector3 u = Vector3Utility.FromAngleFlat(a);
                    m.Blow(PitLeviathanMark.Lane, p, me + u * ScaleIn, me + u * ScaleLen, ScaleHalf, 0f, when, DamageDefOf.Cut, 6, 10, 20, 0f, w % 2 == 0 ? Gold : Black, null);
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*her scales fly*", Gold, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the wake: walls closing on the diver from both sides; enraged, the middle last
        void StartWake(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, WakeWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 u = Line(p, c), v = new Vector3(u.z, 0f, -u.x);
            int steps = Mathf.FloorToInt((WakeOut - WakeStep * 0.5f) / WakeStep) + 1, last = warn;
            for (int k = 0; k < steps; k++)
            {
                float off = WakeOut - k * WakeStep;
                int when = warn + k * WakeEach;
                foreach (int sd in new[] { -1, 1 })
                {
                    Vector3 mid = c + v * (sd * off);
                    m.Blow(PitLeviathanMark.Lane, p, mid - u * WakeLen / 2f, mid + u * WakeLen / 2f, WakeHalf, 0f, when, DamageDefOf.Blunt, 5, 9, 35, 0f, sd > 0 ? Gold : Black, null);
                }
                last = when;
            }
            if (Enraged(r))
            {
                last += WakeEach;
                m.Blow(PitLeviathanMark.Lane, p, c - u * WakeLen / 2f, c + u * WakeLen / 2f, WakeHalf, 0f, last, DamageDefOf.Blunt, 5, 9, 35, 0f, Lamp, null);
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*her wake*", Gold, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing sc = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(ScaleDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                sc = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (sc == null || !GenPlace.TryPlaceThing(sc, at, map, ThingPlaceMode.Near)) sc = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Silver", Rand.RangeInclusive(20, 40));
                Drop(map, at, "Gold", Rand.RangeInclusive(4, 8));
                Drop(map, at, "Steel", Rand.RangeInclusive(8, 14));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the road is quiet*", Gold, 3f);
            Find.LetterStack.ReceiveLetter("The Road-Mother is dead",
                "She lies along her road, and her lamps have gone out, and the grooves she wore in the floor have stopped humming. It will take a long time to walk from her head to her tail. Nothing has passed along the road since.\n\n"
                + "Where she lay down, the hunters' things she had carried off on her over the years came loose: their hooks and their chains, coins out of their pockets, and gold worn off the ridges of her scales."
                + (sc != null ? " Your divers have prised off one of her scales, the size of a door, black and ridged with gold." : "")
                + "\n\nHer tail roasts on the bone with the scales left on to crackle; her dark flesh is good raw, chopped with a yolk.",
                LetterDefOf.PositiveEvent, sc != null ? new LookTargets(sc) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
