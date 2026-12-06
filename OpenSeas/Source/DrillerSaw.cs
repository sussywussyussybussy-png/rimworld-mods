// The ripsaw: the Driller's saw, given a grip of Beachcomber chitin and something to drive it.
// In the hand it is a heavy cutting weapon. Whoever holds it also has one command, "Bore": pick a direction and the
// bearer goes that way behind the running saw, eight cells, cutting a way two cells wide.
//   - Rock is mined, not just broken: ore and stone come out as they would for a miner (and it counts as mining).
//   - Walls and anything else solid take a very heavy blow each. What breaks is gone; at the first thing in the
//     bearer's own lane that does not break, the run stops there. It can be given again at once: there is no wait.
//   - Enemies and wild things in the way are sawn open (they bleed as the Driller's victims do). Friends are not
//     touched.
//   - Nothing can hurt the bearer while the run lasts.
// The command stays up after each run, so it can be given again and again; right-click puts it away.
// The order is a button on the bearer, never a right-click on the ground.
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
    public class CompProperties_Ripsaw : CompProperties
    {
        public int reach = 8;
        public float wallDamage = 650f;
        public float fleshDamage = 26f;
        public CompProperties_Ripsaw() { compClass = typeof(CompRipsaw); }
    }

    public class CompRipsaw : ThingComp
    {
        public CompProperties_Ripsaw Props { get { return (CompProperties_Ripsaw)props; } }
    }

    public static class Ripsaw
    {
        public const string JobName = "OS_SawBore";
        static JobDef jobDef;
        static Pawn reaim; static int reaimFrame;
        static readonly List<IntVec3> strip = new List<IntVec3>();

        public class Run { public Pawn pawn; public Map map; public Vector3 from; public IntVec3 fwd, side; public float born, ended = -1f; public Vector3 last; }
        public static readonly List<Run> runs = new List<Run>();
        static Material discMat, discGlow, trailMat;

        public static JobDef Job { get { if (jobDef == null) jobDef = DefDatabase<JobDef>.GetNamedSilentFail(JobName); return jobDef; } }

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                h.Patch(AccessTools.Method(typeof(Pawn), "GetGizmos"), null, new HarmonyMethod(typeof(Ripsaw), "Gizmos_Post"));
                h.Patch(AccessTools.Method(typeof(Pawn), "PreApplyDamage"), null, new HarmonyMethod(typeof(Ripsaw), "Untouchable_Post"));
                notes.Add("ripsaw: on");
            }
            catch (Exception e) { Log.Error("[Open Seas] the ripsaw: " + e); notes.Add("ripsaw: FAILED"); }
        }

        public static CompRipsaw SawOf(Pawn p)
        {
            if (p == null || p.equipment == null || p.equipment.Primary == null) return null;
            return p.equipment.Primary.TryGetComp<CompRipsaw>();
        }

        public static bool Boring(Pawn p) { return p != null && p.jobs != null && p.jobs.curDriver is JobDriver_SawBore; }

        // Nothing reaches the bearer while the saw is carrying them through.
        static void Untouchable_Post(Pawn __instance, ref bool absorbed)
        {
            if (!absorbed && Boring(__instance)) absorbed = true;
        }

        static IEnumerable<Gizmo> Gizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            Command c = null;
            try { c = ButtonFor(__instance); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the ripsaw's button: " + e, 81223320); }
            if (c != null) yield return c;
        }

        static Command ButtonFor(Pawn p)
        {
            if (p == null || !p.Spawned || p.Faction != Faction.OfPlayer || !p.IsColonistPlayerControlled) return null;
            CompRipsaw saw = SawOf(p);
            if (saw == null) return null;
            var cmd = new Command_Action
            {
                defaultLabel = "Bore",
                defaultDesc = "Pick a direction, straight or diagonal (eight ways). " + p.LabelShort + " goes that way behind the running saw, " + saw.Props.reach + " cells, cutting a way two cells wide: rock is mined (ore and stone come out as they would for a miner), walls and anything else solid take a very heavy blow, enemies in the way are sawn open. The run stops at the first thing in its lane that does not break.\n\nNothing can hurt " + p.LabelShort + " during the run, and it can be given again at once. The command stays up until you right-click.",
                icon = saw.parent.def.uiIcon,
                action = delegate { Aim(p); }
            };
            if (p.Downed) cmd.Disable(p.LabelShort + " cannot stand.");
            else if (p.WorkTagIsDisabled(WorkTags.Violent) && p.WorkTagIsDisabled(WorkTags.Mining)) cmd.Disable(p.LabelShort + " will neither fight nor mine.");
            return cmd;
        }

        // The eight cells ahead in the pawn's own lane and the eight beside them, toward where the mouse is. The way
        // forward is one of eight, picked from the mouse direction in 45 degree sectors. On a diagonal there is no
        // second lane (side is zero): the cells either side of each diagonal step are cut instead.
        static void Lanes(IntVec3 from, IntVec3 to, out IntVec3 fwd, out IntVec3 side)
        {
            IntVec3 d = to - from;
            int ax = Mathf.Abs(d.x), az = Mathf.Abs(d.z);
            // tan(22.5 degrees) is 0.4142: past that off either axis, the direction is nearer a diagonal
            if (Mathf.Min(ax, az) > Mathf.Max(ax, az) * 0.41421356f) { fwd = new IntVec3(d.x >= 0 ? 1 : -1, 0, d.z >= 0 ? 1 : -1); side = IntVec3.Zero; return; }
            if (Mathf.Abs(d.x) >= Mathf.Abs(d.z)) { fwd = new IntVec3(d.x >= 0 ? 1 : -1, 0, 0); side = new IntVec3(0, 0, d.z >= 0 ? 1 : -1); }
            else { fwd = new IntVec3(0, 0, d.z >= 0 ? 1 : -1); side = new IntVec3(d.x >= 0 ? 1 : -1, 0, 0); }
        }

        // The way forward and the side of the second lane, as one number a job can carry.
        // Codes 0 to 7 are the four cardinal ways with the side of the second lane, as they always were, so old
        // saves read the same. Codes 8 to 11 are the diagonals.
        public static int Encode(IntVec3 fwd, IntVec3 side)
        {
            if (Diagonal(fwd)) return 8 + (fwd.x > 0 ? 0 : 2) + (fwd.z > 0 ? 0 : 1);
            int d = fwd.x > 0 ? 0 : fwd.x < 0 ? 1 : fwd.z > 0 ? 2 : 3;
            return d * 2 + ((side.x + side.z) < 0 ? 1 : 0);
        }

        public static void Decode(int code, out IntVec3 fwd, out IntVec3 side)
        {
            if (code >= 8 && code <= 11)
            {
                int k = code - 8;
                fwd = new IntVec3(k < 2 ? 1 : -1, 0, (k & 1) == 0 ? 1 : -1);
                side = IntVec3.Zero;
                return;
            }
            int d = Mathf.Clamp(code / 2, 0, 3), sgn = (code & 1) == 1 ? -1 : 1;
            if (d < 2) { fwd = new IntVec3(d == 0 ? 1 : -1, 0, 0); side = new IntVec3(0, 0, sgn); }
            else { fwd = new IntVec3(0, 0, d == 2 ? 1 : -1); side = new IntVec3(sgn, 0, 0); }
        }

        public static bool Diagonal(IntVec3 fwd) { return fwd.x != 0 && fwd.z != 0; }

        // The way the bearer faces on a run. A pawn has only four facings, so on a diagonal it faces east or west.
        public static Rot4 Face(IntVec3 fwd)
        {
            if (fwd.x > 0) return Rot4.East;
            if (fwd.x < 0) return Rot4.West;
            return fwd.z < 0 ? Rot4.South : Rot4.North;
        }

        // The cells one step of a run cuts, from where the bearer stands: the cell ahead first, then the second lane,
        // or on a diagonal the two cells either side of the step, so the corridor has no gaps at the corners.
        public static void StepCells(IntVec3 pos, IntVec3 fwd, IntVec3 side, out IntVec3 a, out IntVec3 b, out IntVec3 c, out bool three)
        {
            a = pos + fwd;
            if (Diagonal(fwd))
            {
                b = new IntVec3(pos.x + fwd.x, 0, pos.z);
                c = new IntVec3(pos.x, 0, pos.z + fwd.z);
                three = true;
                return;
            }
            b = a + side;
            c = b;
            three = false;
        }

        static void Aim(Pawn p)
        {
            CompRipsaw saw = SawOf(p);
            if (saw == null || !p.Spawned) return;
            var tp = new TargetingParameters { canTargetLocations = true, canTargetPawns = true, canTargetBuildings = true, canTargetItems = true, canTargetSelf = false, mapObjectTargetsMustBeAutoAttackable = false };
            Find.Targeter.BeginTargeting(tp,
                delegate(LocalTargetInfo t) { Order(p, t.Cell); reaim = p; reaimFrame = Time.frameCount + 1; },
                null,
                delegate(LocalTargetInfo t) { return t.IsValid && p.Spawned && t.Cell != p.Position && t.Cell.InBounds(p.Map); },
                null, null, saw.parent.def.uiIcon, true, null,
                delegate(LocalTargetInfo t)
                {
                    if (!t.IsValid || !p.Spawned || t.Cell == p.Position) return;
                    IntVec3 fwd, side;
                    // while a run is under way the next one is shown from where this one will end
                    IntVec3 from = Boring(p) ? ((JobDriver_SawBore)p.jobs.curDriver).EndCell : p.Position;
                    Lanes(from, t.Cell, out fwd, out side);
                    strip.Clear();
                    for (int k = 1; k <= saw.Props.reach; k++)
                    {
                        IntVec3 a, b, c;
                        bool three;
                        StepCells(from + fwd * (k - 1), fwd, side, out a, out b, out c, out three);
                        if (a.InBounds(p.Map)) strip.Add(a);
                        if (b.InBounds(p.Map)) strip.Add(b);
                        if (three && c.InBounds(p.Map)) strip.Add(c);
                    }
                    if (strip.Count > 0) GenDraw.DrawFieldEdges(strip, 2900);
                });
        }

        static void Order(Pawn p, IntVec3 at)
        {
            CompRipsaw saw = SawOf(p);
            if (saw == null || !p.Spawned || Job == null || p.Downed) return;
            bool busy = Boring(p);
            IntVec3 from = busy ? ((JobDriver_SawBore)p.jobs.curDriver).EndCell : p.Position;
            if (at == from) return;
            IntVec3 fwd, side;
            Lanes(from, at, out fwd, out side);
            IntVec3 far = from + fwd * saw.Props.reach;
            far = new IntVec3(Mathf.Clamp(far.x, 0, p.Map.Size.x - 1), 0, Mathf.Clamp(far.z, 0, p.Map.Size.z - 1));
            Job j = JobMaker.MakeJob(Job, new LocalTargetInfo(far));
            j.count = Encode(fwd, side);
            j.playerForced = true;
            p.jobs.TryTakeOrderedJob(j, JobTag.Misc, busy);
        }

        // Each frame, for the map on screen (DeepFx calls this): put the command back up after a run was ordered, and
        // draw the runs.
        public static void Update(Map map)
        {
            if (reaim != null && Time.frameCount >= reaimFrame)
            {
                Pawn p = reaim; reaim = null;
                try
                {
                    if (!Find.Targeter.IsTargeting && p.Spawned && !p.Dead && !p.Downed && Find.Selector.IsSelected(p) && SawOf(p) != null) Aim(p);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the ripsaw's command: " + e, 81223321); }
            }
            if (runs.Count == 0) return;
            try { Draw(map); }
            catch (Exception e) { runs.Clear(); Log.ErrorOnce("[Open Seas] drawing the ripsaw: " + e, 81223322); }
        }

        public static Run Begin(Pawn p, IntVec3 fwd, IntVec3 side)
        {
            var r = new Run { pawn = p, map = p.Map, from = p.DrawPos, fwd = fwd, side = side, born = Time.realtimeSinceStartup, last = p.DrawPos };
            runs.Add(r);
            if (runs.Count > 24) runs.RemoveAt(0);
            return r;
        }

        static void Draw(Map map)
        {
            Ensure();
            float time = Time.realtimeSinceStartup;
            float y = AltitudeLayer.MoteOverhead.AltitudeFor();
            for (int i = runs.Count - 1; i >= 0; i--)
            {
                Run r = runs[i];
                bool live = r.ended < 0f && r.pawn != null && r.pawn.Spawned && r.pawn.Map == r.map && Boring(r.pawn);
                if (!live && r.ended < 0f) r.ended = time;
                float fade = live ? 1f : 1f - (time - r.ended) / 0.45f;
                if (fade <= 0f || time - r.born > 20f) { runs.RemoveAt(i); continue; }
                if (r.map != map) continue;
                if (live) r.last = r.pawn.DrawPos;
                // on a diagonal the way forward is made one long, and the cut is centred on the bearer's own line
                bool diag = Diagonal(r.fwd);
                Vector3 f = r.fwd.ToVector3().normalized, s = diag ? Vector3.zero : r.side.ToVector3();
                Vector3 mid = (r.from + r.last) * 0.5f + s * 0.5f;
                float len = Mathf.Abs(Vector3.Dot(r.last - r.from, f)) + 1.6f;
                // the way cut, still glowing
                trailMat.color = new Color(1f, 0.8f, 0.5f, 0.55f * fade);
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(mid.x, y, mid.z), Quaternion.LookRotation(f), new Vector3(diag ? 2.7f : 2.3f, 1f, len)), trailMat, 0);
                if (!live) continue;
                // the saw itself: across both lanes, ahead of the bearer, a blur
                Vector3 at = r.last + f * 0.95f + s * 0.5f;
                float spin = time * 2300f;
                float size = 2.7f + 0.12f * Mathf.Sin(time * 70f);
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y + 0.01f, at.z), Quaternion.AngleAxis(spin, Vector3.up), new Vector3(size, 1f, size)), discMat, 0);
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y + 0.012f, at.z), Quaternion.AngleAxis(-spin * 0.61f, Vector3.up), new Vector3(size * 1.25f, 1f, size * 1.25f)), discGlow, 0);
                if (Find.TickManager.Paused) continue;
                Deep.Sparks(at + f * 0.6f, map, 1.6f, 3);
            }
        }

        static void Ensure()
        {
            if (discMat != null) return;
            const int S = 128;
            var px = new Color32[S * S];
            var gl = new Color32[S * S];
            for (int yy = 0; yy < S; yy++)
                for (int xx = 0; xx < S; xx++)
                {
                    float dx = (xx + 0.5f) / S * 2f - 1f, dy = (yy + 0.5f) / S * 2f - 1f, d = Mathf.Sqrt(dx * dx + dy * dy), ang = Mathf.Atan2(dy, dx);
                    // a toothed wheel: eighteen hooked teeth round a bone disc with a rusted hub
                    float tooth = Mathf.Repeat(ang * 18f / (Mathf.PI * 2f) + d * 1.4f, 1f);
                    float rim = 0.74f + 0.2f * (1f - tooth);
                    float a = Mathf.Clamp01((rim - d) * 22f);
                    float hub = Mathf.Clamp01((0.2f - d) * 20f), ring = Mathf.Exp(-(d - 0.5f) * (d - 0.5f) / 0.004f);
                    float shade = 0.7f + 0.3f * Mathf.Sin(ang * 3f + d * 9f);
                    Color c = Color.Lerp(new Color(0.84f, 0.79f, 0.64f), new Color(0.6f, 0.26f, 0.09f), Mathf.Clamp01(hub + ring * 0.6f + Mathf.Clamp01((d - 0.7f) * 3f) * 0.5f)) * shade;
                    c.a = a * 0.92f;
                    px[yy * S + xx] = c;
                    float g = Mathf.Exp(-(d - 0.8f) * (d - 0.8f) / 0.012f) * (0.55f + 0.45f * Mathf.Sin(ang * 7f)) + Mathf.Exp(-d * d * 5f) * 0.25f;
                    gl[yy * S + xx] = new Color(1f, 0.82f, 0.5f, Mathf.Clamp01(g));
                }
            discMat = Deep.MakeMat(Deep.MakeTex(px, S, S), ShaderDatabase.Transparent, 3310);
            discGlow = Deep.MakeMat(Deep.MakeTex(gl, S, S), ShaderDatabase.MoteGlow, 3311);
            const int W = 32, H = 128;
            var tr = new Color32[W * H];
            for (int yy = 0; yy < H; yy++)
                for (int xx = 0; xx < W; xx++)
                {
                    float u = Mathf.Abs((xx + 0.5f) / W * 2f - 1f), v = (yy + 0.5f) / H;
                    float a = Mathf.Clamp01((1f - u) * 2.2f) * (0.25f + 0.75f * v * v) * Mathf.Clamp01((1f - v) * 12f + 0.5f);
                    float core = Mathf.Clamp01(1f - u * 3f);
                    tr[yy * W + xx] = new Color(1f, 0.75f + 0.25f * core, 0.45f + 0.5f * core, Mathf.Clamp01(a));
                }
            trailMat = Deep.MakeMat(Deep.MakeTex(tr, W, H), ShaderDatabase.MoteGlow, 3309);
        }

        [DebugAction("Open Seas", "Driller: drop its saw, chitin and a ripsaw here", false, false, false, false, false, 0, false, actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevDrop()
        {
            foreach (string n in new[] { "OS_Ripsaw", "OS_DrillerSaw", "OS_DrillerTooth", "OS_CrabChitin" })
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(n);
                if (d == null) continue;
                Thing t = ThingMaker.MakeThing(d);
                if (n == "OS_CrabChitin") t.stackCount = Mathf.Min(d.stackLimit, 60);
                CompQuality q = t.TryGetComp<CompQuality>();
                if (q != null) q.SetQuality(QualityCategory.Normal, ArtGenerationContext.Colony);
                GenPlace.TryPlaceThing(t, UI.MouseCell(), Find.CurrentMap, ThingPlaceMode.Near);
            }
        }
    }

    // One run behind the saw. targetA holds the way forward and targetB the side the second lane is on (as steps,
    // not places: the run starts from wherever the bearer is when its turn comes).
    public class JobDriver_SawBore : JobDriver
    {
        const int StepTicks = 5;
        IntVec3 fwd, side;
        int step, wait;
        Ripsaw.Run run;

        public IntVec3 EndCell { get { int reach = Reach; return pawn.Position + Fwd * Mathf.Max(0, reach - step); } }
        IntVec3 Fwd { get { if (fwd != IntVec3.Zero) return fwd; IntVec3 f, s; Ripsaw.Decode(job.count, out f, out s); return f; } }
        int Reach { get { CompRipsaw saw = Ripsaw.SawOf(pawn); return saw == null ? 8 : saw.Props.reach; } }


        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref fwd, "fwd");
            Scribe_Values.Look(ref side, "side");
            Scribe_Values.Look(ref step, "step");
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOn(delegate { return Ripsaw.SawOf(pawn) == null || pawn.Downed; });
            Toil bore = ToilMaker.MakeToil("OS_SawBore");
            bore.initAction = delegate
            {
                if (fwd == IntVec3.Zero) Ripsaw.Decode(job.count, out fwd, out side);
                if (fwd == IntVec3.Zero) fwd = IntVec3.North;
                if (Ripsaw.Diagonal(fwd)) side = IntVec3.Zero;
                else if (side == IntVec3.Zero || side == fwd || side == -fwd) side = new IntVec3(fwd.z, 0, -fwd.x);
                if (pawn.pather != null) pawn.pather.StopDead();
                pawn.Rotation = Ripsaw.Face(fwd);
                wait = 2;
                run = Ripsaw.Begin(pawn, fwd, side);
                Deep.Play(pawn.Map, "OS_Saw_Rip");
            };
            bore.tickAction = delegate
            {
                pawn.Rotation = Ripsaw.Face(fwd);
                if (--wait > 0) return;
                wait = StepTicks;
                if (step >= Reach) { EndJobWith(JobCondition.Succeeded); return; }
                step++;
                Map map = pawn.Map;
                IntVec3 a, b, c;
                bool three;
                Ripsaw.StepCells(pawn.Position, fwd, side, out a, out b, out c, out three);
                if (!a.InBounds(map)) { EndJobWith(JobCondition.Succeeded); return; }
                bool held = Cut(a, map);
                bool heldB = b.InBounds(map) ? Cut(b, map) || !b.Walkable(map) : true;
                bool heldC = three ? (c.InBounds(map) ? Cut(c, map) || !c.Walkable(map) : true) : false;
                Deep.Shake(map, 0.35f);
                // on a diagonal, two corners that both held leave no way between them
                if (three && heldB && heldC) held = true;
                if (held || !a.Walkable(map))
                {
                    // something in the way that did not give
                    Deep.Sparks(a.ToVector3Shifted(), map, 0.8f, 14);
                    Deep.Play(map, "OS_Saw_Stop");
                    Deep.Shake(map, 1.1f);
                    EndJobWith(JobCondition.Succeeded);
                    return;
                }
                pawn.Position = a;
                pawn.Notify_Teleported(false, false);
            };
            bore.defaultCompleteMode = ToilCompleteMode.Never;
            bore.handlingFacing = true;
            yield return bore;
        }

        // What the saw does to one cell. True if something solid is still standing in it afterwards.
        bool Cut(IntVec3 c, Map map)
        {
            CompRipsaw saw = Ripsaw.SawOf(pawn);
            float wall = saw == null ? 650f : saw.Props.wallDamage, flesh = saw == null ? 26f : saw.Props.fleshDamage;
            ThingDef weapon = saw == null ? null : saw.parent.def;
            bool held = false, dust = false;
            var list = new List<Thing>(c.GetThingList(map));
            Vector3 at = c.ToVector3Shifted();
            for (int i = 0; i < list.Count; i++)
            {
                Thing t = list[i];
                if (t == null || t.Destroyed || !t.Spawned || t == pawn) continue;
                Mineable rock = t as Mineable;
                if (rock != null)
                {
                    if (!rock.def.destroyable) { held = true; continue; }
                    rock.DestroyMined(pawn);
                    if (pawn.skills != null) pawn.skills.Learn(SkillDefOf.Mining, 18f, false, false);
                    if (pawn.records != null) pawn.records.Increment(RecordDefOf.CellsMined);
                    dust = true;
                    continue;
                }
                Pawn q = t as Pawn;
                if (q != null)
                {
                    if (q.Dead) continue;
                    bool foe = q.HostileTo(pawn) || (q.Faction == null && q.RaceProps != null && !q.RaceProps.Humanlike && !LeviathanSea.IsPart(q));
                    if (q is DrillerPart) foe = true;
                    if (!foe) continue;
                    q.TakeDamage(new DamageInfo(DamageDefOf.Cut, flesh * Rand.Range(0.85f, 1.2f), 0.75f, -1f, pawn, null, weapon));
                    if (!q.Dead && q.Spawned) q.TakeDamage(new DamageInfo(DamageDefOf.Cut, flesh * Rand.Range(0.5f, 0.8f), 0.75f, -1f, pawn, null, weapon));
                    if (!q.Dead) DrillerSea.Tear(q);
                    if (Deep.Is(map)) Deep.Blood(at, map, 1.2f, 3);
                    else if (q.RaceProps != null && q.RaceProps.BloodDef != null) FilthMaker.TryMakeFilth(c, map, q.RaceProps.BloodDef, 2);
                    continue;
                }
                Building b = t as Building;
                if (b != null)
                {
                    bool solid = b.def.passability != Traversability.Standable || b.def.IsEdifice();
                    if (!solid) continue;
                    if (!b.def.destroyable || !b.def.useHitPoints || b is MapPortal) { if (b.def.passability == Traversability.Impassable) held = true; continue; }
                    b.TakeDamage(new DamageInfo(DamageDefOf.Blunt, wall, 2f, -1f, pawn, null, weapon));
                    dust = true;
                    if (!b.Destroyed && b.def.passability == Traversability.Impassable) held = true;
                    continue;
                }
                Plant pl = t as Plant;
                if (pl != null && pl.def.passability != Traversability.Standable) { pl.TakeDamage(new DamageInfo(DamageDefOf.Cut, wall, 2f, -1f, pawn, null, weapon)); dust = true; }
            }
            Deep.Sparks(at, map, 0.7f, dust ? 9 : 2);
            if (dust)
            {
                if (Deep.Is(map)) { Deep.Silt(at, map, 1.2f, 1); Deep.Bubbles(at, map, 0.8f, 3); }
                else if (c.ShouldSpawnMotesAt(map)) { FleckMaker.ThrowDustPuffThick(at, map, 1.6f, new Color(0.62f, 0.58f, 0.52f)); FleckMaker.ThrowMicroSparks(at, map); }
            }
            return held;
        }
    }
}
