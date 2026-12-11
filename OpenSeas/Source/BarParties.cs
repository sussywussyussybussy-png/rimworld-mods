// VARIED PARTIES, TAKEAWAY AND DELIVERY ORDERS for the sushi bar.
//
// VARIED PARTIES (BarParties.Arrive, from Building_SushiBar.Invite). A bar no longer asks the game for its own
// visitor group (which, at the default points, is nearly always about three people). It makes the party itself,
// from the faction Invite was asked for (or a friendly one picked here), and gives them one visiting lord:
//   a lone diner (1)       a couple (2; lovers or spouses when they can be paired, else two friends)
//   a family (2 adults and 1-3 children, only where children can be made)
//   friends (3-5)          a work crew (3-6)        elders (2-3 old people)
//   a celebration (6-8; rare, and only for a bar of some name)
// Which kind comes is weighted by the hour (BarHours: lunch brings crews and lone diners, evening couples, friends
// and families, the afternoon elders) and by the bar's reputation (a famous bar draws bigger parties). A banquet
// calls a celebration; a wedding, friends. Under the sea UnderwaterGuests stays in charge (Invite asks it first).
// If a party cannot be made, Invite falls back to the game's own visitor group as before.
//
// SITTING TOGETHER (PartySitTogether, from Seat). When one of a party sits down, the others who have not eaten
// take the free seats beside them (up to three, within three seats), as the couple does in SEATS FOR TWO. Nobody
// jumps the queue: a party member who is not queueing is only seated so while nobody is. PartyOf(p) gives the
// party a pawn came with (those of its lord who are guests on the map): a table can use it to seat them as one.
//
// TAKEAWAY (Takeaways, from BarTick). When every seat is taken and three or more queue, now and then the newest in
// the queue gives up the wait and asks for a plate to go. And visitors passing through (a trader's people, the
// export courier, anyone leaving the map) who have not eaten here may stop for one. They walk to the bar, the host
// hands over a plate from the stock ring (into their pack), they pay a little less than a seated diner (85%), and
// go. The bar's pane counts takeaways today and in all.
//
// DELIVERY ORDERS (Deliveries, from BarTick; the "Send the delivery" button). Now and then (every five to nine
// days, reputation 15 and up, not under the sea) a friendly settlement within ten tiles writes asking for some
// plates (three to ten, of one style or of anything) within one or two days. Their runner comes for them before
// then; if the plates are in the stock ring when the runner gets there, they are taken and paid for. Or the button
// sends them as soon as there are enough. Pay is by the plates' worth, quality and freshness. Short: paid for what
// was there, and a little goodwill lost. Late or nothing at all: a little more goodwill lost. Separate from EXPORT
// ORDERS (bottled goods, a week, one at a time) - this is cooked food, quick.
//
// Saved in BarPartiesGame (a GameComponent), one PartyBook per bar, by the bar's id. Old saves start with none.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Text;
using LudeonTK;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace OpenSeas
{
    // What one bar remembers of its takeaways and its delivery order.
    public class PartyBook : IExposable
    {
        public int bar = -1;                    // the bar's thingIDNumber
        public int awayDay = -1, awayToday, awayTotal;
        // the delivery order
        public Faction who;
        public string place = "";
        public int count, style = -1, until = -1, runnerAt = -1, runnerUntil = -1, runnerTries, nextOrder = -1;
        public Pawn runner;
        public int delivered, missed;

        public bool OrderOn { get { return count > 0 && until > 0; } }

        public void Clear()
        {
            who = null; place = ""; count = 0; style = -1; until = -1; runnerAt = -1; runnerUntil = -1; runnerTries = 0; runner = null;
        }

        public void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving && runner != null && (runner.Dead || runner.Destroyed || !runner.Spawned)) runner = null;
            if (Scribe.mode == LoadSaveMode.Saving && who != null && who.defeated) who = null;
            Scribe_Values.Look(ref bar, "bar", -1);
            Scribe_Values.Look(ref awayDay, "awayDay", -1);
            Scribe_Values.Look(ref awayToday, "awayToday");
            Scribe_Values.Look(ref awayTotal, "awayTotal");
            Scribe_References.Look(ref who, "who");
            Scribe_Values.Look(ref place, "place", "");
            Scribe_Values.Look(ref count, "count");
            Scribe_Values.Look(ref style, "style", -1);
            Scribe_Values.Look(ref until, "until", -1);
            Scribe_Values.Look(ref runnerAt, "runnerAt", -1);
            Scribe_Values.Look(ref runnerUntil, "runnerUntil", -1);
            Scribe_Values.Look(ref runnerTries, "runnerTries");
            Scribe_Values.Look(ref nextOrder, "nextOrder", -1);
            Scribe_References.Look(ref runner, "runner");
            Scribe_Values.Look(ref delivered, "delivered");
            Scribe_Values.Look(ref missed, "missed");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (place == null) place = "";
                if (count > 0 && who == null) Clear();
            }
        }
    }

    public class BarPartiesGame : GameComponent
    {
        public List<PartyBook> books = new List<PartyBook>();

        public BarPartiesGame(Game game) { }

        public static BarPartiesGame Get { get { return Current.Game == null ? null : Current.Game.GetComponent<BarPartiesGame>(); } }

        public PartyBook For(Building_SushiBar b)
        {
            if (b == null) return null;
            if (books == null) books = new List<PartyBook>();
            for (int i = 0; i < books.Count; i++) if (books[i] != null && books[i].bar == b.thingIDNumber) return books[i];
            var book = new PartyBook { bar = b.thingIDNumber };
            books.Add(book);
            while (books.Count > 40) books.RemoveAt(0);
            return book;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref books, "osPartyBooks", LookMode.Deep);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (books == null) books = new List<PartyBook>();
                books.RemoveAll(delegate(PartyBook b) { return b == null; });
            }
        }
    }

    public static class BarParties
    {
        public const int Lone = 0, Couple = 1, Family = 2, Friends = 3, Crew = 4, Elders = 5, Celebration = 6, Concert = 7, Kinds = 8;
        public static readonly string[] KindNames = { "a lone diner", "a couple", "a family", "friends", "a work crew", "elders", "a celebration", "concertgoers" };

        // weights by BarHours band: dawn, lunch, afternoon, evening, night
        static readonly float[][] weights =
        {
            new[] { 3f, 3f, 2.5f, 1.5f, 1f },       // lone (the night trade brings its own strangers)
            new[] { 0.5f, 1f, 2f, 4f, 2.5f },       // couple
            new[] { 0.2f, 1f, 2.5f, 3f, 0f },       // family
            new[] { 0.5f, 1.5f, 2f, 4f, 2f },       // friends
            new[] { 3f, 5f, 1f, 0.5f, 0.3f },       // work crew
            new[] { 1.5f, 1f, 3f, 1f, 0.1f },       // elders
            new[] { 0f, 0.1f, 0.3f, 1f, 0.4f },     // celebration
            new[] { 0f, 0.2f, 0.6f, 2.5f, 1.5f },   // concertgoers (round 1292): only to a bar with a music stage (BarStage.cs)
        };

        static readonly string[] numbers = { "no", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten" };
        static string Number(int n) { return n >= 0 && n < numbers.Length ? numbers[n] : n.ToString(); }
        static string Cap(string s) { return s.NullOrEmpty() ? s : char.ToUpperInvariant(s[0]) + s.Substring(1); }

        // ---- the party a pawn came with: the guests on the map who share its lord (itself first).
        public static List<Pawn> PartyOf(Pawn p)
        {
            var list = new List<Pawn>();
            if (p == null) return list;
            list.Add(p);
            Lord lord = p.Spawned ? p.GetLord() : null;
            if (lord == null || lord.ownedPawns == null) return list;
            for (int i = 0; i < lord.ownedPawns.Count; i++)
            {
                Pawn o = lord.ownedPawns[i];
                if (o == null || o == p || !o.Spawned || o.Map != p.Map || !BarMap.IsGuest(o)) continue;
                list.Add(o);
            }
            return list;
        }

        // ---- which kind of party, now
        static bool ChildrenOk(Faction f)
        {
            try
            {
                if (!ModsConfig.BiotechActive || Find.Storyteller == null || Find.Storyteller.difficulty == null || !Find.Storyteller.difficulty.ChildrenAllowed) return false;
                PawnKindDef k = ChildKind(f);
                return k != null && k.RaceProps != null && k.RaceProps.Humanlike;
            }
            catch (Exception) { return false; }
        }

        public static int PickKind(Building_SushiBar bar, Faction f, bool big)
        {
            if (bar.BanquetOn) return Celebration;
            if (bar.WeddingNow) return Friends;
            if (big) return Rand.Chance(bar.reputation >= 30f ? 0.4f : 0.15f) ? Celebration : Friends;
            int band = BarHours.Now(bar);
            float r = Mathf.Clamp01(bar.reputation / 100f);
            bool kids = ChildrenOk(f);
            var w = new float[Kinds];
            for (int k = 0; k < Kinds; k++) w[k] = weights[k][Mathf.Clamp(band, 0, BarHours.Count - 1)];
            w[Lone] *= 1.3f - 0.6f * r;
            w[Friends] *= 0.7f + 0.6f * r;
            w[Family] *= kids ? 0.7f + 0.6f * r : 0f;
            w[Celebration] *= bar.reputation < 30f ? 0f : 0.5f + 1.5f * r;
            if (bar.FestivalNow) { w[Friends] *= 2f; w[Family] *= 2f; w[Celebration] *= 2f; }
            w[Concert] *= bar.Stage() == null ? 0f : bar.musician != null ? 1f + 0.4f * Mathf.Min(bar.band.Count, 3) : 0.4f;
            float sum = 0f;
            for (int k = 0; k < Kinds; k++) sum += w[k];
            if (sum <= 0f) return Friends;
            float roll = Rand.Value * sum;
            for (int k = 0; k < Kinds; k++) { if (roll < w[k]) return k; roll -= w[k]; }
            return Friends;
        }

        // ---- who sends them
        static bool Friendly(Faction f)
        {
            return f != null && !f.IsPlayer && !f.defeated && f.def != null && f.def.humanlikeFaction && !f.HostileTo(Faction.OfPlayer);
        }

        static Faction PickFaction()
        {
            var fs = new List<Faction>();
            foreach (Faction f in Find.FactionManager.AllFactionsVisible)
                if (Friendly(f) && !f.Hidden && !f.temporary && Kinds_(f).Count > 0) fs.Add(f);
            if (fs.Count == 0) return null;
            return fs.RandomElementByWeight(delegate(Faction f) { return 1f + Mathf.Max(0, f.PlayerGoodwill) / 50f; });
        }

        static readonly Dictionary<FactionDef, List<PawnKindDef>> kindCache = new Dictionary<FactionDef, List<PawnKindDef>>();

        // The faction's ordinary visiting people: its peaceful groups' kinds, else its basic member.
        static List<PawnKindDef> Kinds_(Faction f)
        {
            List<PawnKindDef> list;
            if (kindCache.TryGetValue(f.def, out list)) return list;
            list = new List<PawnKindDef>();
            try
            {
                if (f.def.pawnGroupMakers != null)
                    for (int i = 0; i < f.def.pawnGroupMakers.Count; i++)
                    {
                        PawnGroupMaker m = f.def.pawnGroupMakers[i];
                        if (m == null || m.kindDef != PawnGroupKindDefOf.Peaceful || m.options == null) continue;
                        for (int k = 0; k < m.options.Count; k++)
                        {
                            PawnKindDef kd = m.options[k] == null ? null : m.options[k].kind;
                            if (kd != null && kd.RaceProps != null && kd.RaceProps.Humanlike && !kd.factionLeader && !list.Contains(kd)) list.Add(kd);
                        }
                    }
                if (list.Count == 0 && f.def.basicMemberKind != null && f.def.basicMemberKind.RaceProps != null && f.def.basicMemberKind.RaceProps.Humanlike) list.Add(f.def.basicMemberKind);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the kinds of people a party is made of: " + e, 81234001); }
            kindCache[f.def] = list;
            return list;
        }

        static PawnKindDef AdultKind(Faction f)
        {
            List<PawnKindDef> list = Kinds_(f);
            if (list.Count > 0) return list.RandomElement();
            return f.RandomPawnKind();
        }

        static PawnKindDef ChildKind(Faction f)
        {
            if (f.def.basicMemberKind != null) return f.def.basicMemberKind;
            List<PawnKindDef> list = Kinds_(f);
            return list.Count > 0 ? list[0] : null;
        }

        static float Life(PawnKindDef k)
        {
            float le = k != null && k.RaceProps != null ? k.RaceProps.lifeExpectancy : 80f;
            return le > 10f ? le : 80f;
        }

        // One person. age < 0: any adult; stage Child: a child. Null if none could be made.
        static Pawn Make(PawnKindDef kind, Faction f, float age, Gender gender, bool child)
        {
            if (kind == null) return null;
            try
            {
                Gender? g = gender == Gender.None ? (Gender?)null : gender;
                float? fixedAge = age > 0f ? (float?)age : null;
                var req = new PawnGenerationRequest(kind, f, PawnGenerationContext.NonPlayer, -1, forceGenerateNewPawn: true, canGeneratePawnRelations: false,
                    fixedBiologicalAge: fixedAge, fixedGender: g, developmentalStages: child ? DevelopmentalStage.Child : DevelopmentalStage.Adult);
                Pawn p = PawnGenerator.GeneratePawn(req);
                if (p == null) return null;
                if (p.RaceProps == null || !p.RaceProps.Humanlike || (child && p.DevelopmentalStage != DevelopmentalStage.Child)) { Discard(p); return null; }
                return p;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] making a diner for a party: " + e, 81234002); return null; }
        }

        static void Discard(Pawn p)
        {
            try { if (p != null && !p.Spawned && !p.Destroyed) Find.WorldPawns.PassToWorld(p, PawnDiscardDecideMode.Discard); }
            catch (Exception) { }
        }

        static Gender Other(Pawn p)
        {
            if (p == null) return Gender.None;
            if (p.gender == Gender.Male) return Rand.Chance(0.88f) ? Gender.Female : Gender.Male;
            if (p.gender == Gender.Female) return Rand.Chance(0.88f) ? Gender.Male : Gender.Female;
            return Gender.None;
        }

        static float AgeOf(Pawn p) { return p != null && p.ageTracker != null ? p.ageTracker.AgeBiologicalYearsFloat : 30f; }

        static bool Pair(Pawn a, Pawn b, bool married)
        {
            try
            {
                if (a == null || b == null || a.relations == null || b.relations == null) return false;
                a.relations.AddDirectRelation(married ? PawnRelationDefOf.Spouse : PawnRelationDefOf.Lover, b);
                if (married) SameLast(b, a);
                return true;
            }
            catch (Exception) { return false; }
        }

        static void SameLast(Pawn p, Pawn from)
        {
            try
            {
                NameTriple pn = p.Name as NameTriple, fn = from.Name as NameTriple;
                if (pn != null && fn != null) p.Name = new NameTriple(pn.First, pn.Nick, fn.Last);
            }
            catch (Exception) { }
        }

        // Makes the people of one party. kind may change (no children made: a couple; no pairing: two friends).
        static List<Pawn> MakeParty(Faction f, ref int kind, out bool paired)
        {
            paired = false;
            var party = new List<Pawn>();
            if (kind == Lone)
            {
                Pawn p = Make(AdultKind(f), f, -1f, Gender.None, false);
                if (p != null) party.Add(p);
                return party;
            }
            if (kind == Couple || kind == Family)
            {
                PawnKindDef k = AdultKind(f);
                float le = Life(k);
                float age = kind == Family ? Rand.Range(25f, 45f) * le / 80f : -1f;
                Pawn a = Make(k, f, age, Gender.None, false);
                if (a == null) return party;
                party.Add(a);
                float age2 = Mathf.Max(18f * le / 80f, AgeOf(a) + Rand.Range(-5f, 5f));
                Pawn b = Make(AdultKind(f), f, age2, kind == Family ? (a.gender == Gender.Male ? Gender.Female : a.gender == Gender.Female ? Gender.Male : Gender.None) : Other(a), false);
                if (b != null) party.Add(b);
                if (b != null && (kind == Family || Rand.Chance(0.8f))) paired = Pair(a, b, kind == Family ? Rand.Chance(0.8f) : Rand.Chance(0.4f));
                if (kind == Family)
                {
                    int kids = Rand.RangeInclusive(1, 3);
                    PawnKindDef ck = ChildKind(f);
                    for (int i = 0; i < kids; i++)
                    {
                        Pawn c = Make(ck, f, -1f, Gender.None, true);
                        if (c == null) break;
                        try
                        {
                            if (c.relations != null)
                            {
                                c.relations.AddDirectRelation(PawnRelationDefOf.Parent, a);
                                if (b != null && paired) c.relations.AddDirectRelation(PawnRelationDefOf.Parent, b);
                            }
                            SameLast(c, a);
                        }
                        catch (Exception) { }
                        party.Add(c);
                    }
                    if (party.Count <= 2) kind = Couple;
                }
                return party;
            }
            int n = kind == Friends ? Rand.RangeInclusive(3, 5) : kind == Crew ? Rand.RangeInclusive(3, 6) : kind == Elders ? Rand.RangeInclusive(2, 3) : kind == Concert ? Rand.RangeInclusive(2, 4) : Rand.RangeInclusive(6, 8);
            for (int i = 0; i < n; i++)
            {
                PawnKindDef k = AdultKind(f);
                float age = kind == Elders ? Life(k) * Rand.Range(0.78f, 0.98f) : kind == Crew ? Rand.Range(20f, 50f) * Life(k) / 80f : -1f;
                Pawn p = Make(k, f, age, Gender.None, false);
                if (p != null) party.Add(p);
            }
            // a celebration may bring a child or two along, where there can be children
            if (kind == Celebration && ChildrenOk(f) && Rand.Chance(0.5f))
            {
                Pawn c = Make(ChildKind(f), f, -1f, Gender.None, true);
                if (c != null) party.Add(c);
            }
            return party;
        }

        static string Arrival(int kind, int n, bool paired, Faction f, Building_SushiBar bar)
        {
            string from = " from " + f.Name;
            string at = bar.Label;
            switch (kind)
            {
                case Lone: return "A lone diner" + from + " has come to eat at " + at + ".";
                case Couple: return paired ? "A couple" + from + " has come to eat at " + at + "." : "Two friends" + from + " have come to eat at " + at + ".";
                case Family: return "A family of " + Number(n) + from + " has come to eat at " + at + ".";
                case Crew: return "A work crew of " + Number(n) + from + " has come " + (BarHours.Now(bar) == BarHours.Lunch ? "for lunch" : "to eat") + " at " + at + ".";
                case Elders: return Cap(Number(n)) + " elders" + from + " have come to eat at " + at + ".";
                case Celebration: return "A party of " + Number(n) + from + " has come to celebrate at " + at + ".";
                case Concert: return Cap(Number(n)) + " concertgoers" + from + " have come to " + at + " for the music on its stage" + (bar.stagePlayersNow > 0 ? ", and it is playing." : ", and the stage is quiet: they will want somebody playing on it before their plates come.");
                default: return Cap(Number(n)) + " friends" + from + " have come to eat at " + at + ".";
            }
        }

        static bool EntryCell(Map map, IntVec3 goal, out IntVec3 edge)
        {
            TraverseParms walk = TraverseParms.For(TraverseMode.PassDoors);
            if (RCellFinder.TryFindRandomPawnEntryCell(out edge, map, CellFinder.EdgeRoadChance_Neutral) && map.reachability.CanReach(edge, goal, PathEndMode.OnCell, walk)) return true;
            return CellFinder.TryFindRandomEdgeCellWith(delegate(IntVec3 c) { return c.Standable(map) && !c.Fogged(map) && map.reachability.CanReach(c, goal, PathEndMode.OnCell, walk); }, map, CellFinder.EdgeRoadChance_Neutral, out edge);
        }

        // ---- the hook in Invite. True if a party is on its way; false to let the game send its own visitors.
        public static bool Arrive(Building_SushiBar bar, Faction from)
        {
            return Arrive(bar, from, -1);
        }

        public static bool Arrive(Building_SushiBar bar, Faction from, int forceKind)
        {
            try
            {
                if (bar == null || !bar.Spawned) return false;
                Map map = bar.Map;
                Faction f = Friendly(from) && Kinds_(from).Count > 0 ? from : PickFaction();
                if (f == null) return false;
                IntVec3 goal = bar.InteractionCell;
                IntVec3 edge;
                if (!EntryCell(map, goal, out edge)) return false;
                int kind = forceKind >= 0 && forceKind < Kinds ? forceKind : PickKind(bar, f, bar.talkBig && from == null);
                if (kind == Family && !ChildrenOk(f)) kind = Couple;
                bool paired;
                List<Pawn> party = MakeParty(f, ref kind, out paired);
                if (party.Count == 0) return false;
                if (kind == Couple && party.Count == 1) kind = Lone;
                var spawned = new List<Pawn>();
                for (int i = 0; i < party.Count; i++)
                {
                    try
                    {
                        IntVec3 at = CellFinder.RandomClosewalkCellNear(edge, map, 4);
                        GenSpawn.Spawn(party[i], at, map);
                        spawned.Add(party[i]);
                    }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] bringing a party onto the map: " + e, 81234003); Discard(party[i]); }
                }
                if (spawned.Count == 0) return false;
                int? stay = null;
                if (kind == Lone) stay = Rand.Range(7000, 12000);
                else if (kind == Crew) stay = Rand.Range(6000, 9000);
                LordMaker.MakeNewLord(f, new LordJob_VisitColony(f, goal, stay), map, spawned);
                if (kind == Concert) for (int i = 0; i < spawned.Count; i++) bar.concertgoers.Add(spawned[i].thingIDNumber);      // THE CONCERTGOERS (BarStage.cs)
                Messages.Message(Arrival(kind, spawned.Count, paired, f, bar), new LookTargets(spawned[0]), MessageTypeDefOf.PositiveEvent, false);
                return true;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a party for the bar: " + e, 81234004); }
            return false;
        }
    }

    public partial class BarMap
    {
        // Has this pawn eaten (or had a plate to go) at a bar on this map lately?
        public bool AteLately(Pawn p)
        {
            if (p == null) return false;
            int last;
            return dined.TryGetValue(p.thingIDNumber, out last) && Find.TickManager.TicksGame - last < Again;
        }
    }

    public partial class Building_SushiBar
    {
        // ================================================================ SITTING TOGETHER
        static bool partySeating;

        bool PartySeatOk(int j, Pawn who, int now)
        {
            if (j < 0 || j >= SeatCount || !SeatFree(j)) return false;
            if (j == 0 && CornerOn) return false;
            if (heldUntil > now && j == SeatCount - 1 && !BanquetOn) return false;
            if (j == SeatCount - 1 && !BanquetOn && !WeddingNow && HouseSeatKept) return false;
            if (j == SeatCount - 1 && WhaleStoolKept) return false;
            return who.CanReach(SeatCell(j), PathEndMode.OnCell, Danger.Some);
        }

        // One of a party has just sat at seat i: the rest who have not eaten sit beside them, if there is room.
        void PartySitTogether(Pawn guest, int i)
        {
            if (partySeating || guest == null || !Spawned || Critic.Is(guest)) return;
            if (Regulars.OtherHalf(guest) != null) return;          // SEATS FOR TWO seats the couple itself
            List<Pawn> party = BarParties.PartyOf(guest);
            if (party.Count < 2) return;
            int now = Find.TickManager.TicksGame;
            BarMap bm = BarMap.Of(Map);
            partySeating = true;
            try
            {
                int joined = 0;
                for (int m = 1; m < party.Count && joined < 3; m++)
                {
                    Pawn o = party[m];
                    if (o.jobs == null || o.jobs.curDriver is JobDriver_DineAtBar || seats.Contains(o) || bm.AteLately(o) || Taking(o)) continue;
                    if (Regulars.OtherHalf(o) != null || Critic.Is(o)) continue;
                    int inQueue = queue.IndexOf(o);
                    if (inQueue < 0 && queue.Count > 0) continue;        // nobody jumps the queue
                    int seat = -1;
                    for (int d = 1; d <= 3 && seat < 0; d++)
                    {
                        if (PartySeatOk(i + d, o, now)) seat = i + d;
                        else if (PartySeatOk(i - d, o, now)) seat = i - d;
                    }
                    if (seat < 0) break;
                    if (inQueue >= 0) { queue.RemoveAt(inQueue); if (inQueue < queued.Count) queued.RemoveAt(inQueue); }
                    Seat(o, seat);
                    if (seats.Count > seat && seats[seat] == o)
                    {
                        joined++;
                        MoteMaker.ThrowText(o.DrawPos, Map, "Sits with their party", new Color(0.85f, 0.95f, 1f), 3f);
                    }
                }
            }
            finally { partySeating = false; }
        }

        // ================================================================ TAKEAWAY
        public const float TakeawayPrice = 0.85f;      // of what the plate would cost seated

        class Takeout { public Pawn p; public IntVec3 spot; public int since; }
        List<Takeout> takeouts = new List<Takeout>();

        PartyBook Book { get { BarPartiesGame g = BarPartiesGame.Get; return g == null ? null : g.For(this); } }

        public int TakeawaysToday
        {
            get { PartyBook b = Book; return b == null || b.awayDay != GenDate.DaysPassed ? 0 : b.awayToday; }
        }

        bool TakeawayOpen { get { return Spawned && open && Hours && HostAvailable && !BanquetOn && !WeddingNow; } }

        bool Passing(Pawn p, PartyBook book)
        {
            if (p == courier || p == lastCourier) return true;
            Lord lord = p.GetLord();
            if (lord == null) return false;
            if (lord.LordJob is LordJob_TradeWithColony) return true;
            return Leaving(p);
        }

        static bool Leaving(Pawn p)
        {
            Lord lord = p.GetLord();
            return lord != null && lord.CurLordToil != null && lord.CurLordToil.GetType().Name.Contains("Exit");
        }

        bool Taking(Pawn p)
        {
            for (int i = 0; i < takeouts.Count; i++) if (takeouts[i].p == p) return true;
            return false;
        }

        void Takeaways(int now)
        {
            if (takeouts == null) takeouts = new List<Takeout>();
            PartyBook book = Book;
            if (book == null) return;
            // those on their way to the bar for a plate
            for (int i = takeouts.Count - 1; i >= 0; i--)
            {
                Takeout t = takeouts[i];
                Pawn p = t.p;
                if (p == null || p.Dead || !p.Spawned || p.Map != Map || p.Downed || !TakeawayOpen || now - t.since > 3000) { takeouts.RemoveAt(i); continue; }
                if (!p.Position.InHorDistOf(t.spot, 2.9f) && !p.Position.InHorDistOf(InteractionCell, 3.9f)) continue;
                takeouts.RemoveAt(i);
                HandOver(p, book);
            }
            if (!TakeawayOpen || takeouts.Count >= 2) return;
            List<Thing> stock = Stock();
            if (stock.Count == 0) return;
            // a long queue and no seat: the newest in it asks for a plate to go
            int free = 0;
            for (int i = 0; i < SeatCount; i++) if (SeatFree(i)) free++;
            if (free == 0 && queue.Count >= 3 && Rand.Chance(0.15f))
            {
                for (int q = queue.Count - 1; q >= 0; q--)
                {
                    Pawn p = queue[q];
                    if (p == null || Regulars.Gold(p) || !BarMap.IsGuest(p)) continue;
                    queue.RemoveAt(q); if (q < queued.Count) queued.RemoveAt(q);
                    MoteMaker.ThrowText(p.DrawPos, Map, "A plate to go, then", new Color(0.85f, 0.95f, 1f), 3.5f);
                    StartTakeout(p, now);
                    return;
                }
            }
            // somebody passing through
            float rep = 0.5f + reputation / 100f;
            BarMap bm = BarMap.Of(Map);
            IReadOnlyList<Pawn> all = Map.mapPawns.AllPawnsSpawned;
            Pawn pick = null;
            for (int i = 0; i < all.Count && pick == null; i++)
            {
                Pawn p = all[i];
                if (!BarMap.IsGuest(p) || p.jobs == null || p.jobs.curDriver is JobDriver_DineAtBar) continue;
                if (seats.Contains(p) || queue.Contains(p) || Taking(p) || bm.AteLately(p)) continue;
                if (p.DevelopmentalStage != DevelopmentalStage.Adult) continue;
                if (book.runner == p) continue;
                if (!Passing(p, book)) continue;
                if (!p.Position.InHorDistOf(Position, 45f)) continue;
                float chance = (Leaving(p) ? 0.03f : 0.004f) * rep;
                if (!Rand.Chance(chance)) continue;
                if (!p.CanReach(InteractionCell, PathEndMode.Touch, Danger.Some)) continue;
                pick = p;
            }
            if (pick != null)
            {
                MoteMaker.ThrowText(pick.DrawPos, Map, "Stops for a plate to go", new Color(0.85f, 0.95f, 1f), 3.5f);
                StartTakeout(pick, now);
            }
        }

        void StartTakeout(Pawn p, int now)
        {
            if (p == null || !p.Spawned) return;
            IntVec3 front = SeatCell(SeatCount / 2);
            if (!front.IsValid) front = InteractionCell;
            Map map = Map;
            IntVec3 spot;
            if (!CellFinder.TryFindRandomCellNear(front, map, 3, delegate(IntVec3 c)
                {
                    if (!c.Standable(map) || c == InteractionCell) return false;
                    for (int s = 0; s < SeatCount; s++) if (c == SeatCell(s)) return false;
                    return p.CanReach(c, PathEndMode.OnCell, Danger.Some);
                }, out spot)) spot = front;
            takeouts.Add(new Takeout { p = p, spot = spot, since = now });
            if (p.Position.InHorDistOf(spot, 2.9f)) return;      // they are there already
            try
            {
                Job go = JobMaker.MakeJob(JobDefOf.Goto, spot);
                go.locomotionUrgency = LocomotionUrgency.Walk;
                go.expiryInterval = 2500;
                p.jobs.StartJob(go, JobCondition.InterruptForced, null, false, true);
                Job wait = JobMaker.MakeJob(JobDefOf.Wait, spot);
                wait.expiryInterval = 600;
                if (p.jobs.jobQueue != null) p.jobs.jobQueue.EnqueueFirst(wait);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a visitor walking over for a plate to go: " + e, 81234021); }
        }

        Thing TakeawayPlate(Pawn p, List<Thing> stock)
        {
            int purse = Diners.Purse(p), taste = Diners.Taste(p);
            var ok = new List<Thing>();
            for (int i = 0; i < stock.Count; i++)
            {
                Thing t = stock[i];
                if (t == null || t.Destroyed || !t.Spawned || !t.def.IsIngestible) continue;
                if (spoken != null && spoken.Contains(t)) continue;           // pointed at by somebody seated
                if (wantDef != null && t.def == wantDef) continue;            // kept for the special request
                ok.Add(t);
            }
            if (ok.Count == 0) return null;
            if (purse == Diners.Pauper)
            {
                Thing cheap = ok[0];
                for (int i = 1; i < ok.Count; i++) if (ok[i].MarketValue < cheap.MarketValue) cheap = ok[i];
                return cheap;
            }
            if (taste != Diners.Any)
            {
                var liked = ok.FindAll(delegate(Thing t) { return Diners.StyleOf(t.def) == taste; });
                if (liked.Count > 0) return liked.RandomElement();
            }
            return ok.RandomElement();
        }

        void HandOver(Pawn p, PartyBook book)
        {
            if (!TakeawayOpen) return;
            Thing plate = TakeawayPlate(p, Stock());
            if (plate == null) { MoteMaker.ThrowText(p.DrawPos, Map, "Nothing to take away", new Color(1f, 0.8f, 0.7f), 3f); return; }
            int purse = Diners.Purse(p);
            float value = plate.MarketValue;
            int price = Mathf.Max(1, Mathf.RoundToInt(value * (1.1f + 0.9f * reputation / 100f) * PriceNow * HourPrice * Diners.PriceFactor(purse) * TakeawayPrice));
            ThingDef def = plate.def;
            UseNote(plate);
            Thing box = plate.stackCount > 1 ? plate.SplitOff(1) : plate;
            if (box.Spawned) box.DeSpawn();
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(box)) { if (!box.Destroyed) box.Destroy(DestroyMode.Vanish); }
            Pay(price);
            try { Sold(def, Diners.StyleOf(def), true); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a takeaway in the ledger: " + e, 81234022); }
            BarMap.Of(Map).Dined(p);
            if (book.awayDay != GenDate.DaysPassed) { book.awayDay = GenDate.DaysPassed; book.awayToday = 0; }
            book.awayToday++; book.awayTotal++;
            MoteMaker.ThrowText(p.DrawPos, Map, def.LabelCap + " to go, " + price + " silver", new Color(1f, 0.93f, 0.7f), 3.5f);
        }

        // ================================================================ DELIVERY ORDERS
        public const float DeliveryTiles = 10f;
        static readonly string[] deliveryLabels = { "plates of whatever the kitchen has", "plates of raw fish", "fried plates", "grilled plates", "bowls of stew", "grand plates" };

        static string DeliveryWhat(PartyBook b) { return b.count + " " + deliveryLabels[Mathf.Clamp(b.style < 0 ? 0 : b.style, 0, deliveryLabels.Length - 1)]; }

        static string Span(int ticks)
        {
            float h = Mathf.Max(0, ticks) / 2500f;
            return h < 24f ? Mathf.Max(1, Mathf.RoundToInt(h)) + " hours" : (h / 24f).ToString("0.#") + " days";
        }

        bool DeliveryFits(Thing t, PartyBook b)
        {
            if (t == null || t.Destroyed || !t.Spawned || t.def == null || !Dishes.IsDish(t.def) || t.def.defName == CakeName) return false;
            if (spoken != null && spoken.Contains(t)) return false;
            if (wantDef != null && t.def == wantDef) return false;
            int s = Diners.StyleOf(t.def);
            if (b.style <= 0) return s != Diners.Grand;
            return s == b.style;
        }

        List<Thing> DeliveryPlates(PartyBook b)
        {
            var list = new List<Thing>();
            List<Thing> stock = Stock();
            for (int i = 0; i < stock.Count; i++) if (DeliveryFits(stock[i], b)) list.Add(stock[i]);
            // the freshest first
            list.Sort(delegate(Thing x, Thing y) { return FishTiers.Freshness(y).CompareTo(FishTiers.Freshness(x)); });
            return list;
        }

        int DeliveryReady(PartyBook b)
        {
            int n = 0;
            List<Thing> l = DeliveryPlates(b);
            for (int i = 0; i < l.Count; i++) n += l[i].stackCount;
            return n;
        }

        static float PlatePay(Thing t)
        {
            QualityCategory q;
            float qf = t.TryGetQuality(out q) ? 0.8f + 0.1f * (int)q : 1f;
            float fresh = FishTiers.Freshness(t);
            return t.def.BaseMarketValue * qf * (0.5f + 0.5f * fresh) * 1.3f;
        }

        void Deliveries(int now)
        {
            PartyBook b = Book;
            if (b == null || !Spawned) return;
            if (b.OrderOn)
            {
                if (b.who == null || b.who.defeated || b.who.HostileTo(Faction.OfPlayer))
                {
                    Messages.Message("The delivery order from " + b.place + " has been called off.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                    b.Clear();
                    return;
                }
                if (b.runner != null)
                {
                    Pawn r = b.runner;
                    if (r.Dead || !r.Spawned || r.Map != Map || r.Downed || now > b.runnerUntil)
                    {
                        b.runner = null;
                        if (b.runnerTries < 2 && now + 2500 < b.until) b.runnerAt = now + 2500; else b.runnerAt = -1;
                    }
                    else if (r.Position.InHorDistOf(Position, StockRadius))
                    {
                        b.runner = null;
                        SendDelivery(b, r);
                        return;
                    }
                }
                else if (b.runnerAt > 0 && now >= b.runnerAt)
                {
                    b.runnerAt = -1;
                    try { CallRunner(b, now); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] calling the delivery runner: " + e, 81234031); b.runner = null; }
                }
                if (now > b.until)
                {
                    int loss = 4;
                    try { b.who.TryAffectGoodwillWith(Faction.OfPlayer, -loss, false, false); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] goodwill for a late delivery: " + e, 81234032); }
                    Messages.Message("The delivery for " + b.place + " never came. " + b.who.Name + " is put out (goodwill -" + loss + ").", new LookTargets(this), MessageTypeDefOf.NegativeEvent, false);
                    b.missed++;
                    b.Clear();
                }
                return;
            }
            if (b.nextOrder < 0) { b.nextOrder = now + Rand.Range(3 * Day, 6 * Day); return; }
            if (now < b.nextOrder) return;
            b.nextOrder = now + Rand.Range(5 * Day, 9 * Day);
            if (!open || host == null || reputation < 15f || UnderwaterGuests.Applies(Map)) return;
            NewDelivery(b, now);
        }

        bool NewDelivery(PartyBook b, int now)
        {
            Settlement pick = null;
            var near = new List<Settlement>();
            var dist = new List<float>();
            foreach (Settlement s in Find.WorldObjects.Settlements)
            {
                try
                {
                    if (s == null || s.Faction == null || s.Faction.IsPlayer || s.Faction.defeated || s.Faction.def == null || !s.Faction.def.humanlikeFaction || s.Faction.HostileTo(Faction.OfPlayer)) continue;
                    float d = Find.WorldGrid.ApproxDistanceInTiles(Map.Tile, s.Tile);
                    if (d > DeliveryTiles) continue;
                    near.Add(s); dist.Add(d);
                }
                catch (Exception) { }
            }
            if (near.Count == 0) return false;
            float sum = 0f;
            for (int i = 0; i < near.Count; i++) sum += 1f / (1f + dist[i]);
            float roll = Rand.Value * sum;
            for (int i = 0; i < near.Count && pick == null; i++) { float w = 1f / (1f + dist[i]); if (roll < w) pick = near[i]; else roll -= w; }
            if (pick == null) pick = near[near.Count - 1];
            // what they want: a style the bar does, or anything
            var styles = new List<int>();
            List<Thing> stock = Stock();
            for (int i = 0; i < stock.Count; i++) { int s = Diners.StyleOf(stock[i].def); if (s != Diners.Grand && s != Diners.Any && !styles.Contains(s)) styles.Add(s); }
            if (soldDefs != null) for (int i = 0; i < soldDefs.Count; i++) { int s = Diners.StyleOf(soldDefs[i]); if (s != Diners.Grand && s != Diners.Any && !styles.Contains(s)) styles.Add(s); }
            b.who = pick.Faction;
            b.place = pick.Label;
            b.style = styles.Count == 0 || Rand.Chance(0.3f) ? Diners.Any : styles.RandomElement();
            b.count = Mathf.Clamp(Rand.RangeInclusive(3, 6) + Mathf.RoundToInt(reputation / 25f), 3, 10);
            int window = Mathf.RoundToInt(Rand.Range(1f, 2f) * Day);
            b.until = now + window;
            b.runnerAt = now + Mathf.RoundToInt(window * Rand.Range(0.55f, 0.8f));
            b.runnerTries = 0; b.runner = null;
            Find.LetterStack.ReceiveLetter("A delivery order",
                b.place + " (" + b.who.Name + ") wants " + DeliveryWhat(b) + " from " + Label + " within " + Span(window) + ".\n\nKeep them in the bar's stock ring: their runner comes for them in about " + Span(b.runnerAt - now) + ". Or use Send the delivery once they are ready. Fresher, better plates pay more. A late or short order costs a little goodwill.",
                LetterDefOf.PositiveEvent, new LookTargets(this));
            return true;
        }

        bool CallRunner(PartyBook b, int now)
        {
            Faction f = b.who;
            if (f == null || f.defeated || f.HostileTo(Faction.OfPlayer) || f.def == null || !f.def.humanlikeFaction) return false;
            b.runnerTries++;
            PawnKindDef kind = f.def.basicMemberKind ?? f.RandomPawnKind();
            if (kind == null) return false;
            IntVec3 edge;
            if (!RCellFinder.TryFindRandomPawnEntryCell(out edge, Map, CellFinder.EdgeRoadChance_Neutral)) return false;
            if (!Map.reachability.CanReach(edge, InteractionCell, PathEndMode.OnCell, TraverseParms.For(TraverseMode.PassDoors))) return false;
            Pawn p = PawnGenerator.GeneratePawn(new PawnGenerationRequest(kind, f, PawnGenerationContext.NonPlayer, -1, forceGenerateNewPawn: true, developmentalStages: DevelopmentalStage.Adult));
            if (p == null) return false;
            GenSpawn.Spawn(p, edge, Map);
            LordMaker.MakeNewLord(f, new LordJob_VisitColony(f, InteractionCell), Map, new List<Pawn> { p });
            b.runner = p;
            b.runnerUntil = Mathf.Max(b.until, now + 2500 * 6);
            Messages.Message(p.LabelShort + " has come from " + b.place + " for the delivery. Keep the plates in " + Label + "'s ring.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            return true;
        }

        // Sends what there is (by their runner, or by the button when runner is null).
        void SendDelivery(PartyBook b, Pawn runner)
        {
            if (!b.OrderOn) return;
            List<Thing> plates = DeliveryPlates(b);
            int left = b.count;
            float pay = 0f;
            int sent = 0;
            for (int i = 0; i < plates.Count && left > 0; i++)
            {
                Thing t = plates[i];
                int take = Math.Min(left, t.stackCount);
                pay += PlatePay(t) * take;
                ThingDef def = t.def;
                UseNote(t);
                Thing gone = take >= t.stackCount ? t : t.SplitOff(take);
                if (!gone.Destroyed) gone.Destroy(DestroyMode.Vanish);
                for (int k = 0; k < take; k++)
                {
                    try { Sold(def, Diners.StyleOf(def), true); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a delivery in the ledger: " + e, 81234033); }
                }
                left -= take; sent += take;
            }
            Faction f = b.who;
            string place = b.place;
            int wanted = b.count;
            if (sent == 0)
            {
                int loss = 3;
                try { f.TryAffectGoodwillWith(Faction.OfPlayer, -loss, false, false); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] goodwill for an empty delivery: " + e, 81234034); }
                Messages.Message((runner == null ? "Nothing" : runner.LabelShort + " found nothing") + " ready for " + place + "'s delivery at " + Label + ". " + f.Name + " is put out (goodwill -" + loss + ").", new LookTargets(this), MessageTypeDefOf.NegativeEvent, false);
                b.missed++;
                b.Clear();
                return;
            }
            int silver = Mathf.Max(sent * 2, Mathf.RoundToInt(pay * (1f + reputation / 200f)));
            Pay(silver);
            b.Clear();
            if (sent < wanted)
            {
                int loss = 2;
                try { f.TryAffectGoodwillWith(Faction.OfPlayer, -loss, false, false); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] goodwill for a short delivery: " + e, 81234035); }
                b.missed++;
                Messages.Message("Only " + sent + " of " + wanted + " plates went to " + place + ", for " + silver + " silver. " + f.Name + " is put out (goodwill -" + loss + ").", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            b.delivered++;
            reputation = Mathf.Min(100f, reputation + 1f);
            try { f.TryAffectGoodwillWith(Faction.OfPlayer, 3, false, false); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] goodwill for a delivery: " + e, 81234036); }
            if (runner != null && runner.Spawned) MoteMaker.ThrowText(runner.DrawPos, Map, "Delivery collected", new Color(1f, 0.93f, 0.7f), 4f);
            Messages.Message(sent + " plates went to " + place + " from " + Label + ", for " + silver + " silver.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // ================================================================ HOOKS
        // From BarTick.
        void PartiesTick(int now)
        {
            try { Takeaways(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] takeaway at the bar: " + e, 81234023); takeouts = new List<Takeout>(); }
            try { Deliveries(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a delivery order: " + e, 81234037); }
        }

        // From GetInspectString.
        void PartiesInspect(StringBuilder sb)
        {
            PartyBook b = Book;
            if (b == null) return;
            if (b.OrderOn) sb.AppendLine("Delivery: " + DeliveryWhat(b) + " for " + b.place + " (" + DeliveryReady(b) + " ready, " + Span(b.until - Find.TickManager.TicksGame) + " left)" + (b.runner != null ? ", their runner is coming." : "."));
            int today = TakeawaysToday;
            if (today > 0 || b.awayTotal > 0) sb.AppendLine("Takeaways today: " + today + " (" + b.awayTotal + " in all)");
        }

        // From GetGizmos.
        IEnumerable<Gizmo> PartyGizmos()
        {
            var list = new List<Gizmo>();
            try
            {
                PartyBook b = Book;
                if (b != null && b.OrderOn && Spawned)
                {
                    int ready = DeliveryReady(b);
                    var send = new Command_Action
                    {
                        defaultLabel = "Send the delivery",
                        defaultDesc = b.place + " wants " + DeliveryWhat(b) + ". " + ready + " are in the bar's stock ring. " + Span(b.until - Find.TickManager.TicksGame) + " left.",
                        icon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/BarExport", false) ?? BaseContent.BadTex,
                        action = delegate
                        {
                            try { SendDelivery(b, null); }
                            catch (Exception e) { Log.ErrorOnce("[Open Seas] sending a delivery: " + e, 81234038); }
                        }
                    };
                    if (ready < b.count) send.Disable("Only " + ready + " of " + b.count + " plates are in the bar's stock ring.");
                    list.Add(send);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the delivery button: " + e, 81234039); }
            return list;
        }

        // ================================================================ DEV ACTIONS
        [DebugAction("Open Seas", "Sushi bar: a party of a kind", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevParty()
        {
            Building_SushiBar b = DevBar(); if (b == null) return;
            var opts = new List<FloatMenuOption>();
            for (int k = 0; k < BarParties.Kinds; k++)
            {
                int kind = k;
                opts.Add(new FloatMenuOption(BarParties.KindNames[k], delegate
                {
                    if (!BarParties.Arrive(b, null, kind)) Messages.Message("No party could be made.", new LookTargets(b), MessageTypeDefOf.RejectInput, false);
                }));
            }
            Find.WindowStack.Add(new FloatMenu(opts));
        }

        [DebugAction("Open Seas", "Sushi bar: a delivery order now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevDelivery()
        {
            Building_SushiBar b = DevBar(); if (b == null) return;
            PartyBook book = b.Book;
            if (book == null) return;
            if (book.OrderOn) { book.runnerAt = Find.TickManager.TicksGame; Messages.Message("The runner is called now.", new LookTargets(b), MessageTypeDefOf.NeutralEvent, false); return; }
            if (!b.NewDelivery(book, Find.TickManager.TicksGame)) Messages.Message("No friendly settlement within " + DeliveryTiles + " tiles.", new LookTargets(b), MessageTypeDefOf.RejectInput, false);
        }

        [DebugAction("Open Seas", "Sushi bar: a takeaway now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevTakeaway()
        {
            Building_SushiBar b = DevBar(); if (b == null) return;
            if (!b.TakeawayOpen) { Messages.Message("The bar must be open, in hours, with its host about.", new LookTargets(b), MessageTypeDefOf.RejectInput, false); return; }
            BarMap bm = BarMap.Of(b.Map);
            foreach (Pawn p in b.Map.mapPawns.AllPawnsSpawned)
                if (BarMap.IsGuest(p) && !(p.jobs.curDriver is JobDriver_DineAtBar) && !b.Taking(p) && !bm.AteLately(p) && p.DevelopmentalStage == DevelopmentalStage.Adult)
                {
                    b.StartTakeout(p, Find.TickManager.TicksGame);
                    return;
                }
            Messages.Message("No visitor who has not eaten is on the map.", new LookTargets(b), MessageTypeDefOf.RejectInput, false);
        }
    }
}
