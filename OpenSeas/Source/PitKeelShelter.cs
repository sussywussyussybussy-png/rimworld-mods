// UNDER THE KEELS (round 1285). In the upside-down sea, the boats' keels float on the bright floor, and a diver can get
// under one: a diver within a step of a keel (OS_PitFeature_Keel) is out of sight of the hunters there, the keel sharks
// above all (PitHunt.Hunt: Under). The first time a diver shelters on a dive, a message says so. And the first time
// anyone gets under each keel, something is found living or lodged up in the hull: a little silver from a drowned
// purse caught in the barnacles, an old knife, or a stowaway, an upside-down catfish that drops out and swims off.
// Not tested in the game. ErrorOnce 81224502. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitKeelShelter
    {
        public const string Biome = "Underside", Keel = "OS_PitFeature_Keel", Stowaway = "Fish_Pit_UpsideDownCatfish";
        static readonly HashSet<int> searched = new HashSet<int>();      // keels already looked into (not saved)
        static int toldMap = -1;

        public static Thing KeelBy(Pawn d, Map map)
        {
            foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(d))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int i = 0; i < here.Count; i++) if (here[i].def.defName == Keel) return here[i];
            }
            return null;
        }

        // the hunters cannot see a diver under a keel
        public static bool Under(Pawn d, Pawn hunter, Map map)
        {
            CesspitDive dive = CesspitDive.Get;
            if (dive == null || dive.layer != map || dive.biome != Biome || d == null || !d.Spawned) return false;
            return KeelBy(d, map) != null;
        }

        public static void Tick(Map map)
        {
            CesspitDive dive = CesspitDive.Get;
            if (dive == null || dive.layer != map || dive.biome != Biome) return;
            foreach (Pawn d in map.mapPawns.FreeColonistsSpawned)
            {
                if (d.Downed) continue;
                Thing keel = KeelBy(d, map);
                if (keel == null) continue;
                if (toldMap != map.uniqueID)
                {
                    toldMap = map.uniqueID;
                    Messages.Message(d.LabelShort + " has got in under a boat's keel, up against the barnacles where the hull meets the bright floor. Nothing hunting out there can see them in its shadow.",
                        new LookTargets(d), MessageTypeDefOf.NeutralEvent, false);
                }
                if (searched.Add(keel.thingIDNumber)) Search(d, keel, map);
            }
        }

        // what is found goes straight into the diver's pack: set down here, it would fall up (PitFallUp)
        static void Give(Pawn d, Thing t, Map map)
        {
            if (d.inventory == null || !d.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, d.Position, map, ThingPlaceMode.Near);
        }

        static void Search(Pawn d, Thing keel, Map map)
        {
            float r = Rand.Value;
            if (r < 0.35f)
            {
                Thing s = ThingMaker.MakeThing(ThingDefOf.Silver);
                s.stackCount = Rand.RangeInclusive(12, 45);
                Give(d, s, map);
                Messages.Message("Up in the barnacles of the keel " + d.LabelShort + " is under, a drowned purse is caught, still shut. There is silver in it, and it goes in their pack.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            }
            else if (r < 0.5f)
            {
                ThingDef knife = DefDatabase<ThingDef>.GetNamedSilentFail("MeleeWeapon_Knife");
                if (knife == null) return;
                Thing k = ThingMaker.MakeThing(knife, GenStuff.DefaultStuffFor(knife));
                Give(d, k, map);
                Messages.Message("Stuck in the keel " + d.LabelShort + " is under is an old sailor's knife, driven in up to the handle long ago. It comes out with a pull.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            }
            else if (r < 0.75f)
            {
                Pawn f = PitTricks.Make(Stowaway);
                IntVec3 c;
                if (f == null || !CellFinder.TryFindRandomCellNear(d.Position, map, 2, delegate(IntVec3 x) { return x.Standable(map) && x.GetFirstPawn(map) == null; }, out c)) return;
                GenSpawn.Spawn(f, c, map, Rot4.Random);
                Messages.Message("Something was living up in the keel " + d.LabelShort + " has got under: an upside-down catfish, the right way up for once, drops out of a crack in the hull and swims off belly-up.", new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
            }
        }
    }
}
