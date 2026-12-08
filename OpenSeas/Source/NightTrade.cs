// THE HOURS AND WHO THEY BRING (BarHours; HourCrowd and HourPrice in SushiBar.cs). A bar's day is five trades, and
// when it opens decides what kind of house it is:
//   DAWN       4h-7h    few, poor and forgiving: labourers on their way out want something hot. Prices 75%.
//   LUNCH      7h-12h   the rush: seats fill a third faster again, but nobody has long (patience 70%). Prices 85%.
//   AFTERNOON 12h-17h   quiet and unhurried: fewer diners who will wait a good while (patience 125%). Full price.
//   EVENING   17h-22h   the gentry: well-off guests walk in, and expect a drink with the plate (a quarter star either
//                       way). Prices 120%.
//   NIGHT     22h-4h    THE NIGHT TRADE: thin, harsh and dangerous, and paid for it. Prices 160%. (Open till 24h, or
//                       the late shift to 2h.)
//
// WALK-INS (Tick): besides the visitors the game sends, a bar that is open with a host and a free seat may draw a
// walk-in of its own, once an hour at most: a labourer at dawn (a pauper who wants a stew), a guest of means in the
// evening (wealthy, or now and then a magnate), and at night a STRANGER off the night road.
//
// STRANGERS (Role). Each one is something:
//   night owl     an ordinary diner who cannot sleep
//   gourmand      demanding: anything under excellent is a star worse, and an excellent plate earns a fat tip
//   on a whim     asks for one dish by name, often one the bar has not got: a star better and double tipped if it
//                 is served, a star worse if not
//   creep         breathes oddly and stares: every other diner seated with them thinks half a star worse of the
//                 evening, and the host comes away unsettled. Pays well.
//   robber        eats, then grabs the silver lying by the bar and runs for the edge of the map as an enemy.
//                 Down them and the silver is in their pockets.
//   psychopath    a real one (the trait). Served badly, or just because, they go berserk at the bar.
// The creep, the gourmand and the psychopath carry the trait that says so, for a host who looks.
//
// A GUARD AT THE DOOR: a drafted colonist within twelve cells of the bar stops a robbery outright, and halves the
// chance a psychopath snaps.
//
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace OpenSeas
{
    public static class BarHours
    {
        public const int Dawn = 0, Lunch = 1, Afternoon = 2, Evening = 3, Night = 4, Count = 5;
        public static readonly string[] Names = { "dawn", "lunch", "afternoon", "evening", "the night trade" };
        static readonly float[] crowd = { 0.6f, 1.4f, 0.9f, 1.15f, 0.5f };
        static readonly float[] price = { 0.75f, 0.85f, 1f, 1.2f, 1.6f };
        static readonly float[] patience = { 1f, 0.7f, 1.25f, 1f, 0.85f };
        public static readonly Color[] Colours =
        {
            new Color(1f, 0.78f, 0.55f),
            new Color(0.62f, 0.90f, 0.78f),
            new Color(0.40f, 0.70f, 0.85f),
            new Color(0.95f, 0.60f, 0.42f),
            new Color(0.64f, 0.52f, 0.95f),
        };
        public static readonly string[] About =
        {
            "Dawn, 4h to 7h: few diners, mostly poor and easy to please (half a star kinder). Prices 75%.",
            "Lunch, 7h to 12h: the rush. Seats fill much faster, but diners have little patience (70%). Prices 85%.",
            "Afternoon, 12h to 17h: quiet. Fewer diners, who will wait (patience 125%). Full price.",
            "Evening, 17h to 22h: guests of means walk in, and expect a drink with the plate (a quarter star with one, a quarter off without). Prices 120%.",
            "The night trade, 22h to 4h: a thin, harsh crowd paying 160%, and strangers off the night road: gourmands, diners on a whim, creeps, robbers and psychopaths. A drafted colonist near the bar keeps order.",
        };

        public static int Band(int h)
        {
            if (h >= 4 && h < 7) return Dawn;
            if (h >= 7 && h < 12) return Lunch;
            if (h >= 12 && h < 17) return Afternoon;
            if (h >= 17 && h < 22) return Evening;
            return Night;
        }

        public static int Now(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned) return Afternoon;
            if (bar.LateShiftNow) return Night;
            return Band(GenLocalDate.HourOfDay(bar.Map));
        }

        public static float Crowd(int band) { return crowd[Mathf.Clamp(band, 0, Count - 1)]; }
        public static float Price(int band) { return price[Mathf.Clamp(band, 0, Count - 1)]; }
        public static float Patience(int band) { return patience[Mathf.Clamp(band, 0, Count - 1)]; }
    }

    public class Stranger : IExposable
    {
        public int id;
        public int role = -1;           // NightTrade role; -1 for a walk-in of the day
        public int purse = -1, taste = -1;
        public ThingDef whim;
        public int at;                  // when they came
        public bool done;               // has eaten (what follows has been set going)

        public void ExposeData()
        {
            Scribe_Values.Look(ref id, "id");
            Scribe_Values.Look(ref role, "role", -1);
            Scribe_Values.Look(ref purse, "purse", -1);
            Scribe_Values.Look(ref taste, "taste", -1);
            Scribe_Defs.Look(ref whim, "whim");
            Scribe_Values.Look(ref at, "at");
            Scribe_Values.Look(ref done, "done");
        }
    }

    public class NightWorld : WorldComponent
    {
        public List<Stranger> list = new List<Stranger>();

        public NightWorld(World world) : base(world) { }

        public static NightWorld Get { get { return Find.World == null ? null : Find.World.GetComponent<NightWorld>(); } }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref list, "strangers", LookMode.Deep);
            if (Scribe.mode == LoadSaveMode.PostLoadInit) { if (list == null) list = new List<Stranger>(); list.RemoveAll(s => s == null); }
        }

        public Stranger Of(Pawn p)
        {
            if (p == null) return null;
            for (int i = 0; i < list.Count; i++) if (list[i].id == p.thingIDNumber) return list[i];
            return null;
        }
    }

    public static class NightTrade
    {
        public const int Owl = 0, Gourmand = 1, Whim = 2, Creep = 3, Robber = 4, Psychopath = 5;
        public static readonly string[] RoleNames = { "night owl", "gourmand", "diner on a whim", "creep", "robber", "psychopath" };
        static readonly int[] roleWeights = { 30, 20, 15, 13, 12, 10 };

        static Stranger Of(Pawn p) { NightWorld w = NightWorld.Get; return w == null ? null : w.Of(p); }

        public static int PurseOf(Pawn p) { Stranger s = Of(p); return s == null ? -1 : s.purse; }
        public static int TasteOf(Pawn p) { Stranger s = Of(p); return s == null ? -1 : s.taste; }
        public static int RoleOf(Pawn p) { Stranger s = Of(p); return s == null ? -1 : s.role; }

        // ON A WHIM: the dish they came in asking for
        public static ThingDef Wants(Pawn p) { Stranger s = Of(p); return s == null || s.role != Whim ? null : s.whim; }

        // ---- the walk-ins
        static readonly Dictionary<int, int> lastHour = new Dictionary<int, int>();

        public static void Tick(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned || !bar.open || bar.host == null || !bar.Hours || bar.BanquetOn) return;
            int stamp = GenDate.DaysPassed * 24 + GenLocalDate.HourOfDay(bar.Map);
            int was;
            if (lastHour.TryGetValue(bar.thingIDNumber, out was) && was == stamp) return;
            lastHour[bar.thingIDNumber] = stamp;
            Prune();
            int free = 0;
            for (int i = 0; i < bar.seats.Count; i++) if (bar.seats[i] == null) free++;
            if (free == 0 || Waiting(bar.Map) >= 2) return;
            int band = BarHours.Now(bar);
            float chance = band == BarHours.Dawn ? 0.4f : band == BarHours.Evening ? 0.35f : band == BarHours.Night ? 0.6f : 0f;
            if (!Rand.Chance(chance)) return;
            WalkIn(bar, band);
        }

        // strangers of this map who have not yet eaten
        static int Waiting(Map map)
        {
            NightWorld w = NightWorld.Get;
            if (w == null) return 0;
            int n = 0;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                Stranger s = w.Of(p);
                if (s != null && !s.done) n++;
            }
            return n;
        }

        static void Prune()
        {
            NightWorld w = NightWorld.Get;
            if (w == null) return;
            int now = Find.TickManager.TicksGame;
            w.list.RemoveAll(s => now - s.at > 3 * 60000);
        }

        static Faction Friendly()
        {
            var fs = new List<Faction>();
            foreach (Faction f in Find.FactionManager.AllFactionsVisible)
                if (f != null && !f.IsPlayer && !f.defeated && !f.Hidden && f.def != null && f.def.humanlikeFaction && !f.HostileTo(Faction.OfPlayer)) fs.Add(f);
            return fs.Count == 0 ? null : fs.RandomElement();
        }

        static void GiveTrait(Pawn p, string defName)
        {
            try
            {
                TraitDef d = DefDatabase<TraitDef>.GetNamedSilentFail(defName);
                if (d == null || p.story == null || p.story.traits == null || p.story.traits.HasTrait(d)) return;
                var t = new Trait(d, 0, true);
                p.story.traits.GainTrait(t);
            }
            catch (Exception) { }
        }

        static int RollRole()
        {
            int sum = 0;
            for (int i = 0; i < roleWeights.Length; i++) sum += roleWeights[i];
            int r = Rand.Range(0, sum);
            for (int i = 0; i < roleWeights.Length; i++) { if (r < roleWeights[i]) return i; r -= roleWeights[i]; }
            return Owl;
        }

        static ThingDef PickWhim(Building_SushiBar bar)
        {
            var dishes = new List<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
                if (Dishes.IsDish(d) && d.defName != Building_SushiBar.CakeName && !d.defName.StartsWith("OS_Dish_Signature")) dishes.Add(d);
            if (dishes.Count == 0) return null;
            // half the time something the bar has, so it can be done; otherwise anything at all
            if (Rand.Chance(0.5f))
            {
                List<Thing> stock = bar.Stock();
                if (stock.Count > 0) return stock.RandomElement().def;
            }
            return dishes.RandomElement();
        }

        static void WalkIn(Building_SushiBar bar, int band)
        {
            Map map = bar.Map;
            Faction f = Friendly();
            if (f == null) return;
            PawnKindDef kind = f.RandomPawnKind();
            if (kind == null) return;
            IntVec3 edge;
            if (!RCellFinder.TryFindRandomPawnEntryCell(out edge, map, CellFinder.EdgeRoadChance_Neutral)) return;
            if (!map.reachability.CanReach(edge, bar.InteractionCell, PathEndMode.OnCell, TraverseParms.For(TraverseMode.PassDoors))) return;
            Pawn p = PawnGenerator.GeneratePawn(new PawnGenerationRequest(kind, f, PawnGenerationContext.NonPlayer, -1, forceGenerateNewPawn: true, developmentalStages: DevelopmentalStage.Adult));
            if (p == null) return;
            var s = new Stranger { id = p.thingIDNumber, at = Find.TickManager.TicksGame };
            string said;
            if (band == BarHours.Dawn)
            {
                s.purse = Diners.Pauper; s.taste = Diners.Stew;
                said = p.LabelShort + ", a labourer on the way to work, has stopped in at " + bar.Label + " for something hot.";
            }
            else if (band == BarHours.Evening)
            {
                s.purse = Rand.Chance(0.3f) ? Diners.Magnate : Diners.Wealthy;
                s.taste = Rand.Chance(0.5f) ? Diners.Grand : -1;
                said = p.LabelShort + ", " + (s.purse == Diners.Magnate ? "very richly" : "well") + " dressed, has come to " + bar.Label + " for the evening.";
            }
            else
            {
                s.role = RollRole();
                s.purse = s.role == Robber ? Diners.Ordinary : Rand.Chance(0.35f) ? Diners.Wealthy : Diners.Ordinary;
                if (s.role == Gourmand) { GiveTrait(p, "Gourmand"); s.purse = Diners.Wealthy; }
                if (s.role == Creep) GiveTrait(p, "CreepyBreathing");
                if (s.role == Psychopath) GiveTrait(p, "Psychopath");
                if (s.role == Whim) s.whim = BarMenu.DietDef(p, PickWhim(bar));     // DIET RULES (BarMenu.cs)
                said = p.LabelShort + " has come in off the night road to " + bar.Label + ".";
                if (s.role == Whim && s.whim != null) said += " They want the " + s.whim.label + ", and nothing else will do.";
                else if (s.role == Gourmand) said += " They look over the bar as if they have eaten in better.";
                else if (s.role == Robber && Rand.Chance(0.5f)) said += " Their eyes keep going to the silver by the bar.";
                else if (s.role == Creep) said += " Their breathing carries.";
            }
            NightWorld w = NightWorld.Get;
            if (w == null) return;
            w.list.Add(s);
            GenSpawn.Spawn(p, edge, map);
            LordMaker.MakeNewLord(f, new LordJob_VisitColony(f, bar.InteractionCell), map, new List<Pawn> { p });
            Messages.Message(said, new LookTargets(p), band == BarHours.Night ? MessageTypeDefOf.CautionInput : MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- at the bar: what the hour and the stranger do to the review (in Finished, before the stars are rounded)
        public static float Judge(Building_SushiBar bar, Pawn diner, ThingDef def, QualityCategory q, bool drank, ref string why)
        {
            float d = 0f;
            int band = BarHours.Now(bar);
            Stranger s = Of(diner);
            if (band == BarHours.Dawn) { d += 0.5f; why += ", glad of anything at that hour"; }
            else if (band == BarHours.Evening)
            {
                if (drank) d += 0.25f;
                else { d -= 0.25f; why += ", and nothing to drink with it of an evening"; }
            }
            else if (band == BarHours.Night && (s == null || s.role != Owl) && !Diners.NightOwl(diner)) { d -= 0.25f; why += ", in a mood the hour did not help"; }
            if (s != null)
            {
                if (s.role == Gourmand)
                {
                    if (q >= QualityCategory.Excellent) { d += 0.5f; why += ", which even they could not fault"; }
                    else { d -= 1f; why += ", which was beneath them"; }
                }
                else if (s.role == Whim && s.whim != null)
                {
                    if (def == s.whim) { d += 1f; why += ", the very " + def.label + " they had a craving for"; }
                    else { d -= 1f; why += ", when it was the " + s.whim.label + " they had their heart set on"; }
                }
            }
            // A CREEP AT THE BAR: everybody else seated with one
            for (int i = 0; i < bar.seats.Count; i++)
            {
                Pawn o = bar.seats[i];
                if (o == null || o == diner) continue;
                Stranger os = Of(o);
                if (os != null && os.role == Creep) { d -= 0.5f; why += ", with somebody along the bar who would not stop staring"; break; }
            }
            return d;
        }

        static readonly List<Pawn> pending = new List<Pawn>();

        // After the review: tips, the host's nerves, and what the robber and the psychopath do next (on the next tick,
        // not from inside the meal).
        public static void After(Building_SushiBar bar, Pawn diner, float stars, float value)
        {
            Stranger s = Of(diner);
            if (s == null || s.done) return;
            s.done = true;
            if (s.role == Gourmand && stars >= 4f) bar.NightPay(Mathf.Max(5, Mathf.RoundToInt(value)));
            else if (s.role == Whim && s.whim != null && stars >= 3.5f) bar.NightPay(Mathf.Max(5, Mathf.RoundToInt(value)));
            else if (s.role == Creep)
            {
                bar.NightPay(Mathf.Max(3, Mathf.RoundToInt(value * 0.5f)));
                try
                {
                    ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CreepyDiner");
                    if (t != null && bar.host != null && bar.host.needs != null && bar.host.needs.mood != null) bar.host.needs.mood.thoughts.memories.TryGainMemory(t);
                }
                catch (Exception) { }
            }
            else if (s.role == Robber || s.role == Psychopath)
            {
                if (s.role == Psychopath)
                {
                    float snap = stars <= 2f ? 0.9f : 0.35f;
                    if (Guarded(bar)) snap *= 0.5f;
                    if (!Rand.Chance(snap)) return;
                }
                pendingBars[diner] = bar;
                if (!pending.Contains(diner)) pending.Add(diner);
            }
        }

        static readonly Dictionary<Pawn, Building_SushiBar> pendingBars = new Dictionary<Pawn, Building_SushiBar>();

        // A GUARD AT THE DOOR
        public static bool Guarded(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned) return false;
            foreach (Pawn p in bar.Map.mapPawns.FreeColonistsSpawned)
                if (p.Drafted && !p.Downed && p.Position.InHorDistOf(bar.Position, 12f)) return true;
            return false;
        }

        // The next bar tick: set going what the meal left pending.
        public static void Follow()
        {
            if (pending.Count == 0) return;
            var now = new List<Pawn>(pending);
            pending.Clear();
            for (int i = 0; i < now.Count; i++)
            {
                Pawn p = now[i];
                Building_SushiBar bar;
                pendingBars.TryGetValue(p, out bar);
                pendingBars.Remove(p);
                if (p == null || p.Dead || !p.Spawned || p.Downed || bar == null || !bar.Spawned) continue;
                int role = RoleOf(p);
                try
                {
                    if (role == Robber) Rob(bar, p);
                    else if (role == Psychopath) Snap(bar, p);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the night trade: " + e, 81223811); }
            }
        }

        static void Rob(Building_SushiBar bar, Pawn p)
        {
            if (Guarded(bar))
            {
                Messages.Message(p.LabelShort + " eyed the silver by " + bar.Label + ", saw the guard, paid and left.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            Map map = bar.Map;
            int taken = 0;
            int limit = Rand.RangeInclusive(40, 160);
            foreach (IntVec3 c in GenRadial.RadialCellsAround(bar.InteractionCell, 4f, true))
            {
                if (!c.InBounds(map) || taken >= limit) continue;
                List<Thing> here = c.GetThingList(map);
                for (int i = here.Count - 1; i >= 0 && taken < limit; i--)
                {
                    Thing t = here[i];
                    if (t == null || t.def != ThingDefOf.Silver) continue;
                    int n = Mathf.Min(t.stackCount, limit - taken);
                    Thing grabbed = t.SplitOff(n);
                    if (grabbed.Spawned) grabbed.DeSpawn();
                    if (p.inventory != null && p.inventory.innerContainer.TryAdd(grabbed)) taken += n;
                    else if (!grabbed.Destroyed) GenPlace.TryPlaceThing(grabbed, c, map, ThingPlaceMode.Near);
                }
            }
            Faction enemy = Find.FactionManager.RandomEnemyFaction(false, false, false, TechLevel.Undefined);
            if (enemy == null) return;
            if (p.jobs != null) p.jobs.StopAll();
            p.SetFaction(enemy);
            LordMaker.MakeNewLord(enemy, new LordJob_ExitMapBest(LocomotionUrgency.Sprint, false, true), map, new List<Pawn> { p });
            Find.LetterStack.ReceiveLetter("Robbed at the bar", p.LabelShort + " finished their plate at " + bar.Label + ", then " + (taken > 0 ? "swept up " + taken + " silver from beside the bar" : "ran without paying a coin") + " and ran for it.\n\nThey are making for the edge of the map. Down them and " + (taken > 0 ? "the silver is in their pockets." : "they can answer for it.") + "\n\nA drafted colonist near the bar stops a robbery before it starts.", LetterDefOf.ThreatSmall, new LookTargets(p));
        }

        static void Snap(Building_SushiBar bar, Pawn p)
        {
            if (p.mindState == null || p.mindState.mentalStateHandler == null) return;
            if (p.jobs != null) p.jobs.StopAll();
            if (!p.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Berserk, "the night at the bar", true, false, false, null, false, false, false)) return;
            Find.LetterStack.ReceiveLetter("A psychopath at the bar", p.LabelShort + ", who came in off the night road to " + bar.Label + ", has gone berserk at the bar.\n\nThe night trade pays well for a reason. A drafted colonist near the bar halves the chance of this.", LetterDefOf.ThreatBig, new LookTargets(p));
        }
    }
}
