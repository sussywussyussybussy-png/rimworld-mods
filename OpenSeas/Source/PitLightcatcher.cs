// THE LIGHTCATCHER (Design/PitLeviathans.md, the fifteenth leviathan; the glass forest's, 14 Dec). The light in the glass forest
// comes down in pieces because something in the forest is catching it: a great ray of living glass, as wide as a
// clearing and as clear as water, lying among the spires so still that divers have walked past it for years, with the
// light bending through it into colours. It wakes when its forest is broken.
//
//  WHY IT COMES: the light gathers in it on its own while divers are on the layer (LightDrift every check, about a point
//    a day), and faster when they break its forest: every piece of glass taken off the floor there (glass litter, spire
//    shoots, a stump, stream glass: +GlassBuild; the old pane rack +RackBuild). It never forgets (no fade). At
//    OmenBuild (two less once it has been driven off) the omen: the light stops coming down in pieces. Every shaft of it
//    in the forest bends the same way, toward one place, and the spires go dark. Then it lifts off the floor.
//  THE FOREST ANSWERS IT: while it is here, the glass spires near a diver catch its light and throw it: every SpireGap
//    ticks (SpireGap2 enraged), for each diver (SpireMax at once, SpireMax2 enraged) with a spire within SpireNear, a
//    beam from that spire through the diver, SpireLen long, warned SpireWarn: burn 6-10, a stun of 20. A diver who has
//    eaten its glass sashimi sees the light coming and the spires do not throw at them (ClearEyed).
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE BEAM: a diver BeamMin to Reach off: a narrow beam from it through the diver (BeamLen, warned BeamWarn): burn
//      12-18, a stun of 30; and where the diver stood the light splits, two more beams out from that spot either side
//      (BeamSplit degrees, BendLen long), a moment later (BendLate): step off the line, and then off the spot.
//    - THE SPECTRUM: a diver SpectrumMin or more off: seven beams fanned out from it, one of every colour (SpectrumStep
//      degrees apart, SpectrumLen long, warned SpectrumWarn): burn 8-12, a stun of 30. One move in three when it could
//      beam.
//    - THE SHATTER: a diver within ShatterReach: it flexes, and its edge sheds glass: a disc round it (ShatterR, warned
//      ShatterWarn): cut 14-22, a stun of 60; and the shards fly out in a ring beyond it (ShatterR to ShardOut) a moment
//      after (ShardLate): cut 8-12. Get out past the ring, or in close before it goes.
//  SIGNATURE (the framework's): THE CROWN OF LIGHT: beams out from it all round (eight, twelve at its last stand), and a
//    second crown turned half a step a moment later, so the gaps of the first are the beams of the second.
//  It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): glass sashimi makes its eater clear-eyed for a day (sight +0.15; the spires do
//    not throw at them); smoked-glass yaki smokes them like a lens for a day (heat armour +0.35, against its beams).
//  SLAIN: the lens of its eye (OS_PitLightcatcherLens, a trophy that throws colours), and what the forest's light had been
//    caught on, gathered up in it (glass 40-80, silver 50-110, gold 6-16).
//
// ErrorOnce 81241402 (taken, in PitSalvage), 81241403 (the forest answers); 81241404 its dishes. Not tested in the game.
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Lightcatcher : PitLeviathan
    {
        public override string Key { get { return "Lightcatcher"; } }
        public override string Biome { get { return "Glass"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Lightcatcher"; } }
        public override string BroodCall { get { return "flashes once, every colour at once, and the forest's own creatures come out from among the spires to it"; } }

        public const string FishDef = "Fish_Pit_Lightcatcher", LensDef = "OS_PitLightcatcherLens", SpireDef = "OS_PitGlassSpire";
        public const float OmenBuild = 8f, LightDrift = 0.004f, GlassBuild = 1f, RackBuild = 2f;
        public const float Reach = 30f, BeamMin = 4f, BeamLen = 32f, BeamHalf = 0.9f, BeamSplit = 55f, BendLen = 12f;
        public const float SpectrumMin = 8f, SpectrumStep = 12f, SpectrumLen = 22f, ShatterReach = 6f, ShatterR = 4.2f, ShardOut = 7.5f;
        public const float SpireNear = 6f, SpireLen = 12f;
        public const int MoveGap = 600, MoveGapEnraged = 380, BeamWarn = 110, BendLate = 45, SpectrumWarn = 130, ShatterWarn = 100, ShardLate = 40;
        public const int SpireGap = 640, SpireGap2 = 400, SpireWarn = 120, SpireMax = 2, SpireMax2 = 4;
        static readonly Color Light = new Color(0.85f, 0.95f, 1f), Glass = new Color(0.75f, 0.9f, 0.95f);
        static readonly Color[] Spectrum = { new Color(1f, 0.35f, 0.35f), new Color(1f, 0.6f, 0.25f), new Color(1f, 0.9f, 0.3f), new Color(0.45f, 1f, 0.45f), new Color(0.35f, 0.75f, 1f), new Color(0.5f, 0.45f, 1f), new Color(0.85f, 0.45f, 1f) };
        static int spireNext;

        // whoever has eaten its glass sashimi today: the spires do not throw its light at them
        public static bool ClearEyed(Pawn v)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(PitLeviathanDishes.ClearEyedDef);
            return h != null && v != null && v.health != null && v.health.hediffSet.HasHediff(h);
        }

        static bool Forest(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Glass";
        }

        // From CompPitSalvage: a piece of its forest was taken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!Forest(map) || defName == null) return;
            float add = defName.IndexOf("PaneRack", StringComparison.Ordinal) >= 0 ? RackBuild
                : (defName.IndexOf("Glass", StringComparison.Ordinal) >= 0 || defName.IndexOf("Spire", StringComparison.Ordinal) >= 0) ? GlassBuild : 0f;
            if (add <= 0f) return;
            PitLeviathanRecord r = PitLeviathans.Rec("Lightcatcher");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, "*the light flickers*", Light, 3f);
        }

        static List<Thing> Spires(Map map)
        {
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(SpireDef);
            return td == null ? new List<Thing>() : map.listerThings.ThingsOfDef(td);
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0) r.build += LightDrift;
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the light bends*", Light, 2.5f);
                Messages.Message("The light in the glass forest has stopped coming down in pieces. Every shaft of it bends the same way now, toward one place among the spires, and the spires round the divers have gone dark." + (r.drivenOff > 0 ? " It has been driven off before. It has not forgotten." : " Something in the forest is drawing all the light into itself."),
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Lightcatcher comes again" : "The Lightcatcher",
                    (r.scarred
                        ? "The Lightcatcher has lifted off the floor of the glass forest again: the great ray of living glass your divers hurt, a crack still running through it that throws the light wrong.\n\n"
                        : "What everyone took for a clearing among the spires has lifted off the floor: a ray of living glass as wide as a room and as clear as water, the light bending through it into every colour there is. It has lain there so still for so long that divers have walked over the edge of it. The light comes down in pieces in the glass forest because it catches it.\n\n")
                    + "While it is here the forest answers it: the spires near a diver catch its light and throw it at them. Watch for the line on the floor from a spire.\n\n"
                    + "A narrow line through a diver is a beam, and where it lands the light splits: step off the line, and then off the spot. A fan of every colour is its spectrum. Close in, it sheds its edge in shards, and they fly out after.\n\n"
                    + "It has not come up to be driven off. It shines to the end.",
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

        // THE CROWN OF LIGHT: beams out all round, then a second crown turned half a step
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            int n = phase >= 3 ? 12 : 8;
            float step = 360f / n, a0 = Rand.Range(0f, step);
            for (int pass = 0; pass < 2; pass++)
                for (int k = 0; k < n; k++)
                {
                    float a = a0 + k * step + pass * step / 2f;
                    m.Lane(p, me, me + Vector3Utility.FromAngleFlat(a) * 24f, 1.0f, 130 + pass * 60, DamageDefOf.Burn, 9, 15, 40, Spectrum[(k + pass) % Spectrum.Length]);
                }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the crown of light*", Light, 3.5f);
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
                    Messages.Message("The Lightcatcher has settled back among the spires and gone clear, and after a while the light in the glass forest comes down in pieces again. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            try { ForestAnswers(map, r, m, now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Lightcatcher's forest: " + e, 81241403); }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach) return;
            if (dist <= ShatterReach) StartShatter(map, r);
            else if (dist >= SpectrumMin && Rand.Chance(1f / 3f)) StartSpectrum(map, r, target);
            else if (dist >= BeamMin) StartBeam(map, r, target);
            else StartShatter(map, r);
            r.nextMove = Mathf.Max(r.nextMove, now + (Enraged(r) ? MoveGapEnraged : MoveGap) + Rand.Range(0, 140));
        }

        // the spires near a diver catch its light and throw it through them
        void ForestAnswers(Map map, PitLeviathanRecord r, PitLeviathanMap m, int now)
        {
            if (now < spireNext) return;
            bool mad = Enraged(r);
            spireNext = now + (mad ? SpireGap2 : SpireGap) + Rand.Range(0, 90);
            List<Thing> spires = Spires(map);
            if (spires.Count == 0) return;
            List<Pawn> ours = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
            ours.Shuffle();
            int most = mad ? SpireMax2 : SpireMax, n = 0;
            for (int k = 0; k < ours.Count && n < most; k++)
            {
                Pawn v = ours[k];
                if (v.Dead || v.Downed) continue;
                if (ClearEyed(v)) { MoteMaker.ThrowText(v.DrawPos + new Vector3(0f, 0f, 1f), map, "*clear-eyed*", Light, 2.5f); continue; }
                Vector3 at = v.DrawPos; at.y = 0f;
                Thing best = null; int seen = 0;
                for (int i = 0; i < spires.Count; i++)
                {
                    Vector3 s = spires[i].DrawPos; s.y = 0f;
                    float dd = (s - at).magnitude;
                    if (dd > SpireNear || dd < 1.5f) continue;
                    seen++;
                    if (Rand.Chance(1f / seen)) best = spires[i];
                }
                if (best == null) continue;
                Vector3 from = best.DrawPos; from.y = 0f;
                Vector3 dir = at - from; dir.y = 0f;
                if (dir.sqrMagnitude < 0.01f) continue;
                dir.Normalize();
                m.Lane(r.pawn, from, from + dir * SpireLen, 0.8f, SpireWarn, DamageDefOf.Burn, 6, 10, 20, Spectrum[Rand.Range(0, Spectrum.Length)]);
                MoteMaker.ThrowText(from + new Vector3(0f, 0f, 0.8f), map, "*it catches the light*", Light, 2.5f);
                n++;
            }
        }

        int Warn(PitLeviathanRecord r, int ticks) { return Enraged(r) ? ticks * 3 / 5 : ticks; }

        static void Hold(Pawn p, int warn)
        {
            if (p.jobs != null) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
        }

        void StartBeam(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, BeamWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 at = target.DrawPos; at.y = 0f;
            Vector3 dir = at - me; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
            float a0 = dir.AngleFlat();
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Lane(p, me, me + Vector3Utility.FromAngleFlat(a0) * BeamLen, BeamHalf, warn, DamageDefOf.Burn, 12, 18, 30, Light);
            for (int s = -1; s <= 1; s += 2)
                m.Lane(p, at, at + Vector3Utility.FromAngleFlat(a0 + s * BeamSplit) * BendLen, BeamHalf, warn + BendLate, DamageDefOf.Burn, 10, 14, 30, Spectrum[s < 0 ? 0 : 4]);
            p.Rotation = Rot4.FromAngleFlat(a0);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it gathers the light*", Light, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + BendLate;
        }

        void StartSpectrum(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, SpectrumWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
            float a0 = dir.AngleFlat();
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int k = -3; k <= 3; k++)
                m.Lane(p, me, me + Vector3Utility.FromAngleFlat(a0 + k * SpectrumStep) * SpectrumLen, 1.0f, warn + Mathf.Abs(k) * 8, DamageDefOf.Burn, 8, 12, 30, Spectrum[k + 3]);
            p.Rotation = Rot4.FromAngleFlat(a0);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*every colour*", Light, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        void StartShatter(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, ShatterWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Disc, p, me, me, ShatterR, 0f, warn, DamageDefOf.Cut, 14, 22, 60, 0f, Glass, null);
            m.Blow(PitLeviathanMark.Ring, p, me, me, ShardOut, ShatterR, warn + ShardLate, DamageDefOf.Cut, 8, 12, 30, 0f, Glass, null);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it flexes*", Glass, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + ShardLate;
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
                Drop(map, at, "OS_PitGlass", Rand.RangeInclusive(40, 80));
                Drop(map, at, "Silver", Rand.RangeInclusive(50, 110));
                Drop(map, at, "Gold", Rand.RangeInclusive(6, 16));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the light comes back*", Light, 3f);
            Find.LetterStack.ReceiveLetter("The Lightcatcher is dead",
                "It has gone cloudy all through, the way glass does in a fire, and settled to the floor among the spires, and the light in the glass forest comes down whole now, in shafts, the way it does everywhere else. Nobody had known how much they liked it in pieces.\n\n"
                + "In it, gathered up over a long time like things in ice, was everything the forest's light had caught on: glass, silver, gold."
                + (lens != null ? " The lens of its eye has come away whole, as big as a cartwheel, and wherever it is set down it throws colours on the walls." : "")
                + "\n\nIts flesh is clear as glass and cold, like nothing else, and goes dark and smoky over a fire.",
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
