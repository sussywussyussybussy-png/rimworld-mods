// Shooting out of a car or a small boat. Whoever rides in a Vehicle Framework seat is held inside the vehicle (not on
// the map), so the game's own shooting never runs for them. Here each rider with a gun in hand fights from the seat
// the way they would on foot: they pick an enemy in range and in sight, aim for the weapon's warm-up, fire its burst,
// wait out its cooldown, and learn Shooting from it. Hit chance is the game's own sum (the rider's accuracy at that
// distance, the weapon's, the weather, the target's size, cover); a miss flies wild or into the cover as usual.
//
// Who shoots:
//   a passenger           always.
//   the driver/helmsman   only while the vehicle stands still (nobody shoots while walking either).
//   a turret's gunner     never with the hand weapon: they have the turret.
//   in an aircraft        only from an open seat.
// Ships with a deck are left out: people there stand on the deck and shoot from it themselves.
//
// The shot leaves from the seat (where the rider is drawn) and is the vehicle's shot to the game: the vehicle cannot be
// hit by it, and whoever is shot at answers the vehicle, which is on the map, not a rider who is not. Enemies on the
// deck of a ship are found too (each deck is a map of its own); Vehicle Map Framework's own patch of the projectile
// flies it to the place on the sea where they stand.
//
// On a colony vehicle with an armed rider: "Passengers fire at will" (a toggle, kept in the save) and "Passengers:
// attack" (pick a target; it comes before any other while it lives). Both only show while someone aboard is armed.
// C# 5.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas
{
    public class SeatFireWorld : GameComponent
    {
        public List<int> hold = new List<int>();          // colony vehicles whose riders hold their fire
        public SeatFireWorld(Game g) { }
        public static SeatFireWorld Get { get { return Current.Game == null ? null : Current.Game.GetComponent<SeatFireWorld>(); } }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref hold, "osSeatHoldFire", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && hold == null) hold = new List<int>();
        }

        public override void FinalizeInit() { SeatFire.Clear(); }

        public override void GameComponentTick()
        {
            try { SeatFire.Tick(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] shooting from seats: " + e, 0x5EA7F101); }
        }

        public override void GameComponentUpdate()
        {
            try { SeatFire.Draw(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] shooting from seats, drawing: " + e, 0x5EA7F102); }
        }
    }

    public static class SeatFire
    {
        const int Idle = 0, Aiming = 1, Bursting = 2, Cooling = 3;

        class Gunner
        {
            public Pawn pawn, vehicle;
            public object renderer;          // the seat's pawn drawer (null: a seat inside the hull)
            public bool driver;
            public int phase, ticks, shots, nextLook, stamp;
            public Thing target;
            public bool forced;
        }

        static readonly List<Gunner> list = new List<Gunner>();
        static readonly Dictionary<int, Gunner> by = new Dictionary<int, Gunner>();
        static readonly Dictionary<int, Thing> forcedBy = new Dictionary<int, Thing>();     // by vehicle
        static int stamp;

        static bool tried, ready;
        static Type vehT;
        static FieldInfo handlersF, ownerF, roleF, patherF;
        static PropertyInfo exposedP, rendererP, handlingP, launcherP, movingP, fullRotP;
        static MethodInfo offsetM;

        static void Init()
        {
            if (tried) return;
            tried = true;
            try
            {
                vehT = AccessTools.TypeByName("Vehicles.VehiclePawn");
                Type hT = AccessTools.TypeByName("Vehicles.VehicleRoleHandler"), rT = AccessTools.TypeByName("Vehicles.VehicleRole");
                Type prT = AccessTools.TypeByName("Vehicles.PawnOverlayRenderer");
                if (vehT == null || hT == null || rT == null) return;
                handlersF = AccessTools.Field(vehT, "handlers");
                ownerF = AccessTools.Field(hT, "thingOwner");
                roleF = AccessTools.Field(hT, "role");
                exposedP = AccessTools.Property(rT, "Exposed");
                rendererP = AccessTools.Property(rT, "PawnRenderer");
                handlingP = AccessTools.Property(rT, "HandlingTypes");
                launcherP = AccessTools.Property(vehT, "CompVehicleLauncher");
                fullRotP = AccessTools.Property(vehT, "FullRotation");
                patherF = AccessTools.Field(vehT, "vehiclePather");
                movingP = patherF == null ? null : AccessTools.Property(patherF.FieldType, "Moving");
                offsetM = prT == null ? null : AccessTools.Method(prT, "DrawOffsetFor");
                ready = handlersF != null && ownerF != null && roleF != null && handlingP != null;
            }
            catch (Exception e) { Log.Warning("[Open Seas] shooting from seats: " + e.Message); }
        }

        public static void Patch(Harmony h, List<string> notes)
        {
            Init();
            if (!ready) { notes.Add("shooting from seats: no Vehicle Framework"); return; }
            MethodInfo giz = AccessTools.Method(vehT, "GetGizmos");
            if (giz != null) h.Patch(giz, null, new HarmonyMethod(typeof(SeatFire), "Gizmos_Post"));
            notes.Add("riders of cars and small boats shoot from their seats");
        }

        public static void Clear()
        {
            list.Clear(); by.Clear(); forcedBy.Clear();
        }

        // ---------------------------------------------------------------- who is aboard
        static bool Moving(Pawn v)
        {
            try { object p = patherF == null ? null : patherF.GetValue(v); return p != null && movingP != null && (bool)movingP.GetValue(p, null); }
            catch { return false; }
        }

        static void Rescan(int now)
        {
            stamp++;
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                Map map = maps[m];
                if (Decks.IsDeck(map)) continue;                              // a boat stowed on a ship's deck
                IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
                for (int j = 0; j < all.Count; j++)
                {
                    Pawn v = all[j];
                    if (!vehT.IsInstanceOfType(v) || v.Faction == null || v.Dead) continue;
                    IList hs = handlersF.GetValue(v) as IList;
                    if (hs == null || hs.Count == 0) continue;
                    bool any = false;
                    for (int k = 0; k < hs.Count && !any; k++) { ThingOwner o = ownerF.GetValue(hs[k]) as ThingOwner; any = o != null && o.Count > 0; }
                    if (!any) continue;
                    if (Decks.DeckOf(v) != null) continue;                    // a ship with a deck: they shoot from the deck
                    bool plane = launcherP != null && launcherP.GetValue(v, null) != null;
                    for (int k = 0; k < hs.Count; k++)
                    {
                        ThingOwner own = ownerF.GetValue(hs[k]) as ThingOwner;
                        if (own == null || own.Count == 0) continue;
                        object role = roleF.GetValue(hs[k]);
                        if (role == null) continue;
                        int handling = Convert.ToInt32(handlingP.GetValue(role, null));
                        if ((handling & 2) != 0) continue;                    // a turret's gunner
                        object rend = rendererP == null ? null : rendererP.GetValue(role, null);
                        bool open = rend != null || (exposedP != null && (bool)exposedP.GetValue(role, null));
                        if (plane && !open) continue;
                        for (int i = 0; i < own.Count; i++)
                        {
                            Pawn p = own[i] as Pawn;
                            if (p == null) continue;
                            Gunner g;
                            if (!by.TryGetValue(p.thingIDNumber, out g))
                            {
                                g = new Gunner();
                                g.pawn = p;
                                g.nextLook = now + p.thingIDNumber % 30;
                                by[p.thingIDNumber] = g;
                                list.Add(g);
                            }
                            if (g.vehicle != v) { g.phase = Idle; g.target = null; }
                            g.vehicle = v; g.renderer = rend; g.driver = (handling & 1) != 0; g.stamp = stamp;
                        }
                    }
                }
            }
            for (int i = list.Count - 1; i >= 0; i--)
                if (list[i].stamp != stamp) { by.Remove(list[i].pawn.thingIDNumber); list.RemoveAt(i); }
        }

        // Able and willing to fight from the seat.
        static bool Fit(Pawn p, Pawn v)
        {
            if (p == null || p.Dead || p.Downed || p.Destroyed || p.Spawned) return false;
            if (p.Faction == null || p.Faction != v.Faction || p.IsPrisoner) return false;
            if (p.InMentalState || !p.Awake()) return false;
            if (p.WorkTagIsDisabled(WorkTags.Violent)) return false;
            return p.health != null && p.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation);
        }

        // The gun in hand, if it is one that throws a projectile the plain way (no single-use launchers, nothing fuelled).
        static Verb_LaunchProjectile Gun(Pawn p)
        {
            if (p.equipment == null) return null;
            CompEquippable eq = p.equipment.PrimaryEq;
            if (eq == null) return null;
            Verb_LaunchProjectile v = eq.PrimaryVerb as Verb_LaunchProjectile;
            if (v == null || v is Verb_ShootOneUse || v is Verb_LaunchProjectileStatic) return null;
            VerbProperties vp = v.verbProps;
            if (vp == null || vp.onlyManualCast || vp.IsMeleeAttack || vp.range < 2f || vp.consumeFuelPerShot > 0f || vp.consumeFuelPerBurst > 0f) return null;
            ThingDef proj = v.Projectile;
            if (proj == null || proj.projectile == null) return null;
            return v;
        }

        static bool Held(Pawn v)
        {
            if (v.Faction != Faction.OfPlayer) return false;
            SeatFireWorld w = SeatFireWorld.Get;
            return w != null && w.hold.Contains(v.thingIDNumber);
        }

        // ---------------------------------------------------------------- targets
        static IntVec3 CellOf(Thing t, Map root) { return t.Map == root ? t.Position : Decks.SeaPos(t).ToIntVec3(); }
        static Vector3 PosOf(Thing t, Map root) { return t.Map == root ? t.DrawPos : Decks.SeaPos(t); }

        static bool Valid(Gunner g, Verb_LaunchProjectile verb, Thing t, bool forced)
        {
            Pawn v = g.vehicle;
            if (t == null || t.Destroyed || !t.Spawned || t == v) return false;
            Map root = v.Map;
            bool deck = t.Map != root;
            if (deck && Decks.Root(t.Map) != root) return false;
            Pawn tp = t as Pawn;
            if (tp != null && (tp.Dead || tp.Downed)) return false;
            if (!forced)
            {
                IAttackTarget a = t as IAttackTarget;
                if (a == null || a.ThreatDisabled(v) || !t.HostileTo(v)) return false;
            }
            IntVec3 from = v.Position, c = CellOf(t, root);
            if (!c.InBounds(root)) return false;
            VerbProperties vp = verb.verbProps;
            float d2 = (c - from).LengthHorizontalSquared;
            if (d2 > vp.range * vp.range || d2 < vp.minRange * vp.minRange) return false;
            if (!deck && c.Fogged(root)) return false;
            if (vp.requireLineOfSight && !GenSight.LineOfSight(from, c, root)) return false;
            if (!forced)
            {
                // nothing that bursts or burns is thrown where it would catch the vehicle or its own side
                float r = Mathf.Max(vp.ai_AvoidFriendlyFireRadius, verb.Projectile.projectile.explosionRadius);
                if (r > 0f)
                {
                    if (d2 < (r + 2.5f) * (r + 2.5f)) return false;
                    List<Pawn> mine = root.mapPawns.SpawnedPawnsInFaction(v.Faction);
                    for (int i = 0; i < mine.Count; i++)
                        if (mine[i] != v && (mine[i].Position - c).LengthHorizontalSquared <= (r + 1f) * (r + 1f)) return false;
                }
            }
            return true;
        }

        static Thing Pick(Gunner g, Verb_LaunchProjectile verb, out bool forced)
        {
            forced = false;
            Pawn v = g.vehicle;
            Thing f;
            if (forcedBy.TryGetValue(v.thingIDNumber, out f))
            {
                Pawn fp = f as Pawn;
                if (f == null || f.Destroyed || !f.Spawned || (fp != null && (fp.Dead || fp.Downed))) forcedBy.Remove(v.thingIDNumber);
                else if (Valid(g, verb, f, true)) { forced = true; return f; }
            }
            if (Held(v)) return null;
            Thing best = null;
            float bestD = float.MaxValue;
            Map root = v.Map;
            List<Map> maps = Decks.MapsOver(root);
            for (int m = 0; m < maps.Count; m++)
            {
                HashSet<IAttackTarget> set = maps[m].attackTargetsCache.TargetsHostileToFaction(v.Faction);
                if (set == null) continue;
                foreach (IAttackTarget a in set)
                {
                    Thing t = a.Thing;
                    if (t == null || !t.Spawned) continue;
                    float d = (CellOf(t, root) - v.Position).LengthHorizontalSquared;
                    if (d >= bestD || !Valid(g, verb, t, false)) continue;
                    best = t; bestD = d;
                }
            }
            return best;
        }

        // ---------------------------------------------------------------- the fight, tick by tick
        public static void Tick()
        {
            Init();
            if (!ready || Find.TickManager == null) return;
            int now = Find.TickManager.TicksGame;
            if (now % 30 == 7) Rescan(now);
            for (int i = list.Count - 1; i >= 0; i--)
            {
                Gunner g = list[i];
                try { Step(g, now); }
                catch (Exception e)
                {
                    Log.ErrorOnce("[Open Seas] shooting from a seat (" + (g.pawn == null ? "?" : g.pawn.LabelShort) + "): " + e, 0x5EA7F103);
                    g.phase = Idle; g.target = null; g.nextLook = now + 250;
                }
            }
        }

        static void Rest(Gunner g, int now, int wait)
        {
            g.phase = Idle; g.target = null; g.forced = false; g.nextLook = now + wait;
        }

        static void Step(Gunner g, int now)
        {
            Pawn p = g.pawn, v = g.vehicle;
            if (g.phase == Idle && now < g.nextLook) return;
            if (v == null || !v.Spawned || v.Dead || v.Map == null || !Fit(p, v)) { Rest(g, now, 60); return; }
            Verb_LaunchProjectile verb = Gun(p);
            if (verb == null) { Rest(g, now, 120); return; }
            if (g.driver && Moving(v)) { Rest(g, now, 30); return; }
            VerbProperties vp = verb.verbProps;
            switch (g.phase)
            {
                case Idle:
                {
                    bool forced;
                    Thing t = Pick(g, verb, out forced);
                    if (t == null) { g.nextLook = now + 40 + p.thingIDNumber % 20; return; }
                    g.target = t; g.forced = forced;
                    g.phase = Aiming;
                    g.ticks = Mathf.Max(1, (vp.warmupTime * p.GetStatValue(StatDefOf.AimingDelayFactor)).SecondsToTicks());
                    return;
                }
                case Aiming:
                {
                    if ((now + p.thingIDNumber) % 5 == 0 && !Valid(g, verb, g.target, g.forced)) { Rest(g, now, 10); return; }
                    if (--g.ticks > 0) return;
                    if (!Valid(g, verb, g.target, g.forced)) { Rest(g, now, 10); return; }
                    Pawn tp = g.target as Pawn;
                    if (tp != null && p.skills != null)
                        p.skills.Learn(SkillDefOf.Shooting, (tp.HostileTo(v) ? 170f : 20f) * vp.AdjustedFullCycleTime(verb, p));
                    g.shots = Mathf.Max(1, verb.BurstShotCount);
                    g.phase = Bursting; g.ticks = 0;
                    goto case Bursting;
                }
                case Bursting:
                {
                    if (g.ticks > 0) { g.ticks--; return; }
                    if (!Valid(g, verb, g.target, g.forced)) g.shots = 0;        // the rest of the burst is lost
                    else { Fire(g, verb); g.shots--; }
                    if (g.shots > 0) { g.ticks = Mathf.Max(1, verb.TicksBetweenBurstShots) - 1; return; }
                    g.phase = Cooling;
                    g.ticks = Mathf.Max(1, vp.AdjustedCooldownTicks(verb, p));
                    return;
                }
                default:
                    if (--g.ticks <= 0) Rest(g, now, 0);
                    return;
            }
        }

        // Where the rider sits, as drawn: the seat's own drawing offset for the way the vehicle faces.
        static Vector3 SeatPos(Gunner g)
        {
            Pawn v = g.vehicle;
            Vector3 at = v.DrawPos;
            if (g.renderer == null || offsetM == null || fullRotP == null) return at;
            try
            {
                Vector3 off = (Vector3)offsetM.Invoke(g.renderer, new object[] { fullRotP.GetValue(v, null) });
                return new Vector3(at.x + off.x, at.y, at.z + off.z);
            }
            catch { return at; }
        }

        static void Fire(Gunner g, Verb_LaunchProjectile verb)
        {
            Pawn p = g.pawn, v = g.vehicle;
            Thing t = g.target;
            Map root = v.Map;
            VerbProperties vp = verb.verbProps;
            ThingDef projDef = verb.Projectile;
            IntVec3 from = v.Position, tc = CellOf(t, root);
            bool deck = t.Map != root;
            Vector3 origin = SeatPos(g);
            ThingWithComps weapon = verb.EquipmentSource;

            Thing made = GenSpawn.Spawn(projDef, from, root);
            Projectile proj = made as Projectile;
            if (proj == null) { if (made != null && !made.Destroyed) made.Destroy(); return; }

            try
            {
                if (vp.soundCast != null) vp.soundCast.PlayOneShot(new TargetInfo(from, root));
                if (vp.soundCastTail != null) vp.soundCastTail.PlayOneShotOnCamera(root);
                if (vp.muzzleFlashScale > 0.01f) FleckMaker.Static(origin, root, FleckDefOf.ShotFlash, vp.muzzleFlashScale);
            }
            catch { }
            if (p.records != null) p.records.Increment(RecordDefOf.ShotsFired);

            LocalTargetInfo aimed = new LocalTargetInfo(t);
            float dist = (tc - from).LengthHorizontal;

            // weapons that scatter by nature (a minigun, a thrown grenade)
            float fm = vp.ForcedMissRadius;
            if (fm > 0.5f)
            {
                float adj = VerbUtility.CalculateAdjustedForcedMiss(fm, tc - from);
                if (adj > 0.5f)
                {
                    IntVec3 miss = tc + GenRadial.RadialPattern[Rand.Range(0, GenRadial.NumCellsInRadius(adj))];
                    if (miss != tc)
                    {
                        ProjectileHitFlags ff = Rand.Chance(0.5f) ? ProjectileHitFlags.All : ProjectileHitFlags.NonTargetWorld;
                        proj.Launch(v, origin, new LocalTargetInfo(miss), aimed, ff, false, weapon, null);
                        return;
                    }
                }
            }

            // the chance the shot is on its target: the rider's hand at this distance, the weapon's, the weather
            float standard = ShotReport.HitFactorFromShooter(p, dist, null) * vp.GetHitChanceFactor(weapon, dist);
            if (!from.Roofed(root) || !tc.Roofed(root)) standard *= root.weatherManager.CurWeatherAccuracyMultiplier;
            standard = Mathf.Max(standard, 0.0201f);
            Pawn tp = t as Pawn;
            float size = tp != null ? tp.BodySize : t.def.fillPercent * t.def.size.x * t.def.size.z * 2.5f;
            float aim = standard * Mathf.Clamp(size, 0.5f, 2f);

            if (vp.canGoWild && !Rand.Chance(aim))
            {
                ShootLine line = new ShootLine(from, tc);
                line.ChangeDestToMissWild(standard, projDef.projectile.flyOverhead, root);
                ProjectileHitFlags wf = ProjectileHitFlags.NonTargetWorld;
                if (Rand.Chance(0.5f)) wf |= ProjectileHitFlags.NonTargetPawns;
                proj.Launch(v, origin, new LocalTargetInfo(line.Dest), aimed, wf, false, weapon, null);
                return;
            }

            // cover between the vehicle and a target on the same map
            if (!deck && t.def.CanBenefitFromCover)
            {
                float block = CoverUtility.CalculateOverallBlockChance(aimed, from, root);
                if (block > 0f && Rand.Chance(block))
                {
                    List<CoverInfo> covers = CoverUtility.CalculateCoverGiverSet(aimed, from, root);
                    CoverInfo ci;
                    if (covers != null && covers.TryRandomElementByWeight(delegate(CoverInfo x) { return x.BlockChance; }, out ci) && ci.Thing != null)
                    {
                        proj.Launch(v, origin, new LocalTargetInfo(ci.Thing), aimed, ProjectileHitFlags.NonTargetWorld | ProjectileHitFlags.NonTargetPawns, false, weapon, ci.Thing.def);
                        return;
                    }
                }
            }

            ProjectileHitFlags hf = ProjectileHitFlags.IntendedTarget | ProjectileHitFlags.NonTargetPawns;
            if (t.def.Fillage == FillCategory.Full) hf |= ProjectileHitFlags.NonTargetWorld;
            proj.Launch(v, origin, aimed, aimed, hf, false, weapon, null);
        }

        // ---------------------------------------------------------------- the gun, held out of the seat
        public static void Draw()
        {
            if (!ready || list.Count == 0) return;
            Map cur = Find.CurrentMap;
            if (cur == null) return;
            for (int i = 0; i < list.Count; i++)
            {
                Gunner g = list[i];
                if (g.phase == Idle || g.renderer == null || g.target == null || !g.target.Spawned) continue;
                Pawn v = g.vehicle;
                if (v == null || !v.Spawned || v.Map != cur || g.pawn.equipment == null) continue;
                ThingWithComps w = g.pawn.equipment.Primary;
                if (w == null) continue;
                Vector3 seat = SeatPos(g);
                float ang = (PosOf(g.target, cur) - seat).AngleFlat();
                Vector3 at = seat + new Vector3(0f, 0f, 0.4f + w.def.equippedDistanceOffset).RotatedBy(ang);
                at.y = seat.y + 0.35f;
                PawnRenderUtility.DrawEquipmentAiming(w, at, ang);
            }
        }

        // ---------------------------------------------------------------- buttons
        static int lastAim = -1;

        static Texture2D Tex(string path)
        {
            return ContentFinder<Texture2D>.Get(path, false) ?? BaseContent.BadTex;
        }

        static List<Gizmo> Buttons(Pawn v)
        {
            if (!ready || v == null || !v.Spawned || v.Faction != Faction.OfPlayer) return null;
            bool armed = false;
            for (int i = 0; i < list.Count && !armed; i++)
                armed = list[i].vehicle == v && Fit(list[i].pawn, v) && Gun(list[i].pawn) != null;
            if (!armed) return null;
            SeatFireWorld w = SeatFireWorld.Get;
            if (w == null) return null;
            int id = v.thingIDNumber;
            var res = new List<Gizmo>();
            res.Add(new Command_Toggle
            {
                defaultLabel = "Passengers fire at will",
                defaultDesc = "On: whoever rides in this vehicle with a gun in hand shoots at enemies in range, from their seat. The one at the wheel or the tiller only shoots while the vehicle stands still.\n\nOff: they hold their fire (and drop the target they were told to attack).",
                icon = Tex("UI/Commands/FireAtWill"),
                isActive = delegate { return !w.hold.Contains(id); },
                toggleAction = delegate
                {
                    if (w.hold.Contains(id)) w.hold.Remove(id);
                    else { w.hold.Add(id); forcedBy.Remove(id); }
                    for (int i = 0; i < list.Count; i++)
                        if (list[i].vehicle == v && list[i].phase == Aiming) Rest(list[i], Find.TickManager.TicksGame, 0);
                }
            });
            res.Add(new Command_Action
            {
                defaultLabel = "Passengers: attack",
                defaultDesc = "Pick a target for the armed riders of this vehicle. They shoot at it before anything else, for as long as it stands and is in range and in sight.",
                icon = Tex("UI/Commands/Attack"),
                action = delegate
                {
                    // one press with several vehicles selected is pressed for each: the first press aims for all of them
                    if (Time.frameCount == lastAim) return;
                    lastAim = Time.frameCount;
                    var ids = new List<int>();
                    foreach (object o in Find.Selector.SelectedObjectsListForReading)
                    {
                        Pawn sp = o as Pawn;
                        if (sp != null && sp.Faction == Faction.OfPlayer && vehT.IsInstanceOfType(sp)) ids.Add(sp.thingIDNumber);
                    }
                    if (!ids.Contains(id)) ids.Add(id);
                    Find.Targeter.BeginTargeting(TargetingParameters.ForAttackAny(), delegate(LocalTargetInfo t)
                    {
                        if (!t.HasThing) return;
                        for (int i = 0; i < ids.Count; i++) forcedBy[ids[i]] = t.Thing;
                        int now = Find.TickManager.TicksGame;
                        for (int i = 0; i < list.Count; i++)
                        {
                            Gunner g = list[i];
                            if (g.vehicle == null || !ids.Contains(g.vehicle.thingIDNumber)) continue;
                            if (g.phase == Idle || g.phase == Aiming) Rest(g, now, 0);
                        }
                    }, (Action<LocalTargetInfo>)null);
                }
            });
            return res;
        }

        static IEnumerable<Gizmo> Gizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            List<Gizmo> more = null;
            try { more = Buttons(__instance); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] shooting from seats, buttons: " + e, 0x5EA7F104); }
            if (more != null) for (int i = 0; i < more.Count; i++) yield return more[i];
        }
    }
}
