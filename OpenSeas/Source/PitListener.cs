// THE LISTENER (Design/PitLeviathans.md, the ninth leviathan; the eighth layer's, 13 Dec). A blind wyrm as long as a
// barge, moon-pale and soft as a caecilian, ringed like an earthworm and pitted down its length like the craters it lives
// under, with no eyes at all and two great fans of ears on its head, thin as sails and veined pink, that it holds up and
// turns. It lives under the dust of the hollow moon (the "Hollow" season of the eighth layer), the quietest place in the
// pit, and it has been listening to that quiet for longer than anything has had ears.
//
//  WHY IT COMES: noise. Every 250 ticks each colonist on the hollow moon who is making a noise adds to it (Noise): firing
//    a gun 0.6, fighting hand to hand 0.4, mining 0.5, building, taking down or smoothing 0.3, running 0.1. It forgets
//    a little (0.02 every 250 ticks): the moon is very quiet. When the noise passes 4 short of the mark, the dust at the
//    noisiest diver's feet shivers (a mote). At 12 (9 once it has been driven off) the omen: a ring of dust lifts off the
//    floor somewhere near the divers and settles again, as if something under it had turned its head; an hour later it
//    comes up out of the dust at the layer's edge.
//  IT HUNTS BY SOUND: it is not manhunting. It goes for whichever diver it last heard (Heard: a noise within the last
//    HeardFor ticks, within Hears cells), and it cannot find a diver who is quiet. If nobody makes a sound it holds still
//    and listens; if nobody makes a sound for QuietFor ticks it sinks back into the dust and is gone. So a diving party
//    can wait it out, standing still and walking, never running, never shooting. Or fight it.
//  IT HEARS A SHOT COMING: a shot from more than ten cells off has one chance in three of missing it altogether (Armour),
//    except while it is dazed.
//  MOVES (every 650 ticks or so; 400 enraged; warnings three fifths as long enraged):
//    - BURROW: the diver it hears is six to twenty-two cells off: it sinks into the dust, and the floor under that diver
//      trembles (a disc of 2.5, warned 200). Walk out of it (running is a noise). Then it bursts up there (blunt 12-18, a
//      stun of 90) and is dazed for DazedTicks with dust in its ears: every blow does half as much again, and it cannot
//      hear a shot coming.
//    - BITE: the diver it hears is within 3.5: a short lane (warned 70): the round mouth closes (cut 16-24, a stun of 30).
//    - BOOM: three or more divers within 7 of it, or it is enraged and the diver it hears is within 7: a ring round it
//      (7, warned 130): it opens its throat and the water itself thumps (blunt 2-4, a stun of 150).
//  It is driven off at three tenths the first time.
//  SLAIN: one of its ears (OS_PitListenerEar, a trophy), and the beads of silver in its gizzard, the moon dust it
//    swallowed with its prey rolled smooth (silver 40-80).
//  ITS DISHES (PitLeviathanDishes): a diver who has eaten listener ika-somen today makes no sound it can hear.
//
// ErrorOnce 81241129 (the build-up), 81241130 (Armour, in FishPawn.PreApplyDamage). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Listener : PitLeviathan
    {
        public override string Key { get { return "Listener"; } }
        public override string Biome { get { return "Hollow"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Listener"; } }
        public override string BroodCall { get { return "sings one long note, and the hollow moon's creatures come drifting out of its craters"; } }

        // ECHO SOUNDER: it sings, and the dust under every diver on the hollow moon that it can hear answers: a disc on
        // each of them at once, the same for all, and at its last stand a second under where they will have run to
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            List<Pawn> ds = m.Divers(p, 40f);
            for (int i = 0; i < ds.Count && i < 6; i++)
            {
                m.Disc(p, ds[i].DrawPos, 2.4f, phase >= 2 ? 130 : 160, DamageDefOf.Blunt, 8, 12, 120, new Color(0.85f, 0.8f, 1f));
                if (phase >= 3) m.Band(p, ds[i].DrawPos, 5.5f, 3.5f, 200, DamageDefOf.Blunt, 8, 12, 90, new Color(0.85f, 0.8f, 1f));
            }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*it sings, and the dust answers*", new Color(0.85f, 0.8f, 1f), 3.5f);
        }

        public const string FishDef = "Fish_Pit_Listener", EarDef = "OS_PitListenerEar";
        public const float OmenBuild = 12f, Fade = 0.02f, Hears = 45f, DazedTakes = 1.5f, ShotDodge = 0.33f, ShotFar = 10f;
        public const int HeardFor = 360, QuietFor = 2000, MoveGap = 650, MoveGapEnraged = 400, DazedTicks = 220;
        public const int BurrowWarn = 200, BiteWarn = 70, BoomWarn = 130;
        public const float BurrowMin = 6f, BurrowMax = 22f, BurrowR = 2.5f, BiteLen = 3.5f, BiteHalf = 1.0f, BoomR = 7f;
        const int MoveBurrow = 1, MoveBite = 2, MoveBoom = 3;
        static readonly Color Dust = new Color(0.82f, 0.82f, 0.86f), Pink = new Color(1f, 0.7f, 0.75f), Pale = new Color(0.95f, 0.93f, 0.88f);
        static readonly Dictionary<int, int> lastNoise = new Dictionary<int, int>();      // diver id -> tick last heard (not saved: a few seconds' memory)

        static PitLeviathanRecord Live()
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Listener");
            return r != null && r.pawn != null && !r.pawn.Dead ? r : null;
        }

        // how much noise a diver is making just now
        public static float Noise(Pawn c)
        {
            if (c == null || !c.Spawned || c.Downed || PitLeviathanDishes.Hushed(c)) return 0f;      // the somen's hush: it cannot hear them
            float n = 0f;
            Stance_Busy busy = c.stances == null ? null : c.stances.curStance as Stance_Busy;
            if (busy != null && busy.verb != null && !busy.verb.IsMeleeAttack) n += 0.6f;
            JobDef j = c.CurJobDef;
            if (j != null)
            {
                if (j == JobDefOf.AttackMelee) n += 0.4f;
                else if (j == JobDefOf.Mine) n += 0.5f;
                else if (j == JobDefOf.FinishFrame || j == JobDefOf.Deconstruct || j == JobDefOf.Repair || j == JobDefOf.SmoothFloor || j == JobDefOf.SmoothWall) n += 0.3f;
                if (c.pather != null && c.pather.Moving && c.CurJob != null && c.CurJob.locomotionUrgency >= LocomotionUrgency.Jog) n += 0.1f;
            }
            return n;
        }

        static void Listen(Map map)
        {
            int now = Find.TickManager.TicksGame;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++) if (Noise(ours[i]) > 0f) lastNoise[ours[i].thingIDNumber] = now;
        }

        // the diver it last heard, if it heard one lately and near enough
        static Pawn Heard(Map map, Pawn self)
        {
            int now = Find.TickManager.TicksGame, best = -1;
            Pawn found = null;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn c = ours[i];
                int t;
                if (!Ours(c) || c.Downed || !lastNoise.TryGetValue(c.thingIDNumber, out t) || now - t > HeardFor) continue;
                if ((c.DrawPos - self.DrawPos).magnitude > Hears) continue;
                if (t > best) { best = t; found = c; }
            }
            return found;
        }

        // dazed: half as much again; otherwise a far shot may miss it altogether. From FishPawn.PreApplyDamage.
        public static void Armour(Pawn p, ref DamageInfo dinfo)
        {
            try
            {
                FishPawn f = p as FishPawn;
                if (f == null || f.Fish == null || f.Fish.defName != FishDef || !p.Spawned) return;
                Thing by = dinfo.Instigator;
                if (by == null || !by.Spawned || by.Map != p.Map) return;
                PitLeviathanRecord r = Live();
                bool dazed = r != null && r.pawn == p && Find.TickManager.TicksGame < r.bareUntil;
                if (dazed)
                {
                    dinfo.SetAmount(dinfo.Amount * DazedTakes);
                    if (Rand.Chance(0.3f)) MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.2f), p.Map, "*dust in its ears*", Pink, 2f);
                    return;
                }
                bool far = (by.DrawPos - p.DrawPos).magnitude > ShotFar;
                if (far && dinfo.Weapon != null && dinfo.Weapon.IsRangedWeapon && Rand.Chance(ShotDodge))
                {
                    dinfo.SetAmount(0f);
                    MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.2f), p.Map, "*it heard that one coming*", Pale, 2f);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Listener's ears: " + e, 81241130); }
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            try
            {
                int now = Find.TickManager.TicksGame;
                if (r.state == PitLeviathanRecord.Asleep)
                {
                    float mark = r.drivenOff > 0 ? OmenBuild - 3f : OmenBuild;
                    Pawn loudest = null; float loud = 0f, sum = 0f;
                    List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                    for (int i = 0; i < ours.Count; i++)
                    {
                        float n = Noise(ours[i]);
                        sum += n;
                        if (n > loud) { loud = n; loudest = ours[i]; }
                    }
                    float was = r.build;
                    r.build = Mathf.Max(0f, r.build + sum - Fade);
                    if (loudest != null && was < mark - 4f && r.build >= mark - 4f)
                        MoteMaker.ThrowText(loudest.DrawPos + new Vector3(0f, 0f, 0.8f), map, "*the dust at their feet shivers*", Dust, 3.5f);
                    if (r.build < mark) return;
                    r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                    // the ring of dust
                    IntVec3 at = IntVec3.Invalid;
                    Pawn near = loudest ?? (ours.Count > 0 ? ours[0] : null);
                    if (near != null)
                        for (int t = 0; t < 30; t++)
                        {
                            IntVec3 c = near.Position + (Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(10f, 18f)).ToIntVec3();
                            if (c.InBounds(map) && c.Standable(map) && !c.Fogged(map)) { at = c; break; }
                        }
                    if (at.IsValid)
                    {
                        Vector3 v = at.ToVector3Shifted();
                        for (int i = 0; i < 12; i++) FleckMaker.ThrowDustPuffThick(v + Vector3Utility.FromAngleFlat(i * 30f) * 2.2f, map, 1.5f, Dust);
                    }
                    Messages.Message("Out on the hollow moon a ring of dust lifted off the floor and settled again, slowly, the way it does when something under the dust turns its head." + (r.drivenOff > 0 ? " It has heard your divers before." : " Somewhere under the quiet, something has been listening to all that noise."),
                        at.IsValid ? new LookTargets(at, map) : LookTargets.Invalid, MessageTypeDefOf.ThreatSmall, false);
                    return;
                }
                if (r.state == PitLeviathanRecord.Omen)
                {
                    if (now - r.omenTick < OmenTicks) return;
                    Pawn p = Spawn(map, r);
                    if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                    r.build = 0f; r.bareUntil = -1; r.calmTicks = 0;
                    lastNoise.Clear();
                    Find.LetterStack.ReceiveLetter(r.scarred ? "The Listener comes again" : "The Listener",
                        (r.scarred
                            ? "The Listener has come up out of the dust of the hollow moon again: the blind wyrm your divers drove off, one of its great ears torn along the edge where it was hurt. It heard them again.\n\n"
                            : "Something has come up out of the dust at the edge of the hollow moon, dust pouring off it: a wyrm as long as a barge, moon-pale and soft, ringed like an earthworm and pitted all down its length like the craters, with no eyes at all, and on its head two great fans of ears, thin as sails and veined pink, held up and turning. This is the quietest place in the pit, and it has been listening to the quiet for a very long time. Your divers have been making a great deal of noise.\n\n")
                        + "It is blind. It goes for whichever diver it last heard: one firing, fighting, mining, building or running. A diver who stands still or walks is nothing to it. If nobody makes a sound for a while it will sink back into the dust and go.\n\n"
                        + "It hears a shot coming from far off, and gets out of the way of some of them. Watch the floor: a disc under a diver means it has gone down into the dust to come up under them (walk out of it; running is a noise), and after it comes up it is dazed, the moment to hit it. A short lane means a bite, a wide ring round it a boom that stuns.",
                        LetterDefOf.ThreatBig, new LookTargets(p));
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Listener listening: " + e, 81241129); }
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
                    for (int i = 0; i < 8; i++) FleckMaker.ThrowDustPuffThick(p.DrawPos + Vector3Utility.FromAngleFlat(i * 45f) * 1.5f, map, 1.6f, Dust);
                    p.Destroy();
                    r.pawn = null; r.lastLeft = now;
                    r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                    if (fled)
                    {
                        r.drivenOff++;
                        Find.LetterStack.ReceiveLetter("The Listener is driven off", "The Listener has gone down into the dust at the edge of the hollow moon, fast, the way a worm goes into wet ground, one great ear torn and trailing. The dust has settled over the place already. It is badly hurt and it is not dead, and it will hear your divers again the next time they are loud.", LetterDefOf.PositiveEvent);
                    }
                    else Messages.Message("The Listener has sunk back into the dust of the hollow moon. It is quiet again. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Listen(map);
            if (r.move != 0) return;
            if (now < r.bareUntil) { if (p.jobs != null && p.CurJobDef != JobDefOf.Wait_Combat) Hold(p, r.bareUntil - now); return; }      // dazed
            Pawn target = Heard(map, p);
            if (target == null)
            {
                r.calmTicks += 30;
                if (r.calmTicks > QuietFor) { Leave(r, false); return; }
                if (p.jobs != null && p.CurJobDef != JobDefOf.Wait_Combat) Hold(p, 150);
                if (r.calmTicks % 600 == 0) MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its ears turn, listening*", Pale, 3f);
                return;
            }
            r.calmTicks = 0;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (now >= r.nextMove)
            {
                int crowd = 0;
                foreach (Pawn v in GrottoBull.Victims(map, p.DrawPos, BoomR, p)) if (Ours(v)) crowd++;
                bool started = true;
                if (crowd >= 3 || Enraged(r) && dist <= BoomR) StartBoom(map, r);
                else if (dist <= BiteLen) StartBite(map, r, target);
                else if (dist >= BurrowMin && dist <= BurrowMax) StartBurrow(map, r, target);
                else started = false;
                if (started) { r.nextMove = now + (Enraged(r) ? MoveGapEnraged : MoveGap) + Rand.Range(0, 160); return; }
            }
            // after the sound: it goes for the diver it heard
            if (p.jobs != null && (p.CurJob == null || p.CurJobDef != JobDefOf.AttackMelee || p.CurJob.targetA.Thing != target))
            {
                Job j = JobMaker.MakeJob(JobDefOf.AttackMelee, target);
                j.expiryInterval = 600; j.checkOverrideOnExpire = true;
                p.jobs.StartJob(j, JobCondition.InterruptForced);
            }
        }

        int Warn(PitLeviathanRecord r, int ticks) { return Enraged(r) ? ticks * 3 / 5 : ticks; }

        static void Hold(Pawn p, int warn)
        {
            if (p.jobs != null) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
        }

        void StartBite(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 from = p.DrawPos; from.y = 0f;
            Vector3 dir = target.DrawPos - from; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
            r.move = MoveBite;
            int warn = Warn(r, BiteWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = from; r.moveB = from + dir.normalized * BiteLen;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Lane, r.moveA, r.moveB, BiteHalf, r.moveFire, Pink);
            p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the round mouth opens*", Pink, 3f);
        }

        void StartBurrow(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            r.move = MoveBurrow;
            int warn = Warn(r, BurrowWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = target.DrawPos; r.moveA.y = 0f; r.moveB = r.moveA;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Disc, r.moveA, r.moveA, BurrowR, r.moveFire, Dust);
            Hold(p, warn);
            for (int i = 0; i < 8; i++) FleckMaker.ThrowDustPuffThick(p.DrawPos + Vector3Utility.FromAngleFlat(i * 45f) * 1.4f, map, 1.6f, Dust);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it pours itself down into the dust*", Dust, 3f);
            MoteMaker.ThrowText(target.DrawPos + new Vector3(0f, 0f, 1.2f), map, "*the floor trembles underfoot*", Dust, 3f);
        }

        void StartBoom(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            r.move = MoveBoom;
            int warn = Warn(r, BoomWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = p.DrawPos; r.moveA.y = 0f;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Ring, r.moveA, r.moveA, BoomR, r.moveFire, Pale);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its ears fold flat; its throat swells*", Pale, 3f);
        }

        public override void EveryTick(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            if (r.move == 0 || now < r.moveFire) return;
            int move = r.move;
            r.move = 0;
            if (move == MoveBite)
            {
                Vector3 dir = r.moveB - r.moveA; dir.y = 0f;
                float len = dir.magnitude;
                List<Pawn> hit = new List<Pawn>();
                if (len > 0.01f)
                {
                    dir /= len;
                    for (float s = 0f; s <= len; s += 0.5f)
                        foreach (Pawn v in GrottoBull.Victims(map, r.moveA + dir * s, BiteHalf, p)) if (!hit.Contains(v)) hit.Add(v);
                }
                for (int i = 0; i < hit.Count; i++) if (!m.Hit(hit[i].thingIDNumber, now)) GrottoBull.Knock(hit[i], p, DamageDefOf.Cut, 16, 24, 30, 0f);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the mouth closes*", Pink, 3.5f);
                return;
            }
            if (move == MoveBurrow)
            {
                IntVec3 to = IntVec3.Invalid;
                IntVec3 c0 = r.moveA.ToIntVec3();
                foreach (IntVec3 c in GenRadial.RadialCellsAround(c0, BurrowR, true))
                    if (c.InBounds(map) && c.Standable(map)) { to = c; break; }
                if (to.IsValid) { p.Position = to; p.Notify_Teleported(true, true); }
                for (int i = 0; i < 14; i++) FleckMaker.ThrowDustPuffThick(r.moveA + Vector3Utility.FromAngleFlat(i * 26f) * BurrowR * 0.8f, map, 2f, Dust);
                foreach (Pawn v in GrottoBull.Victims(map, r.moveA, BurrowR, p)) if (!m.Hit(v.thingIDNumber, now)) GrottoBull.Knock(v, p, DamageDefOf.Blunt, 12, 18, 90, 0f);
                r.bareUntil = now + DazedTicks;
                Hold(p, DazedTicks);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it bursts up out of the dust, and shakes its head, dazed*", Pink, 4f);
                return;
            }
            if (move == MoveBoom)
            {
                for (int i = 0; i < 16; i++) FleckMaker.ThrowDustPuffThick(r.moveA + Vector3Utility.FromAngleFlat(i * 22.5f) * BoomR * 0.85f, map, 1.4f, Dust);
                foreach (Pawn v in GrottoBull.Victims(map, r.moveA, BoomR, p)) if (!m.Hit(v.thingIDNumber, now)) GrottoBull.Knock(v, p, DamageDefOf.Blunt, 2, 4, 150, 0f);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*BOOM: the water itself thumps*", Pale, 4f);
            }
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing ear = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(EarDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                ear = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (ear == null || !GenPlace.TryPlaceThing(ear, at, map, ThingPlaceMode.Near)) ear = null;
            }
            if (at.IsValid)
            {
                ThingDef silver = ThingDefOf.Silver;
                int n = Rand.RangeInclusive(40, 80);
                while (n > 0)
                {
                    Thing t = ThingMaker.MakeThing(silver);
                    t.stackCount = Mathf.Min(n, silver.stackLimit);
                    n -= t.stackCount;
                    GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
                }
            }
            lastNoise.Clear();
            Find.LetterStack.ReceiveLetter("The Listener is dead",
                "It has gone down on the dust of the hollow moon, its great ears spread out flat either side of it like sails laid on the ground, and the dust is already settling over it. It is very quiet now, even for the hollow moon.\n\n"
                + "In its gizzard were beads of silver, the moon dust it swallowed with everything it ate, rolled smooth."
                + (ear != null ? " One of its ears has come away whole, thin as a sail and veined pink, and if you hold it up the light comes through it." : "")
                + "\n\nIts flesh is white and soft, like a squid's, and there is a great deal of it.",
                LetterDefOf.PositiveEvent, ear != null ? new LookTargets(ear) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
        }
    }
}
