// THE SALT CATHEDRAL (round 610), a stratum below the unbottom: a nave cut out of a mountain of rock salt, its pillars
// lit from inside, some of them worn into the shapes of people looking back. Every 250 ticks on a cesspit layer, from
// PitHunt:
//  - NOTHING ROTS HERE. Anything that would rot (a corpse, a catch, a meal) lying on the layer keeps: its rot is held
//    where it was when it came down.
//  - CATHEDRAL SALT. A diver standing at a salt pillar (within a step) chips at it, one chance in six every few seconds,
//    and brings away a handful of cathedral salt (OS_PitSalt), once a pillar. At the sushi bar a pinch goes over a plate
//    with no roe on it, a quarter-star better (PitFeast.Caviar).
//  - LIGHT THROUGH THE SALT. From eleven to one, divers who can see a pillar are glad of it (+5).
// What it remembers is kept with the layer (PitMapMemory: the pillars already chipped). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSalt
    {
        public const string Key = "Salt", Pillar = "OS_PitFeature_SaltPillar", Salt = "OS_PitSalt";
        public const float ChipChance = 1f / 6f, Light = 6f;

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            Keep(map);
            ThingDef pillarDef = DefDatabase<ThingDef>.GetNamedSilentFail(Pillar);
            if (pillarDef == null) return;
            List<Thing> pillars = map.listerThings.ThingsOfDef(pillarDef);
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            ThingDef saltDef = DefDatabase<ThingDef>.GetNamedSilentFail(Salt);
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed || p.InMentalState || saltDef == null) continue;
                for (int i = 0; i < pillars.Count; i++)
                {
                    Thing s = pillars[i];
                    if (mem.chipped.Contains(s.thingIDNumber) || !s.Position.InHorDistOf(p.Position, 1.5f)) continue;
                    if (!Rand.Chance(ChipChance)) break;
                    mem.chipped.Add(s.thingIDNumber);
                    Thing salt = ThingMaker.MakeThing(saltDef);
                    salt.stackCount = Rand.RangeInclusive(4, 9);
                    if (GenPlace.TryPlaceThing(salt, p.Position, map, ThingPlaceMode.Near))
                        Messages.Message(p.LabelShort + " chips at a salt pillar and brings away a handful of cathedral salt, rose and white." + (mem.chipped.Count == 1 ? " Close to, the pillar has a face." : ""), new LookTargets(salt), MessageTypeDefOf.PositiveEvent, false);
                    break;
                }
            }
            int hour = GenLocalDate.HourOfDay(PitBiomes.Clock() ?? map);
            if (hour >= 11 && hour < 13)
                for (int i = 0; i < pillars.Count; i++) PitThoughts.Near(map, pillars[i].Position, Light, "OS_PitThought_SaltLight");
        }

        // nothing rots: each rottable thing loses the rot it gained since the last look (a rare tick, 250 ticks)
        static void Keep(Map map)
        {
            List<Thing> all = map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver);
            for (int i = 0; i < all.Count; i++)
            {
                ThingWithComps t = all[i] as ThingWithComps;
                if (t == null) continue;
                CompRottable rot = t.GetComp<CompRottable>();
                if (rot != null && rot.RotProgress > 0f) rot.RotProgress = Mathf.Max(0f, rot.RotProgress - 250f);
            }
        }
    }
}
