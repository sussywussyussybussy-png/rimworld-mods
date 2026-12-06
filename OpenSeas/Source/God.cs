// God. The last thing in the sea.
//
// A goblin shark's face under a nautilus's hood, in a pinstriped suit, with the shell rising over his back. He does
// not come into the map: he leans over its top border, exactly as wide as the map is, and lays an arm down each side
// border to half way. Blowing the nautilus shell the King of Herrings brings calls him (GodItems.cs, Envoy.cs), and he arrives in a
// cutscene (GodCinema.cs). Then:
//   * Docile. He warns that he may destroy the whole map, and gives you time to speak (through AI Minds, if it is
//     loaded: his head is a pawn with a Claude mind that is told he can do anything and grants what he is asked).
//     Hit him, taunt, threaten or challenge him, or let the time run out, and the fight starts.
//   * Phase 1 (to 55%): his arms. A fist comes down on a marked circle; a fist drives across a marked lane; he blows
//     a gale down the map from his snout. And his watch: he brings it up in front of him and winds it, and time goes
//     slow for everything but him, or runs away at three times its speed. Hurting the watch hand enough while he
//     winds it breaks his concentration and leaves both hands lying on the ground.
//   * Phase 2 (to 10%): faster; drumming with both fists, a clap across the whole map, a breath drawn in that drags
//     everyone to his teeth; the watch now also stops time (he keeps moving) and turns it back (his wounds close and
//     everyone is put back where they stood).
//   * Phase 3 (the last 10%): he tears the suit off and comes down into the map. On a sea map he swims: long, fast
//     charges one after another. On land he is a turtle of a thing with the same face, and he rolls and spins.
// His health is his own pool (like the Feeder's); the pawns are only where he can be hit: his snout and both hands.
// A hand that has just struck lies there a while and is hurt more. Everything that moves or fades here is drawn by
// GodDraw.cs from the fields below.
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
    // ------------------------------------------------------------------ AI Minds, by name (neither mod needs the other)
    public static class GodLink
    {
        static bool looked;
        static System.Reflection.MethodInfo give;

        public static bool GiveMind(Pawn head, bool called)
        {
            if (!looked)
            {
                looked = true;
                Type t = AccessTools.TypeByName("AIMinds.GodBridge");
                if (t != null) give = AccessTools.Method(t, "GiveMind", new[] { typeof(Pawn), typeof(bool) });
            }
            if (give == null || head == null) return false;
            try { give.Invoke(null, new object[] { head, called }); return true; }
            catch (Exception e) { Log.Warning("[Open Seas] God could not be given a mind: " + (e.InnerException ?? e).Message); return false; }
        }

        static GodSea Present()
        {
            if (Current.ProgramState != ProgramState.Playing || Find.Maps == null) return null;
            foreach (Map m in Find.Maps) { GodSea g = GodSea.For(m); if (g != null && g.active) return g; }
            return null;
        }

        // His mind calls these (AI Minds' "take_offense" and "depart" deeds), on the main thread.
        public static string Offend(string why)
        {
            GodSea g = Present();
            if (g == null) return "God is not here.";
            if (g.stage != GodSea.Stage.Docile) return "It has already begun.";
            g.StartFight("taunt");
            return "God has taken offense. The fight has begun: he will now try to destroy everything on the map.";
        }

        public static string Depart()
        {
            GodSea g = Present();
            if (g == null) return "God is not here.";
            if (g.stage != GodSea.Stage.Docile) return "He cannot leave now.";
            g.Leave("I have other maps to look at.");
            return "God withdraws over the edge of the world.";
        }
    }

    // ------------------------------------------------------------------ where he can be hit
    public class GodPart : Pawn
    {
        public override void PreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
        {
            absorbed = true;
            GodSea s = GodSea.For(MapHeld);
            if (s != null) s.TakeHit(dinfo, this);
        }

        public override void Kill(DamageInfo? dinfo, Hediff exactCulprit = null) { }

        public override string GetInspectString()
        {
            GodSea s = GodSea.For(MapHeld);
            if (s == null || !s.active) return "";
            if (s.stage == GodSea.Stage.Docile)
                return s.called ? "God, called. He is listening. Ask."
                    : "God. He is giving you time to speak (" + Mathf.CeilToInt(Mathf.Max(0, s.patience) / 2500f) + " h left). Hit him, insult him or challenge him, and it begins.";
            string where = s.PartName(this);
            return where + "Health: " + Mathf.CeilToInt(s.HealthFrac * 100f) + "%";
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            GodSea s = GodSea.For(MapHeld);
            if (s == null || !s.active || s.stage != GodSea.Stage.Docile) yield break;
            yield return new Command_Action
            {
                defaultLabel = "Challenge God",
                defaultDesc = "Tell him to his face that you will fight him. He will oblige at once.",
                icon = TexCommand.Attack,
                action = delegate { s.StartFight("challenge"); }
            };
            if (s.called)
                yield return new Command_Action
                {
                    defaultLabel = "Send God away",
                    defaultDesc = "Thank him and let him go.",
                    icon = TexCommand.ClearPrioritizedWork,
                    action = delegate { s.Leave("Then I am done here. Do call again."); }
                };
        }
    }

    // ------------------------------------------------------------------ what the world remembers, and the per-frame hooks
    public class GodWorld : GameComponent
    {
        public bool hornGiven, met, slain, lootGiven;
        public Pawn stopper;        // who has stopped time with his watch

        public GodWorld(Game game) { }

        public static GodWorld Get { get { return Current.Game == null ? null : Current.Game.GetComponent<GodWorld>(); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref hornGiven, "hornGiven");
            Scribe_Values.Look(ref met, "met");
            Scribe_Values.Look(ref slain, "slain");
            Scribe_Values.Look(ref lootGiven, "lootGiven");
            Scribe_References.Look(ref stopper, "stopper");
            if (Scribe.mode == LoadSaveMode.PostLoadInit) GodTime.Reset(stopper);
        }

        public override void StartedNewGame() { GodTime.Reset(null); }

        public override void GameComponentTick()
        {
            try { GodTime.Tick(this); GodItems.WashUpHorn(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] God's time: " + e, 0x60D0001); }
        }

        public override void GameComponentUpdate()
        {
            try
            {
                GodCinema.Update();
                // time running away: the game's speed is held at three times, and cannot be paused
                if (!GodCinema.Busy && GodTime.Hasted && Find.TickManager.CurTimeSpeed != TimeSpeed.Superfast) Find.TickManager.CurTimeSpeed = TimeSpeed.Superfast;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] God's cutscene: " + e, 0x60D0002); }
        }

        public override void GameComponentOnGUI()
        {
            try { GodCinema.OnGUI(); GodItems.OnGUI(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] God's screen: " + e, 0x60D0003); }
        }
    }

    // ------------------------------------------------------------------ time
    // Slowing and stopping are real: while they hold, other things' ticks are skipped (Thing.DoTick). His own parts are
    // never skipped, nor is whoever wears his watch. Running fast is the game's own speed, held at three times.
    public static class GodTime
    {
        public static int freezeUntil, slowUntil, hasteUntil;
        public static bool stopped;             // the watch, in a colonist's hands
        public static Pawn stopper;
        static bool any;
        static readonly HashSet<int> immune = new HashSet<int>();

        public static void Patch(Harmony h, List<string> notes)
        {
            System.Reflection.MethodInfo m = AccessTools.Method(typeof(Thing), "DoTick");
            if (m == null) { notes.Add("God's watch: NO Thing.DoTick (time cannot be slowed or stopped)"); return; }
            h.Patch(m, new HarmonyMethod(typeof(GodTime), "DoTick_Pre"));
            notes.Add("God's watch: on");
        }

        public static void Reset(Pawn st)
        {
            freezeUntil = slowUntil = hasteUntil = 0;
            stopper = st; stopped = st != null;
            Refresh();
        }

        public static void Refresh()
        {
            int now = Find.TickManager == null ? 0 : Find.TickManager.TicksGame;
            any = stopped || now < freezeUntil || now < slowUntil;
        }

        public static bool Frozen { get { return Find.TickManager != null && Find.TickManager.TicksGame < freezeUntil; } }
        public static bool Slowed { get { return Find.TickManager != null && Find.TickManager.TicksGame < slowUntil; } }
        public static bool Hasted { get { return Find.TickManager != null && Find.TickManager.TicksGame < hasteUntil; } }

        public static void Stop(Pawn by, bool on)
        {
            stopped = on && by != null; stopper = stopped ? by : null;
            GodWorld w = GodWorld.Get;
            if (w != null) w.stopper = stopper;
            GodAudio.Play(on ? "Stop" : "Tick", 0.9f);
            Refresh();
        }

        public static void Tick(GodWorld w)
        {
            int now = Find.TickManager.TicksGame;
            if (stopped)
            {
                Pawn p = stopper;
                if (p == null || p.Dead || p.Downed || !p.Spawned || !GodItems.WearsWatch(p)) Stop(null, false);
            }
            if (now % 30 == 0)
            {
                immune.Clear();
                if (stopped || now < freezeUntil || now < slowUntil)
                    foreach (Map m in Find.Maps)
                        foreach (Pawn p in m.mapPawns.AllPawnsSpawned)
                            if (GodItems.WearsWatch(p)) immune.Add(p.thingIDNumber);
            }
            Refresh();
        }

        static bool DoTick_Pre(Thing __instance)
        {
            if (!any) return true;
            if (__instance is GodPart) return true;
            int now = Find.TickManager.TicksGame;
            if (stopped) return __instance == stopper;
            if (immune.Count > 0 && immune.Contains(__instance.thingIDNumber)) return true;
            if (now < freezeUntil) return false;
            if (now < slowUntil)
            {
                uint x = (uint)(now * 73856093) ^ (uint)(__instance.thingIDNumber * 19349663);
                x ^= x >> 13; x *= 0x5bd1e995; x ^= x >> 15;
                return x % 3 == 0;                                  // a third of its ticks
            }
            any = false;
            return true;
        }
    }

    // A shock running out over the ground.
    public class GodRing { public Vector3 at; public int tick; public float r; }

    public class GodSea : MapComponent
    {
        public enum Stage { None, Arrive, Docile, Fight, Interlude, Beast, Dying, Leaving }
        public enum Act { Idle, Slam, Punch, Clap, Blow, Inhale, Watch, Stagger, Dash, Spin, Bite, Sweep, Drum, Flick, Grab, Pendulum, Wail, Leap, Dive, Roll, Whirl }
        public enum Trick { Slow, Haste, Freeze, Rewind, Age }

        public const float MaxHp = 240000f, RestLean = -14f, HiddenLean = -100f;
        const float Phase2At = 0.55f, Phase3At = 0.10f;

        // ---- saved
        public bool active, called, aquatic;
        public Stage stage;
        public int stageTick, phase = 1, patience;
        public float hp = MaxHp, maxHp = MaxHp;
        public float lean = HiddenLean, armExt, shed, fade = 1f;
        public Vector3 pos, bdir = new Vector3(0f, 0f, -1f);
        Pawn headPawn, handPawnL, handPawnR;

        // ---- not saved (an attack in progress is dropped on loading)
        public Act act;
        public Trick trick;
        public int actTick, actArm, actStep, nextAct;
        public Vector3 actAt, actDir;
        public float actLen, interrupt, leanTo = RestLean, watchUp, spin, tuck, air, under, swing;
        public Vector3 actFrom;
        readonly List<Pawn> held = new List<Pawn>();
        public int face, faceFlash, faceFlashUntil;
        public readonly Vector3[] hand = new Vector3[2];
        readonly Vector3[] handFrom = new Vector3[2], handTo = new Vector3[2];
        readonly int[] handT0 = new int[2], handT1 = new int[2];
        public readonly float[] lift = new float[2];
        readonly float[] liftFrom = new float[2], liftTo = new float[2];
        public readonly bool[] fist = new bool[2];
        public readonly int[] exposedUntil = new int[2];
        public readonly List<GodRing> rings = new List<GodRing>();
        public string line;
        public float lineUntil;
        public float flashUntil;            // a white flash over the screen (real time)
        int sW = 110, sH = 50, sR = 180, drumLeft, actsSince, dashes, warned;
        bool handsSet;
        readonly HashSet<int> once = new HashSet<int>();

        class Snap { public int tick; public float hp; public List<Pawn> pawns = new List<Pawn>(); public List<IntVec3> cells = new List<IntVec3>(); }
        readonly List<Snap> history = new List<Snap>();

        // ---- the arena
        CellRect rect;
        float cx, top, k = 1f;
        bool geo;

        public GodSea(Map map) : base(map) { }

        static readonly Dictionary<int, GodSea> cache = new Dictionary<int, GodSea>();
        public static GodSea For(Map map)
        {
            if (map == null) return null;
            GodSea g;
            if (cache.TryGetValue(map.uniqueID, out g) && g.map == map) return g;
            g = map.GetComponent<GodSea>();
            if (g != null) cache[map.uniqueID] = g;
            return g;
        }

        void Geo()
        {
            if (geo) return;
            geo = true;
            rect = Bands.SeaRect(map);
            if (rect.Width <= 0) rect = CellRect.WholeMap(map);
            cx = rect.minX + rect.Width * 0.5f;
            top = rect.maxZ + 1f;
            k = rect.Width / GodPaint.Nominal;
        }

        public float K { get { Geo(); return k; } }
        public CellRect Arena { get { Geo(); return rect; } }
        // nominal cells (x from the middle, y down from the top border) to the world
        public Vector3 D(float dx, float dy) { Geo(); return new Vector3(cx + dx * k, 0f, top - dy * k); }
        public float HealthFrac { get { return maxHp <= 0f ? 0f : Mathf.Clamp01(hp / maxHp); } }
        public bool Fighting { get { return active && (stage == Stage.Fight || stage == Stage.Beast || stage == Stage.Interlude); } }
        static int Now { get { return Find.TickManager.TicksGame; } }
        public static int Side(int arm) { return arm == 0 ? -1 : 1; }
        public Vector3 Shoulder(int arm) { return D(Side(arm) * 97f, lean + 11f); }
        public Vector3 Rest(int arm) { Geo(); return new Vector3(cx + Side(arm) * 94f * k, 0f, top - rect.Height * 0.5f); }
        public Vector3 Snout { get { return D(0f, lean + 46f); } }
        public float BeastR { get { return 17f * K; } }
        public Vector3 BeastHead { get { return pos + bdir * (BeastR + 9f * K); } }

        public string PartName(Pawn p)
        {
            if (stage == Stage.Beast) return p == headPawn ? "His face. " : "His shell. ";
            if (p == headPawn) return "His snout. ";
            int a = p == handPawnL ? 0 : 1;
            return (a == 1 ? "The hand with the watch" : "His hand") + (Now < exposedUntil[a] ? ", lying open: it is hurt more. " : ". ");
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref active, "active");
            Scribe_Values.Look(ref called, "called");
            Scribe_Values.Look(ref aquatic, "aquatic");
            Scribe_Values.Look(ref stage, "stage");
            Scribe_Values.Look(ref stageTick, "stageTick");
            Scribe_Values.Look(ref phase, "phase", 1);
            Scribe_Values.Look(ref patience, "patience");
            Scribe_Values.Look(ref hp, "hp", MaxHp);
            Scribe_Values.Look(ref maxHp, "maxHp", MaxHp);
            Scribe_Values.Look(ref lean, "lean", HiddenLean);
            Scribe_Values.Look(ref armExt, "armExt");
            Scribe_Values.Look(ref shed, "shed");
            Scribe_Values.Look(ref pos, "pos");
            Scribe_Values.Look(ref bdir, "bdir", new Vector3(0f, 0f, -1f));
            Scribe_References.Look(ref headPawn, "headPawn");
            Scribe_References.Look(ref handPawnL, "handPawnL");
            Scribe_References.Look(ref handPawnR, "handPawnR");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                fade = 1f; act = Act.Idle; handsSet = false; leanTo = RestLean;
                if (active) { GodDraw.Prepare(); SetBaseFace(); }
            }
        }

        // ================================================================== coming and going
        public void Summon(Pawn by, bool asCalled)
        {
            if (active) return;
            geo = false; Geo();
            active = true; called = asCalled;
            stage = Stage.Arrive; stageTick = 0; phase = 1;
            maxHp = MaxHp; hp = maxHp;
            lean = HiddenLean; leanTo = RestLean; armExt = 0f; shed = 0f; fade = 1f; watchUp = 0f;
            face = 0; act = Act.Idle; handsSet = false; warned = 0;
            aquatic = Sea.IsSeaMap(map);
            history.Clear(); rings.Clear();
            GodDraw.Prepare();
            GodAudio.Prepare();
            GodWorld w = GodWorld.Get;
            if (w != null) w.met = true;
            GodCinema.Start(this, asCalled ? GodCinema.Kind.Call : GodCinema.Kind.Arrive, by);
        }

        public void EndArrive()
        {
            lean = RestLean; leanTo = RestLean; armExt = 1f;
            handsSet = false;           // the hands were placed while the arms were still folded at the shoulders: lay them down now
            stage = Stage.Docile; stageTick = 0;
            patience = 15000;
            SetBaseFace();
            MakeParts();
            GodLink.GiveMind(headPawn, called);
        }

        public void Leave(string words)
        {
            if (!active || stage != Stage.Docile) return;
            stage = Stage.Leaving; stageTick = 0;
            Say(words, 5f);
            RemoveParts();
        }

        void Clear()
        {
            RemoveParts();
            active = false; stage = Stage.None; act = Act.Idle;
            lean = HiddenLean; armExt = 0f; shed = 0f;
            GodTime.freezeUntil = GodTime.slowUntil = GodTime.hasteUntil = 0; GodTime.Refresh();
            history.Clear(); rings.Clear(); line = null;
        }

        public void StartFight(string why)
        {
            if (!active || stage != Stage.Docile) return;
            stage = Stage.Fight; stageTick = 0; phase = 1; act = Act.Idle;
            maxHp = MaxHp; hp = maxHp; shed = 0f;
            nextAct = Now + 200; actsSince = 0;
            SetBaseFace();
            if (why == "hit") Say("You struck me. Good. I was getting bored of deciding.", 5f);
            else if (why == "time") Say("Time is up. I have decided. All of it goes.", 5f);
            else if (why == "challenge") Say("A challenge. How formal. I accept, of course.", 5f);
            else Say("I see. Then let us not waste any more of my time.", 5f);
            GodAudio.Play("Voice2", 1f);
            if (map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(1.5f);
            Find.LetterStack.ReceiveLetter("God", "He has stopped listening.\n\nHis hands are where he can be hurt, most of all just after they strike, and the tip of his snout. "
                + "When he lifts his watch and winds it, time itself is about to turn against you: hurt the hand that wears it badly enough and he loses his grip on the hour.",
                LetterDefOf.ThreatBig, new LookTargets(headPawn));
        }

        // ================================================================== the tick
        public override void MapComponentTick()
        {
            if (!active) return;
            try { Tick(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] God: " + e, 0x60D0010); }
        }

        void Tick()
        {
            Geo();
            int now = Now;
            stageTick++;
            if (!handsSet) { handsSet = true; for (int i = 0; i < 2; i++) { hand[i] = Vector3.Lerp(Shoulder(i), Rest(i), armExt); handFrom[i] = handTo[i] = hand[i]; handT0[i] = handT1[i] = now; lift[i] = liftFrom[i] = liftTo[i] = 0f; } }
            lean = Mathf.MoveTowards(lean, stage == Stage.Leaving ? HiddenLean : leanTo, stage == Stage.Leaving ? 0.16f : 0.3f);
            for (int i = rings.Count - 1; i >= 0; i--) if (now - rings[i].tick > 90) rings.RemoveAt(i);

            switch (stage)
            {
                case Stage.Arrive: if (!GodCinema.Running(this)) EndArrive(); break;
                case Stage.Docile: TickDocile(); break;
                case Stage.Fight: TickFight(); break;
                case Stage.Interlude: if (!GodCinema.Running(this)) EndInterlude(hp <= maxHp * Phase3At + 1f ? 2 : 1); break;
                case Stage.Beast: TickBeast(); break;
                case Stage.Dying: if (!GodCinema.Running(this)) EndDeath(); break;
                case Stage.Leaving:
                    armExt = Mathf.MoveTowards(armExt, 0f, 1f / 360f);
                    for (int i = 0; i < 2; i++) { hand[i] = Vector3.Lerp(Shoulder(i), Rest(i), armExt); handTo[i] = handFrom[i] = hand[i]; }
                    if (lean <= HiddenLean + 0.5f) Clear();
                    return;
            }
            if (!active) return;
            watchUp = Mathf.MoveTowards(watchUp, act == Act.Watch ? 1f : 0f, 1f / 40f);
            if (stage != Stage.Beast) for (int i = 0; i < 2; i++) StepHand(i, now);
            if (stage == Stage.Docile || stage == Stage.Fight || stage == Stage.Beast) { PlaceParts(); if (Now % 6 == 0) Hitbox(); }
            if (Fighting && now % 60 == 0) Record(now);
        }

        void TickDocile()
        {
            armExt = 1f;
            if (called)
            {
                if (stageTick > 60000) Leave("I have other maps to look at. Call when you want something.");
                return;
            }
            patience--;
            if (warned == 0 && patience <= 9000) { warned = 1; Say("Take your time. I have all of it.", 5f); }
            if (warned == 1 && patience <= 4500) { warned = 2; FlashFace(1, 400); Say("I am running out of time for you. And I own the time.", 6f); GodAudio.Play("Tick", 1f); }
            if (warned == 2 && patience <= 1200) { warned = 3; Say("Last words, then. Make them good.", 5f); GodAudio.Play("Tock", 1f); }
            if (patience <= 0) StartFight("time");
        }

        // ================================================================== being hurt
        public void TakeHit(DamageInfo dinfo, Pawn part)
        {
            if (!active || dinfo.Def == null || !dinfo.Def.harmsHealth) return;
            if (stage != Stage.Docile && stage != Stage.Fight && stage != Stage.Beast) return;
            Thing by = dinfo.Instigator;
            if (by is GodPart) return;
            if (by == null && !dinfo.Def.isExplosive) return;
            if (stage == Stage.Docile) { StartFight("hit"); return; }
            if (stage == Stage.Beast && under > 0.7f) return;          // under the water: out of reach
            int now = Now;
            float mul = 1f;
            if (stage == Stage.Beast) mul = part == headPawn ? 0.5f : 0.3f;
            else
            {
                if (part == handPawnL || part == handPawnR)
                {
                    int a = part == handPawnL ? 0 : 1;
                    mul = now < exposedUntil[a] ? 1.6f : 0.6f;
                    if (act == Act.Watch && a == 1) { interrupt += dinfo.Amount; mul = 1.2f; }
                }
                if (act == Act.Stagger) mul *= 1.5f;
            }
            hp -= dinfo.Amount * mul;
            if (now >= faceFlashUntil && Rand.Chance(0.2f)) FlashFace(phase >= 2 ? 3 : 1, 25);
            if (stage == Stage.Beast) { if (hp <= 0f) Die(); }
            else if (hp < maxHp * Phase3At) hp = maxHp * Phase3At;      // the rest is taken out of him in the third phase
        }

        // ================================================================== faces and words
        void SetBaseFace() { face = stage == Stage.Beast ? 4 : stage == Stage.Fight ? (phase >= 2 ? 3 : 1) : 0; }
        public void FlashFace(int f, int ticks) { faceFlash = f; faceFlashUntil = Now + ticks; }
        public int FaceNow { get { return Now < faceFlashUntil ? faceFlash : face; } }

        public void Say(string text, float seconds)
        {
            line = text; lineUntil = Time.realtimeSinceStartup + seconds;
        }

        static readonly string[] SlamWords = { "Hold still.", "There you are.", "Do stop running. It is undignified.", "Mine.", "That was a nice building." };
        static readonly string[] PunchWords = { "Out of my way.", "Excuse me.", "Coming through." };
        static readonly string[] BlowWords = { "A little air.", "You look warm.", "Off you go." };
        static readonly string[] HurtWords = { "I felt that. Do you know how long it has been since I felt anything?", "Careful with the cuffs.", "You are ruining a very old suit." };
        static readonly string[] BeastWords = { "MINE! ALL OF IT! EVERY TILE!", "I MADE THE HOURS! I MADE THEM!", "LOOK AT ME! LOOK AT WHAT YOU DID!", "NO NO NO NO NO" };

        void Quip(string[] pool, float chance)
        {
            if (Time.realtimeSinceStartup < lineUntil + 4f || !Rand.Chance(chance)) return;
            Say(pool[Rand.Range(0, pool.Length)], 3.5f);
            GodAudio.Play("Voice" + Rand.RangeInclusive(1, 3), 0.8f);
        }

        // ================================================================== hands
        void MoveHand(int a, Vector3 to, int ticks, float liftTarget)
        {
            int now = Now;
            handFrom[a] = hand[a]; handTo[a] = to; handT0[a] = now; handT1[a] = now + Mathf.Max(1, ticks);
            liftFrom[a] = lift[a]; liftTo[a] = liftTarget;
        }

        void StepHand(int a, int now)
        {
            float t = handT1[a] <= handT0[a] ? 1f : Mathf.Clamp01((now - handT0[a]) / (float)(handT1[a] - handT0[a]));
            float s = t * t * (3f - 2f * t);
            hand[a] = Vector3.Lerp(handFrom[a], handTo[a], s);
            lift[a] = Mathf.Lerp(liftFrom[a], liftTo[a], s);
        }

        Vector3 ClampIn(Vector3 v, float margin)
        {
            v.x = Mathf.Clamp(v.x, rect.minX + margin, rect.maxX + 1 - margin);
            v.z = Mathf.Clamp(v.z, rect.minZ + margin, rect.maxZ + 1 - margin);
            v.y = 0f;
            return v;
        }

        // ================================================================== who he goes for
        readonly List<Thing> cand = new List<Thing>();

        Thing PickTarget(int sidePref)
        {
            cand.Clear();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (p == null || p.Dead || p is GodPart || p.Faction != Faction.OfPlayer || !rect.Contains(p.Position)) continue;
                if (sidePref != 0 && Mathf.Sign(p.DrawPos.x - cx) != sidePref && Mathf.Abs(p.DrawPos.x - cx) > rect.Width * 0.12f) continue;
                cand.Add(p);
            }
            if (cand.Count == 0 && sidePref != 0) return PickTarget(0);
            if (cand.Count == 0 || Rand.Chance(0.12f))
            {
                List<Building> bs = map.listerBuildings.allBuildingsColonist;
                if (bs.Count > 0)
                {
                    for (int tries = 0; tries < 8; tries++)
                    {
                        Building b = bs[Rand.Range(0, bs.Count)];
                        if (b != null && b.Spawned && rect.Contains(b.Position)) return b;
                    }
                }
            }
            return cand.Count == 0 ? null : cand[Rand.Range(0, cand.Count)];
        }

        Vector3 PosOf(Thing t)
        {
            Vector3 v = t == null ? D(Rand.Range(-60f, 60f), Rand.Range(50f, 90f)) : t.DrawPos;
            v.y = 0f;
            return v;
        }

        // ================================================================== blows
        readonly List<Thing> hits = new List<Thing>();
        readonly HashSet<int> seen = new HashSet<int>();

        // Everything within r of c: pawns hurt and thrown, buildings broken. `only` (if given) lets each thing be hit once per attack.
        void Smash(Vector3 c, float r, float pawnDmg, float buildDmg, Vector3 throwDir, int throwDist, HashSet<int> only)
        {
            hits.Clear(); seen.Clear();
            IntVec3 cc = new IntVec3(Mathf.FloorToInt(c.x), 0, Mathf.FloorToInt(c.z));
            int n = GenRadial.NumCellsInRadius(Mathf.Min(r, 55f));
            for (int i = 0; i < n; i++)
            {
                IntVec3 cell = cc + GenRadial.RadialPattern[i];
                if (!cell.InBounds(map)) continue;
                List<Thing> l = cell.GetThingList(map);
                for (int j = 0; j < l.Count; j++)
                {
                    Thing t = l[j];
                    if (t == null || t is GodPart || !seen.Add(t.thingIDNumber)) continue;
                    if (!(t is Pawn) && t.def.category != ThingCategory.Building && t.def.category != ThingCategory.Plant) continue;
                    if (only != null && !only.Add(t.thingIDNumber)) continue;
                    hits.Add(t);
                }
            }
            for (int i = 0; i < hits.Count; i++)
            {
                Thing t = hits[i];
                if (t == null || t.Destroyed) continue;
                try
                {
                    Pawn p = t as Pawn;
                    if (p != null)
                    {
                        if (p.Dead) continue;
                        bool veh = Mover.IsVehicle(p);
                        p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, pawnDmg * (veh ? 3f : 1f) * Rand.Range(0.8f, 1.2f), 0.7f, -1f, headPawn));
                        if (!veh && !p.Dead && p.Spawned && throwDist > 0)
                        {
                            Vector3 d = throwDir;
                            if (d.sqrMagnitude < 0.01f) { d = p.DrawPos - c; d.y = 0f; if (d.sqrMagnitude < 0.01f) d = new Vector3(Rand.Range(-1f, 1f), 0f, -1f); }
                            Throw(p, d.normalized, throwDist, 90);
                        }
                    }
                    else if (t.def.useHitPoints) t.TakeDamage(new DamageInfo(DamageDefOf.Bomb, buildDmg * Rand.Range(0.8f, 1.2f), 1f, -1f, headPawn));
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] God's blow on " + t + ": " + e.Message, 0x60D0011); }
            }
        }

        // Thrown along d as far as the ground allows.
        // Thrown along d as far as the ground allows. Measured on the sea: someone on a ship's deck who is thrown past
        // the hull goes over the side into the water; someone thrown onto a deck lands on it.
        void Throw(Pawn p, Vector3 d, int dist, int stun)
        {
            if (p == null || !p.Spawned || p.Dead) return;
            IntVec3 at = SeaCell(p), best = at;
            for (int i = 1; i <= dist; i++)
            {
                IntVec3 c = new IntVec3(Mathf.FloorToInt(at.x + 0.5f + d.x * i), 0, Mathf.FloorToInt(at.z + 0.5f + d.z * i));
                if (!c.InBounds(map) || !rect.Contains(c)) break;
                Map deck; IntVec3 dc;
                if (!c.Walkable(map) && !Decks.DeckAt(map, c, out deck, out dc)) break;
                best = c;
            }
            if (best != at) PutAt(p, best);
            if (CareyGear.Glides(p)) stun /= 4;                          // Mother Carey's mantle: thrown, they glide
            if (stun > 0 && p.Spawned && p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(stun, headPawn, false, true, false);
        }

        // Where someone is, as a cell of the sea (a deck's cells are not the sea's).
        IntVec3 SeaCell(Pawn p)
        {
            if (p.Map == map) return p.Position;
            try { return Decks.SeaPos(p).ToIntVec3(); } catch (Exception) { return p.Position; }
        }

        // Puts someone at a cell of the sea: on the deck that lies over it if there is one, otherwise in the sea itself,
        // which for someone who was on a deck means falling overboard.
        void PutAt(Pawn p, IntVec3 sea)
        {
            if (p == null || !p.Spawned || p.Dead || !sea.InBounds(map)) return;
            Map from = p.Map;
            try
            {
                Map deck; IntVec3 dc;
                if (Decks.DeckAt(map, sea, out deck, out dc))
                {
                    if (deck == from) { if (dc != p.Position) { p.Position = dc; p.Notify_Teleported(true, true); } }
                    else Decks.StepOnto(p, deck, dc);
                    return;
                }
                IntVec3 to = sea;
                if (!to.Walkable(map) && !CellFinder.TryFindRandomCellNear(sea, map, 4, c => c.Walkable(map) && rect.Contains(c), out to)) return;
                if (from == map) { if (to != p.Position) { p.Position = to; p.Notify_Teleported(true, true); } return; }
                // overboard
                Decks.StepOnto(p, map, to);
                if (to.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(to.ToVector3Shifted(), map, 2.4f, 5f);
                if (!p.Dead) p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(3f, 7f), 0f, -1f, headPawn));
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] God throwing " + p.LabelShort + ": " + e.Message, 0x60D0014); }
        }

        void Impact(Vector3 c, float r, float dmg, float bdmg)
        {
            Smash(c, r, dmg, bdmg, Vector3.zero, 5, null);
            rings.Add(new GodRing { at = c, tick = Now, r = r * 1.6f });
            GodAudio.Play("Slam", 1f);
            if (map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(4f);
            for (int i = 0; i < 14; i++)
            {
                Vector3 v = c + new Vector3(Rand.Range(-r, r), 0f, Rand.Range(-r, r));
                IntVec3 cell = v.ToIntVec3();
                if (!cell.InBounds(map)) continue;
                if (Powers.IsWater(cell, map)) FleckMaker.WaterSplash(v, map, Rand.Range(2.5f, 5f), Rand.Range(3f, 6f));
                else FleckMaker.ThrowDustPuff(v, map, Rand.Range(2f, 4f));
            }
        }

        // ================================================================== phases one and two
        void TickFight()
        {
            if (phase < 3 && hp <= maxHp * Phase3At + 0.5f) { BeginInterlude(2); return; }
            if (phase == 1 && hp <= maxHp * Phase2At) { BeginInterlude(1); return; }

            if (act == Act.Idle) { if (Now >= nextAct) Choose(); return; }
            actTick++;
            switch (act)
            {
                case Act.Slam: DoSlam(); break;
                case Act.Punch: DoPunch(); break;
                case Act.Clap: DoClap(); break;
                case Act.Blow: DoBlow(false); break;
                case Act.Inhale: DoBlow(true); break;
                case Act.Watch: DoWatch(); break;
                case Act.Stagger: DoStagger(); break;
                case Act.Sweep: DoSweep(); break;
                case Act.Drum: DoDrum(); break;
                case Act.Flick: DoFlick(); break;
                case Act.Grab: DoGrab(); break;
                case Act.Pendulum: DoPendulum(); break;
                default: EndAct(); break;
            }
        }

        void Begin(Act a, int arm) { act = a; actTick = 0; actArm = arm; actStep = 0; once.Clear(); }

        void EndAct()
        {
            act = Act.Idle; actTick = 0;
            fist[0] = fist[1] = false;
            leanTo = RestLean;
            nextAct = Now + (phase == 1 ? Rand.Range(130, 220) : Rand.Range(55, 110));
            SetBaseFace();
        }

        void Choose()
        {
            Thing t = PickTarget(0);
            if (t == null) { nextAct = Now + 120; return; }
            actsSince++;
            if (actsSince >= (phase == 1 ? 4 : 3) && Rand.Chance(0.8f)) { actsSince = 0; BeginWatch(); return; }
            float r = Rand.Value;
            int arm = PosOf(t).x < cx ? 0 : 1;
            if (phase == 1)
            {
                if (r < 0.24f) BeginSlam(arm, 0, false);
                else if (r < 0.40f) Begin(Act.Punch, arm);
                else if (r < 0.55f) Begin(Act.Sweep, arm);
                else if (r < 0.70f) Begin(Act.Drum, arm);
                else if (r < 0.85f) Begin(Act.Flick, arm);
                else Begin(Act.Blow, 0);
            }
            else
            {
                if (r < 0.10f) BeginSlam(arm, 0, false);
                else if (r < 0.22f) BeginSlam(arm, 3, true);
                else if (r < 0.30f) Begin(Act.Punch, arm);
                else if (r < 0.38f) Begin(Act.Sweep, arm);
                else if (r < 0.46f) Begin(Act.Drum, arm);
                else if (r < 0.52f) Begin(Act.Flick, arm);
                else if (r < 0.63f) Begin(Act.Grab, arm);
                else if (r < 0.73f) Begin(Act.Pendulum, 1);
                else if (r < 0.82f) Begin(Act.Clap, 0);
                else if (r < 0.91f) Begin(Act.Blow, 0);
                else Begin(Act.Inhale, 0);
            }
        }

        // ---- a fist from above. `more` further blows follow at once, on alternating hands.
        void BeginSlam(int arm, int more, bool quick)
        {
            Begin(Act.Slam, arm);
            drumLeft = more;
            if (quick) { sW = 50; sH = 18; sR = 110; }
            else if (phase == 1) { sW = 110; sH = 50; sR = 190; }
            else { sW = 80; sH = 34; sR = 140; }
        }

        void AimSlam(int a, int ticks)
        {
            Thing t = PickTarget(drumLeft > 0 || actStep > 0 ? 0 : Side(a));
            actAt = ClampIn(PosOf(t), 4f);
            MoveHand(a, actAt, ticks, 1f);
        }

        public float SlamR { get { return 10f * K; } }
        public int SlamLandTick { get { return sW + sH + 8; } }

        void DoSlam()
        {
            int a = actArm, T = actTick;
            if (T == 1) { fist[a] = true; AimSlam(a, sW); Quip(SlamWords, 0.3f); }
            if (T == sW / 2) AimSlam(a, sW - sW / 2);
            if (T == sW + sH) MoveHand(a, actAt, 8, 0f);
            if (T == sW + sH + 8)
            {
                Impact(actAt, SlamR, GodTime.Frozen ? 24f : 38f, 280f);
                exposedUntil[a] = Now + sR;
                if (drumLeft > 0)
                {
                    drumLeft--; actStep++;
                    MoveHand(a, Vector3.Lerp(actAt, Rest(a), 0.5f), 70, 0.4f);
                    fist[a] = false;
                    actArm = 1 - a; actTick = 0; once.Clear();
                    return;
                }
            }
            if (T == sW + sH + 8 + sR) { MoveHand(a, Rest(a), 80, 0f); MoveHand(1 - a, Rest(1 - a), 80, 0f); fist[a] = false; }
            if (T >= sW + sH + 8 + sR + 80) EndAct();
        }

        // ---- a fist across the map
        public float LaneR { get { return 9f * K; } }

        void DoPunch()
        {
            int a = actArm, side = Side(a), T = actTick;
            Vector3 dir = new Vector3(-side, 0f, 0f);
            if (T == 1)
            {
                Thing t = PickTarget(0);
                float z = ClampIn(PosOf(t), 6f).z;
                actAt = new Vector3(side < 0 ? rect.minX + 5f * k : rect.maxX + 1 - 5f * k, 0f, z);
                actDir = dir; actLen = rect.Width * 0.72f;
                fist[a] = true;
                MoveHand(a, actAt, 70, 0.2f);
                Quip(PunchWords, 0.3f);
            }
            if (T == 110) MoveHand(a, actAt + dir * actLen, 24, 0.05f);
            if (T > 110 && T <= 134) Smash(hand[a], LaneR, 32f, 240f, dir, 9, once);
            if (T == 134) { exposedUntil[a] = Now + 150; GodAudio.Play("Slam", 0.7f); if (map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(2.5f); }
            if (T == 134 + 150) { MoveHand(a, Rest(a), 90, 0f); fist[a] = false; }
            if (T >= 134 + 150 + 90) EndAct();
        }

        // ---- both hands, from both sides, meeting in the middle
        void DoClap()
        {
            int T = actTick;
            if (T == 1)
            {
                Thing t = PickTarget(0);
                float z = ClampIn(PosOf(t), 6f).z;
                actAt = new Vector3(cx, 0f, z);
                actLen = rect.Width * 0.5f - 5f * k;
                for (int a = 0; a < 2; a++) MoveHand(a, new Vector3(Side(a) < 0 ? rect.minX + 5f * k : rect.maxX + 1 - 5f * k, 0f, z), 80, 0.2f);
                FlashFace(3, 160);
            }
            if (T == 120) for (int a = 0; a < 2; a++) MoveHand(a, actAt + new Vector3(Side(a) * 9f * k, 0f, 0f), 22, 0.05f);
            if (T > 120 && T <= 142) for (int a = 0; a < 2; a++) Smash(hand[a], LaneR, 26f, 220f, new Vector3(-Side(a), 0f, 0f), 6, once);
            if (T == 142) { once.Clear(); Impact(actAt, 13f * k, 46f, 320f); exposedUntil[0] = exposedUntil[1] = Now + 170; }
            if (T == 142 + 170) for (int a = 0; a < 2; a++) MoveHand(a, Rest(a), 90, 0f);
            if (T >= 142 + 170 + 90) EndAct();
        }

        // ---- breath: a gale down the map from his snout, or everything dragged up it to his teeth
        public float ConeHalf(float along) { return 4f * K + along * 0.36f; }

        void DoBlow(bool inhale)
        {
            int T = actTick;
            if (T == 1)
            {
                Thing t = PickTarget(0);
                Vector3 d = PosOf(t) - D(0f, RestLean + 55f); d.y = 0f;
                if (d.sqrMagnitude < 1f) d = new Vector3(0f, 0f, -1f);
                d.Normalize();
                if (d.z > -0.45f) { d.z = -0.45f; d.Normalize(); }
                actDir = d; actLen = 115f * k;
                leanTo = RestLean + 9f;
                FlashFace(3, 300);
                Quip(BlowWords, 0.35f);
            }
            actAt = Snout;
            if (T == 100) { GodAudio.Play(inhale ? "Inhale" : "Gale", 1f); if (map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(1.2f); }
            if (T > 100 && T < 280 && T % 6 == 0) Wind(actAt, actDir, actLen, inhale, T % 30 == 0, 14f * k);
            if (T >= 300) EndAct();
        }

        readonly List<Pawn> blown = new List<Pawn>();

        void Wind(Vector3 from, Vector3 d, float len, bool inhale, bool hurt, float biteAt)
        {
            blown.Clear();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (p == null || p.Dead || p is GodPart || Mover.IsVehicle(p)) continue;
                Vector3 rel = p.DrawPos - from; rel.y = 0f;
                float along = rel.x * d.x + rel.z * d.z;
                if (along < 1f || along > len) continue;
                float perp = Mathf.Abs(rel.x * d.z - rel.z * d.x);
                if (perp > ConeHalf(along)) continue;
                blown.Add(p);
            }
            foreach (Pawn p in blown)
            {
                Vector3 rel = p.DrawPos - from; rel.y = 0f;
                float along = rel.x * d.x + rel.z * d.z;
                if (inhale && along < biteAt)
                {
                    p.TakeDamage(new DamageInfo(DamageDefOf.Bite, Rand.Range(36f, 52f), 0.6f, -1f, headPawn));
                    if (!p.Dead && p.Spawned) Throw(p, d, 12, 120);
                    continue;
                }
                Throw(p, inhale ? -d : d, along < len * 0.5f ? 2 : 1, inhale ? 0 : 20);
                if (hurt && !inhale && !p.Dead) p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(3f, 6f), 0f, -1f, headPawn));
            }
        }

        // ---- an open palm dragged right across the map: everything in its way is swept along to the far side
        void DoSweep()
        {
            int a = actArm, side = Side(a), T = actTick;
            Vector3 dir = new Vector3(-side, 0f, 0f);
            if (T == 1)
            {
                float z = ClampIn(PosOf(PickTarget(0)), 6f).z;
                actAt = new Vector3(side < 0 ? rect.minX + 5f * k : rect.maxX + 1 - 5f * k, 0f, z);
                actDir = dir; actLen = rect.Width * 0.85f;
                fist[a] = false;
                MoveHand(a, actAt, 80, 0.15f);
                Say(Rand.Element("Let me tidy up.", "Clutter. Everywhere, clutter.", "Off the desk, please."), 3f);
            }
            if (T == 120) { MoveHand(a, actAt + dir * actLen, 75, 0f); GodAudio.Play("Gale", 0.5f); }
            if (T > 120 && T <= 195)
            {
                Smash(hand[a], LaneR * 1.25f, 12f, 160f, dir, 0, once);
                // whoever is in front of the palm is pushed along with it
                foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
                {
                    if (p.Dead || p is GodPart || Mover.IsVehicle(p)) continue;
                    Vector3 rel = p.DrawPos - hand[a];
                    float ahead = rel.x * dir.x;
                    if (ahead < -2f * k || ahead > 12f * k || Mathf.Abs(rel.z) > LaneR * 1.25f) continue;
                    if (T % 4 == 0) Throw(p, dir, 2, 30);
                }
                if (T % 10 == 0 && map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(0.8f);
            }
            if (T == 195) exposedUntil[a] = Now + 150;
            if (T == 345) MoveHand(a, Rest(a), 90, 0f);
            if (T >= 435) EndAct();
        }

        // ---- he drums his fingers: five small blows walking in a line toward someone
        public float DrumR { get { return 4.5f * K; } }
        public Vector3 DrumPoint(int i) { return actAt + actDir * (6f * K * i); }

        void DoDrum()
        {
            int a = actArm, T = actTick;
            if (T == 1)
            {
                Vector3 target = ClampIn(PosOf(PickTarget(0)), 4f);
                Vector3 d = target - hand[a]; d.y = 0f;
                actDir = d.sqrMagnitude < 1f ? new Vector3(0f, 0f, -1f) : d.normalized;
                actAt = ClampIn(target - actDir * 24f * k, 3f);
                fist[a] = false;
                MoveHand(a, actAt, 60, 0.45f);
                FlashFace(1, 220);
                GodAudio.Play("Tick", 0.8f);
            }
            for (int i = 0; i < 5; i++)
            {
                int beat = 75 + i * 22;
                if (T == beat) MoveHand(a, ClampIn(DrumPoint(i), 2f), 9, 0f);
                if (T == beat + 9)
                {
                    Vector3 c = ClampIn(DrumPoint(i), 2f);
                    Smash(c, DrumR, 20f, 150f, actDir, 3, null);
                    rings.Add(new GodRing { at = c, tick = Now, r = DrumR * 1.8f });
                    GodAudio.Play("Slam", 0.45f);
                    if (map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(1.2f);
                    actStep = i + 1;
                    if (i < 4) MoveHand(a, ClampIn(DrumPoint(i + 1), 2f), 12, 0.25f);
                }
            }
            if (T == 75 + 4 * 22 + 9) exposedUntil[a] = Now + 140;
            if (T == 75 + 4 * 22 + 150) MoveHand(a, Rest(a), 80, 0f);
            if (T >= 75 + 4 * 22 + 240) EndAct();
        }

        // ---- one finger, flicked: fast, small, and whoever it catches goes a very long way
        public float FlickR { get { return 4f * K; } }

        void DoFlick()
        {
            int a = actArm, side = Side(a), T = actTick;
            if (T == 1)
            {
                actAt = ClampIn(PosOf(PickTarget(0)), 3f);
                fist[a] = true;
                MoveHand(a, actAt + new Vector3(side * 7f * k, 0f, 3f * k), 40, 0.3f);
                Say(Rand.Element("Shoo.", "Pardon me.", "Out."), 2f);
            }
            if (T == 55) MoveHand(a, actAt, 5, 0f);
            if (T == 60)
            {
                Smash(actAt, FlickR, 26f, 220f, new Vector3(-side, 0f, -0.4f).normalized, 24, null);
                rings.Add(new GodRing { at = actAt, tick = Now, r = FlickR * 2f });
                GodAudio.Play("Slam", 0.6f);
                exposedUntil[a] = Now + 90;
            }
            if (T == 150) { fist[a] = false; MoveHand(a, Rest(a), 70, 0f); }
            if (T >= 220) EndAct();
        }

        // ---- a hand comes down, closes on whoever is under it, carries them off and dashes them down somewhere else
        public float GrabR { get { return 7f * K; } }

        void DoGrab()
        {
            int a = actArm, T = actTick;
            if (T == 1)
            {
                actAt = ClampIn(PosOf(PickTarget(0)), 4f);
                fist[a] = false; held.Clear();
                MoveHand(a, actAt, 90, 1f);
                Say(Rand.Element("Come here.", "I would like a closer look.", "Mine for a moment."), 3f);
            }
            if (T == 108) MoveHand(a, actAt, 8, 0f);
            if (T == 116)
            {
                foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
                    if (!p.Dead && !(p is GodPart) && !Mover.IsVehicle(p) && (p.DrawPos - actAt).magnitude <= GrabR) held.Add(p);
                Smash(actAt, GrabR, 10f, 200f, Vector3.zero, 0, null);
                foreach (Pawn p in held) if (p.Spawned && p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(300, headPawn, false, true, false);
                fist[a] = true;
                GodAudio.Play("Slam", 0.6f);
                // somewhere far from where they were
                Vector3 far = new Vector3(actAt.x < cx ? Rand.Range(cx, rect.maxX - 6f * k) : Rand.Range(rect.minX + 6f * k, cx), 0f, Rand.Range(rect.minZ + 8f, top - 70f * k));
                actFrom = ClampIn(far, 6f);
                MoveHand(a, actFrom, 100, 1f);
            }
            if (T > 116 && T < 226 && T % 8 == 0)
            {
                IntVec3 hc = hand[a].ToIntVec3(), to;
                foreach (Pawn p in held)
                    if (p.Spawned && !p.Dead && CellFinder.TryFindRandomCellNear(hc, map, 4, c => c.Walkable(map) && rect.Contains(c), out to) && to != SeaCell(p))
                        PutAt(p, to);
            }
            if (T == 226) MoveHand(a, actFrom, 6, 0f);
            if (T == 232)
            {
                fist[a] = false;
                foreach (Pawn p in held)
                    if (p.Spawned && !p.Dead) p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(22f, 36f), 0.4f, -1f, headPawn));
                held.Clear();
                Impact(actFrom, GrabR, 18f, 240f);
                exposedUntil[a] = Now + 170;
            }
            if (T == 232 + 170) MoveHand(a, Rest(a), 90, 0f);
            if (T >= 232 + 260) EndAct();
        }

        // ---- he takes off the watch and swings it on its strap: a gold pendulum sweeping the map
        public Vector3 PendulumPivot { get { return D(0f, RestLean + 26f); } }
        public float PendulumLength { get { return 92f * K; } }
        public Vector3 PendulumBob { get { float th = swing * Mathf.Deg2Rad; return PendulumPivot + new Vector3(Mathf.Sin(th), 0f, -Mathf.Cos(th)) * PendulumLength; } }
        public float PendulumR { get { return 10f * K; } }
        public const int SwingTicks = 95, Swings = 4;

        void DoPendulum()
        {
            int T = actTick, start = 90, end = start + SwingTicks * Swings;
            if (T == 1)
            {
                MoveHand(1, PendulumPivot + new Vector3(6f * k, 0f, 0f), 60, 0.6f);
                MoveHand(0, Rest(0), 30, 0f);
                swing = -64f;
                GodAudio.Play("Wind", 1f);
                Say(Rand.Element("Watch closely. You are getting very... flat.", "Tick. Tock.", "Follow the watch."), 3.5f);
                FlashFace(2, end);
            }
            if (T < start) { swing = -64f; return; }
            if (T < end)
            {
                float u = (T - start) / (float)SwingTicks;
                swing = -64f * Mathf.Cos(u * Mathf.PI);
                if ((T - start) % SwingTicks == SwingTicks / 2) { once.Clear(); GodAudio.Play(((T - start) / SwingTicks) % 2 == 0 ? "Tick" : "Tock", 1f); }
                Vector3 side = new Vector3(Mathf.Sin(u * Mathf.PI) >= 0f ? 1f : -1f, 0f, 0f);
                Smash(PendulumBob, PendulumR, 30f, 260f, side, 10, once);
                if (T % 6 == 0 && map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(0.6f);
                return;
            }
            if (T == end) { swing = 0f; MoveHand(1, Rest(1), 80, 0f); exposedUntil[1] = Now + 120; }
            if (T >= end + 90) { swing = 0f; EndAct(); }
        }

        // The Age trick: everyone's hours run on at once (hungry, tired, bored) and the living grow a year older.
        void Age()
        {
            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (p.Dead || p is GodPart || Mover.IsVehicle(p) || p.needs == null) continue;
                if (p.needs.food != null) p.needs.food.CurLevelPercentage -= 0.45f;
                if (p.needs.rest != null) p.needs.rest.CurLevelPercentage -= 0.45f;
                if (p.needs.joy != null) p.needs.joy.CurLevelPercentage -= 0.3f;
                if (p.Faction == Faction.OfPlayer && p.ageTracker != null) p.ageTracker.AgeBiologicalTicks += 3600000L;
            }
            Messages.Message("God has wound everyone's hours on: every colonist on the map is a year older, hungry and exhausted.", MessageTypeDefOf.NegativeEvent, false);
        }

        // ---- the watch
        public float InterruptNeed { get { return maxHp * 0.004f; } }
        public int WindTicks { get { return phase == 1 ? 300 : 230; } }

        void BeginWatch()
        {
            Begin(Act.Watch, 1);
            float r = Rand.Value;
            if (phase == 1) trick = r < 0.5f ? Trick.Slow : Trick.Haste;
            else trick = r < 0.16f ? Trick.Slow : r < 0.32f ? Trick.Haste : r < 0.56f ? Trick.Freeze : r < 0.78f ? Trick.Rewind : Trick.Age;
            if (trick == Trick.Rewind && (history.Count < 8 || hp > maxHp * 0.97f)) trick = Trick.Freeze;
            interrupt = 0f;
        }

        void DoWatch()
        {
            int T = actTick, W = WindTicks;
            if (T == 1)
            {
                MoveHand(1, D(17f, RestLean + 76f), 60, 0.55f);
                MoveHand(0, D(-2f, RestLean + 78f), 60, 0.6f);
                GodAudio.Play("Wind", 1f);
                Say(trick == Trick.Slow ? "You are all in such a hurry. Let me fix that."
                    : trick == Trick.Haste ? "This is taking too long. Let us skip ahead."
                    : trick == Trick.Freeze ? "Everybody stay exactly where you are."
                    : trick == Trick.Age ? "Let me add a few years. You will hardly notice."
                    : "No. I did not like how that went. Again, from earlier.", 4.5f);
                FlashFace(2, W);
            }
            if (T > 30 && T < W && T % 30 == 0) GodAudio.Play(T % 60 == 0 ? "Tick" : "Tock", 0.9f);
            if (T > 60 && T < W && interrupt >= InterruptNeed) { BeginStagger(); return; }
            if (T == W) Fire();
            if (act != Act.Watch) return;
            if (T == W + 50) { MoveHand(0, Rest(0), 70, 0f); MoveHand(1, Rest(1), 70, 0f); }
            if (T >= W + 120) EndAct();
        }

        void Fire()
        {
            int now = Now;
            flashUntil = Time.realtimeSinceStartup + 0.5f;
            switch (trick)
            {
                case Trick.Slow:
                    GodTime.slowUntil = now + 900; GodAudio.Play("Stop", 0.8f);
                    break;
                case Trick.Haste:
                    GodTime.hasteUntil = now + 1800; GodAudio.Play("Rewind", 0.8f);
                    BeginSlam(Rand.Range(0, 2), 3, true);
                    break;
                case Trick.Freeze:
                    GodTime.freezeUntil = now + 300; GodAudio.Play("Stop", 1f);
                    BeginSlam(Rand.Range(0, 2), 1, true);
                    break;
                case Trick.Age:
                    Age(); GodAudio.Play("Rewind", 1f);
                    BeginSlam(Rand.Range(0, 2), 2, true);
                    break;
                case Trick.Rewind:
                    Rewind(); GodAudio.Play("Rewind", 1f);
                    break;
            }
            GodTime.Refresh();
        }

        void Record(int now)
        {
            var s = new Snap { tick = now, hp = hp };
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
                if (p != null && !(p is GodPart) && p.Faction == Faction.OfPlayer && !Mover.IsVehicle(p)) { s.pawns.Add(p); s.cells.Add(SeaCell(p)); }
            history.Add(s);
            if (history.Count > 16) history.RemoveAt(0);
        }

        void Rewind()
        {
            if (history.Count == 0) return;
            Snap s = history[Mathf.Max(0, history.Count - 11)];
            float back = Mathf.Min(s.hp - hp, maxHp * 0.06f);
            if (back > 0f) hp += back;
            for (int i = 0; i < s.pawns.Count; i++)
            {
                Pawn p = s.pawns[i];
                if (p == null || p.Dead || !p.Spawned || SeaCell(p) == s.cells[i]) continue;
                PutAt(p, s.cells[i]);          // (back on the deck if a deck is there now, otherwise in the sea)
            }
            history.Clear();
        }

        void BeginStagger()
        {
            Begin(Act.Stagger, 0);
            Say("My WATCH. Take your hands off the hour!", 4f);
            GodAudio.Play("Tock", 1f);
            MoveHand(0, D(-34f, RestLean + 80f), 30, 0f);
            MoveHand(1, D(34f, RestLean + 80f), 30, 0f);
            exposedUntil[0] = exposedUntil[1] = Now + 280;
            leanTo = RestLean - 6f;
            FlashFace(4, 280);
            if (map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(2f);
        }

        void DoStagger()
        {
            if (actTick == 280) { MoveHand(0, Rest(0), 80, 0f); MoveHand(1, Rest(1), 80, 0f); Quip(HurtWords, 1f); }
            if (actTick >= 360) EndAct();
        }

        // ================================================================== between the phases
        void BeginInterlude(int which)
        {
            act = Act.Idle; fist[0] = fist[1] = false; watchUp = 0f; swing = 0f; held.Clear();
            GodTime.freezeUntil = GodTime.slowUntil = GodTime.hasteUntil = 0; GodTime.Refresh();
            int now = Now;
            for (int i = 0; i < 2; i++) { hand[i] = handFrom[i] = handTo[i] = Rest(i); handT0[i] = handT1[i] = now; lift[i] = liftFrom[i] = liftTo[i] = 0f; }
            stage = Stage.Interlude; stageTick = 0;
            leanTo = RestLean;
            GodCinema.Start(this, which == 1 ? GodCinema.Kind.Second : GodCinema.Kind.Third, null);
        }

        public void EndInterlude(int which)
        {
            if (stage != Stage.Interlude) return;
            stageTick = 0; act = Act.Idle; actsSince = 0;
            if (which == 1)
            {
                phase = 2; stage = Stage.Fight; shed = 0f; lean = RestLean; leanTo = RestLean;
                nextAct = Now + 120;
            }
            else
            {
                phase = 3; stage = Stage.Beast; shed = 1f; lean = HiddenLean; leanTo = HiddenLean; armExt = 0f;
                pos = D(0f, 48f); bdir = new Vector3(0f, 0f, -1f); spin = 0f; tuck = 0f; dashes = 0;
                nextAct = Now + 150;
                Impact(pos, BeastR * 1.3f, 30f, 400f);
            }
            SetBaseFace();
        }

        // ================================================================== phase three: down in the map
        void TickBeast()
        {
            if (hp <= 0f) { Die(); return; }
            int now = Now;
            float R = BeastR;
            if (act == Act.Idle)
            {
                tuck = Mathf.MoveTowards(tuck, 0f, 0.03f);
                air = 0f; under = Mathf.MoveTowards(under, 0f, 0.05f);
                Thing t = PickTarget(0);
                if (t != null)
                {
                    Vector3 to = PosOf(t) - pos; to.y = 0f;
                    float dist = to.magnitude;
                    if (dist > 0.5f)
                    {
                        Turn(to / dist, aquatic ? 1.6f : 0.9f);
                        if (dist > R + 6f * k) pos = ClampIn(pos + bdir * (aquatic ? 0.2f : 0.11f) * k, R * 0.6f);
                    }
                    if (now % 20 == 0) Smash(pos, R * 0.85f, 9f, 90f, Vector3.zero, 2, null);
                    if (now >= nextAct)
                    {
                        float r = Rand.Value;
                        if (dist < R + 12f * k && r < 0.25f) Begin(Act.Bite, 0);
                        else if (aquatic)
                        {
                            // in the sea: charges, dives that burst up under you, a whirlpool round you, his scream, his breath
                            if (r < 0.38f) { Begin(Act.Dash, 0); dashes = Rand.RangeInclusive(1, 2); }
                            else if (r < 0.58f) Begin(Act.Dive, 0);
                            else if (r < 0.74f) Begin(Act.Whirl, 0);
                            else if (r < 0.84f) Begin(Act.Wail, 0);
                            else if (r < 0.93f) Begin(Act.Spin, 0);
                            else Begin(Act.Blow, 0);
                        }
                        else
                        {
                            // on land: charges, a roll that caroms off the edges of the world, a leap, a spin, his scream, his breath
                            if (r < 0.26f) { Begin(Act.Dash, 0); dashes = 0; }
                            else if (r < 0.46f) Begin(Act.Roll, 0);
                            else if (r < 0.64f) Begin(Act.Leap, 0);
                            else if (r < 0.78f) Begin(Act.Spin, 0);
                            else if (r < 0.89f) Begin(Act.Wail, 0);
                            else Begin(Act.Blow, 0);
                        }
                    }
                }
                return;
            }
            actTick++;
            int T = actTick;
            switch (act)
            {
                case Act.Dash:
                {
                    int aim = aquatic ? 55 : 80;
                    float speed = (aquatic ? 1.5f : 0.95f) * k;
                    if (T == 1)
                    {
                        Thing t = PickTarget(0);
                        Vector3 to = PosOf(t) - pos; to.y = 0f;
                        if (to.sqrMagnitude < 4f) to = bdir;
                        actDir = to.normalized; actAt = pos;
                        actLen = Mathf.Min(to.magnitude + 45f * k, rect.Width * 0.95f);
                        once.Clear();
                        Quip(BeastWords, 0.5f);
                    }
                    if (T < aim) { Turn(actDir, 4f); if (!aquatic) tuck = Mathf.MoveTowards(tuck, 1f, 0.03f); break; }
                    if (T == aim) GodAudio.Play(aquatic ? "Gale" : "Slam", 0.8f);
                    bdir = actDir;
                    Vector3 next = pos + actDir * speed;
                    Vector3 cl = ClampIn(next, R * 0.5f);
                    bool wall = (cl - next).sqrMagnitude > 0.01f;
                    pos = cl;
                    if (!aquatic) spin += speed / R * Mathf.Rad2Deg;
                    Smash(pos + actDir * R * 0.4f, R, 34f, 420f, new Vector3(-actDir.z, 0f, actDir.x) * (Rand.Bool ? 1f : -1f), 7, once);
                    if (T % 8 == 0 && map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(1f);
                    if (wall || (pos - actAt).magnitude >= actLen)
                    {
                        rings.Add(new GodRing { at = pos, tick = now, r = R * 1.8f });
                        if (dashes > 0) { dashes--; actTick = 0; }
                        else { act = Act.Idle; nextAct = now + (aquatic ? 70 : 130); }
                    }
                    break;
                }
                case Act.Spin:
                {
                    float reach = 34f * k;
                    actAt = pos; actLen = reach;
                    if (T < 80) { tuck = Mathf.MoveTowards(tuck, 1f, 0.03f); break; }
                    spin += 14f;
                    if (T == 100 || T == 140 || T == 180)
                    {
                        once.Clear();
                        Smash(pos, reach, 22f, 170f, Vector3.zero, 8, once);
                        rings.Add(new GodRing { at = pos, tick = now, r = reach });
                        GodAudio.Play("Slam", 0.8f);
                        if (map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(2.5f);
                    }
                    if (T >= 230) { act = Act.Idle; nextAct = now + 120; }
                    break;
                }
                case Act.Bite:
                {
                    if (T == 1) FlashFace(3, 60);
                    if (T == 35) { Smash(BeastHead, 8f * k, 48f, 300f, bdir, 6, null); GodAudio.Play("Slam", 0.6f); }
                    if (T >= 80) { act = Act.Idle; nextAct = now + 70; }
                    break;
                }
                case Act.Blow:
                {
                    actDir = bdir; actAt = BeastHead; actLen = 80f * k;
                    if (T == 60) GodAudio.Play("Gale", 1f);
                    if (T > 60 && T < 200 && T % 6 == 0) Wind(actAt, actDir, actLen, false, T % 30 == 0, 0f);
                    if (T >= 210) { act = Act.Idle; nextAct = now + 90; }
                    break;
                }
                case Act.Wail:
                {
                    // he screams: the air shakes, and everyone near enough is struck still
                    if (T == 1) { FlashFace(4, 160); GodAudio.Play("Wail", 1f); Quip(BeastWords, 1f); }
                    if (T == 30 || T == 55 || T == 80)
                    {
                        float reach = (40f + (T - 30) * 0.4f) * k;
                        rings.Add(new GodRing { at = BeastHead, tick = now, r = reach });
                        if (map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(2f);
                        if (T == 30)
                            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
                            {
                                if (p.Dead || p is GodPart || Mover.IsVehicle(p)) continue;
                                float d = (p.DrawPos - BeastHead).magnitude;
                                if (d > 60f * k || p.stances == null || p.stances.stunner == null) continue;
                                p.stances.stunner.StunFor(Mathf.RoundToInt(Mathf.Lerp(300f, 90f, d / (60f * k))), headPawn, false, true, false);
                                if (p.RaceProps != null && p.RaceProps.Animal && p.mindState != null && Rand.Chance(0.6f))
                                    p.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.PanicFlee, null, true);
                            }
                    }
                    if (T >= 170) { act = Act.Idle; nextAct = now + 60; }
                    break;
                }
                case Act.Leap:
                {
                    // on land: he gathers himself, jumps, and comes down on a marked circle with all his weight
                    if (T == 1) { actAt = ClampIn(PosOf(PickTarget(0)), R * 0.6f); actFrom = pos; FlashFace(3, 160); }
                    if (T < 45) { tuck = Mathf.MoveTowards(tuck, 1f, 0.04f); Turn((actAt - pos).normalized, 4f); break; }
                    if (T <= 115)
                    {
                        float u = (T - 45) / 70f;
                        pos = Vector3.Lerp(actFrom, actAt, u);
                        air = Mathf.Sin(u * Mathf.PI);
                        if (T == 115)
                        {
                            air = 0f;
                            Impact(actAt, R * 1.4f, 42f, 520f);
                            rings.Add(new GodRing { at = actAt, tick = now, r = R * 3f });
                            if (map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(5f);
                        }
                        break;
                    }
                    if (T >= 175) { act = Act.Idle; nextAct = now + 90; }
                    break;
                }
                case Act.Roll:
                {
                    // on land: tucked into his shell, he rolls and caroms off the edges of the world three times
                    float speed = 1.35f * k;
                    if (T == 1)
                    {
                        Vector3 to = PosOf(PickTarget(0)) - pos; to.y = 0f;
                        if (to.sqrMagnitude < 4f) to = bdir;
                        actDir = to.normalized; actAt = pos; actLen = rect.Width; dashes = 3; once.Clear();
                        Quip(BeastWords, 0.6f);
                    }
                    if (T < 70) { tuck = Mathf.MoveTowards(tuck, 1f, 0.03f); Turn(actDir, 4f); break; }
                    bdir = actDir;
                    Vector3 next = pos + actDir * speed, cl = ClampIn(next, R * 0.55f);
                    pos = cl;
                    spin += speed / R * Mathf.Rad2Deg;
                    Smash(pos + actDir * R * 0.4f, R, 30f, 380f, new Vector3(-actDir.z, 0f, actDir.x) * (Rand.Bool ? 1f : -1f), 6, once);
                    if (Mathf.Abs(cl.x - next.x) > 0.01f || Mathf.Abs(cl.z - next.z) > 0.01f)
                    {
                        if (Mathf.Abs(cl.x - next.x) > 0.01f) actDir.x = -actDir.x;
                        if (Mathf.Abs(cl.z - next.z) > 0.01f) actDir.z = -actDir.z;
                        actDir = Quaternion.AngleAxis(Rand.Range(-20f, 20f), Vector3.up) * actDir; actDir.y = 0f; actDir.Normalize();
                        once.Clear(); actAt = pos;
                        rings.Add(new GodRing { at = pos, tick = now, r = R * 1.8f });
                        GodAudio.Play("Slam", 0.9f);
                        if (map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(3f);
                        dashes--;
                    }
                    if (dashes < 0 || T > 900) { act = Act.Idle; nextAct = now + 140; }
                    break;
                }
                case Act.Dive:
                {
                    // in the sea: he goes under, and a moment later bursts up beneath a marked circle
                    if (T == 1) { FlashFace(3, 60); GodAudio.Play("Inhale", 0.7f); }
                    if (T <= 50) { under = T / 50f; pos = ClampIn(pos + bdir * 0.6f * k, R * 0.6f); break; }
                    if (T == 51) { actAt = ClampIn(PosOf(PickTarget(0)), R * 0.6f); pos = actAt; }
                    if (T < 125) { under = 1f; break; }
                    under = Mathf.Max(0f, 1f - (T - 125) / 8f);
                    if (T == 125)
                    {
                        Impact(actAt, R * 1.3f, 44f, 320f);
                        rings.Add(new GodRing { at = actAt, tick = now, r = R * 2.6f });
                        if (map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(4f);
                        GodAudio.Play("Wail", 0.5f);
                    }
                    if (T >= 185) { under = 0f; act = Act.Idle; nextAct = now + 80; }
                    break;
                }
                case Act.Whirl:
                {
                    // in the sea: he circles someone faster and faster, and the water goes round with him
                    if (T == 1)
                    {
                        actAt = ClampIn(PosOf(PickTarget(0)), 10f * k);
                        Vector3 off = pos - actAt; off.y = 0f;
                        actLen = Mathf.Clamp(off.magnitude, 22f * k, 34f * k);
                        swing = Mathf.Atan2(off.z, off.x) * Mathf.Rad2Deg;
                        once.Clear();
                    }
                    float spd = Mathf.Lerp(0.8f, 2.6f, Mathf.Clamp01(T / 200f));
                    swing += spd;
                    float th = swing * Mathf.Deg2Rad;
                    Vector3 was = pos;
                    pos = ClampIn(actAt + new Vector3(Mathf.Cos(th), 0f, Mathf.Sin(th)) * actLen, R * 0.5f);
                    Vector3 mv = pos - was; mv.y = 0f;
                    if (mv.sqrMagnitude > 0.0001f) bdir = mv.normalized;
                    if (T % 10 == 0) Smash(pos, R * 0.9f, 14f, 150f, bdir, 4, null);
                    if (T % 30 == 0) rings.Add(new GodRing { at = actAt, tick = now, r = actLen * 1.4f });
                    if (T % 6 == 0)
                        foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
                        {
                            if (p.Dead || p is GodPart || Mover.IsVehicle(p)) continue;
                            Vector3 rel = actAt - p.DrawPos; rel.y = 0f;
                            float d = rel.magnitude;
                            if (d > actLen * 1.5f || d < 1.5f) continue;
                            Throw(p, rel / d, 1, 0);
                            if (T % 60 == 0 && d < 6f * k) p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(8f, 14f), 0f, -1f, headPawn));
                        }
                    if (T >= 280) { swing = 0f; act = Act.Idle; nextAct = now + 100; }
                    break;
                }
                default: act = Act.Idle; break;
            }
        }

        void Turn(Vector3 to, float degPerTick)
        {
            float a = Vector3.SignedAngle(bdir, to, Vector3.up);
            float step = Mathf.Clamp(a, -degPerTick, degPerTick);
            bdir = Quaternion.AngleAxis(step, Vector3.up) * bdir;
            bdir.y = 0f; bdir.Normalize();
        }

        // ================================================================== the end
        void Die()
        {
            if (stage == Stage.Dying) return;
            stage = Stage.Dying; stageTick = 0; act = Act.Idle; hp = 0f;
            GodTime.freezeUntil = GodTime.slowUntil = GodTime.hasteUntil = 0; GodTime.Refresh();
            RemoveParts();
            GodCinema.Start(this, GodCinema.Kind.Death, null);
        }

        public void EndDeath()
        {
            if (!active) return;
            IntVec3 at = ClampIn(pos, 3f).ToIntVec3();
            GodWorld w = GodWorld.Get;
            bool first = w != null && !w.lootGiven;
            if (w != null) { w.slain = true; w.lootGiven = true; }
            Map m = map;
            Clear();
            GodItems.DropLoot(m, at, first);
        }

        // ================================================================== the pawns he can be hit through
        void MakeParts()
        {
            RemoveParts();
            GodItems.StripRanks();
            PawnKindDef hk = DefDatabase<PawnKindDef>.GetNamedSilentFail("OS_GodHead");
            PawnKindDef ak = DefDatabase<PawnKindDef>.GetNamedSilentFail("OS_GodHand");
            if (hk == null || ak == null) { Log.ErrorOnce("[Open Seas] God's defs are missing (Defs\\God.xml).", 0x60D0012); return; }
            headPawn = PawnGenerator.GeneratePawn(hk, null);
            handPawnL = PawnGenerator.GeneratePawn(ak, null);
            handPawnR = PawnGenerator.GeneratePawn(ak, null);
        }

        static void Discard(Pawn p)
        {
            if (p == null || p.Destroyed) return;
            if (p.Spawned) p.DeSpawn(DestroyMode.Vanish);
            if (!p.Destroyed) p.Destroy(DestroyMode.Vanish);
        }

        void RemoveParts()
        {
            for (int k = 0; k < 3; k++) Unregister(k);
            Discard(headPawn); Discard(handPawnL); Discard(handPawnR);
            headPawn = handPawnL = handPawnR = null;
        }

        public Pawn Head { get { return headPawn; } }
        public bool HandsLive { get { return handsSet; } }      // false until the first tick after he arrives (a cutscene runs with the game paused)

        // ================================================================== all of him can be hit
        // Each of his three pawns is entered in every cell of the map its part of him covers, so all of him can be
        // clicked, shot and struck: the head pawn for the suit, the head and the tie; each hand pawn for its arm and
        // hand (in the third phase: the face and neck; the shell; the limbs and tail). Only cells inside the arena.
        // Updated every 6 ticks, and only the cells that changed are touched.
        readonly HashSet<IntVec3>[] regd = { new HashSet<IntVec3>(), new HashSet<IntVec3>(), new HashSet<IntVec3>() };
        readonly HashSet<IntVec3> want = new HashSet<IntVec3>();
        readonly List<IntVec3> diff = new List<IntVec3>();
        static Action<ThingGrid, Thing, IntVec3> regIn, deregIn;
        static bool gridLooked;

        static void GridMethods()
        {
            if (gridLooked) return;
            gridLooked = true;
            try
            {
                regIn = AccessTools.MethodDelegate<Action<ThingGrid, Thing, IntVec3>>(AccessTools.Method(typeof(ThingGrid), "RegisterInCell"));
                deregIn = AccessTools.MethodDelegate<Action<ThingGrid, Thing, IntVec3>>(AccessTools.Method(typeof(ThingGrid), "DeregisterInCell"));
            }
            catch (Exception e) { regIn = deregIn = null; Log.Warning("[Open Seas] God can only be hit where his pawns stand: " + e.Message); }
        }

        Pawn PartPawn(int k) { return k == 0 ? headPawn : k == 1 ? handPawnL : handPawnR; }

        void Unregister(int k)
        {
            Pawn p = PartPawn(k);
            if (p != null && deregIn != null)
                foreach (IntVec3 c in regd[k])
                    if (c.InBounds(map)) { try { deregIn(map.thingGrid, p, c); } catch (Exception) { } }
            regd[k].Clear();
        }

        // Is c part of him, for this pawn?
        public bool Covers(Pawn p, IntVec3 c)
        {
            if (p == null) return false;
            if (c == p.Position) return true;
            int k = p == headPawn ? 0 : p == handPawnL ? 1 : p == handPawnR ? 2 : -1;
            return k >= 0 && regd[k].Contains(c);
        }

        void Disk(Vector3 v, float r)
        {
            int x0 = Mathf.FloorToInt(v.x - r), x1 = Mathf.FloorToInt(v.x + r), z0 = Mathf.FloorToInt(v.z - r), z1 = Mathf.FloorToInt(v.z + r);
            for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x + 0.5f - v.x, dz = z + 0.5f - v.z;
                    if (dx * dx + dz * dz > r * r) continue;
                    IntVec3 c = new IntVec3(x, 0, z);
                    if (rect.Contains(c)) want.Add(c);
                }
        }

        // a curve from a through b to c, `half` either side of it
        void Ribbon(Vector3 a, Vector3 b, Vector3 c, float half0, float half1)
        {
            float len = (b - a).magnitude + (c - b).magnitude;
            int n = Mathf.Clamp(Mathf.CeilToInt(len / Mathf.Max(0.8f, Mathf.Min(half0, half1) * 0.7f)), 2, 120);
            for (int i = 0; i <= n; i++)
            {
                float f = i / (float)n, u = 1f - f;
                Disk(a * (u * u) + b * (2f * u * f) + c * (f * f), Mathf.Lerp(half0, half1, f));
            }
        }

        void Shape(int part)
        {
            if (stage == Stage.Beast)
            {
                float R = BeastR;
                Vector3 d = bdir, s = new Vector3(d.z, 0f, -d.x);
                if (part == 0) { Disk(BeastHead, 24f * k * (1f - 0.5f * tuck) * 0.5f); Ribbon(pos + d * R * 0.6f, pos + d * R, BeastHead, 7f * k, 6f * k); }
                else if (part == 1) Disk(pos, R);
                else
                {
                    float tl = (aquatic ? 36f : 15f) * k * (1f - 0.7f * tuck);
                    Vector3 t0 = pos - d * R * 0.75f;
                    Ribbon(t0, t0 - d * tl * 0.5f, t0 - d * tl, 6f * k, 3f * k);
                    for (int i = 0; i < 4; i++)
                    {
                        bool front = i < 2; int side = i % 2 == 0 ? -1 : 1;
                        Vector3 outw = Quaternion.AngleAxis((front ? 52f : 128f) * side, Vector3.up) * d;
                        float len = (front ? (aquatic ? 27f : 21f) : 15f) * k * (1f - 0.85f * tuck);
                        Vector3 l0 = pos + outw * R * 0.8f;
                        Ribbon(l0, l0 + outw * len * 0.55f, l0 + outw * len, 5.5f * k, 6f * k);
                    }
                }
                return;
            }
            if (part == 0)
            {
                // the suit across the top, the head, the tie
                float zLow = top - (lean + 64f) * k;
                for (int z = Mathf.FloorToInt(zLow); z < Mathf.CeilToInt(top); z++)
                    for (int x = rect.minX; x <= rect.maxX; x++)
                    {
                        float nx = (x + 0.5f - cx) / k, ny = (top - (z + 0.5f)) / k, ax = Mathf.Abs(nx);
                        bool suit = ny >= lean + GodPaint.ShoulderTop(ax) && ny <= lean + GodPaint.JacketBottom(ax);
                        float hy = (ny - (lean + 28f)) / 24f, hx = nx / 21f;
                        bool head = hx * hx + hy * hy <= 1f;
                        bool tie = ax < 4f && ny >= lean + 40f && ny <= lean + 62f;
                        if (!suit && !head && !tie) continue;
                        IntVec3 c = new IntVec3(x, 0, z);
                        if (rect.Contains(c)) want.Add(c);
                    }
                return;
            }
            // an arm, as GodDraw lays it: shoulder, elbow, wrist, then the hand
            int arm = part - 1, sd = Side(arm);
            Vector3 sh = D(sd * 97f, lean + 11f);
            Vector3 w = armExt >= 0.999f && handsSet ? hand[arm] : Vector3.Lerp(sh, Rest(arm), armExt);
            w.z += lift[arm] * 6f * k;
            Vector3 el = (sh + w) * 0.5f + new Vector3(sd * Mathf.Min(9f * k, (w - sh).magnitude * 0.25f), 0f, 0f);
            float hw = GodPaint.SleeveWidth * k * 0.5f;
            Ribbon(sh, el, w, hw, hw);
            Vector3 dir = w - el; dir.y = 0f;
            dir = dir.sqrMagnitude < 0.0001f ? new Vector3(0f, 0f, -1f) : dir.normalized;
            Disk(w + dir * 9f * k * (1f + 0.3f * lift[arm]), GodPaint.HandSize * k * 0.45f * (1f + 0.3f * lift[arm]));
        }

        void Hitbox()
        {
            GridMethods();
            if (regIn == null || deregIn == null) return;
            Geo();
            for (int part = 0; part < 3; part++)
            {
                Pawn p = PartPawn(part);
                if (p == null || !p.Spawned || p.Map != map) { Unregister(part); continue; }
                want.Clear();
                Shape(part);
                want.Remove(p.Position);                      // the game keeps that one itself
                diff.Clear();
                foreach (IntVec3 c in regd[part]) if (!want.Contains(c)) diff.Add(c);
                for (int i = 0; i < diff.Count; i++) { try { deregIn(map.thingGrid, p, diff[i]); } catch (Exception) { } regd[part].Remove(diff[i]); }
                diff.Clear();
                foreach (IntVec3 c in want) if (!regd[part].Contains(c)) diff.Add(c);
                for (int i = 0; i < diff.Count; i++) { try { regIn(map.thingGrid, p, diff[i]); regd[part].Add(diff[i]); } catch (Exception) { } }
            }
        }

        void PlaceParts()
        {
            if (headPawn == null || headPawn.Destroyed)
            {
                if (Now % 120 != 0) return;
                MakeParts();
                if (headPawn == null) return;
                GodLink.GiveMind(headPawn, called);
            }
            if (stage == Stage.Beast)
            {
                Place(headPawn, BeastHead);
                Place(handPawnL, pos);
                Place(handPawnR, pos - bdir * BeastR * 0.8f);
            }
            else
            {
                Place(headPawn, Snout);
                Place(handPawnL, hand[0]);
                Place(handPawnR, hand[1]);
            }
            bool hostile = stage == Stage.Fight || stage == Stage.Beast;
            SetHostile(headPawn, hostile); SetHostile(handPawnL, hostile); SetHostile(handPawnR, hostile);
        }

        void Place(Pawn p, Vector3 v)
        {
            if (p == null || p.Destroyed) return;
            v = ClampIn(v, 1f);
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
            if (p == null || !p.Spawned || p.mindState == null || p.mindState.mentalStateHandler == null) return;
            if (wrath == null) wrath = DefDatabase<MentalStateDef>.GetNamedSilentFail("OS_FeederWrath") ?? MentalStateDefOf.Manhunter;
            bool angry = p.MentalStateDef == wrath;
            if (on && !angry) p.mindState.mentalStateHandler.TryStartMentalState(wrath, null, true, true, false, null, true, false, false);
            else if (!on && p.MentalState != null) p.MentalState.RecoverFromState();
        }

        // How far a blow may land from the pawn and still count as touching him (melee reach).
        public float ReachOf(Pawn p)
        {
            if (stage == Stage.Beast) return p == headPawn ? 9f * K : BeastR;
            return p == headPawn ? 12f * K : 10f * K;
        }

        // ================================================================== drawing
        public override void MapComponentUpdate()
        {
            if (!active) return;
            Map viewed = Find.CurrentMap;
            if (viewed == null) return;
            try { if (viewed != map && Decks.Root(viewed) != map) return; } catch (Exception) { if (viewed != map) return; }
            if (RimWorld.Planet.WorldRendererUtility.WorldRendered) return;
            try { GodDraw.Draw(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] God's drawing: " + e, 0x60D0013); }
        }

        // ================================================================== dev
        static GodSea Here { get { return Find.CurrentMap == null ? null : For(Decks.Root(Find.CurrentMap)); } }

        [DebugAction("Open Seas", "God: summon (with the cutscene)", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevSummon() { GodSea g = Here; if (g != null) { if (g.active) g.Clear(); g.Summon(null, false); } }

        [DebugAction("Open Seas", "God: summon as called (peaceful)", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevCall() { GodSea g = Here; if (g != null) { if (g.active) g.Clear(); g.Summon(null, true); } }

        [DebugAction("Open Seas", "God: start the fight now", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevFight()
        {
            GodSea g = Here; if (g == null) return;
            if (!g.active) { g.Summon(null, false); GodCinema.Skip(); }
            if (g.stage == Stage.Arrive) g.EndArrive();
            g.StartFight("challenge");
        }

        [DebugAction("Open Seas", "God: next phase", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevNext()
        {
            GodSea g = Here; if (g == null || !g.active) return;
            if (g.stage == Stage.Fight && g.phase == 1) g.hp = g.maxHp * Phase2At - 1f;
            else if (g.stage == Stage.Fight) g.hp = g.maxHp * Phase3At;
            else if (g.stage == Stage.Beast) g.hp = 0f;
        }

        [DebugAction("Open Seas", "God: wind the watch (next attack)", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevWatch() { GodSea g = Here; if (g != null && g.active && g.stage == Stage.Fight && g.act == Act.Idle) g.BeginWatch(); }

        // Anyone standing somewhere on a ship's deck map that is not deck (thrown there before throws knew about decks)
        // goes over the side into the sea under where they were.
        [DebugAction("Open Seas", "Ships: drop pawns stranded off a deck into the sea", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevStranded()
        {
            Map root = Decks.Root(Find.CurrentMap);
            int moved = 0;
            foreach (Map deck in Decks.MapsOver(root))
            {
                if (deck == root) continue;
                foreach (Pawn p in new List<Pawn>(deck.mapPawns.AllPawnsSpawned))
                {
                    if (p.Dead || Mover.IsVehicle(p) || p.Position.Standable(deck)) continue;
                    IntVec3 sea = Decks.ToSea(deck, p.Position.ToVector3Shifted()).ToIntVec3(), to;
                    if (!sea.InBounds(root)) sea = root.Center;
                    if (!CellFinder.TryFindRandomCellNear(sea, root, 6, c => c.Walkable(root), out to)) continue;
                    Decks.StepOnto(p, root, to);
                    moved++;
                }
            }
            Messages.Message(moved + " stranded pawn(s) put into the sea.", MessageTypeDefOf.NeutralEvent, false);
        }

        [DebugAction("Open Seas", "God: choose his next attack", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevAttack()
        {
            GodSea g = Here;
            if (g == null || !g.active || (g.stage != Stage.Fight && g.stage != Stage.Beast)) { Messages.Message("God is not fighting.", MessageTypeDefOf.RejectInput, false); return; }
            var opts = new List<FloatMenuOption>();
            Act[] acts = g.stage == Stage.Beast
                ? new[] { Act.Dash, Act.Spin, Act.Bite, Act.Blow, Act.Wail, Act.Leap, Act.Roll, Act.Dive, Act.Whirl }
                : new[] { Act.Slam, Act.Punch, Act.Sweep, Act.Drum, Act.Flick, Act.Grab, Act.Pendulum, Act.Clap, Act.Blow, Act.Inhale };
            foreach (Act a in acts)
            {
                Act chosen = a;
                opts.Add(new FloatMenuOption(a.ToString(), delegate
                {
                    if (g.act != Act.Idle) { g.act = Act.Idle; g.held.Clear(); g.swing = 0f; g.air = 0f; g.under = 0f; }
                    int arm = Rand.Range(0, 2);
                    if (chosen == Act.Slam) g.BeginSlam(arm, g.phase >= 2 ? 3 : 0, g.phase >= 2);
                    else g.Begin(chosen, chosen == Act.Pendulum ? 1 : arm);
                    if (chosen == Act.Dash) g.dashes = g.aquatic ? 2 : 0;
                }));
            }
            foreach (Trick t in new[] { Trick.Slow, Trick.Haste, Trick.Freeze, Trick.Rewind, Trick.Age })
            {
                Trick chosen = t;
                if (g.stage == Stage.Fight)
                    opts.Add(new FloatMenuOption("Watch: " + t, delegate { if (g.act != Act.Idle) g.act = Act.Idle; g.BeginWatch(); g.trick = chosen; }));
            }
            Find.WindowStack.Add(new FloatMenu(opts));
        }

        [DebugAction("Open Seas", "God: remove him", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevClear() { GodSea g = Here; if (g != null) { GodCinema.Skip(); g.Clear(); } }
    }
}
