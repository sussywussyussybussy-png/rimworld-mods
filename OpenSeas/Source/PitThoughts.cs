// MOODS FROM THE DEEP (round 568). What divers see and what happens to them down there stays with them a while:
//  - seen (every 250 ticks, within 15 cells and in sight): the bowhead singing by day (good), the sea sparkling with
//    firefly or glimmer squid at night (good), something enormous (awe: the leviathan, the kraken, the colossal
//    squid, the sperm whale, the star whale, the mourning whale, the megalodon, the unbottom wyrm, the liopleurodon);
//  - giants fighting (PitHunt.Rivals): everyone within 25 cells when it starts;
//  - ambushed (PitAmbush.Strike, when stunned) and a lamprey drinking from them (PitLamprey) (bad).
//  - knowing the deep (round 570): once the pit log is half filled in, divers on a layer feel at home there.
// Memories, one of each at a time (stackLimit 1). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitThoughts
    {
        public const float SeeRange = 15f, FightRange = 25f;
        static readonly string[] Giants = { "Fish_Pit_Leviathan", "Fish_Pit_Kraken", "Fish_Pit_ColossalSquid", "Fish_Pit_SpermWhale", "Fish_Pit_StarWhale",
            "Fish_Pit_MourningWhale", "Fish_Pit_Megalodon", "Fish_Pit_UnbottomWyrm", "Fish_Pit_Liopleurodon" };
        static readonly string[] Sparkle = { "Fish_Pit_FireflySquid", "Fish_Pit_GlimmerSquid", "Fish_Pit_Earthshine" };

        public static void Give(Pawn p, string defName)
        {
            if (p == null || p.Dead || p.needs == null || p.needs.mood == null) return;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(defName);
            if (t != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        public static void Near(Map map, IntVec3 at, float range, string defName)
        {
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
                if (ours[i].Position.InHorDistOf(at, range) && GenSight.LineOfSight(ours[i].Position, at, map)) Give(ours[i], defName);
        }

        // every 250 ticks on a cesspit layer, from PitHunt
        public static void Tick(Map map)
        {
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            // half the pit log filled in: divers who know the deep feel it (round 570)
            if (Find.TickManager.TicksGame % 2500 < 250 && CesspitLayers.DepthOf(map) >= 1)
            {
                PitLog log = PitLog.Get;
                if (log != null)
                {
                    List<string> every = PitLog.AllCreatures();
                    int seen = 0;
                    for (int i = 0; i < every.Count; i++) if (log.Seen(every[i])) seen++;
                    if (every.Count > 0 && seen * 2 >= every.Count)
                        for (int i = 0; i < ours.Count; i++) Give(ours[i], "OS_PitThought_KnowsDeep");
                }
            }
            bool night = PitBiomes.NightNow();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || !f.Spawned || f.Fish == null || PitAmbush.Hidden(f)) continue;
                string n = f.Fish.defName, thought = null;
                if (n == "Fish_Pit_Bowhead" && !night) thought = "OS_PitThought_WhaleSong";
                else if (night && Array.IndexOf(Sparkle, n) >= 0) thought = "OS_PitThought_SeaSparkle";
                else if (Array.IndexOf(Giants, n) >= 0) thought = "OS_PitThought_SawGiant";
                if (thought == null) continue;
                Near(map, f.Position, SeeRange, thought);
            }
        }
    }
}
