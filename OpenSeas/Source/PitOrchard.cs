// THE EGG ORCHARD (round 595), a stratum below the unbottom. Every 250 ticks on a cesspit layer, from PitHunt:
//  - HATCHLINGS GROW UP. Nobody knows what the orchard's hatchlings grow into, because they grow into anything: a
//    hatchling that has been on the layer for a quarter of a day turns, all at once, into some other creature of the
//    cesspit, from any layer of it (never a rare visitor). A few of them a dive, at most. What it becomes keeps
//    nobody's hours: it is not on this layer's list, so it slips away like any stray once nobody is watching.
//  - THE EGG MOTHER LAYS. While the orchard's rare visitor is on the layer, every hour or so a few new hatchlings come
//    out beside her, while there are not too many already.
//  - RIPE EGGS FALL (round 598). A diver standing under an egg tree (beside it) now and then has a clutch of ripe
//    eggs fall to them: two to five pit eggs, once a tree a dive. By night a brood eel (a brood oviraptor since redesign
//    76) within eight cells sees it happen and goes for the thief.
//  - EGGS LEFT LYING HATCH (round 598). Pit eggs left on the orchard's floor at night hatch now and then, one at a
//    time, into hatchlings (which may grow up into anything, as above). Carry them off or cook them.
//  - THE ORCHARD OMELETTE (round 1419, CompPitOmelette). Pit eggs make an orchard omelette at the pit sushi
//    counter (OS_PitOrchardOmelette, OS_PitMake_OrchardOmelette). Left lying about (spawned) HatchDays without being
//    eaten, one hatches on the plate: the omelette is gone, and a hatchling climbs out of it and makes for the nearest
//    water (spawned there, within HatchWater cells), or out of the door if there is none. A message.
//  - THE OVIRAPTOR SITS (round 1511, Brood). By night a brood oviraptor with pit eggs lying on the orchard's floor
//    within SitReach walks to the nearest and settles over them, arms spread (PitMapMemory.brooding, saved). Divers
//    within SitSeen who see it settle have "a brood oviraptor on the eggs" (OS_PitThought_OviraptorBrooding, +2); the
//    first time a dive, a message. Eggs kept warm under it hatch SatHatch times as often. It gets up at dawn. Take the
//    eggs out from under it and it goes for whoever has them (a diver carrying pit eggs within TakenReach, else the
//    nearest diver within TakenNear of it). ErrorOnce 81237332.
//  - THE CROSSBILL'S SNIPPING (round 1574). The pruner crossbill, curious, keeps beside a diver by day. A diver with
//    one within CrossbillReach who stands under an egg tree that has not dropped yet does not have to wait for it: the
//    crossbill hops up into the tree and goes over it, snipping the dead grey eggs off, and the ripe clutch falls to
//    them at once, CrossbillExtra eggs more than a tree gives on its own. They have "a crossbill went over the tree
//    for me" (OS_PitThought_CrossbillSnipped, +2). A brood oviraptor near enough at night still sees the eggs fall.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class CompPitOmelette : ThingComp
    {
        public const float HatchDays = 2f, HatchWater = 25f;
        int lying;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref lying, "osOmeletteLying", 0);
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            if (!parent.Spawned) return;
            lying += 250;
            if (lying < HatchDays * GenDate.TicksPerDay) return;
            try
            {
                Map map = parent.Map;
                IntVec3 at = parent.Position;
                lying = 0;
                if (parent.stackCount > 1) parent.SplitOff(1).Destroy(DestroyMode.Vanish); else parent.Destroy(DestroyMode.Vanish);
                IntVec3 water;
                bool wet = CellFinder.TryFindRandomCellNear(at, map, (int)HatchWater, delegate (IntVec3 c) { TerrainDef t = c.GetTerrain(map); return t != null && t.IsWater && c.Standable(map); }, out water);
                Pawn h = wet ? PitMenagerie.Spawn(PitOrchard.Hatchling, map, water) : null;
                MoteMaker.ThrowText(at.ToVector3Shifted(), map, "*crack*", 3f);
                Messages.Message("An orchard omelette left lying about too long has hatched on its plate: a crack along the fold, and a tiny wet hatchling climbed out of it, shook itself, and " + (h != null ? "made off for the water as fast as its legs would go." : "went out of the door, and nobody saw where."), h != null ? new LookTargets(h) : new LookTargets(at, map), MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the orchard omelette hatching: " + e, 81237099); }
        }
    }

    public class CompProperties_PitOmelette : CompProperties { public CompProperties_PitOmelette() { compClass = typeof(CompPitOmelette); } }

    public static class PitOrchard
    {
        public const string Key = "Orchard", Hatchling = "Fish_Pit_Hatchling", Mother = "Fish_Pit_EggMother";
        public const int GrowAfter = 15000, MostGrown = 4, LayEvery = 2500, MostHatchlings = 20;
        public const float Told = 20f;
        public const string Tree = "OS_PitFeature_EggTree", Eel = "Fish_Pit_BroodEel", YolkScar = "OS_PitYolkScar";
        public const float FallChance = 0.125f, HatchChance = 0.025f, EelSees = 8f;

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            int now = Find.TickManager.TicksGame;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            var hatchlings = new List<FishPawn>();
            FishPawn mother = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                if (f.Fish.defName == Hatchling && !f.Downed) hatchlings.Add(f);
                else if (f.Fish.defName == Mother) mother = f;
            }
            for (int i = 0; i < hatchlings.Count; i++) Grow(hatchlings[i], now, mem);
            if (mother != null && now % LayEvery < 250 && hatchlings.Count < MostHatchlings) Lay(mother);
            Fall(map, mem);
            try { PitEggWarden.Tick(map, mem); }        // the warden's row (PitEggWarden.cs, round 1279)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the warden's row: " + e, 81224496); }
            try { Brood(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the oviraptor on the eggs: " + e, 81237332); }
            if (PitBiomes.NightNow() && hatchlings.Count < MostHatchlings) Hatch(map, mem);
        }

        // ---------------------------------------------------------------- the oviraptor sits (round 1511)
        public const float SitReach = 10f, SitSeen = 8f, SatHatch = 4f, TakenReach = 12f, TakenNear = 4f;
        public const int SitTicks = 600;

        static void Brood(Map map, PitMapMemory mem)
        {
            ThingDef eggs = DefDatabase<ThingDef>.GetNamedSilentFail(PitLandmarks.Eggs);
            if (eggs == null) return;
            if (mem.brooding == null) mem.brooding = new Dictionary<int, int>();
            List<Thing> lying = map.listerThings.ThingsOfDef(eggs);
            var birds = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && f.Spawned && f.Fish != null && f.Fish.defName == Eel && f.Faction == null) birds.Add(f);
            }
            bool night = PitBiomes.NightNow();
            // those already sitting: still there, got up at dawn, or robbed
            foreach (int id in new List<int>(mem.brooding.Keys))
            {
                Pawn o = ById(birds, id);
                Thing egg = ThingById(lying, mem.brooding[id]);
                if (o == null || o.Downed || o.InMentalState || !night) { mem.brooding.Remove(id); continue; }
                if (egg == null) { mem.brooding.Remove(id); Robbed(o, map, eggs); continue; }
                if (!o.Position.InHorDistOf(egg.Position, 1.5f)) { mem.brooding.Remove(id); continue; }
                Sit(o);
            }
            if (!night || lying.Count == 0) return;
            for (int i = 0; i < birds.Count; i++)
            {
                Pawn o = birds[i];
                if (o.Downed || o.InMentalState || mem.brooding.ContainsKey(o.thingIDNumber)) continue;
                Thing best = null; float bd = SitReach * SitReach;
                for (int k = 0; k < lying.Count; k++)
                {
                    Thing t = lying[k];
                    if (!t.Spawned || mem.brooding.ContainsValue(t.thingIDNumber)) continue;
                    float dd = (t.Position - o.Position).LengthHorizontalSquared;
                    if (dd <= bd) { bd = dd; best = t; }
                }
                if (best == null) continue;
                if (o.Position.InHorDistOf(best.Position, 1.5f))
                {
                    mem.brooding[o.thingIDNumber] = best.thingIDNumber;
                    Sit(o);
                    MoteMaker.ThrowText(o.DrawPos, map, "*settles on the eggs*", 3f);
                    PitThoughts.Near(map, o.Position, SitSeen, "OS_PitThought_OviraptorBrooding");
                    if (!mem.toldBrood)
                    {
                        mem.toldBrood = true;
                        Messages.Message("A brood oviraptor has found pit eggs lying on the orchard's floor and settled down over them, slowly, feathered arms spread wide and the crest laid flat, the way it would sit on its own. Eggs kept warm like that hatch sooner. Taking them out from under it would be unwise.", new LookTargets(o), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                if (o.CurJobDef == JobDefOf.Goto && o.CurJob.targetA.Cell == best.Position) continue;
                if (!o.CanReach(best.Position, Verse.AI.PathEndMode.OnCell, Danger.Deadly)) continue;
                Job go = JobMaker.MakeJob(JobDefOf.Goto, best.Position);
                go.locomotionUrgency = LocomotionUrgency.Walk;
                o.jobs.StartJob(go, JobCondition.InterruptForced);
            }
        }

        static void Sit(Pawn o)
        {
            if (o.jobs == null || o.CurJobDef == JobDefOf.Wait) return;
            Job sit = JobMaker.MakeJob(JobDefOf.Wait);
            sit.expiryInterval = SitTicks;
            o.jobs.StartJob(sit, JobCondition.InterruptForced);
        }

        // the eggs it was sitting on are gone, and not hatched: whoever has them, or whoever is standing over it
        static void Robbed(Pawn o, Map map, ThingDef eggs)
        {
            Pawn thief = null; float bd = float.MaxValue;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Dead || p.Downed) continue;
                float dd = (p.Position - o.Position).LengthHorizontalSquared;
                bool has = (p.carryTracker != null && p.carryTracker.CarriedThing != null && p.carryTracker.CarriedThing.def == eggs)
                    || (p.inventory != null && p.inventory.innerContainer.Contains(eggs));
                if (has && dd <= TakenReach * TakenReach) dd -= 10000f;      // whoever has eggs on them first
                else if (dd > TakenNear * TakenNear) continue;
                if (dd < bd) { bd = dd; thief = p; }
            }
            if (thief == null || o.mindState == null) return;
            if (!o.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter, null, true, transitionSilently: true)) return;
            o.mindState.enemyTarget = thief;
            MoteMaker.ThrowText(o.DrawPos, map, "*crest up*", 3f);
            Messages.Message(thief.LabelShort + " took the pit eggs a brood oviraptor was sitting on, out from under it, and it has got up off the silt with its crest raised and its arms spread, and it is coming for them.", new LookTargets(o), MessageTypeDefOf.ThreatSmall, false);
        }

        static Pawn ById(List<Pawn> ps, int id)
        {
            for (int i = 0; i < ps.Count; i++) if (ps[i].thingIDNumber == id) return ps[i];
            return null;
        }

        static Thing ThingById(List<Thing> ts, int id)
        {
            for (int i = 0; i < ts.Count; i++) if (ts[i].thingIDNumber == id && ts[i].Spawned) return ts[i];
            return null;
        }

        static void Fall(Map map, PitMapMemory mem)
        {
            ThingDef eggs = DefDatabase<ThingDef>.GetNamedSilentFail(PitLandmarks.Eggs);
            if (eggs == null) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            List<Pawn> bills = PitLido.Alive(map, Crossbill);
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn d = ours[j];
                if (d.Dead || d.Downed) continue;
                Pawn bill = null;                                       // a pruner crossbill with them (round 1574)
                for (int b = 0; b < bills.Count; b++)
                    if ((bills[b].Faction == null || bills[b].Faction == Faction.OfPlayer) && !bills[b].InMentalState && bills[b].Position.InHorDistOf(d.Position, CrossbillReach)) { bill = bills[b]; break; }
                if (bill == null && !Rand.Chance(FallChance)) continue;
                Thing tree = null;
                foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(d))
                {
                    if (!c.InBounds(map)) continue;
                    List<Thing> at = c.GetThingList(map);
                    for (int k = 0; k < at.Count; k++) if (at[k].def.defName == Tree && !mem.picked.Contains(at[k].thingIDNumber)) { tree = at[k]; break; }
                    if (tree != null) break;
                }
                if (tree == null) continue;
                mem.picked.Add(tree.thingIDNumber);
                Thing clutch = ThingMaker.MakeThing(eggs);
                clutch.stackCount = Rand.RangeInclusive(2, 5) + (bill != null ? CrossbillExtra : 0);
                int fell = clutch.stackCount;
                GenPlace.TryPlaceThing(clutch, d.Position, map, ThingPlaceMode.Near);
                try { OrchardFather.Picked(map, d.Position); }      // the eggs are his (PitOrchardFather.cs)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Orchard Father's eggs: " + e, 81241713); }
                if (bill != null)
                {
                    try { Snipped(bill, d, tree, fell, map); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the crossbill's snipping: " + e, 81237641); }
                }
                Pawn eel = PitBiomes.NightNow() ? Nearest(map, Eel, d.Position, EelSees) : null;
                if (eel != null && eel.mindState != null && eel.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter, null, true, transitionSilently: true))
                    Messages.Message("A clutch of ripe eggs fell from an egg tree to " + d.LabelShort + ", and a brood oviraptor saw it happen. It is coming for them.", new LookTargets(eel), MessageTypeDefOf.ThreatSmall, false);
                else if (!mem.toldEggs && bill == null)
                    Messages.Message("A clutch of ripe eggs has fallen from an egg tree to " + d.LabelShort + ". Each tree drops its ripe ones once, to whoever stands under it.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
                mem.toldEggs = true;
            }
        }

        // ---------------------------------------------------------------- the crossbill's snipping (round 1574)
        public const string Crossbill = "Fish_Pit_PrunerCrab";
        public const float CrossbillReach = 3f;
        public const int CrossbillExtra = 2;

        static void Snipped(Pawn bill, Pawn d, Thing tree, int fell, Map map)
        {
            MoteMaker.ThrowText(tree.DrawPos, map, "*snip, snip*", 3f);
            if (bill.jobs != null)
            {
                IntVec3 to = CellFinder.RandomClosewalkCellNear(tree.Position, map, 1);
                if (to.IsValid && to != bill.Position) bill.jobs.StartJob(JobMaker.MakeJob(JobDefOf.GotoWander, to), JobCondition.InterruptOptional);
            }
            PitThoughts.Give(d, "OS_PitThought_CrossbillSnipped");
            Messages.Message("The pruner parrotfish keeping by " + d.LabelShort + " swam up into the egg tree over their head and went along every branch of it, snip, snip, with its crossed beak, and the dead grey eggs dropped off into the silt; and then the ripe clutch came down to " + d.LabelShort + " all at once, " + fell + " eggs, more than a tree gives on its own.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
        }

        static Pawn Nearest(Map map, string defName, IntVec3 to, float within)
        {
            Pawn best = null; float bd = within * within;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != defName || f.Faction != null) continue;
                float dd = (f.Position - to).LengthHorizontalSquared;
                if (dd <= bd) { bd = dd; best = f; }
            }
            return best;
        }

        static void Hatch(Map map, PitMapMemory mem)
        {
            ThingDef eggs = DefDatabase<ThingDef>.GetNamedSilentFail(PitLandmarks.Eggs);
            if (eggs == null) return;
            List<Thing> lying = map.listerThings.ThingsOfDef(eggs);
            for (int i = lying.Count - 1; i >= 0; i--)
            {
                Thing t = lying[i];
                bool warm = mem.brooding != null && mem.brooding.ContainsValue(t.thingIDNumber);     // under an oviraptor (round 1511)
                if (!t.Spawned || !Rand.Chance(HatchChance * (warm ? SatHatch : 1f))) continue;
                Pawn h = PitTricks.Make(Hatchling);
                if (h == null) return;
                IntVec3 at = t.Position;
                int tid = t.thingIDNumber;
                if (t.stackCount > 1) t.SplitOff(1).Destroy(DestroyMode.Vanish); else t.Destroy(DestroyMode.Vanish);
                if (warm && t.Destroyed) foreach (KeyValuePair<int, int> kv in new List<KeyValuePair<int, int>>(mem.brooding)) if (kv.Value == tid) mem.brooding.Remove(kv.Key);
                GenSpawn.Spawn(h, at, map, Rot4.Random);
                if (warm) MoteMaker.ThrowText(at.ToVector3Shifted(), map, "*hatched under it*", 3f);
                if (mem.toldHatch) continue;
                IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int j = 0; j < ours.Count; j++)
                    if (ours[j].Position.InHorDistOf(at, Told))
                    {
                        mem.toldHatch = true;
                        Messages.Message("One of the pit eggs left lying on the orchard's floor has hatched. Pit eggs left here at night will.", new LookTargets(h), MessageTypeDefOf.NeutralEvent, false);
                        break;
                    }
            }
        }

        static void Grow(FishPawn f, int now, PitMapMemory mem)
        {
            int since;
            if (!mem.hatched.TryGetValue(f.thingIDNumber, out since)) { mem.hatched[f.thingIDNumber] = now; return; }
            if (mem.grown >= MostGrown || now - since < GrowAfter) return;
            string into = Into();
            Pawn adult = into == null ? null : PitTricks.Make(into);
            if (adult == null) return;
            Map map = f.Map;
            IntVec3 at = f.Position;
            mem.hatched.Remove(f.thingIDNumber);
            mem.grown++;
            f.Destroy(DestroyMode.Vanish);
            GenSpawn.Spawn(adult, at, map, Rot4.Random);
            // THE YOLK SCAR (round 1280): what grew up out of the orchard keeps a mark of it, and the pit log remembers
            try
            {
                HediffDef scar = DefDatabase<HediffDef>.GetNamedSilentFail(YolkScar);
                if (scar != null && adult.health != null) adult.health.AddHediff(scar);
                PitLog log = PitLog.Get;
                if (log != null && !log.yolkScarred.Contains(into)) log.yolkScarred.Add(into);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the yolk scar: " + e, 81224497); }
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int j = 0; j < ours.Count; j++)
                if (ours[j].Position.InHorDistOf(at, Told))
                {
                    Messages.Message("A hatchling in the egg orchard has grown up, all at once, into " + Find.ActiveLanguageWorker.WithIndefiniteArticle(adult.def.label) + ". So that is what they become; or one of the things. It still has the yolk scar on its belly.",
                        new LookTargets(adult), MessageTypeDefOf.NeutralEvent, false);
                    break;
                }
        }

        // anything from any layer's day or night list, but not a hatchling again and never a rare visitor
        static string Into()
        {
            var kinds = new List<string>();
            List<PitBiome> bs = PitBiomes.All;
            for (int i = 0; i < bs.Count; i++)
            {
                Add(kinds, bs[i].day);
                Add(kinds, bs[i].night);
            }
            return kinds.Count == 0 ? null : kinds.RandomElement();
        }

        static void Add(List<string> kinds, string[] list)
        {
            if (list == null) return;
            for (int i = 0; i < list.Length; i++)
            {
                string k = list[i];
                if (k == Hatchling || PitBiomes.IsRare(k) || kinds.Contains(k)) continue;
                kinds.Add(k);
            }
        }

        static void Lay(FishPawn mother)
        {
            Map map = mother.Map;
            int n = Rand.RangeInclusive(1, 3);
            for (int i = 0; i < n; i++)
            {
                IntVec3 at;
                if (!CellFinder.TryFindRandomReachableNearbyCell(mother.Position, map, 4, TraverseParms.For(TraverseMode.PassDoors), c => c.Standable(map), null, out at)) continue;
                Pawn h = PitTricks.Make(Hatchling);
                if (h != null) GenSpawn.Spawn(h, at, map, Rot4.Random);
            }
        }
    }
}
