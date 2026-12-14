// THE CINDER IGUANA (Design/PitLeviathans.md, the twenty-fourth leviathan; the lava gardens', 14 Dec). A marine iguana as
// long as a ship, black as the glass it lies on, its crest a row of spines like the teeth of a saw and its blunt face
// crusted white with salt. It is what the little marine iguanas of the gardens would be if they never stopped growing:
// it grazes the red weed off the hot rock, basks, and when it has had too much of the sea's salt it sneezes it out,
// as they all do, in a white spray that strips skin.
//
//  WHY IT COMES: the warmth. It stirs while divers are in the lava gardens (Drift every check, twice that by day, when
//    it basks), faster when the vents it basks on are broken (a hornito or a volcanic bomb taken apart, +VentBuild), and
//    fastest when its little kin are killed (a marine iguana, +KinBuild; FishSwim.cs). At OmenBuild (two less once it
//    has been driven off), the omen: every marine iguana in the gardens lifts its head at once and sneezes, a white
//    puff each, and then they all go flat on the rock and stay there.
//  THE WADE (how it moves): when the nearest diver is more than WadeFar off, or one move in four, it slips into a crack
//    and swims under the black glass to them the way an iguana swims, side to side: the rock over it boils along a
//    weaving line (discs WadeR every WadeStep, staggered: burns 3-6, a stun of 10), and it comes up out of the floor
//    WadeShort from them in a gout of steam (a disc of SurfaceR: burns 8-14, a stun of 30). Step off the weave.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE TAIL LASH: a diver within LashReach: it swings its tail round in a sweep of LashArc degrees, the blow
//      travelling (LashLanes lanes, LashLen long, LashHalf wide, LashEach apart: blunt 10-16, a stun of 40). Step into
//      where the tail has already been.
//    - THE SALT SNEEZE: a diver within SneezeReach: it sneezes the salt out of its glands at them, SneezeBursts bursts
//      (one more enraged), each a fan of SneezeLanes lanes over SneezeSpread degrees, SneezeLen long, every other
//      burst turned half a gap, SneezeEach apart (blunt 4-8, a stun of 25). Stand in a gap, then step into the next.
//    - THE CINDER SHAKE: a diver further off: it shakes its crest, and cinders come down round them, CinderCount
//      (CinderEnraged more enraged) discs of CinderR within CinderSpread of them, CinderEach apart (burns 5-9, a stun
//      of 15). Keep moving.
//  SIGNATURE (the framework's): THE BASK: it lies flat on the hot rock and the heat comes up out of the floor round it
//    in rings, BaskRings rings of discs going out BaskStep apart, each with a gap of BaskGap discs that turns BaskTurn
//    degrees ring by ring; at its last stand it sneezes every way at once as the last ring goes (SneezeLanes * 2
//    lanes all round). Follow the gap out.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): cinder iguana tataki (seared on a stone from the gardens, raw inside, sliced)
//    gives its eater its warmth for a day (ComfyTemperatureMin -20); cinder iguana smoked over smoke fern (cooked, with
//    two smoke fern) gives them its basking calm (MentalBreakThreshold -0.06).
//  SLAIN: its crest (OS_PitCinderIguanaCrest, the row of saw-tooth spines on a slab of the black glass), and what was in
//    it and on it: sea salt 15-30 (from its glands), black glass 6-12, slate blocks 10-20, gold 2-5.
//
// ErrorOnce 81241492 (the kill, in FishSwim.cs), 81241493 (taken, in PitSalvage), 81241494 (the wade); 81241495 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class CinderIguana : PitLeviathan
    {
        public override string Key { get { return "CinderIguana"; } }
        public override string Biome { get { return "Lava"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Cinder Iguana"; } }
        public override string BroodCall { get { return "sneezes a white cloud, and the gardens' marine iguanas come scrambling over the rocks to it"; } }

        public const string FishDef = "Fish_Pit_CinderIguana", CrestDef = "OS_PitCinderIguanaCrest", KinFish = "Fish_Pit_MarineIguana";
        public const float OmenBuild = 6f, Drift = 0.012f, VentBuild = 1f, KinBuild = 2f;
        public const float Reach = 34f, WadeFar = 12f, WadeR = 1.0f, WadeStep = 1.5f, WadeShort = 3.2f, SurfaceR = 2.3f;
        public const float LashReach = 5f, LashArc = 220f, LashLen = 8f, LashHalf = 0.7f;
        public const float SneezeReach = 13f, SneezeSpread = 56f, SneezeLen = 15f, SneezeHalf = 0.5f;
        public const float CinderSpread = 6.5f, CinderR = 0.9f;
        public const int MoveGap = 520, MoveGapEnraged = 340, WadeWarn = 110, WadeEach = 7;
        public const int LashWarn = 80, LashLanes = 12, LashEach = 8;
        public const int SneezeWarn = 90, SneezeBursts = 3, SneezeLanes = 7, SneezeEach = 30;
        public const int CinderWarn = 100, CinderCount = 16, CinderEnraged = 6, CinderEach = 5;
        public const int BaskRings = 6, BaskDots = 18, BaskGap = 3, BaskWarn = 150, BaskStep = 26;
        public const float BaskTurn = 40f;
        const int MoveWade = 1;
        static readonly Color Ember = new Color(1f, 0.45f, 0.2f), Salt = new Color(0.95f, 0.95f, 0.9f), Glass = new Color(0.55f, 0.5f, 0.6f);

        static bool InLava(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Lava";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("CinderIguana");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Ember, 3f);
        }

        // From CompPitSalvage: the vents it basks on, broken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InLava(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (!defName.StartsWith("Hornito", StringComparison.Ordinal) && !defName.StartsWith("VolcanicBomb", StringComparison.Ordinal)) return;
            Add(map, at, VentBuild, "*the rock goes cold*");
        }

        // From FishPawn.Kill: its little kin, killed.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InLava(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*something sneezes, down in the cracks*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                int hour = GenLocalDate.HourOfDay(map);
                bool day = hour >= 6 && hour < 19;
                if (map.mapPawns.FreeColonistsSpawned.Count > 0) r.build += day ? Drift * 2f : Drift;
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*achoo*", Salt, 2.5f);
                Messages.Message("Every marine iguana in the lava gardens has lifted its head at once and sneezed, a little white puff of salt each, all together, and now they have all gone flat on the rock and are staying there, very still." + (r.drivenOff > 0 ? " It has been driven off before. It has not forgotten." : " Something big is coming up to bask."),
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Cinder Iguana comes again" : "The Cinder Iguana",
                    (r.scarred
                        ? "The black glass in the lava gardens has cracked open in a long steaming line, and the Cinder Iguana your divers hurt has come up out of it again, the salt on its face thicker than ever.\n\n"
                        : "The black glass in the lava gardens has cracked open in a long steaming line, and up out of it, slow, has come a marine iguana as long as a ship: black as the glass, its crest a row of spines like the teeth of a saw, its blunt old face crusted white with salt. It turns its head to look at your divers with one eye, the way the little ones do. Then it sneezes.\n\n")
                    + "It swims under the glass to you, side to side, and the rock boils over it: step off the weave, and away from where it comes up.\n\n"
                    + "Close in, its tail comes round in a sweep: step in behind the blow. Further off, it sneezes salt at you in fans: stand in a gap. Far off, it shakes cinders down on you: keep moving.\n\n"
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

        // THE BASK: it lies flat, and the heat comes up out of the floor round it in rings, each with a turning gap
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = p.DrawPos; c.y = 0f;
            float gap0 = target != null ? (target.DrawPos - p.DrawPos).AngleFlat() : Rand.Range(0f, 360f);
            float turn = Rand.Chance(0.5f) ? BaskTurn : -BaskTurn;
            for (int k = 0; k < BaskRings; k++)
            {
                float rad = 3f + k * 2f, gapAt = gap0 + k * turn;
                for (int j = 0; j < BaskDots; j++)
                {
                    float a = j * 360f / BaskDots;
                    if (Mathf.Abs(Mathf.DeltaAngle(a, gapAt)) < BaskGap * 360f / BaskDots / 2f) continue;
                    Vector3 at = c + Vector3Utility.FromAngleFlat(a) * rad;
                    if (!at.ToIntVec3().InBounds(map)) continue;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, 0.85f + k * 0.08f, 0f, BaskWarn + k * BaskStep, DamageDefOf.Burn, 6, 10, 25, 0f, Ember, null);
                }
            }
            if (phase >= 3)
                for (int k = 0; k < SneezeLanes * 2; k++)
                {
                    Vector3 d = Vector3Utility.FromAngleFlat(k * 360f / (SneezeLanes * 2));
                    m.Blow(PitLeviathanMark.Lane, p, c + d * 2f, c + d * 16f, SneezeHalf, 0f, BaskWarn + BaskRings * BaskStep, DamageDefOf.Blunt, 5, 9, 30, 0f, Salt, null);
                }
            Hold(p, BaskWarn + BaskRings * BaskStep);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*it goes flat on the hot rock*", Ember, 3.5f);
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
                    Messages.Message("The Cinder Iguana has slid back down into the cracks it came out of, and the black glass has stopped steaming. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveWade)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Cinder Iguana's wade: " + e, 81241494); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > WadeFar || (dist > LashReach && Rand.Chance(0.25f))) StartWade(map, r, target);
            else if (dist <= LashReach) StartLash(map, r, target);
            else if (dist <= SneezeReach) StartSneeze(map, r, target);
            else StartCinders(map, r, target);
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

        // the wade: under the glass to them, side to side, the rock boiling over it
        void StartWade(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float dist = dir.magnitude;
            if (dist < 4f) { StartLash(map, r, target); return; }
            Vector3 u = dir / dist, side = new Vector3(-u.z, 0f, u.x);
            IntVec3 to = IntVec3.Invalid;
            for (float back = WadeShort; back < WadeShort + 6f && !to.IsValid; back += 1f)
            {
                IntVec3 c = (target.DrawPos - u * back).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) to = c;
            }
            if (!to.IsValid) { StartCinders(map, r, target); return; }
            int warn = Warn(r, WadeWarn), steps = Mathf.Max(2, Mathf.RoundToInt((dist - WadeShort) / WadeStep)), last = warn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            float ph = Rand.Range(0f, 6.28f);
            for (int k = 1; k <= steps; k++)
            {
                float t = k / (float)steps;
                Vector3 at = Vector3.Lerp(me, to.ToVector3Shifted(), t) + side * Mathf.Sin(ph + t * 9f) * 2.2f;
                at.y = 0f;
                if (!at.ToIntVec3().InBounds(map)) continue;
                int when = warn + k * WadeEach;
                m.Blow(PitLeviathanMark.Disc, p, at, at, WadeR, 0f, when, DamageDefOf.Burn, 3, 6, 10, 0f, Ember, null);
                last = when;
            }
            Vector3 up = to.ToVector3Shifted(); up.y = 0f;
            m.Blow(PitLeviathanMark.Disc, p, up, up, SurfaceR, 0f, last + 20, DamageDefOf.Burn, 8, 14, 30, 0f, Ember, null);
            r.move = MoveWade; r.moveA = up; r.moveFire = Find.TickManager.TicksGame + last + 20;
            Hold(p, last + 20);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it slips into the cracks*", Ember, 3f);
            r.nextMove = Find.TickManager.TicksGame + last + 20;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 6; k++) FleckMaker.ThrowDustPuffThick(p.DrawPos + Vector3Utility.FromAngleFlat(k * 60f) * 1.4f, map, 1.4f, new Color(0.85f, 0.85f, 0.85f));
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*hsssss*", Ember, 3f);
        }

        // the tail lash: a sweep round it, the blow travelling
        void StartLash(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, LashWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float at = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat();
            float spin = Rand.Chance(0.5f) ? 1f : -1f, a0 = at - spin * LashArc / 2f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int k = 0; k < LashLanes; k++)
            {
                float a = a0 + spin * k * LashArc / (LashLanes - 1);
                m.Blow(PitLeviathanMark.Lane, p, me, me + Vector3Utility.FromAngleFlat(a) * LashLen, LashHalf, 0f, warn + k * LashEach, DamageDefOf.Blunt, 10, 16, 40, 0f, Glass, null);
            }
            Face(p, target.DrawPos);
            Hold(p, warn + LashLanes * LashEach);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its tail comes round*", Glass, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + LashLanes * LashEach;
        }

        // the salt sneeze: fans of salt at them, every other burst turned half a gap
        void StartSneeze(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, SneezeWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float at = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat(), gap = SneezeSpread / (SneezeLanes - 1);
            int bursts = Enraged(r) ? SneezeBursts + 1 : SneezeBursts;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int b = 0; b < bursts; b++)
                for (int k = 0; k < SneezeLanes; k++)
                {
                    float a = at - SneezeSpread / 2f + k * gap + (b % 2 == 1 ? gap / 2f : 0f);
                    Vector3 d = Vector3Utility.FromAngleFlat(a);
                    m.Blow(PitLeviathanMark.Lane, p, me + d * 1.5f, me + d * SneezeLen, SneezeHalf, 0f, warn + b * SneezeEach, DamageDefOf.Blunt, 4, 8, 25, 0f, Salt, null);
                }
            Face(p, target.DrawPos);
            Hold(p, warn + bursts * SneezeEach);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*AH... AH...*", Salt, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + bursts * SneezeEach;
        }

        // the cinder shake: cinders down round them
        void StartCinders(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, CinderWarn);
            Vector3 c = target.DrawPos; c.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int n = Enraged(r) ? CinderCount + CinderEnraged : CinderCount, last = warn;
            for (int k = 0; k < n; k++)
            {
                Vector3 at = k == 0 ? c : c + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Mathf.Sqrt(Rand.Value) * CinderSpread;
                if (!at.ToIntVec3().InBounds(map)) continue;
                int when = warn + k * CinderEach;
                m.Blow(PitLeviathanMark.Disc, p, at, at, CinderR, 0f, when, DamageDefOf.Burn, 5, 9, 15, 0f, Ember, null);
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it shakes its crest*", Ember, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing crest = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(CrestDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                crest = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (crest == null || !GenPlace.TryPlaceThing(crest, at, map, ThingPlaceMode.Near)) crest = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "OS_SeaSalt", Rand.RangeInclusive(15, 30));
                Drop(map, at, "OS_PitGlass", Rand.RangeInclusive(6, 12));
                Drop(map, at, "BlocksSlate", Rand.RangeInclusive(10, 20));
                Drop(map, at, "Gold", Rand.RangeInclusive(2, 5));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the rock cools*", Ember, 3f);
            Find.LetterStack.ReceiveLetter("The Cinder Iguana is dead",
                "It has gone flat on the black glass one last time, the whole long length of it, its crest lying over, its old salt-white face turned to the side with one eye open, and the rock under it has stopped steaming. The little marine iguanas of the gardens have come out on to it already to bask; it is still warm.\n\n"
                + "Its salt glands were full: there is a drift of sea salt where it fell. Black glass and slate came out of its gut, and a little gold."
                + (crest != null ? " And its crest has come away whole, the row of saw-tooth spines on a slab of the glass it lay on." : "")
                + "\n\nIts meat is seared on a stone from the gardens and eaten raw inside, sliced; or smoked over smoke fern.",
                LetterDefOf.PositiveEvent, crest != null ? new LookTargets(crest) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
