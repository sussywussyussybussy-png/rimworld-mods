// THE STRATUM'S NEW LIFE, XLIX (sea-life variety round, 14 Dec). A fifth creature by day for four more places that
// had only eight, the drowned hall, the drowned library, the glass garden and the field of bells, each with a use of
// its own to a diver, the same way as XLVIII (PitStratumLifeXLVIII.cs). Every 250 ticks on a cesspit layer, from
// PitHunt. Kept while the layer is (not saved).
//
//  - THE FRIEZE WRASSE (the drowned hall, by day): a cleaner wrasse, slim and blue with a black stripe and a pattern
//    down its back like the hall's mosaic, that keeps a station at the foot of a column; a hurt diver within five cells
//    has the grit picked out of their worst cut by it (one injury that is not a scar, WrasseHeal healed), "*pick
//    pick*". Once a quarter of a day to each diver. The first time, a message.
//  - THE CATALOGUE BLENNY (the drowned library, by day): a little blenny with feathered eyebrows that lives in the
//    drawers of the card catalogue, one to a drawer, looking out; a diver within five cells pulls the drawer it looks
//    out of and reads the cards in it (Intellectual +BlennyXp), "*a card*". Once a quarter of a day to each diver.
//    The first time, a message.
//  - THE GLASS COMB (the glass garden, by day): a comb jelly as clear as the flowers, with eight rows of combs down
//    it that run with rainbows when it swims; a diver within five cells watches the light run down it
//    (OS_PitThought_CombLight, +2, half a day), "*rainbows*". Once a quarter of a day to each diver. The first time,
//    a message.
//  - THE BELL DRUM (the field of bells, by day): a big silver drum fish that lives under the old diving bells and
//    drums with its swim bladder, and inside a bell the boom rings it like a gong; a diver within five cells hears the
//    bell sound its note (OS_PitThought_BellNote, +2, half a day), "*BOOM*". Once a quarter of a day to each diver.
//    The first time, a message.
//
// ErrorOnce 81241501 (81241502 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXLIX
    {
        public const string Wrasse = "Fish_Pit_FriezeWrasse", Blenny = "Fish_Pit_CatalogueBlenny", Comb = "Fish_Pit_GlassComb", Drum = "Fish_Pit_BellDrum";
        public const string CombThought = "OS_PitThought_CombLight", BellThought = "OS_PitThought_BellNote";
        public const float Reach = 5f, BlennyXp = 200f, WrasseHeal = 3f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool wrasseTold, blennyTold, combTold, drumTold;
        static Map last;

        static readonly Color Blue = new Color(0.45f, 0.75f, 1f), Card = new Color(0.95f, 0.9f, 0.75f), Rainbow = new Color(0.85f, 0.7f, 1f), Brass = new Color(1f, 0.82f, 0.45f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); wrasseTold = blennyTold = combTold = drumTold = false; last = map; }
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
                    if (d == Wrasse) Cleaned(f, divers, now, 1, ref wrasseTold, "At the foot of a column in the drowned hall a slim blue fish with a black stripe down it, and a pattern on its back like the floor's mosaic, swam straight up to {0}, who was bleeding a little, and began to pick at the cut, quick and neat, and when it was done the grit was out of it and it had stopped bleeding. It went back to its column to wait for the next one. A cleaner wrasse, a frieze wrasse.");
                    else if (d == Blenny) Taught(f, divers, now, 2, SkillDefOf.Intellectual, BlennyXp, "*a card*", Card, ref blennyTold, "In the drowned library every drawer of the card catalogue has a little fish in it, a blenny with feathered eyebrows, looking out. {0} pulled the drawer one was looking out of, and it backed in among the cards and let them read, and the cards were still legible, a whole drawer of books that are not on the shelves any more. Catalogue blennies.");
                    else if (d == Comb) Moved(f, divers, now, 3, CombThought, "*rainbows*", Rainbow, ref combTold, "A jelly as clear as the glass flowers swam past {0} in the glass garden, and as it swam, eight rows of little combs down its sides beat one after another and ran with rainbows, over and over, from end to end. {0} followed it a long way to watch. A glass comb, a comb jelly.");
                    else if (d == Drum) Moved(f, divers, now, 4, BellThought, "*BOOM*", Brass, ref drumTold, "Something under one of the old diving bells in the field of bells went BOOM, and the bell rang like a gong with {0} standing beside it, a deep long note that went on and on and came up through their boots. A big silver fish came out from under it, the size of a dog, and drummed again, quieter: a drum fish, the bell drum.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLIX (" + d + "): " + e, 81241501); }
            }
        }

        static bool Mine(string d) { return d == Wrasse || d == Blenny || d == Comb || d == Drum; }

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

        // ---- the wrasse: the worst cut of a hurt diver nearby, picked clean
        static void Cleaned(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                Hediff_Injury worst = null;
                List<Hediff> hs = p.health.hediffSet.hediffs;
                for (int k = 0; k < hs.Count; k++)
                {
                    Hediff_Injury inj = hs[k] as Hediff_Injury;
                    if (inj == null || inj.IsPermanent() || inj.Severity <= 0f) continue;
                    if (worst == null || inj.Severity > worst.Severity) worst = inj;
                }
                if (worst == null) continue;
                worst.Heal(WrasseHeal);
                Acted(f, p, kind, now, "*pick pick*", Blue);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the comb jelly and the drum: a memory for a diver nearby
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

        // ---- the blenny: a diver nearby learns a little of something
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
