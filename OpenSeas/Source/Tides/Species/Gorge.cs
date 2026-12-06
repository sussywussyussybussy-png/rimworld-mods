// The Gorge (Advanced; offering platform). A black gullet: a huge eel-throat that works its way along the shallows
// towards anything dead. A SUPER LOUD, AGGRESSIVE EATER: corpses in the water or within three cells of the shore,
// wild animals and fish near the water (it kills them first), meat left in stockpiles by the shore. While it eats,
// the whole map hears it: a wet, crunching, bone-snapping chew loop (on camera, plus a far-carrying positional
// layer), and every colonist who can hear it loses a little sanity per meal (more when the meal is someone they
// knew). Eating heals it and swells it (a hediff that makes it hit harder and shrug off damage; it digests away).
// While it is eating it is not dangerous; it does not even stop for gunfire unless it is hurt badly.
// THEN IT STOPS. When there is nothing left to eat, the chew loop is cut dead, a single line says "The chewing has
// stopped.", and from that moment it is silent: no calls, no gurgles. It slides through the water toward the
// nearest living thing near the shore (colonist, animal, visitor), creeps the last stretch, and LUNGES: a roar out of
// nothing, a hard bite, and it drags the victim into the sea, biting, holding them under (Ocean Overhaul drowning if
// present). Hurt it enough and it lets go. If the victim dies the chewing starts again, right there in the shallows,
// and everybody hears what it is eating. With no prey by the water it rams hulls (vehicles on the water) within
// 18 cells, and lurks in the water nearest the colony.
// Offering platform: 18 raw meat feeds it (a loud, harmless meal) and settles it for a day.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas.Tides.Species
{
    public class Gorge : TideBehaviour
    {
        const int Idle = 0, Feed = 1, Eat = 2, Hunt = 3, Grip = 4, Ram = 5, Sink = 6, Fight = 7;
        const float HungerPerDay = 0.5f;

        int state;
        float hunger = 0.5f;
        Thing food;                  // a corpse, a meat stack, or a live wild animal it is killing for food
        Pawn victim;                 // what it has hold of (or is creeping up on)
        Pawn hull;                   // a vehicle it is ramming
        Pawn fightWith;
        int stateUntil;
        int bitesLeft;
        int bites;
        float hungerPerBite;
        float rage;
        float gripDamage;
        int nextScan;
        int nextBite;
        int nextRam;
        int rams;
        int dragSteps;
        IntVec3 dragTo = IntVec3.Invalid;
        IntVec3 lurkCell = IntVec3.Invalid;
        IntVec3 sinkCell = IntVec3.Invalid;
        bool meatStack;              // food is an item stack, eaten 5 at a time

        Sustainer chew;              // never saved: recreated while eating
        static FieldInfo callTicks;
        static bool callTicksLooked;

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            TideKit.MakeNeutral(Body);
            hunger = 0.6f;
            nextScan = Now + 120;
            // it comes in eating something it brought up from below: the first thing anyone knows of it is the noise
            // (and then, when that is gone, the silence)
            state = Eat; food = null; bites = 0; bitesLeft = Rand.Range(20, 30); hungerPerBite = 0.004f; meatStack = false;
            Heard(Map, null);
        }

        public override string ArrivalLetterText()
        {
            return "Something black and very long has come in with the tide. It is a throat, mostly, and it is working its way along the shallows toward anything dead.\n\n"
                + "You will hear it eat. Everyone will. Learn to be grateful for the noise.\n\n"
                + "(Meat left at an offering platform is said to keep it busy.)";
        }
        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatBig; }

        bool Silent { get { return state == Hunt || state == Grip || state == Ram; } }

        // ------------------------------------------------------------------ every tick: the chewing
        public override void Tick()
        {
            if (state == Eat && Body.Spawned && !Body.Downed && Find.CurrentMap == Map)
            {
                if (chew == null || chew.Ended)
                {
                    SoundDef def = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Tide_Gorge_Chew");
                    if (def != null) chew = def.TrySpawnSustainer(SoundInfo.InMap(Body, MaintenanceType.PerTick));
                }
                if (chew != null && !chew.Ended) chew.Maintain();
            }
            else EndChew();
        }

        void EndChew() { if (chew != null && !chew.Ended) chew.End(); chew = null; }

        // ------------------------------------------------------------------ every 60 ticks: the mind
        public override void TickInterval()
        {
            Map map = Map;
            if (comp.Quiet) hunger = 0f;
            else hunger = Mathf.Min(1.5f, hunger + HungerPerDay * 60f / Day);
            if (Silent) HushCalls();
            if (comp.Quiet && (state == Hunt || state == Grip || state == Ram || state == Fight)) { Release(false); state = Idle; TideKit.MakeNeutral(Body); }

            switch (state)
            {
                case Idle: if (Now >= nextScan) { nextScan = Now + 250; Decide(map, false); } break;
                case Feed: FeedTick(map); break;
                case Eat: EatTick(map); break;
                case Hunt: HuntTick(map); break;
                case Grip: GripTick(map); break;
                case Ram: RamTick(map); break;
                case Sink: if (Now >= stateUntil) { TideKit.MakeNeutral(Body); state = Idle; nextScan = Now; } break;
                case Fight:
                    if (Now >= stateUntil || !TideKit.OnMap(fightWith, map) || fightWith.Downed) { fightWith = null; Sinking(Hour); }
                    break;
            }
        }

        // What next, when it is not busy.
        void Decide(Map map, bool afterMeal)
        {
            if (comp.Quiet) { state = Idle; return; }
            if (hunger >= 0.15f)
            {
                Thing f = FindFood(map);
                if (f != null) { food = f; state = Feed; stateUntil = Now + 3 * Hour; return; }
            }
            if (hunger >= 0.35f || (afterMeal && hunger >= 0.15f))
            {
                if (afterMeal) Messages.Message("The chewing has stopped.", MessageTypeDefOf.ThreatSmall, false);
                state = Hunt; victim = null; nextScan = Now; lurkCell = IntVec3.Invalid;
                return;
            }
            state = Idle;
        }

        // ------------------------------------------------------------------ food
        Thing FindFood(Map map)
        {
            var cands = new List<KeyValuePair<float, Thing>>();
            IntVec3 at = Body.Position;
            foreach (Thing t in map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse)) Consider(map, t, at, 1f, cands);
            foreach (Thing t in map.listerThings.ThingsInGroup(ThingRequestGroup.FoodSourceNotPlantOrTree))
                if (!(t is Corpse) && t.def.IsMeat) Consider(map, t, at, 1.1f, cands);
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
                if (!p.Dead && p.Faction == null && p.RaceProps != null && p.RaceProps.Animal && p.BodySize <= 3.5f && !Mover.IsVehicle(p)) Consider(map, p, at, 1.5f, cands);
            cands.Sort((a, b) => a.Key.CompareTo(b.Key));
            for (int i = 0; i < cands.Count && i < 6; i++)
                if (Body.CanReach(cands[i].Value, PathEndMode.Touch, Danger.Deadly)) return cands[i].Value;
            return null;
        }

        void Consider(Map map, Thing t, IntVec3 at, float weight, List<KeyValuePair<float, Thing>> cands)
        {
            if (t == null || !t.Spawned || t == Body || !Bands.InSea(map, t.Position)) return;
            Corpse c = t as Corpse;
            Pawn inner = c != null ? c.InnerPawn : t as Pawn;
            if (inner != null && inner.TryGetComp<TideEntity>() != null) return;
            if (inner != null && inner.RaceProps != null && !inner.RaceProps.IsFlesh) return;
            float d = (t.Position - at).LengthHorizontal;
            if (d > 70f || !TideKit.ByWater(t.Position, map, 3)) return;
            cands.Add(new KeyValuePair<float, Thing>(d * weight, t));
        }

        static bool Gone(Thing t, Map map) { return t == null || t.Destroyed || !t.Spawned || t.Map != map; }

        void FeedTick(Map map)
        {
            Pawn prey = food as Pawn;
            if (prey != null && prey.Dead) food = prey.Corpse;
            if (Gone(food, map) || Now > stateUntil) { food = null; Decide(map, false); return; }
            if (food is Pawn) return;                                    // still killing it (the job attacks)
            if (Body.Position.InHorDistOf(food.Position, 2.9f)) StartEating(food);
        }

        void StartEating(Thing f)
        {
            food = f; state = Eat; bites = 0; meatStack = false;
            TideKit.MakeNeutral(Body);                                   // busy: not dangerous while it eats
            Corpse c = f as Corpse;
            float worth;
            if (c != null)
            {
                float size = c.InnerPawn != null ? c.InnerPawn.BodySize : 1f;
                bitesLeft = Mathf.Clamp(Mathf.RoundToInt(size * 16f), 6, 45);
                worth = Mathf.Min(1f, 0.45f * size + 0.1f);
            }
            else
            {
                meatStack = true;
                bitesLeft = Mathf.Clamp((f.stackCount + 4) / 5, 1, 25);
                worth = f.stackCount * 0.05f;
            }
            hungerPerBite = worth / Mathf.Max(1, bitesLeft);
            if (Body.jobs != null && Body.CurJob != null) Body.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);
            Heard(Map, c != null && c.InnerPawn != null && (c.InnerPawn.IsColonist || c.InnerPawn.Faction == Faction.OfPlayer) ? c.InnerPawn : null);
        }

        // Everyone hears it eat.
        void Heard(Map map, Pawn someoneWeKnew)
        {
            foreach (Pawn p in TideKit.Colonists(map))
            {
                if (!TideKit.CanHear(p)) continue;
                if (someoneWeKnew != null) { TideKit.Sanity(p, -0.025f); TideKit.Thought(p, "OS_Tide_Gorge_HeardFriend"); }
                else { TideKit.Sanity(p, -0.01f); TideKit.Thought(p, "OS_Tide_Gorge_Heard"); }
            }
        }

        void EatTick(Map map)
        {
            if (food != null && (Gone(food, map) || !Body.Position.InHorDistOf(food.Position, 3.4f)))
            {
                food = null; EndChew(); Decide(map, true);
                return;
            }
            bites++; bitesLeft--;
            hunger = Mathf.Max(0f, hunger - hungerPerBite);
            Heal(2.5f);
            HediffDef gorged = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Gorge_Gorged");
            if (gorged != null) HealthUtility.AdjustSeverity(Body, gorged, 0.02f);
            IntVec3 at = food != null ? food.Position : Body.Position;
            if (bites % 3 == 0) FilthMaker.TryMakeFilth(at, map, Body.RaceProps.BloodDef ?? ThingDefOf.Filth_Blood, 1, FilthSourceFlags.None, true);
            if (bites % 4 == 0) TideKit.Play("OS_Tide_Gorge_Bite", Body);
            if (meatStack && food != null)
            {
                int take = Math.Min(5, food.stackCount);
                if (take >= food.stackCount) { food.Destroy(DestroyMode.Vanish); food = null; bitesLeft = 0; }
                else food.SplitOff(take).Destroy(DestroyMode.Vanish);
            }
            if (bitesLeft > 0) return;
            Swallow(map);
        }

        void Swallow(Map map)
        {
            Corpse c = food as Corpse;
            if (c != null && !c.Destroyed)
            {
                Pawn inner = c.InnerPawn;
                bool ours = inner != null && (inner.IsColonist || inner.Faction == Faction.OfPlayer) && inner.RaceProps.Humanlike;
                string name = inner != null ? inner.LabelShort : "the body";
                if (ours)
                {
                    Find.LetterStack.ReceiveLetter(name + " was eaten", "There is nothing left of " + name + " to bury. The thing in the shallows ate them where they lay, and everyone heard every mouthful.",
                        LetterDefOf.NegativeEvent, new LookTargets(Body));
                    foreach (Pawn p in TideKit.Colonists(map)) TideKit.Thought(p, "OS_Tide_Gorge_AteOne");
                }
                c.Destroy(DestroyMode.Vanish);
            }
            else if (food != null && !food.Destroyed) food.Destroy(DestroyMode.Vanish);
            food = null;
            TideKit.Play("OS_Tide_Gorge_Gulp", Body);
            EndChew();
            Decide(map, true);
        }

        void Heal(float amount)
        {
            List<Hediff> hs = Body.health.hediffSet.hediffs;
            for (int i = hs.Count - 1; i >= 0; i--)
            {
                Hediff_Injury inj = hs[i] as Hediff_Injury;
                if (inj == null) continue;
                inj.Heal(amount);
                return;
            }
        }

        // ------------------------------------------------------------------ the silence
        void HuntTick(Map map)
        {
            if (Now < nextScan) { TryLunge(map); return; }
            nextScan = Now + 120;
            if (hunger < 0.15f) { state = Idle; victim = null; return; }
            // something dead turned up: it would rather eat that (and the noise comes back)
            Thing f = FindFood(map);
            if (f != null) { food = f; victim = null; state = Feed; stateUntil = Now + 3 * Hour; return; }
            if (!ValidPrey(victim, map)) victim = FindPrey(map);
            if (victim == null)
            {
                if (hunger >= 0.5f)
                {
                    hull = FindHull(map);
                    if (hull != null) { state = Ram; rams = 0; nextRam = Now; return; }
                }
                lurkCell = LurkCell(map);
                return;
            }
            TryLunge(map);
        }

        bool ValidPrey(Pawn p, Map map)
        {
            return p != null && TideKit.OnMap(p, map) && p != Body && TideKit.ByWater(p.Position, map, 3) && p.Position.InHorDistOf(Body.Position, 70f);
        }

        Pawn FindPrey(Map map)
        {
            var cands = new List<KeyValuePair<float, Pawn>>();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (p == Body || p.Dead || !Bands.InSea(map, p.Position) || Mover.IsVehicle(p) || p.TryGetComp<TideEntity>() != null) continue;
                if (p.RaceProps == null || !p.RaceProps.IsFlesh || (p.Faction != null && p.Faction == Faction.OfEntities)) continue;
                float d = (p.Position - Body.Position).LengthHorizontal;
                if (d > 60f || !TideKit.ByWater(p.Position, map, 2)) continue;
                cands.Add(new KeyValuePair<float, Pawn>(d, p));
            }
            cands.Sort((a, b) => a.Key.CompareTo(b.Key));
            for (int i = 0; i < cands.Count && i < 5; i++)
                if (Body.CanReach(cands[i].Value, PathEndMode.Touch, Danger.Deadly)) return cands[i].Value;
            return null;
        }

        Pawn FindHull(Map map)
        {
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
                if (Mover.IsVehicle(p) && !p.Dead && TideKit.IsWater(p.Position, map) && p.Position.InHorDistOf(Body.Position, 18f)) return p;
            return null;
        }

        // In the water nearest whoever is nearest: it waits there, saying nothing.
        IntVec3 LurkCell(Map map)
        {
            Pawn near = TideKit.Nearest(TideKit.PlayerPawns(map), Body.Position);
            IntVec3 w = near != null ? TideKit.NearestWater(map, near.Position, 40) : IntVec3.Invalid;
            if (!w.IsValid) return IntVec3.Invalid;
            IntVec3 c;
            return TideKit.TryWaterCellNear(map, w, 3, Body, out c) ? c : IntVec3.Invalid;
        }

        void TryLunge(Map map)
        {
            if (victim == null || !ValidPrey(victim, map)) return;
            if (!Body.Position.InHorDistOf(victim.Position, 6.5f) || !GenSight.LineOfSight(Body.Position, victim.Position, map)) return;   // a body this long strikes from well out
            Lunge(map, victim);
        }

        void Lunge(Map map, Pawn v)
        {
            // out of the water beside them
            IntVec3 best = IntVec3.Invalid; float bd = float.MaxValue;
            foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(v))
            {
                if (!c.InBounds(map) || !c.Walkable(map)) continue;
                float d = (c - Body.Position).LengthHorizontalSquared + (TideKit.IsWater(c, map) ? 0f : 4f);
                if (d < bd) { bd = d; best = c; }
            }
            if (best.IsValid && best != Body.Position) TideKit.Teleport(Body, best);
            TideKit.MakeHostile(Body);
            TideKit.Play("OS_Tide_Gorge_Roar", Body);
            TideKit.Play("OS_Tide_Gorge_Bite", Body);
            TideKit.Shake(map, 2.5f);
            v.TakeDamage(new DamageInfo(DamageDefOf.Bite, Rand.Range(18, 28), 0.35f, -1f, Body));
            if (v.Dead) { Corpse c = v.Corpse; victim = null; if (c != null && c.Spawned) StartEating(c); else Decide(map, true); return; }
            state = Grip; victim = v; gripDamage = 0f; dragSteps = 0; nextBite = Now + 150;
            dragTo = TideKit.NearestWater(map, v.Position, 25, true);
            if (!dragTo.IsValid) dragTo = TideKit.NearestWater(map, v.Position, 25);
            TideKit.Stun(v, 90, Body);
            if (v.IsColonist) { TideKit.Sanity(v, -0.06f); TideKit.Thought(v, "OS_Tide_Gorge_Seized"); }
            if (v.Faction == Faction.OfPlayer || v.IsColonist)
                Messages.Message("The Gorge has " + v.LabelShort + " and is dragging " + (v.gender == Gender.Female ? "her" : v.gender == Gender.Male ? "him" : "it") + " into the sea!", new LookTargets(v), MessageTypeDefOf.ThreatBig, false);
            if (Body.jobs != null && Body.CurJob != null) Body.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);
        }

        void GripTick(Map map)
        {
            if (victim == null || victim.Destroyed) { victim = null; state = Hunt; return; }
            if (victim.Dead)
            {
                Corpse c = victim.Corpse;
                victim = null;
                if (c != null && c.Spawned && c.Map == map && Body.Position.InHorDistOf(c.Position, 3.5f)) StartEating(c);   // and now everyone hears it
                else Decide(map, true);
                return;
            }
            if (!victim.Spawned || victim.Map != map || !Body.Position.InHorDistOf(victim.Position, 3.9f)) { victim = null; state = Hunt; return; }
            if (gripDamage >= 30f || Body.health.summaryHealth.SummaryHealthPercent < 0.4f) { Release(true); Sinking(Hour); return; }

            bool under = TideKit.IsWater(victim.Position, map) && (TideKit.IsDeep(victim.Position, map) || TideKit.DistanceToLand(map, victim.Position) >= 3);
            if (!under && dragSteps < 12 && dragTo.IsValid)
            {
                IntVec3 d = dragTo - Body.Position;
                if (d.x != 0 || d.z != 0) Mover.TryShove(Body, new IntVec3(Math.Sign(d.x), 0, Math.Sign(d.z)), 1, true);
                TideKit.Drag(victim, Body.Position, 2, 75);
                dragSteps++;
            }
            else
            {
                TideKit.Stun(victim, 75, Body);   // held under
                HediffDef drown = DefDatabase<HediffDef>.GetNamedSilentFail("AC_Drowning");
                if (drown != null && TideKit.IsWater(victim.Position, map)) HealthUtility.AdjustSeverity(victim, drown, 0.03f);
            }
            if (Now >= nextBite)
            {
                nextBite = Now + Rand.Range(120, 180);
                victim.TakeDamage(new DamageInfo(DamageDefOf.Bite, Rand.Range(8, 14), 0.3f, -1f, Body));
                TideKit.Play("OS_Tide_Gorge_Bite", Body);
                if (victim.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(victim.DrawPos, map, 1.6f, 3f);
            }
        }

        void Release(bool message)
        {
            if (victim != null && message && !victim.Dead && (victim.IsColonist || victim.Faction == Faction.OfPlayer))
                Messages.Message("The Gorge has let go of " + victim.LabelShort + ".", new LookTargets(victim), MessageTypeDefOf.PositiveEvent, false);
            victim = null;
        }

        void Sinking(int ticks)
        {
            state = Sink; stateUntil = Now + ticks;
            sinkCell = TideKit.Offshore(Map, Body.Position, 6, 30);
            if (!sinkCell.IsValid) sinkCell = TideKit.NearestWater(Map, Body.Position, 40, true);
        }

        // ------------------------------------------------------------------ hulls
        void RamTick(Map map)
        {
            if (hull == null || hull.Dead || hull.Destroyed || !hull.Spawned || hull.Map != map || !TideKit.IsWater(hull.Position, map)
                || !hull.Position.InHorDistOf(Body.Position, 25f) || rams >= 5) { hull = null; state = Hunt; nextScan = Now; return; }
            if (Now < nextRam || !(hull.OccupiedRect().ExpandedBy(1).Contains(Body.Position) || BodyAgainst(hull))) return;   // its head, or any of its length, against the hull
            nextRam = Now + 200;
            rams++;
            hull.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(22, 36), 0f, -1f, Body));
            TideKit.Play("OS_Tide_Gorge_Ram", Body);
            TideKit.Shake(map, 1.2f);
            if (Body.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(Body.DrawPos, map, 2.5f, 4f);
        }

        // any of its length lying against the hull
        bool BodyAgainst(Pawn h)
        {
            if (comp.Long == null) return false;
            foreach (IntVec3 c in h.OccupiedRect().ExpandedBy(1).EdgeCells) if (comp.Long.Covers(c)) return true;
            return false;
        }

        IntVec3 BesideHull(Map map)
        {
            IntVec3 best = IntVec3.Invalid; float bd = float.MaxValue;
            foreach (IntVec3 c in hull.OccupiedRect().ExpandedBy(1).EdgeCells)
            {
                if (!c.InBounds(map) || !TideKit.IsWater(c, map) || !c.Walkable(map)) continue;
                float d = (c - Body.Position).LengthHorizontalSquared;
                if (d < bd && Body.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) { bd = d; best = c; }
            }
            return best;
        }

        // ------------------------------------------------------------------ jobs
        public override Job TryGiveJob()
        {
            if (Body.Downed || !Body.Spawned) return null;
            Map map = Map;
            switch (state)
            {
                case Feed:
                    if (Gone(food, map)) return null;
                    Pawn prey = food as Pawn;
                    if (prey != null)
                    {
                        if (prey.Dead) return null;
                        if (!Body.CanReach(prey, PathEndMode.Touch, Danger.Deadly)) { food = null; return TideKit.Wait(60); }   // FeedTick picks again
                        return TideKit.Attack(prey, 600);
                    }
                    if (Body.Position.InHorDistOf(food.Position, 2.9f)) return TideKit.Wait(60);
                    if (!Body.CanReach(food.Position, PathEndMode.OnCell, Danger.Deadly)) { food = null; return TideKit.Wait(60); }
                    return TideKit.Goto(food.Position, LocomotionUrgency.Jog, 900);
                case Eat:
                    return TideKit.Wait(90);
                case Hunt:
                    if (victim != null && ValidPrey(victim, map))
                    {
                        // through the water to the cell nearest them; the last stretch slowly
                        IntVec3 w = TideKit.NearestWater(map, victim.Position, 12);
                        // (the nearest water may be deep and impassable, or another pond: only a cell it can actually get to)
                        IntVec3 to = w.IsValid && w.Walkable(map) && !Body.Position.InHorDistOf(w, 1.5f) && Body.CanReach(w, PathEndMode.OnCell, Danger.Deadly) ? w : victim.Position;
                        bool close = Body.Position.InHorDistOf(victim.Position, 9f);
                        if (to == Body.Position) return TideKit.Wait(30);
                        if (to == victim.Position && !Body.CanReach(to, PathEndMode.OnCell, Danger.Deadly)) return TideKit.Wait(60);
                        return TideKit.Goto(to, close ? LocomotionUrgency.Walk : LocomotionUrgency.Jog, 180);
                    }
                    if (lurkCell.IsValid && !Body.Position.InHorDistOf(lurkCell, 2f)) return TideKit.Goto(lurkCell, LocomotionUrgency.Walk, 900);
                    return TideKit.Wait(120);
                case Grip:
                    return TideKit.Wait(60);
                case Ram:
                    if (hull == null) return null;
                    IntVec3 beside = BesideHull(map);
                    if (beside.IsValid && beside != Body.Position && !hull.OccupiedRect().ExpandedBy(1).Contains(Body.Position)) return TideKit.Goto(beside, LocomotionUrgency.Jog, 600);
                    return TideKit.Wait(60);
                case Sink:
                    if (sinkCell.IsValid && !Body.Position.InHorDistOf(sinkCell, 2f) && Body.CanReach(sinkCell, PathEndMode.OnCell, Danger.Deadly)) return TideKit.Goto(sinkCell, LocomotionUrgency.Jog, 900);
                    return TideKit.Wait(240);
                case Fight:
                    if (TideKit.OnMap(fightWith, map) && !fightWith.Downed && Body.CanReach(fightWith, PathEndMode.Touch, Danger.Deadly))
                    {
                        Job fight = TideKit.Attack(fightWith, 400);
                        fight.killIncappedTarget = false;      // it fights until they drop, then sinks (TickInterval, Fight)
                        return fight;
                    }
                    return null;
            }
            return null;   // idle: drift near home water
        }

        // ------------------------------------------------------------------ being hurt
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            Pawn by = dinfo.Instigator as Pawn;
            switch (state)
            {
                case Grip: gripDamage += amount; return;
                case Eat: rage += amount; if (rage >= 25f) Enrage(by); return;       // it does not stop eating for a scratch
                case Idle: case Feed: case Hunt: rage += amount; if (rage >= 6f) Enrage(by); return;
                case Ram: Enrage(by); return;
            }
        }

        void Enrage(Pawn by)
        {
            rage = 0f;
            if (by == null || by.Dead || !by.Spawned || by == Body) return;
            EndChew();
            food = null; hull = null;
            TideKit.MakeHostile(Body);
            TideKit.Play("OS_Tide_Gorge_Roar", Body);
            state = Fight; fightWith = by; stateUntil = Now + 1500;
        }

        public override void OnDowned() { EndChew(); Release(true); }
        public override void OnDespawned(Map map) { EndChew(); }

        public override void OnSpawned(bool respawningAfterLoad)
        {
            if (respawningAfterLoad || !comp.arrived) return;
            // out of containment, starved: straight into the silence
            hunger = 1f; state = Hunt; victim = null; food = null; nextScan = Now;
        }

        // Its idle call must not break the silence.
        void HushCalls()
        {
            if (Body.caller == null) return;
            if (!callTicksLooked) { callTicksLooked = true; callTicks = AccessTools.Field(typeof(Pawn_CallTracker), "ticksToNextCall"); }
            if (callTicks != null) { try { callTicks.SetValue(Body.caller, 900); } catch (Exception) { callTicks = null; } }
        }

        // ------------------------------------------------------------------ the offering platform
        public override string ServiceLabel { get { return "Feed it (18 raw meat)"; } }

        public override bool Pay(ShoreStation at, int reply)
        {
            return TideKit.TakeNear(at, t => t.def.IsMeat, 18, "raw meat");
        }

        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            Release(false);
            food = null; hull = null; fightWith = null;
            TideKit.MakeNeutral(Body);
            hunger = 0f;
            comp.Settle(24);
            // it eats the offering where it lies, loudly, and harmlessly
            state = Eat; bites = 0; bitesLeft = 12; hungerPerBite = 0f; meatStack = false;
            return true;
        }

        // ------------------------------------------------------------------ its body (LongBody)
        // Eating swells it; it lies high in the water while it eats or holds someone, low while it hunts.
        public override void BodyPose(BodyPose pose)
        {
            HediffDef gorged = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Gorge_Gorged");
            Hediff h = gorged == null || Body.health == null ? null : Body.health.hediffSet.GetFirstHediffOfDef(gorged);
            pose.swell = h == null ? 0f : Mathf.Clamp01(h.Severity);
            pose.surfaced = state == Eat || state == Grip || state == Fight ? 0.85f : state == Hunt || state == Sink ? 0.22f : 0.5f;
        }

        // ------------------------------------------------------------------ show
        public override string InspectExtra()
        {
            string s;
            switch (state)
            {
                case Feed: s = "Moving toward food."; break;
                case Eat: s = "Eating. Loudly."; break;
                case Hunt: s = "Silent."; break;
                case Grip: s = victim != null ? "It has " + victim.LabelShort + "." : "It has someone."; break;
                case Ram: s = "Ramming a hull."; break;
                case Sink: s = "Sinking back into deep water."; break;
                case Fight: s = "Enraged."; break;
                default: s = comp.Quiet ? "Fed. Digesting." : "Wallowing in the shallows."; break;
            }
            return s + " Hunger " + Mathf.RoundToInt(Mathf.Min(1f, hunger) * 100f) + "%.";
        }

        public override string MindContext(Pawn about)
        {
            return "A huge eel-like throat called the Gorge is in the water by the colony. While you can hear it eating it is busy; when the chewing stops, it is hunting anyone near the water.";
        }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref state, "state");
            Scribe_Values.Look(ref hunger, "hunger", 0.5f);
            Scribe_References.Look(ref food, "food");
            Scribe_References.Look(ref victim, "victim");
            Scribe_References.Look(ref hull, "hull");
            Scribe_References.Look(ref fightWith, "fightWith");
            Scribe_Values.Look(ref stateUntil, "stateUntil");
            Scribe_Values.Look(ref bitesLeft, "bitesLeft");
            Scribe_Values.Look(ref bites, "bites");
            Scribe_Values.Look(ref hungerPerBite, "hungerPerBite");
            Scribe_Values.Look(ref rage, "rage");
            Scribe_Values.Look(ref gripDamage, "gripDamage");
            Scribe_Values.Look(ref nextScan, "nextScan");
            Scribe_Values.Look(ref nextBite, "nextBite");
            Scribe_Values.Look(ref nextRam, "nextRam");
            Scribe_Values.Look(ref rams, "rams");
            Scribe_Values.Look(ref dragSteps, "dragSteps");
            Scribe_Values.Look(ref dragTo, "dragTo", IntVec3.Invalid);
            Scribe_Values.Look(ref lurkCell, "lurkCell", IntVec3.Invalid);
            Scribe_Values.Look(ref sinkCell, "sinkCell", IntVec3.Invalid);
            Scribe_Values.Look(ref meatStack, "meatStack");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                // a reference that did not survive the load: start the state over rather than act on nothing
                if (state == Grip && victim == null) state = Hunt;
                if (state == Ram && hull == null) state = Hunt;
                if (state == Fight && fightWith == null) state = Idle;
                if (state == Feed && food == null) state = Idle;
            }
        }
    }
}
