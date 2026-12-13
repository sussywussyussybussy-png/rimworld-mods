// THE STRATUM'S NEW LIFE, V (sea-life variety round, 13 Dec). Four more places of the ninth layer get a fourth
// creature, each with a use of its own to a diver (see PitStratumLife.cs, II, III and IV for the first sixteen).
// Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE SPICE DRAGONET (the drowned kitchen, by day): a mandarin dragonet, a little fish patterned in swirls of orange
//    and blue like the paper of a spice tin, that picks along the cream tiles under the stoves through the scraps of
//    whatever is always cooking. A diver within four cells who watches what it picks out and what it leaves learns a
//    little of seasoning (Cooking +150 experience), "*a pinch of this*". Once every twenty seconds or so; not twice to
//    the same diver within forty. The first time, a message.
//  - THE VIGIL PINECONE (the drowned hall, at night): a pinecone fish, armoured in heavy yellow plates edged in black,
//    with a little light at each corner of its jaw, that hangs before the statues of the divers in the dark as if
//    keeping a vigil for them. A diver within four cells who stops with it takes heart from it (OS_PitThought_KeptVigil,
//    mood +4 for half a day), "*it keeps the vigil*". Once a day to each diver. The first time, a message.
//  - THE SEMAPHORE CUTTLE (the drowned railway station, by day): a cuttlefish that holds two arms up like the arms of a
//    signal, and sends bands of black and white rolling down its back, the "passing cloud" a cuttle hunts with. When
//    a wild creature comes within five cells of a diver and within six of it, it puts on the cloud and the creature
//    stops dead, held by it for three seconds, "*the signal is at danger*". Never a leviathan, nor another of these
//    four. Once every twenty seconds or so. The first time, a message.
//  - THE LENGTHS MACKEREL (the drowned lido, at night): a shoal of mackerel, green-blue backs barred in black like the
//    lane ropes, swimming lengths of the empty pools in the dark, turn after turn at the tiles. A diver within four
//    cells falls in beside them and keeps their pace (OS_PitLengths, moving +8% for an hour), "*one length, two*".
//    Once every twenty seconds or so; not twice to the same diver within forty. The first time, a message.
//
// ErrorOnce 81241160 (81241161 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeV
    {
        public const string Dragonet = "Fish_Pit_SpiceDragonet", Pinecone = "Fish_Pit_VigilPinecone", Cuttle = "Fish_Pit_SemaphoreCuttle", Mackerel = "Fish_Pit_LengthsMackerel";
        public const string VigilDef = "OS_PitThought_KeptVigil", LengthsDef = "OS_PitLengths";
        public const float SpiceReach = 4f, SpiceXp = 150f, VigilReach = 4f, SignalReach = 6f, SignalNear = 5f, LengthsReach = 4f;
        public const int SpiceRest = 1200, VigilRest = 900, SignalRest = 1200, SignalHold = 180, LengthsRest = 1200, PerDiver = 2400, VigilEvery = 60000;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool spiceTold, vigilTold, signalTold, lengthsTold;
        static Map last;

        static readonly Color Saffron = new Color(1f, 0.72f, 0.35f), Candle = new Color(1f, 0.92f, 0.6f), Signal = new Color(0.95f, 0.4f, 0.35f), Lane = new Color(0.55f, 0.85f, 0.95f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); spiceTold = vigilTold = signalTold = lengthsTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                string d = f.Fish.defName;
                if (!Mine(d)) continue;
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
                    if (d == Dragonet) Spice(f, divers, now);
                    else if (d == Pinecone) Vigil(f, divers, now);
                    else if (d == Cuttle) Signal_(f, all, divers, now);
                    else Lengths(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, V (" + d + "): " + e, 81241160); }
            }
        }

        static bool Mine(string d) { return d == Dragonet || d == Pinecone || d == Cuttle || d == Mackerel; }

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

        // ---- the spice dragonet: a diver who watches learns a little of seasoning
        static void Spice(FishPawn g, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || p.skills == null || !p.Position.InHorDistOf(g.Position, SpiceReach) || Recently(p, 1, now, PerDiver)) continue;
                SkillRecord cook = p.skills.GetSkill(SkillDefOf.Cooking);
                if (cook == null || cook.TotallyDisabled) continue;
                cook.Learn(SpiceXp, false);
                Served(p, 1, now);
                rest[g.thingIDNumber] = now + SpiceRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*a pinch of this*", Saffron, 3f);
                if (!spiceTold)
                {
                    spiceTold = true;
                    Messages.Message("Under the stoves of the drowned kitchen a little dragonet, patterned in orange and blue like the paper of a spice tin, is picking through the scraps of whatever is always cooking, and " + p.LabelShort + " watched what it took and what it left, and learned something of seasoning.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[g.thingIDNumber] = now + 250;
        }

        // ---- the vigil pinecone: a diver who stops with it takes heart
        static void Vigil(FishPawn v, List<Pawn> divers, int now)
        {
            ThoughtDef kept = DefDatabase<ThoughtDef>.GetNamedSilentFail(VigilDef);
            if (kept == null) return;
            bool any = false;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || p.needs == null || p.needs.mood == null || !p.Position.InHorDistOf(v.Position, VigilReach) || Recently(p, 2, now, VigilEvery)) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(kept);
                Served(p, 2, now);
                any = true;
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*it keeps the vigil*", Candle, 3f);
                if (!vigilTold)
                {
                    vigilTold = true;
                    Messages.Message("Before the statues of the divers in the drowned hall a pinecone fish hangs in the dark, yellow armour edged in black, a little light at each corner of its jaw, as if keeping a vigil for them. " + p.LabelShort + " stopped with it a while, and came away the better for it.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            rest[v.thingIDNumber] = now + (any ? VigilRest : 250);
        }

        // ---- the semaphore cuttle: a creature closing on a diver is held still by the passing cloud
        static void Signal_(FishPawn c, IReadOnlyList<Pawn> all, List<Pawn> divers, int now)
        {
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn w = all[i] as FishPawn;
                if (w == null || w == c || w.Dead || w.Downed || !w.Spawned || w.Fish == null || w.Faction != null) continue;
                if (Mine(w.Fish.defName) || PitLeviathan.Is(w.Fish.defName)) continue;
                if (w.stances == null || w.stances.stunner == null || w.stances.stunner.Stunned) continue;
                if (!w.Position.InHorDistOf(c.Position, SignalReach)) continue;
                Pawn near = null;
                for (int k = 0; k < divers.Count && near == null; k++)
                    if (Diver(divers[k]) && divers[k].Position.InHorDistOf(w.Position, SignalNear)) near = divers[k];
                if (near == null) continue;
                w.stances.stunner.StunFor(SignalHold, c, false, false);
                rest[c.thingIDNumber] = now + SignalRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(c.DrawPos, c.Map, "*the signal is at danger*", Signal, 3f);
                if (!signalTold)
                {
                    signalTold = true;
                    Messages.Message("On a platform of the drowned station a cuttlefish put up two arms like the arms of a signal and sent bands of black and white rolling down its back, and the " + w.LabelShort + " that was closing on " + near.LabelShort + " stopped dead, held by it.",
                        new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[c.thingIDNumber] = now + 250;
        }

        // ---- the lengths mackerel: a diver falls in beside the shoal and keeps its pace
        static void Lengths(FishPawn m, List<Pawn> divers, int now)
        {
            HediffDef pace = DefDatabase<HediffDef>.GetNamedSilentFail(LengthsDef);
            if (pace == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(m.Position, LengthsReach) || Recently(p, 4, now, PerDiver)) continue;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(pace);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(pace);
                Served(p, 4, now);
                rest[m.thingIDNumber] = now + LengthsRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*one length, two*", Lane, 3f);
                if (!lengthsTold)
                {
                    lengthsTold = true;
                    Messages.Message("In the empty pools of the drowned lido a shoal of mackerel is swimming lengths in the dark, backs barred like the lane ropes, turning at the tiles, and " + p.LabelShort + " fell in beside them and kept their pace.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[m.thingIDNumber] = now + 250;
        }
    }
}
