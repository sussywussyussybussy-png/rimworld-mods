// The Beachcomber's pincer, as a weapon with more to it than a melee hit (Defs\CrabLoot.xml: OS_CrabPincer and the
// bearer's hediff, flyer and jobs below it). Built the same way as the Feeder's war hammer (Hammerfall, FeederLoot.cs):
// the weapon's comp gives its holder a hediff, and the hediff carries three commands, each with its own cooldown.
//
//   Clamp and hurl   - walk up to someone, rear the claw back and open it, lunge and close it on them (a deep cut),
//                      haul back, and throw them four to six tiles straight away; they land hard and lie stunned for
//                      a moment. Vehicles, the leviathans' bodies and anything bigger than a horse are only cut and
//                      stunned, not thrown.
//   Cavitation snap  - like the pistol shrimp: cock the claw open, then snap it shut so fast the water (or the air)
//                      bursts out of it in a jet thirteen tiles long. The jet runs out along its line, and everyone it
//                      reaches is knocked back and stunned as it passes; it stops at the first wall, which takes a
//                      heavy blow.
//   Scissor sweep    - open the claw and swing it right round: everyone within two and a half tiles is cut as it
//                      passes them, pushed back a step and staggered.
//
// Your own people, your guests and prisoners, and anyone not at war with you are spared the sweep and the jet (the
// one you aim the jet at is hit whatever they are). The hurl and the jet are ordered jobs: the holder walks into
// range first, winds up, then strikes. All of it scales with the holder's melee damage.
//
// How it looks is in CrabPincerFx.cs: the claw is drawn in two parts there, so that it really opens and shuts.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas
{
    // ------------------------------------------------------------------ the weapon's comp
    public class CompProperties_CrabPincer : CompProperties
    {
        public CompProperties_CrabPincer() { compClass = typeof(CompCrabPincer); }
    }

    public class CompCrabPincer : ThingComp
    {
        public override void Notify_Equipped(Pawn pawn) { base.Notify_Equipped(pawn); CrabPincer.Grant(pawn); }
        public override void Notify_Unequipped(Pawn pawn) { base.Notify_Unequipped(pawn); CrabPincer.Revoke(pawn); }
    }

    [StaticConstructorOnStartup]
    public static class CrabPincerTex
    {
        public static readonly Texture2D Hurl = ContentFinder<Texture2D>.Get("OpenSeas/Crab/PincerHurl", false) ?? BaseContent.BadTex;
        public static readonly Texture2D Snap = ContentFinder<Texture2D>.Get("OpenSeas/Crab/PincerSnap", false) ?? BaseContent.BadTex;
        public static readonly Texture2D Sweep = ContentFinder<Texture2D>.Get("OpenSeas/Crab/PincerSweep", false) ?? BaseContent.BadTex;
    }

    // ------------------------------------------------------------------ the holder's hediff: the three commands
    public class Hediff_CrabPincer : HediffWithComps
    {
        public int hurlReady, snapReady, sweepReady;

        public override bool ShouldRemove { get { return base.ShouldRemove || !CrabPincer.Holding(pawn); } }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref hurlReady, "hurlReady");
            Scribe_Values.Look(ref snapReady, "snapReady");
            Scribe_Values.Look(ref sweepReady, "sweepReady");
        }

        static string Wait(int ready)
        {
            int left = ready - Find.TickManager.TicksGame;
            return left > 0 ? "Not ready: " + Mathf.CeilToInt(left / 60f) + " s" : null;
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (pawn == null || !pawn.Spawned || pawn.Faction != Faction.OfPlayer || pawn.Downed || !CrabPincer.Holding(pawn)) yield break;
            Pawn me = pawn;
            bool busy = PincerFx.Sweeping(me);

            var hurl = new Command_Target
            {
                defaultLabel = "Clamp and hurl",
                defaultDesc = "Walk up to someone, close the claw on them and throw them four to six tiles straight away. The claw cuts deep; the landing stuns.\n\nVehicles, the leviathans and anything much bigger than a person are cut and stunned, but not thrown.",
                icon = CrabPincerTex.Hurl,
                targetingParams = new TargetingParameters { canTargetPawns = true, canTargetLocations = false, canTargetBuildings = false, validator = ti => ti.Thing != me },
                action = delegate(LocalTargetInfo t) { CrabPincer.Order(me, CrabPincer.HurlJob, t); }
            };
            string w = busy ? "Sweeping." : Wait(hurlReady);
            if (w != null) hurl.Disable(w);
            yield return hurl;

            var snap = new Command_Target
            {
                defaultLabel = "Cavitation snap",
                defaultDesc = "Snap the claw shut so fast that the water - or the air - bursts out of it: a jet thirteen tiles long. Everyone along it is knocked back and stunned, and the first wall it meets takes a heavy blow. The holder walks to within twelve tiles, with a clear line, first.\n\nYour own people and your allies are spared, unless you aim at them.",
                icon = CrabPincerTex.Snap,
                targetingParams = new TargetingParameters { canTargetLocations = true, canTargetPawns = true, canTargetBuildings = true, validator = ti => ti.Thing != me },
                action = delegate(LocalTargetInfo t) { CrabPincer.Order(me, CrabPincer.SnapJob, t); }
            };
            w = busy ? "Sweeping." : Wait(snapReady);
            if (w != null) snap.Disable(w);
            yield return snap;

            var sweep = new Command_Action
            {
                defaultLabel = "Scissor sweep",
                defaultDesc = "Open the claw wide and swing it right round: everyone within two and a half tiles is cut, pushed back a step and staggered.\n\nYour own people and your allies are spared.",
                icon = CrabPincerTex.Sweep,
                action = delegate { if (CrabPincer.Sweep(me)) sweepReady = Find.TickManager.TicksGame + CrabPincer.SweepCooldown; }
            };
            w = busy ? "Sweeping." : Wait(sweepReady);
            if (w != null) sweep.Disable(w);
            yield return sweep;
        }
    }

    // ------------------------------------------------------------------ the hurled victim's flight
    public class PincerHurlFlyer : PawnFlyer
    {
        public Pawn thrower;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref thrower, "thrower");
        }

        protected override void RespawnPawn()
        {
            Pawn p = FlyingPawn;
            base.RespawnPawn();
            try { if (p != null && p.Spawned && !p.Dead) CrabPincer.Land(p, thrower); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] pincer hurl landing: " + e, 81223210); }
        }
    }

    // ------------------------------------------------------------------ the hurl and the snap, as jobs
    // One driver for both (told apart by the job's def): walk into position, wind up facing the target, strike.
    //   hurl: wind up 22 ticks, lunge 4, clamp, haul back 9, throw, 10 more to finish the swing;
    //   snap: cock the claw 16 ticks, fire, 14 more for the recoil.
    public class JobDriver_PincerStrike : JobDriver
    {
        int reapproaches;

        bool IsHurl { get { return job.def.defName == CrabPincer.HurlJob; } }

        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref reapproaches, "reapproaches");
        }

        bool InPosition()
        {
            if (IsHurl) return TargetA.HasThing && TargetA.Thing.Spawned && pawn.CanReachImmediate(TargetA, PathEndMode.Touch);
            IntVec3 c = TargetA.Cell;
            if (!c.InBounds(pawn.Map)) return false;
            return (c - pawn.Position).LengthHorizontal <= CrabPincer.SnapRange && GenSight.LineOfSight(pawn.Position, c, pawn.Map);
        }

        float Aim()
        {
            Vector3 to = TargetA.HasThing ? TargetA.Thing.DrawPos : TargetA.Cell.ToVector3Shifted();
            return PincerFx.AngleTo(pawn.DrawPos, to);
        }

        // Standing and facing the target for a while (the parts of a strike between its moments).
        Toil Hold(string name, int ticks)
        {
            Toil t = ToilMaker.MakeToil(name);
            t.tickAction = delegate { pawn.rotationTracker.FaceTarget(TargetA); };
            t.defaultCompleteMode = ToilCompleteMode.Delay;
            t.defaultDuration = ticks;
            t.handlingFacing = true;
            return t;
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOn(delegate { return !CrabPincer.Holding(pawn); });
            if (IsHurl) this.FailOnDespawnedOrNull(TargetIndex.A);

            Toil approach = ToilMaker.MakeToil("PincerApproach");
            approach.initAction = delegate
            {
                if (InPosition()) { ReadyForNextToil(); return; }
                pawn.pather.StartPath(TargetA, PathEndMode.Touch);
            };
            approach.tickAction = delegate
            {
                try { if (InPosition()) { pawn.pather.StopDead(); ReadyForNextToil(); } }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] pincer approach: " + e, 81223211); }
            };
            approach.defaultCompleteMode = ToilCompleteMode.PatherArrival;
            yield return approach;

            Toil wind = ToilMaker.MakeToil("PincerWindUp");
            wind.initAction = delegate
            {
                pawn.rotationTracker.FaceTarget(TargetA);
                PincerFx.Start(pawn, IsHurl ? PincerFx.KHurlWind : PincerFx.KSnapWind, Aim());
                CrabPincer.Play("OS_Crab_Click", pawn.Map, 0.45f);
            };
            wind.tickAction = delegate
            {
                try
                {
                    pawn.rotationTracker.FaceTarget(TargetA);
                    PincerFx.Turn(pawn, Aim());
                    if (!InPosition())
                    {
                        PincerFx.Stop(pawn);
                        if (++reapproaches > 6) { EndJobWith(JobCondition.Incompletable); return; }
                        JumpToToil(approach);
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] pincer wind-up: " + e, 81223212); }
            };
            wind.defaultCompleteMode = ToilCompleteMode.Delay;
            wind.defaultDuration = IsHurl ? 22 : 16;
            wind.handlingFacing = true;
            yield return wind;

            if (IsHurl)
            {
                Toil lunge = Hold("PincerLunge", 4);
                lunge.initAction = delegate { PincerFx.Start(pawn, PincerFx.KHurlStrike, Aim()); };
                yield return lunge;

                Toil clamp = ToilMaker.MakeToil("PincerClamp");
                clamp.initAction = delegate
                {
                    bool done = false;
                    try { done = CrabPincer.Clamp(pawn, TargetA.Thing as Pawn); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] pincer clamp: " + e, 81223213); }
                    if (!done) { EndJobWith(JobCondition.Incompletable); return; }
                    Hediff_CrabPincer h = CrabPincer.BearerOf(pawn);
                    if (h != null) h.hurlReady = Find.TickManager.TicksGame + CrabPincer.HurlCooldown;
                };
                clamp.defaultCompleteMode = ToilCompleteMode.Instant;
                yield return clamp;

                yield return Hold("PincerHaul", 9);

                Toil hurl = ToilMaker.MakeToil("PincerThrow");
                hurl.initAction = delegate
                {
                    try { CrabPincer.Throw(pawn, TargetA.Thing as Pawn); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] pincer throw: " + e, 81223214); }
                };
                hurl.defaultCompleteMode = ToilCompleteMode.Instant;
                yield return hurl;

                yield return Hold("PincerFollowThrough", 10);
            }
            else
            {
                Toil fire = ToilMaker.MakeToil("PincerFire");
                fire.initAction = delegate
                {
                    bool done = false;
                    try { done = CrabPincer.Snap(pawn, TargetA); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] pincer snap: " + e, 81223215); }
                    if (!done) { EndJobWith(JobCondition.Incompletable); return; }
                    Hediff_CrabPincer h = CrabPincer.BearerOf(pawn);
                    if (h != null) h.snapReady = Find.TickManager.TicksGame + CrabPincer.SnapCooldown;
                };
                fire.defaultCompleteMode = ToilCompleteMode.Instant;
                yield return fire;

                Toil recoil = ToilMaker.MakeToil("PincerRecoil");
                recoil.defaultCompleteMode = ToilCompleteMode.Delay;
                recoil.defaultDuration = 14;
                recoil.handlingFacing = true;
                yield return recoil;
            }
        }
    }

    // ------------------------------------------------------------------ the attacks
    public static class CrabPincer
    {
        public const string HurlJob = "OS_PincerHurl", SnapJob = "OS_PincerSnap";
        public const int HurlCooldown = 900, SnapCooldown = 1200, SweepCooldown = 1500;
        public const float SnapRange = 12f, JetLength = 13f, JetWidth = 0.9f, SweepRadius = 2.6f;

        static HediffDef bearerDef;
        static StatDef meleeDmgStat;
        static bool lookedUpStat;

        static HediffDef BearerDef { get { if (bearerDef == null) bearerDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_CrabPincerBearer"); return bearerDef; } }

        public static bool Holding(Pawn p)
        {
            return p != null && p.equipment != null && p.equipment.Primary != null && p.equipment.Primary.def.defName == "OS_CrabPincer";
        }

        public static bool IsPincerJob(JobDef d) { return d != null && (d.defName == HurlJob || d.defName == SnapJob); }

        public static void Grant(Pawn p)
        {
            if (p == null || p.health == null || BearerDef == null || p.health.hediffSet.HasHediff(BearerDef)) return;
            p.health.AddHediff(BearerDef);
        }

        public static void Revoke(Pawn p)
        {
            if (p == null || p.health == null || BearerDef == null) return;
            Hediff h = p.health.hediffSet.GetFirstHediffOfDef(BearerDef);
            if (h != null) p.health.RemoveHediff(h);
            PincerFx.Stop(p);
        }

        public static Hediff_CrabPincer BearerOf(Pawn p)
        {
            if (p == null || p.health == null || BearerDef == null) return null;
            return p.health.hediffSet.GetFirstHediffOfDef(BearerDef) as Hediff_CrabPincer;
        }

        public static void Order(Pawn p, string jobDef, LocalTargetInfo t)
        {
            JobDef jd = DefDatabase<JobDef>.GetNamedSilentFail(jobDef);
            if (p == null || jd == null || !t.IsValid) return;
            if (jobDef == HurlJob && !(t.Thing is Pawn)) return;
            Job job = JobMaker.MakeJob(jd, t);
            p.jobs.TryTakeOrderedJob(job, JobTag.Misc);
        }

        // Yours, your guests and prisoners, and anyone not at war with you: the blow passes them by.
        public static bool Spared(Thing t, Pawn user)
        {
            if (t == user) return true;
            Pawn p = t as Pawn;
            if (p != null && user.Faction != null && p.HostFaction == user.Faction) return true;
            Faction f = t.Faction;
            if (f == null) return p == null;                  // unowned things are left alone; wild animals are not
            if (user.Faction == null) return false;
            return f == user.Faction || !f.HostileTo(user.Faction);
        }

        // Too big, or not a body at all, to be thrown or knocked about.
        public static bool Big(Pawn p)
        {
            return Mover.IsVehicle(p) || Feeder.IsPart(p) || LeviathanSea.IsPart(p) || p is CrabPart || p.BodySize > 2.6f;
        }

        public static float DamageFactor(Pawn user)
        {
            if (!lookedUpStat) { meleeDmgStat = DefDatabase<StatDef>.GetNamedSilentFail("MeleeDamageFactor"); lookedUpStat = true; }
            return meleeDmgStat == null || user == null ? 1f : Mathf.Max(0.1f, user.GetStatValue(meleeDmgStat));
        }

        public static ThingDef Weapon(Pawn user)
        {
            return user.equipment != null && user.equipment.Primary != null ? user.equipment.Primary.def : null;
        }

        static void Learn(Pawn user, float xp)
        {
            if (user.skills != null) user.skills.Learn(SkillDefOf.Melee, xp);
        }

        public static void Stun(Pawn p, int ticks, Pawn user)
        {
            if (p.Spawned && !p.Dead && p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(ticks, user, false, true, false);
        }

        public static void Play(string def, Map map, float volume)
        {
            SoundDef sd = DefDatabase<SoundDef>.GetNamedSilentFail(def);
            if (sd == null || map == null || Find.CurrentMap != map) return;
            SoundInfo info = SoundInfo.OnCamera(MaintenanceType.None);
            info.volumeFactor = volume;
            sd.PlayOneShot(info);
        }

        public static bool Viewing(Map map) { return map != null && Find.CurrentMap == map; }

        public static void Shake(Map map, float mag)
        {
            if (Viewing(map) && Find.CameraDriver != null && Find.CameraDriver.shaker != null) Find.CameraDriver.shaker.DoShake(mag);
        }

        // Spray on water, dust on anything else.
        public static void Puff(Map map, Vector3 at, float size)
        {
            if (!Viewing(map)) return;
            IntVec3 c = at.ToIntVec3();
            if (!c.InBounds(map)) return;
            // under the sea neither: silt off the floor, and bubbles
            if (Deep.Is(map)) { Deep.Silt(at, map, size * 0.5f, 1); Deep.Bubbles(at, map, size * 0.5f, 3); return; }
            at.y = AltitudeLayer.MoteOverhead.AltitudeFor();
            if (Powers.IsWater(c, map)) FleckMaker.WaterSplash(at, map, size * 1.4f, size * 3f);
            else FleckMaker.ThrowDustPuff(at, map, size);
        }

        public static void Sparks(Map map, Vector3 at, int n)
        {
            if (!Viewing(map) || !at.ToIntVec3().InBounds(map)) return;
            at.y = AltitudeLayer.MoteOverhead.AltitudeFor();
            for (int i = 0; i < n; i++) FleckMaker.ThrowMicroSparks(at + new Vector3(Rand.Range(-0.25f, 0.25f), 0f, Rand.Range(-0.25f, 0.25f)), map);
        }

        // ---- 1. clamp and hurl
        // The claw closes on them: the cut, and they are held where they stand until the throw.
        public static bool Clamp(Pawn user, Pawn victim)
        {
            if (user == null || victim == null || !user.Spawned || !victim.Spawned || victim.Dead || victim.Map != user.Map) return false;
            Map map = user.Map;
            user.rotationTracker.FaceTarget(victim);
            if (user.Drawer != null) user.Drawer.Notify_MeleeAttackOn(victim);
            Play("OS_Crab_Snap", map, 0.5f);
            Sparks(map, victim.DrawPos, 4);
            victim.TakeDamage(new DamageInfo(DamageDefOf.Cut, Rand.Range(18f, 26f) * DamageFactor(user), 0.6f, -1f, user, null, Weapon(user)));
            Learn(user, 140f);
            if (victim.Spawned && !victim.Dead) Stun(victim, Big(victim) ? 120 : 16, user);
            return true;
        }

        // Straight away from the holder, as far as it will go: the flight stops at the last open cell before a wall.
        public static void Throw(Pawn user, Pawn victim)
        {
            if (user == null || victim == null || !user.Spawned || !victim.Spawned || victim.Dead || victim.Map != user.Map || Big(victim)) return;
            Map map = user.Map;
            Vector3 dir = victim.DrawPos - user.DrawPos; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = user.Rotation.FacingCell.ToVector3();
            dir.Normalize();
            int want = Rand.RangeInclusive(4, 6);
            Vector3 from = victim.Position.ToVector3Shifted();
            IntVec3 dest = victim.Position;
            for (float d = 0.5f; d <= want + 0.01f; d += 0.5f)
            {
                IntVec3 c = (from + dir * d).ToIntVec3();
                if (c == dest) continue;
                if (!c.InBounds(map) || !c.Walkable(map)) break;
                dest = c;
            }
            Play("OS_Crab_Click", map, 0.5f);
            if (dest == victim.Position) { Stun(victim, 120, user); Puff(map, victim.DrawPos, 1.2f); return; }

            ThingDef fd = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PincerHurlFlyer") ?? ThingDefOf.PawnFlyer;
            bool selected = Find.Selector.IsSelected(victim);
            Vector3 at = victim.DrawPos;
            PawnFlyer fl = PawnFlyer.MakeFlyer(fd, victim, dest, null, null, false, (Vector3?)null, null, new LocalTargetInfo(dest));
            if (fl == null) { Stun(victim, 120, user); return; }
            PincerHurlFlyer hf = fl as PincerHurlFlyer;
            if (hf != null) hf.thrower = user;
            GenSpawn.Spawn(fl, dest, map);
            PincerFx.Trail(fl);
            Puff(map, at, 1.3f);
            if (selected) Find.Selector.Select(victim, false, false);
        }

        public static void Land(Pawn p, Pawn thrower)
        {
            Map map = p.Map;
            float f = thrower != null && !thrower.Destroyed ? DamageFactor(thrower) : 1f;
            p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(4f, 7f) * f, 0f, -1f, thrower, null, DefDatabase<ThingDef>.GetNamedSilentFail("OS_CrabPincer")));
            if (p.Spawned && !p.Dead) Stun(p, 120, thrower);
            if (map == null) return;
            Vector3 at = p.Spawned ? p.DrawPos : p.Position.ToVector3Shifted();
            for (int i = 0; i < 5; i++) Puff(map, at + new Vector3(Rand.Range(-0.6f, 0.6f), 0f, Rand.Range(-0.6f, 0.6f)), Rand.Range(1f, 1.7f));
            PincerFx.Ring(map, at, 0.4f, 2.4f, 12);
            Play("OS_Crab_Pop", map, 0.4f);
            Shake(map, 0.7f);
        }

        // ---- 2. cavitation snap: the jet is let go here, and runs out along its line by itself (PincerFx.Tick)
        public static bool Snap(Pawn user, LocalTargetInfo target)
        {
            if (user == null || !user.Spawned || !target.IsValid) return false;
            Map map = user.Map;
            Vector3 start = user.DrawPos; start.y = 0f;
            Vector3 aim = target.HasThing ? target.Thing.DrawPos : target.Cell.ToVector3Shifted(); aim.y = 0f;
            Vector3 dir = aim - start;
            if (dir.sqrMagnitude < 0.01f) dir = user.Rotation.FacingCell.ToVector3();
            dir.Normalize();
            user.rotationTracker.FaceCell(target.Cell);

            // How far the jet goes: to its full length, or to the first thing it cannot pass.
            float len = JetLength;
            Thing wall = null;
            for (float d = 0.6f; d <= JetLength; d += 0.3f)
            {
                IntVec3 c = (start + dir * d).ToIntVec3();
                if (!c.InBounds(map)) { len = d; break; }
                if (c == user.Position) continue;
                Building b = c.GetEdifice(map);
                if (b != null && b.def.passability == Traversability.Impassable) { len = d; wall = b; break; }
            }
            PincerFx.Start(user, PincerFx.KSnapFire, PincerFx.AngleTo(Vector3.zero, dir));
            PincerFx.Fire(user, map, start, dir, len, wall, target.Thing);
            Play("OS_Crab_Snap", map, 0.6f);
            Play("OS_Crab_Pop", map, 0.5f);
            Shake(map, 1.3f);
            Learn(user, 120f);
            return true;
        }

        // One pawn the jet has reached.
        public static void JetHit(Pawn user, Pawn p, Vector3 dir, float f, ThingDef weapon)
        {
            Map map = p.Map;
            Vector3 at = p.DrawPos;
            p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(9f, 13f) * f, 0.2f, -1f, user, null, weapon));
            Puff(map, at, 1.1f);
            if (!p.Spawned || p.Dead || Big(p)) return;
            Stun(p, 150, user);
            Mover.TryShove(p, Mover.StepFor(new Vector2(dir.x, dir.z)), 1, true);
        }

        // What stopped the jet (or a low building it was aimed at).
        public static void JetWall(Pawn user, Thing wall, bool aimedAt, float f, ThingDef weapon)
        {
            if (wall == null || wall.Destroyed || !wall.Spawned || !wall.def.useHitPoints) return;
            if (wall.def.building != null && wall.def.building.isNaturalRock) return;
            if (!aimedAt && user != null && Spared(wall, user)) return;
            wall.TakeDamage(new DamageInfo(DamageDefOf.Blunt, 30f * f, 0.5f, -1f, user, null, weapon));
        }

        // ---- 3. scissor sweep: started here; the claw goes round by itself and cuts what it passes (PincerFx.Tick)
        public static bool Sweep(Pawn user)
        {
            if (user == null || !user.Spawned || user.Downed || !Holding(user) || PincerFx.Sweeping(user)) return false;
            if (IsPincerJob(user.CurJobDef)) user.jobs.EndCurrentJob(JobCondition.InterruptForced);
            PincerFx.Start(user, PincerFx.KSweep, user.Rotation.AsAngle);
            Play("OS_Crab_Click", user.Map, 0.5f);
            Learn(user, 60f);
            return true;
        }

        public static void SweepHit(Pawn user, Pawn p)
        {
            Map map = p.Map;
            Vector3 rel = p.DrawPos - user.DrawPos; rel.y = 0f;
            Sparks(map, p.DrawPos, 3);
            p.TakeDamage(new DamageInfo(DamageDefOf.Cut, Rand.Range(15f, 21f) * DamageFactor(user), 0.4f, -1f, user, null, Weapon(user)));
            Learn(user, 40f);
            if (!p.Spawned || p.Dead || Big(p)) return;
            Mover.TryShove(p, Mover.StepFor(rel.sqrMagnitude < 0.01f ? new Vector2(1f, 0f) : new Vector2(rel.x, rel.z)), 1, true);
            Stun(p, 40, user);
        }
    }
}
