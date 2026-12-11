// THE WHALE FALL TURNS (round 1276). The mourning whale's bones are a living place that changes: every Span days (all
// game long, not per dive) they turn between the squat lobsters' time and the bone worms' time. In the lobsters' time,
// the squat lobsters come in over the ribs by day (up to Most) and the bone worms thin out; in the worms' time, the worms
// grow thick on the ribs (OS_PitFeature_Rib) and the squat lobsters go into the cracks. Creatures leave only out of
// sight of the divers (no colonist within Unseen cells). A message when the party is there as it turns, and on the
// first look at each time. ErrorOnce 81224494. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitWhaleFallTurn
    {
        public const string Biome = "WhaleFall", Lobster = "Fish_Pit_SquatLobster", Worm = "Fish_Pit_BoneWorm", Rib = "OS_PitFeature_Rib";
        public const int Span = 3, Most = 6, Every = 2500;
        public const float Unseen = 14f;
        static readonly Dictionary<int, int> told = new Dictionary<int, int>();       // map -> the time last told of (not saved)

        public static bool WormsTime { get { return (GenDate.DaysPassed / Span) % 2 == 1; } }

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Biome || Find.TickManager.TicksGame % Every >= 250) return;
            ThingDef rib = DefDatabase<ThingDef>.GetNamedSilentFail(Rib);
            if (rib == null) return;
            List<Thing> ribs = map.listerThings.ThingsOfDef(rib);
            if (ribs.Count == 0) return;
            bool worms = WormsTime;
            int now = worms ? 1 : 0, was;
            if (map.mapPawns.FreeColonistsSpawnedCount > 0 && (!told.TryGetValue(map.uniqueID, out was) || was != now))
            {
                bool turned = told.ContainsKey(map.uniqueID);
                told[map.uniqueID] = now;
                Messages.Message(worms
                    ? (turned ? "The whale fall has turned: " : "It is the bone worms' time on the whale fall: ") + "they are coming up thick and red on the ribs, and the squat lobsters have gone into the cracks."
                    : (turned ? "The whale fall has turned: " : "It is the squat lobsters' time on the whale fall: ") + "they are swarming over the ribs, and the bone worms have shrunk back into the bone.",
                    new LookTargets(ribs[0]), MessageTypeDefOf.NeutralEvent, false);
            }
            string more = worms ? Worm : Lobster, fewer = worms ? Lobster : Worm;
            List<FishPawn> many = Of(map, more), few = Of(map, fewer);
            if (few.Count > 1)
                for (int i = 0; i < few.Count; i++)
                    if (!Seen(few[i])) { few[i].Destroy(DestroyMode.Vanish); break; }
            if (many.Count < Most && (worms || !PitBiomes.NightNow()))
            {
                Pawn w = PitTricks.Make(more);
                Thing at = ribs.RandomElement();
                IntVec3 c;
                if (w != null && CellFinder.TryFindRandomCellNear(at.Position, map, 2, delegate(IntVec3 x) { return x.Standable(map) && x.GetFirstPawn(map) == null; }, out c))
                    GenSpawn.Spawn(w, c, map, Rot4.Random);
            }
        }

        static List<FishPawn> Of(Map map, string defName)
        {
            var list = new List<FishPawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && f.Faction == null && f.Fish != null && f.Fish.defName == defName) list.Add(f);
            }
            return list;
        }

        // A bone worm on bones (the whale's ribs, a whale fall in small, the bone mound) is not on that place's roster,
        // but it stays there: CesspitFish.SlipAway leaves it.
        static readonly string[] bones = { Rib, PitSmallFall.Def, PitBoneMound.MoundDef };
        public static bool OnBones(Pawn p)
        {
            FishInfo info = FishKinds.OfRace(p.def);
            if (info == null || info.fish == null || info.fish.defName != Worm || !p.Spawned) return false;
            Map map = p.Map;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(p.Position, 3f, true))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int i = 0; i < here.Count; i++)
                    if (System.Array.IndexOf(bones, here[i].def.defName) >= 0) return true;
            }
            return false;
        }

        static bool Seen(Pawn f)
        {
            foreach (Pawn p in f.Map.mapPawns.FreeColonistsSpawned)
                if (p.Position.InHorDistOf(f.Position, Unseen)) return true;
            return false;
        }
    }
}
