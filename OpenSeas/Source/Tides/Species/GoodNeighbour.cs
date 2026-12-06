// The Good Neighbour (Basic; offering platform). Neutral and over-polite. Every dawn it walks out of the sea to the
// colony's nearest outdoor point by the shore, sets down a gift (a neatly dressed cut; a tooth, a pearl; after the
// third visit, meat that is too familiar) and stands beside it, watching, until someone takes it in or until midday.
// A gift left lying there is an insult. A gift taken is a debt: two unreturned gifts (or one insult) and the next
// night it comes ashore to collect what it is owed - a colony animal, or the weakest colonist asleep in the open -
// kills it and drags the body into the sea. Returning the favour at the offering platform (10 raw meat or 2 meals)
// clears the debt. Hitting it while it is being neighbourly is also an insult, and it fights back harder than it looks.
//
// It stays the size of a person, and carries itself like one (Life.cs, <life> in its def): it sways as it walks and
// stands in rings in the shallows. Standing by its gift it bows, slowly, every few seconds; the first time each
// colonist comes within sight of it there it turns to them, bows low and wishes them a good morning by name (and,
// while a gift is unreturned, adds that there is no hurry: the only warning of the debt it gives). Offended, it
// trembles; with a body in its arms it walks bent under the weight.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas.Tides.Species
{
    public enum GoodNeighbourState { Away, Delivering, Watching, Leaving, Waiting, Collecting, Carrying, Provoked }

    public class GoodNeighbour : TideBehaviour
    {
        const string P = "OS_Tide_GoodNeighbour_";
        public GoodNeighbourState state = GoodNeighbourState.Away;
        int stateSince;
        Thing gift;                                   // the main gift of the current visit (meat)
        IntVec3 giftCell = IntVec3.Invalid;
        IntVec3 spot = IntVec3.Invalid;               // where it stands to deliver / wait
        IntVec3 waterTarget = IntVec3.Invalid;
        int giftsGiven, owed, giftCount;
        bool insulted;
        int lastDelivery = -9999999, lastCollect = -9999999, lastProvoked = -9999999, lastSpeech = -9999999;
        Pawn victim, provoker;
        readonly HashSet<int> watchedBy = new HashSet<int>();   // per visit, not saved: who already got the thought
        readonly HashSet<int> greeted = new HashSet<int>();     // per visit, not saved: who it has wished a good morning
        int bowFrom = -9999;                                    // the deep bow of a greeting (not saved)

        // ------------------------------------------------------------------ small helpers
        float HourOfDay { get { return GenLocalDate.HourFloat(Map); } }
        bool Night { get { float h = HourOfDay; return h >= 22f || h < 4.5f; } }
        bool Dawn { get { float h = HourOfDay; return h >= 5f && h < 8.5f; } }
        void SetState(GoodNeighbourState s) { state = s; stateSince = Now; }
        int InState { get { return Now - stateSince; } }
        bool Hurt { get { return Body.health != null && Body.health.summaryHealth.SummaryHealthPercent < 0.4f; } }

        static ThingDef CutDef { get { return DefDatabase<ThingDef>.GetNamedSilentFail(P + "Cut"); } }

        void Speak(string words, string sound)
        {
            lastSpeech = Now;
            TideKit.Say(Body, words);
            if (sound != null) TideKit.Play(P + sound, Body);
        }

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            lastDelivery = Now - Day;      // it will introduce itself at the next dawn
            SetState(GoodNeighbourState.Away);
            TideKit.Play(P + "Call", Body);
        }

        public override string ArrivalLetterText()
        {
            return "Something stood up in the shallows and looked at the colony for a long time, the way a new neighbour looks at a house.\n\n"
                + "It is tall and wet and it holds its hands in front of it, empty, as if it had brought something and forgotten what. "
                + "It has not come closer. It seems to be waiting for the proper hour to introduce itself.\n\n"
                + "Where it comes from, a gift is never only a gift. Take in what it brings, and do not forget to give something back.";
        }

        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatSmall; }

        public override void OnSpawned(bool respawningAfterLoad)
        {
            // back from a holding platform (escape) or re-spawned by something else: start again from the sea
            if (!respawningAfterLoad && comp.arrived) { victim = null; provoker = null; gift = null; waterTarget = IntVec3.Invalid; SetState(GoodNeighbourState.Leaving); }
        }

        // ------------------------------------------------------------------ the mind
        public override void TickInterval()
        {
            if (!Body.Spawned) return;
            Map map = Map;
            if (gift != null && gift.Destroyed) gift = null;
            if (Body.carryTracker != null && Body.carryTracker.CarriedThing != null && state != GoodNeighbourState.Carrying) SetState(GoodNeighbourState.Carrying);

            switch (state)
            {
                case GoodNeighbourState.Away: TickAway(map); break;
                case GoodNeighbourState.Delivering:
                    if (!spot.IsValid || InState > 10 * Hour) { SetState(GoodNeighbourState.Leaving); break; }
                    if (Body.Position == spot || Body.Position.DistanceTo(spot) < 1.5f) DropGift(map);
                    break;
                case GoodNeighbourState.Watching: TickWatching(map); break;
                case GoodNeighbourState.Waiting:
                    Watchers(map, 0.00012f);
                    if (!Night || InState > 8 * Hour) SetState(GoodNeighbourState.Leaving);
                    break;
                case GoodNeighbourState.Leaving:
                    if (InWaterAway(map) || InState > 8 * Hour)
                    {
                        TideKit.MakeNeutral(Body);
                        TideKit.Play(P + "Exhale", Body);
                        SetState(GoodNeighbourState.Away);
                    }
                    break;
                case GoodNeighbourState.Collecting: TickCollecting(map); break;
                case GoodNeighbourState.Carrying: TickCarrying(map); break;
                case GoodNeighbourState.Provoked:
                    if (!TideKit.OnMap(provoker, map) || provoker.Downed || Now - lastProvoked > Hour * 3 / 2)
                    {
                        // it calms down, wipes its hands and goes home - and it will remember
                        provoker = null;
                        insulted = true;
                        Speak("Well.", "Exhale");
                        SetState(GoodNeighbourState.Leaving);
                    }
                    else if (Hurt) Abandon(true);
                    break;
            }
        }

        void TickAway(Map map)
        {
            if ((insulted || owed >= 2) && !comp.Quiet && Night && Now - lastCollect > Day * 4 / 5 && TideKit.Colonists(map).Count > 0)
            {
                lastCollect = Now;
                Pawn v = PickVictim(map);
                if (v != null)
                {
                    victim = v;
                    TideKit.MakeHostile(Body);
                    SetState(GoodNeighbourState.Collecting);
                    TideKit.Play(P + "Angry", Body);
                    Messages.Message("The Good Neighbour has come ashore in the dark. It has come to collect what it is owed.", new LookTargets(Body), MessageTypeDefOf.ThreatBig, false);
                    TideKit.Force(Body, TideKit.Attack(victim, 1800));
                    return;
                }
                // nobody to take: it stands by the colony all night instead, and the debt stands too
                spot = FindSpot(map);
                if (spot.IsValid)
                {
                    SetState(GoodNeighbourState.Waiting);
                    watchedBy.Clear();
                    Messages.Message("The Good Neighbour is standing by the colony in the dark, waiting.", new LookTargets(Body), MessageTypeDefOf.NegativeEvent, false);
                    TideKit.Force(Body, MakeGoto(spot, LocomotionUrgency.Walk));
                }
                return;
            }
            if (Dawn && Now - lastDelivery > Day * 6 / 10 && TideKit.Colonists(map).Count > 0)
            {
                lastDelivery = Now;
                spot = FindSpot(map);
                if (!spot.IsValid) return;
                watchedBy.Clear();
                SetState(GoodNeighbourState.Delivering);
                TideKit.Force(Body, MakeGoto(spot, LocomotionUrgency.Walk));
            }
        }

        void TickWatching(Map map)
        {
            bool taken = gift == null || gift.Destroyed || !gift.Spawned || gift.Position != giftCell || gift.Map != map || gift.stackCount < giftCount;
            if (taken)
            {
                owed++;
                gift = null;
                Speak("Enjoy it.", "Call");
                SetState(GoodNeighbourState.Leaving);
                return;
            }
            Watchers(map, 0.00012f);
            Greet(map);
            if (HourOfDay >= 12f || InState > Hour * 7)
            {
                // nobody came: it takes the gift back without a word
                insulted = true;
                TideKit.Play(P + "Gift", gift.Position, map);
                gift.Destroy(DestroyMode.Vanish);
                gift = null;
                Messages.Message("The Good Neighbour picked its gift up again. It did not seem offended.", new LookTargets(Body), MessageTypeDefOf.NegativeEvent, false);
                SetState(GoodNeighbourState.Leaving);
            }
        }

        // Colonists who can see it standing there: a slow drain and, once per visit, a thought.
        void Watchers(Map map, float drain)
        {
            foreach (Pawn p in TideKit.Colonists(map))
            {
                if (p.Downed || !TideKit.CanSee(p) || !p.Position.InHorDistOf(Body.Position, 12f)) continue;
                if (!GenSight.LineOfSight(p.Position, Body.Position, map)) continue;
                TideKit.Sanity(p, -drain);
                if (watchedBy.Add(p.thingIDNumber)) TideKit.Thought(p, P + "Watched");
            }
        }

        void TickCollecting(Map map)
        {
            if (Hurt) { Abandon(true); return; }
            float h = HourOfDay;
            if (h >= 6f && h < 20f) { Abandon(false); return; }
            if (victim == null || victim.Destroyed) { victim = PickVictim(map); if (victim == null) Abandon(false); return; }
            if (victim.Dead)
            {
                Corpse c = victim.Corpse;
                if (c == null || !c.Spawned || c.Map != map) { Abandon(false); return; }
                // not while the killing blow's AttackMelee is still the current job: that JobDef does not carry things
                // over, so forcing the drag would drop the corpse again (wait for the Goto to it)
                if (Body.Position.DistanceTo(c.Position) <= 1.5f && Body.CurJobDef != JobDefOf.AttackMelee && Body.carryTracker != null && Body.carryTracker.TryStartCarry(c, 1, false) > 0)
                {
                    TideKit.Play(P + "Drag", Body);
                    waterTarget = DeepWaterFrom(map, Body.Position);
                    SetState(GoodNeighbourState.Carrying);
                    TideKit.Force(Body, MakeDrag());
                }
                return;
            }
            if (!victim.Spawned || victim.Map != map) { victim = PickVictim(map); if (victim == null) Abandon(false); }
        }

        void TickCarrying(Map map)
        {
            Thing carried = Body.carryTracker == null ? null : Body.carryTracker.CarriedThing;
            if (carried == null) { SetState(GoodNeighbourState.Leaving); return; }
            if (Now - lastSpeech > 300) { lastSpeech = Now; TideKit.Play(P + "Drag", Body); }
            if (InWaterAway(map) || InState > Hour * 6) FinishCarry(map, carried);
        }

        // The debt is paid: what it carries goes under with it.
        void FinishCarry(Map map, Thing carried)
        {
            Corpse corpse = carried as Corpse;
            Pawn inner = corpse != null ? corpse.InnerPawn : null;
            string who = inner != null ? inner.LabelShortCap : carried.LabelCap;
            TideKit.PullUnder(carried, "The Good Neighbour carried " + who + " down into the water and did not come back up for a long while.\n\nThe colony is no longer in its debt.");
            if (inner == null || (inner.Faction != Faction.OfPlayer && !inner.IsColonist))
                Messages.Message("The Good Neighbour took " + who + " into the sea. The colony is no longer in its debt.", new LookTargets(Body), MessageTypeDefOf.NegativeEvent, false);
            foreach (Pawn p in TideKit.Colonists(map)) TideKit.Thought(p, P + "Collected");
            owed = 0;
            insulted = false;
            victim = null;
            TideKit.MakeNeutral(Body);
            TideKit.Play(P + "Exhale", Body);
            SetState(GoodNeighbourState.Away);
        }

        void Abandon(bool flee)
        {
            victim = null;
            SetState(GoodNeighbourState.Leaving);
            if (flee)
            {
                IntVec3 to = WaterFrom(Map, Body.Position);
                if (to.IsValid) TideKit.Force(Body, MakeGoto(to, LocomotionUrgency.Sprint));
            }
        }

        public override Job TryGiveJob()
        {
            if (Body.Downed || !Body.Spawned) return null;
            Map map = Map;
            Thing carried = Body.carryTracker == null ? null : Body.carryTracker.CarriedThing;
            if (carried != null)
            {
                IntVec3 to = WaterFrom(map, Body.Position);
                if (InWaterAway(map) || !to.IsValid || to == Body.Position) { FinishCarry(map, carried); return TideKit.Wait(60); }
                return MakeDrag();
            }
            switch (state)
            {
                case GoodNeighbourState.Delivering:
                    if (spot.IsValid && Body.CanReach(spot, PathEndMode.OnCell, Danger.Deadly)) return MakeGoto(spot, LocomotionUrgency.Walk);
                    SetState(GoodNeighbourState.Leaving);
                    return null;
                case GoodNeighbourState.Watching:
                case GoodNeighbourState.Waiting:
                    if (spot.IsValid && Body.Position.DistanceTo(spot) > 2f && Body.CanReach(spot, PathEndMode.OnCell, Danger.Deadly)) return MakeGoto(spot, LocomotionUrgency.Walk);
                    FaceColony(map);
                    Job w = TideKit.Wait(240);
                    return w;
                case GoodNeighbourState.Leaving:
                    {
                        IntVec3 to = WaterFrom(map, Body.Position);
                        if (to.IsValid && to != Body.Position) return MakeGoto(to, Hurt ? LocomotionUrgency.Sprint : LocomotionUrgency.Walk);
                        return TideKit.Wait(300);
                    }
                case GoodNeighbourState.Collecting:
                    if (victim != null && !victim.Destroyed)
                    {
                        if (!victim.Dead && victim.Spawned)
                        {
                            if (Body.CanReach(victim, PathEndMode.Touch, Danger.Deadly)) return TideKit.Attack(victim, 1800);
                            victim = PickVictim(map);
                            if (victim == null) Abandon(false);
                            return TideKit.Wait(120);
                        }
                        Corpse c = victim.Corpse;
                        if (c != null && c.Spawned) return MakeGoto(c.Position, LocomotionUrgency.Jog);
                    }
                    return null;
                case GoodNeighbourState.Provoked:
                    if (TideKit.OnMap(provoker, map) && !provoker.Downed && Body.CanReach(provoker, PathEndMode.Touch, Danger.Deadly)) return TideKit.Attack(provoker, 900);
                    return null;
            }
            // Away: keep to the shallows near home, like someone waiting to be invited in.
            if (!TideKit.IsWater(Body.Position, map))
            {
                IntVec3 w = WaterFrom(map, Body.Position);
                if (w.IsValid && w != Body.Position) return MakeGoto(w, LocomotionUrgency.Walk);
            }
            return null;   // drift near home water
        }

        // ------------------------------------------------------------------ the gift
        void DropGift(Map map)
        {
            ThingDef def = CutDef;
            int count = Rand.RangeInclusive(8, 12);
            bool familiar = false;
            if (giftsGiven >= 3 || def == null)
            {
                ThingDef human = DefDatabase<ThingDef>.GetNamedSilentFail("Meat_Human");
                if (human != null) { def = human; familiar = giftsGiven >= 3; count = Rand.RangeInclusive(10, 14); }
            }
            if (def == null) { SetState(GoodNeighbourState.Leaving); return; }
            Thing t = ThingMaker.MakeThing(def, null);
            t.stackCount = Mathf.Clamp(count, 1, def.stackLimit);
            Thing placed;
            if (!GenPlace.TryPlaceThing(t, Body.Position, map, ThingPlaceMode.Near, out placed) || placed == null) { SetState(GoodNeighbourState.Leaving); return; }
            placed.SetForbidden(false, false);
            gift = placed;
            giftCell = placed.Position;
            giftCount = placed.stackCount;
            // the odd extra: a tooth on the second visit, a pearl on the third, then now and then either
            ThingDef odd = null;
            if (giftsGiven == 1) odd = DefDatabase<ThingDef>.GetNamedSilentFail(P + "Tooth");
            else if (giftsGiven == 2) odd = DefDatabase<ThingDef>.GetNamedSilentFail(P + "Pearl");
            else if (giftsGiven > 2 && Rand.Chance(0.35f)) odd = DefDatabase<ThingDef>.GetNamedSilentFail(Rand.Bool ? P + "Tooth" : P + "Pearl");
            if (odd != null)
            {
                Thing op;
                if (GenPlace.TryPlaceThing(ThingMaker.MakeThing(odd, null), giftCell, map, ThingPlaceMode.Near, out op) && op != null) op.SetForbidden(false, false);
            }
            giftsGiven++;
            TideKit.Play(P + "Gift", Body);
            Speak(giftsGiven == 1 ? "For you. From next door." : familiar ? "You will like this one." : "Good morning.", "Call");
            if (familiar && giftsGiven == 4)
                Find.LetterStack.ReceiveLetter("A familiar gift", "The Good Neighbour has left another gift by the shore. This morning the meat looks familiar.\n\nIt is standing beside it, waiting for someone to come and take it in.", LetterDefOf.NegativeEvent, new LookTargets(placed));
            else
                Messages.Message("The Good Neighbour has left a gift by the shore and is waiting beside it.", new LookTargets(placed), MessageTypeDefOf.NeutralEvent, false);
            SetState(GoodNeighbourState.Watching);
            FaceColony(map);
        }

        // ------------------------------------------------------------------ places
        // The colony's nearest outdoor point within 15 cells of the shore.
        IntVec3 FindSpot(Map map)
        {
            IntVec3 center = ColonyCenter(map);
            if (!center.IsValid) return IntVec3.Invalid;
            IntVec3 shore = TideKit.NearestShore(map, center, 56);
            if (!shore.IsValid) shore = TideKit.NearestShore(map, Body.Position, 56);
            if (!shore.IsValid) return IntVec3.Invalid;
            Vector3 dir = (center - shore).ToVector3();
            float len = dir.magnitude;
            if (len > 0.01f) dir /= len;
            for (int t = Mathf.Min(15, Mathf.FloorToInt(len)); t >= 0; t--)
            {
                IntVec3 c = new IntVec3(Mathf.RoundToInt(shore.x + dir.x * t), 0, Mathf.RoundToInt(shore.z + dir.z * t));
                if (GoodSpot(map, c)) return c;
                foreach (IntVec3 adj in GenAdj.AdjacentCells)
                    if (GoodSpot(map, c + adj)) return c + adj;
            }
            return IntVec3.Invalid;
        }

        bool GoodSpot(Map map, IntVec3 c)
        {
            if (!c.InBounds(map) || !Bands.InSea(map, c) || !c.Standable(map) || TideKit.IsWater(c, map) || c.Roofed(map)) return false;
            Room room = c.GetRoom(map);
            if (room != null && !room.PsychologicallyOutdoors) return false;
            return Body.CanReach(c, PathEndMode.OnCell, Danger.Deadly);
        }

        static IntVec3 ColonyCenter(Map map)
        {
            int n = 0; long x = 0, z = 0;
            foreach (Pawn p in TideKit.Colonists(map)) { x += p.Position.x; z += p.Position.z; n++; }
            if (n == 0) return IntVec3.Invalid;
            return new IntVec3((int)(x / n), 0, (int)(z / n));
        }

        void FaceColony(Map map)
        {
            IntVec3 c = ColonyCenter(map);
            if (c.IsValid && c != Body.Position && Body.rotationTracker != null) Body.rotationTracker.FaceCell(c);
        }

        // In water and a little way out (or at its target): it is home.
        bool InWaterAway(Map map)
        {
            IntVec3 c = Body.Position;
            if (!TideKit.IsWater(c, map)) return false;
            return TideKit.IsDeep(c, map) || TideKit.DistanceToLand(map, c) >= 2 || (waterTarget.IsValid && c.DistanceTo(waterTarget) < 1.5f);
        }

        IntVec3 WaterFrom(Map map, IntVec3 from)
        {
            if (waterTarget.IsValid && waterTarget.InBounds(map) && TideKit.IsWater(waterTarget, map) && waterTarget.DistanceTo(from) < 60f && Body.CanReach(waterTarget, PathEndMode.OnCell, Danger.Deadly)) return waterTarget;
            waterTarget = DeepWaterFrom(map, from);
            return waterTarget;
        }

        // A reachable water cell a little offshore; failing that any reachable water; failing that home.
        IntVec3 DeepWaterFrom(Map map, IntVec3 from)
        {
            IntVec3 w = TideKit.Offshore(map, from, 3, 40);
            if (w.IsValid && Body.CanReach(w, PathEndMode.OnCell, Danger.Deadly)) return w;
            w = TideKit.NearestWater(map, from, 56);
            IntVec3 r;
            if (w.IsValid && TideKit.TryWaterCellNear(map, w, 4, Body, out r)) return r;
            if (comp.home.IsValid && comp.home.InBounds(map) && Body.CanReach(comp.home, PathEndMode.OnCell, Danger.Deadly)) return comp.home;
            return IntVec3.Invalid;
        }

        // ------------------------------------------------------------------ who it collects
        Pawn PickVictim(Map map)
        {
            Pawn best = null; float bestScore = float.MinValue;
            // a colony animal first, the nearest one it can reach (outdoors preferred)
            foreach (Pawn p in TideKit.PlayerPawns(map))
            {
                if (!p.RaceProps.Animal || p.Dead) continue;
                if (!Body.CanReach(p, PathEndMode.Touch, Danger.Deadly)) continue;
                float score = -p.Position.DistanceTo(Body.Position) - (p.Position.Roofed(map) ? 40f : 0f);
                if (score > bestScore) { bestScore = score; best = p; }
            }
            if (best != null) return best;
            // else the weakest colonist asleep in the open
            foreach (Pawn p in TideKit.Colonists(map))
            {
                if (p.Dead || RestUtility.Awake(p) || p.Position.Roofed(map)) continue;
                Room room = p.GetRoom();
                if (room != null && !room.PsychologicallyOutdoors) continue;
                if (!Body.CanReach(p, PathEndMode.Touch, Danger.Deadly)) continue;
                float score = -p.health.summaryHealth.SummaryHealthPercent * p.BodySize;
                if (score > bestScore) { bestScore = score; best = p; }
            }
            return best;
        }

        // ------------------------------------------------------------------ jobs
        Job MakeGoto(IntVec3 c, LocomotionUrgency urgency)
        {
            if (!c.IsValid || c == Body.Position) return TideKit.Wait(120);
            return TideKit.Goto(c, urgency, 1500);
        }

        // Drags what it carries to the water (a Goto whose JobDef keeps the carried thing between jobs).
        Job MakeDrag()
        {
            IntVec3 to = WaterFrom(Map, Body.Position);
            if (!to.IsValid) to = Body.Position;
            JobDef def = DefDatabase<JobDef>.GetNamedSilentFail(P + "Drag") ?? JobDefOf.Goto;
            Job j = JobMaker.MakeJob(def, to);
            j.locomotionUrgency = LocomotionUrgency.Walk;
            j.expiryInterval = 900;
            j.checkOverrideOnExpire = true;
            return j;
        }

        // ------------------------------------------------------------------ reactions
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            if (Body.Dead || Body.Downed) return;
            Pawn by = dinfo.Instigator as Pawn;
            if (by == null || by == Body || by.Dead) return;
            lastProvoked = Now;
            if (state == GoodNeighbourState.Collecting || state == GoodNeighbourState.Carrying)
            {
                if (Hurt) Abandon(true);
                return;
            }
            insulted = true;
            if (Hurt) { Abandon(true); return; }
            if (state != GoodNeighbourState.Provoked)
            {
                TideKit.MakeHostile(Body);
                SetState(GoodNeighbourState.Provoked);
                lastProvoked = Now;
                TideKit.Play(P + "Angry", Body);
                TideKit.Say(Body, "That was unkind.", false, TideKit.Threat);
            }
            if (provoker == null || provoker.Dead || !provoker.Spawned || by.Position.DistanceTo(Body.Position) < provoker.Position.DistanceTo(Body.Position)) provoker = by;
            if (!TideKit.Doing(Body, JobDefOf.AttackMelee, provoker) && Body.CanReach(provoker, PathEndMode.Touch, Danger.Deadly)) TideKit.Force(Body, TideKit.Attack(provoker, 900));
        }

        public override void OnDowned()
        {
            victim = null; provoker = null;
            // Leaving, not Away: if it gets up again it walks back to the water, and only there (Leaving -> Away)
            // does it drop the Entities faction it took while collecting or provoked.
            SetState(GoodNeighbourState.Leaving);
        }

        // ------------------------------------------------------------------ the offering platform
        public override string ServiceLabel { get { return "Return the favour"; } }

        public override IEnumerable<KeyValuePair<string, int>> ServiceOptions()
        {
            yield return new KeyValuePair<string, int>("Return the favour (10 raw meat)", 0);
            yield return new KeyValuePair<string, int>("Return the favour (2 meals)", 1);
        }

        public override bool ReadyForService(out string reason)
        {
            reason = null;
            if (owed <= 0 && !insulted && gift == null) { reason = "The Good Neighbour is owed nothing yet. It would be rude to repay a gift it has not given."; return false; }
            return true;
        }

        public override bool Pay(ShoreStation at, int reply)
        {
            ThingDef cut = CutDef;
            if (reply == 1) return TideKit.TakeNear(at, t => t.def.IsIngestible && t.def.ingestible != null && t.def.ingestible.IsMeal, 2, "meals");
            return TideKit.TakeNear(at, t => t.def.IsMeat && t.def != cut, 10, "raw meat (not its own)");
        }

        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            owed = 0;
            insulted = false;
            comp.Settle(24);
            if (Body.Spawned)
            {
                TideKit.Play(P + "Call", Body);
                TideKit.Say(Body, "How kind. We are square, neighbour.");
            }
            return true;
        }

        // ------------------------------------------------------------------ manners
        // The first time each colonist comes within sight of it while it stands by its gift: it turns to them, bows
        // low, and wishes them a good morning by name.
        void Greet(Map map)
        {
            if (InState < 120) greeted.Clear();                 // a new visit
            if (Now - lastSpeech < 400) return;
            foreach (Pawn p in TideKit.Colonists(map))
            {
                if (p.Downed || !p.Awake() || greeted.Contains(p.thingIDNumber)) continue;
                if (!p.Position.InHorDistOf(Body.Position, 6.9f) || !GenSight.LineOfSight(p.Position, Body.Position, map)) continue;
                greeted.Add(p.thingIDNumber);
                Body.rotationTracker.FaceTarget(p);
                Speak(owed > 0 ? "Good morning, " + p.LabelShort + ". No hurry." : "Good morning, " + p.LabelShort + ".", "Call");
                bowFrom = Now;
                return;
            }
        }

        // How it carries itself (Life.cs).
        public override void LifePose(LifePose pose)
        {
            int bow = Now - bowFrom;
            if (bow >= 0 && bow < 110) { pose.sink = 0.14f * Mathf.Sin(bow / 110f * 3.1416f); return; }
            switch (state)
            {
                case GoodNeighbourState.Watching:
                case GoodNeighbourState.Waiting:
                {
                    float f = ((Now + Body.thingIDNumber * 37) % 540) / 540f;       // a small bow every nine seconds, to nobody
                    if (f < 0.3f) pose.sink = 0.07f * Mathf.Sin(f / 0.3f * 3.1416f);
                    break;
                }
                case GoodNeighbourState.Provoked: pose.shake = 0.022f; break;
                case GoodNeighbourState.Collecting: pose.shake = 0.007f; pose.sink = 0.03f; break;
                case GoodNeighbourState.Carrying: pose.sink = 0.045f; break;
            }
        }

        // ------------------------------------------------------------------ text
        public override string InspectExtra()
        {
            string s;
            switch (state)
            {
                case GoodNeighbourState.Delivering: s = "Bringing a gift."; break;
                case GoodNeighbourState.Watching: s = "Waiting for someone to take its gift in."; break;
                case GoodNeighbourState.Waiting: s = "Waiting by the colony in the dark."; break;
                case GoodNeighbourState.Collecting: s = "Collecting what it is owed."; break;
                case GoodNeighbourState.Carrying: s = "Taking something home."; break;
                case GoodNeighbourState.Provoked: s = "Offended."; break;
                default: s = "Keeping to the water."; break;
            }
            if (insulted) s += "\nIt has been insulted. It will come to collect at night.";
            else if (owed > 0) s += "\nUnreturned gifts: " + owed + (owed >= 2 ? " (it will come to collect at night)" : "");
            return s;
        }

        public override string MindContext(Pawn about)
        {
            if (about == null || about.Map != Map) return null;
            return "A tall, polite creature from the sea (the Good Neighbour) leaves gifts of meat by the shore at dawn. Ignored or unreturned gifts mean it comes at night to take an animal or a sleeper.";
        }

        public override IEnumerable<Gizmo> Gizmos()
        {
            if (!Prefs.DevMode || !Body.Spawned) yield break;
            yield return new Command_Action
            {
                defaultLabel = "DEV: deliver now",
                icon = Body.def.uiIcon,
                action = () => { spot = FindSpot(Map); lastDelivery = Now; if (spot.IsValid) { watchedBy.Clear(); SetState(GoodNeighbourState.Delivering); TideKit.Force(Body, MakeGoto(spot, LocomotionUrgency.Walk)); } }
            };
            yield return new Command_Action { defaultLabel = "DEV: owed 2", icon = Body.def.uiIcon, action = () => { owed = 2; lastCollect = -9999999; } };
        }

        public override void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving)
            {
                if (gift != null && gift.Destroyed) gift = null;
                if (victim != null && victim.Destroyed) victim = null;
                if (provoker != null && provoker.Destroyed) provoker = null;
            }
            Scribe_Values.Look(ref state, "gnState", GoodNeighbourState.Away);
            Scribe_Values.Look(ref stateSince, "gnSince");
            Scribe_References.Look(ref gift, "gnGift");
            Scribe_Values.Look(ref giftCell, "gnGiftCell", IntVec3.Invalid);
            Scribe_Values.Look(ref spot, "gnSpot", IntVec3.Invalid);
            Scribe_Values.Look(ref waterTarget, "gnWater", IntVec3.Invalid);
            Scribe_Values.Look(ref giftsGiven, "gnGifts");
            Scribe_Values.Look(ref giftCount, "gnGiftCount");
            Scribe_Values.Look(ref owed, "gnOwed");
            Scribe_Values.Look(ref insulted, "gnInsulted");
            Scribe_Values.Look(ref lastDelivery, "gnLastDelivery", -9999999);
            Scribe_Values.Look(ref lastCollect, "gnLastCollect", -9999999);
            Scribe_Values.Look(ref lastProvoked, "gnLastProvoked", -9999999);
            Scribe_References.Look(ref victim, "gnVictim");
            Scribe_References.Look(ref provoker, "gnProvoker");
        }
    }

    // On the neighbour's own cut of meat: eating it raw unsettles the eater. The mood side is the ThoughtDef on the
    // item's ingestible (specialThoughtDirect / specialThoughtAsIngredient), so cooked meals carry it too.
    public class GoodNeighbourGiftComp : ThingComp
    {
        public override void PostIngested(Pawn ingester)
        {
            base.PostIngested(ingester);
            if (ingester != null && ingester.RaceProps.Humanlike) TideKit.Sanity(ingester, -0.012f);
        }
    }
}
