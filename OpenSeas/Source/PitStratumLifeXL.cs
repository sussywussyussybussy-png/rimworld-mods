// THE STRATUM'S NEW LIFE, XL (sea-life variety round, 14 Dec). Every place in the cesspit now had four creatures by
// day and four by night (see PitStratumLife.cs, II to XXXIX, for the first hundred and fifty-six); these are a fifth by
// day for four of the places most dived, each with a use of its own to a diver. Every 250 ticks on a cesspit layer,
// from PitHunt. Kept while the layer is (not saved).
//
//  - THE TOPIARY PUFFER (the drowned garden, by day): a pufferfish blown up round whose spines have grown over with weed
//    and been clipped by the current into a neat green ball. A diver within five cells, seeing how it was cut, learns
//    how a hedge is kept (Plants +TopiaryXp), "*snip*". Once a quarter of a day to each diver. The first time, a message.
//  - THE CONTRAIL SWIFT (the drowned sky, by day): a slim slate-blue fish with sickle fins swept back like a swift's
//    wings, that screams past drawing two white trails. A diver within five cells who watches it go is lifted by it
//    (joy +SwiftJoy), "*wheee*". Once a quarter of a day to each diver. The first time, a message.
//  - THE UDDER JELLY (the drowned dairy, by day): a pale pink bell with four teats hanging from it, a drop of milk at
//    each. A diver within five cells who is at all hungry is given a mouthful of warm milk (food +UdderFood), "*warm
//    milk*". Once a quarter of a day to each diver. The first time, a message.
//  - THE CATCHLIGHT MINNOW (the open eye, by day): a slim silver minnow with one hard white glint on its flank like the
//    light in an eye, that never stops in one place. A diver within five cells, trying to keep their eye on the glint,
//    learns to hold a mark (Shooting +GlintXp), "*glint*". Once a quarter of a day to each diver. The first time, a
//    message.
//
// ErrorOnce 81241390 (81241391 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXL
    {
        public const string Topiary = "Fish_Pit_TopiaryPuffer", Swift = "Fish_Pit_ContrailSwift", Udder = "Fish_Pit_UdderJelly", Catchlight = "Fish_Pit_CatchlightMinnow";
        public const float Reach = 5f, TopiaryXp = 150f, SwiftJoy = 0.15f, UdderFood = 0.25f, GlintXp = 150f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool topiaryTold, swiftTold, udderTold, catchTold;
        static Map last;

        static readonly Color Leaf = new Color(0.6f, 0.85f, 0.45f), Sky = new Color(0.85f, 0.92f, 1f), Milk = new Color(1f, 0.97f, 0.92f), Glint = new Color(1f, 1f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); topiaryTold = swiftTold = udderTold = catchTold = false; last = map; }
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
                    if (d == Topiary) Taught(f, divers, now, 2, SkillDefOf.Plants, TopiaryXp, "*snip*", Leaf, ref topiaryTold, "Over the weed beds of the drowned garden, very slowly, came a pufferfish blown up perfectly round, and its spines had grown over with weed and been clipped by the water into a ball as neat as any box hedge on a terrace; and {0}, looking at where it had been cut and where let grow, saw at last how a hedge is kept. A topiary puffer. It turned, and was round from that side too.");
                    else if (d == Swift) Lifted(f, divers, now, 3, ref swiftTold);
                    else if (d == Udder) Fed(f, divers, now, 4, ref udderTold);
                    else if (d == Catchlight) Taught(f, divers, now, 5, SkillDefOf.Shooting, GlintXp, "*glint*", Glint, ref catchTold, "Across the wet ringed floor of the open eye went a silver minnow with one hard white glint on its flank, exactly the light that sits in an eye; and it never stopped in one place, and {0}, trying and trying to keep their own eye on that one point of light as it went, found they could. A catchlight minnow. The great eye did not blink.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XL (" + d + "): " + e, 81241390); }
            }
        }

        static bool Mine(string d) { return d == Topiary || d == Swift || d == Udder || d == Catchlight; }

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

        // ---- the topiary puffer and the catchlight minnow: something learnt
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

        // ---- the contrail swift: lifted
        static void Lifted(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.needs == null || p.needs.joy == null) continue;
                p.needs.joy.CurLevel = Mathf.Min(p.needs.joy.MaxLevel, p.needs.joy.CurLevel + SwiftJoy);
                Acted(f, p, kind, now, "*wheee*", Sky);
                Told(ref told, "Over the white cloud-floor of the drowned sky, screaming, came a slim slate-blue fish with sickle fins swept back like a swift's wings, and two white trails drawn out behind it the length of a field; it went round " + p.LabelShort + " twice, so close they felt the wind of it, and was gone up into the blue, and for a moment they felt they had gone up with it. A contrail swift. The trails hung there a long time.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the udder jelly: a mouthful of warm milk
        static void Fed(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.needs == null || p.needs.food == null) continue;
                if (p.needs.food.CurLevelPercentage > 0.9f) continue;
                p.needs.food.CurLevel = Mathf.Min(p.needs.food.MaxLevel, p.needs.food.CurLevel + UdderFood);
                Acted(f, p, kind, now, "*warm milk*", Milk);
                Told(ref told, "Between the milk pans of the drowned dairy hung a pale pink jellyfish, and under its bell, instead of tentacles, four soft teats, a bead of milk at the end of each; and it came down over " + p.LabelShort + " as gently as a cow lets down her milk, and there was a mouthful of it, warm, the way it is straight from the beast. An udder jelly. It drifted back up to the shelf.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
