// Underfoot (Basic, parley rail). A pale, long-fingered thing that lives in the shallows under docks and along the
// waterline. It marks one colonist and follows them along the shore from the water, knocking under the boards each
// time it settles beneath them. When the mark lingers beside the water (or on a dock) for a few seconds it lunges,
// bites, drags them into the water and lets go, then goes deep for hours. Hostile only during the lunge.
// Walking the parley rail makes the keeper its new mark; a drafted keeper standing watch at the rail keeps it settled.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas.Tides.Species
{
    public class Underfoot : TideBehaviour
    {
        const int Stalking = 0, Lunging = 1, Deep = 2;
        const int ExposedTicks = 180;          // the mark must linger ~3 s beside the water
        const int ReachToLunge = 9;            // and be within this many cells of it

        Pawn marked;
        int state;
        int stateUntil;
        int lungeAt = -1;
        int lungeStep;
        int exposed;                           // ticks the mark has stood by the water within reach
        IntVec3 goal = IntVec3.Invalid;        // the water cell nearest the mark
        IntVec3 deepSpot = IntVec3.Invalid;    // where it goes to hide
        IntVec3 lastKnockSpot = IntVec3.Invalid;
        int lastKnock = -99999;
        int markLostAt = -1;
        bool inland;

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            ChooseMark(null, false);
            deepSpot = IntVec3.Invalid;
        }

        public override string ArrivalLetterText()
        {
            string who = marked != null ? marked.LabelShort : "one of the colonists";
            return "Something pale has come in under the waterline. Long fingers, a face that stays just below the surface, a body that fits where the boards meet the water.\n\n"
                + "It has chosen " + who + ". Wherever " + who + " walks, it keeps pace along the shore, unseen, and knocks from underneath when it catches up.\n\n"
                + "It is waiting for " + who + " to linger.";
        }

        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatSmall; }

        // ------------------------------------------------------------------ the mark
        bool MarkHere() { return TideKit.OnMap(marked, Map); }

        void CheckMark()
        {
            if (marked != null && (marked.Dead || marked.Discarded || (marked.Faction != Faction.OfPlayer && !marked.IsPrisonerOfColony && !marked.IsSlaveOfColony)))
            {
                marked = null;
                markLostAt = Now;
            }
            if (marked != null)
            {
                if (MarkHere() || marked.MapHeld == Map) { markLostAt = -1; return; }
                if (markLostAt < 0) markLostAt = Now;
                if (Now - markLostAt < 2 * Day) return;      // gone from the map: it waits two days
                marked = null;
            }
            if (markLostAt < 0) markLostAt = Now;
            if (Now - markLostAt >= Hour) ChooseMark(null, true);
        }

        void ChooseMark(Pawn who, bool announce)
        {
            if (who == null)
            {
                List<Pawn> list = TideKit.Colonists(Map);
                list.RemoveAll(p => p.Downed);
                who = TideKit.Nearest(list, Body.Position);
            }
            if (who == null) return;
            marked = who;
            markLostAt = -1;
            exposed = 0;
            TideKit.Play("OS_Tide_Underfoot_Chuckle", Body);
            TideKit.Thought(who, "OS_Tide_Underfoot_Marked");
            TideKit.Sanity(who, -0.01f);
            if (announce)
                Messages.Message("Something under the water has started to follow " + who.LabelShort + "'s footsteps.", new LookTargets(who), MessageTypeDefOf.ThreatSmall, false);
        }

        // ------------------------------------------------------------------ the mind
        public override void TickInterval()
        {
            if (state == Lunging) return;              // Tick() runs the lunge
            CheckMark();
            KeepInWater();
            if (comp.Quiet) { exposed = 0; KeeperWatch(); return; }
            if (state == Deep)
            {
                if (Now < stateUntil) return;
                state = Stalking;
            }
            if (!MarkHere()) { NightKnock(); return; }

            Pawn m = marked;
            IntVec3 near = SwimCellNear(Map, m.Position, 25);
            inland = !near.IsValid;
            goal = inland ? SwimCellNear(Map, m.Position, 56) : near;
            if (!goal.IsValid) goal = comp.home;

            // a new job when the mark has walked on
            Job cur = Body.CurJob;
            if (cur != null && cur.def == JobDefOf.Goto && goal.IsValid && cur.targetA.Cell.DistanceToSquared(goal) > 16)
                Body.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);

            if (inland) { NightKnock(); exposed = 0; return; }

            // it has caught up with them: the knock
            if (goal.IsValid && Body.Position.InHorDistOf(goal, 1.9f) && (!lastKnockSpot.IsValid || lastKnockSpot.DistanceToSquared(goal) > 4) && Now - lastKnock > 600)
            {
                Knock(Body.Position, 1f);
                lastKnockSpot = goal;
            }

            bool lingering = !m.Downed && m.CarriedBy == null && !m.pather.MovingNow
                && (TideKit.ByWater(m.Position, Map, 1) || OverWater(m.Position, Map))
                && m.Position.InHorDistOf(Body.Position, ReachToLunge);
            exposed = lingering ? exposed + 60 : 0;
            if (exposed >= ExposedTicks) StartLunge();
        }

        public override Job TryGiveJob()
        {
            if (state == Lunging) return TideKit.Wait(30);
            if (state == Deep)
            {
                if (!deepSpot.IsValid || !TideKit.IsWater(deepSpot, Map)) deepSpot = FindDeep(Body.Position);
                if (deepSpot.IsValid && Body.Position != deepSpot && Body.CanReach(deepSpot, PathEndMode.OnCell, Danger.Deadly))
                    return TideKit.Goto(deepSpot, LocomotionUrgency.Jog, 2000);
                return TideKit.Wait(250);
            }
            if (comp.Quiet) return null;               // drift near its home water
            if (goal.IsValid && Body.Position != goal)
            {
                if (!Body.CanReach(goal, PathEndMode.OnCell, Danger.Deadly))
                {
                    // another stretch of water: it goes under and comes up there
                    if (TideKit.IsWater(goal, Map) && goal.Walkable(Map)) TideKit.Teleport(Body, goal);
                    return TideKit.Wait(60);
                }
                bool far = !Body.Position.InHorDistOf(goal, 12f);
                return TideKit.Goto(goal, far ? LocomotionUrgency.Jog : LocomotionUrgency.Walk, 600);
            }
            return TideKit.Wait(90);
        }

        // It never walks on land: if its path took it ashore, it slips back under and comes up where it was going.
        void KeepInWater()
        {
            IntVec3 p = Body.Position;
            if (OverWater(p, Map)) return;
            IntVec3 want = state == Deep || comp.Quiet ? deepSpot : goal;
            IntVec3 to = want.IsValid && TideKit.IsWater(want, Map) && want.Walkable(Map) ? want : SwimCellNear(Map, p, 56);
            if (!to.IsValid) return;
            if (TideKit.Teleport(Body, to) && Body.jobs != null) Body.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);
        }

        // ------------------------------------------------------------------ knocking
        void Knock(IntVec3 at, float volume)
        {
            lastKnock = Now;
            PlayAt("OS_Tide_Underfoot_Knock", at, Map, volume);
            Pawn m = marked;
            if (MarkHere() && TideKit.CanHear(m) && m.Position.InHorDistOf(at, 35f) && RestUtility.Awake(m))
            {
                TideKit.Sanity(m, -0.006f);
                TideKit.Thought(m, "OS_Tide_Underfoot_Knocking");
            }
            foreach (Pawn p in TideKit.Colonists(Map))
                if (p != m && p.Position.InHorDistOf(at, 10f) && TideKit.CanHear(p) && RestUtility.Awake(p)) TideKit.Thought(p, "OS_Tide_Underfoot_Knocking");
        }

        // When the mark is far inland it waits at the nearest water; at night the mark hears it knocking anyway,
        // from under the floor, wherever they are.
        void NightKnock()
        {
            if (!MarkHere() || Now - lastKnock < 3500) return;
            int h = GenLocalDate.HourOfDay(Map);
            if (h < 22 && h >= 5) return;
            if (!Rand.Chance(0.25f)) return;
            Pawn m = marked;
            lastKnock = Now;
            PlayAt("OS_Tide_Underfoot_Knock", m.Position, Map, 0.45f);
            if (TideKit.CanHear(m))
            {
                TideKit.Sanity(m, -0.005f);
                TideKit.Thought(m, "OS_Tide_Underfoot_Knocking");
                if (RestUtility.Awake(m) && Rand.Chance(0.5f)) Messages.Message(m.LabelShortCap + " hears knocking from under the floor.", new LookTargets(m), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ------------------------------------------------------------------ the lunge
        void StartLunge()
        {
            Pawn m = marked;
            exposed = 0;
            if (!MarkHere()) return;
            state = Lunging;
            lungeAt = Now;
            lungeStep = 0;
            IntVec3 c = BesideIn(m);
            if (c.IsValid && !Body.Position.InHorDistOf(m.Position, 3.2f)) TideKit.Teleport(Body, c);       // its arms reach three tiles: it need not come right up
            TideKit.MakeHostile(Body);
            TideKit.Force(Body, TideKit.Wait(40));
            if (Body.rotationTracker != null) Body.rotationTracker.FaceCell(m.Position);
            TideKit.Play("OS_Tide_Underfoot_Lunge", Body);
            if (m.Position.ShouldSpawnMotesAt(Map)) FleckMaker.WaterSplash(m.DrawPos, Map, 3f, 6f);
            TideKit.Stun(m, 40, Body);
            Messages.Message("Something has seized " + m.LabelShort + " from under the water!", new LookTargets(Body), MessageTypeDefOf.ThreatSmall, false);
        }

        public override void Tick()
        {
            if (state != Lunging || Body.Downed) return;
            int t = Now - lungeAt;
            if (lungeStep == 0 && t >= 25) { lungeStep = 1; BiteAndDrag(); }
            else if (lungeStep == 1 && t >= 70) { lungeStep = 2; HoldOn(); }
            else if (t >= 380) EndLunge();
        }

        void BiteAndDrag()
        {
            Pawn m = marked;
            if (!MarkHere() || !m.Position.InHorDistOf(Body.Position, 4.2f)) return;
            m.TakeDamage(new DamageInfo(DamageDefOf.Bite, Rand.Range(8f, 12f), 0.15f, -1f, Body));
            TideKit.Play("OS_Tide_Underfoot_Chuckle", Body);
            if (m.Dead || !m.Spawned) return;
            IntVec3 under = FindDeep(m.Position);
            if (!under.IsValid) under = SwimCellNear(Map, m.Position, 12);
            if (under.IsValid) TideKit.Drag(m, under, Rand.RangeInclusive(2, 4), 150);
            IntVec3 hold = BesideIn(m);
            if (hold.IsValid) TideKit.Teleport(Body, hold);
            TideKit.Sanity(m, -0.02f);
            TideKit.Thought(m, "OS_Tide_Underfoot_Dragged");
            foreach (Pawn p in TideKit.Colonists(Map))
                if (p != m && p.Position.InHorDistOf(m.Position, 14f) && TideKit.CanSee(p) && RestUtility.Awake(p)) TideKit.Sanity(p, -0.005f);
        }

        // For a few seconds it holds on and can be fought (and bites again if the mark is still in reach).
        void HoldOn()
        {
            Pawn m = marked;
            if (MarkHere() && !m.Dead && Body.Position.AdjacentTo8WayOrInside(m.Position) && TideKit.ByWater(m.Position, Map, 1))
            {
                Job j = TideKit.Attack(m, 260);
                j.maxNumMeleeAttacks = 1;
                j.killIncappedTarget = false;
                TideKit.Force(Body, j);
            }
            else TideKit.Force(Body, TideKit.Wait(240));
        }

        void EndLunge()
        {
            state = Deep;
            stateUntil = Now + Mathf.RoundToInt(Rand.Range(4f, 8f) * Hour);
            lungeAt = -1;
            exposed = 0;
            TideKit.MakeNeutral(Body);
            deepSpot = FindDeep(Body.Position);
            if (deepSpot.IsValid) TideKit.Force(Body, TideKit.Goto(deepSpot, LocomotionUrgency.Jog, 2000));
        }

        // ------------------------------------------------------------------ being hurt, captured, studied
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            if (state == Lunging || Body.Dead || Body.Downed) return;
            if (!(dinfo.Instigator is Pawn)) return;
            // struck while it lurks: it goes deep at once and comes back later
            state = Deep;
            stateUntil = Now + Mathf.RoundToInt(Rand.Range(2f, 4f) * Hour);
            exposed = 0;
            deepSpot = FindDeep(Body.Position);
            if (deepSpot.IsValid) TideKit.Force(Body, TideKit.Goto(deepSpot, LocomotionUrgency.Sprint, 2000));
        }

        public override void OnSpawned(bool respawningAfterLoad)
        {
            if (respawningAfterLoad || !comp.arrived) return;
            // back from a holding platform: it is not mid-lunge any more
            if (state == Lunging) { state = Deep; stateUntil = Now; lungeAt = -1; }
            TideKit.MakeNeutral(Body);
        }

        public override void OnDespawned(Map map)
        {
            if (state == Lunging) { state = Deep; stateUntil = Now; lungeAt = -1; }
            exposed = 0;
        }

        // A researcher who studies it may teach it a new set of footsteps.
        public override void OnStudied(Pawn studier)
        {
            if (studier == null || studier.Dead || studier == marked) return;
            if (Rand.Chance(0.35f))
            {
                marked = studier;
                markLostAt = -1;
                TideKit.Thought(studier, "OS_Tide_Underfoot_Marked");
                Messages.Message("While " + studier.LabelShort + " studied it, Underfoot learned the sound of their footsteps.", new LookTargets(studier), MessageTypeDefOf.NegativeEvent, false);
            }
        }

        // ------------------------------------------------------------------ the parley rail
        public override string ServiceLabel { get { return "Walk the rail (become its mark)"; } }

        public override bool ReadyForService(out string reason)
        {
            reason = null;
            if (state == Lunging) { reason = "Underfoot is feeding. Wait until it lets go."; return false; }
            return true;
        }

        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            Pawn old = marked;
            marked = worker;
            markLostAt = -1;
            exposed = 0;
            state = Stalking;
            comp.Settle(24);
            TideKit.Play("OS_Tide_Underfoot_Chuckle", Body);
            TideKit.Thought(worker, "OS_Tide_Underfoot_Marked");
            TideKit.Sanity(worker, -0.015f);
            string msg = worker.LabelShort + " walked the rail. The knocking follows " + worker.LabelShort + " now";
            if (old != null && old != worker) msg += ", not " + old.LabelShort;
            Messages.Message(msg + ". A drafted keeper standing watch at the rail keeps it settled.", new LookTargets(worker), MessageTypeDefOf.NeutralEvent, false);
            return true;
        }

        // A keeper standing drafted at the rail is its mark, watching: it stays settled while they keep watch.
        void KeeperWatch()
        {
            ShoreStation st = comp.station;
            Pawn k = marked;
            if (st == null || !st.Spawned || st.Map != Map || !MarkHere() || !k.Drafted) return;
            if (!k.Position.InHorDistOf(st.Position, 10f)) return;
            int keep = Now + 6 * Hour;
            if (comp.quietUntil < keep) comp.quietUntil = keep;
        }

        // ------------------------------------------------------------------ inspect, mind, save
        public override string InspectExtra()
        {
            string s;
            if (marked != null && !marked.Dead) s = "It follows " + marked.LabelShort + "'s footsteps.";
            else s = "It is listening for footsteps.";
            if (state == Deep) s += " It has gone deep.";
            else if (state == Lunging) s += " It has hold of someone.";
            else if (inland && MarkHere()) s += " It waits at the nearest water.";
            return s;
        }

        public override string MindContext(Pawn about)
        {
            if (about == null || about != marked) return null;
            return "Something pale under the docks follows your footsteps along the shore. When you stop near the water you hear knocking from beneath the boards.";
        }

        public override void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving && marked != null && (marked.Discarded || marked.Dead)) marked = null;
            Scribe_References.Look(ref marked, "marked");
            Scribe_Values.Look(ref state, "state");
            Scribe_Values.Look(ref stateUntil, "stateUntil");
            Scribe_Values.Look(ref lungeAt, "lungeAt", -1);
            Scribe_Values.Look(ref lungeStep, "lungeStep");
            Scribe_Values.Look(ref exposed, "exposed");
            Scribe_Values.Look(ref goal, "goal", IntVec3.Invalid);
            Scribe_Values.Look(ref deepSpot, "deepSpot", IntVec3.Invalid);
            Scribe_Values.Look(ref lastKnockSpot, "lastKnockSpot", IntVec3.Invalid);
            Scribe_Values.Look(ref lastKnock, "lastKnock", -99999);
            Scribe_Values.Look(ref markLostAt, "markLostAt", -1);
            Scribe_Values.Look(ref inland, "inland");
        }

        // ------------------------------------------------------------------ private helpers
        // In water, or on a dock / bridge / raft laid over water.
        static bool OverWater(IntVec3 c, Map map)
        {
            if (!c.InBounds(map)) return false;
            TerrainGrid g = map.terrainGrid;
            TerrainDef t = g.TerrainAt(c);
            if (t != null && t.IsWater) return true;
            TerrainDef u = g.UnderTerrainAt(c);
            if (u != null && u.IsWater) return true;
            TerrainDef b = g.BaseTerrainAt(c);
            return b != null && b.IsWater;
        }

        // The walkable water cell nearest to `from` (searched outward).
        static IntVec3 SwimCellNear(Map map, IntVec3 from, int radius)
        {
            int n = GenRadial.NumCellsInRadius(Mathf.Min(radius, 56));
            for (int i = 0; i < n; i++)
            {
                IntVec3 c = from + GenRadial.RadialPattern[i];
                if (!c.InBounds(map) || !Bands.InSea(map, c)) continue;
                if (TideKit.IsWater(c, map) && c.Walkable(map)) return c;
            }
            return IntVec3.Invalid;
        }

        // A cell beside the pawn to come up in: water first, then the boards of a dock.
        IntVec3 BesideIn(Pawn m)
        {
            IntVec3 best = IntVec3.Invalid;
            foreach (IntVec3 d in GenAdj.AdjacentCells)
            {
                IntVec3 c = m.Position + d;
                if (!c.InBounds(Map) || !Bands.InSea(Map, c) || !c.Walkable(Map)) continue;
                Pawn there = c.GetFirstPawn(Map);
                if (there != null && there != Body) continue;
                if (TideKit.IsWater(c, Map)) return c;
                if (!best.IsValid && OverWater(c, Map)) best = c;
            }
            return best;
        }

        // Deeper water to hide in: a few cells off the land if there is any.
        IntVec3 FindDeep(IntVec3 from)
        {
            IntVec3 c = TideKit.Offshore(Map, from, 5, 30);
            if (c.IsValid && c.Walkable(Map)) return c;
            IntVec3 d = TideKit.NearestWater(Map, from, 30, true);
            if (d.IsValid && d.Walkable(Map)) return d;
            return SwimCellNear(Map, from, 20);
        }

        static void PlayAt(string def, IntVec3 c, Map map, float volume)
        {
            SoundDef d = DefDatabase<SoundDef>.GetNamedSilentFail(def);
            if (d == null || map == null) return;
            SoundInfo info = SoundInfo.InMap(new TargetInfo(c, map), MaintenanceType.None);
            info.volumeFactor = volume;
            d.PlayOneShot(info);
        }
    }
}
