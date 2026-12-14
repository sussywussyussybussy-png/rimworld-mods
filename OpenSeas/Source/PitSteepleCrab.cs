// THE STEEPLE CRAB (Design/PitLeviathans.md, the seventh leviathan; the second layer's, 13 Dec). A hermit crab grown
// as big as a house, that lives in the drowned town's church steeple: it carries the whole tower on its back, slates,
// clock face and all, with the bell still hanging in the belfry and ringing when it walks. It lives in the sunken city
// (the "City" season of the second layer), and the city's houses are all the shells it has ever looked at.
//
//  WHY IT COMES: the city is being taken apart. Every piece of the sunken city taken apart is a shell it might have
//    moved into (+1). It forgets slowly (0.004 every 250 ticks). At 7 (5 once it has been driven off) the omen: the
//    bell, somewhere out in the streets, rings once by itself, and every doorway in the city creaks; an hour later it
//    comes, walking out of the streets away from the divers.
//  THE SHELL: when it has lost fifteen hundredths of its health since it last came out (WithdrawAfter), it pulls itself
//    up into the steeple (OS_PitSteepleWithdrawn: it takes three twentieths of the harm) and stays there for ten
//    seconds (WithdrawTicks), and the first thing it does when it comes out is toll the bell. Hit it hard and fast, or
//    wait for it.
//  MOVES (every 860 ticks or so; 500 enraged; warnings three fifths as long enraged):
//    - CLAW: a short lane five cells long from it at the nearest diver (warned 120): the great claw (cut 16-24, a stun
//      of 40), and it steps up to the end of it.
//    - TOLL: when a diver is within five of it, or when it comes out of the steeple, a ring round itself (5, warned 180):
//      it shakes the tower and the bell swings, and whoever is inside the ring is deafened and dazed (blunt 3-6 and a
//      long stun of 200).
//    - SETTLE: when the diver it is after is six to fourteen cells off, a disc on them (2.4, warned 200): it heaves the
//      whole steeple up and comes down on it there (blunt 14-22, a stun of 120). It stays where it lands.
//  It leaves if no diver is within 24 of it for 3000 ticks, and is driven off at three tenths the first time.
//  SLAIN: the bell out of its belfry (OS_PitSteepleBell, a trophy), what the steeple was built of (sandstone blocks
//    40-80), and the church plate that was still in the tower (gold 10-30).
//
// ErrorOnce 81241118 (the salvage hook). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas
{
    public class SteepleCrab : PitLeviathan
    {
        public override string Key { get { return "SteepleCrab"; } }
        public override string Biome { get { return "City"; } }
        public override string Fish { get { return "Fish_Pit_SteepleCrab"; } }
        public override string Name { get { return "the Steeple Crab"; } }
        public override string BroodCall { get { return "rings its bell for a service, and the sunken city's creatures come out of the doorways to it"; } }

        // THE BELL TOLLS: rings of sound go out from it one after another, each a band with the ground between them safe;
        // three (four at its last stand), each struck a little after the last
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            int n = phase >= 3 ? 4 : 3;
            for (int i = 0; i < n; i++)
            {
                float outer = 4f + i * 4.5f;
                m.Band(p, p.DrawPos, outer, outer - 2f, 130 + i * (phase >= 2 ? 35 : 50), DamageDefOf.Blunt, 6, 10, 150, new Color(1f, 0.85f, 0.45f));
            }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2.4f), map, "*DONG*", new Color(1f, 0.85f, 0.45f), 4f);
        }

        public const string WithdrawnDef = "OS_PitSteepleWithdrawn", BellDef = "OS_PitSteepleBell";
        public const float OmenBuild = 7f, TakenBuild = 1f, Fade = 0.004f, Alone = 24f, WithdrawAfter = 0.15f;
        public const int AloneFor = 3000, MoveGap = 860, MoveGapEnraged = 500, WithdrawTicks = 600;
        public const int ClawWarn = 120, TollWarn = 180, SettleWarn = 200;
        public const float ClawLen = 5f, ClawHalf = 1.0f, TollR = 5f, SettleR = 2.4f, SettleMin = 6f, SettleMax = 14f, Reach = 26f;
        const int MoveClaw = 1, MoveToll = 2, MoveSettle = 3;
        static readonly Color Bronze = new Color(0.95f, 0.75f, 0.4f), Slate = new Color(0.7f, 0.75f, 0.85f), Red = new Color(1f, 0.4f, 0.3f), Stone = new Color(0.9f, 0.85f, 0.75f);

        // A piece of the sunken city was taken apart: a shell it might have moved into.
        public static void Taken(Map map, IntVec3 at)
        {
            if (map == null) return;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != "City") return;
            PitLeviathanRecord r = PitLeviathans.Rec("SteepleCrab");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += TakenBuild;
            float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
            if (r.build >= mark - 2f && r.build < mark && at.IsValid)
                MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, "*far off in the streets, a bell, very faintly*", Bronze, 3.5f);
        }

        static bool Withdrawn(Pawn p)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(WithdrawnDef);
            return h != null && p.health != null && p.health.hediffSet.HasHediff(h);
        }

        static void ComeOut(Pawn p)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(WithdrawnDef);
            Hediff u = h == null || p.health == null ? null : p.health.hediffSet.GetFirstHediffOfDef(h);
            if (u != null) p.health.RemoveHediff(u);
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) { r.build = Mathf.Max(0f, r.build - Fade); return; }
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                // every doorway in the city creaks
                int n = 0;
                List<Building> doors = map.listerBuildings.allBuildingsNonColonist;
                for (int i = 0; i < doors.Count && n < 24; i++)
                {
                    if (!Rand.Chance(0.15f)) continue;
                    n++;
                    MoteMaker.ThrowText(doors[i].DrawPos + new Vector3(0f, 0f, 0.8f), map, Rand.Bool ? "*creak*" : "*the stones shift*", Stone, 3.5f);
                }
                SoundDef bell = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Bar_Bell");
                if (bell != null) bell.PlayOneShotOnCamera(map);
                Messages.Message("Somewhere out in the streets of the sunken city a bell rang, once, by itself, a deep cracked note that went on a long time, and all through the town the doorways creaked in their frames." + (r.drivenOff > 0 ? " It has been here before." : " Too many of the houses have been taken apart."),
                    MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            if (r.state == PitLeviathanRecord.Omen)
            {
                if (now - r.omenTick < OmenTicks) return;
                Pawn p = Spawn(map, r);
                if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                r.build = 0f;
                r.insideHp = 1f; r.bareUntil = -1;
                Provoke(r);
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Steeple Crab comes again" : "The Steeple Crab",
                    (r.scarred
                        ? "The steeple is walking down the street again: the hermit crab your divers drove off, with the slates knocked off one side of its tower and the scars on its claws. It has come back for the houses.\n\n"
                        : "The church steeple of the sunken city is walking down the street. Under it, holding it up on its back the way a hermit crab holds up a whelk, is a crab as big as a house, with a claw as long as a cart and legs like the town's lamp posts. The bell is still in the belfry and swings when it walks. Every house your divers have taken apart was a shell it might have moved into.\n\n")
                    + "Hurt it fast and it pulls itself up into the steeple, where it can hardly be hurt, for a while; when it comes out it rings the bell.\n\n"
                    + "Watch the floor. A short lane from it means the claw is coming along it. A ring round it means it is going to shake the tower and ring the bell: whoever is inside the ring is deafened and dazed. A disc under a diver some way off means it is going to heave the whole steeple up and come down there.\n\n"
                    + "Keep away from it for a while and it will go back into the streets.",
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

        public override void Present(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            float hp = Hp(p);
            r.lastHp = hp;
            if (r.state == PitLeviathanRecord.Fleeing || r.state == PitLeviathanRecord.Leaving)
            {
                if (p.Position.InHorDistOf(r.moveA.ToIntVec3(), 3f) || now > r.moveEnd)
                {
                    bool fled = r.state == PitLeviathanRecord.Fleeing;
                    p.Destroy();
                    r.pawn = null; r.lastLeft = now;
                    r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                    if (fled)
                    {
                        r.drivenOff++;
                        Find.LetterStack.ReceiveLetter("The Steeple Crab is driven off", "The steeple has gone off down the streets at a run, lurching, the bell clanging, and round a corner, and the sound of it went on a long time after. It is badly hurt and it is not dead, and it will remember who was taking the houses apart.", LetterDefOf.PositiveEvent);
                    }
                    else Messages.Message("The Steeple Crab has walked off into the streets, the bell swinging, and the sound of it is gone. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            // the shell: hurt fast, it pulls itself up into the steeple; out again, it tolls
            if (Withdrawn(p))
            {
                if (now < r.bareUntil) { if (p.jobs != null && p.CurJobDef != JobDefOf.Wait_Combat) Hold(p, r.bareUntil - now); return; }
                ComeOut(p);
                r.insideHp = hp;
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it comes out of the steeple*", Slate, 3f);
                r.move = 0;
                StartToll(map, r);
                r.nextMove = now + (Enraged(r) ? MoveGapEnraged : MoveGap) + Rand.Range(0, 200);
                return;
            }
            if (r.move == 0 && hp < r.insideHp - WithdrawAfter)
            {
                Give(p, WithdrawnDef);
                r.bareUntil = now + WithdrawTicks;
                Hold(p, WithdrawTicks);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it pulls itself up into the steeple*", Slate, 3.5f);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            float dist = target == null ? 1e9f : (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Alone) r.calmTicks += 30; else r.calmTicks = 0;
            if (r.calmTicks > AloneFor) { Leave(r, false); return; }
            if (r.move != 0 || target == null) return;
            if (now < r.nextMove || dist > Reach) return;
            if (dist <= TollR && Rand.Chance(0.45f)) StartToll(map, r);
            else if (dist <= ClawLen + 1f) StartClaw(map, r, target);
            else if (dist >= SettleMin && dist <= SettleMax) StartSettle(map, r, target);
            else return;      // too far: it walks closer (it is hunting) and tries again
            r.nextMove = now + (Enraged(r) ? MoveGapEnraged : MoveGap) + Rand.Range(0, 200);
        }

        int Warn(PitLeviathanRecord r, int ticks) { return Enraged(r) ? ticks * 3 / 5 : ticks; }

        static void Hold(Pawn p, int warn)
        {
            if (p.jobs != null) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
        }

        void StartClaw(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 from = p.DrawPos; from.y = 0f;
            Vector3 dir = target.DrawPos - from; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) return;
            r.move = MoveClaw;
            int warn = Warn(r, ClawWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = from; r.moveB = from + dir.normalized * ClawLen;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Lane, r.moveA, r.moveB, ClawHalf, r.moveFire, Red);
            p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the great claw opens*", Red, 3f);
        }

        void StartToll(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            r.move = MoveToll;
            int warn = Warn(r, TollWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = p.DrawPos; r.moveA.y = 0f;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Ring, r.moveA, r.moveA, TollR, r.moveFire, Bronze);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the tower sways, and the bell with it*", Bronze, 3f);
        }

        void StartSettle(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            r.move = MoveSettle;
            int warn = Warn(r, SettleWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = target.DrawPos; r.moveA.y = 0f;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Disc, r.moveA, r.moveA, SettleR, r.moveFire, Stone);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it heaves the steeple up*", Stone, 3f);
        }

        public override void EveryTick(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            if (r.move == 0 || now < r.moveFire) return;
            int move = r.move;
            r.move = 0;
            if (move == MoveClaw)
            {
                Vector3 dir = r.moveB - r.moveA; dir.y = 0f;
                float len = dir.magnitude;
                List<Pawn> hit = new List<Pawn>();
                if (len > 0.01f)
                {
                    dir /= len;
                    for (float s = 0f; s <= len; s += 0.5f)
                        foreach (Pawn v in GrottoBull.Victims(map, r.moveA + dir * s, ClawHalf, p)) if (!hit.Contains(v)) hit.Add(v);
                }
                for (int i = 0; i < hit.Count; i++)
                {
                    if (m.Hit(hit[i].thingIDNumber, now)) continue;
                    GrottoBull.Knock(hit[i], p, DamageDefOf.Cut, 16, 24, 40, 0f);
                }
                MoveTo(p, r.moveA, r.moveB);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the claw snaps shut*", Red, 3.5f);
                return;
            }
            if (move == MoveToll)
            {
                for (int i = 0; i < 12; i++) FleckMaker.ThrowDustPuffThick(r.moveA + Vector3Utility.FromAngleFlat(i * 30f) * TollR * 0.85f, map, 1.4f, Bronze);
                SoundDef bell = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Bar_Bell");
                if (bell != null) bell.PlayOneShot(new TargetInfo(r.moveA.ToIntVec3(), map));
                foreach (Pawn v in GrottoBull.Victims(map, r.moveA, TollR, p)) GrottoBull.Knock(v, p, DamageDefOf.Blunt, 3, 6, 200, 0f);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*BONG*", Bronze, 4f);
                return;
            }
            if (move == MoveSettle)
            {
                IntVec3 at = r.moveA.ToIntVec3();
                for (int i = 0; i < 8; i++) FleckMaker.ThrowDustPuffThick(r.moveA + Vector3Utility.FromAngleFlat(i * 45f) * SettleR * 0.8f, map, 2.2f, Stone);
                foreach (Pawn v in GrottoBull.Victims(map, r.moveA, SettleR, p)) GrottoBull.Knock(v, p, DamageDefOf.Blunt, 14, 22, 120, 0f);
                if (at.InBounds(map) && at.Standable(map)) { p.Position = at; p.Notify_Teleported(true, true); }
                MoteMaker.ThrowText(r.moveA + new Vector3(0f, 0f, 1.8f), map, "*the steeple comes down*", Stone, 4f);
            }
        }

        static void MoveTo(Pawn p, Vector3 from, Vector3 to)
        {
            Map map = p.Map;
            Vector3 dir = to - from; dir.y = 0f;
            float len = dir.magnitude;
            if (len < 0.01f) return;
            dir /= len;
            for (float s = len; s >= 0f; s -= 0.5f)
            {
                IntVec3 c = (from + dir * s).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) { p.Position = c; p.Notify_Teleported(true, true); return; }
            }
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing bell = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(BellDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                bell = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (bell == null || !GenPlace.TryPlaceThing(bell, at, map, ThingPlaceMode.Near)) bell = null;
            }
            if (at.IsValid)
            {
                string[] what = { "BlocksSandstone", "Gold" };
                int[] lo = { 40, 10 }, hi = { 80, 30 };
                for (int i = 0; i < what.Length; i++)
                {
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(what[i]);
                    if (d == null) continue;
                    int n = Rand.RangeInclusive(lo[i], hi[i]);
                    while (n > 0)
                    {
                        Thing t = ThingMaker.MakeThing(d);
                        t.stackCount = Mathf.Min(n, d.stackLimit);
                        n -= t.stackCount;
                        GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
                    }
                }
            }
            Find.LetterStack.ReceiveLetter("The Steeple Crab is dead",
                "It has come down in the street on its side, the steeple broken off its back and lying across the cobbles in pieces, and the crab that carried it, soft and pale where the tower used to be, is not moving. The town is very quiet.\n\n"
                + "The steeple's stones are good dressed sandstone, and up in what is left of the tower there was still the church plate: cups and a dish of gold, black with the water."
                + (bell != null ? " The bell has come out of the belfry whole, green with age and barnacled, with a crack down one side. It still rings. Hang it somewhere." : "")
                + "\n\nUnder the shell its meat is white and sweet, like any crab's, and there is a cartload of it.",
                LetterDefOf.PositiveEvent, bell != null ? new LookTargets(bell) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
        }
    }
}
