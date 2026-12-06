// Shipmates (Basic; cold cradle). Wet rope and pale roots in an old coat that remembers where the cargo was stored.
// By day it keeps far out on the water. Between 19h and 6h it comes ashore, walks to the colony's storage, picks up
// a stack (the most valuable thing it can carry that is near the sea) and carries it back out until the water is deep
// enough, where the stack is "taken below". It runs (still carrying) from drafted colonists within 8 cells. Cornered
// in melee it drops the stack and lashes out with its rope arm (stuns). Each night it remembers more of the crew:
// a second body comes up after the third night, a third after the fifth. At dawn the colony notices what is missing.
// A powered cold cradle settles the whole crew for two days.
//
// It stays the size of a person, and moves like one (Life.cs, <life> in its def): a quick rolling walk, rings round it
// in the shallows, bent under whatever it carries, shaking when cornered. And it DRAGS ITS ROPE: a fathom of wet rope
// trails after it along the way it came (drawn here; the trail is not saved). The rope matters when it runs: a
// drafted colonist who chases it from straight behind and steps on the rope is tripped (staggered for a second), at
// most once every seven seconds. Head it off instead of following it.
using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas.Tides.Species
{
    public enum ShipmatesState { Hiding, Seeking, Hauling, Fleeing, Cornered }

    public class Shipmates : TideBehaviour
    {
        const string P = "OS_Tide_Shipmates_";
        public ShipmatesState state = ShipmatesState.Hiding;
        int stateSince;
        public Thing target;                         // the stack it is going for
        IntVec3 waterTarget = IntVec3.Invalid;
        public int nights;                           // nights ashore so far (the crew grows with them)
        public int lastNightStart = -9999999;
        int corneredUntil, lastDawn = -9999999, lastDrip;
        Pawn attacker;
        public List<string> taken = new List<string>();   // what this body took since the last dawn
        readonly HashSet<int> sawIt = new HashSet<int>();  // per trip, not saved

        float HourOfDay { get { return GenLocalDate.HourFloat(Map); } }
        bool Night { get { float h = HourOfDay; return h >= 19f || h < 6f; } }

        // ------------------------------------------------------------------ the rope it drags (not saved)
        const string RopeTex = "OpenSeas/Tides/Spread/Rope";
        const float RopeLen = 1.7f, TrailStep = 0.15f;
        readonly List<Vector3> trail = new List<Vector3>();    // where it has just been, newest first
        TideRibbon rope;
        int nextTrip;

        public override void Tick()
        {
            if (!Body.Spawned) { trail.Clear(); return; }
            Vector3 at = Body.DrawPos; at.y = 0f;
            if (trail.Count == 0 || (trail[0] - at).sqrMagnitude > 9f) { trail.Clear(); trail.Add(at); return; }      // new here, or carried somewhere at once
            if ((trail[0] - at).sqrMagnitude >= TrailStep * TrailStep)
            {
                trail.Insert(0, at);
                if (trail.Count > 14) trail.RemoveAt(trail.Count - 1);
            }
            if (Now >= nextTrip && Now % 10 == 0 && (state == ShipmatesState.Fleeing || state == ShipmatesState.Hauling) && trail.Count >= 6) Trip();
        }

        // Whoever runs after it along its own track steps on the rope.
        void Trip()
        {
            Map map = Map;
            if (TideKit.IsWater(Body.Position, map)) return;
            foreach (Pawn p in TideKit.Colonists(map))
            {
                if (!p.Drafted || p.Downed || !p.Position.InHorDistOf(Body.Position, 2.6f) || p.Position == Body.Position) continue;
                if (p.pather == null || !p.pather.Moving) continue;
                bool on = false;
                for (int i = 4; i < trail.Count && !on; i++) on = trail[i].ToIntVec3() == p.Position;
                if (!on) continue;
                nextTrip = Now + 420;
                TideKit.Stun(p, 60, Body);
                TideKit.Play(P + "Lash", p);
                Messages.Message(p.LabelShortCap + " trod on the rope the Shipmates drag behind them, and went down.", new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
                return;
            }
        }

        public override void DrawExtra()
        {
            if (!Body.Spawned || trail.Count == 0) return;
            Map map = Map;
            if (TideKit.IsWater(Body.Position, map) && TideKit.DistanceToLand(map, Body.Position) >= 3) return;      // out deep: it is all under
            if (rope == null) rope = new TideRibbon(10);
            Vector3 at = TideLife.DrawPos(comp); at.y = 0f; at.z -= 0.3f;                                             // from the hem of its coat
            int n = rope.Samples;
            float step = RopeLen / (n - 1);
            // laid along the way it came; what is left over when it has not walked that far lies slack beside it
            Vector3 p = at, dirLeft = new Vector3(0.45f, 0f, -0.9f);
            int seg = 0;
            rope.pts[0] = at; rope.half[0] = 0.075f;
            for (int i = 1; i < n; i++)
            {
                float left = step;
                while (left > 0f)
                {
                    if (seg >= trail.Count) { p += dirLeft * (left * 0.35f); left = 0f; break; }
                    Vector3 to = trail[seg]; to.z -= 0.3f;
                    float d = (to - p).magnitude;
                    if (d <= left) { p = to; left -= d; seg++; }
                    else { p += (to - p) * (left / d); left = 0f; }
                }
                float f = i / (float)(n - 1);
                rope.pts[i] = p + new Vector3(0.05f * Mathf.Sin(f * 9f + Body.thingIDNumber), 0f, 0f) * f;
                rope.half[i] = 0.075f - 0.025f * f;
            }
            rope.Draw(TideDraw.Mat(RopeTex, 1f), AltitudeLayer.LowPlant.AltitudeFor() + 0.002f);
        }

        public override void LifePose(LifePose pose)
        {
            if (state == ShipmatesState.Cornered) pose.shake = 0.02f;
            else if (Carried != null) pose.sink = 0.05f;                    // bent under what it carries
        }

        // every step of a theft goes to the log (so a night that comes to nothing says why)
        void Note(string s) { if (Prefs.DevMode && DebugSettings.godMode) Log.Message("[Open Seas] Shipmates #" + Body.thingIDNumber + " (" + state + ", " + HourOfDay.ToString("0.0") + "h): " + s); }
        void SetState(ShipmatesState s) { state = s; stateSince = Now; }
        int InState { get { return Now - stateSince; } }
        Thing Carried { get { return Body.carryTracker == null ? null : Body.carryTracker.CarriedThing; } }
        bool Hurt { get { return Body.health != null && Body.health.summaryHealth.SummaryHealthPercent < 0.45f; } }

        // The crew: every body of this arrival that is on the map. The oldest standing one keeps the count.
        List<Pawn> Crew { get { return TideKit.Group(Map, comp.groupId); } }
        bool IsLeader
        {
            get
            {
                foreach (Pawn p in Crew) if (!p.Downed && p != Body && p.thingIDNumber < Body.thingIDNumber) return false;
                return true;
            }
        }
        static Shipmates Of(Pawn p)
        {
            TideEntity c = p == null ? null : p.TryGetComp<TideEntity>();
            return c == null ? null : c.Behaviour as Shipmates;
        }

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            SetState(ShipmatesState.Hiding);
            TideKit.Play(P + "Call", Body);
        }

        public override string ArrivalLetterText()
        {
            if (nights > 0) return null;    // a later shipmate: the leader sends the message
            return "Someone in an old oilskin coat waded out of the surf, looked up at the colony for a while, and walked back into the sea.\n\n"
                + "There was no one in the coat. Rope, and pale roots, and water running out of the sleeves. "
                + "It hummed something on the way down, three notes of a song that sailors used to sing while loading a hold.\n\n"
                + "It moved like it knew where everything was kept.";
        }

        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatSmall; }

        public override void OnSpawned(bool respawningAfterLoad)
        {
            if (!respawningAfterLoad && comp.arrived) { target = null; attacker = null; waterTarget = IntVec3.Invalid; SetState(ShipmatesState.Fleeing); }
        }

        // ------------------------------------------------------------------ the mind
        public override void TickInterval()
        {
            if (!Body.Spawned) return;
            Map map = Map;
            if (target != null && target.Destroyed) target = null;
            if (attacker != null && attacker.Destroyed) attacker = null;
            // hostile only while cornered: downed mid-fight (OnDowned -> Hiding) it would otherwise get up still in
            // the Entities faction and stay a turret target for good
            if (state != ShipmatesState.Cornered && TideKit.Hostile(Body)) TideKit.MakeNeutral(Body);
            bool ashore = !TideKit.IsWater(Body.Position, map);

            if (IsLeader) LeaderTick(map);

            // anything it carries goes to the sea, whatever else happens
            Thing carried = Carried;
            if (carried != null && state != ShipmatesState.Hauling && state != ShipmatesState.Fleeing) SetState(ShipmatesState.Hauling);
            if (carried != null && ashore) Witnesses(map, carried);
            if (ashore && Now - lastDrip > 180 && Rand.Chance(0.5f))
            {
                lastDrip = Now;
                ThingDef water = DefDatabase<ThingDef>.GetNamedSilentFail("Filth_Water");
                if (water != null) FilthMaker.TryMakeFilth(Body.Position, map, water, 1, FilthSourceFlags.None, true);
            }

            // drafted colonists close by: run for the water, still carrying
            if (state != ShipmatesState.Cornered && state != ShipmatesState.Fleeing && (ashore || !Deep(map, Body.Position)) && Threatened(map))
            {
                SetState(ShipmatesState.Fleeing);
                TideKit.Force(Body, carried != null ? MakeHaul(LocomotionUrgency.Sprint) : GotoOrWait(WaterFrom(map), LocomotionUrgency.Sprint));
                return;
            }

            switch (state)
            {
                case ShipmatesState.Hiding:
                    if (Night && !comp.Quiet && !Hurt && TideKit.Colonists(map).Count > 0 && Now - stateSince > 300)
                    {
                        target = PickTarget(map);
                        if (target != null) { sawIt.Clear(); SetState(ShipmatesState.Seeking); TideKit.Force(Body, GotoTarget()); Note("going ashore for " + target.LabelCap + " at " + target.Position + " (it is at " + Body.Position + ")"); }
                        else { stateSince = Now + Hour; Note("found nothing in storage it can reach and carry; looking again in an hour"); }
                    }
                    break;
                case ShipmatesState.Seeking:
                    if (!Night || comp.Quiet || Hurt || !ValidTarget(map, target))
                    {
                        Note("gave up going for it: " + (!Night ? "daybreak" : comp.Quiet ? "quieted" : Hurt ? "hurt" : "the stack is gone or no longer in storage"));
                        target = null; SetState(ShipmatesState.Hiding); break;
                    }
                    if (Body.Position.DistanceTo(target.Position) <= 1.5f) PickUp(map);
                    else if (InState > Hour * 3) { Note("could not get to " + target.LabelCap + " in three hours (stuck at " + Body.Position + ")"); target = null; SetState(ShipmatesState.Hiding); }
                    break;
                case ShipmatesState.Hauling:
                    if (carried == null) { SetState(ShipmatesState.Hiding); break; }
                    if (AtDropPoint(map) || InState > Hour * 4) TakeBelow(map, carried);
                    break;
                case ShipmatesState.Fleeing:
                    if (!ashore && (Deep(map, Body.Position) || !Threatened(map)) || InState > Hour)
                    {
                        if (carried != null) SetState(ShipmatesState.Hauling);
                        else SetState(ShipmatesState.Hiding);
                    }
                    break;
                case ShipmatesState.Cornered:
                    if (Now > corneredUntil || attacker == null || attacker.Dead || attacker.Downed || !attacker.Spawned || Hurt)
                    {
                        attacker = null;
                        TideKit.MakeNeutral(Body);
                        SetState(ShipmatesState.Fleeing);
                        TideKit.Force(Body, GotoOrWait(WaterFrom(map), LocomotionUrgency.Sprint));
                    }
                    break;
            }
        }

        // The night count, new shipmates, and the dawn reckoning: only one body of the crew does these.
        void LeaderTick(Map map)
        {
            if (Night && Now - lastNightStart > Day / 2)
            {
                lastNightStart = Now;
                nights++;
                int want = nights >= 5 ? 3 : nights >= 3 ? 2 : 1;
                List<Pawn> crew = Crew;
                foreach (Pawn p in crew) { Shipmates s = Of(p); if (s != null && s != this) { s.nights = nights; s.lastNightStart = lastNightStart; } }
                if (crew.Count < want && !comp.Quiet) BringAnother(map);
            }
            float h = HourOfDay;
            if (h >= 6f && h < 10f && Now - lastDawn > Day / 2)
            {
                lastDawn = Now;
                var all = new List<string>();
                foreach (Pawn p in Crew) { Shipmates s = Of(p); if (s != null) { all.AddRange(s.taken); s.taken.Clear(); } }
                if (all.Count > 0)
                {
                    string list = all.Count <= 4 ? string.Join(", ", all.ToArray()) : string.Join(", ", all.Take(4).ToArray()) + " and " + (all.Count - 4) + " more";
                    Messages.Message("Things are missing from the stores this morning: " + list + ". There are wet footprints leading down to the water.", new LookTargets(Body), MessageTypeDefOf.NegativeEvent, false);
                    foreach (Pawn p in TideKit.Colonists(map))
                    {
                        TideKit.Sanity(p, -0.004f * Mathf.Min(3, all.Count));
                        TideKit.Thought(p, P + "Missing");
                    }
                }
            }
        }

        void BringAnother(Map map)
        {
            PawnKindDef kind = Body.kindDef;
            IntVec3 near = TideKit.Offshore(map, Body.Position, 4, 30);
            if (!near.IsValid) near = TideKit.IsWater(Body.Position, map) ? Body.Position : TideKit.NearestWater(map, Body.Position, 40);
            if (!near.IsValid) near = Body.Position;
            Pawn p = TideKit.SpawnBody(kind, map, near, comp.groupId, Body.Faction);
            Shipmates s = Of(p);
            if (s != null) { s.nights = nights; s.lastNightStart = lastNightStart; s.lastDawn = lastDawn; }
            if (p != null)
            {
                TideKit.Play(P + "Call", p);
                int count = Crew.Count;
                string text = count >= 3
                    ? "A third coat came up out of the water tonight and fell into step with the other two. They walk like men who have loaded a hundred holds together.\n\nThe old manifest had three names on it."
                    : "A second coat came up out of the water tonight, and walked beside the first as if they had served together for years.\n\nThe Shipmates remember more of the crew every night they come ashore.";
                Find.LetterStack.ReceiveLetter("Another shipmate", text, LetterDefOf.ThreatSmall, new LookTargets(p));
            }
        }

        // Drafted colonists within 8 cells.
        bool Threatened(Map map)
        {
            foreach (Pawn p in TideKit.Colonists(map))
                if (p.Drafted && !p.Downed && p.Position.InHorDistOf(Body.Position, 8f)) return true;
            return false;
        }

        // Colonists who see it carrying their things away.
        void Witnesses(Map map, Thing carried)
        {
            foreach (Pawn p in TideKit.Colonists(map))
            {
                if (p.Downed || !TideKit.CanSee(p) || !p.Position.InHorDistOf(Body.Position, 15f) || sawIt.Contains(p.thingIDNumber)) continue;
                if (!GenSight.LineOfSight(p.Position, Body.Position, map)) continue;
                sawIt.Add(p.thingIDNumber);
                TideKit.Sanity(p, -0.012f);
                TideKit.Thought(p, P + "SawCarrying");
            }
        }

        // ------------------------------------------------------------------ the cargo
        bool ValidTarget(Map map, Thing t)
        {
            if (t == null || t.Destroyed || !t.Spawned || t.Map != map || !Bands.InSea(map, t.Position)) return false;
            if (t.IsForbidden(Faction.OfPlayer) || !StoreUtility.IsInAnyStorage(t)) return false;
            if (t is Pawn || t is Corpse || !t.def.EverHaulable) return false;
            return true;
        }

        // The most valuable stack in storage that it can carry, weighted toward the sea it came from.
        Thing PickTarget(Map map)
        {
            var claimed = new HashSet<Thing>();
            foreach (Pawn p in Crew) { Shipmates s = Of(p); if (s != null && s != this && s.target != null) claimed.Add(s.target); }
            var scored = new List<KeyValuePair<float, Thing>>();
            int stored = 0, valid = 0, carriable = 0;
            foreach (SlotGroup g in map.haulDestinationManager.AllGroupsListForReading)
            {
                foreach (Thing t in g.HeldThings)
                {
                    stored++;
                    if (claimed.Contains(t) || !ValidTarget(map, t)) continue;
                    valid++;
                    int n = CarryCount(t);
                    if (n <= 0) continue;
                    carriable++;
                    float value = t.MarketValue * n;
                    if (value < 1f) continue;
                    float d = t.Position.DistanceTo(Body.Position);
                    scored.Add(new KeyValuePair<float, Thing>(value / (20f + d), t));
                }
            }
            scored.Sort((a, b) => b.Key.CompareTo(a.Key));
            int checks = 0;
            foreach (var kv in scored)
            {
                if (++checks > 40) break;
                if (ApproachCell(map, kv.Value).IsValid) return kv.Value;
            }
            Note("nothing to take: " + stored + " stacks stored, " + valid + " in the open stores by the sea, " + carriable + " it can carry, none of the best " + Math.Min(40, scored.Count) + " reachable from " + Body.Position);
            return null;
        }

        int CarryCount(Thing t)
        {
            if (Body.carryTracker == null) return 0;
            float mass = t.GetStatValue(StatDefOf.Mass, true, -1);
            int byMass = mass > 0.001f ? Mathf.FloorToInt(35f / mass) : t.stackCount;
            return Mathf.Min(t.stackCount, Mathf.Min(Body.carryTracker.AvailableStackSpace(t.def), Mathf.Max(1, byMass)));
        }

        void PickUp(Map map)
        {
            Thing t = target;
            int n = CarryCount(t);
            IntVec3 at = t.Position;
            string label = n >= t.stackCount ? t.LabelNoCount : t.def.label;
            if (n <= 0 || Body.carryTracker.TryStartCarry(t, n, false) <= 0) { Note("could not pick up " + t.LabelCap + " (count " + n + ")"); target = null; SetState(ShipmatesState.Hiding); return; }
            Note("picked up " + (Carried != null ? Carried.LabelCap : label) + ", carrying it out to sea");
            Thing carried = Carried;
            if (carried != null) label = carried.LabelCap;
            taken.Add(label);
            target = null;
            ThingDef water = DefDatabase<ThingDef>.GetNamedSilentFail("Filth_Water");
            if (water != null) FilthMaker.TryMakeFilth(at, map, water, 2, FilthSourceFlags.None, true);
            waterTarget = DeepFrom(map, Body.Position);
            SetState(ShipmatesState.Hauling);
            TideKit.Force(Body, MakeHaul(LocomotionUrgency.Jog));
        }

        void TakeBelow(Map map, Thing carried)
        {
            if (Body.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(Body.DrawPos, map, 2f, 4f);
            TideKit.Play(P + "TakenBelow", Body);
            string label = carried.LabelCap;
            Note("took " + label + " below at " + Body.Position);
            carried.Destroy(DestroyMode.Vanish);
            if (Find.CurrentMap == map && Body.Position.InBounds(map) && !Body.Position.Fogged(map))
                Messages.Message(label + " was taken below.", new LookTargets(Body.Position, map), MessageTypeDefOf.NegativeEvent, false);
            if (Rand.Chance(0.5f)) TideKit.Play(P + "Call", Body);
            SetState(ShipmatesState.Hiding);
            stateSince = Now - 300;   // free to go again at once if the night is long enough
        }

        bool Deep(Map map, IntVec3 c) { return TideKit.IsWater(c, map) && TideKit.DistanceToLand(map, c) >= 3; }

        bool AtDropPoint(Map map)
        {
            IntVec3 c = Body.Position;
            if (!TideKit.IsWater(c, map)) return waterTarget.IsValid && c == waterTarget;   // no water anywhere: its home cell
            return Deep(map, c) || (waterTarget.IsValid && c.DistanceTo(waterTarget) < 1.5f);
        }

        IntVec3 WaterFrom(Map map)
        {
            if (waterTarget.IsValid && waterTarget.InBounds(map) && waterTarget.DistanceTo(Body.Position) < 70f && Body.CanReach(waterTarget, PathEndMode.OnCell, Danger.Deadly)) return waterTarget;
            waterTarget = DeepFrom(map, Body.Position);
            return waterTarget.IsValid ? waterTarget : Body.Position;
        }

        IntVec3 DeepFrom(Map map, IntVec3 from)
        {
            IntVec3 w = TideKit.Offshore(map, from, 4, 45);
            if (w.IsValid && Body.CanReach(w, PathEndMode.OnCell, Danger.Deadly)) return w;
            w = TideKit.NearestWater(map, from, 56);
            IntVec3 r;
            if (w.IsValid && TideKit.TryWaterCellNear(map, w, 5, Body, out r)) return r;
            if (comp.home.IsValid && comp.home.InBounds(map) && Body.CanReach(comp.home, PathEndMode.OnCell, Danger.Deadly)) return comp.home;
            return IntVec3.Invalid;
        }

        // ------------------------------------------------------------------ jobs
        public override Job TryGiveJob()
        {
            if (Body.Downed || !Body.Spawned) return null;
            Map map = Map;
            Thing carried = Carried;
            if (carried != null)
            {
                IntVec3 to = WaterFrom(map);
                if (AtDropPoint(map) || to == Body.Position) { TakeBelow(map, carried); return TideKit.Wait(60); }
                return MakeHaul(state == ShipmatesState.Fleeing ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
            }
            switch (state)
            {
                case ShipmatesState.Seeking:
                    if (ValidTarget(map, target)) return GotoTarget();
                    SetState(ShipmatesState.Hiding);
                    break;
                case ShipmatesState.Cornered:
                    if (attacker != null && attacker.Spawned && !attacker.Downed && Body.CanReach(attacker, PathEndMode.Touch, Danger.Deadly)) return TideKit.Attack(attacker, 600);
                    break;
                case ShipmatesState.Fleeing:
                    return GotoOrWait(WaterFrom(map), LocomotionUrgency.Sprint);
            }
            // Hiding: out on the water, far from land, waiting for night.
            IntVec3 here = Body.Position;
            if (!TideKit.IsWater(here, map) || TideKit.DistanceToLand(map, here) < 6)
            {
                IntVec3 off = TideKit.Offshore(map, here, 8, 50);
                if (off.IsValid && off != here && Body.CanReach(off, PathEndMode.OnCell, Danger.Deadly)) return TideKit.Goto(off, LocomotionUrgency.Walk, 1500);
            }
            return TideKit.Wait(Rand.Range(600, 1200));
        }

        Job GotoTarget()
        {
            return GotoOrWait(ApproachCell(Map, target), LocomotionUrgency.Walk);
        }

        // A cell it can stand on at (or next to) the stack: shelves and other storage buildings cannot be stood on.
        IntVec3 ApproachCell(Map map, Thing t)
        {
            if (t == null || !t.Spawned) return IntVec3.Invalid;
            IntVec3 c = t.Position;
            if (c.Standable(map) && Body.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) return c;
            IntVec3 best = IntVec3.Invalid; float bd = float.MaxValue;
            foreach (IntVec3 a in GenAdj.CellsAdjacent8Way(t))
            {
                if (!a.InBounds(map) || !a.Standable(map)) continue;
                float d = a.DistanceToSquared(Body.Position);
                if (d < bd && Body.CanReach(a, PathEndMode.OnCell, Danger.Deadly)) { bd = d; best = a; }
            }
            return best;
        }

        Job GotoOrWait(IntVec3 c, LocomotionUrgency urgency)
        {
            if (!c.IsValid || c == Body.Position) return TideKit.Wait(120);
            return TideKit.Goto(c, urgency, 1200);
        }

        // Carries to the drop point; the JobDef keeps the carried stack between jobs.
        Job MakeHaul(LocomotionUrgency urgency)
        {
            IntVec3 to = WaterFrom(Map);
            JobDef def = DefDatabase<JobDef>.GetNamedSilentFail(P + "Haul") ?? JobDefOf.Goto;
            Job j = JobMaker.MakeJob(def, to);
            j.locomotionUrgency = urgency;
            j.expiryInterval = 900;
            j.checkOverrideOnExpire = true;
            return j;
        }

        // ------------------------------------------------------------------ reactions
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            if (Body.Dead || Body.Downed) return;
            Pawn by = dinfo.Instigator as Pawn;
            if (by == null || by == Body) return;
            bool melee = by.Spawned && by.Position.DistanceTo(Body.Position) < 2f;
            if (melee && !Hurt)
            {
                // cornered: it drops what it holds and lashes out
                attacker = by;
                corneredUntil = Now + Rand.Range(500, 800);
                if (state != ShipmatesState.Cornered)
                {
                    TideKit.MakeHostile(Body);
                    SetState(ShipmatesState.Cornered);
                }
                if (!TideKit.Doing(Body, JobDefOf.AttackMelee, attacker) && Body.CanReach(attacker, PathEndMode.Touch, Danger.Deadly)) TideKit.Force(Body, TideKit.Attack(attacker, 600));
            }
            else if (state != ShipmatesState.Fleeing)
            {
                SetState(ShipmatesState.Fleeing);
                TideKit.Force(Body, Carried != null ? MakeHaul(LocomotionUrgency.Sprint) : GotoOrWait(WaterFrom(Map), LocomotionUrgency.Sprint));
            }
        }

        public override void OnDowned()
        {
            target = null; attacker = null;
            SetState(ShipmatesState.Hiding);
        }

        public override void OnKilled(Map map, DamageInfo? dinfo)
        {
            // the others hum a line for it
            if (map == null) return;
            foreach (Pawn p in TideKit.Group(map, comp.groupId))
                if (p != Body && !p.Dead) { TideKit.Play(P + "Call", p); break; }
        }

        // ------------------------------------------------------------------ the cold cradle
        public override string ServiceLabel { get { return "Chill the roots"; } }

        public override bool StationOperational(ShoreStation at) { return at.Powered; }

        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            Map map = Body.MapHeld;
            if (map != null)
                foreach (Pawn p in TideKit.Group(map, comp.groupId))
                {
                    TideEntity c = p.TryGetComp<TideEntity>();
                    if (c == null) continue;
                    c.Settle(48);
                    Shipmates s = c.Behaviour as Shipmates;
                    if (s != null && s.state == ShipmatesState.Seeking) { s.target = null; s.SetState(ShipmatesState.Hiding); }
                }
            comp.Settle(48);
            return true;
        }

        // ------------------------------------------------------------------ text
        public override string InspectExtra()
        {
            string s;
            switch (state)
            {
                case ShipmatesState.Seeking: s = "Going for the stores."; break;
                case ShipmatesState.Hauling: s = "Carrying something down to the water."; break;
                case ShipmatesState.Fleeing: s = "Running for the water."; break;
                case ShipmatesState.Cornered: s = "Cornered."; break;
                default: s = Body.Spawned && Night ? "Waiting on the water." : "Keeping far out on the water until night."; break;
            }
            if (nights > 0) s += "\nNights ashore: " + nights + ". Crew: " + (Body.Spawned ? Crew.Count : 1) + " of 3.";
            return s;
        }

        public override string MindContext(Pawn about)
        {
            if (about == null || about.Map != Map || !IsLeader) return null;
            return "Coats full of wet rope (the Shipmates) come ashore at night and carry stacks from the colony's storage into the sea. They flee from drafted colonists and fight only when cornered.";
        }

        public override IEnumerable<Gizmo> Gizmos()
        {
            if (!Prefs.DevMode || !Body.Spawned) yield break;
            yield return new Command_Action
            {
                defaultLabel = "DEV: steal now",
                icon = Body.def.uiIcon,
                action = () => { target = PickTarget(Map); if (target != null) { sawIt.Clear(); SetState(ShipmatesState.Seeking); TideKit.Force(Body, GotoTarget()); } }
            };
            yield return new Command_Action { defaultLabel = "DEV: next night", icon = Body.def.uiIcon, action = () => { lastNightStart = -9999999; } };
        }

        public override void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving)
            {
                if (target != null && target.Destroyed) target = null;
                if (attacker != null && attacker.Destroyed) attacker = null;
            }
            Scribe_Values.Look(ref state, "smState", ShipmatesState.Hiding);
            Scribe_Values.Look(ref stateSince, "smSince");
            Scribe_References.Look(ref target, "smTarget");
            Scribe_Values.Look(ref waterTarget, "smWater", IntVec3.Invalid);
            Scribe_Values.Look(ref nights, "smNights");
            Scribe_Values.Look(ref lastNightStart, "smNightStart", -9999999);
            Scribe_Values.Look(ref lastDawn, "smDawn", -9999999);
            Scribe_Values.Look(ref corneredUntil, "smCornered");
            Scribe_References.Look(ref attacker, "smAttacker");
            Scribe_Collections.Look(ref taken, "smTaken", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && taken == null) taken = new List<string>();
        }
    }
}
