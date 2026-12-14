// THE OLD LIGHT (Design/PitLeviathans.md, the thirty-ninth natural leviathan; the drowned lighthouse's, 14 Dec). A
// giant squid that stands up on its arms in the drowned lighthouse's rocks as tall as the tower, its mantle banded red
// and white like the tower itself, its fins at the top spread like the lantern room's roof, and under them its one great
// eye, a lens ringed in glass like the lighthouse's own Fresnel lens, with the lamp in it: when it turns, its beam
// sweeps the rocks. It has kept the light since the light went under. Divers call it the Old Light.
//
//  WHY IT COMES: by itself while divers are on the drowned lighthouse layer (Drift every check, more at night, NightDrift,
//    and more again in the hours a keeper lit the lamp, LampDrift, dusk, 18:00 to 21:00), sooner when they take the
//    lighthouse's oil cans and lantern panes (the light is being let go out; +TakeBuild; PitSalvage), and soonest when
//    they kill the wrecker anglers, whose false lights it hunts and which only it may kill (+KinBuild; FishSwim.cs). At
//    OmenBuild (two less once it has been driven off), the omen: the dead lamp at the top of the drowned tower turns, once,
//    and a beam goes round the layer.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE SWEEP: a diver further than SweepFar, three times in five: its eye turns, and the beam sweeps round through an
//      arc SweepArc wide (SweepArcEnraged enraged) centred on the diver, a lane out from it at every SweepStep degrees,
//      one after another (burn 6-10, a stun of 20). Get behind where it started, or close in under it.
//    - THE WRECKERS' LIGHTS: a diver within WreckReach, three times in five: false lights round the diver in a ring,
//      FalseCount of them with one dark, and a moment later the rocks the false lights were luring them on to, under
//      the diver (blunt 8-12, a stun of 25). Wait for the ring, then out through the dark one, quick. Enraged, a second,
//      wider ring after, its dark light elsewhere.
//    - THE FOGHORN: otherwise: the horn, HornRings rings of sound that come in from far out towards it, slow and wide
//      (blunt 5-8, a stun of 45). Step out across each as it passes.
//  SIGNATURE (the framework's): THE LIGHT IS LIT: the lamp goes all the way round, LitBeams beams evenly spaced (one
//    more at each phase after the first), turning a full turn about it, one step every LitBeat ticks: walk round with
//    the dark between them. At its last stand, the foghorn too. It fights to the end (provoked as it comes; the
//    framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): old light ikayaki (rings of it grilled on skewers and brushed with soy; cooked, a
//    stove too) and for a day its eater keeps the night watch (OS_PitOldLightWatch: tires at three fifths the rate); old
//    light ika somen (its mantle cut raw into threads as fine as rays of light; raw) and for a day its eater has its eye
//    (OS_PitOldLightEye: Sight +0.12).
//  SLAIN: its lens, the great eye ringed in glass, still lit a little, mounted on a lamp stand as a plaque
//    (OS_PitOldLightLens), and what had settled in its gut from the lighthouse: steel 20-40 (the lantern's frame),
//    silver 20-40 (the keeper's brass and plate), chemfuel 20-40 (lamp oil).
//
// ErrorOnce 81241654 (the kill, in FishSwim.cs), 81241655 (taken, in PitSalvage), 81241656 (its moves); 81241657 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class OldLight : PitLeviathan
    {
        public override string Key { get { return "OldLight"; } }
        public override string Biome { get { return "Lighthouse"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Old Light"; } }
        public override string BroodCall { get { return "turns its beam full on the dark, and everything that comes to a light comes to it"; } }

        public const string FishDef = "Fish_Pit_OldLight", LensDef = "OS_PitOldLightLens", KinFish = "Fish_Pit_WreckerAngler";
        public const float OmenBuild = 6f, Drift = 0.006f, NightDrift = 0.008f, LampDrift = 0.02f, TakeBuild = 1f, KinBuild = 1.4f;
        public const float Reach = 40f, SweepFar = 9f, BeamLen = 26f, BeamHalf = 0.9f, SweepArc = 140f, SweepArcEnraged = 220f, SweepStep = 10f;
        public const float WreckReach = 12f, FalseRad = 5f, FalseR = 1.3f, RockR = 3.4f, WideRad = 9f;
        public const float HornFrom = 19f, HornStep = 3.6f, HornBand = 1.2f;
        public const float LitStep = 9f;
        public const int MoveGap = 520, MoveGapEnraged = 340;
        public const int SweepWarn = 90, SweepBeat = 5;
        public const int WreckWarn = 90, FalseCount = 9, RockLag = 55, WideLag = 35;
        public const int HornWarn = 80, HornRings = 5, HornBeat = 20;
        public const int SigWarn = 140, LitBeams = 2, LitBeat = 6;
        static readonly Color Beam = new Color(1f, 0.95f, 0.7f), Red = new Color(0.85f, 0.2f, 0.2f), Fog = new Color(0.8f, 0.85f, 0.9f), FalseLight = new Color(1f, 0.75f, 0.3f), Rock = new Color(0.35f, 0.33f, 0.32f);

        static bool AtTheLighthouse(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Lighthouse";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("OldLight");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Beam, 3f);
        }

        // From CompPitSalvage: the light being let go out.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!AtTheLighthouse(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "OilCans" && defName != "LanternPane") return;
            Add(map, at, TakeBuild, "*the light flickers*");
        }

        // From FishPawn.Kill: a wrecker angler, a false light it hunts, killed at the lighthouse.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!AtTheLighthouse(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*a beam goes round*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 18 || h < 6 ? NightDrift : 0f) + (h >= 18 && h < 21 ? LampDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the beam goes over*", Beam, 2.5f);
                Messages.Message("At the top of the drowned lighthouse the dead lamp has turned, once, all the way round, and a beam has gone out over the rocks and past every diver on the layer and on into the dark. It has not turned again. Something down among the rocks has its eye open.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Old Light is lit again" : "The Old Light",
                    (r.scarred
                        ? "It is the Old Light again, one of the glass rings of its eye cracked where your divers broke it, and the beam out of it the brighter for the crack. Somebody has been letting the light go out.\n\n"
                        : "It stands up out of the rocks on its arms as tall as the tower: a giant squid, its mantle banded red and white like the lighthouse itself, its fins spread at the top like the lantern room's roof, and under them its one great eye, ringed in glass like a lighthouse lens, and the lamp in it, lit. It has kept the light since the light went under. Divers will call it the Old Light.\n\n")
                    + "Keep away from it and it turns its eye on you, and the beam sweeps round through you: get behind where it started, or close in under it, where the beam passes over.\n\n"
                    + "Near, the wreckers' lights come up round you in a ring, one of them dark, and then the rocks they were luring you on to: wait for the ring, then out through the dark one, quick. The foghorn's rings come in from far out towards it: step out across each as it passes. And when it has had enough the light is lit, and the beams go all the way round: walk round with the dark between them.\n\n"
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

        // a beam out from it at angle a, from its eye out BeamLen
        static void Ray(PitLeviathanMap m, Pawn p, float a, int when, int dmin, int dmax, int stun, Color col)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 u = Vector3Utility.FromAngleFlat(a);
            m.Blow(PitLeviathanMark.Lane, p, me + u * 1.5f, me + u * BeamLen, BeamHalf, 0f, when, DamageDefOf.Burn, dmin, dmax, stun, 0f, col, null);
        }

        // THE LIGHT IS LIT: beams evenly spaced, a full turn round it
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            int beams = LitBeams + Mathf.Max(0, phase - 1);
            float start = target != null ? Toward(p, target.DrawPos).AngleFlat() + 180f / beams : Rand.Range(0f, 360f);
            float dir = Rand.Bool ? 1f : -1f;
            int steps = Mathf.RoundToInt(360f / LitStep);
            int last = SigWarn;
            for (int s = 0; s < steps; s++)
            {
                int when = SigWarn + s * LitBeat;
                for (int b = 0; b < beams; b++) Ray(m, p, start + dir * s * LitStep + b * 360f / beams, when, 6, 10, 20, (b & 1) == 0 ? Beam : Red);
                last = when;
            }
            if (phase >= 3) last = Mathf.Max(last, Horn(m, p, last + 30, HornRings));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the light is lit*", Beam, 3.5f);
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
                    Messages.Message("The Old Light has gone down among the rocks. The lamp at the top of the drowned tower is dark. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                if (dist > SweepFar && Rand.Chance(0.6f)) StartSweep(map, r, target);
                else if (dist <= WreckReach && Rand.Chance(0.6f)) StartWreckers(map, r, target);
                else if (Rand.Chance(0.5f)) StartHorn(map, r);
                else StartSweep(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Old Light's moves: " + e, 81241656); }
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

        // the sweep: the beam round through an arc centred on the diver, one lane at every step
        void StartSweep(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, SweepWarn), last = warn;
            float arc = Enraged(r) ? SweepArcEnraged : SweepArc;
            float mid = Toward(p, target.DrawPos).AngleFlat(), dir = Rand.Bool ? 1f : -1f;
            int steps = Mathf.RoundToInt(arc / SweepStep);
            for (int s = 0; s <= steps; s++)
            {
                int when = warn + s * SweepBeat;
                Ray(m, p, mid + dir * (s * SweepStep - arc / 2f), when, 6, 10, 20, Beam);
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the eye turns*", Beam, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // a ring of n false lights round c at radius rad, one of them dark (the gap)
        static void Ring(PitLeviathanMap m, Pawn p, Vector3 c, float rad, int n, int gap, int when)
        {
            float a0 = Rand.Range(0f, 360f);
            for (int k = 0; k < n; k++)
            {
                if (k == gap) continue;
                Vector3 at = c + Vector3Utility.FromAngleFlat(a0 + k * 360f / n) * rad;
                m.Blow(PitLeviathanMark.Disc, p, at, at, FalseR, 0f, when, DamageDefOf.Blunt, 8, 12, 25, 0f, FalseLight, null);
            }
        }

        // the wreckers' lights: a ring of false lights round the diver, one dark, and then the rocks under them
        void StartWreckers(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, WreckWarn);
            Vector3 c = target.DrawPos; c.y = 0f;
            Ring(m, p, c, FalseRad, FalseCount, Rand.Range(0, FalseCount), warn);
            int last = warn + RockLag;
            m.Blow(PitLeviathanMark.Disc, p, c, c, RockR, 0f, last, DamageDefOf.Blunt, 10, 14, 30, 0f, Rock, null);
            if (Enraged(r))
            {
                last += WideLag;
                Ring(m, p, c, WideRad, FalseCount + 4, Rand.Range(0, FalseCount + 4), last);
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*false lights*", FalseLight, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the foghorn: rings that come in from far out towards it
        static int Horn(PitLeviathanMap m, Pawn p, int warn, int rings)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            int last = warn;
            for (int k = 0; k < rings; k++)
            {
                float rad = Mathf.Max(2.5f, HornFrom - k * HornStep);
                int when = warn + k * HornBeat;
                m.Blow(PitLeviathanMark.Ring, p, me, me, rad + HornBand, Mathf.Max(0.5f, rad - HornBand), when, DamageDefOf.Blunt, 5, 8, 45, 0f, Fog, null);
                last = when;
            }
            return last;
        }

        void StartHorn(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            int last = Horn(map.GetComponent<PitLeviathanMap>(), p, Warn(r, HornWarn), Enraged(r) ? HornRings + 1 : HornRings);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*BWOOOOM*", Fog, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing lens = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(LensDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                lens = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (lens == null || !GenPlace.TryPlaceThing(lens, at, map, ThingPlaceMode.Near)) lens = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Steel", Rand.RangeInclusive(20, 40));
                Drop(map, at, "Silver", Rand.RangeInclusive(20, 40));
                Drop(map, at, "Chemfuel", Rand.RangeInclusive(20, 40));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*...*", Beam, 3f);
            Find.LetterStack.ReceiveLetter("The Old Light has gone out",
                "It comes down off its arms slowly, the way a tower comes down, the red and white bands of it folding on the rocks, and the great eye turns once more, all the way round, and its beam goes out over the layer, past every diver, one last time; and then the lamp in it dims, ring by ring of the glass, and does not go quite out. At the top of the drowned tower the dead lamp is dark, and somehow darker.\n\n"
                + "In its gut, as it was opened, was what had settled there from the lighthouse over the years: the iron of a lantern frame, the keeper's brass and plate, and a great deal of lamp oil, still good."
                + (lens != null ? " Your divers have mounted its eye, the lens still lit a little, on a lamp stand, as a plaque." : "")
                + "\n\nIts flesh is fit for ikayaki, grilled in rings and brushed with soy; or raw, cut into threads as fine as rays of light.",
                LetterDefOf.PositiveEvent, lens != null ? new LookTargets(lens) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
