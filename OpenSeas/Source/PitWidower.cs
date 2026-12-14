// THE WIDOWER (Design/PitLeviathans.md, the twenty-eighth natural leviathan; the sponge cathedral's, 14 Dec). A basket
// shrimp the size of a cart, pale and glassy so its slow pink heart shows through it, with long white feelers and two
// great black eyes on stalks. The basket shrimp of the cathedral live in the glass sponges two by two, let in small and
// too big to leave once grown, together inside for life. This one's sponge was the greatest in the cathedral; its mate
// is dead, and the sponge broke when it pushed its way out, and the broken lattice of glass has grown into its shell
// and hangs off its back like a veil. It walks up and down the nave. Divers call it the Widower.
//
//  WHY IT COMES: by itself while divers are in the cathedral (Drift every check), sooner when they break what was its
//    home's (a fallen sponge, the glass rope sponges, the coins out of the shell rosettes on the crossing, +TakeBuild;
//    PitSalvage), and soonest when they kill a basket shrimp, which live in pairs as it did (+KinBuild; FishSwim.cs).
//    At OmenBuild (two less once it has been driven off), the omen: the hum of the sponges stops, every pair of basket
//    shrimp in them goes still, and far down the nave something pale is walking up it with a veil trailing.
//  THE TAIL-FLIP (how it moves): a diver within FlipNear and it flicks its tail and shoots backwards, FlipLen straight
//    away from them, down a lane its veil cuts (cut 6-10) and onto a landing (blunt 8-13, a stun of 35), and it is where
//    it landed. A diver further than FlipFar and it flips at them instead, down the lane and onto them. It keeps its
//    distance and shoots its needles from it.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE LATTICE: a diver within LatReach, three times in five: the lattice of its old home drawn round them in glass,
//      LatLanes long lanes side by side with the diver in the square between, then LatLanes more square across them
//      (cut 6-10, a stun of 25). Stand in a square. Enraged, the whole lattice again half a square over: move half a
//      square.
//    - THE NEEDLES: a diver further off: it shakes its veil and the glass needles fly out of it every way, NeedleSpokes
//      spokes, then as many between them (cut 5-9, a stun of 20). Stand between two spokes, then step into one spent.
//      Enraged, the first spokes again after.
//  SIGNATURE (the framework's): THE BASKET CLOSES: the walls of a glass basket close in on the diver, ring inside ring,
//    SigRings of them, each SigGap after the last, and last the middle (cut 7-12, a stun of 30): step out through the
//    ring that has just closed, before the next. Enraged, the basket opens again after, ring outside ring from the
//    middle: step in through the ring just spent. At its last stand the lattice is laid over it as well.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): widower amaebi (its tail peeled cold, in pairs over rice with its roe; raw) makes
//    its eater warm to everybody for a day (SocialImpact +0.2); fried widower heads (shell and all, dusted and fried
//    crisp as glass; cooked, a stove too) and blades glance off them for a day (ArmorRating_Sharp +0.1).
//  SLAIN: its veil (OS_PitWidowerVeil, the broken glass basket with the two little cast shells inside, on a stand), and
//    what was in the basket with it: silver 20-40, gold 3-6 (a ring among it), glass spicules 10-20.
//
// ErrorOnce 81241549 (the kill, in FishSwim.cs), 81241550 (taken, in PitSalvage), 81241551 (the flip); 81241552 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Widower : PitLeviathan
    {
        public override string Key { get { return "Widower"; } }
        public override string Biome { get { return "Sponges"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Widower"; } }
        public override string BroodCall { get { return "rattles the glass veil on its back, and the things of the sponge cathedral come out from between the pillars to it"; } }

        public const string FishDef = "Fish_Pit_Widower", VeilDef = "OS_PitWidowerVeil", KinFish = "Fish_Pit_BasketShrimp";
        public const float OmenBuild = 6f, Drift = 0.01f, TakeBuild = 1f, KinBuild = 2f;
        public const float Reach = 34f, FlipNear = 5f, FlipFar = 18f, FlipLen = 11f, FlipHalf = 1.1f, LandR = 2.2f;
        public const float LatReach = 13f, LatStep = 3f, LatLen = 9f, LatHalf = 0.7f;
        public const float NeedleLen = 14f, NeedleHalf = 0.55f;
        public const int MoveGap = 520, MoveGapEnraged = 350, FlipWarn = 90;
        public const int LatLanes = 4, LatWarn = 110, LatEach = 55;
        public const int NeedleSpokes = 12, NeedleWarn = 100, NeedleEach = 50;
        public const int SigRings = 5, SigWarn = 140, SigGap = 45;
        public const float SigOuter = 11f, SigBand = 1.6f, SigStep = 2.1f;
        const int MoveFlip = 1;
        static readonly Color Glass = new Color(0.85f, 0.95f, 0.92f), Heart = new Color(1f, 0.62f, 0.72f), Veil = new Color(0.7f, 0.85f, 0.95f);

        static bool InTheCathedral(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Sponges";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Widower");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Glass, 3f);
        }

        // From CompPitSalvage: what was its home's, broken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheCathedral(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "FallenSponge" && defName != "GlassRopeSponges" && defName != "ShellRose") return;
            Add(map, at, TakeBuild, "*the hum falters*");
        }

        // From FishPawn.Kill: one of a pair, killed.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheCathedral(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*something pale turns in the nave*");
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
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the hum stops*", Glass, 2.5f);
                Messages.Message("In the sponge cathedral the hum has stopped. The water still moves through the glass sponges, but they make no sound, and in every one of them the pair of little basket shrimp inside has gone still, pressed together. Far down the nave, where the pillars run into the dark, something pale is walking up it, slowly, with a veil trailing behind.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Widower comes up the nave again" : "The Widower",
                    (r.scarred
                        ? "It is the Widower again, walking up the nave with its veil of broken glass trailing, the shell your divers cracked grown over pale and new. It has nothing left in the cathedral but the cathedral. It has come to keep it.\n\n"
                        : "Up the nave of the sponge cathedral comes a basket shrimp the size of a cart: pale and glassy, so its slow pink heart shows through it, with long white feelers trailing behind and two great black eyes on stalks. The basket shrimp here live in the sponges two by two, for life. This one's sponge was the greatest in the cathedral, and its mate is dead, and the broken lattice of glass it pushed its way out through has grown into its shell and hangs off its back like a veil. Divers will call it the Widower.\n\n")
                    + "It will not let you near it: come close and it flicks its tail and shoots backwards, its veil cutting the water down its path; go far and it flips at you. Get off its line.\n\n"
                    + "Near, it draws the lattice of its old home round you in glass, long lanes and then lanes across them: stand in a square. Far off, it shakes its veil and the needles fly out of it every way: stand between two, then step into one spent. And sometimes the walls of a glass basket close in round you, ring inside ring: step out through the ring that has just closed, before the next.\n\n"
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

        // THE BASKET CLOSES: rings closing in on the diver, then the middle; enraged, opening out again
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            int last = SigWarn;
            for (int k = 0; k < SigRings; k++)
            {
                float outer = SigOuter - k * SigStep;
                last = SigWarn + k * SigGap;
                m.Blow(PitLeviathanMark.Ring, p, c, c, outer, Mathf.Max(0.3f, outer - SigBand), last, DamageDefOf.Cut, 7, 12, 30, 0f, k % 2 == 0 ? Glass : Veil, null);
            }
            last += SigGap;
            m.Blow(PitLeviathanMark.Disc, p, c, c, SigOuter - SigRings * SigStep + 0.4f, 0f, last, DamageDefOf.Cut, 7, 12, 30, 0f, Heart, null);
            if (phase >= 2)
            {
                int open = last + 80;
                for (int k = 0; k < SigRings; k++)
                {
                    float outer = SigOuter - (SigRings - 1 - k) * SigStep;
                    last = open + k * SigGap;
                    m.Blow(PitLeviathanMark.Ring, p, c, c, outer, Mathf.Max(0.3f, outer - SigBand), last, DamageDefOf.Cut, 7, 12, 30, 0f, k % 2 == 0 ? Veil : Glass, null);
                }
            }
            if (phase >= 3) last = Mathf.Max(last, Lattice(m, p, c, RandomAxis(), SigWarn + SigGap, true));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the basket closes*", Glass, 3.5f);
        }

        static Vector3 RandomAxis()
        {
            return Vector3Utility.FromAngleFlat(Rand.Range(0f, 90f));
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
                    Messages.Message("The Widower has gone back down the nave into the dark, its veil trailing, and after a while the sponges have begun to hum again. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveFlip)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Land(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Widower's tail-flip: " + e, 81241551); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist <= FlipNear) StartFlip(map, r, target, true);
            else if (dist > FlipFar) StartFlip(map, r, target, false);
            else if (dist <= LatReach && Rand.Chance(0.6f)) StartLattice(map, r, target);
            else StartNeedles(map, r, target);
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

        // the tail-flip: backwards away from a diver too near, or at one too far, down a lane, and it is where it landed
        void StartFlip(Map map, PitLeviathanRecord r, Pawn target, bool away)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float dist = dir.magnitude;
            Vector3 u = dist < 0.1f ? Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) : dir / dist;
            if (away) u = -u;
            float len = away ? FlipLen : Mathf.Min(FlipLen + 4f, dist);
            IntVec3 to = IntVec3.Invalid;
            for (float l = len; l > 2f && !to.IsValid; l -= 1f)
            {
                IntVec3 c = (me + u * l).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) { to = c; len = l; }
            }
            if (!to.IsValid) { StartNeedles(map, r, target); return; }
            Vector3 end = to.ToVector3Shifted(); end.y = 0f;
            int warn = Warn(r, FlipWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Lane, p, me, end, FlipHalf, 0f, warn, DamageDefOf.Cut, 6, 10, 20, 0f, Veil, null);
            m.Blow(PitLeviathanMark.Disc, p, end, end, LandR, 0f, warn + 10, DamageDefOf.Blunt, 8, 13, 35, 0f, Glass, null);
            r.move = MoveFlip; r.moveA = end; r.moveFire = Find.TickManager.TicksGame + warn + 10;
            Face(p, away ? me - u : end);
            Hold(p, warn + 10);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, away ? "*it flicks its tail*" : "*it flips at you*", Veil, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + 10;
        }

        static void Land(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 6; k++) MoteMaker.ThrowText(p.DrawPos + Vector3Utility.FromAngleFlat(k * 60f) * 1.8f, map, "'", Glass, 1.5f);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*SNAP*", Veil, 3f);
        }

        // the lattice: LatLanes lanes along u with c in a square between, then as many square across; returns the last tick
        static int Lattice(PitLeviathanMap m, Pawn p, Vector3 c, Vector3 u, int warn, bool shift)
        {
            Vector3 v = new Vector3(u.z, 0f, -u.x);
            int last = warn;
            for (int set = 0; set < (shift ? 2 : 1); set++)
            {
                float off = set == 0 ? 0f : LatStep / 2f;
                for (int axis = 0; axis < 2; axis++)
                {
                    Vector3 along = axis == 0 ? u : v, across = axis == 0 ? v : u;
                    int when = warn + (set * 2 + axis) * LatEach;
                    for (int k = 0; k < LatLanes; k++)
                    {
                        Vector3 mid = c + across * ((k - (LatLanes - 1) / 2f) * LatStep + off);
                        m.Blow(PitLeviathanMark.Lane, p, mid - along * LatLen, mid + along * LatLen, LatHalf, 0f, when, DamageDefOf.Cut, 6, 10, 25, 0f, axis == 0 ? Glass : Veil, null);
                    }
                    last = Mathf.Max(last, when);
                }
            }
            return last;
        }

        void StartLattice(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, LatWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 u = c - p.DrawPos; u.y = 0f;
            u = u.sqrMagnitude < 0.01f ? new Vector3(0f, 0f, 1f) : u.normalized;
            int last = Lattice(m, p, c, u, warn, Enraged(r));
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the lattice*", Glass, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the needles: spokes every way out of its veil, then as many between them
        void StartNeedles(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, NeedleWarn), each = Enraged(r) ? NeedleEach * 4 / 5 : NeedleEach;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float aim = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat();
            float step = 360f / NeedleSpokes;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int last = warn;
            for (int s = 0; s < (Enraged(r) ? 3 : 2); s++)
            {
                float turn = s == 1 ? step / 2f : 0f;
                int when = warn + s * each;
                for (int k = 0; k < NeedleSpokes; k++)
                {
                    Vector3 u = Vector3Utility.FromAngleFlat(aim + turn + k * step);
                    m.Blow(PitLeviathanMark.Lane, p, me + u * 1.6f, me + u * NeedleLen, NeedleHalf, 0f, when, DamageDefOf.Cut, 5, 9, 20, 0f, s == 1 ? Veil : Glass, null);
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the veil shakes*", Veil, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing vl = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(VeilDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                vl = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (vl == null || !GenPlace.TryPlaceThing(vl, at, map, ThingPlaceMode.Near)) vl = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Silver", Rand.RangeInclusive(20, 40));
                Drop(map, at, "Gold", Rand.RangeInclusive(3, 6));
                Drop(map, at, "OS_Spicules", Rand.RangeInclusive(10, 20));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the sponges hum*", Glass, 3f);
            Find.LetterStack.ReceiveLetter("The Widower is dead",
                "It has gone down in the nave, its feelers drawn in and folded, and its slow pink heart has stopped. All through the cathedral the sponges have begun to hum again, and in every one of them the pair of basket shrimp have come apart and gone back to their feeding.\n\n"
                + "Caught in the glass of its veil there was silver, old coins thrown into the shell rosettes for luck and swept up off the crossing, and gold, and among the gold a ring."
                + (vl != null ? " Your divers have cut the veil off its back whole, the broken basket and the shell it grew into; inside it, where they lived, are the two little cast shells of a pair of basket shrimp no bigger than a finger." : "")
                + "\n\nIts flesh is sweet and glassy. Peel the tail cold and lay it in pairs over rice; or fry the heads crisp, shell and all.",
                LetterDefOf.PositiveEvent, vl != null ? new LookTargets(vl) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
