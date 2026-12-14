// SPECIES EVENTS, XXX (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first twenty-nine sets (PitSpeciesEvents.cs, II to XXIX): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four
// are for the night creatures of stratum life XXXVIII.
//
//  - THE LOST BALL (the pinsetter crab, the drowned bowling alley): a pinsetter crab within five cells of a diver, one
//    check in eight: it rolls a ball back up the return, and in one of the finger holes is a ring somebody lost bowling
//    a long time ago: RingMin to RingMax gold. A message.
//  - SAILING BY (the forecast flounder, the drowned weather station): a forecast flounder within five cells of a diver,
//    one check in eight: somewhere the pips go, and the shipping forecast is read out, slowly, all of it, every sea area
//    on the flounder's back in turn; and every diver within eight cells of it is lulled, and rested by it
//    (rest +SailingRest). A message.
//  - THE HORN (the oil-can puffer, the drowned motor garage): two oil-can puffers or more on the layer and one within
//    five cells of a diver, one check in eight, while some wild creature is within HornReach cells of the diver: they
//    oil the car on the ramp until it starts; its headlights come on and it sounds its horn, and every wild creature
//    within HornReach cells is stunned by it for HornStun ticks (not a leviathan). A message.
//  - THE LAUNCH (the caulking eel, the drowned boatyard): two caulking eels or more on the layer and one within five
//    cells of a diver, one check in eight: the half-built boat, caulked tight at last, slides off its cradle down the
//    slipway into the dark, and every diver within eight cells cheers it off (OS_PitThought_TheLaunch, +4, a day); the
//    cradle it leaves is broken up, LaunchWoodMin to LaunchWoodMax wood. A message.
//
// ErrorOnce 81241364 (81241365 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXX
    {
        public const string Pinsetter = "Fish_Pit_PinsetterCrab", Forecast = "Fish_Pit_ForecastFlounder", OilCan = "Fish_Pit_OilCanPuffer", Caulking = "Fish_Pit_CaulkingEel";
        public const string LaunchThought = "OS_PitThought_TheLaunch";
        public const int RingMin = 3, RingMax = 6, HornStun = 180, LaunchWoodMin = 12, LaunchWoodMax = 25;
        public const float Wide = 8f, SailingRest = 0.2f, HornReach = 12f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1700; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn pin = null, forecast = null, oil = null, caulk = null;
            int oils = 0, caulks = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Pinsetter) { if (pin == null || Nearest(divers, f) < Nearest(divers, pin)) pin = f; }
                else if (d == Forecast) { if (forecast == null || Nearest(divers, f) < Nearest(divers, forecast)) forecast = f; }
                else if (d == OilCan) { oils++; if (oil == null || Nearest(divers, f) < Nearest(divers, oil)) oil = f; }
                else if (d == Caulking) { caulks++; if (caulk == null || Nearest(divers, f) < Nearest(divers, caulk)) caulk = f; }
            }
            try
            {
                if (pin != null) Ball(map, pin, divers);
                if (forecast != null) Sailing(map, forecast, divers);
                if (oil != null && oils >= 2) Horn(map, oil, divers);
                if (caulk != null && caulks >= 2) Launch(map, caulk, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXX): " + e, 81241364); }
        }

        static bool Wild(FishPawn f) { return f != null && !f.Dead && f.Spawned && f.Fish != null && f.Faction == null; }

        static bool Able(Pawn p) { return p != null && p.Spawned && !p.Dead && !p.Downed && p.RaceProps.Humanlike; }

        static float Nearest(List<Pawn> divers, Thing t)
        {
            float best = 9999f;
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i])) best = Mathf.Min(best, (divers[i].Position - t.Position).LengthHorizontal);
            return best;
        }

        static Pawn Near(List<Pawn> divers, IntVec3 c, float r)
        {
            Pawn best = null; float bd = r + 1f;
            for (int i = 0; i < divers.Count; i++)
            {
                if (!Able(divers[i])) continue;
                float dd = (divers[i].Position - c).LengthHorizontal;
                if (dd <= r && dd < bd) { best = divers[i]; bd = dd; }
            }
            return best;
        }

        static void Remember(Pawn p, string def)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        static void Drop(Map map, ThingDef def, int count, IntVec3 at)
        {
            if (def == null || count <= 0) return;
            Thing t = ThingMaker.MakeThing(def);
            t.stackCount = count;
            GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
        }

        // ---- the lost ball
        static void Ball(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("ball")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("ball");
            int n = Rand.RangeInclusive(RingMin, RingMax);
            Drop(map, ThingDefOf.Gold, n, who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*a lost ring*", new Color(1f, 0.85f, 0.4f), 3.5f);
            Messages.Message("The pinsetter crab rolled a ball back up the return of the drowned bowling alley to " + who.LabelShort + ", a heavy old black one with a name scratched on it; and in one of its finger holes, stuck fast, was a gold ring somebody lost bowling a long time ago, and never came back for.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- sailing by
        static void Sailing(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("sailing")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("sailing");
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || p.needs == null || p.needs.rest == null || !p.Position.InHorDistOf(f.Position, Wide)) continue;
                p.needs.rest.CurLevel = Mathf.Min(p.needs.rest.MaxLevel, p.needs.rest.CurLevel + SailingRest);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*and now the shipping forecast*", new Color(0.75f, 0.85f, 1f), 4f);
            Messages.Message("Somewhere in the drowned weather station the pips went, and then a voice began to read the shipping forecast, slowly, the whole of it, every sea area on the forecast flounder's back in its turn, Viking, North Utsire, South Utsire, Forties, Cromarty, all the way round to Southeast Iceland; and " + who.LabelShort + " and everyone near enough sat down on the floor to listen, and were lulled, and rested.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the horn
        static void Horn(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("horn")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            List<Pawn> hit = new List<Pawn>();
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                if (a == null || a.Dead || a.Downed || a.RaceProps.Humanlike || a.Faction != null || a.stances == null || a.stances.stunner == null) continue;
                if (PitLeviathan.Is(a.def.defName) || !a.Position.InHorDistOf(who.Position, HornReach)) continue;
                hit.Add(a);
            }
            if (hit.Count == 0) return;
            seen.Add("horn");
            for (int i = 0; i < hit.Count; i++) hit[i].stances.stunner.StunFor(HornStun, null, false, true);
            MoteMaker.ThrowText(f.DrawPos, map, "*PAARP*", new Color(1f, 0.95f, 0.6f), 4.5f);
            Messages.Message("The oil-can puffers of the drowned motor garage went round and round the car on the ramp, oiling it, until with a cough it started: its headlights came on, white, down the whole length of the workshop, and it sounded its horn, long and loud; and " + hit.Count + (hit.Count == 1 ? " creature near " + who.LabelShort + " froze where it was, stunned." : " creatures near " + who.LabelShort + " froze where they were, stunned."),
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the launch
        static void Launch(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("launch")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("launch");
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i]) && divers[i].Position.InHorDistOf(f.Position, Wide)) Remember(divers[i], LaunchThought);
            Drop(map, ThingDefOf.WoodLog, Rand.RangeInclusive(LaunchWoodMin, LaunchWoodMax), who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*she's away*", new Color(0.85f, 0.75f, 0.55f), 4f);
            Messages.Message("The caulking eels ran the last seam of the half-built boat in the drowned boatyard, and she was tight at last; and with nobody touching her she slid off her cradle and down the slipway into the dark, faster and faster, and was gone, and " + who.LabelShort + " and everyone near enough cheered her off. What is left of the cradle is only timber now.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
