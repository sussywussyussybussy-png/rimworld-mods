// CATCHING ALIVE IN THE CESSPIT: the small-net gun, the aqua-lasso and the submarine strike (LiveFish.cs is what a
// live fish is). By size: small (body size up to 0.5), medium (up to 2.5), large (above that).
//
//  - THE SMALL-NET GUN (OS_Gun_FishNet; Projectile_FishNet). Its net hits a downed small fish: the fish is gathered,
//    alive, into the shooter's pack. On anything else it is a light knock and no more.
//  - THE AQUA-LASSO (OS_AquaLasso, carried in the pack; FloatMenuOptionProvider_Lasso, JobDriver_Lasso). Right-click
//    a downed medium fish with a lasso in the pack (one lasso a fish) to throw it. A rope is drawn between them, and
//    the fish follows its holder, downed for good and kept alive whatever is done to it (OS_Lassoed; FishPawn.Kill and
//    PreApplyDamage ask Lassoed). Each fish on a rope slows its holder by a twentieth (StatPart_Towing). It comes
//    along when the holder goes from layer to layer (Moved, from CesspitDiving.Move); brought up to the surface, it is
//    a live fish in the pack. If the holder goes down, the rope slips and the fish is free.
//  - THE SUBMARINE STRIKE (OS_SubHauler, a building for the cesspit's surface, after research; Building_SubHauler,
//    PitStrikeMap). A diver in a layer with a sub-hauler on the surface has "Call submarine strike": it marks a
//    3x3 area. Ten seconds later the sub comes in, takes every downed fish in the area alive into its hold, and goes
//    back up. The hold has no limit. Five minutes between strikes, per sub-hauler. On the surface the sub-hauler can
//    let its catch out into cages.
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

        public PitCatch(Game game) { }

        public static PitCatch Get { get { return Current.Game == null ? null : Current.Game.GetComponent<PitCatch>(); } }

        public override void ExposeData()
        {
            base.ExposeData();
            if (Scribe.mode == LoadSaveMode.Saving) { tmpA = new List<Pawn>(fish); tmpB = new List<Pawn>(holders); }
            Scribe_Collections.Look(ref tmpA, "osLassoFish", LookMode.Reference);
            Scribe_Collections.Look(ref tmpB, "osLassoHolders", LookMode.Reference);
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
            if (fish.Count == 0 || Find.TickManager.TicksGame % 20 != 0) return;
            try
            {
                for (int i = fish.Count - 1; i >= 0; i--)
                {
                    Pawn f = fish[i], by = holders[i];
                    if (f == null || f.Destroyed || f.Dead) { fish.RemoveAt(i); holders.RemoveAt(i); continue; }
                    if (by == null || by.Destroyed || by.Dead || by.Downed || !by.Spawned || !f.Spawned || by.Map != f.Map) { Untie(i, "The rope slips"); continue; }
                    if (Find.TickManager.TicksGame % 120 == 0) Keep(f);
                    if (f.Position.DistanceTo(by.Position) <= 2.2f) continue;
                    IntVec3 c = Behind(by, f.Map);
                    if (!c.IsValid) continue;
                    f.Position = c;
                    f.Notify_Teleported(false, true);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a lassoed fish following: " + e, 81224321); }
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
                GenDraw.DrawLineBetween(a, b, rope, 0.07f);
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
                if (Cesspit.IsSurface(to))
                {
                    c.Untie(i, null);
                    string label = f.LabelShort;
                    if (Bag(f, p)) Messages.Message(p.LabelShortCap + " has brought up a live " + label + ".", p, MessageTypeDefOf.PositiveEvent, false);
                    continue;
                }
                if (f.Spawned) f.DeSpawn();
                IntVec3 at = p.Position;
                IntVec3 near = Behind(p, to);
                GenSpawn.Spawn(f, near.IsValid ? near : at, to);
            }
        }

        // ---- startup: the towing on the move speed, and the hooks

        public static void Patch(Harmony h, List<string> notes)
        {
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
            if (f != null && f.Downed && PitCatch.Small(f) && !PitCatch.Lassoed(f) && by != null)
            {
                Map map = Map;
                Vector3 at = f.DrawPos;
                string label = f.LabelShort;
                if (PitCatch.Bag(f, by))
                {
                    MoteMaker.ThrowText(at, map, "Netted: " + label, new Color(0.75f, 0.95f, 1f), 2.5f);
                    base.Impact(null, blockedByShield);
                    return;
                }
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

        protected override FloatMenuOption GetSingleOptionFor(Pawn clickedPawn, FloatMenuContext context)
        {
            Pawn by = context.FirstSelectedPawn;
            if (by == null || !(clickedPawn is FishPawn) || !clickedPawn.Downed || PitCatch.Lassos(by) == 0) return null;
            if (!PitCatch.Medium(clickedPawn)) return null;
            string no = PitCatch.CannotLasso(by, clickedPawn);
            string label = "Lasso " + clickedPawn.LabelShort;
            if (no != null) return new FloatMenuOption(label + " (" + no + ")", null);
            if (!by.CanReach(clickedPawn, PathEndMode.Touch, Danger.Deadly)) return new FloatMenuOption(label + " (cannot reach)", null);
            JobDef jd = DefDatabase<JobDef>.GetNamedSilentFail(PitCatch.LassoJobName);
            if (jd == null) return null;
            Pawn target = clickedPawn;
            return FloatMenuUtility.DecoratePrioritizedTask(new FloatMenuOption(label, delegate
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

    // ---- the sub-hauler: on the surface, its hold of live fish
    public class Building_SubHauler : Building, IThingHolder
    {
        ThingOwner<Thing> hold;
        public int lastStrike = -999999;

        public Building_SubHauler() { hold = new ThingOwner<Thing>(this, false); }

        public ThingOwner GetDirectlyHeldThings() { return hold; }
        public void GetChildHolders(List<IThingHolder> outChildren) { ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, GetDirectlyHeldThings()); }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Deep.Look(ref hold, "osHold", this);
            Scribe_Values.Look(ref lastStrike, "osLastStrike", -999999);
            if (hold == null) hold = new ThingOwner<Thing>(this, false);
        }

        public int ReadyIn { get { return Mathf.Max(0, lastStrike + PitCatch.StrikeCooldown - Find.TickManager.TicksGame); } }

        public void Take(Thing t) { if (t != null && !hold.TryAdd(t, true)) t.Destroy(DestroyMode.Vanish); }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            int n = 0;
            for (int i = 0; i < hold.Count; i++) n += hold[i].stackCount;
            string mine = "In the hold: " + (n == 0 ? "nothing" : n + " live fish") + "\n" + (ReadyIn > 0 ? "Next strike ready in " + ReadyIn.ToStringTicksToPeriod() : "Ready for a strike");
            return s.NullOrEmpty() ? mine : s + "\n" + mine;
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (Faction != Faction.OfPlayer || hold.Count == 0) yield break;
            var c = new Command_Action
            {
                defaultLabel = "Let the catch out",
                defaultDesc = "Put the live fish in the hold into cages on this map that have room for them.",
                icon = hold[0].def.uiIcon ?? BaseContent.BadTex,
                action = Unload,
            };
            yield return c;
        }

        void Unload()
        {
            int put = 0;
            var pens = new List<Building_Storage>();
            foreach (Building b in Map.listerBuildings.allBuildingsColonist)
            {
                Building_Storage s = b as Building_Storage;
                if (s != null && (s.def.GetModExtension<LiveFishPen>() != null || s.def.defName == "OS_FishingCrate")) pens.Add(s);
            }
            for (int i = hold.Count - 1; i >= 0; i--)
            {
                Thing t = hold[i];
                bool done = false;
                for (int p = 0; p < pens.Count && !done; p++)
                {
                    List<IntVec3> cells = pens[p].AllSlotCellsList();
                    for (int k = 0; k < cells.Count && !done; k++)
                    {
                        if (!StoreUtility.IsGoodStoreCell(cells[k], Map, t, null, Faction.OfPlayer)) continue;
                        int n = t.stackCount;
                        Thing dropped;
                        if (hold.TryDrop(t, cells[k], Map, ThingPlaceMode.Direct, out dropped)) { put += n - (hold.Contains(t) ? t.stackCount : 0); done = !hold.Contains(t); }
                    }
                }
            }
            if (put > 0) Messages.Message("The sub-hauler has let " + put + " live fish out into cages.", this, MessageTypeDefOf.PositiveEvent, false);
            else Messages.Message("No cage here has room for what is in the sub-hauler's hold.", this, MessageTypeDefOf.RejectInput, false);
        }

        // The sub-hauler on the cesspit's surface, if there is one.
        public static Building_SubHauler On(Map surface)
        {
            if (surface == null) return null;
            Building_SubHauler best = null;
            foreach (Building b in surface.listerBuildings.allBuildingsColonist)
            {
                Building_SubHauler s = b as Building_SubHauler;
                if (s == null) continue;
                if (best == null || s.ReadyIn < best.ReadyIn) best = s;
            }
            return best;
        }
    }

    // A strike under way in a layer: the mark, the sub coming in, the catch, the sub going back up.
    public class PitStrikeMap : MapComponent
    {
        class Strike { public IntVec3 at; public int start; public Building_SubHauler sub; public bool taken; public int got; }

        const int Arrive = 600, Reach = 780, Leave = 900, End = 1080;
        readonly List<Strike> strikes = new List<Strike>();
        static Material subMat;

        public PitStrikeMap(Map map) : base(map) { }

        public static PitStrikeMap For(Map m) { return m == null ? null : m.GetComponent<PitStrikeMap>(); }

        public void Call(IntVec3 at, Building_SubHauler sub)
        {
            sub.lastStrike = Find.TickManager.TicksGame;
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
                    try { s.got = Collect(s); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the submarine strike: " + e, 81224322); }
                    string what = s.got == 0 ? "found nothing down in the marked water" : "took " + s.got + " fish alive";
                    Messages.Message("The sub-hauler " + what + ".", new TargetInfo(s.at, map), s.got > 0 ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
                }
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
            foreach (IntVec3 c in GenAdj.CellsOccupiedBy(s.at, Rot4.North, new IntVec2(3, 3)))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int k = 0; k < here.Count; k++)
                {
                    FishPawn f = here[k] as FishPawn;
                    if (f != null && !f.Dead && f.Downed && !PitCatch.Lassoed(f) && !found.Contains(f)) found.Add(f);
                }
            }
            for (int i = 0; i < found.Count; i++)
            {
                Thing l = PitCatch.LiveFrom(found[i]);
                if (l == null) continue;
                found[i].Destroy(DestroyMode.Vanish);
                if (s.sub != null && !s.sub.Destroyed) s.sub.Take(l); else l.Destroy(DestroyMode.Vanish);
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
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(p, Quaternion.identity, new Vector3(5f, 1f, 2.5f)), subMat, 0);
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
            Building_SubHauler sub = Building_SubHauler.On(CesspitDiving.Surface());
            if (sub == null) return null;
            Map map = p.Map;
            var c = new Command_Action
            {
                defaultLabel = "Call submarine strike",
                defaultDesc = "Mark a 3x3 area of water. Ten seconds later the sub-hauler comes down, takes every downed fish in it alive into its hold, and goes back up to the surface.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/LiveFish/Submarine", false) ?? BaseContent.BadTex,
            };
            if (sub.ReadyIn > 0) { c.Disable("The sub-hauler is ready again in " + sub.ReadyIn.ToStringTicksToPeriod() + "."); return c; }
            c.action = delegate
            {
                var tp = new TargetingParameters { canTargetLocations = true, canTargetPawns = true, canTargetBuildings = false, canTargetItems = false };
                Find.Targeter.BeginTargeting(tp, delegate(LocalTargetInfo t)
                {
                    PitStrikeMap m = PitStrikeMap.For(map);
                    if (m != null && t.Cell.IsValid && sub.ReadyIn == 0) m.Call(t.Cell, sub);
                }, (Pawn)null, null, null);
            };
            return c;
        }
    }
}
