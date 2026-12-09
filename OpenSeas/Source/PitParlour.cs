// THE DROWNED ICE-CREAM PARLOUR (round 870), a stratum below the unbottom. An ice-cream parlour sunk whole: black and
// white tiles (OS_PitParlourTiles), little wire chairs and round marble tables, a soda fountain with its taps gone
// green, and here and there a long marble counter with tubs of ice cream under glass that has never melted
// (OS_PitFeature_IceCreamCounter). By day sundae crabs potter under the chairs, wafer jellies drift over the counters
// and sprinkle snails leave trails of hundreds and thousands; at night brain-freeze squid come out, cold behind the
// eyes, scoop cuttles smooth the tubs over, and the knickerbocker shark hunts the tiles. Very rarely the neapolitan
// whale drifts over the counter, as slowly as something melting.
//  - A SCOOP (round 870). A diver who waits at an ice-cream counter (within Reach) CounterLooks looks is handed a cone
//    across it, once a dive each (scoopFor): one of Flavours, one the colony has not tasted yet if any
//    (PitLog.flavoursTasted), a colour nobody has a name for (OS_PitIceCream, a sweet, new art). They taste it there and
//    then. OS_PitThought_NewFlavour (+3). ErrorOnce 81224190 (PitHunt).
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
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CounterDef);
            if (def == null) return;
            List<Thing> counters = map.listerThings.ThingsOfDef(def);
            if (counters.Count == 0) return;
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
                Scoop(p, c, map);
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

        static void Scoop(Pawn p, Thing counter, Map map)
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
            Messages.Message(p.LabelShort + " waited at the counter of the drowned ice-cream parlour, and after a while the scoop lifted itself out of its jug and went into a tub, and a cone came across the counter, a colour nobody has a name for. The little card in the tub said " + Flavour(i) + ". It tasted of " + Taste(i) + ". It did not melt." + (isNew ? " (" + log.flavoursTasted.Count + " of " + Flavours.Length + " flavours.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
