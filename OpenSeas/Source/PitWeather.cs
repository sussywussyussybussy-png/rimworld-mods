// THE DROWNED WEATHER STATION (round 990), a stratum below the unbottom. A little coastal weather station sunk whole:
// white louvred instrument screens on their legs in the yard (OS_PitFeature_InstrumentScreen), rain gauges, a wind vane
// and an anemometer still turning in the current, barometers on the wall, chart drawers, white-painted boards
// (OS_PitWeatherBoards), and on the desk the forecast book, every forecast in it written out and none of them ever read
// out. By day barometer groundhogs, rain-gauge water striders and windsock bettas; at night isobar orb-weavers, cloud
// alpacas, and the squall harpy eagle, which hunts, and the barometers fall before it. Very rarely the rainbow
// megatherium, after which it clears.
// Redesign 36 (9 Dec): these were a crab, a snail, a jelly, an eel, a cuttle, a shark and a whale. The defNames stay.
//  - READ OUT (round 990). A diver who stands at an instrument screen (within Reach) ScreenLooks looks, once a dive each
//    (readOutBy), finds the page tucked behind the louvres, one of Forecasts, one the colony has not read out yet if any
//    (PitLog.forecastsRead), and reads it out at last, for whoever it was meant for. ReadJoy recreation and
//    OS_PitThought_ReadOut (+3).
//  - IT CAME TRUE (round 991). The first forecast read out in a dive (forecastTrue) comes true at home: the colony's home
//    map (Find.AnyPlayerHomeMap) turns to the weather it said (Weathers, one WeatherDef name for each forecast: clear,
//    rain, fog or gentle snow), and a message says so. Only once a dive, and only the weather, nothing else.
//  - THE GLASS IS FALLING (round 992). The first time night comes in a dive with a squall harpy eagle alive on the layer
//    (barometerFell), every barometer in the station falls at once, and the barometer groundhogs pop up to look, and
//    the divers are warned: for FallTicks after, the squall harpy eagle is still out at sea, as a squall is before it comes in,
//    and sees only FallSight as well (StormComing, on its sight in PitHunt). Time to get to cover.
//  - THE WINDSOCK (round 993). A windsock betta always points the way the current is going, and the current goes out.
//    A diver within SockReach of one with something hunting within SockDanger of them, once a dive each (pointedBy), is
//    shown the way: they set off at once the way the windsock points, which is straight away from what is hunting
//    them, SockRun cells (a Goto), with the current at their back.
//  - THE CLOUD (round 994). A cloud alpaca leaves a fine mist wherever it wanders, low and white, like a sea-fret coming
//    in. A diver within MistReach of a cloud alpaca is in its mist, and anything hunting sees them only MistSight as well
//    (InTheMist, a seen multiplier in PitHunt). Unlike the lighthouse fog (735), which blinds the whole layer for a while,
//    the cloud is small and goes with the alpaca: keep close to it. The first time each dive for each diver (mistedBy),
//    "*sea-fret*" and a message.
//  - THE SHIPPING FORECAST (round 995). The drowned wireless on the station desk still comes on at ShippingHours, once
//    each in a dive (shippingHeard, by day and hour), and reads the shipping forecast for the sea areas under the sea,
//    slowly, like a poem: every diver on the layer listens, ShipJoy recreation and OS_PitThought_ShippingForecast (+2).
//    And if a squall harpy eagle is hunting just then, the forecast gives a gale warning for the area it is in, and points at
//    it (the message's look target), so the divers know where it is.
//  - THE RAINBOW MEGATHERIUM (round 996). The first time a diver comes within WhaleReach of the rainbow megatherium in a dive
//    (rainbowSeen), it rears up over the station, its back curving like a rainbow after rain, and every page of the
//    forecast book comes loose and drifts down: every diver on the layer catches one and reads it out, one each, one
//    the colony has not read yet if any (the quickest way through the sixteen). ReadJoy and OS_PitThought_ReadOut for
//    each. And after the rainbow megatherium, they say, it always clears: the home map's weather turns Clear.
//  - THE CHART (round 997). An isobar orb-weaver is a weather chart that walks. Once a dive (chartDrawn), when one comes within
//    ChartReach of a diver who has read out a forecast this dive (readOutBy), it spins its web flat on the boards in
//    the lines of a chart, and on it, like the lows on a weather map, is everything hunting on the layer: each gets an
//    "*on the chart*" mote, and the message points at all of them, so the divers know where every one is.
//  - THE ANEMOMETER (round 998). Every day at GustHour the current through the station runs strong, and the
//    anemometer cups on every instrument screen spin till they blur. Every diver within GustReach of an instrument
//    screen just then goes with the current: OS_PitWithTheCurrent for a while (MoveSpeed +0.5). Once a day of the dive
//    (gustHeard, by day).
//  - THE LAST FORECAST (round 999, the weather station finished). When the colony has read out all sixteen forecasts
//    (PitLog.forecastsRead), the next time a diver is on the layer the last page, the one with the ink run, dries and
//    can be read: it is the forecast for whoever comes after, and it says fair, set fair. Every hunt on the layer ends;
//    every diver there has their recreation filled; every colonist has OS_PitThought_LastForecast (+6 there, +3
//    elsewhere); a letter; and the diver who came in first is given the station's barometer, OS_PitHomeBarometer
//    (Building_PitHomeBarometer, new art): every morning at TapHour everyone awake in its room taps the glass and it
//    reads SET FAIR (OS_PitThought_SetFair, +2); and every FairDays days, if the weather at home is anything but clear,
//    the needle rises and it clears. From then on nothing hunts in the weather station (PitWeather.Closed, in PitHunt).
//    PitLog.weatherClosed. ErrorOnce 81224269.
//  - Also (round 1517): The last forecast, the last of the list, is the finale's own and can no longer come up
//    before the end. Everything that picks one (Pick) picks only from the others (Ordinary); the finale comes when
//    those are all done (Known), and the last one goes into PitLog.forecastsRead at the finale. Saved lists keep them by
//    name, so an old save that already had the last one simply needs the ordinary ones it is missing.
//  - A SHOWER (round 1539). Once a dive (cloudShowered), a cloud alpaca with a diver in its mist (within MistReach) and
//    something hunting within ShowerReach of it rains: a small soft shower out of its breath, there and nowhere else.
//    Every diver under it (within ShowerReach) is refreshed, ShowerRest rest and OS_PitThought_CloudShower (+2); and
//    everything hunting under it loses the scent in the wet (RecoverFromState) and cannot start on anyone again for
//    ShowerHold ticks (rainedOffUntil; RainedOff, a per-hunter skip in PitHunt). ErrorOnce 81237471.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitWeather
    {
        public const string Key = "Weather", ScreenDef = "OS_PitFeature_InstrumentScreen", Floor = "OS_PitWeatherBoards", WhaleDef = "Fish_Pit_RainbowWhale";
        public const float Reach = 2f, ReadJoy = 0.15f, WhaleReach = 6f;
        public const int ScreenLooks = 2;
        public const string SquallDef = "Fish_Pit_SquallShark", BaroDef = "Fish_Pit_BarometerCrab";
        public const int FallTicks = 2500;
        public const float FallSight = 0.4f;
        public const string SockDef = "Fish_Pit_WindsockJelly";
        public const float SockReach = 3f, SockDanger = 10f;
        public const int SockRun = 12;
        public const string CloudDef = "Fish_Pit_CloudCuttle";
        public const float MistReach = 3f, MistSight = 0.5f;
        public const float ShowerReach = 6f, ShowerRest = 0.2f;
        public const int ShowerHold = 1500;
        public static readonly int[] ShippingHours = { 5, 17 };
        public const float ShipJoy = 0.08f;
        public const string IsobarDef = "Fish_Pit_IsobarEel";
        public const float ChartReach = 2.5f;
        public const string CurrentDef = "OS_PitWithTheCurrent";
        public const int GustHour = 11;
        public const float GustReach = 6f;
        public const string HomeDef = "OS_PitHomeBarometer";
        public static readonly string[] SeaAreas =
        {
            "Unbottom", "Bellfield", "Saltmarsh Deep", "Lanterns", "Gaslight", "Ledger Bank",
            "Pin Rock", "Sister's Reach", "Fret", "Old Glass", "Mainspring", "Low Tallow"
        };
        // the weather each forecast makes at home, in the order of Forecasts
        public static readonly string[] Weathers =
        {
            "Clear", "Clear", "Rain", "Clear", "Clear", "Clear", "Fog", "Clear",
            "SnowGentle", "Clear", "Rain", "Clear", "Clear", "Clear", "Rain", "Fog"
        };

        // "who the forecast was for|what it said": sixteen forecasts never read out.
        public static readonly string[] Forecasts =
        {
            "the farmers, for Monday|fine and dry, good haymaking weather, the best of the summer",
            "the regatta on Saturday|a fresh breeze from the west, just right for sail",
            "the Sunday-school outing|sunshine until four, then a shower, so bring the coats",
            "the fishing fleet, going out before dawn|calm seas and a long easy swell, a good night for the herring",
            "a wedding at the chapel|bright and clear, not a cloud, as the bride had asked",
            "the harvest supper|a warm still evening and a full moon, and no wind to blow the lanterns out",
            "a man walking over the hills to see his daughter|mist in the morning, lifting by ten",
            "the lifeboat crew on exercise|a moderate sea, and they would be home for tea",
            "the children, for the first snow|snow in the night, enough to build something",
            "the washerwomen, for Monday|a good drying wind from the north",
            "the cricket match against the next village|rain stopping play at three, and then clearing",
            "the old keeper of the station, for his retirement|fair, set fair, for a long time",
            "the sailing barge leaving harbour|a following wind all the way up the coast",
            "the gardeners, for the frost|a frost tonight; cover the tender things",
            "the fair on the green|fine all day, with a rainbow at the end of it",
            "the night the water came|nobody knows: the page is written over in another hand, and the ink has run"
        };

        public static string ForWhom(int i) { string s = Forecasts[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Said(int i) { string s = Forecasts[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The last forecast (the last of Forecasts) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Forecasts.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.forecastsRead.Contains(ForWhom(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.weatherClosed && Known(fin) >= Ordinary) { LastForecast(map, fin); return; }
            if (!mem.rainbowSeen) RainbowWhale(map, mem);
            if (!mem.barometerFell && PitBiomes.NightNow()) GlassFalling(map, mem);
            ShippingForecast(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ScreenDef);
            if (def == null) return;
            List<Thing> screens = map.listerThings.ThingsOfDef(def);
            if (screens.Count == 0) return;
            Windsock(map, mem);
            if (GenLocalDate.HourOfDay(map) == GustHour) Gust(map, mem, screens);
            Cloud(map, mem);
            if (!mem.cloudShowered) Shower(map, mem);
            if (!mem.chartDrawn && mem.readOutBy.Count > 0) Chart(map, mem);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.readOutBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(screens, p.Position, Reach);
                if (t == null) { mem.stationNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.stationNear.TryGetValue(p.thingIDNumber, out n);
                mem.stationNear[p.thingIDNumber] = ++n;
                if (n < ScreenLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*the vane creaks*", 3f); continue; }
                mem.stationNear.Remove(p.thingIDNumber);
                mem.readOutBy.Add(p.thingIDNumber);
                int i = ReadOut(p, t, map);
                if (!mem.forecastTrue) { mem.forecastTrue = true; CameTrue(i, map); }
            }
        }

        // ---------------------------------------------------------------- read out (round 990)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.forecastsRead.Contains(ForWhom(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        static int ReadOut(Pawn p, Thing screen, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.forecastsRead.Contains(ForWhom(i));
            if (isNew) log.forecastsRead.Add(ForWhom(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += ReadJoy;
            PitThoughts.Give(p, "OS_PitThought_ReadOut");
            MoteMaker.ThrowText(screen.DrawPos, map, "*and now the forecast*", 5f);
            Messages.Message(p.LabelShort + " found a page from the forecast book tucked behind the louvres of an instrument screen in the drowned weather station, written out and never read out: the forecast for " + ForWhom(i) + ". " + p.LabelShort + " read it out at last, into the dark water, clearly, the way the forecasts used to be read: " + Said(i) + ". And the wind vane on the roof swung round, as if somewhere the weather had heard." + (isNew ? " (" + Known(log) + " of " + Ordinary + " forecasts.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            return i;
        }

        // ---------------------------------------------------------------- the last forecast (round 999)
        static void LastForecast(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.weatherClosed = true;
            if (!log.forecastsRead.Contains(ForWhom(Forecasts.Length - 1))) log.forecastsRead.Add(ForWhom(Forecasts.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitWeather.LastForecast: " + e, 81224269); } catch { } }
            }
            foreach (Pawn p in there) if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastForecast", c.Map == map ? 1 : 0);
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
            MoteMaker.ThrowText(by.DrawPos, map, "*set fair*", 6f);
            Find.LetterStack.ReceiveLetter("The last forecast", col + " has read out every forecast in the book of the drowned weather station now, from the haymaking weather for the farmers to the frost for the gardeners, and every one of them, they say, came true somewhere in the end.\n\nAll but one, the last page, written over on the night the water came, the ink run. When " + names.ToCommaList(true) + " came down, it had dried, and could be read. It was not for anyone the station knew. It was the forecast for whoever came after, and it said: fair. Set fair, for a long time.\n\nEvery barometer on the wall rose to SET FAIR at once and stayed there. The squall harpy eagle sat hunched on top of the instrument screens with its crest laid flat and did not move. The windsock bettas hung slack, their fins folded. And on the wall by the desk, the station's own barometer was off its nail, which somebody, nobody, put into " + by.LabelShort + "'s hands.\n\nAt home, every morning, it reads SET FAIR; and now and then, when the weather turns, the needle rises, and it clears.\n\nThe weather station is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.weatherClosed;
        }

        // ---------------------------------------------------------------- the anemometer (round 998)
        static void Gust(Map map, PitMapMemory mem, List<Thing> screens)
        {
            int day = GenDate.DaysPassed;
            if (mem.gustHeard.Contains(day)) return;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(CurrentDef);
            if (hd == null) return;
            var went = new List<string>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || Near(screens, p.Position, GustReach) == null) continue;
                try
                {
                    Hediff h = p.health.hediffSet.GetFirstHediffOfDef(hd);
                    if (h != null) p.health.RemoveHediff(h);
                    p.health.AddHediff(hd);
                    went.Add(p.LabelShort);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitWeather.Gust: " + e, 81224268); } catch { } }
            }
            if (went.Count == 0) return;
            mem.gustHeard.Add(day);
            MoteMaker.ThrowText(screens[0].DrawPos, map, "*whirr*", 5f);
            Messages.Message("At " + GustHour + " o'clock the current through the drowned weather station ran strong, as it does every day at that hour, and the anemometer cups on every instrument screen spun till they blurred, and " + went.ToCommaList(true) + " went with it, quick and light, for a while.", new LookTargets(screens[0]), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the chart (round 997)
        static void Chart(Map map, PitMapMemory mem)
        {
            List<Pawn> eels = PitLido.Alive(map, IsobarDef);
            if (eels.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !mem.readOutBy.Contains(p.thingIDNumber)) continue;
                Pawn e = null;
                for (int i = 0; i < eels.Count; i++) if (eels[i].Position.InHorDistOf(p.Position, ChartReach)) { e = eels[i]; break; }
                if (e == null) continue;
                mem.chartDrawn = true;
                var hunters = new List<Thing>();
                foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a) && !a.Downed) hunters.Add(a);
                MoteMaker.ThrowText(e.DrawPos, map, "*a weather chart*", 5f);
                if (hunters.Count == 0)
                {
                    Messages.Message("An isobar orb-weaver spun its web flat on the boards of the drowned weather station beside " + p.LabelShort + ", who had read a forecast, in the curving lines of a weather chart; and the chart was clear, high pressure everywhere, not a low on it. Nothing on the layer is hunting anyone.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
                var names = new List<string>();
                foreach (Thing h in hunters) { MoteMaker.ThrowText(h.DrawPos, map, "*on the chart*", 5f); names.Add(h.LabelShort); }
                Messages.Message("An isobar orb-weaver spun its web flat on the boards of the drowned weather station beside " + p.LabelShort + ", who had read a forecast, in the curving lines of a weather chart; and on it, like the lows on a weather map, the lines drawn tight round each, was everything hunting on the layer: " + names.ToCommaList(true) + ".", new LookTargets(hunters.ToArray()), MessageTypeDefOf.ThreatSmall, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the rainbow megatherium (round 996)
        static void RainbowWhale(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.rainbowSeen = true;
                PitLog log = PitLog.Get;
                var read = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.forecastsRead.Contains(ForWhom(i));
                    if (isNew) log.forecastsRead.Add(ForWhom(i));
                    read.Add(p.LabelShort + " read the forecast for " + ForWhom(i) + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += ReadJoy;
                    PitThoughts.Give(p, "OS_PitThought_ReadOut");
                }
                bool cleared = false;
                try
                {
                    Map home = Find.AnyPlayerHomeMap;
                    if (home != null && home != map && home.weatherManager != null && home.weatherManager.curWeather != WeatherDefOf.Clear) { home.weatherManager.TransitionTo(WeatherDefOf.Clear); cleared = true; }
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitWeather.RainbowWhale: " + e, 81224267); } catch { } }
                MoteMaker.ThrowText(w.DrawPos, map, "*a rainbow*", 6f);
                Messages.Message("The rainbow megatherium reared up once over the drowned weather station on its hind legs and its tail, its shaggy back curving over like a rainbow, pale and faintly coloured like a rainbow after rain, and with one slow sweep of its great claws every page of the forecast book came loose and drifted down in its wake, and everyone down there caught one and read it out. " + string.Join("; ", read.ToArray()) + "." + (log != null ? " (" + Known(log) + " of " + Ordinary + " forecasts.)" : "") + (cleared ? " And up at home, after it, as they say it always does, it cleared." : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the shipping forecast (round 995)
        static void ShippingForecast(Map map, PitMapMemory mem)
        {
            int h = GenLocalDate.HourOfDay(map);
            if (Array.IndexOf(ShippingHours, h) < 0) return;
            int key = GenDate.DaysPassed * 100 + h;
            if (mem.shippingHeard.Contains(key)) return;
            var listening = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) listening.Add(p);
            if (listening.Count == 0) return;
            mem.shippingHeard.Add(key);
            var names = new List<string>();
            foreach (Pawn p in listening)
            {
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += ShipJoy;
                PitThoughts.Give(p, "OS_PitThought_ShippingForecast");
                names.Add(p.LabelShort);
            }
            var areas = new List<string>();
            for (int k = 0; k < 4; k++) { string a = SeaAreas[Rand.Range(0, SeaAreas.Length)]; if (!areas.Contains(a)) areas.Add(a); }
            string read = string.Join(", ", areas.ToArray()) + ": " + (Rand.Bool ? "south-westerly four or five, occasionally six" : "variable three, becoming cyclonic later") + "; " + (Rand.Bool ? "rain later" : "showers") + "; " + (Rand.Bool ? "good, occasionally moderate" : "moderate or good");
            Pawn squall = null;
            foreach (Pawn s in PitLido.Alive(map, SquallDef)) if (Hunting(s)) { squall = s; break; }
            string gale = "";
            if (squall != null)
            {
                string where = SeaAreas[Math.Abs(squall.Position.x * 7 + squall.Position.z * 13) % SeaAreas.Length];
                gale = " And then, before the rest: there are warnings of gales in " + where + ". The squall harpy eagle is out, and the forecast knows where.";
            }
            MoteMaker.ThrowText(listening[0].DrawPos, map, "*and now the shipping forecast*", 5f);
            Messages.Message("The drowned wireless on the desk of the weather station crackled and came on, as it does at " + h + " o'clock, and a calm voice read the shipping forecast for the sea areas under the sea, slowly, like a poem, and " + names.ToCommaList(true) + " stopped to listen. " + read + "." + gale, squall != null ? new LookTargets(squall) : new LookTargets(listening[0]), squall != null ? MessageTypeDefOf.ThreatSmall : MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the cloud (round 994)
        static Pawn CloudNear(Map map, IntVec3 at)
        {
            foreach (Pawn c in PitLido.Alive(map, CloudDef)) if (c.Position.InHorDistOf(at, MistReach)) return c;
            return null;
        }

        static void Cloud(Map map, PitMapMemory mem)
        {
            List<Pawn> cuttles = PitLido.Alive(map, CloudDef);
            if (cuttles.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (mem.mistedBy.Contains(p.thingIDNumber)) continue;
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (cuttles[i].Position.InHorDistOf(p.Position, MistReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                mem.mistedBy.Add(p.thingIDNumber);
                MoteMaker.ThrowText(c.DrawPos, map, "*sea-fret*", 4f);
                Messages.Message("A cloud alpaca wandered past " + p.LabelShort + " in the drowned weather station, humming, its breath puffing out white, and left a fine low mist all round them like a sea-fret coming in off the water. While " + p.LabelShort + " keeps close to it, nothing hunting can see much of them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- a shower (round 1539)
        static void Shower(Map map, PitMapMemory mem)
        {
            List<Pawn> alpacas = PitLido.Alive(map, CloudDef);
            if (alpacas.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn c in alpacas)
            {
                if (Hunting(c)) continue;
                Pawn under = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(c.Position, MistReach)) { under = p; break; }
                if (under == null) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a) && !a.Downed && a.MentalState != null) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                var caught = new List<Pawn>();
                foreach (Pawn a in hunters) if (a.Spawned && Hunting(a) && a.Position.InHorDistOf(c.Position, ShowerReach)) caught.Add(a);
                if (caught.Count == 0) continue;
                mem.cloudShowered = true;
                int until = Find.TickManager.TicksGame + ShowerHold;
                foreach (Pawn a in caught)
                {
                    mem.rainedOffUntil[a.thingIDNumber] = until;
                    try { if (a.MentalState != null) a.MentalState.RecoverFromState(); }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitWeather.Shower: " + e, 81237471); } catch { } }
                    MoteMaker.ThrowText(a.DrawPos, map, "*lost the scent*", 4f);
                }
                var names = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead || !p.Position.InHorDistOf(c.Position, ShowerReach)) continue;
                    if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += ShowerRest;
                    PitThoughts.Give(p, "OS_PitThought_CloudShower");
                    names.Add(p.LabelShort);
                }
                MoteMaker.ThrowText(c.DrawPos, map, "*pitter-patter*", 5f);
                Messages.Message("The cloud alpaca by " + under.LabelShort + " in the drowned weather station hummed, and its breath went up white and gathered over it, and then it rained: a small soft shower under the sea, there and nowhere else, pattering on the boards. " + names.ToCommaList(true) + " stood in it with their faces up and came out of it rested, and " + (caught.Count == 1 ? "the " + caught[0].LabelShort + " that was hunting" : "the " + caught.Count + " things that were hunting") + " lost the scent in the wet, and went round and round in it.", new LookTargets(c), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        public static bool RainedOff(Pawn f, Map map)
        {
            if (f == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            return mem != null && mem.rainedOffUntil.TryGetValue(f.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        public static float InTheMist(Pawn d, Pawn f, Map map)
        {
            if (d == null || map == null) return 1f;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return 1f;
            return CloudNear(map, d.Position) != null ? MistSight : 1f;
        }

        // ---------------------------------------------------------------- the windsock (round 993)
        static bool Hunting(Pawn f)
        {
            return f != null && !f.Dead && f.Spawned && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        static void Windsock(Map map, PitMapMemory mem)
        {
            List<Pawn> socks = PitLido.Alive(map, SockDef);
            if (socks.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.jobs == null || mem.pointedBy.Contains(p.thingIDNumber)) continue;
                Pawn s = null;
                for (int i = 0; i < socks.Count; i++) if (socks[i].Position.InHorDistOf(p.Position, SockReach)) { s = socks[i]; break; }
                if (s == null) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a) && !a.Downed) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                Pawn h = null;
                float hd = float.MaxValue;
                foreach (Pawn a in hunters) { float dd = a.Position.DistanceToSquared(p.Position); if (dd < hd && a.Position.InHorDistOf(p.Position, SockDanger)) { hd = dd; h = a; } }
                if (h == null) continue;
                mem.pointedBy.Add(p.thingIDNumber);
                try
                {
                    float dx = p.Position.x - h.Position.x, dz = p.Position.z - h.Position.z;
                    float len = (float)Math.Sqrt(dx * dx + dz * dz);
                    if (len < 0.5f) { dx = 1f; dz = 0f; len = 1f; }
                    IntVec3 aim = new IntVec3(p.Position.x + (int)Math.Round(dx / len * SockRun), 0, p.Position.z + (int)Math.Round(dz / len * SockRun));
                    aim = aim.ClampInsideMap(map);
                    IntVec3 go;
                    if (CellFinder.TryFindRandomCellNear(aim, map, 3, x => x.Standable(map), out go))
                        p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, go), JobCondition.InterruptForced);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitWeather.Windsock: " + e, 81224266); } catch { } }
                MoteMaker.ThrowText(s.DrawPos, map, "*this way*", 4f);
                Messages.Message("A windsock betta hung in the current beside " + p.LabelShort + " in the drowned weather station, bright orange, its long fins streaming, pointing very exactly the way the current was going, which was straight away from " + h.LabelShort + "; and " + p.LabelShort + " went the way it pointed, with the current at their back.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the glass is falling (round 992)
        static void GlassFalling(Map map, PitMapMemory mem)
        {
            List<Pawn> sharks = PitLido.Alive(map, SquallDef);
            if (sharks.Count == 0) return;
            Pawn by = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) { by = p; break; }
            if (by == null) return;
            mem.barometerFell = true;
            mem.fallUntil = Find.TickManager.TicksGame + FallTicks;
            int crabs = PitLido.Alive(map, BaroDef).Count;
            MoteMaker.ThrowText(by.DrawPos, map, "*STORMY*", 5f);
            Messages.Message("Night came down on the drowned weather station, and every barometer on the wall fell at once, tap, tap, tap, the needles all swinging round to STORMY" + (crabs > 0 ? ", and the barometer groundhogs popped up out of the walls to look, " + (crabs == 1 ? "the one of them" : "all " + crabs + " of them") + ", whistling," : "") + " the way the glass falls before a squall comes in. The squall harpy eagle is out there; it has not come in yet. Get to cover while it is still out at sea.", new LookTargets(by), MessageTypeDefOf.ThreatSmall, false);
        }

        public static bool StormComing(Pawn f, Map map)
        {
            FishPawn fp = f as FishPawn;
            if (fp == null || fp.Fish == null || fp.Fish.defName != SquallDef || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && mem.barometerFell && Find.TickManager.TicksGame < mem.fallUntil;
        }

        // ---------------------------------------------------------------- it came true (round 991)
        static void CameTrue(int i, Map map)
        {
            if (i < 0 || i >= Weathers.Length) return;
            Map home = null;
            try { home = Find.AnyPlayerHomeMap; } catch { }
            if (home == null || home == map || home.weatherManager == null) return;
            WeatherDef w = DefDatabase<WeatherDef>.GetNamedSilentFail(Weathers[i]);
            if (w == null) return;
            try { if (home.weatherManager.curWeather != w) home.weatherManager.TransitionTo(w); }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitWeather.CameTrue: " + e, 81224265); } catch { } }
            Messages.Message("Up at home, a little after the forecast was read out in the drowned weather station, the weather turned, as if it had been listening: " + w.label + ". The forecast for " + ForWhom(i) + " came true after all, only somewhere else, and a long time late.", MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // The station's barometer, given at the last forecast (round 999).
    public class Building_PitHomeBarometer : Building
    {
        public const int TapHour = 7, FairDays = 10;
        int lastDay = -1, mornings, lastFairDay = -1, cleared;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeBarometerDay", -1);
            Scribe_Values.Look(ref mornings, "osHomeBarometerMornings", 0);
            Scribe_Values.Look(ref lastFairDay, "osHomeBarometerFairDay", -1);
            Scribe_Values.Look(ref cleared, "osHomeBarometerCleared", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != TapHour) return;
                lastDay = day;
                mornings++;
                if (lastFairDay < 0) lastFairDay = day;
                if (day - lastFairDay >= FairDays && Map.weatherManager != null && Map.weatherManager.curWeather != WeatherDefOf.Clear)
                {
                    lastFairDay = day;
                    cleared++;
                    Map.weatherManager.TransitionTo(WeatherDefOf.Clear);
                    Messages.Message("The needle of the barometer from the drowned weather station rose, slowly, all the way round to SET FAIR, and outside, as if it had been told, the weather began to clear.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                }
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                var there = new List<string>();
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    PitThoughts.Give(p, "OS_PitThought_SetFair");
                    there.Add(p.LabelShort);
                }
                if (there.Count == 0) return;
                MoteMaker.ThrowText(DrawPos, Map, "*tap, tap: set fair*", 4f);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the station's barometer: " + e, 81237015); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string mine = "Mornings it has read SET FAIR: " + mornings + "\nTimes it has cleared the weather: " + cleared;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
