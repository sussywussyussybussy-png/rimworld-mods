// More powers of the favored.
//  - Tidal Step: dissolve into the water and surge out of it somewhere else, shoving away whatever is near.
//  - Call of the Deep: a predator of the sea (shark, orca... whatever lives in these waters) rises to fight at your
//    side for half a day, then returns to the depths.
//  - Riptide Lash: a whip of water seizes someone and drags them across the water to you, stunned.
//  - Breath of the Sea: share a lesser favor with allies near you for a day - no drowning, waves pass them by, and
//    they move fast in water.
//  - Rogue Wave: a towering wall of water launched from behind you, sweeping everything in its path along.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class CompProperties_TidalStep : CompProperties_AbilityEffect { public CompProperties_TidalStep() { compClass = typeof(CompAbilityEffect_TidalStep); } }
    public class CompProperties_CallOfTheDeep : CompProperties_AbilityEffect { public CompProperties_CallOfTheDeep() { compClass = typeof(CompAbilityEffect_CallOfTheDeep); } }
    public class CompProperties_RiptideLash : CompProperties_AbilityEffect { public CompProperties_RiptideLash() { compClass = typeof(CompAbilityEffect_RiptideLash); } }
    public class CompProperties_BreathOfTheSea : CompProperties_AbilityEffect { public CompProperties_BreathOfTheSea() { compClass = typeof(CompAbilityEffect_BreathOfTheSea); } }
    public class CompProperties_RogueWave : CompProperties_AbilityEffect { public CompProperties_RogueWave() { compClass = typeof(CompAbilityEffect_RogueWave); } }

    public class CompAbilityEffect_TidalStep : CompAbilityEffect_Water
    {
        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            base.Apply(target, dest);
            Pawn p = parent.pawn;
            Map map = p.Map;
            IntVec3 to = Powers.Resolve(map, target.Cell);
            IntVec3 from = p.Position;
            Splash(map, from, 6);
            if (!Mover.Teleport(p, to))
            {
                IntVec3 near;
                if (CellFinder.TryFindRandomCellNear(to, map, 3, c => Powers.IsWater(c, map) && map.pathing.For(p).pathGrid.Walkable(c), out near)) Mover.Teleport(p, near);
            }
            Splash(map, p.Position, 10);
            Powers.Play("OS_Leviathan_Splash", map);
            foreach (Thing t in new List<Thing>(GenRadial.RadialDistinctThingsAround(p.Position, map, 2.9f, true)))
            {
                if (t == p || !(t is Pawn) || Favor.Untouched(t) || LeviathanSea.IsPart(t)) continue;
                IntVec3 o = t.Position - p.Position;
                Mover.TryShove(t, Mover.StepFor(new Vector2(o.x, o.z)), 3, true);
            }
        }

        public static void Splash(Map map, IntVec3 c, int n)
        {
            for (int i = 0; i < n; i++)
            {
                Vector3 at = c.ToVector3Shifted() + new Vector3(Rand.Range(-1.5f, 1.5f), 0f, Rand.Range(-1.5f, 1.5f));
                IntVec3 ac = at.ToIntVec3();
                if (ac.InBounds(map) && ac.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(at, map, Rand.Range(1.5f, 3f), Rand.Range(3f, 6f));
            }
        }
    }

    public class CompAbilityEffect_CallOfTheDeep : CompAbilityEffect_Water
    {
        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            base.Apply(target, dest);
            Pawn caster = parent.pawn;
            Map map = caster.Map;
            IntVec3 at = Powers.Resolve(map, target.Cell);
            float lat = Sea.Latitude(map), temp = map.mapTemperature.OutdoorTemp;
            // A predator of these waters: uncommon visitors first (sharks, orcas), else any that fits.
            var options = new List<SeaLifeEntry>();
            foreach (SeaLifeEntry e in SeaLife.Entries)
                if (!e.shore && e.tier != SurfaceTier.Legendary && e.kind.race.race.predator && e.Fits(map, lat, temp, true)) options.Add(e);
            if (options.Count == 0)
                foreach (SeaLifeEntry e in SeaLife.Entries) if (!e.shore && e.tier != SurfaceTier.Legendary && e.kind.race.race.predator) options.Add(e);
            SeaLifeEntry pick;
            if (!options.TryRandomElementByWeight(e => (e.tier == SurfaceTier.Uncommon ? 3f : 1f) * e.kind.race.race.baseBodySize, out pick))
            {
                Messages.Message("Nothing in these waters answers.", caster, MessageTypeDefOf.RejectInput, false);
                return;
            }
            Pawn beast;
            try { beast = PawnGenerator.GeneratePawn(pick.kind, Faction.OfPlayer); }
            catch (Exception ex) { Log.Warning("[Open Seas] Call of the Deep could not make a " + pick.kind.defName + ": " + ex.Message); return; }
            Surfacing.MarkUp(beast, true);                       // keeps to the water, breathes there
            GenSpawn.Spawn(beast, at, map);
            CompAbilityEffect_TidalStep.Splash(map, at, 10);
            Powers.Play("OS_Leviathan_Splash", map);
            if (beast.training != null)
            {
                foreach (TrainableDef td in DefDatabase<TrainableDef>.AllDefsListForReading)
                    if (beast.training.CanAssignToTrain(td).Accepted) { try { beast.training.Train(td, caster, true); } catch { } }
            }
            if (beast.playerSettings != null)
            {
                beast.playerSettings.Master = caster;
                beast.playerSettings.followDrafted = true;
                beast.playerSettings.followFieldwork = true;
            }
            Events ev = Events.For(map);
            if (ev != null) { ev.summoned.Add(beast); ev.summonedUntil.Add(Find.TickManager.TicksGame + 30000); }
            Messages.Message("A " + beast.LabelNoCount + " rises from the deep to fight beside " + caster.LabelShort + ".", beast, MessageTypeDefOf.PositiveEvent, false);
        }

        // Called every 45 ticks: the called beasts go out and fight. Each one picks the nearest enemy (whoever is
        // attacking its master first) within reach and goes for it; with nobody to fight, it stays near its master.
        public static void Hunt(Events ev)
        {
            for (int i = 0; i < ev.summoned.Count; i++)
            {
                Pawn p = ev.summoned[i];
                if (p == null || !p.Spawned || p.Dead || p.Downed || p.jobs == null) continue;
                if (p.InMentalState) continue;
                Job cur = p.CurJob;
                if (cur != null && cur.def == JobDefOf.AttackMelee && Foe(p, cur.targetA.Thing)) continue;
                Pawn master = p.playerSettings != null ? p.playerSettings.Master : null;
                Thing foe = PickFoe(p, master);
                if (foe != null)
                {
                    Job j = JobMaker.MakeJob(JobDefOf.AttackMelee, foe);
                    j.killIncappedTarget = false;
                    j.expiryInterval = 900;
                    j.checkOverrideOnExpire = true;
                    j.collideWithPawns = true;
                    p.jobs.StartJob(j, JobCondition.InterruptForced, null, false, true);
                    continue;
                }
                if (master != null && master.Spawned && master.Map == p.Map && !p.Position.InHorDistOf(master.Position, 9f)
                    && (cur == null || cur.def != JobDefOf.Goto))
                {
                    IntVec3 near = CellFinder.RandomClosewalkCellNear(master.Position, p.Map, 4, c => c.Standable(p.Map));
                    if (p.CanReach(near, PathEndMode.OnCell, Danger.Deadly))
                    {
                        Job g = JobMaker.MakeJob(JobDefOf.Goto, near);
                        g.locomotionUrgency = LocomotionUrgency.Sprint;
                        g.expiryInterval = 400;
                        p.jobs.StartJob(g, JobCondition.InterruptForced, null, false, true);
                    }
                }
            }
        }

        static bool Foe(Pawn p, Thing t)
        {
            Pawn o = t as Pawn;
            return o != null && o.Spawned && !o.Dead && !o.Downed && o.Map == p.Map && o.HostileTo(Faction.OfPlayer);
        }

        static Thing PickFoe(Pawn p, Pawn master)
        {
            Thing best = null;
            float bd = float.MaxValue;
            foreach (Pawn o in p.Map.mapPawns.AllPawnsSpawned)
            {
                if (!Foe(p, o)) continue;
                float d = (o.Position - p.Position).LengthHorizontalSquared;
                if (d > 40f * 40f) continue;
                // Whoever is going for the master (or the beast) comes first.
                Thing tgt = o.CurJob != null ? o.CurJob.targetA.Thing : null;
                if (tgt != null && (tgt == master || tgt == p)) d *= 0.25f;
                if (o.def.race != null && o.def.race.Humanlike) d *= 0.8f;
                if (d >= bd) continue;
                if (!p.CanReach(o, PathEndMode.Touch, Danger.Deadly)) continue;
                bd = d; best = o;
            }
            return best;
        }

        // Called every 250 ticks: those whose time is up return to the depths.
        public static void Tick(Events ev)
        {
            int now = Find.TickManager.TicksGame;
            for (int i = ev.summoned.Count - 1; i >= 0; i--)
            {
                Pawn p = ev.summoned[i];
                if (p == null || p.Destroyed || p.Dead) { Drop(ev, i); continue; }
                if (now < ev.summonedUntil[i] || !p.Spawned || p.Downed) continue;
                if (p.Position.ShouldSpawnMotesAt(p.Map)) FleckMaker.WaterSplash(p.DrawPos, p.Map, 3f, 4f);
                Messages.Message("The " + p.LabelNoCount + " returns to the depths.", new LookTargets(p.Position, p.Map), MessageTypeDefOf.NeutralEvent, false);
                Surfacing.MarkUp(p, false);
                p.DeSpawn(DestroyMode.Vanish);
                if (!p.Destroyed) Find.WorldPawns.PassToWorld(p, RimWorld.Planet.PawnDiscardDecideMode.Discard);
                Drop(ev, i);
            }
        }

        static void Drop(Events ev, int i)
        {
            if (ev.summoned[i] != null) Surfacing.MarkUp(ev.summoned[i], false);
            ev.summoned.RemoveAt(i);
            ev.summonedUntil.RemoveAt(i);
        }
    }

    public class CompAbilityEffect_RiptideLash : CompAbilityEffect
    {
        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            base.Apply(target, dest);
            Pawn caster = parent.pawn;
            Pawn victim = target.Pawn;
            if (victim == null || !victim.Spawned || victim.Map != caster.Map) return;
            Map map = caster.Map;
            Powers.Play("OS_Leviathan_Splash", map);
            int cells = Mathf.Min(14, Mathf.Max(0, Mathf.RoundToInt((victim.Position - caster.Position).LengthHorizontal) - 1));
            for (int i = 0; i < cells && victim.Spawned; i++)
            {
                IntVec3 o = caster.Position - victim.Position;
                if (o.LengthHorizontalSquared <= 2) break;
                if (!Mover.TryShove(victim, Mover.StepFor(new Vector2(o.x, o.z)), 1, true)) break;
                if (victim.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(victim.DrawPos, map, 1.6f, 3f);
            }
            if (victim.Spawned && !victim.Dead)
            {
                if (victim.stances != null && victim.stances.stunner != null) victim.stances.stunner.StunFor(120, caster, false, true, false);
                if (victim.HostileTo(caster)) victim.TakeDamage(new DamageInfo(DamageDefOf.Blunt, 10f, 0f, -1f, caster));
            }
        }
    }

    public class CompAbilityEffect_BreathOfTheSea : CompAbilityEffect
    {
        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            base.Apply(target, dest);
            Pawn caster = parent.pawn;
            Map map = caster.Map;
            HediffDef def = DefDatabase<HediffDef>.GetNamedSilentFail("OS_TideBlessed");
            if (def == null) return;
            int n = 0;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (p == caster || p.Dead || Favor.Has(p) || p.Faction != caster.Faction) continue;
                if ((p.Position - caster.Position).LengthHorizontalSquared > 8 * 8) continue;
                Hediff h = p.health.hediffSet.GetFirstHediffOfDef(def);
                if (h != null) p.health.RemoveHediff(h);
                p.health.AddHediff(def);
                CompAbilityEffect_TidalStep.Splash(map, p.Position, 3);
                n++;
            }
            CompAbilityEffect_TidalStep.Splash(map, caster.Position, 6);
            Messages.Message(n > 0 ? caster.LabelShort + " shares the breath of the sea with " + n + " around " + caster.gender.GetObjective() + "."
                                   : "There is no one near to share the breath of the sea with.", caster, n > 0 ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
        }
    }

    public class CompAbilityEffect_RogueWave : CompAbilityEffect_Water
    {
        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            base.Apply(target, dest);
            Pawn caster = parent.pawn;
            Map map = caster.Map;
            Events ev = Events.For(map);
            if (ev == null) return;
            IntVec3 to = Powers.Resolve(map, target.Cell);
            Vector2 a = new Vector2(caster.Position.x + 0.5f, caster.Position.z + 0.5f), b = new Vector2(to.x + 0.5f, to.z + 0.5f);
            Vector2 d = b - a;
            if (d.sqrMagnitude < 1f) return;
            d.Normalize();
            float ang = Mathf.Atan2(d.y, d.x);
            Swell s = SwellSystem.SpawnFrom(ev, a - d * 2f, ang, 4, 14f);
            // the greatest wave there is: monstrous at its full size, and as heavy as the towering wave of call the swell
            s.widthStart = s.widthEnd = 26f;
            s.lengthStart = s.lengthEnd = 30f;
            s.mega = true;
            s.speed = 0.3f;
            s.power = true;
            Vector2 center = Bands.SeaCenter(map);
            s.endPos = Vector2.Dot(b - center, s.dir) + 8f;
            Powers.Play("OS_Leviathan_Roar", map);
            Powers.Shake(map, 3f);
        }
    }

    // Breath of the Sea: the lesser favor's upkeep - no drowning, no tiring, no pressure while it lasts.
    public class HediffCompProperties_TideBlessed : HediffCompProperties
    {
        public HediffCompProperties_TideBlessed() { compClass = typeof(HediffComp_TideBlessed); }
    }

    public class HediffComp_TideBlessed : HediffComp
    {
        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
            if (Pawn != null && Pawn.IsHashIntervalTick(60)) Favor.Cleanse(Pawn);
        }
    }
}
