// THE DROWNED ICE-CREAM PARLOUR (round 870), a stratum below the unbottom. An ice-cream parlour sunk whole: black and
// white tiles (OS_PitParlourTiles), little wire chairs and round marble tables, a soda fountain with its taps gone
// green, and here and there a long marble counter with tubs of ice cream under glass that has never melted
// (OS_PitFeature_IceCreamCounter). By day sundae guinea pigs potter under the chairs, wafer sea pens drift over the
// counters and sprinkle starlings leave trails of hundreds and thousands; at night brain-freeze arctic foxes come out,
// cold behind the eyes, scoop beavers smooth the tubs over, and the knickerbocker badger hunts the tiles. Very rarely
// the neapolitan caterpillar creeps over the counter, as slowly as something melting.
// Redesign 24 (9 Dec): these were a crab, a jelly, a snail, a squid, a cuttle, a shark and a whale. The defNames stay.
//  - A SCOOP (round 870). A diver who waits at an ice-cream counter (within Reach) CounterLooks looks is handed a cone
//    across it, once a dive each (scoopFor): one of Flavours, one the colony has not tasted yet if any
//    (PitLog.flavoursTasted), a colour nobody has a name for (OS_PitIceCream, a sweet, new art). They taste it there and
//    then. OS_PitThought_NewFlavour (+3). ErrorOnce 81224190 (PitHunt).
//  - BRAIN FREEZE (round 871). At night a brain-freeze arctic fox that comes within FreezeReach of a diver, once a dive
//    each (frozen), gives them brain freeze: stunned DiverFreeze ticks, both hands to their head. The cold goes out of
//    them in a ring: every hunter within ColdReach of the diver is stunned HunterFreeze ticks, longer. Nothing near:
//    OS_PitThought_BrainFreeze stage 0 (-1); something hunting caught in it too: stage 1 (+2).
//  - HUNDREDS AND THOUSANDS (round 872). By day a diver who comes within SprinkleReach of a sprinkle starling, once a dive
//    each (sprinkledBy), walks through its trail and comes away covered in coloured sprinkles, for SprinkleTicks
//    (sprinkledUntil, diver -> until), into the night. Speckled all over against the chequered tiles, they are hard to
//    make out: the knickerbocker badger sees them SprinkleSight as far (PitParlour.Sprinkled, in PitHunt's seen).
//    OS_PitThought_Sprinkled (+1).
//  - THE SUNDAE (round 873). By day, when SundaeDivers divers or more are within SundaeReach of a sundae guinea pig at once,
//    once a dive (sundaeShared), it brings a sundae for the table, the size of a bucket, with a spoon each: every one
//    of them gets SundaeCones cones (OS_PitIceCream) and OS_PitThought_Sundae (+4), and OS_PitThought_SundaeWithMe
//    for each of the others (+6 opinion).
//  - SMOOTHED OVER (round 874). At night a hurt diver within SmoothReach of a scoop beaver, once a dive (smoothed),
//    has every open wound smoothed over the way the beaver smooths the tubs: each heals by SmoothHeal, and
//    OS_PitThought_SmoothedOver (+2).
//  - A CONE FOR THE BADGER (round 875). When the knickerbocker badger would turn on a diver carrying a cone
//    (OS_PitIceCream), it takes the cone instead, the whole of it, and leaves that diver be for ConeTicks
//    (sharkFedUntil); PitParlour.ConedOff, per pair, in PitHunt. A diver with no cone left is fair game.
//  - THE WAFER'S CHOICE (round 876). By day a diver who has had their scoop from the counter this dive and comes
//    within WaferReach of a wafer sea pen, once a dive (wafered), is shown a second: the sea pen stands itself up in a
//    tub, a flavour nobody has tasted if there is one, and the scoop follows it (Scoop with byWafer).
//  - THREE WAYS (round 877). When a diver comes within WhaleReach of the neapolitan caterpillar, once a dive
//    (neapolitanDone), every hunter on the map is dealt one of its three stripes in turn: strawberry, the hunt is
//    over (RecoverFromState); vanilla, it sleeps where it is (stunned VanillaTicks); chocolate, nothing, chocolate
//    never changes. Every diver within WhaleReach gets NeapolitanCones cones and OS_PitThought_Neapolitan (+3).
//    ErrorOnce 81224192.
//  - THE FLOAT (round 878). A diver who has had both their scoops this dive, the counter's and the wafer's, and waits at
//    the counter CounterLooks looks again (floatNear), once a dive (floated), is handed a float: a scoop in a tall
//    glass of something fizzing, which lifts them clear off the tiles for FloatTicks (floatUntil); nothing hunts a
//    diver who is floating (PitParlour.Floating, per diver, in PitHunt). OS_PitThought_Float (+2).
//  - THE LAST FLAVOUR (round 879, the parlour finished). When the colony has tasted all sixteen flavours
//    (PitLog.flavoursTasted), the next time a diver is on the layer the scoop goes into a seventeenth tub nobody has
//    seen before, which has no card, and every diver there is handed a cone of the last flavour. Every hunt on the
//    layer ends; every colonist has OS_PitThought_LastFlavour (+6 there, +3 elsewhere); a letter; and a diver is
//    given the parlour's soda fountain, OS_PitSodaFountain (Building_PitSodaFountain, new art): every afternoon at
//    FountainHour it pours a float by itself for everyone awake in its room, FountainJoy recreation and
//    OS_PitThought_FromTheFountain (+2). From then on nothing hunts in the parlour (PitParlour.Closed, in PitHunt).
//    PitLog.parlourClosed. ErrorOnce 81224193.
//  - A CONE AT HOME (round 1550). A drowned ice cream (OS_PitIceCream) eaten anywhere but the parlour's layer
//    (CompPitDrownedCone.PostIngested) tastes of one of the flavours the colony has tasted (PitLog.flavoursTasted), a
//    reminder: OS_PitThought_ConeAtHome (+2, a day), stage 1 (+4) when it is ConeHot or warmer outside, the only cold
//    thing for miles. A message the first time (while the thought lasts). ErrorOnce 81237521.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitParlour
    {
        public const string Key = "Parlour", CounterDef = "OS_PitFeature_IceCreamCounter", Floor = "OS_PitParlourTiles", WhaleDef = "Fish_Pit_NeapolitanWhale";
        public const string ConeDef = "OS_PitIceCream";
        public const float Reach = 1.5f;
        public const int CounterLooks = 2;
        public const string SquidDef = "Fish_Pit_BrainFreezeSquid";
        public const float FreezeReach = 3f, ColdReach = 6f;
        public const int DiverFreeze = 90, HunterFreeze = 400;
        public const string SnailDef = "Fish_Pit_SprinkleSnail", SharkDef = "Fish_Pit_KnickerbockerShark";
        public const float SprinkleReach = 1.5f, SprinkleSight = 0.5f;
        public const int SprinkleTicks = 30000;
        public const string CrabDef = "Fish_Pit_SundaeCrab";
        public const float SundaeReach = 4f;
        public const int SundaeDivers = 3, SundaeCones = 2;
        public const string CuttleDef = "Fish_Pit_ScoopCuttle";
        public const float SmoothReach = 2f, SmoothHeal = 6f;
        public const int ConeTicks = 15000;
        public const string JellyDef = "Fish_Pit_WaferJelly";
        public const float WaferReach = 2f;
        public const float WhaleReach = 6f;
        public const int VanillaTicks = 1500, NeapolitanCones = 3;
        public const int FloatTicks = 2500;
        public const string FountainDef = "OS_PitSodaFountain";

        // The flavours: "name on the little card|what it tastes of".
        public static readonly string[] Flavours =
        {
            "First Snow|the morning you woke and everything outside was white and nobody had walked on it",
            "Sunday Afternoon|a long afternoon with nothing to do and nobody needing anything",
            "The Seaside|salt and sun cream and the inside of a bucket, all at once, and somehow nice",
            "Grandmother's Kitchen|whatever was always on the stove there, which you could never name either",
            "Thunderstorm|the air just before it breaks, and then the first big drops",
            "Birthday|candle smoke and icing and everybody looking at you",
            "Library|old paper and dust and quiet, which turns out to taste of pears",
            "The Last Day of School|freedom, mostly; slightly of chalk",
            "Lost Property|something you lost a long time ago and had forgotten, and here it is",
            "Midsummer|elderflower and long shadows and staying up far too late",
            "Bonfire Night|smoke and toffee and cold fingers round something warm",
            "Homesick|home, exactly, which is unbearable and wonderful",
            "The Colour Blue|blue, which has never had a taste before",
            "Somebody Else's Dream|a dream you are sure is not yours, and which you would like to have again",
            "Nothing At All|nothing, so completely that it is the most refreshing thing you have ever eaten",
            "The House Special|every one of the others, one after another, and then a cherry",
        };
        public static string Flavour(int i) { string s = Flavours[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Taste(int i) { string s = Flavours[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.parlourClosed && fin.flavoursTasted.Count >= Flavours.Length) { LastFlavour(map, fin); return; }
            BrainFreeze(map, mem);
            Sprinkles(map, mem);
            if (!mem.sundaeShared) Sundae(map, mem);
            SmoothOver(map, mem);
            Wafer(map, mem);
            if (!mem.neapolitanDone) ThreeWays(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CounterDef);
            if (def == null) return;
            List<Thing> counters = map.listerThings.ThingsOfDef(def);
            if (counters.Count == 0) return;
            Float(map, mem, counters);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.scoopFor.Contains(p.thingIDNumber)) continue;
                Thing c = Near(counters, p.Position, Reach);
                if (c == null) { mem.tubNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.tubNear.TryGetValue(p.thingIDNumber, out n);
                mem.tubNear[p.thingIDNumber] = ++n;
                if (n < CounterLooks) { MoteMaker.ThrowText(c.DrawPos, map, "*which one?*", 3f); continue; }
                mem.tubNear.Remove(p.thingIDNumber);
                mem.scoopFor.Add(p.thingIDNumber);
                Scoop(p, c, map, false);
            }
        }

        // ---------------------------------------------------------------- the last flavour (round 879)
        static void LastFlavour(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.parlourClosed = true;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitParlour.LastFlavour: " + e, 81224193); } catch { } }
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastFlavour", c.Map == map ? 1 : 0);
            ThingDef cone = DefDatabase<ThingDef>.GetNamedSilentFail(ConeDef);
            var names = new List<string>();
            foreach (Pawn p in there)
            {
                names.Add(p.LabelShort);
                if (cone == null) continue;
                Thing t = ThingMaker.MakeThing(cone);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(FountainDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            var tasted = new List<string>();
            for (int i = 0; i < Flavours.Length; i++) tasted.Add(Flavour(i));
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*the last flavour*", 6f);
            Find.LetterStack.ReceiveLetter("The last flavour", col + " has tasted every flavour in the drowned ice-cream parlour now, all sixteen of them, one cone at a time: " + string.Join(", ", tasted.ToArray()) + ".\n\nAnd the parlour knew. When " + string.Join(", ", names.ToArray()) + " came in under the little bell over the door, the scoop lifted itself out of its jug and went, not into any of the tubs under the glass, but further along the counter, to a seventeenth tub that nobody had ever seen before, which had no card in it.\n\nIt was the last flavour. Nobody who tasted it could say afterwards what it tasted of, only that it was the end of something, a long hot afternoon at the end of the summer holidays, the last one before everything, and that it was perfect, and that they would never taste it again.\n\nEverything in the parlour stopped to watch them eat it. The sundae guinea pigs under the chairs, the wafer sea pens stood up in the tubs, the beavers on the counter, the knickerbocker badger at the window with its chin on the sill.\n\nThen the lights went down over the counter, one by one, and the glass over the tubs misted over at last, and somebody, nobody, unscrewed the little soda fountain from the end of the counter and put it in " + by.LabelShort + "'s hands.\n\nAt home, every afternoon, it pours a float by itself, for whoever is in the room.\n\nThe parlour is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.parlourClosed;
        }

        // ---------------------------------------------------------------- the float (round 878)
        static void Float(Map map, PitMapMemory mem, List<Thing> counters)
        {
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                int id = p.thingIDNumber;
                if (p.Downed || !mem.scoopFor.Contains(id) || !mem.wafered.Contains(id) || mem.floated.Contains(id)) continue;
                Thing c = Near(counters, p.Position, Reach);
                if (c == null) { mem.floatNear.Remove(id); continue; }
                int n;
                mem.floatNear.TryGetValue(id, out n);
                mem.floatNear[id] = ++n;
                if (n < CounterLooks) { MoteMaker.ThrowText(c.DrawPos, map, "*something fizzing?*", 3f); continue; }
                mem.floatNear.Remove(id);
                mem.floated.Add(id);
                mem.floatUntil[id] = Find.TickManager.TicksGame + FloatTicks;
                PitThoughts.Give(p, "OS_PitThought_Float");
                MoteMaker.ThrowText(p.DrawPos, map, "*fizz*", 5f);
                Messages.Message(p.LabelShort + " had had two scoops already and went back to the counter of the drowned ice-cream parlour anyway, and this time a tall glass came across it, something fizzing with a scoop floating in it and a long spoon and a straw. They drank it, and the fizz went up through them, and they rose gently off the black-and-white tiles and floated there over the counter, out of reach of anything that hunts, for an hour or so, until it went flat.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public static bool Floating(Pawn d, Map map)
        {
            if (d == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            return mem != null && mem.floatUntil.TryGetValue(d.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        // ---------------------------------------------------------------- three ways (round 877)
        static void ThreeWays(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                var near = new List<Pawn>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) near.Add(p);
                if (near.Count == 0) continue;
                mem.neapolitanDone = true;
                int straw = 0, van = 0, choc = 0, k = 0;
                var hunters = new List<Pawn>();
                foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                foreach (Pawn f in hunters)
                {
                    try
                    {
                        int stripe = k++ % 3;
                        if (stripe == 0) { f.MentalState.RecoverFromState(); straw++; }
                        else if (stripe == 1) { if (f.stances != null) f.stances.stunner.StunFor(VanillaTicks, w, false, false); van++; }
                        else choc++;
                    }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] PitParlour.ThreeWays: " + e, 81224192); }
                }
                ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(ConeDef);
                var names = new List<string>();
                foreach (Pawn p in near)
                {
                    names.Add(p.LabelShort);
                    if (td != null)
                    {
                        Thing t = ThingMaker.MakeThing(td);
                        t.stackCount = NeapolitanCones;
                        if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                    }
                    PitThoughts.Give(p, "OS_PitThought_Neapolitan");
                }
                string hunt = hunters.Count == 0 ? " Nothing was hunting, so there was nobody to share the stripes with but them."
                    : " Then it dealt its stripes out to everything hunting in the dark, one each, in turn: strawberry to " + straw + ", and the hunt went out of them; vanilla to " + van + ", and they slept where they were; chocolate to " + choc + ", and nothing happened at all, because nothing ever happens to chocolate.";
                MoteMaker.ThrowText(w.DrawPos, map, "*strawberry, vanilla, chocolate*", 6f);
                Messages.Message("The neapolitan caterpillar came creeping along the counter of the drowned ice-cream parlour as slowly as something melting, and stopped by " + string.Join(", ", names.ToArray()) + ", and gave them a block of neapolitan each, from nowhere anybody saw, three flavours in every one." + hunt, new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the wafer's choice (round 876)
        static void Wafer(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> jellies = PitLido.Alive(map, JellyDef);
            if (jellies.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !mem.scoopFor.Contains(p.thingIDNumber) || mem.wafered.Contains(p.thingIDNumber)) continue;
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(p.Position, WaferReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                mem.wafered.Add(p.thingIDNumber);
                Scoop(p, j, map, true);
            }
        }

        // ---------------------------------------------------------------- a scoop (round 870)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Flavours.Length; i++) if (log == null || !log.flavoursTasted.Contains(Flavour(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Flavours.Length);
        }

        static void Scoop(Pawn p, Thing counter, Map map, bool byWafer)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.flavoursTasted.Contains(Flavour(i));
            if (isNew) log.flavoursTasted.Add(Flavour(i));
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(ConeDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            PitThoughts.Give(p, "OS_PitThought_NewFlavour");
            MoteMaker.ThrowText(counter.DrawPos, map, "*" + Flavour(i) + "*", 4f);
            string how = byWafer
                ? "A wafer sea pen drifted down beside " + p.LabelShort + " in the drowned ice-cream parlour and stood itself up in one of the tubs, like a wafer in a scoop, and stayed there, glowing, until the scoop lifted itself out of its jug and followed it, and a second cone came across the counter."
                : p.LabelShort + " waited at the counter of the drowned ice-cream parlour, and after a while the scoop lifted itself out of its jug and went into a tub, and a cone came across the counter, a colour nobody has a name for.";
            Messages.Message(how + " The little card in the tub said " + Flavour(i) + ". It tasted of " + Taste(i) + ". It did not melt." + (isNew ? " (" + log.flavoursTasted.Count + " of " + Flavours.Length + " flavours.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- smoothed over (round 874)
        static void SmoothOver(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> cuttles = PitLido.Alive(map, CuttleDef);
            if (cuttles.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (mem.smoothed.Contains(p.thingIDNumber) || p.health == null || p.health.hediffSet == null) continue;
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (cuttles[i].Position.InHorDistOf(p.Position, SmoothReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                var hurt = new List<Hediff_Injury>();
                p.health.hediffSet.GetHediffs<Hediff_Injury>(ref hurt);
                var open = new List<Hediff_Injury>();
                for (int i = 0; i < hurt.Count; i++) if (!hurt[i].IsPermanent() && hurt[i].Severity > 0f) open.Add(hurt[i]);
                if (open.Count == 0) continue;
                mem.smoothed.Add(p.thingIDNumber);
                for (int i = 0; i < open.Count; i++) open[i].Heal(SmoothHeal);
                PitThoughts.Give(p, "OS_PitThought_SmoothedOver");
                MoteMaker.ThrowText(c.DrawPos, map, "*smoothed over*", 4f);
                Messages.Message("A scoop beaver came along the tubs in the dark of the drowned ice-cream parlour, smoothing each one flat with a pat of its tail, and came to " + p.LabelShort + " and smoothed " + (open.Count == 1 ? "a wound" : open.Count + " wounds") + " over in the same way, with the flat of its tail, so that they closed a little and stopped stinging.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the sundae (round 873)
        static void Sundae(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            foreach (Pawn c in PitLido.Alive(map, CrabDef))
            {
                var at = new List<Pawn>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(c.Position, SundaeReach)) at.Add(p);
                if (at.Count < SundaeDivers) continue;
                mem.sundaeShared = true;
                ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(ConeDef);
                ThoughtDef od = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PitThought_SundaeWithMe");
                var names = new List<string>();
                foreach (Pawn p in at)
                {
                    names.Add(p.LabelShort);
                    if (td != null)
                    {
                        Thing t = ThingMaker.MakeThing(td);
                        t.stackCount = SundaeCones;
                        if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                    }
                    PitThoughts.Give(p, "OS_PitThought_Sundae");
                    if (od != null && p.needs != null && p.needs.mood != null)
                        foreach (Pawn o in at) if (o != p) p.needs.mood.thoughts.memories.TryGainMemory(od, o);
                }
                MoteMaker.ThrowText(c.DrawPos, map, "*one sundae, " + at.Count + " spoons*", 5f);
                Messages.Message("A sundae guinea pig saw " + string.Join(", ", names.ToArray()) + " together round a table in the drowned ice-cream parlour and went away, squeaking, and came back pushing a sundae the size of a bucket, every flavour, sauce and wafers and sprinkles and a cherry on the top, with a long spoon for each of them. They ate it together, from all sides, until their spoons met in the middle, and took the rest away in cones.", new LookTargets(c), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- hundreds and thousands (round 872)
        static void Sprinkles(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> snails = PitLido.Alive(map, SnailDef);
            if (snails.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.sprinkledBy.Contains(p.thingIDNumber)) continue;
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, SprinkleReach)) { s = snails[i]; break; }
                if (s == null) continue;
                mem.sprinkledBy.Add(p.thingIDNumber);
                mem.sprinkledUntil[p.thingIDNumber] = Find.TickManager.TicksGame + SprinkleTicks;
                PitThoughts.Give(p, "OS_PitThought_Sprinkled");
                MoteMaker.ThrowText(p.DrawPos, map, "*sprinkles*", 4f);
                Messages.Message(p.LabelShort + " walked through the trail of a sprinkle starling on the drowned ice-cream parlour's counter and came away covered in hundreds and thousands, every colour, from their boots to their hair. Speckled all over like that against the chequered tiles, they are very hard to make out; the knickerbocker badger will have trouble seeing them tonight.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public static bool Sprinkled(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null) return false;
            FishPawn fp = f as FishPawn;
            if (fp == null || fp.Fish == null || fp.Fish.defName != SharkDef) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            return mem != null && mem.sprinkledUntil.TryGetValue(d.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        // ---------------------------------------------------------------- a cone for the badger (round 875)
        public static bool ConedOff(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null) return false;
            FishPawn fp = f as FishPawn;
            if (fp == null || fp.Fish == null || fp.Fish.defName != SharkDef) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return false;
            int now = Find.TickManager.TicksGame, until;
            if (mem.sharkFedUntil.TryGetValue(d.thingIDNumber, out until) && now < until) return true;
            if (d.inventory == null) return false;
            Thing cone = null;
            foreach (Thing t in d.inventory.innerContainer) if (t.def.defName == ConeDef) { cone = t; break; }
            if (cone == null) return false;
            string flav = cone.stackCount > 1 ? "one of " + d.LabelShort + "'s cones" : d.LabelShort + "'s last cone";
            cone.SplitOff(1).Destroy();
            mem.sharkFedUntil[d.thingIDNumber] = now + ConeTicks;
            if (f.Spawned) MoteMaker.ThrowText(f.DrawPos, map, "*crunch*", 4f);
            Messages.Message("The knickerbocker badger came up out of the dark of the drowned ice-cream parlour for " + d.LabelShort + ", and stopped, and looked at the cone, and took " + flav + " instead, the whole of it, wafer and all, in one bite. It will leave them be for a few hours. It does not take an empty hand.", new LookTargets(d), MessageTypeDefOf.NeutralEvent, false);
            return true;
        }

        // ---------------------------------------------------------------- brain freeze (round 871)
        static bool Hunting(Pawn f)
        {
            return f != null && !f.Dead && !f.Downed && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        static void BrainFreeze(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> squids = PitLido.Alive(map, SquidDef);
            if (squids.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.frozen.Contains(p.thingIDNumber)) continue;
                Pawn s = null;
                for (int i = 0; i < squids.Count; i++) if (squids[i].Position.InHorDistOf(p.Position, FreezeReach)) { s = squids[i]; break; }
                if (s == null) continue;
                mem.frozen.Add(p.thingIDNumber);
                int caught = 0;
                try
                {
                    if (p.stances != null) p.stances.stunner.StunFor(DiverFreeze, s, false, false);
                    for (int i = 0; i < all.Count; i++)
                    {
                        if (!Hunting(all[i]) || !all[i].Position.InHorDistOf(p.Position, ColdReach) || all[i].stances == null) continue;
                        all[i].stances.stunner.StunFor(HunterFreeze, s, false, false);
                        caught++;
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] PitParlour.BrainFreeze: " + e, 81224191); }
                PitThoughts.Give(p, "OS_PitThought_BrainFreeze", caught > 0 ? 1 : 0);
                MoteMaker.ThrowText(p.DrawPos, map, "*BRAIN FREEZE*", 4f);
                Messages.Message("A brain-freeze arctic fox trotted past " + p.LabelShort + " in the drowned ice-cream parlour at night, close, and looked at them with its ice-blue eyes, and " + p.LabelShort + " got brain freeze, the worst there has ever been: both hands to their head, eyes screwed shut." + (caught > 0 ? " The cold went out of them in a ring across the tiles, and " + (caught == 1 ? "the thing that was hunting them" : caught + " things that were hunting them") + " stopped dead in it, frozen, for longer." : ""), new LookTargets(p), caught > 0 ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
            }
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // The parlour's soda fountain, at home (round 879): every afternoon at FountainHour it pours a float for its room.
    public class Building_PitSodaFountain : Building
    {
        public const int FountainHour = 15;
        public const float FountainJoy = 0.2f;
        int lastDay = -1, afternoons;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osSodaFountainDay", -1);
            Scribe_Values.Look(ref afternoons, "osSodaFountainAfternoons", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != FountainHour) return;
                lastDay = day;
                afternoons++;
                MoteMaker.ThrowText(DrawPos, Map, "*fizz*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                var there = new List<string>();
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(FountainJoy, JoyKindDefOf.Gluttonous);
                    PitThoughts.Give(p, "OS_PitThought_FromTheFountain");
                    there.Add(p.LabelShort);
                }
                if (there.Count > 0) Messages.Message("The little soda fountain from the drowned ice-cream parlour poured by itself, as it does every afternoon, a tall glass of something fizzing with a scoop floating in it for each of " + string.Join(", ", there.ToArray()) + ", and nobody has ever filled it.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the parlour's soda fountain: " + e, 81237002); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Flavours tasted in the drowned parlour: " + (log != null ? log.flavoursTasted.Count : 0) + " of " + PitParlour.Flavours.Length + "\nAfternoons it has poured: " + afternoons;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }

    // A drowned ice cream, eaten at home (round 1550): it tastes of one of the flavours the colony has tasted down there.
    public class CompProperties_PitDrownedCone : CompProperties
    {
        public CompProperties_PitDrownedCone() { compClass = typeof(CompPitDrownedCone); }
    }

    public class CompPitDrownedCone : ThingComp
    {
        public const string ThoughtName = "OS_PitThought_ConeAtHome";
        public const float ConeHot = 26f;

        public override void PostIngested(Pawn ingester)
        {
            base.PostIngested(ingester);
            try
            {
                if (ingester == null || ingester.RaceProps == null || !ingester.RaceProps.Humanlike) return;
                Map map = ingester.MapHeld;
                CesspitDive cd = CesspitDive.Get;
                if (map != null && cd != null && cd.layer == map) return;
                ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(ThoughtName);
                bool had = th != null && ingester.needs != null && ingester.needs.mood != null && ingester.needs.mood.thoughts.memories.GetFirstMemoryOfDef(th) != null;
                bool hot = map != null && map.mapTemperature != null && map.mapTemperature.OutdoorTemp >= ConeHot;
                PitThoughts.Give(ingester, ThoughtName, hot ? 1 : 0);
                if (had) return;
                int i = -1;
                PitLog log = PitLog.Get;
                if (log != null && log.flavoursTasted.Count > 0)
                {
                    string name = log.flavoursTasted.RandomElement();
                    for (int k = 0; k < PitParlour.Flavours.Length; k++) if (PitParlour.Flavour(k) == name) { i = k; break; }
                }
                if (i < 0) i = Rand.Range(0, PitParlour.Flavours.Length);
                if (ingester.Spawned) MoteMaker.ThrowText(ingester.DrawPos, ingester.Map, "*" + PitParlour.Flavour(i) + "*", 4f);
                Messages.Message(ingester.LabelShort + " ate one of the ice creams from the drowned parlour, slowly, " + (hot ? "in the heat of the day, the only cold thing for miles, " : "") + "and it had not melted in all the time since, not at all. It was " + PitParlour.Flavour(i) + " again, and tasted of " + PitParlour.Taste(i) + ".", new LookTargets(ingester), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] a drowned ice cream at home: " + e, 81237521); } catch { } }
        }
    }
}
