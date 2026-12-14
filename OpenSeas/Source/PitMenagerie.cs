// THE DROWNED MENAGERIE (round 710), a stratum below the unbottom. A travelling menagerie sunk with all its wagons:
// iron cages on great wooden wheels drawn up in a ring (OS_PitFeature_Cage), each with a painted board over it, THE SEA
// SERPENT, THE MERMAID (GENUINE), THE MAN-EATER, straw on every floor. By day keeper wrasse clean the cages, peanut
// crabs come out in the sawdust, and sawdust flounders lie hidden underfoot; at night the escapologist spiny eel gets
// out of every cage in turn, bars eels lie along the bars looking like bars, and the man-eater dhole, the man-eater, is
// out and hunting divers (an octopus and a tiger shark until redesign 82). Very rarely, old jumbo comes back.
//  - OPENING THE CAGES (round 710). By day a diver who works at a cage's lock (within Reach) Looks looks running gets
//    the door open, each cage once a dive (opened). One time in FreeOdds there is something inside, one of the
//    menagerie's day creatures, which comes out and swims off ("let something out of its cage", +3, stacking to three
//    at half); one time in ManEater it is the man-eater, a dhole, and it is out, now, in daylight; otherwise the
//    cage is empty but for straw. At night the locks are too dark to work (toldMenagerie, once a dive).
//  - THE PAINTED BOARD (round 711, Board, Sign). A cage opened by day gives up its painted board one time in BoardOdds
//    (OS_PitMenagerieBoard, minified at the cage, keeping its words): Beauty 8 at home; and set up within the sushi
//    bar's reach it brings diners in (+0.1, from SushiBar's review), to see THE MERMAID (GENUINE), which isn't there.
//  - OLD JUMBO ALIVE (round 712, Jumbo). While the rare visitor is on the layer: the man-eater keeps away (any man-eater
//    dhole within Cowed of him stops, and no cage opened has the man-eater in it); and a diver who stays beside him
//    (within PatReach) PatLooks looks pats him: "patted old jumbo" (+4), once a dive each, and he leans on them. A
//    letter the first time.
//  - JUMBO'S BROOM (round 713). Old jumbo butchered leaves his long grey whiskers, already bound to a stick as if he
//    knew (OS_PitJumboBroom). Once a day a colonist sweeps with it (CompUseEffect_PitJumboBroom): every bit of filth
//    within SweepRadius is gone, and some sawdust nobody can see besides.
//  - BY NIGHT (round 714, Bars). An escapologist spiny eel within PickReach of a cage picks its lock for the diver
//    working at it: the cage opens at night after all, and in one look ("*click*"; a message the first time,
//    toldEscape). And a diver who reaches for a cage bar at night beside a bars eel (within GrabReach) gets hold of the
//    eel instead: "*the bar moved!*", "the bar moved" (-1), once a dive each.
//  - THE KEEPER'S ROUND (round 715, Keeper). By day a diver who follows a keeper wrasse (within FollowReach)
//    FollowLooks looks running is led to a cage, the nearest unopened one to the wrasse (keeperCage, once a dive). That
//    cage, opened, has the keeper's keys in it (OS_PitKeeperKeys), always: a diver carrying the keys opens any cage in
//    the drowned menagerie in one look, by day or by night.
//  - FED AT SEVEN (round 716, Feed). At night a man-eater dhole that comes within FeedReach of a diver carrying
//    raw meat (or fish) takes the meat instead of the diver: up to FeedAmount is gone from the diver's pack, and the
//    dhole, fed, slinks off full (stunned Full ticks). "fed the man-eater" (+2), once a dive each; at seven in the
//    evening exactly it is on time, the way it was always fed, and the thought is the better one (+4).
//  - PEANUTS (round 717, Snacks, Peanut). Peanut crabs stocked within the sushi bar's reach go out salted in a bowl
//    on the counter, free with drinks (+0.1, from SushiBar's review). And a diver carrying peanut crabs within
//    ThrowReach of old jumbo throws him one, the way the bags on the floor were sold for: he catches it, and the diver
//    gets "threw old jumbo a peanut" (+3), once a dive each.
//  - THE MERMAID (GENUINE) (round 718, Mermaid). One time in MermaidOdds a cage whose board says THE MERMAID (GENUINE)
//    is telling the truth: she is in there, and looks at the diver, and says nothing, and goes, out past them and away,
//    and leaves a scale in the straw (OS_PitMermaidScale; a letter). At home, at night, anyone asleep in a room with
//    the scale in it dreams of her ("dreamt of the mermaid", +3).
//  - THE LAST PARADE (round 719), the finale. Once ever (PitLog.paradeDone), when AllCages cages (or all there are)
//    have been opened in one dive, the menagerie has its last parade: everything that was let out comes round the ring
//    together, ParadeSize of them, harmless, past the empty wagons (spawned at the last cage), with a drum somewhere;
//    everyone in the colony gets "the last parade" (+5, three days), a letter, and the menagerie's drum is left behind
//    (OS_PitParadeDrum): once a day a colonist beats it, and everyone awake within Earshot cheers up (DrumJoy).
//  - THE BROOM AT THE BAR (round 1411, BarBroom). Jumbo's whisker broom left within a sushi bar's stock radius sweeps
//    the bar on its own every morning at BroomHour, if it has not swept that day: all the filth in the bar's room
//    (or, outdoors, within the stock radius) is gone, and the broom counts as having swept (CompPitJumboBroom.last).
//    The bar's clean-kitchen review does the rest. A message the first time (PitLog.broomBarTold).
//  - OLD JUMBO'S FAVOURITE (round 1410, Favourite, Plod). A diver who pats old jumbo on PatDives separate dives
//    (PitLog.jumboPatDives) is his favourite for good (PitLog.jumboFriend), with a letter: from then, whenever he comes
//    back and they are on the layer, he heaves himself up and plods after them wherever they go (a Goto beside them,
//    re-aimed each look), unless he has gone home to his cage.
//    Round 1424: a peanut thrown to him on a dive counts as much as a pat (one a dive either way), and when his
//    favourite rests (lies down, or is down) he lies down beside them, and stays: "old jumbo lay down by me" (+3), once a dive.
//  - BACK IN TOWN (round 1428, Back). A year (BackAfter) after the last parade the menagerie comes back: the finale can
//    happen again (PitLog.paradeDone cleared, PitLog.seasonsBack counts the returns), a letter on the next menagerie dive
//    (PitLog.backTold), and a new board in the draw, BACK BY POPULAR DEMAND. A later parade has no second drum: the
//    colony has the one, and it beats by itself as they go round.
//  - PARADE DAY (round 1427, CompUseEffect_PitDrum.ParadeDay). The parade drum beaten at home with a steam organ and a
//    carousel horse both within Earshot of it makes a parade day, once in ParadeEvery: a colony party (the game's own
//    party, if one can start), "parade day" (+4) for every colonist on the map, and a message.
//  - NEW BOARDS (round 1426, Board words, Truer). Each time the colony finds a board telling the truth, somebody down
//    there paints a new one: after the mermaid (PitLog.mermaidFound) cages may say THE MERMAID (GENUINE, REALLY), and
//    after the man-eater (PitLog.manEaterMet) THE MAN-EATER (NO, REALLY). They are in the draw beside the old eight;
//    painted boards of them come home like the rest, and the ledger's reader is told the truth of them too. The
//    sideshow still counts only the old eight.
//  - ONE MORE GO ROUND (round 1425, Encore). The parade drum carried back down to the drowned menagerie, by a diver
//    within Reach of a cage, beats on its own the first look: everything let out comes back to the ring (every live
//    keeper wrasse, peanut crab, sawdust flounder and escapologist on the layer, and enough more out of the dark to make
//    EncoreMin), and goes once round the diver (each a Goto to its own place on a ring EncoreRing across), in step.
//    Everyone on the layer gets "one more go round" (+3), a message, once a dive (PitMapMemory.encore).
//  - THE MERMAID SEEN AGAIN (round 1423, Return). Once ever (PitLog.mermaidBack), at night, a diver carrying her
//    scale within Reach of any cage meets her there: she takes the scale back (it is gone), and leaves her comb in its
//    place (OS_PitMermaidComb, a beautiful thing to keep). "gave the mermaid back her scale" (+5), and a letter.
//  - THE PEANUT TRAY (round 1422, Tray, Trays). An empty cage, opened, may have the peanut-seller's tray in the straw
//    instead (TrayOdds, once a game: PitLog.trayFound; OS_PitPeanutTray). Hourly (from PitBottles), any colonist,
//    at home, in a caravan or below, who carries the tray keeps the peanut crabs in their pack fresh: their rot goes
//    back to nothing. A message the first time it is seen to work (PitLog.trayTold).
//  - THE FEEDING BUCKET (round 1421, Feed, Bucket). An empty cage, opened, may have the keeper's feeding bucket in
//    the straw (BucketOdds, once a game: PitLog.bucketFound; OS_PitFeedingBucket). A diver carrying it feeds the
//    man-eater from BucketReach instead of FeedReach: it smells the bucket, and comes to it, not to them.
//  - THE KEEPER'S LEDGER (round 1409, Ledger, Truth). The keys' cage has the keeper's ledger on the same nail
//    (OS_PitKeeperLedger). Read at home (CompUseEffect_PitKeeperLedger) it is the menagerie's real stock list, cage by
//    cage, in a neat brown hand: "read the keeper's ledger" (+2), and from then (PitLog.ledgerRead) every painted
//    board at home shows what the ledger says was really behind it.
//  - THE KEY TAGGED THE MAN-EATER (round 1404, Shut). A cage the man-eater came out of is remembered (manEaterCage).
//    From ShutWait ticks after it got out, a diver carrying the keeper's keys within Reach of that cage, while the man-eater is hunting within ShutReach of
//    it, finds the key tagged THE MAN-EATER: the man-eater goes back in, the door clangs shut and locks (it is gone
//    from the layer), "shut the man-eater back in" (+4), once a dive.
//  - LIKE A DOG (round 1403, Running, Heel). A diver who feeds the man-eater at seven on RunNeeded menagerie dives in a
//    row (an early feed breaks the run; PitLog.sevenRuns) is its friend for good (PitLog.manEaterFriend): from then,
//    whenever that diver is on the layer, every man-eater there stops hunting and trots at their heel (a Goto beside
//    them, re-aimed each look), and a man-eater let out of a cage comes out calm. A letter, once.
//  - THE MERMAID'S RING (round 1506, Rings). Her scale set in silver at a smithy (OS_PitMermaidRing: the scale and 30
//    silver, Crafting 6) makes a ring worn on the right hand: in the cesspit its wearer's air lasts an hour longer (PitGear
//    air 2500), and at home, asleep at night, they dream of her ("dreamt of the mermaid", checked hourly from PitBottles).
//  - THE KEEPER'S KEYS AT HOME (round 1583, KeysButton, Rattle). In a prison break, a colonist carrying the keeper's keys
//    has a button to rattle them: every prisoner breaking out within KeysEarshot stops dead at the sound, drops out of
//    the break, and waits where they stand to be taken back in. "rattled the keeper's keys" (+3).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;
using HarmonyLib;
using System.Reflection;
using System.Text;

namespace OpenSeas
{
    public static class PitMenagerie
    {
        public const string Key = "Menagerie", CageDef = "OS_PitFeature_Cage", SharkDef = "Fish_Pit_TigerShark", JumboDef = "Fish_Pit_SeaElephant";
        public const float Reach = 1.9f, FreeOdds = 0.45f, ManEater = 0.12f;
        public const int Looks = 3;
        static readonly string[] DayKinds = { "Fish_Pit_KeeperWrasse", "Fish_Pit_PeanutCrab", "Fish_Pit_SawdustFlounder" };
        static readonly string[] Boards = { "THE SEA SERPENT", "THE MERMAID (GENUINE)", "THE MAN-EATER", "THE TWO-HEADED COD", "THE FISH THAT SINGS", "THE LIVING FOSSIL", "THE BEAST OF THE DEEP", "THE WORLD'S SMALLEST WHALE" };

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CageDef);
            if (def == null) return;
            List<Thing> cages = map.listerThings.ThingsOfDef(def);
            if (cages.Count == 0) return;
            try { Back(map, cages); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the menagerie back in town: " + e, 81237110); }
            bool night = PitBiomes.NightNow();
            jumbo = null;
            if (!night)
            {
                try { Keeper(map, mem, cages); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the keeper's round: " + e, 81224105); }
            }
            if (night)
            {
                try { Feed(map, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] feeding the man-eater: " + e, 81224106); }
                try { Bars(map, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a bars eel: " + e, 81224104); }
                try { ShutIn(map, mem, cages); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the escapologist's joke: " + e, 81237076); }
                try { Return(map, cages); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the mermaid seen again: " + e, 81237105); }
            }
            try { Jumbo(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] old jumbo: " + e, 81237001); }
            try { Shut(map, mem, cages); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the key tagged the man-eater: " + e, 81237085); }
            try { Encore(map, mem, cages); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] one more go round: " + e, 81237107); }
            try { Heel(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the man-eater at heel: " + e, 81237084); }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Thing cage = null;
                for (int i = 0; i < cages.Count; i++)
                    if (cages[i].Position.InHorDistOf(p.Position, Reach) && !mem.opened.Contains(cages[i].thingIDNumber)) { cage = cages[i]; break; }
                if (cage == null) { mem.unlocking.Remove(p.thingIDNumber); continue; }
                bool keys = Carrying(p, KeysDef);
                FishPawn picker = night && !keys ? Near(map, EscDef, cage.Position, PickReach) : null;
                if (night && picker == null && !keys)
                {
                    if (!mem.toldMenagerie)
                    {
                        mem.toldMenagerie = true;
                        Messages.Message(p.LabelShort + " has felt for the padlock on a cage in the drowned menagerie, but in the dark there's no seeing to work it, and something on the other side of the bars has moved closer. By day the locks could be got open.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                int n;
                mem.unlocking.TryGetValue(p.thingIDNumber, out n);
                mem.unlocking[p.thingIDNumber] = ++n;
                if (n < (picker != null || keys ? 1 : Looks)) { MoteMaker.ThrowText(cage.DrawPos, map, "*click, scrape*", 2f); continue; }
                if (picker != null)
                {
                    MoteMaker.ThrowText(picker.DrawPos, map, "*click*", 3f);
                    if (!mem.toldEscape)
                    {
                        mem.toldEscape = true;
                        Messages.Message("An escapologist spiny eel has come sliding down the bars beside " + p.LabelShort + " in the dark of the drowned menagerie, put the little trunk of its snout into the padlock, and, click, it's open. Then it went in, and out through the bars at the back, and into the next cage along. While one is near, a cage can be opened at night, at once.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
                mem.unlocking.Remove(p.thingIDNumber);
                mem.opened.Add(cage.thingIDNumber);
                bool home = false;
                try { home = JumboHome(p, map, cage, cages, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] old jumbo going home: " + e, 81237075); }
                if (home) { }
                else if (cage.thingIDNumber == mem.keeperCage) Keys(p, map, cage);
                else Open(p, map, cage);
                PitLog log = PitLog.Get;
                if (log != null && !log.paradeDone && mem.opened.Count >= Math.Min(cages.Count, AllCages))
                {
                    log.paradeDone = true;
                    log.paradeAt = Find.TickManager.TicksGame;
                    log.backTold = false;
                    try { Parade(p, map, cage); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the last parade: " + e, 81224111); }
                }
            }
        }

        public const string BoardDef = "OS_PitMenagerieBoard";
        public const float BoardOdds = 0.35f, SignStars = 0.1f, SideshowStars = 0.35f;

        static void Board(Pawn p, Map map, Thing cage, string words)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BoardDef);
            if (def == null) return;
            Building_PitMenagerieBoard b = ThingMaker.MakeThing(def) as Building_PitMenagerieBoard;
            if (b == null) return;
            b.words = words;
            GenPlace.TryPlaceThing(def.Minifiable ? MinifyUtility.MakeMinified(b) : (Thing)b, cage.Position, map, ThingPlaceMode.Near);
            Messages.Message("The painted board over the cage, " + words + ", came away in " + p.LabelShort + "'s hands as the door opened. It could go home.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // from SushiBar's review: a menagerie board within the bar's reach
        public static float Sign(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BoardDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            // THE SIDESHOW (round 1372): every one of the menagerie's boards (all of Boards, each words different) in the
            // bar's reach and the bar is a sideshow: SideshowStars instead of SignStars, and its own line in the review.
            var seen = new HashSet<string>();
            for (int i = 0; i < all.Count; i++)
            {
                Building_PitMenagerieBoard b = all[i] as Building_PitMenagerieBoard;
                if (b != null && b.Spawned && b.words != null && Array.IndexOf(Boards, b.words) >= 0 && b.Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) seen.Add(b.words);
            }
            if (seen.Count >= Boards.Length)
            {
                why += ", the whole drowned menagerie's sideshow round the walls, THE SEA SERPENT to THE WORLD'S SMALLEST WHALE, every painted board of them, and half the room had come in just to read them all, and stayed to eat";
                return SideshowStars;
            }
            for (int i = 0; i < all.Count; i++)
            {
                Building_PitMenagerieBoard b = all[i] as Building_PitMenagerieBoard;
                if (b == null || !b.Spawned || !b.Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                why += ", having come in under a painted board that says " + (b.words ?? "THE SEA SERPENT") + ", to see it; it wasn't there, but the sushi was, and that was nearly as good";
                return SignStars;
            }
            return 0f;
        }

        public const string BroomDef = "OS_PitJumboBroom";

        // THE BROOM GOES HOME (round 1374): old jumbo's broom, carried down and swept round on the drowned menagerie's
        // own floor, turns up what the sawdust has hidden there for years: a handful of dropped peanuts (peanut crabs,
        // curled up asleep in it) and a lost fair ticket from the fairground next door. Once a dive (sweptMenagerie).
        public static string SweptHome(Pawn p, Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return "";
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null || mem.sweptMenagerie) return "";
            mem.sweptMenagerie = true;
            ThingDef nut = DefDatabase<ThingDef>.GetNamedSilentFail(PeanutDef), ticket = DefDatabase<ThingDef>.GetNamedSilentFail(PitFair.TicketDef);
            int n = Rand.RangeInclusive(3, 6);
            if (nut != null) { Thing t = ThingMaker.MakeThing(nut); t.stackCount = Math.Min(n, nut.stackLimit); GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near); }
            if (ticket != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(ticket), p.PositionHeld, map, ThingPlaceMode.Near);
            return p.LabelShort + " has swept round the drowned menagerie's own floor with old jumbo's whisker broom, the floor it was made for, and the sawdust has given up what it has been hiding for years: " + (nut != null ? n + " peanut crabs, curled up asleep in it, " : "") + (ticket != null ? "and a fair ticket, dropped by somebody on their way from the fairground next door, still good." : "and nothing else.");
        }
        public const float Cowed = 8f, PatReach = 2f, SweepRadius = 9f;
        public const int CowedTicks = 400, PatLooks = 3;
        static FishPawn jumbo;

        // OLD JUMBO GOES HOME (round 1393). The biggest cage (the first one there) was his. Open it while he is lying
        // near it (within JumboHomeReach) and he gets up, with a great deal of huffing, and goes in, and lies down on the
        // straw, content, and does not come out again this dive (stunned, resting). At the door he leaves the board that
        // hung over it, OLD JUMBO, and the coins the crowds threw him over the years, for whoever opened it, who is very
        // pleased ("let old jumbo home", +4). Instead of whatever else the cage would have had. Once a dive.
        public const float JumboHomeReach = 8f;
        public const string JumboHomeThought = "OS_PitThought_JumboHome";

        static bool JumboHome(Pawn p, Map map, Thing cage, List<Thing> cages, PitMapMemory mem)
        {
            if (mem.jumboHome || jumbo == null || jumbo.Dead || jumbo.Downed || !jumbo.Spawned || jumbo.Map != map) return false;
            Thing biggest = null;
            for (int i = 0; i < cages.Count; i++) if (biggest == null || cages[i].thingIDNumber < biggest.thingIDNumber) biggest = cages[i];
            if (cage != biggest || !cage.Position.InHorDistOf(jumbo.Position, JumboHomeReach)) return false;
            IntVec3 bed = CellFinder.StandableCellNear(cage.Position, map, 2f);
            if (!bed.IsValid) return false;
            mem.jumboHome = true;
            jumbo.Position = bed;
            jumbo.Notify_Teleported(true, true);
            if (jumbo.stances != null && jumbo.stances.stunner != null) jumbo.stances.stunner.StunFor(60000, null, false, false, false);
            MoteMaker.ThrowText(jumbo.DrawPos, map, "*settles in*", 4f);
            ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(BoardDef);
            if (bd != null)
            {
                Building_PitMenagerieBoard b = ThingMaker.MakeThing(bd) as Building_PitMenagerieBoard;
                if (b != null) { b.words = "OLD JUMBO"; GenPlace.TryPlaceThing(bd.Minifiable ? MinifyUtility.MakeMinified(b) : (Thing)b, p.Position, map, ThingPlaceMode.Near); }
            }
            Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
            silver.stackCount = Rand.RangeInclusive(30, 70);
            GenPlace.TryPlaceThing(silver, p.Position, map, ThingPlaceMode.Near);
            PitThoughts.Give(p, JumboHomeThought);
            Find.LetterStack.ReceiveLetter("Old jumbo goes home", p.LabelShort + " has got the padlock off the biggest cage in the drowned menagerie, the one old jumbo has been lying in front of all this time, and swung the door open.\n\nHe got up, with a great deal of huffing, and looked at " + p.LabelShort + ", and went in, past them, slowly, and turned round three times on the old straw, and lay down, and sighed, and shut his eyes. It was his. He will not come out again this dive.\n\nAt the door he left what he had: the painted board that hung over it, OLD JUMBO, and the coins the crowds threw him, years of them.", LetterDefOf.PositiveEvent, new LookTargets(jumbo));
            return true;
        }

        static void Jumbo(Map map, PitMapMemory mem)
        {
            var sharks = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null) continue;
                if (f.Fish.defName == JumboDef) jumbo = f;
                else if (f.Fish.defName == SharkDef) sharks.Add(f);
            }
            if (jumbo == null) return;
            int cowed = 0;
            for (int i = 0; i < sharks.Count; i++)
            {
                if (!sharks[i].Position.InHorDistOf(jumbo.Position, Cowed) || sharks[i].stances == null || sharks[i].stances.stunner == null) continue;
                sharks[i].stances.stunner.StunFor(CowedTicks, null, false, false, false);
                cowed++;
            }
            if (!mem.toldJumbo)
            {
                mem.toldJumbo = true;
                Find.LetterStack.ReceiveLetter("Old jumbo", "Old jumbo has come back to the drowned menagerie: a vast old grey seal, mottled and long-whiskered, who has gone to the biggest cage, whose door stands open, and lain down in front of it with a sigh that blew the straw about.\n\nWhile he is here the man-eater keeps its distance" + (cowed > 0 ? ", and is keeping it now" : "") + ", and no cage a diver opens will have it inside. He doesn't mind being patted. He seems to have missed it.", LetterDefOf.PositiveEvent, new LookTargets(jumbo));
            }
            if (Rand.Chance(0.15f)) MoteMaker.ThrowText(jumbo.DrawPos, map, Rand.Bool ? "*huff*" : "*a long sigh*", 2.5f);
            try { Peanut(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a peanut for old jumbo: " + e, 81224108); }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.patted.Contains(p.thingIDNumber)) continue;
                if (!p.Position.InHorDistOf(jumbo.Position, PatReach)) { mem.patting.Remove(p.thingIDNumber); continue; }
                int n;
                mem.patting.TryGetValue(p.thingIDNumber, out n);
                mem.patting[p.thingIDNumber] = ++n;
                if (n < PatLooks) continue;
                mem.patting.Remove(p.thingIDNumber);
                mem.patted.Add(p.thingIDNumber);
                PitThoughts.Give(p, "OS_PitThought_Jumbo");
                MoteMaker.ThrowText(jumbo.DrawPos, map, "*leans*", 3f);
                Messages.Message(p.LabelShort + " has patted old jumbo on his great grey neck, in the drowned menagerie, and he has leaned on " + p.LabelShort + ", very gently, the whole warm weight of him, and shut his eyes.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                if (mem.threwPeanut.Contains(p.thingIDNumber)) continue;     // this dive already counted, for the peanut
                try { Favourite(p); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] old jumbo's favourite: " + e, 81237090); }
            }
            try { Plod(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] old jumbo plodding after his favourite: " + e, 81237091); }
        }

        public const int BroomHour = 6;

        public static void BarBroom()
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BroomDef);
            if (def == null) return;
            foreach (Map m in Find.Maps)
            {
                if (!m.IsPlayerHome || GenLocalDate.HourOfDay(m) != BroomHour) continue;
                List<Thing> brooms = m.listerThings.ThingsOfDef(def);
                if (brooms.Count == 0) continue;
                List<Thing> bars = m.listerBuildings.allBuildingsColonist.FindAll(delegate (Building b) { return b is Building_SushiBar; }).ConvertAll(delegate (Building b) { return (Thing)b; });
                foreach (Thing broom in brooms)
                {
                    CompPitJumboBroom c = broom.TryGetComp<CompPitJumboBroom>();
                    if (c == null || !c.Ready || !broom.Spawned) continue;
                    Thing bar = null;
                    for (int i = 0; i < bars.Count; i++) if (bars[i].Position.InHorDistOf(broom.Position, Building_SushiBar.StockRadius)) { bar = bars[i]; break; }
                    if (bar == null) continue;
                    Room room = bar.GetRoom();
                    bool indoors = room != null && !room.PsychologicallyOutdoors;
                    var filth = new List<Thing>();
                    List<Thing> all = m.listerThings.ThingsInGroup(ThingRequestGroup.Filth);
                    for (int i = 0; i < all.Count; i++)
                    {
                        Thing f = all[i];
                        if (indoors ? f.GetRoom() == room : f.Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) filth.Add(f);
                    }
                    for (int i = 0; i < filth.Count; i++) filth[i].Destroy(DestroyMode.Vanish);
                    c.last = Find.TickManager.TicksGame;
                    MoteMaker.ThrowText(broom.DrawPos, m, "*swish, swish*", 3f);
                    PitLog log = PitLog.Get;
                    if (log != null && !log.broomBarTold)
                    {
                        log.broomBarTold = true;
                        Messages.Message("Nobody picked it up, but at six this morning old jumbo's whisker broom swept the sushi bar on its own, swish, swish, round under the stools and behind the counter, and stood itself back in its corner. The room is spotless. It will do it every morning, if it is left there.", new LookTargets(broom), MessageTypeDefOf.PositiveEvent, false);
                    }
                    break;
                }
            }
        }

        public const int PatDives = 3;
        public const float PlodReach = 3f;

        static void Favourite(Pawn p)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.jumboFriend >= 0) return;
            int i = log.jumboPatIds.IndexOf(p.thingIDNumber);
            if (i < 0) { log.jumboPatIds.Add(p.thingIDNumber); log.jumboPatDives.Add(0); i = log.jumboPatIds.Count - 1; }
            log.jumboPatDives[i]++;
            if (log.jumboPatDives[i] < PatDives) return;
            log.jumboFriend = p.thingIDNumber;
            Find.LetterStack.ReceiveLetter("Old jumbo's favourite",
                "Old jumbo has come back to the drowned menagerie three times now that " + p.LabelShort + " has been there, and three times " + p.LabelShort + " has made a fuss of him, a pat on the neck or a peanut thrown underarm.\n\nThis time, when they went to go, he heaved himself up off the straw with a groan like a wagon, and came after them. Slowly, but he came.\n\nWhenever he is down there again, and so are they, he will plod after " + p.LabelShort + " wherever they go, the way he must once have followed his keeper round the ring.",
                LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        static void Plod(Map map)
        {
            PitLog log = PitLog.Get;
            if (jumbo == null || log == null || log.jumboFriend < 0 || jumbo.jobs == null) return;
            if (jumbo.stances != null && jumbo.stances.stunner != null && jumbo.stances.stunner.Stunned) return;   // gone home to his cage, or asleep
            Pawn friend = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (p.thingIDNumber == log.jumboFriend && !p.Dead) { friend = p; break; }
            if (friend == null) return;
            bool resting = friend.Downed || friend.CurJobDef == JobDefOf.LayDown;
            if (resting && jumbo.Position.InHorDistOf(friend.Position, PlodReach))
            {
                if (jumbo.CurJobDef != JobDefOf.Wait)
                {
                    Job lie = JobMaker.MakeJob(JobDefOf.Wait);
                    lie.expiryInterval = 600;
                    jumbo.jobs.StartJob(lie, JobCondition.InterruptForced);
                    MoteMaker.ThrowText(jumbo.DrawPos, map, "*flump*", 3f);
                }
                PitMapMemory mem = PitMapMemory.Of(map);
                if (mem != null && !mem.jumboLay)
                {
                    mem.jumboLay = true;
                    PitThoughts.Give(friend, "OS_PitThought_JumboLay");
                    Messages.Message("Old jumbo has lain down beside " + friend.LabelShort + " in the drowned menagerie's straw, with a groan, the whole grey length of him along their side like a wall, and shut his eyes. Nothing will come near them while he's there.", new LookTargets(friend), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (jumbo.Position.InHorDistOf(friend.Position, PlodReach)) return;
            IntVec3 to = CellFinder.RandomClosewalkCellNear(friend.Position, map, 2);
            if (!to.IsValid || !jumbo.CanReach(to, PathEndMode.OnCell, Danger.Deadly)) return;
            Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
            job.locomotionUrgency = LocomotionUrgency.Walk;
            jumbo.jobs.StartJob(job, JobCondition.InterruptForced);
            if (Rand.Chance(0.1f)) MoteMaker.ThrowText(jumbo.DrawPos, map, "*plod, plod*", 2.5f);
        }

        public const string EscDef = "Fish_Pit_Escapologist", EelDef = "Fish_Pit_BarsEel";

        // ---------------------------------------------------------------- eel bars (round 1459)
        // A bars eel butchered dries stiff as iron (OS_PitEelBar, PitKeepsakes). BarsInCell or more of them set down in a
        // prisoner's room at home make it barred the way the menagerie's cages were: nobody can saw through an eel, so
        // a prisoner in that room is BarsFactor times slower to start a break (the break's mean time is multiplied).
        public const string EelBarDef = "OS_PitEelBar";
        public const int BarsInCell = 4;
        public const float BarsFactor = 3f;

        // ---------------------------------------------------------------- the escapologist's ink (round 1460)
        // An escapologist octopus butchered gives its ink (OS_PitEscapeInk, PitKeepsakes). A colonist with a bottle in
        // their pack who is picked up by an enemy (kidnapped, or carried off) spills it: they come out of the enemy's
        // hands like an octopus out of a locked box, the enemy is left holding nothing and stands stunned a moment, and
        // the bottle is used up.
        public const string InkDef = "OS_PitEscapeInk";
        public const int InkStun = 180;

        static ThingDef inkDef;
        static bool Carry_Pre(Pawn_CarryTracker __instance, Thing item, ref bool __result)
        {
            try
            {
                Pawn victim = item as Pawn;
                Pawn taker = __instance == null ? null : __instance.pawn;
                if (victim == null || taker == null || !victim.IsColonist || victim.inventory == null || !taker.HostileTo(victim)) return true;
                if (inkDef == null) inkDef = DefDatabase<ThingDef>.GetNamedSilentFail(InkDef);
                if (inkDef == null) return true;
                ThingOwner<Thing> inv = victim.inventory.innerContainer;
                Thing ink = null;
                for (int i = 0; i < inv.Count; i++) if (inv[i].def == inkDef) { ink = inv[i]; break; }
                if (ink == null) return true;
                if (ink.stackCount > 1) ink.SplitOff(1).Destroy(DestroyMode.Vanish); else ink.Destroy(DestroyMode.Vanish);
                if (taker.stances != null && taker.stances.stunner != null) taker.stances.stunner.StunFor(InkStun, null, false, false, false);
                if (victim.Spawned)
                    MoteMaker.ThrowText(victim.DrawPos, victim.Map, "*splosh*", 3.5f);
                Messages.Message(taker.LabelShort + " went to carry " + victim.LabelShort + " off, and a bottle in " + victim.LabelShort + "'s pack broke: the escapologist's ink, purple-black, everywhere, and " + victim.LabelShort + " came out of their hands like an octopus out of a locked box. " + taker.LabelShort + " is left holding nothing.", new LookTargets(victim), MessageTypeDefOf.PositiveEvent, false);
                __result = false;
                return false;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the escapologist's ink: " + e, 81237140); return true; }
        }

        public static void PatchBars(Harmony h, List<string> notes)
        {
            foreach (MethodInfo c in typeof(Pawn_CarryTracker).GetMethods(BindingFlags.Instance | BindingFlags.Public))
            {
                if (c.Name != "TryStartCarry") continue;
                ParameterInfo[] ps = c.GetParameters();
                if (ps.Length == 0 || ps[0].Name != "item" || c.ReturnType != typeof(bool)) continue;
                h.Patch(c, new HarmonyMethod(typeof(PitMenagerie), "Carry_Pre"));
            }
            MethodInfo m = AccessTools.Method(typeof(PrisonBreakUtility), "InitiatePrisonBreakMtbDays");
            if (m != null) h.Patch(m, null, new HarmonyMethod(typeof(PitMenagerie), "Bars_Post"));
            else notes.Add("eel bars: the prison-break timing was not found, so eel bars do nothing");
            MethodInfo giz = AccessTools.Method(typeof(Pawn), "GetGizmos");        // the keeper's keys at home (round 1583)
            if (giz != null) h.Patch(giz, null, new HarmonyMethod(typeof(PitMenagerie), "KeysGizmos_Post"));
            else notes.Add("the keeper's keys: the colonists' buttons were not found, so the keys cannot be rattled at home");
        }

        static ThingDef eelBar;
        static void Bars_Post(Pawn pawn, StringBuilder sb, ref float __result)
        {
            try
            {
                if (__result <= 0f || pawn == null || !pawn.Spawned) return;
                if (eelBar == null) eelBar = DefDatabase<ThingDef>.GetNamedSilentFail(EelBarDef);
                if (eelBar == null) return;
                Room room = pawn.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                int n = 0;
                foreach (Thing t in room.ContainedThings(eelBar)) n += t.stackCount;
                if (n < BarsInCell) return;
                __result *= BarsFactor;
                if (sb != null) { sb.AppendLine(); sb.Append("  Eel bars: x" + BarsFactor.ToString("0.#")); }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] eel bars in a cell: " + e, 81237139); }
        }

        // ---------------------------------------------------------------- the keeper's keys at home (round 1583)
        // In a prison break at home, a colonist carrying the keeper's keys (KeysDef, in their pack or in their hands) has a
        // button: rattle them. Every prisoner breaking out within KeysEarshot of them stops dead at the sound, the way the
        // menagerie's animals stopped for the keeper, and gives the break up: they are out of the break's lord, stand a
        // moment (KeysStun), and then wait where they are to be taken back in (the game's own waiting-instead-of-escaping,
        // which the wardens come and escort them from). "rattled the keeper's keys" (OS_PitThought_KeysRattled, +3, a day)
        // for the one who did it, a "*jangle*", and a message. Only while somebody is breaking out. ErrorOnce 81237690-1.
        public const float KeysEarshot = 14f;
        public const int KeysStun = 180;
        public const string KeysThought = "OS_PitThought_KeysRattled";

        static IEnumerable<Gizmo> KeysGizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            Command c = null;
            try { c = KeysButton(__instance); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the keeper's keys' button: " + e, 81237690); }
            if (c != null) yield return c;
        }

        static List<Pawn> Breakers(Map map, IntVec3 at, float within)
        {
            var list = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn q = all[i];
                if (q.Dead || q.Downed || !q.IsPrisonerOfColony || !PrisonBreakUtility.IsPrisonBreaking(q)) continue;
                if (within > 0f && !q.Position.InHorDistOf(at, within)) continue;
                list.Add(q);
            }
            return list;
        }

        static Command KeysButton(Pawn p)
        {
            if (p == null || !p.Spawned || p.Map == null || p.Downed || !p.IsColonistPlayerControlled || Find.Selector.SingleSelectedThing != p) return null;
            if (!Carrying(p, KeysDef)) return null;
            if (Breakers(p.Map, p.Position, 0f).Count == 0) return null;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(KeysDef);
            Pawn by = p;
            var cmd = new Command_Action
            {
                defaultLabel = "Rattle the keeper's keys",
                defaultDesc = "Take out the menagerie keeper's ring of keys and shake it, the way the keeper did at feeding time. Every prisoner breaking out within " + (int)KeysEarshot + " cells stops at the sound, gives it up, and waits where they stand to be taken back in.",
                icon = def != null ? def.uiIcon : BaseContent.BadTex,
                action = delegate
                {
                    try { Rattle(by); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] rattling the keeper's keys: " + e, 81237691); }
                }
            };
            if (Breakers(p.Map, p.Position, KeysEarshot).Count == 0) cmd.Disable("Nobody breaking out is near enough to hear them (within " + (int)KeysEarshot + " cells).");
            return cmd;
        }

        static void Rattle(Pawn by)
        {
            if (by == null || !by.Spawned) return;
            Map map = by.Map;
            List<Pawn> near = Breakers(map, by.Position, KeysEarshot);
            if (near.Count == 0) return;
            var names = new List<string>();
            for (int i = 0; i < near.Count; i++)
            {
                Pawn q = near[i];
                Lord l = q.GetLord();
                if (l != null) l.Notify_PawnLost(q, PawnLostCondition.ForcedByPlayerAction, null);
                if (q.jobs != null) q.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);
                if (q.guest != null) { q.guest.WaitInsteadOfEscapingForDefaultTicks(); q.guest.spotToWaitInsteadOfEscaping = q.Position; }
                if (q.stances != null && q.stances.stunner != null) q.stances.stunner.StunFor(KeysStun, by, false, false, false);
                names.Add(q.LabelShort);
            }
            PitThoughts.Give(by, KeysThought);
            MoteMaker.ThrowText(by.DrawPos, map, "*jangle, jangle*", 3.5f);
            Messages.Message(by.LabelShort + " took out the menagerie keeper's keys and shook them, and " + names.ToCommaList(true) + (near.Count == 1 ? " stopped" : " all stopped") + " dead at the sound, the way the animals used to when it meant supper. " + (near.Count == 1 ? "They are" : "They are all") + " standing where they are now, waiting to be taken back in.", new LookTargets(near), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE ESCAPOLOGIST'S JOKE (round 1394). At night, a diver standing in the doorway of a cage that has been opened
        // (within a step), with an escapologist spiny eel near (PickReach), may be shut in: one chance in ShutOdds a look,
        // it whisks round behind them, swings the door to, and clicks the padlock shut. They are stuck (ShutTicks, half an
        // hour) until it comes back, looks at them through the bars with its head on one side, and lets them out. It is,
        // everyone agrees afterwards, quite funny (a little joy). Once a dive.
        public const float ShutOdds = 0.15f;
        public const int ShutTicks = 1250;

        static void ShutIn(Map map, PitMapMemory mem, List<Thing> cages)
        {
            if (mem.shutIn) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.stances == null || p.stances.stunner == null) continue;
                Thing cage = null;
                for (int i = 0; i < cages.Count; i++)
                    if (mem.opened.Contains(cages[i].thingIDNumber) && cages[i].Position.InHorDistOf(p.Position, 1.5f)) { cage = cages[i]; break; }
                if (cage == null) continue;
                FishPawn mouse = Near(map, EscDef, cage.Position, PickReach);
                if (mouse == null || !Rand.Chance(ShutOdds)) continue;
                mem.shutIn = true;
                p.stances.stunner.StunFor(ShutTicks, mouse, false, false, false);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(0.1f, JoyKindDefOf.Social);
                MoteMaker.ThrowText(cage.DrawPos, map, "*CLICK*", 4f);
                Messages.Message("An escapologist spiny eel has whisked round behind " + p.LabelShort + " in the dark of the drowned menagerie, swung the cage door to and clicked the padlock shut on them. It is wound round the bars outside with its head on one side, looking at them. It will let them out in a while. Probably.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
        }
        public const float PickReach = 3f, GrabReach = 1.5f;

        static FishPawn Near(Map map, string defName, IntVec3 at, float within)
        {
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == defName && f.Position.InHorDistOf(at, within)) return f;
            }
            return null;
        }

        static void Bars(Map map, PitMapMemory mem)
        {
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.grabbedBar.Contains(p.thingIDNumber)) continue;
                FishPawn eel = Near(map, EelDef, p.Position, GrabReach);
                if (eel == null) continue;
                mem.grabbedBar.Add(p.thingIDNumber);
                PitThoughts.Give(p, "OS_PitThought_BarMoved");
                MoteMaker.ThrowText(p.DrawPos, map, "*the bar moved!*", 3f);
                Messages.Message(p.LabelShort + " reached for a cage bar in the dark of the drowned menagerie to steady themselves, and got hold of it, and it was cold and smooth, and it moved, and slid out of their hand, and went off along the bars. It was a bars eel.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        public const string WrasseDef = "Fish_Pit_KeeperWrasse", KeysDef = "OS_PitKeeperKeys";
        public const float FollowReach = 2.5f;
        public const int FollowLooks = 3;

        static bool Carrying(Pawn p, string defName)
        {
            if (p.inventory == null) return false;
            ThingOwner<Thing> inv = p.inventory.innerContainer;
            for (int i = 0; i < inv.Count; i++) if (inv[i].def.defName == defName) return true;
            return p.carryTracker != null && p.carryTracker.CarriedThing != null && p.carryTracker.CarriedThing.def.defName == defName;
        }

        static void Keeper(Map map, PitMapMemory mem, List<Thing> cages)
        {
            if (mem.keeperCage >= 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                FishPawn w = Near(map, WrasseDef, p.Position, FollowReach);
                if (w == null) { mem.keeperFollow.Remove(p.thingIDNumber); continue; }
                int n;
                mem.keeperFollow.TryGetValue(p.thingIDNumber, out n);
                mem.keeperFollow[p.thingIDNumber] = ++n;
                if (n < FollowLooks) continue;
                Thing best = null; float bd = float.MaxValue;
                for (int i = 0; i < cages.Count; i++)
                {
                    if (mem.opened.Contains(cages[i].thingIDNumber)) continue;
                    float dd = cages[i].Position.DistanceToSquared(w.Position);
                    if (dd < bd) { bd = dd; best = cages[i]; }
                }
                mem.keeperFollow.Clear();
                if (best == null) return;
                mem.keeperCage = best.thingIDNumber;
                MoteMaker.ThrowText(best.DrawPos, map, "*this one*", 4f);
                Messages.Message(p.LabelShort + " has followed a keeper wrasse on its round of the drowned menagerie, in and out of the bars, cage to cage, until it stopped at one and went in and came out and went in again, and waited. That cage, then.", new LookTargets(best), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        static void Keys(Pawn p, Map map, Thing cage)
        {
            MoteMaker.ThrowText(cage.DrawPos, map, "*creak*", 3f);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(KeysDef);
            if (def != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(def), cage.Position, map, ThingPlaceMode.Near);
            ThingDef ledger = DefDatabase<ThingDef>.GetNamedSilentFail(LedgerDef);
            if (ledger != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(ledger), cage.Position, map, ThingPlaceMode.Near);
            Messages.Message(p.LabelShort + " has opened the cage the keeper wrasse led them to, and there's nothing in it but straw and, on a nail at the back, a big iron ring of keys, every one with a little brass tag: the keeper's keys. Whoever carries them can open any cage here at once, day or night." + (ledger != null ? " Under them on the same nail hangs a fat brown account book: the keeper's ledger." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        public const string LedgerDef = "OS_PitKeeperLedger";

        // what the keeper's ledger says was really behind each painted board (Boards, in order)
        static readonly string[] Truths =
        {
            "one conger eel, long, with a paper crest glued on. Re-glue Tuesdays.",
            "Genuine. Do not open. Do not let the boy open.",
            "Man-eater. Fed at seven. This one is true too, God help us.",
            "two cod, one sack. Shake the sack.",
            "a cod. The keeper sings, behind the wagon, in a high voice.",
            "a very old flounder. Sulks. Has always sulked.",
            "a grouper with a bad temper, in two feet of water. Lights low.",
            "a herring.",
        };

        public const string MermaidReally = "THE MERMAID (GENUINE, REALLY)", ManEaterReally = "THE MAN-EATER (NO, REALLY)", BackBoard = "BACK BY POPULAR DEMAND";
        public const int BackAfter = 3600000;      // a year

        // a year after the last parade, the menagerie is back in town (round 1428)
        static void Back(Map map, List<Thing> cages)
        {
            PitLog log = PitLog.Get;
            if (log == null || !log.paradeDone) return;
            int now = Find.TickManager.TicksGame;
            if (log.paradeAt <= 0) { log.paradeAt = now; return; }       // a parade from before this was counted: the year starts now
            if (now - log.paradeAt < BackAfter) return;
            log.paradeDone = false;
            log.seasonsBack++;
            if (log.backTold) return;
            log.backTold = true;
            Find.LetterStack.ReceiveLetter("Back in town", "The drowned menagerie is back. Nobody saw it come, but the cages are locked again, every one, with fresh straw in them and new padlocks, and the boards have been touched up, and there's a new one, in bright red and gold, not yet dry: BACK BY POPULAR DEMAND.\n\nWhatever they let out last year has gone back in. Or something has.", LetterDefOf.PositiveEvent, new LookTargets(cages[0]));
        }

        // the boards in the draw: the old eight, and a truer one for each true board the colony has found (round 1426)
        static string Pick()
        {
            var all = new List<string>(Boards);
            PitLog log = PitLog.Get;
            if (log != null && (log.mermaidFound || log.mermaidBack)) all.Add(MermaidReally);
            if (log != null && log.manEaterMet) all.Add(ManEaterReally);
            if (log != null && log.seasonsBack > 0) all.Add(BackBoard);
            return all[Rand.Range(0, all.Count)];
        }

        public static string Truth(string words)
        {
            if (words == MermaidReally) return "she was. Nobody here ever believed it either. Painted after.";
            if (words == BackBoard) return "true, in the end. Painted the night it came back.";
            if (words == ManEaterReally) return "still true. Still fed at seven. Painted after, by somebody who'd met it.";
            int i = Array.IndexOf(Boards, words);
            return i >= 0 && i < Truths.Length ? Truths[i] : null;
        }

        public static string Ledger()
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < Boards.Length && i < Truths.Length; i++) sb.Append("\n" + Boards[i] + ": " + Truths[i]);
            return sb.ToString();
        }

        public const float FeedReach = 3f, BucketReach = 6f;
        public const float BucketOdds = 0.25f;
        public const string BucketDef = "OS_PitFeedingBucket";

        public const float TrayOdds = 0.25f;
        public const string TrayDef = "OS_PitPeanutTray";

        // the peanut-seller's tray, in the straw of an empty cage, once a game (round 1422)
        static bool Tray(Pawn p, Map map, Thing cage)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.trayFound || !Rand.Chance(TrayOdds)) return false;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(TrayDef);
            if (def == null) return false;
            log.trayFound = true;
            GenPlace.TryPlaceThing(ThingMaker.MakeThing(def), cage.Position, map, ThingPlaceMode.Near);
            Messages.Message(p.LabelShort + " has got the padlock off a cage in the drowned menagerie, and there's no animal in it, only, pushed to the back in the straw, a peanut-seller's tray on a neck strap, red and white along the front, PEANUTS, with three paper twists still in it, full, and not gone off. They never went off, the peanuts on this tray; that was the trick of it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        // hourly: a colonist carrying the tray keeps the peanut crabs in their pack fresh (round 1422)
        public static void Trays()
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(TrayDef);
            if (def == null) return;
            PitLog log = PitLog.Get;
            foreach (Pawn p in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
            {
                if (p.inventory == null || !Carrying(p, TrayDef)) continue;
                ThingOwner<Thing> inv = p.inventory.innerContainer;
                bool kept = false;
                for (int i = 0; i < inv.Count; i++)
                {
                    if (inv[i].def.defName != PeanutDef) continue;
                    CompRottable rot = inv[i].TryGetComp<CompRottable>();
                    if (rot == null || rot.RotProgress <= 0f) continue;
                    rot.RotProgress = 0f;
                    kept = true;
                }
                if (!kept || log == null || log.trayTold) continue;
                log.trayTold = true;
                Messages.Message(p.LabelShort + "'s peanut crabs, in the pack beside the peanut-seller's tray, are as fresh as the day they were caught, and will be. Nobody knows how the tray does it. Nobody knew then either.", p.Spawned ? new LookTargets(p) : LookTargets.Invalid, MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public const string RingDef = "OS_PitMermaidRing";

        // hourly: a colonist asleep at night wearing the mermaid's ring dreams of her, as if the scale were in the room (round 1506)
        public static void Rings()
        {
            if (!PitBiomes.NightNow()) return;
            foreach (Map m in Find.Maps)
                foreach (Pawn p in m.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Awake() || p.apparel == null) continue;
                    List<Apparel> worn = p.apparel.WornApparel;
                    for (int i = 0; i < worn.Count; i++)
                        if (worn[i].def.defName == RingDef) { PitThoughts.Give(p, "OS_PitThought_Mermaid"); break; }
                }
        }

        // the keeper's feeding bucket, in the straw of an empty cage, once a game (round 1421)
        static bool Bucket(Pawn p, Map map, Thing cage)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.bucketFound || !Rand.Chance(BucketOdds)) return false;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BucketDef);
            if (def == null) return false;
            log.bucketFound = true;
            GenPlace.TryPlaceThing(ThingMaker.MakeThing(def), cage.Position, map, ThingPlaceMode.Near);
            Messages.Message(p.LabelShort + " has got the padlock off a cage in the drowned menagerie, and inside there's only straw, and in the straw a galvanised pail with a red band painted round it: FEED 7. The keeper's feeding bucket. It still smells of it, after all this time; anything in here that was ever fed from it would know that smell.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }
        public const int FeedAmount = 5, Full = 2500, Seven = 19;

        static Thing Meat(Pawn p)
        {
            if (p.inventory == null) return null;
            ThingOwner<Thing> inv = p.inventory.innerContainer;
            for (int i = 0; i < inv.Count; i++) if (inv[i].def.IsMeat || inv[i].def.defName.StartsWith("Fish_")) return inv[i];
            return null;
        }

        static void Feed(Map map, PitMapMemory mem)
        {
            var sharks = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == SharkDef && f.stances != null && f.stances.stunner != null && !f.stances.stunner.Stunned) sharks.Add(f);
            }
            if (sharks.Count == 0) return;
            bool onTime = GenLocalDate.HourOfDay(map) == Seven;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                FishPawn shark = null;
                bool bucket = Carrying(p, BucketDef);
                float reach = bucket ? BucketReach : FeedReach;
                for (int i = 0; i < sharks.Count; i++) if (!sharks[i].stances.stunner.Stunned && sharks[i].Position.InHorDistOf(p.Position, reach)) { shark = sharks[i]; break; }
                if (shark == null) continue;
                Thing meat = Meat(p);
                if (meat == null) continue;
                string what = meat.LabelNoCount;
                int n = Math.Min(FeedAmount, meat.stackCount);
                if (n >= meat.stackCount) meat.Destroy(DestroyMode.Vanish); else meat.SplitOff(n).Destroy(DestroyMode.Vanish);
                shark.stances.stunner.StunFor(Full, null, false, false, false);
                if (shark.mindState != null && shark.mindState.mentalStateHandler != null && shark.InMentalState) shark.mindState.mentalStateHandler.CurState.RecoverFromState();
                MoteMaker.ThrowText(shark.DrawPos, map, onTime ? "*fed at seven*" : "*gulp*", 3.5f);
                if (mem.fedShark.Contains(p.thingIDNumber)) continue;
                mem.fedShark.Add(p.thingIDNumber);
                PitThoughts.Give(p, "OS_PitThought_FedManEater", onTime ? 1 : 0);
                try { Running(p, onTime); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] fed at seven, dives running: " + e, 81237083); }
                Messages.Message("The man-eater came at " + p.LabelShort + " out of the dark of the drowned menagerie, and " + p.LabelShort + " held out the " + what + (bucket ? " from the keeper's bucket, banging it on the side the way the keeper must have, and it smelt the bucket from way off, and came to that and not to them, and took the " + what : " from their pack, and it took that instead") + ", and went off with it, slow and full" + (onTime ? ". It was seven o'clock exactly: feeding time, the way it was always fed, and it seemed to know." : ". It's fed at seven, by the board; it was hungry early."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public const float ShutReach = 14f;
        public const int ShutWait = 1250;

        static void Shut(Map map, PitMapMemory mem, List<Thing> cages)
        {
            if (mem.shutManEater || mem.manEaterCage < 0 || Find.TickManager.TicksGame - mem.manEaterAt < ShutWait) return;   // not the moment it comes out
            Thing cage = null;
            for (int i = 0; i < cages.Count; i++) if (cages[i].thingIDNumber == mem.manEaterCage) { cage = cages[i]; break; }
            if (cage == null) return;
            FishPawn shark = null;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == SharkDef && f.InMentalState && f.Position.InHorDistOf(cage.Position, ShutReach)) { shark = f; break; }
            }
            if (shark == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !p.Position.InHorDistOf(cage.Position, Reach) || !Carrying(p, KeysDef)) continue;
                mem.shutManEater = true;
                MoteMaker.ThrowText(cage.DrawPos, map, "*CLANG*", 4f);
                shark.Destroy(DestroyMode.Vanish);
                PitThoughts.Give(p, "OS_PitThought_ShutManEater");
                Messages.Message(p.LabelShort + " has found the key on the keeper's ring with the brass tag stamped THE MAN-EATER, and rattled it in the cage door, the way a keeper would at feeding time. And the man-eater stopped, and turned, and went back in, past them, sulking, and lay down in the straw. The door clanged shut. The key turned. It is not coming out again tonight.", new LookTargets(cage), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        public const int RunNeeded = 3;
        public const float HeelReach = 3.5f;

        static void Running(Pawn p, bool onTime)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.manEaterFriend >= 0) return;
            int i = log.sevenIds.IndexOf(p.thingIDNumber);
            if (i < 0) { log.sevenIds.Add(p.thingIDNumber); log.sevenRuns.Add(0); i = log.sevenIds.Count - 1; }
            log.sevenRuns[i] = onTime ? log.sevenRuns[i] + 1 : 0;
            if (log.sevenRuns[i] < RunNeeded) return;
            log.manEaterFriend = p.thingIDNumber;
            Find.LetterStack.ReceiveLetter("Like a dog",
                "Three dives running, " + p.LabelShort + " has been in the drowned menagerie at seven o'clock with meat in their pack, and the man-eater has come for it, and been fed, on time, the way somebody used to feed it every night.\n\nTonight, when it had eaten, it did not go off into the dark. It stood and looked at " + p.LabelShort + " for a long while. Then it came and sat down beside them, heavily, the way a dog does.\n\nIt will not hunt " + p.LabelShort + " again. Wherever they are in the menagerie, it will be at their heel.",
                LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        static Pawn Friend(Map map)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.manEaterFriend < 0) return null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (p.thingIDNumber == log.manEaterFriend && !p.Dead) return p;
            return null;
        }

        static void Heel(Map map)
        {
            Pawn friend = Friend(map);
            if (friend == null) return;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != SharkDef) continue;
                if (f.InMentalState) f.mindState.mentalStateHandler.CurState.RecoverFromState();
                if (f.stances != null && f.stances.stunner != null && f.stances.stunner.Stunned) continue;
                if (f.Position.InHorDistOf(friend.Position, HeelReach) || f.jobs == null) continue;
                IntVec3 to = CellFinder.RandomClosewalkCellNear(friend.Position, map, 2);
                if (!to.IsValid || !f.CanReach(to, PathEndMode.OnCell, Danger.Deadly)) continue;
                Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
                job.locomotionUrgency = LocomotionUrgency.Jog;
                f.jobs.StartJob(job, JobCondition.InterruptForced);
                if (Rand.Chance(0.1f)) MoteMaker.ThrowText(f.DrawPos, map, "*at " + friend.LabelShort + "'s heel*", 3f);
            }
        }

        public const string PeanutDef = "Fish_Pit_PeanutCrab";
        public const float ThrowReach = 4f, SnackStars = 0.1f;

        public static float Snacks(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(PeanutDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                why += ", and there were peanut crabs from the drowned menagerie in a bowl on the counter, salted, free with drinks, and nobody believed they tasted of peanuts until they tried one";
                return SnackStars;
            }
            return 0f;
        }

        static void Peanut(Map map, PitMapMemory mem)
        {
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.threwPeanut.Contains(p.thingIDNumber) || !p.Position.InHorDistOf(jumbo.Position, ThrowReach) || p.inventory == null) continue;
                Thing crab = null;
                ThingOwner<Thing> inv = p.inventory.innerContainer;
                for (int i = 0; i < inv.Count; i++) if (inv[i].def.defName == PeanutDef) { crab = inv[i]; break; }
                if (crab == null) continue;
                if (crab.stackCount <= 1) crab.Destroy(DestroyMode.Vanish); else crab.SplitOff(1).Destroy(DestroyMode.Vanish);
                mem.threwPeanut.Add(p.thingIDNumber);
                PitThoughts.Give(p, "OS_PitThought_Peanut");
                MoteMaker.ThrowText(jumbo.DrawPos, map, "*catches it*", 3f);
                if (!mem.patted.Contains(p.thingIDNumber))      // a peanut counts toward his favourite, like a pat (round 1424)
                {
                    try { Favourite(p); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] old jumbo's favourite, by peanut: " + e, 81237106); }
                }
                Messages.Message(p.LabelShort + " has thrown old jumbo a peanut crab, underarm, the way the bags on the drowned menagerie's floor were sold for, and he lifted his great head and caught it, and ate it, and looked at " + p.LabelShort + " for another.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public const string MermaidBoard = "THE MERMAID (GENUINE)", ScaleDef = "OS_PitMermaidScale";
        public const float MermaidOdds = 0.25f;

        static void Mermaid(Pawn p, Map map, Thing cage)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ScaleDef);
            if (def != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(def), cage.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(cage.DrawPos, map, "*...*", 5f);
            if (PitLog.Get != null) PitLog.Get.mermaidFound = true;
            Find.LetterStack.ReceiveLetter("The mermaid (genuine)", p.LabelShort + " has got the padlock off a cage in the drowned menagerie whose board says THE MERMAID (GENUINE), expecting what every other board has been, a lie: a dugong, a stitched-up fish, nothing.\n\nShe was there. She was sitting in the straw at the back with her tail curled round her, and she looked at " + p.LabelShort + " for a long time, and said nothing at all. Then she came out, past " + p.LabelShort + ", close enough to touch, and was gone into the dark, and the cage was empty.\n\nIn the straw where she'd been sitting there was a single scale, as big as a hand, green and silver and every colour.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        public const int EncoreMin = 6;
        public const float EncoreRing = 4f;

        // the parade drum brought back to the menagerie: one more go round (round 1425)
        static void Encore(Map map, PitMapMemory mem, List<Thing> cages)
        {
            if (mem.encore) return;
            Pawn drummer = null; Thing cage = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !Carrying(p, DrumDef)) continue;
                for (int i = 0; i < cages.Count; i++) if (cages[i].Position.InHorDistOf(p.Position, Reach)) { cage = cages[i]; break; }
                if (cage != null) { drummer = p; break; }
            }
            if (drummer == null) return;
            mem.encore = true;
            string[] kinds = { "Fish_Pit_KeeperWrasse", "Fish_Pit_PeanutCrab", "Fish_Pit_SawdustFlounder", "Fish_Pit_Escapologist" };
            var line = new List<Pawn>();
            for (int k = 0; k < kinds.Length; k++) line.AddRange(PitLido.Alive(map, kinds[k]));
            Thing far = cages[0];
            for (int i = 1; i < cages.Count; i++) if (cages[i].Position.DistanceToSquared(drummer.Position) > far.Position.DistanceToSquared(drummer.Position)) far = cages[i];
            for (int i = line.Count; i < EncoreMin; i++)
            {
                FishPawn f = Spawn(kinds[i % kinds.Length], map, far.Position);
                if (f != null) line.Add(f);
            }
            for (int i = 0; i < line.Count; i++)
            {
                Pawn f = line[i];
                if (f.jobs == null) continue;
                float a = (float)(i * 2 * Math.PI / line.Count);
                IntVec3 to = drummer.Position + new IntVec3((int)Math.Round(Math.Cos(a) * EncoreRing), 0, (int)Math.Round(Math.Sin(a) * EncoreRing));
                if (!to.InBounds(map) || !to.Standable(map)) to = CellFinder.RandomClosewalkCellNear(drummer.Position, map, (int)EncoreRing);
                if (!to.IsValid || !f.CanReach(to, PathEndMode.OnCell, Danger.Deadly)) continue;
                Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
                job.locomotionUrgency = LocomotionUrgency.Walk;
                f.jobs.StartJob(job, JobCondition.InterruptForced);
            }
            foreach (Pawn c in map.mapPawns.FreeColonistsSpawned) PitThoughts.Give(c, "OS_PitThought_ParadeEncore");
            MoteMaker.ThrowText(drummer.DrawPos, map, "*boom... boom...*", 5f);
            Messages.Message(drummer.LabelShort + " has brought the parade drum back down to the drowned menagerie, and by the cages it beat once on its own, boom, the way it did the night of the last parade. And out of the dark they came again, everything that was let out, back to the ring, in step, for one more go round.", new LookTargets(drummer), MessageTypeDefOf.PositiveEvent, false);
        }

        public const string CombDef = "OS_PitMermaidComb";

        // the mermaid seen again: her scale brought back to the menagerie at night (round 1423)
        static void Return(Map map, List<Thing> cages)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.mermaidBack) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Thing scale = null;
                if (p.inventory != null)
                {
                    ThingOwner<Thing> inv = p.inventory.innerContainer;
                    for (int i = 0; i < inv.Count; i++) if (inv[i].def.defName == ScaleDef) { scale = inv[i]; break; }
                }
                if (scale == null && p.carryTracker != null && p.carryTracker.CarriedThing != null && p.carryTracker.CarriedThing.def.defName == ScaleDef) scale = p.carryTracker.CarriedThing;
                if (scale == null) continue;
                Thing cage = null;
                for (int i = 0; i < cages.Count; i++) if (cages[i].Position.InHorDistOf(p.Position, Reach)) { cage = cages[i]; break; }
                if (cage == null) continue;
                log.mermaidBack = true;
                if (scale.stackCount > 1) scale.SplitOff(1).Destroy(DestroyMode.Vanish); else scale.Destroy(DestroyMode.Vanish);
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CombDef);
                if (def != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(def), cage.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(cage.DrawPos, map, "*...*", 5f);
                PitThoughts.Give(p, "OS_PitThought_MermaidBack");
                Find.LetterStack.ReceiveLetter("The mermaid, again", p.LabelShort + " brought her scale back down to the drowned menagerie, and at night, by the cages, she was there again: sitting on the roof of a wagon with her tail hanging down over the painted board, as if she had been waiting.\n\nShe held out her hand, and " + p.LabelShort + " gave her the scale, and she turned it over and looked at it a long time, and put it back where it had come from, on her tail, where there was a gap. She still said nothing.\n\nThen she took the comb out of her hair and put it in " + p.LabelShort + "'s hand, and slid off the wagon into the dark, and that was the last of her.", LetterDefOf.PositiveEvent, new LookTargets(p));
                return;
            }
        }

        public const int AllCages = 12, ParadeSize = 8;
        public const string DrumDef = "OS_PitParadeDrum";

        static void Parade(Pawn p, Map map, Thing last)
        {
            string[] kinds = { "Fish_Pit_KeeperWrasse", "Fish_Pit_PeanutCrab", "Fish_Pit_SawdustFlounder", "Fish_Pit_Escapologist" };
            for (int i = 0; i < ParadeSize; i++) Spawn(kinds[i % kinds.Length], map, last.Position);
            foreach (Map m in Find.Maps)
                foreach (Pawn c in m.mapPawns.FreeColonistsSpawned) PitThoughts.Give(c, "OS_PitThought_LastParade");
            PitLog log = PitLog.Get;
            if (log != null && log.seasonsBack > 0)
            {
                Find.LetterStack.ReceiveLetter("The last parade, again", "Every cage in the drowned menagerie is open again. " + p.LabelShort + " got the last padlock off, and the drum began, boom, boom, though the drum is at home and nobody down here is beating it.\n\nAnd round the ring came everything that had been let out, in a line, in step, once round, past the new paint on the boards. Then off into the dark, every way at once, until next year.", LetterDefOf.PositiveEvent, new LookTargets(p));
                return;
            }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(DrumDef);
            if (def != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(def), last.Position, map, ThingPlaceMode.Near);
            Find.LetterStack.ReceiveLetter("The last parade", "Every cage in the drowned menagerie is open. " + p.LabelShort + " got the last padlock off, and stood back, and somewhere a drum began, boom, boom, slow, the way it would have when the menagerie came into a town.\n\nAnd round the ring of empty wagons, past the painted boards that told lies, came everything that had been let out: the keeper wrasse and the peanut crabs and the sawdust flounders and the escapologist, in a line, in step with the drum, once round, slowly, the way they would have gone up a high street with the children running alongside. Then they went off into the dark, every way at once, and the drum stopped.\n\nIt had been left by the last wagon. Somebody should take it home.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        internal static FishPawn Spawn(string defName, Map map, IntVec3 at)
        {
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            FishInfo info = fish == null ? null : FishKinds.OfFish(fish);
            if (info == null || info.kind == null) return null;
            Pawn pawn = PawnGenerator.GeneratePawn(info.kind, null);
            if (pawn == null) return null;
            int grade = FishGrade.RollGrade();
            FishGrade.Give(pawn, grade, FishGrade.RollLook(grade));
            IntVec3 c = CellFinder.StandableCellNear(at, map, 2f);
            if (!c.IsValid) c = at;
            GenSpawn.Spawn(pawn, c, map, Rot4.Random);
            return pawn as FishPawn;
        }

        static void Open(Pawn p, Map map, Thing cage)
        {
            string board = Pick();
            MoteMaker.ThrowText(cage.DrawPos, map, "*creak*", 3f);
            if (Rand.Chance(BoardOdds))
            {
                try { Board(p, map, cage, board); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a menagerie board: " + e, 81224100); }
            }
            if (board == MermaidBoard && Rand.Chance(MermaidOdds))
            {
                try { Mermaid(p, map, cage); return; }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the mermaid (genuine): " + e, 81224109); }
            }
            float roll = Rand.Value;
            if (roll < ManEater && jumbo == null)
            {
                FishPawn shark = Spawn(SharkDef, map, cage.Position);
                if (PitLog.Get != null) PitLog.Get.manEaterMet = true;
                PitMapMemory m = PitMapMemory.Of(map);
                if (m != null) { m.manEaterCage = cage.thingIDNumber; m.manEaterAt = Find.TickManager.TicksGame; }
                if (shark != null && shark.mindState != null && Friend(map) == null) shark.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter, null, true, transitionSilently: true);
                Find.LetterStack.ReceiveLetter("The man-eater", p.LabelShort + " has got the padlock off a cage in the drowned menagerie whose board says " + board + ", and the door swung open, and the straw at the back of the cage stood up. It was not empty. It was the man-eater, fed at seven, and it is late.", LetterDefOf.ThreatSmall, new LookTargets(shark != null ? (Thing)shark : p));
                return;
            }
            if (roll < ManEater + FreeOdds)
            {
                FishPawn f = Spawn(DayKinds[Rand.Range(0, DayKinds.Length)], map, cage.Position);
                PitThoughts.Give(p, "OS_PitThought_SetFree");
                Messages.Message(p.LabelShort + " has got the padlock off a cage in the drowned menagerie whose board says " + board + ", and inside, in the straw, was " + (f != null ? Find.ActiveLanguageWorker.WithIndefiniteArticle(f.LabelShort) : "something small") + ", which is not what the board said, and which came out, slowly, and looked at " + p.LabelShort + ", and swam away.", new LookTargets(f != null ? (Thing)f : p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            try { if (Bucket(p, map, cage)) return; }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the keeper's feeding bucket: " + e, 81237102); }
            try { if (Tray(p, map, cage)) return; }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the peanut-seller's tray: " + e, 81237103); }
            Messages.Message(p.LabelShort + " has got the padlock off a cage in the drowned menagerie whose board says " + board + ". Inside there's only straw, and a dent in it, as if something lay there a long time, and got out.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
        }
    }

    // a painted board off a menagerie cage (round 711)
    public class Building_PitMenagerieBoard : Building
    {
        public string words;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref words, "osBoardWords", null);
        }

        public override string LabelNoCount { get { return words.NullOrEmpty() ? base.LabelNoCount : base.LabelNoCount + ": " + words; } }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            PitLog log = PitLog.Get;
            string truth = log != null && log.ledgerRead && !words.NullOrEmpty() ? PitMenagerie.Truth(words) : null;
            if (truth == null) return s;
            string add = "The keeper's ledger says: " + truth;
            return string.IsNullOrEmpty(s) ? add : s + "\n" + add;
        }
    }

    // the keeper's ledger, read at home (round 1409)
    public class CompUseEffect_PitKeeperLedger : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                PitLog log = PitLog.Get;
                if (log != null) log.ledgerRead = true;
                PitThoughts.Give(usedBy, "OS_PitThought_KeeperLedger");
                Find.LetterStack.ReceiveLetter("The keeper's ledger",
                    usedBy.LabelShort + " has read the drowned menagerie's ledger, the keeper's own stock list, cage by cage, in a neat brown hand gone pale with the water:\n" + PitMenagerie.Ledger() + "\n\nAt the bottom of the last page, underlined twice: Feed the man-eater at seven. ALWAYS AT SEVEN.\n\nAny of the menagerie's painted boards at home will be seen in a new light.",
                    LetterDefOf.NeutralEvent, new LookTargets(usedBy));
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the keeper's ledger: " + e, 81237089); }
        }
    }

    // old jumbo's whisker broom (round 713): once a day it sweeps everything near clean
    public class CompPitJumboBroom : ThingComp
    {
        public int last = -999999;
        // CALLED JUMBO (round 1373): one colonist sweeping with it day after day (a sweep within two days of the last),
        // NameDays in a row, takes to talking to it, and calls it Jumbo. From then it is Jumbo, and its sweeper is glad of
        // it every time they sweep ("talked to Jumbo", +2).
        public const int NameDays = 7;
        public int sweeper = -1, run, namedBy = -1;
        public string namer;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref last, "osBroomLast", -999999);
            Scribe_Values.Look(ref sweeper, "osBroomSweeper", -1);
            Scribe_Values.Look(ref run, "osBroomRun", 0);
            Scribe_Values.Look(ref namedBy, "osBroomNamedBy", -1);
            Scribe_Values.Look(ref namer, "osBroomNamer", null);
        }

        public bool Ready { get { return Find.TickManager.TicksGame - last >= GenDate.TicksPerDay; } }

        // a sweep by p: returns true the moment it is named
        public bool Swept(Pawn p)
        {
            int now = Find.TickManager.TicksGame;
            bool running = p.thingIDNumber == sweeper && now - last <= 2 * GenDate.TicksPerDay;
            sweeper = p.thingIDNumber;
            run = running ? run + 1 : 1;
            last = now;
            if (namedBy >= 0 || run < NameDays) return false;
            namedBy = p.thingIDNumber;
            namer = p.LabelShort;
            return true;
        }

        public override string TransformLabel(string label) { return namedBy >= 0 ? "Jumbo (" + label + ")" : label; }

        public override string CompInspectStringExtra()
        {
            return (Ready ? "Ready to sweep." : "It has swept today.") + (namedBy >= 0 ? " " + namer + " calls it Jumbo, and talks to it while they sweep." : "");
        }
    }

    public class CompProperties_PitJumboBroom : CompProperties { public CompProperties_PitJumboBroom() { compClass = typeof(CompPitJumboBroom); } }

    public class CompUseEffect_PitJumboBroom : CompUseEffect
    {
        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            CompPitJumboBroom b = parent.TryGetComp<CompPitJumboBroom>();
            if (b != null && !b.Ready) return "It has swept already today.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                CompPitJumboBroom b = parent.TryGetComp<CompPitJumboBroom>();
                bool named = b != null && b.Swept(usedBy);
                if (b != null && b.namedBy == usedBy.thingIDNumber) PitThoughts.Give(usedBy, "OS_PitThought_TalkedToJumbo");
                if (named) Messages.Message(usedBy.LabelShort + " has swept with old jumbo's whisker broom every day for a week now, and somewhere in there started talking to it while they sweep, about the weather, and the colony, and what they had for dinner. They call it Jumbo. It is Jumbo now.", new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
                Map map = usedBy.MapHeld;
                if (map == null) return;
                var filth = new List<Thing>();
                foreach (IntVec3 c in GenRadial.RadialCellsAround(usedBy.PositionHeld, PitMenagerie.SweepRadius, true))
                {
                    if (!c.InBounds(map)) continue;
                    List<Thing> here = c.GetThingList(map);
                    for (int i = 0; i < here.Count; i++) if (here[i] is Filth) filth.Add(here[i]);
                }
                for (int i = 0; i < filth.Count; i++) filth[i].Destroy(DestroyMode.Vanish);
                MoteMaker.ThrowText(usedBy.DrawPos, map, "*swish, swish*", 3f);
                string home = "";
                try { home = PitMenagerie.SweptHome(usedBy, map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the broom on the menagerie floor: " + e, 81224566); }
                if (home.Length > 0) { Messages.Message(home, new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false); return; }
                Messages.Message(usedBy.LabelShort + " has swept round with old jumbo's whisker broom, and " + (filth.Count == 0 ? "there was nothing to sweep, but it swept anyway, and something nobody could see went out of the door in a little cloud." : "it's all gone, " + filth.Count + " lots of it, and some sawdust nobody could see besides, out of the door in a little cloud."), new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] old jumbo's broom: " + e, 81224103); }
        }
    }

    // the mermaid's scale (round 718): sleepers in its room at night dream of her
    public class CompPitMermaidScale : ThingComp
    {
        public override void CompTickRare()
        {
            base.CompTickRare();
            try
            {
                if (!parent.Spawned || !PitBiomes.NightNow()) return;
                Room room = parent.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                foreach (Pawn p in parent.Map.mapPawns.FreeColonistsSpawned)
                    if (!p.Awake() && p.GetRoom() == room) PitThoughts.Give(p, "OS_PitThought_Mermaid");
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the mermaid's scale: " + e, 81224110); }
        }
    }

    public class CompProperties_PitMermaidScale : CompProperties { public CompProperties_PitMermaidScale() { compClass = typeof(CompPitMermaidScale); } }

    // the menagerie's parade drum (round 719): once a day, beaten, it cheers everyone in earshot
    public class CompPitDrum : ThingComp
    {
        public int last = -999999;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref last, "osDrumLast", -999999);
        }

        public bool Ready { get { return Find.TickManager.TicksGame - last >= GenDate.TicksPerDay; } }

        public override string CompInspectStringExtra() { return Ready ? "Ready to beat." : "It has been beaten today."; }
    }

    public class CompProperties_PitDrum : CompProperties { public CompProperties_PitDrum() { compClass = typeof(CompPitDrum); } }

    public class CompUseEffect_PitDrum : CompUseEffect
    {
        public const float Earshot = 15f, DrumJoy = 0.2f;

        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            CompPitDrum d = parent.TryGetComp<CompPitDrum>();
            if (d != null && !d.Ready) return "It has been beaten already today.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                CompPitDrum d = parent.TryGetComp<CompPitDrum>();
                if (d != null) d.last = Find.TickManager.TicksGame;
                Map map = usedBy.MapHeld;
                if (map == null) return;
                int n = 0;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || !p.Position.InHorDistOf(usedBy.PositionHeld, Earshot) || p.needs == null || p.needs.joy == null) continue;
                    p.needs.joy.CurLevel = Math.Min(1f, p.needs.joy.CurLevel + DrumJoy);
                    n++;
                }
                MoteMaker.ThrowText(usedBy.DrawPos, map, "*boom, boom, boom*", 3.5f);
                try { if (ParadeDay(usedBy, map)) return; }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] parade day: " + e, 81237108); }
                Messages.Message(usedBy.LabelShort + " has beaten the drowned menagerie's parade drum, slow, boom, boom, the way it went round the ring, and " + (n <= 1 ? "marched about a bit to it." : n + " people stopped what they were doing and marched about a bit, laughing.") , new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the parade drum: " + e, 81224112); }
        }

        public const int ParadeEvery = 900000;      // a quadrum

        // the drum, the steam organ and the carousel horse together: a parade day (round 1427)
        static bool ParadeDay(Pawn usedBy, Map map)
        {
            PitLog log = PitLog.Get;
            if (log == null || (log.paradeDayAt > 0 && Find.TickManager.TicksGame - log.paradeDayAt < ParadeEvery)) return false;
            IntVec3 at = usedBy.PositionHeld;
            if (!Near(map, PitFair.OrganDef, at) || !Near(map, PitFair.HomeHorseDef, at)) return false;
            log.paradeDayAt = Find.TickManager.TicksGame;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) PitThoughts.Give(p, "OS_PitThought_ParadeDay");
            bool party = false;
            try
            {
                GatheringWorker w = GatheringDefOf.Party.Worker;
                if (w != null && w.CanExecute(map, usedBy)) party = w.TryExecute(map, usedBy);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] parade day, the party: " + e, 81237109); }
            Messages.Message(usedBy.LabelShort + " has beaten the parade drum, boom, boom, and the steam organ took it up with a wheeze, and the carousel horse began to turn, and that was it: everybody stopped work. It's parade day." + (party ? "" : " Nobody quite knows where to have it, but they're having it."), new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        static bool Near(Map map, string defName, IntVec3 at)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (def == null) return false;
            List<Thing> all = map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++) if (all[i].Spawned && all[i].Position.InHorDistOf(at, Earshot)) return true;
            return false;
        }
    }
}
