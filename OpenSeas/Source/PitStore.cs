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
//  - THE LIFT (round 751). The only way up in the store is the lift, and the lift-operator angler is the lift, or
//    runs it: a diver who comes within LiftReach of one alive is taken in, the brass gate clangs, "Going up", and they
//    are set down by another escalator a floor higher (storeFloor goes back one; the same RideGap as the escalators).
//    From the ground floor it goes to the top: the restaurant and the roof garden, where, once a dive (roofTea), there
//    is tea, "tea in the roof garden" (+3), and the floors start again from the ground.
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
        public const string LiftDef = "Fish_Pit_LiftAngler";
        public const float LiftReach = 2f;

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
                Pawn lift = LiftNear(map, p.Position);
                if (lift != null)
                {
                    mem.stepOn.Remove(p.thingIDNumber);
                    mem.rode[p.thingIDNumber] = now;
                    Up(p, map, mem, lift, escalators);
                    continue;
                }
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

        // ---------------------------------------------------------------- the lift (round 751)
        static Pawn LiftNear(Map map, IntVec3 at)
        {
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == LiftDef && f.Position.InHorDistOf(at, LiftReach)) return f;
            }
            return null;
        }

        static void Up(Pawn p, Map map, PitMapMemory mem, Pawn lift, List<Thing> escalators)
        {
            Thing to = escalators.RandomElement();
            IntVec3 at;
            if (!CellFinder.TryFindRandomCellNear(to.Position, map, 2, c => c.Standable(map) && !c.Fogged(map), out at)) return;
            MoteMaker.ThrowText(lift.DrawPos, map, "*CLANG* going up", 3f);
            if (p.pather != null) p.pather.StopDead();
            p.Position = at;
            p.Notify_Teleported(false, false);
            string called;
            bool tea = false;
            if (mem.storeFloor >= 2)
            {
                mem.storeFloor--;
                called = Floors[Math.Min(mem.storeFloor - 1, Floors.Length - 1)];
                if (mem.storeFloor - 1 >= Floors.Length) called = "Floor " + mem.storeFloor + " below the ground";
            }
            else
            {
                mem.storeFloor = 0;
                called = "Top floor: the restaurant, and the roof garden";
                if (!mem.roofTea) { mem.roofTea = true; tea = true; PitThoughts.Give(p, "OS_PitThought_RoofTea"); }
            }
            Messages.Message("The lift-operator angler in the drowned department store slid open its brass gate for " + p.LabelShort + ", CLANG, and shut it, and said in its voice like bubbles, \"Going up,\" and up they went, the only way up there is in the store, and the gate opened, and it said: \"" + called + ".\"" + (tea ? " There were tables out under the dark water, white cloths floating, and a pot of tea, still hot, and a plate of little cakes. Nobody else was there. " + p.LabelShort + " had tea." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
