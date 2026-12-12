// THE DROWNED TOWN HALL (round 1000), a stratum below the unbottom. A town hall sunk whole: a council chamber with a
// horseshoe of benches round the mayor's chair, the mayor's parlour, a register office, a balcony hung with bunting,
// oak parquet (OS_PitTownHallParquet), and in the porch a glass-fronted noticeboard (OS_PitFeature_Noticeboard) with
// every notice still pinned up and none of them read out. Up the stairs the town clock, stopped. By day stamp peccaries,
// ballot wild dogs and bunting bee-eaters; at night ribbon coatis, minute secretary birds, and the mayor mandrill,
// which hunts. Very rarely the chain-of-office deinotherium.
// Redesign 37 (9 Dec): these were a crab, a snail, a jelly, an eel, a cuttle, a shark and a whale. The defNames stay.
//  - A NOTICE READ OUT (round 1000). A diver who stands at a noticeboard (within Reach) NoticeLooks looks, once a dive
//    each (postedBy), reads out one of Notices, one the colony has not read out yet if any (PitLog.noticesRead), for
//    whoever it was for. NoticeJoy recreation and OS_PitThought_NoticeRead (+3). The first notice the colony ever reads
//    out, the stopped clock up the stairs strikes once.
//  - THE COUNCIL VOTES (round 1001). A diver within VoteReach of a ballot wild dog, with something hunting on the layer,
//    calls a vote on the motion that the hunt be adjourned. The ayes are every diver standing on the layer and every
//    ballot wild dog within VoteCount of the one who called it (each dog is a ballot: a painted dog pack votes by sneezing); the noes are everything hunting.
//    If the ayes have it, every hunter on the layer is adjourned (RecoverFromState) and the vote is done for the dive
//    (voteCast). If the noes have it, the motion falls, and it cannot be called again for VoteCool ticks (voteAt).
//  - APPROVED (round 1002). A stamp peccary within StampReach of a diver, once a dive each diver (stampedBy), brings its
//    flat snout down on the back of their hand, thump, and leaves APPROVED there in red: OS_PitApproved for a while, and
//    OS_PitThought_Approved (+2). The mayor mandrill respects the town's own stamp: it will not start on a diver who is
//    approved (Approved, a per-pair skip in PitHunt). Other hunters do not care about stamps.
//  - The ribbon (round 1003). The ribbon coati lies across a doorway, its banded tail across the threshold, as if waiting for somebody important. The first
//    standing diver of a dive to come within RibbonReach of one cuts it (ribbonCut): snip, the coati jumps up and
//    stands stock-still for RibbonHush ticks, and the whole drowned town applauds. Every diver on the layer gets RibbonJoy and
//    OS_PitThought_Ribbon (stage 1, +4, for the one who cut it; stage 0, +2, for the rest), and while the applause lasts
//    (applauseUntil) no hunt starts (Applause, a hush in PitHunt).
//  - The minutes (round 1004). Once a dive (minutesRead), when a standing diver comes within MinutesReach of a minute
//    secretary bird and there is any business on the record (notices read, the vote, stamps, the ribbon), the bird reads
//    back the minutes of the dive: one message listing everything, then MinutesJoy for each item (up to MinutesJoyMax)
//    for every diver on the layer, and OS_PitThought_Minutes (stage 0, +2; stage 1, +4, when there were three items
//    or more: a good meeting).
//  - The town clock (round 1005). A diver who has read out a notice (postedBy) and stays by a noticeboard for
//    WindLooks checks (windNear) goes up the stairs and winds the stopped town clock, once a dive (clockWound):
//    OS_PitThought_WoundClock (+3). From then on, at the turn of every hour (clockHour), the clock strikes the hour,
//    and every hunter on the layer stops to count the strokes: stunned StrokeStun ticks a stroke (twelve at noon and
//    midnight).
//  - The fete (round 1006). At PartyHour, once a dive (buntingParty), if any bunting bee-eater is alive on the layer, the
//    bunting goes up across the square and the drowned town holds its fete: every awake diver on the layer joins in,
//    PartyJoy recreation and PartyFood off the trestle tables, and OS_PitThought_Fete (stage 0, +3; stage 1, +5, "a
//    proper do", when PartyCrowd or more divers are there to share it).
//  - The chain-of-office deinotherium (round 1007). The first time in a dive a standing diver comes within WhaleReach of it
//    (chainSeen), it goes over the town hall with its great gold chain of office swinging, and every notice in
//    the porch comes loose: every diver on the layer catches one and reads it out (Pick, the log, NoticeJoy,
//    OS_PitThought_NoticeRead, and they count as having read one, postedBy, so they can wind the clock). And the mayor
//    mandrill, seeing the chain, bows its face as a mayor doffs a hat: every mayor mandrill on the layer stops hunting (RecoverFromState).
//  - The register (round 1008). A diver still stamped APPROVED (OS_PitApproved) who comes within Reach of a noticeboard
//    signs the town's visitors' register that lies open on the shelf under it, once ever each diver (PitLog.registerIds;
//    their names in PitLog.registerNames, kept for the finale). SignJoy and OS_PitThought_Signed (+2), and the message
//    reads out the names already above theirs, from earlier dives.
//  - The freedom of the town (round 1009, the finale). When every notice has been read out (PitLog.noticesRead reaches
//    Notices.Length), the next time divers are on the layer the drowned town gives them the freedom of the town: every
//    hunter on the layer recovers, every diver there has their recreation filled, every colonist has
//    OS_PitThought_FreedomOfTheTown (+6 there, +3 at home), and the letter reads out the register's names as the
//    freemen of the town. The town clock from the tower is given to one of them, minified, as OS_PitHomeTownClock
//    (Building_PitHomeTownClock: at NoonHour every day it strikes twelve, and every awake colonist in its room has
//    OS_PitThought_Noon, +3 for those whose names are in the register and +2 for the rest). Then the town hall is
//    closed (PitLog.townHallClosed; Closed, a hush in PitHunt). ErrorOnce 81224276.
//  - Points of order (round 1521). Once a dive (pointOfOrder), after a motion to adjourn the hunt has fallen and none
//    has been carried, when a standing diver comes within MinutesReach of a minute secretary bird while something is
//    hunting on the layer and at least one hunter is further than PresentReach from the bird, the bird raises a point
//    of order: members not present in the chamber may not vote. The vote is taken again at once: the ayes as before
//    (every standing diver, and ballot wild dogs within VoteCount of the bird), the noes only the hunters present. If
//    the ayes have it every hunter on the layer is adjourned (voteCast; pointOfOrder 2) and the diver has
//    OS_PitThought_PointOfOrder (+2); if not, the point is noted (pointOfOrder 1). The minutes record it either way.
//    Points of order go before the minutes in the tick, so a bird can raise one and then read it back. ErrorOnce 81237380.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitTownHall
    {
        public const string Key = "TownHall", BoardDef = "OS_PitFeature_Noticeboard", Floor = "OS_PitTownHallParquet", WhaleDef = "Fish_Pit_ChainOfOfficeWhale";
        public const float Reach = 2f, NoticeJoy = 0.15f, WhaleReach = 6f;
        public const int NoticeLooks = 2;
        public const string BallotDef = "Fish_Pit_BallotSnail";
        public const float VoteReach = 2f, VoteCount = 10f;
        public const int VoteCool = 2500;
        public const string StampDef = "Fish_Pit_StampCrab", ApprovedDef = "OS_PitApproved", MayorDef = "Fish_Pit_MayorShark";
        public const float StampReach = 1.9f;
        public const string RibbonDef = "Fish_Pit_RibbonEel";
        public const float RibbonReach = 1.9f, RibbonJoy = 0.1f;
        public const int RibbonHush = 1500;
        public const string MinutesDef = "Fish_Pit_MinuteCuttle";
        public const float MinutesReach = 2f, MinutesJoy = 0.05f, MinutesJoyMax = 0.25f;
        public const int WindLooks = 3, StrokeStun = 60;
        public const string BuntingDef = "Fish_Pit_BuntingJelly";
        public const int PartyHour = 14, PartyCrowd = 3;
        public const float SignJoy = 0.1f;
        public const string HomeDef = "OS_PitHomeTownClock";
        public const float PartyJoy = 0.2f, PartyFood = 0.15f;
        public const float PresentReach = 15f;

        // "what the notice was|who it was for": sixteen notices never read out.
        public static readonly string[] Notices =
        {
            "the opening of the new swimming baths|the whole town, admission one penny",
            "a lost dog, brown, answers to Biscuit|whoever had seen him, and somebody had",
            "the banns of marriage of a baker and a schoolteacher|anyone who knew any just cause, and nobody did",
            "the band concert in the park on Sunday|everybody, weather permitting",
            "the new bus to the next town|those who had never been further than the next town",
            "a reward for a lost wedding ring|whoever found it in the sand",
            "the flower show, with a prize for the largest marrow|the gardeners, who had been growing it all year",
            "the closing of the old mine|the men who had worked it, with the council's thanks",
            "the street party at the end of the war|every street in the town, all on the same day",
            "the rates, to be paid by the end of the month|everybody, and nobody liked it",
            "the free library, open in the evenings|anyone who wanted to read",
            "the lifeboat appeal|the town, to buy a new boat, and they did",
            "the mayor's Christmas party for the children|every child in the town",
            "a meeting about the sea wall|the people along the front, who were worried about the water",
            "the freedom of the town for the old harbour master|the harbour master, at last",
            "the notice put up on the night the water came|nobody knows: the drawing pins are still there, and the paper is gone"
        };

        public static string What(int i) { string s = Notices[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string ForWhom(int i) { string s = Notices[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The last notice (the last of Notices) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Notices.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.noticesRead.Contains(What(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.townHallClosed && Known(fin) >= Ordinary) { Freedom(map, fin); return; }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BoardDef);
            if (def == null) return;
            List<Thing> boards = map.listerThings.ThingsOfDef(def);
            if (boards.Count == 0) return;
            if (!mem.voteCast) CouncilVotes(map, mem);
            Stamps(map, mem);
            if (!mem.ribbonCut) Ribbon(map, mem);
            if (mem.pointOfOrder == 0 && !mem.voteCast && mem.voteAt > 0) PointOfOrder(map, mem);
            if (!mem.minutesRead) Minutes(map, mem);
            if (!mem.buntingParty && GenLocalDate.HourOfDay(map) == PartyHour) Fete(map, mem);
            if (!mem.chainSeen) ChainWhale(map, mem);
            Register(map, boards);
            if (!mem.clockWound) WindClock(map, mem, boards);
            else Strike(map, mem);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.postedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(boards, p.Position, Reach);
                if (t == null) { mem.noticeNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.noticeNear.TryGetValue(p.thingIDNumber, out n);
                mem.noticeNear[p.thingIDNumber] = ++n;
                if (n < NoticeLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a drawing pin glints*", 3f); continue; }
                mem.noticeNear.Remove(p.thingIDNumber);
                mem.postedBy.Add(p.thingIDNumber);
                ReadOut(p, t, map);
            }
        }

        // ---------------------------------------------------------------- the freedom of the town (round 1009, the finale)
        static void Freedom(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.townHallClosed = true;
            if (!log.noticesRead.Contains(What(Notices.Length - 1))) log.noticesRead.Add(What(Notices.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitTownHall.Freedom: " + e, 81224276); } catch { } }
            }
            foreach (Pawn p in there) if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_FreedomOfTheTown", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            var names = new List<string>();
            foreach (Pawn p in there) names.Add(p.LabelShort);
            var freemen = new List<string>(log.registerNames);
            foreach (Pawn p in there) if (!freemen.Contains(p.LabelShort)) freemen.Add(p.LabelShort);
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*the freedom of the town*", 6f);
            Find.LetterStack.ReceiveLetter("The freedom of the town", col + " has read out every notice on the noticeboards of the drowned town hall now, from the new swimming baths to the meeting about the sea wall, every one of them pinned up and never read, and every one of them heard at last.\n\nAll but the last, the one put up on the night the water came, whose paper was gone and only its drawing pins left. When " + names.ToCommaList(true) + " came down, it was back on the board, in fresh ink, and it said: the freedom of the town is hereby given to the following, and their names were all on it. " + freemen.ToCommaList(true) + ".\n\nThe town clock struck, all the way to twelve. The bunting bee-eaters lined up along the lines across the square, though it was not two o'clock. The stamp peccaries stamped every hand APPROVED, twice. The mayor mandrill bowed its bright face and kept it bowed, and sat down on the steps of the hall like an old man on a warm day, and did not hunt anyone. And up the stairs in the tower, the little clock that stood on the clockmaker's bench beside the great one, the one he set the town by, was off its bench, which somebody, nobody, put into " + by.LabelShort + "'s hands.\n\nAt home, at noon every day, it strikes twelve.\n\nThe town hall is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.townHallClosed;
        }

        // ---------------------------------------------------------------- the register (round 1008)
        static void Register(Map map, List<Thing> boards)
        {
            PitLog log = PitLog.Get;
            if (log == null) return;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(ApprovedDef);
            if (hd == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || log.registerIds.Contains(p.thingIDNumber)) continue;
                if (!p.health.hediffSet.HasHediff(hd)) continue;
                Thing t = Near(boards, p.Position, Reach);
                if (t == null) continue;
                List<string> above = new List<string>(log.registerNames);
                log.registerIds.Add(p.thingIDNumber);
                log.registerNames.Add(p.LabelShort);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += SignJoy;
                PitThoughts.Give(p, "OS_PitThought_Signed");
                MoteMaker.ThrowText(t.DrawPos, map, "*scratch, scratch*", 4f);
                string prior = above.Count == 0
                    ? " Theirs is the first name in it since the water came; above it, the page is empty all the way to the top."
                    : " Above theirs, in the same ink, from earlier dives: " + above.ToCommaList(true) + ".";
                Messages.Message(p.LabelShort + ", with APPROVED still red on the back of one hand, found the visitors' register of the drowned town hall lying open on the shelf under the noticeboards, with a pen on a string, and signed it." + prior + " The town will remember them. (" + log.registerNames.Count + " names in the register.)", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the chain-of-office deinotherium (round 1007)
        static void ChainWhale(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.chainSeen = true;
                PitLog log = PitLog.Get;
                var read = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.noticesRead.Contains(What(i));
                    if (isNew) log.noticesRead.Add(What(i));
                    if (!mem.postedBy.Contains(p.thingIDNumber)) mem.postedBy.Add(p.thingIDNumber);
                    read.Add(p.LabelShort + " read out " + What(i) + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += NoticeJoy;
                    PitThoughts.Give(p, "OS_PitThought_NoticeRead");
                }
                int hats = 0;
                foreach (Pawn m in PitLido.Alive(map, MayorDef))
                {
                    try { if (m.MentalState != null) { m.MentalState.RecoverFromState(); hats++; } }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitTownHall.ChainWhale: " + e, 81224275); } catch { } }
                    MoteMaker.ThrowText(m.DrawPos, map, "*bows*", 4f);
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*clink... clink...*", 6f);
                Messages.Message("The chain-of-office deinotherium went over the drowned town hall, slow and grand, its great gold chain of office swinging round its shoulders, link by link, and every notice in the porch came loose from its drawing pins and drifted down in its wake, and everyone down there caught one and read it out. " + string.Join("; ", read.ToArray()) + "." + (log != null ? " (" + Known(log) + " of " + Ordinary + " notices.)" : "") + (hats > 0 ? " And the mayor mandrill, seeing the chain go over, bowed its bright face as a mayor doffs a hat, and forgot all about the hunt." : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the fete (round 1006)
        static void Fete(Map map, PitMapMemory mem)
        {
            List<Pawn> bunting = PitLido.Alive(map, BuntingDef);
            if (bunting.Count == 0) return;
            List<Pawn> guests = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Awake()) guests.Add(p);
            if (guests.Count == 0) return;
            mem.buntingParty = true;
            int stage = guests.Count >= PartyCrowd ? 1 : 0;
            List<string> names = new List<string>();
            for (int i = 0; i < guests.Count; i++)
            {
                Pawn p = guests[i];
                names.Add(p.LabelShort);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += PartyJoy;
                if (p.needs != null && p.needs.food != null) p.needs.food.CurLevel += PartyFood;
                PitThoughts.Give(p, "OS_PitThought_Fete", stage);
                MoteMaker.ThrowText(p.DrawPos, map, "*hooray!*", 3f);
            }
            for (int i = 0; i < bunting.Count; i++) MoteMaker.ThrowText(bunting[i].DrawPos, map, "*flutter*", 3f);
            Messages.Message("Two o'clock: the bunting bee-eaters of the drowned town hall flew up and perched in long rows on the lines from lamp post to lamp post across the square, carmine on blue, and the drowned town held its fete, the one it never got to hold. Trestle tables, paste sandwiches, a tombola, a cake nobody baked. " + names.ToCommaList(true) + (guests.Count == 1 ? " was the only one there, and enjoyed it anyway." : " joined in.") + (stage == 1 ? " A proper do." : ""), new LookTargets(guests[0]), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the town clock (round 1005)
        static void WindClock(Map map, PitMapMemory mem, List<Thing> boards)
        {
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !mem.postedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(boards, p.Position, Reach);
                if (t == null) { mem.windNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.windNear.TryGetValue(p.thingIDNumber, out n);
                mem.windNear[p.thingIDNumber] = ++n;
                if (n < WindLooks) { if (n == 1) MoteMaker.ThrowText(t.DrawPos, map, "*tick... tock... tick... stops*", 3f); continue; }
                mem.windNear.Clear();
                mem.clockWound = true;
                mem.clockHour = GenLocalDate.HourOfDay(map);
                PitThoughts.Give(p, "OS_PitThought_WoundClock");
                MoteMaker.ThrowText(p.DrawPos, map, "*crrk, crrk, crrk*", 4f);
                Messages.Message(p.LabelShort + " went up the narrow stairs behind the noticeboards of the drowned town hall to the tower, found the big brass key still hanging on its nail, and wound the town clock that stopped on the night the water came. Crrk, crrk, crrk. It started at once, tick, tock, as if it had only been waiting. From now on, this dive, it will strike the hours, and everything that hunts in the town will stop to count the strokes.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        static void Strike(Map map, PitMapMemory mem)
        {
            int hour = GenLocalDate.HourOfDay(map);
            if (hour == mem.clockHour) return;
            mem.clockHour = hour;
            int strokes = hour % 12;
            if (strokes == 0) strokes = 12;
            List<Pawn> hunters = new List<Pawn>();
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
            for (int i = 0; i < hunters.Count; i++)
            {
                Pawn h = hunters[i];
                try { if (h.stances != null && h.stances.stunner != null) h.stances.stunner.StunFor(strokes * StrokeStun, null, false, false); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitTownHall.Strike: " + e, 81224274); } catch { } }
                MoteMaker.ThrowText(h.DrawPos, map, "*counts: " + strokes + "*", 3f);
            }
            if (hunters.Count > 0)
                Messages.Message("The town clock in the tower of the drowned town hall struck " + strokes + ". BONG. Everything that hunts in the town stopped where it was and counted the strokes, all " + strokes + " of them, before it remembered what it was doing.", new LookTargets(hunters[0]), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- the minutes (round 1004)
        static void Minutes(Map map, PitMapMemory mem)
        {
            List<Pawn> clerks = PitLido.Alive(map, MinutesDef);
            if (clerks.Count == 0) return;
            List<string> items = new List<string>();
            if (mem.postedBy.Count == 1) items.Add("one notice in the porch was read out at last");
            else if (mem.postedBy.Count > 1) items.Add(mem.postedBy.Count + " notices in the porch were read out at last");
            if (mem.pointOfOrder == 2) items.Add("a motion to adjourn the hunt fell, and on a point of order, that members not present may not vote, it was put again and carried");
            else
            {
                if (mem.voteCast) items.Add("the motion to adjourn the hunt was carried");
                else if (mem.voteAt > 0) items.Add("a motion to adjourn the hunt was put, and fell");
                if (mem.pointOfOrder == 1) items.Add("a point of order was raised, and noted");
            }
            if (mem.stampedBy.Count == 1) items.Add("one visitor was stamped APPROVED");
            else if (mem.stampedBy.Count > 1) items.Add(mem.stampedBy.Count + " visitors were stamped APPROVED");
            if (mem.ribbonCut) items.Add("a ribbon was cut, to applause");
            if (items.Count == 0) return;
            Pawn by = null, clerk = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                for (int i = 0; i < clerks.Count; i++) if (clerks[i].Position.InHorDistOf(p.Position, MinutesReach)) { clerk = clerks[i]; break; }
                if (clerk != null) { by = p; break; }
            }
            if (by == null) return;
            mem.minutesRead = true;
            float joy = MinutesJoy * items.Count;
            if (joy > MinutesJoyMax) joy = MinutesJoyMax;
            int stage = items.Count >= 3 ? 1 : 0;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += joy;
                PitThoughts.Give(p, "OS_PitThought_Minutes", stage);
            }
            MoteMaker.ThrowText(clerk.DrawPos, map, "*the minutes of the last meeting*", 5f);
            string list = "";
            for (int i = 0; i < items.Count; i++) list += "\n - " + items[i] + ";";
            Messages.Message("A minute secretary bird at the end of the table in the council chamber of the drowned town hall turned to " + by.LabelShort + ", took a quill from behind its head, and read back the minutes of the meeting so far:" + list + "\nand there being no other business, the record was signed. " + (stage == 1 ? "A good meeting." : "A short meeting."), new LookTargets(by), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- points of order (round 1521)
        static void PointOfOrder(Map map, PitMapMemory mem)
        {
            List<Pawn> clerks = PitLido.Alive(map, MinutesDef);
            if (clerks.Count == 0) return;
            Pawn by = null, clerk = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                for (int i = 0; i < clerks.Count; i++) if (clerks[i].Position.InHorDistOf(p.Position, MinutesReach)) { clerk = clerks[i]; break; }
                if (clerk != null) { by = p; break; }
            }
            if (by == null) return;
            var hunters = new List<Pawn>();
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
            if (hunters.Count == 0) return;
            int noes = 0, absent = 0;
            foreach (Pawn h in hunters) if (h.Position.InHorDistOf(clerk.Position, PresentReach)) noes++; else absent++;
            if (absent == 0) return;
            int ayes = 0;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) ayes++;
            foreach (Pawn s in PitLido.Alive(map, BallotDef)) if (s.Position.InHorDistOf(clerk.Position, VoteCount)) ayes++;
            MoteMaker.ThrowText(clerk.DrawPos, map, "*point of order*", 5f);
            string opening = "A minute secretary bird in the council chamber of the drowned town hall stood up very tall on its long legs as " + by.LabelShort + " came in, and raised a point of order on the motion that fell: the noes had been counted with members not present in the chamber, and members not present may not vote. The chair could not argue with that. The vote was taken again at once: ayes " + ayes + ", noes " + noes + ", and " + (absent == 1 ? "one member" : absent + " members") + " not present. ";
            if (ayes <= noes)
            {
                mem.pointOfOrder = 1;
                Messages.Message(opening + "The noes still have it. The motion falls again, and the point is noted in the minutes.", new LookTargets(clerk), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            mem.pointOfOrder = 2;
            mem.voteCast = true;
            int adjourned = 0;
            foreach (Pawn h in hunters)
            {
                try { if (h.MentalState != null) { h.MentalState.RecoverFromState(); adjourned++; } }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitTownHall.PointOfOrder: " + e, 81237380); } catch { } }
            }
            PitThoughts.Give(by, "OS_PitThought_PointOfOrder");
            MoteMaker.ThrowText(by.DrawPos, map, "*carried*", 4f);
            Messages.Message(opening + "The ayes have it. The hunt is adjourned: " + (adjourned == 1 ? "the one thing that was hunting" : "the " + adjourned + " things that were hunting") + " left off, present or not, and the secretary bird wrote it all down.", new LookTargets(by), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the ribbon (round 1003)
        static void Ribbon(Map map, PitMapMemory mem)
        {
            List<Pawn> eels = PitLido.Alive(map, RibbonDef);
            if (eels.Count == 0) return;
            Pawn by = null, eel = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                for (int i = 0; i < eels.Count; i++) if (eels[i].Position.InHorDistOf(p.Position, RibbonReach)) { eel = eels[i]; break; }
                if (eel != null) { by = p; break; }
            }
            if (by == null) return;
            mem.ribbonCut = true;
            mem.applauseUntil = Find.TickManager.TicksGame + RibbonHush;
            try { if (eel.stances != null && eel.stances.stunner != null) eel.stances.stunner.StunFor(RibbonHush, by, false, false); }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitTownHall.Ribbon: " + e, 81224273); } catch { } }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += RibbonJoy;
                PitThoughts.Give(p, "OS_PitThought_Ribbon", p == by ? 1 : 0);
            }
            MoteMaker.ThrowText(eel.DrawPos, map, "*snip*", 4f);
            MoteMaker.ThrowText(by.DrawPos, map, "*applause*", 5f);
            Messages.Message("A ribbon coati lay across a doorway of the drowned town hall, its long tail banded red and cream laid straight across the threshold, as if it had been waiting for somebody important to come along and cut it. " + by.LabelShort + " came along. Snip: the coati jumped up with its tail straight in the air and stood stock-still, and from every window and doorway of the drowned town came applause, from nobody, for a long time. While it lasts, nothing in the town hall will start a hunt.", new LookTargets(by), MessageTypeDefOf.PositiveEvent, false);
        }

        public static bool Applause(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && mem.applauseUntil > Find.TickManager.TicksGame;
        }

        // ---------------------------------------------------------------- approved (round 1002)
        static void Stamps(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(ApprovedDef);
            if (hd == null) return;
            List<Pawn> crabs = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.stampedBy.Contains(p.thingIDNumber)) continue;
                if (crabs == null) { crabs = PitLido.Alive(map, StampDef); if (crabs.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, StampReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                mem.stampedBy.Add(p.thingIDNumber);
                try { if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitTownHall.Stamps: " + e, 81224272); } catch { } }
                PitThoughts.Give(p, "OS_PitThought_Approved");
                MoteMaker.ThrowText(c.DrawPos, map, "*THUMP: APPROVED*", 4f);
                Messages.Message("A stamp peccary in the register office of the drowned town hall trotted up and brought its round flat snout down on the back of " + p.LabelShort + "'s hand, thump, and left APPROVED there in red ink, square and official. The mayor mandrill respects the town's own stamp: while it lasts, it will not start on " + p.LabelShort + ".", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public static bool Approved(Pawn d, Pawn f, Map map)
        {
            FishPawn fp = f as FishPawn;
            if (fp == null || fp.Fish == null || fp.Fish.defName != MayorDef || d == null || d.health == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(ApprovedDef);
            return hd != null && d.health.hediffSet.HasHediff(hd);
        }

        // ---------------------------------------------------------------- the council votes (round 1001)
        static bool Hunting(Pawn f)
        {
            return f != null && !f.Dead && f.Spawned && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        static void CouncilVotes(Map map, PitMapMemory mem)
        {
            int now = Find.TickManager.TicksGame;
            if (mem.voteAt > 0 && now - mem.voteAt < VoteCool) return;
            List<Pawn> snails = PitLido.Alive(map, BallotDef);
            if (snails.Count == 0) return;
            Pawn caller = null, at = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, VoteReach)) { at = snails[i]; break; }
                if (at != null) { caller = p; break; }
            }
            if (caller == null) return;
            var hunters = new List<Pawn>();
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
            if (hunters.Count == 0) return;
            mem.voteAt = now;
            int ayes = 0;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) ayes++;
            int ballots = 0;
            foreach (Pawn s in snails) if (s.Position.InHorDistOf(caller.Position, VoteCount)) ballots++;
            ayes += ballots;
            int noes = hunters.Count;
            MoteMaker.ThrowText(at.DrawPos, map, "*order, order*", 5f);
            if (ayes <= noes)
            {
                Messages.Message(caller.LabelShort + " called a vote in the council chamber of the drowned town hall, on the motion that the hunt be adjourned, and the ballot wild dogs trotted up to be counted, sneezing: ayes " + ayes + ", noes " + noes + ". The noes have it. The motion falls, and cannot be put again for a while. (More divers, or more ballot wild dogs near, would carry it.)", new LookTargets(caller), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            mem.voteCast = true;
            int adjourned = 0;
            foreach (Pawn h in hunters)
            {
                try { if (h.MentalState != null) { h.MentalState.RecoverFromState(); adjourned++; } }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitTownHall.CouncilVotes: " + e, 81224271); } catch { } }
            }
            Messages.Message(caller.LabelShort + " called a vote in the council chamber of the drowned town hall, on the motion that the hunt be adjourned, and the ballot wild dogs trotted up to be counted, sneezing: ayes " + ayes + ", noes " + noes + ". The ayes have it. The hunt is adjourned: " + (adjourned == 1 ? "the one thing that was hunting" : "the " + adjourned + " things that were hunting") + " left off and went out, as members do when the chair says so.", new LookTargets(caller), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- a notice read out (round 1000)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.noticesRead.Contains(What(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        static void ReadOut(Pawn p, Thing board, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.noticesRead.Count == 0;
            bool isNew = log != null && !log.noticesRead.Contains(What(i));
            if (isNew) log.noticesRead.Add(What(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += NoticeJoy;
            PitThoughts.Give(p, "OS_PitThought_NoticeRead");
            MoteMaker.ThrowText(board.DrawPos, map, "*hear ye*", 5f);
            Messages.Message(p.LabelShort + " opened the glass front of a noticeboard in the porch of the drowned town hall and took down a notice that was pinned up and never read out: " + What(i) + ", for " + ForWhom(i) + ". " + p.LabelShort + " read it out at last, loud and clear, into the empty porch, the way notices were read out on the steps." + (first ? " And up the stairs, in the tower, the town clock that stopped on the night the water came struck once, as if somebody had been waiting a long time for that." : "") + (isNew ? " (" + Known(log) + " of " + Ordinary + " notices.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // ---------------------------------------------------------------- the town clock, at home (round 1009)
    public class Building_PitHomeTownClock : Building
    {
        public const int NoonHour = 12;
        int lastDay = -1, noons;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeTownClockDay", -1);
            Scribe_Values.Look(ref noons, "osHomeTownClockNoons", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != NoonHour) return;
                lastDay = day;
                noons++;
                MoteMaker.ThrowText(DrawPos, Map, "*ding... (twelve times)*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                PitLog log = PitLog.Get;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    bool freeman = log != null && log.registerIds.Contains(p.thingIDNumber);
                    PitThoughts.Give(p, "OS_PitThought_Noon", freeman ? 1 : 0);
                }
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the town hall's clock: " + e, 81237016); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Noons it has struck: " + noons + (log != null ? "\nFreemen of the drowned town: " + log.registerNames.Count : "");
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
