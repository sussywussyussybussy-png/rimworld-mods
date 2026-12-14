// SPECIES EVENTS, XXVIII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first twenty-seven sets (PitSpeciesEvents.cs, II to XXVII): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These
// four (stratum life XXXVI, all by night) had ways and uses of their own, but nothing that happened because of them.
//
//  - ROLL UP, ROLL UP (the feejee mermaid, the drowned menagerie): a feejee mermaid within five cells of a diver, one
//    check in eight: it leads them to its own cage and burrows in the straw, and comes up with the showman's cash box,
//    the takings of the last night the menagerie opened: TakingsMin to TakingsMax silver. A message.
//  - THE PHOTOGRAPH (the safelight shrimp, the drowned photographer's studio): a safelight shrimp within five cells of a
//    diver, one check in eight: in its red light a photograph comes up in the tray, and it is of the diver, sitting in
//    the velvet chair under the painted sea, taken long before they ever came here (OS_PitThought_ThePhotograph, -2,
//    half a day). Every diver within eight cells sees it, and learns from it how a likeness is caught (Artistic
//    +PhotoXp). A message.
//  - THE BEDS ARE MADE (the turndown ray, the drowned grand hotel): TurndownNeed turndown rays or more on the layer and
//    one within five cells of a diver, one check in eight: every door on the corridor swings open, every bed behind it
//    is turned down with a mint on the pillow, and every diver within eight cells lies down on one for a minute (rest
//    +BedsRest). A message.
//  - THE COUPLES SKATE (the rail pipefish, the drowned roller rink): two rail pipefish or more on the layer, one within
//    five cells of a diver and another diver within eight cells of the first, one check in eight: the rink organ plays,
//    the mirrorball turns, and the two of them skate together while the pipefish hold the rail and watch
//    (OS_PitThought_CouplesSkate, +4, a day, for both). A message.
//
// ErrorOnce 81241348 (81241349 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXVIII
    {
        public const string Mermaid = "Fish_Pit_FeejeeMermaid", Safelight = "Fish_Pit_SafelightShrimp", Turndown = "Fish_Pit_TurndownRay", Pipe = "Fish_Pit_RailPipefish";
        public const string PhotoThought = "OS_PitThought_ThePhotograph", SkateThought = "OS_PitThought_FishCouplesSkate";
        public const int TakingsMin = 12, TakingsMax = 30, TurndownNeed = 3;
        public const float Wide = 8f, PhotoXp = 120f, BedsRest = 0.2f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 2100; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn mermaid = null, safelight = null, turndown = null, pipe = null;
            int turndowns = 0, pipes = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Mermaid) { if (mermaid == null || Nearest(divers, f) < Nearest(divers, mermaid)) mermaid = f; }
                else if (d == Safelight) { if (safelight == null || Nearest(divers, f) < Nearest(divers, safelight)) safelight = f; }
                else if (d == Turndown) { turndowns++; if (turndown == null || Nearest(divers, f) < Nearest(divers, turndown)) turndown = f; }
                else if (d == Pipe) { pipes++; if (pipe == null || Nearest(divers, f) < Nearest(divers, pipe)) pipe = f; }
            }
            try
            {
                if (mermaid != null) Takings(map, mermaid, divers);
                if (safelight != null) Photograph(map, safelight, divers);
                if (turndown != null && turndowns >= TurndownNeed) Beds(map, turndown, divers);
                if (pipe != null && pipes >= 2) Skate(map, pipe, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXVIII): " + e, 81241348); }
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

        // ---- roll up, roll up
        static void Takings(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("takings")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("takings");
            int n = Rand.RangeInclusive(TakingsMin, TakingsMax);
            Drop(map, ThingDefOf.Silver, n, who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*roll up, roll up*", new Color(0.9f, 0.75f, 0.55f), 3.5f);
            Messages.Message("The feejee mermaid swam ahead of " + who.LabelShort + " to its own cage in the drowned menagerie, under the board that says THE MERMAID (GENUINE), and burrowed into the straw on the floor of it, grinning, and came up again with the showman's cash box: the takings of the last night the menagerie opened, " + n + " silver, and a ticket stub that says ADMIT ONE.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the photograph
        static void Photograph(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("photo")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("photo");
            Remember(who, PhotoThought);
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || p.skills == null || !p.Position.InHorDistOf(f.Position, Wide)) continue;
                SkillRecord sk = p.skills.GetSkill(SkillDefOf.Artistic);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(PhotoXp, true);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*hold still*", new Color(1f, 0.3f, 0.25f), 3.5f);
            Messages.Message("In the red light of the safelight shrimp a photograph came up in the developing tray, slowly, the way they do: the velvet chair, the potted palm, the painted sea behind, and sitting in the chair, looking out, " + who.LabelShort + ". It is an old photograph. It was taken long before " + who.LabelShort + " ever came here. Nobody can say who took it.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the beds are made
        static void Beds(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("beds")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("beds");
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || p.needs == null || p.needs.rest == null || !p.Position.InHorDistOf(f.Position, Wide)) continue;
                p.needs.rest.CurLevel = Mathf.Min(p.needs.rest.MaxLevel, p.needs.rest.CurLevel + BedsRest);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*turndown service*", new Color(0.6f, 1f, 0.8f), 3.5f);
            Messages.Message("All along the corridor of the drowned grand hotel the numbered doors swung open at once, every one of them, and behind every one the bed was turned down, a corner folded back neat as a ray's, and a mint on the pillow; and " + who.LabelShort + " and everyone near enough lay down on one, only for a minute, and got up rested. The doors shut again behind them.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the couples skate
        static void Skate(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("skate")) return;
            Pawn a = Near(divers, f.Position, 5f);
            if (a == null) return;
            Pawn b = null; float bd = Wide + 1f;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (p == a || !Able(p)) continue;
                float dd = (p.Position - a.Position).LengthHorizontal;
                if (dd <= Wide && dd < bd) { b = p; bd = dd; }
            }
            if (b == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("skate");
            Remember(a, SkateThought); Remember(b, SkateThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*couples only*", new Color(1f, 0.6f, 0.8f), 3.5f);
            Messages.Message("The rink organ in the drowned roller rink, its pipes full of sea, began to play, and the dark mirrorball overhead began to turn, throwing nothing; and " + a.LabelShort + " and " + b.LabelShort + " skated together once round the rink, then again, while every rail pipefish on the rail held on by its tail and watched them go.",
                new LookTargets(a), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
