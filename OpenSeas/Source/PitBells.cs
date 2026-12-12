// THE FIELD OF BELLS RINGS (round 1135). Every 250 ticks on a layer that is the field of bells, from PitHunt:
// by day, a diver who comes within three cells of a clapper bird sets it going in or out of its nest in a bell, and the
// bell rings (a small, dull brass note, "ting"; each bird at most once an hour). At night, now and then (one in twelve
// each 250 ticks, for each), a bell ringer knocks a great bell with its head somewhere on the field, and the low toll
// is heard over the whole layer ("BONG" over it). Sounds from Source/AudioGen/cloud/PitBellAudio.py.
// SAVED BY THE BELL (round 1604, PlayDead). Giant water bugs play dead when something startles them, and the great bell's
// toll does: every helmet giant water bug (the field's night hunter) within Startle cells of the bell ringer when it
// knocks drops still and lies as if dead for PlayDeadTicks (stunned), "*plays dead*". A diver within Saved cells of one
// that was hunting is "saved by the bell" (+3 for a day), and a message says so.
// ErrorOnce 81224391, 81237792. Not tested in the game. C# 5.
using System;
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
                {
                    Ring(Toll, f, "BONG", new Color(0.75f, 0.65f, 0.4f));
                    try { PlayDead(map, f, ours); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] saved by the bell: " + e, 81237792); }
                }
            }
        }

        public const string Bug = "Fish_Pit_HelmetEel";
        public const float Startle = 14f, Saved = 8f;
        public const int PlayDeadTicks = 1250;

        // the toll startles the toe-biters near it, and they play dead (round 1604)
        static void PlayDead(Map map, Pawn ringer, IReadOnlyList<Pawn> ours)
        {
            var saved = new List<Pawn>();
            var all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != Bug) continue;
                if (f.stances == null || f.stances.stunner == null || !f.Position.InHorDistOf(ringer.Position, Startle)) continue;
                bool hunting = f.MentalStateDef == MentalStateDefOf.Manhunter || f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
                f.stances.stunner.StunFor(PlayDeadTicks, null, false, false, false);
                MoteMaker.ThrowText(f.DrawPos, map, "*plays dead*", new Color(0.8f, 0.7f, 0.5f), 3f);
                if (!hunting) continue;
                for (int j = 0; j < ours.Count; j++)
                    if (!ours[j].Dead && !saved.Contains(ours[j]) && ours[j].Position.InHorDistOf(f.Position, Saved)) saved.Add(ours[j]);
            }
            if (saved.Count == 0) return;
            for (int i = 0; i < saved.Count; i++) PitThoughts.Give(saved[i], "OS_PitThought_SavedByTheBell");
            Messages.Message("Saved by the bell: a bell ringer has knocked a great bell somewhere close, and the toe-biter that was coming for " + (saved.Count == 1 ? saved[0].LabelShort : "the divers") + " has rolled over on the silt with its legs folded, as still as a dead leaf, the way water bugs do when something frightens them. It will lie like that for a while. Not for ever.", new LookTargets(saved[0]), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Ring(string sound, Pawn at, string word, Color c)
        {
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(sound);
            if (s != null) try { s.PlayOneShot(new TargetInfo(at.Position, at.Map)); } catch { }
            MoteMaker.ThrowText(at.DrawPos, at.Map, word, c, 2.5f);
        }
    }
}
