// THE DROWNED TOYSHOP (round 820), a stratum below the unbottom. A toyshop sunk whole: varnished boards
// (OS_PitToyshopBoards) between tall wooden shelves of tin toys (OS_PitFeature_ToyShelf), every one of them wound up
// once and still going, very slowly, under the water: robots, drums, mice, buses, tops. By day tin soldier ants march
// in columns along the shelves, marble volvoxes roll about the floor and spinning top phalaropes spin on the spot; at
// night jack-in-the-box meerkats spring up out of the cracks in the floor, puppet chameleons walk in jerks as if on
// strings, and the nutcracker hyena patrols the aisles. Very rarely the teddy koala sits on the bottom shelf, waiting.
// Redesign 19 (9 Dec): these were a crab, a jelly, a snail, a squid, a cuttle, a shark and a seal. The defNames stay.
//  - WINDING A TOY (round 820). A diver who stands at a shelf (within Reach) ShelfLooks looks takes down a tin toy and
//    winds it, once a dive each (toyWound): one of Toys, one the colony has not wound if any (PitLog.toysWound). It does
//    what it does, in a message; "wound a tin toy" (OS_PitThought_WoundAToy, +3) and ToyJoy recreation.
//  - THE ROCKING HORSE (round 821). At the start of a dive a rocking horse (OS_PitFeature_RockingHorse, new art) is
//    stood in the window, by a wall (horsePlaced); it rocks by itself. A diver who stands at it HorseLooks looks gets on
//    and rides it, once a dive each (horseRidden): it takes them somewhere, one of Rides, and brings them back, a day
//    older or a day younger (biological age, AgeShift ticks, even odds). OS_PitThought_RockingHorse (+4) and recreation.
//  - THE DOLLS' HOUSE (round 822). At the start of a dive a dolls' house with its lights on (OS_PitFeature_DollsHouse,
//    new art) is stood by a wall (dollsPlaced). A diver who stands at it DollsLooks looks looks in at the windows, once
//    a dive each (dollsLooked): they see the colony at home in miniature, up to DollsRooms of the colonists at home,
//    each in a tiny copy of the room they are in now, doing what they are doing now; and in one window, something small
//    that is none of them, which waves. OS_PitThought_DollsHouse (+2); if nobody is at home, the house is dark inside,
//    and stage 1 (-1).
//  - PICKED (round 823). While the teddy koala is on the layer, the first diver to come within TeddyReach of it, once a
//    dive (teddyPicked), picks it, the way you pick a bear off a shelf in a shop: it does not come, it is far too big,
//    but where it was sitting there is a teddy bear, OS_PitTeddy (Building_PitTeddy), which the diver takes home.
//    OS_PitThought_Picked (+5). At home, at night, everyone asleep in the teddy's room sleeps soundly,
//    OS_PitThought_SleptWithTeddy (+3). ErrorOnce 81224174.
//  - JACK-IN-THE-BOX (round 824). At night each jack-in-the-box meerkat, once a dive (jackSprung), waits folded in a
//    crack until a diver comes within JackReach, and then springs up out of it: the diver is frozen with fright for
//    JackStun ticks (OS_PitThought_JackInTheBox, -2), and every hunter within JackHeard cells looks round, and
//    JackTurnChance of them come.
//  - A NUT FOR THE NUTCRACKER (round 825). A diver carrying something to crack (sunflower seeds from the drowned
//    greenhouse, or any raw fruit, vegetable or seed food) who comes within NutReach of a nutcracker hyena not already
//    busy gives it one: it stops hunting and cracks it, and for CrackTicks does not start after anyone
//    (PitToyshop.Cracking, in PitHunt; nutcracking, hyena id -> until). First time each dive, OS_PitThought_FedTheNutcracker (+2).
//  - AN ESCORT (round 826). By day, a diver who comes within SoldierReach of a tin soldier ant, once a dive each
//    (escortGiven), is saluted, and the tin soldiers fall in behind them for EscortTicks (escorted, diver -> until):
//    while escorted no hunter starts after them (PitToyshop.Escorted, in PitHunt). OS_PitThought_Escorted (+2).
//  - THE PENNY ARCADE (round 827). At the start of a dive a fortune machine (OS_PitFeature_FortuneTeller, new art: a
//    brass octopus in a glass case) is stood by a wall (fortunePlaced). A diver carrying silver who stands at it
//    FortuneLooks looks puts a coin in, once a dive each (fortuneTold): the octopus deals a card, one of Fortunes, about
//    a colonist at home (or the diver). Good fortunes OS_PitThought_ArcadeFortune stage 0 (+2), ominous ones stage 1 (-1). No
//    silver, no fortune. And the clockwork mouse (Toys[2]) now really does bring back a coin, one silver.
//  - MARBLES (round 828). By day, a diver who comes within MarbleReach of a marble volvox, once a dive each (marbled),
//    steps among them: SlipChance of the time they slip and go down for SlipStun ticks (OS_PitThought_Marbles stage 1,
//    -1); otherwise they come up with a lucky marble (OS_PitLuckyMarble, new art; stage 0, +2). A diver carrying a lucky
//    marble is not startled by a jack-in-the-box meerkat: no freeze, no fright, and nothing hears it (PitToyshop.Lucky).
//  - THE CLAW MACHINE (round 1491). At the start of a dive a claw machine (OS_PitFeature_ClawMachine, new art: a glass
//    case heaped with toys under a brass claw) is stood beside the fortune machine (clawPlaced). A diver carrying silver
//    who stands at it ClawLooks looks puts a coin in for a go, up to ClawGoes goes a dive each (clawGoes). Usually the
//    claw drops it. ClawChance of the time it holds, and down the chute comes something that was not in the case, a toy
//    from a stratum above, one of ClawPrizes (clawWon; no more goes after a prize): OS_PitThought_ClawMachine stage 0
//    (+3). Three goes and nothing, stage 1 (-1).
//  - ADMIT ONE (round 1548). A diver with no silver can pay at the penny arcade with a ticket instead (Spend, Tickets):
//    a fair ticket from the drowned fairground (ADMIT ONE), a lost property office's ticket stub, or a platform ticket
//    from the drowned station, one at a time, silver first. The machines take it like a penny. And a ticket admits one:
//    the brass octopus never deals an ominous fortune for a ticket. Fair tickets won from the claw can pay for a fortune.
//  - THE PUPPET'S STRINGS (round 1492). At night a puppet chameleon that comes within PuppetReach of a diver from
//    behind (not where they are facing), once a dive each (puppeted), begins to copy them a step behind, its strings
//    going up into the dark (puppetOn, puppetSince): every tick it goes to the cell just behind them. If the diver
//    turns round and faces it (after PuppetGrace, in sight, within PuppetLost) it freezes for PuppetFreeze ticks like
//    a toy caught moving: OS_PitThought_Puppet stage 0 (+2) and recreation. If they never do, after PuppetTicks it is
//    lifted off them and walks away: stage 1 (-1). It lets go quietly at daybreak, or if the diver gets away from it.
//  - A SPIN OF THE TOP (round 1561). The spinning top phalaropes were only scenery, and shy: they spin off out of
//    reach of anyone who comes near. Now by day a diver who stands still within TopWatch of one, in sight of it, for
//    TopLooks looks, once a dive each (topWatched), is not run from: it comes spinning out across the boards to them
//    like a top let go, round their feet three times, and its little whirlpool lifts out of the cracks between the
//    boards something that fell down there long ago. KeyChance of the time a winding key (OS_PitWindingKey, new art),
//    otherwise a penny for the arcade (one silver). A diver carrying a winding key who has already wound their toy
//    this dive can wind one more at a shelf, and the key is used up in it (WindingKey). OS_PitThought_SpinningTop (+2)
//    and ToyJoy recreation. ErrorOnce 81237580.
//  - CLOSING TIME (round 829, the finale). Once every one of the Toys has been wound (PitLog.toysWound), the next tick
//    a diver is on the layer (PitLog.toyshopClosed, once ever) the toymaker comes down the stairs at the back: every
//    toy in the shop winds down and stops, and the lights in the dolls' house go out, and it is closing time. Every
//    colonist has OS_PitThought_ClosingTime (+6 there, +3 elsewhere); a diver is given the shop's music box,
//    OS_PitToyshopMusicBox (Building_PitToyshopMusicBox): of an evening it plays in its room, MusicBoxJoy recreation, and it never
//    needs winding. From then on nothing hunts in the drowned toyshop (PitToyshop.Closed, in PitHunt). ErrorOnce 81224175.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitToyshop
    {
        public const string Key = "Toyshop", ShelfDef = "OS_PitFeature_ToyShelf", Boards = "OS_PitToyshopBoards", SealDef = "Fish_Pit_TeddySeal";
        public const float Reach = 1.5f, ToyJoy = 0.25f;
        public const int ShelfLooks = 2;
        public const string HorseDef = "OS_PitFeature_RockingHorse";
        public const int HorseLooks = 2, AgeShift = 60000;
        public const string MusicBoxDef = "OS_PitToyshopMusicBox";
        public const string MarbleDef = "Fish_Pit_MarbleJelly", LuckyMarbleDef = "OS_PitLuckyMarble";
        public const float MarbleReach = 1.5f, SlipChance = 0.5f;
        public const int SlipStun = 120;
        public const string FortuneDef = "OS_PitFeature_FortuneTeller";
        public const int FortuneLooks = 2, OminousFrom = 10;

        // The cards the brass octopus deals: {0} is a colonist. The last six are ominous.
        public static readonly string[] Fortunes =
        {
            "{0} WILL FIND A THING THEY LOST AND HAD STOPPED LOOKING FOR",
            "{0} WILL BE LAUGHED WITH, NOT AT, BEFORE THE SEASON IS OUT",
            "A LETTER IS COMING FOR {0}. IT IS GOOD NEWS",
            "{0} HAS A FRIEND THEY DO NOT KNOW ABOUT YET",
            "{0} WILL SLEEP WELL TONIGHT, AND DREAM OF THE SEA",
            "WHAT {0} PLANTED WILL COME UP",
            "{0} WILL BE BRAVE WHEN IT MATTERS",
            "SOMEONE IS PROUD OF {0}. THEY HAVE NOT SAID SO",
            "{0} WILL TASTE SOMETHING WONDERFUL, SOON",
            "LUCK IS ON ITS WAY TO {0}, SLOWLY, BY SEA",
            "{0} SHOULD NOT GO DOWN ALONE",
            "SOMETHING HAS NOTICED {0}",
            "{0} WILL LOSE A THING THEY WILL NOT MISS UNTIL LATER",
            "THE NEXT DOOR {0} OPENS, THEY SHOULD OPEN SLOWLY",
            "{0} IS BEING COUNTED, BY SOMETHING THAT COUNTS",
            "THE CARD IS BLANK. THE OCTOPUS WILL NOT LOOK AT {0}",
        };
        public const string SoldierDef = "Fish_Pit_TinSoldierCrab";
        public const float SoldierReach = 2f;
        public const int EscortTicks = 2500;
        public const string NutcrackerDef = "Fish_Pit_NutcrackerShark", SunflowerSeedsDef = "OS_PitSunflowerSeeds";
        public const float NutReach = 3f;
        public const int CrackTicks = 2500;
        public const string JackDef = "Fish_Pit_JackInTheBoxSquid";
        public const float JackReach = 2f, JackHeard = 12f, JackTurnChance = 0.5f;
        public const int JackStun = 90;
        public const string TeddyDef = "OS_PitTeddy";
        public const float TeddyReach = 2f;
        public const string DollsDef = "OS_PitFeature_DollsHouse";
        public const int DollsLooks = 2, DollsRooms = 3;

        // Where the rocking horse goes when a diver rides it.
        public static readonly string[] Rides =
        {
            "over a green hill on a summer afternoon that never ended, and down the other side, and back",
            "along a beach at low tide with the sea a long way out, and gulls, and a dog running alongside barking",
            "through a fair at night, all the lights, under the strings of bulbs, past the carousel, which was empty, and turning",
            "into a nursery somewhere, where a child was asleep, and round the bed once, very quietly, and out of the window",
            "across the colony, just above the roofs, in the dark, and everyone down there asleep, and the lamps lit",
            "up, and up, through the water and out of the top of the cesspit, into the sky, among the stars, and down again",
            "through a snowy wood on a Christmas Eve, with bells somewhere, and smoke from a chimney",
            "round and round a field of buttercups, as fast as it could go, which was very fast, laughing",
            "to the edge of the map of the world, where the drawings of sea monsters were, and they waved",
            "along a long road at dusk to a house with one window lit, and stopped at the gate, and turned round",
            "into a picture in a book, an old one, and out again, with the smell of the pages still on them",
            "nowhere at all, just back and forth, back and forth, in the window, and it was the best ride of all",
        };

        // The tin toys on the drowned toyshop's shelves: "the toy|what it does when it is wound".
        public static readonly string[] Toys =
        {
            "a tin robot|walks to the edge of the shelf, stops, turns its square head to look at you, and says, in a little crackling voice, your name",
            "a drummer boy|beats his drum, and far off in the dark of the shop another drum answers him, and then another, and then all of them",
            "a clockwork mouse|runs off along the shelf and down the leg and away across the floor, and comes back a minute later with a coin in its mouth, and drops it, and stops",
            "a little red bus|drives along the shelf, and stops, and its little tin door opens, and waits, as if for someone to get on, and then shuts again, and it drives on",
            "a spinning top|spins, and spins, and does not slow down, and is spinning still when you put it back, and will be spinning when you come next",
            "a tin fish|swims up off the shelf, wobbling, round your head twice, and back down into its place, as if a tin fish swimming was the most natural thing in the world, which, down here, it is",
            "a monkey with cymbals|claps them together once, very loudly, and every creature in the shop goes still for a moment, and then it grins",
            "a wind-up frog|hops off the shelf and lands on its back and kicks, and kicks, until you turn it over, and then it hops back up on its own",
            "a tin diver|in a little brass helmet, walks off the edge of the shelf and sinks, slowly, to the floor, and walks away into the dark along the bottom, and does not come back",
            "a music box ballerina|turns on her one toe to a tune that is nearly a tune you know, and stops just before the part you remember",
            "a tin lighthouse|turns its little lamp, and the beam goes round the shop, and catches, just for a moment, something standing very still at the end of an aisle",
            "a clockwork bird|in a cage sings three notes, and three more, and a tune, and the tune is the one your mother hummed, or someone's mother",
            "a tin submarine|dives off the shelf and goes straight down, through the floor, as if the floor were water too, and is gone",
            "a walking robot dog|wags its tin tail and follows you to the end of the aisle, and sits, and will not come any further, and watches you go",
            "a carousel|goes round, its little horses going up and down, and its music plays, and someone in the dark laughs, a child, once",
            "a jack-in-the-box|winds, and winds, and plays its tune, all of it, to the end, and does not jump out, and you open it, and it is empty",
        };
        public static string Toy(int i) { string s = Toys[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Does(int i) { string s = Toys[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ShelfDef);
            if (def == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.toyshopClosed && fin.toysWound.Count >= Toys.Length) { Closing(map, fin); return; }
            Horse(map, mem);
            DollsHouse(map, mem);
            Picked(map, mem);
            JackInTheBox(map, mem);
            Nutcracker(map, mem);
            Escort(map, mem);
            Arcade(map, mem);
            ClawMachine(map, mem);
            Marbles(map, mem);
            Puppet(map, mem);
            try { SpinningTop(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] PitToyshop.SpinningTop: " + e, 81237580); }
            List<Thing> shelves = map.listerThings.ThingsOfDef(def);
            if (shelves.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Thing key = null;
                if (mem.toyWound.Contains(p.thingIDNumber) && (key = WindingKey(p)) == null) continue;      // one more toy with a winding key (round 1561)
                Thing s = Near(shelves, p.Position, Reach);
                if (s == null) { mem.shelfNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.shelfNear.TryGetValue(p.thingIDNumber, out n);
                mem.shelfNear[p.thingIDNumber] = ++n;
                if (n < ShelfLooks) { MoteMaker.ThrowText(s.DrawPos, map, "*tick, tick*", 3f); continue; }
                mem.shelfNear.Remove(p.thingIDNumber);
                if (key != null)
                {
                    Thing one = key.stackCount > 1 ? key.SplitOff(1) : key;
                    if (one != null && !one.Destroyed) one.Destroy();
                }
                else mem.toyWound.Add(p.thingIDNumber);
                Wind(p, s, map, key != null);
            }
        }

        // ---------------------------------------------------------------- winding a toy (round 820)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Toys.Length; i++) if (log == null || !log.toysWound.Contains(Toy(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Toys.Length);
        }

        static void Wind(Pawn p, Thing shelf, Map map, bool keyed)
        {
            int t = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.toysWound.Contains(Toy(t));
            if (isNew) log.toysWound.Add(Toy(t));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(ToyJoy, JoyKindDefOf.Meditative);
            PitThoughts.Give(p, "OS_PitThought_WoundAToy");
            if (t == 2)
            {
                Thing coin = ThingMaker.MakeThing(ThingDefOf.Silver);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(coin)) GenPlace.TryPlaceThing(coin, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            MoteMaker.ThrowText(shelf.DrawPos, map, "*whirr*", 4f);
            Messages.Message(p.LabelShort + " took down " + Toy(t) + " from a shelf in the drowned toyshop and wound it" + (keyed ? " with the winding key the spinning top phalarope brought up from between the boards, which fitted, and turned, and stayed in it" : "") + ", the key stiff and then easy, and put it down, and it " + Does(t) + "." + (isNew ? " (" + log.toysWound.Count + " of " + Toys.Length + " toys wound.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- a spin of the top (round 1561)
        public const string TopDef = "Fish_Pit_SpinningTopSnail", WindingKeyDef = "OS_PitWindingKey";
        public const float TopWatch = 8f, KeyChance = 0.6f;
        public const int TopLooks = 2;

        static void SpinningTop(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> tops = PitLido.Alive(map, TopDef);
            if (tops.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                int id = p.thingIDNumber;
                if (p.Downed || mem.topWatched.Contains(id)) continue;
                Pawn b = null;
                if (p.pather == null || !p.pather.Moving)
                    foreach (Pawn t in tops)
                        if (t.Position.InHorDistOf(p.Position, TopWatch) && GenSight.LineOfSight(p.Position, t.Position, map)) { b = t; break; }
                if (b == null) { mem.topNear.Remove(id); continue; }
                int n;
                mem.topNear.TryGetValue(id, out n);
                mem.topNear[id] = ++n;
                if (n < TopLooks) { MoteMaker.ThrowText(b.DrawPos, map, "*hmmmm*", 3f); continue; }
                mem.topNear.Remove(id);
                mem.topWatched.Add(id);
                Spun(p, b, map);
            }
        }

        static void Spun(Pawn p, Pawn bird, Map map)
        {
            ThingDef kd = DefDatabase<ThingDef>.GetNamedSilentFail(WindingKeyDef);
            bool key = kd != null && Rand.Chance(KeyChance);
            Thing t = ThingMaker.MakeThing(key ? kd : ThingDefOf.Silver);
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
            if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(ToyJoy, JoyKindDefOf.Meditative);
            PitThoughts.Give(p, "OS_PitThought_SpinningTop");
            MoteMaker.ThrowText(bird.DrawPos, map, "*hmmmmmm*", 4f);
            MoteMaker.ThrowText(p.DrawPos, map, key ? "*a key*" : "*a penny*", 4f);
            Messages.Message(p.LabelShort + " stood still so long in the drowned toyshop that a spinning top phalarope stopped keeping away from them, and came spinning out across the boards to them like a top let go, humming, and went round their feet three times, and wobbled, and righted itself, and spun off again. Its little whirlpool had lifted something out of the cracks between the boards, something that fell down there long ago, and left it at their feet: "
                + (key ? "a winding key, small and brass, the kind that fits a tin toy. With it " + p.LabelShort + " can wind another tin toy after their own." : "a penny, someone's change, green with the water. It will do for the arcade.")
                + " " + p.LabelShort + " picked it up.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing WindingKey(Pawn p)
        {
            if (p.inventory == null) return null;
            foreach (Thing t in p.inventory.innerContainer) if (t.def.defName == WindingKeyDef) return t;
            return null;
        }

        // ---------------------------------------------------------------- the rocking horse (round 821)
        static void Horse(Map map, PitMapMemory mem)
        {
            ThingDef hd = DefDatabase<ThingDef>.GetNamedSilentFail(HorseDef);
            if (hd == null) return;
            if (!mem.horsePlaced)
            {
                mem.horsePlaced = true;
                if (map.listerThings.ThingsOfDef(hd).Count > 0) return;          // already in the window (PitLayouts.ToyshopLayout)
                for (int tries = 0; tries < 400; tries++)
                {
                    IntVec3 c = CellFinder.RandomCell(map);
                    if (!c.Standable(map) || c.GetEdifice(map) != null || c.GetFirstItem(map) != null || !ByWall(c, map)) continue;
                    GenSpawn.Spawn(hd, c, map);
                    break;
                }
                return;
            }
            List<Thing> horses = map.listerThings.ThingsOfDef(hd);
            if (horses.Count == 0) return;
            if (Rand.Chance(0.05f)) MoteMaker.ThrowText(horses[0].DrawPos, map, "*creak... creak...*", 3f);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.horseRidden.Contains(p.thingIDNumber)) continue;
                Thing h = Near(horses, p.Position, Reach);
                if (h == null) { mem.horseNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.horseNear.TryGetValue(p.thingIDNumber, out n);
                mem.horseNear[p.thingIDNumber] = ++n;
                if (n < HorseLooks) continue;
                mem.horseNear.Remove(p.thingIDNumber);
                mem.horseRidden.Add(p.thingIDNumber);
                Ride(p, h, map);
            }
        }

        static void Ride(Pawn p, Thing horse, Map map)
        {
            string where = Rides.RandomElement();
            bool older = Rand.Bool;
            string age = "";
            if (p.ageTracker != null)
            {
                if (older) { p.ageTracker.AgeBiologicalTicks += AgeShift; age = " a day older"; }
                else if (p.ageTracker.AgeBiologicalTicks > AgeShift * 2) { p.ageTracker.AgeBiologicalTicks -= AgeShift; age = " a day younger"; }
            }
            if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(ToyJoy, JoyKindDefOf.Meditative);
            PitThoughts.Give(p, "OS_PitThought_RockingHorse");
            MoteMaker.ThrowText(horse.DrawPos, map, "*giddy-up*", 4f);
            Messages.Message(p.LabelShort + " climbed up onto the rocking horse in the drowned toyshop's window, far too big for it, and it rocked, and rocked, and went: " + where + ". And came back, and stopped, and " + p.LabelShort + " got down" + (age.Length > 0 ? "," + age + " than when they got on" : "") + ".", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- closing time (round 829)
        static void Closing(Map map, PitLog log)
        {
            Pawn by = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) { by = p; break; }
            if (by == null) return;
            log.toyshopClosed = true;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && f.InMentalState && f.MentalState != null) f.MentalState.RecoverFromState();
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_ClosingTime", c.Map == map ? 1 : 0);
            ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(ShelfDef);
            if (sd != null) foreach (Thing s in map.listerThings.ThingsOfDef(sd)) MoteMaker.ThrowText(s.DrawPos, map, "*tick... tick...... tick*", 6f);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(MusicBoxDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            Find.LetterStack.ReceiveLetter("Closing time", "Every toy on every shelf of the drowned toyshop, " + col + " has taken down and wound now, all sixteen of them, and watched each one do the thing no toy does.\n\nAnd then, from the back of the shop, a bell rang, the little bell over a shop door, though no door had opened, and down the stairs at the back came the toymaker. A hermit crab, very old, as big as a diver, and the shell it wore was a dolls' house, an old one, with a little chimney, and all its windows dark. It came down slowly, and went along the shelves, and touched every toy once with one claw, and every toy wound down, and slowed, and stopped. The robot. The drummer. The tops. The rocking horse in the window rocked once more, and was still.\n\nIt stopped by " + by.LabelShort + ", and took from a shelf a little walnut music box, and wound it, and gave it to them, and turned the sign on the door round. CLOSED.\n\nAt home, of an evening, the music box plays in its room, a tune that is nearly one you know, and nobody ever has to wind it.\n\nIt is closing time. Nothing in the drowned toyshop will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.toyshopClosed;
        }

        // ---------------------------------------------------------------- marbles (round 828)
        static void Marbles(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> jellies = PitLido.Alive(map, MarbleDef);
            if (jellies.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.marbled.Contains(p.thingIDNumber)) continue;
                Pawn m = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(p.Position, MarbleReach)) { m = jellies[i]; break; }
                if (m == null) continue;
                mem.marbled.Add(p.thingIDNumber);
                if (Rand.Chance(SlipChance))
                {
                    try { if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(SlipStun, m, false, false); } catch { }
                    PitThoughts.Give(p, "OS_PitThought_Marbles", 1);
                    MoteMaker.ThrowText(p.DrawPos, map, "*whoops*", 4f);
                    Messages.Message(p.LabelShort + " stepped among the marble volvoxes rolling about the drowned toyshop's floor, and they rolled, and " + p.LabelShort + "'s feet went out from under them, and down they went, among the marbles, clicking.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(LuckyMarbleDef);
                if (td != null)
                {
                    Thing t = ThingMaker.MakeThing(td);
                    if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                }
                PitThoughts.Give(p, "OS_PitThought_Marbles", 0);
                MoteMaker.ThrowText(p.DrawPos, map, "*a marble*", 4f);
                Messages.Message(p.LabelShort + " stepped carefully among the marble volvoxes rolling about the drowned toyshop's floor, and bent down among them, and came up with a marble, a real one, glass, a twist of red and yellow and blue in it. A lucky one; you can tell. Whoever carries it will not be startled by anything in here.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public static bool Lucky(Pawn p)
        {
            if (p == null || p.inventory == null) return false;
            foreach (Thing t in p.inventory.innerContainer) if (t.def.defName == LuckyMarbleDef) return true;
            return false;
        }

        // ---------------------------------------------------------------- the penny arcade (round 827)
        static void Arcade(Map map, PitMapMemory mem)
        {
            ThingDef fd = DefDatabase<ThingDef>.GetNamedSilentFail(FortuneDef);
            if (fd == null) return;
            if (!mem.fortunePlaced)
            {
                mem.fortunePlaced = true;
                for (int tries = 0; tries < 400; tries++)
                {
                    IntVec3 c = CellFinder.RandomCell(map);
                    if (!c.Standable(map) || c.GetEdifice(map) != null || c.GetFirstItem(map) != null || !ByWall(c, map)) continue;
                    GenSpawn.Spawn(fd, c, map);
                    break;
                }
                return;
            }
            List<Thing> machines = map.listerThings.ThingsOfDef(fd);
            if (machines.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.fortuneTold.Contains(p.thingIDNumber)) continue;
                Thing m = Near(machines, p.Position, Reach);
                if (m == null) { mem.fortuneNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.fortuneNear.TryGetValue(p.thingIDNumber, out n);
                mem.fortuneNear[p.thingIDNumber] = ++n;
                if (n < FortuneLooks) continue;
                mem.fortuneNear.Remove(p.thingIDNumber);
                string paid = Spend(p);
                if (paid == null) { MoteMaker.ThrowText(m.DrawPos, map, "*a penny, please*", 3f); continue; }
                mem.fortuneTold.Add(p.thingIDNumber);
                Tell(p, m, map, paid);
            }
        }

        static void Tell(Pawn p, Thing machine, Map map, string paid)
        {
            bool ticket = paid != Coin;
            var home = new List<Pawn>();
            foreach (Map m in Find.Maps)
            {
                if (m == map || !m.IsPlayerHome) continue;
                foreach (Pawn c in m.mapPawns.FreeColonistsSpawned) home.Add(c);
            }
            Pawn who = home.Count > 0 && Rand.Chance(0.7f) ? home.RandomElement() : p;
            int f = Rand.Range(0, ticket ? OminousFrom : Fortunes.Length);      // a ticket admits one: never an ominous card (round 1548)
            bool ominous = f >= OminousFrom;
            string card = string.Format(Fortunes[f], who.LabelShort.ToUpper());
            PitThoughts.Give(p, "OS_PitThought_ArcadeFortune", ominous ? 1 : 0);
            MoteMaker.ThrowText(machine.DrawPos, map, "*whirr, click*", 4f);
            Messages.Message(p.LabelShort + " put " + paid + " in the fortune machine at the back of the drowned toyshop, and the lights round the sign came on, and the brass octopus in the glass case woke, and turned its head to look at them, and shuffled its cards with all its arms, and dealt one into the chute" + (ticket ? ", choosing it carefully, as if a ticket deserved better than a penny" : "") + ". It said: " + card + ".", new LookTargets(p), ominous ? MessageTypeDefOf.NeutralEvent : MessageTypeDefOf.PositiveEvent, false);
        }

        // A coin from a diver's pocket into a machine, or failing that a ticket, which admits one (round 1548): what went
        // in the slot (Coin, or one of Tickets' phrases), or null if they have neither.
        public const string Coin = "a coin";
        static readonly string[] Tickets =
        {
            "OS_PitFairTicket|a little red fair ticket, ADMIT ONE,",
            "OS_PitTicketStub|a lost property ticket stub, its number still stamped on it,",
            "OS_PitPlatformTicket|a platform ticket from the drowned station, buff with a green stripe,",
            "OS_PitCinemaTicket|a torn cinema ticket stub from the drowned picture house, ADMIT ONE,",   // round 1565 (PitCinema)
        };

        static string Spend(Pawn p)
        {
            if (p.inventory == null) return null;
            Thing coin = null;
            string what = null;
            foreach (Thing t in p.inventory.innerContainer) if (t.def == ThingDefOf.Silver) { coin = t; what = Coin; break; }
            for (int i = 0; i < Tickets.Length && coin == null; i++)
            {
                int k = Tickets[i].IndexOf('|');
                string def = Tickets[i].Substring(0, k);
                foreach (Thing t in p.inventory.innerContainer) if (t.def.defName == def) { coin = t; what = Tickets[i].Substring(k + 1); break; }
            }
            if (coin == null) return null;
            Thing one = coin.stackCount > 1 ? coin.SplitOff(1) : coin;
            if (one != null && !one.Destroyed) one.Destroy();
            if (what != Coin) MoteMaker.ThrowText(p.DrawPos, p.Map, "*admit one*", 3f);
            return what;
        }

        // ---------------------------------------------------------------- the puppet's strings (round 1492)
        public const string PuppetDef = "Fish_Pit_PuppetCuttle";
        public const float PuppetReach = 4f, PuppetLost = 12f;
        public const int PuppetTicks = 2500, PuppetGrace = 500, PuppetFreeze = 600;

        static void Puppet(Map map, PitMapMemory mem)
        {
            int now = Find.TickManager.TicksGame;
            bool night = PitBiomes.NightNow();
            List<Pawn> puppets = PitLido.Alive(map, PuppetDef);
            if (mem.puppetOn.Count > 0)
            {
                var done = new List<int>();
                foreach (KeyValuePair<int, int> kv in mem.puppetOn)
                {
                    Pawn p = null, c = null;
                    foreach (Pawn d in map.mapPawns.FreeColonistsSpawned) if (d.thingIDNumber == kv.Key) { p = d; break; }
                    foreach (Pawn f in puppets) if (f.thingIDNumber == kv.Value) { c = f; break; }
                    int since;
                    mem.puppetSince.TryGetValue(kv.Key, out since);
                    if (p == null || c == null || p.Downed || !night || !c.Position.InHorDistOf(p.Position, PuppetLost)) { done.Add(kv.Key); continue; }
                    if (now - since >= PuppetGrace && Facing(p, c, map)) { done.Add(kv.Key); Caught(p, c, map); continue; }
                    if (now - since >= PuppetTicks) { done.Add(kv.Key); Lifted(p, c, map); continue; }
                    Follow(p, c, map);
                }
                foreach (int k in done) { mem.puppetOn.Remove(k); mem.puppetSince.Remove(k); }
            }
            if (!night || puppets.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.puppeted.Contains(p.thingIDNumber)) continue;
                Pawn c = null;
                foreach (Pawn f in puppets)
                {
                    if (mem.puppetOn.ContainsValue(f.thingIDNumber) || !f.Position.InHorDistOf(p.Position, PuppetReach) || Facing(p, f, map)) continue;
                    c = f; break;
                }
                if (c == null) continue;
                mem.puppeted.Add(p.thingIDNumber);
                mem.puppetOn[p.thingIDNumber] = c.thingIDNumber;
                mem.puppetSince[p.thingIDNumber] = now;
                Follow(p, c, map);
                MoteMaker.ThrowText(c.DrawPos, map, "*jerk... jerk*", 3f);
                Messages.Message("Behind " + p.LabelShort + " in the dark of the drowned toyshop, a step behind, a puppet chameleon has begun to walk the way " + p.LabelShort + " walks, in little jerks, and to stop when they stop, its strings going up out of sight. " + p.LabelShort + " has not noticed. If they turned round, they would.", new LookTargets(c), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // Whether the diver is facing the creature, and can see it.
        static bool Facing(Pawn p, Pawn c, Map map)
        {
            IntVec3 d = c.Position - p.Position;
            if (d.x == 0 && d.z == 0) return false;
            Rot4 toward = Math.Abs(d.x) > Math.Abs(d.z) ? (d.x > 0 ? Rot4.East : Rot4.West) : (d.z > 0 ? Rot4.North : Rot4.South);
            return p.Rotation == toward && GenSight.LineOfSight(p.Position, c.Position, map);
        }

        // The chameleon goes to the cell just behind the diver, the way they are not facing.
        static void Follow(Pawn p, Pawn c, Map map)
        {
            if (c.jobs == null) return;
            IntVec3 to = p.Position - p.Rotation.FacingCell;
            if (!to.InBounds(map) || !to.Standable(map)) to = CellFinder.RandomClosewalkCellNear(p.Position, map, 1);
            if (!to.IsValid || to == c.Position) return;
            if (c.CurJob != null && c.CurJob.def == JobDefOf.Goto && c.CurJob.targetA.Cell == to) return;
            if (!c.CanReach(to, PathEndMode.OnCell, Danger.Deadly)) return;
            Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
            job.locomotionUrgency = LocomotionUrgency.Jog;
            c.jobs.StartJob(job, JobCondition.InterruptForced);
            if (Rand.Chance(0.15f)) MoteMaker.ThrowText(c.DrawPos, map, p.pather != null && p.pather.Moving ? "*step... step*" : "*does what " + p.LabelShort + " does*", 2f);
        }

        static void Caught(Pawn p, Pawn c, Map map)
        {
            try { if (c.stances != null && c.stances.stunner != null) c.stances.stunner.StunFor(PuppetFreeze, p, false, false); } catch { }
            if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(ToyJoy, JoyKindDefOf.Meditative);
            PitThoughts.Give(p, "OS_PitThought_Puppet", 0);
            MoteMaker.ThrowText(c.DrawPos, map, "*freezes, one foot up*", 4f);
            Messages.Message(p.LabelShort + " turned round in the drowned toyshop, and right behind them, close enough to touch, was a puppet chameleon, pink striped blue, with one foot up, in the middle of doing exactly what " + p.LabelShort + " was doing. It froze, the way a toy does when you look at it, and the strings above it went slack. It looked at " + p.LabelShort + " with one eye, and then the other, and they both pretended nothing had happened.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Lifted(Pawn p, Pawn c, Map map)
        {
            PitThoughts.Give(p, "OS_PitThought_Puppet", 1);
            MoteMaker.ThrowText(c.DrawPos, map, "*lifted*", 3f);
            Messages.Message("For an hour a puppet chameleon walked a step behind " + p.LabelShort + " in the drowned toyshop, in little jerks, doing what they did, and " + p.LabelShort + " never once turned round. Then its strings drew up, somewhere above in the dark, and it was lifted off its feet a little, and set down, and walked off the other way.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- the claw machine (round 1491)
        public const string ClawDef = "OS_PitFeature_ClawMachine";
        public const int ClawLooks = 2, ClawGoes = 3;
        public const float ClawChance = 0.25f;

        // What comes down the chute when the claw holds: "defName|what it is", things from the strata above.
        public static readonly string[] ClawPrizes =
        {
            "OS_PitRattle|a rattle box from the drowned nursery, pink and hard, which rattled all the way down",
            "OS_PitGoldfish|a goldfish in a knotted bag from the drowned fairground, going round and round, none the worse",
            "OS_PitSouvenirGlobe|a snow globe from the drowned train, still snowing from the fall",
            "OS_PitFairTicket|a strip of little red tickets from the drowned fairground, ADMIT ONE, ADMIT ONE",
            "OS_PitLollipop|a barber's lollipop, red and white, in its cellophane, from the drowned barber's",
        };

        // What the claw does instead, nearly every time.
        static readonly string[] ClawMisses =
        {
            "the claw came down and closed on a tin robot, and lifted it, and at the very top opened, gently, as claws do, and the robot fell back among the others",
            "the claw came down and closed on nothing, and went back up, and over to the chute, and opened, very carefully, on nothing",
            "the claw came down and touched a little red bus, and seemed to think about it, and went back up",
            "the claw caught a teddy by one ear and carried it nearly all the way, and let go just over the edge of the chute, where it sat, looking out at them",
            "the claw would not come down at all, and hung there on its chain, swinging a little, until the time ran out",
            "the claw came down and closed on a wind-up frog, which kicked, and kicked, until it was let go",
        };

        static void ClawMachine(Map map, PitMapMemory mem)
        {
            ThingDef cd = DefDatabase<ThingDef>.GetNamedSilentFail(ClawDef);
            if (cd == null) return;
            if (!mem.clawPlaced)
            {
                mem.clawPlaced = true;
                IntVec3 at = IntVec3.Invalid;
                ThingDef fd = DefDatabase<ThingDef>.GetNamedSilentFail(FortuneDef);
                List<Thing> fortunes = fd != null ? map.listerThings.ThingsOfDef(fd) : null;
                if (fortunes != null && fortunes.Count > 0)
                {
                    IntVec3 f = fortunes[0].Position;
                    foreach (IntVec3 c in GenRadial.RadialCellsAround(f, 3f, false))
                        if (c.InBounds(map) && c.DistanceTo(f) >= 2f && Free(c, map) && ByWall(c, map)) { at = c; break; }
                }
                for (int tries = 0; tries < 400 && !at.IsValid; tries++)
                {
                    IntVec3 c = CellFinder.RandomCell(map);
                    if (Free(c, map) && ByWall(c, map)) at = c;
                }
                if (at.IsValid) GenSpawn.Spawn(cd, at, map);
                return;
            }
            List<Thing> claws = map.listerThings.ThingsOfDef(cd);
            if (claws.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                int id = p.thingIDNumber;
                if (p.Downed || mem.clawWon.Contains(id)) continue;
                int goes;
                mem.clawGoes.TryGetValue(id, out goes);
                if (goes >= ClawGoes) continue;
                Thing m = Near(claws, p.Position, Reach);
                if (m == null) { mem.clawNear.Remove(id); continue; }
                int n;
                mem.clawNear.TryGetValue(id, out n);
                mem.clawNear[id] = ++n;
                if (n < ClawLooks) continue;
                mem.clawNear.Remove(id);
                string paid = Spend(p);
                if (paid == null) { MoteMaker.ThrowText(m.DrawPos, map, "*a penny a go*", 3f); continue; }
                mem.clawGoes[id] = ++goes;
                Grab(p, m, map, mem, goes, paid);
            }
        }

        static void Grab(Pawn p, Thing machine, Map map, PitMapMemory mem, int go, string paid)
        {
            string start = p.LabelShort + " put " + paid + " in the claw machine beside the fortune machine in the drowned toyshop, and the little lights went round, and they took hold of the brass handle, and ";
            Thing prize = null;
            string what = null;
            if (Rand.Chance(ClawChance))
            {
                string s = ClawPrizes[Rand.Range(0, ClawPrizes.Length)];
                int k = s.IndexOf('|');
                ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(s.Substring(0, k));
                if (td != null)
                {
                    prize = ThingMaker.MakeThing(td);
                    what = s.Substring(k + 1);
                    if (td.defName == "OS_PitFairTicket") prize.stackCount = Rand.RangeInclusive(2, 4);
                    CompPitGoldfish g = prize.TryGetComp<CompPitGoldfish>();
                    if (g != null) { g.wonTick = Find.TickManager.TicksGame; g.winner = p.LabelShort; g.name = CompPitGoldfish.Names[Rand.Range(0, CompPitGoldfish.Names.Length)]; }
                    CompPitSouvenir sv = prize.TryGetComp<CompPitSouvenir>();
                    if (sv != null) sv.place = PitStation.Place();
                }
            }
            if (prize == null)
            {
                bool last = go >= ClawGoes;
                if (last) PitThoughts.Give(p, "OS_PitThought_ClawMachine", 1);
                MoteMaker.ThrowText(machine.DrawPos, map, "*so nearly*", 3f);
                Messages.Message(start + ClawMisses[Rand.Range(0, ClawMisses.Length)] + "." + (last ? " That was " + p.LabelShort + "'s last go." : ""), new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            mem.clawWon.Add(p.thingIDNumber);
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(prize)) GenPlace.TryPlaceThing(prize, p.PositionHeld, map, ThingPlaceMode.Near);
            PitThoughts.Give(p, "OS_PitThought_ClawMachine", 0);
            MoteMaker.ThrowText(machine.DrawPos, map, "*clunk*", 5f);
            Messages.Message(start + "the claw came down, and closed, and held, and went up, and swung over to the chute, and opened, and down the chute came " + what + ". It was not one of the toys in the case. " + p.LabelShort + " has it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static bool Free(IntVec3 c, Map map)
        {
            return c.InBounds(map) && c.Standable(map) && c.GetEdifice(map) == null && c.GetFirstItem(map) == null;
        }

        // ---------------------------------------------------------------- an escort (round 826)
        static void Escort(Map map, PitMapMemory mem)
        {
            int now = Find.TickManager.TicksGame;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                int until;
                if (mem.escorted.TryGetValue(p.thingIDNumber, out until) && now < until && Rand.Chance(0.05f))
                    MoteMaker.ThrowText(p.DrawPos, map, "*left, right, left*", 2f);
            }
            if (PitBiomes.NightNow()) return;
            List<Pawn> soldiers = PitLido.Alive(map, SoldierDef);
            if (soldiers.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.escortGiven.Contains(p.thingIDNumber)) continue;
                Pawn s = null;
                for (int i = 0; i < soldiers.Count; i++) if (soldiers[i].Position.InHorDistOf(p.Position, SoldierReach)) { s = soldiers[i]; break; }
                if (s == null) continue;
                mem.escortGiven.Add(p.thingIDNumber);
                mem.escorted[p.thingIDNumber] = now + EscortTicks;
                int n = 0;
                foreach (Pawn o in soldiers) if (o.Position.InHorDistOf(s.Position, 8f)) n++;
                PitThoughts.Give(p, "OS_PitThought_Escorted");
                MoteMaker.ThrowText(s.DrawPos, map, "*salutes*", 4f);
                Messages.Message("A tin soldier ant on the drowned toyshop's floor stopped in front of " + p.LabelShort + ", stiffly, and raised one red foreleg in a salute, and turned about, and " + (n > 1 ? "the " + n + " of them fell in behind " + p.LabelShort + " in a line" : "it fell in behind " + p.LabelShort) + ", marching. For an hour " + p.LabelShort + " has an escort, and nothing in here will start after them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public static bool Escorted(Pawn d, Map map)
        {
            if (d == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            return mem != null && mem.escorted.TryGetValue(d.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        // ---------------------------------------------------------------- a nut for the nutcracker (round 825)
        static Thing Nut(Pawn p)
        {
            if (p.inventory == null) return null;
            Thing best = null;
            foreach (Thing t in p.inventory.innerContainer)
            {
                if (t.def.defName == SunflowerSeedsDef) return t;
                if (best == null && t.def.ingestible != null && (t.def.ingestible.foodType & (FoodTypeFlags.VegetableOrFruit | FoodTypeFlags.Seed)) != 0) best = t;
            }
            return best;
        }

        static void Nutcracker(Map map, PitMapMemory mem)
        {
            List<Pawn> sharks = PitLido.Alive(map, NutcrackerDef);
            if (sharks.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            foreach (Pawn s in sharks)
            {
                int until;
                if (mem.nutcracking.TryGetValue(s.thingIDNumber, out until) && now < until) continue;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Downed || !p.Position.InHorDistOf(s.Position, NutReach)) continue;
                    Thing nut = Nut(p);
                    if (nut == null) continue;
                    string what = nut.def.label;
                    Thing one = nut.SplitOff(1);
                    if (one != null && !one.Destroyed) one.Destroy();
                    mem.nutcracking[s.thingIDNumber] = now + CrackTicks;
                    if (s.InMentalState && s.MentalState != null) s.MentalState.RecoverFromState();
                    bool first = !mem.nutFed.Contains(p.thingIDNumber);
                    if (first) { mem.nutFed.Add(p.thingIDNumber); PitThoughts.Give(p, "OS_PitThought_FedTheNutcracker"); }
                    MoteMaker.ThrowText(s.DrawPos, map, "*CRACK*", 5f);
                    if (first) Messages.Message(p.LabelShort + " held out a bit of " + what + " to the nutcracker hyena in the drowned toyshop, and it stopped, and opened its great jaw, stiffly, all the way, like the toy does, and " + p.LabelShort + " put it in, and the jaw came down: CRACK. The hyena is cracking it, very carefully, and will not hunt anyone for an hour.", new LookTargets(s), MessageTypeDefOf.PositiveEvent, false);
                    break;
                }
            }
        }

        public static bool Cracking(FishPawn f, Map map)
        {
            if (f == null || map == null || f.Fish == null || f.Fish.defName != NutcrackerDef) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            if (mem == null || !mem.nutcracking.TryGetValue(f.thingIDNumber, out until) || Find.TickManager.TicksGame >= until) return false;
            if (Rand.Chance(0.1f)) MoteMaker.ThrowText(f.DrawPos, map, "*crack*", 2f);
            return true;
        }

        // ---------------------------------------------------------------- jack-in-the-box (round 824)
        static void JackInTheBox(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> jacks = PitLido.Alive(map, JackDef);
            if (jacks.Count == 0) return;
            foreach (Pawn j in jacks)
            {
                if (mem.jackSprung.Contains(j.thingIDNumber)) continue;
                Pawn p = null;
                foreach (Pawn d in map.mapPawns.FreeColonistsSpawned) if (!d.Downed && d.Position.InHorDistOf(j.Position, JackReach)) { p = d; break; }
                if (p == null) continue;
                mem.jackSprung.Add(j.thingIDNumber);
                if (Lucky(p))
                {
                    MoteMaker.ThrowText(j.DrawPos, map, "*boing?*", 4f);
                    Messages.Message("A jack-in-the-box meerkat sprang up bolt upright out of a crack in the drowned toyshop's floor, right in " + p.LabelShort + "'s face, paws up, and " + p.LabelShort + ", who had a lucky marble in their pocket, only said \"oh, hello\". The meerkat, put out, sank back down into the crack without a sound. Nothing heard a thing.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                    continue;
                }
                try { if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(JackStun, j, false, false); } catch { }
                PitThoughts.Give(p, "OS_PitThought_JackInTheBox");
                MoteMaker.ThrowText(j.DrawPos, map, "*BOING!*", 5f);
                int came = 0;
                foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
                {
                    FishPawn f = a as FishPawn;
                    if (f == null || f.Dead || f.Downed || f.InMentalState || f.Fish == null || Array.IndexOf(PitCreatures.Hunters, f.Fish.defName) < 0) continue;
                    if (!f.Position.InHorDistOf(p.Position, JackHeard)) continue;
                    MoteMaker.ThrowText(f.DrawPos, map, "*?*", 3f);
                    if (!Rand.Chance(JackTurnChance)) continue;
                    if (f.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, true, transitionSilently: true)) came++;
                }
                Messages.Message(p.LabelShort + " stepped over a crack in the drowned toyshop's floor in the dark, and out of it, all at once, bolt upright, paws up, shrieking, sprang a jack-in-the-box meerkat, right in their face. " + p.LabelShort + " froze." + (came > 0 ? " Everything in the shop heard it. " + (came == 1 ? "Something" : came + " things") + " in the dark turned round, and is coming." : ""), new LookTargets(p), came > 0 ? MessageTypeDefOf.ThreatSmall : MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---------------------------------------------------------------- picked (round 823)
        static void Picked(Map map, PitMapMemory mem)
        {
            if (mem.teddyPicked) return;
            List<Pawn> seals = PitLido.Alive(map, SealDef);
            if (seals.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Pawn s = null;
                for (int i = 0; i < seals.Count; i++) if (seals[i].Position.InHorDistOf(p.Position, TeddyReach)) { s = seals[i]; break; }
                if (s == null) continue;
                mem.teddyPicked = true;
                ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(TeddyDef);
                if (td != null)
                {
                    Thing t = ThingMaker.MakeThing(td);
                    Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                    if (p.inventory == null || !p.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, p.PositionHeld, map, ThingPlaceMode.Near);
                }
                PitThoughts.Give(p, "OS_PitThought_Picked");
                MoteMaker.ThrowText(s.DrawPos, map, "*pick me*", 4f);
                Messages.Message("The teddy koala was sitting on the bottom shelf of the drowned toyshop, waiting, the way the bears in shops wait, and " + p.LabelShort + " reached out and picked it. It did not come; it is far too big, and it belongs here. But it looked at them for a long time with its soft brown face, and when it shuffled off the shelf there was a teddy bear sitting where it had been, an old one, worn on the tummy, with a red bow. " + p.LabelShort + " has it. At home, whoever sleeps in its room will sleep soundly.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the dolls' house (round 822)
        static void DollsHouse(Map map, PitMapMemory mem)
        {
            ThingDef dd = DefDatabase<ThingDef>.GetNamedSilentFail(DollsDef);
            if (dd == null) return;
            if (!mem.dollsPlaced)
            {
                mem.dollsPlaced = true;
                for (int tries = 0; tries < 400; tries++)
                {
                    IntVec3 c = CellFinder.RandomCell(map);
                    if (!c.Standable(map) || c.GetEdifice(map) != null || c.GetFirstItem(map) != null || !ByWall(c, map)) continue;
                    GenSpawn.Spawn(dd, c, map);
                    break;
                }
                return;
            }
            List<Thing> houses = map.listerThings.ThingsOfDef(dd);
            if (houses.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.dollsLooked.Contains(p.thingIDNumber)) continue;
                Thing h = Near(houses, p.Position, Reach);
                if (h == null) { mem.dollsNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.dollsNear.TryGetValue(p.thingIDNumber, out n);
                mem.dollsNear[p.thingIDNumber] = ++n;
                if (n < DollsLooks) { MoteMaker.ThrowText(h.DrawPos, map, "*a light in the window*", 3f); continue; }
                mem.dollsNear.Remove(p.thingIDNumber);
                mem.dollsLooked.Add(p.thingIDNumber);
                LookIn(p, h, map);
            }
        }

        static void LookIn(Pawn p, Thing house, Map map)
        {
            var home = new List<Pawn>();
            foreach (Map m in Find.Maps)
            {
                if (m == map || !m.IsPlayerHome) continue;
                foreach (Pawn c in m.mapPawns.FreeColonistsSpawned) home.Add(c);
            }
            home.Shuffle();
            var seen = new List<string>();
            for (int i = 0; i < home.Count && seen.Count < DollsRooms; i++)
            {
                Pawn c = home[i];
                string room = "a little room";
                try
                {
                    Room r = c.GetRoom();
                    if (r != null && !r.PsychologicallyOutdoors && r.Role != null) room = "a tiny " + r.Role.label;
                    else if (r != null && r.PsychologicallyOutdoors) room = "the tiny garden";
                }
                catch { }
                string doing = "standing very still";
                try { if (c.jobs != null && c.jobs.curDriver != null) { string rep = c.jobs.curDriver.GetReport(); if (!string.IsNullOrEmpty(rep)) doing = rep.TrimEnd('.').ToLower(); } }
                catch { }
                seen.Add("in " + room + ", a tiny " + c.LabelShort + ", " + doing);
            }
            MoteMaker.ThrowText(house.DrawPos, map, "*someone at the window*", 4f);
            if (seen.Count == 0)
            {
                PitThoughts.Give(p, "OS_PitThought_DollsHouse", 1);
                Messages.Message(p.LabelShort + " bent down and looked in at the windows of the dolls' house in the drowned toyshop. The lights were on, and the rooms were the colony's rooms, every one, tiny, perfect, and there was nobody in any of them. Then, at an upstairs window, something small, that was none of you, came and looked out, and waved.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            PitThoughts.Give(p, "OS_PitThought_DollsHouse", 0);
            Messages.Message(p.LabelShort + " bent down and looked in at the windows of the dolls' house in the drowned toyshop, and the rooms were the colony's rooms, tiny, perfect, lit: " + string.Join("; ", seen.ToArray()) + ". And at an upstairs window, something small, that was none of you, came and looked out, and waved.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static bool ByWall(IntVec3 c, Map map)
        {
            for (int i = 0; i < 4; i++)
            {
                IntVec3 n = c + GenAdj.CardinalDirections[i];
                if (n.InBounds(map) && !n.Walkable(map)) return true;
            }
            return false;
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // The teddy from the drowned toyshop at home (round 823): everyone asleep in its room at night sleeps soundly.
    public class Building_PitTeddy : Building
    {
        public const int NightFrom = 22, NightTo = 6;

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int hour = GenLocalDate.HourOfDay(Map);
                if (hour < NightFrom && hour > NightTo) return;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                    if (!p.Awake() && p.GetRoom() == room) PitThoughts.Give(p, "OS_PitThought_SleptWithTeddy");
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the teddy from the drowned toyshop: " + e, 81224174); } catch { } }
        }
    }

    // The toyshop's music box at home (round 829): of an evening it plays in its room, and it never needs winding.
    public class Building_PitToyshopMusicBox : Building
    {
        public const float MusicBoxJoy = 0.025f;

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int hour = GenLocalDate.HourOfDay(Map);
                if (hour < Building_PitHomeChandelier.EveningFrom || hour > Building_PitHomeChandelier.EveningTo) return;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                bool anyone = false;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room || p.needs == null || p.needs.joy == null) continue;
                    p.needs.joy.GainJoy(MusicBoxJoy, JoyKindDefOf.Meditative);
                    anyone = true;
                }
                if (anyone && Rand.Chance(0.2f)) MoteMaker.ThrowText(DrawPos, Map, "*ting, ting-a-ling*", 4f);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the toyshop's music box: " + e, 81224175); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Toys wound in the drowned toyshop: " + (log != null ? log.toysWound.Count : 0) + " of " + PitToyshop.Toys.Length;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
