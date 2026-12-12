// THE DROWNED RAILWAY STATION (round 720), a stratum below the unbottom. A railway station sunk whole under an iron
// and glass roof gone green: platforms off into the dark, a round clock stopped at a quarter to, benches, a tea room,
// and over every platform a departures board (OS_PitFeature_Departures) whose letters still turn over, clack-clack.
// By day porter jawfish carry lost things up and down, signal gurnards lie on the tracks, and whistle razorfish dart
// round the clock; at night coal tardigrades trundle out of the bunkers, tail-lamp glowworms creep along the rails, and
// the guard swordfish walks the platforms and hunts any diver without a ticket. Very rarely the night mail comes in, a
// chain of comb jellies lit like a train.
//  - THE TRAIN (round 720). Each dive has an hour the train comes in (trainHour, from TrainFrom to TrainTo). A diver
//    who stands under a departures board (within Reach) ReadLooks looks reads it, once a dive each: it tells the hour.
//    At that hour the train comes in, once a dive (trainCame): a letter; and every diver standing on a platform, within
//    Platform of a board, sees it ("saw the drowned train come in", +4).
//  - TICKETS, PLEASE (round 721). By day a porter jawfish hands a platform ticket (OS_PitPlatformTicket) to a diver who
//    stands beside it (within Reach) PorterLooks looks, once a dive each, taking Fare silver if the diver carries it and
//    waving them through on trust if not. At night the guard swordfish checks tickets (Ticketed, from PitHunt): a diver
//    carrying one has it punched, used up, the first time the guard would have hunted them, and the guard leaves them
//    be for the rest of that dive (punched). Without one, it hunts as before.
//  - THE TEA ROOM (round 722). At TeaHour (four o'clock), once a dive (teaUp), the shutters of the tea room go up: a
//    message, and every diver on a platform (within Platform of a board) gets "tea at the drowned station" (+3). At
//    home, a whistle razorfish in stock by the sushi bar (Kettle, a sushi bar review hook) whistles like a kettle: KettleStars.
//  - THE FARE DODGER (round 1570, Dodger, from Ticketed). A diver with no ticket for the line but a red fair ticket from
//    the drowned fairground holds that up to the guard swordfish instead; it is punched (used up), the guard leaves them
//    be for the dive, and they have "dodged the fare" (+3). Once in a diver's life (PitLog.fareDodgers): after that the
//    guard knows the face and hunts them as anyone (a message once a dive, mem.fareSpotted).
//  - THE NIGHT MAIL (round 723). Butchered, the night mail gives a sack of drowned post (the post office's mailbag,
//    OS_PitMailbag) and a season ticket (OS_PitSeasonTicket, PitKeepsakes): carried down, the guard swordfish lets its
//    holder by every dive, and never punches it.
//  - ALL ABOARD (round 724). When the train comes in, a diver on a platform with a ticket gets on: a platform ticket
//    is used up, a season ticket is not. The train takes them out into the dark and sets them down at the far end of
//    the station (the departures board furthest from where they got on), with a souvenir snow globe from a place
//    nobody has heard of (OS_PitSouvenirGlobe, CompPitSouvenir: the place and the rider) and "rode the drowned train"
//    (+6) instead of only seeing it.
//  - EVER-COAL (round 725). A coal tardigrade, butchered, gives a lump of ever-coal (OS_PitEverCoal, PitKeepsakes): an
//    ember from the station's bunkers that never goes out. Set down at home it glows ember-orange and warms the room
//    to 21C (vanilla CompGlower and CompHeatPusher on an item; no code).
//  - THE LINE IS CLEAR (round 726). A signal gurnard lies on the tracks at danger, red spots up. A diver who crouches
//    beside one (within Reach) SignalLooks looks turns it over, once a dive (signalGreen): its underside is pale green,
//    the line is clear, and if the train has not come and is not due within the hour, it is brought forward to the
//    next hour (the boards turn over to say so).
//  - THE NIGHT MAIL (round 1458, Signal, Mail). With one signal gurnard already turned green (firstRay), a diver who
//    turns over a second one the same way sets the road for another train (mailSet): at the next hour (mailHour) the
//    night mail comes through without stopping, once a dive (mailCame): every diver on a platform "saw the night mail
//    go through" (+3), and a mailbag is thrown off onto the platform as it passes (OS_PitMailbag).
//  - HOLD THE TRAIN (round 1456, Hold). In the hour the train is in, a diver beside a whistle razorfish (within Reach)
//    gets it to whistle the guard's whistle backwards, once a dive (trainHeld): the train waits with its doors open
//    until the end of the next hour. Any diver who comes onto a platform while it waits and has not already seen it
//    (trainSeen) sees it, or with a ticket gets on and rides; then, the hour out, the doors shut and it goes (heldGone).
//  - THE END OF THE LINE (round 1436, Trips, CompPitLineMap). The map of the drowned line within the sushi bar's stock
//    radius has diners planning trips (TripStars, a review hook). And once the ninth snow globe has come (PitLog.globesSet),
//    the circle with no name at the end of the line has one: the colony's (the map's inspect line says so).
//  - THE STATION CAT AT HOME (round 1435, CatHour). Hourly (from PitBottles), the station cat (PitLog.stationCatId; on
//    an old save, the colony's cat with one of CatNames) does what station cats did. Of an evening (CoalFrom on), if
//    there is ever-coal on its map, it goes and sits by it ("*purr*"), the way it sat by the waiting-room stove. And a
//    wild rat on its map within RatReach of it is caught ("*pounce*"; a message the first time, PitLog.catRatTold).
//    The cat knows the train (Door, CatBoard): on a dive to the drowned station, in the hour before the train is due
//    (or the hour itself) the cat at home gets up and goes to sit inside the colony's front door (a door of ours with
//    outdoors on one side, the nearest to the trade drop spot) and waits there DoorWait, and a message gives the train's
//    hour, once a dive (catWaited). And once ever (PitLog.catBoard), the first departures board read after the cat came
//    home shows a line first: PLATFORM 9, (the cat's name), ON TIME; the reader gets "PLATFORM 9" (+2).
//  - THE FULL SET (round 1434, Globes). Hourly (from PitBottles): snow globes from all eight of Places in one room at
//    home are the full set, once ever (PitLog.globesSet): a ninth globe turns up among them, from a place everybody
//    has heard of, the colony's own name, with a tiny colony inside it; "a present from everywhere" (+3) for everyone
//    on that map, and a letter.
//  - THE TAIL LAMP (round 1433, CompPitTailLamp). A tail-lamp glowworm butchered leaves its lamp (OS_PitTailLamp,
//    PitKeepsakes), a little red railway tail lamp that glows dimly wherever it is set down. While anything hostile is
//    a threat on its map it flares bright red, over and over ("*RED*"), and the first time in each raid a message says
//    the lamp has gone red: the last carriage's lamp, saying something is coming down the line.
//  - LOST LUGGAGE (round 727). At night, a diver who keeps beside a tail-lamp glowworm (within Reach) LampLooks looks
//    follows its little red lamp down the line to the lost luggage, once a dive (trunkFound): a steamer trunk
//    (OS_PitLostTrunk) set down by the snail. Opened at home (CompUseEffect_PitTrunk): silver, an old coat or hat or
//    shirt, a platform ticket or two, and sometimes a snow globe from somewhere nobody has heard of.
//  - THE STATION CAT (round 728). Once ever (PitLog.stationCat), when the train comes in, CatOdds: somebody does get
//    off, a small tabby cat, quite dry, which walks up to the nearest diver as if it had been expecting them and joins
//    the colony, tame, named one of CatNames. It turns up at home (the trade drop spot), not on the layer.
//  - TRAINSPOTTING (round 729, the finale). Every place a diver reads off a departures board, or rides the train to,
//    is spotted (PitLog.stationsSeen); boards lean to places not yet spotted (UnseenOdds). When all of Places are
//    spotted, once ever (lineDone): a letter, "every station on the drowned line" (+5) for every colonist, and a framed
//    map of the drowned line (OS_PitLineMap, minified, beside the one who spotted the last) to hang at home.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitStation
    {
        public const string Key = "Station", BoardDef = "OS_PitFeature_Departures", MailDef = "Fish_Pit_NightMail";
        public const string TicketDef = "OS_PitPlatformTicket", PorterDef = "Fish_Pit_PorterCrab", GuardDef = "Fish_Pit_GuardShark";
        public const int PorterLooks = 2, Fare = 5, TeaHour = 16;
        public const string SignalDef = "Fish_Pit_SignalRay", LampDef = "Fish_Pit_TailLampSnail", TrunkDef = "OS_PitLostTrunk";
        public const string TailLampDef = "OS_PitTailLamp";
        public const int LampLooks = 3;
        public const float CatOdds = 0.4f, UnseenOdds = 0.6f;
        public const string LineMapDef = "OS_PitLineMap";
        static readonly string[] CatNames = { "Clackers", "Platform", "Ticket", "Whistle", "Quarter-to", "Sidings", "Guard", "Express" };
        public const int SignalLooks = 2;
        public const string SeasonDef = "OS_PitSeasonTicket", GlobeDef = "OS_PitSouvenirGlobe", CoalDef = "OS_PitEverCoal";
        public const string WhistleDef = "Fish_Pit_WhistleFish";
        public const float KettleStars = 0.1f;
        public const float Reach = 2f, Platform = 5f;
        public const int ReadLooks = 2, TrainFrom = 6, TrainTo = 22;
        static readonly string[] Places = { "Lowmarsh", "Saltings Halt", "Fathom Junction", "Undertown", "Bellwether", "Kelp Street", "the Sunken Quay", "Grey Haven Sidings" };

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            if (mem.trainHour < 0) mem.trainHour = Rand.Range(TrainFrom, TrainTo);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BoardDef);
            if (def == null) return;
            List<Thing> boards = map.listerThings.ThingsOfDef(def);
            if (boards.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.boardRead.Contains(p.thingIDNumber)) continue;
                Thing board = Near(boards, p.Position, Reach);
                if (board == null) { mem.boardReading.Remove(p.thingIDNumber); continue; }
                int n;
                mem.boardReading.TryGetValue(p.thingIDNumber, out n);
                mem.boardReading[p.thingIDNumber] = ++n;
                if (n < ReadLooks) { MoteMaker.ThrowText(board.DrawPos, map, "*clack-clack*", 2f); continue; }
                mem.boardReading.Remove(p.thingIDNumber);
                mem.boardRead.Add(p.thingIDNumber);
                int now = GenLocalDate.HourOfDay(map);
                try { CatBoard(p, map, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the cat on the departures board: " + e, 81237191); }
                string place = Pick();
                Messages.Message(p.LabelShort + " has stood under a departures board in the drowned railway station while its letters turned over, clack-clack, and settled: " + place.ToUpper() + ", " + Hour(mem.trainHour) + ", ON TIME." + (mem.trainCame ? " It has been and gone." : mem.trainHour == now ? " That's now." : ""), new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                try { Spot(p, map, place); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] trainspotting: " + e, 81224118); }
            }
            Porters(map, mem);
            if (!mem.signalGreen || !mem.mailSet) Signal(map, mem, boards);
            if (mem.mailSet && !mem.mailCame && GenLocalDate.HourOfDay(map) == mem.mailHour)
            {
                mem.mailCame = true;
                try { Mail(map, boards); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the night mail going through: " + e, 81237138); }
            }
            if (!mem.trunkFound) Luggage(map, mem);
            if (!mem.teaUp && GenLocalDate.HourOfDay(map) == TeaHour)
            {
                mem.teaUp = true;
                Tea(map, boards);
            }
            if (!mem.trainCame && GenLocalDate.HourOfDay(map) == mem.trainHour)
            {
                mem.trainCame = true;
                Train(map, boards);
            }
            if (mem.trainCame && !mem.heldGone)
            {
                try { Hold(map, mem, boards); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] holding the drowned train: " + e, 81237136); }
            }
        }

        // ---------------------------------------------------------------- the night mail (round 1458)
        static void Mail(Map map, List<Thing> boards)
        {
            var saw = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || Near(boards, p.Position, Platform) == null) continue;
                saw.Add(p);
                PitThoughts.Give(p, "OS_PitThought_NightMail");
            }
            Thing at = saw.Count > 0 ? Near(boards, saw[0].Position, Platform) : boards[Rand.Range(0, boards.Count)];
            Thing bag = null;
            ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(PitPost.BagDef);
            if (bd != null)
            {
                bag = ThingMaker.MakeThing(bd);
                if (!GenPlace.TryPlaceThing(bag, at.Position, map, ThingPlaceMode.Near)) bag = null;
            }
            for (int i = 0; i < boards.Count; i++) MoteMaker.ThrowText(boards[i].DrawPos, map, "*WHOOSH*", 4f);
            Find.LetterStack.ReceiveLetter("The night mail", "Both signals at clear, and at " + Hour(GenLocalDate.HourOfDay(map)) + " it came through the drowned railway station without stopping: the night mail, a long chain of lit carriages with no engine, glowing blue-white from end to end, sorting-van windows going by full of hands sorting letters, very fast, and gone into the dark at the far end before anybody could say so." + (bag != null ? "\n\nAs it went by, a door slid open and something was thrown out onto the platform, THUMP: a mailbag, wet through, tied at the neck." : "") + (saw.Count > 0 ? "\n\n" + Names(saw) + (saw.Count == 1 ? " was" : " were") + " on the platform and felt the wind of it." : ""), LetterDefOf.PositiveEvent, bag != null ? new LookTargets(bag) : new LookTargets(at));
        }

        // ---------------------------------------------------------------- hold the train (round 1456)
        static void Hold(Map map, PitMapMemory mem, List<Thing> boards)
        {
            int h = GenLocalDate.HourOfDay(map);
            if (!mem.trainHeld)
            {
                if (h != mem.trainHour) { mem.heldGone = true; return; }
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Downed) continue;
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
                    {
                        FishPawn f = a as FishPawn;
                        if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != WhistleDef) continue;
                        if (!f.Position.InHorDistOf(p.Position, Reach)) continue;
                        mem.trainHeld = true;
                        MoteMaker.ThrowText(f.DrawPos, map, "*EEWHP*", 4f);
                        Messages.Message(p.LabelShort + " got a whistle razorfish to whistle while the drowned train stood at the platform, and it whistled the guard's whistle backwards, EEWHP. Up and down the train the doors that had begun to close slid open again, and stayed open. It will wait for the hour.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                        return;
                    }
                }
                return;
            }
            if (h != mem.trainHour && h != (mem.trainHour + 1) % 24)
            {
                mem.heldGone = true;
                for (int i = 0; i < boards.Count; i++) MoteMaker.ThrowText(boards[i].DrawPos, map, "*toot toot*", 4f);
                Messages.Message("The doors of the drowned train slid shut all along it, and a whistle went, the right way round this time, and it pulled out into the dark.", new LookTargets(boards[0]), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.trainSeen.Contains(p.thingIDNumber) || Near(boards, p.Position, Platform) == null) continue;
                mem.trainSeen.Add(p.thingIDNumber);
                bool rode = false;
                if (Board(p))
                {
                    try { rode = Ride(p, map, boards); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a ride on the drowned train: " + e, 81224115); }
                }
                if (!rode) PitThoughts.Give(p, "OS_PitThought_Train");
                Messages.Message(rode ? p.LabelShort + " came running down the platform while the drowned train waited with its doors open, showed a ticket, and got on; and it took them out into the dark and set them down at the far end of the station, with a souvenir." : p.LabelShort + " came onto the platform while the drowned train was still waiting there, every window lit, the doors open, and stood and looked at it for a long time.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- tickets, please (round 721)
        static void Porters(Map map, PitMapMemory mem)
        {
            ThingDef ticket = DefDatabase<ThingDef>.GetNamedSilentFail(TicketDef);
            if (ticket == null) return;
            var porters = new List<Pawn>();
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == PorterDef) porters.Add(f);
            }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.inventory == null || mem.ticketGiven.Contains(p.thingIDNumber)) continue;
                Pawn porter = null;
                for (int i = 0; i < porters.Count; i++) if (porters[i].Position.InHorDistOf(p.Position, Reach)) { porter = porters[i]; break; }
                if (porter == null) { mem.porterNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.porterNear.TryGetValue(p.thingIDNumber, out n);
                mem.porterNear[p.thingIDNumber] = ++n;
                if (n < PorterLooks) continue;
                mem.porterNear.Remove(p.thingIDNumber);
                mem.ticketGiven.Add(p.thingIDNumber);
                bool paid = Pay(p);
                Thing t = ThingMaker.MakeThing(ticket);
                if (!p.inventory.innerContainer.TryAdd(t)) { GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near); }
                MoteMaker.ThrowText(porter.DrawPos, map, "*clip*", 3f);
                Messages.Message("A porter jawfish on the platform of the drowned railway station has come up with a platform ticket in its jaws and held it out to " + p.LabelShort + (paid ? ", and taken " + Fare + " silver for it in exchange." : ", and, " + p.LabelShort + " having no silver on them, waved them through on trust.") + " The guard swordfish checks tickets at night.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        static bool Pay(Pawn p)
        {
            ThingOwner held = p.inventory.innerContainer;
            for (int i = 0; i < held.Count; i++)
            {
                if (held[i].def != ThingDefOf.Silver || held[i].stackCount < Fare) continue;
                held[i].SplitOff(Fare).Destroy(DestroyMode.Vanish);
                return true;
            }
            return false;
        }

        // From PitHunt: the guard swordfish does not turn on a diver whose ticket it has punched this dive, and punches one
        // (using it up) the first time it would have.
        public static bool Ticketed(Pawn d, FishPawn f, Map map)
        {
            if (f == null || f.Fish == null || f.Fish.defName != GuardDef || d == null || d.inventory == null) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return false;
            if (mem.punched.Contains(d.thingIDNumber)) return true;
            ThingOwner held = d.inventory.innerContainer;
            for (int i = 0; i < held.Count; i++)
            {
                if (held[i].def.defName != SeasonDef) continue;
                mem.punched.Add(d.thingIDNumber);
                MoteMaker.ThrowText(f.DrawPos, map, "*season ticket, sir*", 4f);
                Messages.Message("The guard swordfish has come gliding along the platform at " + d.LabelShort + ", and " + d.LabelShort + " showed it the gold-edged season ticket from the night mail, and it dipped its great sword, the way a guard touches his cap, and went on by without punching it. It will leave them be for the rest of this dive.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
                return true;
            }
            for (int i = 0; i < held.Count; i++)
            {
                if (held[i].def.defName != TicketDef) continue;
                held[i].SplitOff(1).Destroy(DestroyMode.Vanish);
                mem.punched.Add(d.thingIDNumber);
                MoteMaker.ThrowText(f.DrawPos, map, "*tickets, please*", 4f);
                Messages.Message("The guard swordfish has come gliding along the platform at " + d.LabelShort + ", stopped, and looked at them, and " + d.LabelShort + " held up a platform ticket. It punched it, click, with the tip of its sword, and went on by. It will leave them be for the rest of this dive.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
                return true;
            }
            try { return Dodger(d, f, map, mem, held); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the fare dodger: " + e, 81237622); }
            return false;
        }

        // THE FARE DODGER (round 1570). A diver with no ticket for the drowned line but a red fair ticket from the drowned
        // fairground (PitFair.TicketDef) in their pack holds that up instead, and the guard swordfish, which has never been
        // to the fair, punches it and lets them by for the dive, the same as a platform ticket: the fair ticket is used up,
        // and they have "dodged the fare" (+3). It works once in a diver's life (PitLog.fareDodgers). The next time the
        // guard looks at the ticket and then at them, remembers the face, and hunts them as it would anyone; a message
        // says so once a dive (mem.fareSpotted), and the fair ticket stays in the pack.
        static bool Dodger(Pawn d, FishPawn f, Map map, PitMapMemory mem, ThingOwner held)
        {
            PitLog log = PitLog.Get;
            if (log == null) return false;
            Thing fair = null;
            for (int i = 0; i < held.Count; i++) if (held[i].def.defName == PitFair.TicketDef) { fair = held[i]; break; }
            if (fair == null) return false;
            if (log.fareDodgers.Contains(d.thingIDNumber))
            {
                if (mem.fareSpotted.Contains(d.thingIDNumber)) return false;
                mem.fareSpotted.Add(d.thingIDNumber);
                MoteMaker.ThrowText(f.DrawPos, map, "*not again*", 4f);
                Messages.Message("The guard swordfish has come gliding along the platform at " + d.LabelShort + ", and " + d.LabelShort + " held up a red fair ticket from the drowned fairground again, ADMIT ONE, and the guard looked at it, and then at " + d.LabelShort + ", for a long moment. It knows that face. It is not having it twice.", new LookTargets(d), MessageTypeDefOf.NegativeEvent, false);
                return false;
            }
            fair.SplitOff(1).Destroy(DestroyMode.Vanish);
            log.fareDodgers.Add(d.thingIDNumber);
            mem.punched.Add(d.thingIDNumber);
            PitThoughts.Give(d, "OS_PitThought_FareDodger");
            MoteMaker.ThrowText(f.DrawPos, map, "*...very good*", 4f);
            Messages.Message("The guard swordfish has come gliding along the platform at " + d.LabelShort + ", stopped, and looked at them, and " + d.LabelShort + ", who has no ticket for the drowned line, held up a red one from the drowned fairground instead, ADMIT ONE, with a thumb over the word FAIR. The guard looked at it a long time. Then it punched it, click, and went on by. It will leave them be for the rest of this dive. It will remember them, though.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        // ---------------------------------------------------------------- the line is clear (round 726)
        static void Signal(Map map, PitMapMemory mem, List<Thing> boards)
        {
            var rays = new List<Pawn>();
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == SignalDef && f.thingIDNumber != mem.firstRay) rays.Add(f);
            }
            if (rays.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Pawn ray = null;
                for (int i = 0; i < rays.Count; i++) if (rays[i].Position.InHorDistOf(p.Position, Reach)) { ray = rays[i]; break; }
                if (ray == null) { mem.signalNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.signalNear.TryGetValue(p.thingIDNumber, out n);
                mem.signalNear[p.thingIDNumber] = ++n;
                if (n < SignalLooks) continue;
                mem.signalNear.Clear();
                MoteMaker.ThrowText(ray.DrawPos, map, "*clunk* GREEN", 4f);
                int now = GenLocalDate.HourOfDay(map);
                if (mem.signalGreen)
                {
                    mem.mailSet = true;
                    mem.mailHour = (now + 1) % 24;
                    Messages.Message(p.LabelShort + " has turned over a second signal gurnard on the tracks of the drowned railway station, green side up, so that two signals stand at clear. Somewhere far off down the line a bell rang twice in a signal box nobody has worked in for a hundred years: something else is coming through, at " + Hour(mem.mailHour) + ".", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
                mem.signalGreen = true;
                mem.firstRay = ray.thingIDNumber;
                string after;
                if (mem.trainCame) after = " But the train has been and gone today.";
                else if (mem.trainHour <= now + 1) after = " The train is due within the hour anyway.";
                else
                {
                    mem.trainHour = now + 1;
                    after = " All along the platforms the departures boards turned over, clack-clack-clack: the train is coming early, at " + Hour(mem.trainHour) + ".";
                    for (int i = 0; i < boards.Count; i++) MoteMaker.ThrowText(boards[i].DrawPos, map, Hour(mem.trainHour), 4f);
                }
                Messages.Message(p.LabelShort + " has crouched by a signal gurnard lying across the tracks of the drowned railway station at danger, red spots up, and turned it over, the way a signalman pulls a lever: its underside is pale green. The line is clear." + after, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- lost luggage (round 727)
        static void Luggage(Map map, PitMapMemory mem)
        {
            ThingDef trunk = DefDatabase<ThingDef>.GetNamedSilentFail(TrunkDef);
            if (trunk == null) return;
            var snails = new List<Pawn>();
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == LampDef) snails.Add(f);
            }
            if (snails.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Pawn snail = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, Reach)) { snail = snails[i]; break; }
                if (snail == null) { mem.lampFollow.Remove(p.thingIDNumber); continue; }
                int n;
                mem.lampFollow.TryGetValue(p.thingIDNumber, out n);
                mem.lampFollow[p.thingIDNumber] = ++n;
                if (n < LampLooks) { if (Rand.Chance(0.5f)) MoteMaker.ThrowText(snail.DrawPos, map, "*a little red light*", 2f); continue; }
                mem.lampFollow.Clear();
                mem.trunkFound = true;
                Thing t = ThingMaker.MakeThing(trunk);
                GenPlace.TryPlaceThing(t, snail.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(t.DrawPos, map, "*LEFT LUGGAGE*", 4f);
                Messages.Message(p.LabelShort + " has followed a tail-lamp glowworm's little red light down the line in the dark, slowly, the way the last carriage's lamp goes away down a line, past the end of the platforms, to a siding, and a heap of drowned luggage, and on top of it a steamer trunk with a brown paper label: LEFT LUGGAGE, UNCLAIMED. Bring it home and open it.", new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the tea room (round 722)
        static void Tea(Map map, List<Thing> boards)
        {
            var had = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || Near(boards, p.Position, Platform) == null) continue;
                had.Add(p);
                PitThoughts.Give(p, "OS_PitThought_StationTea");
                MoteMaker.ThrowText(p.DrawPos, map, "*sip*", 3f);
            }
            string names = "";
            for (int i = 0; i < had.Count; i++) names += (i == 0 ? "" : i == had.Count - 1 ? " and " : ", ") + had[i].LabelShort;
            Messages.Message("Four o'clock in the drowned railway station: the shutters of the tea room went up by themselves, rattling, and the urn was steaming. " + (had.Count > 0 ? names + (had.Count == 1 ? " was" : " were") + " on the platform, and had a cup, stewed, and a stale bun." : "Nobody was on the platform to have a cup; the shutters came down again at five past."), had.Count > 0 ? new LookTargets(had[0]) : new LookTargets(boards[0]), MessageTypeDefOf.PositiveEvent, false);
        }

        public static float Kettle(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(WhistleDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                why += ", and a whistle razorfish from the drowned railway station in the stock whistled through its snout like a kettle coming to the boil, so that somebody always got up and made the tea";
                return KettleStars;
            }
            return 0f;
        }

        public const float TripStars = 0.1f;

        // from SushiBar's review: the map of the drowned line on the bar's wall (round 1436)
        public static float Trips(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LineMapDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                PitLog log = PitLog.Get;
                why += log != null && log.globesSet
                    ? ", with a finger on the map of the drowned line on the wall, tracing it all the way to the last circle, the one with our name in it"
                    : ", and spent the meal planning a trip on the map of the drowned line on the wall, Lowmarsh and back by Fathom Junction, the way people always have";
                return TripStars;
            }
            return 0f;
        }

        static Pawn Cat(Map map, IntVec3 near)
        {
            PawnKindDef kind = DefDatabase<PawnKindDef>.GetNamedSilentFail("Cat");
            if (kind == null) return null;
            Pawn cat = PawnGenerator.GeneratePawn(kind, Faction.OfPlayer);
            if (cat == null) return null;
            cat.Name = new NameSingle(CatNames[Rand.Range(0, CatNames.Length)]);
            // it gets off here, and is waiting at home: a tame animal left on a layer would go with the layer
            Map home = CesspitDiving.Surface();
            if (home == null) return null;
            MoteMaker.ThrowText(near.ToVector3Shifted(), map, "*mrrp*", 4f);
            GenSpawn.Spawn(cat, DropCellFinder.TradeDropSpot(home), home, Rot4.Random);
            if (PitLog.Get != null) PitLog.Get.stationCatId = cat.thingIDNumber;
            return cat;
        }

        public static string Place() { return Places[Rand.Range(0, Places.Length)]; }

        public const int CoalFrom = 18;
        public const float RatReach = 20f;
        static readonly string[] Vermin = { "Rat" };

        static Pawn StationCat()
        {
            PitLog log = PitLog.Get;
            if (log == null || !log.stationCat) return null;
            foreach (Map map in Find.Maps)
                foreach (Pawn p in map.mapPawns.SpawnedColonyAnimals)
                {
                    if (log.stationCatId > 0) { if (p.thingIDNumber == log.stationCatId) return p; continue; }
                    if (p.def.defName == "Cat" && p.Name != null && Array.IndexOf(CatNames, p.Name.ToStringShort) >= 0) { log.stationCatId = p.thingIDNumber; return p; }
                }
            return null;
        }

        // PLATFORM 9: the station cat's name comes up on a departures board, once ever (CatBoard)
        static void CatBoard(Pawn p, Map map, PitMapMemory mem)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.catBoard) return;
            Pawn cat = StationCat();
            if (cat == null || cat.Dead) return;
            log.catBoard = true;
            PitThoughts.Give(p, "OS_PitThought_CatBoard");
            MoteMaker.ThrowText(p.DrawPos, map, "*clack-clack-clack*", 3f);
            Messages.Message("The departures board over " + p.LabelShort + "'s head in the drowned railway station turned over, clack-clack, and settled on a line nobody had seen on it before: PLATFORM 9, " + cat.LabelShort.ToUpper() + ", ON TIME. There is no platform 9. Then it turned over again, as if it had said too much. At home, " + cat.LabelShort + " is washing a paw.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        public const int DoorWait = 5000;      // two hours

        // the station cat knows when the train is due, and goes to wait by the front door an hour before it (Door)
        static bool Door(Pawn cat, Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer == null || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(cd.layer);
            if (mem == null || mem.trainHour < 0 || mem.trainCame || mem.catWaited) return false;
            int h = GenLocalDate.HourOfDay(cd.layer);
            if (h != (mem.trainHour + 23) % 24 && h != mem.trainHour) return false;
            if (!cat.Awake()) return false;
            Building_Door door = FrontDoor(map);
            if (door == null) return false;
            IntVec3 to = IntVec3.Invalid;
            foreach (IntVec3 c in GenAdj.CellsAdjacentCardinal(door))
            {
                if (!c.InBounds(map) || !c.Standable(map)) continue;
                Room r = c.GetRoom(map);
                if (r != null && !r.PsychologicallyOutdoors) { to = c; break; }
            }
            if (!to.IsValid || !cat.CanReach(to, Verse.AI.PathEndMode.OnCell, Danger.Some)) return false;
            mem.catWaited = true;
            Verse.AI.Job go = JobMaker.MakeJob(JobDefOf.Goto, to);
            go.locomotionUrgency = Verse.AI.LocomotionUrgency.Walk;
            Verse.AI.Job wait = JobMaker.MakeJob(JobDefOf.Wait_MaintainPosture);
            wait.expiryInterval = DoorWait;
            cat.jobs.StartJob(go, Verse.AI.JobCondition.InterruptForced);
            cat.jobs.jobQueue.EnqueueFirst(wait, null);
            MoteMaker.ThrowText(cat.DrawPos, map, "*mrrp*", 3f);
            Messages.Message(cat.LabelShort + ", the cat off the drowned train, has got up all at once and gone to sit by the front door, facing it, very upright, the way a cat waits on a platform. Down in the drowned railway station, the train is due at " + Hour(mem.trainHour) + ".", new LookTargets(cat), MessageTypeDefOf.NeutralEvent, false);
            return true;
        }

        // the colony's front door: a door of ours between outdoors and in, the nearest one to where visitors come
        static Building_Door FrontDoor(Map map)
        {
            IntVec3 spot = DropCellFinder.TradeDropSpot(map);
            Building_Door best = null;
            float bestD = float.MaxValue;
            foreach (Building b in map.listerBuildings.allBuildingsColonist)
            {
                Building_Door d = b as Building_Door;
                if (d == null || !d.Spawned) continue;
                bool outside = false, inside = false;
                foreach (IntVec3 c in GenAdj.CellsAdjacentCardinal(d))
                {
                    if (!c.InBounds(map)) continue;
                    Room r = c.GetRoom(map);
                    if (r == null) continue;
                    if (r.PsychologicallyOutdoors) outside = true; else inside = true;
                }
                if (!outside || !inside) continue;
                float dist = spot.IsValid ? d.Position.DistanceToSquared(spot) : 0f;
                if (dist < bestD) { bestD = dist; best = d; }
            }
            return best;
        }

        // hourly: the station cat at home, by the ever-coal and after the rats (round 1435)
        public static void CatHour()
        {
            Pawn cat = StationCat();
            if (cat == null || cat.Dead || cat.Downed || !cat.Spawned || cat.InMentalState || cat.jobs == null) return;
            Map map = cat.Map;
            PitLog log = PitLog.Get;
            try { if (Door(cat, map)) return; }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the station cat at the front door: " + e, 81237192); }
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                if (x.Faction != null || x.Dead || Array.IndexOf(Vermin, x.def.defName) < 0 || !x.Position.InHorDistOf(cat.Position, RatReach)) continue;
                MoteMaker.ThrowText(x.DrawPos, map, "*pounce*", 3f);
                x.Kill(null);
                if (log != null && !log.catRatTold)
                {
                    log.catRatTold = true;
                    Messages.Message(cat.LabelShort + ", the cat off the drowned train, has caught a rat, the way station cats always did, and left it on the step for somebody to admire.", new LookTargets(cat), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (GenLocalDate.HourOfDay(map) < CoalFrom || !cat.Awake() || cat.CurJobDef == JobDefOf.LayDown) return;
            ThingDef cd = DefDatabase<ThingDef>.GetNamedSilentFail(CoalDef);
            if (cd == null) return;
            List<Thing> coal = map.listerThings.ThingsOfDef(cd);
            Thing best = null;
            for (int i = 0; i < coal.Count; i++) if (coal[i].Spawned && (best == null || coal[i].Position.DistanceToSquared(cat.Position) < best.Position.DistanceToSquared(cat.Position))) best = coal[i];
            if (best == null) return;
            if (cat.Position.InHorDistOf(best.Position, 1.5f)) { if (Rand.Chance(0.5f)) MoteMaker.ThrowText(cat.DrawPos, map, "*purr*", 2.5f); return; }
            IntVec3 to = CellFinder.StandableCellNear(best.Position, map, 1.5f);
            if (!to.IsValid || !cat.CanReach(to, Verse.AI.PathEndMode.OnCell, Danger.Some)) return;
            Verse.AI.Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
            job.locomotionUrgency = Verse.AI.LocomotionUrgency.Walk;
            cat.jobs.StartJob(job, Verse.AI.JobCondition.InterruptForced);
        }

        // hourly: the full set of snow globes in one room at home (round 1434)
        public static void Globes()
        {
            PitLog log = PitLog.Get;
            if (log == null || log.globesSet) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(GlobeDef);
            if (def == null) return;
            foreach (Map map in Find.Maps)
            {
                if (!map.IsPlayerHome) continue;
                var byRoom = new Dictionary<Room, HashSet<string>>();
                Thing any = null;
                foreach (Thing g in map.listerThings.ThingsOfDef(def))
                {
                    if (!g.Spawned) continue;
                    CompPitSouvenir c = g.TryGetComp<CompPitSouvenir>();
                    Room r = g.GetRoom();
                    if (c == null || c.place.NullOrEmpty() || r == null || r.PsychologicallyOutdoors) continue;
                    HashSet<string> set;
                    if (!byRoom.TryGetValue(r, out set)) { set = new HashSet<string>(); byRoom[r] = set; }
                    set.Add(c.place);
                    int have = 0;
                    for (int i = 0; i < Places.Length; i++) if (set.Contains(Places[i])) have++;
                    if (have >= Places.Length) { any = g; break; }
                }
                if (any == null) continue;
                log.globesSet = true;
                string home = Faction.OfPlayer != null && !Faction.OfPlayer.Name.NullOrEmpty() ? Faction.OfPlayer.Name : "home";
                Thing ninth = ThingMaker.MakeThing(def);
                CompPitSouvenir n = ninth.TryGetComp<CompPitSouvenir>();
                if (n != null) n.place = home;
                GenPlace.TryPlaceThing(ninth, any.Position, map, ThingPlaceMode.Near);
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) PitThoughts.Give(p, "OS_PitThought_GlobeSet");
                Find.LetterStack.ReceiveLetter("A present from everywhere", "All eight snow globes from the drowned line are on the shelf together now, Lowmarsh to Grey Haven Sidings, every place nobody has heard of.\n\nAnd this morning there was a ninth among them, that nobody brought back. Inside it, under the snow, there is a tiny colony, with tiny walls and tiny roofs and a tiny path down to the sea. A PRESENT FROM, says the base, and then: " + home + ".\n\nSomebody down there has heard of us.", LetterDefOf.PositiveEvent, new LookTargets(ninth));
                return;
            }
        }

        // ---------------------------------------------------------------- trainspotting (round 729)
        // A place off the line, leaning to one the colony has not spotted yet.
        static string Pick()
        {
            PitLog log = PitLog.Get;
            if (log != null && !log.lineDone && Rand.Chance(UnseenOdds))
            {
                var unseen = new List<string>();
                for (int i = 0; i < Places.Length; i++) if (!log.stationsSeen.Contains(Places[i])) unseen.Add(Places[i]);
                if (unseen.Count > 0) return unseen[Rand.Range(0, unseen.Count)];
            }
            return Place();
        }

        static void Spot(Pawn p, Map map, string place)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.lineDone || log.stationsSeen.Contains(place)) return;
            log.stationsSeen.Add(place);
            if (log.stationsSeen.Count < Places.Length)
            {
                Messages.Message("A new station on the drowned line, spotted: " + place + ". That's " + log.stationsSeen.Count + " of " + Places.Length + ".", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            log.lineDone = true;
            foreach (Map m in Find.Maps)
                foreach (Pawn c in m.mapPawns.FreeColonistsSpawned) PitThoughts.Give(c, "OS_PitThought_WholeLine");
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LineMapDef);
            if (def != null)
            {
                Thing frame = ThingMaker.MakeThing(def, def.MadeFromStuff ? GenStuff.DefaultStuffFor(def) : null);
                Thing mini = def.Minifiable ? MinifyUtility.MakeMinified(frame) : frame;
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            Find.LetterStack.ReceiveLetter("Every station on the line", place + ". That's the last of them. " + p.LabelShort + " has it, and the colony has spotted every station on the drowned line, all " + Places.Length + ": " + string.Join(", ", Places) + ".\n\nNobody has heard of any of them. Nobody knows where the line goes after " + Places[Places.Length - 1] + ", or where it started, or who drove the train. But on every departures board in the drowned railway station, for a moment, all the letters turned over at once, clack-clack-clack-clack, and settled on one word: THANK YOU.\n\nIn the stationmaster's office, which nobody had found before, there was a map of the line in a frame, every station marked. " + p.LabelShort + " has it. It should go on a wall at home.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        static string Hour(int h) { return (h < 10 ? "0" : "") + h + ":00"; }

        static Thing Near(List<Thing> boards, IntVec3 at, float r)
        {
            for (int i = 0; i < boards.Count; i++) if (boards[i].Position.InHorDistOf(at, r)) return boards[i];
            return null;
        }

        static void Train(Map map, List<Thing> boards)
        {
            var saw = new List<Pawn>();
            var rode = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || Near(boards, p.Position, Platform) == null) continue;
                PitMapMemory seenMem = PitMapMemory.Of(map);
                if (seenMem != null) seenMem.trainSeen.Add(p.thingIDNumber);
                if (Board(p))
                {
                    try { if (Ride(p, map, boards)) { rode.Add(p); continue; } }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a ride on the drowned train: " + e, 81224115); }
                }
                saw.Add(p);
                PitThoughts.Give(p, "OS_PitThought_Train");
            }
            for (int i = 0; i < boards.Count; i++) if (Rand.Chance(0.3f)) MoteMaker.ThrowText(boards[i].DrawPos, map, "*toot toot*", 4f);
            Pawn cat = null;
            PitLog log = PitLog.Get;
            if (log != null && !log.stationCat && Rand.Chance(CatOdds))
            {
                try { cat = Cat(map, saw.Count > 0 ? saw[0].Position : boards[0].Position); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the station cat: " + e, 81224117); }
                if (cat != null) log.stationCat = true;
            }
            string names = Names(saw), riders = Names(rode);
            Find.LetterStack.ReceiveLetter("The train comes in", "Right on time, at " + Hour(GenLocalDate.HourOfDay(map)) + ", out of the dark at the end of the platforms of the drowned railway station came a light, and a sound like a long breath, and then the train: an engine black and green and brass, and carriages behind it lit warm yellow, every window, gliding in through the water as if it were air, and stopping.\n\nThe doors opened all along it. " + (cat != null ? "Somebody did get off, this time: a small tabby cat, quite dry, who stepped down onto the platform, looked both ways, and walked straight up to " + (saw.Count > 0 ? saw[0].LabelShort : "the nearest diver") + " with its tail up, as if it had been expecting them. It has a collar with a brass tag: " + cat.LabelShort.ToUpper() + ". Then it went off along the platform, not hurrying, and when you look, it is at home already, washing a paw, as if it had taken a shortcut. " : "Nobody got off. ") + (rode.Count > 0 ? riders + " showed " + (rode.Count == 1 ? "a ticket" : "their tickets") + " at the nearest door, and got on." : "Nobody got on.") + " A whistle went, somewhere, and the doors shut, and it pulled out again, slowly, into the dark at the other end, and the lights went with it.\n\n" + (saw.Count > 0 ? names + (saw.Count == 1 ? " was" : " were") + " on the platform to see it." : rode.Count > 0 ? "" : "None of the divers was on a platform to see it close, only the light of it, going.")
                + (rode.Count > 0 ? (saw.Count > 0 ? "\n\n" : "") + "A little later, at the far end of the station, the train came out of the dark again just long enough to stop and set down " + riders + ", blinking, with a souvenir from somewhere nobody has heard of, and went." : ""),
                LetterDefOf.PositiveEvent, rode.Count > 0 ? new LookTargets(rode[0]) : saw.Count > 0 ? new LookTargets(saw[0]) : new LookTargets(boards[0]));
        }

        static string Names(List<Pawn> ps)
        {
            string s = "";
            for (int i = 0; i < ps.Count; i++) s += (i == 0 ? "" : i == ps.Count - 1 ? " and " : ", ") + ps[i].LabelShort;
            return s;
        }

        // ---------------------------------------------------------------- all aboard (round 724)
        // A ticket to get on: a season ticket is shown, a platform ticket is used up.
        public static bool Board(Pawn p)
        {
            if (p.inventory == null) return false;
            ThingOwner held = p.inventory.innerContainer;
            for (int i = 0; i < held.Count; i++) if (held[i].def.defName == SeasonDef) return true;
            for (int i = 0; i < held.Count; i++)
            {
                if (held[i].def.defName != TicketDef) continue;
                held[i].SplitOff(1).Destroy(DestroyMode.Vanish);
                return true;
            }
            return false;
        }

        static bool Ride(Pawn p, Map map, List<Thing> boards)
        {
            Thing far = null; float best = -1f;
            for (int i = 0; i < boards.Count; i++)
            {
                float dist = boards[i].Position.DistanceToSquared(p.Position);
                if (dist > best) { best = dist; far = boards[i]; }
            }
            IntVec3 at;
            if (far == null || !CellFinder.TryFindRandomCellNear(far.Position, map, 3, c => c.Standable(map) && !c.Fogged(map), out at)) return false;
            if (p.pather != null) p.pather.StopDead();
            p.Position = at;
            p.Notify_Teleported(false, false);
            PitThoughts.Give(p, "OS_PitThought_TrainRide");
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(GlobeDef);
            if (def != null)
            {
                Thing globe = ThingMaker.MakeThing(def);
                CompPitSouvenir c = globe.TryGetComp<CompPitSouvenir>();
                string place = Pick();
                if (c != null) { c.place = place; c.rider = p.LabelShort; }
                try { Spot(p, map, place); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] trainspotting: " + e, 81224118); }
                if (!p.inventory.innerContainer.TryAdd(globe)) GenPlace.TryPlaceThing(globe, p.Position, map, ThingPlaceMode.Near);
            }
            MoteMaker.ThrowText(p.DrawPos, map, "*all aboard*", 4f);
            return true;
        }
    }

    // A souvenir snow globe from the drowned train (round 724): which place nobody has heard of, and who brought it.
    public class CompPitSouvenir : ThingComp
    {
        public string place, rider;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref place, "osSouvenirPlace", null);
            Scribe_Values.Look(ref rider, "osSouvenirRider", null);
        }

        public override string TransformLabel(string label) { return place.NullOrEmpty() ? label : label + " (" + place + ")"; }

        public override string CompInspectStringExtra()
        {
            if (place.NullOrEmpty()) return null;
            return "A present from " + place + (rider.NullOrEmpty() ? "." : ", brought back on the drowned train by " + rider + ".");
        }
    }

    // Opening the lost luggage at home (round 727).
    public class CompUseEffect_PitTrunk : CompUseEffect
    {
        static readonly string[] Clothes = { "Apparel_Duster", "Apparel_CollarShirt", "Apparel_BowlerHat", "Apparel_CowboyHat", "Apparel_Pants" };

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                Map map = usedBy.MapHeld;
                if (map == null) return;
                IntVec3 at = usedBy.PositionHeld;
                var found = new List<Thing>(); var words = new List<string>();
                Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver); silver.stackCount = Rand.RangeInclusive(80, 160);
                found.Add(silver); words.Add(silver.stackCount + " silver in a tobacco tin");
                ThingDef cd = DefDatabase<ThingDef>.GetNamedSilentFail(Clothes[Rand.Range(0, Clothes.Length)]);
                if (cd != null)
                {
                    Thing c = ThingMaker.MakeThing(cd, cd.MadeFromStuff ? GenStuff.DefaultStuffFor(cd) : null);
                    CompQuality q = c.TryGetComp<CompQuality>();
                    if (q != null) q.SetQuality(Rand.Bool ? QualityCategory.Good : QualityCategory.Normal, ArtGenerationContext.Outsider);
                    found.Add(c); words.Add(Find.ActiveLanguageWorker.WithIndefiniteArticle(c.LabelNoCount) + ", folded, dry, smelling of mothballs");
                }
                ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(PitStation.TicketDef);
                if (td != null) { Thing t = ThingMaker.MakeThing(td); t.stackCount = Rand.RangeInclusive(1, 3); found.Add(t); words.Add(t.stackCount == 1 ? "a platform ticket" : t.stackCount + " platform tickets"); }
                ThingDef gd = DefDatabase<ThingDef>.GetNamedSilentFail(PitStation.GlobeDef);
                if (gd != null && Rand.Chance(0.35f))
                {
                    Thing g = ThingMaker.MakeThing(gd);
                    CompPitSouvenir s = g.TryGetComp<CompPitSouvenir>();
                    if (s != null) s.place = PitStation.Place();
                    found.Add(g); words.Add("a snow globe" + (s != null ? " from " + s.place : ""));
                }
                for (int i = 0; i < found.Count; i++) GenPlace.TryPlaceThing(found[i], at, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(usedBy.DrawPos, map, "*creak*", 3f);
                Messages.Message(usedBy.LabelShort + " has undone the straps of the lost luggage from the drowned railway station and lifted the lid, and the inside is quite dry: " + string.Join("; ", words.ToArray()) + ". Whoever it belonged to never came back for it.", new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] opening lost luggage: " + e, 81224116); }
        }
    }

    // the tail-lamp glowworm's lamp at home: red when raiders are on the map (round 1433)
    public class CompProperties_PitTailLamp : CompProperties
    {
        public CompProperties_PitTailLamp() { compClass = typeof(CompPitTailLamp); }
    }

    public class CompPitTailLamp : ThingComp
    {
        bool warned;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref warned, "osTailLampWarned", false);
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            if (!parent.Spawned) return;
            try
            {
                Map map = parent.Map;
                if (!GenHostility.AnyHostileActiveThreatToPlayer(map, false, false)) { warned = false; return; }
                if (Rand.Chance(0.6f)) MoteMaker.ThrowText(parent.DrawPos, map, "*RED*", new UnityEngine.Color(1f, 0.25f, 0.2f), 2f);
                if (warned) return;
                warned = true;
                Messages.Message("The tail lamp has gone bright red, the way the last carriage's lamp does going away down a line in the dark: something is coming down the line.", new LookTargets(parent), MessageTypeDefOf.ThreatSmall, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the tail lamp: " + e, 81237115); }
        }
    }

    // the map of the drowned line: the circle at the end of the line gets the colony's name (round 1436)
    public class CompProperties_PitLineMap : CompProperties
    {
        public CompProperties_PitLineMap() { compClass = typeof(CompPitLineMap); }
    }

    public class CompPitLineMap : ThingComp
    {
        public override string CompInspectStringExtra()
        {
            PitLog log = PitLog.Get;
            if (log == null || !log.globesSet) return "At the end of the line, a little circle with no name.";
            string home = Faction.OfPlayer != null && !Faction.OfPlayer.Name.NullOrEmpty() ? Faction.OfPlayer.Name : "home";
            return "At the end of the line, a little circle with a name in it now, in the same neat capitals: " + home.ToUpper() + ".";
        }
    }
}
