// THE GUEST BOOK (OS_GuestBook). A book on a stand by the bar. While the colony has one on a map, the best thing a
// diner at that map's bars says each day is written in it when the day is over (GuestBook.Heard, called from the
// bar as each review is given; only reviews of four stars and up are in the running, and the first of the day's
// best wins a tie). The book keeps its last hundred entries for good (BarWorld.guestBook, newest last). It is
// read on its inspect pane (the latest) and from its Read button (all of them). Every ten entries are a point of
// beauty, up to ten points (StatPart_FameScroll counts them with the scroll's names).
//
// SIGNED PAGES (Seal; Signed, in Heard, Flush and Beauty). What the critic or a magnate says is written with
// their seal: the entry begins "[sealed]". A sealed line of four stars or more takes the day's page from any
// unsealed one, whatever its stars. A sealed entry counts as three toward the book's beauty, and when the book
// is full it is the oldest unsealed entry that makes room, never a sealed one (unless every page is sealed).
//
// A READING CORNER (OS_ReadGuestBookSit, a JoyGiverDef and JobDef in Cooking.xml that use the game's own
// sit-facing-a-building classes, as its chess table does; ChairBy, visitorDay, in Readers). With a chair or stool
// in a cell next to the book, reading it is a recreation colonists choose for themselves: they sit facing it for
// about an hour (meditative joy). One sitting there always turns the pages, so the reading thoughts above come
// without the one-in-four chance. And while there is a chair by the book, once a day a visitor passing within
// three cells stops and writes a line of their own, which goes in as an entry.
//
// THE COOK IN THE BOOK (Heard with the cook's name; OwnEntries, FoundOwn; BarWorld.ownIds, ownCounts; in
// Readers; the thought OS_FoundOwnName). An entry now ends with who cooked the plate. A colonist turning the
// pages who finds an entry of their own that they have not seen before is pleased for two days, more than by
// the book in general; each entry does it once, however many times it is read.
//
// SIGNS THE BOOK WHILE WAITING (round 1568; WaitLine, called from the bar's SignWhileWaiting in SushiBar.cs). A
// diner holding a numbered ticket who goes to look at the book writes a line about the wait: kind, wry or sour by
// how long they have stood. It is an ordinary entry, kept as the others are.
//
// A PAGE TORN OUT (BarWorld.scrawls; Scrawl, from the bar's Walkout; Scrawls, TearOut; in Beauty, the inspect
// text, the Read window and a button on the book). One walkout in four, on a map with a guest book, scrawls
// something in it on the way out (three such pages at most). Each scrawl takes four from the book's beauty,
// down to nothing. The book's button has a page torn out: it needs a bar on the map whose host has Social 8,
// who does it quietly, and it costs that bar a point of reputation, since a torn page is noticed.
//
// MINDING THE BOOK (round 1557; Minder, in Scrawl and the book's inspect text). While a bar's host is at their
// post within six cells of a guest book, a walkout who would have scrawled in it thinks better of it with the host
// looking on: nothing is written, a note over them says so, and the host learns a little Social for the look.
// The book's pane names who is minding it.
//
// THE BOOK'S FIRST PAGE (BarWorld.firstPage; FirstPage, ReadOut; set in Flush; the inspect text and the Read
// window; called from the bar's Anniversary in SushiBar.cs; the thought OS_FirstPageRead). The very first entry
// written in the book is kept apart and never falls off the end when the book is full. It heads the Read window
// and the inspect text. On each anniversary of a bar on a map with a guest book it is read out: a message with
// the words, and every colonist on that map has a small good mood for three days.
//
// READING TOGETHER (round 1595; Together, in Readers; the thought OS_ReadTogether; the reading job now takes two).
// With chairs on two sides of the book, two colonists may sit and read it at once. While two sit there reading it
// they talk over what is written: each thinks a little better of the other (+5 opinion for ten days, once a day a
// pair), a note goes up over both, and the joy of it is a little more. The book's pane says who is reading together.
//
// READING THE BOOK (Building_GuestBook.TickRare; the thought OS_ReadGuestBook). A colonist who is within three
// cells of a book with entries in it, awake and not drafted, may turn a few pages as they pass: once a day
// each at most, one time in four each time the book looks. It is a little recreation, and for anyone who cooks
// (Cooking 6 or more) a small good mood for a day, for reading what is said of the food. Nobody is made to
// stop or walk to it: there is no job, only the passing glance. (The book's def now ticks rarely; a book built
// before this may need rebuilding to start.)
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;
using RimWorld;
using Verse.AI;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class GuestBook
    {
        public const int Most = 100;

        public static List<string> Entries()
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return new List<string>();
            if (w.guestBook == null) w.guestBook = new List<string>();
            return w.guestBook;
        }

        // THE COOK IN THE BOOK: how many entries name this colonist as the cook; and whether there is one they
        // have not found before (which is then counted as found).
        public static int OwnEntries(Pawn p)
        {
            if (p == null) return 0;
            string mark = "(cooked by " + p.LabelShort + ")";
            List<string> all = Entries();
            int n = 0;
            for (int i = 0; i < all.Count; i++) if (all[i] != null && all[i].Contains(mark)) n++;
            return n;
        }

        public static bool FoundOwn(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            int own = OwnEntries(p);
            if (w == null || own == 0) return false;
            if (w.ownIds == null) { w.ownIds = new List<int>(); w.ownCounts = new List<int>(); }
            int at = w.ownIds.IndexOf(p.thingIDNumber);
            if (at < 0) { w.ownIds.Add(p.thingIDNumber); w.ownCounts.Add(own); return true; }
            if (w.ownCounts[at] >= own) { w.ownCounts[at] = own; return false; }       // (the book drops old pages: keep in step)
            w.ownCounts[at] = own;
            return true;
        }

        // SIGNS THE BOOK WHILE WAITING: waited is the share of their patience spent so far. Returns the tone written
        // (0 kind, 1 wry, 2 sour).
        static readonly string[] waitKind = { "Hardly had time to read a page before my number came round.", "A short wait and a kind word at the door. I would wait longer.", "Number in my hand and no hurry. A good house to wait in." };
        static readonly string[] waitWry = { "Still waiting. The book is good company.", "I have read every page twice now. The fish had better be worth it.", "The queue moves like the tide: it does, in the end." };
        static readonly string[] waitSour = { "If you are reading this, I am still in the queue.", "Grew older at this book, waiting for a number to be called.", "Evening came and went with a number in my hand." };
        public static int WaitLine(Pawn p, float waited)
        {
            int tone = waited < 0.34f ? 0 : waited < 0.67f ? 1 : 2;
            string[] words = tone == 0 ? waitKind : tone == 1 ? waitWry : waitSour;
            List<string> all = Entries();
            all.Add("Day " + (GenDate.DaysPassed + 1) + ", " + p.LabelShort + ", waiting with a number in hand: \"" + words[Rand.Range(0, words.Length)] + "\"");
            while (all.Count > Most)
            {
                int oldest = 0;
                for (int i = 0; i < all.Count; i++) if (!Signed(all[i])) { oldest = i; break; }
                all.RemoveAt(oldest);
            }
            return tone;
        }

        // A PAGE TORN OUT
        public const int MostScrawls = 3, ScrawlBeauty = 4, TearSkill = 8;
        static readonly string[] scrawlWords = { "Waited an age. Left hungry.", "Do not bother.", "I have eaten better off a jetty.", "The seat was the best part.", "Never again." };

        public static List<string> Scrawls()
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return new List<string>();
            if (w.scrawls == null) w.scrawls = new List<string>();
            return w.scrawls;
        }

        public static void Scrawl(Map map, Pawn diner)
        {
            if (diner == null || !BookOn(map) || !Rand.Chance(0.25f)) return;
            List<string> all = Scrawls();
            if (all.Count >= MostScrawls) return;
            Pawn minder = Minder(map);          // MINDING THE BOOK
            if (minder != null)
            {
                if (diner.Spawned && diner.Map == map) MoteMaker.ThrowText(diner.DrawPos, map, "Thinks better of the guest book", new Color(0.85f, 0.85f, 0.75f), 3.5f);
                if (minder.skills != null) minder.skills.Learn(SkillDefOf.Social, 20f, false, false);
                return;
            }
            all.Add("Day " + (GenDate.DaysPassed + 1) + ", " + diner.LabelShort + ", scrawled across the page: \"" + scrawlWords[Rand.Range(0, scrawlWords.Length)] + "\"");
            Messages.Message(diner.LabelShort + " scrawled in the guest book on the way out. It spoils the book (beauty -" + ScrawlBeauty + ") until a host with Social " + TearSkill + " has the page torn out.", MessageTypeDefOf.NegativeEvent, false);
        }

        // MINDING THE BOOK: a host at their post within six cells of a guest book on this map, or null.
        public const float MindRadius = 6f;
        public static Pawn Minder(Map map)
        {
            if (map == null) return null;
            List<Building> books = new List<Building>();
            List<Building> all = map.listerBuildings.allBuildingsColonist;
            for (int i = 0; i < all.Count; i++) if (all[i] is Building_GuestBook) books.Add(all[i]);
            if (books.Count == 0) return null;
            foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                if (!bar.open || !bar.HostAtPost) continue;
                Pawn h = bar.host;
                for (int i = 0; i < books.Count; i++)
                    if (h.Position.InHorDistOf(books[i].Position, MindRadius)) return h;
            }
            return null;
        }

        // The bar whose host could do it, or null.
        static Building_SushiBar Tearer(Map map)
        {
            if (map == null) return null;
            foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                Pawn h = bar.host;
                if (h == null || h.Dead || h.skills == null) continue;
                SkillRecord sk = h.skills.GetSkill(SkillDefOf.Social);
                if (sk != null && !sk.TotallyDisabled && sk.Level >= TearSkill) return bar;
            }
            return null;
        }

        public static void TearOut(Map map)
        {
            List<string> all = Scrawls();
            if (all.Count == 0) return;
            Building_SushiBar bar = Tearer(map);
            if (bar == null)
            {
                Messages.Message("No bar on this map has a host with Social " + TearSkill + " to have the page torn out quietly.", MessageTypeDefOf.RejectInput, false);
                return;
            }
            all.RemoveAt(0);
            bar.reputation = Mathf.Max(0f, bar.reputation - 1f);
            Messages.Message(bar.host.LabelShort + " has had the scrawled page torn out of the guest book. A torn page is noticed: " + bar.Label + " loses a point of reputation." + (all.Count > 0 ? " " + all.Count + " more to go." : ""), new LookTargets(bar), MessageTypeDefOf.NeutralEvent, false);
        }

        // THE BOOK'S FIRST PAGE: the first entry there ever was (for a book begun before this, the oldest still in it).
        public static string FirstPage()
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return null;
            if (w.firstPage.NullOrEmpty() && w.guestBook != null && w.guestBook.Count > 0) w.firstPage = w.guestBook[0];
            return w.firstPage.NullOrEmpty() ? null : w.firstPage;
        }

        // Read out on a bar's anniversary, where there is a book to read from.
        public static void ReadOut(Map map, string barName)
        {
            string first = FirstPage();
            if (first == null || !BookOn(map)) return;
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_FirstPageRead");
            List<Pawn> all = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < all.Count; i++)
                if (th != null && all[i] != null && all[i].needs != null && all[i].needs.mood != null) all[i].needs.mood.thoughts.memories.TryGainMemory(th);
            Messages.Message("On the anniversary of " + barName + " the first page of the guest book is read out, as it is every year: " + first, MessageTypeDefOf.PositiveEvent, false);
        }

        public const string Seal = "[sealed] ";

        public static bool Signed(string line) { return line != null && line.StartsWith(Seal); }

        public static int SignedCount()
        {
            List<string> all = Entries();
            int n = 0;
            for (int i = 0; i < all.Count; i++) if (Signed(all[i])) n++;
            return n;
        }

        public static int Beauty() { return Mathf.Max(0, Mathf.Min(10, (Entries().Count + 2 * SignedCount()) / 10) - ScrawlBeauty * Scrawls().Count); }

        static bool BookOn(Map map)
        {
            if (map == null) return false;
            List<Building> all = map.listerBuildings.allBuildingsColonist;
            for (int i = 0; i < all.Count; i++) if (all[i] is Building_GuestBook) return true;
            return false;
        }

        // A line written straight into the book (KEPT FOR NEXT YEAR), the oldest unsigned page dropped past Most.
        public static void Note(string line)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || line.NullOrEmpty()) return;
            if (w.guestBook == null) w.guestBook = new List<string>();
            w.guestBook.Add(line);
            if (w.firstPage.NullOrEmpty()) w.firstPage = w.guestBook[0];
            while (w.guestBook.Count > Most)
            {
                int oldest = 0;
                for (int i = 0; i < w.guestBook.Count; i++) if (!Signed(w.guestBook[i])) { oldest = i; break; }
                w.guestBook.RemoveAt(oldest);
            }
        }

        // Yesterday's best, if there was one, goes into the book.
        public static void Flush()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.bookLine.NullOrEmpty() || w.bookDay == GenDate.DaysPassed) return;
            if (w.guestBook == null) w.guestBook = new List<string>();
            w.guestBook.Add(w.bookLine);
            if (w.firstPage.NullOrEmpty()) w.firstPage = w.guestBook[0];        // THE BOOK'S FIRST PAGE
            while (w.guestBook.Count > Most)
            {
                int oldest = 0;
                for (int i = 0; i < w.guestBook.Count; i++) if (!Signed(w.guestBook[i])) { oldest = i; break; }
                w.guestBook.RemoveAt(oldest);
            }
            w.bookLine = null; w.bookStars = 0f;
        }

        // A diner has said this of a plate. said: the words, as Diners.Voice gives them (in quotes, a space before).
        public static void Heard(Map map, Pawn diner, ThingDef dish, float stars, string said) { Heard(map, diner, dish, stars, said, null); }

        public static void Heard(Map map, Pawn diner, ThingDef dish, float stars, string said, string cook)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || diner == null || dish == null || said.NullOrEmpty()) return;
            Flush();
            if (stars < 4f || !BookOn(map)) return;
            bool seal = false;
            try { seal = Critic.Is(diner) || Diners.Purse(diner) == Diners.Magnate; } catch (Exception) { }
            bool have = !w.bookLine.NullOrEmpty() && w.bookDay == GenDate.DaysPassed;
            if (have && Signed(w.bookLine) && !seal) return;                         // a sealed page is not given up to an unsealed line
            if (have && Signed(w.bookLine) == seal && stars <= w.bookStars) return;  // like for like: the better wins, the first on a tie
            w.bookDay = GenDate.DaysPassed;
            w.bookStars = stars;
            w.bookLine = (seal ? Seal : "") + "Day " + (GenDate.DaysPassed + 1) + ", " + diner.LabelShort + (diner.Faction != null && !diner.Faction.IsPlayer ? " of " + diner.Faction.Name : "") + ", of the " + dish.label + ":" + said + (cook.NullOrEmpty() ? "" : " (cooked by " + cook + ")");
        }

        // What will be written tonight, if nothing better is said.
        public static string Today()
        {
            BarWorld w = BarWorld.Get;
            return w == null || w.bookLine.NullOrEmpty() || w.bookDay != GenDate.DaysPassed ? null : w.bookLine;
        }
    }

    public class Building_GuestBook : Building
    {
        static Texture2D readIcon;
        List<int> readers = new List<int>();        // who has read it today (not saved: a reload lets them read again)
        int readersDay = -1;

        // RIGHT-CLICK: the selected colonist sits down by the book and reads it, as they would for recreation.
        public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Pawn selPawn)
        {
            foreach (FloatMenuOption o in base.GetFloatMenuOptions(selPawn)) yield return o;
            if (selPawn == null || !selPawn.IsColonistPlayerControlled) yield break;
            Job job = null;
            try
            {
                JoyGiverDef giver = DefDatabase<JoyGiverDef>.GetNamedSilentFail("OS_ReadGuestBookSit");
                MethodInfo m = giver == null ? null : AccessTools.Method(giver.Worker.GetType(), "TryGivePlayJob", new[] { typeof(Pawn), typeof(Thing) });
                if (m != null) job = m.Invoke(giver.Worker, new object[] { selPawn, this }) as Job;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading the guest book on an order: " + e, 81223743); }
            if (job == null) { yield return new FloatMenuOption("Cannot read the guest book: nowhere free to sit beside it, or it cannot be reached", null); yield break; }
            Pawn who = selPawn;
            Job go = job;
            yield return new FloatMenuOption("Read the guest book", delegate { go.playerForced = true; who.jobs.TryTakeOrderedJob(go, JobTag.Misc); });
        }

        public override void TickRare()
        {
            base.TickRare();
            try { Readers(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading the guest book in passing: " + e, 81223504); }
        }

        // A READING CORNER: is there something to sit on in a cell next to the book?
        bool ChairBy()
        {
            for (int i = 0; i < 4; i++)
            {
                IntVec3 c = Position + GenAdj.CardinalDirections[i];
                if (!c.InBounds(Map)) continue;
                Building b = c.GetEdifice(Map);
                if (b != null && b.def.building != null && b.def.building.isSittable) return true;
            }
            return false;
        }

        // READING TOGETHER: how many sides of the book have something to sit on.
        int ChairsBy()
        {
            int n = 0;
            for (int i = 0; i < 4; i++)
            {
                IntVec3 c = Position + GenAdj.CardinalDirections[i];
                if (!c.InBounds(Map)) continue;
                Building b = c.GetEdifice(Map);
                if (b != null && b.def.building != null && b.def.building.isSittable) n++;
            }
            return n;
        }

        int visitorDay = -1;
        static readonly string[] visitorWords = { "Passing through. I will come this way again.", "A good house. May it stand.", "Read every page while I waited. Now I am hungry.", "From far off, and glad I stopped." };

        void VisitorLine()
        {
            if (visitorDay == GenDate.DaysPassed || !ChairBy()) return;
            IReadOnlyList<Pawn> all = Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || !BarMap.IsGuest(p) || p.Downed || !p.Position.InHorDistOf(Position, 3f) || !Rand.Chance(0.2f)) continue;
                visitorDay = GenDate.DaysPassed;
                List<string> lines = GuestBook.Entries();
                lines.Add("Day " + (GenDate.DaysPassed + 1) + ", " + p.LabelShort + (p.Faction != null ? " of " + p.Faction.Name : "") + ", who sat a while with the book: \"" + visitorWords[Rand.Range(0, visitorWords.Length)] + "\"");
                MoteMaker.ThrowText(p.DrawPos, Map, "Writes in the guest book", new Color(0.9f, 0.9f, 0.75f), 3f);
                return;
            }
        }

        // READING TOGETHER: the colonists sitting at the book reading it now.
        public List<Pawn> SittingReaders()
        {
            List<Pawn> sitting = new List<Pawn>();
            if (!Spawned) return sitting;
            List<Pawn> all = Map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || p.Downed || p.CurJob == null || p.CurJobDef == null) continue;
                if (p.CurJobDef.defName == "OS_ReadGuestBookSit" && p.CurJob.targetA.Thing == this && p.Position.InHorDistOf(Position, 1.5f)) sitting.Add(p);
            }
            return sitting;
        }

        List<string> togetherPairs = new List<string>();        // pairs who have talked over the book today (not saved)
        int togetherDay = -1;
        public const int TogetherOpinion = 5;

        void Together()
        {
            if (GuestBook.Entries().Count == 0) return;
            List<Pawn> sitting = SittingReaders();
            if (sitting.Count < 2) return;
            if (togetherDay != GenDate.DaysPassed) { togetherDay = GenDate.DaysPassed; togetherPairs.Clear(); }
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_ReadTogether");
            for (int a = 0; a < sitting.Count; a++)
                for (int b = a + 1; b < sitting.Count; b++)
                {
                    Pawn x = sitting[a], y = sitting[b];
                    string key = Mathf.Min(x.thingIDNumber, y.thingIDNumber) + "-" + Mathf.Max(x.thingIDNumber, y.thingIDNumber);
                    if (togetherPairs.Contains(key)) continue;
                    togetherPairs.Add(key);
                    if (th != null)
                    {
                        if (x.needs != null && x.needs.mood != null) x.needs.mood.thoughts.memories.TryGainMemory(th, y);
                        if (y.needs != null && y.needs.mood != null) y.needs.mood.thoughts.memories.TryGainMemory(th, x);
                    }
                    if (x.needs != null && x.needs.joy != null) x.needs.joy.GainJoy(0.04f, JoyKindDefOf.Social);
                    if (y.needs != null && y.needs.joy != null) y.needs.joy.GainJoy(0.04f, JoyKindDefOf.Social);
                    MoteMaker.ThrowText(x.DrawPos, Map, "Talks over the guest book with " + y.LabelShort, new Color(0.9f, 0.9f, 0.75f), 3.5f);
                    MoteMaker.ThrowText(y.DrawPos, Map, "Reads a line aloud", new Color(0.9f, 0.9f, 0.75f), 3.5f);
                }
        }

        void Readers()
        {
            if (!Spawned || Faction != Faction.OfPlayer) return;
            try { VisitorLine(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a visitor's line in the guest book: " + e, 81223643); }
            try { Together(); }         // READING TOGETHER (round 1595)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading the guest book together: " + e, 81237750); }
            if (GuestBook.Entries().Count == 0) return;
            if (readersDay != GenDate.DaysPassed) { readersDay = GenDate.DaysPassed; readers.Clear(); }
            List<Pawn> all = Map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || p.Downed || p.Drafted || !p.Awake() || readers.Contains(p.thingIDNumber)) continue;
                bool sitting = p.CurJobDef != null && p.CurJobDef.defName == "OS_ReadGuestBookSit" && p.CurJob != null && p.CurJob.targetA.Thing == this;      // A READING CORNER
                if (!p.Position.InHorDistOf(Position, 3f) || (!sitting && !Rand.Chance(0.25f))) continue;
                readers.Add(p.thingIDNumber);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(0.08f, JoyKindDefOf.Meditative);
                bool cooks = p.skills != null && p.skills.GetSkill(SkillDefOf.Cooking) != null && p.skills.GetSkill(SkillDefOf.Cooking).Level >= 6;
                ThoughtDef pleased = cooks ? DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_ReadGuestBook") : null;
                if (pleased != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(pleased);
bool own = false;
                try { own = GuestBook.FoundOwn(p); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the cook in the book: " + e, 81223641); }
                ThoughtDef proud = own ? DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_FoundOwnName") : null;
                if (proud != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(proud);
                MoteMaker.ThrowText(p.DrawPos, Map, own ? "Finds their name in the guest book" : "Reads the guest book", new Color(0.9f, 0.9f, 0.75f), 3f);
            }
        }

        public override string GetInspectString()
        {
            var sb = new StringBuilder();
            string b = base.GetInspectString();
            if (!b.NullOrEmpty()) sb.AppendLine(b);
            try
            {
                GuestBook.Flush();
                List<string> lines = GuestBook.Entries();
                if (lines.Count == 0) sb.AppendLine("Its pages are empty. The best thing said at the bar each day is written in when the day is over.");
                else
                {
                    int sealedPages = GuestBook.SignedCount();
                    sb.AppendLine("Entries: " + lines.Count + (sealedPages > 0 ? ", " + sealedPages + " under a critic's or a magnate's seal" : "") + " (beauty +" + GuestBook.Beauty() + ")");
                    string firstPage = GuestBook.FirstPage();
                    if (firstPage != null && lines.Count > 1) sb.AppendLine("First page: " + firstPage);
                    sb.AppendLine("Latest: " + lines[lines.Count - 1]);
                }
                int scrawled = GuestBook.Scrawls().Count;
                if (scrawled > 0) sb.AppendLine("Scrawled pages: " + scrawled + " (beauty -" + GuestBook.ScrawlBeauty + " each until torn out).");
                if (Spawned)
                {
                    Pawn minder = GuestBook.Minder(Map);       // MINDING THE BOOK
                    if (minder != null) sb.AppendLine("Minded by " + minder.LabelShort + " at the bar: nobody scrawls in it while they look on.");
                    List<Pawn> reading = SittingReaders();      // READING TOGETHER
                    if (reading.Count >= 2) sb.AppendLine(reading[0].LabelShort + " and " + reading[1].LabelShort + " are reading it together, and talking over what is written.");
                    else if (ChairsBy() >= 2) sb.AppendLine("Chairs on two sides: two may sit and read it together.");
                }
                string today = GuestBook.Today();
                if (today != null) sb.AppendLine("Today's best so far: " + today);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading the guest book: " + e, 81223423); }
            return sb.ToString().TrimEndNewlines();
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (Faction != Faction.OfPlayer) yield break;
            if (readIcon == null) readIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/CatchBoardRead", false) ?? BaseContent.BadTex;
            yield return new Command_Action
            {
                defaultLabel = "Read",
                defaultDesc = "Everything written in the guest book, newest first.",
                icon = readIcon,
                action = delegate
                {
                    GuestBook.Flush();
                    List<string> lines = GuestBook.Entries();
                    var text = new StringBuilder();
                    text.AppendLine("The guest book: the best thing said at the bar on each day.");
                    text.AppendLine();
                    if (lines.Count == 0) text.AppendLine("Nothing yet.");
                    List<string> scrawled = GuestBook.Scrawls();
                    for (int i = 0; i < scrawled.Count; i++) { text.AppendLine(scrawled[i]); text.AppendLine(); }
                    string firstPage = GuestBook.FirstPage();
                    if (firstPage != null) { text.AppendLine("The first page, kept for good and read out on each anniversary:"); text.AppendLine(firstPage); text.AppendLine(); text.AppendLine("Since then, newest first:"); text.AppendLine(); }
                    for (int i = lines.Count - 1; i >= 0; i--) { text.AppendLine(lines[i]); text.AppendLine(); }
                    Find.WindowStack.Add(new Dialog_MessageBox(text.ToString().TrimEndNewlines()));
                }
            };
            if (GuestBook.Scrawls().Count > 0)
            {
                // A PAGE TORN OUT
                yield return new Command_Action
                {
                    defaultLabel = "Have a page torn out",
                    defaultDesc = "A walkout scrawled in the book. A host with Social " + GuestBook.TearSkill + " at a bar on this map can have the page torn out quietly; it costs that bar a point of reputation.",
                    icon = readIcon,
                    action = delegate { GuestBook.TearOut(Map); }
                };
            }
        }
    }
}
