// Shared helpers for the aquatic anomalies: water and shore cells, hunting and dragging, hostility, groups of
// bodies, sanity (Vanilla Anomaly Expanded - Insanity, soft), speech, sound. Every species file uses these instead of
// re-inventing them. All of it is safe on maps stacked by "As Above, So Below" (Bands) and without optional mods.
using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas.Tides
{
    public static class TideKit
    {
        // ------------------------------------------------------------------ maps
        static readonly Dictionary<int, int> seaCells = new Dictionary<int, int>();
        static readonly Dictionary<int, Map> seaCellOwners = new Dictionary<int, Map>();  // map ids restart in every game: the count is only for this Map

        // An ocean or a beach: the sea maps of Open Seas, or any map with a real stretch of sea water.
        public static bool HasSea(Map map)
        {
            if (map == null) return false;
            if (Sea.IsSeaMap(map)) return true;
            int n;
            Map owner;
            if (!seaCells.TryGetValue(map.uniqueID, out n) || !seaCellOwners.TryGetValue(map.uniqueID, out owner) || owner != map)
            {
                n = 0;
                CellRect r = Bands.SeaRect(map);
                foreach (IntVec3 c in r) if (Sea.IsSeaWater(c, map)) n++;
                seaCells[map.uniqueID] = n; seaCellOwners[map.uniqueID] = map;
            }
            return n >= 150;
        }

        public static bool IsWater(IntVec3 c, Map map) { return c.InBounds(map) && map.terrainGrid.TerrainAt(c) != null && map.terrainGrid.TerrainAt(c).IsWater; }
        public static bool IsSea(IntVec3 c, Map map) { return c.InBounds(map) && Sea.IsSeaWater(c, map); }
        public static bool IsDeep(IntVec3 c, Map map)
        {
            if (!c.InBounds(map)) return false;
            TerrainDef t = map.terrainGrid.TerrainAt(c);
            return t != null && t.IsWater && (t.passability == Traversability.Impassable || t.defName.IndexOf("Deep", StringComparison.OrdinalIgnoreCase) >= 0 || Sea.IsOpenWater(c, map));
        }
        public static bool InBand(Map map, IntVec3 c) { return Bands.InSea(map, c); }
        public static bool Alive(Pawn p) { return p != null && !p.Dead && !p.Destroyed; }
        public static bool OnMap(Pawn p, Map map) { return Alive(p) && p.Spawned && p.Map == map && Bands.InSea(map, p.Position); }

        // Free colonists on the sea's level of the map.
        public static List<Pawn> Colonists(Map map)
        {
            var list = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (Bands.InSea(map, p.Position)) list.Add(p);
            return list;
        }
        // Colonists, colony animals, prisoners and slaves: everyone the player cares about.
        public static List<Pawn> PlayerPawns(Map map)
        {
            var list = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
                if (!p.Dead && (p.Faction == Faction.OfPlayer || p.IsPrisonerOfColony || p.IsSlaveOfColony) && !Mover.IsVehicle(p) && Bands.InSea(map, p.Position)) list.Add(p);
            return list;
        }
        public static Pawn Nearest(IEnumerable<Pawn> pawns, IntVec3 from)
        {
            Pawn best = null; int bd = int.MaxValue;
            foreach (Pawn p in pawns) { int d = (p.Position - from).LengthHorizontalSquared; if (d < bd) { bd = d; best = p; } }
            return best;
        }

        // Is this cell next to (or in) water?
        public static bool ByWater(IntVec3 c, Map map, int radius = 1)
        {
            if (IsWater(c, map)) return true;
            for (int dx = -radius; dx <= radius; dx++)
                for (int dz = -radius; dz <= radius; dz++)
                    if (IsWater(new IntVec3(c.x + dx, 0, c.z + dz), map)) return true;
            return false;
        }

        // A water cell near `center` the pawn can stand/swim in and reach (null pawn: any).
        public static bool TryWaterCellNear(Map map, IntVec3 center, int radius, Pawn reacher, out IntVec3 cell)
        {
            Pawn r = reacher;
            return CellFinder.TryFindRandomCellNear(center, map, radius, c => Bands.InSea(map, c) && IsWater(c, map) && c.Walkable(map)
                && (r == null || r.CanReach(c, PathEndMode.OnCell, Danger.Deadly)), out cell);
        }

        // The water cell nearest to `from` (searched outward to `maxRadius`).
        public static IntVec3 NearestWater(Map map, IntVec3 from, int maxRadius = 60, bool deep = false)
        {
            int n = GenRadial.NumCellsInRadius(Mathf.Min(maxRadius, 56));
            for (int i = 0; i < n; i++)
            {
                IntVec3 c = from + GenRadial.RadialPattern[i];
                if (!c.InBounds(map) || !Bands.InSea(map, c)) continue;
                if (deep ? IsDeep(c, map) : IsWater(c, map)) return c;
            }
            return IntVec3.Invalid;
        }

        // The dry, standable cell nearest to `from` that touches water: where something steps out of the sea.
        public static IntVec3 NearestShore(Map map, IntVec3 from, int maxRadius = 56)
        {
            int n = GenRadial.NumCellsInRadius(Mathf.Min(maxRadius, 56));
            for (int i = 0; i < n; i++)
            {
                IntVec3 c = from + GenRadial.RadialPattern[i];
                if (!c.InBounds(map) || !Bands.InSea(map, c) || IsWater(c, map) || !c.Standable(map)) continue;
                if (ByWater(c, map)) return c;
            }
            return IntVec3.Invalid;
        }

        // Deep water at least `minFromLand` cells from any land, near `from` (for things that wait offshore).
        public static IntVec3 Offshore(Map map, IntVec3 from, int minFromLand, int maxRadius = 56)
        {
            int n = GenRadial.NumCellsInRadius(Mathf.Min(maxRadius, 56));
            IntVec3 best = IntVec3.Invalid; int bestD = -1;
            for (int i = 0; i < n; i += 3)
            {
                IntVec3 c = from + GenRadial.RadialPattern[i];
                if (!c.InBounds(map) || !Bands.InSea(map, c) || !IsWater(c, map)) continue;
                int d = SwellField.DistanceToLand(map, c);
                if (d >= minFromLand) return c;
                if (d > bestD) { bestD = d; best = c; }
            }
            return best;
        }

        public static int DistanceToLand(Map map, IntVec3 c) { return SwellField.DistanceToLand(map, c); }

        // ------------------------------------------------------------------ hostility
        // Hostile: joins the Entities faction, so colonists and turrets fight it on sight.
        public static void MakeHostile(Pawn p)
        {
            if (p == null || p.Dead) return;
            Faction ent = Faction.OfEntities;
            if (ent != null && p.Faction != ent) p.SetFaction(ent);
        }
        // Not (yet) hostile: no faction, like a wild thing. Nobody shoots it unless told to.
        public static void MakeNeutral(Pawn p)
        {
            if (p == null || p.Dead || p.Faction == null) return;
            p.SetFaction(null);
        }
        public static bool Hostile(Pawn p) { return p != null && p.Faction != null && p.Faction == Faction.OfEntities; }


        // ------------------------------------------------------------------ the shore (things of the sea keep to it)
        // Water here, or boards over water (a dock, a bridge: it is in the water under them).
        public static bool Wet(IntVec3 c, Map map)
        {
            if (map == null || !c.InBounds(map)) return false;
            TerrainDef t = map.terrainGrid.TerrainAt(c);
            if (t != null && t.IsWater) return true;
            TerrainDef u = map.terrainGrid.UnderTerrainAt(c);
            return u != null && u.IsWater;
        }

        // Is there water within `radius` cells of c (0: is c itself wet)?
        public static bool NearWater(IntVec3 c, Map map, float radius)
        {
            if (Wet(c, map)) return true;
            if (radius < 1f) return false;
            int n = GenRadial.NumCellsInRadius(Mathf.Min(radius, 20f));
            for (int i = 1; i < n; i++) if (Wet(c + GenRadial.RadialPattern[i], map)) return true;
            return false;
        }

        // A job that would take a sea-bound anomaly further from the water than it may go (TideBehaviour.LandReach) is
        // turned into the nearest thing it may do: go to the water nearest that place, and wait there.
        public static Job Bound(TideEntity c, Job j)
        {
            if (c == null || j == null) return j;
            try
            {
                float reach = c.Behaviour.LandReach;
                if (reach < 0f) return j;
                Pawn p = c.Body;
                Map map = p.Map;
                if (map == null || !j.targetA.IsValid) return j;
                IntVec3 cell;
                float slack = 0f;
                if (j.def == JobDefOf.Goto || j.def == JobDefOf.GotoWander) cell = j.targetA.Cell;
                else if (j.def == JobDefOf.AttackMelee)
                {
                    Thing t = j.targetA.Thing;
                    if (t == null || !t.Spawned || t.Map != map) return j;
                    cell = t.Position;
                    slack = 1.5f;                 // it strikes from the cell beside them
                }
                else return j;
                if (!cell.InBounds(map) || NearWater(cell, map, reach + slack)) return j;
                IntVec3 w = NearestWater(map, cell, 45);
                if (!w.IsValid || !w.Walkable(map) || p.Position.InHorDistOf(w, 1.5f) || !p.CanReach(w, PathEndMode.OnCell, Danger.Deadly)) return Wait(90);
                return Goto(w, j.locomotionUrgency, 600);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] keeping an anomaly to the water: " + e, 0x1B3110B1); return j; }
        }

        // ------------------------------------------------------------------ jobs
        public static Job Goto(IntVec3 c, LocomotionUrgency urgency = LocomotionUrgency.Jog, int expiry = 1200)
        {
            Job j = JobMaker.MakeJob(JobDefOf.Goto, c);
            j.locomotionUrgency = urgency;
            j.expiryInterval = expiry;
            j.checkOverrideOnExpire = true;
            return j;
        }
        public static Job Wait(int ticks) { return JobMaker.MakeJob(JobDefOf.Wait, ticks); }
        public static Job Attack(Thing target, int expiry = 900)
        {
            Job j = JobMaker.MakeJob(JobDefOf.AttackMelee, target);
            j.expiryInterval = expiry;
            j.checkOverrideOnExpire = true;
            j.killIncappedTarget = true;
            return j;
        }
        // Start a job right now (interrupting), if the pawn can.
        public static void Force(Pawn p, Job j)
        {
            if (p == null || j == null || !p.Spawned || p.Downed || p.jobs == null) return;
            TideEntity tide = p.TryGetComp<TideEntity>();
            if (tide != null) j = Bound(tide, j);
            p.jobs.StartJob(j, JobCondition.InterruptForced, null, false, true);
        }
        public static bool Doing(Pawn p, JobDef def, Thing target = null)
        {
            return p.CurJob != null && p.CurJob.def == def && (target == null || p.CurJob.targetA.Thing == target);
        }

        // ------------------------------------------------------------------ physical acts
        // Drag a pawn `cells` steps toward `to` (stops at the first cell it cannot enter). Stuns it while dragged.
        public static bool Drag(Pawn victim, IntVec3 to, int cells, int stunTicks = 90)
        {
            if (!Alive(victim) || !victim.Spawned) return false;
            Map map = victim.Map;
            bool moved = false;
            for (int i = 0; i < cells; i++)
            {
                IntVec3 d = to - victim.Position;
                if (d.x == 0 && d.z == 0) break;
                IntVec3 step = new IntVec3(Math.Sign(d.x), 0, Math.Sign(d.z));
                if (!Mover.TryShove(victim, step, 1, true)) break;
                moved = true;
                if (victim.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(victim.DrawPos, map, 1.5f, 3f);
            }
            if (stunTicks > 0 && victim.stances != null && victim.stances.stunner != null) victim.stances.stunner.StunFor(stunTicks, null, false, true, false);
            return moved;
        }

        public static void Hurt(Pawn victim, float amount, Thing by, DamageDef def = null)
        {
            if (!Alive(victim)) return;
            victim.TakeDamage(new DamageInfo(def ?? DamageDefOf.Blunt, Mathf.Max(1f, Mathf.Round(amount)), 0f, -1f, by));
        }

        public static void Stun(Pawn p, int ticks, Thing by = null)
        {
            if (Alive(p) && p.Spawned && p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(ticks, by, false, true, false);
        }

        // Moves a pawn instantly (used for things that vanish into water and come up elsewhere).
        public static bool Teleport(Pawn p, IntVec3 to)
        {
            if (!Alive(p) || !p.Spawned || !to.InBounds(p.Map)) return false;
            if (p.Position.ShouldSpawnMotesAt(p.Map)) FleckMaker.WaterSplash(p.DrawPos, p.Map, 2.5f, 5f);
            bool ok = Mover.Teleport(p, to);
            if (ok && p.Position.ShouldSpawnMotesAt(p.Map)) FleckMaker.WaterSplash(p.DrawPos, p.Map, 2.5f, 5f);
            return ok;
        }

        // A body (or anything) pulled under: destroyed with a splash. Corpses of colonists get a letter.
        public static void PullUnder(Thing t, string letterIfColonist = null)
        {
            if (t == null || t.Destroyed) return;
            Map map = t.MapHeld;
            if (map != null && t.PositionHeld.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(t.DrawPosHeld.HasValue ? t.DrawPosHeld.Value : t.PositionHeld.ToVector3Shifted(), map, 3f, 5f);
            // A living pawn is killed first (so it dies properly: records, relations, letters), then its body goes under.
            Pawn living = t as Pawn;
            if (living != null && !living.Dead)
            {
                living.Kill(null);
                if (living.Corpse != null) t = living.Corpse;
                if (t == null || t.Destroyed) return;
            }
            Corpse corpse = t as Corpse;
            Pawn inner = corpse != null ? corpse.InnerPawn : t as Pawn;
            if (inner != null && letterIfColonist != null && (inner.IsColonist || inner.Faction == Faction.OfPlayer))
                Find.LetterStack.ReceiveLetter(inner.LabelShortCap + " is gone", letterIfColonist, LetterDefOf.Death, new LookTargets(t.PositionHeld, map));
            t.Destroy(DestroyMode.Vanish);
        }

        // ------------------------------------------------------------------ groups of bodies
        static int nextGroup = 1;
        public static int NewGroup() { return (Find.TickManager.TicksGame * 31 + (nextGroup++)) & 0x7fffffff; }
        public static List<Pawn> Group(Map map, int groupId)
        {
            var list = new List<Pawn>();
            if (map == null || groupId < 0) return list;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                TideEntity c = p.TryGetComp<TideEntity>();
                if (c != null && c.groupId == groupId) list.Add(p);
            }
            return list;
        }
        // Spawn another body of a species (e.g. the Crew's other suits) next to `near`, already arrived.
        public static Pawn SpawnBody(PawnKindDef kind, Map map, IntVec3 near, int groupId, Faction faction = null)
        {
            if (kind == null) return null;
            Pawn p = PawnGenerator.GeneratePawn(kind, faction);
            IntVec3 at;
            if (!CellFinder.TryFindRandomCellNear(near, map, 4, c => c.Walkable(map) && Bands.InSea(map, c) && c.GetFirstPawn(map) == null, out at)) at = near;
            GenSpawn.Spawn(p, at, map);
            TideEntity c2 = p.TryGetComp<TideEntity>();
            if (c2 != null) { c2.groupId = groupId; c2.home = at; c2.Arrive(); }
            return p;
        }

        // ------------------------------------------------------------------ mind
        static Action<Pawn, float, string> sanityGain;
        static bool sanityLooked;
        static Func<Pawn, float> sanityGet;

        // Vanilla Anomaly Expanded - Insanity: change a pawn's sanity (negative = lose). Does nothing without the mod.
        public static void Sanity(Pawn p, float delta, string reason = null)
        {
            if (p == null || p.Dead || delta == 0f) return;
            BindSanity();
            if (sanityGain != null) { try { sanityGain(p, delta, reason); } catch (Exception) { } }
        }
        // Current sanity 0..1 (1 if the mod is missing or the pawn has none).
        public static float SanityOf(Pawn p)
        {
            BindSanity();
            if (p == null || sanityGet == null) return 1f;
            try { return sanityGet(p); } catch (Exception) { return 1f; }
        }
        static void BindSanity()
        {
            if (sanityLooked) return;
            sanityLooked = true;
            Type utils = AccessTools.TypeByName("VAEInsanity.Utils");
            if (utils != null)
            {
                var m = AccessTools.Method(utils, "SanityGain", new Type[] { typeof(Pawn), typeof(float), typeof(string) });
                if (m != null) sanityGain = (Action<Pawn, float, string>)Delegate.CreateDelegate(typeof(Action<Pawn, float, string>), m, false);
            }
            // Sanity is a Need in VAE Insanity ("VAEInsanity.Need_Sanity" or a NeedDef named "VAEI_Sanity"/"Sanity").
            NeedDef nd = DefDatabase<NeedDef>.GetNamedSilentFail("VAEI_Sanity") ?? DefDatabase<NeedDef>.GetNamedSilentFail("Sanity");
            if (nd == null) foreach (NeedDef d in DefDatabase<NeedDef>.AllDefsListForReading) if (d.needClass != null && d.needClass.Name.IndexOf("Sanity", StringComparison.OrdinalIgnoreCase) >= 0) { nd = d; break; }
            if (nd != null)
            {
                NeedDef need = nd;
                sanityGet = p => { if (p.needs == null) return 1f; Need n = p.needs.TryGetNeed(need); return n == null ? 1f : n.CurLevelPercentage; };
            }
        }

        public static void Thought(Pawn p, string thoughtDef)
        {
            if (p == null || p.needs == null || p.needs.mood == null) return;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(thoughtDef);
            if (t != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        public static bool CanHear(Pawn p) { return p != null && p.health != null && p.health.capacities.CapableOf(PawnCapacityDefOf.Hearing); }
        public static bool CanSee(Pawn p) { return p != null && p.health != null && p.health.capacities.CapableOf(PawnCapacityDefOf.Sight); }

        // ------------------------------------------------------------------ speech and sound
        public static readonly Color Voice = new Color(0.76f, 0.86f, 0.80f);
        public static readonly Color Threat = new Color(0.92f, 0.45f, 0.40f);

        // Words floating above it (and, if `message`, in the message log).
        public static void Say(Thing speaker, string words, bool message = false, Color? color = null)
        {
            if (speaker == null || !speaker.Spawned || words.NullOrEmpty()) return;
            MoteMaker.ThrowText(speaker.DrawPos + new Vector3(0f, 0f, 0.7f), speaker.Map, words, color ?? Voice, 4.5f);
            if (message) Messages.Message(speaker.LabelCap + ": \"" + words + "\"", speaker, MessageTypeDefOf.NeutralEvent, false);
        }

        public static void Play(string soundDef, Thing at)
        {
            if (at == null || !at.Spawned) return;
            SoundDef d = DefDatabase<SoundDef>.GetNamedSilentFail(soundDef);
            if (d != null) d.PlayOneShot(new TargetInfo(at.Position, at.Map));
        }
        public static void Play(string soundDef, IntVec3 c, Map map)
        {
            SoundDef d = DefDatabase<SoundDef>.GetNamedSilentFail(soundDef);
            if (d != null && map != null) d.PlayOneShot(new TargetInfo(c, map));
        }
        public static void PlayOnCamera(string soundDef, Map map)
        {
            SoundDef d = DefDatabase<SoundDef>.GetNamedSilentFail(soundDef);
            if (d != null && map != null && Find.CurrentMap == map) d.PlayOneShotOnCamera(map);
        }

        public static void Shake(Map map, float mag)
        {
            if (Find.CurrentMap == map && Find.CameraDriver != null && Find.CameraDriver.shaker != null) Find.CameraDriver.shaker.DoShake(mag);
        }

        // ------------------------------------------------------------------ the keepers' prices
        // Takes `count` of things matching `match` from within 5 cells of the station. False if not enough.
        public static bool TakeNear(Thing station, Predicate<Thing> match, int count, string what)
        {
            var items = GenRadial.RadialDistinctThingsAround(station.Position, station.Map, 5, true)
                .Where(t => t.Spawned && t.def.category == ThingCategory.Item && !t.IsForbidden(Faction.OfPlayer) && match(t)).ToList();
            int have = 0;
            foreach (Thing t in items) have += t.stackCount;
            if (have < count)
            {
                Messages.Message("The keeper needs " + count + " " + what + " within five cells of the " + station.LabelShort + ".", station, MessageTypeDefOf.RejectInput, false);
                return false;
            }
            foreach (Thing t in items)
            {
                int take = Math.Min(count, t.stackCount);
                t.SplitOff(take).Destroy();
                count -= take;
                if (count <= 0) break;
            }
            return true;
        }
    }
}
