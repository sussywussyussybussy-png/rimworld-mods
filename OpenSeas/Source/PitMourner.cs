// THE MOURNER (Design/PitLeviathans.md, the forty-eighth natural leviathan; the drowned hall's, 14 Dec). A stonefish as
// big as a plinth: a squat, warty lump of a fish, mottled grey and white and the green of old bronze exactly like the
// weathered marble of the hall, with a great upturned mouth like a slot in a stone, two little eyes set high on top
// and nearly lost in the warts, broad fan pectorals she rests on like folded hands, and along her back thirteen thick
// grooved spines, each with a sac of venom at its root. She sits in the rings of stone divers round the hole, one more
// grey shape among them, so still that the silt settles on her; the stonefish of the hall are hers. Divers who have
// counted the statues in a ring and counted again and got one more call her the Mourner.
//
//  WHY SHE COMES: by herself while divers are in the hall (Drift every check), more at night, eight to four, when the
//    braziers are lit (VigilDrift); sooner when divers take apart the stone divers, the empty plinths, the tablets of
//    names, the braziers, or what the living leave (the votive lamps, the offered helmets, the books of names, the
//    mason's benches) (+TakeBuild; PitSalvage); soonest when they kill a stonefish, one of hers (+KinBuild; FishSwim.cs).
//    At OmenBuild (two less once she has been driven off), the omen: every brazier in the hall gutters at once, and when
//    the flames stand up again every stone diver in the rings has turned its helmet a little, to look not into the hole
//    but at the divers, and one ring has one statue more in it than it had.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE STRIKE: a diver within StrikeReach, three times in five: the fastest thing in the sea; with almost no warning
//      (StrikeWarn), a wide lane from her through the diver and on (bite 14-20, a stun of 40) and at the same moment a
//      disc where the diver stands (the suck of her mouth opening; blunt 6-10, a stun of 30); enraged, a second strike a
//      beat later either side of the first, where a diver would have stepped. Do not be in front of her when she is still.
//    - THE SPINES: a diver within SpineReach, three times in five: she raises her thirteen spines and the venom goes out
//      from her in rings, SpineRings of them, SpineGap apart and a beat apart (stab 8-12, a stun of 50); enraged, a second
//      set filling the gaps of the first after SpineRest. Stand in a gap between two rings; then move.
//    - THE COLONNADE: otherwise: the columns of the hall come down one after another like dominoes: ColLanes lanes along
//      the line from her to the diver, ColGap apart across it, ColLen long, falling a beat apart from one side to the
//      other (blunt 10-16, a stun of 40); enraged, back the other way. Step into a lane that has just fallen.
//  SIGNATURE (the framework's): THE VIGIL: every stone diver within VigilReach of the diver cracks and spines burst out
//    of it (a disc on each, VigilR, stab 10-15, a stun of 50), and where there are fewer than VigilMin stone divers
//    near, a ring of VigilMin false ones round the diver instead; from the second phase her spines go out in rings as
//    well; at her last stand, the strike. Keep away from the statues.
//    She fights to the end (provoked as she comes; the framework will not let her leave once provoked).
//  HER DISHES (PitLeviathanDishes.cs): mourner soup (her flesh boiled down with ginger and old wine until the venom in
//    the spines' roots is cooked to nothing and only the sweetness is left; cooked, a stove too), and for a day its
//    eater feels pain as if through stone (OS_PitMournerNumb: pain x0.8); mourner usuzukuri (her flesh sliced so thin the
//    plate's pattern shows through, laid out in a fan, with her skin blanched and her liver on the side; raw), and for
//    a day its eater has the stillness of stone (OS_PitMournerStill: mental break threshold -0.04).
//  SLAIN: her great upturned mouth and her thirteen spines, set on one of the hall's empty plinths, with a stone diver's
//    helmet in her jaws (OS_PitMournerHead), and what was buried under her in the silt: marble blocks 40-70 (the stone
//    divers she broke to make room), silver 30-60 (the coins the living left), steel 30-50 (the helmets) and gold 5-15
//    (the gilt of the books' clasps).
//
// ErrorOnce 81241730 (the kill, in FishSwim.cs), 81241731 (taken, in PitSalvage), 81241732 (her moves); 81241733 her
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Mourner : PitLeviathan
    {
        public override string Key { get { return "Mourner"; } }
        public override string Biome { get { return "Hall"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Mourner"; } }
        public override string BroodCall { get { return "goes still, and every stonefish in the hall goes still with her"; } }

        public const string FishDef = "Fish_Pit_Mourner", HeadDef = "OS_PitMournerHead", KinFish = "Fish_Pit_Stonefish", Statue = "OS_PitFeature_Statue";
        public const float OmenBuild = 6f, Drift = 0.006f, VigilDrift = 0.01f, TakeBuild = 1f, KinBuild = 0.5f;
        public const float Reach = 42f, StrikeReach = 10f, StrikeHalf = 1.6f, StrikeOver = 4f, StrikeR = 1.8f, StrikeSide = 28f;
        public const float SpineReach = 24f, SpineGap = 3.2f, SpineWidth = 1.6f, SpineFrom = 3f;
        public const float ColGap = 2.4f, ColHalf = 1.0f, ColLen = 14f, VigilReach = 12f, VigilR = 2.2f, VigilRing = 6f;
        public const int MoveGap = 520, MoveGapEnraged = 340;
        public const int StrikeWarn = 45, StrikeBeat = 30;
        public const int SpineWarn = 110, SpineRings = 6, SpineBeat = 14, SpineRest = 50;
        public const int ColWarn = 120, ColLanes = 9, ColBeat = 12;
        public const int SigWarn = 150, VigilMin = 6;
        static readonly Color Marble = new Color(0.85f, 0.85f, 0.82f), Bronze = new Color(0.45f, 0.65f, 0.5f), Venom = new Color(0.75f, 0.9f, 0.35f), Ember = new Color(1f, 0.6f, 0.3f);

        static bool InTheHall(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Hall";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Mourner");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Marble, 3f);
        }

        // From CompPitSalvage: a stone diver, a plinth, a tablet, a brazier, or what the living leave, taken apart.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheHall(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName == "Statue" || defName == "EmptyPlinth" || defName == "NameTablet" || defName == "Brazier" || defName == "BrazierAsh" || defName == "StatueHead" || defName == "HallWreaths" || defName == "VotiveLamps" || defName == "OfferedHelmet" || defName == "BookOfNames" || defName == "MasonsBench")
                Add(map, at, TakeBuild, "*one of the stone divers is facing you*");
        }

        // From FishPawn.Kill: a stonefish, one of hers, killed in the hall.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheHall(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*the braziers gutter*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 20 || h < 4 ? VigilDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the statues are looking*", Marble, 2.5f);
                Messages.Message("Every brazier in the drowned hall has guttered at once, and when the flames stood up again every stone diver in the rings round the hole had turned its helmet a little, to look not down into the hole but at your divers. One of the rings has one statue more in it than it had.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Mourner returns" : "The Mourner",
                    (r.scarred
                        ? "One of the stone divers in the rings is the Mourner again, the marks your divers left still pale in the grey of her, and she has come out of the ring to finish what they started.\n\n"
                        : "One of the stone divers in the rings round the hole is not a stone diver. It moves. It is a fish, a stonefish as big as a plinth: a squat warty lump mottled grey and white and old-bronze green exactly like the weathered marble round her, a great upturned mouth like a slot cut in stone, two little eyes high on top nearly lost in the warts, broad fan fins she rests on like folded hands, and along her back thirteen thick spines, each with its sac of venom. She has sat in the ring so long the silt has settled on her. The stonefish of the hall are hers. Divers will call her the Mourner.\n\n")
                    + "Near, she does not move, and then she has struck, faster than anything in the sea: do not stand in front of her when she is still. Further off, she raises her spines and the venom goes out from her in rings: stand in a gap between two rings, then move. Far off, the columns of the hall come down one after another like dominoes: step into a lane that has just fallen.\n\n"
                    + "When she keeps her vigil, every stone diver near you cracks and spines burst out of it: keep away from the statues.\n\n"
                    + "She has not come to be driven off. She has kept the vigil for every diver on the tablets, and she would like to know why you are not keeping it.",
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

        // THE VIGIL: every stone diver near the diver cracks and spines burst out; then the spines' rings, then the strike
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            int last = Vigil(map, m, p, c, SigWarn);
            if (phase >= 2) last = Mathf.Max(last, Spines(m, p, last + 30, SpineFrom, 0f));
            if (phase >= 3 && target != null) last = Mathf.Max(last, Strike(m, p, target.DrawPos, last + 20, true));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the vigil*", Marble, 3.5f);
        }

        static int Vigil(Map map, PitLeviathanMap m, Pawn p, Vector3 c, int warn)
        {
            ThingDef statue = DefDatabase<ThingDef>.GetNamedSilentFail(Statue);
            var at = new List<Vector3>();
            if (statue != null)
            {
                IntVec3 ci = c.ToIntVec3();
                int R = Mathf.CeilToInt(VigilReach);
                for (int dx = -R; dx <= R; dx++)
                    for (int dz = -R; dz <= R; dz++)
                    {
                        IntVec3 q = new IntVec3(ci.x + dx, 0, ci.z + dz);
                        if (!q.InBounds(map) || dx * dx + dz * dz > VigilReach * VigilReach) continue;
                        Building e = q.GetEdifice(map);
                        if (e != null && e.def == statue) at.Add(q.ToVector3Shifted());
                    }
            }
            if (at.Count < VigilMin)      // too few stone divers near: false ones, in a ring round the diver
            {
                at.Clear();
                float a0 = Rand.Range(0f, 360f);
                for (int k = 0; k < VigilMin + 2; k++) at.Add(c + Vector3Utility.FromAngleFlat(a0 + k * 360f / (VigilMin + 2)) * VigilRing);
            }
            int last = warn;
            for (int i = 0; i < at.Count; i++)
            {
                Vector3 a = at[i]; a.y = 0f;
                int when = warn + (i % 3) * 10;
                m.Blow(PitLeviathanMark.Disc, p, a, a, VigilR, 0f, when, DamageDefOf.Stab, 10, 15, 50, 0f, i % 2 == 0 ? Marble : Venom, null);
                last = Mathf.Max(last, when);
            }
            return last;
        }

        // the strike: almost no warning, a wide lane through the diver and the suck of her mouth where they stand
        static int Strike(PitLeviathanMap m, Pawn p, Vector3 c, int warn, bool twice)
        {
            Vector3 me = p.DrawPos; me.y = 0f; c.y = 0f;
            Vector3 along = c - me; if (along.sqrMagnitude < 0.01f) along = p.Rotation.FacingCell.ToVector3();
            float len = along.magnitude + StrikeOver;
            along = along.normalized;
            m.Blow(PitLeviathanMark.Lane, p, me, me + along * len, StrikeHalf, 0f, warn, DamageDefOf.Bite, 14, 20, 40, 0f, Marble, null);
            m.Blow(PitLeviathanMark.Disc, p, c, c, StrikeR, 0f, warn, DamageDefOf.Blunt, 6, 10, 30, 0f, Venom, null);
            int last = warn;
            if (twice)
            {
                float a = along.AngleFlat();
                foreach (float s in new[] { -StrikeSide, StrikeSide })
                {
                    Vector3 dir = Vector3Utility.FromAngleFlat(a + s);
                    m.Blow(PitLeviathanMark.Lane, p, me, me + dir * len, StrikeHalf, 0f, warn + StrikeBeat, DamageDefOf.Bite, 14, 20, 40, 0f, Bronze, null);
                }
                last = warn + StrikeBeat;
            }
            return last;
        }

        void StartStrike(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int last = Strike(m, p, target.DrawPos, Warn(r, StrikeWarn), Enraged(r));
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*!*", Marble, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the spines: rings of venom going out from her, with gaps between; enraged, a second set filling the gaps
        static int Spines(PitLeviathanMap m, Pawn p, int warn, float from, float shift)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            int last = warn;
            for (int k = 0; k < SpineRings; k++)
            {
                float outer = from + shift + k * SpineGap + SpineWidth;
                int when = warn + k * SpineBeat;
                m.Blow(PitLeviathanMark.Ring, p, me, me, outer, outer - SpineWidth, when, DamageDefOf.Stab, 8, 12, 50, 0f, k % 2 == 0 ? Venom : Bronze, null);
                last = when;
            }
            return last;
        }

        void StartSpines(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, SpineWarn);
            int last = Spines(m, p, warn, SpineFrom, 0f);
            if (Enraged(r)) last = Mathf.Max(last, Spines(m, p, last + SpineRest, SpineFrom, SpineGap * 0.5f));
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*thirteen spines*", Venom, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the colonnade: lanes along the line to the diver, falling one after another across it like dominoes
        void StartColonnade(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 along = Toward(p, c);
            Vector3 across = new Vector3(along.z, 0f, -along.x);
            int warn = Warn(r, ColWarn);
            float half = (ColLanes - 1) * 0.5f;
            int passes = Enraged(r) ? 2 : 1;
            bool fromLeft = Rand.Bool;
            int last = warn;
            for (int pass = 0; pass < passes; pass++)
            {
                for (int i = 0; i < ColLanes; i++)
                {
                    int k = (fromLeft == (pass == 0)) ? i : ColLanes - 1 - i;
                    Vector3 mid = c + across * ((k - half) * ColGap);
                    int when = warn + pass * (ColLanes * ColBeat + 30) + i * ColBeat;
                    m.Blow(PitLeviathanMark.Lane, p, mid - along * (ColLen * 0.5f), mid + along * (ColLen * 0.5f), ColHalf, 0f, when, DamageDefOf.Blunt, 10, 16, 40, 0f, i % 2 == 0 ? Marble : Ember, null);
                    last = Mathf.Max(last, when);
                }
            }
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the colonnade falls*", Marble, 3f);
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
                Drop(map, at, "BlocksMarble", Rand.RangeInclusive(40, 70));
                Drop(map, at, "Silver", Rand.RangeInclusive(30, 60));
                Drop(map, at, "Steel", Rand.RangeInclusive(30, 50));
                Drop(map, at, "Gold", Rand.RangeInclusive(5, 15));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*...*", Marble, 3f);
            Find.LetterStack.ReceiveLetter("The Mourner is still",
                "She settles, and goes still, and goes on being still, and after a while the silt begins to settle on her again; and every stone diver in the rings round the hole, one after another, turns its helmet back to look down into the hole, the way they were.\n\n"
                + "Under where she had sat, in the silt, was what she had kept: marble from the stone divers she broke to make her room, the coins the living left at the statues' feet, helmets, and the gilt off the books' clasps."
                + (head != null ? " Your divers have set her great upturned mouth and her thirteen spines on one of the hall's empty plinths, with a stone diver's helmet in her jaws." : "")
                + "\n\nBoil her long enough with ginger and the venom cooks to nothing and leaves only sweetness; slice her thin enough and you can read the plate through her.",
                LetterDefOf.PositiveEvent, head != null ? new LookTargets(head) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
                    Messages.Message("The Mourner has gone back to her place in a ring of the stone divers and settled there, and gone grey and still, and you cannot now tell which of them she is. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                if (dist <= StrikeReach && Rand.Chance(0.6f)) StartStrike(map, r, target);
                else if (dist <= SpineReach && Rand.Chance(0.6f)) StartSpines(map, r, target);
                else StartColonnade(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Mourner's moves: " + e, 81241732); }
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
