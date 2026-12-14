// THE CHAPERONE (Design/PitLeviathans.md, the forty-seventh natural leviathan; the drowned ballroom's, 14 Dec). A
// mandarin dragonet as long as the ballroom's floor is wide: a stubby, frog-faced fish with no scales at all, her skin
// a deep blue-green brocaded all over in swirls of orange like the silk of a ball gown, her first dorsal fin a tall
// fan of a sail she holds up like a lady's fan, two great goggling eyes ringed in gold, and under her two broad pelvic
// fins she walks on, slowly, across the parquet. In place of scales her skin is thick with a bitter slime that nothing
// in the sea will eat twice. The debutante mandarins of the ballroom are hers, every one; she sits by the wall and
// watches them dance, and comes out onto the floor when somebody dances who has not been introduced. Mandarins pair at
// dusk and rise together in a slow spiral; she has seen every one of those dances and approved of very few. Divers
// call her the Chaperone.
//
//  WHY SHE COMES: by herself while divers are in the ballroom (Drift every check), more in the evening, seven to
//    eleven, when the ball would begin (BallDrift); sooner when a diver dances under a chandelier without asking her
//    (+DanceBuild; PitBallroom.Dance) or when they take apart the gold chairs, the gilt mirrors, the chandeliers, the
//    band or the stair (+TakeBuild; PitSalvage); soonest when they kill a debutante mandarin, one of hers (+KinBuild;
//    FishSwim.cs). At OmenBuild (two less once she has been driven off), the omen: the band stops in the middle of a
//    bar, every gold chair along the walls has been turned to face the floor, and the debutantes have all gone to
//    stand by the wall.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE REEL: a diver within ReelReach, three times in five: she turns on the spot with her fins out, ReelSpokes
//      lanes out from her like the spokes of a wheel, turned ReelTurn further each beat (ReelBeats, ReelBeat apart;
//      blunt 9-14, a stun of 20); enraged, more spokes and a beat more. Stand between two spokes and turn with her.
//    - THE RISE: a diver within RiseReach, three times in five: a pair of her debutantes rises at the diver in a slow
//      spiral, a disc at a time, closing in (RiseDiscs discs, RiseBeat apart, the last on the diver; blunt 8-12, a stun
//      of 20); enraged, a second pair the other way round. Step out across the spiral, not along it.
//    - THE FAN: otherwise: she lifts her fan of a fin and flicks her bitter slime at the diver: FanLanes lanes in a cone
//      through them (FanDeg apart; burn 8-12, a stun of 25), and a beat later a splash where each lane ends (burn 8-12,
//      a stun of 30); enraged, a second cone between the first. Close in between the lanes; the splashes are far.
//  SIGNATURE (the framework's): THE GRAND MARCH: the couples come down the floor in rows across it: MarchRows lanes
//    across the line from her to the diver, MarchGap apart, every other one, then the others (blunt 10-15,
//    a stun of 30); from the second phase her debutantes rise in a spiral about the diver as well; at her last stand,
//    the reel. Stand in a row that has just gone by.
//    She fights to the end (provoked as she comes; the framework will not let her leave once provoked).
//  HER DISHES (PitLeviathanDishes.cs): the chaperone, salt-scrubbed and grilled (her bitter slime scrubbed off with
//    coarse salt, again and again, then the flesh grilled over charcoal and glazed with sweet miso; cooked, a stove too),
//    and for a day its eater has a voice that carries across a ballroom (OS_PitChaperoneVoice: talking +0.1); chaperone
//    brocade nigiri (thin slices of her blue and orange skin, cured in salt to draw the bitterness, on rice; raw), and
//    for a day its eater carries themselves as if a chaperone's eye were on them (OS_PitChaperonePoise: social impact
//    +0.15).
//  SLAIN: her head and her tall fan of a fin mounted on the back of one of the ballroom's gold chairs
//    (OS_PitChaperoneHead), and what she had gathered by the wall: gold 15-30 (the chairs' gilt), silver 40-70 (the
//    dance cards' pencils and the band's cornets), cloth 30-50 (the ball gowns she sat on) and steel 30-50 (the
//    chandeliers' chains).
//
// ErrorOnce 81241721 (the kill, in FishSwim.cs), 81241722 (taken and danced, in PitSalvage and PitBallroom), 81241723
// (her moves); 81241724 her dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Chaperone : PitLeviathan
    {
        public override string Key { get { return "Chaperone"; } }
        public override string Biome { get { return "Ballroom"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Chaperone"; } }
        public override string BroodCall { get { return "lifts her fan, and every debutante on the floor goes to stand by the wall"; } }

        public const string FishDef = "Fish_Pit_Chaperone", HeadDef = "OS_PitChaperoneHead", KinFish = "Fish_Pit_DebutanteMandarin";
        public const float OmenBuild = 6f, Drift = 0.006f, BallDrift = 0.012f, TakeBuild = 1f, DanceBuild = 0.7f, KinBuild = 0.5f;
        public const float Reach = 42f, ReelReach = 14f, ReelOver = 6f, ReelHalf = 1.1f, ReelTurn = 20f;
        public const float RiseReach = 28f, RiseR = 1.7f, RiseFrom = 9f, RiseSweep = 300f;
        public const float FanDeg = 14f, FanHalf = 1.0f, FanOver = 4f, SplashR = 2.2f;
        public const float MarchGap = 2.6f, MarchHalf = 1.0f, MarchLen = 16f;
        public const int MoveGap = 500, MoveGapEnraged = 330;
        public const int ReelWarn = 90, ReelSpokes = 6, ReelBeats = 3, ReelBeat = 26;
        public const int RiseWarn = 100, RiseDiscs = 9, RiseBeat = 9;
        public const int FanWarn = 110, FanLanes = 5, SplashBeat = 28;
        public const int SigWarn = 150, MarchRows = 9, MarchBeat = 40;
        static readonly Color Brocade = new Color(0.2f, 0.55f, 0.65f), Orange = new Color(1f, 0.55f, 0.2f), Gilt = new Color(0.95f, 0.8f, 0.35f), Slime = new Color(0.75f, 0.85f, 0.4f), Silk = new Color(0.55f, 0.75f, 1f);

        static bool InTheBallroom(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Ballroom";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Chaperone");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Gilt, 3f);
        }

        // From CompPitSalvage: a gold chair, a gilt mirror, a chandelier, the drowned band or the ballroom stair taken apart.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheBallroom(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName == "GoldChair" || defName == "GiltMirror" || defName == "Chandelier" || defName == "DrownedBand" || defName == "BallroomStair") Add(map, at, TakeBuild, "*somebody by the wall tuts*");
        }

        // From PitBallroom.Dance: a diver danced under a chandelier, and nobody asked her.
        public static void Danced(Map map, IntVec3 at)
        {
            if (!InTheBallroom(map)) return;
            Add(map, at, DanceBuild, "*a fan snaps open*");
        }

        // From FishPawn.Kill: a debutante mandarin, one of hers, killed in the ballroom.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheBallroom(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*the band stops*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 19 && h < 23 ? BallDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*hush*", Gilt, 2.5f);
                Messages.Message("The band in the drowned ballroom has stopped in the middle of a bar. Every gold chair along the walls has been turned round to face the floor, and the debutantes have all gone to stand by the wall, very straight, with their fins folded. Somebody is coming out to see who has been dancing.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Chaperone returns" : "The Chaperone",
                    (r.scarred
                        ? "It is the Chaperone again, come out from the wall with her fan up, the brocade of her skin scuffed where your divers marked it, and she has not forgotten whose dance it was.\n\n"
                        : "What everybody took for a heap of old ball gowns by the wall gets up. It is a fish, a mandarin dragonet as long as the ballroom is wide: stubby and frog-faced, with no scales at all, her skin deep blue-green brocaded all over in swirls of orange like the silk of a gown, her first dorsal fin a tall fan she holds up the way a lady holds a fan, and two great gold-ringed eyes that have watched every dance on this floor. She walks out onto the parquet on her two broad fins, slowly. The debutantes are hers, every one. Divers will call her the Chaperone.\n\n")
                    + "Near, she turns on the spot with her fins out, and the floor is swept in spokes, turning: stand between two spokes and turn with her. Further off, a pair of her debutantes rise at you in a spiral, closing in: step out across the spiral, not along it. Far off, she lifts her fan and flicks her bitter slime at you in a cone, and it splashes where it lands: close in between the lanes.\n\n"
                    + "When she calls the grand march, the couples come down the floor in rows, every other row and then the others: stand in a row that has just gone by.\n\n"
                    + "She has not come out to be driven off. She has come out to see who has been dancing without being introduced.",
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

        // THE GRAND MARCH: rows across the floor, every other one and then the others; the rise; the reel
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target != null ? target.DrawPos : me; c.y = 0f;
            Vector3 along = c - me; along.y = 0f;
            if (along.sqrMagnitude < 0.01f) along = Vector3.forward;
            along = along.normalized;
            Vector3 across = new Vector3(along.z, 0f, -along.x);
            float half = (MarchRows - 1) * 0.5f;
            int last = SigWarn;
            for (int wave = 0; wave < 2; wave++)
            {
                int when = SigWarn + wave * MarchBeat;
                for (int i = 0; i < MarchRows; i++)
                {
                    if (i % 2 != wave) continue;
                    Vector3 mid = c + along * ((i - half) * MarchGap);
                    m.Blow(PitLeviathanMark.Lane, p, mid - across * MarchLen, mid + across * MarchLen, MarchHalf, 0f, when, DamageDefOf.Blunt, 10, 15, 30, 0f, wave == 0 ? Silk : Gilt, null);
                }
                last = when;
            }
            if (phase >= 2 && target != null) last = Mathf.Max(last, Rise(m, p, c, last + 20, 1, Rand.Bool));
            if (phase >= 3) last = Mathf.Max(last, Reel(m, p, c, last + 30, ReelSpokes + 2, ReelBeats + 1));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the grand march*", Gilt, 3.5f);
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
                    Messages.Message("The Chaperone has walked back to the wall and settled there among the old gowns, and the band, after a while, has started again. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                if (dist <= ReelReach && Rand.Chance(0.6f)) StartReel(map, r, target);
                else if (dist <= RiseReach && Rand.Chance(0.6f)) StartRise(map, r, target);
                else StartFan(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Chaperone's moves: " + e, 81241723); }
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

        // the reel: spokes out from her, turned a little further each beat
        static int Reel(PitLeviathanMap m, Pawn p, Vector3 c, int warn, int spokes, int beats)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 d = c - me; d.y = 0f;
            float len = d.magnitude + ReelOver;
            float a0 = (d.sqrMagnitude > 0.01f ? d.AngleFlat() : 0f) + 180f / spokes;      // the first spokes miss the diver: they must turn with her
            float turn = Rand.Bool ? ReelTurn : -ReelTurn;
            int last = warn;
            for (int b = 0; b < beats; b++)
            {
                int when = warn + b * ReelBeat;
                for (int s = 0; s < spokes; s++)
                {
                    Vector3 dir = Vector3Utility.FromAngleFlat(a0 + b * turn + s * 360f / spokes);
                    m.Blow(PitLeviathanMark.Lane, p, me, me + dir * len, ReelHalf, 0f, when, DamageDefOf.Blunt, 9, 14, 20, 0f, b % 2 == 0 ? Brocade : Orange, null);
                }
                last = when;
            }
            return last;
        }

        void StartReel(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            bool enraged = Enraged(r);
            int last = Reel(m, p, target.DrawPos, Warn(r, ReelWarn), enraged ? ReelSpokes + 2 : ReelSpokes, enraged ? ReelBeats + 1 : ReelBeats);
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the reel*", Orange, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the rise: a pair of debutantes rising at the diver in a spiral, a disc at a time, closing in
        static int Rise(PitLeviathanMap m, Pawn p, Vector3 c, int warn, int pairs, bool clockwise)
        {
            c.y = 0f;
            int last = warn;
            for (int k = 0; k < pairs; k++)
            {
                float dirn = (k % 2 == 0) == clockwise ? 1f : -1f;
                float a0 = Rand.Range(0f, 360f);
                for (int i = 0; i < RiseDiscs; i++)
                {
                    float t = i / (float)(RiseDiscs - 1);
                    float rad = RiseFrom * (1f - t);
                    Vector3 at = c + Vector3Utility.FromAngleFlat(a0 + dirn * RiseSweep * t) * rad;
                    int when = warn + i * RiseBeat + k * RiseBeat / 2;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, RiseR, 0f, when, DamageDefOf.Blunt, 8, 12, 20, 0f, i % 2 == 0 ? Orange : Brocade, null);
                    last = Mathf.Max(last, when);
                }
            }
            return last;
        }

        void StartRise(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int last = Rise(m, p, target.DrawPos, Warn(r, RiseWarn), Enraged(r) ? 2 : 1, Rand.Bool);
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*her debutantes rise*", Silk, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the fan: a cone of lanes of her bitter slime through the diver, and a splash where each ends
        void StartFan(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 along = Toward(p, c);
            float len = (c - me).magnitude + FanOver;
            float ang = along.AngleFlat();
            int warn = Warn(r, FanWarn);
            int cones = Enraged(r) ? 2 : 1;
            int last = warn;
            for (int k = 0; k < cones; k++)
            {
                int when = warn + k * SplashBeat * 2;
                float off = k == 0 ? 0f : FanDeg * 0.5f;
                float half = (FanLanes - 1) * 0.5f;
                for (int i = 0; i < FanLanes; i++)
                {
                    Vector3 dir = Vector3Utility.FromAngleFlat(ang + off + (i - half) * FanDeg);
                    Vector3 end = me + dir * len;
                    m.Blow(PitLeviathanMark.Lane, p, me, end, FanHalf, 0f, when, DamageDefOf.Burn, 8, 12, 25, 0f, Slime, null);
                    m.Blow(PitLeviathanMark.Disc, p, end, end, SplashR, 0f, when + SplashBeat, DamageDefOf.Burn, 8, 12, 30, 0f, k == 0 ? Slime : Orange, null);
                }
                last = when + SplashBeat;
            }
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*a flick of the fan*", Slime, 3f);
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
                Drop(map, at, "Gold", Rand.RangeInclusive(15, 30));
                Drop(map, at, "Silver", Rand.RangeInclusive(40, 70));
                Drop(map, at, "Cloth", Rand.RangeInclusive(30, 50));
                Drop(map, at, "Steel", Rand.RangeInclusive(30, 50));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*...*", Gilt, 3f);
            Find.LetterStack.ReceiveLetter("The Chaperone sits down",
                "She sits down on the parquet, slowly, the way a lady sits who has been on her feet all evening, and folds her fan of a fin, and does not get up again. After a while the debutantes come away from the wall, one at a time, and look at her, and then at each other; and somewhere in the ballroom the band starts up again, quietly, a waltz.\n\n"
                + "Where she had sat by the wall were the things she had gathered: the gilt off the gold chairs, dance-card pencils and the band's dented cornets, a heap of old ball gowns, and the chandeliers' chains."
                + (head != null ? " Your divers have mounted her head and her tall fan of a fin on the back of one of the ballroom's gold chairs." : "")
                + "\n\nHer skin is bitter, but scrub it off with salt and the flesh under it grills sweet; cure her skin and it is good raw, if you like a thing that looks like silk.",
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
