// THE LAMPLIGHTER'S ROUND (round 1169). The sunken city's lamplighter octopus carries its lamps along the streets at night
// (its moving light is PitLiveLight's); now it leaves them lit behind it. Each 250 ticks from PitHunt, on the sunken city
// at night: a lamplighter octopus beside a standing wall (not natural rock) may (one look in four) light a window there:
// a warm glow (OS_PitCityLamp) that stays where it is, "*lit*", unless there is a lamp within four cells already; at most
// fourteen on the layer. The first one lit on a visit gets a message. At dawn every window goes dark again.
// Per layer map, not saved (the lamps are things on the map, cleared by def). ErrorOnce 81224421. Not tested in the
// game. C# 5.
// LOOKING IN (round 1578). A diver who stands at one of those lit windows (within Beside of the lamp, which is by a wall) for
// InLooks looks running looks in, once a visit each: a little lit room, kept as somebody left it (Rooms), "looked in at a
// lit window" (OS_PitThought_LitWindow, +2), and WaveOdds somebody at the table inside looks up and lifts a hand (stage
// 1, +4). Per layer map, not saved. ErrorOnce 81237661.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitLamplighter
    {
        public const string Place = "City", Octopus = "Fish_Pit_LamplighterOctopus", Lamp = "OS_PitCityLamp";
        public const float Chance = 0.25f, Apart = 4f;
        public const int Max = 14;
        static readonly HashSet<int> told = new HashSet<int>();     // layer maps
        public const int InLooks = 2;
        public const float Beside = 1.5f, WaveOdds = 0.15f;
        static readonly Dictionary<long, int> atWindow = new Dictionary<long, int>();   // layer map and diver: looks
        static readonly HashSet<long> lookedIn = new HashSet<long>();
        static readonly string[] Rooms = {
            "a table laid for two, and both chairs pushed back, as if somebody had only just got up to see who was at the door",
            "a cat asleep on the sill, curled up tight, made of the same stone as the sill",
            "a kettle on a little stove, and the steam going up from its spout into the sea, and on up",
            "a bed made up very neatly, and a pair of shoes under it, side by side, waiting",
            "a clock on the mantel, going, and keeping some time of its own that is nobody else's",
            "a child's drawing pinned to the wall, of a house with all its windows lit",
            "a goldfish in a bowl on the table, in a room full of sea, looking out at them",
            "shelves of jars, a lamp turned low, and a letter half written on the table, the pen laid down across it",
            "an armchair by a cold grate, with the cushion still dented, and a pipe on the arm",
            "a coat on a hook by the door, and a hat on the hook above it, and an umbrella, just in case",
        };

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            ThingDef lampDef = DefDatabase<ThingDef>.GetNamedSilentFail(Lamp);
            if (lampDef == null) return;
            List<Thing> lamps = map.listerThings.ThingsOfDef(lampDef);
            if (!PitBiomes.NightNow())
            {
                for (int i = lamps.Count - 1; i >= 0; i--) if (!lamps[i].Destroyed) lamps[i].Destroy();
                return;
            }
            try { LookIn(map, lamps); }
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] looking in at a lit window: " + e, 81237661); }
            if (lamps.Count >= Max) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != Octopus || !BesideWall(f.Position, map)) continue;
                if (!Rand.Chance(Chance) || Near(lamps, f.Position)) continue;
                GenSpawn.Spawn(lampDef, f.Position, map);
                MoteMaker.ThrowText(f.DrawPos, map, "*lit*", new Color(1f, 0.84f, 0.55f), 2.5f);
                if (!told.Contains(map.uniqueID) && map.mapPawns.FreeColonistsSpawnedCount > 0)
                {
                    told.Add(map.uniqueID);
                    Messages.Message("The lamplighter octopus is going along the sunken city's streets, and behind it, one by one, the windows are lit.",
                        new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
                }
                return;
            }
        }

        // a diver stops at a lit window and looks in (round 1578)
        static void LookIn(Map map, List<Thing> lamps)
        {
            if (lamps.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                long key = (long)map.uniqueID * 100000000L + p.thingIDNumber;
                if (p.Downed || lookedIn.Contains(key)) continue;
                Thing lamp = null;
                for (int i = 0; i < lamps.Count; i++) if (!lamps[i].Destroyed && lamps[i].Position.InHorDistOf(p.Position, Beside)) { lamp = lamps[i]; break; }
                if (lamp == null) { atWindow.Remove(key); continue; }
                int n;
                atWindow.TryGetValue(key, out n);
                atWindow[key] = ++n;
                if (n < InLooks) { MoteMaker.ThrowText(p.DrawPos, map, "*looks in*", 2f); continue; }
                atWindow.Remove(key);
                lookedIn.Add(key);
                string room = Rooms[Rand.Range(0, Rooms.Length)];
                bool wave = Rand.Chance(WaveOdds);
                PitThoughts.Give(p, "OS_PitThought_LitWindow", wave ? 1 : 0);
                MoteMaker.ThrowText(lamp.DrawPos, map, wave ? "*a hand lifted*" : "*a lit room*", new Color(1f, 0.84f, 0.55f), 3f);
                Messages.Message(p.LabelShort + " has stopped at a window in the sunken city that the lamplighter octopus lit, and looked in. A little room, warm and yellow, and in it " + room + "."
                    + (wave ? " And somebody at the table, who had not been there a moment ago, looked up, and smiled, and lifted a hand, and " + p.LabelShort + " lifted theirs." : " Nobody home. Everybody here is always just out."),
                    new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        static bool BesideWall(IntVec3 at, Map map)
        {
            for (int k = 0; k < 4; k++)
            {
                IntVec3 c = at + GenAdj.CardinalDirections[k];
                if (!c.InBounds(map)) continue;
                Building e = c.GetEdifice(map);
                if (e != null && e.def.passability == Traversability.Impassable && e.def.building != null && !e.def.building.isNaturalRock) return true;
            }
            return false;
        }

        static bool Near(List<Thing> lamps, IntVec3 at)
        {
            for (int i = 0; i < lamps.Count; i++) if (lamps[i].Position.InHorDistOf(at, Apart)) return true;
            return false;
        }
    }
}
