// THE DROWNED PRINTING WORKS (round 930), a stratum below the unbottom. A newspaper's printing works sunk whole: black
// boards sticky with old ink (OS_PitPrintworksBoards), a long room of iron hand presses gone to rust
// (OS_PitFeature_PrintingPress), type cases of tiny lead letters in shallow drawers, rollers and ink slabs, a
// guillotine, bales of soaked paper, and on the stone the last edition, half set. By day type packrats carry single
// letters about, ink skunks spray black through the water and galley Surinam toads creep along the benches with a
// page of set type on their backs; at night press gibbons clank where they hang, proof leaf insects show pages in
// mirror writing, and the guillotine falcon hunts. Very rarely the broadsheet quetzalcoatlus comes through, its wings
// as broad as a newspaper unfolded.
// Redesign 30 (9 Dec): these were a crab, a jelly, a snail, a squid, a cuttle, a shark and a whale. The defNames stay.
//  - A HEADLINE PRINTED (round 930). A diver who stands at a press (within Reach) PressLooks looks, once a dive each
//    (pressedBy), finds a headline still locked in the forme, set in type on the night the water came and never
//    printed: one of Headlines, one the colony has not printed yet if any (PitLog.headlinesPrinted). They ink it and
//    pull the bar, and the press prints it, at last, and they read what it said underneath. PrintJoy recreation and
//    OS_PitThought_Printed (+3).
//  - LOOK OUT (round 931). When something is hunting within TypeWatch of a diver and a type packrat is within TypeReach
//    of them, once a dive each packrat (typeUsed), the type packrats about come running with their lead letters and set
//    them down on the boards in front of the diver, back to front as type is, spelling LOOK OUT and the hunter's name.
//    The hunter is pointed out in a warning, anything hidden is revealed (PitAmbush.Reveal), and the diver, forewarned,
//    is quicker on their feet for a while: OS_PitForewarned, a hediff that wears off. ErrorOnce 81224223.
//  - BLACKED OUT (round 932). A diver who comes within InkReach of an ink skunk, once a dive each skunk (inkUsed), has
//    it spray them with a cloud of printer's ink, and comes out of it black from head to foot (inkUntil, InkTicks):
//    in the black water of the printing works anything hunting sees them only InkSight as far (PitPrinter.Inked, in
//    PitHunt's seen). It does not come off the hands for days: OS_PitThought_Inked (-1).
//  - THE PRESSES RUNNING (round 933). At night the press gibbons hang over the presses and clank, bringing their long
//    arms down together like platens coming down, and whoop, and the noise of it fills the works as if the night run had started: a diver
//    within ClankCover of a press gibbon is lost in it, and anything hunting finds them only ClankSight as far
//    (PitPrinter.Clanked, in PitHunt's seen). Now and then a gibbon clanks where a diver is near enough to hear it.
//  - A PAGE OF SET TYPE (round 934). By day a diver who comes within GalleyReach of a galley Surinam toad, once a dive each
//    toad (galleyUsed), finds the page of set type on its back and tries to read it, back to front and upside down as
//    type is. With Intellectual GalleySkill or better they read it: one of Headlines, one the colony has not printed
//    yet if any, which counts as printed (PitLog.headlinesPrinted), and OS_PitThought_Printed. Without, they get it
//    wrong, and what they make of it is so much funnier than the real thing that they laugh for a minute
//    (GalleyJoy recreation), and the colony is no further on.
//  - IN TOMORROW'S PAPER (round 935). At night a diver who comes within ProofReach of a proof leaf insect, once a dive each
//    leaf insect (proofUsed), sees the page of its wings, and it is a proof of tomorrow's paper, in mirror writing, and in
//    the stop-press column there is a line about them: their name, and HOME SAFE. Having read it in print they believe
//    it, and it is very nearly so: OS_PitProofed, a hediff that halves the harm that comes to them (IncomingDamageFactor
//    0.5) for a while and then wears off.
//  - STRAIGHT LINES (round 936). The guillotine falcon falls straight, like the blade it is named for, and hunts
//    only along straight lines: it can start a hunt only on a diver who is square with it (along a row, a column or a
//    diagonal of the floor, within LineSlack cells), and along those lines it sees StraightSight as far
//    (PitPrinter.OnTheLine, per pair, in PitHunt). A diver who keeps off its lines cannot be hunted by it. The first
//    time one is hunting on the layer in a dive (lineWarned), the divers are told: keep off its lines.
//  - STOP PRESS (round 937). Once a dive (stopPressed), at StopHour, if a diver is on the layer, somebody, nobody,
//    shouts STOP THE PRESSES down the length of the works, and every press stops at once with a crash, and in the
//    silence after it every hunter on the layer stops its hunt (RecoverFromState) and goes to look at the nearest press,
//    to see what the news is (a Goto job). And there is news: a late headline set in the stop-press column, one the
//    colony has not printed yet if any (PitLog.headlinesPrinted). ErrorOnce 81224225.
//  - THE BROADSHEET (round 938). The first time a diver comes within WhaleReach of the broadsheet quetzalcoatlus in a dive
//    (broadsheetRead), it turns slowly over the works, as a newspaper is turned to the next page, and its wings are a
//    whole broadsheet, columns and columns of it, and every diver on the layer reads a headline off it as it goes over:
//    one each, one the colony has not printed yet if any (the quickest way through the sixteen). PrintJoy and
//    OS_PitThought_Printed for each.
//  - THE LAST EDITION (round 939, the printing works finished). When the colony has printed all sixteen headlines
//    (PitLog.headlinesPrinted), the next time a diver is on the layer every press in the works starts at once, by
//    itself, and runs the last edition: the one the water stopped, with every headline in it, THE WATER IS GOING DOWN
//    across the top, and the presses stack the copies on the floor, thousands of them, and stop. Every hunt on the layer
//    ends; every diver there has their recreation filled; every colonist has OS_PitThought_LastEdition (+6 there, +3
//    elsewhere); a letter; and a diver is given a little hand press, OS_PitHomePress (Building_PitHomePress, new art):
//    every morning at Building_PitHomePress.PrintHour it prints the colony's own paper, one sheet, with a headline about
//    somebody at home, and everyone awake in its room reads it (OS_PitThought_MorningPaper, +2; +2 more for the one the
//    headline is about). From then on nothing hunts in the works (PitPrinter.Closed, in PitHunt).
//    PitLog.printworksClosed. ErrorOnce 81224226.
//  - HOLD THE FRONT PAGE (round 1541, Hold). While a diver is down on the layer, somebody, nobody, calls HOLD THE FRONT
//    PAGE, and every press holds with its bar half pulled until they are back on their feet (frontPageHeld): every
//    hunt within HoldReach of them ends, and nothing starts a hunt within HoldReach of them, on them or on whoever comes
//    to carry them (PitPrinter.FrontPage, in PitHunt's seen). When they are up again the presses start, and they have
//    "held the front page for me" (OS_PitThought_FrontPageHeld, +3). Not after the last edition. ErrorOnce 81237481.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitPrinter
    {
        public const string Key = "Printworks", PressDef = "OS_PitFeature_PrintingPress", Floor = "OS_PitPrintworksBoards", WhaleDef = "Fish_Pit_BroadsheetWhale";
        public const float Reach = 1.5f, PrintJoy = 0.15f;
        public const int PressLooks = 3;
        public const string CrabDef = "Fish_Pit_TypeCrab", ForewarnedDef = "OS_PitForewarned";
        public const float TypeReach = 4f, TypeWatch = 14f;
        public const string JellyDef = "Fish_Pit_InkJelly";
        public const float InkReach = 2f, InkSight = 0.4f;
        public const int InkTicks = 5000;
        public const string SquidDef = "Fish_Pit_PressSquid";
        public const float ClankCover = 6f, ClankSight = 0.6f;
        public const string SnailDef = "Fish_Pit_GalleySnail";
        public const float GalleyReach = 1.5f, GalleyJoy = 0.1f;
        public const int GalleySkill = 4;
        public const string CuttleDef = "Fish_Pit_ProofCuttle", ProofedDef = "OS_PitProofed";
        public const float ProofReach = 3f;
        public const string SharkDef = "Fish_Pit_GuillotineShark";
        public const float StraightSight = 1.4f;
        public const int LineSlack = 1;
        public const int StopHour = 23;
        public const float WhaleReach = 6f;
        public const string HomeDef = "OS_PitHomePress";

        // What a diver makes of a headline read back to front, when they make the wrong thing of it.
        static readonly string[] Misreads =
        {
            "FINE WEASELS EXPECTED", "LOST DOG FINDS TOWN", "MAYOR APOLOGISES TO MARROW", "PIANO HOME WITH A PARROT",
            "WEDDING ON THE PARROT", "CUP WINS TOWN", "SCHOOL ROOF FORGIVEN", "RECORD CATCH WALKS UP HIGH STREET"
        };

        // "HEADLINE|what it said underneath": sixteen headlines set in type for the edition the water stopped.
        public static readonly string[] Headlines =
        {
            "FINE WEATHER EXPECTED|for the regatta on Saturday, and the whole of the week after",
            "LOST DOG FOUND|safe and well under the bandstand, and very pleased with himself",
            "TOWN WINS CUP|by a goal in the last minute from the baker's boy, who has been carried round the square twice",
            "ALL SAFE|after the ferry's engine failed in the bay: every passenger towed home by the lifeboat in time for tea",
            "BABY AT THE LIGHTHOUSE|a girl, eight pounds, to be named after the boat",
            "PRIZE MARROW|the largest in the county's history, grown on an allotment behind the gasworks",
            "SCHOOL ROOF MENDED|and the children back in their classrooms on Monday, to their great disappointment",
            "WEDDING ON THE PIER|in the pouring rain, and nobody minded in the least",
            "THE MAYOR APOLOGISES|and, our reporter is able to confirm, means it",
            "LETTER DELIVERED|forty years late, to the right house, and opened by the right person",
            "RECORD CATCH|landed at dawn and shared out along the harbour wall, a fish for every door",
            "CHURCH PIANO TUNED|for the first time in living memory",
            "MISSING SAILOR HOME|walked up the high street in his sea boots with a parrot, and asked what was for dinner",
            "LIBRARY FINES FORGIVEN|for one week only: the books came back by the cartload",
            "STREET PARTY TONIGHT|everyone welcome, bring a chair",
            "THE WATER IS GOING DOWN|which was set in type on the last night, and locked in the forme, and never printed"
        };

        public static string Headline(int i) { string s = Headlines[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Under(int i) { string s = Headlines[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.printworksClosed && fin.headlinesPrinted.Count >= Headlines.Length) { LastEdition(map, fin); return; }
            LookOut(map, mem);
            if (!mem.lineWarned) LineWarn(map, mem);
            if (!mem.broadsheetRead) Broadsheet(map, mem);
            if (!mem.stopPressed && GenLocalDate.HourOfDay(map) == StopHour) StopPress(map, mem);
            Ink(map, mem);
            if (PitBiomes.NightNow() && Rand.Chance(0.05f)) Clank(map);
            if (!PitBiomes.NightNow()) Galley(map, mem);
            else Proof(map, mem);
            if (fin == null || !fin.printworksClosed)
            {
                try { Hold(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPrinter.Hold: " + e, 81237481); } catch { } }
            }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(PressDef);
            if (def == null) return;
            List<Thing> presses = map.listerThings.ThingsOfDef(def);
            if (presses.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.pressedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(presses, p.Position, Reach);
                if (t == null) { mem.pressNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.pressNear.TryGetValue(p.thingIDNumber, out n);
                mem.pressNear[p.thingIDNumber] = ++n;
                if (n < PressLooks) { MoteMaker.ThrowText(t.DrawPos, map, n == 1 ? "*clank*" : "*inking*", 3f); continue; }
                mem.pressNear.Remove(p.thingIDNumber);
                mem.pressedBy.Add(p.thingIDNumber);
                Print(p, t, map);
            }
        }

        // ---------------------------------------------------------------- the last edition (round 939)
        static void LastEdition(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.printworksClosed = true;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPrinter.LastEdition: " + e, 81224226); } catch { } }
            }
            foreach (Pawn p in there) if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastEdition", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            var names = new List<string>();
            foreach (Pawn p in there) names.Add(p.LabelShort);
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*the last edition*", 6f);
            Find.LetterStack.ReceiveLetter("The last edition", col + " has printed every headline that was set in type in the drowned printing works now, all sixteen of them, from FINE WEATHER EXPECTED to the one that was locked in the forme on the last night.\n\nAnd when " + string.Join(", ", names.ToArray()) + " came down, every press in the works started at once, by itself, with a noise like a train, and ran the last edition: the one the water stopped, with every one of those headlines in it, and across the top, in the biggest type in the cases, THE WATER IS GOING DOWN.\n\nThe presses ran until there were copies stacked all over the floor, thousands of them, as if for a whole town, and then they stopped, one by one. The type packrats put their letters back in the cases. The ink skunks lowered their tails. The guillotine falcon came down onto a straight line of the floor, folded its wings, and did not hunt anyone. And on the imposing stone there was a little hand press, no bigger than a sewing machine, with a sheet of paper in it, which somebody, nobody, put into " + by.LabelShort + "'s hands.\n\nAt home, every morning, it prints the paper.\n\nThe works are closed. Nothing in them will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.printworksClosed;
        }

        // ---------------------------------------------------------------- a headline printed (round 930)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Headlines.Length; i++) if (log == null || !log.headlinesPrinted.Contains(Headline(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Headlines.Length);
        }

        static void Print(Pawn p, Thing press, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.headlinesPrinted.Contains(Headline(i));
            if (isNew) log.headlinesPrinted.Add(Headline(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += PrintJoy;
            PitThoughts.Give(p, "OS_PitThought_Printed");
            MoteMaker.ThrowText(press.DrawPos, map, "*" + Headline(i) + "*", 5f);
            Messages.Message(p.LabelShort + " stood at an iron press in the drowned printing works and found a headline still locked in the forme, set in type on the night the water came and never printed. " + p.LabelShort + " inked it and laid a sheet of soaked paper over it and pulled the bar, and the press printed it, at last: " + Headline(i) + ", " + Under(i) + "." + (isNew ? " (" + log.headlinesPrinted.Count + " of " + Headlines.Length + " headlines.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- look out (round 931)
        static bool Hunting(Pawn f)
        {
            return f != null && !f.Dead && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        static void LookOut(Map map, PitMapMemory mem)
        {
            List<Pawn> crabs = PitLido.Alive(map, CrabDef);
            if (crabs.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn c in crabs)
            {
                if (mem.typeUsed.Contains(c.thingIDNumber)) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(c.Position, TypeReach)) { d = p; break; }
                if (d == null) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                Pawn f = null;
                for (int i = 0; i < hunters.Count; i++) if (hunters[i].Position.InHorDistOf(d.Position, TypeWatch)) { f = hunters[i]; break; }
                if (f == null) continue;
                mem.typeUsed.Add(c.thingIDNumber);
                try
                {
                    PitAmbush.Reveal(f);
                    HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(ForewarnedDef);
                    if (hd != null && d.health != null && !d.health.hediffSet.HasHediff(hd)) d.health.AddHediff(hd);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPrinter.LookOut: " + e, 81224223); } catch { } }
                string name = f.LabelShort.ToUpperInvariant();
                MoteMaker.ThrowText(c.DrawPos, map, "*LOOK OUT: " + name + "*", 6f);
                Messages.Message("The type packrats in the drowned printing works came running up to " + d.LabelShort + " with their lead letters and set them down on the boards in a line, back to front as type is, and " + d.LabelShort + " read it the right way round: LOOK OUT, " + name + ". It was there, coming. " + d.LabelShort + " is forewarned, and quicker on their feet for a while.", new LookTargets(f), MessageTypeDefOf.ThreatSmall, false);
            }
        }

        // ---------------------------------------------------------------- blacked out (round 932)
        static void Ink(Map map, PitMapMemory mem)
        {
            List<Pawn> jellies = PitLido.Alive(map, JellyDef);
            if (jellies.Count == 0) return;
            foreach (Pawn j in jellies)
            {
                if (mem.inkUsed.Contains(j.thingIDNumber)) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(j.Position, InkReach)) { d = p; break; }
                if (d == null) continue;
                mem.inkUsed.Add(j.thingIDNumber);
                mem.inkUntil[d.thingIDNumber] = Find.TickManager.TicksGame + InkTicks;
                PitThoughts.Give(d, "OS_PitThought_Inked");
                FleckMaker.ThrowDustPuff(d.Position, map, 2f);
                MoteMaker.ThrowText(d.DrawPos, map, "*splotch*", 4f);
                Messages.Message("An ink skunk in the drowned printing works turned, lifted its tail and sprayed " + d.LabelShort + " in a cloud of printer's ink, and " + d.LabelShort + " came out of it black from head to foot. In the black water down here, anything hunting will have a hard time seeing them for a while. It will not come off their hands for days.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // True while a diver is still black with ink on the printing works layer.
        public static bool Inked(Pawn d, Map map)
        {
            if (d == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            return mem != null && mem.inkUntil.TryGetValue(d.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        // ---------------------------------------------------------------- the presses running (round 933)
        static void Clank(Map map)
        {
            foreach (Pawn s in PitLido.Alive(map, SquidDef))
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (p.Position.InHorDistOf(s.Position, ClankCover)) { MoteMaker.ThrowText(s.DrawPos, map, "*clank*", 3f); return; }
        }

        // True at night while a diver is within ClankCover of a press gibbon on the printing works layer.
        public static bool Clanked(Pawn d, Map map)
        {
            if (d == null || map == null || !PitBiomes.NightNow()) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            foreach (Pawn s in PitLido.Alive(map, SquidDef)) if (s.Position.InHorDistOf(d.Position, ClankCover)) return true;
            return false;
        }

        // ---------------------------------------------------------------- a page of set type (round 934)
        static void Galley(Map map, PitMapMemory mem)
        {
            List<Pawn> snails = PitLido.Alive(map, SnailDef);
            if (snails.Count == 0) return;
            foreach (Pawn s in snails)
            {
                if (mem.galleyUsed.Contains(s.thingIDNumber)) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(s.Position, GalleyReach)) { d = p; break; }
                if (d == null) continue;
                mem.galleyUsed.Add(s.thingIDNumber);
                int skill = 0;
                if (d.skills != null) { SkillRecord r = d.skills.GetSkill(SkillDefOf.Intellectual); if (r != null && !r.TotallyDisabled) skill = r.Level; }
                if (skill >= GalleySkill)
                {
                    int i = Pick();
                    PitLog log = PitLog.Get;
                    bool isNew = log != null && !log.headlinesPrinted.Contains(Headline(i));
                    if (isNew) log.headlinesPrinted.Add(Headline(i));
                    PitThoughts.Give(d, "OS_PitThought_Printed");
                    MoteMaker.ThrowText(s.DrawPos, map, "*" + Headline(i) + "*", 5f);
                    Messages.Message(d.LabelShort + " found a galley Surinam toad in the drowned printing works with a page of set type set in the rows of its back, and read it, back to front and upside down as type is, with a finger along the lines: " + Headline(i) + ", " + Under(i) + "." + (isNew ? " (" + log.headlinesPrinted.Count + " of " + Headlines.Length + " headlines.)" : ""), new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
                }
                else
                {
                    string m = Misreads[Rand.Range(0, Misreads.Length)];
                    if (d.needs != null && d.needs.joy != null) d.needs.joy.CurLevel += GalleyJoy;
                    MoteMaker.ThrowText(s.DrawPos, map, "*" + m + "?*", 5f);
                    Messages.Message(d.LabelShort + " found a galley Surinam toad in the drowned printing works with a page of set type set in the rows of its back, and tried to read it, back to front and upside down as type is, and made it out to say " + m + ", and laughed for a minute. That is not what it says. (Reading set type takes Intellectual " + GalleySkill + ".)", new LookTargets(d), MessageTypeDefOf.NeutralEvent, false);
                }
            }
        }

        // ---------------------------------------------------------------- in tomorrow's paper (round 935)
        static void Proof(Map map, PitMapMemory mem)
        {
            List<Pawn> cuttles = PitLido.Alive(map, CuttleDef);
            if (cuttles.Count == 0) return;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(ProofedDef);
            if (hd == null) return;
            foreach (Pawn c in cuttles)
            {
                if (mem.proofUsed.Contains(c.thingIDNumber)) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(c.Position, ProofReach) && p.health != null && !p.health.hediffSet.HasHediff(hd)) { d = p; break; }
                if (d == null) continue;
                mem.proofUsed.Add(c.thingIDNumber);
                try { d.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPrinter.Proof: " + e, 81224224); } catch { } }
                string line = d.LabelShort.ToUpperInvariant() + " HOME SAFE";
                MoteMaker.ThrowText(c.DrawPos, map, "*" + line + "*", 5f);
                Messages.Message("A proof leaf insect settled in front of " + d.LabelShort + " in the drowned printing works, and when they held it up to the light the page of its wings was a proof of tomorrow's paper, in mirror writing, and in the stop-press column at the bottom there was one line: " + line + ". " + d.LabelShort + " has read it in print, and believes it, and it is very nearly so: for a while, whatever comes for them will do them only half the harm.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- straight lines (round 936)
        static void LineWarn(Map map, PitMapMemory mem)
        {
            foreach (Pawn s in PitLido.Alive(map, SharkDef))
            {
                if (!Hunting(s)) continue;
                mem.lineWarned = true;
                Messages.Message("The guillotine falcon is hunting in the drowned printing works, and it falls dead straight, like the blade it is named for: it only stoops on what is square with it, along a row or a column or a diagonal of the floor, and along those it sees a long way. Keep off its lines.", new LookTargets(s), MessageTypeDefOf.ThreatSmall, false);
                return;
            }
        }

        // For the guillotine falcon on the printing works layer: 0 if the diver is off its lines (it cannot hunt them),
        // StraightSight if they are on one; 1 for anything else.
        public static float OnTheLine(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null || PitHunt.FishName(f) != SharkDef) return 1f;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return 1f;
            int dx = Math.Abs(d.Position.x - f.Position.x), dz = Math.Abs(d.Position.z - f.Position.z);
            bool square = dx <= LineSlack || dz <= LineSlack || Math.Abs(dx - dz) <= LineSlack;
            return square ? StraightSight : 0f;
        }

        // ---------------------------------------------------------------- the broadsheet (round 938)
        static void Broadsheet(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.broadsheetRead = true;
                PitLog log = PitLog.Get;
                var read = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.headlinesPrinted.Contains(Headline(i));
                    if (isNew) log.headlinesPrinted.Add(Headline(i));
                    read.Add(p.LabelShort + " read " + Headline(i) + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += PrintJoy;
                    PitThoughts.Give(p, "OS_PitThought_Printed");
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*the broadsheet*", 6f);
                Messages.Message("The broadsheet quetzalcoatlus turned slowly over the drowned printing works, as a newspaper is turned to the next page, and its wings were a whole broadsheet, columns and columns of it, and everyone down there read a headline off it as it went over. " + string.Join("; ", read.ToArray()) + "." + (log != null ? " (" + log.headlinesPrinted.Count + " of " + Headlines.Length + " headlines.)" : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- hold the front page (round 1541)
        public const float HoldReach = 10f;
        public const string HeldDef = "OS_PitThought_FrontPageHeld";

        static void Hold(Map map, PitMapMemory mem)
        {
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = mem.frontPageHeld.Count - 1; i >= 0; i--)
            {
                Pawn back = null;
                for (int j = 0; j < ours.Count; j++) if (ours[j].thingIDNumber == mem.frontPageHeld[i]) { back = ours[j]; break; }
                if (back != null && back.Downed) continue;
                mem.frontPageHeld.RemoveAt(i);
                if (back == null) continue;
                PitThoughts.Give(back, HeldDef);
                MoteMaker.ThrowText(back.DrawPos, map, "*clank... clank... clank*", 4f);
                Messages.Message(back.LabelShort + " is back on their feet in the drowned printing works, and the presses start again, one after another down the long room, clank, clank, as if somebody had said all right, run it.", new LookTargets(back), MessageTypeDefOf.NeutralEvent, false);
            }
            List<Pawn> hunters = null;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn d = ours[i];
                if (!d.Downed) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                }
                int stopped = 0;
                foreach (Pawn a in hunters)
                {
                    if (!a.InMentalState || !a.Position.InHorDistOf(d.Position, HoldReach)) continue;
                    a.MentalState.RecoverFromState();
                    stopped++;
                }
                if (mem.frontPageHeld.Contains(d.thingIDNumber)) continue;
                mem.frontPageHeld.Add(d.thingIDNumber);
                MoteMaker.ThrowText(d.DrawPos, map, "*HOLD THE FRONT PAGE*", 6f);
                Messages.Message(d.LabelShort + " is down in the drowned printing works, and somebody, nobody, called HOLD THE FRONT PAGE down the length of it, and every press held with its bar half pulled, the way they used to for news that was still coming in. Until " + d.LabelShort + " is back on their feet, nothing will hunt anyone near them." + (stopped > 0 ? " " + (stopped == 1 ? "The one thing that was hunting near them stopped where it was." : "The " + stopped + " things that were hunting near them stopped where they were.") : ""), new LookTargets(d), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // For PitHunt: 0 while a diver is down on the printing works layer for a hunter within HoldReach of them, or for
        // a diver within HoldReach of them (whoever has come to carry them), or for the downed diver themself; else 1.
        public static float FrontPage(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null) return 1f;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return 1f;
            PitLog log = PitLog.Get;
            if (log != null && log.printworksClosed) return 1f;
            if (d.Downed) return 0f;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn h = ours[i];
                if (!h.Downed) continue;
                if (h.Position.InHorDistOf(d.Position, HoldReach) || h.Position.InHorDistOf(f.Position, HoldReach)) return 0f;
            }
            return 1f;
        }

        // ---------------------------------------------------------------- stop press (round 937)
        static void StopPress(Map map, PitMapMemory mem)
        {
            Pawn by = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) { by = p; break; }
            if (by == null) return;
            mem.stopPressed = true;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(PressDef);
            List<Thing> presses = def != null ? map.listerThings.ThingsOfDef(def) : new List<Thing>();
            int stopped = 0;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                if (!Hunting(a)) continue;
                try
                {
                    a.MentalState.RecoverFromState();
                    stopped++;
                    Thing best = null;
                    float bd = float.MaxValue;
                    foreach (Thing t in presses) { float dd = t.Position.DistanceToSquared(a.Position); if (dd < bd) { bd = dd; best = t; } }
                    IntVec3 go;
                    if (best != null && a.jobs != null && CellFinder.TryFindRandomCellNear(best.Position, map, 3, c => c.Standable(map), out go))
                        a.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, go), JobCondition.InterruptForced);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPrinter.StopPress: " + e, 81224225); } catch { } }
            }
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.headlinesPrinted.Contains(Headline(i));
            if (isNew) log.headlinesPrinted.Add(Headline(i));
            MoteMaker.ThrowText(by.DrawPos, map, "*STOP PRESS*", 6f);
            Messages.Message("Late at night, somebody, nobody, shouted STOP THE PRESSES down the length of the drowned printing works, and every press stopped at once with a crash" + (stopped > 0 ? ", and in the silence after it " + (stopped == 1 ? "the one thing that was hunting stopped too, and went" : "the " + stopped + " things that were hunting stopped too, and went") + " to look at the nearest press to see what the news was" : "") + ". There was news, set late in the stop-press column: " + Headline(i) + ", " + Under(i) + "." + (isNew ? " (" + log.headlinesPrinted.Count + " of " + Headlines.Length + " headlines.)" : ""), new LookTargets(by), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // A little hand press from the drowned printing works, at home (round 939): every morning at PrintHour it prints the
    // colony's own paper, one sheet, with a headline about somebody at home, and everyone awake in its room reads it.
    public class Building_PitHomePress : Building
    {
        public const int PrintHour = 8;
        int lastDay = -1, editions;

        static readonly string[] Stories =
        {
            "{0} SEEN SMILING", "{0} HAILED AS HERO", "{0}'S COOKING: A TRIUMPH", "{0} SLEEPS IN; WORLD CARRIES ON",
            "WEATHER FINE, SAYS {0}", "{0} FINDS ODD SOCK", "{0} TELLS JOKE: SOME LAUGH", "{0} HOME SAFE",
            "{0} WINS ARGUMENT AT LAST", "LOCAL HERO {0} DENIES IT"
        };

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomePressDay", -1);
            Scribe_Values.Look(ref editions, "osHomePressEditions", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != PrintHour) return;
                lastDay = day;
                List<Pawn> home = Map.mapPawns.FreeColonistsSpawned;
                if (home.Count == 0) return;
                editions++;
                Pawn about = home[Rand.Range(0, home.Count)];
                string headline = string.Format(Stories[Rand.Range(0, Stories.Length)], about.LabelShort.ToUpperInvariant());
                MoteMaker.ThrowText(DrawPos, Map, "*" + headline + "*", 5f);
                PitThoughts.Give(about, "OS_PitThought_InThePaper");
                Room room = this.GetRoom();
                var there = new List<string>();
                if (room != null && !room.PsychologicallyOutdoors)
                    foreach (Pawn p in home)
                    {
                        if (!p.Awake() || p.GetRoom() != room) continue;
                        PitThoughts.Give(p, "OS_PitThought_MorningPaper");
                        there.Add(p.LabelShort);
                    }
                string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
                Messages.Message("The little hand press from the drowned printing works printed the morning paper, as it does: one sheet of " + col + "'s own news, and the headline was " + headline + "." + (there.Count > 0 ? " " + string.Join(", ", there.ToArray()) + " read it over breakfast." : ""), new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the little hand press: " + e, 81237009); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string mine = "Prints the morning paper every day at eight.\nEditions printed: " + editions;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
