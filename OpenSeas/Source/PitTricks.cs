// TRICKS OF THE DEEP (round 590). Every 250 ticks on a cesspit layer, from PitHunt:
//  - SOME TOOTH HERMITS ARE NOT. The first time a diver comes beside a given tooth hermit, one in ten is not a hermit
//    at all but a viperfish hiding in the tooth, and it comes out at them.
//  - THE CLOCKWORK SNAIL'S COUNTDOWN. A clockwork snail ticks; half a day after one is first on a layer it stops, and
//    every bell on the field of bells rings at once, and something comes to see what the bells were for: the rare
//    visitor of another stratum, out of sight somewhere on the layer.
//  - THE MOSAIC FLOOR (round 593). By day on the drowned hall, a diver who keeps near the mosaic fish (within 6 cells)
//    long enough (about an hour and a half, all told) sees the old pictures they have cleaned, and is inspired: once each
//    (until the game is loaded again), if an inspiration is to be had.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitTricks
    {
        public const string Hermit = "Fish_Pit_ToothHermit", Inside = "Fish_Pit_Viperfish", Clock = "Fish_Pit_ClockworkSnail";
        public const float NotChance = 0.1f;
        public const int Countdown = 30000;

        static readonly HashSet<int> tried = new HashSet<int>();         // tooth hermits a diver has been beside
        static readonly Dictionary<int, int> ticking = new Dictionary<int, int>();   // clockwork snails: first seen tick (or -1, stopped)
        static readonly Dictionary<int, int> looked = new Dictionary<int, int>();    // divers: how long they have looked at the mosaics (250-tick steps; -1 inspired)
        public const string Mosaic = "Fish_Pit_MosaicFish";
        public const int LookSteps = 24;

        public static void Tick(Map map)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            int now = Find.TickManager.TicksGame;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || !f.Spawned || f.Fish == null) continue;
                if (f.Fish.defName == Hermit && !f.Downed && f.Faction == null) NotAHermit(f, ours);
                else if (f.Fish.defName == Clock) Count(f, now);
            }
            if (!PitBiomes.NightNow()) Mosaics(map, all, ours);
        }

        static void Mosaics(Map map, IReadOnlyList<Pawn> all, IReadOnlyList<Pawn> ours)
        {
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn d = ours[j];
                bool near = false;
                for (int i = 0; i < all.Count && !near; i++)
                {
                    FishPawn f = all[i] as FishPawn;
                    if (f != null && !f.Dead && f.Spawned && f.Fish != null && f.Fish.defName == Mosaic && f.Position.InHorDistOf(d.Position, 6f)) near = true;
                }
                if (!near) continue;
                int n;
                looked.TryGetValue(d.thingIDNumber, out n);
                if (n < 0) continue;
                n++;
                if (n < LookSteps) { looked[d.thingIDNumber] = n; continue; }
                looked[d.thingIDNumber] = -1;
                if (d.mindState == null || d.mindState.inspirationHandler == null) continue;
                InspirationDef insp = d.mindState.inspirationHandler.GetRandomAvailableInspirationDef();
                if (insp != null) d.mindState.inspirationHandler.TryStartInspiration(insp, d.LabelShort + " has been looking at the old pictures in the drowned hall's floor, where the mosaic fish have cleaned it.");
            }
        }

        static void NotAHermit(FishPawn f, IReadOnlyList<Pawn> ours)
        {
            if (tried.Contains(f.thingIDNumber)) return;
            Pawn by = null;
            for (int j = 0; j < ours.Count; j++) if (!ours[j].Dead && ours[j].Position.AdjacentTo8WayOrInside(f.Position)) { by = ours[j]; break; }
            if (by == null) return;
            tried.Add(f.thingIDNumber);
            if (!Rand.Chance(NotChance)) return;
            Pawn v = Make(Inside);
            if (v == null) return;
            IntVec3 at = f.Position;
            Map map = f.Map;
            f.Destroy(DestroyMode.Vanish);
            GenSpawn.Spawn(v, at, map, Rot4.Random);
            v.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, transitionSilently: true);
            Messages.Message("That was no tooth hermit: a viperfish was hiding in the tooth, and it has come out at " + by.LabelShort + ".", new LookTargets(v), MessageTypeDefOf.ThreatSmall, false);
        }

        static void Count(FishPawn f, int now)
        {
            int since;
            if (!ticking.TryGetValue(f.thingIDNumber, out since)) { ticking[f.thingIDNumber] = now; return; }
            if (since < 0 || now - since < Countdown) return;
            ticking[f.thingIDNumber] = -1;
            Map map = f.Map;
            // another stratum's rare visitor comes to see
            List<PitBiome> st = PitBiomes.Strata();
            var others = new List<string>();
            for (int i = 0; i < st.Count; i++)
            {
                string r = PitBiomes.RareOf(st[i]);
                if (r != null && r != Clock) others.Add(r);
            }
            Pawn visitor = others.Count == 0 ? null : Make(others.RandomElement());
            IntVec3 at = IntVec3.Invalid;
            if (visitor != null)
            {
                CesspitLife life = map.GetComponent<CesspitLife>();
                if (life != null && life.SpotFor(out at)) GenSpawn.Spawn(visitor, at, map, Rot4.Random);
                else visitor = null;
            }
            Messages.Message("The clockwork snail has stopped ticking, and every bell on the field rang at once." + (visitor != null ? " Something has come to see what the bells were for." : ""),
                new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
        }

        static Pawn Make(string defName)
        {
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            FishInfo info = fish == null ? null : FishKinds.OfFish(fish);
            if (info == null || info.kind == null) return null;
            Pawn p = PawnGenerator.GeneratePawn(info.kind, null);
            if (p == null) return null;
            int grade = FishGrade.RollGrade();
            FishGrade.Give(p, grade, FishGrade.RollLook(grade));
            return p;
        }
    }
}
