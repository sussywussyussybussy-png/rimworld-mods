// THE DROWNED PAWNSHOP (round 960), a stratum below the unbottom. A pawnbroker's shop sunk whole: worn boards
// (OS_PitPawnshopBoards), three brass balls over the door gone green, a long counter with a brass grille and a little
// window in it (OS_PitFeature_PawnCounter), the broker's ledger open on the counter, and shelves to the ceiling of things
// pledged and never redeemed, each with a pledge ticket tied on with string. By day ticket ticks, ledger antlions and
// three-ball golden lion tamarins like the sign over the door; at night grille bongos, tallow midshipmen dotted with
// lights, and the broker skua, which hunts. Very rarely the pledge brachiosaurus, ledger-green and spotted with gold.
// Redesign 33 (9 Dec): these were a crab, a snail, a jelly, an eel, a cuttle, a shark and a whale. The defNames stay.
//  - A PLEDGE REDEEMED (round 960). A diver who stands at the counter (within Reach) CounterLooks looks, once a dive each
//    (redeemedBy), finds the ticket for one of the things on the shelves in the ledger, one of Pledges, one the colony has
//    not redeemed yet if any (PitLog.pledgesRedeemed), and redeems it, with nothing, since nobody is there to pay, and
//    takes it down and holds it a moment, and puts it back for whoever pawned it. RedeemJoy recreation and
//    OS_PitThought_Redeemed (+3).
//  - THE GRILLE (round 961). A diver at the counter (within GrilleReach) is behind the brass grille, and anything hunting
//    that comes within GrilleBite of them puts its teeth into the grille instead: CLANG, and it hangs off the brass,
//    stunned for GrilleStun ticks. Each hunter only once every GrilleCool ticks (grilleBit), so a diver can stand there a
//    while but not for ever.
//  - THE BROKER'S EYE (round 962). The broker skua prices whatever it hunts: what a diver is wearing, carrying and holding
//    (Worth, market value). A diver worth less than CheapBelow is not worth its trouble, and it sees them only CheapSight
//    as well; a diver worth more than DearAbove it wants, and sees DearSight as well. The first time it prices each diver
//    in a dive (brokerValued) the player is told which, so a diver can go down with little on them.
//  - THE LEDGER ANTLION (round 963). A diver who has redeemed a pledge this dive (redeemedWhat remembers which) and comes
//    within SnailReach of a ledger antlion, once a dive each (ledgerRead), reads in its trail, which runs like a column of
//    figures, what became of the one who pawned it: one of Became, always kinder than the pawning. LedgerJoy and
//    OS_PitThought_WhatBecame (+2).
//  - BY CANDLE-END (round 964). A tallow midshipman within TallowReach of a diver, once a dive each fish (tallowUsed),
//    shines its lights down on the boards like a candle-end, and the diver sees what nobody ever stooped for in the dark of
//    the shop: a few coins (CoinsMin to CoinsMax silver) dropped by people who were counting every one of them, put down
//    by their feet. In the morning, before anybody was looking, they would have gone back to the till; nobody is looking.
//  - THE BACK ROOM (round 965). Once the colony has redeemed BackRoomAfter pledges, the first diver in a dive to redeem
//    one (backRoomOpened) finds the door behind the counter standing open, and in the broker's back room the things he
//    could not bear to sell: pledges he redeemed himself, out of his own pocket, and kept on a shelf for the people who
//    pawned them, each wrapped in brown paper with a name on it. The diver comes away inspired (a random inspiration
//    that can happen to them) and with OS_PitThought_BackRoom (+4).
//  - THE THREE BALLS (round 966). When JuggleBalls three-ball golden lion tamarins come within JuggleReach of one another with a diver
//    within JuggleWatch of them, once a dive (juggleSeen), they hang together like the sign over the door, and then they
//    juggle: round and round each other, gold in the dark. Every diver within JuggleWatch gets JuggleJoy recreation and
//    OS_PitThought_Juggled (+2), and anything hunting within JuggleWatch stops to watch, stunned for JuggleStun ticks.
//  - IN PAWN (round 967). A ticket tick that comes within TicketReach of something hunting a diver (a diver within
//    TicketDanger of it), once a dive each tick (ticketUsed), tucks itself under it as under the string of a pledge, and
//    the hunter is in pawn: it stops hunting and goes, ticketed, to wait at the counter nearest to it, as pledges wait to
//    be redeemed. It may take up the hunt again later, as anything here may; not yet.
//  - THE PLEDGE BRACHIOSAURUS (round 968). The first time a diver comes within WhaleReach of the pledge brachiosaurus in a dive
//    (pledgeWhaleSeen), it goes slowly along the shelves as if counting them, and the tickets come loose from their
//    strings and drift down in its wake, and every diver on the layer catches one and redeems the pledge it is tied to,
//    one each, one the colony has not redeemed yet if any (the quickest way through the sixteen). RedeemJoy and
//    OS_PitThought_Redeemed for each, and each remembers which (redeemedWhat), for the ledger antlions.
//  - THE LAST PLEDGE (round 969, the pawnshop finished). When the colony has redeemed all sixteen pledges
//    (PitLog.pledgesRedeemed), the next time a diver is on the layer the bell over the shop door rings sixteen times, once
//    for each one who came back, and the last ticket in the ledger, the broker's own keys, is written REDEEMED in the
//    other hand. Every hunt on the layer ends; every diver there has their recreation filled; every colonist has
//    OS_PitThought_LastPledge (+6 there, +3 elsewhere); a letter; and the diver who came in first is given the broker's
//    keys, OS_PitHomeKeys (Building_PitHomeKeys, new art): every evening at LockHour it locks up, and everyone awake in
//    its room gets OS_PitThought_LockedUp (+2); and every GiftDays days somebody, nobody, comes back for something, and
//    leaves the money on the hook: GiftMin to GiftMax silver beside it. From then on nothing hunts in the pawnshop
//    (PitPawnshop.Closed, in PitHunt). PitLog.pawnshopClosed. ErrorOnce 81224248.
//  - Also (round 1517): The broker's own keys, the last of the list, is the finale's own and can no longer come up
//    before the end. Everything that picks one (Pick) picks only from the others (Ordinary); the finale comes when
//    those are all done (Known), and the last one goes into PitLog.pledgesRedeemed at the finale. Saved lists keep them by
//    name, so an old save that already had the last one simply needs the ordinary ones it is missing.
//  - THE NIGHT BELL (round 1538). At the end of the counter hangs the bell-pull for after-hours pledges. At night, once a
//    dive (pawnBellRung), when the broker skua is hunting and a diver at the counter (within Reach) has a friend out on
//    the boards within BellDanger of it, the one at the counter pulls the bell, and the skua, like the broker in his
//    nightshirt, leaves off the hunt and comes to the counter to see who it is, and waits there BellHold ticks for the
//    business (pawnBellUntil; AfterHours, a per-hunter skip in PitHunt). When it takes up the hunt again, whoever pulled
//    the bell is behind the grille. OS_PitThought_PawnshopNightBell (+3) for the one who pulled it. ErrorOnce 81237470.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitPawnshop
    {
        public const string HomeDef = "OS_PitHomeKeys";
        public const string Key = "Pawnshop", CounterDef = "OS_PitFeature_PawnCounter", Floor = "OS_PitPawnshopBoards", WhaleDef = "Fish_Pit_PledgeWhale";
        public const float Reach = 2f, RedeemJoy = 0.15f, WhaleReach = 6f;
        public const int CounterLooks = 2;
        public const float GrilleReach = 1.5f, GrilleBite = 2.5f;
        public const int GrilleStun = 240, GrilleCool = 1500;
        public const string SharkDef = "Fish_Pit_BrokerShark";
        public const int BackRoomAfter = 8;
        public const string JellyDef = "Fish_Pit_ThreeBallJelly";
        public const float JuggleReach = 4f, JuggleWatch = 8f, JuggleJoy = 0.25f;
        public const int JuggleBalls = 3, JuggleStun = 600;
        public const string TicketDef = "Fish_Pit_TicketCrab";
        public const float TicketReach = 2.5f, TicketDanger = 8f;
        public const string TallowDef = "Fish_Pit_TallowCuttle";
        public const float TallowReach = 2f;
        public const int CoinsMin = 8, CoinsMax = 25;
        public const string SnailDef = "Fish_Pit_LedgerSnail";
        public const float SnailReach = 1.5f, LedgerJoy = 0.1f;
        public const float CheapBelow = 400f, DearAbove = 2500f, CheapSight = 0.3f, DearSight = 1.5f;
        public const float BellDanger = 12f;
        public const int BellHold = 2500;

        // "what was pawned|by whom, and why": sixteen pledges on the shelves that nobody ever came back for.
        public static readonly string[] Pledges =
        {
            "a wedding ring|pawned by a young wife to pay the doctor, the winter the baby was ill, and the baby got better",
            "a fiddle in a cardboard case|pawned by a street player for the rent, who meant to have it back by Saturday",
            "a medal for gallantry|pawned by an old sailor to bury his brother properly, with a stone",
            "a good Sunday coat|pawned every Monday and redeemed every Saturday for nine years, until one Saturday it was not",
            "a set of carpenter's tools|pawned by a man who had found work in another town and needed the fare to get there",
            "a child's christening cup|pawned by a grandmother to buy her grandson his first pair of boots",
            "a pocket watch with a cracked glass|pawned by a clerk who could not afford to be late, and was, ever after",
            "a box of letters|pawned for almost nothing by a woman who could not bear to burn them and could not bear to keep them",
            "a sea chest|pawned by a boy going to sea, to buy the things the sea chest was for",
            "a bird in a cage, stuffed|pawned by a widow, who had loved it when it sang",
            "a pair of dancing shoes|pawned by a girl the night before her first dance, to buy the dress",
            "a brass telescope|pawned by an astronomer who swore he would want it back when the comet came",
            "a mangle|pawned by a washerwoman to pay a fine for her son, who had done nothing",
            "a doll with a china face|pawned by a little girl herself, who stood on tiptoe at the counter, for her mother",
            "a wedding dress, folded in paper|pawned the week after a wedding that did not happen",
            "the broker's own keys|left on the counter on the night the water came, with the shop unlocked, and a note: back soon"
        };

        // what became of each one who pawned a pledge, in the same order as Pledges
        public static readonly string[] Became =
        {
            "the baby grew up to be a doctor herself, and never charged anybody who could not pay",
            "he played on the pier every summer for forty years, on a borrowed fiddle, and was happy",
            "the stone is still there, and he lies beside his brother under it",
            "that Saturday he was married, in a borrowed coat, and never needed the old one again",
            "he built half the houses in the other town, and a little one for himself, with a porch",
            "the boy walked to school in the boots every day, and later walked all the way round the world",
            "he was never on time again, and found he liked it, and took up fishing",
            "she married the man who wrote them, in the end, and they laughed about the pawnshop all their lives",
            "the boy came home a captain, with another sea chest, full",
            "the widow got a live one, a linnet, and it sang every morning until she was ninety",
            "she danced barefoot, and had the best night of her life",
            "the comet came, and he saw it with his bare eyes from a hill, and said it was better that way",
            "her son was cleared, and bought her a new mangle with his first wages",
            "her mother got well, and the little girl grew up and kept a toyshop, and never sold a china doll to anybody who could not love it",
            "she married somebody else years later, in blue, and was glad of it",
            "the broker never came back, but the ledger says, in another hand, that the shop was left open for anyone who needed it"
        };

        public static string What(int i) { string s = Pledges[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Why(int i) { string s = Pledges[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The broker's own keys (the last of Pledges) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Pledges.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.pledgesRedeemed.Contains(What(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.pawnshopClosed && Known(fin) >= Ordinary) { LastPledge(map, fin); return; }
            if (!mem.pledgeWhaleSeen) PledgeWhale(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CounterDef);
            if (def == null) return;
            List<Thing> counters = map.listerThings.ThingsOfDef(def);
            if (counters.Count == 0) return;
            Grille(map, mem, counters);
            LedgerSnails(map, mem);
            CandleEnds(map, mem);
            if (!mem.juggleSeen) ThreeBalls(map, mem);
            InPawn(map, mem, counters);
            if (!mem.pawnBellRung && PitBiomes.NightNow()) NightBell(map, mem, counters);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.redeemedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(counters, p.Position, Reach);
                if (t == null) { mem.pawnNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.pawnNear.TryGetValue(p.thingIDNumber, out n);
                mem.pawnNear[p.thingIDNumber] = ++n;
                if (n < CounterLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a ticket*", 3f); continue; }
                mem.pawnNear.Remove(p.thingIDNumber);
                mem.redeemedBy.Add(p.thingIDNumber);
                Redeem(p, t, map);
                PitLog bl = PitLog.Get;
                if (!mem.backRoomOpened && bl != null && bl.pledgesRedeemed.Count >= BackRoomAfter) { mem.backRoomOpened = true; BackRoom(p, map); }
            }
        }

        // ---------------------------------------------------------------- a pledge redeemed (round 960)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.pledgesRedeemed.Contains(What(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        static void Redeem(Pawn p, Thing counter, Map map)
        {
            int i = Pick();
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem != null) mem.redeemedWhat[p.thingIDNumber] = i;
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.pledgesRedeemed.Contains(What(i));
            if (isNew) log.pledgesRedeemed.Add(What(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += RedeemJoy;
            PitThoughts.Give(p, "OS_PitThought_Redeemed");
            MoteMaker.ThrowText(counter.DrawPos, map, "*redeemed*", 5f);
            Messages.Message(p.LabelShort + " stood at the counter of the drowned pawnshop and found a pledge in the broker's ledger that was never redeemed: " + What(i) + ", " + Why(i) + ". " + p.LabelShort + " took it down from the shelf and held it a while, and wrote REDEEMED across the ticket, and put it back for whoever pawned it, in case they come." + (isNew ? " (" + Known(log) + " of " + Ordinary + " pledges.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the grille (round 961)
        static bool Hunting(Pawn f)
        {
            return f != null && !f.Dead && f.Spawned && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        static void Grille(Map map, PitMapMemory mem, List<Thing> counters)
        {
            List<Pawn> behind = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                if (!p.Downed && Near(counters, p.Position, GrilleReach) != null) { if (behind == null) behind = new List<Pawn>(); behind.Add(p); }
            if (behind == null) return;
            int now = Find.TickManager.TicksGame;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                if (!Hunting(a)) continue;
                int last;
                if (mem.grilleBit.TryGetValue(a.thingIDNumber, out last) && now - last < GrilleCool) continue;
                Pawn d = null;
                for (int i = 0; i < behind.Count; i++) if (behind[i].Position.InHorDistOf(a.Position, GrilleBite)) { d = behind[i]; break; }
                if (d == null) continue;
                mem.grilleBit[a.thingIDNumber] = now;
                try { if (a.stances != null) a.stances.stunner.StunFor(GrilleStun, d, false, false); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPawnshop.Grille: " + e, 81224243); } catch { } }
                MoteMaker.ThrowText(a.DrawPos, map, "*CLANG*", 4f);
                Messages.Message("Something hunting came for " + d.LabelShort + " at the counter of the drowned pawnshop, and got the brass grille in its teeth instead, as a good many people must once have wanted to, and hung there off it, stunned.", new LookTargets(a), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the ledger antlion (round 963)
        static void LedgerSnails(Map map, PitMapMemory mem)
        {
            if (mem.redeemedWhat.Count == 0) return;
            List<Pawn> snails = PitLido.Alive(map, SnailDef);
            if (snails.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                int i;
                if (p.Downed || mem.ledgerRead.Contains(p.thingIDNumber) || !mem.redeemedWhat.TryGetValue(p.thingIDNumber, out i)) continue;
                if (i < 0 || i >= Became.Length) continue;
                Pawn s = null;
                for (int k = 0; k < snails.Count; k++) if (snails[k].Position.InHorDistOf(p.Position, SnailReach)) { s = snails[k]; break; }
                if (s == null) continue;
                mem.ledgerRead.Add(p.thingIDNumber);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += LedgerJoy;
                PitThoughts.Give(p, "OS_PitThought_WhatBecame");
                MoteMaker.ThrowText(s.DrawPos, map, "*carried forward*", 4f);
                Messages.Message(p.LabelShort + " followed a ledger antlion along the counter of the drowned pawnshop, and its trail ran like a column of figures, and at the foot of the column, where a ledger is carried forward, it said what became of the one who pawned " + What(i) + ": " + Became[i] + ".", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the last pledge (round 969)
        static void LastPledge(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.pawnshopClosed = true;
            if (!log.pledgesRedeemed.Contains(What(Pledges.Length - 1))) log.pledgesRedeemed.Add(What(Pledges.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPawnshop.LastPledge: " + e, 81224248); } catch { } }
            }
            foreach (Pawn p in there) if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastPledge", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            var names = new List<string>();
            foreach (Pawn p in there) names.Add(p.LabelShort);
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*the last pledge*", 6f);
            Find.LetterStack.ReceiveLetter("The last pledge", col + " has redeemed every pledge on the shelves of the drowned pawnshop now, from the wedding ring that paid the doctor to the doll the little girl pawned for her mother, and written REDEEMED across every ticket, and put every one of them back for whoever pawned it, in case they come.\n\nAnd when " + string.Join(", ", names.ToArray()) + " came down, the bell over the shop door rang, sixteen times, as if sixteen people had come in one after another out of the rain, and nobody was there. And in the ledger, under the last entry of all, the broker's own keys, left on the counter on the night the water came with a note that said back soon, somebody had written in the other hand: REDEEMED. Back now.\n\nThe brown-paper parcels in the back room were gone from their shelf. The broker skua sat on the end of the counter with its wings folded like a pawnbroker in his coat and did not price anyone. And on the hook by the door the keys were hanging, which somebody, nobody, put into " + by.LabelShort + "'s hands.\n\nAt home, every evening, they lock up; and now and then somebody comes back for something, and leaves the money on the hook.\n\nThe pawnshop is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.pawnshopClosed;
        }

        // ---------------------------------------------------------------- the pledge brachiosaurus (round 968)
        static void PledgeWhale(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.pledgeWhaleSeen = true;
                PitLog log = PitLog.Get;
                var read = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.pledgesRedeemed.Contains(What(i));
                    if (isNew) log.pledgesRedeemed.Add(What(i));
                    mem.redeemedWhat[p.thingIDNumber] = i;
                    read.Add(p.LabelShort + " redeemed " + What(i) + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += RedeemJoy;
                    PitThoughts.Give(p, "OS_PitThought_Redeemed");
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*the pledge brachiosaurus*", 6f);
                Messages.Message("The pledge brachiosaurus went slowly along the shelves of the drowned pawnshop as if it were counting them, its small head going along the top shelves, ledger-green and spotted with gold, and the pledge tickets came loose from their strings and drifted down in its wake like leaves, and everyone down there caught one and redeemed the thing it had been tied to. " + string.Join("; ", read.ToArray()) + "." + (log != null ? " (" + Known(log) + " of " + Ordinary + " pledges.)" : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- in pawn (round 967)
        static void InPawn(Map map, PitMapMemory mem, List<Thing> counters)
        {
            List<Pawn> crabs = PitLido.Alive(map, TicketDef);
            if (crabs.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn c in crabs)
            {
                if (mem.ticketUsed.Contains(c.thingIDNumber) || Hunting(c)) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                Pawn h = null, d = null;
                foreach (Pawn a in hunters)
                {
                    if (!a.Spawned || !Hunting(a) || !a.Position.InHorDistOf(c.Position, TicketReach)) continue;
                    foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(a.Position, TicketDanger)) { d = p; break; }
                    if (d != null) { h = a; break; }
                }
                if (h == null) continue;
                mem.ticketUsed.Add(c.thingIDNumber);
                try
                {
                    h.MentalState.RecoverFromState();
                    Thing best = null;
                    float bd = float.MaxValue;
                    foreach (Thing t in counters) { float dd = t.Position.DistanceToSquared(h.Position); if (dd < bd) { bd = dd; best = t; } }
                    IntVec3 go;
                    Thing at = best;
                    if (at != null && h.jobs != null && CellFinder.TryFindRandomCellNear(at.Position, map, 3, x => x.Standable(map) && !at.OccupiedRect().Contains(x), out go))
                        h.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, go), JobCondition.InterruptForced);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPawnshop.InPawn: " + e, 81224247); } catch { } }
                MoteMaker.ThrowText(h.DrawPos, map, "*PLEDGED*", 5f);
                Messages.Message("A ticket tick in the drowned pawnshop got under what was hunting " + d.LabelShort + " and tucked itself there, as a ticket is tied on under the string of a pledge, and the thing was in pawn: it left off the hunt and went, ticketed, to wait at the counter, as pledges wait to be redeemed.", new LookTargets(h), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the night bell (round 1538)
        static void NightBell(Map map, PitMapMemory mem, List<Thing> counters)
        {
            foreach (Pawn s in PitLido.Alive(map, SharkDef))
            {
                if (!Hunting(s) || s.Downed || s.MentalState == null) continue;
                Pawn puller = null, chased = null;
                Thing at = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Downed) continue;
                    Thing t = Near(counters, p.Position, Reach);
                    if (t != null) { if (puller == null) { puller = p; at = t; } }
                    else if (chased == null && p.Position.InHorDistOf(s.Position, BellDanger)) chased = p;
                }
                if (puller == null || chased == null) continue;
                mem.pawnBellRung = true;
                mem.pawnBellUntil[s.thingIDNumber] = Find.TickManager.TicksGame + BellHold;
                try
                {
                    s.MentalState.RecoverFromState();
                    IntVec3 go;
                    if (s.jobs != null && CellFinder.TryFindRandomCellNear(at.Position, map, 3, x => x.Standable(map) && !at.OccupiedRect().Contains(x), out go))
                        s.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, go), JobCondition.InterruptForced);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPawnshop.NightBell: " + e, 81237470); } catch { } }
                PitThoughts.Give(puller, "OS_PitThought_PawnshopNightBell");
                MoteMaker.ThrowText(at.DrawPos, map, "*ting-a-ling*", 5f);
                MoteMaker.ThrowText(s.DrawPos, map, "*coming, coming*", 4f);
                Messages.Message("The broker skua was after " + chased.LabelShort + " in the drowned pawnshop when " + puller.LabelShort + " pulled the bell at the end of the counter, the one for after-hours pledges, and somewhere in the back of the shop it rang and rang. The skua left off at once, the way the broker must have come down in his nightshirt, grumbling, and went to the counter to see who it was, and it will wait there a while for the business.", new LookTargets(s), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        public static bool AfterHours(Pawn f, Map map)
        {
            if (f == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            return mem != null && mem.pawnBellUntil.TryGetValue(f.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        // ---------------------------------------------------------------- the three balls (round 966)
        static void ThreeBalls(Map map, PitMapMemory mem)
        {
            List<Pawn> jellies = PitLido.Alive(map, JellyDef);
            if (jellies.Count < JuggleBalls) return;
            foreach (Pawn j in jellies)
            {
                int n = 0;
                foreach (Pawn k in jellies) if (k.Position.InHorDistOf(j.Position, JuggleReach)) n++;
                if (n < JuggleBalls) continue;
                var watching = new List<Pawn>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(j.Position, JuggleWatch)) watching.Add(p);
                if (watching.Count == 0) continue;
                mem.juggleSeen = true;
                var names = new List<string>();
                foreach (Pawn p in watching)
                {
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += JuggleJoy;
                    PitThoughts.Give(p, "OS_PitThought_Juggled");
                    names.Add(p.LabelShort);
                }
                int stopped = 0;
                foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
                {
                    if (!Hunting(a) || !a.Position.InHorDistOf(j.Position, JuggleWatch)) continue;
                    try { if (a.stances != null) { a.stances.stunner.StunFor(JuggleStun, j, false, false); stopped++; } }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPawnshop.ThreeBalls: " + e, 81224246); } catch { } }
                }
                MoteMaker.ThrowText(j.DrawPos, map, "*juggling*", 5f);
                Messages.Message("Three of the three-ball golden lion tamarins in the drowned pawnshop curled up together and hung there like the sign over the door, and then they juggled, round and round one another, gold in the dark, and " + names.ToCommaList(true) + " stood and watched" + (stopped > 0 ? ", and so did " + (stopped == 1 ? "the one thing that was hunting there" : "the " + stopped + " things that were hunting there") + ", stock still, until it was over" : "") + ".", new LookTargets(j), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the back room (round 965)
        static void BackRoom(Pawn p, Map map)
        {
            string inspired = null;
            try
            {
                InspirationHandler ih = p.mindState != null ? p.mindState.inspirationHandler : null;
                if (ih != null && !ih.Inspired)
                {
                    var can = new List<InspirationDef>();
                    foreach (InspirationDef d in DefDatabase<InspirationDef>.AllDefsListForReading)
                        if (d.Worker != null && d.Worker.InspirationCanOccur(p)) can.Add(d);
                    if (can.Count > 0)
                    {
                        InspirationDef pick = can.RandomElement();
                        if (ih.TryStartInspiration(pick, "the broker's back room", false)) inspired = pick.label;
                    }
                }
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPawnshop.BackRoom: " + e, 81224245); } catch { } }
            PitThoughts.Give(p, "OS_PitThought_BackRoom");
            MoteMaker.ThrowText(p.DrawPos, map, "*the back room*", 5f);
            Messages.Message("When " + p.LabelShort + " looked up from the ledger, the door behind the counter of the drowned pawnshop was standing open, and beyond it was the broker's back room, and on its shelf the things he could not bear to sell: pledges he had redeemed himself, out of his own pocket, and kept for the people who pawned them, each wrapped in brown paper with a name on it, waiting. Nobody had ever known." + (inspired != null ? " " + p.LabelShort + " came away from it inspired (" + inspired + ")." : " " + p.LabelShort + " came away from it thinking better of people."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- by candle-end (round 964)
        static void CandleEnds(Map map, PitMapMemory mem)
        {
            List<Pawn> cuttles = PitLido.Alive(map, TallowDef);
            foreach (Pawn c in cuttles)
            {
                if (mem.tallowUsed.Contains(c.thingIDNumber) || Hunting(c)) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(c.Position, TallowReach)) { d = p; break; }
                if (d == null) continue;
                mem.tallowUsed.Add(c.thingIDNumber);
                int n = Rand.RangeInclusive(CoinsMin, CoinsMax);
                try
                {
                    Thing coins = ThingMaker.MakeThing(ThingDefOf.Silver);
                    coins.stackCount = n;
                    GenPlace.TryPlaceThing(coins, d.Position, map, ThingPlaceMode.Near);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPawnshop.CandleEnds: " + e, 81224244); } catch { } }
                MoteMaker.ThrowText(c.DrawPos, map, "*a glint*", 4f);
                Messages.Message("A tallow midshipman in the drowned pawnshop lay on the boards by " + d.LabelShort + "'s feet, humming, and shone its little lights down like a candle-end, and in it there were coins, " + n + " of them, that nobody ever stooped for in the dark of the shop, dropped one at a time by people who were counting every one.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the broker's eye (round 962)
        public static float Worth(Pawn d)
        {
            float v = 0f;
            if (d.apparel != null) foreach (Apparel a in d.apparel.WornApparel) v += a.MarketValue;
            if (d.equipment != null) foreach (ThingWithComps t in d.equipment.AllEquipmentListForReading) v += t.MarketValue;
            if (d.inventory != null) foreach (Thing t in d.inventory.innerContainer) v += t.MarketValue * t.stackCount;
            return v;
        }

        public static float Priced(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null || PitHunt.FishName(f) != SharkDef) return 1f;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return 1f;
            float w = Worth(d);
            float m = w < CheapBelow ? CheapSight : w > DearAbove ? DearSight : 1f;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem != null && !mem.brokerValued.Contains(d.thingIDNumber))
            {
                mem.brokerValued.Add(d.thingIDNumber);
                MoteMaker.ThrowText(f.DrawPos, map, "*" + ((int)w).ToString() + "*", 4f);
                Messages.Message("The broker skua in the drowned pawnshop looked " + d.LabelShort + " over with its cold eye, the way the broker must have looked over everything that came across the counter, and priced them at " + ((int)w).ToString() + " silver for what they had on and about them. " + (m < 1f ? "Not worth its trouble: it will hardly look at them." : m > 1f ? "It wants that: it will be watching for them." : "Worth a look, no more."), new LookTargets(d), m > 1f ? MessageTypeDefOf.ThreatSmall : MessageTypeDefOf.NeutralEvent, false);
            }
            return m;
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // The broker's keys from the drowned pawnshop, at home (round 969): every evening at LockHour they lock up, and
    // everyone awake in their room is glad of it; and every GiftDays days somebody, nobody, comes back for something and
    // leaves the money on the hook, GiftMin to GiftMax silver.
    public class Building_PitHomeKeys : Building
    {
        public const int LockHour = 22, GiftDays = 15, GiftMin = 20, GiftMax = 60;
        int lastDay = -1, evenings, lastGiftDay = -1, gifts;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeKeysDay", -1);
            Scribe_Values.Look(ref evenings, "osHomeKeysEvenings", 0);
            Scribe_Values.Look(ref lastGiftDay, "osHomeKeysGiftDay", -1);
            Scribe_Values.Look(ref gifts, "osHomeKeysGifts", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != LockHour) return;
                lastDay = day;
                evenings++;
                if (lastGiftDay < 0) lastGiftDay = day;
                if (day - lastGiftDay >= GiftDays)
                {
                    lastGiftDay = day;
                    gifts++;
                    int n = Rand.RangeInclusive(GiftMin, GiftMax);
                    Thing coins = ThingMaker.MakeThing(ThingDefOf.Silver);
                    coins.stackCount = n;
                    GenPlace.TryPlaceThing(coins, Position, Map, ThingPlaceMode.Near);
                    Messages.Message("Somebody, nobody, came back for something in the night, and left the money on the hook by the broker's keys from the drowned pawnshop: " + n + " silver, and a pledge ticket marked REDEEMED.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                }
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                var there = new List<string>();
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    PitThoughts.Give(p, "OS_PitThought_LockedUp");
                    there.Add(p.LabelShort);
                }
                MoteMaker.ThrowText(DrawPos, Map, "*click*", 4f);
                if (there.Count > 0) Messages.Message("The broker's keys from the drowned pawnshop locked up for the night, as they do, click, and " + string.Join(", ", there.ToArray()) + " heard them, and felt that everything was where it should be.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the broker's keys: " + e, 81237012); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string mine = "Evenings they have locked up: " + evenings + "\nTimes somebody has come back for something: " + gifts;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
