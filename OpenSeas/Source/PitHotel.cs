// THE DROWNED GRAND HOTEL (round 850), a stratum below the unbottom. A grand hotel sunk whole: lobby carpet, red
// and gold, worn to the threads (OS_PitHotelCarpet), marble pillars, potted palms, a revolving door that still turns,
// and here and there a mahogany front desk with a brass bell on it and a board of room keys on hooks behind
// (OS_PitFeature_FrontDesk). By day bellhop raccoons scurry about carrying things, room-service pangolins trundle the
// corridors and doorman peacocks stand by the doors; at night sleepwalker sifakas wander into rooms that are not
// theirs, chambermaid magpies turn down the beds, and the do-not-disturb cassowary hunts the corridors. Very rarely the
// honeymoon axolotl drifts through the lobby, contented.
// Redesign 22 (9 Dec): these were a crab, a jelly, a snail, a squid, a cuttle, a shark and a whale. The defNames stay.
//  - RING FOR SERVICE (round 850). A diver who stands at a front desk (within Reach) DeskLooks looks rings the bell,
//    once a dive each (bellRungFor): nobody comes, and then a bellhop raccoon, or nobody, and a key is on the desk: one of
//    Rooms, one the colony does not hold yet if any (PitLog.roomKeys), on a heavy brass fob with the number on it
//    (OS_PitRoomKey, new art). Through the keyhole of that room, which is not on the layer, they see what is inside.
//    OS_PitThought_RangForService (+2). ErrorOnce 81224182.
//  - ROOM SERVICE (round 851). By day a room-service pangolin that comes within ServiceReach of a diver carrying a room key,
//    once a dive each (roomServed), stops, as if at a door, and uncurls like a silver dome lifted: under it is a meal, MealFine, or
//    MealLavish for a diver carrying LavishKeys keys or more (a regular), with a card for the room on their key.
//    OS_PitThought_RoomService (+2). A diver without a key is looked over and passed by.
//  - TURNDOWN (round 852). At night a chambermaid magpie that comes within MaidReach of a diver, once a dive each
//    (turnedDown), turns them down as if they were a bed: a chocolate on the pillow, a little shell in gold foil
//    (OS_PitPillowChocolate, a sweet, new art), and a do-not-disturb sign hung on them. For MaidTicks (dndHung, diver ->
//    until) the do-not-disturb cassowary does not start after them (PitHotel.NotDisturbed, in PitHunt); everything else
//    still might. OS_PitThought_TurnedDown (+2).
//  - SLEEPWALKERS (round 853). At night a sleepwalker sifaka that comes within WalkReach of a diver who is not drafted,
//    once a dive each (sleepwalked), shuts their eyes for them, and they follow it, arms out, to a cell WalkMin to
//    WalkMax away (sleepwalkTo, diver -> cell index; the sifaka goes too). When they get there, or are woken (drafted,
//    or the walk is broken off), they wake up rested (rest +WakeRest) in a room of the hotel that is there, just this
//    once: one of Rooms, a fresh one if any, and the key to it in their hand (a second way to the keys, PitLog.roomKeys).
//    OS_PitThought_Sleepwalked (+2).
//  - RINGING TWICE (round 854). A diver who has rung for service, gone away from the desks (deskLeft) and come back
//    and rung again, once a dive each (rangTwice), has made a complaint. By day the nearest bellhop raccoon within
//    CrabReach scurries up with a complimentary basket of fruit (BasketBerries RawBerries) and a card of apology:
//    OS_PitThought_Complimentary (+2). By night it is the wrong door: the nearest do-not-disturb cassowary within
//    SharkReach comes for them, a hunt (ManhunterPermanent), unless they wear a do-not-disturb sign (NotDisturbed),
//    which the cassowary respects even then. Nobody near: nobody comes.
//  - THE DOORMAN (round 855). By day a doorman peacock with a diver within DoorReach of it, while something is hunting
//    within ChaseReach of that diver, holds the revolving door, once a dive each peacock (doorHeld): every hunter within
//    ChaseReach of the peacock is turned round and round in the door (stunned DoorStun) and comes out calm, the hunt off
//    (RecoverFromState), and for SpunTicks (doorSpun, hunter -> until) it does not start after anyone (PitHotel.Spun,
//    in PitHunt). No running in the lobby. OS_PitThought_HeldTheDoor (+3) for the diver. ErrorOnce 81224185.
//  - THE HONEYMOON WHALE (round 856). A diver within WhaleReach of the honeymoon axolotl, once a dive each (holidayMood),
//    catches its contentment: OS_PitThought_Honeymoon stage 0 (+2). Two lovers there together (LovePartnerRelation),
//    once a dive (honeymooned): just married, all over again. Each gets stage 1 (+6), OS_PitThought_HoneymoonWithMe
//    for the other (+10 opinion), a do-not-disturb sign for SuiteTicks (dndHung, which the cassowary respects), and the
//    honeymoon suite's key (Room 40, SuiteRoom; into PitLog.roomKeys if the colony does not hold it yet).
//  - THE GUEST BOOK (round 857). Ringing for service signs the diver into the guest book on the desk, in a hand not
//    their own, with the room on their key (PitLog.guestBook, "name|room", ever). The line above theirs is the last
//    guest the colony signed in; or, sometimes (DeadLine), the name of a colonist who died (PitStage.Mourned), in their
//    own hand, checked in to a room and never checked out: OS_PitThought_GuestBook stage 1 (+3, they are somewhere
//    nice), else stage 0 (+1, in good company).
//  - LOST LUGGAGE (round 858). By day a bellhop raccoon that comes within LuggageReach of a diver, once a dive each
//    (luggageGiven), puts down what it has been carrying: a suitcase from lost property, and in it one good piece of
//    clothing (Luggage, quality Good). The tag is a stranger's (Guests) with a room: OS_PitThought_LostLuggage stage 0
//    (+1); or, sometimes (DeadLine), the name of a colonist who died (PitStage.Mourned), and it is the sort of thing
//    they wore: stage 1 (+3).
//  - CHECK-OUT (round 859, the hotel finished). When the colony holds the keys to all sixteen rooms (PitLog.roomKeys),
//    the next time a diver is on the layer the night manager comes out from behind the front desk: a great silver
//    grouper in a tailcoat of gill frills, with a pen. It presents the bill, which is paid in keys (every room key the
//    divers there carry goes back on its hook), and wishes them a safe journey home. Every hunt on the layer ends; every
//    colonist has OS_PitThought_CheckedOut (+6 there, +3 elsewhere); a letter; and a diver is given the brass bell from
//    the desk, OS_PitServiceBell (Building_PitServiceBell, new art): every evening at BellHour it rings by itself and
//    dinner is served beside it, a fine meal (a lavish one every BellLavishEvery'th), unless BellKeep meals are there
//    already, and everyone awake in its room has OS_PitThought_DinnerIsServed (+2). From then on nothing hunts in the
//    hotel (PitHotel.CheckedOut, in PitHunt). PitLog.hotelCheckedOut. ErrorOnce 81224186.
//  - THROUGH THE KEYHOLE, AT HOME (round 1502). A room key from the hotel can be used at home (CompUseEffect_PitRoomKey):
//    a colonist sits down and puts their eye to the keyhole on the fob, as they wished they could again, and sees one of
//    the rooms the colony holds the key to (PitLog.roomKeys), a little later than when it was first seen (HomeRooms, the
//    same order as Rooms): the bath gone cold, the letter finished with their own name on the envelope, the clocks all
//    saying the time it is at home. Recreation (KeyholeJoy, Meditative) and OS_PitThought_ThroughTheKeyhole: stage 0
//    (+2); stage 1 (-1) for the three rooms that look back (Uncanny). Once a day each (while the thought lasts); the
//    key is kept. ErrorOnce 81237290.
//  - CLOSED FOR THE SEASON (round 1503). After check-out the bell is at home, so the desks cannot be rung: before this a
//    diver could still ring twice at night and set the cassowary hunting, in a hotel where nothing hunts any more. Now a
//    diver who stops at a desk after check-out, once a dive each (bellRungFor and rangTwice, so no ring, key or
//    complaint), finds a card, CLOSED FOR THE SEASON, and the guest book open: beside every name, theirs too, in the
//    same hand, "checked out". If the colony has lost someone (PitStage.Mourned), their name is there further up, in
//    their own hand, and beside it now, at last, "checked out" as well: OS_PitThought_ClosedForTheSeason stage 1 (+4);
//    else stage 0 (+1).
//  - A GOOD NIGHT'S SLEEP (round 1566). A diver the chambermaid magpie has turned down (round 852) who then sleeps on
//    the layer, any time that dive, sleeps as if in a made bed: SleepBonus more rest every hotel tick (about half as
//    much again as sleeping on the floor), and while they sleep the do-not-disturb sign stays up, however long ago it
//    was hung (PitHotel.NotDisturbed), so the cassowary leaves them be. When they wake, once a dive each (sleptAsGuest,
//    sleptWell): OS_PitThought_SleptLikeAGuest (+3). ErrorOnce 81237601.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitHotel
    {
        public const string Key = "Hotel", DeskDef = "OS_PitFeature_FrontDesk", Carpet = "OS_PitHotelCarpet", WhaleDef = "Fish_Pit_HoneymoonWhale";
        public const string KeyDef = "OS_PitRoomKey";
        public const float Reach = 1.5f;
        public const int DeskLooks = 2;
        public const string ServiceDef = "Fish_Pit_RoomServiceJelly";
        public const float ServiceReach = 2f;
        public const int LavishKeys = 3;
        public const string MaidDef = "Fish_Pit_ChambermaidCuttle", SharkDef = "Fish_Pit_DoNotDisturbShark", ChocDef = "OS_PitPillowChocolate";
        public const float MaidReach = 2f;
        public const int MaidTicks = 2500;
        public const float SleepBonus = 0.005f;
        public const string WalkerDef = "Fish_Pit_SleepwalkerSquid";
        public const float WalkReach = 2f, WakeRest = 0.3f;
        public const int WalkMin = 12, WalkMax = 25;
        public const string CrabDef = "Fish_Pit_BellhopCrab";
        public const float CrabReach = 30f, SharkReach = 40f;
        public const int BasketBerries = 12;
        public const string DoormanDef = "Fish_Pit_DoormanSnail";
        public const float DoorReach = 2f, ChaseReach = 10f;
        public const int DoorStun = 240, SpunTicks = 2500;
        public const float WhaleReach = 5f;
        public const int SuiteTicks = 5000, SuiteRoom = 6;
        public const float DeadLine = 0.4f, LuggageReach = 2f;
        public const string BellDef = "OS_PitServiceBell";
        public static readonly string[] Luggage = { "Apparel_Duster", "Apparel_CollarShirt", "Apparel_BowlerHat", "Apparel_HatTop", "Apparel_Pants", "Apparel_Beret", "Apparel_Parka" };
        public static readonly string[] Guests = { "Mrs. Ambrose Pell", "the Colonel", "Miss Ottoline Weir", "a Mr. Smith", "the Countess", "Dr. and Mrs. Quill", "the Reverend Haddow", "Mr. Fenwick, travelling in buttons" };

        // The rooms: "room|what is through the keyhole".
        public static readonly string[] Rooms =
        {
            "Room 1|a bed made up with clean white sheets, turned down, and on the pillow a little shell, and the window open on a sea that is not this one",
            "Room 7|a bath, full and steaming, with a towel warming on the rail, and nobody, and a pair of wet footprints going to the door and stopping",
            "Room 12|a writing desk with a letter on it half finished, the pen beside it still wet, and the first line is the name of somebody in the colony",
            "Room 13|nothing at all, a bare room, and then, very close to the other side of the keyhole, an eye looking back",
            "Room 21|a birthday party: a cake with candles lit, under the water, and paper hats, and every chair empty",
            "Room 33|a dressing room, every hook hung with a costume from the drowned company's stage, and a mirror with a light round it",
            "Room 40|the honeymoon suite: a great bed scattered with petals, champagne in a bucket, two glasses, both half drunk",
            "Room 44|a nursery: a cradle rocking by itself, and a mobile of little wooden fish going round, and a lullaby you nearly know",
            "Room 55|a room full of clocks, every one stopped at a different time, and one of them going backwards",
            "Room 68|a card table with a game laid out mid-hand, four chairs pushed back as if everyone got up at once",
            "Room 77|a room that is the colony's own dining room, exactly, down to the chairs, with the lamps lit, and dinner on the table",
            "Room 89|a long window and beyond it the surface, from below, bright and rippling, and a boat going over",
            "Room 100|a wardrobe standing open, and inside it, not coats, but the sea, going on and down for ever",
            "Room 101|a chair facing the wall, and someone in it who does not turn round",
            "Room 112|a library of guest books, every one signed by the same hand, and the last signature is fresh",
            "the Penthouse|the whole of the night sky, through a roof of glass, and the stars of a sky that never was going slowly round",
        };
        // The same rooms through the keyhole at home, a little later (round 1502); {0} is whoever is looking.
        public static readonly string[] HomeRooms =
        {
            "the bed slept in now, the sheets thrown back, the little shell gone from the pillow, and the window still open on that other sea",
            "the bath gone cold, the towel folded on the rail, and the wet footprints coming back from the door now, and stopping at the bath",
            "the letter finished, folded and sealed, propped against the inkwell, and the name on the envelope is {0}",
            "the bare room, and the eye on the other side of the keyhole, very close, and it blinks, slowly, as if it knows {0}",
            "the candles blown out, the cake cut, and one paper hat gone from its chair, as if somebody came after all",
            "one hook empty among the costumes, and the light round the mirror on, and the chair in front of it still turning",
            "the petals swept into a heap, the champagne finished, and the two glasses side by side on the sill, rinsed",
            "the cradle still and the mobile stopped, and the lullaby finished, so that whoever it was for is asleep at last",
            "every clock going now, and every one saying the same time, which is the time it is at home",
            "the card game played out, the chairs pushed in, and one hand left face up on the table, and it is a winning hand",
            "the colony's own dining room, and {0} at the table in it, from behind, eating; and then the chair is empty, and the dinner still warm",
            "the surface from below, bright and rippling, and the boat going over again, the other way, towards home",
            "the wardrobe shut now, and the sea inside it going on quietly behind the door, the way a sea does at night",
            "the chair facing the wall, and someone in it, and this time it has turned a little, towards the door",
            "the library of guest books, and the last signature in the last book is fresh, and it is {0}'s own",
            "the night sky through the glass roof, and the stars going slowly round, and they are the stars over the colony tonight",
        };
        public static readonly int[] Uncanny = { 3, 10, 13 };   // Room 13, Room 77, Room 101: the ones that look back
        public static string Room(int i) { string s = Rooms[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Inside(int i) { string s = Rooms[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.hotelCheckedOut && fin.roomKeys.Count >= Rooms.Length) { CheckOut(map, fin); return; }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(DeskDef);
            if (def == null) return;
            Service(map, mem);
            Turndown(map, mem);
            SleepWell(map, mem);
            Sleepwalk(map, mem);
            Doorman(map, mem);
            Honeymoon(map, mem);
            LostLuggage(map, mem);
            List<Thing> desks = map.listerThings.ThingsOfDef(def);
            if (desks.Count == 0) return;
            bool closed = fin != null && fin.hotelCheckedOut;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.rangTwice.Contains(p.thingIDNumber)) continue;
                bool rung = mem.bellRungFor.Contains(p.thingIDNumber);
                Thing d = Near(desks, p.Position, Reach);
                if (d == null)
                {
                    mem.deskNear.Remove(p.thingIDNumber);
                    if (rung && !mem.deskLeft.Contains(p.thingIDNumber)) mem.deskLeft.Add(p.thingIDNumber);
                    continue;
                }
                if (rung && !mem.deskLeft.Contains(p.thingIDNumber)) continue;
                int n;
                mem.deskNear.TryGetValue(p.thingIDNumber, out n);
                mem.deskNear[p.thingIDNumber] = ++n;
                if (n < DeskLooks) { MoteMaker.ThrowText(d.DrawPos, map, closed ? "*no bell*" : "*ding?*", 3f); continue; }
                mem.deskNear.Remove(p.thingIDNumber);
                if (closed) { mem.bellRungFor.Add(p.thingIDNumber); mem.rangTwice.Add(p.thingIDNumber); Closed(p, d, map); continue; }   // round 1503
                if (rung) { mem.rangTwice.Add(p.thingIDNumber); Complain(p, d, map); continue; }
                mem.bellRungFor.Add(p.thingIDNumber);
                Ring(p, d, map);
            }
        }

        // ---------------------------------------------------------------- ring for service (round 850)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Rooms.Length; i++) if (log == null || !log.roomKeys.Contains(Room(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Rooms.Length);
        }

        static void Ring(Pawn p, Thing desk, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.roomKeys.Contains(Room(i));
            if (isNew) log.roomKeys.Add(Room(i));
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(KeyDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            PitThoughts.Give(p, "OS_PitThought_RangForService");
            MoteMaker.ThrowText(desk.DrawPos, map, "*ding*", 4f);
            Messages.Message(p.LabelShort + " rang the brass bell on the front desk of the drowned grand hotel. Ding. Nobody came, for a long time, and then a key was lying on the desk that had not been there: " + Room(i) + ", on a heavy brass fob. There is no " + Room(i) + " on the layer. But when they put their eye to the keyhole on the fob, which is not how keys work, they saw " + Inside(i) + "." + (isNew ? " (" + log.roomKeys.Count + " of " + Rooms.Length + " keys.)" : ""), new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            GuestBook(p, map, Room(i));
        }

        // ---------------------------------------------------------------- the guest book (round 857)
        static void GuestBook(Pawn p, Map map, string room)
        {
            PitLog log = PitLog.Get;
            if (log == null) return;
            string above = null;
            bool dead = false;
            Pawn gone = Rand.Chance(DeadLine) ? PitStage.Mourned(p) : null;
            if (gone != null)
            {
                above = gone.LabelShort + ", " + Room(Rand.Range(0, Rooms.Length)) + ", in their own hand, checked in and never checked out";
                dead = true;
            }
            else if (log.guestBook.Count > 0)
            {
                string g = log.guestBook[log.guestBook.Count - 1];
                int k = g.IndexOf('|');
                above = k < 0 ? g : g.Substring(0, k) + ", " + g.Substring(k + 1);
            }
            log.guestBook.Add(p.LabelShort + "|" + room);
            PitThoughts.Give(p, "OS_PitThought_GuestBook", dead ? 1 : 0);
            Messages.Message("The guest book lay open on the desk. " + p.LabelShort + " was already in it, in a hand not their own, in fresh ink: " + p.LabelShort + ", " + room + ". " + (above == null ? "The line above was blank, and every line above that." : "On the line above: " + above + ".") + (dead ? " So that is where they went. It looks a nice hotel." : "") + " (" + log.guestBook.Count + " guests signed in.)", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- closed for the season (round 1503)
        static void Closed(Pawn p, Thing desk, Map map)
        {
            PitLog log = PitLog.Get;
            int guests = log != null ? log.guestBook.Count : 0;
            string room = null;
            if (log != null)
                for (int i = log.guestBook.Count - 1; i >= 0 && room == null; i--)
                {
                    string g = log.guestBook[i];
                    if (g.StartsWith(p.LabelShort + "|")) room = g.Substring(p.LabelShort.Length + 1);
                }
            Pawn gone = PitStage.Mourned(p);
            PitThoughts.Give(p, "OS_PitThought_ClosedForTheSeason", gone != null ? 1 : 0);
            MoteMaker.ThrowText(desk.DrawPos, map, "*closed*", 4f);
            Messages.Message(p.LabelShort + " came to the front desk of the drowned grand hotel and put out a hand for the bell, and the bell was not there: it is at home now, ringing up dinner. In its place stood a little card, CLOSED FOR THE SEASON, and the guest book lay open beside it. " + (guests > 0 ? "Beside every name in it, all " + guests + ", someone had written in the same patient hand: checked out" + (room != null ? ", and beside " + p.LabelShort + "'s own, " + room + ", checked out" : "") + "." : "Every page was blank but the last, which said: checked out.") + (gone != null ? " Further up, on a page they had not seen before, was " + gone.LabelShort + "'s name, in " + gone.LabelShort + "'s own hand, and beside it now, at last: checked out. So they could leave after all." : " The hotel was very quiet, the way a hotel is out of season."), new LookTargets(p), gone != null ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- ringing twice (round 854)
        static Pawn Nearest(Map map, string def, IntVec3 at, float r)
        {
            Pawn best = null;
            float bd = r * r;
            foreach (Pawn f in PitLido.Alive(map, def))
            {
                float dd = f.Position.DistanceToSquared(at);
                if (dd <= bd) { bd = dd; best = f; }
            }
            return best;
        }

        static void Complain(Pawn p, Thing desk, Map map)
        {
            MoteMaker.ThrowText(desk.DrawPos, map, "*ding ding*", 4f);
            if (!PitBiomes.NightNow())
            {
                Pawn crab = Nearest(map, CrabDef, p.Position, CrabReach);
                if (crab == null) { Messages.Message(p.LabelShort + " rang the bell on the drowned front desk again, twice, sharply. Nobody came.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false); return; }
                ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail("RawBerries");
                if (bd != null)
                {
                    Thing t = ThingMaker.MakeThing(bd);
                    t.stackCount = BasketBerries;
                    if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                }
                PitThoughts.Give(p, "OS_PitThought_Complimentary");
                MoteMaker.ThrowText(crab.DrawPos, map, "*so sorry*", 4f);
                Messages.Message(p.LabelShort + " rang the bell on the drowned front desk again, twice, sharply, and a bellhop raccoon came scurrying across the lobby with a basket of fruit held over its head and a card in its other hand: With the compliments of the management, and our sincere apologies for any inconvenience.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            Pawn shark = Nearest(map, SharkDef, p.Position, SharkReach);
            if (shark == null || shark.Downed) { Messages.Message(p.LabelShort + " rang the bell on the drowned front desk again, twice, sharply, in the middle of the night. Somewhere a long way off a door opened, and closed. Nobody came.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false); return; }
            if (NotDisturbed(p, shark, map))
            {
                MoteMaker.ThrowText(shark.DrawPos, map, "*reads the sign*", 4f);
                Messages.Message(p.LabelShort + " rang the bell on the drowned front desk again, twice, in the middle of the night, and the do-not-disturb cassowary came round the corner at once, and stopped, and read the sign hung on them, and turned away.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            bool hunting = false;
            try { hunting = shark.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, true, transitionSilently: true); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] PitHotel.Complain: " + e, 81224184); }
            if (hunting) Messages.Message(p.LabelShort + " rang the bell on the drowned front desk again, twice, sharply, in the middle of the night, and woke the whole hotel. The do-not-disturb cassowary came round the corner with its red wattles swinging. It is coming for whoever knocked.", new LookTargets(shark), MessageTypeDefOf.ThreatBig, false);
        }

        // ---------------------------------------------------------------- the doorman (round 855)
        static bool Hunting(Pawn f)
        {
            return f != null && !f.Dead && !f.Downed && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        static void Doorman(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> snails = PitLido.Alive(map, DoormanDef);
            if (snails.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            foreach (Pawn s in snails)
            {
                if (s.Downed || mem.doorHeld.Contains(s.thingIDNumber)) continue;
                Pawn diver = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Downed || !p.Position.InHorDistOf(s.Position, DoorReach)) continue;
                    for (int i = 0; i < all.Count; i++) if (Hunting(all[i]) && all[i].Position.InHorDistOf(p.Position, ChaseReach)) { diver = p; break; }
                    if (diver != null) break;
                }
                if (diver == null) continue;
                mem.doorHeld.Add(s.thingIDNumber);
                var spun = new List<Pawn>();
                for (int i = 0; i < all.Count; i++) if (Hunting(all[i]) && all[i].Position.InHorDistOf(s.Position, ChaseReach)) spun.Add(all[i]);
                foreach (Pawn f in spun)
                {
                    try
                    {
                        if (f.MentalState != null) f.MentalState.RecoverFromState();
                        if (f.stances != null) f.stances.stunner.StunFor(DoorStun, s, false, false);
                        mem.doorSpun[f.thingIDNumber] = Find.TickManager.TicksGame + SpunTicks;
                    }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] PitHotel.Doorman: " + e, 81224185); }
                }
                PitThoughts.Give(diver, "OS_PitThought_HeldTheDoor");
                MoteMaker.ThrowText(s.DrawPos, map, "*after you*", 4f);
                Messages.Message("The doorman peacock at the drowned grand hotel saw " + diver.LabelShort + " coming, and what was coming after them, and held the revolving door. " + diver.LabelShort + " went through. " + (spun.Count == 1 ? "The " + spun[0].LabelNoCount + " behind them went" : spun.Count + " hunters behind them went") + " round, and round, and round, and came out into the lobby again quite calm, and forgot what they had been doing. No running in the lobby.", new LookTargets(diver), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the honeymoon axolotl (round 856)
        static void GiveKey(Pawn p, Map map)
        {
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(KeyDef);
            if (td == null) return;
            Thing t = ThingMaker.MakeThing(td);
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
        }

        static void Honeymoon(Map map, PitMapMemory mem)
        {
            List<Pawn> whales = PitLido.Alive(map, WhaleDef);
            if (whales.Count == 0) return;
            foreach (Pawn whale in whales)
            {
                var at = new List<Pawn>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (!p.Downed && p.Position.InHorDistOf(whale.Position, WhaleReach)) at.Add(p);
                if (at.Count == 0) continue;
                if (!mem.honeymooned)
                {
                    for (int i = 0; i < at.Count && !mem.honeymooned; i++)
                        for (int j = i + 1; j < at.Count; j++)
                            if (LovePartnerRelationUtility.LovePartnerRelationExists(at[i], at[j]))
                            {
                                mem.honeymooned = true;
                                JustMarried(at[i], at[j], whale, map, mem);
                                break;
                            }
                }
                foreach (Pawn p in at)
                {
                    if (mem.holidayMood.Contains(p.thingIDNumber)) continue;
                    mem.holidayMood.Add(p.thingIDNumber);
                    if (p.needs == null || p.needs.mood == null) continue;
                    ThoughtDef hd = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PitThought_Honeymoon");
                    if (hd != null && p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(hd) != null) continue;   // just married: keep the better one
                    PitThoughts.Give(p, "OS_PitThought_Honeymoon", 0);
                    if (Rand.Chance(0.5f)) MoteMaker.ThrowText(whale.DrawPos, map, "*contented*", 3f);
                }
            }
        }

        static void JustMarried(Pawn a, Pawn b, Pawn whale, Map map, PitMapMemory mem)
        {
            int now = Find.TickManager.TicksGame;
            PitLog log = PitLog.Get;
            string suite = Room(SuiteRoom);
            bool isNew = log != null && !log.roomKeys.Contains(suite);
            if (isNew) log.roomKeys.Add(suite);
            Pawn[] two = { a, b };
            ThoughtDef od = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PitThought_HoneymoonWithMe");
            for (int i = 0; i < 2; i++)
            {
                Pawn p = two[i], other = two[1 - i];
                mem.holidayMood.Add(p.thingIDNumber);
                mem.dndHung[p.thingIDNumber] = now + SuiteTicks;
                PitThoughts.Give(p, "OS_PitThought_Honeymoon", 1);
                if (od != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(od, other);
            }
            GiveKey(a, map);
            MoteMaker.ThrowText(whale.DrawPos, map, "*just married*", 5f);
            Messages.Message(a.LabelShort + " and " + b.LabelShort + " came across the lobby of the drowned grand hotel together and the honeymoon axolotl turned, pink and slow and enormous, and looked at them, and was so plainly happy for them that they were, for a while, married again, for the first time: newlyweds, shy, in a hotel. A key came down to them on a ribbon of bubbles: " + suite + ". Through its keyhole: " + Inside(SuiteRoom) + ". Somebody had already hung DO NOT DISTURB on both of them." + (isNew ? " (" + log.roomKeys.Count + " of " + Rooms.Length + " keys.)" : ""), new LookTargets(a, b), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- check-out (round 859)
        static void CheckOut(Map map, PitLog log)
        {
            Pawn by = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) { by = p; break; }
            if (by == null) return;
            log.hotelCheckedOut = true;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && f.InMentalState && f.MentalState != null) f.MentalState.RecoverFromState();
            }
            int paid = 0;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.inventory == null) continue;
                var keys = new List<Thing>();
                foreach (Thing t in p.inventory.innerContainer) if (t.def.defName == KeyDef) keys.Add(t);
                foreach (Thing t in keys) { paid += t.stackCount; t.Destroy(DestroyMode.Vanish); }
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_CheckedOut", c.Map == map ? 1 : 0);
            ThingDef dd = DefDatabase<ThingDef>.GetNamedSilentFail(DeskDef);
            if (dd != null) foreach (Thing d in map.listerThings.ThingsOfDef(dd)) MoteMaker.ThrowText(d.DrawPos, map, "*ding*", 6f);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(BellDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            Find.LetterStack.ReceiveLetter("Check-out", col + " holds the keys to every room in the drowned grand hotel now, all sixteen of them, from Room 1 to the Penthouse: the bath still steaming, the letter half written, the chair that does not turn round, the honeymoon suite.\n\nAnd then, for the first time, somebody came out from behind the front desk. The night manager: a great silver grouper, old and grave, in a tailcoat of gill frills, with a pen behind its fin. It looked over the divers and opened the ledger and wrote, slowly, and turned the ledger round, and it was the bill. Every night anyone from " + col + " ever spent there, every meal under a silver dome, every chocolate on every pillow, every basket of fruit, and at the bottom, in red: Paid.\n\nIt held out its fin for the keys. " + (paid > 0 ? "The divers had " + paid + " between them, and it hung them back on their hooks one by one, and every hook had a key on it again." : "The divers had none on them, and it did not seem to mind; every hook had a key on it already.") + " Then it lifted the brass bell off the desk, the one every diver had rung, and put it in " + by.LabelShort + "'s hands, and said, quite clearly: we do hope you enjoyed your stay.\n\nThe lights in the lobby went down, one chandelier at a time, and the revolving door turned once, by itself, to let them out.\n\nAt home, every evening, the bell rings by itself, and dinner is served.\n\nThe hotel is closed for the season. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool CheckedOut(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.hotelCheckedOut;
        }

        // ---------------------------------------------------------------- lost luggage (round 858)
        static void LostLuggage(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> crabs = PitLido.Alive(map, CrabDef);
            if (crabs.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.luggageGiven.Contains(p.thingIDNumber)) continue;
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, LuggageReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                mem.luggageGiven.Add(p.thingIDNumber);
                ThingDef ad = null;
                for (int tries = 0; tries < 5 && ad == null; tries++) ad = DefDatabase<ThingDef>.GetNamedSilentFail(Luggage.RandomElement());
                Thing t = null;
                if (ad != null)
                {
                    t = ThingMaker.MakeThing(ad, ad.MadeFromStuff ? GenStuff.DefaultStuffFor(ad) : null);
                    CompQuality q = t.TryGetComp<CompQuality>();
                    if (q != null) q.SetQuality(QualityCategory.Good, ArtGenerationContext.Colony);
                    GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                }
                Pawn gone = Rand.Chance(DeadLine) ? PitStage.Mourned(p) : null;
                string room = Room(Rand.Range(0, Rooms.Length));
                string tag = gone != null ? gone.LabelShort + ", " + room : Guests.RandomElement() + ", " + room;
                PitThoughts.Give(p, "OS_PitThought_LostLuggage", gone != null ? 1 : 0);
                MoteMaker.ThrowText(c.DrawPos, map, "*lost property*", 4f);
                Messages.Message("A bellhop raccoon came scurrying across the drowned grand hotel's lobby to " + p.LabelShort + " with a suitcase held over its head that nobody had asked it to carry, and put it down at their feet, and waited, as if for a tip. The luggage tag read: " + tag + "." + (t != null ? " Inside, folded in tissue paper and quite dry: " + t.LabelNoCount + "." : " Inside: nothing but tissue paper.") + (gone != null ? " It is exactly the sort of thing " + gone.LabelShort + " used to wear." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- room service (round 851)
        static void Service(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> jellies = PitLido.Alive(map, ServiceDef);
            if (jellies.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.inventory == null || mem.roomServed.Contains(p.thingIDNumber)) continue;
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(p.Position, ServiceReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                int keys = 0;
                foreach (Thing t in p.inventory.innerContainer) if (t.def.defName == KeyDef) keys += t.stackCount;
                if (keys == 0) { if (Rand.Chance(0.25f)) MoteMaker.ThrowText(j.DrawPos, map, "*wrong room*", 2f); continue; }
                mem.roomServed.Add(p.thingIDNumber);
                bool lavish = keys >= LavishKeys;
                ThingDef md = lavish ? DefDatabase<ThingDef>.GetNamedSilentFail("MealLavish") : ThingDefOf.MealFine;
                if (md == null) md = ThingDefOf.MealFine;
                Thing meal = ThingMaker.MakeThing(md);
                if (!p.inventory.innerContainer.TryAdd(meal)) GenPlace.TryPlaceThing(meal, p.PositionHeld, map, ThingPlaceMode.Near);
                PitLog log = PitLog.Get;
                string room = log != null && log.roomKeys.Count > 0 ? log.roomKeys[Rand.Range(0, log.roomKeys.Count)] : "your room";
                PitThoughts.Give(p, "OS_PitThought_RoomService");
                MoteMaker.ThrowText(j.DrawPos, map, "*room service*", 4f);
                Messages.Message("A room-service pangolin came trundling along the drowned grand hotel and stopped in front of " + p.LabelShort + " exactly as if they were a door, and curled up, and waited, and then uncurled, slowly, like a silver cover lifted off a tray. Under it was " + md.label + ", hot, with a folded card: " + room + "." + (lavish ? " With " + keys + " keys on them, " + p.LabelShort + " is evidently a regular." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- turndown (round 852)
        static void Turndown(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> maids = PitLido.Alive(map, MaidDef);
            if (maids.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            ThingDef cd = DefDatabase<ThingDef>.GetNamedSilentFail(ChocDef);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.turnedDown.Contains(p.thingIDNumber)) continue;
                Pawn m = null;
                for (int i = 0; i < maids.Count; i++) if (maids[i].Position.InHorDistOf(p.Position, MaidReach)) { m = maids[i]; break; }
                if (m == null) continue;
                mem.turnedDown.Add(p.thingIDNumber);
                mem.dndHung[p.thingIDNumber] = now + MaidTicks;
                if (cd != null)
                {
                    Thing t = ThingMaker.MakeThing(cd);
                    if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                }
                PitThoughts.Give(p, "OS_PitThought_TurnedDown");
                MoteMaker.ThrowText(m.DrawPos, map, "*turndown service*", 4f);
                Messages.Message("A chambermaid magpie came along the corridor of the drowned grand hotel at night, neat in black and white, and turned " + p.LabelShort + " down as if they were a bed: smoothed them, folded back a corner of them, left a little chocolate shell in gold foil where a pillow would be, and hung a card on them. DO NOT DISTURB. For an hour the cassowary that reads those signs will leave them be.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- a good night's sleep (round 1566)
        // A diver the chambermaid has turned down who then sleeps on the layer sleeps as if in a made bed: SleepBonus
        // more rest every hotel tick, and the sign stays up while they sleep (NotDisturbed). When they wake, once a dive.
        static void SleepWell(Map map, PitMapMemory mem)
        {
            if (mem.turnedDown.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (!mem.turnedDown.Contains(p.thingIDNumber) || mem.sleptWell.Contains(p.thingIDNumber)) continue;
                bool asleep = !p.Downed && !p.Awake();
                if (asleep)
                {
                    if (!mem.sleptAsGuest.Contains(p.thingIDNumber)) mem.sleptAsGuest.Add(p.thingIDNumber);
                    if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel = Math.Min(1f, p.needs.rest.CurLevel + SleepBonus);
                    if (Rand.Chance(0.05f)) MoteMaker.ThrowText(p.DrawPos, map, "*zzz*", 2f);
                    continue;
                }
                if (!mem.sleptAsGuest.Contains(p.thingIDNumber) || p.Downed) continue;
                mem.sleptWell.Add(p.thingIDNumber);
                try
                {
                    PitThoughts.Give(p, "OS_PitThought_SleptLikeAGuest");
                    MoteMaker.ThrowText(p.DrawPos, map, "*good morning*", 4f);
                    Messages.Message(p.LabelShort + " woke on the carpet of the drowned grand hotel as if in a made bed, the corner folded back, the do-not-disturb sign still hanging on them and nothing disturbed. Somebody had been in while they slept and left the curtains just open, though there are no curtains, and no window. They have not slept so well in years.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] PitHotel.SleepWell: " + e, 81237601); }
            }
        }

        // ---------------------------------------------------------------- sleepwalkers (round 853)
        static void Sleepwalk(Map map, PitMapMemory mem)
        {
            // wake those who have got there, or been woken
            if (mem.sleepwalkTo.Count > 0)
            {
                foreach (int id in new List<int>(mem.sleepwalkTo.Keys))
                {
                    Pawn p = null;
                    foreach (Pawn q in map.mapPawns.FreeColonistsSpawned) if (q.thingIDNumber == id) { p = q; break; }
                    if (p == null) { mem.sleepwalkTo.Remove(id); continue; }
                    IntVec3 to = map.cellIndices.IndexToCell(mem.sleepwalkTo[id]);
                    bool walking = p.CurJob != null && p.CurJob.def == JobDefOf.Goto && !p.Drafted && !p.Downed;
                    if (walking && !p.Position.InHorDistOf(to, 1.9f)) continue;
                    mem.sleepwalkTo.Remove(id);
                    Wake(p, map);
                }
            }
            if (!PitBiomes.NightNow()) return;
            List<Pawn> squids = PitLido.Alive(map, WalkerDef);
            if (squids.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.Drafted || p.jobs == null || mem.sleepwalked.Contains(p.thingIDNumber)) continue;
                Pawn s = null;
                for (int i = 0; i < squids.Count; i++) if (squids[i].Position.InHorDistOf(p.Position, WalkReach)) { s = squids[i]; break; }
                if (s == null) continue;
                mem.sleepwalked.Add(p.thingIDNumber);
                IntVec3 from = p.Position;
                IntVec3 to;
                if (!CellFinder.TryFindRandomReachableNearbyCell(from, map, WalkMax, TraverseParms.For(p), c => c.Standable(map) && !c.Fogged(map) && !c.InHorDistOf(from, WalkMin), null, out to)) continue;
                try
                {
                    p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, to), JobCondition.InterruptForced);
                    if (s.jobs != null) s.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, to), JobCondition.InterruptForced);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] PitHotel.Sleepwalk: " + e, 81224183); continue; }
                mem.sleepwalkTo[p.thingIDNumber] = map.cellIndices.CellToIndex(to);
                MoteMaker.ThrowText(s.DrawPos, map, "*zzz*", 4f);
                Messages.Message("A sleepwalker sifaka went past " + p.LabelShort + " in the drowned grand hotel at night, sideways, in long slow bounds, arms out in front of it, and as it went by " + p.LabelShort + "'s eyes closed, and they put their own arms out, and followed it down the corridor.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        static void Wake(Pawn p, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.roomKeys.Contains(Room(i));
            if (isNew) log.roomKeys.Add(Room(i));
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(KeyDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel = Math.Min(1f, p.needs.rest.CurLevel + WakeRest);
            PitThoughts.Give(p, "OS_PitThought_Sleepwalked");
            MoteMaker.ThrowText(p.DrawPos, map, "*yawn*", 4f);
            Messages.Message(p.LabelShort + " woke up, rested, not where they had been. For a moment they were standing in " + Room(i) + " of the drowned grand hotel, which is not on the layer, and saw " + Inside(i) + "; and then they were standing on the carpet again, in the corridor, with the key to " + Room(i) + " in their hand." + (isNew ? " (" + log.roomKeys.Count + " of " + Rooms.Length + " keys.)" : ""), new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
        }

        // a diver with a do-not-disturb sign on them: the do-not-disturb cassowary does not start after them
        public static bool NotDisturbed(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null) return false;
            FishPawn fp = f as FishPawn;
            if (fp == null || fp.Fish == null || fp.Fish.defName != SharkDef) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return false;
            if (mem.turnedDown.Contains(d.thingIDNumber) && !d.Downed && !d.Awake()) return true;   // turned down and asleep: the sign stays up (round 1566)
            int until;
            return mem.dndHung.TryGetValue(d.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        // a hunter the doorman sent round the revolving door: it has forgotten what it was doing
        public static bool Spun(Pawn f, Map map)
        {
            if (f == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            return mem != null && mem.doorSpun.TryGetValue(f.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // The bell from the drowned hotel's front desk, at home (round 859): every evening at BellHour it rings and dinner is served.
    public class Building_PitServiceBell : Building
    {
        public const int BellHour = 19, BellKeep = 2, BellLavishEvery = 7;
        public const float BellReach = 2f;
        int lastDay = -1, meals;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osServiceBellDay", -1);
            Scribe_Values.Look(ref meals, "osServiceBellMeals", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != BellHour) return;
                lastDay = day;
                MoteMaker.ThrowText(DrawPos, Map, "*ding*", 4f);
                ThingDef fine = ThingDefOf.MealFine, lavish = DefDatabase<ThingDef>.GetNamedSilentFail("MealLavish");
                int there = 0;
                foreach (Thing t in Map.listerThings.ThingsOfDef(fine)) if (t.Position.InHorDistOf(Position, BellReach)) there += t.stackCount;
                if (lavish != null) foreach (Thing t in Map.listerThings.ThingsOfDef(lavish)) if (t.Position.InHorDistOf(Position, BellReach)) there += t.stackCount;
                if (there >= BellKeep) return;
                meals++;
                ThingDef md = lavish != null && meals % BellLavishEvery == 0 ? lavish : fine;
                GenPlace.TryPlaceThing(ThingMaker.MakeThing(md), Position, Map, ThingPlaceMode.Near);
                Room room = this.GetRoom();
                var there2 = new List<string>();
                if (room != null && !room.PsychologicallyOutdoors)
                    foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                    {
                        if (!p.Awake() || p.GetRoom() != room) continue;
                        PitThoughts.Give(p, "OS_PitThought_DinnerIsServed");
                        there2.Add(p.LabelShort);
                    }
                Messages.Message("The bell from the drowned hotel rang by itself, and dinner is served beside it: " + md.label + "." + (there2.Count > 0 ? " " + string.Join(", ", there2.ToArray()) + (there2.Count == 1 ? " was" : " were") + " there to hear it." : ""), new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the hotel's service bell: " + e, 81224186); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Room keys from the drowned hotel: " + (log != null ? log.roomKeys.Count : 0) + " of " + PitHotel.Rooms.Length + "\nGuests in the guest book: " + (log != null ? log.guestBook.Count : 0) + "\nDinners served: " + meals;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }

    // A room key from the drowned hotel, at home (round 1502): put an eye to the keyhole on the fob and look again.
    public class CompUseEffect_PitRoomKey : CompUseEffect
    {
        public const string ThoughtName = "OS_PitThought_ThroughTheKeyhole";
        public const float KeyholeJoy = 0.15f;

        static bool LookedToday(Pawn p)
        {
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(ThoughtName);
            return th != null && p.needs != null && p.needs.mood != null && p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(th) != null;
        }

        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            if (LookedToday(p)) return "Has looked through the keyhole already today. The room will keep.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                // one of the rooms the colony holds the key to; any room if the log has none
                PitLog log = PitLog.Get;
                var held = new List<int>();
                for (int i = 0; i < PitHotel.Rooms.Length; i++) if (log != null && log.roomKeys.Contains(PitHotel.Room(i))) held.Add(i);
                int r = held.Count > 0 ? held.RandomElement() : Rand.Range(0, PitHotel.Rooms.Length);
                bool uncanny = Array.IndexOf(PitHotel.Uncanny, r) >= 0;
                string seen = r < PitHotel.HomeRooms.Length ? string.Format(PitHotel.HomeRooms[r], usedBy.LabelShort) : PitHotel.Inside(r);
                if (usedBy.needs != null && usedBy.needs.joy != null)
                {
                    JoyKindDef kind = DefDatabase<JoyKindDef>.GetNamedSilentFail("Meditative");
                    usedBy.needs.joy.GainJoy(KeyholeJoy, kind != null ? kind : JoyKindDefOf.Social);
                }
                PitThoughts.Give(usedBy, ThoughtName, uncanny ? 1 : 0);
                if (usedBy.Spawned) MoteMaker.ThrowText(usedBy.DrawPos, usedBy.Map, uncanny ? "*looks away*" : "*peeks*", 4f);
                Messages.Message(usedBy.LabelShort + " sat down with a room key from the drowned grand hotel and put their eye to the keyhole on the brass fob, which is not how keys work, and looked into " + PitHotel.Room(r) + " again. It was a little later there than last time: " + seen + "." + (uncanny ? " They put the key down for a while after that." : " They watched it for a long time, quite happily."), new LookTargets(usedBy), uncanny ? MessageTypeDefOf.NeutralEvent : MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] a hotel room key at home: " + e, 81237290); } catch { } }
        }
    }
}
