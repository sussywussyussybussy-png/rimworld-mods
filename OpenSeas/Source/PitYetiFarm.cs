// YETI CRAB FARMING (round 1240). The yeti crab farms bacteria in the hair of its arms over the brine vents' heat. One
// kept by the colony (tamed, lassoed: its faction is the player's) that is warm, standing within three cells of
// something that gives off heat (a heater, a campfire, a stove: anything with CompHeatPusher) or anywhere over 30
// degrees, grows a crop: after a day warm, a whole day of looks, it combs its arms clean and leaves 2 to 4 vent paste
// (OS_PitVentPaste, a raw food a cook can use as vegetables) at its feet. Progress is saved per crab; a crab that is cold
// keeps what it has grown. A message the first time this session. ErrorOnce 81224461. Not tested in the game. C# 5.
//  - PENNED CRABS TOO (round 1613). Most yeti crabs come home as live crabs (OS_Live_Fish_Pit_YetiCrab, LiveFish.cs) in a
//    sealed pit cage or a fish farm, never as tame animals, and those grew nothing. Now a live yeti crab sitting in a
//    cage (LiveFish.InPen) that is warm the same way (a heat pusher within Reach of its cell, or over Warmth there)
//    grows its crop too, on the same day of looks, and combs it out beside the cage ("*combs its arms*"): 1 to 3 paste,
//    a little less than a crab with room to wave its arms. Saved per live crab in the same table. ErrorOnce 81237840.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class PitYetiFarm : GameComponent
    {
        public const string Crab = "Fish_Pit_YetiCrab", Paste = "OS_PitVentPaste";
        public const int Looks = 24;                 // a day of 2500-tick looks
        public const float Warmth = 30f, Reach = 3f;

        Dictionary<int, int> grown = new Dictionary<int, int>();
        static bool told;

        public PitYetiFarm(Game g) { }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref grown, "osYetiGrown", LookMode.Value, LookMode.Value);
            if (grown == null) grown = new Dictionary<int, int>();
        }

        public override void GameComponentTick()
        {
            if (Find.TickManager.TicksGame % 2500 != 1240) return;
            try { Look(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] yeti crab farming: " + e, 81224461); }
        }

        static bool Warm(IntVec3 at, Map map)
        {
            if (at.GetTemperature(map) >= Warmth) return true;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(at, Reach, true))
            {
                if (!c.InBounds(map)) continue;
                Building b = c.GetFirstBuilding(map);
                ThingWithComps tw = b as ThingWithComps;
                if (tw != null && tw.GetComp<CompHeatPusher>() != null) return true;
            }
            return false;
        }

        // One more look for a crab (a pawn or a live crab in a cage, by its thing id): true when its crop is ready.
        bool Grow(int id)
        {
            int n;
            grown.TryGetValue(id, out n);
            n++;
            grown[id] = n < Looks ? n : 0;
            return n >= Looks;
        }

        void Combed(Thing crop, Vector3 drawAt, Map map, bool penned)
        {
            MoteMaker.ThrowText(drawAt, map, "*combs its arms*", new Color(0.95f, 0.95f, 0.85f), 2.5f);
            if (told) return;
            told = true;
            Messages.Message(penned
                ? "The yeti crab in its cage has combed a crop of vent paste out of the hair on its arms, grown in the warmth, and pushed it out between the bars."
                : "The yeti crab has combed a crop of vent paste out of the hair on its arms, grown in the warmth.", new LookTargets(crop), MessageTypeDefOf.PositiveEvent, false);
        }

        // PENNED CRABS TOO (round 1613): live yeti crabs kept in a cage on a warm spot.
        void LookPenned(Map map, ThingDef paste)
        {
            ThingDef crab = DefDatabase<ThingDef>.GetNamedSilentFail(Crab);
            ThingDef live = LiveFish.LiveOf(crab);
            if (live == null) return;
            List<Thing> kept = map.listerThings.ThingsOfDef(live);
            if (kept.Count == 0) return;
            List<Thing> ready = null;
            for (int i = 0; i < kept.Count; i++)
            {
                Thing t = kept[i];
                if (!t.Spawned || !LiveFish.InPen(t) || !Warm(t.Position, map)) continue;
                if (!Grow(t.thingIDNumber)) continue;
                if (ready == null) ready = new List<Thing>();
                ready.Add(t);
            }
            if (ready == null) return;
            for (int i = 0; i < ready.Count; i++)
            {
                Thing c = ready[i];
                Thing t = ThingMaker.MakeThing(paste);
                t.stackCount = Rand.RangeInclusive(1, 3) * Mathf.Max(1, c.stackCount);
                if (!GenPlace.TryPlaceThing(t, c.Position, map, ThingPlaceMode.Near)) continue;
                Combed(t, c.DrawPos, map, true);
            }
        }

        void Look()
        {
            ThingDef paste = DefDatabase<ThingDef>.GetNamedSilentFail(Paste);
            if (paste == null) return;
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                IReadOnlyList<Pawn> all = maps[m].mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++)
                {
                    FishPawn f = all[i] as FishPawn;
                    if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != Crab || f.Faction != Faction.OfPlayer) continue;
                    if (!Warm(f.Position, f.Map) || !Grow(f.thingIDNumber)) continue;
                    Thing t = ThingMaker.MakeThing(paste);
                    t.stackCount = Rand.RangeInclusive(2, 4);
                    GenPlace.TryPlaceThing(t, f.Position, f.Map, ThingPlaceMode.Near);
                    Combed(t, f.DrawPos, f.Map, false);
                }
                try { LookPenned(maps[m], paste); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] yeti crabs in a cage: " + e, 81237840); }
            }
        }
    }
}
