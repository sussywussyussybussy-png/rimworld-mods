// The Beachcomber: the fourth leviathan, and the only friendly one. A decorator crab the size of a barn (his shell
// is eleven tiles across, his legs span nineteen) who lives in the deep water off your shore and comes up onto the
// beach to see what the tide - and you - have left there. He is the smallest of the four and by far the weakest,
// and unless you hurt him he means no harm at all.
//
// He is never still. He walks sideways on eight legs that each find their own footing; his eyes follow whatever
// moves; he clicks his claws, shifts his weight and fidgets even while the game is paused (CrabDrawer).
//
// What he does (each is a visit; he rises out of deep water as a shadow, wades in, and goes back the same way):
//   Combing   - the common one. He works along the beach: digs things up (and tosses some of them aside for you),
//               eats bodies that are not yours, stands and waves at your colonists, and TRADES: he takes a thing
//               left out under the open sky near the shore, sticks it on his shell, and leaves something of his own
//               in its place. What he has taken rides on his back where you can see it.
//   The rave  - on some evenings he comes ashore with a crowd of crablings and dances: claws up, on the beat of his
//               own tune (CrabMusic). Colonists with nothing better to do come and dance, and everyone near enough
//               to see it is happier for days.
//   The molt  - now and then he comes ashore to shed his shell. The old shell stays on the beach (take it apart for
//               chitin), everything he had stuck to it falls off for you to keep, and he rests beside it, soft and
//               helpless, before he goes.
//   Passing   - on a map with no beach he only crosses the seabed, a crab-shaped shadow; halfway he puts a claw up
//               out of the water and waves.
// He likes you better the more visits end well (and now and then leaves a pearl), and he sulks if you shoo him off.
// Select him to see what he is doing, or to shoo him away.
//
// If you hurt him he fights (CrabFight.cs). Everything here keeps to the sea level of the map (Bands).
using System;
using System.Collections.Generic;
using HarmonyLib;
using LudeonTK;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;
using Verse.Sound;

namespace OpenSeas
{
    public static class Crab
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                System.Reflection.MethodInfo stays = AccessTools.Method(AccessTools.TypeByName("RimWorldWaves.WavesApi"), "AddStaysInWater");
                if (stays != null) { Func<Pawn, bool> f = IsPartPawn; stays.Invoke(null, new object[] { f }); }
                h.Patch(AccessTools.Method(typeof(ReachabilityImmediate), "CanReachImmediate",
                    new[] { typeof(IntVec3), typeof(LocalTargetInfo), typeof(Map), typeof(PathEndMode), typeof(Pawn) }), null,
                    new HarmonyMethod(typeof(Crab), "Reach_Post"));
                CrabMusic.Patch(h);
                notes.Add("the Beachcomber: ready");
            }
            catch (Exception e) { Log.Error("[Open Seas] crab setup: " + e); notes.Add("the Beachcomber: FAILED"); }
        }

        static bool IsPartPawn(Pawn p) { return p is CrabPart; }

        // Melee: touching any part of his shell or claws counts.
        static void Reach_Post(IntVec3 start, LocalTargetInfo target, Map map, PathEndMode peMode, ref bool __result)
        {
            if (__result || !target.HasThing || !(target.Thing is CrabPart)) return;
            CrabSea s = CrabSea.For(map);
            if (s == null || !s.active) return;
            for (int i = 0; i < 9; i++)
                if (s.foot.Contains(start + GenAdj.AdjacentCellsAndInside[i])) { __result = true; return; }
        }
    }

    // His hitboxes: one in the middle of his shell, three around it, one on each claw. They have no AI and take no
    // damage themselves: every hit goes to his own health.
    public class CrabPart : Pawn
    {
        public override void PreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
        {
            absorbed = true;
            CrabSea s = CrabSea.For(MapHeld);
            if (s != null) s.TakeHit(dinfo, this);
        }

        public override void Kill(DamageInfo? dinfo, Hediff exactCulprit = null) { }

        public override string GetInspectString()
        {
            CrabSea s = CrabSea.For(MapHeld);
            if (s == null || !s.active) return "";
            return s.Describe();
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            CrabSea s = CrabSea.For(MapHeld);
            if (s == null || !s.active || s.visit == CrabSea.Visit.Fight || s.mode == CrabSea.Mode.Leave || s.mode == CrabSea.Mode.Sink) yield break;
            yield return new Command_Action
            {
                defaultLabel = "Shoo away",
                defaultDesc = "Your colonists shout, wave their arms and bang on things until the Beachcomber gives up and goes back into the sea. He will not be hurt, but he will sulk for a few days, and he likes you a little less for it.",
                icon = CrabTex.Shoo,
                action = delegate { s.Shoo(); }
            };
        }
    }

    [StaticConstructorOnStartup]
    public static class CrabTex
    {
        public static readonly Texture2D Shoo = ContentFinder<Texture2D>.Get("OpenSeas/Crab/Shoo", false) ?? BaseContent.BadTex;
        public static readonly Texture2D Rave = ContentFinder<Texture2D>.Get("OpenSeas/Crab/Castanets", false) ?? BaseContent.BadTex;
    }

    public class MentalState_CrabWrath : MentalState
    {
        public override RandomSocialMode SocialModeMax() { return RandomSocialMode.Off; }
    }

    // What the world remembers of him, and what he carries from map to map.
    public class CrabWorld : GameComponent
    {
        public int fondness;          // rises with every visit that ends well; a pearl at eight
        public int grudge;            // visits left in which he takes without paying
        public int visits;
        public bool shed;             // he has been beaten out of his shell once: next time is to the death
        public bool slain;
        public bool seenComb, seenRave, seenMolt, seenPass, seenTrade, lootFirst;
        public int lastMolt = -9999999;
        public List<Thing> hoard = new List<Thing>();
        public int hoardVersion;      // not saved: changes when the hoard changes (the drawer's cache)
        static int versions;          // counted across games, so that two saves never share a number

        public CrabWorld(Game game) { hoardVersion = ++versions; }

        public static CrabWorld Get { get { return Current.Game == null ? null : Current.Game.GetComponent<CrabWorld>(); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref fondness, "fondness");
            Scribe_Values.Look(ref grudge, "grudge");
            Scribe_Values.Look(ref visits, "visits");
            Scribe_Values.Look(ref shed, "shed");
            Scribe_Values.Look(ref slain, "slain");
            Scribe_Values.Look(ref seenComb, "seenComb");
            Scribe_Values.Look(ref seenRave, "seenRave");
            Scribe_Values.Look(ref seenMolt, "seenMolt");
            Scribe_Values.Look(ref seenPass, "seenPass");
            Scribe_Values.Look(ref seenTrade, "seenTrade");
            Scribe_Values.Look(ref lootFirst, "lootFirst");
            Scribe_Values.Look(ref lastMolt, "lastMolt", -9999999);
            Scribe_Collections.Look(ref hoard, "hoard", LookMode.Deep);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (hoard == null) hoard = new List<Thing>();
                hoard.RemoveAll(t => t == null || t.Destroyed);
                hoardVersion = ++versions;
            }
        }

        public void Stick(Thing t) { if (t == null) return; hoard.Add(t); hoardVersion = ++versions; }
        public Thing Unstick(int i) { if (i < 0 || i >= hoard.Count) return null; Thing t = hoard[i]; hoard.RemoveAt(i); hoardVersion = ++versions; return t; }
    }

    // A bubble he has blown: drifting from `from` to `at`, bursting on fireTick.
    public class CrabBubble : IExposable
    {
        public Vector3 from, at;
        public int launchTick, fireTick;
        public void ExposeData()
        {
            Scribe_Values.Look(ref from, "from");
            Scribe_Values.Look(ref at, "at");
            Scribe_Values.Look(ref launchTick, "launchTick");
            Scribe_Values.Look(ref fireTick, "fireTick");
        }
    }

    public partial class CrabSea : MapComponent
    {
        public enum Visit { None, Comb, Rave, Molt, Pass, Fight }
        public enum Mode
        {
            None, Arrive, Idle, Walk, Dig, Eat, Take, Rave, MoltStrain, MoltRest, Peek, Leave, Sink,
            // the fight (CrabFight.cs)
            Stalk, PinchWind, Pinch, SlamWind, Slam, ChargeWind, Charge, ChargeRest, BubbleWind, Bubbles,
            DropWind, Drop, BurrowDown, Burrowed, Burst, Flipped, Shed, Flee, Dying
        }

        // How often (mean days between, at the 100% setting). The rave is only rolled in the evening, the molt only
        // when his shell is old enough.
        const float CombMtbDays = 6f, RaveMtbDays = 16f, MoltMtbDays = 28f, PassMtbDays = 8f;
        const int RollEvery = 2500;
        public const float MaxHp = 5000f;
        public const float WalkSpeed = 0.045f, HurrySpeed = 0.075f, FleeSpeed = 0.115f;
        public const float BeatTicks = 3600f / 124f;       // the rave tune is 124 beats a minute
        public const int RaveTicks = 3300;
        const int FreshDays = 10;

        // ---- saved state
        public bool active;
        public Visit visit;
        public Mode mode, thenMode;
        public int modeTick, modeLen;
        public Vector3 pos;
        public float facing;                 // degrees, clockwise from north: where his front points
        public List<Vector3> path = new List<Vector3>();
        public int pathAt, peekAt = -1;
        public int skin;                     // CrabPaint.Old / Fresh / Soft
        public float hp = MaxHp;
        public float presence;               // 0 = not there (under the sand, or not yet risen), 1 = there
        public float emerge;                 // 0 = a shadow under deep water, 1 = out of it
        public int stepsLeft;
        public Thing focus;
        public Vector3 focusAt;
        public bool fromSand, crablingsOnly, peeked, soured;
        public int quietUntil;
        public int visitId;
        public int nextCall;
        public List<CrabBubble> bubbles = new List<CrabBubble>();

        // ---- not saved
        public CrabNav nav;
        public Pawn headPawn;
        public List<Pawn> segs = new List<Pawn>();
        public HashSet<IntVec3> foot = new HashSet<IntVec3>();
        public int clickTick = -999, clickClaw;       // the last time a claw snapped shut (the drawer shows it)
        public float moving;                           // cells a tick, lately (the drawer's gait, the scuttle sound)
        readonly HashSet<int> invited = new HashSet<int>();
        readonly HashSet<int> putDown = new HashSet<int>();     // what he has laid on the sand this visit: not his to take back
        bool partsChecked;
        int lastScuttle, lastText;

        static readonly Dictionary<int, CrabSea> byMap = new Dictionary<int, CrabSea>();

        public CrabSea(Map map) : base(map) { }

        public static CrabSea For(Map map)
        {
            if (map == null) return null;
            CrabSea s;
            if (byMap.TryGetValue(map.uniqueID, out s) && s.map == map) return s;
            s = map.GetComponent<CrabSea>();
            if (s != null) byMap[map.uniqueID] = s;
            return s;
        }

        // There is one of him: the map he is on now, if any.
        public static CrabSea Anywhere()
        {
            if (Find.Maps == null) return null;
            foreach (Map m in Find.Maps)
            {
                CrabSea s = For(m);
                if (s != null && s.active) return s;
            }
            return null;
        }

        public override void FinalizeInit() { byMap[map.uniqueID] = this; }
        public override void MapRemoved() { byMap.Remove(map.uniqueID); }

        public float HealthFrac { get { return Mathf.Clamp01(hp / MaxHp); } }
        public bool Peaceful { get { return active && visit != Visit.Fight; } }
        public bool Raving { get { return active && visit == Visit.Rave && mode == Mode.Rave; } }
        public bool Hidden { get { return crablingsOnly || mode == Mode.Burrowed; } }
        public Vector3 Fwd { get { float r = facing * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r)); } }
        public Vector3 Right { get { float r = facing * Mathf.Deg2Rad; return new Vector3(Mathf.Cos(r), 0f, -Mathf.Sin(r)); } }
        public Vector3 ToWorld(float x, float y) { return pos + Right * x + Fwd * y; }
        public Vector2 ToLocal(Vector3 w) { Vector3 d = w - pos; return new Vector2(Vector3.Dot(d, Right), Vector3.Dot(d, Fwd)); }
        public static float AngleOf(Vector3 d) { return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }
        public static IntVec3 CellOf(Vector3 v) { return new IntVec3(Mathf.FloorToInt(v.x), 0, Mathf.FloorToInt(v.z)); }
        public IntVec3 Cell { get { return CellOf(pos); } }
        // How far into the rave he is, in beats: from the tune itself while it plays, so the dance stays on it.
        public float Beat { get { float b; if (CrabMusic.BeatFor(this, out b)) return b; return modeTick / BeatTicks; } }
        // 0..1: the rave swelling up at its start and dying away at its end.
        public float RaveK { get { return mode != Mode.Rave ? 0f : Mathf.Clamp01(modeTick / 200f) * Mathf.Clamp01((modeLen - modeTick) / 200f); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref active, "active");
            Scribe_Values.Look(ref visit, "visit");
            Scribe_Values.Look(ref mode, "mode");
            Scribe_Values.Look(ref thenMode, "thenMode");
            Scribe_Values.Look(ref modeTick, "modeTick");
            Scribe_Values.Look(ref modeLen, "modeLen");
            Scribe_Values.Look(ref pos, "pos");
            Scribe_Values.Look(ref facing, "facing");
            Scribe_Collections.Look(ref path, "path", LookMode.Value);
            Scribe_Values.Look(ref pathAt, "pathAt");
            Scribe_Values.Look(ref peekAt, "peekAt", -1);
            Scribe_Values.Look(ref skin, "skin");
            Scribe_Values.Look(ref hp, "hp", MaxHp);
            Scribe_Values.Look(ref presence, "presence");
            Scribe_Values.Look(ref emerge, "emerge");
            Scribe_Values.Look(ref stepsLeft, "stepsLeft");
            Scribe_References.Look(ref focus, "focus");
            Scribe_Values.Look(ref focusAt, "focusAt");
            Scribe_Values.Look(ref fromSand, "fromSand");
            Scribe_Values.Look(ref crablingsOnly, "crablingsOnly");
            Scribe_Values.Look(ref peeked, "peeked");
            Scribe_Values.Look(ref soured, "soured");
            Scribe_Values.Look(ref quietUntil, "quietUntil");
            Scribe_Values.Look(ref visitId, "visitId");
            Scribe_Values.Look(ref nextCall, "nextCall");
            Scribe_Values.Look(ref takenValue, "takenValue");
            Scribe_Values.Look(ref takenLabel, "takenLabel");
            Scribe_Collections.Look(ref bubbles, "bubbles", LookMode.Deep);
            ExposeFight();
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (path == null) path = new List<Vector3>();
                if (bubbles == null) bubbles = new List<CrabBubble>();
                bubbles.RemoveAll(b => b == null);
                partsChecked = false;
            }
        }

        // ------------------------------------------------------------------ ticking
        public override void MapComponentTick()
        {
            int tick = Find.TickManager.TicksGame;
            if (!partsChecked)
            {
                partsChecked = true;
                ClearStrayParts();
            }
            if (!active)
            {
                if (tick % RollEvery == 977) { try { Roll(tick); } catch (Exception e) { Log.ErrorOnce("[Open Seas] crab roll: " + e, 81223201); } }
                return;
            }
            try
            {
                if (nav == null) EnsureNav(true);
                Vector3 before = pos;
                Step(tick);
                if (!active) return;
                moving = Mathf.Lerp(moving, (pos - before).magnitude, 0.2f);
                TickBubbles(tick);
                UpdateEmerge();
                PlaceParts(tick);
                Calls(tick);
                modeTick++;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] crab: " + e, 81223202); }
        }

        public override void MapComponentUpdate()
        {
            if (!active || Find.CurrentMap != map) return;
            try { CrabDrawer.Draw(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the crab: " + e, 81223203); }
        }

        void SetMode(Mode m) { mode = m; modeTick = -1; }
        void SetMode(Mode m, int len) { mode = m; modeTick = -1; modeLen = len; }

        void EnsureNav(bool fresh)
        {
            if (nav == null) { nav = new CrabNav(map); fresh = true; }
            if (fresh || Find.TickManager.TicksGame - nav.builtTick > 900) nav.Build();
        }

        // Something bigger is here, or on its way: he will not come, and if he is here he goes.
        public bool Crowded()
        {
            LeviathanSea whale = LeviathanSea.For(map);
            if (whale != null && whale.active) return true;
            FeederSea feeder = FeederSea.For(map);
            if (feeder != null && feeder.active) return true;
            GodSea god = GodSea.For(map);
            if (god != null && god.active) return true;
            Events ev = Events.For(map);
            if (ev != null && Tsunami.Any(ev)) return true;
            return false;
        }

        // ------------------------------------------------------------------ when he comes
        void Roll(int tick)
        {
            float set = OpenSeasMod.Settings.crab;
            if (set <= 0.001f || tick < quietUntil) return;
            CrabWorld w = CrabWorld.Get;
            if (w == null || w.slain) return;
            // under the sea: only to a level your people are on, and less often than he comes ashore
            bool under = Under;
            if (under ? !Deep.Peopled(map) : (!Sea.IsSeaMap(map) || Sea.IsDeckMap(map))) return;
            if (under && SulkingAbove(tick)) return;
            if (under) set *= DeepRate;
            if (map.mapPawns.FreeColonistsSpawnedCount <= 0) return;
            if (Crowded()) return;
            float hour = under ? HourHere() : GenLocalDate.HourFloat(map);
            bool evening = hour >= 18f && hour <= 22.5f;
            // the evening is 4.5 hours of the day: the rave's chance is packed into it
            if (evening && w.grudge <= 0 && Rand.MTBEventOccurs(RaveMtbDays * (4.5f / 24f) / set, 60000f, RollEvery)) { Begin(Visit.Rave, IntVec3.Invalid); return; }
            if (tick - w.lastMolt > 20 * 60000 && w.grudge <= 0 && hour >= 6f && hour <= 17f && Rand.MTBEventOccurs(MoltMtbDays * (11f / 24f) / set, 60000f, RollEvery)) { Begin(Visit.Molt, IntVec3.Invalid); return; }
            if (hour >= 5f && hour <= 20f && Rand.MTBEventOccurs(CombMtbDays * (15f / 24f) / set, 60000f, RollEvery)) { Begin(Visit.Comb, IntVec3.Invalid); return; }
            // under the sea he also crosses a level he could have stopped on (at the surface he passes only where there is no beach)
            if (under && hour >= 5f && hour <= 20f && Rand.MTBEventOccurs(PassMtbDays * (15f / 24f) / set, 60000f, RollEvery)) Begin(Visit.Pass, IntVec3.Invalid);
        }

        IntVec3 ColonyMiddle()
        {
            long x = 0, z = 0; int n = 0;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (!Bands.InSea(map, p.Position)) continue;
                x += p.Position.x; z += p.Position.z; n++;
            }
            if (n > 0) return new IntVec3((int)(x / n), 0, (int)(z / n));
            return Bands.SeaCenterCell(map);
        }

        // Starts a visit. `near`: where on the shore he should come up (invalid = near your colonists). False if this
        // map gives him nowhere to do it.
        public bool Begin(Visit v, IntVec3 near, bool onlyCrablings = false)
        {
            if (active || Anywhere() != null) return false;
            CrabWorld w = CrabWorld.Get;
            if (w == null) return false;
            EnsureNav(true);
            bool beach = nav.AnyBeach();
            if (!beach && v != Visit.Pass)
            {
                if (onlyCrablings || v == Visit.Fight) return false;
                v = Visit.Pass;
            }
            path.Clear(); pathAt = 0; peekAt = -1;
            fromSand = false; peeked = false; soured = false; crablingsOnly = false;
            focus = null; target = null;
            ResetFight();
            int tick = Find.TickManager.TicksGame;
            skin = tick - w.lastMolt < FreshDays * 60000 ? CrabPaint.Fresh : CrabPaint.Old;
            if (v == Visit.Pass)
            {
                if (!(Under ? PassRouteDeep() : PassRoute())) return false;
            }
            else if (Under)
            {
                // no shore and no deep water: in along the floor from the rim of the level (CrabDeep.cs)
                if (!DeepRoute(near, onlyCrablings)) return false;
            }
            else
            {
                IntVec3 like = near.IsValid ? near : ColonyMiddle();
                bool found = false;
                for (int k = 0; k < 8 && !found; k++)
                {
                    IntVec3 b = nav.BeachNear(like, near.IsValid ? 0f : 16f + 3f * k, 90);
                    if (!b.IsValid) continue;
                    nav.Flood(b);
                    IntVec3 deep = onlyCrablings ? IntVec3.Invalid : nav.DeepCell();
                    if (deep.IsValid)
                    {
                        List<Vector3> p = nav.PathTo(deep);
                        if (p == null || p.Count < 2) continue;
                        p.Reverse();
                        path = p;
                        pos = path[0];
                    }
                    else
                    {
                        // no deep water he can walk out of: he digs himself up out of the sand
                        fromSand = true;
                        pos = new Vector3(b.x + 0.5f, 0f, b.z + 0.5f);
                        path.Add(pos);
                    }
                    found = true;
                }
                if (!found) return false;
            }
            active = true;
            visit = v;
            visitId++;
            w.visits++;
            hp = MaxHp;                                          // visits are days apart: he has healed
            presence = 0f; emerge = 0f;
            if (Under) emerge = 1f;                              // nothing to rise out of: he is there, whole
            stepsLeft = Rand.RangeInclusive(4, 6);
            invited.Clear();
            putDown.Clear();
            facing = path.Count > 1 ? AngleOf(path[1] - path[0]) + 90f : Rand.Range(0f, 360f);
            nextCall = tick + 200;
            CrabDrawer.Forget();
            if (onlyCrablings)
            {
                crablingsOnly = true; presence = 1f; emerge = 1f;
                SetMode(Mode.Rave, 2400);
                CrabMusic.Prepare(false);
                return true;
            }
            MakeParts();
            SetMode(Mode.Arrive);
            if (v == Visit.Rave) CrabMusic.Prepare(false);
            Announce(v, w);
            return true;
        }

        bool PassRoute()
        {
            if (!nav.AnyWater()) return false;
            for (int k = 0; k < 6; k++)
            {
                IntVec3 a = IntVec3.Invalid;
                for (int j = 0; j < 300 && !a.IsValid; j++)
                {
                    int i = Rand.Range(0, nav.ok.Length);
                    if (nav.ok[i] && nav.water[i] && nav.offshore[i] >= CrabNav.DeepAt) a = nav.Cell(i);
                }
                if (!a.IsValid) return false;
                nav.Flood(a);
                IntVec3 b = IntVec3.Invalid;
                int bd = 0;
                for (int j = 0; j < 500; j++)
                {
                    int i = Rand.Range(0, nav.ok.Length);
                    if (nav.dist[i] > bd && nav.water[i] && nav.offshore[i] >= CrabNav.DeepAt) { bd = nav.dist[i]; b = nav.Cell(i); }
                }
                if (!b.IsValid || bd < 30) continue;
                List<Vector3> p = nav.PathTo(b);
                if (p == null) continue;
                path = p;
                pos = path[0];
                peekAt = path.Count / 2;
                // he waves where you can see it: the point of the route nearest your people
                IntVec3 mid = ColonyMiddle();
                float best = float.MaxValue;
                for (int i = 8; i < path.Count - 8; i++)
                {
                    float d = (path[i] - mid.ToVector3Shifted()).sqrMagnitude;
                    if (d < best) { best = d; peekAt = i; }
                }
                return true;
            }
            return false;
        }

        void Announce(Visit v, CrabWorld w)
        {
            if (Under) { AnnounceDeep(v, w); return; }
            LookTargets look = new LookTargets(CellOf(path.Count > 0 ? path[path.Count - 1] : pos), map);
            switch (v)
            {
                case Visit.Comb:
                    if (!w.seenComb)
                    {
                        w.seenComb = true;
                        Find.LetterStack.ReceiveLetter("The Beachcomber",
                            "A shadow the size of a barn is walking in along the seabed, sideways. Then it wades out of the shallows: a crab, eleven tiles across the shell, hung with barnacles, weed, an anchor and what looks like somebody's sea chest. It clicks its claws at you, twice, and starts turning over your beach.\n\n" +
                            "This is the Beachcomber. He means no harm. He digs things up (and loses interest in half of them), eats bodies that are not yours, and TRADES: he takes things left out under the open sky near the shore, sticks them on his shell, and leaves something of his own in their place. Keep what you treasure indoors.\n\n" +
                            "Select him to see what he is up to, or to shoo him away. Do not hurt him unless you mean it.",
                            LetterDefOf.NeutralEvent, look);
                    }
                    else Messages.Message(w.grudge > 0 ? "The Beachcomber is back on your shore. He has not forgiven you: he will take what he likes and leave nothing." : "The Beachcomber is wading in to comb your beach.", look, MessageTypeDefOf.NeutralEvent, false);
                    break;
                case Visit.Rave:
                    if (!w.seenRave)
                    {
                        w.seenRave = true;
                        Find.LetterStack.ReceiveLetter("Something is coming ashore, clicking",
                            "The Beachcomber is wading in out of the evening sea, and he is not alone: the water around his legs is boiling with crablings, hundreds of them, every one clicking in time.\n\n" +
                            "He has come to dance. Colonists with nothing better to do will go down and join in, and everyone near enough to watch will be the happier for it for days.",
                            LetterDefOf.PositiveEvent, look);
                    }
                    else Messages.Message("The Beachcomber is coming ashore with his crablings. There will be dancing.", look, MessageTypeDefOf.PositiveEvent, false);
                    break;
                case Visit.Molt:
                    if (!w.seenMolt)
                    {
                        w.seenMolt = true;
                        Find.LetterStack.ReceiveLetter("The Beachcomber has outgrown his shell",
                            "The Beachcomber is hauling himself up the beach, slowly, and his shell has gone dull and split along the back.\n\n" +
                            "He has come ashore to shed it. The old shell will be left where it falls - take it apart for its chitin - and everything he has stuck to it over the years comes off with it. Until his new shell hardens he is soft, slow and easy to kill. He is trusting you.",
                            LetterDefOf.PositiveEvent, look);
                    }
                    else Messages.Message("The Beachcomber is coming ashore to shed his shell.", look, MessageTypeDefOf.PositiveEvent, false);
                    break;
                case Visit.Pass:
                    if (!w.seenPass)
                    {
                        w.seenPass = true;
                        Find.LetterStack.ReceiveLetter("Something is walking on the seabed",
                            "A shadow is crossing the water below you: wide, flat, eight-legged, and walking sideways. It is not hunting. It seems to be going somewhere.\n\nThere is no beach here for it to come up on.",
                            LetterDefOf.NeutralEvent, look);
                    }
                    break;
            }
        }

        // ------------------------------------------------------------------ moving
        // The way from where he is to `goal` (or as near as he can get, within `slack` cells). False if he cannot.
        bool SetPath(IntVec3 goal, int slack)
        {
            EnsureNav(false);
            IntVec3 here = nav.NearestOk(Cell, 6);
            if (!here.IsValid) return false;
            nav.Flood(here);
            IntVec3 to = nav.Dist(goal) >= 0 ? goal : nav.NearestReached(goal, slack);
            if (!to.IsValid) return false;
            List<Vector3> p = nav.PathTo(to);
            if (p == null || p.Count == 0) return false;
            p[0] = pos;
            path = p; pathAt = 0;
            return true;
        }

        // One tick along his route. True once he is at its end.
        bool Advance(float speed, bool sideways)
        {
            if (path == null || path.Count == 0) return true;
            int last = path.Count - 1;
            while (pathAt < last && (path[pathAt] - pos).sqrMagnitude < 1.6f) pathAt++;
            Vector3 aim = path[Mathf.Min(pathAt + 2, last)];
            Vector3 d = aim - pos; d.y = 0f;
            float m = d.magnitude;
            if (pathAt >= last && m < 0.25f) return true;
            // cutting a corner he can reach the point he steers at without ever having come near the one he is
            // counting from: then he counts on from here
            if (m < 0.05f) { pathAt = Mathf.Min(pathAt + 2, last); return false; }
            float k = emerge < 0.5f ? 1.25f : 1f;                    // quicker along the seabed than up the beach
            float step = Mathf.Min(m, speed * k);
            if (m > 0.0001f)
            {
                pos += d / m * step;
                if (sideways)
                {
                    // crabs walk sideways: he turns his flank to where he is going (whichever flank is nearer)
                    float a = AngleOf(d);
                    float left = Mathf.Abs(Mathf.DeltaAngle(facing, a + 90f)), right = Mathf.Abs(Mathf.DeltaAngle(facing, a - 90f));
                    Turn(left < right ? a + 90f : a - 90f, 1.5f);
                }
            }
            return false;
        }

        // A walk that has taken far longer than its route is long: something is in his way that the route did not know of.
        bool Stuck { get { return modeTick > path.Count * 45 + 900; } }

        void Turn(float want, float rate) { facing = Mathf.MoveTowardsAngle(facing, want, rate); }
        void Face(Vector3 at, float rate) { Vector3 d = at - pos; d.y = 0f; if (d.sqrMagnitude > 0.5f) Turn(AngleOf(d), rate); }

        void UpdateEmerge()
        {
            // under the sea there is no waterline to come up through: his breath, and the silt he stirs
            if (Under) { emerge = 1f; DeepBreath(Find.TickManager.TicksGame); return; }
            float want = 1f;
            IntVec3 c = Cell;
            if (nav != null && nav.IsWater(c)) want = Mathf.Clamp01(1f - (nav.Offshore(c) - 2f) / 4f);
            if (visit == Visit.Fight && mode != Mode.Flee) want = Mathf.Max(want, 0.65f);       // fighting, he stands tall in the water
            emerge = Mathf.MoveTowards(emerge, want, 0.012f);
            // surfacing and going under break the water
            if (Find.CurrentMap == map && emerge > 0.02f && emerge < 0.98f && Find.TickManager.TicksGame % 9 == 0)
                Splash(ToWorld(Rand.Range(-5f, 5f), Rand.Range(-3.5f, 3f)), 2.2f);
        }

        // ------------------------------------------------------------------ the visit, tick by tick
        void Step(int tick)
        {
            if (visit == Visit.Fight) { StepFight(tick); return; }
            if (mode != Mode.Leave && mode != Mode.Sink && !crablingsOnly && tick % 120 == 0 && Crowded())
            {
                Messages.Message("The Beachcomber stops, tastes the water, and goes: something bigger is coming.", new LookTargets(Cell, map), MessageTypeDefOf.NeutralEvent, false);
                BeginLeave(true);
            }
            switch (mode)
            {
                case Mode.Arrive:
                    if (fromSand)
                    {
                        presence = Mathf.MoveTowards(presence, 1f, 1f / 150f);
                        if (modeTick % 12 == 0) Dust(ToWorld(Rand.Range(-5f, 5f), Rand.Range(-4f, 3f)), 2.4f);
                        if (modeTick == 0) { Play("OS_Crab_Dig"); Shake(1.2f); }
                        if (presence >= 1f) Arrived(tick);
                        break;
                    }
                    presence = Mathf.MoveTowards(presence, 1f, 1f / 120f);
                    if (visit == Visit.Pass && !peeked && pathAt >= peekAt) { peeked = true; SetMode(Mode.Peek, 420); break; }
                    if (Advance(visit == Visit.Molt ? WalkSpeed * 0.7f : WalkSpeed, true))
                    {
                        if (visit == Visit.Pass) SetMode(Mode.Sink, 90);
                        else Arrived(tick);
                    }
                    else if (Stuck) SetMode(Mode.Sink, 120);
                    break;

                case Mode.Peek:
                    if (modeTick == 150 || modeTick == 172 || modeTick == 262 || modeTick == 284) Click(1, 0.8f);
                    if (modeTick == 60) Splash(ToWorld(-4f, 5f), 4f);
                    if (modeTick >= modeLen) SetMode(Mode.Arrive);
                    break;

                case Mode.Walk:
                    if (focus != null && !FocusStillThere()) { NextActivity(tick); break; }
                    if (Advance(WalkSpeed, true))
                    {
                        Mode m = thenMode;
                        if (m == Mode.Dig) focusAt = ToWorld(0f, 6.4f);       // he digs in front of himself, wherever he ended up facing
                        SetMode(m, modeLen);
                    }
                    else if (Stuck) { focus = null; NextActivity(tick); }
                    break;

                case Mode.Idle:
                    {
                        Pawn who = NearestColonist(40f);
                        if (who != null) Face(who.DrawPos, 1.2f);
                        if (modeTick == 50 || modeTick == 66 || modeTick == 150 || modeTick == 166) Click(1, 0.7f);
                        if (modeTick >= modeLen) NextActivity(tick);
                    }
                    break;

                case Mode.Dig:
                    Face(focusAt, 2f);
                    if (modeTick % 22 == 0) Dust(focusAt + new Vector3(Rand.Range(-1.2f, 1.2f), 0f, Rand.Range(-1.2f, 1.2f)), 1.8f);
                    if (modeTick % 66 == 5) Play("OS_Crab_Dig", 0.8f);
                    if (modeTick >= modeLen) { DigUp(); NextActivity(tick); }
                    break;

                case Mode.Eat:
                    Face(focusAt, 2.5f);
                    if (!FocusStillThere()) { NextActivity(tick); break; }
                    if (modeTick % 40 == 20) Click(1, 0.6f);
                    if (modeTick == 200) EatFocus();
                    if (modeTick >= modeLen) NextActivity(tick);
                    break;

                case Mode.Take:
                    Face(focusAt, 2.5f);
                    if (modeTick < 90 && !FocusStillThere()) { NextActivity(tick); break; }
                    if (modeTick == 90) TakeFocus();
                    if (modeTick == 150) PayForIt();
                    if (modeTick >= modeLen) NextActivity(tick);
                    break;

                case Mode.Rave:
                    StepRave(tick);
                    break;

                case Mode.MoltStrain:
                    if (modeTick == 0 || modeTick == 200 || modeTick == 400) { Play("OS_Crab_Crack"); Shake(0.8f); }
                    if (modeTick >= modeLen) CastShell(tick);
                    break;

                case Mode.MoltRest:
                    if (modeTick >= modeLen) BeginLeave(false);
                    break;

                case Mode.Leave:
                    if (Advance(soured ? HurrySpeed : WalkSpeed, true) || Stuck) SetMode(Mode.Sink, fromSand || SinksIn ? 150 : 60);
                    break;

                case Mode.Sink:
                    presence = Mathf.MoveTowards(presence, 0f, 1f / Mathf.Max(1, modeLen));
                    if (SinksIn && modeTick % 10 == 0) Dust(ToWorld(Rand.Range(-5f, 5f), Rand.Range(-4f, 3f)), 2.4f);
                    if (modeTick == 0 && SinksIn) Play("OS_Crab_Dig");
                    if (presence <= 0f) End(true);
                    break;

                default:
                    BeginLeave(false);
                    break;
            }
        }

        void Arrived(int tick)
        {
            switch (visit)
            {
                case Visit.Rave:
                    SetMode(Mode.Rave, RaveTicks);
                    Play("OS_Crab_Call");
                    break;
                case Visit.Molt:
                    SetMode(Mode.MoltStrain, 600);
                    break;
                default:
                    Play("OS_Crab_Chitter", 0.8f);
                    if (visit == Visit.Comb) MaybeGift();
                    NextActivity(tick);
                    break;
            }
        }

        bool FocusStillThere() { return focus != null && focus.Spawned && focus.Map == map && (focus.Position.ToVector3Shifted() - focusAt).sqrMagnitude < 9f; }

        Pawn NearestColonist(float range)
        {
            Pawn best = null;
            float bd = range * range;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                float d = (p.DrawPos - pos).sqrMagnitude;
                if (d < bd) { bd = d; best = p; }
            }
            return best;
        }

        // ------------------------------------------------------------------ combing
        void NextActivity(int tick)
        {
            focus = null;
            if (visit != Visit.Comb) { BeginLeave(false); return; }
            if (stepsLeft-- <= 0) { BeginLeave(false); return; }
            float r = Rand.Value;
            if (r < 0.36f && TryTake()) return;
            if (r < 0.62f && TryEat()) return;
            if (r < 0.9f && TryDig()) return;
            SetMode(Mode.Idle, Rand.RangeInclusive(220, 360));
        }

        // After a Flood from where he stands: somewhere to stand `want` cells from `around`.
        IntVec3 StandNear(IntVec3 around, float want)
        {
            IntVec3 best = IntVec3.Invalid;
            float bs = 2.6f;
            for (int dz = -9; dz <= 9; dz++)
                for (int dx = -9; dx <= 9; dx++)
                {
                    IntVec3 c = new IntVec3(around.x + dx, 0, around.z + dz);
                    int d = nav.Dist(c);
                    if (d < 0) continue;
                    float s = Mathf.Abs(Mathf.Sqrt(dx * dx + dz * dz) - want) + d * 0.004f;
                    if (s < bs) { bs = s; best = c; }
                }
            return best;
        }

        bool WalkThen(IntVec3 stand, Mode then, int len)
        {
            if (!SetPath(stand, 2)) return false;
            thenMode = then; modeLen = len;
            mode = Mode.Walk; modeTick = -1;
            return true;
        }

        bool TryDig()
        {
            EnsureNav(false);
            IntVec3 here = nav.NearestOk(Cell, 6);
            if (!here.IsValid) return false;
            nav.Flood(here);
            for (int k = 0; k < 40; k++)
            {
                IntVec3 c = Cell + new IntVec3(Rand.RangeInclusive(-15, 15), 0, Rand.RangeInclusive(-15, 15));
                int d = nav.Dist(c);
                if (d < 5 || d > 30) continue;
                if (nav.IsWater(c) && nav.Offshore(c) > 1) continue;
                if (!WalkThen(c, Mode.Dig, Rand.RangeInclusive(260, 340))) continue;
                focusAt = c.ToVector3Shifted();
                focus = null;
                return true;
            }
            return false;
        }

        void DigUp()
        {
            IntVec3 at = CellOf(focusAt);
            float r = Rand.Value;
            if (r < 0.35f) return;                                  // a clam. He eats it.
            CrabWorld w = CrabWorld.Get;
            Thing find = CrabLoot.MakeFind(Rand.Range(25f, 110f));
            if (find == null) return;
            if (r < 0.55f && w != null && w.hoard.Count < CrabArt.SlotX.Length)
            {
                w.Stick(find);                                       // he likes this one
                return;
            }
            Thing placed;
            placed = PutDown(find, at);
            if (placed != null) Messages.Message("The Beachcomber digs up " + placed.LabelNoCount + " and tosses it aside.", new LookTargets(placed), MessageTypeDefOf.PositiveEvent, false);
        }

        bool TryEat()
        {
            EnsureNav(false);
            IntVec3 here = nav.NearestOk(Cell, 6);
            if (!here.IsValid) return false;
            nav.Flood(here);
            List<Thing> list = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            Corpse best = null;
            IntVec3 bestStand = IntVec3.Invalid;
            float bd = 60f * 60f;
            for (int i = 0; i < list.Count; i++)
            {
                Corpse c = list[i] as Corpse;
                if (c == null || !c.Spawned || c.InnerPawn == null || !Bands.InSea(map, c.Position) || Sheltered(c.Position)) continue;
                if (c.InnerPawn.Faction == Faction.OfPlayer || (c.InnerPawn.RaceProps != null && !c.InnerPawn.RaceProps.IsFlesh)) continue;
                float d = (c.DrawPos - pos).sqrMagnitude;
                if (d >= bd) continue;
                IntVec3 stand = StandNear(c.Position, 6f);
                if (!stand.IsValid) continue;
                bd = d; best = c; bestStand = stand;
            }
            if (best == null) return false;
            if (!WalkThen(bestStand, Mode.Eat, 250)) return false;
            focus = best; focusAt = best.Position.ToVector3Shifted();
            return true;
        }

        void EatFocus()
        {
            Corpse c = focus as Corpse;
            if (c == null || !c.Spawned) return;
            IntVec3 at = c.Position;
            string what = c.InnerPawn != null ? c.InnerPawn.LabelShort : "body";
            c.Destroy(DestroyMode.Vanish);
            FilthMaker.TryMakeFilth(at, map, ThingDefOf.Filth_Blood, 2);
            Messages.Message("The Beachcomber picks the " + what + " clean.", new LookTargets(at, map), MessageTypeDefOf.NeutralEvent, false);
            focus = null;
        }

        // What he might take: something lying out under the sky near the water, worth having and not worth a war.
        bool Takeable(Thing t)
        {
            if (t == null || !t.Spawned || t.Destroyed || t.def.category != ThingCategory.Item || t is Corpse || t is MinifiedThing) return false;
            if (putDown.Contains(t.thingIDNumber)) return false;
            if (t.def.destroyOnDrop || !t.def.EverHaulable) return false;
            if (t.questTags != null && t.questTags.Count > 0) return false;
            IntVec3 c = t.Position;
            if (!Bands.InSea(map, c) || Sheltered(c)) return false;
            if (!nav.IsWater(c) && nav.Inland(c) > CrabNav.MaxInland) return false;
            float unit = t.MarketValue;
            if (unit < 0.5f || unit > 700f) return false;
            if (unit * t.stackCount < 12f) return false;
            if (map.reservationManager.IsReservedByAnyoneOf(t, Faction.OfPlayer)) return false;
            return true;
        }

        bool TryTake()
        {
            CrabWorld w = CrabWorld.Get;
            if (w == null) return false;
            EnsureNav(false);
            IntVec3 here = nav.NearestOk(Cell, 6);
            if (!here.IsValid) return false;
            nav.Flood(here);
            List<Thing> list = map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver);
            Thing best = null;
            IntVec3 bestStand = IntVec3.Invalid;
            float bs = 0f;
            for (int i = 0; i < list.Count; i++)
            {
                Thing t = list[i];
                if ((t.Position.ToVector3Shifted() - pos).sqrMagnitude > 45f * 45f || !Takeable(t)) continue;
                float s = Rand.Value + (t.def.IsWeapon || t.def.IsApparel || t.def.IsArt ? 0.4f : 0f);       // he likes things with a shape to them
                if (s <= bs) continue;
                IntVec3 stand = StandNear(t.Position, 6f);
                if (!stand.IsValid) continue;
                bs = s; best = t; bestStand = stand;
            }
            if (best == null) return false;
            if (!WalkThen(bestStand, Mode.Take, 210)) return false;
            focus = best; focusAt = best.Position.ToVector3Shifted();
            return true;
        }

        float takenValue;
        string takenLabel;

        void TakeFocus()
        {
            CrabWorld w = CrabWorld.Get;
            Thing t = focus;
            takenValue = 0f; takenLabel = null;
            if (w == null || t == null || !t.Spawned) return;
            float unit = Mathf.Max(0.01f, t.MarketValue);
            int n = Mathf.Clamp(Mathf.FloorToInt(420f / unit), 1, t.stackCount);
            Thing got = n < t.stackCount ? t.SplitOff(n) : t;
            if (got.Spawned) got.DeSpawn(DestroyMode.Vanish);
            takenValue = unit * got.stackCount;
            takenLabel = got.LabelNoCount + (got.stackCount > 1 ? " x" + got.stackCount : "");
            Click(1, 0.9f);
            // his back is only so big: the oldest thing on it makes room, and is what he pays with
            w.Stick(got);
            focus = null;
        }

        void PayForIt()
        {
            CrabWorld w = CrabWorld.Get;
            if (w == null || takenLabel == null) return;
            IntVec3 at = CellOf(focusAt);
            LookTargets look = new LookTargets(at, map);
            if (w.grudge > 0)
            {
                Messages.Message("The Beachcomber takes the " + takenLabel + " and leaves nothing. He has not forgiven you.", look, MessageTypeDefOf.NegativeEvent, false);
                DropOverflow(w, at);
                return;
            }
            Thing pay = null;
            if (w.hoard.Count > CrabArt.SlotX.Length - 2 || (w.hoard.Count > 4 && Rand.Chance(0.3f))) pay = w.Unstick(0);
            if (pay == null) pay = CrabLoot.MakeFind(takenValue * Rand.Range(0.8f, 1.6f) + w.fondness * 6f);
            DropOverflow(w, at);
            if (pay == null) return;
            Thing placed = PutDown(pay, at);
            string got = placed != null ? placed.LabelNoCount + (placed.stackCount > 1 ? " x" + placed.stackCount : "") : "something";
            if (!w.seenTrade)
            {
                w.seenTrade = true;
                Find.LetterStack.ReceiveLetter("The Beachcomber trades",
                    "The Beachcomber has picked up the " + takenLabel + ", turned it over twice, and stuck it on his shell. In its place he has put down " + got + ", carefully, and patted it.\n\n" +
                    "He thinks this is fair. It usually is, more or less. What he takes rides on his back, and he pays with older pieces of his collection as often as with things he has dug up - so you may see it again.",
                    LetterDefOf.NeutralEvent, placed != null ? new LookTargets(placed) : look);
            }
            else Messages.Message("The Beachcomber takes the " + takenLabel + " and leaves " + got + " in its place.", placed != null ? new LookTargets(placed) : look, MessageTypeDefOf.NeutralEvent, false);
        }

        // Lays something on the ground at (or as near as can be to) a cell - his own, if that one is off the map or
        // out of this sea - and remembers that it was he who put it there.
        Thing PutDown(Thing t, IntVec3 at)
        {
            if (t == null) return null;
            if (!at.InBounds(map) || !Bands.InSea(map, at)) at = DropCell;
            Thing placed;
            if (!GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near, out placed)) return null;
            if (placed == null) placed = t;
            putDown.Add(placed.thingIDNumber);
            return placed;
        }

        void DropOverflow(CrabWorld w, IntVec3 at)
        {
            while (w.hoard.Count > CrabArt.SlotX.Length)
            {
                Thing old = w.Unstick(0);
                if (old != null && !old.Destroyed) PutDown(old, at);
            }
        }

        // ------------------------------------------------------------------ the rave
        void StepRave(int tick)
        {
            if (!crablingsOnly)
            {
                Pawn who = NearestColonist(45f);
                if (who != null && modeTick % 300 < 60) Face(who.DrawPos, 0.8f);
            }
            if (modeTick % 90 == 30) Invite();
            if (modeTick % 240 == 60) Cheer();
            if (Under) RaveBubbles();
            if (modeTick >= modeLen)
            {
                CrabWorld w = CrabWorld.Get;
                if (crablingsOnly) { Messages.Message(Under ? "The crablings click once more, all together, and scatter into the dark water." : "The crablings click once more, all together, and pour back into the sea.", new LookTargets(Cell, map), MessageTypeDefOf.NeutralEvent, false); End(false); return; }
                Click(0, 1f); Click(1, 1f);
                Play("OS_Crab_Snap");
                if (w != null && Rand.Chance(0.6f))
                {
                    Thing favour = CrabLoot.MakeFind(Rand.Range(60f, 160f) + w.fondness * 10f);
                    Thing placed = null;
                    if (favour != null) placed = PutDown(favour, CellOf(ToWorld(0f, 6f)));
                    if (placed != null) Messages.Message("The dance is over. The Beachcomber leaves " + placed.LabelNoCount + " on the sand for his hosts.", new LookTargets(placed), MessageTypeDefOf.PositiveEvent, false);
                }
                else Messages.Message("The dance is over. The Beachcomber bows, as far as a crab can, and goes.", new LookTargets(Cell, map), MessageTypeDefOf.NeutralEvent, false);
                if (w != null) w.fondness++;
                BeginLeave(false);
            }
        }

        // Colonists who are free to come down and dance. Each is asked once a rave.
        void Invite()
        {
            JobDef jd = DefDatabase<JobDef>.GetNamedSilentFail("OS_CrabRaveDance");
            if (jd == null) return;
            foreach (Pawn p in new List<Pawn>(map.mapPawns.FreeColonistsSpawned))
            {
                if (invited.Contains(p.thingIDNumber)) continue;
                if ((p.DrawPos - pos).sqrMagnitude > 50f * 50f) continue;
                if (p.Drafted || p.Downed || p.InMentalState || !p.Awake() || p.jobs == null || p.needs == null || p.needs.joy == null) continue;
                if (p.CurJob != null && p.CurJob.playerForced) continue;
                if (p.CurJobDef != null && !p.CurJobDef.casualInterruptible) continue;      // surgery, carrying someone, a fight
                if (p.InBed() || p.GetLord() != null) continue;
                if (p.timetable != null && (p.timetable.CurrentAssignment == TimeAssignmentDefOf.Work || p.timetable.CurrentAssignment == TimeAssignmentDefOf.Sleep)) continue;
                if (p.needs.joy.CurLevel > 0.9f) continue;
                if (Under && !DeepSafe(p)) continue;                 // nobody is called out into water they cannot be in
                invited.Add(p.thingIDNumber);
                if (!Rand.Chance(0.75f)) continue;
                IntVec3 spot = DanceSpot(p);
                if (!spot.IsValid) continue;
                Job job = JobMaker.MakeJob(jd, spot);
                job.locomotionUrgency = LocomotionUrgency.Jog;
                p.jobs.StartJob(job, JobCondition.InterruptOptional);
            }
        }

        IntVec3 DanceSpot(Pawn p)
        {
            for (int k = 0; k < 30; k++)
            {
                float a = Rand.Range(0f, 360f) * Mathf.Deg2Rad, r = Rand.Range(9.5f, 13.5f);
                IntVec3 c = CellOf(pos + new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r));
                if (!c.InBounds(map) || !c.Standable(map) || (!Under && Powers.IsWater(c, map))) continue;
                if (c.GetFirstPawn(map) != null) continue;
                if (!p.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                return c;
            }
            return IntVec3.Invalid;
        }

        // Everyone near enough to see it is the happier for it.
        void Cheer()
        {
            ThoughtDef td = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CrabRave");
            if (td == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsAndPrisonersSpawned)
            {
                if ((p.DrawPos - pos).sqrMagnitude > 38f * 38f || !p.Awake()) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(td);
            }
        }

        // ------------------------------------------------------------------ the molt
        // The shell comes off: it stays where it fell, with everything that was stuck to it.
        void CastShell(int tick)
        {
            CrabWorld w = CrabWorld.Get;
            IntVec3 at = DropCell;
            Thing shell = CrabLoot.DropShell(map, at, facing, w);
            skin = CrabPaint.Soft;
            if (w != null) { w.lastMolt = tick; w.fondness++; }
            Play("OS_Crab_Crack"); Play("OS_Crab_Blub");
            Shake(1.5f);
            Messages.Message("The Beachcomber backs out of his old shell. It lies on the " + (Under ? "sea floor" : "beach") + " with everything he had stuck to it; he is soft and helpless beside it.", shell != null ? new LookTargets(shell) : new LookTargets(at, map), MessageTypeDefOf.PositiveEvent, false);
            // he drags himself a little way off and rests
            IntVec3 here = nav.NearestOk(at, 6);
            if (here.IsValid)
            {
                nav.Flood(here);
                for (int k = 0; k < 30; k++)
                {
                    IntVec3 c = at + new IntVec3(Rand.RangeInclusive(-10, 10), 0, Rand.RangeInclusive(-10, 10));
                    int d = nav.Dist(c);
                    if (d < 7 || d > 14 || nav.IsWater(c)) continue;
                    if (WalkThen(c, Mode.MoltRest, 1500)) return;
                }
            }
            SetMode(Mode.MoltRest, 1500);
        }

        // ------------------------------------------------------------------ going
        public void Shoo()
        {
            if (!active || visit == Visit.Fight || mode == Mode.Leave || mode == Mode.Sink) return;
            CrabWorld w = CrabWorld.Get;
            if (w != null) w.fondness = Mathf.Max(0, w.fondness - 1);
            quietUntil = Find.TickManager.TicksGame + 3 * 60000;
            Messages.Message(Under ? "The Beachcomber gathers himself up, clicks once - rudely - and goes." : "The Beachcomber gathers himself up, clicks once - rudely - and goes back to the sea.", new LookTargets(Cell, map), MessageTypeDefOf.NeutralEvent, false);
            Play("OS_Crab_Chitter");
            BeginLeave(true);
        }

        void BeginLeave(bool sour)
        {
            if (mode == Mode.Leave || mode == Mode.Sink) return;
            soured = sour;
            focus = null;
            if (crablingsOnly) { End(false); return; }
            if (Under && !Cell.InBounds(map)) { SetMode(Mode.Sink, 60); return; }       // not yet in over the rim: he only turns back
            EnsureNav(false);
            IntVec3 here = nav.NearestOk(Cell, 8);
            if (here.IsValid)
            {
                nav.Flood(here);
                if (Under)
                {
                    // no deep water to go down into: out over the rim of the level, the way he came
                    List<Vector3> out2 = RimRoute();
                    if (out2 != null) { path = out2; pathAt = 0; SetMode(Mode.Leave); return; }
                }
                IntVec3 deep = nav.DeepCell();
                if (deep.IsValid)
                {
                    List<Vector3> p = nav.PathTo(deep);
                    if (p != null && p.Count > 0) { p[0] = pos; path = p; pathAt = 0; SetMode(Mode.Leave); return; }
                }
            }
            SetMode(Mode.Sink, 150);       // nowhere to walk to: down into the sand
        }

        // The visit is over. well: it ended in peace (he likes you a little better for it).
        void End(bool well)
        {
            CrabWorld w = CrabWorld.Get;
            if (w != null && well && visit != Visit.Fight && visit != Visit.Pass && !soured)
            {
                if (w.grudge > 0) w.grudge--;
                else if (visit == Visit.Comb) w.fondness++;
            }
            active = false;
            visit = Visit.None; mode = Mode.None;
            crablingsOnly = false;
            bubbles.Clear();
            path.Clear();
            focus = null; target = null;
            RemoveParts();
            CrabDrawer.Forget();
        }

        // At eight he brings you a pearl. Called as he arrives on a combing visit.
        void MaybeGift()
        {
            CrabWorld w = CrabWorld.Get;
            if (w == null || w.fondness < 8) return;
            ThingDef pd = DefDatabase<ThingDef>.GetNamedSilentFail("OS_CrabPearl");
            if (pd == null) return;
            w.fondness = 0;
            Thing placed = PutDown(ThingMaker.MakeThing(pd), CellOf(ToWorld(0f, 6f)));
            Find.LetterStack.ReceiveLetter("A gift from the Beachcomber",
                "The Beachcomber has come straight " + (Under ? "across the sea floor" : "up the beach") + " to your people, opened his smaller claw, and put something down on the sand: a pearl the size of a fist, still in half of the shell it grew in.\n\nHe waits until someone has looked at it. Then he goes about his business.",
                LetterDefOf.PositiveEvent, placed != null ? new LookTargets(placed) : new LookTargets(Cell, map));
        }

        // ------------------------------------------------------------------ his body on the map
        public const int PartCount = 6;      // 0 the middle of the shell; 1 left, 2 right, 3 back; 4 the crusher, 5 the cutter

        void MakeParts()
        {
            RemoveParts();
            StripIsekaiRanks();
            PawnKindDef hk = DefDatabase<PawnKindDef>.GetNamedSilentFail("OS_Crab");
            PawnKindDef bk = DefDatabase<PawnKindDef>.GetNamedSilentFail("OS_CrabBody");
            if (hk == null || bk == null) return;
            headPawn = PawnGenerator.GeneratePawn(hk, null);
            for (int i = 1; i < PartCount; i++) segs.Add(PawnGenerator.GeneratePawn(bk, null));
        }

        void RemoveParts()
        {
            foot.Clear();
            if (headPawn != null) Discard(headPawn);
            foreach (Pawn p in segs) Discard(p);
            headPawn = null;
            segs.Clear();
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
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned) if (p is CrabPart) stray.Add(p);
            foreach (Pawn p in stray) Discard(p);
        }

        static void StripIsekaiRanks()
        {
            foreach (string dn in new[] { "OS_Crab", "OS_CrabBody" })
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(dn);
                if (d == null || d.comps == null) continue;
                d.comps.RemoveAll(cp => cp != null && cp.GetType().Name == "CompProperties_MobRank");
                if (d.inspectorTabs != null) d.inspectorTabs.RemoveAll(t => t != null && t.FullName != null && t.FullName.StartsWith("IsekaiLeveling"));
                if (d.inspectorTabsResolved != null) d.inspectorTabsResolved.RemoveAll(t => t != null && t.GetType().FullName.StartsWith("IsekaiLeveling"));
            }
        }

        // He can be touched only while he is really there: out of the deep water, and not under the sand.
        public bool Touchable { get { return active && !Hidden && presence > 0.6f && emerge > 0.45f && mode != Mode.Dying && mode != Mode.BurrowDown; } }

        void PlaceParts(int tick)
        {
            if (!Touchable)
            {
                if (headPawn != null && headPawn.Spawned) headPawn.DeSpawn(DestroyMode.Vanish);
                foreach (Pawn p in segs) if (p != null && p.Spawned) p.DeSpawn(DestroyMode.Vanish);
                foot.Clear();
                return;
            }
            if (headPawn == null || headPawn.Destroyed)
            {
                if (tick % 120 == 0 || headPawn == null) MakeParts();
                if (headPawn == null) return;
            }
            if (tick % 5 == 0) ComputeFootprint();
            Place(headPawn, ToWorld(0f, 0.6f));
            if (segs.Count >= PartCount - 1)
            {
                Place(segs[0], ToWorld(-3.2f, -0.4f));
                Place(segs[1], ToWorld(3.2f, -0.4f));
                Place(segs[2], ToWorld(0f, -2.6f));
                Place(segs[3], ClawMiddle(0));
                Place(segs[4], ClawMiddle(1));
            }
            bool hostile = visit == Visit.Fight && foePlayer && mode != Mode.Flee;
            SetHostile(headPawn, hostile);
            foreach (Pawn p in segs) SetHostile(p, hostile);
        }

        void Place(Pawn p, Vector3 v)
        {
            if (p == null || p.Destroyed) return;
            if (Under) v = ClearOfRock(v);                       // never into rock or a wall
            IntVec3 c = CellOf(v);
            if (!c.InBounds(map) || !Bands.InSea(map, c)) { if (p.Spawned) p.DeSpawn(DestroyMode.Vanish); return; }
            if (!p.Spawned) { GenSpawn.Spawn(p, c, map); return; }
            if (p.Position != c)
            {
                if (p.pather != null) p.pather.StopDead();
                p.Position = c;
            }
        }

        void ComputeFootprint()
        {
            foot.Clear();
            for (float y = CrabArt.Back; y <= CrabArt.Front + 0.01f; y += 0.9f)
            {
                float half = CrabArt.HalfAt(y);
                for (float x = -half; x <= half + 0.01f; x += 0.9f) AddFoot(ToWorld(x, y));
            }
            for (int c = 0; c < 2; c++)
            {
                Vector3 elbow, tip;
                ClawWorld(c, out elbow, out tip);
                for (float t = 0f; t <= 1.001f; t += 0.25f) AddFoot(Vector3.Lerp(elbow, tip, t));
            }
        }

        void AddFoot(Vector3 q)
        {
            IntVec3 c = CellOf(q);
            if (c.InBounds(map)) foot.Add(c);
        }

        static MentalStateDef wrath;

        static void SetHostile(Pawn p, bool on)
        {
            if (p == null || !p.Spawned || p.mindState == null || p.mindState.mentalStateHandler == null) return;
            if (wrath == null) wrath = DefDatabase<MentalStateDef>.GetNamedSilentFail("OS_CrabWrath") ?? MentalStateDefOf.Manhunter;
            bool angry = p.MentalStateDef == wrath;
            if (on && !angry) p.mindState.mentalStateHandler.TryStartMentalState(wrath, null, true, true, false, null, true, false, false);
            else if (!on && p.MentalState != null) p.MentalState.RecoverFromState();
        }

        // ------------------------------------------------------------------ his claws
        // Where a claw's tip is reaching and how far its finger is open (degrees), in his own space (x across, his
        // right is +; y along, his front is +). c: 0 = his right (the crusher), 1 = his left (the cutter). lift: 0..1,
        // how high it is raised (drawn bigger, its shadow further off). A plain function of what he is doing, so the
        // drawer and the hit tests agree; the drawer smooths it and adds his fidgeting.
        public void ClawPose(int c, out Vector2 tip, out float open, out float lift)
        {
            float side = c == 0 ? 1f : -1f;
            tip = new Vector2(CrabArt.RestTipX[c], CrabArt.RestTipY[c]);
            open = 9f; lift = 0f;
            float t = modeTick;
            switch (mode)
            {
                case Mode.Arrive: case Mode.Walk: case Mode.Leave: case Mode.Stalk: case Mode.Flee: case Mode.Sink:
                    tip = new Vector2(side * 2.6f, 5.7f); open = 6f;
                    break;
                case Mode.Idle: case Mode.Peek:
                    if (c == 1)
                    {
                        // the wave
                        tip = new Vector2(-6.4f + 1.3f * Mathf.Sin(t * 0.16f), 6.0f + 0.5f * Mathf.Cos(t * 0.16f));
                        open = 30f; lift = 0.5f;
                    }
                    break;
                case Mode.Dig:
                    {
                        // one claw, then the other, stabs down in front of him and drags back
                        int which = ((int)(t / 22f)) % 2;
                        float k = (t % 22f) / 22f;
                        if (which == c) { tip = new Vector2(side * (0.4f + 1.2f * k), 7.4f - 2.6f * k); open = 26f * (1f - k); }
                        else { tip = new Vector2(side * 2.0f, 5.2f); open = 14f; lift = 0.3f; }
                    }
                    break;
                case Mode.Eat:
                    if (c == 1)
                    {
                        // out to the body, back to his mouth, again
                        float k = (t % 40f) / 40f;
                        Vector2 at = ClampReach(1, ToLocal(focusAt));
                        Vector2 mouth = new Vector2(-0.3f, 4.0f);
                        tip = k < 0.5f ? Vector2.Lerp(mouth, at, Smooth(k * 2f)) : Vector2.Lerp(at, mouth, Smooth(k * 2f - 1f));
                        open = k < 0.5f ? 30f : 3f;
                    }
                    break;
                case Mode.Take:
                    if (c == 1)
                    {
                        Vector2 at = ClampReach(1, ToLocal(focusAt));
                        Vector2 back = new Vector2(-1.4f, 3.4f);
                        if (t < 90f) { tip = Vector2.Lerp(new Vector2(CrabArt.RestTipX[1], CrabArt.RestTipY[1]), at, Smooth(t / 70f)); open = 36f; }
                        else if (t < 130f) { tip = Vector2.Lerp(at, back, Smooth((t - 90f) / 40f)); open = 2f; lift = 0.4f; }
                        else if (t < 175f) { tip = Vector2.Lerp(back, at, Smooth((t - 130f) / 30f)); open = t < 150f ? 2f : 30f; lift = 0.2f; }
                        else { tip = Vector2.Lerp(at, new Vector2(CrabArt.RestTipX[1], CrabArt.RestTipY[1]), Smooth((t - 175f) / 30f)); open = 12f; }
                    }
                    break;
                case Mode.Rave:
                    {
                        float b = Beat;
                        float bounce = Mathf.Abs(Mathf.Sin(b * Mathf.PI));
                        float sway = Mathf.Sin(b * Mathf.PI * 0.5f);
                        tip = new Vector2(side * (6.6f + 0.5f * sway * side), 5.4f + 1.5f * bounce);
                        float off = b - Mathf.Floor(b);
                        open = off > 0.5f && off < 0.75f ? 2f : 34f;         // snap on the off-beat
                        lift = 0.6f + 0.4f * bounce;
                    }
                    break;
                case Mode.MoltStrain:
                    tip = new Vector2(side * (5.6f + 0.25f * Mathf.Sin(t * 0.9f)), 2.6f); open = 20f;
                    break;
                case Mode.MoltRest:
                    tip = new Vector2(side * 3.2f, 5.0f); open = 4f;
                    break;
                default:
                    FightClawPose(c, side, t, ref tip, ref open, ref lift);
                    break;
            }
        }

        public static float Smooth(float x) { x = Mathf.Clamp01(x); return x * x * (3f - 2f * x); }

        // No further than the claw can reach from its shoulder, and not behind him.
        public static Vector2 ClampReach(int c, Vector2 p)
        {
            float side = c == 0 ? 1f : -1f;
            Vector2 sh = new Vector2(CrabArt.ShoulderX * side, CrabArt.ShoulderY);
            Vector2 d = p - sh;
            float max = CrabArt.ArmLen + CrabArt.ClawLen[c] - 0.15f, min = Mathf.Abs(CrabArt.ArmLen - CrabArt.ClawLen[c]) + 0.3f;
            float m = d.magnitude;
            if (m < 0.001f) return sh + new Vector2(0f, min);
            if (m > max) d *= max / m; else if (m < min) d *= min / m;
            p = sh + d;
            if (p.y < 1.2f) p.y = 1.2f;
            return p;
        }

        // Two bones from a to t: the joint (j) and where the end really gets to (e). bend: +1 / -1, the side the
        // joint goes to.
        public static void Reach(Vector2 a, Vector2 t, float l1, float l2, float bend, out Vector2 j, out Vector2 e)
        {
            Vector2 d = t - a;
            float m = d.magnitude;
            float max = l1 + l2 - 0.05f, min = Mathf.Abs(l1 - l2) + 0.05f;
            float dd = Mathf.Clamp(m, min, max);
            if (m < 0.0001f) { d = new Vector2(1f, 0f); m = 1f; }
            d /= m;
            float al = (l1 * l1 - l2 * l2 + dd * dd) / (2f * dd), hh = Mathf.Sqrt(Mathf.Max(0f, l1 * l1 - al * al));
            j = new Vector2(a.x + d.x * al - d.y * hh * bend, a.y + d.y * al + d.x * hh * bend);
            e = a + d * dd;
        }

        // A claw on the map: its elbow (where the claw itself begins) and its tip.
        public void ClawWorld(int c, out Vector3 elbow, out Vector3 tip)
        {
            Vector2 want; float open, lift;
            ClawPose(c, out want, out open, out lift);
            float side = c == 0 ? 1f : -1f;
            Vector2 j, e;
            Reach(new Vector2(CrabArt.ShoulderX * side, CrabArt.ShoulderY), want, CrabArt.ArmLen, CrabArt.ClawLen[c], -side, out j, out e);
            elbow = ToWorld(j.x, j.y); tip = ToWorld(e.x, e.y);
        }

        Vector3 ClawMiddle(int c)
        {
            Vector3 elbow, tip;
            ClawWorld(c, out elbow, out tip);
            return (elbow + tip) * 0.5f;
        }

        // A claw snaps shut: the sound, and the drawer shows it.
        void Click(int claw, float volume)
        {
            clickTick = Find.TickManager.TicksGame; clickClaw = claw;
            if (emerge > 0.3f || mode == Mode.Peek) Play(claw == 0 ? "OS_Crab_Snap" : "OS_Crab_Click", volume);
        }

        // ------------------------------------------------------------------ voice, water, sand, screen
        void Calls(int tick)
        {
            if (Hidden || presence < 0.5f) return;
            if (moving > 0.02f && emerge > 0.5f && tick - lastScuttle > 46)
            {
                lastScuttle = tick;
                Play("OS_Crab_Scuttle", Mathf.Clamp01(moving / 0.12f) * 0.5f + 0.2f);
            }
            if (tick < nextCall) return;
            if (visit == Visit.Fight) { nextCall = tick + Rand.RangeInclusive(260, 520); if (mode == Mode.Stalk) Play("OS_Crab_Chitter", 0.9f); return; }
            nextCall = tick + Rand.RangeInclusive(240, 620);
            if (mode == Mode.Rave || mode == Mode.Sink || emerge < 0.3f) return;
            if (mode == Mode.MoltRest) { Play("OS_Crab_Blub", 0.5f); return; }
            if (Rand.Chance(0.35f)) Play("OS_Crab_Chitter", 0.55f);
            else { Click(Rand.Bool ? 0 : 1, 0.55f); }
        }

        void Play(string def, float volume = 1f)
        {
            if (Find.CurrentMap != map) return;
            SoundDef sd = DefDatabase<SoundDef>.GetNamedSilentFail(def);
            if (sd == null) return;
            if (volume >= 0.999f) sd.PlayOneShotOnCamera(map);
            else
            {
                SoundInfo info = SoundInfo.OnCamera(MaintenanceType.None);
                info.volumeFactor = Mathf.Max(0.05f, volume);
                sd.PlayOneShot(info);
            }
        }

        void Shake(float mag)
        {
            if (Find.CurrentMap == map && Find.CameraDriver != null && Find.CameraDriver.shaker != null) Find.CameraDriver.shaker.DoShake(mag);
        }

        void Dust(Vector3 at, float size)
        {
            if (Find.CurrentMap != map) return;
            if (Under)
            {
                // under the sea what he kicks up is silt, and the air that was in it
                Deep.Silt(at, map, size * 0.6f, 1);
                if (Rand.Chance(0.5f)) Deep.Bubbles(at, map, size * 0.4f, 2);
                return;
            }
            IntVec3 c = CellOf(at);
            if (!c.InBounds(map) || !c.ShouldSpawnMotesAt(map)) return;
            if (Powers.IsWater(c, map)) FleckMaker.WaterSplash(at, map, size * 1.2f, Rand.Range(2f, 4f));
            else FleckMaker.ThrowDustPuff(at, map, size);
        }

        void Splash(Vector3 at, float size)
        {
            if (Find.CurrentMap != map) return;
            if (Under) { Deep.Bubbles(at, map, size * 0.3f, 3); return; }       // nothing to splash in
            IntVec3 c = CellOf(at);
            if (c.InBounds(map) && c.ShouldSpawnMotesAt(map) && Powers.IsWater(c, map)) FleckMaker.WaterSplash(at, map, size, Rand.Range(2f, 5f));
        }

        // ------------------------------------------------------------------ what the player is told
        public string Describe()
        {
            CrabWorld w = CrabWorld.Get;
            string s;
            if (visit == Visit.Fight)
            {
                s = mode == Mode.Flipped ? "On his back! Hit him now." : mode == Mode.Flee ? (Under ? "Fleeing, soft and unarmoured." : "Fleeing for the sea, soft and unarmoured.") : mode == Mode.Dying ? "Dying." : "Fighting.";
                s += "\nHealth: " + Mathf.RoundToInt(HealthFrac * 100f) + "%   Shell: " + (skin == CrabPaint.Soft ? "none" : skin == CrabPaint.Fresh ? "thin" : "thick") + ". His claws are armoured far better than his body.";
                return s;
            }
            switch (mode)
            {
                case Mode.Arrive: s = Under ? (visit == Visit.Pass ? "Crossing the sea floor." : "Walking in along the sea floor.") : "Coming ashore."; break;
                case Mode.Dig: s = "Digging."; break;
                case Mode.Eat: s = "Eating a body."; break;
                case Mode.Take: s = "Trading, by his lights."; break;
                case Mode.Rave: s = "Dancing."; break;
                case Mode.MoltStrain: s = "Shedding his shell."; break;
                case Mode.MoltRest: s = "Resting while his new shell hardens. Soft and helpless."; break;
                case Mode.Leave: case Mode.Sink: s = Under ? "Going back into the dark water." : "Going back to the sea."; break;
                case Mode.Idle: s = "Watching your people."; break;
                default: s = Under ? (visit == Visit.Pass ? "Stopping to look at you." : "Combing the sea bed.") : "Combing the beach."; break;
            }
            if (w != null)
            {
                if (w.grudge > 0) s += "\nHe has not forgiven you: he takes without paying.";
                else s += "\nHe is " + (w.fondness >= 6 ? "very fond of you." : w.fondness >= 3 ? "fond of you." : w.fondness >= 1 ? "getting used to you." : "wary of you.");
                if (w.hoard.Count > 0) s += " Stuck to his shell: " + w.hoard.Count + (w.hoard.Count == 1 ? " thing." : " things.");
            }
            if (hp < MaxHp * 0.98f) s += "\nHealth: " + Mathf.RoundToInt(HealthFrac * 100f) + "%";
            return s;
        }
    }

    // ============================================================================================ dancing with him
    // A colonist at the rave: walks down to a spot near him and dances there until the dance is over.
    public class JobDriver_CrabRave : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOn(delegate { CrabSea s = CrabSea.For(pawn.Map); return s == null || !s.Raving; });
            yield return Toils_Goto.GotoCell(TargetIndex.A, PathEndMode.OnCell);
            Toil dance = new Toil();
            dance.tickAction = delegate
            {
                CrabSea s = CrabSea.For(pawn.Map);
                if (s == null) return;
                // under the sea: a dancer whose air or gear has gone stops dancing, and is free to see to it
                if (pawn.IsHashIntervalTick(250) && s.Under && !s.DeepSafe(pawn)) { EndJobWith(JobCondition.Incompletable); return; }
                // a turn on every beat, and a look at the crab every fourth
                int beat = Mathf.FloorToInt(s.Beat + pawn.thingIDNumber % 2 * 0.5f);
                if (beat % 4 == 3) pawn.rotationTracker.FaceCell(s.Cell);
                else pawn.Rotation = new Rot4((beat + pawn.thingIDNumber) % 4);
                if (pawn.needs != null && pawn.needs.joy != null) pawn.needs.joy.GainJoy(0.00022f, JoyKindDefOf.Social);
                if (pawn.IsHashIntervalTick(140) && Rand.Chance(0.35f)) FleckMaker.ThrowMetaIcon(pawn.Position, pawn.Map, FleckDefOf.Heart);
            };
            dance.defaultCompleteMode = ToilCompleteMode.Never;
            dance.handlingFacing = true;
            yield return dance;
        }
    }

    // ============================================================================================ dev actions
    public static class CrabDebug
    {
        static CrabSea Here(bool wantActive)
        {
            CrabSea s = CrabSea.For(Find.CurrentMap);
            if (s == null) return null;
            if (wantActive && !s.active) { Messages.Message("The Beachcomber is not here (use \"Crab: comb the beach\" first).", MessageTypeDefOf.RejectInput, false); return null; }
            if (!wantActive && s.active) { Messages.Message("The Beachcomber is already here.", MessageTypeDefOf.RejectInput, false); return null; }
            return s;
        }

        static void Start(CrabSea.Visit v)
        {
            CrabSea s = Here(false);
            if (s == null) return;
            CrabWorld w = CrabWorld.Get;
            if (w != null) w.slain = false;
            if (!s.Begin(v, Find.CameraDriver.MapPosition)) Messages.Message(s.Under ? "He cannot come here: this level has no open floor with room for him." : "He cannot come here: this map has no beach near sea water (and no deep water to cross).", MessageTypeDefOf.RejectInput, false);
        }

        [DebugAction("Open Seas", "Crab: comb the beach", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Comb() { Start(CrabSea.Visit.Comb); }

        [DebugAction("Open Seas", "Crab: rave", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Rave() { Start(CrabSea.Visit.Rave); }

        [DebugAction("Open Seas", "Crab: molt", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Molt() { Start(CrabSea.Visit.Molt); }

        [DebugAction("Open Seas", "Crab: pass by (the wave)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Pass() { Start(CrabSea.Visit.Pass); }

        [DebugAction("Open Seas", "Crab: provoke (start the fight)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Provoke()
        {
            CrabSea s = CrabSea.For(Find.CurrentMap);
            if (s == null) return;
            if (!s.active)
            {
                CrabWorld w = CrabWorld.Get;
                if (w != null) w.slain = false;
                if (!s.Begin(CrabSea.Visit.Comb, Find.CameraDriver.MapPosition)) { Messages.Message(s.Under ? "He cannot come here: this level has no open floor with room for him." : "He cannot come here: this map has no beach near sea water.", MessageTypeDefOf.RejectInput, false); return; }
                s.DebugSkipArrival();
            }
            s.Provoke(null, true);
        }

        [DebugAction("Open Seas", "Crab: pinch now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Pinch() { Force(CrabSea.AtkPinch); }

        [DebugAction("Open Seas", "Crab: claw slam now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Slam() { Force(CrabSea.AtkSlam); }

        [DebugAction("Open Seas", "Crab: scuttle charge now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Charge() { Force(CrabSea.AtkCharge); }

        [DebugAction("Open Seas", "Crab: bubble barrage now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Bubbles() { Force(CrabSea.AtkBubbles); }

        [DebugAction("Open Seas", "Crab: the drop now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Drop() { Force(CrabSea.AtkDrop); }

        [DebugAction("Open Seas", "Crab: burrow and burst now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Burrow() { Force(CrabSea.AtkBurrow); }

        [DebugAction("Open Seas", "Crab: flip him on his back", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Flip()
        {
            CrabSea s = Here(true);
            if (s != null && s.visit == CrabSea.Visit.Fight) s.DebugFlip();
        }

        [DebugAction("Open Seas", "Crab: fondness +4", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Fond()
        {
            CrabWorld w = CrabWorld.Get;
            if (w == null) return;
            w.fondness += 4; w.grudge = 0;
            Messages.Message("Fondness: " + w.fondness + " (a pearl at 8, when he next comes to comb).", MessageTypeDefOf.NeutralEvent, false);
        }

        [DebugAction("Open Seas", "Crab: send him home", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Home()
        {
            CrabSea s = Here(true);
            if (s != null) s.DebugEnd();
        }

        static void Force(int which)
        {
            CrabSea s = Here(true);
            if (s == null) return;
            if (s.visit != CrabSea.Visit.Fight) { Messages.Message("The Beachcomber is not fighting (use \"Crab: provoke\" first).", MessageTypeDefOf.RejectInput, false); return; }
            if (!s.DoAttack(which, Find.TickManager.TicksGame)) Messages.Message("He cannot do that right now (no target in reach, or he is in the middle of something).", MessageTypeDefOf.RejectInput, false);
        }
    }
}
