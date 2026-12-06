// The Devil Whale under the sea (Deep.Is maps: Ocean Floor's sea floor, Ocean Overhaul's seabed, a level made by a
// dive). Nothing in this file runs on a surface map.
//
// Down there there is no surface, so nothing of it that needs one is used: it does not rise or sink, breach, leap,
// splash, raise geysers or throw waves. What it does instead:
//  - It comes in from beyond an edge of the level and crosses it along the floor, picking the way with the least rock
//    on it. It comes when the sea above is in a storm, or, much more rarely, by itself; only to a level the colony is
//    on or has built on.
//  - Rock, walls, doors and sealed rooms are shut to it. It bends its course along them as it does along a coast at
//    the surface, and a charge that meets them ends there, bringing rock and silt down on whoever stands beside the
//    place. Where they shut every way (or lie across its way in or out) it goes over the top rather than be held: it
//    is never stuck, and it never breaks anything. Its hit boxes are never put into rock, a doorway or a sealed room.
//  - Rock, walls and sealed rooms shelter: its blows, its jaws, its pull and its currents reach only what has open
//    water between it and them. Only its voice goes through, and the pressure of its roar (which a sealed room keeps
//    out). What it hurls against rock is hurt again by the rock.
//  - The tail blow hits what is beside the tail and sends a surge of silted water at its prey, where at the surface
//    it threw a wave. The whirlpool is a spinning current that drags and slows. Geysers are bursts of pressure. The
//    breach from below is a run along the floor in a cloud of silt. The Abyssal Tide and the converging swells are
//    currents. The leap is the long charge: it backs away down a line and comes back along it.
// All of it is told in advance as at the surface (the same marks, drawn as silt and pressure instead of white water).
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    // A body of water set moving along the floor: it shoves what it passes over, slows it, and throws it against rock.
    public class WhaleSurge
    {
        public Vector3 pos, dir;
        public float speed, half, left, dmg;
        public int power;
        public bool rock;                        // stopped by rock (a small one); a great one goes over it
        public bool crush;                       // strong enough to hurt what it throws against rock
        public HashSet<int> hit = new HashSet<int>();
    }

    // Water spinning round a point: it drags what is in it round and inward, and slows it.
    public class WhaleVortex
    {
        public Vector3 center;
        public float radius;
        public int ticksLeft, totalTicks;
        public bool clockwise;
    }

    public partial class LeviathanSea
    {
        bool underKnown, under;
        public bool Under { get { if (!underKnown) { under = Deep.Is(map); underKnown = true; } return under; } }

        // Looks and strikes of the moment: not saved (like the geysers and the rings of its roar).
        public readonly List<WhaleSurge> surges = new List<WhaleSurge>();
        public readonly List<WhaleVortex> vortices = new List<WhaleVortex>();
        int deepHeld, deepUpMin, deepFarTicks, deepBestTick;
        float deepBest = float.MaxValue, deepUpFrom;
        bool deepUp;                             // it is going over the rock, not round it
        Vector3 deepGoal;

        void DeepReset()
        {
            surges.Clear(); vortices.Clear();
            deepHeld = 0; deepUpMin = 0; deepFarTicks = 0; deepBestTick = 0; deepBest = float.MaxValue; deepUpFrom = 0f; deepUp = false;
            deepGoal = Vector3.zero;
        }

        // ------------------------------------------------------------------ coming
        // There is one Devil Whale: while it is out under the sea it does not also come to a sea in a storm.
        static bool DeepOut()
        {
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                LeviathanSea s = For(maps[i]);
                if (s != null && s.active && s.Under) return true;
            }
            return false;
        }

        bool OutElsewhere()
        {
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                if (maps[i] == map) continue;
                LeviathanSea s = For(maps[i]);
                if (s != null && s.active) return true;
            }
            return false;
        }

        static bool StormyOn(Map m)
        {
            try
            {
                if (m == null || m.weatherManager == null) return false;
                if (SeaWeather.SwellFactor(m) >= 1.7f) return true;
                foreach (GameCondition c in m.gameConditionManager.ActiveConditions)
                    if (c.def.defName == "DP_SeaStorm" || c.def.defName == "DP_StormSwell") return true;
            }
            catch (Exception) { }
            return false;
        }

        // Asked every 250 ticks while it is away. There is no weather under the sea: the storm that brings it is the one
        // on the sea above; with no sea above, or a calm one, it can still come, far more rarely.
        public const float DeepStormDays = 18f, DeepCalmDays = 120f;
        void DeepArrival(OceanWorld ow)
        {
            float often = OpenSeasMod.Settings.leviathan;
            if (often <= 0f || (ow != null && ow.leviathanSlain) || !Deep.Peopled(map) || OutElsewhere()) return;
            Map up = null;
            try { up = Diving.Above(map); } catch (Exception) { up = null; }
            bool storm = up != null && Sea.IsSeaMap(up) && StormyOn(up);
            if (Rand.MTBEventOccurs((storm ? DeepStormDays : DeepCalmDays) / often, 60000f, 250f)) Arrive();
        }

        // Of a handful of ways across through the same point, the one with the least rock lying on it.
        float DeepCourse(Vector2 c, float a)
        {
            float best = a;
            int bestRock = int.MaxValue;
            for (int i = 0; i < 12; i++)
            {
                float t = i == 0 ? a : Rand.Range(0f, Mathf.PI * 2f);
                Vector2 d = new Vector2(Mathf.Cos(t), Mathf.Sin(t));
                float back = EdgeDistance(c, -d), ahead = EdgeDistance(c, d);
                int rock = 0;
                for (float u = -back; u <= ahead; u += 2f) if (!DeepOpen(c.x + d.x * u, c.y + d.y * u)) rock++;
                if (rock < bestRock) { bestRock = rock; best = t; }
            }
            return best;
        }

        void DeepArrivalLetter()
        {
            if (scarredRun)
                Find.LetterStack.ReceiveLetter("The Scarred Devil Whale",
                    "The Devil Whale has returned, and this time it has come down to you. Its hide is a map of old wounds - torn fins, a clouded eye, rusted iron still buried in its flesh. It remembers.\n\n" +
                    "It has not noticed you yet.",
                    LetterDefOf.ThreatBig, new LookTargets(HeadCell(), map));
            else
                Find.LetterStack.ReceiveLetter("The Devil Whale",
                    "Something vast is moving through the dark water. The Devil Whale - a thing from the lightless deep, longer than any ship - is passing by, down here along the sea floor.\n\n" +
                    "It has not noticed you yet.",
                    LetterDefOf.ThreatSmall, new LookTargets(HeadCell(), map));
        }

        void DeepTurnLetter()
        {
            string who = target == null ? "you" : target.LabelShort;
            Find.LetterStack.ReceiveLetter(scarredRun ? "The Scarred Devil Whale turns" : "The Devil Whale turns",
                scarredRun
                ? "The Scarred Devil Whale has turned on " + who + ". It swings its whole length round in the dark water with a roar that goes through rock and hull alike. This time, it will not leave."
                : "The Devil Whale has turned on " + who + ". It swings its whole length round in the dark water and roars: you feel it before you hear it.",
                LetterDefOf.ThreatBig, new LookTargets(HeadCell(), map));
        }

        string DeepDeathText()
        {
            return "The Scarred Devil Whale rolls over in the dark water, roars one last time, and settles onto the floor of the sea it came from. It will not return.\n\n" +
                "Something glows in the silt where it fell: the heart of the sea.";
        }

        // ------------------------------------------------------------------ its body among rock and rooms
        // Ocean Floor's levels drown and crush whatever does not breathe water, by the game's vacuum rules: an animal
        // is spared when its race has full vacuum resistance. The whale's races are given it here, before its pawns are
        // made (Defs\Leviathan.xml should say the same; this is for when it does not).
        static bool deepProofed;
        static HediffDef[] deepIlls;
        static readonly string[] DeepIllNames = { "VacuumExposure", "DP_Pressure" };

        static void DeepProof()
        {
            if (deepProofed) return;
            deepProofed = true;
            try
            {
                StatDef vr = DefDatabase<StatDef>.GetNamedSilentFail("VacuumResistance");
                if (vr == null) return;
                foreach (string dn in new[] { "OS_Leviathan", "OS_LeviathanScarred", "OS_LeviathanBody" })
                {
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(dn);
                    if (d == null) continue;
                    if (d.statBases == null) d.statBases = new List<StatModifier>();
                    StatModifier m = d.statBases.Find(x => x != null && x.stat == vr);
                    if (m == null) d.statBases.Add(new StatModifier { stat = vr, value = 1f });
                    else if (m.value < 1f) m.value = 1f;
                }
            }
            catch (Exception e) { Log.Warning("[Open Seas] could not make the Devil Whale proof against the deep: " + e.Message); }
        }

        // And should either have got hold of it anyway, it is taken off again.
        void DeepKeepWell()
        {
            if (deepIlls == null)
            {
                var ills = new HediffDef[DeepIllNames.Length];
                for (int i = 0; i < ills.Length; i++) ills[i] = DefDatabase<HediffDef>.GetNamedSilentFail(DeepIllNames[i]);
                deepIlls = ills;
            }
            DeepCure(headPawn);
            for (int i = 0; i < segs.Count; i++) DeepCure(segs[i]);
        }

        static void DeepCure(Pawn p)
        {
            if (p == null || p.Destroyed || p.health == null || p.health.hediffSet == null) return;
            for (int i = 0; i < deepIlls.Length; i++)
            {
                if (deepIlls[i] == null) continue;
                Hediff h = p.health.hediffSet.GetFirstHediffOfDef(deepIlls[i]);
                if (h != null) p.health.RemoveHediff(h);
            }
        }

        // A room shut off from the open water: walled, roofed, not reaching the edge of the level. (The size limit is for
        // a level that is one roofed cavern: that is not a room.)
        bool DeepIndoors(IntVec3 c)
        {
            if (!c.InBounds(map)) return false;
            Room r = c.GetRoom(map);
            return r != null && r.ProperRoom && !r.PsychologicallyOutdoors && r.CellCount <= 1500;
        }

        // Somewhere it can go for something: open water, not a sealed room.
        bool DeepPrey(IntVec3 c) { return Deep.Water(c, map) && !DeepIndoors(c); }

        // Open water all the way between two points (their own cells aside). Beyond the level counts as open.
        bool DeepSees(Vector3 a, Vector3 b)
        {
            float dx = b.x - a.x, dz = b.z - a.z;
            int n = Mathf.CeilToInt(Mathf.Sqrt(dx * dx + dz * dz) * 2f);
            IntVec3 first = new IntVec3(Mathf.FloorToInt(a.x), 0, Mathf.FloorToInt(a.z)), last = new IntVec3(Mathf.FloorToInt(b.x), 0, Mathf.FloorToInt(b.z));
            for (int i = 1; i < n; i++)
            {
                float t = i / (float)n;
                IntVec3 c = new IntVec3(Mathf.FloorToInt(a.x + dx * t), 0, Mathf.FloorToInt(a.z + dz * t));
                if (c == first || c == last || !c.InBounds(map)) continue;
                if (Deep.Solid(c, map)) return false;
            }
            return true;
        }

        // Behind rock or a wall as seen from `from`, or in a sealed room: out of reach of anything but its voice.
        bool DeepSheltered(Vector3 from, Thing t)
        {
            if (t == null || !t.Spawned) return true;
            return DeepIndoors(t.Position) || !DeepSees(from, t.DrawPos);
        }

        // Passing by, it takes notice of the colony's people and animals and of other peoples in its way - not of the
        // wild things of the sea floor, nor of anyone behind rock or in a sealed room.
        bool DeepNotices(Pawn p)
        {
            if (p.Faction == null && (p.RaceProps == null || !p.RaceProps.Humanlike)) return false;
            return !DeepSheltered(head, p);
        }

        bool DeepPartFits(IntVec3 c)
        {
            if (Deep.Solid(c, map)) return false;
            if (c.GetEdifice(map) is Building_Door) return false;       // (it would hold the door open, and let the sea in)
            return !DeepIndoors(c);
        }

        // Where a hit box that belongs at c goes: c itself, the nearest open water beside it, or nowhere (invalid: the
        // part is taken off the map until its place is open again, as it is while off the edge).
        IntVec3 DeepPartCell(IntVec3 c)
        {
            if (!c.InBounds(map) || DeepPartFits(c)) return c;
            int n = GenRadial.NumCellsInRadius(3.9f);
            for (int i = 1; i < n; i++)
            {
                IntVec3 q = c + GenRadial.RadialPattern[i];
                if (q.InBounds(map) && DeepPartFits(q)) return q;
            }
            return IntVec3.Invalid;
        }

        // ------------------------------------------------------------------ its way through the level
        static readonly float[] DeepOffs = { 20f, -20f, 40f, -40f, 65f, -65f, 90f, -90f, 120f, -120f, 150f, -150f };

        bool DeepOpen(float x, float z)
        {
            IntVec3 c = new IntVec3(Mathf.FloorToInt(x), 0, Mathf.FloorToInt(z));
            if (!c.InBounds(map)) return true;             // beyond the level: the dark it comes out of and goes back into
            return DeepPartFits(c);                        // rock, walls, doors and sealed rooms are all shut to it
        }

        bool DeepClearWay(Vector3 from, float a, float probe, float half)
        {
            float cx = Mathf.Cos(a), sz = Mathf.Sin(a);
            for (float t = 1f; t <= probe; t += 1.5f)
            {
                float x = from.x + cx * t, z = from.z + sz * t;
                if (!DeepOpen(x, z)) return false;
                if (half > 0f && t >= 3f)
                {
                    if (!DeepOpen(x - sz * half, z + cx * half)) return false;
                    if (!DeepOpen(x + sz * half, z - cx * half)) return false;
                }
            }
            return true;
        }

        void DeepTurn(float want, float maxDeg)
        {
            float d = Mathf.DeltaAngle(heading * Mathf.Rad2Deg, want * Mathf.Rad2Deg);
            heading += Mathf.Clamp(d, -maxDeg, maxDeg) * Mathf.Deg2Rad;
        }

        // As WaterWay.Guard keeps it off the land at the surface: turns it off rock that lies ahead; false when it must
        // hold where it is this tick and pivot.
        bool DeepGuard(float half, float turnDeg)
        {
            if (!DeepOpen(head.x, head.z))
            {
                // In rock (it came over it): make for the nearest open water.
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
            if (DeepClearWay(head, heading, look, half)) return true;
            bool found = false;
            float want = heading + Mathf.PI;               // nothing open: come about
            for (int pass = 0; pass < 2 && !found; pass++)
            {
                float h = pass == 0 ? half : 0f;
                for (int i = 0; i < DeepOffs.Length; i++)
                {
                    float a = heading + DeepOffs[i] * Mathf.Deg2Rad;
                    if (DeepClearWay(head, a, look + 3f, h)) { want = a; found = true; break; }
                }
            }
            DeepTurn(want, turnDeg);
            return DeepClearWay(head, heading, 3.5f, 0f);
        }

        // Called once a tick in place of the surface's coast-keeping, before the head moves; false = it holds still.
        //  - A charge (the lunge, the long charge) that meets rock ends against it.
        //  - In the middle of any other attack it keeps clear of rock; every attack ends by its own clock.
        //  - Passing by, circling, turning after a charge, or leaving, it keeps clear of rock too, but rock can never
        //    hold it: it goes up over the rock (deepUp: nothing stops it then) when it has been boxed in for a second and
        //    a half, when its head is in rock, when rock has kept it from its prey for a quarter of a minute, and, passing
        //    or leaving, whenever ten seconds have brought it no nearer to where it is going. It comes down again over
        //    open water with a clear way ahead; passing or leaving, not before it is twelve cells nearer than it had
        //    ever been, so each time gains ground and it always gets across. Beyond the level it goes straight.
        void DeepGoUp(int tick, int forTicks)
        {
            if (deepUp) return;
            deepUp = true; deepUpMin = tick + forTicks; deepUpFrom = deepBest;
            deepHeld = 0; deepFarTicks = 0;
        }

        bool DeepWay(int tick)
        {
            if (mode == Mode.Dying) return true;
            if (mode == Mode.Lunge || (mode == Mode.Leap && leapStage == 2))
            {
                if (DeepClearWay(head, Mathf.Atan2(lungeDir.z, lungeDir.x), 3.5f, 0f)) return true;
                DeepRockCrash();
                return false;
            }
            bool passing = mode == Mode.Passing || mode == Mode.Diving;
            if (!passing && mode != Mode.Circling && mode != Mode.LungeRecover) return DeepGuard(2.5f, 5f);
            IntVec3 hc = new IntVec3(Mathf.FloorToInt(head.x), 0, Mathf.FloorToInt(head.z));
            bool inside = hc.InBounds(map);
            if (passing)
            {
                float d = new Vector2(goal.x - head.x, goal.z - head.z).magnitude;
                if (deepGoal != goal) { deepGoal = goal; deepBest = d; deepBestTick = tick; if (deepUp) deepUpFrom = d; }
                else if (d < deepBest - 1f) { deepBest = d; deepBestTick = tick; }
                else if (tick - deepBestTick > 600) { deepBestTick = tick; DeepGoUp(tick, 60); }
                if (!inside) return true;
            }
            if (!deepUp && inside && !DeepPartFits(hc)) DeepGoUp(tick, 30);
            if (deepUp)
            {
                bool done = tick >= deepUpMin && (!passing || deepBest <= deepUpFrom - 12f);
                if (!done || !DeepOpen(head.x, head.z) || !DeepClearWay(head, heading, 6f, 0f)) return true;
                deepUp = false;
            }
            bool go = DeepGuard(2.5f, 5f);
            if (go) deepHeld = 0;
            else if (++deepHeld > 90) DeepGoUp(tick, 240);
            return go;
        }

        // While it circles: kept away from its prey by rock for too long, it comes over the rock.
        void DeepFar(int tick, bool far)
        {
            if (!far || deepUp) { deepFarTicks = 0; return; }
            if (++deepFarTicks > 900) DeepGoUp(tick, 400);
        }

        // It strikes from open water, not from over rock - unless rock has kept it from striking for so long (25
        // seconds past its time) that it strikes from where it is.
        bool DeepCanStrike(int tick)
        {
            if (!deepUp && DeepOpen(head.x, head.z)) return true;
            return tick - nextAttack > 1500;
        }

        // A charge ended by rock. One that had way on it brings the rock down round its head.
        void DeepRockCrash()
        {
            bool hard = mode == Mode.Leap ? leapTravel > 4f : lungeTravel > 4f;
            Vector3 sp, st;
            Spine(-1.5f, out sp, out st);
            speed = 0.02f;
            if (mode == Mode.Lunge) { mode = Mode.LungeRecover; modeTick = 0; }
            else { leapStage = 3; modeTick = 0; surface = -0.4f; surfaceTarget = 0.55f; jawTarget = 0f; }
            Play("OS_Leviathan_Groan");
            Deep.Silt(sp, map, 3.5f, hard ? 6 : 2);
            Deep.Bubbles(sp, map, 3f, hard ? 18 : 6);
            if (!hard) return;
            Play("OS_Leviathan_Slam");
            Shake(5f);
            IntVec3 c = sp.ToIntVec3();
            if (!c.InBounds(map)) return;
            float m = Might;
            foreach (Thing th in new List<Thing>(GenRadial.RadialDistinctThingsAround(c, map, 3.6f, true)))
            {
                Pawn pw = th as Pawn;
                if (pw == null || !pw.Spawned || IsPart(pw) || pw.Dead || DeepSheltered(head, pw)) continue;
                pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(9f, 16f) * m, 0f, -1f, headPawn));
                if (pw.Spawned && !pw.Dead && pw.stances != null && pw.stances.stunner != null) pw.stances.stunner.StunFor(60, headPawn, false, true, false);
            }
        }

        // Thrown against rock: the rock hurts as well.
        void DeepCrush(Pawn p, IntVec3 step)
        {
            if (p == null || !p.Spawned || p.Dead || step == IntVec3.Zero || Mover.IsVehicle(p)) return;
            IntVec3 n = p.Position + step;
            if (!n.InBounds(map) || !Deep.Solid(n, map)) return;
            Deep.Silt(p.DrawPos, map, 1.2f, 1);
            p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(7f, 12f) * Might, 0f, -1f, headPawn));
        }

        static void DeepSlow(Pawn p, int ticks, float factor)
        {
            if (p == null || !p.Spawned || p.Dead || p.stances == null || p.stances.stagger == null) return;
            p.stances.stagger.StaggerFor(ticks, factor);
        }

        // What moving water can take hold of.
        bool DeepCarries(Pawn p)
        {
            return !(IsPart(p) || p.Dead || !p.Spawned || p.Flying || Mover.IsFish(p) || Favor.Untouched(p) || DeepIndoors(p.Position));
        }

        // ------------------------------------------------------------------ what stands in for splashes
        void DeepSplashes(float alongLen, int count, float size)
        {
            if (Find.CurrentMap != map) return;
            for (int i = 0; i < count; i++)
            {
                Vector3 p, t;
                Spine(Rand.Range(0f, alongLen), out p, out t);
                Vector3 at = p + new Vector3(-t.z, 0f, t.x) * Rand.Range(-3.2f, 3.2f);
                Deep.Splash(at, map, Rand.Range(size * 0.7f, size * 1.3f), Rand.Range(2f, 5f));
                if (mode == Mode.Dying && Rand.Chance(0.5f)) Deep.Blood(at, map, 2.5f, 1);
            }
        }

        void DeepChurn(Vector3 at, float r)
        {
            if (Find.CurrentMap != map) return;
            Deep.Silt(at, map, r, 1);
            Deep.Bubbles(at, map, r, 3);
        }

        // A burst of pressure, where the surface has a geyser. (The hit itself is the same Blast.)
        void DeepBurst(Vector3 at, float radius)
        {
            Deep.Bubbles(at, map, radius + 0.6f, 22);
            Deep.Silt(at, map, radius, 2);
            if (Rand.Bool) Deep.Play(map, "OS_Crab_Pop");
        }

        // ------------------------------------------------------------------ currents
        void DeepVortex(Vector3 at, float radius, int ticks, bool clockwise)
        {
            if (vortices.Count >= 8) return;
            vortices.Add(new WhaleVortex { center = at, radius = radius, ticksLeft = ticks, totalTicks = ticks, clockwise = clockwise });
        }

        void DeepSurge(Vector3 from, Vector3 dir, float speed, float half, float reach, int power, float dmg, bool rock, bool crush)
        {
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f || surges.Count >= 16) return;
            surges.Add(new WhaleSurge { pos = from, dir = dir.normalized, speed = speed, half = half, left = reach, power = power, dmg = dmg, rock = rock, crush = crush });
        }

        // Runs with the geysers and rings (TickStrikes), while it is here.
        void DeepStrikes(int tick)
        {
            if (mode == Mode.Dying || mode == Mode.Diving) { surges.Clear(); vortices.Clear(); }
            if (tick % 250 == 31) DeepKeepWell();
            bool seen = Find.CurrentMap == map;
            for (int i = surges.Count - 1; i >= 0; i--)
            {
                WhaleSurge s = surges[i];
                s.pos += s.dir * s.speed;
                s.left -= s.speed;
                IntVec3 c = s.pos.ToIntVec3();
                if (s.left <= 0f || (s.rock && c.InBounds(map) && Deep.Solid(c, map))) { surges.RemoveAt(i); continue; }
                Vector3 side = new Vector3(-s.dir.z, 0f, s.dir.x);
                if (seen && tick % 3 == 0)
                {
                    Vector3 at = s.pos + side * Rand.Range(-s.half, s.half);
                    Deep.Silt(at, map, 1.6f, 1);
                    Deep.Bubbles(at, map, 1.2f, 2);
                }
                if (tick % 2 != 0) continue;
                IntVec3 step = Mover.StepFor(new Vector2(s.dir.x, s.dir.z));
                foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
                {
                    if (!p.Spawned) continue;
                    Vector3 rel = p.DrawPos - s.pos;
                    float along = rel.x * s.dir.x + rel.z * s.dir.z, across = rel.x * side.x + rel.z * side.z;
                    if (along < -1.5f || along > 1.5f || Mathf.Abs(across) > s.half) continue;
                    if (s.hit.Contains(p.thingIDNumber) || !DeepCarries(p)) continue;
                    if (s.rock && !DeepSees(s.pos, p.DrawPos)) continue;
                    s.hit.Add(p.thingIDNumber);
                    if (s.dmg > 0f && !Mover.IsVehicle(p)) p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, s.dmg * Rand.Range(0.8f, 1.2f), 0f, -1f, headPawn));
                    if (!p.Spawned || p.Dead) continue;
                    DeepSlow(p, 150, 0.35f);
                    Mover.TryShove(p, step, s.power, true);
                    if (s.crush) DeepCrush(p, step);
                }
            }
            for (int i = vortices.Count - 1; i >= 0; i--)
            {
                WhaleVortex v = vortices[i];
                if (--v.ticksLeft <= 0) { vortices.RemoveAt(i); continue; }
                if (seen && tick % 6 == 0)
                {
                    float a = Rand.Range(0f, Mathf.PI * 2f), r = v.radius * Rand.Range(0.25f, 1f);
                    Deep.Silt(v.center + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r, map, 1.4f, 1);
                    if (tick % 12 == 0) Deep.Bubbles(v.center, map, v.radius * 0.4f, 2);
                }
                if (tick % 30 != 0) continue;
                foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
                {
                    if (!p.Spawned) continue;
                    Vector2 radial = new Vector2(v.center.x - p.DrawPos.x, v.center.z - p.DrawPos.z);
                    float dist = radial.magnitude;
                    if (dist > v.radius || !DeepCarries(p) || !DeepSees(v.center, p.DrawPos)) continue;
                    if (dist < 0.1f) radial = new Vector2(1f, 0f); else radial /= dist;
                    Vector2 tangent = v.clockwise ? new Vector2(radial.y, -radial.x) : new Vector2(-radial.y, radial.x);
                    Vector2 move = tangent * 0.7f + radial * (dist > 1.5f ? 0.75f : 0f);
                    Mover.TryShove(p, Mover.StepFor(move), 1, true);
                    if (!Mover.IsVehicle(p)) DeepSlow(p, 45, 0.5f);
                }
            }
            // The run along the floor (where the surface has it stalk beneath its prey): the silt it ploughs up.
            if (seen && mode == Mode.StalkUnder && tick % 4 == 0)
            {
                Vector3 p, t;
                Spine(Rand.Range(0f, 10f), out p, out t);
                Deep.Silt(p + new Vector3(-t.z, 0f, t.x) * Rand.Range(-2.5f, 2.5f), map, 2.2f, 1);
            }
        }

        // ------------------------------------------------------------------ the attacks that change
        // The tail blow. At the surface the flukes come down and throw a wave; here the tail is swung: it strikes what
        // is beside it, brings the silt up, and sends a surge of water at its prey.
        public bool DeepBlowLine(out Vector3 from, out Vector3 dir)
        {
            Vector3 tan;
            Spine(BodyLength, out from, out tan);
            Vector3 at = ValidTarget(target) ? target.DrawPos : head;
            dir = at - from; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) return false;
            dir.Normalize();
            return true;
        }

        void DeepTailBlow()
        {
            Vector3 tp, dir;
            bool aimed = DeepBlowLine(out tp, out dir);
            Play("OS_Leviathan_Slam");
            Shake(5f);
            Deep.Silt(tp, map, 5f, 6);
            Deep.Bubbles(tp, map, 4f, 16);
            IntVec3 tc = new IntVec3(Mathf.FloorToInt(tp.x), 0, Mathf.FloorToInt(tp.z));
            if (tc.InBounds(map))
                foreach (Thing th in new List<Thing>(GenRadial.RadialDistinctThingsAround(tc, map, 4.5f, true)))
                {
                    Pawn pw = th as Pawn;
                    if (pw == null || !pw.Spawned || IsPart(pw) || pw.Dead || DeepSheltered(tp, pw)) continue;
                    pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mover.IsVehicle(pw) ? Rand.Range(35f, 60f) : Rand.Range(12f, 22f), 0f, -1f, headPawn));
                    if (!pw.Spawned || pw.Dead) continue;
                    Vector3 o = pw.DrawPos - tp;
                    IntVec3 step = Mover.StepFor(new Vector2(o.x, o.z));
                    Mover.TryShove(pw, step, Rand.RangeInclusive(2, 3), true);
                    DeepCrush(pw, step);
                }
            if (aimed) DeepSurge(tp, dir, 0.28f, 3.5f, 26f, Rand.Chance(0.4f) ? 4 : 3, 5f, true, true);
        }

        // Undertow: the water set spinning round its prey.
        void DeepUndertow()
        {
            if (!ValidTarget(target)) return;
            Play("OS_Leviathan_Groan");
            DeepVortex(target.DrawPos, Rand.Range(6f, 8f), Rand.RangeInclusive(900, 1400), orbitDir > 0);
            Messages.Message("The Devil Whale sets the water spinning around " + target.LabelShort + "!", new LookTargets(target), MessageTypeDefOf.ThreatSmall, false);
        }

        // Where swells converge on a point at the surface: currents, from every side, that carry to it.
        void DeepConverge(Vector3 at, int tier, int dirs)
        {
            float spin = Rand.Range(0f, Mathf.PI * 2f);
            for (int k = 0; k < dirs; k++)
            {
                float a = spin + k * Mathf.PI * 2f / dirs;
                Vector3 d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                DeepSurge(at - d * 18f, d, 0.15f, 5f, 20f, Mathf.Clamp(tier, 1, 4), tier, true, false);
            }
        }

        // Where the Abyssal Tide is at the surface: three great currents from far off, over rock and all.
        void DeepTide()
        {
            if (!ValidTarget(target)) return;
            Play("OS_Leviathan_Wail"); Play("OS_Leviathan_Roar");
            Shake(6f);
            Vector3 tp = target.DrawPos;
            float baseA = Rand.Range(0f, Mathf.PI * 2f);
            for (int k = 0; k < 3; k++)
            {
                float a = baseA + k * Mathf.PI * 2f / 3f;
                Vector3 d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                DeepSurge(tp - d * 36f, d, 0.15f, 10f, 46f, 5, 6f * Might, false, true);
            }
            Messages.Message("The deep water moves at the Devil Whale's call.", new LookTargets(target), MessageTypeDefOf.ThreatBig, false);
        }

        // Below 10%: no sea to drag down here. The water round everyone near is set spinning, and currents close on its prey.
        void DeepLastStand(int tick)
        {
            int n = 0;
            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (n >= 6) break;
                if (!DeepCarries(p) || !Bands.InSea(map, p.Position) || !Deep.Water(p.Position, map)) continue;
                if ((p.DrawPos - head).sqrMagnitude > 35f * 35f) continue;
                DeepVortex(p.DrawPos, 5f, 900, Rand.Bool);
                n++;
            }
            if (ValidTarget(target)) DeepConverge(target.DrawPos, 4, 4);
            Deep.Silt(head, map, 9f, 10);
            Messages.Message("Dying, the Devil Whale tears the water around it into spinning currents!", new LookTargets(HeadCell(), map), MessageTypeDefOf.ThreatBig, false);
        }

        // Where it darts about its circle before it swallows: a point in open water.
        Vector3 DeepDartPoint(Vector3 v)
        {
            CellRect r = Bands.SeaRect(map);
            for (int i = 0; i < 10 && !DeepOpen(v.x, v.z); i++)
            {
                float a = Rand.Range(0f, Mathf.PI * 2f);
                v = orbit + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * CircleRadius * Rand.Range(0.4f, 0.9f);
                v.x = Mathf.Clamp(v.x, r.minX + 2, r.maxX - 2);
                v.z = Mathf.Clamp(v.z, r.minZ + 2, r.maxZ - 2);
            }
            return v;
        }

        // ------------------------------------------------------------------ the long charge (where the surface has the leap)
        // It backs away down a line through its prey (stage 0), turns at the head of the line (1), and comes back down
        // it at full speed, jaws wide (2): what stands on the line is struck as by a lunge, and where it aimed, the
        // jaws close on everything round. The line and the place are marked from the moment it starts to back away.
        // The same stages and saved fields as the leap, and the music sinks and returns as it does for the leap.
        public float RamLength { get { return new Vector2(leapLand.x - leapStart.x, leapLand.z - leapStart.z).magnitude; } }

        void DeepStartRam()
        {
            Vector3 aim = ValidTarget(target) ? target.DrawPos : head;
            float best = heading + Mathf.PI;
            int bestRock = int.MaxValue;
            for (int i = 0; i < 16; i++)
            {
                float t = Rand.Range(0f, Mathf.PI * 2f);
                Vector3 d = new Vector3(Mathf.Cos(t), 0f, Mathf.Sin(t));
                Vector3 st = aim - d * LeapLen, ap = st - d * 14f;
                if (!DeepOpen(st.x, st.z)) continue;
                int rock = DeepOpen(ap.x, ap.z) ? 0 : 4;
                for (float u = 1f; u <= LeapLen + 8f; u += 1f) if (!DeepOpen(st.x + d.x * u, st.z + d.z * u)) rock++;
                if (rock < bestRock) { bestRock = rock; best = t; }
            }
            leapAngle = best;
            Vector3 ld = new Vector3(Mathf.Cos(best), 0f, Mathf.Sin(best));
            leapLand = aim;
            leapStart = aim - ld * LeapLen;
            leapStage = 0; leapTravel = 0f; leapImpact = false;
            mode = Mode.Leap; modeTick = 0;
            Play("OS_Leviathan_Groan");
        }

        void DeepRam(int tick)
        {
            Vector3 ld = new Vector3(Mathf.Cos(leapAngle), 0f, Mathf.Sin(leapAngle));
            if (leapStage == 0)
            {
                surfaceTarget = -1.6f; surface = Mathf.MoveTowards(surface, -1.6f, 0.012f);
                jawTarget = 0f; tailTarget = 0f;
                Vector3 app = leapStart - ld * 14f;
                Steer(Mathf.Atan2(app.z - head.z, app.x - head.x), 3.5f);
                speed = Mathf.MoveTowards(speed, 0.32f, 0.01f);
                if (new Vector2(app.x - head.x, app.z - head.z).magnitude < 3f || modeTick > 320) { leapStage = 1; modeTick = 0; }
            }
            else if (leapStage == 1)
            {
                surfaceTarget = -1.6f;
                Steer(Mathf.Atan2(leapStart.z - head.z, leapStart.x - head.x), 6f);
                speed = Mathf.MoveTowards(speed, 0.38f, 0.02f);
                if (modeTick % 12 == 0) DeepChurn(leapStart, 3f);
                bool there = new Vector2(leapStart.x - head.x, leapStart.z - head.z).magnitude < 1.5f;
                Vector3 to = leapLand - head; to.y = 0f;
                if (!there && modeTick > 160) { RamOff(tick); return; }         // rock kept it from the head of its line
                if (there)
                {
                    if (to.sqrMagnitude < 64f) { RamOff(tick); return; }
                    // It goes from where it has got to: the line is from its head through where it aimed. It is never moved.
                    leapStart = head;
                    leapAngle = Mathf.Atan2(to.z, to.x);
                    heading = leapAngle;
                    lungeDir = to.normalized;
                    lungeHit.Clear();
                    leapStage = 2; modeTick = 0; leapTravel = 0f; speed = 0.3f;
                    Play("OS_Leviathan_Roar");
                    Shake(7f);
                    DeepChurn(head, 5f);
                }
            }
            else if (leapStage == 2)
            {
                heading = leapAngle; lungeDir = ld;
                speed = Mathf.MoveTowards(speed, 0.6f, 0.06f);
                leapTravel += speed;
                jawTarget = 1f; tailTarget = 0f;
                surface = surfaceTarget = 1f;
                float len = RamLength;
                if (leapTravel < len - 10f) LungeHits();
                if (modeTick % 3 == 0) DeepSplashes(4f, 2, 3.5f);
                if (!leapImpact && leapTravel >= len - 2f) { leapImpact = true; DeepRamImpact(ld); }
                if (leapTravel >= len + 9f || OutOfReach()) { leapStage = 3; modeTick = 0; surface = -0.4f; surfaceTarget = 0.55f; Play("OS_Leviathan_Groan"); }
            }
            else
            {
                speed = Mathf.MoveTowards(speed, 0.1f, 0.01f);
                jawTarget = 0f; tailTarget = 0f; surfaceTarget = 0.55f;
                if (modeTick >= 90) StartCircling(tick, false);
            }
        }

        void RamOff(int tick)
        {
            surface = -0.4f; surfaceTarget = 0.55f;
            StartCircling(tick, false);
        }

        void DeepRamImpact(Vector3 ld)
        {
            Vector3 at = head + ld * 2f;
            Play("OS_Leviathan_Slam"); Play("OS_Leviathan_Roar");
            Shake(12f);
            Blast(at, 8f + 2f * Rage, 34f, 140f, 6, 180);
            rings.Add(new Shockwave { center = at, radius = 0f, maxRadius = 34f + 10f * Rage });
            Deep.Silt(at, map, 8f, 10);
            Deep.Bubbles(at, map, 9f, 40);
        }
    }

    // ---------------------------------------------------------------------- how it looks down there
    // The whole of it, in full, from snout to fluke: there is no waterline, so no dark shape beneath one, no fading
    // where it goes under, no foam, no ripples, no bow wave or wake. Its marks are silt on the floor and rings of
    // pressure in the water.
    public static partial class LeviathanDrawer
    {
        const int DeepSteps = 6;
        static bool deepReady;
        static Material dBody, dBodyS, dOpen, dOpenS, dFin, dFinL, dFinS, dFinSL, dFluke, dFlukeS, dGlow, dEye;
        static Material[] siltRing, siltChurn, siltPath, pressRing;
        static int lastDeepFx = -1;

        static void EnsureDeep()
        {
            if (deepReady) return;
            // Its own copies of the body's materials (the same textures): what is done to them here never shows at the surface.
            dBody = Own(bodyMat); dBodyS = Own(bodyMatS); dOpen = Own(openMat); dOpenS = Own(openMatS);
            dFin = Own(finMat); dFinL = Own(finMatL); dFinS = Own(finMatS); dFinSL = Own(finMatSL);
            dFluke = Own(flukeMat); dFlukeS = Own(flukeMatS); dGlow = Own(glowMatS); dEye = Own(eyeMat);
            siltRing = Stepped(SiltTex(false), 2514, Color.white);
            siltChurn = Stepped(SiltTex(true), 2513, Color.white);
            siltPath = Stepped(SiltPathTex(), 2513, Color.white);
            pressRing = Stepped(ringMat.mainTexture, 2514, new Color(0.72f, 0.9f, 1f));
            deepReady = true;
        }

        static Material Own(Material m)
        {
            var c = new Material(m);
            c.renderQueue = m.renderQueue;
            return c;
        }

        // One texture at a few strengths (a material's colour cannot be set per quad within a frame).
        static Material[] Stepped(Texture t, int queue, Color tint)
        {
            var a = new Material[DeepSteps];
            for (int i = 0; i < DeepSteps; i++)
            {
                a[i] = new Material(ShaderDatabase.TransparentPostLight);
                a[i].mainTexture = t;
                a[i].renderQueue = queue;
                a[i].color = new Color(tint.r, tint.g, tint.b, (i + 1) / (float)DeepSteps);
            }
            return a;
        }

        static void DeepQuad(Material[] steps, float alpha, Vector3 pos, Vector3 forward, float across, float along)
        {
            int k = Mathf.Clamp(Mathf.RoundToInt(alpha * DeepSteps) - 1, -1, DeepSteps - 1);
            if (k < 0) return;
            DrawQuad(steps[k], pos, forward, across, along);
        }

        static void DrawDeep(LeviathanSea l)
        {
            EnsureDeep();
            Map map = l.map;
            float time = Time.realtimeSinceStartup;
            float yFloor = AltitudeLayer.TerrainScatter.AltitudeFor() + 0.0062f;
            float yBody = AltitudeLayer.Pawn.AltitudeFor() + 0.35f;
            bool angry = l.mode != LeviathanSea.Mode.Passing && l.mode != LeviathanSea.Mode.Diving;
            bool sc = l.scarredRun;
            // Dead, it settles and is lost in the silt it raised.
            float seen = l.mode == LeviathanSea.Mode.Dying ? 1f - Mathf.Clamp01((l.modeTick - 420) / 280f) : 1f;
            Color whole = new Color(1f, 1f, 1f, seen);

            // Pectoral fins, beneath the body.
            float flap = Mathf.Sin(time * (angry ? 1.6f : 0.9f));
            {
                float s = 6.4f;
                Vector3 p, t;
                l.Spine(s, out p, out t);
                Vector3 side = new Vector3(-t.z, 0f, t.x);
                float half = WidthAt(s) * 0.5f - 0.6f;
                for (int k = -1; k <= 1; k += 2)
                {
                    float ang = (122f + flap * 9f) * k;
                    Vector3 dir = Quaternion.AngleAxis(-ang, Vector3.up) * t;
                    Vector3 c = p + side * half * k + dir * (LeviathanArt.FinLen * 0.5f);
                    Material fm = k > 0 ? (sc ? dFinSL : dFinL) : (sc ? dFinS : dFin);
                    fm.color = whole;
                    DrawQuad(fm, c + new Vector3(0f, yBody - 0.002f, 0f), dir, LeviathanArt.FinWid, LeviathanArt.FinLen);
                }
            }
            // The fluke. Before the tail blow it is drawn back to one side, then swung.
            {
                Vector3 p, t;
                l.Spine(LeviathanSea.BodyLength - 0.3f, out p, out t);
                float beat = Mathf.Sin(time * 1.4f) * 0.08f + l.tail * 0.6f * l.orbitDir;
                Vector3 dir = Quaternion.AngleAxis(beat * Mathf.Rad2Deg, Vector3.up) * -t;
                float span = LeviathanArt.FlukeSpan * (1f + 0.1f * l.tail), depth = LeviathanArt.FlukeDepth * (1f + 0.1f * l.tail);
                Material fl = sc ? dFlukeS : dFluke;
                fl.color = whole;
                DrawQuad(fl, p + dir * (depth * 0.5f - 0.3f) + new Vector3(0f, yBody - 0.001f, 0f), dir, span, depth);
            }
            // The body, all of it.
            BuildMesh(l, brightMesh, bv, buv, bcol, Snout, LeviathanSea.BodyLength, yBody);
            Material body = sc ? dBodyS : dBody;
            body.color = whole;
            Graphics.DrawMesh(brightMesh, Matrix4x4.identity, body, 0);
            if (l.jaw > 0.01f)
            {
                Material om = sc ? dOpenS : dOpen;
                om.color = new Color(1f, 1f, 1f, Mathf.Clamp01(l.jaw * 1.4f) * seen);
                Graphics.DrawMesh(brightMesh, Matrix4x4.identity, om, 0);
            }
            if (sc)
            {
                float rage = l.Rage;
                dGlow.color = new Color(1f, 1f, 1f, Mathf.Clamp01(0.18f + 0.82f * rage) * (0.8f + 0.2f * Mathf.Sin(time * (2.2f + 3f * rage))) * seen);
                Graphics.DrawMesh(brightMesh, Matrix4x4.identity, dGlow, 0);
            }
            // Eyes.
            {
                Vector3 ep, et;
                l.Spine(EyeS, out ep, out et);
                Vector3 side = new Vector3(-et.z, 0f, et.x) * (WidthAt(EyeS) * 0.5f * (1f + 0.5f * l.jaw * S(4.6f, -0.4f, EyeS)) - 0.75f);
                float glow = angry ? 1.25f : 0.8f;
                Color ec = Color.Lerp(new Color(0.65f, 0.95f, 1f), new Color(1f, 0.22f, 0.16f), l.Rage);
                ec.a = 0.75f * (0.85f + 0.15f * Mathf.Sin(time * 3.1f)) * seen;
                dEye.color = ec;
                float g = glow * (1f + 0.5f * l.Rage);
                DrawQuad(dEye, ep + side + new Vector3(0f, yBody + 0.006f, 0f), et, g, g);
                if (!sc) DrawQuad(dEye, ep - side + new Vector3(0f, yBody + 0.006f, 0f), et, glow, glow);      // the scarred one's left eye is blind
            }
            DrawDeepStrikes(l, yFloor, time);
            // Bubbles off its hide, and the silt it lifts when it runs.
            if (!Find.TickManager.Paused && Time.frameCount - lastDeepFx >= 5 && seen > 0.5f)
            {
                lastDeepFx = Time.frameCount;
                float s = Rand.Range(Snout, LeviathanSea.BodyLength);
                Vector3 p, t;
                l.Spine(s, out p, out t);
                Vector3 at = p + new Vector3(-t.z, 0f, t.x) * ((Rand.Bool ? 1f : -1f) * WidthAt(s) * 0.5f);
                if (angry || Rand.Chance(0.3f)) Deep.Bubbles(at, map, 0.7f, angry ? 2 : 1);
                if (l.speed > 0.2f && Rand.Bool) Deep.Silt(p, map, 1.8f, 1);
            }
        }

        // What it is about to do, marked on the floor in silt, and the pressure it throws, as rings.
        static void DrawDeepStrikes(LeviathanSea l, float yFloor, float time)
        {
            // The lunge: churned silt down the line it is about to charge.
            if (l.mode == LeviathanSea.Mode.LungeWindup)
            {
                Vector3 d = l.HeadDir;
                DeepQuad(siltPath, (0.4f + 0.3f * Mathf.Sin(time * 9f)) * Mathf.Clamp01(l.modeTick / 40f), l.head + d * 16f + new Vector3(0f, yFloor + 0.0012f, 0f), d, 6f, 32f);
            }
            // The tail blow: where the surge will go.
            if (l.mode == LeviathanSea.Mode.Slam && l.modeTick < 70)
            {
                Vector3 from, dir;
                if (l.DeepBlowLine(out from, out dir))
                    DeepQuad(siltPath, (0.35f + 0.2f * Mathf.Sin(time * 8f)) * Mathf.Clamp01(l.modeTick / 30f), from + dir * 13f + new Vector3(0f, yFloor + 0.0012f, 0f), dir, 7f, 26f);
            }
            // The run along the floor: a churn of silt where it is making for.
            if (l.mode == LeviathanSea.Mode.StalkUnder)
                DeepQuad(siltChurn, 0.6f + 0.25f * Mathf.Sin(time * 7f), l.breachAt + new Vector3(0f, yFloor + 0.0016f, 0f), Quaternion.AngleAxis(time * 90f, Vector3.up) * Vector3.forward, 9f, 9f);
            // The long charge: its line, and the place its jaws will close.
            if (l.mode == LeviathanSea.Mode.Leap && l.leapStage <= 2)
            {
                float urgent = l.leapStage == 0 ? 0.55f : 1f;
                float R = 8f + 2f * l.Rage;
                Vector3 ld = new Vector3(Mathf.Cos(l.leapAngle), 0f, Mathf.Sin(l.leapAngle));
                float len = l.RamLength + 9f;
                float pulse = Mathf.Sin(time * (l.leapStage == 0 ? 5f : 11f));
                DeepQuad(siltRing, (0.6f + 0.3f * pulse) * urgent, l.leapLand + new Vector3(0f, yFloor + 0.0021f, 0f), Vector3.forward, R * 2f, R * 2f);
                DeepQuad(siltPath, (0.5f + 0.3f * pulse) * urgent, l.leapStart + ld * (len * 0.5f) + new Vector3(0f, yFloor + 0.0012f, 0f), ld, 6.5f, len);
            }
            int now = Find.TickManager.TicksGame;
            foreach (Geyser g in l.geysers)
            {
                float left = g.fireTick - now;
                if (left > 90f) continue;
                float k = 1f - Mathf.Clamp01(left / 90f);
                float sz = g.radius * 2f * (1.6f - 0.6f * k);
                DeepQuad(pressRing, 0.35f + 0.5f * k + 0.15f * Mathf.Sin(time * 14f), g.at + new Vector3(0f, yFloor + 0.0018f, 0f), Vector3.forward, sz, sz);
            }
            if (l.mode == LeviathanSea.Mode.Scythe && l.modeTick < 35)
                DeepQuad(siltRing, 0.6f + 0.3f * Mathf.Sin(time * 16f), l.spinPivot + new Vector3(0f, yFloor + 0.002f, 0f), Vector3.forward, 26f, 26f);
            foreach (Shockwave r in l.rings)
            {
                float fade = 1f - Mathf.Clamp01(r.radius / Mathf.Max(1f, r.maxRadius));
                DeepQuad(pressRing, 0.85f * fade, r.center + new Vector3(0f, yFloor + 0.002f, 0f), Vector3.forward, r.radius * 2f + 1f, r.radius * 2f + 1f);
            }
            foreach (WhaleVortex v in l.vortices)
            {
                float a = 0.7f * Mathf.Clamp01(v.ticksLeft / 120f) * Mathf.Clamp01((v.totalTicks - v.ticksLeft) / 60f);
                DeepQuad(siltChurn, a, v.center + new Vector3(0f, yFloor + 0.0016f, 0f), Quaternion.AngleAxis(time * (v.clockwise ? 70f : -70f), Vector3.up) * Vector3.forward, v.radius * 2f, v.radius * 2f);
            }
            foreach (WhaleSurge s in l.surges)
                DeepQuad(siltPath, 0.65f * Mathf.Clamp01(s.left / 6f), s.pos - s.dir * 1.5f + new Vector3(0f, yFloor + 0.0014f, 0f), s.dir, s.half * 2f, 6f);
        }

        // Silt: a soft ring of it, or (churn) a swirling cloud.
        static Texture2D SiltTex(bool churn)
        {
            const int S0 = 256;
            var px = new Color32[S0 * S0];
            Color dark = new Color(0.36f, 0.29f, 0.2f), pale = new Color(0.82f, 0.74f, 0.58f);
            for (int y = 0; y < S0; y++)
                for (int x = 0; x < S0; x++)
                {
                    float dx = x / (float)(S0 - 1) * 2f - 1f, dy = y / (float)(S0 - 1) * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy), th = Mathf.Atan2(dy, dx);
                    float n = Fbm(x * 0.05f, y * 0.05f);
                    float a;
                    Color c;
                    if (!churn)
                    {
                        float ring = Mathf.Exp(-Mathf.Pow((d - 0.88f) / 0.09f, 2f));
                        a = Mathf.Clamp01(ring * (0.5f + 0.8f * n));
                        c = Color.Lerp(dark, pale, Mathf.Clamp01(0.3f + n));
                    }
                    else
                    {
                        float swirl = 0.5f + 0.5f * Mathf.Sin(th * 3f + d * 9f);
                        float cloud = S(1f, 0.5f, d);
                        a = Mathf.Clamp01(cloud * (0.35f + 0.45f * swirl) * (0.55f + 0.8f * n));
                        c = Color.Lerp(dark, pale, Mathf.Clamp01(swirl * 0.6f + n * 0.5f));
                    }
                    px[y * S0 + x] = new Color32((byte)(c.r * 255), (byte)(c.g * 255), (byte)(c.b * 255), (byte)(a * 255));
                }
            return Finish(px, S0, S0);
        }

        // Silt churned up along a line.
        static Texture2D SiltPathTex()
        {
            const int W = 64, H = 256;
            var px = new Color32[W * H];
            Color dark = new Color(0.4f, 0.32f, 0.22f), pale = new Color(0.84f, 0.76f, 0.6f);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = Mathf.Abs(x / (float)(W - 1) * 2f - 1f), v = y / (float)(H - 1);
                    float n = Fbm(x * 0.22f, y * 0.07f);
                    float a = S(1f, 0.35f, u) * S(0f, 0.08f, v) * S(1f, 0.6f, v) * (0.35f + 0.75f * n);
                    Color c = Color.Lerp(dark, pale, Mathf.Clamp01(0.2f + n));
                    px[y * W + x] = new Color32((byte)(c.r * 255), (byte)(c.g * 255), (byte)(c.b * 255), (byte)(Mathf.Clamp01(a) * 255));
                }
            return Finish(px, W, H);
        }
    }
}
