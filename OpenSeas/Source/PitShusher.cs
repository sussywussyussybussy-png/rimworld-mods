// THE SHUSHER (Design/PitLeviathans.md, the thirty-fifth natural leviathan; the drowned library's, 14 Dec). A silverfish
// the length of a tram, living in the stacks of the drowned library and eating them: flat and tapering, scaled all over
// in overlapping silver like a real silverfish, with two long feelers sweeping ahead of it, three long tail filaments
// trailing behind, and fringes of fin along both flanks where a silverfish has legs. It cannot bear a sound. The
// librarians came down to drive it out of the stacks; their desks and ledgers and card catalogues are still down there.
// Divers call it the Shusher.
//
//  WHY IT COMES: by itself while divers are in the drowned library (Drift every check), sooner when they take the
//    librarians' things (a reading desk, a ledger desk, a card catalogue, a book trolley, +TakeBuild; PitSalvage), and
//    soonest when they kill the page lice that eat the books with it (+KinBuild; FishSwim.cs). At OmenBuild (two less once
//    it has been driven off), the omen: every book on every shelf opens and its pages turn by themselves, and from the
//    stacks a long hiss.
//  THE DART (how it moves): a diver further than DartFar and it darts, the way a silverfish does, too fast to see: a
//    straight lane through where they stand and on, and then a second at an angle back across (cut 9-14, a stun of 30),
//    and it is at the end of the second.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - LOOSE PAGES: a diver within PagesReach, three times in five: pages whirl out from it in a spiral of two arms (three
//      enraged), page after page (cut 4-7, a stun of 15): papercuts. Step between the arms.
//    - THE SHUSH: a diver within ShushReach, one time in two: it hisses at them, a fan of hiss from its mouth towards
//      them, every ray of it but one (blunt 2-4, a stun of 120: hushed). Find the quiet ray. Enraged, a second fan.
//    - THE STACKS FALL: otherwise: aisles of shelving across the diver, side by side, and every other one comes down,
//      and then the others (blunt 7-11, a stun of 35), three times (four enraged). Step into the aisle left standing.
//  SIGNATURE (the framework's): THE STACKS COME DOWN: every aisle in the reach, all parallel, comes down in a wave rolling
//    out from it, but for one aisle left standing (blunt 10-15, a stun of 45): find the standing aisle. Enraged, a second
//    wave crosswise, with another aisle standing. At its last stand, loose pages too. It fights to the end (provoked as it
//    comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): shusher silver tempura (strips of it in their silver scales, battered and fried;
//    cooked, a stove too) and for a day its eater learns faster (GlobalLearningFactor +0.3); shusher sashimi (its grey
//    translucent flesh, raw, very cold, in a library hush; raw) and for a day its eater is hard to upset
//    (MentalBreakThreshold -0.08).
//  SLAIN: its three tail filaments, set like quills in a brass inkstand (OS_PitShusherQuills), and what it had eaten
//    the gilt off: silver 25-40, gold 4-8, and a book or two it had not got to yet.
//
// ErrorOnce 81241621 (the kill, in FishSwim.cs), 81241622 (taken, in PitSalvage), 81241623 (the dart); 81241624 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Shusher : PitLeviathan
    {
        public override string Key { get { return "Shusher"; } }
        public override string Biome { get { return "Library"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Shusher"; } }
        public override string BroodCall { get { return "hisses, long, and everything in the stacks that eats books comes out to it"; } }

        public const string FishDef = "Fish_Pit_Shusher", QuillsDef = "OS_PitShusherQuills", KinFish = "Fish_Pit_PageLouse";
        public const float OmenBuild = 6f, Drift = 0.01f, TakeBuild = 1f, KinBuild = 1.5f;
        public const float Reach = 36f, DartFar = 14f, DartHalf = 1.6f, DartOver = 6f, DartBack = 12f, DartTurn = 125f;
        public const float PagesReach = 9f, PageFrom = 2f, PageStep = 0.85f, PageR = 0.95f, PageTurn = 24f;
        public const float ShushReach = 18f, ShushLen = 18f, ShushHalf = 0.9f, ShushSpread = 84f;
        public const float AisleStep = 2.6f, AisleHalf = 1.05f, AisleLen = 22f;
        public const float StacksReach = 16f;
        public const int MoveGap = 520, MoveGapEnraged = 350, DartWarn = 100, DartGap = 30;
        public const int PagesWarn = 80, PageDots = 16, PageTick = 6;
        public const int ShushWarn = 110, ShushRays = 9, ShushAgain = 60;
        public const int AisleWarn = 100, AisleWaves = 3, AisleCount = 7, AisleBeat = 50;
        public const int StacksWarn = 170, StacksStep = 7, StacksAgain = 110;
        const int MoveDart = 1;
        static readonly Color Silver = new Color(0.82f, 0.84f, 0.9f), Ink = new Color(0.2f, 0.22f, 0.32f), Paper = new Color(0.95f, 0.92f, 0.8f), Hush = new Color(0.55f, 0.6f, 0.85f);

        static bool InTheLibrary(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Library";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Shusher");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Hush, 3f);
        }

        // From CompPitSalvage: the librarians' things taken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheLibrary(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "ReadingDesk" && defName != "LedgerDesk" && defName != "CardCatalogue" && defName != "BookTrolley") return;
            Add(map, at, TakeBuild, "*shhh*");
        }

        // From FishPawn.Kill: a page louse, killed in the library.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheLibrary(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*a page turns, somewhere*");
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
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*shhhhhhh*", Hush, 2.5f);
                Messages.Message("In every aisle of the drowned library the books have opened on their shelves, all of them at once, and their pages are turning, slowly, by themselves, as if someone were reading every book in the place. And from somewhere deep in the stacks a long, long hiss: shhhhh.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Shusher comes again" : "The Shusher",
                    (r.scarred
                        ? "It is the Shusher again, come out of the stacks with its scales grown back bright over the wounds your divers gave it. Somebody made a sound.\n\n"
                        : "It comes out of the stacks so fast it is hard to see at first: a silverfish the length of a tram, flat and tapering, scaled all over in overlapping silver that rubs off on the shelves as it goes, two long feelers sweeping ahead of it and three long filaments trailing behind. It lives on the books. It cannot bear a sound. The librarians came down to drive it out, and did not. Divers will call it the Shusher.\n\n")
                    + "Keep away and it darts, the way a silverfish does, too fast to see: straight through where you stand and then back across at an angle. Get off its line, and then off the second.\n\n"
                    + "Near, loose pages whirl out from it in a spiral: step between the arms. Within earshot it hisses at you, a fan of hiss, every ray but one, and the hiss hushes whoever it touches: find the quiet ray. Otherwise the stacks fall round you, every other aisle and then the others: step into the aisle left standing. And when it has had enough, every aisle in the library comes down in a wave, but for one: find it.\n\n"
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

        // THE STACKS COME DOWN: every aisle in the reach in a wave out from it, but for one; enraged, again crosswise
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            float a0 = target != null ? Toward(p, target.DrawPos).AngleFlat() : Rand.Range(0f, 360f);
            int last = Stacks(m, p, a0 + 90f, StacksWarn);
            if (phase >= 2) last = Mathf.Max(last, Stacks(m, p, a0, last + StacksAgain));
            if (phase >= 3) last = Mathf.Max(last, Pages(m, p, StacksWarn + 40, 3, a0));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the stacks come down*", Ink, 3.5f);
        }

        // every aisle across the reach, the aisles running along angle a, falling in a wave out from it, but for one
        static int Stacks(PitLeviathanMap m, Pawn p, float a, int warn)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 along = Vector3Utility.FromAngleFlat(a), across = Vector3Utility.FromAngleFlat(a + 90f);
            int n = Mathf.FloorToInt(StacksReach / AisleStep);
            int standing = Rand.RangeInclusive(1, n) * (Rand.Chance(0.5f) ? 1 : -1);
            int last = warn;
            for (int k = -n; k <= n; k++)
            {
                if (k == standing) continue;
                Vector3 mid = me + across * (k * AisleStep);
                int when = warn + Mathf.Abs(k) * StacksStep;
                m.Blow(PitLeviathanMark.Lane, p, mid - along * StacksReach, mid + along * StacksReach, AisleHalf, 0f, when, DamageDefOf.Blunt, 10, 15, 45, 0f, (k & 1) == 0 ? Ink : Silver, null);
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
                    Messages.Message("The Shusher has darted away into the stacks. The pages have stopped turning. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveDart)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Shusher's dart: " + e, 81241623); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > DartFar && Rand.Chance(0.5f)) StartDart(map, r, target);
            else if (dist <= PagesReach && Rand.Chance(0.6f)) StartPages(map, r, target);
            else if (dist <= ShushReach && Rand.Chance(0.5f)) StartShush(map, r, target);
            else StartAisles(map, r, target);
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

        static IntVec3 Stand(Map map, Vector3 end, Vector3 u, float over)
        {
            for (float back = 0f; back < over; back += 1f)
            {
                IntVec3 q = (end - u * back).ToIntVec3();
                if (q.InBounds(map) && q.Standable(map)) return q;
            }
            return IntVec3.Invalid;
        }

        // the dart: straight through the diver and on, then back across at an angle; it is at the end of the second
        void StartDart(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, DartWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 u = Toward(p, target.DrawPos);
            Vector3 e1 = target.DrawPos + u * DartOver; e1.y = 0f;
            IntVec3 c1 = Stand(map, e1, u, DartOver);
            if (!c1.IsValid) { StartAisles(map, r, target); return; }
            Vector3 s1 = c1.ToVector3Shifted(); s1.y = 0f;
            Vector3 v = Vector3Utility.FromAngleFlat(u.AngleFlat() + (Rand.Chance(0.5f) ? DartTurn : -DartTurn));
            Vector3 e2 = s1 + v * DartBack;
            IntVec3 c2 = Stand(map, e2, v, DartBack);
            Vector3 s2 = c2.IsValid ? c2.ToVector3Shifted() : s1; s2.y = 0f;
            m.Blow(PitLeviathanMark.Lane, p, me + u * 1.5f, s1, DartHalf, 0f, warn, DamageDefOf.Cut, 9, 14, 30, 0f, Silver, null);
            if (c2.IsValid) m.Blow(PitLeviathanMark.Lane, p, s1, s2, DartHalf, 0f, warn + DartGap, DamageDefOf.Cut, 9, 14, 30, 0f, Silver, null);
            r.move = MoveDart; r.moveA = s2; r.moveFire = Find.TickManager.TicksGame + warn + (c2.IsValid ? DartGap : 0);
            Face(p, target.DrawPos);
            Hold(p, warn + DartGap + 20);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*flick*", Silver, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + DartGap + 40;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*there*", Silver, 3f);
        }

        // loose pages: a spiral of arms out from it, page after page; returns the last tick
        static int Pages(PitLeviathanMap m, Pawn p, int warn, int arms, float a0)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            float turn = Rand.Chance(0.5f) ? PageTurn : -PageTurn;
            int last = warn;
            for (int arm = 0; arm < arms; arm++)
                for (int t = 0; t < PageDots; t++)
                {
                    float a = a0 + arm * 360f / arms + t * turn;
                    Vector3 at = me + Vector3Utility.FromAngleFlat(a) * (PageFrom + t * PageStep);
                    int when = warn + t * PageTick;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, PageR, 0f, when, DamageDefOf.Cut, 4, 7, 15, 0f, (t & 1) == 0 ? Paper : Silver, null);
                    last = Mathf.Max(last, when);
                }
            return last;
        }

        void StartPages(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int last = Pages(map.GetComponent<PitLeviathanMap>(), p, Warn(r, PagesWarn), Enraged(r) ? 3 : 2, Rand.Range(0f, 360f));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*rustle*", Paper, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the shush: a fan of hiss towards the diver, every ray but one
        static int Shush(PitLeviathanMap m, Pawn p, Vector3 toward, int warn)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            float a0 = Toward(p, toward).AngleFlat();
            int quiet = Rand.RangeInclusive(1, ShushRays - 2);
            for (int k = 0; k < ShushRays; k++)
            {
                if (k == quiet) continue;
                float a = a0 - ShushSpread / 2f + k * ShushSpread / (ShushRays - 1);
                Vector3 u = Vector3Utility.FromAngleFlat(a);
                m.Blow(PitLeviathanMark.Lane, p, me + u * 1.5f, me + u * ShushLen, ShushHalf, 0f, warn, DamageDefOf.Blunt, 2, 4, 120, 0f, Hush, null);
            }
            return warn;
        }

        void StartShush(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int last = Shush(m, p, target.DrawPos, Warn(r, ShushWarn));
            if (Enraged(r)) last = Shush(m, p, target.DrawPos, last + ShushAgain);
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*SHHHHH*", Hush, 3.5f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the stacks fall: aisles side by side across the diver, every other one, then the others
        void StartAisles(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, AisleWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            float a = Toward(p, c).AngleFlat() + (Rand.Chance(0.5f) ? 0f : 90f);
            Vector3 along = Vector3Utility.FromAngleFlat(a), across = Vector3Utility.FromAngleFlat(a + 90f);
            int waves = Enraged(r) ? AisleWaves + 1 : AisleWaves, last = warn, half = AisleCount / 2;
            for (int b = 0; b < waves; b++)
            {
                int when = warn + b * AisleBeat;
                for (int k = -half; k <= half; k++)
                {
                    if (((k + b) & 1) != 0) continue;
                    Vector3 mid = c + across * (k * AisleStep);
                    m.Blow(PitLeviathanMark.Lane, p, mid - along * AisleLen / 2f, mid + along * AisleLen / 2f, AisleHalf, 0f, when, DamageDefOf.Blunt, 7, 11, 35, 0f, (b & 1) == 0 ? Ink : Silver, null);
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the stacks lean*", Ink, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing quills = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(QuillsDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                quills = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (quills == null || !GenPlace.TryPlaceThing(quills, at, map, ThingPlaceMode.Near)) quills = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Silver", Rand.RangeInclusive(25, 40));
                Drop(map, at, "Gold", Rand.RangeInclusive(4, 8));
                Drop(map, at, "TextBook", Rand.RangeInclusive(1, 2));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*...*", Silver, 3f);
            Find.LetterStack.ReceiveLetter("The Shusher is dead",
                "It lies along an aisle of the drowned library, flat and silver, its feelers gone still, and the silver of its scales is rubbing off on the floor round it like dust. On every shelf the books are closing, one after another, all down the aisles, softly. It is very quiet. It is allowed to be noisy now.\n\n"
                + "In its gut, as it was opened, was the gilt it had eaten off the spines, gone to little beads of gold, the silver off the clasps, and a book or two it had not got to yet."
                + (quills != null ? " Your divers have cut off its three tail filaments and set them in a brass inkstand, like quills." : "")
                + "\n\nIts silver strips fry well in batter; its grey flesh is good raw, very cold.",
                LetterDefOf.PositiveEvent, quills != null ? new LookTargets(quills) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
