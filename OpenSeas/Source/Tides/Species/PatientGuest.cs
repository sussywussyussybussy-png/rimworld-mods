// The Patient Guest (ULTIMATE; parley rail). A narrow eel that rises upright in the shallows, names one colonist and
// a date (the third morning from its arrival), and then waits. It is a GUEST until the date: no faction, nobody fights
// it, it fights nobody. It stands in the water nearest its guest and follows them along the shore at a polite
// distance, and every morning at six it says how many mornings are left; each morning it stands a little closer.
// Harm it before the date and it simply sinks (it is gone, not hiding: the body is held under the sea by
// PatientGuestDepths) and comes back hours later, healed and nearer. A keeper at the parley rail may negotiate once a
// day (a Social roll: a good lie buys a morning, a poor one brings the date forward) or offer themselves instead.
// On the date it screams, joins the Entities, rises out of the water nearest its guest and hunts ONLY that one: it
// sprints, lunges across short gaps, goes under and comes up again in the water nearest them when they run, breaks
// doors and walls between them, swats aside anyone who stands in front of it, and whispers the name the whole time.
// When the guest is dead it takes the body into the sea and leaves. If the guest is away from the map it waits.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas.Tides.Species
{
    public class PatientGuest : TideBehaviour
    {
        const int Waiting = 0, Hunting = 1, Taking = 2;
        const int DawnTick = 6 * Hour;

        public Pawn mark;
        string markName = "someone";
        int state = Waiting;
        int due = -1;                    // the appointment (absolute tick)
        int lastMorning = -999999;       // when it last spoke the countdown
        float keep = 14f;                // the polite distance it keeps from its guest; shrinks every morning and every sinking
        int lastNegotiation = -999999;
        int nextWhisper, nextDive, nextLunge, nextSwat;
        int sinks;
        int bodyWaitSince = -1;          // the guest's body is out of reach (buried, carried): it waits a day for it
        bool absent;                     // hunting, but the guest has left the map: it waits, politely again
        IntVec3 drown = IntVec3.Invalid; // where it takes the body

        // not saved: recomputed
        IntVec3 standCell = IntVec3.Invalid, standFor = IntVec3.Invalid;
        int standAt = -999999;
        Thing blocker;
        int blockerAt = -999999;
        bool sinkPending;
        Pawn swatPending;
        Sustainer rush;

        static HediffDef appointmentDef;
        static HediffDef AppointmentDef
        {
            get { if (appointmentDef == null) appointmentDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_PatientGuest_Appointment"); return appointmentDef; }
        }

        // The guest, or whatever holds them on this map (a colonist carrying them, a casket): it goes for that instead.
        Thing Target
        {
            get
            {
                Map map = Map;
                if (mark == null || mark.Dead || map == null) return null;
                Thing t = mark.SpawnedParentOrMe;
                return t != null && t.Spawned && t.Map == map && Bands.InSea(map, t.Position) ? t : null;
            }
        }
        bool MarkHere { get { return Target != null; } }
        string Name { get { return mark != null ? mark.LabelShort : markName; } }

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            TideKit.MakeNeutral(Body);   // a guest: never hostile on arrival, whatever the kind's default faction says
            if (mark == null) mark = PickMark();
            if (mark != null) markName = mark.LabelShort;
            SetDue();
            lastMorning = Now;
            if (mark != null)
            {
                TideKit.Thought(mark, "OS_Tide_PatientGuest_Named");
                TideKit.Sanity(mark, -0.05f);
            }
            Speak(Name + ". Three mornings.", false, "OS_Tide_PatientGuest_Countdown", true);
        }

        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatBig; }

        public override string ArrivalLetterText()
        {
            string who = mark != null ? mark.LabelShort : "one of us";
            return "Something long and narrow has risen out of the water and stands upright in the shallows, very still, the way a guest stands "
                + "after knocking.\n\nIt turned to " + who + " and said " + who + "'s name, and then a date: the third morning from now. It said it "
                + "the way one confirms an appointment.\n\nIt has not come any closer. It does not seem to want anything else. Not yet.\n\n"
                + "It listens when it is spoken to. Someone could try, from a parley rail on the shore.";
        }

        Pawn PickMark()
        {
            List<Pawn> cs = TideKit.Colonists(Map);
            cs.RemoveAll(p => p.Downed);
            if (cs.Count == 0) return null;
            return cs[Rand.Range(0, cs.Count)];
        }

        void SetDue()
        {
            if (Map == null) { due = Now + 2 * Day + 12 * Hour; return; }
            int toDawn = ((DawnTick - GenLocalDate.DayTick(Map)) % Day + Day) % Day;
            if (toDawn < 2 * Hour) toDawn += Day;   // a dawn about to break is not a morning away
            due = Now + toDawn + 2 * Day;
        }

        public override void OnSpawned(bool respawningAfterLoad)
        {
            if (!respawningAfterLoad && comp.arrived && (state == Waiting || absent)) TideKit.MakeNeutral(Body);
        }

        // ------------------------------------------------------------------ the mind
        public override void TickInterval()
        {
            if (!Body.Spawned || Map == null) return;   // it went under during this very tick
            if (mark == null && state == Waiting)
            {
                mark = PickMark();
                if (mark != null) { markName = mark.LabelShort; SetDue(); }
            }
            if (mark != null && !mark.Dead && !mark.Destroyed) markName = mark.LabelShort;
            if (due < 0) SetDue();
            if (state != Taking && mark != null && (mark.Dead || mark.Destroyed)) { BeginTaking(); return; }
            if (state != Waiting && mark == null) { Leave("The Patient Guest has gone back into the sea. There is no one left to keep the appointment with."); return; }
            if (state == Waiting) TickWaiting();
            else if (state == Hunting) TickHunting();
            else TickTaking();
        }

        public override void Tick()
        {
            if (!Body.Spawned) return;
            if (sinkPending)
            {
                sinkPending = false;
                if (state == Waiting && Body.Spawned) SinkAway();
                return;
            }
            if (swatPending != null)
            {
                Pawn by = swatPending;
                swatPending = null;
                Swat(by);
            }
            // the wet rush of something moving far too fast through water
            bool fast = state != Waiting && !absent && Body.pather != null && Body.pather.Moving;
            if (fast)
            {
                if (rush == null || rush.Ended)
                {
                    SoundDef d = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Tide_PatientGuest_Rush");
                    if (d != null) rush = d.TrySpawnSustainer(SoundInfo.InMap(new TargetInfo(Body), MaintenanceType.PerTick));
                }
                if (rush != null && !rush.Ended) rush.Maintain();
            }
            else EndRush();
        }

        void EndRush() { if (rush != null && !rush.Ended) rush.End(); rush = null; }

        public override Job TryGiveJob()
        {
            if (state == Hunting) return HuntJob();
            if (state == Taking) return TakeJob();
            return WaitJob();
        }

        // ------------------------------------------------------------------ waiting (a guest)
        void TickWaiting()
        {
            if (TideKit.Hostile(Body)) TideKit.MakeNeutral(Body);
            RemoveAppointment();
            if (mark == null) return;
            if (Now >= due) { StartHunt(); return; }
            if (GenLocalDate.HourOfDay(Map) == 6 && Now - lastMorning > 20 * Hour) Morning();
            if (!MarkHere) return;
            if (Body.pather == null || !Body.pather.Moving) Body.rotationTracker.FaceTarget(Target);
            // being watched by it, every hour of the day
            if (TideTime.Due(Body, 600) && TideKit.CanSee(mark) && Target.Position.InHorDistOf(Body.Position, 22f)
                && GenSight.LineOfSight(Body.Position, Target.Position, Map)) TideKit.Sanity(mark, -0.004f);
        }

        void Morning()
        {
            lastMorning = Now;
            int left = Mathf.Max(1, Mathf.RoundToInt((due - Now) / (float)Day));
            keep = Mathf.Max(3f, keep - 3f);
            standAt = -999999;
            string line;
            if (left <= 1) line = Rand.Bool ? Name + ". Tomorrow morning." : "One more night, " + Name + ". Sleep, if you can.";
            else if (left == 2) line = Rand.Bool ? Name + ". Two more mornings." : "Two mornings, " + Name + ". I am in no hurry.";
            else line = Name + ". " + left + " mornings. I can wait.";
            Speak(line, true, "OS_Tide_PatientGuest_Countdown", true);
            if (mark != null)
            {
                TideKit.Thought(mark, "OS_Tide_PatientGuest_Named");
                if (TideKit.CanHear(mark)) TideKit.Sanity(mark, left <= 1 ? -0.06f : -0.04f);   // the guest hears it wherever they are
            }
            foreach (Pawn p in TideKit.Colonists(Map))
                if (p != mark && TideKit.CanHear(p) && p.Position.InHorDistOf(Body.Position, 35f)) TideKit.Sanity(p, -0.01f);
        }

        Job WaitJob()
        {
            IntVec3 c = StandCell();
            if (c.IsValid && c != Body.Position && !(Body.Position.InHorDistOf(c, 2.5f) && TideKit.IsWater(Body.Position, Map)))
                return TideKit.Goto(c, Body.Position.InHorDistOf(c, 20f) ? LocomotionUrgency.Walk : LocomotionUrgency.Jog, 600);
            return TideKit.Wait(240);
        }

        // The water cell nearest its guest that is at least `keep` cells from them; home water while they are away.
        IntVec3 StandCell()
        {
            if (!MarkHere)
            {
                IntVec3 h = comp.home;
                if (h.IsValid && h.InBounds(Map) && TideKit.IsWater(h, Map)) return h;
                return IntVec3.Invalid;
            }
            if (!standCell.IsValid || !standFor.IsValid || !Target.Position.InHorDistOf(standFor, 3.5f) || Now - standAt > 900)
            {
                standFor = Target.Position;
                standAt = Now;
                standCell = FindStand(Map, Target.Position, keep, 56f, true);
                if (!standCell.IsValid) standCell = FindStand(Map, Target.Position, 0f, 56f, true);
            }
            return standCell;
        }

        IntVec3 FindStand(Map map, IntVec3 from, float minDist, float maxDist, bool reach)
        {
            if (map == null || !from.InBounds(map)) return IntVec3.Invalid;
            int start = minDist > 0.5f ? GenRadial.NumCellsInRadius(minDist - 0.5f) : 0;
            int end = GenRadial.NumCellsInRadius(Mathf.Min(maxDist, Mathf.Min(56f, GenRadial.MaxRadialPatternRadius - 1f)));
            int tries = 0;
            for (int i = start; i < end; i++)
            {
                IntVec3 c = from + GenRadial.RadialPattern[i];
                if (!c.InBounds(map) || !Bands.InSea(map, c) || !TideKit.IsWater(c, map) || !c.Walkable(map)) continue;
                if (reach)
                {
                    if (!Body.Spawned) return c;
                    if (++tries > 24) break;
                    if (!Body.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) continue;
                }
                return c;
            }
            return IntVec3.Invalid;
        }

        // ------------------------------------------------------------------ sinking (before the date it cannot be hurt)
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            Pawn by = dinfo.Instigator as Pawn;
            if (state == Waiting)
            {
                if (amount > 0f || by != null) sinkPending = true;   // done next tick, never in the middle of a blow
                return;
            }
            if (by != null && by != mark && by != Body && by.Spawned && by.Map == Map && by.Position.InHorDistOf(Body.Position, 2.9f) && Now >= nextSwat)
            {
                nextSwat = Now + 150;
                swatPending = by;
            }
        }

        public override void OnDowned()
        {
            if (state == Waiting) { sinkPending = true; return; }
            DropCarried();
        }

        void SinkAway()
        {
            sinks++;
            keep = Mathf.Max(2f, keep - 3f);
            Messages.Message("The Patient Guest sinks out of sight. It will be back, a little nearer.", new TargetInfo(Body.Position, Map), MessageTypeDefOf.NeutralEvent, false);
            Sink(Rand.Range(3, 7) * Hour, IntVec3.Invalid);
        }

        void Sink(int ticks, IntVec3 riseAt)
        {
            TideKit.Play("OS_Tide_PatientGuest_Sink", Body);
            if (Body.Position.ShouldSpawnMotesAt(Map)) FleckMaker.WaterSplash(Body.DrawPos, Map, 3.2f, 6f);
            EndRush();
            PatientGuestDepths depths = PatientGuestDepths.For(Map);
            if (depths != null) depths.Hold(Body, Now + ticks, riseAt);
        }

        // Called by PatientGuestDepths when the body has been put back on the map.
        public void OnRisen()
        {
            TideKit.Play("OS_Tide_PatientGuest_Rise", Body);
            if (Body.Position.ShouldSpawnMotesAt(Map)) FleckMaker.WaterSplash(Body.DrawPos, Map, 3f, 5f);
            standAt = -999999;
            blockerAt = -999999;
            if (state == Waiting)
            {
                TideKit.MakeNeutral(Body);
                HealAll();
                Speak(Rand.Bool ? "Still here, " + Name + "." : "That was rude, " + Name + ". The date stands.", true, "OS_Tide_PatientGuest_Call", false);
                if (mark != null && TideKit.CanHear(mark)) TideKit.Sanity(mark, -0.02f);
            }
            else if (state == Hunting && MarkHere)
            {
                TideKit.Force(Body, HuntJob());
            }
        }

        // Where it comes back up if nobody chose a cell (also the fallback when the chosen cell is gone).
        public IntVec3 RiseCell(Map map)
        {
            IntVec3 c = IntVec3.Invalid;
            Thing t = mark != null && !mark.Dead ? mark.SpawnedParentOrMe : null;
            if (t != null && t.Spawned && t.Map == map) c = FindStand(map, t.Position, state == Waiting ? keep : 2f, 56f, false);
            if (!c.IsValid && comp.home.IsValid && comp.home.InBounds(map) && comp.home.Walkable(map)) c = comp.home;
            return c;
        }

        void HealAll()
        {
            List<Hediff> hs = new List<Hediff>(Body.health.hediffSet.hediffs);
            foreach (Hediff h in hs) if (h is Hediff_Injury) Body.health.RemoveHediff(h);
        }

        // ------------------------------------------------------------------ the appointment
        void StartHunt()
        {
            state = Hunting;
            standAt = -999999;
            EnsureAppointment();
            if (!MarkHere)
            {
                absent = true;
                TideKit.MakeNeutral(Body);
                Speak("It is morning, " + Name + ". I will wait.", true, "OS_Tide_PatientGuest_Countdown", true);
                return;
            }
            TideKit.MakeHostile(Body);
            TideKit.PlayOnCamera("OS_Tide_PatientGuest_Appointment", Map);
            TideKit.Shake(Map, 2.5f);
            Find.LetterStack.ReceiveLetter("The appointment",
                "It is the third morning. The Patient Guest has stopped waiting.\n\nIt came out of the water screaming " + Name + "'s name, and it is "
                + "very fast now. It does not care about anyone else. Doors and walls will not keep it out for long; neither will people who stand in "
                + "its way.\n\nIt will take " + Name + " into the sea with it.", LetterDefOf.ThreatBig, new LookTargets(Body));
            Speak(Name + ". It is morning.", true, null, false);
            TideKit.Thought(mark, "OS_Tide_PatientGuest_Due");
            TideKit.Sanity(mark, -0.12f);
            foreach (Pawn p in TideKit.Colonists(Map)) if (p != mark && TideKit.CanHear(p)) TideKit.Sanity(p, -0.03f);
            nextWhisper = Now + 360;
            nextLunge = Now + 240;
            nextDive = Now;
            if (!Target.Position.InHorDistOf(Body.Position, 18f) && DiveNear(Target)) return;
            TideKit.Force(Body, HuntJob());
        }

        void EnsureAppointment()
        {
            HediffDef d = AppointmentDef;
            if (d == null || Body.health.hediffSet.GetFirstHediffOfDef(d, false) != null) return;
            Body.health.AddHediff(d, null, null, null);
        }

        void RemoveAppointment()
        {
            HediffDef d = AppointmentDef;
            Hediff h = d == null ? null : Body.health.hediffSet.GetFirstHediffOfDef(d, false);
            if (h != null) Body.health.RemoveHediff(h);
        }

        void TickHunting()
        {
            if (!MarkHere)
            {
                if (!absent)
                {
                    absent = true;
                    TideKit.MakeNeutral(Body);
                    Speak("I will wait, " + Name + ".", true, "OS_Tide_PatientGuest_Call", false);
                }
                return;
            }
            if (absent)
            {
                absent = false;
                TideKit.MakeHostile(Body);
                Speak("There you are, " + Name + ".", true, "OS_Tide_PatientGuest_Name", false);
                TideKit.Sanity(mark, -0.06f);
                nextDive = Now;
            }
            if (!TideKit.Hostile(Body)) TideKit.MakeHostile(Body);
            EnsureAppointment();
            float d = (Target.Position - Body.Position).LengthHorizontal;
            if (Now >= nextWhisper) { nextWhisper = Now + Rand.Range(420, 900); Whisper(); }
            if (d > 28f && Now >= nextDive)
            {
                nextDive = Now + 1500;
                if (DiveNear(Target)) return;
            }
            if (d > 2.2f && d <= 7.5f && Now >= nextLunge && GenSight.LineOfSight(Body.Position, Target.Position, Map)) Lunge();
            if (d < 14f && TideKit.CanSee(mark)) TideKit.Sanity(mark, -0.002f);
            // never let anything distract it for long
            if (Body.CurJob == null || Body.CurJob.def != JobDefOf.AttackMelee)
            {
                Job j = HuntJob();
                if (j != null && j.def == JobDefOf.AttackMelee) TideKit.Force(Body, j);
            }
        }

        Job HuntJob()
        {
            if (!MarkHere) return WaitJob();
            if (Body.CanReach(Target, PathEndMode.Touch, Danger.Deadly, true, true, TraverseMode.ByPawn))
            {
                Job j = JobMaker.MakeJob(JobDefOf.AttackMelee, Target);
                j.killIncappedTarget = Target == mark;
                j.canBashDoors = true;
                j.canBashFences = true;
                j.attackDoorIfTargetLost = true;
                j.locomotionUrgency = LocomotionUrgency.Sprint;
                j.expiryInterval = 480;
                j.checkOverrideOnExpire = true;
                return j;
            }
            Thing b = Blocker(Target.Position);
            if (b != null)
            {
                Job j2 = JobMaker.MakeJob(JobDefOf.AttackMelee, b);
                j2.locomotionUrgency = LocomotionUrgency.Sprint;
                j2.expiryInterval = 600;
                j2.checkOverrideOnExpire = true;
                return j2;
            }
            return TideKit.Wait(120);
        }

        // The nearest wall or door around its guest that it can get to (the guest has shut themselves in).
        Thing Blocker(IntVec3 around)
        {
            if (blocker != null && blocker.Spawned && !blocker.Destroyed && Now - blockerAt < 250) return blocker;
            blockerAt = Now;
            blocker = null;
            int tries = 0;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(around, 14f, false))
            {
                if (!c.InBounds(Map)) continue;
                Building b = c.GetEdifice(Map);
                if (b == null || !b.def.useHitPoints || !b.def.destroyable) continue;
                if (b.def.passability != Traversability.Impassable && !(b is Building_Door)) continue;
                if (++tries > 30) break;
                if (!Body.CanReach(b, PathEndMode.Touch, Danger.Deadly, true, true, TraverseMode.ByPawn)) continue;
                blocker = b;
                break;
            }
            return blocker;
        }

        // Goes under and comes up in the water nearest its guest.
        bool DiveNear(Thing target)
        {
            IntVec3 c = FindStand(Map, target.Position, 1.5f, 14f, false);
            if (!c.IsValid || c.InHorDistOf(Body.Position, 10f)) return false;
            Sink(Rand.Range(90, 160), c);
            return true;
        }

        void Lunge()
        {
            nextLunge = Now + Rand.Range(420, 720);
            IntVec3 best = IntVec3.Invalid;
            float bd = float.MaxValue;
            foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(Target))
            {
                if (!c.InBounds(Map) || !c.Standable(Map) || c.GetFirstPawn(Map) != null) continue;
                if (!GenSight.LineOfSight(Body.Position, c, Map)) continue;
                float d = (c - Body.Position).LengthHorizontalSquared;
                if (d < bd) { bd = d; best = c; }
            }
            if (!best.IsValid) return;
            Vector3 from = Body.DrawPos;
            if (!TideKit.Teleport(Body, best)) return;
            if (Body.Position.ShouldSpawnMotesAt(Map))
            {
                Vector3 to = Body.DrawPos;
                for (int i = 1; i <= 4; i++) FleckMaker.ThrowDustPuffThick(Vector3.Lerp(from, to, i / 5f), Map, 1.2f, new Color(0.55f, 0.65f, 0.65f, 0.6f));
            }
            TideKit.Play("OS_Tide_PatientGuest_Attack", Body);
            TideKit.Stun(mark, 45, Body);
            TideKit.Force(Body, HuntJob());
        }

        void Whisper()
        {
            string[] lines =
            {
                Name + ".", "It is morning, " + Name + ".", "You knew the date, " + Name + ".", "Come here, " + Name + ".",
                "I waited so nicely, " + Name + ".", "Don't make me ask again, " + Name + "."
            };
            Speak(lines[Rand.Range(0, lines.Length)], false, "OS_Tide_PatientGuest_Name", false);
            if (TideKit.CanHear(mark)) TideKit.Sanity(mark, -0.01f);
        }

        // Someone got between it and its guest: it moves them, the way you move a chair.
        void Swat(Pawn by)
        {
            if (!TideKit.Alive(by) || !by.Spawned || by.Map != Map || !Body.Spawned || Body.Downed) return;
            IntVec3 away = by.Position + (by.Position - Body.Position) * 4;
            TideKit.Hurt(by, Rand.Range(12f, 19f), Body, DamageDefOf.Blunt);
            if (TideKit.Alive(by) && by.Spawned) TideKit.Drag(by, away, 3, 120);
            TideKit.Play("OS_Tide_PatientGuest_Attack", Body);
            TideKit.Say(Body, "Not you.", false, TideKit.Threat);
            TideKit.Sanity(by, -0.02f);
        }

        // ------------------------------------------------------------------ taking the guest home
        void BeginTaking()
        {
            state = Taking;
            absent = false;
            bodyWaitSince = Now;
            drown = IntVec3.Invalid;
            EndRush();
            Speak("There. That wasn't so hard, " + Name + ".", true, "OS_Tide_PatientGuest_Call", false);
        }

        void TickTaking()
        {
            Thing carried = Body.carryTracker != null ? Body.carryTracker.CarriedThing : null;
            if (carried != null)
            {
                if (!drown.IsValid) drown = DrownCell();
                bool there = !drown.IsValid || Body.Position.InHorDistOf(drown, 1.5f)
                    || (TideKit.IsDeep(Body.Position, Map) && TideKit.DistanceToLand(Map, Body.Position) >= 5)
                    || Now - bodyWaitSince > 2 * Hour;   // the way out is blocked: it goes under where it stands
                if (there) Finish(carried);
                return;
            }
            Corpse corpse = mark != null ? mark.Corpse : null;
            if (corpse == null || corpse.Destroyed) { Leave("The Patient Guest has gone back into the sea. There was nothing left of " + Name + " to take."); return; }
            // The body is somewhere it cannot go (a grave, someone's arms, a ship's deck, another level, behind walls
            // it has not broken yet): it waits, but not for ever. (It used to wait without end for a body that was on
            // the map and out of reach, and stood in the water doing nothing.)
            if (!BodyHere(corpse) || !(Body.Position.AdjacentTo8WayOrInside(corpse.Position) || CanGetTo(corpse)))
            {
                if (Now - bodyWaitSince > 8 * Hour) Leave("The Patient Guest waited for " + Name + "'s body, then went back into the sea without it.");
                return;
            }
            bodyWaitSince = Now;
            if (!Body.Position.AdjacentTo8WayOrInside(corpse.Position) || Body.carryTracker == null) return;
            // (the counted form lifts the body off the ground; the plain one put it in its arms and left it lying there too)
            bool got = false;
            try { got = Body.carryTracker.TryStartCarry(corpse, 1, false) > 0; } catch (Exception) { got = false; }
            if (!got)
            {
                if (++pickTries >= 3) { pickTries = 0; Finish(corpse); }      // it cannot lift it: it drags it under from where it lies
                return;
            }
            pickTries = 0;
            drown = DrownCell();
            TideKit.Say(Body, "Come along, " + Name + ".", false, TideKit.Voice);
            foreach (Pawn p in TideKit.Colonists(Map))
                if (TideKit.CanSee(p) && p.Position.InHorDistOf(Body.Position, 25f)) TideKit.Sanity(p, -0.04f);
            TideKit.Force(Body, TakeJob());
        }

        int pickTries;                   // not saved: tries at lifting the body that failed

        bool BodyHere(Corpse c) { return c != null && c.Spawned && c.Map == Map && Bands.InSea(Map, c.Position); }
        bool CanGetTo(Thing t) { return Body.CanReach(t, PathEndMode.ClosestTouch, Danger.Deadly, true, true, TraverseMode.ByPawn); }

        Job TakeJob()
        {
            Thing carried = Body.carryTracker != null ? Body.carryTracker.CarriedThing : null;
            if (carried != null)
            {
                if (!drown.IsValid) drown = DrownCell();
                // At the spot already: wait for TickTaking (a Goto to its own cell ends at once and loops the think tree).
                return drown.IsValid && !Body.Position.InHorDistOf(drown, 1.5f) ? TideKit.Goto(drown, LocomotionUrgency.Jog, 1500) : TideKit.Wait(60);
            }
            Corpse corpse = mark != null ? mark.Corpse : null;
            if (BodyHere(corpse))
            {
                if (Body.Position.AdjacentTo8WayOrInside(corpse.Position)) return TideKit.Wait(30);   // beside the body: TickTaking picks it up
                if (CanGetTo(corpse))
                {
                    Job j = JobMaker.MakeJob(JobDefOf.Goto, corpse.Position);
                    j.locomotionUrgency = LocomotionUrgency.Jog;
                    j.canBashDoors = true;
                    j.canBashFences = true;
                    j.expiryInterval = 600;
                    j.checkOverrideOnExpire = true;
                    return j;
                }
                // shut away from it: it breaks in, as it did for the living guest
                Thing b = Blocker(corpse.Position);
                if (b != null)
                {
                    Job j2 = JobMaker.MakeJob(JobDefOf.AttackMelee, b);
                    j2.locomotionUrgency = LocomotionUrgency.Jog;
                    j2.expiryInterval = 600;
                    j2.checkOverrideOnExpire = true;
                    return j2;
                }
            }
            return WaitJob();
        }

        // The water farthest from land that it can actually walk/swim to (deep water is impassable without Waves or
        // SeafaringFix: an unreachable target would leave it standing on the shore with the body forever).
        IntVec3 DrownCell()
        {
            Map map = Map;
            IntVec3 from = Body.Position, best = IntVec3.Invalid;
            int bestD = -1, tries = 0;
            int n = GenRadial.NumCellsInRadius(40f);
            for (int i = 0; i < n; i += 2)
            {
                IntVec3 c = from + GenRadial.RadialPattern[i];
                if (!c.InBounds(map) || !Bands.InSea(map, c) || !TideKit.IsWater(c, map) || !c.Walkable(map)) continue;
                int d = TideKit.DistanceToLand(map, c) + (TideKit.IsDeep(c, map) ? 3 : 0);
                if (d <= bestD) continue;
                if (++tries > 40) break;
                if (!Body.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) continue;
                best = c;
                bestD = d;
                if (d >= 9) break;
            }
            return best;
        }

        void Finish(Thing carried)
        {
            TideKit.Play("OS_Tide_PatientGuest_Sink", Body);
            foreach (Pawn p in TideKit.Colonists(Map))
                if (p.Position.InHorDistOf(Body.Position, 40f) && TideKit.CanSee(p)) { TideKit.Sanity(p, -0.03f); TideKit.Thought(p, "OS_Tide_PatientGuest_Kept"); }
            TideKit.PullUnder(carried, Name + " has been taken into the sea by the Patient Guest. It kept its appointment.\n\nThere is nothing to bury.");
            Leave(null);
        }

        void DropCarried()
        {
            if (Body.carryTracker == null || Body.carryTracker.CarriedThing == null || !Body.Spawned) return;
            Thing dropped;
            Body.carryTracker.TryDropCarriedThing(Body.Position, ThingPlaceMode.Near, out dropped, null);
        }

        void Leave(string message)
        {
            EndRush();
            DropCarried();
            if (!message.NullOrEmpty()) Messages.Message(message, new TargetInfo(Body.Position, Map), MessageTypeDefOf.NeutralEvent, false);
            if (Body.Spawned && Body.Position.ShouldSpawnMotesAt(Map)) FleckMaker.WaterSplash(Body.DrawPos, Map, 3.5f, 6f);
            TideKit.Play("OS_Tide_PatientGuest_Sink", Body);
            if (!Body.Destroyed) Body.Destroy(DestroyMode.Vanish);
        }

        public override void OnKilled(Map map, DamageInfo? dinfo)
        {
            EndRush();
            if (map == null || mark == null || mark.Dead) return;
            Find.LetterStack.ReceiveLetter("The appointment is cancelled",
                "The Patient Guest is dead. Nobody is coming for " + Name + " in the morning.\n\nThe water where it stood is very calm.",
                LetterDefOf.PositiveEvent, new LookTargets(new TargetInfo(Body.Position, map)));
            TideKit.Thought(mark, "OS_Tide_PatientGuest_Cancelled");
            TideKit.Sanity(mark, 0.08f);
        }

        public override void OnStudied(Pawn studier)
        {
            if (state == Waiting && studier != null && studier != mark) TideKit.Sanity(studier, -0.02f);   // it tells the researcher the date, too
        }

        // ------------------------------------------------------------------ speech
        void Speak(string words, bool message, string sound, bool onCamera)
        {
            if (!Body.Spawned) return;
            TideKit.Say(Body, words, message, state == Hunting ? TideKit.Threat : TideKit.Voice);
            if (sound == null) return;
            if (onCamera) TideKit.PlayOnCamera(sound, Map);
            else TideKit.Play(sound, Body);
        }

        // ------------------------------------------------------------------ the parley rail
        public override string ServiceLabel { get { return "Negotiate the date"; } }

        public override IEnumerable<KeyValuePair<string, int>> ServiceOptions()
        {
            yield return new KeyValuePair<string, int>("Ask for one more morning (Social)", 1);
            yield return new KeyValuePair<string, int>("Offer yourself in " + Name + "'s place", 2);
        }

        public override bool ReadyForService(out string reason)
        {
            reason = null;
            if (state != Waiting) { reason = "The Patient Guest is past talking."; return false; }
            if (Now - lastNegotiation < Day) { reason = "The Patient Guest has already listened today. It will listen again in " + ((lastNegotiation + Day - Now) / Hour + 1) + " h."; return false; }
            return true;
        }

        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            lastNegotiation = Now;
            if (reply == 2)
            {
                if (worker == mark) { Speak("It is already your appointment, " + Name + ".", true, "OS_Tide_PatientGuest_Call", false); return false; }
                Pawn old = mark;
                mark = worker;
                markName = worker.LabelShort;
                standAt = -999999;
                Speak(worker.LabelShort + ", then. The date stands.", true, "OS_Tide_PatientGuest_Countdown", false);
                TideKit.Thought(worker, "OS_Tide_PatientGuest_Named");
                TideKit.Sanity(worker, -0.08f);
                if (old != null && !old.Dead) TideKit.Sanity(old, 0.05f);
                Messages.Message(worker.LabelShortCap + " has taken " + (old != null ? old.LabelShort : "the guest") + "'s place. The Patient Guest now waits for " + worker.LabelShort + ".",
                    new LookTargets(worker), MessageTypeDefOf.NeutralEvent, false);
                return false;
            }
            int social = worker.skills != null ? worker.skills.GetSkill(SkillDefOf.Social).Level : 0;
            float chance = Mathf.Clamp(0.2f + social * 0.045f, 0.1f, 0.9f);
            if (worker == mark) chance *= 0.6f;   // begging is not lying
            if (worker.skills != null) worker.skills.Learn(SkillDefOf.Social, 400f);
            if (Rand.Chance(chance))
            {
                due = Mathf.Min(due + Day, Now + 6 * Day);
                Speak(Rand.Bool ? "Very well. One more morning." : "How kind. Another morning, then.", true, "OS_Tide_PatientGuest_Call", false);
                Messages.Message(worker.LabelShortCap + " talked the Patient Guest into one more morning.", new LookTargets(worker), MessageTypeDefOf.PositiveEvent, false);
            }
            else
            {
                due = Mathf.Max(Now + 2 * Hour, due - 10 * Hour);
                Speak(Rand.Bool ? "You lie poorly." : "That was not true. Earlier, then.", true, "OS_Tide_PatientGuest_Name", false);
                Messages.Message("The Patient Guest saw through " + worker.LabelShort + ". The appointment is earlier now.", new LookTargets(worker), MessageTypeDefOf.NegativeEvent, false);
                TideKit.Sanity(worker, -0.05f);
                if (mark != null) TideKit.Sanity(mark, -0.03f);
            }
            return false;
        }

        // ------------------------------------------------------------------ UI
        // Its body (LongBody): while it waits it lies coiled in the shallows with its neck standing up; hunting, it
        // stretches out and shows nearly all of itself.
        public override void BodyPose(BodyPose pose)
        {
            if (state == Waiting) { pose.coil = 1f; pose.rise = 1f; pose.surfaced = 1f; }
            else pose.surfaced = 0.8f;
        }

        // Until the date it keeps to the water; on the date it goes wherever its guest is.
        public override float LandReach { get { return state == Waiting ? 0f : -1f; } }

        public override string InspectExtra()
        {
            if (mark == null) return "It has not named anyone yet.";
            if (state == Waiting)
            {
                int h = Mathf.Max(0, (due - Now) / Hour);
                string s = "It has named " + Name + ". The appointment is in " + h + " h.";
                if (!MarkHere) s += " " + Name + " is away; it will wait.";
                if (Now - lastNegotiation < Day) s += "\nIt will listen at the parley rail again in " + ((lastNegotiation + Day - Now) / Hour + 1) + " h.";
                return s;
            }
            if (state == Hunting) return absent ? "It is waiting for " + Name + " to come back." : "It is keeping its appointment with " + Name + ".";
            if (Body.carryTracker != null && Body.carryTracker.CarriedThing != null) return "It is taking " + Name + " into the sea.";
            Corpse lying = mark != null ? mark.Corpse : null;
            if (BodyHere(lying) && (Body.Position.AdjacentTo8WayOrInside(lying.Position) || CanGetTo(lying))) return "It is going for " + Name + "'s body, to take it into the sea.";
            int left = Mathf.Max(1, (bodyWaitSince + 8 * Hour - Now) / Hour + 1);
            return "It cannot get to " + Name + "'s body. It will wait " + left + " h more for it, then leave.";
        }

        public override IEnumerable<Gizmo> Gizmos()
        {
            if (!Prefs.DevMode || state != Waiting) yield break;
            yield return new Command_Action { defaultLabel = "DEV: next morning", icon = Body.def.uiIcon, action = delegate { lastMorning = -999999; Morning(); } };
            yield return new Command_Action { defaultLabel = "DEV: keep the appointment now", icon = Body.def.uiIcon, action = delegate { due = Now; } };
        }

        public override string MindContext(Pawn about)
        {
            if (mark == null) return null;
            if (about == mark)
            {
                if (state == Waiting) return "A polite, upright eel-thing in the water (the Patient Guest) has named you and set an appointment for you in "
                    + Mathf.Max(0, (due - Now) / Hour) + " hours. It follows you along the shore and counts down the mornings. When the date comes it will hunt you.";
                if (state == Hunting) return "The Patient Guest is hunting you right now. It is the morning of your appointment.";
                return null;
            }
            if (state == Waiting) return "The Patient Guest in the water has named " + Name + "; it will come for " + Name + " on the third morning.";
            if (state == Hunting) return "The Patient Guest is hunting " + Name + " and ignores everyone who stays out of its way.";
            return null;
        }

        public override void ExposeData()
        {
            Scribe_References.Look(ref mark, "mark");
            Scribe_Values.Look(ref markName, "markName", "someone");
            Scribe_Values.Look(ref state, "state", Waiting);
            Scribe_Values.Look(ref due, "due", -1);
            Scribe_Values.Look(ref lastMorning, "lastMorning", -999999);
            Scribe_Values.Look(ref keep, "keep", 14f);
            Scribe_Values.Look(ref lastNegotiation, "lastNegotiation", -999999);
            Scribe_Values.Look(ref nextWhisper, "nextWhisper");
            Scribe_Values.Look(ref nextDive, "nextDive");
            Scribe_Values.Look(ref nextLunge, "nextLunge");
            Scribe_Values.Look(ref sinks, "sinks");
            Scribe_Values.Look(ref bodyWaitSince, "bodyWaitSince", -1);
            Scribe_Values.Look(ref absent, "absent");
            Scribe_Values.Look(ref drown, "drown", IntVec3.Invalid);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && markName == null) markName = "someone";
        }
    }

    // ------------------------------------------------------------------ under the sea
    // Where the Patient Guest is while it is "gone": despawned and held here (saved with the map), then put back.
    public class PatientGuestDepths : MapComponent, IThingHolder
    {
        ThingOwner<Pawn> held;
        List<PatientGuestSunk> records = new List<PatientGuestSunk>();

        public PatientGuestDepths(Map map) : base(map) { held = new ThingOwner<Pawn>(this); }

        public static PatientGuestDepths For(Map map) { return map == null ? null : map.GetComponent<PatientGuestDepths>(); }

        public IThingHolder ParentHolder { get { return map; } }
        public ThingOwner GetDirectlyHeldThings() { return held; }
        public void GetChildHolders(List<IThingHolder> outChildren) { ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, GetDirectlyHeldThings()); }

        public void Hold(Pawn p, int until, IntVec3 riseAt)
        {
            if (p == null || !p.Spawned || p.Map != map) return;
            IntVec3 was = p.Position;
            p.DeSpawn(DestroyMode.Vanish);
            if (!held.TryAdd(p, false))
            {
                GenSpawn.Spawn(p, was, map);   // could not hold it: it stays
                return;
            }
            records.Add(new PatientGuestSunk { pawn = p, riseTick = until, cell = riseAt });
        }

        public override void MapComponentTick()
        {
            if (held.Count == 0 || !TideTime.Due(GetHashCode(), 30)) return;
            int now = Find.TickManager.TicksGame;
            for (int i = records.Count - 1; i >= 0; i--)
            {
                PatientGuestSunk r = records[i];
                if (r.pawn == null || !held.Contains(r.pawn)) { records.RemoveAt(i); continue; }
                if (now < r.riseTick) continue;
                records.RemoveAt(i);
                held.Remove(r.pawn);
                Rise(r.pawn, r.cell);
            }
            // a held body without a record (an old save, an error): put it back now
            for (int i = held.Count - 1; i >= 0; i--)
            {
                Pawn p = held[i];
                bool known = false;
                foreach (PatientGuestSunk r in records) if (r.pawn == p) { known = true; break; }
                if (!known) { held.Remove(p); Rise(p, IntVec3.Invalid); }
            }
        }

        void Rise(Pawn p, IntVec3 c)
        {
            if (p == null || p.Destroyed) return;
            TideEntity tide = p.TryGetComp<TideEntity>();
            PatientGuest guest = tide != null ? tide.Behaviour as PatientGuest : null;
            if (!c.IsValid || !c.InBounds(map) || !c.Walkable(map)) c = guest != null ? guest.RiseCell(map) : IntVec3.Invalid;
            if (!c.IsValid || !c.InBounds(map) || !c.Walkable(map)) c = TideArrival.Shore(map);
            if (!c.IsValid || !c.InBounds(map))
            {
                IntVec3 any;
                if (!CellFinder.TryFindRandomCellNear(Bands.SeaCenterCell(map), map, 60, x => x.Walkable(map) && Bands.InSea(map, x), out any)) any = Bands.SeaCenterCell(map);
                c = any;
            }
            try
            {
                GenSpawn.Spawn(p, c, map);
                if (guest != null) guest.OnRisen();
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Patient Guest could not rise: " + e, 0x5a7e0e1); }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Deep.Look(ref held, "held", this);
            Scribe_Collections.Look(ref records, "records", LookMode.Deep);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (held == null) held = new ThingOwner<Pawn>(this);
                if (records == null) records = new List<PatientGuestSunk>();
                records.RemoveAll(r => r == null || r.pawn == null);
            }
        }
    }

    public class PatientGuestSunk : IExposable
    {
        public Pawn pawn;
        public int riseTick;
        public IntVec3 cell = IntVec3.Invalid;
        public void ExposeData()
        {
            Scribe_References.Look(ref pawn, "pawn");
            Scribe_Values.Look(ref riseTick, "riseTick");
            Scribe_Values.Look(ref cell, "cell", IntVec3.Invalid);
        }
    }
}
