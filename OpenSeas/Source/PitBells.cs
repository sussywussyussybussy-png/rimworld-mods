// THE FIELD OF BELLS RINGS (round 1135). Every 250 ticks on a layer that is the field of bells, from PitHunt:
// by day, a diver who comes within three cells of a clapper bird sets it going in or out of its nest in a bell, and the
// bell rings (a small, dull brass note, "ting"; each bird at most once a minute). At night, now and then (one in twelve
// each 250 ticks, for each), a bell ringer knocks a great bell with its head somewhere on the field, and the low toll
// is heard over the whole layer ("BONG" over it). Sounds from Source/AudioGen/cloud/PitBellAudio.py.
// ErrorOnce 81224391. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitBells
    {
        public const string Field = "BellField", Clapper = "Fish_Pit_Clapper", Ringer = "Fish_Pit_BellRinger";
        public const string Clap = "OS_Pit_BellClap", Toll = "OS_Pit_BellToll";
        public const float Near = 3f, TollChance = 1f / 12f;
        public const int Rest = 2500;
        static readonly Dictionary<int, int> rang = new Dictionary<int, int>();   // clapper id -> tick it last rang
        static readonly string[] notes = { "ting", "tang", "dinng" };

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Field) return;
            bool night = PitBiomes.NightNow();
            int now = Find.TickManager.TicksGame;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || !f.Spawned || f.Fish == null) continue;
                if (!night && f.Fish.defName == Clapper)
                {
                    int last;
                    if (rang.TryGetValue(f.thingIDNumber, out last) && now - last < Rest) continue;
                    bool near = false;
                    for (int j = 0; j < ours.Count && !near; j++)
                        if (!ours[j].Dead && ours[j].Position.InHorDistOf(f.Position, Near)) near = true;
                    if (!near) continue;
                    rang[f.thingIDNumber] = now;
                    Ring(Clap, f, notes[Rand.Range(0, notes.Length)], new Color(0.95f, 0.8f, 0.45f));
                }
                else if (night && f.Fish.defName == Ringer && ours.Count > 0 && Rand.Chance(TollChance))
                    Ring(Toll, f, "BONG", new Color(0.75f, 0.65f, 0.4f));
            }
        }

        static void Ring(string sound, Pawn at, string word, Color c)
        {
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(sound);
            if (s != null) try { s.PlayOneShot(new TargetInfo(at.Position, at.Map)); } catch { }
            MoteMaker.ThrowText(at.DrawPos, at.Map, word, c, 2.5f);
        }
    }
}
