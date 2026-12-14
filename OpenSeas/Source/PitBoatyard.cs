// THE DROWNED BOATYARD (round 1020), a stratum below the unbottom. A boatyard sunk whole at the top of the harbour: a
// slipway running down into the dark with a launching cradle on it (OS_PitFeature_Slipway), a shed with a half-built
// boat standing in its frames, a steam box for bending planks, ropes and blocks and tar pots, wide tarred planking
// (OS_PitBoatyardPlanking), and along the shed wall a board of sixteen boats' names, painted and never launched. By day
// caulking termites, tar stingless bees and canvas sailfish; at night keel bitterns, plumb-line cuttles, and the adze
// wolverine, which hunts. Very rarely the figurehead thylacoleo.
// Redesign 39 (9 Dec): these were a crab, a snail, a jelly, an eel, a cuttle, a shark and a whale. The defNames stay.
//  - A LAUNCH (round 1020). A diver who stands at a slipway (within Reach) LaunchLooks looks, once a dive each
//    (launchedBy), reads one of Boats off the board, one the colony has not launched yet if any (PitLog.boatsLaunched),
//    and launches it at last, down the slip and away into the dark, for whoever it was built for. LaunchJoy recreation
//    and OS_PitThought_Launched (+3). The first boat the colony ever launches, the half-built boat in the shed creaks
//    in its frames and moves an inch toward the slip. ErrorOnce 81224284 (the tick hook in PitHunt).
//  - Under sail (round 1021). A standing diver with a canvas sailfish within SailReach and something hunting within
//    SailThreat, once a dive each diver (sailedBy): the sailfish raises its sail and carries them off before the
//    current, SailMin to SailMax cells, to the standable cell (of those sampled) furthest from the hunter. The opposite
//    of the motor garage's tow. ErrorOnce 81224285.
//  - Pitch (round 1022). A tar stingless bee leaves warm pitch wherever it goes. Anything hunting that comes within
//    PitchReach of a tar stingless bee gets it on its feet and belly and is stuck in it: OS_PitTarred for a while (moving much
//    slower), and not again until it has worn off (the hediff is the cooldown). Unlike the garage's oil, which knocks a
//    hunter down for a moment, the pitch holds on. The first of a dive gets a message (pitchStuck). ErrorOnce 81224286.
//  - A shaving (round 1023, a danger with a catch). A hunting adze wolverine within ShaveReach of a diver takes a shaving
//    off them with its long curved claws, like an adze off a plank: one piece of their worn apparel, chosen at random,
//    loses ShaveFrac of its hit points (never below 1). Then the wolverine stops to look at the shaving curling away, a
//    short stun (ShaveStun), and it will not shave that diver again for ShaveCool ticks (shavedAt, by diver).
//    ErrorOnce 81224287.
//  - Showing true (round 1024). The plumb-line cuttle hangs dead straight down on its thread, like a plumb bob, and shows true for
//    anyone who looks. A diver within PlumbReach of one, once a dive each (trueBy), lines their eye up with it and
//    keeps the line: OS_PitTrue for a while (a steadier aim). ErrorOnce 81224288.
//  - The launching party (round 1025). At high water, PartyHour, once a dive (launchParty): if PartyCrowd or more
//    standing divers are within PartyReach of a slipway, they hold a launching party there. Together they launch a
//    boat off the board (Pick, the log, so it counts toward the last launch), one of them breaks a bottle over her bow
//    and names her, and all of them have PartyJoy recreation and OS_PitThought_LaunchParty (+4). Divers elsewhere on the
//    layer miss it: unlike the town hall's fete, you have to be at the slip.
//  - The figurehead thylacoleo (round 1026). The first time in a dive a standing diver comes within WhaleReach of it
//    (figureheadSeen), it goes down the slipway and out into the dark as if it were being launched, and every
//    name board in the shed comes loose: every diver on the layer catches one and launches her (Pick, the log,
//    LaunchJoy, OS_PitThought_Launched, and they count as having launched one, launchedBy). And the adze wolverine lays
//    down its edge: every adze wolverine on the layer stops hunting (RecoverFromState). ErrorOnce 81224289.
//  - Caulked behind (round 1027). A caulking termite within CaulkReach of a standing diver, once a dive each diver
//    (caulkedBy), follows them a little way and caulks every gap they came through, oakum and tar, as tight as a hull:
//    OS_PitCaulked for a while. While it lasts, nothing hunting further off than CaulkGap can start on them (the way
//    behind them is sealed: SealedBehind, a per-pair skip in PitHunt); anything closer still can. ErrorOnce 81224290.
//  - An even keel (round 1028). A diver of the colony in a mental break (any kind) who comes within KeelReach of a
//    keel bittern, once a dive each (keeledBy), sees it frozen dead straight, bill to the sky, like the keel of a boat stood on end
//    before anything else is built on it, and is righted: the break ends (RecoverFromState) and they have
//    OS_PitThought_EvenKeel (+3). ErrorOnce 81224291.
//  - The last launch (round 1029, the finale). When every boat on the board has been launched (PitLog.boatsLaunched
//    reaches Boats.Length), the next time divers are on the layer the half-built boat in the shed is found finished in
//    the night, her name board painted with the colony's own name, and she goes down the slip for them: every hunter on
//    the layer recovers, every diver there has their recreation filled, every colonist has OS_PitThought_LastLaunch (+6
//    there, +3 at home), and a letter tells it. Those there are remembered (PitLog.lastLaunchCrew). A ship in a bottle,
//    the half-built boat as she stood in her frames, is given to one of them, minified, as OS_PitHomeShipInBottle
//    (Building_PitHomeShipInBottle: at TideHour every morning she rocks on the tide in her bottle, and every awake
//    colonist in its room has OS_PitThought_HighWater, +3 for the crew of the last launch and +2 for the rest). Then
//    the boatyard is closed (PitLog.boatyardClosed; Closed, a hush in PitHunt). ErrorOnce 81224292.
//  - Also (round 1517): The boat in the frames, the last of the list, is the finale's own and can no longer come up
//    before the end. Everything that picks one (Pick) picks only from the others (Ordinary); the finale comes when
//    those are all done (Known), and the last one goes into PitLog.boatsLaunched at the finale. Saved lists keep them by
//    name, so an old save that already had the last one simply needs the ordinary ones it is missing.
//  - The steam box (round 1534). At the start of a dive the shed's steam box (OS_PitFeature_SteamBox, new art) stands
//    an open cell or two off one of the slipways (steamBoxPlaced): a long plank box on trestles with a copper boiler
//    under one end, and it is still steaming, though the fire under it went out on the night the water came. A diver
//    who comes within SteamReach of it, once a dive each (steamedBy), stands in its steam the way the planks were
//    stood in it to be bent for a frame, and every stiff joint in them eases: OS_PitSteamEased for a good while (pain
//    felt x0.6). A diver with a stiff back or stiff joints already (StiffDefs: a bad back, arthritis, frailty) comes
//    out of it bent as easily as a plank for a frame: the hediff's second stage (also Moving +0.08, Manipulation +0.05).
//    ErrorOnce 81237450.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitBoatyard
    {
        public const string Key = "Boatyard", SlipDef = "OS_PitFeature_Slipway", Floor = "OS_PitBoatyardPlanking", WhaleDef = "Fish_Pit_FigureheadWhale";
        public const float Reach = 2.5f, LaunchJoy = 0.15f, WhaleReach = 6f;
        public const int LaunchLooks = 2;
        public const string SailDef = "Fish_Pit_SailJelly";
        public const float SailReach = 2f, SailThreat = 8f;
        public const int SailMin = 6, SailMax = 10;
        public const string TarDef = "Fish_Pit_TarSnail", TarredDef = "OS_PitTarred";
        public const float PitchReach = 1.9f;
        public const string AdzeDef = "Fish_Pit_AdzeShark";
        public const float ShaveReach = 1.5f, ShaveFrac = 0.2f;
        public const int ShaveStun = 120, ShaveCool = 2500;
        public const string PlumbDef = "Fish_Pit_PlumbLineCuttle", TrueDef = "OS_PitTrue";
        public const float PlumbReach = 2f;
        public const int PartyHour = 11, PartyCrowd = 2;
        public const string CaulkDef = "Fish_Pit_CaulkingCrab", CaulkedDef = "OS_PitCaulked";
        public const float CaulkReach = 1.9f, CaulkGap = 6f;
        public const string KeelDef = "Fish_Pit_KeelEel";
        public const string HomeDef = "OS_PitHomeShipInBottle";
        public const float KeelReach = 2.5f;
        public const float PartyReach = 6f, PartyJoy = 0.2f;
        public const string SteamBoxDef = "OS_PitFeature_SteamBox", SteamedDef = "OS_PitSteamEased";
        public const float SteamReach = 2f;
        public static readonly string[] StiffDefs = { "BadBack", "Arthritis", "Frail" };
        static readonly string[] StiffWords = { "their bad back", "the arthritis in their knuckles", "their old bones" };

        // "the boat's name|who it was built for": sixteen boats named and never launched.
        public static readonly string[] Boats =
        {
            "Morning Star|a fisherman who had saved for her for eleven years",
            "Little Agnes|a grandfather, for his granddaughter's first summer",
            "Second Chance|a man whose first boat went down with all his nets",
            "The Vicar's Folly|the vicar, who could not swim",
            "Kittiwake|two sisters who meant to sail her round the point",
            "Hope and Plenty|the crab fishermen, shared between three families",
            "Brave Lass|the lifeboat crew, for practice",
            "Never Again|a man who swore he would never build another, and did",
            "Doris|nobody remembers who Doris was, but the name was painted on twice",
            "The Harbour Master|the old harbour master, for his retirement",
            "Gull|a boy who had painted the name on himself, crooked",
            "Fair Exchange|a man who swapped his cottage for her",
            "Mayflower|a couple who meant to go away in her, and never came back to say",
            "Silver Darling|the herring men, for the autumn shoals",
            "Patience|the boatbuilder's wife, who waited forty years for one of her own",
            "the boat in the frames on the night the water came|nobody knows: her name board is blank, and the paint pot is open beside it"
        };

        public static string Name(int i) { string s = Boats[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string ForWhom(int i) { string s = Boats[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The boat in the frames (the last of Boats) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Boats.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.boatsLaunched.Contains(Name(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.boatyardClosed && Known(fin) >= Ordinary) { LastLaunch(map, fin); return; }
            UnderSail(map, mem);
            if (!mem.figureheadSeen) Figurehead(map, mem);
            Caulk(map, mem);
            EvenKeel(map, mem);
            Pitch(map, mem);
            Shaving(map, mem);
            ShowTrue(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(SlipDef);
            if (def == null) return;
            List<Thing> slips = map.listerThings.ThingsOfDef(def);
            if (slips.Count == 0) return;
            try { SteamBox(map, mem, slips); }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBoatyard.SteamBox: " + e, 81237450); } catch { } }
            if (!mem.launchParty && GenLocalDate.HourOfDay(map) == PartyHour) LaunchParty(map, mem, slips);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.launchedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(slips, p.Position, Reach);
                if (t == null) { mem.slipNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.slipNear.TryGetValue(p.thingIDNumber, out n);
                mem.slipNear[p.thingIDNumber] = ++n;
                if (n < LaunchLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*the cradle creaks*", 3f); continue; }
                mem.slipNear.Remove(p.thingIDNumber);
                mem.launchedBy.Add(p.thingIDNumber);
                Launch(p, t, map);
            }
        }

        // ---------------------------------------------------------------- the steam box (round 1534)
        static void SteamBox(Map map, PitMapMemory mem, List<Thing> slips)
        {
            ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(SteamBoxDef);
            if (sd == null) return;
            if (!mem.steamBoxPlaced)
            {
                mem.steamBoxPlaced = true;
                if (map.listerThings.ThingsOfDef(sd).Count > 0) return;          // already in the shed (PitLayouts.BoatyardLayout)
                Thing slip = slips.RandomElement();
                IntVec3 c;
                if (!CellFinder.TryFindRandomCellNear(slip.Position, map, 8, x => x.Standable(map) && x.GetEdifice(map) == null && x.GetFirstItem(map) == null && x.GetFirstPawn(map) == null && !x.InHorDistOf(slip.Position, Reach + 1f), out c)
                    && !CellFinder.TryFindRandomCell(map, x => x.Standable(map) && x.GetEdifice(map) == null && x.GetFirstItem(map) == null && x.GetFirstPawn(map) == null, out c)) return;
                GenSpawn.Spawn(sd, c, map);
                return;
            }
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(SteamedDef);
            if (hd == null) return;
            List<Thing> boxes = map.listerThings.ThingsOfDef(sd);
            if (boxes.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.steamedBy.Contains(p.thingIDNumber)) continue;
                Thing box = Near(boxes, p.Position, SteamReach);
                if (box == null) continue;
                mem.steamedBy.Add(p.thingIDNumber);
                string stiff = null;
                foreach (Hediff h in p.health.hediffSet.hediffs)
                {
                    int k = Array.IndexOf(StiffDefs, h.def.defName);
                    if (k >= 0) { stiff = StiffWords[k]; break; }
                }
                Hediff old = p.health.hediffSet.GetFirstHediffOfDef(hd);
                if (old != null) p.health.RemoveHediff(old);
                Hediff eased = p.health.AddHediff(hd);
                if (stiff != null && eased != null) eased.Severity = 1f;
                MoteMaker.ThrowText(box.DrawPos, map, "*hssss*", 4f);
                Messages.Message("The steam box in the shed of the drowned boatyard was still steaming, though the fire under its boiler went out on the night the water came, and " + p.LabelShort + " stood in the warm white breath of it the way the planks were stood in it to be bent for a frame, until every stiff joint in them gave." + (stiff != null ? " Even " + stiff + " gave: they came out of it bent as easily as a plank for a frame, and will move and work the easier for it a good while." : " For a good while they will feel their knocks less."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the last launch (round 1029, the finale)
        static void LastLaunch(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.boatyardClosed = true;
            if (!log.boatsLaunched.Contains(Name(Boats.Length - 1))) log.boatsLaunched.Add(Name(Boats.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBoatyard.LastLaunch: " + e, 81224292); } catch { } }
            }
            var names = new List<string>();
            foreach (Pawn p in there)
            {
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
                names.Add(p.LabelShort);
                if (!log.lastLaunchCrew.Contains(p.LabelShort)) log.lastLaunchCrew.Add(p.LabelShort);
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastLaunch", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*down the slip she goes*", 6f);
            Find.LetterStack.ReceiveLetter("The last launch", col + " has launched every boat on the board of the drowned boatyard now, from Doris, painted on twice, to Patience, that the boatbuilder's wife waited forty years for, and every one of them has gone down the slip and away into the dark for whoever she was built for.\n\nAll but one: the half-built boat that stood in her frames in the shed on the night the water came. When " + names.ToCommaList(true) + " came down, she was not half-built any more. Somebody, nobody, had finished her in the night: planked, caulked, tarred, her mast stepped and her sail bent on, and she was standing on the launching cradle at the top of the slip. On her name board, in fresh white paint, still wet, was " + col + ".\n\nThey knocked out the chocks together and said her name out loud the way it is done, and she went down the slipway, slow, then quicker, and away into the dark, and she did not look back. The adze wolverine lay down with its claws folded under it and did not hunt anyone. The caulking termites went quiet in the mound. And on the bench in the shed, where she had stood in her frames, there was a bottle with her inside it, as she had been, half-built, and " + by.LabelShort + " put it in their pack.\n\nAt home, every morning at high water, she rocks in her bottle as if the tide had come in under her.\n\nThe boatyard is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.boatyardClosed;
        }

        // ---------------------------------------------------------------- an even keel (round 1028)
        static void EvenKeel(Map map, PitMapMemory mem)
        {
            List<Pawn> eels = null;
            List<Pawn> ps = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
            for (int k = 0; k < ps.Count; k++)
            {
                Pawn p = ps[k];
                if (p.Dead || p.Downed || !p.InMentalState || p.MentalState == null || mem.keeledBy.Contains(p.thingIDNumber)) continue;
                if (eels == null) { eels = PitLido.Alive(map, KeelDef); if (eels.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < eels.Count; i++) if (eels[i].Position.InHorDistOf(p.Position, KeelReach)) { c = eels[i]; break; }
                if (c == null) continue;
                mem.keeledBy.Add(p.thingIDNumber);
                try { p.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBoatyard.EvenKeel: " + e, 81224291); } catch { } }
                PitThoughts.Give(p, "OS_PitThought_EvenKeel");
                MoteMaker.ThrowText(c.DrawPos, map, "*steady*", 4f);
                Messages.Message("A keel bittern froze in front of " + p.LabelShort + " in the drowned boatyard, bill to the sky, oak-brown and dead straight and dead still, like the keel of a boat stood on end before a single frame is set on it, and " + p.LabelShort + " stopped where they were and looked at it, and came back to themselves. They are on an even keel again.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- caulked behind (round 1027)
        static void Caulk(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(CaulkedDef);
            if (hd == null) return;
            List<Pawn> crabs = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.caulkedBy.Contains(p.thingIDNumber)) continue;
                if (crabs == null) { crabs = PitLido.Alive(map, CaulkDef); if (crabs.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, CaulkReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                mem.caulkedBy.Add(p.thingIDNumber);
                try { if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBoatyard.Caulk: " + e, 81224290); } catch { } }
                MoteMaker.ThrowText(c.DrawPos, map, "*tap, tap, tap*", 4f);
                Messages.Message("Caulking termites in the drowned boatyard came up through the planking behind " + p.LabelShort + " and followed them a little way, and wherever they had come through, a gap in a fence, a door off its hinges, they worked in mud and oakum and tar with their heads, tap, tap, tap, as tight as a hull. For a while, nothing hunting from further off can come after them that way.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public static bool SealedBehind(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null || d.health == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            if (f.Position.InHorDistOf(d.Position, CaulkGap)) return false;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(CaulkedDef);
            return hd != null && d.health.hediffSet.HasHediff(hd);
        }

        // ---------------------------------------------------------------- the figurehead thylacoleo (round 1026)
        static void Figurehead(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.figureheadSeen = true;
                PitLog log = PitLog.Get;
                var done = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.boatsLaunched.Contains(Name(i));
                    if (isNew) log.boatsLaunched.Add(Name(i));
                    if (!mem.launchedBy.Contains(p.thingIDNumber)) mem.launchedBy.Add(p.thingIDNumber);
                    done.Add(p.LabelShort + " launched " + Name(i) + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += LaunchJoy;
                    PitThoughts.Give(p, "OS_PitThought_Launched");
                }
                int laid = 0;
                foreach (Pawn s in PitLido.Alive(map, AdzeDef))
                {
                    try { if (s.MentalState != null) { s.MentalState.RecoverFromState(); laid++; } }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBoatyard.Figurehead: " + e, 81224289); } catch { } }
                    MoteMaker.ThrowText(s.DrawPos, map, "*folds its claws*", 4f);
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*down the slip*", 6f);
                Messages.Message("The figurehead thylacoleo came down the slipway of the drowned boatyard, vast and navy and flecked with gilt like a carved lion off a ship's bow, slow, then quicker, and away into the dark, as if it were being launched, and in its wake every name board in the shed came loose and drifted down, and everyone down there caught one and launched her. " + string.Join("; ", done.ToArray()) + "." + (log != null ? " (" + Known(log) + " of " + Ordinary + " boats.)" : "") + (laid > 0 ? " And the adze wolverine watched it go, and folded its claws, and forgot all about the hunt." : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the launching party (round 1025)
        static void LaunchParty(Map map, PitMapMemory mem, List<Thing> slips)
        {
            for (int k = 0; k < slips.Count; k++)
            {
                Thing slip = slips[k];
                var guests = new List<Pawn>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Awake() && p.Position.InHorDistOf(slip.Position, PartyReach)) guests.Add(p);
                if (guests.Count < PartyCrowd) continue;
                mem.launchParty = true;
                int i = Pick();
                PitLog log = PitLog.Get;
                bool isNew = log != null && !log.boatsLaunched.Contains(Name(i));
                if (isNew) log.boatsLaunched.Add(Name(i));
                var names = new List<string>();
                foreach (Pawn p in guests)
                {
                    names.Add(p.LabelShort);
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += PartyJoy;
                    PitThoughts.Give(p, "OS_PitThought_LaunchParty");
                    MoteMaker.ThrowText(p.DrawPos, map, "*hooray!*", 3f);
                }
                Pawn by = guests.RandomElement();
                MoteMaker.ThrowText(slip.DrawPos, map, "*smash*", 5f);
                Messages.Message("High water at the drowned boatyard, eleven o'clock, and " + names.ToCommaList(true) + " were at the slip for it, so they held a launching party. They knocked out the chocks together, and " + by.LabelShort + " broke a bottle over her bow and said: I name this boat " + Name(i) + ", and may God bless her and all who sail in her. And down the slip she went, built for " + ForWhom(i) + ", with everybody cheering." + (isNew ? " (" + Known(log) + " of " + Ordinary + " boats.)" : ""), new LookTargets(slip), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- showing true (round 1024)
        static void ShowTrue(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(TrueDef);
            if (hd == null) return;
            List<Pawn> bobs = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.trueBy.Contains(p.thingIDNumber)) continue;
                if (bobs == null) { bobs = PitLido.Alive(map, PlumbDef); if (bobs.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < bobs.Count; i++) if (bobs[i].Position.InHorDistOf(p.Position, PlumbReach)) { c = bobs[i]; break; }
                if (c == null) continue;
                mem.trueBy.Add(p.thingIDNumber);
                try { if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBoatyard.ShowTrue: " + e, 81224288); } catch { } }
                MoteMaker.ThrowText(c.DrawPos, map, "*true*", 4f);
                Messages.Message("A plumb-line cuttle hung dead still beside " + p.LabelShort + " in the dark of the drowned boatyard, its grit-crusted grey mantle straight down from nothing on its one fine thread and its arms gathered to a point, like a plumb bob on its line, and " + p.LabelShort + " lined their eye up with it the way a shipwright checks a frame, and found they could keep the line. Their aim will be steadier for a while.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- a shaving (round 1023)
        static void Shaving(Map map, PitMapMemory mem)
        {
            List<Pawn> sharks = PitLido.Alive(map, AdzeDef);
            if (sharks.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            for (int k = 0; k < sharks.Count; k++)
            {
                Pawn s = sharks[k];
                if (!Hunting(s) || s.Downed) continue;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.apparel == null || !p.Position.InHorDistOf(s.Position, ShaveReach)) continue;
                    int at;
                    if (mem.shavedAt.TryGetValue(p.thingIDNumber, out at) && now - at < ShaveCool) continue;
                    var worn = new List<Apparel>();
                    foreach (Apparel a in p.apparel.WornApparel) if (a.def.useHitPoints && a.HitPoints > 1) worn.Add(a);
                    if (worn.Count == 0) continue;
                    mem.shavedAt[p.thingIDNumber] = now;
                    Apparel hit = worn.RandomElement();
                    int cut = Math.Max(1, (int)(hit.MaxHitPoints * ShaveFrac));
                    hit.HitPoints = Math.Max(1, hit.HitPoints - cut);
                    try { if (s.stances != null && s.stances.stunner != null) s.stances.stunner.StunFor(ShaveStun, p, false, false); }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBoatyard.Shaving: " + e, 81224287); } catch { } }
                    MoteMaker.ThrowText(s.DrawPos, map, "*a shaving curls off*", 4f);
                    Messages.Message("The adze wolverine came past " + p.LabelShort + " in the drowned boatyard close enough to take a shaving off them with its long curved claws, the way an adze takes a shaving off a plank: off their " + hit.LabelShort + ", a long thin curl of it. Then it stopped to watch the shaving drift away, as a shipwright does.", new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
                    break;
                }
            }
        }

        // ---------------------------------------------------------------- pitch (round 1022)
        static void Pitch(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(TarredDef);
            if (hd == null) return;
            List<Pawn> snails = PitLido.Alive(map, TarDef);
            if (snails.Count == 0) return;
            foreach (Pawn h in map.mapPawns.AllPawnsSpawned)
            {
                if (!Hunting(h) || h.Downed || h.health == null || h.health.hediffSet.HasHediff(hd)) continue;
                bool near = false;
                for (int i = 0; i < snails.Count; i++) if (snails[i] != h && snails[i].Position.InHorDistOf(h.Position, PitchReach)) { near = true; break; }
                if (!near) continue;
                try { h.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBoatyard.Pitch: " + e, 81224286); } catch { } }
                MoteMaker.ThrowText(h.DrawPos, map, "*stuck in the pitch*", 3f);
                if (!mem.pitchStuck)
                {
                    mem.pitchStuck = true;
                    Messages.Message("The " + h.LabelShort + " went over the planking of the drowned boatyard where tar stingless bees had been, and the warm pitch they leave took hold of its feet and its belly, and it is dragging itself along now, slow and sticky, like a boat on a dry slip.", new LookTargets(h), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        // ---------------------------------------------------------------- under sail (round 1021)
        static bool Hunting(Pawn f) { return f != null && !f.Dead && f.Spawned && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent; }

        static void UnderSail(Map map, PitMapMemory mem)
        {
            List<Pawn> sails = null;
            List<Pawn> hunters = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.sailedBy.Contains(p.thingIDNumber)) continue;
                if (sails == null) { sails = PitLido.Alive(map, SailDef); if (sails.Count == 0) return; }
                Pawn j = null;
                for (int i = 0; i < sails.Count; i++) if (sails[i].Position.InHorDistOf(p.Position, SailReach)) { j = sails[i]; break; }
                if (j == null) continue;
                if (hunters == null) { hunters = new List<Pawn>(); foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a) && !a.Downed) hunters.Add(a); if (hunters.Count == 0) return; }
                Pawn h = null;
                for (int i = 0; i < hunters.Count; i++) if (hunters[i].Position.InHorDistOf(p.Position, SailThreat)) { h = hunters[i]; break; }
                if (h == null) continue;
                IntVec3 to = AwayFrom(map, p, h);
                if (!to.IsValid) continue;
                mem.sailedBy.Add(p.thingIDNumber);
                try { p.Position = to; p.Notify_Teleported(true, true); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBoatyard.UnderSail: " + e, 81224285); } catch { } }
                MoteMaker.ThrowText(p.DrawPos, map, "*under sail*", 4f);
                Messages.Message("A canvas sailfish in the drowned boatyard raised its great fin like a sail catching the wind as the " + h.LabelShort + " came for " + p.LabelShort + ", and took them under it, and ran before the current with them across the yard, out of its reach.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // The standable, empty cell SailMin to SailMax from the diver that is furthest from the hunter, of those sampled.
        static IntVec3 AwayFrom(Map map, Pawn d, Pawn h)
        {
            IntVec3 best = IntVec3.Invalid;
            float bestDist = -1f;
            for (int k = 0; k < 20; k++)
            {
                IntVec3 c;
                if (!CellFinder.TryFindRandomCellNear(d.Position, map, SailMax, x => x.Standable(map) && x.GetFirstPawn(map) == null && !x.InHorDistOf(d.Position, SailMin), out c)) continue;
                float r = h.Position.DistanceTo(c);
                if (r > bestDist) { bestDist = r; best = c; }
            }
            return best;
        }

        // ---------------------------------------------------------------- a launch (round 1020)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.boatsLaunched.Contains(Name(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        static void Launch(Pawn p, Thing slip, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.boatsLaunched.Count == 0;
            bool isNew = log != null && !log.boatsLaunched.Contains(Name(i));
            if (isNew) log.boatsLaunched.Add(Name(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += LaunchJoy;
            PitThoughts.Give(p, "OS_PitThought_Launched");
            MoteMaker.ThrowText(slip.DrawPos, map, "*down the slip she goes*", 5f);
            Messages.Message(p.LabelShort + " read a name off the board on the shed wall of the drowned boatyard, painted on a boat that was built and never launched: " + Name(i) + ", built for " + ForWhom(i) + ". " + p.LabelShort + " knocked out the chocks, said her name out loud the way it is done, and she went down the slipway, slow, then quicker, and away into the dark, launched at last." + (first ? " And in the shed, the half-built boat standing in her frames creaked all along her ribs and moved an inch toward the slip, as if she had been waiting her turn." : "") + (isNew ? " (" + Known(log) + " of " + Ordinary + " boats.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // ---------------------------------------------------------------- the ship in a bottle, at home (round 1029)
    public class Building_PitHomeShipInBottle : Building
    {
        public const int TideHour = 6;
        int lastDay = -1, tides;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeShipInBottleDay", -1);
            Scribe_Values.Look(ref tides, "osHomeShipInBottleTides", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != TideHour) return;
                lastDay = day;
                tides++;
                MoteMaker.ThrowText(DrawPos, Map, "*she rocks on the tide*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                PitLog log = PitLog.Get;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    bool crew = log != null && log.lastLaunchCrew.Contains(p.LabelShort);
                    PitThoughts.Give(p, "OS_PitThought_HighWater", crew ? 1 : 0);
                }
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the boatyard's ship in a bottle: " + e, 81237018); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Mornings she has rocked on the tide: " + tides + (log != null ? "\nCrew of the last launch: " + log.lastLaunchCrew.Count : "");
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
