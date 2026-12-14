// THE STRATUM'S NEW LIFE, LXXV (sea-life variety round, 14 Dec). After LXXIV, 41 of the strata and the town under them
// still had four creatures by night. The next four in the list, the upside-down sea, the salt cathedral, the wishing
// floor and the upturned aquarium, each get a fifth, with a use of its own to a diver, the same way as LI to LXXIV. They
// are in the night lists (PitBiomes.cs), so each is only about at night. Every 250 ticks on a cesspit layer, from
// PitHunt. Kept while the layer is (not saved). 37 strata are left with four.
//
//  - THE SUNBATHER (the upside-down sea, by night): an ocean sunfish, round and silver and as wide as a cartwheel, that
//    lies flat on its side on the bright floor basking the way sunfish lie at the top of the sea; it lets a tired diver
//    (rest under TiredBelow) lie back on its warm side, rocking, and they rest there (rest +Float), "*lain on in the
//    light*". Once a day to each diver. The first time, a message.
//  - THE SALT DOCTOR (the salt cathedral, by night): a little doctor fish, white as salt with a rose stripe, that goes
//    over a diver's wounds the way the doctor fish of the hot springs go over a bather's feet and leaves them packed
//    with salt: an untended wound is tended (quality Packing), or failing that an infection is driven back (severity
//    -Cleanse), "*packed with salt*". Once a quarter-day to each diver. The first time, a message.
//  - THE DREAMFISH (the wishing floor, by night): a salema, the dreamfish of the old coasts whose flesh gives visions,
//    silver with gold stripes from nose to tail, that turns on its side over the coins and catches the light so that a
//    diver who looks at it sees, for a moment, what they wished for when they threw a coin (OS_PitThought_WishSeen),
//    "*what you wished for*". Once a day to each diver. The first time, a message.
//  - THE GLASS PLECO (the upturned aquarium, by night): a suckermouth catfish, the kind that keeps every aquarium's
//    glass clean, armoured in brown plates with a sail of a dorsal fin, that does the same for the divers: it fastens
//    on the worst-worn thing a diver has on and works over it, and it comes off mended (hit points +Mend of its most),
//    "*the glass wiped*". Once a day to each diver. The first time, a message.
//
// ErrorOnce 81241751 (81241752 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXXV
    {
        public const string Sun = "Fish_Pit_Sunbather", Doctor = "Fish_Pit_SaltDoctor", Dream = "Fish_Pit_Dreamfish", Pleco = "Fish_Pit_GlassPleco", WishThought = "OS_PitThought_WishSeen";
        public const float Reach = 5f, TiredBelow = 0.6f, Float = 0.15f, Packing = 0.35f, Cleanse = 0.12f, Mend = 0.1f, WornBelow = 0.9f;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool sunTold, doctorTold, dreamTold, plecoTold;
        static Map last;

        static readonly Color Sunny = new Color(1f, 0.95f, 0.75f), Salt = new Color(1f, 0.8f, 0.82f), Gold = new Color(1f, 0.85f, 0.4f), Pleco_ = new Color(0.75f, 0.9f, 0.95f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); sunTold = doctorTold = dreamTold = plecoTold = false; last = map; }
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
                    if (d == Sun) Raft(f, divers, now, 1);
                    else if (d == Doctor) Packed(f, divers, now, 2);
                    else if (d == Dream) Wished(f, divers, now, 3);
                    else if (d == Pleco) Wiped(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXV (" + d + "): " + e, 81241751); }
            }
        }

        static bool Mine(string d) { return d == Sun || d == Doctor || d == Dream || d == Pleco; }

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

        // ---- the sunbather: lain on in the light
        static void Raft(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.needs != null && q.needs.rest != null && q.needs.rest.CurLevel < TiredBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + Float);
            Acted(f, p, kind, now, "*lain on in the light*", Sunny);
            Told(ref sunTold, "A round silver fish as wide as a cartwheel, all head and fins, lay flat on its side on the bright floor of the upside-down sea, basking, and when " + p.LabelShort + " came near it rolled one big eye up at them and did not move; so " + p.LabelShort + " lay down on its warm side and rested there a while, rocking with the light, with the dark overhead, and got up rested.", p);
        }

        // ---- the salt doctor: packed with salt
        static void Packed(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { return Untended(q) != null || q.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.WoundInfection) != null; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Hediff wound = Untended(p);
            if (wound != null) wound.Tended(Packing, Packing);
            else
            {
                Hediff bad = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.WoundInfection);
                if (bad == null) { rest[f.thingIDNumber] = now + Idle; return; }
                bad.Severity = Mathf.Max(0.01f, bad.Severity - Cleanse);
            }
            Acted(f, p, kind, now, "*packed with salt*", Salt);
            Told(ref doctorTold, "A little white fish with a rose stripe, no longer than a finger, came out from between the salt pillars and went over " + p.LabelShort + "'s wounds the way the doctor fish of the hot springs go over a bather's feet, nibbling, and left them packed white with salt. It stung. Nothing rots in the salt cathedral.", p);
        }

        static Hediff Untended(Pawn p)
        {
            List<Hediff> hs = p.health.hediffSet.hediffs;
            for (int i = 0; i < hs.Count; i++)
            {
                Hediff_Injury inj = hs[i] as Hediff_Injury;
                if (inj != null && inj.TendableNow()) return inj;
            }
            return null;
        }

        // ---- the dreamfish: what you wished for
        static void Wished(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(WishThought);
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.needs != null && q.needs.mood != null; });
            if (p == null || th == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.mood.thoughts.memories.TryGainMemory(th);
            Acted(f, p, kind, now, "*what you wished for*", Gold);
            Told(ref dreamTold, "A silver fish striped gold from nose to tail turned on its side over the coins in front of " + p.LabelShort + " and caught the light, and for a moment, looking at it, " + p.LabelShort + " saw what they had wished for the last time they threw a coin down a well. Then it was only a fish. The old coasts call it the dreamfish, and do not eat it.", p);
        }

        // ---- the glass pleco: the glass wiped
        static void Wiped(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return Worn(q) != null; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Apparel a = Worn(p);
            if (a == null) { rest[f.thingIDNumber] = now + Idle; return; }
            a.HitPoints = Mathf.Min(a.MaxHitPoints, a.HitPoints + Mathf.Max(1, Mathf.RoundToInt(a.MaxHitPoints * Mend)));
            Acted(f, p, kind, now, "*the glass wiped*", Pleco_);
            Told(ref plecoTold, "A brown armoured catfish with a sail of a fin, the kind that keeps every aquarium's glass clean, came off the long glass wall and fastened its sucker mouth on " + p.LabelShort + "'s " + a.LabelShortCap + ", and worked its way over every inch of it, and let go; and the " + a.LabelShort + " was cleaner, and mended, than it had been for a long time.", p);
        }

        static Apparel Worn(Pawn p)
        {
            if (p.apparel == null) return null;
            List<Apparel> worn = p.apparel.WornApparel;
            Apparel worst = null; float least = WornBelow;
            for (int i = 0; i < worn.Count; i++)
            {
                Apparel a = worn[i];
                if (a == null || !a.def.useHitPoints || a.MaxHitPoints <= 0) continue;
                float frac = a.HitPoints / (float)a.MaxHitPoints;
                if (frac < least) { least = frac; worst = a; }
            }
            return worst;
        }
    }
}
