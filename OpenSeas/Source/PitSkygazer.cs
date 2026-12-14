// THE SKYGAZER (Design/PitLeviathans.md, the twenty-second leviathan; the fallen stars', 14 Dec). A stargazer the size of
// a whale, that lies buried in the black and silver dust under the biggest of the fallen stars with only its eyes
// showing: a box of a head, a great upturned mouth fringed like a portcullis, two eyes on top of its head that look
// only up, and a hide speckled white all over like the night sky. Behind its eyes are the electric organs every
// stargazer has, grown as big as a cart. The small stargazers of the floor lie on the star-iron for its warmth; this one
// lies on the star.
//
//  WHY IT COMES: it watches the sky. It stirs while divers are on the fallen stars (Drift every check, twice that by
//    night, when the stones are lit), and faster when the fallen stars are robbed: meteorite fragments broken up
//    (+IronBuild), star jelly taken, the little lights it lives among (+JellyBuild). At OmenBuild (two less once it has
//    been driven off), the omen: every fallen star in the place goes dark at once, and the stargazers come up out of
//    the dust together and swim away.
//  THE BURIAL (how it moves): when the nearest diver is more than BuryFar off, or one move in four, it sinks into the
//    dust where it is, and the dust heaves along the line it swims under (a chain of discs BuryR across, BuryStep
//    apart, each BuryEach after the last: blunt 3-6, a stun of 15), and its jaws come up out of the floor beside them
//    (a disc JawR round where it will come up: bites 12-20, a stun of 40). Step off the line, and off the yellow.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE SHOCK: a diver within ShockReach: its eyes go white and its electric organs fire, in bands going out from it
//      (ShockBands, ShockMore enraged, ShockWidth wide, ShockStep between: burns 5-9, a stun of 60). Get out past the
//      last band, or in between two as they go.
//    - THE CONSTELLATION: a diver within ConstReach: stars light round them in a ring (ConstStars, ConstMore enraged,
//      ConstR from them: discs of ConstDot), and a beat later the lines between them are drawn, a constellation (lanes
//      ConstHalf wide: burns 6-10, a stun of 25). Stand still inside the shape, or step out before the lines.
//    - THE STARFALL: a diver further off: it looks up, and stars come down across them in rows, row after row walking
//      over the floor towards it, every row with one gap in it, the gap weaving (StarRows rows, StarMore enraged, discs
//      of StarDot every StarSpace, StarEach between rows: blunt 6-10, a stun of 25). Walk the gaps.
//  SIGNATURE (the framework's): THE WISH: a star spins out of the sky round its target in arms, a spiral (SigArms arms,
//    SigArmsLast at its last stand, SigDots stars each, SigEach between), and last of all one great star on the middle
//    of it (SigBig across). Get out along an arm's gap and away from the middle.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): skygazer sashimi (its cheek, raw) gives its eater its eyes for a day (Sight
//    +0.15); star-crusted skygazer (a side baked whole in a crust of sea salt and star dust) gives them its spark for a
//    day (GlobalWorkSpeed +0.12).
//  SLAIN: its skull (OS_PitSkygazerSkull, a box of bone speckled like the sky, its eye sockets looking up, on a lump of
//    star-iron), and what was in its gut and under it: stargazers 4-8, plasteel 15-30, steel 40-80, gold 3-6.
//
// ErrorOnce 81241473 (taken, in PitSalvage), 81241474 (the burial); 81241475 its dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Skygazer : PitLeviathan
    {
        public override string Key { get { return "Skygazer"; } }
        public override string Biome { get { return "Starfall"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Skygazer"; } }
        public override string BroodCall { get { return "rolls its eyes up at the dark, and the fallen stars' stargazers come up out of the dust round it"; } }

        public const string FishDef = "Fish_Pit_Skygazer", SkullDef = "OS_PitSkygazerSkull";
        public const float OmenBuild = 6f, Drift = 0.012f, IronBuild = 1f, JellyBuild = 1f;
        public const float Reach = 34f, BuryFar = 12f, BuryR = 0.9f, BuryStep = 1.5f, JawR = 2.2f, JawNear = 3.2f;
        public const float ShockReach = 5f, ShockWidth = 1.5f, ShockGap = 1.0f;
        public const float ConstReach = 12f, ConstR = 4.2f, ConstDot = 0.9f, ConstHalf = 0.5f;
        public const float StarDot = 0.85f, StarSpace = 1.6f, StarRowGap = 1.8f, StarHalfWidth = 7f, StarBefore = 6f;
        public const float SigBig = 2.2f;
        public const int MoveGap = 520, MoveGapEnraged = 340, BuryWarn = 110, BuryEach = 8;
        public const int ShockWarn = 90, ShockStep = 24, ShockBands = 3, ShockMore = 1;
        public const int ConstWarn = 100, ConstLines = 50, ConstStars = 5, ConstMore = 2;
        public const int StarWarn = 110, StarEach = 24, StarRows = 7, StarMore = 3;
        public const int SigWarn = 150, SigArms = 3, SigArmsLast = 5, SigDots = 10, SigEach = 14;
        const int MoveBury = 1;
        static readonly Color Star = new Color(1f, 0.94f, 0.62f), Dust = new Color(0.78f, 0.8f, 0.9f), Spark = new Color(0.75f, 0.88f, 1f);

        static bool OnStars(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Starfall";
        }

        // From CompPitSalvage: the fallen stars robbed.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!OnStars(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);      // the features' defNames carry the prefix: match on the short name
            float add = defName.StartsWith("MeteoriteFragments", StringComparison.Ordinal) ? IronBuild
                : defName.StartsWith("StarJelly", StringComparison.Ordinal) ? JellyBuild : 0f;
            if (add <= 0f) return;
            PitLeviathanRecord r = PitLeviathans.Rec("Skygazer");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, "*something under the dust looks up*", Star, 3f);
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                int hour = GenLocalDate.HourOfDay(map);
                bool night = hour < 6 || hour >= 19;
                if (map.mapPawns.FreeColonistsSpawned.Count > 0) r.build += night ? Drift * 2f : Drift;
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the stars go dark*", Star, 2.5f);
                Messages.Message("Every fallen star in the place has gone dark at once, and the stargazers have come up out of the dust all together, all eyes and mouths, and swum away the same way." + (r.drivenOff > 0 ? " It has been driven off before. It has not forgotten." : " Something under the biggest star has opened its eyes."),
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Skygazer comes again" : "The Skygazer",
                    (r.scarred
                        ? "The dust under the biggest fallen star has heaved, and the Skygazer your divers hurt has come up out of it again, the scars in its speckled hide healed over pale, like new stars.\n\n"
                        : "The dust under the biggest fallen star has heaved, and two eyes the size of cartwheels have come up out of it, on top of a head like a box, looking up; and under them a mouth that opens upward, fringed like a portcullis; and the rest of it, speckled white all over like the night sky. A stargazer the size of a whale. Behind its eyes, under the hide, something hums.\n\n")
                    + "It sinks into the dust and swims under it to you, and its jaws come up out of the floor: step off the line where the dust heaves, and off the yellow.\n\n"
                    + "Close in, its eyes go white and it shocks the water in bands going out: get out past the last, or between two. Further off, stars light round you and the lines between them are drawn: stand still inside, or step out. Far off, the stars come down across you in rows, each with one gap: walk the gaps.\n\n"
                    + "It has not come up to be driven off. It fights to the end.",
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

        // THE WISH: a star spins out of the sky round its target in arms, and last one great star on the middle
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            int arms = phase >= 3 ? SigArmsLast : SigArms;
            float a0 = Rand.Range(0f, 360f);
            for (int arm = 0; arm < arms; arm++)
                for (int k = 0; k < SigDots; k++)
                {
                    Vector3 at = c + Vector3Utility.FromAngleFlat(a0 + arm * 360f / arms + k * 24f) * (1.4f + k * 0.75f);
                    if (!at.ToIntVec3().InBounds(map)) continue;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, 0.9f, 0f, SigWarn + k * SigEach, DamageDefOf.Burn, 6, 10, 30, 0f, Star, null);
                }
            m.Blow(PitLeviathanMark.Disc, p, c, c, SigBig, 0f, SigWarn + SigDots * SigEach + 20, DamageDefOf.Blunt, 10, 16, 40, 0f, Spark, null);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*it makes a wish*", Star, 3.5f);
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
                    Messages.Message("The Skygazer has sunk back into the dust under the biggest star, and the fallen stars are lighting again one by one, and the stargazers are coming home. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveBury)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Skygazer's burial: " + e, 81241474); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > BuryFar || (dist > ShockReach && Rand.Chance(0.25f))) StartBury(map, r, target);
            else if (dist <= ShockReach) StartShock(map, r, target);
            else if (dist <= ConstReach) StartConstellation(map, r, target);
            else StartStarfall(map, r, target);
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

        // the burial: down into the dust here, the dust heaving along the line it swims, and its jaws up beside them
        void StartBury(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 them = target.DrawPos; them.y = 0f;
            IntVec3 to = IntVec3.Invalid;
            float a0 = Rand.Range(0f, 360f);
            for (int k = 0; k < 12 && !to.IsValid; k++)
            {
                IntVec3 c = (them + Vector3Utility.FromAngleFlat(a0 + k * 30f) * JawNear).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) to = c;
            }
            if (!to.IsValid) { StartStarfall(map, r, target); return; }
            int warn = Warn(r, BuryWarn);
            Vector3 end = to.ToVector3Shifted(); end.y = 0f;
            Vector3 dir = end - me;
            float len = dir.magnitude;
            float ang = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat();
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int k2 = 0;
            for (float d = 1.6f; d < len - JawR; d += BuryStep, k2++)
            {
                Vector3 at = me + Vector3Utility.FromAngleFlat(ang) * d;
                if (!at.ToIntVec3().InBounds(map)) break;
                m.Blow(PitLeviathanMark.Disc, p, at, at, BuryR, 0f, warn + k2 * BuryEach, DamageDefOf.Blunt, 3, 6, 15, 0f, Dust, null);
            }
            int up = warn + k2 * BuryEach + 20;
            m.Blow(PitLeviathanMark.Disc, p, end, end, JawR, 0f, up, DamageDefOf.Bite, 12, 20, 40, 0f, Star, null);
            r.move = MoveBury; r.moveA = end; r.moveFire = Find.TickManager.TicksGame + up;
            Hold(p, up);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it sinks into the dust*", Dust, 3f);
            r.nextMove = Find.TickManager.TicksGame + up;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 8; k++) FleckMaker.ThrowDustPuffThick(p.DrawPos + Vector3Utility.FromAngleFlat(k * 45f) * 1.4f, map, 1.2f, new Color(0.7f, 0.72f, 0.8f));
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*its jaws come up out of the dust*", Star, 3f);
        }

        // the shock: bands going out from it
        void StartShock(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, ShockWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int bands = Enraged(r) ? ShockBands + ShockMore : ShockBands;
            for (int k = 0; k < bands; k++)
            {
                float inner = 1.0f + k * (ShockWidth + ShockGap), outer = inner + ShockWidth;
                m.Blow(PitLeviathanMark.Ring, p, me, me, outer, inner, warn + k * ShockStep, DamageDefOf.Burn, 5, 9, 60, 0f, Spark, null);
            }
            m.Blow(PitLeviathanMark.Disc, p, me, me, 1.0f, 0f, warn, DamageDefOf.Burn, 5, 9, 60, 0f, Spark, null);
            Face(p, target.DrawPos);
            Hold(p, warn + bands * ShockStep);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its eyes go white*", Spark, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + bands * ShockStep;
        }

        // the constellation: stars round them, then the lines between
        void StartConstellation(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, ConstWarn);
            Vector3 c = target.DrawPos; c.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int n = Enraged(r) ? ConstStars + ConstMore : ConstStars;
            float a0 = Rand.Range(0f, 360f);
            List<Vector3> pts = new List<Vector3>();
            for (int k = 0; k < n; k++)
            {
                Vector3 at = c + Vector3Utility.FromAngleFlat(a0 + k * 360f / n + Rand.Range(-12f, 12f)) * (ConstR + Rand.Range(-0.8f, 0.8f));
                pts.Add(at);
                if (at.ToIntVec3().InBounds(map)) m.Blow(PitLeviathanMark.Disc, p, at, at, ConstDot, 0f, warn, DamageDefOf.Burn, 6, 10, 25, 0f, Star, null);
            }
            for (int k = 0; k < n; k++)
            {
                Vector3 a = pts[k], b = pts[(k + 1) % n];
                if (a.ToIntVec3().InBounds(map) && b.ToIntVec3().InBounds(map))
                    m.Blow(PitLeviathanMark.Lane, p, a, b, ConstHalf, 0f, warn + ConstLines, DamageDefOf.Burn, 6, 10, 25, 0f, Star, null);
            }
            Face(p, target.DrawPos);
            Hold(p, warn + ConstLines);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the stars are joined up*", Star, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + ConstLines;
        }

        // the starfall: rows of stars walking across them towards it, one gap in each, weaving
        void StartStarfall(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, StarWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 them = target.DrawPos; them.y = 0f;
            Vector3 dir = me - them;
            float ang = dir.sqrMagnitude < 0.01f ? Rand.Range(0f, 360f) : dir.AngleFlat();
            Vector3 fwd = Vector3Utility.FromAngleFlat(ang), side = Vector3Utility.FromAngleFlat(ang + 90f);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int rows = Enraged(r) ? StarRows + StarMore : StarRows;
            int across = Mathf.RoundToInt(StarHalfWidth * 2f / StarSpace);
            int gap = across / 2 + Rand.RangeInclusive(-1, 1);
            for (int row = 0; row < rows; row++)
            {
                Vector3 mid = them + fwd * (-StarBefore + row * StarRowGap);
                for (int k = 0; k <= across; k++)
                {
                    if (k == gap || k == gap + 1) continue;
                    Vector3 at = mid + side * (-StarHalfWidth + k * StarSpace);
                    if (!at.ToIntVec3().InBounds(map)) continue;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, StarDot, 0f, warn + row * StarEach, DamageDefOf.Blunt, 6, 10, 25, 0f, Star, null);
                }
                gap = Mathf.Clamp(gap + Rand.RangeInclusive(-1, 1), 1, across - 2);
            }
            Face(p, target.DrawPos);
            Hold(p, warn + rows * StarEach);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it looks up, and the stars come down*", Star, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + rows * StarEach;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing skull = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(SkullDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                skull = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (skull == null || !GenPlace.TryPlaceThing(skull, at, map, ThingPlaceMode.Near)) skull = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Fish_Pit_Stargazer", Rand.RangeInclusive(4, 8));
                Drop(map, at, "Plasteel", Rand.RangeInclusive(15, 30));
                Drop(map, at, "Steel", Rand.RangeInclusive(40, 80));
                Drop(map, at, "Gold", Rand.RangeInclusive(3, 6));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the stars light again*", Star, 3f);
            Find.LetterStack.ReceiveLetter("The Skygazer is dead",
                "It lies half out of the dust under the biggest fallen star, its great mouth shut at last, its eyes still turned up. The hum behind them has stopped. One by one the fallen stars round it are lighting again, and the speckles on its hide, that were so like the sky, are only speckles.\n\n"
                + "Under it, where it lay, the star-iron was worn bright, and there was much more of it than anyone had thought; and the small stargazers that had been lying on it for the warmth came out from under its fins."
                + (skull != null ? " Its skull has come away whole: a box of bone, the eye sockets looking up." : "")
                + "\n\nIts cheeks are eaten raw; a side of it is baked whole in a crust of sea salt and star dust.",
                LetterDefOf.PositiveEvent, skull != null ? new LookTargets(skull) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
