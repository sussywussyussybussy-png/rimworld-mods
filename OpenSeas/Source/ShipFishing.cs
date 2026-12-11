// Fishing from ships on the world map.
// A caravan of ships (Vehicle Framework) out on a sea tile gets:
//  - "Fish here": it stops where it is and everyone aboard who can fish does - on deck (a Vehicle Map Framework
//    deck) or in the hull. Each fisher works at the game's own pace (7500 ticks over their Fishing speed, the Animals
//    skill) and lands as many as the game would (its catch-size curve by how many fish are left, times their Fishing
//    yield); they learn Animals as they go. More fishers, more fish. Setting sail ends it.
//  - "Net fishing": with fishing nets rigged at the rails of its decks (Building_FishingNet), every sea tile it sails
//    into fills each net a little. How much: the place (rich coastal shelf or thin open ocean; cold waters richer),
//    the hour (dawn and dusk best), how much that stretch of sea has been fished already, enough hands to work the
//    nets (two nets a hand) and the best fisher's yield, and the net's condition (each stretch wears it a little).
//    A full net is hauled in by the crew; "Haul in the nets" empties them all.
// The catch goes into a fishing crate on a deck if there is one, else into the ship's hold.
// What comes up: the sea's own fish, as the game lists them for the coasts nearby (a land tile beside it), or for its
// climate out on the open ocean (cold: salmon, cod, dogfish; temperate: salmon, bluefish, marlin, flounder; tropical:
// bluefish, tuna, flounder). Offshore, the big ocean fish (tuna, marlin) come up more often; on the coast, flatfish.
// Polluted water brings up toxfish; now and then (never twice in five days) something rare comes up instead - the
// game's own rare catches for that climate.
// Every sea tile has a stock of fish: fishing takes from it and it grows back over days (about 40 fish a day).
// C# 5.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class ShipFishing : WorldComponent
    {
        public class State : IExposable
        {
            public int caravanId;
            public bool rod, net;
            public int lastRare = -999999;
            public bool toldNoHands;
            public void ExposeData()
            {
                Scribe_Values.Look(ref caravanId, "caravan");
                Scribe_Values.Look(ref rod, "rod");
                Scribe_Values.Look(ref net, "net");
                Scribe_Values.Look(ref lastRare, "lastRare", -999999);
            }
        }

        const float StockMax = 220f, RegrowPerDay = 40f, NetBase = 3.5f;
        const int Every = 250, RareCooldown = 300000;
        List<State> states = new List<State>();
        Dictionary<int, float> fished = new Dictionary<int, float>();       // world tile -> fish taken, growing back
        List<int> fishedKeys; List<float> fishedVals;
        static readonly Dictionary<int, float> progress = new Dictionary<int, float>();   // pawn -> towards the next catch

        public ShipFishing(World world) : base(world) { }
        public static ShipFishing Get { get { return Find.World == null ? null : Find.World.GetComponent<ShipFishing>(); } }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref states, "states", LookMode.Deep);
            Scribe_Collections.Look(ref fished, "fished", LookMode.Value, LookMode.Value, ref fishedKeys, ref fishedVals);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (states == null) states = new List<State>();
                if (fished == null) fished = new Dictionary<int, float>();
                states.RemoveAll(s => s == null);
            }
        }

        // ------------------------------------------------------------------ Vehicle Framework, by name
        static Type vcT, pfT, vmT;
        static FieldInfo patherF, pfCaravanF, interiorF;
        static PropertyInfo vehiclesP, allPawnsP, movingP;
        static MethodInfo stopDeadM;
        static ThingDef netDef, crateDef;
        static WorkTypeDef fishingWork;

        public static void Patch(Harmony h, List<string> notes)
        {
            vcT = AccessTools.TypeByName("Vehicles.World.VehicleCaravan");
            pfT = AccessTools.TypeByName("Vehicles.World.VehicleCaravan_PathFollower");
            vmT = AccessTools.TypeByName("VehicleMapFramework.VehiclePawnWithMap");
            if (vcT == null || pfT == null) { notes.Add("ship fishing: Vehicle Framework not found"); return; }
            patherF = AccessTools.Field(vcT, "vehiclePather");
            pfCaravanF = AccessTools.Field(pfT, "caravan");
            vehiclesP = AccessTools.Property(vcT, "VehiclesListForReading");
            allPawnsP = AccessTools.Property(vcT, "AllPawnsAndVehiclePassengers");
            movingP = AccessTools.Property(pfT, "Moving");
            stopDeadM = AccessTools.Method(pfT, "StopDead");
            if (vmT != null) interiorF = AccessTools.Field(vmT, "interiorMap");
            MethodInfo gizmos = AccessTools.DeclaredMethod(vcT, "GetGizmos");
            MethodInfo enter = AccessTools.DeclaredMethod(pfT, "TryEnterNextPathTile");
            if (gizmos == null || vehiclesP == null || patherF == null) { notes.Add("ship fishing: caravans not understood"); return; }
            h.Patch(gizmos, null, new HarmonyMethod(typeof(ShipFishing), "Gizmos_Post"));
            if (enter != null && pfCaravanF != null)
                h.Patch(enter, new HarmonyMethod(typeof(ShipFishing), "Enter_Pre"), new HarmonyMethod(typeof(ShipFishing), "Enter_Post"));
            notes.Add("ship caravans at sea: fish here" + (enter != null ? ", net fishing" : ""));
            MethodInfo nightRest = AccessTools.PropertyGetter(typeof(Caravan), "NightResting");
            MethodInfo satisfyRest = AccessTools.Method(typeof(Caravan_NeedsTracker), "TrySatisfyRestNeed");
            if (nightRest != null)
            {
                h.Patch(nightRest, null, new HarmonyMethod(typeof(ShipFishing), "NightResting_Post"));
                if (satisfyRest != null) h.Patch(satisfyRest, null, new HarmonyMethod(typeof(ShipFishing), "SatisfyRest_Post"));
                notes.Add("ships at sea sail through the night (the crew sleeps aboard)");
            }
            // Vehicle Framework decides a vehicle caravan's night stop itself (it replaces the game's NightResting for
            // them with its own ShouldRestAt), and its arrival estimate asks the same question for every tile of the
            // route. Both are answered at the source as well: no night stop on a tile of open water.
            try
            {
                Type helper = AccessTools.TypeByName("Vehicles.World.VehicleCaravanPathingHelper");
                int n = 0;
                if (helper != null)
                    foreach (MethodInfo m in helper.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
                    {
                        if (m.Name != "ShouldRestAt" || m.ReturnType != typeof(bool)) continue;
                        ParameterInfo[] ps = m.GetParameters();
                        if (ps.Length != 2 || ps[0].ParameterType == vcT) continue;        // the caravan's own goes through NightResting
                        Type second = ps[1].ParameterType.IsByRef ? ps[1].ParameterType.GetElementType() : ps[1].ParameterType;
                        if (second != typeof(PlanetTile)) continue;
                        h.Patch(m, null, new HarmonyMethod(typeof(ShipFishing), "ShouldRest_Post"));
                        n++;
                    }
                if (n == 0) notes.Add("ships at sea: Vehicle Framework's night-stop check not found (its arrival estimate still counts night stops)");
            }
            catch (Exception e) { notes.Add("ships at sea: night-stop check not patched (" + e.Message + ")"); }
        }

        static void ShouldRest_Post(PlanetTile __1, ref bool __result)
        {
            if (!__result) return;
            try { if (__1.Valid && Find.WorldGrid[__1].WaterCovered) __result = false; } catch { }
        }

        // ------------------------------------------------------------------ sailing through the night
        // The game stops every caravan each night for as long as it is dark wherever anyone aboard has a sleep need,
        // however rested they are (the "Rest" button is only the manual stop, so it shows off). A ship out at sea keeps
        // its course instead: the crew sleeps aboard in turns while she sails, so their sleep is restored at night as
        // if the caravan had stopped. Pressing "Rest" still stops her; ashore or on a coast tile nothing changes.
        static readonly Dictionary<int, int> shipCheckedAt = new Dictionary<int, int>();
        static readonly Dictionary<int, bool> shipAtSea = new Dictionary<int, bool>();

        static bool SailingShipAtSea(Caravan c)
        {
            if (c == null) return false;
            int now = Find.TickManager.TicksGame, at; bool v;
            if (shipCheckedAt.TryGetValue(c.ID, out at) && now - at < 250 && shipAtSea.TryGetValue(c.ID, out v)) return v;
            v = IsShipCaravan(c) && AtSea(c);
            shipCheckedAt[c.ID] = now; shipAtSea[c.ID] = v;
            return v;
        }

        static void NightResting_Post(Caravan __instance, ref bool __result)
        {
            if (!__result) return;
            try { if (SailingShipAtSea(__instance)) __result = false; } catch { }
        }

        static void SatisfyRest_Post(Caravan_NeedsTracker __instance, Pawn __0, Need_Rest __1)
        {
            try
            {
                Caravan c = __instance == null ? null : __instance.caravan;
                if (c == null || __1 == null || !c.Spawned) return;
                // the game already let them sleep (stopped, in a bed, carried)
                if (!c.pather.MovingNow || CaravanBedUtility.InCaravanBed(__0) || CaravanCarryUtility.CarriedByCaravan(__0)) return;
                if (!SailingShipAtSea(c) || !CaravanNightRestUtility.RestingNowAt(c.Tile)) return;
                __1.TickResting(StatDefOf.BedRestEffectiveness.valueIfMissing);
            }
            catch { }
        }

        static List<Pawn> VehiclesOf(Caravan c)
        {
            var list = new List<Pawn>();
            try { IList l = vehiclesP.GetValue(c, null) as IList; if (l != null) foreach (object o in l) { Pawn p = o as Pawn; if (p != null) list.Add(p); } } catch { }
            return list;
        }

        static List<Map> DecksOf(Caravan c)
        {
            var list = new List<Map>();
            if (interiorF == null) return list;
            foreach (Pawn v in VehiclesOf(c))
            {
                if (!vmT.IsInstanceOfType(v)) continue;
                Map m = null;
                try { m = interiorF.GetValue(v) as Map; } catch { }
                if (m != null && !list.Contains(m)) list.Add(m);
            }
            return list;
        }

        static object PatherOf(Caravan c) { try { return patherF.GetValue(c); } catch { return null; } }

        static bool Moving(Caravan c)
        {
            object p = PatherOf(c);
            try { return p != null && movingP != null && (bool)movingP.GetValue(p, null); } catch { return false; }
        }

        static void Stop(Caravan c)
        {
            object p = PatherOf(c);
            try { if (p != null && stopDeadM != null) stopDeadM.Invoke(p, null); } catch { }
        }

        static bool AtSea(Caravan c)
        {
            try { return c != null && c.Tile.Valid && Find.WorldGrid[c.Tile].WaterCovered; } catch { return false; }
        }

        static bool IsShipCaravan(Caravan c) { return c != null && vcT != null && vcT.IsInstanceOfType(c) && VehiclesOf(c).Count > 0; }

        // ------------------------------------------------------------------ who fishes
        static bool CanWork(Pawn p)
        {
            if (p == null || p.Dead || p.Downed || p.InMentalState || Mover.IsVehicle(p)) return false;
            if (p.RaceProps == null || !p.RaceProps.Humanlike) return false;
            if (p.Faction != Faction.OfPlayer && !p.IsSlaveOfColony) return false;
            if (p.IsPrisoner) return false;
            try { if (!p.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation)) return false; } catch { }
            return true;
        }

        static bool CanFish(Pawn p)
        {
            if (!CanWork(p)) return false;
            if (fishingWork == null) fishingWork = DefDatabase<WorkTypeDef>.GetNamedSilentFail("Fishing");
            try { if (fishingWork != null && p.WorkTypeIsDisabled(fishingWork)) return false; } catch { }
            try { if (p.WorkTagIsDisabled(WorkTags.Animals)) return false; } catch { }
            return true;
        }

        // Everyone aboard: in the caravan and its hulls, and on its decks.
        static List<Pawn> Aboard(Caravan c, Func<Pawn, bool> ok)
        {
            var list = new List<Pawn>();
            try
            {
                IList all = allPawnsP == null ? null : allPawnsP.GetValue(c, null) as IList;
                if (all != null) foreach (object o in all) { Pawn p = o as Pawn; if (p != null && ok(p) && !list.Contains(p)) list.Add(p); }
            }
            catch { }
            foreach (Pawn p in c.PawnsListForReading) if (ok(p) && !list.Contains(p)) list.Add(p);
            foreach (Map d in DecksOf(c))
                foreach (Pawn p in d.mapPawns.AllPawnsSpawned) if (ok(p) && !list.Contains(p)) list.Add(p);
            return list;
        }

        static List<Building_FishingNet> NetsOf(Caravan c)
        {
            var list = new List<Building_FishingNet>();
            if (netDef == null) netDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_FishingNet");
            if (netDef == null) return list;
            ThingDef mended = DefDatabase<ThingDef>.GetNamedSilentFail(Building_FishingNet.MendedName);     // MENDING THE NETS
            foreach (Map d in DecksOf(c))
            {
                foreach (Thing t in d.listerThings.ThingsOfDef(netDef)) { Building_FishingNet n = t as Building_FishingNet; if (n != null && n.Faction == Faction.OfPlayer) list.Add(n); }
                if (mended != null)
                    foreach (Thing t in d.listerThings.ThingsOfDef(mended)) { Building_FishingNet n = t as Building_FishingNet; if (n != null && n.Faction == Faction.OfPlayer) list.Add(n); }
            }
            return list;
        }

        static float Stat(Pawn p, StatDef s, float dflt)
        {
            try { return s == null ? dflt : p.GetStatValue(s); } catch { return dflt; }
        }

        // ------------------------------------------------------------------ state
        State StateOf(Caravan c, bool make)
        {
            foreach (State s in states) if (s.caravanId == c.ID) return s;
            if (!make) return null;
            State n = new State { caravanId = c.ID };
            states.Add(n);
            return n;
        }

        public float Stock(int tile)
        {
            float f;
            return fished.TryGetValue(tile, out f) ? Mathf.Clamp01(1f - f / StockMax) : 1f;
        }

        void Take(int tile, float n)
        {
            float f;
            fished.TryGetValue(tile, out f);
            fished[tile] = Mathf.Min(StockMax, f + n);
        }

        // ------------------------------------------------------------------ the buttons
        static void Gizmos_Post(object __instance, ref IEnumerable<Gizmo> __result)
        {
            try
            {
                Caravan c = __instance as Caravan;
                ShipFishing w = Get;
                if (c == null || w == null || !c.IsPlayerControlled || !IsShipCaravan(c) || !AtSea(c)) return;
                List<Gizmo> list = new List<Gizmo>(__result);
                list.AddRange(w.Buttons(c));
                __result = list;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] fishing buttons: " + e.Message, 0x0F15A001); }
        }

        IEnumerable<Gizmo> Buttons(Caravan c)
        {
            State s = StateOf(c, false);
            bool rod = s != null && s.rod, net = s != null && s.net;
            List<Pawn> fishers = Aboard(c, CanFish);
            List<Building_FishingNet> nets = NetsOf(c);
            int tile = c.Tile;
            PlanetTile pt = c.Tile;

            float perDay = 0f;
            foreach (Pawn p in fishers) perDay += 60000f / 7500f * Stat(p, StatDefOf.FishingSpeed, 1f) * Place(pt, false) * Mathf.Max(1f, CatchSize(Stock(tile), Stat(p, StatDefOf.FishingYield, 0.75f)));
            Command_Toggle fish = new Command_Toggle
            {
                defaultLabel = "Fish here",
                defaultDesc = "Stop here and fish: everyone aboard who can fish does, on deck or in the hull, at their own Fishing speed and yield (the Animals skill). More fishers bring in more fish. The catch goes into a fishing crate on deck, or the hold. Setting sail stops it."
                    + "\n\nFishers aboard: " + fishers.Count + ". Fish left here: " + Mathf.RoundToInt(Stock(tile) * 100f) + "%." + (fishers.Count > 0 ? " About " + Mathf.RoundToInt(perDay) + " fish a day." : ""),
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Fishing/FishHere", false) ?? BaseContent.BadTex,
                isActive = () => rod,
                toggleAction = delegate { SetRod(c, !rod); }
            };
            if (!rod && fishers.Count == 0) fish.Disable("No one aboard can fish.");
            yield return fish;

            int hands = Aboard(c, CanWork).Count;
            float perTile = nets.Count == 0 ? 0f : NetCatch(c, pt, nets.Count, hands, BestYield(c), 1f) * nets.Count;
            Command_Toggle trawl = new Command_Toggle
            {
                defaultLabel = net ? "Stop net fishing" : "Start net fishing",
                defaultDesc = "Drag the fishing nets rigged at the ship's rails: every stretch of sea it sails into fills them a little, by the place (coastal shelf or open ocean, cold or warm waters), the hour (dawn and dusk best), how much it has been fished, the hands to work the nets (two nets a hand), the best fisher's yield and each net's condition. A full net is hauled in by the crew."
                    + "\n\nNets: " + nets.Count + ", hands: " + hands + (nets.Count > 0 ? ". Here, about " + perTile.ToString("0.#") + " fish a stretch of sea." : "")
                    + (nets.Count > 0 ? "\nIn the nets: " + nets.Sum(n => n.Count) + " / " + nets.Sum(n => n.Cap) + "." : ""),
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Fishing/NetFish", false) ?? BaseContent.BadTex,
                isActive = () => net,
                toggleAction = delegate { State st = StateOf(c, true); st.net = !st.net; st.toldNoHands = false; }
            };
            if (!net && nets.Count == 0) trawl.Disable("No fishing nets are rigged on its decks: build fishing nets at a ship's side (Misc).");
            else if (!net && hands == 0) trawl.Disable("No one aboard to work the nets.");
            yield return trawl;

            if (nets.Any(n => n.Count > 0))
                yield return new Command_Action
                {
                    defaultLabel = "Haul in the nets",
                    defaultDesc = "Haul in every net and put their catch away: " + string.Join("; ", nets.Where(n => n.Count > 0).Select(n => n.Contents()).ToArray()) + ".",
                    icon = ContentFinder<Texture2D>.Get("OpenSeas/Fishing/HaulNets", false) ?? BaseContent.BadTex,
                    action = delegate { foreach (Building_FishingNet n in NetsOf(c)) HaulIn(c, n, false); }
                };
        }

        void SetRod(Caravan c, bool on)
        {
            State s = StateOf(c, true);
            s.rod = on;
            if (on) { Stop(c); Messages.Message(c.LabelCap + " has stopped to fish.", c, MessageTypeDefOf.SilentInput, false); }
        }

        // ------------------------------------------------------------------ the place
        // How good the fishing is here and now, apart from the stock: coast or open ocean, cold or warm, the hour.
        static float Place(PlanetTile t, bool net)
        {
            float f = 1f;
            try
            {
                Tile tile = Find.WorldGrid[t];
                f *= tile.IsCoastal ? (net ? 1.4f : 1.35f) : 0.85f;
                if (tile.temperature < 4f) f *= 1.2f;
                else if (tile.temperature > 22f) f *= 0.95f;
                int h = GenLocalDate.HourOfDay(t);
                if ((h >= 5 && h <= 8) || (h >= 17 && h <= 20)) f *= 1.3f;
                else if (h >= 21 || h <= 4) f *= 1.1f;
                else if (h >= 11 && h <= 15) f *= 0.85f;
            }
            catch { }
            return f;
        }

        // The game's catch-size curve (by how many fish are in the water) times the fisher's yield.
        static readonly SimpleCurve PopCurve = new SimpleCurve { new CurvePoint(25f, 1f), new CurvePoint(100f, 3f), new CurvePoint(300f, 6f) };
        static float CatchSize(float stock, float yield) { return PopCurve.Evaluate(300f * stock) * yield; }

        float BestYield(Caravan c)
        {
            float best = 0.3f;
            foreach (Pawn p in Aboard(c, CanFish)) best = Mathf.Max(best, Stat(p, StatDefOf.FishingYield, 0.75f));
            return best;
        }

        // What one net in this condition takes from a stretch of sea, on average.
        float NetCatch(Caravan c, PlanetTile t, int nets, int hands, float yield, float condition)
        {
            if (nets <= 0) return 0f;
            float crew = Mathf.Min(1f, hands * 2f / nets);
            float skill = 0.7f + 0.3f * Mathf.Clamp(yield, 0.3f, 1.6f);
            return NetBase * Place(t, true) * Stock(t) * crew * skill * Mathf.Lerp(0.15f, 1f, condition);
        }

        // ------------------------------------------------------------------ what comes up
        class Waters { public List<FishChance> common = new List<FishChance>(), uncommon = new List<FishChance>(); public ThingSetMakerDef rare; }
        static readonly Dictionary<int, Waters> waters = new Dictionary<int, Waters>();

        static void AddFish(List<FishChance> to, string defName, float chance)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (d == null || to.Any(f => f.fishDef == d)) return;
            to.Add(new FishChance { fishDef = d, chance = chance });
        }

        static Waters WatersOf(PlanetTile t)
        {
            Waters w;
            if (waters.TryGetValue(t, out w)) return w;
            w = new Waters();
            Tile tile = Find.WorldGrid[t];
            string climate = tile.temperature < 4f ? "Cold" : tile.temperature > 21f ? "Tropical" : "Temperate";
            // the coasts beside it: the game's own saltwater fish for those lands
            try
            {
                var near = new List<PlanetTile>();
                Find.WorldGrid.GetTileNeighbors(t, near);
                foreach (PlanetTile n in near)
                {
                    BiomeDef b = Find.WorldGrid[n].PrimaryBiome;
                    if (b == null || b.fishTypes == null) continue;
                    if (b.fishTypes.saltwater_Common != null) foreach (FishChance f in b.fishTypes.saltwater_Common) if (f != null && f.fishDef != null && !w.common.Any(x => x.fishDef == f.fishDef)) w.common.Add(f);
                    if (b.fishTypes.saltwater_Uncommon != null) foreach (FishChance f in b.fishTypes.saltwater_Uncommon) if (f != null && f.fishDef != null && !w.uncommon.Any(x => x.fishDef == f.fishDef)) w.uncommon.Add(f);
                    if (w.rare == null) w.rare = b.fishTypes.rareCatchesSetMaker;
                }
            }
            catch { }
            // out on the open ocean: its climate's fish
            if (w.common.Count == 0)
            {
                if (climate == "Cold") { AddFish(w.common, "Fish_Salmon", 1f); AddFish(w.common, "Fish_Cod", 1f); AddFish(w.uncommon, "Fish_Dogfish", 1f); }
                else if (climate == "Tropical") { AddFish(w.common, "Fish_Bluefish", 1f); AddFish(w.uncommon, "Fish_Tuna", 1f); AddFish(w.uncommon, "Fish_Flounder", 0.5f); }
                else { AddFish(w.common, "Fish_Salmon", 1f); AddFish(w.common, "Fish_Bluefish", 1f); AddFish(w.uncommon, "Fish_Marlin", 1f); AddFish(w.uncommon, "Fish_Flounder", 0.6f); }
            }
            // offshore the big ocean fish; on the coast the flatfish
            if (!tile.IsCoastal) { if (climate != "Cold") { AddFish(w.uncommon, "Fish_Tuna", 0.8f); AddFish(w.uncommon, "Fish_Marlin", 0.6f); } }
            else AddFish(w.common, "Fish_Flounder", 0.4f);
            if (w.rare == null) w.rare = DefDatabase<ThingSetMakerDef>.GetNamedSilentFail("RareFishingCatches_" + climate);
            waters[t] = w;
            return w;
        }

        static ThingDef PickFish(PlanetTile t)
        {
            try
            {
                Tile tile = Find.WorldGrid[t];
                if (tile.pollution > 0.15f && Rand.Chance(tile.pollution * 0.6f))
                {
                    ThingDef tox = DefDatabase<ThingDef>.GetNamedSilentFail("Fish_Toxfish");
                    if (tox != null) return tox;
                }
                Waters w = WatersOf(t);
                int h = GenLocalDate.HourOfDay(t);
                float unc = 0.05f * (tile.IsCoastal ? 1f : 3f) * (h >= 21 || h <= 4 ? 1.3f : 1f);
                if (w.uncommon.Count > 0 && Rand.Chance(unc)) return w.uncommon.RandomElementByWeight(f => Mathf.Max(0.05f, f.chance)).fishDef;
                if (w.common.Count > 0) return w.common.RandomElementByWeight(f => Mathf.Max(0.05f, f.chance)).fishDef;
            }
            catch { }
            return ShipWork.SeaFish();
        }

        // Something rare instead of fish: the game's rare catches for these waters (never twice in five days).
        List<Thing> Rare(State s, PlanetTile t, float chance)
        {
            int now = Find.TickManager.TicksGame;
            if (now - s.lastRare < RareCooldown || !Rand.Chance(chance)) return null;
            try
            {
                Waters w = WatersOf(t);
                if (w.rare == null || w.rare.root == null) return null;
                List<Thing> got = w.rare.root.Generate();
                if (got == null || got.Count == 0) return null;
                s.lastRare = now;
                return got;
            }
            catch { return null; }
        }

        // ------------------------------------------------------------------ putting it away
        static Pawn HoldFor(Caravan c, Map deck)
        {
            foreach (Pawn v in VehiclesOf(c))
            {
                if (deck == null) return v;
                try { if (interiorF != null && vmT.IsInstanceOfType(v) && interiorF.GetValue(v) == deck) return v; } catch { }
            }
            List<Pawn> all = VehiclesOf(c);
            return all.Count > 0 ? all[0] : null;
        }

        // Into a fishing crate on a deck if there is one, else the ship's hold.
        static void Stow(Caravan c, Thing t, Map deck)
        {
            if (crateDef == null) crateDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_FishingCrate");
            if (crateDef != null)
                foreach (Map d in DecksOf(c))
                    foreach (Thing crate in d.listerThings.ThingsOfDef(crateDef).ToList())
                    {
                        if (GenPlace.TryPlaceThing(t, crate.Position, d, ThingPlaceMode.Direct)) return;
                        if (t.Destroyed) return;
                    }
            Pawn hold = HoldFor(c, deck);
            if (hold != null && hold.inventory != null && hold.inventory.innerContainer.TryAdd(t, true)) return;
            if (!t.Destroyed) CaravanInventoryUtility.GiveThing(c, t);
        }

        void HaulIn(Caravan c, Building_FishingNet n, bool full)
        {
            if (n.Count == 0) return;
            string what = n.Contents();
            foreach (Thing t in n.TakeAll()) Stow(c, t, n.Map);
            if (full) Messages.Message(c.LabelCap + ": a full net hauled in (" + what + ").", c, MessageTypeDefOf.SilentInput, false);
        }

        // ------------------------------------------------------------------ fishing from the ship
        public override void WorldComponentTick()
        {
            int now = Find.TickManager.TicksGame;
            if (now % Every != 0) return;
            try
            {
                if (now % 2500 == 0) Regrow();
                for (int i = states.Count - 1; i >= 0; i--)
                {
                    State s = states[i];
                    Caravan c = Find.WorldObjects.Caravans.FirstOrDefault(x => x.ID == s.caravanId);
                    if (c == null || !s.rod && !s.net) { states.RemoveAt(i); continue; }
                    if (s.rod)
                    {
                        if (!AtSea(c)) s.rod = false;
                        else if (Moving(c)) { s.rod = false; Messages.Message(c.LabelCap + " has set sail: the fishing lines are in.", c, MessageTypeDefOf.SilentInput, false); }
                        else Fish(c, s);
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] ship fishing: " + e, 0x0F15A002); }
        }

        void Regrow()
        {
            float back = RegrowPerDay * 2500f / 60000f;
            foreach (int k in fished.Keys.ToList())
            {
                float v = fished[k] - back;
                if (v <= 0f) fished.Remove(k); else fished[k] = v;
            }
        }

        void Fish(Caravan c, State s)
        {
            List<Pawn> fishers = Aboard(c, CanFish);
            if (fishers.Count == 0) return;
            PlanetTile t = c.Tile;
            float place = Place(t, false);
            foreach (Pawn p in fishers)
            {
                float prog;
                progress.TryGetValue(p.thingIDNumber, out prog);
                prog += Every * Stat(p, StatDefOf.FishingSpeed, 1f) / 7500f * place;
                try { if (p.skills != null) p.skills.Learn(SkillDefOf.Animals, 0.025f * Every); } catch { }
                if (prog >= 1f)
                {
                    prog -= 1f;
                    List<Thing> rare = Rare(s, t, 0.01f);
                    if (rare != null)
                    {
                        foreach (Thing r in rare) Stow(c, r, null);
                        Messages.Message(p.LabelShort + " has brought up something unusual while fishing from " + c.LabelCap + ": " + string.Join(", ", rare.Select(r => r.LabelCap).ToArray()) + ".", c, MessageTypeDefOf.PositiveEvent, false);
                    }
                    else
                    {
                        ThingDef d = PickFish(t);
                        int n = Mathf.Max(1, Mathf.RoundToInt(CatchSize(Stock(t), Stat(p, StatDefOf.FishingYield, 0.75f))));
                        if (d != null)
                        {
                            Thing f = LiveFish.AliveOf(d) ?? ThingMaker.MakeThing(d);        // caught alive (LiveFish.cs)
                            if (!LiveFish.IsLive(f.def)) f.stackCount = Mathf.Min(n, Mathf.Max(1, d.stackLimit));
                            Take(t, f.stackCount);
                            string label = f.stackCount + " " + f.def.label;
                            Stow(c, f, null);
                            if (IsUncommon(t, d)) Messages.Message(p.LabelShort + " landed " + label + " from " + c.LabelCap + ".", c, MessageTypeDefOf.PositiveEvent, false);
                        }
                    }
                }
                progress[p.thingIDNumber] = prog;
            }
        }

        static bool IsUncommon(PlanetTile t, ThingDef d)
        {
            try { return WatersOf(t).uncommon.Any(f => f.fishDef == d) && !WatersOf(t).common.Any(f => f.fishDef == d); } catch { return false; }
        }

        // ------------------------------------------------------------------ net fishing: a sea tile crossed
        static void Enter_Pre(object __instance, out int __state)
        {
            __state = -1;
            try { Caravan c = pfCaravanF.GetValue(__instance) as Caravan; if (c != null) __state = c.Tile; } catch { }
        }

        static void Enter_Post(object __instance, int __state)
        {
            try
            {
                Caravan c = pfCaravanF.GetValue(__instance) as Caravan;
                if (c == null || __state < 0 || (int)c.Tile == __state) return;
                ShipFishing w = Get;
                if (w != null) w.Crossed(c);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] net fishing: " + e.Message, 0x0F15A003); }
        }

        void Crossed(Caravan c)
        {
            State s = StateOf(c, false);
            if (s == null || !s.net || !c.IsPlayerControlled) return;
            PlanetTile t = c.Tile;
            if (!AtSea(c)) return;
            List<Building_FishingNet> nets = NetsOf(c);
            if (nets.Count == 0) { s.net = false; return; }
            int hands = Aboard(c, CanWork).Count;
            if (hands == 0)
            {
                if (!s.toldNoHands) { s.toldNoHands = true; Messages.Message(c.LabelCap + ": nobody aboard can work the nets.", c, MessageTypeDefOf.NegativeEvent, false); }
                return;
            }
            float yield = BestYield(c);
            int total = 0;
            foreach (Building_FishingNet n in nets)
            {
                List<Thing> rare = Rare(s, t, 0.006f);
                if (rare != null)
                {
                    foreach (Thing r in rare) Stow(c, r, n.Map);
                    Messages.Message("Something unusual came up in a net of " + c.LabelCap + ": " + string.Join(", ", rare.Select(r => r.LabelCap).ToArray()) + ".", c, MessageTypeDefOf.PositiveEvent, false);
                }
                int k = GenMath.RoundRandom(NetCatch(c, t, nets.Count, hands, yield, n.Condition) * Rand.Range(0.6f, 1.4f));
                // a few kinds in a haul: shoals come up together
                while (k > 0 && !n.Full)
                {
                    int chunk = Rand.RangeInclusive(1, k);
                    int put = n.Put(PickFish(t), chunk);
                    if (put <= 0) break;
                    k -= chunk; total += put;
                }
                // dragged through the sea it wears
                n.HitPoints = Mathf.Max(1, n.HitPoints - Rand.RangeInclusive(0, 2));
                if (n.Full) HaulIn(c, n, true);
            }
            if (total > 0) Take(t, total);
        }
    }
}
