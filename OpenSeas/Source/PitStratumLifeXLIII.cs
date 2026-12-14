// THE STRATUM'S NEW LIFE, XLIII (sea-life variety round, 14 Dec). A fifth creature by day for four more places, the
// third layer's jellyfish bloom, amber trench and aurora shelf and the fourth's brine vents, each with a use of its own to
// a diver, the same way as XLII (PitStratumLifeXLII.cs). Every 250 ticks on a cesspit layer, from PitHunt. Kept while
// the layer is (not saved).
//
//  - VENUS'S GIRDLE (the jellyfish bloom, by day): a comb jelly a yard long and as thin as a ribbon, clear as glass, that
//    swims by rippling, and down both its edges the combs break the light into running rainbows. A diver within five
//    cells who watches it learns something about colour (Artistic +GirdleXp), "*rainbows*". Once a quarter of a day to
//    each diver. The first time, a message.
//  - THE SEA LILY (the amber trench, by day): a crinoid on a long jointed stalk, feather arms spread to the current, the
//    same shape exactly as the ones in the trench's stone. Now and then it sheds a length of stalk, and the joints are
//    little stone stars: a diver within five cells is given a fossil (OS_PitFossil) one time in LilyFossil, and the
//    rest of the time a little silver's worth of star beads (LilyMin to LilyMax silver), "*star beads*". Once a quarter
//    of a day to each diver. The first time, a message.
//  - THE BEARDED SEAL (the aurora shelf, by day): a big grey seal with a wonderful moustache, whose song is a long
//    falling trill that goes on and on under the ice. Every diver within SealReach hears it (a memory, OS_PitHeardSealSong,
//    +4 for half a day), "*trill*". Once in SealGap ticks. The first time, a message.
//  - THE VENT MUSSEL (the brine vents, by day): a clump of long brown mussels on the vent stone, that keep bacteria in
//    their gills which live on the vent water's sulphur, and so feed them, so they never go hungry and grow fat in the
//    dark. A clump of them comes away in a hungry diver's hand (food below MusselHungry, within five cells): their
//    hunger is eased (food +MusselFood), "*a mussel, opened*". Once a quarter of a day to each diver. The first time,
//    a message.
//
// ErrorOnce 81241426 (81241427 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXLIII
    {
        public const string Girdle = "Fish_Pit_VenusGirdle", Lily = "Fish_Pit_SeaLily", Seal = "Fish_Pit_BeardedSeal", Mussel = "Fish_Pit_VentMussel";
        public const string SongMemory = "OS_PitHeardSealSong";
        public const float Reach = 5f, SealReach = 14f, GirdleXp = 150f, MusselHungry = 0.5f, MusselFood = 0.25f;
        public const int PerQuarter = 15000, SealGap = 7500, FishRest = 2500, Idle = 250, LilyFossil = 5, LilyMin = 2, LilyMax = 5;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool girdleTold, lilyTold, sealTold, musselTold;
        static Map last;

        static readonly Color Rainbow = new Color(0.8f, 0.6f, 1f), Stone = new Color(0.88f, 0.8f, 0.65f), Ice = new Color(0.75f, 0.9f, 1f), Flesh = new Color(1f, 0.65f, 0.4f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); girdleTold = lilyTold = sealTold = musselTold = false; last = map; }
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
                    if (d == Girdle) Watched(f, divers, now, 1);
                    else if (d == Lily) Shed(f, divers, now, 2);
                    else if (d == Seal) Sang(f, divers, now);
                    else if (d == Mussel) Fed(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLIII (" + d + "): " + e, 81241426); }
            }
        }

        static bool Mine(string d) { return d == Girdle || d == Lily || d == Seal || d == Mussel; }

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

        // ---- Venus's girdle: running rainbows, and something learnt about colour
        static void Watched(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(SkillDefOf.Artistic);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(GirdleXp, true);
                Acted(f, p, kind, now, "*rainbows*", Rainbow);
                Told(ref girdleTold, "In the jellyfish bloom a ribbon of glass a yard long came rippling past " + p.LabelShort + ", so thin it was hardly there, and down both its edges ran rainbows, over and over, red into violet and round again: Venus's girdle, a comb jelly, breaking the light on its combs as it swims. " + p.LabelShort + " has been mixing colours differently since.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the sea lily: a length of old stalk, come apart into stone stars at a diver's feet
        static void Shed(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                bool fossil = Rand.RangeInclusive(1, LilyFossil) == 1;
                ThingDef what = fossil ? DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFossil") : ThingDefOf.Silver;
                if (what == null) { what = ThingDefOf.Silver; fossil = false; }
                Thing t = ThingMaker.MakeThing(what);
                t.stackCount = fossil ? 1 : Rand.RangeInclusive(LilyMin, LilyMax);
                GenPlace.TryPlaceThing(t, p.Position, f.Map, ThingPlaceMode.Near);
                Acted(f, p, kind, now, "*star beads*", Stone);
                Told(ref lilyTold, "In the amber trench, on a long jointed stalk, a sea lily had its feathered arms spread to the current, the same shape exactly as the ones set in the trench's stone; and as " + p.LabelShort + " watched it let go of a length of its old stalk, which came apart into little stone stars at their feet" + (fossil ? ", and one of them was older than the rest, much older: a fossil." : ". Star beads, the old miners called them, and strung them for rosaries."), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the vent mussel: a hungry diver fed
        static void Fed(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.food == null || p.needs.food.CurLevelPercentage >= MusselHungry) continue;
                p.needs.food.CurLevel = Mathf.Min(p.needs.food.MaxLevel, p.needs.food.CurLevel + MusselFood * p.needs.food.MaxLevel);
                Acted(f, p, kind, now, "*a mussel, opened*", Flesh);
                Told(ref musselTold, "Down at the brine vents, hungry, " + p.LabelShort + " put a hand on a clump of long brown mussels by a chimney and it came away, and they opened one with a knife, and it was fat and orange and sweet: vent mussels, that keep bacteria in their gills which live on the sulphur in the water, and feed them, so they never go hungry in the dark. " + p.LabelShort + " ate the clump.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the bearded seal: a song under the ice, heard by every diver near
        static void Sang(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef memory = DefDatabase<ThoughtDef>.GetNamedSilentFail(SongMemory);
            Pawn first = null;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, SealReach) || Recently(p, 3, now, SealGap)) continue;
                Served(p, 3, now);
                if (first == null) first = p;
                if (memory != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(memory);
            }
            if (first == null) { rest[f.thingIDNumber] = now + Idle; return; }
            rest[f.thingIDNumber] = now + SealGap + Rand.Range(-300, 300);
            MoteMaker.ThrowText(f.DrawPos, f.Map, "*trill*", Ice, 3.5f);
            Told(ref sealTold, "Under the aurora shelf, a sound came through the water to " + first.LabelShort + " that went on and on, a long falling trill like a whistle spun down a well, then a moan, then the trill again: a bearded seal, big and grey, with a wonderful moustache, singing under the ice the way they do. Everyone who heard it has been in a better mood since.", first);
        }
    }
}
