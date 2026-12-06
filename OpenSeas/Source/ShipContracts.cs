// Contracts at sea: work another faction offers the colony, by letter, to take or turn down.
//  - escort: a merchant convoy of theirs must cross the colony's waters with pirates after it. They pay for every
//    ship that reaches the far side.
//  - hunt: a price on a named pirate captain and the ship that captain sails. Sunk, taken, or the captain dead pays;
//    the captain brought in alive pays half as much again. The pirate comes looking for the colony.
//  - intercept: a ship heavy with plunder will cross the colony's waters with escorts. It does not stop to fight: it
//    runs for the far side while its escorts turn on whoever comes near. Stopped, what it carries is the colony's.
// Nothing sails until the contract is taken. While one is open an alert at the right of the screen says what is asked
// and points at the ships. One contract at a time.
// The ships are ordinary ships of this mod (ShipFleet.cs, PirateShips.cs); the few places those ask this file a
// question are KeepsCourse (a contract ship that does not run from a fight), Runner (the treasure ship never turns to
// fight), PreyOf (the pirates of an escort contract go for the convoy) and PaceOf.
// C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using LudeonTK;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public enum ContractKind { Escort, Hunt, Intercept }

    public class Contract : IExposable
    {
        public int id;
        public ContractKind kind;
        public Faction giver, enemy;
        public Map map;
        // 0: offered - 1: taken, the ships not yet come - 2: under way
        public int stage, offeredAt, startAt, startedAt, attackAt, deadline;
        public int tier = 1, silver, goodwill, count = 1, through, lost;
        public IntVec3 entry = IntVec3.Invalid;
        public string shipName, who;
        public bool attacked, alarmed, betrayed, leaving, hadCaptain;
        public Pawn captain;
        public List<Pawn> ships = new List<Pawn>();     // the convoy; the hunted ship; the treasure ship
        public List<Pawn> others = new List<Pawn>();    // the pirates after the convoy; the consorts; the escorts
        public List<Thing> cargo = new List<Thing>();

        public void ExposeData()
        {
            Scribe_Values.Look(ref id, "id");
            Scribe_Values.Look(ref kind, "kind");
            Scribe_References.Look(ref giver, "giver");
            Scribe_References.Look(ref enemy, "enemy");
            Scribe_References.Look(ref map, "map");
            Scribe_Values.Look(ref stage, "stage");
            Scribe_Values.Look(ref offeredAt, "offeredAt");
            Scribe_Values.Look(ref startAt, "startAt");
            Scribe_Values.Look(ref startedAt, "startedAt");
            Scribe_Values.Look(ref attackAt, "attackAt");
            Scribe_Values.Look(ref deadline, "deadline");
            Scribe_Values.Look(ref tier, "tier", 1);
            Scribe_Values.Look(ref silver, "silver");
            Scribe_Values.Look(ref goodwill, "goodwill");
            Scribe_Values.Look(ref count, "count", 1);
            Scribe_Values.Look(ref through, "through");
            Scribe_Values.Look(ref lost, "lost");
            Scribe_Values.Look(ref entry, "entry", IntVec3.Invalid);
            Scribe_Values.Look(ref shipName, "shipName");
            Scribe_Values.Look(ref who, "who");
            Scribe_Values.Look(ref attacked, "attacked");
            Scribe_Values.Look(ref alarmed, "alarmed");
            Scribe_Values.Look(ref betrayed, "betrayed");
            Scribe_Values.Look(ref leaving, "leaving");
            Scribe_Values.Look(ref hadCaptain, "hadCaptain");
            Scribe_References.Look(ref captain, "captain");
            Scribe_Collections.Look(ref ships, "ships", LookMode.Reference);
            Scribe_Collections.Look(ref others, "others", LookMode.Reference);
            Scribe_Collections.Look(ref cargo, "cargo", LookMode.Reference);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (ships == null) ships = new List<Pawn>();
                if (others == null) others = new List<Pawn>();
                if (cargo == null) cargo = new List<Thing>();
                others.RemoveAll(x => x == null);
                cargo.RemoveAll(x => x == null);
            }
        }
    }

    public class ContractsWorld : GameComponent
    {
        public List<Contract> contracts = new List<Contract>();
        public int nextId = 1;
        public ContractsWorld(Game g) { }
        public static ContractsWorld Get { get { return Current.Game == null ? null : Current.Game.GetComponent<ContractsWorld>(); } }

        public static Contract ById(int id)
        {
            ContractsWorld w = Get;
            if (w == null) return null;
            for (int i = 0; i < w.contracts.Count; i++) if (w.contracts[i].id == id) return w.contracts[i];
            return null;
        }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref contracts, "contracts", LookMode.Deep);
            Scribe_Values.Look(ref nextId, "nextId", 1);
            if (contracts == null) contracts = new List<Contract>();
            if (Scribe.mode == LoadSaveMode.PostLoadInit) contracts.RemoveAll(c => c == null);
        }

        public override void GameComponentTick()
        {
            if (contracts.Count == 0 || Find.TickManager.TicksGame % 60 != 31) return;
            ShipContracts.Tick(this);
        }
    }

    public static class ShipContracts
    {
        const int OfferTicks = 60000;          // a day to answer
        const string LetterName = "OS_ContractOffer";

        static readonly string[] ShipNames = {
            "Black Gull", "Saltwidow", "Ninth Wave", "Marrow", "Lantern Jaw", "Cold Bargain", "Mercy of Brine", "Greyback",
            "Hollow Tide", "Old Debt", "Red Petrel", "Drowned Bell", "Long Patience", "Knucklebone", "Thirst", "Wake of Ash",
            "Gallows Bird", "Second Thought", "Ironwake", "Blind Heron" };
        static readonly string[] Epithets = {
            "Widowmaker", "Saltblood", "Nine-Fingers", "Greywake", "the Tithe", "Shallows", "Longwatch", "Rust", "the Gull",
            "Brine", "Ledger", "Quiet", "the Reef", "Dogwatch", "Cinder", "Lowtide" };
        static readonly string[] Sides = { "west", "east", "south", "north" };

        // ---------------------------------------------------------------- questions the ship code asks
        static Contract Holding(Pawn ship, bool inOthers)
        {
            ContractsWorld w = ContractsWorld.Get;
            if (w == null || ship == null) return null;
            for (int i = 0; i < w.contracts.Count; i++)
            {
                Contract c = w.contracts[i];
                if (c.stage != 2) continue;
                if (inOthers ? c.others.Contains(ship) : c.ships.Contains(ship)) return c;
            }
            return null;
        }

        // The treasure ship: she never turns to fight, whoever is near and whoever is shooting.
        public static bool Runner(Pawn ship)
        {
            Contract c = Holding(ship, false);
            return c != null && c.kind == ContractKind.Intercept;
        }

        // A contract ship that keeps her course when hit, instead of running for the nearest edge or turning on the
        // colony: the treasure ship always; a ship of an escorted convoy when it is someone else shooting.
        public static bool KeepsCourse(Pawn ship, int harm)
        {
            Contract c = Holding(ship, false);
            if (c == null) return false;
            if (c.kind == ContractKind.Intercept) { c.alarmed = true; return true; }
            if (c.kind == ContractKind.Escort && harm == 2) { c.alarmed = true; return true; }
            return false;
        }

        // Whom a pirate of an escort contract goes for: the nearest ship of the convoy still afloat.
        public static Pawn PreyOf(Pawn ship)
        {
            Contract c = Holding(ship, true);
            if (c == null || c.kind != ContractKind.Escort) return null;
            Pawn best = null; float bd = float.MaxValue;
            for (int i = 0; i < c.ships.Count; i++)
            {
                Pawn s = c.ships[i];
                if (s == null || s.Destroyed || !s.Spawned || s.Map != ship.Map) continue;
                float d = (s.Position - ship.Position).LengthHorizontalSquared;
                if (d < bd) { bd = d; best = s; }
            }
            return best;
        }

        // How hard a contract ship drives herself (a share of all she can do); 0 when it is not one of ours to say.
        // The treasure ship is laden and slow until she knows she is hunted; a convoy under fire crowds on sail.
        public static float PaceOf(Pawn ship)
        {
            Contract c = Holding(ship, false);
            if (c == null) return 0f;
            if (c.kind == ContractKind.Intercept) return c.alarmed ? 0.8f : 0.5f;
            if (c.kind == ContractKind.Escort) return c.alarmed ? 0.9f : 0f;
            return 0f;
        }

        // A ship has sailed off the map with all aboard (ShipSpawner.Depart).
        public static void Left(Pawn ship)
        {
            ContractsWorld w = ContractsWorld.Get;
            if (w == null || ship == null) return;
            for (int i = 0; i < w.contracts.Count; i++)
            {
                Contract c = w.contracts[i];
                if (c.ships.Remove(ship)) c.through++;
                c.others.Remove(ship);
            }
        }

        // ---------------------------------------------------------------- offering
        static Faction Giver(Faction enemy, bool mustBeAtWar)
        {
            return ShipEncounters.Pick(f => f != enemy && (!mustBeAtWar || (enemy != null && enemy.HostileTo(f))));
        }

        static int Tier(Map map)
        {
            float points = 0f;
            try { points = StorytellerUtility.DefaultThreatPointsNow(map); } catch { }
            return points < 800f ? 1 : points < 2500f ? 2 : 3;
        }

        public static bool CanOffer(Map map)
        {
            ContractsWorld w = ContractsWorld.Get;
            if (w == null || map == null || w.contracts.Count > 0 || !ShipSpawner.Ready) return false;
            if (DefDatabase<LetterDef>.GetNamedSilentFail(LetterName) == null) return false;
            Faction enemy = ShipWork.Pirates();
            if (enemy == null || Giver(enemy, false) == null) return false;
            IntVec3 c;
            return ShipSpawner.TryEdgeCell(map, out c);
        }

        public static bool Offer(Map map, ContractKind? forced)
        {
            if (!CanOffer(map)) return false;
            ContractsWorld w = ContractsWorld.Get;
            Faction enemy = ShipWork.Pirates();
            var kinds = new List<ContractKind> { ContractKind.Hunt, ContractKind.Intercept };
            if (Giver(enemy, true) != null) { kinds.Add(ContractKind.Escort); kinds.Add(ContractKind.Escort); }
            ContractKind kind = forced.HasValue ? forced.Value : kinds.RandomElement();
            if (kind == ContractKind.Escort && Giver(enemy, true) == null) return false;
            Faction giver = Giver(enemy, kind == ContractKind.Escort);
            IntVec3 entry;
            if (giver == null || !ShipSpawner.TryEdgeCell(map, out entry)) return false;
            int now = Find.TickManager.TicksGame;
            Contract c = new Contract { id = w.nextId++, kind = kind, giver = giver, enemy = enemy, map = map, offeredAt = now, entry = entry, tier = Tier(map) };
            c.shipName = ShipNames.RandomElement();
            string side = Sides[Mathf.Clamp(ShipSpawner.SideOf(map, entry), 0, 3)];
            string label, text;
            if (kind == ContractKind.Escort)
            {
                c.count = c.tier >= 2 && Rand.Bool ? 2 : 1;
                c.silver = c.tier == 1 ? 300 : c.tier == 2 ? 450 : 650;
                c.goodwill = 12;
                label = "Contract: escort";
                text = giver.Name + " sends word ahead of " + (c.count == 1 ? "a merchant ship of theirs that" : c.count + " merchant ships of theirs that")
                    + " must cross your waters. Pirates of " + enemy.Name + " are hunting " + (c.count == 1 ? "it" : "them") + ".\n\n"
                    + "See " + (c.count == 1 ? "it" : "them") + " across to the far side and they pay " + c.silver + " silver"
                    + (c.count == 1 ? "" : " for each ship that gets through") + ", and they will remember it (+" + c.goodwill + " goodwill).\n\n"
                    + "If you take the contract the convoy comes in from the " + side + " within the hour or two. The pirates will not be far behind. "
                    + "A ship that sails off the far edge is safe; one that is sunk or taken is lost.";
            }
            else if (kind == ContractKind.Hunt)
            {
                c.who = Epithets.RandomElement();
                c.silver = c.tier == 1 ? 600 : c.tier == 2 ? 1000 : 1600;
                c.goodwill = 15;
                label = "Contract: bounty";
                text = giver.Name + " has put a price on a pirate captain of " + enemy.Name + " known as " + NameOf(c.who) + ", who sails the " + c.shipName + ".\n\n"
                    + "Sink the " + c.shipName + ", take it, or kill its captain, and they pay " + c.silver + " silver (+" + c.goodwill + " goodwill). "
                    + "Bring the captain in alive as your prisoner and they pay half as much again.\n\n"
                    + "If you take the contract, word of it reaches the captain too: the " + c.shipName + " comes looking for you from the " + side
                    + " within a few hours" + (c.tier >= 2 ? ", and not alone" : "") + ". If it is still afloat a day and a half later it gives up and sails off, and the bounty is void.";
            }
            else
            {
                c.silver = c.tier == 1 ? 200 : c.tier == 2 ? 350 : 500;
                c.goodwill = 10;
                int escorts = c.tier;
                label = "Contract: intercept";
                text = giver.Name + " has learned that a ship of " + enemy.Name + ", the " + c.shipName + ", will cross your waters heavy with plunder: gold, silver and jade taken from their people.\n\n"
                    + "Stop it before it reaches the far side - take it or sink it - and they add " + c.silver + " silver for the trouble (+" + c.goodwill + " goodwill). "
                    + "Taken, everything it carries is yours. Sunk, most of that likely goes down with it.\n\n"
                    + "If you take the contract it comes in from the " + side + " in a few hours with " + (escorts == 1 ? "one escort" : escorts + " escorts")
                    + ". Laden as it is, it is slow, and it will not stop to fight: its escorts do that. Once it knows it is hunted it crowds on sail.";
            }
            LetterDef def = DefDatabase<LetterDef>.GetNamedSilentFail(LetterName);
            Letter_Contract l = LetterMaker.MakeLetter(def) as Letter_Contract;
            if (l == null) return false;
            l.Label = label; l.title = label; l.Text = text;
            l.relatedFaction = giver; l.contract = c.id;
            l.lookTargets = new LookTargets(new TargetInfo(entry, map, false));
            l.StartTimeout(OfferTicks);
            w.contracts.Add(c);
            Find.LetterStack.ReceiveLetter(l, null, 0, true);
            return true;
        }

        static string NameOf(string epithet) { return epithet.StartsWith("the ") ? epithet : "'" + epithet + "'"; }

        public static void Accept(Contract c)
        {
            if (c == null || c.stage != 0) return;
            int now = Find.TickManager.TicksGame;
            c.stage = 1;
            c.startAt = now + (c.kind == ContractKind.Escort ? Rand.Range(1200, 3000) : Rand.Range(2500, 5000));
            Messages.Message("Contract taken. " + (c.kind == ContractKind.Escort ? "The convoy" : "The " + c.shipName) + " is expected from the "
                + Sides[Mathf.Clamp(ShipSpawner.SideOf(c.map, c.entry), 0, 3)] + ".", new LookTargets(new TargetInfo(c.entry, c.map, false)), MessageTypeDefOf.NeutralEvent, false);
        }

        public static void Decline(Contract c)
        {
            ContractsWorld w = ContractsWorld.Get;
            if (w != null && c != null && c.stage == 0) w.contracts.Remove(c);
        }

        // ---------------------------------------------------------------- ships
        static string HullOf(string style, string[] prefer)
        {
            string[] all = ShipSpawner.HullsFor(style);
            if (all.Length == 0) all = ShipSpawner.HullsFor("Pirate");
            var p = prefer.Where(x => Array.IndexOf(all, x) >= 0).ToList();
            if (p.Count > 0) return p.RandomElement();
            return all.Length == 0 ? null : all.RandomElement();
        }

        // One ship, fitted out and crewed: at `at` if that is still open sea (else near it, else at any edge), or near
        // another ship when `beside` is given.
        static Pawn Spawn(Map map, Faction f, ShipRole role, string style, int crew, List<PawnKindDef> kinds, IntVec3 at, bool beside, params string[] prefer)
        {
            string hull = HullOf(style, prefer);
            if (hull == null) return null;
            PrefabDef preset = ShipSpawner.Preset(hull, style) ?? ShipSpawner.Preset(hull, "Pirate") ?? ShipSpawner.Preset(hull, "Merchant");
            float len = ShipSpawner.HullLength(hull);
            IntVec3 cell = IntVec3.Invalid;
            if (at.IsValid && !beside && ShipSpawner.OpenWater(map, at, 6) && ShipSpawner.ClearOfShips(map, at, len)) cell = at;
            if (!cell.IsValid && at.IsValid) ShipSpawner.SpotNear(map, at, len, out cell);
            if (!cell.IsValid && !ShipSpawner.TryEdgeCell(map, out cell)) return null;
            Pawn ship = ShipSpawner.SpawnShip(map, hull, preset, f, cell, ShipSpawner.Inward(map, cell), crew, kinds);
            if (ship == null) return null;
            ShipBrains.Register(ship, role);
            return ship;
        }

        static void Name(Pawn ship, string name)
        {
            try { if (ship != null && !name.NullOrEmpty()) ship.Name = new NameSingle(name); }
            catch (Exception e) { Log.Warning("[Open Seas] naming a ship: " + e.Message); }
        }

        static bool CrewAlive(Pawn ship)
        {
            foreach (Pawn p in ShipSpawner.ShipsPeople(ship))
                if (p != null && !p.Dead && !p.Downed && p.RaceProps != null && p.RaceProps.Humanlike && p.Faction == ship.Faction) return true;
            return false;
        }

        static bool Begin(Contract c, int now)
        {
            Map map = c.map;
            Pawn lead;
            if (c.kind == ContractKind.Escort)
            {
                List<PawnKindDef> kinds = ShipEncounters.Kinds(c.giver);
                string style = ShipEncounters.StyleFor(c.giver, "Merchant");
                lead = Spawn(map, c.giver, ShipRole.Passer, style, Rand.RangeInclusive(3, 5), kinds, c.entry, false, "Keel", "Roundnose", "Pontoon");
                if (lead == null) return false;
                c.ships.Add(lead);
                for (int i = 1; i < c.count; i++)
                {
                    Pawn m = Spawn(map, c.giver, ShipRole.Escort, style, Rand.RangeInclusive(3, 4), kinds, lead.Position, true, "Keel", "Roundnose", "Pontoon");
                    if (m == null) continue;
                    ShipRecord r = ShipsWorld.Get.RecordOf(m);
                    if (r != null) { r.leader = lead; r.slot = i - 1; }
                    c.ships.Add(m);
                }
                c.count = c.ships.Count;
                c.attackAt = now + Rand.Range(700, 1600);
                Find.LetterStack.ReceiveLetter("Convoy in sight", "The convoy of " + c.giver.Name + " has come in from the " + Sides[Mathf.Clamp(ShipSpawner.SideOf(map, lead.Position), 0, 3)]
                    + " and is making for the far side. Stay close: the pirates of " + c.enemy.Name + " cannot be far off.", LetterDefOf.NeutralEvent, new LookTargets(c.ships.Cast<Thing>()), c.giver);
            }
            else if (c.kind == ContractKind.Hunt)
            {
                List<PawnKindDef> kinds = ShipWork.Fighters(c.enemy);
                lead = Spawn(map, c.enemy, ShipRole.Hostile, "Pirate", Rand.RangeInclusive(5, 7) + c.tier, kinds, c.entry, false, "Keel", "Roundnose");
                if (lead == null) return false;
                Name(lead, c.shipName);
                c.ships.Add(lead);
                for (int i = 1; i < c.tier; i++)
                {
                    Pawn m = Spawn(map, c.enemy, ShipRole.Hostile, "Pirate", Rand.RangeInclusive(3, 5), kinds, lead.Position, true, "Keel", "Roundnose", "Pontoon");
                    if (m != null) c.others.Add(m);
                }
                // her captain: the best fighter aboard, who takes the name the bounty was posted under
                Pawn cap = null; float best = -1f;
                foreach (Pawn p in ShipSpawner.CrewOf(lead))
                {
                    if (p == null || p.Dead || p.RaceProps == null || !p.RaceProps.Humanlike || p.Faction != c.enemy) continue;
                    float s = p.skills == null ? 0f : p.skills.GetSkill(SkillDefOf.Shooting).Level + p.skills.GetSkill(SkillDefOf.Melee).Level;
                    if (s > best) { best = s; cap = p; }
                }
                if (cap != null)
                {
                    c.captain = cap; c.hadCaptain = true;
                    try
                    {
                        NameTriple nt = cap.Name as NameTriple;
                        string nick = c.who.StartsWith("the ") ? c.who.Substring(4) : c.who;
                        if (nt != null) cap.Name = new NameTriple(nt.First, nick, nt.Last);
                    }
                    catch { }
                }
                c.deadline = now + 90000;
                Find.LetterStack.ReceiveLetter("The " + c.shipName, "The " + c.shipName + " has come in from the " + Sides[Mathf.Clamp(ShipSpawner.SideOf(map, lead.Position), 0, 3)]
                    + (c.others.Count > 0 ? " with " + c.others.Count + " more of " + c.enemy.Name + " in company" : "") + ". "
                    + (cap == null ? "Its captain" : cap.Name.ToStringFull) + " knows there is a price to be had and means to collect yours first.",
                    LetterDefOf.ThreatBig, new LookTargets(lead), c.enemy);
            }
            else
            {
                List<PawnKindDef> kinds = ShipWork.Fighters(c.enemy);
                string style = ShipSpawner.HullsFor("Smuggler").Length > 0 ? "Smuggler" : "Merchant";
                lead = Spawn(map, c.enemy, ShipRole.Passer, style, Rand.RangeInclusive(4, 6), kinds, c.entry, false, "Keel", "Roundnose");
                if (lead == null) return false;
                Name(lead, c.shipName);
                c.ships.Add(lead);
                for (int i = 0; i < c.tier; i++)
                {
                    Pawn m = Spawn(map, c.enemy, ShipRole.Escort, "Pirate", Rand.RangeInclusive(3, 6), kinds, lead.Position, true, "Keel", "Roundnose");
                    if (m == null) continue;
                    ShipRecord r = ShipsWorld.Get.RecordOf(m);
                    if (r != null) { r.leader = lead; r.slot = i; }
                    c.others.Add(m);
                }
                Load(c, lead);
                Find.LetterStack.ReceiveLetter("The " + c.shipName, "The " + c.shipName + " has come in from the " + Sides[Mathf.Clamp(ShipSpawner.SideOf(map, lead.Position), 0, 3)]
                    + (c.others.Count > 0 ? " with " + (c.others.Count == 1 ? "an escort" : c.others.Count + " escorts") : " alone") + " and is making for the far side. Once it is over the edge it is gone, and what it carries with it.",
                    LetterDefOf.NeutralEvent, new LookTargets(lead), c.enemy);
            }
            c.stage = 2; c.startedAt = now;
            return true;
        }

        // The plunder, stacked on the treasure ship's deck (forbidden until she is taken).
        static void Load(Contract c, Pawn ship)
        {
            Map deck = Decks.DeckOf(ship);
            if (deck == null) return;
            float f = c.tier == 1 ? 1f : c.tier == 2 ? 1.6f : 2.4f;
            var want = new List<KeyValuePair<ThingDef, int>>();
            want.Add(new KeyValuePair<ThingDef, int>(ThingDefOf.Silver, Mathf.RoundToInt(Rand.Range(600, 1000) * f)));
            want.Add(new KeyValuePair<ThingDef, int>(ThingDefOf.Gold, Mathf.RoundToInt(Rand.Range(90, 160) * f)));
            ThingDef jade = DefDatabase<ThingDef>.GetNamedSilentFail("Jade");
            if (jade != null) want.Add(new KeyValuePair<ThingDef, int>(jade, Mathf.RoundToInt(Rand.Range(25, 50) * f)));
            foreach (KeyValuePair<ThingDef, int> kv in want)
            {
                int left = kv.Value;
                while (left > 0)
                {
                    Thing t = ThingMaker.MakeThing(kv.Key);
                    t.stackCount = Mathf.Min(left, kv.Key.stackLimit);
                    left -= t.stackCount;
                    Thing placed;
                    try
                    {
                        if (!GenPlace.TryPlaceThing(t, Decks.Mid(deck), deck, ThingPlaceMode.Near, out placed, null, x => Decks.On(deck, x)) || placed == null) { if (!t.Destroyed && !t.Spawned) t.Destroy(DestroyMode.Vanish); break; }
                    }
                    catch (Exception e) { Log.Warning("[Open Seas] loading the treasure ship: " + e.Message); break; }
                    try { placed.SetForbidden(true, false); } catch { }
                    if (!c.cargo.Contains(placed)) c.cargo.Add(placed);
                }
            }
        }

        // The pirates after the convoy: in by the edge ahead of it or abeam, never right on top of it.
        static void Ambush(Contract c, int now)
        {
            c.attacked = true;
            Pawn lead = c.ships[0];
            Map map = c.map;
            int n = Mathf.Clamp(c.tier + (c.count > 1 ? 1 : 0), 1, 3);
            List<PawnKindDef> kinds = ShipWork.Fighters(c.enemy);
            IntVec3 best = IntVec3.Invalid; float bs = float.MinValue;
            int from = ShipSpawner.SideOf(map, c.entry);
            for (int i = 0; i < 14; i++)
            {
                IntVec3 e;
                if (!ShipSpawner.TryEdgeCell(map, out e)) break;
                float d = (e - lead.Position).LengthHorizontal;
                float s = -Mathf.Abs(d - 85f) + (ShipSpawner.SideOf(map, e) != from ? 40f : 0f);
                if (d < 40f) s -= 200f;
                if (s > bs) { bs = s; best = e; }
            }
            Pawn first = null;
            for (int i = 0; i < n; i++)
            {
                Pawn p = Spawn(map, c.enemy, ShipRole.Hostile, "Pirate", Rand.RangeInclusive(3, 6), kinds, first == null ? best : first.Position, first != null, "Keel", "Roundnose", "Pontoon");
                if (p == null) continue;
                if (first == null) first = p;
                c.others.Add(p);
            }
            if (first == null) { Log.Message("[Open Seas] escort contract: no room at the edge for the pirates; the convoy crosses unopposed."); return; }
            Find.LetterStack.ReceiveLetter("Pirates after the convoy", (c.others.Count == 1 ? "A pirate ship" : c.others.Count + " pirate ships") + " of " + c.enemy.Name
                + " " + (c.others.Count == 1 ? "has" : "have") + " come in after the convoy of " + c.giver.Name + ". " + (c.others.Count == 1 ? "It goes" : "They go") + " for the merchants first.",
                LetterDefOf.ThreatBig, new LookTargets(first), c.enemy);
        }

        // ---------------------------------------------------------------- running them
        public static void Tick(ContractsWorld w)
        {
            int now = Find.TickManager.TicksGame;
            for (int i = w.contracts.Count - 1; i >= 0; i--)
            {
                Contract c = w.contracts[i];
                bool done = false;
                try { done = Step(c, now); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] sea contract: " + e, 0x0C047AC7 ^ c.id); }
                if (done) w.contracts.Remove(c);
            }
        }

        static bool Step(Contract c, int now)
        {
            if (c.map == null || !Find.Maps.Contains(c.map) || c.giver == null || c.enemy == null) return true;
            if (c.stage == 0) return now > c.offeredAt + OfferTicks;
            if (c.stage == 1)
            {
                if (now < c.startAt) return false;
                if (Begin(c, now)) return false;
                Messages.Message("The contract with " + c.giver.Name + " has fallen through: there was no open water for the ships to come in by.", MessageTypeDefOf.NeutralEvent, false);
                return true;
            }
            c.others.RemoveAll(x => x == null || x.Destroyed);
            if (now > c.startedAt + 180000)
            {
                Tell("Contract lapsed", "The contract with " + c.giver.Name + " has run on too long with nothing settled. They have stopped waiting; nothing is owed either way.", LetterDefOf.NeutralEvent, null, c.giver);
                Release(c);
                return true;
            }
            switch (c.kind)
            {
                case ContractKind.Escort: return EscortStep(c, now);
                case ContractKind.Hunt: return HuntStep(c, now);
                default: return InterceptStep(c, now);
            }
        }

        static void Tell(string label, string text, LetterDef def, Thing at, Faction f)
        {
            Find.LetterStack.ReceiveLetter(label, text, def, at == null ? LookTargets.Invalid : new LookTargets(at), f);
        }

        static void Release(Contract c)
        {
            foreach (Thing t in c.cargo) try { if (t != null && t.Spawned) t.SetForbidden(false, false); } catch { }
        }

        static void Goodwill(Contract c, int by)
        {
            try { if (by != 0 && c.giver != null && !c.giver.defeated) c.giver.TryAffectGoodwillWith(Faction.OfPlayer, by, true, true, HistoryEventDefOf.QuestGoodwillReward, null); }
            catch (Exception e) { Log.Warning("[Open Seas] contract goodwill: " + e.Message); }
        }

        // The silver: onto the deck of one of the colony's ships on that sea if there is one, else by drop pod at the
        // colony's trade spot.
        static Thing Pay(Map map, int silver)
        {
            if (silver <= 0 || map == null) return null;
            var stacks = new List<Thing>();
            int left = silver;
            while (left > 0)
            {
                Thing t = ThingMaker.MakeThing(ThingDefOf.Silver);
                t.stackCount = Mathf.Min(left, ThingDefOf.Silver.stackLimit);
                left -= t.stackCount;
                stacks.Add(t);
            }
            Thing shown = null;
            try
            {
                Pawn mine = null; float bd = -1f;
                IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++)
                {
                    Pawn p = all[i];
                    if (p.Map != map || p.Faction != Faction.OfPlayer || !Mover.IsVehicle(p) || Decks.DeckOf(p) == null) continue;
                    float len = ShipSpawner.LengthOf(p);
                    if (len > bd) { bd = len; mine = p; }
                }
                if (mine != null)
                {
                    Map deck = Decks.DeckOf(mine);
                    for (int i = stacks.Count - 1; i >= 0; i--)
                    {
                        Thing placed;
                        if (GenPlace.TryPlaceThing(stacks[i], Decks.Mid(deck), deck, ThingPlaceMode.Near, out placed, null, x => Decks.On(deck, x)) && placed != null)
                        {
                            try { placed.SetForbidden(false, false); } catch { }
                            shown = mine;
                            stacks.RemoveAt(i);
                        }
                    }
                }
            }
            catch (Exception e) { Log.Warning("[Open Seas] paying onto a deck: " + e.Message); }
            stacks.RemoveAll(t => t == null || t.Destroyed || t.Spawned);
            if (stacks.Count > 0)
            {
                try
                {
                    IntVec3 at = DropCellFinder.TradeDropSpot(map);
                    DropPodUtility.DropThingsNear(at, map, stacks, 110, false, false, true, false, true, null);
                    if (shown == null && stacks[0].Spawned) shown = stacks[0];
                }
                catch (Exception e) { Log.Warning("[Open Seas] paying by drop pod: " + e.Message); }
            }
            return shown;
        }

        static bool EscortStep(Contract c, int now)
        {
            foreach (Pawn s in c.ships.ToList())
            {
                if (s == null || s.Destroyed || s.Dead)
                {
                    c.ships.Remove(s); c.lost++;
                    Messages.Message("A ship of the convoy is lost.", MessageTypeDefOf.NegativeEvent, false);
                    continue;
                }
                if (s.Faction != c.giver)
                {
                    c.ships.Remove(s); c.lost++;
                    if (s.Faction != null && s.Faction != Faction.OfPlayer && s.Faction.HostileTo(Faction.OfPlayer)) c.betrayed = true;
                }
            }
            if (!c.attacked && now >= c.attackAt && c.ships.Count > 0) Ambush(c, now);
            // a day on, whatever is still here is as safe as it will get: afloat with a crew counts as across
            if (now > c.startedAt + 60000)
            {
                foreach (Pawn s in c.ships.ToList()) { if (CrewAlive(s)) c.through++; else c.lost++; }
                c.ships.Clear();
            }
            if (c.ships.Count > 0) return false;
            if (c.betrayed)
            {
                Goodwill(c, -25);
                Tell("Contract broken", "You were paid to see the convoy of " + c.giver.Name + " across, and fired on it. They will not forget it.", LetterDefOf.NegativeEvent, null, c.giver);
            }
            else if (c.through > 0)
            {
                int pay = c.silver * c.through;
                Thing at = Pay(c.map, pay);
                Goodwill(c, c.lost == 0 ? c.goodwill : c.goodwill / 2);
                Tell("Contract fulfilled", (c.lost == 0 ? (c.through == 1 ? "The merchant ship" : "All " + c.through + " ships") + " of " + c.giver.Name + " got across your waters."
                    : c.through + " of " + (c.through + c.lost) + " ships of " + c.giver.Name + " got across your waters.")
                    + " " + pay + " silver has been sent, as agreed.", LetterDefOf.PositiveEvent, at, c.giver);
            }
            else
            {
                Goodwill(c, -8);
                Tell("Contract failed", "The convoy of " + c.giver.Name + " never reached the far side of your waters. Nothing is paid, and they think the less of you for it.", LetterDefOf.NegativeEvent, null, c.giver);
            }
            return true;
        }

        static bool HuntStep(Contract c, int now)
        {
            Pawn s = c.ships.Count > 0 ? c.ships[0] : null;
            Pawn cap = c.captain;
            string how = null; bool alive = false;
            if (cap != null && !cap.Dead && cap.IsPrisonerOfColony) { how = (cap.Name == null ? "The captain" : cap.Name.ToStringFull) + " is your prisoner."; alive = true; }
            else if (c.through > 0)
            {
                Tell("Bounty lost", "The " + c.shipName + " has sailed off out of your waters, its captain with it. The bounty of " + c.giver.Name + " is void.", LetterDefOf.NeutralEvent, null, c.giver);
                return true;
            }
            else if (s == null || s.Destroyed || s.Dead) how = "The " + c.shipName + " is sunk.";
            else if (s.Faction == Faction.OfPlayer) how = "The " + c.shipName + " is yours.";
            else if (c.hadCaptain && (cap == null || cap.Dead)) how = "The captain of the " + c.shipName + " is dead.";
            if (how != null)
            {
                int pay = alive ? Mathf.RoundToInt(c.silver * 1.5f) : c.silver;
                Thing at = Pay(c.map, pay);
                Goodwill(c, c.goodwill);
                Tell("Bounty collected", how + " " + c.giver.Name + " pays the bounty: " + pay + " silver" + (alive ? ", half as much again for a live captain" : "") + ".", LetterDefOf.PositiveEvent, at, c.giver);
                return true;
            }
            if (!c.leaving && now > c.deadline)
            {
                c.leaving = true;
                ShipsWorld w = ShipsWorld.Get;
                foreach (Pawn p in c.ships.Concat(c.others).ToList())
                {
                    ShipRecord r = w == null || p == null ? null : w.RecordOf(p);
                    if (r == null || ShipSpawner.HasOutsiders(p)) continue;
                    r.role = ShipRole.Leaving; r.exit = ShipBrains.ExitFor(r, c.map); r.stage = 0; r.timer = 0;
                }
                Messages.Message("The " + c.shipName + " has had enough of these waters and is making off. The bounty is void once it is gone.", s, MessageTypeDefOf.NeutralEvent, false);
            }
            return false;
        }

        static bool InterceptStep(Contract c, int now)
        {
            Pawn s = c.ships.Count > 0 ? c.ships[0] : null;
            if (c.through > 0)
            {
                Tell("Contract failed", "The " + c.shipName + " has reached the far side of your waters and is gone, and its cargo with it. " + c.giver.Name + " pays nothing.", LetterDefOf.NegativeEvent, null, c.giver);
                return true;
            }
            string how = null;
            if (s == null || s.Destroyed || s.Dead) how = "The " + c.shipName + " is sunk. Whatever of its cargo is still afloat is yours.";
            else if (s.Faction == Faction.OfPlayer) how = "The " + c.shipName + " is yours, and everything aboard it.";
            if (how != null)
            {
                Release(c);
                Thing at = Pay(c.map, c.silver);
                Goodwill(c, c.goodwill);
                Tell("Contract fulfilled", how + " " + c.giver.Name + " adds " + c.silver + " silver, as agreed.", LetterDefOf.PositiveEvent, s != null && !s.Destroyed ? s : at, c.giver);
                return true;
            }
            if (!c.alarmed)
            {
                // she knows she is hunted when she is hit, or when one of the colony's ships closes on her
                bool seen = s.mindState != null && s.mindState.lastHarmTick > c.startedAt;
                if (!seen)
                {
                    IReadOnlyList<Pawn> all = c.map.mapPawns.AllPawnsSpawned;
                    for (int i = 0; i < all.Count && !seen; i++)
                    {
                        Pawn p = all[i];
                        if (p.Map != c.map || p.Faction != Faction.OfPlayer || !Mover.IsVehicle(p)) continue;
                        if ((p.Position - s.Position).LengthHorizontalSquared < 45f * 45f) seen = true;
                    }
                }
                if (seen)
                {
                    c.alarmed = true;
                    Messages.Message("The " + c.shipName + " has seen what you are about and crowds on sail.", s, MessageTypeDefOf.NeutralEvent, false);
                }
            }
            return false;
        }

        // ---------------------------------------------------------------- what the alert says
        public static string Summary(Contract c)
        {
            int now = Find.TickManager.TicksGame;
            string t;
            if (c.stage == 1)
            {
                string due = (c.kind == ContractKind.Escort ? "The convoy" : "The " + c.shipName) + " has not come in yet";
                return due + " (expected from the " + Sides[Mathf.Clamp(ShipSpawner.SideOf(c.map, c.entry), 0, 3)] + ", in about " + Mathf.Max(0, c.startAt - now).ToStringTicksToPeriod() + ").";
            }
            if (c.kind == ContractKind.Escort)
            {
                t = "See the convoy of " + c.giver.Name + " across to the far side: " + c.silver + " silver for each ship that sails off the far edge.";
                t += "\n\nStill crossing: " + c.ships.Count + ". Across: " + c.through + ". Lost: " + c.lost + ".";
                if (c.others.Count > 0) t += "\nPirates after it: " + c.others.Count + ".";
                return t;
            }
            if (c.kind == ContractKind.Hunt)
            {
                t = "Sink or take the " + c.shipName + ", or kill its captain" + (c.captain == null || c.captain.Name == null ? "" : ", " + c.captain.Name.ToStringFull) + ": " + c.silver + " silver from " + c.giver.Name
                    + ". The captain alive as your prisoner: " + Mathf.RoundToInt(c.silver * 1.5f) + ".";
                t += c.leaving ? "\n\nIt is making off. Once it is over the edge the bounty is void." : "\n\nIt gives up and sails off in " + Mathf.Max(0, c.deadline - now).ToStringTicksToPeriod() + ".";
                return t;
            }
            t = "Stop the " + c.shipName + " before it reaches the far side: take it and its cargo is yours, and " + c.giver.Name + " adds " + c.silver + " silver.";
            t += c.alarmed ? "\n\nIt knows it is hunted and is running under all sail." : "\n\nIt is laden and slow, and has not seen you yet.";
            if (c.others.Count > 0) t += "\nEscorts: " + c.others.Count + ".";
            return t;
        }

        // ---------------------------------------------------------------- dev menu
        static void Dev(ContractKind k)
        {
            Map map = Find.CurrentMap == null ? null : Decks.Root(Find.CurrentMap);
            if (!Offer(map, k)) Messages.Message("Could not offer that contract here (it needs open sea at an edge, a faction at peace with you, a hostile one - at war with the first, for an escort - and no contract already open).", MessageTypeDefOf.RejectInput, false);
        }
        [DebugAction("Open Seas: ships", "Contract: escort a convoy", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevEscort() { Dev(ContractKind.Escort); }
        [DebugAction("Open Seas: ships", "Contract: bounty on a pirate", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevHunt() { Dev(ContractKind.Hunt); }
        [DebugAction("Open Seas: ships", "Contract: intercept a treasure ship", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevIntercept() { Dev(ContractKind.Intercept); }
        [DebugAction("Open Seas: ships", "Contract: drop the open one", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevDrop()
        {
            ContractsWorld w = ContractsWorld.Get;
            if (w == null) return;
            foreach (Contract c in w.contracts) Release(c);
            w.contracts.Clear();
        }
    }

    // The offer: take it, turn it down, or leave it on the stack (a day, then it is withdrawn).
    public class Letter_Contract : ChoiceLetter
    {
        public int contract;

        public override IEnumerable<DiaOption> Choices
        {
            get
            {
                Contract c = ContractsWorld.ById(contract);
                if (c == null || c.stage != 0)
                {
                    yield return Option_Close;
                    yield break;
                }
                DiaOption yes = new DiaOption("Take the contract");
                yes.action = delegate { ShipContracts.Accept(c); Find.LetterStack.RemoveLetter(this); };
                yes.resolveTree = true;
                yield return yes;
                DiaOption no = new DiaOption("Turn it down");
                no.action = delegate { ShipContracts.Decline(c); Find.LetterStack.RemoveLetter(this); };
                no.resolveTree = true;
                yield return no;
                yield return Option_Postpone;
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref contract, "contract");
        }
    }

    public class Alert_SeaContract : Alert
    {
        static readonly List<Thing> culprits = new List<Thing>();

        public Alert_SeaContract()
        {
            defaultLabel = "Sea contract";
            defaultPriority = AlertPriority.Medium;
        }

        static Contract Open()
        {
            ContractsWorld w = ContractsWorld.Get;
            if (w == null) return null;
            for (int i = 0; i < w.contracts.Count; i++) if (w.contracts[i].stage >= 1) return w.contracts[i];
            return null;
        }

        public override AlertReport GetReport()
        {
            Contract c = Open();
            if (c == null) return false;
            culprits.Clear();
            foreach (Pawn p in c.ships) if (p != null && p.Spawned) culprits.Add(p);
            if (culprits.Count == 0) return AlertReport.Active;
            return AlertReport.CulpritsAre(culprits);
        }

        public override string GetLabel()
        {
            Contract c = Open();
            if (c == null) return defaultLabel;
            return c.kind == ContractKind.Escort ? "Contract: escort" : c.kind == ContractKind.Hunt ? "Contract: bounty" : "Contract: intercept";
        }

        public override TaggedString GetExplanation()
        {
            Contract c = Open();
            return c == null ? "" : ShipContracts.Summary(c);
        }
    }

    public class IncidentWorker_ShipContract : IncidentWorker
    {
        protected override bool CanFireNowSub(IncidentParms parms)
        {
            Map map = parms.target as Map;
            return map != null && ShipContracts.CanOffer(map);
        }
        protected override bool TryExecuteWorker(IncidentParms parms)
        {
            Map map = parms.target as Map;
            return map != null && ShipContracts.Offer(map, null);
        }
    }
}
