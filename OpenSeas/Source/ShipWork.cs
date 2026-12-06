// What ships do besides sailing: fishing, raiding, and the lighthouse that draws them.
//  - Net fishers (civil or pirate) trawl: they sail long lines across the sea dragging a net behind them. Sea animals
//    in the net's path are caught, and fish come up from the water's own fish stock (the same stock the colony fishes,
//    so a fished-out sea gives little). The catch goes into the boat's fishing crates (or onto the deck beside them).
//  - Rod fishers lie offshore and fish from the rail of their deck, from the same stock: a rod in hand, a float just
//    past the hull; each catch is reeled in and carried to the fishing barrels.
//  - Shore raiders run in to the shore near the colony and put their whole crew ashore to attack.
//  - Pirate fleets, pirate wanderers, pirate fishers: hostile ships that go about their business and fight when the
//    colony comes near or they are hit.
//  - A lighthouse on the map doubles how often every ship and sea event comes (these, and the raft mod's sea raids).
// C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using LudeonTK;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace OpenSeas
{
    public static class ShipWork
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            MethodInfo chance = AccessTools.Method(typeof(IncidentWorker), "ChanceFactorNow");
            if (chance != null) { h.Patch(chance, null, new HarmonyMethod(typeof(ShipWork), "Chance_Post")); notes.Add("a lighthouse draws ships"); }
            MethodInfo dmg = AccessTools.Method(typeof(Thing), "TakeDamage", new[] { typeof(DamageInfo) });
            if (dmg != null) h.Patch(dmg, new HarmonyMethod(typeof(ShipWork), "Damage_Pre"));
            MethodInfo pg = AccessTools.Method(typeof(Pawn), "GetGizmos");
            if (pg != null) { h.Patch(pg, null, new HarmonyMethod(typeof(ShipWork), "PawnGizmos_Post")); notes.Add("dismiss a ship's trader"); }
            MethodInfo msg = AccessTools.Method(typeof(Messages), "Message", new[] { typeof(Message), typeof(bool) });
            if (msg != null) { h.Patch(msg, new HarmonyMethod(typeof(ShipWork), "Message_Pre")); notes.Add("other ships' path failures not reported"); }
            // Vehicle Framework raises "cannot reach destination" / "needs more crew" with nothing attached: which
            // ship it is about is known from which ship is pathing at that moment.
            Type pf = AccessTools.TypeByName("Vehicles.VehiclePathFollower");
            MethodInfo pt = pf == null ? null : AccessTools.Method(pf, "PatherTick");
            patherVehF = pf == null ? null : AccessTools.Field(pf, "vehicle");
            if (pt != null && patherVehF != null) h.Patch(pt, new HarmonyMethod(typeof(ShipWork), "Pather_Pre"), null, null, new HarmonyMethod(typeof(ShipWork), "Pather_Fin"));
        }

        // Vehicle Framework reports every vehicle whose path fails ("... cannot reach destination"); only the colony's own.
        [ThreadStatic] public static Pawn Acting;
        static FieldInfo patherVehF;
        static void Pather_Pre(object __instance) { try { Acting = patherVehF.GetValue(__instance) as Pawn; } catch { Acting = null; } }
        static Exception Pather_Fin(Exception __exception) { Acting = null; return __exception; }

        static bool Failure(string t) { return t.Contains("cannot reach") || t.Contains("Not enough space") || t.Contains("Cannot move") || t.Contains("more crew") || t.Contains("cannot fit") || t.Contains("Cannot fit"); }

        static bool Message_Pre(Message msg)
        {
            try
            {
                if (msg == null || msg.text == null) return true;
                Pawn acting = Acting;
                if (acting != null && acting.Faction != Faction.OfPlayer && Failure(msg.text)) return false;
                if (msg.lookTargets == null) return true;
                Thing t = msg.lookTargets.PrimaryTarget.Thing;
                if (t == null || !Mover.IsVehicle(t) || t.Faction == Faction.OfPlayer) return true;
                return !(msg.text.Contains("cannot reach") || msg.text.Contains("Not enough space") || msg.text.Contains("Cannot move") || msg.text.Contains("more crew"));
            }
            catch { return true; }
        }

        static IEnumerable<Gizmo> PawnGizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            Gizmo d = null;
            try { d = ShipBrains.DismissGizmo(__instance); } catch { }
            if (d != null) yield return d;
        }

        // Who last harmed a pawn or ship (so a civil ship hit by pirates does not turn on the colony).
        public static readonly Dictionary<int, int> HarmByPlayer = new Dictionary<int, int>(), HarmByOther = new Dictionary<int, int>();
        static void Damage_Pre(Thing __instance, DamageInfo dinfo)
        {
            try
            {
                if (!(__instance is Pawn) || dinfo.Def == null || !dinfo.Def.harmsHealth) return;
                Thing by = dinfo.Instigator;
                if (by == null) return;
                int now = Find.TickManager.TicksGame;
                if (by.Faction == Faction.OfPlayer)
                {
                    // Only a hit the colony meant for this ship or its crew counts: stray shots and blasts aimed at a
                    // monster (the Feeder, the devil whale) or at pirates, and ships shoved into each other, do not.
                    if (MeantFor(dinfo, by, __instance)) HarmByPlayer[__instance.thingIDNumber] = now;
                }
                else HarmByOther[__instance.thingIDNumber] = now;
            }
            catch { }
        }

        // The ship a thing belongs to: a ship is its own, a pawn or building on a deck belongs to that deck's ship.
        static Thing ShipKey(Thing t)
        {
            if (t == null) return null;
            if (Mover.IsVehicle(t)) return t;
            Map m = t.MapHeld;
            if (m != null && Decks.IsDeck(m)) { Pawn s = Decks.ShipOf(m); if (s != null) return s; }
            return t;
        }

        static bool MeantFor(DamageInfo dinfo, Thing by, Thing victim)
        {
            Thing key = ShipKey(victim);
            Thing meant = dinfo.IntendedTarget;
            if (meant != null) return ShipKey(meant) == key;
            // no intended target on the hit (melee, some mods): what the attacker is busy with decides
            Pawn p = by as Pawn;
            if (p != null)
            {
                if (Mover.IsVehicle(p)) return ShipPhysics.RamBy == p && ShipKey(ShipPhysics.RamAt) == key;   // only a ram the colony drove in on purpose
                Job j = p.CurJob;
                Building_Turret manned = j != null && j.def == JobDefOf.ManTurret ? j.targetA.Thing as Building_Turret : null;
                if (manned != null) return Aims(manned.CurrentTarget, key);
                Stance_Busy st = p.stances == null ? null : p.stances.curStance as Stance_Busy;
                if (st != null && st.focusTarg.IsValid) return Aims(st.focusTarg, key);
                if (j != null && j.targetA.IsValid) return Aims(j.targetA, key);
                return false;
            }
            Building_Turret tur = by as Building_Turret;
            if (tur != null) return Aims(tur.CurrentTarget, key);
            return false;
        }

        // whether an aim is at that ship: a thing of it, or a spot of the sea under its hull
        static bool Aims(LocalTargetInfo t, Thing key)
        {
            if (!t.IsValid || key == null) return false;
            if (t.HasThing) return ShipKey(t.Thing) == key;
            return Mover.IsVehicle(key) && key.Spawned && key.OccupiedRect().ExpandedBy(1).Contains(t.Cell);
        }

        static ThingDef harbourMaster;
        public static bool HasHarbourMaster(Map map)
        {
            if (harbourMaster == null) harbourMaster = DefDatabase<ThingDef>.GetNamedSilentFail("OS_HarbourMaster");
            return harbourMaster != null && map != null && map.listerThings.ThingsOfDef(harbourMaster).Count > 0;
        }

        // ---------------------------------------------------------------- the lighthouse
        static ThingDef lighthouse;
        static bool lookedLighthouse;
        static void Chance_Post(IncidentWorker __instance, IIncidentTarget target, ref float __result)
        {
            try
            {
                IncidentDef d = __instance.def;
                if (d == null) return;
                string n = d.defName;
                if (!(n.StartsWith("OS_Ship") || n == "MVO_AssaultSea" || n == "MVO_AmbushSea")) return;
                Map map = target as Map;
                if (map == null) return;
                if (!lookedLighthouse) { lookedLighthouse = true; lighthouse = DefDatabase<ThingDef>.GetNamedSilentFail("DP_Lighthouse"); }
                if (lighthouse != null && map.listerThings.ThingsOfDef(lighthouse).Count > 0) __result *= 2f;
                if (HasHarbourMaster(map))
                {
                    bool trade = n == "OS_ShipTrader" || n == "OS_ShipConvoy" || n == "OS_ShipTradingFleet" || n == "OS_ShipSmugglers" || n == "OS_ShipSlavers";
                    __result *= trade ? 2.5f : 1.4f;
                }
            }
            catch { }
        }

        // ---------------------------------------------------------------- piers
        // Every water terrain takes a pier, whatever mod made it and whatever it lets be built on it otherwise.
        public static void Pierable(List<string> notes)
        {
            TerrainAffordanceDef pier = DefDatabase<TerrainAffordanceDef>.GetNamedSilentFail("OS_Pierable");
            if (pier == null) return;
            int n = 0;
            List<string> odd = new List<string>();
            foreach (TerrainDef t in DefDatabase<TerrainDef>.AllDefsListForReading)
            {
                if (!(t.IsWater || t.IsOcean || t.IsRiver || t.defName.IndexOf("Water", StringComparison.OrdinalIgnoreCase) >= 0)) continue;
                if (t.affordances == null) t.affordances = new List<TerrainAffordanceDef>();
                if (!t.affordances.Contains(pier)) { t.affordances.Add(pier); n++; }
                if (!t.affordances.Any(a => a.defName == "Bridgeable")) odd.Add(t.defName);
            }
            notes.Add("piers: on " + n + " water terrains" + (odd.Count > 0 ? " (not bridgeable otherwise: " + string.Join(", ", odd.ToArray()) + ")" : ""));
        }

        // ---------------------------------------------------------------- the catch
        static ThingDef FishFrom(Map map, IntVec3 at)
        {
            try
            {
                WaterBody wb = FishingUtility.GetWaterBody(at, map);
                if (wb != null && wb.HasFish && wb.Population >= 1f)
                {
                    List<ThingDef> common = wb.CommonFish == null ? null : wb.CommonFish.ToList();
                    List<ThingDef> rare = wb.UncommonFish == null ? null : wb.UncommonFish.ToList();
                    if (rare != null && rare.Count > 0 && Rand.Chance(0.12f)) return rare.RandomElement();
                    if (common != null && common.Count > 0) return common.RandomElement();
                }
            }
            catch { }
            return SeaFish();                                                       // the open sea always has something
        }

        static List<ThingDef> seaFish, rareSeaFish;
        internal static ThingDef SeaFish()
        {
            if (seaFish == null)
            {
                seaFish = new[] { "Fish_Cod", "Fish_Bluefish", "Fish_Flounder", "Fish_Dogfish", "Fish_Salmon" }.Select(n => DefDatabase<ThingDef>.GetNamedSilentFail(n)).Where(d => d != null).ToList();
                rareSeaFish = new[] { "Fish_Tuna", "Fish_Marlin" }.Select(n => DefDatabase<ThingDef>.GetNamedSilentFail(n)).Where(d => d != null).ToList();
                if (seaFish.Count == 0)
                    seaFish = DefDatabase<ThingDef>.AllDefsListForReading.Where(d => d.thingCategories != null && d.thingCategories.Any(c => c.defName == "Fish")).ToList();
                if (seaFish.Count == 0)
                {
                    ThingDef meat = DefDatabase<ThingDef>.GetNamedSilentFail("Meat_Fish") ?? DefDatabase<ThingDef>.GetNamedSilentFail("RawFish");
                    if (meat != null) seaFish.Add(meat);
                }
            }
            if (rareSeaFish.Count > 0 && Rand.Chance(0.12f)) return rareSeaFish.RandomElement();
            return seaFish.Count > 0 ? seaFish.RandomElement() : null;
        }

        static readonly HashSet<int> toldCatch = new HashSet<int>();

        static void TakeFromStock(Map map, IntVec3 at, float amount)
        {
            try { WaterBody wb = FishingUtility.GetWaterBody(at, map); if (wb != null) wb.Population = Mathf.Max(0f, wb.Population - amount); } catch { }
        }

        // Into the fishing crates on deck (or onto the deck next to them).
        static void Stow(Pawn ship, Thing t)
        {
            Map deck = Decks.DeckOf(ship);
            if (deck == null) { t.Destroy(); return; }
            ThingDef crate = DefDatabase<ThingDef>.GetNamedSilentFail("OS_FishingCrate");
            List<Thing> crates = crate == null ? new List<Thing>() : deck.listerThings.ThingsOfDef(crate);
            string what = t.LabelCap;
            foreach (Thing c in crates.InRandomOrder().ToList())                     // into a crate itself first
            {
                if (GenPlace.TryPlaceThing(t, c.Position, deck, ThingPlaceMode.Direct)) { Told(ship, what, "a crate"); return; }
                if (t.Destroyed) return;
            }
            IntVec3 near = crates.Count > 0 ? crates.RandomElement().Position : Decks.Mid(deck);
            if (GenPlace.TryPlaceThing(t, near, deck, ThingPlaceMode.Near)) Told(ship, what, "the deck");
            else t.Destroy();
        }

        static void Told(Pawn ship, string what, string where)
        {
            if (toldCatch.Add(ship.thingIDNumber)) Log.Message("[Open Seas] " + ship.LabelShort + " landed its first catch (" + what + ") into " + where + ".");
        }

        static void Land(Pawn ship, Map map, IntVec3 water, int count)
        {
            ThingDef fish = FishFrom(map, water);
            if (fish == null || count <= 0) return;
            Thing t = ThingMaker.MakeThing(fish);
            t.stackCount = Mathf.Min(count, fish.stackLimit);
            TakeFromStock(map, water, t.stackCount);
            Stow(ship, t);
        }

        // ---------------------------------------------------------------- net fishing
        // stage 0: choose a line - 1: trawling it - after 3 to 5 lines the boat leaves
        public static void NetFish(ShipRecord r, Map map, int now)
        {
            Pawn ship = r.ship;
            if (r.stage == 0 || (!PirateShips.IsMoving(ship) && now >= r.timer))
            {
                if (r.legs >= 3 + (ship.thingIDNumber % 3)) { r.role = ShipRole.Leaving; r.exit = ShipBrains.ExitFor(r, map); return; }
                IntVec3 c;
                if ((ShipBrains.CruiseSpot(map, ship, 100f, 250f, out c) || ShipBrains.CruiseSpot(map, ship, 30f, 70f, out c))) PirateShips.Sail(ship, c);
                r.legs++; r.stage = 1; r.timer = now + 600;
                return;
            }
            if (!PirateShips.IsMoving(ship)) return;
            IntVec3 net = NetCell(ship);
            if (!net.InBounds(map)) return;
            // sea animals in the net's path
            foreach (Pawn a in GenRadial.RadialDistinctThingsAround(net, map, 3.2f, true).OfType<Pawn>().ToList())
            {
                if (a.Dead || a.Destroyed || Mover.IsVehicle(a) || a.RaceProps == null || a.RaceProps.Humanlike || !SeaCreatures.IsAquatic(a)) continue;
                if (a.BodySize > 2.5f) continue;                                    // whales tear through nets
                try
                {
                    a.Kill(new DamageInfo(DamageDefOf.Crush, 999f, 0f, -1f, ship));
                    Corpse body = a.Corpse;
                    if (body != null && body.Spawned) { body.DeSpawn(); Stow(ship, body); }
                }
                catch { }
            }
            // fish from the stock, every ten seconds of trawling
            if (now % 600 < 30) Land(ship, map, net, Rand.RangeInclusive(3, 9));
        }

        // Where the net is: a few cells astern.
        public static IntVec3 NetCell(Pawn ship)
        {
            IntVec3 back = ship.Rotation.Opposite.FacingCell;
            int len = Mathf.Max(ship.def.size.x, ship.def.size.z) / 2 + 5;
            return ship.Position + back * len;
        }

        // ---------------------------------------------------------------- rod fishing (while lying offshore)
        // Each hand takes a place at the rail (a deck cell beside the hull's edge, under the open sky), faces the water
        // and holds a rod out over it: a short rod drawn in their hands, a line down to a float just past the hull. Now
        // and then a fish bites (the float dips and the water splashes), they reel it in (the float comes up to the rod
        // tip with the fish on it), and the catch lands on the deck at their feet. They carry it to the fishing barrels
        // and go back to the rail. A catch not stowed within 20 s (no barrel, the way blocked, the barrels full) is put
        // in or beside a barrel anyway. A bite that gets away (one in four) is just a splash.
        // Fishing is what a hand does with nothing else to do, never instead of what they would otherwise do:
        //  - Only an idle hand takes up a rod (no job, or only waiting about or wandering), and they are given the
        //    work as their own job, not an order, so their own sense of danger and their crew's plans still come first.
        //    If they take up anything else, the rod is put down.
        //  - They fish in spells (1-2 minutes), then put the rod down for a while (20-50 s) and do as they like.
        //  - Never in a fight: anyone hostile to the ship's people on its deck, or within 30 tiles of it on the sea or
        //    on another deck, and every rod comes in at once; hands with an enemy aboard go straight for them. A hand
        //    who has been hurt or has an enemy in their sights in the last 15 s doesn't fish either.
        // Run every 30 ticks from ShipBrains.Think; drawn every frame by DrawRods.
        const int Waiting = 0, Biting = 1, Reeling = 2, Carrying = 3;
        const int BiteTicks = 60, ReelTicks = 90;
        const float ThreatRange = 30f;
        class Rod
        {
            public Pawn hand, ship; public IntVec3 spot; public Rot4 face; public int state, nextBite, since, haulUntil; public Thing fish;
            public bool on; public int spellEnd, restUntil; public Job job;
        }
        static readonly Dictionary<int, Rod> rods = new Dictionary<int, Rod>();

        // A place at the rail: a cell of open deck with the outside of the hull beside it, and which way the water is.
        class RailSpot { public IntVec3 cell; public Rot4 face; }
        class RailCache { public int at; public List<RailSpot> spots; }
        static readonly Dictionary<int, RailCache> railCache = new Dictionary<int, RailCache>();

        static List<RailSpot> Rail(Pawn ship, Map deck, int now)
        {
            RailCache rc;
            if (railCache.TryGetValue(ship.thingIDNumber, out rc) && now - rc.at < 2500) return rc.spots;
            var all = new List<RailSpot>();
            // the hull's own outline first; if it cannot be read, any open cell beside something nobody can walk on
            for (int pass = 0; pass < 2 && all.Count == 0; pass++)
                foreach (IntVec3 c in Decks.Cells(deck))
                {
                    if (!c.InBounds(deck) || !c.Standable(deck) || c.Roofed(deck) || ShipSpawner.Outside(ship, deck, c)) continue;
                    for (int k = 0; k < 4; k++)
                    {
                        IntVec3 n = c + GenAdj.CardinalDirections[k];
                        bool water = pass == 0 ? ShipSpawner.Outside(ship, deck, n) : (!n.InBounds(deck) || !n.Walkable(deck)) && n.GetEdifice(deck) == null;
                        if (!water) continue;
                        all.Add(new RailSpot { cell = c, face = Rot4.FromIntVec3(GenAdj.CardinalDirections[k]) });
                        break;
                    }
                }
            railCache[ship.thingIDNumber] = new RailCache { at = now, spots = all };
            return all;
        }

        // Spread along the rail: each next place the farthest from those already taken.
        static List<RailSpot> RodSpots(Pawn ship, Map deck, int want, int now)
        {
            List<RailSpot> rail = Rail(ship, deck, now);
            var list = new List<RailSpot>();
            if (rail.Count == 0) return list;
            IntVec3 mid = Decks.Mid(deck);
            var left = new List<RailSpot>(rail);
            while (list.Count < want && left.Count > 0)
            {
                RailSpot best = left[0]; float bd = -1f;
                foreach (RailSpot s in left)
                {
                    float d = list.Count == 0 ? (s.cell - mid).LengthHorizontalSquared : list.Min(x => (x.cell - s.cell).LengthHorizontalSquared);
                    if (d > bd) { bd = d; best = s; }
                }
                list.Add(best); left.Remove(best);
            }
            return list;
        }

        static ThingDef crateDef;
        static Thing NearestCrate(Map deck, IntVec3 from)
        {
            if (crateDef == null) crateDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_FishingCrate");
            if (crateDef == null) return null;
            Thing best = null; float bd = float.MaxValue;
            foreach (Thing c in deck.listerThings.ThingsOfDef(crateDef))
            {
                float d = (c.Position - from).LengthHorizontalSquared;
                if (d < bd) { bd = d; best = c; }
            }
            return best;
        }

        static bool InCrate(Thing t)
        {
            if (t == null || !t.Spawned || crateDef == null) return false;
            List<Thing> here = t.Position.GetThingList(t.Map);
            for (int i = 0; i < here.Count; i++) if (here[i].def == crateDef) return true;
            return false;
        }

        // Anyone hostile to the ship's people near enough to matter; those on its own deck in `aboard`.
        static bool Threatened(Pawn ship, Map sea, Map deck, List<Pawn> aboard)
        {
            bool any = false;
            Vector3 at = ship.DrawPos;
            var maps = new List<Map> { sea };
            try { foreach (Map m in Decks.MapsOver(sea)) if (m != null && !maps.Contains(m)) maps.Add(m); } catch { }
            if (!maps.Contains(deck)) maps.Add(deck);
            foreach (Map m in maps)
                foreach (Pawn f in m.mapPawns.AllPawnsSpawned)
                {
                    if (f == null || f == ship || f.Dead || f.Downed || !f.HostileTo(ship.Faction)) continue;
                    if (m == deck) { any = true; if (!Mover.IsVehicle(f)) aboard.Add(f); continue; }
                    Vector3 fp = m == sea ? f.DrawPos : Decks.SeaPos(f);
                    if ((new Vector2(fp.x - at.x, fp.z - at.z)).magnitude <= ThreatRange + Mathf.Max(ship.def.size.x, ship.def.size.z) * 0.5f) any = true;
                }
            return any;
        }

        // Has this hand something better to do than fish: a fight of their own, a fit, an order.
        static bool Busy(Pawn p, int now)
        {
            if (p.Drafted || p.InMentalState || p.mindState == null) return true;
            if (p.mindState.enemyTarget != null) return true;
            if (now - p.mindState.lastHarmTick < 900 || now - p.mindState.lastAttackTargetTick < 900) return true;
            return false;
        }

        // Doing nothing in particular (or already at their rod).
        static bool Idle(Pawn p, Rod rod)
        {
            Job j = p.CurJob;
            if (j == null) return true;
            if (rod != null && j == rod.job) return true;
            if (j.playerForced) return false;
            JobDef d = j.def;
            return d == JobDefOf.Wait || d == JobDefOf.Wait_Wander || d == JobDefOf.GotoWander || d == JobDefOf.Wait_MaintainPosture;
        }

        static void Give(Pawn p, Rod rod, Job j)
        {
            rod.job = j;
            try { p.jobs.StartJob(j, JobCondition.InterruptForced); } catch { }
        }

        // Rod down: stop the job it gave them (and nothing else), and rest for `rest` ticks before the next spell.
        static void PutDown(Rod rod, int now, int rest)
        {
            if (rod.state == Carrying && rod.fish != null && !rod.fish.Destroyed && !InCrate(rod.fish)) PutAway(rod.ship, rod.hand, rod.fish);
            rod.fish = null;
            rod.on = false; rod.state = Waiting;
            rod.restUntil = now + rest;
            try { if (rod.hand != null && rod.hand.Spawned && rod.job != null && rod.hand.CurJob == rod.job) rod.hand.jobs.EndCurrentJob(JobCondition.InterruptForced); } catch { }
            rod.job = null;
        }

        public static void RodFish(ShipRecord r, Map map, int now)
        {
            Pawn ship = r.ship;
            Map deck = Decks.DeckOf(ship);
            if (deck == null) return;
            List<Pawn> hands = deck.mapPawns.AllPawnsSpawned.Where(p => p.RaceProps != null && p.RaceProps.Humanlike && !p.Downed && p.Faction == ship.Faction && !SlaveShips.Chattel(p)).ToList();      // never its captives
            if (hands.Count == 0) return;
            // a fight: every rod comes in, and anyone with an enemy aboard goes for them
            var aboard = new List<Pawn>();
            if (Threatened(ship, map, deck, aboard))
            {
                foreach (Pawn p in hands)
                {
                    Rod rod;
                    if (rods.TryGetValue(p.thingIDNumber, out rod) && rod.ship == ship && rod.on) PutDown(rod, now, Rand.Range(1800, 3600));
                    if (aboard.Count > 0 && !p.Drafted && !p.InMentalState && p.mindState != null && p.mindState.enemyTarget == null
                        && (p.CurJob == null || (p.CurJob.def != JobDefOf.AttackMelee && p.CurJob.def != JobDefOf.AttackStatic)))
                        SeatDismount.Fight(p, deck, aboard);
                }
                return;
            }
            // who fishes: those already at a rod who are still free, then idle hands who have rested
            var fishers = new List<Pawn>();
            foreach (Pawn p in hands)
            {
                Rod rod;
                rods.TryGetValue(p.thingIDNumber, out rod);
                if (rod != null && rod.ship != ship) { rods.Remove(p.thingIDNumber); rod = null; }
                bool carrying = rod != null && rod.on && rod.state == Carrying;
                if (rod != null && rod.on)
                {
                    bool stillOurs = carrying ? true : Idle(p, rod);
                    if (Busy(p, now) || !stillOurs) { PutDown(rod, now, Rand.Range(1200, 3000)); continue; }
                    if (now >= rod.spellEnd && !carrying) { PutDown(rod, now, Rand.Range(1200, 3000)); continue; }
                    fishers.Add(p);
                    continue;
                }
                if (rod != null && now < rod.restUntil) continue;
                if (Busy(p, now) || !Idle(p, rod)) continue;
                fishers.Add(p);
            }
            if (fishers.Count == 0) return;
            List<RailSpot> spots = RodSpots(ship, deck, Mathf.Min(fishers.Count, 4), now);
            for (int i = 0; i < fishers.Count; i++)
            {
                Pawn p = fishers[i];
                Rod rod;
                rods.TryGetValue(p.thingIDNumber, out rod);
                // carrying a catch to the barrels: let them, then back to the rail
                if (rod != null && rod.on && rod.state == Carrying)
                {
                    bool stowed = rod.fish == null || rod.fish.Destroyed || InCrate(rod.fish);
                    bool hauling = rod.job != null && p.CurJob == rod.job;
                    if (!stowed && hauling && now < rod.haulUntil) continue;
                    if (!stowed) PutAway(ship, p, rod.fish);
                    rod.fish = null; rod.state = Waiting; rod.nextBite = now + Rand.Range(600, 1500);
                }
                if (i >= spots.Count) { if (rod != null && rod.on) PutDown(rod, now, Rand.Range(600, 1800)); continue; }
                RailSpot s = spots[i];
                if (rod == null) { rod = new Rod { hand = p, ship = ship }; rods[p.thingIDNumber] = rod; }
                if (!rod.on || rod.spot != s.cell)
                {
                    if (!rod.on) rod.spellEnd = now + Rand.Range(3600, 7200);
                    rod.on = true; rod.spot = s.cell; rod.face = s.face; rod.state = Waiting; rod.nextBite = now + Rand.Range(600, 1500);
                }
                if (p.Position != s.cell)
                {
                    rod.state = Waiting;
                    if (p.CurJob == null || p.CurJob != rod.job || p.CurJob.def != JobDefOf.Goto || p.CurJob.targetA.Cell != s.cell)
                    {
                        Job go = JobMaker.MakeJob(JobDefOf.Goto, s.cell);
                        go.expiryInterval = 2400;
                        go.checkOverrideOnExpire = true;
                        Give(p, rod, go);
                    }
                    continue;
                }
                if (p.CurJob == null || p.CurJob != rod.job || p.CurJob.def != JobDefOf.Wait)
                {
                    Job wait = JobMaker.MakeJob(JobDefOf.Wait, 1200);
                    wait.checkOverrideOnExpire = true;
                    Give(p, rod, wait);
                }
                p.Rotation = rod.face;
                switch (rod.state)
                {
                    case Waiting:
                        if (now < rod.nextBite) break;
                        rod.state = Biting; rod.since = now;
                        try { FleckMaker.WaterSplash(Bobber(rod, now), map, 0.9f, 2.5f); } catch { }
                        break;
                    case Biting:
                        if (now - rod.since < BiteTicks) break;
                        if (Rand.Chance(0.75f)) { rod.state = Reeling; rod.since = now; }
                        else { rod.state = Waiting; rod.nextBite = now + Rand.Range(600, 1500); }      // it got away
                        break;
                    case Reeling:
                        if (now - rod.since < ReelTicks) break;
                        Catch(rod, ship, map, deck, p, now);
                        break;
                }
            }
        }

        // The fish is on the deck at the hand's feet; they take it to the nearest barrel.
        static void Catch(Rod rod, Pawn ship, Map map, Map deck, Pawn p, int now)
        {
            rod.state = Waiting; rod.nextBite = now + Rand.Range(900, 2200);
            IntVec3 water = Bobber(rod, now).ToIntVec3();
            if (!water.InBounds(map)) water = ship.Position;
            ThingDef fish = FishFrom(map, water);
            if (fish == null) return;
            Thing t = ThingMaker.MakeThing(fish);
            t.stackCount = Mathf.Min(Rand.RangeInclusive(1, 3), fish.stackLimit);
            TakeFromStock(map, water, t.stackCount);
            string label = "+" + t.stackCount + " " + fish.label;
            try { MoteMaker.ThrowText(p.Position.ToVector3Shifted(), deck, label, new Color(0.75f, 0.9f, 1f), 2.5f); } catch { }
            Thing crate = NearestCrate(deck, p.Position);
            if (crate == null || !GenPlace.TryPlaceThing(t, p.Position, deck, ThingPlaceMode.Near) || t.Destroyed || !t.Spawned)
            {
                if (!t.Destroyed && !t.Spawned) Stow(ship, t);
                return;
            }
            Told(ship, fish.label, "a hand at the rail");
            Job haul = JobMaker.MakeJob(JobDefOf.HaulToCell, t, crate.Position);
            haul.count = t.stackCount;
            haul.haulMode = HaulMode.ToCellStorage;
            haul.expiryInterval = 1200;
            bool took = false;
            haul.checkOverrideOnExpire = true;
            try { rod.job = haul; p.jobs.StartJob(haul, JobCondition.InterruptForced); took = p.CurJob == haul; } catch { }
            if (!took) { PutAway(ship, p, t); return; }
            rod.state = Carrying; rod.fish = t; rod.haulUntil = now + 1200;
        }

        // A catch that did not get to a barrel on its own feet: into (or beside) one now.
        static void PutAway(Pawn ship, Pawn p, Thing fish)
        {
            try
            {
                if (fish == null || fish.Destroyed) return;
                if (p != null && p.carryTracker != null && p.carryTracker.CarriedThing == fish)
                {
                    Thing dropped;
                    p.carryTracker.TryDropCarriedThing(p.Position, ThingPlaceMode.Near, out dropped);
                    if (dropped != null) fish = dropped;
                }
                if (fish.Destroyed || InCrate(fish)) return;
                if (fish.Spawned) fish.DeSpawn();
                Stow(ship, fish);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] stowing a rod catch: " + e.Message, 0x0A51A5F1); }
        }

        // Done fishing here (moving on, or leaving): the hands put their rods away.
        public static void StopRods(Pawn ship)
        {
            foreach (int id in rods.Keys.ToList())
            {
                Rod rod = rods[id];
                if (rod.ship != ship) continue;
                rods.Remove(id);
                try { if (rod.hand != null && rod.hand.Spawned && rod.job != null && rod.hand.CurJob == rod.job) rod.hand.jobs.EndCurrentJob(JobCondition.InterruptForced); } catch { }
            }
            railCache.Remove(ship.thingIDNumber);
        }

        // Which way the water is, on the sea: out from the rail spot (a deck turns with its ship).
        static Vector3 Out(Rod rod, out Vector3 at)
        {
            Map deck = rod.hand.Map;
            at = Decks.ToSea(deck, rod.spot.ToVector3Shifted());
            Vector3 o = Decks.ToSea(deck, (rod.spot + rod.face.FacingCell).ToVector3Shifted()) - at;
            o.y = 0f;
            if (o.sqrMagnitude < 0.01f) o = new Vector3(0f, 0f, 1f);
            return o.normalized;
        }

        // Where the float lies: a cell and a half past the rail, riding the swell.
        static Vector3 Bobber(Rod rod, int now)
        {
            Vector3 at;
            Vector3 o = Out(rod, out at);
            float t = now / 60f + rod.hand.thingIDNumber;
            Vector3 side = new Vector3(o.z, 0f, -o.x);
            return at + o * (1.9f + 0.12f * Mathf.Sin(t * 0.7f)) + side * (0.15f + 0.12f * Mathf.Sin(t * 0.43f));
        }

        static Material lineMat, floatMat, rodMat, fishMat;
        public static void DrawRods(Map map)
        {
            if (rods.Count == 0) return;
            if (lineMat == null) lineMat = MaterialPool.MatFrom(GenDraw.LineTexPath, ShaderDatabase.Transparent, new Color(0.92f, 0.9f, 0.82f, 0.7f));
            if (rodMat == null) rodMat = MaterialPool.MatFrom(GenDraw.LineTexPath, ShaderDatabase.Transparent, new Color(0.36f, 0.24f, 0.13f, 1f));
            if (floatMat == null) floatMat = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.85f, 0.15f, 0.1f, 0.95f));
            if (fishMat == null) fishMat = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.75f, 0.8f, 0.84f, 1f));
            int now = Find.TickManager.TicksGame;
            foreach (Rod rod in rods.Values)
            {
                try
                {
                    Pawn p = rod.hand;
                    if (!rod.on || p == null || !p.Spawned || p.Position != rod.spot || rod.state == Carrying) continue;
                    if (rod.ship == null || !rod.ship.Spawned || rod.ship.Map != map) continue;
                    Vector3 at;
                    Vector3 o = Out(rod, out at);
                    Vector3 side = new Vector3(o.z, 0f, -o.x);
                    float y = AltitudeLayer.MoteOverhead.AltitudeFor();
                    Vector3 body = p.DrawPos;                                   // already on the sea (the framework puts it there)
                    body.y = y;
                    Vector3 hand = body + o * 0.15f + side * 0.14f;
                    float pull = rod.state == Biting ? 0.12f * Mathf.Abs(Mathf.Sin(now * 0.5f)) : rod.state == Reeling ? 0.18f : 0f;
                    Vector3 tip = body + o * (1.3f - pull) + side * (0.14f + pull * 0.5f);
                    Vector3 bob = Bobber(rod, now);
                    bob.y = y;
                    float k = rod.state == Reeling ? Mathf.Clamp01((now - rod.since) / (float)ReelTicks) : 0f;
                    Vector3 end = Vector3.Lerp(bob, tip - o * 0.1f, k * k);
                    GenDraw.DrawLineBetween(hand, tip, rodMat, 0.07f);
                    GenDraw.DrawLineBetween(tip, end, lineMat, 0.025f);
                    if (rod.state == Reeling && k > 0.15f)
                    {
                        // the fish on the hook, flapping
                        float ang = Vector3.SignedAngle(Vector3.forward, o, Vector3.up) + 90f + 25f * Mathf.Sin(now * 0.9f);
                        Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(end + new Vector3(0f, 0.01f, 0f), Quaternion.AngleAxis(ang, Vector3.up), new Vector3(0.38f, 1f, 0.16f)), fishMat, 0);
                    }
                    else
                    {
                        float size = rod.state == Biting && (now / 6) % 2 == 0 ? 0.13f : 0.2f;   // ducking under when a fish takes it
                        Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(end, Quaternion.identity, new Vector3(size, 1f, size)), floatMat, 0);
                    }
                }
                catch { }
            }
        }

        // Its net, drawn behind a trawling boat.
        static Material netMat;
        public static void DrawNets(Map map)
        {
            ShipsWorld w = ShipsWorld.Get;
            if (w == null || map == null) return;
            foreach (ShipRecord r in w.ships)
            {
                if (r.role != ShipRole.NetFisher || r.ship == null || !r.ship.Spawned || r.ship.Map != map || !PirateShips.IsMoving(r.ship)) continue;
                try
                {
                    if (netMat == null) netMat = NetMaterial();
                    Vector3 back = r.ship.Rotation.Opposite.FacingCell.ToVector3();
                    float half = Mathf.Max(r.ship.def.size.x, r.ship.def.size.z) / 2f;
                    Vector3 pos = r.ship.DrawPos + back * (half + 3.5f);
                    pos.y = AltitudeLayer.Shadows.AltitudeFor() + 0.01f;
                    Quaternion rot = Quaternion.AngleAxis(r.ship.Rotation.AsAngle, Vector3.up);
                    Matrix4x4 m = Matrix4x4.TRS(pos, rot, new Vector3(6f, 1f, 7f));
                    Graphics.DrawMesh(MeshPool.plane10, m, netMat, 0);
                }
                catch { }
            }
        }

        static Material NetMaterial()
        {
            try
            {
                const int N = 64;
                var tex = new Texture2D(N, N, TextureFormat.ARGB32, false);
                var px = new Color[N * N];
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        bool line = x % 8 == 0 || y % 8 == 0;
                        float fade = Mathf.Clamp01(1f - Mathf.Abs(x - N / 2f) / (N / 2f) * 0.6f) * Mathf.Clamp01((float)y / N + 0.35f);
                        px[y * N + x] = line ? new Color(0.78f, 0.72f, 0.55f, 0.75f * fade) : new Color(0f, 0f, 0f, 0f);
                    }
                tex.SetPixels(px);
                tex.Apply();
                return MaterialPool.MatFrom(new MaterialRequest(tex, ShaderDatabase.Transparent));
            }
            catch { return SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.7f, 0.65f, 0.5f, 0.3f)); }
        }

        // ---------------------------------------------------------------- shore raiders
        // stage 0: find the shore - 1: run in - then the crew goes ashore to attack and the ship stays to fight
        public static void Raid(ShipRecord r, Map map, int now)
        {
            Pawn ship = r.ship;
            if (r.stage == 0)
            {
                IntVec3 dock, board;
                if (!ShipBrains.FindDock(map, out dock, out board, ship)) { r.role = ShipRole.Hostile; return; }
                r.dock = dock; r.board = board; r.stage = 1; r.timer = now + 30000;
                PirateShips.Sail(ship, dock);
                return;
            }
            if (!ShipBrains.AtDock(r, PirateShips.IsMoving(ship)))
            {
                if (!PirateShips.IsMoving(ship) && now % 300 < 30) PirateShips.Sail(ship, r.dock);
                if (now > r.timer) r.role = ShipRole.Hostile;
                return;
            }
            Map deck = Decks.DeckOf(ship);
            List<Pawn> party = deck == null ? new List<Pawn>() : deck.mapPawns.AllPawnsSpawned.Where(p => p.RaceProps.Humanlike && !p.Downed && p.Faction == ship.Faction).ToList();
            if (party.Count == 0) { r.role = ShipRole.Hostile; return; }
            var landed = new List<Pawn>();
            foreach (Pawn p in party)
            {
                IntVec3 c;
                if (!CellFinder.TryFindRandomCellNear(r.board, map, 4, x => x.Standable(map) && !x.GetTerrain(map).IsWater, out c)) c = r.board;
                ShipBrains.Ashore(p, c, map);
                landed.Add(p);
            }
            LordMaker.MakeNewLord(ship.Faction, new LordJob_AssaultColony(ship.Faction, true, true, false, false, true), map, landed);
            Find.LetterStack.ReceiveLetter("Raiders from the sea", "A ship of " + ship.Faction.Name + " has run in to your shore and put " + landed.Count + " raiders ashore. The ship stays off the coast to fight.", LetterDefOf.ThreatBig, new LookTargets(landed));
            r.role = ShipRole.Hostile;
        }

        // ---------------------------------------------------------------- pirate encounters
        internal static Faction Pirates()
        {
            return Find.FactionManager.AllFactionsListForReading.Where(x => !x.IsPlayer && !x.defeated && !x.Hidden && x.def.humanlikeFaction && x.HostileTo(Faction.OfPlayer))
                .OrderByDescending(x => x.def.permanentEnemy ? 1 : 0).ThenBy(x => Rand.Value).FirstOrDefault();
        }

        internal static List<PawnKindDef> Fighters(Faction f)
        {
            var list = new List<PawnKindDef>();
            if (f.def.pawnGroupMakers != null)
                foreach (PawnGroupMaker m in f.def.pawnGroupMakers)
                    if (m.kindDef == PawnGroupKindDefOf.Combat && m.options != null)
                        foreach (PawnGenOption o in m.options) if (o.kind != null && o.kind.RaceProps.Humanlike && !list.Contains(o.kind)) list.Add(o.kind);
            if (list.Count == 0 && f.def.basicMemberKind != null) list.Add(f.def.basicMemberKind);
            return list;
        }

        static Pawn PirateShip(Map map, string style, Faction f, int crew, ShipRole role, IntVec3? near, params string[] hulls)
        {
            var hs = hulls.Length > 0 ? hulls : new[] { "Keel", "Roundnose" };
            string hull = hs.RandomElement();
            PrefabDef preset = ShipSpawner.Preset(hull, style) ?? ShipSpawner.Preset(hull, "Pirate");
            IntVec3 at = IntVec3.Invalid;
            if (near.HasValue)
            {
                ShipSpawner.SpotNear(map, near.Value, ShipSpawner.HullLength(hull), out at);
            }
            else ShipSpawner.TryEdgeCell(map, out at);
            if (!at.IsValid) return null;
            Pawn ship = ShipSpawner.SpawnShip(map, hull, preset, f, at, ShipSpawner.Inward(map, at), crew, Fighters(f));
            if (ship != null) ShipBrains.Register(ship, role);
            return ship;
        }

        public static bool PirateFleet(Map map)
        {
            Faction f = Pirates();
            if (f == null) return false;
            int n = Rand.RangeInclusive(2, 4);
            Pawn first = null; int made = 0;
            for (int i = 0; i < n; i++)
            {
                Pawn s = PirateShip(map, "Pirate", f, Rand.RangeInclusive(3, 6), ShipRole.Hostile, first == null ? (IntVec3?)null : first.Position, "Keel", "Roundnose", "Pontoon");
                if (s == null) continue;
                if (first == null) first = s;
                made++;
            }
            if (made > 0) Find.LetterStack.ReceiveLetter("Pirate fleet", made + " pirate ships of " + f.Name + " have come into your waters together. They will hunt for you.", LetterDefOf.ThreatBig, first);
            return made > 0;
        }

        public static bool PirateWanderers(Map map)
        {
            Faction f = Pirates();
            if (f == null) return false;
            Pawn s = PirateShip(map, "Pirate", f, Rand.RangeInclusive(3, 5), ShipRole.Wanderer, null);
            if (s == null) return false;
            Find.LetterStack.ReceiveLetter("Pirates at sea", "A pirate ship of " + f.Name + " is wandering your waters. It may pass you by - or find you.", LetterDefOf.ThreatSmall, s);
            return true;
        }

        public static bool ShoreRaid(Map map)
        {
            Faction f = Pirates();
            IntVec3 d, b;
            if (f == null || !ShipBrains.FindDock(map, out d, out b)) return false;
            Pawn s = PirateShip(map, "Pirate", f, Rand.RangeInclusive(6, 10), ShipRole.Raider, null, "Keel", "Roundnose", "Pontoon");
            if (s == null) return false;
            Find.LetterStack.ReceiveLetter("Ship making for your shore", "A pirate ship of " + f.Name + " is running in fast toward your shore, its deck crowded with raiders.", LetterDefOf.ThreatBig, s);
            return true;
        }

        public static bool NetFishers(Map map, bool pirate)
        {
            Faction f = pirate ? Pirates() : Find.FactionManager.AllFactionsListForReading.Where(x => !x.IsPlayer && !x.defeated && !x.Hidden && x.def.humanlikeFaction && !x.HostileTo(Faction.OfPlayer)).RandomElementWithFallback();
            if (f == null) return false;
            int n = Rand.RangeInclusive(1, 3), made = 0;
            Pawn first = null;
            for (int i = 0; i < n; i++)
            {
                Pawn s = PirateShip(map, "NetFisher", f, Rand.RangeInclusive(2, 4), ShipRole.NetFisher, first == null ? (IntVec3?)null : first.Position, "Keel", "Roundnose", "Pontoon");
                if (s == null) continue;
                if (first == null) first = s;
                made++;
            }
            if (made > 0) Messages.Message((pirate ? "Pirate trawlers" : "Trawlers") + " of " + f.Name + " are dragging their nets through your waters.", first, pirate ? MessageTypeDefOf.ThreatSmall : MessageTypeDefOf.NeutralEvent, false);
            return made > 0;
        }

        public static bool PirateRodFishers(Map map)
        {
            Faction f = Pirates();
            if (f == null) return false;
            Pawn s = PirateShip(map, "Fisher", f, Rand.RangeInclusive(2, 4), ShipRole.Fisher, null, "Keel", "Roundnose");
            if (s == null) return false;
            Messages.Message("A pirate fishing boat of " + f.Name + " is in your waters.", s, MessageTypeDefOf.ThreatSmall, false);
            return true;
        }

        // A fire ship: one pirate at the helm, the hold stacked with shells and fuel; it rams ship after ship (ShipPhysics.cs).
        public static bool Kamikaze(Map map)
        {
            Faction f = Pirates();
            if (f == null) return false;
            Pawn s = PirateShip(map, "Pirate", f, 1, ShipRole.Kamikaze, null, "Keel", "Roundnose", "Raft");
            if (s == null) return false;
            Map deck = Decks.DeckOf(s);
            if (deck != null)
            {
                string[] cargo = { "Shell_HighExplosive", "Shell_HighExplosive", "Shell_Incendiary", "Chemfuel", "Shell_HighExplosive" };
                for (int i = 0; i < cargo.Length; i++)
                {
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(cargo[i]);
                    if (d == null) continue;
                    IntVec3 c;
                    if (!CellFinder.TryFindRandomCellNear(Decks.Mid(deck), deck, 6, x => Decks.On(deck, x) && x.Standable(deck) && x.GetFirstItem(deck) == null && x.GetFirstPawn(deck) == null, out c)) continue;
                    Thing t = ThingMaker.MakeThing(d);
                    t.stackCount = Mathf.Min(d.stackLimit, d == ThingDefOf.Chemfuel ? 75 : Rand.RangeInclusive(4, 8));
                    GenPlace.TryPlaceThing(t, c, deck, ThingPlaceMode.Near);
                }
            }
            Find.LetterStack.ReceiveLetter("Fire ship", "A pirate fire ship of " + f.Name + " is coming in fast: one pirate at the helm and a hold full of explosives. It will ram the first ship it can reach - sink it or stop its helmsman before it gets close.", LetterDefOf.ThreatBig, s);
            return true;
        }

        // ---------------------------------------------------------------- dev menu
        [DebugAction("Open Seas: ships", "Kamikaze fire ship", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevKamikaze() { Dev(Kamikaze(M), "a fire ship (needs a hostile faction)"); }
        static Map M { get { return Find.CurrentMap; } }
        static void Dev(bool ok, string what) { if (!ok) Messages.Message("Could not summon " + what + " here.", MessageTypeDefOf.RejectInput, false); }
        [DebugAction("Open Seas: ships", "Pirate fleet", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevFleet() { Dev(PirateFleet(M), "a pirate fleet (needs a hostile faction)"); }
        [DebugAction("Open Seas: ships", "Pirate wanderers", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevPirateWanderers() { Dev(PirateWanderers(M), "pirate wanderers"); }
        [DebugAction("Open Seas: ships", "Shore raiders", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevShoreRaid() { Dev(ShoreRaid(M), "shore raiders (needs a reachable shore)"); }
        [DebugAction("Open Seas: ships", "Net fishers (civil)", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevNetCivil() { Dev(NetFishers(M, false), "net fishers"); }
        [DebugAction("Open Seas: ships", "Net fishers (pirate)", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevNetPirate() { Dev(NetFishers(M, true), "pirate net fishers"); }
        [DebugAction("Open Seas: ships", "Rod fishers (pirate)", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevRodPirate() { Dev(PirateRodFishers(M), "pirate rod fishers"); }
        // the same as "Fishing fleet" under its other name: civil boats that lie to and fish with rods
        [DebugAction("Open Seas: ships", "Rod fishers (civil)", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevRodCivil() { Dev(ShipEncounters.Fishing(M), "civil rod fishers (needs a friendly faction)"); }
    }

    public class IncidentWorker_ShipKamikaze : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipWork.Kamikaze(m); } }
    public class IncidentWorker_ShipPirateFleet : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipWork.PirateFleet(m); } }
    public class IncidentWorker_ShipPirateWanderers : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipWork.PirateWanderers(m); } }
    public class IncidentWorker_ShipShoreRaid : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipWork.ShoreRaid(m); } }
    public class IncidentWorker_ShipNetFishers : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipWork.NetFishers(m, false); } }
    public class IncidentWorker_ShipPirateNetFishers : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipWork.NetFishers(m, true); } }
    public class IncidentWorker_ShipPirateRodFishers : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipWork.PirateRodFishers(m); } }
}
