// The Feeder. Something from far below the Devil Whale's deep: a four-finned hammerhead eel 57 tiles from the front of
// its hammer to the tip of its tail. The head is an armoured crossbar 22 tiles wide with clusters of small eyes at its
// tips and a maw between them; the body is a long sinuous eel's that bends with every stroke; two pairs of swept-back
// fins. It dwarfs the whale.
//
// What the player sees, from most to least common:
//  - Feeding (common): when something dies in the sea - or lies dead within a couple of tiles of it - the Feeder may
//    come for the body. The bigger the body and the longer it has lain there, the likelier: a dead sperm whale left
//    in the water for a few hours will almost certainly draw it; a drowned man only rarely. It comes in from the edge
//    of the map as a vast shadow under the water, glides to the body, circles it once, slowly, nearer the surface.
//    Then the water over the body bulges and a groan comes up from below; the hammer breaks the surface, the jaws
//    close over the corpse, it chews, and sinks away the way it came. It cannot be shot or targeted while it feeds.
//    Anyone of yours swimming right where it surfaces is crushed (a warning, not a fight).
//  - Patrols (fairly common): only the shadow, crossing the map under the water and leaving.
//  - The hunt (very rare, rarer than the Devil Whale): it comes to hunt, the hammer breaking the surface now and then.
//    It does not know you are there. It eats everything living it finds in or near the water - wild animals,
//    surfaced sea life, strangers swimming - turning toward whatever it senses. If its path crosses your people,
//    your animals or your boats, or anyone attacks it, the fight begins.
//  - The fight: sheer blunt force, and the habits of an eater. Every attack is telegraphed:
//     * Thrash charge: the lane churns, then it charges straight down it swinging its hammer from side to side; each
//       swing smashes what the hammer passes over and throws it the way the swing goes (hardest at the tips).
//     * Fin sweep: a great front fin rises out of the sea and sweeps an arc, hurling everything far.
//     * Ram from below: it sinks and bursts up under a boat or a swimmer (a dark churn marks the spot).
//     * Seabed hammer: it drives its hammer into the bank beneath the shore three times (cracks spread) and the shore
//       collapses into the sea - land turns to water, what stood there falls, whoever stood there is battered.
//     * Fin pin: a rear fin rises over its prey (its shadow grows over them) and crashes down, crushing and pinning
//       everything under it, holding them under the water until the fin lifts - or is hurt enough to tear free.
//     * Carcass flail: it seizes a body (or a downed creature, or a hunk of its last meal) and swings it like a club,
//       then hurls it; a ring marks where it will land.
//     * Boulder heave: it tears up the seabed and spits a barrage of stone; a shadow marks each landing spot; the stones
//       stay where they fall.
//    Badly hurt, it gets faster and chains its charges. The first time it is driven off it flees, grievously wounded;
//    when it comes back it fights to the death, and leaves its teeth, its meat and its hide behind.
//    It never calls on the sea itself (no waves, no whirlpools): everything it does, it does with its own body.
// Its body is drawn by FeederDrawer; its health is its own pool (the hitbox pawns absorb every hit and pass it on),
// so its wounds survive saving and loading.
using System;
using System.Collections.Generic;
using HarmonyLib;
using LudeonTK;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas
{
    public static class Feeder
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                System.Reflection.MethodInfo stays = AccessTools.Method(AccessTools.TypeByName("RimWorldWaves.WavesApi"), "AddStaysInWater");
                if (stays != null) { Func<Pawn, bool> f = IsPartPawn; stays.Invoke(null, new object[] { f }); }
                h.Patch(AccessTools.Method(typeof(ReachabilityImmediate), "CanReachImmediate",
                    new[] { typeof(IntVec3), typeof(LocalTargetInfo), typeof(Map), typeof(PathEndMode), typeof(Pawn) }), null,
                    new HarmonyMethod(typeof(Feeder), "Reach_Post"));
                FeederMusic.Patch(h);
                try { Hammerfall.Patch(h); } catch (Exception e) { Log.Warning("[Open Seas] Hammerfall's whirl will not be drawn: " + e.Message); }
                try { PincerFx.Patch(h); } catch (Exception e) { Log.Warning("[Open Seas] the pincer's attacks will not be drawn: " + e.Message); }
                try { Decks.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] skips across ships: " + e.Message); }
                try { PlayerPaths.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] player ship paths: " + e.Message); }
                try { SeaCreatures.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] sea creatures: " + e.Message); }
                try { PirateShips.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] pirate ships: " + e.Message); }
                try { ShipEmblems.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] ship emblems: " + e.Message); }
                try { ShipWork.Pierable(notes); } catch (Exception e) { Log.Warning("[Open Seas] piers: " + e.Message); }
                try { ShipWork.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] ship work: " + e.Message); }
                try { ShipHeading.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] ship heading: " + e.Message); }
                try { RocRiders.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] storm gull: " + e.Message); }
                try { GhostShip.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] ghost ship: " + e.Message); }
                try { Ghostly.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] ghosts: " + e.Message); }
                try { ShipPhysics.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] ship physics: " + e.Message); }
                try { SeatDismount.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] seat dismount: " + e.Message); }
                try { GodItems.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] God: " + e.Message); }
                try { FeederHideLook.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] feeder hide look: " + e.Message); }
                notes.Add("the Feeder: below");
            }
            catch (Exception e) { Log.Error("[Open Seas] feeder setup: " + e); notes.Add("the Feeder: FAILED"); }
        }

        public static bool IsPart(Thing t) { return t is FeederPart || t is GodPart || t is CareyPart; }
        static bool IsPartPawn(Pawn p) { return p is FeederPart || p is GodPart; }

        // Melee: touching any part of the surfaced body counts.
        static void Reach_Post(IntVec3 start, LocalTargetInfo target, Map map, PathEndMode peMode, ref bool __result)
        {
            if (__result || !target.HasThing || !IsPart(target.Thing)) return;
            FeederSea s = FeederSea.For(map);
            if (s == null || !s.active) return;
            for (int i = 0; i < 9; i++)
                if (s.foot.Contains(start + GenAdj.AdjacentCellsAndInside[i])) { __result = true; return; }
        }
    }

    // The head and the hitbox parts along the body. They have no AI and take no damage themselves: every hit is passed
    // to the Feeder's own health.
    public class FeederPart : Pawn
    {
        public override void PreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
        {
            absorbed = true;
            FeederSea s = FeederSea.For(MapHeld);
            if (s != null) s.TakeHit(dinfo, this);
        }

        public override void Kill(DamageInfo? dinfo, Hediff exactCulprit = null) { }

        public override string GetInspectString()
        {
            FeederSea s = FeederSea.For(MapHeld);
            if (s == null || !s.active) return "";
            if (this == s.pinPawn) return "The Feeder's fin, pinning its prey. Hurt it enough and it tears free (" + Mathf.RoundToInt(Mathf.Max(0f, s.pinLimbHp)) + " left).";
            return (s.kind == FeederSea.Kind.Fight ? "Enraged. " : "It has not noticed you. ") + "Health: " + Mathf.RoundToInt(s.HealthFrac * 100f) + "%";
        }
    }

    public class MentalState_FeederWrath : MentalState
    {
        public override RandomSocialMode SocialModeMax() { return RandomSocialMode.Off; }
    }

    // What the world remembers of it.
    public class FeederWorld : GameComponent
    {
        public bool seenFeed, seenPatrol, seenHunt, seenRise, escaped, slain, seenMourn, lootFirst, lootSecond;

        public FeederWorld(Game game) { }

        public static FeederWorld Get { get { return Current.Game == null ? null : Current.Game.GetComponent<FeederWorld>(); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref seenFeed, "seenFeed");
            Scribe_Values.Look(ref seenPatrol, "seenPatrol");
            Scribe_Values.Look(ref seenHunt, "seenHunt");
            Scribe_Values.Look(ref seenRise, "seenRise");
            Scribe_Values.Look(ref escaped, "escaped");
            Scribe_Values.Look(ref slain, "slain");
            Scribe_Values.Look(ref seenMourn, "seenMourn");
            Scribe_Values.Look(ref lootFirst, "lootFirst");
            Scribe_Values.Look(ref lootSecond, "lootSecond");
        }

        // Hammerfall's ripples and whirls run on the game's own tick.
        public override void GameComponentTick()
        {
            try { Hammerfall.Tick(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] hammerfall: " + e, 81223122); }
            try { PincerFx.Tick(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] pincer: " + e, 81223218); }
        }
    }

    // A stone of the boulder heave: in flight from `from` to `at`, landing on fireTick.
    public class FeederStone : IExposable
    {
        public Vector3 at, from;
        public int launchTick, fireTick;
        public bool launched;
        public void ExposeData()
        {
            Scribe_Values.Look(ref at, "at");
            Scribe_Values.Look(ref from, "from");
            Scribe_Values.Look(ref launchTick, "launchTick");
            Scribe_Values.Look(ref fireTick, "fireTick");
            Scribe_Values.Look(ref launched, "launched");
        }
    }

    public partial class FeederSea : MapComponent
    {
        public enum Kind { None, Feed, Patrol, Hunt, Fight }
        public enum Mode
        {
            None, Approach, Circle, Close, Bulge, Reveal, Leave, Cross, Hunting, Catch,
            Rising, Circling, ThrashWindup, Thrash, ThrashRecover, SweepWindup, Sweep, SweepReturn, RamDive, RamErupt,
            HammerDive, HammerBlows, HammerRise, PinRaise, PinHold, PinRelease, FlailSeize, FlailSwing, FlailThrow,
            HeaveTear, HeaveSpit, Escape, Dying,
            // the second phase (FeederScarred.cs)
            Seek, Search, Mourn, Lament, Watch, S2SweepWind, S2Sweep, S2SweepRest, S2LeapDive, S2LeapAir, S2LeapRest,
            S2RollWind, S2Roll, S2Wail, S2Coil, S2CoilSnap, S2Tail, S2Bone,
            // feeding on the floor, under the sea (FeederDeep.cs)
            DeepPin, DeepStrip
        }
        // Attack ids (DoAttack, the debug actions).
        public const int AtkThrash = 0, AtkSweep = 1, AtkRam = 2, AtkHammer = 3, AtkPin = 4, AtkFlail = 5, AtkHeave = 6;

        public const float BodyLength = FeederArt.BodyLength;
        public const float Snout = FeederArt.Snout;
        // How rare. The Devil Whale rolls an 18-day mean time, but only while a storm is up (a fraction of the time).
        // The hunt rolls a 300-day mean time (at any weather), shortened by how often it has fed on this map (down to
        // 120 days after ten meals): rarer than the whale by a wide margin. Feeding and patrols are common.
        const float HuntMtbDays = 300f, PatrolMtbDays = 6f;
        const int RollEvery = 2500;
        public const float MaxHp = 60000f, MaxHpScarred = 150000f;     // the user's number; every hit counts in full (no extra armour)
        const float EscapeAt = 0.25f;
        public const float PinLimbHpMax = 900f;
        public const float SwingDeg = 46f;                             // the hammer's swing in the thrash

        // ---- saved state
        public bool active;
        public Kind kind;
        public Mode mode;
        public int modeTick;
        public Vector3 head;
        public float heading, speed;
        public Vector3 goal;
        public List<Vector3> trail = new List<Vector3>();
        public float surface = -1f, surfaceTarget = -1f;
        public float jaw, jawTarget, rear, rearTarget;
        public Corpse corpse;
        public Vector3 feedAt;
        public float circleR, circleAcc;
        public int meals;            // bites taken this feeding visit (two at most)
        public int circleDir = 1;
        public Thing target;
        public Vector3 orbit;
        public int orbitDir = 1;
        public int nextAttack, noTargetTicks, fightStart = -1;
        public float hp = MaxHp, maxHp = MaxHp;
        public bool scarredRun;
        public int feeds;
        public int quietUntil;
        public int nextCall;
        public Vector3 thrashDir;
        public float thrashTravel;
        public int chainLeft, windup = 110;
        public Vector3 ramAt;
        public int sweepSide = 1;
        public float sweepAngle;        // degrees the swept fin has swung forward (drawn and hit-tested)
        public Thing prey;
        public Vector3 hammerAt;        // the seabed hammer: the shore cell it is breaking
        public Vector3 pinAt;           // the fin pin
        public int pinSide = 1;
        public float pinLimbHp;
        public List<Thing> pinned = new List<Thing>();
        public Corpse held;             // the carcass flail: what it holds (off the map while held)
        public bool heldChunk;
        public float heldSize = 1f;
        public Thing flailPrey;
        public Vector3 throwAt, flyFrom;
        public List<FeederStone> stones = new List<FeederStone>();

        // ---- not saved
        public float swing, swingPhase;  // the hammer's swing, -1..1 (x SwingDeg)
        int swingIndex;
        bool swingConnected;
        public Pawn headPawn, pinPawn;
        public List<Pawn> segs = new List<Pawn>();
        public HashSet<IntVec3> foot = new HashSet<IntVec3>();
        readonly HashSet<int> hitOnce = new HashSet<int>();
        readonly HashSet<int> chargeHit = new HashSet<int>();     // pawns and boats: struck once per charge
        readonly HashSet<int> rammed = new HashSet<int>();
        readonly List<Thing> food = new List<Thing>();
        readonly List<Pawn> mine = new List<Pawn>();
        readonly List<Pawn> boats = new List<Pawn>();
        bool partsChecked;
        int lastImpactSound;
        float lastCircleA;

        static readonly Dictionary<int, FeederSea> byMap = new Dictionary<int, FeederSea>();

        public FeederSea(Map map) : base(map) { }

        public static FeederSea For(Map map)
        {
            if (map == null) return null;
            FeederSea s;
            if (byMap.TryGetValue(map.uniqueID, out s) && s.map == map) return s;
            s = map.GetComponent<FeederSea>();
            if (s != null) byMap[map.uniqueID] = s;
            return s;
        }

        public override void FinalizeInit() { byMap[map.uniqueID] = this; if (active) BuildSpine(); }

        public float HealthFrac { get { return maxHp <= 0f ? 1f : Mathf.Clamp01(hp / maxHp); } }
        public float Rage { get { return kind == Kind.Fight ? 1f - HealthFrac : 0f; } }
        bool Frenzied { get { return kind == Kind.Fight && HealthFrac < 0.4f; } }
        float Might { get { return 1f + 0.45f * Rage; } }
        public bool HasParts { get { return kind == Kind.Hunt || kind == Kind.Fight; } }
        public bool Fighting { get { return kind == Kind.Fight && mode != Mode.Escape && mode != Mode.Dying; } }
        public bool Pinning { get { return mode == Mode.PinRaise || mode == Mode.PinHold || mode == Mode.PinRelease; } }
        public bool Holding { get { return (held != null || heldChunk) && (mode == Mode.FlailSwing || mode == Mode.FlailThrow); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref active, "active");
            Scribe_Values.Look(ref kind, "kind");
            Scribe_Values.Look(ref mode, "mode");
            Scribe_Values.Look(ref modeTick, "modeTick");
            Scribe_Values.Look(ref head, "head");
            Scribe_Values.Look(ref heading, "heading");
            Scribe_Values.Look(ref speed, "speed");
            Scribe_Values.Look(ref goal, "goal");
            Scribe_Collections.Look(ref trail, "trail", LookMode.Value);
            Scribe_Values.Look(ref surfaceTarget, "surfaceTarget", -1f);
            Scribe_Values.Look(ref rearTarget, "rearTarget");
            Scribe_References.Look(ref corpse, "corpse");
            Scribe_Values.Look(ref meals, "meals");
            Scribe_Values.Look(ref feedAt, "feedAt");
            Scribe_Values.Look(ref circleR, "circleR");
            Scribe_Values.Look(ref circleAcc, "circleAcc");
            Scribe_Values.Look(ref circleDir, "circleDir", 1);
            Scribe_References.Look(ref target, "target");
            Scribe_Values.Look(ref orbit, "orbit");
            Scribe_Values.Look(ref orbitDir, "orbitDir", 1);
            Scribe_Values.Look(ref nextAttack, "nextAttack");
            Scribe_Values.Look(ref noTargetTicks, "noTargetTicks");
            Scribe_Values.Look(ref fightStart, "fightStart", -1);
            Scribe_Values.Look(ref hp, "hp", MaxHp);
            Scribe_Values.Look(ref maxHp, "maxHp", MaxHp);
            Scribe_Values.Look(ref scarredRun, "scarredRun");
            Scribe_Values.Look(ref feeds, "feeds");
            Scribe_Values.Look(ref quietUntil, "quietUntil");
            Scribe_Values.Look(ref nextCall, "nextCall");
            Scribe_Values.Look(ref thrashDir, "thrashDir");
            Scribe_Values.Look(ref thrashTravel, "thrashTravel");
            Scribe_Values.Look(ref chainLeft, "chainLeft");
            Scribe_Values.Look(ref windup, "windup", 110);
            Scribe_Values.Look(ref ramAt, "ramAt");
            Scribe_Values.Look(ref sweepSide, "sweepSide", 1);
            Scribe_Values.Look(ref sweepAngle, "sweepAngle");
            Scribe_References.Look(ref prey, "prey");
            Scribe_Values.Look(ref hammerAt, "hammerAt");
            Scribe_Values.Look(ref pinAt, "pinAt");
            Scribe_Values.Look(ref pinSide, "pinSide", 1);
            Scribe_Values.Look(ref pinLimbHp, "pinLimbHp");
            Scribe_Collections.Look(ref pinned, "pinned", LookMode.Reference);
            Scribe_Deep.Look(ref held, "held");
            Scribe_Values.Look(ref heldChunk, "heldChunk");
            Scribe_Values.Look(ref heldSize, "heldSize", 1f);
            Scribe_References.Look(ref flailPrey, "flailPrey");
            Scribe_Values.Look(ref throwAt, "throwAt");
            Scribe_Values.Look(ref flyFrom, "flyFrom");
            Scribe_Collections.Look(ref stones, "stones", LookMode.Deep);
            ExposeScarred();
            ExposeDeep();
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (trail == null) trail = new List<Vector3>();
                if (pinned == null) pinned = new List<Thing>();
                pinned.RemoveAll(t => t == null);
                if (stones == null) stones = new List<FeederStone>();
                surface = surfaceTarget;
                rear = rearTarget;
                partsChecked = false;          // hitbox parts are made fresh after loading (the health pool is saved)
                if (active) BuildSpine();
            }
        }

        // ------------------------------------------------------------------ the spine (cached once per tick)
        // Point s cells back from the head point (the middle of the hammer) along the path the head took (negative s:
        // ahead of it), and the direction the body faces there.
        const float CacheMin = -12f, CacheStep = 0.5f;
        static readonly int CacheN = (int)((BodyLength + 8f - CacheMin) / CacheStep) + 1;
        Vector3[] cp = new Vector3[CacheN], ct = new Vector3[CacheN];
        public bool spineReady;

        public Vector3 HeadDir { get { return new Vector3(Mathf.Cos(heading), 0f, Mathf.Sin(heading)); } }

        public void BuildSpine()
        {
            if (cp == null || cp.Length != CacheN) { cp = new Vector3[CacheN]; ct = new Vector3[CacheN]; }
            Vector3 dir = HeadDir;
            int k = 0;
            for (; k < CacheN; k++)
            {
                float s = CacheMin + k * CacheStep;
                if (s > 0f) break;
                cp[k] = head + dir * (-s); ct[k] = dir;
            }
            int ti = trail.Count - 1;
            Vector3 prev = head, lastTan = dir;
            float acc = 0f;
            for (; k < CacheN; k++)
            {
                float s = CacheMin + k * CacheStep;
                while (true)
                {
                    if (ti < 0) { cp[k] = prev - lastTan * (s - acc); ct[k] = lastTan; break; }
                    Vector3 q = trail[ti];
                    float seg = (prev - q).magnitude;
                    if (seg < 0.0001f) { ti--; continue; }
                    if (acc + seg >= s)
                    {
                        float t = (s - acc) / seg;
                        cp[k] = Vector3.Lerp(prev, q, t);
                        ct[k] = (prev - q) / seg;
                        lastTan = ct[k];
                        break;
                    }
                    acc += seg; lastTan = (prev - q) / seg; prev = q; ti--;
                }
            }
            spineReady = true;
        }

        public void Spine(float s, out Vector3 pos, out Vector3 tangent)
        {
            if (!spineReady) BuildSpine();
            float fi = (s - CacheMin) / CacheStep;
            if (fi <= 0f) { pos = cp[0] + ct[0] * (CacheMin - s); tangent = ct[0]; return; }
            int i0 = (int)fi;
            if (i0 >= CacheN - 1) { pos = cp[CacheN - 1] - ct[CacheN - 1] * (s - (CacheMin + (CacheN - 1) * CacheStep)); tangent = ct[CacheN - 1]; return; }
            float t = fi - i0;
            pos = Vector3.Lerp(cp[i0], cp[i0 + 1], t);
            Vector3 tg = Vector3.Lerp(ct[i0], ct[i0 + 1], t);
            float m = tg.magnitude;
            tangent = m > 1e-5f ? tg / m : ct[i0];
        }

        // ------------------------------------------------------------------ the hammer and the neck
        // How far the hammer is turned (radians): it swings in the thrash and the flail.
        public float HeadYaw { get { return swing * SwingDeg * Mathf.Deg2Rad; } }

        // The neck bends with the turned hammer: the sideways offset of the spine at s (0 from s = 12 back).
        public float HeadSwing(float s)
        {
            if (s <= 0f || Mathf.Abs(swing) < 0.001f) return 0f;
            float k = Mathf.Clamp01((12f - s) / 12f);
            return -Mathf.Sin(HeadYaw) * s * k * k * (3f - 2f * k);
        }

        // The hammer's frame: its middle, the way it faces (turned by the swing), and its crossbar direction.
        public void HammerFrame(out Vector3 center, out Vector3 tan, out Vector3 side)
        {
            Vector3 t;
            Spine(0f, out center, out t);
            Vector3 lat = new Vector3(-t.z, 0f, t.x);
            float y = HeadYaw;
            tan = t * Mathf.Cos(y) + lat * Mathf.Sin(y);
            side = new Vector3(-tan.z, 0f, tan.x);
        }

        // A point on the crossbar's centreline: b = -1 .. 1 from tip to tip.
        public Vector3 HammerPoint(float b)
        {
            Vector3 c, t, sd;
            HammerFrame(out c, out t, out sd);
            if (b < StumpB && Scarred) b = StumpB;        // that arm is gone: the stump stands for it
            return c + sd * (b * FeederArt.HammerSpan * 0.5f) - t * FeederArt.HammerBack(b);
        }

        // Whether p lies under the hammer (within margin), and where along it (b).
        public bool InHammer(Vector3 p, float margin, out float b)
        {
            Vector3 c, t, sd;
            HammerFrame(out c, out t, out sd);
            Vector3 rel = p - c; rel.y = 0f;
            float half = FeederArt.HammerSpan * 0.5f;
            b = Vector3.Dot(rel, sd) / half;
            if (Mathf.Abs(b) > 1f + margin / half) return false;
            if (b < StumpB - margin / half && Scarred) return false;
            float bb = Mathf.Clamp(b, -0.999f, 0.999f);
            float along = Vector3.Dot(rel, t) + FeederArt.HammerBack(bb);
            return Mathf.Abs(along) <= FeederArt.HammerThickAt(bb) * 0.5f + margin;
        }

        // Where its jaws close: the middle of the hammer's front edge.
        public Vector3 Mouth()
        {
            Vector3 c, t, sd;
            HammerFrame(out c, out t, out sd);
            return c + t * (FeederArt.HammerThick * 0.5f - 0.8f);
        }

        // How high the front is reared (the heave, death): up to 8 cells up the screen at the hammer.
        public float Lift(float s)
        {
            float up = air > 0.001f ? air * 11f * (0.8f + 0.2f * Mathf.Cos(s * 0.06f)) : 0f;   // the leap: all of it in the air
            if (rear < 0.005f) return up;
            float k = Mathf.Clamp01((16f - s) / 19f);
            return up + rear * 8f * k * k * (3f - 2f * k);
        }

        // The eel's swimming wave (drawn, and carried by the fins).
        public float BodySway(float s, float time)
        {
            float y = FeederArt.Sway(s, time, kind == Kind.Fight);
            if (lash != 0f) { float k = Mathf.Clamp01((s - 26f) / 28f); y += lash * 10f * k * k; }     // the tail whip
            return y;
        }

        // The direction the body faces at s, bent by the swimming wave.
        public Vector3 BentTangent(float s, Vector3 t, float time)
        {
            float d = (BodySway(s + 0.3f, time) + HeadSwing(s + 0.3f) - BodySway(s - 0.3f, time) - HeadSwing(s - 0.3f)) / 0.6f;
            Vector3 lat = new Vector3(-t.z, 0f, t.x);
            Vector3 r = t - lat * d;
            r.y = 0f;
            return r.normalized;
        }

        // Where a fin is right now: M + 1 points from root to tip, and the width at each. pair 0 = the great front fins,
        // 1 = the rear fins. time: seconds, for the stroke (the drawer and the hit tests use the same tick clock).

        public void LimbPose(int pair, int side, float time, Vector3[] pts, float[] widths, int M)
        {
            float sr = FeederArt.LimbRoot[pair];
            Vector3 rp, rt0;
            Spine(sr, out rp, out rt0);
            Vector3 rt = BentTangent(sr, rt0, time);
            Vector3 lat0 = new Vector3(-rt0.z, 0f, rt0.x);
            Vector3 lat = new Vector3(-rt.z, 0f, rt.x);
            Vector3 sideV = lat * side;
            Vector3 back = -rt;
            Vector3 p = rp + lat0 * (BodySway(sr, time) + HeadSwing(sr)) + sideV * (FeederArt.WidthAt(sr) * 0.5f * FeederArt.LimbRootOut[pair]);
            float len = FeederArt.LimbLen[pair];
            float extra = (pair == 0 && side == sweepSide) ? sweepAngle : 0f;
            float beat = kind == Kind.Fight ? 1.6f : 1f;
            float curlK = 1f - Mathf.Clamp01(extra / 90f);
            Vector3 root = p;
            for (int j = 0; j <= M; j++)
            {
                float f = j / (float)M;
                float th = FeederArt.LimbAngle[pair] + FeederArt.LimbCurl[pair] * f * curlK
                    + FeederArt.LimbWave[pair] * f * Mathf.Sin(time * 1.1f * beat - f * 5f + FeederArt.LimbPhase[pair] + side * 0.7f)
                    + extra * (0.55f + 0.45f * f);
                float rad = th * Mathf.Deg2Rad;
                Vector3 d = back * Mathf.Cos(rad) + sideV * Mathf.Sin(rad);
                pts[j] = p;
                widths[j] = FeederArt.LimbWidthAt(pair, f) * (extra > 1f ? 1.12f : 1f);
                p += d * (len / M);
            }
            // The fin pin: the rear fin reaches out over its prey and comes down on it.
            if (pair == 1 && side == pinSide && Pinning)
            {
                float k = PinReach();
                if (k <= 0f) return;
                Vector3 tip = pinAt; tip.y = 0f;
                Vector3 span = tip - root;
                Vector3 perp = new Vector3(-span.z, 0f, span.x).normalized * side;
                for (int j = 0; j <= M; j++)
                {
                    float f = j / (float)M;
                    Vector3 bez = root + span * f + perp * (Mathf.Sin(Mathf.PI * f) * 3.5f);
                    pts[j] = Vector3.Lerp(pts[j], bez, k);
                    widths[j] *= 1f + 0.45f * k;
                }
            }
        }

        // How far the pinning fin has reached toward its mark (0 .. 1).
        public float PinReach()
        {
            if (mode == Mode.PinRaise) return FeederArt.S(0f, 45f, modeTick);
            if (mode == Mode.PinHold) return 1f;
            if (mode == Mode.PinRelease) return 1f - FeederArt.S(0f, 50f, modeTick);
            return 0f;
        }

        // How high the pinning fin is lifted at fraction f of its length (cells up the screen).
        public float PinLift(float f)
        {
            float h;
            if (mode == Mode.PinRaise) h = 10f * FeederArt.S(0f, 60f, modeTick) * (1f - FeederArt.S(108f, 125f, modeTick));
            else if (mode == Mode.PinHold) h = 0.4f;
            else if (mode == Mode.PinRelease) h = 9f * FeederArt.S(0f, 40f, modeTick);
            else return 0f;
            return h * Mathf.Pow(f, 0.8f);
        }

        // ------------------------------------------------------------------ ticking
        public override void MapComponentTick()
        {
            int tick = Find.TickManager.TicksGame;
            if (!partsChecked)
            {
                partsChecked = true;
                ClearStrayParts();
                if (active && HasParts && mode != Mode.Dying) MakeParts();
            }
            if (!active)
            {
                if (tick % RollEvery == 1471) { try { Roll(tick); } catch (Exception e) { Log.ErrorOnce("[Open Seas] feeder roll: " + e, 81223101); } }
                return;
            }
            try
            {
                Step(tick);
                if (!active) return;
                TickStones(tick);
                PlaceParts(tick);
                Calls(tick);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] feeder: " + e, 81223102); }
        }

        void Roll(int tick)
        {
            float set = OpenSeasMod.Settings.feeder;
            if (set <= 0.001f || tick < quietUntil) return;
            FeederWorld w = FeederWorld.Get;
            if (w != null && w.slain) return;
            if (!Sea.IsSeaMap(map)) { if (Under) RollDeep(tick, set); return; }
            if (DeepElsewhere()) return;            // it is one animal: while it is on a level under the sea it does not come here too
            LeviathanSea whale = LeviathanSea.For(map);
            if (whale != null && whale.active) return;
            bool scar = Scarred;
            float huntDays = HuntMtbDays / (1f + 0.15f * Mathf.Min(feeds, 10)) / set * (scar ? 0.3f : 1f);
            if (Rand.MTBEventOccurs(huntDays, 60000f, RollEvery)) { BeginHunt(null); return; }
            Corpse c;
            float perDay = CorpseRate(out c);
            if (scar) perDay *= 3f;                 // it cannot stop eating now
            if (c != null && Rand.Chance(1f - Mathf.Exp(-perDay * set * RollEvery / 60000f))) { BeginFeed(c); return; }
            if (Rand.MTBEventOccurs(PatrolMtbDays / set / (scar ? 2.5f : 1f), 60000f, RollEvery)) BeginPatrol(null);
        }

        // ------------------------------------------------------------------ what it can smell
        // Bodies in the sea, or within two tiles of it, with open water near enough for it to reach.
        public bool Edible(Corpse c)
        {
            if (c == null || !c.Spawned || c.Map != map || c.InnerPawn == null) return false;
            if (c.InnerPawn.RaceProps == null || !c.InnerPawn.RaceProps.IsFlesh) return false;
            if (Under) return LiesOpen(c);             // under the sea a body is not in water terrain: it lies on the floor
            if (!Bands.InSea(map, c.Position) || !NearSea(c.Position, 1.5f)) return false;   // in the sea, or on the tile that touches it
            return SeaCellsNear(c.Position, 7f) >= 45;
        }

        // Per day: 0.22 x size^1.5, rising from a fifth to full over the first 12000 ticks (about five hours) the body
        // lies there. A man (size 1): about one visit in five days. A shark (4): about 1.8 a day. A sperm whale (10+):
        // seven or more a day - within a few hours.
        public float CorpseWeight(Corpse c)
        {
            float size = Mathf.Max(0.05f, c.InnerPawn.BodySize);
            float ageK = 0.2f + 0.8f * Mathf.Clamp01(c.Age / 12000f);
            return 0.22f * Mathf.Pow(size, 1.5f) * ageK;
        }

        float CorpseRate(out Corpse pick)
        {
            pick = null;
            float total = 0f;
            var cands = new List<Corpse>();
            var weights = new List<float>();
            List<Thing> list = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            for (int i = 0; i < list.Count; i++)
            {
                Corpse c = list[i] as Corpse;
                if (!Edible(c)) continue;
                float w = CorpseWeight(c);
                cands.Add(c); weights.Add(w); total += w;
            }
            if (total <= 0f) return 0f;
            float r = Rand.Value * total;
            for (int i = 0; i < cands.Count; i++) { r -= weights[i]; if (r <= 0f) { pick = cands[i]; break; } }
            if (pick == null) pick = cands[cands.Count - 1];
            return total;
        }

        bool NearSea(IntVec3 c, float r)
        {
            if (Under) return SwimNear(c, r);
            if (Sea.IsSeaWater(c, map)) return true;
            foreach (IntVec3 x in GenRadial.RadialCellsAround(c, r, true))
                if (x.InBounds(map) && Sea.IsSeaWater(x, map)) return true;
            return false;
        }

        int SeaCellsNear(IntVec3 c, float r)
        {
            if (Under) return SwimCellsNear(c, r);
            int n = 0;
            foreach (IntVec3 x in GenRadial.RadialCellsAround(c, r, true))
                if (x.InBounds(map) && Sea.IsSeaWater(x, map)) n++;
            return n;
        }

        // Somewhere it can swim: off this level / off the map (it comes and goes there), or any water.
        bool Passable(IntVec3 c)
        {
            if (Under) return !c.InBounds(map) || Swim(c);
            if (!Bands.SeaRect(map).Contains(c)) return true;
            return Powers.IsWater(c, map);
        }

        // ------------------------------------------------------------------ arrival and leaving
        // From just beyond the edge of the sea, heading for `toward`; the edge chosen so its way in is as open as
        // possible.
        void EnterToward(Vector2 toward)
        {
            float bestA = Rand.Range(0f, Mathf.PI * 2f), bestScore = float.MaxValue;
            float a0 = Rand.Range(0f, Mathf.PI * 2f);
            for (int k = 0; k < 24; k++)
            {
                float a = a0 + k * Mathf.PI * 2f / 24f;
                Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                float len = EdgeDistance(toward, d);
                int land = 0;
                for (float t = 4f; t < len; t += 3f)
                {
                    Vector2 p = toward + d * t;
                    if (!Passable(new IntVec3(Mathf.FloorToInt(p.x), 0, Mathf.FloorToInt(p.y)))) land++;
                }
                float score = land * 12f + len * 0.08f + Rand.Range(0f, 6f);
                if (score < bestScore) { bestScore = score; bestA = a; }
            }
            Vector2 dir = new Vector2(Mathf.Cos(bestA), Mathf.Sin(bestA));
            Vector2 start = toward + dir * (EdgeDistance(toward, dir) + 6f);
            head = new Vector3(start.x, 0f, start.y);
            heading = Mathf.Atan2(-dir.y, -dir.x);
            Vector3 hd = HeadDir;
            trail.Clear();
            for (int i = 70; i >= 0; i--) trail.Add(head - hd * i);
        }

        // Straight across: from beyond one edge, through a point, to far beyond the other.
        void EnterAcross(Vector2 through)
        {
            float a = Rand.Range(0f, Mathf.PI * 2f);
            Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float back = EdgeDistance(through, -d), ahead = EdgeDistance(through, d);
            Vector2 start = through - d * (back + 6f);
            Vector2 end = through + d * (ahead + 70f);
            head = new Vector3(start.x, 0f, start.y);
            goal = new Vector3(end.x, 0f, end.y);
            heading = a;
            trail.Clear();
            for (int i = 70; i >= 0; i--) trail.Add(head - new Vector3(d.x, 0f, d.y) * i);
        }

        void Begin(Kind k, Mode m)
        {
            kind = k; mode = m; modeTick = 0;
            active = true;
            speed = 0.07f;
            surface = surfaceTarget = -1f;
            jaw = jawTarget = 0f; rear = rearTarget = 0f; swing = 0f; sweepAngle = 0f;
            target = null; prey = null; corpse = null; flailPrey = null;
            air = 0f; lash = 0f; visit = 0; visitDone = false; watched = null;
            DropHeld();
            pinned.Clear(); stones.Clear();
            hitOnce.Clear(); rammed.Clear(); food.Clear(); boats.Clear();
            nextCall = Find.TickManager.TicksGame + Rand.RangeInclusive(400, 900);
            FeederDrawer.Forget();
        }

        public void BeginFeed(Corpse c)
        {
            if (active || c == null) return;
            Begin(Kind.Feed, Mode.Approach);
            meals = 0;
            corpse = c;
            feedAt = c.DrawPos;
            circleR = Under ? 0f : FreeCircle(c.Position);      // on the floor it does not circle: it comes straight in, low
            circleDir = Rand.Bool ? 1 : -1;
            circleAcc = 0f;
            EnterToward(new Vector2(feedAt.x, feedAt.z));
            BuildSpine();
            string what = c.InnerPawn != null ? c.InnerPawn.LabelShort : c.LabelShort;
            FeederWorld w = FeederWorld.Get;
            if (w != null && !w.seenFeed)
            {
                w.seenFeed = true;
                Find.LetterStack.ReceiveLetter(Under ? "Something on the sea floor" : "Something beneath",
                    (Under ? "Something is coming in along the sea floor, low, out of the dark, toward the body of " : "A shadow is moving under the water toward the body of ") + what + ". It is longer than anything that should be alive. Its head is a great crossbar, wider than a house, and four long fins stroke the water beside it.\n\n" +
                    "It has come to feed. It does not care about you. Not yet.",
                    LetterDefOf.ThreatSmall, new LookTargets(c));
            }
            else Messages.Message(Under ? "The Feeder is coming in along the sea floor toward the body of " + what + "." : "The Feeder's shadow is gliding in toward the body of " + what + ".", new LookTargets(c), MessageTypeDefOf.NeutralEvent, true);
            Log.Message("[Open Seas] the Feeder comes to feed on map " + map.uniqueID + " (" + what + ", circle radius " + Mathf.RoundToInt(circleR) + ").");
        }

        public void BeginPatrol(IntVec3? through)
        {
            if (active) return;
            Begin(Kind.Patrol, Mode.Cross);
            if (Scarred) through = PlanVisit(through);
            Vector2 thr = ThroughPoint(through);
            seekAt = new Vector3(thr.x, 0f, thr.y);
            EnterAcross(thr);
            BuildSpine();
            speed = 0.065f;
            FeederWorld w = FeederWorld.Get;
            if (w != null && !w.seenPatrol)
            {
                w.seenPatrol = true;
                Find.LetterStack.ReceiveLetter(Under ? "Something passing in the deep" : "A shadow under the sea",
                    Under ? "Something enormous is passing over the sea floor: a head like a crossbeam, a body as long as a village, bending as it swims.\n\nIt has not come for you. Let it pass."
                          : "Something enormous is passing beneath the water: a head like a crossbeam, a body as long as a village, bending as it swims.\n\nIt is not coming up. Let it pass.",
                    LetterDefOf.NeutralEvent, new LookTargets(HeadCell(), map));
            }
            else Messages.Message(Under ? "The Feeder is passing over the sea floor." : "A vast shadow is passing beneath the sea.", new LookTargets(HeadCell(), map), MessageTypeDefOf.NeutralEvent, false);
        }

        public void BeginHunt(IntVec3? through)
        {
            if (active) return;
            if (Scarred && MarkedHunt(through)) return;      // the second phase: it comes straight for someone
            FeederWorld w = FeederWorld.Get;
            Begin(Kind.Hunt, Mode.Hunting);
            scarredRun = w != null && w.escaped && !w.slain;
            maxHp = scarredRun ? MaxHpScarred : MaxHp;
            hp = maxHp;
            EnterAcross(ThroughPoint(through));
            BuildSpine();
            speed = 0.075f;
            MakeParts();
            if (OpenSeasMod.Settings.fightMusic > 0.001f) FeederMusic.Prepare(scarredRun);
            Find.LetterStack.ReceiveLetter(scarredRun ? "The Feeder has returned" : "The Feeder is hunting",
                (scarredRun ? "The Feeder is back. The wounds you gave it have closed into pale ridges across its hammer.\n\n" : "") +
                (Under ? "The Feeder has come in off the open sea floor to hunt. It is eating everything it finds - fish, animals, anyone who is not yours.\n\n"
                       : "The Feeder has come up from the deep to hunt. It is eating everything it finds in the water - fish, animals, anyone who is not yours.\n\n") +
                "It has not noticed you yet. Keep out of its way: if it crosses your people, your animals or your boats, or if anyone attacks it, it will turn on you.",
                LetterDefOf.ThreatSmall, new LookTargets(HeadCell(), map));
            if (w != null) w.seenHunt = true;
            Play("OS_Feeder_Groan");
            Log.Message("[Open Seas] the Feeder hunts on map " + map.uniqueID + ": head at (" + Mathf.RoundToInt(head.x) + ", " + Mathf.RoundToInt(head.z) + "), parts " + (headPawn == null ? "MISSING" : (1 + segs.Count).ToString()) + (scarredRun ? ", scarred" : "") + ".");
        }

        Vector2 ThroughPoint(IntVec3? through)
        {
            if (through.HasValue)
            {
                IntVec3 t = Bands.ToSurface(map, through.Value);
                return new Vector2(t.x + 0.5f, t.z + 0.5f);
            }
            CellRect r = Bands.SeaRect(map);
            IntVec3 c;
            Vector2 deepAt;
            if (Under && DeepThrough(out deepAt)) return deepAt;
            if (CellFinder.TryFindRandomCellNear(Bands.SeaCenterCell(map), map, (int)Bands.SeaSize(map) / 2,
                x => Bands.InSea(map, x) && Sea.IsOpenWater(x, map), out c))
                return new Vector2(c.x + 0.5f, c.z + 0.5f);
            return Bands.SeaCenter(map) + new Vector2(Rand.Range(-0.3f, 0.3f) * r.Width, Rand.Range(-0.3f, 0.3f) * r.Height);
        }

        // The biggest circle of open water around a body it can swim once (0 = none: it comes straight in).
        float FreeCircle(IntVec3 c)
        {
            float[] radii = { 21f, 17f, 13f };
            foreach (float R in radii)
            {
                int ok = 0;
                for (int k = 0; k < 16; k++)
                {
                    float a = k * Mathf.PI * 2f / 16f;
                    IntVec3 p = new IntVec3(Mathf.FloorToInt(c.x + 0.5f + Mathf.Cos(a) * R), 0, Mathf.FloorToInt(c.z + 0.5f + Mathf.Sin(a) * R));
                    if (p.InBounds(map) && Bands.InSea(map, p) && Powers.IsWater(p, map)) ok++;
                }
                if (ok >= 13) return R;
            }
            return 0f;
        }

        public float EdgeDistance(Vector2 from, Vector2 dir)
        {
            float t = float.MaxValue;
            CellRect r = Bands.SeaRect(map);
            float x0 = r.minX, x1 = r.maxX + 1, z0 = r.minZ, z1 = r.maxZ + 1;
            if (dir.x > 1e-4f) t = Mathf.Min(t, (x1 - from.x) / dir.x);
            if (dir.x < -1e-4f) t = Mathf.Min(t, (x0 - from.x) / dir.x);
            if (dir.y > 1e-4f) t = Mathf.Min(t, (z1 - from.y) / dir.y);
            if (dir.y < -1e-4f) t = Mathf.Min(t, (z0 - from.y) / dir.y);
            return t == float.MaxValue ? 0f : Mathf.Max(0f, t);
        }

        // Back out to sea: toward the most open water from here, then far beyond the edge.
        void SetLeaveGoal()
        {
            Vector2 h = new Vector2(head.x, head.z);
            float bestA = heading, bestScore = float.MaxValue;
            for (int k = 0; k < 16; k++)
            {
                float a = heading + Mathf.PI + (k - 8) * Mathf.PI / 8f;
                Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                float len = EdgeDistance(h, d);
                int land = 0;
                for (float t = 6f; t < len; t += 4f)
                {
                    Vector2 p = h + d * t;
                    if (!Passable(new IntVec3(Mathf.FloorToInt(p.x), 0, Mathf.FloorToInt(p.y)))) land++;
                }
                float turn = Mathf.Abs(Mathf.DeltaAngle(heading * Mathf.Rad2Deg, a * Mathf.Rad2Deg));
                float score = land * 10f + len * 0.05f + turn * 0.04f;
                if (score < bestScore) { bestScore = score; bestA = a; }
            }
            Vector2 dd = new Vector2(Mathf.Cos(bestA), Mathf.Sin(bestA));
            Vector2 end = h + dd * (EdgeDistance(h, dd) + 70f);
            goal = new Vector3(end.x, 0f, end.y);
        }

        bool Gone()
        {
            Vector3 tailPos, t;
            Spine(BodyLength, out tailPos, out t);
            float m = 12f;
            CellRect r = Bands.SeaRect(map);
            bool headOut = head.x < r.minX - m || head.z < r.minZ - m || head.x > r.maxX + 1 + m || head.z > r.maxZ + 1 + m;
            bool tailOut = tailPos.x < r.minX - m || tailPos.z < r.minZ - m || tailPos.x > r.maxX + 1 + m || tailPos.z > r.maxZ + 1 + m;
            Vector2 sc = Bands.SeaCenter(map);
            bool away = Vector3.Dot(HeadDir, head - new Vector3(sc.x, 0f, sc.y)) > 0f;
            return headOut && tailOut && away;
        }

        bool OutOfReach()
        {
            CellRect r = Bands.SeaRect(map);
            return head.x < r.minX - 8f || head.z < r.minZ - 8f || head.x > r.maxX + 9f || head.z > r.maxZ + 9f;
        }

        public IntVec3 HeadCell()
        {
            CellRect r = Bands.SeaRect(map);
            return new IntVec3(Mathf.Clamp(Mathf.FloorToInt(head.x), r.minX, r.maxX), 0, Mathf.Clamp(Mathf.FloorToInt(head.z), r.minZ, r.maxZ));
        }

        public void End()
        {
            DropHeld();
            active = false;
            kind = Kind.None;
            mode = Mode.None;
            RemoveParts();
            target = null; prey = null; corpse = null; flailPrey = null;
            pinned.Clear(); stones.Clear(); food.Clear(); boats.Clear();
            swing = 0f; sweepAngle = 0f;
        }

        // Whatever it is holding in its jaws is dropped where it is (a carcass that is never thrown is not lost).
        void DropHeld()
        {
            heldChunk = false;
            if (held == null) return;
            Corpse c = held;
            held = null;
            if (c.Destroyed) return;
            if (active && map != null)
            {
                Thing placed;
                if (GenPlace.TryPlaceThing(c, HeadCell(), map, ThingPlaceMode.Near, out placed)) return;
            }
            if (!c.Destroyed) c.Destroy(DestroyMode.Vanish);
        }

        // ------------------------------------------------------------------ hitbox parts
        // The head, both arms of the hammer and a string of parts along the neck and body, each its own target; every
        // hit on any of them goes to its health. During the fin pin, the pinning fin is one more part. Only while it
        // hunts or fights: a feeding or passing Feeder cannot be touched.
        static readonly float[] SegAt = { 4f, 9f, 14f, 20f, 26f, 32f };
        static readonly float[] HammerAt = { -0.9f, -0.5f, 0.5f, 0.9f };

        void MakeParts()
        {
            RemoveParts();
            StripIsekaiRanks();
            PawnKindDef hk = DefDatabase<PawnKindDef>.GetNamedSilentFail("OS_Feeder");
            PawnKindDef bk = DefDatabase<PawnKindDef>.GetNamedSilentFail("OS_FeederBody");
            if (hk == null || bk == null) return;
            headPawn = PawnGenerator.GeneratePawn(hk, null);
            for (int i = 0; i < SegAt.Length + HammerAt.Length; i++) segs.Add(PawnGenerator.GeneratePawn(bk, null));
        }

        void RemoveParts()
        {
            foot.Clear();
            if (headPawn != null) Discard(headPawn);
            foreach (Pawn p in segs) Discard(p);
            if (pinPawn != null) Discard(pinPawn);
            headPawn = null; pinPawn = null;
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
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned) if (p is FeederPart) stray.Add(p);
            foreach (Pawn p in stray) Discard(p);
        }

        static void StripIsekaiRanks()
        {
            foreach (string dn in new[] { "OS_Feeder", "OS_FeederBody" })
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(dn);
                if (d == null || d.comps == null) continue;
                d.comps.RemoveAll(cp => cp != null && cp.GetType().Name == "CompProperties_MobRank");
                if (d.inspectorTabs != null) d.inspectorTabs.RemoveAll(t => t != null && t.FullName != null && t.FullName.StartsWith("IsekaiLeveling"));
                if (d.inspectorTabsResolved != null) d.inspectorTabsResolved.RemoveAll(t => t != null && t.GetType().FullName.StartsWith("IsekaiLeveling"));
            }
        }

        void PlaceParts(int tick)
        {
            if (!HasParts || mode == Mode.Dying) { if (headPawn != null || pinPawn != null) RemoveParts(); return; }
            if (headPawn == null || headPawn.Destroyed)
            {
                if (tick % 250 == 0) MakeParts();
                if (headPawn == null) return;
            }
            if (tick % 5 == 0) ComputeFootprint();
            Place(headPawn, HammerPoint(0f));
            int i = 0;
            for (int k = 0; k < HammerAt.Length && i < segs.Count; k++, i++) Place(segs[i], HammerPoint(HammerAt[k]));
            for (int k = 0; k < SegAt.Length && i < segs.Count; k++, i++)
            {
                Vector3 pos, tan;
                Spine(SegAt[k], out pos, out tan);
                Place(segs[i], pos + new Vector3(-tan.z, 0f, tan.x) * HeadSwing(SegAt[k]));
            }
            // The pinning fin is a target of its own while it holds its prey down.
            if (mode == Mode.PinHold)
            {
                if (pinPawn == null || pinPawn.Destroyed)
                {
                    PawnKindDef bk = DefDatabase<PawnKindDef>.GetNamedSilentFail("OS_FeederBody");
                    if (bk != null) pinPawn = PawnGenerator.GeneratePawn(bk, null);
                }
                Place(pinPawn, pinAt);
            }
            else if (pinPawn != null) { Discard(pinPawn); pinPawn = null; }
            bool hostile = Fighting;
            SetHostile(headPawn, hostile);
            foreach (Pawn p in segs) SetHostile(p, hostile);
            SetHostile(pinPawn, hostile);
        }

        void Place(Pawn p, Vector3 v)
        {
            if (p == null || p.Destroyed) return;
            IntVec3 c = new IntVec3(Mathf.FloorToInt(v.x), 0, Mathf.FloorToInt(v.z));
            if (!c.InBounds(map) || !Bands.InSea(map, c)) { if (p.Spawned) p.DeSpawn(DestroyMode.Vanish); return; }
            if (Under && !DeepStand(ref c)) { if (p.Spawned) p.DeSpawn(DestroyMode.Vanish); return; }     // never put down in rock or in a wall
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
            Vector3 hc, ht, hs;
            HammerFrame(out hc, out ht, out hs);
            for (float b = -1f; b <= 1.001f; b += 1f / 11f)
            {
                float bb = Mathf.Clamp(b, -0.97f, 0.97f);
                Vector3 c = HammerPoint(bb);
                float half = FeederArt.HammerThickAt(bb) * 0.5f;
                for (float k = -half; k <= half + 0.01f; k += 1f) AddFoot(c + ht * k);
            }
            for (float s = 2f; s <= 34f; s += 1f)
            {
                Vector3 p, t;
                Spine(s, out p, out t);
                Vector3 side = new Vector3(-t.z, 0f, t.x);
                p += side * HeadSwing(s);
                float hw = FeederArt.WidthAt(s) * 0.5f;
                for (float k = -hw; k <= hw + 0.01f; k += 1f) AddFoot(p + side * k);
            }
        }

        void AddFoot(Vector3 q)
        {
            var c = new IntVec3(Mathf.FloorToInt(q.x), 0, Mathf.FloorToInt(q.z));
            if (c.InBounds(map)) foot.Add(c);
        }

        static MentalStateDef wrath;

        static void SetHostile(Pawn p, bool on)
        {
            if (p == null || !p.Spawned || p.mindState == null || p.mindState.mentalStateHandler == null) return;
            if (wrath == null) wrath = DefDatabase<MentalStateDef>.GetNamedSilentFail("OS_FeederWrath") ?? MentalStateDefOf.Manhunter;
            bool angry = p.MentalStateDef == wrath;
            if (on && !angry) p.mindState.mentalStateHandler.TryStartMentalState(wrath, null, true, true, false, null, true, false, false);
            else if (!on && p.MentalState != null) p.MentalState.RecoverFromState();
        }

        // ------------------------------------------------------------------ being hurt
        // Its own health pool, with its own armour. Hits with no one behind them (the sea itself: waves, tsunamis,
        // whirlpools) are shrugged off, as are blows from the Devil Whale. A hit on the pinning fin also tears at it.
        public void TakeHit(DamageInfo dinfo, Pawn part)
        {
            if (!active || !HasParts || mode == Mode.Dying || mode == Mode.Escape) return;
            Thing by = dinfo.Instigator;
            if (dinfo.Def == null || !dinfo.Def.harmsHealth) return;
            // A blast with no one behind it (a bomb, a shell, a mine) still hurts; the sea's own blows do not.
            if (by == null && !dinfo.Def.isExplosive) return;
            if (by != null && (Feeder.IsPart(by) || LeviathanSea.IsPart(by))) return;
            float armor = 0.3f;
            if (dinfo.Def.armorCategory != null)
            {
                string cat = dinfo.Def.armorCategory.defName;
                if (cat == "Sharp") armor = 0.35f; else if (cat == "Blunt") armor = 0.3f; else if (cat == "Heat") armor = 0.5f;
            }
            float eff = scarredRun ? 0.05f : 0f;   // no armour to speak of: its size is its defence
            float dmg = dinfo.Amount * (1f - eff);
            if (dmg > 0f) hp -= dmg;
            if (part != null && part == pinPawn && mode == Mode.PinHold && dmg > 0f)
            {
                pinLimbHp -= dmg;
                if (pinLimbHp <= 0f) ReleasePin(true);
            }
            if (by == null) by = PickTarget(130f);
            if (by != null && by.MapHeld != map) by = VehicleOrSelf(by);
            // Under the sea, shot by someone shut indoors with nothing else to turn on: it turns on their shelter.
            if (Under && by != null && by.Spawned && by.Map == map && !ValidTarget(target) && !ValidTarget(by)) by = ShelterOf(by) ?? by;
            if (kind == Kind.Hunt) { if (by != null) Provoke(by); return; }
            if (kind != Kind.Fight) return;
            if (!ValidTarget(target) && ValidTarget(by)) target = by;
            if (!scarredRun && HealthFrac < EscapeAt) Escape();
            else if (hp <= 0f) Slain();
        }

        // Someone on a ship's deck counts as the ship.
        Thing VehicleOrSelf(Thing t)
        {
            Thing best = null;
            float bd = float.MaxValue;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (!Mover.IsVehicle(p) || p.Faction != Faction.OfPlayer) continue;
                float d = (p.DrawPos - head).sqrMagnitude;
                if (d < bd) { bd = d; best = p; }
            }
            return best ?? t;
        }

        public static bool IsPlayers(Thing t)
        {
            if (t == null) return false;
            if (t.Faction == Faction.OfPlayer) return true;
            Pawn p = t as Pawn;
            return p != null && p.HostFaction == Faction.OfPlayer;
        }

        public void Provoke(Thing by)
        {
            if (!active || kind == Kind.Fight) return;
            if (kind != Kind.Hunt)
            {
                // A feeding or passing Feeder has no body to fight with: it becomes the hunting one.
                FeederWorld w0 = FeederWorld.Get;
                kind = Kind.Hunt;
                scarredRun = w0 != null && w0.escaped && !w0.slain;
                maxHp = scarredRun ? MaxHpScarred : MaxHp; hp = maxHp;
                corpse = null;
                MakeParts();
            }
            kind = Kind.Fight;
            target = ValidTarget(by) ? by : PickTarget(160f);
            mode = Mode.Rising; modeTick = 0;
            fightStart = Find.TickManager.TicksGame;
            noTargetTicks = 0;
            prey = null;
            sweepAngle = 0f;
            FeederWorld w = FeederWorld.Get;
            if (OpenSeasMod.Settings.fightMusic > 0.001f) FeederMusic.Prepare(scarredRun);
            string who = target == null || (Under && !(target is Pawn)) ? "you" : target.LabelShort;
            if (Under)
                Find.LetterStack.ReceiveLetter(scarredRun ? "The Feeder remembers you" : "The Feeder turns on you",
                    scarredRun
                        ? "The Feeder has turned on " + who + ". It knows this place, and it knows you. Its broken hammer swings round, and the sound of it comes through the water into your teeth.\n\nIt will not flee this time."
                        : "The Feeder has turned on " + who + ". The silt lifts off the floor; the hammer swings round, plated and scarred and as wide as a house, and the water shakes with its voice.\n\n" +
                          "It does not bite to eat now. It crushes. Keep out of the open if you can, keep away from rock it can bring down on you, and watch for what it is about to do.",
                    LetterDefOf.ThreatBig, new LookTargets(HeadCell(), map));
            else
            Find.LetterStack.ReceiveLetter(scarredRun ? "The Feeder remembers you" : "The Feeder turns on you",
                scarredRun
                    ? "The Feeder has turned on " + who + ". It knows this place, and it knows you. Its hammer rises out of the sea, and the sound of it comes up through the water into your teeth.\n\nIt will not flee this time."
                    : "The Feeder has turned on " + who + ". The water heaves; the hammer comes up, plated and scarred and as wide as a house, and the sea shakes with its voice.\n\n" +
                      "It does not bite to eat now. It crushes. Stay out of the water if you can, stay off the shore near it, and watch the water for what it is about to do.",
                LetterDefOf.ThreatBig, new LookTargets(HeadCell(), map));
            if (w != null) w.seenRise = true;
        }

        public bool ValidTarget(Thing t)
        {
            if (t == null || !t.Spawned || t.Map != map || !Bands.InSea(map, t.Position)) return false;
            Pawn p = t as Pawn;
            if (p != null && (p.Dead || Feeder.IsPart(p) || LeviathanSea.IsPart(p))) return false;
            return NearSea(t.Position, 2.1f);
        }

        Thing PickTarget(float range)
        {
            Thing best = null;
            float bestScore = float.MaxValue;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (!(IsPlayers(p) || PirateShips.IsPirateShip(p)) || p.Dead || p.Flying || !ValidTarget(p)) continue;
                float d = (p.DrawPos - head).magnitude;
                if (d > range) continue;
                float score = d * (Mover.IsVehicle(p) ? 0.8f : 1f);
                if (score < bestScore) { bestScore = score; best = p; }
            }
            return best;
        }

        static float TargetRadius(Thing t)
        {
            if (t == null) return 0f;
            try { CellRect r = t.OccupiedRect(); return Mathf.Max(r.Width, r.Height) * 0.5f; } catch { return 0.5f; }
        }

        // ------------------------------------------------------------------ behaviour
        void Step(int tick)
        {
            modeTick++;
            float surfRate = 0.008f;
            float speedUp = Frenzied ? 1.35f : 1f;
            bool deepDone = Under && StepDeep(tick, ref surfRate);      // under the sea some of these are other things (FeederDeep.cs)
            if (!active) return;
            if (!deepDone)
            switch (mode)
            {
                // ---------------- feeding
                case Mode.Approach:
                {
                    if (!CorpseOk()) { LoseMeal(); break; }
                    feedAt = corpse.DrawPos;
                    surfaceTarget = -0.85f;
                    float want = Mathf.Atan2(feedAt.z - head.z, feedAt.x - head.x);
                    Steer(Avoid(want, 18f), 0.7f);
                    speed = Mathf.MoveTowards(speed, 0.07f, 0.002f);
                    float d = Flat(head - feedAt);
                    if (d < (circleR > 0f ? circleR + 5f : 30f)) { mode = circleR > 0f ? Mode.Circle : Mode.Close; modeTick = 0; lastCircleA = Mathf.Atan2(head.z - feedAt.z, head.x - feedAt.x); }
                    else if (modeTick > 9000) LoseMeal();
                    break;
                }
                case Mode.Circle:
                {
                    // Once around the body, slowly, rising as it goes.
                    if (!CorpseOk()) { LoseMeal(); break; }
                    feedAt = corpse.DrawPos;
                    float a = Mathf.Atan2(head.z - feedAt.z, head.x - feedAt.x);
                    float dist = Flat(head - feedAt);
                    Vector3 want = feedAt + new Vector3(Mathf.Cos(a + 0.5f * circleDir), 0f, Mathf.Sin(a + 0.5f * circleDir)) * circleR;
                    want += (feedAt - head).normalized * (dist - circleR) * 0.4f;
                    Steer(Mathf.Atan2(want.z - head.z, want.x - head.x), 1.3f);
                    speed = Mathf.MoveTowards(speed, 0.06f, 0.002f);
                    surfaceTarget = Mathf.Lerp(-0.85f, -0.3f, Mathf.Clamp01(circleAcc / (Mathf.PI * 2f)));
                    if (circleAcc > Mathf.PI * 1.85f || modeTick > 3000) { mode = Mode.Close; modeTick = 0; Play("OS_Feeder_Groan", 0.7f); }
                    break;
                }
                case Mode.Close:
                {
                    if (!CorpseOk()) { LoseMeal(); break; }
                    feedAt = corpse.DrawPos;
                    surfaceTarget = -0.25f;
                    Steer(Mathf.Atan2(feedAt.z - head.z, feedAt.x - head.x), 1.1f);
                    speed = Mathf.MoveTowards(speed, 0.05f, 0.002f);
                    if (Flat(Mouth() - feedAt) < 13f || modeTick > 2400) { mode = Mode.Bulge; modeTick = 0; Play("OS_Feeder_Bulge"); Play("OS_Feeder_Groan"); }
                    break;
                }
                case Mode.Bulge:
                {
                    // The water over the body swells; something is coming up under it.
                    if (CorpseOk()) feedAt = corpse.DrawPos;
                    surfaceTarget = -0.1f;
                    float d = Flat(Mouth() - feedAt);
                    Steer(Mathf.Atan2(feedAt.z - head.z, feedAt.x - head.x), 1.2f);
                    speed = Mathf.Clamp((d - 0.5f) / Mathf.Max(20f, 240f - modeTick), 0.004f, 0.07f);
                    if (modeTick % 8 == 0) Bubbles(feedAt, 3.5f, 2);
                    if (modeTick % 40 == 0) Shake(0.5f + modeTick / 120f);
                    if (modeTick >= 240) { mode = Mode.Reveal; modeTick = 0; }
                    break;
                }
                case Mode.Reveal:
                {
                    // It shows itself: the hammer breaks the surface, the jaws open over the body and close.
                    surfRate = 0.03f;
                    speed = Mathf.MoveTowards(speed, 0.006f, 0.004f);
                    if (modeTick == 1)
                    {
                        surface = Mathf.Max(surface, 0.15f);
                        surfaceTarget = 0.85f;
                        Play("OS_Feeder_Breach"); Play("OS_Feeder_Exhale", 0.8f);
                        Shake(6f);
                        Splashes(12f, 30, 4.5f);
                        HammerSpray(6, 4f);
                        FeederWorld w = FeederWorld.Get;
                        if (w != null && !w.seenRise) { w.seenRise = true; Messages.Message("The Feeder rises to feed.", new LookTargets(HeadCell(), map), MessageTypeDefOf.ThreatSmall, true); }
                    }
                    if (modeTick == 12) jawTarget = 1f;
                    if (modeTick == 75) { BiteFeed(); jaw = 0.25f; jawTarget = 0f; }
                    if (modeTick > 90 && modeTick < 230) jawTarget = 0.12f + 0.16f * Mathf.Abs(Mathf.Sin(modeTick * 0.13f));
                    if (modeTick == 110) Play("OS_Feeder_Chew");
                    if (modeTick % 9 == 0) Splashes(8f, 2, 2.5f);
                    if (modeTick >= 240)
                    {
                        if (Scarred && kind == Kind.Feed) { mode = Mode.Mourn; modeTick = 0; }     // it weeps over what it has become
                        else AfterBite();
                    }
                    break;
                }
                case Mode.Leave:
                {
                    surfRate = 0.006f;
                    surfaceTarget = -1f; jawTarget = 0f;
                    Steer(Avoid(Mathf.Atan2(goal.z - head.z, goal.x - head.x), 16f), 0.9f);
                    speed = Mathf.MoveTowards(speed, 0.075f, 0.0015f);
                    if (kind == Kind.Hunt && modeTick % 60 == 0) { Thing t = InPathPlayer(); if (t != null) { Provoke(t); break; } }
                    if (Gone() || modeTick > 12000) { End(); return; }
                    break;
                }
                // ---------------- passing
                case Mode.Cross:
                {
                    surfaceTarget = -0.6f + 0.25f * Mathf.Sin(tick / 520f);
                    float weave = 0.3f * Mathf.Sin(tick / 800f) + 0.12f * Mathf.Sin(tick / 260f);
                    Steer(Avoid(Mathf.Atan2(goal.z - head.z, goal.x - head.x) + weave, 18f), 0.6f);
                    speed = Mathf.MoveTowards(speed, 0.065f, 0.002f);
                    if (visit != 0 && !visitDone && VisitReady()) { BeginVisit(); break; }
                    if (Gone() || modeTick > 15000) { End(); return; }
                    break;
                }
                // ---------------- hunting
                case Mode.Hunting:
                {
                    surfaceTarget = 0.08f + 0.2f * Mathf.Sin(tick / 380f) + 0.06f * Mathf.Sin(tick / 97f);
                    if (modeTick % 60 == 1) RefreshFood();
                    if (modeTick % 60 == 31) { Thing t = InPathPlayer(); if (t != null) { Provoke(t); break; } }
                    if (modeTick % 10 == 3 && FoodInReach()) { mode = Mode.Catch; modeTick = 0; break; }
                    Pawn pp0 = prey as Pawn;
                    bool chasing = prey != null && prey.Spawned && prey.Map == map && (pp0 == null || !pp0.Dead);
                    if (chasing)
                    {
                        Vector3 pp = prey.DrawPos;
                        float want = Mathf.Atan2(pp.z - head.z, pp.x - head.x);
                        if (Flat(pp - head) > 14f) want = Avoid(want, 16f);
                        Steer(want, 1.3f);
                        speed = Mathf.MoveTowards(speed, 0.1f, 0.003f);
                    }
                    else
                    {
                        prey = null;
                        float weave = 0.25f * Mathf.Sin(tick / 700f);
                        Steer(Avoid(Mathf.Atan2(goal.z - head.z, goal.x - head.x) + weave, 18f), 0.8f);
                        speed = Mathf.MoveTowards(speed, 0.075f, 0.002f);
                        if (Gone()) { End(); return; }
                    }
                    if (modeTick > 30000) { SetLeaveGoal(); mode = Mode.Leave; modeTick = 0; }
                    break;
                }
                case Mode.Catch:
                {
                    // A lunge to the surface, jaws wide, and they shut on whatever is there.
                    surfRate = 0.025f;
                    speed = Mathf.MoveTowards(speed, 0.05f, 0.004f);
                    if (modeTick == 1) { surfaceTarget = 0.7f; jawTarget = 1f; Play("OS_Feeder_Breach", 0.8f); Shake(3f); Splashes(8f, 14, 3.5f); HammerSpray(4, 3f); }
                    if (modeTick == 24) { EatInReach(); jaw = 0.2f; jawTarget = 0f; }
                    if (modeTick % 6 == 0) Splashes(6f, 2, 2.5f);
                    if (modeTick >= 95) { mode = Mode.Hunting; modeTick = 0; prey = null; }
                    break;
                }
                // ---------------- the fight
                case Mode.Rising:
                {
                    // The hammer comes up and it roars (no more than that: the fight is in what it does next).
                    surfRate = 0.02f;
                    speed = Mathf.MoveTowards(speed, 0.01f, 0.003f);
                    surfaceTarget = 1f;
                    if (modeTick == 2)
                    {
                        Play("OS_Feeder_Roar"); Play("OS_Feeder_Breach");
                        Shake(7f);
                        jawTarget = 1f;
                        Splashes(16f, 40, 5f);
                        HammerSpray(10, 5f);
                    }
                    if (modeTick == 150) jawTarget = 0f;
                    if (modeTick >= 240) StartCircling(tick);
                    break;
                }
                case Mode.Circling:
                {
                    surfaceTarget = 0.38f; jawTarget = 0f; rearTarget = 0f;
                    if ((!ValidTarget(target) || !IsPlayersOrAttacker(target)) && (target != null || modeTick % 60 == 1)) target = PickTarget(130f);
                    if (target == null)
                    {
                        if (++noTargetTicks > 1200) { LoseInterest(); break; }
                        Steer(Avoid(Mathf.Atan2(goal.z - head.z, goal.x - head.x), 16f), 0.8f);
                        speed = Mathf.MoveTowards(speed, 0.08f, 0.003f);
                        break;
                    }
                    noTargetTicks = 0;
                    Vector3 tp = target.DrawPos;
                    orbit = Vector3.Lerp(orbit, tp, 0.03f);
                    float R = 30f + TargetRadius(target);
                    float a = Mathf.Atan2(head.z - orbit.z, head.x - orbit.x);
                    float dist = Flat(head - orbit);
                    Vector3 want = orbit + new Vector3(Mathf.Cos(a + 0.45f * orbitDir), 0f, Mathf.Sin(a + 0.45f * orbitDir)) * R;
                    want += (orbit - head).normalized * (dist - R) * 0.4f;
                    Steer(Mathf.Atan2(want.z - head.z, want.x - head.x), 1.3f * speedUp);
                    speed = Mathf.MoveTowards(speed, 0.11f * speedUp, 0.003f);
                    if (tick >= nextAttack && dist < R * 1.7f) Attack(tick);
                    break;
                }
                case Mode.ThrashWindup:
                {
                    // It lowers its hammer and turns on its prey; the water churns down the line it will take.
                    speed = Mathf.MoveTowards(speed, 0.015f, 0.004f);
                    surfaceTarget = 0.6f; jawTarget = 0.2f;
                    if (ValidTarget(target)) Steer(Mathf.Atan2(target.DrawPos.z - head.z, target.DrawPos.x - head.x), 2.4f * speedUp);
                    swing = 0.08f * Mathf.Sin(modeTick * 0.9f);
                    if (modeTick % 14 == 0) Splashes(6f, 3, 2.8f);
                    if (modeTick >= windup)
                    {
                        thrashDir = HeadDir;
                        thrashTravel = 0f;
                        swingPhase = 0f; swingIndex = 0; swingConnected = false; chargeHit.Clear();
                        hitOnce.Clear();
                        mode = Mode.Thrash; modeTick = 0;
                        Play("OS_Feeder_Thrash"); Play("OS_Feeder_Roar", 0.85f);
                        Shake(4f);
                    }
                    break;
                }
                case Mode.Thrash:
                {
                    // The charge: straight on, the hammer swung hard left and right like a hammer, about two and a
                    // half swings a second; each swing smashes what it passes over.
                    speed = Mathf.MoveTowards(speed, 0.4f + (Frenzied ? 0.12f : 0f), 0.035f);
                    heading = Mathf.Atan2(thrashDir.z, thrashDir.x);
                    surfaceTarget = 0.85f; jawTarget = 0.25f;
                    swingPhase += Mathf.PI * 2f / (Frenzied ? 40f : 46f);
                    float sn = Mathf.Sin(swingPhase);
                    swing = Mathf.Sign(sn) * Mathf.Pow(Mathf.Abs(sn), 0.55f) * Mathf.Clamp01(modeTick / 10f);
                    // A new swing begins at each extreme: throw spray off the hammer's ends, start a fresh strike.
                    int idx = Mathf.FloorToInt((swingPhase + Mathf.PI * 0.5f) / Mathf.PI);
                    if (idx != swingIndex) { swingIndex = idx; swingConnected = false; hitOnce.Clear(); HammerSpray(5, 4f); }
                    thrashTravel += speed;
                    ThrashHits();
                    if (modeTick % 3 == 0) Splashes(8f, 3, 3.8f);
                    float R = 30f + TargetRadius(target);
                    if (thrashTravel > 2f * R + 28f || OutOfReach() || Beached())
                    {
                        if (Under) ThrashCrash();          // into rock: stone comes down
                        mode = Mode.ThrashRecover; modeTick = 0;
                        Play("OS_Feeder_Groan", 0.8f);
                    }
                    break;
                }
                case Mode.ThrashRecover:
                {
                    speed = Mathf.MoveTowards(speed, 0.08f, 0.01f);
                    swing = Mathf.MoveTowards(swing, 0f, 0.05f);
                    jawTarget = 0f;
                    Steer(heading + 2.4f * orbitDir * Mathf.Deg2Rad, 2f);
                    if (modeTick >= 100)
                    {
                        swing = 0f;
                        if (chainLeft > 0 && ValidTarget(target)) { chainLeft--; windup = 50; mode = Mode.ThrashWindup; modeTick = 0; Play("OS_Feeder_Roar", 0.7f); }
                        else { if (Rand.Chance(0.3f)) orbitDir = -orbitDir; StartCircling(tick, false); }
                    }
                    break;
                }
                case Mode.SweepWindup:
                {
                    speed = Mathf.MoveTowards(speed, 0.03f, 0.004f);
                    sweepAngle = Mathf.MoveTowards(sweepAngle, -12f, 0.5f);           // drawn back before the blow
                    if (modeTick >= 60) { mode = Mode.Sweep; modeTick = 0; hitOnce.Clear(); Play("OS_Feeder_Swing", 0.8f); Shake(2.5f); }
                    break;
                }
                case Mode.Sweep:
                {
                    float p = Mathf.Clamp01(modeTick / 34f);
                    sweepAngle = Mathf.Lerp(-12f, 125f, 1f - (1f - p) * (1f - p));
                    speed = Mathf.MoveTowards(speed, 0.03f, 0.004f);
                    if (modeTick % 2 == 0 && modeTick <= 36) SweepHits();
                    if (modeTick % 4 == 0) SweepSplashes();
                    if (modeTick >= 40) { mode = Mode.SweepReturn; modeTick = 0; }
                    break;
                }
                case Mode.SweepReturn:
                {
                    sweepAngle = Mathf.MoveTowards(sweepAngle, 0f, 2.2f);
                    speed = Mathf.MoveTowards(speed, 0.07f, 0.004f);
                    if (sweepAngle <= 0.01f && modeTick > 20) { sweepAngle = 0f; StartCircling(tick, false); }
                    break;
                }
                case Mode.RamDive:
                {
                    // Gone under; only a darkness churning beneath its prey gives it away.
                    surfaceTarget = -1f; jawTarget = 0f;
                    if (ValidTarget(target)) ramAt = Vector3.Lerp(ramAt, target.DrawPos, 0.08f);
                    Steer(Mathf.Atan2(ramAt.z - head.z, ramAt.x - head.x), 3.5f * speedUp);
                    speed = Mathf.MoveTowards(speed, 0.22f * speedUp, 0.008f);
                    if (modeTick % 10 == 0) Bubbles(ramAt, 4f, 2);
                    if ((modeTick > 60 && Flat(Mouth() - ramAt) < 3.5f) || modeTick > 420) { mode = Mode.RamErupt; modeTick = 0; }
                    break;
                }
                case Mode.RamErupt:
                {
                    surfRate = 0.05f;
                    speed = Mathf.MoveTowards(speed, 0.03f, 0.02f);
                    if (modeTick == 1)
                    {
                        surface = Mathf.Max(surface, 0.3f);
                        surfaceTarget = 0.95f; jawTarget = 0.6f;
                        Play("OS_Feeder_Breach"); Play("OS_Feeder_Impact");
                        Shake(10f);
                        RamImpact();
                        HammerSpray(8, 5f);
                    }
                    if (modeTick == 60) jawTarget = 0f;
                    if (modeTick >= 110) StartCircling(tick, false);
                    break;
                }
                case Mode.HammerDive:
                {
                    // Down to the foot of the bank under the shore it means to break.
                    surfaceTarget = -0.6f; jawTarget = 0f;
                    Steer(Mathf.Atan2(hammerAt.z - head.z, hammerAt.x - head.x), 2.5f * speedUp);
                    speed = Mathf.MoveTowards(speed, 0.2f * speedUp, 0.006f);
                    if (modeTick % 12 == 0) Bubbles(hammerAt, 3f, 2);
                    if (Flat(Mouth() - hammerAt) < 9f || modeTick > 330) { mode = Mode.HammerBlows; modeTick = 0; }
                    break;
                }
                case Mode.HammerBlows:
                {
                    // Three blows of the hammer into the bank, the cracks spreading with each; then the shore goes.
                    speed = Mathf.MoveTowards(speed, 0.01f, 0.006f);
                    Steer(Mathf.Atan2(hammerAt.z - head.z, hammerAt.x - head.x), 1f);
                    surfaceTarget = 0.25f;
                    int[] blows = { 30, 100, 170 };
                    bool blow = false;
                    for (int k = 0; k < blows.Length; k++) if (modeTick == blows[k]) { HammerBlow(k); blow = true; }
                    if (!blow) rear = Mathf.MoveTowards(rear, 0.4f, 0.012f);          // drawing back for the next
                    if (modeTick >= 240) { HammerCollapse(); mode = Mode.HammerRise; modeTick = 0; }
                    break;
                }
                case Mode.HammerRise:
                {
                    rear = Mathf.MoveTowards(rear, 0f, 0.02f);
                    surfaceTarget = 0.5f;
                    speed = Mathf.MoveTowards(speed, 0.06f, 0.003f);
                    Steer(heading + 1.6f * orbitDir * Mathf.Deg2Rad, 1.6f);
                    if (modeTick >= 80) StartCircling(tick, false);
                    break;
                }
                case Mode.PinRaise:
                {
                    // A rear fin lifts out of the sea over its prey; its shadow grows over them; then it comes down.
                    speed = Mathf.MoveTowards(speed, 0.03f, 0.004f);
                    surfaceTarget = 0.3f;
                    if (modeTick < 35 && ValidTarget(target)) pinAt = Vector3.Lerp(pinAt, target.DrawPos, 0.15f);
                    if (modeTick == 50) Play("OS_Feeder_Swing", 0.7f);
                    if (modeTick % 10 == 0) FinDrips();
                    if (modeTick >= 125) PinSlam();
                    break;
                }
                case Mode.PinHold:
                {
                    speed = Mathf.MoveTowards(speed, 0.01f, 0.004f);
                    HoldPinned();
                    if (modeTick % 20 == 0) Bubbles(pinAt, 3f, 2);
                    if (modeTick >= 480) ReleasePin(false);
                    break;
                }
                case Mode.PinRelease:
                {
                    if (modeTick % 8 == 0) FinDrips();
                    if (modeTick >= 50) StartCircling(tick, false);
                    break;
                }
                case Mode.FlailSeize:
                {
                    // It goes for something to swing: a body, a downed creature.
                    surfaceTarget = 0.3f; jawTarget = 0.7f;
                    bool ok = flailPrey != null && flailPrey.Spawned && flailPrey.Map == map;
                    if (ok)
                    {
                        Steer(Mathf.Atan2(flailPrey.DrawPos.z - head.z, flailPrey.DrawPos.x - head.x), 3f * speedUp);
                        speed = Mathf.MoveTowards(speed, 0.22f * speedUp, 0.008f);
                        if (Flat(Mouth() - flailPrey.DrawPos) < 4.5f + TargetRadius(flailPrey)) { Seize(); break; }
                    }
                    if (!ok || modeTick > 260) { flailPrey = null; heldChunk = true; heldSize = 2.5f; StartFlailSwing(); }
                    break;
                }
                case Mode.FlailSwing:
                {
                    // Swung like a club: the hammer whips from side to side with the carcass in its jaws.
                    surfaceTarget = 0.85f; jawTarget = 0.45f;
                    speed = Mathf.MoveTowards(speed, 0.03f, 0.004f);
                    float p = modeTick / 100f;
                    swing = Mathf.Sin(p * Mathf.PI * 3f) * 1.1f * FeederArt.S(0f, 0.1f, p);
                    if (modeTick == 20 || modeTick == 53 || modeTick == 86) { Play("OS_Feeder_Swing", 0.85f); hitOnce.Clear(); }
                    if (modeTick % 3 == 0) FlailSwingHits();
                    if (modeTick % 5 == 0) Splashes(6f, 2, 3f);
                    if (modeTick >= 100)
                    {
                        flyFrom = Mouth();
                        swing = 0f; jaw = 1f; jawTarget = 0f;
                        Play("OS_Feeder_Roar", 0.8f);
                        mode = Mode.FlailThrow; modeTick = 0;
                    }
                    break;
                }
                case Mode.FlailThrow:
                {
                    speed = Mathf.MoveTowards(speed, 0.04f, 0.004f);
                    if (modeTick >= FlightTicks) FlailLand();
                    break;
                }
                case Mode.HeaveTear:
                {
                    // It drives its jaws into the seabed and tears it up.
                    speed = Mathf.MoveTowards(speed, 0.02f, 0.004f);
                    surfaceTarget = 0.15f; jawTarget = 0.7f; rear = Mathf.MoveTowards(rear, 0f, 0.02f);
                    if (modeTick % 6 == 0) { Bubbles(Mouth(), 4f, 3); Splashes(4f, 2, 3f); }
                    if (modeTick == 30 || modeTick == 60) Shake(1.5f);
                    if (modeTick >= 90) StartHeaveSpit(tick);
                    break;
                }
                case Mode.HeaveSpit:
                {
                    // Head up, spitting stone.
                    surfaceTarget = 0.85f; jawTarget = 0.8f;
                    rear = Mathf.MoveTowards(rear, 0.5f, 0.015f);
                    speed = Mathf.MoveTowards(speed, 0.02f, 0.004f);
                    if (stones.Count == 0 && modeTick > 40) { rear = Mathf.Min(rear, 0.5f); jawTarget = 0f; StartCircling(tick, false); }
                    break;
                }
                case Mode.Escape:
                {
                    surfRate = 0.006f;
                    surfaceTarget = -1f; jawTarget = 0f; rear = Mathf.MoveTowards(rear, 0f, 0.05f); swing = 0f; sweepAngle = 0f;
                    Steer(Avoid(Mathf.Atan2(goal.z - head.z, goal.x - head.x), 16f), 1.2f);
                    speed = Mathf.MoveTowards(speed, 0.13f, 0.003f);
                    if (modeTick % 25 == 0) Splashes(BodyLength * 0.5f, 3, 3f);
                    if (Gone() || modeTick > 9000) { End(); return; }
                    break;
                }
                case Mode.Dying:
                {
                    speed = Mathf.MoveTowards(speed, 0.008f, 0.004f);
                    Steer(heading + 0.25f * Mathf.Deg2Rad, 0.3f);
                    surfRate = modeTick < 220 ? 0.02f : 0.004f;
                    surfaceTarget = modeTick < 220 ? 1f : -1f;
                    rearTarget = 0f;
                    rear = modeTick < 200 ? Mathf.MoveTowards(rear, 0.55f, 0.01f) : Mathf.MoveTowards(rear, 0f, 0.01f);
                    jawTarget = modeTick < 260 ? 0.8f + 0.2f * Mathf.Sin(modeTick * 0.2f) : 0.15f;
                    swing = modeTick < 200 ? 0.3f * Mathf.Sin(modeTick * 0.3f) * (1f - modeTick / 200f) : 0f;
                    if (modeTick == 200) { Play("OS_Feeder_Death"); Shake(6f); Splashes(16f, 30, 4.5f); }
                    if (modeTick == 300) DropRemains();
                    if (modeTick % 15 == 0) Splashes(BodyLength * 0.6f, 3, 3.2f);
                    if (modeTick % 20 == 0 && modeTick > 220) Bubbles(head, 8f, 3);
                    if (modeTick >= 760) { End(); return; }
                    break;
                }
                default:
                    StepScarred(tick, ref surfRate);
                    break;
            }
            if (!active) return;
            ScarredTick(tick);
            if (Under) DeepTick(tick);
            // Move.
            // It keeps to the water: it bends along the coast, and comes about where the way is shut. The one
            // exception is the bite itself, when its jaws may come up over the very edge of the shore. (A charge has
            // its own beaching.)
            bool go = true;
            bool freeing = Under ? UnstickDeep() : Unstick();
            if (!freeing && mode != Mode.Thrash && mode != Mode.Dying && mode != Mode.Bulge && mode != Mode.Reveal && mode != Mode.S2LeapAir && mode != Mode.DeepPin && mode != Mode.DeepStrip)
                go = Under ? DeepGuard(3f, 5f) : WaterWay.Guard(map, head, ref heading, speed, 4f, 5f);
            Vector3 dir = freeing ? HeadDir : mode == Mode.Thrash ? thrashDir : mode == Mode.S2LeapAir ? s2Dir : HeadDir;
            if (go) head += dir * (freeing ? Mathf.Max(speed, 0.09f) : speed);
            if (trail.Count == 0 || (head - trail[trail.Count - 1]).sqrMagnitude > 0.09f)
            {
                trail.Add(head);
                float total = 0f;
                int keep = trail.Count - 1;
                for (int i = trail.Count - 1; i > 0; i--) { total += (trail[i] - trail[i - 1]).magnitude; keep = i - 1; if (total > BodyLength + 10f) break; }
                if (keep > 0) trail.RemoveRange(0, keep);
            }
            if (mode == Mode.Circle)
            {
                float aNow = Mathf.Atan2(head.z - feedAt.z, head.x - feedAt.x);
                circleAcc += Mathf.Abs(Mathf.DeltaAngle(lastCircleA * Mathf.Rad2Deg, aNow * Mathf.Rad2Deg)) * Mathf.Deg2Rad;
                lastCircleA = aNow;
            }
            surface = Mathf.MoveTowards(surface, surfaceTarget, surfRate);
            jaw = Mathf.MoveTowards(jaw, jawTarget, jawTarget < jaw && (mode == Mode.Reveal || mode == Mode.Catch) ? 0.2f : 0.045f);
            bool rearOwn = mode == Mode.Search || mode == Mode.Dying || mode == Mode.HammerBlows || mode == Mode.HammerRise || mode == Mode.HeaveTear || mode == Mode.HeaveSpit;
            if (!rearOwn) rear = Mathf.MoveTowards(rear, rearTarget, 0.03f);
            bool swingOwn = S2SwingOwn || mode == Mode.Thrash || mode == Mode.ThrashWindup || mode == Mode.ThrashRecover || mode == Mode.FlailSwing || mode == Mode.Dying || mode == Mode.DeepStrip;
            if (!swingOwn) swing = Mathf.MoveTowards(swing, 0f, 0.05f);
            BuildSpine();
        }

        static float Flat(Vector3 v) { return new Vector2(v.x, v.z).magnitude; }

        // ------------------------------------------------------------------ getting unstuck
        // Its bite may carry its head up over the shore, and then keeping to the water and making for where it wants
        // to go can pull it opposite ways, so that it holds there, pivoting. Every five seconds, in the modes where
        // it ought to be swimming, it is checked: if its head has gone less than three tiles since the last check,
        // it is stuck, and for a while it makes straight for the nearest open water, over the shore if need be. Stuck
        // twice in a row while making for a body, it gives up on the body. (Not saved: a load just starts afresh.)
        const int StuckEvery = 300;
        Vector3 stuckFrom;
        int stuckNext, stuckStrikes, freeLeft;
        Vector3 freeTo;

        bool Swimming()
        {
            return mode == Mode.Approach || mode == Mode.Circle || mode == Mode.Close || mode == Mode.Leave || mode == Mode.Cross
                || mode == Mode.Hunting || mode == Mode.Circling || mode == Mode.Seek;
        }

        bool Unstick()
        {
            try
            {
                int now = Find.TickManager.TicksGame;
                if (freeLeft > 0)
                {
                    freeLeft--;
                    Vector3 to = freeTo - head;
                    if (Flat(to) < 2f) { freeLeft = 0; return false; }
                    Steer(Mathf.Atan2(to.z, to.x), 8f);
                    return true;
                }
                if (!Swimming()) { stuckNext = 0; return false; }
                if (stuckNext == 0 || now < stuckNext - StuckEvery * 2) { stuckNext = now + StuckEvery; stuckFrom = head; return false; }
                if (now < stuckNext) return false;
                stuckNext = now + StuckEvery;
                bool stuck = Flat(head - stuckFrom) < 3f;
                stuckFrom = head;
                if (!stuck) { stuckStrikes = 0; return false; }
                stuckStrikes++;
                if (stuckStrikes >= 2 && (mode == Mode.Approach || mode == Mode.Circle || mode == Mode.Close)) LoseMeal();
                Vector3 to2;
                if (!OpenWaterNear(out to2)) return false;
                freeTo = to2;
                freeLeft = 360;
                return true;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Feeder getting unstuck: " + e, 0x0A51A5F2); return false; }
        }

        // The nearest point with water all round it for six tiles (or, failing that, any water), looking out to 60.
        bool OpenWaterNear(out Vector3 at)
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
                    if (!WaterWay.Open(map, p.x, p.z)) continue;
                    bool open = true;
                    for (int j = 0; j < 8 && open; j++)
                    {
                        float b = j * Mathf.PI / 4f;
                        if (!WaterWay.Open(map, p.x + Mathf.Cos(b) * 6f, p.z + Mathf.Sin(b) * 6f)) open = false;
                    }
                    if (open) { at = p; return true; }
                    if (!haveLoose) { haveLoose = true; loose = p; }
                }
            }
            if (haveLoose) { at = loose; return true; }
            return false;
        }

        // The bite is done: on to another body, or away.
        void AfterBite()
        {
            jawTarget = 0f; surfaceTarget = -1f;
            Play("OS_Feeder_Exhale");
            Splashes(10f, 16, 3.5f);
            // One more body, if another lies somewhere else along the water: two at most in a visit (three on the floor
            // under the sea, where it noses from one to the next).
            Corpse next = kind == Kind.Feed && meals < (Under ? 3 : 2) ? NextMeal() : null;
            if (next != null)
            {
                corpse = next; feedAt = next.DrawPos;
                circleR = 0f; circleAcc = 0f;
                surfaceTarget = -0.85f;
                mode = Mode.Approach; modeTick = 0;
                Messages.Message("The Feeder is not finished. It turns toward another body.", new LookTargets(next), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            SetLeaveGoal();
            mode = Mode.Leave; modeTick = 0;
        }

        void Steer(float want, float maxDegPerTick)
        {
            float d = Mathf.DeltaAngle(heading * Mathf.Rad2Deg, want * Mathf.Rad2Deg);
            heading += Mathf.Clamp(d, -maxDegPerTick, maxDegPerTick) * Mathf.Deg2Rad;
        }

        // Keep to the water: if land lies ahead along `want`, the nearest heading that is clear.
        float Avoid(float want, float probe)
        {
            if (ClearAlong(want, probe)) return want;
            float[] offs = { 25f, -25f, 50f, -50f, 80f, -80f, 115f, -115f, 150f, -150f };
            foreach (float o in offs)
            {
                float a = want + o * Mathf.Deg2Rad;
                if (ClearAlong(a, probe)) return a;
            }
            return want;
        }

        bool ClearAlong(float a, float probe)
        {
            Vector3 d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            for (float t = 5f; t <= probe; t += 4f)
            {
                Vector3 p = head + d * t;
                if (!Passable(new IntVec3(Mathf.FloorToInt(p.x), 0, Mathf.FloorToInt(p.z)))) return false;
            }
            return true;
        }

        // Ploughed up onto land during a charge.
        bool Beached()
        {
            Vector3 m = Mouth();
            IntVec3 c = new IntVec3(Mathf.FloorToInt(m.x + thrashDir.x * 3f), 0, Mathf.FloorToInt(m.z + thrashDir.z * 3f));
            IntVec3 c2 = new IntVec3(Mathf.FloorToInt(m.x), 0, Mathf.FloorToInt(m.z));
            return !Passable(c) && !Passable(c2);
        }

        bool CorpseOk()
        {
            return corpse != null && corpse.Spawned && corpse.Map == map && Bands.InSea(map, corpse.Position);
        }

        // The nearest other body it can reach, for a second helping.
        Corpse NextMeal()
        {
            Corpse best = null;
            float bd = float.MaxValue;
            List<Thing> list = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            for (int i = 0; i < list.Count; i++)
            {
                Corpse c = list[i] as Corpse;
                if (!Edible(c)) continue;
                float d = Flat(c.DrawPos - head);
                if (d < bd) { bd = d; best = c; }
            }
            return best;
        }

        // The body is gone (eaten by something else, carried off, drifted away): it turns back out to sea.
        void LoseMeal()
        {
            corpse = null;
            SetLeaveGoal();
            mode = Mode.Leave; modeTick = 0;
        }

        void LoseInterest()
        {
            Messages.Message(Under ? "The Feeder loses interest and turns away to hunt elsewhere." : "The Feeder loses interest and sinks away to hunt elsewhere.", new LookTargets(HeadCell(), map), MessageTypeDefOf.NeutralEvent, false);
            kind = Kind.Hunt;
            target = null;
            rearTarget = 0f; sweepAngle = 0f; swing = 0f;
            SetLeaveGoal();
            mode = Mode.Leave; modeTick = 0;
        }

        bool IsPlayersOrAttacker(Thing t)
        {
            if (IsPlayers(t) || PirateShips.IsPirateShip(t)) return true;
            Pawn p = t as Pawn;
            return p != null && p.mindState != null && p.mindState.lastAttackTargetTick > Find.TickManager.TicksGame - 2500
                && p.mindState.lastAttackedTarget.HasThing && Feeder.IsPart(p.mindState.lastAttackedTarget.Thing);
        }

        void StartCircling(int tick, bool fresh = true)
        {
            mode = Mode.Circling; modeTick = 0;
            rearTarget = 0f;
            if (fresh) orbit = ValidTarget(target) ? target.DrawPos : head;
            nextAttack = tick + Rand.RangeInclusive(300, 520);
        }

        // ------------------------------------------------------------------ the feast
        void BiteFeed()
        {
            Vector3 at = CorpseOk() ? corpse.DrawPos : Mouth();
            Play("OS_Feeder_Bite"); Play("OS_Feeder_Impact", 0.7f);
            Shake(5f);
            string what = null;
            if (CorpseOk())
            {
                what = corpse.InnerPawn != null ? corpse.InnerPawn.LabelShort : corpse.LabelShort;
                float size = corpse.InnerPawn != null ? corpse.InnerPawn.BodySize : 1f;
                Gore(at, 1.5f + Mathf.Sqrt(size) * 1.2f);
                // Every body within the bite (five tiles by five) goes with it, and where a body lay on the shore
                // the shore goes too: the tile is bitten out and the sea runs in.
                TerrainDef water = DefDatabase<TerrainDef>.GetNamedSilentFail("WaterOceanShallow") ?? TerrainDefOf.WaterShallow;
                CellRect bite = CellRect.CenteredOn(corpse.Position, 2).ClipInsideMap(map);
                var eaten = new List<Corpse>();
                foreach (IntVec3 x in bite)
                {
                    List<Thing> here = x.GetThingList(map);
                    for (int i = 0; i < here.Count; i++)
                    {
                        Corpse o = here[i] as Corpse;
                        if (o != null && o.InnerPawn != null && o.InnerPawn.RaceProps != null && o.InnerPawn.RaceProps.IsFlesh) eaten.Add(o);
                    }
                }
                if (!eaten.Contains(corpse)) eaten.Add(corpse);
                foreach (Corpse o in eaten)
                {
                    IntVec3 x = o.Position;
                    if (o != corpse) Gore(o.DrawPos, 1.2f + Mathf.Sqrt(o.InnerPawn.BodySize));
                    o.Destroy(DestroyMode.Vanish);
                    feeds++;
                    if (!Under && water != null && x.InBounds(map) && Bands.InSea(map, x) && !Powers.IsWater(x, map) && x.GetEdifice(map) == null)
                    {
                        map.terrainGrid.SetTerrain(x, water);
                        FleckMaker.ThrowDustPuff(x.ToVector3Shifted(), map, 2.2f);
                    }
                }
                if (eaten.Count > 1) what = what + " and " + (eaten.Count - 1) + " more beside it";
                meals++;
            }
            corpse = null;
            SplashAt(at, 5f, 22);
            // Anything else alive in its jaws goes too; anything of yours there is crushed.
            bool crushed = false;
            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (!p.Spawned || p.Dead || Feeder.IsPart(p) || LeviathanSea.IsPart(p) || !Bands.InSea(map, p.Position)) continue;
                if (Flat(p.DrawPos - at) > 4.5f + TargetRadius(p)) continue;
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
                    if (!crushed) { crushed = true; Messages.Message(p.LabelShortCap + " was caught at the edge of the Feeder's jaws as it fed.", new LookTargets(p), MessageTypeDefOf.ThreatSmall, true); }
                }
                else if (Edible(p)) Eat(p);
            }
            if (what != null && !crushed)
                Messages.Message("The Feeder took the body of " + what + ".", new LookTargets(HeadCell(), map), MessageTypeDefOf.NeutralEvent, false);
        }

        // Living things it will eat: anything of flesh that is not yours, in the water or close to it.
        bool Edible(Pawn p)
        {
            if (p == null || !p.Spawned || p.Dead || p.Map != map) return false;
            if (Feeder.IsPart(p) || LeviathanSea.IsPart(p) || IsPlayers(p) || Mover.IsVehicle(p) || p.Flying) return false;
            if (p.RaceProps == null || !p.RaceProps.IsFlesh) return false;
            if (Under && !p.RaceProps.Humanlike && p.BodySize < 0.6f) return false;      // the small fry are everywhere down there: not worth turning for
            return Bands.InSea(map, p.Position) && NearSea(p.Position, 2.1f);
        }

        // Every 60 ticks: what it can smell (living things and bodies near the water, within 60 tiles), which of them it
        // turns toward, and the strangers' boats it would ram aside.
        void RefreshFood()
        {
            food.Clear();
            boats.Clear();
            Thing best = null;
            float bestScore = float.MaxValue;
            Vector3 dir = HeadDir;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if ((p.DrawPos - head).sqrMagnitude > 60f * 60f) continue;
                if (Mover.IsVehicle(p) && !IsPlayers(p) && kind == Kind.Hunt && mode == Mode.Hunting && !p.Dead)
                {
                    // on the hunt a strange ship is food like any other (its crew go into the water)
                    food.Add(p);
                    Vector3 brel = p.DrawPos - head;
                    float bd = Flat(brel);
                    float bscore = bd / 2.5f;
                    if (bscore < bestScore) { bestScore = bscore; best = p; }
                    continue;
                }
                if (Mover.IsVehicle(p) && !IsPlayers(p) && !rammed.Contains(p.thingIDNumber)) { boats.Add(p); continue; }
                if (!Edible(p)) continue;
                food.Add(p);
                Vector3 rel = p.DrawPos - head;
                float d = Flat(rel);
                float facing = (rel.x * dir.x + rel.z * dir.z) / Mathf.Max(0.1f, d);
                if (facing < -0.25f && d > 12f) continue;                 // not behind it
                float score = d / (1f + 0.25f * p.BodySize);
                if (score < bestScore) { bestScore = score; best = p; }
            }
            List<Thing> corpses = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            for (int i = 0; i < corpses.Count; i++)
            {
                Corpse c = corpses[i] as Corpse;
                if (c == null || (c.DrawPos - head).sqrMagnitude > 60f * 60f || !Edible(c)) continue;
                food.Add(c);
                float score = Flat(c.DrawPos - head) / (1f + 0.25f * c.InnerPawn.BodySize) * 1.3f;
                if (score < bestScore) { bestScore = score; best = c; }
            }
            prey = best;
        }

        bool FoodInReach()
        {
            Vector3 m = Mouth();
            for (int i = 0; i < food.Count; i++)
            {
                Thing t = food[i];
                if (t == null || !t.Spawned) continue;
                if (Flat(t.DrawPos - m) < 5f + TargetRadius(t)) return true;
            }
            // A strange boat in its way is rammed aside.
            foreach (Pawn p in boats)
            {
                if (!p.Spawned || p.Map != map || rammed.Contains(p.thingIDNumber)) continue;
                if (Flat(p.DrawPos - m) < 5f + TargetRadius(p))
                {
                    rammed.Add(p.thingIDNumber);
                    Vector3 o = p.DrawPos - head;
                    p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(120f, 180f), 0.5f, -1f, headPawn));
                    if (p.Spawned) Mover.TryShove(p, Mover.StepFor(new Vector2(o.x, o.z)), 6, true);
                    Play("OS_Feeder_Impact", 0.8f); Shake(3f);
                    break;
                }
            }
            return false;
        }

        void EatInReach()
        {
            Vector3 m = Mouth();
            Play("OS_Feeder_Bite");
            Shake(4f);
            SplashAt(m, 4f, 16);
            foreach (Thing t in new List<Thing>(food))
            {
                if (t == null || !t.Spawned) continue;
                if (Flat(t.DrawPos - m) > 6f + TargetRadius(t)) continue;
                Pawn p = t as Pawn;
                if (p != null && Mover.IsVehicle(p) && !IsPlayers(p)) { EatShip(p); continue; }
                if (p != null) { if (Edible(p)) Eat(p); }
                else
                {
                    Corpse c = t as Corpse;
                    if (c != null && Edible(c))
                    {
                        Gore(c.DrawPos, 1.5f + Mathf.Sqrt(c.InnerPawn.BodySize));
                        c.Destroy(DestroyMode.Vanish);
                        feeds++;
                    }
                }
            }
            food.Clear();
        }

        void Eat(Pawn p)
        {
            Vector3 at = p.DrawPos;
            string label = p.LabelShortCap;
            bool someone = p.RaceProps.Humanlike;
            float size = p.BodySize;
            p.Kill(new DamageInfo(DamageDefOf.Bite, 9999f, 999f, -1f, headPawn), null);
            if (!p.Dead)
            {
                if (p.Spawned && p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(180, headPawn, false, true, false);
                return;
            }
            Corpse c = p.Corpse;
            if (c != null && !c.Destroyed) c.Destroy(DestroyMode.Vanish);
            Gore(at, 1.2f + Mathf.Sqrt(size));
            Messages.Message("The Feeder " + (someone ? "devoured " : "ate ") + label + ".", new LookTargets(at.ToIntVec3(), map), someone ? MessageTypeDefOf.NegativeEvent : MessageTypeDefOf.NeutralEvent, false);
        }

        // Blood in the water, and on the shore where there is shore.
        void Gore(Vector3 at, float size)
        {
            if (Under)
            {
                // under the sea it hangs in the water over the floor, with the silt
                Deep.Blood(at, map, size * 1.6f, Mathf.Clamp(Mathf.RoundToInt(size * 3f), 3, 12));
                Deep.Silt(at, map, size, 1);
                return;
            }
            if (Find.CurrentMap == map) FeederDrawer.AddBlood(map, at, size * 2.2f);
            SplashAt(at, size, 10);
            IntVec3 c = at.ToIntVec3();
            if (!c.InBounds(map)) return;
            foreach (IntVec3 x in GenRadial.RadialCellsAround(c, Mathf.Min(4f, size), true))
            {
                if (!x.InBounds(map) || Powers.IsWater(x, map) || !Rand.Chance(0.5f)) continue;
                FilthMaker.TryMakeFilth(x, map, ThingDefOf.Filth_Blood, 1, FilthSourceFlags.None, true);
            }
        }

        // ------------------------------------------------------------------ noticing you (while it hunts)
        // Anything of yours in its way: people, animals, boats, in the water or close to it, in the swath ahead.
        // A ship bitten apart: it goes down, its crew in the water. Not a fight: the hunt goes on.
        void EatShip(Pawn ship)
        {
            try
            {
                Gore(ship.DrawPos, 4f);
                SplashAt(ship.DrawPos, 6f, 24);
                Play("OS_Feeder_Impact", 1f); Shake(6f);
                feeds++;
                if (Find.CurrentMap == map) Messages.Message("The Feeder has taken " + ship.LabelShort + ".", new LookTargets(ship.Position, map), MessageTypeDefOf.NegativeEvent, false);
                ship.Kill(new DamageInfo(DamageDefOf.Bite, 99999f, 1f, -1f, headPawn));
            }
            catch (Exception e) { Log.Warning("[Open Seas] the Feeder could not take a ship: " + e.Message); }
        }

        Thing InPathPlayer()
        {
            Vector3 d = HeadDir;
            Vector3 m = Mouth();
            mine.Clear();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned) if (IsPlayers(p) && !p.Dead && !p.Flying) mine.Add(p);
            foreach (Pawn p in mine)
            {
                Vector3 rel = p.DrawPos - m;
                float ahead = rel.x * d.x + rel.z * d.z;
                float side = Mathf.Abs(rel.x * -d.z + rel.z * d.x);
                if (ahead < -4f || ahead > 16f || side > 11f + (Mover.IsVehicle(p) ? 1.5f : 0f)) continue;
                if (!Bands.InSea(map, p.Position) || !NearSea(p.Position, 2.1f)) continue;
                return p;
            }
            return null;
        }

        // ------------------------------------------------------------------ attacks
        void Attack(int tick)
        {
            if (scarredRun) { ScarredAttack(tick); return; }
            bool boat = target != null && Mover.IsVehicle(target);
            IntVec3 shore;
            bool hasShore = Under || (target != null && FindShore(target.Position, 16f, out shore));     // under the sea it has rock, or the floor itself
            var options = new List<KeyValuePair<int, float>>
            {
                new KeyValuePair<int, float>(AtkThrash, 0.32f + (Frenzied ? 0.22f : 0f)),
                new KeyValuePair<int, float>(AtkSweep, 0.16f),
                new KeyValuePair<int, float>(AtkRam, boat ? 0.4f : Under ? 0.16f : 0.1f),
                new KeyValuePair<int, float>(AtkHammer, hasShore ? 0.17f : 0f),
                new KeyValuePair<int, float>(AtkPin, 0.16f),
                new KeyValuePair<int, float>(AtkFlail, 0.13f),
                new KeyValuePair<int, float>(AtkHeave, 0.15f),
            };
            KeyValuePair<int, float> pick;
            options.TryRandomElementByWeight(o => o.Value, out pick);
            if (!DoAttack(pick.Key, tick)) DoAttack(AtkThrash, tick);
        }

        // Starts an attack; false if it cannot be done here (the seabed hammer needs a shore near its target).
        public bool DoAttack(int which, int tick)
        {
            if (kind != Kind.Fight) return false;
            rear = Mathf.Min(rear, 0.2f); sweepAngle = 0f; swing = 0f;
            Vector3 tp = ValidTarget(target) ? target.DrawPos : head + HeadDir * 20f;
            switch (which)
            {
                case AtkThrash:
                    windup = Frenzied ? 70 : 110;
                    chainLeft = Frenzied ? Rand.RangeInclusive(1, 2) : 0;
                    mode = Mode.ThrashWindup; modeTick = 0;
                    Play("OS_Feeder_Groan"); Shake(2f);
                    break;
                case AtkSweep:
                {
                    mode = Mode.SweepWindup; modeTick = 0;
                    Vector3 rp, rt;
                    Spine(FeederArt.LimbRoot[0], out rp, out rt);
                    sweepSide = Vector3.Dot(tp - rp, new Vector3(-rt.z, 0f, rt.x)) >= 0f ? 1 : -1;
                    Play("OS_Feeder_Exhale", 0.7f);
                    break;
                }
                case AtkRam:
                    mode = Mode.RamDive; modeTick = 0;
                    ramAt = tp;
                    Play("OS_Feeder_Exhale"); Splashes(12f, 14, 3.5f);
                    break;
                case AtkHammer:
                {
                    IntVec3 shore;
                    if (Under) hammerAt = DeepHammerSpot(tp);            // the nearest rock or wall, or the open floor
                    else if (!FindShore(tp.ToIntVec3(), 16f, out shore)) return false;
                    else hammerAt = shore.ToVector3Shifted();
                    mode = Mode.HammerDive; modeTick = 0;
                    Play("OS_Feeder_Exhale"); Splashes(12f, 12, 3.5f);
                    break;
                }
                case AtkPin:
                {
                    mode = Mode.PinRaise; modeTick = 0;
                    pinAt = tp;
                    Vector3 rp, rt;
                    Spine(FeederArt.LimbRoot[1], out rp, out rt);
                    pinSide = Vector3.Dot(tp - rp, new Vector3(-rt.z, 0f, rt.x)) >= 0f ? 1 : -1;
                    pinned.Clear();
                    pinLimbHp = PinLimbHpMax;
                    Play("OS_Feeder_Exhale", 0.8f);
                    break;
                }
                case AtkFlail:
                    flailPrey = FindFlailPrey();
                    held = null; heldChunk = false;
                    if (flailPrey != null) { mode = Mode.FlailSeize; modeTick = 0; Play("OS_Feeder_Groan", 0.8f); }
                    else { heldChunk = true; heldSize = 2.5f; Play("OS_Feeder_Bite", 0.8f); StartFlailSwing(); }
                    break;
                case AtkHeave:
                    mode = Mode.HeaveTear; modeTick = 0;
                    Play("OS_Feeder_Heave");
                    break;
                default:
                    return false;
            }
            float gap = Mathf.Lerp(560f, 200f, Rage);
            nextAttack = tick + Mathf.RoundToInt(gap * Rand.Range(0.8f, 1.2f));
            return true;
        }

        // ---- the thrash: the hammer swung like a hammer
        // Every tick of the charge, anything the hammer (turned by the swing) passes over is struck once per swing:
        // crushed and thrown the way the swing is going, hardest near the tips.
        void ThrashHits()
        {
            Vector3 hc, ht, hs;
            HammerFrame(out hc, out ht, out hs);
            IntVec3 c = hc.ToIntVec3();
            if (!c.InBounds(map)) return;
            Vector3 body = new Vector3(-thrashDir.z, 0f, thrashDir.x);            // the body's left, unturned
            float swingVel = Mathf.Cos(swingPhase);                                // > 0: turning toward the left
            float dirSign = swingVel >= 0f ? 1f : -1f;
            float m = Might;
            bool any = false;
            foreach (Thing th in new List<Thing>(GenRadial.RadialDistinctThingsAround(c, map, 13f, true)))
            {
                if (th == null || !th.Spawned || Feeder.IsPart(th) || hitOnce.Contains(th.thingIDNumber)) continue;
                float b;
                if (!InHammer(th.DrawPos, 1f + TargetRadius(th), out b)) continue;
                Pawn pw = th as Pawn;
                Building bld = th as Building;
                if (pw == null && bld == null && th.def.category != ThingCategory.Item) continue;
                if (pw != null && !chargeHit.Add(pw.thingIDNumber)) continue;
                hitOnce.Add(th.thingIDNumber);
                float tipK = 0.6f + 0.55f * Mathf.Clamp01(Mathf.Abs(b));                // hardest at the tips
                IntVec3 shove = Mover.StepFor(new Vector2(body.x * dirSign + thrashDir.x * 0.35f, body.z * dirSign + thrashDir.z * 0.35f));
                if (pw != null && Mover.IsVehicle(pw))
                {
                    pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(110f, 180f) * m * tipK, 0.6f, -1f, headPawn));
                    if (pw.Spawned) Mover.TryShove(pw, shove, Rand.RangeInclusive(5, 8), true);
                    any = true;
                }
                else if (pw != null)
                {
                    if (pw.Dead || LeviathanSea.IsPart(pw)) continue;
                    pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(30f, 46f) * m * tipK, 0.7f, -1f, headPawn));
                    if (pw.Spawned && !pw.Dead)
                    {
                        if (pw.stances != null && pw.stances.stunner != null) pw.stances.stunner.StunFor(200, headPawn, false, true, false);
                        Mover.TryShove(pw, shove, Mathf.RoundToInt(Mathf.Lerp(5f, 9f, Mathf.Abs(b))), true);
                        if (Under) CrushAgainst(pw, shove);
                    }
                    if (Under) { if (pw.Spawned) Deep.Splash(pw.DrawPos, map, 3f, 6f); }
                    else
                    if (pw.Spawned && pw.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(pw.DrawPos, map, 3f, 6f);
                    any = true;
                }
                else if (bld != null)
                {
                    if (bld.def.building != null && bld.def.building.isNaturalRock) continue;
                    if (!bld.def.useHitPoints) continue;
                    bld.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(260f, 460f) * m * tipK, 1f, -1f, headPawn));
                    any = true;
                }
                else Mover.TryShove(th, shove, Rand.RangeInclusive(3, 6), true);
            }
            if (any && !swingConnected)
            {
                swingConnected = true;
                Play("OS_Feeder_Swing"); Play("OS_Feeder_Impact", 0.6f);
                Shake(4.5f);
            }
        }

        // Spray thrown off the hammer's two ends.
        void HammerSpray(int perEnd, float size)
        {
            if (Find.CurrentMap != map) return;
            if (Under) { DeepSpray(perEnd, size); return; }
            for (int k = -1; k <= 1; k += 2)
            {
                Vector3 tip = HammerPoint(0.95f * k);
                for (int i = 0; i < perEnd; i++)
                {
                    Vector2 o = Rand.InsideUnitCircle * 2.2f;
                    Vector3 p = tip + new Vector3(o.x, 0f, o.y);
                    IntVec3 c = p.ToIntVec3();
                    if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(p, map, Rand.Range(size * 0.7f, size * 1.3f), Rand.Range(5f, 10f));
                }
            }
        }

        void ImpactSound()
        {
            int now = Find.TickManager.TicksGame;
            if (now - lastImpactSound < 12) return;
            lastImpactSound = now;
            Play("OS_Feeder_Impact", 0.85f);
        }

        // ---- the ram from below
        void RamImpact()
        {
            Vector3 at = ramAt;
            SplashAt(at, 8f, 36);
            float m = Might;
            IntVec3 c = at.ToIntVec3();
            if (!c.InBounds(map)) return;
            Vector3 hd = HeadDir;
            foreach (Thing th in new List<Thing>(GenRadial.RadialDistinctThingsAround(c, map, 7.5f, true)))
            {
                Pawn pw = th as Pawn;
                if (pw == null || !pw.Spawned || pw.Dead || Feeder.IsPart(pw) || LeviathanSea.IsPart(pw)) continue;
                Vector3 o = pw.DrawPos - at;
                Vector2 away = new Vector2(o.x + hd.x * 2f, o.z + hd.z * 2f);
                IntVec3 step = Mover.StepFor(away.sqrMagnitude < 0.01f ? new Vector2(hd.x, hd.z) : away);
                if (Mover.IsVehicle(pw))
                {
                    pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(170f, 250f) * m, 0.7f, -1f, headPawn));
                    if (pw.Spawned) Mover.TryShove(pw, step, Rand.RangeInclusive(6, 9), true);
                }
                else
                {
                    pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(26f, 36f) * m, 0.6f, -1f, headPawn));
                    if (pw.Spawned && !pw.Dead)
                    {
                        if (pw.stances != null && pw.stances.stunner != null) pw.stances.stunner.StunFor(180, headPawn, false, true, false);
                        Mover.TryShove(pw, step, Rand.RangeInclusive(5, 7), true);
                        if (Under) CrushAgainst(pw, step);
                    }
                }
            }
        }

        // ---- the fin sweep: anything along the swinging fin is struck and hurled the way it swings
        readonly Vector3[] limbPts = new Vector3[13];
        readonly float[] limbW = new float[13];

        void SweepHits()
        {
            LimbPose(0, sweepSide, Find.TickManager.TicksGame / 60f, limbPts, limbW, 12);
            Vector3 rp, rt;
            Spine(FeederArt.LimbRoot[0], out rp, out rt);
            float m = Might;
            for (int j = 2; j <= 12; j += 2)
            {
                Vector3 p = limbPts[j];
                IntVec3 c = p.ToIntVec3();
                if (!c.InBounds(map)) continue;
                Vector3 along = (limbPts[Mathf.Min(12, j + 1)] - limbPts[j - 1]).normalized;
                Vector3 motion = new Vector3(-along.z, 0f, along.x);
                if (Vector3.Dot(motion, rt) < 0f) motion = -motion;
                foreach (Thing th in new List<Thing>(GenRadial.RadialDistinctThingsAround(c, map, limbW[j] * 0.5f + 2.4f, true)))
                {
                    Pawn pw = th as Pawn;
                    if (pw == null || !pw.Spawned || pw.Dead || Feeder.IsPart(pw) || LeviathanSea.IsPart(pw) || hitOnce.Contains(pw.thingIDNumber)) continue;
                    hitOnce.Add(pw.thingIDNumber);
                    IntVec3 step = Mover.StepFor(new Vector2(motion.x, motion.z));
                    if (Mover.IsVehicle(pw))
                    {
                        pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(80f, 110f) * m, 0.5f, -1f, headPawn));
                        if (pw.Spawned) Mover.TryShove(pw, step, Rand.RangeInclusive(5, 7), true);
                    }
                    else
                    {
                        pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(22f, 32f) * m, 0.5f, -1f, headPawn));
                        if (pw.Spawned && !pw.Dead)
                        {
                            if (pw.stances != null && pw.stances.stunner != null) pw.stances.stunner.StunFor(160, headPawn, false, true, false);
                            Mover.TryShove(pw, step, Rand.RangeInclusive(9, 13), true);
                            if (Under) CrushAgainst(pw, step);
                        }
                    }
                    ImpactSound();
                }
            }
        }

        void SweepSplashes()
        {
            if (Find.CurrentMap != map) return;
            LimbPose(0, sweepSide, Find.TickManager.TicksGame / 60f, limbPts, limbW, 12);
            for (int j = 3; j <= 12; j += 3)
            {
                Vector3 p = limbPts[j];
                if (Under) { Deep.Silt(p, map, 2.5f, 1); Deep.Bubbles(p, map, 2f, 2); continue; }
                IntVec3 c = p.ToIntVec3();
                if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(p, map, Rand.Range(3f, 5.5f), Rand.Range(4f, 8f));
            }
        }

        // ---- the seabed hammer
        // The land cell nearest `near` (within r) that has sea water beside it: the bank it can break.
        bool FindShore(IntVec3 near, float r, out IntVec3 shore)
        {
            shore = IntVec3.Invalid;
            CellRect sea = Bands.SeaRect(map);
            foreach (IntVec3 x in GenRadial.RadialCellsAround(near, r, true))
            {
                if (!x.InBounds(map) || !sea.Contains(x) || Powers.IsWater(x, map) || !Breakable(x)) continue;
                for (int k = 0; k < 4; k++)
                {
                    IntVec3 n = x + GenAdj.CardinalDirections[k];
                    if (n.InBounds(map) && Sea.IsSeaWater(n, map)) { shore = x; return true; }
                }
            }
            return false;
        }

        // Cliffs and caves hold: natural rock and thick roof are never broken.
        bool Breakable(IntVec3 x)
        {
            Building ed = x.GetEdifice(map);
            if (ed != null && ed.def.building != null && ed.def.building.isNaturalRock) return false;
            RoofDef roof = map.roofGrid.RoofAt(x);
            return roof == null || !roof.isThickRoof;
        }

        void HammerBlow(int k)
        {
            rear = 0f;
            Play("OS_Feeder_Hammer");
            Shake(2.5f + 1.5f * k);
            SplashAt(hammerAt, 3f + k, 10 + 4 * k);
            Bubbles(hammerAt, 4f, 4);
            HammerSpray(3, 3f);
            if (k == 0 && Under)
                Messages.Message(Deep.Solid(hammerAt.ToIntVec3(), map) ? "The Feeder is driving its hammer into the rock - it is cracking, and stone will come down round the blow." : "The Feeder is hammering the sea floor - get away from it.",
                    new LookTargets(hammerAt.ToIntVec3(), map), MessageTypeDefOf.ThreatBig, false);
            else
            if (k == 0) Messages.Message("The Feeder is driving its hammer into the bank - the shore is cracking.", new LookTargets(hammerAt.ToIntVec3(), map), MessageTypeDefOf.ThreatBig, false);
        }

        public float HammerRadius { get { return 6f + 1.5f * Rage; } }

        void HammerCollapse()
        {
            if (Under) { DeepHammerFall(); return; }        // no shore to break: rock comes down, or the floor jumps
            TerrainDef water = DefDatabase<TerrainDef>.GetNamedSilentFail("WaterOceanShallow") ?? TerrainDefOf.WaterShallow;
            IntVec3 c = hammerAt.ToIntVec3();
            if (water == null || !c.InBounds(map)) return;
            CellRect sea = Bands.SeaRect(map);
            float m = Might;
            var battered = new HashSet<int>();
            int changed = 0;
            foreach (IntVec3 x in GenRadial.RadialCellsAround(c, HammerRadius, true))
            {
                if (!x.InBounds(map) || !sea.Contains(x)) continue;
                TerrainDef t = map.terrainGrid.TerrainAt(x);
                if (t == null || t.IsWater || !Breakable(x)) continue;
                foreach (Thing th in new List<Thing>(x.GetThingList(map)))
                {
                    if (th.Destroyed || Feeder.IsPart(th)) continue;
                    Pawn p = th as Pawn;
                    if (p != null)
                    {
                        if (p.Dead || LeviathanSea.IsPart(p) || !battered.Add(p.thingIDNumber)) continue;
                        Vector3 o = head - p.DrawPos;
                        IntVec3 step = Mover.StepFor(new Vector2(o.x, o.z));
                        p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(18f, 28f) * m, 0.5f, -1f, headPawn));
                        if (p.Spawned && !p.Dead && !Mover.IsVehicle(p) && p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(160, headPawn, false, true, false);
                        continue;
                    }
                    if (th is Plant) { th.Destroy(DestroyMode.KillFinalize); continue; }
                    if (th is Building && th.def.useHitPoints)
                        th.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(350f, 650f) * m, 1f, -1f, headPawn));
                }
                map.terrainGrid.SetTerrain(x, water);
                // What can no longer stand on the ground it stood on falls into the sea.
                foreach (Thing th in new List<Thing>(x.GetThingList(map)))
                {
                    Building b = th as Building;
                    if (b == null || b.Destroyed || b.def.terrainAffordanceNeeded == null || water.affordances == null) continue;
                    if (!water.affordances.Contains(b.def.terrainAffordanceNeeded)) b.Destroy(DestroyMode.KillFinalize);
                }
                if (++changed >= 130) break;
            }
            // Everyone who was on it is in the water now, and pulled toward the beast.
            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (!battered.Contains(p.thingIDNumber) || !p.Spawned || p.Dead) continue;
                Vector3 o = head - p.DrawPos;
                Mover.TryShove(p, Mover.StepFor(new Vector2(o.x, o.z)), 2, true);
            }
            Play("OS_Feeder_Collapse"); Play("OS_Feeder_Impact", 0.8f);
            Shake(9f);
            SplashAt(hammerAt, HammerRadius, 44);
            if (changed > 0)
                Messages.Message("The shore collapses into the sea.", new LookTargets(c, map), MessageTypeDefOf.ThreatBig, false);
        }

        // ---- the fin pin
        void FinDrips()
        {
            if (Find.CurrentMap != map) return;
            LimbPose(1, pinSide, Find.TickManager.TicksGame / 60f, limbPts, limbW, 12);
            for (int j = 4; j <= 12; j += 4)
            {
                if (Under) { Deep.Bubbles(limbPts[j], map, 1.5f, 2); continue; }
                IntVec3 c = limbPts[j].ToIntVec3();
                if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(limbPts[j], map, Rand.Range(1.5f, 3f), Rand.Range(2f, 4f));
            }
        }

        public const float PinRadius = 4f;

        void PinSlam()
        {
            Play("OS_Feeder_Crash"); Play("OS_Feeder_Impact", 0.8f);
            Shake(8f);
            SplashAt(pinAt, PinRadius, 28);
            float m = Might;
            pinned.Clear();
            IntVec3 c = pinAt.ToIntVec3();
            if (c.InBounds(map))
                foreach (Thing th in new List<Thing>(GenRadial.RadialDistinctThingsAround(c, map, PinRadius, true)))
                {
                    Pawn pw = th as Pawn;
                    if (pw == null || !pw.Spawned || pw.Dead || Feeder.IsPart(pw) || LeviathanSea.IsPart(pw)) continue;
                    if (Mover.IsVehicle(pw)) pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(110f, 150f) * m, 0.6f, -1f, headPawn));
                    else
                    {
                        pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(26f, 36f) * m, 0.6f, -1f, headPawn));
                        if (pw.Spawned && !pw.Dead && pw.stances != null && pw.stances.stunner != null) pw.stances.stunner.StunFor(200, headPawn, false, true, false);
                    }
                    if (pw.Spawned && !pw.Dead) pinned.Add(pw);
                }
            if (pinned.Count > 0)
            {
                Pawn first = pinned[0] as Pawn;
                Messages.Message((first != null && IsPlayers(first) ? first.LabelShortCap + (Under ? " is pinned to the sea floor under the Feeder's fin, and it is crushing them! Hurt the fin to free them." : " is pinned under the Feeder's fin, held under the water! Hurt the fin to free them.") : "The Feeder's fin crashes down."),
                    new LookTargets(first), MessageTypeDefOf.ThreatBig, false);
            }
            mode = Mode.PinHold; modeTick = 0;
        }

        static HediffDef drowning;
        static bool drowningLooked;

        // Held down: stunned where they lie, held under the water (drowning, if Ocean Overhaul's drowning exists; a
        // steady crushing otherwise or on land); boats are ground under it.
        void HoldPinned()
        {
            if (modeTick % 15 != 0) return;
            if (!drowningLooked) { drowningLooked = true; drowning = DefDatabase<HediffDef>.GetNamedSilentFail("AC_Drowning"); }
            bool under = modeTick % 30 == 0;
            for (int i = pinned.Count - 1; i >= 0; i--)
            {
                Pawn p = pinned[i] as Pawn;
                if (p == null || !p.Spawned || p.Dead || p.Map != map) { pinned.RemoveAt(i); continue; }
                if (Mover.IsVehicle(p)) { if (under) p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, 14f, 0.5f, -1f, headPawn)); continue; }
                if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(40, headPawn, false, false, false);
                if (!under) continue;
                if (drowning != null && Powers.IsWater(p.Position, map))
                    HealthUtility.AdjustSeverity(p, drowning, 0.035f * (1f - Exhaustion.WaterBreathing(p)));
                else p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(3f, 5f), 0.3f, -1f, headPawn));
            }
        }

        void ReleasePin(bool torn)
        {
            if (mode != Mode.PinHold) return;
            pinned.Clear();
            mode = Mode.PinRelease; modeTick = 0;
            Play(torn ? "OS_Feeder_Roar" : "OS_Feeder_Exhale", 0.8f);
            SplashAt(pinAt, PinRadius, 16);
            if (torn) Messages.Message("The Feeder's fin tears free and lifts away.", new LookTargets(pinAt.ToIntVec3(), map), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the carcass flail
        // Something to swing: the nearest body near the water within 35 tiles, or a downed creature that is not yours.
        Thing FindFlailPrey()
        {
            Vector3 m = Mouth();
            Thing best = null;
            float bd = 35f * 35f;
            List<Thing> corpses = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            for (int i = 0; i < corpses.Count; i++)
            {
                Corpse c = corpses[i] as Corpse;
                if (!Edible(c)) continue;
                float d = (c.DrawPos - m).sqrMagnitude;
                if (d < bd) { bd = d; best = c; }
            }
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (!p.Downed || !Edible(p)) continue;
                float d = (p.DrawPos - m).sqrMagnitude;
                if (d < bd) { bd = d; best = p; }
            }
            return best;
        }

        void Seize()
        {
            Thing t = flailPrey;
            flailPrey = null;
            Pawn p = t as Pawn;
            if (p != null)
            {
                p.Kill(new DamageInfo(DamageDefOf.Bite, 9999f, 999f, -1f, headPawn), null);
                t = p.Dead ? (Thing)p.Corpse : null;
            }
            Corpse c = t as Corpse;
            if (c != null && c.Spawned)
            {
                heldSize = c.InnerPawn != null ? c.InnerPawn.BodySize : 1f;
                Gore(c.DrawPos, 1.5f);
                c.DeSpawn(DestroyMode.Vanish);
                held = c;
            }
            else { heldChunk = true; heldSize = 2.5f; }
            Play("OS_Feeder_Bite"); Shake(3f);
            StartFlailSwing();
        }

        void StartFlailSwing()
        {
            throwAt = (ValidTarget(target) ? target.DrawPos : head + HeadDir * 20f) + new Vector3(Rand.Range(-1.5f, 1.5f), 0f, Rand.Range(-1.5f, 1.5f));
            hitOnce.Clear();
            mode = Mode.FlailSwing; modeTick = 0;
        }

        public float FlailRadius { get { return 3.5f + Mathf.Min(2.5f, heldSize * 0.25f); } }
        public const int FlightTicks = 45;

        // The carcass in its jaws clubs whatever the swinging hammer sweeps it through.
        void FlailSwingHits()
        {
            Vector3 at = Mouth();
            IntVec3 c = at.ToIntVec3();
            if (!c.InBounds(map)) return;
            Vector3 hc, ht, hs;
            HammerFrame(out hc, out ht, out hs);
            float dirSign = Mathf.Cos(modeTick / 100f * Mathf.PI * 3f) >= 0f ? 1f : -1f;
            float m = Might;
            foreach (Thing th in new List<Thing>(GenRadial.RadialDistinctThingsAround(c, map, 3f + heldSize * 0.3f, true)))
            {
                Pawn pw = th as Pawn;
                if (pw == null || !pw.Spawned || pw.Dead || Feeder.IsPart(pw) || LeviathanSea.IsPart(pw) || hitOnce.Contains(pw.thingIDNumber)) continue;
                hitOnce.Add(pw.thingIDNumber);
                IntVec3 step = Mover.StepFor(new Vector2(hs.x * dirSign, hs.z * dirSign));
                pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, (Mover.IsVehicle(pw) ? Rand.Range(60f, 90f) : Rand.Range(16f, 24f)) * m, 0.4f, -1f, headPawn));
                if (pw.Spawned && !pw.Dead)
                {
                    if (!Mover.IsVehicle(pw) && pw.stances != null && pw.stances.stunner != null) pw.stances.stunner.StunFor(120, headPawn, false, true, false);
                    Mover.TryShove(pw, step, Mover.IsVehicle(pw) ? 3 : Rand.RangeInclusive(4, 6), true);
                }
                ImpactSound();
            }
        }

        void FlailLand()
        {
            Vector3 at = throwAt;
            IntVec3 c = at.ToIntVec3();
            float m = Might * (0.7f + 0.3f * Mathf.Min(1f, heldSize / 3f));
            Play("OS_Feeder_Impact"); Play("OS_Feeder_Bite", 0.6f);
            Shake(6f);
            if (c.InBounds(map))
            {
                foreach (Thing th in new List<Thing>(GenRadial.RadialDistinctThingsAround(c, map, FlailRadius, true)))
                {
                    if (th == null || !th.Spawned || Feeder.IsPart(th) || LeviathanSea.IsPart(th)) continue;
                    Pawn pw = th as Pawn;
                    Vector3 o = th.DrawPos - at;
                    IntVec3 step = Mover.StepFor(new Vector2(o.x, o.z).sqrMagnitude < 0.01f ? new Vector2(1f, 0f) : new Vector2(o.x, o.z));
                    if (pw != null && Mover.IsVehicle(pw))
                    {
                        pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(100f, 150f) * m, 0.6f, -1f, headPawn));
                        if (pw.Spawned) Mover.TryShove(pw, step, 3, true);
                    }
                    else if (pw != null)
                    {
                        if (pw.Dead) continue;
                        pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(26f, 40f) * m, 0.6f, -1f, headPawn));
                        if (pw.Spawned && !pw.Dead)
                        {
                            if (pw.stances != null && pw.stances.stunner != null) pw.stances.stunner.StunFor(160, headPawn, false, true, false);
                            Mover.TryShove(pw, step, Rand.RangeInclusive(3, 4), true);
                        }
                    }
                    else if (th is Building && th.def.useHitPoints && (th.def.building == null || !th.def.building.isNaturalRock))
                        th.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(150f, 300f) * m, 1f, -1f, headPawn));
                    else if (th.def.category == ThingCategory.Item) Mover.TryShove(th, step, 2, true);
                }
                Gore(at, FlailRadius * 0.6f);
                SplashAt(at, FlailRadius, 24);
            }
            // The body lands where it was thrown.
            if (held != null)
            {
                Corpse body = held;
                held = null;
                Thing placed;
                if (!c.InBounds(map) || !GenPlace.TryPlaceThing(body, c.InBounds(map) ? c : HeadCell(), map, ThingPlaceMode.Near, out placed))
                    if (!body.Destroyed) body.Destroy(DestroyMode.Vanish);
            }
            heldChunk = false;
            StartCircling(Find.TickManager.TicksGame, false);
        }

        // ---- the boulder heave
        void StartHeaveSpit(int tick)
        {
            mode = Mode.HeaveSpit; modeTick = 0;
            Play("OS_Feeder_Roar", 0.8f); Play("OS_Feeder_Heave", 0.8f);
            HammerSpray(6, 4f);
            Vector3 c = ValidTarget(target) ? target.DrawPos : head + HeadDir * 22f;
            int n = 8 + Mathf.RoundToInt(6f * Rage);
            stones.Clear();
            CellRect sea = Bands.SeaRect(map);
            for (int i = 0; i < n; i++)
            {
                Vector3 at = c;
                if (i > 0)
                {
                    Vector2 o = Rand.InsideUnitCircle * 7.5f;
                    at = c + new Vector3(o.x, 0f, o.y);
                }
                IntVec3 cell = at.ToIntVec3();
                if (!cell.InBounds(map) || !sea.Contains(cell)) continue;
                if (Under && Deep.Solid(cell, map)) continue;        // not into the rock itself
                int fire = tick + 75 + i * 11;
                stones.Add(new FeederStone { at = at, from = Mouth(), fireTick = fire, launchTick = fire - 42 });
            }
        }

        static ThingDef chunkDef;
        static bool chunkLooked;

        ThingDef Chunk()
        {
            if (!chunkLooked)
            {
                chunkLooked = true;
                try
                {
                    foreach (ThingDef rock in Find.World.NaturalRockTypesIn(map.Tile))
                        if (rock != null && rock.building != null && rock.building.mineableThing != null) { chunkDef = rock.building.mineableThing; break; }
                }
                catch { }
                if (chunkDef == null) chunkDef = DefDatabase<ThingDef>.GetNamedSilentFail("ChunkGranite");
            }
            return chunkDef;
        }

        void TickStones(int tick)
        {
            for (int i = stones.Count - 1; i >= 0; i--)
            {
                FeederStone s = stones[i];
                if (!s.launched && tick >= s.launchTick) { s.launched = true; s.from = Mouth(); }
                if (tick < s.fireTick) continue;
                stones.RemoveAt(i);
                StoneHit(s.at);
            }
        }

        void StoneHit(Vector3 at)
        {
            IntVec3 c = at.ToIntVec3();
            if (!c.InBounds(map)) return;
            Play("OS_Feeder_Stone", 0.85f);
            Shake(1.8f);
            float m = Might;
            foreach (Thing th in new List<Thing>(GenRadial.RadialDistinctThingsAround(c, map, 1.9f, true)))
            {
                if (th == null || !th.Spawned || Feeder.IsPart(th) || LeviathanSea.IsPart(th)) continue;
                Pawn pw = th as Pawn;
                Vector3 o = th.DrawPos - at;
                IntVec3 step = Mover.StepFor(new Vector2(o.x, o.z).sqrMagnitude < 0.01f ? new Vector2(1f, 0f) : new Vector2(o.x, o.z));
                if (pw != null && Mover.IsVehicle(pw)) pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(50f, 80f) * m, 0.6f, -1f, headPawn));
                else if (pw != null)
                {
                    if (pw.Dead) continue;
                    pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(18f, 26f) * m, 0.5f, -1f, headPawn));
                    if (pw.Spawned && !pw.Dead)
                    {
                        if (pw.stances != null && pw.stances.stunner != null) pw.stances.stunner.StunFor(90, headPawn, false, true, false);
                        Mover.TryShove(pw, step, Rand.RangeInclusive(1, 2), true);
                    }
                }
                else if (th is Building && th.def.useHitPoints && (th.def.building == null || !th.def.building.isNaturalRock))
                    th.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(120f, 220f) * m, 1f, -1f, headPawn));
            }
            if (Under)
            {
                // On the sea floor: silt goes up where it lands, and one in two stays where it fell.
                ThingDef chunk = Rand.Bool ? ChunkDeep() : null;
                if (chunk != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(chunk), c, map, ThingPlaceMode.Near);
                Deep.Silt(at, map, 2f, 2);
                Deep.Bubbles(at, map, 1.5f, 4);
            }
            else
            if (Powers.IsWater(c, map)) SplashAt(at, 2f, 12);
            else
            {
                // It stays where it fell.
                ThingDef chunk = Chunk();
                if (chunk != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(chunk), c, map, ThingPlaceMode.Near);
                if (Find.CurrentMap == map) FleckMaker.ThrowDustPuffThick(at, map, 2.5f, new Color(0.6f, 0.58f, 0.55f));
            }
        }


        // ------------------------------------------------------------------ the end of it
        // Driven off (the first time): it sinks away, and it will remember.
        public void Escape()
        {
            if (mode == Mode.Escape || mode == Mode.Dying) return;
            FeederWorld w = FeederWorld.Get;
            if (w != null) w.escaped = true;
            quietUntil = Find.TickManager.TicksGame + 60000 * 12;       // the sea is quiet for a while
            if (Under)
            {
                // and so is the sea over this level
                FeederSea above = For(Diving.Above(map));
                if (above != null) above.quietUntil = Mathf.Max(above.quietUntil, quietUntil);
            }
            hp = Mathf.Max(hp, 1f);
            DropHeld(); pinned.Clear(); stones.Clear();
            mode = Mode.Escape; modeTick = 0;
            rearTarget = 0f; sweepAngle = 0f; swing = 0f;
            target = null;
            SetLeaveGoal();
            Play("OS_Feeder_Roar"); Play("OS_Feeder_Groan");
            Shake(6f);
            Find.LetterStack.ReceiveLetter("The Feeder retreats",
                Under ? "Something gives with a crack you feel in your chest: one whole arm of the Feeder's hammer tears away and settles on the sea floor. What is left of it turns and goes, bleeding, out into the dark, and the water is still again.\n\nIt is not dead. It will heal badly, and it knows where you are."
                      : "Something gives with a crack you feel in your chest: one whole arm of the Feeder's hammer tears away and goes down into the dark. What is left of it sinks after, bleeding, and the sea is quiet again.\n\nIt is not dead. It will heal badly, and it knows where you are.",
                LetterDefOf.PositiveEvent, new LookTargets(HeadCell(), map));
            try { FeederLoot.Give(map, HeadCell(), false); }
            catch (Exception e) { Log.Error("[Open Seas] feeder loot: " + e); }
        }

        public void Slain()
        {
            if (mode == Mode.Dying) return;
            DropHeld(); pinned.Clear(); stones.Clear();
            mode = Mode.Dying; modeTick = 0;
            hp = 0f;
            sweepAngle = 0f;
            target = null;
            FeederWorld w = FeederWorld.Get;
            if (w != null) w.slain = true;
            Play("OS_Feeder_Roar"); Play("OS_Feeder_Groan");
            Shake(8f);
            RemoveParts();
        }

        void DropRemains()
        {
            IntVec3 at = HeadCell();
            Thing first = null;
            // its carcass, where it lies: everything below stays in it until it is carved or broken open
            Vector3 headP, tailP, tanP;
            Spine(0f, out headP, out tanP); Spine(FeederArt.BrightEnd, out tailP, out tanP);
            IntVec3 lieAt; float lieHeading;
            Carcass.Lie(headP, tailP, out lieAt, out lieHeading);
            LeviathanCarcass body = Carcass.Open(map, lieAt, "Feeder", lieHeading, scarredRun);
            if (body != null) at = body.Position;
            ThingDef tooth = DefDatabase<ThingDef>.GetNamedSilentFail("OS_FeederTooth");
            if (tooth != null) first = Drop(tooth, 5, at);
            ThingDef race = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Feeder");
            ThingDef meat = race != null && race.race != null ? race.race.meatDef : null;
            if (meat != null) for (int i = 0; i < 8; i++) Drop(meat, 75, at);
            ThingDef hide = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Leather_Feeder");
            if (hide != null) for (int i = 0; i < 4; i++) Drop(hide, 75, at);
            Find.LetterStack.ReceiveLetter("The Feeder is dead",
                (Under ? "The Feeder lifts its hammer off the sea floor one last time, groans, and lies still. The silt it raised closes over it, and takes a long while to settle.\n\n" +
                        "Its teeth, each as big as a man's chest, lie where it fell, with great slabs of its flesh and its plated hide."
                      : "The Feeder heaves its hammer out of the sea one last time, groans, and sinks. The water over it stays dark for a long while.\n\n" +
                "Its teeth, each as big as a man's chest, wash up where it went down, with great slabs of its flesh and its plated hide.") + Carcass.Note,
                LetterDefOf.PositiveEvent, first != null ? new LookTargets(first) : new LookTargets(at, map));
            try { FeederLoot.Give(map, at, true); }
            catch (Exception e) { Log.Error("[Open Seas] feeder loot: " + e); }
            Carcass.Close();
        }

        Thing Drop(ThingDef def, int count, IntVec3 at)
        {
            Thing t = ThingMaker.MakeThing(def);
            t.stackCount = Mathf.Max(1, Mathf.Min(count, def.stackLimit));
            Thing placed = null;
            Carcass.Place(t, at, map, out placed);
            return placed;
        }

        // ------------------------------------------------------------------ water, voice, screen
        void Splashes(float alongLen, int count, float size)
        {
            if (Find.CurrentMap != map) return;
            if (Under) { DeepStir(alongLen, count, size); return; }       // nothing splashes under the sea: bubbles and silt
            for (int i = 0; i < count; i++)
            {
                Vector3 at;
                if (Rand.Chance(0.35f)) at = HammerPoint(Rand.Range(-0.95f, 0.95f));
                else
                {
                    float s = Rand.Range(1f, Mathf.Max(1.5f, alongLen));
                    Vector3 p, t;
                    Spine(s, out p, out t);
                    Vector3 side = new Vector3(-t.z, 0f, t.x);
                    at = p + side * (HeadSwing(s) + Rand.Range(-0.48f, 0.48f) * FeederArt.WidthAt(s));
                }
                IntVec3 c = at.ToIntVec3();
                if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(at, map, Rand.Range(size * 0.7f, size * 1.3f), Rand.Range(2f, 5f));
            }
        }

        void SplashAt(Vector3 c, float radius, int count)
        {
            if (Find.CurrentMap != map) return;
            if (Under) { DeepBurst(c, radius, count); return; }
            for (int i = 0; i < count; i++)
            {
                Vector2 o = Rand.InsideUnitCircle * radius;
                Vector3 p = c + new Vector3(o.x, 0f, o.y);
                IntVec3 cell = p.ToIntVec3();
                if (cell.InBounds(map) && cell.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(p, map, Rand.Range(2.5f, 6f), Rand.Range(4f, 10f));
            }
        }

        void Bubbles(Vector3 at, float r, int n)
        {
            if (Find.CurrentMap != map) return;
            if (Under) { Deep.Bubbles(at, map, r, n * 2); return; }
            for (int i = 0; i < n; i++)
            {
                Vector3 p = at + new Vector3(Rand.Range(-r, r), 0f, Rand.Range(-r, r));
                IntVec3 c = p.ToIntVec3();
                if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(p, map, Rand.Range(0.8f, 1.8f), Rand.Range(1f, 2f));
            }
        }

        void Calls(int tick)
        {
            if (tick < nextCall) return;
            switch (kind)
            {
                case Kind.Fight:
                    if (mode == Mode.Dying || mode == Mode.Escape) { nextCall = tick + 900; return; }
                    Play(scarredRun && Rand.Chance(0.35f) ? "OS_Feeder_RoarWeep" : Rand.Chance(0.3f) ? "OS_Feeder_Roar" : "OS_Feeder_Groan", 0.75f);
                    nextCall = tick + Rand.RangeInclusive(420, 760);
                    break;
                case Kind.Hunt:
                    Play(Rand.Chance(0.75f) ? "OS_Feeder_Groan" : "OS_Feeder_Exhale", 0.75f);
                    nextCall = tick + Rand.RangeInclusive(1000, 1900);
                    break;
                default:
                    // Felt more than heard: far down, it groans.
                    Play(Scarred && Rand.Chance(0.5f) ? "OS_Feeder_Weep" : "OS_Feeder_Groan", Mathf.Lerp(0.35f, 0.7f, Mathf.Clamp01(surface + 1f)));
                    nextCall = tick + Rand.RangeInclusive(1500, 2700);
                    break;
            }
        }

        void Play(string def, float volume = 1f)
        {
            if (Find.CurrentMap != map) return;
            if (Under)
            {
                // The sounds that are water thrown about are not made under the sea: the breach is the groan it bursts
                // out of, the fin's wet slap is the dull blow of the hammer on the seabed, the swelling water is nothing.
                if (def == "OS_Feeder_Breach") def = "OS_Feeder_Groan";
                else if (def == "OS_Feeder_Crash") def = "OS_Feeder_Hammer";
                else if (def == "OS_Feeder_Bulge") return;
            }
            SoundDef sd = DefDatabase<SoundDef>.GetNamedSilentFail(def);
            if (sd == null) return;
            if (volume >= 0.999f) sd.PlayOneShotOnCamera(map);
            else
            {
                SoundInfo info = SoundInfo.OnCamera(MaintenanceType.None);
                info.volumeFactor = volume;
                sd.PlayOneShot(info);
            }
            if (def == "OS_Feeder_Roar" || def == "OS_Feeder_RoarWeep" || def == "OS_Feeder_Impact" || def == "OS_Feeder_Breach" || def == "OS_Feeder_Collapse" || def == "OS_Feeder_Crash")
                FeederMusic.Duck(0.5f * volume);
            else if (def == "OS_Feeder_Groan" || def == "OS_Feeder_Bite" || def == "OS_Feeder_Swing" || def == "OS_Feeder_Hammer") FeederMusic.Duck(0.3f * volume);
        }

        void Shake(float mag)
        {
            if (Find.CurrentMap == map && Find.CameraDriver != null && Find.CameraDriver.shaker != null) Find.CameraDriver.shaker.DoShake(mag);
        }

        public override void MapComponentUpdate()
        {
            if (!active || Find.CurrentMap != map) return;
            try { FeederDrawer.Draw(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the Feeder: " + e, 81223103); }
        }

        public override void MapRemoved() { byMap.Remove(map.uniqueID); }
    }

    public static class FeederDebug
    {
        [DebugAction("Open Seas", "Feeder: feeding pop-in", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void FeedPopIn()
        {
            FeederSea s = FeederSea.For(Find.CurrentMap);
            if (s == null) return;
            if (s.active) { Messages.Message("The Feeder is already here.", MessageTypeDefOf.RejectInput, false); return; }
            Map map = Find.CurrentMap;
            IntVec3 cam = Find.CameraDriver.MapPosition;
            Corpse best = null;
            float bd = float.MaxValue;
            foreach (Thing t in map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse))
            {
                Corpse c = t as Corpse;
                if (!s.Edible(c)) continue;
                float d = (c.Position - cam).LengthHorizontalSquared;
                if (d < bd) { bd = d; best = c; }
            }
            if (best != null) s.BeginFeed(best);
            else
            {
                Messages.Message("No body lies in or near the sea here: the Feeder only passes by.", MessageTypeDefOf.NeutralEvent, false);
                s.BeginPatrol(cam);
            }
        }

        [DebugAction("Open Seas", "Feeder: summon the hunt", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Hunt()
        {
            FeederSea s = FeederSea.For(Find.CurrentMap);
            if (s == null) return;
            if (s.active) { Messages.Message("The Feeder is already here.", MessageTypeDefOf.RejectInput, false); return; }
            s.BeginHunt(Find.CameraDriver.MapPosition);
        }

        [DebugAction("Open Seas", "Feeder: provoke (start the fight)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Provoke()
        {
            FeederSea s = FeederSea.For(Find.CurrentMap);
            if (s == null) return;
            if (!s.active) s.BeginHunt(Find.CameraDriver.MapPosition);
            s.Provoke(null);
        }

        [DebugAction("Open Seas", "Feeder: thrash charge now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Thrash() { Force(FeederSea.AtkThrash); }

        [DebugAction("Open Seas", "Feeder: fin sweep now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Sweep() { Force(FeederSea.AtkSweep); }

        [DebugAction("Open Seas", "Feeder: ram from below now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Ram() { Force(FeederSea.AtkRam); }

        [DebugAction("Open Seas", "Feeder: seabed hammer now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Hammer() { Force(FeederSea.AtkHammer); }

        [DebugAction("Open Seas", "Feeder: fin pin now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Pin() { Force(FeederSea.AtkPin); }

        [DebugAction("Open Seas", "Feeder: carcass flail now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Flail() { Force(FeederSea.AtkFlail); }

        [DebugAction("Open Seas", "Feeder: boulder heave now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Heave() { Force(FeederSea.AtkHeave); }

        static void Force(int which)
        {
            FeederSea s = FeederSea.For(Find.CurrentMap);
            if (s == null) return;
            if (!s.active || s.kind != FeederSea.Kind.Fight) { Messages.Message("The Feeder is not fighting (use \"Feeder: provoke\" first).", MessageTypeDefOf.RejectInput, false); return; }
            if (s.mode == FeederSea.Mode.Dying || s.mode == FeederSea.Mode.Escape) return;
            if (!s.DoAttack(which, Find.TickManager.TicksGame))
                Messages.Message("The Feeder cannot do that here (the seabed hammer needs a shore within 16 tiles of its target).", MessageTypeDefOf.RejectInput, false);
        }
    }
}
