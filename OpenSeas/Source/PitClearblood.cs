// THE CLEARBLOOD (Design/PitLeviathans.md, the twentieth leviathan; the brinicle field's, 14 Dec). A crocodile icefish
// the size of a whale: long flat crocodile jaws, a body as white and clear as frosted glass, so that its bones show
// through it, and no red in it anywhere: its blood is as clear as water, with antifreeze in it, and its heart is the
// size of a cart and beats twice a minute. The little icefish on the field are its own kind, the size it was once.
//
//  WHY IT COMES: the cold, and its larder. It stirs while divers are on the field (Drift every check, twice that in
//    winter, none at all in summer), and faster when its larder is robbed: the fish frozen into the ice and the
//    bubbles it keeps there (+TakeBuild), and above all a fishing hole cut in its field (+HoleBuild). At OmenBuild
//    (two less once it has been driven off), the omen: every brinicle on the field creaks at once, and every icefish
//    on it turns the same way, towards something that is coming under the salt.
//  THE SLIDE (how it moves): when the nearest diver is more than SlideFar off, or one move in four, it goes under the
//    salt crust and slides straight through where they stand and out the far side (a lane, SlideHalf wide, SlideWarn:
//    blunt 10-14, a stun of 40), and arrives at the end. The water it went through freezes behind it, struck
//    TrailPulses times, TrailGap apart (frostbite 3-5, a stun of 25). Step out of its line, and do not step back in.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE JAWS: a diver within JawReach: it snaps straight at them (a lane JawLen long, JawHalf wide: cut 14-22, a
//      stun of 30), and a beat later (JawSecond) again, JawSwing degrees to one side or the other. Go back, not sideways.
//    - THE RINGS: a diver within RingReach: the water round it freezes in rings, inner to outer (RingCount rings,
//      RingWidth wide, RingGap between, RingStep apart): frostbite 6-10, a stun of 30. Stand in a gap, or walk in
//      behind a ring once it has frozen.
//    - THE BRINICLES: a diver further off: brine pours out of it and down onto them in a cross (four lanes of
//      CrossLen from where they stand, CrossHalf wide: frostbite 5-9, a stun of 50), and enraged a second cross turned
//      half a quarter (CrossSecond later). Stand between the arms.
//  SIGNATURE (the framework's): THE CLEAR BLOOD: its heart beats once, and the cold goes out of it in SigArms arms
//    (one more at its last stand) that wind out round its target in a spiral, a point every SigStep, SigTurn degrees
//    round and SigOut further out each time. Watch the arms come round and step through behind one.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): clearblood sashimi (its flesh sliced so thin and clear that the plate shows
//    through) gives its eater its cold blood for a day (comfortable in the cold, ComfyTemperatureMin -20);
//    salt-baked clearblood (a side of it baked whole in a crust of the field's brine salt) gives them its slow heart,
//    which nothing hurries, for a day (mental break threshold -0.08).
//  SLAIN: its jaw (OS_PitClearbloodJaw, a crocodile jaw of bone as clear as glass, so that you can read through it),
//    and what was frozen in its gut: its larder's icefish, frozen whole (6-12), silver 20-50, a few sea pearls.
//
// ErrorOnce 81241453 (taken, in PitSalvage), 81241454 (the slide); 81241455 its dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Clearblood : PitLeviathan
    {
        public override string Key { get { return "Clearblood"; } }
        public override string Biome { get { return "Brinicle"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Clearblood"; } }
        public override string BroodCall { get { return "beats its heart once, slow, and the field's icefish come in to it out of the white"; } }

        public const string FishDef = "Fish_Pit_Clearblood", JawDef = "OS_PitClearbloodJaw";
        public const float OmenBuild = 6f, Drift = 0.012f, TakeBuild = 1f, HoleBuild = 2f;
        public const float Reach = 34f, SlideFar = 11f, SlideHalf = 1.3f, SlideOver = 5f;
        public const float JawReach = 4.5f, JawLen = 7f, JawHalf = 1.5f, JawSwing = 28f;
        public const float RingReach = 11f, RingWidth = 1.6f, RingGap = 1.8f;
        public const float CrossLen = 9f, CrossHalf = 0.8f;
        public const int MoveGap = 520, MoveGapEnraged = 340, SlideWarn = 120, TrailPulses = 3, TrailGap = 55;
        public const int JawWarn = 90, JawSecond = 35, RingCount = 4, RingWarn = 110, RingStep = 26;
        public const int CrossWarn = 110, CrossSecond = 45;
        public const int SigArms = 3, SigPoints = 9, SigWarn = 160, SigStep = 18;
        public const float SigTurn = 34f, SigOut = 1.15f, SigR = 1.2f;
        const int MoveSlide = 1;
        static readonly Color Frost = new Color(0.82f, 0.94f, 1f), Clear = new Color(0.92f, 0.96f, 0.98f);

        static bool OnField(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Brinicle";
        }

        // From CompPitSalvage: its larder robbed, or a fishing hole cut in its field.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!OnField(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);      // the features' defNames carry the prefix: match on the short name
            float add = defName.StartsWith("IceFishingHole", StringComparison.Ordinal) ? HoleBuild
                : (defName.StartsWith("FrozenCatch", StringComparison.Ordinal) || defName.StartsWith("FrozenBubbles", StringComparison.Ordinal)) ? TakeBuild : 0f;
            if (add <= 0f) return;
            PitLeviathanRecord r = PitLeviathans.Rec("Clearblood");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, "*the salt creaks*", Frost, 3f);
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                int season = BarProgress.SeasonIndex(map);
                if (map.mapPawns.FreeColonistsSpawned.Count > 0 && season != 1) r.build += season == 3 ? Drift * 2f : Drift;
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*every brinicle creaks*", Frost, 2.5f);
                Messages.Message("Every brinicle on the field has creaked at once, a long sound like a ship's timbers, and every icefish on the salt has turned the same way, towards something that is coming under it." + (r.drivenOff > 0 ? " It has been driven off before. It has not forgotten." : " It is coming."),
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Clearblood comes again" : "The Clearblood",
                    (r.scarred
                        ? "The salt crust on the brinicle field has cracked open, and the Clearblood your divers hurt has come up through it again, the old wounds in its clear flesh healed white as frost.\n\n"
                        : "The salt crust on the brinicle field has cracked open, and something has come up through it: an icefish the size of a whale, with long flat crocodile jaws and a body as white and clear as frosted glass, its bones showing through it. There is no red in it anywhere. Its blood is as clear as water.\n\n")
                    + "It goes under the salt and slides straight through where you stand and out the far side, and the water it went through freezes behind it: step out of its line, and do not step back in.\n\n"
                    + "Close in, it snaps, and snaps again to one side: go back, not sideways. Further off, the water round it freezes in rings, inner to outer: stand in a gap. Far off, brine pours down on you in a cross: stand between the arms.\n\n"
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

        // THE CLEAR BLOOD: the cold goes out of it in arms that wind round its target in a spiral
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            int arms = phase >= 3 ? SigArms + 1 : SigArms;
            float start = Rand.Range(0f, 360f);
            for (int a = 0; a < arms; a++)
                for (int k = 0; k < SigPoints; k++)
                {
                    Vector3 at = c + Vector3Utility.FromAngleFlat(start + a * 360f / arms + k * SigTurn) * (1.2f + k * SigOut);
                    if (!at.ToIntVec3().InBounds(map)) continue;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, SigR, 0f, SigWarn + k * SigStep, DamageDefOf.Frostbite, 6, 10, 30, 0f, Frost, null);
                }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*its heart beats once*", Frost, 3.5f);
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
                    Messages.Message("The Clearblood has gone down through the salt crust again, and the crack has frozen over behind it, and the icefish have turned back to what they were doing. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveSlide)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Clearblood's slide: " + e, 81241454); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > SlideFar || (dist > JawReach && Rand.Chance(0.25f))) StartSlide(map, r, target);
            else if (dist <= JawReach) StartJaws(map, r, target);
            else if (dist <= RingReach) StartRings(map, r);
            else StartCross(map, r, target);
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

        // the slide: straight through where they stand and out the far side, freezing the water behind it
        void StartSlide(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
            float len = dir.magnitude; dir.Normalize();
            IntVec3 to = IntVec3.Invalid;
            for (float over = SlideOver; over >= 1f && !to.IsValid; over -= 1f)
            {
                IntVec3 c = (me + dir * (len + over)).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) to = c;
            }
            if (!to.IsValid) { StartCross(map, r, target); return; }
            int warn = Warn(r, SlideWarn);
            Vector3 end = to.ToVector3Shifted(); end.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Lane, p, me, end, SlideHalf, 0f, warn, DamageDefOf.Blunt, 10, 14, 40, 0f, Clear, null);
            for (int k = 0; k < TrailPulses; k++)
                m.Blow(PitLeviathanMark.Lane, p, me, end, SlideHalf * 0.8f, 0f, warn + 30 + k * TrailGap, DamageDefOf.Frostbite, 3, 5, 25, 0f, Frost, null);
            r.move = MoveSlide; r.moveA = end; r.moveFire = Find.TickManager.TicksGame + warn;
            Face(p, end);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it goes under the salt*", Frost, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 8; k++) FleckMaker.ThrowDustPuffThick(p.DrawPos + Vector3Utility.FromAngleFlat(k * 45f) * 1.4f, map, 1.2f, new Color(0.95f, 0.97f, 1f));
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*up through the salt*", Frost, 3f);
        }

        void StartJaws(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, JawWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float a0 = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat();
            float a1 = a0 + (Rand.Bool ? JawSwing : -JawSwing);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Lane, p, me, me + Vector3Utility.FromAngleFlat(a0) * JawLen, JawHalf, 0f, warn, DamageDefOf.Cut, 14, 22, 30, 0f, Clear, null);
            m.Blow(PitLeviathanMark.Lane, p, me, me + Vector3Utility.FromAngleFlat(a1) * JawLen, JawHalf, 0f, warn + JawSecond, DamageDefOf.Cut, 14, 22, 30, 0f, Clear, null);
            Face(p, target.DrawPos);
            Hold(p, warn + JawSecond);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its jaws open*", Clear, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + JawSecond;
        }

        void StartRings(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, RingWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int k = 0; k < RingCount; k++)
            {
                float inner = 1.5f + k * (RingWidth + RingGap), outer = inner + RingWidth;
                m.Blow(PitLeviathanMark.Ring, p, me, me, outer, inner, warn + k * RingStep, DamageDefOf.Frostbite, 6, 10, 30, 0f, Frost, null);
            }
            Hold(p, warn + RingCount * RingStep);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the water round it freezes*", Frost, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + RingCount * RingStep;
        }

        void StartCross(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, CrossWarn);
            Vector3 at = target.DrawPos; at.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int crosses = Enraged(r) ? 2 : 1;
            float turn = Rand.Range(0f, 90f);
            for (int c = 0; c < crosses; c++)
                for (int k = 0; k < 4; k++)
                {
                    float a = turn + c * 45f + k * 90f;
                    m.Blow(PitLeviathanMark.Lane, p, at, at + Vector3Utility.FromAngleFlat(a) * CrossLen, CrossHalf, 0f, warn + c * CrossSecond, DamageDefOf.Frostbite, 5, 9, 50, 0f, Frost, null);
                }
            Face(p, target.DrawPos);
            Hold(p, warn + (crosses - 1) * CrossSecond);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*brine pours out of it*", Frost, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + (crosses - 1) * CrossSecond;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing jaw = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(JawDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                jaw = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (jaw == null || !GenPlace.TryPlaceThing(jaw, at, map, ThingPlaceMode.Near)) jaw = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Fish_Pit_Icefish", Rand.RangeInclusive(6, 12));
                Drop(map, at, "Silver", Rand.RangeInclusive(20, 50));
                Drop(map, at, "OS_SeaPearl", Rand.RangeInclusive(1, 2));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the brinicles fall quiet*", Frost, 3f);
            Find.LetterStack.ReceiveLetter("The Clearblood is dead",
                "It lies on the salt of the brinicle field like a ship of frosted glass run aground, and you can see right through it: its bones, its great still heart, the fish it swallowed frozen in its gut. Not one drop of what has run out of it is red. The brinicles have stopped creaking.\n\n"
                + "In its gut were the fish of its larder, frozen whole, and some silver, and a pearl or two."
                + (jaw != null ? " And its jaw has come away: a crocodile's jaw of bone as clear as glass, so that you can read through it." : "")
                + "\n\nIts flesh is eaten raw, sliced so thin the plate shows through; a side of it is baked whole in a crust of the field's brine salt.",
                LetterDefOf.PositiveEvent, jaw != null ? new LookTargets(jaw) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
