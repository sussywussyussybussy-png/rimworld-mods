// THE SHROUD (Design/PitLeviathans.md, the eighteenth leviathan; the jellyfish bloom's, 14 Dec). A phantom jelly the
// size of a chapel: a bell as wide as a house, dark red-brown like old wine, and under it four arms like curtains that
// trail sixty feet, slow and soft and stinging. It does not swim so much as hang, and come down. Every jelly in the bloom
// is food to it, and the polyps on the floor are its own young.
//
//  WHY IT COMES: it stirs on its own while divers are on the layer (Drift every check, about a point a day), and faster
//    when its bloom is torn up: a moon jelly drift, a salp chain or a stinger skein taken (+TakeBuild), and its own young,
//    the polyp beds on the floor (+YoungBuild). At OmenBuild (two less once it has been driven off) the omen: every jelly
//    in the bloom stops pulsing at once and hangs still, and the light from above goes dim, as if something very wide had
//    come between the water and the sky.
//  THE DESCENT (how it moves): when the nearest diver is more than DescendFar off, or one move in four, it rises out of
//    sight and comes down beside them (on its own side): the shadow of its bell is marked on the floor (DescendWarn, a
//    disc of BellR): whoever is under it is struck by the bell's weight (blunt 10-16, a stun of 60). Then it is there.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE ENGULF: a diver within EngulfReach, one time in two: the bell comes down on the spot they stand (EngulfWarn, a
//      disc of EngulfR): whoever is still there is held in it (blunt 14-20, a stun of 90), and it is there.
//    - THE CURTAINS: a diver within CurtainReach: its four arms sweep out in a cross, the first arm at them (lanes of
//      CurtainLen, half-width CurtainHalf), and the cross turns, CurtainTurns sets (more enraged), each CurtainStep later
//      and CurtainAngle further round: burn 6-10, a stun of 20. Step back out of reach, or keep ahead of the turn.
//    - THE PULSE: a diver further off: its bell pulses, and rings of stinging water go out from it one after another
//      (PulseRings, more enraged; each PulseWidth wide, PulseGap apart, PulseStep later than the last): burn 5-8, a stun
//      of 15. Move between the rings as they pass.
//  SIGNATURE (the framework's): THE BLOOM: the whole bell lights from inside, and the stinging jellies come off it in
//    spiral arms that turn as they go out, SigArms arms (SigArmsLast at its last stand), SigN to an arm, each SigTwist
//    further round than the last. Find the gap between two arms and go out along it.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): phantom jelly salad (the bell cut in ribbons, crunchy, dressed cold with sesame
//    and black vinegar) leaves its eater light as a drifting jelly for a day (move speed +0.35); curtain noodles (the arms
//    cut long like noodles, in a hot chilli broth) numb them for a day the way its sting does (pain shock threshold
//    +0.25).
//  SLAIN: its statolith (OS_PitShroudStatolith, the stone it keeps its balance by, a clear crystal as big as a fist that
//    hums when it is turned, a trophy that throws a dim red light), and what it had swallowed: sea pearls 2-4, silver
//    30-70, gold 2-6.
//
// ErrorOnce 81241429 (taken, in PitSalvage), 81241430 (the descent); 81241431 its dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Shroud : PitLeviathan
    {
        public override string Key { get { return "Shroud"; } }
        public override string Biome { get { return "Bloom"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Shroud"; } }
        public override string BroodCall { get { return "pulses once, slow and deep, and the bloom's own jellies come up out of the dark to sting beside it"; } }

        public const string FishDef = "Fish_Pit_Shroud", StatolithDef = "OS_PitShroudStatolith";
        public const float OmenBuild = 8f, Drift = 0.004f, TakeBuild = 1f, YoungBuild = 2f;
        public const float Reach = 34f, DescendFar = 14f, BellR = 3f, EngulfReach = 4.5f, EngulfR = 2.6f;
        public const float CurtainReach = 9f, CurtainLen = 9.5f, CurtainHalf = 1.0f, CurtainAngle = 30f;
        public const float PulseR0 = 2.5f, PulseWidth = 1.6f, PulseGap = 3.6f;
        public const int MoveGap = 560, MoveGapEnraged = 360, DescendWarn = 140, EngulfWarn = 110;
        public const int CurtainTurns = 3, CurtainTurnsEnraged = 5, CurtainWarn = 110, CurtainStep = 26;
        public const int PulseRings = 3, PulseRingsEnraged = 4, PulseWarn = 120, PulseStep = 32;
        public const int SigArms = 3, SigArmsLast = 5, SigN = 7, SigWarn = 200, SigStep = 14;
        public const float SigTwist = 24f, SigGapOut = 1.9f, SigR = 1.3f;
        const int MoveDescend = 1;
        static readonly Color Bell = new Color(0.62f, 0.2f, 0.22f), Sting = new Color(1f, 0.45f, 0.55f), Pale = new Color(0.85f, 0.7f, 1f);

        static bool InBloom(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Bloom";
        }

        // From CompPitSalvage: a piece of its bloom was taken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InBloom(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);      // the features' defNames carry the prefix: match on the short name
            float add = defName.StartsWith("PolypBed", StringComparison.Ordinal) ? YoungBuild
                : (defName.StartsWith("MoonJellies", StringComparison.Ordinal) || defName.StartsWith("SalpChains", StringComparison.Ordinal) || defName.StartsWith("StingerSkeins", StringComparison.Ordinal)) ? TakeBuild : 0f;
            if (add <= 0f) return;
            PitLeviathanRecord r = PitLeviathans.Rec("Shroud");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, "*the light dims a moment*", Bell, 3f);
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
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the jellies hang still*", Pale, 2.5f);
                Messages.Message("Every jelly in the bloom has stopped pulsing at once and hangs still in the water, and the light from above has gone dim, as if something very wide had come between the water and the sky." + (r.drivenOff > 0 ? " It has been driven off before. It has not forgotten." : " It is still there."),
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Shroud comes again" : "The Shroud",
                    (r.scarred
                        ? "The light has gone dim over the bloom again, and the Shroud your divers hurt has come down out of it, the torn edge of its bell healed pale.\n\n"
                        : "Something has come down out of the dark over the bloom that every jelly in it is food to: a phantom jelly the size of a chapel, its bell as wide as a house and dark red-brown like old wine, and under it four arms like curtains, trailing sixty feet, slow and soft, every inch of them stinging.\n\n")
                    + "It rises out of sight and comes down where it likes: watch the floor for the shadow of its bell, and do not be under it. Close in, the bell comes down on whoever it is watching; get off the spot.\n\n"
                    + "Its arms sweep out in a cross that turns: step back out of their reach, or keep ahead of the turn. Further off, its bell pulses, and rings of stinging water go out from it one after another: move between them as they pass.\n\n"
                    + "It has not come down to be driven off. It fights to the end.",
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

        // THE BLOOM: spiral arms of stinging jellies, turning as they go out
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            int arms = phase >= 3 ? SigArmsLast : SigArms;
            float a0 = target != null ? (target.DrawPos - me).AngleFlat() : Rand.Range(0f, 360f);
            float twist = Rand.Chance(0.5f) ? SigTwist : -SigTwist;
            for (int k = 0; k < arms; k++)
                for (int j = 0; j < SigN; j++)
                {
                    Vector3 at = me + Vector3Utility.FromAngleFlat(a0 + k * 360f / arms + j * twist) * (2.5f + j * SigGapOut);
                    m.Blow(PitLeviathanMark.Disc, p, at, at, SigR, 0f, SigWarn + j * SigStep, DamageDefOf.Burn, 6, 10, 25, 0f, Sting, null);
                }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the bell lights from inside*", Sting, 3.5f);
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
                    Messages.Message("The Shroud has risen out of sight, and after a while the light comes back over the bloom and the jellies begin to pulse again, one here and one there. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveDescend)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Shroud's descent: " + e, 81241430); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > DescendFar || (dist > CurtainReach && Rand.Chance(0.25f))) StartDescend(map, r, target, false);
            else if (dist <= EngulfReach && Rand.Chance(0.5f)) StartDescend(map, r, target, true);
            else if (dist <= CurtainReach) StartCurtains(map, r, target);
            else StartPulse(map, r);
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

        // a standable spot beside the diver, on its own side of them
        static IntVec3 BesideOf(Map map, Pawn p, Pawn target)
        {
            Vector3 back = p.DrawPos - target.DrawPos; back.y = 0f;
            if (back.sqrMagnitude < 0.01f) back = Vector3.forward;
            back.Normalize();
            for (int k = 0; k < 10; k++)
            {
                float a = back.AngleFlat() + Rand.Range(-60f, 60f);
                IntVec3 c = (target.DrawPos + Vector3Utility.FromAngleFlat(a) * Rand.Range(3f, 5f)).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) return c;
            }
            return IntVec3.Invalid;
        }

        // the descent, beside a diver; or the engulf, on the very spot they stand
        void StartDescend(Map map, PitLeviathanRecord r, Pawn target, bool engulf)
        {
            Pawn p = r.pawn;
            IntVec3 to = engulf ? target.Position : BesideOf(map, p, target);
            if (!to.IsValid || !to.Standable(map)) { StartPulse(map, r); return; }
            int warn = Warn(r, engulf ? EngulfWarn : DescendWarn);
            Vector3 at = to.ToVector3Shifted(); at.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            if (engulf) m.Blow(PitLeviathanMark.Disc, p, at, at, EngulfR, 0f, warn, DamageDefOf.Blunt, 14, 20, 90, 0f, Bell, null);
            else m.Blow(PitLeviathanMark.Disc, p, at, at, BellR, 0f, warn, DamageDefOf.Blunt, 10, 16, 60, 0f, Bell, null);
            r.move = MoveDescend; r.moveA = at; r.moveFire = Find.TickManager.TicksGame + warn;
            Face(p, at);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, engulf ? "*the bell comes down*" : "*it rises out of sight*", Bell, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 8; k++) FleckMaker.ThrowAirPuffUp(p.DrawPos + Vector3Utility.FromAngleFlat(k * 45f) * 2f, map);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*it comes down*", Bell, 3f);
        }

        void StartCurtains(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, CurtainWarn);
            int turns = Enraged(r) ? CurtainTurnsEnraged : CurtainTurns;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float a0 = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat();
            float way = Rand.Chance(0.5f) ? CurtainAngle : -CurtainAngle;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int t = 0; t < turns; t++)
                for (int k = 0; k < 4; k++)
                {
                    Vector3 end = me + Vector3Utility.FromAngleFlat(a0 + t * way + k * 90f) * CurtainLen;
                    m.Blow(PitLeviathanMark.Lane, p, me, end, CurtainHalf, 0f, warn + t * CurtainStep, DamageDefOf.Burn, 6, 10, 20, 0f, Sting, null);
                }
            Face(p, target.DrawPos);
            Hold(p, warn + turns * CurtainStep);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its curtains spread*", Sting, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + turns * CurtainStep;
        }

        void StartPulse(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, PulseWarn);
            int n = Enraged(r) ? PulseRingsEnraged : PulseRings;
            Vector3 me = p.DrawPos; me.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int k = 0; k < n; k++)
            {
                float inner = PulseR0 + k * PulseGap;
                m.Blow(PitLeviathanMark.Ring, p, me, me, inner + PulseWidth, inner, warn + k * PulseStep, DamageDefOf.Burn, 5, 8, 15, 0f, Pale, null);
            }
            Hold(p, warn + n * PulseStep);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its bell pulses*", Pale, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + n * PulseStep;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing stone = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(StatolithDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                stone = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (stone == null || !GenPlace.TryPlaceThing(stone, at, map, ThingPlaceMode.Near)) stone = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "OS_SeaPearl", Rand.RangeInclusive(2, 4));
                Drop(map, at, "Silver", Rand.RangeInclusive(30, 70));
                Drop(map, at, "Gold", Rand.RangeInclusive(2, 6));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the light comes back*", Pale, 3f);
            Find.LetterStack.ReceiveLetter("The Shroud is dead",
                "It has come down on the floor of the bloom for the last time and lies there spread out like a fallen tent, its red going brown, its curtains slack across the sand. The light has come back from above, and the jellies are pulsing again.\n\n"
                + "In it was what it had swallowed coming down on divers and wrecks: pearls, and silver, and a little gold."
                + (stone != null ? " And at the rim of its bell, where it kept its balance, a stone: a clear crystal as big as a fist, that hums when it is turned." : "")
                + "\n\nIts bell is crunchy and clean, and is eaten cold in ribbons; its arms are cut long like noodles and eaten in a hot broth.",
                LetterDefOf.PositiveEvent, stone != null ? new LookTargets(stone) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
