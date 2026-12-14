// THE KNELL (Design/PitLeviathans.md, the fortieth natural leviathan; the field of bells', 14 Dec). A jellyfish whose
// bell is a vast old cast-iron diving bell, domed and riveted in bands, green with verdigris and red with rust, three
// round portholes in it lit a faint drowned green from inside where the crew's air is still trapped; under its rim a
// frill of pale oral arms and a ring of long stinging tentacles trailing like bell ropes, two of the field's old chains
// and an air hose tangled in among them, and hanging out of the middle its clapper, a great knot of bronze-green
// stinging flesh. When it moves it rings. Divers call it the Knell.
//
//  WHY IT COMES: by itself while divers are on the field of bells (Drift every check, more at night, NightDrift, and more
//    again at the three hours the bells were rung for, AngelusDrift: six, noon and six), sooner when they strip the
//    field's diving bells and upright bells (its own kind, taken apart; +TakeBuild; PitSalvage), and soonest when they
//    kill the bell ringers, the great grouper that knock the bells at night, which ring for it (+KinBuild; FishSwim.cs).
//    At OmenBuild (two less once it has been driven off), the omen: every bell on the field rings once, by itself, at
//    the same moment, and is still.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE TOLL: a diver within TollReach, three times in five: it rings, and the sound goes out from it in rings, one
//      after another, TollRings of them (one more enraged; blunt 6-9, a stun of 40). Step out across each as it passes,
//      or get out past the last.
//    - THE CHANGES: a diver within ChangeReach, three times in five: six bells' places in a row across the diver, and
//      they are rung in changes, the plain hunt: each place struck once a change, the order shifting place by place
//      every change, ChangeRows changes (one more enraged; blunt 7-11, a stun of 25). Watch the order; stand where the
//      stroke has just been.
//    - THE BELL COMES DOWN: otherwise: one of the field's old bells comes down on its chain on the diver (blunt 10-15, a
//      stun of 35), and the shock goes out round it a moment later. Enraged, two more after, either side.
//  SIGNATURE (the framework's): NINE TAILORS, the strokes they tolled for the dead: nine strokes, each a ring of
//    TailorSpokes ropes of sound straight out from it (one more at each phase after the first), each stroke turned half a
//    gap from the last, so the safe places swap every stroke: step sideways between them. At its last stand, the toll too.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): knell nabe (the bell's flesh simmered with tofu and greens in a riveted iron pot,
//    a disc of the clapper in the middle; cooked, a stove too) and for a day its eater is steadied, the way a bell's long
//    hum steadies a congregation (OS_PitKnellHum: mental break threshold -0.06); knell kurage (the bell's flesh raw, cut
//    into crisp strips with ponzu and sesame in a bronze bowl; raw) and for a day its eater moves to the beat of it
//    (OS_PitKnellBeat: move speed +0.3).
//  SLAIN: its clapper, cured hard, hung in a little oak bell frame as a plaque (OS_PitKnellClapper), and what had
//    settled inside the bell: steel 30-50 (its iron), gold 5-12 (the crew's rings), components 2-4 (the air pump).
//
// ErrorOnce 81241661 (the kill, in FishSwim.cs), 81241662 (taken, in PitSalvage), 81241663 (its moves); 81241664 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Knell : PitLeviathan
    {
        public override string Key { get { return "Knell"; } }
        public override string Biome { get { return "BellField"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Knell"; } }
        public override string BroodCall { get { return "tolls once, long, and everything on the field of bells comes to the sound"; } }

        public const string FishDef = "Fish_Pit_Knell", ClapperDef = "OS_PitKnellClapper", KinFish = "Fish_Pit_BellRinger";
        public const float OmenBuild = 6f, Drift = 0.006f, NightDrift = 0.008f, AngelusDrift = 0.03f, TakeBuild = 1f, KinBuild = 1.4f;
        public const float Reach = 40f, TollReach = 11f, TollFrom = 3.5f, TollStep = 3.6f, TollBand = 1.2f;
        public const float ChangeReach = 20f, ChangeGap = 2.6f, ChangeR = 1.3f;
        public const float BellR = 3.8f, ShockOut = 6.6f, BellSide = 5f;
        public const float SpokeLen = 24f, SpokeHalf = 0.9f;
        public const int MoveGap = 520, MoveGapEnraged = 340;
        public const int TollWarn = 80, TollRings = 4, TollBeat = 18;
        public const int ChangeWarn = 90, ChangePlaces = 6, ChangeRows = 3, ChangeBeat = 9;
        public const int BellWarn = 100, ShockLag = 20, SideLag = 32;
        public const int SigWarn = 140, Tailors = 9, TailorSpokes = 6, TailorBeat = 34;
        static readonly Color Iron = new Color(0.55f, 0.62f, 0.58f), Verdigris = new Color(0.45f, 0.8f, 0.65f), Sound = new Color(0.85f, 0.9f, 0.95f), Bronze = new Color(0.8f, 0.62f, 0.3f);

        static bool AtTheBells(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "BellField";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Knell");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Sound, 3f);
        }

        // From CompPitSalvage: one of its kind taken apart.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!AtTheBells(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "DivingBell" && defName != "UprightBell") return;
            Add(map, at, TakeBuild, "*a bell hums*");
        }

        // From FishPawn.Kill: a bell ringer, which rings for it, killed on the field.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!AtTheBells(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*a bell answers*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 18 || h < 6 ? NightDrift : 0f) + (h == 6 || h == 12 || h == 18 ? AngelusDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*DONG*", Sound, 2.5f);
                Messages.Message("Every bell on the field of bells has rung once, by itself, at the same moment: the diving bells on their sides, the upright ones, the little ones on the chains, all together, one note, and then all still. Nothing touched them. Something under the field has moved.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Knell rings again" : "The Knell",
                    (r.scarred
                        ? "It is the Knell again, a porthole of its bell starred where your divers broke it, and the note it rings the flatter for the crack. Somebody has been stripping the bells.\n\n"
                        : "It comes up off the field like a bell being hauled: a jellyfish whose bell is a vast old iron diving bell, riveted and green with verdigris, three portholes in it lit from inside where the crew's air is still trapped, a ring of long tentacles trailing under it like bell ropes with old chains tangled in them, and hanging out of the middle its clapper, a knot of stinging flesh as big as a man. When it moves, it rings. Divers will call it the Knell.\n\n")
                    + "Near, it tolls, and the sound goes out from it in rings: step out across each as it passes. Further off, it rings the changes on six places in a row across you, the order shifting every change: watch the order, and stand where the stroke has just been. And far off, one of the field's old bells comes down on its chain on you, and the shock goes out round it after: move.\n\n"
                    + "When it has had enough it tolls nine tailors, the strokes rung for the dead, nine rings of ropes of sound straight out from it, each turned half a gap from the last: step sideways between them.\n\n"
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

        static void Spoke(PitLeviathanMap m, Pawn p, float a, int when, Color col)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 u = Vector3Utility.FromAngleFlat(a);
            m.Blow(PitLeviathanMark.Lane, p, me + u * 2f, me + u * SpokeLen, SpokeHalf, 0f, when, DamageDefOf.Blunt, 6, 10, 25, 0f, col, null);
        }

        // NINE TAILORS: nine strokes, each a ring of ropes of sound, each turned half a gap from the last
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            int spokes = TailorSpokes + Mathf.Max(0, phase - 1);
            float gap = 360f / spokes;
            float start = target != null ? Toward(p, target.DrawPos).AngleFlat() : Rand.Range(0f, 360f);
            int last = SigWarn;
            for (int s = 0; s < Tailors; s++)
            {
                int when = SigWarn + s * TailorBeat;
                float off = (s % 2 == 0) ? 0f : gap / 2f;
                for (int k = 0; k < spokes; k++) Spoke(m, p, start + off + k * gap, when, (s % 2 == 0) ? Sound : Bronze);
                last = when;
            }
            if (phase >= 3) last = Mathf.Max(last, Toll(m, p, last + 30, TollRings));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*nine tailors*", Sound, 3.5f);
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
                    Messages.Message("The Knell has sunk back down under the field of bells. The bells are still. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                if (dist <= TollReach && Rand.Chance(0.6f)) StartToll(map, r);
                else if (dist <= ChangeReach && Rand.Chance(0.6f)) StartChanges(map, r, target);
                else StartBell(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Knell's moves: " + e, 81241663); }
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

        // the toll: rings going out from it, one after another
        static int Toll(PitLeviathanMap m, Pawn p, int warn, int rings)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            int last = warn;
            for (int k = 0; k < rings; k++)
            {
                float rad = TollFrom + k * TollStep;
                int when = warn + k * TollBeat;
                m.Blow(PitLeviathanMark.Ring, p, me, me, rad + TollBand, Mathf.Max(0.5f, rad - TollBand), when, DamageDefOf.Blunt, 6, 9, 40, 0f, Sound, null);
                last = when;
            }
            return last;
        }

        void StartToll(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            int last = Toll(map.GetComponent<PitLeviathanMap>(), p, Warn(r, TollWarn), Enraged(r) ? TollRings + 1 : TollRings);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*DOOONG*", Sound, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the changes: six places in a row across the diver, rung in the plain hunt
        void StartChanges(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, ChangeWarn), last = warn;
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 along = Toward(p, c);
            Vector3 across = new Vector3(along.z, 0f, -along.x);
            int[] order = new int[ChangePlaces];
            for (int i = 0; i < ChangePlaces; i++) order[i] = i;
            int rows = Enraged(r) ? ChangeRows + 1 : ChangeRows;
            for (int row = 0; row < rows; row++)
            {
                for (int i = 0; i < ChangePlaces; i++)
                {
                    int place = order[i];
                    Vector3 at = c + across * ((place - (ChangePlaces - 1) / 2f) * ChangeGap);
                    int when = warn + (row * ChangePlaces + i) * ChangeBeat;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, ChangeR, 0f, when, DamageDefOf.Blunt, 7, 11, 25, 0f, (row & 1) == 0 ? Bronze : Verdigris, null);
                    last = when;
                }
                // the plain hunt: after rows 1, 3, ... swap the places in pairs (1 2)(3 4)(5 6); after rows 2, 4, ... (2 3)(4 5)
                for (int i = (row % 2 == 0 ? 0 : 1); i + 1 < ChangePlaces; i += 2) { int t = order[i]; order[i] = order[i + 1]; order[i + 1] = t; }
            }
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the changes*", Bronze, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        static void Drop(PitLeviathanMap m, Pawn p, Vector3 at, int when)
        {
            m.Blow(PitLeviathanMark.Disc, p, at, at, BellR, 0f, when, DamageDefOf.Blunt, 10, 15, 35, 0f, Iron, null);
            m.Blow(PitLeviathanMark.Ring, p, at, at, ShockOut, BellR, when + ShockLag, DamageDefOf.Blunt, 5, 8, 30, 0f, Sound, null);
        }

        // the bell comes down: one of the field's old bells, on its chain, on the diver; enraged, two more either side
        void StartBell(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, BellWarn);
            Vector3 c = target.DrawPos; c.y = 0f;
            Drop(m, p, c, warn);
            int last = warn + ShockLag;
            if (Enraged(r))
            {
                Vector3 side = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f));
                Drop(m, p, c + side * BellSide, warn + SideLag);
                Drop(m, p, c - side * BellSide, warn + SideLag * 2);
                last = warn + SideLag * 2 + ShockLag;
            }
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*a chain runs out*", Iron, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing clapper = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(ClapperDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                clapper = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (clapper == null || !GenPlace.TryPlaceThing(clapper, at, map, ThingPlaceMode.Near)) clapper = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Steel", Rand.RangeInclusive(30, 50));
                Drop(map, at, "Gold", Rand.RangeInclusive(5, 12));
                Drop(map, at, "ComponentIndustrial", Rand.RangeInclusive(2, 4));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*...*", Sound, 3f);
            Find.LetterStack.ReceiveLetter("The Knell has rung its last",
                "It comes down on the field the way a bell comes down when the rope breaks, rim first, and rings as it lands, one long note that goes out over the whole field and on and on, getting quieter, and every bell on the field hums with it until it is gone. The green goes out of its portholes one by one. The air that was in it goes up in one great silver bubble.\n\n"
                + "Inside the bell, as it was opened, was what had settled there: the iron of it, a little handful of gold rings off the crew who went down in it, and the old brass air pump, still sound."
                + (clapper != null ? " Your divers have cured its clapper hard and hung it in a little oak bell frame, as a plaque." : "")
                + "\n\nIts flesh is fit for a nabe, simmered in an iron pot with tofu and greens; or raw, in crisp strips with ponzu, the way jellyfish is eaten.",
                LetterDefOf.PositiveEvent, clapper != null ? new LookTargets(clapper) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
