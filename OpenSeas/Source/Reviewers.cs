// REVIEWERS (ReviewerWorld, Reviewers). Seven people who write about places to eat live out in the world, each
// for their own paper and with their own idea of a good plate. Once there is a sushi bar, now and then one of them
// writes ahead that they are coming to it, and which dish they will ask for. A day or two later they walk in, are
// seated before anybody (they take the critic's place: BarWorld.critic), are judged harder than anybody and by
// what matters to them, and their review counts many times over (Critic.WeightOf). One who is never seated writes
// about that instead. When one is gone (dead, taken, joined the colony, their people wiped out) another takes up
// their pen for the same paper. The roster is in the ledger; who is coming is in the booking book. C# 5.
//
// THE DROWNED REVIEWER (preset DrownedPreset; Drowned; in PickBar, CanArrive, Visiting, Verdict; stormSpared, in
// WorldComponentTick; SushiBar.cs pays them nothing). The eighth pen writes for no paper: "the tide's own ledger".
// They are drawn like the rest, but they only come to a bar on a map by the sea, only arrive after dark (19h to
// 5h), leave puddles of sea water where they stand, and never pay ("paid in nothing but sea water"). A night of
// five stars from them and the sea owes the colony a favour: the next rain or storm to start on a home map is
// turned aside at once (a letter says so).
//
// A RARE ONE (round 596, PitFeast.RareAsk): when the bar's map has the meat of a cesspit rare in store, half the
// time a reviewer asks for its sea specialty instead, and the booking letter says they have heard of it.
//
// THE IMPRESARIO (round 613, preset ImpresarioPreset; in Judge). A ninth pen, for "The Limelight", a paper about
// shows. They ask for whatever the house is known for, and they judge the plate as a performance: a dish cracked open
// at the table (the salt-baked pit catch, PitSalt) brings the house down; a live cut, music, and a creature from the
// cesspit (better yet a rare one) and, from round 614, a plate that glows in its creature's own light (PitGlow) all count; a plate on which nothing happens is the worst thing they can say. Older
// saves get them from Fill, like any missing pen. A lantern supper (PitGlow.Supper, round 615) is half a star more to them; the light-eater's dish, which nobody can see, a whole star (round 616).
// THE ENCORE (round 620, in Verdict). Four and a half stars or more from the impresario and The Limelight books the
// bar for a second night: the dish they ate is talked about in town (the bar's own word of mouth: talkDef, talkBig),
// a larger party of their readers comes within a few hours wanting it, and the letter says so.
// CURTAIN CALLS (round 622, CurtainCall, from the sushi bar's review). For a day after an encore is booked, any diner
// at that bar served a show (a salt crust cracked, a live cut, a glowing plate, the light-eater's dark one) applauds:
// a quarter star more, and the bar's host takes a bow (+3, at most once an hour). Kept in ReviewerWorld (encoreBar,
// encoreUntil).
// A COLUMN ABOUT THE CESSPIT (Column, from Judge to Verdict by columnCreature). A reviewer who wrote ahead for a rare
// one of the cesspit, was served it and gave four stars or more prints a second piece about the hole on the beach it
// came out of; one or two readers come to the pit bar as diver-tourists (PitPilgrims.Column). Not for the drowned one.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using LudeonTK;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace OpenSeas
{
    public class Reviewer : IExposable
    {
        public Pawn pawn;
        public int preset;
        public ThingDef wants;              // what they wrote ahead for
        public int state;                   // 0 at home, 1 coming, 2 at the bar's map
        public int due, arrived, nextVisit, visits, barId = -1;
        public float lastStars = -1f, repBefore;
        public string lastBar;

        public void ExposeData()
        {
            Scribe_References.Look(ref pawn, "pawn");
            Scribe_Values.Look(ref preset, "preset");
            Scribe_Defs.Look(ref wants, "wants");
            Scribe_Values.Look(ref state, "state");
            Scribe_Values.Look(ref due, "due");
            Scribe_Values.Look(ref arrived, "arrived");
            Scribe_Values.Look(ref nextVisit, "nextVisit");
            Scribe_Values.Look(ref visits, "visits");
            Scribe_Values.Look(ref barId, "barId", -1);
            Scribe_Values.Look(ref lastStars, "lastStars", -1f);
            Scribe_Values.Look(ref repBefore, "repBefore");
            Scribe_Values.Look(ref lastBar, "lastBar");
        }
    }

    public class ReviewerWorld : WorldComponent
    {
        public List<Reviewer> list = new List<Reviewer>();
        public int nextAny;
        public bool stormSpared;            // THE DROWNED REVIEWER: the next storm is turned aside
        public int encoreBar = -1, encoreUntil;     // THE ENCORE's curtain calls (round 622)
        public int lastBow;
        public int encoreCalls;                     // A STANDING OVATION: curtain calls in this encore (round 1311)

        public ReviewerWorld(World world) : base(world) { }

        public static ReviewerWorld Get { get { return Find.World == null ? null : Find.World.GetComponent<ReviewerWorld>(); } }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref list, "reviewers", LookMode.Deep);
            Scribe_Values.Look(ref nextAny, "nextAny");
            Scribe_Values.Look(ref stormSpared, "stormSpared");
            Scribe_Values.Look(ref encoreBar, "encoreBar", -1);
            Scribe_Values.Look(ref encoreUntil, "encoreUntil");
            Scribe_Values.Look(ref encoreCalls, "encoreCalls");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (list == null) list = new List<Reviewer>();
                list.RemoveAll(r => r == null);
            }
        }

        public override void WorldComponentTick()
        {
            if (Find.TickManager.TicksGame % 2500 != 77) return;
            try { Reviewers.Hourly(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the reviewers: " + e, 81223746); }
            try { if (stormSpared) Reviewers.TurnStorm(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned reviewer's favour: " + e, 81223809); }
        }
    }

    public static class Reviewers
    {
        const int Day = 60000;
        public const int Special = -1, BestSeller = -2;

        public class Preset
        {
            public string title, paper, about;
            public int asks, minRep, weight;
            public float harsh;
            public string[] bad, mid, good;
        }

        public static readonly Preset[] Presets =
        {
            new Preset { title = "the court gourmand", paper = "The Gilded Table", asks = Diners.Grand, minRep = 40, weight = 10, harsh = 0.5f,
                about = "They write for noble tables. Nothing below excellent will do, and they notice a room that is not fit to eat in.",
                bad = new[] { "I was served this. I record it so that nobody else need be.", "A plate for a stable, in a room to match.", "I have dined with three emperors. None of them would have finished it." },
                mid = new[] { "Competent. The court does not travel for competent.", "It would pass in a provincial house, which this is.", "The fish was honest. The room was not." },
                good = new[] { "I would bring the court here. I may yet.", "A plate I shall describe at table for a season.", "Here, at the edge of nowhere, a kitchen that understands what a plate is for." } },
            new Preset { title = "the old salt", paper = "The Tidewatch Almanac", asks = Diners.Raw, minRep = 0, weight = 6, harsh = 0.5f,
                about = "Forty years on the boats. They want their fish raw and from a good catch, and they know a tired fish at a glance.",
                bad = new[] { "That fish died of old age.", "I've cut better bait.", "Cooked the sea right out of it." },
                mid = new[] { "Fair fish. Fair cut. I've had worse on deck.", "It'll do on a cold night.", "The knife's all right. The fish was so-so." },
                good = new[] { "That fish was swimming this morning, and it was a good one.", "I'd sail a week for that cut.", "They know fish. Mark it on your charts." } },
            new Preset { title = "the fireside storyteller", paper = "the fireside tales", asks = Diners.Stew, minRep = 10, weight = 6, harsh = 0.25f,
                about = "They carry the news from camp to camp as stories. They want a stew, music while they eat, and a room neither too hot nor too cold.",
                bad = new[] { "A cold place with no song in it. I will tell of it, but not kindly.", "The pot was thin and so was the welcome.", "No story will come of this evening." },
                mid = new[] { "A warm bowl. The story will be a short one.", "They fed me, and I have told of worse.", "Something to tell of, if the night is long." },
                good = new[] { "A stew and a song: the story will go round every fire this winter.", "I will be telling this one to my grandchildren's grandchildren.", "There was music, there was broth, there was a story." } },
            new Preset { title = "the glitterworld nutritionist", paper = "Metabolic Review", asks = Special, minRep = 25, weight = 8, harsh = 0.5f,
                about = "They test what they eat. They want a sea specialty of a creature caught nearby, the finer the specimen the better, and they will not eat in a dirty room.",
                bad = new[] { "Contaminated surfaces and a substandard specimen. Not recommended.", "The protein was of poor provenance. The room was worse.", "I have filed this under hazards." },
                mid = new[] { "Adequate macronutrients, unremarkable sourcing.", "Clean enough, fresh enough, ordinary enough.", "A defensible meal. Nothing more." },
                good = new[] { "Exceptional specimen, impeccable preparation. Recommended without reservation.", "The best-sourced plate I have assayed off-world.", "Peak protein. I took notes, then I took seconds." } },
            new Preset { title = "the caravan guide", paper = "The Long Road Guide", asks = Diners.Fried, minRep = 0, weight = 5, harsh = 0.25f,
                about = "Travellers buy their guide to know where to stop. They want something fried, served quickly, at a price a caravan can pay.",
                bad = new[] { "Slow and dear. Ride on.", "By the time it came I could have made camp and cooked my own.", "Charges like a city, serves like a swamp." },
                mid = new[] { "Worth a stop if you are passing.", "Hot, filling, fair. A road meal.", "Nobody will thank you for the detour, nobody will curse you either." },
                good = new[] { "Stop here. I mean it: turn the wagons round.", "Fast, cheap and good. Mark it on every route.", "Best stop between here and anywhere." } },
            new Preset { title = "the tea master", paper = "Notes from the Quiet House", asks = Diners.Grilled, minRep = 20, weight = 7, harsh = 0.5f,
                about = "They judge the whole of a visit, not only the plate. They want something grilled, a clean and handsome room, and a host already waiting when they arrive.",
                bad = new[] { "Dust on the counter, and nobody to greet me. The fish could not save it.", "A house that does not prepare for its guests does not deserve them.", "I left with the taste of the room in my mouth." },
                mid = new[] { "A careful plate in a careless house.", "Some of it was right. Not all of it.", "I was fed. I was not received." },
                good = new[] { "Everything was ready before I knew I wanted it.", "A clean room, a quiet host, a grilled fish. Nothing else is needed.", "I stayed after the plate was gone, only to sit there." } },
            new Preset { title = "the society columnist", paper = "The Harbour Gazette", asks = BestSeller, minRep = 30, weight = 9, harsh = 0.5f,
                about = "Everybody reads the Gazette. They ask for the dish the bar is best known for, and what they really come for is a host worth talking to.",
                bad = new[] { "The host had less to say than the fish.", "Nobody worth knowing will be seen here.", "I have already forgotten the evening, and I advise you to." },
                mid = new[] { "Pleasant enough, for those who like that sort of thing.", "The talk was thin, the plate rather better.", "One goes, once." },
                good = new[] { "Simply everyone must go, and soon, before everyone does.", "The host is the most charming person on this coast.", "Book now. I shall be furious if I cannot get a seat." } },
            new Preset { title = "the drowned one", paper = "the tide's own ledger", asks = Diners.Raw, minRep = 15, weight = 12, harsh = 0.5f,
                about = "Nobody knows who reads the tide's own ledger. They come only to a bar by the sea, only after dark, in clothes that never dry. They want their fish raw, they never pay, and they leave puddles. It is said the sea keeps what they write.",
                bad = new[] { "Cold. Colder than the bottom.", "The fish forgot the sea before it reached me.", "I have eaten better at the bottom of the harbour, and I would know." },
                mid = new[] { "It tasted of the shallows. Not the deep.", "It will be remembered by the tide, a little.", "A plate the sea would not send back. Nor keep." },
                good = new[] { "The sea will remember this house.", "For a moment I was warm again.", "I will tell the deep about this. The deep will listen." } },
            new Preset { title = "the impresario", paper = "The Limelight", asks = BestSeller, minRep = 20, weight = 8, harsh = 0.5f,
                about = "They write about shows, and to them a dinner is one. They ask for what the house is known for and want something to happen at the table: a crust cracked open, a fish cut live, music, a creature with a story. A plate that just sits there is the worst thing they can say.",
                bad = new[] { "Nothing happened. For an hour. I timed it.", "The fish gave the only performance, and it was dead.", "I have seen more theatre at a bus stop." },
                mid = new[] { "A modest little matinee. It will close by spring.", "Some business at the table, not enough of it.", "Good bones. It wants a director." },
                good = new[] { "They cracked it open at the table and the whole room gasped. Standing ovation.", "Dinner and a show, and the dinner was the show.", "I have booked again for the second night. One must see it twice." } },
        };
        public const int DrownedPreset = 7, ImpresarioPreset = 8;
        public static bool Impresario(Pawn p) { Reviewer r = Of(p); return r != null && r.preset == ImpresarioPreset; }
        public static bool Drowned(Pawn p) { Reviewer r = Of(p); return r != null && r.preset == DrownedPreset; }

        // THE DROWNED REVIEWER: after a night of five stars the next rain or storm on a home map turns aside
        public static void TurnStorm(ReviewerWorld w)
        {
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                Map m = maps[i];
                if (m == null || !m.IsPlayerHome || m.weatherManager == null || m.weatherManager.curWeather == null) continue;
                WeatherDef cur = m.weatherManager.curWeather;
                if (cur.rainRate <= 0f && !cur.defName.Contains("Storm")) continue;
                m.weatherManager.TransitionTo(WeatherDefOf.Clear);
                w.stormSpared = false;
                Find.LetterStack.ReceiveLetter("The sea keeps its word", "The " + cur.label + " gathering over the colony broke and drew off to sea before it could begin. Whatever the drowned one wrote in the tide's own ledger, the sea has read it.", LetterDefOf.PositiveEvent);
                return;
            }
        }

        public static ReviewerWorld W { get { return ReviewerWorld.Get; } }

        public static Reviewer Of(Pawn p)
        {
            ReviewerWorld w = W;
            if (w == null || p == null) return null;
            for (int i = 0; i < w.list.Count; i++) if (w.list[i].pawn == p) return w.list[i];
            return null;
        }

        public static bool Is(Pawn p) { return Of(p) != null; }

        public static Preset PresetOf(Reviewer r) { return Presets[Mathf.Clamp(r.preset, 0, Presets.Length - 1)]; }

        public static string Byline(Pawn p)
        {
            Reviewer r = Of(p);
            if (r == null) return "the critic";
            Preset s = PresetOf(r);
            return s.title + ", " + s.paper;
        }

        public static int Weight(Pawn p) { Reviewer r = Of(p); return r == null ? 0 : PresetOf(r).weight; }

        static string Name(Reviewer r) { return r.pawn == null ? "nobody" : r.pawn.LabelShort; }

        // ---- the hourly round
        public static void Hourly(ReviewerWorld w)
        {
            if (!AnyBar()) return;
            int now = Find.TickManager.TicksGame;
            Fill(w, now);
            bool busy = false;
            for (int i = 0; i < w.list.Count; i++) if (w.list[i].state != 0) busy = true;
            for (int i = 0; i < w.list.Count; i++)
            {
                Reviewer r = w.list[i];
                string gone = Gone(r);
                if (gone != null)
                {
                    if (r.state == 2)
                    {
                        BarWorld bw = BarWorld.Get;
                        if (bw != null && bw.critic == r.pawn) bw.critic = null;
                        EndVisit(w, r, now);
                    }
                    Replace(w, r, gone, now);
                    continue;
                }
                if (r.pawn != null && !r.pawn.Spawned && Find.WorldPawns.Contains(r.pawn)) Keep(r.pawn, true);
                if (r.state == 1) Coming(w, r, now);
                else if (r.state == 2) Visiting(w, r, now);
                else if (!busy && now >= r.nextVisit && now >= w.nextAny)
                {
                    Building_SushiBar bar = PickBar(r);
                    if (bar != null) { Announce(w, r, bar, now); busy = true; }
                }
            }
        }

        static bool AnyBar()
        {
            foreach (Building_SushiBar b in Bars()) return true;
            return false;
        }

        static IEnumerable<Building_SushiBar> Bars()
        {
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                if (!maps[i].IsPlayerHome) continue;
                foreach (Building_SushiBar b in maps[i].listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>()) yield return b;
            }
        }

        static Building_SushiBar FindBar(int id)
        {
            foreach (Building_SushiBar b in Bars()) if (b.thingIDNumber == id && b.Spawned) return b;
            return null;
        }

        // one of each paper; the first ones are made quietly, and staggered so they do not all come at once
        static void Fill(ReviewerWorld w, int now)
        {
            for (int p = 0; p < Presets.Length; p++)
            {
                bool have = false;
                for (int i = 0; i < w.list.Count; i++) if (w.list[i].preset == p) { have = true; break; }
                if (have) continue;
                Pawn pawn = Generate(p);
                if (pawn == null) continue;
                w.list.Add(new Reviewer { pawn = pawn, preset = p, nextVisit = now + Rand.Range(2 * Day, 12 * Day) + p * Day });
            }
            if (w.nextAny == 0) w.nextAny = now + 2 * Day;
        }

        static string Gone(Reviewer r)
        {
            Pawn p = r.pawn;
            if (p == null || p.Destroyed && !p.Dead) return "they have not been heard of in a long time";
            if (p.Dead) return "they have died";
            if (p.Faction == Faction.OfPlayer) return "they have joined the colony, and a cook cannot review a bar";
            if (p.IsPrisoner || p.IsSlave) return "they are held captive";
            if (p.Faction == null || p.Faction.defeated) return "their people are scattered";
            return null;
        }

        static void Replace(ReviewerWorld w, Reviewer r, string why, int now)
        {
            Preset s = PresetOf(r);
            string old = r.pawn == null ? null : r.pawn.LabelShort;
            if (r.pawn != null) Keep(r.pawn, false);
            Pawn fresh = Generate(r.preset);
            if (fresh == null) { w.list.Remove(r); return; }       // made again at the next round, if anybody can be found
            r.pawn = fresh; r.state = 0; r.wants = null; r.visits = 0; r.lastStars = -1f; r.lastBar = null; r.barId = -1;
            r.nextVisit = now + Rand.Range(5 * Day, 12 * Day);
            Find.LetterStack.ReceiveLetter("New pen at " + s.paper,
                (old == null ? "" : old + " no longer writes for " + s.paper + ": " + why + ". ") + fresh.LabelShort + " of " + fresh.Faction.Name + " has taken up the pen as " + s.title + ".\n\n" + s.about,
                LetterDefOf.NeutralEvent);
        }

        static Pawn Generate(int preset)
        {
            var ok = new List<Faction>();
            foreach (Faction f in Find.FactionManager.AllFactionsListForReading)
            {
                if (f == null || f.IsPlayer || f.defeated || f.temporary || f.def == null || f.def.hidden || !f.def.humanlikeFaction) continue;
                if (f.def.basicMemberKind == null || f.HostileTo(Faction.OfPlayer)) continue;
                ok.Add(f);
            }
            if (ok.Count == 0) return null;
            List<Faction> liked = ok.FindAll(delegate(Faction f)
            {
                if (preset == 0) return f.def.defName.Contains("Empire");
                if (preset == 2) return f.def.techLevel <= TechLevel.Neolithic;
                return f.def.techLevel >= TechLevel.Medieval;
            });
            Faction pick = (liked.Count > 0 ? liked : ok).RandomElement();
            try
            {
                var req = new PawnGenerationRequest(pick.def.basicMemberKind, pick, PawnGenerationContext.NonPlayer, -1, true);
                req.AllowedDevelopmentalStages = DevelopmentalStage.Adult;
                Pawn p = PawnGenerator.GeneratePawn(req);
                if (p == null) return null;
                Find.WorldPawns.PassToWorld(p, PawnDiscardDecideMode.KeepForever);
                return p;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] making a reviewer: " + e, 81223747); }
            return null;
        }

        // The world is asked to keep this person whatever happens.
        static void Keep(Pawn p, bool keep)
        {
            try
            {
                WorldPawns wp = Find.WorldPawns;
                if (wp == null || p == null) return;
                HashSet<Pawn> kept = null;
                PropertyInfo prop = AccessTools.Property(typeof(WorldPawns), "ForcefullyKeptPawns");
                if (prop != null) kept = prop.GetValue(wp, null) as HashSet<Pawn>;
                if (kept == null)
                {
                    FieldInfo f = AccessTools.Field(typeof(WorldPawns), "pawnsForcefullyKeptAsWorldPawns");
                    if (f != null) kept = f.GetValue(wp) as HashSet<Pawn>;
                }
                if (kept == null) return;
                if (keep) kept.Add(p); else kept.Remove(p);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] keeping a reviewer: " + e, 81223748); }
        }

        static Building_SushiBar PickBar(Reviewer r)
        {
            Preset s = PresetOf(r);
            if (r.pawn == null || r.pawn.Spawned || r.pawn.Faction == null || r.pawn.Faction.HostileTo(Faction.OfPlayer)) return null;
            var ok = new List<Building_SushiBar>();
            foreach (Building_SushiBar b in Bars())
                if (b.Spawned && b.open && b.host != null && b.reputation >= s.minRep && !UnderwaterGuests.Applies(b.Map) && (r.preset != DrownedPreset || Sea.IsSeaMap(b.Map))) ok.Add(b);
            if (ok.Count == 0) return null;
            return ok.RandomElementByWeight(b => b.reputation + 10f);
        }

        static List<ThingDef> allDishes;
        static List<ThingDef> AllDishes()
        {
            if (allDishes == null)
            {
                allDishes = new List<ThingDef>();
                foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading) if (Dishes.IsDish(d)) allDishes.Add(d);
            }
            return allDishes;
        }

        // a plate one would order at a counter (not the cake for a wedding, nor a dish of pickles)
        static bool Askable(ThingDef d) { return d.defName != "OS_Dish_PressedCake" && d.defName != "OS_Dish_Pickled"; }

        static ThingDef PickDish(Reviewer r, Building_SushiBar bar)
        {
            Preset s = PresetOf(r);
            List<ThingDef> all = AllDishes();
            ThingDef rare = PitFeast.RareAsk(r.pawn, bar.Map, r.wants);       // A REVIEWER ASKS FOR A RARE ONE (PitFeast.cs, round 596)
            if (rare != null) return rare;
            var pool = new List<ThingDef>();
            if (s.asks == Special)
            {
                for (int i = 0; i < all.Count; i++) if (Specialties.Is(all[i]) && Specialties.Stocked(all[i], bar.Map)) pool.Add(all[i]);
                if (pool.Count == 0) for (int i = 0; i < all.Count; i++) if (!Specialties.Is(all[i]) && Diners.StyleOf(all[i]) == Diners.Grilled) pool.Add(all[i]);
            }
            else if (s.asks == BestSeller)
            {
                int best = 0;
                for (int i = 0; i < bar.soldDefs.Count && i < bar.soldCounts.Count; i++)
                    if (bar.soldDefs[i] != null && bar.soldCounts[i] > best) { best = bar.soldCounts[i]; pool.Clear(); pool.Add(bar.soldDefs[i]); }
                if (bar.house != null) { pool.Clear(); pool.Add(bar.house); }
            }
            else
                for (int i = 0; i < all.Count; i++)
                {
                    ThingDef d = all[i];
                    if (Specialties.Is(d) || !Askable(d) || Diners.StyleOf(d) != s.asks) continue;
                    // a signature dish (of a great beast's meat) only if the bar has had one to sell
                    if (d.defName.StartsWith("OS_Dish_Signature") && !bar.soldDefs.Contains(d)) continue;
                    pool.Add(d);
                }
            if (pool.Count == 0) for (int i = 0; i < all.Count; i++) if (!Specialties.Is(all[i]) && Askable(all[i]) && !all[i].defName.StartsWith("OS_Dish_Signature")) pool.Add(all[i]);
            BarMenu.DietPool(r.pawn, pool);        // DIET RULES (BarMenu.cs): nothing they would not eat
            if (pool.Count > 1 && r.wants != null) pool.Remove(r.wants);
            return pool.Count == 0 ? null : pool.RandomElement();
        }

        static void Announce(ReviewerWorld w, Reviewer r, Building_SushiBar bar, int now) { Announce(w, r, bar, now, Mathf.RoundToInt(Rand.Range(1.25f, 2.5f) * Day)); }

        static void Announce(ReviewerWorld w, Reviewer r, Building_SushiBar bar, int now, int inTicks)
        {
            Preset s = PresetOf(r);
            r.wants = PickDish(r, bar);
            r.barId = bar.thingIDNumber;
            r.due = now + inTicks;
            r.state = 1;
            float days = inTicks / (float)Day;
            string when = days < 0.2f ? "within the hour" : days < 1f ? "later today" : "in about " + days.ToString("0.#") + " days";
            string dish = r.wants == null ? "whatever is best" : "the " + r.wants.label;
            Find.LetterStack.ReceiveLetter("A reviewer is coming: " + Name(r),
                Name(r) + ", " + s.title + " of " + s.paper + ", writes that they mean to eat at " + bar.Label + " " + when + ", and will ask for " + dish + "."
                + (PitFeast.AskedWhy(r.wants) != null ? " " + PitFeast.AskedWhy(r.wants) : "") + "\n\n" + s.about
                + "\n\nTheir review counts as " + s.weight + " ordinary ones, and they are harder to please than most. They come while the bar is open and a host is free.",
                LetterDefOf.NeutralEvent, new LookTargets(bar));
        }

        static bool CanArrive(Reviewer r, Building_SushiBar bar)
        {
            BarWorld bw = BarWorld.Get;
            if (bw == null || bw.critic != null || r.pawn == null || r.pawn.Spawned || r.pawn.Faction == null || r.pawn.Faction.HostileTo(Faction.OfPlayer)) return false;
            if (r.preset == DrownedPreset && bar.Spawned) { int h = GenLocalDate.HourOfDay(bar.Map); if (h >= 5 && h < 19) return false; }      // THE DROWNED REVIEWER: after dark
            return bar.Spawned && bar.open && bar.Hours && bar.HostAvailable && !bar.BanquetOn;
        }

        static void Coming(ReviewerWorld w, Reviewer r, int now)
        {
            Building_SushiBar bar = FindBar(r.barId);
            if (bar == null) { r.state = 0; r.nextVisit = now + 3 * Day; return; }
            if (now < r.due) return;
            if (CanArrive(r, bar) && Arrive(r, bar, now)) return;
            if (now > r.due + 2 * Day)
            {
                // they came to a shut door, and wrote about that
                Preset s = PresetOf(r);
                float lost = s.weight * 0.6f;
                bar.reputation = Mathf.Max(0f, bar.reputation - lost);
                r.lastStars = 1f; r.lastBar = bar.Label;
                EndVisit(w, r, now);
                Find.LetterStack.ReceiveLetter("Turned away: " + Name(r),
                    Name(r) + " of " + s.paper + " came to " + bar.Label + " and never found it open with a host at the counter. They wrote about the door instead of the dish.\n\nReputation -" + lost.ToString("0.#") + ".",
                    LetterDefOf.NegativeEvent, new LookTargets(bar));
            }
        }

        static bool Arrive(Reviewer r, Building_SushiBar bar, int now)
        {
            Map map = bar.Map;
            Pawn p = r.pawn;
            IntVec3 edge;
            if (!RCellFinder.TryFindRandomPawnEntryCell(out edge, map, CellFinder.EdgeRoadChance_Neutral)) return false;
            if (!map.reachability.CanReach(edge, bar.InteractionCell, PathEndMode.OnCell, TraverseParms.For(TraverseMode.PassDoors))) return false;
            if (Find.WorldPawns.Contains(p)) Find.WorldPawns.RemovePawn(p);
            GenSpawn.Spawn(p, edge, map);
            LordMaker.MakeNewLord(p.Faction, new LordJob_VisitColony(p.Faction, bar.InteractionCell), map, new List<Pawn> { p });
            BarWorld.Get.critic = p;
            r.state = 2;
            r.arrived = now;
            r.repBefore = bar.reputation;
            Preset s = PresetOf(r);
            Messages.Message(Name(r) + " of " + s.paper + " has come to " + bar.Label + (r.wants == null ? "." : ", for the " + r.wants.label + "."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        static void Visiting(ReviewerWorld w, Reviewer r, int now)
        {
            BarWorld bw = BarWorld.Get;
            bool stillCritic = bw != null && bw.critic == r.pawn;
            if (!stillCritic) { EndVisit(w, r, now); return; }         // the verdict is in
            if (r.preset == DrownedPreset && r.pawn != null && r.pawn.Spawned)
            {
                // THE DROWNED REVIEWER: sea water wherever they stand
                ThingDef wet = DefDatabase<ThingDef>.GetNamedSilentFail("Filth_Water") ?? DefDatabase<ThingDef>.GetNamedSilentFail("Filth_Slime");
                if (wet != null) FilthMaker.TryMakeFilth(r.pawn.Position, r.pawn.Map, wet, 2);
            }
            if (r.pawn == null || !r.pawn.Spawned)
            {
                Building_SushiBar bar = FindBar(r.barId);
                if (bar != null) Unfed(bar, r.pawn);
                else { bw.critic = null; EndVisit(w, r, now); }
            }
        }

        static void EndVisit(ReviewerWorld w, Reviewer r, int now)
        {
            r.state = 0;
            r.visits++;
            r.nextVisit = now + Rand.Range(10 * Day, 18 * Day);
            w.nextAny = now + Rand.Range(3 * Day, 6 * Day);
        }

        // ---- at the bar: Building_SushiBar.Serve, Finished, Walkout; Critic.Tick, Verdict
        public static ThingDef Wants(Pawn p)
        {
            Reviewer r = Of(p);
            return r == null || r.state != 2 ? null : r.wants;
        }

        // What they make of it, over and above what anybody would: stars to add (mostly to take away).
        public static float Judge(Building_SushiBar bar, Pawn diner, ThingDef def, QualityCategory q, int cutFrom, int waited, JobDriver_DineAtBar d, ref string why)
        {
            Reviewer r = Of(diner);
            if (r == null) return 0f;
            columnCreature = null;
            r.repBefore = bar.reputation;
            float s = -PresetOf(r).harsh;
            if (r.wants != null)
            {
                if (def == r.wants)
                {
                    s += 0.5f; why += ", the " + r.wants.label + " they had written ahead for";
                    try       // A COLUMN ABOUT THE CESSPIT: the rare one they asked for, and got
                    {
                        ThingDef c = PitFeast.CreatureOf(def);
                        columnCreature = c != null && PitBiomes.IsRare(c.defName) ? c : null;
                    }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a column about the cesspit, the dish: " + e, 81237150); }
                }
                else { s -= 1.5f; why += ", though they had written ahead for the " + r.wants.label; }
            }
            Room room = null;
            try { room = bar.BarRoom(); } catch (Exception) { }
            float beauty = room == null ? 0f : room.GetStat(RoomStatDefOf.Beauty);
            float clean = room == null ? 0f : room.GetStat(RoomStatDefOf.Cleanliness);
            float grand = room == null ? 0f : room.GetStat(RoomStatDefOf.Impressiveness);
            switch (r.preset)
            {
                case 0:     // the court gourmand
                    if (q < QualityCategory.Excellent) { s -= 1f; why += ", and nothing below excellent will do for the court"; }
                    else if (q == QualityCategory.Legendary) { s += 1f; why += ", a legendary plate"; }
                    else if (q == QualityCategory.Masterwork) { s += 0.5f; why += ", a masterwork plate"; }
                    if (room != null && grand < 40f) { s -= 0.75f; why += ", in a room not fit for them"; }
                    else if (grand >= 90f) { s += 0.5f; why += ", in a room fit for the court"; }
                    break;
                case 1:     // the old salt
                    if (Diners.StyleOf(def) != Diners.Raw) { s -= 1f; why += ", cooked the life out of good fish"; }
                    if (cutFrom >= FishGrade.Prize) { s += 1f; why += ", from a catch they will boast of"; }
                    else if (cutFrom >= FishGrade.Good) { s += 0.5f; why += ", from a good catch"; }
                    else if (cutFrom <= FishGrade.Poor) { s -= 1.5f; why += ", and they know a tired fish"; }
                    if (d != null && d.liveCut) { s += 0.5f; why += ", cut live"; }
                    break;
                case 2:     // the fireside storyteller
                    if (bar.MusicNow) { s += 0.75f; why += ", with music to tell of"; }
                    else { s -= 0.5f; why += ", in a room with no song in it"; }
                    if (room != null)
                    {
                        float t = room.Temperature;
                        if (t < 16f || t > 27f) { s -= 0.75f; why += t < 16f ? ", in a room too cold to sit long in" : ", in a room too hot to sit long in"; }
                        else s += 0.25f;
                    }
                    break;
                case 3:     // the glitterworld nutritionist
                    {
                        int g = Math.Max(cutFrom, bar.lastGrade);
                        if (g >= FishGrade.Legendary) { s += 1.5f; why += ", from a legendary specimen"; }
                        else if (g >= FishGrade.Prize) { s += 1f; why += ", from a prize specimen"; }
                        else if (g >= FishGrade.Good) { s += 0.5f; why += ", from a fine specimen"; }
                        else if (g <= FishGrade.Poor) { s -= 1f; why += ", of poor provenance"; }
                        if (room != null && clean < -0.5f) { s -= 1f; why += ", on surfaces they would not test"; }
                    }
                    break;
                case 4:     // the caravan guide
                    if (waited < 1250) { s += 0.5f; why += ", served before the dust was off their boots"; }
                    else if (waited > 3750) { s -= 1f; why += ", after a wait no caravan can afford"; }
                    if (bar.PriceNow >= 1.3f) { s -= 0.75f; why += ", at prices for city folk"; }
                    else if (bar.PriceNow <= 0.9f) { s += 0.5f; why += ", at a price a caravan can pay"; }
                    break;
                case 5:     // the tea master
                    if (room != null && clean < 0f) { s -= 1.5f; why += ", and could not overlook the dirt"; }
                    if (beauty >= 2f) { s += 0.5f; why += ", in a handsome room"; }
                    if (d != null && d.hostReady) { s += 0.5f; why += ", received by a host already waiting"; }
                    else { s -= 0.5f; why += ", and nobody stood ready for them"; }
                    break;
                case 8:     // the impresario: what happens at the table
                    {
                        encoreDef = def;
                        bool any = false;
                        if (def != null && def.defName == PitSalt.Baked) { s += 1f; any = true; why += ", cracked open at the table, to a gasp"; }
                        if (d != null && d.liveCut) { s += 0.75f; any = true; why += ", cut live before their eyes"; }
                        if (bar.MusicNow) { s += 0.25f; any = true; why += ", with music"; }
                        if (PitGlow.Lit(def)) { s += 0.5f; any = true; why += ", glowing on the plate in its own light"; }
                        if (PitGlow.Dark(def)) { s += 1f; any = true; why += ", a dish that drank the light so that nobody could see it, the most daring thing a kitchen ever sent out"; }
                        ThingDef c = null;
                        try { c = PitFeast.CreatureOf(def); } catch (Exception) { }
                        if (c != null)
                        {
                            any = true;
                            bool rare = PitBiomes.IsRare(c.defName);
                            s += rare ? 0.75f : 0.25f;
                            why += rare ? ", of a rare creature from the bottom of the cesspit, which is a story in itself" : ", of a creature from the cesspit, with a story to it";
                        }
                        if (!any) { s -= 1f; why += ", and nothing happened"; }
                    }
                    break;
                case 6:     // the society columnist
                    {
                        int social = bar.host != null && bar.host.skills != null ? bar.host.skills.GetSkill(SkillDefOf.Social).Level : 0;
                        if (social >= 12) { s += 0.75f; why += ", charmed by the host"; }
                        else if (social < 6) { s -= 1f; why += ", with a host who had nothing to say"; }
                        if (bar.reputation >= 70f) { s += 0.25f; why += ", in a place everybody is talking of"; }
                    }
                    break;
            }
            return s;
        }

        public static float CurtainCall(Building_SushiBar bar, Pawn diner, ThingDef def, JobDriver_DineAtBar d, ref string why)
        {
            ReviewerWorld w = W;
            if (w == null || bar == null || def == null || w.encoreBar != bar.thingIDNumber) return 0f;
            int now = Find.TickManager.TicksGame;
            if (now > w.encoreUntil) { w.encoreBar = -1; return 0f; }
            bool show = def.defName == PitSalt.Baked || (d != null && d.liveCut) || PitGlow.Lit(def) || PitGlow.Dark(def);
            if (!show) return 0f;
            why += ", and the encore crowd applauded";
            if (bar.host != null && bar.host.Spawned && now - w.lastBow > 2500)
            {
                w.lastBow = now;
                PitThoughts.Give(bar.host, "OS_PitThought_TookABow");
                MoteMaker.ThrowText(bar.host.DrawPos, bar.host.Map, "takes a bow", new Color(1f, 0.85f, 0.5f), 3f);
            }
            w.encoreCalls++;
            if (w.encoreCalls == Ovation) Ovation_(bar);
            return 0.25f;
        }

        // A STANDING OVATION (round 1311): the third curtain call of one encore and The Limelight sends someone back to
        // see it for themselves, and prints a second review: the bar's reputation rises again (+4), and the bar's host
        // is glad of it (+6).
        public const int Ovation = 3;
        public const float OvationRep = 4f;

        static void Ovation_(Building_SushiBar bar)
        {
            try
            {
                bar.reputation = Mathf.Min(100f, bar.reputation + OvationRep);
                string[] lines =
                {
                    "We went back. We had to. A third curtain call, and the whole room on its feet, and the cook in the doorway not knowing where to look.",
                    "One review was not enough. The second night was better than the first, and the first was the best dinner of the year.",
                    "A standing ovation, at a sushi bar, for a plate. Our critic has asked to be sent again. We have said no; somebody else's turn.",
                };
                Find.LetterStack.ReceiveLetter("The Limelight: a second review",
                    "Three curtain calls in one encore at " + bar.Label + ", and word got back to The Limelight. They have printed a second review, which they never do:\n\n\"" + lines.RandomElement() + "\"\n\nReputation +" + OvationRep.ToString("0") + ", now " + bar.reputation.ToString("0") + ".",
                    LetterDefOf.PositiveEvent, new LookTargets(bar));
                if (bar.host != null && bar.host.Spawned) PitThoughts.Give(bar.host, "OS_PitThought_StandingOvation");
            }
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] a standing ovation: " + e, 81224524); }
        }

        static ThingDef encoreDef;          // what the impresario was served, from Judge to Verdict (not saved)

        // A COLUMN ABOUT THE CESSPIT. A reviewer who wrote ahead for a rare one of the cesspit, was served
        // it, and gave four stars or more writes a second piece for their paper: not about the bar but about the hole on
        // the beach it came up out of. One or two of their readers pack a diving helmet and come to the pit bar on the
        // cesspit's beach to see it for themselves (PitPilgrims.Column: diver-tourists, who come within a day or so and
        // tip 40% of their plate, and the pit bar's host is glad to be asked: OS_PitThought_ToldTheTourists). The drowned
        // reviewer's paper is the tide's own and has no readers to send.
        public const float ColumnStars = 4f;
        static ThingDef columnCreature;     // the rare one they asked for and were served, from Judge to Verdict (not saved)

        static string Column(Reviewer r, Preset s, float stars)
        {
            if (columnCreature == null || stars < ColumnStars || r.preset == DrownedPreset) return "";
            string c = columnCreature.label;
            string[] lines =
            {
                "I have eaten " + Find.ActiveLanguageWorker.WithIndefiniteArticle(c) + ". There are perhaps a dozen people alive who can say so, and all of them looked down that hole first.",
                "Go to the beach. Look down. Then sit at the counter and eat what came up. You will not sleep well, but you will not mind.",
                "Somewhere under that counter the water keeps going. I asked how far. Nobody would tell me, and I do not think anybody knows.",
                "The " + c + " came up out of the dark at the bottom of a hole on a beach. I ate it with a little soy. I have thought of nothing else since.",
            };
            int n = Rand.RangeInclusive(1, 2);
            PitPilgrims.Column(s.paper, n);
            return "\n\n" + s.paper + " has printed a second piece by " + Name(r) + ", a column not about the bar but about the cesspit itself, the hole on the beach the " + c + " came up out of:\n\n\"" + lines.RandomElement() + "\"\n\n"
                + (n == 1 ? "One of its readers has" : "Two of its readers have") + " packed a diving helmet and will come to the pit bar on the cesspit's beach to see it for themselves.";
        }

        // Their verdict, as a letter. False if this was not one of the reviewers (the ordinary critic's letters then).
        public static bool Verdict(Building_SushiBar bar, Pawn p, float stars, string dish, out bool plaque)
        {
            plaque = false;
            Reviewer r = Of(p);
            ReviewerWorld w = W;
            if (r == null || w == null) return false;
            Preset s = PresetOf(r);
            int now = Find.TickManager.TicksGame;
            r.lastStars = stars;
            r.lastBar = bar.Label;
            EndVisit(w, r, now);
            float moved = bar.reputation - r.repBefore;
            string change = "Reputation " + (moved >= 0f ? "+" : "") + moved.ToString("0.#") + ", now " + bar.reputation.ToString("0") + ".";
            string[] lines = stars <= 2f ? s.bad : stars <= 3.5f ? s.mid : s.good;
            string quote = "\"" + lines.RandomElement() + "\"";
            if (dish == null)
            {
                Find.LetterStack.ReceiveLetter(s.paper + ": " + bar.Label, Name(r) + " sat at " + bar.Label + " and was never served. " + s.paper + " has printed it, and everybody has read it.\n\n" + quote + "\n\n" + change, LetterDefOf.NegativeEvent, new LookTargets(bar));
                return true;
            }
            plaque = stars >= 4.5f;
            if (r.preset == DrownedPreset && stars >= 5f) w.stormSpared = true;      // THE DROWNED REVIEWER
            if (stars >= 4f) bar.nextDiners = Math.Min(bar.nextDiners, now + Day / 3);       // the readers come
            string encore = "";
            if (r.preset == ImpresarioPreset && stars >= 4.5f && encoreDef != null)        // THE ENCORE (round 620)
            {
                bar.talkDef = encoreDef;
                bar.talkUntil = now + Day * 3;
                bar.talkBig = true;
                bar.nextDiners = Math.Min(bar.nextDiners, now + Day / 6);
                w.encoreBar = bar.thingIDNumber; w.encoreUntil = now + Day; w.encoreCalls = 0;
                encore = "\n\nEncore! The Limelight has booked a second night: a large party of its readers is coming within a few hours, and they will want the " + encoreDef.label + ". Have one in the stock, and give them a show.";
            }
            encoreDef = null;
            string column = "";
            try { column = Column(r, s, stars); }      // A COLUMN ABOUT THE CESSPIT
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a column about the cesspit: " + e, 81237151); }
            columnCreature = null;
            Find.LetterStack.ReceiveLetter(s.paper + ": " + bar.Label,
                Name(r) + ", " + s.title + ", gave " + bar.Label + " " + stars.ToString("0.#") + " stars for the " + dish + " in " + s.paper + ".\n\n" + quote + "\n\n" + change + encore + column,
                stars >= 4f ? LetterDefOf.PositiveEvent : stars >= 3f ? LetterDefOf.NeutralEvent : LetterDefOf.NegativeEvent, new LookTargets(bar));
            return true;
        }

        // Gone off the map without being seated. True if it was a reviewer (handled here).
        public static bool Unfed(Building_SushiBar bar, Pawn p)
        {
            Reviewer r = Of(p);
            ReviewerWorld w = W;
            if (r == null || w == null) return false;
            BarWorld bw = BarWorld.Get;
            if (bw != null && bw.critic == p) bw.critic = null;
            Preset s = PresetOf(r);
            float lost = s.weight * 1.5f;
            bar.reputation = Mathf.Max(0f, bar.reputation - lost);
            r.lastStars = 1f; r.lastBar = bar.Label;
            EndVisit(w, r, Find.TickManager.TicksGame);
            Find.LetterStack.ReceiveLetter(s.paper + ": " + bar.Label,
                Name(r) + " of " + s.paper + " came to " + bar.Label + " and was never seated. They wrote about that instead.\n\n\"" + s.bad.RandomElement() + "\"\n\nReputation -" + lost.ToString("0.#") + ".",
                LetterDefOf.NegativeEvent, new LookTargets(bar));
            return true;
        }

        // ---- for the booking book and the ledger
        public static List<string> ComingLines(Building_SushiBar bar)
        {
            var lines = new List<string>();
            ReviewerWorld w = W;
            if (w == null || bar == null) return lines;
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < w.list.Count; i++)
            {
                Reviewer r = w.list[i];
                if (r.barId != bar.thingIDNumber || r.state == 0) continue;
                Preset s = PresetOf(r);
                string when = r.state == 2 ? "here now" : r.due <= now ? "due as soon as the bar is open with a host free" : "due in " + ((r.due - now) / (float)Day).ToString("0.#") + " days";
                lines.Add("A REVIEWER: " + Name(r) + ", " + s.title + " of " + s.paper + ", " + when + ".");
                if (r.wants != null)
                {
                    int have = 0;
                    List<Thing> stock = bar.Stock();
                    for (int k = 0; k < stock.Count; k++) if (stock[k].def == r.wants) have += stock[k].stackCount;
                    lines.Add("    Will ask for the " + r.wants.label + ". " + (have > 0 ? "There " + (have == 1 ? "is one" : "are " + have) + " in the stock." : "There is none in the stock."));
                }
                lines.Add("    " + s.about + " Their review counts as " + s.weight + ".");
            }
            return lines;
        }

        public static List<Reviewer> All { get { ReviewerWorld w = W; return w == null ? new List<Reviewer>() : w.list; } }

        public static string Status(Reviewer r)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == 2) return "at the bar now";
            if (r.state == 1) { Building_SushiBar b = FindBar(r.barId); return "coming to " + (b == null ? "a bar" : b.Label) + (r.due > now ? " in " + ((r.due - now) / (float)Day).ToString("0.#") + " days" : " any time"); }
            if (PresetOf(r).minRep > 0)
            {
                float best = 0f;
                foreach (Building_SushiBar b in Bars()) best = Mathf.Max(best, b.reputation);
                if (best < PresetOf(r).minRep) return "waits for a bar of reputation " + PresetOf(r).minRep;
            }
            return "at home";
        }

        // ---- dev
        [DebugAction("Open Seas", "Sushi bar: a reviewer writes ahead (comes in an hour)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevReviewer()
        {
            ReviewerWorld w = W;
            if (w == null) return;
            int now = Find.TickManager.TicksGame;
            Fill(w, now);
            Building_SushiBar bar = Find.Selector.SingleSelectedThing as Building_SushiBar;
            if (bar == null) foreach (Building_SushiBar b in Bars()) { bar = b; break; }
            if (bar == null) { Messages.Message("There is no sushi bar.", MessageTypeDefOf.RejectInput, false); return; }
            var opts = new List<FloatMenuOption>();
            foreach (Reviewer r in w.list)
            {
                Reviewer one = r;
                if (one.state != 0 || one.pawn == null || one.pawn.Spawned) continue;
                opts.Add(new FloatMenuOption(PresetOf(one).title + " (" + Name(one) + ")", delegate { Announce(w, one, bar, Find.TickManager.TicksGame, 2500); }));
            }
            if (opts.Count == 0) opts.Add(new FloatMenuOption("Every reviewer is already coming or here", null));
            Find.WindowStack.Add(new FloatMenu(opts));
        }
    }
}
