// THE DROWNED PIGEON LOFT (round 1110), a stratum below the unbottom. A racing pigeon loft on a back-yard roof sunk
// whole: the painted shed on its legs with the felt roof, the nest boxes, the corn bin and the grit pans, the basket
// for the train, the race book on its nail, the racing clock in its wooden case on the shelf, a floor of scraped loft
// boards (OS_PitLoftBoards), and at the loft (OS_PitFeature_Dovecote) sixteen racing pigeons that were sent off to a
// race and never came home, each with its ring number and its fancier's name in the race book, and the clock still
// set for them. By day grit hawfinches, down eiders and ring-tailed lemurs; at night cooing loons, basket pikas, and the
// peregrine pine marten, which hunts. Very rarely the homing dodo.
// Redesign 48 (9 Dec): these were a crab, a jelly, a snail, an eel, a cuttle, a shark and a whale. The defNames stay.
//  - CLOCKED IN (round 1110). A diver who stands at the loft (within Reach) ClockLooks looks, once a dive each
//    (birdClockedBy), finds one of Birds in the race book, one the colony has not clocked in yet if any
//    (PitLog.birdsHome), and the bird is on the landing board at last, come home: they take the rubber off its leg and
//    put it in the racing clock and turn the key, and the clock strikes the time, late as it is. ClockJoy recreation
//    and OS_PitThought_ClockedIn (+3). The first bird the colony ever clocks in, every bird in the loft coos at once, as
//    if the whole loft had come home. ErrorOnce 81224368 (the tick hook in PitHunt).
//  - Quick at the corn (round 1111). By day a diver who comes within GritReach of a grit hawfinch, once a dive each
//    (grittedBy), watches it sort the grit pan with its great beak, quick and neat, a piece at a time, the way the birds peck at the corn
//    and never miss a grain, and goes away with the knack of it: OS_PitPecking for a good while (EatingSpeed +0.3, in
//    the hediff), so their meals are done quicker and they are back to work. ErrorOnce 81224369.
//  - Soft as down (round 1112). By day a diver who comes within DownReach of a down eider, once a dive each
//    (featheredBy), is brushed all over by its down, soft and warm as the breast of a bird in its nest box, and the ache goes
//    out of them; and for a good while they sleep the way the birds do in the loft at night, heads under their wings:
//    OS_PitSoftAsDown (RestRateMultiplier +0.2, in the hediff). ErrorOnce 81224370.
//  - A fancier's hands (round 1113). By day a diver who comes within RingReach of a ring-tailed lemur, once a dive each
//    (ringedBy), finds it on the landing board and picks it up the way a fancier picks up a bird to ring it, both hands
//    round it, gentle and sure, its weight just so, and their hands remember: OS_PitFanciersHands for a good while
//    (TameAnimalChance +0.15 and TrainAnimalChance +0.15, in the hediff), and animals take to them. ErrorOnce 81224371.
//  - Called home (round 1114). At night a diver who comes within CooReach of a cooing loon, once a dive each (cooedBy),
//    hears its call, low and soft and long, the call the birds make in the loft at dusk to bring the stragglers in, and it calls
//    them home too: they think of home and the people in it. CooJoy recreation and OS_PitThought_CalledHome (+3, two
//    days). And everyone else on the layer within CooCarry of them hears it too, faintly, and has the thought as well.
//    (No stat: the stragglers' call is for the heart.) ErrorOnce 81224372.
//  - Packed for the train (round 1115). At night a diver who comes within BasketReach of a basket pika, once a dive each
//    (packedBy), gets their pack taken in hand: it darts in and out of it, eep, eep, shifting everything, and when it has
//    gone the pack sits as neat as a pigeon basket packed for the train, everything in its place. For a good while they
//    carry more (OS_PitPackedBasket, CarryingCapacity x1.3, in the hediff). ErrorOnce 81237093.
//  - Word home (round 1540, WordHome). The first time in a dive that a basket pika packs a diver's pack (wordSentHome),
//    it takes a page torn from the race book with it too, with a line on it in the diver's hand, and goes up into the
//    dark the way the birds went home; and at the colony, a little later, the note is found folded on a windowsill.
//    Everyone at home gets "word from the loft" (OS_PitThought_WordFromTheLoft stage 0, +3, a day) and the diver who
//    wrote it "sent word home" (stage 1, +2). Only if somebody is at home to read it. ErrorOnce 81237480.
//  - The stoop (round 1116). At night the peregrine pine marten hunts the way a peregrine does, from above: a hunting
//    one within StoopRange of a diver out in the open (no roof, nothing built within a step) may stoop, StoopOdds a
//    look, and is on them in a moment (moved beside them, "*STOOP!*"). A diver in cover (under a roof, or against
//    the loft, a wall, anything standing) it cannot get at: one within BalkRange circles and sheers off (stunned
//    BalkTicks). A message for each, the first time a dive (stoopTold, stoopCoverTold). ErrorOnce 81237094.
//  - The fancier's hour (round 1117, Rattle). By day at FancierHour or the hour after, a diver at the loft (within
//    Reach) rattles the corn tin, once a dive (cornRattled), the way the fancier did at the end of the day to call the
//    birds down: every day creature of the loft on the layer, and the homing dodo if it is there, comes in to the loft
//    (a Goto beside it), and everyone within HourCarry of the loft gets "the fancier's hour" (+3) and HourJoy.
//    ErrorOnce 81237095.
//  - The homing dodo (round 1118, Homing). While the rare visitor is on the layer, the first diver to come within
//    DodoReach of it, once a dive (dodoHomed), finds it has brought stragglers in under its wings: DodoBrings birds from
//    the race book that the colony has not clocked in (PitLog.birdsHome), and the diver clocks them all in at once
//    ("clocked one in", joy). A letter. ErrorOnce 81237096.
//  - THE LAST BIRD (round 1119, Finale), the end of the loft. Once ever (PitLog.loftDone), when every bird in the race
//    book is home, the last one clocked in: everyone in the colony gets "every bird home" (+5, three days), a letter,
//    and the racing clock is left on the landing board for whoever clocked the last one in (OS_PitRacingClock): at
//    home, every evening at ClockHour, it strikes once, and everyone awake within ClockEar of it is glad of it
//    ("the racing clock struck", +2; CompPitRacingClock). ErrorOnce 81237097-98.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    // the racing clock from the drowned pigeon loft: it strikes for home time every evening (round 1416)
    public class CompPitRacingClock : ThingComp
    {
        public const int ClockHour = 18;
        public const float ClockEar = 9f;
        int lastDay = -1;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref lastDay, "osRacingClockDay", -1);
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            try
            {
                Thing t = parent;
                if (!t.Spawned || !t.Map.IsPlayerHome || GenLocalDate.HourOfDay(t.Map) != ClockHour) return;
                int day = GenLocalDate.DayOfYear(t.Map) + 60 * GenLocalDate.Year(t.Map);
                if (day == lastDay) return;
                lastDay = day;
                MoteMaker.ThrowText(t.DrawPos, t.Map, "*clunk*", 3f);
                foreach (Pawn p in t.Map.mapPawns.FreeColonistsSpawned)
                    if (p.Awake() && !p.Downed && p.Position.InHorDistOf(t.Position, ClockEar)) PitThoughts.Give(p, "OS_PitThought_RacingClock");
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the racing clock: " + e, 81237098); }
        }
    }

    public class CompProperties_PitRacingClock : CompProperties { public CompProperties_PitRacingClock() { compClass = typeof(CompPitRacingClock); } }

    public static class PitLoft
    {
        public const string Key = "Loft", LoftDef = "OS_PitFeature_Dovecote", Floor = "OS_PitLoftBoards", WhaleDef = "Fish_Pit_HomingWhale";
        public const float Reach = 2.5f, ClockJoy = 0.15f;
        public const int ClockLooks = 2;
        public const string GritDef = "Fish_Pit_GritCrab", PeckDef = "OS_PitPecking";
        public const float GritReach = 1.9f;
        public const string DownDef = "Fish_Pit_DownJelly", SoftDef = "OS_PitSoftAsDown";
        public const float DownReach = 1.9f;
        public const string RingSnailDef = "Fish_Pit_RingSnail", HandsDef = "OS_PitFanciersHands";
        public const float RingReach = 1.9f;
        public const string CooDef = "Fish_Pit_CooingEel";
        public const float CooReach = 2.5f, CooCarry = 8f, CooJoy = 0.1f;
        public const string BasketDef = "Fish_Pit_BasketCuttle", PackedDef = "OS_PitPackedBasket";
        public const float BasketReach = 2.5f;
        public const string PeregrineDef = "Fish_Pit_PeregrineShark";
        public const float StoopRange = 12f, StoopOdds = 0.25f, BalkRange = 6f;
        public const int BalkTicks = 500;
        public const int FancierHour = 16;
        public const float DodoReach = 3f;
        public const int DodoBrings = 2;
        public const float HourCarry = 10f, HourJoy = 0.1f;

        // "whose|what": the bird as the race book has it, and what became of it
        public static readonly string[] Birds = {
            "Old Blue, a blue bar cock|sent to a race from five hundred miles off, and the clock kept waiting for him all night",
            "Bella, a red chequer hen|her first race, and the fancier's daughter had named her",
            "Lucky Jim, a dark chequer cock|who had come home from every race but the last",
            "the Duchess, a mealy hen|bred from a famous line, and bought for more than the loft was worth",
            "Smoky, a grizzle cock|who would always sit on the chimney pot first, before he came in to be clocked",
            "Pearl, a white hen|sent with a message tied to her leg, a proposal of marriage",
            "Captain, a blue chequer cock|the old fancier's favourite, the year before the old fancier died",
            "Little Nell, a silver hen|the smallest bird in the basket, and the one everyone bet on",
            "Thunder, a black cock|who flew home through a storm once, and was sent again",
            "Rosie, a red hen|whose squabs were left in the nest box, waiting",
            "the Professor, a pied cock|who could find his way home from anywhere, they said",
            "Dolly, a blue hen|lent to a neighbour's loft for the race, and never given back",
            "Ace, a chequer cock|entered in the big race with all the street's money on him",
            "Gracie, a mealy hen|sent off on the morning of a wedding, to bring the news home",
            "Boy, a blue bar squeaker|his first time out of the loft, only six weeks old",
            "the night the water came|the clock set and the trap open and the light left on, for a bird that was still out over the sea"
        };

        public static string Whose(int i) { string s = Birds[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string ForWhat(int i) { string s = Birds[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            if (!PitBiomes.NightNow())
            {
                try { Grit(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitLoft.Grit: " + e, 81224369); } catch { } }
                try { Down(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitLoft.Down: " + e, 81224370); } catch { } }
                try { Ring(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitLoft.Ring: " + e, 81224371); } catch { } }
                try { Homing(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitLoft.Homing: " + e, 81237096); } catch { } }
                try { Rattle(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitLoft.Rattle: " + e, 81237095); } catch { } }
            }
            else
            {
                try { Coo(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitLoft.Coo: " + e, 81224372); } catch { } }
                try { Stoop(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitLoft.Stoop: " + e, 81237094); } catch { } }
                try { Basket(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitLoft.Basket: " + e, 81237093); } catch { } }
            }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LoftDef);
            if (def == null) return;
            List<Thing> lofts = map.listerThings.ThingsOfDef(def);
            if (lofts.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.birdClockedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(lofts, p.Position, Reach);
                if (t == null) { mem.loftNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.loftNear.TryGetValue(p.thingIDNumber, out n);
                mem.loftNear[p.thingIDNumber] = ++n;
                if (n < ClockLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a name in the race book*", 3f); continue; }
                mem.loftNear.Remove(p.thingIDNumber);
                mem.birdClockedBy.Add(p.thingIDNumber);
                ClockIn(p, t, map);
            }
        }

        // ---------------------------------------------------------------- quick at the corn (round 1111)
        static void Grit(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(PeckDef);
            if (hd == null) return;
            List<Pawn> crabs = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.grittedBy.Contains(p.thingIDNumber)) continue;
                if (crabs == null) { crabs = PitLido.Alive(map, GritDef); if (crabs.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, GritReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                mem.grittedBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(c.DrawPos, map, "*peck, peck, peck*", 4f);
                Messages.Message(p.LabelShort + " crouched by a grit hawfinch at the grit pans of the drowned pigeon loft and watched it sort the grit with its great beak, quick and neat, a piece at a time, the way the birds peck at the corn and never miss a grain. " + p.LabelShort + " has the knack of it now, and for a good while their meals will be done quicker: quick at the corn.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- soft as down (round 1112)
        static void Down(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(SoftDef);
            if (hd == null) return;
            List<Pawn> jellies = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.featheredBy.Contains(p.thingIDNumber)) continue;
                if (jellies == null) { jellies = PitLido.Alive(map, DownDef); if (jellies.Count == 0) return; }
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(p.Position, DownReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                mem.featheredBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(j.DrawPos, map, "*soft as down*", 4f);
                Messages.Message("A down eider settled against " + p.LabelShort + " by the nest boxes of the drowned pigeon loft and brushed them all over with its down, soft and warm as the breast of a bird sitting its eggs, and the ache went out of their shoulders. For a good while " + p.LabelShort + " will sleep the way the birds do in the loft at night, heads under their wings, and wake rested sooner.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- a fancier's hands (round 1113)
        static void Ring(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(HandsDef);
            if (hd == null) return;
            List<Pawn> snails = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.ringedBy.Contains(p.thingIDNumber)) continue;
                if (snails == null) { snails = PitLido.Alive(map, RingSnailDef); if (snails.Count == 0) return; }
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, RingReach)) { s = snails[i]; break; }
                if (s == null) continue;
                mem.ringedBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(s.DrawPos, map, "*gently, gently*", 4f);
                Messages.Message(p.LabelShort + " found a ring-tailed lemur sunning itself on the landing board of the drowned pigeon loft and picked it up the way a fancier picks up a bird to ring it, both hands round it, gentle and sure, its weight just so, and turned its ringed tail to the light as if to read a number on it, and set it down again. Their hands remember it, and for a good while animals will take to " + p.LabelShort + ": a fancier's hands.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- called home (round 1114)
        static void Coo(Map map, PitMapMemory mem)
        {
            List<Pawn> eels = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.cooedBy.Contains(p.thingIDNumber)) continue;
                if (eels == null) { eels = PitLido.Alive(map, CooDef); if (eels.Count == 0) return; }
                Pawn e = null;
                for (int i = 0; i < eels.Count; i++) if (eels[i].Position.InHorDistOf(p.Position, CooReach)) { e = eels[i]; break; }
                if (e == null) continue;
                mem.cooedBy.Add(p.thingIDNumber);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += CooJoy;
                PitThoughts.Give(p, "OS_PitThought_CalledHome");
                var others = new List<string>();
                foreach (Pawn o in map.mapPawns.FreeColonistsSpawned)
                {
                    if (o == p || o.Downed || !o.Awake() || !o.Position.InHorDistOf(p.Position, CooCarry)) continue;
                    PitThoughts.Give(o, "OS_PitThought_CalledHome");
                    others.Add(o.LabelShort);
                }
                MoteMaker.ThrowText(e.DrawPos, map, "*ooo-ooo-ooOOO*", 5f);
                Messages.Message(p.LabelShort + " heard a cooing loon call in the dark of the drowned pigeon loft, low and soft and long, rising and falling, the call the birds make in the loft at dusk to bring the stragglers in, and it called " + p.LabelShort + " home too: they stood still and thought of home, and the people in it." + (others.Count > 0 ? " " + others.ToCommaList(true) + " heard it too, faintly, and thought the same." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- packed for the train (round 1115)
        static void Basket(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(PackedDef);
            if (hd == null) return;
            List<Pawn> pikas = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.packedBy.Contains(p.thingIDNumber)) continue;
                if (pikas == null) { pikas = PitLido.Alive(map, BasketDef); if (pikas.Count == 0) return; }
                Pawn k = null;
                for (int i = 0; i < pikas.Count; i++) if (pikas[i].Position.InHorDistOf(p.Position, BasketReach)) { k = pikas[i]; break; }
                if (k == null) continue;
                mem.packedBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(k.DrawPos, map, "*eep! eep!*", 4f);
                Messages.Message("A basket pika darted into " + p.LabelShort + "'s pack in the dark of the drowned pigeon loft, eep, eep, and out again, and in again, shifting everything about, and was gone. When " + p.LabelShort + " looked, the pack was as neat as a pigeon basket packed for the train, everything in its place and room to spare. For a good while they will carry more: packed for the train.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                if (!mem.wordSentHome)
                {
                    try { WordHome(p, k, map, mem); }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitLoft.WordHome: " + e, 81237480); } catch { } }
                }
            }
        }

        // ---------------------------------------------------------------- word home (round 1540)
        public const string WordDef = "OS_PitThought_WordFromTheLoft";

        // what the diver had time to write on the page torn from the race book: {0} is their name
        static readonly string[] Notes = {
            "All well. The birds are coming home. {0}",
            "Found the old loft. Keep the kettle on. {0}",
            "Cold down here, but all right. Do not wait up. {0}",
            "Thinking of you all. Back soon. {0}",
            "The pigeons send their regards. {0}"
        };

        static void WordHome(Pawn p, Pawn pika, Map map, PitMapMemory mem)
        {
            var home = new List<Pawn>();
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                if (c != p && c.Spawned && c.Map != map && c.Map.IsPlayerHome) home.Add(c);
            if (home.Count == 0) return;
            mem.wordSentHome = true;
            string note = string.Format(Notes[Rand.Range(0, Notes.Length)], p.LabelShort);
            foreach (Pawn c in home) PitThoughts.Give(c, WordDef, 0);
            PitThoughts.Give(p, WordDef, 1);
            MoteMaker.ThrowText(pika.DrawPos, map, "*a note, folded small*", 4f);
            var names = new List<string>();
            foreach (Pawn c in home) names.Add(c.LabelShort);
            Messages.Message("Before it went, the basket pika took one more thing: a page torn from the race book, which " + p.LabelShort + " had just time to write on, and it went up into the dark with it the way the birds went home. At the colony, a little later, the note was found folded small on a windowsill, in " + p.LabelShort + "'s hand: \"" + note + "\" It was passed round: " + names.ToCommaList(true) + ".", new LookTargets(home[0]), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the homing dodo (round 1118)
        static void Homing(Map map, PitMapMemory mem)
        {
            PitLog log = PitLog.Get;
            if (mem.dodoHomed || log == null) return;
            List<Pawn> dodos = PitLido.Alive(map, WhaleDef);
            if (dodos.Count == 0) return;
            Pawn dodo = dodos[0], who = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(dodo.Position, DodoReach)) { who = p; break; }
            if (who == null) return;
            mem.dodoHomed = true;
            var fresh = new List<int>();
            for (int i = 0; i < Birds.Length; i++) if (!log.birdsHome.Contains(Whose(i))) fresh.Add(i);
            fresh.Shuffle();
            var names = new List<string>();
            for (int i = 0; i < fresh.Count && names.Count < DodoBrings; i++) { log.birdsHome.Add(Whose(fresh[i])); names.Add(Whose(fresh[i])); }
            MoteMaker.ThrowText(dodo.DrawPos, map, "*a low, deep coo*", 5f);
            if (names.Count > 0)
            {
                try { Finale(who, dodo.Position, map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the last bird: " + e, 81237097); }
            }
            if (names.Count == 0)
            {
                Messages.Message("The homing dodo lifted its stubby wings for " + who.LabelShort + " in the drowned pigeon loft, and there was nothing under them: every bird in the race book is home already. It looked pleased about that.", new LookTargets(dodo), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            PitThoughts.Give(who, "OS_PitThought_ClockedIn");
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel += ClockJoy;
            Find.LetterStack.ReceiveLetter("Under the dodo's wings",
                "The homing dodo has come up to " + who.LabelShort + " in the drowned pigeon loft, slow and enormous, and lifted its little stubby wings, and under them, as warm as a nest box, were stragglers: " + names.ToCommaList(true) + ", come home at last the long way round, with the great-grandmother of all pigeons to show them the way.\n\n" + who.LabelShort + " clocked them in, one after another, and the old clock struck for each. (" + log.birdsHome.Count + " of " + Birds.Length + " birds.)",
                LetterDefOf.PositiveEvent, new LookTargets(dodo));
        }

        // ---------------------------------------------------------------- the fancier's hour (round 1117)
        static void Rattle(Map map, PitMapMemory mem)
        {
            if (mem.cornRattled) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour != FancierHour && hour != FancierHour + 1) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LoftDef);
            if (def == null) return;
            List<Thing> lofts = map.listerThings.ThingsOfDef(def);
            Pawn who = null; Thing loft = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                loft = Near(lofts, p.Position, Reach);
                if (loft != null) { who = p; break; }
            }
            if (who == null) return;
            mem.cornRattled = true;
            int came = 0;
            string[] kinds = { GritDef, DownDef, RingSnailDef, WhaleDef };
            foreach (string k in kinds)
                foreach (Pawn b in PitLido.Alive(map, k))
                {
                    if (b.jobs == null || b.InMentalState) continue;
                    IntVec3 to = CellFinder.RandomClosewalkCellNear(loft.Position, map, 3);
                    if (!to.IsValid || !b.CanReach(to, Verse.AI.PathEndMode.OnCell, Danger.Deadly)) continue;
                    Verse.AI.Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
                    job.locomotionUrgency = Verse.AI.LocomotionUrgency.Jog;
                    b.jobs.StartJob(job, Verse.AI.JobCondition.InterruptForced);
                    came++;
                }
            var heard = new List<string>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !p.Position.InHorDistOf(loft.Position, HourCarry)) continue;
                PitThoughts.Give(p, "OS_PitThought_FanciersHour");
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += HourJoy;
                if (p != who) heard.Add(p.LabelShort);
            }
            MoteMaker.ThrowText(loft.DrawPos, map, "*rattle, rattle, rattle*", 5f);
            Messages.Message("It is the fancier's hour, the end of the day, and " + who.LabelShort + " has found the corn tin on its shelf in the drowned pigeon loft and rattled it, the way the fancier did every evening to call the birds down off the roofs." + (came > 0 ? " And they came: " + came + (came == 1 ? " creature" : " creatures") + " of the loft, from every corner of it, in to the landing board for their corn." : " Nothing came, but the loft listened.") + (heard.Count > 0 ? " " + heard.ToCommaList(true) + " stopped to watch." : ""), new LookTargets(loft), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the stoop (round 1116)
        public static bool Cover(Pawn p)
        {
            Map map = p.Map;
            if (map.roofGrid.Roofed(p.Position)) return true;
            foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(p))
                if (c.InBounds(map) && c.GetEdifice(map) != null) return true;
            return false;
        }

        static void Stoop(Map map, PitMapMemory mem)
        {
            List<Pawn> hawks = PitLido.Alive(map, PeregrineDef);
            if (hawks.Count == 0) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int h = 0; h < hawks.Count; h++)
            {
                Pawn k = hawks[h];
                if (!k.InMentalState || k.Downed || (k.stances != null && k.stances.stunner != null && k.stances.stunner.Stunned)) continue;
                Pawn prey = null;
                float best = StoopRange * StoopRange;
                for (int i = 0; i < ours.Count; i++)
                {
                    if (ours[i].Downed) continue;
                    float d = (ours[i].Position - k.Position).LengthHorizontalSquared;
                    if (d <= best) { best = d; prey = ours[i]; }
                }
                if (prey == null) continue;
                if (Cover(prey))
                {
                    if (!prey.Position.InHorDistOf(k.Position, BalkRange) || k.stances == null || k.stances.stunner == null) continue;
                    k.stances.stunner.StunFor(BalkTicks, null, false, false, false);
                    MoteMaker.ThrowText(k.DrawPos, map, "*circles, sheers off*", 3f);
                    if (!mem.stoopCoverTold)
                    {
                        mem.stoopCoverTold = true;
                        Messages.Message("The peregrine pine marten came over the drowned pigeon loft looking for " + prey.LabelShort + ", and found them tucked in close where it could not drop on them, and circled once, and sheered off. In cover, it cannot stoop.", new LookTargets(prey), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                if (prey.Position.InHorDistOf(k.Position, 2.5f) || !Rand.Chance(StoopOdds)) continue;
                IntVec3 at = IntVec3.Invalid;
                foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(prey))
                    if (c.InBounds(map) && c.Standable(map) && c.GetFirstPawn(map) == null) { at = c; break; }
                if (!at.IsValid) continue;
                k.Position = at;
                k.Notify_Teleported(true, false);
                MoteMaker.ThrowText(k.DrawPos, map, "*STOOP!*", 4f);
                if (!mem.stoopTold)
                {
                    mem.stoopTold = true;
                    Messages.Message("Something came down out of the dark over the drowned pigeon loft like a dropped stone, and it is the peregrine pine marten, and it is on " + prey.LabelShort + ". It hunts the way the falcons that took the racing birds hunted: from above, at whoever is out in the open. Under a roof, or tucked in close against the loft or a wall, it cannot stoop.", new LookTargets(prey), MessageTypeDefOf.ThreatSmall, false);
                }
            }
        }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Birds.Length; i++) if (log == null || !log.birdsHome.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Birds.Length);
        }

        static void ClockIn(Pawn p, Thing loft, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.birdsHome.Count == 0;
            bool isNew = log != null && !log.birdsHome.Contains(Whose(i));
            if (isNew) log.birdsHome.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += ClockJoy;
            PitThoughts.Give(p, "OS_PitThought_ClockedIn");
            MoteMaker.ThrowText(loft.DrawPos, map, "*the clock strikes*", 5f);
            if (isNew)
            {
                try { Finale(p, loft.Position, map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the last bird: " + e, 81237097); }
            }
            Messages.Message(p.LabelShort + " found a name in the race book on its nail in the drowned pigeon loft, sent off and never clocked in: " + Whose(i) + ", " + ForWhat(i) + ". And there on the landing board, as if it had only just dropped out of the sky, was the bird, come home at last. " + p.LabelShort + " took the rubber ring off its leg and put it in the racing clock and turned the key, and the clock struck the time, late as it was, and the bird went in through the trap to its own nest box. Home at last." + (first ? " And as the first bird came home, every bird in the loft cooed at once, soft and low, as if the whole loft had come home together." : "") + (isNew ? " (" + log.birdsHome.Count + " of " + Birds.Length + " birds.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // Every bird home (round 1544): after the last bird the peregrine marten stops hunting, like every other finished stratum.
        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.loftDone;
        }

        // ---------------------------------------------------------------- the last bird (round 1119)
        public const string ClockDef = "OS_PitRacingClock";

        static void Finale(Pawn p, IntVec3 at, Map map)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.loftDone) return;
            for (int i = 0; i < Birds.Length; i++) if (!log.birdsHome.Contains(Whose(i))) return;
            log.loftDone = true;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists) PitThoughts.Give(c, "OS_PitThought_EveryBirdHome");
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ClockDef);
            if (def != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(def), at, map, ThingPlaceMode.Near);
            Find.LetterStack.ReceiveLetter("Every bird home",
                "The last bird in the race book is home. Sixteen of them, sent off to a race from somewhere far away and never clocked in, and the clock kept waiting, all these years, with the trap open and the light left on; and now every one of them is in its nest box, and the drowned pigeon loft is quiet, the soft settling quiet of a loft at night when all the birds are in.\n\n" + p.LabelShort + " clocked the last one in. When they turned the key, the racing clock struck, and kept on striking, and then stopped, as if it had nothing more to wait for; and it was sitting on the landing board, not on its shelf, where somebody would see it. And up on the felt roof the peregrine marten, with nothing left out after dark to stoop on, folded itself small and has stopped hunting." + (def != null ? " It could go home." : ""),
                LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
