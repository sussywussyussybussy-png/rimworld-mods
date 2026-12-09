// THE DROWNED SMITHY (round 1050), a stratum below the unbottom. A village smithy sunk whole: a forge with its fire
// out, an anvil on its elm block (OS_PitFeature_Anvil), a quenching trough, bellows, tongs and hammers on the wall, a
// horseshoe nailed over the door, a cobbled floor gone black with scale (OS_PitSmithyCobbles), and on a nail by the
// forge sixteen jobs chalked on slates and never done, each with a name. By day anvil crabs, bellows jellies and
// horseshoe snails; at night tongs eels, quench cuttles, and the farrier shark, which hunts. Very rarely the shire
// whale.
//  - A JOB DONE (round 1050). A diver who stands at the anvil (within Reach) JobLooks looks, once a dive each
//    (smithedBy), reads one of Slates, one the colony has not done yet if any (PitLog.slatesDone), and does it at last
//    on the anvil, for whoever brought it in. SmithJoy recreation and OS_PitThought_Smithed (+3). The first job the
//    colony ever does, the anvil rings on by itself after the last stroke, a long clear note, all through the smithy.
//    ErrorOnce 81224309 (the tick hook in PitHunt).
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitSmithy
    {
        public const string Key = "Smithy", AnvilDef = "OS_PitFeature_Anvil", Floor = "OS_PitSmithyCobbles", WhaleDef = "Fish_Pit_ShireWhale";
        public const float Reach = 2.5f, SmithJoy = 0.15f;
        public const int JobLooks = 2;

        // "whose job|what it was"
        public static readonly string[] Slates = {
            "Bramley's carthorse|four new shoes, the old ones worn to nothing",
            "the widow at the mill|a hinge for her gate, so it would shut against the wind",
            "the rector|a new weathercock for the church, the old one shot through by boys",
            "Tom Fletcher|his grandfather's scythe, to be ground and set and put back as it was",
            "the school|a bell bracket, the bell having fallen on the inspector",
            "the coal merchant|a hoop for a cart wheel, and to be quick about it",
            "a little girl|a shoe for her pony, the small one, for the show",
            "the inn|a sign bracket shaped like a bunch of grapes, very fancy",
            "the doctor|a new tyre for his trap, on account of the hills",
            "two old sisters|a pair of fire irons, one each, exactly the same, or there would be trouble",
            "the blacksmith's own boy|his first horseshoe, to nail over his own door one day",
            "the carrier|a chain mended, three links gone",
            "a stranger|a key, to a lock he did not say where",
            "the lifeboat crew|a new ring for the boat's bow, to take the tow rope",
            "nobody|a slate with no name on it, only a horseshoe drawn the right way up for luck",
            "the last horse brought in on the night the water came|the slate is half wiped, and the forge is still warm"
        };

        public static string Whose(int i) { string s = Slates[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string What(int i) { string s = Slates[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(AnvilDef);
            if (def == null) return;
            List<Thing> anvils = map.listerThings.ThingsOfDef(def);
            if (anvils.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.smithedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(anvils, p.Position, Reach);
                if (t == null) { mem.anvilNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.anvilNear.TryGetValue(p.thingIDNumber, out n);
                mem.anvilNear[p.thingIDNumber] = ++n;
                if (n < JobLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*chalk on a slate*", 3f); continue; }
                mem.anvilNear.Remove(p.thingIDNumber);
                mem.smithedBy.Add(p.thingIDNumber);
                Smith(p, t, map);
            }
        }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Slates.Length; i++) if (log == null || !log.slatesDone.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Slates.Length);
        }

        static void Smith(Pawn p, Thing anvil, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.slatesDone.Count == 0;
            bool isNew = log != null && !log.slatesDone.Contains(Whose(i));
            if (isNew) log.slatesDone.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += SmithJoy;
            PitThoughts.Give(p, "OS_PitThought_Smithed");
            MoteMaker.ThrowText(anvil.DrawPos, map, "*ting, ting, ting*", 5f);
            Messages.Message(p.LabelShort + " took a slate off the nail by the forge of the drowned smithy, a job chalked up and never done: " + Whose(i) + ", " + What(i) + ". " + p.LabelShort + " took a hammer down off the wall and did it, there on the anvil, ting, ting, ting, and the iron came up red under the hammer with no fire in the forge at all, and when it was done they wiped the slate. Done at last." + (first ? " And after the last stroke the anvil rang on by itself, a long clear note, all through the smithy and out of the door." : "") + (isNew ? " (" + log.slatesDone.Count + " of " + Slates.Length + " jobs.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
