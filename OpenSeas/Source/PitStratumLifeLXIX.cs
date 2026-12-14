// THE STRATUM'S NEW LIFE, LXIX (sea-life variety round, 14 Dec). After LXVIII, 20 natural places still had only four
// creatures by night. The fourth layer's four natural places, the brine vents, the lava gardens, the tar pits and the
// sulphur springs, each get a fifth, with a use of its own to a diver, the same way as LI to LXVIII. They are in the night
// lists (PitBiomes.cs), so each is only about at night. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the
// layer is (not saved). 16 natural places are left with four.
//
//  - THE BRINE VENT CRAB (the brine vents, by night): a ghost-white vent crab, rust-stained, that picks the metal out of
//    the vent chimneys' crust and leaves what it cannot eat at a diver's feet: a nugget of vent silver (Silver
//    SilverMin-SilverMax), "*a nugget*". Once a day to each diver. The first time, a message.
//  - THE CINDER BLENNY (the lava gardens, by night): a charcoal blenny freckled with ember-orange, with little frilled
//    horns over its eyes, that lives in a hole in warm black glass and leads a tired diver (rest under RestBelow) to a
//    warm hollow beside it to doze a little (rest +Doze), "*a warm stone*". Once a quarter of a day to each diver. The
//    first time, a message.
//  - THE SEEP SNAILFISH (the tar pits, by night): a soft, pale pink snailfish like a tadpole of jelly, that clings with
//    the sucker on its belly to the glove of a diver who is low (mood under MoodBelow) and will not let go for a while
//    (OS_PitThought_SeepSnailfish, +4 for a day), "*it holds on*". Once a day to each diver. The first time, a message.
//  - THE SPRING NUDIBRANCH (the sulphur springs, by night): a sulphur-yellow sea slug with a fringe of orange cerata,
//    that crawls onto a diver in pain (pain over PainAbove) and lays its warm mucus over the ache (OS_PitNudibranchBalm:
//    pain x0.6, a quarter of a day), "*a balm*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241699 (81241700 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXIX
    {
        public const string Crab = "Fish_Pit_VentCrab", Blenny = "Fish_Pit_CinderBlenny", Snail = "Fish_Pit_SeepSnailfish", Nudi = "Fish_Pit_SpringNudibranch";
        public const string BalmHediff = "OS_PitNudibranchBalm", SnailThought = "OS_PitThought_SeepSnailfish";
        public const float Reach = 5f, RestBelow = 0.45f, Doze = 0.12f, MoodBelow = 0.5f, PainAbove = 0.1f;
        public const int SilverMin = 3, SilverMax = 6;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool crabTold, blennyTold, snailTold, nudiTold;
        static Map last;

        static readonly Color Silvery = new Color(0.85f, 0.88f, 0.92f), Ember = new Color(1f, 0.55f, 0.2f), Pink = new Color(1f, 0.75f, 0.8f), Sulphur = new Color(1f, 0.92f, 0.3f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); crabTold = blennyTold = snailTold = nudiTold = false; last = map; }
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
                    if (d == Crab) Nugget(f, divers, now, 1);
                    else if (d == Blenny) WarmStone(f, divers, now, 2);
                    else if (d == Snail) HoldsOn(f, divers, now, 3);
                    else if (d == Nudi) Balm(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXIX (" + d + "): " + e, 81241699); }
            }
        }

        static bool Mine(string d) { return d == Crab || d == Blenny || d == Snail || d == Nudi; }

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

        static Pawn Near(FishPawn f, List<Pawn> divers, int kind, int now, int within, Predicate<Pawn> wants)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (Diver(p) && p.Position.InHorDistOf(f.Position, Reach) && !Recently(p, kind, now, within) && (wants == null || wants(p))) return p;
            }
            return null;
        }

        // ---- the vent crab: a nugget
        static void Nugget(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, null);
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Thing t = ThingMaker.MakeThing(ThingDefOf.Silver);
            t.stackCount = Rand.RangeInclusive(SilverMin, SilverMax);
            GenPlace.TryPlaceThing(t, p.Position, p.Map, ThingPlaceMode.Near);
            Acted(f, p, kind, now, "*a nugget*", Silvery);
            Told(ref crabTold, "A ghost-white crab, stained rust-red about the legs, came sidling down off a vent chimney in the night with something in its claw, and set it down at " + p.LabelShort + "'s feet, and went back up. It was a nugget of silver, picked out of the chimney's crust: the vent crabs eat the crust for what lives in it and leave the metal.", p);
        }

        // ---- the cinder blenny: a warm stone
        static void WarmStone(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { return q.needs != null && q.needs.rest != null && q.needs.rest.CurLevel < RestBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + Doze);
            Acted(f, p, kind, now, "*a warm stone*", Ember);
            Told(ref blennyTold, "A little charcoal blenny freckled with ember-orange put its head out of a hole in the black glass, looked at " + p.LabelShort + " out of the frilled horns over its eyes, and darted to a hollow in the glass beside its hole, and back, and to the hollow again, until they followed it. The hollow was warm as a bed. They lay in it a little, with the blenny watching, and dozed.", p);
        }

        // ---- the seep snailfish: it holds on
        static void HoldsOn(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThoughtDef td = DefDatabase<ThoughtDef>.GetNamedSilentFail(SnailThought);
            if (td == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.needs != null && q.needs.mood != null && q.needs.mood.CurLevel < MoodBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.mood.thoughts.memories.TryGainMemory(td);
            Acted(f, p, kind, now, "*it holds on*", Pink);
            Told(ref snailTold, "A soft pale-pink snailfish, a tadpole of jelly with little black eyes, came up out of the seep by the tar and stuck itself by the sucker on its belly to " + p.LabelShort + "'s glove, and would not let go. It hung there a long while, the way a small child holds a hand, and then let go and went back into the dark.", p);
        }

        // ---- the spring nudibranch: a balm
        static void Balm(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(BalmHediff);
            if (hd == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Pawn p = Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { return q.health.hediffSet.GetFirstHediffOfDef(hd) == null && q.health.hediffSet.PainTotal > PainAbove; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.health.AddHediff(hd);
            Acted(f, p, kind, now, "*a balm*", Sulphur);
            Told(ref nudiTold, "A sulphur-yellow sea slug with a fringe of orange plumes along its back crawled up out of a hot spring and onto " + p.LabelShort + ", who was hurting, and went slowly over the worst of it, leaving behind it a warm mucus that smelt of the springs and took the edge off the ache.", p);
        }
    }
}
