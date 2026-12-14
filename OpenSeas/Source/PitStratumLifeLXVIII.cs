// THE STRATUM'S NEW LIFE, LXVIII (sea-life variety round, 14 Dec). After LXVII, 24 of the natural places still had only
// four creatures by night (and most of the drowned town too). The third layer's four natural places, the twilight shelf,
// the jellyfish bloom, the amber trench and the aurora shelf, each get a fifth, with a use of its own to a diver, the same
// way as LI to LXVII. They are in the night lists (PitBiomes.cs), so each is only about at night. Every 250 ticks on a
// cesspit layer, from PitHunt. Kept while the layer is (not saved). 20 natural places are left with four.
//
//  - THE EMBER LANTERNSHARK (the twilight shelf, by night): a lanternshark no longer than a forearm, its belly lit
//    ember-orange the way a lanternshark's is lit blue, that takes to a diver within five cells and swims under them for
//    a while, lighting the floor ahead (OS_PitLanternLit: sight +0.1, a quarter of a day), "*a light below*". Once a
//    quarter of a day to each diver. The first time, a message.
//  - THE MAN-OF-WAR FISH (the jellyfish bloom, by night): the little blue-blotched fish that lives among the bloom's
//    stinging tentacles and is never stung, that leads a diver with venom in them (toxic buildup over ToxicAbove) out
//    through the tentacles the safe way, and they shake off some of it (toxic buildup -Clear), "*this way*". Once a
//    quarter of a day to each diver. The first time, a message.
//  - THE AMBER SEALING WORM (the amber trench, by night): a fat golden bristleworm that oozes the trench's resin from
//    its bristles; it creeps onto a diver's open, untended wound and seals it in amber as well as a field dressing
//    would (one untended injury tended, quality SealQuality), "*sealed*". Once a quarter of a day to each diver. The
//    first time, a message.
//  - THE AURORA SEA ANGEL (the aurora shelf, by night): a sea angel, a shell-less snail with two little wings, glass
//    clear and lit in the aurora's greens and violets, that dances in front of a diver in need of it (recreation under
//    JoyBelow) within five cells until they forget themselves watching it (recreation +AngelJoy), "*a dance*". Once a
//    quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241690 (81241691 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXVIII
    {
        public const string Shark = "Fish_Pit_EmberLanternshark", Nomeus = "Fish_Pit_ManOfWarFish", Worm = "Fish_Pit_AmberSealWorm", Angel = "Fish_Pit_AuroraSeaAngel";
        public const string LitHediff = "OS_PitLanternLit";
        public const float Reach = 5f, ToxicAbove = 0.05f, Clear = 0.08f, SealQuality = 0.4f, JoyBelow = 0.7f, AngelJoy = 0.15f;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool sharkTold, nomeusTold, wormTold, angelTold;
        static Map last;

        static readonly Color Ember = new Color(1f, 0.6f, 0.25f), Blue = new Color(0.45f, 0.6f, 1f), Amber = new Color(1f, 0.75f, 0.25f), Aurora = new Color(0.6f, 1f, 0.75f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); sharkTold = nomeusTold = wormTold = angelTold = false; last = map; }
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
                    if (d == Shark) LightBelow(f, divers, now, 1);
                    else if (d == Nomeus) ThisWay(f, divers, now, 2);
                    else if (d == Worm) Sealed(f, divers, now, 3);
                    else if (d == Angel) Dance(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXVIII (" + d + "): " + e, 81241690); }
            }
        }

        static bool Mine(string d) { return d == Shark || d == Nomeus || d == Worm || d == Angel; }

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

        static Pawn Unmarked(FishPawn f, List<Pawn> divers, int kind, int now, HediffDef hd)
        {
            if (hd == null) return null;
            return Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { return q.health.hediffSet.GetFirstHediffOfDef(hd) == null; });
        }

        // ---- the lanternshark: a light below
        static void LightBelow(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(LitHediff);
            Pawn p = Unmarked(f, divers, kind, now, hd);
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.health.AddHediff(hd);
            Acted(f, p, kind, now, "*a light below*", Ember);
            Told(ref sharkTold, "A little lanternshark, no longer than a forearm, its belly lit ember-orange, came up out of the twilight shelf's dark and took to " + p.LabelShort + ", and swam along under them, a hand's breadth below, so that its light lay on the floor ahead of them wherever they went. They could see a good deal better for it.", p);
        }

        // ---- the man-of-war fish: this way
        static void ThisWay(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            HediffDef tox = HediffDefOf.ToxicBuildup;
            Pawn p = Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { Hediff h = q.health.hediffSet.GetFirstHediffOfDef(tox); return h != null && h.Severity > ToxicAbove; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Hediff had = p.health.hediffSet.GetFirstHediffOfDef(tox);
            had.Severity = Mathf.Max(0f, had.Severity - Clear);
            Acted(f, p, kind, now, "*this way*", Blue);
            Told(ref nomeusTold, "A little silver fish blotched with blue, a man-of-war fish, the one fish in the bloom the tentacles never sting, came and hung in front of " + p.LabelShort + ", who had been stung, and then turned and went off slowly through the tentacles, waiting for them. They followed it the way it went, which was the only way through that touched nothing, and came out the other side clearer-headed than they went in.", p);
        }

        // ---- the sealing worm: sealed
        static void Sealed(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Hediff_Injury open = null;
            Pawn p = Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { open = Untended(q); return open != null; });
            if (p == null || open == null) { rest[f.thingIDNumber] = now + Idle; return; }
            open.Tended(SealQuality, SealQuality);
            Acted(f, p, kind, now, "*sealed*", Amber);
            Told(ref wormTold, "A fat golden bristleworm crept out of the amber trench's resin in the night and up onto " + p.LabelShort + ", and stopped at an open wound, and oozed over it the trench's own resin from its bristles until it was sealed under a clear amber skin, as well as any field dressing. Then it crept off again. There is a little bubble in the amber, with something in it.", p);
        }

        static Hediff_Injury Untended(Pawn p)
        {
            var hurt = new List<Hediff_Injury>();
            p.health.hediffSet.GetHediffs<Hediff_Injury>(ref hurt);
            for (int i = 0; i < hurt.Count; i++)
                if (!hurt[i].IsPermanent() && hurt[i].TendableNow()) return hurt[i];
            return null;
        }

        // ---- the sea angel: a dance
        static void Dance(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { return q.needs != null && q.needs.joy != null && q.needs.joy.CurLevel < JoyBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + AngelJoy);
            Acted(f, p, kind, now, "*a dance*", Aurora);
            Told(ref angelTold, "A sea angel, a little shell-less snail glass-clear but for the aurora's greens and violets moving through it, came down out of the curtains of light over the shelf and danced in front of " + p.LabelShort + " on its two small wings, round and round and up and down, for no reason anybody knows. " + p.LabelShort.CapitalizeFirst() + " forgot themself entirely, watching it.", p);
        }
    }
}
