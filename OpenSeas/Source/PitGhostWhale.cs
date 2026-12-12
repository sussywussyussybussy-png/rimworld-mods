// WHAT THE GHOST WHALE LOST (round 1598). The ghost whale, the whale fall's rare visitor, "circles the whale fall now
// and then, as if looking for something it lost", but it only wandered like the rest. Each 250 ticks from PitHunt:
//  - It circles: a wild ghost whale on a layer with the whale's ribs (OS_PitFeature_Rib) swims slowly round them, a
//    ring Ring or so cells out from their middle, the same way round each time.
//  - It hears: when the mourning whale sings (PitWhaleSong.Sing calls Heard), a ghost whale on the layer stops circling
//    and goes to it. Within Close cells of it, it has found what it lost: both sing ("ooooooo"), the song plays, and
//    every awake colonist within Reach gets "saw the whales together" (OS_PitThought_GhostWhaleFound, +5, three days).
//    The ghost whale keeps beside the mourning whale for an hour (Fade), then fades out over the bones and is gone.
// So a colony that wants the ghost whale's meat has to take it before the mourning whale sings. Not saved (a visit's
// worth). ErrorOnce 81237761. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitGhostWhale
    {
        public const string Ghost = "Fish_Pit_GhostWhale", Thought = "OS_PitThought_GhostWhaleFound";
        public const float Ring = 12f, Close = 4f, Reach = 30f, Step = 35f;
        public const int Fade = 2500;
        static readonly Dictionary<int, Pawn> seeking = new Dictionary<int, Pawn>();   // ghost whale -> the mourning whale it heard
        static readonly Dictionary<int, Pawn> with = new Dictionary<int, Pawn>();      // ghost whale -> the mourning whale it found
        static readonly Dictionary<int, int> since = new Dictionary<int, int>();       // ghost whale -> the tick it found it

        static bool Free(Pawn f)
        {
            return f != null && f.Spawned && !f.Dead && !f.Downed && f.Faction == null && !f.InMentalState && f.CurJobDef != JobDefOf.Flee;
        }

        static bool IsGhost(Pawn p)
        {
            FishPawn f = p as FishPawn;
            return f != null && f.Fish != null && f.Fish.defName == Ghost;
        }

        // the mourning whale has sung (PitWhaleSong.Sing)
        public static void Heard(Pawn whale)
        {
            if (whale == null || !whale.Spawned) return;
            Map map = whale.Map;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn g = all[i];
                if (!IsGhost(g) || !Free(g) || seeking.ContainsKey(g.thingIDNumber) || with.ContainsKey(g.thingIDNumber)) continue;
                seeking[g.thingIDNumber] = whale;
                MoteMaker.ThrowText(g.DrawPos, map, "it turns to the song", new Color(0.8f, 0.88f, 0.95f), 3f);
            }
        }

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            List<Pawn> ghosts = null;
            for (int i = 0; i < all.Count; i++)
                if (IsGhost(all[i])) { if (ghosts == null) ghosts = new List<Pawn>(); ghosts.Add(all[i]); }
            if (ghosts == null) return;
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < ghosts.Count; i++)
            {
                Pawn g = ghosts[i];
                int id = g.thingIDNumber;
                if (!Free(g)) { seeking.Remove(id); continue; }
                Pawn whale;
                if (with.TryGetValue(id, out whale))
                {
                    int at;
                    if (since.TryGetValue(id, out at) && now - at >= Fade) { Gone(g); continue; }
                    if (Alive(whale, map) && !g.Position.InHorDistOf(whale.Position, Close)) Go(g, whale.Position, LocomotionUrgency.Walk);
                    continue;
                }
                if (seeking.TryGetValue(id, out whale))
                {
                    if (!Alive(whale, map)) { seeking.Remove(id); continue; }
                    if (g.Position.InHorDistOf(whale.Position, Close)) Found(g, whale, now);
                    else Go(g, whale.Position, LocomotionUrgency.Jog);
                    continue;
                }
                Circle(g, map);
            }
        }

        static bool Alive(Pawn whale, Map map)
        {
            return whale != null && whale.Spawned && !whale.Dead && whale.Map == map;
        }

        static void Go(Pawn g, IntVec3 near, LocomotionUrgency pace)
        {
            if (g.CurJobDef == JobDefOf.Goto && g.CurJob != null && g.CurJob.targetA.Cell.InHorDistOf(near, 3f)) return;
            IntVec3 to;
            Map map = g.Map;
            if (!CellFinder.TryFindRandomCellNear(near, map, 2, delegate(IntVec3 c) { return c.Standable(map) && c.GetFirstPawn(map) == null; }, out to)) return;
            if (!g.CanReach(to, PathEndMode.OnCell, Danger.Deadly)) return;
            Job j = JobMaker.MakeJob(JobDefOf.Goto, to);
            j.locomotionUrgency = pace;
            g.jobs.StartJob(j, JobCondition.InterruptForced);
        }

        // slowly round the ribs, the same way round each time
        static void Circle(Pawn g, Map map)
        {
            if (g.CurJobDef == JobDefOf.Goto) return;
            ThingDef rib = DefDatabase<ThingDef>.GetNamedSilentFail(PitWhaleFallTurn.Rib);
            if (rib == null) return;
            List<Thing> ribs = map.listerThings.ThingsOfDef(rib);
            if (ribs.Count == 0) return;
            Vector3 mid = Vector3.zero;
            for (int i = 0; i < ribs.Count; i++) mid += ribs[i].Position.ToVector3Shifted();
            mid /= ribs.Count;
            Vector3 off = g.Position.ToVector3Shifted() - mid;
            float angle = Mathf.Atan2(off.z, off.x) + Step * Mathf.Deg2Rad;
            IntVec3 aim = new IntVec3(Mathf.RoundToInt(mid.x + Mathf.Cos(angle) * Ring), 0, Mathf.RoundToInt(mid.z + Mathf.Sin(angle) * Ring));
            aim = aim.ClampInsideMap(map);
            IntVec3 to;
            if (!CellFinder.TryFindRandomCellNear(aim, map, 3, delegate(IntVec3 c) { return c.Standable(map) && c.GetFirstPawn(map) == null; }, out to)) return;
            if (!g.CanReach(to, PathEndMode.OnCell, Danger.Deadly)) return;
            Job j = JobMaker.MakeJob(JobDefOf.Goto, to);
            j.locomotionUrgency = LocomotionUrgency.Walk;
            g.jobs.StartJob(j, JobCondition.InterruptOptional);
        }

        static void Found(Pawn g, Pawn whale, int now)
        {
            Map map = g.Map;
            seeking.Remove(g.thingIDNumber);
            with[g.thingIDNumber] = whale;
            since[g.thingIDNumber] = now;
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(PitWhaleSong.Sound);
            if (s != null) try { s.PlayOneShot(new TargetInfo(whale.Position, map)); } catch { }
            MoteMaker.ThrowText(whale.DrawPos, map, "ooooooo", new Color(0.7f, 0.8f, 0.95f), 4f);
            MoteMaker.ThrowText(g.DrawPos, map, "ooooooo", new Color(0.92f, 0.95f, 1f), 4f);
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            bool any = false;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || !p.Awake() || !p.Position.InHorDistOf(whale.Position, Reach)) continue;
                PitThoughts.Give(p, Thought);
                any = true;
            }
            if (any)
                Messages.Message("The ghost whale has heard the mourning whale's song and come to it. They swim side by side over the bones, "
                    + "the one you can see through and the one you cannot, and sing together. Whatever it lost, it has found it.",
                    new LookTargets(g), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Gone(Pawn g)
        {
            Map map = g.Map;
            IntVec3 at = g.Position;
            int id = g.thingIDNumber;
            with.Remove(id); since.Remove(id); seeking.Remove(id);
            bool seen = false;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++) if (ours[i].Position.InHorDistOf(at, Reach)) { seen = true; break; }
            FleckMaker.ThrowDustPuffThick(at.ToVector3Shifted(), map, 2.5f, new Color(0.85f, 0.9f, 1f, 0.5f));
            g.Destroy(DestroyMode.Vanish);
            if (seen)
                Messages.Message("The ghost whale has faded out over the ribs, the way breath goes off a window. The mourning whale stays where it is.",
                    new TargetInfo(at, map), MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
