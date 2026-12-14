// OLD FOURLEGS (Design/PitLeviathans.md, the twenty-seventh natural leviathan; the brine lake's, 14 Dec). A coelacanth
// the size of a boat: steel-blue flecked with white, armoured in heavy old scales, a three-lobed tail, a great eye that
// shines back green-gold, and under it four fleshy lobed fins it walks on like legs. It has lain in the brine lake, which
// keeps whatever lies in it, since before there were fish with jaws worth the name, and the lake's salt has grown on its
// head and down its back like a crown. The lake's coelacanths are its kind. Divers call it Old Fourlegs.
//
//  WHY IT COMES: it comes by itself while divers are at the brine lake (Drift every check), sooner when they take what
//    the lake has kept (a pickled seal, the picklers' crocks, the salt rakings, a salt pillar, +TakeBuild), and soonest
//    when they kill its kind (a coelacanth, +KinBuild; FishSwim.cs). At OmenBuild (two less once it has been driven
//    off), the omen: the mirror of the lake shivers with nothing touching it, the brine shrimp sink, the goblin sharks go
//    off into the dark, and something heavy walks on the floor under the brine.
//  THE WALK (how it moves): a diver within WalkReach, or one more than WalkFar off: it rears up on its four fins and
//    walks at them, WalkSteps footfalls toward them, left and right, one after another (blunt 8-13, a stun of 35), and it
//    is where the last foot fell. Step off its line, or between its feet.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE BRINE SPEW: a diver within SpewReach, three times in five: it gulps the lake and spews it, three lanes fanned
//      at the diver, then four more in the gaps between and outside them (burn 6-10, a stun of 20, and the brine pickles:
//      toxic buildup +BrinePickle). Enraged, the first three again. Stand in a gap, then step into the lane just spent.
//    - THE SALT CRUST: a diver further off: salt crystals grow up out of the floor round them in a lattice, a cross of
//      five first (the middle and the corners), then the four between (cut 7-11, a stun of 30). Enraged, a ring of eight
//      further out after. Stand on an edge, then a corner.
//  SIGNATURE (the framework's): THE LAKE TURNS OVER: long waves of brine roll across the diver side by side, SigLanes of
//    them, every other one first and the rest SigGap after (burn 7-12, a stun of 30, and the brine pickles): stand in a
//    wave that has not broken, then step into the one that just has. Enraged, it turns over twice, the second time
//    square across the first; at its last stand the salt grows up under them as it does.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): fourlegs rollmops (its fillets cured in its own lake's brine and rolled round
//    onion on picks; raw) keep their eater for a day as the lake keeps what lies in it (hunger rate x0.6); potted
//    fourlegs (a side cooked slowly in its own oil and sealed in a pickler's crock under it, spread on dark bread;
//    cooked, a stove too) puts four feet under them for a day (Moving +0.12).
//  SLAIN: the salt crown off its head (OS_PitFourlegsCrown, a shell of its scaled hide grown with tall salt crystals, on a
//    block), and what the lake had kept in it: silver 25-50, jade 6-12.
//
// ErrorOnce 81241540 (the kill, in FishSwim.cs), 81241541 (taken, in PitSalvage), 81241542 (the walk); 81241543 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Fourlegs : PitLeviathan
    {
        public override string Key { get { return "Fourlegs"; } }
        public override string Biome { get { return "BrineLake"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "Old Fourlegs"; } }
        public override string BroodCall { get { return "slaps the floor with its four lobed fins, and the things of the brine lake come up out of the dark water to it"; } }

        public const string FishDef = "Fish_Pit_OldFourlegs", CrownDef = "OS_PitFourlegsCrown", KinFish = "Fish_Pit_Coelacanth";
        public const float OmenBuild = 6f, Drift = 0.01f, TakeBuild = 1f, KinBuild = 2f, BrinePickle = 0.05f;
        public const float Reach = 34f, WalkReach = 4.5f, WalkFar = 17f, WalkLen = 14f, FootR = 2f, FootSide = 1.3f;
        public const float SpewReach = 13f, SpewLen = 11f, SpewHalf = 0.9f;
        public const float CrustStep = 3f, CrustR = 1.4f, CrustOuter = 6.2f;
        public const int MoveGap = 540, MoveGapEnraged = 360, WalkWarn = 100, WalkSteps = 3, WalkEach = 35;
        public const int SpewWarn = 100, SpewEach = 50;
        public const int CrustWarn = 110, CrustEach = 50;
        public const int SigLanes = 7, SigWarn = 140, SigGap = 70;
        public const float SigHalf = 1f, SigLen = 11f;
        const int MoveWalk = 1;
        static readonly Color Steel = new Color(0.55f, 0.7f, 0.9f), Salt = new Color(0.95f, 0.96f, 0.94f), Brine = new Color(0.75f, 0.88f, 0.95f), Gleam = new Color(0.7f, 0.95f, 0.5f);

        static bool AtTheLake(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "BrineLake";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Fourlegs");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Brine, 3f);
        }

        // From CompPitSalvage: what the lake kept, taken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!AtTheLake(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "PickledSeal" && defName != "PickleCrocks" && defName != "PickleCrocksLit" && defName != "SaltRakings" && defName != "SaltRakingsLit" && defName != "SaltPillar") return;
            Add(map, at, TakeBuild, "*the brine shivers*");
        }

        // From FishPawn.Kill: its kind, killed.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!AtTheLake(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*something walks under the brine*");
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
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the mirror shivers*", Brine, 2.5f);
                Messages.Message("Out on the brine lake the mirror of its surface has begun to shiver, though nothing is touching it. The brine shrimp have sunk out of sight, the goblin sharks have gone off into the dark, and on the floor under the brine, far out, something heavy is walking: slowly, four steps and a pause, four steps and a pause, coming to the shore.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "Old Fourlegs walks again" : "Old Fourlegs",
                    (r.scarred
                        ? "It is Old Fourlegs again, walking up out of the brine, the salt on its head new-grown over the places your divers broke it. The lake kept it, as the lake keeps everything. It has come to finish it.\n\n"
                        : "Out of the brine lake, walking, comes a coelacanth the size of a boat: steel-blue flecked with white, armoured in old heavy scales, a crust of the lake's salt grown on its head like a crown, and under it four fleshy lobed fins that it walks on like legs. It has lain in the brine since before there were fish with jaws worth the name, and the brine has kept it. It did not want to be woken. Divers will call it Old Fourlegs.\n\n")
                    + "It rears up on its four fins and walks at you, a foot at a time, left and right: step off its line, or between its feet.\n\n"
                    + "Near, it gulps the lake and spews it in fans: stand in a gap, then step into the lane just spent. Far off, salt grows up out of the floor round you in a lattice, the middle and the corners first and then the edges: stand on an edge, then a corner. And sometimes the whole lake turns over, and long waves of brine roll across you side by side, every other one and then the rest: stand in a wave that has not broken, then step into the one that just has. The brine pickles what it touches.\n\n"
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

        // the brine pickles what it touches
        static void Pickle(Pawn hit)
        {
            if (hit == null || hit.Dead || hit.health == null || HediffDefOf.ToxicBuildup == null) return;
            HealthUtility.AdjustSeverity(hit, HediffDefOf.ToxicBuildup, BrinePickle);
        }

        // THE LAKE TURNS OVER: long waves of brine side by side across the diver, every other one, then the rest
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target != null ? target.DrawPos : me; c.y = 0f;
            Vector3 u = c - me; u.y = 0f;
            u = u.sqrMagnitude < 0.01f ? new Vector3(0f, 0f, 1f) : u.normalized;
            int last = Waves(m, p, c, u, SigWarn);
            if (phase >= 2) last = Mathf.Max(last, Waves(m, p, c, new Vector3(u.z, 0f, -u.x), last + 80));
            if (phase >= 3) last = Mathf.Max(last, Crust(m, p, c, SigWarn + SigGap, true));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the lake turns over*", Brine, 3.5f);
        }

        // SigLanes waves side by side, square across u, centred on c; every other one at warn, the rest SigGap after
        static int Waves(PitLeviathanMap m, Pawn p, Vector3 c, Vector3 u, int warn)
        {
            Vector3 v = new Vector3(u.z, 0f, -u.x);
            int last = warn;
            for (int k = 0; k < SigLanes; k++)
            {
                Vector3 mid = c + u * ((k - (SigLanes - 1) / 2f) * SigHalf * 2f);
                int when = warn + (k % 2 == 0 ? 0 : SigGap);
                m.Blow(PitLeviathanMark.Lane, p, mid - v * SigLen, mid + v * SigLen, SigHalf, 0f, when, DamageDefOf.Burn, 7, 12, 30, 0f, k % 2 == 0 ? Brine : Steel, Pickle);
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
                    Messages.Message("Old Fourlegs has walked back down into the brine lake, four steps and a pause, until the mirror closed over the salt on its head. The brine shrimp are coming up again. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveWalk)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Fourlegs' walk: " + e, 81241542); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist <= WalkReach || dist > WalkFar) StartWalk(map, r, target);
            else if (dist <= SpewReach && Rand.Chance(0.6f)) StartSpew(map, r, target);
            else StartCrust(map, r, target);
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

        // the walk: footfalls toward the diver, left and right, and it is where the last one fell
        void StartWalk(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float dist = dir.magnitude;
            Vector3 u = dist < 0.1f ? new Vector3(0f, 0f, 1f) : dir / dist;
            Vector3 side = new Vector3(u.z, 0f, -u.x);
            float len = Mathf.Min(WalkLen, dist + 2f);
            IntVec3 to = IntVec3.Invalid;
            for (float l = len; l > 2f && !to.IsValid; l -= 1f)
            {
                IntVec3 c = (me + u * l).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) { to = c; len = l; }
            }
            if (!to.IsValid) { StartSpew(map, r, target); return; }
            Vector3 end = to.ToVector3Shifted(); end.y = 0f;
            int warn = Warn(r, WalkWarn), each = Enraged(r) ? WalkEach * 4 / 5 : WalkEach, last = warn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int k = 1; k <= WalkSteps; k++)
            {
                Vector3 at = k == WalkSteps ? end : me + u * (len * k / WalkSteps) + side * (k % 2 == 0 ? FootSide : -FootSide);
                last = warn + (k - 1) * each;
                m.Blow(PitLeviathanMark.Disc, p, at, at, FootR, 0f, last, DamageDefOf.Blunt, 8, 13, 35, 0f, k == WalkSteps ? Steel : Salt, null);
            }
            r.move = MoveWalk; r.moveA = end; r.moveFire = Find.TickManager.TicksGame + last;
            Face(p, end);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it rears up on its fins*", Steel, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 4; k++) MoteMaker.ThrowText(p.DrawPos + Vector3Utility.FromAngleFlat(45f + k * 90f) * 1.6f, map, "*", Salt, 1.5f);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*THUD*", Steel, 3f);
        }

        // the brine spew: three lanes fanned at the diver, then four in and outside the gaps
        void StartSpew(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, SpewWarn), each = Enraged(r) ? SpewEach * 4 / 5 : SpewEach;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float aim = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat();
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            float[] first = { -22f, 0f, 22f }, second = { -33f, -11f, 11f, 33f };
            int last = warn;
            for (int s = 0; s < (Enraged(r) ? 3 : 2); s++)
            {
                float[] set = s == 1 ? second : first;
                int when = warn + s * each;
                for (int k = 0; k < set.Length; k++)
                {
                    Vector3 u = Vector3Utility.FromAngleFlat(aim + set[k]);
                    m.Blow(PitLeviathanMark.Lane, p, me + u * 1.8f, me + u * SpewLen, SpewHalf, 0f, when, DamageDefOf.Burn, 6, 10, 20, 0f, s == 1 ? Steel : Brine, Pickle);
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it gulps the lake*", Brine, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the salt crust: a lattice of crystals round a place, the middle and corners, then the edges; returns the last tick
        static int Crust(PitLeviathanMap m, Pawn p, Vector3 c, int warn, bool mad)
        {
            int last = warn;
            for (int x = -1; x <= 1; x++)
                for (int z = -1; z <= 1; z++)
                {
                    bool corner = (x + z) % 2 == 0;
                    Vector3 at = c + new Vector3(x * CrustStep, 0f, z * CrustStep);
                    int when = warn + (corner ? 0 : CrustEach);
                    m.Blow(PitLeviathanMark.Disc, p, at, at, CrustR, 0f, when, DamageDefOf.Cut, 7, 11, 30, 0f, corner ? Salt : Brine, null);
                    last = Mathf.Max(last, when);
                }
            if (mad)
            {
                float turn = Rand.Range(0f, 45f);
                last = warn + CrustEach * 2;
                for (int k = 0; k < 8; k++)
                {
                    Vector3 at = c + Vector3Utility.FromAngleFlat(turn + k * 45f) * CrustOuter;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, CrustR, 0f, last, DamageDefOf.Cut, 7, 11, 30, 0f, Salt, null);
                }
            }
            return last;
        }

        void StartCrust(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, CrustWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            int last = Crust(m, p, c, warn, Enraged(r));
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the salt grows*", Salt, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing cr = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(CrownDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                cr = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (cr == null || !GenPlace.TryPlaceThing(cr, at, map, ThingPlaceMode.Near)) cr = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Silver", Rand.RangeInclusive(25, 50));
                Drop(map, at, "Jade", Rand.RangeInclusive(6, 12));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the mirror is still*", Brine, 3f);
            Find.LetterStack.ReceiveLetter("Old Fourlegs is dead",
                "It has gone down on its four fins at the edge of the brine, slowly, as if lying down to sleep again, and the light has gone out of its great eye. Out on the lake the mirror has gone still. The brine will keep it, if it is left there; it has kept it this long.\n\n"
                + "In its belly there was silver, coins of mints nobody has heard of, and green jade, beads and a little carved fish, kept as the lake keeps everything."
                + (cr != null ? " And your divers have cut the salt crown off its head, the scaled hide and the tall crystals on it, all of a piece." : "")
                + "\n\nIts flesh is oily and rank fresh, as a coelacanth's is. Cure it in the lake's own brine and roll it round onion; or cook it slowly in its own oil and seal it in one of the picklers' crocks.",
                LetterDefOf.PositiveEvent, cr != null ? new LookTargets(cr) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
