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
//  - THE GARDENER'S SHED (round 801). At the start of a dive the gardener's shed (OS_PitFeature_GardenShed) stands
//    on an open cell by a wall at the far end (shedPlaced). A diver who stands at it KnockLooks looks knocks, once a
//    dive (shedKnocked): the door opens a crack, and a voice inside that nobody sees gives them a piece of Advice (one
//    the colony has not heard if any; PitLog.shedAdvice): "advice from the shed" (OS_PitThought_ShedAdvice, +2) and
//    AdviceXp Plants. At night the shed's window is lit, and nothing hunts a diver within ShedLight cells of it
//    (PitGreenhouse.ByTheShed, a per-pair skip in PitHunt).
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
        public const string ShedDef = "OS_PitFeature_GardenShed";
        public const int KnockLooks = 2;
        public const float AdviceXp = 300f, ShedLight = 3f;

        // What the voice in the gardener's shed says, through the crack of the door.
        public static readonly string[] Advice =
        {
            "Water in the evening, never at noon. The sun is cruel to wet leaves. Down here there is no sun, and I still do it.",
            "Talk to your tomatoes. It is not that they listen. It is that you stand next to them long enough to see what's wrong.",
            "Never plant mint in the open ground. Never. I did, once. Look around you.",
            "Sow thinly, and thin ruthlessly. A crowded row grows nothing well. Nor does a crowded house.",
            "Put the eggshells round the lettuces, for the snails. Not the red snails. Leave the red snails be.",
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
            "Go home before dark. The thorn shark does the pruning at night, and it is not particular about what.",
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

        // ---------------------------------------------------------------- the gardener's shed (round 801)
        static void Shed(Map map, PitMapMemory mem)
        {
            ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(ShedDef);
            if (sd == null) return;
            if (!mem.shedPlaced)
            {
                mem.shedPlaced = true;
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
