// THE HIGH DIVER (Design/PitLeviathans.md, the forty-third natural leviathan; the drowned lido's, 14 Dec). A devil ray
// wider than the lido's top diving board is long: deep sea blue above with the black T of a lane marking down its back,
// chlorine white below, its two horn fins curled forward either side of its mouth, a whip of a tail. It leaps. It went
// off the top board of the lido the day the town went under and has been going off it ever since, and does not like to
// be watched doing it. Divers call it the High Diver.
//
//  WHY IT COMES: by itself while divers are at the lido (Drift every check), more at midday, eleven to three, when the
//    sun would have been on the water (NoonDrift); sooner when they take apart the sun loungers and the turnstiles
//    (+TakeBuild; PitSalvage), and much sooner if they take apart the diving board, its board (+BoardBuild); soonest
//    when they kill the lengths mackerel, the shoal it swims its lengths with (+KinBuild; FishSwim.cs). At OmenBuild
//    (two less once it has been driven off), the omen: the top diving board twangs, though there is nobody on it, and
//    goes on twanging; every lane rope in the pool draws taut at once; the lengths mackerel stop dead and scatter.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE DOWNSTROKE: a diver within StrokeReach, three times in five: it brings both wings down at once, and the water
//      under it is driven down and out: first a disc all round it (blunt 10-16, a stun of 40), then a ring beyond that
//      (blunt 6-10). Enraged, the disc again after the ring. Get clear of it, and then come back in under it.
//    - THE SKIP: a diver within SkipReach, three times in five: it skims across the pool like a flat stone, touching down
//      SkipTouches times in a line through the diver (discs, blunt 9-14, a stun of 30), each a beat after the last;
//      enraged, two more, zigzagging. Step out of the line, sideways.
//    - THE LENGTHS: otherwise: it swims lengths at the diver, a lane down the pool and back up the next one over, and
//      the next, sweeping across them (LengthLanes lanes, blunt 8-12, a stun of 25); enraged it turns at the end and
//      sweeps back. Cross into a lane it has just swum, against the sweep.
//  SIGNATURE (the framework's): THE HIGH DIVE: it goes up off the top board out of sight, and its shadow grows on the
//    floor round the diver (a great disc, blunt 14-22, a stun of 60) and comes down, and the splash runs out in two
//    rings, and the water it threw up comes back down in spokes all round (DiveSpokes, more at the later phases). Get
//    out from under the shadow, then stand between the spokes. At its last stand, the lengths too.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): high diver ei-hire (its wing cut in strips and dried on the lido's white
//    terraces, then grilled over charcoal till it curls, with mayonnaise and shichimi, the way it is eaten in every
//    izakaya; cooked, a stove too), and for a day its eater has a spring in their step (OS_PitHighDiverSpring: move
//    speed +0.25); high diver sashimi (the wing raw, sliced across the grain so each slice shows its fan of rays, on
//    crushed ice with ponzu and yuzu; raw), and for a day its eater has a high diver's nerve: they do not look down
//    (OS_PitHighDiverNerve: mental break threshold -0.05).
//  SLAIN: its two horn fins, curled, mounted on the end of the lido's top diving board's plank with the brass number
//    plate off the board (OS_PitHighDiverHorns), and what it had swept to the bottom of the deep end: steel 20-35 (the
//    boards' springs), cloth 20-40 (the towels), silver 40-70 (the coins dropped from the high board) and gold 3-6 (the
//    rings slipped off in the cold water).
//
// ErrorOnce 81241686 (the kill, in FishSwim.cs), 81241687 (taken, in PitSalvage), 81241688 (its moves); 81241689 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class HighDiver : PitLeviathan
    {
        public override string Key { get { return "HighDiver"; } }
        public override string Biome { get { return "Lido"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the High Diver"; } }
        public override string BroodCall { get { return "goes up off the top board, and every lane rope in the pool draws taut"; } }

        public const string FishDef = "Fish_Pit_HighDiver", HornsDef = "OS_PitHighDiverHorns", KinFish = "Fish_Pit_LengthsMackerel";
        public const float OmenBuild = 6f, Drift = 0.006f, NoonDrift = 0.012f, TakeBuild = 1f, BoardBuild = 3f, KinBuild = 0.5f;
        public const float Reach = 42f, StrokeReach = 10f, StrokeR = 5f, StrokeOut = 9f;
        public const float SkipReach = 26f, SkipR = 2.8f, SkipZig = 4f;
        public const float LaneGap = 3.2f, LaneHalf = 1.2f, LaneLen = 34f;
        public const float DiveR = 6f, Splash1 = 9f, Splash2 = 12f, SpokeHalf = 0.9f, SpokeLen = 22f;
        public const int MoveGap = 500, MoveGapEnraged = 330;
        public const int StrokeWarn = 90, StrokeLag = 30, StrokeAgain = 34;
        public const int SkipWarn = 100, SkipTouches = 3, SkipBeat = 22;
        public const int LengthWarn = 100, LengthLanes = 5, LengthBeat = 24;
        public const int SigWarn = 160, SplashLag = 20, DiveSpokes = 8, SpokeLag = 60;
        static readonly Color Back = new Color(0.15f, 0.25f, 0.5f), Belly = new Color(0.9f, 0.97f, 0.95f), Chlorine = new Color(0.55f, 0.95f, 0.8f), Rope = new Color(0.95f, 0.75f, 0.2f), Tile = new Color(0.55f, 0.8f, 0.95f);

        static bool AtTheLido(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Lido";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("HighDiver");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Tile, 3f);
        }

        // From CompPitSalvage: a sun lounger, a turnstile or the diving board taken apart.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!AtTheLido(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName == "DivingBoard") Add(map, at, BoardBuild, "*the top board twangs*");
            else if (defName == "SunLounger" || defName == "Turnstile") Add(map, at, TakeBuild, "*a lane rope draws taut*");
        }

        // From FishPawn.Kill: one of the lengths mackerel, the shoal it swims with, killed at the lido.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!AtTheLido(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*something goes up the ladder*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 11 && h < 15 ? NoonDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*twang*", Rope, 2.5f);
                Messages.Message("The top diving board at the drowned lido has twanged, though there is nobody on it, and it goes on twanging, slower and slower. Every lane rope in the pool has drawn taut at once. The lengths mackerel have stopped dead in the middle of a length and scattered. Something has gone up the ladder to the top board.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The High Diver goes off again" : "The High Diver",
                    (r.scarred
                        ? "It is the High Diver again, off the top board in a long falling arc and out over the pool at you, with your divers' marks across its white belly, angrier than before. Somebody has been at its board.\n\n"
                        : "It comes off the top board of the drowned lido in a long falling arc and does not come down; it opens out over the pool and glides at you: a devil ray wider than the board is long, deep sea blue above with the black T of a lane marking down its back, chlorine white beneath, its two horn fins curled forward either side of its mouth, a whip of a tail. It went off that board the day the town went under and has been going off it ever since. It does not like to be watched. Divers will call it the High Diver.\n\n")
                    + "Near, it brings its wings down, and the water is driven down under it and then out: get clear of it, and then come back in under it. Further off, it skims at you like a flat stone, touching down in a line through you: step out of the line, sideways. And far off, it swims lengths at you, down one lane and up the next, sweeping across: cross into a lane it has just swum.\n\n"
                    + "When it has had enough, it goes up off the top board out of sight: watch the floor for its shadow, get out from under it, and then stand between the spokes of the splash.\n\n"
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

        // THE HIGH DIVE: the shadow grows round the diver and it comes down, the splash rings, the water back down in spokes
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            m.Blow(PitLeviathanMark.Disc, p, c, c, DiveR, 0f, SigWarn, DamageDefOf.Blunt, 14, 22, 60, 0f, Back, null);
            m.Blow(PitLeviathanMark.Ring, p, c, c, Splash1, DiveR, SigWarn + SplashLag, DamageDefOf.Blunt, 6, 10, 20, 0f, Belly, null);
            m.Blow(PitLeviathanMark.Ring, p, c, c, Splash2, Splash1, SigWarn + SplashLag * 2, DamageDefOf.Blunt, 6, 10, 20, 0f, Chlorine, null);
            int spokes = DiveSpokes + 2 * Mathf.Max(0, phase - 1);
            float turn = Rand.Range(0f, 360f / spokes);
            int when = SigWarn + SpokeLag;
            for (int i = 0; i < spokes; i++)
            {
                Vector3 dir = Vector3Utility.FromAngleFlat(turn + i * 360f / spokes);
                m.Blow(PitLeviathanMark.Lane, p, c, c + dir * SpokeLen, SpokeHalf, 0f, when, DamageDefOf.Blunt, 8, 12, 25, 0f, Tile, null);
            }
            int last = when;
            if (phase >= 3 && target != null) last = Mathf.Max(last, Lengths(m, p, target.DrawPos, when + 40, false));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the high dive*", Back, 3.5f);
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
                    Messages.Message("The High Diver has gone back up the ladder to the top board, into the dark over the pool. The lane ropes have gone slack. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                if (dist <= StrokeReach && Rand.Chance(0.6f)) StartStroke(map, r);
                else if (dist <= SkipReach && Rand.Chance(0.6f)) StartSkip(map, r, target);
                else StartLengths(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the High Diver's moves: " + e, 81241688); }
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

        // the downstroke: a disc all round it, then a ring beyond; enraged, the disc again
        void StartStroke(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            int warn = Warn(r, StrokeWarn);
            m.Blow(PitLeviathanMark.Disc, p, me, me, StrokeR, 0f, warn, DamageDefOf.Blunt, 10, 16, 40, 0f, Back, null);
            m.Blow(PitLeviathanMark.Ring, p, me, me, StrokeOut, StrokeR, warn + StrokeLag, DamageDefOf.Blunt, 6, 10, 20, 0f, Chlorine, null);
            int last = warn + StrokeLag;
            if (Enraged(r))
            {
                m.Blow(PitLeviathanMark.Disc, p, me, me, StrokeR, 0f, last + StrokeAgain, DamageDefOf.Blunt, 10, 16, 40, 0f, Back, null);
                last += StrokeAgain;
            }
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*WHUMP*", Belly, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the skip: touching down in a line through the diver; enraged, two more, zigzagging
        void StartSkip(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 along = Toward(p, c);
            Vector3 across = new Vector3(along.z, 0f, -along.x);
            float d = Mathf.Max(6f, (c - me).magnitude);
            int warn = Warn(r, SkipWarn);
            int touches = SkipTouches + (Enraged(r) ? 2 : 0);
            int last = warn;
            for (int i = 0; i < touches; i++)
            {
                float f = (i + 1f) / SkipTouches;       // the third touch lands on the diver
                Vector3 at = me + along * (d * f);
                if (i >= SkipTouches) at += across * ((i % 2 == 0) ? SkipZig : -SkipZig);
                int when = warn + i * SkipBeat;
                m.Blow(PitLeviathanMark.Disc, p, at, at, SkipR, 0f, when, DamageDefOf.Blunt, 9, 14, 30, 0f, i % 2 == 0 ? Back : Chlorine, null);
                last = when;
            }
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*skip*", Tile, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the lengths: lanes swept across the diver one after another, alternating direction; back again if asked
        static int Lengths(PitLeviathanMap m, Pawn p, Vector3 to, int warn, bool back)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = to; c.y = 0f;
            Vector3 along = Toward(p, c);
            Vector3 across = new Vector3(along.z, 0f, -along.x);
            int last = warn;
            int passes = back ? 2 : 1;
            for (int pass = 0; pass < passes; pass++)
                for (int i = 0; i < LengthLanes; i++)
                {
                    int k = pass == 0 ? i : LengthLanes - 1 - i;
                    Vector3 mid = c + across * ((k - (LengthLanes - 1) / 2f) * LaneGap);
                    Vector3 a = mid - along * (LaneLen / 2f), b = mid + along * (LaneLen / 2f);
                    if (i % 2 == 1) { Vector3 t = a; a = b; b = t; }
                    int when = warn + (pass * LengthLanes + i) * LengthBeat;
                    m.Blow(PitLeviathanMark.Lane, p, a, b, LaneHalf, 0f, when, DamageDefOf.Blunt, 8, 12, 25, 0f, i % 2 == 0 ? Rope : Tile, null);
                    last = when;
                }
            return last;
        }

        void StartLengths(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int last = Lengths(m, p, target.DrawPos, Warn(r, LengthWarn), Enraged(r));
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*lengths*", Rope, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing horns = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HornsDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                horns = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (horns == null || !GenPlace.TryPlaceThing(horns, at, map, ThingPlaceMode.Near)) horns = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Steel", Rand.RangeInclusive(20, 35));
                Drop(map, at, "Cloth", Rand.RangeInclusive(20, 40));
                Drop(map, at, "Silver", Rand.RangeInclusive(40, 70));
                Drop(map, at, "Gold", Rand.RangeInclusive(3, 6));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*...*", Tile, 3f);
            Find.LetterStack.ReceiveLetter("The High Diver's last dive",
                "It comes down flat on the floor of the pool, wings out, and lies there as still as a diver at the bottom of the deep end holding their breath, and does not come up. Up above, the top board twangs once more, and is quiet. After a while the lengths mackerel come back and start swimming their lengths again, down the pool, a flash at the tiles, and back, over it.\n\n"
                + "In the deep end, where it had swept it all, was everything ever dropped off the high board: the springs off the old boards, towels, coins by the handful, and a few gold rings slipped off in the cold water."
                + (horns != null ? " Your divers have taken its two horn fins, curled as they were, and mounted them on the end of the top board's plank with the brass number plate off the board." : "")
                + "\n\nIts wing is fit for ei-hire, dried in strips and grilled till it curls; or raw, sliced across the grain on crushed ice.",
                LetterDefOf.PositiveEvent, horns != null ? new LookTargets(horns) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
