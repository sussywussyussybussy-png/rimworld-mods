// THE DROWNED MOTOR GARAGE (round 1010), a stratum below the unbottom. A motor garage sunk whole on the corner of the
// square: two petrol pumps on the forecourt (OS_PitFeature_PetrolPump) with their glass globes still on top, a workshop
// with an inspection pit and a car still up on the ramp, stacks of tyres, oil-stained concrete (OS_PitGarageConcrete),
// and on the office wall a job board with sixteen job cards for cars booked in and never collected. By day spanner
// crabs, sump snails and inner-tube jellies; at night dipstick eels, goggle cuttles, and the tow-truck shark, which
// hunts. Very rarely the charabanc whale.
//  - A JOB DONE (round 1010). A diver who stands at a petrol pump (within Reach) JobLooks looks, once a dive each
//    (servicedBy), finds one of Jobs in the pump's little brass card holder, one the colony has not done yet if any
//    (PitLog.jobsDone), and does it at last, for whoever's car it was. JobJoy recreation and OS_PitThought_JobDone
//    (+3). The first job the colony ever does, out in the workshop the car on the ramp starts at the first turn and
//    sounds its horn once. ErrorOnce 81224277 (the tick hook in PitHunt).
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitGarage
    {
        public const string Key = "Garage", PumpDef = "OS_PitFeature_PetrolPump", Floor = "OS_PitGarageConcrete", WhaleDef = "Fish_Pit_CharabancWhale";
        public const float Reach = 2f, JobJoy = 0.15f, WhaleReach = 6f;
        public const int JobLooks = 2;

        // "whose car|what it needed": sixteen jobs booked in and never collected.
        public static readonly string[] Jobs =
        {
            "the doctor's little black saloon|new brake shoes, because she drove too fast to every birth",
            "the baker's van|a new clutch, from all the stopping and starting on the round",
            "the vicar's motorcycle and sidecar|a puncture mended, for the third time that month",
            "the bus to the next town|a new fan belt, before the hill",
            "the coal merchant's lorry|its springs seen to, under all that weight",
            "a young couple's first car, second-hand|everything, and they could pay for half of it",
            "the mayor's car, the one with the little flag|a polish for the carnival, no charge",
            "the ice-cream van|its chimes mended, which only played half a tune",
            "the fire engine|a new bell, and quick about it",
            "a salesman's car, not from round here|whatever would get him to the next town by nightfall",
            "the lifeboat's tractor|a new starter motor, before the winter",
            "the milk float|new batteries, because it had stopped halfway up the front",
            "an old lady's car she never drove|a run round the block every week, to keep it going",
            "the brass band's charabanc|a new tyre, before the outing",
            "the garage owner's own car|the service he never got round to, for twenty years",
            "the car brought in on the night the water came|nobody knows: the keys are still in it, and the job card is blank"
        };

        public static string Whose(int i) { string s = Jobs[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Needed(int i) { string s = Jobs[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(PumpDef);
            if (def == null) return;
            List<Thing> pumps = map.listerThings.ThingsOfDef(def);
            if (pumps.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.servicedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(pumps, p.Position, Reach);
                if (t == null) { mem.pumpNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.pumpNear.TryGetValue(p.thingIDNumber, out n);
                mem.pumpNear[p.thingIDNumber] = ++n;
                if (n < JobLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a card in the holder*", 3f); continue; }
                mem.pumpNear.Remove(p.thingIDNumber);
                mem.servicedBy.Add(p.thingIDNumber);
                DoJob(p, t, map);
            }
        }

        // ---------------------------------------------------------------- a job done (round 1010)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Jobs.Length; i++) if (log == null || !log.jobsDone.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Jobs.Length);
        }

        static void DoJob(Pawn p, Thing pump, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.jobsDone.Count == 0;
            bool isNew = log != null && !log.jobsDone.Contains(Whose(i));
            if (isNew) log.jobsDone.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += JobJoy;
            PitThoughts.Give(p, "OS_PitThought_JobDone");
            MoteMaker.ThrowText(pump.DrawPos, map, "*clank, clank*", 5f);
            Messages.Message(p.LabelShort + " found a job card, soft as cloth, in the little brass holder on a petrol pump on the forecourt of the drowned motor garage, for a car booked in and never collected: " + Whose(i) + ", which needed " + Needed(i) + ". " + p.LabelShort + " found the tools still laid out on the bench, and did the job at last, and signed the card, and hung it back up: DONE." + (first ? " And out in the workshop, the car up on the ramp, that nobody had touched since the night the water came, started at the first turn and sounded its horn once, as if to say thank you." : "") + (isNew ? " (" + log.jobsDone.Count + " of " + Jobs.Length + " jobs.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
