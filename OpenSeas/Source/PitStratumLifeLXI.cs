// THE STRATUM'S NEW LIFE, LXI (sea-life variety round, 14 Dec). A fifth creature by day for four more places that had
// only eight, the drowned motor garage, the drowned boatyard, the drowned watermill and the drowned pottery, each with a
// use of its own to a diver, the same way as LI to LX (PitStratumLifeLI.cs ... PitStratumLifeLX.cs). Every 250 ticks
// on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE SPARK PLUG BLENNY (the drowned motor garage, by day): a long blenny, white and ribbed like a spark plug's
//    porcelain, its head a steel hexagon like the plug's nut, a bent hook of a barbel on its snout with a blue spark in
//    the gap; when a diver comes within five cells it sparks at their kit, and the diver sees where the fault was
//    (Crafting, SparkXp), "*zzt*". Once a quarter of a day to each diver. The first time, a message.
//  - THE CHRISTENING SPRAT (the drowned boatyard, by day): a slim sprat, bottle-green on the back with a collar of gold
//    foil and a white label of a patch; when a diver comes within five cells it bursts against them in a fizz of bubbles,
//    the way a bottle breaks on a new boat's bow, and the diver feels launched (OS_PitThought_Christened, +2, half a
//    day), "*fizz*". Once a quarter of a day to each diver. The first time, a message.
//  - THE MILLER'S THUMB (the drowned watermill, by day): a bullhead, all broad flat head and fan pectorals, dusted with
//    old meal; when a diver comes within five cells it rubs a pinch of the meal on the flagstones between its fins, the
//    way a miller tests flour with his thumb, and the diver learns to judge it (Cooking, ThumbXp), "*just so*". Once a
//    quarter of a day to each diver. The first time, a message.
//  - THE THUMBPRINT LOACH (the drowned pottery, by day): a long terracotta loach covered in whorls like a potter's
//    thumbprints on wet clay; when a diver comes within five cells it noses at their hands, leaving prints, and the
//    diver's hands learn the clay (Artistic, PrintXp), "*throw*". Once a quarter of a day to each diver. The first time,
//    a message.
//
// ErrorOnce 81241610 (81241611 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXI
    {
        public const string Blenny = "Fish_Pit_SparkPlugBlenny", Sprat = "Fish_Pit_ChristeningSprat", Thumb = "Fish_Pit_MillersThumb", Loach = "Fish_Pit_ThumbprintLoach";
        public const string ChristenThought = "OS_PitThought_Christened";
        public const float Reach = 5f, SparkXp = 160f, ThumbXp = 160f, PrintXp = 160f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool blennyTold, spratTold, thumbTold, loachTold;
        static Map last;

        static readonly Color Spark = new Color(0.5f, 0.75f, 1f), Foil = new Color(0.9f, 0.75f, 0.3f), Meal = new Color(0.95f, 0.92f, 0.85f), Clay = new Color(0.8f, 0.45f, 0.3f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); blennyTold = spratTold = thumbTold = loachTold = false; last = map; }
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
                    if (d == Blenny) Teach(f, divers, now, 1, SkillDefOf.Crafting, SparkXp, "*zzt*", Spark, ref blennyTold, "A long white blenny, ribbed like the porcelain of a spark plug, with a steel nut of a head and a little bent hook on its snout, came across the drowned motor garage's workshop floor to {0} and sparked at their kit, blue, once, twice, at the same place each time. {0} looked, and there was the fault, a fraying line they had not seen. They know now where to look.");
                    else if (d == Sprat) Christen(f, divers, now, 2);
                    else if (d == Thumb) Teach(f, divers, now, 3, SkillDefOf.Cooking, ThumbXp, "*just so*", Meal, ref thumbTold, "A miller's thumb, a broad-headed little bullhead all over white with old meal, settled on the drowned watermill's flagstones in front of {0}, took up a pinch of the meal between its two great fan fins and rubbed it, slowly, the way a miller tests his flour with his thumb, and looked at them. {0} took a pinch and rubbed it too. They can tell good flour from bad now, by the feel.");
                    else if (d == Loach) Teach(f, divers, now, 4, SkillDefOf.Artistic, PrintXp, "*throw*", Clay, ref loachTold, "A long terracotta loach covered all over in whorls like a potter's thumbprints came off the drowned pottery's kick wheel and nosed at {0}'s hands, pressing, the way a potter's hands press wet clay, until there were prints on their gloves to match its own. Afterwards {0}'s hands knew how much to press. They want to try a wheel.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXI (" + d + "): " + e, 81241610); }
            }
        }

        static bool Mine(string d) { return d == Blenny || d == Sprat || d == Thumb || d == Loach; }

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

        static Pawn Near(FishPawn f, List<Pawn> divers, int kind, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (Diver(p) && p.Position.InHorDistOf(f.Position, Reach) && !Recently(p, kind, now, PerQuarter)) return p;
            }
            return null;
        }

        // ---- the blenny, the miller's thumb, the loach: something learned
        static void Teach(FishPawn f, List<Pawn> divers, int now, int kind, SkillDef skill, float xp, string mote, Color col, ref bool told, string text)
        {
            Pawn p = Near(f, divers, kind, now);
            if (p == null || p.skills == null || skill == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.skills.Learn(skill, xp, true);
            Acted(f, p, kind, now, mote, col);
            Told(ref told, string.Format(text, p.LabelShort), p);
        }

        // ---- the sprat: a launching
        static void Christen(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(ChristenThought);
            Pawn p = t != null ? Near(f, divers, kind, now) : null;
            if (p == null || p.needs == null || p.needs.mood == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.mood.thoughts.memories.TryGainMemory(t);
            Acted(f, p, kind, now, "*fizz*", Foil);
            Told(ref spratTold, string.Format("A slim sprat, bottle-green on the back, with a collar of gold foil behind its head and a white label of a patch on its side, swam straight at {0} on the drowned boatyard's slipway and burst against their chest in a great fizz of bubbles, the way a bottle breaks on a new boat's bow, and swam off again whole. {0} feels launched.", p.LabelShort), p);
        }
    }
}
