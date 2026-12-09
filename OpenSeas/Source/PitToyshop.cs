// THE DROWNED TOYSHOP (round 820), a stratum below the unbottom. A toyshop sunk whole: varnished boards
// (OS_PitToyshopBoards) between tall wooden shelves of tin toys (OS_PitFeature_ToyShelf), every one of them wound up
// once and still going, very slowly, under the water: robots, drums, mice, buses, tops. By day tin soldier crabs march
// along the shelves, marble jellies roll about the floor and spinning top snails turn on the spot; at night jack-in-the-
// box squid spring out of the cracks in the floor, puppet cuttles move in jerks as if on strings, and the nutcracker
// shark, painted like a soldier, patrols the aisles. Very rarely the teddy seal sits on the bottom shelf, waiting.
//  - WINDING A TOY (round 820). A diver who stands at a shelf (within Reach) ShelfLooks looks takes down a tin toy and
//    winds it, once a dive each (toyWound): one of Toys, one the colony has not wound if any (PitLog.toysWound). It does
//    what it does, in a message; "wound a tin toy" (OS_PitThought_WoundAToy, +3) and ToyJoy recreation.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitToyshop
    {
        public const string Key = "Toyshop", ShelfDef = "OS_PitFeature_ToyShelf", Boards = "OS_PitToyshopBoards", SealDef = "Fish_Pit_TeddySeal";
        public const float Reach = 1.5f, ToyJoy = 0.25f;
        public const int ShelfLooks = 2;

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
            List<Thing> shelves = map.listerThings.ThingsOfDef(def);
            if (shelves.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.toyWound.Contains(p.thingIDNumber)) continue;
                Thing s = Near(shelves, p.Position, Reach);
                if (s == null) { mem.shelfNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.shelfNear.TryGetValue(p.thingIDNumber, out n);
                mem.shelfNear[p.thingIDNumber] = ++n;
                if (n < ShelfLooks) { MoteMaker.ThrowText(s.DrawPos, map, "*tick, tick*", 3f); continue; }
                mem.shelfNear.Remove(p.thingIDNumber);
                mem.toyWound.Add(p.thingIDNumber);
                Wind(p, s, map);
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

        static void Wind(Pawn p, Thing shelf, Map map)
        {
            int t = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.toysWound.Contains(Toy(t));
            if (isNew) log.toysWound.Add(Toy(t));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(ToyJoy, JoyKindDefOf.Meditative);
            PitThoughts.Give(p, "OS_PitThought_WoundAToy");
            MoteMaker.ThrowText(shelf.DrawPos, map, "*whirr*", 4f);
            Messages.Message(p.LabelShort + " took down " + Toy(t) + " from a shelf in the drowned toyshop and wound it, the key stiff and then easy, and put it down, and it " + Does(t) + "." + (isNew ? " (" + log.toysWound.Count + " of " + Toys.Length + " toys wound.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
