// THE STRATUM'S NEW LIFE, LII (sea-life variety round, 14 Dec). A fifth creature by day for four more places that had
// only eight, the drowned theatre, the drowned clockworks, the drowned observatory and the drowned nursery, each with a
// use of its own to a diver, the same way as LI (PitStratumLifeLI.cs). Every 250 ticks on a cesspit layer, from PitHunt.
// Kept while the layer is (not saved).
//
//  - THE MATINEE IDOL (the drowned theatre, by day): a Moorish idol, banded white, black and yellow, its long dorsal
//    streamer trailing like a scarf; when a diver comes within five cells it turns to them and swims a slow figure in
//    the footlights' old place, and bows. The diver enjoys the show (joy +IdolJoy), "*bravo!*". Once a quarter of a
//    day to each diver. The first time, a message.
//  - THE METRONOME SQUIRRELFISH (the drowned clockworks, by day): a red squirrelfish with silver stripes and a great
//    black eye that clicks in perfect time with the escapements; a diver within five cells, working to its beat, learns
//    a steadier hand (Crafting +SquirrelXp), "*tick, tick*". Once a quarter of a day to each diver. The first time, a
//    message.
//  - THE STAR PUFFER (the drowned observatory, by day): a round pale puffer freckled black; when a diver comes within
//    five cells it puffs up, and its freckles spread into the constellations of a sky the colony has never seen. The
//    diver reads their stars in it and likes what they read (OS_PitThought_ReadTheStars, +3, half a day), "*the
//    stars*". Once a quarter of a day to each diver. The first time, a message.
//  - THE NURSE DISCUS (the drowned nursery, by day): a round brown-orange discus wormed with turquoise, its fry grazing
//    on the milk of its sides; a diver within five cells, watching it shepherd them, learns something of patience with
//    people (Social +DiscusXp), "*hush*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241528 (81241529 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLII
    {
        public const string Idol = "Fish_Pit_MatineeIdol", Squirrel = "Fish_Pit_MetronomeSquirrelfish", Puffer = "Fish_Pit_StarPuffer", Discus = "Fish_Pit_NurseDiscus";
        public const string StarsThought = "OS_PitThought_ReadTheStars";
        public const float Reach = 5f, IdolJoy = 0.2f, SquirrelXp = 200f, DiscusXp = 200f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool idolTold, squirrelTold, pufferTold, discusTold;
        static Map last;

        static readonly Color Footlight = new Color(1f, 0.9f, 0.6f), Brass = new Color(1f, 0.8f, 0.45f), Starlight = new Color(0.8f, 0.86f, 1f), Milk = new Color(0.6f, 0.9f, 0.95f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); idolTold = squirrelTold = pufferTold = discusTold = false; last = map; }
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
                    if (d == Idol) Bowed(f, divers, now);
                    else if (d == Squirrel) Taught(f, divers, now, 2, SkillDefOf.Crafting, SquirrelXp, "*tick, tick*", Brass, ref squirrelTold, "In the drowned clockworks a red squirrelfish with a great black eye hung by {0}, clicking, and every click fell exactly on the tick of the escapement overhead; {0} found their hands working to its beat, and has a steadier hand for it.");
                    else if (d == Puffer) Starred(f, divers, now);
                    else if (d == Discus) Taught(f, divers, now, 4, SkillDefOf.Social, DiscusXp, "*hush*", Milk, ref discusTold, "Among the cradles of the drowned nursery a round discus wormed with turquoise was shepherding its fry, which grazed on its sides; it never hurried them and it never lost one. {0} watched it a long while, and has learnt something of patience with people.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LII (" + d + "): " + e, 81241528); }
            }
        }

        static bool Mine(string d) { return d == Idol || d == Squirrel || d == Puffer || d == Discus; }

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

        // ---- the idol: a show for a diver nearby
        static void Bowed(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + IdolJoy);
                Acted(f, p, 1, now, "*bravo!*", Footlight);
                Told(ref idolTold, string.Format("Where the footlights of the drowned theatre used to be, a Moorish idol banded white, black and yellow turned to {0}, swam one slow figure with its long white streamer trailing after it like a scarf, and bowed. {0} could not help clapping, under water.", p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the star puffer: a diver nearby reads their stars in its freckles
        static void Starred(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(StarsThought);
            if (t == null) { rest[f.thingIDNumber] = now + Idle; return; }
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 3, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Acted(f, p, 3, now, "*the stars*", Starlight);
                Told(ref pufferTold, string.Format("Under the drowned observatory's blind telescopes a pale freckled puffer saw {0} coming and puffed itself up, and its freckles spread out over it into the constellations of some sky nobody here has ever seen. {0} read their stars in it, and what they read was good.", p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the squirrelfish and the discus: a diver nearby learns a little of something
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
