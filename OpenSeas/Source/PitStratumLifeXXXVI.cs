// THE STRATUM'S NEW LIFE, XXXVI (sea-life variety round, 14 Dec). One creature more by night for four places that had
// three by night (see PitStratumLife.cs, II to XXXV, for the first hundred and forty), each with a use of its own to a
// diver. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE FEEJEE MERMAID (the drowned menagerie, by night): the showman's MERMAID (GENUINE) out of its cage, a shrivelled
//    grinning monkey's top half sewn to the back half of a fish with big black stitches, which swims, though it should
//    not. A diver within five cells, looking hard at where it is sewn, learns how a wound is closed (Medicine +MermaidXp),
//    "*genuine*". Once a quarter of a day to each diver. The first time, a message.
//  - THE SAFELIGHT SHRIMP (the drowned photographer's studio, by night): a little shrimp that glows the deep red of a
//    darkroom safelight, that hangs over the developing trays. A diver within five cells, in its light, sees a picture
//    come up out of the paper and learns how one is made (Artistic +SafelightXp), "*developing*". Once a quarter of a
//    day to each diver. The first time, a message.
//  - THE TURNDOWN RAY (the drowned grand hotel, by night): a white ray with one corner of it folded back like a turned-
//    down sheet and a foil-wrapped mint on its back, that goes from room to room. A diver within five cells finds it has
//    turned something down for them, and is the more comfortable for it (comfort +TurndownComfort), "*turndown*". Once
//    a quarter of a day to each diver. The first time, a message.
//  - THE RAIL PIPEFISH (the drowned roller rink, by night): a long thin pink pipefish that clings to the rink's rail by
//    its tail all night, waiting to be asked. A diver within five cells takes it round once (OS_PitThought_SkatedThe
//    Pipefish, +3, half a day), "*couples only*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241346 (81241347 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXXVI
    {
        public const string Mermaid = "Fish_Pit_FeejeeMermaid", Safelight = "Fish_Pit_SafelightShrimp", Turndown = "Fish_Pit_TurndownRay", Pipe = "Fish_Pit_RailPipefish";
        public const string PipeThought = "OS_PitThought_SkatedThePipefish";
        public const float Reach = 5f, MermaidXp = 150f, SafelightXp = 150f, TurndownComfort = 0.3f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool mermaidTold, safelightTold, turndownTold, pipeTold;
        static Map last;

        static readonly Color Stitch = new Color(0.9f, 0.75f, 0.55f), Safe = new Color(1f, 0.3f, 0.25f), Mint = new Color(0.6f, 1f, 0.8f), Pink = new Color(1f, 0.6f, 0.8f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); mermaidTold = safelightTold = turndownTold = pipeTold = false; last = map; }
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
                    if (d == Mermaid) Taught(f, divers, now, 2, SkillDefOf.Medicine, MermaidXp, "*genuine*", Stitch, ref mermaidTold, "Out of the open door of a cage in the drowned menagerie, under the board that says THE MERMAID (GENUINE), came the mermaid: a shrivelled grinning monkey's top half sewn to the back half of a fish with big black stitches, and it swam, which it should not have been able to do; and {0}, looking hard at where it was sewn, saw exactly how a wound is closed so that it holds. A feejee mermaid. It went back into its cage and pulled the door to.");
                    else if (d == Safelight) Taught(f, divers, now, 3, SkillDefOf.Artistic, SafelightXp, "*developing*", Safe, ref safelightTold, "Over the developing trays in the drowned photographer's darkroom hung a little shrimp glowing the deep red of a safelight; and in its light {0} watched a face come up out of the blank paper in the tray, slowly, a stranger looking out, and understood how a picture is made. A safelight shrimp. The face in the tray went on darkening after it had gone.");
                    else if (d == Turndown) Comfort(f, divers, now, 4, ref turndownTold);
                    else if (d == Pipe) Skated(f, divers, now, 5, ref pipeTold);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXVI (" + d + "): " + e, 81241346); }
            }
        }

        static bool Mine(string d) { return d == Mermaid || d == Safelight || d == Turndown || d == Pipe; }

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

        static void Told(ref bool told, string text, Pawn p)
        {
            if (told) return;
            told = true;
            Messages.Message(text, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Acted(FishPawn f, Pawn p, int kind, int now, string mote, Color col)
        {
            Served(p, kind, now);
            rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
            MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
        }

        // ---- the feejee mermaid and the safelight shrimp: something learnt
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

        // ---- the turndown ray: comfort
        static void Comfort(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.needs == null || p.needs.comfort == null) continue;
                p.needs.comfort.CurLevel = Mathf.Min(p.needs.comfort.MaxLevel, p.needs.comfort.CurLevel + TurndownComfort);
                Acted(f, p, kind, now, "*turndown*", Mint);
                Told(ref told, "Down a corridor of the drowned grand hotel, at night, from one numbered door to the next, came a white ray with one corner of it folded back exactly like a turned-down sheet and a little foil-wrapped mint lying on its back; and it stopped by " + p.LabelShort + " and turned down a corner for them too, and " + p.LabelShort + " felt, for no reason they could name, as if they had been tucked in. A turndown ray. It left the mint.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the rail pipefish: taken round once
        static void Skated(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(PipeThought);
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || th == null || p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(th);
                Acted(f, p, kind, now, "*couples only*", Pink);
                Told(ref told, "Clinging to the rail of the drowned roller rink by the tip of its tail, at night, while the organ played nothing, was a long thin pink pipefish that had plainly been waiting all evening to be asked; so " + p.LabelShort + " asked it, and took it once round the rink, slowly, under the dark mirrorball. A rail pipefish. It went back to the rail afterwards, but it looked different.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
