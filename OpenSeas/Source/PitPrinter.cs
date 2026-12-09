// THE DROWNED PRINTING WORKS (round 930), a stratum below the unbottom. A newspaper's printing works sunk whole: black
// boards sticky with old ink (OS_PitPrintworksBoards), a long room of iron hand presses gone to rust
// (OS_PitFeature_PrintingPress), type cases of tiny lead letters in shallow drawers, rollers and ink slabs, a
// guillotine, bales of soaked paper, and on the stone the last edition, half set. By day type crabs carry single
// letters about, ink jellies trail black through the water and galley snails creep along the benches with a page of
// set type on their backs; at night press squid clank where they hang, proof cuttles show pages in mirror writing,
// and the guillotine shark hunts. Very rarely the broadsheet whale comes through, as big as a newspaper unfolded.
//  - A HEADLINE PRINTED (round 930). A diver who stands at a press (within Reach) PressLooks looks, once a dive each
//    (pressedBy), finds a headline still locked in the forme, set in type on the night the water came and never
//    printed: one of Headlines, one the colony has not printed yet if any (PitLog.headlinesPrinted). They ink it and
//    pull the bar, and the press prints it, at last, and they read what it said underneath. PrintJoy recreation and
//    OS_PitThought_Printed (+3).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitPrinter
    {
        public const string Key = "Printworks", PressDef = "OS_PitFeature_PrintingPress", Floor = "OS_PitPrintworksBoards", WhaleDef = "Fish_Pit_BroadsheetWhale";
        public const float Reach = 1.5f, PrintJoy = 0.15f;
        public const int PressLooks = 3;

        // "HEADLINE|what it said underneath": sixteen headlines set in type for the edition the water stopped.
        public static readonly string[] Headlines =
        {
            "FINE WEATHER EXPECTED|for the regatta on Saturday, and the whole of the week after",
            "LOST DOG FOUND|safe and well under the bandstand, and very pleased with himself",
            "TOWN WINS CUP|by a goal in the last minute from the baker's boy, who has been carried round the square twice",
            "ALL SAFE|after the ferry's engine failed in the bay: every passenger towed home by the lifeboat in time for tea",
            "BABY AT THE LIGHTHOUSE|a girl, eight pounds, to be named after the boat",
            "PRIZE MARROW|the largest in the county's history, grown on an allotment behind the gasworks",
            "SCHOOL ROOF MENDED|and the children back in their classrooms on Monday, to their great disappointment",
            "WEDDING ON THE PIER|in the pouring rain, and nobody minded in the least",
            "THE MAYOR APOLOGISES|and, our reporter is able to confirm, means it",
            "LETTER DELIVERED|forty years late, to the right house, and opened by the right person",
            "RECORD CATCH|landed at dawn and shared out along the harbour wall, a fish for every door",
            "CHURCH PIANO TUNED|for the first time in living memory",
            "MISSING SAILOR HOME|walked up the high street in his sea boots with a parrot, and asked what was for dinner",
            "LIBRARY FINES FORGIVEN|for one week only: the books came back by the cartload",
            "STREET PARTY TONIGHT|everyone welcome, bring a chair",
            "THE WATER IS GOING DOWN|which was set in type on the last night, and locked in the forme, and never printed"
        };

        public static string Headline(int i) { string s = Headlines[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Under(int i) { string s = Headlines[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(PressDef);
            if (def == null) return;
            List<Thing> presses = map.listerThings.ThingsOfDef(def);
            if (presses.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.pressedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(presses, p.Position, Reach);
                if (t == null) { mem.pressNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.pressNear.TryGetValue(p.thingIDNumber, out n);
                mem.pressNear[p.thingIDNumber] = ++n;
                if (n < PressLooks) { MoteMaker.ThrowText(t.DrawPos, map, n == 1 ? "*clank*" : "*inking*", 3f); continue; }
                mem.pressNear.Remove(p.thingIDNumber);
                mem.pressedBy.Add(p.thingIDNumber);
                Print(p, t, map);
            }
        }

        // ---------------------------------------------------------------- a headline printed (round 930)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Headlines.Length; i++) if (log == null || !log.headlinesPrinted.Contains(Headline(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Headlines.Length);
        }

        static void Print(Pawn p, Thing press, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.headlinesPrinted.Contains(Headline(i));
            if (isNew) log.headlinesPrinted.Add(Headline(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += PrintJoy;
            PitThoughts.Give(p, "OS_PitThought_Printed");
            MoteMaker.ThrowText(press.DrawPos, map, "*" + Headline(i) + "*", 5f);
            Messages.Message(p.LabelShort + " stood at an iron press in the drowned printing works and found a headline still locked in the forme, set in type on the night the water came and never printed. " + p.LabelShort + " inked it and laid a sheet of soaked paper over it and pulled the bar, and the press printed it, at last: " + Headline(i) + ", " + Under(i) + "." + (isNew ? " (" + log.headlinesPrinted.Count + " of " + Headlines.Length + " headlines.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
