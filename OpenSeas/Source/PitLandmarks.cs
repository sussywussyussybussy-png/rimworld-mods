// LANDMARKS: one or two things rolled fresh every time a cesspit layer is made, so that the same biome is never
// quite the same visit twice (the user's second brief: "I want it to feel different each time").
//
//  - A WRECK: the broken hull of a boat that went down the cesspit, planked inside, with salvage in it (silver,
//    steel, components, medicine, sometimes gold).
//  - AN AIR POCKET: a bubble of air trapped under the rock. A diver standing in it breathes: their air comes back
//    and drowning eases (CesspitBody.One asks IsAir).
//  - A NEST: a clutch of pit eggs (an ingredient) and the biome's own creatures guarding it; come within five cells
//    and the guards turn.
//  - A LAIR: a ring of rock round a floor of bones, with something big and rare in it, and what it has collected.
//  - A SUNKEN SHRINE (round 1184): a statue of a diver on a floor of old tiles, four columns round it, and an
//    offering at its feet. A colonist who comes within a few cells of it once it is found feels better for it, once a
//    visit each.
//  - A SHELL MIDDEN (round 1185): low heaps of old shells where something ate for years, a few giant clams still
//    shut among them (to be opened: PitClams), tide shells to pick up and now and then a pearl.
//  - A GEYSER (round 1204): a squat cone of crust round a vent, on a ring of vent crust. Once found it blows every
//    2000 ticks (it hisses a look before): a colonist within two and a half cells is thrown up off the floor in the
//    plume and is ready to go straight back up, without waiting for their breath (CesspitDive.Ready).
//  - A LOST DIVER (round 1206, layer 2 down): the last of someone who never came up, on a patch of dark silt: their
//    helmet, worn through, sometimes their lamp, a flare or two, a few coins. When found, a letter with the note they
//    left (one of six).
// A lair's keeper, once dead, leaves a trophy by its body: its fang (OS_PitKeeperFang, round 1186).
// Each is found when a colonist first comes within ten cells of it: a message says what it is. Layers are not kept,
// so neither are their landmarks once the party has gone deeper or up.
//
// Placed by GenStep_CesspitLayer (Place), kept on the layer's map (this component). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public class PitLandmarks : MapComponent
    {
        public const string AirFloor = "OS_PitAirPocket", Eggs = "OS_PitEggs", Wreckage = "OS_PitFeature_Wreck";

        List<string> kinds = new List<string>();
        List<IntVec3> cells = new List<IntVec3>();
        List<int> state = new List<int>();          // 0 not found, 1 found, 2 (a nest) its guards have turned
        List<int> keepers = new List<int>();        // a lair's keeper (its thingIDNumber), -1 when none or its trophy was given
        HashSet<int> knelt = new HashSet<int>();    // who has stood at the shrine this visit (not saved: a visit's worth)

        public PitLandmarks(Map map) : base(map) { }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref kinds, "osLmKinds", LookMode.Value);
            Scribe_Collections.Look(ref cells, "osLmCells", LookMode.Value);
            Scribe_Collections.Look(ref state, "osLmState", LookMode.Value);
            if (kinds == null) kinds = new List<string>();
            if (cells == null) cells = new List<IntVec3>();
            if (state == null) state = new List<int>();
            Scribe_Collections.Look(ref keepers, "osLmKeepers", LookMode.Value);
            if (keepers == null) keepers = new List<int>();
            while (keepers.Count < kinds.Count) keepers.Add(-1);          // saves from before round 1186
        }

        public void Add(string kind, IntVec3 at, int keeper) { kinds.Add(kind); cells.Add(at); state.Add(0); keepers.Add(keeper); }

        public static bool IsAir(Pawn p)
        {
            if (p == null || !p.Spawned) return false;
            TerrainDef t = p.Position.GetTerrain(p.Map);
            if (t == null) return false;
            if (t.defName == AirFloor) return true;
            return t.defName == PitLido.PoolFloor && !PitLido.Stale(p.Map);       // the drowned lido's pool of air (round 740), stale after closing (round 1446)
        }

        public override void MapComponentTick()
        {
            if (kinds.Count == 0 || Find.TickManager.TicksGame % 250 != 53) return;
            try { Look(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's landmarks: " + e, 81223955); }
        }

        void Look()
        {
            Trophies();
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < kinds.Count; i++)
            {
                if (state[i] >= 2) continue;
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn d = ours[j];
                    if (state[i] == 0 && d.Position.InHorDistOf(cells[i], 10f))
                    {
                        state[i] = 1;
                        Messages.Message(d.LabelShort + " has found " + Words(kinds[i]), new LookTargets(cells[i], map), MessageTypeDefOf.PositiveEvent, false);
                        PitWonder.Play(cells[i], map);                       // heard (round 1201)
                        if (kinds[i] == "lostdiver") LastNote(d, cells[i]);
                    }
                    if (kinds[i] == "shrine" && state[i] == 1 && d.Position.InHorDistOf(cells[i], 3f) && !knelt.Contains(d.thingIDNumber))
                    {
                        knelt.Add(d.thingIDNumber);
                        PitThoughts.Give(d, "OS_PitThought_Shrine");
                        FleckMaker.ThrowLightningGlow(cells[i].ToVector3Shifted(), map, 0.8f);
                    }
                    if (kinds[i] == "geyser" && state[i] == 1 && j == 0) Blow(i);
                    if (kinds[i] == "nest" && state[i] == 1 && d.Position.InHorDistOf(cells[i], 5f))
                    {
                        state[i] = 2;
                        Stir(cells[i], d);
                        break;
                    }
                }
            }
        }

        // the geyser hisses, then blows: whoever stands by it rides the plume and is ready to go up at once (round 1204)
        void Blow(int i)
        {
            long beat = (Find.TickManager.TicksGame / 250 + i * 3) % 8;
            IntVec3 at = cells[i];
            if (beat == 7) { for (int k = 0; k < 3; k++) FleckMaker.ThrowAirPuffUp(at.ToVector3Shifted(), map); return; }
            if (beat != 0) return;
            for (int k = 0; k < 8; k++) FleckMaker.ThrowAirPuffUp(at.ToVector3Shifted() + new Vector3(Rand.Range(-0.6f, 0.6f), 0f, Rand.Range(-0.6f, 0.6f)), map);
            FleckMaker.WaterSplash(at.ToVector3Shifted(), map, 2.4f, 6f);
            try { SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Pit_ShoalSplash"); if (s != null) s.PlayOneShot(new TargetInfo(at, map)); } catch { }
            CesspitDive dv = CesspitDive.Get;
            if (dv == null) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn d = ours[j];
                if (!d.Position.InHorDistOf(at, 2.5f)) continue;
                bool waiting = dv.WaitLeft(d) > 0;
                dv.Ready(d);
                if (waiting) Messages.Message("The geyser blew under " + d.LabelShort + " and threw them up off the floor: they can go straight back up, without waiting for their breath.", d, MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // the note a lost diver left (round 1206)
        static readonly string[] notes = {
            "\"Air for ten minutes. The way up is behind the thing that is waiting. If you find this, it was not your fault either. Tell Marta the boat is hers.\"",
            "\"Went one layer too far. The light up there looks very far away. It is quite beautiful here. I did not expect that.\"",
            "\"Day three. The pocket of air is smaller every time I come back to it. The little fish have stopped being afraid of me.\"",
            "\"Whoever you are: do not follow the singing. I am writing this so that one of us does not.\"",
            "\"Lost the line. Lost the lamp. Found this place, and some quiet. Leave my helmet where it is, unless you need it more than I do.\"",
            "\"I only came down for one more look.\"" };

        void LastNote(Pawn finder, IntVec3 at)
        {
            Find.LetterStack.ReceiveLetter("Someone who never came up",
                finder.LabelShort + " has found what is left of a diver, a long way down: a helmet worn through, and a note scratched on a slate, still legible.\n\n"
                + notes[Rand.Range(0, notes.Length)] + "\n\nNobody up top knows who they were.",
                LetterDefOf.NeutralEvent, new LookTargets(at, map));
        }

        // a dead keeper's fang, dropped by its body (round 1186)
        void Trophies()
        {
            for (int i = 0; i < keepers.Count; i++)
            {
                if (keepers[i] < 0) continue;
                List<Thing> bodies = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
                for (int j = 0; j < bodies.Count; j++)
                {
                    Corpse c = bodies[j] as Corpse;
                    if (c == null || c.InnerPawn == null || c.InnerPawn.thingIDNumber != keepers[i] || !c.Spawned) continue;
                    keepers[i] = -1;
                    ThingDef fang = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitKeeperFang");
                    if (fang == null) break;
                    GenPlace.TryPlaceThing(ThingMaker.MakeThing(fang), c.Position, map, ThingPlaceMode.Near);
                    Messages.Message("The keeper of the lair is dead. Its fang lies by the body: something to show, up top.", new LookTargets(c.Position, map), MessageTypeDefOf.PositiveEvent, false);
                    break;
                }
            }
        }

        static string Words(string kind)
        {
            switch (kind)
            {
                case "wreck": return "a wreck. There is salvage inside.";
                case "air": return "an air pocket: a diver standing in it can breathe.";
                case "nest": return "a nest of eggs. Whatever laid them is close.";
                case "lair": return "a lair. Something big lives in it.";
                case "midden": return "a shell midden. Something has eaten here for a very long time.";
                case "geyser": return "a geyser. Every so often it blows, and anyone standing by it is thrown up off the floor.";
                case "lostdiver": return "what is left of a diver who never came up.";
                case "shrine": return "a sunken shrine. Someone left offerings at the statue's feet.";
            }
            return "something.";
        }

        // the guards of a nest turn on whoever came too close
        void Stir(IntVec3 at, Pawn by)
        {
            int n = 0;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Faction != null || f.InMentalState || !f.Position.InHorDistOf(at, 9f)) continue;
                if (f.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, true, transitionSilently: true)) n++;
            }
            if (n > 0) Messages.Message("The nest's guards have seen " + by.LabelShort + ".", new LookTargets(at, map), MessageTypeDefOf.ThreatBig, false);
        }

        // ---------------------------------------------------------------- placing them (GenStep_CesspitLayer)

        public static void Place(Map map, int depth, ThingDef rock)
        {
            PitLandmarks here = map.GetComponent<PitLandmarks>();
            if (here == null) return;
            int n = 1 + (Rand.Chance(0.4f) ? 1 : 0) + (depth >= 5 && Rand.Chance(0.3f) ? 1 : 0);
            var pool = new List<string> { "wreck", "air", "nest", "lair", "shrine", "midden", "geyser", "lostdiver" };
            var placed = new List<IntVec3>();
            for (int k = 0; k < n && pool.Count > 0; k++)
            {
                string kind = pool.RandomElementByWeight(delegate(string s)
                {
                    return s == "wreck" ? 3f : s == "air" ? 2f + depth * 0.5f : s == "nest" ? 2f : s == "shrine" ? 1.5f : s == "midden" ? 2f : s == "geyser" ? 1.5f : s == "lostdiver" ? (depth >= 2 ? 1.5f : 0f) : depth >= 2 ? 2f : 0.5f;
                });
                pool.Remove(kind);
                IntVec3 at;
                if (!Spot(map, placed, out at)) break;
                placed.Add(at);
                try
                {
                    if (kind == "wreck") Wreck(map, at);
                    else if (kind == "air") Air(map, at);
                    else if (kind == "nest") Nest(map, at, depth);
                    else if (kind == "shrine") Shrine(map, at);
                    else if (kind == "midden") Midden(map, at);
                    else if (kind == "geyser") Geyser(map, at);
                    else if (kind == "lostdiver") LostDiver(map, at);
                    Pawn keeper = null;
                    if (kind == "lair") keeper = Lair(map, at, depth, rock);
                    here.Add(kind, at, keeper == null ? -1 : keeper.thingIDNumber);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] placing a cesspit landmark: " + e, 81223956); }
            }
        }

        static bool Spot(Map map, List<IntVec3> taken, out IntVec3 at)
        {
            IntVec3 mid = map.Center;
            for (int t = 0; t < 200; t++)
            {
                IntVec3 c = new IntVec3(Rand.Range(13, map.Size.x - 13), 0, Rand.Range(13, map.Size.z - 13));
                if (c.InHorDistOf(mid, 17f)) continue;
                bool near = false;
                for (int i = 0; i < taken.Count && !near; i++) if (c.InHorDistOf(taken[i], 22f)) near = true;
                if (near) continue;
                at = c;
                return true;
            }
            at = IntVec3.Invalid;
            return false;
        }

        static void Clear(Map map, IntVec3 c)
        {
            Building b = c.GetEdifice(map);
            if (b != null && !(b is CesspitHole)) { if (b.def.destroyable) b.Destroy(DestroyMode.Vanish); else b.DeSpawn(DestroyMode.Vanish); }      // features that cannot be destroyed are taken away instead; never the hole
            Plant p = c.GetPlant(map);
            if (p != null) p.Destroy(DestroyMode.Vanish);
        }

        static TerrainDef Floor(string name) { return DefDatabase<TerrainDef>.GetNamedSilentFail(name); }

        static void Drop(Map map, string def, int min, int max, IntVec3 near, float radius)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            if (d == null) return;
            Thing t = ThingMaker.MakeThing(d, d.MadeFromStuff ? GenStuff.DefaultStuffFor(d) : null);
            t.stackCount = Mathf.Clamp(Rand.RangeInclusive(min, max), 1, d.stackLimit);
            IntVec3 c = near;
            for (int i = 0; i < 12; i++)
            {
                IntVec3 x = near + GenRadial.RadialPattern[Rand.Range(0, GenRadial.NumCellsInRadius(radius))];
                if (x.InBounds(map) && x.Standable(map)) { c = x; break; }
            }
            GenPlace.TryPlaceThing(t, c, map, ThingPlaceMode.Near);
        }

        // a broken hull, longer one way than the other, planked inside, with salvage
        static void Wreck(Map map, IntVec3 at)
        {
            ThingDef timber = DefDatabase<ThingDef>.GetNamedSilentFail(Wreckage);
            TerrainDef planks = Floor("WoodPlankFloor") ?? Floor("OS_PitRuinTile");
            bool across = Rand.Bool;
            float rx = across ? 7f : 3.5f, rz = across ? 3.5f : 7f;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(at, 9f, true))
            {
                if (!c.InBounds(map)) continue;
                float dx = (c.x - at.x) / rx, dz = (c.z - at.z) / rz, e = dx * dx + dz * dz;
                if (e > 1.35f) continue;
                Clear(map, c);
                if (e < 0.72f) { if (planks != null && Rand.Chance(0.8f)) map.terrainGrid.SetTerrain(c, planks); }
                else if (e < 1.15f && timber != null && Rand.Chance(0.7f)) GenSpawn.Spawn(timber, c, map);
            }
            int loot = Rand.RangeInclusive(3, 5);
            for (int i = 0; i < loot; i++)
            {
                switch (Rand.Range(0, 5))
                {
                    case 0: Drop(map, "Silver", 30, 120, at, 2.5f); break;
                    case 1: Drop(map, "Steel", 20, 60, at, 2.5f); break;
                    case 2: Drop(map, "ComponentIndustrial", 2, 5, at, 2.5f); break;
                    case 3: Drop(map, "MedicineIndustrial", 2, 4, at, 2.5f); break;
                    default: if (Rand.Chance(0.5f)) Drop(map, "Gold", 4, 12, at, 2.5f); else Drop(map, "Silver", 20, 60, at, 2.5f); break;
                }
            }
        }

        static void Air(Map map, IntVec3 at)
        {
            TerrainDef air = Floor(AirFloor);
            foreach (IntVec3 c in GenRadial.RadialCellsAround(at, 3.6f, true))
            {
                if (!c.InBounds(map)) continue;
                Clear(map, c);
                if (air != null && c.InHorDistOf(at, 3.1f)) map.terrainGrid.SetTerrain(c, air);
            }
        }

        static void Nest(Map map, IntVec3 at, int depth)
        {
            TerrainDef bed = Floor(CesspitLayers.DarkSilt);
            foreach (IntVec3 c in GenRadial.RadialCellsAround(at, 3.2f, true))
            {
                if (!c.InBounds(map)) continue;
                Clear(map, c);
                if (bed != null) map.terrainGrid.SetTerrain(c, bed);
            }
            int clutches = Rand.RangeInclusive(3, 5);
            for (int i = 0; i < clutches; i++) Drop(map, Eggs, 3, 8, at, 2.2f);
            ThingDef guard = Guard(depth, false);
            int g = Rand.RangeInclusive(2, 3);
            for (int i = 0; i < g && guard != null; i++) Spawn(map, guard, at, 5f, FishGrade.RollGrade());
        }

        static Pawn Lair(Map map, IntVec3 at, int depth, ThingDef rock)
        {
            TerrainDef bones = Floor(CesspitLayers.BoneSand);
            Vector3 out_ = (map.Center - at).ToVector3().normalized;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(at, 8f, true))
            {
                if (!c.InBounds(map)) continue;
                float r = (c - at).LengthHorizontal;
                Vector3 dir = (c - at).ToVector3();
                bool mouth = r > 0.5f && Vector3.Dot(dir.normalized, out_) > 0.8f;
                if (r < 6f) { Clear(map, c); if (bones != null) map.terrainGrid.SetTerrain(c, bones); }
                else if (r < 7.6f && !mouth && rock != null && c.GetEdifice(map) == null) GenSpawn.Spawn(rock, c, map);
            }
            ThingDef beast = Guard(depth, true);
            Pawn keeper = beast == null ? null : Spawn(map, beast, at, 1.5f, Rand.Chance(0.3f) ? FishGrade.Epic : FishGrade.Rare);
            Drop(map, "Gold", 15, 40, at, 3f);
            Drop(map, "Silver", 40, 160, at, 3f);
            if (Rand.Chance(0.3f)) Drop(map, "OS_PitCharm", 1, 1, at, 3f);
            return keeper;
        }

        // a statue on old tiles, a column at each corner, an offering at its feet (round 1184)
        static void Shrine(Map map, IntVec3 at)
        {
            TerrainDef tiles = Floor("OS_PitRuinTile");
            foreach (IntVec3 c in GenRadial.RadialCellsAround(at, 4.2f, true))
            {
                if (!c.InBounds(map)) continue;
                Clear(map, c);
                if (tiles != null && c.InHorDistOf(at, 3.7f) && Rand.Chance(0.9f)) map.terrainGrid.SetTerrain(c, tiles);
            }
            ThingDef statue = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_Statue");
            ThingDef column = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_Column");
            if (statue != null) GenSpawn.Spawn(statue, at, map);
            if (column != null)
            {
                IntVec3[] corners = { new IntVec3(3, 0, 3), new IntVec3(-3, 0, 3), new IntVec3(3, 0, -3), new IntVec3(-3, 0, -3) };
                for (int i = 0; i < corners.Length; i++)
                {
                    IntVec3 c = at + corners[i];
                    if (c.InBounds(map) && Rand.Chance(0.8f)) GenSpawn.Spawn(column, c, map);      // one may have fallen
                }
            }
            if (Rand.Chance(0.4f)) Drop(map, "OS_SeaPearl", 1, 2, at, 1.5f);
            else if (Rand.Chance(0.5f)) Drop(map, "Gold", 3, 8, at, 1.5f);
            else Drop(map, "Silver", 25, 70, at, 1.5f);
        }

        // heaps of old shells, a few clams still shut among them, loose tide shells, now and then a pearl (round 1185)
        static void Midden(Map map, IntVec3 at)
        {
            foreach (IntVec3 c in GenRadial.RadialCellsAround(at, 4.5f, true)) if (c.InBounds(map)) Clear(map, c);
            ThingDef heap = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_ShellHeap");
            ThingDef clam = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_Clam");
            int heaps = Rand.RangeInclusive(4, 7), clams = Rand.RangeInclusive(1, 3);
            for (int i = 0; i < heaps + clams; i++)
            {
                ThingDef d = i < heaps ? heap : clam;
                if (d == null) continue;
                IntVec3 c = at + GenRadial.RadialPattern[Rand.Range(0, GenRadial.NumCellsInRadius(3.9f))];
                if (c.InBounds(map) && c.GetEdifice(map) == null && c.Standable(map)) GenSpawn.Spawn(d, c, map);
            }
            int piles = Rand.RangeInclusive(2, 3);
            for (int i = 0; i < piles; i++) Drop(map, "OS_TideShell", 8, 25, at, 3.5f);
            if (Rand.Chance(0.3f)) Drop(map, "OS_SeaPearl", 1, 1, at, 3.5f);
        }

        // a squat cone of crust round a vent, on a ring of vent crust (round 1204)
        static void Geyser(Map map, IntVec3 at)
        {
            TerrainDef crust = Floor(CesspitLayers.VentCrust);
            foreach (IntVec3 c in GenRadial.RadialCellsAround(at, 3.6f, true))
            {
                if (!c.InBounds(map)) continue;
                Clear(map, c);
                if (crust != null && c.InHorDistOf(at, 3.2f) && Rand.Chance(0.85f)) map.terrainGrid.SetTerrain(c, crust);
            }
            ThingDef vent = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_Geyser");
            if (vent != null) GenSpawn.Spawn(vent, at, map);
        }

        // the last of a diver: a worn helmet, maybe a lamp, a flare or two, a few coins, on dark silt (round 1206)
        static void LostDiver(Map map, IntVec3 at)
        {
            TerrainDef silt = Floor(CesspitLayers.DarkSilt);
            foreach (IntVec3 c in GenRadial.RadialCellsAround(at, 2.6f, true))
            {
                if (!c.InBounds(map)) continue;
                Clear(map, c);
                if (silt != null && Rand.Chance(0.8f)) map.terrainGrid.SetTerrain(c, silt);
            }
            ThingDef helm = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitHelmet");
            if (helm != null)
            {
                Thing h = ThingMaker.MakeThing(helm, helm.MadeFromStuff ? GenStuff.DefaultStuffFor(helm) : null);
                if (h.def.useHitPoints) h.HitPoints = Mathf.Max(1, Mathf.RoundToInt(h.MaxHitPoints * Rand.Range(0.2f, 0.45f)));
                GenPlace.TryPlaceThing(h, at, map, ThingPlaceMode.Near);
            }
            if (Rand.Chance(0.5f)) Drop(map, PitDiverLamp.LampDef, 1, 1, at, 1.5f);
            if (Rand.Chance(0.6f)) Drop(map, "OS_PitFlare", 1, 2, at, 1.5f);
            Drop(map, "Silver", 8, 30, at, 1.5f);
        }

        // Who guards a nest (the biome's own predators) or keeps a lair (a hunter of divers, the biome's own if it has
        // one, else the one whose home is nearest this depth).
        static ThingDef Guard(int depth, bool hunter)
        {
            PitBiome b = PitBiomes.For(depth, PitBiomes.SeasonNow());
            var mine = new List<ThingDef>();
            if (b != null)
            {
                var names = new List<string>(b.day); names.AddRange(b.night);
                for (int i = 0; i < names.Count; i++)
                {
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(names[i]);
                    FishInfo info = d == null ? null : FishKinds.OfFish(d);
                    if (info == null || info.race == null) continue;
                    bool ok = hunter ? PitCreatures.Sight(d.defName, true) > 0f : info.race.race != null && info.race.race.predator;
                    if (ok && !mine.Contains(d)) mine.Add(d);
                }
            }
            if (mine.Count > 0) return mine.RandomElement();
            if (!hunter) return null;
            ThingDef best = null;
            int gap = 99;
            foreach (string name in PitCreatures.Hunters)
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(name);
                if (d == null || FishKinds.OfFish(d) == null) continue;
                int g = Mathf.Abs(CesspitFish.LayerOf(d) - depth);
                if (g < gap) { gap = g; best = d; }
            }
            return best;
        }

        static Pawn Spawn(Map map, ThingDef fish, IntVec3 at, float radius, int grade)
        {
            FishInfo info = FishKinds.OfFish(fish);
            if (info == null || info.kind == null) return null;
            IntVec3 c = at;
            for (int i = 0; i < 16; i++)
            {
                IntVec3 x = at + GenRadial.RadialPattern[Rand.Range(0, GenRadial.NumCellsInRadius(radius))];
                if (x.InBounds(map) && x.Standable(map)) { c = x; break; }
            }
            Pawn p = PawnGenerator.GeneratePawn(info.kind, null);
            FishGrade.Give(p, grade, FishGrade.RollLook(grade));
            GenSpawn.Spawn(p, c, map, Rot4.Random);
            return p;
        }
    }
}
