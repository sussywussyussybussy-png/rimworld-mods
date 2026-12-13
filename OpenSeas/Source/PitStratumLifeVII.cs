// THE STRATUM'S NEW LIFE, VII (sea-life variety round, 13 Dec). Four more places of the ninth layer get a fourth
// creature, each with a use of its own to a diver (see PitStratumLife.cs, II to VI, for the first twenty-four). Every
// 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE DOCTOR FISH (the drowned bathhouse, by day): a little grey garra, the fish of the old spas that nibbles the dead
//    skin off a bather's feet, come up with the hot water into the pools. A diver within four cells is nibbled over
//    (comfort +0.2, recreation +0.04), and up to two scratches on them are cleaned (healed by 3 each), "*nibble,
//    nibble*". Once a quarter of a day to each diver. The first time, a message.
//  - THE CELLAR OLM (the drowned brewery, at night): a blind white salamander of the cellars, pink-gilled, that has felt
//    its way over every cask on the stillages and knows which ones are still sound. One within five cells of a diver now
//    and then leads them to a sound one, and the diver draws off a little (two beer, at their feet), "*a cask, sound*".
//    Once half a day to each diver; the olm rests an hour after. The first time, a message.
//  - THE COURTING SEAHORSE (the drowned ballroom, at night): a pair of seahorses, tails twined, that dance the morning
//    greeting of seahorses round and round under the chandeliers, changing colour together. A diver within five cells
//    stops to watch (recreation +0.08, OS_PitThought_SeahorseDance, +3 for half a day), "*they dance*". Once half a day
//    to each diver. The first time, a message.
//  - THE NEON GOBY (the drowned launderette, by day): a little black cleaner goby with an electric blue stripe nose to
//    tail, that sets up a cleaning station on top of a machine and picks over anything that comes to it. A diver within
//    four cells is picked over, and up to two pieces of their worn clothing that are worn get a little of their wear
//    back (8% of their hit points each, never past whole), "*pick, pick*". Once a quarter of a day to each diver. The
//    first time, a message.
//
// ErrorOnce 81241173 (81241174 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeVII
    {
        public const string Doctor = "Fish_Pit_DoctorFish", Olm = "Fish_Pit_CellarOlm", Seahorse = "Fish_Pit_CourtingSeahorse", Goby = "Fish_Pit_NeonGoby";
        public const string DanceThought = "OS_PitThought_SeahorseDance";
        public const float DoctorReach = 4f, DoctorComfort = 0.2f, DoctorJoy = 0.04f, ScratchHeal = 3f, OlmReach = 5f, DanceReach = 5f, DanceJoy = 0.08f, GobyReach = 4f, Mend = 0.08f;
        public const int ScratchMost = 2, BeerCount = 2, MendMost = 2;
        public const int PerQuarter = 15000, PerHalf = 30000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool doctorTold, olmTold, danceTold, gobyTold;
        static Map last;

        static readonly Color Nibble = new Color(0.8f, 0.85f, 0.8f), Cask = new Color(0.95f, 0.8f, 0.5f), Dance = new Color(1f, 0.6f, 0.8f), Neon = new Color(0.4f, 0.8f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); doctorTold = olmTold = danceTold = gobyTold = false; last = map; }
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
                    if (d == Doctor) Nibbled(f, divers, now);
                    else if (d == Olm) Sound(f, divers, now);
                    else if (d == Seahorse) Dancing(f, divers, now);
                    else Picked(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, VII (" + d + "): " + e, 81241173); }
            }
        }

        static bool Mine(string d) { return d == Doctor || d == Olm || d == Seahorse || d == Goby; }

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

        static void Joy(Pawn p, float amount)
        {
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + amount);
        }

        // ---- the doctor fish: nibbled over in the hot pool, and the scratches cleaned
        static void Nibbled(FishPawn s, List<Pawn> divers, int now)
        {
            HediffDef scratch = DefDatabase<HediffDef>.GetNamedSilentFail("Scratch");
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(s.Position, DoctorReach) || Recently(p, 1, now, PerQuarter)) continue;
                if (p.needs != null && p.needs.comfort != null) p.needs.comfort.CurLevel = Mathf.Min(1f, p.needs.comfort.CurLevel + DoctorComfort);
                Joy(p, DoctorJoy);
                int cleaned = 0;
                if (scratch != null)
                {
                    List<Hediff> hs = p.health.hediffSet.hediffs;
                    for (int k = hs.Count - 1; k >= 0 && cleaned < ScratchMost; k--)
                    {
                        Hediff_Injury inj = hs[k] as Hediff_Injury;
                        if (inj == null || inj.def != scratch || inj.IsPermanent()) continue;
                        inj.Heal(ScratchHeal); cleaned++;
                    }
                }
                Served(p, 1, now);
                rest[s.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*nibble, nibble*", Nibble, 3f);
                if (!doctorTold)
                {
                    doctorTold = true;
                    Messages.Message("In a steaming pool of the drowned bathhouse a little grey fish came to " + p.LabelShort + " and then a dozen more, and they nibbled, all over, the way the fish of the old spas did to bathers' feet. It tickled terribly, and then it didn't" + (cleaned > 0 ? ", and the scratches on " + p.LabelShort + " were picked clean." : "."),
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[s.thingIDNumber] = now + Idle;
        }

        // ---- the cellar olm: it knows the sound casks
        static void Sound(FishPawn o, List<Pawn> divers, int now)
        {
            ThingDef beer = DefDatabase<ThingDef>.GetNamedSilentFail("Beer");
            if (beer == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(o.Position, OlmReach) || Recently(p, 2, now, PerHalf)) continue;
                if (!Rand.Chance(0.25f)) break;
                Thing t = ThingMaker.MakeThing(beer);
                t.stackCount = Mathf.Min(BeerCount, beer.stackLimit);
                GenPlace.TryPlaceThing(t, p.Position, p.Map, ThingPlaceMode.Near);
                Served(p, 2, now);
                rest[o.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(o.DrawPos, o.Map, "*a cask, sound*", Cask, 3f);
                if (!olmTold)
                {
                    olmTold = true;
                    Messages.Message("A blind white salamander in the drowned brewery's cellar, pink gills waving, went along the stillages feeling every cask with its snout, and stopped at one, and stayed there, until " + p.LabelShort + " came and knocked the tap in. It was sound. It had been laid down for somebody's wedding.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[o.thingIDNumber] = now + Idle;
        }

        // ---- the courting seahorses: a dance under the chandeliers
        static void Dancing(FishPawn h, List<Pawn> divers, int now)
        {
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(DanceThought);
            bool any = false;
            Pawn first = null;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(h.Position, DanceReach) || Recently(p, 3, now, PerHalf)) continue;
                Joy(p, DanceJoy);
                if (th != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(th);
                Served(p, 3, now);
                any = true;
                if (first == null) first = p;
            }
            if (!any) { rest[h.thingIDNumber] = now + Idle; return; }
            rest[h.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
            MoteMaker.ThrowText(h.DrawPos, h.Map, "*they dance*", Dance, 3f);
            if (!danceTold)
            {
                danceTold = true;
                Messages.Message("Under the chandeliers of the drowned ballroom two seahorses, tails twined, went round and round each other in the slow water, turning the same colour together, pale gold and then rose, the way seahorses greet each other every morning of their lives. " + first.LabelShort + " stopped and watched them to the end.",
                    new LookTargets(first), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---- the neon goby: a cleaning station on top of a machine
        static void Picked(FishPawn g, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || p.apparel == null || !p.Position.InHorDistOf(g.Position, GobyReach) || Recently(p, 4, now, PerQuarter)) continue;
                List<Apparel> worn = p.apparel.WornApparel;
                var tatty = new List<Apparel>();
                for (int k = 0; k < worn.Count; k++)
                    if (worn[k].def.useHitPoints && worn[k].HitPoints < worn[k].MaxHitPoints) tatty.Add(worn[k]);
                if (tatty.Count == 0) continue;
                tatty.Sort(delegate(Apparel x, Apparel y) { return ((float)x.HitPoints / x.MaxHitPoints).CompareTo((float)y.HitPoints / y.MaxHitPoints); });
                int mended = 0;
                for (int k = 0; k < tatty.Count && mended < MendMost; k++)
                {
                    Apparel a = tatty[k];
                    a.HitPoints = Mathf.Min(a.MaxHitPoints, a.HitPoints + Mathf.Max(1, Mathf.RoundToInt(a.MaxHitPoints * Mend)));
                    mended++;
                }
                Served(p, 4, now);
                rest[g.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*pick, pick*", Neon, 3f);
                if (!gobyTold)
                {
                    gobyTold = true;
                    Messages.Message("On top of a washing machine in the drowned launderette a little black fish with a blue stripe nose to tail has set up shop, and when " + p.LabelShort + " came by it came and picked " + p.Possessive() + " clothes over, every loose thread and bit of grit, and " + (mended == 1 ? "that worn piece of them is" : "the worst of them are") + " the better for it.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[g.thingIDNumber] = now + Idle;
        }
    }
}
