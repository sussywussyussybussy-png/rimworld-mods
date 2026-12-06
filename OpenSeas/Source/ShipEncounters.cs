// The encounters that bring ships to the colony's sea, each also summonable from the dev menu ("Open Seas: ships").
//  - trade ship: comes in to the shore and sends its trader ashore (passes by if there is no shore);
//  - merchant convoy: a trade ship with one or two escorts;
//  - smugglers: a trade ship of contraband;
//  - slave traders: a trade ship whose trader deals in people - captives on its deck, for sale ashore, and it buys
//    prisoners (SlaveShips.cs);
//  - wanderers: one to three boats sailing about a little;
//  - passers and pilgrims: boats crossing the map;
//  - noble's yacht: a richly fitted boat taking its time;
//  - fishing fleet: two to four boats lying offshore a while;
//  - royal procession (Empire): a flagship with a noble and treasure, one to four escorts by the noble's rank;
//  - military passing: one to three pontoons with mortars (and an aircraft, if a mod has one) crossing the map;
//  - ghost ship: an abandoned ship drifting in, its cargo still aboard;
//  - refugees: a boat of castaways asking to join;
//  - pirate scouts: a hostile ship that patrols and attacks.
// Ships come as every faction (civil ships as those at peace with the colony), dressed for their faction: imperial,
// tribal or any other. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using LudeonTK;
using Verse.AI.Group;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class ShipEncounters
    {
        static bool Tribal(Faction f) { return f != null && f.def.techLevel <= TechLevel.Neolithic; }
        static bool Imperial(Faction f) { return f != null && f.def.defName == "Empire"; }

        static IEnumerable<Faction> Civil()
        {
            return Find.FactionManager.AllFactionsListForReading.Where(f => !f.IsPlayer && !f.defeated && !f.Hidden && f.def.humanlikeFaction && !f.HostileTo(Faction.OfPlayer));
        }

        internal static Faction Pick(Func<Faction, bool> ok = null)
        {
            var list = Civil().Where(f => ok == null || ok(f)).ToList();
            return list.Count == 0 ? null : list.RandomElement();
        }

        internal static List<PawnKindDef> Kinds(Faction f)
        {
            var list = new List<PawnKindDef>();
            if (f == null) return list;
            if (f.def.basicMemberKind != null) list.Add(f.def.basicMemberKind);
            if (f.def.pawnGroupMakers != null)
                foreach (PawnGroupMaker m in f.def.pawnGroupMakers)
                    if (m.kindDef == PawnGroupKindDefOf.Settlement || m.kindDef == PawnGroupKindDefOf.Trader)
                        foreach (PawnGenOption o in (m.guards ?? new List<PawnGenOption>()).Concat(m.carriers ?? new List<PawnGenOption>()).Concat(m.options ?? new List<PawnGenOption>()))
                            if (o.kind != null && o.kind.RaceProps.Humanlike && !list.Contains(o.kind)) list.Add(o.kind);
            return list;
        }

        static PawnKindDef TraderKind(Faction f)
        {
            if (f == null || f.def.pawnGroupMakers == null) return null;
            foreach (PawnGroupMaker m in f.def.pawnGroupMakers)
                if (m.kindDef == PawnGroupKindDefOf.Trader && m.traders != null && m.traders.Count > 0) return m.traders.RandomElement().kind;
            return null;
        }

        internal static string StyleFor(Faction f, string general)
        {
            if (general == "Merchant") return Imperial(f) ? "MerchantImperial" : Tribal(f) ? "MerchantTribal" : "Merchant";
            if (general == "Noble" && Tribal(f)) return "Wanderer";
            if (general == "Smuggler" && Tribal(f)) return "MerchantTribal";
            return general;
        }

        static string Hull(string style, params string[] prefer)
        {
            string[] all = ShipSpawner.HullsFor(style);
            var p = prefer.Where(x => Array.IndexOf(all, x) >= 0).ToList();
            if (p.Count > 0) return p.RandomElement();
            return all.Length == 0 ? null : all.RandomElement();
        }

        static Letter lastLetter;
        static void Tell(string label, string text, LetterDef def, Thing at)
        {
            Find.LetterStack.ReceiveLetter(label, text, def, at);
        }

        // One ship at a sea edge (near `near` if given), fitted out and crewed.
        static Pawn Ship(Map map, string style, Faction f, int crew, ShipRole role, IntVec3? near = null, PawnKindDef captain = null, params string[] hulls)
        {
            string hull = Hull(style, hulls);
            if (hull == null) return null;
            PrefabDef preset = ShipSpawner.Preset(hull, style);
            IntVec3 at;
            if (near.HasValue)
            {
                if (!ShipSpawner.SpotNear(map, near.Value, ShipSpawner.HullLength(hull), out at)) return null;
            }
            else if (!ShipSpawner.TryEdgeCell(map, out at)) return null;
            Pawn ship = ShipSpawner.SpawnShip(map, hull, preset, f, at, ShipSpawner.Inward(map, at), crew, Kinds(f), captain);
            if (ship == null) return null;
            ShipBrains.Register(ship, role);
            return ship;
        }

        // ---------------------------------------------------------------- the encounters
        public static bool Trader(Map map, string style = "Merchant", Faction f = null)
        {
            f = f ?? Pick(x => TraderKind(x) != null || (x.def.caravanTraderKinds != null && x.def.caravanTraderKinds.Count > 0));
            if (f == null) return false;
            Pawn ship = Ship(map, StyleFor(f, style), f, Rand.RangeInclusive(3, 5), ShipRole.Trader, null, null, "Keel", "Roundnose", "Pontoon");
            if (ship == null) return false;
            ShipBrains.PickTrader(ship, f, map);
            Messages.Message("A trade ship of " + f.Name + " is coming in.", ship, MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        public static bool Convoy(Map map)
        {
            Faction f = Pick(x => !Tribal(x));
            if (f == null || !Trader(map, "Merchant", f)) return false;
            Pawn lead = ShipsWorld.Get.ships.Last().ship;
            int n = Rand.RangeInclusive(1, 2);
            for (int i = 0; i < n; i++)
            {
                Pawn e = Ship(map, Imperial(f) ? "Escort" : "Pirate", f, Rand.RangeInclusive(3, 5), ShipRole.Escort, lead.Position, null, "Keel", "Roundnose");
                if (e == null) continue;
                ShipRecord r = ShipsWorld.Get.RecordOf(e); r.leader = lead; r.slot = i;
            }
            return true;
        }

        public static bool Smugglers(Map map) { return Trader(map, "Smuggler"); }

        // Slave traders: by a faction that trades in people if there is one at peace with the colony, else by any. Their
        // captives stand on the deck as they come in.
        public static bool Slavers(Map map)
        {
            TraderKindDef kind = SlaveShips.Kind;
            if (kind == null) return false;
            Faction f = Pick(SlaveShips.KeepsSlaves) ?? Pick();
            if (f == null) return false;
            Pawn ship = Ship(map, Tribal(f) ? "MerchantTribal" : "Smuggler", f, Rand.RangeInclusive(3, 5), ShipRole.Trader, null, null, "Keel", "Roundnose");
            if (ship == null) return false;
            ShipBrains.PickTrader(ship, f, map, kind);
            int n = SlaveShips.CountAboard(ship);
            Tell("Slave traders", "A slave ship of " + f.Name + " is coming in to your shore" + (n > 0 ? ", " + n + (n == 1 ? " captive" : " captives") + " on its deck" : "") + ".\n\n"
                + "Its trader deals in people. When it lands, its captives come ashore with it and can be bought; it will also buy prisoners. Whoever it doesn't sell goes back aboard with it.",
                LetterDefOf.NeutralEvent, ship);
            return true;
        }

        // A trading fleet: two to four trade ships of one faction, each with its own trader, each coming in at its own
        // spot along the shore (any that find no shore of their own pass by).
        public static bool TradingFleet(Map map)
        {
            Faction f = Pick(x => TraderKind(x) != null || (x.def.caravanTraderKinds != null && x.def.caravanTraderKinds.Count > 0));
            if (f == null) return false;
            int n = Rand.RangeInclusive(2, 4), made = 0;
            Pawn first = null;
            for (int i = 0; i < n; i++)
            {
                Pawn ship = Ship(map, StyleFor(f, i == 0 || Rand.Bool ? "Merchant" : "Noble"), f, Rand.RangeInclusive(3, 5), ShipRole.Trader, first == null ? (IntVec3?)null : first.Position, null, "Keel", "Roundnose", "Pontoon");
                if (ship == null) continue;
                ShipBrains.PickTrader(ship, f, map);
                if (first == null) first = ship;
                made++;
            }
            if (made > 0) Tell("Trading fleet", "A trading fleet of " + f.Name + " - " + made + " ships - is coming in. Each will put its own trader ashore.", LetterDefOf.PositiveEvent, first);
            return made > 0;
        }

        public static bool Wanderers(Map map)
        {
            Faction f = Pick();
            if (f == null) return false;
            int n = Rand.RangeInclusive(1, 3), made = 0;
            Pawn first = null;
            for (int i = 0; i < n; i++)
            {
                string style = Rand.Element("Wanderer", "Wanderer", "Pilgrim", "Fisher");
                Pawn s = Ship(map, StyleFor(f, style), f, Rand.RangeInclusive(1, 4), ShipRole.Wanderer, first == null ? (IntVec3?)null : first.Position);
                if (s == null) continue;
                if (first == null) first = s;
                made++;
            }
            if (made > 0) Messages.Message("Boats of " + f.Name + " are sailing by.", first, MessageTypeDefOf.NeutralEvent, false);
            return made > 0;
        }

        public static bool Passers(Map map)
        {
            Faction f = Pick();
            if (f == null) return false;
            Pawn s = Ship(map, StyleFor(f, Rand.Element("Wanderer", "Pilgrim", "Merchant")), f, Rand.RangeInclusive(2, 5), ShipRole.Passer);
            if (s == null) return false;
            Messages.Message("A ship of " + f.Name + " is passing.", s, MessageTypeDefOf.NeutralEvent, false);
            return true;
        }

        public static bool Pilgrims(Map map)
        {
            Faction f = Pick();
            if (f == null) return false;
            Pawn s = Ship(map, "Pilgrim", f, Rand.RangeInclusive(3, 6), ShipRole.Passer);
            if (s == null) return false;
            Messages.Message("A pilgrim boat of " + f.Name + " is passing.", s, MessageTypeDefOf.NeutralEvent, false);
            return true;
        }

        public static bool Yacht(Map map)
        {
            Faction f = Pick(x => !Tribal(x));
            if (f == null) return false;
            Pawn s = Ship(map, "Noble", f, Rand.RangeInclusive(2, 4), ShipRole.Wanderer);
            if (s == null) return false;
            ShipRecord r = ShipsWorld.Get.RecordOf(s); r.slot = 4;
            Tell("A noble's yacht", "A richly fitted boat of " + f.Name + " is taking its time along your coast.", LetterDefOf.NeutralEvent, s);
            return true;
        }

        public static bool Fishing(Map map)
        {
            Faction f = Pick();
            if (f == null) return false;
            int n = Rand.RangeInclusive(2, 4), made = 0;
            Pawn first = null;
            for (int i = 0; i < n; i++)
            {
                Pawn s = Ship(map, "Fisher", f, Rand.RangeInclusive(1, 3), ShipRole.Fisher, first == null ? (IntVec3?)null : first.Position);
                if (s == null) continue;
                if (first == null) first = s;
                made++;
            }
            if (made > 0) Messages.Message("A fishing fleet of " + f.Name + " has come out.", first, MessageTypeDefOf.NeutralEvent, false);
            return made > 0;
        }

        static readonly string[] Ranks = { "Empire_Royal_Knight", "Empire_Royal_Praetor", "Empire_Royal_Baron", "Empire_Royal_Count" };
        public static bool Royal(Map map, int tier = 0)
        {
            Faction f = Pick(Imperial);
            if (f == null) return false;
            if (tier <= 0) tier = Rand.RangeInclusive(1, 4);
            PawnKindDef noble = DefDatabase<PawnKindDef>.GetNamedSilentFail(Ranks[tier - 1]);
            var guards = new List<PawnKindDef> { DefDatabase<PawnKindDef>.GetNamedSilentFail("Empire_Fighter_Trooper"), DefDatabase<PawnKindDef>.GetNamedSilentFail("Empire_Fighter_Janissary"), DefDatabase<PawnKindDef>.GetNamedSilentFail("Empire_Fighter_Cataphract") };
            string hull = tier >= 3 ? "Pontoon" : Rand.Element("Roundnose", "Pontoon");
            if (tier == 1) hull = "Roundnose";
            PrefabDef preset = ShipSpawner.Preset(hull, "Royal" + tier);
            IntVec3 at;
            if (preset == null || !ShipSpawner.TryEdgeCell(map, out at, null, 8)) return false;
            Pawn lead = ShipSpawner.SpawnShip(map, hull, preset, f, at, ShipSpawner.Inward(map, at), 3 + tier, guards.Where(k => k != null), noble);
            if (lead == null) return false;
            ShipRecord lr = ShipBrains.Register(lead, ShipRole.RoyalLeader); lr.tier = tier;
            for (int i = 0; i < tier; i++)
            {
                string eh = Rand.Element("Keel", "Roundnose");
                IntVec3 ec;
                if (!ShipSpawner.SpotNear(map, lead.Position, ShipSpawner.HullLength(eh), out ec)) continue;
                Pawn e = ShipSpawner.SpawnShip(map, eh, ShipSpawner.Preset(eh, "Escort"), f, ec, ShipSpawner.Inward(map, at), Rand.RangeInclusive(3, 5), guards.Where(k => k != null));
                if (e == null) continue;
                ShipRecord r = ShipBrains.Register(e, ShipRole.Escort); r.leader = lead; r.slot = i;
            }
            Tell("Royal procession", "A flagship of " + f.Name + " is crossing your waters with " + tier + (tier == 1 ? " escort" : " escorts") + ", carrying a noble of rank. Royal ships usually carry treasure.\n\nAttacking any of them turns the escorts on you; the flagship will try to run.", LetterDefOf.NeutralEvent, lead);
            return true;
        }

        static IntVec3 NearWater(Map map, IntVec3 c, int i)
        {
            foreach (IntVec3 x in GenRadial.RadialCellsAround(c, 30f, true))
                if ((x - c).LengthHorizontal > 11f + 3 * i && x.InBounds(map) && ShipSpawner.OpenWater(map, x, 5) && !map.mapPawns.AllPawnsSpawned.Any(p => Mover.IsVehicle(p) && (p.Position - x).LengthHorizontal < 11f)) return x;
            return c;
        }

        public static bool Military(Map map)
        {
            Faction f = Pick(x => x.def.techLevel >= TechLevel.Industrial);
            if (f == null) return false;
            int n = Rand.RangeInclusive(1, 3), made = 0;
            Pawn first = null;
            for (int i = 0; i < n; i++)
            {
                Pawn s = Ship(map, "Military", f, Rand.RangeInclusive(4, 7), ShipRole.Military, first == null ? (IntVec3?)null : first.Position, null, "Pontoon");
                if (s == null) continue;
                ShipSpawner.TryPlane(s, f);
                if (first == null) first = s;
                else { ShipRecord r = ShipsWorld.Get.RecordOf(s); r.role = ShipRole.Escort; r.leader = first; r.slot = i - 1; }
                made++;
            }
            if (made > 0) Tell("Military passing", made + (made == 1 ? " warship" : " warships") + " of " + f.Name + " are passing through, mortars aboard.", LetterDefOf.NeutralEvent, first);
            return made > 0;
        }

        public static void Haunt(Pawn g)
        {
            g.Name = new NameSingle("the ghost");
            try { if (g.equipment != null) g.equipment.DestroyAllEquipment(); } catch { }
            try { Lord gl = g.GetLord(); if (gl != null) gl.RemovePawn(g); } catch { }
        }

        public static bool Ghost(Map map)
        {
            string hull = Rand.Element("Keel", "Roundnose", "Pontoon");
            PrefabDef preset = ShipSpawner.Preset(hull, "Ghost");
            IntVec3 at;
            if (preset == null || !ShipSpawner.TryEdgeCell(map, out at, null, 8)) return false;
            // a little way in from the edge
            IntVec3 inward = at + ShipSpawner.Inward(map, at).FacingCell * 12;
            if (inward.InBounds(map) && ShipSpawner.OpenWater(map, inward, 6)) at = inward;
            Faction ghosts = Faction.OfAncients;
            Pawn ship = ShipSpawner.SpawnShip(map, hull, preset, ghosts, at, ShipSpawner.Inward(map, at), 0);
            if (ship == null) return false;
            Map deck = Decks.DeckOf(ship);
            if (deck != null)
            {
                ShipSpawner.EnsurePropulsion(ship, deck, ghosts);
                // the hands at its stations (inside the hull, unseen) - as many as it takes to sail
                for (int i = 0; i < 6 && (i == 0 || !ShipSpawner.CanMoveNow(ship)); i++)
                    foreach (Pawn g in ShipSpawner.Crew(ship, deck, ghosts, 1, new[] { PawnKindDefOf.Villager }, null)) Haunt(g);
                // (its helmsman, seen at the helm, is its captain)
                if (false) try
                {
                    Pawn cap = PawnGenerator.GeneratePawn(new PawnGenerationRequest(PawnKindDefOf.Villager, ghosts, PawnGenerationContext.NonPlayer, -1, true));
                    ThingDef helmDef = DefDatabase<ThingDef>.GetNamedSilentFail("MVO_Helm");
                    Thing helm = helmDef == null ? null : deck.listerThings.ThingsOfDef(helmDef).FirstOrDefault();
                    IntVec3 at2 = helm != null ? helm.InteractionCell : Decks.Mid(deck);
                    if (!at2.InBounds(deck) || !at2.Standable(deck)) CellFinder.TryFindRandomCellNear(helm != null ? helm.Position : Decks.Mid(deck), deck, 4, x => Decks.On(deck, x) && x.Standable(deck) && x.GetFirstPawn(deck) == null, out at2);
                    GenSpawn.Spawn(cap, at2, deck);
                    Haunt(cap);
                }
                catch (Exception e) { Log.Warning("[Open Seas] the ghost captain: " + e.Message); }
            }
            ShipBrains.Register(ship, ShipRole.Ghost);
            Tell("Ghost ship", "A ship with no one aboard has come into your waters - and it is sailing. Nobody answers from it, but its cargo seems to be still aboard. Whoever steers it will not be there when someone of yours sets foot on its deck.", LetterDefOf.PositiveEvent, ship);
            return true;
        }

        public static bool Refugees(Map map)
        {
            Faction f = Pick();
            if (f == null) return false;
            Pawn s = Ship(map, "Refugee", f, Rand.RangeInclusive(1, 4), ShipRole.Refugee, null, null, "Raft", "Keel");
            if (s == null) return false;
            Messages.Message("A boat of refugees is making for your shore.", s, MessageTypeDefOf.NeutralEvent, false);
            return true;
        }

        public static bool PirateScouts(Map map)
        {
            Faction f = Find.FactionManager.AllFactionsListForReading.Where(x => !x.IsPlayer && !x.defeated && !x.Hidden && x.def.humanlikeFaction && x.HostileTo(Faction.OfPlayer))
                .OrderByDescending(x => x.def.permanentEnemy ? 1 : 0).FirstOrDefault();
            if (f == null) return false;
            string hull = Rand.Element("Keel", "Roundnose");
            IntVec3 at;
            if (!ShipSpawner.TryEdgeCell(map, out at)) return false;
            Pawn s = ShipSpawner.SpawnShip(map, hull, ShipSpawner.Preset(hull, "Pirate"), f, at, ShipSpawner.Inward(map, at), Rand.RangeInclusive(3, 6), Kinds(f));
            if (s == null) return false;
            Tell("Pirate scouts", "A pirate ship of " + f.Name + " is prowling your waters. It will attack when it finds you.", LetterDefOf.ThreatSmall, s);
            return true;
        }

        // ---------------------------------------------------------------- dev menu
        static Map M { get { return Find.CurrentMap; } }
        static void Dev(bool ok, string what) { if (!ok) Messages.Message("Could not summon " + what + " here (no open sea at the edge, or no faction for it).", MessageTypeDefOf.RejectInput, false); }

        [DebugAction("Open Seas: ships", "Trade ship", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevTrader() { Dev(Trader(M), "a trade ship"); }
        [DebugAction("Open Seas: ships", "Merchant convoy", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevConvoy() { Dev(Convoy(M), "a convoy"); }
        [DebugAction("Open Seas: ships", "Trading fleet", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevTradingFleet() { Dev(TradingFleet(M), "a trading fleet"); }
        [DebugAction("Open Seas: ships", "Smugglers", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevSmugglers() { Dev(Smugglers(M), "smugglers"); }
        [DebugAction("Open Seas: ships", "Slave traders", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevSlavers() { Dev(Slavers(M), "slave traders"); }
        [DebugAction("Open Seas: ships", "Wanderers", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevWanderers() { Dev(Wanderers(M), "wanderers"); }
        [DebugAction("Open Seas: ships", "Passer", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevPasser() { Dev(Passers(M), "a passing ship"); }
        [DebugAction("Open Seas: ships", "Pilgrims", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevPilgrims() { Dev(Pilgrims(M), "pilgrims"); }
        [DebugAction("Open Seas: ships", "Noble's yacht", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevYacht() { Dev(Yacht(M), "a yacht"); }
        [DebugAction("Open Seas: ships", "Fishing fleet", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevFishing() { Dev(Fishing(M), "a fishing fleet"); }
        [DebugAction("Open Seas: ships", "Royal procession (rank 1)", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevRoyal1() { Dev(Royal(M, 1), "a royal procession (needs the Empire at peace)"); }
        [DebugAction("Open Seas: ships", "Royal procession (rank 2)", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevRoyal2() { Dev(Royal(M, 2), "a royal procession (needs the Empire at peace)"); }
        [DebugAction("Open Seas: ships", "Royal procession (rank 3)", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevRoyal3() { Dev(Royal(M, 3), "a royal procession (needs the Empire at peace)"); }
        [DebugAction("Open Seas: ships", "Royal procession (rank 4)", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevRoyal4() { Dev(Royal(M, 4), "a royal procession (needs the Empire at peace)"); }
        [DebugAction("Open Seas: ships", "Military passing", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevMilitary() { Dev(Military(M), "a military passing"); }
        [DebugAction("Open Seas: ships", "Ghost ship", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevGhost() { Dev(Ghost(M), "a ghost ship"); }
        [DebugAction("Open Seas: ships", "Refugee boat", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevRefugees() { Dev(Refugees(M), "refugees"); }
        [DebugAction("Open Seas: ships", "Pirate scouts", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevPirates() { Dev(PirateScouts(M), "pirate scouts (needs a hostile faction)"); }
    }

    // ---------------------------------------------------------------- incidents
    public abstract class IncidentWorker_Ships : IncidentWorker
    {
        protected abstract bool Bring(Map map);
        protected override bool CanFireNowSub(IncidentParms parms)
        {
            Map map = parms.target as Map;
            if (map == null || !ShipSpawner.Ready) return false;
            IntVec3 c;
            return ShipSpawner.TryEdgeCell(map, out c);
        }
        protected override bool TryExecuteWorker(IncidentParms parms)
        {
            Map map = parms.target as Map;
            return map != null && Bring(map);
        }
    }
    public class IncidentWorker_ShipTrader : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipEncounters.Trader(m); } }
    public class IncidentWorker_ShipConvoy : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipEncounters.Convoy(m); } }
    public class IncidentWorker_ShipTradingFleet : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipEncounters.TradingFleet(m); } }
    public class IncidentWorker_ShipSmugglers : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipEncounters.Smugglers(m); } }
    public class IncidentWorker_ShipSlavers : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipEncounters.Slavers(m); } }
    public class IncidentWorker_ShipWanderers : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipEncounters.Wanderers(m); } }
    public class IncidentWorker_ShipPasser : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipEncounters.Passers(m); } }
    public class IncidentWorker_ShipPilgrims : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipEncounters.Pilgrims(m); } }
    public class IncidentWorker_ShipYacht : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipEncounters.Yacht(m); } }
    public class IncidentWorker_ShipFishing : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipEncounters.Fishing(m); } }
    public class IncidentWorker_ShipRoyal : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipEncounters.Royal(m); } }
    public class IncidentWorker_ShipMilitary : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipEncounters.Military(m); } }
    public class IncidentWorker_ShipGhost : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipEncounters.Ghost(m); } }
    public class IncidentWorker_ShipRefugees : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipEncounters.Refugees(m); } }
    public class IncidentWorker_ShipPirateScouts : IncidentWorker_Ships { protected override bool Bring(Map m) { return ShipEncounters.PirateScouts(m); } }
}
