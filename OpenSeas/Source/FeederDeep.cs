// The Feeder under the sea (Ocean Floor's sea floor, Ocean Overhaul's seabed, a level made by a dive). There is no
// surface there: nothing rises, breaches or splashes, and all of it is seen, whole, on the floor with you.
//
//  - Its water: every cell that is not rock or wall, not a doorway, and not shut in a room (a room that touches the
//    map's edge, counts as outdoors, or is a cavern of 600 cells or more is open water; anything smaller with walls
//    round it is a room). Only its head point keeps to that water: the arms of the hammer, the fins and the body lie
//    over whatever is beside its path, and are drawn over it. Where its way is shut and it makes no headway toward
//    where it is going, it heaves itself straight over the rock (as at the surface it goes over the shore), silt
//    pouring off it, and swims on as soon as the way is open again. Its hitbox parts are never put down in a solid
//    cell: a part that would be is moved to the nearest open cell within three tiles, or taken off the map that tick.
//  - Feeding: it comes in low along the floor from the edge of the map, lays one arm of its hammer over the body,
//    brings it down on it, and strips it there over ten to twenty-five seconds in a cloud of blood and silt. Bodies
//    of any size are left as bones; small ones go whole. Then it noses on to the next body (three at most) or leaves.
//    A body draws it only if it lies in its water, has room round it for the hammer (45 open cells within 7 tiles),
//    still has flesh on it, and can be come at from the map's edge along a mostly open straight run.
//  - The fight: the ram from below is a low rush along the floor at a mark that holds still for the last stretch;
//    the seabed hammer is driven into the nearest rock or wall and brings stone down round the blow (on open floor
//    the blow goes out through the water instead), and raises a silt-out; a thrash charge that ploughs into rock
//    brings stone down too; whoever is thrown against rock is crushed against it; the scarred one's leap is the low
//    rush. Shut indoors you are not its prey, but shoot it from shelter and it turns on the shelter's outer wall.
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public partial class FeederSea
    {
        const float ArmB = 0.58f;                       // where along the hammer (0 .. 1 of the half span) the pinned body lies
        const int BigRoom = 600;

        // ---- saved
        public int deepSide = 1;                        // which arm of the hammer comes down on the body
        public Vector3 deepDir;                         // the way it comes at the body
        public int stripFor;                            // ticks this body takes to strip

        // ---- not saved
        int underKnown;                                 // 0 not asked yet, 1 under the sea, 2 not
        byte[] swim;                                    // 0 not looked at, 1 its water, 2 not
        int swimTick = -99999;
        float stuckGap;
        ThingDef deepChunk;
        bool deepChunkLooked;
        int crashTold = -99999;
        static HediffDef silted;
        static bool siltedLooked;

        public bool Under
        {
            get
            {
                if (underKnown == 0) underKnown = Deep.Is(map) ? 1 : 2;
                return underKnown == 1;
            }
        }

        // How much of it is there to see: all of it, but that it goes into the silt as it dies, and (should it ever
        // run out of time on its way off the map) fades into the dark rather than vanishing.
        public float DeepShown
        {
            get
            {
                if (mode == Mode.Dying) return 1f - FeederArt.S(560f, 750f, modeTick);
                if (mode == Mode.Leave) return 1f - FeederArt.S(11700f, 11990f, modeTick);
                if (mode == Mode.Cross) return 1f - FeederArt.S(14700f, 14990f, modeTick);
                if (mode == Mode.Escape) return 1f - FeederArt.S(8700f, 8990f, modeTick);
                return 1f;
            }
        }

        void ExposeDeep()
        {
            Scribe_Values.Look(ref deepSide, "deepSide", 1);
            Scribe_Values.Look(ref deepDir, "deepDir");
            Scribe_Values.Look(ref stripFor, "stripFor", 0);
        }

        // ------------------------------------------------------------------ its water
        // Looked up once per cell and kept for 250 ticks (walls go up and come down).
        public bool Swim(IntVec3 c)
        {
            if (!c.InBounds(map)) return false;
            int now = Find.TickManager.TicksGame;
            int n = map.cellIndices.NumGridCells;
            if (swim == null || swim.Length != n) { swim = new byte[n]; swimTick = now; }
            else if (now - swimTick > 250 || now < swimTick) { Array.Clear(swim, 0, n); swimTick = now; }
            int i = map.cellIndices.CellToIndex(c);
            byte v = swim[i];
            if (v == 0) { v = SwimNow(c) ? (byte)1 : (byte)2; swim[i] = v; }
            return v == 1;
        }

        bool SwimNow(IntVec3 c)
        {
            try
            {
                if (Deep.Solid(c, map)) return false;
                if (c.GetEdifice(map) is Building_Door) return false;
                Room r = c.GetRoom(map);
                if (r == null) return true;
                if (r.IsDoorway) return false;
                return r.TouchesMapEdge || r.CellCount >= BigRoom || r.PsychologicallyOutdoors;
            }
            catch (Exception) { return true; }
        }

        bool SwimNear(IntVec3 c, float r)
        {
            if (Swim(c)) return true;
            foreach (IntVec3 x in GenRadial.RadialCellsAround(c, r, true))
                if (x.InBounds(map) && Swim(x)) return true;
            return false;
        }

        int SwimCellsNear(IntVec3 c, float r)
        {
            int n = 0;
            foreach (IntVec3 x in GenRadial.RadialCellsAround(c, r, true))
                if (x.InBounds(map) && Swim(x)) n++;
            return n;
        }

        // A straight run from here to the map's edge, some way round, of which no more than a quarter is shut.
        bool OpenRun(IntVec3 c)
        {
            Vector2 from = new Vector2(c.x + 0.5f, c.z + 0.5f);
            for (int k = 0; k < 16; k++)
            {
                float a = k * Mathf.PI / 8f;
                Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                float len = EdgeDistance(from, d);
                int n = 0, shut = 0;
                for (float t = 3f; t < len; t += 3f)
                {
                    n++;
                    Vector2 p = from + d * t;
                    if (!Swim(new IntVec3(Mathf.FloorToInt(p.x), 0, Mathf.FloorToInt(p.y)))) shut++;
                }
                if (shut * 4 <= n) return true;
            }
            return false;
        }

        // A body it will come for down here: flesh still on it, lying in its water with room round it for the hammer,
        // and a way in from the edge. (A body shut in a room, in a doorway or walled into a cave does not draw it.)
        bool LiesOpen(Corpse c)
        {
            if (c.GetRotStage() == RotStage.Dessicated) return false;
            IntVec3 p = c.Position;
            if (!Swim(p)) return false;
            if (SwimCellsNear(p, 7f) < 45) return false;
            return OpenRun(p);
        }

        // ------------------------------------------------------------------ arriving
        // Rarer than at the surface, and only where someone of the colony is, or has built: the hunt at 1.6 times
        // its mean time, bodies drawing it six times in ten, a passing every ten days or so. Never while it is on
        // another map, and not while the sea above is quiet after it fled.
        void RollDeep(int tick, float set)
        {
            if (!Deep.Peopled(map)) return;
            LeviathanSea whale = LeviathanSea.For(map);
            if (whale != null && whale.active) return;
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                if (maps[i] == map) continue;
                FeederSea o = For(maps[i]);
                if (o != null && o.active) return;
            }
            FeederSea above = For(Diving.Above(map));
            if (above != null && tick < above.quietUntil) return;
            bool scar = Scarred;
            float huntDays = HuntMtbDays * 1.6f / (1f + 0.15f * Mathf.Min(feeds, 10)) / set * (scar ? 0.3f : 1f);
            if (Rand.MTBEventOccurs(huntDays, 60000f, RollEvery)) { BeginHunt(null); return; }
            Corpse c;
            float perDay = CorpseRate(out c) * 0.6f;
            if (scar) perDay *= 3f;
            if (c != null && Rand.Chance(1f - Mathf.Exp(-perDay * set * RollEvery / 60000f))) { BeginFeed(c); return; }
            if (Rand.MTBEventOccurs(PatrolMtbDays * 1.7f / set / (scar ? 2.5f : 1f), 60000f, RollEvery)) BeginPatrol(null);
        }

        // Whether it is, right now, on some level under the sea (another map than this one).
        bool DeepElsewhere()
        {
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                if (maps[i] == map) continue;
                FeederSea o = For(maps[i]);
                if (o != null && o.active && o.Under) return true;
            }
            return false;
        }

        // A place out in its water to pass through.
        bool DeepThrough(out Vector2 at)
        {
            at = Vector2.zero;
            IntVec3 c;
            if (!CellFinder.TryFindRandomCellNear(Bands.SeaCenterCell(map), map, (int)Bands.SeaSize(map) / 2,
                x => Swim(x) && SwimCellsNear(x, 5f) >= 50, out c)) return false;
            at = new Vector2(c.x + 0.5f, c.z + 0.5f);
            return true;
        }

        // ------------------------------------------------------------------ keeping to its water
        // (WaterWay's rules, with its water down here in place of the sea.) Off the map counts as open: it comes
        // and goes there.
        bool DeepOpen(float x, float z)
        {
            IntVec3 c = new IntVec3(Mathf.FloorToInt(x), 0, Mathf.FloorToInt(z));
            if (!c.InBounds(map)) return true;
            return Swim(c);
        }

        bool DeepClear(float a, float probe, float half)
        {
            float cx = Mathf.Cos(a), sz = Mathf.Sin(a);
            for (float t = 1f; t <= probe; t += 1.5f)
            {
                float x = head.x + cx * t, z = head.z + sz * t;
                if (!DeepOpen(x, z)) return false;
                if (half > 0f && t >= 3f)
                {
                    if (!DeepOpen(x - sz * half, z + cx * half)) return false;
                    if (!DeepOpen(x + sz * half, z - cx * half)) return false;
                }
            }
            return true;
        }

        static readonly float[] DeepOffs = { 20f, -20f, 40f, -40f, 65f, -65f, 90f, -90f, 120f, -120f, 150f, -150f };

        void DeepTurn(float want, float maxDeg)
        {
            float d = Mathf.DeltaAngle(heading * Mathf.Rad2Deg, want * Mathf.Rad2Deg);
            heading += Mathf.Clamp(d, -maxDeg, maxDeg) * Mathf.Deg2Rad;
        }

        // Once a tick before the head moves: turns it off the rock ahead; false when it must hold still this tick.
        bool DeepGuard(float half, float turnDeg)
        {
            if (!DeepOpen(head.x, head.z))
            {
                // In the rock (carried there by a charge, or heaving itself over): make for the nearest open water.
                float bestA = heading, bestT = float.MaxValue;
                for (int k = 0; k < 16; k++)
                {
                    float a = heading + k * Mathf.PI / 8f;
                    float cx = Mathf.Cos(a), sz = Mathf.Sin(a);
                    for (float t = 1f; t < 40f; t += 1f)
                        if (DeepOpen(head.x + cx * t, head.z + sz * t)) { if (t < bestT) { bestT = t; bestA = a; } break; }
                }
                DeepTurn(bestA, turnDeg * 2f);
                return true;
            }
            float look = Mathf.Max(9f, speed * 80f);
            if (DeepClear(heading, look, half)) return true;
            bool found = false;
            float want = heading + Mathf.PI;     // nothing open: come about
            for (int pass = 0; pass < 2 && !found; pass++)
            {
                float h = pass == 0 ? half : 0f;
                for (int i = 0; i < DeepOffs.Length; i++)
                {
                    float a = heading + DeepOffs[i] * Mathf.Deg2Rad;
                    if (DeepClear(a, look + 3f, h)) { want = a; found = true; break; }
                }
            }
            DeepTurn(want, turnDeg);
            return DeepClear(heading, 3.5f, 0f);
        }

        // Where it is making for, in the modes where it is making for somewhere.
        bool Objective(out Vector3 at)
        {
            at = head;
            switch (mode)
            {
                case Mode.Approach: at = feedAt; return true;
                case Mode.Close: at = DeepAim(deepSide); return true;
                case Mode.Leave:
                case Mode.Cross:
                case Mode.Escape: at = goal; return true;
                case Mode.Seek: at = seekAt; return true;
                case Mode.Hunting:
                {
                    Pawn pp = prey as Pawn;
                    bool chasing = prey != null && prey.Spawned && prey.Map == map && (pp == null || !pp.Dead);
                    at = chasing ? prey.DrawPos : goal;
                    return true;
                }
            }
            return false;       // (circling in a fight: nowhere in particular, so it is judged by whether it moves at all)
        }

        // Getting unstuck down here. Every five seconds, while it ought to be travelling: if it has come no nearer
        // to where it is going (or, with nowhere in particular to go, has hardly moved), its way is shut, and for a
        // while it goes straight there over the rock, until it is in open water again with the way clear. Three
        // times running on the way to a body, and it gives the body up. (Not saved: a load starts afresh.)
        bool UnstickDeep()
        {
            try
            {
                if (!(Swimming() || mode == Mode.Escape)) { freeLeft = 0; stuckNext = 0; return false; }
                int now = Find.TickManager.TicksGame;
                Vector3 obj;
                bool has = Objective(out obj);
                if (freeLeft > 0)
                {
                    freeLeft--;
                    Vector3 to = (has ? obj : freeTo) - head;
                    float d = Flat(to);
                    if (d < 2f) { freeLeft = 0; return false; }
                    float a = Mathf.Atan2(to.z, to.x);
                    if (freeLeft < 380 && DeepOpen(head.x, head.z) && DeepClear(a, Mathf.Min(d, 14f), 2f)) { freeLeft = 0; return false; }
                    Steer(a, 8f);
                    return true;
                }
                float gap = has ? Flat(obj - head) : 0f;
                if (stuckNext == 0 || now < stuckNext - StuckEvery * 2) { stuckNext = now + StuckEvery; stuckFrom = head; stuckGap = gap; stuckStrikes = 0; return false; }
                if (now < stuckNext) return false;
                stuckNext = now + StuckEvery;
                bool stuck = has ? (gap > 6f && gap > stuckGap - 3f) : Flat(head - stuckFrom) < 3f;
                stuckFrom = head; stuckGap = gap;
                if (!stuck) { stuckStrikes = 0; return false; }
                stuckStrikes++;
                if (stuckStrikes >= 3 && (mode == Mode.Approach || mode == Mode.Close)) { LoseMeal(); stuckStrikes = 0; has = Objective(out obj); }
                if (has) freeTo = obj;
                else
                {
                    Vector3 near;
                    if (!DeepOpenNear(out near)) return false;
                    freeTo = near;
                }
                freeLeft = 420;
                return true;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Feeder getting unstuck under the sea: " + e, 0x0A51A5F3); return false; }
        }

        // The nearest point with its water all round it for six tiles (or, failing that, any of its water), out to 60.
        bool DeepOpenNear(out Vector3 at)
        {
            at = head;
            Vector3 loose = Vector3.zero;
            bool haveLoose = false;
            for (float r = 4f; r <= 60f; r += 3f)
            {
                for (int k = 0; k < 24; k++)
                {
                    float a = heading + Mathf.PI + k * Mathf.PI / 12f;
                    Vector3 p = head + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r;
                    if (!DeepOpen(p.x, p.z)) continue;
                    bool open = true;
                    for (int j = 0; j < 8 && open; j++)
                    {
                        float b = j * Mathf.PI / 4f;
                        if (!DeepOpen(p.x + Mathf.Cos(b) * 6f, p.z + Mathf.Sin(b) * 6f)) open = false;
                    }
                    if (open) { at = p; return true; }
                    if (!haveLoose) { haveLoose = true; loose = p; }
                }
            }
            if (haveLoose) { at = loose; return true; }
            return false;
        }

        // A hitbox part is never put down in rock or in a wall: the nearest cell within three tiles that is neither,
        // or (false) it is off the map this tick.
        bool DeepStand(ref IntVec3 c)
        {
            if (CanStand(c)) return true;
            for (int i = 1; i < 29; i++)
            {
                IntVec3 n = c + GenRadial.RadialPattern[i];
                if (n.InBounds(map) && CanStand(n)) { c = n; return true; }
            }
            return false;
        }

        // (Nor in a doorway: a part standing in one would hold the door open.)
        bool CanStand(IntVec3 c)
        {
            return !Deep.Solid(c, map) && !(c.GetEdifice(map) is Building_Door);
        }

        // ------------------------------------------------------------------ behaviour
        // The modes that are not what they are at the surface. True: this tick's behaviour is done here.
        bool StepDeep(int tick, ref float surfRate)
        {
            float speedUp = Frenzied ? 1.35f : 1f;
            switch (mode)
            {
                // ---------------- feeding
                case Mode.Approach:
                {
                    // In along the floor from the edge, low.
                    if (!CorpseOk() || (modeTick % 60 == 0 && !Edible(corpse))) { LoseMeal(); return true; }
                    feedAt = corpse.DrawPos;
                    surfaceTarget = -0.85f;
                    Steer(Avoid(Mathf.Atan2(feedAt.z - head.z, feedAt.x - head.x), 18f), 0.8f);
                    speed = Mathf.MoveTowards(speed, 0.07f, 0.002f);
                    if (Flat(head - feedAt) < 26f) BeginClose();
                    else if (modeTick > 9000) LoseMeal();
                    return true;
                }
                case Mode.Close:
                {
                    // It slows and comes up beside the body, so that one arm of the hammer lies over it.
                    if (!CorpseOk() || (modeTick % 60 == 0 && !Edible(corpse))) { LoseMeal(); return true; }
                    feedAt = corpse.DrawPos;
                    surfaceTarget = -0.25f;
                    if (deepDir.sqrMagnitude < 0.25f) deepDir = HeadDir;
                    Vector3 lat = new Vector3(-deepDir.z, 0f, deepDir.x);
                    Vector3 rel = head - DeepAim(deepSide);
                    float along = rel.x * deepDir.x + rel.z * deepDir.z, cross = rel.x * lat.x + rel.z * lat.z;
                    Vector3 to = deepDir * 6f - lat * cross;
                    Steer(Mathf.Atan2(to.z, to.x), 1.4f);
                    speed = Mathf.MoveTowards(speed, along > -6f ? 0.025f : 0.05f, 0.002f);
                    float armGap = Flat(HammerPoint(deepSide * ArmB) - feedAt);
                    if (armGap < 2f || (along >= -0.3f && armGap < 5f) || (modeTick > 1500 && armGap < 7f))
                    {
                        mode = Mode.DeepPin; modeTick = 0;
                        Play("OS_Feeder_Groan", 0.7f);
                    }
                    else if (modeTick > 1500) LoseMeal();                    // it cannot get its hammer over it
                    else if (along >= -0.3f)
                    {
                        // gone by it: it comes round at it again from where it is
                        Vector3 again = feedAt - head; again.y = 0f;
                        if (again.sqrMagnitude > 0.01f) deepDir = again.normalized;
                    }
                    return true;
                }
                case Mode.DeepPin:
                {
                    // The hammer lifts a little off the floor, and comes down on the body.
                    if (CorpseOk()) feedAt = corpse.DrawPos;
                    speed = Mathf.MoveTowards(speed, 0.003f, 0.004f);
                    jawTarget = 0.3f;
                    if (modeTick < 46) rearTarget = 0.3f;
                    if (modeTick == 46)
                    {
                        rear = 0f; rearTarget = 0f;
                        Play("OS_Feeder_Hammer", 0.8f);
                        Shake(4f);
                        Deep.Silt(feedAt, map, 4f, 4);
                        Deep.Bubbles(feedAt, map, 4f, 10);
                        FeedCrush(feedAt);
                    }
                    if (modeTick >= 75)
                    {
                        if (!CorpseOk()) { jawTarget = 0f; LoseMeal(); return true; }
                        float size = corpse.InnerPawn != null ? corpse.InnerPawn.BodySize : 1f;
                        stripFor = Mathf.Clamp(Mathf.RoundToInt(300f + 260f * Mathf.Sqrt(Mathf.Max(0.05f, size))), 420, 1500);
                        mode = Mode.DeepStrip; modeTick = 0;
                        Play("OS_Feeder_Bite", 0.8f);
                        Gore(feedAt, 1.2f + Mathf.Sqrt(size));
                    }
                    return true;
                }
                case Mode.DeepStrip:
                {
                    // It holds the body down and worries the flesh off it, in a cloud of blood and silt.
                    if (!CorpseOk() || Flat(corpse.DrawPos - feedAt) > 2.5f) { jawTarget = 0f; swing = 0f; LoseMeal(); return true; }    // taken out from under it
                    speed = Mathf.MoveTowards(speed, 0.002f, 0.004f);
                    int whole = Mathf.Max(420, stripFor);
                    float k = Mathf.Clamp01(modeTick / (float)whole);
                    jawTarget = 0.2f + 0.3f * Mathf.Abs(Mathf.Sin(modeTick * 0.11f));
                    swing = deepSide * 0.07f * Mathf.Sin(modeTick * 0.09f);
                    if (modeTick % 9 == 0) Deep.Blood(feedAt, map, 1.5f + 3f * k, 1);
                    if (modeTick % 16 == 0) Deep.Silt(feedAt + new Vector3(Rand.Range(-2f, 2f), 0f, Rand.Range(-2f, 2f)), map, 2.2f, 1);
                    if (modeTick % 6 == 0) Deep.Bubbles(Mouth(), map, 3f, 2);
                    if (modeTick % 110 == 20) { Play("OS_Feeder_Chew", 0.8f); Shake(0.8f); }
                    if (modeTick >= whole) StripDone();
                    return true;
                }
                // ---------------- the low rush (the ram, where there is no below to come from)
                case Mode.RamDive:
                {
                    // Its hammer goes down to the floor and it turns on its prey; the mark follows them while it
                    // gathers itself, then holds where it is, and it comes straight along the floor at it.
                    const int Gather = 75;
                    jawTarget = 0f; surfaceTarget = 0.38f;
                    if (modeTick <= Gather)
                    {
                        if (ValidTarget(target)) ramAt = Vector3.Lerp(ramAt, target.DrawPos, 0.1f);
                        Steer(Mathf.Atan2(ramAt.z - head.z, ramAt.x - head.x), 3.5f * speedUp);
                        speed = Mathf.MoveTowards(speed, 0.02f, 0.006f);
                        if (modeTick == Gather) { Play("OS_Feeder_Thrash", 0.7f); Shake(3f); }
                    }
                    else
                    {
                        Steer(Mathf.Atan2(ramAt.z - head.z, ramAt.x - head.x), 2.2f * speedUp);
                        speed = Mathf.MoveTowards(speed, 0.3f * speedUp, 0.02f);
                        if (modeTick % 3 == 0) Deep.Silt(BodyPoint(Rand.Range(1f, 16f)), map, 3f, 1);
                    }
                    if (modeTick % 10 == 0) { Deep.Silt(ramAt, map, 3f, 1); Deep.Bubbles(ramAt, map, 4f, 3); }
                    if ((modeTick > Gather && Flat(Mouth() - ramAt) < 3.5f) || modeTick > Gather + 240) { mode = Mode.RamErupt; modeTick = 0; }
                    return true;
                }
                case Mode.RamErupt:
                {
                    speed = Mathf.MoveTowards(speed, 0.03f, 0.02f);
                    if (modeTick == 1)
                    {
                        if (Flat(Mouth() - ramAt) > 6f) ramAt = Mouth();        // it never got there: the blow lands where it is
                        jawTarget = 0.6f;
                        Play("OS_Feeder_Impact"); Play("OS_Feeder_Hammer", 0.8f);
                        Shake(10f);
                        if (scarredRun)
                        {
                            SplashAt(ramAt, 8f, 36);
                            hitOnce.Clear();
                            Burst(ramAt, 9f, 60f, 300f, 700f, 8, 220, false);
                        }
                        else RamImpact();
                        HammerSpray(8, 5f);
                        Deep.Silt(ramAt, map, 7f, 6);
                        Vector3 ahead = Mouth() + HeadDir * 2.5f;
                        if (SolidNear(ahead, 3.5f))
                        {
                            Play("OS_Feeder_Collapse", 0.6f);
                            RockDown(ahead - HeadDir * 3f, 5f, 2 + Mathf.RoundToInt(2f * Rage), 45);
                        }
                    }
                    if (modeTick == 60) jawTarget = 0f;
                    if (modeTick >= 110) StartCircling(tick, false);
                    return true;
                }
                // ---------------- the hammer (the rest of it is as at the surface)
                case Mode.HammerBlows:
                {
                    // It never got to the place (its way there was shut): the blows land where its hammer is, on
                    // the rock in front of it if there is any.
                    if (modeTick == 1 && Flat(Mouth() - hammerAt) > 12f)
                    {
                        Vector3 m = Mouth() + HeadDir * 3f;
                        IntVec3 rock;
                        hammerAt = FindRock(m.ToIntVec3(), 6f, out rock) ? rock.ToVector3Shifted() : m;
                        hammerAt.y = 0f;
                    }
                    return false;
                }
            }
            return false;
        }

        // Small things that go on all the while it is down here: silt lifting off the floor under it as it moves,
        // blood from the torn arm as it flees, silt pouring off it where it heaves itself over rock.
        void DeepTick(int tick)
        {
            if (Find.CurrentMap != map) return;
            if (speed > 0.03f && tick % 14 == 0)
            {
                Vector3 p = BodyPoint(Rand.Range(2f, 40f));
                Deep.Silt(p, map, 2.5f, 1);
                if (speed > 0.15f) Deep.Bubbles(p, map, 3f, 3);
            }
            if (mode == Mode.Escape && tick % 18 == 0) Deep.Blood(HammerPoint(StumpB), map, 2.5f, 2);
            if (freeLeft > 0 && tick % 10 == 0 && !DeepOpen(head.x, head.z))
            {
                Deep.Silt(head, map, 5f, 2);
                if (tick % 60 == 0) Shake(1.2f);
            }
        }

        // A point on its body s tiles back from the hammer, somewhere across its width.
        Vector3 BodyPoint(float s)
        {
            Vector3 p, t;
            Spine(s, out p, out t);
            Vector3 side = new Vector3(-t.z, 0f, t.x);
            return p + side * (HeadSwing(s) + Rand.Range(-0.48f, 0.48f) * FeederArt.WidthAt(s));
        }

        bool SolidNear(Vector3 at, float r)
        {
            IntVec3 c = at.ToIntVec3();
            foreach (IntVec3 x in GenRadial.RadialCellsAround(c, r, true))
                if (x.InBounds(map) && Deep.Solid(x, map)) return true;
            return false;
        }

        // ------------------------------------------------------------------ feeding on the floor
        // Where its head must be, coming the way it is coming, for that arm of the hammer to lie over the body.
        Vector3 DeepAim(int side)
        {
            float b = side * ArmB;
            Vector3 sd = new Vector3(-deepDir.z, 0f, deepDir.x);
            return feedAt - sd * (b * FeederArt.HammerSpan * 0.5f) + deepDir * FeederArt.HammerBack(b);
        }

        void BeginClose()
        {
            Vector3 to = feedAt - head; to.y = 0f;
            deepDir = to.sqrMagnitude > 0.01f ? to.normalized : HeadDir;
            deepSide = 1;                       // the scarred one has only that arm left
            if (!Scarred)
            {
                deepSide = Rand.Bool ? 1 : -1;
                // the side with open floor for its head to come up along
                bool a = Swim(DeepAim(1).ToIntVec3()), b = Swim(DeepAim(-1).ToIntVec3());
                if (a != b) deepSide = a ? 1 : -1;
            }
            mode = Mode.Close; modeTick = 0;
        }

        // The arm comes down. Anyone of yours right there is caught under its edge (a warning, not a fight); anything
        // else alive there that it eats goes with the body.
        void FeedCrush(Vector3 at)
        {
            bool crushed = false;
            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (!p.Spawned || p.Dead || Feeder.IsPart(p) || LeviathanSea.IsPart(p)) continue;
                if (Flat(p.DrawPos - at) > 4f + TargetRadius(p)) continue;
                if (IsPlayers(p))
                {
                    if (p.Flying) continue;
                    Vector3 o = p.DrawPos - at;
                    IntVec3 step = Mover.StepFor(new Vector2(o.x, o.z).sqrMagnitude < 0.01f ? new Vector2(1f, 0f) : new Vector2(o.x, o.z));
                    if (Mover.IsVehicle(p))
                    {
                        p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(60f, 100f), 0.5f, -1f, null));
                        if (p.Spawned) Mover.TryShove(p, step, 4, true);
                    }
                    else
                    {
                        p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(9f, 14f), 0.4f, -1f, null));
                        if (p.Spawned && !p.Dead) p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(9f, 14f), 0.4f, -1f, null));
                        if (p.Spawned && !p.Dead)
                        {
                            if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(150, null, false, true, false);
                            Mover.TryShove(p, step, Rand.RangeInclusive(4, 5), true);
                        }
                    }
                    if (!crushed) { crushed = true; Messages.Message(p.LabelShortCap + " was caught under the edge of the Feeder's hammer as it came down on the body.", new LookTargets(p), MessageTypeDefOf.ThreatSmall, true); }
                }
                else if (Edible(p)) Eat(p);
            }
        }

        // The flesh is off it. Every other body lying within two tiles went with it.
        void StripDone()
        {
            string what = null;
            if (CorpseOk())
            {
                what = corpse.InnerPawn != null ? corpse.InnerPawn.LabelShort : corpse.LabelShort;
                var all = new List<Corpse>();
                foreach (IntVec3 x in CellRect.CenteredOn(corpse.Position, 2).ClipInsideMap(map))
                {
                    List<Thing> here = x.GetThingList(map);
                    for (int i = 0; i < here.Count; i++)
                    {
                        Corpse o = here[i] as Corpse;
                        if (o == null || o == corpse || o.InnerPawn == null || o.InnerPawn.RaceProps == null || !o.InnerPawn.RaceProps.IsFlesh) continue;
                        if (o.GetRotStage() != RotStage.Dessicated) all.Add(o);
                    }
                }
                all.Add(corpse);
                int bones = 0;
                foreach (Corpse o in all)
                {
                    if (Strip(o)) bones++;
                    feeds++;
                }
                if (all.Count > 1) what = what + " and " + (all.Count - 1) + " more beside it";
                what = bones > 0 ? "stripped the body of " + what + " to the bone" : "eaten the body of " + what;
                meals++;
            }
            corpse = null;
            swing = 0f;
            Deep.Silt(feedAt, map, 5f, 4);
            if (what != null) Messages.Message("The Feeder has " + what + ".", new LookTargets(feedAt.ToIntVec3(), map), MessageTypeDefOf.NeutralEvent, false);
            if (Scarred && kind == Kind.Feed) { mode = Mode.Mourn; modeTick = 0; }      // it weeps over what it has become
            else AfterBite();
        }

        // One body: bones are left of anything of any size; small things, and things that leave none, go whole.
        bool Strip(Corpse o)
        {
            if (o == null || o.Destroyed) return false;
            float size = o.InnerPawn != null ? o.InnerPawn.BodySize : 1f;
            Deep.Blood(o.DrawPos, map, 1.5f + Mathf.Sqrt(size), 3);
            CompRottable rot = o.GetComp<CompRottable>();
            if (rot == null || size < 0.45f || rot.PropsRot == null || rot.PropsRot.rotDestroys)
            {
                o.Destroy(DestroyMode.Vanish);
                return false;
            }
            rot.RotImmediately(RotStage.Dessicated);
            if (o.GetRotStage() != RotStage.Dessicated) { o.Destroy(DestroyMode.Vanish); return false; }
            return true;
        }

        // ------------------------------------------------------------------ rock, silt
        // Rock shaken loose over a place: stones that come down one after another, each with its shadow growing where
        // it will land (the boulder heave's stones, and its warning).
        void RockDown(Vector3 at, float radius, int n, int delay)
        {
            int tick = Find.TickManager.TicksGame;
            int made = 0;
            for (int i = 0; i < n * 4 && made < n; i++)
            {
                Vector2 o = Rand.InsideUnitCircle * radius;
                Vector3 p = at + new Vector3(o.x, 0f, o.y);
                IntVec3 cell = p.ToIntVec3();
                if (!cell.InBounds(map) || Deep.Solid(cell, map)) continue;
                int fire = tick + delay + made * 8 + Rand.RangeInclusive(0, 5);
                // (from.y = 1 tells the drawer this one falls straight down from overhead; it was not thrown)
                stones.Add(new FeederStone { at = p, from = new Vector3(p.x, 1f, p.z + 9f), launched = true, launchTick = fire - 36, fireTick = fire });
                made++;
            }
        }

        // A silt-out: the floor's silt thrown up into the water. Everyone in it wades blind for a few seconds (slowed;
        // and, if the def is there, their sight is cut too).
        void SiltOut(Vector3 at, float radius)
        {
            Deep.Silt(at, map, radius, Mathf.Clamp(Mathf.RoundToInt(radius * 1.2f), 4, 16));
            Deep.Silt(at, map, radius * 0.5f, 3);
            if (!siltedLooked) { siltedLooked = true; silted = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Silted"); }
            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (!p.Spawned || p.Dead || Feeder.IsPart(p) || LeviathanSea.IsPart(p) || Mover.IsVehicle(p) || p.Flying) continue;
                float d = Flat(p.DrawPos - at);
                if (d > radius) continue;
                if (p.stances != null && p.stances.stagger != null) p.stances.stagger.StaggerFor(Mathf.RoundToInt(Mathf.Lerp(420f, 150f, d / radius)), 0.35f);
                if (silted != null && p.health != null && p.RaceProps != null && p.RaceProps.IsFlesh) HealthUtility.AdjustSeverity(p, silted, 1f);
            }
        }

        // Thrown against rock: crushed against it.
        void CrushAgainst(Pawn pw, IntVec3 step)
        {
            if (pw == null || !pw.Spawned || pw.Dead || step == IntVec3.Zero || Mover.IsVehicle(pw)) return;
            if (!Deep.Solid(pw.Position + step, map)) return;
            pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(7f, 12f) * Might, 0.3f, -1f, headPawn));
            if (pw.Spawned) Deep.Silt(pw.DrawPos, map, 1.5f, 1);
        }

        // A thrash charge that ends in rock: it ploughs in, stone comes down behind its hammer, silt everywhere.
        void ThrashCrash()
        {
            if (!Beached()) return;
            Vector3 at = Mouth();
            Play("OS_Feeder_Impact"); Play("OS_Feeder_Collapse", 0.6f);
            Shake(7f);
            SiltOut(at, 7f);
            RockDown(at - thrashDir * 2.5f, 6f, 3 + Mathf.RoundToInt(3f * Rage), 40);
            int now = Find.TickManager.TicksGame;
            if (now - crashTold > 2500)
            {
                crashTold = now;
                Messages.Message("The Feeder ploughs into what stood in its way. Stone is coming down.", new LookTargets(HeadCell(), map), MessageTypeDefOf.ThreatSmall, false);
            }
        }

        // ---- the hammer, down here
        // The rock or wall nearest `near` (within r) that has its water beside it.
        bool FindRock(IntVec3 near, float r, out IntVec3 rock)
        {
            rock = IntVec3.Invalid;
            foreach (IntVec3 x in GenRadial.RadialCellsAround(near, r, true))
            {
                if (!x.InBounds(map) || !Deep.Solid(x, map)) continue;
                for (int k = 0; k < 4; k++)
                {
                    IntVec3 n = x + GenAdj.CardinalDirections[k];
                    if (n.InBounds(map) && Swim(n)) { rock = x; return true; }
                }
            }
            return false;
        }

        // Where it drives its hammer in: the nearest rock or wall to its prey; with none near, the open floor a little
        // its own side of them.
        Vector3 DeepHammerSpot(Vector3 tp)
        {
            IntVec3 rock;
            if (FindRock(tp.ToIntVec3(), 16f, out rock)) return rock.ToVector3Shifted();
            Vector3 back = head - tp; back.y = 0f;
            Vector3 at = back.sqrMagnitude > 1f ? tp + back.normalized * 4f : tp;
            at.y = 0f;
            return at;
        }

        // The third blow has landed. Into rock: what is built against it takes the blow, and stone comes down all
        // round it. Into open floor: the blow goes out through the water, and throws everyone back. Either way the
        // silt goes up.
        void DeepHammerFall()
        {
            IntVec3 c = hammerAt.ToIntVec3();
            if (!c.InBounds(map)) return;
            float R = HammerRadius, m = Might;
            bool rock = Deep.Solid(c, map);
            Play("OS_Feeder_Collapse"); Play("OS_Feeder_Impact", 0.8f);
            Shake(9f);
            SplashAt(hammerAt, R, 44);
            if (rock)
            {
                foreach (Thing th in new List<Thing>(GenRadial.RadialDistinctThingsAround(c, map, 3.4f, true)))
                {
                    Building b = th as Building;
                    if (b == null || b.Destroyed || !b.def.useHitPoints || (b.def.building != null && b.def.building.isNaturalRock)) continue;
                    b.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(350f, 650f) * m, 1f, -1f, headPawn));
                }
                RockDown(hammerAt, R, 9 + Mathf.RoundToInt(6f * Rage), 18);
                Messages.Message("The rock gives way under the Feeder's hammer. Stone is coming down all round the blow.", new LookTargets(c, map), MessageTypeDefOf.ThreatBig, false);
            }
            else
            {
                foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
                {
                    if (!p.Spawned || p.Dead || p.Flying || Feeder.IsPart(p) || LeviathanSea.IsPart(p)) continue;
                    Vector3 o = p.DrawPos - hammerAt;
                    if (Flat(o) > R + TargetRadius(p)) continue;
                    IntVec3 step = Mover.StepFor(new Vector2(o.x, o.z).sqrMagnitude < 0.01f ? new Vector2(1f, 0f) : new Vector2(o.x, o.z));
                    if (Mover.IsVehicle(p))
                    {
                        p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(60f, 90f) * m, 0.5f, -1f, headPawn));
                        if (p.Spawned) Mover.TryShove(p, step, 3, true);
                        continue;
                    }
                    p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(12f, 18f) * m, 0.3f, -1f, headPawn));
                    if (p.Spawned && !p.Dead)
                    {
                        if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(140, headPawn, false, true, false);
                        Mover.TryShove(p, step, Rand.RangeInclusive(3, 5), true);
                        CrushAgainst(p, step);
                    }
                }
                Messages.Message("The sea floor jumps under the Feeder's hammer.", new LookTargets(c, map), MessageTypeDefOf.ThreatBig, false);
            }
            SiltOut(hammerAt, R * 1.6f);
        }

        // The stone of this level, for what its stones leave behind: the first plain rock standing on it; failing
        // that, granite. (A level under the sea has no world tile to ask.)
        ThingDef ChunkDeep()
        {
            if (deepChunkLooked) return deepChunk;
            deepChunkLooked = true;
            try
            {
                Building[] eds = map.edificeGrid.InnerArray;
                for (int i = 0; i < eds.Length && deepChunk == null; i += 5)
                {
                    Building ed = eds[i];
                    if (ed == null || ed.def.building == null || !ed.def.building.isNaturalRock || ed.def.building.isResourceRock) continue;
                    ThingDef drop = ed.def.building.mineableThing;
                    if (drop != null && drop.defName.StartsWith("Chunk")) deepChunk = drop;
                }
            }
            catch (Exception) { }
            if (deepChunk == null) deepChunk = DefDatabase<ThingDef>.GetNamedSilentFail("ChunkGranite");
            return deepChunk;
        }

        // Shot from shelter: the outer wall (or door) of it nearest whoever shot, that its water touches.
        Thing ShelterOf(Thing by)
        {
            IntVec3 c = by.Position;
            foreach (IntVec3 x in GenRadial.RadialCellsAround(c, 14f, true))
            {
                if (!x.InBounds(map)) continue;
                Building ed = x.GetEdifice(map);
                if (ed == null || ed.Faction != Faction.OfPlayer || !ed.def.useHitPoints) continue;
                if (ValidTarget(ed)) return ed;
            }
            return null;
        }

        // ------------------------------------------------------------------ what drifts in the water
        // In place of the splashes along its body: bubbles, and silt off the floor.
        void DeepStir(float alongLen, int count, float size)
        {
            if (Find.CurrentMap != map) return;
            int n = Mathf.Max(1, count / 2);
            for (int i = 0; i < n; i++)
            {
                Vector3 at = Rand.Chance(0.35f) ? HammerPoint(Rand.Range(-0.95f, 0.95f)) : BodyPoint(Rand.Range(1f, Mathf.Max(1.5f, alongLen)));
                Deep.Bubbles(at, map, size * 0.5f, 2);
                if (Rand.Chance(0.3f)) Deep.Silt(at, map, size * 0.6f, 1);
            }
        }

        void DeepBurst(Vector3 c, float radius, int count)
        {
            Deep.Bubbles(c, map, radius, Mathf.Clamp(count / 2, 2, 14));
            Deep.Silt(c, map, radius, Mathf.Clamp(count / 8, 1, 4));
        }

        void DeepSpray(int perEnd, float size)
        {
            for (int k = -1; k <= 1; k += 2)
            {
                Vector3 tip = HammerPoint(0.95f * k);
                Deep.Bubbles(tip, map, 2.2f, perEnd);
                Deep.Silt(tip, map, size * 0.5f, 1);
            }
        }
    }
}
