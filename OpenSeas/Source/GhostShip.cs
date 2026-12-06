// The ghost ship, an anomaly.
//  - Board it while its ghost is aboard and the first of yours on deck is taken: the ghost crew go up like smoke, and
//    your pawn walks to the helm - spectral, beyond your orders, beyond harm (nothing wounds it, it needs nothing).
//    The ship sails the sea for good with them at the helm. Sink the ship and the hold breaks: they come back to you,
//    in the water where it went down.
//  - It is an entity of the codex (Anomaly): seen once, it is in the codex; switched to "study from afar", your
//    researchers watch it from the shore (any spot with a clear view within 30 cells) once a day, for knowledge.
//  - A great green glowing fog drifts around it, and while it is on the map the light goes dim and green.
// C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace OpenSeas
{
    public static class GhostShip
    {
        static HediffDef hauntedDef;
        public static HediffDef Haunted { get { if (hauntedDef == null) hauntedDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Haunted"); return hauntedDef; } }

        public static bool IsHaunted(Pawn p) { return p != null && Haunted != null && p.health != null && p.health.hediffSet.HasHediff(Haunted); }

        public static void Patch(Harmony h, List<string> notes)
        {
            var pre = AccessTools.Method(typeof(Pawn), "PreApplyDamage");
            if (pre != null) h.Patch(pre, new HarmonyMethod(typeof(GhostShip), "Damage_Pre") { priority = Priority.First });
            var kill = AccessTools.Method(typeof(Pawn), "Kill");
            if (kill != null) h.Patch(kill, new HarmonyMethod(typeof(GhostShip), "Kill_Pre") { priority = Priority.First });
            notes.Add("the ghost ship haunts");
        }

        // nothing wounds the haunted, and they do not die
        static bool Damage_Pre(Pawn __instance, ref bool absorbed)
        {
            if (!IsHaunted(__instance)) return true;
            absorbed = true;
            return false;
        }
        static bool Kill_Pre(Pawn __instance) { return !IsHaunted(__instance); }

        // ------------------------------------------------------------------ the ship's mind (from ShipBrains)
        public static void Think(ShipRecord r, Map map, int now)
        {
            Pawn ship = r.ship;
            Map deck = Decks.DeckOf(ship);
            if (ModsConfig.AnomalyActive) Discover(ship);
            // its crew are ghosts, all of them
            foreach (Pawn g in ShipSpawner.CrewOf(ship))
                if (g.Faction != Faction.OfPlayer && g.RaceProps != null && g.RaceProps.Humanlike && !Ghostly.IsGhost(g)) { ShipEncounters.Haunt(g); try { g.Drawer.renderer.SetAllGraphicsDirty(); } catch { } }

            if (r.haunted == null)
            {
                Pawn taken = deck == null ? null : deck.mapPawns.AllPawnsSpawned.FirstOrDefault(p => p.Faction == Faction.OfPlayer && p.RaceProps != null && p.RaceProps.Humanlike && !p.Dead && !p.Downed);
                if (taken != null) { Take(r, taken, deck); return; }
            }
            else Keep(r);

            // it sails the sea, slowly, for good
            if (Moving(ship) || now < r.timer) return;
            IntVec3 c;
            if (ShipBrains.CruiseSpot(map, ship, 80f, 200f, out c) || ShipBrains.CruiseSpot(map, ship, 25f, 60f, out c)) PirateShips.Sail(ship, c);
            r.timer = now + Rand.Range(2500, 6000);
        }

        static bool Moving(Pawn ship) { return PirateShips.IsMoving(ship); }

        static void Take(ShipRecord r, Pawn p, Map deck)
        {
            Pawn ship = r.ship;
            // the ghost crew go up like smoke
            foreach (Pawn g in ShipSpawner.CrewOf(ship).Where(x => x != p && x.Faction != Faction.OfPlayer && Ghostly.IsGhost(x)).ToList())
            {
                try { if (g.Spawned) FleckMaker.ThrowSmoke(g.DrawPos, g.Map, 1.5f); g.Destroy(DestroyMode.Vanish); } catch { }
            }
            r.haunted = p;
            r.hauntedFrom = p.Faction;
            try { Lord l = p.GetLord(); if (l != null) l.RemovePawn(p); } catch { }
            try { if (p.drafter != null) p.drafter.Drafted = false; } catch { }
            p.health.AddHediff(Haunted);
            try { p.SetFaction(ship.Faction ?? Faction.OfAncients); } catch { }
            try { p.Drawer.renderer.SetAllGraphicsDirty(); } catch { }
            ShipSpawner.EnsureCaptain(ship, deck, p.Faction, null, null);      // to the helm
            Vector3 at = p.Spawned ? p.DrawPos : ship.DrawPos;
            for (int i = 0; i < 6; i++) FleckMaker.ThrowSmoke(at + new Vector3(Rand.Range(-1f, 1f), 0f, Rand.Range(-1f, 1f)), ship.Map, 2f);
            Find.LetterStack.ReceiveLetter("Taken by the ghost ship", p.NameShortColored.Resolve() + " stepped aboard " + ship.LabelShort + " and the ghosts went up like smoke - and " + p.NameShortColored.Resolve()
                + " walked to the helm.\n\nThere is no answer when you call. " + p.NameShortColored.Resolve() + " is part of the ship now: beyond your orders and beyond harm, sailing it for good.\n\nOnly if the ship goes down will the hold break.",
                LetterDefOf.NegativeEvent, p);
        }

        // the haunted want for nothing
        static void Keep(ShipRecord r)
        {
            Pawn p = r.haunted;
            if (p == null || p.Destroyed) return;
            try
            {
                if (p.needs != null)
                {
                    if (p.needs.food != null) p.needs.food.CurLevel = p.needs.food.MaxLevel;
                    if (p.needs.rest != null) p.needs.rest.CurLevel = p.needs.rest.MaxLevel;
                    if (p.needs.joy != null) p.needs.joy.CurLevel = Mathf.Max(p.needs.joy.CurLevel, 0.6f);
                }
            }
            catch { }
        }

        // The ship is gone (sunk, destroyed): the hold breaks.
        public static void Released(ShipRecord r)
        {
            Pawn p = r.haunted;
            if (p == null || p.Dead) return;
            try
            {
                Hediff h = Haunted == null ? null : p.health.hediffSet.GetFirstHediffOfDef(Haunted);
                if (h != null) p.health.RemoveHediff(h);
                Faction back = r.hauntedFrom ?? Faction.OfPlayer;
                if (p.Faction != back) p.SetFaction(back);
                if (!p.Spawned && r.lastSeen.IsValid && r.lastMap != null && Find.Maps.Contains(r.lastMap))
                {
                    try { if (p.ParentHolder is ThingOwner) ((ThingOwner)p.ParentHolder).Remove(p); } catch { }
                    if (!p.Spawned && !p.Destroyed) GenSpawn.Spawn(p, CellFinder.StandableCellNear(r.lastSeen, r.lastMap, 8) , r.lastMap);
                }
                try { p.Drawer.renderer.SetAllGraphicsDirty(); } catch { }
                Find.LetterStack.ReceiveLetter("The hold is broken", "The ghost ship has gone down, and " + p.NameShortColored.Resolve() + " is free of it - cold, shaking, and very much alive.", LetterDefOf.PositiveEvent, p.Spawned ? new LookTargets(p) : LookTargets.Invalid);
            }
            catch (Exception e) { Log.Warning("[Open Seas] releasing the haunted: " + e.Message); }
            r.haunted = null;
        }

        // ------------------------------------------------------------------ the codex and study
        static EntityCodexEntryDef entry;
        static void Discover(Pawn ship)
        {
            try
            {
                if (entry == null) entry = DefDatabase<EntityCodexEntryDef>.GetNamedSilentFail("OS_GhostShip");
                if (entry != null && !Find.EntityCodex.Discovered(entry)) Find.EntityCodex.SetDiscovered(entry, null, ship);
            }
            catch { }
        }

        public const int StudyEvery = 60000;
        static readonly string[] notes = {
            "The ship answers no hail, but the helm turns. Through the glass the wheel can be seen moving in small corrections, as a careful helmsman would make them.",
            "The fog around it is not wet. Gulls fly into it and come out the far side the same way they went in - but later than they should, as if they had circled a long while inside.",
            "Nobody aboard casts a shadow. The deck does, the masts do, the barrels do. Whoever stands at the helm does not.",
            "It never sails out of the light. On nights without a moon it lies still on the water and waits, and the helmsman stands at the wheel all night, facing the colony.",
            "It gives nothing back. Whoever steps aboard while it is crewed is crewed with it. The only way off is down."
        };

        public static void Studied(ShipRecord r, Pawn by)
        {
            r.lastStudied = Find.TickManager.TicksGame;
            r.studies++;
            if (ModsConfig.AnomalyActive)
            {
                try
                {
                    KnowledgeCategoryDef basic = DefDatabase<KnowledgeCategoryDef>.GetNamedSilentFail("Basic");
                    if (basic != null) Find.StudyManager.StudyAnomaly(r.ship, by, 1.2f, basic);
                }
                catch (Exception e) { Log.Warning("[Open Seas] studying the ghost ship: " + e.Message); }
            }
            int i = r.studies - 1;
            if (i < notes.Length) Find.LetterStack.ReceiveLetter("Ghost ship: note " + (i + 1), notes[i], LetterDefOf.NeutralEvent, r.ship);
        }

        public static IEnumerable<Gizmo> Gizmos(Pawn ship)
        {
            ShipsWorld w = ShipsWorld.Get;
            ShipRecord r = w == null ? null : w.RecordOf(ship);
            if (r == null || r.role != ShipRole.Ghost) yield break;
            yield return new Command_Toggle
            {
                defaultLabel = "Study from afar",
                defaultDesc = "Your researchers watch the ghost ship from the shore - any spot with a clear view of it within 30 cells - once a day, for knowledge of it.",
                icon = TexCommand.Install,
                isActive = () => r.studyOn,
                toggleAction = delegate { r.studyOn = !r.studyOn; }
            };
        }

        // a dry spot with a clear view of the ship, within 30 cells
        public static IntVec3 WatchSpot(Pawn ship, Pawn watcher)
        {
            Map map = ship.Map;
            IntVec3 best = IntVec3.Invalid; float bd = float.MaxValue;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(ship.Position, 30f, true))
            {
                if (!c.InBounds(map) || c.GetTerrain(map).IsWater || !c.Standable(map) || c.GetFirstPawn(map) != null) continue;
                float d = (c - watcher.Position).LengthHorizontalSquared;
                if (d >= bd) continue;
                if (!GenSight.LineOfSight(c, ship.Position, map, true)) continue;
                if (!watcher.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                bd = d; best = c;
            }
            return best;
        }

        // ------------------------------------------------------------------ fog and gloom
        static Material fogGlow, fogMurk;
        static Material Make(bool glow)
        {
            const int N = 128;
            var tex = new Texture2D(N, N, TextureFormat.ARGB32, false);
            var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float dx = (x - N / 2f) / (N / 2f), dy = (y - N / 2f) / (N / 2f);
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float n = Mathf.PerlinNoise(x * 0.07f, y * 0.07f) * 0.6f + Mathf.PerlinNoise(x * 0.19f + 3f, y * 0.19f + 7f) * 0.4f;
                    float a = Mathf.Clamp01(1f - r) * Mathf.Clamp01(n * 1.4f - 0.15f);
                    a = a * a;
                    px[y * N + x] = glow ? new Color(0.35f, 1f, 0.55f, a * 0.75f) : new Color(0.08f, 0.16f, 0.12f, a * 0.55f);
                }
            tex.SetPixels(px);
            tex.Apply();
            return MaterialPool.MatFrom(new MaterialRequest(tex, glow ? ShaderDatabase.MoteGlow : ShaderDatabase.Transparent));
        }

        public static void Draw(Map map)
        {
            ShipsWorld w = ShipsWorld.Get;
            if (w == null || map == null) return;
            if (fogGlow == null) { fogGlow = Make(true); fogMurk = Make(false); }
            float t = Time.realtimeSinceStartup;
            foreach (ShipRecord r in w.ships)
            {
                if (r.role != ShipRole.Ghost || r.ship == null || !r.ship.Spawned || r.ship.Map != map) continue;
                Vector3 c = r.ship.DrawPos;
                float size = ShipSpawner.LengthOf(r.ship) * 2.6f + 10f;
                for (int k = 0; k < 3; k++)
                {
                    float rot = t * (6f + k * 4f) * (k % 2 == 0 ? 1f : -1f) + k * 120f;
                    float s = size * (1f + 0.12f * k) * (1f + 0.05f * Mathf.Sin(t * 0.7f + k));
                    Vector3 p = c + new Vector3(Mathf.Sin(t * 0.3f + k) * 1.5f, 0f, Mathf.Cos(t * 0.25f + k) * 1.5f);
                    p.y = AltitudeLayer.MoteOverhead.AltitudeFor() - 0.02f * k;
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(p, Quaternion.AngleAxis(rot, Vector3.up), new Vector3(s, 1f, s)), k == 0 ? fogMurk : fogGlow, 0);
                }
            }
        }

        // the light goes dim and green while it is on the map
        static GameConditionDef gloomDef;
        public static void Gloom(int now)
        {
            if (now % 250 != 13) return;
            if (gloomDef == null) gloomDef = DefDatabase<GameConditionDef>.GetNamedSilentFail("OS_GhostGloom");
            if (gloomDef == null) return;
            ShipsWorld w = ShipsWorld.Get;
            foreach (Map map in Find.Maps)
            {
                if (Decks.IsDeck(map)) continue;
                bool here = w != null && w.ships.Any(r => r.role == ShipRole.Ghost && r.ship != null && r.ship.Spawned && r.ship.Map == map);
                GameCondition g = map.gameConditionManager.GetActiveCondition(gloomDef);
                if (here && g == null) map.gameConditionManager.RegisterCondition(GameConditionMaker.MakeConditionPermanent(gloomDef));
                else if (!here && g != null) g.End();
            }
        }
    }

    public class GameCondition_GhostGloom : GameCondition
    {
        static readonly SkyColorSet Green = new SkyColorSet(new Color(0.32f, 0.45f, 0.38f), new Color(0.12f, 0.2f, 0.16f), new Color(0.62f, 0.78f, 0.68f), 0.75f);
        public override float SkyTargetLerpFactor(Map map) { return 0.65f; }
        public override SkyTarget? SkyTarget(Map map) { return new SkyTarget(0.32f, Green, 1f, 0.6f); }
    }

    // ------------------------------------------------------------------ studying it from the shore
    public class WorkGiver_StudyGhostShip : WorkGiver_Scanner
    {
        public override PathEndMode PathEndMode { get { return PathEndMode.OnCell; } }
        public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
        {
            ShipsWorld w = ShipsWorld.Get;
            if (w == null) yield break;
            int now = Find.TickManager.TicksGame;
            foreach (ShipRecord r in w.ships)
                if (r.role == ShipRole.Ghost && r.studyOn && r.ship != null && r.ship.Spawned && r.ship.Map == pawn.Map && now - r.lastStudied >= GhostShip.StudyEvery) yield return r.ship;
        }
        public override bool ShouldSkip(Pawn pawn, bool forced = false) { return !PotentialWorkThingsGlobal(pawn).Any(); }
        public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            Pawn ship = t as Pawn;
            if (ship == null || !pawn.CanReserve(ship, 1, -1, null, forced)) return false;
            return GhostShip.WatchSpot(ship, pawn).IsValid;
        }
        public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            Pawn ship = (Pawn)t;
            IntVec3 spot = GhostShip.WatchSpot(ship, pawn);
            if (!spot.IsValid) return null;
            JobDef def = DefDatabase<JobDef>.GetNamedSilentFail("OS_StudyGhostShip");
            return def == null ? null : JobMaker.MakeJob(def, ship, spot);
        }
    }

    public class JobDriver_StudyGhostShip : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed) { return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed); }
        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
            Toil watch = ToilMaker.MakeToil("WatchGhostShip");
            watch.defaultCompleteMode = ToilCompleteMode.Delay;
            watch.defaultDuration = 2400;
            watch.tickAction = delegate { pawn.rotationTracker.FaceTarget(job.targetA); };
            watch.WithProgressBarToilDelay(TargetIndex.B);
            watch.handlingFacing = true;
            watch.AddFinishAction(delegate
            {
                if (watch.actor == null || ticksLeftThisToil > 0) return;
                ShipsWorld w = ShipsWorld.Get;
                ShipRecord r = w == null ? null : w.RecordOf(job.targetA.Thing as Pawn);
                if (r != null) GhostShip.Studied(r, pawn);
            });
            yield return watch;
        }
    }
}
