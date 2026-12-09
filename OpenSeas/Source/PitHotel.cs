// THE DROWNED GRAND HOTEL (round 850), a stratum below the unbottom. A grand hotel sunk whole: lobby carpet, red
// and gold, worn to the threads (OS_PitHotelCarpet), marble pillars, potted palms, a revolving door that still turns,
// and here and there a mahogany front desk with a brass bell on it and a board of room keys on hooks behind
// (OS_PitFeature_FrontDesk). By day bellhop crabs scurry about carrying things, room-service jellies drift the corridors
// and doorman snails stand by the doors; at night sleepwalker squid wander into rooms that are not theirs, chambermaid
// cuttles turn down the beds, and the do-not-disturb shark hunts the corridors. Very rarely the honeymoon whale drifts
// through the lobby, contented.
//  - RING FOR SERVICE (round 850). A diver who stands at a front desk (within Reach) DeskLooks looks rings the bell,
//    once a dive each (bellRungFor): nobody comes, and then a bellhop crab, or nobody, and a key is on the desk: one of
//    Rooms, one the colony does not hold yet if any (PitLog.roomKeys), on a heavy brass fob with the number on it
//    (OS_PitRoomKey, new art). Through the keyhole of that room, which is not on the layer, they see what is inside.
//    OS_PitThought_RangForService (+2). ErrorOnce 81224182.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitHotel
    {
        public const string Key = "Hotel", DeskDef = "OS_PitFeature_FrontDesk", Carpet = "OS_PitHotelCarpet", WhaleDef = "Fish_Pit_HoneymoonWhale";
        public const string KeyDef = "OS_PitRoomKey";
        public const float Reach = 1.5f;
        public const int DeskLooks = 2;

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
        public static string Room(int i) { string s = Rooms[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Inside(int i) { string s = Rooms[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(DeskDef);
            if (def == null) return;
            List<Thing> desks = map.listerThings.ThingsOfDef(def);
            if (desks.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.bellRungFor.Contains(p.thingIDNumber)) continue;
                Thing d = Near(desks, p.Position, Reach);
                if (d == null) { mem.deskNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.deskNear.TryGetValue(p.thingIDNumber, out n);
                mem.deskNear[p.thingIDNumber] = ++n;
                if (n < DeskLooks) { MoteMaker.ThrowText(d.DrawPos, map, "*ding?*", 3f); continue; }
                mem.deskNear.Remove(p.thingIDNumber);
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
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
