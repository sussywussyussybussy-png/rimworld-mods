// THE CESSPIT'S LEVIATHANS (Design/PitLeviathans.md). Leviathan-class creatures, one to a layer, each far bigger and
// harder than anything else living there: minibosses for a dive team. They keep the rules of the bosses up top:
//  - Every blow is told in advance: a mark on the floor (a ring, a closing disc, a lane) fills for a second or two
//    before it lands (PitLeviathanMap draws them), and a diver who is watching can step out of it.
//  - It comes for a reason, with an omen. Nothing simply appears: each leviathan has a cause the layer builds up
//    (BuildUp, every 250 ticks while a colonist is on its layer), an omen at the turn (a message, and an hour's
//    grace in which the cause can still be taken away), and then it comes in from the layer's edge, out of sight.
//  - It has a life of its own on the layer before anyone fights it (Present, every 30 ticks while it is there).
//  - IT FIGHTS TO THE DEATH (14 Dec, the user: "damn near all of them should put up a fight"). It is never driven off and
//    never vanishes: once it has been hurt it does not leave the layer again (Leave refuses), and one walking off the
//    layer that is hurt on the way turns back and fights (Stand). It leaves only by reaching the layer's edge on foot.
//  - THREE PHASES (Stand, every 30 ticks before Present): below EnrageAt it is enraged (its warnings are shorter and it
//    strikes more often), and below LastStandAt it makes its last stand (OS_PitLeviathanLastStand: quicker, harder
//    hitting, harder to hurt; every gap between its moves is LastStandGap as long). At each turn it roars, a message,
//    and the water round it is thrown out in a shockwave (a ring RoarR, warned RoarWarn ticks: blunt, a stun).
//  - It carries OS_PitLeviathanHide (it takes less damage, feels no pain and bleeds slowly), and its health is
//    seven times a man's (FishKinds, LeviathanHealth): a lucky shot does not drop it. A bar over it shows its health
//    while it fights.
//  - One leviathan on a layer at a time, only while a colonist is on its layer, never in a visit's first hour.
// The state of each (PitLeviathanRecord) is kept in the PitLeviathans game component and saved.
//
// THE LANTERN THIEF (LanternThief; the pressing dark, layer 5). A gulper the size of a whale, nearly all mouth, black
// on black, one blue light on a long rod over its jaws. It eats lights, and what carries them.
//  - WHY IT COMES: light. Every 250 ticks on the pressing dark, each colonist with a lit diver's lamp adds one to the
//    glare, and the colony's own lit lights on the layer half a point each (up to three); in the dark the glare sinks
//    by two. At OmenGlare (half that for one driven off before) it has seen it.
//  - OMEN: a blue light far off in the dark that is not yours (its lure, OS_PitLanternLureLight, at the layer's edge),
//    and a message. If the glare falls below a third of the mark in the hour after, the other light goes out and it
//    does not come. Otherwise it comes (a big threat letter that tells the rules).
//  - ON THE LAYER: it stalks the brightest lamp, out at the edge of the light (StalkNear to StalkFar cells), and does
//    not attack until it is hurt or has struck. If every lamp on the layer stays dark for LoseAfter ticks, it loses
//    them and goes back into the dark (no fight).
//  - LURE: its light swings out beside it for LureTicks; each colonist not drafted within LureReach has a chance to walk
//    to it ("walking towards the light"). One who comes within LureGulp cells of it is gulped at once.
//  - GULP: a lane from its jaws past the target, GulpWarn ticks of warning; then it lunges down the lane, biting all in
//    it, and swallows the first person it meets whole: they are held in it, stunned, digested a little every two
//    seconds, until it has lost SpitAfterHurt of its health since (it spits them out) or SpitAfterTicks pass (it spits
//    them out, half digested).
//  - SNUFF: a disc closing on the brightest lamp for SnuffWarn ticks; then every lamp in it goes out and everyone in it
//    is dazzled (OS_PitDazzled, a sight penalty for an hour).
//  - SLAIN: a letter; its lure (OS_PitLanternLure, a lamp that burns blue without fuel) lies beside it, and its meat is
//    in its carcass.
//
// THE GROTTO BULL (GrottoBull; the ice grotto, layer 1, winter only). A bull walrus the size of a boat, tusks like ice
// spears, frost in its bristles. The grotto is its, and this is the leviathan that teaches the rules.
//  - WHY IT COMES: what is taken from its grotto. Each wild creature killed there adds KillBuild, each piece of the
//    grotto taken apart SalvageBuild (Taken, from FishPawn.Kill and CompPitSalvage); it fades by Fade every 250 ticks.
//    At OmenBuild (half for one driven off before) the omen.
//  - OMEN: the ice groans, and a message; an hour's grace in which, if nothing more is taken, it may settle.
//  - ON THE LAYER: it hauls out and comes to sit at the edge of the divers (HaulNear to HaulFar cells), and WARNS: a
//    bellow and a tusk-slam, a ring WarnR cells round it that hurts nobody. Divers all outside the ring when it lands:
//    good, it counts the time (calmTicks), and after CalmFor it goes back under the ice. Still inside after the second
//    warning, or it is hurt: it charges, and fights.
//  - TUSK CHARGE: a lane, ChargeWarn ticks; it runs down it, goring all in it and knocking them down.
//  - ICE SLAM: a ring round itself, SlamWarn ticks; everyone in it is knocked down and chilled (hypothermia).
//  - HAUL UNDER: it goes under the ice and the water slops over under a diver (a disc, HaulWarn ticks); it bursts up
//    there, knocking down all in it.
//  - SLAIN: its tusks (OS_PitGrottoTusks, a trophy), and its meat in its carcass.
//
// THE IRONFOOT (Ironfoot; the brine vents, layer 4). A scaly-foot snail as big as a house, its foot plated with scales of
// iron sulphide, its shell black and smoking. It grazes the bacterial mats on the vents' chimneys.
//  - WHY IT COMES: it keeps a round. One day in RoundDays (colony time) is its day on the vents, and a dive on that day
//    builds RoundBuild every 250 ticks; each piece of the vents taken apart builds SalvageBuild on any day (Taken, from
//    CompPitSalvage). It fades by Fade. At OmenBuild (half for one driven off before) the omen.
//  - OMEN: the vents' flow falters, the water tastes of iron, and a slow scraping comes through the floor. It comes an
//    hour later, whatever is done.
//  - ON THE LAYER: it grazes from chimney to chimney (the vents' pieces: chimneys, tubeworms, sulphide lumps), slowly,
//    and pays the divers no mind. After GrazeFor ticks of grazing it has done its round and goes. Hurt, or a piece of the
//    vents taken apart within TakeNear cells of it: it turns on them.
//  - THE SHELL: OS_PitIronfootShell (it takes a third of the damage again) is off only while it rears for the shell slam
//    and for BareAfter ticks after it lands: the foot is bare ("*its foot is bare!*"), and that is when to hit it.
//  - SHELL SLAM: it rears (the foot bare), a ring SlamR round itself for SlamWarn ticks; it drops, and everyone in it is
//    knocked down.
//  - VENT CALL: it presses down, and a disc of the floor under each diver within VentReach (up to three) wells up for
//    VentWarn ticks, then bursts with scalding water (burns).
//  - SCALE SHED: three lanes fanned out towards a diver for ShedWarn ticks; then iron scales fly down them like shot
//    (cuts).
//  - SLAIN: its operculum (OS_PitIronfootOperculum, a trophy) and a heap of its iron scales (steel), and its meat in its
//    carcass.
// ErrorOnce 81241063-66, 81241076, 81241085. Not tested in game. C# 5.
// THE AMBER SLEEPER (AmberSleeper; the amber trench, layer 3). A lobe-finned fish as long as a ship, from the first seas,
// caught in a block of amber in the trench wall since before these seas were. It is not dead.
//  - WHY IT COMES: it is woken. Every amber piece cracked open on the trench builds CrackBuild (Cracked: from
//    PitAmberWake when a stone wakes by itself, and from CompPitSalvage when a piece with Amber in its name is taken
//    apart); the third crack (the second for one driven off before) brings the omen. It fades very slowly (Fade).
//  - OMEN: the amber hums, every stone of it ("*hmmmm*"), and the shapes in the stones turn their heads. It comes an hour
//    later, angry, whatever is done.
//  - ON THE LAYER: crusted in resin (OS_PitAmberCrust: slow, and it takes less damage) until it is down to half, when the
//    crust cracks off and it is free and fast. If no diver comes within Alone cells of it for AloneFor ticks it settles
//    back into the amber and goes.
//  - RESIN SPIT: a ring SpitR on a diver for SpitWarn ticks; whoever is caught is set in amber (OS_PitSetInAmber: they
//    can hardly move or use their hands) until it wears off or a friend stands beside them and chips them out.
//  - STICKY FLOOR: two lanes fanned out towards a diver for FloorWarn ticks; then fresh resin floods down them, and it
//    sticks to the feet of whoever is in them (OS_PitResinFeet: slow).
//  - OLD BREATH: a broad lane from its mouth for BreathWarn ticks; then it breathes out air from before the seas, and
//    whoever is in it is dizzy (OS_PitOldBreath).
//  - SLAIN: a lump of living amber (OS_PitLivingAmber, a trophy, beautiful), and its meat in its carcass.
// ErrorOnce 81241092-93. Not tested in game. C# 5.
//
// THE WRECK-BORER (the ship graveyard, layer 6; WreckBorer). A shipworm grown long enough to bore a ship's keel end to end,
// with two shell-blades on its head like a plough.
//  - WHY IT COMES: noise. Every piece taken apart on the ship graveyard is heard (Heard, from CompPitSalvage): HeardBuild
//    a piece; at OmenBuild (fewer once it has been driven off) the omen. It forgets slowly (Fade every 250 ticks).
//  - OMEN: the wrecks creak and settle ("*creeeak*") and sawdust drifts up out of the silt. It comes an hour later, and
//    it comes for whoever was making the noise.
//  - ON THE LAYER: it travels under the silt (OS_PitBorerUnder: it takes almost no harm there, and it is quicker), a
//    moving mound of silt. It comes up only when it strikes, and stays up for UpFor ticks: that is when it can be hurt.
//    If no diver comes within Alone cells of it for AloneFor ticks it sinks away and goes.
//  - BURST: a ring BurstR under a diver for BurstWarn ticks; then it bursts up out of the floor there (it is there,
//    and up), and whoever is in the ring is thrown about (blunt, stunned).
//  - BORE: a lane BoreLen long towards a diver for BoreWarn ticks; then it ploughs through it to the far end (it is
//    there, and up), cutting whoever is in it, and every wreck in its path comes apart and spills what was in it
//    (taken apart, as by a diver). TUBE: behind it, along both sides of the lane, it leaves walls of chalky tube
//    (OS_PitBorerTube) that crumble away in TubeLife ticks.
//  - SLAIN: its two shell-blades (OS_PitBorerBlades, a trophy), what it had swallowed of the wrecks (steel, components,
//    silver) spilled where it died, and its meat in its carcass.
// ErrorOnce 81241100-01.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class PitLeviathanRecord : IExposable
    {
        public const int Asleep = 0, Omen = 1, Here = 2, Fleeing = 3, Leaving = 4;
        public string key;
        public int state;
        public float build;
        public int omenTick = -1, comeTick = -1, lastLeft = -1, metTimes, drivenOff, slain;
        public int firstSlainTick = -1;        // when it was first slain (the board in order, PitLeviathanDishes); -1 if never, or before this was kept
        public int lastSlainTick = -1;         // when it was last slain (the night of the slaying, PitLeviathanDishes.Abroad)
        public int slayerId = -1, slayerTold;  // THE SLAYER AT THE COUNTER (PitSlayer.cs): who struck the last blow, and how often they have told it
        public string slayerName;
        public bool placeLaid;                 // THE PLACE LAID (PitSlayer.cs): a place has been laid at the pit bar for its slayer, dead
        public Pawn pawn;
        public Thing omenLight;
        public bool provoked, scarred;
        public float lastHp = 1f;
        // the current move
        public int move, moveFire = -1, moveEnd = -1, nextMove = -1;
        public Vector3 moveA, moveB;
        public Thing lure;
        // the swallowed
        public Pawn inside;
        public int insideSince = -1;
        public float insideHp;
        public int darkTicks;
        public int phase;                      // 1, 2 (enraged), 3 (its last stand): PitLeviathanMap.Stand
        public int warned, calmTicks;          // the Grotto Bull: warnings given, and how long the divers have kept back
        public int bareUntil = -1, grazeUntil = -1, grazedTicks;     // the Ironfoot: its foot bare until, at this chimney until, time spent grazing
        public Thing grazing;

        public void ExposeData()
        {
            Scribe_Values.Look(ref key, "key");
            Scribe_Values.Look(ref state, "state", 0);
            Scribe_Values.Look(ref build, "build", 0f);
            Scribe_Values.Look(ref omenTick, "omenTick", -1);
            Scribe_Values.Look(ref comeTick, "comeTick", -1);
            Scribe_Values.Look(ref lastLeft, "lastLeft", -1);
            Scribe_Values.Look(ref metTimes, "metTimes", 0);
            Scribe_Values.Look(ref drivenOff, "drivenOff", 0);
            Scribe_Values.Look(ref slain, "slain", 0);
            Scribe_Values.Look(ref firstSlainTick, "firstSlainTick", -1);
            Scribe_Values.Look(ref lastSlainTick, "lastSlainTick", -1);
            Scribe_Values.Look(ref slayerId, "slayerId", -1);
            Scribe_Values.Look(ref slayerTold, "slayerTold", 0);
            Scribe_Values.Look(ref slayerName, "slayerName");
            Scribe_Values.Look(ref placeLaid, "placeLaid", false);
            Scribe_Values.Look(ref provoked, "provoked", false);
            Scribe_Values.Look(ref scarred, "scarred", false);
            Scribe_Values.Look(ref lastHp, "lastHp", 1f);
            Scribe_References.Look(ref pawn, "pawn");
            Scribe_References.Look(ref omenLight, "omenLight");
            Scribe_References.Look(ref inside, "inside");
            Scribe_Values.Look(ref insideSince, "insideSince", -1);
            Scribe_Values.Look(ref insideHp, "insideHp", 0f);
            Scribe_Values.Look(ref warned, "warned", 0);
            Scribe_Values.Look(ref phase, "phase", 0);
            Scribe_Values.Look(ref calmTicks, "calmTicks", 0);
            Scribe_Values.Look(ref bareUntil, "bareUntil", -1);
            Scribe_Values.Look(ref grazeUntil, "grazeUntil", -1);
            Scribe_Values.Look(ref grazedTicks, "grazedTicks", 0);
            Scribe_References.Look(ref grazing, "grazing");
        }
    }

    public class PitLeviathans : GameComponent
    {
        public List<PitLeviathanRecord> records = new List<PitLeviathanRecord>();
        public List<string> barServed = new List<string>();        // PitLeviathanDishes: "bar id:leviathan", served once
        public List<string> hunts = new List<string>();            // A HUNTER OF THE DEEP (PitSlayer.cs): "colonist id:leviathan", each slaying's slayer
        public List<string> masterStock = new List<string>();
        public List<string> loreRead = new List<string>();         // LORE NOTES (PitLoreNotes.cs): "summoning key:pages read"      // THE STOCK POT THAT NEVER EMPTIES (PitDeepBowl.cs): leviathan keys, in the order their bones went in
        public PitLeviathans(Game g) { }
        public static PitLeviathans Get { get { return Current.Game == null ? null : Current.Game.GetComponent<PitLeviathans>(); } }

        public static PitLeviathanRecord Rec(string key)
        {
            PitLeviathans g = Get;
            if (g == null) return null;
            if (g.records == null) g.records = new List<PitLeviathanRecord>();
            for (int i = 0; i < g.records.Count; i++) if (g.records[i] != null && g.records[i].key == key) return g.records[i];
            PitLeviathanRecord r = new PitLeviathanRecord();
            r.key = key;
            g.records.Add(r);
            return r;
        }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref records, "osPitLeviathans", LookMode.Deep);
            Scribe_Collections.Look(ref barServed, "osPitLeviathanBarServed", LookMode.Value);
            Scribe_Collections.Look(ref hunts, "osPitLeviathanHunts", LookMode.Value);
            Scribe_Collections.Look(ref masterStock, "osPitLeviathanMasterStock", LookMode.Value);
            Scribe_Collections.Look(ref loreRead, "osPitLeviathanLoreRead", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && records == null) records = new List<PitLeviathanRecord>();
            if (Scribe.mode == LoadSaveMode.PostLoadInit && barServed == null) barServed = new List<string>();
            if (Scribe.mode == LoadSaveMode.PostLoadInit && hunts == null) hunts = new List<string>();
            if (Scribe.mode == LoadSaveMode.PostLoadInit && masterStock == null) masterStock = new List<string>();
            if (Scribe.mode == LoadSaveMode.PostLoadInit && loreRead == null) loreRead = new List<string>();
        }
    }

    // A warning drawn on the floor.
    public class PitLeviathanMark
    {
        public const int Ring = 0, Disc = 1, Lane = 2;
        public int kind, start, fire;
        public Vector3 a, b;
        public float r;
        public Color color;
    }

    public abstract class PitLeviathan
    {
        public const float DriveOffAt = 0f, EnrageAt = 0.5f, LastStandAt = 0.25f, LastStandGap = 0.6f, LeviathanHealth = 12f, SummonedHealth = 18f, RoarR = 6.5f;
        public const int RoarWarn = 150;
        public virtual bool Summoned { get { return false; } }       // THE SUMMONED: called on purpose, and stronger for it
        // ITS OWN FIGHT (15 Dec, the Cantor's bullet hell): the framework keeps its health, phases and death, but adds none
        // of its own blows (no roar shockwave, brood, desperation, signature, opening, volley or surge)
        public virtual bool OwnFight { get { return false; } }
        public virtual float Health { get { return Summoned ? SummonedHealth : LeviathanHealth; } }   // its body size's health scale
        public static float HealthOf(string fishDefName)
        {
            for (int i = 0; i < All.Count; i++) if (All[i].Fish == fishDefName) return All[i].Health;
            return LeviathanHealth;
        }
        public const int GraceTicks = 2500, OmenTicks = 2500;
        public static readonly List<PitLeviathan> All = new List<PitLeviathan> { new LanternThief(), new GrottoBull(), new Ironfoot(), new AmberSleeper(), new WreckBorer(), new LashViper(), new SteepleCrab(), new OldJaw(), new Listener(), new ZodiacRay(), new TheOther(), new Hoardmother(), new Stormwing(), new Cantor(), new Lightcatcher(), new PitchWyrm(), new Smasher(), new Shroud(), new Vesper(), new Clearblood(), new Fleeceworm(), new Skygazer(), new Barrenmaker(), new CinderIguana(), new Chainmother(), new Quern(), new Glory(), new Undertaker(), new Fourlegs(), new Widower(), new Tongue(), new Groundskeeper(), new Skyhorn(), new Sounder(), new RoadMother(), new Bloodletter(), new Shusher(), new Midnight(), new OldBlue(), new LastExpress(), new OldLight(), new Knell(), new Showcase(), new OldSoak(), new HighDiver(), new LeadingLady(), new PaintedMare(), new OrchardFather(), new Chaperone(), new Mourner(), new Bishop(), new Glazier(), new Swallow(), new Unclaimed(), new Firmament(), new OldBogey(), new ReturnToSender() };

        public abstract string Key { get; }          // the record's key
        public abstract string Biome { get; }        // PitBiomes key of the one layer it lives on
        public abstract string Fish { get; }         // its Fish_Pit_ item
        public abstract string Name { get; }         // "the Lantern Thief"

        public static bool Is(string fishDefName)
        {
            for (int i = 0; i < All.Count; i++) if (All[i].Fish == fishDefName) return true;
            return false;
        }
        public static PitLeviathan Of(Pawn p)
        {
            if (p == null || p.def == null) return null;
            FishInfo fi = FishKinds.OfRace(p.def);
            if (fi == null || fi.fish == null) return null;
            for (int i = 0; i < All.Count; i++) if (All[i].Fish == fi.fish.defName) return All[i];
            return null;
        }

        public virtual void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m) { }
        public virtual void Present(Map map, PitLeviathanRecord r, PitLeviathanMap m) { }
        public virtual void EveryTick(Map map, PitLeviathanRecord r, PitLeviathanMap m) { }
        public virtual void Slain(Map map, PitLeviathanRecord r, Corpse body) { }
        // ITS SIGNATURE (14 Dec): one attack of its own, on top of its moves, once it is fighting (provoked or enraged):
        // every SigGap ticks (SigGap2 enraged, SigGap3 at its last stand), through PitLeviathanMap's strikes
        public virtual void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase) { }
        public const int SigGap = 900, SigGap2 = 650, SigGap3 = 420;
        // THE OPENING (14 Dec): OpenDelay ticks after each signature it is spent for OpenTicks (OpenEnraged enraged,
        // OpenLast at its last stand): OS_PitLeviathanSpent (blows hurt it half as much again, it moves slowly and bites
        // softly), and it begins no move of its own until it has gathered itself
        public const string SpentHediff = "OS_PitLeviathanSpent";
        public const int OpenDelay = 210, OpenTicks = 300, OpenEnraged = 240, OpenLast = 180;

        // ITS BROOD (14 Dec): at each turn (enraged, last stand) it calls, and the biggest of its layer's own creatures come
        // out of the water round it to fight beside it, manhunting: BroodCount (BroodLast at its last stand), one more for
        // each diver past the second, at most BroodMax. Two kinds at most, the two biggest on the layer's roster that are not
        // leviathans; the call is its own (BroodCall)
        public const int BroodCount = 2, BroodLast = 3, BroodMax = 6;
        public virtual string BroodCall { get { return "calls, and the layer's own creatures come out of the water to fight beside it"; } }

        // ---- shared helpers
        public static float Hp(Pawn p) { return p == null || p.health == null ? 0f : p.health.summaryHealth.SummaryHealthPercent; }
        public static bool Enraged(PitLeviathanRecord r) { return r.pawn != null && Hp(r.pawn) < EnrageAt; }

        public Pawn Spawn(Map map, PitLeviathanRecord r)
        {
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(Fish);
            FishInfo info = fish == null ? null : FishKinds.OfFish(fish);
            if (info == null || info.kind == null) return null;
            CesspitLife life = map.GetComponent<CesspitLife>();
            IntVec3 at;
            if (life == null || !life.SpotFor(out at)) return null;
            IntVec3 edge;
            if (EdgeSpot(map, at, out edge)) at = edge;
            Pawn p = PawnGenerator.GeneratePawn(info.kind, null);
            if (p == null) return null;
            GenSpawn.Spawn(p, at, map, Rot4.Random);
            Give(p, "OS_PitLeviathanHide");
            if (r.drivenOff > 0) { Give(p, "OS_PitLeviathanScarred"); r.scarred = true; }
            r.pawn = p; r.state = PitLeviathanRecord.Here; r.comeTick = Find.TickManager.TicksGame; r.metTimes++;
            r.provoked = false; r.lastHp = 1f; r.move = 0; r.moveFire = -1; r.nextMove = Find.TickManager.TicksGame + 900; r.darkTicks = 0;
            r.inside = null; r.insideSince = -1; r.warned = 0; r.calmTicks = 0; r.phase = 1;
            r.bareUntil = -1; r.grazeUntil = -1; r.grazedTicks = 0; r.grazing = null;
            return p;
        }

        // an open cell out of sight near the layer's edge, if there is one; else the given cell
        static bool EdgeSpot(Map map, IntVec3 near, out IntVec3 at)
        {
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            IntVec3 found;
            bool ok = CellFinder.TryFindRandomEdgeCellWith(delegate(IntVec3 c)
            {
                if (!c.Standable(map) || c.Fogged(map)) return false;
                for (int i = 0; i < ours.Count; i++) if (ours[i].Position.InHorDistOf(c, 18f)) return false;
                return true;
            }, map, 0f, out found);
            at = ok ? found : near;
            return ok;
        }

        public static void Give(Pawn p, string hediff)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(hediff);
            if (h != null && p.health != null && !p.health.hediffSet.HasHediff(h)) p.health.AddHediff(h);
        }

        public static bool Ours(Pawn p) { return p != null && p.Spawned && !p.Dead && (p.Faction == Faction.OfPlayer || p.HostFaction == Faction.OfPlayer) && p.RaceProps.Humanlike; }

        // Go away: to the edge, then gone.
        public static void Leave(PitLeviathanRecord r, bool flee)
        {
            if (r.pawn == null || !r.pawn.Spawned) return;
            if (r.provoked || r.phase >= 2 || Hp(r.pawn) < 0.999f) return;      // hurt, or fighting: it does not leave now
            Map map = r.pawn.Map;
            IntVec3 edge;
            if (CellFinder.TryFindRandomEdgeCellWith(delegate(IntVec3 c) { return c.Standable(map); }, map, 0f, out edge))
            {
                if (r.pawn.mindState != null && r.pawn.mindState.mentalStateHandler != null && r.pawn.InMentalState) r.pawn.mindState.mentalStateHandler.Reset();
                Job j = JobMaker.MakeJob(JobDefOf.Goto, edge);
                j.locomotionUrgency = flee ? LocomotionUrgency.Sprint : LocomotionUrgency.Walk;
                r.pawn.jobs.StartJob(j, JobCondition.InterruptForced);
                r.moveA = edge.ToVector3Shifted();
            }
            r.state = flee ? PitLeviathanRecord.Fleeing : PitLeviathanRecord.Leaving;
            r.moveEnd = Find.TickManager.TicksGame + 2500;
            r.move = 0; r.moveFire = -1;
            DropLure(r);
        }

        public static void DropLure(PitLeviathanRecord r)
        {
            if (r.lure != null && !r.lure.Destroyed) r.lure.Destroy();
            r.lure = null;
        }

        public static void Spit(PitLeviathanRecord r, bool digested)
        {
            Pawn v = r.inside;
            r.inside = null; r.insideSince = -1;
            if (v == null || v.Dead || !v.Spawned) return;
            Map map = v.Map;
            IntVec3 to = v.Position;
            for (int i = 0; i < 20; i++)
            {
                IntVec3 c = v.Position + GenRadial.RadialPattern[Rand.RangeInclusive(8, 36)];
                if (c.InBounds(map) && c.Standable(map)) { to = c; break; }
            }
            v.Position = to; v.Notify_Teleported(true, true);
            FleckMaker.ThrowDustPuffThick(to.ToVector3Shifted(), map, 2f, new Color(0.3f, 0.34f, 0.4f));
            MoteMaker.ThrowText(v.DrawPos + new Vector3(0f, 0f, 0.6f), map, digested ? "spat out, half digested" : "spat out!", 3.5f);
            Messages.Message(v.LabelShort + (digested ? " has been spat out, half digested, slimed and burnt and alive." : " has been spat out: it could not keep them down while it was being hurt like that."), new LookTargets(v), MessageTypeDefOf.NeutralEvent, false);
        }
    }

    public class LanternThief : PitLeviathan
    {
        public override string Key { get { return "LanternThief"; } }
        public override string Biome { get { return "Dark"; } }
        public override string Fish { get { return "Fish_Pit_LanternThief"; } }
        public override string Name { get { return "the Lantern Thief"; } }
        public override string BroodCall { get { return "its light flickers in a pattern, and the things of the pressing dark swim up into it"; } }

        // JAWS IN THE DARK: a mouth opens under up to three divers at once (four at its last stand), in blue
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            List<Pawn> ds = m.Divers(p, 30f);
            int n = Mathf.Min(ds.Count, phase >= 3 ? 4 : 3);
            int warn = phase >= 3 ? 80 : phase >= 2 ? 100 : 120;
            for (int i = 0; i < n; i++) m.Disc(p, ds[i].DrawPos, 2.2f, warn + i * 25, DamageDefOf.Bite, 14, 22, 60, new Color(0.35f, 0.6f, 1f));
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*mouths open in the dark*", new Color(0.35f, 0.6f, 1f), 3.5f);
        }

        public const float OmenGlare = 40f, LightGlare = 0.5f, DarkFade = 2f;
        public const int LightsMost = 3, LoseAfter = 2500;
        public const float StalkNear = 9f, StalkFar = 13f;
        public const int LureTicks = 720, GulpWarn = 150, SnuffWarn = 130, SpitAfterTicks = 1500;
        public const float LureReach = 22f, LureGulp = 5f, LureChance = 0.3f, GulpLen = 15f, GulpHalf = 1.3f, SnuffR = 6.5f, SpitAfterHurt = 0.07f;
        public const int MoveGap = 780, MoveGapEnraged = 450;
        const int MoveLure = 1, MoveGulp = 2, MoveSnuff = 3, MoveDash = 4;
        static readonly Color Blue = new Color(0.45f, 0.75f, 1f), Red = new Color(1f, 0.35f, 0.3f);

        static int Lamps(Map map)
        {
            int n = 0;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++) if (PitDiverLamp.Lit(ours[i]) && !PitLeviathanDishes.ThiefsEyes(ours[i])) n++;
            return n;
        }
        static int Lights(Map map)
        {
            int n = 0;
            List<Building> b = map.listerBuildings.allBuildingsColonist;
            for (int i = 0; i < b.Count && n < LightsMost; i++)
            {
                CompGlower g = b[i].GetComp<CompGlower>();
                if (g != null && g.Glows) n++;
            }
            return n;
        }
        static Pawn Brightest(Map map, Vector3 from)
        {
            Pawn best = null; float bd = 9999f;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                if (!PitDiverLamp.Lit(ours[i]) || ours[i].Dead || PitLeviathanDishes.ThiefsEyes(ours[i])) continue;
                float d = (ours[i].DrawPos - from).magnitude;
                if (d < bd) { bd = d; best = ours[i]; }
            }
            return best;
        }
        static Pawn Nearest(Map map, Vector3 from, Pawn not)
        {
            Pawn best = null; float bd = 9999f;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                if (ours[i] == not || ours[i].Dead || ours[i].Downed || PitLeviathanDishes.ThiefsEyes(ours[i])) continue;
                float d = (ours[i].DrawPos - from).magnitude;
                if (d < bd) { bd = d; best = ours[i]; }
            }
            return best;
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                float add = Lamps(map) + Lights(map) * LightGlare;
                r.build = add > 0f ? r.build + add : Mathf.Max(0f, r.build - DarkFade);
                float mark = r.drivenOff > 0 ? OmenGlare * 0.5f : OmenGlare;
                if (r.build < mark || now - m.visitStart < GraceTicks) return;
                // the omen: a blue light far off in the dark that is not yours
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                IntVec3 at;
                CesspitLife life = map.GetComponent<CesspitLife>();
                ThingDef ld = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitLanternLureLight");
                if (ld != null && life != null && life.SpotFor(out at)) r.omenLight = GenSpawn.Spawn(ld, at, map);
                Messages.Message("Far off in the pressing dark there is a light that is not yours: small, and blue, and still. The layer's creatures have gone quiet. Something has seen your lamps." + (r.drivenOff > 0 ? " It has seen them before." : " Put them out, and it may lose you."),
                    r.omenLight != null ? new LookTargets(r.omenLight) : LookTargets.Invalid, MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            if (r.state == PitLeviathanRecord.Omen)
            {
                float add = Lamps(map) + Lights(map) * LightGlare;
                r.build = add > 0f ? r.build + add : Mathf.Max(0f, r.build - DarkFade);
                if (now - r.omenTick < OmenTicks) return;
                if (r.omenLight != null && !r.omenLight.Destroyed) r.omenLight.Destroy();
                r.omenLight = null;
                if (r.build < OmenGlare / 3f)
                {
                    r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                    Messages.Message("The blue light far off in the dark has gone out. Whatever it was has lost you.", MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
                Pawn p = Spawn(map, r);
                if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                r.build = 0f;
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Lantern Thief returns" : "The Lantern Thief",
                    (r.scarred
                        ? "The blue light is back, and under it the mouth, scarred where your divers hurt it. It has not forgotten the taste of your lamps. This time it will not be driven off.\n\n"
                        : "A gulper the size of a whale, nearly all mouth, black on black, with one blue light on a long rod over its jaws. It eats lights, and what carries them.\n\n")
                    + "It stalks the brightest lamp from the edge of the light. If every lamp on the layer stays dark for an hour, it loses you and goes. Hurt it, or let it strike, and it fights.\n\n"
                    + "Watch the floor. A lane means it is about to lunge down it and swallow the first person in it whole (hurt it enough and it spits them out). A closing circle means every lamp in it is about to go out. When its own light swings out beside it, keep your people away from it.",
                    LetterDefOf.ThreatBig, new LookTargets(p));
            }
        }

        public override void Present(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            float hp = Hp(p);
            if (hp < r.lastHp - 0.0005f && !r.provoked) Provoke(r, "hurt");
            if (r.inside != null && r.insideSince >= 0 && r.insideHp - hp >= SpitAfterHurt) Spit(r, false);
            r.lastHp = hp;
            if (r.state == PitLeviathanRecord.Fleeing || r.state == PitLeviathanRecord.Leaving)
            {
                if (r.inside != null) Spit(r, r.state == PitLeviathanRecord.Leaving);
                if (p.Position.InHorDistOf(r.moveA.ToIntVec3(), 3f) || now > r.moveEnd)
                {
                    bool fled = r.state == PitLeviathanRecord.Fleeing;
                    p.Destroy();
                    r.pawn = null; r.lastLeft = now;
                    r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                    if (fled)
                    {
                        r.drivenOff++;
                        Find.LetterStack.ReceiveLetter("The Lantern Thief is driven off", "It has gone back into the pressing dark, trailing ink and its light guttering. It is badly hurt, and it will remember. The next time it sees your lamps it will come back, and it will not leave again.", LetterDefOf.PositiveEvent);
                    }
                    else Messages.Message("The Lantern Thief has lost your lights and gone back into the dark.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            // lost in the dark?
            if (!r.provoked)
            {
                if (Lamps(map) == 0) r.darkTicks += 30; else r.darkTicks = 0;
                if (r.darkTicks > LoseAfter) { Leave(r, false); return; }
            }
            if (r.move != 0) return;           // a move is under way (EveryTick runs it)
            Pawn target = Brightest(map, p.DrawPos);
            if (target == null && r.provoked) target = Nearest(map, p.DrawPos, r.inside);
            if (target == null) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (!r.provoked && r.inside == null)
            {
                // stalk, out at the edge of the light
                if ((dist > StalkFar || dist < StalkNear - 2f) && (p.CurJob == null || p.CurJobDef != JobDefOf.Goto || now % 300 < 30))
                {
                    Vector3 dir = (p.DrawPos - target.DrawPos); dir.y = 0f;
                    if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
                    IntVec3 want = (target.DrawPos + dir.normalized * ((StalkNear + StalkFar) * 0.5f)).ToIntVec3();
                    if (want.InBounds(map) && want.Standable(map) && p.CanReach(want, PathEndMode.OnCell, Danger.Deadly))
                    {
                        Job j = JobMaker.MakeJob(JobDefOf.Goto, want);
                        j.locomotionUrgency = LocomotionUrgency.Walk;
                        p.jobs.StartJob(j, JobCondition.InterruptForced);
                    }
                }
            }
            if (now < r.nextMove || dist > 24f) return;
            // choose a move
            bool rage = Enraged(r);
            float roll = Rand.Value;
            if (r.inside == null && (roll < 0.45f || r.provoked && roll < 0.6f) && dist < GulpLen + 2f) StartGulp(map, r, target);
            else if (roll < 0.75f && Lamps(map) > 0) StartSnuff(map, r, target);
            else if (r.lure == null) StartLure(map, r);
            else StartGulp(map, r, target);
            r.nextMove = now + (rage ? MoveGapEnraged : MoveGap) + Rand.Range(0, 240);
        }

        static void Provoke(PitLeviathanRecord r, string why)
        {
            if (r.provoked || r.pawn == null) return;
            r.provoked = true;
            Pawn p = r.pawn;
            if (p.mindState != null && p.mindState.mentalStateHandler != null)
                p.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, transitionSilently: true);
            if (p.Spawned)
            {
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.5f), p.Map, "*the light turns red*", Red, 4f);
                Messages.Message("The Lantern Thief's light has turned red. It is not stalking any more.", new LookTargets(p), MessageTypeDefOf.ThreatBig, false);
            }
        }

        void StartGulp(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 from = p.DrawPos; from.y = 0f;
            Vector3 dir = target.DrawPos - from; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) return;
            dir.Normalize();
            float len = Mathf.Max(GulpLen, (target.DrawPos - from).magnitude + 3f);
            r.move = MoveGulp;
            int warn = Enraged(r) ? GulpWarn * 3 / 5 : GulpWarn;
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = from; r.moveB = from + dir * len;
            p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
            p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Lane, r.moveA, r.moveB, GulpHalf, r.moveFire, r.provoked ? Red : Blue);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.4f), map, "*its jaws open*", 3f);
        }

        void StartSnuff(Map map, PitLeviathanRecord r, Pawn target)
        {
            r.move = MoveSnuff;
            int warn = Enraged(r) ? SnuffWarn * 3 / 5 : SnuffWarn;
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = target.DrawPos; r.moveA.y = 0f;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Disc, r.moveA, r.moveA, SnuffR, r.moveFire, new Color(0.25f, 0.3f, 0.55f));
            MoteMaker.ThrowText(r.pawn.DrawPos + new Vector3(0f, 0f, 1.4f), map, "*the dark leans in*", 3f);
        }

        void StartLure(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            ThingDef ld = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitLanternLureLight");
            if (ld == null) return;
            IntVec3 at = IntVec3.Invalid;
            for (int i = 0; i < 20; i++)
            {
                IntVec3 c = (p.DrawPos + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(4f, 7f)).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) { at = c; break; }
            }
            if (!at.IsValid) return;
            r.lure = GenSpawn.Spawn(ld, at, map);
            r.move = MoveLure;
            r.moveFire = Find.TickManager.TicksGame + LureTicks;
            r.moveA = at.ToVector3Shifted();
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Ring, r.moveA, r.moveA, LureGulp, r.moveFire, Blue);
            MoteMaker.ThrowText(r.moveA + new Vector3(0f, 0f, 0.6f), map, "*a light swings out*", Blue, 3.5f);
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn c = ours[i];
                if (c.Drafted || c.Downed || c.InMentalState || !c.Awake() || PitLeviathanDishes.ThiefsEyes(c) || (c.DrawPos - r.moveA).magnitude > LureReach || !Rand.Chance(LureChance)) continue;
                if (!c.CanReach(at, PathEndMode.Touch, Danger.Deadly)) continue;
                Job j = JobMaker.MakeJob(JobDefOf.Goto, at);
                j.expiryInterval = LureTicks;
                c.jobs.StartJob(j, JobCondition.InterruptForced);
                MoteMaker.ThrowText(c.DrawPos + new Vector3(0f, 0f, 0.5f), map, "walking towards the light", Blue, 3.5f);
                Messages.Message(c.LabelShort + " is walking towards the blue light. Draft them to stop them.", new LookTargets(c), MessageTypeDefOf.ThreatSmall, false);
            }
        }

        public override void EveryTick(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            // the swallowed are held in it
            if (r.inside != null)
            {
                Pawn v = r.inside;
                if (v.Dead || !v.Spawned || v.Map != map) { r.inside = null; r.insideSince = -1; }
                else
                {
                    if (v.Position != p.Position) { v.Position = p.Position; v.Notify_Teleported(false, false); }
                    if (now % 60 == 0 && v.stances != null && v.stances.stunner != null) v.stances.stunner.StunFor(75, p, false, false, false);
                    if ((now - r.insideSince) % 120 == 0 && now > r.insideSince)
                        v.TakeDamage(new DamageInfo(DamageDefOf.Burn, Rand.Range(2, 4), 0f, -1f, p));
                    if (now - r.insideSince > SpitAfterTicks) Spit(r, true);
                }
            }
            if (r.move == 0) return;
            if (r.move == MoveLure)
            {
                // whoever comes near it is gulped at once
                if (r.lure != null && now % 15 == 0)
                {
                    List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                    for (int i = 0; i < ours.Count; i++)
                        if (ours[i] != r.inside && !PitLeviathanDishes.ThiefsEyes(ours[i]) && (ours[i].DrawPos - r.moveA).magnitude < LureGulp && r.inside == null)
                        {
                            DropLure(r); r.move = 0;
                            StartGulp(map, r, ours[i]);
                            return;
                        }
                }
                if (now >= r.moveFire) { DropLure(r); r.move = 0; }
                return;
            }
            if (now < r.moveFire) return;
            if (r.move == MoveSnuff)
            {
                r.move = 0;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                int got = 0;
                for (int i = 0; i < ours.Count; i++)
                {
                    Pawn c = ours[i];
                    Vector3 d = c.DrawPos - r.moveA; d.y = 0f;
                    if (d.magnitude > SnuffR) continue;
                    if (PitDiverLamp.Lit(c)) { PitDiverLamp.PutOut(c); got++; }
                    Give(c, "OS_PitDazzled");
                    MoteMaker.ThrowText(c.DrawPos + new Vector3(0f, 0f, 0.5f), map, "*dazzled*", 2.5f);
                }
                for (int i = 0; i < 6; i++) FleckMaker.ThrowLightningGlow(r.moveA + Vector3Utility.FromAngleFlat(i * 60f) * 2f, map, 1.5f);
                if (got > 0) Messages.Message("The dark closed over " + got + (got == 1 ? " lamp" : " lamps") + " and put " + (got == 1 ? "it" : "them") + " out.", new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
                return;
            }
            if (r.move == MoveGulp)
            {
                r.move = MoveDash; r.moveEnd = now; r.moveFire = now;
                if (p.jobs != null) p.jobs.StopAll();
            }
            if (r.move == MoveDash)
            {
                // the lunge: down the lane a cell every other tick
                float len = (r.moveB - r.moveA).magnitude;
                float done = (now - r.moveEnd) * 0.5f;
                if (done > len) { r.move = 0; return; }
                if ((now - r.moveEnd) % 2 != 0) return;
                Vector3 dir = (r.moveB - r.moveA) / Mathf.Max(0.01f, len);
                IntVec3 c = (r.moveA + dir * done).ToIntVec3();
                if (!c.InBounds(map) || !c.Walkable(map)) { r.move = 0; return; }
                if (p.Position != c) { p.Position = c; p.Notify_Teleported(false, false); }
                p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
                if ((now - r.moveEnd) % 6 == 0) FleckMaker.ThrowDustPuffThick(p.DrawPos, map, 2.4f, new Color(0.12f, 0.14f, 0.2f));
                foreach (IntVec3 q in GenRadial.RadialCellsAround(c, GulpHalf + 0.5f, true))
                {
                    if (!q.InBounds(map)) continue;
                    List<Thing> here = q.GetThingList(map);
                    for (int i = here.Count - 1; i >= 0; i--)
                    {
                        Pawn v = here[i] as Pawn;
                        if (v == null || v == p || v == r.inside || v.Dead || m.Hit(v.thingIDNumber, now)) continue;
                        v.TakeDamage(new DamageInfo(DamageDefOf.Bite, Rand.Range(10, 18), 0.4f, -1f, p));
                        if (v.Dead || !v.Spawned) continue;
                        if (r.inside == null && v.RaceProps.Humanlike && !v.Downed && !PitLeviathanDishes.ThiefsEyes(v))
                        {
                            r.inside = v; r.insideSince = now; r.insideHp = Hp(p);
                            MoteMaker.ThrowText(v.DrawPos + new Vector3(0f, 0f, 0.6f), map, "swallowed!", Red, 4f);
                            Find.LetterStack.ReceiveLetter("Swallowed", v.LabelShort + " has been swallowed whole by the Lantern Thief. Hurt it, hard and fast, and it will spit them out; leave them and it will spit them out half digested, if they last that long.", LetterDefOf.ThreatBig, new LookTargets(p));
                            if (!r.provoked) Provoke(r, "struck");
                        }
                    }
                }
            }
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            ThingDef ld = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitLanternLure");
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing lure = null;
            if (ld != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(ld);
                lure = ld.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (lure == null || !GenPlace.TryPlaceThing(lure, at, map, ThingPlaceMode.Near)) lure = null;
            }
            Find.LetterStack.ReceiveLetter("The Lantern Thief is dead",
                "The light on its rod has gone out at last, and the pressing dark is only dark again. It was nearly all mouth: there is a great deal of it to carve, and nobody has ever cooked any.\n\n"
                + (lure != null ? "Its lure came away whole, still burning blue. It needs no fuel and it will never go out: a lamp to set wherever you like. At a sushi bar it draws diners in after dark, as it drew your divers." : "Its lure was lost.")
                + "\n\nIts meat makes dishes found nowhere else, at either sushi counter, for a practised cook.",
                LetterDefOf.PositiveEvent, lure != null ? new LookTargets(lure) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
        }
    }

    public class GrottoBull : PitLeviathan
    {
        public override string Key { get { return "GrottoBull"; } }
        public override string Biome { get { return "Ice"; } }
        public override string Fish { get { return "Fish_Pit_GrottoBull"; } }
        public override string Name { get { return "the Grotto Bull"; } }
        public override string BroodCall { get { return "bellows down the grotto, and the ice-things come out of the cracks at the sound"; } }

        // AVALANCHE: it slams the grotto wall and the icicles come down round every diver near it, staggered
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            List<Pawn> ds = m.Divers(p, 26f);
            int per = phase >= 3 ? 8 : phase >= 2 ? 6 : 5;
            for (int d = 0; d < ds.Count && d < 4; d++)
                for (int i = 0; i < per; i++)
                {
                    Vector3 at = ds[d].DrawPos + (i == 0 ? Vector3.zero : Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1.5f, 5.5f));
                    m.Blow(PitLeviathanMark.Disc, p, at, at, 1.4f, 0f, 120 + i * 12, DamageDefOf.Blunt, 8, 13, 40, 0.12f, new Color(0.75f, 0.9f, 1f), null);
                }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the icicles crack loose*", new Color(0.75f, 0.9f, 1f), 3.5f);
        }

        public const float OmenBuild = 14f, KillBuild = 3f, SalvageBuild = 2f, Fade = 0.1f;
        public const float WarnR = 12f, HaulNear = 13f, HaulFar = 17f;
        public const int WarnTicks = 240, WarnGap = 600, CalmFor = 2500;
        public const int ChargeWarn = 160, SlamWarn = 140, HaulWarn = 200, MoveGap = 720, MoveGapEnraged = 420;
        public const float ChargeLen = 14f, ChargeHalf = 1.4f, SlamR = 5.5f, HaulR = 3.2f;
        const int MoveWarn = 1, MoveCharge = 2, MoveSlam = 3, MoveHaul = 4, MoveRun = 5;
        static readonly Color Frost = new Color(0.65f, 0.85f, 1f), Red = new Color(1f, 0.35f, 0.3f), Slop = new Color(0.3f, 0.55f, 0.85f);

        // Something was taken from the ice grotto: a creature killed there, or a piece of it taken apart.
        public static void Taken(Map map, float amount)
        {
            if (map == null) return;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != "Ice") return;
            PitLeviathanRecord r = PitLeviathans.Rec("GrottoBull");
            if (r == null || r.slain > 0 || r.state == PitLeviathanRecord.Here) return;
            r.build += amount;
        }

        internal static Pawn Nearest(Map map, Vector3 from)
        {
            Pawn best = null; float bd = 9999f;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                if (ours[i].Dead || ours[i].Downed) continue;
                float d = (ours[i].DrawPos - from).magnitude;
                if (d < bd) { bd = d; best = ours[i]; }
            }
            return best;
        }

        static int Inside(Map map, Vector3 at, float rad)
        {
            int n = 0;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                if (ours[i].Dead || ours[i].Downed) continue;
                Vector3 d = ours[i].DrawPos - at; d.y = 0f;
                if (d.magnitude <= rad) n++;
            }
            return n;
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                r.build = Mathf.Max(0f, r.build - Fade);
                float mark = r.drivenOff > 0 ? OmenBuild * 0.5f : OmenBuild;
                if (r.build < mark || now - m.visitStart < GraceTicks) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count; i++) if (Rand.Chance(0.5f)) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 0.6f), map, "*the ice groans*", Frost, 3.5f);
                Messages.Message("The ice of the grotto groans, a long way off, and the water slops up over the floor as if something very heavy has moved under it. Something is coming under the ice for what has been taken from its grotto." + (r.drivenOff > 0 ? " It has come for it before." : " Take nothing more for an hour, and it may settle."),
                    MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            if (r.state == PitLeviathanRecord.Omen)
            {
                if (now - r.omenTick < OmenTicks) return;
                float mark = r.drivenOff > 0 ? OmenBuild * 0.5f : OmenBuild;
                if (r.drivenOff == 0 && r.build < mark + KillBuild && Rand.Chance(0.5f))
                {
                    r.state = PitLeviathanRecord.Asleep; r.build = mark * 0.5f;
                    Messages.Message("The ice has gone quiet. Whatever moved under it has settled, for now.", MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
                Pawn p = Spawn(map, r);
                if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                r.build = 0f;
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Grotto Bull returns" : "The Grotto Bull",
                    (r.scarred
                        ? "It has come up through the ice again, the scars your divers gave it white on its hide. It will not warn this time, and it will not be driven off.\n\n"
                        : "A bull walrus the size of a boat has hauled itself up out of the ice: tusks like spears of ice, frost in its bristles, and a bellow that shakes the pillars. The grotto is its, and you have been taking from it.\n\n")
                    + "It will come to the edge of your divers and warn them: a bellow, and a slam of its tusks on the ice, in a ring around it. Keep everyone outside the ring when the slam lands and it will not fight; leave it be for an hour and it goes back under. Stay inside, or hurt it, and it charges.\n\n"
                    + "Watch the floor. A lane means it is about to charge down it. A ring around it means it is about to slam the ice. Water slopping up under a diver means it is under the ice and coming up there.",
                    LetterDefOf.ThreatBig, new LookTargets(p));
                if (r.scarred) Provoke(r);
            }
        }

        public override void Present(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            float hp = Hp(p);
            if (hp < r.lastHp - 0.0005f && !r.provoked) Provoke(r);
            r.lastHp = hp;
            if (r.state == PitLeviathanRecord.Fleeing || r.state == PitLeviathanRecord.Leaving)
            {
                if (p.Position.InHorDistOf(r.moveA.ToIntVec3(), 3f) || now > r.moveEnd)
                {
                    bool fled = r.state == PitLeviathanRecord.Fleeing;
                    FleckMaker.ThrowDustPuffThick(p.DrawPos, map, 3f, Frost);
                    p.Destroy();
                    r.pawn = null; r.lastLeft = now;
                    r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                    if (fled)
                    {
                        r.drivenOff++;
                        Find.LetterStack.ReceiveLetter("The Grotto Bull is driven off", "It has gone down through the ice, bellowing, and left blood on the floor of its grotto. It is badly hurt, and it will remember. The next time it comes up for what is taken from it, it will not warn, and it will not leave again.", LetterDefOf.PositiveEvent);
                    }
                    else Messages.Message("The Grotto Bull has gone back under the ice. Your divers kept their distance, and it has its grotto back.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move != 0) return;
            Pawn target = Nearest(map, p.DrawPos);
            if (target == null) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (!r.provoked)
            {
                // kept back: it counts the time, and goes
                if (Inside(map, p.DrawPos, WarnR) == 0 && dist <= HaulFar + 4f) r.calmTicks += 30;     // only once it has hauled out by them
                if (r.calmTicks > CalmFor) { Leave(r, false); return; }
                // it comes to sit at the edge of them
                if ((dist > HaulFar || dist < HaulNear - 3f) && (p.CurJob == null || p.CurJobDef != JobDefOf.Goto || now % 300 < 30))
                {
                    Vector3 dir = p.DrawPos - target.DrawPos; dir.y = 0f;
                    if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
                    IntVec3 want = (target.DrawPos + dir.normalized * ((HaulNear + HaulFar) * 0.5f)).ToIntVec3();
                    if (want.InBounds(map) && want.Standable(map) && p.CanReach(want, PathEndMode.OnCell, Danger.Deadly))
                    {
                        Job j = JobMaker.MakeJob(JobDefOf.Goto, want);
                        j.locomotionUrgency = LocomotionUrgency.Walk;
                        p.jobs.StartJob(j, JobCondition.InterruptForced);
                    }
                }
                if (now >= r.nextMove && Inside(map, p.DrawPos, WarnR) > 0) StartWarn(map, r);
                return;
            }
            if (now < r.nextMove || dist > 26f) return;
            bool rage = Enraged(r);
            float roll = Rand.Value;
            if (dist < SlamR + 0.5f && roll < 0.6f) StartSlam(map, r);
            else if (roll < 0.55f || dist < ChargeLen + 2f && roll < 0.8f) StartCharge(map, r, target);
            else StartHaul(map, r, target);
            r.nextMove = now + (rage ? MoveGapEnraged : MoveGap) + Rand.Range(0, 240);
        }

        static void Provoke(PitLeviathanRecord r)
        {
            if (r.provoked || r.pawn == null) return;
            r.provoked = true;
            Pawn p = r.pawn;
            if (p.mindState != null && p.mindState.mentalStateHandler != null)
                p.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, transitionSilently: true);
            if (p.Spawned)
            {
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.6f), p.Map, "*it lowers its tusks*", Red, 4f);
                Messages.Message("The Grotto Bull has lowered its tusks. It is done warning.", new LookTargets(p), MessageTypeDefOf.ThreatBig, false);
            }
        }

        void StartWarn(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            r.move = MoveWarn;
            r.moveFire = Find.TickManager.TicksGame + WarnTicks;
            r.moveA = p.DrawPos; r.moveA.y = 0f;
            p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, WarnTicks + 30), JobCondition.InterruptForced);
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Ring, r.moveA, r.moveA, WarnR, r.moveFire, Frost);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.6f), map, "*BELLOWS*", Frost, 4f);
            if (r.warned == 0) Messages.Message("The Grotto Bull is warning your divers off: get everyone outside the ring before its tusks come down.", new LookTargets(p), MessageTypeDefOf.ThreatSmall, false);
        }

        void StartCharge(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 from = p.DrawPos; from.y = 0f;
            Vector3 dir = target.DrawPos - from; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) return;
            dir.Normalize();
            float len = Mathf.Max(ChargeLen, (target.DrawPos - from).magnitude + 3f);
            r.move = MoveCharge;
            int warn = Enraged(r) ? ChargeWarn * 3 / 5 : ChargeWarn;
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = from; r.moveB = from + dir * len;
            p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
            p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Lane, r.moveA, r.moveB, ChargeHalf, r.moveFire, Red);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.5f), map, "*it paws the ice*", 3f);
        }

        void StartSlam(Map map, PitLeviathanRecord r)
        {
            r.move = MoveSlam;
            int warn = Enraged(r) ? SlamWarn * 3 / 5 : SlamWarn;
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = r.pawn.DrawPos; r.moveA.y = 0f;
            r.pawn.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Ring, r.moveA, r.moveA, SlamR, r.moveFire, Frost);
            MoteMaker.ThrowText(r.pawn.DrawPos + new Vector3(0f, 0f, 1.5f), map, "*it rears up*", 3f);
        }

        void StartHaul(Map map, PitLeviathanRecord r, Pawn target)
        {
            r.move = MoveHaul;
            int warn = Enraged(r) ? HaulWarn * 3 / 5 : HaulWarn;
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = target.DrawPos; r.moveA.y = 0f;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Disc, r.moveA, r.moveA, HaulR, r.moveFire, Slop);
            FleckMaker.ThrowDustPuffThick(r.pawn.DrawPos, map, 3f, Frost);
            MoteMaker.ThrowText(r.pawn.DrawPos + new Vector3(0f, 0f, 1.5f), map, "*it goes under the ice*", Frost, 3.5f);
            MoteMaker.ThrowText(r.moveA + new Vector3(0f, 0f, 0.6f), map, "*the water slops over*", Slop, 3.5f);
            r.pawn.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
        }

        // Knocked flat (a stun) and hurt; the ice slam chills as well.
        internal static void Knock(Pawn v, Pawn by, DamageDef how, int dmin, int dmax, int stun, float chill)
        {
            v.TakeDamage(new DamageInfo(how, Rand.Range(dmin, dmax), 0.3f, -1f, by));
            if (v.Dead || !v.Spawned) return;
            if (v.stances != null && v.stances.stunner != null) v.stances.stunner.StunFor(stun, by, false, false, false);
            if (chill > 0f) HealthUtility.AdjustSeverity(v, HediffDefOf.Hypothermia, chill);
        }

        public override void EveryTick(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            if (r.move == 0 || now < r.moveFire && r.move != MoveRun) return;
            if (r.move == MoveWarn)
            {
                r.move = 0;
                for (int i = 0; i < 8; i++) FleckMaker.ThrowDustPuffThick(r.moveA + Vector3Utility.FromAngleFlat(i * 45f) * 2.5f, map, 1.6f, Frost);
                int still = Inside(map, r.moveA, WarnR);
                if (still == 0)
                {
                    MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.6f), map, "*it snorts, and settles*", Frost, 3.5f);
                    r.nextMove = now + WarnGap;
                    return;
                }
                r.warned++;
                if (r.warned >= 2) { Provoke(r); r.nextMove = now + 240; return; }
                Messages.Message("The Grotto Bull's tusks have come down on the ice. " + still + (still == 1 ? " diver is" : " divers are") + " still inside the ring. It will not warn again.", new LookTargets(p), MessageTypeDefOf.ThreatSmall, false);
                r.nextMove = now + WarnGap;
                return;
            }
            if (r.move == MoveSlam)
            {
                r.move = 0;
                for (int i = 0; i < 10; i++) FleckMaker.ThrowDustPuffThick(r.moveA + Vector3Utility.FromAngleFlat(i * 36f) * SlamR * 0.7f, map, 2f, Frost);
                foreach (Pawn v in Victims(map, r.moveA, SlamR, p)) Knock(v, p, DamageDefOf.Blunt, 6, 11, 150, 0.08f);
                return;
            }
            if (r.move == MoveHaul)
            {
                r.move = 0;
                IntVec3 c = r.moveA.ToIntVec3();
                if (!c.InBounds(map) || !c.Standable(map)) c = CellFinder.StandableCellNear(c, map, 4f);
                if (c.IsValid) { p.Position = c; p.Notify_Teleported(true, true); }
                for (int i = 0; i < 8; i++) FleckMaker.ThrowDustPuffThick(r.moveA + Vector3Utility.FromAngleFlat(i * 45f) * 1.6f, map, 2.2f, Slop);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.6f), map, "*it bursts up through the ice*", Frost, 3.5f);
                foreach (Pawn v in Victims(map, r.moveA, HaulR, p)) Knock(v, p, DamageDefOf.Blunt, 12, 19, 180, 0.04f);
                return;
            }
            if (r.move == MoveCharge)
            {
                r.move = MoveRun; r.moveEnd = now;
                if (p.jobs != null) p.jobs.StopAll();
            }
            if (r.move == MoveRun)
            {
                float len = (r.moveB - r.moveA).magnitude;
                float done = (now - r.moveEnd) * 0.5f;
                if (done > len) { r.move = 0; return; }
                if ((now - r.moveEnd) % 2 != 0) return;
                Vector3 dir = (r.moveB - r.moveA) / Mathf.Max(0.01f, len);
                IntVec3 c = (r.moveA + dir * done).ToIntVec3();
                if (!c.InBounds(map) || !c.Walkable(map)) { r.move = 0; return; }
                if (p.Position != c) { p.Position = c; p.Notify_Teleported(false, false); }
                p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
                if ((now - r.moveEnd) % 6 == 0) FleckMaker.ThrowDustPuffThick(p.DrawPos, map, 2.2f, Frost);
                foreach (IntVec3 q in GenRadial.RadialCellsAround(c, ChargeHalf + 0.5f, true))
                {
                    if (!q.InBounds(map)) continue;
                    List<Thing> here = q.GetThingList(map);
                    for (int i = here.Count - 1; i >= 0; i--)
                    {
                        Pawn v = here[i] as Pawn;
                        if (v == null || v == p || v.Dead || m.Hit(v.thingIDNumber, now)) continue;
                        Knock(v, p, DamageDefOf.Stab, 11, 19, 120, 0f);
                    }
                }
            }
        }

        internal static List<Pawn> Victims(Map map, Vector3 at, float rad, Pawn not)
        {
            List<Pawn> got = new List<Pawn>();
            foreach (IntVec3 q in GenRadial.RadialCellsAround(at.ToIntVec3(), rad, true))
            {
                if (!q.InBounds(map)) continue;
                List<Thing> here = q.GetThingList(map);
                for (int i = 0; i < here.Count; i++)
                {
                    Pawn v = here[i] as Pawn;
                    if (v != null && v != not && !(v is CantorPart) && !v.Dead && !got.Contains(v)) got.Add(v);
                }
            }
            return got;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitGrottoTusks");
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing tusks = null;
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                tusks = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (tusks == null || !GenPlace.TryPlaceThing(tusks, at, map, ThingPlaceMode.Near)) tusks = null;
            }
            Find.LetterStack.ReceiveLetter("The Grotto Bull is dead",
                "It has gone down on the ice of its own grotto, and the pillars have stopped shaking. There is more of it than anyone could eat in a winter: hide, and a hand's depth of blubber, and dark red meat that has never been cooked by anyone.\n\n"
                + (tusks != null ? "Its tusks came away whole, as long as a man is tall and white as the ice. Set them up somewhere they will be seen." : "Its tusks were lost.")
                + "\n\nIts meat makes dishes found nowhere else, at either sushi counter, for a practised cook.",
                LetterDefOf.PositiveEvent, tusks != null ? new LookTargets(tusks) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
        }
    }

    public class Ironfoot : PitLeviathan
    {
        public override string Key { get { return "Ironfoot"; } }
        public override string Biome { get { return "Vents"; } }
        public override string Fish { get { return "Fish_Pit_Ironfoot"; } }
        public override string Name { get { return "the Ironfoot"; } }
        public override string BroodCall { get { return "stamps until the vents shake, and the vent-things boil up round its feet"; } }

        // ERUPTION: it presses down and the vents round it burst, scalding lanes out from it every way, turning
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            int arms = phase >= 3 ? 10 : 8, waves = phase >= 2 ? 2 : 1;
            float a0 = Rand.Range(0f, 360f);
            for (int w = 0; w < waves; w++)
                for (int k = 0; k < arms; k++)
                {
                    float a = a0 + k * 360f / arms + w * 180f / arms;
                    m.Lane(p, me + Vector3Utility.FromAngleFlat(a) * 2.5f, me + Vector3Utility.FromAngleFlat(a) * 15f, 0.9f, 140 + w * 70, DamageDefOf.Burn, 10, 15, 0, new Color(1f, 0.55f, 0.25f));
                }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the vents round it erupt*", new Color(1f, 0.55f, 0.25f), 3.5f);
        }

        public const string ShellDef = "OS_PitIronfootShell";
        public const int RoundDays = 4, RoundDay = 1;
        public const float OmenBuild = 8f, RoundBuild = 1f, SalvageBuild = 3f, Fade = 0.05f, TakeNear = 14f;
        public const int GrazeFor = 7500, GrazeStay = 900, BareAfter = 150;
        public const int SlamWarn = 180, VentWarn = 200, ShedWarn = 160, MoveGap = 780, MoveGapEnraged = 480;
        public const float SlamR = 5f, VentR = 2.2f, VentReach = 18f, ShedLen = 11f, ShedHalf = 0.9f, ShedFan = 22f;
        const int MoveSlam = 1, MoveVent = 2, MoveShed = 3;
        static readonly Color Rust = new Color(0.85f, 0.45f, 0.25f), Steam = new Color(0.9f, 0.92f, 0.95f), Iron = new Color(0.55f, 0.6f, 0.7f), Red = new Color(1f, 0.35f, 0.3f);
        static readonly string[] Pasture = { "ColdChimney", "FallenChimney", "Tubeworms", "SulphideLumps", "NoduleField" };

        public static bool OnItsDay { get { return GenDate.DaysPassed % RoundDays == RoundDay; } }

        // A piece of the vents was taken apart at `at`.
        public static void Taken(Map map, IntVec3 at)
        {
            if (map == null) return;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != "Vents") return;
            PitLeviathanRecord r = PitLeviathans.Rec("Ironfoot");
            if (r == null || r.slain > 0) return;
            if (r.state == PitLeviathanRecord.Here)
            {
                if (r.pawn != null && r.pawn.Spawned && r.pawn.Map == map && at.IsValid && at.InHorDistOf(r.pawn.Position, TakeNear) && !r.provoked)
                {
                    Provoke(r);
                    Messages.Message("Something was taken from the vents under the Ironfoot's very foot, and it has turned.", new LookTargets(r.pawn), MessageTypeDefOf.ThreatBig, false);
                }
                return;
            }
            r.build += SalvageBuild;
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (OnItsDay && now - m.visitStart >= GraceTicks) r.build += RoundBuild;
                else r.build = Mathf.Max(0f, r.build - Fade);
                float mark = r.drivenOff > 0 ? OmenBuild * 0.5f : OmenBuild;
                if (r.build < mark || now - m.visitStart < GraceTicks) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count; i++) if (Rand.Chance(0.5f)) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 0.6f), map, "*scraping, under the floor*", Rust, 3.5f);
                Messages.Message("The vents' breath falters and the water tastes of iron. A slow scraping is coming through the floor, the sound of something very heavy dragging itself over stone." + (OnItsDay ? " It is the day of its round." : " It has heard the vents being taken apart.") + (r.drivenOff > 0 ? " It has come before." : ""),
                    MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            if (r.state == PitLeviathanRecord.Omen)
            {
                if (now - r.omenTick < OmenTicks) return;
                Pawn p = Spawn(map, r);
                if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                Give(p, ShellDef);
                r.build = 0f;
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Ironfoot returns" : "The Ironfoot",
                    (r.scarred
                        ? "It has come back over the floor of the vents, its shell still cracked where your divers broke it. It is not grazing this time.\n\n"
                        : "A snail as big as a house has come up onto the vents: a black shell that smokes in the hot water, and a foot plated all over in scales of iron that grind on the stone as it goes. It has come to graze the chimneys, as it does every few days, and it pays your divers no mind.\n\n"
                          + "Leave it be and it will graze its round and go. Hurt it, or take anything from the vents near it, and it will turn.\n\n")
                    + "Its shell turns most blows. Only its foot is soft, and the foot only shows when it rears up to slam the floor: that is the time to hit it.\n\n"
                    + "Watch the floor. A ring round it means it is rearing to slam down. A disc welling up under a diver means scalding water is about to burst out there. Three lanes fanned out mean it is about to fling its scales.",
                    LetterDefOf.ThreatBig, new LookTargets(p));
                if (r.scarred) Provoke(r);
            }
        }

        static void Provoke(PitLeviathanRecord r)
        {
            if (r.provoked || r.pawn == null) return;
            r.provoked = true;
            Pawn p = r.pawn;
            if (p.mindState != null && p.mindState.mentalStateHandler != null)
                p.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, transitionSilently: true);
            if (p.Spawned)
            {
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), p.Map, "*it lifts its head from the chimney*", Red, 4f);
                Messages.Message("The Ironfoot has stopped grazing and turned towards your divers.", new LookTargets(p), MessageTypeDefOf.ThreatBig, false);
            }
        }

        Thing NextPasture(Map map, Pawn p, Thing not)
        {
            Thing best = null; float bd = 1e9f;
            List<Thing> all = map.listerThings.ThingsInGroup(ThingRequestGroup.BuildingArtificial);
            for (int i = 0; i < all.Count; i++)
            {
                Thing t = all[i];
                if (t == not || !t.Spawned || t.def.defName.IndexOf("OS_PitFeature_", StringComparison.Ordinal) != 0) continue;
                bool food = false;
                for (int k = 0; k < Pasture.Length; k++) if (t.def.defName.IndexOf(Pasture[k], StringComparison.Ordinal) >= 0) food = true;
                if (!food) continue;
                float d = (t.Position - p.Position).LengthHorizontal;
                if (d < 6f || d > 45f) continue;
                d += Rand.Range(0f, 12f);
                if (d < bd && p.CanReach(t, PathEndMode.Touch, Danger.Deadly)) { best = t; bd = d; }
            }
            return best;
        }

        public override void Present(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            float hp = Hp(p);
            if (hp < r.lastHp - 0.0005f && !r.provoked) Provoke(r);
            r.lastHp = hp;
            // the shell, back on once the foot is covered again
            if (now >= r.bareUntil && r.move != MoveSlam) Give(p, ShellDef);
            if (r.state == PitLeviathanRecord.Fleeing || r.state == PitLeviathanRecord.Leaving)
            {
                if (p.Position.InHorDistOf(r.moveA.ToIntVec3(), 3f) || now > r.moveEnd)
                {
                    bool fled = r.state == PitLeviathanRecord.Fleeing;
                    FleckMaker.ThrowDustPuffThick(p.DrawPos, map, 3f, Rust);
                    p.Destroy();
                    r.pawn = null; r.lastLeft = now; r.grazing = null;
                    r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                    if (fled)
                    {
                        r.drivenOff++;
                        Find.LetterStack.ReceiveLetter("The Ironfoot is driven off", "It has dragged itself away over the vents and down into the dark, its shell cracked and its foot torn, leaving a trail of black blood and loose scales. It is badly hurt, and it will remember. The next time it comes, it will not graze.", LetterDefOf.PositiveEvent);
                    }
                    else Messages.Message("The Ironfoot has finished its round of the chimneys and dragged itself off into the dark, scraping. The vents breathe easier.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move != 0) return;
            if (!r.provoked)
            {
                // grazing: chimney to chimney, slowly
                if (now - r.comeTick > GrazeFor * 2) { Leave(r, false); return; }      // however its round went, it is done
                if (r.grazing != null && (!r.grazing.Spawned || r.grazing.Destroyed)) { r.grazing = null; r.grazeUntil = -1; }
                if (r.grazing != null && p.Position.AdjacentTo8WayOrInside(r.grazing))
                {
                    if (r.grazeUntil < 0) r.grazeUntil = now + GrazeStay;
                    r.grazedTicks += 30;
                    if (now % 150 < 30) FleckMaker.ThrowDustPuffThick(r.grazing.DrawPos, map, 1.4f, Rust);
                    if (now % 600 < 30) MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.6f), map, "*grazing*", Rust, 2.5f);
                    if (r.grazedTicks > GrazeFor) { Leave(r, false); return; }
                    if (now < r.grazeUntil) return;
                    r.grazing = NextPasture(map, p, r.grazing); r.grazeUntil = -1;
                }
                else if (r.grazing == null) { r.grazing = NextPasture(map, p, null); r.grazeUntil = -1; r.grazedTicks += 30; if (r.grazedTicks > GrazeFor) { Leave(r, false); return; } }
                if (r.grazing != null && (p.CurJobDef != JobDefOf.Goto || now % 600 < 30))
                {
                    Job j = JobMaker.MakeJob(JobDefOf.Goto, r.grazing.Position);
                    j.locomotionUrgency = LocomotionUrgency.Walk;
                    p.jobs.StartJob(j, JobCondition.InterruptForced);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (target == null) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (now < r.nextMove || dist > 26f) return;
            bool rage = Enraged(r);
            float roll = Rand.Value;
            if (dist < SlamR + 0.5f && roll < 0.55f) StartSlam(map, r);
            else if (dist < ShedLen + 1f && roll < 0.6f) StartShed(map, r, target);
            else StartVent(map, r);
            r.nextMove = now + (rage ? MoveGapEnraged : MoveGap) + Rand.Range(0, 240);
        }

        void StartSlam(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            r.move = MoveSlam;
            int warn = Enraged(r) ? SlamWarn * 3 / 5 : SlamWarn;
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.bareUntil = r.moveFire + BareAfter;
            r.moveA = p.DrawPos; r.moveA.y = 0f;
            HediffDef shell = DefDatabase<HediffDef>.GetNamedSilentFail(ShellDef);
            Hediff h = shell == null ? null : p.health.hediffSet.GetFirstHediffOfDef(shell);
            if (h != null) p.health.RemoveHediff(h);
            p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + BareAfter), JobCondition.InterruptForced);
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Ring, r.moveA, r.moveA, SlamR, r.moveFire, Iron);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it rears: its foot is bare!*", new Color(1f, 0.85f, 0.5f), 4f);
        }

        void StartVent(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            List<Pawn> near = new List<Pawn>();
            for (int i = 0; i < ours.Count; i++)
                if (!ours[i].Dead && !ours[i].Downed && ours[i].Position.InHorDistOf(p.Position, VentReach)) near.Add(ours[i]);
            if (near.Count == 0) return;
            near.Shuffle();
            r.move = MoveVent;
            int warn = Enraged(r) ? VentWarn * 3 / 5 : VentWarn;
            r.moveFire = Find.TickManager.TicksGame + warn;
            PitLeviathanMap pm = map.GetComponent<PitLeviathanMap>();
            // up to three wells; their places are kept in the marks, and in moveA/moveB for the first two
            for (int i = 0; i < near.Count && i < 3; i++)
            {
                Vector3 at = near[i].DrawPos; at.y = 0f;
                if (i == 0) r.moveA = at; else if (i == 1) r.moveB = at; else r.moveB = (r.moveB + at) * 0.5f;
                pm.Warn(PitLeviathanMark.Disc, at, at, VentR, r.moveFire, Steam);
                MoteMaker.ThrowText(at + new Vector3(0f, 0f, 0.6f), map, "*the floor wells up*", Steam, 3f);
                vents.Add(at);
            }
            p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it presses down on the vents*", Rust, 3.5f);
        }
        readonly List<Vector3> vents = new List<Vector3>();

        void StartShed(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 from = p.DrawPos; from.y = 0f;
            Vector3 dir = target.DrawPos - from; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) return;
            r.move = MoveShed;
            int warn = Enraged(r) ? ShedWarn * 3 / 5 : ShedWarn;
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = from; r.moveB = from + dir.normalized * ShedLen;
            PitLeviathanMap pm = map.GetComponent<PitLeviathanMap>();
            for (int k = -1; k <= 1; k++)
            {
                Vector3 d = Quaternion.AngleAxis(k * ShedFan, Vector3.up) * dir.normalized;
                pm.Warn(PitLeviathanMark.Lane, from, from + d * ShedLen, ShedHalf, r.moveFire, Iron);
            }
            p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
            p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its scales lift*", Iron, 3.5f);
        }

        public override void EveryTick(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            if (r.move == 0 || now < r.moveFire) return;
            int move = r.move;
            r.move = 0;
            if (move == MoveSlam)
            {
                for (int i = 0; i < 10; i++) FleckMaker.ThrowDustPuffThick(r.moveA + Vector3Utility.FromAngleFlat(i * 36f) * SlamR * 0.7f, map, 2f, Rust);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.6f), map, "*it drops*", Rust, 3f);
                foreach (Pawn v in GrottoBull.Victims(map, r.moveA, SlamR, p)) GrottoBull.Knock(v, p, DamageDefOf.Blunt, 9, 15, 200, 0f);
                return;
            }
            if (move == MoveVent)
            {
                DamageDef burn = DamageDefOf.Burn;
                for (int k = 0; k < vents.Count; k++)
                {
                    Vector3 at = vents[k];
                    for (int i = 0; i < 6; i++) FleckMaker.ThrowDustPuffThick(at + Vector3Utility.FromAngleFlat(i * 60f) * 1.1f, map, 2.2f, Steam);
                    MoteMaker.ThrowText(at + new Vector3(0f, 0f, 0.8f), map, "*scalding*", Steam, 2.5f);
                    foreach (Pawn v in GrottoBull.Victims(map, at, VentR, p))
                    {
                        if (m.Hit(v.thingIDNumber, now)) continue;
                        v.TakeDamage(new DamageInfo(burn, Rand.Range(7, 13), 0.2f, -1f, p));
                    }
                }
                vents.Clear();
                return;
            }
            if (move == MoveShed)
            {
                Vector3 dir = r.moveB - r.moveA; dir.y = 0f;
                if (dir.sqrMagnitude < 0.01f) return;
                dir.Normalize();
                List<Pawn> got = new List<Pawn>();
                for (int k = -1; k <= 1; k++)
                {
                    Vector3 d = Quaternion.AngleAxis(k * ShedFan, Vector3.up) * dir;
                    for (float s = 1f; s <= ShedLen; s += 0.5f)
                    {
                        Vector3 at = r.moveA + d * s;
                        if (s % 2f < 0.5f) FleckMaker.ThrowDustPuffThick(at, map, 0.8f, Iron);
                        foreach (IntVec3 q in GenRadial.RadialCellsAround(at.ToIntVec3(), ShedHalf, true))
                        {
                            if (!q.InBounds(map)) continue;
                            List<Thing> here = q.GetThingList(map);
                            for (int i = 0; i < here.Count; i++)
                            {
                                Pawn v = here[i] as Pawn;
                                if (v != null && v != p && !v.Dead && !got.Contains(v)) got.Add(v);
                            }
                        }
                    }
                }
                for (int i = 0; i < got.Count; i++) got[i].TakeDamage(new DamageInfo(DamageDefOf.Cut, Rand.Range(7, 12), 0.4f, -1f, p));
                // the scales lie where they fell
                ThingDef steel = ThingDefOf.Steel;
                IntVec3 drop = (r.moveA + dir * ShedLen * 0.6f).ToIntVec3();
                if (drop.InBounds(map) && drop.Standable(map)) { Thing s = ThingMaker.MakeThing(steel); s.stackCount = Rand.RangeInclusive(3, 6); GenPlace.TryPlaceThing(s, drop, map, ThingPlaceMode.Near); }
            }
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitIronfootOperculum");
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing door = null;
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                door = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (door == null || !GenPlace.TryPlaceThing(door, at, map, ThingPlaceMode.Near)) door = null;
            }
            if (at.IsValid)
            {
                Thing scales = ThingMaker.MakeThing(ThingDefOf.Steel);
                scales.stackCount = Rand.RangeInclusive(70, 95);
                GenPlace.TryPlaceThing(scales, at, map, ThingPlaceMode.Near);
            }
            Find.LetterStack.ReceiveLetter("The Ironfoot is dead",
                "It has settled down on the vents for the last time, and the scraping has stopped. Its foot is plated in scales of iron that come away in handfuls (there is a heap of them beside it, good steel), and under them is pale meat, firm as a scallop's and as much of it as a whale's.\n\n"
                + (door != null ? "The door it shut its shell with came away whole: a round plate of horn and iron as wide as a cartwheel. Set it up somewhere it will be seen." : "The door it shut its shell with was lost.")
                + "\n\nIts meat makes dishes found nowhere else, at either sushi counter, for a practised cook.",
                LetterDefOf.PositiveEvent, door != null ? new LookTargets(door) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
        }
    }

    public class AmberSleeper : PitLeviathan
    {
        public override string Key { get { return "AmberSleeper"; } }
        public override string Biome { get { return "Amber"; } }
        public override string Fish { get { return "Fish_Pit_AmberSleeper"; } }
        public override string Name { get { return "the Amber Sleeper"; } }
        public override string BroodCall { get { return "murmurs something in its sleep, and the trench's creatures come down the walls to it"; } }

        // THE OLD SEA: a wave of water from before the seas, a broad lane from it through the diver; at its last stand,
        // two more fanned beside it. Whoever is in it is thrown down, and the resin in it sticks to their feet
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f; if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
            float a0 = dir.AngleFlat();
            HediffDef feet = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitResinFeet");
            int n = phase >= 3 ? 3 : 1;
            for (int k = 0; k < n; k++)
            {
                float a = a0 + (k - (n - 1) / 2f) * 24f;
                m.Blow(PitLeviathanMark.Lane, p, me + Vector3Utility.FromAngleFlat(a) * 2f, me + Vector3Utility.FromAngleFlat(a) * 24f, 2.6f, 0f, phase >= 2 ? 130 : 160, DamageDefOf.Blunt, 8, 14, 120, 0f, new Color(1f, 0.75f, 0.3f),
                    delegate(Pawn v) { if (feet != null && v.health != null) v.health.AddHediff(feet); });
            }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*a wave from the first sea*", new Color(1f, 0.75f, 0.3f), 3.5f);
        }

        public const string CrustDef = "OS_PitAmberCrust", SetDef = "OS_PitSetInAmber", FeetDef = "OS_PitResinFeet", BreathDef = "OS_PitOldBreath";
        public const float OmenBuild = 3f, CrackBuild = 1f, Fade = 0.003f, Alone = 22f;
        public const int AloneFor = 3000;
        public const int SpitWarn = 200, FloorWarn = 170, BreathWarn = 160, MoveGap = 840, MoveGapEnraged = 480;
        public const float SpitR = 2.4f, SpitReach = 22f, FloorLen = 12f, FloorHalf = 1.0f, FloorFan = 14f, BreathLen = 8f, BreathHalf = 2.0f, ChipChance = 0.15f;
        const int MoveSpit = 1, MoveFloor = 2, MoveBreath = 3;
        static readonly Color Amber = new Color(1f, 0.68f, 0.22f), Resin = new Color(0.85f, 0.55f, 0.15f), Old = new Color(0.75f, 0.85f, 0.7f), Red = new Color(1f, 0.35f, 0.3f);

        // An amber stone cracked open on the amber trench: woken by itself beside a diver (PitAmberWake), or taken apart
        // (CompPitSalvage: any piece with Amber in its name).
        public static void Cracked(Map map, IntVec3 at)
        {
            if (map == null) return;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != "Amber") return;
            PitLeviathanRecord r = PitLeviathans.Rec("AmberSleeper");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += CrackBuild;
            float mark = r.drivenOff > 0 ? OmenBuild - 1f : OmenBuild;
            if (r.build < mark && at.IsValid)
                MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, r.build + 1f >= mark ? "*deep in the trench wall, something shifts*" : "*a long way off, the amber creaks*", Amber, 3.5f);
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                float mark = r.drivenOff > 0 ? OmenBuild - 1f : OmenBuild;
                if (r.build < mark) { r.build = Mathf.Max(0f, r.build - Fade); return; }
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                ThingDef stone = DefDatabase<ThingDef>.GetNamedSilentFail(PitAmberWake.Stone);
                if (stone != null)
                {
                    List<Thing> stones = map.listerThings.ThingsOfDef(stone);
                    for (int i = 0; i < stones.Count; i++) if (Rand.Chance(0.6f)) MoteMaker.ThrowText(stones[i].DrawPos + new Vector3(0f, 0f, 0.6f), map, "*hmmmm*", Amber, 3.5f);
                }
                Messages.Message("The amber is humming, every stone of it on the trench, one long low note, and the shapes caught in the stones have turned their heads all the same way, towards the trench wall." + (r.drivenOff > 0 ? " It has woken before." : " Too much of it has been cracked open."),
                    MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            if (r.state == PitLeviathanRecord.Omen)
            {
                if (now - r.omenTick < OmenTicks) return;
                Pawn p = Spawn(map, r);
                if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                Give(p, CrustDef);
                r.build = 0f;
                Provoke(r);
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Amber Sleeper wakes again" : "The Amber Sleeper",
                    (r.scarred
                        ? "It has pulled itself out of the trench wall again, still crusted where the amber held it, and the scars your divers gave it have not healed in the resin. It knows them.\n\n"
                        : "Something has pulled itself out of the trench wall: a fish as long as a ship, lobe-finned like the first fish that ever crawled, blue under blotches of white, caught in a block of amber since long before there were seas like these. It is not dead. It was asleep, and the cracking woke it, and it is slow with resin and very angry.\n\n")
                    + "While the amber still crusts it, it is slow and blows glance off the resin. Hurt it to half and the crust cracks off it: it is free, and fast.\n\n"
                    + "Watch the floor. A ring on a diver means it is about to spit resin there: whoever is caught is set in amber until it wears off or somebody stands beside them and chips them out. Two lanes from it mean a flood of fresh resin that sticks to the feet. A broad lane from its mouth means it is about to breathe out air from before the seas, which makes a diver dizzy.\n\n"
                    + "Keep away from it for a while and it will settle back into the amber.",
                    LetterDefOf.ThreatBig, new LookTargets(p));
            }
        }

        static void Provoke(PitLeviathanRecord r)
        {
            if (r.provoked || r.pawn == null) return;
            r.provoked = true;
            Pawn p = r.pawn;
            if (p.mindState != null && p.mindState.mentalStateHandler != null)
                p.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, transitionSilently: true);
        }

        static bool Set(Pawn v)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(SetDef);
            return h != null && v.health != null && v.health.hediffSet.HasHediff(h);
        }

        // a diver set in amber with a friend beside them is chipped out, now and then
        static void ChipOut(Map map)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(SetDef);
            if (h == null) return;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn v = ours[i];
                Hediff set = v.Dead || v.health == null ? null : v.health.hediffSet.GetFirstHediffOfDef(h);
                if (set == null) continue;
                Pawn friend = null;
                for (int k = 0; k < ours.Count && friend == null; k++)
                {
                    Pawn f = ours[k];
                    if (f != v && !f.Dead && !f.Downed && f.Position.AdjacentTo8WayOrInside(v.Position) && !Set(f)) friend = f;
                }
                if (friend == null || !Rand.Chance(ChipChance)) continue;
                v.health.RemoveHediff(set);
                MoteMaker.ThrowText(v.DrawPos + new Vector3(0f, 0f, 0.6f), map, "chipped out", Amber, 3f);
                FleckMaker.ThrowDustPuffThick(v.DrawPos, map, 1.2f, Resin);
            }
        }

        public override void Present(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            float hp = Hp(p);
            r.lastHp = hp;
            ChipOut(map);
            if (r.state == PitLeviathanRecord.Fleeing || r.state == PitLeviathanRecord.Leaving)
            {
                if (p.Position.InHorDistOf(r.moveA.ToIntVec3(), 3f) || now > r.moveEnd)
                {
                    bool fled = r.state == PitLeviathanRecord.Fleeing;
                    FleckMaker.ThrowDustPuffThick(p.DrawPos, map, 3f, Amber);
                    p.Destroy();
                    r.pawn = null; r.lastLeft = now;
                    r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                    if (fled)
                    {
                        r.drivenOff++;
                        Find.LetterStack.ReceiveLetter("The Amber Sleeper is driven off", "It has dragged itself back into the trench wall, bleeding resin, and the amber has closed over it again. It is badly hurt, and it is not dead, and it will not sleep as soundly. Crack the stones again and it will wake sooner, and it will know your divers.", LetterDefOf.PositiveEvent);
                    }
                    else Messages.Message("The Amber Sleeper has settled back into the trench wall, and the amber has closed over it. It is asleep again, for now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            // the crust cracks off it at half health
            HediffDef crust = DefDatabase<HediffDef>.GetNamedSilentFail(CrustDef);
            Hediff ch = crust == null ? null : p.health.hediffSet.GetFirstHediffOfDef(crust);
            if (ch != null && hp < EnrageAt)
            {
                p.health.RemoveHediff(ch);
                for (int i = 0; i < 8; i++) FleckMaker.ThrowDustPuffThick(p.DrawPos + Vector3Utility.FromAngleFlat(i * 45f) * 1.6f, map, 2f, Resin);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the amber cracks off it: it is free*", Red, 4f);
                Messages.Message("The last of the amber has cracked off the Amber Sleeper. It is free of it for the first time since before the seas, and fast.", new LookTargets(p), MessageTypeDefOf.ThreatBig, false);
            }
            // left alone long enough, it goes back to sleep
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            float dist = target == null ? 1e9f : (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Alone) r.calmTicks += 30; else r.calmTicks = 0;
            if (r.calmTicks > AloneFor) { Leave(r, false); return; }
            if (r.move != 0 || target == null) return;
            if (now < r.nextMove || dist > SpitReach) return;
            bool rage = Enraged(r);
            float roll = Rand.Value;
            if (dist < BreathLen && roll < 0.45f) StartBreath(map, r, target);
            else if (dist < FloorLen && roll < 0.75f) StartFloor(map, r, target);
            else StartSpit(map, r, target);
            r.nextMove = now + (rage ? MoveGapEnraged : MoveGap) + Rand.Range(0, 240);
        }

        int Warn(PitLeviathanRecord r, int ticks) { return Enraged(r) ? ticks * 3 / 5 : ticks; }

        void StartSpit(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            r.move = MoveSpit;
            int warn = Warn(r, SpitWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = target.DrawPos; r.moveA.y = 0f;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Ring, r.moveA, r.moveA, SpitR, r.moveFire, Amber);
            p.Rotation = Rot4.FromAngleFlat((r.moveA - p.DrawPos).AngleFlat());
            p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its throat swells with resin*", Amber, 3.5f);
        }

        void StartFloor(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 from = p.DrawPos; from.y = 0f;
            Vector3 dir = target.DrawPos - from; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) return;
            r.move = MoveFloor;
            int warn = Warn(r, FloorWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = from; r.moveB = from + dir.normalized * FloorLen;
            PitLeviathanMap pm = map.GetComponent<PitLeviathanMap>();
            for (int k = -1; k <= 1; k += 2)
            {
                Vector3 d = Quaternion.AngleAxis(k * FloorFan, Vector3.up) * dir.normalized;
                pm.Warn(PitLeviathanMark.Lane, from, from + d * FloorLen, FloorHalf, r.moveFire, Resin);
            }
            p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
            p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*resin wells out of its cracks*", Resin, 3.5f);
        }

        void StartBreath(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 from = p.DrawPos; from.y = 0f;
            Vector3 dir = target.DrawPos - from; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) return;
            r.move = MoveBreath;
            int warn = Warn(r, BreathWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = from; r.moveB = from + dir.normalized * BreathLen;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Lane, r.moveA, r.moveB, BreathHalf, r.moveFire, Old);
            p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
            p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it draws a breath*", Old, 3.5f);
        }

        static List<Pawn> InLane(Map map, Vector3 from, Vector3 to, float half, Pawn not)
        {
            List<Pawn> got = new List<Pawn>();
            Vector3 dir = to - from; dir.y = 0f;
            float len = dir.magnitude;
            if (len < 0.01f) return got;
            dir /= len;
            for (float s = 0.5f; s <= len; s += 0.5f)
                foreach (IntVec3 q in GenRadial.RadialCellsAround((from + dir * s).ToIntVec3(), half, true))
                {
                    if (!q.InBounds(map)) continue;
                    List<Thing> here = q.GetThingList(map);
                    for (int i = 0; i < here.Count; i++)
                    {
                        Pawn v = here[i] as Pawn;
                        if (v != null && v != not && !v.Dead && !got.Contains(v)) got.Add(v);
                    }
                }
            return got;
        }

        public override void EveryTick(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            if (r.move == 0 || now < r.moveFire) return;
            int move = r.move;
            r.move = 0;
            if (move == MoveSpit)
            {
                for (int i = 0; i < 8; i++) FleckMaker.ThrowDustPuffThick(r.moveA + Vector3Utility.FromAngleFlat(i * 45f) * SpitR * 0.6f, map, 1.8f, Amber);
                MoteMaker.ThrowText(r.moveA + new Vector3(0f, 0f, 0.8f), map, "*splat*", Amber, 3f);
                foreach (Pawn v in GrottoBull.Victims(map, r.moveA, SpitR, p))
                {
                    if (!v.RaceProps.Humanlike) { v.TakeDamage(new DamageInfo(DamageDefOf.Blunt, 6, 0f, -1f, p)); continue; }
                    Give(v, SetDef);
                    MoteMaker.ThrowText(v.DrawPos + new Vector3(0f, 0f, 0.6f), map, "set in amber", Amber, 3.5f);
                }
                return;
            }
            if (move == MoveFloor)
            {
                Vector3 dir = r.moveB - r.moveA; dir.y = 0f;
                if (dir.sqrMagnitude < 0.01f) return;
                dir.Normalize();
                for (int k = -1; k <= 1; k += 2)
                {
                    Vector3 d = Quaternion.AngleAxis(k * FloorFan, Vector3.up) * dir;
                    for (float s = 1f; s <= FloorLen; s += 2f) FleckMaker.ThrowDustPuffThick(r.moveA + d * s, map, 1.1f, Resin);
                    foreach (Pawn v in InLane(map, r.moveA, r.moveA + d * FloorLen, FloorHalf, p))
                    {
                        if (m.Hit(v.thingIDNumber, now)) continue;
                        Give(v, FeetDef);
                        MoteMaker.ThrowText(v.DrawPos + new Vector3(0f, 0f, 0.6f), map, "stuck in resin", Resin, 2.5f);
                    }
                }
                return;
            }
            if (move == MoveBreath)
            {
                Vector3 dir = r.moveB - r.moveA; dir.y = 0f;
                if (dir.sqrMagnitude < 0.01f) return;
                dir.Normalize();
                for (float s = 1f; s <= BreathLen; s += 1.5f) FleckMaker.ThrowDustPuffThick(r.moveA + dir * s, map, 2.2f, Old);
                MoteMaker.ThrowText(r.moveA + dir * BreathLen * 0.6f + new Vector3(0f, 0f, 0.8f), map, "*air from before the seas*", Old, 3f);
                foreach (Pawn v in InLane(map, r.moveA, r.moveB, BreathHalf, p))
                {
                    if (!v.RaceProps.Humanlike) continue;
                    Give(v, BreathDef);
                }
            }
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitLivingAmber");
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing lump = null;
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                lump = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (lump == null || !GenPlace.TryPlaceThing(lump, at, map, ThingPlaceMode.Near)) lump = null;
            }
            Find.LetterStack.ReceiveLetter("The Amber Sleeper is dead",
                "It has gone still on the trench floor, and this time it is not asleep. Under the crust its flesh is pale and sweet and smells of pine and the sea at once, kept by the amber from before the seas: meat that nothing alive has tasted.\n\n"
                + (lump != null ? "A lump of the amber that held it has come away whole, and it is still warm, and something deep in it still moves, very slowly. Set it up somewhere it will be seen: there is nothing like it anywhere." : "The amber that held it shattered.")
                + "\n\nIts meat makes dishes found nowhere else, at either sushi counter, for a practised cook.",
                LetterDefOf.PositiveEvent, lump != null ? new LookTargets(lump) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
        }
    }

    public class WreckBorer : PitLeviathan
    {
        public override string Key { get { return "WreckBorer"; } }
        public override string Biome { get { return "Graveyard"; } }
        public override string Fish { get { return "Fish_Pit_WreckBorer"; } }
        public override string Name { get { return "the Wreck-Borer"; } }
        public override string BroodCall { get { return "knocks on a hull three times, and the graveyard's creatures come out of the wrecks"; } }

        // SCUTTLE: it heaves the silt and the wreckage it has swallowed comes down: lanes crossing at the diver like a star
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 at = target.DrawPos; at.y = 0f;
            int n = phase >= 3 ? 4 : 3;
            float a0 = Rand.Range(0f, 180f);
            for (int k = 0; k < n; k++)
            {
                float a = a0 + k * 180f / n;
                m.Lane(p, at - Vector3Utility.FromAngleFlat(a) * 9f, at + Vector3Utility.FromAngleFlat(a) * 9f, 0.9f, 140 + k * 20, DamageDefOf.Cut, 10, 16, 30, new Color(0.85f, 0.7f, 0.5f));
            }
            if (phase >= 2) m.Disc(p, at, 2f, 220, DamageDefOf.Blunt, 12, 18, 90, new Color(0.85f, 0.7f, 0.5f));
            MoteMaker.ThrowText(target.DrawPos + new Vector3(0f, 0f, 1.4f), map, "*wreckage is coming down*", new Color(0.85f, 0.7f, 0.5f), 3.5f);
        }

        public const string UnderDef = "OS_PitBorerUnder", TubeDef = "OS_PitBorerTube", BladesDef = "OS_PitBorerBlades";
        public const float OmenBuild = 6f, HeardBuild = 1f, Fade = 0.004f, Alone = 24f;
        public const int AloneFor = 3000, UpFor = 1100, TubeLife = 2500;
        public const int BurstWarn = 190, BoreWarn = 170, MoveGap = 900, MoveGapEnraged = 520;
        public const float BurstR = 2.2f, BurstReach = 26f, BoreLen = 14f, BoreHalf = 1.2f, TubeChance = 0.6f;
        const int MoveBurst = 1, MoveBore = 2;
        static readonly Color Silt = new Color(0.55f, 0.5f, 0.42f), Sawdust = new Color(0.85f, 0.74f, 0.52f), Chalk = new Color(0.92f, 0.9f, 0.84f), Red = new Color(1f, 0.35f, 0.3f);

        // A piece of the ship graveyard was taken apart: the noise is heard.
        public static void Heard(Map map, IntVec3 at)
        {
            if (map == null) return;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != "Graveyard") return;
            PitLeviathanRecord r = PitLeviathans.Rec("WreckBorer");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += HeardBuild;
            float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
            if (r.build >= mark - 1f && r.build < mark && at.IsValid)
                MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, "*under the silt, something stops, and listens*", Sawdust, 3.5f);
        }

        static bool Under(Pawn p)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(UnderDef);
            return h != null && p.health != null && p.health.hediffSet.HasHediff(h);
        }

        static void Surface(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(UnderDef);
            Hediff u = h == null ? null : p.health.hediffSet.GetFirstHediffOfDef(h);
            if (u != null) p.health.RemoveHediff(u);
            r.bareUntil = Find.TickManager.TicksGame + UpFor;
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) { r.build = Mathf.Max(0f, r.build - Fade); return; }
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Thing> all = map.listerThings.AllThings;
                int creaks = 0;
                for (int i = 0; i < all.Count && creaks < 30; i++)
                {
                    Thing t = all[i];
                    if (t == null || !t.Spawned || t.def.defName.IndexOf("OS_PitFeature_", StringComparison.Ordinal) != 0 || !Rand.Chance(0.12f)) continue;
                    creaks++;
                    MoteMaker.ThrowText(t.DrawPos + new Vector3(0f, 0f, 0.6f), map, Rand.Bool ? "*creeeak*" : "*the wreck settles*", Sawdust, 3.5f);
                    FleckMaker.ThrowDustPuffThick(t.DrawPos, map, 1.4f, Sawdust);
                }
                Messages.Message("All over the ship graveyard the wrecks are creaking and settling on their keels, as if something had moved under them, and sawdust is drifting up out of the silt." + (r.drivenOff > 0 ? " It has been here before." : " Too much has been taken apart down here, too loudly."),
                    MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            if (r.state == PitLeviathanRecord.Omen)
            {
                if (now - r.omenTick < OmenTicks) return;
                Pawn p = Spawn(map, r);
                if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                Give(p, UnderDef);
                r.bareUntil = -1;
                r.build = 0f;
                Provoke(r);
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Wreck-Borer comes again" : "The Wreck-Borer",
                    (r.scarred
                        ? "The silt is moving again, a long mound of it coming across the ship graveyard, and the wrecks in its way are shaking. It is the one your divers drove off. It has not forgotten the noise.\n\n"
                        : "Something heard the wrecks being taken apart. A long mound is moving through the silt of the ship graveyard, under it, and the wrecks it passes shake and drop their planks: a shipworm, grown long enough to bore a ship's keel from end to end, with two shell-blades on its head like a plough. It has come to see what is eating its wrecks.\n\n")
                    + "Under the silt it can hardly be hurt. It comes up when it strikes, and stays up a little while: that is the time to hit it.\n\n"
                    + "Watch the floor. A ring under a diver means it is about to burst up out of the floor there. A lane from it means it is about to plough through, cutting whoever is in the way, and every wreck in its path will come apart and spill what was in it; behind it, it leaves walls of chalky tube that crumble away in an hour.\n\n"
                    + "Keep away from it for a while and it will sink away and go.",
                    LetterDefOf.ThreatBig, new LookTargets(p));
            }
        }

        static void Provoke(PitLeviathanRecord r)
        {
            if (r.provoked || r.pawn == null) return;
            r.provoked = true;
            Pawn p = r.pawn;
            if (p.mindState != null && p.mindState.mentalStateHandler != null)
                p.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, transitionSilently: true);
        }

        public override void Present(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            float hp = Hp(p);
            r.lastHp = hp;
            CrumbleTubes(map, now);
            if (r.state == PitLeviathanRecord.Fleeing || r.state == PitLeviathanRecord.Leaving)
            {
                if (!Under(p)) Give(p, UnderDef);
                FleckMaker.ThrowDustPuffThick(p.DrawPos, map, 1.8f, Silt);
                if (p.Position.InHorDistOf(r.moveA.ToIntVec3(), 3f) || now > r.moveEnd)
                {
                    bool fled = r.state == PitLeviathanRecord.Fleeing;
                    for (int i = 0; i < 6; i++) FleckMaker.ThrowDustPuffThick(p.DrawPos + Vector3Utility.FromAngleFlat(i * 60f) * 1.4f, map, 2.2f, Silt);
                    p.Destroy();
                    r.pawn = null; r.lastLeft = now;
                    r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                    if (fled)
                    {
                        r.drivenOff++;
                        Find.LetterStack.ReceiveLetter("The Wreck-Borer is driven off", "It has gone down into the silt and away under the wrecks, leaking, and the mound of it has flattened out. It is badly hurt and it is not dead, and it will hear the wrecks sooner now. Take them apart quietly.", LetterDefOf.PositiveEvent);
                    }
                    else Messages.Message("The Wreck-Borer has sunk away under the silt, and the wrecks have stopped shaking. It has gone back to its boring, for now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            // up after a strike for a while, then back under the silt
            if (!Under(p) && now > r.bareUntil && r.move == 0)
            {
                Give(p, UnderDef);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.6f), map, "*it sinks back into the silt*", Silt, 3f);
            }
            if (Under(p)) FleckMaker.ThrowDustPuffThick(p.DrawPos, map, 1.6f, Silt);
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            float dist = target == null ? 1e9f : (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Alone) r.calmTicks += 30; else r.calmTicks = 0;
            if (r.calmTicks > AloneFor) { Leave(r, false); return; }
            if (r.move != 0 || target == null) return;
            if (now < r.nextMove || dist > BurstReach) return;
            if (dist < BoreLen && Rand.Chance(0.5f)) StartBore(map, r, target);
            else StartBurst(map, r, target);
            r.nextMove = now + (Enraged(r) ? MoveGapEnraged : MoveGap) + Rand.Range(0, 240);
        }

        int Warn(PitLeviathanRecord r, int ticks) { return Enraged(r) ? ticks * 3 / 5 : ticks; }

        void StartBurst(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            r.move = MoveBurst;
            int warn = Warn(r, BurstWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = target.DrawPos; r.moveA.y = 0f;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Ring, r.moveA, r.moveA, BurstR, r.moveFire, Sawdust);
            p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
            MoteMaker.ThrowText(r.moveA + new Vector3(0f, 0f, 1.2f), map, "*the silt heaves*", Sawdust, 3.5f);
        }

        void StartBore(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 from = p.DrawPos; from.y = 0f;
            Vector3 dir = target.DrawPos - from; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) return;
            r.move = MoveBore;
            int warn = Warn(r, BoreWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = from; r.moveB = from + dir.normalized * BoreLen;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Lane, r.moveA, r.moveB, BoreHalf, r.moveFire, Chalk);
            p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
            p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its shell-blades grind*", Chalk, 3.5f);
        }

        // move it to the cell nearest `to` along from-to that it can stand on
        static void Put(Pawn p, Vector3 from, Vector3 to)
        {
            Map map = p.Map;
            Vector3 dir = to - from; dir.y = 0f;
            float len = dir.magnitude;
            IntVec3 at = to.ToIntVec3();
            if (len > 0.01f)
            {
                dir /= len;
                for (float s = len; s >= 0f; s -= 0.5f)
                {
                    IntVec3 c = (from + dir * s).ToIntVec3();
                    if (c.InBounds(map) && c.Standable(map)) { at = c; break; }
                }
            }
            if (!at.InBounds(map) || !at.Standable(map)) return;
            p.Position = at; p.Notify_Teleported(true, true);
        }

        public override void EveryTick(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            if (r.move == 0 || now < r.moveFire) return;
            int move = r.move;
            r.move = 0;
            if (move == MoveBurst)
            {
                Put(p, p.DrawPos, r.moveA);
                Surface(map, r);
                for (int i = 0; i < 10; i++) FleckMaker.ThrowDustPuffThick(r.moveA + Vector3Utility.FromAngleFlat(i * 36f) * BurstR * 0.7f, map, 2.2f, Silt);
                MoteMaker.ThrowText(r.moveA + new Vector3(0f, 0f, 1.6f), map, "*it bursts out of the floor*", Red, 3.5f);
                foreach (Pawn v in GrottoBull.Victims(map, r.moveA, BurstR, p)) GrottoBull.Knock(v, p, DamageDefOf.Blunt, 10, 16, 150, 0f);
                return;
            }
            if (move == MoveBore)
            {
                Vector3 dir = r.moveB - r.moveA; dir.y = 0f;
                if (dir.sqrMagnitude < 0.01f) return;
                dir.Normalize();
                for (float s = 1f; s <= BoreLen; s += 1.5f) FleckMaker.ThrowDustPuffThick(r.moveA + dir * s, map, 1.8f, Silt);
                foreach (Pawn v in AmberLane(map, r.moveA, r.moveB, BoreHalf, p))
                {
                    if (m.Hit(v.thingIDNumber, now)) continue;
                    GrottoBull.Knock(v, p, DamageDefOf.Cut, 12, 18, 90, 0f);
                }
                int broke = Plough(map, r.moveA, r.moveB, BoreHalf);
                Tubes(map, r.moveA, r.moveB, BoreHalf);
                Put(p, r.moveA, r.moveB);
                Surface(map, r);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.6f), map, broke > 0 ? "*the wreck comes apart round it*" : "*it ploughs through*", Red, 3.5f);
            }
        }

        static List<Pawn> AmberLane(Map map, Vector3 from, Vector3 to, float half, Pawn not)
        {
            List<Pawn> got = new List<Pawn>();
            Vector3 dir = to - from; dir.y = 0f;
            float len = dir.magnitude;
            if (len < 0.01f) return got;
            dir /= len;
            for (float s = 0.5f; s <= len; s += 0.5f)
                foreach (IntVec3 q in GenRadial.RadialCellsAround((from + dir * s).ToIntVec3(), half, true))
                {
                    if (!q.InBounds(map)) continue;
                    List<Thing> here = q.GetThingList(map);
                    for (int i = 0; i < here.Count; i++)
                    {
                        Pawn v = here[i] as Pawn;
                        if (v != null && v != not && !v.Dead && !got.Contains(v)) got.Add(v);
                    }
                }
            return got;
        }

        // every wreck (any piece of the layer that can be taken apart) in the lane comes apart and spills
        static int Plough(Map map, Vector3 from, Vector3 to, float half)
        {
            List<Thing> hit = new List<Thing>();
            Vector3 dir = to - from; dir.y = 0f;
            float len = dir.magnitude;
            if (len < 0.01f) return 0;
            dir /= len;
            for (float s = 0.5f; s <= len; s += 0.5f)
                foreach (IntVec3 q in GenRadial.RadialCellsAround((from + dir * s).ToIntVec3(), half, true))
                {
                    if (!q.InBounds(map)) continue;
                    List<Thing> here = q.GetThingList(map);
                    for (int i = 0; i < here.Count; i++)
                    {
                        Thing t = here[i];
                        if (t is Pawn || hit.Contains(t) || t.Faction != null || t.TryGetComp<CompPitSalvage>() == null) continue;
                        hit.Add(t);
                    }
                }
            for (int i = 0; i < hit.Count; i++)
                if (!hit[i].Destroyed) { FleckMaker.ThrowDustPuffThick(hit[i].DrawPos, map, 2f, Sawdust); hit[i].Destroy(DestroyMode.Deconstruct); }
            return hit.Count;
        }

        // the chalky tube it leaves along both sides of its lane
        static void Tubes(Map map, Vector3 from, Vector3 to, float half)
        {
            ThingDef tube = DefDatabase<ThingDef>.GetNamedSilentFail(TubeDef);
            if (tube == null) return;
            Vector3 dir = to - from; dir.y = 0f;
            float len = dir.magnitude;
            if (len < 0.01f) return;
            dir /= len;
            Vector3 side = new Vector3(-dir.z, 0f, dir.x);
            HashSet<IntVec3> done = new HashSet<IntVec3>();
            for (float s = 1.5f; s <= len - 1f; s += 0.7f)
                for (int k = -1; k <= 1; k += 2)
                {
                    IntVec3 c = (from + dir * s + side * k * (half + 1f)).ToIntVec3();
                    if (!done.Add(c) || !c.InBounds(map) || !c.Standable(map) || c.GetEdifice(map) != null || c.GetFirstPawn(map) != null || c.GetFirstItem(map) != null) continue;
                    if (!Rand.Chance(TubeChance)) continue;
                    Thing t = GenSpawn.Spawn(tube, c, map);
                    Building_BorerTube b = t as Building_BorerTube;
                    if (b != null) b.laid = Find.TickManager.TicksGame;
                }
        }

        static void CrumbleTubes(Map map, int now)
        {
            ThingDef tube = DefDatabase<ThingDef>.GetNamedSilentFail(TubeDef);
            if (tube == null) return;
            List<Thing> all = map.listerThings.ThingsOfDef(tube);
            for (int i = all.Count - 1; i >= 0; i--)
            {
                Building_BorerTube b = all[i] as Building_BorerTube;
                if (b != null && b.Spawned && now - b.laid > TubeLife) b.Crumble();
            }
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(BladesDef);
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing blades = null;
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                blades = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (blades == null || !GenPlace.TryPlaceThing(blades, at, map, ThingPlaceMode.Near)) blades = null;
            }
            if (at.IsValid)
            {
                string[] what = { "Steel", "ComponentIndustrial", "Silver" };
                int[] lo = { 40, 3, 60 }, hi = { 80, 6, 160 };
                for (int i = 0; i < what.Length; i++)
                {
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(what[i]);
                    if (d == null) continue;
                    int n = Rand.RangeInclusive(lo[i], hi[i]);
                    while (n > 0)
                    {
                        Thing t = ThingMaker.MakeThing(d);
                        t.stackCount = Mathf.Min(n, d.stackLimit);
                        n -= t.stackCount;
                        GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
                    }
                }
            }
            CrumbleTubes(map, int.MaxValue / 2);
            Find.LetterStack.ReceiveLetter("The Wreck-Borer is dead",
                "It has come up out of the silt for the last time, and lies across the wrecks it was boring, and its tubes are crumbling to chalk all round it. Under the shell-blades its flesh is long and white and clean, like nothing else down here.\n\n"
                + "What it had swallowed of the wrecks has spilled out of it: nails and plate, the works of a ship, and a captain's silver."
                + (blades != null ? " Its two shell-blades have come away whole, ridged like files and edged like ploughshares. Set them up somewhere they will be seen." : " Its shell-blades were broken.")
                + "\n\nIts meat makes dishes found nowhere else, at either sushi counter, for a practised cook.",
                LetterDefOf.PositiveEvent, blades != null ? new LookTargets(blades) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
        }
    }

    // The chalky tube the Wreck-Borer leaves behind it: it crumbles away on its own after a while (WreckBorer.TubeLife).
    public class Building_BorerTube : Building
    {
        public int laid = -1;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref laid, "laid", -1);
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            if (laid < 0) laid = Find.TickManager.TicksGame;
        }

        public override void TickRare()
        {
            base.TickRare();
            try { if (Spawned && Find.TickManager.TicksGame - laid > WreckBorer.TubeLife) Crumble(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Wreck-Borer's tube: " + e, 81241101); }
        }

        public void Crumble()
        {
            if (!Spawned) return;
            FleckMaker.ThrowDustPuffThick(DrawPos, Map, 1.2f, new Color(0.92f, 0.9f, 0.84f));
            Destroy(DestroyMode.Vanish);
        }
    }

    // Each layer map: runs the leviathans whose layer it is, and draws their warnings and health bars.
    public partial class PitLeviathanMap : MapComponent
    {
        public int visitStart = -1;
        readonly List<PitLeviathanMark> marks = new List<PitLeviathanMark>();
        readonly Dictionary<int, int> hits = new Dictionary<int, int>();
        class Strike
        {
            public int kind;           // PitLeviathanMark.Ring (a band, inner to r), Disc, Lane (at to b)
            public Vector3 at, b;
            public float r, inner, chill;
            public int fire, dmin, dmax, stun;
            public Pawn by;
            public DamageDef how;
            public Action<Pawn> onHit;
        }
        readonly Dictionary<string, int> sigNext = new Dictionary<string, int>();     // when each leviathan's signature is next (not saved)
        readonly Dictionary<string, int> openAt = new Dictionary<string, int>(), openEnd = new Dictionary<string, int>();     // THE OPENING (not saved)
        readonly Dictionary<string, int> volNext = new Dictionary<string, int>();     // THE VOLLEY: when each is next (not saved)
        readonly HashSet<string> volTold = new HashSet<string>();
        readonly List<TrailDrop> trail = new List<TrailDrop>();                       // THE VOLLEY: a trail's drops still to come (not saved)
        class TrailDrop { public int at; public Pawn by, on; public DamageDef how; public Color col; }
        readonly HashSet<string> openTold = new HashSet<string>();

        // a blow of the framework's own: warned on the floor, landing at fire
        public void Blow(int kind, Pawn by, Vector3 at, Vector3 b, float rad, float inner, int warn, DamageDef how, int dmin, int dmax, int stun, float chill, Color col, Action<Pawn> onHit)
        {
            Strike s = new Strike();
            s.kind = kind; s.at = at; s.at.y = 0f; s.b = b; s.b.y = 0f; s.r = rad; s.inner = inner; s.fire = Find.TickManager.TicksGame + warn;
            s.how = how ?? DamageDefOf.Blunt; s.dmin = dmin; s.dmax = dmax; s.stun = stun; s.chill = chill; s.by = by; s.onHit = onHit;
            strikes.Add(s);
            Warn(kind == PitLeviathanMark.Lane ? PitLeviathanMark.Lane : kind == PitLeviathanMark.Ring ? PitLeviathanMark.Ring : PitLeviathanMark.Disc, s.at, kind == PitLeviathanMark.Lane ? s.b : s.at, rad, s.fire, col);
        }
        public void Disc(Pawn by, Vector3 at, float rad, int warn, DamageDef how, int dmin, int dmax, int stun, Color col) { Blow(PitLeviathanMark.Disc, by, at, at, rad, 0f, warn, how, dmin, dmax, stun, 0f, col, null); }
        public void Lane(Pawn by, Vector3 a, Vector3 b, float rad, int warn, DamageDef how, int dmin, int dmax, int stun, Color col) { Blow(PitLeviathanMark.Lane, by, a, b, rad, 0f, warn, how, dmin, dmax, stun, 0f, col, null); }
        public void Band(Pawn by, Vector3 at, float rad, float inner, int warn, DamageDef how, int dmin, int dmax, int stun, Color col) { Blow(PitLeviathanMark.Ring, by, at, at, rad, inner, warn, how, dmin, dmax, stun, 0f, col, null); }

        // the divers it can see, nearest first
        public List<Pawn> Divers(Pawn self, float within)
        {
            List<Pawn> got = new List<Pawn>();
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
                if (PitLeviathan.Ours(ours[i]) && !ours[i].Downed && ours[i].Position.InHorDistOf(self.Position, within)) got.Add(ours[i]);
            got.Sort(delegate(Pawn a, Pawn b) { return (a.Position - self.Position).LengthHorizontalSquared.CompareTo((b.Position - self.Position).LengthHorizontalSquared); });
            return got;
        }
        readonly List<Strike> strikes = new List<Strike>();       // the framework's own blows: the roar's shockwave (not saved)
        public PitLeviathanMap(Map map) : base(map) { }

        public void Shockwave(Pawn by, float rad, int warn, int dmin, int dmax, int stun, Color col)
        {
            Blow(PitLeviathanMark.Disc, by, by.DrawPos, by.DrawPos, rad, 0f, warn, DamageDefOf.Blunt, dmin, dmax, stun, 0f, col, null);
        }

        void TickStrikes(int now)
        {
            for (int i = strikes.Count - 1; i >= 0; i--)
            {
                Strike s = strikes[i];
                if (now < s.fire) continue;
                strikes.RemoveAt(i);
                if (s.by == null || s.by.Dead || !s.by.Spawned || s.by.Map != map) continue;
                List<Pawn> hit = new List<Pawn>();
                if (s.kind == PitLeviathanMark.Lane)
                {
                    Vector3 d = s.b - s.at; float len = d.magnitude;
                    if (len > 0.01f)
                    {
                        d /= len;
                        for (float t = 0f; t <= len; t += 0.5f)
                            foreach (Pawn v in GrottoBull.Victims(map, s.at + d * t, s.r, s.by)) if (!hit.Contains(v)) hit.Add(v);
                        for (float t = 0f; t <= len; t += 2f) FleckMaker.ThrowDustPuffThick(s.at + d * t, map, 1.2f, new Color(0.7f, 0.75f, 0.85f));
                    }
                }
                else
                {
                    hit = GrottoBull.Victims(map, s.at, s.r, s.by);
                    if (s.inner > 0f) hit.RemoveAll(delegate(Pawn v) { return (v.DrawPos - s.at).MagnitudeHorizontal() < s.inner; });
                    int n = Mathf.Clamp(Mathf.RoundToInt(s.r * 2f), 4, 16);
                    for (int k = 0; k < n; k++) FleckMaker.ThrowDustPuffThick(s.at + Vector3Utility.FromAngleFlat(k * 360f / n) * s.r * 0.8f, map, 1.4f, new Color(0.7f, 0.75f, 0.85f));
                }
                for (int k = 0; k < hit.Count; k++)
                {
                    if (hit[k] == null || hit[k].Dead) continue;
                    GrottoBull.Knock(hit[k], s.by, s.how, s.dmin, s.dmax, s.stun, s.chill);
                    if (s.onHit != null && !hit[k].Dead) s.onHit(hit[k]);
                }
            }
        }

        // IT FIGHTS TO THE DEATH, IN THREE PHASES (see the top of this file)
        void Stand(PitLeviathan l, PitLeviathanRecord r, int now)
        {
            Pawn p = r.pawn;
            float hp = PitLeviathan.Hp(p);
            bool hurt = hp < r.lastHp - 0.0005f;
            if (r.state == PitLeviathanRecord.Fleeing) { r.state = PitLeviathanRecord.Here; r.provoked = true; }      // nothing flees now (older saves)
            if (r.state == PitLeviathanRecord.Leaving)
            {
                if (hurt)
                {
                    r.state = PitLeviathanRecord.Here; r.provoked = true; r.move = 0; r.nextMove = now + 120;
                    if (!l.Summoned && p.mindState != null && p.mindState.mentalStateHandler != null)
                        p.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, transitionSilently: true);
                    MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.6f), map, "*it turns back*", new Color(1f, 0.45f, 0.4f), 4f);
                    Messages.Message(l.Name.CapitalizeFirst() + " was going, and it has been hurt on the way, and it has turned back. It will not leave now.", new LookTargets(p), MessageTypeDefOf.ThreatBig, false);
                }
                else if (now > r.moveEnd - 60)
                {
                    // never gone on a timer: if it has not reached the edge yet, it goes on walking there
                    r.moveEnd = now + 2500;
                    IntVec3 to = r.moveA.ToIntVec3();
                    if (p.jobs != null && to.InBounds(map))
                    {
                        Job j = JobMaker.MakeJob(JobDefOf.Goto, to);
                        j.locomotionUrgency = LocomotionUrgency.Walk;
                        p.jobs.StartJob(j, JobCondition.InterruptForced);
                    }
                }
            }
            if (r.phase < 1) r.phase = 1;
            if (r.phase < 2 && hp < PitLeviathan.EnrageAt)
            {
                r.phase = 2;
                if (!l.OwnFight)
                {
                    Roar(l, r, false);
                    try { Brood(l, r, false); } catch (Exception e) { Log.ErrorOnce("[Open Seas] a leviathan's brood: " + e, 81241323); }
                }
            }
            if (r.phase < 3 && hp < PitLeviathan.LastStandAt)
            {
                r.phase = 3; r.provoked = true;
                PitLeviathan.Give(p, "OS_PitLeviathanLastStand");
                if (!l.OwnFight)
                {
                    Roar(l, r, true);
                    try { Desperation(l, r); } catch (Exception e) { Log.ErrorOnce("[Open Seas] a leviathan's desperation: " + e, 81241344); }
                    try { Brood(l, r, true); } catch (Exception e) { Log.ErrorOnce("[Open Seas] a leviathan's brood: " + e, 81241323); }
                }
            }
        }

        // ITS BROOD: the biggest of the layer's own creatures, called to fight beside it (PitLeviathan.BroodCall)
        void Brood(PitLeviathan l, PitLeviathanRecord r, bool last)
        {
            Pawn p = r.pawn;
            PitBiome b = Here();
            if (p == null || !p.Spawned || b == null) return;
            List<FishInfo> kinds = new List<FishInfo>();
            foreach (string[] list in new[] { b.day, b.night })
                foreach (string n in list)
                {
                    if (PitLeviathan.Is(n)) continue;
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(n);
                    FishInfo fi = d == null ? null : FishKinds.OfFish(d);
                    if (fi == null || fi.kind == null || kinds.Contains(fi)) continue;
                    kinds.Add(fi);
                }
            if (kinds.Count == 0) return;
            kinds.Sort(delegate(FishInfo x, FishInfo y) { return y.size.CompareTo(x.size); });
            if (kinds.Count > 2) kinds.RemoveRange(2, kinds.Count - 2);
            int divers = Divers(p, 60f).Count;
            int n2 = Mathf.Min(PitLeviathan.BroodMax, (last ? PitLeviathan.BroodLast : PitLeviathan.BroodCount) + Mathf.Max(0, divers - 2));
            List<string> names = new List<string>();
            for (int i = 0; i < n2; i++)
            {
                FishInfo fi = kinds[i % kinds.Count];
                IntVec3 at;
                if (!CellFinder.TryFindRandomCellNear(p.Position, map, 10, delegate(IntVec3 c) { return c.Standable(map) && !c.InHorDistOf(p.Position, 3.5f) && c.GetFirstPawn(map) == null; }, out at)) continue;
                Pawn f = PawnGenerator.GeneratePawn(fi.kind, null);
                if (f == null) continue;
                GenSpawn.Spawn(f, at, map, Rot4.Random);
                if (f.mindState != null && f.mindState.mentalStateHandler != null)
                    f.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, transitionSilently: true);
                FleckMaker.ThrowDustPuffThick(f.DrawPos, map, 1.6f, new Color(0.7f, 0.85f, 0.9f));
                string nm = fi.fish.label;
                if (!names.Contains(nm)) names.Add(nm);
            }
            if (names.Count == 0) return;
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2.6f), map, "*it calls*", new Color(1f, 0.8f, 0.5f), 4f);
            Messages.Message(l.Name.CapitalizeFirst() + " " + l.BroodCall + ": " + string.Join(" and ", names.ToArray()) + ", and they are not afraid of you now.",
                new LookTargets(p), MessageTypeDefOf.ThreatBig, false);
        }

        // ITS SIGNATURE, once it is fighting
        void Sign(PitLeviathan l, PitLeviathanRecord r, int now)
        {
            Pawn p = r.pawn;
            if (p == null || !p.Spawned || p.Dead || p.Downed || r.state != PitLeviathanRecord.Here || r.inside != null) return;
            if (!r.provoked && r.phase < 2) return;
            int next;
            if (!sigNext.TryGetValue(l.Key, out next)) { sigNext[l.Key] = now + 300; return; }
            if (now < next) return;
            List<Pawn> ds = Divers(p, 30f);
            if (ds.Count == 0) { sigNext[l.Key] = now + 120; return; }
            l.Signature(map, r, this, ds[0], r.phase);
            openAt[l.Key] = now + PitLeviathan.OpenDelay;      // THE OPENING: spent, once the blow has gone in
            sigNext[l.Key] = now + (r.phase >= 3 ? PitLeviathan.SigGap3 : r.phase >= 2 ? PitLeviathan.SigGap2 : PitLeviathan.SigGap) + Rand.Range(0, 150);
        }

        // THE OPENING: after its signature it is spent for a moment, and that is the time to hit it
        void Opening(PitLeviathan l, PitLeviathanRecord r, int now)
        {
            Pawn p = r.pawn;
            if (p == null || !p.Spawned || p.Dead || p.health == null) return;
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(PitLeviathan.SpentHediff);
            if (h == null) return;
            Hediff have = p.health.hediffSet.GetFirstHediffOfDef(h);
            int end;
            if (have != null)
            {
                if (!openEnd.TryGetValue(l.Key, out end) || now >= end)
                {
                    p.health.RemoveHediff(have);
                    openEnd.Remove(l.Key);
                    MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*it gathers itself*", new Color(1f, 0.55f, 0.4f), 3f);
                }
                else if (now % 90 < 30) FleckMaker.ThrowDustPuffThick(p.DrawPos + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * 1.5f, map, 1.6f, new Color(1f, 0.85f, 0.4f));
                return;
            }
            int at;
            if (!openAt.TryGetValue(l.Key, out at) || now < at) return;
            openAt.Remove(l.Key);
            if (r.state != PitLeviathanRecord.Here || r.inside != null || p.Downed) return;
            int len = r.phase >= 3 ? PitLeviathan.OpenLast : r.phase >= 2 ? PitLeviathan.OpenEnraged : PitLeviathan.OpenTicks;
            p.health.AddHediff(h);
            openEnd[l.Key] = now + len;
            if (r.nextMove < now + len) r.nextMove = now + len;
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2.2f), map, "*SPENT: STRIKE NOW*", new Color(1f, 0.9f, 0.4f), 4f);
            if (openTold.Contains(l.Key)) return;
            openTold.Add(l.Key);
            Messages.Message("That took everything " + l.Name + " had: for a few seconds after a blow like that it is spent, slow and open, and anything that hits it hurts it more. Learn the moment, and hit it then.",
                new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE VOLLEY (14 Dec): once it is enraged, between its signatures, it throws something smaller and aimed, every
        // VolGap2 ticks (VolGap3 at its last stand), never while it is spent, about to be, or near a signature. Two kinds:
        // the FAN, lanes spread out from it at the nearest diver (five, seven at its last stand) and a second fan turned
        // half a step a moment later, so the gaps of the first are the lanes of the second: step sideways twice, or get
        // clear; and the TRAIL, a disc dropped where a diver stands every TrailStep ticks, TrailDrops times (more at its
        // last stand), so whoever stands still is hit: keep moving. The bodily ones fan; the uncanny ones trail. No
        // opening after it: it is not a great blow. ErrorOnce 81241354 (the volley), 81241355 (the trail).
        public const int VolGap2 = 520, VolGap3 = 380, VolFirst = 360, VolDmin = 7, VolDmax = 12, VolStun = 30;
        public const int FanWarn = 110, FanWarnLast = 90, FanSecond = 55, TrailStep = 45, TrailWarn = 70, TrailDrops = 5, TrailDropsLast = 7;
        public const float FanStep = 12f, FanReach = 24f, TrailR = 1.6f;
        const int VolFan = 0, VolTrail = 1;

        static void VolOf(PitLeviathan l, out int kind, out string name, out DamageDef how, out Color col)
        {
            switch (l.GetType().Name)
            {
                case "LanternThief": kind = VolTrail; name = "the light follows you"; how = DamageDefOf.Burn; col = new Color(0.45f, 0.75f, 1f); return;
                case "GrottoBull": kind = VolFan; name = "the horns sweep"; how = DamageDefOf.Blunt; col = new Color(0.75f, 0.9f, 1f); return;
                case "Ironfoot": kind = VolFan; name = "the jets"; how = DamageDefOf.Burn; col = new Color(1f, 0.5f, 0.2f); return;
                case "AmberSleeper": kind = VolTrail; name = "the resin drips"; how = DamageDefOf.Blunt; col = new Color(1f, 0.75f, 0.3f); return;
                case "WreckBorer": kind = VolFan; name = "the splinters fly"; how = DamageDefOf.Cut; col = new Color(0.8f, 0.7f, 0.55f); return;
                case "LashViper": kind = VolFan; name = "the lashes fan"; how = DamageDefOf.Cut; col = new Color(0.6f, 1f, 0.4f); return;
                case "SteepleCrab": kind = VolTrail; name = "the bell follows you"; how = DamageDefOf.Blunt; col = new Color(1f, 0.85f, 0.5f); return;
                case "OldJaw": kind = VolFan; name = "the teeth scatter"; how = DamageDefOf.Bite; col = new Color(0.9f, 0.85f, 0.7f); return;
                case "Listener": kind = VolTrail; name = "it has your sound"; how = DamageDefOf.Blunt; col = new Color(0.6f, 0.8f, 1f); return;
                case "ZodiacRay": kind = VolTrail; name = "a star for every step"; how = DamageDefOf.Burn; col = new Color(1f, 0.9f, 0.5f); return;
                case "TheOther": kind = VolFan; name = "the shards"; how = DamageDefOf.Cut; col = new Color(0.85f, 0.8f, 1f); return;
                case "Hoardmother": kind = VolTrail; name = "her arms follow you"; how = DamageDefOf.Blunt; col = new Color(1f, 0.55f, 0.6f); return;
                case "Stormwing": kind = VolTrail; name = "the lightning walks after you"; how = DamageDefOf.Burn; col = new Color(0.7f, 0.82f, 1f); return;
                case "Cantor": kind = VolTrail; name = "the note follows you"; how = DamageDefOf.Blunt; col = new Color(0.85f, 0.78f, 1f); return;
                case "Lightcatcher": kind = VolFan; name = "the light splits"; how = DamageDefOf.Burn; col = new Color(0.85f, 0.95f, 1f); return;
                case "PitchWyrm": kind = VolTrail; name = "the pitch follows you"; how = DamageDefOf.Blunt; col = new Color(0.35f, 0.3f, 0.28f); return;
                case "Smasher": kind = VolTrail; name = "the bubbles follow you"; how = DamageDefOf.Blunt; col = new Color(0.65f, 0.92f, 1f); return;
                case "Shroud": kind = VolTrail; name = "the jellies follow you"; how = DamageDefOf.Burn; col = new Color(1f, 0.45f, 0.55f); return;
                case "Vesper": kind = VolFan; name = "the spines fly"; how = DamageDefOf.Cut; col = new Color(0.45f, 0.7f, 1f); return;
                case "Clearblood": kind = VolTrail; name = "the frost follows you"; how = DamageDefOf.Frostbite; col = new Color(0.82f, 0.94f, 1f); return;
                case "Fleeceworm": kind = VolFan; name = "the crown flares"; how = DamageDefOf.Burn; col = new Color(1f, 0.38f, 0.32f); return;
                case "CinderIguana": kind = VolFan; name = "it sneezes"; how = DamageDefOf.Blunt; col = new Color(0.95f, 0.95f, 0.9f); return;
                case "Chainmother": kind = VolTrail; name = "the lights follow you"; how = DamageDefOf.Burn; col = new Color(0.45f, 0.75f, 1f); return;
                case "Glory": kind = VolTrail; name = "the colours follow you"; how = DamageDefOf.Burn; col = new Color(0.8f, 0.5f, 1f); return;
                case "Undertaker": kind = VolFan; name = "the teeth it sheds"; how = DamageDefOf.Cut; col = new Color(0.92f, 0.9f, 0.84f); return;
                case "Fourlegs": kind = VolTrail; name = "the brine follows your feet"; how = DamageDefOf.Burn; col = new Color(0.75f, 0.88f, 0.95f); return;
                case "RoadMother": kind = VolFan; name = "her scales fly"; how = DamageDefOf.Cut; col = new Color(1f, 0.8f, 0.25f); return;
                case "Bloodletter": kind = VolTrail; name = "the clots follow you"; how = DamageDefOf.Blunt; col = new Color(0.6f, 0.08f, 0.1f); return;
                case "Shusher": kind = VolFan; name = "the pages fly"; how = DamageDefOf.Cut; col = new Color(0.95f, 0.92f, 0.8f); return;
                case "OldBlue": kind = VolFan; name = "the lids fly"; how = DamageDefOf.Blunt; col = new Color(0.85f, 0.5f, 0.25f); return;
                case "LastExpress": kind = VolTrail; name = "it runs the line"; how = DamageDefOf.Blunt; col = new Color(1f, 0.85f, 0.45f); return;
                case "OldLight": kind = VolFan; name = "the lens throws its light"; how = DamageDefOf.Burn; col = new Color(1f, 0.95f, 0.7f); return;
                case "Knell": kind = VolTrail; name = "the bell ropes follow you"; how = DamageDefOf.Blunt; col = new Color(0.85f, 0.9f, 0.95f); return;
                case "Showcase": kind = VolFan; name = "the glass flies"; how = DamageDefOf.Cut; col = new Color(0.8f, 0.95f, 1f); return;
                case "OldSoak": kind = VolTrail; name = "the hot water runs"; how = DamageDefOf.Burn; col = new Color(0.95f, 0.45f, 0.4f); return;
                case "HighDiver": kind = VolFan; name = "the splash comes over"; how = DamageDefOf.Blunt; col = new Color(0.55f, 0.95f, 0.8f); return;
                case "LeadingLady": kind = VolFan; name = "the spines scatter"; how = DamageDefOf.Stab; col = new Color(0.65f, 0.9f, 0.35f); return;
                case "PaintedMare": kind = VolTrail; name = "the brass poles come down behind her"; how = DamageDefOf.Blunt; col = new Color(0.8f, 0.62f, 0.25f); return;
                case "OrchardFather": kind = VolTrail; name = "his feet come down behind him"; how = DamageDefOf.Stab; col = new Color(0.86f, 0.84f, 0.8f); return;
                case "Unclaimed": kind = VolTrail; name = "a trail of lost things comes at you off its back"; how = DamageDefOf.Blunt; col = new Color(0.65f, 0.4f, 0.2f); return;
                case "Firmament": kind = VolFan; name = "its arm tips fling their light at you"; how = DamageDefOf.Burn; col = new Color(0.85f, 0.9f, 1f); return;
                case "ReturnToSender": kind = VolFan; name = "a fistful of letters comes flying out of its sack at you"; how = DamageDefOf.Cut; col = new Color(0.95f, 0.92f, 0.8f); return;
                case "OldBogey": kind = VolTrail; name = "it spits a trail of chewed blanket after you"; how = DamageDefOf.Blunt; col = new Color(0.55f, 0.5f, 0.65f); return;
                case "Swallow": kind = VolFan; name = "the stolen stings fan out of its wings"; how = DamageDefOf.Burn; col = new Color(0.75f, 0.45f, 1f); return;
                case "Glazier": kind = VolFan; name = "shards of a pane fly at you"; how = DamageDefOf.Cut; col = new Color(0.78f, 0.95f, 1f); return;
                case "Bishop": kind = VolTrail; name = "salt follows you down the nave"; how = DamageDefOf.Cut; col = new Color(0.95f, 0.93f, 0.9f); return;
                case "Mourner": kind = VolFan; name = "her spines fan out"; how = DamageDefOf.Stab; col = new Color(0.75f, 0.9f, 0.35f); return;
                case "Chaperone": kind = VolFan; name = "her bitter slime flies"; how = DamageDefOf.Burn; col = new Color(0.75f, 0.85f, 0.4f); return;
                case "Midnight": kind = VolTrail; name = "the seconds follow you"; how = DamageDefOf.Blunt; col = new Color(0.9f, 0.75f, 0.35f); return;
                case "Sounder": kind = VolFan; name = "the floor drops away"; how = DamageDefOf.Blunt; col = new Color(1f, 0.7f, 0.75f); return;
                case "Skyhorn": kind = VolTrail; name = "the lights fall"; how = DamageDefOf.Frostbite; col = new Color(0.4f, 1f, 0.6f); return;
                case "Groundskeeper": kind = VolFan; name = "the clippings fly"; how = DamageDefOf.Cut; col = new Color(0.4f, 0.75f, 0.35f); return;
                case "Tongue": kind = VolFan; name = "the teeth it spits"; how = DamageDefOf.Bite; col = new Color(0.9f, 0.86f, 0.76f); return;
                case "Widower": kind = VolFan; name = "the glass needles fly"; how = DamageDefOf.Cut; col = new Color(0.85f, 0.95f, 0.92f); return;
                case "Quern": kind = VolFan; name = "the pearls it spat"; how = DamageDefOf.Blunt; col = new Color(0.95f, 0.93f, 0.88f); return;
                case "Barrenmaker": kind = VolFan; name = "its spines fan out"; how = DamageDefOf.Stab; col = new Color(0.85f, 0.75f, 1f); return;
                case "Skygazer": kind = VolTrail; name = "the stars follow you"; how = DamageDefOf.Blunt; col = new Color(1f, 0.94f, 0.62f); return;
                default: kind = VolFan; name = "a volley"; how = DamageDefOf.Blunt; col = new Color(1f, 0.6f, 0.4f); return;
            }
        }

        void Volley(PitLeviathan l, PitLeviathanRecord r, int now)
        {
            Pawn p = r.pawn;
            if (p == null || !p.Spawned || p.Dead || p.Downed || r.state != PitLeviathanRecord.Here || r.inside != null || r.phase < 2) return;
            int next;
            if (!volNext.TryGetValue(l.Key, out next)) { volNext[l.Key] = now + VolFirst; return; }
            if (now < next) return;
            int sn;
            bool busy = openAt.ContainsKey(l.Key) || openEnd.ContainsKey(l.Key) || (sigNext.TryGetValue(l.Key, out sn) && sn - now < 200);
            if (busy) { volNext[l.Key] = now + 60; return; }
            List<Pawn> ds = Divers(p, 30f);
            if (ds.Count == 0) { volNext[l.Key] = now + 120; return; }
            Pawn t = ds[0];
            bool last = r.phase >= 3;
            int kind; string name; DamageDef how; Color col;
            VolOf(l, out kind, out name, out how, out col);
            if (kind == VolFan)
            {
                Vector3 c = p.DrawPos, to = t.DrawPos - c; to.y = 0f;
                float aim = to.sqrMagnitude < 0.01f ? Rand.Range(0f, 360f) : to.AngleFlat();
                int n = last ? 7 : 5, warn = last ? FanWarnLast : FanWarn;
                for (int pass = 0; pass < 2; pass++)
                    for (int k = 0; k < n; k++)
                    {
                        float a = aim + (k - (n - 1) * 0.5f) * FanStep + pass * FanStep * 0.5f;
                        Vector3 dir = Vector3Utility.FromAngleFlat(a);
                        Lane(p, c + dir * 2.5f, c + dir * FanReach, 0.9f, warn + pass * FanSecond, how, VolDmin, VolDmax, VolStun, col);
                    }
            }
            else
            {
                int drops = last ? TrailDropsLast : TrailDrops;
                for (int k = 0; k < drops; k++)
                {
                    TrailDrop d = new TrailDrop();
                    d.at = now + k * TrailStep; d.by = p; d.on = t; d.how = how; d.col = col;
                    trail.Add(d);
                }
            }
            volNext[l.Key] = now + (last ? VolGap3 : VolGap2) + Rand.Range(0, 120);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2.4f), map, "*" + name + "*", col, 3.5f);
            if (volTold.Contains(l.Key)) return;
            volTold.Add(l.Key);
            Messages.Message(kind == VolFan
                ? l.Name.CapitalizeFirst() + " throws a fan of blows at " + t.LabelShort + " (" + name + "), and a second fan after it set in the gaps of the first: step aside twice, or get well clear."
                : l.Name.CapitalizeFirst() + " marks where " + t.LabelShort + " stands, and again, and again (" + name + "): whoever stands still under it is hit. Keep moving.",
                new LookTargets(t), MessageTypeDefOf.ThreatSmall, false);
        }

        void Trail(int now)
        {
            for (int i = trail.Count - 1; i >= 0; i--)
            {
                TrailDrop d = trail[i];
                if (now < d.at) continue;
                trail.RemoveAt(i);
                if (d.by == null || d.on == null || !d.by.Spawned || d.by.Dead || d.by.Map != map || !d.on.Spawned || d.on.Dead || d.on.Downed || d.on.Map != map) continue;
                Disc(d.by, d.on.DrawPos, TrailR, TrailWarn, d.how, VolDmin, VolDmax, VolStun, d.col);
            }
        }

        void Roar(PitLeviathan l, PitLeviathanRecord r, bool last)
        {
            Pawn p = r.pawn;
            Color col = last ? new Color(1f, 0.3f, 0.25f) : new Color(1f, 0.65f, 0.3f);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, last ? "*ITS LAST STAND*" : "*it roars*", col, 4.5f);
            Shockwave(p, PitLeviathan.RoarR + (last ? 1.5f : 0f), last ? RoarLastWarn : PitLeviathan.RoarWarn, last ? 10 : 7, last ? 16 : 12, last ? 120 : 90, col);
            Messages.Message(last
                ? l.Name.CapitalizeFirst() + " is making its last stand. It will not run and it will not stop: everything it does it does faster now, and harder, and blows hurt it less. The water round it is thrown out in a shockwave: get clear."
                : l.Name.CapitalizeFirst() + " roars, and the water round it is thrown out in a shockwave: it is badly hurt, and angrier for it.",
                new LookTargets(p), MessageTypeDefOf.ThreatBig, false);
        }
        const int RoarLastWarn = 120;

        // ITS DESPERATION (14 Dec): when it turns to its last stand, after the roar's shockwave, it throws everything it has
        // once: a pattern of its own that fills the water round it, wave after wave, with only gaps to stand in. Four
        // kinds: SPIRAL (lanes out from it, turning a step each wave), RIPPLES (bands out from it, then back in over the
        // gaps), RAIN (a checkerboard of discs round each diver, the squares changing each wave) and CROSS (lanes out
        // from it, square on and then cornerwise, by turns). DespWaves waves DespStep apart, from DespStart. When the
        // last has gone in it is spent (THE OPENING), so the divers who lived through it get their chance.
        public const int DespStart = 260, DespWaves = 4, DespStep = 75, DespDmin = 9, DespDmax = 15, DespStun = 45;
        public const float DespReach = 26f;
        const int DespSpiral = 0, DespRipples = 1, DespRain = 2, DespCross = 3;

        static void DespOf(PitLeviathan l, out int kind, out string name, out DamageDef how, out Color col)
        {
            switch (l.GetType().Name)
            {
                case "LanternThief": kind = DespSpiral; name = "the lamp swings"; how = DamageDefOf.Burn; col = new Color(0.45f, 0.75f, 1f); return;
                case "GrottoBull": kind = DespRain; name = "the cave comes down"; how = DamageDefOf.Blunt; col = new Color(0.75f, 0.9f, 1f); return;
                case "Ironfoot": kind = DespCross; name = "every vent at once"; how = DamageDefOf.Burn; col = new Color(1f, 0.5f, 0.2f); return;
                case "AmberSleeper": kind = DespRipples; name = "the tide of resin"; how = DamageDefOf.Blunt; col = new Color(1f, 0.75f, 0.3f); return;
                case "WreckBorer": kind = DespCross; name = "the hull splits"; how = DamageDefOf.Cut; col = new Color(0.8f, 0.7f, 0.55f); return;
                case "LashViper": kind = DespSpiral; name = "the lashes sweep"; how = DamageDefOf.Cut; col = new Color(0.6f, 1f, 0.4f); return;
                case "SteepleCrab": kind = DespRipples; name = "the full peal"; how = DamageDefOf.Blunt; col = new Color(1f, 0.85f, 0.5f); return;
                case "OldJaw": kind = DespRain; name = "the bones fall"; how = DamageDefOf.Bite; col = new Color(0.9f, 0.85f, 0.7f); return;
                case "Listener": kind = DespRipples; name = "the great ping"; how = DamageDefOf.Blunt; col = new Color(0.6f, 0.8f, 1f); return;
                case "ZodiacRay": kind = DespRain; name = "the sky falls"; how = DamageDefOf.Burn; col = new Color(1f, 0.9f, 0.5f); return;
                case "TheOther": kind = DespSpiral; name = "the mirror turns"; how = DamageDefOf.Cut; col = new Color(0.85f, 0.8f, 1f); return;
                case "Hoardmother": kind = DespSpiral; name = "all her arms sweep"; how = DamageDefOf.Blunt; col = new Color(1f, 0.55f, 0.6f); return;
                case "Stormwing": kind = DespRain; name = "the whole storm breaks"; how = DamageDefOf.Burn; col = new Color(0.7f, 0.82f, 1f); return;
                case "Cantor": kind = DespRipples; name = "the last hymn"; how = DamageDefOf.Blunt; col = new Color(0.85f, 0.78f, 1f); return;
                case "Lightcatcher": kind = DespSpiral; name = "the prism turns"; how = DamageDefOf.Burn; col = new Color(0.85f, 0.95f, 1f); return;
                case "PitchWyrm": kind = DespRain; name = "the pits boil over"; how = DamageDefOf.Burn; col = new Color(1f, 0.55f, 0.2f); return;
                case "Smasher": kind = DespRipples; name = "the water breaks"; how = DamageDefOf.Blunt; col = new Color(0.65f, 0.92f, 1f); return;
                case "Shroud": kind = DespSpiral; name = "the curtains sweep"; how = DamageDefOf.Burn; col = new Color(1f, 0.45f, 0.55f); return;
                case "Vesper": kind = DespRain; name = "the snow lights up"; how = DamageDefOf.Burn; col = new Color(0.45f, 0.7f, 1f); return;
                case "Clearblood": kind = DespCross; name = "every brinicle falls"; how = DamageDefOf.Frostbite; col = new Color(0.82f, 0.94f, 1f); return;
                case "Fleeceworm": kind = DespRain; name = "every spring boils"; how = DamageDefOf.Burn; col = new Color(1f, 0.9f, 0.35f); return;
                case "CinderIguana": kind = DespRipples; name = "the whole floor steams"; how = DamageDefOf.Burn; col = new Color(1f, 0.45f, 0.2f); return;
                case "Chainmother": kind = DespSpiral; name = "the chain whirls"; how = DamageDefOf.Burn; col = new Color(1f, 0.5f, 0.75f); return;
                case "Glory": kind = DespRain; name = "every crystal lets go its light"; how = DamageDefOf.Burn; col = new Color(0.45f, 0.95f, 0.45f); return;
                case "Undertaker": kind = DespRain; name = "the whale's ribs come down"; how = DamageDefOf.Blunt; col = new Color(0.95f, 0.9f, 0.78f); return;
                case "Fourlegs": kind = DespRipples; name = "the lake overflows"; how = DamageDefOf.Burn; col = new Color(0.75f, 0.88f, 0.95f); return;
                case "RoadMother": kind = DespSpiral; name = "every coil at once"; how = DamageDefOf.Blunt; col = new Color(1f, 0.92f, 0.55f); return;
                case "Bloodletter": kind = DespRipples; name = "the heart starts again"; how = DamageDefOf.Blunt; col = new Color(0.85f, 0.15f, 0.15f); return;
                case "Shusher": kind = DespCross; name = "the whole library falls"; how = DamageDefOf.Blunt; col = new Color(0.2f, 0.22f, 0.32f); return;
                case "OldBlue": kind = DespRain; name = "everything on the stove boils over"; how = DamageDefOf.Burn; col = new Color(0.9f, 0.3f, 0.2f); return;
                case "LastExpress": kind = DespCross; name = "every line in the station runs at once"; how = DamageDefOf.Blunt; col = new Color(0.25f, 0.25f, 0.3f); return;
                case "OldLight": kind = DespSpiral; name = "the lamp turns and turns"; how = DamageDefOf.Burn; col = new Color(0.85f, 0.2f, 0.2f); return;
                case "Knell": kind = DespRain; name = "every bell on the field comes down"; how = DamageDefOf.Blunt; col = new Color(0.55f, 0.62f, 0.58f); return;
                case "Showcase": kind = DespCross; name = "every tank in the aquarium breaks at once"; how = DamageDefOf.Cut; col = new Color(0.55f, 0.7f, 0.45f); return;
                case "OldSoak": kind = DespRipples; name = "every pool in the bathhouse boils over at once"; how = DamageDefOf.Burn; col = new Color(0.92f, 0.95f, 0.95f); return;
                case "HighDiver": kind = DespRain; name = "it dives off every board at once"; how = DamageDefOf.Blunt; col = new Color(0.15f, 0.25f, 0.5f); return;
                case "LeadingLady": kind = DespRipples; name = "the whole house rises"; how = DamageDefOf.Blunt; col = new Color(0.95f, 0.78f, 0.3f); return;
                case "PaintedMare": kind = DespSpiral; name = "the carousel spins off its pin"; how = DamageDefOf.Blunt; col = new Color(0.85f, 0.15f, 0.15f); return;
                case "OrchardFather": kind = DespRain; name = "every egg in the orchard drops at once"; how = DamageDefOf.Blunt; col = new Color(1f, 0.55f, 0.6f); return;
                case "Unclaimed": kind = DespRain; name = "the whole store's worth of lost things comes down off the shelves at once"; how = DamageDefOf.Blunt; col = new Color(0.95f, 0.85f, 0.6f); return;
                case "Firmament": kind = DespRain; name = "every star in its sky falls at once"; how = DamageDefOf.Burn; col = new Color(1f, 0.95f, 0.7f); return;
                case "ReturnToSender": kind = DespRain; name = "every pigeonhole in the hall empties at once"; how = DamageDefOf.Cut; col = new Color(0.95f, 0.92f, 0.8f); return;
                case "OldBogey": kind = DespSpiral; name = "every mobile in the nursery spins at once"; how = DamageDefOf.Blunt; col = new Color(0.8f, 0.6f, 0.4f); return;
                case "Swallow": kind = DespRipples; name = "the whole bright floor ripples at once"; how = DamageDefOf.Blunt; col = new Color(0.35f, 0.55f, 1f); return;
                case "Glazier": kind = DespRain; name = "the whole glasshouse roof comes down at once"; how = DamageDefOf.Cut; col = new Color(0.78f, 0.95f, 1f); return;
                case "Bishop": kind = DespCross; name = "the whole cathedral is blessed at once"; how = DamageDefOf.Burn; col = new Color(1f, 0.7f, 0.72f); return;
                case "Mourner": kind = DespRipples; name = "every stone diver in the rings turns to her"; how = DamageDefOf.Blunt; col = new Color(0.85f, 0.85f, 0.82f); return;
                case "Chaperone": kind = DespSpiral; name = "the whole ball turns at once"; how = DamageDefOf.Blunt; col = new Color(0.2f, 0.55f, 0.65f); return;
                case "Midnight": kind = DespRipples; name = "every bell at once"; how = DamageDefOf.Blunt; col = new Color(0.75f, 0.85f, 1f); return;
                case "Sounder": kind = DespCross; name = "every lead at once"; how = DamageDefOf.Blunt; col = new Color(0.7f, 0.72f, 0.78f); return;
                case "Skyhorn": kind = DespRipples; name = "the whole song at once"; how = DamageDefOf.Blunt; col = new Color(0.7f, 0.5f, 1f); return;
                case "Groundskeeper": kind = DespCross; name = "every hedge at once"; how = DamageDefOf.Cut; col = new Color(0.85f, 0.7f, 0.35f); return;
                case "Tongue": kind = DespRain; name = "the roof of the mouth comes down"; how = DamageDefOf.Bite; col = new Color(0.95f, 0.5f, 0.55f); return;
                case "Widower": kind = DespSpiral; name = "the whole basket turns"; how = DamageDefOf.Cut; col = new Color(0.7f, 0.85f, 0.95f); return;
                case "Quern": kind = DespRipples; name = "the beds snap shut"; how = DamageDefOf.Blunt; col = new Color(0.95f, 0.85f, 0.6f); return;
                case "Barrenmaker": kind = DespCross; name = "it rolls every way at once"; how = DamageDefOf.Stab; col = new Color(0.62f, 0.4f, 0.85f); return;
                case "Skygazer": kind = DespSpiral; name = "the sky turns"; how = DamageDefOf.Burn; col = new Color(0.75f, 0.88f, 1f); return;
                default: kind = DespCross; name = "everything at once"; how = DamageDefOf.Blunt; col = new Color(1f, 0.4f, 0.3f); return;
            }
        }

        void Desperation(PitLeviathan l, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            if (p == null || !p.Spawned || p.Dead) return;
            int kind; string name; DamageDef how; Color col;
            DespOf(l, out kind, out name, out how, out col);
            Vector3 c = p.DrawPos;
            int last = DespStart;
            if (kind == DespSpiral)
            {
                float a0 = Rand.Range(0f, 360f), turn = Rand.Bool ? 15f : -15f;
                for (int w = 0; w < DespWaves; w++)
                {
                    int warn = DespStart + w * DespStep;
                    for (int k = 0; k < 6; k++)
                    {
                        Vector3 dir = Vector3Utility.FromAngleFlat(a0 + w * turn + k * 60f);
                        Lane(p, c + dir * 2.5f, c + dir * DespReach, 1.1f, warn, how, DespDmin, DespDmax, DespStun, col);
                    }
                    last = warn;
                }
            }
            else if (kind == DespRipples)
            {
                int warn = DespStart;
                for (int w = 0; w < DespWaves; w++) { float inner = 3f + w * 6f; Band(p, c, inner + 3f, inner, warn, how, DespDmin, DespDmax, DespStun, col); last = warn; warn += 50; }
                warn += 40;
                for (int w = DespWaves - 2; w >= 0; w--) { float inner = 6f + w * 6f; Band(p, c, inner + 3f, inner, warn, how, DespDmin, DespDmax, DespStun, col); last = warn; warn += 50; }
            }
            else if (kind == DespRain)
            {
                List<Pawn> ds = Divers(p, 32f);
                if (ds.Count > 4) ds.RemoveRange(4, ds.Count - 4);
                if (ds.Count == 0) ds.Add(null);
                for (int w = 0; w < 3; w++)
                {
                    int warn = DespStart + w * (DespStep + 10);
                    for (int d = 0; d < ds.Count; d++)
                    {
                        Vector3 at = ds[d] != null ? ds[d].DrawPos : c;
                        for (int i = -3; i <= 3; i++)
                            for (int j = -3; j <= 3; j++)
                            {
                                if (((i + j) & 1) != (w & 1) || i * i + j * j > 10) continue;
                                Vector3 q = at + new Vector3(i * 3.2f, 0f, j * 3.2f);
                                if (!q.ToIntVec3().InBounds(map)) continue;
                                Disc(p, q, 1.5f, warn, how, DespDmin, DespDmax, DespStun, col);
                            }
                    }
                    last = warn;
                }
            }
            else
            {
                float a0 = Rand.Range(0f, 90f);
                for (int w = 0; w < DespWaves; w++)
                {
                    int warn = DespStart + w * (DespStep + 5);
                    for (int k = 0; k < 4; k++)
                    {
                        Vector3 dir = Vector3Utility.FromAngleFlat(a0 + (w % 2 == 0 ? 0f : 45f) + k * 90f);
                        Lane(p, c + dir * 2f, c + dir * (DespReach + 2f), 1.6f, warn, how, DespDmin, DespDmax, DespStun, col);
                    }
                    last = warn;
                }
            }
            int now = Find.TickManager.TicksGame;
            openAt[l.Key] = now + last + 40;      // THE OPENING: spent, once the last wave has gone in
            int sn;                                // no signature and no move of its own over the top of it
            if (!sigNext.TryGetValue(l.Key, out sn) || sn < now + last + 40 + PitLeviathan.OpenLast) sigNext[l.Key] = now + last + 40 + PitLeviathan.OpenLast;
            if (r.nextMove < now + last) r.nextMove = now + last;
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2.6f), map, "*" + name.ToUpper() + "*", col, 5f);
            Messages.Message(l.Name.CapitalizeFirst() + " throws everything it has left: " + name + ". The marks fill the water round it wave after wave, and there are only gaps to stand in: find them, and stay in them, and when it is over it will be spent.",
                new LookTargets(p), MessageTypeDefOf.ThreatBig, false);
        }

        public void Warn(int kind, Vector3 a, Vector3 b, float r, int fire, Color color)
        {
            PitLeviathanMark m = new PitLeviathanMark();
            m.kind = kind; m.a = a; m.b = b; m.r = r; m.fire = fire; m.start = Find.TickManager.TicksGame; m.color = color;
            marks.Add(m);
        }

        // true if this pawn was already hit by the current lunge (once a second)
        public bool Hit(int id, int now)
        {
            int at;
            if (hits.TryGetValue(id, out at) && now - at < 60) return true;
            hits[id] = now;
            return false;
        }

        PitBiome Here()
        {
            int depth = CesspitLayers.DepthOf(map);
            return depth < 1 ? null : PitBiomes.Of(depth);
        }

        public override void MapComponentTick()
        {
            int now = Find.TickManager.TicksGame;
            if (now % 90 == 13) PitLoreNotes.Tick(map);      // LORE NOTES: the pages that give a summoning away (PitLoreNotes.cs)
            if (now % 2500 == 77)                              // THE BOWL AT THE GRAVESIDE (PitSlayer.cs, backlog 357)
                try { PitSlayer.Graveside(map); } catch (Exception e) { Log.ErrorOnce("[Open Seas] the bowl at the graveside: " + e, 81241324); }
            if (strikes.Count > 0)
            {
                try { TickStrikes(now); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a leviathan's shockwave: " + e, 81241319); strikes.Clear(); }
            }
            if (surges.Count > 0)
            {
                try { TickSurges(now); }      // THE SURGE (PitLeviathanSurge.cs)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a leviathan's surge run: " + e, 81241370); surges.Clear(); }
            }
            if (now % 30 != 7 && !Busy()) return;
            try
            {
                if (now % 30 == 7) Slow(now);
                for (int i = 0; i < PitLeviathan.All.Count; i++)
                {
                    PitLeviathan l = PitLeviathan.All[i];
                    PitLeviathanRecord r = PitLeviathans.Rec(l.Key);
                    if (r != null && r.pawn != null && r.pawn.Spawned && r.pawn.Map == map && !r.pawn.Dead) l.EveryTick(map, r, this);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a cesspit leviathan: " + e, 81241063); }
        }

        bool Busy()
        {
            for (int i = 0; i < PitLeviathan.All.Count; i++)
            {
                PitLeviathanRecord r = PitLeviathans.Rec(PitLeviathan.All[i].Key);
                if (r != null && r.pawn != null && r.pawn.Map == map && (r.move != 0 || r.inside != null)) return true;
                if (strikes.Count > 0) return true;
            }
            return false;
        }

        void Slow(int now)
        {
            if (map.mapPawns.FreeColonistsSpawnedCount == 0) { visitStart = -1; return; }
            if (visitStart < 0) visitStart = now;
            PitBiome b = Here();
            for (int i = 0; i < PitLeviathan.All.Count; i++)
            {
                PitLeviathan l = PitLeviathan.All[i];
                PitLeviathanRecord r = PitLeviathans.Rec(l.Key);
                if (r == null) continue;
                if (r.pawn != null)
                {
                    if (r.pawn.Map != map && r.pawn.MapHeld != map) continue;
                    if (r.pawn.Dead)
                    {
                        Corpse body = r.pawn.Corpse;
                        if (r.inside != null) PitLeviathan.Spit(r, false);
                        try { PitSlayer.Record(r, map, r.pawn, now); }       // THE SLAYER AT THE COUNTER (PitSlayer.cs)
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] the slayer of a leviathan: " + e, 81241233); }
                        try { PitEyeInBrine.Taken(map, l, r, body); }       // THE EYE IN BRINE (PitEyeInBrine.cs, backlog 346)
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] a leviathan's eye put up in brine: " + e, 81241247); }
                        try { BarNightOfTheDeep.Slain(map, l, now); }       // THE NIGHT OF THE DEEP (BarNightOfTheDeep.cs, backlog 347)
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] the night of the deep: " + e, 81241265); }
                        r.slain++; if (r.firstSlainTick < 0) r.firstSlainTick = now; r.lastSlainTick = now; r.pawn = null; r.state = PitLeviathanRecord.Asleep; r.build = 0f; r.move = 0;
                        PitLeviathan.DropLure(r);
                        try { l.Slain(map, r, body); }
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] a cesspit leviathan slain: " + e, 81241064); }
                        continue;
                    }
                    if (!r.pawn.Spawned) { r.pawn = null; r.state = PitLeviathanRecord.Asleep; continue; }
                    try { Stand(l, r, now); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a leviathan's stand: " + e, 81241318); }
                    int before = r.nextMove;
                    l.Present(map, r, this);
                    if (r.pawn != null && r.phase >= 3 && r.nextMove != before && r.nextMove > now)      // its last stand: quicker between moves
                        r.nextMove = now + Mathf.RoundToInt((r.nextMove - now) * PitLeviathan.LastStandGap);
                    if (l.OwnFight) continue;          // its own fight: none of the framework's blows
                    try { Sign(l, r, now); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a leviathan's signature: " + e, 81241320); }
                    try { Opening(l, r, now); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a leviathan's opening: " + e, 81241334); }
                    try { Volley(l, r, now); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a leviathan's volley: " + e, 81241354); }
                    try { Surge(l, r, now); }      // THE SURGE (PitLeviathanSurge.cs)
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a leviathan's surge: " + e, 81241369); }
                    continue;
                }
                if (r.state != PitLeviathanRecord.Asleep && r.state != PitLeviathanRecord.Omen)
                {
                    // here, fleeing or leaving with no body (its layer was not kept): it is gone
                    r.state = PitLeviathanRecord.Asleep; r.move = 0; r.inside = null; r.build = 0f;
                    PitLeviathan.DropLure(r);
                }
                if (r.slain > 0 || b == null || b.key != l.Biome) continue;
                if (now % 250 >= 30) continue;
                l.BuildUp(map, r, this);
            }
            try { Trail(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a leviathan's trail: " + e, 81241355); }
            for (int i = marks.Count - 1; i >= 0; i--) if (now > marks[i].fire + 20) marks.RemoveAt(i);
        }

        // ---- drawing
        static Material ringMat, discMat, laneMat;
        static MaterialPropertyBlock block;
        static void Ensure()
        {
            if (ringMat != null) return;
            ringMat = new Material(ShaderDatabase.Transparent); ringMat.mainTexture = Tex(true);
            discMat = new Material(ShaderDatabase.Transparent); discMat.mainTexture = Tex(false);
            Texture2D lane = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            for (int y = 0; y < 32; y++)
                for (int x = 0; x < 32; x++)
                {
                    float e = Mathf.Min(x, 31 - x) / 6f;
                    lane.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(e) * (0.55f + 0.45f * ((x == 3 || x == 28) ? 1f : 0f))));
                }
            lane.Apply();
            laneMat = new Material(ShaderDatabase.Transparent); laneMat.mainTexture = lane;
            block = new MaterialPropertyBlock();
        }
        static Texture2D Tex(bool ring)
        {
            Texture2D t = new Texture2D(128, 128, TextureFormat.RGBA32, false);
            for (int y = 0; y < 128; y++)
                for (int x = 0; x < 128; x++)
                {
                    float d = new Vector2(x - 63.5f, y - 63.5f).magnitude / 63.5f;
                    float a = ring ? Mathf.Clamp01(1f - Mathf.Abs(d - 0.9f) / 0.08f) : (d > 1f ? 0f : 0.35f + 0.65f * Mathf.Clamp01((d - 0.85f) / 0.12f));
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            t.Apply();
            return t;
        }

        public override void MapComponentUpdate()
        {
            if (Find.CurrentMap != map) return;
            try
            {
                if (marks.Count > 0) DrawMarks();
                for (int i = 0; i < PitLeviathan.All.Count; i++)
                {
                    PitLeviathanRecord r = PitLeviathans.Rec(PitLeviathan.All[i].Key);
                    if (r == null || r.pawn == null || !r.pawn.Spawned || r.pawn.Map != map || !r.provoked) continue;
                    GenDraw.FillableBarRequest bar = default(GenDraw.FillableBarRequest);
                    bar.center = r.pawn.DrawPos + new Vector3(0f, 0.2f, 3.2f);
                    bar.size = new Vector2(4f, 0.22f);
                    bar.fillPercent = PitLeviathan.Hp(r.pawn);
                    bar.filledMat = SolidColorMaterials.SimpleSolidColorMaterial(PitLeviathan.Enraged(r) ? new Color(0.9f, 0.25f, 0.2f) : new Color(0.85f, 0.75f, 0.3f));
                    bar.unfilledMat = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.1f, 0.1f, 0.12f, 0.8f));
                    bar.margin = 0.04f;
                    bar.rotation = Rot4.North;
                    GenDraw.DrawFillableBar(bar);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing a cesspit leviathan's warnings: " + e, 81241065); }
        }

        void DrawMarks()
        {
            Ensure();
            float y = AltitudeLayer.MoteLow.AltitudeFor();
            int now = Find.TickManager.TicksGame;
            float time = Time.realtimeSinceStartup;
            for (int i = 0; i < marks.Count; i++)
            {
                PitLeviathanMark m = marks[i];
                if (now > m.fire) continue;
                float k = Mathf.Clamp01((now - m.start) / (float)Mathf.Max(1, m.fire - m.start));
                Color c = m.color;
                c.a = (0.25f + 0.45f * k) * (0.8f + 0.2f * Mathf.Sin(time * (6f + 10f * k)));
                block.SetColor(ShaderPropertyIDs.Color, c);
                if (m.kind == PitLeviathanMark.Lane)
                {
                    Vector3 d = m.b - m.a; d.y = 0f;
                    float len = d.magnitude;
                    if (len < 0.1f) continue;
                    Vector3 mid = (m.a + m.b) * 0.5f; mid.y = y;
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(mid, Quaternion.LookRotation(d / len), new Vector3(m.r * 2f + 1f, 1f, len)), laneMat, 0, null, 0, block);
                    // the fill creeping down the lane
                    Vector3 fillMid = m.a + d * (k * 0.5f); fillMid.y = y + 0.001f;
                    if (k > 0.02f) Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(fillMid, Quaternion.LookRotation(d / len), new Vector3(m.r * 2f + 1f, 1f, len * k)), discMat, 0, null, 0, block);
                }
                else
                {
                    Vector3 at = m.a; at.y = y;
                    float sz = m.r * 2f;
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, Quaternion.identity, new Vector3(sz, 1f, sz)), ringMat, 0, null, 0, block);
                    float inner = m.kind == PitLeviathanMark.Disc ? sz * (1f - k * 0.85f) : sz * k;
                    at.y = y + 0.001f;
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, Quaternion.identity, new Vector3(inner, 1f, inner)), m.kind == PitLeviathanMark.Disc ? ringMat : discMat, 0, null, 0, block);
                }
            }
        }
    }
}
