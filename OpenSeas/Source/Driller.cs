// The Driller: a sawshark the size of a ship, and the reason nobody lives on the sea floor in peace.
// It lives only under the sea (Deep.Is). Every few days it comes out of the rock at one edge of a level the colony is
// on and bores straight across to the other, its saw running: rock, walls, doors, machines, plants, fish and people
// in its way are sawn through (people are thrown aside torn open, and bleed badly). A line across the map shows where
// it will come, a little while before it does.
// It does not hunt. Hurt enough, it turns on whoever hurt it for a while (a long charge with the saw down, told
// beforehand by the line it will take; a sweep of the saw across everything in front of it), then goes back to its
// crossing and leaves. Its health is its own (the pawns along it are only somewhere to hit) and is kept between
// visits: it mends a fifth of it each time it is away. Killed, it is dead for good (DrillerWorld.slain) and leaves
// its saw (DrillerSaw.cs makes a tool of it).
// C# 5.
using System;
using System.Collections.Generic;
using HarmonyLib;
using LudeonTK;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class DrillerWorld : GameComponent
    {
        public bool slain;
        public float hp = -1f;
        public int visits, lastSeen = -999999;

        public DrillerWorld(Game game) { }

        public static DrillerWorld Get { get { return Current.Game == null ? null : Current.Game.GetComponent<DrillerWorld>(); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref slain, "slain");
            Scribe_Values.Look(ref hp, "hp", -1f);
            Scribe_Values.Look(ref visits, "visits");
            Scribe_Values.Look(ref lastSeen, "lastSeen", -999999);
        }
    }

    // Somewhere to hit it. It takes no harm itself: everything goes to the Driller's own health.
    public class DrillerPart : Pawn
    {
        public bool onSaw;

        public override void PreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
        {
            absorbed = true;
            DrillerSea s = DrillerSea.For(MapHeld);
            if (s != null) s.TakeHit(dinfo, this);
        }

        public override void Kill(DamageInfo? dinfo, Hediff exactCulprit = null) { }

        public override string GetInspectString()
        {
            DrillerSea s = DrillerSea.For(MapHeld);
            DrillerWorld w = DrillerWorld.Get;
            if (s == null || w == null) return "";
            string line = (onSaw ? "The Driller's saw (blows on it do half as much). " : "The Driller. ") + "Health: " + Mathf.Max(0, Mathf.CeilToInt(w.hp / Driller.MaxHp * 100f)) + "%";
            if (s.angry) line += "\nIt has turned on what hurt it.";
            else line += "\nIt is going through. It does not care what is in the way.";
            return line;
        }
    }

    public static class Driller
    {
        public const float MaxHp = 3000f;

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                h.Patch(AccessTools.Method(typeof(ReachabilityImmediate), "CanReachImmediate",
                    new[] { typeof(IntVec3), typeof(LocalTargetInfo), typeof(Map), typeof(PathEndMode), typeof(Pawn) }), null,
                    new HarmonyMethod(typeof(Driller), "Reach_Post"));
                notes.Add("Driller: boring");
            }
            catch (Exception e) { Log.Error("[Open Seas] the Driller's setup: " + e); notes.Add("Driller: FAILED"); }
        }

        // Melee: touching it anywhere along its length counts.
        static void Reach_Post(IntVec3 start, LocalTargetInfo target, Map map, ref bool __result)
        {
            if (__result || !target.HasThing || !(target.Thing is DrillerPart)) return;
            DrillerSea s = DrillerSea.For(map);
            if (s == null || !s.active) return;
            for (int i = 0; i < 9; i++)
            {
                IntVec3 c = start + GenAdj.AdjacentCellsAndInside[i];
                if (s.foot.Contains(c) || s.sawFoot.Contains(c)) { __result = true; return; }
            }
        }
    }

    public class DrillerSea : MapComponent
    {
        public enum Mode { None, Warn, Bore, Hunt, Aim, Charge, SweepWind, Sweep, Recover, Dying }

        public const float BodyLength = DrillerArt.BodyLength, SawLen = DrillerArt.SawLen;
        const float BoreSpeed = 0.085f, ChargeSpeed = 0.34f;
        public const int WarnTicks = 540;

        public bool active;
        public Mode mode;
        public int modeTick;
        public Vector3 head, goal;
        public float heading, speed;
        public List<Vector3> trail = new List<Vector3>();
        public Thing target, lastAttacker;
        public bool angry;
        public int fightStart, fightEnd, nextAttack, chargesLeft;
        public Vector3 chargeDir;
        public float chargeLeft;
        public float saw, sawTarget;        // how hard the saw runs: 0 still .. 1 screaming
        public float sweep;                 // the saw swung to one side, radians (the same way round as the heading)
        public int sweepSide = 1;
        public float hurtSince;
        public List<Pawn> parts = new List<Pawn>();
        public HashSet<IntVec3> foot = new HashSet<IntVec3>(), sawFoot = new HashSet<IntVec3>();
        readonly Dictionary<int, int> hitAt = new Dictionary<int, int>();
        readonly List<Thing> tmp = new List<Thing>();
        bool partsChecked;
        int lastGrind, smashed;

        static readonly Dictionary<int, DrillerSea> byMap = new Dictionary<int, DrillerSea>();
        static readonly float[] BodyAt = { 1.5f, 4f, 6.5f, 9f, 11.5f, 14f, 16.5f, 19f, 21.5f, 24f };
        static readonly float[] SawAt = { 2.3f, 5.2f };

        public DrillerSea(Map map) : base(map) { }

        public static DrillerSea For(Map map)
        {
            if (map == null) return null;
            DrillerSea s;
            if (byMap.TryGetValue(map.uniqueID, out s) && s.map == map) return s;
            s = map.GetComponent<DrillerSea>();
            if (s != null) byMap[map.uniqueID] = s;
            return s;
        }

        public override void FinalizeInit() { byMap[map.uniqueID] = this; }

        public bool Frenzy { get { DrillerWorld w = DrillerWorld.Get; return w != null && w.hp < Driller.MaxHp * 0.35f; } }
        public Vector3 HeadDir { get { return new Vector3(Mathf.Cos(heading), 0f, Mathf.Sin(heading)); } }
        public Vector3 SawDir { get { return new Vector3(Mathf.Cos(heading + sweep), 0f, Mathf.Sin(heading + sweep)); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref active, "active");
            Scribe_Values.Look(ref mode, "mode");
            Scribe_Values.Look(ref modeTick, "modeTick");
            Scribe_Values.Look(ref head, "head");
            Scribe_Values.Look(ref goal, "goal");
            Scribe_Values.Look(ref heading, "heading");
            Scribe_Values.Look(ref speed, "speed");
            Scribe_References.Look(ref target, "target");
            Scribe_Values.Look(ref angry, "angry");
            Scribe_Values.Look(ref fightStart, "fightStart");
            Scribe_Values.Look(ref fightEnd, "fightEnd");
            Scribe_Values.Look(ref nextAttack, "nextAttack");
            Scribe_Values.Look(ref chargesLeft, "chargesLeft");
            Scribe_Values.Look(ref chargeDir, "chargeDir");
            Scribe_Values.Look(ref chargeLeft, "chargeLeft");
            Scribe_Values.Look(ref sweep, "sweep");
            Scribe_Values.Look(ref sweepSide, "sweepSide", 1);
            Scribe_Values.Look(ref hurtSince, "hurtSince");
            Scribe_Collections.Look(ref trail, "trail", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (trail == null) trail = new List<Vector3>();
                partsChecked = false;          // its hit boxes are made afresh after loading
            }
        }

        // ------------------------------------------------------------------ coming and going
        public override void MapComponentTick()
        {
            int tick = Find.TickManager.TicksGame;
            if (!partsChecked) { partsChecked = true; ClearStrayParts(); if (active) MakeParts(); }
            if (!active)
            {
                if (tick % 250 != 113) return;
                float f = OpenSeasMod.Settings.driller;
                if (f <= 0.001f || !Deep.Is(map) || !Deep.Peopled(map)) return;
                DrillerWorld w = DrillerWorld.Get;
                if (w == null || w.slain || tick - w.lastSeen < 60000 || Envoy.TruceOn) return;        // time asked of the King of Herrings holds it off too
                if (Rand.MTBEventOccurs(4f / f, 60000f, 250f)) Arrive(null);
                return;
            }
            try
            {
                Step(tick);
                if (!active) return;
                if (tick % 3 == 0) { Footprint(); Chew(tick); }
                PlaceParts(tick);
                Noise(tick);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Driller: " + e, 81223310); }
        }

        // Across the level through a point: one the colony has built near, more often than not.
        public void Arrive(IntVec3? through)
        {
            if (active) return;
            DrillerWorld w = DrillerWorld.Get;
            if (w == null) return;
            Vector2 c;
            if (through.HasValue) c = new Vector2(through.Value.x + 0.5f, through.Value.z + 0.5f);
            else c = AimPoint();
            float a = Rand.Range(0f, Mathf.PI * 2f);
            Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float back = EdgeDistance(c, -d), ahead = EdgeDistance(c, d);
            Vector2 start = c - d * (back + SawLen + 2f);
            Vector2 end = c + d * (ahead + BodyLength + SawLen + 14f);
            head = new Vector3(start.x, 0f, start.y);
            goal = new Vector3(end.x, 0f, end.y);
            heading = a; speed = 0f;
            trail.Clear();
            for (int i = 70; i >= 1; i--) trail.Add(head - new Vector3(d.x, 0f, d.y) * (i * 0.5f));
            mode = Mode.Warn; modeTick = 0;
            angry = false; target = null; lastAttacker = null;
            saw = 0f; sawTarget = 0.4f; sweep = 0f; hurtSince = 0f; chargesLeft = 0;
            hitAt.Clear();
            if (w.hp <= 0f) w.hp = Driller.MaxHp;
            else if (w.visits > 0) w.hp = Mathf.Min(Driller.MaxHp, w.hp + Driller.MaxHp * 0.2f);
            w.visits++;
            active = true;
            MakeParts();
            Vector2 edge = c - d * back;
            IntVec3 look = new IntVec3(Mathf.Clamp(Mathf.FloorToInt(edge.x), 0, map.Size.x - 1), 0, Mathf.Clamp(Mathf.FloorToInt(edge.y), 0, map.Size.z - 1));
            Log.Message("[Open Seas] the Driller comes to map " + map.uniqueID + ": in at (" + look.x + ", " + look.z + "), through (" + Mathf.RoundToInt(c.x) + ", " + Mathf.RoundToInt(c.y)
                + "), health " + Mathf.RoundToInt(w.hp) + ", parts " + parts.Count + ".");
            Find.LetterStack.ReceiveLetter("The Driller",
                (w.visits <= 1
                    ? "The rock at the edge of the sea floor is shaking. Something is coming through it: a sawshark the length of a ship, its saw running, boring from one side of this place to the other the way it has always done.\n\n"
                    : "The rock is shaking again. The Driller is coming back through.\n\n")
                + "The line across the map is the way it will take. Rock, walls and machines in that line will be sawn through, and so will anyone standing in it: they will live or not by how fast they are stitched up. Get out of the line.\n\n"
                + "It does not hunt, and it will be gone when it reaches the far side. Hurt badly enough, it turns on whoever hurt it. Killed, it does not come back."
                + (w.hp < Driller.MaxHp * 0.98f ? "\n\nIt has not healed from last time: it is at " + Mathf.CeilToInt(w.hp / Driller.MaxHp * 100f) + "% of its strength." : ""),
                LetterDefOf.ThreatBig, new LookTargets(look, map));
            Deep.Play(map, "OS_Driller_Call");
        }

        Vector2 AimPoint()
        {
            List<Building> b = map.listerBuildings.allBuildingsColonist;
            if (b.Count > 0 && Rand.Chance(0.65f))
            {
                IntVec3 p = b[Rand.Range(0, b.Count)].Position;
                return new Vector2(p.x + 0.5f + Rand.Range(-12f, 12f), p.z + 0.5f + Rand.Range(-12f, 12f));
            }
            return new Vector2(map.Size.x * Rand.Range(0.25f, 0.75f), map.Size.z * Rand.Range(0.25f, 0.75f));
        }

        float EdgeDistance(Vector2 from, Vector2 dir)
        {
            float t = float.MaxValue;
            float x1 = map.Size.x, z1 = map.Size.z;
            if (dir.x > 1e-4f) t = Mathf.Min(t, (x1 - from.x) / dir.x);
            if (dir.x < -1e-4f) t = Mathf.Min(t, (0f - from.x) / dir.x);
            if (dir.y > 1e-4f) t = Mathf.Min(t, (z1 - from.y) / dir.y);
            if (dir.y < -1e-4f) t = Mathf.Min(t, (0f - from.y) / dir.y);
            return t == float.MaxValue ? 0f : Mathf.Max(0f, t);
        }

        float OutBy(Vector3 p)
        {
            float o = 0f;
            if (p.x < 0f) o = Mathf.Max(o, -p.x);
            if (p.z < 0f) o = Mathf.Max(o, -p.z);
            if (p.x > map.Size.x) o = Mathf.Max(o, p.x - map.Size.x);
            if (p.z > map.Size.z) o = Mathf.Max(o, p.z - map.Size.z);
            return o;
        }

        void End(bool told)
        {
            active = false;
            mode = Mode.None;
            RemoveParts();
            target = null; lastAttacker = null; angry = false;
            foot.Clear(); sawFoot.Clear();
            DrillerWorld w = DrillerWorld.Get;
            if (w != null) w.lastSeen = Find.TickManager.TicksGame;
            if (told && w != null && !w.slain)
                Messages.Message("The Driller has gone through. It will be back.", MessageTypeDefOf.NeutralEvent, false);
        }

        // ------------------------------------------------------------------ somewhere to hit it
        void MakeParts()
        {
            RemoveParts();
            StripRanks();
            Deep.Proof();
            PawnKindDef k = DefDatabase<PawnKindDef>.GetNamedSilentFail("OS_Driller");
            if (k == null) { Log.ErrorOnce("[Open Seas] the Driller has no pawn kind (OS_Driller): it cannot be hit.", 81223311); return; }
            for (int i = 0; i < SawAt.Length + BodyAt.Length; i++)
            {
                Pawn p = PawnGenerator.GeneratePawn(k, null);
                DrillerPart dp = p as DrillerPart;
                if (dp != null) dp.onSaw = i < SawAt.Length;
                parts.Add(p);
            }
        }

        static void StripRanks()
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Driller");
            if (d == null || d.comps == null) return;
            d.comps.RemoveAll(cp => cp != null && cp.GetType().Name == "CompProperties_MobRank");
            if (d.inspectorTabs != null) d.inspectorTabs.RemoveAll(t => t != null && t.FullName != null && t.FullName.StartsWith("IsekaiLeveling"));
            if (d.inspectorTabsResolved != null) d.inspectorTabsResolved.RemoveAll(t => t != null && t.GetType().FullName.StartsWith("IsekaiLeveling"));
        }

        void RemoveParts()
        {
            foreach (Pawn p in parts) Discard(p);
            parts.Clear();
        }

        static void Discard(Pawn p)
        {
            if (p == null || p.Destroyed) return;
            if (p.Spawned) p.DeSpawn(DestroyMode.Vanish);
            if (!p.Destroyed) p.Destroy(DestroyMode.Vanish);
        }

        void ClearStrayParts()
        {
            var stray = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned) if (p is DrillerPart) stray.Add(p);
            foreach (Pawn p in stray) Discard(p);
        }

        void PlaceParts(int tick)
        {
            if (parts.Count == 0) return;
            Vector3 sd = SawDir, pos, tan;
            int i = 0;
            for (int k = 0; k < SawAt.Length && i < parts.Count; k++, i++) Place(parts[i], head + sd * SawAt[k]);
            for (int k = 0; k < BodyAt.Length && i < parts.Count; k++, i++) { Spine(BodyAt[k], out pos, out tan); Place(parts[i], pos); }
            bool hostile = mode != Mode.Warn && mode != Mode.None && mode != Mode.Dying;
            for (int k = 0; k < parts.Count; k++)
            {
                Pawn p = parts[k];
                if (p == null || !p.Spawned) continue;
                SetHostile(p, hostile);
                // whatever the sea floor does to things that cannot breathe there is not for it
                if (tick % 120 == 7 && p.health != null && p.health.hediffSet != null && p.health.hediffSet.hediffs.Count > 0) p.health.RemoveAllHediffs();
            }
        }

        void Place(Pawn p, Vector3 v)
        {
            if (p == null || p.Destroyed) return;
            IntVec3 c = new IntVec3(Mathf.FloorToInt(v.x), 0, Mathf.FloorToInt(v.z));
            if (!c.InBounds(map)) { if (p.Spawned) p.DeSpawn(DestroyMode.Vanish); return; }
            if (!p.Spawned) { GenSpawn.Spawn(p, c, map); return; }
            if (p.Position != c)
            {
                if (p.pather != null) p.pather.StopDead();
                p.Position = c;
            }
        }

        static MentalStateDef wrath;

        static void SetHostile(Pawn p, bool on)
        {
            if (p.mindState == null) return;
            if (wrath == null) wrath = DefDatabase<MentalStateDef>.GetNamedSilentFail("OS_LeviathanWrath") ?? MentalStateDefOf.Manhunter;
            bool is_ = p.MentalStateDef == wrath;
            if (on && !is_) p.mindState.mentalStateHandler.TryStartMentalState(wrath, null, true, true, false, null, true, false, false);
            else if (!on && p.MentalState != null) p.MentalState.RecoverFromState();
        }

        // ------------------------------------------------------------------ its shape
        // The point s cells back along the body from the root of the saw, and the way the body faces there.
        public void Spine(float s, out Vector3 pos, out Vector3 tangent)
        {
            if (s < 0f) { tangent = HeadDir; pos = head + tangent * (-s); return; }
            Vector3 prev = head;
            float acc = 0f;
            for (int i = trail.Count - 1; i >= 0; i--)
            {
                Vector3 q = trail[i];
                float seg = (prev - q).magnitude;
                if (seg < 0.0001f) continue;
                if (acc + seg >= s)
                {
                    float t = (s - acc) / seg;
                    pos = Vector3.Lerp(prev, q, t);
                    tangent = (prev - q) / seg;
                    return;
                }
                acc += seg;
                prev = q;
            }
            Vector3 dir = HeadDir;
            tangent = dir;
            pos = prev - dir * (s - acc);
        }

        void Advance()
        {
            if (speed <= 0.0001f) return;
            head += HeadDir * speed;
            if (trail.Count == 0 || (trail[trail.Count - 1] - head).sqrMagnitude > 0.16f) trail.Add(head);
            if (trail.Count > 110) trail.RemoveRange(0, trail.Count - 110);
        }

        void Steer(float want, float maxTurn)
        {
            heading = Mathf.MoveTowardsAngle(heading * Mathf.Rad2Deg, want * Mathf.Rad2Deg, maxTurn * Mathf.Rad2Deg) * Mathf.Deg2Rad;
        }

        void Footprint()
        {
            foot.Clear(); sawFoot.Clear();
            for (float s = 0f; s <= BodyLength; s += 0.5f)
            {
                Vector3 p, t;
                Spine(s, out p, out t);
                Vector3 side = new Vector3(-t.z, 0f, t.x);
                float hw = Mathf.Max(0.3f, DrillerArt.WidthAt(s) * 0.5f - 0.25f);
                for (float k = -hw; k <= hw + 0.01f; k += 0.5f)
                {
                    Vector3 q = p + side * k;
                    var c = new IntVec3(Mathf.FloorToInt(q.x), 0, Mathf.FloorToInt(q.z));
                    if (c.InBounds(map)) foot.Add(c);
                }
            }
            Vector3 sd = SawDir, ss = new Vector3(-sd.z, 0f, sd.x);
            for (float s = 0f; s <= SawLen; s += 0.5f)
            {
                float hw = DrillerArt.BladeHalf(-s) + DrillerArt.TeethOut * 0.75f;
                for (float k = -hw; k <= hw + 0.01f; k += 0.5f)
                {
                    Vector3 q = head + sd * s + ss * k;
                    var c = new IntVec3(Mathf.FloorToInt(q.x), 0, Mathf.FloorToInt(q.z));
                    if (c.InBounds(map)) sawFoot.Add(c);
                }
            }
        }

        // ------------------------------------------------------------------ what it does
        void Set(Mode m) { mode = m; modeTick = 0; }

        void Step(int tick)
        {
            modeTick++;
            DrillerWorld w = DrillerWorld.Get;
            saw = Mathf.MoveTowards(saw, sawTarget, 0.02f);
            switch (mode)
            {
                case Mode.Warn:
                    sawTarget = 0.5f; speed = 0f;
                    if (modeTick % 90 == 1) { Deep.Shake(map, 1.1f); Deep.Play(map, "OS_Driller_Rev"); }
                    if (modeTick >= WarnTicks) { Set(Mode.Bore); Deep.Play(map, "OS_Driller_Roar"); Deep.Shake(map, 2.2f); }
                    break;

                case Mode.Bore:
                    sawTarget = 0.85f;
                    sweep = Mathf.MoveTowards(sweep, 0.16f * Mathf.Sin(tick / 9f), 0.03f);          // it works the saw from side to side as it goes
                    Steer(Mathf.Atan2(goal.z - head.z, goal.x - head.x) + 0.05f * Mathf.Sin(tick / 110f), 0.012f);
                    speed = Mathf.MoveTowards(speed, BoreSpeed, 0.002f);
                    Advance();
                    if (angry && tick < fightEnd && Retarget()) { Set(Mode.Hunt); break; }
                    if ((goal - head).sqrMagnitude < 16f || OutBy(head) > BodyLength + SawLen + 30f) End(true);
                    break;

                case Mode.Hunt:
                {
                    sawTarget = 0.8f;
                    sweep = Mathf.MoveTowards(sweep, 0f, 0.03f);
                    if (tick > fightEnd || (!ValidTarget(target) && !Retarget())) { Calm(); break; }
                    Vector3 to = target.DrawPos - head; to.y = 0f;
                    float dist = to.magnitude, want = Mathf.Atan2(to.z, to.x);
                    Steer(want, Frenzy ? 0.04f : 0.03f);
                    speed = Mathf.MoveTowards(speed, dist < 5f ? 0.03f : 0.1f, 0.004f);
                    Advance();
                    float off = Mathf.Abs(Mathf.DeltaAngle(heading * Mathf.Rad2Deg, want * Mathf.Rad2Deg));
                    if (tick >= nextAttack)
                    {
                        if (dist < SawLen + 3.5f && off < 115f)
                        {
                            sweepSide = Mathf.DeltaAngle(heading * Mathf.Rad2Deg, want * Mathf.Rad2Deg) >= 0f ? 1 : -1;
                            Set(Mode.SweepWind);
                            Deep.Play(map, "OS_Driller_Rev");
                        }
                        else if (off < 16f && dist > 8f && dist < 50f)
                        {
                            chargeDir = to / Mathf.Max(0.01f, dist);
                            chargeLeft = Mathf.Min(dist + 13f, 52f);
                            chargesLeft = Frenzy ? 1 : 0;
                            Set(Mode.Aim);
                            Deep.Play(map, "OS_Driller_Rev");
                        }
                    }
                    break;
                }

                case Mode.Aim:
                {
                    sawTarget = 1f;
                    sweep = Mathf.MoveTowards(sweep, 0f, 0.05f);
                    speed = Mathf.MoveTowards(speed, 0f, 0.01f);
                    int wind = Frenzy ? 48 : 72;
                    if (modeTick < wind / 2 && ValidTarget(target))
                    {
                        Vector3 to = target.DrawPos - head; to.y = 0f;
                        if (to.sqrMagnitude > 1f) { chargeDir = to.normalized; chargeLeft = Mathf.Min(to.magnitude + 13f, 52f); }
                    }
                    Steer(Mathf.Atan2(chargeDir.z, chargeDir.x), 0.06f);
                    Advance();
                    if (modeTick % 12 == 0) Deep.Shake(map, 0.5f);
                    if (modeTick >= wind)
                    {
                        heading = Mathf.Atan2(chargeDir.z, chargeDir.x);
                        Set(Mode.Charge);
                        Deep.Play(map, "OS_Driller_Roar"); Deep.Shake(map, 2.6f);
                    }
                    break;
                }

                case Mode.Charge:
                    sawTarget = 1f; saw = 1f;
                    speed = Mathf.MoveTowards(speed, ChargeSpeed, 0.05f);
                    Advance();
                    chargeLeft -= speed;
                    if (modeTick % 5 == 0) Deep.Shake(map, 0.7f);
                    if (chargeLeft <= 0f || OutBy(head) > SawLen + 6f)
                    {
                        if (chargesLeft > 0 && ValidTarget(target) && OutBy(head) < 1f) { chargesLeft--; nextAttack = tick; Set(Mode.Hunt); }
                        else Set(Mode.Recover);
                    }
                    break;

                case Mode.SweepWind:
                    sawTarget = 1f;
                    speed = Mathf.MoveTowards(speed, 0.015f, 0.006f);
                    Advance();
                    sweep = Mathf.MoveTowards(sweep, -sweepSide * 1.0f, 0.04f);
                    if (modeTick >= (Frenzy ? 30 : 44)) { Set(Mode.Sweep); Deep.Play(map, "OS_Driller_Saw"); }
                    break;

                case Mode.Sweep:
                {
                    saw = 1f;
                    float before = sweep;
                    sweep = Mathf.MoveTowards(sweep, sweepSide * 1.0f, 0.17f);
                    SweepHits(before, sweep, tick);
                    if (Mathf.Abs(sweep - sweepSide * 1.0f) < 0.001f) { Deep.Shake(map, 1.6f); Set(Mode.Recover); }
                    break;
                }

                case Mode.Recover:
                    sawTarget = 0.6f;
                    sweep = Mathf.MoveTowards(sweep, 0f, 0.035f);
                    speed = Mathf.MoveTowards(speed, 0.045f, 0.01f);
                    Advance();
                    if (modeTick >= (Frenzy ? 34 : 62))
                    {
                        nextAttack = tick + Rand.RangeInclusive(30, Frenzy ? 70 : 130);
                        if (angry && tick < fightEnd) Set(Mode.Hunt); else Calm();
                    }
                    break;

                case Mode.Dying:
                    sawTarget = 0f;
                    speed = Mathf.MoveTowards(speed, 0f, 0.004f);
                    heading += Mathf.Sin(modeTick * 0.45f) * 0.03f * Mathf.Clamp01(1f - modeTick / 200f);
                    sweep = 0.5f * Mathf.Sin(modeTick * 0.3f) * Mathf.Clamp01(1f - modeTick / 200f);
                    Advance();
                    if (modeTick % 8 == 0)
                    {
                        Vector3 p, t;
                        Spine(Rand.Range(0f, BodyLength), out p, out t);
                        Deep.Blood(p, map, 2.4f, 2); Deep.Bubbles(p, map, 2f, 5);
                    }
                    if (modeTick % 40 == 5) Deep.Shake(map, 1.2f);
                    if (modeTick >= 220) Slain();
                    break;
            }
            if (active && mode != Mode.Dying && w != null && w.hp <= 0f)
            {
                Set(Mode.Dying);
                Deep.Play(map, "OS_Driller_Death");
                Deep.Shake(map, 3f);
            }
        }

        void Calm()
        {
            angry = false; target = null; hurtSince = 0f;
            Set(Mode.Bore);
        }

        bool ValidTarget(Thing t)
        {
            if (t == null || t.Destroyed || !t.Spawned || t.Map != map || t is DrillerPart) return false;
            Pawn p = t as Pawn;
            if (p != null && (p.Dead || p.Downed)) return false;
            if (p == null && !(t is Building)) return false;
            return t.Position.InBounds(map);
        }

        bool Retarget()
        {
            if (ValidTarget(lastAttacker)) { target = lastAttacker; return true; }
            Thing best = null;
            float bd = 70f * 70f;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (p.Faction != Faction.OfPlayer || !ValidTarget(p)) continue;
                float d = (p.DrawPos - head).sqrMagnitude;
                if (d < bd) { bd = d; best = p; }
            }
            target = best;
            return best != null;
        }

        public void TakeHit(DamageInfo dinfo, DrillerPart part)
        {
            if (!active || mode == Mode.Dying || mode == Mode.Warn || mode == Mode.None) return;
            if (Deep.Great(dinfo.Instigator)) return;
            if (dinfo.Def == null || !dinfo.Def.harmsHealth) return;
            DrillerWorld w = DrillerWorld.Get;
            if (w == null) return;
            float amt = dinfo.Amount;
            if (amt <= 0f) return;
            float armor = 0f;
            if (dinfo.Def.armorCategory == DamageArmorCategoryDefOf.Sharp) armor = 0.5f;
            else if (dinfo.Def.armorCategory != null && dinfo.Def.armorCategory.defName == "Blunt") armor = 0.4f;
            else if (dinfo.Def.armorCategory != null && dinfo.Def.armorCategory.defName == "Heat") armor = 0.5f;
            amt *= 1f - 0.75f * Mathf.Max(0f, armor - dinfo.ArmorPenetrationInt);
            if (part != null && part.onSaw) amt *= 0.5f;
            w.hp -= amt;
            hurtSince += amt;
            int tick = Find.TickManager.TicksGame;
            Thing by = dinfo.Instigator;
            if (by != null && by.Spawned && by.Map == map && !(by is DrillerPart)) lastAttacker = by;
            if (part != null && part.Spawned && Rand.Chance(0.35f)) Deep.Blood(part.DrawPos, map, 0.9f, 1);
            if (!angry && hurtSince > Driller.MaxHp * 0.03f)
            {
                angry = true;
                fightStart = tick;
                fightEnd = tick + 3600;
                nextAttack = tick + 50;
                if (ValidTarget(lastAttacker)) target = lastAttacker;
                if (mode == Mode.Bore) Set(Mode.Hunt);
                Deep.Play(map, "OS_Driller_Roar");
                Messages.Message("The Driller turns on what hurt it.", new LookTargets(head.ToIntVec3(), map), MessageTypeDefOf.ThreatBig, false);
            }
            else if (angry) fightEnd = Mathf.Min(fightStart + 10800, Mathf.Max(fightEnd, tick + 1500));       // it stays while it is being hurt, but not for ever
        }

        // Everything under the saw and under the body, a few times a second.
        void Chew(int tick)
        {
            if (mode == Mode.Warn || mode == Mode.None) return;
            smashed = 0;
            bool running = saw > 0.3f && mode != Mode.Dying;
            if (running) foreach (IntVec3 c in sawFoot) Bite(c, true, tick);
            foreach (IntVec3 c in foot) if (!sawFoot.Contains(c)) Bite(c, false, tick);
            if (smashed > 0 && tick - lastGrind > 28)
            {
                lastGrind = tick;
                Deep.Play(map, "OS_Driller_Saw");
                Deep.Shake(map, Mathf.Min(1.5f, 0.4f + smashed * 0.1f));
            }
        }

        void Bite(IntVec3 c, bool sawing, int tick)
        {
            List<Thing> l = c.GetThingList(map);
            if (l.Count == 0) return;
            tmp.Clear(); tmp.AddRange(l);
            for (int i = 0; i < tmp.Count; i++)
            {
                Thing t = tmp[i];
                if (t == null || t.Destroyed || !t.Spawned || Deep.Great(t)) continue;
                Pawn p = t as Pawn;
                if (p != null)
                {
                    if (sawing) Saw(p, tick, false);
                    else if (speed > 0.03f) Shoulder(p, tick);
                    continue;
                }
                Building b = t as Building;
                if (b != null)
                {
                    if (!b.def.destroyable || b is MapPortal) continue;
                    if (!(b.def.passability != Traversability.Standable || b.def.fillPercent >= 0.2f || b.def.IsEdifice())) continue;
                    Vector3 at = b.DrawPos;
                    try { b.Destroy(DestroyMode.KillFinalize); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the Driller could not break " + b.def.defName + ": " + e.Message, 81223312); continue; }
                    smashed++;
                    Deep.Sparks(at, map, 0.6f, sawing ? 7 : 2);
                    if (Rand.Chance(0.5f)) Deep.Silt(at, map, 1.3f, 1);
                    continue;
                }
                Plant pl = t as Plant;
                if (pl != null && (sawing || pl.def.passability != Traversability.Standable)) { pl.Destroy(DestroyMode.KillFinalize); continue; }
            }
        }

        static HediffDef tornDef; static bool tornLooked;

        public static void Tear(Pawn p)
        {
            if (!tornLooked) { tornLooked = true; tornDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_SawTorn"); }
            if (tornDef == null || p == null || p.Dead || p.health == null) return;
            if (p.RaceProps == null || !p.RaceProps.IsFlesh) return;
            if (p.health.hediffSet.GetFirstHediffOfDef(tornDef, false) == null) p.health.AddHediff(tornDef, null, null, null);
        }

        void Saw(Pawn p, int tick, bool always)
        {
            int next;
            if (Ripsaw.Boring(p)) return;                 // nothing touches the bearer of its own saw mid-run
            if (!always && hitAt.TryGetValue(p.thingIDNumber, out next) && tick < next) return;
            hitAt[p.thingIDNumber] = tick + 30;
            if (p.Dead) return;
            Thing by = parts.Count > 0 ? parts[0] : null;
            Vector3 at = p.DrawPos;
            Deep.Blood(at, map, 1.5f, 3);
            Deep.Bubbles(at, map, 1f, 4);
            // fish and the like are simply cut in two
            if (p.RaceProps != null && !p.RaceProps.Humanlike && p.Faction != Faction.OfPlayer && p.BodySize < 2.6f && !Mover.IsVehicle(p))
            {
                p.TakeDamage(new DamageInfo(DamageDefOf.Cut, 400f, 2f, -1f, by));
                return;
            }
            p.TakeDamage(new DamageInfo(DamageDefOf.Cut, Rand.Range(13f, 19f), 0.7f, -1f, by));
            if (!p.Dead && p.Spawned) p.TakeDamage(new DamageInfo(DamageDefOf.Cut, Rand.Range(7f, 11f), 0.7f, -1f, by));
            if (p.Dead || !p.Spawned) return;
            Tear(p);
            ThrowAside(p, 4);
            if (p.Spawned && p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(50, by, false, true, false);
        }

        // The body shoulders aside what the saw missed.
        void Shoulder(Pawn p, int tick)
        {
            int next;
            if (Ripsaw.Boring(p)) return;
            if (hitAt.TryGetValue(p.thingIDNumber, out next) && tick < next) return;
            hitAt[p.thingIDNumber] = tick + 45;
            if (p.Dead) return;
            Thing by = parts.Count > 0 ? parts[parts.Count - 1] : null;
            p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(6f, 10f), 0.2f, -1f, by));
            if (!p.Dead && p.Spawned) ThrowAside(p, 5);
        }

        // Out of its way: to the nearer side, the first cell it does not cover that the pawn can stand in.
        void ThrowAside(Pawn p, int far)
        {
            if (Mover.IsVehicle(p)) return;
            Vector3 d = HeadDir, side = new Vector3(-d.z, 0f, d.x);
            Vector3 rel = p.DrawPos - head;
            float sgn = Vector3.Dot(rel, side) >= 0f ? 1f : -1f;
            for (int pass = 0; pass < 2; pass++)
            {
                for (int k = 1; k <= far + 4; k++)
                {
                    Vector3 q = p.DrawPos + side * (sgn * k);
                    IntVec3 c = new IntVec3(Mathf.FloorToInt(q.x), 0, Mathf.FloorToInt(q.z));
                    if (!c.InBounds(map) || foot.Contains(c) || sawFoot.Contains(c)) continue;
                    if (Mover.Teleport(p, c)) return;
                }
                sgn = -sgn;
            }
        }

        // The saw swung across what is in front of it.
        void SweepHits(float a0, float a1, int tick)
        {
            float lo = Mathf.Min(a0, a1) - 0.1f, hi = Mathf.Max(a0, a1) + 0.1f;
            IntVec3 hc = head.ToIntVec3();
            float reach = SawLen + 1.2f;
            int n = GenRadial.NumCellsInRadius(reach);
            for (int i = 0; i < n; i++)
            {
                IntVec3 c = hc + GenRadial.RadialPattern[i];
                if (!c.InBounds(map)) continue;
                Vector3 to = c.ToVector3Shifted() - head; to.y = 0f;
                if (to.sqrMagnitude < 0.8f) continue;
                float rel = Mathf.DeltaAngle(heading * Mathf.Rad2Deg, Mathf.Atan2(to.z, to.x) * Mathf.Rad2Deg) * Mathf.Deg2Rad;
                if (rel < lo || rel > hi) continue;
                Bite(c, true, tick);
                if (Rand.Chance(0.12f)) Deep.Silt(c.ToVector3Shifted(), map, 1.2f, 1);
            }
        }

        void Noise(int tick)
        {
            if (mode == Mode.Warn)
            {
                // the rock at the edge comes apart before it does
                if (tick % 7 == 0)
                {
                    Vector3 d = HeadDir, at = head + d * (SawLen + 2f + Rand.Range(0f, 5f)) + new Vector3(-d.z, 0f, d.x) * Rand.Range(-3f, 3f);
                    if (at.ToIntVec3().InBounds(map)) { Deep.Silt(at, map, 1.6f, 1); if (Rand.Chance(0.4f)) Deep.Bubbles(at, map, 1.5f, 3); }
                }
                return;
            }
            if (tick % 5 == 0 && speed > 0.02f)
            {
                Vector3 p, t;
                Spine(Rand.Range(2f, BodyLength), out p, out t);
                Vector3 side = new Vector3(-t.z, 0f, t.x);
                Deep.Bubbles(p + side * Rand.Range(-3f, 3f), map, 0.8f, 2);
                Vector3 tip = head + SawDir * Rand.Range(1f, SawLen);
                if (saw > 0.5f && Rand.Chance(0.5f)) Deep.Silt(tip, map, 1.1f, 1);
                if (mode == Mode.Charge) { Deep.Silt(head - HeadDir * Rand.Range(2f, 14f) + side * Rand.Range(-3.5f, 3.5f), map, 2f, 1); Deep.Bubbles(tip, map, 1.5f, 3); }
            }
            if (tick % 420 == 77 && (mode == Mode.Bore || mode == Mode.Hunt)) Deep.Play(map, "OS_Driller_Call");
        }

        void Slain()
        {
            DrillerWorld w = DrillerWorld.Get;
            if (w != null) { w.slain = true; w.hp = 0f; }
            Vector3 p, t;
            Spine(3f, out p, out t);
            IntVec3 at = new IntVec3(Mathf.Clamp(Mathf.FloorToInt(p.x), 2, map.Size.x - 3), 0, Mathf.Clamp(Mathf.FloorToInt(p.z), 2, map.Size.z - 3));
            IntVec3 open;
            if (CellFinder.TryFindRandomCellNear(at, map, 12, delegate(IntVec3 c) { return c.Standable(map) && !c.Fogged(map); }, out open, -1)) at = open;
            // its carcass, where it lies: what can be carried away stays in it until it is carved or broken open
            Vector3 headP, tailP, tanP;
            Spine(0f, out headP, out tanP); Spine(DrillerArt.Total, out tailP, out tanP);
            IntVec3 lieAt; float lieHeading;
            Carcass.Lie(headP, tailP, out lieAt, out lieHeading);
            End(false);
            LeviathanCarcass body = Carcass.Open(map, lieAt, "Driller", lieHeading, false);
            if (body != null) at = body.Position;
            var dropped = new List<Thing>();
            string list = "";
            Drop("OS_DrillerSaw", 1, at, dropped, ref list);
            Drop("OS_DrillerTooth", Rand.RangeInclusive(14, 20), at, dropped, ref list);
            Find.LetterStack.ReceiveLetter("The Driller is dead",
                "The saw has stopped. The Driller lies across the sea floor it spent its life going through, and it will not go through it again: this place is yours now.\n\nWhat can be carried away:"
                + list + "\n\nThe saw is as long as two people and still has every tooth. With enough of the Beachcomber's chitin to make a grip and a guard, and some components to drive it, a smith could make something of it." + Carcass.Note,
                LetterDefOf.PositiveEvent, dropped.Count > 0 ? new LookTargets(dropped) : new LookTargets(at, map));
            Carcass.Close();
        }

        void Drop(string defName, int count, IntVec3 at, List<Thing> dropped, ref string list)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (d == null) return;
            int left = count;
            while (left > 0)
            {
                Thing t = ThingMaker.MakeThing(d);
                t.stackCount = Mathf.Min(left, d.stackLimit);
                left -= t.stackCount;
                Thing placed;
                if (Carcass.Place(t, at, map, out placed) && placed != null)
                {
                    if (!(placed is LeviathanCarcass)) placed.SetForbidden(false, false);
                    if (!dropped.Contains(placed)) dropped.Add(placed);
                }
            }
            list += "\n  - " + (count > 1 ? count + "x " : "") + d.label;
        }

        public override void MapComponentUpdate()
        {
            if (!active || Find.CurrentMap != map) return;
            try { DrillerDraw.Draw(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the Driller: " + e, 81223313); }
        }

        // ------------------------------------------------------------------ dev
        public void DevAnger()
        {
            if (!active) return;
            if (mode == Mode.Warn) Set(Mode.Bore);
            angry = true; fightStart = Find.TickManager.TicksGame; fightEnd = fightStart + 5400; nextAttack = fightStart + 30;
            hurtSince = Driller.MaxHp;
            if (Retarget()) Set(Mode.Hunt);
        }
    }

    public static class DrillerDebug
    {
        [DebugAction("Open Seas", "Driller: bring it through here", false, false, false, false, false, 0, false, actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Summon()
        {
            Map map = Find.CurrentMap;
            DrillerSea s = DrillerSea.For(map);
            if (s == null) return;
            if (!Deep.Is(map)) Messages.Message("The Driller lives under the sea: this map is not a sea floor. It is brought here anyway, for testing.", MessageTypeDefOf.NeutralEvent, false);
            if (s.active) { Messages.Message("The Driller is already here.", MessageTypeDefOf.RejectInput, false); return; }
            s.Arrive(UI.MouseCell());
        }

        [DebugAction("Open Seas", "Driller: make it turn and fight", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Anger() { DrillerSea s = DrillerSea.For(Find.CurrentMap); if (s != null) s.DevAnger(); }

        [DebugAction("Open Seas", "Driller: bring it to 5% health", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Weaken() { DrillerWorld w = DrillerWorld.Get; if (w != null) w.hp = Driller.MaxHp * 0.05f; }

        [DebugAction("Open Seas", "Driller: forget it was killed", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Forget() { DrillerWorld w = DrillerWorld.Get; if (w != null) { w.slain = false; w.hp = Driller.MaxHp; w.lastSeen = -999999; } }
    }
}
