// BOTTLES ON THE BEACH (round 604). The old town's divers (PitHistory) wrote notes before they went down, and put them
// in bottles, and the cesspit gives the bottles back. Every four days or so a bottle washes up on the cesspit's beach,
// at the edge of the crystal water, and a message says so. Read (a colonist uncorks it, "read the note"), it gives a
// letter: one of the old divers' notes, never the same twice until all have been read (then the old ones again, in
// a different hand). Some of the notes are warnings about what the colony will meet down there. About one bottle in
// three has something else in it too: a little silver, a sea pearl, or a pressure charm someone never got to wear.
//
// WRITING BACK (round 605). A bottle that has been read is left, empty, where it was opened. Carried back to the
// cesspit's beach (within three cells of the crystal water), a colonist can write a note in it and throw it in, and it
// sinks at once. Two to four days later a bottle with a red-sealed cork washes up: a reply, to them by name, from
// somewhere below (the field of bells, the drowned library, the egg orchard, the open eye, if the colony has been),
// and there is always something in it with the reply. One letter out at a time.
// A PEN-FRIEND BELOW (round 1298). Every note a colonist throws down adds to "writes to the deep" (OS_PitPenFriend), a
// hediff that shows from the third: from then on the replies to them come back sooner (one to two days, not two to
// four), and opening one addressed to them is a lift (OS_PitThought_PenFriendReply, +6 for three days).
// LETTERS FROM THE WELL (round 1296). The note that completes the set (every one of the old divers' notes read once)
// is the last: whoever reads it binds the lot into a book, and it is put down beside them, packed to be placed. The
// book stands open on a little stand: something to look at (beauty), and a quiet recreation for whoever sits by it and
// reads (JoyGiver, as the guest book). Once a game.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class PitBottles : GameComponent
    {
        public const string Bottle = "OS_PitBottle";
        public const int Every = 240000;
        public int next = -1;
        public List<int> read = new List<int>();
        public bool ticketed;                        // a fair ticket for postage instead (round 1397)
        public bool stamped;                         // a stamp on the note: postage paid (round 1368)
        public int replyAt = -1, replies;           // writing back (round 605)
        public bool bound;                          // Letters from the Well, made (round 1296)
        public string askDef, askFrom, askName, thanksFor;     // a quest by bottle (PitBottleAsk, round 1297)
        public Pawn writerPawn;                     // who wrote the note out (a pen-friend below, round 1298)
        // the reply to a stamped note brings a stamp back: one the album hasn't got, if any (round 1368)
        public static string Franked(Pawn usedBy)
        {
            PitLog log = PitLog.Get;
            ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(PitPost.StampDef);
            if (sd == null || !usedBy.Spawned) return "";
            var missing = new List<int>();
            for (int i = 0; i < PitPost.Stamps.Length; i++) if (log == null || !log.stamps.Contains(i)) missing.Add(i);
            Thing s = ThingMaker.MakeThing(sd);
            CompPitStamp c = s.TryGetComp<CompPitStamp>();
            if (c == null) return "";
            c.design = missing.Count > 0 ? missing.RandomElement() : Rand.Range(0, PitPost.Stamps.Length);
            GenPlace.TryPlaceThing(s, usedBy.Position, usedBy.Map, ThingPlaceMode.Near);
            return "\n\nThe note had come back first class, and on the corner of the reply, stuck on very straight, is a stamp: " + c.Name + "." + (missing.Count > 0 ? " The album hasn't got that one." : "");
        }

        public const string PenFriend = "OS_PitPenFriend";
        public const float PenFriendAt = 3f;
        public static bool IsPenFriend(Pawn p)
        {
            if (p == null || p.health == null) return false;
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(PenFriend);
            Hediff got = h == null ? null : p.health.hediffSet.GetFirstHediffOfDef(h);
            return got != null && got.Severity >= PenFriendAt;
        }
        public int askCount;
        public string writer, replyFor;
        public string wishBy;                       // a wish thrown down the well from the beach (PitWishes, round 619)
        public int wishKind = -1;
        public List<Thing> fallen = new List<Thing>();      // colonists' bodies left on a layer, rising to the beach (PitStrand, round 1117)
        public List<int> fallenAt = new List<int>();
        public List<int> givenBack = new List<int>();       // ids of the fallen given back, until they are buried at home (PitStrand, round 1602)
        public List<string> lost = new List<string>();      // "name|gear" of each one left on a layer (PitLostStatue, round 1262)
        public const string Empty = "OS_PitBottleEmpty", Reply = "OS_PitBottleReply";

        public static readonly string[] Notes =
        {
            "To whoever finds this: the brood oviraptors do not mind you looking at the eggs. They mind you taking them.",
            "Ninth day below. In the sea that is upside down the bubbles fall. I have stopped trying to understand it and started breathing them.",
            "If the bells all ring at once, stand still. Something comes to see what they rang for.",
            "The choir sings for the angler with the bone baton, and while they sing nothing will touch you. I slept right through one. Best sleep of my life.",
            "Do not eat the puffer unless the cook is good. Ask me how I know. (You can't. I am writing this from a long way down.)",
            "The tall white fish hum. The statues do not. If a statue hums, run.",
            "I found my own name in a book in the drowned library, and a date. It is tomorrow's.",
            "My partner walked into the black in the middle of the eye and came back knowing how to sing. We are not a singing family.",
            "Up in the town they say the cesspit is a joke name. It is not a joke to the things that live in it.",
            "The hatchlings grow into whatever they like. I watched one become a crab, all at once, and it looked as surprised as I was.",
            "Tell my sister I got to the eighth floor and it was lovely. Do not tell her about the ninth.",
            "Keep the gold roe cold. That is all. Keep it cold.",
            "There is a moon below the upside-down sea. You have to look for a long time. I looked for a long time.",
            "Whatever is breathing in the beating heart is asleep. Be quiet down there.",
            "The big-eyed spiders hang over you with their nets. Look up as well as down.",
            "We let the bells down on chains, and we pulled up chains. Tomorrow I am going down in the last bell myself. If you are reading this, the chain held.",
            "The eye is open. It has been open the whole time. I think it is lonely.",
            "I traded my lamp to a shrimp for directions. The directions were good.",
            "If you are reading this you are on the beach. Look at the water. Is it clear? Then it is still working.",
            "Nothing down there is kept. Not the floors, not the fish, not us. Only what you carry up.",
        };

        public PitBottles(Game g) { }
        public static PitBottles Get { get { return Current.Game == null ? null : Current.Game.GetComponent<PitBottles>(); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref next, "osBottleNext", -1);
            Scribe_Collections.Look(ref read, "osBottleRead", LookMode.Value);
            if (read == null) read = new List<int>();
            Scribe_Values.Look(ref replyAt, "osBottleReplyAt", -1);
            Scribe_Values.Look(ref stamped, "osBottleStamped", false);
            Scribe_Values.Look(ref ticketed, "osBottleTicketed", false);
            Scribe_Values.Look(ref replies, "osBottleReplies", 0);
            Scribe_Values.Look(ref writer, "osBottleWriter");
            Scribe_Values.Look(ref replyFor, "osBottleReplyFor");
            Scribe_Values.Look(ref wishBy, "osWishBy");
            Scribe_Values.Look(ref wishKind, "osWishKind", -1);
            Scribe_Values.Look(ref bound, "osBottleBound");
            Scribe_Values.Look(ref askDef, "osBottleAskDef");
            Scribe_Values.Look(ref askFrom, "osBottleAskFrom");
            Scribe_Values.Look(ref askName, "osBottleAskName");
            Scribe_Values.Look(ref askCount, "osBottleAskCount");
            Scribe_Values.Look(ref thanksFor, "osBottleThanksFor");
            Scribe_References.Look(ref writerPawn, "osBottleWriterPawn");
            Scribe_Collections.Look(ref fallen, "osPitFallen", LookMode.Deep);
            Scribe_Collections.Look(ref fallenAt, "osPitFallenAt", LookMode.Value);
            if (fallen == null) fallen = new List<Thing>();
            if (fallenAt == null) fallenAt = new List<int>();
            Scribe_Collections.Look(ref givenBack, "osPitGivenBack", LookMode.Value);
            if (givenBack == null) givenBack = new List<int>();
            Scribe_Collections.Look(ref lost, "osPitLostNames", LookMode.Value);
            if (lost == null) lost = new List<string>();
            if (Scribe.mode == LoadSaveMode.PostLoadInit && fallenAt.Count != fallen.Count) { fallen.Clear(); fallenAt.Clear(); }
        }

        public override void GameComponentTick()
        {
            if (Find.TickManager.TicksGame % 250 == 77)
            {
                try { PitStage.Fans(); }        // a star's fans follow them to the beach (PitStage.cs, round 1377)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a star's fans: " + e, 81224567); }
            }
            if (Find.TickManager.TicksGame % 2500 != 1777) return;
            try { Check(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] bottles on the beach: " + e, 81223999); }
            try { PitLost.Dawn(); }        // the claimed whale at dawn (PitLost.cs, round 636)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the whale at dawn: " + e, 81224029); }
            try { PitLost.Uncalled(); }        // left-behind things nobody will call for (PitLost.cs, round 638)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the uncalled-for: " + e, 81224031); }
            try { PitPost.Fortunes(); }        // a fortune that comes true (PitPost.cs, round 1331)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a fortune coming true: " + e, 81224537); }
            try { PitLost.Graves(); }        // a lost thing on its owner's grave (PitLost.cs, round 633)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a lost thing on a grave: " + e, 81224024); }
            try { PitPost.Philatelist(); }        // a philatelist comes for the framed album (PitPost.cs, round 1367)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the philatelist: " + e, 81224562); }
            try { PitStage.Notices(); }        // the morning paper's review (PitStage.cs, round 1352)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the morning paper's review: " + e, 81224551); }
            try { PitStage.UnderstudyUp(); }        // the understudy follows the applause home (PitStage.cs, round 1354)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the understudy on the beach: " + e, 81224553); }
            try { PitStation.CatHour(); }        // the station cat at home (PitStation.cs, round 1435)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the station cat at home: " + e, 81237117); }
            try { PitStation.Globes(); }        // the full set of snow globes (PitStation.cs, round 1434)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the full set of snow globes: " + e, 81237116); }
            try { PitStars.Forecast(); }        // the weather coming, through the keeper's telescope (PitStars.cs, round 1431)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the weather coming: " + e, 81237113); }
            try { PitMenagerie.Trays(); }        // the peanut-seller's tray keeps peanut crabs fresh (PitMenagerie.cs, round 1422)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the peanut-seller's tray, hourly: " + e, 81237104); }
            try { PitMenagerie.Rings(); }        // the mermaid's ring: its wearer dreams of her (PitMenagerie.cs, round 1506)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the mermaid's ring, hourly: " + e, 81237310); }
            try { PitMenagerie.BarBroom(); }        // jumbo's broom sweeps the sushi bar every morning (PitMenagerie.cs, round 1411)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the broom at the sushi bar: " + e, 81237092); }
            try { PitClock.Stroke(); }        // up like clockwork at six (PitClock.cs, round 1389)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] waking like clockwork: " + e, 81237072); }
            try { PitClock.GrandfatherUp(); }        // the grandfather follows the winders up (PitClock.cs, round 1382)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the grandfather on the beach: " + e, 81237067); }
            try { PitStage.Proscenium(); }        // the curtain jellies stay after the gala (PitStage.cs, round 1380)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the proscenium: " + e, 81237066); }
            try { PitStage.Company(); }        // the drowned company on the beach (PitStage.cs, round 657)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned company: " + e, 81224050); }
            try { PitStage.Dusk(); }        // the diva's song at dusk (PitStage.cs, round 652)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the diva's song at dusk: " + e, 81224044); }
            try { PitAquarium.Noon(); }        // the last exhibit at noon (PitAquarium.cs, round 628)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the last exhibit at noon: " + e, 81224018); }
            try { PitStrand.GiveBack(); }        // the fallen float up (PitStrand.cs, round 1117)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the fallen floating up: " + e, 81224379); }
            try { PitStrand.Dawn(); }        // what the cesspit leaves on its strand at dawn (PitStrand.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the strand at dawn: " + e, 81224378); }
        }

        void Check()
        {
            Map m = CesspitDiving.Surface();
            if (m == null) return;
            int now = Find.TickManager.TicksGame;
            if (replyAt > 0 && now >= replyAt) Answer(m);
            try { PitBottleAsk.Check(this, m); }        // A QUEST BY BOTTLE (round 1297)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a request by bottle: " + e, 81224513); }
            if (next < 0) { next = now + Every / 2; return; }
            if (now < next) return;
            next = now + (int)(Every * Rand.Range(0.75f, 1.25f));
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Bottle);
            IntVec3 at;
            if (def == null || !Shore(m, out at)) return;
            Thing b = GenSpawn.Spawn(ThingMaker.MakeThing(def), at, m);
            Messages.Message("A bottle has washed up on the cesspit's beach, with a note in it.", new LookTargets(b), MessageTypeDefOf.PositiveEvent, false);
        }

        void Answer(Map m)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Reply);
            IntVec3 at;
            if (def == null || !Shore(m, out at)) return;
            replyAt = -1;
            replyFor = writer;
            Thing b = GenSpawn.Spawn(ThingMaker.MakeThing(def), at, m);
            Messages.Message("A bottle with a red-sealed cork has washed up on the cesspit's beach: a reply, addressed to " + (writer ?? "the colony") + ".", new LookTargets(b), MessageTypeDefOf.PositiveEvent, false);
        }

        public static readonly string[] Replies =
        {
            "Dear {0}. We got your letter. Nobody has written to us in a long time. It is dark here, but we read it by the light of the jellies, all of us, twice. Write again.|the field of bells",
            "{0}: your handwriting is very like that of someone who used to dive here. Are you quite sure you have not been down before?|the drowned library",
            "To {0}, on the beach. Thank you. We have put your letter with the others, on a plinth, facing down. There are a great many others.|the drowned hall",
            "Dear {0}. The hatchlings ate a corner of your letter; sorry. The rest of it we have hung on a branch.|the egg orchard",
            "{0}, we read it upside down, which is the right way up here, and we liked it very much.|the upside-down sea",
            "Dear {0}. Your letter was too short. Next time, more about the sun.|the pressing dark",
            "{0}. Yes.|the open eye",
            "Dear {0}. We are sending back something of yours that you dropped down here, a long time ago, before you were born.|the unbottom",
        };

        // the next reply (in order, then any), and its sender
        public string NextReply(out string from)
        {
            int k = replies < Replies.Length ? replies : Rand.Range(0, Replies.Length);
            replies++;
            string[] parts = Replies[k].Split('|');
            from = parts[1];
            PitLog l = PitLog.Get;
            if (from == "the open eye" && (l == null || !l.answered)) from = "something below the strata";
            return string.Format(parts[0], replyFor ?? "whoever wrote");
        }

        // dry sand at the edge of the crystal water
        public static bool Shore(Map m, out IntVec3 at)
        {
            return CellFinderLoose.TryGetRandomCellWith(c =>
            {
                if (!c.Standable(m) || c.GetTerrain(m).IsWater || CesspitFish.IsCrystal(c, m) || c.GetFirstItem(m) != null) return false;
                for (int i = 0; i < 4; i++)
                {
                    IntVec3 n = c + GenAdj.CardinalDirections[i];
                    if (n.InBounds(m) && CesspitFish.IsCrystal(n, m)) return true;
                }
                return false;
            }, m, 3000, out at);
        }

        // the next note: one not read yet, else any (in a different hand)
        public string Next(out bool again)
        {
            var fresh = new List<int>();
            for (int i = 0; i < Notes.Length; i++) if (!read.Contains(i)) fresh.Add(i);
            again = fresh.Count == 0;
            int k = again ? Rand.Range(0, Notes.Length) : fresh.RandomElement();
            if (!again) read.Add(k);
            return Notes[k];
        }
    }

    public class CompUseEffect_PitBottle : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            PitBottles pb = PitBottles.Get;
            if (pb == null || usedBy == null) return;
            bool again;
            string note = pb.Next(out again);
            string extra = "";
            if (usedBy.Spawned && Rand.Chance(0.35f))
            {
                Thing t = null;
                float r = Rand.Value;
                if (r < 0.5f) { t = ThingMaker.MakeThing(ThingDefOf.Silver); t.stackCount = Rand.RangeInclusive(15, 40); extra = "\n\nRolled up with the note: " + t.stackCount + " silver, old coins with a well stamped on them."; }
                else if (r < 0.8f) { ThingDef p = DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl"); if (p != null) { t = ThingMaker.MakeThing(p); extra = "\n\nRolled up with the note: a sea pearl."; } }
                else { ThingDef c = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitCharm"); if (c != null) { t = ThingMaker.MakeThing(c); extra = "\n\nRolled up with the note: a pressure charm, never worn."; } }
                if (t != null) GenPlace.TryPlaceThing(t, usedBy.Position, usedBy.Map, ThingPlaceMode.Near);
            }
            if (!again && !pb.bound && pb.read.Count >= PitBottles.Notes.Length && usedBy.Spawned)      // LETTERS FROM THE WELL (round 1296)
            {
                ThingDef bookDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitLettersBook");
                if (bookDef != null)
                {
                    pb.bound = true;
                    Thing book = ThingMaker.MakeThing(bookDef);
                    GenPlace.TryPlaceThing(MinifyUtility.MakeMinified(book), usedBy.Position, usedBy.Map, ThingPlaceMode.Near);
                    extra += "\n\nWith that, the colony has read every note the old divers left. " + usedBy.LabelShort + " has gathered them up, the faded ones and the ones in a steady hand, and bound them into a book: Letters from the Well.";
                }
            }
            ThingDef empty = DefDatabase<ThingDef>.GetNamedSilentFail(PitBottles.Empty);
            if (empty != null && usedBy.Spawned) GenPlace.TryPlaceThing(ThingMaker.MakeThing(empty), usedBy.Position, usedBy.Map, ThingPlaceMode.Near);
            Find.LetterStack.ReceiveLetter("A note in a bottle",
                usedBy.LabelShort + " has uncorked the bottle from the cesspit's beach. The note inside is " + (again ? "one the colony has read before, word for word, but in a different hand" : "in faded ink, from one of the old town's divers") + ":\n\n\"" + note + "\"" + extra,
                LetterDefOf.NeutralEvent, usedBy);
        }
    }

    // WRITING BACK: the empty bottle, a note written and thrown into the crystal water from the beach
    public class CompUseEffect_PitBottleThrow : CompUseEffect
    {
        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            PitBottles pb = PitBottles.Get;
            Map m = parent.MapHeld;
            if (pb == null) return false;
            if (pb.replyAt > 0) return "A note is already out in the water; wait for the reply.";
            if (m == null || m != CesspitDiving.Surface()) return "Only from the cesspit's beach.";
            IntVec3 at = parent.PositionHeld;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(at, 3f, true))
                if (c.InBounds(m) && CesspitFish.IsCrystal(c, m)) return true;
            return "Only within a few steps of the crystal water.";
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            PitBottles pb = PitBottles.Get;
            if (pb == null || usedBy == null) return;
            pb.writer = usedBy.LabelShort;
            pb.writerPawn = usedBy;
            bool was = PitBottles.IsPenFriend(usedBy);
            try      // A PEN-FRIEND BELOW (round 1298)
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(PitBottles.PenFriend);
                if (h != null && usedBy.health != null)
                {
                    Hediff got = usedBy.health.hediffSet.GetFirstHediffOfDef(h);
                    if (got == null) { got = HediffMaker.MakeHediff(h, usedBy); got.Severity = 1f; usedBy.health.AddHediff(got); }
                    else got.Severity += 1f;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a pen-friend below: " + e, 81224515); }
            bool now = PitBottles.IsPenFriend(usedBy);
            pb.replyAt = Find.TickManager.TicksGame + (now ? Rand.Range(60000, 120000) : Rand.Range(120000, 240000));
            // POSTAGE PAID (round 1368): a clean drowned stamp in the writer's pocket goes on the note. The post office below
            // takes it: the reply comes in half a day, and the answer comes with a stamp the album hasn't got, if there is one.
            pb.stamped = false;
            try
            {
                ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(PitPost.StampDef);
                if (sd != null && usedBy.inventory != null)
                    foreach (Thing t in usedBy.inventory.innerContainer)
                    {
                        CompPitStamp c = t.def == sd ? t.TryGetComp<CompPitStamp>() : null;
                        if (c == null || c.cancelled || c.misprint) continue;      // never a misprint (round 1401)
                        t.SplitOff(1).Destroy(DestroyMode.Vanish);
                        pb.stamped = true;
                        pb.replyAt = Find.TickManager.TicksGame + Rand.Range(10000, 20000);
                        break;
                    }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a stamp on a note: " + e, 81224564); }
            // POSTAGE IN TICKETS (round 1397): no clean stamp, but a drowned fair ticket in the pocket, and that will do:
            // the post office below takes the fairground's tickets as well. First class all the same; no stamp comes back.
            pb.ticketed = false;
            if (!pb.stamped)
            {
                try
                {
                    ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(PitFair.TicketDef);
                    if (td != null && usedBy.inventory != null)
                        foreach (Thing t in usedBy.inventory.innerContainer)
                        {
                            if (t.def != td) continue;
                            t.SplitOff(1).Destroy(DestroyMode.Vanish);
                            pb.ticketed = true;
                            pb.replyAt = Find.TickManager.TicksGame + Rand.Range(10000, 20000);
                            break;
                        }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a ticket for postage: " + e, 81237078); }
            }
            Messages.Message(usedBy.LabelShort + " has written a note, " + (pb.stamped ? "licked one of the drowned stamps and stuck it in the corner, " : pb.ticketed ? "having no stamp, pinned one of the drowned fair's tickets to it for the postage, " : "") + "corked it into the bottle and thrown it into the crystal water. It sank at once, straight down."
                + (pb.stamped || pb.ticketed ? " Postage paid: it will go first class." : "")
                + (now && !was ? " They have written down so often now that somebody below looks out for their hand: they write to the deep." : ""), usedBy, MessageTypeDefOf.NeutralEvent, false);
        }
    }

    // the reply: a letter, and always something with it
    public class CompUseEffect_PitBottleReply : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            PitBottles pb = PitBottles.Get;
            if (pb == null || usedBy == null) return;
            string from;
            string text = pb.NextReply(out from);
            if (pb.writerPawn != null && PitBottles.IsPenFriend(pb.writerPawn)) PitThoughts.Give(pb.writerPawn, "OS_PitThought_PenFriendReply");      // A PEN-FRIEND BELOW
            string thanks = null, ask = null;
            try { thanks = PitBottleAsk.Thanks(pb, usedBy); ask = PitBottleAsk.Ask(pb, from); }      // A QUEST BY BOTTLE (round 1297)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a request in a reply: " + e, 81224514); }
            Thing gift = null; string what = null;
            float r = Rand.Value;
            if (r < 0.35f) { gift = ThingMaker.MakeThing(ThingDefOf.Silver); gift.stackCount = Rand.RangeInclusive(30, 80); what = gift.stackCount + " old silver coins, stamped with a well"; }
            else if (r < 0.7f) { ThingDef p = DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl"); if (p != null) { gift = ThingMaker.MakeThing(p); gift.stackCount = Rand.RangeInclusive(1, 2); what = gift.stackCount == 1 ? "a sea pearl" : "two sea pearls"; } }
            else { ThingDef c = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitCharm"); if (c != null) { gift = ThingMaker.MakeThing(c); what = "a pressure charm, knotted the old way"; } }
            if (gift != null && usedBy.Spawned) GenPlace.TryPlaceThing(gift, usedBy.Position, usedBy.Map, ThingPlaceMode.Near);
            string postage = "";
            if (pb.ticketed)
            {
                pb.ticketed = false;
                postage = "\n\nThe fair ticket it went down with is pinned to the reply, punched through: ADMIT ONE. Somebody down there went to the fair on it.";
            }
            if (pb.stamped)
            {
                pb.stamped = false;
                try { postage = PitBottles.Franked(usedBy); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a stamp in a reply: " + e, 81224565); }
            }
            ThingDef empty = DefDatabase<ThingDef>.GetNamedSilentFail(PitBottles.Empty);
            if (empty != null && usedBy.Spawned) GenPlace.TryPlaceThing(ThingMaker.MakeThing(empty), usedBy.Position, usedBy.Map, ThingPlaceMode.Near);
            Find.LetterStack.ReceiveLetter("A reply from below",
                usedBy.LabelShort + " has broken the red seal on the bottle. The reply is in a hand nobody knows, on paper that is still wet:\n\n\"" + text + "\"\n\n(signed: " + from + ")" + (what != null ? "\n\nWith it, wrapped in the note: " + what + "." : "") + postage + (thanks ?? "") + (ask ?? ""),
                LetterDefOf.PositiveEvent, usedBy);
        }
    }
}
