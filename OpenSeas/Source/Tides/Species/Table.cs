// The Table (Advanced; offering platform: a meal). A wreath of hagfish feeding in strict order in the shallows, with
// a gap in the ring the width of a person. It does not move about: it sits at the shoreline (and slides under to
// another stretch of shore if it is wounded from a distance). Whenever a colonist EATS ALONE (nobody within six
// cells), they hear a place being laid; when the meal is done they get up and walk into the shallows and SIT in the
// gap. While seated they are slimed (slow), nibbled (bleeding cuts every few seconds) and lose sanity; colonists who
// can see them lose a little too. The seat breaks when the seated pawn is drafted, or when a drafted colonist stands
// next to them and pulls them out. Any corpse brought within reach is passed round the wreath and eaten; a person
// eaten there makes room for one more mouth (up to three seats). It is hostile only to whoever attacks it, and only
// within reach of its mouths. A meal laid on the offering platform settles it for a day (and ends the sitting).
using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas.Tides.Species
{
    public class Table : TideBehaviour
    {
        const float AloneRadius = 6f;
        const int MaxSeatTicks = 30000;         // half a day at the Table and the sitting ends on its own
        const int MaxMouths = 3;

        // saved state
        Pawn candidate; int candidateCount;     // a colonist seen eating alone (needs three looks in a row)
        Pawn pending; int pendingSince;         // heard the place laid; will go when the meal is done
        int mouths = 1;                         // how many seats the wreath has
        Thing eating; int eatUntil;             // a corpse being passed round
        Pawn grudge; int grudgeUntil; int nextLash;
        float rangedHurt; int lastRelocate = -999999;
        int seatedTotal, eaten;
        Dictionary<int, int> cooldown = new Dictionary<int, int>();   // pawn thingIDNumber -> tick it may be called again

        static JobDef sitDef;
        public static JobDef SitDef { get { if (sitDef == null) sitDef = DefDatabase<JobDef>.GetNamedSilentFail("OS_Tide_Table_Sit"); return sitDef; } }
        static HediffDef slime;
        static HediffDef Slime { get { if (slime == null) slime = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Table_Slime"); return slime; } }

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            // It always sits at the waterline: if it came up in open water, it slides to the nearest shoreline.
            Map map = Map;
            if (!Shoreline(Body.Position, map))
            {
                IntVec3 to = FindShoreSpot(Body.Position, 0, 30);
                if (to.IsValid && TideKit.Teleport(Body, to)) comp.home = to;
            }
        }

        public override string ArrivalLetterText()
        {
            return "In the shallows a ring of hagfish has knotted itself into a wreath, heads inward, feeding in strict turn on nothing at all. Each one waits for its neighbour to finish before it begins.\n\n"
                + "There is a gap in the ring about the width of a person.\n\n"
                + "Nobody has said so aloud, but the colonists have started to take their meals together.";
        }
        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatSmall; }

        // ------------------------------------------------------------------ the mind
        public override void TickInterval()
        {
            if (!Body.Spawned) return;
            int now = Now;
            // Out of the water (an escape from a holding platform, a dev spawn): it is gone the next moment, and a wet
            // trail leads down to the shore.
            if (!TideKit.IsWater(Body.Position, Map) && now - lastRelocate > 600)
            {
                lastRelocate = now;
                IntVec3 back = FindShoreSpot(comp.home.IsValid ? comp.home : Body.Position, 0, 50);
                if (!back.IsValid) back = FindShoreSpot(Body.Position, 0, 50);
                if (back.IsValid) { ReleaseAll(null); eating = null; TideKit.Teleport(Body, back); }
            }
            if (comp.Quiet)
            {
                candidate = null; pending = null;
                ReleaseAll(null);
            }
            else
            {
                ScanLoneEaters(now);
                if (pending != null) TryCallPending(now);
            }
            TickSeated(now);
            TickEating(now);
            TickGrudge(now);
        }

        void ScanLoneEaters(int now)
        {
            if (pending != null || SitDef == null) return;
            if (Seated().Count >= mouths) { candidate = null; return; }
            Map map = Map;
            Pawn found = null;
            foreach (Pawn p in TideKit.Colonists(map))
            {
                if (p.CurJobDef != JobDefOf.Ingest || p.pather == null || p.pather.MovingNow) continue;
                if (p.Drafted || p.InMentalState || p.Downed || OnCooldown(p, now)) continue;
                if (!Alone(p, map)) continue;
                if (!p.CanReach(Body, PathEndMode.Touch, Danger.Deadly)) continue;
                found = p;
                break;
            }
            if (found == null) { candidate = null; candidateCount = 0; return; }
            if (found == candidate) candidateCount++;
            else { candidate = found; candidateCount = 1; }
            if (candidateCount < 3) return;
            // Three seconds of eating alone: the place is laid.
            pending = found; pendingSince = now; candidate = null; candidateCount = 0;
            TideKit.Play("OS_Tide_Table_SeatCall", found);
            TideKit.Say(found, "(a chair is drawn back somewhere)", false, TideKit.Voice);
            TideKit.Sanity(found, -0.03f);
            TideKit.Thought(found, "OS_Tide_Table_EmptyPlace");
            Messages.Message(found.LabelShortCap + " is eating alone. Somewhere by the water, a place is being laid.", new LookTargets(found), MessageTypeDefOf.NegativeEvent, false);
        }

        static bool Alone(Pawn p, Map map)
        {
            foreach (Pawn o in map.mapPawns.AllPawnsSpawned)
            {
                if (o == p || o.Dead || o.RaceProps == null || !o.RaceProps.Humanlike) continue;
                if (o.Position.InHorDistOf(p.Position, AloneRadius)) return false;
            }
            return true;
        }

        void TryCallPending(int now)
        {
            Pawn p = pending;
            if (!TideKit.OnMap(p, Map) || p.Downed || p.Drafted || p.InMentalState || now - pendingSince > 5000) { pending = null; return; }
            if (p.CurJobDef == JobDefOf.Ingest) return;                 // let them finish
            if (p.CurJobDef == SitDef) { pending = null; return; }
            pending = null;
            IntVec3 seat = FindSeat(p);
            if (!seat.IsValid) return;
            Job j = JobMaker.MakeJob(SitDef, Body, seat);
            j.locomotionUrgency = LocomotionUrgency.Walk;
            TideKit.Force(p, j);
            if (p.CurJobDef != SitDef) return;
            cooldown[p.thingIDNumber] = now + 7500;
            Messages.Message(p.LabelShortCap + " has put down the plate and is walking into the shallows. There is room for one more at the Table.", new LookTargets(p), MessageTypeDefOf.ThreatSmall, false);
        }

        // A free cell beside the wreath (water first), reachable by the guest.
        IntVec3 FindSeat(Pawn guest)
        {
            Map map = Map;
            List<Pawn> seated = Seated();
            IntVec3 best = IntVec3.Invalid; float bd = float.MaxValue;
            // The seats are the gaps in the wreath; only if none of them can be sat in, a place beside it.
            if (comp.Big != null)
            {
                for (int g = 0; g < Mathf.Clamp(mouths, 1, MaxMouths); g++)
                {
                    IntVec3 c = Body.Position + GapCells[g];
                    if (!c.InBounds(map) || !Bands.InSea(map, c) || !c.Walkable(map)) continue;
                    bool taken = false;
                    foreach (Pawn s in seated) if (s.CurJob != null && s.CurJob.targetB.Cell == c) { taken = true; break; }
                    if (taken || !guest.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) continue;
                    float score = (c - guest.Position).LengthHorizontalSquared;
                    if (score < bd) { bd = score; best = c; }
                }
                if (best.IsValid) return best;
            }
            foreach (IntVec3 d in GenAdj.AdjacentCells)
            {
                IntVec3 c = Body.Position + d;
                if (!c.InBounds(map) || !Bands.InSea(map, c) || !c.Walkable(map)) continue;
                bool taken = false;
                foreach (Pawn s in seated) if (s.CurJob != null && s.CurJob.targetB.Cell == c) { taken = true; break; }
                if (taken || !guest.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) continue;
                float score = (c - guest.Position).LengthHorizontalSquared + (TideKit.IsWater(c, map) ? 0f : 400f);
                if (score < bd) { bd = score; best = c; }
            }
            return best;
        }

        // Everyone walking to, or sitting at, this Table.
        List<Pawn> Seated()
        {
            var list = new List<Pawn>();
            if (!Body.Spawned || SitDef == null) return list;
            foreach (Pawn p in Map.mapPawns.AllPawnsSpawned)
                if (p.CurJob != null && p.CurJob.def == SitDef && p.CurJob.targetA.Thing == Body) list.Add(p);
            return list;
        }

        static bool AtSeat(Pawn p, Pawn table)
        {
            TableSeat d = p.jobs == null ? null : p.jobs.curDriver as TableSeat;
            return d != null && d.Reached && p.Position.InHorDistOf(table.Position, 3.3f);
        }

        void TickSeated(int now)
        {
            Map map = Map;
            foreach (Pawn p in Seated())
            {
                if (!AtSeat(p, Body)) continue;
                // A drafted colonist beside the guest pulls them out of the ring.
                Pawn rescuer = null;
                foreach (Pawn q in map.mapPawns.FreeColonistsSpawned)
                    if (q != p && q.Drafted && !q.Downed && q.Position.AdjacentTo8WayOrInside(p.Position)) { rescuer = q; break; }
                if (rescuer != null) { Release(p, rescuer); continue; }
                TableSeat seatJob = (TableSeat)p.jobs.curDriver;
                if (seatJob.SatAt > 0 && now - seatJob.SatAt > MaxSeatTicks) { Release(p, null); continue; }
                if (Slime != null) HealthUtility.AdjustSeverity(p, Slime, 0.025f);
                TideKit.Sanity(p, -0.003f);
                if (Rand.Chance(0.3f)) Nibble(p);
                // Whoever can see someone sitting at the Table feels it.
                if (Rand.Chance(0.1f))
                    foreach (Pawn w in TideKit.Colonists(map))
                        if (w != p && TideKit.CanSee(w) && w.Position.InHorDistOf(p.Position, 14f) && GenSight.LineOfSight(w.Position, p.Position, map)) TideKit.Sanity(w, -0.004f);
            }
        }

        void Nibble(Pawn p)
        {
            TideKit.Hurt(p, Rand.Range(2f, 4.5f), null, DamageDefOf.Cut);
            TideKit.Play("OS_Tide_Table_Squelch", p);
            ThingDef filth = DefDatabase<ThingDef>.GetNamedSilentFail("Filth_Slime");
            if (filth != null && p.Spawned && Rand.Chance(0.3f)) FilthMaker.TryMakeFilth(p.Position, p.Map, filth, 1, FilthSourceFlags.None, true);
            Heal(1.5f);
        }

        void Release(Pawn p, Pawn rescuer)
        {
            if (p.CurJob != null && p.CurJob.def == SitDef) p.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);
            if (rescuer != null && p.Spawned)
            {
                TideKit.Drag(p, rescuer.Position, 1, 30);
                TideKit.Play("OS_Tide_Table_Squelch", p);
                Messages.Message(rescuer.LabelShortCap + " drags " + p.LabelShort + " out of the ring. The gap closes behind them, unhurried.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        void ReleaseAll(string why)
        {
            foreach (Pawn p in Seated()) Release(p, null);
            if (why != null) Messages.Message(why, Body, MessageTypeDefOf.NeutralEvent, false);
        }

        // Called by the seat job when a guest leaves the Table for any reason.
        public void Notify_Left(Pawn p, bool sat)
        {
            if (p == null) return;
            cooldown[p.thingIDNumber] = Now + (sat ? 60000 : 7500);
            if (sat) { seatedTotal++; TideKit.Thought(p, "OS_Tide_Table_Sat"); }
        }

        bool OnCooldown(Pawn p, int now)
        {
            int until;
            return cooldown.TryGetValue(p.thingIDNumber, out until) && now < until;
        }

        // ------------------------------------------------------------------ corpses brought within reach
        void TickEating(int now)
        {
            Map map = Map;
            if (eating != null && (eating.Destroyed || !eating.Spawned || eating.Map != map || !eating.Position.InHorDistOf(Body.Position, comp.Big != null ? 4.2f : 3f))) eating = null;
            if (eating == null)
            {
                foreach (Thing t in GenRadial.RadialDistinctThingsAround(Body.Position, map, comp.Big != null ? 3.9f : 2.9f, true))
                {
                    Corpse c = t as Corpse;
                    if (c == null || !c.Spawned) continue;
                    eating = c;
                    eatUntil = now + (c.InnerPawn != null && c.InnerPawn.RaceProps.Humanlike ? 900 : 600);
                    TideKit.Play("OS_Tide_Table_Eat", Body);
                    break;
                }
                return;
            }
            if (Rand.Chance(0.35f)) TideKit.Play("OS_Tide_Table_Eat", eating);
            if (eating.Position.ShouldSpawnMotesAt(map) && TideKit.IsWater(eating.Position, map)) FleckMaker.WaterSplash(eating.DrawPos, map, 1.2f, 1.5f);
            if (now < eatUntil) return;
            Corpse corpse = eating as Corpse;
            Pawn inner = corpse != null ? corpse.InnerPawn : null;
            bool person = inner != null && inner.RaceProps != null && inner.RaceProps.Humanlike;
            TideKit.PullUnder(eating, "The body was brought too close to the Table. It was passed round the wreath, mouth to mouth, in strict order, until there was nothing left to pass.");
            eating = null;
            eaten++;
            Heal(30f);
            if (person && mouths < MaxMouths)
            {
                mouths++;
                Messages.Message("The wreath in the shallows has grown. There is room for " + mouths + " at the Table now.", Body, MessageTypeDefOf.ThreatSmall, false);
                foreach (Pawn w in TideKit.Colonists(map)) if (TideKit.CanHear(w) && w.Position.InHorDistOf(Body.Position, 40f)) TideKit.Sanity(w, -0.02f);
            }
        }

        void Heal(float amount)
        {
            if (Body.health == null) return;
            foreach (Hediff h in Body.health.hediffSet.hediffs.ToList())
            {
                Hediff_Injury inj = h as Hediff_Injury;
                if (inj == null) continue;
                float take = Mathf.Min(amount, inj.Severity);
                inj.Heal(take);
                amount -= take;
                if (amount <= 0f) break;
            }
        }

        // ------------------------------------------------------------------ being attacked
        void TickGrudge(int now)
        {
            if (grudge == null) return;
            if (!TideKit.OnMap(grudge, Map) || grudge.Downed || now > grudgeUntil) { grudge = null; return; }
            if (now < nextLash || comp.BodyDistance(grudge.Position) > 1.7f) return;
            nextLash = now + 150;
            Body.rotationTracker.FaceCell(grudge.Position);
            TideKit.Hurt(grudge, Rand.Range(9f, 14f), Body, DamageDefOf.Bite);
            if (Slime != null && TideKit.Alive(grudge) && grudge.RaceProps.IsFlesh) HealthUtility.AdjustSeverity(grudge, Slime, 0.2f);
            TideKit.Play("OS_Tide_Table_Squelch", Body);
        }

        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            Pawn by = dinfo.Instigator as Pawn;
            if (by == null || by == Body || TideIntegration.IsTide(by) || Body.Dead) return;
            int now = Now;
            grudge = by;
            grudgeUntil = now + 5000;
            if (comp.BodyDistance(by.Position) <= 1.7f) { if (nextLash > now + 30) nextLash = now + 30; return; }
            // Wounded from where its mouths cannot reach: it slides under and lays its place somewhere else.
            rangedHurt += amount;
            if (!Body.Downed && rangedHurt > 25f && now - lastRelocate > 2500) Relocate(by);
        }

        void Relocate(Pawn from)
        {
            Map map = Map;
            IntVec3 to = FindShoreSpot(comp.home.IsValid ? comp.home : Body.Position, 15, 45);
            if (!to.IsValid) return;
            ReleaseAll(null);
            eating = null;
            if (!TideKit.Teleport(Body, to)) return;
            lastRelocate = Now; rangedHurt = 0f;
            TideKit.Play("OS_Tide_Table_Call", Body);
            Messages.Message("The Table slides under. Further along the shore, a place is being laid again.", Body, MessageTypeDefOf.NeutralEvent, false);
        }

        // A water cell at the shoreline, between minDist and maxDist from `from`, free and walkable.
        IntVec3 FindShoreSpot(IntVec3 from, int minDist, int maxDist)
        {
            Map map = Map;
            IntVec3 me = Body.Position;
            IntVec3 c;
            if (CellFinder.TryFindRandomCellNear(from, map, maxDist, x => Bands.InSea(map, x) && TideKit.IsWater(x, map) && x.Walkable(map) && Shoreline(x, map)
                && (minDist <= 0 || !x.InHorDistOf(me, minDist)) && x.GetFirstPawn(map) == null, out c)) return c;
            return IntVec3.Invalid;
        }

        static bool Shoreline(IntVec3 c, Map map)
        {
            if (!TideKit.IsWater(c, map)) return false;
            foreach (IntVec3 d in GenAdj.AdjacentCells)
            {
                IntVec3 n = c + d;
                if (n.InBounds(map) && !TideKit.IsWater(n, map) && n.Standable(map)) return true;
            }
            return false;
        }

        public override void OnDowned() { ReleaseAll(null); pending = null; candidate = null; grudge = null; eating = null; }
        public override void OnKilled(Map map, DamageInfo? dinfo) { pending = null; candidate = null; }
        public override void OnDespawned(Map map) { pending = null; candidate = null; eating = null; }

        public override void OnStudied(Pawn studier)
        {
            if (studier == null) return;
            // The studier is counted as a guest: the next lone meal is theirs.
            cooldown.Remove(studier.thingIDNumber);
            TideKit.Sanity(studier, -0.01f);
        }

        // ------------------------------------------------------------------ the offering platform: a meal
        public override string ServiceLabel { get { return "Lay a meal for the Table"; } }
        public override bool Pay(ShoreStation at, int reply)
        {
            return TideKit.TakeNear(at, t => t.def.IsIngestible && t.def.ingestible != null && t.def.ingestible.IsMeal, 1, "meal");
        }
        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            comp.Settle(24);
            pending = null; candidate = null;
            ReleaseAll(Seated().Count > 0 ? "The sitting is over. The guests are allowed to leave." : null);
            TideKit.Play("OS_Tide_Table_Eat", Body);
            return true;
        }

        public override string InspectExtra()
        {
            if (!Body.Spawned) return null;
            List<Pawn> seated = Seated();
            string s = "Places at the Table: " + mouths + ".";
            if (seated.Count > 0) s += " Seated: " + string.Join(", ", seated.Select(p => p.LabelShort).ToArray()) + ".";
            else if (pending != null) s += " A place is laid for " + pending.LabelShort + ".";
            if (eating != null) s += " Feeding.";
            return s;
        }

        public override string MindContext(Pawn about)
        {
            if (about == null || !Body.Spawned || about.Map != Map) return null;
            if (about.CurJob != null && about.CurJob.def == SitDef && about.CurJob.targetA.Thing == Body)
                return "You are sitting in the shallows at the Table, among the feeding hagfish. You do not remember deciding to come.";
            return "A wreath of hagfish feeds in the shallows (the Table). When someone eats alone, they hear a place being laid for them.";
        }

        // The wreath shows as many gaps as it has seats (BigBody.cs).
        public override void BigPose(BigPose pose) { pose.variant = Mathf.Clamp(mouths, 1, MaxMouths) - 1; }

        // Where the gaps in the wreath are: south, north-east, north-west of its own cell (as BigPaint.TableGaps).
        static readonly IntVec3[] GapCells = { new IntVec3(0, 0, -2), new IntVec3(2, 0, 1), new IntVec3(-2, 0, 1) };

        public override void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving)
            {
                if (candidate != null && (candidate.Destroyed || candidate.Dead)) candidate = null;
                if (pending != null && (pending.Destroyed || pending.Dead)) pending = null;
                if (grudge != null && (grudge.Destroyed || grudge.Dead)) grudge = null;
                if (eating != null && eating.Destroyed) eating = null;
            }
            Scribe_References.Look(ref candidate, "candidate");
            Scribe_Values.Look(ref candidateCount, "candidateCount");
            Scribe_References.Look(ref pending, "pending");
            Scribe_Values.Look(ref pendingSince, "pendingSince");
            Scribe_Values.Look(ref mouths, "mouths", 1);
            Scribe_References.Look(ref eating, "eating");
            Scribe_Values.Look(ref eatUntil, "eatUntil");
            Scribe_References.Look(ref grudge, "grudge");
            Scribe_Values.Look(ref grudgeUntil, "grudgeUntil");
            Scribe_Values.Look(ref nextLash, "nextLash");
            Scribe_Values.Look(ref rangedHurt, "rangedHurt");
            Scribe_Values.Look(ref lastRelocate, "lastRelocate", -999999);
            Scribe_Values.Look(ref seatedTotal, "seatedTotal");
            Scribe_Values.Look(ref eaten, "eaten");
            Scribe_Collections.Look(ref cooldown, "cooldown", LookMode.Value, LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && cooldown == null) cooldown = new Dictionary<int, int>();
        }
    }

    // The guest's job: walk to the gap in the ring and sit there until the sitting ends (drafted, pulled out, the
    // Table settled, downed or killed, or half a day has passed).
    public class TableSeat : JobDriver
    {
        bool reached;
        int satAt;
        public bool Reached { get { return reached; } }
        public int SatAt { get { return satAt; } }

        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOn(delegate
            {
                Pawn t = job.targetA.Thing as Pawn;
                if (t == null || t.Dead || t.Downed || pawn.Drafted || pawn.Downed) return true;
                TideEntity c = t.TryGetComp<TideEntity>();
                return c == null || c.Quiet;
            });
            AddFinishAction(delegate(JobCondition cond)
            {
                Pawn t = job.targetA.Thing as Pawn;
                TideEntity c = t == null ? null : t.TryGetComp<TideEntity>();
                Table table = c == null ? null : c.Behaviour as Table;
                if (table != null) table.Notify_Left(pawn, reached);
                else if (reached) TideKit.Thought(pawn, "OS_Tide_Table_Sat");
            });
            Toil walk = Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
            yield return walk;
            Toil sit = ToilMaker.MakeToil("TableSit");
            sit.initAction = delegate
            {
                reached = true;
                satAt = Find.TickManager.TicksGame;
                if (pawn.pather != null) pawn.pather.StopDead();
                pawn.rotationTracker.FaceTarget(job.targetA);
                TideKit.Play("OS_Tide_Table_Squelch", pawn);
            };
            sit.tickIntervalAction = delegate(int delta) { pawn.rotationTracker.FaceTarget(job.targetA); };
            sit.handlingFacing = true;
            sit.defaultCompleteMode = ToilCompleteMode.Never;
            yield return sit;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref reached, "tableReached");
            Scribe_Values.Look(ref satAt, "tableSatAt");
        }
    }
}
