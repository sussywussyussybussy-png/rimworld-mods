// THE OLD JAW (Design/PitLeviathans.md, the eighth leviathan; the seventh layer's, 13 Dec). A placoderm as long as a
// boat, from the seas before the seas: the front third of it a helmet of bone plates, dark bronze and grey, riveted
// together at the seams, with no teeth but two blades of bone that close like shears and sharpen themselves on each
// other. Its kind is pressed into half the slabs of the fossil bed. This one is not in its slab any more. It lives in
// the fossil bed (the "Fossil" season of the seventh layer).
//
//  WHY IT COMES: blood. Every creature that dies on the fossil bed is blood in the water (+1; +2 for one of body size 1
//    or more), and it is the oldest hunter there is and smells it from anywhere. It forgets slowly (0.003 every 250
//    ticks). At 8 (6 once it has been driven off) the omen: out in the fossil bed a slab splits with a crack like a
//    gunshot, and the great shape that was pressed into it is not there any more; an hour later it comes, out of the
//    dark at the layer's edge away from the divers.
//  THE HELMET: blows that come at it from in front (from anything within sixty degrees of the way it is facing) land on
//    its head plates and do a quarter of the harm (FrontTakes). From the side or behind they land on soft hide. So flank
//    it, and it knows that: a diver beside or behind it is thrashed (below).
//  MOVES (every 700 ticks or so; 420 enraged; warnings three fifths as long enraged):
//    - SHEAR: a diver close in front (within 4, in its front arc): a short lane 3.5 long (warned 80, very fast): the jaw
//      blades close (cut 20-30, a stun of 30).
//    - LUNGE: a diver five to twelve cells off: a lane from it to just past them (warned 160): it hurls itself along it
//      (blunt 10-16, a stun of 60) and ends at the far end, where it hangs a while winded (240 ticks, WindedTicks) with
//      its flank open: blows from the side or behind do half as much again (WindedTakes) until it gets its breath.
//    - THRASH: a diver close beside or behind it (within 4, outside its front arc): a ring round itself (4, warned 140):
//      the tail and the armoured head swing round (blunt 6-10, a stun of 80), and it turns to face them.
//  It leaves if no diver is within 24 of it for 3000 ticks, and is driven off at three tenths the first time.
//  SLAIN: its helmet (OS_PitOldJawHelm, a trophy), and the stones it kept in its gut to grind with, polished green
//    (jade 10-20).
//
// ErrorOnce 81241124 (the helmet, in FishPawn.PreApplyDamage). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class OldJaw : PitLeviathan
    {
        public override string Key { get { return "OldJaw"; } }
        public override string Biome { get { return "Fossil"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Old Jaw"; } }
        public override string BroodCall { get { return "clacks its jaw, and the fossil bed's creatures crawl out of the bones"; } }

        // DEATH ROLL: it throws itself down a lane at the diver rolling, and the water either side of the lane is thrown
        // out too: one lane, two flanking at its last stand, and a disc where it ends
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f; if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
            float a0 = dir.AngleFlat(), len = Mathf.Min(18f, dir.magnitude + 5f);
            m.Lane(p, me, me + Vector3Utility.FromAngleFlat(a0) * len, 1.6f, 120, DamageDefOf.Bite, 16, 24, 60, new Color(0.95f, 0.4f, 0.3f));
            if (phase >= 3)
                foreach (float off in new[] { -18f, 18f }) m.Lane(p, me, me + Vector3Utility.FromAngleFlat(a0 + off) * len, 1.2f, 150, DamageDefOf.Blunt, 10, 16, 60, new Color(0.95f, 0.4f, 0.3f));
            m.Disc(p, me + Vector3Utility.FromAngleFlat(a0) * len, 3f, phase >= 2 ? 160 : 190, DamageDefOf.Blunt, 10, 16, 120, new Color(0.95f, 0.4f, 0.3f));
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*it rolls*", new Color(0.95f, 0.4f, 0.3f), 3.5f);
        }

        public const string FishDef = "Fish_Pit_OldJaw", HelmDef = "OS_PitOldJawHelm";
        public const float OmenBuild = 8f, Fade = 0.003f, Alone = 24f, FrontArc = 60f, FrontTakes = 0.25f, WindedTakes = 1.5f;
        public const int AloneFor = 3000, MoveGap = 700, MoveGapEnraged = 420, WindedTicks = 240;
        public const int ShearWarn = 80, LungeWarn = 160, ThrashWarn = 140;
        public const float ShearLen = 3.5f, ShearHalf = 1.1f, LungeMin = 5f, LungeMax = 12f, LungeHalf = 1.3f, ThrashR = 4f, Close = 4f, Reach = 26f;
        const int MoveShear = 1, MoveLunge = 2, MoveThrash = 3;
        static readonly Color Bone = new Color(0.92f, 0.86f, 0.72f), Bronze = new Color(0.85f, 0.65f, 0.4f), Blood = new Color(1f, 0.35f, 0.3f), Slate = new Color(0.75f, 0.72f, 0.8f);
        static readonly HashSet<int> smelt = new HashSet<int>();      // bodies already counted as blood (not saved: a body is counted while fresh)

        static PitLeviathanRecord Live()
        {
            PitLeviathanRecord r = PitLeviathans.Rec("OldJaw");
            return r != null && r.pawn != null && !r.pawn.Dead ? r : null;
        }

        // the helmet: in front, a quarter of the harm; winded, the flank takes half as much again. From FishPawn.PreApplyDamage.
        public static void Armour(Pawn p, ref DamageInfo dinfo)
        {
            try
            {
                FishPawn f = p as FishPawn;
                if (f == null || f.Fish == null || f.Fish.defName != FishDef || !p.Spawned) return;
                Thing by = dinfo.Instigator;
                if (by == null || !by.Spawned || by.Map != p.Map) return;
                bool front = InFront(p, by.DrawPos);
                PitLeviathanRecord r = Live();
                bool winded = r != null && r.pawn == p && Find.TickManager.TicksGame < r.bareUntil;
                if (front)
                {
                    dinfo.SetAmount(dinfo.Amount * FrontTakes);
                    if (Rand.Chance(0.3f)) MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.2f), p.Map, "*clang: the helmet*", Bronze, 2f);
                }
                else if (winded)
                {
                    dinfo.SetAmount(dinfo.Amount * WindedTakes);
                    if (Rand.Chance(0.3f)) MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.2f), p.Map, "*the soft flank*", Blood, 2f);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Old Jaw's helmet: " + e, 81241124); }
        }

        static bool InFront(Pawn p, Vector3 at)
        {
            Vector3 d = at - p.DrawPos; d.y = 0f;
            if (d.sqrMagnitude < 0.01f) return true;
            float diff = Mathf.Abs(Mathf.DeltaAngle(p.Rotation.AsAngle, d.AngleFlat()));
            return diff <= FrontArc;
        }

        // blood in the water: every fresh body on the fossil bed
        static void Smell(Map map, PitLeviathanRecord r)
        {
            List<Thing> bodies = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
            for (int i = 0; i < bodies.Count; i++)
            {
                Corpse c = bodies[i] as Corpse;
                if (c == null || c.InnerPawn == null || c.Age > 600 || smelt.Contains(c.thingIDNumber)) continue;
                smelt.Add(c.thingIDNumber);
                if (c.InnerPawn.def.defName.Contains("OldJaw")) continue;
                r.build += c.InnerPawn.BodySize >= 1f ? 2f : 1f;
                if (r.build >= mark - 3f && r.build < mark && c.Spawned)
                    MoteMaker.ThrowText(c.DrawPos + new Vector3(0f, 0f, 0.8f), map, "*somewhere out in the dark, something old turns towards the blood*", Blood, 3.5f);
            }
            if (smelt.Count > 400) smelt.Clear();
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                Smell(map, r);
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) { r.build = Mathf.Max(0f, r.build - Fade); return; }
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                // the slab splits
                List<Building> stones = map.listerBuildings.allBuildingsNonColonist;
                Building slab = null;
                for (int i = 0; i < stones.Count; i++) if (Rand.Chance(0.05f)) { slab = stones[i]; break; }
                if (slab != null)
                {
                    MoteMaker.ThrowText(slab.DrawPos + new Vector3(0f, 0f, 0.8f), map, "*CRACK*", Slate, 4f);
                    for (int i = 0; i < 6; i++) FleckMaker.ThrowDustPuffThick(slab.DrawPos + Vector3Utility.FromAngleFlat(i * 60f) * 1.2f, map, 1.6f, Slate);
                }
                Messages.Message("Out in the fossil bed a slab of stone split from end to end with a crack like a gunshot. The shape pressed into it, a fish as long as a boat with a head like a helmet, is not in it any more." + (r.drivenOff > 0 ? " It has been here before." : " There has been too much blood in the water."),
                    slab != null ? new LookTargets(slab) : LookTargets.Invalid, MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            if (r.state == PitLeviathanRecord.Omen)
            {
                if (now - r.omenTick < OmenTicks) return;
                Pawn p = Spawn(map, r);
                if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                r.build = 0f; r.bareUntil = -1;
                Provoke(r);
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Old Jaw comes again" : "The Old Jaw",
                    (r.scarred
                        ? "The Old Jaw has come back to the fossil bed: the helmeted fish your divers drove off, with a plate cracked across its brow where it was hurt. It smelled the blood again.\n\n"
                        : "Something has come out of the dark into the fossil bed that ought to be a shape pressed in stone: a fish as long as a boat, the front third of it a helmet of bone plates riveted together at the seams, dark bronze and grey, and no teeth, but two blades of bone for jaws that close like shears. Its kind is in half the slabs here. It is the oldest hunter in the pit, and it came because of the blood in the water.\n\n")
                    + "From in front, the helmet turns almost every blow. Get round to its side or behind it, where it is soft, but it knows to thrash when a diver is there.\n\n"
                    + "Watch the floor. A short lane in front of it means the jaws are about to close. A long lane means it is going to hurl itself along it; after that it hangs winded for a while with its flank open, the moment to hit it. A ring round it means it is going to thrash.\n\n"
                    + "Keep away from it for a while and it will go back into the dark.",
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
                        Find.LetterStack.ReceiveLetter("The Old Jaw is driven off", "The Old Jaw has turned and gone off into the dark at the fossil bed's edge, slowly, trailing blood of its own, with a plate of its helmet hanging loose. It is badly hurt and it is not dead, and it has been hunting since before there were bones. It will be back when it smells blood again.", LetterDefOf.PositiveEvent);
                    }
                    else Messages.Message("The Old Jaw has gone back into the dark at the edge of the fossil bed. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (now < r.bareUntil) { if (p.jobs != null && p.CurJobDef != JobDefOf.Wait_Combat) Hold(p, r.bareUntil - now); return; }      // winded
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            float dist = target == null ? 1e9f : (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Alone) r.calmTicks += 30; else r.calmTicks = 0;
            if (r.calmTicks > AloneFor) { Leave(r, false); return; }
            if (r.move != 0 || target == null) return;
            if (now < r.nextMove || dist > Reach) return;
            if (dist <= Close && !InFront(p, target.DrawPos)) StartThrash(map, r);
            else if (dist <= Close) StartShear(map, r, target);
            else if (dist >= LungeMin && dist <= LungeMax) StartLunge(map, r, target);
            else return;      // too far: it swims closer (it is hunting) and tries again
            r.nextMove = now + (Enraged(r) ? MoveGapEnraged : MoveGap) + Rand.Range(0, 160);
        }

        int Warn(PitLeviathanRecord r, int ticks) { return Enraged(r) ? ticks * 3 / 5 : ticks; }

        static void Hold(Pawn p, int warn)
        {
            if (p.jobs != null) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
        }

        void Lane(Map map, PitLeviathanRecord r, int move, Pawn target, float len, float half, int warnTicks, Color col, string say)
        {
            Pawn p = r.pawn;
            Vector3 from = p.DrawPos; from.y = 0f;
            Vector3 dir = target.DrawPos - from; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) return;
            r.move = move;
            int warn = Warn(r, warnTicks);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = from; r.moveB = from + dir.normalized * len;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Lane, r.moveA, r.moveB, half, r.moveFire, col);
            p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, say, col, 3f);
        }

        void StartShear(Map map, PitLeviathanRecord r, Pawn target)
        {
            Lane(map, r, MoveShear, target, ShearLen, ShearHalf, ShearWarn, Bone, "*the jaw blades part*");
        }

        void StartLunge(Map map, PitLeviathanRecord r, Pawn target)
        {
            float len = Mathf.Min(LungeMax, (target.DrawPos - r.pawn.DrawPos).magnitude + 2f);
            Lane(map, r, MoveLunge, target, len, LungeHalf, LungeWarn, Blood, "*it draws back, the whole length of it*");
        }

        void StartThrash(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            r.move = MoveThrash;
            int warn = Warn(r, ThrashWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = p.DrawPos; r.moveA.y = 0f;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Ring, r.moveA, r.moveA, ThrashR, r.moveFire, Bronze);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it feels someone at its side*", Bronze, 3f);
        }

        public override void EveryTick(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            if (r.move == 0 || now < r.moveFire) return;
            int move = r.move;
            r.move = 0;
            if (move == MoveShear || move == MoveLunge)
            {
                bool lunge = move == MoveLunge;
                float half = lunge ? LungeHalf : ShearHalf;
                Vector3 dir = r.moveB - r.moveA; dir.y = 0f;
                float len = dir.magnitude;
                List<Pawn> hit = new List<Pawn>();
                if (len > 0.01f)
                {
                    dir /= len;
                    for (float s = 0f; s <= len; s += 0.5f)
                        foreach (Pawn v in GrottoBull.Victims(map, r.moveA + dir * s, half, p)) if (!hit.Contains(v)) hit.Add(v);
                }
                for (int i = 0; i < hit.Count; i++)
                {
                    if (m.Hit(hit[i].thingIDNumber, now)) continue;
                    if (lunge) GrottoBull.Knock(hit[i], p, DamageDefOf.Blunt, 10, 16, 60, 0f);
                    else GrottoBull.Knock(hit[i], p, DamageDefOf.Cut, 20, 30, 30, 0f);
                }
                if (!lunge) { MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*SHHK: the blades close*", Bone, 3.5f); return; }
                MoveTo(p, r.moveA, r.moveB);
                r.bareUntil = now + WindedTicks;
                Hold(p, WindedTicks);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it hangs there winded, its flank open*", Blood, 4f);
                return;
            }
            if (move == MoveThrash)
            {
                for (int i = 0; i < 12; i++) FleckMaker.ThrowDustPuffThick(r.moveA + Vector3Utility.FromAngleFlat(i * 30f) * ThrashR * 0.85f, map, 1.4f, Slate);
                foreach (Pawn v in GrottoBull.Victims(map, r.moveA, ThrashR, p)) GrottoBull.Knock(v, p, DamageDefOf.Blunt, 6, 10, 80, 0f);
                Pawn t = GrottoBull.Nearest(map, p.DrawPos);
                if (t != null) { Vector3 d = t.DrawPos - p.DrawPos; d.y = 0f; if (d.sqrMagnitude > 0.01f) p.Rotation = Rot4.FromAngleFlat(d.AngleFlat()); }
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it thrashes round*", Bronze, 4f);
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
            Thing helm = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HelmDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                helm = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (helm == null || !GenPlace.TryPlaceThing(helm, at, map, ThingPlaceMode.Near)) helm = null;
            }
            if (at.IsValid)
            {
                ThingDef jade = DefDatabase<ThingDef>.GetNamedSilentFail("Jade");
                int n = jade == null ? 0 : Rand.RangeInclusive(10, 20);
                while (n > 0)
                {
                    Thing t = ThingMaker.MakeThing(jade);
                    t.stackCount = Mathf.Min(n, jade.stackLimit);
                    n -= t.stackCount;
                    GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
                }
            }
            Find.LetterStack.ReceiveLetter("The Old Jaw is dead",
                "It has gone down on the fossil bed among the slabs with its kind pressed into them, and lies there the way they do, on its side, the helmet up. It looks as if it has been there a very long time already.\n\n"
                + "In its gut were the stones it swallowed to grind its food with, worn smooth and polished green: jade."
                + (helm != null ? " Its helmet has come away whole, the plates still riveted at their seams and the jaw blades still sharp. It is older than anything your colony has ever owned." : "")
                + "\n\nBehind the helmet its flesh is pale and firm, like a sturgeon's, and there is a great deal of it.",
                LetterDefOf.PositiveEvent, helm != null ? new LookTargets(helm) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
        }
    }
}
