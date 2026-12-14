// THE SHOWCASE (Design/PitLeviathans.md, the forty-first natural leviathan; the upturned aquarium's, 14 Dec). A hermit
// crab the size of a cart that lives in the aquarium's great show tank for a shell: a long glass tank in a green brass
// frame, tipped on its side with the open top to the front, still half full of water, with weed and a little painted castle on the gravel inside and
// goldfish swimming round it, cracked across one corner. Out of the open end come its stalked eyes, its red-and-white
// banded walking legs, a little cutting claw and one huge orange crusher claw. The keepers' brass plate is still on the
// frame: THE STAR OF THE COLLECTION. Divers call it the Showcase.
//
//  WHY IT COMES: by itself while divers are in the aquarium (Drift every check), more at the keepers' feeding times, ten
//    and three (FeedDrift); sooner when they take apart the dry tanks and the feed carts (+TakeBuild; PitSalvage); and
//    soonest when they kill the gawpers, the crowds of fish that drift along the glass looking in, its audience: when
//    the audience thins, it comes out to see why (+KinBuild; FishSwim.cs). At OmenBuild (two less once it has been
//    driven off), the omen: every pane of glass in the aquarium creaks at once, the way a tank does when something big
//    turns over inside it, and every lamp in the dry rooms flickers.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE SHARDS: a diver within ShardReach, three times in five: it knocks its tank against the floor and the cracked
//      corner sheds glass, ShardLanes lanes in a fan at the diver, then a second fan offset by half a gap (a third
//      enraged; cut 5-9, a short stun). Stand between the first fan's lanes, then step into where they were.
//    - FEEDING TIME: a diver within FeedReach, three times in five: the keeper's flakes come down round the diver in a
//      chequer, FeedGrid by FeedGrid, and its goldfish boil up out of the tank after them, first on the dark squares and
//      then on the light (and the dark again enraged; cut 6-10, a stun of 20). Stand on a light square, then step
//      to a dark one.
//    - THE CRUSHER: otherwise: it reaches the huge claw out along the floor at the diver (a lane, blunt 8-12, a stun of
//      30), and a moment later the claw snaps shut where they were (cut 12-18, a stun of 40). Enraged, it reaches twice,
//      the second to one side.
//  SIGNATURE (the framework's): CLOSING TIME, the lights going out down the aisles tank by tank: lanes of dark laid
//    across the floor parallel to the line from it to the diver, ClosingLanes of them ClosingGap apart; the odd ones go
//    out, then the even ones, ClosingTurns times (one more at each phase after the first). Step sideways from one to the
//    next. At its last stand, the shards too.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): showcase kani korokke (the claw meat in a white sauce, crumbed and fried into
//    croquettes, served on a paper doily in a little glass dish; cooked, a stove too) and for a day its eater is the
//    star of the collection, everyone wanting to hear about it (OS_PitShowcaseStar: social impact +0.2); showcase kani
//    sashimi (the claw meat raw, pulled into long sweet strands on shaved ice in a cut-glass bowl; raw) and for a day
//    its eater sees as if through clean glass (OS_PitShowcaseGlass: sight +0.12).
//  SLAIN: the little painted castle out of its tank, scrubbed and set on a brass-framed stand with the keepers' plate,
//    as a plaque (OS_PitShowcaseCastle), and what had settled in the gravel: steel 20-35 (the brass frame), silver
//    40-80 (the coins thrown into the tank for luck), components 1-3 (the tank's pump and aerator).
//
// ErrorOnce 81241670 (the kill, in FishSwim.cs), 81241671 (taken, in PitSalvage), 81241672 (its moves); 81241673 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Showcase : PitLeviathan
    {
        public override string Key { get { return "Showcase"; } }
        public override string Biome { get { return "Aquarium"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Showcase"; } }
        public override string BroodCall { get { return "raps its great claw on the glass, and everything in the aquarium comes to look"; } }

        public const string FishDef = "Fish_Pit_Showcase", CastleDef = "OS_PitShowcaseCastle", KinFish = "Fish_Pit_Gawper";
        public const float OmenBuild = 6f, Drift = 0.006f, FeedDrift = 0.03f, TakeBuild = 1f, KinBuild = 0.6f;
        public const float Reach = 40f, ShardReach = 10f, ShardLen = 16f, ShardHalf = 0.7f, ShardSpread = 70f;
        public const float FeedReach = 20f, FeedCell = 2.4f, FeedR = 1.15f;
        public const float CrushHalf = 1.6f, ClawR = 2.6f, CrushSide = 5f;
        public const float ClosingGap = 3.4f, ClosingHalf = 1.0f, ClosingLen = 46f;
        public const int MoveGap = 520, MoveGapEnraged = 340;
        public const int ShardWarn = 80, ShardLanes = 7, ShardBeat = 30;
        public const int FeedWarn = 90, FeedGrid = 5, FeedBeat = 34;
        public const int CrushWarn = 100, ClawLag = 24, SecondLag = 40;
        public const int SigWarn = 140, ClosingLanes = 11, ClosingTurns = 4, ClosingBeat = 38;
        static readonly Color Glass = new Color(0.8f, 0.95f, 1f), Brass = new Color(0.55f, 0.7f, 0.45f), Flake = new Color(1f, 0.6f, 0.25f), Claw = new Color(0.95f, 0.5f, 0.25f), Dark = new Color(0.15f, 0.15f, 0.2f);

        static bool InTheAquarium(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Aquarium";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Showcase");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Glass, 3f);
        }

        // From CompPitSalvage: a dry tank or a feed cart taken apart.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheAquarium(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "DryTank" && defName != "FeedCart") return;
            Add(map, at, TakeBuild, "*glass creaks*");
        }

        // From FishPawn.Kill: a gawper, one of its audience, killed in the aquarium.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheAquarium(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*the audience thins*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h == 10 || h == 15 ? FeedDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*creak*", Glass, 2.5f);
                Messages.Message("Every pane of glass in the upturned aquarium has creaked at once, a long low sound, the way a tank does when something big turns over inside it, and every lamp in the dry rooms flickered. The gawpers have all turned the same way. Something in the aquarium is coming out to look.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Showcase comes out again" : "The Showcase",
                    (r.scarred
                        ? "It is the Showcase again, a new crack starred across its tank where your divers broke it, and more of its goldfish gone. Somebody has been breaking up the aquarium.\n\n"
                        : "It comes down the aisle between the dry rooms dragging its house behind it: a hermit crab the size of a cart, living in the aquarium's great show tank for a shell, a long glass tank in a green brass frame tipped on its side, half full of water, with weed and a little painted castle inside and goldfish swimming round and round it. Out of the open end come its stalked eyes, its banded legs and one huge orange crusher claw. On the frame, the keepers' brass plate: THE STAR OF THE COLLECTION. Divers will call it the Showcase.\n\n")
                    + "Near, it knocks its tank on the floor and the cracked corner sheds glass in a fan, then another fan between the first: stand between the lanes, then step into where they were. Further off, it is feeding time: the flakes come down round you in a chequer and its goldfish boil up after them, the dark squares, then the light: stand on a light square, then step to a dark one. And far off, it reaches the great claw out along the floor at you, and snaps it shut: move off the line, and keep moving.\n\n"
                    + "When it has had enough it calls closing time: the lights go out down the aisles in lanes across the floor, the odd ones and then the even ones: step sideways from one to the next.\n\n"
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

        // CLOSING TIME: parallel lanes of dark across the floor, the odd and the even in turn
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 along = target != null ? Toward(p, target.DrawPos) : Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f));
            Vector3 across = new Vector3(along.z, 0f, -along.x);
            Vector3 mid = me + along * (ClosingLen / 2f - 4f);
            int turns = ClosingTurns + Mathf.Max(0, phase - 1);
            int last = SigWarn;
            for (int t = 0; t < turns; t++)
            {
                int when = SigWarn + t * ClosingBeat;
                for (int i = t % 2; i < ClosingLanes; i += 2)
                {
                    Vector3 c = mid + across * ((i - (ClosingLanes - 1) / 2f) * ClosingGap);
                    m.Blow(PitLeviathanMark.Lane, p, c - along * (ClosingLen / 2f), c + along * (ClosingLen / 2f), ClosingHalf, 0f, when, DamageDefOf.Blunt, 6, 10, 25, 0f, (t % 2 == 0) ? Dark : Brass, null);
                }
                last = when;
            }
            if (phase >= 3 && target != null) last = Mathf.Max(last, Shards(m, p, target.DrawPos, last + 30, 3));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*closing time*", Brass, 3.5f);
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
                    Messages.Message("The Showcase has dragged its tank back into the dark between the dry rooms. The glass is quiet. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                if (dist <= ShardReach && Rand.Chance(0.6f)) StartShards(map, r, target);
                else if (dist <= FeedReach && Rand.Chance(0.6f)) StartFeeding(map, r, target);
                else StartCrusher(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Showcase's moves: " + e, 81241672); }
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

        // the shards: fans of glass lanes at the diver, each offset half a gap from the last
        static int Shards(PitLeviathanMap m, Pawn p, Vector3 to, int warn, int fans)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            float aim = Toward(p, to).AngleFlat();
            float gap = ShardSpread / (ShardLanes - 1);
            int last = warn;
            for (int f = 0; f < fans; f++)
            {
                int when = warn + f * ShardBeat;
                float off = (f % 2 == 0) ? 0f : gap / 2f;
                for (int k = 0; k < ShardLanes; k++)
                {
                    float a = aim - ShardSpread / 2f + off + k * gap;
                    Vector3 u = Vector3Utility.FromAngleFlat(a);
                    m.Blow(PitLeviathanMark.Lane, p, me + u * 1.5f, me + u * ShardLen, ShardHalf, 0f, when, DamageDefOf.Cut, 5, 9, 15, 0f, Glass, null);
                }
                last = when;
            }
            return last;
        }

        void StartShards(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int last = Shards(map.GetComponent<PitLeviathanMap>(), p, target.DrawPos, Warn(r, ShardWarn), Enraged(r) ? 3 : 2);
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*CRACK*", Glass, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // feeding time: a chequer of flakes round the diver, the dark squares and then the light
        void StartFeeding(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, FeedWarn), last = warn;
            Vector3 c = target.DrawPos; c.y = 0f;
            int passes = Enraged(r) ? 3 : 2;
            for (int pass = 0; pass < passes; pass++)
            {
                int when = warn + pass * FeedBeat;
                for (int x = 0; x < FeedGrid; x++)
                    for (int z = 0; z < FeedGrid; z++)
                    {
                        if (((x + z) & 1) != (pass & 1)) continue;
                        Vector3 at = c + new Vector3((x - (FeedGrid - 1) / 2f) * FeedCell, 0f, (z - (FeedGrid - 1) / 2f) * FeedCell);
                        m.Blow(PitLeviathanMark.Disc, p, at, at, FeedR, 0f, when, DamageDefOf.Cut, 6, 10, 20, 0f, (pass & 1) == 0 ? Flake : Claw, null);
                    }
                last = when;
            }
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*feeding time*", Flake, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        static void Reach1(PitLeviathanMap m, Pawn p, Vector3 at, int when)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            m.Blow(PitLeviathanMark.Lane, p, me, at, CrushHalf, 0f, when, DamageDefOf.Blunt, 8, 12, 30, 0f, Claw, null);
            m.Blow(PitLeviathanMark.Disc, p, at, at, ClawR, 0f, when + ClawLag, DamageDefOf.Cut, 12, 18, 40, 0f, Claw, null);
        }

        // the crusher: the great claw along the floor at the diver, and then it snaps; enraged, again to one side
        void StartCrusher(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, CrushWarn);
            Vector3 c = target.DrawPos; c.y = 0f;
            Reach1(m, p, c, warn);
            int last = warn + ClawLag;
            if (Enraged(r))
            {
                Vector3 along = Toward(p, c);
                Vector3 side = new Vector3(along.z, 0f, -along.x) * (Rand.Chance(0.5f) ? CrushSide : -CrushSide);
                Reach1(m, p, c + side, warn + SecondLag);
                last = warn + SecondLag + ClawLag;
            }
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the claw opens*", Claw, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing castle = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(CastleDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                castle = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (castle == null || !GenPlace.TryPlaceThing(castle, at, map, ThingPlaceMode.Near)) castle = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Steel", Rand.RangeInclusive(20, 35));
                Drop(map, at, "Silver", Rand.RangeInclusive(40, 80));
                Drop(map, at, "ComponentIndustrial", Rand.RangeInclusive(1, 3));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*...*", Glass, 3f);
            Find.LetterStack.ReceiveLetter("The Showcase has closed",
                "Its legs fold in under the tank one by one and it settles, slowly, the great claw last, and the water in the tank goes still. The goldfish swim out of the cracked corner and away down the aisle in a little orange stream, and all along the glass the gawpers turn back to the dry rooms, as if nothing had happened. The lamps in the dry rooms stop flickering.\n\n"
                + "In the gravel at the bottom of the tank was what had settled there: the green brass of the frame, years of coins thrown in for luck, and the tank's old pump and aerator, still sound."
                + (castle != null ? " Your divers have scrubbed the little painted castle out of the tank and set it on a stand in a brass frame with the keepers' plate, as a plaque." : "")
                + "\n\nIts claw meat is fit for croquettes, in a white sauce, crumbed and fried; or raw, pulled into long sweet strands on ice.",
                LetterDefOf.PositiveEvent, castle != null ? new LookTargets(castle) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
