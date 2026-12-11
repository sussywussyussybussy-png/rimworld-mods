// A WHALE FALL IN SMALL (round 1273). A big carcass the scavengers came to (PitHunt.Scavenge, Watch) and that is left
// lying is picked to the bones: once it is BonesAt old (or dried out), it is gone and its bones lie where it was
// (OS_PitSmallFall, Building_PitSmallFall), with two bone worms (the bone choir's little red plumes) already on them.
// More come, one a day, up to MostWorms near the bones. The bones stay for the rest of the dive. A carcass taken or
// butchered first leaves nothing. ErrorOnce 81224493. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitSmallFall
    {
        public const string Def = "OS_PitSmallFall", Worm = "Fish_Pit_BoneWorm";
        public const int BonesAt = 40000, FirstWorms = 2, MostWorms = 5, WormEvery = 60000;
        static readonly Dictionary<int, Corpse> watched = new Dictionary<int, Corpse>();     // not saved: a reload forgets the carcasses being picked over

        public static void Watch(Corpse c)
        {
            if (c != null && !watched.ContainsKey(c.thingIDNumber)) watched[c.thingIDNumber] = c;
        }

        public static void Tick(Map map)
        {
            if (watched.Count > 0)
            {
                List<int> gone = null;
                foreach (KeyValuePair<int, Corpse> kv in watched)
                {
                    Corpse c = kv.Value;
                    if (c == null || c.Destroyed || !c.Spawned) { if (gone == null) gone = new List<int>(); gone.Add(kv.Key); continue; }
                    if (c.Map != map) continue;
                    CompRottable rot = c.TryGetComp<CompRottable>();
                    if (c.Age < BonesAt && (rot == null || rot.Stage != RotStage.Dessicated)) continue;
                    if (gone == null) gone = new List<int>();
                    gone.Add(kv.Key);
                    Bones(c, map);
                }
                if (gone != null) for (int i = 0; i < gone.Count; i++) watched.Remove(gone[i]);
            }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Def);
            if (def == null) return;
            List<Thing> falls = map.listerThings.ThingsOfDef(def);
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < falls.Count; i++)
            {
                Building_PitSmallFall f = falls[i] as Building_PitSmallFall;
                if (f == null || !f.Spawned || now - f.grew < WormEvery) continue;
                f.grew = now;
                if (WormsNear(f) < MostWorms) Worms(f.Position, map, 1);
            }
        }

        static void Bones(Corpse c, Map map)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Def);
            if (def == null) return;
            IntVec3 at = c.Position;
            string of = c.InnerPawn != null ? c.InnerPawn.LabelNoCount : "creature";
            if (at.GetEdifice(map) != null && !CellFinder.TryFindRandomCellNear(c.Position, map, 3, delegate(IntVec3 x) { return x.Standable(map) && x.GetEdifice(map) == null; }, out at)) return;
            c.Destroy();
            Building_PitSmallFall f = ThingMaker.MakeThing(def) as Building_PitSmallFall;
            if (f == null) return;
            f.of = of;
            f.grew = Find.TickManager.TicksGame;
            GenSpawn.Spawn(f, at, map);
            Worms(at, map, FirstWorms);
            if (map.mapPawns.FreeColonistsSpawnedCount > 0)
                Messages.Message("The scavengers have picked the " + of + "'s carcass down to the bones. The bones will stay, and there are bone worms on them already: a whale fall, in small.",
                    new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
        }

        static int WormsNear(Thing f)
        {
            int n = 0;
            IReadOnlyList<Pawn> all = f.Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn w = all[i] as FishPawn;
                if (w != null && !w.Dead && w.Fish != null && w.Fish.defName == Worm && w.Position.InHorDistOf(f.Position, 4f)) n++;
            }
            return n;
        }

        static void Worms(IntVec3 at, Map map, int n)
        {
            for (int i = 0; i < n; i++)
            {
                Pawn w = PitTricks.Make(Worm);
                IntVec3 c;
                if (w == null || !CellFinder.TryFindRandomCellNear(at, map, 2, delegate(IntVec3 x) { return x.Standable(map) && x != at && x.GetFirstPawn(map) == null; }, out c)) continue;
                GenSpawn.Spawn(w, c, map, Rot4.Random);
            }
        }
    }

    public class Building_PitSmallFall : Building
    {
        public string of = "creature";
        public int grew;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref of, "osFallOf", "creature");
            Scribe_Values.Look(ref grew, "osFallGrew", 0);
        }

        public override string LabelNoCount { get { return "bones of a " + of; } }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            string add = "Picked clean by the scavengers. Bone worms grow on it, a few more each day.";
            return string.IsNullOrEmpty(s) ? add : s + "\n" + add;
        }
    }
}
