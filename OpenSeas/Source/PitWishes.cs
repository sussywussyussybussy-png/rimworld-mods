// THE WISHING FLOOR (round 618), a stratum below the unbottom: a floor of every coin anybody ever threw down a well,
// ankle-deep, with buckets hanging down on ropes out of the dark. Every 250 ticks on a cesspit layer, from PitHunt:
//  - THE COINS. A diver standing still on the coins now and then (one chance in twelve) picks up a handful: silver.
//    There is a wish scratched on one of them, and a message gives it. A diver who keeps somebody's wish is sorry for
//    it a while (-2, stacking to three). Eight handfuls a dive, no more: the floor does not give up more than that.
//  - THE BUCKETS. A diver who waits by a hanging bucket (one chance in six) finds that something has been let down
//    in it, once a bucket: whatever somebody up there lost, or sent, or wished down (Down).
//  - A WISH OF THE COLONY'S OWN (round 619). Now and then a handful has a blank coin in it, nothing scratched on it yet
//    (OS_PitWishCoin; the penny shark and the penny turtle (the penny gharial and the penny warthog since redesigns 79 and 88) have them in them too). On the surface, within a few steps of
//    the crystal water, a colonist can make a wish on it and throw it in (one at a time). What they wish for is what
//    the colony needs most: somebody hurt (Heal), hunger (Food), or else silver, or fine weather. Dives later, the
//    first handful a diver scoops off the wishing floor has the colony's own coin in it, and the wish comes true, or,
//    one time in four, it does not (Grant). Kept in PitBottles (wishBy, wishKind).
//  - THE PENNY SHARK RATTLES (round 621, Rattle; a penny gharial since redesign 79). Its stomach is full of swallowed coins. Any diver within fourteen
//    cells of one hears it before it can see them (it sees six at night): "*rattle*" over the diver, and once a shark a
//    message says which way it is. A manhunting one rattles louder: a diver it is coming for hears it every few seconds.
// (Round 676: what a wish does at home is Come, so the drowned observatory's comet flying fish can grant one too.)
//  - THE WISH BOOK (round 1631, Write, BookTick). Every wish made below is written down (PitLog.wishBook): on a comet,
//    on a shooting star, on the colony's own coin, on a stranger's. The first bucket a diver waits by on the wishing
//    floor lets down the book itself (OS_PitWishBook), already written up to the day, in a hand nobody has. Kept at
//    home, a wish in it that did not come true has a second chance, once, twenty to forty days after it was made:
//    one time in two it comes true then (Come; an unspoken one, an inspiration for whoever made it), with a letter and
//    "a wish in the book came true" (+5). "Read the wish book" lists them all, with the day and what became of each.
// What it remembers is kept with the layer (PitMapMemory). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace OpenSeas
{
    public static class PitWishes
    {
        public const string Key = "Wishes", Bucket = "OS_PitFeature_WellBucket", Floor = "OS_PitCoinFloor";
        public const float CoinChance = 1f / 12f, BucketChance = 1f / 6f;
        public const int Handfuls = 8;
        public const string Coin = "OS_PitWishCoin";
        public const int Heal = 0, Food = 1, Money = 2, Weather = 3;
        public static readonly string[] KindWords = { "that everybody who is hurt gets well", "that nobody at home goes hungry", "for silver, enough to matter", "for fine weather at home" };

        public static readonly string[] Wishes =
        {
            "let him come home from the boats",
            "a dog, a brown one",
            "that it rains before the barley dies",
            "I wish I was taller than Pell",
            "let her say yes",
            "for my mother's cough to go",
            "to be the best diver the town ever had",
            "that nobody finds out",
            "one more summer like this one",
            "for the fish to come back",
            "let the baby be well",
            "I wish to see the bottom",
            "that I am forgiven",
            "for enough money to leave",
            "for enough money to stay",
            "that whoever finds this coin is happy",
        };

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            TerrainDef floor = DefDatabase<TerrainDef>.GetNamedSilentFail(Floor);
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed || p.InMentalState) continue;
                try { Thanks(p, map, mem, floor); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a coin left in thanks: " + e, 81237069); }
                if (mem.coins < Handfuls && floor != null && p.Position.GetTerrain(map) == floor && (p.pather == null || !p.pather.Moving) && Rand.Chance(CoinChance))
                {
                    mem.coins++;
                    Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                    silver.stackCount = Rand.RangeInclusive(6, 14);
                    if (GenPlace.TryPlaceThing(silver, p.Position, map, ThingPlaceMode.Near))
                    {
                        PitBottles pb = PitBottles.Get;
                        if (pb != null && pb.wishKind >= 0) { Grant(pb, p); continue; }
                        string wish = Wishes.RandomElement();
                        Messages.Message(p.LabelShort + " scoops up a handful of coins from the wishing floor (" + silver.stackCount + " silver). Scratched on one of them: \"" + wish + ".\""
                            + (mem.coins >= Handfuls ? " The coins will not come up any more this dive." : ""), new LookTargets(silver), MessageTypeDefOf.NeutralEvent, false);
                        if (p.story == null || p.story.traits == null || !p.story.traits.HasTrait(TraitDefOf.Psychopath)) PitThoughts.Give(p, "OS_PitThought_TookWish");
                        ThingDef blank = DefDatabase<ThingDef>.GetNamedSilentFail(Coin);
                        if (blank != null && Rand.Chance(0.25f)) GenPlace.TryPlaceThing(ThingMaker.MakeThing(blank), p.Position, map, ThingPlaceMode.Near);
                        else if (Rand.Chance(StrangerChance)) Stranger(p, map);
                    }
                }
            }
            try { Rattle(map, ours); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the penny gharial's rattle: " + e, 81224011); }
            ThingDef bucketDef = DefDatabase<ThingDef>.GetNamedSilentFail(Bucket);
            if (bucketDef == null) return;
            List<Thing> buckets = map.listerThings.ThingsOfDef(bucketDef);
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed || p.InMentalState) continue;
                for (int i = 0; i < buckets.Count; i++)
                {
                    Thing b = buckets[i];
                    if (mem.buckets.Contains(b.thingIDNumber) || !b.Position.InHorDistOf(p.Position, 1.5f)) continue;
                    if (!Rand.Chance(BucketChance)) break;
                    mem.buckets.Add(b.thingIDNumber);
                    Down(map, b, p);
                    break;
                }
            }
        }

        // ------------------------------------------------------------------ a coin left in thanks (round 1385)
        // A colonist whose wish on a comet in the drowned observatory came true (PitLog.cometThanks) remembers, the next
        // time they stand on the wishing floor, and leaves a coin of their own on it, face up, with "thank you"
        // scratched on it. The floor seems to approve: it gives up one handful more this dive than it would have.
        static void Thanks(Pawn p, Map map, PitMapMemory mem, TerrainDef floor)
        {
            PitLog log = PitLog.Get;
            if (log == null || floor == null || !log.cometThanks.Contains(p.thingIDNumber) || p.Position.GetTerrain(map) != floor) return;
            log.cometThanks.Remove(p.thingIDNumber);
            if (mem.coins > 0) mem.coins--;
            MoteMaker.ThrowText(p.DrawPos, map, "*leaves a coin*", 3.5f);
            PitThoughts.Give(p, "OS_PitThought_ThanksCoin");
            Messages.Message(p.LabelShort + " has remembered the comet they wished on in the drowned observatory, and the wish that came true, and has knelt and set a coin of their own down on the wishing floor, face up, with \"thank you\" scratched on it. The coins around it shift a little, as if making room.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ------------------------------------------------------------------ a stranger's wish (round 1308)
        // One handful in five that has no blank coin in it has a coin from a settlement the colony knows instead: bright
        // silver with a hole punched for a string, and a wish scratched on it in a stranger's hand, naming the place
        // (OS_PitStrangerCoin, CompStrangerCoin). Thrown back into the crystal water from the cesspit's beach, the wish
        // is granted: the faction does not know why, but things go well for them, and they think better of the colony.
        public const string StrangerCoin = "OS_PitStrangerCoin";
        public const float StrangerChance = 0.2f;
        public const int StrangerGoodwill = 8;
        static readonly string[] StrangerWishes =
        {
            "that the rain comes to {0} before the harvest",
            "that my son comes home to {0}",
            "that nobody in {0} goes hungry this winter",
            "that the raiders pass {0} by",
            "that my mother's cough goes",
            "for a horse of my own, in {0}",
            "that the well at {0} never runs dry",
            "that she says yes",
        };

        static void Stranger(Pawn p, Map map)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(StrangerCoin);
            if (def == null) return;
            var known = new List<Settlement>();
            foreach (Settlement s in Find.WorldObjects.Settlements)
                if (s.Faction != null && !s.Faction.IsPlayer && !s.Faction.Hidden && !s.Faction.def.permanentEnemy) known.Add(s);
            if (known.Count == 0) return;
            Settlement from = known.RandomElement();
            Thing t = ThingMaker.MakeThing(def);
            CompStrangerCoin c = ((ThingWithComps)t).GetComp<CompStrangerCoin>();
            if (c == null) return;
            c.faction = from.Faction;
            c.place = from.LabelCap;
            c.wish = string.Format(StrangerWishes.RandomElement(), from.LabelCap);
            if (!GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near)) return;
            Messages.Message("In the same handful, " + p.LabelShort + " finds a coin that is not like the others: bright silver, with a hole punched in it for a string, from " + c.place + " (" + c.faction.Name + "). Scratched on it: \"" + c.wish + ".\"",
                new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
        }

        public const string Shark = "Fish_Pit_PennyShark";
        public const float Hear = 14f;
        static readonly HashSet<int> heardShark = new HashSet<int>();      // sharks a message has been given for (not saved)
        static readonly string[] Compass = { "east", "north-east", "north", "north-west", "west", "south-west", "south", "south-east" };

        static string Way(IntVec3 from, IntVec3 to)
        {
            float a = UnityEngine.Mathf.Atan2(to.z - from.z, to.x - from.x) * UnityEngine.Mathf.Rad2Deg;
            if (a < 0f) a += 360f;
            return Compass[((int)UnityEngine.Mathf.Round(a / 45f)) % 8];
        }

        // HOLD STILL (round 1307): the penny shark hunts by the sound of coins as much as by sight, and every diver's
        // pockets are full of the floor. A diver who is standing still (not walking) makes no jingle, and it does not
        // find them: they are not seen by it at all. The first time in a dive, "*holds still*" floats up over them.
        static readonly HashSet<int> stillTold = new HashSet<int>();      // divers shown the mote (not saved)

        public static float Still(Pawn d, Pawn f, Map map)
        {
            FishPawn fp = f as FishPawn;
            if (fp == null || fp.Fish == null || fp.Fish.defName != Shark || d == null || d.pather == null) return 1f;
            if (d.pather.Moving || d.Downed) return 1f;
            if (!stillTold.Contains(d.thingIDNumber) && d.Spawned && d.Position.InHorDistOf(f.Position, Hear))
            {
                stillTold.Add(d.thingIDNumber);
                MoteMaker.ThrowText(d.DrawPos, map, "*holds still*", new UnityEngine.Color(0.55f, 0.8f, 0.68f), 3f);
            }
            return 0f;
        }

        static void Rattle(Map map, IReadOnlyList<Pawn> ours)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || !f.Spawned || f.Fish == null || f.Fish.defName != Shark) continue;
                bool hunting = f.InMentalState;
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn p = ours[j];
                    if (!p.Position.InHorDistOf(f.Position, Hear)) continue;
                    if (hunting || Rand.Chance(0.25f)) MoteMaker.ThrowText(p.DrawPos, map, hunting ? "*RATTLE*" : "*rattle*", new UnityEngine.Color(0.55f, 0.8f, 0.68f), 2.5f);
                    if (!heardShark.Contains(f.thingIDNumber))
                    {
                        heardShark.Add(f.thingIDNumber);
                        Messages.Message(p.LabelShort + " hears coins rattling in the dark to the " + Way(p.Position, f.Position) + (hunting ? ": a penny gharial, with a stomach full of money, and it is coming." : ": a penny gharial, with a stomach full of money, and it has not seen them yet."), new LookTargets(f), MessageTypeDefOf.CautionInput, false);
                    }
                }
            }
        }

        // what the thrower wishes for: what the colony at home needs most
        public static int Choose(Map home)
        {
            if (home != null)
            {
                IReadOnlyList<Pawn> ours = home.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count; i++) if (ours[i].health != null && ours[i].health.hediffSet.HasNaturallyHealingInjury()) return Heal;
                if (home.resourceCounter != null && home.resourceCounter.TotalHumanEdibleNutrition < ours.Count * 3f) return Food;
            }
            return Rand.Bool ? Money : Weather;
        }

        // the colony's own coin, found on the wishing floor
        static void Grant(PitBottles pb, Pawn diver)
        {
            string by = pb.wishBy ?? "somebody";
            Grant(pb, diver, diver.LabelShort + " scoops up a handful of coins from the wishing floor, and one of them is the colony's own: " + by + "'s coin, with " + by + "'s wish scratched on it, \"" + KindWords[Math.Max(0, Math.Min(pb.wishKind, 3))] + ".\"\n\n", " puts it back.");
        }

        // THE PENNY SHARK'S STOMACH (round 1305): one penny shark in three butchered while the colony's wish is down the
        // well has swallowed it on its way down to the floor. It is found among the coins, and the well's odds are the same.
        public static void Swallowed(Pawn butcher)
        {
            try
            {
                PitBottles pb = PitBottles.Get;
                if (pb == null || pb.wishKind < 0 || butcher == null || !Rand.Chance(1f / 3f)) return;
                string by = pb.wishBy ?? "somebody";
                Grant(pb, butcher, butcher.LabelShort + " has opened the penny shark's stomach, and among the coins it swallowed is one they know: " + by + "'s coin, the colony's own, with " + by + "'s wish scratched on it, \"" + KindWords[Math.Max(0, Math.Min(pb.wishKind, 3))] + ".\" It caught it on the way down.\n\n", " keeps it, for luck.");
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the penny shark's stomach: " + e, 81224521); }
        }

        static void Grant(PitBottles pb, Pawn diver, string head, string ifNot)
        {
            int kind = pb.wishKind; string by = pb.wishBy ?? "somebody";
            pb.wishKind = -1; pb.wishBy = null;
            Map home = CesspitDiving.Surface();
            if (home == null) home = Find.AnyPlayerHomeMap;
            if (home == null || Rand.Chance(0.25f))
            {
                bool booked = Found(false);
                Find.LetterStack.ReceiveLetter("A wish, found", head + "It is only a coin. Whatever the well does with wishes, it has not done it with this one. " + diver.LabelShort + ifNot
                    + (booked ? "\n\nIt is written in the wish book at home all the same, and the book is in no hurry." : ""), LetterDefOf.NeutralEvent, new LookTargets(diver));
                return;
            }
            Found(true);
            string what = Come(home, kind);
            Pawn thrower = null;
            foreach (Pawn c in home.mapPawns.FreeColonistsSpawned) if (c.LabelShort == by) { thrower = c; break; }
            if (thrower != null) PitThoughts.Give(thrower, "OS_PitThought_WishCameTrue");
            Find.LetterStack.ReceiveLetter("A wish comes true", head + what, LetterDefOf.PositiveEvent, new LookTargets(diver));
        }

        // a wish of the colony's, coming true at home (round 619; split out in round 676 for the comet flying fish): says what happened
        public static string Come(Map home, int kind)
        {
            string what;
            if (kind == Heal)
            {
                IReadOnlyList<Pawn> ours = home.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count; i++)
                {
                    if (ours[i].health == null) continue;
                    var hurts = new List<Hediff_Injury>();
                    ours[i].health.hediffSet.GetHediffs(ref hurts, h => h.CanHealNaturally());
                    for (int k = 0; k < hurts.Count; k++) hurts[k].Heal(hurts[k].Severity);
                }
                what = "At home, at that same moment, every wound that could heal closed, all at once, and nobody could say why.";
            }
            else if (kind == Food)
            {
                Thing meals = ThingMaker.MakeThing(ThingDefOf.MealSimple); meals.stackCount = 20;
                IntVec3 at = DropCellFinder.TradeDropSpot(home);
                DropPodUtility.DropThingsNear(at, home, new List<Thing> { meals }, 110, false, false, true);
                what = "At home, something came down out of the sky in a pod: twenty meals, wrapped in cloth, still warm.";
            }
            else if (kind == Money)
            {
                Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver); silver.stackCount = 300;
                IntVec3 at = DropCellFinder.TradeDropSpot(home);
                DropPodUtility.DropThingsNear(at, home, new List<Thing> { silver }, 110, false, false, true);
                what = "At home, something came down out of the sky in a pod: three hundred silver, in coins, every one of them blank.";
            }
            else
            {
                home.weatherManager.TransitionTo(WeatherDefOf.Clear);
                what = "At home, the clouds broke and went away, all of them, and the sky has been clear since.";
            }
            return what;
        }

        // ------------------------------------------------------------------ the wish book (round 1631)
        // Every wish made below is written down, the moment it is made, in a book the colony may not have yet. It comes
        // down a bucket on the wishing floor already written up to the day. Kept at home, a wish in it that did not come
        // true has one more chance, LaterMin to LaterMax days on.
        public const string BookDef = "OS_PitWishBook", BookThought = "OS_PitThought_WishBookTrue";
        public const int Waiting = 0, CameTrue = 1, CameLater = 2, OnFloor = 3, NotYet = 4;
        public const float LaterChance = 0.5f;
        public const int LaterMin = 20, LaterMax = 40;

        public static PitWishEntry Write(Pawn p, string what, string where, int kind, int state)
        {
            PitLog log = PitLog.Get;
            if (log == null || p == null) return null;
            var e = new PitWishEntry();
            e.who = p.LabelShort; e.whoId = p.thingIDNumber; e.what = what; e.where = where; e.kind = kind; e.state = state;
            e.made = GenTicks.TicksAbs;
            if (state == Waiting) e.due = Find.TickManager.TicksGame + Rand.RangeInclusive(LaterMin, LaterMax) * GenDate.TicksPerDay;
            log.wishBook.Add(e);
            return e;
        }

        // for the comet (PitStars) and the shooting stars (PitPlanetarium): did it come true there and then
        public static void Write(Pawn p, string what, string where, int kind, bool came)
        {
            try { Write(p, what, where, kind, came ? CameTrue : Waiting); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] writing a wish in the wish book: " + e, 81237930); }
        }

        // the colony's coin, found on the floor (or in the penny gharial): its line in the book. True if there was one.
        static bool Found(bool came)
        {
            PitLog log = PitLog.Get;
            if (log == null) return false;
            for (int i = log.wishBook.Count - 1; i >= 0; i--)
            {
                PitWishEntry e = log.wishBook[i];
                if (e.state != OnFloor) continue;
                e.state = came ? CameTrue : Waiting;
                if (!came) e.due = Find.TickManager.TicksGame + Rand.RangeInclusive(LaterMin, LaterMax) * GenDate.TicksPerDay;
                return log.wishBookSent;
            }
            return false;
        }

        // the first bucket waited by lets down the book, once (again only if it is ever destroyed)
        static bool BookDown(Map map, Pawn p)
        {
            PitLog log = PitLog.Get;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BookDef);
            if (log == null || def == null || log.wishBookSent) return false;
            Thing book = ThingMaker.MakeThing(def);
            if (!GenPlace.TryPlaceThing(book, p.Position, map, ThingPlaceMode.Near)) return false;
            log.wishBookSent = true;
            int n = log.wishBook.Count;
            Find.LetterStack.ReceiveLetter("Something down the well: a book",
                p.LabelShort + " has waited by one of the hanging buckets on the wishing floor. The rope jerked, twice, and when " + p.LabelShort + " looked in, there was a book in it, bound in oilcloth and tied up with string, with WISHES painted on the cover in white.\n\n"
                + (n == 0 ? "Inside, the pages are ruled and empty, but for one line on the first, in a hand nobody in the colony has: \"that whoever finds this is happy.\""
                          : "Inside, in a hand nobody in the colony has, are the colony's own wishes, every one made below, " + n + " of them, in order, with the day and the place. The last line is hardly dry.")
                + "\n\nFrom now on, whatever is wished down here will be in it. Kept at home, it seems to think some wishes only take longer than others.",
                LetterDefOf.PositiveEvent, new LookTargets(book));
            return true;
        }

        // one waiting wish a look, at most, and only while the book is at home
        public static void BookTick(Thing book)
        {
            Map home = book.MapHeld;
            PitLog log = PitLog.Get;
            if (home == null || !home.IsPlayerHome || log == null) return;
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < log.wishBook.Count; i++)
            {
                PitWishEntry e = log.wishBook[i];
                if (e.state != Waiting || e.due < 0 || e.due > now) continue;
                if (Rand.Chance(LaterChance)) Later(e, home, book);
                else e.state = NotYet;
                return;
            }
        }

        static void Later(PitWishEntry e, Map home, Thing book)
        {
            Pawn wisher = null;
            foreach (Pawn c in home.mapPawns.FreeColonistsSpawned) if (c.thingIDNumber == e.whoId) { wisher = c; break; }
            string what = null;
            if (e.kind >= 0) what = Come(home, e.kind);
            else if (wisher != null && wisher.mindState != null && wisher.mindState.inspirationHandler != null && !wisher.mindState.inspirationHandler.Inspired)
            {
                InspirationDef d = wisher.mindState.inspirationHandler.GetRandomAvailableInspirationDef();
                if (d != null && wisher.mindState.inspirationHandler.TryStartInspiration(d, "A wish of " + wisher.LabelShort + "'s, written in the wish book, came true."))
                    what = wisher.LabelShort + " has had an idea today, out of nowhere, the kind a wish turns into when it has waited long enough.";
            }
            if (what == null) what = Come(home, Choose(home));
            e.state = CameLater; e.came = GenTicks.TicksAbs;
            if (wisher != null) PitThoughts.Give(wisher, BookThought);
            int days = Math.Max(1, (GenTicks.TicksAbs - e.made) / GenDate.TicksPerDay);
            Find.LetterStack.ReceiveLetter("A wish in the book",
                "In the wish book, " + days + " days back, in the same hand as all the rest: " + Line(e) + "\n\nToday there is a small tick beside it, in the same ink. Nobody in the colony made it.\n\n" + what,
                LetterDefOf.PositiveEvent, new LookTargets(book));
        }

        static string Line(PitWishEntry e)
        {
            return (e.who ?? "Somebody") + " wished " + (e.what == null ? "" : "\"" + e.what + "\" ") + (e.where ?? "below") + ".";
        }

        static string Status(PitWishEntry e)
        {
            switch (e.state)
            {
                case CameTrue: return "It came true.";
                case CameLater: return "It came true, later.";
                case OnFloor: return "The coin is still on its way down.";
                case NotYet: return "Not yet, and the ink has gone pale.";
                default: return "Not yet.";
            }
        }

        public static string BookText(Thing book)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("WISHES");
            sb.AppendLine();
            PitLog log = PitLog.Get;
            if (log == null || log.wishBook.Count == 0)
            {
                sb.AppendLine("The pages are ruled and empty, but for one line on the first: \"that whoever finds this is happy.\"");
                return sb.ToString();
            }
            Map m = book == null ? null : book.MapHeld;
            int came = 0;
            for (int i = 0; i < log.wishBook.Count; i++)
            {
                PitWishEntry e = log.wishBook[i];
                if (e.state == CameTrue || e.state == CameLater) came++;
                string day = "";
                if (m != null) { try { day = GenDate.DateFullStringAt(e.made, Find.WorldGrid.LongLatOf(m.Tile)) + ". "; } catch (Exception) { day = ""; } }
                sb.AppendLine(day + Line(e) + " " + Status(e));
                sb.AppendLine();
            }
            sb.AppendLine(log.wishBook.Count + " wish" + (log.wishBook.Count == 1 ? "" : "es") + " written; " + came + " come true.");
            return sb.ToString();
        }

        // what comes down in a bucket
        static void Down(Map map, Thing bucket, Pawn p)
        {
            if (BookDown(map, p)) return;
            ThingDef def = null; int count = 1; string what;
            float r = Rand.Value;
            if (r < 0.2f) { def = ThingDefOf.Gold; count = Rand.RangeInclusive(3, 8); what = "a ring, and some gold crumbs, as if somebody had wished a ring down and then thought better of it"; }
            else if (r < 0.38f) { def = ThingDefOf.MedicineHerbal; count = Rand.RangeInclusive(2, 4); what = "a bundle of herbs tied with a red thread, and a scrap of paper: \"for whoever is sick down there\""; }
            else if (r < 0.54f) { def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitBottle"); what = "a corked bottle with a note in it: somebody up there is writing to the bottom of the well"; }
            else if (r < 0.68f) { def = ThingDefOf.MealSimple; what = "a meal wrapped in a cloth, still warm: somebody up there feeds the well"; }
            else if (r < 0.8f) { def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl"); what = "a pearl, lost off a necklace, that has been falling a very long time"; }
            else { def = ThingDefOf.Silver; count = Rand.RangeInclusive(20, 45); what = "a whole purse of coins, with no wish on any of them: somebody threw away their money on purpose"; }
            if (def == null) { def = ThingDefOf.Silver; count = 20; what = "a few coins"; }
            Thing t = ThingMaker.MakeThing(def);
            t.stackCount = Math.Min(count, def.stackLimit);
            if (!GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near)) return;
            Find.LetterStack.ReceiveLetter("Something down the well",
                p.LabelShort + " has waited by one of the hanging buckets on the wishing floor. The rope jerked, twice, as if somebody far up had let it go a little, and when " + p.LabelShort + " looked in, there was " + what + ".\n\nNobody up there can know there is anyone down here. Probably.",
                LetterDefOf.PositiveEvent, new LookTargets(t));
        }
    }

    // A BLANK COIN: make a wish and throw it into the crystal water from the beach (round 619)
    public class CompUseEffect_PitWishCoin : CompUseEffect
    {
        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            PitBottles pb = PitBottles.Get;
            Map m = parent.MapHeld;
            if (pb == null) return false;
            if (pb.wishKind >= 0) return "A wish is already down the well; it has to be found first, on the wishing floor.";
            if (m == null || m != CesspitDiving.Surface()) return "Only from the cesspit's beach.";
            foreach (IntVec3 c in GenRadial.RadialCellsAround(parent.PositionHeld, 3f, true))
                if (c.InBounds(m) && CesspitFish.IsCrystal(c, m)) return true;
            return "Only within a few steps of the crystal water.";
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            PitBottles pb = PitBottles.Get;
            if (pb == null || usedBy == null) return;
            pb.wishKind = PitWishes.Choose(usedBy.MapHeld);
            pb.wishBy = usedBy.LabelShort;
            PitWishes.Write(usedBy, PitWishes.KindWords[pb.wishKind], "on a blank coin, and threw it into the crystal water from the beach", pb.wishKind, PitWishes.OnFloor);
            Find.LetterStack.ReceiveLetter("A wish down the well",
                usedBy.LabelShort + " has scratched a wish on the blank coin, \"" + PitWishes.KindWords[pb.wishKind] + "\", and thrown it into the crystal water. It went down and down, glinting, and did not stop.\n\nSomewhere below the unbottom is a floor of every coin ever thrown down a well. When a diver next scoops up coins there, this one will be among them.",
                LetterDefOf.NeutralEvent, usedBy);
        }
    }

    // A STRANGER'S WISH COIN (round 1308): whose wish it is, and the granting of it
    public class CompProperties_StrangerCoin : CompProperties
    {
        public CompProperties_StrangerCoin() { compClass = typeof(CompStrangerCoin); }
    }

    public class CompStrangerCoin : ThingComp
    {
        public Faction faction;
        public string place, wish;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_References.Look(ref faction, "osStrangerFaction");
            Scribe_Values.Look(ref place, "osStrangerPlace");
            Scribe_Values.Look(ref wish, "osStrangerWish");
        }

        public override bool AllowStackWith(Thing other) { return false; }

        public override string TransformLabel(string label)
        {
            return place == null ? label : label + " (" + place + ")";
        }

        public override string CompInspectStringExtra()
        {
            if (wish == null) return null;
            return "Scratched on it: \"" + wish + ".\"" + (faction == null ? "" : "\nFrom " + (place ?? "somewhere") + ", of " + faction.Name + ".");
        }
    }

    public class CompUseEffect_PitStrangerCoin : CompUseEffect
    {
        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            Map m = parent.MapHeld;
            if (m == null || m != CesspitDiving.Surface()) return "Only from the cesspit's beach.";
            foreach (IntVec3 c in GenRadial.RadialCellsAround(parent.PositionHeld, 3f, true))
                if (c.InBounds(m) && CesspitFish.IsCrystal(c, m)) return true;
            return "Only within a few steps of the crystal water.";
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            CompStrangerCoin c = parent.GetComp<CompStrangerCoin>();
            if (c == null || usedBy == null) return;
            string body = usedBy.LabelShort + " has thrown the stranger's coin back into the crystal water, wishing it, for them, \"" + (c.wish ?? "whatever it was") + "\". It went down and down, glinting.";
            if (c.faction != null && !c.faction.defeated && !c.faction.IsPlayer)
            {
                try { c.faction.TryAffectGoodwillWith(Faction.OfPlayer, PitWishes.StrangerGoodwill, false, false); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a stranger's wish: " + e, 81224523); }
                PitWishes.Write(usedBy, c.wish, "for somebody in " + (c.place ?? "a place the colony knows") + ", on their coin, and threw it back into the crystal water", -1, PitWishes.CameTrue);
                body += "\n\nFar off, in " + (c.place ?? "a place the colony knows") + ", something has gone right for somebody, and nobody there can say why. But they have started to think a little better of the colony by the sea. (" + c.faction.Name + ": goodwill +" + PitWishes.StrangerGoodwill + ")";
            }
            else
            {
                body += "\n\nWhoever wished it is gone now, and so are the people they wished it for. Still.";
                PitWishes.Write(usedBy, c.wish, "for somebody in " + (c.place ?? "a place that is gone") + ", on their coin, and threw it back into the crystal water", -1, PitWishes.NotYet);
            }
            Find.LetterStack.ReceiveLetter("A stranger's wish", body, LetterDefOf.PositiveEvent, usedBy);
        }
    }

    // A WISH, WRITTEN DOWN (round 1631): one line of the wish book (PitLog.wishBook)
    public class PitWishEntry : IExposable
    {
        public string who, what, where;
        public int whoId = -1, kind = -1, state, made, came = -1, due = -1;

        public void ExposeData()
        {
            Scribe_Values.Look(ref who, "who");
            Scribe_Values.Look(ref what, "what");
            Scribe_Values.Look(ref where, "where");
            Scribe_Values.Look(ref whoId, "whoId", -1);
            Scribe_Values.Look(ref kind, "kind", -1);
            Scribe_Values.Look(ref state, "state", 0);
            Scribe_Values.Look(ref made, "made", 0);
            Scribe_Values.Look(ref came, "came", -1);
            Scribe_Values.Look(ref due, "due", -1);
        }
    }

    // THE WISH BOOK (round 1631): read it; kept at home, it sees to the wishes still waiting in it
    public class CompProperties_PitWishBook : CompProperties
    {
        public CompProperties_PitWishBook() { compClass = typeof(CompPitWishBook); }
    }

    public class CompPitWishBook : ThingComp
    {
        public override void CompTickRare()
        {
            base.CompTickRare();
            try { PitWishes.BookTick(parent); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the wish book: " + e, 81237931); }
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo g in base.CompGetGizmosExtra()) yield return g;
            yield return new Command_Action
            {
                defaultLabel = "Read the wish book",
                defaultDesc = "Every wish made below, with the day and the place, and what became of it.",
                icon = parent.def.uiIcon,
                action = delegate { Find.WindowStack.Add(new Dialog_MessageBox(PitWishes.BookText(parent))); }
            };
        }

        public override string CompInspectStringExtra()
        {
            PitLog log = PitLog.Get;
            if (log == null) return null;
            int came = 0, waiting = 0;
            for (int i = 0; i < log.wishBook.Count; i++)
            {
                int st = log.wishBook[i].state;
                if (st == PitWishes.CameTrue || st == PitWishes.CameLater) came++;
                else if (st == PitWishes.Waiting || st == PitWishes.OnFloor) waiting++;
            }
            return "Wishes written in it: " + log.wishBook.Count + ", of which " + came + " have come true" + (waiting > 0 ? " and " + waiting + " are waiting." : ".");
        }

        public override void PostDestroy(DestroyMode mode, Map previousMap)
        {
            base.PostDestroy(mode, previousMap);
            PitLog log = PitLog.Get;
            if (log != null) log.wishBookSent = false;      // the well may send another
        }
    }
}
