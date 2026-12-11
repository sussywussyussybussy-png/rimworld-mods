// LIVE FISH, SASHIMI, CAGES AND THE FISH FARM.
//
// A fish is two things:
//  - LIVE: what a line brings up. Every fish with an animal of its own (FishKinds.cs) has a live twin, made here at
//    startup: OS_Live_<fish>, "live tuna". One whole fish, kept wet. It is no food and is made into nothing, but it is
//    worth a good deal, more the bigger it is, and its rarity and counterpart carry over (CompFishGrade).
//    A fisher keeps what they land in their own inventory (Caught: LiveFishMap moves it there the tick after the
//    game has set it down). Set down anywhere but a cage, it swims off as the animal again, of the same rarity
//    (CompLiveFish, Release). Only cages, and the fishing crates on ships' decks, will store it (Accept_Post).
//  - SASHIMI: the flesh. The fish item of old (Fish_Tuna) is what a dead fish is cut into; its stacks read
//    "tuna sashimi" (CompFishGrade.TransformLabel), and cooking takes it as before. A dead fish is a corpse,
//    butchered like any other, and the bigger it was the more sashimi it gives (FishPawn.ButcherProducts).
//  - CAGES (Defs\LiveFish.xml; LiveFishPen says what each holds). A jar for the small fry, a cage, a shark pen, a
//    leviathan pen for anything at all, and a sealed pit cage for the cesspit's own fish, which no other cage holds.
//  - THE FISH FARM (CompFishFarm): every three days each kind of fish kept there two or more of has young, as many as
//    a quarter of them (at least one), each of two parents of that kind: its rarity between theirs, its look one of
//    theirs (LivePens.Cross). Too many kinds in one farm and none breed. Weight limits, tank beauty and the fish's
//    life in their cages: LivePens.cs.
//  - A colonist carrying live fish has a button, "Move live fish": choose which carried fish, then click the cage (JobDriver_StockCage).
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
    // On a cage's def: what it holds.
    public class LiveFishPen : DefModExtension
    {
        public float maxSize = 99f;     // the biggest body size it takes
        public bool pit;                // the cesspit's own fish, and only those
        public bool anyFish;            // every fish, the cesspit's too (the farm)
        public string only;             // just this one fish (the lumenfish tank, round 1267)
        public float maxMass;           // the most kilograms of fish it holds (0: no limit; the user, 11 Dec)
    }

    public static class LiveFish
    {
        public const string Prefix = "OS_Live_";
        public const string CategoryName = "OS_LiveFish";
        public const string JobName = "OS_StockCage";
        const string CrateName = "OS_FishingCrate";

        static readonly Dictionary<ThingDef, ThingDef> liveOf = new Dictionary<ThingDef, ThingDef>();
        static readonly Dictionary<ThingDef, ThingDef> fishOf = new Dictionary<ThingDef, ThingDef>();
        static readonly List<ThingDef> allLive = new List<ThingDef>();
        static bool made;
        static readonly MethodInfo cloner = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);
        static T Copy<T>(T o) where T : class { return o == null ? null : (T)cloner.Invoke(o, null); }

        public static List<ThingDef> AllLive { get { return allLive; } }
        public static ThingDef LiveOf(ThingDef fish) { ThingDef d; return fish != null && liveOf.TryGetValue(fish, out d) ? d : null; }
        public static ThingDef FishOf(ThingDef live) { ThingDef d; return live != null && fishOf.TryGetValue(live, out d) ? d : null; }
        public static bool IsLive(ThingDef d) { return d != null && fishOf.ContainsKey(d); }
        public static bool HasLive(ThingDef fish) { return fish != null && liveOf.ContainsKey(fish); }
        public static float SizeOf(ThingDef live) { FishInfo i = FishKinds.OfFish(FishOf(live)); return i == null ? 0.5f : i.size; }

        // ---- startup

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                MethodInfo pre = AccessTools.Method(typeof(DefGenerator), "GenerateImpliedDefs_PreResolve");
                if (pre == null) { notes.Add("live fish: NOT made (the game's def generator was not found)"); return; }
                h.Patch(pre, null, new HarmonyMethod(typeof(LiveFish), "Implied_Post"));
                MethodInfo acc = AccessTools.Method(typeof(StorageSettings), "AllowedToAccept", new[] { typeof(Thing) });
                if (acc != null) h.Patch(acc, null, new HarmonyMethod(typeof(LiveFish), "Accept_Post"));
                MethodInfo accDef = AccessTools.Method(typeof(StorageSettings), "AllowedToAccept", new[] { typeof(ThingDef) });
                if (accDef != null) h.Patch(accDef, null, new HarmonyMethod(typeof(LiveFish), "AcceptDef_Post"));
                MethodInfo giz = AccessTools.Method(typeof(Pawn), "GetGizmos");
                if (giz != null) h.Patch(giz, null, new HarmonyMethod(typeof(LiveFish), "Gizmos_Post"));
                notes.Add("live fish: caught alive, kept in cages, bred in farms");
            }
            catch (Exception e) { notes.Add("live fish: NOT patched: " + e.Message); }
        }

        static void Implied_Post()
        {
            if (made) return;
            made = true;
            try { Make(); }
            catch (Exception e) { Log.Error("[Open Seas] live fish: " + e); }
        }

        static void Make()
        {
            ThingCategoryDef cat = DefDatabase<ThingCategoryDef>.GetNamedSilentFail(CategoryName);
            List<FishInfo> all = FishKinds.All;
            if (all == null) return;
            int n = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishInfo info = all[i];
                if (info == null || info.fish == null || info.kind == null || liveOf.ContainsKey(info.fish)) continue;
                if (DefDatabase<ThingDef>.GetNamedSilentFail(Prefix + info.fish.defName) != null) continue;
                try { MakeOne(info, cat); n++; }
                catch (Exception e) { Log.Warning("[Open Seas] a live " + info.fish.defName + ": " + e.Message); }
            }
            Log.Message("[Open Seas] live fish: " + n + " kinds can be caught alive.");
        }

        static void MakeOne(FishInfo info, ThingCategoryDef cat)
        {
            ThingDef f = info.fish;
            ThingDef d = Copy(f);
            d.defName = Prefix + f.defName;
            d.label = "live " + f.label;
            d.description = "A living " + f.label + ", thrashing in a pail of sea water.";
            d.generated = true;
            d.shortHash = 0;
            d.ingestible = null;
            d.tickerType = TickerType.Never;
            d.thingCategories = cat == null ? null : new List<ThingCategoryDef> { cat };
            d.tradeTags = null;
            d.thingSetMakerTags = null;
            d.modExtensions = null;
            d.comps = new List<CompProperties> { new CompProperties_FishGrade(), new CompProperties_LiveFish() };
            float s = Mathf.Max(0.05f, info.size);
            d.stackLimit = 1;          // one fish a stack, in every cage (the user, 11 Dec)
            float per = 1f;         // what a piece of its flesh is worth
            if (f.statBases != null)
                for (int i = 0; i < f.statBases.Count; i++)
                    if (f.statBases[i] != null && f.statBases[i].stat == StatDefOf.MarketValue) per = f.statBases[i].value;
            d.statBases = new List<StatModifier>
            {
                new StatModifier { stat = StatDefOf.MaxHitPoints, value = 40f },
                new StatModifier { stat = StatDefOf.MarketValue, value = Mathf.Round(12f + s * 70f + per * 20f) },
                new StatModifier { stat = StatDefOf.Mass, value = Mathf.Round((0.4f + s * 18f) * 10f) / 10f },
                new StatModifier { stat = StatDefOf.Flammability, value = 0f },
                new StatModifier { stat = StatDefOf.DeteriorationRate, value = 0f },
            };
            var g = new GraphicData();
            if (f.graphicData != null) g.CopyFrom(f.graphicData);
            d.graphicData = g;
            d.descriptionHyperlinks = new List<DefHyperlink> { new DefHyperlink(f) };
            d.inspectorTabsResolved = null;
            if (cat != null && cat.modContentPack != null) d.modContentPack = cat.modContentPack;
            d.ClearCachedData();
            DefGenerator.AddImpliedDef<ThingDef>(d, false);
            liveOf[f] = d;
            fishOf[d] = f;
            allLive.Add(d);
        }

        // ---- where they may be kept

        static void Accept_Post(StorageSettings __instance, Thing __0, ref bool __result)
        {
            if (!__result || __0 == null || !IsLive(__0.def)) return;
            __result = PenHolds(__instance.owner, __0.def) && LivePens.Room(OwnerThing(__instance.owner) as Building_Storage, __0);
        }

        static void AcceptDef_Post(StorageSettings __instance, ThingDef __0, ref bool __result)
        {
            if (!__result || !IsLive(__0)) return;
            __result = PenHolds(__instance.owner, __0);
        }

        public static bool PenHolds(IStoreSettingsParent owner, ThingDef live)
        {
            Thing b = OwnerThing(owner);
            if (b == null || b.def == null) return false;
            if (b.def.defName == CrateName) return true;
            LiveFishPen pen = b.def.GetModExtension<LiveFishPen>();
            return pen != null && Fits(pen, live);
        }

        public static bool Fits(LiveFishPen pen, ThingDef live)
        {
            ThingDef fish = FishOf(live);
            if (pen == null || fish == null) return false;
            if (!pen.only.NullOrEmpty()) return fish.defName == pen.only;
            if (!pen.anyFish && pen.pit != CesspitFish.IsPitFish(fish)) return false;
            return SizeOf(live) <= pen.maxSize;
        }

        // A live fish set down on a cage stays there. Looked up by the building on its cell, not by the cell's slot
        // group: storage mods (Adaptive Storage, stockpile groups) can give a cage's cells a slot group whose parent
        // is not the cage, and every fish put in was let go (the user, 11 Dec).
        public static bool InPen(Thing t)
        {
            if (t == null || !t.Spawned) return false;
            List<Thing> here = t.Position.GetThingList(t.Map);
            for (int i = 0; i < here.Count; i++)
            {
                Thing b = here[i];
                if (b is Building && b.def != null && (b.def.GetModExtension<LiveFishPen>() != null || b.def.defName == CrateName)) return true;
            }
            SlotGroup g = t.Position.GetSlotGroup(t.Map);
            return g != null && g.parent != null && PenHolds(g.parent, t.def);
        }

        // The cage a storage settings' owner stands for: the cage itself, or the first cage of a linked storage group.
        static Thing OwnerThing(object owner)
        {
            Thing b = owner as Thing;
            if (b != null) return b;
            if (owner == null) return null;
            try
            {
                FieldInfo f = AccessTools.Field(owner.GetType(), "members");
                System.Collections.IList m = f == null ? null : f.GetValue(owner) as System.Collections.IList;
                if (m != null)
                    for (int i = 0; i < m.Count; i++) { Thing t = m[i] as Thing; if (t != null) return t; }
                PropertyInfo pp = AccessTools.Property(owner.GetType(), "parent");
                if (pp != null) return pp.GetValue(owner, null) as Thing;
                FieldInfo pf = AccessTools.Field(owner.GetType(), "parent");
                if (pf != null) return pf.GetValue(owner) as Thing;
            }
            catch (Exception) { }
            return null;
        }

        // ---- set down, caught, let go

        static readonly List<Thing> landed = new List<Thing>();
        static readonly Dictionary<Thing, Pawn> caught = new Dictionary<Thing, Pawn>();

        public static void Landed(Thing t) { if (t != null && !landed.Contains(t)) landed.Add(t); }

        // Every tick (LiveFishMap): what was set down since goes to its fisher's pack, stays in its cage, or swims off.
        public static void Settle()
        {
            if (landed.Count == 0) return;
            var now = new List<Thing>(landed);
            landed.Clear();
            for (int i = 0; i < now.Count; i++)
            {
                Thing t = now[i];
                Pawn by;
                if (!caught.TryGetValue(t, out by)) by = null;
                caught.Remove(t);
                if (t == null || t.Destroyed || !t.Spawned) continue;
                try
                {
                    if (by != null && ToPack(t, by)) continue;
                    if (InPen(t)) continue;
                    Release(t);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a live fish set down: " + e, 81224311); }
            }
        }

        static bool ToPack(Thing t, Pawn by)
        {
            if (by.Dead || !by.Spawned || by.Map != t.Map || by.inventory == null) return false;
            Map map = t.Map;
            IntVec3 at = t.Position;
            t.DeSpawn();
            if (by.inventory.innerContainer.TryAdd(t, true)) return true;
            GenSpawn.Spawn(t, at, map);         // no room: it is set down again, and swims off
            return true;
        }

        // A live fish (or a stack of them) let go: the animal again, of the same rarity.
        public static void Release(Thing t)
        {
            FishInfo info = FishKinds.OfFish(FishOf(t.def));
            if (info == null || info.kind == null) return;
            Map map = t.Map;
            IntVec3 at = t.Position;
            CompFishGrade c = t.TryGetComp<CompFishGrade>();
            int grade = c == null ? FishGrade.Common : c.grade, look = c == null ? FishGrade.Plain : c.look;
            int n = Mathf.Clamp(t.stackCount, 1, 30);
            t.Destroy(DestroyMode.Vanish);
            for (int i = 0; i < n; i++)
            {
                Pawn p = PawnGenerator.GeneratePawn(info.kind, null);
                FishGrade.Give(p, grade, look);
                IntVec3 spot;              // they scatter a little as they go, each with a splash
                if (i == 0 || !CellFinder.TryFindRandomCellNear(at, map, 2, x => x.Standable(map), out spot)) spot = at;
                GenSpawn.Spawn(p, spot, map, Rot4.Random);
                try { FleckMaker.WaterSplash(spot.ToVector3Shifted(), map, Rand.Range(0.8f, 1.4f), 3f); } catch (Exception) { }
            }
            MoteMaker.ThrowText(at.ToVector3Shifted(), map, n > 1 ? "Released x" + n : "Released", new Color(0.75f, 0.95f, 1f), 2.5f);
        }

        // A fisher's catch, as the game made it: each fish in it is one live fish instead, for the fisher's pack.
        public static void Caught(Pawn who, List<Thing> got)
        {
            if (got == null) return;
            for (int i = 0; i < got.Count; i++)
            {
                Thing t = got[i];
                ThingDef live = t == null ? null : LiveOf(t.def);
                if (live == null) continue;
                Thing l = Alive(t.TryGetComp<CompFishGrade>(), live);
                got[i] = l;
                if (who == null) continue;
                if (caught.Count > 64) caught.Clear();
                caught[l] = who;
            }
        }

        // One live fish, of the rarity of what the game rolled for the catch (or rolled now, given none).
        public static Thing Alive(CompFishGrade from, ThingDef live)
        {
            Thing l;
            if (from != null) { CompFishGrade.nextGrade = from.grade; CompFishGrade.nextLook = from.look; }
            try { l = ThingMaker.MakeThing(live); }
            finally { CompFishGrade.nextGrade = -1; CompFishGrade.nextLook = -1; }
            l.stackCount = 1;
            CompFishGrade lc = l.TryGetComp<CompFishGrade>();
            if (lc != null && from != null) lc.caughtBy = from.caughtBy;
            return l;
        }

        // One live fish of this rarity and look (a fish farm's young, LivePens.Cross).
        public static Thing Alive(int grade, int look, ThingDef live)
        {
            Thing l;
            CompFishGrade.nextGrade = grade; CompFishGrade.nextLook = look;
            try { l = ThingMaker.MakeThing(live); }
            finally { CompFishGrade.nextGrade = -1; CompFishGrade.nextLook = -1; }
            l.stackCount = 1;
            return l;
        }

        // For a catch made away from a map (ShipFishing): the live fish of this kind, or null if it has none.
        public static Thing AliveOf(ThingDef fish)
        {
            ThingDef live = LiveOf(fish);
            return live == null ? null : Alive(null, live);
        }

        // ---- the button: put them in a cage

        static List<Thing> Carried(Pawn p)
        {
            var list = new List<Thing>();
            if (p.inventory == null) return list;
            ThingOwner<Thing> inv = p.inventory.innerContainer;
            for (int i = 0; i < inv.Count; i++) if (inv[i] != null && IsLive(inv[i].def)) list.Add(inv[i]);
            return list;
        }

        static bool HasRoom(Building_Storage pen, Thing t, Pawn p)
        {
            List<IntVec3> cells = pen.AllSlotCellsList();
            for (int i = 0; i < cells.Count; i++)
                if (StoreUtility.IsGoodStoreCell(cells[i], pen.Map, t, p, p.Faction)) return true;
            return false;
        }

        static Building_Storage PenFor(Pawn p, List<Thing> fish)
        {
            Building_Storage best = null;
            float bestD = float.MaxValue;
            foreach (Building b in p.Map.listerBuildings.allBuildingsColonist)
            {
                Building_Storage s = b as Building_Storage;
                if (s == null || !s.Spawned || (s.def.GetModExtension<LiveFishPen>() == null && s.def.defName != CrateName)) continue;
                float d = s.Position.DistanceToSquared(p.Position);
                if (d >= bestD) continue;
                bool any = false;
                for (int i = 0; i < fish.Count && !any; i++) any = HasRoom(s, fish[i], p);
                if (!any || !p.CanReach(s, PathEndMode.Touch, Danger.Deadly)) continue;
                best = s;
                bestD = d;
            }
            return best;
        }

        static IEnumerable<Gizmo> Gizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            if (Mover.IsVehicle(__instance))       // a vehicle: the sub-hauler's own buttons, unless its own patch gives them (PitCatch.cs)
            {
                if (!PitSub.LeaveVehicles) foreach (Gizmo g in PitSub.Buttons(__instance)) yield return g;
                yield break;
            }
            Command c = null;
            try { c = StockButton(__instance); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the live fish button: " + e, 81224312); }
            if (c != null) yield return c;
            Command s = null;
            try { s = PitStrikeButton.For(__instance); }         // THE SUBMARINE STRIKE (PitCatch.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the submarine strike button: " + e, 81224323); }
            if (s != null) yield return s;
        }

        static Command StockButton(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || p.inventory == null) return null;
            List<Thing> fish = Carried(p);
            if (fish.Count == 0) return null;
            JobDef jd = DefDatabase<JobDef>.GetNamedSilentFail(JobName);
            if (jd == null) return null;
            Building_Storage pen = PenFor(p, fish);
            var cmd = new Command_Action
            {
                defaultLabel = "Move live fish",
                defaultDesc = "Choose which of the live fish in " + p.LabelShort + "'s pack to move, then the tank, cage or crate to put them in. A live fish set down anywhere else swims off.",
                icon = fish[0].def.uiIcon ?? BaseContent.BadTex,
            };
            if (pen == null) { cmd.Disable("No cage here has room for " + (fish.Count == 1 ? "this fish." : "these fish.")); return cmd; }
            cmd.action = delegate
            {
                if (fish.Count == 1) { PickPen(p, fish[0], jd); return; }
                var opts = new List<FloatMenuOption>();
                for (int i = 0; i < fish.Count; i++)
                {
                    Thing t = fish[i];
                    opts.Add(new FloatMenuOption(t.LabelCap, delegate { PickPen(p, t, jd); }, t.def.uiIcon, Color.white));
                }
                Find.WindowStack.Add(new FloatMenu(opts));
            };
            return cmd;
        }

        // MOVE LIVE FISH (user request, 11 Dec): after the fish is chosen, the cage is clicked.
        static void PickPen(Pawn p, Thing fish, JobDef jd)
        {
            var tp = new TargetingParameters
            {
                canTargetPawns = false,
                canTargetBuildings = true,
                canTargetItems = false,
                mapObjectTargetsMustBeAutoAttackable = false,
                validator = delegate(TargetInfo ti)
                {
                    Building_Storage s = ti.Thing as Building_Storage;
                    return s != null && s.Spawned && (s.def.GetModExtension<LiveFishPen>() != null || s.def.defName == CrateName);
                }
            };
            Find.Targeter.BeginTargeting(tp, delegate(LocalTargetInfo target)
            {
                Building_Storage s = target.Thing as Building_Storage;
                if (s == null || fish.Destroyed || p.inventory == null || !p.inventory.innerContainer.Contains(fish)) return;
                if (!HasRoom(s, fish, p)) { Messages.Message("The " + s.LabelNoCount + " has no room for " + fish.LabelNoCount + ".", s, MessageTypeDefOf.RejectInput, false); return; }
                if (!p.CanReach(s, PathEndMode.Touch, Danger.Deadly)) { Messages.Message(p.LabelShort + " cannot reach the " + s.LabelNoCount + ".", s, MessageTypeDefOf.RejectInput, false); return; }
                Job j = JobMaker.MakeJob(jd, s, fish);
                p.jobs.TryTakeOrderedJob(j, JobTag.Misc);
            }, p);
        }

        // At the cage: every live fish in the pack that it takes and has room for.
        public static void Stock(Pawn p, Building_Storage pen, Thing only)
        {
            if (p == null || pen == null || !pen.Spawned || p.inventory == null) return;
            Map map = pen.Map;
            int put = 0;
            List<Thing> fish = Carried(p);
            if (only != null) { if (!fish.Contains(only)) return; fish = new List<Thing> { only }; }
            List<IntVec3> cells = pen.AllSlotCellsList();
            for (int i = 0; i < fish.Count; i++)
            {
                Thing t = fish[i];
                for (int k = 0; k < cells.Count; k++)
                {
                    if (t.Destroyed || !p.inventory.innerContainer.Contains(t)) break;
                    if (!StoreUtility.IsGoodStoreCell(cells[k], map, t, p, p.Faction)) continue;
                    int before = t.stackCount;
                    Thing dropped;
                    if (p.inventory.innerContainer.TryDrop(t, cells[k], map, ThingPlaceMode.Direct, out dropped))
                        put += before - (p.inventory.innerContainer.Contains(t) ? t.stackCount : 0);
                }
            }
            if (put > 0) MoteMaker.ThrowText(pen.DrawPos, map, "Stocked x" + put, 2.5f);
            else Messages.Message("There was no room for the fish in the " + pen.LabelNoCount + ".", pen, MessageTypeDefOf.RejectInput, false);
        }
    }

    public class CompProperties_LiveFish : CompProperties
    {
        public CompProperties_LiveFish() { compClass = typeof(CompLiveFish); }
    }

    // Set down: checked the next tick (LiveFish.Settle).
    public class CompLiveFish : ThingComp
    {
        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            if (!respawningAfterLoad) LiveFish.Landed(parent);
        }
    }

    public class LiveFishMap : MapComponent
    {
        public LiveFishMap(Map map) : base(map) { }

        public override void MapComponentTick()
        {
            try { LiveFish.Settle(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] live fish: " + e, 81224313); }
        }
    }

    public class JobDriver_StockCage : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            Toil put = ToilMaker.MakeToil("PutFishInCage");
            put.initAction = delegate { LiveFish.Stock(pawn, job.targetA.Thing as Building_Storage, job.targetB.Thing); };
            put.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return put;
        }
    }

    // THE FISH FARM: young, of their parents' rarity and counterpart.
    public class CompProperties_FishFarm : CompProperties
    {
        public int interval = 180000;
        public CompProperties_FishFarm() { compClass = typeof(CompFishFarm); }
    }

    public class CompFishFarm : ThingComp
    {
        int next = -1;
        CompProperties_FishFarm Props { get { return (CompProperties_FishFarm)props; } }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref next, "osNextBrood", -1);
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            int now = Find.TickManager.TicksGame;
            try { Stir(); } catch (Exception) { }
            if (next < 0) { next = now + Props.interval; return; }
            if (now < next) return;
            next = now + Props.interval;
            try { Breed(); Stir(); Stir(); Stir(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a fish farm breeding: " + e, 81224314); }
        }

        public override string CompInspectStringExtra()
        {
            if (next < 0) return null;
            string s = "Next brood in " + Mathf.Max(0, next - Find.TickManager.TicksGame).ToStringTicksToPeriod() + ".";
            Building_Storage farm = parent as Building_Storage;
            if (farm == null || !farm.Spawned) return s;
            Dictionary<ThingDef, List<Thing>> kinds = LivePens.BySpecies(farm);
            if (kinds.Count > LivePens.MostKinds) return s + "\nToo many kinds of fish (" + kinds.Count + ") to settle: none of them will breed. Keep " + LivePens.MostKinds + " kinds or fewer.";
            int pairs = 0;
            foreach (KeyValuePair<ThingDef, List<Thing>> kv in kinds) if (kv.Value.Count >= 2) pairs++;
            return s + "\n" + (pairs > 0 ? pairs + (pairs == 1 ? " kind of fish is" : " kinds of fish are") + " ready to breed." : "Needs two or more of the same fish to breed; their rarities and looks may differ.");
        }

        // The water stirs where fish are kept: a bubble or two over a cell with live fish in it.
        void Stir()
        {
            Building_Storage farm = parent as Building_Storage;
            if (farm == null || !farm.Spawned || farm.Map != Find.CurrentMap) return;
            List<IntVec3> cells = farm.AllSlotCellsList();
            for (int i = 0; i < cells.Count; i++)
            {
                List<Thing> here = cells[i].GetThingList(farm.Map);
                for (int k = 0; k < here.Count; k++)
                    if (LiveFish.IsLive(here[k].def) && Rand.Chance(0.5f))
                    {
                        FleckMaker.ThrowAirPuffUp(cells[i].ToVector3Shifted() + new Vector3(Rand.Range(-0.3f, 0.3f), 0f, Rand.Range(-0.3f, 0.3f)), farm.Map);
                        break;
                    }
            }
        }

        // MIXED BROODS (the user, 11 Dec): fish of one kind breed whatever their rarities and looks. Each young has two
        // parents picked from that kind; its rarity falls between theirs (LivePens.Cross), its look is one of theirs.
        // A farm with more than LivePens.MostKinds kinds in it is too unsettled for any of them to breed.
        void Breed()
        {
            Building_Storage farm = parent as Building_Storage;
            if (farm == null || !farm.Spawned) return;
            Map map = farm.Map;
            List<IntVec3> cells = farm.AllSlotCellsList();
            Dictionary<ThingDef, List<Thing>> kinds = LivePens.BySpecies(farm);
            if (kinds.Count > LivePens.MostKinds)
            {
                Messages.Message("The fish in the " + farm.LabelNoCount + " have not bred: " + kinds.Count + " kinds in one farm is too many for any of them to settle.", farm, MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            int bred = 0;
            bool full = false;
            foreach (KeyValuePair<ThingDef, List<Thing>> kv in kinds)
            {
                List<Thing> fish = kv.Value;
                if (fish.Count < 2 || full) continue;
                int young = Mathf.Max(1, fish.Count / 4);
                for (int y = 0; y < young; y++)
                {
                    Thing a = fish.RandomElement(), b = a;
                    for (int tries = 0; tries < 10 && b == a; tries++) b = fish.RandomElement();
                    if (b == a) break;
                    CompFishGrade ga = a.TryGetComp<CompFishGrade>(), gb = b.TryGetComp<CompFishGrade>();
                    int gradeA = ga == null ? FishGrade.Common : ga.grade, gradeB = gb == null ? FishGrade.Common : gb.grade;
                    int lookA = ga == null ? FishGrade.Plain : ga.look, lookB = gb == null ? FishGrade.Plain : gb.look;
                    Thing baby = LiveFish.Alive(LivePens.Cross(gradeA, gradeB), Rand.Bool ? lookA : lookB, kv.Key);
                    bool placed = false;
                    for (int c = 0; c < cells.Count && !placed; c++)
                        if (StoreUtility.IsGoodStoreCell(cells[c], map, baby, null, Faction.OfPlayer))
                            placed = GenPlace.TryPlaceThing(baby, cells[c], map, ThingPlaceMode.Direct);
                    if (!placed) { if (!baby.Destroyed && !baby.Spawned) baby.Destroy(DestroyMode.Vanish); full = true; break; }
                    bred++;
                }
            }
            if (bred > 0)
            {
                MoteMaker.ThrowText(farm.DrawPos, map, "Bred x" + bred, new Color(0.75f, 1f, 0.8f), 3f);
                Messages.Message("The fish in the " + farm.LabelNoCount + " have bred: " + bred + " young." + (full ? " The farm is full now." : ""), farm, MessageTypeDefOf.PositiveEvent, false);
            }
        }
    }

    // Each cage's storage list shows only what it takes; the fishing crates on decks take every live fish.
    [StaticConstructorOnStartup]
    public static class LiveFishSetup
    {
        static LiveFishSetup()
        {
            try
            {
                List<ThingDef> live = LiveFish.AllLive;
                foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
                {
                    if (d == null || d.building == null) continue;
                    LiveFishPen pen = d.GetModExtension<LiveFishPen>();
                    bool crate = d.defName == "OS_FishingCrate";
                    if (pen == null && !crate) continue;
                    for (int i = 0; i < live.Count; i++)
                    {
                        bool ok = crate || LiveFish.Fits(pen, live[i]);
                        if (d.building.fixedStorageSettings != null && d.building.fixedStorageSettings.filter != null) d.building.fixedStorageSettings.filter.SetAllow(live[i], ok);
                        if (d.building.defaultStorageSettings != null && d.building.defaultStorageSettings.filter != null) d.building.defaultStorageSettings.filter.SetAllow(live[i], ok);
                    }
                }
            }
            catch (Exception e) { Log.Error("[Open Seas] what each fish cage holds: " + e); }
        }
    }
}
