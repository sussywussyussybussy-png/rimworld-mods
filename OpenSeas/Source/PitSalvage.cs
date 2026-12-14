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
            try { GrottoBull.Taken(previousMap, GrottoBull.SalvageBuild); }      // taken from the Grotto Bull's grotto (PitLeviathans.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Grotto Bull's grotto: " + e, 81241076); }
            try { Ironfoot.Taken(previousMap, parent.Position); }      // taken from the Ironfoot's vents (PitLeviathans.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Ironfoot's vents: " + e, 81241085); }
            try { if (parent.def.defName.IndexOf("Amber", StringComparison.Ordinal) >= 0) AmberSleeper.Cracked(previousMap, parent.Position); }      // cracked on the Amber Sleeper's trench
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Amber Sleeper's trench: " + e, 81241092); }
            try { WreckBorer.Heard(previousMap, parent.Position); }      // heard on the Wreck-Borer's ship graveyard (PitLeviathans.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Wreck-Borer's graveyard: " + e, 81241100); }
            try { LashViper.Disturbed(previousMap, parent.Position, parent.def.defName); }      // the Lash Viper's lashes disturbed (PitLashViper.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Lash Viper's lashes: " + e, 81241108); }
            try { SteepleCrab.Taken(previousMap, parent.Position); }      // a shell the Steeple Crab might have moved into (PitSteepleCrab.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Steeple Crab's city: " + e, 81241118); }
            try { Hoardmother.Robbed(previousMap, parent.Position, parent.def.defName); }      // taken from the Hoardmother's garden (PitHoardmother.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Hoardmother's garden: " + e, 81241379); }
            try { Stormwing.Taken(previousMap, parent.Position, parent.def.defName); }      // taken from the Stormwing's sky (PitStormwing.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Stormwing's sky: " + e, 81241387); }
            try { Cantor.Taken(previousMap, parent.Position, parent.def.defName); }      // taken from what was tuned to the Cantor (PitCantor.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Cantor's choir: " + e, 81241396); }
            try { Lightcatcher.Taken(previousMap, parent.Position, parent.def.defName); }      // a piece of the Lightcatcher's forest taken (PitLightcatcher.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Lightcatcher's forest: " + e, 81241402); }
            try { PitchWyrm.Taken(previousMap, parent.Position, parent.def.defName); }      // pitch taken from the Pitch Wyrm's pits (PitPitchWyrm.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Pitch Wyrm's pits: " + e, 81241412); }
            try { Smasher.Taken(previousMap, parent.Position, parent.def.defName); }      // coral, or the clams and conchs, taken from the Smasher's reef (PitSmasher.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Smasher's reef: " + e, 81241419); }
            try { Shroud.Taken(previousMap, parent.Position, parent.def.defName); }      // jellies, or its young the polyps, taken from the Shroud's bloom (PitShroud.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Shroud's bloom: " + e, 81241429); }
            try { Vesper.Taken(previousMap, parent.Position, parent.def.defName); }      // the snow, the lanterns' scales or the squids' eggs taken from the twilight shelf (PitVesper.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Vesper's shelf: " + e, 81241437); }
            try { Clearblood.Taken(previousMap, parent.Position, parent.def.defName); }      // its larder robbed, or a fishing hole cut, on the brinicle field (PitClearblood.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Clearblood's field: " + e, 81241453); }
            try { Fleeceworm.Taken(previousMap, parent.Position, parent.def.defName); }      // its chimneys broken up, in the sulphur springs (PitFleeceworm.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Fleeceworm's springs: " + e, 81241463); }
            try { Skygazer.Taken(previousMap, parent.Position, parent.def.defName); }      // the fallen stars robbed (PitSkygazer.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Skygazer's stars: " + e, 81241473); }
            try { Barrenmaker.Taken(previousMap, parent.Position, parent.def.defName); }      // the cast kelp taken, in the kelp cathedral (PitBarrenmaker.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Barrenmaker's kelp: " + e, 81241483); }
            try { CinderIguana.Taken(previousMap, parent.Position, parent.def.defName); }      // the vents it basks on broken, in the lava gardens (PitCinderIguana.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Cinder Iguana's vents: " + e, 81241493); }
            try { Chainmother.Taken(previousMap, parent.Position, parent.def.defName); }      // the curtain's chains broken, on the glowing curtain (PitChainmother.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Chainmother's chains: " + e, 81241504); }
            try { Quern.Taken(previousMap, parent.Position, parent.def.defName); }      // the pearl beds robbed (PitQuern.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Quern's beds: " + e, 81241514); }
            try { Glory.Taken(previousMap, parent.Position, parent.def.defName); }      // the prism caves' crystal broken (PitGlory.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Glory's crystal: " + e, 81241522); }
            try { Undertaker.Taken(previousMap, parent.Position, parent.def.defName); }      // the whale fall stripped (PitUndertaker.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Undertaker's whale: " + e, 81241531); }
            try { Fourlegs.Taken(previousMap, parent.Position, parent.def.defName); }      // what the brine lake kept, taken (PitFourlegs.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Fourlegs' lake: " + e, 81241541); }
            try { Widower.Taken(previousMap, parent.Position, parent.def.defName); }      // its home's glass broken, in the sponge cathedral (PitWidower.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Widower's cathedral: " + e, 81241550); }
            try { Tongue.Taken(previousMap, parent.Position, parent.def.defName); }      // what the maw has had, taken out of its mouth (PitTongue.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Tongue's maw: " + e, 81241559); }
            try { PitAmberWaking.Broken(previousMap, parent.Position, parent.def.defName); }      // round 544: what was in the amber, awake, gets out (PitAmberWaking.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the amber windows: " + e, 81241576); }
            try { Groundskeeper.Taken(previousMap, parent.Position, parent.def.defName); }      // its garden taken apart (PitGroundskeeper.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Groundskeeper's garden: " + e, 81241568); }
            try { Skyhorn.Taken(previousMap, parent.Position, parent.def.defName); }      // the watchers' camp robbed, or the floes broken (PitSkyhorn.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Skyhorn's shelf: " + e, 81241578); }
            try { Sounder.Taken(previousMap, parent.Position, parent.def.defName); }      // the surveyors' things taken, or the floor broken (PitSounder.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Sounder's floor: " + e, 81241587); }
            try { RoadMother.Taken(previousMap, parent.Position, parent.def.defName); }      // the hunters' things or her shed scales taken (PitRoadMother.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Road-Mother's road: " + e, 81241596); }
            try { Bloodletter.Taken(previousMap, parent.Position, parent.def.defName); }      // the physicians' things taken (PitBloodletter.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Bloodletter's heart: " + e, 81241613); }
            try { Shusher.Taken(previousMap, parent.Position, parent.def.defName); }      // the librarians' things taken (PitShusher.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Shusher's stacks: " + e, 81241622); }
            try { Midnight.Taken(previousMap, parent.Position, parent.def.defName); }      // the clock's own parts taken (PitMidnight.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Midnight's clock: " + e, 81241632); }
            try { OldBlue.Taken(previousMap, parent.Position, parent.def.defName); }       // the kitchen's pots got ready (PitOldBlue.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Blue's pots: " + e, 81241639); }
            try { LastExpress.Taken(previousMap, parent.Position, parent.def.defName); }     // the station's mail got ready (PitLastExpress.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Last Express's mail: " + e, 81241646); }
            try { OldLight.Taken(previousMap, parent.Position, parent.def.defName); }        // the lighthouse's light let go out (PitOldLight.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Old Light's lamp: " + e, 81241655); }
            try { Knell.Taken(previousMap, parent.Position, parent.def.defName); }           // the field's bells stripped (PitKnell.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Knell's bells: " + e, 81241662); }
            try { Showcase.Taken(previousMap, parent.Position, parent.def.defName); }        // the aquarium's dry tanks and feed carts taken apart (PitShowcase.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Showcase's tanks: " + e, 81241671); }
            try { HighDiver.Taken(previousMap, parent.Position, parent.def.defName); }         // the lido's loungers, turnstiles and diving board taken apart (PitHighDiver.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the High Diver's taking: " + e, 81241687); }
            try { LeadingLady.Taken(previousMap, parent.Position, parent.def.defName); }       // the theatre's seats, boxes and great curtain taken apart (PitLeadingLady.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Leading Lady's taking: " + e, 81241696); }
            try { PaintedMare.Taken(previousMap, parent.Position, parent.def.defName); }       // the fair's stalls, dodgems, ticket booth, big wheel and carousel horses taken apart (PitPaintedMare.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Painted Mare's taking: " + e, 81241704); }
            try { OrchardFather.Taken(previousMap, parent.Position, parent.def.defName); }     // the orchard's crates, grading tables, candling booth, brooding stoves and scare-thieves taken apart (PitOrchardFather.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Orchard Father's taking: " + e, 81241713); }
            try { Swallow.Taken(previousMap, parent.Position, parent.def.defName); }    // the upside-down sea's sailors, rafts, floats, nets, anchors, keels, barnacles, oars or lines taken apart (PitSwallow.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Swallow's taking: " + e, 81241756); }
            try { Unclaimed.Taken(previousMap, parent.Position, parent.def.defName); }    // the lost property office's stands, heaps, shelves, tables, desks, bells, bicycles, trolleys, gloves or dummy taken apart (PitUnclaimed.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Unclaimed's taking: " + e, 81241764); }
            try { Firmament.Taken(previousMap, parent.Position, parent.def.defName); }    // the observatory's telescopes, floor lights, orreries, chart drawers, chests and tables, star plates, lens shards or dome sheets taken apart (PitFirmament.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Firmament's taking: " + e, 81241773); }
            try { ReturnToSender.Taken(previousMap, parent.Position, parent.def.defName); }    // the post office's racks, counter, scales, sorting table, mail sacks, dead-letter door (PitReturnToSender.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Return to Sender's taking: " + e, 81241793); }
            try { OldBogey.Taken(previousMap, parent.Position, parent.def.defName); }    // the nursery's cradles, toy chest, rocking chair, fire, clothes horse, tin bath (PitOldBogey.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Bogey's taking: " + e, 81241783); }
            try { Glazier.Taken(previousMap, parent.Position, parent.def.defName); }    // the glass garden's flowers, jars, chimes, skeps, cans, baths, benches or glass plants taken apart (PitGlazier.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Glazier's taking: " + e, 81241748); }
            try { Bishop.Taken(previousMap, parent.Position, parent.def.defName); }     // the salt cathedral's altar, font, confessional, votives, kneelers, lamps, censer ash or saints taken apart (PitBishop.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Bishop's taking: " + e, 81241740); }
            try { Mourner.Taken(previousMap, parent.Position, parent.def.defName); }     // the hall's stone divers, plinths, tablets, braziers and offerings taken apart (PitMourner.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Mourner's taking: " + e, 81241731); }
            try { Chaperone.Taken(previousMap, parent.Position, parent.def.defName); }     // the ballroom's gold chairs, gilt mirrors, chandeliers, band and stair taken apart (PitChaperone.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Chaperone's taking: " + e, 81241722); }
            try { OldSoak.Taken(previousMap, parent.Position, parent.def.defName); }         // the bathhouse's lockers and slipper baths taken apart (PitOldSoak.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Old Soak's lockers: " + e, 81241680); }
            try { BarThornCutter.Cut(previousMap, parent); }      // a moon thorn cut, counted for the thorn-cutter's apprentice (BarThornCutter.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the thorn-cutter's count: " + e, 81241444); }
            try
            {
                IntVec3 at = parent.Position;
                float led = 1f;
                try { led = PitLayerSixLife.LedBonus(parent); }      // a wreck a wreckfish led a diver to (PitLayerSixLife.cs)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the wreckfish's wreck: " + e, 81241113); }
                foreach (PitYield y in Props.yields)
                {
                    ThingDef d = PitLoot.Resolve(y.what);
                    int n = Rand.RangeInclusive(y.min, y.max);
                    if (led > 1f && n > 0) n = Mathf.CeilToInt(n * led);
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
            // round 112: the terraces' back yards
            { "AshBin",         new[] { Y("Steel", 2, 4) } },
            { "RagCart",        new[] { Y("Cloth", 4, 10), Y("WoodLog", 2, 4) } },          // round 124: the rag-and-bone man's cart
            { "RagCartLit", new[] { Y("Cloth", 4, 10), Y("WoodLog", 2, 4) } },               // round 287: its night twin
            { "Dartboard",      new[] { Y("WoodLog", 1, 3) } },                              // round 131: the pub's darts cabinet
            { "MarketStall",    new[] { Y("RawPotatoes", 2, 6), Y("WoodLog", 2, 4), Y("Cloth", 1, 2) } },   // round 132: the greengrocer's stall
            { "MarketStallLit",    new[] { Y("RawPotatoes", 2, 6), Y("WoodLog", 2, 4), Y("Cloth", 1, 2) } },   // round 145: its night twin
            { "PackingCases",   new[] { Y("WoodLog", 2, 4), Y("@snack", 0, 1) } },             // round 134: the cases, the tea chest
            { "PackingCasesLit", new[] { Y("WoodLog", 2, 4), Y("@snack", 0, 1) } },             // round 291: its night twin
            { "VacancyCard",    new[] { Y("WoodLog", 1, 2), Y("Cloth", 1, 3) } },              // round 137: the frame, the lace
            { "VacancyCardLit", new[] { Y("WoodLog", 1, 2), Y("Cloth", 1, 3) } },              // round 141: its night twin
            { "PlaybillHoarding", new[] { Y("WoodLog", 4, 8) } },                         // round 138: the boards
            { "PlaybillHoardingLit", new[] { Y("WoodLog", 4, 8), Y("Steel", 1, 2) } },          // round 144: its night twin, and the lamp
            { "GiltWindow",     new[] { Y("WoodLog", 1, 3), Y("Gold", 0, 1), Y("Cloth", 0, 2) } },   // round 140: the frame, the leaf, the curtain
            { "GiltWindowLit",     new[] { Y("WoodLog", 1, 3), Y("Gold", 0, 1), Y("Cloth", 0, 2) } },   // round 148: its night twin
            { "WatchmansHut",   new[] { Y("WoodLog", 2, 4), Y("Cloth", 1, 2), Y("Steel", 1, 2) } },   // round 149: the boards, the canvas, the devil
            { "WatchmansHutLit", new[] { Y("WoodLog", 2, 4), Y("Cloth", 1, 2), Y("Steel", 1, 2) } },  // round 149: its night twin
            // round 125: pieces that gave nothing though there is something in them
            { "Reeds",          new[] { Y("Hay", 2, 5) } },                                  // dry reeds and bulrushes
            { "BarberTill",     new[] { Y("Silver", 1, 6), Y("Steel", 1, 2) } },             // the change in the drawer
            { "TowelSteamer",   new[] { Y("Steel", 3, 6), Y("Cloth", 1, 3) } },              // the copper urn, its towels
            { "WaitingTable",   new[] { Y("WoodLog", 2, 4) } },
            { "CapPegs",        new[] { Y("Cloth", 1, 3), Y("Steel", 0, 1) } },              // the caps and the muffler on them
            { "YardPrivy",      new[] { Y("WoodLog", 2, 4) } },
            // round 109: the terraces' corner shops and pubs
            { "ShopCounter",    new[] { Y("WoodLog", 3, 6), Y("@snack", 0, 2) } },
            { "PubBar",         new[] { Y("WoodLog", 3, 6), Y("@alcohol", 0, 2) } },
            { "PubBarLit",      new[] { Y("WoodLog", 3, 6), Y("@alcohol", 0, 2) } },       // round 110: its night twin
            // round 108: the observatory's chart rooms
            { "StarChartDrawers", new[] { Y("WoodLog", 4, 8) } },
            { "StarChartTable",   new[] { Y("WoodLog", 6, 10), Y("Cloth", 0, 2) } },
            // round 107: the clockworks' bells and weights
            { "HourBell",       new[] { Y("Steel", 8, 14) } },
            { "HourBellLit",  new[] { Y("Steel", 8, 14) } },                                // round 255: its night twin
            { "DrivingWeight",  new[] { Y("Steel", 10, 18) } },
            // round 104: the fair's rides
            { "SwingBoats",     new[] { Y("WoodLog", 4, 8), Y("Steel", 2, 4) } },
            { "ShowmansEngine", new[] { Y("Steel", 20, 40), Y("ComponentIndustrial", 1, 3) } },
            { "ShowmansEngineLit", new[] { Y("Steel", 20, 40), Y("ComponentIndustrial", 1, 3) } },   // round 105: its night twin
            // round 97: the school's milk
            { "SchoolMilkCrate", new[] { Y("Milk", 2, 5) } },
            // round 96: the ballroom's maze
            { "MazeHedge",     new[] { Y("WoodLog", 1, 2) } },
            // round 81: the field of bells, a lamp lit inside
            { "UprightBellLit", new[] { Y("Steel", 15, 30), Y("ComponentIndustrial", 1, 2), Y("Chemfuel", 0, 1) } },
            // round 80: the garden's urns in flower at night
            { "GardenUrnBloom", new[] { Y("BlocksLimestone", 2, 5), Y("MedicineHerbal", 0, 1) } },
            // round 79: the greenhouse's paraffin heaters, cold by day and lit at night: the paraffin left in their tanks
            { "ParaffinHeater",    new[] { Y("Steel", 3, 6), Y("Chemfuel", 1, 3) } },
            { "ParaffinHeaterLit", new[] { Y("Steel", 3, 6), Y("Chemfuel", 1, 2) } },
            // round 78: the clockworks' great wheel with its jewels glowing: the gold of their settings comes away with it
            { "GearWheelJewelled", new[] { Y("Steel", 10, 20), Y("Gold", 1, 2) } },
            // round 77: the orchard's grading table, candling at night
            { "GradingTableLit", new[] { Y("OS_PitEggs", 1, 3), Y("WoodLog", 2, 4) } },
            // round 76: everything else the places are furnished with, so that nothing in a layer is only scenery (the
            // user: "EVERY LAYER should serve something besides just fish"). Night twins give as their day pieces do.
            // seating and tables
            { "Armchair",      new[] { Y("WoodLog", 2, 4), Y("Cloth", 2, 4), Y("Leather_Plain", 0, 2) } },
            { "Settee",        new[] { Y("WoodLog", 3, 6), Y("Cloth", 3, 6) } },
            { "VelvetChair",   new[] { Y("WoodLog", 1, 3), Y("Cloth", 2, 5) } },
            { "BentwoodChair",  new[] { Y("WoodLog", 1, 3) } },
            { "HighStool",     new[] { Y("WoodLog", 1, 2) } },
            { "WireChair",     new[] { Y("Steel", 1, 3) } },
            { "RockingChair",  new[] { Y("WoodLog", 3, 5), Y("Cloth", 0, 2) } },
            { "Bench",         new[] { Y("WoodLog", 3, 6) } },
            { "LaunderetteBench",  new[] { Y("Steel", 3, 5) } },
            { "Booth",         new[] { Y("WoodLog", 4, 8), Y("Cloth", 2, 4) } },
            { "TheatreSeats",  new[] { Y("Steel", 2, 4), Y("Cloth", 1, 3) } },
            { "DomeSeats",     new[] { Y("Steel", 2, 4), Y("Cloth", 1, 3) } },
            { "CafeTable",     new[] { Y("Steel", 1, 2), Y("BlocksMarble", 0, 2) } },
            { "TeaTable",      new[] { Y("WoodLog", 2, 4), Y("Cloth", 0, 1) } },
            { "RinkTable",     new[] { Y("WoodLog", 2, 3) } },
            { "MessTable",     new[] { Y("WoodLog", 4, 8) } },
            { "KitchenTable",  new[] { Y("WoodLog", 3, 6) } },
            { "FarmTable",     new[] { Y("WoodLog", 4, 8) } },
            { "MarbleTable",   new[] { Y("BlocksMarble", 4, 8), Y("Steel", 0, 1) } },
            { "RestCouch",     new[] { Y("WoodLog", 3, 6), Y("Cloth", 2, 4) } },
            { "HotelBed",      new[] { Y("WoodLog", 4, 8), Y("Cloth", 4, 8) } },
            { "Wheelchair",    new[] { Y("WoodLog", 3, 6), Y("Steel", 2, 4) } },
            { "Nightstand",    new[] { Y("WoodLog", 2, 4), Y("MedicineHerbal", 0, 1) } },
            { "NightstandLit", new[] { Y("WoodLog", 2, 4), Y("MedicineHerbal", 0, 1) } },     // round 214: its night twin
            // desks and counters
            { "ReadingDesk",   new[] { Y("WoodLog", 3, 6) } },
            { "ReadingDeskLit",  new[] { Y("WoodLog", 3, 6), Y("Chemfuel", 0, 1) } },
            { "WritingDesk",   new[] { Y("WoodLog", 3, 6) } },
            { "WritingDeskLit",  new[] { Y("WoodLog", 3, 6), Y("Chemfuel", 0, 1) } },
            { "WatchDesk",     new[] { Y("WoodLog", 3, 6), Y("Steel", 0, 2) } },
            { "WatchDeskLit",  new[] { Y("WoodLog", 3, 6), Y("Steel", 0, 2), Y("Chemfuel", 0, 1) } },
            { "KeepersDesk",   new[] { Y("WoodLog", 3, 6), Y("Steel", 0, 1) } },
            { "KeepersDeskLit", new[] { Y("WoodLog", 3, 6), Y("Steel", 0, 1) } },            // round 217: its night twin
            { "LedgerDesk",    new[] { Y("WoodLog", 3, 6), Y("Silver", 0, 3) } },
            { "LedgerDeskLit", new[] { Y("WoodLog", 3, 6), Y("Silver", 0, 3) } },            // round 214: its night twin
            { "MatronDesk",    new[] { Y("WoodLog", 3, 6), Y("MedicineIndustrial", 0, 1) } },
            { "SupervisorDesk",  new[] { Y("WoodLog", 3, 6), Y("ComponentIndustrial", 0, 1) } },
            { "TeachersDesk",  new[] { Y("WoodLog", 3, 6) } },
            { "TeachersDeskLit", new[] { Y("WoodLog", 3, 6) } },                             // round 216: its night twin
            { "RetouchingDesk",  new[] { Y("WoodLog", 3, 5), Y("Chemfuel", 0, 1) } },
            { "NatureTable",   new[] { Y("WoodLog", 2, 4) } },
            { "TrainTable",    new[] { Y("WoodLog", 4, 8), Y("Steel", 2, 5), Y("ComponentIndustrial", 0, 1) } },
            { "Counter",       new[] { Y("WoodLog", 4, 8) } },
            { "GlassCounter",  new[] { Y("WoodLog", 3, 6), Y("Steel", 1, 2), Y("Silver", 0, 3) } },
            { "FarmDresser",   new[] { Y("WoodLog", 4, 8) } },
            { "JarShelf",      new[] { Y("WoodLog", 2, 4), Y("@snack", 0, 2) } },
            { "BrokersShelf",  new[] { Y("Silver", 2, 8), Y("Gold", 0, 1), Y("WoodLog", 1, 3) } },
            { "PledgeShelf",   new[] { Y("Silver", 2, 6), Y("Steel", 1, 3) } },
            { "WindowDisplay",  new[] { Y("Cloth", 2, 5), Y("WoodLog", 1, 3), Y("Silver", 0, 2) } },
            { "WindowDisplayLit", new[] { Y("Cloth", 2, 5), Y("WoodLog", 1, 3), Y("Silver", 0, 2) } },   // round 122: its night twin
            { "PhotoFrames",   new[] { Y("WoodLog", 1, 2), Y("Silver", 0, 1) } },
            // lamps and lights
            { "IronLamppost",  new[] { Y("Steel", 4, 8), Y("Chemfuel", 0, 1) } },
            { "IronLamppostLit",  new[] { Y("Steel", 4, 8), Y("Chemfuel", 0, 1) } },
            { "Gasolier",      new[] { Y("Steel", 3, 6), Y("Gold", 0, 1), Y("Chemfuel", 0, 2) } },
            { "GasolierLit",   new[] { Y("Steel", 3, 6), Y("Gold", 0, 1), Y("Chemfuel", 0, 2) } },
            { "PoolLamp",      new[] { Y("Steel", 3, 6), Y("ComponentIndustrial", 0, 1) } },
            { "PoolLampLit",   new[] { Y("Steel", 3, 6), Y("ComponentIndustrial", 0, 1) } },
            { "LanternPane",   new[] { Y("Steel", 1, 3) } },
            { "LanternPaneLit",  new[] { Y("Steel", 1, 3), Y("Chemfuel", 0, 1) } },
            { "NaphthaFlare",  new[] { Y("Steel", 1, 3), Y("Chemfuel", 1, 4) } },
            { "NaphthaFlareLit",  new[] { Y("Steel", 1, 3), Y("Chemfuel", 1, 4) } },
            { "GhostLight",    new[] { Y("Steel", 1, 2), Y("ComponentIndustrial", 0, 1) } },
            { "GhostLightDark",  new[] { Y("Steel", 1, 2), Y("ComponentIndustrial", 0, 1) } },
            { "BelishaBeacon",  new[] { Y("Steel", 2, 4), Y("ComponentIndustrial", 0, 1) } },
            { "BowlingSign",   new[] { Y("Steel", 2, 4), Y("ComponentIndustrial", 0, 1) } },
            { "BowlingSignLit",  new[] { Y("Steel", 2, 4), Y("ComponentIndustrial", 0, 1) } },
            { "FlashStand",    new[] { Y("Steel", 1, 3), Y("Chemfuel", 0, 1) } },
            { "FlashStandLit",  new[] { Y("Steel", 1, 3), Y("Chemfuel", 0, 1) } },
            { "HangingMirrorball",  new[] { Y("Silver", 1, 3), Y("Steel", 1, 2) } },
            { "HangingMirrorballLit",  new[] { Y("Silver", 1, 3), Y("Steel", 1, 2) } },
            { "FilmPoster",    new[] { Y("Cloth", 1, 2) } },
            { "FilmPosterLit",  new[] { Y("Cloth", 1, 2), Y("Steel", 0, 1) } },
            // mirrors and clocks
            { "BarberMirror",  new[] { Y("WoodLog", 1, 3), Y("Silver", 1, 3) } },
            { "ChevalGlass",   new[] { Y("WoodLog", 2, 4), Y("Silver", 1, 3) } },
            { "ThreeWayMirror",  new[] { Y("WoodLog", 2, 4), Y("Silver", 2, 5) } },
            { "StationClock",  new[] { Y("Steel", 2, 5), Y("ComponentIndustrial", 0, 1), Y("Gold", 0, 1) } },
            { "SquareClock",   new[] { Y("Steel", 2, 5), Y("ComponentIndustrial", 0, 1) } },
            { "ClockPole",     new[] { Y("Steel", 3, 6), Y("ComponentIndustrial", 0, 1) } },
            { "RaceClock",     new[] { Y("Steel", 1, 3), Y("ComponentIndustrial", 0, 1) } },
            // machines and instruments
            { "Gramophone",    new[] { Y("WoodLog", 1, 3), Y("Steel", 1, 2), Y("ComponentIndustrial", 0, 1) } },
            { "FairOrgan",     new[] { Y("WoodLog", 6, 12), Y("Steel", 2, 4), Y("ComponentIndustrial", 1, 2) } },
            { "RinkOrgan",     new[] { Y("WoodLog", 6, 12), Y("Steel", 2, 4), Y("ComponentIndustrial", 1, 2) } },
            { "SchoolPiano",   new[] { Y("WoodLog", 8, 14), Y("Steel", 1, 3) } },
            { "FiddleRack",    new[] { Y("WoodLog", 3, 6) } },
            { "ProjectorConsole",  new[] { Y("Steel", 4, 8), Y("ComponentIndustrial", 1, 2) } },
            { "WallPhone",     new[] { Y("Steel", 2, 4), Y("ComponentIndustrial", 0, 1) } },
            { "PhoneBoxLit",   new[] { Y("Steel", 10, 18), Y("Silver", 2, 10) } },
            { "MotorCarLit",   new[] { Y("ComponentIndustrial", 1, 3), Y("Steel", 15, 30) } },
            { "Dodgem",        new[] { Y("Steel", 8, 14), Y("ComponentIndustrial", 0, 1) } },
            { "BigWheel",      new[] { Y("Steel", 30, 60), Y("ComponentIndustrial", 1, 3) } },
            { "BigWheelLit",   new[] { Y("Steel", 30, 60), Y("ComponentIndustrial", 1, 3) } },
            { "HoneyExtractor",  new[] { Y("Steel", 4, 8), Y("OS_PitLimeHoney", 0, 2) } },
            { "HoneyExtractorLit", new[] { Y("Steel", 4, 8), Y("OS_PitLimeHoney", 0, 2) } },   // round 218: its night twin
            { "ButterWorker",  new[] { Y("WoodLog", 3, 5) } },
            { "Foghorn",       new[] { Y("Steel", 10, 20), Y("ComponentIndustrial", 1, 2) } },
            { "ShoreGleanings", new[] { Y("WoodLog", 4, 8), Y("Cloth", 0, 2), Y("Steel", 0, 1) } },   // round 265: the lighthouse keepers' gleanings
            { "ShoreGleaningsLit", new[] { Y("WoodLog", 4, 8), Y("Cloth", 0, 2), Y("Steel", 0, 1) } }, // round 275: its night twin
            { "ChannelBuoy",    new[] { Y("Steel", 4, 8), Y("ComponentIndustrial", 0, 1) } },   // round 265: the lighthouse's buoys
            { "ChannelBuoyLit", new[] { Y("Steel", 4, 8), Y("ComponentIndustrial", 0, 1) } },    // round 267: its night twin
            { "UprightBell",   new[] { Y("Steel", 15, 30), Y("ComponentIndustrial", 1, 2) } },
            { "MillWheel",     new[] { Y("WoodLog", 20, 40), Y("Steel", 2, 5) } },
            { "SpurWheel",     new[] { Y("Steel", 10, 20) } },
            { "RopeWheel",     new[] { Y("WoodLog", 6, 12), Y("Steel", 1, 3) } },
            { "RopeJack",      new[] { Y("Steel", 2, 4) } },
            { "RevolvingDoor",  new[] { Y("Steel", 6, 12), Y("WoodLog", 4, 8) } },
            { "RollerShutter",  new[] { Y("Steel", 4, 8) } },
            { "TeaShutter",    new[] { Y("Steel", 2, 4) } },
            { "TeaShutterOpen",  new[] { Y("Steel", 2, 4) } },
            // stairs
            { "GrandStair",    new[] { Y("WoodLog", 12, 24), Y("Gold", 0, 1) } },
            { "HotelStair",    new[] { Y("WoodLog", 12, 24), Y("Gold", 0, 1) } },
            { "BallroomStair",  new[] { Y("WoodLog", 12, 24), Y("Gold", 0, 1) } },
            // stone
            { "StoneBalustrade",  new[] { Y("BlocksMarble", 4, 8) } },
            { "Sundial",       new[] { Y("BlocksGranite", 6, 10), Y("Steel", 1, 2) } },
            { "DrinkingFountain",  new[] { Y("BlocksGranite", 4, 8), Y("Steel", 1, 2) } },
            { "FlowerUrn",     new[] { Y("BlocksLimestone", 3, 6) } },
            { "NameTablet",    new[] { Y("BlocksMarble", 6, 10) } },
            { "EmptyPlinth",   new[] { Y("BlocksMarble", 6, 12) } },
            { "EmptyPlinthLit",  new[] { Y("BlocksMarble", 6, 12) } },   // round 249: its night twin
            { "NamelessStatue",  new[] { Y("BlocksMarble", 10, 20) } },
            { "Milestone",     new[] { Y("BlocksGranite", 4, 8) } },
            { "ImposingStone",  new[] { Y("BlocksGranite", 10, 20) } },
            { "Cairn",         new[] { Y("BlocksGranite", 6, 12) } },
            { "ChapelAltar",   new[] { Y("BlocksMarble", 8, 14), Y("Gold", 0, 2) } },
            // cloth and clothes
            { "FittingCurtain",  new[] { Y("Cloth", 3, 6) } },
            { "HorrorsCurtain",  new[] { Y("Cloth", 4, 8) } },
            { "HorrorsCurtainOpen",  new[] { Y("Cloth", 4, 8) } },
            { "TapeMeasures",  new[] { Y("Cloth", 1, 2), Y("Steel", 0, 1) } },
            { "PledgedCoats",  new[] { Y("Cloth", 6, 12), Y("Leather_Plain", 0, 2) } },
            { "ClothesHorse",  new[] { Y("WoodLog", 2, 3), Y("Cloth", 1, 3) } },
            { "CoatPegs",      new[] { Y("WoodLog", 1, 2), Y("Cloth", 1, 3) } },
            { "CoatPegsEmpty",  new[] { Y("WoodLog", 1, 2) } },
            { "MailSacks",     new[] { Y("Cloth", 3, 6), Y("Silver", 0, 3) } },
            { "VeilAndSmoker",  new[] { Y("Cloth", 1, 2), Y("Steel", 1, 2) } },
            { "BackdropBalustrade",  new[] { Y("Cloth", 6, 12), Y("WoodLog", 2, 4) } },
            { "BackdropGarden",  new[] { Y("Cloth", 6, 12), Y("WoodLog", 2, 4) } },
            { "BackdropSea",   new[] { Y("Cloth", 6, 12), Y("WoodLog", 2, 4) } },
            { "PaintedTown",   new[] { Y("Cloth", 6, 12), Y("WoodLog", 2, 4) } },
            { "LostKite",      new[] { Y("Cloth", 1, 2), Y("WoodLog", 0, 1) } },
            { "Weathervanes",  new[] { Y("Steel", 2, 4) } },              // round 512: the drowned sky's banks and bow
            { "SpiltColours",  new[] { Y("OS_PitGlass", 1, 2) } },
            { "BallLightning", new[] { Y("ComponentIndustrial", 0, 1) } },  // a spark caught in a jar; the Stormwing feels it go
            { "LostKiteLantern", new[] { Y("Cloth", 1, 2), Y("WoodLog", 0, 1) } },          // round 95: its night twin
            { "Lash",          new[] { Y("Cloth", 2, 4) } },
            { "LashWet",       new[] { Y("Cloth", 2, 4) } },                                   // round 93: its night twin
            { "Scarecrow",     new[] { Y("WoodLog", 1, 3), Y("Cloth", 2, 4) } },
            { "ScarecrowLantern", new[] { Y("WoodLog", 1, 3), Y("Cloth", 2, 4) } },           // round 152: its night twin
            { "Headstone",      new[] { Y("BlocksSlate", 2, 5) } },                            // round 153: the slate
            { "InnSign",        new[] { Y("WoodLog", 2, 4), Y("Steel", 1, 2) } },              // round 160: the inn
            { "InnSignLit",     new[] { Y("WoodLog", 2, 4), Y("Steel", 1, 2) } },              // round 161: its night twin
            { "TapCasks",       new[] { Y("WoodLog", 2, 4), Y("@alcohol", 1, 3) } },
            { "ShootingGallery", new[] { Y("WoodLog", 3, 5), Y("Steel", 1, 3) } },             // round 162: the fair
            { "CandyFlossStall", new[] { Y("WoodLog", 1, 3), Y("@snack", 2, 5) } },
            { "ShootingGalleryLit", new[] { Y("WoodLog", 3, 5), Y("Steel", 1, 3) } },          // round 163: night twins
            { "CandyFlossStallLit", new[] { Y("WoodLog", 1, 3), Y("@snack", 2, 5) } },
            { "BrainCoral",     new[] { Y("BlocksLimestone", 8, 16) } },                       // round 164: the reef
            { "ReefSchooner",   new[] { Y("WoodLog", 25, 45), Y("Steel", 6, 12), Y("Cloth", 6, 14) } },
            { "RedCoral",       new[] { Y("Silver", 4, 8), Y("Gold", 0, 1) } },                 // round 250: the reef's lagoon
            { "BrainCoralSpawning", new[] { Y("BlocksLimestone", 8, 16) } },                // round 165: its night twin
            { "SnaggedAnchor",  new[] { Y("Steel", 12, 25) } },                                // round 166: the kelp cathedral
            { "SnaggedAnchorLit", new[] { Y("Steel", 12, 25) } },                           // round 251: its night twin
            { "WrackHeap",      new[] { Y("OS_PitHarvest_BellKelp", 3, 8), Y("Hay", 6, 14) } },
            { "WrackHeapLit", new[] { Y("OS_PitHarvest_BellKelp", 3, 8), Y("Hay", 6, 14) } }, // round 251: its night twin
            { "FrozenTent",     new[] { Y("Cloth", 10, 18), Y("WoodLog", 2, 4), Y("Pemmican", 4, 10) } },   // round 167: the ice grotto
            { "ManhaulSledge",  new[] { Y("WoodLog", 5, 9), Y("Pemmican", 8, 16) } },
            { "ExpeditionDepot", new[] { Y("Pemmican", 8, 14), Y("Steel", 1, 3) } },   // round 570: the ice grotto
            { "IceAxe",         new[] { Y("Steel", 2, 4), Y("Cloth", 2, 4) } },
            { "FrozenTentLit",  new[] { Y("Cloth", 10, 18), Y("WoodLog", 2, 4), Y("Pemmican", 4, 10) } },   // round 168: its night twin
            { "SpireStump",     new[] { Y("OS_PitGlass", 4, 8), Y("Steel", 1, 2) } },           // round 169: the glass forest
            { "OldestSpire",    new[] { Y("OS_PitGlass", 20, 34) } },                            // round 572: the glass forest
            { "CuttersCairn",   new[] { Y("OS_PitGlass", 3, 6) } },
            { "CaughtDiver",    new[] { Y("Steel", 10, 18), Y("Silver", 20, 45) } },      // round 577, the glowing curtain
            { "SurveyTripod",   new[] { Y("Steel", 6, 12), Y("ComponentIndustrial", 0, 1) } },      // round 578, the prism caves
            { "KelpCutterHull", new[] { Y("Steel", 25, 40), Y("WoodLog", 10, 20), Y("ComponentIndustrial", 1, 2) } },   // round 579, the kelp cathedral
            { "AmberFall",      new[] { Y("Jade", 2, 4) } },                                       // round 580, the amber trench
            { "AmberBeads",     new[] { Y("Jade", 0, 1) } },
            { "PickersLadder",  new[] { Y("Cloth", 4, 8), Y("WoodLog", 2, 4) } },
            { "KelpBale",       new[] { Y("OS_PitHarvest_BellKelp", 2, 5), Y("Hay", 8, 16) } },
            { "BullKelpBells",  new[] { Y("OS_PitHarvest_BellKelp", 4, 8) } },
            { "SpireStumpLit", new[] { Y("OS_PitGlass", 4, 8), Y("Steel", 1, 2) } },        // round 255: its night twin
            { "GlassLitter",    new[] { Y("OS_PitGlass", 1, 3) } },                              // the glass forest's shed flakes (taking them wakes the Lightcatcher)
            { "SpireShoots",    new[] { Y("OS_PitGlass", 2, 4) } },                              // new spires, broken off at the root
            { "StreamGlass",    new[] { Y("OS_PitGlass", 1, 3) } },                              // the cold stream's glass pebbles
            { "StreamGlassLit", new[] { Y("OS_PitGlass", 1, 3) } },                              // and its night twin
            { "PaneRack",       new[] { Y("OS_PitGlass", 14, 26), Y("WoodLog", 3, 5) } },
            { "PaneRackLit", new[] { Y("OS_PitGlass", 14, 26), Y("WoodLog", 3, 5) } },   // round 208: its night twin
            { "SpentHarpoon",   new[] { Y("Steel", 3, 6), Y("Cloth", 1, 3) } },                 // round 170: the whale fall
            { "Ambergris",      new[] { Y("MedicineHerbal", 2, 5), Y("Silver", 10, 25) } },
            { "VertebraLamp",   new[] { Y("Chemfuel", 3, 6), Y("Steel", 1, 2) } },              // round 209: the ambergris diggers' lamp
            { "VertebraLampLit", new[] { Y("Chemfuel", 3, 6), Y("Steel", 1, 2) } },             // round 209: its night twin
            { "StrewnBones",    new[] { Y("Chemfuel", 2, 4) } },                               // round 238: the whale fall's strewn bones
            { "BoneOilSeep",    new[] { Y("Chemfuel", 3, 6) } },                                // round 272: the whale fall's oil seeps
            { "Baleen",         new[] { Y("Silver", 2, 4) } },                                    // round 312: whalebone, carried off the jaw
            { "BacterialMat",   new[] { Y("Chemfuel", 1, 2) } },                                  // round 366: the whale fall's bacterial mats
            { "SharkTeeth",     new[] { Y("Silver", 1, 3) } },                                    // round 453: shed teeth, sold as curios
            { "BacterialMatLit", new[] { Y("Chemfuel", 1, 2) } },                                  // round 367: its night twin
            { "BaleenLit", new[] { Y("Silver", 2, 4) } },                                          // round 315: its night twin
            { "FrozenCatch",    new[] { Y("OS_IceBlock", 2, 4) } },                             // round 171: the brinicle field
            { "IceFishingHole", new[] { Y("WoodLog", 2, 3), Y("OS_IceBlock", 1, 2) } },              // round 210: the ice fisher's hole
            { "IceFishingHoleLit", new[] { Y("WoodLog", 2, 3), Y("OS_IceBlock", 1, 2) } },           // round 210: its night twin
            { "BrineCrystals",  new[] { Y("OS_SeaSalt", 8, 16) } },
            { "GhostNet",       new[] { Y("Cloth", 3, 6) } },                                   // round 172: the twilight shelf
            { "TrawlDoor",      new[] { Y("Steel", 8, 14), Y("WoodLog", 3, 6) } },
            { "TrawlDoorLit", new[] { Y("Steel", 8, 14), Y("WoodLog", 3, 6) } },            // round 259: its night twin
            { "SeaLilies",      new[] { Y("Silver", 2, 4) } },                                  // round 244: the twilight shelf
            { "BlackCoral",     new[] { Y("Silver", 3, 6), Y("Gold", 0, 1) } },                 // round 297: the twilight shelf's black coral
            { "GlassFloats",    new[] { Y("OS_PitGlass", 3, 6), Y("Cloth", 1, 2) } },          // round 173: the jellyfish bloom
            { "JellyCrock",     new[] { Y("@snack", 3, 6), Y("Cloth", 1, 2), Y("WoodLog", 1, 1) } },   // round 213: the jelly-catcher's crock
            { "MoonJellies",    new[] { Y("InsectJelly", 1, 3) } },                              // round 349: the bloom's sunk moon jellies
            { "CrustRafts",     new[] { Y("BlocksSlate", 4, 8), Y("OS_PitGlass", 0, 2) } },         // round 601: the lava gardens' crust rafts on the flows
            { "Fumaroles",      new[] { Y("Chemfuel", 2, 4) } },                                  // round 601: the sulphur round the cone's fumaroles
            { "Lavacicles",     new[] { Y("OS_PitGlass", 1, 3) } },                               // round 601: the lava tubes' glazed drips
            { "OtterAnvils",    new[] { Y("BlocksGranite", 4, 8), Y("Silver", 1, 2), Y("@snack", 0, 1) } },   // round 603: the otters' anvil stones in the wild kelp, and the pearliest of their shells
            { "SwallowedAnchor", new[] { Y("Steel", 15, 30) } },                                  // round 605: the black maw's swallowed anchors, chain and all
            { "SlimeKnot",      new[] { Y("Cloth", 3, 6), Y("@snack", 1, 2) } },                 // round 605: hagfish knotted in their slime, the slime spun out into thread
            { "Bezoar",         new[] { Y("Gold", 2, 5), Y("Silver", 8, 15) } },                 // round 605: the maw's coughed-up bezoars, and what was swallowed in them
            { "PeleTears",      new[] { Y("OS_PeleTears", 2, 5) } },                             // round 434: the lava field's Pele's tears (bar 337)
            { "PeleTearsLit",   new[] { Y("OS_PeleTears", 2, 5) } },                             // and their night twin
            { "AshDrifts",      new[] { Y("OS_PitAsh", 2, 4) } },                                // round 434: the lava field's ash drifts (bar 336)
            { "AshDriftsLit",   new[] { Y("OS_PitAsh", 2, 4) } },                                // and their night twin
            { "SpiculeMats",    new[] { Y("OS_Spicules", 3, 6) } },                              // round 438: the sponges' spicule drifts (bar 340)
            { "SpiculeMatsLit", new[] { Y("OS_Spicules", 3, 6) } },                              // and their night twin
            { "ClinkerHeaps",   new[] { Y("Steel", 2, 4) } },                                    // round 442: the smithy's clinker and scale
            { "ClinkerHeapsLit", new[] { Y("Steel", 2, 4) } },                                    // round 443: its night twin
            { "CastShoes",      new[] { Y("Steel", 1, 2) } },                                    // round 442: a cast horseshoe
            { "GlassFloatsLit", new[] { Y("OS_PitGlass", 3, 6), Y("Cloth", 1, 2) } },          // and its night twin
            { "AmberBasket",    new[] { Y("Jade", 6, 12), Y("WoodLog", 0, 1) } },               // round 174: the amber trench
            { "AmberBasketLit", new[] { Y("Jade", 6, 12), Y("WoodLog", 0, 1) } },               // round 207: its night twin
            { "SieveCradle",    new[] { Y("WoodLog", 4, 7), Y("Steel", 1, 2), Y("Jade", 1, 3) } },
            { "SieveCradleLit",  new[] { Y("WoodLog", 4, 7), Y("Steel", 1, 2), Y("Jade", 1, 3) } },   // round 241: its night twin
            { "TallyStone",     new[] { Y("BlocksSlate", 10, 18) } },                       // round 175: the aurora shelf
            { "TallyStoneLit", new[] { Y("BlocksSlate", 10, 18) } },                         // round 283: its night twin
            { "LightJars",      new[] { Y("OS_PitGlass", 2, 4) } },
            { "SealHole",       new[] { Y("OS_IceBlock", 2, 4) } },                              // round 223: the aurora shelf's floes
            { "WatchersSledge", new[] { Y("Leather_Plain", 8, 15), Y("WoodLog", 4, 6), Y("Cloth", 1, 2), Y("OS_PitGlass", 1, 2) } },   // round 223
            { "WatchersSledgeLit", new[] { Y("Leather_Plain", 8, 15), Y("WoodLog", 4, 6), Y("Cloth", 1, 2), Y("OS_PitGlass", 1, 2) } }, // round 299: its night twin
            { "IceHummock",     new[] { Y("OS_IceBlock", 1, 3) } },                              // round 228: the aurora shelf
            { "LichenMat",      new[] { Y("Hay", 4, 8) } },                                      // round 280: lichen fed on the lights
            { "EiderNest",      new[] { Y("Cloth", 2, 4) } },                                   // round 302: the aurora shelf's eider down
            { "EiderNestLit", new[] { Y("Cloth", 2, 4) } },                                      // round 303: its night twin
            { "Waymark",        new[] { Y("BlocksSlate", 6, 12), Y("Leather_Plain", 0, 1) } },  // round 257: the watchers' waymarks
            { "WaymarkLit",   new[] { Y("BlocksSlate", 6, 12), Y("Leather_Plain", 0, 1) } }, // round 259: its night twin
            { "ColdChimney",    new[] { Y("Steel", 8, 14), Y("Gold", 0, 2) } },                // round 176: the brine vents
            { "FallenChimney",  new[] { Y("Steel", 14, 24), Y("Gold", 1, 4) } },
            { "EggBasket",      new[] { Y("OS_PitEggs", 1, 3), Y("WoodLog", 1, 2), Y("Cloth", 1, 2) } },   // round 211: the vent cooks
            { "EggBasketLit",   new[] { Y("OS_PitEggs", 1, 3), Y("WoodLog", 1, 2), Y("Cloth", 1, 2) } },   // round 211: its night twin
            { "BuriedSupper",   new[] { Y("MealSimple", 1, 2), Y("Cloth", 0, 1) } },                  // round 317: the vent cooks' pit supper
            { "BuriedSupperLit", new[] { Y("MealSimple", 1, 2), Y("Cloth", 0, 1) } },                  // round 319: its night twin
            { "Tubeworms",      new[] { Y("Leather_Plain", 1, 3) } },                            // round 234: the brine vents' rift
            { "SulphideLumps",  new[] { Y("Steel", 2, 4), Y("Silver", 1, 4), Y("Gold", 0, 1) } },   // round 248: the brine vents
            { "NoduleField",    new[] { Y("Steel", 3, 6), Y("Silver", 0, 2) } },                   // round 285: the far plains' nodules
            { "VolcanicBomb",   new[] { Y("BlocksSlate", 6, 10), Y("OS_PitGlass", 1, 3) } },    // round 177: the lava gardens
            { "CrackPot",       new[] { Y("Steel", 3, 5), Y("EggChickenUnfertilized", 4, 8) } },
            { "Hornito",        new[] { Y("BlocksSlate", 3, 6) } },                              // round 233: the lava gardens
            { "GlassHair",      new[] { Y("OS_PitGlass", 1, 3) } },                                // round 318: the fire lake's spun glass
            { "GlassHairLit", new[] { Y("OS_PitGlass", 1, 3) } },                                   // round 323: its night twin
            { "SmokeRack",      new[] { Y("Pemmican", 3, 6), Y("WoodLog", 2, 4) } },                // round 268: the lava cooks' smoking racks
            { "SmokeRackLit", new[] { Y("Pemmican", 3, 6), Y("WoodLog", 2, 4) } },                   // round 271: its night twin
            { "LavaTree",       new[] { Y("BlocksSlate", 2, 4), Y("WoodLog", 0, 2) } },              // round 294: the lava gardens' tree moulds
            { "LavaTreeLit", new[] { Y("BlocksSlate", 2, 4), Y("WoodLog", 0, 2) } },                  // round 295: its night twin
            { "PitchBarrels",   new[] { Y("Chemfuel", 15, 30), Y("WoodLog", 3, 5) } },          // round 178: the tar pits
            { "PitchBarrelsLit", new[] { Y("Chemfuel", 15, 30), Y("WoodLog", 3, 5) } },          // round 207: its night twin
            { "PitchKettle",    new[] { Y("Steel", 15, 25), Y("WoodLog", 4, 8), Y("Chemfuel", 5, 10) } },   // round 220: the skimmers' camp
            { "PitchKettleLit", new[] { Y("Steel", 15, 25), Y("WoodLog", 4, 8), Y("Chemfuel", 5, 10) } },   // round 220: its night twin
            { "SkimmersShelter", new[] { Y("Cloth", 10, 18), Y("WoodLog", 3, 6) } },                         // round 220
            { "AsphaltMound",   new[] { Y("Chemfuel", 3, 6) } },                                 // round 224: the tar flats
            { "PitchedSnag",    new[] { Y("WoodLog", 8, 16), Y("Chemfuel", 2, 5) } },              // round 252: the tar flats' drowned wood
            { "PitchedSnagLit", new[] { Y("WoodLog", 8, 16), Y("Chemfuel", 2, 5) } },       // round 263: its night twin
            { "MiredCart",      new[] { Y("WoodLog", 8, 14), Y("Steel", 2, 4), Y("Chemfuel", 0, 3) } },   // round 273: the tar pits' mired carts
            { "SkimmingRaft",   new[] { Y("WoodLog", 4, 8), Y("Chemfuel", 1, 3), Y("Steel", 0, 1) } },   // round 289: the skimmers' rafts
            { "TarRushes",      new[] { Y("Hay", 2, 4) } },                                     // round 304: the tar pits' rushes
            { "TarRushesLit", new[] { Y("Hay", 2, 4) } },                                        // round 307: its night twin
            { "TarBlisters",    new[] { Y("Chemfuel", 1, 3) } },                                 // round 314: the pits' gas domes
            { "TarBlistersLit", new[] { Y("Chemfuel", 1, 3) } },                                  // round 315: its night twin
            { "ScavengerDen",   new[] { Y("Leather_Plain", 2, 4), Y("ElephantTusk", 0, 1) } },       // round 292: what the scavengers dragged home
            { "SkimmingRaftLit", new[] { Y("WoodLog", 4, 8), Y("Chemfuel", 1, 3), Y("Steel", 0, 1) } },   // round 291: its night twin
            { "MiredCartLit", new[] { Y("WoodLog", 8, 14), Y("Steel", 2, 4), Y("Chemfuel", 0, 3) } },      // round 275: its night twin
            { "TarTusks",       new[] { Y("ElephantTusk", 2, 2) } },
            { "CondensingPipes", new[] { Y("Chemfuel", 8, 15), Y("BlocksGranite", 4, 8) } },   // round 179: the sulphur springs
            { "SulphurBaskets", new[] { Y("Chemfuel", 6, 12), Y("WoodLog", 1, 2) } },
            { "SulphurBasketsLit", new[] { Y("Chemfuel", 6, 12), Y("WoodLog", 1, 2) } },     // round 207: its night twin
            { "BathingSteps",   new[] { Y("WoodLog", 3, 6), Y("Cloth", 1, 2) } },                // round 222: bathing in the springs
            { "BathingStepsLit", new[] { Y("WoodLog", 3, 6), Y("Cloth", 1, 2) } },                // round 283: its night twin
            { "RobeBench",      new[] { Y("WoodLog", 3, 5), Y("Cloth", 8, 14) } },               // round 222
            { "RobeBenchLit",   new[] { Y("WoodLog", 3, 5), Y("Cloth", 8, 14) } },               // round 222: its night twin
            { "Brimstone",      new[] { Y("Chemfuel", 2, 4) } },                                 // round 226: the sulphur flats
            { "SulphurBarrow",  new[] { Y("Chemfuel", 4, 8), Y("WoodLog", 2, 4), Y("Steel", 0, 1) } }, // round 253: the miners' tracks
            { "SulphurCakes",   new[] { Y("Chemfuel", 2, 5), Y("WoodLog", 1, 2) } },               // round 274: the sulphur miners' drying boards
            { "MudPot",         new[] { Y("MedicineHerbal", 1, 2) } },                            // round 288: the flats' mud, for poultices
            { "SteamMoss",      new[] { Y("MedicineHerbal", 0, 1), Y("Hay", 1, 3) } },              // round 308: the warm ground's moss
            { "SteamMossLit", new[] { Y("MedicineHerbal", 0, 1), Y("Hay", 1, 3) } },                 // round 311: its night twin
            { "SulphurCakesLit", new[] { Y("Chemfuel", 2, 5), Y("WoodLog", 1, 2) } },               // round 275: its night twin
            { "SulphurBarrowLit", new[] { Y("Chemfuel", 4, 8), Y("WoodLog", 2, 4), Y("Steel", 0, 1) } }, // round 259: its night twin
            { "GuideStake",     new[] { Y("Steel", 1, 2), Y("Cloth", 2, 4) } },                // round 180: the pressing dark
            { "DeadEndCache",   new[] { Y("Pemmican", 6, 12), Y("MedicineHerbal", 2, 4), Y("Steel", 1, 2) } },
            { "DitchedTank",    new[] { Y("Steel", 6, 10) } },                                 // round 564: the pressing dark's squeezes
            { "CrushedLantern", new[] { Y("Steel", 1, 3), Y("OS_PitGlass", 1, 2) } },
            { "SpentFlares",    new[] { Y("Chemfuel", 1, 3) } },                              // round 592: the pressing dark's flares, gauges and moults
            { "PinnedGauge",    new[] { Y("Steel", 1, 2), Y("OS_PitGlass", 1, 1) } },
            { "CrayfishMoults", new[] { Y("OS_CrabChitin", 2, 4) } },
            { "FrostFerns",     new[] { Y("OS_PitGlass", 1, 2) } },                           // round 593: the glass forest's ferns, chimes, rubbings and panes
            { "ChimeSpire",     new[] { Y("OS_PitGlass", 2, 3), Y("Cloth", 1, 1) } },
            { "StagRubbing",    new[] { Y("OS_PitGlass", 1, 1) } },
            { "DroppedPane",    new[] { Y("OS_PitGlass", 2, 4) } },
            { "FallenWhale",    new[] { Y("Chemfuel", 4, 8), Y("BlocksMarble", 2, 3) } },                           // round 594: the glowing curtain's whale fall, egg masses, diving bell and lost lamps
            { "SquidEggMass",   new[] { Y("InsectJelly", 3, 6) } },
            { "SunkDiveBell",   new[] { Y("Steel", 12, 20), Y("ComponentIndustrial", 1, 2) } },
            { "LostLamp",       new[] { Y("ComponentIndustrial", 0, 1), Y("Chemfuel", 2, 4) } },
            { "VotiveLamps",    new[] { Y("Chemfuel", 1, 2), Y("Silver", 3, 8) } },                               // round 595: the drowned hall's votive lamps, helmets, books and mason's benches
            { "OfferedHelmet",  new[] { Y("Steel", 6, 10), Y("ComponentIndustrial", 0, 1) } },
            { "BookOfNames",    new[] { Y("WoodLog", 6, 10), Y("Cloth", 3, 6), Y("Gold", 1, 2) } },
            { "MasonsBench",    new[] { Y("BlocksMarble", 8, 14), Y("Steel", 2, 4) } },
            { "LastWords",      new[] { Y("BlocksSlate", 8, 14), Y("Steel", 1, 2) } },
            { "SaltFont",         new[] { Y("OS_PitSalt", 12, 20) } },                           // round 567: the salt cathedral's furnishings
            { "SaltConfessional", new[] { Y("OS_PitSalt", 8, 14), Y("Steel", 1, 3) } },
            { "MinersTools",      new[] { Y("Steel", 4, 7), Y("WoodLog", 2, 4) } },
            { "CaughtCrate",    new[] { Y("Cloth", 8, 16), Y("Steel", 2, 4), Y("WoodLog", 2, 4) } },   // round 181: the glowing curtain
            { "CrustedBottles", new[] { Y("@alcohol", 2, 4) } },
            { "SaltRakings",    new[] { Y("OS_SeaSalt", 15, 25) } },                          // round 182: the brine lake
            { "FlamingoNest",   new[] { Y("OS_PitEggs", 0, 1) } },                               // round 256: the brine lake's colonies
            { "SaltRakingsLit",  new[] { Y("OS_SeaSalt", 15, 25) } },   // round 237: its night twin
            { "PickleCrocks",   new[] { Y("@snack", 3, 6) } },
            { "CrockFloat",     new[] { Y("@snack", 1, 3), Y("WoodLog", 0, 1) } },                    // round 276: the brine lake's picklers' floats
            { "PeggedHide",     new[] { Y("Leather_Plain", 4, 8), Y("OS_SeaSalt", 0, 2) } },          // round 290: the tanners' hides
            { "PeggedHideLit", new[] { Y("Leather_Plain", 4, 8), Y("OS_SeaSalt", 0, 2) } },            // round 295: its night twin
            { "Glasswort",      new[] { Y("Hay", 2, 4), Y("OS_SeaSalt", 0, 2) } },                    // round 306: the salt marsh's samphire
            { "GlasswortLit", new[] { Y("Hay", 2, 4), Y("OS_SeaSalt", 0, 2) } },                       // round 307: its night twin
            { "CrockFloatLit", new[] { Y("@snack", 1, 3), Y("WoodLog", 0, 1) } },                      // round 279: its night twin
            { "PickleCrocksLit", new[] { Y("@snack", 3, 6) } },   // round 208: its night twin
            { "HydrateMound",   new[] { Y("Chemfuel", 10, 20) } },                              // round 219: the brine lake's cold seeps
            { "HydrateMoundLit", new[] { Y("Chemfuel", 10, 20) } },                              // round 283: its night twin
            { "MusselClump",    new[] { Y("OS_SeaPearl", 0, 1) } },
            { "TufaTower",      new[] { Y("BlocksLimestone", 5, 10) } },                         // round 229: the brine lake's shore
            { "VotiveOffering", new[] { Y("Silver", 15, 35), Y("Gold", 0, 1) } },              // round 183: the sponge cathedral
            { "VotiveOfferingLit", new[] { Y("Silver", 15, 35), Y("Gold", 0, 1) } },   // round 206: its night twin
            { "PilgrimCairn",   new[] { Y("BlocksGranite", 8, 14) } },
            { "BrittleStarBed", new[] { Y("OS_PitEggs", 0, 1) } },                               // round 361: brittle stars outside the sponge cathedral
            { "BrittleStarBedLit", new[] { Y("OS_PitEggs", 0, 1) } },                             // round 363: its night twin
            { "FallenSponge",   new[] { Y("OS_PitGlass", 3, 6) } },
            { "HornRecorder",   new[] { Y("Steel", 5, 9), Y("ComponentIndustrial", 1, 1), Y("WoodLog", 2, 3) } },   // round 184: the bone choir
            { "HornRecorderLit", new[] { Y("Steel", 5, 9), Y("ComponentIndustrial", 1, 1), Y("WoodLog", 2, 3) } }, // round 255: its night twin
            { "TuningForks",    new[] { Y("Steel", 3, 6), Y("Silver", 4, 10) } },
            { "HummingShells",  new[] { Y("Silver", 2, 5) } },                                  // round 246: the bone choir
            { "SalvageWinch",   new[] { Y("WoodLog", 6, 10), Y("Steel", 4, 8), Y("Cloth", 2, 3) } },   // round 185: the ship graveyard
            { "SalvageWinchLit", new[] { Y("WoodLog", 6, 10), Y("Steel", 4, 8), Y("Cloth", 2, 3) } },   // round 206: its night twin
            { "FittingsPile",   new[] { Y("Steel", 10, 18), Y("Silver", 5, 15), Y("Cloth", 2, 4) } },
            { "SpilledCargo",   new[] { Y("WoodLog", 2, 5), Y("Cloth", 0, 3) } },          // round 397: the ship graveyard
            { "SunkBuoys",      new[] { Y("Steel", 2, 4) } },
            { "SunkBuoysLit", new[] { Y("Steel", 2, 4) } },   // round 399: its night twin
            { "KrakenHoard",    new[] { Y("Silver", 8, 20) } },                                // round 186: the kraken's garden
            { "KrakenHoardLit", new[] { Y("Silver", 8, 20) } },                             // round 251: its night twin
            { "InkPots",        new[] { Y("OS_SquidInk", 3, 6) } },
            { "InkPotsLit",     new[] { Y("OS_SquidInk", 3, 6) } },                             // round 207: its night twin
            { "ShedSuckerRings", new[] { Y("OS_PitSuckerRing", 0, 1) } },                       // round 374: the kraken's shed sucker rings
            { "EggFestoons", new[] { Y("OS_PitEggs", 1, 3) } },                                 // round 508: the kraken's egg strings
            { "EggFestoonsLit", new[] { Y("OS_PitEggs", 1, 3) } },                               // round 513: its night twin
            { "DrownedRoses", new[] { Y("WoodLog", 1, 2) } },                                   // round 510: the drowned garden's quarters
            { "DrownedRosesLit", new[] { Y("WoodLog", 1, 2) } },                                 // round 513: its night twin
            { "SeaCabbages", new[] { Y("OS_PitHarvest_BellKelp", 2, 5) } },
            { "SeaCabbagesLit", new[] { Y("OS_PitHarvest_BellKelp", 2, 5) } }, // round 517: its night twin
            { "WildTussocks", new[] { Y("Hay", 3, 8) } },
            { "WildTussocksLit", new[] { Y("Hay", 3, 8) } }, // round 513: its night twin
            { "ShedSuckerRingsLit", new[] { Y("OS_PitSuckerRing", 0, 1) } },                     // round 375: its night twin
            { "ShuckingBench",  new[] { Y("WoodLog", 3, 5), Y("Steel", 1, 1), Y("OS_SeaPearl", 0, 1) } },   // round 187: the pearl beds
            { "ShuckingBenchLit", new[] { Y("WoodLog", 3, 5), Y("Steel", 1, 1), Y("OS_SeaPearl", 0, 1) } },   // round 205: its night twin
            { "DiveStone",      new[] { Y("BlocksMarble", 3, 6), Y("Cloth", 0, 1), Y("OS_SeaPearl", 0, 1) } },   // round 269: the pearl divers' stones
            { "DiveStoneLit", new[] { Y("BlocksMarble", 3, 6), Y("Cloth", 0, 1), Y("OS_SeaPearl", 0, 1) } },      // round 271: its night twin
            { "PearlOfferings", new[] { Y("OS_SeaPearl", 1, 2) } },                               // round 486: the divers' offering, seed pearls
            { "PearlOfferingsLit", new[] { Y("OS_SeaPearl", 1, 2) } },                             // round 488: its night twin
            { "SeedTrays",      new[] { Y("WoodLog", 4, 7), Y("Cloth", 1, 3) } },
            { "SeedTraysLit",    new[] { Y("WoodLog", 4, 7), Y("Cloth", 1, 3) } },   // round 245: its night twin
            { "SandDollars",    new[] { Y("Silver", 2, 5) } },                                   // round 235: the pearl beds' open sand
            { "PenShells",      new[] { Y("Cloth", 1, 3) } },                                     // round 313: sea silk off the open sand
            { "PenShellsLit", new[] { Y("Cloth", 1, 3) } },                                        // round 319: its night twin
            { "MirrorSlabs",    new[] { Y("Silver", 10, 20), Y("OS_PitGlass", 4, 8) } },     // round 188: the mirror floor
            { "MirrorSlabsLit", new[] { Y("Silver", 10, 20), Y("OS_PitGlass", 4, 8) } },      // round 287: its night twin
            { "MirrorShards",   new[] { Y("Silver", 2, 5), Y("OS_PitGlass", 2, 4) } },             // round 261: the cutters' spoiled cuts
            { "SilverBlister",  new[] { Y("Silver", 2, 6), Y("OS_PitGlass", 1, 2) } },             // round 281: the mirror's lifted silver
            { "Quicksilver",    new[] { Y("Silver", 1, 3) } },                                       // round 382: the mirror's backing sweated through
            { "QuicksilverLit", new[] { Y("Silver", 1, 3) } },                                        // round 383: its night twin
            { "Honesty",        new[] { Y("Hay", 2, 4), Y("Silver", 0, 1) } },                  // round 298: the mirror floor's honesty
            { "HonestyLit", new[] { Y("Hay", 2, 4), Y("Silver", 0, 1) } },                       // round 311: its night twin
            { "KneelingMat",    new[] { Y("Cloth", 4, 8), Y("Steel", 1, 1) } },
            { "KneelingMatLit", new[] { Y("Cloth", 4, 8), Y("Steel", 1, 1) } },   // round 204: its night twin
            { "LensGrinder",    new[] { Y("WoodLog", 4, 6), Y("Steel", 2, 4), Y("OS_PitGlass", 2, 4) } },   // round 189: the prism caves
            { "LensGrinderLit", new[] { Y("WoodLog", 4, 6), Y("Steel", 2, 4), Y("OS_PitGlass", 2, 4) } },   // round 205: its night twin
            { "PackedLenses",   new[] { Y("OS_PitGlass", 10, 16), Y("WoodLog", 2, 3) } },
            { "PackedLensesLit", new[] { Y("OS_PitGlass", 10, 16), Y("WoodLog", 2, 3) } },   // round 249: its night twin
            { "PlasterJackets", new[] { Y("OS_PitFossil", 1, 2), Y("Cloth", 4, 8), Y("BlocksSandstone", 4, 8) } },   // round 190: the fossil bed
            { "PlasterJacketsLit", new[] { Y("OS_PitFossil", 1, 2), Y("Cloth", 4, 8), Y("BlocksSandstone", 4, 8) } },   // round 241: its night twin
            { "ChiselRack",     new[] { Y("Steel", 8, 14), Y("WoodLog", 3, 5) } },
            { "ChiselRackLit", new[] { Y("Steel", 8, 14), Y("WoodLog", 3, 5) } },   // round 204: its night twin
            { "SkullSledge",   new[] { Y("OS_PitFossil", 2, 3), Y("WoodLog", 4, 6), Y("Cloth", 3, 6) } },     // round 581: the fossil bed's stuck sledge
            { "DiggersTent",   new[] { Y("Cloth", 10, 18), Y("WoodLog", 2, 4) } },                             // round 581: the diggers' camp
            { "DiggersHearth", new[] { Y("BlocksSandstone", 6, 10), Y("OS_PitFossil", 0, 1) } },               // round 581
            { "HaulingSledge",  new[] { Y("Steel", 18, 30), Y("WoodLog", 5, 8) } },           // round 191: the fallen stars
            { "HaulingSledgeLit", new[] { Y("Steel", 18, 30), Y("WoodLog", 5, 8) } },   // round 241: its night twin
            { "WishCairn",      new[] { Y("BlocksSlate", 6, 10), Y("Silver", 3, 10), Y("Cloth", 1, 3) } },
            { "WishCairnLit", new[] { Y("BlocksSlate", 6, 10), Y("Silver", 3, 10), Y("Cloth", 1, 3) } },   // round 200: its night twin
            { "Tektites",       new[] { Y("OS_PitGlass", 1, 2) } },                              // round 232: the starfall
            { "StarJelly",      new[] { Y("InsectJelly", 3, 6) } },                              // round 300: the starfall's star jelly
            { "StarJellyLit", new[] { Y("InsectJelly", 3, 6) } },                                 // round 303: its night twin
            { "ProspectHole",   new[] { Y("Steel", 1, 3), Y("Silver", 0, 2), Y("WoodLog", 0, 1) } }, // round 264: the starfall's test holes
            { "MeltGlass",      new[] { Y("OS_PitGlass", 2, 4) } },                                    // round 596: the starfall's melt glass
            { "SawnStarIron",   new[] { Y("Steel", 12, 20), Y("Plasteel", 1, 3), Y("WoodLog", 2, 4) } },  // round 596: an iron stone sawn on a trestle
            { "FindFlags",      new[] { Y("Steel", 1, 2), Y("Cloth", 1, 1) } },                       // round 596: a collector's flag
            { "StarWatchersChair", new[] { Y("WoodLog", 4, 8), Y("Cloth", 2, 4) } },                  // round 596: the star-watcher's deckchair
            { "BathScales",     new[] { Y("Steel", 6, 10), Y("Gold", 0, 1) } },                       // round 597: the bathhouse's weighing chair (brass)
            { "HandedInTray",   new[] { Y("Silver", 3, 8), Y("Gold", 0, 2), Y("Steel", 1, 2) } },     // round 597: the paybox's tray of things handed in
            { "ShowerRose",     new[] { Y("Steel", 5, 9) } },                                          // round 597: a shower rose on its pipe
            { "SoapCrate",      new[] { Y("WoodLog", 2, 4), Y("Chemfuel", 1, 3) } },                   // round 597: a crate of carbolic soap
            { "SunkJellyNet",   new[] { Y("Cloth", 3, 6), Y("InsectJelly", 1, 2) } },                 // round 598: the jelly-catchers' net that sank full
            { "LeatherbackShell", new[] { Y("Leather_Plain", 3, 6) } },                                 // round 598: a leatherback's shell on the bloom's arms
            { "SunfishBones",   new[] { Y("BlocksLimestone", 5, 9) } },                               // round 598: an ocean sunfish's bones, chalk-white
            { "LostBicycles",   new[] { Y("Steel", 8, 14), Y("Chemfuel", 0, 2) } },                    // round 599: the unclaimed bicycles (the tyres)
            { "LostTrolley", new[] { Y("Steel", 5, 9), Y("WoodLog", 3, 6), Y("Leather_Plain", 3, 6), Y("Cloth", 2, 6) } },   // round 599: a porter's trolley of suitcases
            { "OddGloves",      new[] { Y("Leather_Plain", 2, 5), Y("Cloth", 2, 4) } },               // round 599: a basket of odd gloves
            { "LostDummy",      new[] { Y("Cloth", 2, 4), Y("WoodLog", 1, 3), Y("Silver", 1, 3) } },   // round 599: the ventriloquist's dummy
            { "ProspectHoleLit", new[] { Y("Steel", 1, 3), Y("Silver", 0, 2), Y("WoodLog", 0, 1) } }, // round 267: its night twin
            { "SoundingReel",   new[] { Y("WoodLog", 5, 8), Y("Steel", 4, 8), Y("Cloth", 4, 8) } },   // round 192: the unbottom
            { "SoundingReelLit", new[] { Y("WoodLog", 5, 8), Y("Steel", 4, 8), Y("Cloth", 4, 8) } },   // round 205: its night twin
            { "RopeCoils",      new[] { Y("Cloth", 10, 18), Y("Steel", 3, 6), Y("WoodLog", 1, 1) } },
            { "SurveyStake",    new[] { Y("WoodLog", 1, 2), Y("Cloth", 0, 1), Y("Steel", 0, 1) } },   // round 230: the unbottom's surveyors
            { "LiftedSlab",     new[] { Y("BlocksSlate", 6, 12) } },                             // round 260: the unbottom's broken floor
            { "RisenLead",      new[] { Y("Steel", 3, 6), Y("Cloth", 0, 2) } },                    // round 284: the leads that found no bottom
            { "SeaBeans",       new[] { Y("Silver", 1, 3) } },                                       // round 305: drift seeds sold as charms
            { "SeaBeansLit", new[] { Y("Silver", 1, 3) } },                                           // round 307: its night twin
            { "SurveyStakeLit", new[] { Y("WoodLog", 1, 2), Y("Cloth", 0, 1), Y("Steel", 0, 1) } },   // round 230: its night twin
            { "ChainedHook",    new[] { Y("Steel", 25, 40) } },                                // round 193: the leviathan's road
            { "ChainedHookLit",  new[] { Y("Steel", 25, 40) } },   // round 245: its night twin
            { "HuntersBlind",   new[] { Y("Leather_Plain", 6, 12), Y("WoodLog", 3, 5), Y("Steel", 2, 4) } },
            { "CastPellet",     new[] { Y("Steel", 2, 5), Y("Leather_Plain", 1, 2), Y("Silver", 0, 6) } },   // round 242: the leviathan's road
            { "Gastroliths",    new[] { Y("BlocksSlate", 2, 4), Y("Silver", 1, 3) } },              // round 301: the leviathan's gizzard stones
            { "OssifrageStone", new[] { Y("BlocksSlate", 3, 5) } },                                // round 320: the bone-breaker's stone
            { "SeaPigHerd",     new[] { Y("InsectJelly", 1, 2) } },                              // round 362: the abyss's sea pigs
            { "SeaPigHerdLit", new[] { Y("InsectJelly", 1, 2) } },                                // round 363: its night twin
            { "Silverweed",     new[] { Y("RawPotatoes", 1, 3), Y("Hay", 0, 1) } },             // round 321: the mirror floor's silverweed
            { "SilverweedLit", new[] { Y("RawPotatoes", 1, 3), Y("Hay", 0, 1) } },               // round 323: its night twin
            { "Cottongrass",    new[] { Y("Cloth", 1, 2), Y("Hay", 1, 2) } },                    // round 322: the aurora shelf's cottongrass
            { "PillowLava",     new[] { Y("BlocksGranite", 2, 4) } },                            // round 324: the vents' pillow lava
            { "SulphurPool",    new[] { Y("Chemfuel", 2, 3) } },                                  // round 368: the vents' sulphur pools
            { "SulphurPoolLit", new[] { Y("Chemfuel", 2, 3) } },                                   // round 371: its night twin
            { "PillowLavaLit", new[] { Y("BlocksGranite", 2, 4) } },                              // round 327: its night twin
            { "SquidEggMops",   new[] { Y("OS_PitEggs", 1, 2) } },                               // round 325: the twilight shelves' squid spawn
            { "SquidEggMopsLit", new[] { Y("OS_PitEggs", 1, 2) } },                               // round 327: its night twin
            { "TearSalt",       new[] { Y("OS_SeaSalt", 2, 4) } },                               // round 326: the open eye's tear salt
            { "EyeFloaters",    new[] { Y("InsectJelly", 0, 1) } },                              // round 352: the open eye's floaters
            { "TearBeads",      new[] { Y("OS_SeaSalt", 1, 2) } },                               // round 352: the open eye's tear beads
            { "LidStyes",       new[] { Y("Chemfuel", 2, 5) } },                                 // round 387: the open eye's styes
            { "FrostFlorets",   new[] { Y("OS_SeaSalt", 1, 2) } },                               // round 328: the brinicle field's frost flowers
            { "FrozenBubbles",  new[] { Y("OS_IceBlock", 1, 3) } },                              // round 360: the brinicle field's frozen bubbles
            { "FrozenBubblesLit", new[] { Y("OS_IceBlock", 1, 3) } },                             // round 363: its night twin
            { "AnchorIce",      new[] { Y("OS_IceBlock", 1, 2) } },                              // round 384: the brinicle shingle's anchor ice
            { "AnchorIceLit", new[] { Y("OS_IceBlock", 1, 2) } },                                 // round 387: its night twin
            { "Xenophyophores", new[] { Y("Uranium", 1, 1) } },                                  // round 385: the unbottom's sunk slabs
            { "XenophyophoresLit", new[] { Y("Uranium", 1, 1) } },                                // round 387: its night twin
            { "GardenEels",     new[] { Y("Fish_Pit_NightMoray", 1, 1) } },                           // round 386: the reef lagoon's open sand
            { "GardenEelsLit", new[] { Y("Fish_Pit_NightMoray", 1, 1) } },                             // round 387: its night twin
            { "TrailCanes",     new[] { Y("WoodLog", 1, 1), Y("Cloth", 0, 1) } },                 // round 350: the brinicle flat's route canes
            { "SaltCairn",      new[] { Y("OS_SeaSalt", 10, 20), Y("WoodLog", 0, 1) } },          // round 350: the brinicle flat's salt cairns
            { "SaltCairnLit", new[] { Y("OS_SeaSalt", 10, 20), Y("WoodLog", 0, 1) } },             // round 351: its night twin
            { "FrostFloretsLit", new[] { Y("OS_SeaSalt", 1, 2) } },                               // round 331: its night twin
            { "ConchShells",    new[] { Y("Silver", 1, 2) } },                                   // round 329: the bloom's conch shells
            { "ConchShellsLit", new[] { Y("Silver", 1, 2) } },                                    // round 331: its night twin
            { "PolypBed",       new[] { Y("InsectJelly", 0, 1) } },                              // round 372: the bloom's polyp beds
            { "ButterflyOoze",  new[] { Y("OS_PitGlass", 0, 1) } },                                // round 529: the bloom's arms
            { "JellyFall",      new[] { Y("InsectJelly", 1, 2) } },                                // round 529: the pink silt
            { "PolypBedLit", new[] { Y("InsectJelly", 0, 1) } },                                  // round 375: its night twin
            { "Dendrites",      new[] { Y("BlocksSlate", 2, 3) } },                              // round 330: the unbottom's dendrite flakes
            { "Travertine",     new[] { Y("BlocksLimestone", 2, 3) } },                          // round 332: the sulphur springs' travertine
            { "BadAirBoard",    new[] { Y("WoodLog", 1, 3) } },                                  // round 353: the sulphur flats' bad air boards
            { "BadAirBoardLit", new[] { Y("WoodLog", 1, 3) } },                                   // round 355: its night twin
            { "GasDead",        new[] { Y("Cloth", 0, 1) } },                                      // round 353: what died in the hollows
            { "TravertineLit", new[] { Y("BlocksLimestone", 2, 3) } },                            // round 335: its night twin
            { "WarningStake",   new[] { Y("WoodLog", 1, 2), Y("Cloth", 0, 1) } },                // round 333: the tar skimmers' warning stakes
            { "WarningStakeLit", new[] { Y("WoodLog", 1, 2), Y("Cloth", 0, 1) } },                // round 335: its night twin
            { "TarTracks",      new[] { Y("Chemfuel", 0, 1) } },                                 // round 369: tarry tracks across the flats
            { "TarTracksLit", new[] { Y("Chemfuel", 0, 1) } },                                    // round 371: its night twin
            { "Knitbone",       new[] { Y("MedicineHerbal", 1, 2), Y("Hay", 0, 1) } },           // round 334: knitbone in the bone sand
            { "SoundingPlate",  new[] { Y("Steel", 2, 4) } },                                    // round 356: the listeners' plates in the bone sand
            { "FallenPipes",    new[] { Y("Steel", 3, 6) } },                                    // round 515: the organ's fallen pipes, tin
            { "DiverHelmets",   new[] { Y("Steel", 3, 5) } },                                    // round 516: the bell field's helmets, brass
            { "DiverHelmetsLit", new[] { Y("Steel", 3, 5) } },                                    // round 520: its night twin
            { "LifelineCoils",  new[] { Y("Cloth", 2, 4) } },                                    // round 516: hemp lifelines
            { "FallenChain",    new[] { Y("Steel", 4, 8) } },                                    // round 516: a length of a bell's chain
            { "FallenChainLit", new[] { Y("Steel", 4, 8) } },                                     // round 520: its night twin
            { "BentPins",       new[] { Y("Steel", 1, 2) } },                                    // round 518: the wishing floor's pins
            { "LostRings",      new[] { Y("Gold", 1, 2), Y("Silver", 2, 6) } },                  // round 518: a ring among the coins
            { "VerdigrisBloom", new[] { Y("Silver", 4, 10) } },                                  // round 518: coins grown together; chip them out
            { "VentMussels",    new[] { Y("OS_SeaPearl", 0, 1), Y("Leather_Plain", 0, 1) } },    // round 519: the vents' mussels, by the rift
            { "RustMats",       new[] { Y("Steel", 1, 3) } },                                    // round 519: iron bacteria's rust, scraped up
            { "MiredFeathers",  new[] { Y("Chemfuel", 1, 2) } },                                 // round 522: the tar pits' mired wing
            { "MiredInsects",   new[] { Y("Chemfuel", 1, 2), Y("Silver", 2, 8) } },              // round 522: a beetle in pitch, for a collector
            { "SpentTorches",   new[] { Y("WoodLog", 2, 4), Y("Chemfuel", 0, 2) } },             // round 522: the skimmers' spent torches
            { "PortraitProps",  new[] { Y("WoodLog", 1, 3), Y("Cloth", 1, 3) } },               // round 523: the studio's props, left on the set
            { "GlassNegatives", new[] { Y("OS_PitGlass", 1, 3) } },                              // round 523: the studio's broken negatives
            { "CabinetCards",   new[] { Y("Cloth", 0, 1), Y("Gold", 0, 1) } },                   // round 523: portraits never collected, the gold off the names
            { "VigilCandles",   new[] { Y("Chemfuel", 0, 1) } },                                  // round 524: the vigil's candle stubs, the wax
            { "FacedownMirrors", new[] { Y("Silver", 1, 2), Y("OS_PitGlass", 0, 1) } },        // round 524: hand mirrors laid face down, their silver backs
            { "EmptyFrames",    new[] { Y("WoodLog", 1, 2), Y("Gold", 0, 1) } },                   // round 535: gilt frames laid on the mirror, framing nothing
            { "TarnishedPlates", new[] { Y("Silver", 1, 3) } },                                 // round 535: the first mirror-makers' silvered plates, tarnished
            { "StonePews",      new[] { Y("BlocksGranite", 3, 6) } },                           // round 536: the sponge cathedral's pews
            { "ShellRose",      new[] { Y("Silver", 2, 6), Y("Gold", 0, 1) } },                  // round 536: the coins in the crossing's shell rosettes
            { "GlassRopeSponges", new[] { Y("OS_Spicules", 2, 4) } },                           // round 536: glass rope sponges in the dark outside
            { "BrisingidStars", new[] { Y("OS_PitEggs", 0, 1) } },                              // round 537: the twilight shelf's abyss lip
            { "AnchorChains",   new[] { Y("Steel", 4, 8) } },                                   // round 537: lost anchors' chains on the abyss floor
            { "DropLines",      new[] { Y("Cloth", 1, 3), Y("Steel", 0, 1) } },                  // round 537: lost longlines on the shelves
            { "FishRain",       new[] { Y("OS_FishScraps", 1, 3) } },                             // round 538: fish fallen out of the drowned sky
            { "SkyLanterns",    new[] { Y("Cloth", 1, 2), Y("WoodLog", 0, 1) } },                // round 538: sky lanterns come down in the lee of the clouds
            { "Meteorites",     new[] { Y("Steel", 2, 5), Y("Plasteel", 0, 1) } },               // round 538: fusion-crusted stones out in the open
            { "ListenersCandles", new[] { Y("Silver", 1, 3) } },                               // round 539: candle rings by the bone choir, coins pressed in
            { "Jawbones",       new[] { Y("BlocksLimestone", 1, 3), Y("Silver", 0, 2) } },       // round 539: jawbones at the feet of the outcrops
            { "WhaleSkulls",    new[] { Y("BlocksMarble", 2, 4) } },                             // round 539: skulls of the great dead, far out on the bone sand
            { "FallenSlates",   new[] { Y("BlocksSlate", 1, 3) } },                              // round 540: slates off the weather station's roof
            { "StormWrack",     new[] { Y("Hay", 1, 3), Y("WoodLog", 0, 1) } },                  // round 540: storm wrack thrown up over the cliff
            { "SeaThrift",      new[] { Y("MedicineHerbal", 0, 1) } },                           // round 540: cushions of sea thrift on the headland turf
            { "LidBarnacles",   new[] { Y("@snack", 1, 3) } },                                   // round 541: barnacles grown on the open eye's lids
            { "TearFilm",       new[] { Y("Chemfuel", 1, 2) } },                                 // round 541: the tear film's oil, in sheens on the white
            { "IrisSpecks",     new[] { Y("Silver", 0, 2) } },                                   // round 541: chalk-pale specks in the iris
            { "ShellMiddens",   new[] { Y("OS_SeaSalt", 1, 2), Y("@snack", 0, 1) } },             // round 542: the kraken's middens at its holes
            { "DraggedSpars",   new[] { Y("WoodLog", 1, 3), Y("Steel", 0, 1) } },                // round 542: spars and oars of the boats it pulled down
            { "PulledBuoys",    new[] { Y("Steel", 2, 4) } },                                    // round 542: buoys dragged down by their chains
            { "FrondRunner",    new[] { Y("Hay", 1, 3) } },                                      // round 543: fallen kelp fronds laid down the cathedral's nave
            { "UrchinRosette",  new[] { Y("@snack", 1, 2) } },                                   // round 543: urchins ringed at the crossing like a rose window
            { "AbaloneNacre",   new[] { Y("Silver", 1, 3), Y("@snack", 0, 1) } },                // round 543: abalone open in the apse's light, all nacre
            { "HoldfastRolls",  new[] { Y("WoodLog", 1, 2) } },                                  // round 543: torn holdfasts rolled along the transept
            { "SurveyProbes",   new[] { Y("Steel", 3, 6), Y("ComponentIndustrial", 0, 1) } },    // round 519: an old survey's probe and its box
            { "NetFloats",      new[] { Y("OS_PitGlass", 2, 4), Y("Cloth", 1, 2) } },            // round 521: glass floats in their nets, the underside
            { "HangingLines",   new[] { Y("Cloth", 1, 2), Y("Steel", 0, 1) } },                  // round 521: somebody's fishing line, let down
            { "SoundingPlateLit", new[] { Y("Steel", 2, 4) } },                                   // round 359: its night twin
            { "HopperSalt",     new[] { Y("OS_SeaSalt", 2, 3) } },                               // round 336: hopper salt on the brine lake
            { "SaltPolygon",    new[] { Y("OS_SeaSalt", 2, 4) } },                               // round 365: salt polygons back from the brine lake
            { "SaltPolygonLit", new[] { Y("OS_SeaSalt", 2, 4) } },                                // round 367: its night twin
            { "HopperSaltLit", new[] { Y("OS_SeaSalt", 2, 3) } },                                 // round 339: its night twin
            { "Moonwort",       new[] { Y("MedicineHerbal", 1, 1), Y("Hay", 0, 1) } },           // round 337: moonwort on the crater rims
            { "BeadHalo",       new[] { Y("Jade", 1, 2) } },                                     // round 364: the hollow moon's glass bead halos
            { "BeadHaloLit", new[] { Y("Jade", 1, 2) } },                                         // round 367: its night twin
            { "MoonwortLit", new[] { Y("MedicineHerbal", 1, 1), Y("Hay", 0, 1) } },               // round 339: its night twin
            { "Thunderbolts",   new[] { Y("BlocksSandstone", 2, 3) } },                          // round 338: the fossil bed's scree
            { "DigGrid",        new[] { Y("Steel", 1, 2), Y("Cloth", 0, 1) } },                     // round 527: the diggers' grid
            { "TraceFossils",   new[] { Y("BlocksSandstone", 1, 3) } },                          // round 527: tracks and burrows in the stone
            { "BittenOars",     new[] { Y("WoodLog", 1, 3) } },                                  // round 340: the black maw's lanes
            { "CleaningStation", new[] { Y("Fish_Pit_BarberShrimp", 1, 2) } },                     // round 582: the black maw's cleaners
            { "BittenOarsLit", new[] { Y("WoodLog", 1, 3) } },                                    // round 343: its night twin
            { "SaltStalagmites", new[] { Y("OS_SeaSalt", 1, 2) } },                              // round 341: the salt cathedral's workings
            { "SaltStalagmitesLit", new[] { Y("OS_SeaSalt", 1, 2) } },                            // round 343: its night twin
            { "AmberPineStump", new[] { Y("WoodLog", 1, 3), Y("Jade", 0, 1) } },             // round 342: the amber trench's old forest
            { "WheelDrops",     new[] { Y("Cloth", 1, 3) } },                                   // round 487: a scarf, a hat
            { "MeteoriteFragments", new[] { Y("Steel", 1, 3) } },                                 // round 491: iron out of the fallen stones
            { "MeteoriteFragmentsLit", new[] { Y("Steel", 1, 3) } },                               // round 495: its night twin
            { "BlackCoralWhips", new[] { Y("Silver", 2, 5) } },                                   // round 493: a length of black coral, sold as jet
            { "BlackCoralWhipsLit", new[] { Y("Silver", 2, 5) } },                                 // round 495: its night twin
            { "WhitewashSplashes", new[] { Y("Cloth", 0, 1) } },                                  // round 490: a whitewash brush, its bristles
            { "WatchersHides", new[] { Y("Leather_Plain", 1, 2) } },                              // round 489: the watchers' hides round the hole
            { "WatchersHidesLit", new[] { Y("Leather_Plain", 1, 2) } },                            // round 505: its night twin
            { "ResinSeeps",     new[] { Y("Jade", 0, 1) } },                                   // round 484: a bead hard enough to keep
            { "ResinSeepsLit", new[] { Y("Jade", 0, 1) } },                                     // round 485: its night twin
            { "AmberWindow", new[] { Y("Jade", 1, 2) } },                                      // round 544: the amber window, and what is in it
            { "AmberWindowWaking", new[] { Y("Jade", 1, 2) } },                                // round 544: its night twin (and what is in it gets out, PitAmberWaking)
            { "GreatInclusion", new[] { Y("Jade", 4, 7) } },                                   // round 544: the great inclusion (and what is in it, PitAmberWaking)
            { "AmberPineStumpLit", new[] { Y("WoodLog", 1, 3), Y("Jade", 0, 1) } },           // round 343: its night twin
            { "ShearedTeeth",   new[] { Y("Steel", 2, 4) } },                                    // round 344: the clockworks' fallen teeth
            { "FallenJewel",    new[] { Y("Gold", 1, 2), Y("Jade", 0, 1) } },                   // round 344: a jewel bearing (Jade for the stone)
            { "BrassFilings",   new[] { Y("Steel", 1, 2) } },                                    // round 456: swept up, the brass and a screw
            { "Hairsprings",    new[] { Y("Steel", 0, 1), Y("ComponentIndustrial", 0, 1) } },  // round 456: a balance, now and then
            { "WindingKey",     new[] { Y("Steel", 15, 25), Y("WoodLog", 1, 2) } },             // round 344: the clock's winding crank
            { "WindingKeyLit", new[] { Y("Steel", 15, 25), Y("WoodLog", 1, 2) } },               // round 347: its night twin
            { "LobsterPots",    new[] { Y("WoodLog", 1, 2), Y("Cloth", 0, 1) } },               // round 345: the lighthouse keepers' creels
            { "IslandThrift",   new[] { Y("EggChickenUnfertilized", 0, 2) } },                   // round 390: the lighthouse island's turf
            { "Oarweed",        new[] { Y("OS_PitHarvest_BellKelp", 2, 5) } },                                // round 390: the oarweed off its shore
            { "OarweedLit", new[] { Y("OS_PitHarvest_BellKelp", 2, 5) } },                                     // round 391: its night twin
            { "SpentMillstones", new[] { Y("BlocksGranite", 4, 8) } },                                 // round 392: the mill yard's spent stones
            { "MillMeadow",     new[] { Y("Hay", 1, 3) } },                                                // round 392: the corn weeds round the yard
            { "MillMeadowLit", new[] { Y("Hay", 1, 3) } },                                                  // round 395: its night twin
            { "LobsterPotsLit", new[] { Y("WoodLog", 1, 2), Y("Cloth", 0, 1) } },                // round 347: its night twin
            { "DriveInScreen",  new[] { Y("WoodLog", 12, 20) } },                                 // round 346: the drive-in's screen
            { "DriveInCar",     new[] { Y("Steel", 6, 12), Y("ComponentIndustrial", 0, 1), Y("Cloth", 0, 2) } },   // round 346: a car parked at the drive-in
            { "DriveInCarLit", new[] { Y("Steel", 6, 12), Y("ComponentIndustrial", 0, 1), Y("Cloth", 0, 2) } },     // round 347: its night twin
            { "SpeakerPost",    new[] { Y("Steel", 2, 4) } },                                    // round 346: the drive-in's speaker posts
            { "SpeakerPostLit", new[] { Y("Steel", 2, 4) } },                                     // round 351: its night twin
            { "FilmReels",      new[] { Y("Steel", 0, 1), Y("Chemfuel", 1, 3) } },                         // round 393: the cinema's loose film
            { "FilmReelsLit", new[] { Y("Steel", 0, 1), Y("Chemfuel", 1, 3) } },                            // round 399: its night twin
            { "MarqueeLetters", new[] { Y("Steel", 2, 4) } },                                                // round 393: its fallen marquee letters
            { "MarqueeLettersLit", new[] { Y("Steel", 2, 4) } },                                              // round 395: its night twin
            { "ThunderboltsLit", new[] { Y("BlocksSandstone", 2, 3) } },                          // round 339: its night twin
            { "KnitboneLit", new[] { Y("MedicineHerbal", 1, 2), Y("Hay", 0, 1) } },               // round 335: its night twin
            { "DendritesLit", new[] { Y("BlocksSlate", 2, 3) } },                                 // round 331: its night twin
            { "TearSaltLit", new[] { Y("OS_SeaSalt", 2, 4) } },                                   // round 327: its night twin
            { "CottongrassLit", new[] { Y("Cloth", 1, 2), Y("Hay", 1, 2) } },                     // round 323: its night twin
            { "WatchersChart",  new[] { Y("BlocksSlate", 0, 1) } },                              // round 373: the watchers' charts in the silt
            { "WatchersChartLit", new[] { Y("BlocksSlate", 0, 1) } },                             // round 375: its night twin
            { "BelugaRubbings", new[] { Y("Leather_Plain", 0, 1) } },                              // round 402: the belugas' moulted skin
            { "SpiralTrails",   new[] { Y("OS_SeaSalt", 0, 1) } },                               // round 376: the acorn worms' trails
            { "SpiralTrailsLit", new[] { Y("OS_SeaSalt", 0, 1) } },                               // round 379: its night twin
            { "ShatterCones",   new[] { Y("BlocksGranite", 0, 1) } },                            // round 377: the fallen stars' shatter cones
            { "ShatterConesLit", new[] { Y("BlocksGranite", 0, 1) } },                            // round 379: its night twin
            { "LavaRopes",      new[] { Y("OS_PitGlass", 0, 1) } },                              // round 378: the lava gardens' ropy skin
            { "SulphurDruses",  new[] { Y("Chemfuel", 0, 1) } },                                 // round 380: the sulphur flats' crystals
            { "SulphurDrusesLit", new[] { Y("Chemfuel", 0, 1) } },                                // round 383: its night twin
            { "SandCollars",    new[] { Y("BlocksLimestone", 0, 1) } },                          // round 381: the moon snails' sand collars
            { "SandCollarsLit", new[] { Y("BlocksLimestone", 0, 1) } },                           // round 383: its night twin
            { "LavaRopesLit", new[] { Y("OS_PitGlass", 0, 1) } },                                 // round 379: its night twin
            { "HuntersBlindLit", new[] { Y("Leather_Plain", 6, 12), Y("WoodLog", 3, 5), Y("Steel", 2, 4) } },   // round 200: its night twin
            { "PlantedPennant", new[] { Y("Steel", 3, 5), Y("Cloth", 2, 4) } },                // round 194: the hollow moon
            { "PlantedPennantLit", new[] { Y("Steel", 3, 5), Y("Cloth", 2, 4) } },   // round 204: its night twin
            { "SampleCase",     new[] { Y("OS_PitGlass", 3, 6), Y("Gold", 0, 1), Y("WoodLog", 2, 3), Y("Cloth", 1, 2) } },
            { "SampleCaseLit", new[] { Y("OS_PitGlass", 3, 6), Y("Gold", 0, 1), Y("WoodLog", 2, 3), Y("Cloth", 1, 2) } },   // round 236: its night twin
            { "RolledBoulder",  new[] { Y("BlocksMarble", 4, 8), Y("OS_PitGlass", 0, 1) } },          // round 239: the hollow moon's boulders
            { "ShadowFrost",    new[] { Y("OS_IceBlock", 1, 3) } },                              // round 266: the hollow moon's frost
            { "HareMortar",     new[] { Y("BlocksMarble", 4, 8), Y("MedicineHerbal", 1, 2) } },         // round 266: the moon hare's mortar
            { "HareMortarLit", new[] { Y("BlocksMarble", 4, 8), Y("MedicineHerbal", 1, 2) } },           // round 267: its night twin
            { "MoonThorn",      new[] { Y("WoodLog", 2, 4), Y("OS_PitMoonSloes", 2, 5) } },               // round 296: the hollow moon's thorn thickets
            { "MoonThornLit", new[] { Y("WoodLog", 2, 4), Y("OS_PitMoonSloes", 2, 5) } },                  // round 299: its night twin
            { "SwallowedSkiff", new[] { Y("WoodLog", 12, 20), Y("Steel", 1, 3) } },           // round 195: the black maw
            { "SwallowedSkiffLit", new[] { Y("WoodLog", 12, 20), Y("Steel", 1, 3) } },   // round 245: its night twin
            { "ToothTackle",    new[] { Y("WoodLog", 6, 10), Y("Steel", 8, 14), Y("Cloth", 2, 4) } },
            { "ToothTackleLit", new[] { Y("WoodLog", 6, 10), Y("Steel", 8, 14), Y("Cloth", 2, 4) } },   // round 204: its night twin
            { "RainbowPot",     new[] { Y("Gold", 3, 6), Y("Silver", 10, 25), Y("Steel", 4, 6) } },   // round 196: the drowned sky
            { "BalloonBasket",  new[] { Y("Cloth", 12, 22), Y("WoodLog", 3, 5), Y("Steel", 1, 2) } },
            { "BalloonBasketLit", new[] { Y("Cloth", 12, 22), Y("WoodLog", 3, 5), Y("Steel", 1, 2) } },   // round 221: its night twin
            { "CloudNest",      new[] { Y("WoodLog", 2, 4), Y("Silver", 6, 18), Y("Gold", 0, 2) } },  // round 221: the bird's hoard
            { "WindLost",       new[] { Y("Cloth", 1, 3), Y("Steel", 0, 1) } },                  // round 225: what the wind took
            { "Fulgurite",      new[] { Y("OS_PitGlass", 2, 5), Y("Silver", 0, 2) } },           // round 254: where the lightning struck
            { "HailDrift",      new[] { Y("OS_IceBlock", 1, 2) } },                               // round 277: hail out of the drowned clouds
            { "CloudberryPatch", new[] { Y("RawBerries", 4, 8) } },                               // round 286: berries on the clouds
            { "CloudberryPatchLit", new[] { Y("RawBerries", 4, 8) } },                             // round 299: its night twin
            { "MannaLichen",    new[] { Y("RawFungus", 1, 3), Y("Hay", 1, 2) } },                    // round 309: what the wind lets fall
            { "ThistledownDrift", new[] { Y("Cloth", 1, 3) } },                                // round 358: the drowned sky's thistledown
            { "ThistledownDriftLit", new[] { Y("Cloth", 1, 3) } },                              // round 359: its night twin
            { "MannaLichenLit", new[] { Y("RawFungus", 1, 3), Y("Hay", 1, 2) } },                     // round 315: its night twin
            { "ListeningTrumpet", new[] { Y("Steel", 6, 10), Y("Gold", 0, 1), Y("WoodLog", 3, 5) } },   // round 197: the beating heart
            { "ListeningTrumpetLit", new[] { Y("Steel", 6, 10), Y("Gold", 0, 1), Y("WoodLog", 3, 5) } },   // round 200: its night twin
            { "DoctorsBag",     new[] { Y("MedicineHerbal", 3, 6), Y("MedicineIndustrial", 0, 2), Y("Leather_Plain", 2, 4) } },
            { "LeechCluster",   new[] { Y("MedicineHerbal", 1, 2) } },                           // round 231: the beating heart's veins
            { "TinHearts",      new[] { Y("Silver", 3, 8), Y("Steel", 0, 1), Y("Cloth", 0, 1) } },   // round 262: the pilgrims' hearts
            { "SleepingRoll",   new[] { Y("Cloth", 3, 6), Y("WoodLog", 0, 1) } },                 // round 278: where the pilgrims slept
            { "SleepingRollLit", new[] { Y("Cloth", 3, 6), Y("WoodLog", 0, 1) } },                 // round 279: its night twin
            { "Heartsease",     new[] { Y("MedicineHerbal", 1, 2), Y("Hay", 0, 2) } },              // round 310: the wild pansy by the veins
            { "CandleHeart",    new[] { Y("Hay", 0, 1) } },                                      // round 354: the pilgrims' candle hearts
            { "CandleHeartLit", new[] { Y("Hay", 0, 1) } },                                       // round 355: its night twin
            { "Clots",          new[] { Y("InsectJelly", 0, 1) } },                               // round 401: the heart's clots
            { "HeartseaseLit", new[] { Y("MedicineHerbal", 1, 2), Y("Hay", 0, 2) } },                // round 311: its night twin
            { "TinHeartsLit", new[] { Y("Silver", 3, 8), Y("Steel", 0, 1), Y("Cloth", 0, 1) } }, // round 263: its night twin
            { "LeechJar",       new[] { Y("MedicineHerbal", 3, 5), Y("OS_PitGlass", 1, 2) } },   // round 231
            { "LeechJarLit",     new[] { Y("MedicineHerbal", 3, 5), Y("OS_PitGlass", 1, 2) } },   // round 237: its night twin
            { "HungAnchor",     new[] { Y("Steel", 25, 40) } },                                // round 198: the upside-down sea
            { "HungAnchorLit", new[] { Y("Steel", 25, 40) } },                                  // round 287: its night twin
            { "TrailingNet",    new[] { Y("Cloth", 8, 14), Y("WoodLog", 2, 3) } },
            { "TrailingNetLit",  new[] { Y("Cloth", 8, 14), Y("WoodLog", 2, 3) } },   // round 237: its night twin
            { "SaltCart",       new[] { Y("OS_SeaSalt", 20, 35), Y("WoodLog", 6, 10), Y("Steel", 2, 4) } },   // round 199: the salt cathedral
            { "SaltCartLit", new[] { Y("OS_SeaSalt", 20, 35), Y("WoodLog", 6, 10), Y("Steel", 2, 4) } },   // round 236: its night twin
            { "SaltLamp",       new[] { Y("OS_SeaSalt", 5, 10) } },
            { "BoardedDoor",    new[] { Y("WoodLog", 3, 6), Y("Steel", 0, 1) } },              // round 155: the planks, the nails, the knocker
            { "BoardedDoorLit", new[] { Y("WoodLog", 3, 6), Y("Steel", 0, 1) } },              // round 159: its night twin
            { "DustSheets",     new[] { Y("Cloth", 3, 7), Y("WoodLog", 2, 4) } },              // round 155: the sheets and what is under them
            { "HeadstoneCandle", new[] { Y("BlocksSlate", 2, 5) } },                       // round 154: its night twin
            // the fire station
            { "AirHose",       new[] { Y("Steel", 1, 2), Y("Leather_Plain", 0, 1) } },
            { "HoseRack",      new[] { Y("Cloth", 2, 4), Y("Steel", 1, 2) } },
            { "HoseReel",      new[] { Y("Cloth", 2, 4), Y("Steel", 2, 4) } },
            { "HoseRun",       new[] { Y("Cloth", 1, 3) } },
            { "GearRack",      new[] { Y("Leather_Plain", 2, 5), Y("Steel", 1, 3) } },
            { "FireBuckets",   new[] { Y("Steel", 2, 4) } },
            { "FirePole",      new[] { Y("Steel", 4, 8), Y("Gold", 0, 1) } },
            { "Hydrant",       new[] { Y("Steel", 4, 8) } },
            { "DrillTower",    new[] { Y("WoodLog", 15, 30), Y("Steel", 4, 8) } },
            // kitchens, dairies, yards
            { "Sink",          new[] { Y("Steel", 2, 5) } },
            { "ParlourGrate",  new[] { Y("Steel", 3, 6) } },
            { "ParlourGrateLit", new[] { Y("Steel", 3, 6) } },                                  // round 117: its night twin
            { "NurseryFire",   new[] { Y("Steel", 3, 6), Y("WoodLog", 1, 3) } },
            { "NurseryFireLit",  new[] { Y("Steel", 3, 6), Y("WoodLog", 1, 3) } },
            { "Forge",         new[] { Y("Steel", 8, 15), Y("BlocksGranite", 4, 8) } },
            { "ForgeLit",      new[] { Y("Steel", 8, 15), Y("BlocksGranite", 4, 8) } },
            { "QuenchTrough",  new[] { Y("Steel", 4, 8) } },
            { "WaterTrough",   new[] { Y("Steel", 3, 6) } },
            { "TinBath",       new[] { Y("Steel", 3, 6) } },
            { "PailRack",      new[] { Y("Steel", 2, 4) } },
            { "CoolingTray",   new[] { Y("Steel", 1, 3), Y("OS_PitDrownedLoaf", 0, 2) } },
            { "KneadingTrough",  new[] { Y("WoodLog", 4, 8) } },
            { "KneadingTroughRisen",  new[] { Y("WoodLog", 4, 8), Y("OS_PitDrownedLoaf", 1, 2) } },
            { "BakeryScales",  new[] { Y("Steel", 2, 4) } },
            { "ParcelScales",  new[] { Y("Steel", 2, 4) } },
            { "ShedScale",     new[] { Y("Steel", 2, 4) } },
            { "NestBoxes",     new[] { Y("WoodLog", 2, 4), Y("OS_PitEggs", 0, 2) } },
            { "CowStall",      new[] { Y("WoodLog", 3, 6) } },
            { "CowStallCow",   new[] { Y("WoodLog", 3, 6), Y("Milk", 4, 8) } },
            { "HayBales",      new[] { Y("Hay", 20, 40) } },
            { "HayCart",       new[] { Y("WoodLog", 6, 12), Y("Hay", 10, 25) } },
            { "Privy",         new[] { Y("WoodLog", 4, 8) } },
            { "FieldGate",     new[] { Y("WoodLog", 3, 6), Y("Steel", 0, 1) } },
            { "AllotmentShed",  new[] { Y("WoodLog", 8, 16), Y("Steel", 0, 2) } },
            { "AllotmentShedLit",  new[] { Y("WoodLog", 8, 16), Y("Steel", 0, 2) } },
            { "GreenwareRack",  new[] { Y("WoodLog", 2, 4) } },
            { "UnfiredPots",   new[] { Y("WoodLog", 1, 2) } },
            { "WedgingBench",  new[] { Y("WoodLog", 3, 6) } },
            { "SlipTank",      new[] { Y("Steel", 2, 4) } },
            { "GlassPane",     new[] { Y("Steel", 0, 1) } },
            { "BeanCanes",     new[] { Y("WoodLog", 1, 2) } },
            // the rest
            { "BallRack",      new[] { Y("Steel", 2, 4) } },
            { "BallReturn",    new[] { Y("Steel", 3, 6), Y("ComponentIndustrial", 0, 1) } },
            { "PinDeck",       new[] { Y("WoodLog", 4, 8) } },
            { "LaneStrays",    new[] { Y("WoodLog", 1, 3), Y("Steel", 0, 2) } },                // round 388: the drowned lanes' strays
            { "LaneStraysLit", new[] { Y("WoodLog", 1, 3), Y("Steel", 0, 2) } },                 // round 391: its night twin
            { "FallenScoreboards", new[] { Y("Steel", 2, 4), Y("ComponentIndustrial", 0, 1) } }, // round 507: the lanes' scoreboards, come down
            { "FallenScoreboardsLit", new[] { Y("Steel", 2, 4), Y("ComponentIndustrial", 0, 1) } }, // round 509: its night twin
            { "RinkRail",      new[] { Y("WoodLog", 2, 4), Y("Steel", 1, 2) } },
            { "RinkLeavings",  new[] { Y("Steel", 0, 1), Y("Cloth", 1, 2) } },                    // round 389: the roller rink's leavings
            { "RinkLeavingsLit", new[] { Y("Steel", 0, 1), Y("Cloth", 1, 2) } },                   // round 391: its night twin
            { "LayingSledge",  new[] { Y("WoodLog", 3, 6), Y("Steel", 1, 3) } },
            { "RopePost",      new[] { Y("Steel", 1, 2), Y("Cloth", 0, 1) } },
            { "RopeStake",     new[] { Y("WoodLog", 1, 2) } },
            { "RopeStakeLit",  new[] { Y("WoodLog", 1, 2) } },                               // round 215: its night twin
            { "WaxBench",      new[] { Y("WoodLog", 3, 6) } },
            { "WaxPot",        new[] { Y("Steel", 2, 4) } },
            { "WaxThrone",     new[] { Y("WoodLog", 6, 10), Y("Gold", 0, 2) } },
            { "JobBoard",      new[] { Y("WoodLog", 2, 4) } },
            { "JobSlates",     new[] { Y("WoodLog", 1, 3) } },
            { "NoticeBoard",   new[] { Y("WoodLog", 2, 4) } },
            { "NameBoard",     new[] { Y("WoodLog", 2, 4) } },
            { "NewsStand",     new[] { Y("WoodLog", 3, 6), Y("Silver", 0, 2) } },
            { "BusShelter",    new[] { Y("Steel", 6, 12) } },
            { "BusShelterLit", new[] { Y("Steel", 6, 12) } },                                   // round 127: its night twin
            { "Flagstaff",     new[] { Y("WoodLog", 4, 8), Y("Cloth", 1, 2) } },
            { "ChainDown",     new[] { Y("Steel", 4, 10) } },
            { "CarboyGreen",   new[] { Y("Chemfuel", 2, 5) } },
            { "CarboyBlue",    new[] { Y("Chemfuel", 2, 5) } },                                    // round 151: the coloured water burns
            { "CarboyRed",     new[] { Y("Chemfuel", 2, 5) } },
            { "InkSlab",       new[] { Y("Steel", 1, 2) } },                                       // round 151: the brayer
            { "PaperBales",    new[] { Y("Steel", 1, 2) } },                                       // round 151: the straps
            { "RhubarbPots",   new[] { Y("RawBerries", 2, 5) } },                                  // round 151: the forced stalks
            { "RhubarbPotsLit", new[] { Y("RawBerries", 2, 5) } },                                  // round 291: its night twin
            { "TomatoVines",   new[] { Y("RawBerries", 2, 6) } },                                  // round 151: the red ones
            { "FallenBooks",   new[] { Y("WoodLog", 3, 6) } },
            { "CharredBeam",   new[] { Y("WoodLog", 2, 5) } },
            { "CharredBeamGlow",  new[] { Y("WoodLog", 2, 5) } },
            { "DippedOar",     new[] { Y("WoodLog", 2, 3) } },
            { "DippedOarLit", new[] { Y("WoodLog", 2, 3) } },   // round 208: its night twin
            { "SurfaceDrift",   new[] { Y("WoodLog", 1, 2), Y("Cloth", 0, 1), Y("OS_PitGlass", 0, 1) } },             // round 227: the upside-down sea
            { "WeedRaft",       new[] { Y("OS_PitHarvest_BellKelp", 1, 2), Y("Hay", 3, 6) } },  // round 258: the windrows of weed
            { "GooseBarnacles", new[] { Y("@snack", 2, 4), Y("Steel", 0, 1) } },                  // round 282: off the ships' bottoms
            { "GooseBarnaclesLit", new[] { Y("@snack", 2, 4), Y("Steel", 0, 1) } },                // round 295: its night twin
            { "PumiceRaft",     new[] { Y("Silver", 1, 2) } },                                     // round 316: stone froth from a far eruption
            { "PumiceRaftLit", new[] { Y("Silver", 1, 2) } },                                       // round 319: its night twin
            { "RainRings",      new[] { Y("OS_PitGlass", 0, 1) } },                              // round 370: rain on the far side of the surface
            { "BilgeSlick",     new[] { Y("Chemfuel", 0, 1) } },                                 // round 405: the calm beside the ships
            { "BilgeSlickLit", new[] { Y("Chemfuel", 0, 1) } },                                   // round 407: its night twin
            { "RainRingsLit", new[] { Y("OS_PitGlass", 0, 1) } },                                 // round 371: its night twin
            { "RaceBasket",    new[] { Y("WoodLog", 1, 3) } },
            { "GreatEgg",      new[] { Y("OS_PitEggs", 2, 5) } },
            { "GreatEggGlow",  new[] { Y("OS_PitEggs", 2, 5) } },
            { "EggSapling",    new[] { Y("WoodLog", 1, 3) } },
            { "AppleTree",     new[] { Y("WoodLog", 6, 12) } },
            { "LimeTree",      new[] { Y("WoodLog", 8, 14) } },
            { "WillowTree",    new[] { Y("WoodLog", 8, 14) } },
            { "GorseBush",     new[] { Y("WoodLog", 1, 2) } },
            { "Hedgerow",      new[] { Y("WoodLog", 1, 3) } },
            { "BoxHedge",      new[] { Y("WoodLog", 1, 3) } },
            { "LawnBowls",     new[] { Y("WoodLog", 1, 2), Y("Steel", 0, 1) } },
            { "LawnBowlsLit", new[] { Y("WoodLog", 1, 2), Y("Steel", 0, 1) } },  // round 355: its night twin
            { "PicnicRug",     new[] { Y("Cloth", 2, 4), Y("WoodLog", 0, 1) } },
            { "PicnicRugLit", new[] { Y("Cloth", 2, 4), Y("WoodLog", 0, 1) } },  // round 351: its night twin
            { "LostProperty",  new[] { Y("Cloth", 1, 2), Y("Silver", 0, 4) } },   // round 398: the drowned bandstand
            { "WormCasts",     new[] { Y("OS_PitEggs", 0, 1) } },
            { "Programmes",    new[] { Y("Cloth", 0, 1) } },                                                  // round 528: the bandstand's walks
            { "Hopscotch",     new[] { Y("BlocksSandstone", 0, 1) } },                                        // round 528: its chalk and a flagstone
            { "DaisyChains",   new[] { Y("Hay", 1, 2) } },                                                    // round 528: the open lawns
            { "TilefishBurrows", new[] { Y("BlocksSlate", 0, 1), Y("OS_SeaSalt", 0, 1) } },   // round 400: the twilight slope
            { "SunkHouses",    new[] { Y("InsectJelly", 0, 1) } },
            { "SunkHousesLit", new[] { Y("InsectJelly", 0, 1) } }, // round 403: its night twin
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
            { "DroppedKeepsakes", new[] { Y("Silver", 3, 8), Y("Steel", 1, 2), Y("Gold", 0, 1) } },   // round 240: the wishing floor
            { "DroppedKeepsakesLit", new[] { Y("Silver", 3, 8), Y("Steel", 1, 2), Y("Gold", 0, 1) } }, // round 279: its night twin
            { "FallenWindlass", new[] { Y("WoodLog", 6, 10), Y("Cloth", 1, 2), Y("Steel", 1, 3) } },   // round 270: the wishing floor's fallen windlasses
            { "FallenWindlassLit", new[] { Y("WoodLog", 6, 10), Y("Cloth", 1, 2), Y("Steel", 1, 3) } }, // round 271: its night twin
            { "WellFern", new[] { Y("MedicineHerbal", 1, 1), Y("Hay", 2, 4) } },   // round 293: the wishing floor's hart's-tongue ferns
            { "ClootieThorn", new[] { Y("WoodLog", 2, 4), Y("Cloth", 2, 5) } },   // round 357: the wishing floor's clootie thorns
            { "ClootieThornLit", new[] { Y("WoodLog", 2, 4), Y("Cloth", 2, 5) } }, // round 359: its night twin
            { "WellFernLit", new[] { Y("MedicineHerbal", 1, 1), Y("Hay", 2, 4) } }, // round 303: its night twin
            { "EmptyRope",     new[] { Y("Cloth", 2, 4) } },
            { "RopeLantern",   new[] { Y("Cloth", 2, 4), Y("Steel", 0, 2) } },
            // the drowned garden and the glass garden
            { "GardenUrn",     new[] { Y("BlocksLimestone", 2, 5) } },
            { "Topiary",       new[] { Y("WoodLog", 1, 3) } },
            { "GlassChimes",   new[] { Y("Steel", 0, 1), Y("Silver", 0, 3) } },
            { "GlassCloche",   new[] { Y("Steel", 0, 1) } },
            { "GlassSeedheads", new[] { Y("Silver", 0, 2) } },
            { "GlassToadstools", new[] { Y("OS_PitGlass", 1, 2) } },                              // round 534: the glass garden's toadstools
            { "GlassGourds",    new[] { Y("OS_PitGlass", 2, 4) } },                                // round 534: its glass gourds
            { "GlassReeds",     new[] { Y("OS_PitGlass", 1, 3), Y("Silver", 0, 2) } },             // round 534: its glass reeds, silvered at the tips
            { "GlassSeedheadsLit", new[] { Y("Silver", 0, 2) } }, // round 395: its night twin
            { "FallenPanes",   new[] { Y("Steel", 1, 2), Y("OS_PitGlass", 1, 3) } },
            { "FallenPanesLit", new[] { Y("Steel", 1, 2), Y("OS_PitGlass", 1, 3) } }, // round 399: its night twin
            { "ShedZooids",    new[] { Y("OS_PitEggs", 0, 2) } },
            { "ShedZooidsLit", new[] { Y("OS_PitEggs", 0, 2) } },
            { "SnowMounds",    new[] { Y("OS_SeaSalt", 0, 1) } },
            // the hospital
            { "OperatingTable",  new[] { Y("Steel", 6, 12), Y("MedicineIndustrial", 0, 1) } },
            { "DispensaryShelf",  new[] { Y("WoodLog", 2, 4), Y("MedicineHerbal", 1, 3), Y("MedicineIndustrial", 0, 1) } },
            { "HospitalCot",   new[] { Y("Steel", 3, 6), Y("Cloth", 2, 4) } },
            { "Trolley",       new[] { Y("Steel", 3, 6), Y("MedicineHerbal", 0, 1) } },
            { "DripStand",     new[] { Y("Steel", 2, 4) } },
            { "WardScreen",    new[] { Y("Steel", 1, 3), Y("Cloth", 2, 4) } },
            { "WardScreenLit", new[] { Y("Steel", 1, 3), Y("Cloth", 2, 4) } },              // round 216: its night twin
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
            { "GrassThermometers", new[] { Y("Steel", 1, 1) } },                                  // round 503
            { "BurstBalloons", new[] { Y("ComponentIndustrial", 0, 1), Y("Cloth", 1, 3) } },     // round 503: the radiosonde, the rubber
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
            { "WoodShavings",  new[] { Y("WoodLog", 0, 2) } },                          // round 404: the boatyard planking
            { "TarSpills",     new[] { Y("Chemfuel", 0, 1) } },
            { "StrawWisps",     new[] { Y("Hay", 3, 6) } },                                      // round 450: the dairy farmyard's straw
            { "MilkingStools",  new[] { Y("WoodLog", 1, 2) } },                                  // round 514: left out in the dairy's pasture
            { "Thistles",       new[] { Y("Hay", 1, 2) } },
            { "ThistlesLit", new[] { Y("Hay", 1, 2) } },    // round 517: its night twin
            { "BlownSheets",    new[] { Y("Cloth", 2, 4) } },                                    // round 448: the hospital laundry's blown sheets
            { "RopeOffcuts",   new[] { Y("Cloth", 2, 5) } },                                    // round 446: the ropewalk's cut ends
            { "TowDrifts",     new[] { Y("Cloth", 3, 6) } },                                    // and its drifts of tow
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
            { "MarbleChips",   new[] { Y("BlocksMarble", 1, 2) } },
            { "LensShards",    new[] { Y("Steel", 0, 1), Y("ComponentIndustrial", 0, 1) } },
            { "LensShardsLit", new[] { Y("Steel", 0, 1), Y("ComponentIndustrial", 0, 1) } }, // round 459: its night twin
            { "StarPlates",    new[] { Y("Silver", 1, 3) } },
            { "DomeSheets",    new[] { Y("Steel", 2, 5) } },
            { "SaltVotives",   new[] { Y("Silver", 1, 4) } },
            { "JettyCreels",   new[] { Y("Cloth", 1, 3), Y("WoodLog", 1, 2) } },               // round 499: the brine-shrimpers' creels
            { "JettyCreelsLit", new[] { Y("Cloth", 1, 3), Y("WoodLog", 1, 2) } },               // round 502: its night twin
            { "Kneelers",      new[] { Y("Cloth", 1, 3) } },                                   // round 496: a hassock's embroidered cover
            { "KneelersLit", new[] { Y("Cloth", 1, 3) } },                                      // round 498: its night twin
            { "CenserAsh",     new[] { Y("Silver", 2, 6) } },                                  // round 496: a censer, silver-plated
            { "CenserAshLit", new[] { Y("Silver", 2, 6) } },                                    // round 498: its night twin
            { "SaltVotivesLit", new[] { Y("Silver", 1, 4) } }, // round 459: its night twin
            { "BrinicleWebs",  new[] { Y("OS_SeaSalt", 2, 5) } },           // round 462: the ice grotto's floor
            { "BrinicleWebsLit", new[] { Y("OS_SeaSalt", 2, 5) } },          // round 463: its night twin
            { "FrozenFish",    new[] { Y("Fish_Pit_PolarCod", 1, 1) } },
            { "FrozenFishLit", new[] { Y("Fish_Pit_PolarCod", 1, 1) } }, // round 467: its night twin
            { "WeedTangles",   new[] { Y("Cloth", 2, 5) } },               // round 461: the graveyard's silt
            { "Portholes",     new[] { Y("Steel", 1, 3), Y("ComponentIndustrial", 0, 1) } },
            { "PortholesLit", new[] { Y("Steel", 1, 3), Y("ComponentIndustrial", 0, 1) } },  // round 463: its night twin
            { "Ballast",       new[] { Y("BlocksGranite", 4, 9) } },
            { "OrangeSoil",    new[] { Y("OS_PitGlass", 1, 3) } },         // round 464: the moonlit hollow's dust
            { "BasaltChunks",  new[] { Y("BlocksSlate", 3, 7) } },
            { "Mementos",      new[] { Y("Gold", 0, 1), Y("Cloth", 0, 1) } },
            { "ImpactGlass",   new[] { Y("OS_PitGlass", 2, 4) } },         // round 526: the hollow's crater floors and plain
            { "RoverTracks",   new[] { Y("Steel", 0, 1) } },
            { "IrisCrypts",    new[] { Y("InsectJelly", 1, 2) } },        // round 465: the open eye's iris
            { "IrisFreckles",  new[] { Y("OS_PitGlass", 0, 1), Y("InsectJelly", 0, 1) } },
            { "CatchLights",   new[] { Y("OS_PitGlass", 0, 1) } },
            { "CatchLightsLit", new[] { Y("OS_PitGlass", 0, 1) } }, // round 467: its night twin
            { "PupilRuff",     new[] { Y("InsectJelly", 1, 3) } },        // round 511: the open eye's pupil, corners and far skin
            { "IrisFurrows",   new[] { Y("InsectJelly", 0, 2) } },
            { "FallenLashes",  new[] { Y("Cloth", 3, 7) } },
            { "Handbills",     new[] { Y("Silver", 0, 3) } },              // round 466: the menagerie's way in, lane and ring
            { "MuckHeaps",     new[] { Y("Hay", 2, 6) } },
            { "Spangles",      new[] { Y("Silver", 1, 4), Y("Gold", 0, 1) } },
            { "Newspapers",    new[] { Y("Cloth", 0, 1) } },               // round 468: the garage town's square, garage and outskirts
            { "OilStains",     new[] { Y("Chemfuel", 1, 3) } },
            { "Hubcaps",       new[] { Y("Steel", 2, 5) } },
            { "HubcapsLit", new[] { Y("Steel", 2, 5) } },    // round 471: its night twin
            { "PondMussels",   new[] { Y("Silver", 0, 2) } },                                              // round 469: the millpond's mussels (a seed pearl or two)
            { "PondMusselsLit", new[] { Y("Silver", 0, 2) } },                                              // round 471: its night twin
            { "EelTraps",      new[] { Y("WoodLog", 1, 3) } },                                              // round 469: the leat's eel traps
            { "GoneToSeed",    new[] { Y("RawPotatoes", 1, 4) } },                                          // round 469: the miller's garden
            { "Watercress",    new[] { Y("Hay", 1, 3) } },                                                  // round 525: the leat's watercress
            { "SpiltGrain",    new[] { Y("RawRice", 1, 4) } },                                              // round 525: the grain off the carts
            { "Cowslips",      new[] { Y("Hay", 1, 2) } },                                                  // round 525: the cowslips on the bare ground
            { "BeeFlowers",    new[] { Y("MedicineHerbal", 0, 1) } },                                       // round 470: the apiary's flower beds
            { "BeeFlowersLit", new[] { Y("MedicineHerbal", 0, 1) } },                                        // round 471: its night twin
            { "LimeBracts",    new[] { Y("Hay", 1, 2) } },                                                  // round 470: under the limes
            { "LimeBractsLit", new[] { Y("Hay", 1, 2) } },                                                   // round 475: its night twin
            { "BlownSkeps",    new[] { Y("Hay", 2, 4), Y("InsectJelly", 0, 1) } },                          // round 470: the skeps blown over by the lane
            { "DroppedTickets", new[] { Y("Silver", 0, 2) } },                                          // round 472: the station concourse (the fare, refunded)
            { "CoalSpill",     new[] { Y("WoodLog", 1, 2) } },                                              // round 472: coal off the tenders, as fuel
            { "CoalSpillLit", new[] { Y("WoodLog", 1, 2) } },                                                // round 475: its night twin
            { "PlaneLeaves",   new[] { Y("Hay", 0, 1) } },                                                  // round 472: the station approach
            { "WaterCrane",    new[] { Y("Steel", 6, 10), Y("Leather_Plain", 0, 1) } },                     // round 530: the station's water cranes, and the hose
            { "RoofGlass",     new[] { Y("OS_PitGlass", 1, 2) } },                                          // round 530: panes fallen out of the train shed's roof
            { "SleeperStack",  new[] { Y("WoodLog", 4, 8) } },                                              // round 530: the gangers' old sleepers
            { "PracticeKnots", new[] { Y("Cloth", 1, 2) } },                                                // round 473: the ropewalk yard's knots, picked apart
            { "LayingTops",    new[] { Y("WoodLog", 2, 4) } },                                              // round 473: the old laying tops
            { "WildHemp",      new[] { Y("Cloth", 0, 1), Y("Hay", 1, 2) } },                                // round 473: hemp gone wild
            { "Moult",         new[] { Y("Hay", 0, 1) } },                                                  // round 474: the lofts' feathers
            { "SpiltCorn",     new[] { Y("RawCorn", 1, 3) } },                                              // round 474: spilt from the scoop
            { "Dandelions",    new[] { Y("Hay", 1, 2) } },                                                  // round 474: the allotment grass
            { "DandelionsLit", new[] { Y("Hay", 1, 2) } },                                                   // round 475: its night twin
            { "CrystalShards", new[] { Y("OS_PitGlass", 1, 3) } },                                       // round 476: the prism caves
            { "CrystalShardsLit", new[] { Y("OS_PitGlass", 1, 3) } },                                     // round 479: its night twin
            { "SplitGeodes",   new[] { Y("OS_PitGlass", 0, 2), Y("Jade", 0, 1) } },                         // round 476: lined with crystal
            { "SplitGeodesLit", new[] { Y("OS_PitGlass", 0, 2), Y("Jade", 0, 1) } },                         // round 485: its night twin
            { "RejectLenses",  new[] { Y("OS_PitGlass", 2, 3) } },                                       // round 476: spoilt at the grinder
            { "LostInPool",    new[] { Y("Silver", 1, 4), Y("Cloth", 0, 1) } },                             // round 477: the lido's pools
            { "DroppedTowels", new[] { Y("Cloth", 1, 2) } },                                             // round 477: round the pools
            { "WrackLine",     new[] { Y("Hay", 1, 2) } },                                               // round 477: the front
            { "WrackLineLit", new[] { Y("Hay", 1, 2) } },                                                 // round 479: its night twin
            { "ModelYachts",   new[] { Y("WoodLog", 0, 1), Y("Cloth", 0, 1) } },                            // round 478: the boating lake
            { "DryLilies",     new[] { Y("Hay", 1, 2) } },                                               // round 478: the lake bed
            { "RoseBeds",      new[] { Y("Hay", 0, 1), Y("MedicineHerbal", 0, 1) } },                     // round 478: the rose garden
            { "RakedLeaves",   new[] { Y("Hay", 1, 3) } },                                               // round 478: by the keeper's hut
            { "RakedLeavesLit", new[] { Y("Hay", 1, 3) } },                                               // round 479: its night twin
            { "ClayDiggings",  new[] { Y("Steel", 0, 1), Y("WoodLog", 0, 1) } },                            // round 480: the spade left in the clay pit
            { "TrimmingCurls", new[] { Y("Cloth", 0, 1) } },                                             // round 480: the thrower's rag
            { "Molehills",     new[] { Y("Silver", 0, 2) } },                                            // round 480: a coin turned up in the fields
            { "TyreHoops",     new[] { Y("Steel", 2, 5) } },                                             // round 481: iron cart tyres
            { "NettleBeds",    new[] { Y("Cloth", 0, 1), Y("Hay", 1, 2) } },                              // round 481: nettle fibre, docks
            { "NettleBedsLit", new[] { Y("Cloth", 0, 1), Y("Hay", 1, 2) } },                               // round 483: its night twin
            { "QuoitsPitch",   new[] { Y("Steel", 1, 2) } },                                             // round 481: the pin and the shoes
            { "CharcoalClamp", new[] { Y("WoodLog", 3, 6) } },                                              // round 531: the burners' charcoal, as fuel
            { "CowParsley",    new[] { Y("Hay", 1, 2) } },                                                  // round 531: the commons' verges
            { "ToyBlocks",     new[] { Y("WoodLog", 1, 2) } },                                              // round 532: the day nursery's rug
            { "Pram",          new[] { Y("Steel", 3, 6), Y("Cloth", 1, 2) } },                              // round 532: the nursery hall
            { "NappyBasket",   new[] { Y("Cloth", 2, 4) } },                                                // round 532: the kitchen and the linen room
            { "CroquetHoops",  new[] { Y("Steel", 1, 2), Y("WoodLog", 1, 1) } },                            // round 533: the hospital's south lawns
            { "DeckChairs",    new[] { Y("WoodLog", 2, 3), Y("Cloth", 1, 2) } },                            // round 533: the hospital's lawns
            { "LavenderBed",   new[] { Y("MedicineHerbal", 0, 1), Y("Hay", 1, 1) } },                       // round 533: by the kitchen garden
            { "PickedSkeletons", new[] { Y("Steel", 0, 1) } },                                           // round 482: a hook still in a jaw
            { "PickedSkeletonsLit", new[] { Y("Steel", 0, 1) } },                                         // round 483: its night twin
            { "SpanglesLit", new[] { Y("Silver", 1, 4), Y("Gold", 0, 1) } },   // round 467: its night twin
            { "BrazierAsh",    new[] { Y("WoodLog", 0, 2) } },
            { "BrazierAshLit", new[] { Y("WoodLog", 0, 2) } }, // round 455: its night twin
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
            { "SackHoistLit",  new[] { Y("Steel", 2, 4), Y("Cloth", 1, 2) } },            // round 215: its night twin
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
            { "BathysphereLit",  new[] { Y("Steel", 20, 40), Y("ComponentIndustrial", 1, 3) } },   // round 249: its night twin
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
            { "KitchenRangeLit", new[] { Y("Steel", 2, 4) } },                                  // round 118: its night twin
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
            { "PeanutShells",   new[] { Y("RawBerries", 0, 2) } },                               // round 406: the crowd's litter (a handful still good)
            { "StrawBale",      new[] { Y("Hay", 6, 14) } },
            { "ShowmansWagon",  new[] { Y("WoodLog", 6, 12), Y("Cloth", 2, 8), Y("Silver", 0, 10) } },
            { "CookFire",       new[] { Y("@snack", 1, 3) } },
            { "CookFireLit",    new[] { Y("@snack", 1, 3) } },                              // round 119: its night twin
            // the pottery
            { "KickWheel",      new[] { Y("WoodLog", 3, 6), Y("Steel", 1, 3) } },
            { "KickWheelLit",   new[] { Y("WoodLog", 3, 6), Y("Steel", 1, 3) } },              // round 218: its night twin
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
            { "IceCreamKioskLit",  new[] { Y("@snack", 3, 7), Y("Silver", 3, 12) } },   // round 146: its night twin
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
            { "BroodingStove",  new[] { Y("Steel", 4, 8) } },                                     // round 585: the egg orchard's heaters
            { "ScareThief",     new[] { Y("Cloth", 2, 4), Y("Steel", 1, 3) } },                   // round 585: its scarecrows
            { "CandlingBooth",  new[] { Y("Cloth", 4, 8), Y("WoodLog", 2, 4) } },                 // round 585: by the packing shed
            { "CityStall",      new[] { Y("WoodLog", 3, 6), Y("Cloth", 1, 3) } },                 // round 586: the sunken city's market
            { "HorseTrough",    new[] { Y("BlocksGranite", 6, 12) } },                           // round 586: inside its gates
            { "StreetLamp",     new[] { Y("Steel", 3, 6) } },                                     // round 586: its high streets
            { "StreetLampOut",  new[] { Y("Steel", 3, 6) } },
            { "HouseTable",     new[] { Y("WoodLog", 2, 5) } },                                   // round 586: its houses
            { "FeedCart",       new[] { Y("Steel", 3, 6), Y("OS_PitHarvest_TankFern", 0, 3) } },   // round 588: the upturned aquarium's keepers
            { "GlassSkep",      new[] { Y("Silver", 0, 2) } },   // round 589: the glass garden's keepers
            { "GlassWateringCan", new[] { Y("Silver", 0, 1) } },
            { "GlassBirdbath",  new[] { Y("Silver", 1, 3) } },
            { "GlassblowerBench", new[] { Y("WoodLog", 4, 8), Y("Steel", 2, 4) } },
            { "SteppingStool",  new[] { Y("WoodLog", 1, 3) } },                                   // round 588: for the children
            { "GiftStand",      new[] { Y("WoodLog", 3, 6), Y("Silver", 2, 8) } },                // round 588: in the foyer
            { "ShellCase",      new[] { Y("WoodLog", 2, 4), Y("Cloth", 1, 2) } },                 // round 588: round the rotunda
            { "DoughMixer",     new[] { Y("Steel", 20, 35), Y("ComponentIndustrial", 1, 2) } },   // round 583: the drowned bakery's mixers
            { "FaggotStack",    new[] { Y("WoodLog", 3, 6) } },                                   // round 583: brushwood for the ovens
            { "BakersBarrow",   new[] { Y("WoodLog", 2, 4), Y("OS_PitDrownedLoaf", 1, 3) } },           // round 583: loaded for the morning round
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
            { "CinemaPayboxLit", new[] { Y("Silver", 15, 45) } },                           // round 217: its night twin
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
            { "TowelStackLit", new[] { Y("Cloth", 4, 9) } },                                // round 263: its night twin
            { "SlipperBath",    new[] { Y("Steel", 8, 14) } },
            { "TinTop",         new[] { Y("Steel", 3, 6) } },
            { "SoldierFort",    new[] { Y("WoodLog", 6, 12), Y("Steel", 2, 4) } },
            { "TeddyPile",      new[] { Y("Cloth", 8, 16) } },
            { "PuppetTheatre",  new[] { Y("WoodLog", 10, 18), Y("Cloth", 4, 8) } },
            { "ChoppingBlock",  new[] { Y("WoodLog", 6, 10), Y("Steel", 1, 2) } },
            { "BreadOven",      new[] { Y("BlocksGranite", 8, 14), Y("Steel", 2, 3) } },
            { "IceChest",       new[] { Y("WoodLog", 6, 10), Y("Steel", 3, 5) } },
            { "TicketRail",     new[] { Y("Steel", 2, 4) } },
            { "MassageSlab",    new[] { Y("BlocksMarble", 10, 20) } },
            { "IronSpherules",  new[] { Y("Steel", 1, 3) } },                                // round 427: a pinch of meteor iron
            { "IronSpherulesLit", new[] { Y("Steel", 1, 3) } },                              // round 427: its night twin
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
