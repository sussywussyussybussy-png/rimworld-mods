// THE HOLLOW MOON'S QUIET (round 1162). "It looks like the moon, and it is quieter than anywhere." Every 250 ticks on a
// layer, from PitHunt:
//  - Moon dust (OS_PitMoondust, on any layer that has it) floats up at a step and hangs: a diver walking on it raises a
//    slow pale puff where they are.
//  - On the hollow moon itself, every awake diver has "the quiet of the hollow moon" (+2), renewed while they stay and
//    lasting a quarter of a day after: no sound at all but their own breathing.
//  - THE MOONFISH'S WARMTH (round 1589). The moonfish (an opah) is the only warm-blooded fish there is, and on the hollow
//    moon (-6 C) the only warm thing. It is curious (PitWays) and comes up to divers anyway; an awake diver within
//    WarmRange of one that is not hunting has the pit's chill (OS_PitChill) and any hypothermia eased by Thaw every 250
//    ticks, and "warmed by a moonfish" (+3, half a day; given again only once it has gone). A message the first time on
//    each layer map.
// ErrorOnce 81224414, 81237720. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitHollow
    {
        public const string Place = "Hollow", Dust = "OS_PitMoondust", Thought = "OS_PitThought_HollowQuiet";
        public const string Moonfish = "Fish_Pit_Moonfish", Warmed = "OS_PitThought_MoonfishWarm", Chill = "OS_PitChill";
        public const float WarmRange = 2.5f, Thaw = 0.04f;
        static int toldWarmMap = -1;

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            TerrainDef dust = DefDatabase<TerrainDef>.GetNamedSilentFail(Dust);
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (dust == null || p.Dead || p.pather == null || !p.pather.Moving || p.Position.GetTerrain(map) != dust) continue;
                if (p.Position.ShouldSpawnMotesAt(map)) FleckMaker.ThrowDustPuffThick(p.DrawPos, map, 1.3f, new Color(0.78f, 0.78f, 0.82f, 0.55f));
            }
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            ThoughtDef quiet = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            if (quiet == null) return;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || !p.Awake() || p.needs == null || p.needs.mood == null) continue;
                Thought_Memory had = p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(quiet);
                if (had != null) had.Renew(); else PitThoughts.Give(p, Thought);
            }
            try { Warm(map, ours); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] PitHollow.Warm: " + e, 81237720); }
        }

        // the moonfish's warmth (round 1589)
        static void Warm(Map map, IReadOnlyList<Pawn> ours)
        {
            List<Pawn> fish = null;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.InMentalState || f.Fish == null || f.Fish.defName != Moonfish) continue;
                if (fish == null) fish = new List<Pawn>();
                fish.Add(f);
            }
            if (fish == null) return;
            HediffDef chill = DefDatabase<HediffDef>.GetNamedSilentFail(Chill);
            ThoughtDef warmed = DefDatabase<ThoughtDef>.GetNamedSilentFail(Warmed);
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || p.Downed || !p.Awake() || p.health == null) continue;
                Pawn by = null;
                for (int j = 0; j < fish.Count && by == null; j++) if (fish[j].Position.InHorDistOf(p.Position, WarmRange)) by = fish[j];
                if (by == null) continue;
                bool eased = Ease(p, chill) | Ease(p, HediffDefOf.Hypothermia);
                bool had = warmed == null || p.needs == null || p.needs.mood == null || p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(warmed) != null;
                if (!had) PitThoughts.Give(p, Warmed);
                if ((!had || (eased && Rand.Chance(0.25f))) && by.Position.ShouldSpawnMotesAt(map))
                    MoteMaker.ThrowText(by.DrawPos, map, "*warm*", new Color(1f, 0.55f, 0.45f), 2.5f);
                if (!had && toldWarmMap != map.uniqueID)
                {
                    toldWarmMap = map.uniqueID;
                    Messages.Message("A moonfish has come up beside " + p.LabelShort + " and hung there, round and silver, and it is warm: the only warm-blooded fish there is, and on the hollow moon the only warm thing. The cold of the water eases while it stays near.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        static bool Ease(Pawn p, HediffDef def)
        {
            if (def == null) return false;
            Hediff h = p.health.hediffSet.GetFirstHediffOfDef(def);
            if (h == null) return false;
            if (h.Severity <= Thaw) p.health.RemoveHediff(h); else h.Severity -= Thaw;
            return true;
        }
    }
}
