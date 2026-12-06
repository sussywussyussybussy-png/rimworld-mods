// A "Dismount" button on the helm (and any other seat fitted on a deck: oars, guns): whoever sits there gets up and
// stands on the deck beside it. Vehicle Map Framework's seats hold their pawn in a Vehicle Framework role handler on
// the ship; the pawn is let out through the ship's own DisembarkPawn, which Vehicle Map Framework places on the deck.
// The same way, a hostile ship's crew at its helm or oars get up to fight when an enemy comes within 3 tiles (Defend);
// on an Ocean Overhaul ship, crewed in roles inside its hull, they all come out when an enemy is on its deck.
// C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace OpenSeas
{
    public static class SeatDismount
    {
        static Type seatT;
        static MethodInfo disembarkM;
        static readonly Dictionary<Type, Func<object, object>> handlerOf = new Dictionary<Type, Func<object, object>>();
        static FieldInfo ownerF;

        public static void Patch(Harmony h, List<string> notes)
        {
            seatT = AccessTools.TypeByName("VehicleMapFramework.CompVehicleSeat");
            Type veh = AccessTools.TypeByName("Vehicles.VehiclePawn");
            Type building = AccessTools.TypeByName("VehicleMapFramework.Building_AttackTargetByComps");
            disembarkM = veh == null ? null : AccessTools.Method(veh, "DisembarkPawn", new[] { typeof(Pawn) });
            if (seatT == null || disembarkM == null || building == null) { notes.Add("seat dismount: framework not found"); return; }
            // the helm's class has no GetGizmos of its own: patch the class that declares it (Building), seats only
            MethodInfo gizmos = AccessTools.Method(building, "GetGizmos");
            if (gizmos != null && gizmos.DeclaringType != building) gizmos = AccessTools.DeclaredMethod(gizmos.DeclaringType, "GetGizmos");
            if (gizmos == null) { notes.Add("seat dismount: no gizmos to add to"); return; }
            h.Patch(gizmos, null, new HarmonyMethod(typeof(SeatDismount), "Gizmos_Post"));
            notes.Add("helm and other seats: Dismount button");
        }

        static void Gizmos_Post(Thing __instance, ref IEnumerable<Gizmo> __result)
        {
            try
            {
                ThingWithComps t = __instance as ThingWithComps;
                if (t == null || !t.Spawned) return;
                ThingComp seat = null;
                foreach (ThingComp c in t.AllComps) if (seatT.IsInstanceOfType(c)) { seat = c; break; }
                if (seat == null) return;
                Pawn ship = Decks.ShipOf(t.Map);
                if (ship == null) return;
                List<Pawn> sitting = Seated(seat, ship);
                if (sitting == null) return;                                   // could not tell who sits there
                bool mine = ship.Faction == Faction.OfPlayer || sitting.Exists(p => p.Faction == Faction.OfPlayer);
                if (!mine) return;
                List<Gizmo> list = new List<Gizmo>(__result);
                Command_Action cmd = new Command_Action
                {
                    defaultLabel = "Dismount",
                    defaultDesc = "Whoever is at the " + t.LabelShort + " gets up and stands on the deck beside it.",
                    icon = ContentFinder<Texture2D>.Get("UI/Commands/DismountVehicle", false) ?? TexCommand.ClearPrioritizedWork,
                    action = delegate
                    {
                        foreach (Pawn p in Seated(seat, ship) ?? new List<Pawn>())
                        {
                            try { disembarkM.Invoke(ship, new object[] { p }); }
                            catch (Exception e) { Log.Warning("[Open Seas] dismounting " + p.LabelShort + ": " + (e.InnerException ?? e).Message); }
                        }
                    }
                };
                if (sitting.Count == 0) cmd.Disable("No one is at the " + t.LabelShort + ".");
                list.Add(cmd);
                __result = list;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] seat dismount: " + e.Message, 0x5EA7D15); }
        }

        // ------------------------------------------------------------------ the crew of a hostile ship stand up to fight
        // Every 30 ticks (from PirateShips): on each ship hostile to the colony, anyone at a helm or an oar with an enemy
        // of the ship's within 3 tiles of their seat gets up and goes for the nearest one. They join the crew's lord on
        // that deck (or a new one that holds the deck). Once nobody is left aboard who is not the ship's, the ship's own
        // re-crewing (ShipSpawner.EnsureCaptain) puts someone back at the helm.
        const float StandUpRange = 3f;

        public static void Defend(Pawn ship)
        {
            if (seatT == null || disembarkM == null || ship == null || !ship.Spawned || ship.Faction == null) return;
            Map deck = Decks.DeckOf(ship);
            if (deck == null) return;
            var foes = new List<Pawn>();
            foreach (Pawn p in deck.mapPawns.AllPawnsSpawned)
                if (p != null && !p.Dead && !p.Downed && !Mover.IsVehicle(p) && p.HostileTo(ship.Faction)) foes.Add(p);
            if (foes.Count == 0) return;
            if (OceanOverhaulShips.IsOV(ship)) { StandUpFromRoles(ship, deck, foes); return; }
            foreach (Thing b in deck.listerThings.ThingsInGroup(ThingRequestGroup.BuildingArtificial).ToList())
            {
                if (b == null || !b.Spawned || b.def == null) continue;
                string n = b.def.defName;
                if (n.IndexOf("Helm", StringComparison.OrdinalIgnoreCase) < 0 && n.IndexOf("Oar", StringComparison.OrdinalIgnoreCase) < 0) continue;
                ThingWithComps tw = b as ThingWithComps;
                if (tw == null) continue;
                ThingComp seat = null;
                foreach (ThingComp c in tw.AllComps) if (seatT.IsInstanceOfType(c)) { seat = c; break; }
                if (seat == null) continue;
                float reach = StandUpRange + Mathf.Max(b.def.size.x, b.def.size.z) * 0.5f;
                Pawn near = null; float nd = reach * reach;
                foreach (Pawn f in foes)
                {
                    float d = (f.Position - b.Position).LengthHorizontalSquared;
                    if (d <= nd) { nd = d; near = f; }
                }
                if (near == null) continue;
                List<Pawn> sitting = Seated(seat, ship);
                if (sitting == null || sitting.Count == 0) continue;
                foreach (Pawn p in sitting)
                {
                    if (p == null || p.Dead || p.Faction != ship.Faction) continue;
                    try
                    {
                        disembarkM.Invoke(ship, new object[] { p });
                        if (!p.Spawned || p.Map != deck) continue;
                        Fight(p, deck, foes);
                        Log.Message("[Open Seas] " + p.LabelShort + " got up from the " + b.LabelShort + " of " + ship.LabelShort + " to fight " + near.LabelShort + ".");
                    }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] standing up to fight: " + (e.InnerException ?? e).Message, 0x5EA7D16); }
                }
            }
        }

        // A ship crewed in roles inside its hull (Ocean Overhaul's: helm, sail crew, passengers), with no seat on its deck:
        // with an enemy on its deck, its own people in those roles all come out onto the deck to fight.
        static void StandUpFromRoles(Pawn ship, Map deck, List<Pawn> foes)
        {
            if (handlersF == null || !handlersF.DeclaringType.IsAssignableFrom(ship.GetType())) handlersF = AccessTools.Field(ship.GetType(), "handlers");
            System.Collections.IEnumerable list = handlersF == null ? null : handlersF.GetValue(ship) as System.Collections.IEnumerable;
            if (list == null) return;
            var crew = new List<Pawn>();
            foreach (object h in list)
            {
                if (h == null) continue;
                FieldInfo of = AccessTools.Field(h.GetType(), "thingOwner");
                ThingOwner owner = of == null ? null : of.GetValue(h) as ThingOwner;
                if (owner == null) continue;
                for (int i = 0; i < owner.Count; i++)
                {
                    Pawn p = owner[i] as Pawn;
                    if (p != null && !p.Dead && p.Faction == ship.Faction && p.RaceProps != null && p.RaceProps.Humanlike && !SlaveShips.Chattel(p)) crew.Add(p);
                }
            }
            foreach (Pawn p in crew)
            {
                try
                {
                    disembarkM.Invoke(ship, new object[] { p });
                    if (!p.Spawned || p.Map != deck) continue;
                    Fight(p, deck, foes);
                    Log.Message("[Open Seas] " + p.LabelShort + " came out of " + ship.LabelShort + " to fight the boarders on its deck.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] coming out to fight: " + (e.InnerException ?? e).Message, 0x5EA7D17); }
            }
        }

        // Into the fight: with the crew's lord on this deck if there is one, and straight at the nearest enemy.
        internal static void Fight(Pawn p, Map deck, List<Pawn> foes)
        {
            if (SlaveShips.Chattel(p)) return;                       // a slave ship's captives are not sent to fight
            try
            {
                Lord lord = null;
                foreach (Lord l in deck.lordManager.lords) if (l.faction == p.Faction) { lord = l; break; }
                if (p.GetLord() == null)
                {
                    if (lord != null) lord.AddPawn(p);
                    else LordMaker.MakeNewLord(p.Faction, new LordJob_DefendPoint(p.Position, 8f, null, false, false), deck, new List<Pawn> { p });
                }
            }
            catch { }
            Pawn target = null; float bd = float.MaxValue;
            foreach (Pawn f in foes)
            {
                if (f.Dead || f.Downed || !f.Spawned || f.Map != deck) continue;
                float d = (f.Position - p.Position).LengthHorizontalSquared;
                if (d < bd) { bd = d; target = f; }
            }
            if (target == null) return;
            try
            {
                bool ranged = p.equipment != null && p.equipment.Primary != null && p.equipment.Primary.def.IsRangedWeapon;
                Job j = JobMaker.MakeJob(ranged ? JobDefOf.AttackStatic : JobDefOf.AttackMelee, target);
                j.expiryInterval = 600;
                j.checkOverrideOnExpire = true;
                p.jobs.StartJob(j, JobCondition.InterruptForced);
            }
            catch { }
        }

        // The pawns in this seat: its role handler's thing owner. Null when the seat's handler cannot be found.
        static readonly HashSet<Type> toldNoHandler = new HashSet<Type>();
        static List<Pawn> Seated(ThingComp seat, Pawn ship)
        {
            object handler = HandlerOf(seat) ?? HandlerOnShip(seat, ship);
            if (handler == null) return null;
            if (ownerF == null || !ownerF.DeclaringType.IsInstanceOfType(handler)) ownerF = AccessTools.Field(handler.GetType(), "thingOwner");
            if (ownerF == null) return null;
            ThingOwner owner = ownerF.GetValue(handler) as ThingOwner;
            if (owner == null) return null;
            List<Pawn> list = new List<Pawn>();
            for (int i = 0; i < owner.Count; i++) { Pawn p = owner[i] as Pawn; if (p != null) list.Add(p); }
            return list;
        }

        static object HandlerOf(ThingComp seat)
        {
            Type t = seat.GetType();
            Func<object, object> get;
            if (!handlerOf.TryGetValue(t, out get))
            {
                get = null;
                Type handlerT = AccessTools.TypeByName("Vehicles.VehicleRoleHandler");
                // a field or property on the seat that holds its role handler
                foreach (FieldInfo f in AccessTools.GetDeclaredFields(t))
                    if (handlerT != null && handlerT.IsAssignableFrom(f.FieldType)) { FieldInfo ff = f; get = o => ff.GetValue(o); break; }
                if (get == null)
                    for (Type b = t; b != null && get == null; b = b.BaseType)
                        foreach (PropertyInfo p in b.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                            if (handlerT != null && handlerT.IsAssignableFrom(p.PropertyType) && p.GetIndexParameters().Length == 0) { PropertyInfo pp = p; get = o => pp.GetValue(o, null); break; }
                if (get == null)
                    for (Type b = t.BaseType; b != null && get == null; b = b.BaseType)
                        foreach (FieldInfo f in AccessTools.GetDeclaredFields(b))
                            if (handlerT != null && handlerT.IsAssignableFrom(f.FieldType)) { FieldInfo ff = f; get = o => ff.GetValue(o); break; }
                handlerOf[t] = get;
            }
            return get == null ? null : get(seat);
        }

        // The seat keeps no handler of its own: the ship holds them. The one for this seat points back at it (the
        // building or the seat), or failing that is the only one whose role key is one of this seat's roles.
        static FieldInfo handlersF, roleF, keyF;
        static object HandlerOnShip(ThingComp seat, Pawn ship)
        {
            if (ship == null) return null;
            if (handlersF == null) handlersF = AccessTools.Field(ship.GetType(), "handlers");
            System.Collections.IEnumerable list = handlersF == null ? null : handlersF.GetValue(ship) as System.Collections.IEnumerable;
            if (list == null) return null;
            Thing building = seat.parent;
            List<object> all = new List<object>();
            foreach (object h in list) if (h != null) all.Add(h);
            // pointing back at this seat
            foreach (object h in all)
                for (Type b = h.GetType(); b != null && b != typeof(object); b = b.BaseType)
                    foreach (FieldInfo f in AccessTools.GetDeclaredFields(b))
                    {
                        if (f.IsStatic || f.FieldType.IsValueType) continue;
                        object v;
                        try { v = f.GetValue(h); } catch { continue; }
                        if (v != null && (v == (object)building || v == (object)seat)) return h;
                    }
            // by role key
            HashSet<string> keys = SeatKeys(seat);
            object only = null; int n = 0;
            foreach (object h in all)
            {
                string k = KeyOf(h);
                if (k == null) continue;
                foreach (string want in keys) if (k == want || k.StartsWith(want, StringComparison.Ordinal)) { only = h; n++; break; }
            }
            if (n == 1) return only;
            if (toldNoHandler.Add(seat.GetType()))
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder("[Open Seas] seat dismount: could not tell which of " + ship.LabelShort + "'s " + all.Count + " role handlers is " + building.LabelShort + "'s (its keys: " + string.Join(", ", keys.ToArray()) + "; " + n + " matched).");
                foreach (object h in all)
                {
                    sb.Append("\n  " + h.GetType().Name + " key " + (KeyOf(h) ?? "?") + ":");
                    for (Type b = h.GetType(); b != null && b != typeof(object); b = b.BaseType)
                        foreach (FieldInfo f in AccessTools.GetDeclaredFields(b))
                            if (!f.IsStatic) { object v = null; try { v = f.GetValue(h); } catch { } sb.Append(" " + f.Name + "=" + (v == null ? "null" : v.GetType().Name)); }
                }
                Log.Warning(sb.ToString());
            }
            return null;
        }

        static string KeyOf(object handler)
        {
            try
            {
                if (roleF == null || !roleF.DeclaringType.IsInstanceOfType(handler)) roleF = AccessTools.Field(handler.GetType(), "role");
                object role = roleF == null ? null : roleF.GetValue(handler);
                if (role == null) return null;
                if (keyF == null || !keyF.DeclaringType.IsInstanceOfType(role)) keyF = AccessTools.Field(role.GetType(), "key");
                return keyF == null ? null : keyF.GetValue(role) as string;
            }
            catch { return null; }
        }

        // the role keys this seat's building gives (from its comp properties: upgrades -> roles -> key)
        static HashSet<string> SeatKeys(ThingComp seat)
        {
            HashSet<string> keys = new HashSet<string>();
            try
            {
                object props = seat.props;
                FieldInfo upF = props == null ? null : AccessTools.Field(props.GetType(), "upgrades");
                System.Collections.IEnumerable ups = upF == null ? null : upF.GetValue(props) as System.Collections.IEnumerable;
                if (ups == null) return keys;
                foreach (object u in ups)
                {
                    FieldInfo rolesF = u == null ? null : AccessTools.Field(u.GetType(), "roles");
                    System.Collections.IEnumerable roles = rolesF == null ? null : rolesF.GetValue(u) as System.Collections.IEnumerable;
                    if (roles == null) continue;
                    foreach (object r in roles)
                    {
                        FieldInfo kf = r == null ? null : AccessTools.Field(r.GetType(), "key");
                        string k = kf == null ? null : kf.GetValue(r) as string;
                        if (!string.IsNullOrEmpty(k)) keys.Add(k);
                    }
                }
            }
            catch { }
            return keys;
        }
    }
}
