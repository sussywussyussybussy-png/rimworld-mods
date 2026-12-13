// CATCHING ALIVE IN THE CESSPIT: the small-net gun, the aqua-lasso and the submarine strike (LiveFish.cs is what a
// live fish is). By size: small (body size up to 0.5), medium (up to 2.5), large (above that).
//
//  - THE SMALL-NET GUN (OS_Gun_FishNet; Projectile_FishNet). Its net hits a downed small fish: the fish is gathered,
//    alive, into the shooter's pack. On anything else it is a light knock and no more.
//  - THE AQUA-LASSO (OS_AquaLasso, carried in the pack; FloatMenuOptionProvider_Lasso, JobDriver_Lasso). Right-click
//    a downed medium fish with a lasso in the pack (one lasso a fish) to throw it. A rope is drawn between them, and
//    the fish follows its holder, downed for good and kept alive whatever is done to it (OS_Lassoed; FishPawn.Kill and
//    PreApplyDamage ask Lassoed). Each fish on a rope slows its holder by a twentieth (StatPart_Towing). It comes
//    along when the holder goes from layer to layer (Moved, from CesspitDiving.Move), up to the surface too, still on
//    the rope; there its holder captures it from its menu (Capture: a live fish in the pack). Its menu always has "Cut
//    off" (CutOff), and if the holder goes down the rope slips: either way the fish is free.
//  - THE SUBMARINE STRIKE (OS_SubHauler, a submarine you build after research and sail like any boat; PitSub,
//    PitStrikeMap). A diver in a layer while a sub-hauler lies parked on the surface has "Call submarine strike": it marks a
//    3x3 area. Ten seconds later the sub comes in, takes every downed fish in the area alive into its hold, and goes
//    back up. The hold has no limit. Five minutes between strikes, per sub-hauler. On the surface the sub-hauler can
//    let its catch out into cages.
//  - THE GRAB ARM (13 Dec). A crewed sub-hauler on a layer takes every body (a corpse of anything, not forbidden) and
//    every downed wild fish within ArmReach cells into its hold as it goes, every 250 ticks; a strike takes the bodies
//    in its mark too. Bodies weigh nothing in the hold; "Put the bodies out" sets them down beside it.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class PitCatch : GameComponent
    {
        public const float SmallMax = 0.5f, MediumMax = 2.5f;
        public const string LassoName = "OS_AquaLasso", LassoedName = "OS_Lassoed", LassoJobName = "OS_LassoFish";
        public const int StrikeCooldown = 18000;            // five minutes at normal speed

        List<Pawn> fish = new List<Pawn>();
        List<Pawn> holders = new List<Pawn>();
        List<Pawn> tmpA, tmpB;
        public Dictionary<int, int> lastStrike = new Dictionary<int, int>();        // by sub-hauler, the tick of its last strike

        public PitCatch(Game game) { }

        public static PitCatch Get { get { return Current.Game == null ? null : Current.Game.GetComponent<PitCatch>(); } }

        public override void ExposeData()
        {
            base.ExposeData();
            if (Scribe.mode == LoadSaveMode.Saving) { tmpA = new List<Pawn>(fish); tmpB = new List<Pawn>(holders); }
            Scribe_Collections.Look(ref tmpA, "osLassoFish", LookMode.Reference);
            Scribe_Collections.Look(ref tmpB, "osLassoHolders", LookMode.Reference);
            Scribe_Collections.Look(ref lastStrike, "osSubStrikes", LookMode.Value, LookMode.Value);
            if (lastStrike == null) lastStrike = new Dictionary<int, int>();
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                fish = new List<Pawn>(); holders = new List<Pawn>();
                if (tmpA != null && tmpB != null)
                    for (int i = 0; i < tmpA.Count && i < tmpB.Count; i++)
                        if (tmpA[i] != null && tmpB[i] != null) { fish.Add(tmpA[i]); holders.Add(tmpB[i]); }
                tmpA = null; tmpB = null;
            }
        }

        public static float SizeOf(Pawn p) { return p == null || p.RaceProps == null ? 1f : p.BodySize; }
        public static bool Small(Pawn p) { return SizeOf(p) <= SmallMax; }
        public static bool Medium(Pawn p) { float s = SizeOf(p); return s > SmallMax && s <= MediumMax; }

        public static bool Lassoed(Pawn p) { PitCatch c = Get; return p != null && c != null && c.fish.Contains(p); }

        public static int Towing(Pawn p)
        {
            PitCatch c = Get;
            if (p == null || c == null) return 0;
            int n = 0;
            for (int i = 0; i < c.holders.Count; i++) if (c.holders[i] == p) n++;
            return n;
        }

        public static int Lassos(Pawn p)
        {
            if (p == null || p.inventory == null) return 0;
            int n = 0;
            ThingOwner<Thing> inv = p.inventory.innerContainer;
            for (int i = 0; i < inv.Count; i++) if (inv[i] != null && inv[i].def.defName == LassoName) n += inv[i].stackCount;
            return n;
        }

        // ---- a live fish from a fish animal: its item, of its rarity
        public static Thing LiveFrom(Pawn f)
        {
            FishPawn fp = f as FishPawn;
            ThingDef live = fp == null ? null : LiveFish.LiveOf(fp.Fish);
            if (live == null) return null;
            Hediff_FishGrade g = FishGrade.Of(f);
            Thing l;
            CompFishGrade.nextGrade = g == null ? FishGrade.Common : g.Grade;
            CompFishGrade.nextLook = g == null ? FishGrade.Plain : g.look;
            try { l = ThingMaker.MakeThing(live); }
            finally { CompFishGrade.nextGrade = -1; CompFishGrade.nextLook = -1; }
            l.stackCount = 1;
            return l;
        }

        // Into a pawn's pack (or set down beside them, where it swims off): the fish animal is gone.
        public static bool Bag(Pawn f, Pawn by)
        {
            Thing l = LiveFrom(f);
            if (l == null) return false;
            Map map = f.MapHeld;
            IntVec3 at = f.PositionHeld;
            f.Destroy(DestroyMode.Vanish);
            bool ok = by != null && by.inventory != null && by.inventory.innerContainer.TryAdd(l, true);
            if (!ok && map != null) GenPlace.TryPlaceThing(l, by != null && by.Spawned && by.Map == map ? by.Position : at, map, ThingPlaceMode.Near);
            return true;
        }

        // ---- the lasso

        public static string CannotLasso(Pawn by, Pawn f)
        {
            if (!(f is FishPawn) || f.Dead || !f.Spawned) return "not a fish";
            if (!f.Downed) return "it is not down";
            if (!Medium(f)) return Small(f) ? "too small for a lasso (use a small-net gun)" : "too big for a lasso (call a submarine strike)";
            if (LiveFish.LiveOf(((FishPawn)f).Fish) == null) return "it cannot be kept alive";
            if (Lassoed(f)) return "already on a rope";
            if (Lassos(by) <= Towing(by)) return "no free aqua-lasso in the pack";
            return null;
        }

        public static void Tie(Pawn by, Pawn f)
        {
            PitCatch c = Get;
            if (c == null || CannotLasso(by, f) != null) return;
            c.fish.Add(f);
            c.holders.Add(by);
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(LassoedName);
            if (hd != null && !f.health.hediffSet.HasHediff(hd)) f.health.AddHediff(hd);
            Keep(f);
            MoteMaker.ThrowText(f.DrawPos, f.Map, "Lassoed", new Color(0.95f, 0.85f, 0.55f), 2.5f);
        }

        public static Pawn HolderOf(Pawn f)
        {
            PitCatch c = Get;
            int i = c == null ? -1 : c.fish.IndexOf(f);
            return i < 0 ? null : c.holders[i];
        }

        // Cut off: the rope is cut and the fish lies free where it is.
        public static void CutOff(Pawn f)
        {
            PitCatch c = Get;
            int i = c == null ? -1 : c.fish.IndexOf(f);
            if (i >= 0) c.Untie(i, "Cut loose");
        }

        // Capture (on the surface, from the fish's own menu): off the rope and into the holder's pack, alive.
        public static void Capture(Pawn f, Pawn by)
        {
            PitCatch c = Get;
            int i = c == null ? -1 : c.fish.IndexOf(f);
            if (i < 0 || by == null) return;
            c.Untie(i, null);
            string label = f.LabelShort;
            if (Bag(f, by)) Messages.Message(by.LabelShortCap + " has captured a live " + label + ".", by, MessageTypeDefOf.PositiveEvent, false);
        }

        void Untie(int i, string why)
        {
            Pawn f = fish[i];
            fish.RemoveAt(i);
            holders.RemoveAt(i);
            if (f == null || f.Destroyed) return;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(LassoedName);
            Hediff h = hd == null || f.health == null ? null : f.health.hediffSet.GetFirstHediffOfDef(hd);
            if (h != null) f.health.RemoveHediff(h);
            if (why != null && f.Spawned) MoteMaker.ThrowText(f.DrawPos, f.Map, why, 2.5f);
        }

        // Kept alive: wounds bound, no blood lost.
        static void Keep(Pawn f)
        {
            if (f == null || f.health == null || f.Dead) return;
            List<Hediff> hs = f.health.hediffSet.hediffs;
            for (int i = 0; i < hs.Count; i++)
            {
                HediffWithComps w = hs[i] as HediffWithComps;
                if (w != null && w.TendableNow()) w.Tended(1f, 1f);
            }
            Hediff bl = f.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss);
            if (bl != null) f.health.RemoveHediff(bl);
        }

        public override void GameComponentTick()
        {
            if (Find.TickManager.TicksGame % 250 == 41) try { PitSub.Tick(); } catch (Exception e) { Log.ErrorOnce("[Open Seas] the sub-hauler below: " + e, 81237035); }
            if (fish.Count == 0 || Find.TickManager.TicksGame % 20 != 0) return;
            try
            {
                for (int i = fish.Count - 1; i >= 0; i--)
                {
                    Pawn f = fish[i], by = holders[i];
                    if (f == null || f.Destroyed || f.Dead) { fish.RemoveAt(i); holders.RemoveAt(i); continue; }
                    if (by == null || by.Destroyed || by.Dead || by.Downed || !by.Spawned || !f.Spawned || by.Map != f.Map) { Untie(i, "The rope slips"); continue; }
                    if (Find.TickManager.TicksGame % 120 == 0) Keep(f);
                    if (Rand.Chance(0.04f))         // it fights the rope now and then
                    {
                        FleckMaker.ThrowAirPuffUp(f.DrawPos, f.Map);
                        if (Rand.Chance(0.3f)) MoteMaker.ThrowText(f.DrawPos, f.Map, "thrashes", new Color(0.8f, 0.9f, 1f), 1.6f);
                    }
                    if (f.Position.DistanceTo(by.Position) <= 2.2f) continue;
                    IntVec3 c = Behind(by, f.Map);
                    if (!c.IsValid) continue;
                    try { FleckMaker.ThrowDustPuffThick(f.DrawPos, f.Map, Rand.Range(0.8f, 1.3f), new Color(0.55f, 0.6f, 0.5f, 0.6f)); } catch (Exception) { }      // silt off where it was dragged from
                    f.Position = c;
                    f.Notify_Teleported(false, true);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a lassoed fish following: " + e, 81237031); }
        }

        static IntVec3 Behind(Pawn by, Map map)
        {
            IntVec3 back = by.Position - by.Rotation.FacingCell;
            if (back.InBounds(map) && back.Walkable(map)) return back;
            for (int i = 1; i < 9; i++)
            {
                IntVec3 c = by.Position + GenAdj.AdjacentCellsAndInside[i];
                if (c.InBounds(map) && c.Walkable(map)) return c;
            }
            return IntVec3.Invalid;
        }

        static readonly Material rope = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.78f, 0.64f, 0.4f));

        public override void GameComponentUpdate()
        {
            if (fish.Count == 0 || RimWorld.Planet.WorldRendererUtility.WorldRendered) return;
            Map m = Find.CurrentMap;
            for (int i = 0; i < fish.Count; i++)
            {
                Pawn f = fish[i], by = holders[i];
                if (f == null || by == null || !f.Spawned || !by.Spawned || f.Map != m || by.Map != m) continue;
                Vector3 a = by.DrawPos, b = f.DrawPos;
                a.y = b.y = AltitudeLayer.MoteLow.AltitudeFor();
                // a wet rope sags and sways between them
                Vector3 d = b - a;
                Vector3 side = new Vector3(-d.z, 0f, d.x).normalized;
                Vector3 mid = (a + b) * 0.5f + side * Mathf.Sin(Time.realtimeSinceStartup * 2.6f + i * 1.7f) * Mathf.Min(0.25f, d.magnitude * 0.12f);
                GenDraw.DrawLineBetween(a, mid, rope, 0.07f);
                GenDraw.DrawLineBetween(mid, b, rope, 0.07f);
            }
        }

        // From CesspitDiving.Move, after the holder has gone: their fish come along, or into the pack on the surface.
        public static void Moved(Pawn p, Map from, Map to)
        {
            PitCatch c = Get;
            if (c == null || p == null || to == null) return;
            for (int i = c.fish.Count - 1; i >= 0; i--)
            {
                if (c.holders[i] != p) continue;
                Pawn f = c.fish[i];
                if (f == null || f.Destroyed || f.Dead) { c.fish.RemoveAt(i); c.holders.RemoveAt(i); continue; }
                if (f.Spawned) f.DeSpawn();
                IntVec3 at = p.Position;
                IntVec3 near = Behind(p, to);
                GenSpawn.Spawn(f, near.IsValid ? near : at, to);
                if (Cesspit.IsSurface(to)) Messages.Message(p.LabelShortCap + " has brought up a " + f.LabelShort + " on a rope: right-click it to capture it.", f, MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---- startup: the towing on the move speed, and the hooks

        public static void Patch(Harmony h, List<string> notes)
        {
            try { PitSub.PatchVehicle(h, notes); } catch (Exception e) { notes.Add("the sub-hauler's buttons NOT patched: " + e.Message); }
            notes.Add("cesspit: small-net gun, aqua-lasso and submarine strikes catch fish alive");
        }
    }

    [StaticConstructorOnStartup]
    public static class PitCatchSetup
    {
        static PitCatchSetup()
        {
            try
            {
                StatDef s = StatDefOf.MoveSpeed;
                if (s.parts == null) s.parts = new List<StatPart>();
                var part = new StatPart_Towing();
                part.parentStat = s;
                s.parts.Add(part);
                StatDef mass = StatDefOf.Mass;
                if (mass.parts == null) mass.parts = new List<StatPart>();
                var hold = new StatPart_SubHold();
                hold.parentStat = mass;
                mass.parts.Add(hold);
            }
            catch (Exception e) { Log.Error("[Open Seas] towing a lassoed fish: " + e); }
        }
    }

    public class StatPart_Towing : StatPart
    {
        public override void TransformValue(StatRequest req, ref float val)
        {
            int n = PitCatch.Towing(req.Thing as Pawn);
            if (n > 0) val *= Mathf.Max(0.2f, 1f - 0.05f * n);
        }

        public override string ExplanationPart(StatRequest req)
        {
            int n = PitCatch.Towing(req.Thing as Pawn);
            return n > 0 ? "Towing " + n + " lassoed fish: x" + Mathf.Max(0.2f, 1f - 0.05f * n).ToStringPercent() : null;
        }
    }

    // ---- the small-net gun's net
    public class Projectile_FishNet : Bullet
    {
        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            Pawn f = hitThing as FishPawn;
            if (f == null)
            {
                Pawn meant = intendedTarget.Thing as FishPawn;
                if (meant != null && meant.Spawned && meant.Position == ExactPosition.ToIntVec3()) f = meant;
            }
            Pawn by = launcher as Pawn;
            // a fish is never wounded by the net (the user, 10 Dec): a small one comes up in it, down or not, and a
            // bigger one tears through it unhurt
            if (f != null && !f.Dead && f.Spawned)
            {
                if (by != null && PitCatch.Small(f) && !PitCatch.Lassoed(f))
                {
                    Map map = Map;
                    Vector3 at = f.DrawPos;
                    string label = f.LabelShort;
                    if (PitCatch.Bag(f, by)) MoteMaker.ThrowText(at, map, "Netted: " + label, new Color(0.75f, 0.95f, 1f), 2.5f);
                }
                else if (!f.Downed) MoteMaker.ThrowText(f.DrawPos, f.Map, "Tears through the net", new Color(0.9f, 0.8f, 0.7f), 2f);
                base.Impact(null, blockedByShield);
                return;
            }
            base.Impact(hitThing, blockedByShield);
        }
    }

    // ---- the lasso, on a right-click of a downed medium fish
    public class FloatMenuOptionProvider_Lasso : FloatMenuOptionProvider
    {
        protected override bool Drafted { get { return true; } }
        protected override bool Undrafted { get { return true; } }
        protected override bool Multiselect { get { return false; } }

        public override IEnumerable<FloatMenuOption> GetOptionsFor(Pawn clickedPawn, FloatMenuContext context)
        {
            Pawn by = context.FirstSelectedPawn;
            if (by == null || !(clickedPawn is FishPawn)) yield break;
            Pawn target = clickedPawn;
            if (PitCatch.Lassoed(clickedPawn))
            {
                // on a rope: cut it off, always; on the surface, the one holding the rope can capture it
                Pawn holder = PitCatch.HolderOf(clickedPawn);
                if (holder == by && CesspitLayers.DepthOf(clickedPawn.Map) <= 0)
                    yield return new FloatMenuOption("Capture " + clickedPawn.LabelShort, delegate { PitCatch.Capture(target, by); });
                yield return new FloatMenuOption("Cut off " + clickedPawn.LabelShort, delegate { PitCatch.CutOff(target); });
                yield break;
            }
            if (!clickedPawn.Downed || PitCatch.Lassos(by) == 0 || !PitCatch.Medium(clickedPawn)) yield break;
            string no = PitCatch.CannotLasso(by, clickedPawn);
            string label = "Lasso " + clickedPawn.LabelShort;
            if (no != null) { yield return new FloatMenuOption(label + " (" + no + ")", null); yield break; }
            if (!by.CanReach(clickedPawn, PathEndMode.Touch, Danger.Deadly)) { yield return new FloatMenuOption(label + " (cannot reach)", null); yield break; }
            JobDef jd = DefDatabase<JobDef>.GetNamedSilentFail(PitCatch.LassoJobName);
            if (jd == null) yield break;
            yield return FloatMenuUtility.DecoratePrioritizedTask(new FloatMenuOption(label, delegate
            {
                by.jobs.TryTakeOrderedJob(JobMaker.MakeJob(jd, target), JobTag.Misc);
            }), by, target);
        }
    }

    public class JobDriver_Lasso : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed) { return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed); }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            yield return Toils_General.Wait(90).WithProgressBarToilDelay(TargetIndex.A);
            Toil tie = ToilMaker.MakeToil("TieLasso");
            tie.initAction = delegate { PitCatch.Tie(pawn, job.targetA.Thing as Pawn); };
            tie.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return tie;
        }
    }

    // ---- THE SUB-HAULER: a Vehicle Framework submarine (Fishing\Defs\SubHauler.xml), reached by reflection.
    // It sails the crystal water like any boat, and dives down the whirlpool with everyone aboard (CesspitDiving:
    // Diver). Aboard, nobody needs air: the crew are inside, out of the water. Below, its air plant burns fuel
    // (Tick); when the tank runs dry, everyone aboard has to get out and swim on their own air.
    // Parked on the surface, it answers a diver's call for a submarine strike, and its catch goes into its own hold
    // (its cargo), where live fish weigh nothing (StatPart_SubHold). "Let the catch out" puts them in cages.
    public static class PitSub
    {
        public const string DefName = "OS_SubHauler";
        const float FuelPerDay = 40f;
        static PropertyInfo aboardP, passengersP;
        static MethodInfo disembark, vehGizmos;
        static bool resolved;

        static void Resolve()
        {
            if (resolved) return;
            resolved = true;
            Type vt = AccessTools.TypeByName("Vehicles.VehiclePawn");
            if (vt == null) return;
            aboardP = AccessTools.Property(vt, "AllPawnsAboard");
            passengersP = AccessTools.Property(vt, "Passengers");
            disembark = AccessTools.Method(vt, "DisembarkAll", Type.EmptyTypes);
            vehGizmos = AccessTools.DeclaredMethod(vt, "GetGizmos");
        }

        // Vehicles have a GetGizmos of their own: patched apart, and the pawn's patch leaves them alone.
        public static MethodInfo VehicleGizmos { get { Resolve(); return vehGizmos; } }
        public static bool LeaveVehicles { get { Resolve(); return vehGizmos != null; } }

        public static bool Is(Thing t) { return t != null && t.def != null && t.def.defName == DefName && Mover.IsVehicle(t); }

        public static int Crew(Pawn sub)
        {
            Resolve();
            try
            {
                PropertyInfo p = aboardP ?? passengersP;
                var l = p == null ? null : p.GetValue(sub, null) as System.Collections.ICollection;
                return l == null ? 0 : l.Count;
            }
            catch (Exception) { return 0; }
        }

        static ThingComp FuelComp(Pawn sub)
        {
            List<ThingComp> cs = sub.AllComps;
            for (int i = 0; cs != null && i < cs.Count; i++) if (cs[i] != null && cs[i].GetType().Name == "CompFueledTravel") return cs[i];
            return null;
        }

        public static float Fuel(Pawn sub)
        {
            ThingComp c = FuelComp(sub);
            PropertyInfo p = c == null ? null : AccessTools.Property(c.GetType(), "Fuel");
            try { return p == null ? -1f : Convert.ToSingle(p.GetValue(c, null)); } catch (Exception) { return -1f; }
        }

        static void Burn(Pawn sub, float amount)
        {
            ThingComp c = FuelComp(sub);
            MethodInfo m = c == null ? null : AccessTools.Method(c.GetType(), "ConsumeFuel", new[] { typeof(float) });
            if (m != null) m.Invoke(c, new object[] { amount });
        }

        // Every 250 ticks (PitCatch): the air plant of every crewed sub below.
        static readonly HashSet<int> warned = new HashSet<int>();        // subs already warned of low fuel

        public static void Tick()
        {
            CesspitDive d = CesspitDive.Get;
            Map layer = d == null ? null : d.Layer;
            if (layer == null) return;
            List<Pawn> all = new List<Pawn>(layer.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < all.Count; i++)
            {
                Pawn s = all[i];
                if (!Is(s) || Crew(s) == 0) continue;
                try { GrabArm(s); } catch (Exception e) { Log.ErrorOnce("[Open Seas] the sub-hauler's grab arm: " + e, 81241067); }
                Burn(s, FuelPerDay * 250f / 60000f);
                try { Startle(s); } catch (Exception) { }
                float f = Fuel(s);
                if (f > 10f) warned.Remove(s.thingIDNumber);
                else if (f > 0.01f && !warned.Contains(s.thingIDNumber))        // a few hours of air left
                {
                    warned.Add(s.thingIDNumber);
                    Messages.Message("The " + s.LabelShort + "'s air plant is running low on fuel: bring it up soon, or its crew will have to swim for it.", s, MessageTypeDefOf.CautionInput, false);
                }
                if (f < 0f || f > 0.01f) continue;
                Resolve();
                if (disembark != null) disembark.Invoke(s, null);
                Messages.Message("The " + s.LabelShort + " has run out of fuel: its air is gone, and everyone aboard has had to get out into the water.", s, MessageTypeDefOf.ThreatSmall, false);
            }
        }

        // THE GRAB ARM (the user, 13 Dec: "subhaulers ignore bodies and dont pick them up"). A crewed sub-hauler on a
        // layer reaches out with its grab arm every 250 ticks and takes into its hold every body (a corpse, of anything)
        // and every downed wild fish (alive, as a strike takes them) within ArmReach cells of it, unless it is forbidden.
        // Bodies in the hold weigh nothing (StatPart_SubHold). "Put the bodies out" sets them down beside it again.
        public const float ArmReach = 2.9f;
        static void GrabArm(Pawn sub)
        {
            Map map = sub.Map;
            if (map == null) return;
            int bodies = 0, live = 0;
            var take = new List<Thing>();
            foreach (IntVec3 c in GenRadial.RadialCellsAround(sub.Position, ArmReach, true))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int k = 0; k < here.Count; k++)
                {
                    Thing t = here[k];
                    if (t is Corpse && !t.IsForbidden(Faction.OfPlayer) && !take.Contains(t)) take.Add(t);
                    FishPawn f = t as FishPawn;
                    if (f != null && !f.Dead && f.Downed && f.Faction == null && !PitCatch.Lassoed(f) && PitLeviathan.Of(f) == null && !take.Contains(f)) take.Add(f);
                }
            }
            for (int i = 0; i < take.Count; i++)
            {
                Thing t = take[i];
                if (t.Destroyed || !t.Spawned) continue;
                Vector3 at = t.DrawPos;
                if (t is Corpse) { t.DeSpawn(); Take(sub, t); bodies++; }
                else
                {
                    Thing l = PitCatch.LiveFrom((Pawn)t);
                    if (l == null) continue;
                    t.Destroy(DestroyMode.Vanish);
                    Take(sub, l);
                    live++;
                }
                FleckMaker.ThrowDustPuffThick(at, map, 1.4f, new Color(0.55f, 0.6f, 0.5f, 0.8f));
            }
            if (bodies + live > 0)
                MoteMaker.ThrowText(sub.DrawPos + new Vector3(0f, 0f, 1f), map, "grab arm: " + (bodies > 0 ? bodies + (bodies == 1 ? " body" : " bodies") : "") + (bodies > 0 && live > 0 ? ", " : "") + (live > 0 ? live + " alive" : ""), 3f);
        }

        public static int Bodies(Pawn sub)
        {
            int n = 0;
            if (sub == null || sub.inventory == null) return 0;
            ThingOwner<Thing> h = sub.inventory.innerContainer;
            for (int i = 0; i < h.Count; i++) if (h[i] is Corpse) n++;
            return n;
        }

        static void PutBodiesOut(Pawn sub)
        {
            if (sub == null || !sub.Spawned || sub.inventory == null) return;
            ThingOwner<Thing> h = sub.inventory.innerContainer;
            var out1 = new List<Thing>();
            for (int i = 0; i < h.Count; i++) if (h[i] is Corpse) out1.Add(h[i]);
            Thing dropped;
            for (int i = 0; i < out1.Count; i++) h.TryDrop(out1[i], sub.Position, sub.Map, ThingPlaceMode.Near, out dropped);
        }

        // Small fish keep away from a crewed sub's lamps: those close by dart off the other way.
        static void Startle(Pawn sub)
        {
            Map map = sub.Map;
            IntVec3 at = sub.Position;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            var near = new List<Pawn>();
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Faction != null || !PitCatch.Small(f) || PitCatch.Lassoed(f)) continue;
                if (f.InMentalState || f.jobs == null || f.Position.DistanceToSquared(at) > 36) continue;
                near.Add(f);
            }
            for (int i = 0; i < near.Count && i < 6; i++)
            {
                Pawn f = near[i];
                IntVec3 away = f.Position + (f.Position - at) * 2;
                IntVec3 to;
                if (!CellFinder.TryFindRandomCellNear(away, map, 2, x => x.Standable(map) && x.DistanceToSquared(at) > f.Position.DistanceToSquared(at), out to)) continue;
                f.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, to), JobCondition.InterruptForced, null, false, true);
                FleckMaker.ThrowAirPuffUp(f.DrawPos, map);
            }
        }

        // A sub-hauler of the colony's lying still on the surface, the one readiest for a strike.
        public static Pawn ParkedOn(Map surface)
        {
            if (surface == null) return null;
            Pawn best = null;
            IReadOnlyList<Pawn> all = surface.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn s = all[i];
                if (!Is(s) || s.Faction != Faction.OfPlayer || (s.pather != null && s.pather.Moving)) continue;
                if (best == null || ReadyIn(s) < ReadyIn(best)) best = s;
            }
            return best;
        }

        public static int ReadyIn(Pawn sub)
        {
            PitCatch c = PitCatch.Get;
            int last;
            if (c == null || sub == null || !c.lastStrike.TryGetValue(sub.thingIDNumber, out last)) return 0;
            return Mathf.Max(0, last + PitCatch.StrikeCooldown - Find.TickManager.TicksGame);
        }

        public static void Struck(Pawn sub) { PitCatch c = PitCatch.Get; if (c != null && sub != null) c.lastStrike[sub.thingIDNumber] = Find.TickManager.TicksGame; }

        public static void Take(Pawn sub, Thing t)
        {
            if (t == null) return;
            if (sub == null || sub.Destroyed || sub.inventory == null || !sub.inventory.innerContainer.TryAdd(t, true)) t.Destroy(DestroyMode.Vanish);
        }

        public static int Held(Pawn sub)
        {
            int n = 0;
            if (sub == null || sub.inventory == null) return 0;
            ThingOwner<Thing> h = sub.inventory.innerContainer;
            for (int i = 0; i < h.Count; i++) if (h[i] != null && LiveFish.IsLive(h[i].def)) n += h[i].stackCount;
            return n;
        }

        // The sub's own buttons: let the catch out (on any map with cages).
        public static IEnumerable<Gizmo> Buttons(Pawn sub)
        {
            if (!Is(sub) || sub.Faction != Faction.OfPlayer || !sub.Spawned) yield break;
            int nb = Bodies(sub);
            if (nb > 0)
                yield return new Command_Action
                {
                    defaultLabel = "Put the bodies out (" + nb + ")",
                    defaultDesc = "Set down beside the sub-hauler every body its grab arm has taken into the hold.",
                    icon = ContentFinder<Texture2D>.Get("OpenSeas/LiveFish/SubmarineIcon", false) ?? BaseContent.BadTex,
                    action = delegate { PutBodiesOut(sub); },
                };
            int n = Held(sub);
            if (n > 0)
                yield return new Command_Action
                {
                    defaultLabel = "Let the catch out (" + n + ")",
                    defaultDesc = "Put the live fish in the hold into cages on this map that have room for them.",
                    icon = ContentFinder<Texture2D>.Get("OpenSeas/LiveFish/SubmarineIcon", false) ?? BaseContent.BadTex,
                    action = delegate { Unload(sub); },
                };
        }

        // The buttons a sub-hauler's own code gives, as far as they come: if the vehicle's code throws partway (a
        // half-spawned sub, the user, 10 Dec), the ones before the fault are kept and the fault is logged once, so the
        // button bar and the rest of the interface still draw.
        static List<Gizmo> Guarded(IEnumerable<Gizmo> src)
        {
            var got = new List<Gizmo>();
            if (src == null) return got;
            IEnumerator<Gizmo> e = null;
            try
            {
                e = src.GetEnumerator();
                while (e.MoveNext()) if (e.Current != null) got.Add(e.Current);
            }
            catch (Exception ex) { Log.ErrorOnce("[Open Seas] the sub-hauler's own buttons failed (shown without them): " + ex.Message, 81237036); }
            finally { try { if (e != null) e.Dispose(); } catch (Exception) { } }
            return got;
        }

        static IEnumerable<Gizmo> VehGizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            if (!Is(__instance)) { foreach (Gizmo g in __result) yield return g; }
            else foreach (Gizmo g in Guarded(__result)) yield return g;      // a sub-hauler: its own buttons failing must not take the interface down
            List<Gizmo> mine = new List<Gizmo>();
            try { foreach (Gizmo g in Buttons(__instance)) mine.Add(g); Command s = PitStrikeButton.For(__instance); if (s != null) mine.Add(s); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the sub-hauler's buttons: " + e, 81237034); }
            for (int i = 0; i < mine.Count; i++) yield return mine[i];
        }

        public static void PatchVehicle(Harmony h, List<string> notes)
        {
            MethodInfo vg = VehicleGizmos;
            if (vg != null) h.Patch(vg, null, new HarmonyMethod(typeof(PitSub), "VehGizmos_Post"));
            PatchFloors(h, notes);
        }

        static void Unload(Pawn sub)
        {
            int put = 0;
            Map map = sub.Map;
            var pens = new List<Building_Storage>();
            foreach (Building b in map.listerBuildings.allBuildingsColonist)
            {
                Building_Storage s = b as Building_Storage;
                if (s != null && (s.def.GetModExtension<LiveFishPen>() != null || s.def.defName == "OS_FishingCrate")) pens.Add(s);
            }
            ThingOwner<Thing> hold = sub.inventory.innerContainer;
            for (int i = hold.Count - 1; i >= 0; i--)
            {
                if (i >= hold.Count) continue;
                Thing t = hold[i];
                if (t == null || !LiveFish.IsLive(t.def)) continue;
                bool done = false;
                for (int p = 0; p < pens.Count && !done; p++)
                {
                    List<IntVec3> cells = pens[p].AllSlotCellsList();
                    for (int k = 0; k < cells.Count && !done; k++)
                    {
                        if (!StoreUtility.IsGoodStoreCell(cells[k], map, t, null, Faction.OfPlayer)) continue;
                        int n = t.stackCount;
                        Thing dropped;
                        if (hold.TryDrop(t, cells[k], map, ThingPlaceMode.Direct, out dropped)) { put += n - (hold.Contains(t) ? t.stackCount : 0); done = !hold.Contains(t); }
                    }
                }
            }
            if (put > 0) Messages.Message("The " + sub.LabelShort + " has let " + put + " live fish out into cages.", sub, MessageTypeDefOf.PositiveEvent, false);
            else Messages.Message("No cage here has room for what is in the " + sub.LabelShort + "'s hold.", sub, MessageTypeDefOf.RejectInput, false);
        }

        // ITS WAY OVER THE LAYERS' FLOORS (the user, 11 Dec: "make it so the sub-hauler can move in cesspit layers because
        // it only moves on water tiles"). On the surface it is a boat and keeps to water. On a cesspit layer, Vehicle
        // Framework's cost of every cell a person could walk on (Vehicles.VehiclePathGrid.CalculatedCostAt, by
        // reflection) is opened up for it: the layers are all under water anyway. Cells blocked by rock or a building
        // stay blocked. If the method is not found, a note goes to the log and it keeps to water there too.
        static readonly Dictionary<Type, FieldInfo> gridMap = new Dictionary<Type, FieldInfo>();
        static int impassable = 10000;

        static void PatchFloors(Harmony h, List<string> notes)
        {
            Type pg = AccessTools.TypeByName("Vehicles.VehiclePathGrid");
            if (pg == null) return;
            FieldInfo imp = AccessTools.Field(pg, "ImpassableCost");
            try { if (imp != null && imp.IsStatic) impassable = Convert.ToInt32(imp.GetValue(null)); } catch (Exception) { }
            int n = 0;
            foreach (MethodInfo m in AccessTools.GetDeclaredMethods(pg))
            {
                if (m.Name != "CalculatedCostAt" || m.ReturnType != typeof(int) || m.IsStatic) continue;
                h.Patch(m, null, new HarmonyMethod(typeof(PitSub), "Cost_Post"));
                n++;
            }
            if (n == 0) notes.Add("the sub-hauler: Vehicle Framework's cell cost was not found, so on the layers it keeps to water");
        }

        static Map GridMap(object grid)
        {
            Type t = grid.GetType();
            FieldInfo f;
            if (!gridMap.TryGetValue(t, out f))
            {
                f = null;
                foreach (FieldInfo x in AccessTools.GetDeclaredFields(t))
                    if (!x.IsStatic && (x.FieldType == typeof(Map) || typeof(MapComponent).IsAssignableFrom(x.FieldType))) { f = x; break; }
                gridMap[t] = f;
            }
            if (f == null) return null;
            object v = f.GetValue(grid);
            MapComponent mc = v as MapComponent;
            return mc != null ? mc.map : v as Map;
        }

        static void Cost_Post(object __instance, object[] __args, ref int __result)
        {
            if (__result < impassable) return;
            try
            {
                Map map = GridMap(__instance);
                if (map == null || Cesspit.IsSurface(map) || !Cesspit.IsPit(map)) return;
                IntVec3 c = IntVec3.Invalid;
                for (int i = 0; __args != null && i < __args.Length && !c.IsValid; i++)
                {
                    if (__args[i] is IntVec3) c = (IntVec3)__args[i];
                    else if (__args[i] is int && i == 0) c = map.cellIndices.IndexToCell((int)__args[i]);
                }
                if (!c.IsValid || !c.InBounds(map)) return;
                TerrainDef t = c.GetTerrain(map);
                if (t == null || t.passability == Traversability.Impassable) return;
                List<Thing> things = map.thingGrid.ThingsListAtFast(c);
                for (int i = 0; i < things.Count; i++)
                    if (things[i].def.passability == Traversability.Impassable && !(things[i] is Pawn)) return;
                __result = t.IsWater ? 0 : 1;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the sub-hauler on a layer's floor: " + e, 81224484); }
        }
    }

    // Live fish in a sub-hauler's hold weigh nothing.
    public class StatPart_SubHold : StatPart
    {
        public override void TransformValue(StatRequest req, ref float val)
        {
            Thing t = req.Thing;
            if (t == null || (!LiveFish.IsLive(t.def) && !(t is Corpse))) return;      // live fish, and (the grab arm) bodies
            Pawn_InventoryTracker inv = t.ParentHolder as Pawn_InventoryTracker;
            if (inv != null && PitSub.Is(inv.pawn)) val = 0f;
        }

        public override string ExplanationPart(StatRequest req) { return null; }
    }

    // A strike under way in a layer: the mark, the sub coming in, the catch, the sub going back up.
    public class PitStrikeMap : MapComponent
    {
        class Strike { public IntVec3 at; public int start; public Pawn sub; public bool taken; public int got, bodies; }

        const int Arrive = 600, Reach = 780, Leave = 900, End = 1080;
        readonly List<Strike> strikes = new List<Strike>();
        static Material subMat;

        public PitStrikeMap(Map map) : base(map) { }

        public static PitStrikeMap For(Map m) { return m == null ? null : m.GetComponent<PitStrikeMap>(); }

        public void Call(IntVec3 at, Pawn sub)
        {
            PitSub.Struck(sub);
            strikes.Add(new Strike { at = at, start = Find.TickManager.TicksGame, sub = sub });
            Messages.Message("The sub-hauler is on its way down: ten seconds.", new TargetInfo(at, map), MessageTypeDefOf.NeutralEvent, false);
        }

        public override void MapComponentTick()
        {
            if (strikes.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            for (int i = strikes.Count - 1; i >= 0; i--)
            {
                Strike s = strikes[i];
                int t = now - s.start;
                if (!s.taken && t >= Reach)
                {
                    s.taken = true;
                    try                 // the grab arm bites: a cloud of silt goes up over the mark
                    {
                        foreach (IntVec3 c in GenAdj.CellsOccupiedBy(s.at, Rot4.North, new IntVec2(3, 3)))
                            if (c.InBounds(map) && Rand.Chance(0.7f)) FleckMaker.ThrowDustPuffThick(c.ToVector3Shifted(), map, Rand.Range(1.2f, 2.2f), new Color(0.55f, 0.6f, 0.5f, 0.8f));
                    }
                    catch (Exception) { }
                    try { s.got = Collect(s); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the submarine strike: " + e, 81237032); }
                    string what = s.got == 0 && s.bodies == 0 ? "found nothing down in the marked water" : "took " + (s.got > 0 ? s.got + " fish alive" : "") + (s.got > 0 && s.bodies > 0 ? " and " : "") + (s.bodies > 0 ? s.bodies + (s.bodies == 1 ? " body" : " bodies") : "");
                    Messages.Message("The sub-hauler " + what + ".", new TargetInfo(s.at, map), s.got + s.bodies > 0 ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
                }
                if (t < Arrive && t % 60 == 0)        // a countdown over the marked water
                    MoteMaker.ThrowText(s.at.ToVector3Shifted() + new Vector3(0f, 0f, 1.4f), map, ((Arrive - t) / 60).ToString(), new Color(1f, 0.85f, 0.35f), 0.9f);
                if (t > Arrive && t < End && t % 7 == 0)
                {
                    Vector3 p = SubPos(s, t);
                    try { FleckMaker.ThrowAirPuffUp(p - new Vector3(1.6f, 0f, 0f), map); } catch (Exception) { }
                }
                if (t >= End) strikes.RemoveAt(i);
            }
        }

        int Collect(Strike s)
        {
            int n = 0;
            var found = new List<Pawn>();
            var bodies = new List<Corpse>();
            foreach (IntVec3 c in GenAdj.CellsOccupiedBy(s.at, Rot4.North, new IntVec2(3, 3)))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int k = 0; k < here.Count; k++)
                {
                    FishPawn f = here[k] as FishPawn;
                    if (f != null && !f.Dead && f.Downed && !PitCatch.Lassoed(f) && PitLeviathan.Of(f) == null && !found.Contains(f)) found.Add(f);
                    Corpse body = here[k] as Corpse;
                    if (body != null && !bodies.Contains(body)) bodies.Add(body);         // THE GRAB ARM: the dead too
                }
            }
            for (int i = 0; i < bodies.Count; i++)
            {
                if (bodies[i].Destroyed || !bodies[i].Spawned) continue;
                bodies[i].DeSpawn();
                PitSub.Take(s.sub, bodies[i]);
                s.bodies++;
            }
            for (int i = 0; i < found.Count; i++)
            {
                Thing l = PitCatch.LiveFrom(found[i]);
                if (l == null) continue;
                found[i].Destroy(DestroyMode.Vanish);
                PitSub.Take(s.sub, l);
                n++;
            }
            return n;
        }

        // In from the left edge of the view of the area, a hover over it, and away to the right.
        Vector3 SubPos(Strike s, int t)
        {
            Vector3 c = s.at.ToVector3Shifted();
            c.y = AltitudeLayer.MetaOverlays.AltitudeFor();
            if (t < Reach) return c + new Vector3(Mathf.Lerp(-22f, 0f, Mathf.SmoothStep(0f, 1f, (t - Arrive) / (float)(Reach - Arrive))), 0f, 0f);
            if (t < Leave) return c + new Vector3(0f, 0f, Mathf.Sin(t * 0.08f) * 0.12f);
            return c + new Vector3(Mathf.Lerp(0f, 26f, Mathf.Pow((t - Leave) / (float)(End - Leave), 1.6f)), 0f, 0.4f);
        }

        public override void MapComponentUpdate()
        {
            if (strikes.Count == 0 || Find.CurrentMap != map || RimWorld.Planet.WorldRendererUtility.WorldRendered) return;
            if (subMat == null) subMat = MaterialPool.MatFrom("OpenSeas/LiveFish/Submarine", ShaderDatabase.Transparent);
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < strikes.Count; i++)
            {
                Strike s = strikes[i];
                int t = now - s.start;
                if (t < Reach) GenDraw.DrawFieldEdges(new List<IntVec3>(GenAdj.CellsOccupiedBy(s.at, Rot4.North, new IntVec2(3, 3))), new Color(1f, 0.85f, 0.3f, 0.8f));
                if (t <= Arrive || t >= End) continue;
                Vector3 p = SubPos(s, t);
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(p, Quaternion.identity, new Vector3(5.25f, 1f, 3f)), subMat, 0);
            }
        }
    }

    // ---- the strike button, on a diver in a layer
    public static class PitStrikeButton
    {
        public static Command For(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled) return null;
            if (CesspitLayers.DepthOf(p.Map) < 1) return null;
            if (PitSub.Is(p)) return null;
            Pawn sub = PitSub.ParkedOn(CesspitDiving.Surface());
            if (sub == null) return null;
            Map map = p.Map;
            var c = new Command_Action
            {
                defaultLabel = "Call submarine strike",
                defaultDesc = "Mark a 3x3 area of water. Ten seconds later the sub-hauler comes down, takes every downed fish in it alive into its hold, and goes back up to the surface.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/LiveFish/SubmarineIcon", false) ?? BaseContent.BadTex,
            };
            if (PitSub.ReadyIn(sub) > 0) { c.Disable("The sub-hauler is ready again in " + PitSub.ReadyIn(sub).ToStringTicksToPeriod() + "."); return c; }
            c.action = delegate
            {
                var tp = new TargetingParameters { canTargetLocations = true, canTargetPawns = true, canTargetBuildings = false, canTargetItems = false };
                Find.Targeter.BeginTargeting(tp, delegate(LocalTargetInfo t)
                {
                    PitStrikeMap m = PitStrikeMap.For(map);
                    if (m != null && t.Cell.IsValid && PitSub.ReadyIn(sub) == 0) m.Call(t.Cell, sub);
                }, (Pawn)null, null, null);
            };
            return c;
        }
    }
}
