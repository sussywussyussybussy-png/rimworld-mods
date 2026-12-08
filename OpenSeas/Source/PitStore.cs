// THE DROWNED DEPARTMENT STORE (round 750), a stratum below the unbottom. A great department store, sunk whole: six
// floors of it with the sea in all its windows, glass and mahogany counters, rails of coats, hatstands, a grand
// staircase nobody uses, and the escalators (OS_PitFeature_Escalator), which still run, clattering softly, always and
// only down. Its floor is shop carpet (OS_PitStoreCarpet). By day mannequin crabs pose in the windows, hatbox snails
// stack themselves on the counters and price-tag squid drift between the rails; at night the lift-operator angler
// rides the lift shaft calling the floors, fur-coat cuttles hang among the coats, and the floorwalker shark patrols the
// aisles and hunts. Very rarely the grotto seal sits in the grotto at the back of the toy floor.
//  - DOWN ONLY (round 750). A diver who stands at an escalator (within Reach) StepLooks looks is carried down: moved
//    to another escalator on the layer (a random one), at most once every RideGap ticks each (rode). Every ride goes
//    down one more floor (storeFloor, this dive), and a voice calls what is on it (Floors, and past the end of the
//    list, only the number). The diver "went down the escalator" (+2). The deepest floor the colony has ever reached
//    is kept (PitLog.storeDeepest), and a ride below it says so.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitStore
    {
        public const string Key = "Store", EscalatorDef = "OS_PitFeature_Escalator", Carpet = "OS_PitStoreCarpet", SealDef = "Fish_Pit_GrottoSeal";
        public const float Reach = 1.5f;
        public const int StepLooks = 2, RideGap = 2500;

        // What is on each floor, going down from the ground floor.
        static readonly string[] Floors =
        {
            "Ground floor: perfumery, gloves, umbrellas",
            "Lower ground floor: haberdashery, buttons, ribbons, thread",
            "Basement: kitchenware, china and glass",
            "Lower basement: hardware, lamps, keys cut while you wait",
            "Bargain basement: everything must go",
            "The bargain basement under the bargain basement: everything has gone, and come back",
            "The floor under that: odd gloves, single shoes, lids without jars",
            "Further down: things nobody wanted, at prices nobody can pay",
            "Further still: returns. Things brought back. Some of them by the sea",
            "The bottom floor: there is no bottom floor",
        };

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(EscalatorDef);
            if (def == null) return;
            List<Thing> escalators = map.listerThings.ThingsOfDef(def);
            if (escalators.Count < 2) return;
            int now = Find.TickManager.TicksGame;
            var divers = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
            foreach (Pawn p in divers)
            {
                if (p.Downed) continue;
                int last;
                if (mem.rode.TryGetValue(p.thingIDNumber, out last) && now - last < RideGap) continue;
                Thing on = Near(escalators, p.Position, Reach);
                if (on == null) { mem.stepOn.Remove(p.thingIDNumber); continue; }
                int n;
                mem.stepOn.TryGetValue(p.thingIDNumber, out n);
                mem.stepOn[p.thingIDNumber] = ++n;
                if (n < StepLooks) { MoteMaker.ThrowText(on.DrawPos, map, "*clatter*", 2f); continue; }
                mem.stepOn.Remove(p.thingIDNumber);
                mem.rode[p.thingIDNumber] = now;
                Ride(p, map, mem, on, escalators);
            }
        }

        static void Ride(Pawn p, Map map, PitMapMemory mem, Thing from, List<Thing> escalators)
        {
            var others = new List<Thing>();
            for (int i = 0; i < escalators.Count; i++) if (escalators[i] != from) others.Add(escalators[i]);
            Thing to = others.RandomElement();
            IntVec3 at;
            if (!CellFinder.TryFindRandomCellNear(to.Position, map, 2, c => c.Standable(map) && !c.Fogged(map), out at)) return;
            if (p.pather != null) p.pather.StopDead();
            p.Position = at;
            p.Notify_Teleported(false, false);
            int floor = mem.storeFloor++;
            string called = floor < Floors.Length ? Floors[floor] : "Floor " + (floor + 1) + " below the ground: nothing for sale, and the escalator goes on down";
            PitThoughts.Give(p, "OS_PitThought_Escalator");
            MoteMaker.ThrowText(p.DrawPos, map, "*going down*", 3f);
            PitLog log = PitLog.Get;
            bool deeper = false;
            if (log != null && floor + 1 > log.storeDeepest) { deeper = log.storeDeepest > 0; log.storeDeepest = floor + 1; }
            Messages.Message(p.LabelShort + " stepped onto an escalator in the drowned department store, and it carried them down, clattering, through the dark, and set them off on another floor, and a voice from nowhere, bubbling, said: \"" + called + ".\"" + (deeper ? " Nobody from the colony has been this far down the store before." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
