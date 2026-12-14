// THE SWALLOW (Design/PitLeviathans.md, the fifty-first natural leviathan; the upside-down sea's, 14 Dec). The sea
// swallow, the blue dragon of the open ocean, Glaucus, that floats upside down on the skin of the sea and eats the
// men o' war and the by-the-wind sailors and keeps their stings for its own: here grown as long as a lifeboat, floating
// belly-up on the bright rippling floor of the upside-down sea the way it floats belly-up under the real one, silver-
// blue and deep blue in bands, and out from its sides three pairs of great fans of finger-like cerata, each finger
// tipped with the stolen stings, spread like a swallow's wings. Its little ones, the blue dragons that drift on the
// floor, are its brood.
//
//  WHY IT COMES: by itself while divers are on the floor (Drift every check), more at noon, eleven to two, when the
//    floor is brightest (NoonDrift); sooner when divers take apart the by-the-wind sailors, the weed rafts, the pumice
//    rafts, the net floats, the trailing nets, the hung anchors, the keels, the goose barnacles, the dipped oars or the
//    hanging lines (+TakeBuild; PitSalvage); soonest when they kill a blue dragon, one of its brood (+KinBuild;
//    FishSwim.cs). At OmenBuild (two less once it has been driven off), the omen: every by-the-wind sailor on the floor
//    turns its little sail the same way at once, the bright floor goes still as glass, and a shadow the shape of a
//    swallow passes across it from one side to the other with nothing there to cast it.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE WINGS: a diver within WingReach, three times in five: it spreads the fans of cerata on one side and then the
//      other, and the stolen stings go out of them in two fans of lanes, WingLanes a side (burn 6-10, a stun of 30),
//      the left wing and then the right a beat later; enraged, a third beat with both. Stand where the wings are not.
//    - THE RIPPLES: a diver within RippleReach, three times in five: it rolls over on the bright floor and the floor
//      ripples out from it in rings, RippleRings of them a beat apart (blunt 7-11, a stun of 40); enraged, more and
//      closer. Step over each ring just after it passes.
//    - THE STOLEN STINGS: otherwise: it lets go the men o' war's tentacles it has kept, and they come down out of the
//      dark overhead onto the diver in long trailing lines of discs, StingLines of them across the diver, each falling
//      from one end to the other (burn 8-12, a stun of 40). Get out from under a line before its end reaches you.
//  SIGNATURE (the framework's): THE FLEET: the by-the-wind sailors close round the diver in rings, FleetRings of them
//    shrinking in on the diver one after another (cut 9-14, a stun of 40); from the second phase a disc of stings on
//    the diver when the last ring closes; at its last stand, the ripples after. Step out through each ring as it
//    passes in.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): sea swallow tempura (its cerata stripped of the stings, every finger battered
//    and fried crisp, fanned out on the plate like a wing; cooked, a stove too), and for a day its eater shrugs off
//    poison the way it shrugs off a man o' war's (OS_PitSwallowProof: toxic resistance +0.1); swallow somen (its blue
//    flesh cut into noodles fine as fishing line and laid in iced water; raw), and for a day its eater moves as light as
//    a swallow (OS_PitSwallowLight: moving +0.06).
//  SLAIN: its wings, the great fans of cerata, dried and spread in a frame (OS_PitSwallowWings), and what it had drifted
//    over: rope 40-70 off the trailing nets (cloth), steel 30-50 (the anchors and the oarlocks), wood 40-60 (the oars
//    and the keels) and silver 20-40 (what the drowned of the boats had in their pockets).
//
// ErrorOnce 81241755 (the kill, in FishSwim.cs), 81241756 (taken, in PitSalvage), 81241757 (its moves); 81241758 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Swallow : PitLeviathan
    {
        public override string Key { get { return "Swallow"; } }
        public override string Biome { get { return "Underside"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Swallow"; } }
        public override string BroodCall { get { return "spreads its wings on the bright floor, and the blue dragons drift in to lie under them"; } }

        public const string FishDef = "Fish_Pit_Swallow", HeadDef = "OS_PitSwallowWings", KinFish = "Fish_Pit_BlueDragon";
        public const float OmenBuild = 6f, Drift = 0.006f, NoonDrift = 0.01f, TakeBuild = 1f, KinBuild = 0.5f;
        public const float Reach = 42f, WingReach = 12f, WingLen = 16f, WingHalf = 0.9f, WingSpread = 22f;
        public const float RippleReach = 26f, RippleStep = 3.2f, RippleW = 1.3f;
        public const float StingLen = 24f, StingStep = 2.4f, StingR = 1.2f, StingGap = 4.5f;
        public const float FleetFrom = 13f, FleetStep = 3f, FleetW = 1.2f;
        public const int MoveGap = 520, MoveGapEnraged = 340;
        public const int WingWarn = 70, WingLanes = 5, WingBeat = 20;
        public const int RippleWarn = 90, RippleRings = 5, RippleRingsEnraged = 7, RippleBeat = 16, RippleBeatEnraged = 12;
        public const int StingWarn = 100, StingLines = 3, StingLinesEnraged = 5, StingBeat = 6;
        public const int SigWarn = 140, FleetRings = 4, FleetBeat = 26;
        static readonly Color Blue = new Color(0.35f, 0.55f, 1f), Silver = new Color(0.85f, 0.9f, 1f), Sting = new Color(0.75f, 0.45f, 1f), Sail = new Color(0.4f, 0.75f, 1f);

        static bool OnTheFloor(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Underside";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Swallow");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Blue, 3f);
        }

        // From CompPitSalvage: anything of the upside-down sea's taken apart.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!OnTheFloor(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName == "WindSailors" || defName == "WeedRaft" || defName == "PumiceRaft" || defName == "NetFloats" || defName == "TrailingNet" || defName == "HungAnchor"
                || defName == "Keel" || defName == "GooseBarnacles" || defName == "DippedOar" || defName == "HangingLines")
                Add(map, at, TakeBuild, "*the sails all turn*");
        }

        // From FishPawn.Kill: a blue dragon, one of its brood, killed on the floor.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!OnTheFloor(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*a shadow passes*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 11 && h < 14 ? NoonDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*a shadow*", Blue, 2.5f);
                Messages.Message("Every by-the-wind sailor on the floor of the upside-down sea has turned its little sail the same way at once, and the bright floor has gone as still as glass, and a shadow the shape of a swallow has passed across it from one side to the other with nothing there to cast it.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Swallow returns" : "The Swallow",
                    (r.scarred
                        ? "The Swallow has come back across the bright floor on its back with its wings spread, the fingers your divers broke off them grown back short and paler, and the stings in them fresh.\n\n"
                        : "The shadow came back, and this time there was something casting it: lying on its back on the bright floor of the upside-down sea the way it lies on its back under the real one, as long as a lifeboat, silver-blue and deep blue in bands, and out from its sides three pairs of great fans of blue fingers spread like a swallow's wings. It is a sea swallow, the blue dragon of the open ocean, that eats the men o' war and keeps their stings. The little blue dragons on the floor are its brood. Divers will call it the Swallow.\n\n")
                    + "Near, it spreads one wing and then the other and the stolen stings go out of them in fans: stand where the wings are not. Further off, it rolls and the floor ripples out from it in rings: step over each ring just after it passes. Far off, it lets the men o' war's tentacles it has kept fall out of the dark onto you in long lines: get out from under a line before its end reaches you.\n\n"
                    + "When it calls its fleet, the by-the-wind sailors close round you in rings: step out through each ring as it passes in.\n\n"
                    + "It has not come to be driven off. Nothing that floats here is not its.",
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

        // THE FLEET: rings shrinking in on the diver one after another; a disc of stings at the end; the ripples after
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            int last = SigWarn;
            for (int k = 0; k < FleetRings; k++)
            {
                // each ring is laid in steps from wide to narrow, a beat apart, so it closes in
                for (int s = 0; s < 4; s++)
                {
                    float rad = FleetFrom - s * FleetStep;
                    int when = SigWarn + k * FleetBeat + s * 6;
                    if (rad < 2f) break;
                    m.Blow(PitLeviathanMark.Ring, p, c, c, rad, rad - FleetW, when, DamageDefOf.Cut, 9, 14, 40, 0f, k % 2 == 0 ? Sail : Silver, null);
                    last = Mathf.Max(last, when);
                }
            }
            if (phase >= 2)
            {
                m.Blow(PitLeviathanMark.Disc, p, c, c, 2.4f, 0f, last + 14, DamageDefOf.Burn, 9, 14, 40, 0f, Sting, null);
                last += 14;
            }
            if (phase >= 3) last = Mathf.Max(last, Ripples(m, p, last + 30, RippleRingsEnraged, RippleBeatEnraged));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the fleet*", Sail, 3.5f);
        }

        // the wings: a fan of lanes from one side, then the other; enraged, both again
        void StartWings(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            float a0 = Toward(p, target.DrawPos).AngleFlat();
            int warn = Warn(r, WingWarn);
            int beats = Enraged(r) ? 3 : 2;
            int last = warn;
            for (int b = 0; b < beats; b++)
            {
                int when = warn + b * WingBeat;
                for (int side = -1; side <= 1; side += 2)
                {
                    if (b < 2 && (side < 0) != (b == 0)) continue;      // the left wing, then the right, then both
                    for (int k = 0; k < WingLanes; k++)
                    {
                        float ang = a0 + side * (6f + k * WingSpread / (WingLanes - 1) * 2f);
                        Vector3 dir = Vector3Utility.FromAngleFlat(ang);
                        m.Blow(PitLeviathanMark.Lane, p, me + dir * 1.5f, me + dir * WingLen, WingHalf, 0f, when, DamageDefOf.Burn, 6, 10, 30, 0f, side < 0 ? Blue : Sting, null);
                    }
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the wings spread*", Blue, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the ripples: rings out from it, a beat apart
        static int Ripples(PitLeviathanMap m, Pawn p, int warn, int rings, int beat)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            int last = warn;
            for (int k = 0; k < rings; k++)
            {
                float rad = 3f + k * RippleStep;
                int when = warn + k * beat;
                m.Blow(PitLeviathanMark.Ring, p, me, me, rad, rad - RippleW, when, DamageDefOf.Blunt, 7, 11, 40, 0f, k % 2 == 0 ? Silver : Blue, null);
                last = when;
            }
            return last;
        }

        void StartRipples(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            bool mad = Enraged(r);
            int last = Ripples(m, p, Warn(r, RippleWarn), mad ? RippleRingsEnraged : RippleRings, mad ? RippleBeatEnraged : RippleBeat);
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it rolls*", Silver, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the stolen stings: long lines of discs across the diver, each falling from one end to the other
        void StartStings(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            int lines = Enraged(r) ? StingLinesEnraged : StingLines;
            float a0 = Rand.Range(0f, 180f);
            int warn = Warn(r, StingWarn);
            int last = warn;
            for (int l = 0; l < lines; l++)
            {
                Vector3 along = Vector3Utility.FromAngleFlat(a0 + l * 180f / lines);
                Vector3 across = new Vector3(along.z, 0f, -along.x);
                Vector3 o = c + across * ((l - (lines - 1) * 0.5f) * StingGap * 0.5f);
                int steps = Mathf.RoundToInt(StingLen / StingStep);
                for (int k = 0; k <= steps; k++)
                {
                    Vector3 at = o - along * (StingLen * 0.5f) + along * (k * StingStep);
                    int when = warn + l * 10 + k * StingBeat;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, StingR, 0f, when, DamageDefOf.Burn, 8, 12, 40, 0f, Sting, null);
                    last = Mathf.Max(last, when);
                }
            }
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the stolen stings*", Sting, 3f);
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
                Drop(map, at, "Cloth", Rand.RangeInclusive(40, 70));
                Drop(map, at, "Steel", Rand.RangeInclusive(30, 50));
                Drop(map, at, "WoodLog", Rand.RangeInclusive(40, 60));
                Drop(map, at, "Silver", Rand.RangeInclusive(20, 40));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the floor ripples, once*", Blue, 3f);
            Find.LetterStack.ReceiveLetter("The Swallow is still",
                "It lies on its back on the bright floor with its wings folded, and the floor ripples out from it once, and goes still, and the by-the-wind sailors turn their sails back every which way. The little blue dragons drift in and lie under its folded wings.\n\n"
                + "Under where it drifted was what had come down with the boats it drifted over: the rope of the trailing nets, the anchors and the oarlocks, the oars and the keels, the silver out of the drowned men's pockets."
                + (head != null ? " Your divers have spread its wings and dried them in a frame." : "")
                + "\n\nStrip the stings off its fingers and fry them and no poison will touch you; cut it into noodles and you will move as light as a swallow.",
                LetterDefOf.PositiveEvent, head != null ? new LookTargets(head) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
                    Messages.Message("The Swallow has folded its wings and drifted off across the bright floor, and the shadow of it has gone. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                if (dist <= WingReach && Rand.Chance(0.6f)) StartWings(map, r, target);
                else if (dist <= RippleReach && Rand.Chance(0.6f)) StartRipples(map, r, target);
                else StartStings(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Swallow's moves: " + e, 81241757); }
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
