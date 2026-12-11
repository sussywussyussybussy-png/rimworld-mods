// THE WARDEN'S ROW (round 1279). In the egg orchard, an egg warden that dies leaves the egg trees near where it fell
// (within Row cells) unguarded. Until morning a diver who stands under one of those trees is sure to have its ripe
// eggs fall to them (three to six, more than a guarded tree gives); by morning (day again, and at least StripAfter
// ticks after the warden died) the egg thieves have stripped whatever is left: those trees are bare, there is jelly
// in the silt under them, and a few egg thieves are still nosing among the shells. Kept in PitMapMemory
// (wardensDead, unguarded, stripAfter). Called from PitOrchard.Tick. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitEggWarden
    {
        public const string Warden = "Fish_Pit_EggWarden", Thief = "Fish_Pit_EggThief";
        public const float Row = 10f;
        public const int StripAfter = 2500, MostThieves = 4;

        public static void Tick(Map map, PitMapMemory mem)
        {
            Died(map, mem);
            if (mem.unguarded.Count == 0) return;
            Grab(map, mem);
            if (!PitBiomes.NightNow() && Find.TickManager.TicksGame >= mem.stripAfter) Strip(map, mem);
        }

        static void Died(Map map, PitMapMemory mem)
        {
            List<Thing> corpses = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            for (int i = 0; i < corpses.Count; i++)
            {
                Corpse c = corpses[i] as Corpse;
                FishPawn f = c == null ? null : c.InnerPawn as FishPawn;
                if (f == null || f.Fish == null || f.Fish.defName != Warden || !c.Spawned || mem.wardensDead.Contains(f.thingIDNumber)) continue;
                mem.wardensDead.Add(f.thingIDNumber);
                ThingDef tree = DefDatabase<ThingDef>.GetNamedSilentFail(PitOrchard.Tree);
                if (tree == null) continue;
                int n = 0;
                List<Thing> trees = map.listerThings.ThingsOfDef(tree);
                for (int k = 0; k < trees.Count; k++)
                {
                    Thing t = trees[k];
                    if (!t.Position.InHorDistOf(c.Position, Row) || mem.picked.Contains(t.thingIDNumber) || mem.unguarded.Contains(t.thingIDNumber)) continue;
                    mem.unguarded.Add(t.thingIDNumber);
                    n++;
                }
                if (n == 0) continue;
                mem.stripAfter = Find.TickManager.TicksGame + StripAfter;
                if (map.mapPawns.FreeColonistsSpawnedCount > 0)
                    Messages.Message("The egg warden is dead, and its row of egg trees has nobody to guard it. The egg thieves will have stripped it by morning: whatever eggs are wanted from it, take them before then.",
                        new LookTargets(c), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        static void Grab(Map map, PitMapMemory mem)
        {
            ThingDef eggs = DefDatabase<ThingDef>.GetNamedSilentFail(PitLandmarks.Eggs);
            if (eggs == null) return;
            foreach (Pawn d in map.mapPawns.FreeColonistsSpawned)
            {
                if (d.Dead || d.Downed) continue;
                foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(d))
                {
                    if (!c.InBounds(map)) continue;
                    List<Thing> at = c.GetThingList(map);
                    for (int k = 0; k < at.Count; k++)
                    {
                        Thing t = at[k];
                        if (!mem.unguarded.Contains(t.thingIDNumber) || mem.picked.Contains(t.thingIDNumber)) continue;
                        mem.picked.Add(t.thingIDNumber);
                        Thing clutch = ThingMaker.MakeThing(eggs);
                        clutch.stackCount = Rand.RangeInclusive(3, 6);
                        GenPlace.TryPlaceThing(clutch, d.Position, map, ThingPlaceMode.Near);
                        MoteMaker.ThrowText(d.DrawPos, map, "*eggs, before the thieves*", 2.5f);
                    }
                }
            }
        }

        static void Strip(Map map, PitMapMemory mem)
        {
            var left = new List<Thing>();
            ThingDef tree = DefDatabase<ThingDef>.GetNamedSilentFail(PitOrchard.Tree);
            if (tree != null)
            {
                List<Thing> trees = map.listerThings.ThingsOfDef(tree);
                for (int k = 0; k < trees.Count; k++)
                    if (mem.unguarded.Contains(trees[k].thingIDNumber) && !mem.picked.Contains(trees[k].thingIDNumber)) left.Add(trees[k]);
            }
            mem.unguarded.Clear();
            if (left.Count == 0) return;
            ThingDef jelly = DefDatabase<ThingDef>.GetNamedSilentFail("Filth_Slime");
            for (int i = 0; i < left.Count; i++)
            {
                mem.picked.Add(left[i].thingIDNumber);
                if (jelly != null)
                    foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(left[i]))
                        if (c.InBounds(map) && c.Standable(map) && Rand.Chance(0.4f)) FilthMaker.TryMakeFilth(c, map, jelly, 1);
            }
            int thieves = System.Math.Min(MostThieves, 1 + left.Count / 2);
            for (int i = 0; i < thieves; i++)
            {
                Pawn w = PitTricks.Make(Thief);
                Thing at = left.RandomElement();
                IntVec3 c;
                if (w != null && CellFinder.TryFindRandomCellNear(at.Position, map, 2, delegate(IntVec3 x) { return x.Standable(map) && x.GetFirstPawn(map) == null; }, out c))
                    GenSpawn.Spawn(w, c, map, Rot4.Random);
            }
            if (map.mapPawns.FreeColonistsSpawnedCount > 0)
                Messages.Message("By morning the egg thieves have stripped the dead warden's row: " + left.Count + (left.Count == 1 ? " tree" : " trees") + " bare, jelly in the silt, and the thieves still nosing among the shells.",
                    new LookTargets(left[0]), MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
