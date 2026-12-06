// THE CAT'S BOWL (OS_CatBowl, Building_CatBowl). A small dish on the floor that is a store for fish trimmings and
// nothing else. Stood within twelve cells of a sushi bar that has a cat (the stray that came to the back door), it
// does two things while there are trimmings in it. It keeps the cat close without anybody drawing a zone: a cat that
// has wandered more than six cells from the bowl, and is awake and on its feet, is walked back to it (checked every
// 250 ticks, the game's rare tick). And once a day the cat eats one trimming out of it. A cat fed at the bowl
// fifteen days running (a season) has two kittens, which are the colony's to keep or sell; a day with an empty bowl
// starts the count again. There are no more kittens while the colony already has six cats.
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Building_CatBowl : Building_Storage
    {
        public const int KittenDays = 15, MostCats = 6;
        public const float StrayAt = 6.9f;

        int fedDays;                // days running the cat has eaten here
        int fedDay = -1;            // the last day it did (absolute)

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref fedDays, "osFedDays");
            Scribe_Values.Look(ref fedDay, "osFedDay", -1);
        }

        Thing Trimmings()
        {
            if (!Spawned) return null;
            List<Thing> here = Position.GetThingList(Map);
            for (int i = 0; i < here.Count; i++)
                if (here[i] != null && here[i].def.defName == Cooking.ScrapsName) return here[i];
            return null;
        }

        // The cat of the nearest bar that has one and stands close enough.
        Pawn Cat()
        {
            if (!Spawned) return null;
            List<Building> all = Map.listerBuildings.allBuildingsColonist;
            for (int i = 0; i < all.Count; i++)
            {
                Building_SushiBar bar = all[i] as Building_SushiBar;
                if (bar == null || bar.cat == null || !bar.Position.InHorDistOf(Position, Building_SushiBar.CatRange)) continue;
                Pawn c = bar.cat;
                if (c.Dead || !c.Spawned || c.Map != Map) continue;
                return c;
            }
            return null;
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                int today = Find.TickManager.TicksGame / 60000;
                if (fedDay >= 0 && today > fedDay + 1) fedDays = 0;         // a day went by with nothing eaten
                Pawn cat = Cat();
                Thing food = Trimmings();
                if (cat == null || food == null) return;
                if (cat.Downed || !cat.Awake() || cat.InMentalState) return;
                if (!cat.Position.InHorDistOf(Position, StrayAt))
                {
                    if (cat.CurJobDef == JobDefOf.Goto || !cat.CanReach(Position, PathEndMode.Touch, Danger.Some)) return;
                    IntVec3 near;
                    Map map = Map;
                    if (CellFinder.TryFindRandomCellNear(Position, map, 2, delegate(IntVec3 c) { return c.Standable(map) && !c.Fogged(map) && cat.CanReach(c, PathEndMode.OnCell, Danger.Some); }, out near))
                        cat.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, near), JobCondition.InterruptForced, null, false, true);
                    return;
                }
                if (fedDay == today) return;
                fedDay = today;
                fedDays++;
                if (food.stackCount > 1) food.stackCount--; else food.Destroy(DestroyMode.Vanish);
                if (cat.needs != null && cat.needs.food != null) cat.needs.food.CurLevel += 0.3f;
                MoteMaker.ThrowText(cat.DrawPos, Map, "Fed at the bowl", new Color(1f, 0.9f, 0.6f), 3.5f);
                if (fedDays >= KittenDays) Kittens(cat);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cat's bowl: " + e, 81223451); }
        }

        void Kittens(Pawn cat)
        {
            fedDays = 0;
            int cats = 0;
            List<Pawn> mine = Map.mapPawns.SpawnedPawnsInFaction(Faction.OfPlayer);
            for (int i = 0; i < mine.Count; i++) if (mine[i].kindDef == cat.kindDef) cats++;
            if (cats >= MostCats) return;
            for (int k = 0; k < 2; k++)
            {
                Pawn kitten = PawnGenerator.GeneratePawn(cat.kindDef, Faction.OfPlayer);
                kitten.ageTracker.AgeBiologicalTicks = 60000L * 6;
                kitten.ageTracker.AgeChronologicalTicks = 60000L * 6;
                GenSpawn.Spawn(kitten, cat.Position, Map);
            }
            Find.LetterStack.ReceiveLetter("Kittens at the bar", cat.LabelShort + " has been fed at the bowl every day for a season, and has brought two kittens to it. They are the colony's, to keep or to sell.", LetterDefOf.PositiveEvent, new LookTargets(cat));
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string line;
            if (Cat() == null) line = "No bar with a cat within " + Mathf.RoundToInt(Building_SushiBar.CatRange) + " cells.";
            else if (Trimmings() == null) line = "Empty: the cat is free to wander. Fed " + fedDays + " of " + KittenDays + " days.";
            else line = "Keeps the cat near. Fed " + fedDays + " of " + KittenDays + " days running (then kittens).";
            return b.NullOrEmpty() ? line : b + "\n" + line;
        }
    }
}
