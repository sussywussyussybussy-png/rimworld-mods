// THE MOURNING WHALE SINGS (round 1136). Every 250 ticks on a cesspit layer, from PitHunt: each mourning whale there
// sings now and then (one in sixteen each 250 ticks, so about every hour and a half, while a colonist is on the
// layer), a long low moan over the whale fall ("ooooo" rising off it). Every awake colonist within 25 cells hears it
// and gets "heard the mourning whale" (+3, a day): sad, and beautiful, and they could not stop listening.
// Sound OS_Pit_WhaleSong from Source/AudioGen/cloud/PitWhaleAudio.py. ErrorOnce 81224392. Not tested in the game. C# 5.
// Round 1598: a ghost whale on the layer hears the song and goes to it (PitGhostWhale.Heard).
// Round 1634: on the layer in view, the cesspit's soundtrack sinks under the song while it lasts (PitMusic.Duck).
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitWhaleSong
    {
        public const string Whale = "Fish_Pit_MourningWhale", Sound = "OS_Pit_WhaleSong", Thought = "OS_PitThought_MourningWhaleSong";
        public const float Chance = 1f / 16f, Reach = 25f, SongSeconds = 7f;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || !f.Spawned || f.Fish == null || f.Fish.defName != Whale) continue;
                if (f.Downed || !Rand.Chance(Chance)) continue;
                Sing(f, ours);
                return;     // one song at a time
            }
        }

        static void Sing(Pawn whale, IReadOnlyList<Pawn> ours)
        {
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(Sound);
            if (s != null) try { s.PlayOneShot(new TargetInfo(whale.Position, whale.Map)); } catch { }
            if (Find.CurrentMap == whale.Map) PitMusic.Duck(SongSeconds);     // the soundtrack sinks under the song (round 1634)
            MoteMaker.ThrowText(whale.DrawPos, whale.Map, "ooooooo", new Color(0.7f, 0.8f, 0.95f), 4f);
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || !p.Awake() || !p.Position.InHorDistOf(whale.Position, Reach)) continue;
                PitThoughts.Give(p, Thought);
            }
            try { PitGhostWhale.Heard(whale); }     // the ghost whale hears it (round 1598)
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the ghost whale hearing the song: " + e, 81237762); }
        }
    }
}
