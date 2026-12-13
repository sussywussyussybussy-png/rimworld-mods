// FISHER'S EYE (FisherEye; FishGrade.fisher, read in FishGrade.RollOnce; patches on FishingUtility.GetCatchesFor,
// set from Cooking's patches). Whoever lands a fish has a hand in what it is. While the game works out a
// colonist's catch, that colonist is remembered, and every fish made in that moment is rolled with their Animals
// skill (the skill the game fishes by): at level 20 a fifth of the usual trash, three fifths of the poor, twice
// the prize fish and half as many legendary again; in proportion below that. An unskilled fisher rolls as
// before. Fish that come any other way (traders, butchery, the nets) are not touched.
//
// A legendary catch is told to the colony by name: who landed it, and what it looks like.
//
// FISHING THE SLICK (Cells_Post; see Leviathan.cs). The game's fishing work giver lists the cells a colonist may
// fish from. While a slick lies on that map, and the list has cells within it, only those are offered.
//
// FOLLOWING THE NOSE (Catches_Post; see Leviathan.cs): the colonist who smelt the slick today, fishing near it,
// lands a grade finer and now and then a lump of ambergris. THE SPARED SHIP'S WAKE: near a ship the whale spared
// today, one catch in four comes double.
//
// FISHING THE CRYSTAL WATER (PitShoreFishing.cs): on the cesspit's own map the catch is the cesspit's fish.
//
// The game's method is found by name; if it is not there the note in the log says so and nothing changes. The
// patch reads its arguments by position, not by name, so a renamed parameter does not break it.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class FisherEye
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            MethodInfo catches = AccessTools.Method(typeof(FishingUtility), "GetCatchesFor");
            if (catches == null)
            {
                notes.Add("cooking: the game's catch method was not found, so a fisher's skill does not move the grade of the fish");
                return;
            }
            try
            {
                Type giver = AccessTools.TypeByName("RimWorld.WorkGiver_Fish");
                MethodInfo cells = giver == null ? null : AccessTools.DeclaredMethod(giver, "PotentialWorkCellsGlobal");
                if (cells != null && typeof(IEnumerable<IntVec3>).IsAssignableFrom(cells.ReturnType))
                {
                    h.Patch(cells, null, new HarmonyMethod(typeof(FisherEye), "Cells_Post"));
                    notes.Add("cooking: fishers go to the slick while one lies in a fishing zone");
                }
                else notes.Add("cooking: the fishing work giver's list of cells was not found, so fishers do not seek out the slick");
            }
            catch (Exception e) { Log.Warning("[Open Seas] fishing the slick: " + e.Message); }
            h.Patch(catches, new HarmonyMethod(typeof(FisherEye), "Catches_Pre"), new HarmonyMethod(typeof(FisherEye), "Catches_Post"), null, new HarmonyMethod(typeof(FisherEye), "Catches_Final"));
            notes.Add("cooking: a fisher's Animals skill moves the grade of what they land");
        }

        public static IEnumerable<IntVec3> Cells_Post(IEnumerable<IntVec3> __result, object[] __args)
        {
            if (__result == null) return __result;
            try
            {
                Pawn p = null;
                for (int i = 0; __args != null && i < __args.Length && p == null; i++) p = __args[i] as Pawn;
                Map map = p == null ? null : p.Map;
                LeviathanSea sea = map == null ? null : LeviathanSea.For(map);
                if (sea == null || !sea.SlickOn) return __result;
                List<IntVec3> all = new List<IntVec3>(__result);
                List<IntVec3> inSlick = new List<IntVec3>();
                for (int i = 0; i < all.Count; i++) if (LeviathanSea.SlickAt(map, all[i])) inSlick.Add(all[i]);
                return inSlick.Count > 0 ? inSlick : all;
            }
            catch (Exception e)
            {
                Log.ErrorOnce("[Open Seas] fishing the slick: " + e, 81223642);
                return __result;
            }
        }

        public static void Catches_Pre(object[] __args)
        {
            FishGrade.fisher = null;
            if (__args == null) return;
            for (int i = 0; i < __args.Length; i++)
            {
                Pawn p = __args[i] as Pawn;
                if (p != null) { FishGrade.fisher = p; return; }
            }
        }

        public static void Catches_Post(object __result)
        {
            Pawn who = FishGrade.fisher;
            try { PitShoreFishing.Swap(who, __result as List<Thing>); }      // FISHING THE CRYSTAL WATER (PitShoreFishing.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] fishing the crystal water: " + e, 81224394); }
            FishGrade.fisher = null;
            try
            {
                List<Thing> got = __result as List<Thing>;
                if (who == null || got == null || !who.IsColonist) return;
                try { LeviathanSea sea = who.Map == null ? null : LeviathanSea.For(who.Map); if (sea != null) { sea.FollowedCatch(who, got); sea.WakeCatch(who, got); } }      // FOLLOWING THE NOSE, THE SPARED SHIP'S WAKE
                catch (Exception e) { Log.ErrorOnce("[Open Seas] following the nose: " + e, 81223819); }
                try { TickOff.Landed(who, got); }      // TICK IT OFF (CatchBoard.cs)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] ticking off the board: " + e, 81223905); }
                try { GotAway.Catch(who, got); }      // THE ONE THAT GOT AWAY (CatchBoard.cs)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the one that got away: " + e, 81241053); }
                try { TeachEye(who, got); }      // TEACHING THE EYE
                catch (Exception e) { Log.ErrorOnce("[Open Seas] teaching the eye: " + e, 81241056); }
                for (int i = 0; i < got.Count; i++)
                {
                    Thing t = got[i];
                    CompFishGrade c = t == null ? null : t.TryGetComp<CompFishGrade>();
                    if (c == null || c.grade < FishGrade.Legendary) continue;
                    c.caughtBy = who.LabelShortCap;         // THE TROPHY BOARD reads this
                    string look = FishGrade.LookLabel(c.look);
                    Messages.Message(who.LabelShortCap + " has landed a legendary fish: " + (look.Length == 0 ? "" : look + " ") + t.def.label + ". It will be talked of.", new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
                    break;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] telling of a legendary catch: " + e, 81223634); }
            try { if (who != null && who.IsColonist) LiveFish.Caught(who, __result as List<Thing>); }      // caught alive (LiveFish.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a catch caught alive: " + e, 81224315); }
        }

        // TEACHING THE EYE (backlog 72, cloud bar round, 13 Dec). Landing a prize or legendary fish teaches the fisher what
        // to look for: a burst of Animals experience (the skill fishing goes by here), twice as much for a legendary; and
        // one colonist watching from close by (within six cells, awake, on their feet) learns a third as much.
        public const float EyePrize = 600f, EyeWatch = 0.33f;
        static void TeachEye(Pawn who, List<Thing> got)
        {
            if (who == null || got == null || who.skills == null) return;
            int best = -1;
            for (int i = 0; i < got.Count; i++)
            {
                CompFishGrade c = got[i] == null ? null : got[i].TryGetComp<CompFishGrade>();
                if (c != null && c.grade > best) best = c.grade;
            }
            if (best < FishGrade.Prize) return;
            float xp = EyePrize * (best >= FishGrade.Legendary ? 2f : 1f);
            who.skills.Learn(SkillDefOf.Animals, xp, true);
            if (who.Spawned) MoteMaker.ThrowText(who.DrawPos, who.Map, "Learned what to look for", new Color(0.8f, 0.95f, 0.8f), 4f);
            if (!who.Spawned) return;
            foreach (Pawn p in who.Map.mapPawns.FreeColonistsSpawned)
            {
                if (p == who || p.skills == null || p.Downed || !p.Awake() || !p.Position.InHorDistOf(who.Position, 6f)) continue;
                p.skills.Learn(SkillDefOf.Animals, xp * EyeWatch, true);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "Watched it landed", new Color(0.8f, 0.95f, 0.8f), 3.5f);
                break;
            }
        }

        // whatever happened in there, nobody is remembered afterwards
        public static Exception Catches_Final(Exception __exception)
        {
            FishGrade.fisher = null;
            return __exception;
        }
    }
}
