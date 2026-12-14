// THE FIRMAMENT (Design/PitLeviathans.md, the fifty-third natural leviathan; the drowned observatory's, 14 Dec). A
// basket star as wide as the dome: a brittle star whose five arms fork, and fork again, and again, into thousands of
// fine curled tips, and every tip lit, faintly, like a star. By day it lies folded up in the dark of the dome like a
// fist; at night it opens and hangs across the whole hall like a net, a sky, and that is what the telescopes were
// always pointing at, in the floor: its reflection. The orrery brittle stars that walk the floor with planets on their
// arms are its brood.
//
//  WHY IT COMES: by itself while divers are in the observatory (Drift every check), more at night (NightDrift, eight in
//    the evening to five in the morning), when it opens; sooner when divers chart a constellation in the floor
//    (+ChartBuild; PitStars.Chart), because what they are charting is it, and it feels itself looked at; sooner when
//    they take apart the telescopes, the floor's lights, the orreries, the chart drawers and chests, the chart tables,
//    the star plates, the lens shards or the dome sheets (+TakeBuild; PitSalvage); soonest when they kill an orrery
//    brittle star, one of its brood (+KinBuild; FishSwim.cs). At OmenBuild (two less once it has been driven off), the
//    omen: every light in the floor goes out at once, and then they come back on one by one from the walls inward, as
//    if something were being drawn across the dome, and every telescope in the hall turns, by itself, to point up.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE ARMS: a diver within ArmReach, three times in five: its five arms sweep the floor round it, five lanes out
//      from it, again and again, each sweep turned ArmTurn degrees on from the last, ArmSweeps of them (enraged,
//      ArmSweepsEnraged) (blunt 8-12, a stun of 30). Walk round with the gap between two arms.
//    - THE CONSTELLATION: a diver within ConstReach, three times in five: points of light flare in the floor round
//      the diver, one under their feet (burn 6-10, a stun of 30), and then the lines of the constellation are drawn
//      between them in order (burn 6-10); enraged, a second constellation after. Step off the point, then off the
//      lines.
//    - THE METEORS: otherwise: a shower of meteors comes down in rows across the diver, MeteorRows of them marching
//      from one side to the other, each row with a gap in it a little to one side of the last (blunt 9-13, a stun of
//      40); enraged, more rows. Step into each gap as the rows come.
//  SIGNATURE (the framework's): THE ECLIPSE: its dark centre comes down over the diver like a black moon (a great disc,
//    blunt 10-15, a stun of 50), and then its corona flares round where the moon was (a ring outside it); from the
//    second phase, a second eclipse beside the first; at its last stand, the constellation after. Step out from under
//    the moon, then back in before the corona.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): star roe gunkan (the gold roe from the root of each of its five arms, raw, in
//    a ring of nori round rice, five to a plate like the points of a star; raw), and for a day its eater sees as the
//    stars do (OS_PitFirmamentSight: sight +0.1); firmament tempura (its fine curled arm tips battered and fried,
//    scattered over a black plate like a night sky; cooked, a stove too), and for a day its eater's mind runs out
//    among the stars (OS_PitFirmamentMind: research +0.12).
//  SLAIN: its disc, dried, with five arms coiled round it into a sphere like an armillary (OS_PitFirmamentSphere), a
//    star chart of a constellation (PitStars.Drop; one the colony has charted, or a nameless one), and what was caught
//    in its arms: steel 40-70 (the brass of the telescopes), gold 8-16 (their fittings), components 3-6 (the orreries'
//    clockwork) and silver 30-50.
//
// ErrorOnce 81241771 (charting, in PitStars), 81241772 (the kill, in FishSwim.cs), 81241773 (taken, in PitSalvage),
// 81241774 (its moves), 81241776 (its chart); 81241775 its dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Firmament : PitLeviathan
    {
        public override string Key { get { return "Firmament"; } }
        public override string Biome { get { return "Stars"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Firmament"; } }
        public override string BroodCall { get { return "lights every one of its thousand tips at once, and the orrery brittle stars come walking in off the floor to it, planets and all"; } }

        public const string FishDef = "Fish_Pit_Firmament", HeadDef = "OS_PitFirmamentSphere", KinFish = "Fish_Pit_OrreryCrab";
        public const float OmenBuild = 6f, Drift = 0.006f, NightDrift = 0.008f, ChartBuild = 1.5f, TakeBuild = 1f, KinBuild = 0.5f;
        public const float Reach = 42f, ArmReach = 13f, ArmLen = 16f, ArmHalf = 0.9f, ArmTurn = 14f;
        public const float ConstReach = 28f, ConstSpread = 6f, ConstPointR = 1.3f, ConstLineHalf = 0.7f;
        public const float MeteorStep = 2.2f, MeteorR = 1.1f, MeteorRowGap = 2.6f;
        public const float MoonR = 5.5f, CoronaR = 9f;
        public const int MoveGap = 520, MoveGapEnraged = 340;
        public const int ArmWarn = 70, ArmSweeps = 6, ArmSweepsEnraged = 9, ArmBeat = 14;
        public const int ConstWarn = 80, ConstPoints = 6, ConstBeat = 36;
        public const int MeteorWarn = 80, MeteorRows = 7, MeteorRowsEnraged = 10, MeteorWidth = 5, MeteorBeat = 16;
        public const int SigWarn = 140, CoronaBeat = 40;
        static readonly Color Starlight = new Color(0.85f, 0.9f, 1f), Arm = new Color(0.75f, 0.55f, 0.35f), Meteor = new Color(1f, 0.6f, 0.3f), Moon = new Color(0.2f, 0.2f, 0.3f), Corona = new Color(1f, 0.95f, 0.7f);

        static bool InTheObservatory(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Stars";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Firmament");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Starlight, 3f);
        }

        // From PitStars.Chart: a diver has charted a constellation in the floor, and what they were looking at was it.
        public static void Looked(Map map, IntVec3 at)
        {
            if (!InTheObservatory(map)) return;
            Add(map, at, ChartBuild, "*something in the dome looks back*");
        }

        // From CompPitSalvage: anything of the observatory's taken apart.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheObservatory(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName == "Telescope" || defName == "FloorStar" || defName == "Orrery" || defName == "StarChartDrawers" || defName == "ChartChest"
                || defName == "StarChartTable" || defName == "StarPlates" || defName == "LensShards" || defName == "DomeSheets")
                Add(map, at, TakeBuild, "*a light in the floor goes out*");
        }

        // From FishPawn.Kill: an orrery brittle star, one of its brood, killed in the observatory.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheObservatory(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*the dome creaks*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 20 || h < 5 ? NightDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the lights go out*", Starlight, 2.5f);
                Messages.Message("Every light in the floor of the drowned observatory has gone out at once, and now they are coming back on, one by one, from the walls inward, as if something were being drawn slowly across the dome. And every telescope in the hall has turned, by itself, on its tripod, to point up.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Firmament returns" : "The Firmament",
                    (r.scarred
                        ? "The Firmament has come down out of the dome again, its broken arms grown back finer and paler, and darker gaps in its sky where your divers put its stars out.\n\n"
                        : "Down out of the dark of the dome has come a basket star as wide as the hall: a brittle star whose five arms fork, and fork again, and again, into thousands of fine curled tips, and every tip lit, faintly, like a star. It hung up there across the dome like a net, a sky, all along, and the lights in the floor were its reflection, and that is what the telescopes were always pointing at. The orrery brittle stars are its brood. Divers will call it the Firmament.\n\n")
                    + "Near, its five arms sweep the floor round it, again and again, each sweep a little further round: walk round with the gap between two arms. Further off, points of light flare in the floor round you and then the lines are drawn between them: step off the point, then off the lines. Far off, meteors come down across you in rows: step into each gap as the rows come.\n\n"
                    + "When it brings down the eclipse, its black centre comes down over you like a moon and then its corona flares round where it was: step out from under the moon, then back in before the corona.\n\n"
                    + "It has not come to be driven off. You have been looking at it for a long time. Now it is looking at you.",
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

        // THE ECLIPSE: the black moon over the diver, then its corona round it; a second beside it; the constellation after
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            int last = Eclipse(m, p, c, SigWarn);
            if (phase >= 2) last = Mathf.Max(last, Eclipse(m, p, c + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * (MoonR + 1f), last + 20));
            if (phase >= 3) last = Mathf.Max(last, Constellation(m, p, c, last + 30, false));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*an eclipse*", Corona, 3.5f);
        }

        static int Eclipse(PitLeviathanMap m, Pawn p, Vector3 c, int warn)
        {
            m.Blow(PitLeviathanMark.Disc, p, c, c, MoonR, 0f, warn, DamageDefOf.Blunt, 10, 15, 50, 0f, Moon, null);
            m.Blow(PitLeviathanMark.Ring, p, c, c, CoronaR, MoonR, warn + CoronaBeat, DamageDefOf.Burn, 10, 15, 50, 0f, Corona, null);
            return warn + CoronaBeat;
        }

        // the arms: five lanes out from it, sweep after sweep, each turned on from the last
        void StartArms(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            int sweeps = Enraged(r) ? ArmSweepsEnraged : ArmSweeps;
            int warn = Warn(r, ArmWarn);
            int last = warn;
            float a0 = Toward(p, target.DrawPos).AngleFlat() + 36f;      // the diver starts in a gap
            float dir = Rand.Chance(0.5f) ? 1f : -1f;
            for (int k = 0; k < sweeps; k++)
            {
                int when = warn + k * ArmBeat;
                for (int i = 0; i < 5; i++)
                {
                    Vector3 d = Vector3Utility.FromAngleFlat(a0 + dir * k * ArmTurn + i * 72f);
                    m.Blow(PitLeviathanMark.Lane, p, me + d * 1.5f, me + d * ArmLen, ArmHalf, 0f, when, DamageDefOf.Blunt, 8, 12, 30, 0f, Arm, null);
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the arms sweep*", Arm, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the constellation: points of light round the diver, one under them, then the lines drawn between them in order
        static int Constellation(PitLeviathanMap m, Pawn p, Vector3 c, int warn, bool twice)
        {
            int last = warn;
            for (int rep = 0; rep < (twice ? 2 : 1); rep++)
            {
                int w = warn + rep * (ConstBeat * 2 + 10);
                List<Vector3> pts = new List<Vector3>();
                pts.Add(c);
                for (int i = 1; i < ConstPoints; i++)
                    pts.Add(c + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(2.5f, ConstSpread));
                for (int i = 0; i < pts.Count; i++)
                    m.Blow(PitLeviathanMark.Disc, p, pts[i], pts[i], ConstPointR, 0f, w, DamageDefOf.Burn, 6, 10, 30, 0f, Starlight, null);
                for (int i = 0; i + 1 < pts.Count; i++)
                    m.Blow(PitLeviathanMark.Lane, p, pts[i], pts[i + 1], ConstLineHalf, 0f, w + ConstBeat, DamageDefOf.Burn, 6, 10, 30, 0f, Starlight, null);
                last = w + ConstBeat;
            }
            return last;
        }

        void StartConstellation(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            int last = Constellation(m, p, c, Warn(r, ConstWarn), Enraged(r));
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the lights flare*", Starlight, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the meteors: rows of discs marching across the diver, each with a gap a little to one side of the last
        void StartMeteors(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 along = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f));
            Vector3 across = new Vector3(along.z, 0f, -along.x);
            int rows = Enraged(r) ? MeteorRowsEnraged : MeteorRows;
            int warn = Warn(r, MeteorWarn);
            int last = warn, gap = 0;
            for (int k = 0; k < rows; k++)
            {
                Vector3 o = c + along * ((k - (rows - 1) * 0.5f) * MeteorRowGap);
                int when = warn + k * MeteorBeat;
                gap = Mathf.Clamp(gap + (Rand.Chance(0.5f) ? 1 : -1), -MeteorWidth + 1, MeteorWidth - 1);
                for (int i = -MeteorWidth; i <= MeteorWidth; i++)
                {
                    if (i == gap) continue;
                    Vector3 at = o + across * (i * MeteorStep);
                    m.Blow(PitLeviathanMark.Disc, p, at, at, MeteorR, 0f, when, DamageDefOf.Blunt, 9, 13, 40, 0f, Meteor, null);
                }
                last = when;
            }
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*meteors*", Meteor, 3f);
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
                Drop(map, at, "Steel", Rand.RangeInclusive(40, 70));
                Drop(map, at, "Gold", Rand.RangeInclusive(8, 16));
                Drop(map, at, "ComponentIndustrial", Rand.RangeInclusive(3, 6));
                Drop(map, at, "Silver", Rand.RangeInclusive(30, 50));
                try
                {
                    List<string> known = new List<string>();
                    for (int i = 0; i < PitStars.Constellations.Length; i++) if (PitStars.Known(PitStars.Constellations[i])) known.Add(PitStars.Constellations[i]);
                    PitStars.Drop(known.Count > 0 ? known.RandomElement() : null, at, map);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Firmament's chart: " + e, 81241776); }
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the stars go out*", Starlight, 3f);
            Find.LetterStack.ReceiveLetter("The Firmament has fallen",
                "It has come down on the floor of the observatory with its arms folding in over it like a fist closing, and its thousand tips have gone out, one after another, and the lights in the floor with them, all but a few. In the dark the telescopes have turned back, slowly, by themselves, to point down again.\n\n"
                + "Out of its arms has come all it caught: brass off the telescopes and gold off their fittings, the clockwork of orreries, silver, and a star chart, rolled tight, that it seems to have kept."
                + (head != null ? " Your divers have dried its disc and coiled its arms round it into a sphere, like an armillary, to bring home." : "")
                + "\n\nEat its roe raw and you will see, for a day, as the stars see; eat its arm tips fried and your mind will run out among them.",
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
                    Messages.Message("The Firmament has drawn itself back up into the dark of the dome, and the lights in the floor have settled. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                if (dist <= ArmReach && Rand.Chance(0.6f)) StartArms(map, r, target);
                else if (dist <= ConstReach && Rand.Chance(0.6f)) StartConstellation(map, r, target);
                else StartMeteors(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Firmament's moves: " + e, 81241774); }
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
