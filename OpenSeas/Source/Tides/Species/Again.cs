// The Again (ULTIMATE; cold cradle). It comes as a LARVA in a pile of split hides (race OS_Tide_Again): soft,
// clicking, harmless, unmoving, no faction. Over two days (slower in the cold, not at all while a cold cradle holds it)
// it moults into the ADULT (race OS_Tide_AgainAdult): big, hostile, an ambusher that lives in the water. The adult
// lurks offshore healing, picks someone standing near the water (its killer first, if it has one), comes in under the
// water, bursts out and attacks for a few seconds, then goes back out to heal and does it again an hour or two later.
// The rule: killing a free Again only teaches it a name. Every Again that dies off a holding platform leaves a MOULT
// (an item) on the shore; 18 hours later (cold slows it, deep cold stops it, a moult kept below -10 C for three days
// dies) a new larva crawls out of it, one generation stronger (hediff OS_Tide_Again_Generation: +20% damage dealt and
// -17% damage taken per generation), marking its killer. A generation that has a killer hunts that one first, and
// will come ashore for them if they stay away from the water. Capture (larva or downed adult) ends it; so does a
// moult frozen long enough. The moult lives in AgainMoult below; the larva and the adult share this one mind.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas.Tides.Species
{
    public class Again : TideBehaviour
    {
        public const string LarvaRace = "OS_Tide_Again", AdultKind = "OS_Tide_AgainAdult", LarvaKind = "OS_Tide_Again", MoultDef = "OS_Tide_AgainMoult";
        const int Lurk = 0, Stalk = 1, Strike = 2, Retreat = 3;

        public int generation;
        public Pawn mark;
        public string markName;
        float growth;                     // larva: 0..1, then it moults
        int phase = Lurk;                 // adult
        Pawn prey;
        int phaseUntil;
        int nextHunt = -1;
        int markInlandSince = -1;
        Pawn lastAttacker;
        int lastAttackTick = -999999;
        IntVec3 lurkCell = IntVec3.Invalid;
        bool spokeToMark;

        public bool IsLarva { get { return Body.def.defName == LarvaRace; } }
        bool MarkHere { get { return mark != null && TideKit.OnMap(mark, Map); } }
        string MarkName { get { return mark != null ? mark.LabelShort : (markName ?? "someone"); } }

        static HediffDef generationDef;
        static HediffDef GenerationDef { get { if (generationDef == null) generationDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Again_Generation"); return generationDef; } }

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            if (mark != null) markName = mark.LabelShort;
            if (IsLarva)
            {
                TideKit.MakeNeutral(Body);
                ApplyGeneration();
                return;
            }
            TideKit.MakeHostile(Body);
            ApplyGeneration();
            phase = Lurk;
            nextHunt = Now + Rand.Range(900, 2400);
            TideKit.Play("OS_Tide_Again_Roar", Body);
        }

        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatBig; }

        public override string ArrivalLetterText()
        {
            if (IsLarva)
                return "A pile of split hides has washed into the shallows. Something soft is curled up inside it, clicking quietly to itself.\n\n"
                    + "Every hide in the pile is torn in a different place, and every tear is a killing wound, long healed. Whatever made the wounds "
                    + "did not finish the job.\n\nIt is small now. It will not stay small.";
            return "Something large has come up out of the water, wearing a shell of old hides. It is hungry and it is patient, and it stays where "
                + "the water is.";
        }

        void ApplyGeneration()
        {
            HediffDef d = GenerationDef;
            if (d == null || generation <= 0) return;
            Hediff h = Body.health.hediffSet.GetFirstHediffOfDef(d, false);
            if (h == null) h = Body.health.AddHediff(d, null, null, null);
            if (h != null) h.Severity = Mathf.Min(generation, 8);
        }

        public override void OnSpawned(bool respawningAfterLoad)
        {
            if (respawningAfterLoad || !comp.arrived) return;
            if (IsLarva) TideKit.MakeNeutral(Body);
            else { phase = Lurk; lurkCell = IntVec3.Invalid; prey = null; }   // back from a platform: it starts over, in the water
        }

        // ------------------------------------------------------------------ the mind
        public override void TickInterval()
        {
            if (!Body.Spawned || Map == null) return;
            if (IsLarva) TickLarva();
            else TickAdult();
        }

        public override Job TryGiveJob()
        {
            if (IsLarva) return TideKit.Wait(300);   // it stays put in its hides
            // anyone hitting it up close gets hit back first
            if (lastAttacker != null && Now - lastAttackTick < 180 && lastAttacker.Spawned && !lastAttacker.Downed
                && lastAttacker.Map == Map && lastAttacker.Position.InHorDistOf(Body.Position, 2.5f) && !comp.Quiet)
                return AttackJob(lastAttacker);
            switch (phase)
            {
                case Stalk: return StalkJob();
                case Strike: return Valid(prey) ? AttackJob(prey) : LurkJob();
                default: return LurkJob();
            }
        }

        // ------------------------------------------------------------------ larva
        void TickLarva()
        {
            if (TideKit.Hostile(Body)) TideKit.MakeNeutral(Body);   // a larva never fights
            float f = comp.Quiet ? 0f : ColdFactor(Body.AmbientTemperature);
            growth += 60f / (2f * Day) * f;
            if (growth >= 1f) { MoultIntoAdult(); return; }
            if (TideTime.Due(Body, 1200) && MarkHere && mark.Position.InHorDistOf(Body.Position, 14f) && TideKit.CanSee(mark))
            {
                TideKit.Sanity(mark, -0.01f);
                if (!spokeToMark) { spokeToMark = true; TideKit.Say(Body, "(it turns toward " + mark.LabelShort + ")", false, TideKit.Voice); }
            }
            if (growth > 0.75f && TideTime.Due(Body, 900)) TideKit.Play("OS_Tide_Again_Crackle", Body);
        }

        // 1 at 10 C and above, almost nothing at -15 C.
        public static float ColdFactor(float t)
        {
            if (t >= 10f) return 1f;
            if (t <= -15f) return 0.05f;
            return Mathf.Lerp(0.05f, 1f, (t + 15f) / 25f);
        }

        void MoultIntoAdult()
        {
            Map map = Map;
            IntVec3 at = Body.Position;
            PawnKindDef kind = DefDatabase<PawnKindDef>.GetNamedSilentFail(AdultKind);
            if (kind == null) { growth = 0.99f; return; }
            Pawn adult = PawnGenerator.GeneratePawn(kind, null);
            GenSpawn.Spawn(adult, at, map);
            TideEntity ac = adult.TryGetComp<TideEntity>();
            if (ac != null)
            {
                ac.groupId = comp.groupId;
                ac.home = comp.home.IsValid ? comp.home : at;
                Again ab = ac.Behaviour as Again;
                if (ab != null) { ab.generation = generation; ab.mark = mark; ab.markName = markName; }
                ac.Arrive();
            }
            TideKit.Play("OS_Tide_Again_Split", adult);
            ThingDef slime = DefDatabase<ThingDef>.GetNamedSilentFail("Filth_Slime");
            if (slime != null) FilthMaker.TryMakeFilth(at, map, slime, 4, FilthSourceFlags.None, true);
            if (at.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(at.ToVector3Shifted(), map, 3f, 4f);
            string text = "The hides have split. What climbed out of them is much bigger than what went in, and it has gone into the water.\n\n"
                + "It will come out of the water for whoever stands too close to it.";
            if (mark != null && !mark.Dead) text += "\n\nIt remembers " + MarkName + ".";
            Find.LetterStack.ReceiveLetter("The Again has moulted", text, LetterDefOf.ThreatBig, new LookTargets(adult));
            foreach (Pawn p in TideKit.Colonists(map))
                if (TideKit.CanSee(p) && p.Position.InHorDistOf(at, 25f)) TideKit.Sanity(p, -0.03f);
            Body.Destroy(DestroyMode.Vanish);   // the larva is gone into the adult: no moult, no corpse
        }

        // ------------------------------------------------------------------ adult
        void TickAdult()
        {
            if (comp.Quiet && comp.station != null && !comp.station.Powered && comp.station.def.defName.Contains("Cradle")) comp.quietUntil = Now;     // the cradle lost power: the chill is gone (as the Crew)
            if (comp.Quiet)
            {
                if (TideKit.Hostile(Body)) TideKit.MakeNeutral(Body);   // chilled: dormant out in the water
                if (phase != Lurk) { phase = Lurk; prey = null; lurkCell = IntVec3.Invalid; }
            }
            else if (!TideKit.Hostile(Body)) TideKit.MakeHostile(Body);
            if (TideKit.IsWater(Body.Position, Map)) Regenerate(phase == Lurk ? 1.5f : 0.4f);
            if (comp.Quiet) return;

            if (MarkHere && !TideKit.ByWater(mark.Position, Map, 5)) { if (markInlandSince < 0) markInlandSince = Now; }
            else markInlandSince = -1;

            switch (phase)
            {
                case Lurk:
                    if (nextHunt < 0) nextHunt = Now + Rand.Range(900, 2400);
                    if (Now < nextHunt) break;
                    prey = ChoosePrey();
                    if (prey == null) { nextHunt = Now + 900; break; }
                    phase = Stalk;
                    phaseUntil = Now + 4000;
                    TideKit.Force(Body, StalkJob());
                    break;
                case Stalk:
                    if (!Valid(prey) || Now > phaseUntil) { GoBack(false); break; }
                    bool hunted = prey == mark;
                    bool byWater = TideKit.ByWater(prey.Position, Map, 5);
                    if (!byWater && !hunted) { prey = ChoosePrey(); if (prey == null) GoBack(false); break; }
                    bool ashore = hunted && markInlandSince >= 0 && Now - markInlandSince > Hour;   // it will not wait for its killer forever
                    if (prey.Position.InHorDistOf(Body.Position, 10f) && (byWater || ashore)) { DoStrike(); break; }
                    if (ashore && Body.CurJobDef != JobDefOf.AttackMelee) DoStrike();
                    break;
                case Strike:
                    if (!Valid(prey) || Now > phaseUntil || Body.health.summaryHealth.SummaryHealthPercent < 0.45f) { GoBack(true); break; }
                    if (prey != mark && prey.Downed) { GoBack(true); break; }
                    if (Body.CurJobDef != JobDefOf.AttackMelee) TideKit.Force(Body, AttackJob(prey));
                    break;
                case Retreat:
                    if (Now > phaseUntil || (TideKit.IsWater(Body.Position, Map) && TideKit.DistanceToLand(Map, Body.Position) >= 6))
                    {
                        phase = Lurk;
                        nextHunt = Now + Rand.Range(Hour, 2 * Hour);
                    }
                    break;
            }
        }

        bool Valid(Pawn p) { return p != null && !p.Dead && p.Spawned && p.Map == Map && Bands.InSea(Map, p.Position) && (!p.Downed || p == mark); }

        // Its killer if it is here; else whoever of the colony stands nearest it close to the water.
        Pawn ChoosePrey()
        {
            if (MarkHere && !mark.Downed) return mark;
            Pawn best = null;
            float bd = 60f * 60f;
            foreach (Pawn p in TideKit.PlayerPawns(Map))
            {
                if (p.Downed || TideIntegration.IsTide(p)) continue;
                float d = (p.Position - Body.Position).LengthHorizontalSquared;
                if (d >= bd || !TideKit.ByWater(p.Position, Map, 5)) continue;
                if (!Body.CanReach(p, PathEndMode.Touch, Danger.Deadly)) continue;
                best = p;
                bd = d;
            }
            return best;
        }

        void DoStrike()
        {
            phase = Strike;
            phaseUntil = Now + (prey == mark ? 1800 : 900);
            TideKit.Play("OS_Tide_Again_Surface", Body);
            if (Body.Position.ShouldSpawnMotesAt(Map)) FleckMaker.WaterSplash(Body.DrawPos, Map, 3.5f, 6f);
            // it comes out of the water with all of its weight: whoever stands where it lands is thrown down
            foreach (Pawn near in new List<Pawn>(Map.mapPawns.AllPawnsSpawned))
            {
                if (near == Body || near.Dead || near.TryGetComp<TideEntity>() != null || Mover.IsVehicle(near)) continue;
                if (comp.Long != null ? comp.Long.DistanceTo(near.Position) > 2.2f : !near.Position.InHorDistOf(Body.Position, 2.5f)) continue;
                TideKit.Hurt(near, Rand.Range(5f, 9f), Body, DamageDefOf.Blunt);
                if (!near.Dead) TideKit.Stun(near, 80, Body);
            }
            if (prey == mark)
            {
                string[] lines = { MarkName + ". Again.", "I remember your hands, " + MarkName + ".", "You did this, " + MarkName + ".", "Again, " + MarkName + ". Again." };
                TideKit.Say(Body, lines[Rand.Range(0, lines.Length)], true, TideKit.Threat);
                TideKit.Sanity(mark, -0.04f);
            }
            foreach (Pawn p in TideKit.Colonists(Map))
                if (p != prey && TideKit.CanSee(p) && p.Position.InHorDistOf(Body.Position, 20f)) TideKit.Sanity(p, -0.015f);
            TideKit.Force(Body, AttackJob(prey));
        }

        void GoBack(bool roar)
        {
            phase = Retreat;
            phaseUntil = Now + 1500;
            prey = null;
            lurkCell = LurkCell();
            if (roar) TideKit.Play("OS_Tide_Again_Roar", Body);
            if (lurkCell.IsValid) TideKit.Force(Body, TideKit.Goto(lurkCell, LocomotionUrgency.Sprint, 1500));
        }

        IntVec3 LurkCell()
        {
            IntVec3 from = comp.home.IsValid && comp.home.InBounds(Map) ? comp.home : Body.Position;
            IntVec3 c = TideKit.Offshore(Map, from, 8, 30);
            if (!c.IsValid) c = TideKit.Offshore(Map, Body.Position, 6, 56);
            if (!c.IsValid) c = TideKit.NearestWater(Map, Body.Position, 56, false);
            if (c.IsValid && !Body.CanReach(c, PathEndMode.OnCell, Danger.Deadly))
            {
                IntVec3 alt;
                if (TideKit.TryWaterCellNear(Map, c, 10, Body, out alt)) c = alt;
                else c = IntVec3.Invalid;
            }
            return c;
        }

        Job LurkJob()
        {
            if (!lurkCell.IsValid || !TideKit.IsWater(lurkCell, Map)) lurkCell = LurkCell();
            if (lurkCell.IsValid && !Body.Position.InHorDistOf(lurkCell, 3f))
                return TideKit.Goto(lurkCell, phase == Retreat ? LocomotionUrgency.Sprint : LocomotionUrgency.Walk, 1500);
            return TideKit.Wait(300);
        }

        Job StalkJob()
        {
            if (!Valid(prey)) return LurkJob();
            IntVec3 c = TideKit.NearestWater(Map, prey.Position, 10, false);
            if (c.IsValid && c.InHorDistOf(Body.Position, 1.5f)) c = IntVec3.Invalid;
            if (!c.IsValid || !Body.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) c = TideKit.NearestShore(Map, prey.Position, 30);
            if (!c.IsValid) return AttackJob(prey);
            // Already on that bank (a Goto to its own cell ends at once and loops the think tree), or it cannot get
            // there: it waits at the edge of the water for TickAdult to decide the strike.
            if (Body.Position.InHorDistOf(c, 1.5f) || !Body.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) return TideKit.Wait(90);
            return TideKit.Goto(c, LocomotionUrgency.Jog, 600);
        }

        Job AttackJob(Pawn target)
        {
            Job j = JobMaker.MakeJob(JobDefOf.AttackMelee, target);
            j.killIncappedTarget = target == mark;
            j.canBashDoors = target == mark;
            j.locomotionUrgency = LocomotionUrgency.Sprint;
            j.expiryInterval = 600;
            j.checkOverrideOnExpire = true;
            return j;
        }

        void Regenerate(float hp)
        {
            foreach (Hediff h in Body.health.hediffSet.hediffs)
            {
                Hediff_Injury inj = h as Hediff_Injury;
                if (inj == null || inj.IsPermanent()) continue;
                inj.Heal(hp);
                return;
            }
        }

        // ------------------------------------------------------------------ harm and death
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            Pawn by = dinfo.Instigator as Pawn;
            if (by == null || by == Body) return;
            lastAttacker = by;
            lastAttackTick = Now;
            if (!IsLarva && comp.Quiet && Body.Spawned)   // a chilled adult does not stay asleep when it is cut
            {
                comp.quietUntil = Now;
                TideKit.MakeHostile(Body);
                TideKit.Play("OS_Tide_Again_Roar", Body);
            }
        }

        public override void OnKilled(Map map, DamageInfo? dinfo)
        {
            if (map == null) return;
            CompHoldingPlatformTarget held = Body.TryGetComp<CompHoldingPlatformTarget>();
            if (Body.ParentHolder is Building_HoldingPlatform || (held != null && held.CurrentlyHeldOnPlatform))
            {
                Messages.Message("The Again died on the platform. Nothing moves in the hides this time.", MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            Pawn killer = dinfo.HasValue ? dinfo.Value.Instigator as Pawn : null;
            if ((killer == null || killer == Body) && lastAttacker != null && Now - lastAttackTick < 2 * Hour) killer = lastAttacker;
            if (killer != null && (killer.Dead || TideIntegration.IsTide(killer))) killer = null;
            if (killer == null && mark != null && !mark.Dead) killer = mark;
            SpawnMoult(map, Body.Position, generation + 1, killer);
        }

        void SpawnMoult(Map map, IntVec3 at, int gen, Pawn killer)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(MoultDef);
            if (def == null) return;
            AgainMoult m = ThingMaker.MakeThing(def) as AgainMoult;
            if (m == null) return;
            m.generation = Mathf.Min(gen, 8);
            m.killer = killer;
            m.killerName = killer != null ? killer.LabelShort : null;
            m.groupId = comp.groupId;
            IntVec3 cell = at;
            if (!at.InBounds(map) || !at.Standable(map) || TideKit.IsDeep(at, map))
            {
                IntVec3 shore = TideKit.NearestShore(map, at, 30);
                if (shore.IsValid) cell = shore;
            }
            if (!cell.InBounds(map)) cell = TideArrival.Shore(map);
            if (!cell.IsValid) return;
            if (!GenPlace.TryPlaceThing(m, cell, map, ThingPlaceMode.Near, null, null, null, 1)) return;
            TideKit.Play("OS_Tide_Again_Crackle", m.Position, map);
            string text = (IsLarva ? "The larva is dead. " : "The Again is dead. ")
                + "What it leaves behind is not a corpse but a hide, split down the back, and something smaller is already moving inside it.\n\n"
                + (killer != null ? "It will remember " + killer.LabelShort + ". " : "")
                + "It will hatch in about eighteen hours. Cold slows it.";
            Find.LetterStack.ReceiveLetter(gen <= 1 ? "It comes back" : "It comes back again", text, LetterDefOf.ThreatBig, new LookTargets(m));
            if (killer != null && killer.Spawned) TideKit.Sanity(killer, -0.04f);
        }

        // ------------------------------------------------------------------ the cold cradle
        public override string ServiceLabel { get { return "Chill it in the cradle (36 h)"; } }

        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            comp.Settle(36);
            if (!IsLarva) { phase = Lurk; prey = null; lurkCell = IntVec3.Invalid; TideKit.MakeNeutral(Body); }
            TideKit.Say(Body, IsLarva ? "(the clicking slows)" : "(it sinks, slow with cold)", false, TideKit.Voice);
            return true;
        }

        // ------------------------------------------------------------------ UI
        public override string InspectExtra()
        {
            string s = generation > 0 ? "Generation " + (generation + 1) + "." : "First generation.";
            if (mark != null) s += " It remembers " + MarkName + (mark.Dead ? " (dead)." : ".");
            if (IsLarva)
            {
                float f = comp.Quiet ? 0f : ColdFactor(Body.Spawned ? Body.AmbientTemperature : 20f);
                s += "\nMoulting: " + Mathf.RoundToInt(growth * 100f) + "%";
                if (f < 0.99f) s += " (slowed by cold: x" + f.ToString("0.00") + ")";
                return s;
            }
            if (phase == Stalk && prey != null) s += "\nIt is coming for " + prey.LabelShort + ".";
            else if (phase == Strike && prey != null) s += "\nIt is attacking " + prey.LabelShort + ".";
            else if (phase == Retreat) s += "\nIt is going back into the water to heal.";
            return s;
        }

        public override IEnumerable<Gizmo> Gizmos()
        {
            if (!Prefs.DevMode) yield break;
            if (IsLarva) yield return new Command_Action { defaultLabel = "DEV: moult now", icon = Body.def.uiIcon, action = delegate { growth = 1f; } };
            else yield return new Command_Action { defaultLabel = "DEV: hunt now", icon = Body.def.uiIcon, action = delegate { phase = Lurk; nextHunt = Now; } };
        }

        public override string MindContext(Pawn about)
        {
            if (about != null && about == mark) return "The Again (a sea thing that comes back each time it is killed) remembers that you killed it. It hunts you first.";
            return null;
        }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref generation, "generation");
            Scribe_References.Look(ref mark, "mark");
            Scribe_Values.Look(ref markName, "markName");
            Scribe_Values.Look(ref growth, "growth");
            Scribe_Values.Look(ref phase, "phase", Lurk);
            Scribe_References.Look(ref prey, "prey");
            Scribe_Values.Look(ref phaseUntil, "phaseUntil");
            Scribe_Values.Look(ref nextHunt, "nextHunt", -1);
            Scribe_Values.Look(ref markInlandSince, "markInlandSince", -1);
            Scribe_References.Look(ref lastAttacker, "lastAttacker");
            Scribe_Values.Look(ref lastAttackTick, "lastAttackTick", -999999);
            Scribe_Values.Look(ref lurkCell, "lurkCell", IntVec3.Invalid);
            Scribe_Values.Look(ref spokeToMark, "spokeToMark");
        }
    }

    // ------------------------------------------------------------------ the moult
    // An empty-looking hide that is not empty. An item: it can be hauled (into a freezer, for instance). It ticks rarely,
    // hatches a larva after 18 h of warmth, crackles as it nears, and dies if it is kept below -10 C for three days.
    public class AgainMoult : ThingWithComps
    {
        public const float HatchTicks = 18f * 2500f;
        public const int FrozenDeathTicks = 3 * 60000;
        public int generation = 1;
        public Pawn killer;
        public string killerName;
        public int groupId = -1;
        float progress;
        int frozenTicks;

        public override void TickRare()
        {
            base.TickRare();
            Map map = MapHeld;
            if (map == null) return;
            float t = AmbientTemperature;
            progress += 250f / HatchTicks * Again.ColdFactor(t);
            if (t <= -10f) frozenTicks += 250;
            else frozenTicks = Math.Max(0, frozenTicks - 125);
            if (frozenTicks >= FrozenDeathTicks) { Die(map); return; }
            if (progress >= 1f) { Hatch(map); return; }
            if (progress > 0.6f && Spawned && Rand.Chance(0.12f)) TideKit.Play("OS_Tide_Again_Crackle", Position, map);
        }

        void Hatch(Map map)
        {
            IntVec3 at = PositionHeld;
            PawnKindDef kind = DefDatabase<PawnKindDef>.GetNamedSilentFail(Again.LarvaKind);
            if (kind == null || !at.InBounds(map)) { progress = 0.95f; return; }
            if (!at.Walkable(map))
            {
                IntVec3 alt;
                if (!CellFinder.TryFindRandomCellNear(at, map, 4, c => c.Walkable(map), out alt)) { progress = 0.95f; return; }
                at = alt;
            }
            Pawn larva = PawnGenerator.GeneratePawn(kind, null);
            GenSpawn.Spawn(larva, at, map);
            TideEntity tc = larva.TryGetComp<TideEntity>();
            if (tc != null)
            {
                tc.groupId = groupId >= 0 ? groupId : TideKit.NewGroup();
                tc.home = TideKit.NearestWater(map, at, 40, false);
                if (!tc.home.IsValid) tc.home = at;
                Again b = tc.Behaviour as Again;
                if (b != null) { b.generation = generation; b.mark = killer != null && !killer.Dead ? killer : null; b.markName = killerName; }
                tc.Arrive();
            }
            TideKit.Play("OS_Tide_Again_Split", larva);
            ThingDef slime = DefDatabase<ThingDef>.GetNamedSilentFail("Filth_Slime");
            if (slime != null) FilthMaker.TryMakeFilth(at, map, slime, 3, FilthSourceFlags.None, true);
            string who = killer != null && !killer.Dead ? killer.LabelShort : null;
            Find.LetterStack.ReceiveLetter("The moult has opened",
                "Something small and wet has climbed out of the moult. There is a fresh seam on it, exactly where the old wound was.\n\n"
                + (who != null ? "It turned toward " + who + " first. " : "") + "It will grow. This time it will grow faster, and it will be stronger.",
                LetterDefOf.ThreatBig, new LookTargets(larva));
            if (killer != null && !killer.Dead && killer.Spawned)
            {
                TideKit.Thought(killer, "OS_Tide_Again_Remembered");
                TideKit.Sanity(killer, -0.05f);
            }
            Destroy(DestroyMode.Vanish);
        }

        void Die(Map map)
        {
            Messages.Message("The moult has frozen through. Whatever was inside has stopped moving.", new LookTargets(new TargetInfo(PositionHeld, map)), MessageTypeDefOf.PositiveEvent, false);
            Destroy(DestroyMode.Vanish);
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            string mine = "Generation " + (generation + 1) + (killerName != null ? ". It remembers " + killerName + "." : ".");
            float t = MapHeld != null ? AmbientTemperature : 20f;
            float f = Again.ColdFactor(t);
            mine += "\nHatching: " + Mathf.RoundToInt(Mathf.Clamp01(progress) * 100f) + "%";
            if (f < 0.99f) mine += " (cold: x" + f.ToString("0.00") + ")";
            if (frozenTicks > 0) mine += "\nFrozen through: " + Mathf.RoundToInt(100f * frozenTicks / (float)FrozenDeathTicks) + "%";
            return s.NullOrEmpty() ? mine : s + "\n" + mine;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref generation, "generation", 1);
            Scribe_References.Look(ref killer, "killer");
            Scribe_Values.Look(ref killerName, "killerName");
            Scribe_Values.Look(ref groupId, "groupId", -1);
            Scribe_Values.Look(ref progress, "progress");
            Scribe_Values.Look(ref frozenTicks, "frozenTicks");
        }
    }
}
