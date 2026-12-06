// What Mother Carey leaves, and the gear for fighting her (Design/briefs/mother-carey.md, sections 4 and 6;
// Defs\CareyLoot.xml).
//
// Her remains: when she dies she comes down whole, and lies where she fell (drawn by CareySea, the way she flew). A
// colonist told to take what she left works at the body for a while and comes away with her pinions, her down, a
// talon, her gizzard stones, the wishbone, the band off her right leg, her meat and her skin - and, if she died in
// mourning, a storm petrel that would not leave her, in a bottle. Left alone, the body goes back to the sea birds in
// fifteen days.
//
//   Roc pinion       - a flight feather taller than a person, as a two-handed weapon. Like the pincer and Hammerfall,
//                      the weapon's comp gives its holder a hediff with three commands: Gust (a cone of wind that
//                      shoves people back and puts out fires), Updraft (a leap of up to eighteen tiles, over walls
//                      and water) and Feather volley (seven quills thrown at once).
//   Mother Carey's mantle - a cloak made from her down at a tailor's bench. Cold hardly touches the wearer and rain
//                      does not wet them; her falls and throws, the crab's and the whale's, become glides.
//   Roc down         - the best insulating fabric there is, in small amounts.
//   Talon            - a knife, more or less. Gizzard stones - smooth, and worth a lot.
//   The wishbone     - two colonists pull it: one gets an inspiration, the other sulks.
//   The survey band  - somebody ringed her once. Reading it is a quest lead.
//   A petrel in a bottle - it knows the weather a day ahead (and the weather keeps to what it says).
//
// Fighting her: fish left in the open brings her down to it, once a fight (gulls do not learn, but she does that
// much); a storm net or a harpoon that hits her while she is low holds her there for a few seconds. In mourning her
// petrels fly in three moving flocks thick enough to block a line of fire. Her spit (stomach oil) mats clothing:
// it lets the cold in, slows, and burns very well, until it is washed off in water or rain.
// Log.ErrorOnce keys 81223318 to 81223326.
using System;
using System.Collections.Generic;
using HarmonyLib;
using LudeonTK;
using RimWorld;
using RimWorld.QuestGen;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    [StaticConstructorOnStartup]
    public static class CareyLootTex
    {
        public static readonly Texture2D Gust = ContentFinder<Texture2D>.Get("OpenSeas/Carey/PinionGust", false) ?? BaseContent.BadTex;
        public static readonly Texture2D Updraft = ContentFinder<Texture2D>.Get("OpenSeas/Carey/PinionUpdraft", false) ?? BaseContent.BadTex;
        public static readonly Texture2D Volley = ContentFinder<Texture2D>.Get("OpenSeas/Carey/PinionVolley", false) ?? BaseContent.BadTex;
        public static readonly Material Net = MaterialPool.MatFrom("OpenSeas/Carey/NetCast", ShaderDatabase.Transparent);
    }

    public static class CareyGear
    {
        public const int GustCooldown = 900, UpdraftCooldown = 1200, VolleyCooldown = 900;
        public const float UpdraftRange = 18f, VolleyRange = 26f;

        static HediffDef bearer, oiled, mantleWorn;
        static ThingDef mantle;
        static DamageDef net;
        static bool defsTried;

        static void Defs()
        {
            if (defsTried) return;
            defsTried = true;
            bearer = DefDatabase<HediffDef>.GetNamedSilentFail("OS_RocPinionBearer");
            oiled = DefDatabase<HediffDef>.GetNamedSilentFail("OS_CareyOil");
            mantleWorn = DefDatabase<HediffDef>.GetNamedSilentFail("OS_CareyMantleWorn");
            mantle = DefDatabase<ThingDef>.GetNamedSilentFail("OS_CareyMantle");
            net = DefDatabase<DamageDef>.GetNamedSilentFail("OS_Net");
        }

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                h.Patch(AccessTools.Method(typeof(Verb), "CanHitTargetFrom", new[] { typeof(IntVec3), typeof(LocalTargetInfo) }), null,
                    new HarmonyMethod(typeof(CareyGear), "CanHit_Post"));
                notes.Add("Mother Carey's petrels: ready");
            }
            catch (Exception e) { Log.Error("[Open Seas] Mother Carey's petrels: " + e); notes.Add("Mother Carey's petrels: FAILED"); }
        }

        // ------------------------------------------------------------------ the flock: no shooting through it
        static void CanHit_Post(Verb __instance, IntVec3 root, LocalTargetInfo targ, ref bool __result)
        {
            if (!__result || CareySea.flocking == null) return;
            try
            {
                if (__instance == null || __instance.caster == null || __instance.verbProps == null || __instance.verbProps.IsMeleeAttack) return;
                CareySea s = CareySea.flocking;
                if (__instance.caster.Map != s.map || !s.FlocksUp) return;
                if (s.FlockBlocks(root, targ.Cell)) __result = false;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Mother Carey's petrels in the line of fire: " + e, 81223319); }
        }

        // ------------------------------------------------------------------ the pinion
        public static bool HoldingPinion(Pawn p)
        {
            return p != null && p.equipment != null && p.equipment.Primary != null && p.equipment.Primary.def.defName == "OS_RocPinion";
        }

        public static void Grant(Pawn p)
        {
            Defs();
            if (p == null || p.health == null || bearer == null || p.health.hediffSet.HasHediff(bearer)) return;
            p.health.AddHediff(bearer);
        }

        public static void Revoke(Pawn p)
        {
            Defs();
            if (p == null || p.health == null || bearer == null) return;
            Hediff h = p.health.hediffSet.GetFirstHediffOfDef(bearer);
            if (h != null) p.health.RemoveHediff(h);
        }

        static bool Spared(Pawn p, Pawn user, LocalTargetInfo aimed)
        {
            if (aimed.HasThing && aimed.Thing == p) return false;
            if (p.Faction == user.Faction || p.HostFaction == user.Faction) return true;
            return !p.HostileTo(user);
        }

        // Gust: one stroke of the feather, a cone of wind nine tiles long.
        public static bool Gust(Pawn user, LocalTargetInfo t)
        {
            Map map = user.Map;
            if (map == null || !t.IsValid) return false;
            Vector3 from = user.DrawPos; from.y = 0f;
            Vector3 to = t.HasThing ? t.Thing.DrawPos : t.Cell.ToVector3Shifted(); to.y = 0f;
            Vector3 d = to - from;
            if (d.sqrMagnitude < 0.01f) d = user.Rotation.FacingCell.ToVector3();
            d.Normalize();
            user.rotationTracker.FaceCell(t.Cell);
            const float Range = 9f, Cos = 0.72f;
            float might = Mathf.Max(0.5f, user.GetStatValue(StatDefOf.MeleeDamageFactor));
            var hit = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (p == user || p.Dead || Mover.IsVehicle(p) || RocStrike.IsBossPart(p) || Spared(p, user, t)) continue;
                Vector3 v = p.DrawPos - from; v.y = 0f;
                float dist = v.magnitude;
                if (dist > Range || dist < 0.3f || Vector3.Dot(v / dist, d) < Cos) continue;
                hit.Add(p);
            }
            for (int i = 0; i < hit.Count; i++)
            {
                Pawn p = hit[i];
                try
                {
                    Vector3 v = p.DrawPos - from;
                    p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, 4f * might, 0f, -1f, user));
                    if (p.Dead || !p.Spawned) continue;
                    Mover.TryShove(p, Mover.StepFor(new Vector2(v.x, v.z)), v.magnitude < 4f ? 3 : 2, true);
                    CrabPincer.Stun(p, 45, user);
                }
                catch { }
            }
            // fires go out, dust flies
            IntVec3 c0 = user.Position;
            int n = GenRadial.NumCellsInRadius(Range);
            var fires = new List<Thing>();
            for (int i = 1; i < n; i++)
            {
                IntVec3 c = c0 + GenRadial.RadialPattern[i];
                if (!c.InBounds(map)) continue;
                Vector3 v = c.ToVector3Shifted() - from; v.y = 0f;
                float dist = v.magnitude;
                if (dist < 0.5f || Vector3.Dot(v / dist, d) < Cos) continue;
                List<Thing> here = c.GetThingList(map);
                for (int k = 0; k < here.Count; k++) if (here[k] is Fire) fires.Add(here[k]);
                if (i % 7 == 0) FleckMaker.ThrowDustPuff(c, map, 1.2f);
            }
            for (int i = 0; i < fires.Count; i++) if (!fires[i].Destroyed) fires[i].Destroy();
            RocFx.Sound("OS_Gull_Wings", map, user.Position);
            return true;
        }

        // Updraft: the feather catches the wind and carries its holder up and over, eighteen tiles at most.
        public static bool Updraft(Pawn user, IntVec3 cell)
        {
            Map map = user.Map;
            if (map == null || !cell.InBounds(map) || cell.Fogged(map)) return false;
            if ((cell - user.Position).LengthHorizontal > UpdraftRange) { Messages.Message("Too far: the updraft carries eighteen tiles.", MessageTypeDefOf.RejectInput, false); return false; }
            if (!cell.Standable(map)) { Messages.Message("There is nowhere to come down there.", MessageTypeDefOf.RejectInput, false); return false; }
            bool selected = Find.Selector.IsSelected(user);
            IntVec3 start = user.Position;
            PawnFlyer f = PawnFlyer.MakeFlyer(ThingDefOf.PawnFlyer, user, cell, null, null, false, (Vector3?)null, null, new LocalTargetInfo(cell));
            if (f == null) return false;
            GenSpawn.Spawn(f, cell, map);
            for (int i = 0; i < 4; i++) FleckMaker.ThrowDustPuff(start.ToVector3Shifted() + new Vector3(Rand.Range(-0.7f, 0.7f), 0f, Rand.Range(-0.7f, 0.7f)), map, 1.4f);
            RocFx.Sound("OS_Gull_Wings", map, start);
            if (selected) Find.Selector.Select(user, false, false);
            return true;
        }

        // Feather volley: seven quills shaken loose and thrown.
        public static bool Volley(Pawn user, LocalTargetInfo t)
        {
            Map map = user.Map;
            ThingDef q = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PinionQuill");
            if (map == null || q == null || !t.IsValid) return false;
            if ((t.Cell - user.Position).LengthHorizontal > VolleyRange) { Messages.Message("Too far: the quills carry twenty-six tiles.", MessageTypeDefOf.RejectInput, false); return false; }
            user.rotationTracker.FaceCell(t.Cell);
            Thing weapon = user.equipment != null ? user.equipment.Primary : null;
            for (int i = 0; i < 7; i++)
            {
                LocalTargetInfo use = t;
                if (i >= 3 || !t.HasThing)
                {
                    IntVec3 c = t.Cell + new IntVec3(Rand.RangeInclusive(-1, 1), 0, Rand.RangeInclusive(-1, 1));
                    if (c.InBounds(map)) use = new LocalTargetInfo(c);
                }
                Projectile pr = (Projectile)GenSpawn.Spawn(q, user.Position, map);
                pr.Launch(user, user.DrawPos, use, t, ProjectileHitFlags.All, true, weapon, null);
            }
            RocFx.Sound("OS_Gull_Wings", map, user.Position);
            return true;
        }

        // ------------------------------------------------------------------ the mantle
        public static bool Glides(Pawn p)
        {
            Defs();
            if (p == null || p.apparel == null || mantle == null) return false;
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++) if (worn[i].def == mantle) return true;
            return false;
        }

        // ------------------------------------------------------------------ her oil
        public static void Oil(Pawn p, Thing by)
        {
            Defs();
            if (p == null || p.Dead || p.health == null || oiled == null) return;
            Hediff h = p.health.hediffSet.GetFirstHediffOfDef(oiled);
            if (h == null)
            {
                h = HediffMaker.MakeHediff(oiled, p);
                h.Severity = 0.5f;
                p.health.AddHediff(h);
            }
            else h.Severity = Mathf.Min(1f, h.Severity + 0.35f);
            if (p.apparel == null) return;
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++)
                if (worn[i].def.useHitPoints && worn[i].HitPoints > 1) worn[i].HitPoints = Mathf.Max(1, worn[i].HitPoints - Rand.RangeInclusive(2, 6));
        }

        // ------------------------------------------------------------------ nets and harpoons
        // How long a hit holds her low (0: it does not).
        public static int HoldTicks(DamageInfo dinfo)
        {
            Defs();
            if (net != null && dinfo.Def == net) return 300;
            if (dinfo.Weapon != null && dinfo.Weapon.defName == "OS_HarpoonGun") return 240;
            return 0;
        }

        public static bool IsNet(DamageInfo dinfo) { Defs(); return net != null && dinfo.Def == net; }

        // ------------------------------------------------------------------ bait: fish
        public static bool IsBait(Thing t)
        {
            if (t == null || t.def == null || !t.def.IsIngestible || t.def.ingestible == null) return false;
            if (t.def.defName.IndexOf("Fish", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (t.def.thingCategories != null)
                for (int i = 0; i < t.def.thingCategories.Count; i++)
                    if (t.def.thingCategories[i] != null && t.def.thingCategories[i].defName.IndexOf("Fish", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }

        // ------------------------------------------------------------------ handing things out
        public static void Give(Map map, IntVec3 at, string defName, int count)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (def != null) Give(map, at, def, count);
        }

        public static void Give(Map map, IntVec3 at, ThingDef def, int count)
        {
            if (map == null || def == null) return;
            while (count > 0)
            {
                Thing t = ThingMaker.MakeThing(def, def.MadeFromStuff ? GenStuff.DefaultStuffFor(def) : null);
                t.stackCount = Mathf.Min(count, def.stackLimit);
                count -= t.stackCount;
                if (!GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near)) { t.Destroy(); break; }
            }
        }

        // Where a 3x3 body can lie: dry, open ground near the cell (she may have come down over the water).
        public static IntVec3 RestingPlace(Map map, IntVec3 near)
        {
            for (int i = 0; i < GenRadial.NumCellsInRadius(30f); i++)
            {
                IntVec3 c = near + GenRadial.RadialPattern[i];
                if (!RocFlight.InSky(map, c)) continue;
                bool ok = true;
                foreach (IntVec3 x in CellRect.CenteredOn(c, 1))
                    if (!RocFlight.InSky(map, x) || !x.Walkable(map) || x.Roofed(map) || x.GetEdifice(map) != null || Powers.IsWater(x, map)) { ok = false; break; }
                if (ok) return c;
            }
            return near;
        }

        // ------------------------------------------------------------------ dev menu
        [DebugAction("Open Seas", "Mother Carey: leave her remains at the mouse", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevRemains()
        {
            Map map = Find.CurrentMap;
            IntVec3 at = UI.MouseCell();
            if (map == null || !at.InBounds(map)) return;
            CareyRemains.Make(map, at, Rand.Range(0f, 360f), Rand.Chance(0.5f));
        }

        [DebugAction("Open Seas", "Mother Carey: all her loot at the mouse", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevLoot()
        {
            Map map = Find.CurrentMap;
            IntVec3 at = UI.MouseCell();
            if (map == null || !at.InBounds(map)) return;
            CareyRemains.Spill(map, at, true);
            Give(map, at, "OS_CareyMantle", 1);
            Give(map, at, "OS_HarpoonGun", 1);
            Give(map, at, "OS_StormNet", 1);
        }
    }

    // ------------------------------------------------------------------ the pinion: weapon comp and holder's hediff
    public class CompProperties_RocPinion : CompProperties
    {
        public CompProperties_RocPinion() { compClass = typeof(CompRocPinion); }
    }

    public class CompRocPinion : ThingComp
    {
        public override void Notify_Equipped(Pawn pawn) { base.Notify_Equipped(pawn); CareyGear.Grant(pawn); }
        public override void Notify_Unequipped(Pawn pawn) { base.Notify_Unequipped(pawn); CareyGear.Revoke(pawn); }
    }

    public class Hediff_RocPinion : HediffWithComps
    {
        public int gustReady, updraftReady, volleyReady;

        public override bool ShouldRemove { get { return base.ShouldRemove || !CareyGear.HoldingPinion(pawn); } }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref gustReady, "gustReady");
            Scribe_Values.Look(ref updraftReady, "updraftReady");
            Scribe_Values.Look(ref volleyReady, "volleyReady");
        }

        static string Wait(int ready)
        {
            int left = ready - Find.TickManager.TicksGame;
            return left > 0 ? "Not ready: " + Mathf.CeilToInt(left / 60f) + " s" : null;
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (pawn == null || !pawn.Spawned || pawn.Faction != Faction.OfPlayer || pawn.Downed || !CareyGear.HoldingPinion(pawn)) yield break;
            Pawn me = pawn;
            bool stunned = me.stances != null && me.stances.stunner != null && me.stances.stunner.Stunned;

            var gust = new Command_Target
            {
                defaultLabel = "Gust",
                defaultDesc = "One stroke of the feather: a cone of wind nine tiles long. Everyone in it is knocked back two or three tiles and staggered, and fires in it go out.\n\nYour own people and your allies are spared, unless you aim at them.",
                icon = CareyLootTex.Gust,
                targetingParams = new TargetingParameters { canTargetLocations = true, canTargetPawns = true, canTargetBuildings = true, validator = ti => ti.Thing != me },
                action = delegate(LocalTargetInfo t) { if (CareyGear.Gust(me, t)) gustReady = Find.TickManager.TicksGame + CareyGear.GustCooldown; }
            };
            string w = stunned ? "Stunned." : Wait(gustReady);
            if (w != null) gust.Disable(w);
            yield return gust;

            var up = new Command_Target
            {
                defaultLabel = "Updraft",
                defaultDesc = "Hold the feather up into the wind and let it take you: up to eighteen tiles, over walls, water and whatever is in the way.",
                icon = CareyLootTex.Updraft,
                targetingParams = new TargetingParameters { canTargetLocations = true, canTargetPawns = false, canTargetBuildings = false },
                action = delegate(LocalTargetInfo t) { if (CareyGear.Updraft(me, t.Cell)) updraftReady = Find.TickManager.TicksGame + CareyGear.UpdraftCooldown; }
            };
            w = stunned ? "Stunned." : Wait(updraftReady);
            if (w != null) up.Disable(w);
            yield return up;

            var volley = new Command_Target
            {
                defaultLabel = "Feather volley",
                defaultDesc = "Shake the feather hard: seven of its quills come loose and fly, as far as twenty-six tiles. Each one cuts.",
                icon = CareyLootTex.Volley,
                targetingParams = new TargetingParameters { canTargetLocations = true, canTargetPawns = true, canTargetBuildings = true, validator = ti => ti.Thing != me },
                action = delegate(LocalTargetInfo t) { if (CareyGear.Volley(me, t)) volleyReady = Find.TickManager.TicksGame + CareyGear.VolleyCooldown; }
            };
            w = stunned ? "Stunned." : Wait(volleyReady);
            if (w != null) volley.Disable(w);
            yield return volley;
        }
    }

    // ------------------------------------------------------------------ the mantle's wearer: rain does not wet them
    public class HediffComp_CareyMantle : HediffComp
    {
        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
            Pawn p = Pawn;
            if (p == null || !p.IsHashIntervalTick(250)) return;
            try
            {
                if (!CareyGear.Glides(p)) { severityAdjustment = -999f; return; }
                if (p.needs != null && p.needs.mood != null && p.needs.mood.thoughts != null)
                    p.needs.mood.thoughts.memories.RemoveMemoriesOfDef(ThoughtDefOf.SoakingWet);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Mother Carey's mantle: " + e, 81223320); }
        }
    }

    public class HediffCompProperties_CareyMantle : HediffCompProperties
    {
        public HediffCompProperties_CareyMantle() { compClass = typeof(HediffComp_CareyMantle); }
    }

    // ------------------------------------------------------------------ her oil: washed off in water or rain
    public class HediffComp_CareyOil : HediffComp
    {
        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
            Pawn p = Pawn;
            if (p == null || !p.Spawned || !p.IsHashIntervalTick(120)) return;
            try
            {
                Map map = p.Map;
                if (Powers.IsWater(p.Position, map)) severityAdjustment -= 0.15f;
                else if (!p.Position.Roofed(map) && map.weatherManager.RainRate > 0.25f) severityAdjustment -= 0.04f;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] washing off Mother Carey's oil: " + e, 81223321); }
        }
    }

    public class HediffCompProperties_CareyOil : HediffCompProperties
    {
        public HediffCompProperties_CareyOil() { compClass = typeof(HediffComp_CareyOil); }
    }

    // ------------------------------------------------------------------ her remains
    public class CareyRemains : Building
    {
        public float heading;
        public bool mourning;
        public int born = -1;
        const int Lasts = 900000;           // fifteen days

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref heading, "heading");
            Scribe_Values.Look(ref mourning, "mourning");
            Scribe_Values.Look(ref born, "born", -1);
        }

        public static CareyRemains Make(Map map, IntVec3 at, float heading, bool mourning)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_CareyRemains");
            if (map == null || def == null) return null;
            at = CareyGear.RestingPlace(map, at);
            var r = (CareyRemains)ThingMaker.MakeThing(def);
            r.heading = heading; r.mourning = mourning; r.born = Find.TickManager.TicksGame;
            GenSpawn.Spawn(r, at, map, WipeMode.Vanish);
            return r;
        }

        // The colony's to take apart (so it can be deconstructed), with its hit points whole (a body from before it
        // had any comes back from the save with none).
        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            try
            {
                if (Faction != Faction.OfPlayer && Faction.OfPlayer != null) SetFaction(Faction.OfPlayer);
                if (def.useHitPoints && HitPoints <= 0) HitPoints = MaxHitPoints;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Mother Carey's body: " + e.Message, 81223331); }
        }

        // Deconstructed, or broken apart by blows: everything she leaves spills out where she lay.
        public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
        {
            bool spill = Spawned && (mode == DestroyMode.Deconstruct || mode == DestroyMode.KillFinalize);
            Map map = MapHeld;
            IntVec3 at = PositionHeld;
            bool m = mourning;
            base.Destroy(mode);
            if (!spill || map == null) return;
            try { Spill(map, at, m); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] what Mother Carey leaves: " + e, 81223332); }
            Messages.Message(mode == DestroyMode.Deconstruct
                ? "Mother Carey has been taken apart. What she left is on the ground where she lay."
                : "Mother Carey's body has been broken apart. What she left is on the ground where she lay.",
                new LookTargets(at, map), MessageTypeDefOf.PositiveEvent, false);
        }

        public override void TickRare()
        {
            base.TickRare();
            if (born < 0) born = Find.TickManager.TicksGame;
            if (Find.TickManager.TicksGame - born < Lasts) return;
            Map map = Map;
            IntVec3 at = Position;
            Destroy(DestroyMode.Vanish);
            CareyGear.Give(map, at, "OS_RocDown", 30);
            Messages.Message("Nobody took what Mother Carey left. The sea birds have had the rest; there is only some of her down, caught in the grass.", new LookTargets(at, map), MessageTypeDefOf.NeutralEvent, false);
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            if (!s.NullOrEmpty()) s += "\n";
            int left = Lasts - (Find.TickManager.TicksGame - born);
            return s + "The sea birds will have it in " + Mathf.Max(0, left / 60000) + " days.";
        }

        // Everything she leaves. all: the dev menu's "every piece".
        public static void Spill(Map map, IntVec3 at, bool mourning)
        {
            CareyGear.Give(map, at, "OS_RocPinion", mourning ? 2 : 1);
            CareyGear.Give(map, at, "OS_RocDown", mourning ? Rand.RangeInclusive(120, 150) : Rand.RangeInclusive(80, 110));
            CareyGear.Give(map, at, "OS_CareyTalon", 1);
            CareyGear.Give(map, at, "OS_GizzardStones", Rand.RangeInclusive(8, 14));
            CareyGear.Give(map, at, "OS_CareyWishbone", 1);
            CareyGear.Give(map, at, "OS_SurveyBand", 1);
            if (mourning) CareyGear.Give(map, at, "OS_PetrelBottle", 1);
            ThingDef gull = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Gull");
            if (gull != null && gull.race != null)
            {
                if (gull.race.meatDef != null) CareyGear.Give(map, at, gull.race.meatDef, mourning ? 700 : 500);
                if (gull.race.leatherDef != null) CareyGear.Give(map, at, gull.race.leatherDef, mourning ? 160 : 120);
            }
        }
    }

    public class CompUseEffect_CareyRemains : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            CareyRemains r = parent as CareyRemains;
            Map map = parent.Map;
            IntVec3 at = parent.Position;
            if (map == null) return;
            bool mourning = r != null && r.mourning;
            try { CareyRemains.Spill(map, at, mourning); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] what Mother Carey leaves: " + e, 81223318); }
            if (!parent.Destroyed) parent.Destroy(DestroyMode.Vanish);
            Find.LetterStack.ReceiveLetter("What Mother Carey left",
                (usedBy != null ? usedBy.LabelShort : "Someone") + " has taken Mother Carey apart: her great flight feathers, her down, a talon, the stones from her gizzard, her wishbone, her meat and her skin.\n\nOn her right leg was a metal band, worn smooth, with a number on it and the name of an institute nobody has heard of. Somebody caught her once, a long time ago, and let her go." +
                (mourning ? "\n\nOne of her petrels would not leave her. It is in a bottle now. It knows what the weather will do tomorrow, and it does not like you." : ""),
                LetterDefOf.PositiveEvent, new LookTargets(at, map));
        }
    }

    // ------------------------------------------------------------------ the wishbone
    public class CompUseEffect_CareyWishbone : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            if (usedBy == null || usedBy.Map == null) return;
            Pawn other = null;
            float bd = 12f * 12f;
            foreach (Pawn p in usedBy.Map.mapPawns.FreeColonistsSpawned)
            {
                if (p == usedBy || p.Downed || p.InMentalState || !p.Awake()) continue;
                float d = (p.Position - usedBy.Position).LengthHorizontalSquared;
                if (d < bd) { bd = d; other = p; }
            }
            if (other == null) { Messages.Message("It takes two to pull a wishbone, and there is nobody else near.", new LookTargets(usedBy), MessageTypeDefOf.RejectInput, false); return; }
            Pawn win = Rand.Chance(0.5f) ? usedBy : other, lose = win == usedBy ? other : usedBy;
            InspirationDef best = null;
            try
            {
                if (win.mindState != null && win.mindState.inspirationHandler != null && !win.mindState.inspirationHandler.Inspired)
                {
                    var ok = new List<InspirationDef>();
                    foreach (InspirationDef d in DefDatabase<InspirationDef>.AllDefsListForReading)
                        if (d.Worker != null && d.Worker.InspirationCanOccur(win)) ok.Add(d);
                    if (ok.Count > 0)
                    {
                        best = ok.RandomElement();
                        if (!win.mindState.inspirationHandler.TryStartInspiration(best, "Won the pull of Mother Carey's wishbone.", true)) best = null;
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Mother Carey's wishbone: " + e, 81223322); }
            ThoughtDef sulk = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_WishboneLost");
            ThoughtDef glad = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_WishboneWon");
            if (sulk != null && lose.needs != null && lose.needs.mood != null) lose.needs.mood.thoughts.memories.TryGainMemory(sulk, win);
            if (best == null && glad != null && win.needs != null && win.needs.mood != null) win.needs.mood.thoughts.memories.TryGainMemory(glad);
            Messages.Message(usedBy.LabelShort + " and " + other.LabelShort + " pulled Mother Carey's wishbone. " + win.LabelShort + " got the long end" + (best != null ? ", and an idea." : ".") + " " + lose.LabelShort + " is not talking about it.",
                new LookTargets(win), MessageTypeDefOf.PositiveEvent, false);
            if (!parent.Destroyed)
            {
                if (parent.stackCount > 1) parent.SplitOff(1).Destroy();
                else parent.Destroy();
            }
        }
    }

    // ------------------------------------------------------------------ the survey band
    public class CompUseEffect_SurveyBand : CompUseEffect
    {
        public bool read;
        public int number = -1;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref read, "read");
            Scribe_Values.Look(ref number, "number", -1);
        }

        string Number()
        {
            if (number < 0) number = Rand.RangeInclusive(1000, 99999);
            return "A " + number.ToString("00000");
        }

        public override string CompInspectStringExtra()
        {
            return "Stamped: " + Number() + (read ? " (followed up)" : "");
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            if (read) { Messages.Message("Whoever ringed her has been looked for already. The band is only a band now.", MessageTypeDefOf.RejectInput, false); return; }
            read = true;
            bool quest = false;
            try
            {
                QuestScriptDef def = DefDatabase<QuestScriptDef>.GetNamedSilentFail("OpportunitySite_ItemStash");
                if (def != null)
                {
                    var slate = new Slate();
                    slate.Set("points", StorytellerUtility.DefaultThreatPointsNow(Find.World));
                    Quest q = QuestUtility.GenerateQuestAndMakeAvailable(def, slate);
                    if (q != null) { QuestUtility.SendLetterQuestAvailable(q); quest = true; }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the survey band's quest: " + e, 81223323); }
            Find.LetterStack.ReceiveLetter("The survey band",
                (usedBy != null ? usedBy.LabelShort : "Someone") + " cleaned the band from Mother Carey's leg and read it: " + Number() + ", and under it, worn nearly flat, the name of a marine survey institute. The number is in a register somewhere." +
                (quest ? "\n\nThe register turned up. Whoever ringed her kept a station on this coast, and left things there when they went." : "\n\nNobody has heard of the institute. Nobody ever will."),
                LetterDefOf.NeutralEvent, usedBy != null ? new LookTargets(usedBy) : LookTargets.Invalid);
        }
    }

    // ------------------------------------------------------------------ the petrel in a bottle
    public class CompProperties_PetrelBottle : CompProperties
    {
        public CompProperties_PetrelBottle() { compClass = typeof(CompPetrelBottle); }
    }

    public class CompPetrelBottle : ThingComp
    {
        public string next;
        public int at;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref next, "next");
            Scribe_Values.Look(ref at, "at");
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            Map map = parent.MapHeld;
            if (map == null || !map.IsPlayerHome) return;
            try
            {
                int now = Find.TickManager.TicksGame;
                if (next == null) { Pick(map, now); return; }
                if (now < at) return;
                WeatherDef w = DefDatabase<WeatherDef>.GetNamedSilentFail(next);
                if (w != null && map.weatherManager.curWeather != w) map.weatherManager.TransitionTo(w);
                Pick(map, now);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the petrel in a bottle: " + e, 81223324); }
        }

        void Pick(Map map, int now)
        {
            at = now + 60000;
            List<WeatherCommonalityRecord> ws = map.Biome != null ? map.Biome.baseWeatherCommonalities : null;
            if (ws == null || ws.Count == 0) { next = WeatherDefOf.Clear.defName; return; }
            float sum = 0f;
            for (int i = 0; i < ws.Count; i++) if (ws[i].weather != null) sum += ws[i].commonality;
            float roll = Rand.Range(0f, sum);
            for (int i = 0; i < ws.Count; i++)
            {
                if (ws[i].weather == null) continue;
                roll -= ws[i].commonality;
                if (roll <= 0f) { next = ws[i].weather.defName; return; }
            }
            next = WeatherDefOf.Clear.defName;
        }

        public override string CompInspectStringExtra()
        {
            if (next == null) return "It is watching the sky. It has not decided.";
            WeatherDef w = DefDatabase<WeatherDef>.GetNamedSilentFail(next);
            int hours = Mathf.Max(0, (at - Find.TickManager.TicksGame) / 2500);
            return "It says: " + (w != null ? w.label : next) + ", in " + hours + " hours. It does not like you.";
        }
    }
}
