// THE DROWNED WATERMILL (round 1030), a stratum below the unbottom. A watermill sunk whole on a river that is not there
// any more: its wheel still turning slowly in the dark on no water at all, a dry millrace, a pair of millstones on the
// stone floor with a hopper over them (OS_PitFeature_Millstones), a sack hoist, worn flagstones white with old meal
// (OS_PitMillFlagstones), and stacked against the wall sixteen sacks of grain brought in to be ground and never
// collected, each with a name on its tag. By day millstone crabs, sack snails and chaff jellies; at night millrace
// eels, hopper cuttles, and the sluice shark, which hunts. Very rarely the waterwheel whale.
//  - A SACK GROUND (round 1030). A diver who stands at the millstones (within Reach) GrindLooks looks, once a dive each
//    (groundBy), reads the tag on one of Sacks, one the colony has not ground yet if any (PitLog.sacksGround), tips it
//    into the hopper and grinds it at last, for whoever brought it in. GrindJoy recreation and OS_PitThought_Ground (+3).
//    The first sack the colony ever grinds, the dry wheel outside turns over once with a sound like water.
//    ErrorOnce 81224293 (the tick hook in PitHunt).
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitMill
    {
        public const string Key = "Mill", StonesDef = "OS_PitFeature_Millstones", Floor = "OS_PitMillFlagstones", WhaleDef = "Fish_Pit_WaterwheelWhale";
        public const float Reach = 2.5f, GrindJoy = 0.15f;
        public const int GrindLooks = 2;

        // "whose grain|what it was for"
        public static readonly string[] Sacks = {
            "the Ashby farm|their winter's bread, enough for nine",
            "the widow Penrose|one sack of barley, all she had sown, for her own loaf",
            "the parson|flour for the harvest supper",
            "two brothers from up the valley|seed corn they meant to keep back, and ground by mistake, and argued over for years",
            "the baker in the square|his Saturday batch, the white loaves",
            "a girl of eleven|her first sack, from a strip of field her father gave her",
            "the workhouse|oatmeal for the porridge, the cheapest grade",
            "old Tom Haddow|rye, because his wife liked rye bread, the year after she died",
            "the miller's own family|nobody paid the miller, so his own sack was always last",
            "the big house on the hill|fine flour for cakes, sifted twice",
            "a carter passing through|meal for his horses, to be picked up on the way back",
            "the schoolmistress|a sack of wheat the children gleaned from the stubble",
            "the Morrows|their wedding cake",
            "the fishermen's wives|bread for the boats, for a long trip",
            "nobody|a sack with no name on the tag, only a drawing of a wheel",
            "the last sack brought in on the night the water came|the tag is wet and the name has run, and the sack is still warm"
        };

        public static string Whose(int i) { string s = Sacks[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string ForWhat(int i) { string s = Sacks[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(StonesDef);
            if (def == null) return;
            List<Thing> stones = map.listerThings.ThingsOfDef(def);
            if (stones.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.groundBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(stones, p.Position, Reach);
                if (t == null) { mem.stonesNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.stonesNear.TryGetValue(p.thingIDNumber, out n);
                mem.stonesNear[p.thingIDNumber] = ++n;
                if (n < GrindLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a tag on a sack*", 3f); continue; }
                mem.stonesNear.Remove(p.thingIDNumber);
                mem.groundBy.Add(p.thingIDNumber);
                Grind(p, t, map);
            }
        }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Sacks.Length; i++) if (log == null || !log.sacksGround.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Sacks.Length);
        }

        static void Grind(Pawn p, Thing stones, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.sacksGround.Count == 0;
            bool isNew = log != null && !log.sacksGround.Contains(Whose(i));
            if (isNew) log.sacksGround.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += GrindJoy;
            PitThoughts.Give(p, "OS_PitThought_Ground");
            MoteMaker.ThrowText(stones.DrawPos, map, "*the stones turn*", 5f);
            Messages.Message(p.LabelShort + " read the tag on a sack against the wall of the drowned watermill, brought in to be ground and never collected: " + Whose(i) + ", for " + ForWhat(i) + ". " + p.LabelShort + " tipped it into the hopper, and the stones turned for them, slow and heavy, and the meal came down warm into the trough below, ground at last." + (first ? " And outside, the dry wheel turned over once, all the way round, with a sound like water going over it." : "") + (isNew ? " (" + log.sacksGround.Count + " of " + Sacks.Length + " sacks.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
