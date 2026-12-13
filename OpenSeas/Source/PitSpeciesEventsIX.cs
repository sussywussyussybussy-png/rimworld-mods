// SPECIES EVENTS, IX (13 Dec). More things that happen in the cesspit because of one kind of creature and no other, the
// same way as the first eight sets (PitSpeciesEvents.cs, II to VIII): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved.
//
//  - THE SONG (the beluga, the aurora, by day): a beluga within eight cells of a diver, one check in twelve: it sings,
//    whistles and clicks and chirps and a creak like a door, and then plays the diver's own regulator back at them,
//    bubble for bubble. Every diver within ten cells remembers it (OS_PitThought_BelugaSong, +3, half a day) and is the
//    better for it (recreation +SongJoy). A message.
//  - THE NOSE (the kelp seal, the kelp cathedral, by day): a kelp seal within four cells of a diver, one check in ten: it
//    comes right up nose to mask, whiskers flat on the glass, blows a bubble, takes the diver's fin in its mouth and
//    tugs. The diver remembers it (OS_PitThought_KelpSealNose, +3, half a day). A message.
//  - THE FLOCK (the featherfin, the drowned sky, by day): three featherfins within eight cells of each other and a diver
//    within eight, one check in twelve: the whole flock bursts out of the cloud floor at once and glides over the diver
//    in a long blue arc and goes back in. Every diver within ten cells remembers it (OS_PitThought_FeatherfinFlock, +2,
//    half a day; recreation +FlockJoy). A message.
//  - THE OLD ONE (the frostshell turtle, the brinicle field, by day): a frostshell turtle within four cells of a diver,
//    one check in fifteen: it comes up and looks at the diver a long while, and on its shell under the rime, scratched
//    in long ago, are somebody's initials and a year nobody can read. The diver remembers it (OS_PitThought_FrostshellTurtle,
//    +4, two days). A message.
//
// ErrorOnce 81241220 (81241222 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsIX
    {
        public const string Beluga = "Fish_Pit_Beluga", Seal = "Fish_Pit_KelpSeal", Feather = "Fish_Pit_Featherfin", Turtle = "Fish_Pit_FrostshellTurtle";
        public const string SongThought = "OS_PitThought_BelugaSong", NoseThought = "OS_PitThought_KelpSealNose", FlockThought = "OS_PitThought_FeatherfinFlock", OldThought = "OS_PitThought_FrostshellTurtle";
        public const float SongJoy = 0.06f, FlockJoy = 0.05f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 2300; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn beluga = null, seal = null, turtle = null; List<FishPawn> feathers = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Beluga) { if (beluga == null || Nearest(divers, f) < Nearest(divers, beluga)) beluga = f; }
                else if (d == Seal) { if (seal == null || Nearest(divers, f) < Nearest(divers, seal)) seal = f; }
                else if (d == Turtle) { if (turtle == null || Nearest(divers, f) < Nearest(divers, turtle)) turtle = f; }
                else if (d == Feather) { if (feathers == null) feathers = new List<FishPawn>(); feathers.Add(f); }
            }
            try
            {
                if (beluga != null) Song(map, beluga, divers);
                if (seal != null) Nose(map, seal, divers);
                if (feathers != null && feathers.Count >= 3) Flock(map, feathers, divers);
                if (turtle != null) OldOne(map, turtle, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (IX): " + e, 81241220); }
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

        static int RememberAll(List<Pawn> divers, IntVec3 c, float r, string def, float joy)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            int n = 0;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || !p.Position.InHorDistOf(c, r)) continue;
                if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
                if (joy > 0f && p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + joy);
                n++;
            }
            return n;
        }

        static void Remember(Pawn p, string def)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        static readonly string[] Initials = { "J.H.", "A. & M.", "R.E.S.", "T.K. was here", "W.B. + L.", "C.O.", "a ship's name, half of it", "H.M. and a heart", "P.D.Q.", "an anchor and E.V." };

        // ---- the song
        static void Song(Map map, FishPawn b, List<Pawn> divers)
        {
            if (seen.Contains("song")) return;
            Pawn who = Near(divers, b.Position, 8f);
            if (who == null || !Rand.Chance(1f / 12f)) return;
            seen.Add("song");
            int n = RememberAll(divers, who.Position, 10f, SongThought, SongJoy);
            MoteMaker.ThrowText(b.DrawPos, map, "*whistle, chirp, creak*", new Color(0.85f, 0.95f, 1f), 3.5f);
            Messages.Message("Under the aurora a beluga came round " + who.LabelShort + " smiling, and sang: whistles and clicks, chirps like a sparrow, a long creak like a door in an old house, a squeal; and then it listened to " + who.LabelShort + "'s regulator a moment and played it back, bubble for bubble, breath for breath, and seemed very pleased with itself. " + (n > 1 ? "Every diver who heard it is still smiling." : who.LabelShort + " is still smiling."),
                new LookTargets(b), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the nose
        static void Nose(Map map, FishPawn s, List<Pawn> divers)
        {
            if (seen.Contains("nose")) return;
            Pawn who = Near(divers, s.Position, 4f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("nose");
            Remember(who, NoseThought);
            MoteMaker.ThrowText(who.DrawPos, map, "*whiskers on the glass*", new Color(0.9f, 0.75f, 0.45f), 3.5f);
            Messages.Message("A kelp seal came out of the fronds and right up to " + who.LabelShort + ", nose to mask, its whiskers flat on the glass and its big black eyes looking in, and blew a bubble at them; then it went round behind and took one of their fins in its mouth and tugged, and when they turned round it was gone, and then it was back.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the flock
        static void Flock(Map map, List<FishPawn> feathers, List<Pawn> divers)
        {
            if (seen.Contains("flock")) return;
            FishPawn lead = null; int with = 0;
            for (int i = 0; i < feathers.Count && lead == null; i++)
            {
                int k = 0;
                for (int j = 0; j < feathers.Count; j++) if (feathers[j].Position.InHorDistOf(feathers[i].Position, 8f)) k++;
                if (k >= 3) { lead = feathers[i]; with = k; }
            }
            if (lead == null) return;
            Pawn who = Near(divers, lead.Position, 8f);
            if (who == null || !Rand.Chance(1f / 12f)) return;
            seen.Add("flock");
            int n = RememberAll(divers, who.Position, 10f, FlockThought, FlockJoy);
            MoteMaker.ThrowText(lead.DrawPos, map, "*whoosh*", new Color(0.55f, 0.8f, 1f), 3.5f);
            Messages.Message("Out of the drowned sky's cloud floor beside " + who.LabelShort + " the featherfins burst all at once, " + (with > 5 ? "dozens" : "a score") + " of them, wings out stiff and blue, and went over " + (n > 1 ? "the divers" : "them") + " in one long gliding arc, so close that the fins hissed, and dropped back into the cloud a stone's throw off without a ripple.",
                new LookTargets(lead), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the old one
        static void OldOne(Map map, FishPawn t, List<Pawn> divers)
        {
            if (seen.Contains("old")) return;
            Pawn who = Near(divers, t.Position, 4f);
            if (who == null || !Rand.Chance(1f / 15f)) return;
            seen.Add("old");
            Remember(who, OldThought);
            MoteMaker.ThrowText(t.DrawPos, map, "*it has seen divers before*", new Color(0.8f, 0.9f, 0.95f), 4f);
            Messages.Message("A frostshell turtle came up off the salt to " + who.LabelShort + ", very slowly, and hung in front of them and looked at them a long while with its old eyes, as if it were comparing them with someone. On its shell, under the rime, scratched in with a knife long ago and worn nearly smooth, was " + Initials[Rand.Range(0, Initials.Length)] + ", and a year nobody could read. Then it went down again.",
                new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
