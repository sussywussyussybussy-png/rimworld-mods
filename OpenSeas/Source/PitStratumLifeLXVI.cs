// THE STRATUM'S NEW LIFE, LXVI (sea-life variety round, 14 Dec). The first layer's four natural places, the drowned
// garden, the blazing reef, the kelp cathedral and the ice grotto, had only four creatures by night; each gets a fifth,
// with a use of its own to a diver, the same way as LI to LXV (PitStratumLifeLI.cs ... PitStratumLifeLXV.cs). They are
// in the night lists (PitBiomes.cs), so each is only about at night. Every 250 ticks on a cesspit layer, from PitHunt.
// Kept while the layer is (not saved).
//
//  - THE MOONFLOWER NUDIBRANCH (the drowned garden, by night): a pale cream sea slug whose cerata open at dusk like
//    moonflowers, white trumpets glowing faintly green in the throat, and give off a scent like a summer garden after
//    dark; a diver within five cells breathes it through their seals (OS_PitThought_Moonflower, +4, half a day),
//    "*moonflowers*". Once a day to each diver. The first time, a message.
//  - THE VEIL PARROTFISH (the blazing reef, by night): a blue-green parrotfish that blows a bubble of clear slime round
//    itself to sleep in, so the reef's hunters cannot smell it; it blows one round a diver within five cells too, and
//    teeth and spines slide off it for a while (OS_PitParrotVeil: sharp armour +0.12, blunt +0.06, a quarter of a day),
//    "*a veil*". Once a quarter of a day to each diver. The first time, a message.
//  - THE CRADLE WRASSE (the kelp cathedral, by night): a slim bronze wrasse that sleeps rolled loose in a kelp blade; it
//    rolls a tired diver (rest under TiredBelow) within five cells in one too and rocks them a little, and they come out
//    of it rested (rest +CradleRest), "*rocked*". Once a quarter of a day to each diver. The first time, a message.
//  - THE RIMECOAT SNAILFISH (the ice grotto, by night): a pink, clear, tadpole-shaped snailfish whose antifreeze slime
//    has frozen to a glittering rime on its back; it rubs some of the slime on a diver within five cells, and the cold
//    gets into them less for a while (OS_PitRimeCoat: comfortable down to 10 degrees colder, a quarter of a day),
//    "*rime*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241667 (81241668 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXVI
    {
        public const string Nudibranch = "Fish_Pit_MoonflowerNudibranch", Parrot = "Fish_Pit_VeilParrotfish", Wrasse = "Fish_Pit_CradleWrasse", Snailfish = "Fish_Pit_RimecoatSnailfish";
        public const string MoonThought = "OS_PitThought_Moonflower", VeilHediff = "OS_PitParrotVeil", RimeHediff = "OS_PitRimeCoat";
        public const float Reach = 5f, TiredBelow = 0.6f, CradleRest = 0.15f;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool moonTold, veilTold, cradleTold, rimeTold;
        static Map last;

        static readonly Color Moon = new Color(0.85f, 1f, 0.85f), Veil = new Color(0.85f, 0.95f, 1f), Kelp = new Color(0.9f, 0.75f, 0.35f), Rime = new Color(0.9f, 0.97f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); moonTold = veilTold = cradleTold = rimeTold = false; last = map; }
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
                    if (d == Nudibranch) Moonflowers(f, divers, now, 1);
                    else if (d == Parrot) VeilOf(f, divers, now, 2);
                    else if (d == Wrasse) Cradle(f, divers, now, 3);
                    else if (d == Snailfish) RimeOf(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXVI (" + d + "): " + e, 81241667); }
            }
        }

        static bool Mine(string d) { return d == Nudibranch || d == Parrot || d == Wrasse || d == Snailfish; }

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

        // ---- the nudibranch: moonflowers
        static void Moonflowers(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(MoonThought);
            Pawn p = t != null ? Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.needs != null && q.needs.mood != null; }) : null;
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.mood.thoughts.memories.TryGainMemory(t);
            Acted(f, p, kind, now, "*moonflowers*", Moon);
            Told(ref moonTold, "In the dark of the drowned garden a pale sea slug had opened all its cerata at once, like a bed of moonflowers opening at dusk, white trumpets with a faint green glow down in their throats. " + p.LabelShort + " stopped by it. There was a smell, somehow, even through the seals: a summer garden, late, after everyone has gone in.", p);
        }

        // ---- the parrotfish: a veil
        static void VeilOf(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(VeilHediff);
            Pawn p = Unmarked(f, divers, kind, now, hd);
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.health.AddHediff(hd);
            Acted(f, p, kind, now, "*a veil*", Veil);
            Told(ref veilTold, "A blue-green parrotfish settling for the night on the blazing reef blew a bubble of clear slime round itself to sleep in, so the reef's hunters would not smell it, and then, as if it had got the habit, swam round " + p.LabelShort + " and blew one round them too. It clings like wet silk. Teeth and spines will slide off it for a while.", p);
        }

        // ---- the wrasse: rocked
        static void Cradle(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { return q.needs != null && q.needs.rest != null && q.needs.rest.CurLevel < TiredBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.rest.CurLevel = Mathf.Min(p.needs.rest.MaxLevel, p.needs.rest.CurLevel + CradleRest);
            Acted(f, p, kind, now, "*rocked*", Kelp);
            Told(ref cradleTold, "A slim bronze wrasse that sleeps rolled loose in a kelp blade in the kelp cathedral rolled tired " + p.LabelShort + " up in one too, a great golden blade wound round and round them, and the kelp rocked them in the swell the way it rocks the wrasse. When it unrolled them they had had something very like a night's sleep.", p);
        }

        // ---- the snailfish: rime
        static void RimeOf(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(RimeHediff);
            Pawn p = Unmarked(f, divers, kind, now, hd);
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.health.AddHediff(hd);
            Acted(f, p, kind, now, "*rime*", Rime);
            Told(ref rimeTold, "A pink snailfish of the ice grotto, clear as boiled sweets, its back glittering with a rime of its own frozen slime, came up and rubbed itself along " + p.LabelShort + "'s suit. The slime is what keeps a snailfish's blood from freezing. A coat of it does the same, a little, for a diver.", p);
        }
    }
}
