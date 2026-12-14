// THE SMASHER (Design/PitLeviathans.md, the seventeenth leviathan; the blazing reef's, 14 Dec). Every mantis shrimp on
// the reef is a little one of it: a peacock mantis shrimp as long as a boat, armoured in every colour the reef has,
// green and red and blue, with eyes on stalks that see sixteen colours where we see three. It cracks the giant clams
// and the conchs with the clubs folded under its head, and it strikes so fast that the water boils where the club
// went through, and the bubble bursts after the blow with a crack and a flash of light.
//
//  WHY IT COMES: it stirs on its own while divers are on the layer (Drift every check, about a point a day), and faster
//    when its reef is broken up or its larder raided: a piece of coral or a sea fan taken off the floor (+TakeBuild),
//    and its own food, the giant clams and the conchs (+FoodBuild). At OmenBuild (two less once it has been driven off)
//    the omen: every fish on the reef goes into the coral at once and the water stands empty; then, somewhere among the
//    coral heads, a crack like a rifle shot.
//  THE DART (how it moves): when a diver is more than DartFar off, or one move in four, it shoots along a straight lane
//    to a spot beside them (DartWarn): whoever is on the lane is hit (blunt 10-16, a stun of 30). Then it is there.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE STRIKE: a diver within StrikeReach: the club, straight along a short lane to them (StrikeWarn: blunt 18-26, a
//      stun of 45), and where the club went through, the cavitation bubble bursts a moment after (BubbleLate: a disc,
//      BubbleR: blunt 8-12, a stun of 60). Get out of the lane, and then out of the bubble. Enraged, it strikes twice,
//      the second a little to one side.
//    - THE BUBBLE FIELD: a diver further off: it punches the water again and again and the bubbles go out in a spiral
//      that closes on the diver, FieldN of them (more enraged), one after another (FieldStep apart), the last on the spot
//      they stood: blunt 5-9, a stun of 25 each.
//    - THE FLASH: two divers within FlashR, or one and one time in three: the spots on its clubs flash every colour it
//      can see (FlashWarn, a long warning): whoever is still within FlashR when it goes is dazzled (blunt 2-4, a stun of
//      FlashStun). Whoever has eaten its sashimi sees the colours too and is not dazzled.
//  SIGNATURE (the framework's): THE CAVITATION STORM: it strikes out in every direction at once, SigLanes lanes of
//    bubbles (SigLanesLast at its last stand), each lane bursting outward bubble after bubble. Stand between two lanes.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): rainbow sashimi lets its eater see sixteen colours for a day (sight +0.15, and its
//    flash cannot dazzle them, Smasher.SeesColours); the club cracked and grilled with butter gives them its fist for a
//    day (melee damage x1.3).
//  SLAIN: its club (OS_PitSmasherClub, a trophy of rainbow shell that throws a little light) and what was in it: the
//    pearls of the clams it cracked (sea pearls 3-6), silver 40-90, gold 4-10.
//
// ErrorOnce 81241419 (taken, in PitSalvage), 81241420 (the dart); 81241421 its dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Smasher : PitLeviathan
    {
        public override string Key { get { return "Smasher"; } }
        public override string Biome { get { return "Reef"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Smasher"; } }
        public override string BroodCall { get { return "cracks its clubs together like a shot, and the reef's own creatures come out of the coral to fight beside it"; } }

        public const string FishDef = "Fish_Pit_Smasher", ClubDef = "OS_PitSmasherClub";
        public const float OmenBuild = 8f, Drift = 0.004f, TakeBuild = 1f, FoodBuild = 2f;
        public const float Reach = 34f, DartFar = 13f, DartHalf = 1.1f, StrikeReach = 7f, StrikeHalf = 0.9f, BubbleR = 2.3f;
        public const float FieldR0 = 6f, FieldBubbleR = 1.5f, FlashR = 7f;
        public const int MoveGap = 520, MoveGapEnraged = 340, DartWarn = 95, StrikeWarn = 80, BubbleLate = 30, SecondLate = 45;
        public const int FieldN = 9, FieldNEnraged = 13, FieldWarn = 110, FieldStep = 14, FlashWarn = 150, FlashStun = 150;
        public const int SigLanes = 6, SigLanesLast = 9, SigBubbles = 6, SigWarn = 210, SigStep = 12;
        public const float SigGapOut = 3.5f, SigBubbleR = 1.4f;
        const int MoveDart = 1;
        static readonly Color Shell = new Color(0.35f, 0.85f, 0.55f), Club = new Color(1f, 0.45f, 0.35f), Bubble = new Color(0.65f, 0.92f, 1f), Flash = new Color(1f, 0.95f, 0.55f);

        // whoever has eaten its sashimi today sees sixteen colours: its flash cannot dazzle them
        public static bool SeesColours(Pawn v)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(PitLeviathanDishes.SixteenColoursDef);
            return h != null && v != null && v.health != null && v.health.hediffSet.HasHediff(h);
        }

        static bool OnReef(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Reef";
        }

        // From CompPitSalvage: a piece of its reef was taken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!OnReef(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);      // the features' defNames carry the prefix: match on the short name
            float add = defName.StartsWith("GiantClams", StringComparison.Ordinal) || defName.StartsWith("ConchTrails", StringComparison.Ordinal) ? FoodBuild
                : (defName.IndexOf("Coral", StringComparison.Ordinal) >= 0 || defName.StartsWith("SeaFans", StringComparison.Ordinal)) ? TakeBuild : 0f;
            if (add <= 0f) return;
            PitLeviathanRecord r = PitLeviathans.Rec("Smasher");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, "*a crack, somewhere in the coral*", Club, 3f);
        }

        // the flash: dazzled, unless they see the colours too
        static void Dazzle(Pawn v)
        {
            if (v == null || v.Dead || !v.Spawned || SeesColours(v)) return;
            if (v.stances != null && v.stances.stunner != null) v.stances.stunner.StunFor(FlashStun, null, false, false, false);
            MoteMaker.ThrowText(v.DrawPos + new Vector3(0f, 0f, 1f), v.Map, "*dazzled*", Flash, 2.5f);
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
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the reef empties*", Shell, 2.5f);
                Messages.Message("Every fish on the blazing reef has gone into the coral at once, and the water between the coral heads stands empty and still. Then, somewhere among them, a crack like a rifle shot." + (r.drivenOff > 0 ? " It has been driven off before. It has not forgotten." : " And another."),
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Smasher comes again" : "The Smasher",
                    (r.scarred
                        ? "Something has come out of the coral again, armoured in every colour of the reef: the Smasher your divers hurt, a crack across its shell that has healed white.\n\n"
                        : "Something has come out of the coral that every mantis shrimp on the reef is a little copy of: a mantis shrimp as long as a boat, armoured green and red and blue, with eyes on stalks that turn on their own and see sixteen colours where we see three. The clubs folded under its head are what cracked every clam on the reef.\n\n")
                    + "It darts in a straight line, faster than anyone can follow: watch for the lane it marks, and do not stand in it. When it strikes, the water boils where the club went through, and a moment after the blow the bubble bursts: get out of the lane, and then get away from where it ended.\n\n"
                    + "Further off, it punches bubbles out in a spiral that closes on whoever it is watching. Close in, the spots on its clubs flash every colour at once: whoever is still near it when they do is dazzled.\n\n"
                    + "It has not come out to be driven off. It fights to the end.",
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

        // THE CAVITATION STORM: lanes of bubbles out in every direction, each bursting outward one after another
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            int f = phase >= 3 ? SigLanesLast : SigLanes;
            float a0 = target != null ? (target.DrawPos - me).AngleFlat() : Rand.Range(0f, 360f);      // the first lane at whoever it is watching
            for (int k = 0; k < f; k++)
            {
                Vector3 dir = Vector3Utility.FromAngleFlat(a0 + k * 360f / f);
                for (int b = 0; b < SigBubbles; b++)
                {
                    Vector3 at = me + dir * (2.5f + b * SigGapOut);
                    m.Blow(PitLeviathanMark.Disc, p, at, at, SigBubbleR, 0f, SigWarn + b * SigStep, DamageDefOf.Blunt, 7, 11, 30, 0f, Bubble, null);
                }
            }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the cavitation storm*", Bubble, 3.5f);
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
                    Messages.Message("The Smasher has gone back into the coral, and after a while the reef's fish come out of it again, one here and one there. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveDart)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Smasher's dart: " + e, 81241420); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            int close = 0;
            foreach (Pawn v in map.mapPawns.FreeColonistsSpawned)
                if (!v.Dead && !v.Downed && (v.DrawPos - p.DrawPos).MagnitudeHorizontal() <= FlashR) close++;
            if (dist > DartFar || (dist > StrikeReach && Rand.Chance(0.25f))) StartDart(map, r, target);
            else if (close >= 2 || (close == 1 && Rand.Chance(0.33f))) StartFlash(map, r);
            else if (dist <= StrikeReach) StartStrike(map, r, target);
            else StartField(map, r, target);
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
                float a = back.AngleFlat() + Rand.Range(-50f, 50f);
                IntVec3 c = (target.DrawPos + Vector3Utility.FromAngleFlat(a) * Rand.Range(2.2f, 3.5f)).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) return c;
            }
            return IntVec3.Invalid;
        }

        void StartDart(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            IntVec3 to = BesideOf(map, p, target);
            if (!to.IsValid) { StartField(map, r, target); return; }
            int warn = Warn(r, DartWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 at = to.ToVector3Shifted(); at.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Lane, p, me, at, DartHalf, 0f, warn, DamageDefOf.Blunt, 10, 16, 30, 0f, Shell, null);
            r.move = MoveDart; r.moveA = at; r.moveFire = Find.TickManager.TicksGame + warn;
            Face(p, at);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its eyes swivel*", Shell, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            Vector3 from = p.DrawPos;
            p.Position = c;
            p.Notify_Teleported(true, false);
            Vector3 d = p.DrawPos - from; float len = d.magnitude;
            for (float t = 0f; len > 0.1f && t <= len; t += 2f) FleckMaker.ThrowAirPuffUp(from + d / len * t, map);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*it darts*", Shell, 3f);
        }

        void StrikeAt(PitLeviathanMap m, Pawn p, Vector3 me, float ang, float len, int warn)
        {
            Vector3 end = me + Vector3Utility.FromAngleFlat(ang) * len;
            m.Blow(PitLeviathanMark.Lane, p, me, end, StrikeHalf, 0f, warn, DamageDefOf.Blunt, 18, 26, 45, 0f, Club, null);
            m.Blow(PitLeviathanMark.Disc, p, end, end, BubbleR, 0f, warn + BubbleLate, DamageDefOf.Blunt, 8, 12, 60, 0f, Bubble, null);
        }

        void StartStrike(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, StrikeWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float len = Mathf.Clamp(dir.magnitude + 1.5f, 3f, StrikeReach + 2f);
            float ang = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat();
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            StrikeAt(m, p, me, ang, len, warn);
            bool two = Enraged(r);
            if (two) StrikeAt(m, p, me, ang + (Rand.Chance(0.5f) ? 22f : -22f), len, warn + SecondLate);
            Face(p, target.DrawPos);
            Hold(p, warn + (two ? SecondLate : 0));
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, two ? "*the one-two*" : "*it cocks its clubs*", Club, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + BubbleLate + (two ? SecondLate : 0);
        }

        void StartField(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, FieldWarn);
            int n = Enraged(r) ? FieldNEnraged : FieldN;
            Vector3 c = target.DrawPos; c.y = 0f;
            float a0 = Rand.Range(0f, 360f), turn = Rand.Chance(0.5f) ? 70f : -70f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int k = 0; k < n; k++)
            {
                float t = (float)k / (n - 1);
                Vector3 at = k == n - 1 ? c : c + Vector3Utility.FromAngleFlat(a0 + turn * k) * (FieldR0 * (1f - t) + 0.6f);
                m.Blow(PitLeviathanMark.Disc, p, at, at, FieldBubbleR, 0f, warn + k * FieldStep, DamageDefOf.Blunt, 5, 9, 25, 0f, Bubble, null);
            }
            Face(p, c);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it punches the water*", Bubble, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + n * FieldStep;
        }

        void StartFlash(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, FlashWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Disc, p, me, me, FlashR, 0f, warn, DamageDefOf.Blunt, 2, 4, 0, 0f, Flash, Dazzle);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the spots on its clubs begin to glow*", Flash, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing club = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(ClubDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                club = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (club == null || !GenPlace.TryPlaceThing(club, at, map, ThingPlaceMode.Near)) club = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "OS_SeaPearl", Rand.RangeInclusive(3, 6));
                Drop(map, at, "Silver", Rand.RangeInclusive(40, 90));
                Drop(map, at, "Gold", Rand.RangeInclusive(4, 10));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the fish come out of the coral*", Shell, 3f);
            Find.LetterStack.ReceiveLetter("The Smasher is dead",
                "It has gone down on the pink sand between two coral heads with its clubs still cocked, and the colours are going out of its shell one at a time, the blue last. The reef's fish are coming out of the coral to look.\n\n"
                + "In it were the pearls of every clam on the reef it ever cracked, and the silver and gold of divers who went too near its burrow."
                + (club != null ? " One of its clubs has come away whole, a fist of shell in every colour the reef has, and it still throws a little light." : "")
                + "\n\nIts flesh is sweet as lobster, and the meat of the clubs is the best of it: crack them and grill them with butter.",
                LetterDefOf.PositiveEvent, club != null ? new LookTargets(club) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
