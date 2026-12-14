// THE STRATUM'S NEW LIFE, XLVI (sea-life variety round, 14 Dec). A fifth creature by day for four more places that had
// only eight, the sulphur springs, the mirror floor, the sponge gardens and the pearl beds, each with a use of its own
// to a diver, the same way as XLV (PitStratumLifeXLV.cs). Every 250 ticks on a cesspit layer, from PitHunt. Kept while
// the layer is (not saved).
//
//  - THE SULPHUR EEL (the sulphur springs, by day): a little eel as yellow as the crust it lives in, warm to the touch,
//    that comes out of its crack to a diver within five cells and lets itself be stroked like a cat: they learn a
//    little about gentling things (Animals +EelXp), "*it lets you*". Once a quarter of a day to each diver. The first
//    time, a message.
//  - THE SILVER DOLLAR (the mirror floor, by day): a round flat fish so silver its sides are mirrors, that hangs in
//    front of a diver within five cells, close, as if to look at itself in their faceplate; and they find themselves
//    practising their face in its sides (Social +DollarXp), "*a silver face*". Once a quarter of a day to each diver.
//    The first time, a message.
//  - THE NUDIBRANCH (the sponge gardens, by day): a sea slug striped in violet and gold that eats the sponges and keeps
//    their poisons in its own skin. A diver within five cells who watches it learns which sponges it eats and which it
//    leaves, and why (Medicine +SlugXp), "*it keeps the poison*". Once a quarter of a day to each diver. The first time,
//    a message.
//  - THE ABALONE (the pearl beds, by day): a sea snail with one great ear-shaped shell, rough outside and all rainbow
//    within, that clamps down on the rock and has to be prised off: a diver within five cells gets the knack of
//    working its shell (Crafting +AbaloneXp), and one time in AbalonePearl there is a little pearl under its foot (one
//    OS_SeaPearl), "*mother of pearl*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241469 (81241470 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXLVI
    {
        public const string Eel = "Fish_Pit_SulphurEel", Dollar = "Fish_Pit_SilverDollar", Slug = "Fish_Pit_Nudibranch", Abalone = "Fish_Pit_Abalone";
        public const string Pearl = "OS_SeaPearl";
        public const float Reach = 5f, EelXp = 200f, DollarXp = 200f, SlugXp = 200f, AbaloneXp = 150f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250, AbalonePearl = 5;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool eelTold, dollarTold, slugTold, abaloneTold;
        static Map last;

        static readonly Color Yellow = new Color(1f, 0.9f, 0.4f), Silver = new Color(0.9f, 0.92f, 0.95f), Violet = new Color(0.75f, 0.55f, 1f), Nacre = new Color(0.8f, 0.95f, 0.9f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); eelTold = dollarTold = slugTold = abaloneTold = false; last = map; }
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
                    if (d == Eel) Taught(f, divers, now, 1, SkillDefOf.Animals, EelXp, "*it lets you*", Yellow, ref eelTold, "A little eel as yellow as the sulphur crust came out of its crack beside {0} and pushed its head against their glove, and when {0} stroked it, it stayed, warm as a cat by a fire, and coiled round their wrist. A sulphur eel. {0} has a gentler hand for it since.", null);
                    else if (d == Dollar) Taught(f, divers, now, 2, SkillDefOf.Social, DollarXp, "*a silver face*", Silver, ref dollarTold, "On the mirror floor a round flat fish so silver its sides are mirrors came and hung in front of {0}'s faceplate, close, quite still, as if to look at itself in it; and {0} found themselves looking at their own face in its side, and trying a smile, and a better one. A silver dollar.", null);
                    else if (d == Slug) Taught(f, divers, now, 3, SkillDefOf.Medicine, SlugXp, "*it keeps the poison*", Violet, ref slugTold, "In the sponge gardens {0} watched a sea slug striped violet and gold go over the sponges one by one, eating some and leaving others, and worked out why: it eats the poisonous ones, and keeps their poison in its own skin, and nothing eats it. A nudibranch. {0} knows the sponges better now, and what is in them.", null);
                    else if (d == Abalone) Taught(f, divers, now, 4, SkillDefOf.Crafting, AbaloneXp, "*mother of pearl*", Nacre, ref abaloneTold, "In the pearl beds {0} prised a great ear-shaped shell off the rock, rough and grey outside, and inside all rainbow, mother of pearl, and turned it in the light a long time before they put it back. An abalone.", Pearl);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLVI (" + d + "): " + e, 81241469); }
            }
        }

        static bool Mine(string d) { return d == Eel || d == Dollar || d == Slug || d == Abalone; }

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

        static void Give(Map map, IntVec3 at, ThingDef def, int n)
        {
            if (def == null || n <= 0) return;
            Thing t = ThingMaker.MakeThing(def);
            t.stackCount = Mathf.Min(n, def.stackLimit);
            GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
        }

        // ---- each of them teaches a diver nearby a little of something; the abalone, one time in AbalonePearl, a pearl too
        static void Taught(FishPawn f, List<Pawn> divers, int now, int kind, SkillDef skill, float xp, string mote, Color col, ref bool told, string text, string bonus)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(skill);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(xp, true);
                bool pearl = false;
                if (bonus != null && Rand.RangeInclusive(1, AbalonePearl) == 1)
                {
                    ThingDef pd = DefDatabase<ThingDef>.GetNamedSilentFail(bonus);
                    if (pd != null) { Give(f.Map, p.Position, pd, 1); pearl = true; }
                }
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort) + (pearl ? " Under its foot, where it had sat on the rock for years, was a little pearl." : ""), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
