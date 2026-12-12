// THE DROWNED WATERMILL (round 1030), a stratum below the unbottom. A watermill sunk whole on a river that is not there
// any more: its wheel still turning slowly in the dark on no water at all, a dry millrace, a pair of millstones on the
// stone floor with a hopper over them (OS_PitFeature_Millstones), a sack hoist, worn flagstones white with old meal
// (OS_PitMillFlagstones), and stacked against the wall sixteen sacks of grain brought in to be ground and never
// collected, each with a name on its tag. By day millstone harvest mice, sack aardvarks and chaff queleas; at
// night millrace pronghorns, hopper flying foxes, and the sluice wels catfish, which hunts. Very rarely the waterwheel
// arsinoitherium.
// Redesign 40 (9 Dec): these were a crab, a snail, a jelly, an eel, a cuttle, a shark and a whale. The defNames stay.
//  - A SACK GROUND (round 1030). A diver who stands at the millstones (within Reach) GrindLooks looks, once a dive each
//    (groundBy), reads the tag on one of Sacks, one the colony has not ground yet if any (PitLog.sacksGround), tips it
//    into the hopper and grinds it at last, for whoever brought it in. GrindJoy recreation and OS_PitThought_Ground (+3).
//    The first sack the colony ever grinds, the dry wheel outside turns over once with a sound like water.
//    ErrorOnce 81224293 (the tick hook in PitHunt).
//  - In the chaff (round 1031). Anything hunting that comes within ChaffReach of a chaff quelea, once a dive each hunter,
//    goes through the flock: it goes up like chaff thrown up off a winnowing floor, gold and everywhere, and the hunter
//    loses whoever it was after (RecoverFromState) and cannot start on anyone again for ChaffHold ticks (chaffUntil;
//    InTheChaff, a per-hunter skip in PitHunt). The flock settles again after. The first of a dive gets a message
//    (chaffShown). ErrorOnce 81224294.
//  - With the race (round 1032). A millrace pronghorn within RaceReach of a standing diver, once a dive each diver (racedBy),
//    turns and runs the length of the dry millrace beside them as if the water were still in it, and the diver goes
//    with it, carried along the way a leaf is in a race: OS_PitInTheRace for a while (moving quicker). Not a jump, like
//    the boatyard's canvas sailfish, but a pace kept up. ErrorOnce 81224295.
//  - The mouse turns the stone (round 1033). A diver who has ground their sack this dive and is still at the millstones
//    (within Reach) with a millstone harvest mouse within CrabReach, once a dive each (crabTurned), finds the mouse has got
//    into the eye of the runner stone and is running round in it, turning it, round and round, the way it grinds everything it finds: so
//    they tip in a second sack, and it counts like the first (PitLog.sacksGround). Not teeth (the chemist's pestle
//    kiwi) and not a bad memory (its cough-drop dormouse): the mouse only helps with the work. No new ErrorOnce.
//  - A trickle (round 1034). A hopper flying fox within HopperReach of a standing diver, once a dive each diver
//    (trickledBy), hangs over them the way it hangs over the stones and lets what it holds trickle out of it, a little
//    meal at a time, steady as a hopper feeding a millstone: OS_PitTrickleFed for a while (hunger falls at less than
//    half the rate). ErrorOnce 81224296.
//  - The sluice (round 1035, a danger with a catch). A hunting sluice wels catfish, every SluiceCool ticks each, opens its
//    mouth like a sluice gate on a standing diver it can see between SluiceMin and SluicePull cells off, and everything
//    near it goes in like water through a sluice: the diver is dragged in to SluiceTo cells from it. Unless they are in
//    the race (OS_PitInTheRace, from a millrace pronghorn, round 1032): then they swim against it and stay where they were.
//    sluicedAt. ErrorOnce 81224297.
//  - The miller's dinner hour (round 1036). At DinnerHour, once a dive (millDinner), if any diver is within DinnerReach
//    of the millstones, the stones stop, and every diver there sits down on a sack to bread and cheese the miller left
//    in a cloth: DinnerFood food, DinnerRest rest, and OS_PitThought_MillDinner (+3). One diver is enough, unlike the
//    boatyard's launching party. For the hour, the sluice is shut: every sluice wels catfish on the layer counts as having just
//    opened (sluicedAt), so none can pull for SluiceCool. No new ErrorOnce.
//  - The waterwheel arsinoitherium (round 1037). The first time in a dive a standing diver comes within WhaleReach of it, it
//    rolls over and over past the dry wheel, as a rhinoceros rolls in a wallow, and the wheel catches from it and turns as if the river were back, and the
//    whole mill runs (wheelSeen). Every diver on the layer tips a sack into the hopper and grinds it: a fresh sack for
//    the log where one is left, recreation, OS_PitThought_Ground, and they count as having ground one (groundBy). Every
//    sluice wels catfish on the layer shuts its mouth and stops hunting (RecoverFromState). One message. ErrorOnce 81224298.
//  - Collected after all (round 1038). By day a diver who comes within SnailReach of a sack aardvark, once a dive each
//    (taggedBy), goes to lift what they take for a sack and finds an aardvark, with an old paper tag stuck fast to its bristles
//    and COLLECTED written across it in the miller's hand: one of Sacks the colony has not ground yet, fetched home
//    after all, long ago, and the tag left behind. It counts for the log like a sack ground (PitLog.sacksGround), and the
//    diver has OS_PitThought_Collected (+2). If every sack is in the log already, the tag is one they know. No new
//    ErrorOnce.
//  - The last sack (round 1039, the finale). When every sack has been ground (PitLog.sacksGround reaches Sacks.Length),
//    the next time divers are on the layer the last sack, the one brought in on the night the water came, still warm,
//    has been ground in the night by nobody, and there is a loaf on the stones, and the wheel turns once more and stops:
//    every hunter on the layer recovers, every diver there has their food and recreation filled, every colonist has
//    OS_PitThought_LastSack (+6 there, +3 at home), and a letter tells it. Those there are remembered
//    (PitLog.millCrew). A corn dolly plaited from the straw of the last sack hangs from the hopper, and is given to one
//    of them, minified, as OS_PitHomeCornDolly (Building_PitHomeCornDolly: every day at DinnerHour it rustles as if
//    the stones had stopped for dinner, and every awake colonist in its room has OS_PitThought_HarvestHome, +3 for
//    the mill's crew and +2 for the rest). Then the mill is closed (PitLog.millClosed; Closed, a hush in PitHunt).
//    ErrorOnce 81224299.
//  - Also (round 1517): The last sack, the last of the list, is the finale's own and can no longer come up
//    before the end. Everything that picks one (Pick) picks only from the others (Ordinary); the finale comes when
//    those are all done (Known), and the last one goes into PitLog.sacksGround at the finale. Saved lists keep them by
//    name, so an old save that already had the last one simply needs the ordinary ones it is missing.
//  - Sweepings (round 1525, Sweep). Whenever a diver grinds a sack at the millstones (Grind: the sack at the stones, and
//    the second the harvest mouse turns for them), they sweep what is left in the trough into a twist of brown paper and
//    take it home: OS_PitMillSweepings. At home a cook bakes a twist into a loaf at a stove or campfire
//    (OS_PitBake_MillLoaf), OS_PitMillLoaf, a simple meal with a little recreation, and whoever eats it has
//    OS_PitThought_MillLoaf (+3). The watermill had nothing to bring home before the last sack. ErrorOnce 81237402.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitMill
    {
        public const string Key = "Mill", StonesDef = "OS_PitFeature_Millstones", Floor = "OS_PitMillFlagstones", WhaleDef = "Fish_Pit_WaterwheelWhale";
        public const float Reach = 2.5f, GrindJoy = 0.15f, WhaleReach = 6f;
        public const string HomeDef = "OS_PitHomeCornDolly";
        public const int GrindLooks = 2;
        public const string ChaffDef = "Fish_Pit_ChaffJelly";
        public const float ChaffReach = 2f;
        public const int ChaffHold = 1500;
        public const string RaceDef = "Fish_Pit_MillraceEel", RacedDef = "OS_PitInTheRace";
        public const float RaceReach = 1.9f;
        public const string CrabDef = "Fish_Pit_MillstoneCrab";
        public const float CrabReach = 1.9f;
        public const string HopperDef = "Fish_Pit_HopperCuttle", FedDef = "OS_PitTrickleFed";
        public const float HopperReach = 1.9f;
        public const string SluiceDef = "Fish_Pit_SluiceShark";
        public const float SluiceMin = 3f, SluicePull = 7f, SluiceTo = 2f;
        public const int SluiceCool = 2500;
        public const int DinnerHour = 13;
        public const string SnailDef = "Fish_Pit_SackSnail";
        public const float SnailReach = 1.9f;
        public const float DinnerReach = 6f, DinnerFood = 0.3f, DinnerRest = 0.1f;

        // "whose grain|what it was for"
        public static readonly string[] Sacks = {
            "the Ashby farm|their winter's bread, enough for nine",
            "the widow Penrose|one sack of barley, all she had sown, for her own loaf",
            "the parson|flour for the harvest supper",
            "two brothers from up the valley|seed corn they meant to keep back, and ground by mistake, and argued over for years",
            "the baker in the square|his Saturday batch, the white loaves",
            "a girl of eleven|her first sack, from a strip of field her father gave her",
            "the workhouse|oatmeal for the porridge, the cheapest grade",
            "old Tom Haddow|rye, because his wife liked rye bread, the year after she died",
            "the miller's own family|nobody paid the miller, so his own sack was always last",
            "the big house on the hill|fine flour for cakes, sifted twice",
            "a carter passing through|meal for his horses, to be picked up on the way back",
            "the schoolmistress|a sack of wheat the children gleaned from the stubble",
            "the Morrows|their wedding cake",
            "the fishermen's wives|bread for the boats, for a long trip",
            "nobody|a sack with no name on the tag, only a drawing of a wheel",
            "the last sack brought in on the night the water came|the tag is wet and the name has run, and the sack is still warm"
        };

        public static string Whose(int i) { string s = Sacks[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string ForWhat(int i) { string s = Sacks[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The last sack (the last of Sacks) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Sacks.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.sacksGround.Contains(Whose(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.millClosed && Known(fin) >= Ordinary) { LastSack(map, fin); return; }
            Chaff(map, mem);
            Race(map, mem);
            Trickle(map, mem);
            Sluice(map, mem);
            if (!mem.wheelSeen) Wheel(map, mem);
            if (!PitBiomes.NightNow()) Tagged(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(StonesDef);
            if (def == null) return;
            List<Thing> stones = map.listerThings.ThingsOfDef(def);
            if (stones.Count == 0) return;
            CrabTurns(map, mem, stones);
            if (!mem.millDinner && GenLocalDate.HourOfDay(map) == DinnerHour) Dinner(map, mem, stones);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.groundBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(stones, p.Position, Reach);
                if (t == null) { mem.stonesNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.stonesNear.TryGetValue(p.thingIDNumber, out n);
                mem.stonesNear[p.thingIDNumber] = ++n;
                if (n < GrindLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a tag on a sack*", 3f); continue; }
                mem.stonesNear.Remove(p.thingIDNumber);
                mem.groundBy.Add(p.thingIDNumber);
                Grind(p, t, map, null);
            }
        }

        // ---------------------------------------------------------------- the miller's dinner hour (round 1036)
        static void Dinner(Map map, PitMapMemory mem, List<Thing> stones)
        {
            var guests = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                if (!p.Downed && p.Awake() && Near(stones, p.Position, DinnerReach) != null) guests.Add(p);
            if (guests.Count == 0) return;
            mem.millDinner = true;
            var names = new List<string>();
            foreach (Pawn p in guests)
            {
                names.Add(p.LabelShort);
                if (p.needs != null && p.needs.food != null) p.needs.food.CurLevel += p.needs.food.MaxLevel * DinnerFood;
                if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += DinnerRest;
                PitThoughts.Give(p, "OS_PitThought_MillDinner");
                MoteMaker.ThrowText(p.DrawPos, map, "*bread and cheese*", 3f);
            }
            int now = Find.TickManager.TicksGame;
            List<Pawn> sharks = PitLido.Alive(map, SluiceDef);
            for (int k = 0; k < sharks.Count; k++) mem.sluicedAt[sharks[k].thingIDNumber] = now;
            Thing at = Near(stones, guests[0].Position, DinnerReach);
            MoteMaker.ThrowText(at.DrawPos, map, "*the stones stop*", 5f);
            Messages.Message("One o'clock at the drowned watermill, the miller's dinner hour, and the stones slowed and stopped. " + names.ToCommaList(true) + (guests.Count == 1 ? " was" : " were") + " by them, and on a sack by the hopper there was a cloth with bread and cheese in it, and an onion, left out for whoever was working, so they sat down on the sacks and had their dinner. And for the hour, the sluice was shut: no sluice wels catfish can pull anyone in until it has gone round again.", new LookTargets(at), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the mouse turns the stone (round 1033)
        static void CrabTurns(Map map, PitMapMemory mem, List<Thing> stones)
        {
            List<Pawn> crabs = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !mem.groundBy.Contains(p.thingIDNumber) || mem.crabTurned.Contains(p.thingIDNumber)) continue;
                Thing t = Near(stones, p.Position, Reach);
                if (t == null) continue;
                if (crabs == null) { crabs = PitLido.Alive(map, CrabDef); if (crabs.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, CrabReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                mem.crabTurned.Add(p.thingIDNumber);
                MoteMaker.ThrowText(c.DrawPos, map, "*round and round*", 4f);
                Grind(p, t, map, "A millstone harvest mouse had got into the eye of the runner stone and was running round in it like a treadmill, turning it, round and round, the way it grinds everything it finds, so " + p.LabelShort + " fetched a second sack from the wall. ");
            }
        }

        // ---------------------------------------------------------------- the last sack (round 1039, the finale)
        static void LastSack(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.millClosed = true;
            if (!log.sacksGround.Contains(Whose(Sacks.Length - 1))) log.sacksGround.Add(Whose(Sacks.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitMill.LastSack: " + e, 81224299); } catch { } }
            }
            var names = new List<string>();
            foreach (Pawn p in there)
            {
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
                if (p.needs != null && p.needs.food != null) p.needs.food.CurLevel = p.needs.food.MaxLevel;
                names.Add(p.LabelShort);
                if (!log.millCrew.Contains(p.LabelShort)) log.millCrew.Add(p.LabelShort);
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastSack", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*the wheel stops*", 6f);
            Find.LetterStack.ReceiveLetter("The last sack", col + " has ground every sack against the wall of the drowned watermill now, from the Ashby farm's winter bread to the Morrows' wedding cake and the miller's own, that was always last, and every one of them has gone down warm into the trough for whoever brought it in.\n\nAll but one: the last sack, brought in on the night the water came, with its tag run and the sack still warm. When " + names.ToCommaList(true) + " came down, it was not against the wall. Somebody, nobody, had ground it in the night, and on the bed stone, on a floury cloth, there was a loaf, new and brown and too hot to hold, as if the miller had been in to bake before anyone was up.\n\nThey broke it between them and ate it, there on the sacks. The sluice wels catfish lay along the dry race with its mouth shut and its barbels still, and did not hunt anyone. The millstone harvest mice sat still. And the wheel outside turned over once more, all the way round, with a sound like a river, and stopped, and did not turn again. From the hopper hung a corn dolly, plaited from the straw of the last sack and tied with a red thread, and " + by.LabelShort + " took it down.\n\nAt home, every day at one o'clock, it rustles, as if the stones had stopped for dinner.\n\nThe mill is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.millClosed;
        }

        // ---------------------------------------------------------------- collected after all (round 1038)
        static void Tagged(Map map, PitMapMemory mem)
        {
            List<Pawn> snails = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.taggedBy.Contains(p.thingIDNumber)) continue;
                if (snails == null) { snails = PitLido.Alive(map, SnailDef); if (snails.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, SnailReach)) { c = snails[i]; break; }
                if (c == null) continue;
                mem.taggedBy.Add(p.thingIDNumber);
                int k = Pick();
                PitLog log = PitLog.Get;
                bool isNew = log != null && !log.sacksGround.Contains(Whose(k));
                if (isNew) log.sacksGround.Add(Whose(k));
                PitThoughts.Give(p, "OS_PitThought_Collected");
                MoteMaker.ThrowText(c.DrawPos, map, "*COLLECTED*", 4f);
                Messages.Message(p.LabelShort + " bent to lift what they took for a sack against the wall of the drowned watermill, and it was a sack aardvark, curled up asleep, and stuck fast to its bristles was an old paper tag: " + Whose(k) + ", for " + ForWhat(k) + ", and across it in the miller's hand, COLLECTED. Fetched home after all, long ago, and only the tag left behind." + (isNew ? " (" + Known(log) + " of " + Ordinary + " sacks.)" : " The colony knew that one already."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the waterwheel arsinoitherium (round 1037)
        static void Wheel(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.wheelSeen = true;
                PitLog log = PitLog.Get;
                var done = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.sacksGround.Contains(Whose(i));
                    if (isNew) log.sacksGround.Add(Whose(i));
                    if (!mem.groundBy.Contains(p.thingIDNumber)) mem.groundBy.Add(p.thingIDNumber);
                    done.Add(p.LabelShort + " ground " + Whose(i) + "'s" + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += GrindJoy;
                    PitThoughts.Give(p, "OS_PitThought_Ground");
                }
                int shut = 0;
                foreach (Pawn s in PitLido.Alive(map, SluiceDef))
                {
                    try { if (s.MentalState != null) { s.MentalState.RecoverFromState(); shut++; } }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitMill.Wheel: " + e, 81224298); } catch { } }
                    MoteMaker.ThrowText(s.DrawPos, map, "*shuts its mouth*", 4f);
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*the wheel turns*", 6f);
                Messages.Message("The waterwheel arsinoitherium came rolling past the drowned watermill, over and over, vast and dark as wet oak, its two great horns going round like paddles, and the dry wheel caught from it and began to turn, faster and faster, as if the river had come back, and the whole mill ran: the stones, the hoist, the shaking hopper. Everyone down there tipped a sack in while it lasted. " + string.Join("; ", done.ToArray()) + "." + (log != null ? " (" + Known(log) + " of " + Ordinary + " sacks.)" : "") + (shut > 0 ? " And the sluice wels catfish shut its mouth like a gate coming down, and forgot all about the hunt." : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the sluice (round 1035)
        static void Sluice(Map map, PitMapMemory mem)
        {
            List<Pawn> sharks = PitLido.Alive(map, SluiceDef);
            if (sharks.Count == 0) return;
            HediffDef race = DefDatabase<HediffDef>.GetNamedSilentFail(RacedDef);
            int now = Find.TickManager.TicksGame;
            for (int k = 0; k < sharks.Count; k++)
            {
                Pawn s = sharks[k];
                if (!Hunting(s) || s.Downed) continue;
                int at;
                if (mem.sluicedAt.TryGetValue(s.thingIDNumber, out at) && now - at < SluiceCool) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Downed || p.Dead || !p.Position.InHorDistOf(s.Position, SluicePull) || p.Position.InHorDistOf(s.Position, SluiceMin)) continue;
                    if (!GenSight.LineOfSight(s.Position, p.Position, map)) continue;
                    d = p; break;
                }
                if (d == null) continue;
                mem.sluicedAt[s.thingIDNumber] = now;
                if (race != null && d.health != null && d.health.hediffSet.HasHediff(race))
                {
                    MoteMaker.ThrowText(d.DrawPos, map, "*against the current*", 4f);
                    Messages.Message("The sluice wels catfish opened its mouth on " + d.LabelShort + " in the drowned watermill like a sluice gate going up, and everything near it went in like water, but " + d.LabelShort + " was still in the race from a millrace pronghorn and swam against it, and stayed where they were.", new LookTargets(d), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                try
                {
                    UnityEngine.Vector3 v = (d.Position - s.Position).ToVector3();
                    v.Normalize();
                    IntVec3 aim = (s.Position.ToVector3Shifted() + v * SluiceTo).ToIntVec3();
                    IntVec3 to;
                    if (!CellFinder.TryFindRandomCellNear(aim, map, 1, x => x.Standable(map) && x.GetFirstPawn(map) == null, out to)) continue;
                    d.Position = to; d.Notify_Teleported(true, true);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitMill.Sluice: " + e, 81224297); } catch { } }
                MoteMaker.ThrowText(d.DrawPos, map, "*pulled in*", 5f);
                Messages.Message("The sluice wels catfish opened its mouth on " + d.LabelShort + " in the drowned watermill like a sluice gate going up, and everything near it went in like water through a sluice, and " + d.LabelShort + " with it, dragged right up to its jaws. Get them out of there. (A diver carried along by a millrace pronghorn can swim against it.)", new LookTargets(d), MessageTypeDefOf.ThreatSmall, false);
            }
        }

        // ---------------------------------------------------------------- a trickle (round 1034)
        static void Trickle(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(FedDef);
            if (hd == null) return;
            List<Pawn> cuttles = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.trickledBy.Contains(p.thingIDNumber)) continue;
                if (cuttles == null) { cuttles = PitLido.Alive(map, HopperDef); if (cuttles.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (cuttles[i].Position.InHorDistOf(p.Position, HopperReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                mem.trickledBy.Add(p.thingIDNumber);
                try { if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitMill.Trickle: " + e, 81224296); } catch { } }
                MoteMaker.ThrowText(c.DrawPos, map, "*a trickle of meal*", 4f);
                Messages.Message("A hopper flying fox hung over " + p.LabelShort + " in the dark of the drowned watermill, wrapped in its wings, the way it hangs over the millstones, and let what it held trickle out of it, a little sweet mash at a time, steady as a hopper feeding a stone. " + p.LabelShort + " will not get hungry for a good while.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- with the race (round 1032)
        static void Race(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(RacedDef);
            if (hd == null) return;
            List<Pawn> eels = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.racedBy.Contains(p.thingIDNumber)) continue;
                if (eels == null) { eels = PitLido.Alive(map, RaceDef); if (eels.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < eels.Count; i++) if (eels[i].Position.InHorDistOf(p.Position, RaceReach)) { c = eels[i]; break; }
                if (c == null) continue;
                mem.racedBy.Add(p.thingIDNumber);
                try { if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitMill.Race: " + e, 81224295); } catch { } }
                MoteMaker.ThrowText(c.DrawPos, map, "*rushing*", 4f);
                Messages.Message("A millrace pronghorn wheeled beside " + p.LabelShort + " in the dark of the drowned watermill and ran off down the dry millrace as if the water were still in it, and " + p.LabelShort + " found themselves going with it, carried along like a leaf in the race. They will keep the pace up for a while.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- in the chaff (round 1031)
        static bool Hunting(Pawn f) { return f != null && !f.Dead && f.Spawned && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent; }

        static void Chaff(Map map, PitMapMemory mem)
        {
            List<Pawn> jellies = null;
            List<Pawn> all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int k = 0; k < all.Count; k++)
            {
                Pawn h = all[k];
                if (!Hunting(h) || h.Downed || h.MentalState == null || mem.chaffUntil.ContainsKey(h.thingIDNumber)) continue;
                if (jellies == null) { jellies = PitLido.Alive(map, ChaffDef); if (jellies.Count == 0) return; }
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i] != h && jellies[i].Position.InHorDistOf(h.Position, ChaffReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                mem.chaffUntil[h.thingIDNumber] = Find.TickManager.TicksGame + ChaffHold;
                try { h.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitMill.Chaff: " + e, 81224294); } catch { } }
                MoteMaker.ThrowText(j.DrawPos, map, "*chaff everywhere*", 4f);
                if (!mem.chaffShown)
                {
                    mem.chaffShown = true;
                    Messages.Message("The " + h.LabelShort + " went through a flock of chaff queleas in the drowned watermill, and they went up all round it like chaff thrown up off a winnowing floor, gold and everywhere, and when it settled the " + h.LabelShort + " had lost whoever it was after, and was turning round and round in it. It will be a while before it starts on anyone again.", new LookTargets(h), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        public static bool InTheChaff(Pawn f, Map map)
        {
            if (f == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            return mem != null && mem.chaffUntil.TryGetValue(f.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.sacksGround.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        // ---------------------------------------------------------------- sweepings (round 1525)
        public const string SweepingsDef = "OS_PitMillSweepings";

        static bool Sweep(Pawn p, Map map)
        {
            try
            {
                ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(SweepingsDef);
                if (td == null) return false;
                Thing t = ThingMaker.MakeThing(td);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                return true;
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitMill.Sweep: " + e, 81237402); } catch { } return false; }
        }

        static void Grind(Pawn p, Thing stones, Map map, string before)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.sacksGround.Count == 0;
            bool isNew = log != null && !log.sacksGround.Contains(Whose(i));
            if (isNew) log.sacksGround.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += GrindJoy;
            PitThoughts.Give(p, "OS_PitThought_Ground");
            bool swept = Sweep(p, map);
            MoteMaker.ThrowText(stones.DrawPos, map, "*the stones turn*", 5f);
            Messages.Message((before ?? "") + p.LabelShort + " read the tag on a sack against the wall of the drowned watermill, brought in to be ground and never collected: " + Whose(i) + ", for " + ForWhat(i) + ". " + p.LabelShort + " tipped it into the hopper, and the stones turned for them, slow and heavy, and the meal came down warm into the trough below, ground at last." + (swept ? " There was a little left in the corner of the trough when the sack was bagged, so " + p.LabelShort + " swept it into a twist of brown paper, the way the miller's boy used to, to take home." : "") + (first ? " And outside, the dry wheel turned over once, all the way round, with a sound like water going over it." : "") + (isNew ? " (" + Known(log) + " of " + Ordinary + " sacks.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // ---------------------------------------------------------------- the corn dolly, at home (round 1039)
    public class Building_PitHomeCornDolly : Building
    {
        int lastDay = -1, dinners;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeCornDollyDay", -1);
            Scribe_Values.Look(ref dinners, "osHomeCornDollyDinners", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != PitMill.DinnerHour) return;
                lastDay = day;
                dinners++;
                MoteMaker.ThrowText(DrawPos, Map, "*it rustles*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                PitLog log = PitLog.Get;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    bool crew = log != null && log.millCrew.Contains(p.LabelShort);
                    PitThoughts.Give(p, "OS_PitThought_HarvestHome", crew ? 1 : 0);
                }
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the mill's corn dolly: " + e, 81237019); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Days it has rustled at one o'clock: " + dinners + (log != null ? "\nThere for the last sack: " + log.millCrew.Count : "");
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
