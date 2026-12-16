// THE CANTOR (Design/PitLeviathans.md, the fourteenth leviathan; the bone choir's, 14 Dec). The hum of the bone choir,
// that never stops, is something under the floor singing in its sleep: a great pale fish as long as the choir, its skin
// thin enough to see the ribs through, a throat that swells like an organ's bellows, and down its back a row of hollow
// bone spines that sound like organ pipes when it breathes. The bone organ at the head of the choir was built by people
// who heard it, to answer it.
//
//  THE OVERHAUL (16 Dec, the user: "only during night when everything is candle lit, ghosts appear on the chairs and they
//    look at the pawn ... the strongest of all cesspit leviathans ... more attacks ... ghastly and scary ... huge and
//    more akin to the feeder"). Its head is a ghastly horse-like skull with violet light in its sockets (the framework's
//    pawn, CantorHealth, the most of any); its body, longer than the choir, is drawn behind it and hit through invisible
//    parts like the Feeder's (PitCantorBody.cs: CantorBody, CantorPart); the choir's ghosts sit in the stalls watching
//    whoever played the note until it is dead or gone (PitChoirGhost).
//  IT IS SUMMONED (the user: "make it summonable by playing the bone organ"). Nothing a diver does by accident brings
//    it now. A colonist on the layer is ordered to the bone organ at the head of the choir (right-click it with the
//    colonist selected: CompPitBoneOrgan) and plays it, PlayTicks, the one note the choir hums, the note written over
//    and over in the book on the choirmaster's lectern (JobDriver_PitPlayBoneOrgan). Only at night, when the candles on
//    the stalls are lit (CantorBody.CandlesLit). 15 Dec (the user): while it is played the organ's music takes over
//    (CantorMusic) and the ghosts sit down in the stalls one by one AS it plays, turning to the player
//    (CantorBody.GhostsRising); when the note is finished (Played) the hum takes it up and stops, and ComeTicks later
//    it rises through the floor. Only while it sleeps; never
//    again once it is dead.
//  THE PAGES (PitLoreNotes, OS_PitFeature_ChoirPages): five loose pages of the choirmaster's music lie in the aisles and
//    round the dais (BoneChoirLayout), and give the summoning away a page at a time.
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
//    - THE REQUIEM: the ghosts within RequiemNear of a diver (RequiemMax, RequiemMax2 enraged) each sing a lane through
//      the diver and RequiemPast beyond, staggered (warned RequiemWarn): blunt 9-15, a stun of 40, a chill.
//    - THE COIL: a diver within CoilNear of its body: a disc on every other segment (CoilR, warned CoilWarn): blunt 12-20,
//      a stun of 60.
//    - BONE RAIN: RainN (RainN2 enraged) discs of bone splinters on and round a diver (RainNear, RainR, warned RainWarn,
//      staggered): stab 8-14.
//    - THE TOLL (enraged only): four lanes out of it, and twice more turned 30 degrees, TollStep apart (TollLen, TollHalf).
//  SIGNATURE (the framework's): THE ANTHEM: rings going out from it one after another, four (six at its last stand);
//    from the second phase the requiem with it; at its last stand the coil as well.
//  It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): choir usuzukuri steadies its eater for a day (blunt armour, against its notes);
//    choir broth puts them in tune with it (its intake cannot draw them; they sing better).
//  SLAIN: one of its back spines (OS_PitCantorPipe, a trophy that hums), and what lay under the choir in its belly
//    (silver 60-130, gold 8-20, jade 10-25).
//
// ErrorOnce 81241797 (playing the organ), 81241397 (the choir answers); 81241398 its dishes. Not tested in the game.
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
        public override bool Summoned { get { return true; } }
        public override float Health { get { return CantorHealth; } }      // the strongest of the pit's leviathans
        public const float CantorHealth = 32f;
        public const string Key_ = "Cantor", OrganDef = "OS_PitFeature_BoneOrgan", PlayJob = "OS_PitPlayBoneOrgan";
        public const int PlayTicks = 2400, ComeTicks = 300;      // 15 Dec: the organ is played for longer, to music (CantorMusic), and it rises soon after
        public override string BroodCall { get { return "sings one low note, and the choir's own creatures come up out of the bone sand to it"; } }

        public const string FishDef = "Fish_Pit_Cantor", PipeDef = "OS_PitCantorPipe", ShellDef = "OS_PitFeature_HummingShells";
        public const float Reach = 28f, NoteMin = 5f, NoteBand = 1.3f, ChordMin = 8f, ChordLen = 24f, ChordHalf = 1.3f, IntakeReach = 7f, IntakePull = 10f, IntakeStep = 3f, IntakeR = 3.6f;
        public const float ShellNear = 7f, ShellIn = 1.2f, ShellOut = 3.4f;
        public const float RequiemNear = 20f, RequiemHalf = 0.8f, RequiemPast = 7f, CoilR = 2.6f, CoilNear = 4f, RainNear = 7f, RainR = 1.4f, TollLen = 24f, TollHalf = 1.4f;
        public const int RequiemWarn = 160, RequiemMax = 8, RequiemMax2 = 11, CoilWarn = 150, RainWarn = 130, RainN = 14, RainN2 = 20, TollWarn = 140, TollStep = 45;
        public const int MoveGap = 520, MoveGapEnraged = 320, NoteWarn = 140, ChordWarn = 130, IntakeWarn = 110, IntakeDraw = 40;
        public const int ShellGap = 600, ShellGap2 = 380, ShellWarn = 120, ShellMax = 3, ShellMax2 = 5;
        static readonly Color Bone = new Color(0.95f, 0.9f, 0.78f), Hum = new Color(0.85f, 0.78f, 1f), Breath = new Color(0.8f, 0.9f, 0.85f), Ghost = new Color(0.75f, 0.85f, 1f);
        static int shellNext;

        // whoever has eaten its broth today: its intake cannot draw them
        public static bool InTune(Pawn v)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(PitLeviathanDishes.InTuneDef);
            return h != null && v != null && v.health != null && v.health.hediffSet.HasHediff(h);
        }

        public static bool InChoir(Map map) { return Choir(map); }

        static bool Choir(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Bone";
        }

        // Why the organ cannot be played for it now, or null if it can.
        public static string NotNow(Map map)
        {
            if (!Choir(map)) return "it only answers in the bone choir";
            PitLeviathanRecord r = PitLeviathans.Rec(Key_);
            if (r == null) return "the hum does not take the note up";
            if (r.slain > 0) return "nothing under the floor answers now";
            if (r.state != PitLeviathanRecord.Asleep) return "the Cantor is already singing";
            if (!CantorBody.CandlesLit(map)) return "only at night, when the candles on the stalls are lit";
            return null;
        }

        // From JobDriver_PitPlayBoneOrgan: the one note played to the end. The hum takes it up, and then stops.
        public static void Played(Pawn by, Thing organ)
        {
            Map map = organ != null ? organ.Map : null;
            if (by == null || map == null || NotNow(map) != null) return;
            PitLeviathanRecord r = PitLeviathans.Rec(Key_);
            int now = Find.TickManager.TicksGame;
            r.build = 0f;
            r.state = PitLeviathanRecord.Omen;
            r.omenTick = now - OmenTicks + ComeTicks;           // summoned: no hour's grace, it has been called
            List<Thing> shells = Of(map, ShellDef);
            for (int i = 0; i < shells.Count && i < 12; i++)
                MoteMaker.ThrowText(shells[i].DrawPos + new Vector3(0f, 0f, 0.8f), map, "*silent*", Bone, 3f);
            MoteMaker.ThrowText(organ.DrawPos + new Vector3(0f, 0f, 1.6f), map, "*the hum takes the note up*", Hum, 4f);
            PitThoughts.Give(by, "OS_PitThought_PlayedTheOrgan");
            CantorBody body = CantorBody.For(map);
            if (body != null)
            {
                try { body.GhostsUp(by); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the ghosts of the choir: " + e, 81241799); }
            }
            Find.LetterStack.ReceiveLetter("The note",
                by.LabelShort + " has sat down at the bone organ and played the one note on it, the note the choir hums, the note written over and over in the book on the lectern, and held it until the keyboard of teeth was too cold to touch.\n\n"
                + "Under the floor, the hum took it up. Louder, and louder, until the bone sand shivered on the stalls. And then it stopped.\n\n"
                + "For the first time since anyone came down the choir is silent, and every humming shell on the sand with it, and the quiet rings in the divers' ears.\n\n"
                + "And while the note sounded the stalls filled, one by one, in the candlelight. In every one of them, where there was nobody, there is somebody now: a singer in a long grey robe, hooded, as thin as smoke, the candle showing through them. They sang with the organ while it played. Now none of them sings. Every one of them has turned to look at " + by.LabelShort + ", and they do not look away.\n\n"
                + "Something under the floor has woken up, and it is coming up to answer." + (r.scarred ? " It has been hurt before. It remembers who by." : ""),
                LetterDefOf.ThreatBig, new LookTargets(organ));
        }

        static List<Thing> Of(Map map, string def)
        {
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            return td == null ? new List<Thing>() : map.listerThings.ThingsOfDef(td);
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep) return;          // summoned: only the organ brings it (Played)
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
                        : "The note was answered. The bone sand in the aisle heaved, and broke, and it came up through the floor of the choir: a head like a horse's skull the size of a boat, the skin on it gone thin and grey and torn so the bone shows, no eyes in the sockets but a cold violet light down in them, a jaw hanging open on a throat that swells like an organ's bellows. And behind it, coil after coil, the rest of it, longer than the choir: a body you can see the ribs through, a double row of hollow bone pipes standing up out of its back with the same light in them, rags of fin trailing. The hum was it, singing in its sleep. The organ was built to call it, and you have called it.\n\n")
                    + "The ghosts in the stalls are still looking at whoever played. They will not stop until it is gone.\n\n"
                    + "While it is here the choir answers it: the humming shells near a diver ring with its voice. Stand right at a shell, or well away.\n\n"
                    + "Watch the floor. A ring round it through a diver is a note: step in, or out. Long lanes from it are a chord. Lanes from the stalls, through a diver, are the ghosts singing with it. When it draws breath, it draws divers in with it, and then its mouth closes on the floor round it. Close to its body, the whole body comes down. When it is angry it tolls, and the lanes go round.\n\n"
                    + "It is all one beast: a blow anywhere on that body goes home. It has not come up to be driven off. It sings to the end.",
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
            if (phase >= 2 && target != null) Requiem(map, r, target, RequiemMax2 + 3, 200);
            if (phase >= 3) Coil(map, r, 260);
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
                    CantorBody gb = CantorBody.For(map);
                    if (gb != null) gb.GhostsGone();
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
            bool mad = Enraged(r);
            float roll = Rand.Value;
            if (dist <= IntakeReach && roll < 0.5f) StartIntake(map, r);
            else if (NearBody(map, CoilNear) && roll < 0.65f) Coil(map, r, Warn(r, CoilWarn));
            else if (mad && roll < 0.3f) Toll(map, r, target);
            else if (roll < 0.25f && Requiem(map, r, target, mad ? RequiemMax2 : RequiemMax, Warn(r, RequiemWarn))) { }
            else if (roll < 0.45f) BoneRain(map, r, target);
            else if (dist <= IntakeReach) StartIntake(map, r);
            else if (dist >= ChordMin && roll < 0.7f) StartChord(map, r, target);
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

        // THE REQUIEM: the ghosts in the stalls nearest a diver sing with it: a lane from each, through the diver
        bool Requiem(Map map, PitLeviathanRecord r, Pawn target, int most, int warn)
        {
            CantorBody b = CantorBody.For(map);
            if (b == null || target == null) return false;
            Vector3 at = target.DrawPos; at.y = 0f;
            List<Thing> gs = new List<Thing>();
            foreach (Thing g in b.Ghosts()) if (g.Spawned && (g.DrawPos - at).MagnitudeHorizontal() <= RequiemNear && (g.DrawPos - at).MagnitudeHorizontal() > 2f) gs.Add(g);
            if (gs.Count == 0) return false;
            gs.Shuffle();
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int n = 0;
            for (int i = 0; i < gs.Count && n < most; i++)
            {
                Vector3 g = gs[i].DrawPos; g.y = 0f;
                Vector3 d = at - g; float len = d.magnitude;
                if (len < 0.5f) continue;
                d /= len;
                m.Blow(PitLeviathanMark.Lane, r.pawn, g, at + d * RequiemPast, RequiemHalf, 0f, warn + n * 14, DamageDefOf.Blunt, 9, 15, 40, 0.12f, Ghost, null);
                MoteMaker.ThrowText(gs[i].DrawPos + new Vector3(0f, 0f, 0.8f), map, "*it sings*", Ghost, 2.5f);
                n++;
            }
            MoteMaker.ThrowText(target.DrawPos + new Vector3(0f, 0f, 1.4f), map, "*the requiem*", Ghost, 3.5f);
            r.nextMove = Find.TickManager.TicksGame + warn;
            return n > 0;
        }

        // a diver is close to its body
        static bool NearBody(Map map, float within)
        {
            CantorBody b = CantorBody.For(map);
            if (b == null || b.segPos.Count == 0) return false;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                if (ours[i].Dead || ours[i].Downed) continue;
                Vector3 v = ours[i].DrawPos; v.y = 0f;
                for (int k = 1; k < b.segPos.Count; k += 2) if ((b.segPos[k] - v).MagnitudeHorizontal() <= within) return true;
            }
            return false;
        }

        // THE COIL: the whole length of it comes down on the floor where it lies
        void Coil(Map map, PitLeviathanRecord r, int warn)
        {
            CantorBody b = CantorBody.For(map);
            if (b == null || b.segPos.Count == 0) return;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int k = 1; k < b.segPos.Count; k += 2)
                m.Blow(PitLeviathanMark.Disc, r.pawn, b.segPos[k], b.segPos[k], CoilR, 0f, warn + k * 4, DamageDefOf.Blunt, 12, 20, 60, 0f, Bone, null);
            Hold(r.pawn, warn);
            MoteMaker.ThrowText(r.pawn.DrawPos + new Vector3(0f, 0f, 2f), map, "*it coils*", Bone, 3.5f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        // BONE RAIN: it shakes, and the pipes down its back loose splinters of bone over a diver
        void BoneRain(Map map, PitLeviathanRecord r, Pawn target)
        {
            int warn = Warn(r, RainWarn), n = Enraged(r) ? RainN2 : RainN;
            Vector3 at = target.DrawPos; at.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Disc, r.pawn, at, at, RainR, 0f, warn, DamageDefOf.Stab, 8, 14, 20, 0f, Bone, null);
            for (int i = 1; i < n; i++)
            {
                Vector3 c = at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Mathf.Sqrt(Rand.Value) * RainNear;
                m.Blow(PitLeviathanMark.Disc, r.pawn, c, c, RainR, 0f, warn + i * 7, DamageDefOf.Stab, 8, 14, 20, 0f, Bone, null);
            }
            Hold(r.pawn, warn);
            MoteMaker.ThrowText(r.pawn.DrawPos + new Vector3(0f, 0f, 2f), map, "*its pipes shriek*", Bone, 3.5f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        // THE TOLL (angry): four long lanes out of it, and again, turned, and again
        void Toll(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, TollWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 d = target.DrawPos - me; d.y = 0f;
            float a0 = d.sqrMagnitude > 0.01f ? d.AngleFlat() : 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int w = 0; w < 3; w++)
                for (int k = 0; k < 4; k++)
                {
                    float a = a0 + k * 90f + w * 30f;
                    m.Lane(p, me + Vector3Utility.FromAngleFlat(a) * 2f, me + Vector3Utility.FromAngleFlat(a) * TollLen, TollHalf, warn + w * TollStep, DamageDefOf.Blunt, 12, 18, 60, Hum);
                }
            Hold(p, warn + 2 * TollStep);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*it tolls*", Hum, 3.5f);
            r.nextMove = Find.TickManager.TicksGame + warn + 2 * TollStep;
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
            CantorBody gb = CantorBody.For(map);
            if (gb != null) gb.GhostsGone();
            Find.LetterStack.ReceiveLetter("The Cantor is dead",
                "It has sung its last note. The long body went down into the bone sand like a rope into water, coil after coil, until only the great skull of a head was left lying in the aisle with its throat gone slack, and the light in its sockets went out. Every humming shell on the sand gave one last note with it and was silent, and in the stalls the ghosts turned away from the one they had watched all through the fight, and were not there. The choir does not hum any more.\n\n"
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

    // the bone organ at the head of the choir: right-click it with a colonist to play the note that calls the Cantor
    public class CompProperties_PitBoneOrgan : CompProperties { public CompProperties_PitBoneOrgan() { compClass = typeof(CompPitBoneOrgan); } }

    public class CompPitBoneOrgan : ThingComp
    {
        public override IEnumerable<FloatMenuOption> CompFloatMenuOptions(Pawn selPawn)
        {
            foreach (FloatMenuOption o in base.CompFloatMenuOptions(selPawn)) yield return o;
            if (selPawn == null || !selPawn.IsColonistPlayerControlled || parent.Map == null) yield break;
            FloatMenuOption opt = null;
            try
            {
                string why = Cantor.NotNow(parent.Map);
                JobDef jd = DefDatabase<JobDef>.GetNamedSilentFail(Cantor.PlayJob);
                if (jd == null) yield break;
                if (why != null) opt = new FloatMenuOption("Play the bone organ (" + why + ")", null);
                else if (selPawn.Downed || !selPawn.CanReach(parent, PathEndMode.Touch, Danger.Deadly)) opt = new FloatMenuOption("Play the bone organ (cannot reach it)", null);
                else
                {
                    Pawn who = selPawn; Thing organ = parent;
                    opt = new FloatMenuOption("Play the bone organ: the one note (calls up the Cantor)", delegate
                    {
                        who.jobs.TryTakeOrderedJob(JobMaker.MakeJob(jd, organ), JobTag.Misc);
                    }, MenuOptionPriority.Default, null, organ);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bone organ's menu: " + e, 81241797); }
            if (opt != null) yield return opt;
        }
    }

    // playing the one note on the bone organ (16 Dec)
    public class JobDriver_PitPlayBoneOrgan : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            Toil play = ToilMaker.MakeToil("PlayBoneOrgan");
            play.defaultCompleteMode = ToilCompleteMode.Delay;
            play.defaultDuration = Cantor.PlayTicks;
            play.tickAction = delegate
            {
                pawn.rotationTracker.FaceTarget(job.targetA);
                Thing organ = job.targetA.Thing;
                if (organ == null) return;
                // the ghosts sit down in the stalls as it plays (15 Dec)
                if (pawn.IsHashIntervalTick(10))
                {
                    try
                    {
                        CantorBody b = CantorBody.For(pawn.Map);
                        if (b != null) b.GhostsRising(pawn, 1f - ticksLeftThisToil / (float)Cantor.PlayTicks);
                    }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the ghosts sitting down: " + e, 81241799); }
                }
                if (!pawn.IsHashIntervalTick(150)) return;
                string[] says = { "*the organ*", "*the one note*", "*the choir sings with it*", "*the pipes groan*" };
                MoteMaker.ThrowText(organ.DrawPos + new Vector3(Rand.Range(-2f, 2f), 0f, 1f), pawn.Map, says[Rand.Range(0, says.Length)], new Color(0.85f, 0.78f, 1f), 2.5f);
            };
            play.handlingFacing = true;
            play.WithProgressBarToilDelay(TargetIndex.A);
            yield return play;
            Toil done = ToilMaker.MakeToil("BoneOrganPlayed");
            done.defaultCompleteMode = ToilCompleteMode.Instant;
            done.initAction = delegate
            {
                try { Cantor.Played(pawn, job.targetA.Thing); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] playing the bone organ: " + e, 81241797); }
            };
            yield return done;
        }
    }
}
