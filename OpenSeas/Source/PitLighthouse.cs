// THE DROWNED LIGHTHOUSE (round 730), a stratum below the unbottom. A lighthouse drowned whole on its rock, red and
// white bands gone pink and grey, and upside down: its door is at the top, and inside, the spiral stairs
// (OS_PitFeature_SpiralStair) go down, not up, round and round into the dark, and at the bottom the great lamp is
// still lit, still turning. By day lens jellies drift in the stairwells, foghorn cods low, and stair wallcreepers
// (stair eels until redesign 83) go down the steps; at night wick firehawks (wick octopuses until redesign 83) go
// round lighting the lamps, beam rays glide over the rocks, and the wrecker
// angler swings its false light and hunts. Very rarely the lightkeeper comes up the stair at dusk, an enormous old
// grouper.
//  - DOWN TO THE LAMP (round 730). A diver who stands on a spiral stair (within Reach) DownLooks looks goes down to
//    the lamp, once a dive each (sawLamp): "went down to the lamp" (+4). The first time in a dive (lampDazzled), the
//    beam goes round the whole layer: every wild hunter on it is dazzled (stunned, Dazzle ticks) and turns off
//    whoever it was after, and the message says so.
//  - THE KEEPER'S LOG (round 731). Every first descent to the lamp in a dive writes an entry in the keeper's log
//    (PitLog.keeperLog), in the keeper's hand: the date, the hour, who came down, how many were dazzled, and a remark
//    (Remarks). The first entry ever brings the logbook home (OS_PitKeeperLog, beside the diver): read at home
//    (CompUseEffect_PitKeeperLog) it shows every entry, the last one always the latest dive, and the reader is "read the
//    keeper's log" (+2).
//    Round 1437: the remark knows the colony. While anything hostile is a threat on a home map, the entry's remark is
//    "Saw fires on the shore." instead (Shore). And the logbook within the sushi bar's stock radius is read aloud
//    there, its last entry, and the room goes quiet for it (ReadAloud, LogStars, a review hook).
//  - LENS GLASS (round 732). A lens jelly, butchered, leaves a curved, ringed piece of glass like a piece of a
//    lighthouse lens (OS_PitLensGlass, PitKeepsakes): beautiful at home, with a pale glow, and on or by the sushi bar
//    (Rainbows, a review hook) it throws rainbows across the counter: RainbowStars.
//    Round 1440 (Assistant): a diver who has trimmed the wick on AssistantDives dives (PitLog.trimIds/trimDives) is made
//    assistant keeper for good (PitLog.assistantKeeper), with a letter: they can always find the stairs in fog, and the
//    keeper's log calls them "Asst. keeper" when they come down.
//  - THE FALSE LIGHT (round 733). At night the wrecker angler swings its false light. A diver who has been down to the
//    true lamp this dive (sawLamp) knows it for what it is, and it cannot lure them: it does not turn on them
//    (TrueLight, from PitHunt). A diver who has not is warned once a dive (lured) when they first see it within
//    LureSight. Butchered, it leaves its lure (OS_PitFalseLight, PitKeepsakes): a warm yellow light at home that needs
//    no fuel, and is honest now.
//    Round 1442 (CompPitFalseLight): at home, set down out of doors at night (LureFrom to LureTo), the false light goes
//    back to its old trade: once an hour up to LureCount wild animals that are not predators, within LureReach, come
//    walking to it, slowly, as if to a lit window ("*a light*"), a hunter's bait. A message the first night it draws one
//    (PitLog.lureTold). Indoors it is only a warm light.
//  - TRIMMING THE WICK (round 734). A diver who keeps beside the lightkeeper (the rare visitor, alive) KeeperLooks
//    looks is led down a stair by it to trim the lamp's wick, once a dive (wickTrimmed): "trimmed the lamp's wick" (+5),
//    a line in the keeper's log, and from then on the lamp burns brighter and its beam goes round the whole layer every
//    hour (beamHour) for the rest of the dive, dazzling every hunter each time.
//  - FOG (round 735). Once a dive, at an hour of its own (fogHour, FogFrom to FogTo), a fog comes in on the drowned
//    lighthouse for FogHours hours (fogState; Fog weather if the game has it). In it every hunter sees FogSight as far
//    (PitHunt). But a diver cannot find a spiral stair in it either unless a foghorn cod is lowing by it (within
//    CodReach): the cods low the whole time, BWOOOM, and that is how the stairs are found.
//    Round 1439 (Lost, CompUseEffect_PitFogJar): once a dive, in the fog, a diver with no foghorn cod lowing within
//    CodReach and nobody else within LostAlone is lost in it, one time in LostOdds a look: they wander out of it
//    LostMin to LostMax cells away ("lost in the fog", -1), with a jar of the fog in their hands that they don't remember
//    filling (OS_PitFogJar). Opened at home, the jar lets the fog out over the colony (Fog weather), which helps when
//    something is shooting at it.
//  - A LIGHTHOUSE AT HOME (round 736). Built from a piece of lens glass, a wrecker's false light and steel: a little
//    red-and-white lighthouse lamp (OS_PitLighthouseLamp, Building_PitLighthouseLamp). It lights its corner, and at
//    night, once an hour, its beam goes round: every hostile within Sweep is dazzled for HomeDazzle ticks.
//    Round 1441 (Trim): a colonist who has trimmed the real wick (PitLog.trimIds, or the assistant keeper) coming within
//    TrimReach of the lamp, awake, trims it too ("*snip*"), at most once a season (trimmedAt): for TrimLasts after, its
//    beam reaches TrimSweep times as far and dazzles twice as long. A message each time.
//    Crossing beams (Cross): a hostile caught by the beam of one lamp while it stands within the reach of another lamp
//    is where the beams cross, and is dazzled twice as long ("*caught where the beams cross*"), so two lamps at opposite
//    ends of the colony make a dazzling middle. A lost trader (Ship): on a night of fog at home (any weather with Fog in
//    its name, the fog jar's included), a lamp within ShoreReach of the sea, as its beam goes round, ShipOdds an hour,
//    brings in a trader that was lost at sea: a trader caravan comes ashore just below the lamp (TraderCaravanArrival
//    with its spawnCenter there), at most once a season a map (shipAt, on any lamp).
//  - WICK-LIGHTS (round 737). The wick firehawks go round at night lighting the lamps: in fog, a stair with a wick
//    firehawk by it (within WickReach) is lit and can be found, as if a foghorn cod were lowing there. Butchered, a wick
//    firehawk leaves a wick-light (OS_PitWickLight, PitKeepsakes): a diver carrying one can always find a stair in fog.
//    Round 1438 (CompPitWickLight): at home a wick-light glows warm wherever it is set down; and five or more of them
//    (counted by stack) within CandleReach of somebody eating at a table, of an evening (CandleFrom to CandleTo), make
//    it a candlelit dinner ("candlelit dinner", +3).
//  - COUNTING THE STEPS (round 738). By day, a diver who keeps beside a stair wallcreeper (within Reach + 1) EelLooks looks
//    goes down with it, counting, once a dive (stepsCounted): there are BaseSteps + PitLog.stairSteps steps, one more
//    than the last time anyone counted, every time. "counted the lighthouse steps" (+2), and the keeper's log notes it.
//    Round 1455: one count in MiscountOdds comes out wrong (off by a step or three), and the log corrects itself: the
//    number the diver wrote fades and the right one comes up in its place, in the keeper's hand.
//  - RELIEVED OF DUTY (round 739, the finale). When the keeper's log reaches ReliefEntries entries, once ever
//    (PitLog.keeperRelieved), the keeper writes one more: relieved of duty, the light is the colony's now. A letter,
//    "the light is ours" (+5) for every colonist, the keeper's brass telescope (OS_PitKeeperTelescope, minified, with
//    the diver), and from then on every lighthouse lamp at home sweeps RelievedSweep instead of Sweep.
//    Round 1443 (Hand): after that, the log goes on, but not in the keeper's hand: each new entry is in the hand of the
//    colony's keeper (the assistant keeper if there is one, else whoever came down), who doesn't remember writing it,
//    with a remark of the colony's own (OurRemarks), and its message says whose hand it is.
//    Round 1577 (Building_PitKeeperTelescope): the keeper's telescope at home is somewhere to sit and look out from, out
//    of doors (OS_LookThroughKeeperTelescope, recreation), and at night (LookFrom to LookTo), once a night, whoever is
//    looking through it sees something a day early: lights coming that mean harm, if a raid is queued for the map within
//    a day (a warning); else, at most once a season (ShipEvery), ShipOdds, a ship's lights steering in (or lanterns on the
//    far road inland), and a trader caravan is queued for ShipMin to ShipMax ticks on; else StormOdds a storm, which comes
//    in StormMin to StormMax ticks on (stormAt); else a whale (or something enormous inland), or, BeamOdds, a light going
//    round far out where there is nothing: the drowned lighthouse's own. "looked out through the keeper's telescope"
//    (OS_PitThought_KeeperTelescope, a stage for each).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitLighthouse
    {
        public const string Key = "Lighthouse", StairDef = "OS_PitFeature_SpiralStair", KeeperDef = "Fish_Pit_Lightkeeper";
        public const float Reach = 1.5f;
        public const int DownLooks = 2, Dazzle = 900;
        public const int ReliefEntries = 12;
        public const string TelescopeDef = "OS_PitKeeperTelescope";
        public const string LogDef = "OS_PitKeeperLog", LensDef = "OS_PitLensGlass";
        public const float RainbowStars = 0.1f, LureSight = 9f;
        public const string WreckerDef = "Fish_Pit_WreckerAngler", LureDef = "OS_PitFalseLight";
        public const int EelLooks = 2, BaseSteps = 112;
        public const float MiscountOdds = 0.2f;
        public const string EelDef = "Fish_Pit_StairEel";
        public const int KeeperLooks = 2, FogFrom = 3, FogTo = 20, FogHours = 3;
        public const float FogSight = 0.5f, CodReach = 6f, WickReach = 3f;
        public const string WickOctDef = "Fish_Pit_Wickfish", WickDef = "OS_PitWickLight";
        public const string CodDef = "Fish_Pit_FoghornCod", HomeLampDef = "OS_PitLighthouseLamp";
        // the log after the keeper is relieved, in a colonist's hand (round 1443)
        static readonly string[] OurRemarks = {
            "Lamp lit. Ours now. Glass cleaned, both sides, to be sure.", "Came down to check on it. It was fine. It is always fine.",
            "Wick trimmed the way we were shown.", "Nobody here but the lamp. Kept it company a while.",
            "Counted the stairs. Didn't write the number down. Some things should be let be.", "Light kept. All well at home, last we looked.",
        };

        static Pawn Hand(Pawn p)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.assistantKeeper < 0) return p;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists) if (c.thingIDNumber == log.assistantKeeper) return c;
            return p;
        }

        static readonly string[] Remarks = {
            "Lamp lit and turning. Glass clean.", "Wick trimmed. Oil enough.", "Fog none. Sea over everything, as usual.",
            "No ships. There are never ships.", "Something large passed the rock at the third hour; I did not look.",
            "The stairs are one step longer than yesterday. I counted.", "Visitor polite. Wiped feet.", "Glass cleaned twice. It is always the outside.",
            "A wrecker's light seen to the north. Ignored it. Lamp is the only true light here.", "Wrote to the Board again. No reply.",
            "Foghorns lowing all morning. No fog.", "Keeper well. Keeper is always well." };

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(StairDef);
            if (def == null) return;
            List<Thing> stairs = map.listerThings.ThingsOfDef(def);
            if (stairs.Count == 0) return;
            try { Weather(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] fog on the drowned lighthouse: " + e, 81224123); }
            try { if (mem.fogState == 1) Lost(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] lost in the fog: " + e, 81237121); }
            bool fog = mem.fogState == 1;
            var cods = fog ? Cods(map) : null;
            if (fog) cods.AddRange(Wicks(map));
            if (!mem.stepsCounted) Steps(map, mem);
            if (!mem.wickTrimmed) Keeper(map, mem);
            else
            {
                int hour = GenLocalDate.HourOfDay(map) + 24 * GenLocalDate.DayOfYear(map);
                if (hour != mem.beamHour)
                {
                    mem.beamHour = hour;
                    int n = Beam(map);
                    if (n > 0) Messages.Message("The beam of the drowned lighthouse's lamp, burning brighter since its wick was trimmed, has gone round again, and everything that hunts out there stopped dead in it (" + n + ").", MessageTypeDefOf.PositiveEvent, false);
                }
            }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.sawLamp.Contains(p.thingIDNumber)) continue;
                Thing stair = Near(stairs, p.Position, Reach);
                if (stair == null) { mem.stairDown.Remove(p.thingIDNumber); continue; }
                if (fog && !CodBy(cods, stair.Position) && !Carries(p, WickDef) && !IsAssistant(p)) { if (Rand.Chance(0.3f)) MoteMaker.ThrowText(p.DrawPos, map, "*can't see the stair*", 2f); continue; }
                int n;
                mem.stairDown.TryGetValue(p.thingIDNumber, out n);
                mem.stairDown[p.thingIDNumber] = ++n;
                if (n < DownLooks) { MoteMaker.ThrowText(stair.DrawPos, map, "*down, and round*", 2f); continue; }
                mem.stairDown.Remove(p.thingIDNumber);
                mem.sawLamp.Add(p.thingIDNumber);
                PitThoughts.Give(p, "OS_PitThought_Lamp");
                MoteMaker.ThrowText(stair.DrawPos, map, "*the lamp*", 4f);
                int dazzled = 0;
                if (!mem.lampDazzled)
                {
                    mem.lampDazzled = true;
                    dazzled = Beam(map);
                }
                if (dazzled > 0 || !mem.lampLogged)
                {
                    mem.lampLogged = true;
                    try { Write(p, map, dazzled); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the keeper's log: " + e, 81224120); }
                }
                try { Relief(p, map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the keeper relieved: " + e, 81224125); }
                Messages.Message(p.LabelShort + " has gone down a spiral stair in the drowned lighthouse, round and round, down, not up, to the bottom, and there is the lamp: lit, behind its great ringed glass, turning, slowly." + (dazzled > 0 ? " Its beam went out over the whole layer and round, and everything that hunts out there stopped dead in it, dazzled (" + dazzled + ")." : mem.lampDazzled ? " Its beam goes over them and away." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the keeper's log (round 731)
        static void Write(Pawn p, Map map, int dazzled)
        {
            PitLog log = PitLog.Get;
            if (log == null) return;
            Map home = CesspitDiving.Surface();
            string date;
            try { date = GenDate.DateFullStringAt(Find.TickManager.TicksAbs, Find.WorldGrid.LongLatOf((home ?? map).Tile)); }
            catch (Exception) { date = "Day " + (GenDate.DaysPassed + 1); }
            int h = GenLocalDate.HourOfDay(map);
            string entry = date + ", " + (h < 10 ? "0" : "") + h + ":00. " + (IsAssistant(p) ? "Asst. keeper " : "") + p.LabelShort + " came down the stair. "
                + (dazzled > 0 ? dazzled + (dazzled == 1 ? " beast" : " beasts") + " in the beam. " : "")
                + (Shore() ? "Saw fires on the shore." : log.keeperRelieved ? OurRemarks[Rand.Range(0, OurRemarks.Length)] : Remarks[Rand.Range(0, Remarks.Length)]);
            bool first = log.keeperLog.Count == 0;
            log.keeperLog.Add(entry);
            if (!first && log.keeperRelieved)
            {
                Pawn hand = Hand(p);
                Messages.Message("In the drowned lighthouse, the keeper's log has a new entry, not in the keeper's hand any more: in " + hand.LabelShort + "'s. " + hand.LabelShort + " doesn't remember writing it. \"" + entry + "\"", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            if (!first) { Messages.Message("In the drowned lighthouse, the keeper's log has a new entry, in the keeper's hand, though nobody saw the keeper: \"" + entry + "\"", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false); return; }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LogDef);
            if (def == null) return;
            Thing book = ThingMaker.MakeThing(def);
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(book)) GenPlace.TryPlaceThing(book, p.Position, map, ThingPlaceMode.Near);
            Find.LetterStack.ReceiveLetter("The keeper's log", "At the bottom of the stair in the drowned lighthouse, on a shelf by the lamp, under a brass weight, was a logbook, open, and the ink on the last line still wet:\n\n\"" + entry + "\"\n\n" + p.LabelShort + " has it. Every time anyone goes down to the lamp, there will be another entry, in the same hand, though nobody sees who writes them. It can be read at home.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        // ---------------------------------------------------------------- fog (round 735)
        public static bool Fogged(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && mem.fogState == 1;
        }

        static void Weather(Map map, PitMapMemory mem)
        {
            if (mem.fogHour < 0) mem.fogHour = Rand.Range(FogFrom, FogTo);
            int h = GenLocalDate.HourOfDay(map);
            if (mem.fogState == 0 && h == mem.fogHour)
            {
                mem.fogState = 1;
                WeatherDef fogw = DefDatabase<WeatherDef>.GetNamedSilentFail("Fog");
                if (fogw != null) map.weatherManager.TransitionTo(fogw);
                Messages.Message("A fog has come in on the drowned lighthouse, under the sea, thick and white, and you can't see your hand. Everything that hunts sees half as far in it. But the spiral stairs are lost in it too, except where the foghorn cods are lowing by them: BWOOOM.", MessageTypeDefOf.NeutralEvent, false);
            }
            else if (mem.fogState == 1 && (h - mem.fogHour + 24) % 24 >= FogHours)
            {
                mem.fogState = 2;
                map.weatherManager.TransitionTo(WeatherDefOf.Clear);
                Messages.Message("The fog on the drowned lighthouse has lifted.", MessageTypeDefOf.NeutralEvent, false);
            }
            if (mem.fogState == 1)
            {
                var cods = Cods(map);
                for (int i = 0; i < cods.Count; i++) if (Rand.Chance(0.15f)) MoteMaker.ThrowText(cods[i].DrawPos, map, "*BWOOOM*", 3f);
            }
        }

        public const float LostOdds = 0.05f, LostAlone = 6f;
        public const int LostMin = 20, LostMax = 40;
        public const string FogJarDef = "OS_PitFogJar";

        // lost in the fog, and out of it somewhere else, with the fog in a jar (round 1439)
        static void Lost(Map map, PitMapMemory mem)
        {
            if (mem.fogLost) return;
            var cods = Cods(map);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !Rand.Chance(LostOdds)) continue;
                bool heard = false;
                for (int i = 0; i < cods.Count; i++) if (cods[i].Position.InHorDistOf(p.Position, CodReach)) { heard = true; break; }
                if (heard) continue;
                bool alone = true;
                foreach (Pawn o in map.mapPawns.FreeColonistsSpawned) if (o != p && o.Position.InHorDistOf(p.Position, LostAlone)) { alone = false; break; }
                if (!alone) continue;
                IntVec3 from = p.Position, to;
                if (!CellFinder.TryFindRandomCellNear(from, map, LostMax, delegate (IntVec3 c) { return c.Standable(map) && !c.InHorDistOf(from, LostMin) && map.reachability.CanReach(from, c, Verse.AI.PathEndMode.OnCell, TraverseParms.For(p)); }, out to)) continue;
                mem.fogLost = true;
                if (p.jobs != null) p.jobs.StopAll();
                p.Position = to; p.Notify_Teleported(true, false);
                PitThoughts.Give(p, "OS_PitThought_LostInFog");
                ThingDef jar = DefDatabase<ThingDef>.GetNamedSilentFail(FogJarDef);
                if (jar != null)
                {
                    Thing j = ThingMaker.MakeThing(jar);
                    if (p.inventory == null || !p.inventory.innerContainer.TryAdd(j)) GenPlace.TryPlaceThing(j, p.Position, map, ThingPlaceMode.Near);
                }
                MoteMaker.ThrowText(p.DrawPos, map, "*...where?*", 3.5f);
                Messages.Message(p.LabelShort + " lost everyone in the fog on the drowned lighthouse, and no foghorn to go by, and walked, and walked, and came out of it somewhere else altogether, a long way off, holding a jar with a cork in it, full of the fog. They don't remember filling it.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
        }

        static List<Pawn> Cods(Map map)
        {
            var cods = new List<Pawn>();
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == CodDef) cods.Add(f);
            }
            return cods;
        }

        static bool CodBy(List<Pawn> cods, IntVec3 at)
        {
            if (cods == null) return true;
            for (int i = 0; i < cods.Count; i++)
            {
                FishPawn f = cods[i] as FishPawn;
                float r = f != null && f.Fish != null && f.Fish.defName == WickOctDef ? WickReach : CodReach;
                if (cods[i].Position.InHorDistOf(at, r)) return true;
            }
            return false;
        }

        // ---------------------------------------------------------------- wick-lights (round 737)
        // The wick firehawks light the stairs at night.
        static List<Pawn> Wicks(Map map)
        {
            var wicks = new List<Pawn>();
            if (!PitBiomes.NightNow()) return wicks;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == WickOctDef) wicks.Add(f);
            }
            return wicks;
        }

        static bool Carries(Pawn p, string defName)
        {
            if (p.inventory == null) return false;
            ThingOwner held = p.inventory.innerContainer;
            for (int i = 0; i < held.Count; i++) if (held[i].def.defName == defName) return true;
            return false;
        }

        // ---------------------------------------------------------------- counting the steps (round 738)
        static void Steps(Map map, PitMapMemory mem)
        {
            var eels = new List<Pawn>();
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == EelDef) eels.Add(f);
            }
            if (eels.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Pawn eel = null;
                for (int i = 0; i < eels.Count; i++) if (eels[i].Position.InHorDistOf(p.Position, Reach + 1f)) { eel = eels[i]; break; }
                if (eel == null) { mem.eelNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.eelNear.TryGetValue(p.thingIDNumber, out n);
                mem.eelNear[p.thingIDNumber] = ++n;
                if (n < EelLooks) { MoteMaker.ThrowText(eel.DrawPos, map, "*flick*", 2f); continue; }
                mem.eelNear.Clear();
                mem.stepsCounted = true;
                PitLog log = PitLog.Get;
                int before = log != null ? log.stairSteps : 0;
                if (log != null) log.stairSteps++;
                int steps = BaseSteps + before + 1;
                PitThoughts.Give(p, "OS_PitThought_CountedSteps");
                if (before > 0 && Rand.Chance(MiscountOdds))
                {
                    int off = Rand.RangeInclusive(1, 3) * (Rand.Bool ? 1 : -1);
                    int said = steps + off;
                    MoteMaker.ThrowText(p.DrawPos, map, said + "?", 4f);
                    if (log != null && log.keeperLog.Count > 0)
                    {
                        int h0 = GenLocalDate.HourOfDay(map);
                        log.keeperLog.Add("Same day, " + (h0 < 10 ? "0" : "") + h0 + ":00. " + p.LabelShort + " counted the stair: " + steps + ". (" + said + " struck out.) Easy to lose count on the turn. " + steps + ".");
                    }
                    Messages.Message(p.LabelShort + " has gone down a spiral stair of the drowned lighthouse behind a stair wallcreeper, counting, and made it " + said + " steps to the lamp, and wrote it in the keeper's log beside the last count. While they watched, the ink of their " + said + " went thin and grey and ran, and under it, in the keeper's square hand, was " + steps + ". It is always one more than last time. The log knows.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    return;
                }
                MoteMaker.ThrowText(p.DrawPos, map, steps.ToString(), 4f);
                if (log != null && log.keeperLog.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    log.keeperLog.Add("Same day, " + (h < 10 ? "0" : "") + h + ":00. " + p.LabelShort + " counted the stair: " + steps + ". I make it " + steps + " too. It was " + (steps - 1) + ".");
                }
                Messages.Message(p.LabelShort + " has gone down a spiral stair of the drowned lighthouse behind a stair wallcreeper, flicking its red wings at every step, round and round, counting: " + steps + " steps to the lamp." + (before > 0 ? " Last time anybody counted, it was " + (steps - 1) + ". It is always one more." : " Somebody should count again next time."), new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- trimming the wick (round 734)
        static void Keeper(Map map, PitMapMemory mem)
        {
            Pawn keeper = null;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == KeeperDef) { keeper = f; break; }
            }
            if (keeper == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                if (!keeper.Position.InHorDistOf(p.Position, 3f)) { mem.keeperNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.keeperNear.TryGetValue(p.thingIDNumber, out n);
                mem.keeperNear[p.thingIDNumber] = ++n;
                if (n < KeeperLooks) { MoteMaker.ThrowText(keeper.DrawPos, map, "*a slow, patient look*", 3f); continue; }
                mem.keeperNear.Clear();
                mem.wickTrimmed = true;
                mem.beamHour = GenLocalDate.HourOfDay(map) + 24 * GenLocalDate.DayOfYear(map);
                PitThoughts.Give(p, "OS_PitThought_TrimmedWick");
                int dazzled = Beam(map);
                PitLog log = PitLog.Get;
                if (log != null && log.keeperLog.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    log.keeperLog.Add("Same day, " + (h < 10 ? "0" : "") + h + ":00. Wick trimmed, with help. " + p.LabelShort + " has steady hands. Lamp burning bright.");
                }
                MoteMaker.ThrowText(keeper.DrawPos, map, "*snip*", 4f);
                try { Assistant(p); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the assistant keeper: " + e, 81237123); }
                Find.LetterStack.ReceiveLetter("The lightkeeper", "The lightkeeper, the enormous old grouper that comes up the drowned lighthouse's stair at dusk, looked at " + p.LabelShort + " for a long time with its small patient eyes, and turned, and went down the nearest stair, slowly, and looked back; and " + p.LabelShort + " followed it, round and round, down, to the lamp.\n\nThe wick was long and smoking. There were scissors on a hook. " + p.LabelShort + " trimmed it, and the flame stood up white and steady, and the lamp burned brighter than it has in a long time, and the old fish watched, and seemed satisfied, and went back up.\n\nFor the rest of this dive the beam goes round the whole layer every hour, and everything that hunts stops dead in it" + (dazzled > 0 ? " (" + dazzled + " just now)." : "."), LetterDefOf.PositiveEvent, new LookTargets(p));
                return;
            }
        }

        public const int AssistantDives = 3;

        static bool IsAssistant(Pawn p)
        {
            PitLog log = PitLog.Get;
            return log != null && log.assistantKeeper == p.thingIDNumber;
        }

        // three dives trimming the wick, and the lightkeeper takes them on (round 1440)
        static void Assistant(Pawn p)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.assistantKeeper >= 0) return;
            int i = log.trimIds.IndexOf(p.thingIDNumber);
            if (i < 0) { log.trimIds.Add(p.thingIDNumber); log.trimDives.Add(0); i = log.trimIds.Count - 1; }
            log.trimDives[i]++;
            if (log.trimDives[i] < AssistantDives) return;
            log.assistantKeeper = p.thingIDNumber;
            if (log.keeperLog.Count > 0) log.keeperLog.Add("Same day. Took on an assistant keeper today: " + p.LabelShort + ". Third time trimming the wick; steady hands every time. Shown where the scissors are kept.");
            Find.LetterStack.ReceiveLetter("Assistant keeper", "This is the third dive " + p.LabelShort + " has gone down with the lightkeeper to trim the drowned lighthouse's wick, and this time, when it was done, the old grouper did not go back up at once. It looked at " + p.LabelShort + ", and then at the hook where the scissors hang, and then at " + p.LabelShort + " again.\n\nThey are the assistant keeper now. The keeper's log says so, in the keeper's hand. They can find the stairs in the thickest fog, the way a keeper can, and when they come down the log says who came.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        // ---------------------------------------------------------------- the false light (round 733)
        // From PitHunt: the wrecker angler cannot lure a diver who has seen the true lamp this dive; a diver who has not
        // is warned the first time it shows them its light.
        public static bool TrueLight(Pawn d, FishPawn f, Map map)
        {
            if (f == null || f.Fish == null || f.Fish.defName != WreckerDef || d == null) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return false;
            if (mem.sawLamp.Contains(d.thingIDNumber))
            {
                if (!mem.lured.Contains(d.thingIDNumber))
                {
                    mem.lured.Add(d.thingIDNumber);
                    MoteMaker.ThrowText(f.DrawPos, map, "*a false light*", 3f);
                    Messages.Message(d.LabelShort + " has seen a warm yellow light out in the dark of the drowned lighthouse, swinging, like a lit window on a shore, and has seen the true lamp this dive and knows the difference: it is a wrecker angler's lure. They don't go near it, and it can't fool them.", new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
                }
                return true;
            }
            if (!mem.lured.Contains(d.thingIDNumber) && d.Position.InHorDistOf(f.Position, LureSight))
            {
                mem.lured.Add(d.thingIDNumber);
                Messages.Message(d.LabelShort + " has seen a warm yellow light out in the dark of the drowned lighthouse, swinging, like a lit window on a shore, and it looks like home. It isn't. It is a wrecker angler's lure. Divers who have been down to the true lamp this dive aren't fooled by it.", new LookTargets(f), MessageTypeDefOf.ThreatSmall, false);
            }
            return false;
        }

        // ---------------------------------------------------------------- lens glass (round 732)
        // the colony is being raided, somewhere at home, while the keeper writes (round 1437)
        static bool Shore()
        {
            foreach (Map m in Find.Maps)
                if (m.IsPlayerHome && GenHostility.AnyHostileActiveThreatToPlayer(m, false, false)) return true;
            return false;
        }

        public const float LogStars = 0.1f;

        // from SushiBar's review: the keeper's log read aloud at the bar (round 1437)
        public static float ReadAloud(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            PitLog log = PitLog.Get;
            if (log == null || log.keeperLog == null || log.keeperLog.Count == 0) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LogDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                string last = log.keeperLog[log.keeperLog.Count - 1];
                if (last.Length > 140) last = last.Substring(0, 137) + "...";
                why += ", and somebody at the counter read aloud from the drowned lighthouse keeper's log, the last entry, \"" + last + "\", and the whole room went quiet for it";
                return LogStars;
            }
            return 0f;
        }

        public static float Rainbows(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LensDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                why += ", and a piece of glass from the drowned lighthouse's lens threw rainbows across the counter, so that everybody's soup had a little stripe of colour in it";
                return RainbowStars;
            }
            return 0f;
        }

        // ---------------------------------------------------------------- relieved of duty (round 739)
        static void Relief(Pawn p, Map map)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.keeperRelieved || log.keeperLog.Count < ReliefEntries) return;
            log.keeperRelieved = true;
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            log.keeperLog.Add("Last entry. Relieved of duty, after a long time, by " + col + ", who came down the stair " + (log.keeperLog.Count - 1) + " times and never once let the lamp go out. The light is theirs now. Keep it lit. Mind the wrecker. Count the steps. - the Keeper");
            foreach (Map m in Find.Maps)
                foreach (Pawn c in m.mapPawns.FreeColonistsSpawned) PitThoughts.Give(c, "OS_PitThought_LightIsOurs");
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(TelescopeDef);
            if (def != null)
            {
                Thing t = ThingMaker.MakeThing(def, def.MadeFromStuff ? GenStuff.DefaultStuffFor(def) : null);
                Thing mini = def.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            Find.LetterStack.ReceiveLetter("Relieved of duty", "At the bottom of the stair in the drowned lighthouse, by the lamp, the keeper's log was open at a new page, and the ink was still wet, and this time the entry was longer:\n\n\"" + log.keeperLog[log.keeperLog.Count - 1] + "\"\n\nOn the shelf beside it, where the logbook had lain, was a brass telescope, old and polished, and a card: FOR THE NEW KEEPERS. " + p.LabelShort + " has it.\n\nThe lamp is still turning. It will go on turning. And from now on, every lighthouse lamp the colony has at home throws its beam further.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        public static string LogText()
        {
            PitLog log = PitLog.Get;
            if (log == null || log.keeperLog.Count == 0) return "The log is blank.";
            return "THE LOG OF THE LIGHT\n\n" + string.Join("\n\n", log.keeperLog.ToArray());
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }

        // The beam goes round: every wild hunter on the layer is dazzled, and drops whoever it was after.
        static int Beam(Map map)
        {
            bool night = PitBiomes.NightNow();
            int n = 0;
            var all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Faction != null || f.Fish == null) continue;
                if (PitCreatures.Sight(f.Fish.defName, night) <= 0f && !f.InMentalState) continue;
                if (f.mindState != null && f.mindState.mentalStateHandler != null && f.InMentalState) f.mindState.mentalStateHandler.CurState.RecoverFromState();
                f.stances.stunner.StunFor(Dazzle, null, false, false, false);
                MoteMaker.ThrowText(f.DrawPos, map, "*dazzled*", 3f);
                n++;
            }
            return n;
        }
    }

    // Reading the keeper's log at home (round 731).
    public class CompUseEffect_PitKeeperLog : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                PitThoughts.Give(usedBy, "OS_PitThought_KeeperLog");
                if (usedBy.Faction == Faction.OfPlayer) Find.WindowStack.Add(new Dialog_MessageBox(usedBy.LabelShort + " reads the keeper's log:\n\n" + PitLighthouse.LogText(), null, null, null, null, "The keeper's log"));
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading the keeper's log: " + e, 81224121); }
        }
    }

    // A little lighthouse at home (round 736): at night, once an hour, its beam goes round and dazzles any hostile in reach.
    public class Building_PitLighthouseLamp : Building
    {
        public const float Sweep = 18f, RelievedSweep = 28f;
        public const int HomeDazzle = 300, DuskHour = 20, DawnHour = 6;
        public const int TrimLasts = 900000;      // a season
        public const float TrimReach = 2f, TrimSweep = 1.5f;
        // a trader lost in the fog at sea comes in by the light (Ship): at most once a season on a map, whichever lamp
        public const float ShoreReach = 10f, ShipOdds = 0.35f;
        int lastHour = -1;
        int trimmedAt = -1;
        int shipAt = -1;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastHour, "osHomeLampHour", -1);
            Scribe_Values.Look(ref trimmedAt, "osHomeLampTrimmed", -1);
            Scribe_Values.Look(ref shipAt, "osHomeLampShip", -1);
        }

        bool Trimmed { get { return trimmedAt >= 0 && Find.TickManager.TicksGame - trimmedAt < TrimLasts; } }

        // how far this lamp's beam goes tonight
        public float Reach
        {
            get
            {
                PitLog log = PitLog.Get;
                float reach = log != null && log.keeperRelieved ? RelievedSweep : Sweep;
                return Trimmed ? reach * TrimSweep : reach;
            }
        }

        List<Building_PitLighthouseLamp> Others()
        {
            var others = new List<Building_PitLighthouseLamp>();
            List<Thing> all = Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                Building_PitLighthouseLamp l = all[i] as Building_PitLighthouseLamp;
                if (l != null && l != this && l.Spawned) others.Add(l);
            }
            return others;
        }

        // two beams crossing over the one place (Cross)
        static bool Crossed(List<Building_PitLighthouseLamp> others, IntVec3 at)
        {
            for (int i = 0; i < others.Count; i++) if (at.InHorDistOf(others[i].Position, others[i].Reach)) return true;
            return false;
        }

        // a foggy night, a lamp by the sea, and a trader that had lost its way comes in to it (Ship)
        void Ship(List<Building_PitLighthouseLamp> others)
        {
            if (!Map.IsPlayerHome) return;
            WeatherDef w = Map.weatherManager.curWeather;
            if (w == null || w.defName.IndexOf("Fog", StringComparison.OrdinalIgnoreCase) < 0) return;
            int now = Find.TickManager.TicksGame;
            if (shipAt >= 0 && now - shipAt < TrimLasts) return;
            for (int i = 0; i < others.Count; i++) if (others[i].shipAt >= 0 && now - others[i].shipAt < TrimLasts) return;
            IntVec3 sea = IntVec3.Invalid;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(Position, ShoreReach, true))
            {
                if (!c.InBounds(Map)) continue;
                TerrainDef t = c.GetTerrain(Map);
                if (t != null && t.IsOcean) { sea = c; break; }
            }
            if (!sea.IsValid || !Rand.Chance(ShipOdds)) return;
            Map map = Map;
            IntVec3 shore;
            if (!CellFinder.TryFindRandomCellNear(sea, map, 6, delegate (IntVec3 c) { return c.Standable(map) && !c.Fogged(map) && !c.GetTerrain(map).IsWater && map.reachability.CanReachColony(c); }, out shore)) return;
            IncidentDef inc = IncidentDefOf.TraderCaravanArrival;
            if (inc == null) return;
            IncidentParms parms = StorytellerUtility.DefaultParmsNow(inc.category, map);
            parms.spawnCenter = shore;
            parms.forced = true;
            if (!inc.Worker.CanFireNow(parms)) return;
            shipAt = now;
            if (!inc.Worker.TryExecute(parms)) return;
            MoteMaker.ThrowText(DrawPos, map, "*the beam goes round*", 3f);
            Messages.Message("Out in the fog on the sea a ship's bell has been ringing for an hour, lost, and then it stopped: somebody out there saw the lighthouse lamp's beam going round, and steered for it. Traders, a long way off their course, are coming ashore below the lamp, wet and very glad of it.", new LookTargets(shore, map), MessageTypeDefOf.PositiveEvent, false);
        }

        // somebody who has trimmed the real wick trims this one too (round 1441)
        void Trim()
        {
            if (Trimmed) return;
            PitLog log = PitLog.Get;
            if (log == null) return;
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !p.Awake() || !p.Position.InHorDistOf(Position, TrimReach)) continue;
                if (log.assistantKeeper != p.thingIDNumber && !log.trimIds.Contains(p.thingIDNumber)) continue;
                trimmedAt = Find.TickManager.TicksGame;
                MoteMaker.ThrowText(DrawPos, Map, "*snip*", 3f);
                Messages.Message(p.LabelShort + " has stopped by the lighthouse lamp and trimmed its wick, the way the lightkeeper showed them at the bottom of the sea, and the flame stood up white and steady. Its beam will go further this season.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            if (!Trimmed) return s;
            return (s.NullOrEmpty() ? "" : s + "\n") + "Wick trimmed: burning bright this season.";
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                Trim();
                int h = GenLocalDate.HourOfDay(Map);
                if (h >= DawnHour && h < DuskHour) return;
                int hour = h + 24 * GenLocalDate.DayOfYear(Map);
                if (hour == lastHour) return;
                lastHour = hour;
                MoteMaker.ThrowText(DrawPos, Map, "*the beam goes round*", 3f);
                int n = 0, crossed = 0;
                float reach = Reach;
                int dazzle = Trimmed ? HomeDazzle * 2 : HomeDazzle;
                List<Building_PitLighthouseLamp> others = Others();
                var all = new List<Pawn>(Map.mapPawns.AllPawnsSpawned);
                for (int i = 0; i < all.Count; i++)
                {
                    Pawn p = all[i];
                    if (p.Dead || p.Downed || !p.HostileTo(Faction.OfPlayer) || !p.Position.InHorDistOf(Position, reach)) continue;
                    bool cross = Crossed(others, p.Position);
                    p.stances.stunner.StunFor(cross ? dazzle * 2 : dazzle, this, false, false, false);
                    MoteMaker.ThrowText(p.DrawPos, Map, cross ? "*caught where the beams cross*" : "*dazzled*", 3f);
                    n++;
                    if (cross) crossed++;
                }
                if (n > 0) Messages.Message("The lighthouse lamp's beam has gone round in the dark and caught " + n + (n == 1 ? " enemy" : " enemies") + " in it, dazzled." + (crossed > 0 ? " " + (crossed == 1 ? "One was" : crossed + " were") + " standing where two beams cross, and will be blinking for twice as long." : ""), new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                try { Ship(others); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a lost trader by the lighthouse lamp: " + e, 81237190); }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lighthouse lamp at home: " + e, 81224124); }
        }
    }

    // The keeper's telescope at home (round 1577): looked through at night, it shows what is coming, a day early.
    public class Building_PitKeeperTelescope : Building
    {
        public const string JobName = "OS_LookThroughKeeperTelescope";
        public const int LookFrom = 20, LookTo = 5;
        public const int ShipEvery = 900000, ShipMin = 50000, ShipMax = 70000;
        public const int StormMin = 40000, StormMax = 65000, ThreatWithin = 60000;
        public const float ShipOdds = 0.35f, StormOdds = 0.3f, BeamOdds = 0.3f;
        int lastNight = -1;
        int shipAt = -1;
        int stormAt = -1;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastNight, "osKeeperScopeNight", -1);
            Scribe_Values.Look(ref shipAt, "osKeeperScopeShip", -1);
            Scribe_Values.Look(ref stormAt, "osKeeperScopeStorm", -1);
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            if (stormAt < 0) return s;
            return (s.NullOrEmpty() ? "" : s + "\n") + "A storm on the way: it was seen through here.";
        }

        public override void TickRare()
        {
            base.TickRare();
            if (!Spawned) return;
            try
            {
                Map map = Map;
                int now = Find.TickManager.TicksGame;
                if (stormAt >= 0 && now >= stormAt)
                {
                    stormAt = -1;
                    WeatherDef storm = DefDatabase<WeatherDef>.GetNamedSilentFail("RainyThunderstorm") ?? DefDatabase<WeatherDef>.GetNamedSilentFail("Rain");
                    if (storm != null)
                    {
                        map.weatherManager.TransitionTo(storm);
                        Messages.Message("The storm that was seen through the keeper's telescope last night has come in, on time, as the keeper's would have.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                    }
                }
                int h = GenLocalDate.HourOfDay(map);
                if (h < LookFrom && h >= LookTo) return;
                int night = GenLocalDate.DayOfYear(map) + 60 * GenLocalDate.Year(map) - (h < LookTo ? 1 : 0);
                if (night == lastNight) return;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.CurJob == null || p.CurJobDef == null || p.CurJobDef.defName != JobName || p.CurJob.targetA.Thing != this) continue;
                    lastNight = night;
                    Look(p, map, now);
                    return;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the keeper's telescope: " + e, 81237660); }
        }

        void Look(Pawn p, Map map, int now)
        {
            bool sea = false;
            try { sea = Find.WorldGrid[map.Tile].IsCoastal; }
            catch (Exception) { }
            // something is coming that means harm
            foreach (QueuedIncident qi in Find.Storyteller.incidentQueue)
            {
                if (qi == null || qi.FiringIncident == null || qi.FiringIncident.def == null || qi.FiringIncident.parms == null) continue;
                IncidentCategoryDef cat = qi.FiringIncident.def.category;
                if (cat != IncidentCategoryDefOf.ThreatBig && cat != IncidentCategoryDefOf.ThreatSmall) continue;
                if (qi.FiringIncident.parms.target != map || qi.FireTick < now || qi.FireTick - now > ThreatWithin) continue;
                MoteMaker.ThrowText(DrawPos, map, "*lights, coming*", 3.5f);
                Messages.Message(p.LabelShort + " was looking out through the keeper's telescope tonight and saw lights " + (sea ? "far out on the sea" : "far off along the dark") + ", a lot of them, low and moving together, the way nothing friendly moves. Something is coming here, within a day.", new LookTargets(this), MessageTypeDefOf.ThreatBig, false);
                return;
            }
            if ((shipAt < 0 || now - shipAt >= ShipEvery) && Rand.Chance(ShipOdds) && Ship(map, now))
            {
                PitThoughts.Give(p, "OS_PitThought_KeeperTelescope", 0);
                MoteMaker.ThrowText(DrawPos, map, "*a ship's lights*", 3f);
                Messages.Message(sea
                    ? p.LabelShort + " was looking out to sea through the keeper's telescope tonight and saw a ship's lights, very far out, red and green and a white one at the masthead, steering this way. Traders, tomorrow, if the wind holds."
                    : p.LabelShort + " was looking out through the keeper's telescope tonight and saw a string of lanterns away along the far road, swaying, coming this way. Traders, tomorrow, if they don't stop for the night.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            if (stormAt < 0 && map.mapTemperature.OutdoorTemp > 2f && Rand.Chance(StormOdds))
            {
                stormAt = now + Rand.Range(StormMin, StormMax);
                PitThoughts.Give(p, "OS_PitThought_KeeperTelescope", 1);
                MoteMaker.ThrowText(DrawPos, map, "*a storm*", 3f);
                Messages.Message(p.LabelShort + " was looking out through the keeper's telescope tonight and saw a storm a long way off, " + (sea ? "walking over the sea on legs of rain" : "low over the hills, flickering inside") + ", in no hurry. It will be here tomorrow. Anything that minds the rain should go in.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            if (Rand.Chance(BeamOdds))
            {
                PitThoughts.Give(p, "OS_PitThought_KeeperTelescope", 3);
                MoteMaker.ThrowText(DrawPos, map, "*a light, going round*", 3.5f);
                Messages.Message(p.LabelShort + " was looking out through the keeper's telescope tonight, and a long way off, " + (sea ? "out on the sea" : "out past everything") + ", where there is nothing at all, saw a light going round, slowly, and round again: a lighthouse that isn't there. It is the drowned one, at the bottom of everything, still turning. The telescope knew where to look.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            PitThoughts.Give(p, "OS_PitThought_KeeperTelescope", 2);
            MoteMaker.ThrowText(DrawPos, map, sea ? "*a whale*" : "*something enormous*", 3f);
            Messages.Message(sea
                ? p.LabelShort + " was looking out to sea through the keeper's telescope tonight and saw a whale come up in the moonlight, a long way out, and blow, and go down again. Nobody else saw it."
                : p.LabelShort + " was looking out through the keeper's telescope tonight and saw something enormous moving along the far horizon, slow and dark against the stars, and then it was gone. Nobody else saw it.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
        }

        // a trader caravan, queued for tomorrow
        bool Ship(Map map, int now)
        {
            IncidentDef inc = IncidentDefOf.TraderCaravanArrival;
            if (inc == null || !map.IsPlayerHome) return false;
            foreach (QueuedIncident qi in Find.Storyteller.incidentQueue)
                if (qi != null && qi.FiringIncident != null && qi.FiringIncident.def == inc) return false;
            IncidentParms parms = StorytellerUtility.DefaultParmsNow(inc.category, map);
            parms.forced = true;
            if (!inc.Worker.CanFireNow(parms)) return false;
            Find.Storyteller.incidentQueue.Add(inc, now + Rand.Range(ShipMin, ShipMax), parms, 60000);
            shipAt = now;
            return true;
        }
    }

    // wick-lights at home: a warm little light, and five of them make a candlelit dinner (round 1438)
    public class CompProperties_PitWickLight : CompProperties
    {
        public CompProperties_PitWickLight() { compClass = typeof(CompPitWickLight); }
    }

    public class CompPitWickLight : ThingComp
    {
        public const int CandleFrom = 17, CandleTo = 23, Candles = 5;
        public const float CandleReach = 2.5f;
        // a lit path (round 1453): at night, PathLights or more separate wick-lights spread out within PathReach of a
        // colonist walking past one of them outdoors give "a lit path"
        public const int PathFrom = 19, PathTo = 5, PathLights = 4;
        public const float PathReach = 8f, PathBeside = 1.9f;

        public override void CompTickRare()
        {
            base.CompTickRare();
            if (!parent.Spawned) return;
            try
            {
                Map map = parent.Map;
                int h = GenLocalDate.HourOfDay(map);
                if (h >= PathFrom || h < PathTo)
                {
                    try { Path(map); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a lit path: " + e, 81237134); }
                }
                if (h < CandleFrom || h > CandleTo) return;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.CurJobDef != JobDefOf.Ingest || !p.Position.InHorDistOf(parent.Position, CandleReach) || !AtTable(p)) continue;
                    if (Lights(map, p.Position) < Candles) continue;
                    PitThoughts.Give(p, "OS_PitThought_Candlelit");
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a candlelit dinner: " + e, 81237120); }
        }

        void Path(Map map)
        {
            if (parent.Position.Roofed(map)) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(PitLighthouse.WickDef);
            if (def == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.pather == null || !p.pather.Moving || !p.Position.InHorDistOf(parent.Position, PathBeside)) continue;
                List<Thing> all = map.listerThings.ThingsOfDef(def);
                int n = 0;
                for (int i = 0; i < all.Count; i++) if (all[i].Spawned && all[i].Position.InHorDistOf(p.Position, PathReach) && !all[i].Position.Roofed(map)) n++;
                if (n < PathLights) continue;
                PitThoughts.Give(p, "OS_PitThought_LitPath");
            }
        }

        static bool AtTable(Pawn p)
        {
            foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(p))
            {
                if (!c.InBounds(p.Map)) continue;
                Building b = c.GetEdifice(p.Map);
                if (b != null && b.def.surfaceType == SurfaceType.Eat) return true;
            }
            return false;
        }

        static int Lights(Map map, IntVec3 at)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(PitLighthouse.WickDef);
            if (def == null) return 0;
            int n = 0;
            List<Thing> all = map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++) if (all[i].Spawned && all[i].Position.InHorDistOf(at, CandleReach)) n += all[i].stackCount;
            return n;
        }
    }

    // lens glass held up to the sun at home lights the nearest fire that wants fuel, filling it (round 1454)
    public class CompUseEffect_PitLensSun : CompUseEffect
    {
        public const float Reach = 12f, SunGlow = 0.6f;
        int lastDay = -1;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref lastDay, "osLensSunDay", -1);
        }

        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            Map map = p.MapHeld;
            if (map == null) return false;
            if (lastDay == GenLocalDate.DayOfYear(map) + GenLocalDate.Year(map) * 60) return "The glass is still warm from today.";
            if (map.skyManager.CurSkyGlow < SunGlow || (map.weatherManager.curWeather != null && map.weatherManager.curWeather.rainRate > 0f)) return "Needs a clear, bright sun.";
            return base.CanBeUsedBy(p);
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                Map map = usedBy.MapHeld;
                if (map == null) return;
                lastDay = GenLocalDate.DayOfYear(map) + GenLocalDate.Year(map) * 60;
                CompRefuelable best = null;
                float bestD = Reach * Reach;
                foreach (Building b in map.listerBuildings.allBuildingsColonist)
                {
                    if (b.def.GetCompProperties<CompProperties_FireOverlay>() == null) continue;
                    CompRefuelable r = b.TryGetComp<CompRefuelable>();
                    if (r == null || r.IsFull) continue;
                    float d = (b.Position - usedBy.Position).LengthHorizontalSquared;
                    if (d <= bestD) { bestD = d; best = r; }
                }
                if (best == null)
                {
                    Messages.Message(usedBy.LabelShort + " held the lens glass up to the sun and a little white point of light burned on the ground, too bright to look at, and found nothing to catch. (There was no fire near that wanted lighting.)", new LookTargets(usedBy), MessageTypeDefOf.NeutralEvent, false);
                    return;
                }
                best.Refuel(best.Props.fuelCapacity);
                MoteMaker.ThrowText(best.parent.DrawPos, map, "*fwoomp*", 3.5f);
                Messages.Message(usedBy.LabelShort + " held the lens glass from the drowned lighthouse up to the sun, carefully, the way the keeper must have done on bright days, and the point of light it made lit the " + best.parent.LabelShort + " at once and filled it with a fire that needed nothing to burn on.", new LookTargets(best.parent), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] lighting a fire with the lens glass: " + e, 81237135); }
        }
    }

    // a jar of the drowned lighthouse's fog, opened at home (round 1439)
    public class CompUseEffect_PitFogJar : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                Map map = usedBy.MapHeld;
                if (map == null) return;
                WeatherDef fog = DefDatabase<WeatherDef>.GetNamedSilentFail("Fog");
                if (fog != null) map.weatherManager.TransitionTo(fog);
                if (parent.stackCount > 1) parent.SplitOff(1).Destroy(DestroyMode.Vanish); else parent.Destroy(DestroyMode.Vanish);
                MoteMaker.ThrowText(usedBy.DrawPos, map, "*pop... hssss*", 3.5f);
                Messages.Message(usedBy.LabelShort + " has drawn the cork from the jar of fog from the drowned lighthouse, and it came out, and out, far more than a jar could hold, thick and white and cold, and rolled off over the whole colony. Somewhere a foghorn sounded, very far away.", new LookTargets(usedBy), MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] opening a jar of fog: " + e, 81237122); }
        }
    }

    // the wrecker's false light at home, outdoors at night: it draws wild animals in (round 1442)
    public class CompProperties_PitFalseLight : CompProperties
    {
        public CompProperties_PitFalseLight() { compClass = typeof(CompPitFalseLight); }
    }

    public class CompPitFalseLight : ThingComp
    {
        public const int LureFrom = 20, LureTo = 5, LureCount = 2;
        public const float LureReach = 45f;
        int lastHour = -1;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref lastHour, "osFalseLightHour", -1);
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            if (!parent.Spawned) return;
            try
            {
                Map map = parent.Map;
                if (!map.IsPlayerHome) return;
                int h = GenLocalDate.HourOfDay(map);
                if (h < LureFrom && h > LureTo) return;
                int hour = h + 24 * GenLocalDate.DayOfYear(map);
                if (hour == lastHour) return;
                lastHour = hour;
                Room room = parent.GetRoom();
                if (room != null && !room.PsychologicallyOutdoors) return;
                int drawn = 0;
                foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
                {
                    if (drawn >= LureCount) break;
                    if (a.Faction != null || a.Dead || a.Downed || a.RaceProps == null || !a.RaceProps.Animal || a.RaceProps.predator || a.InMentalState || a.jobs == null) continue;
                    if (!a.Position.InHorDistOf(parent.Position, LureReach) || a.Position.InHorDistOf(parent.Position, 4f)) continue;
                    IntVec3 to = CellFinder.StandableCellNear(parent.Position, map, 3f);
                    if (!to.IsValid || !a.CanReach(to, Verse.AI.PathEndMode.OnCell, Danger.Some)) continue;
                    Verse.AI.Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
                    job.locomotionUrgency = Verse.AI.LocomotionUrgency.Walk;
                    a.jobs.StartJob(job, Verse.AI.JobCondition.InterruptForced);
                    MoteMaker.ThrowText(a.DrawPos, map, "*a light*", 2.5f);
                    drawn++;
                }
                PitLog log = PitLog.Get;
                if (drawn > 0 && log != null && !log.lureTold)
                {
                    log.lureTold = true;
                    Messages.Message("The false light out in the dark has gone back to its old trade: something out there has seen it, a warm window on a shore, and is coming to it, slowly. Whoever is good with a gun might wait by it.", new LookTargets(parent), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the false light at home: " + e, 81237124); }
        }
    }
}
