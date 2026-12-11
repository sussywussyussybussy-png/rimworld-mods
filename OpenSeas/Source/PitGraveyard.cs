// THE SHIP GRAVEYARD'S HOLDS (round 1166). "Every boat that ever went down the cesspit seems to have ended here." Each
// 250 ticks from PitHunt, on the ship graveyard:
//  - A diver standing beside wreck timbers (OS_PitFeature_Wreck) may (one chance in twenty a look) find something in
//    them: a rotted purse of silver, iron fittings, a sealed box of parts, a ship's medicine chest, now and then a little
//    gold. A small mote and a message telling what it was. Each timber gives once, at most four a visit to the layer.
//  - Now and then (one look in sixty) the timbers nearest a diver groan as something moves the water ("*groan*").
// Per layer map, not saved. ErrorOnce 81224418. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitGraveyard
    {
        public const string Place = "Graveyard", Timber = "OS_PitFeature_Wreck";
        public const float Chance = 1f / 20f, GroanChance = 1f / 60f, Near = 1.5f;
        public const int MaxPerVisit = 4;
        static readonly HashSet<int> searched = new HashSet<int>();               // timber thing ids
        static readonly Dictionary<int, int> found = new Dictionary<int, int>();   // layer map id -> finds this visit
        static readonly Color Weed = new Color(0.78f, 0.84f, 0.7f);

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            ThingDef timberDef = DefDatabase<ThingDef>.GetNamedSilentFail(Timber);
            if (timberDef == null) return;
            List<Thing> timbers = map.listerThings.ThingsOfDef(timberDef);
            int n;
            found.TryGetValue(map.uniqueID, out n);
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || p.Downed || !p.Awake()) continue;
                for (int j = 0; j < timbers.Count; j++)
                {
                    Thing t = timbers[j];
                    if (!p.Position.InHorDistOf(t.Position, Near)) continue;
                    if (Rand.Chance(GroanChance))
                        MoteMaker.ThrowText(t.DrawPos, map, "*groan*", new Color(0.7f, 0.66f, 0.58f), 2.5f);
                    if (n >= MaxPerVisit || searched.Contains(t.thingIDNumber) || !Rand.Chance(Chance)) break;
                    searched.Add(t.thingIDNumber);
                    found[map.uniqueID] = ++n;
                    Salvage(p, t, map);
                    break;
                }
            }
        }

        static void Salvage(Pawn p, Thing timber, Map map)
        {
            string what, def;
            int count;
            float r = Rand.Value;
            if (r < 0.35f) { def = "Silver"; count = Rand.RangeInclusive(15, 45); what = "a purse rotted to lace with the silver still in it"; }
            else if (r < 0.6f) { def = "Steel"; count = Rand.RangeInclusive(10, 25); what = "iron fittings off a hull, rusted but sound"; }
            else if (r < 0.78f) { def = "ComponentIndustrial"; count = Rand.RangeInclusive(1, 2); what = "a tarred box, still sealed, with machine parts packed in grease"; }
            else if (r < 0.92f) { def = "MedicineIndustrial"; count = Rand.RangeInclusive(1, 2); what = "a ship's medicine chest, the bottles corked and whole"; }
            else { def = "Gold"; count = Rand.RangeInclusive(3, 8); what = "a little gold, rings and a buckle, from someone who never came up"; }
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            if (td == null) return;
            Thing loot = ThingMaker.MakeThing(td);
            loot.stackCount = Mathf.Min(count, td.stackLimit);
            GenPlace.TryPlaceThing(loot, p.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(timber.DrawPos, map, "*found*", Weed, 2.5f);
            Messages.Message(p.LabelShort + " has felt about in the weed of a wreck in the ship graveyard and come out with " + what + ".",
                new LookTargets(loot), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
