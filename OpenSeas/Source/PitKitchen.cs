// THE DROWNED KITCHEN (round 606), a stratum below the unbottom: a kitchen bigger than a town, with its stoves still lit
// and nobody cooking. Every 250 ticks on a cesspit layer, from PitHunt:
//  - LESSONS AT THE STOVE. A diver standing by a drowned stove (within two cells) learns cooking, as if somebody were
//    showing them: a little cooking experience every few seconds.
//  - THE NIGHT SHIFT. Once a night, after ten, while the colony is on the layer, somebody leaves a plate on one of the
//    stoves: a fine meal (now and then a lavish one), still warm. A message says where.
//  - THE STOCKPOT TURTLE (the rare visitor): divers within eight cells of it smell what is simmering in its shell
//    (+5). Butchered, it gives the meals that were in it (PitKeepsakes).
//  - THE RECIPE SHELVES (round 607). The first time the layer ticks, four old kitchen dressers are put up beside
//    stoves. A diver who stands at one searches it (one chance in four every few seconds) and finds an old recipe card:
//    the pit sushi counter learns one creature's next dish, as if Bank had imagined it (PitImagine.FromCard). Each
//    dresser has one card.
// What it remembers is kept with the layer (PitMapMemory). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitKitchen
    {
        public const string Key = "Kitchen", Stove = "OS_PitFeature_Stove", Turtle = "Fish_Pit_StockpotTurtle", Shelf = "OS_PitFeature_RecipeShelf";
        public const int Shelves = 4;
        public const float SearchChance = 0.25f;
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
            try { RecipeShelves(map, stoves, ours, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned kitchen's recipe shelves: " + e, 81224001); }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && f.Spawned && f.Fish != null && f.Fish.defName == Turtle) PitThoughts.Near(map, f.Position, Smell, "OS_PitThought_Stockpot");
            }
        }

        static void RecipeShelves(Map map, List<Thing> stoves, IReadOnlyList<Pawn> ours, PitMapMemory mem)
        {
            ThingDef shelfDef = DefDatabase<ThingDef>.GetNamedSilentFail(Shelf);
            if (shelfDef == null) return;
            if (!mem.shelved)
            {
                mem.shelved = true;
                var order = new List<Thing>(stoves);
                order.Shuffle();
                int put = 0;
                for (int i = 0; i < order.Count && put < Shelves; i++)
                {
                    IntVec3 at;
                    if (!CellFinder.TryFindRandomCellNear(order[i].Position, map, 3, c => c.Standable(map) && c.GetFirstBuilding(map) == null && !c.InHorDistOf(order[i].Position, 1.5f), out at)) continue;
                    GenSpawn.Spawn(ThingMaker.MakeThing(shelfDef), at, map, Rot4.North);
                    put++;
                }
            }
            if (ours.Count == 0 || PitImagine.Get == null) return;
            List<Thing> shelves = map.listerThings.ThingsOfDef(shelfDef);
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed || p.InMentalState) continue;
                for (int i = 0; i < shelves.Count; i++)
                {
                    Thing s = shelves[i];
                    if (mem.cards.Contains(s.thingIDNumber) || !s.Position.InHorDistOf(p.Position, 1.5f)) continue;
                    if (!Rand.Chance(SearchChance)) break;
                    mem.cards.Add(s.thingIDNumber);
                    ThingDef fish = PitImagine.Get.FromCard(p);
                    if (fish == null)
                        Messages.Message(p.LabelShort + " searches a drowned kitchen dresser and finds a recipe card, but the water has had the ink off it.", new LookTargets(s), MessageTypeDefOf.NeutralEvent, false);
                    return;
                }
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
