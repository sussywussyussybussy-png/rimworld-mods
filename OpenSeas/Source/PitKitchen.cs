// THE DROWNED KITCHEN (round 606), a stratum below the unbottom: a kitchen bigger than a town, with its stoves still lit
// and nobody cooking. Every 250 ticks on a cesspit layer, from PitHunt:
//  - LESSONS AT THE STOVE. A diver standing by a drowned stove (within two cells) learns cooking, as if somebody were
//    showing them: a little cooking experience every few seconds.
//  - THE NIGHT SHIFT. Once a night, after ten, while the colony is on the layer, somebody leaves a plate on one of the
//    stoves: a fine meal (now and then a lavish one), still warm. A message says where.
//  - THE STOCKPOT TURTLE (the rare visitor): divers within eight cells of it smell what is simmering in its shell
//    (+5). Butchered, it gives the meals that were in it (PitKeepsakes).
// What it remembers is kept with the layer (PitMapMemory). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitKitchen
    {
        public const string Key = "Kitchen", Stove = "OS_PitFeature_Stove", Turtle = "Fish_Pit_StockpotTurtle";
        public const float Lesson = 30f, Smell = 8f, LavishChance = 0.2f;

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef stoveDef = DefDatabase<ThingDef>.GetNamedSilentFail(Stove);
            List<Thing> stoves = stoveDef == null ? new List<Thing>() : map.listerThings.ThingsOfDef(stoveDef);
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.skills == null) continue;
                SkillRecord cook = p.skills.GetSkill(SkillDefOf.Cooking);
                if (cook == null || cook.TotallyDisabled) continue;
                for (int i = 0; i < stoves.Count; i++)
                    if (stoves[i].Position.InHorDistOf(p.Position, 2.5f)) { cook.Learn(Lesson, false); break; }
            }
            NightShift(map, stoves, ours, mem);
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && f.Spawned && f.Fish != null && f.Fish.defName == Turtle) PitThoughts.Near(map, f.Position, Smell, "OS_PitThought_Stockpot");
            }
        }

        static void NightShift(Map map, List<Thing> stoves, IReadOnlyList<Pawn> ours, PitMapMemory mem)
        {
            if (stoves.Count == 0 || ours.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(PitBiomes.Clock() ?? map);      // the layer keeps the surface's hours
            if (hour < 22 && hour >= 6) return;
            // the night is named by the day it began on
            int night = GenDate.DaysPassed - (hour < 6 ? 1 : 0);
            if (mem.plateNight == night) return;
            mem.plateNight = night;
            Thing stove = stoves.RandomElement();
            ThingDef meal = Rand.Chance(LavishChance) ? DefDatabase<ThingDef>.GetNamedSilentFail("MealLavish") : ThingDefOf.MealFine;
            if (meal == null) meal = ThingDefOf.MealFine;
            Thing plate = ThingMaker.MakeThing(meal);
            if (!GenPlace.TryPlaceThing(plate, stove.Position, map, ThingPlaceMode.Near)) return;
            Messages.Message("Somebody has left a plate on one of the drowned kitchen's stoves: " + Find.ActiveLanguageWorker.WithIndefiniteArticle(meal.label) + ", still warm. Nobody saw who.", new LookTargets(plate), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
