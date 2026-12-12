// WHAT THE PLACES GIVE (the user, 12 Dec: "EVERY LAYER should serve something besides just fish ... the garage should
// have cars that can be deconstructed for components"). A cesspit feature taken apart (deconstructed) gives what it is
// made of or what is in it: a car its steel and components, an oil drum its fuel, a churn its milk, a cask its drink.
// The yields are given here by the feature's short name and added to those defs when the game starts
// (CompProperties_PitSalvage); "@alcohol", "@cheese" and "@snack" stand for whatever drinks, cheeses and snacks the
// loaded mods have (PitLoot). Selected, a feature says what it would give. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class PitYield
    {
        public string what; public int min, max;
        public PitYield(string what, int min, int max) { this.what = what; this.min = min; this.max = max; }
    }

    public class CompProperties_PitSalvage : CompProperties
    {
        public List<PitYield> yields = new List<PitYield>();
        public CompProperties_PitSalvage() { compClass = typeof(CompPitSalvage); }
    }

    public class CompPitSalvage : ThingComp
    {
        CompProperties_PitSalvage Props { get { return (CompProperties_PitSalvage)props; } }

        public override void PostDestroy(DestroyMode mode, Map previousMap)
        {
            base.PostDestroy(mode, previousMap);
            if (mode != DestroyMode.Deconstruct || previousMap == null) return;
            try
            {
                IntVec3 at = parent.Position;
                foreach (PitYield y in Props.yields)
                {
                    ThingDef d = PitLoot.Resolve(y.what);
                    int n = Rand.RangeInclusive(y.min, y.max);
                    if (d == null || n <= 0) continue;
                    while (n > 0)
                    {
                        Thing t = ThingMaker.MakeThing(d, d.MadeFromStuff ? GenStuff.DefaultStuffFor(d) : null);
                        t.stackCount = Mathf.Min(n, d.stackLimit);
                        n -= t.stackCount;
                        GenPlace.TryPlaceThing(t, at, previousMap, ThingPlaceMode.Near);
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] salvage from a cesspit feature: " + e.Message, 0x5A17A6E); }
        }

        public override string CompInspectStringExtra()
        {
            StringBuilder s = new StringBuilder();
            foreach (PitYield y in Props.yields)
            {
                string l = PitLoot.Label(y.what);
                if (l == null) continue;
                if (s.Length > 0) s.Append(", ");
                s.Append(l);
            }
            return s.Length == 0 ? null : "Taken apart, gives: " + s;
        }
    }

    [StaticConstructorOnStartup]
    public static class PitSalvage
    {
        // short feature name -> what it gives
        static readonly Dictionary<string, PitYield[]> Table = new Dictionary<string, PitYield[]>
        {
            // the motor garage, and every car, cab, van and float on the streets
            { "MotorCar",       new[] { Y("ComponentIndustrial", 1, 3), Y("Steel", 15, 30) } },
            { "CarOnRamp",      new[] { Y("ComponentIndustrial", 2, 3), Y("Steel", 20, 35) } },
            { "Taxicab",        new[] { Y("ComponentIndustrial", 1, 2), Y("Steel", 15, 25) } },
            { "TaxicabLit",     new[] { Y("ComponentIndustrial", 1, 2), Y("Steel", 15, 25) } },
            { "Ambulance",      new[] { Y("ComponentIndustrial", 2, 3), Y("Steel", 20, 30), Y("MedicineIndustrial", 0, 2) } },
            { "MilkFloat",      new[] { Y("ComponentIndustrial", 1, 2), Y("Steel", 10, 20), Y("Milk", 4, 10) } },
            { "OilDrum",        new[] { Y("Chemfuel", 10, 25) } },
            { "MechanicsBench", new[] { Y("ComponentIndustrial", 0, 1), Y("Steel", 5, 10) } },
            { "TyreStack",      new[] { Y("Steel", 2, 5) } },
            // the dairy
            { "MilkChurn",      new[] { Y("Milk", 8, 16) } },
            { "ButterChurn",    new[] { Y("Milk", 3, 6) } },
            { "Separator",      new[] { Y("Milk", 2, 5), Y("Steel", 3, 6) } },
            { "CheeseShelf",    new[] { Y("@cheese", 4, 10) } },
            { "SlateShelf",     new[] { Y("Milk", 4, 8) } },
            { "MilkStand",      new[] { Y("Milk", 6, 12) } },
            // the brewery
            { "CaskRack",       new[] { Y("@alcohol", 0, 2), Y("WoodLog", 2, 4) } },
            { "Copper",         new[] { Y("Steel", 10, 20) } },
            { "CopperLit",      new[] { Y("Steel", 10, 20) } },
            { "BeerEngine",     new[] { Y("@alcohol", 1, 3), Y("Steel", 1, 2) } },
            { "MaltSacks",      new[] { Y("RawCorn", 6, 14) } },
            { "MashTun",        new[] { Y("WoodLog", 6, 12) } },
            { "Dray",           new[] { Y("WoodLog", 10, 20), Y("@alcohol", 1, 3) } },
            // the cinema
            { "CinemaKiosk",    new[] { Y("@snack", 3, 8) } },
            // round 75: the ship graveyard: its boats with their riding lights, and the wrecks' ribs and rudders
            { "SunkDinghyLit", new[] { Y("WoodLog", 6, 12), Y("Steel", 1, 2), Y("Chemfuel", 0, 2) } },
            { "HullRibs",      new[] { Y("WoodLog", 10, 20), Y("Steel", 1, 4) } },
            { "Rudder",        new[] { Y("WoodLog", 6, 12), Y("Steel", 2, 5) } },
            // round 74: the aquarium's tank glass, by day and lit at night
            { "TankGlass",     new[] { Y("Steel", 1, 2), Y("Gold", 0, 1) } },
            { "TankGlassLit",  new[] { Y("Steel", 1, 2), Y("Gold", 0, 1), Y("ComponentIndustrial", 0, 1) } },
            // round 73: the kitchen's stockpot at a boil
            { "StockPotBoiling", new[] { Y("Steel", 6, 12), Y("@snack", 1, 3) } },
            // round 70: the planet walk's sun lit for the night
            { "PlanetSunLit", new[] { Y("BlocksMarble", 8, 14), Y("Gold", 1, 4), Y("ComponentIndustrial", 0, 1) } },
            // round 68: the chemist's retort bench, boiling at night
            { "RetortBenchLit", new[] { Y("Steel", 1, 3), Y("Chemfuel", 1, 3), Y("MedicineHerbal", 0, 1) } },
            // round 67: the store's dummies, by day in their frocks and by night their bare stands
            { "Mannequin",     new[] { Y("WoodLog", 1, 3), Y("Cloth", 3, 6) } },
            { "MannequinGone", new[] { Y("WoodLog", 1, 3) } },
            // round 66: the tailor's sewing machine running at night, and the waistcoat it finished
            { "SewingMachineLit", new[] { Y("Steel", 3, 6), Y("ComponentIndustrial", 0, 1), Y("Cloth", 2, 5) } },
            // round 65: the umbrella stand with its umbrellas out for the night
            { "UmbrellaStandEmpty", new[] { Y("Steel", 2, 4), Y("WoodLog", 0, 1) } },
            // round 64: the barber's pole, by day and by night
            { "BarberPole",    new[] { Y("Steel", 2, 4), Y("ComponentIndustrial", 0, 1) } },
            { "BarberPoleLit", new[] { Y("Steel", 2, 4), Y("ComponentIndustrial", 0, 1) } },
            // round 62: the places still thin on what they give
            // the wishing well: what was thrown in, and what it was built of
            { "CoinHeap",      new[] { Y("Silver", 15, 60) } },
            { "FallenWellRoof",  new[] { Y("WoodLog", 4, 8) } },
            { "WellStones",    new[] { Y("BlocksGranite", 4, 10) } },
            { "WellDoll",      new[] { Y("Cloth", 1, 3) } },
            { "EmptyRope",     new[] { Y("Cloth", 2, 4) } },
            { "RopeLantern",   new[] { Y("Cloth", 2, 4), Y("Steel", 0, 2) } },
            // the drowned garden and the glass garden
            { "GardenUrn",     new[] { Y("BlocksLimestone", 2, 5) } },
            { "Topiary",       new[] { Y("WoodLog", 1, 3) } },
            { "GlassChimes",   new[] { Y("Steel", 0, 1), Y("Silver", 0, 3) } },
            { "GlassCloche",   new[] { Y("Steel", 0, 1) } },
            // the hospital
            { "OperatingTable",  new[] { Y("Steel", 6, 12), Y("MedicineIndustrial", 0, 1) } },
            { "DispensaryShelf",  new[] { Y("WoodLog", 2, 4), Y("MedicineHerbal", 1, 3), Y("MedicineIndustrial", 0, 1) } },
            { "HospitalCot",   new[] { Y("Steel", 3, 6), Y("Cloth", 2, 4) } },
            { "Trolley",       new[] { Y("Steel", 3, 6), Y("MedicineHerbal", 0, 1) } },
            { "DripStand",     new[] { Y("Steel", 2, 4) } },
            { "WardScreen",    new[] { Y("Steel", 1, 3), Y("Cloth", 2, 4) } },
            { "ChapelPew",     new[] { Y("WoodLog", 4, 8) } },
            { "TheatreLamp",   new[] { Y("Steel", 3, 5), Y("ComponentIndustrial", 0, 1) } },
            // the town hall
            { "MayorChair",    new[] { Y("WoodLog", 3, 6), Y("Cloth", 1, 3), Y("Gold", 0, 2) } },
            { "CouncilBench",  new[] { Y("WoodLog", 4, 8) } },
            { "TownClock",     new[] { Y("Steel", 6, 12), Y("ComponentIndustrial", 1, 2) } },
            { "DirectoryShelf",  new[] { Y("WoodLog", 2, 5) } },
            // the hotel
            { "GrandPiano",    new[] { Y("WoodLog", 10, 20), Y("Steel", 3, 6), Y("ComponentIndustrial", 0, 1) } },
            { "LuggageTrolley",  new[] { Y("Steel", 4, 8), Y("Cloth", 0, 3) } },
            { "BarCounter",    new[] { Y("WoodLog", 4, 8), Y("@alcohol", 1, 3) } },
            { "DiningTable",   new[] { Y("WoodLog", 4, 8), Y("Silver", 0, 4) } },
            { "BreakfastTray",  new[] { Y("@snack", 1, 2), Y("Silver", 0, 2) } },
            { "LiftGate",      new[] { Y("Steel", 6, 12) } },
            { "PunchBowl",     new[] { Y("Silver", 2, 8), Y("@alcohol", 0, 2) } },
            { "CardTable",     new[] { Y("WoodLog", 2, 4), Y("Cloth", 0, 1), Y("Silver", 0, 6) } },
            { "GardenFountain",  new[] { Y("BlocksMarble", 3, 8) } },
            // the weather station
            { "Anemometer",    new[] { Y("Steel", 2, 4), Y("ComponentIndustrial", 0, 1) } },
            { "WirelessSet",   new[] { Y("ComponentIndustrial", 1, 2), Y("Steel", 2, 4) } },
            { "RainGauge",     new[] { Y("Steel", 1, 2) } },
            { "SunshineRecorder",  new[] { Y("Steel", 1, 3), Y("Silver", 0, 2) } },
            { "Barometer",     new[] { Y("Steel", 1, 2), Y("ComponentIndustrial", 0, 1) } },
            { "LookoutGlass",  new[] { Y("Steel", 2, 4) } },
            { "ForecastDesk",  new[] { Y("WoodLog", 3, 5) } },
            // the boatyard: timber, mostly
            { "TimberStack",   new[] { Y("WoodLog", 12, 25) } },
            { "SparRack",      new[] { Y("WoodLog", 6, 12) } },
            { "BlockRack",     new[] { Y("WoodLog", 2, 5), Y("Steel", 1, 3) } },
            { "Capstan",       new[] { Y("Steel", 6, 12) } },
            { "TarPot",        new[] { Y("Chemfuel", 1, 4), Y("Steel", 1, 3) } },
            { "TarPotLit",     new[] { Y("Chemfuel", 1, 4), Y("Steel", 1, 3) } },
            { "JoinersBench",  new[] { Y("WoodLog", 4, 8), Y("Steel", 0, 2) } },
            { "SawHorse",      new[] { Y("WoodLog", 2, 4) } },
            { "LaidUpBoat",    new[] { Y("WoodLog", 15, 30), Y("Steel", 2, 5) } },
            { "BoatFrame",     new[] { Y("WoodLog", 8, 16) } },
            // the launderette
            { "Mangle",        new[] { Y("Steel", 6, 10), Y("WoodLog", 1, 3) } },
            { "BigDryer",      new[] { Y("Steel", 8, 14), Y("ComponentIndustrial", 1, 2) } },
            { "Boiler",        new[] { Y("Steel", 10, 18), Y("ComponentIndustrial", 0, 2) } },
            { "ServiceWashBags",  new[] { Y("Cloth", 4, 10) } },
            { "ChangeMachine",  new[] { Y("Steel", 3, 6), Y("Silver", 8, 30) } },
            { "SoapDispenser",  new[] { Y("Steel", 2, 4) } },
            { "FoldingTable",  new[] { Y("WoodLog", 2, 4) } },
            { "TumbleDryer",   new[] { Y("Steel", 6, 12), Y("ComponentIndustrial", 0, 1), Y("Cloth", 0, 3) } },
            { "TumbleDryerOn",  new[] { Y("Steel", 6, 12), Y("ComponentIndustrial", 0, 1), Y("Cloth", 0, 3) } },
            // the bandstand park
            { "LawnMower",     new[] { Y("Steel", 4, 8), Y("ComponentIndustrial", 0, 1) } },
            { "MusicStand",    new[] { Y("Steel", 1, 2) } },
            { "MusicStandLit",  new[] { Y("Steel", 1, 2) } },
            { "RowingBoat",    new[] { Y("WoodLog", 4, 8) } },
            { "KeepersTools",  new[] { Y("Steel", 1, 3), Y("WoodLog", 1, 3) } },
            // round 61: the pawnbroker's three balls, by day and by night
            { "ThreeBalls",    new[] { Y("Steel", 2, 4), Y("Gold", 0, 1) } },
            { "ThreeBallsLit", new[] { Y("Steel", 2, 4), Y("Gold", 0, 1) } },
            // round 60: the upturned aquarium; what is in the sealed dry rooms is worth breaking in for
            { "TapNotice",     new[] { Y("Steel", 2, 4) } },
            { "TankLabel",     new[] { Y("Steel", 0, 1), Y("Gold", 0, 1) } },
            { "Turnstile",     new[] { Y("Steel", 4, 8), Y("ComponentIndustrial", 0, 1), Y("Silver", 2, 12) } },
            { "PottedPalm",    new[] { Y("Steel", 1, 2) } },
            { "ExhibitTable",  new[] { Y("WoodLog", 1, 3), Y("@snack", 1, 2) } },
            { "ExhibitChair",  new[] { Y("WoodLog", 2, 4), Y("Cloth", 0, 2) } },
            { "ExhibitBed",    new[] { Y("Steel", 3, 6), Y("Cloth", 3, 6) } },
            { "ExhibitLamp",   new[] { Y("Steel", 1, 3), Y("ComponentIndustrial", 0, 1), Y("Cloth", 0, 1) } },
            { "ExhibitLampLit", new[] { Y("Steel", 1, 3), Y("ComponentIndustrial", 0, 1), Y("Cloth", 0, 1) } },
            // round 59: the library's returns trolley and the globe
            { "BookTrolley",   new[] { Y("WoodLog", 3, 6), Y("Steel", 1, 2) } },
            { "SchoolGlobe",   new[] { Y("WoodLog", 1, 3), Y("Cloth", 0, 2) } },
            // round 58: the egg orchard's packing shed (eggs left lying about hatch: PitOrchard)
            { "GradingTable",  new[] { Y("OS_PitEggs", 1, 3), Y("WoodLog", 2, 4) } },
            { "EggCrate",      new[] { Y("OS_PitEggs", 2, 6), Y("WoodLog", 1, 2) } },
            // round 57: the layers that gave nothing but their own wonders, everything that can be taken apart
            // the clockworks
            { "Cog",           new[] { Y("Steel", 1, 3) } },
            { "GearWheel",     new[] { Y("Steel", 10, 20), Y("Gold", 0, 1) } },
            { "Escapement",    new[] { Y("Steel", 4, 8), Y("ComponentIndustrial", 0, 1) } },
            { "PendulumBob",   new[] { Y("Steel", 12, 24), Y("Gold", 0, 2) } },
            // the greenhouse
            { "GardenTools",   new[] { Y("Steel", 1, 3), Y("WoodLog", 1, 2) } },
            { "Wheelbarrow",   new[] { Y("WoodLog", 2, 4), Y("Steel", 1, 2) } },
            { "WaterButt",     new[] { Y("WoodLog", 2, 5) } },
            // the sunken city
            { "BlankSignpost",  new[] { Y("WoodLog", 1, 3) } },
            { "TownWell",      new[] { Y("WoodLog", 3, 6), Y("Steel", 1, 3) } },
            { "HouseHearth",   new[] { Y("Steel", 0, 2) } },
            { "HouseHearthLit",  new[] { Y("Steel", 0, 2), Y("WoodLog", 0, 2) } },
            // the drowned hall
            { "Brazier",       new[] { Y("Steel", 3, 6) } },
            { "BrazierLit",    new[] { Y("Steel", 3, 6), Y("Chemfuel", 0, 2) } },
            { "StatueHead",    new[] { Y("BlocksMarble", 2, 5) } },
            { "FallenColumn",  new[] { Y("BlocksMarble", 4, 10) } },
            // the canal
            { "LockSill",      new[] { Y("WoodLog", 4, 8) } },
            { "PaddleGear",    new[] { Y("Steel", 3, 6) } },
            { "Narrowboat",    new[] { Y("WoodLog", 10, 20), Y("Steel", 2, 5), Y("Cloth", 0, 3) } },
            { "NarrowboatLit",  new[] { Y("WoodLog", 10, 20), Y("Steel", 2, 5), Y("Chemfuel", 0, 2) } },
            // the fire station
            { "AlarmBell",     new[] { Y("Steel", 3, 6), Y("Gold", 0, 1) } },
            { "CallBoard",     new[] { Y("WoodLog", 1, 3), Y("ComponentIndustrial", 0, 1) } },
            { "EscapeLadder",  new[] { Y("WoodLog", 4, 8), Y("Steel", 1, 3) } },
            { "BunkBed",       new[] { Y("Steel", 3, 6), Y("Cloth", 2, 4) } },
            // the chemist's
            { "ApothecaryDrawers",  new[] { Y("WoodLog", 2, 4), Y("MedicineHerbal", 0, 2) } },
            { "RetortBench",   new[] { Y("Steel", 1, 3), Y("Chemfuel", 0, 2) } },
            { "WeighingMachine",  new[] { Y("Steel", 3, 6), Y("ComponentIndustrial", 0, 1) } },
            // the mill
            { "MealArk",       new[] { Y("RawCorn", 4, 10), Y("WoodLog", 2, 4) } },
            { "SackHoist",     new[] { Y("Steel", 2, 4), Y("Cloth", 1, 2) } },
            // the library
            { "LibraryLadder",  new[] { Y("WoodLog", 2, 4) } },
            // the waxworks
            { "EyeTray",       new[] { Y("Silver", 1, 6) } },
            { "HeadShelf",     new[] { Y("WoodLog", 1, 3) } },
            { "CellTableau",   new[] { Y("Cloth", 1, 4), Y("WoodLog", 1, 3) } },
            // the allotments
            { "BasketingTable",  new[] { Y("WoodLog", 2, 4) } },
            { "CornBin",       new[] { Y("RawCorn", 3, 9) } },
            { "CabbageRow",    new[] { Y("RawPotatoes", 1, 4) } },
            // the school
            { "DinnerTable",   new[] { Y("WoodLog", 3, 6) } },
            { "Locker",        new[] { Y("Steel", 2, 4), Y("Cloth", 0, 2) } },
            { "HonoursBoard",  new[] { Y("WoodLog", 2, 4), Y("Gold", 0, 1) } },
            // the kitchen
            { "PlateRack",     new[] { Y("WoodLog", 1, 3) } },
            { "StockPot",      new[] { Y("Steel", 4, 10), Y("@snack", 0, 2) } },
            { "PrepTable",     new[] { Y("WoodLog", 2, 4) } },
            // the egg orchard
            { "OrchardLadder",  new[] { Y("WoodLog", 2, 3) } },
            // the barber's
            { "Dustbin",       new[] { Y("Steel", 1, 2) } },
            { "ShopBlind",     new[] { Y("Cloth", 1, 3) } },
            // the lost property office
            { "SortingTable",  new[] { Y("WoodLog", 2, 4), Y("Cloth", 0, 3) } },
            { "CounterBell",   new[] { Y("Steel", 0, 1), Y("Gold", 0, 1) } },
            // round 56: the cottages' iron bedstead
            { "IronBedstead",   new[] { Y("Steel", 3, 6), Y("Cloth", 2, 5) } },
            // round 50: the planet walk
            { "PlanetPlinth",   new[] { Y("BlocksMarble", 4, 8) } },
            { "PlanetSun",      new[] { Y("BlocksMarble", 8, 14), Y("Gold", 1, 4) } },
            // round 48: the ropewalk's tar copper, the weather station's storm signal
            { "TarCopper",      new[] { Y("Steel", 6, 12), Y("Chemfuel", 0, 3) } },
            { "TarCopperLit",   new[] { Y("Steel", 6, 12), Y("Chemfuel", 1, 4) } },
            { "StormCone",      new[] { Y("Cloth", 1, 3), Y("WoodLog", 2, 4) } },
            { "StormConeLit",   new[] { Y("WoodLog", 2, 4), Y("Chemfuel", 1, 2) } },
            // round 47: the hospital's ward tables
            { "WardTable",      new[] { Y("WoodLog", 2, 4), Y("MedicineHerbal", 0, 1) } },
            { "WardTableNight", new[] { Y("WoodLog", 2, 4), Y("MedicineHerbal", 0, 1) } },
            // round 46: the pottery's fire mouths
            { "Firemouth",      new[] { Y("Steel", 1, 2) } },
            { "FiremouthLit",   new[] { Y("Steel", 1, 2) } },
            // round 44: the garden
            { "PottingBench",   new[] { Y("WoodLog", 2, 4) } },
            { "ColdFrame",      new[] { Y("WoodLog", 1, 2), Y("RawPotatoes", 0, 4) } },
            { "GardenShed",     new[] { Y("WoodLog", 6, 12), Y("Steel", 1, 3) } },
            // round 37: the kitchen, the rink, the fair, the studio
            { "PantryShelf",    new[] { Y("@snack", 0, 2), Y("WoodLog", 1, 2) } },
            { "SkateRack",      new[] { Y("Leather_Plain", 1, 3), Y("Steel", 1, 2) } },
            { "PrizeStall",     new[] { Y("@snack", 1, 3), Y("Cloth", 1, 4), Y("WoodLog", 2, 4) } },
            { "PrizeStallLit",  new[] { Y("@snack", 1, 3), Y("Cloth", 1, 4), Y("WoodLog", 2, 4) } },
            { "ShowmansWagonLit", new[] { Y("WoodLog", 6, 12), Y("Cloth", 2, 8), Y("Silver", 0, 10) } },
            { "DevelopingTrays", new[] { Y("Chemfuel", 0, 2), Y("Steel", 0, 1) } },
            // round 36: the ship graveyard
            { "SunkDinghy",      new[] { Y("WoodLog", 3, 6) } },
            { "SunkDinghyLantern", new[] { Y("WoodLog", 3, 6), Y("Chemfuel", 1, 3) } },
            { "ChainHeap",       new[] { Y("Steel", 8, 16) } },
            { "ShipsWheel",      new[] { Y("WoodLog", 3, 6), Y("Steel", 0, 2) } },
            { "Figurehead",      new[] { Y("WoodLog", 6, 10) } },
            // round 36: the bell field
            { "Bathysphere",     new[] { Y("Steel", 20, 40), Y("ComponentIndustrial", 1, 3) } },
            { "BallastWeights",  new[] { Y("Steel", 8, 16) } },
            // round 36: the farms and the mill
            { "Haystack",        new[] { Y("Hay", 10, 20) } },
            { "GrainSacks",      new[] { Y("RawCorn", 4, 10) } },
            // round 36: the ropewalk
            { "HempHanks",       new[] { Y("Cloth", 3, 6) } },
            { "HawserCoil",      new[] { Y("Cloth", 4, 8) } },
            // round 36: the lost property office
            { "LostHeap",        new[] { Y("Cloth", 2, 6), Y("Silver", 0, 6) } },
            { "UmbrellaStand",   new[] { Y("Cloth", 1, 3), Y("Steel", 1, 2) } },
            // round 36: the department store, the studio
            { "CoatRail",        new[] { Y("Cloth", 1, 3) } },
            { "HatStand",        new[] { Y("Cloth", 0, 2), Y("WoodLog", 1, 1) } },
            { "CostumeRail",     new[] { Y("Cloth", 2, 5) } },
            // round 36: the nursery
            { "Wardrobe",        new[] { Y("WoodLog", 3, 6), Y("Cloth", 1, 4) } },
            { "ToyChest",        new[] { Y("WoodLog", 2, 3) } },
            // round 36: the terraces (fire station, launderette, loft)
            { "KitchenRange",    new[] { Y("Steel", 2, 4) } },
            { "WashingLine",     new[] { Y("Cloth", 1, 2) } },
            // round 36: the ballroom, the bandstand, the barber's
            { "EveningCloaks",   new[] { Y("Cloth", 2, 5) } },
            { "SupperTable",     new[] { Y("WoodLog", 3, 5), Y("@snack", 0, 1) } },
            { "Deckchair",       new[] { Y("Cloth", 1, 2), Y("WoodLog", 1, 2) } },
            { "BandInstruments", new[] { Y("Steel", 2, 5), Y("Silver", 0, 5) } },
            { "ShavingStand",    new[] { Y("Steel", 1, 2) } },
            // round 36: every ticket booth
            { "TicketBooth",     new[] { Y("Silver", 3, 12) } },
            // round 36: the library
            { "CardCatalogue",   new[] { Y("WoodLog", 2, 4) } },
            // the lighthouse
            { "OilCans",        new[] { Y("Chemfuel", 3, 8) } },
            // the ice-cream parlour, the waxworks
            { "IceTubs",        new[] { Y("@snack", 1, 3) } },
            { "SodaFountain",   new[] { Y("Steel", 4, 8), Y("Silver", 0, 5) } },
            { "SodaFountainLit", new[] { Y("Steel", 4, 8), Y("Silver", 0, 5) } },
            { "WaxFigure",      new[] { Y("Cloth", 1, 3) } },
            // the menagerie
            { "FeedBarrow",     new[] { Y("Hay", 10, 25), Y("WoodLog", 2, 4) } },
            { "StrawBale",      new[] { Y("Hay", 6, 14) } },
            { "ShowmansWagon",  new[] { Y("WoodLog", 6, 12), Y("Cloth", 2, 8), Y("Silver", 0, 10) } },
            { "CookFire",       new[] { Y("@snack", 1, 3) } },
            // the pottery
            { "KickWheel",      new[] { Y("WoodLog", 3, 6), Y("Steel", 1, 3) } },
            // the tailor's
            { "ClothBolts",     new[] { Y("Cloth", 1, 4) } },
            { "SewingMachine",  new[] { Y("Steel", 3, 6), Y("ComponentIndustrial", 0, 1) } },
            { "HalfSuitDummy",  new[] { Y("Cloth", 2, 5), Y("WoodLog", 1, 2) } },
            // the pawnshop
            { "PawnSortingTable", new[] { Y("Silver", 4, 14), Y("Gold", 0, 2), Y("WoodLog", 2, 4) } },
            { "PawnSafe",       new[] { Y("Steel", 6, 12), Y("Silver", 0, 4) } },
            { "MantelClocks",   new[] { Y("Steel", 1, 3), Y("ComponentIndustrial", 0, 1) } },
            // the apiary
            { "BeeHive",        new[] { Y("WoodLog", 2, 5), Y("OS_PitLimeHoney", 0, 2) } },
            { "HoneyFrames",    new[] { Y("WoodLog", 1, 3), Y("OS_PitLimeHoney", 1, 3) } },
            // the chemist's
            { "MedicineCabinet", new[] { Y("MedicineIndustrial", 1, 3), Y("MedicineHerbal", 1, 4) } },
            // the lido
            { "IceCreamKiosk",  new[] { Y("@snack", 3, 7), Y("Silver", 3, 12) } },
            { "SunLounger",     new[] { Y("WoodLog", 2, 4), Y("Cloth", 1, 3) } },
            // the town hall
            { "RegaliaCase",    new[] { Y("Gold", 4, 9) } },
            { "Bunting",        new[] { Y("Cloth", 3, 7) } },
            { "BuntingLit",     new[] { Y("Cloth", 3, 7) } },
            // the printing works
            { "NewsDesk",       new[] { Y("Steel", 2, 4), Y("WoodLog", 2, 4), Y("ComponentIndustrial", 0, 1) } },
            { "NewsDeskLit",    new[] { Y("Steel", 2, 4), Y("WoodLog", 2, 4), Y("ComponentIndustrial", 0, 1) } },
            { "Guillotine",     new[] { Y("Steel", 6, 12) } },
            { "TypeCase",       new[] { Y("Steel", 1, 2) } },
            // the bakery
            { "CakeStand",      new[] { Y("@snack", 2, 4), Y("Silver", 2, 6) } },
            { "BreadShelf",     new[] { Y("OS_PitDrownedLoaf", 0, 2), Y("WoodLog", 2, 4) } },
            { "FlourSacks",     new[] { Y("RawCorn", 4, 10) } },
            // the smithy
            { "IronStock",      new[] { Y("Steel", 6, 12) } },
            { "CartWheels",     new[] { Y("WoodLog", 6, 12), Y("Steel", 3, 6) } },
            { "ToolRack",       new[] { Y("Steel", 2, 5) } },
            { "Bellows",        new[] { Y("Leather_Plain", 4, 8), Y("WoodLog", 2, 4) } },
            // the telephone exchange
            { "RelayRack",      new[] { Y("Steel", 5, 10), Y("ComponentIndustrial", 0, 2) } },
            { "RelayRackLive",  new[] { Y("Steel", 5, 10), Y("ComponentIndustrial", 0, 2) } },
            { "PhoneBox",       new[] { Y("Steel", 10, 18), Y("Silver", 2, 10) } },
            // the toyshop
            { "ToymakerBench",  new[] { Y("WoodLog", 6, 12), Y("Steel", 2, 5), Y("ComponentIndustrial", 0, 1) } },
            { "JackInTheBox",   new[] { Y("WoodLog", 2, 4), Y("Steel", 1, 2) } },
            { "JackInTheBoxSprung", new[] { Y("WoodLog", 2, 4), Y("Steel", 1, 2) } },
            // the bowling alley
            { "Pinsetter",      new[] { Y("Steel", 10, 20), Y("ComponentIndustrial", 1, 2) } },
            { "LaneBar",        new[] { Y("@alcohol", 2, 5), Y("@snack", 2, 5) } },
            { "ShoeRack",       new[] { Y("Leather_Plain", 3, 8) } },
            { "CinemaPaybox",   new[] { Y("Silver", 15, 45) } },
            { "BalconyFront",   new[] { Y("Gold", 0, 2), Y("WoodLog", 2, 4) } },
            // the post office: what people send to those they love
            { "ParcelRack",     new[] { Y("Silver", 0, 12), Y("MedicineIndustrial", 0, 2), Y("Cloth", 0, 15), Y("ComponentIndustrial", 0, 1), Y("@snack", 0, 4) } },
            { "PillarBox",      new[] { Y("Steel", 8, 15) } },
            { "PostCounter",    new[] { Y("WoodLog", 3, 6), Y("Steel", 1, 3) } },
            // the observatory: brass and lenses
            { "Telescope",      new[] { Y("Steel", 4, 8), Y("ComponentIndustrial", 0, 1) } },
            { "Orrery",         new[] { Y("Steel", 6, 12), Y("Gold", 1, 2) } },
            { "ChartChest",     new[] { Y("WoodLog", 4, 8) } },
            // the theatre: the takings, the interval, the gilt, the velvet
            { "BoxOffice",      new[] { Y("Silver", 25, 70) } },
            { "IntervalBar",    new[] { Y("@alcohol", 2, 5), Y("OS_PitIntervalIce", 2, 5) } },
            { "TheatreBox",     new[] { Y("Gold", 1, 3), Y("WoodLog", 3, 6) } },
            { "StageCurtain",   new[] { Y("Cloth", 15, 30) } },
            // the bathhouse: what was left in the lockers, and the bathhouse's own towels
            { "BathLockers",    new[] { Y("Silver", 3, 12), Y("Steel", 1, 3) } },
            { "TowelStack",     new[] { Y("Cloth", 4, 9) } },
            { "SlipperBath",    new[] { Y("Steel", 8, 14) } },
            { "MassageSlab",    new[] { Y("BlocksMarble", 10, 20) } },
        };

        static PitYield Y(string what, int min, int max) { return new PitYield(what, min, max); }

        static PitSalvage()
        {
            int n = 0;
            foreach (KeyValuePair<string, PitYield[]> kv in Table)
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_" + kv.Key);
                if (d == null) continue;
                if (d.comps == null) d.comps = new List<CompProperties>();
                CompProperties_PitSalvage cp = new CompProperties_PitSalvage();
                cp.yields.AddRange(kv.Value);
                d.comps.Add(cp);
                n++;
            }
            Log.Message("[Open Seas] the cesspit's places give what they hold: " + n + " kinds of feature can be taken apart for something.");
        }
    }
}
