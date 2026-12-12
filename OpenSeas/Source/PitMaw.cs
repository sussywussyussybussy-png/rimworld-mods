// THE BLACK MAW CLOSES (round 1144). Once a visit to the black maw, a while after the party comes down (each 250 ticks
// from PitHunt, one in twenty once a colonist has been on the layer an hour), the teeth shift: the ground shakes, and
// three curved rows of new teeth (OS_PitFeature_Tooth, as tall as people, not passable) stand up out of the floor far
// from the hole, each closing in a little of the layer, so that it is safest near the hole. Never on a cell with a
// pawn, an item or a building on it, and never within twelve cells of the hole. Once a visit: remembered per layer
// map, not saved. ErrorOnce 81224399. Not tested in the game. C# 5.
// Round 1646, the maw's milk teeth: as the new teeth come up they push out two or three old milk teeth
// (OS_PitMawMilkTooth, a find to carry home; Pending_LightEater.xml), which lie beside the new rows. One time in two the
// tooth fairy (the maw's rare visitor) comes in from out of sight for them, unless one is there already. A tooth fairy
// on the layer flits to the nearest milk tooth lying loose (one a diver has not claimed) and takes it, leaving a coin
// for it (ten silver) where it lay; the first time on a layer a message says so. Divers can get there first. The
// remembering is per layer map and per game, not saved. ErrorOnce 81238001 (the tooth fairy).
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitMaw
    {
        public const string Place = "Maw", Tooth = "OS_PitFeature_Tooth";
        public const string MilkTooth = "OS_PitMawMilkTooth", Fairy = "Fish_Pit_ToothFairy";      // round 1646
        public const int After = 2500, Coin = 10;
        public const float Chance = 0.05f, Clear = 12f, FairyComes = 0.5f;
        static readonly HashSet<int> closed = new HashSet<int>();
        static readonly HashSet<int> toldFairy = new HashSet<int>();      // round 1646: layers where the fairy has been seen to take one
        static Game game;

        public static void Tick(Map map)
        {
            if (map == null) return;
            if (Current.Game != game) { closed.Clear(); toldFairy.Clear(); game = Current.Game; }      // round 1646: map ids start again in another game
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            try { Fairies(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the tooth fairy and the milk teeth: " + e, 81238001); }
            if (closed.Contains(map.uniqueID)) return;
            CesspitDive d = CesspitDive.Get;
            if (d == null) return;
            bool long_enough = false;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && !long_enough; i++) if (d.OnLayer(ours[i]) >= After) long_enough = true;
            if (!long_enough || !Rand.Chance(Chance)) return;
            closed.Add(map.uniqueID);
            Close(map);
        }

        static void Close(Map map)
        {
            ThingDef tooth = DefDatabase<ThingDef>.GetNamedSilentFail(Tooth);
            Thing hole = CesspitDiving.HoleOn(map);
            if (tooth == null || hole == null) return;
            IntVec3 h = hole.Position;
            int made = 0;
            IntVec3 first = IntVec3.Invalid;
            var grown = new List<IntVec3>();
            for (int row = 0; row < 3; row++)
            {
                // a row of teeth on an arc round the hole, some way out, curving in like a jaw
                float ang = Rand.Range(0f, 360f), r = Rand.Range(22f, Mathf.Max(24f, Mathf.Min(map.Size.x, map.Size.z) * 0.4f));
                int n = Rand.RangeInclusive(5, 8);
                for (int k = 0; k < n; k++)
                {
                    float a = ang + (k - n / 2f) * 6.5f;
                    IntVec3 c = (h.ToVector3Shifted() + Vector3Utility.FromAngleFlat(a) * (r - Mathf.Abs(k - n / 2f) * 0.8f)).ToIntVec3();
                    if (!Free(c, map, h)) continue;
                    GenSpawn.Spawn(tooth, c, map);
                    FleckMaker.ThrowDustPuffThick(c.ToVector3Shifted(), map, 2f, new Color(0.15f, 0.12f, 0.12f));
                    if (!first.IsValid) first = c;
                    grown.Add(c);
                    made++;
                }
            }
            if (made == 0) return;
            if (Find.CurrentMap == map) Find.CameraDriver.shaker.DoShake(1.5f);
            int milk = Shed(map, h, grown);
            bool fairy = milk > 0 && FairyCalled(map);
            Messages.Message("The black maw closes a little: the floor shakes, the teeth shift, and new ones stand up out of it far from the hole. It is safest near the hole."
                + (milk > 0 ? " The old milk teeth they pushed out lie loose beside them." : "")
                + (fairy ? " Something small and white is flitting in from the dark for them." : ""),
                new LookTargets(new TargetInfo(first, map)), MessageTypeDefOf.ThreatSmall, false);
        }

        // round 1646: two or three old milk teeth pushed out beside the new teeth
        static int Shed(Map map, IntVec3 hole, List<IntVec3> grown)
        {
            ThingDef milk = DefDatabase<ThingDef>.GetNamedSilentFail(MilkTooth);
            if (milk == null || grown.Count == 0) return 0;
            int want = Rand.RangeInclusive(2, 3), shed = 0;
            for (int tries = 0; tries < 30 && shed < want; tries++)
            {
                IntVec3 c = grown.RandomElement() + GenAdj.AdjacentCells.RandomElement();
                if (!Free(c, map, hole)) continue;
                GenSpawn.Spawn(ThingMaker.MakeThing(milk), c, map);
                shed++;
            }
            return shed;
        }

        // round 1646: one time in two the tooth fairy comes for them, unless one is on the layer already
        static bool FairyCalled(Map map)
        {
            if (FairiesOn(map).Count > 0 || !Rand.Chance(FairyComes)) return false;
            Pawn p = PitTricks.Make(Fairy);
            CesspitLife life = map.GetComponent<CesspitLife>();
            IntVec3 at;
            if (p == null || life == null || !life.SpotFor(out at)) return false;
            GenSpawn.Spawn(p, at, map, Rot4.Random);
            return true;
        }

        static List<Pawn> FairiesOn(Map map)
        {
            var found = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Spawned && f.Fish != null && f.Fish.defName == Fairy) found.Add(f);
            }
            return found;
        }

        // round 1646: each tooth fairy goes for the nearest milk tooth lying loose, and takes it for a coin
        static void Fairies(Map map)
        {
            ThingDef milk = DefDatabase<ThingDef>.GetNamedSilentFail(MilkTooth);
            if (milk == null) return;
            List<Thing> loose = map.listerThings.ThingsOfDef(milk);
            if (loose.Count == 0) return;
            List<Pawn> fairies = FairiesOn(map);
            for (int i = 0; i < fairies.Count; i++)
            {
                Pawn f = fairies[i];
                if (f.Faction != null || f.InMentalState) continue;
                Thing best = null;
                float bd = float.MaxValue;
                for (int j = 0; j < loose.Count; j++)
                {
                    Thing t = loose[j];
                    if (!t.Spawned || map.reservationManager.IsReservedByAnyoneOf(t, Faction.OfPlayer)) continue;      // a diver is on the way for it
                    float dd = t.Position.DistanceToSquared(f.Position);
                    if (dd < bd) { bd = dd; best = t; }
                }
                if (best == null) continue;
                if (f.Position.InHorDistOf(best.Position, 1.5f)) { Take(f, best, map); return; }       // the list has changed: one a tick
                Job cur = f.CurJob;
                if (cur != null && cur.def == JobDefOf.Goto && cur.targetA.Cell == best.Position) continue;
                if (!f.CanReach(best.Position, PathEndMode.OnCell, Danger.Deadly)) continue;
                Job job = JobMaker.MakeJob(JobDefOf.Goto, best.Position);
                job.locomotionUrgency = LocomotionUrgency.Jog;
                f.jobs.StartJob(job, JobCondition.InterruptForced);
            }
        }

        static void Take(Pawn f, Thing tooth, Map map)
        {
            IntVec3 at = tooth.Position;
            tooth.Destroy(DestroyMode.Vanish);
            Thing coin = ThingMaker.MakeThing(ThingDefOf.Silver);
            coin.stackCount = Coin;
            GenPlace.TryPlaceThing(coin, at, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(f.DrawPos, map, "a coin for it", new Color(0.85f, 0.88f, 0.95f), 2.5f);
            if (toldFairy.Add(map.uniqueID))
                Messages.Message("The tooth fairy has carried off one of the maw's milk teeth, and left a silver coin where it lay.",
                    new LookTargets(new TargetInfo(at, map)), MessageTypeDefOf.NeutralEvent, false);
        }

        static bool Free(IntVec3 c, Map map, IntVec3 hole)
        {
            if (!c.InBounds(map) || c.InHorDistOf(hole, Clear) || !c.Standable(map) || c.Fogged(map)) return false;
            List<Thing> here = c.GetThingList(map);
            for (int i = 0; i < here.Count; i++)
            {
                Thing t = here[i];
                if (t is Pawn || t.def.category == ThingCategory.Item || t.def.category == ThingCategory.Building) return false;
            }
            return true;
        }
    }
}
