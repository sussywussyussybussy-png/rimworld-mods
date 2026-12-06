// Ocean Overhaul - Vehicles (pigeaca.oceanoverhaul.vehicles): its submarines, steel warships (cruiser, escort carrier,
// heavy cruiser) and sailing ships (cog, carrack, longship).
// They are Vehicle Framework vehicles, and its ships are Vehicle Map Framework ships with a deck, as Map Vehicles'
// hulls are, so Open Seas takes them as it is: swells and tsunamis push them, they throw a wake, their decks are decks
// (boarding, aiming and fighting from them, Perspective Shift on them), monsters hunt them. What differs:
//  - they are crewed in roles inside the hull (helm, sail crew), not at a helm or oars built on the deck: they are
//    never fitted with Map Vehicles' helm, oars or sail rig (ShipSpawner.EnsurePropulsion), and their crew get up
//    from those roles to fight boarders (SeatDismount.Defend);
//  - they turn their drawn hull smoothly by themselves (CompOV_SmoothTurn): Open Seas' steady heading leaves them be;
//  - its sea battles (the open-sea map, OV_OpenSea) are steered by its own duty: Open Seas' pirate-ship orders and
//    grappling leave the ships in them alone.
// Its ships also sail in Open Seas' own encounters (ShipSpawner.SpawnShip): about two in five of the ships that come
// (traders, smugglers, slavers, convoys and their escorts, wanderers, passers, pirates, sea raiders) come in one of its
// hulls fitting the faction and the errand - longships for tribes, cogs and carracks for traders, cruisers for
// industrial navies, its raider hulls for pirates. Never ghost ships, royal processions, refugees, fishers or rafts.
// Their decks are laid out by presets of ours made for each of its hulls (ShipsOV\Defs\ShipPresetsOV.xml, written by
// Design\ShipPresetGen.cs): a merchant's cargo and stores, a noble's furniture, a pirate's barricades and loot, a navy's
// sandbags and shells - in the encounter's style, around its own gun pads, sails, oars and plating.
// They come fuelled and armed its way (its sea-battle loading), pirates crewed by its own sea raiders, and Open Seas'
// ship minds run them as any other ship. A hostile armed one meeting a colony ship on the water is steered by its own
// sea-battle captain (Steers); otherwise by Open Seas' pirate orders, which also take it back to close and board.
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace OpenSeas
{
    public static class OceanOverhaulShips
    {
        public const string PackageId = "pigeaca.oceanoverhaul.vehicles";
        public const string SeaBattleMap = "OV_OpenSea";

        static readonly Dictionary<ThingDef, bool> ovDefs = new Dictionary<ThingDef, bool>();
        static readonly Dictionary<ThingDef, bool> smoothDefs = new Dictionary<ThingDef, bool>();

        // One of its vehicles (its own defs, or one patched from them, such as its sea-battle raiders).
        public static bool IsOV(Thing t)
        {
            if (t == null || t.def == null) return false;
            bool r;
            if (ovDefs.TryGetValue(t.def, out r)) return r;
            r = false;
            try
            {
                ModContentPack mod = t.def.modContentPack;
                if (mod != null && mod.PackageId != null && mod.PackageId.StartsWith(PackageId, StringComparison.OrdinalIgnoreCase)) r = true;
                if (!r && t.def.comps != null)
                    foreach (CompProperties cp in t.def.comps)
                        if (cp != null && cp.compClass != null && cp.compClass.Namespace == "OceanOverhaulVehicles") { r = true; break; }
            }
            catch { }
            ovDefs[t.def] = r;
            return r;
        }

        // It draws its own heading: the hull turns smoothly toward where it is going (its CompOV_SmoothTurn).
        public static bool SteersOwnHeading(Thing t)
        {
            if (t == null || t.def == null) return false;
            bool r;
            if (smoothDefs.TryGetValue(t.def, out r)) return r;
            r = false;
            try
            {
                if (t.def.comps != null)
                    foreach (CompProperties cp in t.def.comps)
                        if (cp != null && cp.compClass != null && cp.compClass.Name == "CompOV_SmoothTurn") { r = true; break; }
            }
            catch { }
            smoothDefs[t.def] = r;
            return r;
        }

        // Its smooth turn writes the hull's drawn angle (the transform's rotation) itself, and takes any change made to
        // it by anyone else as that one's lasting share, adding its own angle on top: written - applied is that share.
        // Open Seas used to rock these hulls through the same angle, which it took as a share again and again - the
        // hull spun, then sailed on sideways with what was left. Nothing else turns its hulls, so any share there is that
        // leftover: it is cleared (the angle put back to its own, and its record of what it wrote with it).
        static FieldInfo appliedF, writtenF;
        static bool turnFieldsTried;
        static PropertyInfo shownP;
        static bool shownTried;

        static ThingComp TurnComp(Pawn ship)
        {
            List<ThingComp> comps = ship.AllComps;
            for (int i = 0; i < comps.Count; i++) if (comps[i] != null && comps[i].GetType().Name == "CompOV_SmoothTurn") return comps[i];
            return null;
        }

        // The angle its smooth turn shows the hull at (degrees, 0 north, clockwise), when it turns this hull.
        public static bool ShownHeading(Pawn ship, out float angle)
        {
            angle = 0f;
            if (ship == null || !SteersOwnHeading(ship)) return false;
            try
            {
                ThingComp comp = TurnComp(ship);
                if (comp == null) return false;
                if (!shownTried) { shownTried = true; shownP = AccessTools.Property(comp.GetType(), "Shown"); if (shownP != null && shownP.PropertyType != typeof(float)) shownP = null; }
                if (shownP == null) return false;
                angle = (float)shownP.GetValue(comp, null);
                return !float.IsNaN(angle);
            }
            catch { return false; }
        }
        public static void ClearForeignTurn(Pawn ship, object transform, FieldInfo rotF)
        {
            if (ship == null || transform == null || rotF == null || !SteersOwnHeading(ship)) return;
            try
            {
                ThingComp comp = null;
                List<ThingComp> comps = ship.AllComps;
                for (int i = 0; i < comps.Count; i++) if (comps[i] != null && comps[i].GetType().Name == "CompOV_SmoothTurn") { comp = comps[i]; break; }
                if (comp == null) return;
                if (!turnFieldsTried)
                {
                    turnFieldsTried = true;
                    appliedF = AccessTools.Field(comp.GetType(), "applied");
                    writtenF = AccessTools.Field(comp.GetType(), "written");
                    if (appliedF == null || writtenF == null || appliedF.FieldType != typeof(float) || writtenF.FieldType != typeof(float))
                    { appliedF = null; writtenF = null; Log.Warning("[Open Seas] Ocean Overhaul's smooth turn has changed; can't clear a stuck hull angle."); }
                }
                if (appliedF == null) return;
                float applied = (float)appliedF.GetValue(comp), written = (float)writtenF.GetValue(comp);
                float cur = (float)rotF.GetValue(transform);
                if (Math.Abs(Wrap(cur - written)) > 0.01f) return;               // it has not written since the last change: it will
                if (Math.Abs(Wrap(written - applied)) < 0.05f) return;            // nothing left over
                rotF.SetValue(transform, applied);
                writtenF.SetValue(comp, applied);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] clearing an Ocean Overhaul hull's angle: " + e.Message, 0x5A1B2C11); }
        }

        static float Wrap(float a)
        {
            a %= 360f;
            if (a <= -180f) a += 360f; else if (a > 180f) a -= 360f;
            return a;
        }

        // ------------------------------------------------------------------ its ships in our encounters
        // How often an encounter that could come in one of its ships does.
        public const float Share = 0.4f;
        static bool? active;
        public static bool Active
        {
            get { if (!active.HasValue) active = ModsConfig.IsActive(PackageId) && DefDatabase<ThingDef>.GetNamedSilentFail("OV_Cog") != null; return active.Value; }
        }

        // A deck layout of ours for this hull of its, in the encounter's style (that of the preset the encounter picked
        // for a raft-mod hull); a pirate's or a merchant's if there is none made for that style.
        public static PrefabDef PresetFor(ThingDef hull, PrefabDef encounterPreset, Faction f)
        {
            if (hull == null || !hull.defName.StartsWith("OV_")) return null;
            string token = "OV" + hull.defName.Substring(3).Replace("Raider", "");      // OV_RaiderCog -> OVCog
            string style = StyleOf(encounterPreset);
            PrefabDef p = style.Length > 0 ? ShipSpawner.Preset(token, style) : null;
            if (p == null) p = ShipSpawner.Preset(token, f != null && f.HostileTo(Faction.OfPlayer) ? "Pirate" : "Merchant");
            if (p == null) p = ShipSpawner.Preset(token, "Military", "Escort", "Wanderer");
            return p;
        }

        // The style a deck layout of ours was made for ("OS_Ship_<hull>_<style>_<n>"), or "".
        static string StyleOf(PrefabDef preset)
        {
            if (preset == null) return "";
            string[] parts = preset.defName.Split('_');
            return parts.Length >= 4 ? parts[3] : "";
        }

        // Its hulls that suit this encounter, best first.
        static List<string> HullsFor(string style, Faction f)
        {
            var list = new List<string>();
            TechLevel tech = f == null ? TechLevel.Medieval : f.def.techLevel;
            bool tribal = tech <= TechLevel.Neolithic, steel = tech >= TechLevel.Industrial;
            bool hostile = f != null && !f.IsPlayer && f.HostileTo(Faction.OfPlayer);
            if (style.StartsWith("Ghost") || style.StartsWith("Royal") || style.StartsWith("Refugee") || style.StartsWith("Fisher")) return list;
            if (hostile || style.StartsWith("Pirate") || style.StartsWith("Raid"))
            {
                if (tribal) list.Add("OV_RaiderLongship");
                else if (steel) { list.Add("OV_RaiderCarrack"); list.Add("OV_RaiderCog"); if (Rand.Chance(0.35f)) list.Insert(0, "OV_RaiderCruiser"); }
                else { list.Add("OV_RaiderCarrack"); list.Add("OV_RaiderCog"); list.Add("OV_RaiderLongship"); }
            }
            else if (style.StartsWith("Escort") || style.StartsWith("Military"))
            {
                if (steel) { list.Add("OV_Cruiser"); if (f != null && f.def.defName == "Empire" && Rand.Chance(0.3f)) list.Insert(0, "OV_HeavyCruiser"); if (Rand.Chance(0.2f)) list.Insert(0, "OV_EscortCarrier"); }
                else list.Add(tribal ? "OV_Longship" : "OV_Carrack");
            }
            else if (style.StartsWith("Merchant") || style.StartsWith("Smuggler") || style.StartsWith("Slav"))
            {
                if (tribal) { list.Add("OV_Longship"); list.Add("OV_Cog"); }
                else { list.Add("OV_Carrack"); list.Add("OV_Cog"); }
            }
            else { list.Add(tribal ? "OV_Longship" : "OV_Cog"); list.Add("OV_Longship"); }
            // the first is picked most often, the others sometimes
            if (list.Count > 1 && Rand.Chance(0.4f)) { string first = list[0]; list.RemoveAt(0); list.Insert(Rand.Range(0, list.Count + 1), first); }
            return list;
        }

        // One of its ships in place of our hull for this encounter, now and then, if one fits there. `at` is moved in from
        // the edge as far as its longer hull needs; null when it is to be our own hull after all.
        public static ThingDef PickHull(Map map, string hull, PrefabDef preset, Faction f, IntVec3 at, Rot4 rot, out IntVec3 where)
        {
            where = at;
            try
            {
                if (!Active || hull == "Raft" || map == null || !Rand.Chance(Share)) return null;
                foreach (string n in HullsFor(StyleOf(preset), f))
                {
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(n);
                    if (d == null) continue;
                    IntVec3 c;
                    if (Fits(map, d, at, rot, out c)) { where = c; return d; }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] picking an Ocean Overhaul ship: " + e.Message, 0x0E5A1101); }
            return null;
        }

        // Room on open sea for the whole hull, stepping in along its heading from where our hull would have been.
        static bool Fits(Map map, ThingDef d, IntVec3 at, Rot4 rot, out IntVec3 where)
        {
            where = at;
            IntVec3 step = rot.FacingCell;
            for (int k = 0; k < 30; k++)
            {
                IntVec3 c = at + step * k;
                if (!c.InBounds(map)) return false;
                CellRect r = GenAdj.OccupiedRect(c, rot, d.size).ExpandedBy(1);
                if (!r.InBounds(map)) continue;
                bool ok = true;
                foreach (IntVec3 x in r) if (!Sea.IsSeaWater(x, map) || !ShipSpawner.InSea(map, x)) { ok = false; break; }
                if (!ok) continue;
                if (!ShipSpawner.ClearOfShips(map, c, Math.Max(d.size.x, d.size.z))) continue;
                where = c;
                return true;
            }
            return false;
        }

        // Its ships are bigger than ours: a few more hands, so some are left on deck once the helm and sails are taken.
        public static int ExtraHands(Pawn ship)
        {
            int len = Math.Max(ship.def.size.x, ship.def.size.z);
            return len >= 30 ? 4 : len >= 20 ? 3 : 1;
        }

        // Fuel to the brim (the steel ships burn it; the sailing ships need none).
        public static void FitOut(Pawn ship, Faction f)
        {
            try
            {
                foreach (ThingComp c in ((ThingWithComps)ship).AllComps)
                {
                    if (c == null || c.GetType().Name != "CompFueledTravel") continue;
                    System.Reflection.PropertyInfo cap = HarmonyLib.AccessTools.Property(c.GetType(), "FuelCapacity");
                    System.Reflection.PropertyInfo fuel = HarmonyLib.AccessTools.Property(c.GetType(), "Fuel");
                    System.Reflection.MethodInfo refuel = HarmonyLib.AccessTools.Method(c.GetType(), "Refuel", new[] { typeof(float) });
                    if (cap == null || refuel == null) continue;
                    float want = Convert.ToSingle(cap.GetValue(c, null)) - (fuel == null ? 0f : Convert.ToSingle(fuel.GetValue(c, null)));
                    if (want > 0f) refuel.Invoke(c, new object[] { want });
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] fuelling an Ocean Overhaul ship: " + e.Message, 0x0E5A1102); }
        }

        // In one of its own sea battles: on its open-sea map (it runs the whole fight there).
        public static bool InSeaBattle(Pawn ship)
        {
            if (ship == null || !ship.Spawned) return false;
            try
            {
                Map m = ship.Map;
                return m != null && m.generatorDef != null && m.generatorDef.defName == SeaBattleMap;
            }
            catch { return false; }
        }

        // ------------------------------------------------------------------ its sea-battle captains on our seas
        // Its code (Ocean Overhaul's Reefkin part) is its own, reached here by name: if any of it is missing, its ships in
        // our encounters still come, unarmed by it and steered by Open Seas alone.
        static bool resolved;
        static Type duelLordT;
        static MethodInfo armTurretsM, armCannonsM, keepMannedM, setDraftedM, crewKindM;
        static void Resolve()
        {
            if (resolved) return;
            resolved = true;
            try
            {
                duelLordT = AccessTools.TypeByName("OceanOverhaulVehicles.LordJob_OV_SeaDuelShip");
                Type bridge = AccessTools.TypeByName("OceanOverhaulVehicles.SeaDuelBridge");
                Type cannons = AccessTools.TypeByName("OceanOverhaulVehicles.SeaDuelCannons");
                Type enemy = AccessTools.TypeByName("OceanOverhaulVehicles.SeaDuelEnemy");
                if (bridge != null)
                {
                    armTurretsM = AccessTools.Method(bridge, "ArmTurrets", new[] { typeof(Pawn), typeof(int) });
                    setDraftedM = AccessTools.Method(bridge, "SetDrafted", new[] { typeof(Pawn), typeof(bool) });
                }
                if (cannons != null)
                {
                    armCannonsM = AccessTools.Method(cannons, "Arm", new[] { typeof(Pawn) });
                    keepMannedM = AccessTools.Method(cannons, "KeepManned", new[] { typeof(Map) });
                }
                if (enemy != null) crewKindM = AccessTools.Method(enemy, "CrewKind", new[] { typeof(ThingDef), typeof(float) });
                Log.Message("[Open Seas] Ocean Overhaul ships in Open Seas encounters: duel steering " + (DuelReady ? "borrowed" : "not found")
                    + ", guns " + (armTurretsM != null || armCannonsM != null ? "loaded its way" : "not found") + ", crews " + (crewKindM != null ? "its own" : "ours") + ".");
            }
            catch (Exception e) { Log.Warning("[Open Seas] Ocean Overhaul's sea-battle code: " + e.Message); }
        }

        public static bool DuelReady
        {
            get { Resolve(); return duelLordT != null && DefDatabase<DutyDef>.GetNamedSilentFail("OV_SeaDuelSteer") != null; }
        }

        static bool Steel(Pawn ship) { return ship.def.defName.IndexOf("Cruiser", StringComparison.Ordinal) >= 0 || ship.def.defName.IndexOf("Carrier", StringComparison.Ordinal) >= 0; }

        // Its guns loaded the way its sea battles load them: a steel ship's turrets and their shells; a raider cog's or
        // carrack's deck cannons on their pads, with cannonballs in the hold.
        public static void Arm(Pawn ship)
        {
            Resolve();
            try
            {
                if (Steel(ship)) { if (armTurretsM != null) armTurretsM.Invoke(null, new object[] { ship, 200 }); }
                else if (ship.def.defName.StartsWith("OV_Raider") && armCannonsM != null) armCannonsM.Invoke(null, new object[] { ship });
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] arming an Ocean Overhaul ship: " + (e.InnerException ?? e).Message, 0x0E5A1103); }
        }

        // Its own raider crews for its raider hulls (sea raiders of the hull's kind, by the threat), else none.
        public static PawnKindDef CrewKind(Pawn ship, Map map)
        {
            Resolve();
            if (crewKindM == null || !ship.def.defName.StartsWith("OV_Raider")) return null;
            try
            {
                float points = map == null ? 1000f : StorytellerUtility.DefaultThreatPointsNow(map);
                return crewKindM.Invoke(null, new object[] { ship.def, points }) as PawnKindDef;
            }
            catch { return null; }
        }

        static void Draft(Pawn ship, bool on)
        {
            try { if (setDraftedM != null) setDraftedM.Invoke(null, new object[] { ship, on }); } catch { }
        }

        // Its deck cannons kept manned on our seas (its sea battle does it only on its own map), every few seconds.
        static int lastManned;
        public static void KeepManned(Map map, int now)
        {
            if (keepMannedM == null || now - lastManned < 250) return;
            lastManned = now;
            try { keepMannedM.Invoke(null, new object[] { map }); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] manning Ocean Overhaul's deck cannons: " + (e.InnerException ?? e).Message, 0x0E5A1104); }
        }

        // Who steers a hostile ship of its, each half second (from PirateShips): true when its own sea-battle captain does.
        //  - Its captain fights ships: it takes over when one of the colony's ships is on the water, the nearest of the
        //    colony's vehicles to it (it goes for the nearest whatever it is - never sent after a truck on the shore), and
        //    not too far off. It holds its distance, circles, turns its broadside, and runs when its hull is shot to bits.
        //  - Open Seas steers otherwise: patrolling, scouting the coast, coming at the colony when it has no ship out.
        //  - An unarmed ship (a longship) is always Open Seas' (it closes and grapples); an armed one with grapplers aboard
        //    fights its captain's way for a while (about 40 s), then closes to board.
        class Duel { public int since = -1; }
        static readonly Dictionary<int, Duel> duels = new Dictionary<int, Duel>();

        public static bool Steers(Pawn ship, Map map, int now)
        {
            if (!DuelReady || !IsOV(ship)) return false;
            Duel d;
            if (!duels.TryGetValue(ship.thingIDNumber, out d)) { d = new Duel(); duels[ship.thingIDNumber] = d; }
            bool want = false;
            try
            {
                Pawn foe = NearestColonyVehicle(ship, map);
                bool afloat = foe != null && Sea.IsSeaWater(foe.Position, map) && !Decks.IsDeck(foe.Map);
                bool armed = Armed(ship);
                want = afloat && armed && (foe.Position - ship.Position).LengthHorizontal <= 80f && !Boarding.Involved(ship);
                if (want && d.since >= 0 && now - d.since > 2500 && Grapplers(ship) >= 2) want = false;    // time to board
                if (!want && d.since >= 0 && !afloat) d.since = -1;                                     // the fight is over: a fresh one next time
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Ocean Overhaul ship captain: " + e.Message, 0x0E5A1105); want = false; }
            Lord l = ship.GetLord();
            bool inDuel = l != null && duelLordT != null && duelLordT.IsInstanceOfType(l.LordJob);
            try
            {
                if (want && !inDuel)
                {
                    if (l != null) l.RemovePawn(ship);
                    PirateShips.ClearCourse(ship);
                    Lord mine = null;
                    foreach (Lord x in map.lordManager.lords) if (x.faction == ship.Faction && duelLordT.IsInstanceOfType(x.LordJob)) { mine = x; break; }
                    if (mine != null) mine.AddPawn(ship);
                    else LordMaker.MakeNewLord(ship.Faction, (LordJob)Activator.CreateInstance(duelLordT), map, new List<Pawn> { ship });
                    if (d.since < 0) d.since = now;
                    Log.Message("[Open Seas] " + ship.LabelShort + " (" + ship.Faction.Name + ") takes on the colony's ship its own way (Ocean Overhaul's sea-battle captain).");
                }
                else if (!want && inDuel)
                {
                    l.RemovePawn(ship);
                    Log.Message("[Open Seas] " + ship.LabelShort + " is back under Open Seas' pirate orders.");
                }
                if (want) Draft(ship, true);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] handing an Ocean Overhaul ship over: " + e.Message, 0x0E5A1106); return false; }
            return want;
        }

        static Pawn NearestColonyVehicle(Pawn ship, Map map)
        {
            Pawn best = null; float bd = float.MaxValue;
            foreach (Pawn p in map.mapPawns.SpawnedPawnsInFaction(Faction.OfPlayer))
            {
                if (p.Dead || !Mover.IsVehicle(p)) continue;
                float dd = (p.Position - ship.Position).LengthHorizontalSquared;
                if (dd < bd) { bd = dd; best = p; }
            }
            return best;
        }

        // Guns of its own: a steel ship's turrets, or a gun on the deck of its faction.
        static bool Armed(Pawn ship)
        {
            if (Steel(ship)) return true;
            Map deck = Decks.DeckOf(ship);
            if (deck == null) return false;
            foreach (Building b in deck.listerBuildings.allBuildingsNonColonist)
                if (b is Building_Turret && !b.Destroyed) return true;
            return false;
        }

        static int Grapplers(Pawn ship)
        {
            Map deck = Decks.DeckOf(ship);
            if (deck == null) return 0;
            int n = 0;
            foreach (Pawn p in deck.mapPawns.AllPawnsSpawned) if (p.Faction == ship.Faction && !p.Downed && !p.Dead && Boarding.Grappler(p)) n++;
            return n;
        }
    }
}
