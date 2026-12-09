// THE DROWNED GREENHOUSE (round 800), a stratum below the unbottom. A long glasshouse sunk whole: terracotta tiles
// (OS_PitGreenhouseTiles) between raised beds, panes of glass gone green overhead, a garden that has gone on growing
// upward into the water, and down the aisles wooden potting benches (OS_PitFeature_PottingBench) stacked with clay pots,
// a trowel, and seed packets that never rotted. By day potting crabs dig in the pots, greenfly jellies drift in clouds
// along the glass and ladybird snails climb the canes eating them; at night hawkmoth squid hang at the glass looking up
// at the colony's lamps, nightshade cuttles move among the beds, and the thorn shark, green as a rose stem, hunts the
// aisles. Very rarely the orchid whale lies along the roof and the whole house goes pink.
//  - THE SEED PACKETS (round 800). Every potting bench has seed packets on it. A diver who stands at a bench (within
//    Reach) BenchLooks looks takes a packet, once a dive each (packetTaken): one of Seeds, one the colony has not got
//    yet if there is one (PitLog.seedPackets keeps those). They learn PacketXp Plants and have "a seed packet"
//    (OS_PitThought_SeedPacket, +2); a new packet for the colony says so.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitGreenhouse
    {
        public const string Key = "Greenhouse", BenchDef = "OS_PitFeature_PottingBench", Tiles = "OS_PitGreenhouseTiles", WhaleDef = "Fish_Pit_OrchidWhale";
        public const float Reach = 1.5f, PacketXp = 400f;
        public const int BenchLooks = 2;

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
                Packet(p, b, map);
            }
        }

        // ---------------------------------------------------------------- the seed packets (round 800)
        static void Packet(Pawn p, Thing bench, Map map)
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Seeds.Length; i++) if (log == null || !log.seedPackets.Contains(Name(i))) fresh.Add(i);
            int s = fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Seeds.Length);
            bool isNew = log != null && !log.seedPackets.Contains(Name(s));
            if (isNew) log.seedPackets.Add(Name(s));
            if (p.skills != null) p.skills.Learn(SkillDefOf.Plants, PacketXp, false);
            PitThoughts.Give(p, "OS_PitThought_SeedPacket");
            MoteMaker.ThrowText(bench.DrawPos, map, "*" + Name(s) + "*", 4f);
            Messages.Message(p.LabelShort + " took a seed packet off a potting bench in the drowned greenhouse, paper gone soft as cloth but dry inside, somehow, the seeds rattling: " + Name(s).ToUpper() + ". On the back, in small print: " + Back(s) + "." + (isNew ? " (A new packet for the colony: " + log.seedPackets.Count + " of " + Seeds.Length + ".)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
