// THE BELLFISH CHORUS (round 1125). When a bellfish bumps a glass spire it rings, and the glass forest is full of the
// sound. Every 250 ticks on a cesspit layer, from PitHunt: an awake diver with bellfish within ten cells hears them,
// and the more there are the better: one or two, "a bell in the glass" (+1); three or four, "the glass forest ringing"
// (+3); five or more, "the bellfish chorus" (+6). The thought lasts a quarter of a day after the last ringing heard,
// and a louder one replaces a softer. Now and then a word ("ting", "ding") rises off a bellfish near a diver.
// THE CHORISTERS' HUM (round 1127). The tall white choristers of the bone choir hum, one low note together. A diver
// with a chorister within fifteen cells hears it, and how it feels turns with how long they have been on the layer
// (CesspitDive.OnLayer): eerie at first (-3), then nothing for it (0) after an hour, then soothing (+4) after three.
// Round 1555: the chorister that has lost its note (PitChoir.LostNote) does not hum, and once a diver has given it
// back, the hum is soothing (+4) to every diver who hears it for the rest of the dive, however new to the layer.
// ErrorOnce 81224383. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitChorus
    {
        public const string Bellfish = "Fish_Pit_Bellfish", Thought = "OS_PitThought_Bellchorus";
        public const float Range = 10f;
        static readonly string[] rings = { "ting", "ding", "tinng", "dong" };

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            var bells = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && f.Spawned && f.Fish != null && f.Fish.defName == Bellfish) bells.Add(f);
            }
            if (bells.Count == 0) return;
            ThoughtDef def = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            if (def == null) return;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || !p.Awake() || p.needs == null || p.needs.mood == null) continue;
                int n = 0;
                Pawn nearest = null;
                for (int j = 0; j < bells.Count; j++)
                    if (bells[j].Position.InHorDistOf(p.Position, Range)) { n++; if (nearest == null) nearest = bells[j]; }
                if (n == 0) continue;
                int stage = n >= 5 ? 2 : n >= 3 ? 1 : 0;
                Hear(p, def, stage);
                if (nearest != null && Rand.Chance(0.25f))
                    MoteMaker.ThrowText(nearest.DrawPos, map, rings[Rand.Range(0, rings.Length)], new Color(0.95f, 0.85f, 0.5f), 2f);
            }
        }

        public const string Chorister = "Fish_Pit_Chorister", Hum = "OS_PitThought_ChoristerHum";
        public const float HumRange = 15f;
        public const int UsedTo = 2500, Soothed = 7500;

        public static void HumTick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (map == null || d == null || CesspitLayers.DepthOf(map) < 1) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            var singers = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && f.Spawned && f.Fish != null && f.Fish.defName == Chorister && !PitChoir.StillLost(f)) singers.Add(f);
            }
            if (singers.Count == 0) return;
            ThoughtDef def = DefDatabase<ThoughtDef>.GetNamedSilentFail(Hum);
            if (def == null) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            bool fuller = mem != null && mem.lostNoteFound;     // round 1555: the lost note given back
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || !p.Awake() || p.needs == null || p.needs.mood == null) continue;
                bool hears = false;
                for (int j = 0; j < singers.Count && !hears; j++) if (singers[j].Position.InHorDistOf(p.Position, HumRange)) hears = true;
                if (!hears) continue;
                int on = d.OnLayer(p);
                Set(p, def, fuller || on >= Soothed ? 2 : on >= UsedTo ? 1 : 0);
                if (Rand.Chance(0.1f)) MoteMaker.ThrowText(p.DrawPos, map, "mmmmm", new Color(0.9f, 0.9f, 0.85f), 2f);
            }
        }

        // exactly this stage: renewed if it is already, else replaced
        static void Set(Pawn p, ThoughtDef def, int stage)
        {
            MemoryThoughtHandler mem = p.needs.mood.thoughts.memories;
            Thought_Memory had = mem.GetFirstMemoryOfDef(def);
            if (had != null && had.CurStageIndex == stage) { had.Renew(); return; }
            if (had != null) mem.RemoveMemory(had);
            PitThoughts.Give(p, def.defName, stage);
        }

        // the louder stage replaces a softer one; the same or a softer one only renews it
        static void Hear(Pawn p, ThoughtDef def, int stage)
        {
            MemoryThoughtHandler mem = p.needs.mood.thoughts.memories;
            Thought_Memory had = mem.GetFirstMemoryOfDef(def);
            if (had != null && had.CurStageIndex >= stage) { had.Renew(); return; }
            if (had != null) mem.RemoveMemory(had);
            PitThoughts.Give(p, Thought, stage);
        }
    }
}
