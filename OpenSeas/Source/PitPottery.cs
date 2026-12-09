// THE DROWNED POTTERY (round 1040), a stratum below the unbottom. A country pottery sunk whole: a bottle kiln whose
// fire was never lit for its last firing (OS_PitFeature_BottleKiln), kick wheels with a pot still on each, drying
// racks of greenware, a slip tank, a clay store, a brick floor gone soft with slip (OS_PitPotteryBrick), and along the
// shelves sixteen pots made to order and never fired, each with a name scratched into its foot. By day clay crabs,
// glaze snails and slip jellies; at night throwing eels, sagger cuttles, and the kiln shark, which hunts. Very rarely
// the bottle-kiln whale.
//  - A POT FIRED (round 1040). A diver who stands at the kiln (within Reach) FireLooks looks, once a dive each
//    (firedBy), reads the name on the foot of one of Pots, one the colony has not fired yet if any (PitLog.potsFired),
//    sets it in the kiln and fires it at last, for whoever ordered it. FireJoy recreation and OS_PitThought_Fired (+3).
//    The first pot the colony ever fires, smoke comes out of the top of the cold kiln, once, in a ring.
//    ErrorOnce 81224300 (the tick hook in PitHunt).
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitPottery
    {
        public const string Key = "Pottery", KilnDef = "OS_PitFeature_BottleKiln", Floor = "OS_PitPotteryBrick", WhaleDef = "Fish_Pit_BottleKilnWhale";
        public const float Reach = 2.5f, FireJoy = 0.15f;
        public const int FireLooks = 2;

        // "whose order|what it was for"
        public static readonly string[] Pots = {
            "the vicarage|a christening bowl, with the baby's name round the rim",
            "the dairy at Holm Farm|a cream pan, wide and shallow, the third they had ordered that year",
            "a sailor's mother|a jug with a ship on it, for when he came home",
            "the inn on the bridge|two dozen tankards, to replace the ones broken at the fair",
            "old Mrs Kettle|a teapot, because she would not have one without a chip in the spout and wanted one without",
            "the schoolroom|inkwells, forty of them, all the same",
            "a young couple|a set of plates with their two initials twined together",
            "the doctor|a row of jars for his ointments, with lids",
            "the potter's daughter|a money box shaped like a pig, that she had made herself on the small wheel",
            "the almshouses|a bread crock for each of the six cottages",
            "a farmer who never paid|a rhubarb forcer, and he did not pay for that one either",
            "the chapel|a vase for the window, for flowers on Sundays",
            "a boy saving up|a marble, one, glazed blue, for a penny",
            "the potter himself|a pot he had thrown just to see if he still could, the best he ever made",
            "nobody|a pot with no name on its foot, only a thumbprint",
            "the last pot thrown on the night the water came|the clay is still soft, and the wheel is still turning under it"
        };

        public static string Whose(int i) { string s = Pots[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string ForWhat(int i) { string s = Pots[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(KilnDef);
            if (def == null) return;
            List<Thing> kilns = map.listerThings.ThingsOfDef(def);
            if (kilns.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.firedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(kilns, p.Position, Reach);
                if (t == null) { mem.kilnNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.kilnNear.TryGetValue(p.thingIDNumber, out n);
                mem.kilnNear[p.thingIDNumber] = ++n;
                if (n < FireLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a name on a pot's foot*", 3f); continue; }
                mem.kilnNear.Remove(p.thingIDNumber);
                mem.firedBy.Add(p.thingIDNumber);
                Fire(p, t, map);
            }
        }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Pots.Length; i++) if (log == null || !log.potsFired.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Pots.Length);
        }

        static void Fire(Pawn p, Thing kiln, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.potsFired.Count == 0;
            bool isNew = log != null && !log.potsFired.Contains(Whose(i));
            if (isNew) log.potsFired.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += FireJoy;
            PitThoughts.Give(p, "OS_PitThought_Fired");
            MoteMaker.ThrowText(kiln.DrawPos, map, "*the kiln glows*", 5f);
            Messages.Message(p.LabelShort + " took a pot down from the shelves of the drowned pottery, made to order and never fired, and turned it over to read the name scratched into its foot: " + Whose(i) + ", " + ForWhat(i) + ". " + p.LabelShort + " set it in the bottle kiln and shut the door on it, and the kiln glowed for them, red and then orange and then white, without a stick of fuel, and when it cooled the pot rang like a bell when they tapped it. Fired at last." + (first ? " And out of the top of the cold kiln, once, came a ring of smoke, as if somebody had lit it after all." : "") + (isNew ? " (" + log.potsFired.Count + " of " + Pots.Length + " pots.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
