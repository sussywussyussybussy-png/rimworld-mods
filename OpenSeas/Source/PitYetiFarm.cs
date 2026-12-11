// YETI CRAB FARMING (round 1240). The yeti crab farms bacteria in the hair of its arms over the brine vents' heat. One
// kept by the colony (tamed, lassoed: its faction is the player's) that is warm, standing within three cells of
// something that gives off heat (a heater, a campfire, a stove: anything with CompHeatPusher) or anywhere over 30
// degrees, grows a crop: after a day warm, a whole day of looks, it combs its arms clean and leaves 2 to 4 vent paste
// (OS_PitVentPaste, a raw food a cook can use as vegetables) at its feet. Progress is saved per crab; a crab that is cold
// keeps what it has grown. A message the first time this session. ErrorOnce 81224461. Not tested in the game. C# 5.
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

        static bool Warm(Pawn p)
        {
            Map map = p.Map;
            if (p.Position.GetTemperature(map) >= Warmth) return true;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(p.Position, Reach, true))
            {
                if (!c.InBounds(map)) continue;
                Building b = c.GetFirstBuilding(map);
                ThingWithComps tw = b as ThingWithComps;
                if (tw != null && tw.GetComp<CompHeatPusher>() != null) return true;
            }
            return false;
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
                    if (!Warm(f)) continue;
                    int n;
                    grown.TryGetValue(f.thingIDNumber, out n);
                    n++;
                    if (n < Looks) { grown[f.thingIDNumber] = n; continue; }
                    grown[f.thingIDNumber] = 0;
                    Thing t = ThingMaker.MakeThing(paste);
                    t.stackCount = Rand.RangeInclusive(2, 4);
                    GenPlace.TryPlaceThing(t, f.Position, f.Map, ThingPlaceMode.Near);
                    MoteMaker.ThrowText(f.DrawPos, f.Map, "*combs its arms*", new Color(0.95f, 0.95f, 0.85f), 2.5f);
                    if (!told)
                    {
                        told = true;
                        Messages.Message("The yeti crab has combed a crop of vent paste out of the hair on its arms, grown in the warmth.", new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
            }
        }
    }
}
