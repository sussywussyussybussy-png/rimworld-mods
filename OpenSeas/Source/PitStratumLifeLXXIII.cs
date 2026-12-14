// THE STRATUM'S NEW LIFE, LXXIII (sea-life variety round, 14 Dec). After LXXII, 4 natural places still had only four
// creatures by night: the eighth layer's four, the unbottom, the leviathan's road, the hollow moon and the black maw. Each
// gets a fifth, with a use of its own to a diver, the same way as LI to LXXII. They are in the night lists (PitBiomes.cs),
// so each is only about at night. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
// Every natural place now has five creatures by night.
//
//  - THE TONGUEFISH (the unbottom, by night): the deepest flatfish there is, a pale little tongue-shaped sole with both
//    eyes crowded on one side and its fins running all the way round into a pointed tail; it lies flat in the cracks
//    between the slabs, and when a diver comes it slides out from under what it was lying on, and leaves it (Silver
//    CoinMin-CoinMax), "*a coin in the crack*". Once a day to each diver. The first time, a message.
//  - THE HALOSAUR (the leviathan's road, by night): a long pale eel-like fish with a pointed snout and a tail tapering
//    to a thread, that swims head-down along the trench the great thing wears, as if it had always been following it;
//    it lies along the trench beside a diver who is worn out (rest under TiredBelow) and keeps still, and so do they,
//    and they rest (rest +Doze), "*a long stillness*". Once a day to each diver. The first time, a message.
//  - THE FLAPJACK (the hollow moon, by night): a flapjack octopus, a soft orange pancake with two little ear fins,
//    that settles flat on the dust like a dropped glove; it settles over a diver's worst fresh wound like a cool hand
//    (the worst injury heals Poultice), "*a cool hand*". Once a day to each diver. The first time, a message.
//  - THE LANCETFISH (the black maw, by night): a long thin silver fish all teeth and sail, a huge dorsal fin running
//    the length of its back and a mouth of long fangs that eats its own kind; it squares up to a diver among the teeth
//    of the maw and snaps at them until they snap back (Melee +Bite xp), "*bite back*". Once a day to each diver. The
//    first time, a message.
//
// ErrorOnce 81241734 (81241735 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXXIII
    {
        public const string Tongue = "Fish_Pit_Tonguefish", Halosaur = "Fish_Pit_Halosaur", Flapjack = "Fish_Pit_Flapjack", Lancet = "Fish_Pit_Lancetfish";
        public const float Reach = 5f, TiredBelow = 0.5f, Doze = 0.2f, Poultice = 4f, Bite = 250f;
        public const int CoinMin = 6, CoinMax = 14;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool tongueTold, halosaurTold, flapjackTold, lancetTold;
        static Map last;

        static readonly Color Silver = new Color(0.85f, 0.88f, 0.95f), Pale = new Color(0.8f, 0.85f, 0.9f), Orange = new Color(1f, 0.6f, 0.35f), Fang = new Color(1f, 0.45f, 0.4f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); tongueTold = halosaurTold = flapjackTold = lancetTold = false; last = map; }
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
                    if (d == Tongue) Coin(f, divers, now, 1);
                    else if (d == Halosaur) Stillness(f, divers, now, 2);
                    else if (d == Flapjack) CoolHand(f, divers, now, 3);
                    else if (d == Lancet) BiteBack(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXIII (" + d + "): " + e, 81241734); }
            }
        }

        static bool Mine(string d) { return d == Tongue || d == Halosaur || d == Flapjack || d == Lancet; }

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

        // ---- the tonguefish: a coin in the crack
        static void Coin(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, null);
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Thing t = ThingMaker.MakeThing(ThingDefOf.Silver);
            t.stackCount = Rand.RangeInclusive(CoinMin, CoinMax);
            GenPlace.TryPlaceThing(t, f.Position, f.Map, ThingPlaceMode.Near);
            Acted(f, p, kind, now, "*a coin in the crack*", Silver);
            Told(ref tongueTold, "A pale little flatfish no bigger than a tongue, both its eyes crowded onto one side, was lying flat in a crack between two slabs of the unbottom, and when " + p.LabelShort + " came near it slid out and away over the black stone and left behind what it had been lying on: coins, old ones, from a long way up.", p);
        }

        // ---- the halosaur: a long stillness
        static void Stillness(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.needs != null && q.needs.rest != null && q.needs.rest.CurLevel < TiredBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + Doze);
            Acted(f, p, kind, now, "*a long stillness*", Pale);
            Told(ref halosaurTold, "A long pale fish with a pointed snout and a tail that tapered away to a thread came down the leviathan's road head-first, the way it always comes, and lay along the trench beside " + p.LabelShort + ", who was worn out, and kept quite still. So did " + p.LabelShort + ". When they moved again they were rested, and it had gone on down the road.", p);
        }

        // ---- the flapjack: a cool hand on the worst fresh wound
        static void CoolHand(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return Worst(q) != null; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Hediff_Injury w = Worst(p);
            if (w == null) { rest[f.thingIDNumber] = now + Idle; return; }
            w.Heal(Poultice);
            Acted(f, p, kind, now, "*a cool hand*", Orange);
            Told(ref flapjackTold, "A soft orange octopus as flat as a pancake, with two little fins on top like ears, lifted off the grey dust of the hollow moon and drifted to " + p.LabelShort + " and settled over the worst of their cuts like a cool hand, and stayed there a while, and when it lifted off again the cut had begun to close.", p);
        }

        static Hediff_Injury Worst(Pawn p)
        {
            if (p == null || p.health == null) return null;
            Hediff_Injury worst = null;
            List<Hediff> hs = p.health.hediffSet.hediffs;
            for (int k = 0; k < hs.Count; k++)
            {
                Hediff_Injury inj = hs[k] as Hediff_Injury;
                if (inj == null || inj.IsPermanent() || inj.Severity <= 0f) continue;
                if (worst == null || inj.Severity > worst.Severity) worst = inj;
            }
            return worst;
        }

        // ---- the lancetfish: bite back
        static void BiteBack(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.skills != null && q.skills.GetSkill(SkillDefOf.Melee) != null && !q.skills.GetSkill(SkillDefOf.Melee).TotallyDisabled; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.skills.Learn(SkillDefOf.Melee, Bite, true);
            Acted(f, p, kind, now, "*bite back*", Fang);
            Told(ref lancetTold, "A long thin silver fish, all sail and teeth, a fin like a sail the length of its back and a mouth full of long fangs, came out between the teeth of the black maw and squared up to " + p.LabelShort + " and snapped at them, and snapped, and kept snapping until " + p.LabelShort + " snapped back. Then it seemed satisfied, and went.", p);
        }
    }
}
