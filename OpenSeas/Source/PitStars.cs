// THE DROWNED OBSERVATORY (round 670), a stratum below the unbottom. A great round hall under a dome that opens on
// nothing, brass telescopes everywhere (OS_PitFeature_Telescope), all pointing down at the floor: dark slate set with
// points of light in patterns, a night sky seen from above. By day lens copepods look through the lenses, orrery brittle stars walk
// with planets on their arms and a chart wobbegong lies spotted like a star map; at night comet flying fish cross, moon abalones
// wax and wane, and the eclipse sea lion hunts (the night roster). Every 250 ticks on a cesspit layer, from PitHunt:
//  - CHARTING. At night (the lights in the floor are brighter then), a diver with their eye to a telescope (within a
//    step and a half of one) four looks running (PitMapMemory.gazing) charts a constellation in the floor: one the
//    colony has not charted before, from twelve (PitLog.charted), named in a message ("the Kettle, 3 of 12"); a good
//    deal of Intellectual learned, and "charted a constellation in the floor" (+3 for two days). Once a dive for each
//    diver (charting). With all twelve charted, they find only old friends: the learning, and no new name. Stepping away
//    loses the count. By day the floor is too faint: the first time, a message says to come back at night.
//  - STAR CHARTS (round 671). Charting leaves a star chart of that constellation at the diver's feet
//    (OS_PitStarChart, named for it). At home any colonist can study it once (CompPitStarChart keeps the readers):
//    Intellectual, and "studied a star chart" (+2 for a day). The chart is not used up.
//  - THE ASTRONOMER, ALIVE (round 672). While the astronomer is on the layer, alive and up, its glow lights the floor
//    by day as well (charting works at any hour), and it points: two looks to chart, not four ("*points*"). The first
//    time, a letter (PitMapMemory.toldAstronomer).
//  - THE ASTRONOMER, DEAD (round 673). Butchered, it leaves its eye (OS_PitAstronomerEye, PitKeepsakes), a great grey
//    lens; with steel it makes a star lamp (OS_PitStarLamp, Building_PitStarLamp). At night the lamp throws the
//    observatory's lights onto the ceiling of its room and colonists asleep there sleep under the drowned stars (+2,
//    +4 with six constellations charted, +6 with all twelve). Not outdoors. Behind the bar unlock like the others.
//  - THE ECLIPSE (round 674). An eclipse sea lion within ten cells of a telescope puts the floor's lights out: no charting
//    near it ("*the lights go out*", a message the first time, toldEclipse). But the first diver ever to finish their
//    looks in the dark charts the thirteenth constellation, the Shark's Shadow, seen at no other time: a letter, a
//    great deal of Intellectual, and its chart. It does not count among the twelve (Charted()).
//  - DINING UNDER THE DROWNED STARS (round 675, Dining, from SushiBar's review): a star lamp in the bar's room at night,
//    and three or more different star charts set out within the bar's reach, each add to the stars; both, a planetarium.
//  - A WISH ON A COMET (round 676, Comet). At night, once a dive, the first diver to see a comet flying fish go by makes a
//    wish: what the colony needs most (PitWishes.Choose), coming true at home two times in three (PitWishes.Come).
//    "wished on a comet" (+3 for a day) either way. Kept in PitMapMemory.cometWished.
//  - THE DROWNED MOON (round 677, MoonDay/Phase/Full). The moon abalones wax and wane through each quadrum (new on the
//    first and last days, full on the middle three). At full moon, charting at night takes one look fewer. A moon
//    snail's shell (OS_PitMoonShell, CompPitMoonShell) shows the phase in its label and days to full: a calendar.
//  - THE DAY LIFE (round 678). A lens copepod within three cells of a telescope magnifies the floor by day, so a diver
//    there can chart ("*magnified*"; toldLens). A chart wobbegong lying still is spotted like a star map: the first diver of
//    a dive to stand over one by day copies it, a star chart of a constellation already known (Ray; rayCopied).
//  - THE WHOLE DROWNED SKY (round 679, Whole). Charting the twelfth: every telescope swings up, the dome opens on
//    lights far above, a letter; every colonist everywhere "the drowned sky is mapped" (+4, five days); and the great
//    star chart (OS_PitGreatStarChart), all twelve on one sheet, which the bar's planetarium counts as all twelve.
//  - THE WEATHER COMING (round 1431, Forecast). At home, the astronomer's eye (loose, or in a star lamp) within EyeReach
//    of the lighthouse keeper's telescope makes the telescope see further than the sky: at ForeHour every evening, if
//    no forecast is pending, it shows tomorrow's weather coming over the edge of the world (a message, picked by the
//    biome's own odds from what the season allows, PitLog.foreWeather/foreMap), and at DueHour next morning that is the
//    weather (TransitionTo). The weather comes when it was said it would; it does not stay any longer than it likes.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitStars
    {
        public const string Key = "Stars", ScopeDef = "OS_PitFeature_Telescope";
        public const float Reach = 1.9f;
        public const int Looks = 4;
        public static readonly string[] Constellations = { "the Kettle", "the Little Diver", "the Eel and Ladder", "the Drowned Cook", "the Lantern", "the Two Anchors",
            "the Sleeping Whale", "the Open Hand", "the Crab's Crown", "the Lost Glove", "the Bell", "the Ladle" };

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            try { Comet(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a wish on a comet: " + e, 81224067); }
            try { Ray(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a chart wobbegong's spots: " + e, 81224068); }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ScopeDef);
            if (def == null) return;
            List<Thing> scopes = map.listerThings.ThingsOfDef(def);
            if (scopes.Count == 0) return;
            try { Dome(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] through the dome: " + e, 81237074); }
            try { Conjunction(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the orrery conjunction: " + e, 81237073); }
            try { Blaze(map, mem, scopes); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the floor blazing: " + e, 81237068); }
            bool blazing = Find.TickManager.TicksGame < mem.blazeUntil;
            PitLog log = PitLog.Get;
            bool night = PitBiomes.NightNow();
            FishPawn astro = Astronomer(map);
            bool lit = night || astro != null || blazing;
            int looks = blazing ? 1 : astro != null ? AstroLooks : Looks;
            if (night && Full(map) && looks > 1) looks--;           // round 677: the moon abalones glow full
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.charting.Contains(p.thingIDNumber)) continue;
                Thing scope = null;
                for (int i = 0; i < scopes.Count; i++) if (scopes[i].Position.InHorDistOf(p.Position, Reach)) { scope = scopes[i]; break; }
                if (scope == null) { mem.gazing.Remove(p.thingIDNumber); continue; }
                bool lens = !lit && Nearest(map, LensDef, scope.Position, LensReach) != null;
                if (lens)
                {
                    MoteMaker.ThrowText(scope.DrawPos, map, "*magnified*", 2f);
                    if (!mem.toldLens)
                    {
                        mem.toldLens = true;
                        Messages.Message("A lens copepod has come to hang in the water at the end of the telescope " + p.LabelShort + " is looking through, its two great lens eyes in line with it, as lens copepods do, and through the two of them the faint lights of the floor are big enough to chart, even by day.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
                else if (!lit)
                {
                    if (!mem.lookedBelow)
                    {
                        try { Below(p, map, mem); }
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] the layer below, down a telescope: " + e, 81237071); }
                    }
                    if (!mem.toldStars)
                    {
                        mem.toldStars = true;
                        Messages.Message(p.LabelShort + " has put their eye to one of the drowned observatory's telescopes, all of which point down at the floor. There are lights down there, in patterns, but by day they are too faint to make anything of. At night they would be brighter.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                bool dark = Eclipsed(scope, map);
                if (dark && Known(Hidden))
                {
                    MoteMaker.ThrowText(p.DrawPos, map, "*the lights go out*", 2f);
                    if (!mem.toldEclipse)
                    {
                        mem.toldEclipse = true;
                        Messages.Message("Something black is passing over the floor of the drowned observatory, and the lights in it are going out under it: an eclipse sea lion. Nothing can be charted while it is near.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                // A STUDIED EYE (round 1384): a colonist who has studied a star chart at home knows how the floor is read,
                // and finds a constellation in two looks instead of four (no help when it is already quicker).
                int need = looks;
                bool studied = log != null && log.chartStudied.Contains(p.thingIDNumber);
                if (studied && need > StudiedLooks) need = StudiedLooks;
                int n;
                mem.gazing.TryGetValue(p.thingIDNumber, out n);
                mem.gazing[p.thingIDNumber] = ++n;
                if (n < need) { MoteMaker.ThrowText(p.DrawPos, map, studied && need < looks ? "*knows where to look*" : "*looks down*", 2f); continue; }
                mem.gazing.Remove(p.thingIDNumber);
                mem.charting.Add(p.thingIDNumber);
                if (dark) { Shadow(p, map); continue; }
                if (astro != null) Helped(p, astro, map, mem, night);
                if (astro != null && !mem.sawHome && scope == Biggest(scopes))
                {
                    try { FromBelow(p, astro, map, mem); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the colony from below: " + e, 81237070); }
                }
                Chart(p, scope, map);
            }
        }

        // THE DROWNED MOON (round 677). The moon abalones wax and wane together through each quadrum: new on its first and
        // last days, full on the middle three. At full moon they glow so brightly that the floor is easy to read at
        // night, and a constellation takes one look fewer. A moon abalone's shell (OS_PitMoonShell, PitKeepsakes) goes
        // on waxing and waning with them wherever it is, and says so: a calendar of the drowned moon.
        public const string MoonShellDef = "OS_PitMoonShell";

        public static int MoonDay(Map map)
        {
            if (map == null) map = Find.AnyPlayerHomeMap;
            return map == null ? 0 : GenLocalDate.DayOfQuadrum(map);
        }

        public static bool Full(Map map) { int d = MoonDay(map); return d >= 6 && d <= 8; }

        public static string Phase(Map map)
        {
            int d = MoonDay(map);
            if (d == 0 || d == 14) return "new";
            if (d >= 6 && d <= 8) return "full";
            return d < 6 ? "waxing" : "waning";
        }

        public static int DaysToFull(Map map)
        {
            int d = MoonDay(map);
            return d < 6 ? 6 - d : d <= 8 ? 0 : 15 - d + 6;
        }

        // A WISH ON A COMET (round 676): at night, the first time in a dive that a diver sees a comet flying fish go by (within
        // CometSight, in sight; one chance in four each look), they make a wish, for what the colony needs most
        // (PitWishes.Choose), and it comes true at home (PitWishes.Come), two times in three. Either way, the wish.
        public const string CometDef = "Fish_Pit_CometEel";
        public const float CometSight = 14f, CometChance = 0.25f, CometTrue = 0.67f;

        // THE COMET FORETOLD (round 1387). The great star chart, all twelve constellations on one sheet, is read the way the
        // floor is read, and the colony can work out from it which night the next comet flying fish will cross the drowned
        // observatory (PitLog.cometDay, a few days off, rolled again once it has passed). Its inspect pane says which.
        // On that night the first diver who sees one go by always makes their wish, and it always comes true.
        public static int CometDay()
        {
            PitLog log = PitLog.Get;
            if (log == null) return -1;
            if (log.cometDay < GenDate.DaysPassed) log.cometDay = GenDate.DaysPassed + Rand.RangeInclusive(2, 7);
            return log.cometDay;
        }

        static bool Foretold()
        {
            PitLog log = PitLog.Get;
            if (log == null || log.cometDay != GenDate.DaysPassed) return false;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(GreatChartDef);
            if (def == null) return false;
            foreach (Map m in Find.Maps)
                if (m.IsPlayerHome && m.listerThings.ThingsOfDef(def).Count > 0) return true;
            return false;
        }

        static void Comet(Map map, PitMapMemory mem)
        {
            bool foretold = Foretold();
            if (mem.cometWished || !PitBiomes.NightNow() || (!foretold && !Rand.Chance(CometChance))) return;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != CometDef) continue;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Downed || !p.Awake() || !p.Position.InHorDistOf(f.Position, CometSight) || !GenSight.LineOfSight(p.Position, f.Position, map)) continue;
                    mem.cometWished = true;
                    Wish(p, f, foretold);
                    return;
                }
            }
        }

        static void Wish(Pawn p, FishPawn comet, bool foretold)
        {
            Map home = CesspitDiving.Surface();
            if (home == null) home = Find.AnyPlayerHomeMap;
            int kind = PitWishes.Choose(home);
            PitThoughts.Give(p, "OS_PitThought_CometWish");
            MoteMaker.ThrowText(comet.DrawPos, comet.Map, "*whoosh*", 3f);
            MoteMaker.ThrowText(p.DrawPos, p.Map, "*makes a wish*", 3f);
            string head = "A comet flying fish went by over the floor of the drowned observatory, white and fast, skimming, its long blue-banded fins spread and its wake streaming out behind it like a tail, and " + p.LabelShort + " shut their eyes and made a wish on it: " + PitWishes.KindWords[Math.Max(0, Math.Min(kind, 3))] + ".\n\n";
            if (foretold) head += "It was the night the great star chart at home said it would be. A wish on a foretold comet does not go astray.\n\n";
            if (home == null || (!foretold && !Rand.Chance(CometTrue)))
            {
                PitWishes.Write(p, PitWishes.KindWords[Math.Max(0, Math.Min(kind, 3))], "on a comet flying fish in the drowned observatory", kind, false);     // the wish book (round 1631)
                Find.LetterStack.ReceiveLetter("A wish on a comet", head + "It was only a flying fish. But it was a very fine one, and " + p.LabelShort + " is glad to have seen it.", LetterDefOf.NeutralEvent, new LookTargets(p));
                return;
            }
            PitWishes.Write(p, PitWishes.KindWords[Math.Max(0, Math.Min(kind, 3))], "on a comet flying fish in the drowned observatory", kind, true);     // the wish book (round 1631)
            Find.LetterStack.ReceiveLetter("A wish on a comet", head + PitWishes.Come(home, kind), LetterDefOf.PositiveEvent, new LookTargets(p));
            PitLog log = PitLog.Get;
            if (log != null && !log.cometThanks.Contains(p.thingIDNumber)) log.cometThanks.Add(p.thingIDNumber);     // owes the wishing floor a coin (round 1385)
        }

        // DINING UNDER THE DROWNED STARS (round 675), from the sushi bar's review: a star lamp in the bar's room at night
        // (+0.15, +0.25 once all twelve show), and star charts set out within the bar's reach, three or more different
        // constellations (+0.1, a little more for each beyond three, up to +0.25). Both together, a "planetarium" line.
        public static float Dining(Building_SushiBar bar, ref string why)
        {
            float s = Sky(bar, ref why);
            try { s += MoonViewing(bar, ref why); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] moon-viewing sushi: " + e, 81224529); }
            return s;
        }

        // MOON-VIEWING SUSHI (round 1323): a moon shell set out within the bar's reach, on the three nights it is full,
        // and the diners linger over their plates to look at it: +0.25. Waxing or waning, it is only a shell.
        public static float MoonViewing(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned || !Full(bar.Map)) return 0f;
            int h = GenLocalDate.HourOfDay(bar.Map);
            if (h >= 6 && h < 18) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(MoonShellDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                why += ", moon-viewing: a full moon shell set out on the counter, and nobody in any hurry to finish";
                return 0.25f;
            }
            return 0f;
        }

        static float Sky(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            float stars = 0f;
            bool lamp = false;
            ThingDef lampDef = DefDatabase<ThingDef>.GetNamedSilentFail(LampDef);
            Room room = bar.GetRoom();
            if (lampDef != null && room != null && !room.PsychologicallyOutdoors && PitBiomes.NightNow())
            {
                List<Thing> lamps = bar.Map.listerThings.ThingsOfDef(lampDef);
                for (int i = 0; i < lamps.Count; i++) if (lamps[i].Spawned && lamps[i].GetRoom() == room) { lamp = true; break; }
            }
            var seen = new List<string>();
            ThingDef chartDef = DefDatabase<ThingDef>.GetNamedSilentFail(ChartDef);
            if (chartDef != null)
            {
                List<Thing> charts = bar.Map.listerThings.ThingsOfDef(chartDef);
                for (int i = 0; i < charts.Count; i++)
                {
                    if (!charts[i].Spawned || !charts[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                    CompPitStarChart c = charts[i].TryGetComp<CompPitStarChart>();
                    if (c != null && !c.constellation.NullOrEmpty() && !seen.Contains(c.constellation)) seen.Add(c.constellation);
                }
            }
            ThingDef greatDef = DefDatabase<ThingDef>.GetNamedSilentFail(GreatChartDef);       // round 679: the great chart is all twelve
            if (greatDef != null)
            {
                List<Thing> great = bar.Map.listerThings.ThingsOfDef(greatDef);
                for (int i = 0; i < great.Count; i++)
                    if (great[i].Spawned && great[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius))
                    {
                        for (int k = 0; k < Constellations.Length; k++) if (!seen.Contains(Constellations[k])) seen.Add(Constellations[k]);
                        break;
                    }
            }
            bool wall = seen.Count >= 3;
            if (lamp && wall)
            {
                why += ", and they dined in a planetarium: the drowned stars turning on the ceiling, and the charts of them (" + seen.Count + ") set out to find them by";
                return Building_PitStarLamp.Stage() == 2 ? 0.45f : 0.35f;
            }
            if (lamp)
            {
                why += Building_PitStarLamp.Stage() == 2 ? ", under all twelve drowned constellations turning slowly on the ceiling" : ", under little drowned stars thrown on the ceiling by a lamp";
                stars += Building_PitStarLamp.Stage() == 2 ? 0.25f : 0.15f;
            }
            if (wall)
            {
                why += ", with star charts to pore over between courses, " + seen.Count + " constellations nobody had heard of";
                stars += Math.Min(0.25f, 0.1f + 0.05f * (seen.Count - 3));
            }
            return stars;
        }

        // THE ECLIPSE (round 674): an eclipse sea lion within EclipseRange of the telescope blots out the floor's lights.
        // The first time anyone keeps looking through one, they see what only shows in the dark: a thirteenth
        // constellation, made of the few lights the sea lion's shadow does not cover. Charted once, ever (it does not count
        // among the twelve); after that, an eclipse only stops the charting.
        public const string EclipseDef = "Fish_Pit_EclipseShark", Hidden = "the Shark's Shadow";
        public const float EclipseRange = 10f, HiddenXp = 4000f;

        static bool Eclipsed(Thing scope, Map map)
        {
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == EclipseDef && f.Position.InHorDistOf(scope.Position, EclipseRange)) return true;
            }
            return false;
        }

        // THE FLOOR BLAZES (round 1383). Kill an eclipse sea lion mid-eclipse, within EclipseRange of a telescope, and
        // every light it was covering comes on at once, and every other light in the floor with it, brighter than they
        // have ever been: for an hour the whole layer is lit as if by day (PitLight takes Blazing), and a constellation
        // can be charted at a glance, one look, at any hour. Once a dive (blazed, blazeUntil).
        public const int BlazeTicks = 2500, StudiedLooks = 2;
        static Map blazeMap;
        static int blazeEnds;

        // THE CONJUNCTION (round 1390). Twice a season (the fourth and eleventh days of each quadrum), at noon, the orrery
        // brittle stars' planets come into line, every one of them, a row of little brass worlds across the floor, and the
        // lights under them answer: for an hour the floor is at its brightest, by day, as when it blazes (Blazing; one
        // look to chart). Needs two or more orrery brittle stars alive on the layer. Once a dive (conjoined).
        public const string OrreryDef = "Fish_Pit_OrreryCrab";

        // THROUGH THE DOME (round 1391). After the whole drowned sky is charted, the dome over the observatory stays open a
        // crack, on whatever is up there, and once a season (PitLog.domeSeason) something comes down through it while
        // divers are on the layer, turning over slowly in the water, and settles on the floor among the lights: a lump of
        // a fallen star, still warm (plasteel, uranium or gold, as a meteorite has), something somebody up there lost
        // (as on the lost property office's shelves), or a real falling star, a comet flying fish, come down to see.
        static readonly string[] Ores = { "Plasteel", "Uranium", "Gold" };

        static void Dome(Map map)
        {
            PitLog log = PitLog.Get;
            if (log == null || Charted() < Constellations.Length) return;
            int season = GenDate.Year(Find.TickManager.TicksAbs, 0f) * 4 + (int)GenLocalDate.Season(map);
            if (log.domeSeason == season || !Rand.Chance(0.02f)) return;
            List<Pawn> ours = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
            if (ours.Count == 0) return;
            Pawn near = ours.RandomElement();
            IntVec3 c = CellFinder.StandableCellNear(near.Position, map, 8f);
            if (!c.IsValid) return;
            log.domeSeason = season;
            string what;
            Thing left = null;
            int roll = Rand.Range(0, 3);
            if (roll == 0)
            {
                ThingDef ore = DefDatabase<ThingDef>.GetNamedSilentFail(Ores.RandomElement());
                if (ore == null) return;
                left = ThingMaker.MakeThing(ore);
                left.stackCount = Math.Min(ore.stackLimit, ore == ThingDefOf.Gold ? Rand.RangeInclusive(10, 25) : Rand.RangeInclusive(8, 15));
                what = "a lump of a fallen star, black and pitted and still warm to the touch, with " + left.def.label + " in it";
            }
            else if (roll == 1)
            {
                left = PitLost.Gift();
                if (left == null) return;
                what = left.LabelNoCount + ", that somebody, somewhere up there, must have dropped";
            }
            else
            {
                FishPawn f = PitMenagerie.Spawn(CometDef, map, c);
                if (f == null) return;
                what = "a comet flying fish, white and blue-banded, that came down through the crack like a real falling star and has gone off over the floor as if it had always been there";
                MoteMaker.ThrowText(f.DrawPos, map, "*a falling star*", 4f);
                Messages.Message("Through the crack the dome of the drowned observatory has stayed open since the whole sky was charted, something has come down, turning over slowly in the water: " + what + ".", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            if (!GenPlace.TryPlaceThing(left, c, map, ThingPlaceMode.Near)) return;
            MoteMaker.ThrowText(left.DrawPos, map, "*something comes down*", 4f);
            Messages.Message("Through the crack the dome of the drowned observatory has stayed open since the whole sky was charted, something has come down, turning over slowly in the water, and settled on the floor among the lights: " + what + ".", new LookTargets(left), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Conjunction(Map map, PitMapMemory mem)
        {
            if (mem.conjoined || GenLocalDate.HourOfDay(map) != 12) return;
            int d = GenLocalDate.DayOfQuadrum(map);
            if (d != 3 && d != 10) return;          // the 4th and 11th days (DayOfQuadrum counts from 0)
            var orreries = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == OrreryDef) orreries.Add(f);
            }
            if (orreries.Count < 2) return;
            mem.conjoined = true;
            int now = Find.TickManager.TicksGame;
            if (mem.blazeUntil < now + BlazeTicks) mem.blazeUntil = now + BlazeTicks;
            blazeMap = map;
            blazeEnds = mem.blazeUntil;
            for (int i = 0; i < orreries.Count; i++) MoteMaker.ThrowText(orreries[i].DrawPos, map, "*in line*", 3f);
            Messages.Message("Noon, and every orrery brittle star in the drowned observatory has stopped where it is, arms up, and turned its little brass planets until they are all in one line across the floor: a conjunction. The lights under them answer, all at once. For an hour the floor is at its brightest, by day, and a constellation can be charted at a glance.", new LookTargets(orreries[0]), MessageTypeDefOf.PositiveEvent, false);
        }

        public static bool Blazing(Map map) { return map != null && map == blazeMap && Find.TickManager.TicksGame < blazeEnds; }

        static void Blaze(Map map, PitMapMemory mem, List<Thing> scopes)
        {
            int now = Find.TickManager.TicksGame;
            if (now < mem.blazeUntil) { blazeMap = map; blazeEnds = mem.blazeUntil; return; }      // after a load
            if (mem.blazed) return;
            List<Thing> dead = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            for (int i = 0; i < dead.Count; i++)
            {
                Corpse c = dead[i] as Corpse;
                FishPawn f = c == null ? null : c.InnerPawn as FishPawn;
                if (f == null || f.Fish == null || f.Fish.defName != EclipseDef || c.Age > 600) continue;
                Thing scope = null;
                for (int j = 0; j < scopes.Count; j++) if (scopes[j].Position.InHorDistOf(c.Position, EclipseRange)) { scope = scopes[j]; break; }
                if (scope == null) continue;
                mem.blazed = true;
                mem.blazeUntil = now + BlazeTicks;
                blazeMap = map;
                blazeEnds = mem.blazeUntil;
                for (int j = 0; j < scopes.Count; j++) MoteMaker.ThrowText(scopes[j].DrawPos, map, "*blaze*", 3f);
                MoteMaker.ThrowText(c.DrawPos, map, "*every light comes on*", 5f);
                Messages.Message("The eclipse sea lion is dead in the middle of its eclipse, and every light in the drowned observatory's floor that it was covering has come on at once, and all the others with them, brighter than they have ever been. For an hour the whole layer is lit as if by day, and every constellation in the floor can be read at a glance.", new LookTargets(c), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        public static bool Known(string name) { PitLog log = PitLog.Get; return log != null && log.charted.Contains(name); }

        // how many of the twelve the colony has charted (the thirteenth does not count)
        public static int Charted()
        {
            int n = 0;
            for (int i = 0; i < Constellations.Length; i++) if (Known(Constellations[i])) n++;
            return n;
        }

        static void Shadow(Pawn p, Map map)
        {
            if (p.skills != null) p.skills.Learn(SkillDefOf.Intellectual, HiddenXp, true);
            PitLog log = PitLog.Get;
            if (log != null) log.charted.Add(Hidden);
            PitThoughts.Give(p, "OS_PitThought_Charted");
            MoteMaker.ThrowText(p.DrawPos, map, "*" + Hidden + "*", 5f);
            Find.LetterStack.ReceiveLetter("A thirteenth constellation", "An eclipse sea lion passed over the floor of the drowned observatory, and every light in it went out but a few, and " + p.LabelShort + " kept looking anyway. The few that were left made a shape, drawn in the only stars its own shadow does not cover: a long dark fish, swimming, the one the old charts call the Shark's Shadow. It cannot be seen at any other time.\n\n" + p.LabelShort + " has charted " + Hidden + ", the thirteenth constellation, and drawn it out on a sheet to bring home.", LetterDefOf.PositiveEvent, new LookTargets(p));
            try { Drop(Hidden, p.Position, map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the shark's shadow: " + e, 81224065); }
        }

        // THE DAY LIFE (round 678). A lens copepod within LensReach of a telescope by day magnifies the floor through it, so
        // the diver there can chart (a message the first time, toldLens). And a chart wobbegong lying still is spotted like a
        // star map: the first diver of the dive to stand over one by day copies its spots into a star chart of a
        // constellation the colony already knows (or a nameless one, before any are charted); once a dive (rayCopied).
        public const string LensDef = "Fish_Pit_Lensfish", RayDef = "Fish_Pit_ChartRay";
        public const float LensReach = 3f, RayReach = 1.6f;

        static FishPawn Nearest(Map map, string defName, IntVec3 at, float within)
        {
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == defName && f.Position.InHorDistOf(at, within)) return f;
            }
            return null;
        }

        static void Ray(Map map, PitMapMemory mem)
        {
            if (mem.rayCopied || PitBiomes.NightNow()) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !p.Awake()) continue;
                FishPawn ray = Nearest(map, RayDef, p.Position, RayReach);
                if (ray == null || (ray.pather != null && ray.pather.Moving)) continue;
                mem.rayCopied = true;
                var known = new List<string>();
                for (int i = 0; i < Constellations.Length; i++) if (Known(Constellations[i])) known.Add(Constellations[i]);
                if (Known(Hidden)) known.Add(Hidden);
                string name = known.Count > 0 ? known[Rand.Range(0, known.Count)] : null;
                MoteMaker.ThrowText(ray.DrawPos, map, "*holds still*", 3f);
                Messages.Message(p.LabelShort + " has found a chart wobbegong lying still on the floor of the drowned observatory, its flat back spotted like a star map, and has copied the spots onto a sheet before it moved: " + (name != null ? "it is " + name + ", the very same, spot for spot." : "a constellation nobody has charted yet, and no name to give it.") + " A star chart, to bring home.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                if (name != null) Drop(name, p.Position, map);
                else
                {
                    ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ChartDef);
                    if (def != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(def), p.Position, map, ThingPlaceMode.Near);
                }
                return;
            }
        }

        // THE WHOLE DROWNED SKY (round 679): when the twelfth constellation is charted, every telescope in the
        // observatory swings round and up at once, the dome above opens, and down through it, for a moment, the lights in
        // the floor are answered by lights above: a letter. Every colonist, everywhere, is glad of it (+4 for five days,
        // OS_PitThought_WholeSky), and the diver who charted the last one draws all twelve onto one great sheet
        // (OS_PitGreatStarChart): a whole wall of stars for the bar's planetarium (Dining counts it as all twelve).
        public const string GreatChartDef = "OS_PitGreatStarChart";

        static void Whole(Pawn p, Map map)
        {
            foreach (Map m in Find.Maps)
                foreach (Pawn c in m.mapPawns.FreeColonistsSpawned) PitThoughts.Give(c, "OS_PitThought_WholeSky");
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(GreatChartDef);
            if (def != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(def), p.Position, map, ThingPlaceMode.Near);
            List<Thing> scopes = map.listerThings.ThingsOfDef(DefDatabase<ThingDef>.GetNamedSilentFail(ScopeDef));
            for (int i = 0; i < scopes.Count; i++) MoteMaker.ThrowText(scopes[i].DrawPos, map, "*swings up*", 4f);
            Find.LetterStack.ReceiveLetter("The whole drowned sky", p.LabelShort + " has charted the last of the twelve, and as they took their eye from the telescope, every telescope in the drowned observatory swung round on its tripod, all at once, with a long grinding of old brass, and pointed up.\n\nThe dome above, that has opened on nothing for as long as anyone knows, opened on something: far up, through all that water, little lights, in patterns, answering the ones in the floor. Then the water went dark again.\n\nEvery one of the twelve is charted. " + p.LabelShort + " has drawn them all onto one great sheet, to bring home.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        // the astronomer, alive (round 672): while it is on the layer, its own glow lights the floor, by day too, and
        // it leans over the diver's telescope and points; charting takes two looks instead of four
        public const string AstronomerDef = "Fish_Pit_Astronomer";
        public const int AstroLooks = 2;

        static FishPawn Astronomer(Map map)
        {
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == AstronomerDef) return f;
            }
            return null;
        }

        static void Helped(Pawn p, FishPawn astro, Map map, PitMapMemory mem, bool night)
        {
            MoteMaker.ThrowText(astro.DrawPos, map, "*points*", 3f);
            if (mem.toldAstronomer) return;
            mem.toldAstronomer = true;
            Find.LetterStack.ReceiveLetter("The astronomer points", "While " + p.LabelShort + " had their eye to a telescope in the drowned observatory, the astronomer came: a vast old grey narwhal, mottled pale like a night sky and glowing faintly all over" + (night ? "" : ", bright enough to light the floor in the middle of the day") + ". It laid its long spiralled tusk over " + p.LabelShort + "'s shoulder, very gently, and pointed down the telescope, at a shape in the lights.\n\nWhile the astronomer is on the layer, its light shows the floor by day as well as by night, and it helps: a constellation takes two looks to chart instead of four.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        // THE LAYER BELOW (round 1388). By day the floor's lights are too faint to chart, but the first diver of a dive to
        // put their eye to a telescope by day sees past them, through the floor as if it were glass, to the next layer
        // down, and what is on it: a stratum, picked now and held (PitLog.foreseenKey/foreseenDepth), so that when the
        // party goes down the hole, that is the place they find (CesspitDive.Make; the open eye still wins).
        static void Below(Pawn p, Map map, PitMapMemory mem)
        {
            mem.lookedBelow = true;
            PitLog log = PitLog.Get;
            CesspitDive cd = CesspitDive.Get;
            if (log == null || cd == null) return;
            var pick = new List<PitBiome>();
            foreach (PitBiome b in PitBiomes.Strata()) if (b.key != Key) pick.Add(b);
            if (pick.Count == 0) return;
            PitBiome next = pick.RandomElement();
            log.foreseenKey = next.key;
            log.foreseenDepth = cd.depth + 1;
            var seen = new List<string>();
            for (int i = 0; i < next.day.Length && seen.Count < 3; i++)
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(next.day[i]);
                if (d != null) seen.Add(Find.ActiveLanguageWorker.WithIndefiniteArticle(d.label));
            }
            MoteMaker.ThrowText(p.DrawPos, map, "*looks further down*", 3f);
            Find.LetterStack.ReceiveLetter("Down the telescope", p.LabelShort + " has put their eye to one of the drowned observatory's telescopes by day. The lights in the floor are too faint to make anything of, but past them, through the floor as if it were glass, there is another place, further down: " + next.name + "." + (seen.Count > 0 ? " Small and clear, as if it were just under their hand: " + GenText.ToCommaList(seen, true) + "." : "") + "\n\nThat is what is under this layer. When the party goes down the hole, that is where they will come out.", LetterDefOf.NeutralEvent, new LookTargets(p));
        }

        // THE COLONY FROM BELOW (round 1386). The biggest telescope in the observatory (the first one there) is the
        // astronomer's own. Once a dive, when a diver charts at it with the astronomer helping, the astronomer swings the
        // great brass tube round, up instead of down, and lets them look: through all the layers of crystal water, far
        // above, the colony, from underneath, the way the floor's lights must see it. A letter says what they saw at home
        // just then (who was there and what they were doing, the weather), and the diver is moved by it (+4, three days).
        static Thing Biggest(List<Thing> scopes)
        {
            Thing first = null;
            for (int i = 0; i < scopes.Count; i++) if (first == null || scopes[i].thingIDNumber < first.thingIDNumber) first = scopes[i];
            return first;
        }

        static void FromBelow(Pawn p, FishPawn astro, Map map, PitMapMemory mem)
        {
            Map home = Find.AnyPlayerHomeMap;
            if (home == null || home == map) return;
            mem.sawHome = true;
            var seen = new List<string>();
            foreach (Pawn x in home.mapPawns.FreeColonistsSpawned)
            {
                if (seen.Count >= 4) break;
                string doing = !x.Awake() ? "asleep" : x.Downed ? "lying hurt" : x.CurJobDef != null && !x.CurJobDef.label.NullOrEmpty() ? x.CurJobDef.label : "standing about";
                seen.Add(x.LabelShort + " " + doing);
            }
            string weather = home.weatherManager != null && home.weatherManager.curWeather != null ? home.weatherManager.curWeather.label : "weather";
            string people = seen.Count == 0 ? "Nobody was about: the colony was empty and still, waiting for them to come home." : "Small and far and upside down, there they were: " + GenText.ToCommaList(seen, true) + ".";
            MoteMaker.ThrowText(astro.DrawPos, map, "*turns the telescope up*", 4f);
            PitThoughts.Give(p, "OS_PitThought_SawHomeFromBelow");
            Find.LetterStack.ReceiveLetter("The colony from below", "The astronomer has taken the biggest telescope in the drowned observatory in its tusk, the great brass one that is its own, and swung it round, slowly, so that it points up instead of down, and let " + p.LabelShort + " look.\n\nUp through all the layers of crystal water, very far above, the colony, from underneath, the way the lights in the floor must see it: the " + weather + " over it, the roofs from below like the hulls of boats. " + people + "\n\nThe astronomer let them look as long as they liked.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        static void Chart(Pawn p, Thing scope, Map map)
        {
            try { Firmament.Looked(map, p.Position); }      // what they are charting is the Firmament, and it feels itself looked at (PitFirmament.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Firmament, looked at: " + e, 81241771); }
            if (p.skills != null) p.skills.Learn(SkillDefOf.Intellectual, 2000f, true);
            PitLog log = PitLog.Get;
            var left = new List<string>();
            for (int i = 0; i < Constellations.Length; i++) if (!Known(Constellations[i])) left.Add(Constellations[i]);
            if (left.Count == 0)
            {
                MoteMaker.ThrowText(p.DrawPos, map, "*old friends*", 3f);
                Messages.Message(p.LabelShort + " has spent a while at a telescope in the drowned observatory, looking down at the lights in the floor, and found only old friends there: every one of the twelve is charted.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            string name = left[Rand.Range(0, left.Count)];
            if (log != null) log.charted.Add(name);
            PitThoughts.Give(p, "OS_PitThought_Charted");
            MoteMaker.ThrowText(p.DrawPos, map, "*" + name + "*", 4f);
            Messages.Message(p.LabelShort + " has kept their eye to a telescope in the drowned observatory long enough to see a shape in the lights of the floor, and has charted it: " + name + " (" + Charted() + " of " + Constellations.Length + "). They have drawn it out on a sheet, to bring home.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            try { Drop(name, p.Position, map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] star chart: " + e, 81224062); }
            try { if (Charted() == Constellations.Length) Whole(p, map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the whole drowned sky: " + e, 81224069); }
        }

        public const int ForeHour = 18, DueHour = 6;
        public const float EyeReach = 3f;

        // hourly (PitBottles): the keeper's telescope with the astronomer's eye by it shows tomorrow's weather (round 1431)
        public static void Forecast()
        {
            PitLog log = PitLog.Get;
            if (log == null) return;
            if (!log.foreWeather.NullOrEmpty())         // a forecast for a map that is gone is forgotten
            {
                bool there = false;
                foreach (Map m in Find.Maps) if (m.uniqueID == log.foreMap) there = true;
                if (!there) { log.foreWeather = null; log.foreMap = -1; }
            }
            foreach (Map map in Find.Maps)
            {
                if (!map.IsPlayerHome) continue;
                int h = GenLocalDate.HourOfDay(map);
                if (h == DueHour && log.foreMap == map.uniqueID && !log.foreWeather.NullOrEmpty())
                {
                    WeatherDef due = DefDatabase<WeatherDef>.GetNamedSilentFail(log.foreWeather);
                    log.foreWeather = null; log.foreMap = -1;
                    if (due == null) continue;
                    if (map.weatherManager.curWeather != due) map.weatherManager.TransitionTo(due);
                    Messages.Message("The weather the keeper's telescope saw coming last night has come, " + due.label + ", on the hour, as it said.", MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                if (h != ForeHour || !log.foreWeather.NullOrEmpty()) continue;
                Thing scope = Scope(map);
                if (scope == null) continue;
                WeatherDef next = Pick(map);
                if (next == null) continue;
                log.foreWeather = next.defName; log.foreMap = map.uniqueID;
                MoteMaker.ThrowText(scope.DrawPos, map, "*tomorrow: " + next.label + "*", 5f);
                Messages.Message("Through the keeper's telescope, with the astronomer's eye set by it, you can see further than the sky goes: tomorrow, coming up over the edge of the world in the dusk, small and plain. It will be " + next.label + " by morning.", new LookTargets(scope), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        static Thing Scope(Map map)
        {
            ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(PitLighthouse.TelescopeDef);
            if (sd == null) return null;
            List<Thing> scopes = map.listerThings.ThingsOfDef(sd);
            string[] eyes = { EyeDef, LampDef };
            for (int i = 0; i < scopes.Count; i++)
            {
                if (!scopes[i].Spawned) continue;
                for (int e = 0; e < eyes.Length; e++)
                {
                    ThingDef ed = DefDatabase<ThingDef>.GetNamedSilentFail(eyes[e]);
                    if (ed == null) continue;
                    List<Thing> all = map.listerThings.ThingsOfDef(ed);
                    for (int k = 0; k < all.Count; k++) if (all[k].Spawned && all[k].Position.InHorDistOf(scopes[i].Position, EyeReach)) return scopes[i];
                }
            }
            return null;
        }

        static WeatherDef Pick(Map map)
        {
            if (map.Biome == null || map.Biome.baseWeatherCommonalities == null) return null;
            float temp = map.mapTemperature.OutdoorTemp;
            var ok = new List<WeatherCommonalityRecord>();
            foreach (WeatherCommonalityRecord r in map.Biome.baseWeatherCommonalities)
                if (r != null && r.weather != null && r.commonality > 0f && r.weather.temperatureRange.Includes(temp)) ok.Add(r);
            if (ok.Count == 0) return null;
            return ok.RandomElementByWeight(delegate (WeatherCommonalityRecord r) { return r.commonality; }).weather;
        }

        // round 671: the diver draws the constellation out, and the chart comes home in their hands
        public const string ChartDef = "OS_PitStarChart", EyeDef = "OS_PitAstronomerEye", LampDef = "OS_PitStarLamp";
        public const float ReadXp = 1200f;

        public static void Drop(string name, IntVec3 at, Map map)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ChartDef);
            if (def == null) return;
            Thing chart = ThingMaker.MakeThing(def);
            CompPitStarChart c = chart.TryGetComp<CompPitStarChart>();
            if (c != null) c.constellation = name;
            GenPlace.TryPlaceThing(chart, at, map, ThingPlaceMode.Near);
        }
    }

    // the astronomer's eye on a brass stand (round 673): at night it throws the drowned observatory's lights up onto the
    // ceiling of its room, and anyone asleep in that room sleeps under them; the more constellations the colony has
    // charted, the more of the sky it shows (three stages: a few, most, all twelve)
    public class Building_PitStarLamp : Building
    {
        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned || !PitBiomes.NightNow()) return;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                int stage = Stage();
                if (Rand.Chance(0.1f)) MoteMaker.ThrowText(DrawPos, Map, stage == 2 ? "*all twelve, turning*" : "*stars on the ceiling*", 2f);
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                    if (!p.Awake() && p.GetRoom() == room) PitThoughts.Give(p, "OS_PitThought_StarLamp", stage);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] star lamp: " + e, 81224064); }
        }

        public static int Stage()
        {
            int n = PitStars.Charted();
            return n >= PitStars.Constellations.Length ? 2 : n >= 6 ? 1 : 0;
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            int n = PitStars.Charted();
            string mine = "At night, it shows " + (n == 0 ? "only loose stars, none of them charted yet" : n + " of the " + PitStars.Constellations.Length + " constellations the colony has charted") + " on the ceiling" + (PitStars.Known(PitStars.Hidden) ? ", and, very faint, a thirteenth." : ".");
            return s.NullOrEmpty() ? mine : s + "\n" + mine;
        }
    }

    // a star chart of one of the floor's constellations (round 671): each colonist may read it once
    public class CompPitStarChart : ThingComp
    {
        public string constellation;
        public List<int> readers = new List<int>();

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref constellation, "osConstellation", null);
            Scribe_Collections.Look(ref readers, "osChartReaders", LookMode.Value);
            if (readers == null) readers = new List<int>();
        }

        public override string TransformLabel(string label) { return constellation.NullOrEmpty() ? label : label + ": " + constellation; }

        public override string CompInspectStringExtra()
        {
            if (constellation.NullOrEmpty()) return null;
            return "The constellation " + constellation + ", charted in the floor of the drowned observatory. Read by " + readers.Count + (readers.Count == 1 ? " colonist." : " colonists.");
        }
    }

    // the great star chart foretells the comet (round 1387)
    public class CompPitGreatChart : ThingComp
    {
        public override string CompInspectStringExtra()
        {
            int day = PitStars.CometDay();
            if (day < 0) return null;
            int to = day - GenDate.DaysPassed;
            return "Read by the lights, the next comet flying fish crosses the drowned observatory " + (to <= 0 ? "tonight." : to == 1 ? "tomorrow night." : "in " + to + " nights.");
        }
    }

    public class CompProperties_PitGreatChart : CompProperties { public CompProperties_PitGreatChart() { compClass = typeof(CompPitGreatChart); } }

    // a moon abalone's shell, waxing and waning with the drowned moon (round 677)
    public class CompPitMoonShell : ThingComp
    {
        public override string TransformLabel(string label) { return label + " (" + PitStars.Phase(parent.MapHeld) + ")"; }

        public override string CompInspectStringExtra()
        {
            Map m = parent.MapHeld;
            int to = PitStars.DaysToFull(m);
            return "The drowned moon is " + PitStars.Phase(m) + (to == 0 ? ": the floor of the observatory is bright tonight, and a constellation is quicker to chart." : ": full in " + to + (to == 1 ? " day." : " days."));
        }
    }

    public class CompProperties_PitMoonShell : CompProperties { public CompProperties_PitMoonShell() { compClass = typeof(CompPitMoonShell); } }

    public class CompProperties_PitStarChart : CompProperties { public CompProperties_PitStarChart() { compClass = typeof(CompPitStarChart); } }

    public class CompUseEffect_PitStarChart : CompUseEffect
    {
        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            CompPitStarChart c = parent.TryGetComp<CompPitStarChart>();
            if (c != null && c.readers.Contains(p.thingIDNumber)) return "Has already read this chart.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                CompPitStarChart c = parent.TryGetComp<CompPitStarChart>();
                if (c != null) c.readers.Add(usedBy.thingIDNumber);
                PitLog log = PitLog.Get;
                if (log != null && !log.chartStudied.Contains(usedBy.thingIDNumber)) log.chartStudied.Add(usedBy.thingIDNumber);      // round 1384
                string name = c != null && !c.constellation.NullOrEmpty() ? c.constellation : "a constellation";
                if (usedBy.skills != null) usedBy.skills.Learn(SkillDefOf.Intellectual, PitStars.ReadXp, true);
                PitThoughts.Give(usedBy, "OS_PitThought_ReadStarChart");
                if (usedBy.MapHeld != null) MoteMaker.ThrowText(usedBy.DrawPos, usedBy.MapHeld, "*" + name + "*", 3f);
                Messages.Message(usedBy.LabelShort + " has studied a star chart of " + name + ", drawn from the lights in the floor of the drowned observatory, and could find it now with their eyes shut.", new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading a star chart: " + e, 81224063); }
        }
    }

    // A PLANETARIUM IN THE BEDROOM (round 1322): star charts of all twelve constellations (or the great chart) in the
    // room where a colonist has their bed, and they sleep under the drowned sky: +4, for as long as it is so.
    public class ThoughtWorker_PitPlanetarium : ThoughtWorker
    {
        protected override ThoughtState CurrentStateInternal(Pawn p)
        {
            if (p == null || p.ownership == null) return ThoughtState.Inactive;
            Building_Bed bed = p.ownership.OwnedBed;
            if (bed == null || !bed.Spawned) return ThoughtState.Inactive;
            Room room = bed.GetRoom();
            if (room == null || room.PsychologicallyOutdoors) return ThoughtState.Inactive;
            return Whole(room) ? ThoughtState.ActiveDefault : ThoughtState.Inactive;
        }

        public static bool Whole(Room room)
        {
            var seen = new HashSet<string>();
            foreach (Thing t in room.ContainedAndAdjacentThings)
            {
                if (t.def.defName == PitStars.GreatChartDef) return true;
                if (t.def.defName != PitStars.ChartDef) continue;
                CompPitStarChart c = t.TryGetComp<CompPitStarChart>();
                if (c != null && !c.constellation.NullOrEmpty() && Array.IndexOf(PitStars.Constellations, c.constellation) >= 0) seen.Add(c.constellation);
            }
            return seen.Count >= PitStars.Constellations.Length;
        }
    }
}
