// THE STRATUM'S NEW LIFE, XXXVII (sea-life variety round, 14 Dec). One creature more by night for four places that had
// three by night (see PitStratumLife.cs, II to XXXVI, for the first hundred and forty-four), each with a use of its own
// to a diver. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE UPFALL JELLY (the upside-down sea, by night): a little white jelly with a tail of light that falls upward
//    through the dark, the wrong way, like a shooting star let go of. A diver within five cells makes a wish on it
//    (joy +UpfallJoy), "*a wish*". Once a quarter of a day to each diver. The first time, a message.
//  - THE RAZORFISH (the drowned barber's shop, by night): a long flat silver fish with a black spine, hinged at the
//    middle, that opens and shuts exactly like a cut-throat razor. A diver within five cells is given a close shave,
//    very close (OS_PitThought_CloseShave, +3, a day), "*a close shave*". Once a quarter of a day to each diver. The
//    first time, a message.
//  - THE DARNING EEL (the drowned tailor's shop, by night): a thin grey eel with an eye at the tail end like a needle's,
//    that goes in and out of things trailing a long thread. A diver within five cells has the most worn thing they have
//    on darned for them (its hit points up by DarnShare of its most, to the most), "*darned*". Only when something they
//    wear is under its most. Once a quarter of a day to each diver. The first time, a message.
//  - THE NOCTURNE CARP (the drowned bandstand, by night): a big slow dark-gold carp with barbels like a conductor's
//    moustache, that hangs over the empty bandstand at night, and the band plays a few bars of something slow. A diver
//    within five cells is rested by it (rest +NocturneRest), "*a nocturne*". Once a quarter of a day to each diver. The
//    first time, a message.
//
// ErrorOnce 81241352 (81241353 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXXVII
    {
        public const string Upfall = "Fish_Pit_UpfallJelly", Razor = "Fish_Pit_Razorfish", Darning = "Fish_Pit_DarningEel", Nocturne = "Fish_Pit_NocturneCarp";
        public const string ShaveThought = "OS_PitThought_FishCloseShave";
        public const float Reach = 5f, UpfallJoy = 0.2f, DarnShare = 0.3f, NocturneRest = 0.15f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool upfallTold, razorTold, darningTold, nocturneTold;
        static Map last;

        static readonly Color Star = new Color(0.85f, 0.9f, 1f), Steel = new Color(0.8f, 0.85f, 0.9f), Thread = new Color(0.9f, 0.8f, 0.6f), Gold = new Color(1f, 0.85f, 0.45f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); upfallTold = razorTold = darningTold = nocturneTold = false; last = map; }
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
                    if (d == Upfall) Wish(f, divers, now, 2, ref upfallTold);
                    else if (d == Razor) Shave(f, divers, now, 3, ref razorTold);
                    else if (d == Darning) Darn(f, divers, now, 4, ref darningTold);
                    else if (d == Nocturne) Lull(f, divers, now, 5, ref nocturneTold);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXVII (" + d + "): " + e, 81241352); }
            }
        }

        static bool Mine(string d) { return d == Upfall || d == Razor || d == Darning || d == Nocturne; }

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

        // ---- the upfall jelly: a wish
        static void Wish(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.needs == null || p.needs.joy == null) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + UpfallJoy);
                Acted(f, p, kind, now, "*a wish*", Star);
                Told(ref told, "In the upside-down sea, at night, where the bubbles fall and the boats float keel up on the bright floor, a little white jelly with a tail of light went past " + p.LabelShort + " falling the wrong way, up into the dark, like a shooting star somebody had let go of; and " + p.LabelShort + " made a wish on it, and will not say what. An upfall jelly.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the razorfish: a close shave
        static void Shave(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(ShaveThought);
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || th == null || p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(th);
                Acted(f, p, kind, now, "*a close shave*", Steel);
                Told(ref told, "In the drowned barber's shop, at night, while the pole outside turned and the mirrors went on for ever both ways, a long flat silver fish hinged at the middle came and opened itself exactly like a cut-throat razor, and gave " + p.LabelShort + " a shave, very close, very quick, without a nick. A razorfish. In the mirrors, far along, somebody else in a chair touched their own chin.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the darning eel: the most worn thing darned
        static void Darn(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.apparel == null) continue;
                Apparel worst = null; float wf = 1f;
                List<Apparel> worn = p.apparel.WornApparel;
                for (int k = 0; k < worn.Count; k++)
                {
                    Apparel a = worn[k];
                    if (a == null || !a.def.useHitPoints || a.MaxHitPoints <= 0 || a.HitPoints >= a.MaxHitPoints) continue;
                    float fr = (float)a.HitPoints / a.MaxHitPoints;
                    if (fr < wf) { wf = fr; worst = a; }
                }
                if (worst == null) continue;
                worst.HitPoints = Mathf.Min(worst.MaxHitPoints, worst.HitPoints + Mathf.CeilToInt(worst.MaxHitPoints * DarnShare));
                Acted(f, p, kind, now, "*darned*", Thread);
                Told(ref told, "In the drowned tailor's shop, at night, between the dummies in their half-made suits, a thin grey eel with an eye at its tail end like a needle's came trailing a long thread, and went in and out of " + p.LabelShort + "'s " + worst.LabelShort + " where it was worn, quick as a sewing machine, and pulled the thread tight, and bit it off. A darning eel. You can hardly see where.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the nocturne carp: rest
        static void Lull(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.needs == null || p.needs.rest == null) continue;
                p.needs.rest.CurLevel = Mathf.Min(p.needs.rest.MaxLevel, p.needs.rest.CurLevel + NocturneRest);
                Acted(f, p, kind, now, "*a nocturne*", Gold);
                Told(ref told, "Over the empty bandstand in the drowned park, at night, hung a big slow dark-gold carp with barbels like a bandmaster's moustache, and as " + p.LabelShort + " came by the folding chairs it moved its fins once, as if bringing a band in, and from nowhere the band played a few bars of something slow and kind; and " + p.LabelShort + " sat down on a chair for it, and was the better rested. A nocturne carp. Somebody coughed.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
