// A WHITECOAT ON THE LEDGE (round 1268). On about one dive in three into the ice grotto by day, a harp seal pup lies
// out on the ice by the seals, alone (OS_PitHarpSealPup: a real animal, unlike the cesspit's swimming creatures, so
// it can be tamed the game's own way; wild and shy, so taming it is a small chance a try). A message says it is there.
// Tamed, it is the colony's: it goes down and up the hole with the party like everyone else, and when the last
// colonist leaves the first layer for the beach (or goes up the tether line), the colony's animals still on it come
// up with them (Bring), rather than being lost with the layer. It stays a fat white pup. ErrorOnce 81224489. Not
// tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitSealPup
    {
        public const string Kind = "OS_PitHarpSealPup", Seal = "Fish_Pit_HarpSeal";
        public const float Chance = 0.35f;
        static readonly HashSet<int> rolled = new HashSet<int>();

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != "Ice" || PitBiomes.NightNow() || rolled.Contains(map.uniqueID)) return;
            rolled.Add(map.uniqueID);
            if (!Rand.Chance(Chance)) return;
            PawnKindDef kind = DefDatabase<PawnKindDef>.GetNamedSilentFail(Kind);
            if (kind == null) return;
            IntVec3 near = IntVec3.Invalid;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                FishInfo i = FishKinds.OfRace(p.def);
                if (i != null && i.fish != null && i.fish.defName == Seal && !p.Dead) { near = p.Position; break; }
            }
            IntVec3 at;
            if (near.IsValid) { if (!CellFinder.TryFindRandomCellNear(near, map, 5, delegate(IntVec3 c) { return c.Standable(map) && c.GetFirstPawn(map) == null; }, out at)) return; }
            else if (!CellFinder.TryFindRandomCell(map, delegate(IntVec3 c) { return c.Standable(map) && c.GetFirstPawn(map) == null && !c.Fogged(map); }, out at)) return;
            Pawn pup = PawnGenerator.GeneratePawn(new PawnGenerationRequest(kind, null, PawnGenerationContext.NonPlayer, -1));
            GenSpawn.Spawn(pup, at, map);
            Messages.Message("A harp seal pup is lying out on the ice by itself, a fat white ball of fluff with great black eyes. It does not seem afraid. Someone patient might tame it.",
                new LookTargets(pup), MessageTypeDefOf.PositiveEvent, false);
        }

        // the colony's animals left on a layer as its last colonist leaves it come up too
        public static void Bring(Map from, Map surface)
        {
            if (from == null || surface == null) return;
            var left = new List<Pawn>();
            foreach (Pawn p in from.mapPawns.AllPawnsSpawned)
                if (p.Faction == Faction.OfPlayer && !p.Dead && p.RaceProps != null && p.RaceProps.Animal && !Mover.IsVehicle(p)) left.Add(p);
            for (int i = 0; i < left.Count; i++)
            {
                IntVec3 at = CesspitWhirl.SpotIn(surface);
                if (!at.IsValid) continue;
                try { CesspitDiving.Move(left[i], surface, at); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] an animal coming up: " + e, 81237057); }
            }
        }
    }
}
