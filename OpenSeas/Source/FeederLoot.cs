// What the Feeder leaves behind (Defs\FeederLoot.xml).
//
// Driven off the first time, it loses an arm of its hammer and three things with it:
//   Hammerfall        - the arm itself, hafted: a giant war hammer with a leap-and-bash, a great swing and a spin.
//   feeder ampullae   - its sensing organs, grafted in: sight, aim, reflexes.
//   gullet stone      - a stone from its gut, thrown by hand, that comes down like a boulder.
// Killed, it leaves the other three, and always the Drifter:
//   feeder hide       - worn once and for good: the wearer becomes a small Feeder (look, armour, strength, hunger).
//   second heart      - grafted in: blood, healing, endurance.
//   lament horn       - carried at the belt: its scream, on your side for once.
//   the Drifter       - a black ship, packed (Drifter\ load folder; only with Map Vehicles - Ocean Expansion).
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using LudeonTK;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public static class FeederLoot
    {
        public static readonly string[] First = { "OS_Hammerfall", "OS_FeederAmpullae", "OS_GulletStone" };
        public static readonly string[] Second = { "OS_FeederHide", "OS_FeederSecondHeart", "OS_LamentHorn" };
        public const string DrifterItem = "OS_DrifterHull", DrifterShip = "OS_Drifter";

        public static bool IsLoot(ThingDef d)
        {
            if (d == null) return false;
            string n = d.defName;
            return n == DrifterItem || Array.IndexOf(First, n) >= 0 || Array.IndexOf(Second, n) >= 0 || GodItems.IsLoot(d);
        }

        // ---- the waves pass them by: the Drifter, whoever wears the hide, and a hammer's bearer just after the bash
        static readonly Dictionary<int, int> shielded = new Dictionary<int, int>();
        static HediffDef hideDef;
        static bool hideLooked;

        public static void Shield(Thing t, int ticks)
        {
            if (t != null) shielded[t.thingIDNumber] = Find.TickManager.TicksGame + ticks;
        }

        public static bool HasHide(Pawn p)
        {
            if (!hideLooked) { hideLooked = true; hideDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_FeederHide"); }
            return p != null && hideDef != null && p.health != null && p.health.hediffSet.HasHediff(hideDef);
        }

        public static bool WaveProof(Thing t)
        {
            if (t == null) return false;
            if (t.def.defName == DrifterShip) return true;
            int until;
            if (shielded.Count > 0 && shielded.TryGetValue(t.thingIDNumber, out until))
            {
                if (Find.TickManager.TicksGame <= until) return true;
                shielded.Remove(t.thingIDNumber);
            }
            return HasHide(t as Pawn);
        }

        // ---- the drops
        public static void Give(Map map, IntVec3 at, bool final)
        {
            FeederWorld w = FeederWorld.Get;
            if (w == null || map == null) return;
            var dropped = new List<Thing>();
            var names = new List<string>();
            if (!w.lootFirst) { w.lootFirst = true; Drop(map, at, First, dropped, names); }
            if (final && !w.lootSecond)
            {
                w.lootSecond = true;
                Drop(map, at, Second, dropped, names);
                Drop(map, at, new[] { DrifterItem }, dropped, names);
            }
            // (the nautilus horn that calls God used to come up with these: the King of Herrings brings it now, Envoy.cs)
            if (dropped.Count == 0) return;
            string list = "";
            foreach (string n in names) list += "\n  - " + n;
            Find.LetterStack.ReceiveLetter(final ? "What the Feeder left" : "What the Feeder lost",
                (final ? "Where the Feeder went down, things are coming up out of the dark water:"
                       : "The arm that tore away from the Feeder's hammer has come up where it sank, and it did not come up alone:")
                + list + (Carcass.IsOpen ? "\n\nThey are still in its carcass, and will stay there until it is carved or broken open." : "\n\nThe sea will not carry these off. Fetch them when you dare."),
                LetterDefOf.PositiveEvent, new LookTargets(dropped));
        }

        static void Drop(Map map, IntVec3 at, string[] defs, List<Thing> dropped, List<string> names)
        {
            foreach (string n in defs)
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(n);
                if (d == null) continue;
                Thing t = ThingMaker.MakeThing(d);
                Thing placed;
                if (Carcass.Place(t, at, map, out placed) && placed != null)
                {
                    if (!(placed is LeviathanCarcass)) placed.SetForbidden(false, false);
                    if (!dropped.Contains(placed)) dropped.Add(placed);
                    names.Add(d.label);
                }
            }
        }

        [DebugAction("Open Seas", "Feeder loot: drop the first three here", false, false, false, false, false, 0, false, actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevFirst()
        {
            var a = new List<Thing>(); var b = new List<string>();
            Drop(Find.CurrentMap, UI.MouseCell(), First, a, b);
        }

        [DebugAction("Open Seas", "Feeder loot: drop the last three and the Drifter here", false, false, false, false, false, 0, false, actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevSecond()
        {
            var a = new List<Thing>(); var b = new List<string>();
            Drop(Find.CurrentMap, UI.MouseCell(), Second, a, b);
            Drop(Find.CurrentMap, UI.MouseCell(), new[] { DrifterItem }, a, b);
        }
    }

    // ============================================================================================ Hammerfall
    public class CompProperties_Hammerfall : CompProperties
    {
        public CompProperties_Hammerfall() { compClass = typeof(CompHammerfall); }
    }

    // On the weapon: whoever takes it up gets the bearer's hediff (which carries the three commands).
    public class CompHammerfall : ThingComp
    {
        public override void Notify_Equipped(Pawn pawn) { base.Notify_Equipped(pawn); Hammerfall.Grant(pawn); }
        public override void Notify_Unequipped(Pawn pawn) { base.Notify_Unequipped(pawn); Hammerfall.Revoke(pawn); }
    }

    [StaticConstructorOnStartup]
    public static class HammerfallTex
    {
        public static readonly Texture2D Icon = ContentFinder<Texture2D>.Get("OpenSeas/Items/Hammerfall", false) ?? BaseContent.BadTex;
    }

    public class Hediff_Hammerfall : HediffWithComps
    {
        public int leapReady, swingReady, spinReady;

        public override bool ShouldRemove { get { return base.ShouldRemove || !Hammerfall.Holding(pawn); } }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref leapReady, "leapReady");
            Scribe_Values.Look(ref swingReady, "swingReady");
            Scribe_Values.Look(ref spinReady, "spinReady");
        }

        static string Wait(int ready)
        {
            int left = ready - Find.TickManager.TicksGame;
            return left > 0 ? "Not ready: " + Mathf.CeilToInt(left / 60f) + " s" : null;
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (pawn == null || !pawn.Spawned || pawn.Faction != Faction.OfPlayer || pawn.Downed || !Hammerfall.Holding(pawn)) yield break;
            bool busy = Hammerfall.Spinning(pawn);

            var leap = new Command_HammerAim
            {
                bearer = pawn,
                defaultLabel = "Leap and bash",
                defaultDesc = "Leap up to 24 tiles and come down hammer first.\n\nOn water: the blow throws great waves out in every direction (they will not touch the bearer).\nOn land: a ripple runs out through the ground, striking everything standing on it.\n\nYour own people and your allies are spared the blow itself, but not the waves.",
                icon = HammerfallTex.Icon,
                defaultIconColor = new Color(0.7f, 0.9f, 1f),
                targetingParams = new TargetingParameters { canTargetLocations = true, canTargetPawns = true, canTargetBuildings = true },
                action = delegate(LocalTargetInfo t) { Map m; IntVec3 c; Decks.Resolve(pawn, t, out m, out c); if (Hammerfall.Leap(pawn, m, c)) leapReady = Find.TickManager.TicksGame + 1200; }
            };
            string w = busy ? "Spinning." : Wait(leapReady);
            if (w != null) leap.Disable(w);
            yield return leap;

            var swing = new Command_Target
            {
                defaultLabel = "Great swing",
                defaultDesc = "One enormous swing toward the chosen spot: everything within five tiles in that half of the circle is struck and hurled away.",
                icon = HammerfallTex.Icon,
                defaultIconColor = new Color(1f, 0.85f, 0.7f),
                targetingParams = new TargetingParameters { canTargetLocations = true, canTargetPawns = true, canTargetBuildings = true },
                action = delegate(LocalTargetInfo t) { Map m; IntVec3 c; Decks.Resolve(pawn, t, out m, out c); Hammerfall.Swing(pawn, m, c); swingReady = Find.TickManager.TicksGame + 300; }
            };
            w = busy ? "Spinning." : Wait(swingReady);
            if (w != null) swing.Disable(w);
            yield return swing;

            var spin = new Command_Action
            {
                defaultLabel = "Whirl",
                defaultDesc = "Spin with the hammer held out, faster and faster, for ten seconds: everything within four tiles is struck again and again, harder each time, and the last turn throws them all away. You can walk while you spin.",
                icon = HammerfallTex.Icon,
                defaultIconColor = new Color(1f, 0.7f, 0.7f),
                action = delegate { Hammerfall.StartSpin(pawn); spinReady = Find.TickManager.TicksGame + 2400; }
            };
            w = busy ? "Spinning." : Wait(spinReady);
            if (w != null) spin.Disable(w);
            yield return spin;
        }
    }

    // The leap's command: while it is being aimed, the landing tile, the blast and the range are drawn (Hammerfall.DrawAim).
    public class Command_HammerAim : Command_Target
    {
        public Pawn bearer;
        public override void ProcessInput(Event ev)
        {
            base.ProcessInput(ev);
            Hammerfall.aimLeap = bearer;
        }
    }

    public class HammerLeapFlyer : PawnFlyer
    {
        protected override void RespawnPawn()
        {
            Pawn p = FlyingPawn;
            base.RespawnPawn();
            try { if (p != null && p.Spawned && !p.Dead) { Hammerfall.ToDeckAfterFlight(p); Hammerfall.Land(p); } }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] hammerfall landing: " + e, 81223120); }
        }
    }

    public class HammerfallFx : MapComponent
    {
        public HammerfallFx(Map map) : base(map) { }
        public override void MapComponentUpdate()
        {
            if (Find.CurrentMap == null || Decks.Root(Find.CurrentMap) != map) return;      // the sea, or a deck on it
            try { Hammerfall.DrawShocks(map); Hammerfall.DrawAim(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] hammerfall shockwave: " + e, 81223124); }
        }
    }

    public static class Hammerfall
    {
        class Ripple { public Map map; public IntVec3 center; public int start; public Pawn user; public HashSet<int> hit = new HashSet<int>(); }
        class Spin { public Pawn p; public int start, end, nextHit, nextTurn; public float angle, speed; }

        // Where the hammer's head points (degrees clockwise from north), for drawing and hits.
        static Vector3 Dir(float deg) { float r = deg * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r)); }

        // ---- the whirl, drawn: the hammer swung round the bearer at arm's length, blurred when it is fast
        static FieldInfo rendererPawnF;
        static Material whirlMat;
        static readonly Material[] ghostMats = new Material[3];
        static readonly float[] ghostAlpha = { 0.45f, 0.26f, 0.12f };
        static int drawTick = -1;
        static float drawTickReal;

        public static void Patch(Harmony h)
        {
            rendererPawnF = AccessTools.Field(typeof(PawnRenderer), "pawn");
            MethodInfo phase = AccessTools.Method(typeof(PawnRenderer), "DynamicDrawPhaseAt");
            MethodInfo aim = AccessTools.Method(typeof(PawnRenderUtility), "DrawEquipmentAiming");
            if (phase != null && rendererPawnF != null) h.Patch(phase, null, new HarmonyMethod(typeof(Hammerfall), "DrawPhase_Post"));
            if (aim != null) h.Patch(aim, new HarmonyMethod(typeof(Hammerfall), "Aiming_Prefix"));
        }

        static Spin SpinOf(Pawn p)
        {
            for (int i = 0; i < spins.Count; i++) if (spins[i].p == p) return spins[i];
            return null;
        }

        // In the hands it sits half its own size higher than the game puts it (the grip in the fists, not under
        // the feet), and while an attack animates it, it is not also drawn there.
        const float HeldLift = 1.65f;
        static bool Aiming_Prefix(Thing eq, ref Vector3 drawLoc)
        {
            if (eq == null || eq.def.defName != "OS_Hammerfall") return true;
            Pawn_EquipmentTracker t = eq.ParentHolder as Pawn_EquipmentTracker;
            if (t != null && (SpinOf(t.pawn) != null || AnimOf(t.pawn) != null)) return false;
            drawLoc.z += HeldLift;
            return true;
        }

        static void DrawPhase_Post(PawnRenderer __instance, DrawPhase phase, Vector3 drawLoc)
        {
            if ((spins.Count == 0 && anims.Count == 0) || phase != DrawPhase.Draw) return;
            try
            {
                Pawn p = rendererPawnF.GetValue(__instance) as Pawn;
                if (p == null) return;
                Spin s = SpinOf(p);
                if (s != null) { DrawWhirl(s, drawLoc); return; }
                Anim a = AnimOf(p);
                if (a != null) DrawAnim(a, drawLoc);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the whirl: " + e, 81223123); }
        }

        // ---- the other two attacks, animated: a timed pose of the hammer (angle clockwise from north, how far out
        // the head is, how high it is lifted toward the camera, how big it looks), ghosted while it moves fast.
        const int KSwing = 0, KLeap = 1, KBash = 2;
        const float Reach = 1.55f;
        class Anim { public Pawn p; public int kind, start; public float len, aim; public IntVec3 cell; public bool hit; }
        static readonly List<Anim> anims = new List<Anim>();

        static Anim AnimOf(Pawn p)
        {
            for (int i = 0; i < anims.Count; i++) if (anims[i].p == p) return anims[i];
            return null;
        }

        static float AngleTo(Vector3 from, Vector3 to)
        {
            float dx = to.x - from.x, dz = to.z - from.z;
            if (dx * dx + dz * dz < 0.0001f) return 180f;
            return Mathf.Atan2(dx, dz) * Mathf.Rad2Deg;
        }

        static float Ease(float u) { u = Mathf.Clamp01(u); return u * u * (3f - 2f * u); }

        // The pose at t ticks into the animation; false once it is over.
        static bool PoseOf(Anim a, float t, out float ang, out float reach, out float lift, out float size)
        {
            ang = a.aim; reach = Reach; lift = 0f; size = 1f;
            switch (a.kind)
            {
                case KSwing:
                {
                    // Drawn far back to one side, a blurred sweep through a full half circle, and the follow-through.
                    if (t < 10f) { float u = Ease(t / 10f); ang = a.aim - 30f - 90f * u; lift = 0.15f * u; }
                    else if (t < 18f)
                    {
                        float u = 1f - Mathf.Pow(1f - (t - 10f) / 8f, 3f);
                        ang = a.aim - 120f + 240f * u;
                        size = 1f + 0.08f * Mathf.Sin(u * Mathf.PI);
                        lift = 0.15f * (1f - u);
                    }
                    else { float u = Ease((t - 18f) / 16f); ang = a.aim + 120f - 90f * u; }
                    return t < 34f;
                }
                case KLeap:
                {
                    // Off the ground the hammer comes round and up over the shoulder; at the top of the leap it is
                    // brought over the head and down in front, to land as the bearer does.
                    float k = Mathf.Clamp01(t / Mathf.Max(1f, a.len));
                    if (k < 0.55f)
                    {
                        float u = Ease(k / 0.35f);
                        ang = a.aim - 30f + 210f * u;
                        reach = Reach * (1f - 0.35f * u);
                        lift = 0.8f * u;
                        size = 1f + 0.1f * u;
                    }
                    else
                    {
                        float th = Ease((k - 0.55f) / 0.45f) * Mathf.PI;
                        float c = Mathf.Cos(th);
                        if (c >= 0f) { ang = a.aim + 180f; reach = Reach * 0.65f * c; }
                        else { ang = a.aim; reach = Reach * -c; }
                        lift = 0.8f * (1f - th / Mathf.PI) + 1.1f * Mathf.Sin(th);
                        size = 1.1f + 0.28f * Mathf.Sin(th) - 0.1f * (th / Mathf.PI);
                    }
                    return t < a.len + 120f;
                }
                default:
                {
                    // The bash: the head driven into the ground in front, a moment's hold, then lifted back.
                    if (t < 5f) { reach = Reach * 1.06f; size = 0.94f; lift = -0.06f; }
                    else { float u = Ease((t - 5f) / 25f); ang = a.aim - 30f * u; reach = Reach * (1.06f - 0.06f * u); size = 0.94f + 0.06f * u; lift = -0.06f * (1f - u); }
                    return t < 30f;
                }
            }
        }

        static void EnsureMats()
        {
            if (whirlMat != null) return;
            Texture2D tex = ContentFinder<Texture2D>.Get("OpenSeas/Items/Hammerfall", false);
            if (tex == null) return;
            whirlMat = new Material(ShaderDatabase.Transparent) { mainTexture = tex, renderQueue = 3100 };
            for (int j = 0; j < ghostMats.Length; j++) ghostMats[j] = new Material(whirlMat) { color = new Color(1f, 1f, 1f, ghostAlpha[j]) };
        }

        static float FrameTicks(int start)
        {
            TickManager tm = Find.TickManager;
            if (tm.TicksGame != drawTick) { drawTick = tm.TicksGame; drawTickReal = Time.realtimeSinceStartup; }
            float frac = tm.Paused ? 0f : Mathf.Clamp01((Time.realtimeSinceStartup - drawTickReal) * 60f * tm.TickRateMultiplier);
            return tm.TicksGame - start + frac;
        }

        static void HammerAt(Vector3 loc, float ang, float reach, float lift, float size, Material mat, float yNudge)
        {
            // reach is how much of its length shows: under 1 the hammer tips up toward the camera, so it is drawn
            // shorter along the haft with the grip kept in the hands.
            Vector3 d = Dir(ang);
            float fore = Mathf.Max(0.28f, reach / Reach);
            Vector3 c = loc + d * Reach * size * fore;
            c.z += lift;
            c.y = loc.y + (d.z > 0.25f && lift < 0.4f ? -0.004f : 0.045f) - yNudge;
            float s = 3.3f * size;
            Matrix4x4 m = Matrix4x4.TRS(c, Quaternion.AngleAxis(ang, Vector3.up), Vector3.one)
                * Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(s, 1f, s * fore))
                * Matrix4x4.TRS(Vector3.zero, Quaternion.AngleAxis(-45f, Vector3.up), Vector3.one);
            Graphics.DrawMesh(MeshPool.plane10, m, mat, 0);
        }

        static void DrawAnim(Anim a, Vector3 loc)
        {
            EnsureMats();
            if (whirlMat == null) return;
            float t = FrameTicks(a.start);
            float ang, reach, lift, size;
            PoseOf(a, t, out ang, out reach, out lift, out size);
            // Ghosts where it was a moment ago, as strong as it is fast.
            float pa, pr, pl, ps;
            PoseOf(a, t - 1.3f, out pa, out pr, out pl, out ps);
            float moved = Mathf.Abs(Mathf.DeltaAngle(pa, ang)) + Mathf.Abs(pr - reach) * 30f + Mathf.Abs(pl - lift) * 30f;
            float blur = Mathf.Clamp01((moved - 8f) / 22f);
            for (int j = ghostMats.Length; j >= 1 && blur > 0.01f; j--)
            {
                PoseOf(a, t - 1.3f * j, out pa, out pr, out pl, out ps);
                Color col = ghostMats[j - 1].color; col.a = ghostAlpha[j - 1] * blur; ghostMats[j - 1].color = col;
                HammerAt(loc, pa, pr, pl, ps, ghostMats[j - 1], 0.001f * j);
            }
            HammerAt(loc, ang, reach, lift, size, whirlMat, 0f);
        }

        static void DrawWhirl(Spin s, Vector3 loc)
        {
            EnsureMats();
            if (whirlMat == null) return;
            // Between ticks the angle runs on, so the swing is smooth at any game speed.
            TickManager tm = Find.TickManager;
            if (tm.TicksGame != drawTick) { drawTick = tm.TicksGame; drawTickReal = Time.realtimeSinceStartup; }
            float frac = tm.Paused ? 0f : Mathf.Clamp01((Time.realtimeSinceStartup - drawTickReal) * 60f * tm.TickRateMultiplier);
            float a = s.angle + s.speed * frac;
            float size = 3.3f;
            var scale = new Vector3(size, 1f, size);
            float blur = Mathf.Clamp01((s.speed - 10f) / 16f);
            for (int j = ghostMats.Length; j >= 1; j--)
            {
                if (blur <= 0.01f) break;
                float ga = a - s.speed * 0.55f * j;
                Color c = ghostMats[j - 1].color; c.a = ghostAlpha[j - 1] * blur; ghostMats[j - 1].color = c;
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(Pos(loc, ga) - new Vector3(0f, 0.001f * j, 0f), Quaternion.AngleAxis(ga - 45f, Vector3.up), scale), ghostMats[j - 1], 0);
            }
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(Pos(loc, a), Quaternion.AngleAxis(a - 45f, Vector3.up), scale), whirlMat, 0);
        }

        // The grip at the bearer's hands, the head out at the end of the arc; behind the body on the far side.
        static Vector3 Pos(Vector3 loc, float a)
        {
            Vector3 d = Dir(a);
            Vector3 p = loc + d * 1.55f;
            p.y = loc.y + (d.z > 0.25f ? -0.004f : 0.045f);
            return p;
        }

        static readonly List<Ripple> ripples = new List<Ripple>();
        static readonly List<Spin> spins = new List<Spin>();
        static HediffDef bearerDef;

        static HediffDef BearerDef { get { if (bearerDef == null) bearerDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_HammerfallBearer"); return bearerDef; } }

        public static bool Holding(Pawn p)
        {
            return p != null && p.equipment != null && p.equipment.Primary != null && p.equipment.Primary.def.defName == "OS_Hammerfall";
        }

        public static void Grant(Pawn p)
        {
            if (p == null || p.health == null || BearerDef == null || p.health.hediffSet.HasHediff(BearerDef)) return;
            p.health.AddHediff(BearerDef);
        }

        public static void Revoke(Pawn p)
        {
            if (p == null || p.health == null || BearerDef == null) return;
            Hediff h = p.health.hediffSet.GetFirstHediffOfDef(BearerDef);
            if (h != null) p.health.RemoveHediff(h);
            spins.RemoveAll(s => s.p == p);
        }

        public static bool Spinning(Pawn p)
        {
            for (int i = 0; i < spins.Count; i++) if (spins[i].p == p) return true;
            return false;
        }

        // Yours, your guests and prisoners, and anyone not at war with you: the blow passes them by.
        static bool Spared(Thing t, Pawn user)
        {
            if (t == user) return true;
            Pawn p = t as Pawn;
            if (p != null && user.Faction != null && p.HostFaction == user.Faction) return true;
            Faction f = t.Faction;
            if (f == null) return p == null;                  // unowned things are left alone; wild animals are not
            if (user.Faction == null) return false;
            return f == user.Faction || !f.HostileTo(user.Faction);
        }

        static void Play(string def, Map map, IntVec3 at, float volume)
        {
            SoundDef sd = DefDatabase<SoundDef>.GetNamedSilentFail(def);
            if (sd == null || !Viewing(map)) return;
            SoundInfo info = SoundInfo.OnCamera(MaintenanceType.None);
            info.volumeFactor = volume;
            sd.PlayOneShot(info);
        }

        static void Shake(Map map, float mag)
        {
            if (Viewing(map) && Find.CameraDriver != null && Find.CameraDriver.shaker != null) Find.CameraDriver.shaker.DoShake(mag);
        }

        // One thing struck by the hammer.
        static bool Hit(Thing th, Pawn user, float pawnDmg, float bldDmg, Vector2 dir, int shove, int stun)
        {
            if (th == null || !th.Spawned || Spared(th, user)) return false;
            ThingDef weapon = user.equipment != null && user.equipment.Primary != null ? user.equipment.Primary.def : null;
            IntVec3 step = Mover.StepFor(dir.sqrMagnitude < 0.01f ? new Vector2(1f, 0f) : dir);
            Pawn pw = th as Pawn;
            if (pw != null)
            {
                if (pw.Dead) return false;
                bool big = Mover.IsVehicle(pw) || Feeder.IsPart(pw) || LeviathanSea.IsPart(pw);
                pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, pawnDmg * (big ? 4f : 1f) * Rand.Range(0.9f, 1.1f), 2f, -1f, user, null, weapon));
                if (pw.Spawned && !pw.Dead && !big)
                {
                    if (stun > 0 && pw.stances != null && pw.stances.stunner != null) pw.stances.stunner.StunFor(stun, user, false, true, false);
                    if (shove > 0) Mover.TryShove(pw, step, shove, true);
                }
                else if (pw.Spawned && Mover.IsVehicle(pw) && shove > 0) Mover.TryShove(pw, step, Mathf.Max(1, shove / 2), true);
                return true;
            }
            if (th is Building && bldDmg > 0f && th.def.useHitPoints && (th.def.building == null || !th.def.building.isNaturalRock))
            {
                th.TakeDamage(new DamageInfo(DamageDefOf.Blunt, bldDmg * Rand.Range(0.9f, 1.1f), 2f, -1f, user, null, weapon));
                return true;
            }
            return false;
        }

        // Whether the player is looking at this map's water: the sea itself, or any deck on it.
        static bool Viewing(Map m)
        {
            Map cur = Find.CurrentMap;
            return m != null && cur != null && Decks.Root(cur) == Decks.Root(m);
        }

        // Spray (on water) or dust (on anything else) at a spot given on the sea, wherever the blow came from:
        // the deck it lands on if there is one, otherwise the sea.
        static void Fx(Map from, Vector3 seaPos, float size, bool dustOnly = false)
        {
            if (!Viewing(from)) return;
            Map root = Decks.Root(from);
            IntVec3 c = seaPos.ToIntVec3();
            if (!c.InBounds(root)) return;
            Map deck; IntVec3 dc;
            bool onDeck = Decks.DeckAt(root, c, out deck, out dc);
            seaPos.y = AltitudeLayer.MoteOverhead.AltitudeFor();
            if (!dustOnly && !onDeck && Powers.IsWater(c, root)) FleckMaker.WaterSplash(seaPos, root, size, size * 2.2f);
            else FleckMaker.ThrowDustPuffThick(seaPos, root, size * 0.75f, new Color(0.6f, 0.58f, 0.55f));
        }

        static int Strike(Pawn user, Vector3 at, float radius, float pawnDmg, float bldDmg, int shove, int stun)
        {
            int n = 0;
            foreach (KeyValuePair<Thing, Vector3> e in Around(user, radius + 0.5f))
            {
                if (e.Value.magnitude > radius + 0.5f) continue;
                if (Hit(e.Key, user, pawnDmg, bldDmg, new Vector2(e.Value.x, e.Value.z), shove, stun)) n++;
            }
            return n;
        }

        // Everything within radius of a spot on map `map`, on that map and on every map over the same water (the
        // sea round a ship, the deck above the sea, other ships' decks), each with its offset from the spot in sea
        // coordinates.
        static List<KeyValuePair<Thing, Vector3>> Around(Pawn user, float radius)
        {
            var list = new List<KeyValuePair<Thing, Vector3>>();
            Map map = user == null ? null : user.Map;
            if (map == null) return list;
            Map root = Decks.Root(map);
            Vector3 atS = Decks.SeaPos(user);
            var seen = new HashSet<int>();
            foreach (Map m in Decks.MapsOver(root))
            {
                IntVec3 c = m == map ? user.Position : Decks.FromSea(m, atS.ToIntVec3());
                if (Decks.IsDeck(m) && m != map)
                {
                    Pawn ship = Decks.ShipOf(m);
                    if (ship == null || (ship.Position.ToVector3Shifted() - atS).sqrMagnitude > (radius + 30f) * (radius + 30f)) continue;
                }
                foreach (Thing th in new List<Thing>(GenRadial.RadialDistinctThingsAround(c, m, radius + 1.5f, true)))
                {
                    if (th == null || th is PawnFlyer || !th.Spawned || !seen.Add(th.thingIDNumber)) continue;
                    if (m != map && Decks.IsDeck(map) && th == Decks.ShipOf(map)) continue;      // not the deck one stands on
                    Vector3 o = Decks.SeaPos(th) - atS;
                    if (o.magnitude > radius) continue;
                    list.Add(new KeyValuePair<Thing, Vector3>(th, o));
                }
            }
            return list;
        }

        // Across ships: the flight goes over the sea; the landing on a deck happens at the end.
        class DeckLanding { public Map deck; public IntVec3 cell; }
        static readonly Dictionary<int, DeckLanding> deckLandings = new Dictionary<int, DeckLanding>();

        public static void ToDeckAfterFlight(Pawn p)
        {
            DeckLanding d;
            if (!deckLandings.TryGetValue(p.thingIDNumber, out d)) return;
            deckLandings.Remove(p.thingIDNumber);
            if (d.deck == null || !d.cell.InBounds(d.deck) || d.deck == p.Map) return;
            bool drafted = p.Drafted, selected = Find.Selector.IsSelected(p);
            p.DeSpawn(DestroyMode.Vanish);
            GenSpawn.Spawn(p, d.cell, d.deck);
            if (drafted && p.drafter != null) p.drafter.Drafted = true;
            if (selected) Find.Selector.Select(p, false, false);
        }

        // ---- 1. leap and bash
        public static bool Leap(Pawn p, IntVec3 cell) { return Leap(p, p.Map, cell); }

        public static bool Leap(Pawn p, Map dest, IntVec3 cell)
        {
            Map map = p.Map;
            if (map == null || dest == null || !cell.InBounds(dest) || cell.Fogged(dest)) return false;
            Map root = Decks.Root(map);
            if (Decks.Root(dest) != root) { Messages.Message("Hammerfall cannot leap to another map.", MessageTypeDefOf.RejectInput, false); return false; }
            Vector3 fromS = Decks.SeaPos(p), toS = Decks.ToSea(dest, cell.ToVector3Shifted());
            float dist = new Vector2(toS.x - fromS.x, toS.z - fromS.z).magnitude;
            if (dist > 24.9f) { Messages.Message("Too far: Hammerfall's leap carries 24 tiles.", MessageTypeDefOf.RejectInput, false); return false; }
            if (!cell.Walkable(dest)) { Messages.Message("There is nowhere to land there.", MessageTypeDefOf.RejectInput, false); return false; }
            ThingDef fd = DefDatabase<ThingDef>.GetNamedSilentFail("OS_HammerLeapFlyer") ?? ThingDefOf.PawnFlyer;
            bool selected = Find.Selector.IsSelected(p);
            Play("OS_Feeder_Swing", map, p.Position, 0.7f);
            float aim = AngleTo(fromS, toS);
            PawnFlyer f;
            if (dest == map)
            {
                f = PawnFlyer.MakeFlyer(fd, p, cell, null, null, false, (Vector3?)null, null, new LocalTargetInfo(cell));
                if (f == null) return false;
                GenSpawn.Spawn(f, cell, map);
            }
            else
            {
                // Off the deck and over the sea (or from the sea up to a deck): the flight is on the sea itself.
                IntVec3 endS = toS.ToIntVec3();
                if (!endS.InBounds(root)) return false;
                fromS.y = AltitudeLayer.Pawn.AltitudeFor();
                f = PawnFlyer.MakeFlyer(fd, p, endS, null, null, false, (Vector3?)fromS, null, new LocalTargetInfo(endS));
                if (f == null) return false;
                GenSpawn.Spawn(f, endS, root);
                if (dest != root) deckLandings[p.thingIDNumber] = new DeckLanding { deck = dest, cell = cell };
                else deckLandings.Remove(p.thingIDNumber);
            }
            int flight = 30;
            try { FieldInfo ft = AccessTools.Field(typeof(PawnFlyer), "ticksFlightTime"); if (ft != null) flight = Mathf.Max(8, (int)ft.GetValue(f)); } catch { }
            anims.RemoveAll(x => x.p == p);
            anims.Add(new Anim { p = p, kind = KLeap, start = Find.TickManager.TicksGame, len = flight, aim = aim });
            if (selected) Find.Selector.Select(p, false, false);
            return true;
        }

        public static void Land(Pawn p)
        {
            Map map = p.Map;
            Anim leap = AnimOf(p);
            float aim = leap != null ? leap.aim : p.Rotation.AsAngle;
            anims.RemoveAll(x => x.p == p);
            anims.Add(new Anim { p = p, kind = KBash, start = Find.TickManager.TicksGame, len = 30f, aim = aim });
            p.Rotation = Rot4.FromAngleFlat(aim);
            IntVec3 c = p.Position;
            Vector3 at = p.DrawPos;
            Map root = Decks.Root(map);
            Vector3 atS = Decks.SeaPos(p);
            Shake(map, 7f);
            Play("OS_Feeder_Impact", map, c, 0.9f);
            Play("OS_Feeder_Crash", map, c, 0.6f);
            Shockwave(root, atS, LeapRadius, 0f, false, false, new Color(0.82f, 0.95f, 1f));
            Strike(p, at, LeapRadius, 170f, 600f, 6, 220);
            if (Powers.IsWater(c, map))
            {
                // The sea thrown out every way; it will not touch the one who struck it.
                FeederLoot.Shield(p, 1200);
                for (int i = 0; i < 26; i++)
                {
                    Vector2 o = Rand.InsideUnitCircle * 5.5f;
                    Vector3 q = at + new Vector3(o.x, 0f, o.y);
                    if (q.ToIntVec3().InBounds(map)) FleckMaker.WaterSplash(q, map, Rand.Range(2.5f, 5f), Rand.Range(5f, 10f));
                }
                try
                {
                    Events ev = Events.For(root);
                    if (ev != null)
                    {
                        Vector2 ctr = Bands.SeaCenter(root);
                        Vector2 o = new Vector2(atS.x, atS.z);
                        float spin = Rand.Range(0f, Mathf.PI * 2f);
                        for (int k = 0; k < 8; k++)
                        {
                            float a = spin + k * Mathf.PI / 4f;
                            Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                            Swell s = SwellSystem.SpawnFrom(ev, o + d * 3f, a, 2, 14f);
                            if (s == null) continue;
                            s.speed = 0.2f;
                            s.endPos = Vector2.Dot(o - ctr, s.dir) + 42f;
                        }
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] hammerfall waves: " + e, 81223121); }
            }
            else
            {
                ripples.Add(new Ripple { map = map, center = c, start = Find.TickManager.TicksGame, user = p });
                Shockwave(root, Decks.ToSea(map, c.ToVector3Shifted()), RippleMax, 0f, false, true, new Color(0.95f, 0.85f, 0.65f));
                if (Viewing(map)) FleckMaker.Static(atS, root, FleckDefOf.PsycastAreaEffect, 3f);
            }
        }

        // ---- 2. the great swing
        public static void Swing(Pawn p, IntVec3 cell) { Swing(p, p == null ? null : p.Map, cell); }

        public static void Swing(Pawn p, Map dest, IntVec3 cell)
        {
            if (p == null || !p.Spawned) return;
            if (dest == null) dest = p.Map;
            Vector3 fromS = Decks.SeaPos(p), toS = Decks.ToSea(dest, cell.ToVector3Shifted());
            float aimS = AngleTo(fromS, toS);
            p.Rotation = Rot4.FromAngleFlat(aimS);
            anims.RemoveAll(x => x.p == p);
            anims.Add(new Anim { p = p, kind = KSwing, start = Find.TickManager.TicksGame, len = 34f, aim = aimS, cell = cell });
            Play("OS_Feeder_Exhale", p.Map, p.Position, 0.35f);
        }

        static void SwingHit(Pawn p, IntVec3 cell)
        {
            Map map = p.Map;
            if (map == null) return;
            Anim sa = AnimOf(p);
            Vector3 dir = Dir(sa != null && sa.kind == KSwing ? sa.aim : p.Rotation.AsAngle);
            int n = 0;
            Shockwave(Decks.Root(map), Decks.SeaPos(p), SwingRadius, AngleTo(Vector3.zero, dir), true, false, new Color(1f, 0.93f, 0.82f));
            foreach (KeyValuePair<Thing, Vector3> e in Around(p, SwingRadius))
            {
                Thing th = e.Key;
                Vector3 rel = e.Value;
                float d = rel.magnitude;
                if (d > SwingRadius) continue;
                if (d > 0.9f && Vector3.Angle(dir, rel) > 92f) continue;
                if (Hit(th, p, 135f, 430f, new Vector2(dir.x + rel.x * 0.15f, dir.z + rel.z * 0.15f), 6, 180)) n++;
            }
            for (int i = 0; i < 12; i++)
            {
                float a = Rand.Range(-85f, 85f) * Mathf.Deg2Rad;
                Vector3 d = new Vector3(dir.x * Mathf.Cos(a) - dir.z * Mathf.Sin(a), 0f, dir.x * Mathf.Sin(a) + dir.z * Mathf.Cos(a));
                Fx(map, Decks.SeaPos(p) + d * Rand.Range(2f, 5f), Rand.Range(2f, 3.5f));
            }
            Play("OS_Feeder_Swing", map, p.Position, 0.9f);
            if (n > 0) Play("OS_Feeder_Impact", map, p.Position, 0.6f);
            Shake(map, n > 0 ? 3.5f : 1.5f);
        }

        // ---- shockwaves: drawn exactly over what each blow hits
        //  the leap's blast: a full disc of LeapRadius around the landing;
        //  the great swing: the half disc of SwingRadius in front of the bearer (a little over 180 degrees);
        //  the ground ripple: a ring that runs out with the ripple's damage front, 0.3 tiles a tick, to RippleMax.
        public const float LeapRadius = 5.2f, SwingRadius = 5.2f, RippleMax = 11f;
        class Shock { public Map map; public Vector3 at; public float radius, aim; public bool half, ripple; public int start; public Color color; }
        static readonly List<Shock> shocks = new List<Shock>();
        static Material[] discMats, halfMats, ringMats;
        const int Levels = 12;

        static void Shockwave(Map map, Vector3 at, float radius, float aim, bool half, bool ripple, Color color)
        {
            if (map == null) return;
            at.y = 0f;
            shocks.Add(new Shock { map = map, at = at, radius = radius, aim = aim, half = half, ripple = ripple, start = Find.TickManager.TicksGame, color = color });
        }

        // kind 0: a filled disc with a bright rim; 1: the same, front half only (the straight edge through the
        // centre, a little over a half so it covers the swing's 184 degrees); 2: a thin ring.
        static Texture2D ShockTex(int kind)
        {
            const int S = 256;
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, false);
            var px = new Color32[S * S];
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float fx = (x + 0.5f) / S * 2f - 1f, fy = (y + 0.5f) / S * 2f - 1f;
                    float r = Mathf.Sqrt(fx * fx + fy * fy);
                    float a = 0f;
                    if (r <= 1f)
                    {
                        float rim = Mathf.Clamp01(1f - (1f - r) / 0.07f);                     // the bright edge at the radius
                        float edgeAA = Mathf.Clamp01((1f - r) * S * 0.5f);                      // crisp outer edge
                        if (kind == 2) a = Mathf.Clamp01(1f - Mathf.Abs(r - 0.965f) / 0.035f) * edgeAA;
                        else a = (0.16f + 0.3f * r * r + 0.75f * rim) * edgeAA;
                        if (kind == 1)
                        {
                            float side = fy + 0.035f;                                           // y up = the swing's facing
                            a *= Mathf.Clamp01(side * S * 0.5f);
                            if (side >= 0f && side < 0.035f) a = Mathf.Max(a, 0.8f * edgeAA);   // the straight edge, drawn
                        }
                    }
                    px[y * S + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(a) * 255f));
                }
            tex.SetPixels32(px);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply(false, true);
            return tex;
        }

        static Material[] Levelled(Texture2D tex)
        {
            var m = new Material[Levels];
            for (int i = 0; i < Levels; i++) m[i] = new Material(ShaderDatabase.Transparent) { mainTexture = tex, renderQueue = 3050, color = new Color(1f, 1f, 1f, (i + 1) / (float)Levels) };
            return m;
        }

        static void EnsureShockMats()
        {
            if (discMats == null) { discMats = Levelled(ShockTex(0)); halfMats = Levelled(ShockTex(1)); ringMats = Levelled(ShockTex(2)); }
        }

        // ---- aiming the leap: where it would land (green: it can; red: it cannot), the blast there, and the range
        public static Pawn aimLeap;
        static Material aimOk, aimBad;

        public static void DrawAim(Map root)
        {
            Pawn p = aimLeap;
            if (p == null) return;
            if (Find.Targeter == null || !Find.Targeter.IsTargeting || !p.Spawned || p.Dead || !Holding(p)) { aimLeap = null; return; }
            if (Decks.Root(p.Map) != root) return;
            EnsureShockMats();
            if (aimOk == null)
            {
                aimOk = new Material(ShaderDatabase.Transparent) { mainTexture = BaseContent.WhiteTex, renderQueue = 3110, color = new Color(0.35f, 1f, 0.45f, 0.45f) };
                aimBad = new Material(ShaderDatabase.Transparent) { mainTexture = BaseContent.WhiteTex, renderQueue = 3110, color = new Color(1f, 0.3f, 0.25f, 0.45f) };
            }
            Map m; IntVec3 c;
            Decks.Resolve(p, LocalTargetInfo.Invalid, out m, out c);
            if (m == null) return;
            Vector3 from = Decks.SeaPos(p);
            Vector3 to = c.InBounds(m) ? Decks.ToSea(m, c.ToVector3Shifted()) : UI.UIToMapPosition(UI.MousePositionOnUI);
            to.y = 0f;
            bool ok = c.InBounds(m) && !c.Fogged(m) && c.Walkable(m) && Decks.Root(m) == root
                      && new Vector2(to.x - from.x, to.z - from.z).magnitude <= 24.9f;
            float y = AltitudeLayer.MetaOverlays.AltitudeFor() + 0.01f;
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(from.x, y, from.z), Quaternion.identity, new Vector3(49.8f, 1f, 49.8f)), ringMats[3], 0);
            Material disc = discMats[ok ? 3 : 1];
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(to.x, y, to.z), Quaternion.identity, new Vector3(LeapRadius * 2f, 1f, LeapRadius * 2f)), disc, 0);
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(to.x, y + 0.002f, to.z), Quaternion.identity, Vector3.one), ok ? aimOk : aimBad, 0);
        }

        public static void DrawShocks(Map map)
        {
            if (shocks.Count == 0) return;
            EnsureShockMats();
            float y = AltitudeLayer.MetaOverlays.AltitudeFor();
            for (int i = shocks.Count - 1; i >= 0; i--)
            {
                Shock s = shocks[i];
                float t = FrameTicks(s.start);
                float r, alpha;
                if (s.ripple)
                {
                    r = Mathf.Min(s.radius, 1.2f + t * 0.3f);                 // the same front the ripple strikes with
                    float done = (s.radius - 1.2f) / 0.3f;
                    alpha = t < done ? 0.85f : 0.85f * (1f - (t - done) / 18f);
                    if (t > done + 18f) { shocks.RemoveAt(i); continue; }
                }
                else
                {
                    r = s.radius * Mathf.Lerp(0.3f, 1f, Ease(t / 7f));        // out to the true edge in a few ticks...
                    alpha = t < 7f ? 0.9f : 0.9f * (1f - (t - 7f) / 26f);       // ...and held there while it fades
                    if (t > 33f) { shocks.RemoveAt(i); continue; }
                }
                if (s.map != map || alpha <= 0.01f) continue;
                Material[] set = s.ripple ? ringMats : s.half ? halfMats : discMats;
                Material mat = set[Mathf.Clamp(Mathf.RoundToInt(alpha * Levels) - 1, 0, Levels - 1)];
                mat.color = new Color(s.color.r, s.color.g, s.color.b, mat.color.a);
                Vector3 pos = s.at; pos.y = y;
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos, Quaternion.AngleAxis(s.aim, Vector3.up), new Vector3(r * 2f, 1f, r * 2f)), mat, 0);
            }
        }

        // ---- 3. the whirl
        public static void StartSpin(Pawn p)
        {
            if (p == null || !p.Spawned || Spinning(p)) return;
            int now = Find.TickManager.TicksGame;
            spins.Add(new Spin { p = p, start = now, end = now + 600, nextHit = now + 20, nextTurn = now, angle = p.Rotation.AsAngle, speed = 6f });
            Play("OS_Feeder_Swing", p.Map, p.Position, 0.8f);
        }

        // Called every tick (FeederWorld).
        public static void Tick()
        {
            if (ripples.Count == 0 && spins.Count == 0 && anims.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            for (int i = anims.Count - 1; i >= 0; i--)
            {
                Anim a = anims[i];
                float t = now - a.start;
                bool flying = a.kind == KLeap;
                if (a.p == null || a.p.Dead || (!flying && (!a.p.Spawned || !Holding(a.p)))) { anims.RemoveAt(i); continue; }
                if (a.kind == KSwing && !a.hit && t >= 13f) { a.hit = true; SwingHit(a.p, a.cell); }
                float x1, x2, x3, x4;
                if (!PoseOf(a, t, out x1, out x2, out x3, out x4)) anims.RemoveAt(i);
            }
            for (int i = spins.Count - 1; i >= 0; i--)
            {
                Spin s = spins[i];
                Pawn p = s.p;
                if (p == null || !p.Spawned || p.Dead || p.Downed || !Holding(p) || now < s.start) { spins.RemoveAt(i); continue; }
                float k = Mathf.Clamp01((now - s.start) / (float)(s.end - s.start));
                int gap = Mathf.RoundToInt(Mathf.Lerp(34f, 5f, k * k * 0.4f + k * 0.6f));
                // From one turn a second to nearly six, the bearer turning with the hammer.
                s.speed = Mathf.Lerp(6f, 34f, Mathf.Pow(k, 1.2f));
                s.angle = (s.angle + s.speed) % 360f;
                p.Rotation = Rot4.FromAngleFlat(s.angle);
                Vector3 headAt = Decks.SeaPos(p) + Dir(s.angle) * 2.9f;
                if (now % 3 == 0 && k > 0.12f) Fx(p.Map, headAt, Mathf.Lerp(1.2f, 2.6f, k));
                if (now >= s.end)
                {
                    Strike(p, p.DrawPos, 5.2f, 160f, 450f, 7, 200);
                    Play("OS_Feeder_Impact", p.Map, p.Position, 0.8f);
                    Shake(p.Map, 5f);
                    spins.RemoveAt(i);
                    continue;
                }
                if (now >= s.nextHit)
                {
                    s.nextHit = now + gap;
                    int n = Strike(p, p.DrawPos, 4f, Mathf.Lerp(28f, 70f, k), Mathf.Lerp(90f, 240f, k), k > 0.6f ? 2 : 1, 30);
                    Fx(p.Map, headAt, 2.4f);
                    if (n > 0 || gap > 12) Play("OS_Feeder_Swing", p.Map, p.Position, Mathf.Lerp(0.35f, 0.6f, k));
                    if (n > 0) Shake(p.Map, 1.2f + 1.5f * k);
                }
            }
            for (int i = ripples.Count - 1; i >= 0; i--)
            {
                Ripple r = ripples[i];
                int age = now - r.start;
                float rad = 1.2f + age * 0.3f;
                if (r.map == null || r.user == null || age < 0 || rad > 11f || Find.Maps == null || !Find.Maps.Contains(r.map)) { ripples.RemoveAt(i); continue; }
                foreach (IntVec3 x in GenRadial.RadialCellsAround(r.center, rad, true))
                {
                    if (!x.InBounds(r.map)) continue;
                    float d = (x - r.center).LengthHorizontal;
                    if (d < rad - 1.3f) continue;
                    if (Powers.IsWater(x, r.map)) continue;               // it runs through the ground, not the sea
                    if (Rand.Chance(0.3f)) Fx(r.map, Decks.ToSea(r.map, x.ToVector3Shifted()), Rand.Range(1.2f, 2f), true);
                    List<Thing> here = x.GetThingList(r.map);
                    for (int j = here.Count - 1; j >= 0; j--)
                    {
                        if (j >= here.Count) continue;
                        Thing th = here[j];
                        if (th == null || th is PawnFlyer || r.hit.Contains(th.thingIDNumber)) continue;
                        Pawn pw = th as Pawn;
                        if (pw != null && pw.Flying) continue;
                        r.hit.Add(th.thingIDNumber);
                        Vector3 o = th.DrawPos - r.center.ToVector3Shifted();
                        Hit(th, r.user, 62f * (1f - 0.04f * d), 280f, new Vector2(o.x, o.z), 1, 150);
                    }
                }
                if (age % 12 == 0) Shake(r.map, 2.5f);
            }
        }
    }

    // ============================================================================================ the hide
    public class CompUseEffect_FeederHide : CompUseEffect
    {
        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            if (p == null || p.RaceProps == null || !p.RaceProps.Humanlike) return "Only a person can wear the Feeder's hide.";
            if (FeederLoot.HasHide(p)) return "Already wearing the Feeder's hide.";
            return base.CanBeUsedBy(p);
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            HediffDef def = DefDatabase<HediffDef>.GetNamedSilentFail("OS_FeederHide");
            if (usedBy == null || def == null || FeederLoot.HasHide(usedBy)) return;
            usedBy.health.AddHediff(def);
            if (usedBy.Drawer != null && usedBy.Drawer.renderer != null) usedBy.Drawer.renderer.SetAllGraphicsDirty();
            if (usedBy.Spawned)
            {
                FleckMaker.Static(usedBy.DrawPos, usedBy.Map, FleckDefOf.PsycastAreaEffect, 4f);
                SoundDef sd = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Feeder_Weep");
                if (sd != null) sd.PlayOneShotOnCamera(usedBy.Map);
            }
            Find.LetterStack.ReceiveLetter("The hide takes " + usedBy.LabelShort,
                usedBy.LabelShort + " has pulled the Feeder's hide over " + usedBy.gender.GetPossessive() + " shoulders, and it has closed. It does not come off. The plates have set over " + usedBy.gender.GetPossessive() +
                " skin; the brow has spread into a crossbar; " + usedBy.gender.GetPronoun() + " looks out of too many small amber eyes.\n\n" +
                "Almost nothing can hurt " + usedBy.gender.GetObjective() + " now, " + usedBy.gender.GetPronoun() + " strikes like something ten times " + usedBy.gender.GetPossessive() + " size, and the waves pass " + usedBy.gender.GetObjective() +
                " by. " + usedBy.gender.GetPronoun().CapitalizeFirst() + " is always hungry.",
                LetterDefOf.PositiveEvent, usedBy);
        }
    }

    // ============================================================================================ the lament horn
    public class CompProperties_LamentHorn : CompProperties
    {
        public float radius = 34f;
        public int cooldownTicks = 3600;
        public CompProperties_LamentHorn() { compClass = typeof(CompLamentHorn); }
    }

    public class CompLamentHorn : ThingComp
    {
        int readyTick;

        CompProperties_LamentHorn Props { get { return (CompProperties_LamentHorn)props; } }

        public override void PostExposeData() { base.PostExposeData(); Scribe_Values.Look(ref readyTick, "readyTick"); }

        public override IEnumerable<Gizmo> CompGetWornGizmosExtra()
        {
            foreach (Gizmo g in base.CompGetWornGizmosExtra()) yield return g;
            Apparel ap = parent as Apparel;
            Pawn wearer = ap != null ? ap.Wearer : null;
            if (wearer == null || !wearer.Spawned || wearer.Faction != Faction.OfPlayer || wearer.Downed) yield break;
            var cmd = new Command_Action
            {
                defaultLabel = "Sound the lament",
                defaultDesc = "The Feeder's scream, through its own bone. Every enemy within " + Mathf.RoundToInt(Props.radius) + " tiles is struck still, longest for those nearest, and half of the living ones break and run.",
                icon = parent.def.uiIcon,
                action = delegate { Sound(wearer); }
            };
            int left = readyTick - Find.TickManager.TicksGame;
            if (left > 0) cmd.Disable("Not ready: " + Mathf.CeilToInt(left / 60f) + " s");
            yield return cmd;
        }

        void Sound(Pawn wearer)
        {
            Map map = wearer.Map;
            if (map == null) return;
            readyTick = Find.TickManager.TicksGame + Props.cooldownTicks;
            SoundDef sd = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Feeder_RoarWeep");
            if (sd != null) sd.PlayOneShotOnCamera(map);
            if (map == Find.CurrentMap && Find.CameraDriver != null) Find.CameraDriver.shaker.DoShake(5f);
            FleckMaker.Static(wearer.DrawPos, map, FleckDefOf.PsycastAreaEffect, Props.radius * 0.5f);
            int struck = 0;
            foreach (Pawn q in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (q == wearer || q.Dead || !q.HostileTo(wearer) || Feeder.IsPart(q) || LeviathanSea.IsPart(q) || Mover.IsVehicle(q)) continue;
                float d = (q.Position - wearer.Position).LengthHorizontal;
                if (d > Props.radius) continue;
                float k = 1f - d / Props.radius;
                if (q.stances != null && q.stances.stunner != null) q.stances.stunner.StunFor(Mathf.RoundToInt(Mathf.Lerp(180f, 480f, k)), wearer, false, true, false);
                if (q.RaceProps != null && q.RaceProps.IsFlesh && q.mindState != null && Rand.Chance(0.5f))
                    q.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.PanicFlee, null, true);
                struck++;
            }
            Messages.Message(struck > 0 ? wearer.LabelShort + " sounds the lament: " + struck + " struck still." : wearer.LabelShort + " sounds the lament. No enemy is near enough to hear it.",
                wearer, MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
