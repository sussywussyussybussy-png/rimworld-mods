// THE DROWNED APIARY (round 1090), a stratum below the unbottom. A cottage apiary sunk whole: a walled garden with lime
// trees, a row of straw skeps and white wooden hives on their benches, the smoker and the veil on a nail by the door, the
// honey extractor in the shed, a floor of old brick paths between the beds (OS_PitApiaryPaths), and on the bench by the
// skeps (OS_PitFeature_Skep) sixteen jars of honey put by for somebody and never fetched, each with a name on its label
// and a cloth cap tied on with string. By day comb crabs, smoke jellies and propolis snails; at night drone eels, swarm
// cuttles, and the queen shark, which hunts. Very rarely the hive whale.
//  - A JAR OPENED (round 1090). A diver who stands at the skeps (within Reach) OpenLooks looks, once a dive each
//    (jarOpenedBy), reads the label on one of Jars, one the colony has not opened yet if any (PitLog.jarsOpened), and
//    takes it down and opens it at last, for whoever it was put by for, and it is clear and golden and smells of the
//    lime trees in flower. OpenJoy recreation and OS_PitThought_JarOpened (+3). The first jar the colony ever opens,
//    every skep in the garden hums at once, as if the bees were home. ErrorOnce 81224348 (the tick hook in PitHunt).
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitApiary
    {
        public const string Key = "Apiary", SkepDef = "OS_PitFeature_Skep", Floor = "OS_PitApiaryPaths", WhaleDef = "Fish_Pit_HiveWhale";
        public const float Reach = 2.5f, OpenJoy = 0.15f;
        public const int OpenLooks = 2;

        // "whose it was|what it was put by for"
        public static readonly string[] Jars = {
            "the vicar|his Sunday tea, a spoonful in it, the way his mother made it",
            "the schoolchildren|the summer fete, to be sold by the spoonful for the new roof",
            "the beekeeper's sister|her sore throat, every winter, with lemon and hot water",
            "the miller's wife|the harvest supper, to go on the bread straight from the oven",
            "the doctor|his patients who could not afford a tonic, a jar left on the step",
            "the bride and groom|their wedding breakfast, the first comb of the year",
            "the old soldier|his pipe, a drop in the tobacco, the way they did it in the army",
            "the baby not yet born|its christening, put by a year early to be sure",
            "the lighthouse keeper|the long winter on the rock, when no boat could get out",
            "the travelling tinker|in fair exchange for mending the smoker, as every year",
            "the hospital|the children's ward, a spoon each after their medicine",
            "the squire|the hunt breakfast, which he never came to again after the fall",
            "the woman across the green|her husband's funeral tea, put by and never asked for",
            "the bees themselves|the hungry gap in early spring, the old way, so they would not starve",
            "the beekeeper's son|to take with him when he went to sea, and he never came back for it",
            "the night the water came|a jar still on the extractor, half full, its label not yet written"
        };

        public static string Whose(int i) { string s = Jars[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string ForWhat(int i) { string s = Jars[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(SkepDef);
            if (def == null) return;
            List<Thing> skeps = map.listerThings.ThingsOfDef(def);
            if (skeps.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.jarOpenedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(skeps, p.Position, Reach);
                if (t == null) { mem.skepNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.skepNear.TryGetValue(p.thingIDNumber, out n);
                mem.skepNear[p.thingIDNumber] = ++n;
                if (n < OpenLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a name on the label*", 3f); continue; }
                mem.skepNear.Remove(p.thingIDNumber);
                mem.jarOpenedBy.Add(p.thingIDNumber);
                Open(p, t, map);
            }
        }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Jars.Length; i++) if (log == null || !log.jarsOpened.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Jars.Length);
        }

        static void Open(Pawn p, Thing skep, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.jarsOpened.Count == 0;
            bool isNew = log != null && !log.jarsOpened.Contains(Whose(i));
            if (isNew) log.jarsOpened.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += OpenJoy;
            PitThoughts.Give(p, "OS_PitThought_JarOpened");
            MoteMaker.ThrowText(skep.DrawPos, map, "*lime flowers*", 5f);
            Messages.Message(p.LabelShort + " took a jar of honey down off the bench by the skeps in the drowned apiary, its cloth cap still tied on with string, and read the label: " + Whose(i) + ", for " + ForWhat(i) + ". Put by for them and never fetched. " + p.LabelShort + " untied the string and opened it at last, and it was clear and golden right through, and smelled of the lime trees in flower, and they had a spoonful for whoever it was meant for. Fetched at last." + (first ? " And as the first jar was opened, every skep in the walled garden hummed at once, low and warm, as if the bees were home." : "") + (isNew ? " (" + log.jarsOpened.Count + " of " + Jars.Length + " jars.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
