// The aquatic anomalies' framework. Every anomaly is a pawn with a TideEntity comp; the comp owns ONE behaviour
// object (a TideBehaviour subclass named in the def: <behaviour>OpenSeas.Tides.Species.Underfoot</behaviour>) that
// is the anomaly's whole mind: what it does when it arrives, every tick, what job it wants next (through the think
// tree OS_TideMind -> JobGiver_Tide), how it reacts to damage, study, capture and to the keepers at the shore
// stations. Each anomaly lives in its own file under Source/Tides/Species/ and its own defs file under
// Aquatic/Defs/Species/, so they can be built and changed independently. Shared helpers are in Kit.cs.
using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas.Tides
{
    public class TideProperties : CompProperties
    {
        public string species;              // short name, e.g. "Underfoot"
        public Type behaviour;              // a TideBehaviour subclass
        public ThingDef station;            // the shore station that tends it (may be null)
        public SoundDef call;               // a general "it is here" sound (optional)
        public SoundDef ambient;            // a looping sustainer played at its position while it is spawned (optional)
        public string rule;                 // one line shown on inspect: the rule that keeps it quiet
        public bool waterOnly;              // can never leave the water (Waves: stays in water)
        public bool arriveHostile;          // joins the Entities faction on arrival
        public int bodies = 1;              // how many pawns one arrival brings (the behaviour spawns the extras)
        public LongBodyProps longBody;      // a body many tiles long, trailing behind the pawn (LongBody.cs); null = a sprite on one tile
        public BigBodyProps bigBody;        // a painted body several tiles across, centred on the pawn (BigBody.cs)
        public SpreadBodyProps spreadBody;  // a body with no fixed shape, lying over many tiles: a slick, a shoal (SpreadBody.cs)
        public LifeProps life;              // one that stays the size of a person: how its sprite moves (Life.cs)
        public float mend = 6f;             // wounds close by themselves: hit points an hour for each point of the race's health scale (0 = never)
        public float landReach = -1f;       // how far from water it may go, cells: -1 = anywhere (the ones that walk like people), 0 = never out of it
        public TideProperties() { compClass = typeof(TideEntity); }
    }

    // ------------------------------------------------------------------ the behaviour base class
    public abstract class TideBehaviour : IExposable
    {
        public TideEntity comp;
        public Pawn Body { get { return comp.Body; } }
        public Map Map { get { return comp.parent.Map; } }
        public int Now { get { return Find.TickManager.TicksGame; } }
        public TideProperties Props { get { return comp.Settings; } }
        public const int Hour = 2500, Day = 60000;

        // Once, when it first appears on a map (incident or dev summon). Spawn companions, pick a mark, send a letter.
        public virtual void Arrive() { }
        // The arrival letter. Return null to send none.
        public virtual string ArrivalLetterText() { return Body.def.description; }
        public virtual LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatSmall; }
        // Every tick while spawned (keep it cheap).
        public virtual void Tick() { }
        // Every 60 ticks while spawned and not downed.
        public virtual void TickInterval() { }
        // What it wants to do next; null = fall through to idling.
        public virtual Job TryGiveJob() { return null; }
        public virtual string InspectExtra() { return null; }
        public virtual IEnumerable<Gizmo> Gizmos() { yield break; }
        public virtual void OnDamaged(DamageInfo dinfo, float amount) { }
        public virtual void OnKilled(Map map, DamageInfo? dinfo) { }
        public virtual void OnDowned() { }
        public virtual void OnStudied(Pawn studier) { }
        public virtual void OnSpawned(bool respawningAfterLoad) { }
        public virtual void OnDespawned(Map map) { }
        // Drawn each frame while visible on the current map (overlays, telegraphs). Optional.
        public virtual void DrawExtra() { }
        // For an anomaly with a long body: change how it lies (how much shows above water, swollen, coiled, risen).
        public virtual void BodyPose(BodyPose pose) { }
        public virtual void BigPose(BigPose pose) { }
        // Drawn with its big body, under it: what only this species has (the bell's tentacles). `held`: on a holding
        // platform `side` cells wide.
        public virtual void DrawBigExtra(Vector3 centre, float scale, float y, bool held, float side) { }
        // For a spread body: how many tiles it lies over now; and the drawing of it, which is all its own (SpreadBody.cs).
        public virtual void SpreadPose(SpreadPose pose) { }
        public virtual void DrawSpread(SpreadDraw d) { }
        // For one with <life>: what its sprite does besides breathing and walking (Life.cs).
        public virtual void LifePose(LifePose pose) { }

        // How far from the water it may go just now (see TideProperties.landReach). A species may change it with its mood.
        public virtual float LandReach { get { return Props.waterOnly ? 0f : Props.landReach; } }

        // --- the shore station ("keeper") interaction
        public virtual string ServiceLabel { get { return "Tend"; } }
        public virtual IEnumerable<KeyValuePair<string, int>> ServiceOptions() { yield return new KeyValuePair<string, int>(ServiceLabel, 0); }
        public virtual bool ReadyForService(out string reason) { reason = null; return true; }
        public virtual bool StationOperational(ShoreStation at) { return true; }
        // Take the price from around the station (TideKit.TakeNear); false = cannot pay (message shown by you).
        public virtual bool Pay(ShoreStation at, int reply) { return true; }
        // The keeper finished. Return true if this calms it for a while (comp.Settle(hours) does that for you).
        public virtual bool Service(Pawn worker, ShoreStation at, int reply) { comp.Settle(24); return true; }

        // Extra text for the "AI Minds" mod's pawn briefing (optional).
        public virtual string MindContext(Pawn about) { return null; }

        public virtual void ExposeData() { }
    }

    public class IdleBehaviour : TideBehaviour { }

    // ------------------------------------------------------------------ the comp
    public class TideEntity : ThingComp
    {
        public TideProperties Settings { get { return (TideProperties)props; } }
        public Pawn Body { get { return (Pawn)parent; } }
        public string Species { get { return Settings.species; } }

        TideBehaviour behaviour;
        public bool arrived;
        public int groupId = -1;               // bodies that arrived together share it (TideKit.Group)
        public IntVec3 home = IntVec3.Invalid; // the water it came out of
        public int quietUntil;                 // settled by a keeper until then
        public ShoreStation station;           // the station that settled it
        public int lastService = -1;
        public int lastStudy = -1;
        Sustainer ambient;

        public TideBehaviour Behaviour
        {
            get
            {
                if (behaviour == null)
                {
                    Type t = Settings.behaviour ?? typeof(IdleBehaviour);
                    try { behaviour = (TideBehaviour)Activator.CreateInstance(t); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] cannot create behaviour " + t + ": " + e.Message, t.GetHashCode()); behaviour = new IdleBehaviour(); }
                    behaviour.comp = this;
                }
                return behaviour;
            }
        }

        BigBody bigBody;
        public BigBody Big
        {
            get
            {
                if (bigBody == null && Settings.bigBody != null) bigBody = new BigBody(this, Settings.bigBody);
                return bigBody;
            }
        }

        // How far a cell is from the nearest part of its body (its own cell, for the ones that are only that).
        public float BodyDistance(IntVec3 c)
        {
            if (Big != null) return bigBody.DistanceTo(c);
            if (Long != null) return longBody.DistanceTo(c);
            if (Spread != null) return spreadBody.DistanceTo(c);
            return (c - Body.Position).LengthHorizontal;
        }

        // Is this cell part of it?
        public bool BodyCovers(IntVec3 c)
        {
            if (Big != null) return bigBody.Covers(c);
            if (Long != null) return longBody.Covers(c);
            if (Spread != null) return spreadBody.Covers(c);
            return c == Body.Position;
        }
        public bool HasBody { get { return Settings.longBody != null || Settings.bigBody != null || Settings.spreadBody != null; } }

        public LifeState lifeState;            // where its sprite is drawn relative to where it stands (Life.cs); not saved

        SpreadBody spreadBody;
        public SpreadBody Spread
        {
            get
            {
                if (spreadBody == null && Settings.spreadBody != null) spreadBody = new SpreadBody(this, Settings.spreadBody);
                return spreadBody;
            }
        }

        LongBody longBody;
        public LongBody Long
        {
            get
            {
                if (longBody == null && Settings.longBody != null) longBody = new LongBody(this, Settings.longBody);
                return longBody;
            }
        }

        public bool Quiet { get { return quietUntil > Find.TickManager.TicksGame; } }
        public void Settle(float hours) { quietUntil = Find.TickManager.TicksGame + Mathf.RoundToInt(hours * 2500f); }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref arrived, "tideArrived");
            Scribe_Values.Look(ref groupId, "tideGroup", -1);
            Scribe_Values.Look(ref home, "tideHome", IntVec3.Invalid);
            Scribe_Values.Look(ref quietUntil, "tideQuiet");
            Scribe_Values.Look(ref lastService, "tideService", -1);
            Scribe_Values.Look(ref lastStudy, "tideStudy", -1);
            Scribe_References.Look(ref station, "tideStation");
            Scribe_Deep.Look(ref behaviour, "tideMind");
            if (Scribe.mode == LoadSaveMode.PostLoadInit && behaviour != null) behaviour.comp = this;
        }

        // Called by the incident, the dev summon and the comp itself the first time it ticks on a map.
        public void Arrive()
        {
            if (arrived || !parent.Spawned) return;
            arrived = true;
            if (!home.IsValid) home = parent.Position;
            if (groupId < 0) groupId = TideKit.NewGroup();          // (one spawned any other way than its arrival: still a crew of its own)
            if (Settings.arriveHostile) TideKit.MakeHostile(Body);
            try { Behaviour.Arrive(); }
            catch (Exception e) { Log.Error("[Open Seas] " + Species + " arrival: " + e); }
        }

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            try { Behaviour.OnSpawned(respawningAfterLoad); } catch (Exception e) { Log.ErrorOnce("[Open Seas] " + Species + " spawn: " + e, Species.GetHashCode() ^ 0x51); }
        }

        public override void PostDeSpawn(Map map, DestroyMode mode = DestroyMode.Vanish)
        {
            base.PostDeSpawn(map, mode);
            EndAmbient();
            if (longBody != null) longBody.Clear();
            if (bigBody != null) bigBody.Clear();
            if (spreadBody != null) spreadBody.Clear();
            try { Behaviour.OnDespawned(map); } catch (Exception e) { Log.ErrorOnce("[Open Seas] " + Species + " despawn: " + e, Species.GetHashCode() ^ 0x52); }
        }

        // When it last thought, and how often it is really ticked (mods that throttle map ticks skip some ticks, and a
        // mind that only thought on exact multiples of 60 could then never think at all).
        public string lastJobFrom;
        public int lastThink = -1, lastCompTick = -1, ticksSince, lastCoverageTicks, lastCoverageSpan;
        public bool drivenByMap;

        public override void CompTick()
        {
            base.CompTick();
            Drive(false);
        }

        // One step of its mind: from its own tick, or from the map (TideDriver) when its own ticks have stalled.
        public void Drive(bool fromMap)
        {
            if (!parent.Spawned || Body.Dead) { EndAmbient(); return; }
            int now = Find.TickManager.TicksGame;
            if (!fromMap) { lastCompTick = now; ticksSince++; }
            drivenByMap = fromMap;
            if (lastThink < 0 || lastThink > now) lastThink = now - (parent.thingIDNumber % 60);
            bool think = now - lastThink >= 60;
            if (!arrived && think) Arrive();
            try
            {
                Behaviour.Tick();
                if (think)
                {
                    lastCoverageTicks = ticksSince; lastCoverageSpan = now - lastThink; ticksSince = 0;
                    lastThink = now;
                    Mend();
                    if (parent.Spawned && !Body.Dead) Leash();
                    if (parent.Spawned && !Body.Dead && !Body.Downed) Behaviour.TickInterval();
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] " + Species + " tick: " + e, Species.GetHashCode() ^ 0x53); }
            try { if (Long != null) longBody.Tick(); if (Big != null) bigBody.Tick(); if (Spread != null) spreadBody.Tick(); if (Settings.life != null) TideLife.Tick(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] " + Species + " body: " + e, Species.GetHashCode() ^ 0x59); }
            MaintainAmbient();
        }

        void MaintainAmbient()
        {
            SoundDef def = Settings.ambient;
            if (def == null) return;
            if (Body.Downed || Find.CurrentMap != parent.Map) { EndAmbient(); return; }
            if (ambient == null || ambient.Ended) ambient = def.TrySpawnSustainer(SoundInfo.InMap(new TargetInfo(parent), MaintenanceType.PerTick));
            if (ambient != null) ambient.Maintain();
        }

        void EndAmbient() { if (ambient != null && !ambient.Ended) ambient.End(); ambient = null; }

        // A thing of the sea keeps to it. One that may not go far from the water (LandReach) is slow and soft while it
        // is on dry ground, and when it has gone further than it may (a chase, a path that cut across a headland) it
        // drops what it is doing and goes back. The jobs themselves are bounded too (TideKit.Bound).
        static HediffDef beachedDef;
        static bool beachedLooked;
        int returnUntil;

        void Leash()
        {
            Pawn b = Body;
            Map map = b.Map;
            if (map == null || b.health == null) return;
            float reach = Behaviour.LandReach;
            if (!beachedLooked) { beachedLooked = true; beachedDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Beached"); }
            bool moves = b.def.GetStatValueAbstract(StatDefOf.MoveSpeed) > 0.01f;      // (the ones that never move lie where they arrived)
            bool dry = reach >= 0f && moves && !TideKit.Wet(b.Position, map);
            if (beachedDef != null)
            {
                Hediff h = b.health.hediffSet.GetFirstHediffOfDef(beachedDef, false);
                if (dry && h == null) b.health.AddHediff(beachedDef, null, null, null);
                else if (!dry && h != null) b.health.RemoveHediff(h);
            }
            if (!dry || b.Downed || b.jobs == null) return;
            if (TideKit.NearWater(b.Position, map, reach > 0f ? reach + 1f : 0f)) return;
            int now = Find.TickManager.TicksGame;
            Job cur = b.CurJob;
            if (now < returnUntil && cur != null && cur.def == JobDefOf.Goto && cur.targetA.IsValid && TideKit.Wet(cur.targetA.Cell, map)) return;   // on its way back
            IntVec3 w = TideKit.NearestWater(map, b.Position, 45);
            if (!w.IsValid || !w.Walkable(map) || !b.CanReach(w, PathEndMode.OnCell, Danger.Deadly)) return;
            returnUntil = now + 600;
            lastJobFrom = "the shore (it had gone too far from the water)";
            b.jobs.StartJob(TideKit.Goto(w, LocomotionUrgency.Jog, 600), JobCondition.InterruptForced, null, false, true);
        }

        // Its wounds close by themselves, a little every time it thinks (every 60 ticks): the worst one first. Scars
        // and lost parts stay. A big one mends as many hit points an hour as a small one in proportion to its size.
        void Mend()
        {
            float rate = Settings.mend;
            if (rate <= 0f || Body.health == null || Body.health.hediffSet == null) return;
            if (Body.Downed) rate *= 0.25f;        // down, it mends slowly: there is time to bind it and carry it off
            float left = rate * Body.RaceProps.baseHealthScale * 60f / 2500f;
            List<Hediff> all = Body.health.hediffSet.hediffs;
            for (int pass = 0; pass < 3 && left > 0.001f; pass++)
            {
                Hediff_Injury worst = null;
                for (int i = 0; i < all.Count; i++)
                {
                    Hediff_Injury inj = all[i] as Hediff_Injury;
                    if (inj == null || inj.Severity <= 0f || inj.IsPermanent()) continue;
                    if (worst == null || inj.Severity > worst.Severity) worst = inj;
                }
                if (worst == null) return;
                float take = Mathf.Min(left, worst.Severity);
                worst.Heal(take);
                left -= take;
            }
        }

        public override void PostPostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
        {
            base.PostPostApplyDamage(dinfo, totalDamageDealt);
            if (!parent.Spawned) return;
            try
            {
                Behaviour.OnDamaged(dinfo, totalDamageDealt);
                if (Body.Downed) Behaviour.OnDowned();
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] " + Species + " damage: " + e, Species.GetHashCode() ^ 0x54); }
        }

        public override void Notify_Killed(Map prevMap, DamageInfo? dinfo = null)
        {
            base.Notify_Killed(prevMap, dinfo);
            EndAmbient();
            if (longBody != null) longBody.Clear();
            if (bigBody != null) bigBody.Clear();
            if (spreadBody != null) spreadBody.Clear();
            try { Behaviour.OnKilled(prevMap, dinfo); } catch (Exception e) { Log.ErrorOnce("[Open Seas] " + Species + " death: " + e, Species.GetHashCode() ^ 0x55); }
        }

        public void Studied(Pawn studier)
        {
            int now = Find.TickManager.TicksGame;
            if (lastStudy >= 0 && now - lastStudy < 2500) return;
            lastStudy = now;
            try { Behaviour.OnStudied(studier); } catch (Exception e) { Log.ErrorOnce("[Open Seas] " + Species + " study: " + e, Species.GetHashCode() ^ 0x56); }
        }

        public override string CompInspectStringExtra()
        {
            string s = Settings.rule;
            string extra = null;
            try { extra = Behaviour.InspectExtra(); } catch (Exception) { }
            if (!extra.NullOrEmpty()) s = s.NullOrEmpty() ? extra : s + "\n" + extra;
            if (Prefs.DevMode && parent.Spawned)
            {
                int now = Find.TickManager.TicksGame;
                s += "\n[dev] mind: " + (Settings.behaviour == null ? "none" : Settings.behaviour.Name) + (arrived ? "" : " (not arrived)")
                    + "; ticked " + lastCoverageTicks + "/" + lastCoverageSpan + " ticks; thought " + (lastThink < 0 ? "never" : (now - lastThink) + " ticks ago")
                    + (drivenByMap ? "; driven by the map (its own ticks stalled)" : "")
                    + "; job " + (Body.CurJob == null ? "none" : Body.CurJob.def.defName) + " from " + (lastJobFrom ?? "?") + "; " + (Body.Faction == null ? "neutral" : Body.Faction.Name);
            }
            if (parent.Spawned && Quiet) s += "\nSettled for " + ((quietUntil - Find.TickManager.TicksGame + 2499) / 2500) + " h" + (station != null ? " (" + station.LabelShort + ")" : "");
            return s;
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo g in base.CompGetGizmosExtra()) yield return g;
            IEnumerable<Gizmo> mine = null;
            try { mine = Behaviour.Gizmos(); } catch (Exception) { }
            if (mine != null) foreach (Gizmo g in mine) yield return g;
        }

        public override void PostDraw()
        {
            base.PostDraw();
            try { if (Settings.life != null) TideLife.Draw(this); Behaviour.DrawExtra(); } catch (Exception e) { Log.ErrorOnce("[Open Seas] " + Species + " draw: " + e, Species.GetHashCode() ^ 0x57); }
        }
    }

    // ------------------------------------------------------------------ the think tree hook
    public class JobGiver_Tide : ThinkNode_JobGiver
    {
        protected override Job TryGiveJob(Pawn pawn)
        {
            TideEntity c = pawn.TryGetComp<TideEntity>();
            if (c == null || !pawn.Spawned || pawn.Map == null) return null;
            // Down: it lies where it fell. (Its body is drawn as ever, so without this it was handed walks it could
            // not take, and the game logged "tried to path while downed" for each.)
            if (pawn.Downed) { c.lastJobFrom = "being down"; return JobMaker.MakeJob(JobDefOf.Wait_Downed); }
            if (!c.arrived) c.Arrive();
            try
            {
                Job j = TideKit.Bound(c, c.Behaviour.TryGiveJob());
                c.lastJobFrom = j == null ? "drift/idle" : "its mind";
                // A Goto to the cell it already stands on ends at once and the think tree asks again in the same tick
                // (the "10 jobs in one tick" error): wait a moment instead.
                if (j != null && (j.def == JobDefOf.Goto || j.def == JobDefOf.GotoWander) && j.targetA.IsValid && !j.targetA.HasThing && j.targetA.Cell == pawn.Position)
                    return TideKit.Wait(60);
                return j;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] " + c.Species + " job: " + e, c.Species.GetHashCode() ^ 0x58); return null; }
        }
    }

    // The root of its think tree: nothing is thought at all while it is not on a map. (One that goes under the sea is
    // taken off the map in the middle of its own tick, and the rest of that tick still asked it for a job: every job
    // then failed for want of a map and the game left it "jobless".)
    public class ThinkNode_TideOnMap : ThinkNode_Conditional
    {
        protected override bool Satisfied(Pawn pawn) { return pawn != null && pawn.Spawned && pawn.Map != null; }
    }

    // Fallback when the behaviour has nothing to do: drift around its home water (or stand still if it cannot move).
    public class JobGiver_TideDrift : ThinkNode_JobGiver
    {
        protected override Job TryGiveJob(Pawn pawn)
        {
            if (pawn.RaceProps.doesntMove || pawn.Downed || !pawn.Spawned || pawn.Map == null) return null;
            TideEntity c = pawn.TryGetComp<TideEntity>();
            IntVec3 home = c != null && c.home.IsValid ? c.home : pawn.Position;
            IntVec3 to;
            if (!TideKit.TryWaterCellNear(pawn.Map, home, 10, pawn, out to) || to == pawn.Position) return null;
            Job j = JobMaker.MakeJob(JobDefOf.GotoWander, to);
            j.locomotionUrgency = LocomotionUrgency.Walk;
            j.expiryInterval = 900;
            return j;
        }
    }

    // ------------------------------------------------------------------ patches the framework needs
    [StaticConstructorOnStartup]
    public static class TideIntegration
    {
        static TideIntegration()
        {
            var h = new Harmony("local.openseas.aquatic");
            try
            {
                var study = AccessTools.Method(typeof(CompStudiable), "Study", new Type[] { typeof(Pawn), typeof(float), typeof(float) });
                if (study != null) h.Patch(study, postfix: new HarmonyMethod(typeof(TideIntegration), "AfterStudy"));
                // Waves: anomalies never sink; the water-only ones never leave the water.
                Type api = AccessTools.TypeByName("RimWorldWaves.WavesApi");
                if (api != null)
                {
                    var afloat = AccessTools.Method(api, "AddKeepsAfloat");
                    if (afloat != null) { Func<Pawn, bool> f = IsTide; afloat.Invoke(null, new object[] { f }); }
                    var stays = AccessTools.Method(api, "AddStaysInWater");
                    if (stays != null) { Func<Pawn, bool> f = WaterOnly; stays.Invoke(null, new object[] { f }); }
                }
                // Ocean Overhaul: they breathe water.
                var canOpen = AccessTools.Method(typeof(Building_Door), "PawnCanOpen", new[] { typeof(Pawn) });
                if (canOpen != null) h.Patch(canOpen, postfix: new HarmonyMethod(typeof(TideIntegration), "DoorOpen_Post"));
                var breathe = AccessTools.Method(AccessTools.TypeByName("Mermaid.SpeciesProfile"), "WaterBreathing", new[] { typeof(Pawn) });
                if (breathe != null) h.Patch(breathe, postfix: new HarmonyMethod(typeof(TideIntegration), "Breathe_Post"));
                var mind = AccessTools.TypeByName("AIMinds.WorldBriefing");
                var self = mind == null ? null : AccessTools.Method(mind, "BuildSelf", new Type[] { typeof(Pawn) });
                if (self != null) h.Patch(self, postfix: new HarmonyMethod(typeof(TideIntegration), "AddMindContext"));
            }
            catch (Exception e) { Log.Error("[Open Seas] aquatic anomalies setup: " + e); }
        }

        public static bool IsTide(Pawn p) { return p != null && p.TryGetComp<TideEntity>() != null; }

        // The Shipmates walk the colony like they stowed its cargo themselves: no door is shut to them.
        static ThingDef shipmatesDef;
        static bool shipmatesLooked;
        static void DoorOpen_Post(Pawn p, ref bool __result)
        {
            if (__result || p == null) return;
            if (!shipmatesLooked) { shipmatesLooked = true; shipmatesDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Tide_Shipmates"); }
            if (shipmatesDef != null && p.def == shipmatesDef && !p.Downed) __result = true;
        }
        static bool WaterOnly(Pawn p) { TideEntity c = p == null ? null : p.TryGetComp<TideEntity>(); return c != null && c.Settings.waterOnly; }

        static void Breathe_Post(Pawn __0, ref float __result) { if (IsTide(__0)) __result = 1f; }

        public static void AfterStudy(CompStudiable __instance, Pawn studier, float anomalyKnowledgeAmount)
        {
            if (anomalyKnowledgeAmount <= 0 || studier == null) return;
            TideEntity c = __instance.parent.TryGetComp<TideEntity>();
            if (c != null) c.Studied(studier);
        }

        public static void AddMindContext(Pawn p, ref string __result)
        {
            if (p == null || !p.Spawned) return;
            foreach (Pawn other in p.Map.mapPawns.AllPawnsSpawned)
            {
                TideEntity c = other.TryGetComp<TideEntity>();
                if (c == null) continue;
                string s = null;
                try { s = c.Behaviour.MindContext(p); } catch (Exception) { }
                if (!s.NullOrEmpty()) __result += "\n" + s;
            }
        }
    }
}
