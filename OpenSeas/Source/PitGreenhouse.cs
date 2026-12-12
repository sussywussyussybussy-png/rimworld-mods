// THE DROWNED GREENHOUSE (round 800), a stratum below the unbottom. A long glasshouse sunk whole: terracotta tiles
// (OS_PitGreenhouseTiles) between raised beds, panes of glass gone green overhead, a garden that has gone on growing
// upward into the water, and down the aisles wooden potting benches (OS_PitFeature_PottingBench) stacked with clay pots,
// a trowel, and seed packets that never rotted. By day potting gophers dig in the pots, greenfly water fleas row in
// clouds along the glass and lucky ladybirds climb the canes eating them; at night hawkmoth bats hang at the glass
// looking up at the colony's lamps, nightshade lorises creep among the beds, and the thorn shrike, the butcher bird,
// hunts the aisles. Very rarely the orchid armadillo lies along the roof and the whole house goes pink.
// Redesign 17 (9 Dec): these were a crab, a jelly, a snail, a squid, a cuttle, a shark and a whale. The defNames stay.
//  - THE SEED PACKETS (round 800). Every potting bench has seed packets on it. A diver who stands at a bench (within
//    Reach) BenchLooks looks takes a packet, once a dive each (packetTaken): one of Seeds, one the colony has not got
//    yet if there is one (PitLog.seedPackets keeps those). They learn PacketXp Plants and have "a seed packet"
//    (OS_PitThought_SeedPacket, +2); a new packet for the colony says so.
//  - THE GARDENER'S SHED (round 801). At the start of a dive the gardener's shed (OS_PitFeature_GardenShed) stands
//    on an open cell by a wall at the far end (shedPlaced). A diver who stands at it KnockLooks looks knocks, once a
//    dive (shedKnocked): the door opens a crack, and a voice inside that nobody sees gives them a piece of Advice (one
//    the colony has not heard if any; PitLog.shedAdvice): "advice from the shed" (OS_PitThought_ShedAdvice, +2) and
//    AdviceXp Plants. At night the shed's window is lit, and nothing hunts a diver within ShedLight cells of it
//    (PitGreenhouse.ByTheShed, a per-pair skip in PitHunt).
//  - THE SEED TRAY (round 802). The colony's first seed packet brings a seed tray home (OS_PitSeedTray,
//    Building_PitSeedTray, given minified to the diver with a letter; PitLog.seedTray). At home, every SproutDays, at
//    SproutHour, the next packet the colony has that has not come up yet comes up in it (PitLog.seedsSprouted): a
//    message saying what it does (Sprout), a small harvest of berries (Harvest), and everyone in its room has
//    "something came up" (OS_PitThought_SomethingCameUp, +2). ErrorOnce 81224166.
//  - IN THE PINK (round 803). While the orchid armadillo, the rare, lives on the layer it lies along the glass roof and
//    the whole house goes pink with the light through it: every hunter sees PinkSight as far (PitGreenhouse.Pink, in
//    PitHunt beside the lighthouse fog). The first time in a dive (pinkSeen) every diver on the layer has "in the pink"
//    (OS_PitThought_InThePink, +3), and a message.
//  - THE SUNFLOWERS (round 804). At the start of a dive Sunflowers tall sunflowers (OS_PitFeature_Sunflower) stand
//    about the greenhouse on open cells (sunflowersUp). Whenever anything on the layer starts hunting, the first time
//    for each hunter in a dive (sunflowerTurned), every sunflower turns at once to face it ("*turns*"), with a warning
//    that names it and shows where it is. A diver within SunflowerReach of a sunflower when it turns has "the
//    sunflowers turned" (OS_PitThought_SunflowersTurned, -1: it is not a nice thing to see), and learns where it is.
//  - SUNFLOWER SEEDS (round 805). A diver who stands at a sunflower SeedLooks looks picks its head, once a dive each
//    (seedsPicked), and has SeedCount sunflower seeds (OS_PitSunflowerSeeds, a snack). But never cut a sunflower while it
//    is still looking at something: while anything on the layer is hunting, a diver who has heard that piece of the
//    shed's advice (PitLog.shedAdvice holds LookingAdvice) leaves it be for the dive; one who has not cuts it anyway, has "cut a
//    sunflower that was looking" (OS_PitThought_CutALookingSunflower, -3), and the hunter it was looking at comes for them (its enemyTarget; ErrorOnce 81224167).
//  - A GARNISH FROM THE SEED TRAY (round 806). A sushi bar with a seed tray within its stock radius garnishes every
//    plate with something that came up in it: GarnishStars, and GarnishPerSprout more for each packet that has come
//    up (at most GarnishMax), and the review names one (PitGreenhouse.Garnish, a bar hook in SushiBar.cs).
//  - THE POTTING GOPHER'S PACKET (round 807). Butchering a potting gopher, CrabPacketOdds of the time, there is a
//    seed packet folded in its cheek pouch, one the colony has not got if there is one (PitLog.seedPackets; PitKeepsakes calls
//    PitGreenhouse.CrabPacket). The colony's first packet found this way also brings the seed tray, as the bench does.
//  - LADYBIRDS AND GREENFLY (round 808). A diver who comes within LadybirdReach of a lucky ladybird has it climb onto
//    their hand, once a dive (ladybirdLucky): "a ladybird landed on me" (OS_PitThought_Ladybird, +2), and they are lucky
//    for the dive: the packet they take from a bench is two packets. But where greenfly water fleas outnumber the
//    ladybirds on the layer (Blighted), the benches are crawling with greenfly, and a packet taken is eaten through
//    BlightOdds of the time: no packet, and a message.
//  - SAVED SEED (round 1510). When the sixteenth packet comes up at home the whole tray is green: a letter, and
//    "the whole tray came up" (OS_PitThought_WholeTrayUp, +3) for everyone at home. And once everything the colony has
//    sown has come up, the tray goes on sowing only if the colony has heard the shed's advice on saving seed (SaveAdvice):
//    then every SproutDays one of the packets already come up comes up again, with its harvest and its thought
//    (Building_PitSeedTray.Again). Otherwise it sits there, and its inspect string hints why. ErrorOnce 81237330, 81237331.
//  - THE THORN SHRIKE'S PRUNING (round 1573). A hunting thorn shrike that comes up within PruneReach of a diver does
//    not bite them, the first time: it prunes them, once a dive each (shrikePruned). One snip of the hooked bill and
//    their hair is cropped short (the ShortHair style, if they had longer); if they have none to spare, it takes a
//    snip of whatever they are wearing instead (PruneSnip hit points). They have "pruned by the thorn shrike"
//    (OS_PitThought_PrunedByShrike, -2). Then the shrike lets go of its hunt and flies off with what it pruned to hang
//    it on the nearest sunflower, which grows a foot taller (shrikeHung): its head, picked, has HungSeeds times the seed.
//    A shrike does not hunt a diver it has pruned again that dive (PitGreenhouse.Pruned, a per-pair skip in PitHunt).
//    ErrorOnce 81237640.
//  - THE GARDENER (round 809), the end of the greenhouse. When the colony has heard every piece of Advice, the next
//    knock opens the shed door all the way (PitLog.gardenerMet, once ever): the gardener comes out, every colonist has
//    "the gardener came out" (OS_PitThought_GardenerCameOut; +6 there, +3 elsewhere), the knocker is given the
//    gardener's watering can (OS_PitWateringCan, Building_PitWateringCan: every morning at CanHour every plant within
//    CanRadius grows CanGrowth; ErrorOnce 81224169), and from then on the greenhouse is in bloom: the pruning is done,
//    nothing on its layer hunts again (PitGreenhouse.InBloom, a map-wide hush in PitHunt).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    // The gardener's watering can at home (round 809): every morning everything growing near it grows.
    public class Building_PitWateringCan : Building
    {
        public const int CanHour = 6;
        public const float CanRadius = 6f, CanGrowth = 0.05f;
        int lastDay = -1;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osCanDay", -1);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != CanHour) return;
                lastDay = day;
                int n = 0;
                foreach (IntVec3 c in GenRadial.RadialCellsAround(Position, CanRadius, true))
                {
                    if (!c.InBounds(Map)) continue;
                    Plant pl = c.GetPlant(Map);
                    if (pl == null || pl.LifeStage == PlantLifeStage.Mature || pl.Growth >= 1f) continue;
                    pl.Growth = Math.Min(1f, pl.Growth + CanGrowth);
                    n++;
                }
                if (n > 0) MoteMaker.ThrowText(DrawPos, Map, "*watered*", 3f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the gardener's watering can: " + e, 81224169); }
        }
    }

    // The seed tray at home (round 802): the colony's seed packets come up in it, one every few days.
    public class Building_PitSeedTray : Building
    {
        public const int SproutDays = 3, SproutHour = 7, Harvest = 8;
        int lastSprout = -1000, lastDay = -1;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastSprout, "osTraySprout", -1000);
            Scribe_Values.Look(ref lastDay, "osTrayDay", -1);
        }

        static string Next(PitLog log)
        {
            for (int i = 0; i < log.seedPackets.Count; i++) if (!log.seedsSprouted.Contains(log.seedPackets[i])) return log.seedPackets[i];
            return null;
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            PitLog log = PitLog.Get;
            if (log == null) return s;
            string add = "Come up: " + log.seedsSprouted.Count + " of " + log.seedPackets.Count + " packets (" + PitGreenhouse.Seeds.Length + " to find)";
            string next = Next(log);
            int wait = Math.Max(0, lastSprout + SproutDays - GenDate.DaysPassed);
            string when = wait > 0 ? ", up in " + wait + " day" + (wait == 1 ? "" : "s") : ", up tomorrow morning";
            if (next != null) add += "\nSown: " + next + when;
            else if (SavesSeed(log)) add += "\nSown: seed of its own, saved" + when;    // round 1510
            else if (log.seedsSprouted.Count >= PitGreenhouse.Seeds.Length) add += "\nNothing sown: every packet has come up. Nobody here seems to know how to keep seed.";
            else add += "\nNothing sown: the colony needs more seed packets.";
            return s.NullOrEmpty() ? add : s + "\n" + add;
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != SproutHour) return;
                lastDay = day;
                if (day - lastSprout < SproutDays) return;
                PitLog log = PitLog.Get;
                if (log == null) return;
                string next = Next(log);
                if (next == null)
                {
                    if (!SavesSeed(log)) return;
                    lastSprout = day;
                    Again(log);
                    return;
                }
                lastSprout = day;
                log.seedsSprouted.Add(next);
                int i = PitGreenhouse.IndexOf(next);
                string what = i >= 0 && i < PitGreenhouse.Sprouts.Length ? PitGreenhouse.Sprouts[i] : "came up";
                ThingDef hd = DefDatabase<ThingDef>.GetNamedSilentFail("RawBerries");
                if (hd != null)
                {
                    Thing h = ThingMaker.MakeThing(hd);
                    h.stackCount = Harvest;
                    GenPlace.TryPlaceThing(h, Position, Map, ThingPlaceMode.Near);
                }
                Room room = this.GetRoom();
                if (room != null && !room.PsychologicallyOutdoors)
                    foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned) if (p.GetRoom() == room) PitThoughts.Give(p, "OS_PitThought_SomethingCameUp");
                MoteMaker.ThrowText(DrawPos, Map, "*" + next + "*", 4f);
                Messages.Message("Something came up in the seed tray from the drowned greenhouse: the " + next + " " + what + ". And a little harvest besides.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                if (log.seedsSprouted.Count == PitGreenhouse.Seeds.Length) WholeTray(log);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the seed tray: " + e, 81224166); }
        }

        // ---------------------------------------------------------------- saved seed (round 1510)
        // Once everything the colony has sown has come up, the tray goes on only if somebody has heard, through the
        // gardener's shed door, how to keep seed: then every SproutDays one of the packets come up comes up again.
        static bool SavesSeed(PitLog log)
        {
            return log != null && log.seedsSprouted.Count > 0 && log.shedAdvice.Contains(PitGreenhouse.SaveAdvice);
        }

        void Again(PitLog log)
        {
            try
            {
                string what = log.seedsSprouted[Rand.Range(0, log.seedsSprouted.Count)];
                int i = PitGreenhouse.IndexOf(what);
                string did = i >= 0 && i < PitGreenhouse.Sprouts.Length ? PitGreenhouse.Sprouts[i] : "came up";
                ThingDef hd = DefDatabase<ThingDef>.GetNamedSilentFail("RawBerries");
                if (hd != null)
                {
                    Thing h = ThingMaker.MakeThing(hd);
                    h.stackCount = Harvest;
                    GenPlace.TryPlaceThing(h, Position, Map, ThingPlaceMode.Near);
                }
                Room room = this.GetRoom();
                if (room != null && !room.PsychologicallyOutdoors)
                    foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned) if (p.GetRoom() == room) PitThoughts.Give(p, "OS_PitThought_SomethingCameUp");
                MoteMaker.ThrowText(DrawPos, Map, "*" + what + ", again*", 4f);
                Messages.Message("Something came up in the seed tray again, from seed the colony saved itself, dried in paper and kept in the dark, as the voice in the shed said: the " + what + " " + did + ", the same as the first time. And a little harvest besides.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] saved seed in the seed tray: " + e, 81237330); }
        }

        // the sixteenth packet up: the whole tray is green (round 1510)
        void WholeTray(PitLog log)
        {
            try
            {
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned) PitThoughts.Give(p, "OS_PitThought_WholeTrayUp");
                MoteMaker.ThrowText(DrawPos, Map, "*the whole tray*", 5f);
                string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
                Find.LetterStack.ReceiveLetter("The whole tray", "The last of the sixteen packets out of the drowned greenhouse came up this morning, and the seed tray is full: every one of them up and green together, the sweet pea on the window frame, the runner bean down to the floor, the sunflower turned to face the door, the mint getting into everything.\n\nSomebody wrote those packets a hundred years ago, and sealed them, and meant to sow them in the spring. " + col + " has done it for them, every one.\n\n" + (SavesSeed(log) ? "There is nothing new left to sow. But the colony knows how to keep seed now, dried in paper, in the dark, and the tray will go on." : "There is nothing left to sow now. Unless somebody knows how to keep seed."), LetterDefOf.PositiveEvent, new LookTargets(this));
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the whole seed tray: " + e, 81237331); }
        }
    }

    public static class PitGreenhouse
    {
        public const string Key = "Greenhouse", BenchDef = "OS_PitFeature_PottingBench", Tiles = "OS_PitGreenhouseTiles", WhaleDef = "Fish_Pit_OrchidWhale";
        public const float Reach = 1.5f, PacketXp = 400f;
        public const int BenchLooks = 2;
        public const string ShedDef = "OS_PitFeature_GardenShed";
        public const int KnockLooks = 2;
        public const float AdviceXp = 300f, ShedLight = 3f;
        public const string TrayDef = "OS_PitSeedTray";
        public const float PinkSight = 0.5f;
        public const string SunflowerDef = "OS_PitFeature_Sunflower";
        public const int Sunflowers = 6;
        public const float SunflowerReach = 4f;
        public const string SeedsDef = "OS_PitSunflowerSeeds";
        public const int SeedLooks = 2, SeedCount = 10, LookingAdvice = 14, SaveAdvice = 13;
        public const float CrabPacketOdds = 0.5f;
        public const string CanDef = "OS_PitWateringCan";
        public const string LadybirdDef = "Fish_Pit_LadybirdSnail", GreenflyDef = "Fish_Pit_GreenflyJelly";
        public const float LadybirdReach = 1.5f, BlightOdds = 0.5f;
        public const float GarnishStars = 0.04f, GarnishPerSprout = 0.004f, GarnishMax = 0.1f;

        // How each packet's harvest goes on a plate at the sushi bar (the same order as Seeds).
        public static readonly string[] Garnishes =
        {
            "a sweet pea flower on every plate, which nobody ate",
            "a sliver of the glowing marrow, kept back from the cook for once",
            "a leaf of salt lettuce under the fish, so no salt was wanted",
            "half a warm moon tomato",
            "a bell foxglove in a glass on the counter, ringing very quietly, and on no account in the food",
            "the patient onion, which turned up exactly when it was needed",
            "a curl of weeping runner bean hanging off the edge of every plate",
            "a sprig of sailor's parsley, and the diners all looked at the door",
            "glass radishes, so clear the fish showed through them",
            "midsummer peas, sown and picked between one morning and the next",
            "a whisper cabbage leaf, and the diners talked more quietly than usual",
            "a pink stalk of deep rhubarb in a little glass jar",
            "red, gold and white chard, put on when nobody was looking",
            "a tideflower, open, though there is no sea for miles",
            "stillwater mint, which by the end of the evening was in everything",
            "sunflower seeds scattered on top, and everyone faced the door",
        };

        // What each packet does when it comes up in the seed tray at home (the same order as Seeds).
        public static readonly string[] Sprouts =
        {
            "climbed the window frame overnight and flowered, and the room smells of the morning after rain",
            "made one round marrow that glows faintly, which nobody will let the cook have",
            "made crisp lettuces that taste, faintly, of the sea",
            "ripened its tomatoes in the night, all at once, and they were warm when picked",
            "flowered in tall spires of bells, which ring very quietly when anyone walks past",
            "did nothing at all, very patiently, and then, when the cook needed an onion, there was one",
            "grew downward over the edge of the tray and down to the floor, and is still going",
            "came up in a neat green clump, and the room feels, somehow, as if someone has come home",
            "came up so clear you could see the roots, and were pulled at once, as the packet said",
            "came up, flowered and podded between one morning and the next",
            "came up in the night, and the outer leaves are murmuring; everyone is being very good about not listening",
            "came up pale and pink and very sweet, as if it had been grown in a cellar",
            "came up red, gold and white, mostly when nobody was looking",
            "opened its flowers just now, though there is no sea for miles. Somewhere, the tide is coming in",
            "came up, and is now coming up everywhere else as well",
            "came up very tall, and turned its one great flower round to face the door the divers go out by",
        };

        // What the voice in the gardener's shed says, through the crack of the door.
        public static readonly string[] Advice =
        {
            "Water in the evening, never at noon. The sun is cruel to wet leaves. Down here there is no sun, and I still do it.",
            "Talk to your tomatoes. It is not that they listen. It is that you stand next to them long enough to see what's wrong.",
            "Never plant mint in the open ground. Never. I did, once. Look around you.",
            "Sow thinly, and thin ruthlessly. A crowded row grows nothing well. Nor does a crowded house.",
            "Put the eggshells round the lettuces, for the slugs. Never the ladybirds. Leave the ladybirds be.",
            "A garden is never finished. That is the whole point of it. Off you go.",
            "Compost everything. Everything comes back, if you give it time. Everything.",
            "Mulch in the autumn, before the frost. Not after. After is too late, for most things.",
            "Plant something every year that you will not live to see grown. A walnut. An oak. It does something to you.",
            "Keep your tools clean and oiled and hung up. A rusty spade is a sign of a rusty gardener.",
            "Pinch out the tops of the beans once they reach the top of the cane, or they will go on climbing forever. Like the ones out there.",
            "Weeds are only plants growing where you did not ask them to. Same as us, down here.",
            "Leave a corner wild, for the creatures. They do more good than you do, and they do not ask for thanks.",
            "Save your own seed. Dry it in paper, not in glass, and keep it in the dark. It will wait for you. Seeds are very patient.",
            "Never cut a sunflower while it is still looking at something.",
            "Go home before dark. The thorn shrike does the pruning at night, and hangs what it prunes on the roses, and it is not particular about what.",
        };

        // The seed packets of the drowned greenhouse: "name|what the back of the packet says".
        public static readonly string[] Seeds =
        {
            "Drowned Sweet Pea|climbs towards any light at all, even the moon; flowers smell of the morning after rain",
            "Lantern Marrow|grows one marrow a year, which glows faintly, and is kept rather than eaten",
            "Salt Lettuce|crisp; needs no salt; do not water with tears",
            "Moon Tomato|ripens only at night; pick by touch",
            "Bell Foxglove|rings when bumblebees go in; do not eat",
            "Patient Onion|sow and forget; it will come up the year you need it",
            "Weeping Runner Bean|grows downward; plant at the top of a wall",
            "Sailor's Parsley|said to bring the drowned home; nobody has proved it does not",
            "Glass Radish|so clear you can see the root grow; pull at once",
            "Midsummer Pea|sow on the shortest night; it is ready by the longest day",
            "Whisper Cabbage|the outer leaves can be heard if you put your ear to them; best not to",
            "Deep Rhubarb|forced in the dark; tastes like a cellar in spring",
            "Grandmother's Chard|red, gold and white stems; grows best when nobody is watching",
            "Tideflower|opens when the tide comes in, wherever you are",
            "Stillwater Mint|spreads everywhere; once planted, always planted",
            "Last Summer's Sunflower|turns to face the last place it saw the sun",
        };

        public static string Name(int i) { string s = Seeds[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Back(int i) { string s = Seeds[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BenchDef);
            if (def == null) return;
            Shed(map, mem);
            Ladybirds(map, mem);
            PinkHouse(map, mem);
            Sunflowers_(map, mem);
            try { Pruning(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the thorn shrike's pruning: " + e, 81237640); }
            List<Thing> benches = map.listerThings.ThingsOfDef(def);
            if (benches.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.packetTaken.Contains(p.thingIDNumber)) continue;
                Thing b = Near(benches, p.Position, Reach);
                if (b == null) { mem.benchNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.benchNear.TryGetValue(p.thingIDNumber, out n);
                mem.benchNear[p.thingIDNumber] = ++n;
                if (n < BenchLooks) { MoteMaker.ThrowText(b.DrawPos, map, "*seed packets*", 3f); continue; }
                mem.benchNear.Remove(p.thingIDNumber);
                mem.packetTaken.Add(p.thingIDNumber);
                Packet(p, b, map, mem);
            }
        }

        // ---------------------------------------------------------------- the seed packets (round 800)
        static void Packet(Pawn p, Thing bench, Map map, PitMapMemory mem)
        {
            PitLog log = PitLog.Get;
            bool lucky = mem.ladybirdLucky.Contains(p.thingIDNumber);
            if (!lucky && Blighted(map) && Rand.Chance(BlightOdds))
            {
                MoteMaker.ThrowText(bench.DrawPos, map, "*greenfly*", 3f);
                Messages.Message(p.LabelShort + " picked up a seed packet off a potting bench in the drowned greenhouse, and it was crawling with greenfly water fleas, and eaten through, and empty. There are too many greenfly down there, and not enough ladybirds.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            if (lucky) TakeOne(p, bench, map, log, true);
            TakeOne(p, bench, map, log, false);
        }

        static void TakeOne(Pawn p, Thing bench, Map map, PitLog log, bool luckyExtra)
        {
            var fresh = new List<int>();
            for (int i = 0; i < Seeds.Length; i++) if (log == null || !log.seedPackets.Contains(Name(i))) fresh.Add(i);
            int s = fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Seeds.Length);
            bool isNew = log != null && !log.seedPackets.Contains(Name(s));
            if (isNew) log.seedPackets.Add(Name(s));
            if (log != null && !log.seedTray) GiveTray(p, map, log);
            if (luckyExtra)
            {
                Messages.Message("The ladybird on " + p.LabelShort + "'s hand walked off onto a seed packet on the bench, and sat on it, so they took that one too: " + Name(s).ToUpper() + ". On the back: " + Back(s) + "." + (isNew ? " (A new packet for the colony: " + log.seedPackets.Count + " of " + Seeds.Length + ".)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            if (p.skills != null) p.skills.Learn(SkillDefOf.Plants, PacketXp, false);
            PitThoughts.Give(p, "OS_PitThought_SeedPacket");
            MoteMaker.ThrowText(bench.DrawPos, map, "*" + Name(s) + "*", 4f);
            Messages.Message(p.LabelShort + " took a seed packet off a potting bench in the drowned greenhouse, paper gone soft as cloth but dry inside, somehow, the seeds rattling: " + Name(s).ToUpper() + ". On the back, in small print: " + Back(s) + "." + (isNew ? " (A new packet for the colony: " + log.seedPackets.Count + " of " + Seeds.Length + ".)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- ladybirds and greenfly (round 808)
        static void Ladybirds(Map map, PitMapMemory mem)
        {
            List<Pawn> birds = PitLido.Alive(map, LadybirdDef);
            if (birds.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.ladybirdLucky.Contains(p.thingIDNumber)) continue;
                Pawn b = null;
                for (int i = 0; i < birds.Count; i++) if (birds[i].Position.InHorDistOf(p.Position, LadybirdReach)) { b = birds[i]; break; }
                if (b == null) continue;
                mem.ladybirdLucky.Add(p.thingIDNumber);
                PitThoughts.Give(p, "OS_PitThought_Ladybird");
                MoteMaker.ThrowText(p.DrawPos, map, "*a ladybird*", 3f);
                Messages.Message("A lucky ladybird in the drowned greenhouse climbed onto " + p.LabelShort + "'s hand, slowly, red and glossy and as big as a saucer, and sat there. That's lucky. Everyone knows that's lucky.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public static bool Blighted(Map map)
        {
            return PitLido.Alive(map, GreenflyDef).Count > PitLido.Alive(map, LadybirdDef).Count;
        }

        // ---------------------------------------------------------------- the sunflowers (round 804)
        static void Sunflowers_(Map map, PitMapMemory mem)
        {
            ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(SunflowerDef);
            if (sd == null) return;
            if (!mem.sunflowersUp)
            {
                mem.sunflowersUp = true;
                if (map.listerThings.ThingsOfDef(sd).Count > 0) return;      // already up in their bed (PitLayouts.GreenhouseLayout)
                int placed = 0;
                for (int tries = 0; tries < 600 && placed < Sunflowers; tries++)
                {
                    IntVec3 c = CellFinder.RandomCell(map);
                    if (!c.Standable(map) || c.GetEdifice(map) != null || c.GetFirstItem(map) != null) continue;
                    GenSpawn.Spawn(sd, c, map);
                    placed++;
                }
                return;
            }
            List<Thing> flowers = map.listerThings.ThingsOfDef(sd);
            if (flowers.Count == 0) return;
            Pick(map, mem, flowers);
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || mem.sunflowerTurned.Contains(f.thingIDNumber)) continue;
                mem.sunflowerTurned.Add(f.thingIDNumber);
                foreach (Thing fl in flowers) MoteMaker.ThrowText(fl.DrawPos, map, "*turns*", 3f);
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Downed) continue;
                    for (int i = 0; i < flowers.Count; i++)
                        if (flowers[i].Position.InHorDistOf(p.Position, SunflowerReach)) { PitThoughts.Give(p, "OS_PitThought_SunflowersTurned"); break; }
                }
                Messages.Message("Every sunflower in the drowned greenhouse has turned at once, with a dry rustle, the great heads swinging round together on their stalks, to face the same way: towards the " + f.LabelNoCount + ", which has started hunting.", new LookTargets(f), MessageTypeDefOf.ThreatSmall, false);
            }
        }

        // ---------------------------------------------------------------- the thorn shrike's pruning (round 1573)
        public const string ShrikeDef = "Fish_Pit_ThornShark", ShortHair = "Shaved";
        public const float PruneReach = 1.5f;
        public const int PruneSnip = 12, HungSeeds = 2;

        static void Pruning(Map map, PitMapMemory mem)
        {
            List<Pawn> shrikes = PitLido.Alive(map, ShrikeDef);
            if (shrikes.Count == 0) return;
            for (int i = 0; i < shrikes.Count; i++)
            {
                Pawn s = shrikes[i];
                if (!s.InMentalState || s.MentalState == null) continue;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead || p.Downed || mem.shrikePruned.Contains(p.thingIDNumber) || !p.Position.InHorDistOf(s.Position, PruneReach)) continue;
                    Prune(s, p, map, mem);
                    break;
                }
            }
        }

        static void Prune(Pawn s, Pawn p, Map map, PitMapMemory mem)
        {
            mem.shrikePruned.Add(p.thingIDNumber);
            string what = null;
            HairDef shortHair = DefDatabase<HairDef>.GetNamedSilentFail(ShortHair);
            if (p.story != null && p.story.hairDef != null && shortHair != null && p.story.hairDef != shortHair && p.story.hairDef != HairDefOf.Bald)
            {
                p.story.hairDef = shortHair;
                if (p.Drawer != null && p.Drawer.renderer != null) p.Drawer.renderer.SetAllGraphicsDirty();
                what = "a lock of their hair (the rest is cropped short now, neat as a box hedge)";
            }
            else if (p.apparel != null)
            {
                var worn = new List<Apparel>();
                foreach (Apparel ap in p.apparel.WornApparel) if (ap.def.useHitPoints && ap.HitPoints > PruneSnip) worn.Add(ap);
                if (worn.Count > 0)
                {
                    Apparel ap = worn.RandomElement();
                    ap.HitPoints -= PruneSnip;
                    what = "a neat corner of their " + ap.def.label + ", there being no hair to spare";
                }
            }
            if (what == null)
            {
                MoteMaker.ThrowText(p.DrawPos, map, "*looked over*", 3f);
                return;                         // nothing to prune: it goes on hunting
            }
            PitThoughts.Give(p, "OS_PitThought_PrunedByShrike");
            MoteMaker.ThrowText(p.DrawPos, map, "*snip*", 3f);
            s.MentalState.RecoverFromState();
            Thing fl = null;
            ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(SunflowerDef);
            if (sd != null)
            {
                float bd = float.MaxValue;
                foreach (Thing t in map.listerThings.ThingsOfDef(sd))
                {
                    float dd = (t.Position - s.Position).LengthHorizontalSquared;
                    if (dd < bd) { bd = dd; fl = t; }
                }
            }
            if (fl != null)
            {
                if (!mem.shrikeHung.Contains(fl.thingIDNumber)) mem.shrikeHung.Add(fl.thingIDNumber);
                MoteMaker.ThrowText(fl.DrawPos, map, "*hung up, and taller*", 3f);
                foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(fl))
                {
                    if (!c.InBounds(map) || !c.Standable(map) || !s.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) continue;
                    Job go = JobMaker.MakeJob(JobDefOf.Goto, c);
                    go.locomotionUrgency = LocomotionUrgency.Jog;
                    s.jobs.StartJob(go, JobCondition.InterruptForced);
                    break;
                }
            }
            Messages.Message("The thorn shrike caught " + p.LabelShort + " among the beds of the drowned greenhouse, and did not bite. It pruned them: one neat snip of the hooked bill, and it has taken " + what + ", and flown off with it to hang " + (fl != null ? "on the nearest sunflower, which has grown a foot taller since" : "on the roses") + ". It does not prune the same diver twice.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
        }

        public static bool Pruned(Pawn d, FishPawn f, Map map)
        {
            if (d == null || f == null || f.Fish == null || f.Fish.defName != ShrikeDef || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && mem.shrikePruned.Contains(d.thingIDNumber);
        }

        // ---------------------------------------------------------------- the potting gopher's packet (round 807)
        public static void CrabPacket(Pawn crab, List<Thing> made)
        {
            if (!Rand.Chance(CrabPacketOdds)) return;
            PitLog log = PitLog.Get;
            if (log == null) return;
            var fresh = new List<int>();
            for (int i = 0; i < Seeds.Length; i++) if (!log.seedPackets.Contains(Name(i))) fresh.Add(i);
            if (fresh.Count == 0) return;
            int s = fresh.RandomElement();
            log.seedPackets.Add(Name(s));
            string tray = "";
            if (!log.seedTray)
            {
                log.seedTray = true;
                ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(TrayDef);
                if (td != null && made != null)
                {
                    Thing t = ThingMaker.MakeThing(td);
                    made.Add(td.Minifiable ? MinifyUtility.MakeMinified(t) : t);
                    tray = " And under the packet, pressed flat, a wooden seed tray, as if the gopher had been carrying the whole of a garden about in its cheeks.";
                }
            }
            Messages.Message("In the potting gopher's cheek pouch, folded small and kept dry the way it might keep a secret, was a seed packet: " + Name(s).ToUpper() + ". On the back: " + Back(s) + ". (" + log.seedPackets.Count + " of " + Seeds.Length + " packets.)" + tray, MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- a garnish from the seed tray (round 806)
        public static float Garnish(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(TrayDef);
            if (def == null) return 0f;
            PitLog log = PitLog.Get;
            if (log == null || log.seedsSprouted.Count == 0) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                int k = IndexOf(log.seedsSprouted[Rand.Range(0, log.seedsSprouted.Count)]);
                why += ", and there was " + (k >= 0 && k < Garnishes.Length ? Garnishes[k] : "something from the seed tray on every plate") + ", grown from a packet out of the drowned greenhouse";
                return Math.Min(GarnishMax, GarnishStars + GarnishPerSprout * log.seedsSprouted.Count);
            }
            return 0f;
        }

        // ---------------------------------------------------------------- sunflower seeds (round 805)
        static void Pick(Map map, PitMapMemory mem, List<Thing> flowers)
        {
            FishPawn looking = null;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.InMentalState) { looking = f; break; }
            }
            PitLog log = PitLog.Get;
            bool warned = log != null && log.shedAdvice.Contains(LookingAdvice);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.seedsPicked.Contains(p.thingIDNumber)) continue;
                Thing fl = Near(flowers, p.Position, Reach);
                if (fl == null) { mem.flowerNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.flowerNear.TryGetValue(p.thingIDNumber, out n);
                mem.flowerNear[p.thingIDNumber] = ++n;
                if (n < SeedLooks) continue;
                mem.flowerNear.Remove(p.thingIDNumber);
                if (looking != null && warned)
                {
                    mem.seedsPicked.Add(p.thingIDNumber);
                    Messages.Message(p.LabelShort + " reached up for a sunflower's head in the drowned greenhouse, and stopped, and remembered the voice in the shed: never cut a sunflower while it is still looking at something. It was. They left it be.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                mem.seedsPicked.Add(p.thingIDNumber);
                bool hung = mem.shrikeHung.Contains(fl.thingIDNumber);         // grown a foot since the shrike hung something on it (round 1573)
                ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(SeedsDef);
                if (sd != null)
                {
                    Thing s = ThingMaker.MakeThing(sd);
                    s.stackCount = hung ? SeedCount * HungSeeds : SeedCount;
                    if (p.inventory == null || !p.inventory.innerContainer.TryAdd(s)) GenPlace.TryPlaceThing(s, p.PositionHeld, map, ThingPlaceMode.Near);
                }
                MoteMaker.ThrowText(fl.DrawPos, map, "*snap*", 3f);
                if (looking == null)
                {
                    Messages.Message(p.LabelShort + " reached up and broke the great heavy head off a sunflower in the drowned greenhouse, and it was full of seed, black and grey striped, a pocketful at least." + (hung ? " It was the one the thorn shrike had hung its pruning on, and it had grown a foot taller with it, and the head was twice the size." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                    continue;
                }
                PitThoughts.Give(p, "OS_PitThought_CutALookingSunflower");
                try { looking.mindState.enemyTarget = p; }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a sunflower cut while looking: " + e, 81224167); }
                Messages.Message(p.LabelShort + " broke the head off a sunflower in the drowned greenhouse while it was still looking at something, and in the silence after the snap, the thing it had been looking at, the " + looking.LabelNoCount + ", turned round. Slowly. And looked at " + p.LabelShort + " instead.", new LookTargets(looking), MessageTypeDefOf.ThreatSmall, false);
            }
        }

        // ---------------------------------------------------------------- in the pink (round 803)
        static void PinkHouse(Map map, PitMapMemory mem)
        {
            if (mem.pinkSeen) return;
            List<Pawn> whales = PitLido.Alive(map, WhaleDef);
            if (whales.Count == 0) return;
            List<Pawn> divers = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
            if (divers.Count == 0) return;
            mem.pinkSeen = true;
            foreach (Pawn p in divers) PitThoughts.Give(p, "OS_PitThought_InThePink");
            MoteMaker.ThrowText(whales[0].DrawPos, map, "*the house goes pink*", 5f);
            Messages.Message("The orchid armadillo has come into the drowned greenhouse and lain down along the glass roof, the whole length of it, and the light through its thin pink shell has turned the house pink: the tiles, the beds, the canes, the divers' hands. In the pink light nothing hunting can see half so far.", new LookTargets(whales[0]), MessageTypeDefOf.PositiveEvent, false);
        }

        public static bool Pink(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            return PitLido.Alive(map, WhaleDef).Count > 0;
        }

        // ---------------------------------------------------------------- the seed tray (round 802)
        static void GiveTray(Pawn p, Map map, PitLog log)
        {
            log.seedTray = true;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(TrayDef);
            if (td == null) return;
            Thing t = ThingMaker.MakeThing(td);
            Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, p.PositionHeld, map, ThingPlaceMode.Near);
            Find.LetterStack.ReceiveLetter("A seed tray", "The colony's first seed packet, off a potting bench in the drowned greenhouse. And underneath where it had been lying there was a wooden seed tray, full of dark compost, damp, ready, with a white label stick pushed in at one end, blank.\n\n" + p.LabelShort + " has it. At home, every few days, it sows the next of the colony's seed packets in itself, and something comes up.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        public static int IndexOf(string name)
        {
            for (int i = 0; i < Seeds.Length; i++) if (Name(i) == name) return i;
            return -1;
        }

        // ---------------------------------------------------------------- the gardener's shed (round 801)
        static void Shed(Map map, PitMapMemory mem)
        {
            ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(ShedDef);
            if (sd == null) return;
            if (!mem.shedPlaced)
            {
                mem.shedPlaced = true;
                if (map.listerThings.ThingsOfDef(sd).Count > 0) return;      // already at the far end (PitLayouts.GreenhouseLayout)
                for (int tries = 0; tries < 400; tries++)
                {
                    IntVec3 c = CellFinder.RandomCell(map);
                    if (!c.Standable(map) || c.GetEdifice(map) != null || c.GetFirstItem(map) != null || !ByWall(c, map)) continue;
                    GenSpawn.Spawn(sd, c, map);
                    break;
                }
                return;
            }
            if (mem.shedKnocked) return;
            List<Thing> sheds = map.listerThings.ThingsOfDef(sd);
            if (sheds.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Thing s = Near(sheds, p.Position, Reach);
                if (s == null) { mem.shedNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.shedNear.TryGetValue(p.thingIDNumber, out n);
                mem.shedNear[p.thingIDNumber] = ++n;
                if (n < KnockLooks) { MoteMaker.ThrowText(s.DrawPos, map, "*knock knock*", 3f); continue; }
                mem.shedKnocked = true;
                mem.shedNear.Clear();
                PitLog log = PitLog.Get;
                if (log != null && !log.gardenerMet && log.shedAdvice.Count >= Advice.Length) { Gardener(p, s, map, log); return; }
                var fresh = new List<int>();
                for (int i = 0; i < Advice.Length; i++) if (log == null || !log.shedAdvice.Contains(i)) fresh.Add(i);
                int a = fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Advice.Length);
                if (log != null && !log.shedAdvice.Contains(a)) log.shedAdvice.Add(a);
                if (p.skills != null) p.skills.Learn(SkillDefOf.Plants, AdviceXp, false);
                PitThoughts.Give(p, "OS_PitThought_ShedAdvice");
                MoteMaker.ThrowText(s.DrawPos, map, "*creak*", 3f);
                Messages.Message(p.LabelShort + " knocked at the gardener's shed at the end of the drowned greenhouse. Nobody came. Then the door opened a crack, an inch, no more, and in the dark behind it, smelling of creosote and string, a voice said: \"" + Advice[a] + "\" And the door shut." + (log != null ? " (" + log.shedAdvice.Count + " of " + Advice.Length + " pieces of advice heard.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the gardener (round 809)
        static void Gardener(Pawn by, Thing shed, Map map, PitLog log)
        {
            log.gardenerMet = true;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && f.InMentalState && f.MentalState != null) f.MentalState.RecoverFromState();
            }
            ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(SunflowerDef);
            if (sd != null) foreach (Thing fl in map.listerThings.ThingsOfDef(sd)) MoteMaker.ThrowText(fl.DrawPos, map, "*turns to the shed*", 4f);
            MoteMaker.ThrowText(shed.DrawPos, map, "*the door opens*", 6f);
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_GardenerCameOut", c.Map == map ? 1 : 0);
            ThingDef cd = DefDatabase<ThingDef>.GetNamedSilentFail(CanDef);
            if (cd != null)
            {
                Thing c = ThingMaker.MakeThing(cd);
                Thing mini = cd.Minifiable ? MinifyUtility.MakeMinified(c) : c;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            Find.LetterStack.ReceiveLetter("The gardener", "Every piece of advice the voice in the gardener's shed had to give, " + col + " has heard now, all sixteen, an inch of open door at a time. And when " + by.LabelShort + " knocked again, the door did not open an inch. It opened all the way.\n\nThe gardener came out. A turtle, old past counting, the shell gone green with moss and a cardigan over it, darned at both elbows, and wellingtons on its back feet, and it walked out slowly down the aisle between the beds with every sunflower in the house turned to watch it go. It stopped by " + by.LabelShort + " and looked up, for a long time, and nodded, once. Then it went on, to the far door, and out, and up, into the dark, and did not come back, and the beds bloomed behind it: everything, all at once, every flower in the drowned greenhouse open together, up through the broken glass.\n\nIt left its watering can on the step of the shed. " + by.LabelShort + " has it. At home, every morning, it waters everything growing near it, and everything grows.\n\nThe greenhouse is in bloom now. The pruning is done. Nothing down there will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool InBloom(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.gardenerMet;
        }

        public static bool ByTheShed(Pawn d, Map map)
        {
            if (d == null || map == null || !PitBiomes.NightNow()) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(ShedDef);
            if (sd == null) return false;
            Thing s = Near(map.listerThings.ThingsOfDef(sd), d.Position, ShedLight);
            if (s == null) return false;
            if (Rand.Chance(0.1f)) MoteMaker.ThrowText(s.DrawPos, map, "*the lamp in the window*", 2f);
            return true;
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
}
