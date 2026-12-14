// THE STRATUM'S NEW LIFE, XLVII (sea-life variety round, 14 Dec). A fifth creature by day for four more places that
// had only eight, the bone choir, the unbottom, the kraken's garden and the prism caves, each with a use of its own to
// a diver, the same way as XLVI (PitStratumLifeXLVI.cs). Every 250 ticks on a cesspit layer, from PitHunt. Kept while
// the layer is (not saved).
//
//  - THE CHOIR PIPEFISH (the bone choir, by day): a pipefish as white as the bone sand, thin as a reed, that hangs
//    upright among the white stones and hums, very low, the note the choir hums; a diver within five cells finds
//    themselves humming it too (OS_PitThought_PipefishNote, +2, half a day), "*mmmm*". Once a quarter of a day to
//    each diver. The first time, a message.
//  - THE PELAGOTHURIA (the unbottom, by day): a swimming sea cucumber, clear as a jelly and rose-coloured inside, with a
//    veil of webbed arms round its mouth that it opens and drifts on, down through one hole after another. A diver
//    within five cells who watches it go down works out something about the floors below (Intellectual +CucumberXp),
//    "*down and down*". Once a quarter of a day to each diver. The first time, a message.
//  - THE ARGONAUT (the kraken's garden, by day): a little octopus that makes herself a shell out of nothing, paper-thin
//    and white and fluted, holding it with two arms and living in it; a diver within five cells watches her mend it
//    with the tips of her arms and learns something about making (Artistic +ArgonautXp), "*paper shell*". Once a
//    quarter of a day to each diver. The first time, a message.
//  - THE PRISM GOBY (the prism caves, by day): a goby the size of a finger with a body as clear as the crystal, that
//    sits on a diver's faceplate within five cells and splits the light that comes through it, so that for a while the
//    diver walks in a rainbow of their own (OS_PitThought_OwnRainbow, +3, half a day), "*a rainbow*". Once a quarter of
//    a day to each diver. The first time, a message.
//
// ErrorOnce 81241477 (81241478 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXLVII
    {
        public const string Pipefish = "Fish_Pit_ChoirPipefish", Cucumber = "Fish_Pit_Pelagothuria", Argonaut = "Fish_Pit_Argonaut", Goby = "Fish_Pit_PrismGoby";
        public const string NoteThought = "OS_PitThought_PipefishNote", RainbowThought = "OS_PitThought_OwnRainbow";
        public const float Reach = 5f, CucumberXp = 200f, ArgonautXp = 200f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool pipeTold, cucumberTold, argonautTold, gobyTold;
        static Map last;

        static readonly Color Bone = new Color(0.95f, 0.93f, 0.86f), Rose = new Color(1f, 0.7f, 0.75f), Paper = new Color(1f, 1f, 0.95f), Rainbow = new Color(0.7f, 0.9f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); pipeTold = cucumberTold = argonautTold = gobyTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                if (!Mine(f.Fish.defName)) continue;
                if (mine == null) mine = new List<FishPawn>();
                mine.Add(f);
            }
            if (mine == null) return;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < mine.Count; i++)
            {
                FishPawn f = mine[i];
                if (!f.Spawned || f.Dead || f.Downed || (f.stances != null && f.stances.stunner != null && f.stances.stunner.Stunned)) continue;
                string d = f.Fish.defName;
                try
                {
                    int at;
                    if (rest.TryGetValue(f.thingIDNumber, out at) && now < at) continue;
                    if (d == Pipefish) Moved(f, divers, now, 1, NoteThought, "*mmmm*", Bone, ref pipeTold, "Among the white stones of the bone choir a pipefish as white as the sand, thin as a reed, hung upright beside {0} and hummed, very low, the same note the whole layer hums. {0} found they were humming it too, and could not stop, and did not want to. A choir pipefish.");
                    else if (d == Cucumber) Taught(f, divers, now, 2, SkillDefOf.Intellectual, CucumberXp, "*down and down*", Rose, ref cucumberTold, "In the unbottom a swimming sea cucumber, clear as a jelly and rose-coloured inside, opened the webbed veil round its mouth beside {0} like an umbrella and drifted down through the nearest hole, and the next, and the next, and {0} watched it go until it was a pink dot and then nothing, and understood something about how the floors are stacked. A pelagothuria.");
                    else if (d == Argonaut) Taught(f, divers, now, 3, SkillDefOf.Artistic, ArgonautXp, "*paper shell*", Paper, ref argonautTold, "In the kraken's garden {0} watched a little octopus mending a shell she had made herself out of nothing, white and fluted and thin as paper, holding it in two arms and working the broken edge with the tips of the others. An argonaut. Nobody taught her. {0} has been thinking about that, and about their own work, since.");
                    else if (d == Goby) Moved(f, divers, now, 4, RainbowThought, "*a rainbow*", Rainbow, ref gobyTold, "A goby the size of a finger, its body as clear as the crystal of the caves, came and sat on {0}'s faceplate, and the light that came through it split into colours, and for a while {0} walked through the prism caves in a rainbow of their own. A prism goby.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLVII (" + d + "): " + e, 81241477); }
            }
        }

        static bool Mine(string d) { return d == Pipefish || d == Cucumber || d == Argonaut || d == Goby; }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike && p.health != null;
        }

        static bool Recently(Pawn p, int kind, int now, int within)
        {
            int at;
            return helped.TryGetValue(p.thingIDNumber * 8 + kind, out at) && now - at < within;
        }
        static void Served(Pawn p, int kind, int now) { helped[p.thingIDNumber * 8 + kind] = now; }

        static void Told(ref bool told, string text, Thing at)
        {
            if (told) return;
            told = true;
            Messages.Message(text, new LookTargets(at), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Acted(FishPawn f, Pawn p, int kind, int now, string mote, Color col)
        {
            Served(p, kind, now);
            rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
            MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
        }

        // ---- the pipefish and the goby: a memory for a diver nearby
        static void Moved(FishPawn f, List<Pawn> divers, int now, int kind, string thought, string mote, Color col, ref bool told, string text)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(thought);
            for (int i = 0; i < divers.Count && t != null; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the pelagothuria and the argonaut: a diver nearby learns a little of something
        static void Taught(FishPawn f, List<Pawn> divers, int now, int kind, SkillDef skill, float xp, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(skill);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(xp, true);
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
