// THE PIT SUSHI BAR (Part 8, the cesspit, round 531).
//
// When the colony's ordinary sushi bar is far enough along (fifty plates served between its bars, or any bar with a
// reputation of 60), a letter says so, and two new buildings appear in the build menu, hidden until then:
//  - the PIT SUSHI BAR (OS_PitSushiBar): the same bar as the ordinary one in every way (Building_SushiBar: a host,
//    diners, reviews), carved of the cesspit's pale stone;
//  - the PIT SUSHI COUNTER (OS_PitSushiCounter): a work table that offers everything the ordinary sushi counter
//    does (its recipes are taken over at the counter's AllRecipes), and will offer the cesspit's own dishes as they
//    are imagined (Bank, next rounds). At first it looks like nothing more than a port of the old counter.
// Both can be built only on the cesspit's beach: on its map, and on dry ground there, never in the crystal water
// (PlaceWorker_CesspitBeach).
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class PitBar : GameComponent
    {
        public const string BarDef = "OS_PitSushiBar", CounterDef = "OS_PitSushiCounter";
        public const int PlatesToOpen = 50;
        public const float ReputationToOpen = 60f;

        public bool unlocked;
        public bool firstPlate;          // the pit bar's first plate has been served (round 1222)
        public int recordDay = -1;       // RECORD NIGHT: the day a new depth record was set (with a pit bar standing)
        public int recordLayer;          // and the layer
        public string recordBy;          // and who set it
        public int recordNights, recordPlates;   // for the inspect pane
        public PitBar(Game g) { }
        public static PitBar Get { get { return Current.Game == null ? null : Current.Game.GetComponent<PitBar>(); } }
        public static bool Unlocked { get { PitBar p = Get; return p != null && p.unlocked; } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref unlocked, "osPitBarUnlocked", false);
            Scribe_Values.Look(ref firstPlate, "osPitBarFirstPlate", false);
            Scribe_Values.Look(ref recordDay, "osPitBarRecordDay", -1);
            Scribe_Values.Look(ref recordLayer, "osPitBarRecordLayer", 0);
            Scribe_Values.Look(ref recordBy, "osPitBarRecordBy");
            Scribe_Values.Look(ref recordNights, "osPitBarRecordNights", 0);
            Scribe_Values.Look(ref recordPlates, "osPitBarRecordPlates", 0);
            Scribe_Values.Look(ref diverPlates, "osPitBarDiverPlates", 0);
            Scribe_Values.Look(ref holderPlates, "osPitBarHolderPlates", 0);
            Scribe_Values.Look(ref depthPlates, "osPitBarDepthPlates", 0);
            Scribe_Values.Look(ref surfaceTick, "osPitBarSurfaceTick", -1);
            Scribe_Values.Look(ref surfaceBy, "osPitBarSurfaceBy");
            Scribe_Values.Look(ref surfacePlates, "osPitBarSurfacePlates", 0);
            Scribe_Values.Look(ref weatherPlates, "osPitBarWeatherPlates", 0);
            Scribe_Values.Look(ref talePlates, "osPitBarTalePlates", 0);
            Scribe_Values.Look(ref coinsIn, "osPitBarCoinsIn", 0);
            Scribe_Values.Look(ref coinsUp, "osPitBarCoinsUp", 0);
            Scribe_Values.Look(ref diverHostPlates, "osPitBarDiverHostPlates", 0);
            Scribe_Collections.Look(ref menuServed, "osPitBarMenuServed", LookMode.Value);
            Scribe_Values.Look(ref menuStep, "osPitBarMenuStep", 0);
            Scribe_Values.Look(ref glassPlates, "osPitBarGlassPlates", 0);
            Scribe_Values.Look(ref ringPlates, "osPitBarRingPlates", 0);
            Scribe_Values.Look(ref wishDef, "osPitBarWishDef");
            Scribe_Values.Look(ref wishBy, "osPitBarWishBy");
            Scribe_Values.Look(ref wishDay, "osPitBarWishDay", -1);
            Scribe_Values.Look(ref wishesGranted, "osPitBarWishesGranted", 0);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && menuServed == null) menuServed = new List<string>();
        }

        public override void GameComponentTick()
        {
            if (unlocked || Find.TickManager.TicksGame % 2500 != 1201) return;
            try { if (Ready()) Unlock(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pit sushi bar's unlocking: " + e, 81223951); }
        }

        // THE FIRST PLATE (round 1222): the first plate ever served at a pit sushi bar sends a letter, and word of it gives
        // that bar a burst of fame (reputation +8, as far as 100). From BarProgress.Served.
        public const float FirstPlateFame = 8f;
        public static void Served(Building_SushiBar bar)
        {
            PitBar p = Get;
            if (p == null || p.firstPlate || bar == null || bar.def.defName != BarDef) return;
            p.firstPlate = true;
            bar.reputation = Mathf.Min(100f, bar.reputation + FirstPlateFame);
            string sign = PitBarSign.Name();
            Find.LetterStack.ReceiveLetter("The first plate at the edge of the sea",
                "The first plate has gone out at the pit sushi bar" + (sign == null ? "" : ", " + sign + ",") + " on the cesspit's beach, with the crystal water at the diner's back and the whirlpool turning slowly behind them.\n\n"
                + "They came to the edge of the sea to eat, and they will say so to everyone they meet. Word of it has done the bar's name a great deal of good.",
                LetterDefOf.PositiveEvent, new LookTargets(bar));
        }

        // THE PRICE OF THE DEEP (cloud bar round, 13 Dec). People pay for the story as much as the plate: every plate at
        // a pit sushi bar (not at a banquet or wedding) costs DepthStep more for each layer the colony has reached past
        // the second, up to DepthMost more (layer 17 and deeper). The bar's inspect pane says so beside its sign
        // (PitBarSign), and the price shows in the ledger like any other. Ordinary bars are not touched.
        public const float DepthStep = 0.03f, DepthMost = 0.45f;
        public static float DepthFactor(Building_SushiBar bar)
        {
            if (bar == null || bar.def.defName != BarDef) return 1f;
            CesspitDive d = CesspitDive.Get;
            int deepest = d == null ? 0 : d.deepest;
            return 1f + Mathf.Clamp(DepthStep * (deepest - 2), 0f, DepthMost);
        }

        // RECORD NIGHT (cloud bar round, 13 Dec). When the colony sets a new depth record while a pit sushi bar stands
        // (PitBarSign.Repainted), the bar keeps a record night for the rest of that day and all the next: everyone who
        // eats there drinks to the divers, and thinks half a star better of the bar ("on the night Okoro reached the
        // Twilight Shelf"); not at banquets. The inspect pane counts the record nights and the plates served on them.
        public const float RecordStars = 0.5f;
        public static bool RecordNightOn
        {
            get { PitBar p = Get; return p != null && p.recordDay >= 0 && GenDate.DaysPassed - p.recordDay <= 1; }
        }
        public static void NewRecord(int layer, string by)
        {
            PitBar p = Get;
            if (p == null) return;
            if (!RecordNightOn) p.recordNights++;
            p.recordDay = GenDate.DaysPassed; p.recordLayer = layer; p.recordBy = by;
        }
        public static float RecordNight(Building_SushiBar bar, float stars, ref string why)
        {
            if (bar == null || bar.def.defName != BarDef || !RecordNightOn) return stars;
            PitBar p = Get;
            p.recordPlates++;
            string where = CesspitLayers.BaseName(p.recordLayer);
            why += ", drinking to " + (p.recordBy.NullOrEmpty() ? "the divers" : p.recordBy) + " on the night they reached " + (where.NullOrEmpty() ? "a new depth" : where);
            return stars + RecordStars;
        }
        public static string RecordLine()
        {
            PitBar p = Get;
            if (p == null || p.recordNights == 0) return null;
            return RecordNightOn ? "Record night: the bar drinks to " + (p.recordBy.NullOrEmpty() ? "the divers" : p.recordBy) + " until the end of tomorrow (" + p.recordPlates + " plates on record nights so far)."
                : "Record nights kept: " + p.recordNights + ", " + p.recordPlates + " plates served on them.";
        }

        // DIVERS IN SIGHT (cloud bar round, 13 Dec). A diner at the pit sushi bar who can see one of the colony's people in
        // the crystal water within DiverSight cells while they eat (going down, coming up, or swimming in the shallows)
        // has watched the thing people come to the edge of the sea to see: a quarter star better ("watched Okoro go into
        // the crystal water"), a half if the diver was out past the shallows, DiverDeep cells or more from dry ground.
        // Not at banquets. The bar counts the plates.
        public const float DiverSight = 16f, DiverStars = 0.25f, DiverDeepStars = 0.5f;
        public const int DiverDeep = 4;
        public int diverPlates;
        public static float DiverSeen(Building_SushiBar bar, Pawn diner, float stars, ref string why)
        {
            if (bar == null || diner == null || bar.def.defName != BarDef || !bar.Spawned || !diner.Spawned || diner.Map != bar.Map) return stars;
            Map map = bar.Map;
            Pawn seen = null; bool deep = false;
            IReadOnlyList<Pawn> all = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn c = all[i];
                if (c == null || c == diner || c.Dead || !c.Position.InHorDistOf(bar.Position, DiverSight) || !CesspitFish.IsCrystal(c.Position, map)) continue;
                if (!GenSight.LineOfSight(diner.Position, c.Position, map, true)) continue;
                bool d = true;
                for (int dx = -DiverDeep + 1; dx < DiverDeep && d; dx++)
                    for (int dz = -DiverDeep + 1; dz < DiverDeep && d; dz++)
                    {
                        IntVec3 q = new IntVec3(c.Position.x + dx, 0, c.Position.z + dz);
                        if (q.InBounds(map) && !CesspitFish.IsCrystal(q, map)) d = false;
                    }
                if (seen == null || (d && !deep)) { seen = c; deep = d; }
            }
            if (seen == null) return stars;
            PitBar p = Get;
            if (p != null) p.diverPlates++;
            why += deep ? ", watching " + seen.LabelShort + " swim out over the deep crystal water" : ", watching " + seen.LabelShort + " in the crystal water";
            return stars + (deep ? DiverDeepStars : DiverStars);
        }

        // THE RECORD HOLDER AT THE BAR (cloud bar round, 13 Dec). Whoever holds the colony's depth record
        // (CesspitDive.deepestBy) is known at the pit bar. A diner who finishes a plate there while one of them is awake
        // within HolderNear cells, in sight, has eaten beside someone who has been deeper than anyone: a quarter star
        // better ("and Okoro, who has been deeper than anyone, was at the bar"). The holder is glad to be known
        // (OS_PitThought_KnownAtTheBar, +3 for half a day). Not at banquets. The bar counts the plates.
        public const float HolderNear = 10f, HolderStars = 0.25f;
        public int holderPlates;
        public static float RecordHolder(Building_SushiBar bar, Pawn diner, float stars, ref string why)
        {
            if (bar == null || diner == null || bar.def.defName != BarDef || !bar.Spawned || !diner.Spawned) return stars;
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.deepestBy.NullOrEmpty() || d.deepest < 2) return stars;
            Map map = bar.Map;
            IReadOnlyList<Pawn> all = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn c = all[i];
                if (c == null || c == diner || c.Dead || c.Downed || !c.Awake() || !c.Position.InHorDistOf(bar.Position, HolderNear)) continue;
                if (!Holds(d.deepestBy, c.LabelShort) || !GenSight.LineOfSight(diner.Position, c.Position, map, true)) continue;
                PitThoughts.Give(c, "OS_PitThought_KnownAtTheBar");
                PitBar p = Get;
                if (p != null) p.holderPlates++;
                why += ", and " + c.LabelShort + ", who has been deeper than anyone, was at the bar";
                return stars + HolderStars;
            }
            return stars;
        }
        // TODAY'S DEPTH (cloud bar round, 13 Dec). While the colony has a layer of the cesspit open, a plate at the pit bar
        // made from one of that layer's own creatures (not its rare visitor, which PitFeast judges) is eaten as news: the
        // diver who brought it up is still down there. A quarter star better ("a dish of the choirmaster angler, from the
        // bone choir they are diving today"). Not at banquets. The bar counts the plates; the inspect pane names the
        // layer while it is open.
        public const float DepthStars = 0.25f;
        public int depthPlates;
        public static PitBiome OpenLayer()
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer == null || d.biome.NullOrEmpty() || !Find.Maps.Contains(d.layer)) return null;
            return PitBiomes.Named(d.biome);
        }
        public static float TodaysDepth(Building_SushiBar bar, ThingDef dish, float stars, ref string why)
        {
            if (bar == null || dish == null || bar.def.defName != BarDef) return stars;
            PitBiome open = OpenLayer();
            ThingDef c = PitFeast.CreatureOf(dish);
            if (open == null || c == null || PitBiomes.IsRare(c.defName)) return stars;
            if (Array.IndexOf(open.day, c.defName) < 0 && Array.IndexOf(open.night, c.defName) < 0) return stars;
            PitBar p = Get;
            if (p != null) p.depthPlates++;
            why += ", a dish of the " + c.label + ", from " + open.name + " they are diving today";
            return stars + DepthStars;
        }

        // UP OUT OF THE WHIRLPOOL (cloud bar round, 13 Dec). When one of the colony's divers comes up out of the whirlpool
        // onto the surface (CesspitDive.SurfaceUp), anyone eating at a pit bar on that map has something to talk about:
        // for an hour, every plate finished there is a quarter star better ("and saw Okoro come up out of the whirlpool"),
        // and if anyone is seated at the time, the diver is cheered ("Bravo!"). Not at banquets. The bar counts the plates.
        public const float SurfaceStars = 0.25f;
        public const int SurfaceHour = 2500;
        public int surfaceTick = -1, surfacePlates;
        public string surfaceBy;
        public Map surfaceMap;          // not saved: an hour is short
        public static void Surfaced(Pawn p, Map map)
        {
            PitBar pb = Get;
            if (pb == null || p == null || map == null || p.Faction != Faction.OfPlayer) return;
            try                                                     // THE DIVER'S TALE: remember where they came up from
            {
                PitBiome from = OpenLayer();
                if (from != null) { pb.tales[p.thingIDNumber] = from.name; pb.taleTick[p.thingIDNumber] = Find.TickManager.TicksGame; pb.taleTold.Remove(p.thingIDNumber); }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] remembering the diver's tale: " + e, 81241026); }
            try { CoinsUp(pb, p); }                                 // A COIN FOR THE WATER
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the diners' coins brought up: " + e, 81241030); }
            ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(BarDef);
            if (bd == null) return;
            bool seated = false, any = false;
            foreach (Thing t in map.listerThings.ThingsOfDef(bd))
            {
                Building_SushiBar sb = t as Building_SushiBar;
                if (sb == null) continue;
                any = true;
                foreach (Pawn g in map.mapPawns.AllPawnsSpawned)
                {
                    JobDriver_DineAtBar dr = g.jobs == null ? null : g.jobs.curDriver as JobDriver_DineAtBar;
                    if (dr != null && dr.Bar == sb) { seated = true; break; }
                }
                if (seated) break;
            }
            if (!any) return;
            pb.surfaceTick = Find.TickManager.TicksGame;
            pb.surfaceBy = p.LabelShort;
            pb.surfaceMap = map;
            if (seated && p.Spawned) MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 0.7f), p.Map, "Bravo!", new Color(1f, 0.9f, 0.6f), 4f);
        }
        public static float SurfaceSeen(Building_SushiBar bar, float stars, ref string why)
        {
            PitBar pb = Get;
            if (pb == null || bar == null || bar.def.defName != BarDef || pb.surfaceTick < 0 || pb.surfaceBy.NullOrEmpty()) return stars;
            if (Find.TickManager.TicksGame - pb.surfaceTick > SurfaceHour || (pb.surfaceMap != null && pb.surfaceMap != bar.Map)) return stars;
            pb.surfacePlates++;
            why += ", and saw " + pb.surfaceBy + " come up out of the whirlpool";
            return stars + SurfaceStars;
        }

        // WEATHER ON THE WATER (cloud bar round, 13 Dec). The pit bar faces the crystal water, and the weather over it is part
        // of the meal. In fog, a quarter star ("with the fog lying on the crystal water"); in rain or snow, for a diner whose
        // seat is under a roof, a quarter star ("watching the rain come down on the crystal water from under the roof", or
        // the snow); in rain without a roof, nothing. Only with crystal water within 12 cells of the bar. Not at banquets.
        public const float WeatherStars = 0.25f;
        public int weatherPlates;
        public static float WeatherSeen(Building_SushiBar bar, Pawn diner, float stars, ref string why)
        {
            if (bar == null || diner == null || bar.def.defName != BarDef || !bar.Spawned || !diner.Spawned || diner.Map != bar.Map) return stars;
            Map map = bar.Map;
            WeatherDef w = map.weatherManager.curWeather;
            if (w == null || w.defName.NullOrEmpty()) return stars;
            string n = w.defName;
            bool fog = n.Contains("Fog"), snow = n.Contains("Snow"), rain = !snow && (n.Contains("Rain") || n.Contains("Storm"));
            if (!fog && !snow && !rain) return stars;
            if ((rain || snow) && !map.roofGrid.Roofed(diner.Position)) return stars;
            bool water = false;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(bar.Position, 12f, true))
                if (c.InBounds(map) && CesspitFish.IsCrystal(c, map)) { water = true; break; }
            if (!water) return stars;
            PitBar p = Get;
            if (p != null) p.weatherPlates++;
            why += fog ? ", with the fog lying on the crystal water" : snow ? ", watching the snow come down on the crystal water from under the roof" : ", watching the rain come down on the crystal water from under the roof";
            return stars + WeatherStars;
        }

        // THE DIVER'S TALE (cloud bar round, 13 Dec). A diver who has come up out of the whirlpool has a story, and for six
        // hours after, if they are standing within TaleReach cells of a pit bar when a diner finishes a plate there, they
        // tell it: the diner thinks a quarter star better ("and heard Okoro tell of the Drowned Sky"), and the diver, once
        // for each dive, gets TaleSocial Social experience and the mood "told the tale of the deep" (OS_ToldTheTale, +3 for
        // a day). Three tellings and they are talked out until the next dive. Not at banquets. The bar counts the plates.
        // Who came up from where is not saved: six hours is short.
        public const float TaleStars = 0.25f, TaleReach = 6f, TaleSocial = 60f;
        public const int TaleHours = 6 * 2500, TaleTellings = 3;
        public int talePlates;
        public Dictionary<int, string> tales = new Dictionary<int, string>();
        public Dictionary<int, int> taleTick = new Dictionary<int, int>();
        public Dictionary<int, int> taleTold = new Dictionary<int, int>();
        public static float DiverTale(Building_SushiBar bar, Pawn diner, float stars, ref string why)
        {
            PitBar pb = Get;
            if (pb == null || bar == null || diner == null || bar.def.defName != BarDef || !bar.Spawned || pb.tales.Count == 0) return stars;
            int now = Find.TickManager.TicksGame;
            Pawn teller = null;
            string layerName = null;
            float best = TaleReach + 1f;
            foreach (Pawn c in bar.Map.mapPawns.FreeColonistsSpawned)
            {
                string ln;
                int at, told;
                if (c == diner || c.Downed || !pb.tales.TryGetValue(c.thingIDNumber, out ln) || !pb.taleTick.TryGetValue(c.thingIDNumber, out at)) continue;
                if (now - at > TaleHours) continue;
                if (pb.taleTold.TryGetValue(c.thingIDNumber, out told) && told >= TaleTellings) continue;
                float dist = c.Position.DistanceTo(bar.Position);
                if (dist > TaleReach || dist >= best) continue;
                best = dist; teller = c; layerName = ln;
            }
            if (teller == null) return stars;
            int n;
            pb.taleTold.TryGetValue(teller.thingIDNumber, out n);
            pb.taleTold[teller.thingIDNumber] = n + 1;
            if (n == 0)
            {
                if (teller.skills != null) teller.skills.Learn(SkillDefOf.Social, TaleSocial, true);
                ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_ToldTheTale");
                if (t != null && teller.needs != null && teller.needs.mood != null) teller.needs.mood.thoughts.memories.TryGainMemory(t);
                MoteMaker.ThrowText(teller.DrawPos + new Vector3(0f, 0f, 0.6f), teller.Map, "\"...and down there...\"", new Color(0.8f, 0.9f, 1f), 4f);
            }
            pb.talePlates++;
            why += ", and heard " + teller.LabelShort + " tell of " + layerName;
            return stars + TaleStars;
        }

        // A COIN FOR THE WATER (cloud bar round, 13 Dec). A diner at a pit bar who liked the plate (CoinStars or better) may
        // throw a coin into the crystal water on the way out, for luck, the way people do at any water worth looking at:
        // one in CoinOdds, and only with crystal water within 12 cells. The coins go down to the wishing floor with all
        // the others, but the divers pass them on the way: the next of the colony's divers up out of the whirlpool brings
        // up what has been thrown since the last one, CoinSilver silver each, CoinsMost at most (the rest are lost). Not at
        // banquets. Counted in the inspect pane.
        public const float CoinStars = 4f;
        public const int CoinOdds = 3, CoinSilver = 3, CoinsMost = 30;
        public int coinsIn, coinsUp;
        public static void CoinThrown(Building_SushiBar bar, Pawn diner, float stars)
        {
            PitBar pb = Get;
            if (pb == null || bar == null || diner == null || bar.def.defName != BarDef || !bar.Spawned || stars < CoinStars) return;
            if (diner.Faction == Faction.OfPlayer || Rand.Range(0, CoinOdds) != 0) return;
            Map map = bar.Map;
            bool water = false;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(bar.Position, 12f, true))
                if (c.InBounds(map) && CesspitFish.IsCrystal(c, map)) { water = true; break; }
            if (!water) return;
            pb.coinsIn = Mathf.Min(CoinsMost, pb.coinsIn + 1);
            if (diner.Spawned) MoteMaker.ThrowText(diner.DrawPos + new Vector3(0f, 0f, 0.5f), map, "a coin for the water", new Color(0.95f, 0.9f, 0.7f), 3.5f);
        }
        static void CoinsUp(PitBar pb, Pawn p)
        {
            if (pb.coinsIn <= 0 || !p.Spawned) return;
            int n = pb.coinsIn;
            pb.coinsIn = 0;
            pb.coinsUp += n;
            Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
            silver.stackCount = n * CoinSilver;
            GenPlace.TryPlaceThing(silver, p.Position, p.Map, ThingPlaceMode.Near);
            Messages.Message(p.LabelShort + " came up out of the whirlpool with a fistful of coins the pit bar's diners have thrown in for luck since the last diver: " + n * CoinSilver + " silver. Someone's luck, anyway.", new LookTargets(silver), MessageTypeDefOf.PositiveEvent, false);
        }

        // A DIVER BEHIND THE COUNTER (cloud bar round, 13 Dec). A pit bar whose host has earned the name of pit diver (the
        // hediff OS_PitDiverTitle, layer 5 or deeper) is served by someone who has been down there: diners think a quarter
        // star better ("served by Okoro, who has been down past the fifth layer"), and the host, asked about it every plate,
        // gains a little Social. Not if the host is the depth record holder (they have RECORD HOLDER AT THE BAR already).
        // Not at banquets. The bar counts the plates.
        public const float DiverHostStars = 0.25f, DiverHostSocial = 15f;
        public int diverHostPlates;
        public static float DiverHost(Building_SushiBar bar, float stars, ref string why)
        {
            if (bar == null || bar.def.defName != BarDef || bar.host == null || bar.host.Dead || bar.host.health == null) return stars;
            Pawn h = bar.host;
            HediffDef title = DefDatabase<HediffDef>.GetNamedSilentFail(PitDiverTitle.Def);
            if (title == null || !h.health.hediffSet.HasHediff(title)) return stars;
            CesspitDive d = CesspitDive.Get;
            if (d != null && !d.deepestBy.NullOrEmpty() && Holds(d.deepestBy, h.LabelShort)) return stars;
            if (!h.Spawned || h.Map != bar.Map || !h.Position.InHorDistOf(bar.Position, 8f)) return stars;
            PitBar p = Get;
            if (p != null) p.diverHostPlates++;
            if (h.skills != null) h.skills.Learn(SkillDefOf.Social, DiverHostSocial, true);
            why += ", served by " + h.LabelShort + ", who has been down past the " + PitDiverTitle.Depth + "th layer";
            return stars + DiverHostStars;
        }

        // THE DEEP'S MENU (cloud bar round, 13 Dec). The pit bar keeps a list, chalked up behind the counter, of every kind of
        // cesspit creature it has served a dish of (PitFeast.CreatureOf), at any pit bar, banquets included. At 10, 25, 50
        // and 100 kinds a letter says so and every pit bar's name rises by MenuFame. The inspect pane counts the list and
        // names the next mark.
        public static readonly int[] MenuMarks = { 10, 25, 50, 100 };
        public const float MenuFame = 3f;
        public List<string> menuServed = new List<string>();
        public int menuStep;
        public static void MenuServed(Building_SushiBar bar, ThingDef dish)
        {
            PitBar pb = Get;
            if (pb == null || bar == null || dish == null || bar.def.defName != BarDef) return;
            ThingDef c = PitFeast.CreatureOf(dish);
            if (c == null) return;
            if (pb.menuServed == null) pb.menuServed = new List<string>();
            if (pb.menuServed.Contains(c.defName)) return;
            pb.menuServed.Add(c.defName);
            try { WishGranted(pb, bar, c); }        // A WISH ON THE BOARD
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a wish granted at the pit bar: " + e, 81241061); }
            if (pb.menuStep >= MenuMarks.Length || pb.menuServed.Count < MenuMarks[pb.menuStep]) return;
            int mark = MenuMarks[pb.menuStep];
            pb.menuStep++;
            ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(BarDef);
            if (bd != null)
                foreach (Map m in Find.Maps)
                    foreach (Thing t in m.listerThings.ThingsOfDef(bd))
                    {
                        Building_SushiBar b = t as Building_SushiBar;
                        if (b != null) b.reputation = Mathf.Min(100f, b.reputation + MenuFame);
                    }
            Find.LetterStack.ReceiveLetter("The deep's menu: " + mark,
                "With the " + c.label + " the board behind the counter at the pit bar has " + mark + " creatures of the cesspit chalked on it, each served at least once" + (mark >= 50 ? ": more than most people up top knew were down there." : ".") + "\n\n"
                + "People come to read the board as much as to eat from it. The pit bar's name rises by " + MenuFame.ToString("0") + (pb.menuStep < MenuMarks.Length ? ". The next mark is " + MenuMarks[pb.menuStep] + "." : ". That is the last mark on the board."),
                LetterDefOf.PositiveEvent, new LookTargets(bar));
        }
        public static string MenuLine()
        {
            PitBar pb = Get;
            int n = pb == null || pb.menuServed == null ? 0 : pb.menuServed.Count;
            if (n == 0) return null;
            return "The deep's menu: " + n + " kinds of cesspit creature served" + (pb.menuStep < MenuMarks.Length ? " (next mark " + MenuMarks[pb.menuStep] + ")" : "") + ".";
        }

        // SERVED ON PIT GLASS (cloud bar round, 13 Dec). Pit glass never quite warms up. A raw dish served at a pit bar with
        // pit glass in its reach is laid on a slab of it and stays cold to the last bite: a quarter star better. Every
        // GlassPerShard plates on glass a slab chips and one shard of the stock is used. The inspect pane counts them.
        public const float GlassStars = 0.25f;
        public const int GlassPerShard = 8;
        public int glassPlates;
        public static float OnGlass(Building_SushiBar bar, ThingDef dish, float stars, ref string why)
        {
            if (bar == null || dish == null || bar.def.defName != BarDef || Diners.StyleOf(dish) != Diners.Raw) return stars;
            Thing glass = bar.InReach("OS_PitGlass");
            if (glass == null) return stars;
            PitBar pb = Get;
            if (pb != null)
            {
                pb.glassPlates++;
                if (pb.glassPlates % GlassPerShard == 0)
                {
                    if (glass.stackCount > 1) glass.SplitOff(1).Destroy(); else glass.Destroy();
                    if (bar.Spawned) MoteMaker.ThrowText(bar.DrawPos, bar.Map, "A glass slab chipped", new Color(0.8f, 0.95f, 1f), 3.5f);
                }
            }
            why += ", laid on a slab of pit glass that kept it cold to the last bite";
            return stars + GlassStars;
        }

        // A RING FOR THE NAPKIN (cloud bar round, 13 Dec). A kraken's sucker ring in a pit bar's reach is the napkin ring
        // for its wealthiest guests: a wealthy diner or a magnate there has their napkin brought through it, toothed side
        // in, and thinks a quarter star better of the place for the story. The ring is kept, not used. The inspect pane
        // counts them.
        public const float RingStars = 0.25f;
        public int ringPlates;
        public static float NapkinRing(Building_SushiBar bar, Pawn diner, float stars, ref string why)
        {
            if (bar == null || diner == null || bar.def.defName != BarDef || Diners.Purse(diner) < Diners.Wealthy) return stars;
            if (bar.InReach(PitKrakenArms.Ring) == null) return stars;
            PitBar pb = Get;
            if (pb != null) pb.ringPlates++;
            why += ", the napkin brought through a kraken's sucker ring, teeth and all";
            return stars + RingStars;
        }

        // A WISH ON THE BOARD (cloud bar round, 13 Dec). Under the deep's menu there is room for one wish. A visitor who
        // rates a plate at a pit bar four stars or more, while no wish is up, one time in WishOdds chalks one there: a
        // creature of the cesspit that lives in a place the colony has been (CesspitDive.seen, by day or night; never a
        // place's rare visitor) and that the deep's menu has not yet had. The wish stays up WishDays days. If a pit bar
        // serves a dish of it before then, the wish is granted: the silver the wisher left against the day is paid out
        // at that bar (WishSilver), its name rises by WishFame, and a message names them. Otherwise it is wiped off and
        // the next good plate may bring another. Not at banquets. The inspect pane shows the wish and the wishes granted.
        public const int WishOdds = 4, WishDays = 20, WishSilver = 40;
        public const float WishStars = 4f, WishFame = 2f;
        public string wishDef, wishBy;
        public int wishDay = -1, wishesGranted;
        public static void Wish(Building_SushiBar bar, Pawn diner, float stars)
        {
            PitBar pb = Get;
            if (pb == null || bar == null || diner == null || bar.def.defName != BarDef || stars < WishStars) return;
            if (diner.Faction == Faction.OfPlayer || WishUp(pb) || Rand.Range(0, WishOdds) != 0) return;
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.seen == null) return;
            var pool = new List<ThingDef>();
            for (int i = 0; i < d.seen.Count; i++)
            {
                PitBiome b = PitBiomes.Named(d.seen[i]);
                if (b == null) continue;
                for (int k = 0; k < 2; k++)
                {
                    string[] r = k == 0 ? b.day : b.night;
                    for (int j = 0; j < r.Length; j++)
                    {
                        if (PitBiomes.IsRare(r[j]) || (pb.menuServed != null && pb.menuServed.Contains(r[j]))) continue;
                        ThingDef t = DefDatabase<ThingDef>.GetNamedSilentFail(r[j]);
                        if (t != null && !pool.Contains(t)) pool.Add(t);
                    }
                }
            }
            if (pool.Count == 0) return;
            ThingDef w = pool.RandomElement();
            pb.wishDef = w.defName;
            pb.wishBy = diner.LabelShort;
            pb.wishDay = GenDate.DaysPassed;
            PitBiome home = PitBiomes.HomeOf(w.defName);
            if (diner.Spawned) MoteMaker.ThrowText(diner.DrawPos + new Vector3(0f, 0f, 0.5f), diner.Map, "a wish on the board", new Color(0.95f, 0.9f, 0.7f), 3.5f);
            Messages.Message(diner.LabelShort + " has chalked a wish on the board at the pit bar: a dish of the " + w.label + (home != null ? ", which lives " + PitBiomes.WhereWords(home, w.defName) : "") + ". They have left " + WishSilver + " silver against the day, if it is served within " + WishDays + " days.", new LookTargets(bar), MessageTypeDefOf.NeutralEvent, false);
        }
        static bool WishUp(PitBar pb)
        {
            if (pb.wishDef.NullOrEmpty()) return false;
            if (GenDate.DaysPassed - pb.wishDay <= WishDays) return true;
            pb.wishDef = null; pb.wishBy = null; pb.wishDay = -1;      // wiped off
            return false;
        }
        static void WishGranted(PitBar pb, Building_SushiBar bar, ThingDef c)
        {
            if (!WishUp(pb) || pb.wishDef != c.defName || !bar.Spawned) return;
            string by = pb.wishBy;
            pb.wishDef = null; pb.wishBy = null; pb.wishDay = -1;
            pb.wishesGranted++;
            bar.reputation = Mathf.Min(100f, bar.reputation + WishFame);
            Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
            silver.stackCount = WishSilver;
            GenPlace.TryPlaceThing(silver, bar.Position, bar.Map, ThingPlaceMode.Near);
            Messages.Message("A wish granted at the pit bar: a dish of the " + c.label + ", as " + (by.NullOrEmpty() ? "a diner" : by) + " wished on the board. The " + WishSilver + " silver they left against the day is paid out, and the bar's name rises by " + WishFame.ToString("0") + ".", new LookTargets(silver), MessageTypeDefOf.PositiveEvent, false);
        }
        public static string WishLine()
        {
            PitBar pb = Get;
            if (pb == null) return null;
            string line = null;
            if (WishUp(pb))
            {
                ThingDef w = DefDatabase<ThingDef>.GetNamedSilentFail(pb.wishDef);
                if (w != null) line = "A wish on the board: a dish of the " + w.label + (pb.wishBy.NullOrEmpty() ? "" : ", from " + pb.wishBy) + ", " + Mathf.Max(1, WishDays - (GenDate.DaysPassed - pb.wishDay)) + " days left (" + WishSilver + " silver).";
            }
            if (pb.wishesGranted > 0) line = (line == null ? "" : line + "\n") + "Wishes on the board granted: " + pb.wishesGranted + ".";
            return line;
        }

        // POSTCARDS FROM BELOW (cloud bar round, 13 Dec). Every place in the cesspit the colony has found (CesspitDive.seen)
        // has a postcard of it pinned up behind the counter of every pit bar: each one is worth PostcardBeauty to the bar
        // (StatPart_FameScroll), up to PostcardsMost. When a new place is found while a pit bar stands, a message says its
        // postcard has gone up. The inspect pane counts them and names the newest.
        public const float PostcardBeauty = 1f;
        public const int PostcardsMost = 24;
        public static int Postcards()
        {
            CesspitDive d = CesspitDive.Get;
            return d == null || d.seen == null ? 0 : d.seen.Count;
        }
        public static float PostcardsBeauty(Building_SushiBar bar)
        {
            if (bar == null || bar.def.defName != BarDef) return 0f;
            return PostcardBeauty * Mathf.Min(PostcardsMost, Postcards());
        }
        public static void Postcard(PitBiome b)
        {
            if (b == null || !Unlocked) return;
            ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(BarDef);
            if (bd == null) return;
            Thing at = null;
            foreach (Map m in Find.Maps)
            {
                List<Thing> bars = m.listerThings.ThingsOfDef(bd);
                if (bars.Count > 0) { at = bars[0]; break; }
            }
            if (at == null) return;
            int n = Postcards();
            Messages.Message("A postcard of " + b.name + " has been pinned up behind the counter of the pit sushi bar: " + n + (n == 1 ? " place" : " places") + " of the cesspit on the wall now" + (n > PostcardsMost ? " (the wall is full; they overlap)." : "."), new LookTargets(at), MessageTypeDefOf.PositiveEvent, false);
        }
        public static string PostcardLine()
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.seen == null || d.seen.Count == 0) return null;
            PitBiome last = PitBiomes.Named(d.seen[d.seen.Count - 1]);
            int n = d.seen.Count;
            return "Postcards from below behind the counter: " + n + (n == 1 ? " place" : " places") + " of the cesspit (+" + (PostcardBeauty * Mathf.Min(PostcardsMost, n)).ToString("0") + " beauty)" + (last == null ? "" : ", the newest of " + last.name) + ".";
        }

        // is name one of the names in "A", "A and B" or "A, B and C"?
        static bool Holds(string by, string name)
        {
            if (name.NullOrEmpty()) return false;
            string[] parts = by.Replace(" and ", ", ").Split(',');
            for (int i = 0; i < parts.Length; i++) if (parts[i].Trim() == name) return true;
            return false;
        }

        // How far along the ordinary bar is: a line for the catch board or a tooltip.
        public static string Progress()
        {
            BarWorld w = BarWorld.Get;
            int plates = w == null ? 0 : w.plates;
            return "Pit sushi bar: " + Mathf.Min(plates, PlatesToOpen) + " of " + PlatesToOpen + " plates served (or a bar with a reputation of " + ReputationToOpen.ToString("0") + "; best now " + BestReputation().ToString("0") + ").";
        }

        static float BestReputation()
        {
            float best = 0f;
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
                foreach (Building b in maps[i].listerBuildings.allBuildingsColonist)
                {
                    Building_SushiBar bar = b as Building_SushiBar;
                    if (bar != null && bar.reputation > best) best = bar.reputation;
                }
            return best;
        }

        static bool Ready()
        {
            BarWorld w = BarWorld.Get;
            if (w != null && w.plates >= PlatesToOpen) return true;
            return BestReputation() >= ReputationToOpen;
        }

        public void Unlock()
        {
            if (unlocked) return;
            unlocked = true;
            bool found = CesspitWorld.Get != null && CesspitWorld.Get.Site() != null;
            Find.LetterStack.ReceiveLetter("A bar for the cesspit",
                "The colony's sushi bar has made a name. Word has come back with it, from divers and from people who eat a great deal of fish: there is a place in the sea where the fish are like no others, and a bar on its beach could serve what nobody else can.\n\n"
                + "The PIT SUSHI BAR and the PIT SUSHI COUNTER can now be built, but only on the cesspit's beach: the little patches of sand at the edges of its crystal water"
                + (found ? "." : ", once the colony has found it.")
                + "\n\nAt first the pit counter makes nothing the old counter does not. The cesspit's fish are strange, and it will take someone with imagination to see what they could become.",
                LetterDefOf.PositiveEvent);
        }
    }

    // Only on the cesspit's map, and only on its dry ground.
    public class PlaceWorker_CesspitBeach : PlaceWorker
    {
        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            if (!Cesspit.IsSurface(map)) return new AcceptanceReport("Only on the cesspit's beach.");
            IntVec2 size = checkingDef is ThingDef ? ((ThingDef)checkingDef).size : IntVec2.One;
            foreach (IntVec3 c in GenAdj.OccupiedRect(loc, rot, size))
            {
                if (!c.InBounds(map)) return false;
                TerrainDef t = c.GetTerrain(map);
                if (t == null || t.IsWater || CesspitFish.IsCrystal(c, map)) return new AcceptanceReport("Only on the beach's sand, not in the crystal water.");
            }
            return true;
        }
    }

    public static class PitBarPatches
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            MethodInfo vis = AccessTools.PropertyGetter(typeof(Designator_Build), "Visible");
            if (vis != null) h.Patch(vis, null, new HarmonyMethod(typeof(PitBarPatches), "Visible_Post"));
            MethodInfo rec = AccessTools.PropertyGetter(typeof(ThingDef), "AllRecipes");
            if (rec != null) h.Patch(rec, null, new HarmonyMethod(typeof(PitBarPatches), "AllRecipes_Post"));
            else notes.Add("the pit sushi counter: the recipe list was not found, so it makes nothing");
        }

        static void Visible_Post(Designator_Build __instance, ref bool __result)
        {
            if (!__result) return;
            try
            {
                BuildableDef d = __instance.PlacingDef;
                if (d != null && (d.defName == PitBar.BarDef || d.defName == PitBar.CounterDef || d.defName == "OS_PitHotSpring" || d.defName == PitStage.FootlightDef || d.defName == PitClock.HourglassDef || d.defName == PitClock.MusicBoxDef || d.defName == PitStars.LampDef || d.defName == PitPost.BoxDef || d.defName == PitFair.OrganDef || d.defName == PitFair.FlossMachineDef || d.defName == PitLighthouse.HomeLampDef || d.defName == PitCatchBoard.Def) && !PitBar.Unlocked) __result = false;
            }
            catch { }
        }

        // The pit counter offers all the old counter's recipes, and its own.
        static List<RecipeDef> merged;
        static int mergedFrom = -1;
        static void AllRecipes_Post(ThingDef __instance, ref List<RecipeDef> __result)
        {
            if (__instance == null || __instance.defName != PitBar.CounterDef) return;
            try
            {
                ThingDef old = DefDatabase<ThingDef>.GetNamedSilentFail(VEIntegration.Counter);
                if (old == null) return;
                List<RecipeDef> theirs = old.AllRecipes;
                int key = theirs.Count * 1000 + (__result == null ? 0 : __result.Count);
                if (merged == null || mergedFrom != key)
                {
                    merged = new List<RecipeDef>(theirs);
                    if (__result != null) foreach (RecipeDef r in __result) if (!merged.Contains(r)) merged.Add(r);
                    mergedFrom = key;
                }
                __result = merged;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pit sushi counter's recipes: " + e, 81223952); }
        }
    }
}
