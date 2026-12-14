// THE CANTOR (Design/PitLeviathans.md, the fourteenth leviathan; the bone choir's, 14 Dec). The hum of the bone choir,
// that never stops, is something under the floor singing in its sleep: a great pale fish as long as the choir, its skin
// thin enough to see the ribs through, a throat that swells like an organ's bellows, and down its back a row of hollow
// bone spines that sound like organ pipes when it breathes. The bone organ at the head of the choir was built by people
// who heard it, to answer it.
//
//  WHY IT COMES: the hum gathers on its own while divers are on the layer (HumDrift every check, about a point and a half
//    a day), and faster when they take what was tuned to it: every organ pipe taken out of the sand (+PipeBuild), every
//    sounding plate pulled off its pegs (+PlateBuild). It never forgets (no fade). At OmenBuild (two less once it has
//    been driven off) the omen: the hum stops. For the first time since anyone came down, the choir is silent, and every
//    humming shell with it. Then it rises through the floor.
//  THE CHOIR ANSWERS IT: while it is here, the humming shells (OS_PitFeature_HummingShells) near a diver ring with it:
//    every ShellGap ticks (ShellGap2 enraged) a ring round each shell within ShellNear of a diver, ShellMax at once
//    (ShellMax2 enraged), warned ShellWarn: blunt 5-9, a stun of 30. Standing right at the shell is safe; a step out
//    is not.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE NOTE: a diver NoteMin to Reach off: a ring round it as wide as the diver is far (NoteBand either side, warned
//      NoteWarn): blunt 10-16, a stun of 60. Step in toward it, or out, and it misses.
//    - THE CHORD: a diver ChordMin or more off: three long lanes from it at the diver and either side of them (ChordLen,
//      warned ChordWarn): blunt 12-18, a stun of 45. One move in three when it could sing the note.
//    - THE INTAKE: a diver within IntakeReach: it draws breath, and every diver within IntakePull is drawn IntakeStep
//      cells toward it, and then its mouth closes on the floor round it (IntakeR, warned IntakeWarn): bite 14-22, a stun
//      of 60. Whoever has eaten its broth is in tune with it and is not drawn (InTune).
//  SIGNATURE (the framework's): THE ANTHEM: rings going out from it one after another, four (six at its last stand).
//  It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): choir usuzukuri steadies its eater for a day (blunt armour, against its notes);
//    choir broth puts them in tune with it (its intake cannot draw them; they sing better).
//  SLAIN: one of its back spines (OS_PitCantorPipe, a trophy that hums), and what lay under the choir in its belly
//    (silver 60-130, gold 8-20, jade 10-25).
//
// ErrorOnce 81241396 (taken, in PitSalvage), 81241397 (the choir answers); 81241398 its dishes. Not tested in the game.
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Cantor : PitLeviathan
    {
        public override string Key { get { return "Cantor"; } }
        public override string Biome { get { return "Bone"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Cantor"; } }
        public override string BroodCall { get { return "sings one low note, and the choir's own creatures come up out of the bone sand to it"; } }

        public const string FishDef = "Fish_Pit_Cantor", PipeDef = "OS_PitCantorPipe", ShellDef = "OS_PitFeature_HummingShells";
        public const float OmenBuild = 8f, HumDrift = 0.006f, PipeBuild = 1.5f, PlateBuild = 1f;
        public const float Reach = 28f, NoteMin = 5f, NoteBand = 1.3f, ChordMin = 8f, ChordLen = 24f, ChordHalf = 1.3f, IntakeReach = 7f, IntakePull = 10f, IntakeStep = 3f, IntakeR = 3.6f;
        public const float ShellNear = 7f, ShellIn = 1.2f, ShellOut = 3.4f;
        public const int MoveGap = 620, MoveGapEnraged = 390, NoteWarn = 140, ChordWarn = 130, IntakeWarn = 110, IntakeDraw = 40;
        public const int ShellGap = 600, ShellGap2 = 380, ShellWarn = 120, ShellMax = 3, ShellMax2 = 5;
        static readonly Color Bone = new Color(0.95f, 0.9f, 0.78f), Hum = new Color(0.85f, 0.78f, 1f), Breath = new Color(0.8f, 0.9f, 0.85f);
        static int shellNext;

        // whoever has eaten its broth today: its intake cannot draw them
        public static bool InTune(Pawn v)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(PitLeviathanDishes.InTuneDef);
            return h != null && v != null && v.health != null && v.health.hediffSet.HasHediff(h);
        }

        static bool Choir(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Bone";
        }

        // From CompPitSalvage: something tuned to it was taken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!Choir(map) || defName == null) return;
            float add = defName.IndexOf("FallenPipes", StringComparison.Ordinal) >= 0 ? PipeBuild : defName.IndexOf("SoundingPlate", StringComparison.Ordinal) >= 0 ? PlateBuild : 0f;
            if (add <= 0f) return;
            PitLeviathanRecord r = PitLeviathans.Rec("Cantor");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, "*the hum wavers*", Hum, 3f);
        }

        static List<Thing> Of(Map map, string def)
        {
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            return td == null ? new List<Thing>() : map.listerThings.ThingsOfDef(td);
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0) r.build += HumDrift;
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Thing> shells = Of(map, ShellDef);
                for (int i = 0; i < shells.Count && i < 12; i++)
                    MoteMaker.ThrowText(shells[i].DrawPos + new Vector3(0f, 0f, 0.8f), map, "*silent*", Bone, 3f);
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the quiet rings*", Hum, 2.5f);
                Messages.Message("The hum of the bone choir has stopped. For the first time since anyone came down there it is silent, and every humming shell on the sand with it, and the quiet rings in the divers' ears." + (r.drivenOff > 0 ? " It has been driven off before. It has not forgotten." : " Something under the floor has stopped singing in its sleep."),
                    shells.Count > 0 ? new LookTargets(shells[0]) : LookTargets.Invalid, MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            if (r.state == PitLeviathanRecord.Omen)
            {
                if (now - r.omenTick < OmenTicks) return;
                Pawn p = Spawn(map, r);
                if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                r.build = 0f; r.bareUntil = -1;
                Provoke(r);
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Cantor comes again" : "The Cantor",
                    (r.scarred
                        ? "The Cantor has risen through the floor of the bone choir again: the great pale singer your divers hurt, one of the pipes down its back still broken off short.\n\n"
                        : "The hum stopped, and then something rose up through the bone sand of the choir: a pale fish as long as the choir itself, its skin so thin the ribs show through it, a throat that swells like the bellows of an organ, and down its back a row of hollow bone spines that sound like pipes as it breathes. The hum was it, singing in its sleep. The organ at the head of the choir was built to answer it.\n\n")
                    + "While it is here the choir answers it: the humming shells near a diver ring with its voice. Stand right at a shell, or well away.\n\n"
                    + "Watch the floor. A ring round it through a diver is a note: step in, or out. Long lanes from it are a chord. When it draws breath, it draws divers in with it, and then its mouth closes on the floor round it.\n\n"
                    + "It has not come up to be driven off. It sings to the end.",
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

        // THE ANTHEM: rings going out from it, one after another
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            int n = phase >= 3 ? 6 : 4;
            for (int k = 0; k < n; k++)
            {
                float rad = 4f + k * 3.2f;
                m.Blow(PitLeviathanMark.Ring, p, me, me, rad, rad - 1.5f, 120 + k * 28, DamageDefOf.Blunt, 9, 15, 45, 0f, Hum, null);
            }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the anthem*", Hum, 3.5f);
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
                    Messages.Message("The Cantor has sunk back under the bone sand, and after a while, very low, the choir begins to hum again. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            try { ChoirAnswers(map, r, m, now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Cantor's choir: " + e, 81241397); }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach) return;
            if (dist <= IntakeReach) StartIntake(map, r);
            else if (dist >= ChordMin && Rand.Chance(1f / 3f)) StartChord(map, r, target);
            else if (dist >= NoteMin) StartNote(map, r, dist);
            else StartChord(map, r, target);
            r.nextMove = Mathf.Max(r.nextMove, now + (Enraged(r) ? MoveGapEnraged : MoveGap) + Rand.Range(0, 140));
        }

        // the humming shells near a diver ring with its voice
        void ChoirAnswers(Map map, PitLeviathanRecord r, PitLeviathanMap m, int now)
        {
            if (now < shellNext) return;
            bool mad = Enraged(r);
            shellNext = now + (mad ? ShellGap2 : ShellGap) + Rand.Range(0, 90);
            List<Thing> shells = Of(map, ShellDef);
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            int most = mad ? ShellMax2 : ShellMax, n = 0;
            for (int i = 0; i < shells.Count && n < most; i++)
            {
                Vector3 a = shells[i].DrawPos; a.y = 0f;
                bool by = false;
                for (int k = 0; k < ours.Count && !by; k++) if (!ours[k].Dead && !ours[k].Downed && (ours[k].DrawPos - a).magnitude <= ShellNear) by = true;
                if (!by) continue;
                m.Blow(PitLeviathanMark.Ring, r.pawn, a, a, ShellOut, ShellIn, ShellWarn, DamageDefOf.Blunt, 5, 9, 30, 0f, Hum, null);
                MoteMaker.ThrowText(a + new Vector3(0f, 0f, 0.8f), map, "*it rings*", Hum, 2.5f);
                n++;
            }
        }

        int Warn(PitLeviathanRecord r, int ticks) { return Enraged(r) ? ticks * 3 / 5 : ticks; }

        static void Hold(Pawn p, int warn)
        {
            if (p.jobs != null) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
        }

        void StartNote(Map map, PitLeviathanRecord r, float dist)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, NoteWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            map.GetComponent<PitLeviathanMap>().Blow(PitLeviathanMark.Ring, p, me, me, dist + NoteBand, Mathf.Max(0.5f, dist - NoteBand), warn, DamageDefOf.Blunt, 10, 16, 60, 0f, Hum, null);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*one long note*", Hum, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        void StartChord(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, ChordWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
            float a0 = dir.AngleFlat();
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int k = -1; k <= 1; k++)
                m.Lane(p, me, me + Vector3Utility.FromAngleFlat(a0 + k * 16f) * ChordLen, ChordHalf, warn + (k == 0 ? 0 : 15), DamageDefOf.Blunt, 12, 18, 45, Hum);
            p.Rotation = Rot4.FromAngleFlat(a0);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*a chord*", Hum, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        void StartIntake(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, IntakeWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            r.move = 1;
            r.moveFire = Find.TickManager.TicksGame + IntakeDraw;
            map.GetComponent<PitLeviathanMap>().Blow(PitLeviathanMark.Disc, p, me, me, IntakeR, 0f, warn, DamageDefOf.Bite, 14, 22, 60, 0f, Breath, null);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it draws breath*", Breath, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        // the breath: every diver near is drawn toward it, unless they are in tune with it
        public override void EveryTick(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            if (r.move == 0 || now < r.moveFire) return;
            r.move = 0;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn v = ours[i];
                if (v == null || v.Dead || !v.Spawned || (v.DrawPos - p.DrawPos).magnitude > IntakePull) continue;
                if (InTune(v)) { MoteMaker.ThrowText(v.DrawPos + new Vector3(0f, 0f, 1f), map, "*in tune*", Hum, 2.5f); continue; }
                Draw(p, v);
            }
        }

        static void Draw(Pawn by, Pawn v)
        {
            Map map = v.Map;
            Vector3 d = by.DrawPos - v.DrawPos; d.y = 0f;
            float far = d.magnitude;
            if (far < 2.5f) return;
            d /= far;
            for (float s = Mathf.Min(IntakeStep, far - 2f); s >= 1f; s -= 1f)
            {
                IntVec3 c = (v.DrawPos + d * s).ToIntVec3();
                if (!c.InBounds(map) || !c.Standable(map) || c.GetFirstPawn(map) != null) continue;
                FleckMaker.ThrowDustPuffThick(v.DrawPos, map, 1.2f, Breath);
                v.Position = c; v.Notify_Teleported(true, true);
                MoteMaker.ThrowText(v.DrawPos + new Vector3(0f, 0f, 1f), map, "*drawn in*", Breath, 2.5f);
                return;
            }
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing pipe = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(PipeDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                pipe = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (pipe == null || !GenPlace.TryPlaceThing(pipe, at, map, ThingPlaceMode.Near)) pipe = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Silver", Rand.RangeInclusive(60, 130));
                Drop(map, at, "Gold", Rand.RangeInclusive(8, 20));
                Drop(map, at, "Jade", Rand.RangeInclusive(10, 25));
            }
            List<Thing> shells = Of(map, ShellDef);
            for (int i = 0; i < shells.Count && i < 12; i++) MoteMaker.ThrowText(shells[i].DrawPos + new Vector3(0f, 0f, 0.8f), map, "*one last note*", Hum, 3f);
            Find.LetterStack.ReceiveLetter("The Cantor is dead",
                "It has sung its last note and lain down along the aisle of the bone choir, its throat gone slack, and every humming shell on the sand gave one last note with it and was silent. The choir does not hum any more.\n\n"
                + "In its belly, gathered up from under the choir over a long time, was what lies under it: silver, gold, green jade."
                + (pipe != null ? " One of the bone pipes down its back has come away whole, as long as a man and hollow, and when the water moves through it it still sounds, very low." : "")
                + "\n\nIts flesh is white and dense, like the throat of a great cod, and its bones would make a broth.",
                LetterDefOf.PositiveEvent, pipe != null ? new LookTargets(pipe) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
