// THE STRATUM'S NEW LIFE, LVIII (sea-life variety round, 14 Dec). A fifth creature by day for four more places that had
// only eight, the drowned chemist's shop, the drowned tailor's shop, the drowned bandstand and the drowned telephone
// exchange, each with a use of its own to a diver, the same way as LI to LVII (PitStratumLifeLI.cs ... PitStratumLifeLVII.cs).
// Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE TINCTURE SEAHORSE (the drowned chemist's shop, by day): a seahorse of brown medicine-bottle glass, lit amber
//    through, with a cork for a coronet and a snout like a dropper; when a hurt diver comes within five cells it goes
//    over their cuts and dabs each with something that stings (up to DabWounds wounds heal by DabHeal, and toxic
//    buildup eases by DabTox), "*dab*". Once a quarter of a day to each diver. The first time, a message.
//  - THE PINSTRIPE GOBY (the drowned tailor's shop, by day): a charcoal goby with fine chalk pinstripes and a tailor's
//    chalk cross on its flank, its dorsal fin yellow and ticked like a tape measure; when a diver whose clothes are torn
//    comes within five cells it darns them, in and out with a thread of weed (up to MendItems worn things mended by
//    MendShare of their full strength), "*in and out*". Once a quarter of a day to each diver. The first time, a message.
//  - THE BANDSMAN CORNETFISH (the drowned bandstand, by day): a long cornetfish in bandsman's red, braided gold, with
//    brass buttons down it and its snout flared at the end like a cornet's bell; when a diver comes within five cells it
//    goes up onto the bandstand and plays them a tune through its snout, and the sheet music lifts on the stands
//    (OS_PitThought_Cornetfish, +3, half a day), "*ta-ra*". Once a quarter of a day to each diver. The first time, a message.
//  - THE LINE CATFISH (the drowned telephone exchange, by day): a black Bakelite catfish whose long barbels are coiled
//    cream telephone cords with brass jacks at the ends; when a diver comes within five cells it plugs one into the
//    board, and a lamp lights, and somebody a long way off talks to them for a while (Social, LineXp), "*putting you
//    through*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241583 (81241584 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLVIII
    {
        public const string Seahorse = "Fish_Pit_TinctureSeahorse", Goby = "Fish_Pit_PinstripeGoby", Cornet = "Fish_Pit_BandsmanCornetfish", Catfish = "Fish_Pit_LineCatfish";
        public const string TuneThought = "OS_PitThought_Cornetfish";
        public const float Reach = 5f, DabHeal = 3f, DabTox = 0.1f, MendShare = 0.12f, LineXp = 180f;
        public const int DabWounds = 2, MendItems = 2, PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool seahorseTold, gobyTold, cornetTold, catfishTold;
        static Map last;

        static readonly Color Amber = new Color(0.95f, 0.65f, 0.25f), Chalk = new Color(0.95f, 0.95f, 0.9f), Brass = new Color(1f, 0.8f, 0.3f), Lamp = new Color(1f, 0.9f, 0.6f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); seahorseTold = gobyTold = cornetTold = catfishTold = false; last = map; }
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
                    if (d == Seahorse) Dabbed(f, divers, now, 1);
                    else if (d == Goby) Mended(f, divers, now, 2);
                    else if (d == Cornet) Tune(f, divers, now, 3);
                    else if (d == Catfish) Line(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LVIII (" + d + "): " + e, 81241583); }
            }
        }

        static bool Mine(string d) { return d == Seahorse || d == Goby || d == Cornet || d == Catfish; }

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

        // ---- the seahorse: a hurt diver's cuts dabbed
        static void Dabbed(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                List<Hediff_Injury> hurt = new List<Hediff_Injury>();
                p.health.hediffSet.GetHediffs<Hediff_Injury>(ref hurt);
                int done = 0;
                for (int k = 0; k < hurt.Count && done < DabWounds; k++)
                {
                    if (hurt[k].IsPermanent() || hurt[k].Severity <= 0f) continue;
                    hurt[k].Heal(DabHeal);
                    done++;
                }
                Hediff tox = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.ToxicBuildup);
                if (tox != null) { tox.Severity = Mathf.Max(0.001f, tox.Severity - DabTox); done++; }
                if (done == 0) continue;
                Acted(f, p, kind, now, "*dab*", Amber);
                Told(ref seahorseTold, string.Format("A seahorse of brown medicine-bottle glass, lit amber right through, with a cork for a coronet and a snout like a dropper, came down off a shelf of the drowned chemist's shop to {0} and went over their cuts one by one, dabbing each with something out of its snout that stung like iodine. {0} held still for it, and afterwards the cuts were cleaner and closing.", p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the goby: a diver's torn clothes darned
        static void Mended(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || p.apparel == null || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                List<Apparel> worn = p.apparel.WornApparel;
                int done = 0;
                for (int k = 0; k < worn.Count && done < MendItems; k++)
                {
                    Apparel a = worn[k];
                    if (a == null || !a.def.useHitPoints || a.HitPoints >= a.MaxHitPoints) continue;
                    a.HitPoints = Mathf.Min(a.MaxHitPoints, a.HitPoints + Mathf.Max(1, Mathf.RoundToInt(a.MaxHitPoints * MendShare)));
                    done++;
                }
                if (done == 0) continue;
                Acted(f, p, kind, now, "*in and out*", Chalk);
                Told(ref gobyTold, string.Format("A charcoal goby with fine chalk pinstripes down it and a tailor's chalk cross on its side found the torn places in {0}'s clothes and darned them, in and out, in and out, with a thread of weed it had in its mouth, quick and neat as a tailor's needle. You can hardly see where.", p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the cornetfish: a tune for a diver nearby
        static void Tune(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(TuneThought);
            Pawn p = t != null ? Near(f, divers, kind, now) : null;
            if (p == null || p.needs == null || p.needs.mood == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.mood.thoughts.memories.TryGainMemory(t);
            Acted(f, p, kind, now, "*ta-ra*", Brass);
            Told(ref cornetTold, string.Format("A long cornetfish in bandsman's red, braided gold, with brass buttons all down it, swam up onto the drowned bandstand ahead of {0}, turned round, and played them a tune through its long snout, flared at the end like a cornet's bell: a march, a little flat, and all the sheet music on the stands lifted in the water as if the band were turning the page.", p.LabelShort), p);
        }

        // ---- the catfish: somebody a long way off on the line
        static void Line(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now);
            if (p == null || p.skills == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.skills.Learn(SkillDefOf.Social, LineXp, true);
            Acted(f, p, kind, now, "*putting you through*", Lamp);
            Told(ref catfishTold, string.Format("A black catfish, glossy as Bakelite, whose long whiskers are coiled cream telephone cords with brass jacks on the ends, plugged one of them into the drowned exchange's board beside {0}, and a lamp lit over the jack, and {0} picked up the headset. There was somebody on the line, a long way off, who wanted to talk, and they talked for a long while. {0} cannot say afterwards who it was.", p.LabelShort), p);
        }
    }
}
