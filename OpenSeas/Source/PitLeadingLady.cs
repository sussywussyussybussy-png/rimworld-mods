// THE LEADING LADY (Design/PitLeviathans.md, the forty-fourth natural leviathan; the drowned theatre's, 14 Dec). A
// lionfish longer than the theatre's stage is deep: banded cream and claret from nose to tail like a striped costume,
// her pectoral fins two great fans of feathered rays she holds out like a boa, a crown of long venomous dorsal spines,
// a pair of plumed tentacles over her eyes like an aigrette. She had top billing the night the town went under and has
// been waiting in the wings ever since for her cue. Divers call her the Leading Lady.
//
//  WHY SHE COMES: by herself while divers are at the theatre (Drift every check), more in the evening, seven to eleven,
//    when the curtain would have gone up (EveningDrift); sooner when they take apart the seats and the boxes
//    (+TakeBuild; PitSalvage), and much sooner if they take down the great curtain, hers (+CurtainBuild); soonest when
//    they kill an understudy, the creature that would go on in her place (+KinBuild; FishSwim.cs). At OmenBuild (two
//    less once she has been driven off), the omen: the house lights go down, the great curtain goes up by itself, and a
//    single spotlight finds the empty stage; the understudies hide.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE FAN DANCE: a diver within FanReach, three times in five: she sweeps her two fans out, and their rays come out
//      at the diver in a half-circle of spokes (FanRays lanes, cut 8-12, a stun of 20), then behind her a beat later;
//      enraged, the first half again, turned half a gap. Stand between the rays.
//    - THE SPINES: a diver within SpineReach, three times in five: she turns her back and lets fly her dorsal spines in a
//      fan of darts at the diver (SpineDarts thin lanes, stab 6-10, a stun of 10, and their venom: toxic buildup
//      +SpineVenom); enraged, a second volley fanned between the first. Step between the darts.
//    - THE CURTAIN: otherwise: the great curtain comes down at the diver in folds, one after another (CurtainFolds walls
//      across the way to them, blunt 8-12, a stun of 25), each with one gap where the two halves meet, never in the same
//      place twice; enraged, two more folds. Find the gap.
//  SIGNATURE (the framework's): THE SHOWSTOPPER: the spotlight finds the diver (a disc, burn 12-18, a stun of 50: the
//    limelight's heat), and then the applause rolls out from her in rings (ShowRings); from the second phase her spines
//    fly all round her (SpineRound darts, more at the later phases, venomous). At her last stand, the curtain too. Get
//    out of the light, then time the rings, then stand between the spines.
//    She fights to the end (provoked as she comes; the framework will not let her leave once provoked).
//  HER DISHES (PitLeviathanDishes.cs): leading lady karaage (her flesh cut in fillets, the spines snipped, dusted in
//    potato starch and fried, and the fried fins fanned out round the plate like her costume, with ponzu; cooked, a stove
//    too), and for a day its eater has star quality (OS_PitLeadingLadyLimelight: social impact +0.2); leading lady
//    usuzukuri (her white flesh sliced so thin the plate shows through, laid out in a fan like hers, with momiji oroshi
//    and ponzu; raw), and for a day its eater knows how to work a room (OS_PitLeadingLadyPoise: negotiation ability
//    +0.15).
//  SLAIN: one of her fans spread on a gilt frame like a lady's fan in a theatre foyer, with her name card off the dressing
//    room door (OS_PitLeadingLadyFan), and what she had gathered in the wings: cloth 30-50 (her costumes), silver 50-80
//    (the box office's takings), gold 3-6 (her stage jewellery) and chocolate 6-12 (boxes of it, left at the stage
//    door for her).
//
// ErrorOnce 81241695 (the kill, in FishSwim.cs), 81241696 (taken, in PitSalvage), 81241697 (her moves); 81241698 her
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class LeadingLady : PitLeviathan
    {
        public override string Key { get { return "LeadingLady"; } }
        public override string Biome { get { return "Stage"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Leading Lady"; } }
        public override string BroodCall { get { return "sweeps her fans out, and the house lights go down"; } }

        public const string FishDef = "Fish_Pit_LeadingLady", FanDef = "OS_PitLeadingLadyFan", KinFish = "Fish_Pit_Understudy";
        public const float OmenBuild = 6f, Drift = 0.006f, EveningDrift = 0.012f, TakeBuild = 1f, CurtainBuild = 3f, KinBuild = 0.5f;
        public const float Reach = 42f, FanReach = 11f, FanLen = 12f, FanHalf = 0.8f;
        public const float SpineReach = 26f, SpineLen = 30f, SpineHalf = 0.55f, SpineSpread = 9f, SpineVenom = 0.06f;
        public const float FoldWidth = 30f, FoldHalf = 1.1f, FoldGap = 3.2f, FoldStep = 3.5f;
        public const float SpotR = 4.5f, RingStep = 3.5f, RoundLen = 22f;
        public const int MoveGap = 500, MoveGapEnraged = 330;
        public const int FanWarn = 90, FanRays = 7, FanBeat = 30;
        public const int SpineWarn = 100, SpineDarts = 5, SpineBeat = 26;
        public const int CurtainWarn = 110, CurtainFolds = 3, CurtainBeat = 30;
        public const int SigWarn = 160, ShowRings = 3, RingBeat = 24, SpineRound = 8, RoundLag = 50;
        static readonly Color Claret = new Color(0.6f, 0.1f, 0.18f), Cream = new Color(0.98f, 0.92f, 0.8f), Gilt = new Color(0.95f, 0.78f, 0.3f), Velvet = new Color(0.45f, 0.05f, 0.1f), Limelight = new Color(1f, 0.97f, 0.8f), Venom = new Color(0.65f, 0.9f, 0.35f);

        static bool AtTheTheatre(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Stage";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("LeadingLady");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Gilt, 3f);
        }

        // From CompPitSalvage: the seats, a box, or the great curtain taken apart.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!AtTheTheatre(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName == "StageCurtain") Add(map, at, CurtainBuild, "*somebody hisses in the wings*");
            else if (defName == "TheatreSeats" || defName == "TheatreBox") Add(map, at, TakeBuild, "*a cough from the stalls*");
        }

        // From FishPawn.Kill: an understudy, who would go on in her place, killed at the theatre.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!AtTheTheatre(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*the show must go on*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 19 && h < 23 ? EveningDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*hush*", Gilt, 2.5f);
                Messages.Message("The house lights in the drowned theatre have gone down, all of them at once, the way they do before a performance. The great curtain is going up by itself, slowly, on the empty stage, and a single spotlight has come on and found the middle of it. The understudies have all gone and hidden. Somebody is about to make an entrance.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Leading Lady returns" : "The Leading Lady",
                    (r.scarred
                        ? "It is the Leading Lady again, back for another performance, with your divers' marks across her stripes and her fans held out wider than before. Somebody has been at her curtain.\n\n"
                        : "Into the spotlight, out of the wings, comes the star: a lionfish longer than the stage is deep, banded cream and claret from nose to tail like a striped costume, her pectoral fins two great fans of feathered rays held out like a boa, a crown of long spines down her back, a plume over each eye. She had top billing the night the town went under and has been waiting in the wings for her cue ever since. She has it now. Divers will call her the Leading Lady.\n\n")
                    + "Near, she does her fan dance, and the rays of her fans come out at you in spokes: stand between them. Further off, she turns her back and lets fly her spines in a fan of darts, and their venom builds in the blood: step between the darts. And far off, she brings the great curtain down at you in folds, one after another: each fold has one gap, where its two halves meet, and never in the same place twice. Find it.\n\n"
                    + "For her showstopper, the spotlight finds you: get out of the light, then time the applause as it rolls out from her, then stand between her spines.\n\n"
                    + "She has not come to be driven off. She will finish the performance.",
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

        // the spines' venom
        static void Envenom(Pawn hit)
        {
            if (hit == null || hit.Dead || hit.health == null || HediffDefOf.ToxicBuildup == null) return;
            HealthUtility.AdjustSeverity(hit, HediffDefOf.ToxicBuildup, SpineVenom);
        }

        // THE SHOWSTOPPER: the spotlight on the diver, the applause rolling out from her, her spines all round
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target != null ? target.DrawPos : me; c.y = 0f;
            m.Blow(PitLeviathanMark.Disc, p, c, c, SpotR, 0f, SigWarn, DamageDefOf.Burn, 12, 18, 50, 0f, Limelight, null);
            int last = SigWarn;
            for (int i = 0; i < ShowRings; i++)
            {
                float inner = 2f + i * RingStep * 2f;
                int when = SigWarn + RingBeat * (i + 1);
                m.Blow(PitLeviathanMark.Ring, p, me, me, inner + RingStep, inner, when, DamageDefOf.Blunt, 7, 11, 20, 0f, i % 2 == 0 ? Gilt : Cream, null);
                last = when;
            }
            if (phase >= 2)
            {
                int darts = SpineRound + 2 * Mathf.Max(0, phase - 2);
                float turn = Rand.Range(0f, 360f / darts);
                int when = last + RoundLag;
                for (int i = 0; i < darts; i++)
                {
                    Vector3 dir = Vector3Utility.FromAngleFlat(turn + i * 360f / darts);
                    m.Blow(PitLeviathanMark.Lane, p, me, me + dir * RoundLen, SpineHalf, 0f, when, DamageDefOf.Stab, 6, 10, 10, 0f, Venom, Envenom);
                }
                last = when;
            }
            if (phase >= 3 && target != null) last = Mathf.Max(last, Curtain(m, p, target.DrawPos, last + 40, CurtainFolds));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the showstopper*", Gilt, 3.5f);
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
                    Messages.Message("The Leading Lady has swept off into the wings, and the curtain has come down behind her. The house lights are coming up. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                if (dist <= FanReach && Rand.Chance(0.6f)) StartFan(map, r, target);
                else if (dist <= SpineReach && Rand.Chance(0.6f)) StartSpines(map, r, target);
                else StartCurtain(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Leading Lady's moves: " + e, 81241697); }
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

        // a half-circle of rays from her, centred on 'facing' degrees, turned by 'shift' of a gap
        static void HalfFan(PitLeviathanMap m, Pawn p, Vector3 me, float facing, float shift, int when, Color col)
        {
            float gap = 180f / (FanRays - 1);
            for (int i = 0; i < FanRays; i++)
            {
                Vector3 dir = Vector3Utility.FromAngleFlat(facing - 90f + (i + shift) * gap);
                m.Blow(PitLeviathanMark.Lane, p, me, me + dir * FanLen, FanHalf, 0f, when, DamageDefOf.Cut, 8, 12, 20, 0f, col, null);
            }
        }

        // the fan dance: the rays toward the diver, then behind her; enraged, the first half again, turned half a gap
        void StartFan(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            float facing = Toward(p, target.DrawPos).AngleFlat();
            int warn = Warn(r, FanWarn);
            HalfFan(m, p, me, facing, 0f, warn, Claret);
            HalfFan(m, p, me, facing + 180f, 0f, warn + FanBeat, Cream);
            int last = warn + FanBeat;
            if (Enraged(r))
            {
                HalfFan(m, p, me, facing, 0.5f, last + FanBeat, Claret);
                last += FanBeat;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the fan dance*", Cream, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the spines: a fan of darts at the diver; enraged, a second volley between the first
        void StartSpines(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            float facing = Toward(p, target.DrawPos).AngleFlat();
            int warn = Warn(r, SpineWarn);
            int volleys = Enraged(r) ? 2 : 1;
            int last = warn;
            for (int v = 0; v < volleys; v++)
            {
                int when = warn + v * SpineBeat;
                for (int i = 0; i < SpineDarts; i++)
                {
                    float a = facing + (i - (SpineDarts - 1) / 2f + v * 0.5f) * SpineSpread;
                    Vector3 dir = Vector3Utility.FromAngleFlat(a);
                    m.Blow(PitLeviathanMark.Lane, p, me, me + dir * SpineLen, SpineHalf, 0f, when, DamageDefOf.Stab, 6, 10, 10, 0f, Venom, Envenom);
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the spines*", Venom, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the curtain: folds coming down across the way to the diver, nearest her first, each with one gap
        static int Curtain(PitLeviathanMap m, Pawn p, Vector3 to, int warn, int folds)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = to; c.y = 0f;
            Vector3 along = Toward(p, c);
            Vector3 across = new Vector3(along.z, 0f, -along.x);
            int last = warn;
            float prev = 99f;
            for (int i = 0; i < folds; i++)
            {
                Vector3 mid = c + along * ((i - (folds - 1) / 2f) * FoldStep);
                float g;
                do g = Rand.Range(-FoldWidth / 2f + FoldGap * 2f, FoldWidth / 2f - FoldGap * 2f); while (Mathf.Abs(g - prev) < FoldGap * 1.5f);
                prev = g;
                Vector3 l0 = mid - across * (FoldWidth / 2f), l1 = mid + across * (g - FoldGap / 2f);
                Vector3 r0 = mid + across * (g + FoldGap / 2f), r1 = mid + across * (FoldWidth / 2f);
                int when = warn + i * CurtainBeat;
                Color col = i % 2 == 0 ? Velvet : Claret;
                m.Blow(PitLeviathanMark.Lane, p, l0, l1, FoldHalf, 0f, when, DamageDefOf.Blunt, 8, 12, 25, 0f, col, null);
                m.Blow(PitLeviathanMark.Lane, p, r0, r1, FoldHalf, 0f, when, DamageDefOf.Blunt, 8, 12, 25, 0f, col, null);
                last = when;
            }
            return last;
        }

        void StartCurtain(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int last = Curtain(m, p, target.DrawPos, Warn(r, CurtainWarn), CurtainFolds + (Enraged(r) ? 2 : 0));
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the curtain*", Velvet, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing fan = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(FanDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                fan = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (fan == null || !GenPlace.TryPlaceThing(fan, at, map, ThingPlaceMode.Near)) fan = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Cloth", Rand.RangeInclusive(30, 50));
                Drop(map, at, "Silver", Rand.RangeInclusive(50, 80));
                Drop(map, at, "Gold", Rand.RangeInclusive(3, 6));
                Drop(map, at, "Chocolate", Rand.RangeInclusive(6, 12));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*...*", Cream, 3f);
            Find.LetterStack.ReceiveLetter("The Leading Lady's last curtain",
                "She sinks to the boards in the middle of the stage, fans spread out round her like the skirts of a gown, and lies there in the spotlight, and does not get up. For a moment nothing at all happens. Then the great curtain comes down by itself, slowly, in front of her, and the spotlight goes out, and somewhere in the dark of the gilt boxes something that might be a creature of the place and might be the theatre settling begins to clap, and stops.\n\n"
                + "In the wings, where she had gathered it, was everything the theatre had: costumes in heaps, the box office's takings, her stage jewellery, and boxes and boxes of chocolates, left at the stage door for her and never opened."
                + (fan != null ? " Your divers have spread one of her fans on a gilt frame, the way a lady's fan is hung in a theatre foyer, with her name card off the dressing room door." : "")
                + "\n\nHer flesh is white and sweet: fried as karaage with her fins fanned round the plate, or raw, sliced so thin the plate shows through.",
                LetterDefOf.PositiveEvent, fan != null ? new LookTargets(fan) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
