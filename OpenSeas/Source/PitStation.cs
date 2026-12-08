// THE DROWNED RAILWAY STATION (round 720), a stratum below the unbottom. A railway station sunk whole under an iron
// and glass roof gone green: platforms off into the dark, a round clock stopped at a quarter to, benches, a tea room,
// and over every platform a departures board (OS_PitFeature_Departures) whose letters still turn over, clack-clack.
// By day porter crabs carry lost things up and down, signal rays lie on the tracks, and whistle fish dart round the
// clock; at night coal eels slide out of the bunkers, tail-lamp snails creep along the rails, and the guard shark
// walks the platforms and hunts any diver without a ticket. Very rarely the night mail comes in, a whale lit like a
// train.
//  - THE TRAIN (round 720). Each dive has an hour the train comes in (trainHour, from TrainFrom to TrainTo). A diver
//    who stands under a departures board (within Reach) ReadLooks looks reads it, once a dive each: it tells the hour.
//    At that hour the train comes in, once a dive (trainCame): a letter; and every diver standing on a platform, within
//    Platform of a board, sees it ("saw the drowned train come in", +4).
//  - TICKETS, PLEASE (round 721). By day a porter crab hands a platform ticket (OS_PitPlatformTicket) to a diver who
//    stands beside it (within Reach) PorterLooks looks, once a dive each, taking Fare silver if the diver carries it and
//    waving them through on trust if not. At night the guard shark checks tickets (Ticketed, from PitHunt): a diver
//    carrying one has it punched, used up, the first time the guard would have hunted them, and the guard leaves them
//    be for the rest of that dive (punched). Without one, it hunts as before.
//  - THE TEA ROOM (round 722). At TeaHour (four o'clock), once a dive (teaUp), the shutters of the tea room go up: a
//    message, and every diver on a platform (within Platform of a board) gets "tea at the drowned station" (+3). At
//    home, a whistle fish in stock by the sushi bar (Kettle, a sushi bar review hook) whistles like a kettle: KettleStars.
//  - THE NIGHT MAIL (round 723). Butchered, the night mail gives a sack of drowned post (the post office's mailbag,
//    OS_PitMailbag) and a season ticket (OS_PitSeasonTicket, PitKeepsakes): carried down, the guard shark lets its
//    holder by every dive, and never punches it.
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
        public const string SeasonDef = "OS_PitSeasonTicket";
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
                Messages.Message(p.LabelShort + " has stood under a departures board in the drowned railway station while its letters turned over, clack-clack, and settled: " + Places[Rand.Range(0, Places.Length)].ToUpper() + ", " + Hour(mem.trainHour) + ", ON TIME." + (mem.trainCame ? " It has been and gone." : mem.trainHour == now ? " That's now." : ""), new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
            Porters(map, mem);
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
                Messages.Message("A porter crab on the platform of the drowned railway station has clipped a platform ticket in one claw and held it out to " + p.LabelShort + (paid ? ", and taken " + Fare + " silver for it with the other." : ", and, " + p.LabelShort + " having no silver on them, waved them through on trust.") + " The guard shark checks tickets at night.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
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

        // From PitHunt: the guard shark does not turn on a diver whose ticket it has punched this dive, and punches one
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
                Messages.Message("The guard shark has come gliding along the platform at " + d.LabelShort + ", and " + d.LabelShort + " showed it the gold-edged season ticket from the night mail, and it dipped its great head, the way a guard touches his cap, and went on by without punching it. It will leave them be for the rest of this dive.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
                return true;
            }
            for (int i = 0; i < held.Count; i++)
            {
                if (held[i].def.defName != TicketDef) continue;
                held[i].SplitOff(1).Destroy(DestroyMode.Vanish);
                mem.punched.Add(d.thingIDNumber);
                MoteMaker.ThrowText(f.DrawPos, map, "*tickets, please*", 4f);
                Messages.Message("The guard shark has come gliding along the platform at " + d.LabelShort + ", stopped, and looked at them, and " + d.LabelShort + " held up a platform ticket. It punched it, click, with one tooth, and went on by. It will leave them be for the rest of this dive.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
                return true;
            }
            return false;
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
                why += ", and a whistle fish from the drowned railway station in the stock whistled through its gills like a kettle coming to the boil, so that somebody always got up and made the tea";
                return KettleStars;
            }
            return 0f;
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
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || Near(boards, p.Position, Platform) == null) continue;
                saw.Add(p);
                PitThoughts.Give(p, "OS_PitThought_Train");
            }
            for (int i = 0; i < boards.Count; i++) if (Rand.Chance(0.3f)) MoteMaker.ThrowText(boards[i].DrawPos, map, "*toot toot*", 4f);
            string names = "";
            for (int i = 0; i < saw.Count; i++) names += (i == 0 ? "" : i == saw.Count - 1 ? " and " : ", ") + saw[i].LabelShort;
            Find.LetterStack.ReceiveLetter("The train comes in", "Right on time, at " + Hour(GenLocalDate.HourOfDay(map)) + ", out of the dark at the end of the platforms of the drowned railway station came a light, and a sound like a long breath, and then the train: an engine black and green and brass, and carriages behind it lit warm yellow, every window, gliding in through the water as if it were air, and stopping.\n\nThe doors opened all along it. Nobody got off. Nobody got on. A whistle went, somewhere, and the doors shut, and it pulled out again, slowly, into the dark at the other end, and the lights went with it.\n\n" + (saw.Count > 0 ? names + (saw.Count == 1 ? " was" : " were") + " on the platform to see it." : "None of the divers was on a platform to see it close, only the light of it, going."), LetterDefOf.PositiveEvent, saw.Count > 0 ? new LookTargets(saw[0]) : new LookTargets(boards[0]));
        }
    }
}
