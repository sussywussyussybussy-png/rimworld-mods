// Slave ships: trade ships whose trader deals in people (trader kind OS_SeaSlaver, Ships\Defs\SlaveTrader.xml).
//
// They come as the slave traders encounter (ShipEncounters.Slavers) and otherwise run as any trade ship
// (ShipBrains.Trader). What is theirs:
//  - captives on the deck: the trader kind's slaves (pawn kind Slave, the ship's own faction), standing on deck as the
//    ship sails in;
//  - when it comes in to the shore they walk ashore with the trader and stand with it, in its lord: that is how the
//    game puts a trader's slaves up for sale, as a slaver caravan's are on land. The trader also buys prisoners (and
//    slaves) from the colony; those it buys join it the same way;
//  - when it goes back aboard, every one of them it still owns goes back aboard too (ShipRecord.followers): slaves
//    unsold and prisoners it bought from you. Whoever the colony bought stays.
// The same goes for any trade ship whose trader buys a prisoner: it no longer leaves them standing on the shore.
// Its captives are never its crew: never its trader, never at its oars or rods, never sent to fight. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace OpenSeas
{
    public static class SlaveShips
    {
        public const string KindName = "OS_SeaSlaver";
        static TraderKindDef kind;
        public static TraderKindDef Kind
        {
            get { if (kind == null) kind = DefDatabase<TraderKindDef>.GetNamedSilentFail(KindName); return kind; }
        }

        // A trader's chattel: a person kept for sale (the game's own test, TraderCaravanUtility, is the pawn kind).
        public static bool Chattel(Pawn p)
        {
            return p != null && p.kindDef == PawnKindDefOf.Slave && p.RaceProps != null && p.RaceProps.Humanlike;
        }

        // ------------------------------------------------------------------ who sails as slavers
        // A faction that trades in people already: a slaver among its caravans, or an ideology that holds with slavery.
        public static bool KeepsSlaves(Faction f)
        {
            if (f == null) return false;
            if (f.def.caravanTraderKinds != null && f.def.caravanTraderKinds.Any(k => k != null && k.defName.IndexOf("Slaver", StringComparison.OrdinalIgnoreCase) >= 0)) return true;
            try
            {
                Ideo ideo = f.ideos == null ? null : f.ideos.PrimaryIdeo;
                if (ideo != null)
                    foreach (Precept pr in ideo.PreceptsListForReading)
                    {
                        string n = pr.def.defName;
                        if (n == "Slavery_Acceptable" || n == "Slavery_Classic" || n == "Slavery_Honorable") return true;
                    }
            }
            catch { }
            return false;
        }

        // ------------------------------------------------------------------ captives on the deck
        // The captives the trader's stock came with, made the ship's faction's and put on its deck.
        public static void PutAboard(Pawn ship, List<Pawn> captives, Faction f)
        {
            Map deck = Decks.DeckOf(ship);
            foreach (Pawn s in captives)
            {
                try
                {
                    if (s == null || s.Spawned || s.Dead) continue;
                    if (deck == null) { Find.WorldPawns.PassToWorld(s); continue; }
                    if (s.Faction != f) s.SetFaction(f);
                    s.kindDef = PawnKindDefOf.Slave;
                    IntVec3 c;
                    if (!CellFinder.TryFindRandomCellNear(Decks.Mid(deck), deck, 6, x => Decks.On(deck, x) && x.Standable(deck) && x.GetFirstPawn(deck) == null, out c)) c = Decks.Mid(deck);
                    GenSpawn.Spawn(s, c, deck);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a slave ship's captive: " + e.Message, 0x51A7E5); }
            }
        }

        public static int CountAboard(Pawn ship)
        {
            Map deck = Decks.DeckOf(ship);
            if (deck == null) return 0;
            int n = 0;
            foreach (Pawn p in deck.mapPawns.AllPawnsSpawned) if (Chattel(p) && !p.Dead && p.Faction == ship.Faction) n++;
            return n;
        }

        // ------------------------------------------------------------------ ashore with the trader
        // Its captives walk ashore beside the trader (in its lord, from ShipBrains.Visit, they are its goods).
        public static List<Pawn> LandWith(ShipRecord r, Pawn trader, Map map, IntVec3 board)
        {
            var landed = new List<Pawn>();
            Map deck = Decks.DeckOf(r.ship);
            if (deck == null || trader == null) return landed;
            foreach (Pawn p in deck.mapPawns.AllPawnsSpawned.ToList())
            {
                if (!Chattel(p) || p.Dead || p.Downed || p.Faction != trader.Faction) continue;
                try
                {
                    IntVec3 c;
                    if (!CellFinder.TryFindRandomCellNear(board, map, 4, x => x.Standable(map) && !x.GetTerrain(map).IsWater && x.GetFirstPawn(map) == null, out c)) c = board;
                    ShipBrains.Ashore(p, c, map);
                    landed.Add(p);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a captive going ashore: " + e.Message, 0x51A7E6); }
            }
            foreach (Pawn p in landed) if (!r.followers.Contains(p)) r.followers.Add(p);
            return landed;
        }

        // The rest of the trader's lord ashore: its captives, and anyone it has bought.
        public static List<Pawn> Others(Lord lord, Pawn trader)
        {
            var list = new List<Pawn>();
            if (lord == null) return list;
            foreach (Pawn p in lord.ownedPawns)
                if (p != null && p != trader && !p.Dead && p.Spawned && !Mover.IsVehicle(p)) list.Add(p);
            return list;
        }

        // The trader heads back aboard: all it still owns ashore go with it.
        public static void FollowBack(ShipRecord r, Lord lord, Pawn trader, IntVec3 to)
        {
            foreach (Pawn p in Others(lord, trader)) if (!r.followers.Contains(p)) r.followers.Add(p);
            foreach (Pawn p in r.followers)
            {
                if (!Goes(p, trader)) continue;
                try
                {
                    Lord l = p.GetLord();
                    if (l != null) l.RemovePawn(p);
                    Walk(p, to);
                }
                catch { }
            }
        }

        // On the way back: kept walking after the trader.
        public static void Herd(ShipRecord r, Pawn trader, IntVec3 to)
        {
            foreach (Pawn p in r.followers)
            {
                if (!Goes(p, trader) || p.Map != trader.Map || p.Downed) continue;
                if (p.CurJobDef == JobDefOf.Goto && p.CurJob.targetA.Cell == to) continue;
                Walk(p, to);
            }
        }

        // Whatever happens to the trader, the ship does not sail without what it owns: put aboard.
        public static void Embark(ShipRecord r)
        {
            if (r.followers.Count == 0) return;
            Map deck = Decks.DeckOf(r.ship);
            int n = 0;
            foreach (Pawn p in r.followers)
            {
                if (deck == null || !Goes(p, null) || p.Map == deck) continue;
                try { ShipBrains.Aboard(p, r.ship); n++; }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a captive going back aboard: " + e.Message, 0x51A7E7); }
            }
            if (n > 0) Log.Message("[Open Seas] " + r.ship.LabelShort + ": " + n + " of its trader's captives back aboard.");
            r.followers.Clear();
        }

        // Still the ship's to take: alive, spawned, and not the colony's (bought, or taken).
        static bool Goes(Pawn p, Pawn trader)
        {
            if (p == null || p.Dead || p.Destroyed || !p.Spawned) return false;
            if (p.Faction == Faction.OfPlayer || p.HostFaction == Faction.OfPlayer) return false;
            if (trader != null && p.Faction != trader.Faction) return false;
            return true;
        }

        static void Walk(Pawn p, IntVec3 to)
        {
            if (p.jobs == null) return;
            Job j = JobMaker.MakeJob(JobDefOf.Goto, to);
            j.locomotionUrgency = LocomotionUrgency.Walk;
            p.jobs.StartJob(j, JobCondition.InterruptForced);
        }

        // For the trade ship's letter.
        public static string LetterNote(List<Pawn> landed)
        {
            if (landed == null || landed.Count == 0) return "";
            return "\n\n" + (landed.Count == 1 ? "A captive has" : landed.Count + " captives have") + " been brought ashore with the trader, for sale. It buys prisoners too.";
        }
    }
}
