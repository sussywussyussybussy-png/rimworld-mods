// THE PAINTED MARE (Design/PitLeviathans.md, the forty-fifth natural leviathan; the drowned fairground's, 14 Dec). A
// seahorse as tall as the carousel is wide, painted all over like a carousel galloper: dappled white, a red and gold
// saddle-cloth pattern down her flanks, a gilt mane that is her dorsal fin, glass eyes, a bridle of brass rings round
// her snout; her curled tail holds one of the carousel's twisted brass poles like a sceptre. She was the horse at the
// front of the carousel, the one every child wanted, and when the fair went under she got down off her pole and swam.
// Divers call her the Painted Mare.
//
//  WHY SHE COMES: by herself while divers are at the fair (Drift every check), more in the evening, six to ten, when the
//    naphtha flares are lit and the fair would have been busiest (EveningDrift); sooner when they take apart the stalls,
//    the dodgems, the ticket booth or the big wheel (+TakeBuild; PitSalvage), and much sooner if they take a carousel
//    horse off its pole, one of hers (+HorseBuild); soonest when they kill a barker cormorant, who calls the punters
//    to her ride (+KinBuild; FishSwim.cs). At OmenBuild (two less once she has been driven off), the omen: the steam
//    organ stops its three notes and starts the carousel's tune from the beginning, and the carousel speeds up,
//    empty, faster and faster, with one pole at the front bare.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE ROUND: a diver within RoundReach, three times in five: the carousel goes round her: spokes of brass pole
//      come out from her one after another, each a turn further on (RoundSpokes a revolution, RoundBeat apart, blunt
//      8-12, a stun of 20), and a second revolution half a spoke on; enraged, a third. Go round with it, behind the
//      spoke that has just gone.
//    - THE COCONUT SHY: a diver within ShyReach, three times in five: she bats prizes off the shelves at the diver
//      (ShyBalls discs, one on the diver and the rest about them, blunt 9-13, a stun of 25), and a second throw a beat
//      later where they have gone; enraged, a third. Keep moving.
//    - THE GALLOP: otherwise: she gallops at the diver, a wide lane from her right through them (blunt 10-16, a stun of
//      30), and on the beat the poles come down either side of the way she went (two lanes, PoleOff out); enraged, the
//      gallop again down the middle. Step aside, then step back.
//  SIGNATURE (the framework's): THE BIG WHEEL: cars come down in a ring round the diver one after another, going round
//    (WheelCars discs on a circle WheelR across, WheelBeat apart, blunt 8-12, a stun of 25), and then the hub on the
//    diver (a disc, blunt 12-18, a stun of 40); from the second phase the steam organ's three notes roll out from her
//    in rings (OrganNotes); at her last stand, the round as well. Get out between the cars before the hub, then time
//    the notes.
//    She fights to the end (provoked as she comes; the framework will not let her leave once provoked).
//  HER DISHES (PitLeviathanDishes.cs): painted mare kabayaki (her flesh split and grilled over charcoal in a sweet soy
//    glaze, laid over rice in a lacquer box, with sansho; cooked, a stove too), and for a day its eater goes at
//    everything at a gallop (OS_PitPaintedMareGallop: moving +0.1); painted mare namerou (her raw flesh chopped on the
//    board with miso, ginger, spring onion and shiso until it holds together; raw), and for a day its eater would go
//    round again (OS_PitPaintedMareRound: mental break threshold -0.04).
//  SLAIN: her painted head and gilt mane on one of the carousel's twisted brass poles, set in a base like a carousel
//    galloper taken off its ride (OS_PitPaintedMareHead), and what she had gathered: steel 40-70 (brass poles and the
//    big wheel's bolts), silver 40-70 (the fair's takings, in a tin), gold 2-5 (the gilt off the carousel) and cloth
//    20-35 (striped canopies).
//
// ErrorOnce 81241703 (the kill, in FishSwim.cs), 81241704 (taken, in PitSalvage), 81241705 (her moves); 81241706 her
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class PaintedMare : PitLeviathan
    {
        public override string Key { get { return "PaintedMare"; } }
        public override string Biome { get { return "Fair"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Painted Mare"; } }
        public override string BroodCall { get { return "tosses her gilt mane, and the steam organ starts the carousel's tune"; } }

        public const string FishDef = "Fish_Pit_PaintedMare", HeadDef = "OS_PitPaintedMareHead", KinFish = "Fish_Pit_BarkerShark";
        public const float OmenBuild = 6f, Drift = 0.006f, EveningDrift = 0.012f, TakeBuild = 1f, HorseBuild = 3f, KinBuild = 0.5f;
        public const float Reach = 42f, RoundReach = 12f, RoundLen = 13f, RoundHalf = 0.75f;
        public const float ShyReach = 26f, ShyR = 2.2f, ShyScatter = 4.5f;
        public const float GallopHalf = 1.5f, GallopOver = 8f, PoleOff = 3.4f, PoleHalf = 0.8f;
        public const float WheelR = 6.5f, CarR = 2.0f, HubR = 2.6f, NoteStep = 3.5f, RoundBig = 14f;
        public const int MoveGap = 500, MoveGapEnraged = 330;
        public const int RoundWarn = 90, RoundSpokes = 6, RoundBeat = 12;
        public const int ShyWarn = 100, ShyBalls = 5, ShyBeat = 40;
        public const int GallopWarn = 110, GallopBeat = 34;
        public const int SigWarn = 150, WheelCars = 8, WheelBeat = 14, HubLag = 30, OrganNotes = 3, NoteBeat = 24;
        static readonly Color Scarlet = new Color(0.85f, 0.15f, 0.15f), Gilt = new Color(0.95f, 0.78f, 0.3f), Dapple = new Color(0.97f, 0.95f, 0.9f), Brass = new Color(0.8f, 0.62f, 0.25f), Sky = new Color(0.45f, 0.7f, 0.95f);

        static bool AtTheFair(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Fair";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("PaintedMare");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Gilt, 3f);
        }

        // From CompPitSalvage: a stall, the dodgems, the ticket booth or the big wheel taken apart; or a carousel horse.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!AtTheFair(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName.EndsWith("Lit", StringComparison.Ordinal)) defName = defName.Substring(0, defName.Length - 3);
            if (defName == "Galloper") Add(map, at, HorseBuild, "*the organ misses a note*");
            else if (defName == "PrizeStall" || defName == "Dodgem" || defName == "TicketBooth" || defName == "BigWheel") Add(map, at, TakeBuild, "*a whinny, far off*");
        }

        // From FishPawn.Kill: a barker cormorant, who calls the punters to her ride, killed at the fair.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!AtTheFair(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*roll up, roll up*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 18 && h < 22 ? EveningDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the tune*", Gilt, 2.5f);
                Messages.Message("The steam organ in the drowned fair has stopped its three notes, and started, from the beginning, the carousel's tune. The carousel is going round faster, empty, faster than it ever turned, and one pole at the front of it is bare. Something is coming to take its ride.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Painted Mare returns" : "The Painted Mare",
                    (r.scarred
                        ? "It is the Painted Mare again, round for another ride, the paint chipped where your divers marked her and her gilt mane laid back.\n\n"
                        : "Off the front of the carousel, where the bare pole is, comes the horse every child wanted: a seahorse as tall as the carousel is wide, painted all over like a carousel galloper, dappled white with a red and gold saddle-cloth down her flanks, a gilt mane down her back, glass eyes, brass rings for a bridle round her snout, and in her curled tail one of the carousel's twisted brass poles, held like a sceptre. When the fair went under she got down off her pole and swam. Divers will call her the Painted Mare.\n\n")
                    + "Near, the carousel goes round her: spokes of brass pole come out from her one after another, each a turn further on: go round with it, behind the spoke that has just gone. Further off, she bats the prizes off the shelves at you, coconut-shy fashion, and then again where you went: keep moving. Far off, she gallops at you, straight down a lane, and on the beat the poles come down either side of where she went: step aside, then step back into the middle.\n\n"
                    + "For the big wheel, its cars come down round you one after another, and then the hub on you: get out between the cars before it lands, and then time the organ's notes as they roll out from her.\n\n"
                    + "She has not come to be driven off. She will have her ride.",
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

        // THE BIG WHEEL: cars down round the diver one after another, then the hub; the organ's notes; the round
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target != null ? target.DrawPos : me; c.y = 0f;
            float turn = Rand.Range(0f, 360f);
            int last = SigWarn;
            for (int i = 0; i < WheelCars; i++)
            {
                Vector3 at = c + Vector3Utility.FromAngleFlat(turn + i * 360f / WheelCars) * WheelR;
                int when = SigWarn + i * WheelBeat;
                m.Blow(PitLeviathanMark.Disc, p, at, at, CarR, 0f, when, DamageDefOf.Blunt, 8, 12, 25, 0f, i % 2 == 0 ? Scarlet : Sky, null);
                last = when;
            }
            last += HubLag;
            m.Blow(PitLeviathanMark.Disc, p, c, c, HubR, 0f, last, DamageDefOf.Blunt, 12, 18, 40, 0f, Gilt, null);
            if (phase >= 2)
            {
                for (int i = 0; i < OrganNotes; i++)
                {
                    float inner = 2f + i * NoteStep * 2f;
                    int when = last + NoteBeat * (i + 1);
                    m.Blow(PitLeviathanMark.Ring, p, me, me, inner + NoteStep, inner, when, DamageDefOf.Blunt, 7, 11, 20, 0f, i % 2 == 0 ? Brass : Dapple, null);
                }
                last += NoteBeat * OrganNotes;
            }
            if (phase >= 3) last = Mathf.Max(last, Round(m, p, last + 30, 2, RoundBig));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the big wheel*", Gilt, 3.5f);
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
                    Messages.Message("The Painted Mare has gone back round the carousel and out of sight, and the organ has gone back to its three notes. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                if (dist <= RoundReach && Rand.Chance(0.6f)) StartRound(map, r, target);
                else if (dist <= ShyReach && Rand.Chance(0.6f)) StartShy(map, r, target);
                else StartGallop(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Painted Mare's moves: " + e, 81241705); }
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

        // the round: spokes out from her one after another, each a turn on; each revolution half a spoke further round
        static int Round(PitLeviathanMap m, Pawn p, int warn, int turns, float len)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            float start = Rand.Range(0f, 360f), gap = 360f / RoundSpokes;
            int last = warn;
            for (int t = 0; t < turns; t++)
                for (int i = 0; i < RoundSpokes; i++)
                {
                    Vector3 dir = Vector3Utility.FromAngleFlat(start + (i + t * 0.5f) * gap);
                    int when = warn + (t * RoundSpokes + i) * RoundBeat;
                    m.Blow(PitLeviathanMark.Lane, p, me, me + dir * len, RoundHalf, 0f, when, DamageDefOf.Blunt, 8, 12, 20, 0f, i % 2 == 0 ? Brass : Dapple, null);
                    last = when;
                }
            return last;
        }

        void StartRound(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int last = Round(m, p, Warn(r, RoundWarn), Enraged(r) ? 3 : 2, RoundLen);
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*round and round*", Brass, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the coconut shy: prizes at the diver and about them, then again where they went
        void StartShy(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, ShyWarn);
            int throws = Enraged(r) ? 3 : 2;
            Vector3 c = target.DrawPos; c.y = 0f;
            int last = warn;
            for (int t = 0; t < throws; t++)
            {
                int when = warn + t * ShyBeat;
                for (int i = 0; i < ShyBalls; i++)
                {
                    Vector3 at = i == 0 ? c : c + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(ShyR * 1.2f, ShyScatter);
                    m.Blow(PitLeviathanMark.Disc, p, at, at, ShyR, 0f, when, DamageDefOf.Blunt, 9, 13, 25, 0f, t % 2 == 0 ? Scarlet : Gilt, null);
                }
                last = when;
                // the next throw goes where they are likely to have gone: a step on, toward her far side
                c += Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * ShyScatter;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*three a penny*", Scarlet, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the gallop: a lane right through the diver, then the poles either side; enraged, the gallop again
        void StartGallop(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 along = Toward(p, c);
            Vector3 across = new Vector3(along.z, 0f, -along.x);
            Vector3 end = c + along * GallopOver;
            int warn = Warn(r, GallopWarn);
            m.Blow(PitLeviathanMark.Lane, p, me, end, GallopHalf, 0f, warn, DamageDefOf.Blunt, 10, 16, 30, 0f, Dapple, null);
            int when = warn + GallopBeat;
            m.Blow(PitLeviathanMark.Lane, p, me + across * PoleOff, end + across * PoleOff, PoleHalf, 0f, when, DamageDefOf.Blunt, 9, 13, 25, 0f, Brass, null);
            m.Blow(PitLeviathanMark.Lane, p, me - across * PoleOff, end - across * PoleOff, PoleHalf, 0f, when, DamageDefOf.Blunt, 9, 13, 25, 0f, Brass, null);
            int last = when;
            if (Enraged(r))
            {
                last = when + GallopBeat;
                m.Blow(PitLeviathanMark.Lane, p, me, end, GallopHalf, 0f, last, DamageDefOf.Blunt, 10, 16, 30, 0f, Scarlet, null);
            }
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the gallop*", Dapple, 3f);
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
                Drop(map, at, "Silver", Rand.RangeInclusive(40, 70));
                Drop(map, at, "Gold", Rand.RangeInclusive(2, 5));
                Drop(map, at, "Cloth", Rand.RangeInclusive(20, 35));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*...*", Dapple, 3f);
            Find.LetterStack.ReceiveLetter("The Painted Mare's last ride",
                "She goes down slowly, curling round her brass pole the way a seahorse curls round a stem, and settles on the boards in front of the carousel, glass eyes open, paint chipped. The carousel slows, and slows, and stops, for the first time since the fair went under. The steam organ plays the last bar of the tune, and then nothing, not even its three notes.\n\n"
                + "Where she had kept them, behind the organ, were the things she had gathered: brass poles and the big wheel's bolts, the fair's takings in a tin, the gilt off the carousel in flakes, and the striped canopies of the stalls, folded."
                + (head != null ? " Your divers have set her painted head and gilt mane on one of the carousel's twisted brass poles, in a base, like a galloper taken off its ride." : "")
                + "\n\nHer flesh is rich and firm: split and grilled in a sweet glaze over rice, or chopped raw on the board with miso and ginger until it holds together.",
                LetterDefOf.PositiveEvent, head != null ? new LookTargets(head) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
