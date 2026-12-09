// THE DROWNED CHEMIST'S SHOP (round 890), a stratum below the unbottom. A chemist's shop sunk whole: dark polished boards
// (OS_PitChemistBoards) with pools of coloured light lying on them from the carboys in the window, little wooden drawers
// to the ceiling each with a porcelain label, a brass weighing machine, and here and there a dispensing counter with a
// bell and a pestle and mortar on it (OS_PitFeature_DispensingCounter). By day pill crabs potter under the counters,
// carboy jellies hang green in the window and cough-drop snails creep along the drawers; at night leech squid go from
// jar to jar, pestle cuttles grind at the mortars, and the poison shark hunts by the coloured light. Very rarely the
// apothecary whale drifts along the drawers, looking for the right one.
//  - A REMEDY (round 890). A diver who waits at a dispensing counter (within Reach) BellLooks looks rings the bell,
//    once a dive each (dispensedFor), and is handed across the counter a little blue bottle with a label tied round
//    its neck: one of Remedies, a remedy for something nobody has ever had, one the colony has not been given yet if
//    any (PitLog.remediesGiven). OS_PitRemedy (a tonic, new art) and OS_PitThought_Dispensed (+3).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitChemist
    {
        public const string Key = "Chemist", CounterDef = "OS_PitFeature_DispensingCounter", Floor = "OS_PitChemistBoards", WhaleDef = "Fish_Pit_ApothecaryWhale";
        public const string RemedyDef = "OS_PitRemedy";
        public const float Reach = 1.5f;
        public const int BellLooks = 2;

        // "name|what it is for": sixteen remedies for things nobody has ever had.
        public static readonly string[] Remedies =
        {
            "Dr Halloran's Drops|for the feeling that you have left something switched on, somewhere, years ago",
            "Tincture of Low Tide|for dreaming you are late for something under the sea",
            "The Mariner's Linctus|for a cough you have not caught yet",
            "Essence of Sunday Afternoon|for Monday mornings, taken the night before",
            "Compound Syrup of Figs and Regret|for things you nearly said",
            "Miss Ashby's Restorative|for a heart that has been left out in the rain",
            "Spirit of Hartshorn and Hush|for hearing your own name called in an empty room",
            "The Grey Powders|for being the second person to think of something",
            "Oil of Long Ago|for not remembering the tune, only that there was one",
            "Elixir of the Right Word|for having it on the tip of your tongue",
            "Gentian Bitters No. 9|for a sweet tooth that will not stop",
            "Paregoric of Pebbles|for the weight in your pocket you cannot find",
            "Balm of Being Missed|for when nobody has written",
            "The Cure for Hiccups|which is the only one anybody has ever asked for, and it works",
            "Smelling Salts of the Deep|for fainting at the sight of the sea",
            "The Last Prescription|written out for somebody who never came to collect it",
        };
        public static string Remedy(int i) { string s = Remedies[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string For(int i) { string s = Remedies[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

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
                if (p.Downed || mem.dispensedFor.Contains(p.thingIDNumber)) continue;
                Thing c = Near(counters, p.Position, Reach);
                if (c == null) { mem.dispenseNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.dispenseNear.TryGetValue(p.thingIDNumber, out n);
                mem.dispenseNear[p.thingIDNumber] = ++n;
                if (n < BellLooks) { MoteMaker.ThrowText(c.DrawPos, map, "*ting*", 3f); continue; }
                mem.dispenseNear.Remove(p.thingIDNumber);
                mem.dispensedFor.Add(p.thingIDNumber);
                Dispense(p, c, map);
            }
        }

        // ---------------------------------------------------------------- a remedy (round 890)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Remedies.Length; i++) if (log == null || !log.remediesGiven.Contains(Remedy(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Remedies.Length);
        }

        static void Dispense(Pawn p, Thing counter, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.remediesGiven.Contains(Remedy(i));
            if (isNew) log.remediesGiven.Add(Remedy(i));
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(RemedyDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            PitThoughts.Give(p, "OS_PitThought_Dispensed");
            MoteMaker.ThrowText(counter.DrawPos, map, "*" + Remedy(i) + "*", 4f);
            Messages.Message(p.LabelShort + " rang the bell on the counter of the drowned chemist's shop, ting, and after a while one of the little drawers behind the counter slid open by itself, and then another, and the pestle went round in the mortar, and a little blue bottle came across the counter with a label tied round its neck in faded copperplate: " + Remedy(i) + ", " + For(i) + ". To be taken as required." + (isNew ? " (" + log.remediesGiven.Count + " of " + Remedies.Length + " remedies.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
