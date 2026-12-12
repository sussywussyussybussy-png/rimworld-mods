// THE DROWNED TAILOR'S SHOP (round 900), a stratum below the unbottom. A tailor's shop sunk whole: honey-coloured boards
// dusted with chalk (OS_PitTailorBoards), bolts of cloth stacked to the ceiling, tailor's dummies standing about in
// half-finished suits with the tacking still in, tape measures on every hook, a fitting room at the back with a
// three-way mirror, and here and there a long cutting table with cloth and chalk and shears on it
// (OS_PitFeature_CuttingTable). By day pin tenrecs potter under the tables, tape-measure birds-of-paradise flutter
// about trailing their tapes and thimble chinchillas hop along the table edges; at night shears tailorbirds snip along
// lines nobody can see, chalk platypuses draw lines across the floor, and the needle hornet hunts along the seams.
// Very rarely the bolt merino goes between the shelves, unrolling.
// Redesign 27 (9 Dec): these were a crab, a jelly, a snail, a squid, a cuttle, a shark and a whale. The defNames stay.
//  - A FITTING (round 900). A diver who waits at a cutting table (within Reach) FittingLooks looks is measured, by
//    nobody, once a dive each (fittedFor), and from the rail at the back comes one of Suits, made to measure for
//    somebody who never came back to collect it, one the colony has not been fitted with yet if any
//    (PitLog.suitsMeasured); it is let out and taken in until it fits them. They cannot carry it up, so the shop does
//    the next best thing: the worst-worn thing they have on is mended to its full hit points along every seam, and if
//    it is below MendUpTo it is made one quality better. OS_PitThought_Fitted (+3).
//  - A CHALK LINE (round 901). At night a diver who comes within ChalkReach of a chalk platypus, while not inside a line
//    already, has the platypus go round them on the floor pushing its bill, once a dive each platypus (chalkUsed), and
//    leave a clean chalk circle ChalkRadius across with them in the middle of it (chalkAt, chalkUntil, ChalkTicks).
//    Hunters will not cross a tailor's chalk line: anything already hunting within ChalkStop of it stops at the line
//    (RecoverFromState), and while the diver stays inside it nothing starts hunting them (PitTailor.Chalked, per pair,
//    in PitHunt). OS_PitThought_ChalkLine (+2). ErrorOnce 81224204.
//  - PINNED BY ITS SHADOW (round 902). A hunter that comes within PinReach of a pin tenrec while a diver is within
//    PinWatch is pinned to the floor by its shadow: every pin tenrec within PinReach of it runs in and pins its shadow
//    down at the edges with pins off its back, and it cannot move for PinStun ticks for every tenrec that pinned it,
//    up to PinMost tenrecs. Its hunt goes on afterwards; it only loses the time. Each hunter is pinned once a dive
//    (pinnedDown). ErrorOnce 81224205.
//  - TAKING THEIR MEASUREMENTS (round 903). By day a diver who comes within TapeReach of a tape-measure bird-of-paradise, once a
//    dive (tapeMeasured), has the bird lay its tail-tapes across them, chest and waist and inside leg, and their
//    measurements are written out in chalk on the floor (the same every dive for the same diver). Measured, their
//    fitting at a cutting table this dive comes at once, at the first look, and is made exactly to measure: their worst
//    garment is made MeasuredSteps qualities better instead of one, still only up to MendUpTo.
//    OS_PitThought_Measured (+1).
//  - THE DUMMIES (round 904). Once a dive (dummiesSet) a tailor's dummy in a half-finished suit is stood near each
//    cutting table, up to DummiesMost (OS_PitTailorsDummy, new art). A hunter that comes within DummyReach of a dummy
//    while it is within DummyWatch of a diver takes the dummy for one, as anything would in that light, and goes for it
//    instead: it carries the dummy off into the dark in a cloud of horsehair stuffing, its hunt over
//    (RecoverFromState), and the dummy is gone. Each dummy goes once. ErrorOnce 81224206.
//  - THE THREE-WAY MIRROR (round 905). After a fitting the diver steps behind the curtain at the back into the fitting
//    room and sees themselves in the three-way mirror, from the front and both sides at once, as nobody ever does:
//    OS_PitThought_ThreeWayMirror, by the average quality of everything they have on (MirrorStage: poor -1, normal
//    +2, good or excellent +4, masterwork or better +6), so a diver dressed by the shop likes what they see. And for
//    MirrorTicks afterwards there are three of them to anything hunting (mirrorUntil), the mirror still holding the
//    other two, and it cannot tell which to go for: seen only MirrorSight as far (PitTailor.Tripled, in PitHunt).
//  - A SEAM (round 906). At night a diver with a wound that wants tending who comes within ShearsReach of a shears
//    tailorbird, once a dive each (stitchedUp), has the bird cut away the torn cloth round it, snip, snip, and stitch the
//    wound shut like a seam: every condition of theirs that can be tended now is tended, at SeamQuality.
//    OS_PitThought_Stitched (+2). ErrorOnce 81224207.
//  - A THIMBLE (round 907). By day a diver who comes within ThimbleReach of a thimble chinchilla, once a dive each
//    (thimbled), is given a thimble out of its fur, a hard silver-grey one, dimpled all over, that fits their finger as
//    if it had been made for it. The needle hornet knows a thimble when it sees one, and a needle cannot get through a
//    thimble: for the rest of the dive it will not start after a diver who has one (PitTailor.Thimbled, per pair, in
//    PitHunt; only the needle hornet). OS_PitThought_Thimble (+1).
//  - THE BOLT MERINO UNROLLING (round 908). When a diver comes within WhaleReach of the bolt merino, once a dive
//    (boltUnrolled), it goes slowly past them all and its fleece unrolls as it goes, yard after yard of it, and leaves a length of
//    cloth on the floor by each diver within WhaleReach (Lengths: mostly plain cloth, sometimes synthread or
//    devilstrand, very rarely hyperweave), and somewhere in the shop a suit is hung up for each of them, a fresh one if
//    any (PitLog.suitsMeasured): it is the quickest way through the sixteen. OS_PitThought_Unrolled (+3).
//  - THE LAST SUIT (round 909, the shop finished). When the colony has been measured for all sixteen suits
//    (PitLog.suitsMeasured), the next time a diver is on the layer the sewing machine runs by itself, all the way to
//    the end of a seam, and from the rail at the back comes the last suit, cut to a pattern in the book with no name
//    against it, and it is for them: it fits them before it is let out. Every hunt on the layer ends; everything they
//    have on is mended to full and made one quality better, up to legendary; every colonist has
//    OS_PitThought_LastSuit (+6 there, +3 elsewhere); a letter; and a diver is given one of the tailor's dummies,
//    OS_PitHomeDummy (Building_PitHomeDummy, new art): every morning at Building_PitHomeDummy.DressHour everyone awake
//    in its room straightens up in front of it and their worst-worn garment is mended a little (DressMend of its hit
//    points), and OS_PitThought_Dressed (+2). From then on nothing hunts in the shop (PitTailor.Closed, in PitHunt).
//    PitLog.tailorClosed. ErrorOnce 81224208.
//  - Also (round 1504): The Last Suit can no longer come off the rail at an ordinary fitting, or be hung up by the bolt
//    merino, before the end. Fittings and the merino pick only from the ordinary suits (Pick, Fittable), of which there
//    are sixteen again, as the letter always said (a cricket blazer was added before the christening gown); the finale
//    comes when those sixteen are measured (Known), and The Last Suit goes into PitLog.suitsMeasured at the finale.
//    Saved lists keep the suits by name, so an old save that already had The Last Suit from a fitting simply needs the
//    ordinary ones it is missing.
//  - A THIMBLE TO KEEP (round 1505). The thimble chinchilla's thimble (round 907) is a real thing now, OS_PitShopThimble
//    (new art), and comes up with the diver: it goes straight on to their finger (worn on the hands, belt layer, kept
//    on: forced, so the outfit does not take it off), or into their pack if something is in the way. At home it is
//    only a thimble, and a little help with any work done with the hands (GeneralLaborSpeed, in the def). Back in the
//    shop, a needle still cannot get through it: on any later dive the needle hornet will not start after a diver who
//    wears or carries one (HasThimble, in Thimbled), chinchilla or no chinchilla. A diver who has one already is not
//    given another; the chinchilla only looks at it and is satisfied. ErrorOnce 81237300.
//  - PUSHED HOME (round 1545). The needle hornet had nothing of its own but its sting. Now, when one that is hunting
//    comes within NeedleReach of a diver it will not go for because of a thimble (Thimbled: one from a chinchilla this
//    dive, or one kept from an earlier dive), the diver puts the thimble to the eye end of it and pushes, the way you
//    push a needle through heavy cloth, and it goes into the floorboards up to its eye and sticks there: its hunt ends
//    (RecoverFromState) and it is stunned NeedleStun ticks while it works itself loose. Once a dive each hornet
//    (needlePushed). So a diver with a thimble can stand by a diver without one. OS_PitThought_PushedNeedle (+3).
//    ErrorOnce 81237500. Also (round 1545): a diver measured by a tape-measure bird after they have already had their
//    fitting that dive is no longer told that their fitting will be made to measure; the chalk is only for the record.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitTailor
    {
        public const string Key = "Tailor", TableDef = "OS_PitFeature_CuttingTable", Floor = "OS_PitTailorBoards", WhaleDef = "Fish_Pit_BoltWhale";
        public const float Reach = 1.5f;
        public const int FittingLooks = 2;
        public const QualityCategory MendUpTo = QualityCategory.Masterwork;
        public const string CuttleDef = "Fish_Pit_ChalkCuttle";
        public const float ChalkReach = 3f, ChalkRadius = 4f, ChalkStop = 8f;
        public const int ChalkTicks = 15000;
        public const string CrabDef = "Fish_Pit_PinCrab";
        public const float PinReach = 2.5f, PinWatch = 12f;
        public const int PinStun = 600, PinMost = 5;
        public const string JellyDef = "Fish_Pit_TapeJelly";
        public const float TapeReach = 2f;
        public const int MeasuredSteps = 2;
        public const string DummyDef = "OS_PitTailorsDummy";
        public const float DummyReach = 3f, DummyWatch = 12f;
        public const int DummiesMost = 6;
        public const int MirrorTicks = 10000;
        public const float MirrorSight = 0.34f;
        public const string SquidDef = "Fish_Pit_ShearsSquid";
        public const float ShearsReach = 2.5f, SeamQuality = 0.7f;
        public const string SnailDef = "Fish_Pit_ThimbleSnail", SharkDef = "Fish_Pit_NeedleShark";
        public const float ThimbleReach = 1.5f;
        public const string ThimbleDef = "OS_PitShopThimble";
        public const float WhaleReach = 6f;
        public const string HomeDummyDef = "OS_PitHomeDummy";
        public const float NeedleReach = 2f;
        public const int NeedleStun = 2500;

        // "def|least|most|chance": the length of cloth the bolt merino leaves, picked in order by chance, the last for sure.
        public static readonly string[] Lengths = { "Hyperweave|6|10|0.05", "DevilstrandCloth|12|20|0.15", "Synthread|15|25|0.25", "Cloth|30|50|1" };

        // "the suit|who it was for": sixteen suits made to measure for customers who never came back to collect them.
        public static readonly string[] Suits =
        {
            "a charcoal worsted three-piece|for a Mr Abernethy, who was to be married on the Saturday",
            "a summer suit in cream linen|for somebody who was going abroad, and went",
            "a bottle-green velvet smoking jacket|for a gentleman who gave up smoking the week after he ordered it",
            "a navy blazer with brass buttons|for a boy who was going to sea",
            "a tweed shooting coat with a pocket for everything|for a Colonel Ruddle, who never said what for",
            "a dove-grey morning coat|for a wedding that was called off",
            "a black tailcoat|for a conductor who had one concert left",
            "a waistcoat in gold brocade|for a Mrs Pell, who said it was for a party and never said whose",
            "an overcoat with a velvet collar|for the coldest winter anybody could remember, which never came",
            "a pinstripe double-breasted|for a young man who was going to be somebody in the city",
            "a plain brown suit|for a clerk who wanted, just once, something that fitted",
            "a riding habit in fawn|for a Miss Carrow, who rode every morning, until she didn't",
            "a midnight-blue dinner jacket|for a dance at the end of the pier",
            "a reefer jacket in pilot cloth|for the harbour pilot, measured twice because he could not stand still",
            "a cricket blazer striped like a deckchair|for the second eleven's new wicketkeeper, picked at last",
            "a christening gown, very small|the only thing the shop ever made for nothing",
            "The Last Suit|cut to a pattern in the book with no name against it",
        };
        public static string Suit(int i) { string s = Suits[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string For(int i) { string s = Suits[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The Last Suit (the last of Suits) only comes off the rail at the end; fittings give the other sixteen (round 1504).
        public static int Fittable { get { return Suits.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Fittable; i++) if (log.suitsMeasured.Contains(Suit(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.tailorClosed && Known(fin) >= Fittable) { LastSuit(map, fin); return; }
            ChalkLine(map, mem);
            Pin(map, mem);
            Measure(map, mem);
            Dummies(map, mem);
            Seam(map, mem);
            Thimble(map, mem);
            PushNeedle(map, mem);
            if (!mem.boltUnrolled) Unroll(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(TableDef);
            if (def == null) return;
            List<Thing> tables = map.listerThings.ThingsOfDef(def);
            if (tables.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.fittedFor.Contains(p.thingIDNumber)) continue;
                Thing t = Near(tables, p.Position, Reach);
                if (t == null) { mem.fittingNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.fittingNear.TryGetValue(p.thingIDNumber, out n);
                mem.fittingNear[p.thingIDNumber] = ++n;
                if (n < (mem.tapeMeasured.Contains(p.thingIDNumber) ? 1 : FittingLooks)) { MoteMaker.ThrowText(t.DrawPos, map, "*snip*", 3f); continue; }
                mem.fittingNear.Remove(p.thingIDNumber);
                mem.fittedFor.Add(p.thingIDNumber);
                Fitting(p, t, map);
            }
        }

        // ---------------------------------------------------------------- the last suit (round 909)
        static void LastSuit(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.tailorClosed = true;
            if (!log.suitsMeasured.Contains(Suit(Suits.Length - 1))) log.suitsMeasured.Add(Suit(Suits.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitTailor.LastSuit: " + e, 81224208); } catch { } }
            }
            if (by.apparel != null)
                foreach (Apparel ap in new List<Apparel>(by.apparel.WornApparel))
                {
                    if (ap == null) continue;
                    if (ap.def.useHitPoints) ap.HitPoints = ap.MaxHitPoints;
                    CompQuality q = ap.TryGetComp<CompQuality>();
                    if (q != null && q.Quality < QualityCategory.Legendary) q.SetQuality((QualityCategory)((int)q.Quality + 1), ArtGenerationContext.Colony);
                }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastSuit", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeDummyDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            var names = new List<string>();
            foreach (Pawn p in there) names.Add(p.LabelShort);
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*the last suit*", 6f);
            Find.LetterStack.ReceiveLetter("The last suit", col + " has been measured now for every suit on the rail of the drowned tailor's shop, all sixteen of them, from Mr Abernethy's wedding three-piece to the christening gown that was the only thing the shop ever made for nothing, every one of them made for somebody who never came back to collect it.\n\nAnd the shop knew. When " + string.Join(", ", names.ToArray()) + " came in, the sewing machine at the back began to run by itself, all the way to the end of a long seam, and stopped, and the tape measures on all the hooks stopped swinging, and from the rail at the back came the last suit, cut to a pattern in the book with no name against it.\n\nIt was for " + by.LabelShort + ". It fitted them before anybody had let it out or taken it in; it had always been going to. They could not carry it up, any more than the others, but while they stood in it everything they had on was mended to the last thread and made better than it was, and they came out of the fitting room standing up straighter than anyone had seen them stand.\n\nThe pin tenrecs came out from under the cutting tables to see it, and the tape-measure birds-of-paradise sat still with their tapes hanging, and the needle hornet lay along a seam in the floor with its wings folded.\n\nThen the dummies in their half-finished suits turned, one by one, to face the door, all but one, and somebody, nobody, lifted it down off its stand and put it in " + by.LabelShort + "'s arms.\n\nAt home, every morning, whoever is in the room with it straightens up in front of it and finds their clothes a little better mended than they were.\n\nThe shop is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.tailorClosed;
        }

        // ---------------------------------------------------------------- a fitting (round 900)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Fittable; i++) if (log == null || !log.suitsMeasured.Contains(Suit(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Fittable);
        }

        // The worst-worn thing a pawn has on (lowest share of its hit points), or null.
        static Apparel Worst(Pawn p)
        {
            if (p.apparel == null) return null;
            Apparel worst = null; float least = 2f;
            foreach (Apparel a in p.apparel.WornApparel)
            {
                if (a == null || !a.def.useHitPoints || a.MaxHitPoints <= 0) continue;
                float f = (float)a.HitPoints / a.MaxHitPoints;
                if (f < least) { least = f; worst = a; }
            }
            return worst;
        }

        // Mends a garment to full and makes it one quality better below MendUpTo. Says what was done, or "".
        static string Mend(Apparel a, int steps)
        {
            if (a == null) return "";
            bool torn = a.HitPoints < a.MaxHitPoints;
            a.HitPoints = a.MaxHitPoints;
            bool better = false;
            CompQuality q = a.TryGetComp<CompQuality>();
            if (q != null && q.Quality < MendUpTo)
            {
                int to = Math.Min((int)q.Quality + Math.Max(1, steps), (int)MendUpTo);
                q.SetQuality((QualityCategory)to, ArtGenerationContext.Colony);
                better = true;
            }
            if (!torn && !better) return "";
            return " and while they stood there their " + a.LabelNoCount + " was taken off the hanger behind the curtain " + (torn ? "mended along every seam" : "pressed") + (better ? ", and better made than it ever was" : "") + ".";
        }

        static void Fitting(Pawn p, Thing table, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.suitsMeasured.Contains(Suit(i));
            if (isNew) log.suitsMeasured.Add(Suit(i));
            PitMapMemory mm = PitMapMemory.Of(map);
            bool toMeasure = mm != null && mm.tapeMeasured.Contains(p.thingIDNumber);
            string mended = Mend(Worst(p), toMeasure ? MeasuredSteps : 1);
            string fit = !toMeasure ? "" : " The suit had been cut to their measurements, the ones in chalk on the floor, and it fitted like nothing has ever fitted them.";
            PitThoughts.Give(p, "OS_PitThought_Fitted");
            MoteMaker.ThrowText(table.DrawPos, map, "*" + Suit(i) + "*", 4f);
            Messages.Message(p.LabelShort + " stood at the cutting table in the drowned tailor's shop, and the tape measure on it uncurled by itself and went round them, chest and waist and inside leg, and the chalk wrote it down, and from the rail at the back came " + Suit(i) + ", made to measure " + For(i) + ", who never came back to collect it. It was let out and taken in, there and then, until it fitted " + p.LabelShort + " exactly; they could not carry it up, so it went back on the rail" + (mended.Length > 0 ? ";" + mended : ".") + fit + (isNew ? " (" + Known(log) + " of " + Fittable + " suits.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            if (mm != null) ThreeWayMirror(p, map, mm);
        }

        // ---------------------------------------------------------------- the three-way mirror (round 905)
        // 0 poor or nothing on, 1 normal, 2 good or excellent, 3 masterwork or better, by the average quality worn.
        public static int MirrorStage(Pawn p)
        {
            if (p.apparel == null) return 0;
            int sum = 0, n = 0;
            foreach (Apparel a in p.apparel.WornApparel)
            {
                CompQuality q = a == null ? null : a.TryGetComp<CompQuality>();
                if (q == null) continue;
                sum += (int)q.Quality; n++;
            }
            if (n == 0) return 0;
            float avg = (float)sum / n;
            if (avg >= (float)(int)QualityCategory.Masterwork - 0.01f) return 3;
            if (avg >= (float)(int)QualityCategory.Good - 0.01f) return 2;
            if (avg >= (float)(int)QualityCategory.Normal - 0.01f) return 1;
            return 0;
        }

        static void ThreeWayMirror(Pawn p, Map map, PitMapMemory mem)
        {
            int stage = MirrorStage(p);
            PitThoughts.Give(p, "OS_PitThought_ThreeWayMirror", stage);
            mem.mirrorUntil[p.thingIDNumber] = Find.TickManager.TicksGame + MirrorTicks;
            string[] saw = { "and did not much like what they saw from the sides", "and thought they would do", "and liked what they saw from every side", "and could not stop looking, from every side, at somebody very well dressed indeed" };
            MoteMaker.ThrowText(p.DrawPos, map, "*three of them*", 4f);
            Messages.Message(p.LabelShort + " stepped behind the curtain into the fitting room at the back of the drowned tailor's shop and saw themselves in the three-way mirror, from the front and from both sides at once, as nobody ever sees themselves, " + saw[stage] + ". When they came out the mirror kept the other two of them for a while, and anything hunting the shop will see three of them and not know which to go for.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        public static bool Tripled(Pawn d, Map map)
        {
            if (d == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            return mem != null && mem.mirrorUntil.TryGetValue(d.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        // ---------------------------------------------------------------- a chalk line (round 901)
        static bool Hunting(Pawn f)
        {
            return f != null && !f.Dead && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        static void ChalkLine(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> cuttles = PitLido.Alive(map, CuttleDef);
            if (cuttles.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            foreach (Pawn c in cuttles)
            {
                if (mem.chalkUsed.Contains(c.thingIDNumber)) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Downed || !p.Position.InHorDistOf(c.Position, ChalkReach)) continue;
                    int until;
                    if (mem.chalkUntil.TryGetValue(p.thingIDNumber, out until) && now < until) continue;
                    d = p; break;
                }
                if (d == null) continue;
                mem.chalkUsed.Add(c.thingIDNumber);
                mem.chalkAt[d.thingIDNumber] = map.cellIndices.CellToIndex(d.Position);
                mem.chalkUntil[d.thingIDNumber] = now + ChalkTicks;
                foreach (IntVec3 cell in GenRadial.RadialCellsAround(d.Position, ChalkRadius, true))
                    if (cell.InBounds(map) && !cell.InHorDistOf(d.Position, ChalkRadius - 1f)) FleckMaker.ThrowDustPuff(cell, map, 0.6f);
                int stopped = 0;
                foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
                {
                    if (!Hunting(a) || !a.Position.InHorDistOf(d.Position, ChalkStop)) continue;
                    try { a.MentalState.RecoverFromState(); stopped++; }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitTailor.ChalkLine: " + e, 81224204); } catch { } }
                }
                PitThoughts.Give(d, "OS_PitThought_ChalkLine");
                MoteMaker.ThrowText(c.DrawPos, map, "*a chalk line*", 4f);
                Messages.Message("A chalk platypus came out of the dark of the drowned tailor's shop and went round " + d.LabelShort + " on the floor, once, pushing its bill along, and left a clean chalk circle with them in the middle of it, the kind a tailor draws round a pattern before he cuts. Nothing that hunts will cross a tailor's line" + (stopped > 0 ? (stopped == 1 ? "; the thing that was coming for them stopped at it, and turned away." : "; the " + stopped + " things that were coming stopped at it, and turned away.") : ".") + " It will not last the night, and it is only good while they stand inside it.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- pinned by its shadow (round 902)
        static void Pin(Map map, PitMapMemory mem)
        {
            List<Pawn> crabs = PitLido.Alive(map, CrabDef);
            if (crabs.Count == 0) return;
            foreach (Pawn f in map.mapPawns.AllPawnsSpawned)
            {
                if (!Hunting(f) || mem.pinnedDown.Contains(f.thingIDNumber)) continue;
                var by = new List<Pawn>();
                foreach (Pawn c in crabs) if (c.Position.InHorDistOf(f.Position, PinReach)) by.Add(c);
                if (by.Count == 0) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(f.Position, PinWatch)) { d = p; break; }
                if (d == null) continue;
                mem.pinnedDown.Add(f.thingIDNumber);
                int n = Math.Min(by.Count, PinMost);
                try { if (f.stances != null) f.stances.stunner.StunFor(PinStun * n, by[0], false, false); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitTailor.Pin: " + e, 81224205); } catch { } }
                MoteMaker.ThrowText(f.DrawPos, map, n == 1 ? "*pinned*" : "*pinned, " + n + " times*", 4f);
                Messages.Message((n == 1 ? "A pin tenrec" : n + " pin tenrecs") + " ran in under " + f.LabelShort + " as it came for " + d.LabelShort + " across the drowned tailor's shop, and pinned its shadow to the floor at the edges with quills off " + (n == 1 ? "its back" : "their backs") + ", neatly, the way a pattern is pinned to the cloth before it is cut. It cannot go anywhere until the pins come out" + (n > 1 ? ", and there are a great many of them." : ".") + " It is still hunting; it has only lost the time.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- taking their measurements (round 903)
        static void Measure(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> jellies = PitLido.Alive(map, JellyDef);
            if (jellies.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.tapeMeasured.Contains(p.thingIDNumber)) continue;
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(p.Position, TapeReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                mem.tapeMeasured.Add(p.thingIDNumber);
                float size = p.BodySize > 0f ? p.BodySize : 1f;
                int chest, waist, leg;
                Rand.PushState(p.thingIDNumber * 17 + 903);
                try
                {
                    chest = (int)Math.Round((34 + Rand.Range(0, 10)) * size);
                    waist = (int)Math.Round((28 + Rand.Range(0, 12)) * size);
                    leg = (int)Math.Round((28 + Rand.Range(0, 7)) * size);
                }
                finally { Rand.PopState(); }
                PitThoughts.Give(p, "OS_PitThought_Measured");
                MoteMaker.ThrowText(p.DrawPos, map, "*" + chest + ", " + waist + ", " + leg + "*", 4f);
                string after = mem.fittedFor.Contains(p.thingIDNumber)
                    ? " They have had their fitting this dive already, so the chalk is only for the record."      // round 1545
                    : " Their fitting at a cutting table this dive will be made exactly to measure.";
                Messages.Message("A tape-measure bird-of-paradise fluttered up to " + p.LabelShort + " in the drowned tailor's shop and laid its long tail-tapes across them, very lightly, chest and waist and inside leg, and somewhere in the shop a piece of chalk wrote it all down on the floor in a neat round hand: chest " + chest + ", waist " + waist + ", inside leg " + leg + "." + after, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the dummies (round 904)
        static void Dummies(Map map, PitMapMemory mem)
        {
            ThingDef dd = DefDatabase<ThingDef>.GetNamedSilentFail(DummyDef);
            if (dd == null) return;
            if (!mem.dummiesSet)
            {
                mem.dummiesSet = true;
                ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(TableDef);
                if (td == null) return;
                int placed = 0;
                foreach (Thing t in map.listerThings.ThingsOfDef(td))
                {
                    if (placed >= DummiesMost) break;
                    IntVec3 at;
                    if (!CellFinder.TryFindRandomCellNear(t.Position, map, 3, c => c.Standable(map) && c.GetFirstBuilding(map) == null && !c.InHorDistOf(t.Position, 1.5f), out at)) continue;
                    try { GenSpawn.Spawn(ThingMaker.MakeThing(dd), at, map); placed++; }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitTailor.Dummies: " + e, 81224206); } catch { } }
                }
                return;
            }
            List<Thing> dummies = map.listerThings.ThingsOfDef(dd);
            if (dummies.Count == 0) return;
            foreach (Pawn f in map.mapPawns.AllPawnsSpawned)
            {
                if (!Hunting(f)) continue;
                Thing dummy = Near(dummies, f.Position, DummyReach);
                if (dummy == null) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(f.Position, DummyWatch)) { d = p; break; }
                if (d == null) continue;
                IntVec3 at = dummy.Position;
                try
                {
                    f.MentalState.RecoverFromState();
                    dummy.Destroy(DestroyMode.Vanish);
                    for (int i = 0; i < 3; i++) FleckMaker.ThrowDustPuff(at, map, 1.0f);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitTailor.Dummies: " + e, 81224206); } catch { } }
                MoteMaker.ThrowText(at.ToVector3Shifted(), map, "*horsehair*", 4f);
                Messages.Message(f.LabelShort + " was coming for " + d.LabelShort + " through the drowned tailor's shop when it saw one of the tailor's dummies standing there in its half-finished suit, and took it for a diver, as anything would in that light, and went for it instead. It carried the dummy off into the dark in a cloud of horsehair stuffing, very pleased with itself, and it will not be back tonight.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- a seam (round 906)
        static List<Hediff> Tendable(Pawn p)
        {
            var list = new List<Hediff>();
            if (p.health == null || p.health.hediffSet == null) return list;
            foreach (Hediff h in p.health.hediffSet.hediffs) if (h != null && h.TendableNow(false)) list.Add(h);
            return list;
        }

        static void Seam(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> squids = PitLido.Alive(map, SquidDef);
            if (squids.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (mem.stitchedUp.Contains(p.thingIDNumber)) continue;
                Pawn s = null;
                for (int i = 0; i < squids.Count; i++) if (squids[i].Position.InHorDistOf(p.Position, ShearsReach)) { s = squids[i]; break; }
                if (s == null) continue;
                List<Hediff> wounds = Tendable(p);
                if (wounds.Count == 0) continue;
                mem.stitchedUp.Add(p.thingIDNumber);
                int done = 0;
                for (int i = 0; i < wounds.Count; i++)
                {
                    try { wounds[i].Tended(SeamQuality, SeamQuality, i); done++; }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitTailor.Seam: " + e, 81224207); } catch { } }
                }
                if (done == 0) continue;
                PitThoughts.Give(p, "OS_PitThought_Stitched");
                MoteMaker.ThrowText(s.DrawPos, map, "*snip, snip*", 4f);
                Messages.Message("A shears tailorbird came out of the dark of the drowned tailor's shop to " + p.LabelShort + ", and with its bill cut away the torn cloth round " + (done == 1 ? "their wound" : "their wounds") + ", snip, snip, as neatly as a tailor cuts a pattern, and then stitched " + (done == 1 ? "it" : "every one of them") + " shut, small and even, like a seam that is meant to be seen.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- a thimble (round 907)
        static void Thimble(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> snails = PitLido.Alive(map, SnailDef);
            if (snails.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.thimbled.Contains(p.thingIDNumber)) continue;
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, ThimbleReach)) { s = snails[i]; break; }
                if (s == null) continue;
                mem.thimbled.Add(p.thingIDNumber);
                PitThoughts.Give(p, "OS_PitThought_Thimble");
                MoteMaker.ThrowText(s.DrawPos, map, "*ting*", 3f);
                if (HasThimble(p))
                {
                    Messages.Message("A thimble chinchilla hopped up " + p.LabelShort + "'s arm in the drowned tailor's shop with a thimble out of its fur, and found the one they had already, from another dive, and looked at it for a long moment, and tapped it once with a claw, ting, and went away satisfied. The needle hornet will not come after them; it never does, now.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                    continue;
                }
                string where = GiveThimble(p, map);
                Messages.Message("A thimble chinchilla hopped up " + p.LabelShort + "'s arm in the drowned tailor's shop and left them a thimble out of its fur, a hard silver-grey one, dimpled all over, that fits their finger as if it had been made for it" + where + ". The needle hornet knows a thimble when it sees one; a needle cannot get through a thimble, and it will not come after " + p.LabelShort + " for the rest of the dive, or on any dive after, while they keep it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- pushed home (round 1545)
        static void PushNeedle(Map map, PitMapMemory mem)
        {
            List<Pawn> hornets = PitLido.Alive(map, SharkDef);
            if (hornets.Count == 0) return;
            foreach (Pawn f in hornets)
            {
                if (!Hunting(f) || mem.needlePushed.Contains(f.thingIDNumber)) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (!p.Downed && p.Position.InHorDistOf(f.Position, NeedleReach) && Thimbled(p, f, map)) { d = p; break; }
                if (d == null) continue;
                mem.needlePushed.Add(f.thingIDNumber);
                try
                {
                    if (f.MentalState != null) f.MentalState.RecoverFromState();
                    if (f.stances != null) f.stances.stunner.StunFor(NeedleStun, d, false, false);
                    FleckMaker.ThrowDustPuff(f.Position, map, 0.8f);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitTailor.PushNeedle: " + e, 81237500); } catch { } }
                PitThoughts.Give(d, "OS_PitThought_PushedNeedle");
                MoteMaker.ThrowText(f.DrawPos, map, "*pushed home*", 4f);
                Messages.Message("The needle hornet came along a seam in the floor of the drowned tailor's shop, hunting, and passed too close to " + d.LabelShort + ", who had a thimble on; and " + d.LabelShort + " put the thimble to the eye end of it and pushed, the way you push a needle through heavy cloth, and it went into the floorboards up to its eye and stuck there. It will be a long while working itself loose, and it has forgotten whoever it was after.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // Whether a pawn wears or carries one of the shop's thimbles (round 1505).
        public static bool HasThimble(Pawn p)
        {
            if (p == null) return false;
            if (p.apparel != null)
                foreach (Apparel a in p.apparel.WornApparel) if (a != null && a.def.defName == ThimbleDef) return true;
            if (p.inventory != null)
                foreach (Thing t in p.inventory.innerContainer) if (t != null && t.def.defName == ThimbleDef) return true;
            return false;
        }

        // Puts a thimble on the diver's finger, or in their pack, or on the floor by them. Says where, or "".
        static string GiveThimble(Pawn p, Map map)
        {
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(ThimbleDef);
            if (td == null) return "";
            try
            {
                Thing t = ThingMaker.MakeThing(td);
                Apparel ap = t as Apparel;
                if (ap != null && p.apparel != null && ApparelUtility.HasPartsToWear(p, td) && p.apparel.CanWearWithoutDroppingAnything(td))
                {
                    p.apparel.Wear(ap, false, false);
                    if (p.outfits != null && p.outfits.forcedHandler != null) p.outfits.forcedHandler.SetForced(ap, true);
                    return ", and it went straight on, and stayed on";
                }
                if (p.inventory != null && p.inventory.innerContainer.TryAdd(t)) return ", and it went into their pack to take home";
                GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
                return ", and dropped it by their feet";
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitTailor.GiveThimble: " + e, 81237300); } catch { } }
            return "";
        }

        // ---------------------------------------------------------------- the bolt merino unrolling (round 908)
        static Thing Length()
        {
            foreach (string l in Lengths)
            {
                string[] f = l.Split('|');
                if (f.Length < 4) continue;
                ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(f[0]);
                if (td == null || Rand.Value >= float.Parse(f[3], System.Globalization.CultureInfo.InvariantCulture)) continue;
                Thing t = ThingMaker.MakeThing(td);
                t.stackCount = Math.Max(1, Math.Min(td.stackLimit, Rand.RangeInclusive(int.Parse(f[1]), int.Parse(f[2]))));
                return t;
            }
            return null;
        }

        static void Unroll(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                var near = new List<Pawn>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) near.Add(p);
                if (near.Count == 0) continue;
                mem.boltUnrolled = true;
                PitLog log = PitLog.Get;
                var left = new List<string>();
                int fresh = 0;
                foreach (Pawn p in near)
                {
                    int i = Pick();
                    if (log != null && !log.suitsMeasured.Contains(Suit(i))) { log.suitsMeasured.Add(Suit(i)); fresh++; }
                    Thing t = Length();
                    if (t != null) GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
                    PitThoughts.Give(p, "OS_PitThought_Unrolled");
                    left.Add((t != null ? t.stackCount + " " + t.def.label + " by " : "nothing by ") + p.LabelShort + " and " + Suit(i) + " hung up for them");
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*yard after yard*", 6f);
                Messages.Message("The bolt merino came slowly between the shelves of the drowned tailor's shop and past " + (near.Count == 1 ? near[0].LabelShort : "them all") + ", and its fleece unrolled as it went, yard after yard of it, the way a bolt of cloth goes across a cutting table, and where it had been there was cloth on the floor: " + string.Join("; ", left.ToArray()) + "." + (fresh > 0 && log != null ? " (" + Known(log) + " of " + Fittable + " suits.)" : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        public static bool Thimbled(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null || PitHunt.FishName(f) != SharkDef) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            if (HasThimble(d)) return true;      // one kept from an earlier dive (round 1505)
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && mem.thimbled.Contains(d.thingIDNumber);
        }

        public static bool Chalked(Pawn d, Map map)
        {
            if (d == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return false;
            int until, at;
            if (!mem.chalkUntil.TryGetValue(d.thingIDNumber, out until) || Find.TickManager.TicksGame >= until) return false;
            if (!mem.chalkAt.TryGetValue(d.thingIDNumber, out at)) return false;
            return d.Position.InHorDistOf(map.cellIndices.IndexToCell(at), ChalkRadius);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // One of the tailor's dummies, at home (round 909): every morning at DressHour whoever is awake in its room
    // straightens up in front of it, and their worst-worn garment is mended a little.
    public class Building_PitHomeDummy : Building
    {
        public const int DressHour = 7;
        public const float DressMend = 0.1f;
        int lastDay = -1, mornings;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeDummyDay", -1);
            Scribe_Values.Look(ref mornings, "osHomeDummyMornings", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != DressHour) return;
                lastDay = day;
                mornings++;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                var there = new List<string>();
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room || p.apparel == null) continue;
                    Apparel worst = null; float least = 2f;
                    foreach (Apparel a in p.apparel.WornApparel)
                    {
                        if (a == null || !a.def.useHitPoints || a.MaxHitPoints <= 0) continue;
                        float f = (float)a.HitPoints / a.MaxHitPoints;
                        if (f < least) { least = f; worst = a; }
                    }
                    if (worst != null && worst.HitPoints < worst.MaxHitPoints)
                        worst.HitPoints = Math.Min(worst.MaxHitPoints, worst.HitPoints + Math.Max(1, (int)(worst.MaxHitPoints * DressMend)));
                    PitThoughts.Give(p, "OS_PitThought_Dressed");
                    there.Add(p.LabelShort);
                }
                if (there.Count > 0) Messages.Message("The tailor's dummy from the drowned tailor's shop stood in the morning light in its half-finished suit, as it does, and " + string.Join(", ", there.ToArray()) + (there.Count == 1 ? " straightened up in front of it without meaning to, and found their clothes" : " all straightened up in front of it without meaning to, and found their clothes") + " a little better mended than they had been.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the tailor's dummy: " + e, 81237006); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Suits from the drowned tailor's shop: " + PitTailor.Known(log) + " of " + PitTailor.Fittable + "\nMornings it has dressed the room: " + mornings;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
