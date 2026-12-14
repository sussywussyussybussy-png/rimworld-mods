// THE BISHOP (Design/PitLeviathans.md, the forty-ninth natural leviathan; the salt cathedral's, 14 Dec). The sea bishop
// of the old bestiaries, that was taken once in a net off a northern coast, shown to a king, and let go back into the
// sea because it begged by signs to be: an angel shark as long as the nave is wide, flat and broad-finned, white as the
// rock salt and blushed rose along the edges like the cathedral's own stone, its back crusted with salt crystals that
// glitter in the floor's light, a fringe of skin flaps hanging round its head like the fringe of a cope, and rising off
// the top of its head between the eyes a tall cleft crest exactly like a bishop's mitre. It lies in front of the salt
// altar with the mitre bowed, so still the saltfin congregations lick it like a pillar. The saltfin are his flock.
//
//  WHY HE COMES: by himself while divers are in the cathedral (Drift every check), more at vespers, five to eight in the
//    evening, when the light under the floor goes low and rose (VespersDrift); sooner when divers take apart the altar,
//    the font, the confessional, the votives, the kneelers, the salt lamps, the censer ash or the saints in their
//    niches (+TakeBuild; PitSalvage); soonest when they kill a saltfin, one of his flock (+KinBuild; FishSwim.cs). At
//    OmenBuild (two less once he has been driven off), the omen: every saltfin in the cathedral turns at once to face
//    the altar, the light under the floor goes out and comes back rose, and somewhere up in the lost roof a bell rings
//    once that the cathedral does not have.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE CENSER: a diver within CenserReach, three times in five: he swings his mitred head like a censer on its
//      chain, and a lane of salt smoke goes out from him, swinging across the line to the diver and back, a beat at a
//      time (CenserBeats lanes; burn 6-10, a stun of 30); enraged, two censers swinging opposite ways. Step through the
//      lane just after it swings past.
//    - THE SALTING: a diver within SaltingReach, three times in five: salt comes down out of the lost roof on a grid
//      of squares round the diver, the black squares first and then the white, like a chequered floor (cut 7-11, a stun
//      of 40); enraged, the black squares again after. Step onto a square that has just been salted.
//    - THE PROCESSION: otherwise: the faithful come down the nave at the diver in files, ProcFiles files of discs
//      that walk forward a step a beat (blunt 8-12, a stun of 40); enraged, ProcFilesEnraged files. Stand between
//      the files.
//  SIGNATURE (the framework's): THE BENEDICTION: a cross of salt light laid on the diver, a lane along the nave and a
//    lane across it (burn 10-15, a stun of 50), and a beat later a ring going out from where they cross; from the
//    second phase a second cross turned half-way; at his last stand, the salting after it. Get off the cross, then out
//    of the ring.
//    He fights to the end (provoked as he comes; the framework will not let him leave once provoked).
//  HIS DISHES (PitLeviathanDishes.cs): salt-baked bishop (a whole side of him packed in a crust of the cathedral's own
//    salt and baked until the crust is cracked open at the table; cooked, a stove too), and for a day its eater's
//    blood keeps itself clean the way nothing rots in the cathedral (OS_PitBishopPreserved: blood filtration +0.1);
//    bishop kobujime (his white flesh cured between sheets of kelp until it takes a faint rose, sliced; raw), and for a
//    day its eater takes everything in, like a novice at the catechism (OS_PitBishopCatechism: learning +0.1).
//  SLAIN: his mitred head mounted on a block of the altar's rock salt (OS_PitBishopHead), and what he was lying on in
//    front of the altar: rock salt 60-100 (OS_PitSalt), silver 40-70 (the censers and the plate), cloth 30-50 (the
//    vestments of whoever was here) and gold 10-20 (the gilt off the altar).
//
// ErrorOnce 81241739 (the kill, in FishSwim.cs), 81241740 (taken, in PitSalvage), 81241741 (his moves); 81241742 his
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Bishop : PitLeviathan
    {
        public override string Key { get { return "Bishop"; } }
        public override string Biome { get { return "Salt"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Bishop"; } }
        public override string BroodCall { get { return "bows his mitre, and every saltfin in the cathedral turns to face the altar"; } }

        public const string FishDef = "Fish_Pit_Bishop", HeadDef = "OS_PitBishopHead", KinFish = "Fish_Pit_Saltfin";
        public const float OmenBuild = 6f, Drift = 0.006f, VespersDrift = 0.01f, TakeBuild = 1f, KinBuild = 0.5f;
        public const float Reach = 42f, CenserReach = 12f, CenserLen = 18f, CenserHalf = 1.4f, CenserSwing = 70f;
        public const float SaltingReach = 26f, Square = 3f, SquareR = 1.5f;
        public const float ProcStep = 2.4f, ProcGap = 3.6f, ProcR = 1.3f;
        public const float CrossLen = 16f, CrossHalf = 1.3f, CrossRing = 7f, CrossRingW = 1.6f;
        public const int MoveGap = 520, MoveGapEnraged = 340;
        public const int CenserWarn = 70, CenserBeats = 7, CenserBeat = 14;
        public const int SaltingWarn = 110, SaltingN = 3, SaltingRest = 40;
        public const int ProcWarn = 100, ProcFiles = 3, ProcFilesEnraged = 5, ProcSteps = 9, ProcBeat = 10;
        public const int SigWarn = 150, RingAfter = 30;
        static readonly Color SaltW = new Color(0.95f, 0.93f, 0.9f), Rose = new Color(1f, 0.7f, 0.72f), Smoke = new Color(0.8f, 0.78f, 0.86f), Gilt = new Color(1f, 0.85f, 0.4f);

        static bool InTheCathedral(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Salt";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Bishop");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Rose, 3f);
        }

        // From CompPitSalvage: the altar, the font, the confessional, the votives, the kneelers, the lamps, the censer ash or a saint taken apart.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheCathedral(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName == "SaltAltar" || defName == "SaltFont" || defName == "SaltConfessional" || defName == "SaltVotives" || defName == "Kneelers" || defName == "SaltLamp" || defName == "CenserAsh" || defName == "SaltPillar")
                Add(map, at, TakeBuild, "*a bell, once, up in the dark*");
        }

        // From FishPawn.Kill: a saltfin, one of his flock, killed in the cathedral.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheCathedral(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*the saltfin turn to the altar*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 17 && h < 20 ? VespersDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*a bell*", Rose, 2.5f);
                Messages.Message("Every saltfin in the salt cathedral has turned at once to face the altar, and the light under the floor has gone out and come back rose, and somewhere up in the lost roof a bell has rung, once. The cathedral has no bell.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Bishop returns" : "The Bishop",
                    (r.scarred
                        ? "The Bishop has come down off the altar step again, the marks your divers left on him still pink in the white salt of his back, and he has come to finish the service.\n\n"
                        : "What was lying on the salt in front of the altar was not part of it. It rises. It is a fish, the sea bishop of the old bestiaries: an angel shark as long as the nave is wide, flat and broad-finned, white as the rock salt and blushed rose along its edges like the cathedral's own stone, its back crusted with salt crystals that glitter in the light from the floor, a fringe of skin hanging round its head like the fringe of a cope, and rising off the top of its head between its eyes a tall cleft crest exactly like a mitre. The saltfin are his flock. Divers will call him the Bishop.\n\n")
                    + "Near, he swings his mitred head like a censer and a lane of salt smoke swings across you: step through just after it passes. Further off, salt comes down out of the roof on a chequered floor of squares, the black ones and then the white: step onto a square that has just been salted. Far off, his faithful come down the nave at you in files: stand between them.\n\n"
                    + "When he gives his benediction, a cross of salt light is laid on you and a ring goes out from it: get off the cross, then out of the ring.\n\n"
                    + "He has not come to be driven off. Nothing rots in his cathedral. He would like to keep it that way.",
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

        // THE BENEDICTION: a cross on the diver, a ring from its middle; a second cross turned; the salting
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            int last = Cross(m, p, c, SigWarn, Toward(p, c));
            if (phase >= 2)
            {
                Vector3 a = Toward(p, c);
                Vector3 turned = (a + new Vector3(a.z, 0f, -a.x)).normalized;
                last = Mathf.Max(last, Cross(m, p, c, last + 20, turned));
            }
            if (phase >= 3) last = Mathf.Max(last, Salting(m, p, c, last + 30, 2));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the benediction*", Gilt, 3.5f);
        }

        static int Cross(PitLeviathanMap m, Pawn p, Vector3 c, int warn, Vector3 along)
        {
            Vector3 across = new Vector3(along.z, 0f, -along.x);
            m.Blow(PitLeviathanMark.Lane, p, c - along * CrossLen, c + along * CrossLen, CrossHalf, 0f, warn, DamageDefOf.Burn, 10, 15, 50, 0f, SaltW, null);
            m.Blow(PitLeviathanMark.Lane, p, c - across * CrossLen * 0.6f, c + across * CrossLen * 0.6f, CrossHalf, 0f, warn, DamageDefOf.Burn, 10, 15, 50, 0f, Gilt, null);
            m.Blow(PitLeviathanMark.Ring, p, c, c, CrossRing, CrossRing - CrossRingW, warn + RingAfter, DamageDefOf.Burn, 8, 12, 40, 0f, Rose, null);
            return warn + RingAfter;
        }

        // the censer: a lane swinging across the line to the diver and back, a beat at a time
        void StartCenser(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            float a0 = Toward(p, target.DrawPos).AngleFlat();
            int warn = Warn(r, CenserWarn);
            int censers = Enraged(r) ? 2 : 1;
            int last = warn;
            for (int c = 0; c < censers; c++)
                for (int k = 0; k < CenserBeats; k++)
                {
                    float swing = CenserSwing * Mathf.Sin(k * Mathf.PI * 2f / (CenserBeats - 1)) * (c == 0 ? 1f : -1f);
                    Vector3 dir = Vector3Utility.FromAngleFlat(a0 + swing);
                    int when = warn + k * CenserBeat;
                    m.Blow(PitLeviathanMark.Lane, p, me, me + dir * CenserLen, CenserHalf, 0f, when, DamageDefOf.Burn, 6, 10, 30, 0f, c == 0 ? Smoke : Rose, null);
                    last = Mathf.Max(last, when);
                }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the censer swings*", Smoke, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the salting: a chequered grid of squares round the diver, the black squares then the white
        static int Salting(PitLeviathanMap m, Pawn p, Vector3 c, int warn, int waves)
        {
            int last = warn;
            for (int w = 0; w < waves; w++)
            {
                int when = warn + w * SaltingRest;
                for (int i = -SaltingN; i <= SaltingN; i++)
                    for (int j = -SaltingN; j <= SaltingN; j++)
                    {
                        if (((i + j) & 1) != (w & 1)) continue;
                        Vector3 at = c + new Vector3(i * Square, 0f, j * Square);
                        m.Blow(PitLeviathanMark.Disc, p, at, at, SquareR, 0f, when, DamageDefOf.Cut, 7, 11, 40, 0f, (w & 1) == 0 ? SaltW : Rose, null);
                    }
                last = when;
            }
            return last;
        }

        void StartSalting(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            int last = Salting(m, p, c, Warn(r, SaltingWarn), Enraged(r) ? 3 : 2);
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*salt from the roof*", SaltW, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the procession: files of discs walking down the nave at the diver a step a beat
        void StartProcession(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 along = Toward(p, c);
            Vector3 across = new Vector3(along.z, 0f, -along.x);
            float dist = (c - me).magnitude;
            Vector3 start = me + along * Mathf.Max(3f, dist - ProcSteps * ProcStep * 0.6f);
            int files = Enraged(r) ? ProcFilesEnraged : ProcFiles;
            float half = (files - 1) * 0.5f;
            int warn = Warn(r, ProcWarn);
            int last = warn;
            for (int f = 0; f < files; f++)
                for (int k = 0; k < ProcSteps; k++)
                {
                    Vector3 at = start + across * ((f - half) * ProcGap) + along * (k * ProcStep);
                    int when = warn + k * ProcBeat + (f % 2) * (ProcBeat / 2);
                    m.Blow(PitLeviathanMark.Disc, p, at, at, ProcR, 0f, when, DamageDefOf.Blunt, 8, 12, 40, 0f, f % 2 == 0 ? SaltW : Gilt, null);
                    last = Mathf.Max(last, when);
                }
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the procession*", Gilt, 3f);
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
                Drop(map, at, "OS_PitSalt", Rand.RangeInclusive(60, 100));
                Drop(map, at, "Silver", Rand.RangeInclusive(40, 70));
                Drop(map, at, "Cloth", Rand.RangeInclusive(30, 50));
                Drop(map, at, "Gold", Rand.RangeInclusive(10, 20));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*amen*", Rose, 3f);
            Find.LetterStack.ReceiveLetter("The Bishop is laid down",
                "He settles on the salt in front of the altar with his mitre bowed, and lies there, and the light under the floor comes up white again, and the saltfin, one by one, turn away from the altar and go back to licking the pillars.\n\n"
                + "Under where he lay was what he kept: rock salt, silver censers and plate, the vestments of whoever was here before, the gilt off the altar."
                + (head != null ? " Your divers have mounted his mitred head on a block of the altar's own rose salt." : "")
                + "\n\nPack him in the cathedral's salt and bake him and he will keep you as clean as his cathedral; cure him between sheets of kelp and slice him thin and he will teach you.",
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
                    Messages.Message("The Bishop has gone back up the nave to the altar and settled on the salt in front of it with his mitre bowed, and the light under the floor has come up again. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                if (dist <= CenserReach && Rand.Chance(0.6f)) StartCenser(map, r, target);
                else if (dist <= SaltingReach && Rand.Chance(0.6f)) StartSalting(map, r, target);
                else StartProcession(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Bishop's moves: " + e, 81241741); }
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
